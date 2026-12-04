using System.Net;
using UFC.Events.Manager.API.Enums;

namespace UFC.Events.Manager.API.Entities;

public sealed class UFCEvent
{
    public int? Id { get; init; }
    
    public required string Name { get; init; }
    
    public required UFCEventType Type { get; init; }
    
    public int? Number { get; init; }

    public List<UFCFight> Fights { get; init; } = [];
    
    public required DateOnly Date { get; init; }
    
    public required string City { get; init; }
    
    public required string Country { get; init; }
    
    public required string Arena { get; init; }
    
    public required DateTime PreliminaryCardStartTime { get; init; }
    
    public required DateTime MainCardStartTime { get; init; }

    public string Title()
    {
        if (Type == UFCEventType.FightNight)
            return $"UFC Fight Night - {Name}";
        
        return $"UFC {Number} - {Name}";
    }
    
    public string Description()
    {
        string header = $"{Arena}, {City}, {Country}. Prelims start at {PreliminaryCardStartTime:t}, Main Card at {MainCardStartTime:t}.";

        IEnumerable<string> sections = FightsBySegment().Select(segment =>
            $"\n\n{segment.First().SegmentName()}\n{string.Join("\n", segment.Select(fight => fight.Title()))}");

        return header + string.Concat(sections);
    }

    public string HtmlDescription()
    {
        string header = $"<h2>{Encode(Title())}</h2>"
                        + $"<p>{Encode($"{Arena}, {City}, {Country}")}<br>"
                        + $"Prelims start at {PreliminaryCardStartTime:t}, Main Card at {MainCardStartTime:t}.</p>";

        IEnumerable<string> sections = FightsBySegment().Select(segment =>
            $"<h3>{segment.First().SegmentName()}</h3>"
            + $"<ul>{string.Concat(segment.Select(fight => $"<li>{Encode(fight.Title())}</li>"))}</ul>");

        return header + string.Concat(sections);
    }

    private IEnumerable<IGrouping<UFCCardSegment?, UFCFight>> FightsBySegment() =>
        Fights.GroupBy(fight => fight.CardSegment).OrderBy(segment => segment.Key ?? (UFCCardSegment)int.MaxValue);

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}