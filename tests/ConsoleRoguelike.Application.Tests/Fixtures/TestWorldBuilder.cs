using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Builds a small walkable <see cref="World"/> for the UI tests, with a Demo <see cref="Hero"/> and inhabitants at chosen positions.
/// Characters are queued for turns in the order they are added (the hero first).
/// </summary>
public class TestWorldBuilder
{
    private readonly List<(TileInhabitant Inhabitant, Point Position)> _inhabitants = new List<(TileInhabitant, Point)>();
    private readonly List<(Point Position, Tile Tile)> _tiles = new List<(Point, Tile)>();
    private readonly List<PlayerCharacter> _otherPlayers = new List<PlayerCharacter>();
    // Larger than the map viewport at every zoom, so the camera follows the hero as in the real game (smaller maps are shown centered).
    private int _width = 200;
    private int _height = 60;

    public Hero Hero { get; } = new Hero(Guid.NewGuid(), "Hero", 100);
    public Point HeroPosition { get; private set; } = new Point(5, 5);

    public TestWorldBuilder WithSize(int width, int height)
    {
        _width = width;
        _height = height;
        return this;
    }

    public TestWorldBuilder WithHeroAt(Point position)
    {
        HeroPosition = position;
        return this;
    }

    public TestWorldBuilder WithInhabitant(TileInhabitant inhabitant, Point position)
    {
        _inhabitants.Add((inhabitant, position));
        return this;
    }

    /// <summary>
    /// Another player, after the hero in the world's players (so in the next slot), placed like any other inhabitant.
    /// </summary>
    public TestWorldBuilder WithPlayer(PlayerCharacter player, Point position)
    {
        _otherPlayers.Add(player);
        return WithInhabitant(player, position);
    }

    public TestWorldBuilder WithTile(Point position, Tile tile)
    {
        _tiles.Add((position, tile));
        return this;
    }

    public World Build()
    {
        Tile[,] tiles = new Tile[_width, _height];
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                tiles[x, y] = Tile.StoneFloor;
            }
        }
        foreach ((Point position, Tile tile) in _tiles)
        {
            tiles[position.X, position.Y] = tile;
        }

        TileMap map = new TileMap(tiles);
        map.AddInhabitant(Hero, HeroPosition);
        foreach ((TileInhabitant inhabitant, Point position) in _inhabitants)
        {
            map.AddInhabitant(inhabitant, position);
        }

        WorldProperties properties = new WorldProperties(new CharacterAbilities(DemoTypes.ConcreteTypesOf<CharacterAbility>().Cast<object[]>().Select(x => (CharacterAbility)Activator.CreateInstance((Type)x[0])).ToDictionary(x => x.GetType(), x => x)),
                                                         new ItemEnchantments(new List<ItemEnchantment> { new ArcanistEnchantment(), new GildedEnchantment(), new WardingEnchantment(), new ArchmageEnchantment(), new ScoutingEnchantment() }),
                                                         new List<Type>(),
                                                         new Dictionary<Type, HumanoidBlueprint>(),
                                                         new CraftingRecipes(DemoTypes.ConcreteTypesOf<Recipe>().Cast<object[]>().Select(x => (Recipe)Activator.CreateInstance((Type)x[0]))));
        World world = new World(new List<PlayerCharacter> { Hero }.Concat(_otherPlayers).ToList(), properties);
        world.SetMap(map);
        world.Initialize();
        return world;
    }
}
