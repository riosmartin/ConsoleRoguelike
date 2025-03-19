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
    //Game.Instance.ToggleFullScreen();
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

    tileMap.AddInhabitant(new Citizen("Karl"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Robert"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Julius"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Bombo"), GetRandomEmptyPosition(tileMap)); 
    tileMap.AddInhabitant(new Citizen("Rickard"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Stark"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Volvo"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Karl"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Robert"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Julius"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Bombo"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Rickard"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Stark"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Citizen("Volvo"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Bandit("Vladimir"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Bandit("Rocko"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new Bandit("Malakian"), GetRandomEmptyPosition(tileMap));
    tileMap.AddInhabitant(new ShopTradeStand(wares, new ResourceI(10, 10), new Citizen("TRADER")), new Point(29, 30));
    tileMap.AddInhabitant(hero, new Point(30, 30));

    GameState gameState = new GameState(tileMap, hero);
    return new RootScreen(gameState);
}

Point GetRandomEmptyPosition(TileMap tileMap)
{
    return tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor, x => !tileMap.IsOccupied(x));
}