using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.Tests.Worlds;

public class WorldTimeTests
{
    [Fact]
    public void StreetlampIlluminatesOnlyItsOwnTileAndEightNeighbors()
    {
        TileMap map = new(new Tile[9, 9]) { HasDaylight = true };
        map.SetTile(4, 4, Tile.LampPost);
        WorldLighting lighting = new();
        lighting.Refresh(map, daylight: false);

        for (int y = 0; y < map.Height; y++)
        for (int x = 0; x < map.Width; x++)
        {
            TileLighting expected = Math.Abs(x - 4) <= 1 && Math.Abs(y - 4) <= 1
                ? TileLighting.Artificial : TileLighting.Darkness;
            Assert.Equal(expected, lighting.At(new Point(x, y)));
        }

        map.SetTile(4, 4, Tile.Hearth);
        lighting.Refresh(map, daylight: false);
        Assert.Equal(TileLighting.Artificial, lighting.At(new Point(7, 4)));
        Assert.Equal(TileLighting.Darkness, lighting.At(new Point(8, 4)));
    }

    [Fact]
    public void FiveCompletedRoundsAdvanceOneMinuteInContinuousTime()
    {
        TestPlayer first = new("Ana");
        TestPlayer second = new("Bo");
        World world = new TestWorldBuilder().WithHero(first, new Point(2, 2)).WithPlayer(second, new Point(3, 2)).Build();
        world.SetTimeMode(TimeMode.Continuous);
        GameEngine engine = new(world);
        for (int i = 0; i < 4; i++)
            engine.Tick(new EventBag());
        Assert.Equal("08:00", world.Clock);
        engine.Tick(new EventBag());
        Assert.Equal("08:01", world.Clock);
        Assert.Equal(5, world.CurrentRound);
    }

    [Fact]
    public void NightVisibilityUsesLightingAndRespectsWalls()
    {
        TestPlayer hero = new("Ana");
        World world = new TestWorldBuilder().WithSize(24, 24).WithHero(hero, new Point(10, 10)).Build();
        world.CurrentMap.HasDaylight = true;
        Point distant = new(15, 10);
        Assert.True(world.CanSee(hero, distant));
        world.AdvanceRounds(12 * WorldClock.RoundsPerHour, new EventBag());
        Assert.Equal("20:00", world.Clock);
        Assert.False(world.CanSee(hero, distant));
        world.CurrentMap.SetTile(distant.X, distant.Y, Tile.LampPost);
        Assert.True(world.CanSee(hero, distant));
        Assert.Equal(TileLighting.Artificial, world.Lighting.At(distant));
        world.CurrentMap.SetTile(13, 10, Tile.StoneWall);
        Assert.False(world.CanSee(hero, distant));
        world.CurrentMap.SetTile(13, 10, Tile.StoneFloor);
        world.CurrentMap.SetTile(distant.X, distant.Y, Tile.StoneFloor);
        world.AdvanceRounds(10 * WorldClock.RoundsPerHour, new EventBag());
        Assert.Equal("06:00", world.Clock);
        Assert.True(world.CanSee(hero, distant));
    }
}
