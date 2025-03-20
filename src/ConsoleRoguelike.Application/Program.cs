using SadConsole.Configuration;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Events;
using RandomNameGeneratorLibrary;
using ConsoleRoguelike.Demo.Characters;

Settings.WindowTitle = "SadConsole Game";

// Configure how SadConsole starts up
Builder configuration = new Builder()
    .SetScreenSize(RootScreen.ScreenSize.X, RootScreen.ScreenSize.Y)
    .SetStartingScreen(CreateStartingScreen)
    .IsStartingScreenFocused(true)
    ;

// Setup the engine and start the game
Game.Create(configuration);
Game.Instance.Run();
Game.Instance.Dispose();

IScreenObject CreateStartingScreen(GameHost host)
{
    Game.Instance.ToggleFullScreen();
    MapGenerator mapGenerator = new MapGenerator();
    TileMap tileMap = mapGenerator.Generate(160, 70);
    ItemContainer wares = new ItemContainer();

    wares.AddItem(new Apple());
    wares.AddItem(new Apple());
    wares.AddItem(new Apple());
    wares.AddItem(new PlateArmor());
    wares.AddItem(new LeatherArmor());
    wares.AddItem(new LongSword());

    Hero hero = new Hero(10, 2);
    //hero.AlterSkill(CharacterSkill.Persuasion, 100, new EventBag());
    ShortSword sword1 = new ShortSword(100);
    sword1.AddMutator(new AttributeMutator(CharacterAttribute.Strength, 1));
    sword1.AddMutator(new AttributeMutator(CharacterAttribute.Vitality, 2));
    sword1.AddMutator(new AttributeMutator(CharacterAttribute.Agility, -1));
    hero.AddItem(sword1);
    hero.AddItem(new Apple());
    hero.AddItem(new Apple());
    hero.AddItem(new Apple());
    hero.AddItem(new ShortSword(80));
    hero.AddItem(new ShortSword(60));
    hero.AddItem(new ShortSword(40));
    hero.AddItem(new ShortSword(20));
    hero.AddItem(new LeatherArmor());
    hero.AddItem(new LongSword(40));
    hero.AddItem(new PlateArmor());
    hero.AddItem(new PlateArmor());
    hero.AddItem(new Apple());
    hero.AddItem(new Apple());
    hero.AddItem(new PlateArmor());
    hero.AddItem(new LongSword(50));
    hero.AddItem(new LongSword(75));
    Random rnd = new Random();
    for (int i = 0; i < rnd.Next(10, 20); i++)
    {
        CreateAndSpawnCitizen(tileMap);
    }

    for (int i = 0; i < rnd.Next(2, 4); i++)
    {
        CreateAndSpawnBandit(tileMap);
    }

    tileMap.AddInhabitant(new ShopTradeStand(wares, new ResourceI(10, 10), new Citizen("TRADER")), new Point(29, 30));
    tileMap.AddInhabitant(hero, new Point(30, 30));

    World world = new World(tileMap, hero);
    return new RootScreen(world);
}

void CreateAndSpawnCitizen(TileMap tileMap)
{
    Random rnd = new Random();
    IPersonNameGenerator nameGenerator = new PersonNameGenerator();
    Citizen citizen = new Citizen(nameGenerator.GenerateRandomFirstName());
    for (int i = 0; i < rnd.Next(3, 8); i++)
    {
        citizen.AddItem(new Apple());
    }
    tileMap.AddInhabitant(citizen, GetRandomEmptyPosition(tileMap));
}

void CreateAndSpawnBandit(TileMap tileMap)
{
    Random rnd = new Random();
    IPersonNameGenerator nameGenerator = new PersonNameGenerator();
    Bandit bandit = new Bandit(nameGenerator.GenerateRandomFirstName());
    for (int i = 0; i < rnd.Next(3, 8); i++)
    {
        bandit.AddItem(new ShortSword());
    }
    tileMap.AddInhabitant(bandit, GetRandomEmptyPosition(tileMap));
}

Point GetRandomEmptyPosition(TileMap tileMap)
{
    return tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor, x => !tileMap.IsOccupied(x));
}