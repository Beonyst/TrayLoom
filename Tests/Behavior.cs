using Xunit;

namespace TrayLoom;

public class Behavior
{
    static readonly Entry Item = new("i", "Editor", "C:/Apps/Edit.exe", "Draft", "Document");
    static readonly DateTime Monday = new(2026, 12, 14);
    [Theory]
    [InlineData(21, 59, false)]
    [InlineData(22, 0, true)]
    [InlineData(24, 0, true)]
    [InlineData(31, 59, true)]
    [InlineData(32, 0, false)]
    [InlineData(46, 0, false)]
    [InlineData(6, 0, false)]
    public void Overnight(int hours, int minutes, bool expected)
    {
        var i = new Interval("*", 2, new(22, 0), new(8, 0));
        Assert.Equal(expected, Scheduler.Matches(i, Monday.AddHours(hours).AddMinutes(minutes)));
    }
    [Theory]
    [InlineData(7, false)]
    [InlineData(8, true)]
    [InlineData(16, true)]
    [InlineData(17, false)]
    public void Daytime(int hour, bool hidden) =>
        Assert.Equal(hidden, Scheduler.Matches(new("*", 2, new(8, 0), new(17, 0)), Monday.AddHours(hour)));

    [Theory]
    [InlineData("i", false)]
    [InlineData("g", false)]
    [InlineData("*", false)]
    [InlineData("other", true)]
    public void AllDay(string target, bool visible)
    {
        var p = new Profile("Test");
        p.Assignments[Item.Id] = "g";
        p.Intervals.Add(new(target, 2, default, default));
        Assert.Equal(visible, Profiles.Visible(p, Item, Monday.AddHours(19)));
        Assert.True(Profiles.Visible(p, Item, Monday.AddDays(1)));
    }
    [Theory]
    [InlineData(Field.Exe, "edit.exe")]
    [InlineData(Field.Path, "apps/")]
    [InlineData(Field.Title, "DOC")]
    [InlineData(Field.Tooltip, "draft")]
    [InlineData(Field.Name, "itor")]
    public void PriorityAndIsolation(Field field, string text)
    {
        var s = new Settings();
        var p = s.Profiles[0];
        p.Rules.Add(new(field, text, "first"));
        p.Rules.Add(new(field, text, "second"));
        Assert.Equal("first", Profiles.GroupFor(p, Item));
        p.Assignments[Item.Id] = "manual";
        p.Hidden.Add("manual");
        Assert.Equal("manual", Profiles.GroupFor(p, Item));
        Assert.False(Profiles.Visible(p, Item, Monday));
        Assert.True(Profiles.Visible(s.Profiles[1], Item, Monday));
        Assert.Empty(Profiles.GroupFor(s.Profiles[1], Item));
    }
    [Theory]
    [InlineData(" EDIT.exe ", true)]
    [InlineData("editor", true)]
    [InlineData("DRAFT", true)]
    [InlineData("дизайн", true)]
    [InlineData("misc", false)]
    [InlineData("", true)]
    public void Filter(string query, bool result) => Assert.Equal(result, Search.Matches(Item, "Дизайн", query));
}

public class Persistence : IDisposable
{
    readonly string folder = Directory.CreateTempSubdirectory("TrayLoom-").FullName;
    string FileName => Path.Combine(folder, "settings.json");
    public void Dispose() => Directory.Delete(folder, true);

    [Fact]
    public void RoundTrip()
    {
        var store = new Store(FileName);
        var s = store.Load();
        s.AutoHide = false;
        s.HideDelayMs = 1350;
        s.Entries.Add(new("a", "Блокнот") { Star = true });
        s.Groups.Add(new() { Name = "Notes" });
        s.Profiles[1].Assignments["a"] = s.Groups[0].Id;
        s.Profiles[1].Intervals.Add(new("*", 7, new(6, 30), new(16, 0)));
        store.Save(s);
        s.Active = 1;
        store.Save(s);
        var saved = store.Load();
        Assert.False(saved.AutoHide);
        Assert.Equal(1350, saved.HideDelayMs);
        Assert.True(saved.Entries.Single().Star);
        Assert.Equal(saved.Groups.Single().Id, saved.Profiles[saved.Active].Assignments["a"]);
        Assert.Equal(s.Profiles[1].Intervals.Single(), saved.Profiles[1].Intervals.Single());
        Assert.Equal(0, new Store(FileName + ".bak").Load().Active);
        Assert.Empty(Directory.GetFiles(folder, "*.tmp"));
    }

    [Fact]
    public void Migration()
    {
        File.WriteAllText(FileName, """{"Version":1,"Spacing":19}""");
        var saved = new Store(FileName).Load();
        Assert.Equal(2, saved.Version);
        Assert.Equal(19, saved.Gap);
        Assert.True(saved.AutoHide);
        Assert.Equal(500, saved.HideDelayMs);
    }

    [Theory]
    [InlineData("""{"Version":99}""")]
    [InlineData("""{"Version":2,"Profiles":[]}""")]
    [InlineData("""{"Version":2,"Gap":-2}""")]
    [InlineData("""{"Version":2,"HideDelayMs":99}""")]
    [InlineData("""{"Version":2,"HideDelayMs":5001}""")]
    public void RejectInvalid(string json)
    {
        File.WriteAllText(FileName, json);
        Assert.Throws<InvalidDataException>(() => new Store(FileName).Load());
        Assert.Equal(json, File.ReadAllText(FileName));
    }
}
