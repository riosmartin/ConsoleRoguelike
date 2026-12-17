using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Builds a small <see cref="World"/> whose map is fully walkable stone floor, with the given inhabitants and registries.
/// </summary>
public class TestWorldBuilder
{
    private readonly List<(TileInhabitant Inhabitant, Point Position)> _inhabitants = new List<(TileInhabitant, Point)>();
    private readonly List<(Point Position, Tile Tile)> _tiles = new List<(Point, Tile)>();
    private int _width = 15;
    private int _height = 15;
    private PlayerCharacter _hero;
    private List<Type> _itemTypes = new List<Type>();
    private List<CharacterAbility> _abilities = new List<CharacterAbility>();
    private List<ItemEnchantment> _enchantments = new List<ItemEnchantment>();

    public TestWorldBuilder WithSize(int width, int height)
    {
        _width = width;
        _height = height;
        return this;
    }

    /// <summary>
    /// Sets the world's hero without placing it on the map.
    /// </summary>
    public TestWorldBuilder WithHero(PlayerCharacter hero)
    {
        _hero = hero;
        return this;
    }

    public TestWorldBuilder WithInhabitant(TileInhabitant inhabitant, Point position)
    {
        _inhabitants.Add((inhabitant, position));
        if (inhabitant is PlayerCharacter hero && _hero is null)
            _hero = hero;
        return this;
    }

    public TestWorldBuilder WithTile(Point position, Tile tile)
    {
        _tiles.Add((position, tile));
        return this;
    }

    public TestWorldBuilder WithItemTypes(params Type[] itemTypes)
    {
        _itemTypes = itemTypes.ToList();
        return this;
    }

    /// <summary>
    /// Registers every concrete item type of the Demo module, like the game's world generator does.
    /// </summary>
    public TestWorldBuilder WithAllDemoItemTypes()
    {
        _itemTypes = typeof(Hero).Assembly.GetTypes()
                                          .Where(x => x.IsAssignableTo(typeof(Item)) && !x.IsAbstract && !x.IsInterface)
                                          .ToList();
        return this;
    }

    public TestWorldBuilder WithEnchantments(params ItemEnchantment[] enchantments)
    {
        _enchantments = enchantments.ToList();
        return this;
    }

    public TestWorldBuilder WithAllDemoEnchantments()
    {
        return WithEnchantments(new ArcanistEnchantment(), new GildedEnchantment(), new WardingEnchantment(), new ArchmageEnchantment(), new ScoutingEnchantment());
    }

    public TestWorldBuilder WithAbilities(params CharacterAbility[] abilities)
    {
        _abilities = abilities.ToList();
        return this;
    }

    public World Build()
    {
        PlayerCharacter hero = _hero ?? new Hero(Guid.NewGuid(), "Hero", 100);
        WorldProperties properties = new WorldProperties(new CharacterAbilities(_abilities.ToDictionary(x => x.GetType(), x => x)),
                                                         new ItemEnchantments(_enchantments),
                                                         _itemTypes,
                                                         new Dictionary<Type, HumanoidBlueprint>(), new CraftingRecipes(Array.Empty<Recipe>()));
        World world = new World(new List<PlayerCharacter> { hero }, properties);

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
        foreach ((TileInhabitant inhabitant, Point position) in _inhabitants)
        {
            map.AddInhabitant(inhabitant, position);
        }

        world.SetMap(map);
        world.Initialize();
        return world;
    }
}
