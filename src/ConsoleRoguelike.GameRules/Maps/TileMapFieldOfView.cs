namespace ConsoleRoguelike.GameRules.Maps;

/// <summary>
/// Symmetric shadowcasting: each quadrant around the origin is scanned row by row, moving away from it,
/// while tracking the range of slopes that is still in view. Between two tiles that don't block vision
/// the result is symmetric: if one sees the other, the other sees it back.
/// </summary>
public class TileMapFieldOfView
{
    private static readonly Point _up = new Point(0, -1);
    private static readonly Point _down = new Point(0, 1);
    private static readonly Point _left = new Point(-1, 0);
    private static readonly Point _right = new Point(1, 0);

    private readonly TileMap _tileMap;

    public TileMapFieldOfView(TileMap tileMap)
    {
        _tileMap = tileMap;
    }

    public HashSet<Point> GetVisibleTiles(Point origin, int range)
    {
        HashSet<Point> visibleTiles = new HashSet<Point> { origin };
        HashSet<Point> blockingInhabitants = _tileMap.Inhabitants.Values.Where(x => x.Object.BlocksVision).Select(x => x.Position).ToHashSet();

        ScanQuadrant(origin, range, _up, _right, blockingInhabitants, visibleTiles);
        ScanQuadrant(origin, range, _down, _right, blockingInhabitants, visibleTiles);
        ScanQuadrant(origin, range, _left, _down, blockingInhabitants, visibleTiles);
        ScanQuadrant(origin, range, _right, _down, blockingInhabitants, visibleTiles);

        return visibleTiles;
    }

    private void ScanQuadrant(Point origin, int range, Point depthDirection, Point columnDirection, HashSet<Point> blockingInhabitants, HashSet<Point> visibleTiles)
    {
        Stack<Row> pendingRows = new Stack<Row>();
        pendingRows.Push(new Row(1, new Slope(-1, 1), new Slope(1, 1)));

        while (pendingRows.Any())
        {
            Row row = pendingRows.Pop();
            if (row.Depth > range)
                continue;

            Slope start = row.Start;
            bool? previousBlocksVision = null;

            for (int column = GetFirstColumn(row); column <= GetLastColumn(row); column++)
            {
                Point position = origin + depthDirection * row.Depth + columnDirection * column;
                bool blocksVision = BlocksVision(position, blockingInhabitants);

                if ((blocksVision || IsCenterInView(row.Depth, column, start, row.End)) && IsInRange(row.Depth, column, range) && !_tileMap.IsOutOfBounds(position))
                    visibleTiles.Add(position);

                Slope leftEdge = new Slope(2 * column - 1, 2 * row.Depth);

                if (previousBlocksVision == true && !blocksVision)
                    start = leftEdge;

                if (previousBlocksVision == false && blocksVision)
                    pendingRows.Push(new Row(row.Depth + 1, start, leftEdge));

                previousBlocksVision = blocksVision;
            }

            if (previousBlocksVision == false)
                pendingRows.Push(new Row(row.Depth + 1, start, row.End));
        }
    }

    private bool BlocksVision(Point position, HashSet<Point> blockingInhabitants)
    {
        return _tileMap.IsOutOfBounds(position) || _tileMap.GetTile(position).BlocksVision() || blockingInhabitants.Contains(position);
    }

    private static bool IsInRange(int depth, int column, int range)
    {
        //Same as distance <= range + 0.5, which gives a rounder area than distance <= range.
        return depth * depth + column * column <= range * (range + 1);
    }

    private static bool IsCenterInView(int depth, int column, Slope start, Slope end)
    {
        return column * start.Denominator >= depth * start.Numerator && column * end.Denominator <= depth * end.Numerator;
    }

    //depth * start, rounded to the nearest column (ties up).
    private static int GetFirstColumn(Row row)
    {
        return FloorDivide(2 * row.Depth * row.Start.Numerator + row.Start.Denominator, 2 * row.Start.Denominator);
    }

    //depth * end, rounded to the nearest column (ties down).
    private static int GetLastColumn(Row row)
    {
        return -FloorDivide(row.End.Denominator - 2 * row.Depth * row.End.Numerator, 2 * row.End.Denominator);
    }

    private static int FloorDivide(int dividend, int divisor)
    {
        return (int)Math.Floor((double)dividend / divisor);
    }

    //Slopes are kept as fractions because rounding errors would break the symmetry.
    private record struct Slope(int Numerator, int Denominator);

    private record struct Row(int Depth, Slope Start, Slope End);
}
