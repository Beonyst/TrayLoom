using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace TrayLoom;

partial class Panel
{
    bool Ru => s.Language == "ru";
    string T(string ru, string en) => Ru ? ru : en;
    static Brush Paint(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;
    bool Dark => !SystemParameters.HighContrast && (s.Theme == 2 || s.Theme == 0 && Desktop.Dark);
    Brush Paper => SystemParameters.HighContrast ? SystemColors.WindowBrush : Paint(dark ? "#20232B" : "#F3F6FB");
    Brush Ink => SystemParameters.HighContrast ? SystemColors.WindowTextBrush : Paint(dark ? "#F4F7FF" : "#192338");
    Brush Card => SystemParameters.HighContrast ? Paper : Paint(dark ? "#343945" : "#FFFFFF");
    static TControl Named<TControl>(TControl control, string label) where TControl : FrameworkElement
    {
        AutomationProperties.SetName(control, label);
        control.ToolTip = label;
        return control;
    }
    TextBlock Label(string value, double size = 14) => new()
    {
        Text = value,
        Foreground = Ink,
        TextWrapping = TextWrapping.Wrap,
        FontSize = size,
        Margin = new(5, 7, 5, 4)
    };
    Button Btn(string label, Action action)
    {
        var b = Named(new Button
        {
            Content = label,
            Foreground = Ink,
            Background = Card,
            BorderThickness = new(0),
            Padding = new(10, 7, 10, 7),
            Margin = new(3),
            MinHeight = 32
        }, label);
        b.Click += (_, _) => action();
        return b;
    }
    static WrapPanel Row(params UIElement[] elements)
    {
        var row = new WrapPanel();
        foreach (var element in elements) row.Children.Add(element);
        return row;
    }
    sealed class Form
    {
        readonly Panel owner;
        readonly Window dialog;
        readonly StackPanel body = new() { Margin = new(16) };
        public Form(Panel panel, string title)
        {
            owner = panel;
            dialog = new Window
            {
                Title = title,
                Owner = panel,
                Width = 390,
                SizeToContent = SizeToContent.Height,
                MaxHeight = Math.Min(720, SystemParameters.WorkArea.Height),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = Program.Interactive,
                Background = panel.Paper,
                Content = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto }
            };
            Add(panel.Label(title, 20));
        }
        public void Add(UIElement element) => body.Children.Add(element);
        public TextBox Text(string label, string value = "")
        {
            Add(owner.Label(label));
            var box = Named(new TextBox { Text = value, Padding = new(6), Margin = new(3) }, label);
            Add(box);
            return box;
        }
        public ComboBox Pick(string label, IEnumerable<string> options, int index = 0)
        {
            Add(owner.Label(label));
            var box = Named(new ComboBox
            {
                ItemsSource = options.ToArray(),
                SelectedIndex = Math.Max(0, index),
                Padding = new(6),
                Margin = new(3)
            }, label);
            Add(box);
            return box;
        }
        public CheckBox Check(string label, bool value)
        {
            var box = new CheckBox { Content = label, IsChecked = value, Foreground = owner.Ink, Margin = new(5, 8, 5, 4) };
            Add(box);
            return box;
        }
        public void Show(Action? save = null)
        {
            var close = owner.Btn(owner.T("Закрыть", "Close"), dialog.Close);
            close.IsCancel = true;
            var buttons = Row(close);
            if (save != null)
            {
                var ok = owner.Btn(owner.T("Сохранить", "Save"), () =>
                {
                    try { save(); owner.Commit(); dialog.Close(); }
                    catch (Exception ex) { owner.Error(ex); }
                });
                ok.IsDefault = true;
                buttons.Children.Insert(0, ok);
            }
            buttons.Margin = new(0, 14, 0, 0);
            Add(buttons);
            dialog.ShowDialog();
        }
    }
}
