using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TrayLoom;

public sealed partial class Shell
{
    [StructLayout(LayoutKind.Sequential)]
    struct Identifier
    {
        public int Size;
        public nint Window;
        public uint Id;
        public Guid Guid;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Rect { public int Left, Top, Right, Bottom; }

    [DllImport("shell32")]
    static extern int Shell_NotifyIconGetRect(ref Identifier id, out Rect bounds);
    [DllImport("user32")]
    static extern bool RegisterHotKey(nint hwnd, int id, uint modifiers, uint key);
    [DllImport("user32")]
    static extern bool UnregisterHotKey(nint hwnd, int id);

    public int IconBounds(out System.Drawing.Rectangle bounds)
    {
        var id = new Identifier { Size = Marshal.SizeOf<Identifier>(), Window = data.Window, Id = 1 };
        var result = Shell_NotifyIconGetRect(ref id, out var rect);
        bounds = System.Drawing.Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
        return result;
    }

    [DllImport("user32")]
    static extern nint WindowFromPoint(System.Drawing.Point point);
    [DllImport("user32")]
    static extern nint GetAncestor(nint hwnd, uint flag);
    [DllImport("user32", CharSet = CharSet.Unicode)]
    static extern int GetClassName(nint hwnd, System.Text.StringBuilder buffer, int max);

    bool pointerOnIcon;
    [DllImport("user32")]
    static extern bool IsWindowEnabled(nint hwnd);

    public bool TryPanelPosition(out System.Drawing.Rectangle panel, out System.Drawing.Point cursor)
    {
        cursor = System.Windows.Forms.Cursor.Position;
        panel = default;
        if (!IsWindowEnabled(data.Window) || !GetWindowRect(data.Window, out var r)) return false;
        panel = System.Drawing.Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
        return true;
    }
    Task<bool>? pinCheck;
    System.Drawing.Rectangle checkedBounds;
    public bool OverIcon(bool allowAutomation = true)
    {
        var point = System.Windows.Forms.Cursor.Position;
        if (IconBounds(out var bounds) != 0 || !bounds.Contains(point))
        {
            pinCheck = null;
            return pointerOnIcon = false;
        }
        var name = new System.Text.StringBuilder(128);
        GetClassName(GetAncestor(WindowFromPoint(point), 2), name, name.Capacity);
        if (name.ToString() != "Shell_TrayWnd")
        {
            pinCheck = null;
            pointerOnIcon = false;
            return name.ToString() == AccessibleTray.Overflow;
        }
        if (pointerOnIcon || !allowAutomation) return pointerOnIcon;

        // The chevron can share the reported rectangle. If no mouse-move
        // callback arrived, verify our actual button once per visit, off-thread.
        if (pinCheck == null || checkedBounds != bounds)
        {
            checkedBounds = bounds;
            var tip = data.Tip;
            pinCheck = Task.Run(() => AccessibleTray.IsPinnedIcon(bounds, tip));
        }
        return pinCheck.IsCompletedSuccessfully && pinCheck.Result;
    }

    public static KeyGesture? Parse(string hotkey)
    {
        if (string.IsNullOrWhiteSpace(hotkey)) return null;
        var gesture = (KeyGesture?)new KeyGestureConverter().ConvertFromInvariantString(hotkey);
        if (gesture == null || gesture.Key == Key.None || (gesture.Modifiers & (ModifierKeys.Alt | ModifierKeys.Control)) == 0)
            throw new ArgumentException("Ctrl / Alt + key");
        return gesture;
    }

    int registeredId;
    KeyGesture? registeredGesture;

    public bool Bind(string hotkey)
    {
        var gesture = Parse(hotkey);
        if (gesture?.Key == registeredGesture?.Key && gesture?.Modifiers == registeredGesture?.Modifiers) return true;
        // Keep the working shortcut until Windows accepts the replacement.
        int nextId = registeredId == 42 ? 43 : 42;
        if (gesture != null && !RegisterHotKey(data.Window, nextId, 0x4000 | (uint)gesture.Modifiers,
            (uint)KeyInterop.VirtualKeyFromKey(gesture.Key))) return false;
        if (registeredId != 0) UnregisterHotKey(data.Window, registeredId);
        registeredId = gesture == null ? 0 : nextId;
        registeredGesture = gesture;
        return true;
    }
}
