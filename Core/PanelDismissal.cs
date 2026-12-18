using System.Drawing;

namespace TrayLoom;

public sealed class PanelDismissal
{
    Rectangle origin;
    bool armed;
    long? outsideSince;

    public void Reset()
    {
        origin = Rectangle.Empty;
        armed = false;
        outsideSince = null;
    }

    public void FromIcon(Rectangle icon)
    {
        origin = icon;
        armed = true;
        outsideSince = null;
    }

    public bool ShouldHide(long now, int delay, Rectangle panel, Point cursor, bool paused)
    {
        if (panel.Contains(cursor))
        {
            armed = true;
            origin = Rectangle.Empty;
        }
        if (!armed || paused || panel.Contains(cursor) || InPassage(panel, cursor))
        {
            outsideSince = null;
            return false;
        }
        outsideSince ??= now;
        return now - outsideSince.Value >= delay;
    }

    // Interpolate between the facing edges in physical screen coordinates.
    // The safe passage disappears as soon as the pointer reaches the panel.
    bool InPassage(Rectangle panel, Point p)
    {
        if (origin.IsEmpty) return false;
        if (origin.Contains(p)) return true;
        if (origin.Top > panel.Bottom && p.Y >= panel.Bottom && p.Y < origin.Top)
            return Between(p.X, origin.Left, origin.Right, panel.Left, panel.Right,
                (double)(origin.Top - p.Y) / (origin.Top - panel.Bottom));
        if (origin.Left > panel.Right && p.X >= panel.Right && p.X < origin.Left)
            return Between(p.Y, origin.Top, origin.Bottom, panel.Top, panel.Bottom,
                (double)(origin.Left - p.X) / (origin.Left - panel.Right));
        return false;
    }

    static bool Between(int value, int a, int b, int c, int d, double progress) =>
        value >= a + (c - a) * progress && value <= b + (d - b) * progress;
}
