using SadConsole.Configuration;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Items;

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
    Hero hero = new Hero(new ResourceI(8, 10), new ResourceI(5, 5), new ResourceI(2, 2), new ResourceI(500, 500));
    hero.AddItem(new ShortSword(100));
    hero.AddItem(new ShortSword(80));
    hero.AddItem(new ShortSword(60));
    hero.AddItem(new ShortSword(40)); 
    hero.AddItem(new ShortSword(20));
    hero.AddItem(new LeatherArmor());
    GameState gameState = new GameState(tileMap, hero);
    return new RootScreen(gameState);
}

Point GetRandomEmptyPosition(TileMap tileMap)
{
    return tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor, x => !tileMap.IsOccupied(x));
}