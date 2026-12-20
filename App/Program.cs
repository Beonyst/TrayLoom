using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace TrayLoom;

static class Program
{
    internal static readonly bool Interactive =
#if DEBUG
        Environment.GetCommandLineArgs().Contains("--interactive-test");
#else
        false;
#endif
    internal static readonly string Folder = Interactive ? Path.Combine(Path.GetTempPath(), "TrayLoom-interactive") :
        Environment.GetCommandLineArgs().Contains("--self-test") ? Path.Combine(Path.GetTempPath(), "TrayLoom-check-" + Environment.ProcessId) : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TrayLoom");
    internal static readonly Store Store = new(Path.Combine(Folder, "settings.json"));
    internal static void Log(string text)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            var file = Path.Combine(Folder, "events.log");
            if (File.Exists(file) && new FileInfo(file).Length > 524288) File.Move(file, file + ".old", true);
            File.AppendAllText(file, $"{DateTime.Now:s} {text}\n");
        }
        catch (Exception) { /* Logging must not block recovery. */ }
    }

    [STAThread]
    static void Main(string[] args)
    {
        using var signal = new EventWaitHandle(false, EventResetMode.AutoReset, args.Contains("--self-test") ? "TrayLoom.Test." + Environment.ProcessId : @"Local\TrayLoom.Show.1", out var first);
        bool quiet = args.Contains("--quiet");
        if (!first)
        {
            if (!quiet) signal.Set();
            return;
        }
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        try
        {
            app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/TrayLoom;component/Theme.xaml", UriKind.Relative) });
            var s = Store.Load();
            if (args.Contains("--self-test"))
                foreach (var profile in s.Profiles) profile.Hotkey = "Ctrl+Alt+Shift+F7";
            if (!File.Exists(Path.Combine(Folder, "settings.json")))
            {
                var group = new Group { Name = "Windows", Symbol = "▦" };
                s.Groups.Add(group);
                foreach (var exe in new[] { "notepad.exe", "calc.exe", "charmap.exe", "mspaint.exe" })
                {
                    var path = Path.Combine(Environment.SystemDirectory, exe);
                    if (!File.Exists(path)) continue;
                    var item = new Entry(Guid.NewGuid().ToString("N"), Path.GetFileNameWithoutExtension(path), path, exe);
                    s.Entries.Add(item);
                    foreach (var profile in s.Profiles) profile.Assignments[item.Id] = group.Id;
                }
                Store.Save(s);
            }
            Log("Start " + Environment.OSVersion.Version);
            var panel = new Panel(s);
            app.DispatcherUnhandledException += (_, e) => { e.Handled = true; panel.Error(e.Exception); };
            var listener = ThreadPool.RegisterWaitForSingleObject(signal, (_, _) =>
                app.Dispatcher.BeginInvoke(panel.Reveal), null, -1, false);
#if DEBUG
            if (Interactive) panel.Probe();
#endif
            if (args.Contains("--self-test")) app.Dispatcher.BeginInvoke(() => panel.Smoke(Path.Combine(Folder, "result.txt")));
            // Start the first UIA refresh only after WPF installs its synchronization context.
            else if (!quiet) app.Dispatcher.BeginInvoke(panel.Reveal);
            app.Run();
            listener.Unregister(null);
        }
        catch (Exception ex)
        {
            Log(ex.ToString());
            MessageBox.Show($"TrayLoom — ошибка запуска / startup error\n{ex.Message}\n{Folder}", "TrayLoom");
        }
    }
}
