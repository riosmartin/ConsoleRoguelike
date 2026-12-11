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

    private static string ManaSymbol(CharacterResource manaType)
    {
        CharacterResourceIdentity identity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(manaType);
        return StringParsing.SetColor(identity.Color, $"{identity.Symbol}");
    }

    [Fact]
    public void Food_ReplacesTheFoodRestorationForTheEater()
    {
        Apple apple = (Apple)DemoItemFactory.Create(typeof(Apple), condition: 100, quality: 100);

        string description = new FoodDescriptor("Restores {FoodRestoration}").GetDescription(_hero, apple);

        Assert.Equal($"Restores {apple.GetAdjustedFoodValue(_hero)}", description);
    }

    [Fact]
    public void Food_NonFoodElement_Throws()
    {
        Assert.ThrowsAny<Exception>(() => new FoodDescriptor("{FoodRestoration}").GetDescription(_hero, DemoItemFactory.Create(typeof(RedPotion))));
    }

    [Fact]
    public void Berry_ReplacesManaAndFoodRestorationIgnoringCase()
    {
        BaseBerry berry = (BaseBerry)DemoItemFactory.Create(typeof(RedBerry));

        string description = new BerryDescriptor("{manaRestoration} & {FOODRESTORATION}").GetDescription(_hero, berry);

        Assert.Equal($"{berry.GetManaRestoration()} & {berry.GetFoodRestoration()}", description);
    }

    [Fact]
    public void ManaPotion_SingleMana_ReplacesTheRestorationAndItsManaSymbol()
    {
        RedPotion potion = (RedPotion)DemoItemFactory.Create(typeof(RedPotion), condition: 100, quality: 100);

        string description = new ManaPotionDescriptor("Restores {manaRestoration}{manaSymbols}").GetDescription(_hero, potion);

        Assert.Equal($"Restores {potion.GetAdjustedValue(BaseManaPotion.BaseRestoration)}{ManaSymbol(CharacterResource.RedMana)}", description);
    }

    [Fact]
    public void ManaPotion_SeveralManas_ListsEveryManaSymbolInOrder()
    {
        MulticolorPotion potion = (MulticolorPotion)DemoItemFactory.Create(typeof(MulticolorPotion));

        string description = new ManaPotionDescriptor("{manaSymbols}").GetDescription(_hero, potion);

        Assert.Equal(string.Concat(potion.ManaTypes.Select(ManaSymbol)), description);
        Assert.True(potion.ManaTypes.Count > 1);
    }

    [Fact]
    public void Wand_DescribesItsAbilityWithTheAbilityCastDescriptor()
    {
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));

        string description = new WandDescriptor("{placeholder}").GetDescription(_hero, wand);

        string expected = GameIdentities.Instance.AbilityIdentityProvider.Get(wand.Ability).CastDescriptor.GetDescription(_hero, wand.Ability);
        Assert.Equal(expected, description);
        Assert.DoesNotContain("{placeholder}", description);
    }
}
