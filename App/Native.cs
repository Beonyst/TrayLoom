using System.Windows.Controls;

namespace TrayLoom;

partial class Panel
{
    List<Entry> live = [];
    List<Entry> overflow = [];
    string? opener;
    bool invoking;
    void ClearTray()
    {
        live.Clear();
        overflow.Clear();
        opener = null;
    }
    bool reading;
    string? notice;
    readonly TextBlock status = new() { Margin = new(5, 3, 5, 3), FontSize = 12, TextWrapping = System.Windows.TextWrapping.Wrap };
    IEnumerable<Entry> All => s.Entries.Where(e => !e.Native).Concat(s.Native
        ? live.Select(e => s.Entries.FirstOrDefault(saved => saved.Id == e.Id) ?? e) : []);
    void Report()
    {
        status.Foreground = Ink;
        status.Text = notice ?? (!s.Native ? T("Локальные ярлыки", "Local shortcuts") :
            reading ? T("Читаю трей…", "Reading tray…") :
            T($"Трей · {live.Count}   /   Ярлыки · {s.Entries.Count(e => !e.Native)}   ·   ПКМ для правки",
              $"Tray · {live.Count}   /   Shortcuts · {s.Entries.Count(e => !e.Native)}   ·   Right-click to edit"));
    }

    async void RefreshTray()
    {
        notice = null;
        if (!s.Native) { ClearTray(); Report(); Render(); return; }
        if (reading) return;
        reading = true; Report();
        try
        {
            var result = await Task.Run(() => (Bar: AccessibleTray.Read(), Flyout: AccessibleTray.ReadOverflow()))
                .WaitAsync(TimeSpan.FromSeconds(4));
            if (!s.Native) return;
            if (result.Flyout.Count > 0) overflow = result.Flyout;
            live = result.Bar.Concat(overflow).ToList();
            if (live.Count == 0) notice = T("Нет доступных кнопок трея. Добавьте EXE через «+ Значок».",
                "No accessible tray buttons. Add an EXE with + Icon.");
        }
        catch (Exception ex)
        {
            ClearTray();
            Program.Log(ex.ToString());
            notice = T("Трей недоступен. Ярлыки работают.", "Tray unavailable. Shortcuts still work.");
        }
        finally { reading = false; Report(); Render(); }
    }

    async void InvokeNative(Entry entry)
    {
        if (invoking || !s.Native) return;
        invoking = true;
        try
        {
            Hide();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var token = timeout.Token;
            var previous = opener;
            var taskbar = entry.Id.StartsWith("uia-", StringComparison.Ordinal);
            var alreadyOpen = taskbar && await Task.Run(AccessibleTray.OverflowVisible).WaitAsync(token);
            if (!await Task.Run(() => AccessibleTray.Invoke(entry.Id, previous, token)).WaitAsync(token))
                throw new InvalidOperationException(T("Значок недоступен. Обновите список кнопкой ↻ и откройте «Показать скрытые значки» из TrayLoom.",
                    "Icon unavailable. Refresh with ↻ and select Show hidden icons in TrayLoom."));
            if (taskbar && !alreadyOpen)
            {
                await Task.Delay(500, token);
                var items = await Task.Run(AccessibleTray.ReadOverflow).WaitAsync(token);
                if (s.Native && items.Count > 0)
                {
                    overflow = items;
                    opener = entry.Id;
                    // Keep the original taskbar name. The chevron changes its
                    // accessible name while the flyout is open.
                    live = live.Where(e => !e.Id.StartsWith("overflow-", StringComparison.Ordinal))
                        .Concat(overflow).ToList();
                    Report();
                    Render();
                }
            }
        }
        catch (Exception ex) { Reveal(); Error(ex); }
        finally { invoking = false; }
    }
}
