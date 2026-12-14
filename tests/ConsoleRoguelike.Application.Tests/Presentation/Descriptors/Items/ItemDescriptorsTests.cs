using ConsoleRoguelike.Application.Presentation.Descriptors.Items;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Items.Instances.Wands;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors.Items;

/// <summary>
/// The use descriptors of the Demo consumables and wands.
/// </summary>
public class ItemDescriptorsTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    private static string ResourceSymbol(CharacterResource resource)
    {
        CharacterResourceIdentity identity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resource);
        return StringParsing.SetColor(identity.Color, $"{identity.Symbol}");
    }

    [Fact]
    public void Food_ReplacesTheFoodRestorationForTheEater()
    {
        Apple apple = (Apple)DemoItemFactory.Create(typeof(Apple), condition: 100, quality: 100);

        string description = new FoodDescriptor("item-Apple.use").GetDescription(_hero, apple);

        Assert.Equal($"Restores {apple.GetAdjustedFoodValue(_hero)}{ResourceSymbol(CharacterResource.Food)}", description);
    }

    [Fact]
    public void Food_NonFoodElement_Throws()
    {
        Assert.ThrowsAny<Exception>(() => new FoodDescriptor("item-Apple.use").GetDescription(_hero, DemoItemFactory.Create(typeof(RedPotion))));
    }

    [Fact]
    public void Berry_ReplacesManaAndFoodRestoration()
    {
        BaseBerry berry = (BaseBerry)DemoItemFactory.Create(typeof(RedBerry));

        string description = new BerryDescriptor("item-RedBerry.use").GetDescription(_hero, berry);

        Assert.Equal($"Restores {berry.GetManaRestoration()}{ResourceSymbol(CharacterResource.RedMana)} & {berry.GetFoodRestoration()}{ResourceSymbol(CharacterResource.Food)}", description);
    }

    [Fact]
    public void ManaPotion_SingleMana_ReplacesTheRestorationAndItsResourceSymbol()
    {
        RedPotion potion = (RedPotion)DemoItemFactory.Create(typeof(RedPotion), condition: 100, quality: 100);

        string description = new ManaPotionDescriptor("item-RedPotion.use").GetDescription(_hero, potion);

        Assert.Equal($"Restores {potion.GetAdjustedValue(BaseManaPotion.BaseRestoration)}{ResourceSymbol(CharacterResource.RedMana)}", description);
    }

    [Fact]
    public void ManaPotion_SeveralManas_ListsEveryResourceSymbolInOrder()
    {
        MulticolorPotion potion = (MulticolorPotion)DemoItemFactory.Create(typeof(MulticolorPotion));

        string description = new ManaPotionDescriptor("item-MulticolorPotion.use").GetDescription(_hero, potion);

        Assert.EndsWith(string.Concat(potion.ManaTypes.Select(ResourceSymbol)), description);
        Assert.True(potion.ManaTypes.Count > 1);
    }

    [Fact]
    public void Wand_DescribesItsAbilityWithTheAbilityCastDescriptor()
    {
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));

        string description = new WandDescriptor("item-PurpleBerry.use").GetDescription(_hero, wand);

        string expected = GameIdentities.Instance.AbilityIdentityProvider.Get(wand.Ability).CastDescriptor.GetDescription(_hero, wand.Ability);
        Assert.Equal(expected, description);
        Assert.NotEqual("Cures Poison", description);
    }
}
