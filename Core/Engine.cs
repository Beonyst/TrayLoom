namespace TrayLoom;

public static class Scheduler
{
    public static bool Matches(Interval i, DateTime local)
    {
        var time = TimeOnly.FromDateTime(local);
        var day = (int)local.DayOfWeek;
        if (i.Start < i.End && (time < i.Start || time >= i.End)) return false;
        if (i.Start > i.End)
        {
            if (time >= i.End && time < i.Start) return false;
            if (time < i.End) day = (day + 6) % 7;
        }
        return (i.Days & (1 << day)) != 0;
    }
}

public static class Profiles
{
    public static string GroupFor(Profile p, Entry item)
    {
        if (p.Assignments.TryGetValue(item.Id, out var manual)) return manual;
        foreach (var r in p.Rules)
        {
            var value = r.Field switch
            {
                Field.Exe => item.Exe,
                Field.Path => item.Path,
                Field.Title => item.Title,
                Field.Tooltip => item.Tooltip,
                _ => item.Name
            };
            if (value.Contains(r.Contains, StringComparison.OrdinalIgnoreCase)) return r.GroupId;
        }
        return "";
    }

    public static bool Visible(Profile p, Entry item, DateTime now)
    {
        var group = GroupFor(p, item);
        return !p.Hidden.Contains(item.Id) && !p.Hidden.Contains(group) &&
            !p.Intervals.Any(i => (i.Target == "*" || i.Target == group || i.Target == item.Id)
                && Scheduler.Matches(i, now));
    }
}

public static class Search
{
    public static bool Matches(Entry e, string group, string query) =>
        string.Join('\n', e.Name, e.Exe, e.Tooltip, e.Title, group)
            .Contains(query.Trim(), StringComparison.OrdinalIgnoreCase);
}
