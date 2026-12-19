using ConsoleRoguelike.Shared;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Worlds;

public static class DailyWorldUpdate
{
    public static void Process(World world, EventBag events)
    {
        if (world.MinuteOfDay == WorldClock.WarningMinute)
        {
            foreach (PlayerCharacter player in world.GetLivingPlayers())
                if (world.CurrentMap.Premises.Any(x => !x.AlwaysOpen && x.Contains(world.CurrentMap.GetInhabitantPosition(player))))
                    events.AddEvent(new ShopClosingSoonEvent(player));
            return;
        }

        if (world.MinuteOfDay is not (WorldClock.OpeningMinute or WorldClock.ClosingMinute))
            return;

        bool morning = world.MinuteOfDay == WorldClock.OpeningMinute;
        MapPopulator populator = new(world, Random.Shared);
        foreach (TileMap map in world.GetMaps())
        {
            bool changed = map != world.CurrentMap && (map.Premises.Count > 0 || morning && map.PopulationRules.Count > 0)
                && world.TakeExpiredInhabitants(map).Count > 0;
            if (morning)
            {
                changed |= RegenerateResources(world, map);
                foreach (BaseTrader trader in map.Inhabitants.Values.Select(x => x.Object).OfType<BaseTrader>())
                {
                    if (world.Properties.HumanoidBlueprints.GetValueOrDefault(trader.GetType()) is BaseTraderBlueprint blueprint)
                    {
                        Restock(trader, blueprint, world, map == world.CurrentMap ? events : new EventBag());
                        changed = true;
                    }
                }

                if (map != world.CurrentMap && map.PopulationRules.Count > 0)
                {
                    changed |= populator.Replenish(map);
                }
            }

            foreach (Premises premises in map.Premises.Where(x => !x.AlwaysOpen))
            {
                if (morning)
                    Open(map, premises);
                else
                    Close(world, map, premises, events);
                changed = true;
            }

            if (changed)
                events.AffectedMaps.Add(map);
        }
    }

    private static bool RegenerateResources(World world, TileMap map)
    {
        if (map.DepletedResources.Count == 0) return false;
        var depletedSites = map.DepletedResources.Select(x => x.Position).ToHashSet();
        bool changed = false;
        foreach (DepletedResource depleted in map.DepletedResources.ToList())
        {
            Type type = GameRules.States.StateTypes.Resolve(depleted.NodeType);
            Point[] candidates = new Rectangle(0, 0, map.Width, map.Height).Positions()
                .Where(x => !depletedSites.Contains(x) && !map.IsOccupied(x) && !map.IsNextToExit(x) &&
                    map.GetTransitionAt(x) is null && !map.Premises.Any(p => p.Contains(x)))
                .Where(x => IsResourceSite(map, x, type))
                .Where(x => map != world.CurrentMap || world.GetLivingPlayers().All(p => map.GetInhabitantPosition(p).Distance(x) > 4))
                .ToArray();
            if (candidates.Length == 0) continue;
            var node = (TileInhabitant)Activator.CreateInstance(type, Guid.NewGuid());
            map.AddInhabitant(node, candidates[Random.Shared.Next(candidates.Length)]);
            map.DepletedResources.Remove(depleted);
            changed = true;
        }
        return changed;
    }

    private static bool IsResourceSite(TileMap map, Point point, Type type)
    {
        Tile tile = map.GetTile(point);
        if (type == typeof(Inhabitants.Resources.Tree))
            return tile is Tile.GrassFloor or Tile.ForestFloor;
        if (type == typeof(Inhabitants.Resources.SmallFishingSpot) || type == typeof(Inhabitants.Resources.BigFishingSpot))
            return tile == Tile.Water && PointExtensions.OrthogonalDirections.Any(d => map.IsWalkable(point + d));
        return tile == Tile.CavernWall && PointExtensions.OrthogonalDirections.Any(d => !map.IsOutOfBounds(point + d) && map.GetTile(point + d) == Tile.CavernFloor);
    }

    private static void Restock(BaseTrader trader, BaseTraderBlueprint blueprint, World world, EventBag events)
    {
        List<Item> stock = blueprint.CreateStock(world);
        foreach (Item item in trader.GetItemsForSale())
            trader.RemoveItem(item);
        foreach (Item item in stock)
            trader.AddItem(item);
        if (trader.Gold < blueprint.GoldReserve)
            trader.AlterGold(blueprint.GoldReserve - trader.Gold, events);
    }

    private static void Open(TileMap map, Premises premises)
    {
        foreach (Point door in premises.Doors)
        {
            Tile tile = map.GetTile(door);
            if (tile == Tile.ClosedDoor || tile == Tile.ClosedWoodenDoor)
                map.SetTile(door.X, door.Y, tile == Tile.ClosedDoor ? Tile.Door : Tile.WoodenDoor);
        }
    }

    private static void Close(World world, TileMap map, Premises premises, EventBag events)
    {
        List<Character> visitors = map.Inhabitants.Values.Where(x => x.Object.Id != premises.Owner && premises.Contains(x.Position))
            .Select(x => x.Object).OfType<Character>().ToList();
        if (visitors.Count > 0)
        {
            HashSet<Point> visited = premises.Exterior.ToHashSet();
            Queue<Point> pending = new(premises.Exterior);
            List<Point> landings = new();
            Point[] directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
            while (pending.TryDequeue(out Point point) && landings.Count < visitors.Count)
            {
                if (!map.IsWalkable(point) || map.Premises.Any(x => x.Contains(point)) || map.GetTransitionAt(point) is not null)
                    continue;
                if (!map.IsOccupied(point) && !map.IsNextToExit(point) && map.GetTile(point) is not (Tile.Door or Tile.WoodenDoor))
                    landings.Add(point);
                foreach (Point next in directions.Select(x => point + x).Where(visited.Add))
                    pending.Enqueue(next);
            }
            if (landings.Count < visitors.Count)
            {
                //An obstructed street may leave the nearest exterior without enough room.
                IEnumerable<Point> fallback = new Rectangle(0, 0, map.Width, map.Height).Positions()
                    .Where(x => map.IsWalkable(x) && !map.IsOccupied(x) && !map.IsNextToExit(x)
                        && map.GetTransitionAt(x) is null && map.GetTile(x) is not (Tile.Door or Tile.WoodenDoor)
                        && !map.Premises.Any(site => site.Contains(x)) && !landings.Contains(x))
                    .OrderBy(x => premises.Exterior.Min(door => (door.X - x.X) * (door.X - x.X) + (door.Y - x.Y) * (door.Y - x.Y)));
                landings.AddRange(fallback.Take(visitors.Count - landings.Count).ToList());
            }
            if (landings.Count != visitors.Count)
            {
                System.Diagnostics.Trace.TraceWarning($"No exterior landing positions for {premises.Place}");
                return;
            }
            for (int i = 0; i < visitors.Count; i++)
            {
                Character visitor = visitors[i];
                Point old = map.GetInhabitantPosition(visitor);
                map.MoveInhabitant(visitor, landings[i]);
                if (map == world.CurrentMap)
                {
                    events.AddEvent(new CharacterTeleportedEvent(visitor, old, landings[i]));
                    if (visitor is PlayerCharacter player)
                    {
                        player.SetNextAction(null);
                        events.AddEvent(new ShopClosedEvent(player));
                    }
                }
            }
        }

        foreach (Point door in premises.Doors)
        {
            Tile tile = map.GetTile(door);
            if (tile == Tile.Door || tile == Tile.WoodenDoor)
                map.SetTile(door.X, door.Y, tile == Tile.Door ? Tile.ClosedDoor : Tile.ClosedWoodenDoor);
        }
    }
}
