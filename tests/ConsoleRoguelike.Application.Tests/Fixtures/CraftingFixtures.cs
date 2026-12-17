namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Gives a character items of crafting, with condition 100 and quality 50.
/// </summary>
public static class CraftingFixtures
{
    public static T Give<T>(Humanoid owner, int quality = 50) where T : Item
    {
        T item = (T)Activator.CreateInstance(typeof(T), Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality));
        owner.AddItem(item);
        return item;
    }
}
