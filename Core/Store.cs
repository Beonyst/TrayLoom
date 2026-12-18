using System.Text.Json;
using System.Text.Json.Nodes;

namespace TrayLoom;

public sealed class Store(string path)
{
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public Settings Load()
    {
        if (!File.Exists(path)) return new();
        var root = JsonNode.Parse(File.ReadAllText(path)) ?? throw new InvalidDataException();
        switch (root["Version"]?.GetValue<int>())
        {
            case 1:
                root["Gap"] = root["Spacing"]?.DeepClone() ?? 6;
                root["Version"] = 2;
                break;
            case 2: break;
            default: throw new InvalidDataException("Unsupported TrayLoom settings version");
        }
        var s = root.Deserialize<Settings>()!;
        if (s.Active < 0 || s.Active >= s.Profiles.Count || s.Theme is < 0 or > 2 ||
            s.Language is not ("ru" or "en") || s.Gap is < 0 or > 32 ||
            s.Width is < 380 or > 960 || s.Height is < 360 or > 1000 ||
            s.HoverMs is < 100 or > 5000 || s.HideDelayMs is < 100 or > 5000 ||
            s.Groups.Any(g => !System.Text.RegularExpressions.Regex.IsMatch(g.Color, "^#[0-9a-fA-F]{6}$")) ||
            s.Entries.Any(e => e.Name is null || e.Path is null || e.Id is null) ||
            s.Profiles.Any(p => p.Assignments == null || p.Hidden == null || p.Intervals == null ||
                p.Rules.Any(r => string.IsNullOrEmpty(r.Contains)) || p.Hotkey == null))
            throw new InvalidDataException("Invalid TrayLoom settings");
        return s;
    }

    public void Save(Settings s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = File.Create(temp))
            {
                JsonSerializer.Serialize(stream, s, Options);
                stream.Flush(true);
            }
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
            else File.Move(temp, path);
        }
        finally { File.Delete(temp); }
    }
}
