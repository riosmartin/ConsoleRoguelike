using SadConsole.Configuration;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Screens;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.Utils;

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
    tileMap.AddInhabitant(new Citizen("Karl"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    tileMap.AddInhabitant(new Citizen("Robert"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    tileMap.AddInhabitant(new Citizen("Julius"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    tileMap.AddInhabitant(new Citizen("Bombo"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor)); 
    tileMap.AddInhabitant(new Citizen("Rickard"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    tileMap.AddInhabitant(new Citizen("Stark"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    tileMap.AddInhabitant(new Citizen("Volvo"), tileMap.GetRandomTilePosition(x => x is Tile.StoneFloor));
    Hero hero = new Hero(new ResourceI(8, 10), new ResourceI(5, 5), new ResourceI(2, 2), new ResourceI(500, 500));
    GameState gameState = new GameState(tileMap, hero);
    return new RootScreen(gameState);
}