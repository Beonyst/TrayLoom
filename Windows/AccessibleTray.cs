using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Automation;

namespace TrayLoom;

public static class AccessibleTray
{
    // Experimental discovery only. Explorer's UIA classes are not a stable contract.
    const string Taskbar = "Shell_TrayWnd";
    internal const string Overflow = "TopLevelWindowForOverflowXamlIsland";

    static Condition Class(string value) => new PropertyCondition(AutomationElement.ClassNameProperty, value);
    static AutomationElement? Root(string name) =>
        AutomationElement.RootElement.FindFirst(TreeScope.Children, Class(name));

    internal static bool IsPinnedIcon(System.Drawing.Rectangle bounds, string tip)
    {
        try
        {
            var filter = new AndCondition(
                new PropertyCondition(AutomationElement.AutomationIdProperty, "NotifyItemIcon"),
                new PropertyCondition(AutomationElement.NameProperty, tip));
            var button = Root(Taskbar)?.FindFirst(TreeScope.Descendants, filter);
            if (button == null || button.Current.IsOffscreen) return false;
            return button.Current.BoundingRectangle.Contains(
                bounds.Left + bounds.Width / 2.0, bounds.Top + bounds.Height / 2.0);
        }
        catch (Exception) { return false; } // Explorer may be rebuilding its UIA tree.
    }

    static IEnumerable<(Entry Item, InvokePattern Action)> Buttons(string surface)
    {
        var root = Root(surface);
        if (root == null || root.Current.IsOffscreen) yield break;
        var filter = new AndCondition(Class("SystemTray.NormalButton"),
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
        foreach (AutomationElement button in root.FindAll(TreeScope.Descendants, filter))
        {
            var info = button.Current;
            var name = info.Name?.Trim();
            if (info.IsOffscreen || !info.IsEnabled || string.IsNullOrEmpty(name) || name == "TrayLoom") continue;
            if (surface == Overflow && info.AutomationId != "NotifyItemIcon") continue;
            if (!button.TryGetCurrentPattern(InvokePattern.Pattern, out var pattern)) continue;
            var id = (surface == Overflow ? "overflow-" : "uia-") +
                Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(name)));
            yield return (new Entry(id, name, Tooltip: info.HelpText ?? "", Native: true), (InvokePattern)pattern);
        }
    }

    static List<Entry> Unique(string surface) => Buttons(surface).GroupBy(pair => pair.Item.Id)
        .Where(group => group.Count() == 1).Select(group => group.Single().Item).ToList();

    public static List<Entry> Read() => Unique(Taskbar);
    public static List<Entry> ReadOverflow() => Unique(Overflow);
    public static bool OverflowVisible() => Root(Overflow) is { Current.IsOffscreen: false };

    static bool InvokeOne(string surface, string id, CancellationToken token)
    {
        var matches = Buttons(surface).Where(pair => pair.Item.Id == id).ToArray();
        if (matches.Length != 1) return false;
        token.ThrowIfCancellationRequested();
        matches[0].Action.Invoke();
        return true;
    }

    public static bool Invoke(string id, string? opener, CancellationToken token)
    {
        if (!id.StartsWith("overflow-", StringComparison.Ordinal)) return InvokeOne(Taskbar, id, token);
        // Focus changes can leave a disappearing UIA subtree for a few frames.
        // Retry discovery only. Never replay an application's Invoke.
        if (token.WaitHandle.WaitOne(300)) return false;
        if (!OverflowVisible())
        {
            // Only reuse a control the user already invoked to expose this list.
            if (opener == null) return false;
            bool opened = false;
            for (int i = 0; i < 5; i++)
            {
                if (InvokeOne(Taskbar, opener, token)) { opened = true; break; }
                if (token.WaitHandle.WaitOne(100)) return false;
            }
            if (!opened) return false;
        }
        for (int i = 0; i < 12; i++)
        {
            if (token.WaitHandle.WaitOne(100)) return false;
            if (InvokeOne(Overflow, id, token)) return true;
        }
        return false;
    }
}
