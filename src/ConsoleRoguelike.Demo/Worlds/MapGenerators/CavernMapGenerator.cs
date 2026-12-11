using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Worlds.MapGenerators;

/// <summary>
/// A cavern of tight passages, mostly 2 or 3 tiles wide. Nodes scattered over the map are connected by a minimum spanning tree
/// plus some loops, each connection is carved by a wandering tunnel, and the places where tunnels merged are narrowed.
/// </summary>
public class CavernMapGenerator : BaseMapGenerator
{
    private const int NodeCellWidth = 12;
    private const int NodeCellHeight = 9;
    private const double LoopMaxDistance = 15;
    private const double LoopChance = 0.12;
    private const double SidestepChance = 0.15;
    private const int NarrowBrushSize = 2;
    private const int WideBrushSize = 3;
    private const double NarrowBrushChance = 0.65;
    private const int OpenBlockSize = WideBrushSize + 1;

    public CavernMapGenerator(int width, int height, Random random) : base(width, height, random, new Point(30, 20))
    {

    }

    protected override Tile FillingTile => Tile.CavernWall;

    protected override void Build()
    {
        List<Point> nodes = CreateNodes();

        foreach ((Point origin, Point destination) in ConnectNodes(nodes))
        {
            CarveTunnel(origin, destination);
        }

        NarrowOpenBlocks();
    }

    private List<Point> CreateNodes()
    {
        int columns = (_width - 4) / NodeCellWidth;
        int rows = Math.Max(2, (_height - 4) / NodeCellHeight);
        double cellWidth = (_width - 6) / (double)columns;
        double cellHeight = (_height - 6) / (double)rows;
        List<Point> nodes = new List<Point>();

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                //Nodes stay away from the edges of their cell, so they are never too close to each other.
                nodes.Add(new Point((int)(2 + cellWidth * (column + 0.2 + 0.6 * _random.NextDouble())),
                                    (int)(2 + cellHeight * (row + 0.2 + 0.6 * _random.NextDouble()))));
            }
        }

        return nodes;
    }

    private List<(Point, Point)> ConnectNodes(List<Point> nodes)
    {
        List<(Point, Point)> connections = new List<(Point, Point)>();
        List<Point> connectedNodes = new List<Point> { nodes.First() };
        List<Point> pendingNodes = nodes.Skip(1).ToList();

        while (pendingNodes.Any())
        {
            //The distances are altered a bit so the tree isn't always the most obvious one.
            (Point origin, Point destination) = connectedNodes.SelectMany(x => pendingNodes.Select(y => (x, y)))
                                                              .OrderBy(x => x.x.Distance(x.y) * (0.7 + 0.6 * _random.NextDouble()))
                                                              .First();
            connections.Add((origin, destination));
            connectedNodes.Add(destination);
            pendingNodes.Remove(destination);
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            for (int j = i + 1; j < nodes.Count; j++)
            {
                bool areConnected = connections.Contains((nodes[i], nodes[j])) || connections.Contains((nodes[j], nodes[i]));
                if (!areConnected && nodes[i].Distance(nodes[j]) < LoopMaxDistance && Chance(LoopChance))
                    connections.Add((nodes[i], nodes[j]));
            }
        }

        return connections;
    }

    private void CarveTunnel(Point origin, Point destination)
    {
        Point position = origin;
        int brushSize = NarrowBrushSize;
        int stepsWithBrush = 0;

        Carve(position, brushSize);
        while (position != destination)
        {
            if (stepsWithBrush-- <= 0)
            {
                brushSize = Chance(NarrowBrushChance) ? NarrowBrushSize : WideBrushSize;
                stepsWithBrush = RandomInt(3, 7);
            }

            position = GetNextTunnelPosition(position, destination);
            Carve(position, brushSize);
        }
    }

    private Point GetNextTunnelPosition(Point position, Point destination)
    {
        Point delta = destination - position;
        int horizontalDistance = Math.Abs(delta.X);
        int verticalDistance = Math.Abs(delta.Y);

        if (Chance(SidestepChance))
        {
            int sidestep = Chance(0.5) ? 1 : -1;
            return horizontalDistance > verticalDistance
                ? new Point(position.X, Math.Clamp(position.Y + sidestep, 1, _height - OpenBlockSize))
                : new Point(Math.Clamp(position.X + sidestep, 1, _width - OpenBlockSize), position.Y);
        }

        if (_random.NextDouble() * (horizontalDistance + verticalDistance) < horizontalDistance)
            return position + new Point(Math.Sign(delta.X), 0);

        return position + new Point(0, Math.Sign(delta.Y));
    }

    private void Carve(Point position, int size)
    {
        foreach (Point carvedPosition in new Rectangle(position.X, position.Y, size, size).Positions())
        {
            if (IsInsideBorder(carvedPosition))
                SetTile(carvedPosition, Tile.CavernFloor);
        }
    }

    /// <summary>
    /// Tunnels that run side by side merge into wide areas. Each block wider than a tunnel gets one of its tiles filled,
    /// as long as that doesn't disconnect anything nor leaves a passage 1 tile wide.
    /// </summary>
    private void NarrowOpenBlocks()
    {
        for (int row = 1; row < _height - OpenBlockSize; row++)
        {
            for (int column = 1; column < _width - OpenBlockSize; column++)
            {
                Rectangle block = new Rectangle(column, row, OpenBlockSize, OpenBlockSize);
                if (IsOpen(block))
                    TryNarrow(block);
            }
        }
    }

    private void TryNarrow(Rectangle block)
    {
        foreach (Point position in Shuffle(block.Positions()))
        {
            if (!CanBeFilledWithoutDisconnecting(position))
                continue;

            SetTile(position, Tile.CavernWall);
            if (PointExtensions.NeighborDirections.Select(x => position + x).Where(IsFloor).All(IsInPassage))
                return;

            SetTile(position, Tile.CavernFloor);
        }
    }

    //True when the position touches a wall and its floor neighbors form a single group around it.
    private bool CanBeFilledWithoutDisconnecting(Point position)
    {
        int groups = 0;
        for (int i = 0; i < PointExtensions.NeighborDirections.Length; i++)
        {
            if (IsFloor(position + PointExtensions.NeighborDirections[i]) && !IsFloor(position + PointExtensions.NeighborDirections[(i + 1) % PointExtensions.NeighborDirections.Length]))
                groups++;
        }

        return groups == 1;
    }

    //True when the position belongs to an open block at least as wide as the narrowest tunnel.
    private bool IsInPassage(Point position)
    {
        return new Rectangle(position.X - 1, position.Y - 1, NarrowBrushSize, NarrowBrushSize).Positions()
                   .Any(x => IsOpen(new Rectangle(x.X, x.Y, NarrowBrushSize, NarrowBrushSize)));
    }

    private bool IsOpen(Rectangle area)
    {
        return area.Positions().All(IsFloor);
    }

    private bool IsFloor(Point position)
    {
        return GetTile(position) is Tile.CavernFloor;
    }
}
