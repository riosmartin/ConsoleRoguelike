using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// Small worlds for networked games: a 24×12 floor with the players side by side from (1, 1), two wolves and a bunny further away
/// so the NPCs keep doing things, and every hero able to cast Berrycraft (green mana and Green Magic).
/// </summary>
public static class TestGames
{
    public static World CreateWorld(List<string> playerNames)
    {
        return CreateWorld(playerNames, null);
    }

    public static World CreateWorld(List<string> playerNames, Action<World> customize)
    {
        Tile[,] tiles = new Tile[24, 12];
        for (int x = 0; x < 24; x++)
        {
            for (int y = 0; y < 12; y++)
            {
                tiles[x, y] = Tile.StoneFloor;
            }
        }

        TileMap map = new TileMap(tiles);
        List<PlayerCharacter> heroes = new List<PlayerCharacter>();
        for (int i = 0; i < playerNames.Count; i++)
        {
            Hero hero = new Hero(Guid.NewGuid(), playerNames[i], 100, 100);
            hero.AlterResourceMaxValue(CharacterResource.GreenMana, 5, new EventBag());
            hero.AlterResourceCurrentValue(CharacterResource.GreenMana, 5, new EventBag());
            hero.AlterBonusSkill(CharacterSkill.GreenMagic, 10, new EventBag());
            map.AddInhabitant(hero, new Point(1 + i, 1));
            heroes.Add(hero);
        }

        map.AddInhabitant(new Wolf(Guid.NewGuid()), new Point(20, 9));
        map.AddInhabitant(new Wolf(Guid.NewGuid()), new Point(22, 10));
        map.AddInhabitant(new Bunny(Guid.NewGuid()), new Point(14, 6));

        World world = new World(heroes, DemoContent.CreateProperties());
        world.SetMap(map);
        world.Initialize();
        customize?.Invoke(world);
        return world;
    }
}
