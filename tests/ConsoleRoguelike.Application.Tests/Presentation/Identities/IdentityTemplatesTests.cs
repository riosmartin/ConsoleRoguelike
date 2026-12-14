using System.Text.RegularExpressions;
using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

/// <summary>
/// Every text template in the real identity data renders with a real game element, leaving no "{$argument}" unreplaced.
/// </summary>
public class IdentityTemplatesTests
{
    private static readonly Regex UnreplacedToken = new Regex(@"\{.*?\}");
    private static readonly GameIdentities Identities = GameIdentities.Instance;

    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    private static void AssertFullyRendered(string text)
    {
        Assert.False(string.IsNullOrWhiteSpace(text));
        Assert.DoesNotMatch(UnreplacedToken, text);
    }

    public static TheoryData<Type> ItemTypes => DemoTypes.ConcreteTypesOf<Item>();

    [Theory]
    [MemberData(nameof(ItemTypes))]
    public void ItemUseDescriptors_RenderForARealItem(Type itemType)
    {
        Item item = DemoItemFactory.Create(itemType);
        ItemIdentity identity = Identities.ItemIdentityProvider.Get(item);

        foreach (Descriptor descriptor in new[] { identity.UseOnSelfDescriptor, identity.UseOnTileDescriptor }.Where(x => x is not null))
        {
            AssertFullyRendered(descriptor.GetDescription(_hero, item));
        }
    }

    [Theory]
    [MemberData(nameof(ItemTypes))]
    public void UsableItems_HaveTheMatchingUseDescriptor(Type itemType)
    {
        ItemIdentity identity = Identities.ItemIdentityProvider.Get(DemoTypes.CreateUninitialized<Item>(itemType));

        Assert.Equal(typeof(UsableOnSelfItem).IsAssignableFrom(itemType), identity.UseOnSelfDescriptor is not null);
        Assert.Equal(typeof(UsableOnTileItem).IsAssignableFrom(itemType), identity.UseOnTileDescriptor is not null);
    }

    public static TheoryData<Type> AbilityTypes => DemoTypes.ConcreteTypesOf<CharacterAbility>();

    [Theory]
    [MemberData(nameof(AbilityTypes))]
    public void AbilityCastDescriptors_RenderForARealAbility(Type abilityType)
    {
        Ability ability = (Ability)Activator.CreateInstance(abilityType);

        AssertFullyRendered(Identities.AbilityIdentityProvider.Get(ability).CastDescriptor.GetDescription(_hero, ability));
    }

    [Theory]
    [InlineData(DamageType.Physical)]
    [InlineData(DamageType.Magical)]
    [InlineData(DamageType.Phantasmal)]
    [InlineData(DamageType.True)]
    public void OnHitEffectDescriptors_RenderForARealEffect(DamageType damageType)
    {
        DealDamageOnHitEffect effect = new DealDamageOnHitEffect(damageType, 5);
        OnHitEffectIdentity identity = Identities.OnHitEffectIdentityProvider.Get(effect);

        AssertFullyRendered(identity.EffectDescriptor.GetDescription(_hero, effect));
        AssertFullyRendered(identity.OnEnemyDescriptor.GetDescription(_hero, effect));
        AssertFullyRendered(identity.OnSelfDescriptor.GetDescription(_hero, effect));
    }

    [Fact]
    public void EveryOnHitEffect_IsCoveredByTheRenderingTest()
    {
        Assert.Equal(new[] { typeof(DealDamageOnHitEffect) }, DemoTypes.ConcreteTypesOf<OnHitEffect>().Cast<object[]>().Select(x => (Type)x[0]));
    }

    public static TheoryData<Material> Materials => new TheoryData<Material> { Material.Wood, Material.Iron, Material.Steel };

    [Theory]
    [MemberData(nameof(Materials))]
    public void MaterialItemNameTemplates_IncludeTheItemName(Material material)
    {
        string name = Identities.MaterialIdentityProvider.Get(material).AppendToItemName("Sword", "none");

        AssertFullyRendered(name);
        Assert.Contains("Sword", name);
        Assert.NotEqual("Sword", name);
    }

    public static TheoryData<Fabric> Fabrics => new TheoryData<Fabric> { Fabric.Cloth, Fabric.Leather, Fabric.Hardleather };

    [Theory]
    [MemberData(nameof(Fabrics))]
    public void FabricItemNameTemplates_IncludeTheItemName(Fabric fabric)
    {
        string name = Identities.FabricIdentityProvider.Get(fabric).AppendToItemName("Vest", "none");

        AssertFullyRendered(name);
        Assert.Contains("Vest", name);
        Assert.NotEqual("Vest", name);
    }

    public static TheoryData<Type> EnchantmentTypes => DemoTypes.ConcreteTypesOf<ItemEnchantment>();

    [Theory]
    [MemberData(nameof(EnchantmentTypes))]
    public void EnchantmentItemNameTemplates_IncludeTheItemName(Type enchantmentType)
    {
        string name = Identities.ItemEnchantmentIdentityProvider.Get((ItemEnchantment)Activator.CreateInstance(enchantmentType)).AppendToItemName("Sword", "none");

        AssertFullyRendered(name);
        Assert.Contains("Sword", name);
        Assert.NotEqual("Sword", name);
    }

    [Fact]
    public void BlacksmithConversation_EveryReachablePageAndChoiceRenders()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        Queue<ConversationPage> pending = new Queue<ConversationPage>(new[] { blacksmith.Conversation.HomePage });
        HashSet<Type> visitedPages = new HashSet<Type>();

        while (pending.Count > 0)
        {
            ConversationPage page = pending.Dequeue();
            if (!visitedPages.Add(page.GetType()))
                continue;

            AssertFullyRendered(Identities.ConversationPageIdentityProvider.GetText(_hero, blacksmith, page));
            foreach (ConversationChoice choice in page.Choices)
            {
                AssertFullyRendered(Identities.ConversationChoiceIdentityProvider.GetText(_hero, blacksmith, choice));
                if (choice is ChangePageConversationChoice changePage)
                    pending.Enqueue(changePage.NextPage);
            }
        }

        Assert.Equal(2, visitedPages.Count);
    }
}
