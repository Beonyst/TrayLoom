using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace TrayLoom;

partial class Panel
{
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    long entered, nextRetry;
    bool opened;
    DateTime lastMinute;
    string? bound;
    readonly PanelDismissal dismissal = new();
    void Tick(object? sender, EventArgs args)
    {
        long now = Environment.TickCount64;
        if (!Ready && now >= nextRetry) { Ready = shell.Add(); nextRetry = now + 5000; }
        bool onIcon = (s.Hover || (IsVisible && s.AutoHide)) && shell.OverIcon(s.Native);
        if (s.Hover && onIcon)
        {
            if (entered == 0) entered = now;
            if (!opened && now - entered >= s.HoverMs)
            {
                opened = true;
                if (Program.Interactive) Program.Log($"Hover elapsed {now - entered} ms, hidden={!IsVisible}");
                if (!IsVisible) Reveal();
            }
        }
        else { entered = 0; opened = false; }
        if (IsVisible && s.AutoHide)
        {
            if (onIcon && shell.IconBounds(out var icon) == 0)
                dismissal.FromIcon(icon);
            else if (!shell.TryPanelPosition(out var panel, out var cursor))
                dismissal.Reset();
            else if (dismissal.ShouldHide(now, s.HideDelayMs, panel, cursor,
                OwnedWindows.Count != 0 || System.Windows.Input.Mouse.Captured != null))
                Hide();
        }
        var local = DateTime.Now;
        var minute = local.Date.AddMinutes(local.Hour * 60 + local.Minute);
        if (IsVisible && minute != lastMinute)
        {
            lastMinute = minute;
            if (Current.Intervals.Count > 0) Render();
            if (dark != Dark) Build();
        }
    }

    void Bind()
    {
        if (bound == Current.Hotkey) return;
        try
        {
            if (shell.Bind(Current.Hotkey)) bound = Current.Hotkey;
            else Error(Conflict(Current.Hotkey));
        }
        catch (Exception ex) { Error(ex); }
    }

    Exception Conflict(string shortcut) => new InvalidOperationException(
        T("Не удалось зарегистрировать ", "Cannot register ") + shortcut +
        (string.IsNullOrEmpty(bound) ? "" : T(". Действует ", ". Still active: ") + bound));

    void NewProfile()
    {
        var f = new Form(this, T("Новый профиль", "New profile"));
        var name = f.Text(T("Название", "Name"));
        f.Show(() =>
        {
            s.Profiles.Add(new(Required(name.Text)));
            s.Active = s.Profiles.Count - 1;
        });
    }

    void Policies()
    {
        var p = Current;
        var f = new Form(this, p.Name);
        var rows = new StackPanel();
        var targets = new Dictionary<string, string> { ["*"] = T("Весь профиль", "Whole profile") };
        foreach (var g in s.Groups) targets[g.Id] = g.Symbol + " " + g.Name;
        foreach (var entry in All) targets[entry.Id] = "• " + entry.Name;
        string[] days = Ru ? ["Вс", "Пн", "Вт", "Ср", "Чт", "Пт", "Сб"] : ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"];
        void Refresh()
        {
            rows.Children.Clear();
            foreach (var r in p.Rules)
                rows.Children.Add(Row(Btn("×", () => { p.Rules.Remove(r); Commit(); Refresh(); }),
                    Label($"{r.Field} ∋ {r.Contains} → {targets.GetValueOrDefault(r.GroupId)}")));
            foreach (var i in p.Intervals)
                rows.Children.Add(Row(Btn("×", () => { p.Intervals.Remove(i); Commit(); Refresh(); }),
                    Label($"{targets.GetValueOrDefault(i.Target, i.Target)}  {i.Start:HH:mm}–{i.End:HH:mm}\n" +
                        string.Join(" ", days.Where((_, n) => (i.Days & (1 << n)) != 0)))));
        }
        f.Add(rows); Refresh();
        if (s.Groups.Count > 0) f.Add(Btn(T("+ Правило группы", "+ Group rule"), () =>
        {
            var editor = new Form(this, T("Первое совпадение", "First match"));
            var field = editor.Pick(T("Поле", "Field"), Ru ? ["EXE", "Путь", "Заголовок", "Подсказка", "Имя"] : Enum.GetNames<Field>());
            var value = editor.Text(T("Содержит", "Contains"));
            var group = editor.Pick(T("Группа", "Group"), s.Groups.Select(g => g.Name));
            editor.Show(() => p.Rules.Add(new((Field)field.SelectedIndex, Required(value.Text), s.Groups[group.SelectedIndex].Id)));
            Refresh();
        }));
        f.Add(Btn(T("+ Интервал скрытия", "+ Hide interval"), () =>
        {
            var editor = new Form(this, T("Местное время", "Local time"));
            var target = editor.Pick(T("Скрыть", "Hide"), targets.Values);
            var from = editor.Text(T("С", "From"), "22:00");
            var to = editor.Text(T("До", "Until"), "08:00");
            editor.Add(Label(T("Равное время — весь день", "Equal times mean all day")));
            var checks = days.Select((d, n) => editor.Check(d, n is > 0 and < 6)).ToArray();
            editor.Show(() =>
            {
                int mask = 0;
                for (int n = 0; n < 7; n++) if (checks[n].IsChecked == true) mask |= 1 << n;
                if (mask == 0) throw new ArgumentException(T("Выберите дни", "Select days"));
                TimeOnly Read(TextBox t) => TimeOnly.ParseExact(t.Text.Trim(), "HH:mm", CultureInfo.InvariantCulture);
                p.Intervals.Add(new(targets.Keys.ElementAt(target.SelectedIndex), mask, Read(from), Read(to)));
            });
            Refresh();
        }));
        f.Show();
    }
    void Options()
    {
        var f = new Form(this, T("Настройки", "Settings") + " · " + Current.Name);
        f.Add(Btn(T("Экспорт диагностики", "Export diagnostics"), Export));
        var profileName = f.Text(T("Имя профиля", "Profile name"), Current.Name);
        var theme = f.Pick(T("Тема", "Theme"), Ru ? ["Системная", "Светлая", "Тёмная"] : ["System", "Light", "Dark"], s.Theme);
        var lang = f.Pick("Язык / Language", ["Русский", "English"], Ru ? 0 : 1);
        var alpha = f.Check(T("По алфавиту", "Alphabetical"), s.Alphabetical);
        var start = f.Check(T("Запуск при входе", "Start at sign-in"), Desktop.AutoStart);
        var hover = f.Check(T("Наведение на значок TrayLoom", "Hover over TrayLoom"), s.Hover);
        var delay = f.Text(T("Задержка открытия, мс", "Open delay, ms") + " (100–5000)", s.HoverMs.ToString());
        var autoHide = f.Check(T("Скрывать панель при уходе курсора", "Hide panel when pointer leaves"), s.AutoHide);
        var hideDelay = f.Text(T("Задержка скрытия, мс", "Hide delay, ms") + " (100–5000)", s.HideDelayMs.ToString());
        var hot = f.Text(T("Клавиши профиля", "Profile hotkey") + " (Ctrl+Alt+T)", Current.Hotkey);
        var gap = f.Text(T("Отступ", "Spacing") + " (0–32)", s.Gap.ToString());
        var width = f.Text(T("Ширина", "Width") + " (380–960)", s.Width.ToString());
        var height = f.Text(T("Высота", "Height") + " (360–1000)", s.Height.ToString());
        var native = f.Check(T("Читать кнопки трея (экспериментально)", "Read tray buttons (experimental)"), s.Native);
        var restart = f.Check(T("Обновлять список после рестарта Explorer", "Refresh after Explorer restart"), s.RefreshOnRestart);
        int Number(TextBox field, int low, int high) => int.TryParse(field.Text, out var n) && n >= low && n <= high
            ? n : throw new ArgumentException(field.ToolTip.ToString());
        f.Show(() =>
        {
            var newName = Required(profileName.Text);
            var shortcut = hot.Text.Trim();
            var hideMs = Number(hideDelay, 100, 5000);
            var values = (Number(delay, 100, 5000), Number(gap, 0, 32), Number(width, 380, 960), Number(height, 360, 1000));
            if (!shell.Bind(shortcut)) throw Conflict(shortcut);
            try
            {
                if (start.IsChecked != Desktop.AutoStart) Desktop.AutoStart = start.IsChecked == true;
            }
            catch { shell.Bind(bound ?? ""); throw; }
            bound = shortcut;
            (s.HoverMs, s.Gap, s.Width, s.Height) = values;
            s.AutoHide = autoHide.IsChecked == true;
            s.HideDelayMs = hideMs;
            s.Theme = theme.SelectedIndex; s.Language = lang.SelectedIndex == 0 ? "ru" : "en";
            s.Alphabetical = alpha.IsChecked == true; s.Hover = hover.IsChecked == true;
            if (s.Native != native.IsChecked) { s.Native = native.IsChecked == true; RefreshTray(); }
            Current.Name = newName;
            Current.Hotkey = shortcut; s.RefreshOnRestart = restart.IsChecked == true;
        });
    }
}
