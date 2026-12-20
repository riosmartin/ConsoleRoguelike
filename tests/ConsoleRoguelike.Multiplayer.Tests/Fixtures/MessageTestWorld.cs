using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// A small world with every kind of entity a message can refer to: two players (the second one dead, so it has a headstone),
/// a blacksmith, an innkeeper, a bandit, a wolf, a signpost, a bank vault, a campfire, a pile of items, and the hero carrying one item of
/// every Demo type.
/// <see cref="ValueFor"/> gives a value of any type an action or event needs.
/// </summary>
public class MessageTestWorld
{
    public World World { get; }
    public Hero Hero { get; } = new Hero(Guid.NewGuid(), "Ana", 100);
    public Hero DeadFriend { get; } = new Hero(Guid.NewGuid(), "Bo", 100);
    public Blacksmith Blacksmith { get; } = new Blacksmith(Guid.NewGuid(), "Rickard");
    public Bandit Bandit { get; } = new Bandit(Guid.NewGuid(), "Bad");
    public Wolf Wolf { get; } = new Wolf(Guid.NewGuid());
    public Signpost Signpost { get; } = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
    public Innkeeper Innkeeper { get; } = new Innkeeper(Guid.NewGuid(), "Marla");
    public BankVault Vault { get; } = new BankVault(Guid.NewGuid());
    public Campfire Campfire { get; } = new Campfire(Guid.NewGuid(), 300);
    public Headstone Headstone { get; }
    public DeployedTent Tent { get; } = new DeployedTent(Guid.NewGuid(), new Tent(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50)));
    public ItemContainer Pile { get; }
    public List<Item> HeroItems { get; }

    public MessageTestWorld()
    {
        Tile[,] tiles = new Tile[12, 12];
        for (int x = 0; x < 12; x++)
        {
            for (int y = 0; y < 12; y++)
            {
                tiles[x, y] = Tile.StoneFloor;
            }
        }

        TileMap map = new TileMap(tiles);
        map.AddInhabitant(Hero, new Point(1, 1));
        map.AddInhabitant(Blacksmith, new Point(2, 1));
        map.AddInhabitant(Bandit, new Point(3, 1));
        map.AddInhabitant(Wolf, new Point(4, 1));
        map.AddInhabitant(Signpost, new Point(6, 1));
        map.AddInhabitant(DeadFriend, new Point(7, 1));
        map.AddInhabitant(Innkeeper, new Point(8, 1));
        map.AddInhabitant(Vault, new Point(9, 1));
        map.AddInhabitant(Campfire, new Point(10, 1));
        map.AddInhabitant(Tent, new Point(10, 2));

        HeroItems = DemoContent.ConcreteTypes<Item>().Select(DemoContent.CreateItem).ToList();
        HeroItems.Add(new TestUsableOnItemItem(Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50)));
        HeroItems.ForEach(Hero.AddItem);
        map.AddItem(DemoContent.CreateItem(typeof(ConsoleRoguelike.Demo.Items.Instances.Food.Apple)), new Point(1, 5), new EventBag());
        Pile = map.GetItemContainerAt(new Point(1, 5));

        World = new World(new List<PlayerCharacter> { Hero, DeadFriend }, DemoContent.CreateProperties());
        World.SetMap(map);
        World.Initialize();
        DeadFriend.AlterResourceCurrentValue(CharacterResource.Hp, -100, new EventBag());
        DeadFriend.Die(World, new EventBag());
        Headstone = (Headstone)map.GetInhabitantAt(new Point(7, 1));
    }

    public object ValueFor(Type type)
    {
        if (type == typeof(Dictionary<CharacterResource, int>))
            return new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 4 }, { CharacterResource.BlueMana, 2 } };
        if (type == typeof(string))
            return "text";
        if (type == typeof(int))
            return 7;
        if (type == typeof(float))
            return 2.5f;
        if (type == typeof(bool))
            return true;
        if (type == typeof(Point))
            return new Point(2, 3);
        if (type == typeof(Guid))
            return Guid.NewGuid();
        if (type.IsEnum)
            return Enum.GetValues(type).GetValue(1);
        if (type == typeof(List<Point>))
            return new List<Point> { new Point(3, 4) };
        if (type == typeof(List<Item>))
            return HeroItems.Take(2).ToList();
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) && type.GetGenericArguments()[0].IsEnum)
        {
            System.Collections.IList list = (System.Collections.IList)Activator.CreateInstance(type);
            list.Add(Enum.GetValues(type.GetGenericArguments()[0]).GetValue(1));
            list.Add(Enum.GetValues(type.GetGenericArguments()[0]).GetValue(2));
            return list;
        }
        if (type == typeof(List<PlayerCharacter>))
            return new List<PlayerCharacter> { Hero };
        if (type == typeof(TileMap))
            return World.CurrentMap;
        if (type == typeof(ItemContainer))
            return Pile;
        if (type == typeof(Recipe))
            return new MeatStewRecipe();
        if (type == typeof(Dialog))
            return new Dialog(Blacksmith);
        if (type == typeof(ConversationPage))
            return Blacksmith.Conversation.HomePage;
        if (type == typeof(ConversationChoice))
            return Blacksmith.Conversation.HomePage.Choices.First();
        if (type == typeof(AttackResult))
            return new AttackResult(AttackResultType.Hit, 5);
        if (typeof(OnHitEffect).IsAssignableFrom(type))
            return new DealDamageOnHitEffect(DamageType.Magical, 3);
        if (typeof(Ability).IsAssignableFrom(type))
            return World.Properties.CharacterAbilities.GetAllAbilities().First(type.IsInstanceOfType);

        object[] entities = { Blacksmith, Bandit, Wolf, Hero, Signpost, Headstone, Innkeeper, Vault, Campfire, Tent };
        return entities.Concat(HeroItems).FirstOrDefault(type.IsInstanceOfType)
               ?? throw new NotSupportedException($"No test value for {type.Name}");
    }
}
