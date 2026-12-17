using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors.Items;

/// <summary>
/// The use of the items of crafting, as their identities describe it.
/// </summary>
public class CraftingDescriptorsTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Ana", 100);

    [Fact]
    public void CampfireKit_SaysHowLongTheFireLasts()
    {
        CampfireKit kit = new CampfireKit(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));

        Assert.Equal("Lights a campfire next to you for 300 rounds", GameIdentities.Instance.ItemIdentityProvider.Get(kit).UseOnTileDescriptor.GetDescription(_hero, kit));
    }

    [Fact]
    public void RecipeItem_SaysWhatItTeaches()
    {
        MeatStewRecipeItem recipeItem = new MeatStewRecipeItem(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));

        Assert.Equal("Read it to learn how to craft: Meat Stew", GameIdentities.Instance.ItemIdentityProvider.Get(recipeItem).UseOnSelfDescriptor.GetDescription(_hero, recipeItem));
    }
}
