using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.Win32;

namespace TrayLoom;

sealed partial class Panel : Window
{
    readonly Settings s;
    readonly Shell shell;
    readonly TextBox query = new() { Padding = new(10, 8, 10, 8), Margin = new(4), FontSize = 15 };
    readonly StackPanel cards = new();
    readonly Dictionary<string, ImageSource?> images = [];
    readonly List<Button> tiles = [];
    Profile Current => s.Profiles[s.Active];
    bool dark, stars, quitting;
    public bool Ready { get; private set; }

    public Panel(Settings settings)
    {
        s = settings;
        UseLayoutRounding = true;
        Title = "TrayLoom";
        ShowInTaskbar = Program.Interactive;
        ResizeMode = ResizeMode.NoResize;
        FontFamily = new("Segoe UI Variable Text, Segoe UI");
        shell = new Shell(new WindowInteropHelper(this).EnsureHandle());
        shell.Open += () => Dispatcher.BeginInvoke(Reveal);
        shell.Menu += () => Dispatcher.BeginInvoke(() => { if (OwnedWindows.Count == 0) { Reveal(); Options(); } });
        shell.Restart += () => Dispatcher.BeginInvoke(() => { Ready = shell.Add(); ClearTray(); Report(); Render(); if (s.RefreshOnRestart) RefreshTray(); });
        Ready = shell.Add();
        Closing += (_, e) => { if (!quitting) { e.Cancel = true; Hide(); } };
        query.TextChanged += (_, _) => Render();
        PreviewKeyDown += Keys; timer.Tick += Tick; timer.Start();
        Build();
    }

    public void Reveal()
    {
        if (!IsEnabled || OwnedWindows.Count != 0) return;
        dismissal.Reset();
        if (s.AutoHide && shell.OverIcon(s.Native) && shell.IconBounds(out var icon) == 0)
            dismissal.FromIcon(icon);
        var area = Desktop.WorkArea;
        var dpi = VisualTreeHelper.GetDpi(this).DpiScaleX;
        Width = Math.Min(s.Width, area.Width / dpi - 16);
        Height = Math.Min(s.Height, area.Height / dpi - 16);
        Left = area.Right / dpi - Width - 8;
        Top = area.Bottom / dpi - Height - 8;
        Render();
        Show();
        shell.Place(s.Width, s.Height);
        Activate();
        query.Focus();
        query.SelectAll(); RefreshTray();
    }

    void Keys(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { Hide(); e.Handled = true; return; }
        if (tiles.Count == 0) return;
        int i = tiles.FindIndex(t => t.IsKeyboardFocusWithin);
        if (i < 0 && !query.IsKeyboardFocusWithin) return;
        if (i < 0 && e.Key == Key.Enter) tiles[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        else if (e.Key == Key.Down || i >= 0 && e.Key == Key.Right) tiles[(i + 1) % tiles.Count].Focus();
        else if (i >= 0 && (e.Key == Key.Up || e.Key == Key.Left))
        {
            if (i == 0) query.Focus(); else tiles[i - 1].Focus();
        }
        else return;
        e.Handled = true;
    }

    void Commit()
    {
        Program.Store.Save(s);
        Build();
    }
    public void Error(Exception ex)
    {
        Program.Log(ex.ToString());
        MessageBox.Show(ex.Message, "TrayLoom", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
    void Quit()
    {
        quitting = true;
        timer.Stop(); shell.Dispose();
        Application.Current.Shutdown();
    }
    void Build()
    {
        timer.Interval = TimeSpan.FromMilliseconds(s.Hover || s.AutoHide ? 50 : 1000);
        Bind(); dark = Dark;
        query.Foreground = Ink; query.Background = Card; query.CaretBrush = Ink;
        var mica = shell.Style(dark) && !SystemParameters.HighContrast;
        Background = mica ? Brushes.Transparent : Paper;
        if (mica) HwndSource.FromHwnd(new WindowInteropHelper(this).Handle).CompositionTarget.BackgroundColor = Colors.Transparent;
        Width = s.Width; Height = s.Height;
        if (IsVisible) shell.Place(s.Width, s.Height);
        var layout = new DockPanel { Margin = new(12) };
        var top = new StackPanel();
        DockPanel.SetDock(top, Dock.Top);
        layout.Children.Add(top);
        var profiles = Named(new ComboBox
        {
            ItemsSource = s.Profiles.Select(p => p.Name).ToArray(),
            SelectedIndex = s.Active,
            MinWidth = 105,
            MaxWidth = 165,
            Margin = new(4),
            Padding = new(6)
        }, T("Профиль", "Profile"));
        profiles.SelectionChanged += (_, _) => { if (profiles.SelectedIndex >= 0) { s.Active = profiles.SelectedIndex; Commit(); } };
        top.Children.Add(Row(Label("TrayLoom", 21), profiles,
            Named(Btn(stars ? "★" : "☆", () => { stars = !stars; Build(); }), T("Избранное", "Favorites")), Btn(T("Настройки", "Settings"), Options)));
        if (query.Parent is StackPanel old) old.Children.Remove(query);
        top.Children.Add(Label(T("Поиск по имени, EXE, подсказке или группе", "Search by name, EXE, tooltip or group"), 12));
        top.Children.Add(Named(query, T("Поиск по имени, exe, подсказке или группе", "Search name, exe, tooltip or group")));
        top.Children.Add(Row(Btn(T("+ Значок", "+ Icon"), AddEntry), Btn(T("Группы", "Groups"), Groups),
            Btn(T("Каталог", "Catalog"), Catalog), Btn(T("Правила и время", "Rules & time"), Policies), Btn(T("+ Профиль", "+ Profile"), NewProfile), Named(Btn("↻", RefreshTray), T("Обновить трей", "Refresh tray")), Btn(T("Выход", "Quit"), Quit)));
        if (status.Parent is StackPanel previous) previous.Children.Remove(status);
        top.Children.Add(status); Report();
        if (cards.Parent is ScrollViewer oldScroll) oldScroll.Content = null;
        layout.Children.Add(new ScrollViewer { Content = cards, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        Content = layout;
        Render();
    }

    void Render()
    {
        var focus = tiles.FirstOrDefault(b => b.IsKeyboardFocusWithin)?.Tag;
        cards.Children.Clear(); tiles.Clear();
        var now = DateTime.Now;
        var items = All.Where(e => (!stars || e.Star) && Profiles.Visible(Current, e, now)).ToList();
        foreach (var group in s.Groups.Append(new Group { Id = "", Name = T("Другие", "Other"), Symbol = "•" }))
        {
            var entries = items.Where(e => Profiles.GroupFor(Current, e) == group.Id && Search.Matches(e, group.Name, query.Text))
                .OrderByDescending(e => e.Star).ThenBy(e => s.Alphabetical ? e.Name : "").ToList();
            if (entries.Count == 0) continue;
            var mark = Label(group.Symbol, 16);
            if (!SystemParameters.HighContrast) mark.Foreground = Paint(group.Color);
            cards.Children.Add(Row(mark, Label(group.Name + "  ·  " + entries.Count, 15)));
            var wrap = Row();
            foreach (var item in entries)
            {
                var b = Btn(item.Name, () => Run(item));
                b.Tag = item.Id;
                b.Margin = new(s.Gap / 2.0);
                b.Width = 100;
                b.Padding = new(4, 10, 4, 8);
                b.ToolTip = item.Name + "\n" + item.Tooltip + "\n" + item.Path + "\n" + T("ПКМ — изменить", "Right-click to edit");
                var block = new StackPanel();
                if (!images.TryGetValue(item.Path, out var img))
                {
                    try { img = Desktop.Image(item.Path); } catch (Exception ex) { Program.Log(ex.Message); }
                    images[item.Path] = img;
                }
                if (img != null) block.Children.Add(new Image { Source = img, Width = 28, Height = 28 });
                else block.Children.Add(new TextBlock { Text = "◈", FontSize = 21, Height = 28, TextAlignment = TextAlignment.Center });
                block.Children.Add(new TextBlock
                {
                    Text = (item.Star ? "★ " : "") + item.Name.ReplaceLineEndings(" "),
                    Width = 88,
                    Margin = new(0, 5, 0, 0),
                    TextAlignment = TextAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                b.Content = block;
                b.MouseRightButtonUp += (_, _) => Edit(item);
                tiles.Add(b); wrap.Children.Add(b);
            }
            cards.Children.Add(wrap);
        }
        if (focus != null)
        {
            var next = tiles.FirstOrDefault(b => Equals(b.Tag, focus));
            if (next != null) next.Focus(); else query.Focus();
        }
        if (tiles.Count == 0) cards.Children.Add(Label(T("Нет совпадений. Проверьте каталог и фильтры.", "No results. Check catalog and filters.")));
    }
    void Run(Entry entry)
    {
        if (entry.Native) { InvokeNative(entry); return; }
        try { Desktop.Launch(entry.Path); Hide(); } catch (Exception ex) { Error(ex); }
    }

    void AddEntry()
    {
        var picker = new OpenFileDialog { Filter = "Windows (*.exe)|*.exe" };
        if (picker.ShowDialog(this) != true) return;
        if (!Desktop.LocalExe(picker.FileName)) { Error(new ArgumentException(T("Выберите локальный EXE", "Choose a local EXE"))); return; }
        Edit(new(Guid.NewGuid().ToString("N"), Path.GetFileNameWithoutExtension(picker.FileName), picker.FileName));
    }
    void Catalog()
    {
        var f = new Form(this, T("Все значки", "All icons"));
        var rows = new StackPanel();
        void Refresh()
        {
            rows.Children.Clear();
            foreach (var item in All.Concat(s.Entries.Where(e => e.Native && (!s.Native || !live.Any(l => l.Id == e.Id)))))
            {
                var row = Row(Btn((item.Native ? "◈ " : "") + item.Name + "  ›", () => { Edit(item); Refresh(); }));
                if (s.Entries.Contains(item)) row.Children.Add(Btn("×", () => { if (Confirm()) { Forget(item.Id); Refresh(); } }));
                rows.Children.Add(row);
            }
        }
        Refresh(); f.Add(rows);
        f.Show();
    }
    string Required(string text) => string.IsNullOrWhiteSpace(text) ? throw new ArgumentException(T("Заполните поле", "Value required")) : text.Trim();
    void Edit(Entry item)
    {
        var f = new Form(this, item.Name);
        f.Add(Label(item.Native ? T("Кнопка трея · UI Automation", "Tray button · UI Automation") : item.Path));
        var name = f.Text(T("Имя", "Name"), item.Name);
        var tip = f.Text(T("Подсказка", "Tooltip"), item.Tooltip);
        var title = f.Text(T("Заголовок", "Title"), item.Title);
        var list = s.Groups.Select(g => g.Name).Prepend(T("По правилам", "Automatic")).ToList();
        var group = f.Pick(T("Группа", "Group"), list, s.Groups.FindIndex(g => g.Id == Current.Assignments.GetValueOrDefault(item.Id)) + 1);
        var star = f.Check(T("Избранное", "Favorite"), item.Star);
        var hide = f.Check(T("Скрыть в профиле", "Hide in profile"), Current.Hidden.Contains(item.Id));
        f.Show(() =>
        {
            var updated = item with { Name = Required(name.Text), Tooltip = tip.Text, Title = title.Text, Star = star.IsChecked == true };
            var i = s.Entries.FindIndex(e => e.Id == item.Id);
            if (i < 0) s.Entries.Add(updated); else s.Entries[i] = updated;
            if (group.SelectedIndex == 0) Current.Assignments.Remove(item.Id);
            else Current.Assignments[item.Id] = s.Groups[group.SelectedIndex - 1].Id;
            Toggle(Current.Hidden, item.Id, hide.IsChecked == true);
        });
    }
    static void Toggle(HashSet<string> set, string key, bool value)
    {
        if (value) set.Add(key); else set.Remove(key);
    }
    void Groups()
    {
        var f = new Form(this, T("Группы", "Groups"));
        var rows = new StackPanel();
        void Refresh()
        {
            rows.Children.Clear();
            foreach (var g in s.Groups) rows.Children.Add(Row(Btn(g.Symbol + " " + g.Name, () => { GroupEdit(g); Refresh(); }),
                Btn("↑", () => Move(g, -1)), Btn("↓", () => Move(g, 1)), Btn("×", () => { if (Confirm()) { Forget(g.Id); Refresh(); } })));
        }
        void Move(Group g, int step)
        {
            var index = Math.Clamp(s.Groups.IndexOf(g) + step, 0, s.Groups.Count - 1);
            s.Groups.Remove(g); s.Groups.Insert(index, g); Commit(); Refresh();
        }
        f.Add(Btn(T("+ Группа", "+ Group"), () => { GroupEdit(new()); Refresh(); }));
        f.Add(rows); Refresh(); f.Show();
    }
    void GroupEdit(Group g)
    {
        var f = new Form(this, T("Группа", "Group"));
        var name = f.Text(T("Название", "Name"), g.Name);
        var symbol = f.Text(T("Символ", "Symbol"), g.Symbol);
        var color = f.Text(T("Цвет #RRGGBB", "Color #RRGGBB"), g.Color);
        var hide = f.Check(T("Скрыть в профиле", "Hide in profile"), Current.Hidden.Contains(g.Id));
        f.Show(() =>
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(color.Text, "^#[0-9a-fA-F]{6}$")) throw new ArgumentException("#RRGGBB");
            var glyph = Required(symbol.Text);
            g.Name = Required(name.Text); g.Symbol = glyph; g.Color = color.Text;
            if (!s.Groups.Contains(g)) s.Groups.Add(g);
            Toggle(Current.Hidden, g.Id, hide.IsChecked == true);
        });
    }
}
