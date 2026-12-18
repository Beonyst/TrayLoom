namespace TrayLoom;

public sealed class Settings
{
    public int Version { get; set; } = 2;
    public string Language { get; set; } = "ru";
    public int Theme { get; set; }
    public int Width { get; set; } = 480;
    public int Height { get; set; } = 560;
    public int Gap { get; set; } = 6;
    public int HoverMs { get; set; } = 600;
    public bool Hover { get; set; }
    public bool AutoHide { get; set; } = true;
    public int HideDelayMs { get; set; } = 500;
    public bool RefreshOnRestart { get; set; } = true;
    public bool Native { get; set; } = true;
    public bool Alphabetical { get; set; } = true;
    public int Active { get; set; }
    public List<Profile> Profiles { get; set; } = [new("Работа"), new("Игры")];
    public List<Group> Groups { get; set; } = [];
    public List<Entry> Entries { get; set; } = [];
}

public sealed class Group
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Color { get; set; } = "#4185CE";
    public string Symbol { get; set; } = "◆";
}

public record Entry(string Id, string Name, string Path = "", string Tooltip = "", string Title = "", bool Native = false)
{
    public string Exe => System.IO.Path.GetFileName(Path);
    public bool Star { get; set; }
}

public sealed class Profile(string name)
{
    public string Name { get; set; } = name;
    public string Hotkey { get; set; } = "Ctrl+Alt+T";
    public Dictionary<string, string> Assignments { get; set; } = [];
    public HashSet<string> Hidden { get; set; } = [];
    public List<Rule> Rules { get; set; } = [];
    public List<Interval> Intervals { get; set; } = [];
}
public enum Field { Exe, Path, Title, Tooltip, Name }
public record Rule(Field Field, string Contains, string GroupId);
public record Interval(string Target, int Days, TimeOnly Start, TimeOnly End);
