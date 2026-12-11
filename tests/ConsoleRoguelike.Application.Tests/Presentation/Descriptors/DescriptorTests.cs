using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;
using ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;
using ConsoleRoguelike.Application.Presentation.Descriptors.Generic;
using ConsoleRoguelike.Application.Presentation.Descriptors.Items;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors;

/// <summary>
/// The shared behaviour of every <see cref="Descriptor"/> (element type check and common resource tokens), shown through the
/// descriptors that add nothing of their own: <see cref="GenericDescriptor"/>, <see cref="ConversationDescriptor"/> and <see cref="ItemNameDescriptor"/>.
/// </summary>
public class DescriptorTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    private static string ColoredSymbol(CharacterResource resource)
    {
        return GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resource).GetColoredSymbolString();
    }

    [Fact]
    public void Constructor_NullTemplate_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new GenericDescriptor(null));
    }

    [Fact]
    public void GetDescription_PlainTemplate_IsReturnedAsIs()
    {
        Assert.Equal("Cures Poison", new GenericDescriptor("Cures Poison").GetDescription(_hero, new object()));
    }

    [Fact]
    public void GetDescription_ReplacesEveryCommonResourceToken()
    {
        GenericDescriptor descriptor = new GenericDescriptor("{hp}|{food}|{blackMana}|{redMana}|{blueMana}|{greenMana}");

        string description = descriptor.GetDescription(_hero, new object());

        string expected = string.Join("|", ColoredSymbol(CharacterResource.Hp), ColoredSymbol(CharacterResource.Food),
                                           ColoredSymbol(CharacterResource.BlackMana), ColoredSymbol(CharacterResource.RedMana),
                                           ColoredSymbol(CharacterResource.BlueMana), ColoredSymbol(CharacterResource.GreenMana));
        Assert.Equal(expected, description);
    }

    [Fact]
    public void GetDescription_RepeatedCommonToken_IsReplacedEveryTime()
    {
        string description = new GenericDescriptor("{hp} and {hp}").GetDescription(_hero, new object());

        Assert.Equal($"{ColoredSymbol(CharacterResource.Hp)} and {ColoredSymbol(CharacterResource.Hp)}", description);
    }

    [Fact]
    public void GetDescription_CommonTokens_AreCaseSensitive()
    {
        Assert.Equal("{HP} {Food}", new GenericDescriptor("{HP} {Food}").GetDescription(_hero, new object()));
    }

    [Fact]
    public void GetDescription_ElementOfTheWrongType_ThrowsInvalidDescriptorElementException()
    {
        SparkAbilityCastDescriptor descriptor = new SparkAbilityCastDescriptor("{ScaledDamage}");

        InvalidDescriptorElementException exception = Assert.Throws<InvalidDescriptorElementException>(() => descriptor.GetDescription(_hero, new BerrycraftAbility()));

        Assert.IsAssignableFrom<DescriptorException>(exception);
        Assert.Equal("Can't use a SparkAbilityCastDescriptor with a non-SparkAbility item", exception.Message);
    }

    [Fact]
    public void GetDescription_ElementOfASubtype_IsAccepted()
    {
        ConversationDescriptor descriptor = new ConversationDescriptor("Hello {food}");

        Assert.Equal($"Hello {ColoredSymbol(CharacterResource.Food)}", descriptor.GetDescription(_hero, _hero));
    }

    [Fact]
    public void ConversationDescriptor_NonCharacterElement_Throws()
    {
        Assert.Throws<InvalidDescriptorElementException>(() => new ConversationDescriptor("Hello").GetDescription(_hero, new SparkAbility()));
    }

    [Theory]
    [InlineData("Wooden {ItemName}", "Wooden Sword")]
    [InlineData("{itemName} of the Arcanist", "Sword of the Arcanist")]
    [InlineData("{ITEMNAME}!", "Sword!")]
    public void ItemNameDescriptor_ReplacesTheItemNameIgnoringCase(string template, string expected)
    {
        Assert.Equal(expected, new ItemNameDescriptor(template).GetDescription(null, "Sword"));
    }

    [Fact]
    public void ItemNameDescriptor_NonStringElement_Throws()
    {
        Assert.Throws<InvalidDescriptorElementException>(() => new ItemNameDescriptor("{ItemName}").GetDescription(null, 42));
    }
}
