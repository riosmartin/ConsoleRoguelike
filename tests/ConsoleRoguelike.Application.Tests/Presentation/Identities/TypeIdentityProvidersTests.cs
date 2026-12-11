using ConsoleRoguelike.Application.Presentation.Descriptors.Generic;
using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

/// <summary>
/// Providers whose identities are keyed by the runtime type of the element.
/// </summary>
public class TypeIdentityProvidersTests
{
    [Fact]
    public void Constructors_NullIdentities_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new AbilityIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new OnHitEffectIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ItemEnchantmentIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ItemIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new TileInhabitantIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ConversationChoiceIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ConversationPageIdentityProvider(null));
    }

    [Fact]
    public void AbilityProvider_Get_UsesTheAbilityType()
    {
        AbilityIdentity identity = new AbilityIdentity("Test", "description", new GenericDescriptor("cast"));
        AbilityIdentityProvider provider = new AbilityIdentityProvider(new Dictionary<Type, AbilityIdentity> { { typeof(TestAbility), identity } });

        Assert.Same(identity, provider.Get(new TestAbility()));
    }

    [Fact]
    public void OnHitEffectProvider_Get_UsesTheEffectType()
    {
        OnHitEffectIdentity identity = new OnHitEffectIdentity(new GenericDescriptor("a"), new GenericDescriptor("b"), new GenericDescriptor("c"));
        OnHitEffectIdentityProvider provider = new OnHitEffectIdentityProvider(new Dictionary<Type, OnHitEffectIdentity> { { typeof(TestOnHitEffect), identity } });

        Assert.Same(identity, provider.Get(new TestOnHitEffect()));
    }

    [Fact]
    public void ItemEnchantmentProvider_Get_UsesTheEnchantmentType()
    {
        ItemEnchantmentIdentity identity = new ItemEnchantmentIdentity("Shiny {ItemName}");
        ItemEnchantmentIdentityProvider provider = new ItemEnchantmentIdentityProvider(new Dictionary<Type, ItemEnchantmentIdentity> { { typeof(TestItemEnchantment), identity } });

        Assert.Same(identity, provider.Get(new TestItemEnchantment()));
    }

    [Fact]
    public void ItemProvider_Get_UsesTheExactItemType()
    {
        ItemIdentity baseIdentity = new ItemIdentity { Name = "Base" };
        ItemIdentity otherIdentity = new ItemIdentity { Name = "Other" };
        ItemIdentityProvider provider = new ItemIdentityProvider(new Dictionary<Type, ItemIdentity>
        {
            { typeof(BaseItem), baseIdentity },
            { typeof(OtherTestItem), otherIdentity },
        });

        Assert.Same(baseIdentity, provider.Get(TestItems.Create()));
        Assert.Same(otherIdentity, provider.Get(new OtherTestItem()));
    }

    [Fact]
    public void ItemProvider_Get_DoesNotFallBackToBaseTypes()
    {
        ItemIdentityProvider provider = new ItemIdentityProvider(new Dictionary<Type, ItemIdentity> { { typeof(BaseItem), new ItemIdentity() } });

        Assert.Throws<KeyNotFoundException>(() => provider.Get(new OtherTestItem()));
    }

    [Fact]
    public void TileInhabitantProvider_Get_UsesTheInhabitantType()
    {
        TileInhabitantIdentity identity = new TileInhabitantIdentity("Signpost", Color.Brown, 'P');
        TileInhabitantIdentityProvider provider = new TileInhabitantIdentityProvider(new Dictionary<Type, TileInhabitantIdentity> { { typeof(Signpost), identity } });

        Assert.Same(identity, provider.Get(new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory)));
    }

    [Fact]
    public void ConversationChoiceProvider_GetIdentity_PrefersTheExactType()
    {
        ConversationChoiceIdentity baseIdentity = new ConversationChoiceIdentity("base");
        ConversationChoiceIdentity derivedIdentity = new ConversationChoiceIdentity("derived");
        ConversationChoiceIdentityProvider provider = new ConversationChoiceIdentityProvider(new Dictionary<Type, ConversationChoiceIdentity>
        {
            { typeof(TestConversationChoice), baseIdentity },
            { typeof(DerivedTestConversationChoice), derivedIdentity },
        });

        Assert.Same(derivedIdentity, provider.GetIdentity(new DerivedTestConversationChoice()));
        Assert.Same(baseIdentity, provider.GetIdentity(new TestConversationChoice()));
    }

    [Fact]
    public void ConversationChoiceProvider_GetIdentity_FallsBackToAnAssignableType()
    {
        ConversationChoiceIdentity baseIdentity = new ConversationChoiceIdentity("base");
        ConversationChoiceIdentityProvider provider = new ConversationChoiceIdentityProvider(new Dictionary<Type, ConversationChoiceIdentity> { { typeof(TestConversationChoice), baseIdentity } });

        Assert.Same(baseIdentity, provider.GetIdentity(new DerivedTestConversationChoice()));
    }

    [Fact]
    public void ConversationChoiceProvider_GetIdentity_NoMatchingType_ThrowsInvalidOperationException()
    {
        ConversationChoiceIdentityProvider provider = new ConversationChoiceIdentityProvider(new Dictionary<Type, ConversationChoiceIdentity> { { typeof(TestConversationChoice), new ConversationChoiceIdentity("base") } });

        Assert.Throws<InvalidOperationException>(() => provider.GetIdentity(new UnrelatedTestConversationChoice()));
    }

    [Fact]
    public void ConversationPageProvider_GetIdentity_PrefersTheExactTypeAndFallsBackToAnAssignableType()
    {
        ConversationPageIdentity baseIdentity = new ConversationPageIdentity("base");
        ConversationPageIdentityProvider provider = new ConversationPageIdentityProvider(new Dictionary<Type, ConversationPageIdentity> { { typeof(TestConversationPage), baseIdentity } });

        Assert.Same(baseIdentity, provider.GetIdentity(new TestConversationPage()));
        Assert.Same(baseIdentity, provider.GetIdentity(new DerivedTestConversationPage()));
    }

    [Fact]
    public void ConversationPageProvider_GetIdentity_NoMatchingType_ThrowsInvalidOperationException()
    {
        ConversationPageIdentityProvider provider = new ConversationPageIdentityProvider(new Dictionary<Type, ConversationPageIdentity> { { typeof(DerivedTestConversationPage), new ConversationPageIdentity("derived") } });

        Assert.Throws<InvalidOperationException>(() => provider.GetIdentity(new TestConversationPage()));
    }
}
