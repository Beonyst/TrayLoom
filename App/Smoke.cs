using System.IO;
using System.Windows;

namespace TrayLoom;

partial class Panel
{
    internal async void Smoke(string file)
    {
        var lines = new List<string>();
        void Check(string name, bool ok)
        {
            lines.Add($"{name} = {ok}");
            if (!ok) throw new Exception(name);
        }
        try
        {
            Reveal();
            for (int i = 0; i < 60 && reading; i++) await Task.Delay(100);
            Check("Panel", IsVisible && ActualWidth > 0 && tiles.Count > 0);
            Check("Shell", Ready);
            Check("Hotkey", bound == Current.Hotkey);
            var other = new Window();
            using (var reserved = new Shell(new System.Windows.Interop.WindowInteropHelper(other).EnsureHandle()))
            {
                Check("Reserve test shortcut", reserved.Bind("Ctrl+Alt+Shift+F8"));
                Check("Conflict rejected", !shell.Bind("Ctrl+Alt+Shift+F8"));
                Check("Original still registered", !reserved.Bind(Current.Hotkey));
            }
            other.Close();
            lines.Add("UIA count = " + live.Count);
            shell.OverIcon();
            var e = s.Entries.First();
            query.Text = e.Exe;
            Check("Filter", tiles.Count == 1);
            s.Gap = 16;
            s.Active = 1;
            s.Theme = 2;
            Build();
            Check("Rebuild", tiles.First().Margin.Left == 8);
            Current.Hidden.Add(e.Id);
            Render();
            Check("Visibility", tiles.Count == 0);
            foreach (var open in new Action[] { Groups, Catalog, Policies, Options, NewProfile, () => Edit(e), () => GroupEdit(s.Groups.First()) })
            {
                _ = Dispatcher.BeginInvoke(() => Application.Current.Windows.OfType<Window>().First(w => w != this && w.IsVisible).Close());
                open();
            }
            Check("Dialogs", IsEnabled);
            var custom = new Group { Name = "Test" };
            s.Groups.Add(custom);
            Current.Assignments[e.Id] = custom.Id;
            Commit();
            var restored = Program.Store.Load();
            Check("Saved assignment", Profiles.GroupFor(restored.Profiles[restored.Active], e) == custom.Id);
            Hide();
            Reveal();
            Check("Reopen", IsVisible);
            lines.Add("PASS");
        }
        catch (Exception ex) { lines.Add(ex.ToString()); Environment.ExitCode = 1; }
        finally { File.WriteAllLines(file, lines); Quit(); }
    }
}
