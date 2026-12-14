using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;
using ConsoleRoguelike.Application.Presentation.Descriptors.Conversations;
using ConsoleRoguelike.Application.Presentation.Descriptors.Generic;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors;

/// <summary>
/// The shared behaviour of every <see cref="Descriptor"/> (element type check and text of its key), shown through the
/// descriptors that add nothing of their own: <see cref="GenericDescriptor"/> and <see cref="ConversationDescriptor"/>.
/// </summary>
public class DescriptorTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    [Fact]
    public void Constructor_NullTemplateKey_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new GenericDescriptor(null));
    }

    [Fact]
    public void GetDescription_IsTheTextOfTheKey()
    {
        Assert.Equal("Cures Poison", new GenericDescriptor("item-PurpleBerry.use").GetDescription(_hero, new object()));
    }

    [Fact]
    public void GetDescription_ElementOfTheWrongType_ThrowsInvalidDescriptorElementException()
    {
        SparkAbilityCastDescriptor descriptor = new SparkAbilityCastDescriptor("ability-SparkAbility.cast");

        InvalidDescriptorElementException exception = Assert.Throws<InvalidDescriptorElementException>(() => descriptor.GetDescription(_hero, new BerrycraftAbility()));

        Assert.IsAssignableFrom<DescriptorException>(exception);
        Assert.Equal("Can't use a SparkAbilityCastDescriptor with a non-SparkAbility item", exception.Message);
    }

    [Fact]
    public void GetDescription_ElementOfASubtype_IsAccepted()
    {
        Assert.Equal("[Leave]", new ConversationDescriptor("conversation-choice-LeaveConversationChoice").GetDescription(_hero, _hero));
    }

    [Fact]
    public void ConversationDescriptor_NonCharacterElement_Throws()
    {
        Assert.Throws<InvalidDescriptorElementException>(() => new ConversationDescriptor("conversation-choice-LeaveConversationChoice").GetDescription(_hero, new SparkAbility()));
    }
}
