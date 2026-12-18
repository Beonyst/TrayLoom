using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace TrayLoom;

public sealed partial class Shell : IDisposable
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct Data
    {
        public int Size;
        public nint Window;
        public uint Id, Flags, Message;
        public nint Icon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Tip;
        public uint State, Mask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string Info;
        public uint Timeout;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string Title;
        public uint InfoFlags;
        public Guid Guid;
        public nint Balloon;
    }
    [DllImport("shell32", CharSet = CharSet.Unicode)]
    static extern bool Shell_NotifyIcon(uint action, ref Data data);
    [DllImport("user32", CharSet = CharSet.Unicode)]
    static extern int RegisterWindowMessage(string name);
    [DllImport("dwmapi")]
    static extern int DwmSetWindowAttribute(nint hwnd, int attribute, ref int value, int size);

    readonly Icon icon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!)!;
    readonly int restart = RegisterWindowMessage("TaskbarCreated");
    readonly HwndSource source;
    Data data;
    const int Callback = 0x8001;
    public event Action? Open, Menu, Restart;
    public Shell(nint hwnd, string tip = "TrayLoom")
    {
        source = HwndSource.FromHwnd(hwnd);
        source.AddHook(Receive);
        data = new()
        {
            Size = Marshal.SizeOf<Data>(),
            Window = hwnd,
            Id = 1,
            Flags = 7,
            Message = Callback,
            Icon = icon.Handle,
            Tip = tip
        };
    }
    public bool Add() => Shell_NotifyIcon(0, ref data) || Shell_NotifyIcon(1, ref data);

    [DllImport("user32")]
    static extern bool SetWindowPos(nint hwnd, nint after, int x, int y, int width, int height, uint flags);
    [DllImport("user32")]
    static extern uint GetDpiForWindow(nint hwnd);
    [DllImport("user32", CharSet = CharSet.Unicode)]
    static extern nint FindWindow(string className, string? title);
    [DllImport("user32")]
    static extern bool GetWindowRect(nint hwnd, out Rect bounds);
    [DllImport("user32")]
    static extern bool IsWindowVisible(nint hwnd);

    public void Place(int width, int height)
    {
        var area = Desktop.WorkArea;
        // Move into the target monitor before measuring per-window DPI.
        for (int pass = 0; pass < 2; pass++)
        {
            double scale = GetDpiForWindow(data.Window) / 96.0;
            int w = Math.Min((int)(width * scale), area.Width - 16);
            int h = Math.Min((int)(height * scale), area.Height - 16);
            int x = area.Right - w - 8, y = area.Bottom - h - 8;
            var flyout = FindWindow(AccessibleTray.Overflow, null);
            if (IsWindowVisible(flyout) && GetWindowRect(flyout, out var r) &&
                r.Right > x && r.Left < x + w && r.Bottom > y && r.Top < y + h)
            {
                if (r.Left - w - 8 >= area.Left) x = r.Left - w - 8;
                else if (r.Top - h - 8 >= area.Top) y = r.Top - h - 8;
            }
            SetWindowPos(data.Window, 0, x, y, w, h, 0x14);
        }
    }
    public bool Style(bool dark)
    {
        int mode = dark ? 1 : 0, backdrop = 2;
        DwmSetWindowAttribute(data.Window, 20, ref mode, 4);
        return DwmSetWindowAttribute(data.Window, 38, ref backdrop, 4) == 0;
    }
    nint Receive(nint hwnd, int msg, nint w, nint l, ref bool handled)
    {
        if (msg == 0x312 && registeredId != 0 && w == registeredId) Open?.Invoke();
        if (msg == restart && restart != 0) Restart?.Invoke();
        if (msg == Callback)
        {
            if (l == 0x200) pointerOnIcon = true;
            if (l == 0x202 || l == 0x401) Open?.Invoke();
            if (l == 0x205) Menu?.Invoke();
        }
        return 0;
    }
    public void Dispose()
    {
        if (registeredId != 0) UnregisterHotKey(data.Window, registeredId);
        Shell_NotifyIcon(2, ref data);
        source.RemoveHook(Receive);
        icon.Dispose();
    }
}
