using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public record ProjectilePath(List<Point> Cells, Point? Blocker, TileInhabitant ImpactTarget, bool Uncertain)
{
    public static ProjectilePath Trace(World world, Point origin, Point target, bool knownOnly = false)
    {
        TileMap map = world.CurrentMap;
        List<Point> cells = new();
        bool uncertain = false;
        Point previous = origin;
        foreach (Point cell in Line(origin, target))
        {
            if (map.IsOutOfBounds(cell))
                break;
            if (knownOnly && map.GetVisibility(cell) != TileVisibility.Visible)
            {
                cells.Add(cell);
                uncertain = true;
                break;
            }

            cells.Add(cell);
            if (previous.X != cell.X && previous.Y != cell.Y &&
                BlocksTerrain(new Point(previous.X, cell.Y)) && BlocksTerrain(new Point(cell.X, previous.Y)))
                return new ProjectilePath(cells, cell, null, uncertain);

            TileInhabitant inhabitant = knownOnly ? world.GetKnownInhabitantAt(cell) : map.GetInhabitantAt(cell);
            if (BlocksTerrain(cell))
                return new ProjectilePath(cells, cell, null, uncertain);
            if (inhabitant is Character || inhabitant is { BlocksVision: true } || inhabitant is { AllowsItemBeneath: false } ||
                cell == target && inhabitant?.CanBeAttacked() == true)
                return new ProjectilePath(cells, cell, inhabitant, uncertain);

            previous = cell;
        }
        return new ProjectilePath(cells, null, null, uncertain);

        bool BlocksTerrain(Point point) => map.IsOutOfBounds(point) ||
            (!knownOnly || map.GetVisibility(point) == TileVisibility.Visible) &&
            !map.GetTile(point).IsWalkable() && map.GetTile(point) != Tile.Water;
    }

    public static IEnumerable<Point> Line(Point origin, Point target)
    {
        int x = origin.X, y = origin.Y;
        int dx = Math.Abs(target.X - x), dy = -Math.Abs(target.Y - y);
        int sx = x < target.X ? 1 : -1, sy = y < target.Y ? 1 : -1;
        int error = dx + dy;
        while (x != target.X || y != target.Y)
        {
            int doubled = 2 * error;
            if (doubled >= dy)
            {
                error += dy;
                x += sx;
            }
            if (doubled <= dx)
            {
                error += dx;
                y += sy;
            }
            yield return new Point(x, y);
        }
    }
}
