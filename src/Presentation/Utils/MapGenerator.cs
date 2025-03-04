using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;

namespace ConsoleRoguelike.Utils;

public class MapGenerator
{
    private readonly Random _random = new Random();

    public TileMap Generate(int width, int height) 
    {
        Point mapSize = new Point(width, height);

        int houseCount = 10;
        int treeCount = 100;

        Tile[,] tiles = new Tile[width, height];

        for (int col = 0; col < width; col++)
        {
            for (int row = 0; row < height; row++)
            {
                tiles[col, row] = Tile.Grass;
            }
        }


        for (int i = 0; i < houseCount; i++)
        {
            int tries = 0;
            while (tries < 1000)
            {
                if (TryBuildHouse(tiles, mapSize, new Point(_random.Next(8, 13), _random.Next(5, 10))))
                    tries = 1000;
                else
                    tries++;
            }
        }

        for (int i = 0; i < treeCount; i++)
        {
            int tries = 0;
            while (tries < 1000)
            {
                if (TryBuildTree(tiles, mapSize))
                    tries = 1000;
                else
                    tries++;

            }
        }

        return new TileMap(tiles, new List<MapObject<TileInhabitant>>(), new List<MapObject<Item>>());
    }

    private bool TryBuildHouse(Tile[,] tiles, Point mapSize, Point size)
    {
        Point position = new Point(_random.Next(2, mapSize.X - size.X - 2), _random.Next(2, mapSize.Y - size.Y - 2));

        for (int col = position.X - 1; col < position.X + size.X + 1; col++)
        {
            for (int row = position.Y; row < position.Y + size.Y; row++)
            {
                if (tiles[col, row] == Tile.Wall || tiles[col, row] == Tile.StoneFloor)
                    return false;
            }
        }

        for (int col = position.X; col < position.X + size.X; col++)
        {
            for (int row = position.Y; row < position.Y + size.Y; row++)
            {
                if (col == position.X || col == position.X + size.X - 1 || row == position.Y || row == position.Y + size.Y - 1)
                    tiles[col, row] = Tile.Wall;
                else
                    tiles[col, row] = Tile.StoneFloor;
            }
        }

        Point doorLocation = default;
        //Build Door
        if (_random.Next(2) == 0) //Vertical Door
        {
            if (_random.Next(2) == 0) //Left Door
                doorLocation = new Point(position.X, _random.Next(position.Y + 2, position.Y + size.Y - 2));
            else //Right Door
                doorLocation = new Point(position.X + size.X - 1, _random.Next(position.Y + 2, position.Y + size.Y - 2));
        } 
        else //Horizontal Door
        {

            if (_random.Next(2) == 0) //Top Door
                doorLocation = new Point(_random.Next(position.X + 2, position.X + size.X - 2), position.Y);
            else //Bottom Door
                doorLocation = new Point(_random.Next(position.X + 2, position.X + size.X - 2), position.Y + size.Y - 1);
        }
        tiles[doorLocation.X, doorLocation.Y] = Tile.StoneFloor;

        return true;
    }

    private bool TryBuildTree(Tile[,] tiles, Point mapSize)
    {
        Point point = new Point(_random.Next(0, mapSize.X - 1), _random.Next(0, mapSize.Y - 1));
        if (tiles[point.X, point.Y] is not Tile.Grass)
            return false;

        tiles[point.X, point.Y] = Tile.Tree;

        return true;
    }
}