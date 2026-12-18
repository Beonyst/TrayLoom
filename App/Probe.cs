#if DEBUG
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Interop;

namespace TrayLoom;

partial class Panel
{
    internal void Probe()
    {
        var info = new TextBlock { Margin = new(8) };
        int calls = 0; System.Drawing.Rectangle last = default;
        var host = new Window
        {
            Title = "TrayLoom Test",
            Width = 430,
            Height = 310,
            Left = 50,
            Top = 80,
            Content = new StackPanel { Children = { info, Btn("Hide panel", Hide), Btn("Exit", Quit), Btn("Hover target", Target) } }
        };
        var sample = new Shell(new WindowInteropHelper(host).EnsureHandle(), "TrayLoom Test Icon");
        sample.Open += () => calls++;
        sample.Add();
        Application.Current.Exit += (_, _) => sample.Dispose();

        void Target()
        {
            if (last.IsEmpty || opener == null) return;
            Hide();
            var target = new Window
            {
                Title = "TrayLoom Pointer",
                WindowStyle = WindowStyle.None,
                Topmost = true,
                ResizeMode = ResizeMode.NoResize,
                Width = 120,
                Height = 80
            };
            target.Content = Btn("Hover test", async () =>
            {
                target.Close();
                await Task.Delay(350);
                var button = live.SingleOrDefault(e => e.Id == opener);
                if (button != null) InvokeNative(button);
            });
            target.Show();
            var p = target.PointFromScreen(new Point(last.Left + last.Width / 2, last.Top + last.Height / 2));
            target.Left += p.X - 60;
            target.Top += p.Y - 40;
        }
        var watch = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        watch.Tick += (_, _) =>
        {
            var hr = shell.IconBounds(out var rect);
            if (hr == 0 && rect.Width == rect.Height) last = rect;
            info.Text = $"HRESULT {hr} {rect}\nVisible {IsVisible} | UIA {live.Count} | {bound} | Gap {s.Gap}\nHover {s.Hover} {s.HoverMs} ms | Over {shell.OverIcon()} | Calls {calls}";
        };
        host.Show();
        watch.Start();
    }
}
#endif
