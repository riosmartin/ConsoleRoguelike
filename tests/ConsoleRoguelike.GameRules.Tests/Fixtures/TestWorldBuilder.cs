using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Builds a small <see cref="World"/> whose map is walkable floor, with inhabitants at chosen positions.
/// Characters are queued for turns in the order they are added.
/// </summary>
public class TestWorldBuilder
{
    private readonly List<(TileInhabitant Inhabitant, Point Position)> _inhabitants = new List<(TileInhabitant, Point)>();
    private readonly List<(Point Position, Tile Tile)> _tiles = new List<(Point, Tile)>();
    private int _width = 10;
    private int _height = 10;
    private PlayerCharacter _hero = new TestPlayer("Hero");
    private readonly List<PlayerCharacter> _otherPlayers = new List<PlayerCharacter>();
    private bool _placeHero;
    private Point _heroPosition;
    private CharacterAbilities _abilities = new CharacterAbilities(new Dictionary<Type, CharacterAbility>());
    private ItemEnchantments _enchantments = new ItemEnchantments(new List<ItemEnchantment>());
    private List<Type> _itemTypes = new List<Type>();
    private CraftingRecipes _recipes = new CraftingRecipes(Array.Empty<Recipe>());

    public TestWorldBuilder WithSize(int width, int height)
    {
        _width = width;
        _height = height;
        return this;
    }

    public TestWorldBuilder WithHero(PlayerCharacter hero, Point? position = null)
    {
        _hero = hero;
        _placeHero = position.HasValue;
        _heroPosition = position ?? Point.None;
        if (_placeHero)
            _inhabitants.Add((hero, _heroPosition));
        return this;
    }

    /// <summary>
    /// Adds another player, after the hero in <see cref="World.Players"/>. It is queued for turns in the order it is added, like any inhabitant.
    /// </summary>
    public TestWorldBuilder WithPlayer(PlayerCharacter player, Point position)
    {
        _otherPlayers.Add(player);
        _inhabitants.Add((player, position));
        return this;
    }

    public TestWorldBuilder WithInhabitant(TileInhabitant inhabitant, Point position)
    {
        _inhabitants.Add((inhabitant, position));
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

    public TestWorldBuilder WithEnchantments(params ItemEnchantment[] enchantments)
    {
        _enchantments = new ItemEnchantments(enchantments.ToList());
        return this;
    }

    public TestWorldBuilder WithAbilities(params CharacterAbility[] abilities)
    {
        _abilities = new CharacterAbilities(abilities.ToDictionary(x => x.GetType(), x => x));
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
        foreach ((TileInhabitant inhabitant, Point position) in _inhabitants)
        {
            map.AddInhabitant(inhabitant, position);
        }

        World world = new World(new List<PlayerCharacter> { _hero }.Concat(_otherPlayers).ToList(), new WorldProperties(_abilities, _enchantments, _itemTypes, new Dictionary<Type, HumanoidBlueprint>(), _recipes));
        world.SetMap(map);
        world.Initialize();
        return world;
    }
}
