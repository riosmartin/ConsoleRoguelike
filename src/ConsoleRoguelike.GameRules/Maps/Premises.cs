namespace ConsoleRoguelike.GameRules.Maps;

public record Premises(string Place, Guid Owner, List<Point> Interior, List<Point> Doors, List<Point> Exterior, bool AlwaysOpen)
{
    public bool Contains(Point point) => Interior.Contains(point) || Doors.Contains(point);
}
