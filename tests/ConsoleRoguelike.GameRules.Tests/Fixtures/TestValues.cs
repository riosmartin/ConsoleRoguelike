using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Provides a representative non-default value for the parameter types used by GameRules records,
/// so their constructors can be exercised generically.
/// </summary>
public static class TestValues
{
    public static object Create(Type type)
    {
        if (type == typeof(Character) || type == typeof(TileInhabitant) || type == typeof(Stealable))
            return new TestHumanoid();
        if (type == typeof(PlayerCharacter))
            return new TestPlayer();
        if (type == typeof(Headstone))
            return new Headstone(Guid.NewGuid(), new TestPlayer());
        if (type == typeof(Item))
            return TestItems.Create();
        if (type == typeof(List<Point>))
            return new List<Point> { new Point(3, 4) };
        if (type == typeof(List<Item>))
            return new List<Item> { TestItems.Create() };
        if (type == typeof(PassiveAbility))
            return new TestPassive();
        if (type == typeof(Recipe))
            return new TestRecipe();
        if (type == typeof(TileMap))
            return new TileMap(new Tile[2, 2]);
        if (type == typeof(ItemContainer))
            return new ItemContainer();
        if (type == typeof(ConversationPage))
            return new ConversationPage(new List<ConversationChoice>());
        if (type == typeof(ConversationChoice))
            return new TestConversationChoice();
        if (type == typeof(Dialog))
            return new Dialog(new TestHumanoid(conversation: new Conversation(new ConversationPage(new List<ConversationChoice>()))));
        if (type == typeof(AttackResult))
            return new AttackResult(5);
        if (type == typeof(Point))
            return new Point(3, 4);
        if (type == typeof(string))
            return "message";
        if (type == typeof(Guid))
            return Guid.NewGuid();
        if (type == typeof(int))
            return 7;
        if (type == typeof(bool))
            return true;
        if (type == typeof(float))
            return 2.5f;
        if (type.IsEnum)
            return Enum.GetValues(type).GetValue(1);

        throw new NotSupportedException($"No test value defined for {type.Name}");
    }
}
