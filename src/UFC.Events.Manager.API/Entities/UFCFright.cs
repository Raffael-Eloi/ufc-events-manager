using UFC.Events.Manager.API.Enums;

namespace UFC.Events.Manager.API.Entities;

public sealed class UFCFight
{
    public required string RedFighter { get; init; }

    public required string BlueFighter { get; init; }

    public required string WeightClass { get; init; }
    
    public required UFCCardSegment CardSegment { get; init; }

    public string Title() => $"{RedFighter} x {BlueFighter} - {WeightClass}";

    public string SegmentName()
    {
        if (CardSegment == UFCCardSegment.MainCard)
            return "Main Card";

        if (CardSegment == UFCCardSegment.Prelims)
            return "Prelims";

        if (CardSegment == UFCCardSegment.EarlyPrelims)
            return "Early Prelims";

        return "Unknown";
    }
}