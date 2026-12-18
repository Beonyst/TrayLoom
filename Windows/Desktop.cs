using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace TrayLoom;

public static class Desktop
{
    const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public static bool AutoStart
    {
        get => Registry.CurrentUser.OpenSubKey(Run)?.GetValue("TrayLoom") != null;
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(Run);
            if (value) key.SetValue("TrayLoom", $"\"{Environment.ProcessPath}\" --quiet");
            else key.DeleteValue("TrayLoom", false);
        }
    }

    public static bool Dark => Registry.GetValue(
        @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
        "AppsUseLightTheme", 1) is 0;

    public static Rectangle WorkArea => Forms.Screen.FromPoint(Forms.Cursor.Position).WorkingArea;

    public static bool LocalExe(string path) => Path.IsPathFullyQualified(path)
        && path.Length > 2 && path[1] == ':' && new DriveInfo(path[..1]).DriveType == DriveType.Fixed
        && Path.GetExtension(path).Equals(".exe", StringComparison.OrdinalIgnoreCase);

    public static void Launch(string path)
    {
        if (!LocalExe(path) || !File.Exists(path)) throw new FileNotFoundException(path);
        Process.Start(new ProcessStartInfo(path)
        {
            UseShellExecute = false,
            WorkingDirectory = Path.GetDirectoryName(path)!
        })?.Dispose();
    }

    public static BitmapSource? Image(string path)
    {
        if (!LocalExe(path) || !File.Exists(path)) return null;
        using var icon = Icon.ExtractAssociatedIcon(path);
        return icon == null ? null : Imaging.CreateBitmapSourceFromHIcon(icon.Handle,
            System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
    }
}
