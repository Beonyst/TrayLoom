using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace TrayLoom;

partial class Panel
{
    void Export()
    {
        var dialog = new SaveFileDialog { FileName = "TrayLoom-report.json", Filter = "JSON|*.json" };
        if (dialog.ShowDialog() != true) return;
        var state = new
        {
            Version = typeof(Panel).Assembly.GetName().Version?.ToString(),
            Windows = Environment.OSVersion.Version.ToString(),
            Runtime = Environment.Version.ToString(),
            ShellReady = Ready,
            HotkeyRegistered = !string.IsNullOrEmpty(bound),
            s.Native,
            NativeCount = live.Count,
            LocalCount = s.Entries.Count(e => !e.Native),
            s.Gap,
            s.Width,
            s.Height,
            s.Hover,
            s.HoverMs,
            s.AutoHide,
            s.HideDelayMs,
            s.Theme,
            s.Language,
            Groups = s.Groups.Count,
            Profiles = s.Profiles.Select(p => new
            {
                Rules = p.Rules.Count,
                Intervals = p.Intervals.Count,
                Hidden = p.Hidden.Count
            })
        };
        File.WriteAllText(dialog.FileName, JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
    }

    bool Confirm() => MessageBox.Show(T("Удалить из TrayLoom? Файлы останутся на диске.",
        "Remove from TrayLoom? Files will stay on disk."), "TrayLoom", MessageBoxButton.YesNo) == MessageBoxResult.Yes;

    void Forget(string id)
    {
        s.Groups.RemoveAll(g => g.Id == id);
        s.Entries.RemoveAll(e => e.Id == id);
        foreach (var p in s.Profiles)
        {
            p.Hidden.Remove(id);
            p.Assignments.Remove(id);
            foreach (var key in p.Assignments.Where(k => k.Value == id).Select(k => k.Key).ToList()) p.Assignments.Remove(key);
            p.Rules.RemoveAll(r => r.GroupId == id);
            p.Intervals.RemoveAll(i => i.Target == id);
        }
        Commit();
    }
}
