using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Misc;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

/// <summary>
/// Integrity of the real identity data (Files/Identities/*.json) loaded by <see cref="GameIdentities"/>:
/// every game concept that can be shown on screen must have an identity, or the game crashes when it is displayed.
/// </summary>
public class GameIdentitiesTests
{
    // DefaultFont.png is 145x341 px with 8x16 glyphs and 1 px padding: 16 columns x 20 rows.
    private const int FontGlyphCount = 16 * 20;

    private static readonly GameIdentities Identities = GameIdentities.Instance;

    private static TheoryData<T> ValuesOf<T>(params T[] excludedValues) where T : struct, Enum
    {
        TheoryData<T> data = new TheoryData<T>();
        foreach (T value in Enum.GetValues<T>().Except(excludedValues))
        {
            data.Add(value);
        }
        return data;
    }

    [Fact]
    public void Instance_LoadsEveryIdentityProvider()
    {
        Assert.NotNull(Identities.TileIdentityProvider);
        Assert.NotNull(Identities.TileInhabitantIdentityProvider);
        Assert.NotNull(Identities.SkillIdentityProvider);
        Assert.NotNull(Identities.ItemCategoryIdentityProvider);
        Assert.NotNull(Identities.MaterialIdentityProvider);
        Assert.NotNull(Identities.FabricIdentityProvider);
        Assert.NotNull(Identities.ItemIdentityProvider);
        Assert.NotNull(Identities.AbilityIdentityProvider);
        Assert.NotNull(Identities.CharacterResourceIdentityProvider);
        Assert.NotNull(Identities.CharacterAttributeIdentityProvider);
        Assert.NotNull(Identities.StatIdentityProvider);
        Assert.NotNull(Identities.DamageTypeIdentityProvider);
        Assert.NotNull(Identities.ResistanceIdentityProvider);
        Assert.NotNull(Identities.OnHitEffectIdentityProvider);
        Assert.NotNull(Identities.ItemEnchantmentIdentityProvider);
        Assert.NotNull(Identities.ConversationPageIdentityProvider);
        Assert.NotNull(Identities.ConversationChoiceIdentityProvider);
        Assert.NotNull(Identities.SignpostMessageIdentityProvider);
        Assert.NotNull(Identities.MiscIdentityProvider);
    }

    // ---- Enum-keyed identities ----

    public static TheoryData<Tile> Tiles => ValuesOf<Tile>();

    [Theory]
    [MemberData(nameof(Tiles))]
    public void EveryTile_HasANamedIdentityWithAValidGlyph(Tile tile)
    {
        TileIdentity identity = Identities.TileIdentityProvider.Get(tile);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    [Theory]
    [InlineData(Tile.WoodenWall)]
    [InlineData(Tile.WoodenDoor)]
    public void WoodenTiles_HaveAnIdentity(Tile tile)
    {
        Assert.NotNull(Identities.TileIdentityProvider.Get(tile));
    }

    [Fact]
    public void WaterAndHearthAreAnimated()
    {
        Assert.Equal(new[] { Tile.Water, Tile.Hearth }, Enum.GetValues<Tile>().Where(x => Identities.TileIdentityProvider.Get(x).IsAnimated));
        Assert.Equal(new[] { 290, 302, 303, 290 }, Enumerable.Range(0, 4).Select(x => Identities.TileIdentityProvider.Get(Tile.Water).GetGlyph(x).Glyph));
        TileIdentity hearth = Identities.TileIdentityProvider.Get(Tile.Hearth);
        Assert.Equal(new[] { new Color(255, 120, 30), new Color(255, 185, 65), new Color(240, 85, 20), new Color(255, 145, 35), new Color(255, 120, 30) },
            Enumerable.Range(0, 5).Select(x => hearth.GetGlyph(x).Foreground));
        Assert.Equal(new[] { 275, 304, 305, 306, 275 }, Enumerable.Range(0, 5).Select(x => hearth.GetGlyph(x).Glyph));
        Assert.All(Enumerable.Range(0, 4), x => Assert.InRange(hearth.GetGlyph(x).Glyph, 0, FontGlyphCount - 1));
    }

    [Theory]
    [InlineData(MapBorder.North, 24)]
    [InlineData(MapBorder.South, 25)]
    [InlineData(MapBorder.East, 26)]
    [InlineData(MapBorder.West, 27)]
    public void EveryMapBorder_HasTheArrowThatPointsToIt(MapBorder border, int expectedGlyph)
    {
        TileIdentity identity = Identities.MapBorderIdentityProvider.Get(border);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.Equal(expectedGlyph, identity.Symbol);
    }

    [Fact]
    public void EveryFaction_HasANameAndItsOwnColor()
    {
        List<FactionIdentity> identities = Enum.GetValues<CharacterFaction>().Select(Identities.FactionIdentityProvider.Get).ToList();

        Assert.All(identities, x => Assert.False(string.IsNullOrWhiteSpace(x.Name)));
        Assert.Equal(identities.Count, identities.Select(x => x.Name).Distinct().Count());
        Assert.Equal(identities.Count, identities.Select(x => x.Color).Distinct().Count());
    }

    public static TheoryData<CharacterSkill> Skills => ValuesOf<CharacterSkill>();

    [Theory]
    [MemberData(nameof(Skills))]
    public void EverySkill_HasANamedIdentityWithAValidGlyph(CharacterSkill skill)
    {
        SkillIdentity identity = Identities.SkillIdentityProvider.Get(skill);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.Description));
        Assert.NotEmpty(identity.LevelingBenefits);
        Assert.NotEmpty(identity.TrainedBy);
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    public static TheoryData<CharacterStat> Stats => ValuesOf<CharacterStat>();

    [Theory]
    [MemberData(nameof(Stats))]
    public void EveryStat_HasANamedIdentity(CharacterStat stat)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.StatIdentityProvider.Get(stat).Name));
    }

    public static TheoryData<CharacterResource> Resources => ValuesOf<CharacterResource>();

    [Theory]
    [MemberData(nameof(Resources))]
    public void EveryResource_HasANamedIdentityWithAValidGlyph(CharacterResource resource)
    {
        CharacterResourceIdentity identity = Identities.CharacterResourceIdentityProvider.Get(resource);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    public static TheoryData<CharacterAttribute> Attributes => ValuesOf<CharacterAttribute>();

    [Theory]
    [MemberData(nameof(Attributes))]
    public void EveryAttribute_HasANamedAndDescribedIdentity(CharacterAttribute attribute)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.CharacterAttributeIdentityProvider.Get(attribute).Name));
        Assert.False(string.IsNullOrWhiteSpace(Identities.CharacterAttributeIdentityProvider.Get(attribute).Description));
    }

    public static TheoryData<MiscElement> MiscElements => ValuesOf<MiscElement>();

    [Theory]
    [MemberData(nameof(MiscElements))]
    public void EveryMiscElement_HasANamedAndDescribedIdentityWithAValidGlyph(MiscElement element)
    {
        MiscIdentity identity = Identities.MiscIdentityProvider.Get(element);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.Description));
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    [Fact]
    public void Turn_IsTheYellowLightning()
    {
        MiscIdentity identity = Identities.MiscIdentityProvider.Get(MiscElement.Turn);

        Assert.Equal(274, identity.Symbol);
        Assert.Equal(new Color(247, 255, 3), identity.Color);
    }

    [Theory]
    [InlineData(BodyPart.Head, "Head")]
    [InlineData(BodyPart.MainHand, "Main Hand")]
    [InlineData(BodyPart.RightFinger, "Right Finger")]
    public void BodyParts_AreNamedAsWritten(BodyPart bodyPart, string expectedName)
    {
        Assert.Equal(expectedName, Identities.BodyPartIdentityProvider.Get(bodyPart).Name);
    }

    public static TheoryData<BodyPart> BodyParts => ValuesOf<BodyPart>();

    [Theory]
    [MemberData(nameof(BodyParts))]
    public void EveryBodyPart_HasANamedIdentity(BodyPart bodyPart)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.BodyPartIdentityProvider.Get(bodyPart).Name));
    }

    public static TheoryData<ItemCategory> ItemCategories => ValuesOf(ItemCategory.Misc);

    [Theory]
    [MemberData(nameof(ItemCategories))]
    public void EveryItemCategory_HasANamedIdentityWithAValidGlyph(ItemCategory category)
    {
        ItemCategoryIdentity identity = Identities.ItemCategoryIdentityProvider.Get(category);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    [Fact]
    public void MiscItemCategory_HasAnIdentity()
    {
        ItemCategoryIdentity identity = Identities.ItemCategoryIdentityProvider.Get(ItemCategory.Misc);

        Assert.Equal("Misc.", identity.Name);
        Assert.Equal((char)5, identity.Symbol);
    }

    public static TheoryData<DamageType> DamageTypes => ValuesOf<DamageType>();

    [Theory]
    [MemberData(nameof(DamageTypes))]
    public void EveryDamageType_HasANamedIdentity(DamageType damageType)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.DamageTypeIdentityProvider.Get(damageType).Name));
    }

    public static TheoryData<Resistance> Resistances => ValuesOf<Resistance>();

    [Theory]
    [MemberData(nameof(Resistances))]
    public void EveryResistance_HasANamedIdentity(Resistance resistance)
    {
        ResistanceIdentity identity = Identities.ResistanceIdentityProvider.Get(resistance);

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.FullName));
    }

    public static TheoryData<Material> Materials => ValuesOf<Material>();

    [Theory]
    [MemberData(nameof(Materials))]
    public void EveryMaterial_HasANamedIdentity(Material material)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.MaterialIdentityProvider.Get(material).Name));
    }

    public static TheoryData<Fabric> Fabrics => ValuesOf<Fabric>();

    [Theory]
    [MemberData(nameof(Fabrics))]
    public void EveryFabric_HasANamedIdentity(Fabric fabric)
    {
        Assert.False(string.IsNullOrWhiteSpace(Identities.FabricIdentityProvider.Get(fabric).Name));
    }

    public static TheoryData<SignpostMessage> SignpostMessages => ValuesOf<SignpostMessage>();

    [Theory]
    [MemberData(nameof(SignpostMessages))]
    public void EverySignpostMessage_HasAText(SignpostMessage message)
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), message);

        Assert.False(string.IsNullOrWhiteSpace(Identities.SignpostMessageIdentityProvider.Get(signpost).Text));
    }

    // ---- Type-keyed identities ----

    public static TheoryData<Type> ItemTypes => DemoTypes.ConcreteTypesOf<Item>();

    [Theory]
    [MemberData(nameof(ItemTypes))]
    public void EveryDemoItem_HasANamedAndDescribedIdentity(Type itemType)
    {
        ItemIdentity identity = Identities.ItemIdentityProvider.Get(DemoTypes.CreateUninitialized<Item>(itemType));

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.Description));
    }

    [Theory]
    [InlineData(typeof(EmptyFlask))]
    [InlineData(typeof(InertWand))]
    public void ItemsGivenDuringPlay_HaveAnIdentity(Type itemType)
    {
        Assert.NotNull(Identities.ItemIdentityProvider.Get(DemoTypes.CreateUninitialized<Item>(itemType)));
    }

    [Fact]
    public void ItemNames_AreUnique()
    {
        List<string> names = DemoTypes.ConcreteTypesOf<Item>()
                                      .Cast<object[]>()
                                      .Select(x => Identities.ItemIdentityProvider.Get(DemoTypes.CreateUninitialized<Item>((Type)x[0])).Name)
                                      .ToList();

        Assert.Equal(names.Count, names.Distinct().Count());
    }

    public static TheoryData<Type> AbilityTypes => DemoTypes.ConcreteTypesOf<CharacterAbility>();

    [Theory]
    [MemberData(nameof(AbilityTypes))]
    public void EveryDemoAbility_HasANamedIdentityWithACastDescriptor(Type abilityType)
    {
        AbilityIdentity identity = Identities.AbilityIdentityProvider.Get(DemoTypes.CreateUninitialized<Ability>(abilityType));

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.False(string.IsNullOrWhiteSpace(identity.Description));
        Assert.NotNull(identity.CastDescriptor);
    }

    public static TheoryData<Type> OnHitEffectTypes => DemoTypes.ConcreteTypesOf<OnHitEffect>();

    [Theory]
    [MemberData(nameof(OnHitEffectTypes))]
    public void EveryDemoOnHitEffect_HasAnIdentity(Type onHitEffectType)
    {
        Assert.NotNull(Identities.OnHitEffectIdentityProvider.Get(DemoTypes.CreateUninitialized<OnHitEffect>(onHitEffectType)));
    }

    public static TheoryData<Type> EnchantmentTypes => DemoTypes.ConcreteTypesOf<ItemEnchantment>();

    [Theory]
    [MemberData(nameof(EnchantmentTypes))]
    public void EveryDemoEnchantment_AddsToTheItemName(Type enchantmentType)
    {
        ItemEnchantmentIdentity identity = Identities.ItemEnchantmentIdentityProvider.Get(DemoTypes.CreateUninitialized<ItemEnchantment>(enchantmentType));

        Assert.Matches(".*Sword.*", identity.AppendToItemName("Sword", "none"));
        Assert.NotEqual("Sword", identity.AppendToItemName("Sword", "none"));
    }

    public static TheoryData<Type> TileInhabitantTypes => DemoTypes.ConcreteTypesOf<TileInhabitant>();

    [Fact]
    public void Headstone_IsABrightPurpleGlyph158()
    {
        TileInhabitantIdentity identity = Identities.TileInhabitantIdentityProvider.Get(new Headstone(Guid.NewGuid(), new Hero(Guid.NewGuid(), "Ana", 100)));

        Assert.Equal("Headstone", identity.Name);
        Assert.Equal(158, (int)identity.Symbol);
        Assert.Equal(new Color(180, 70, 255), identity.Color);
    }

    [Theory]
    [MemberData(nameof(TileInhabitantTypes))]
    public void EveryDemoTileInhabitant_HasANamedIdentityWithAValidGlyph(Type inhabitantType)
    {
        TileInhabitantIdentity identity = Identities.TileInhabitantIdentityProvider.Get(DemoTypes.CreateUninitialized<TileInhabitant>(inhabitantType));

        Assert.False(string.IsNullOrWhiteSpace(identity.Name));
        Assert.InRange((int)identity.Symbol, 0, FontGlyphCount - 1);
    }

    public static TheoryData<Type> ConversationPageTypes => DemoTypes.ConcreteTypesOf<ConversationPage>();

    [Theory]
    [MemberData(nameof(ConversationPageTypes))]
    public void EveryDemoConversationPage_HasAText(Type pageType)
    {
        ConversationPageIdentity identity = Identities.ConversationPageIdentityProvider.GetIdentity(DemoTypes.CreateUninitialized<ConversationPage>(pageType));

        Assert.False(string.IsNullOrWhiteSpace(identity.Text));
    }

    // ChangePageConversationChoice is a reusable base: each concrete page-changing choice (e.g. BlacksmithStoryChoice) has its own text.
    public static TheoryData<Type> ConversationChoiceTypes => DemoTypes.ConcreteTypesOf<ConversationChoice>(typeof(ChangePageConversationChoice));

    [Theory]
    [MemberData(nameof(ConversationChoiceTypes))]
    public void EveryDemoConversationChoice_HasAText(Type choiceType)
    {
        ConversationChoice choice = DemoTypes.CreateUninitialized<ConversationChoice>(choiceType);
        Character hero = new Hero(Guid.NewGuid(), "Hero", 100);

        //Through the provider, as some choices have values, like the price of a bed.
        Assert.False(string.IsNullOrWhiteSpace(Identities.ConversationChoiceIdentityProvider.GetText(hero, hero, choice)));
    }

    [Theory]
    [InlineData(typeof(PatrolGuard), typeof(Guard))]
    [InlineData(typeof(SentryGuard), typeof(Guard))]
    public void KindsOfGuards_LookAndAreNamedAsAGuard(Type kind, Type guard)
    {
        TileInhabitantIdentity expected = Identities.TileInhabitantIdentityProvider.Get(DemoTypes.CreateUninitialized<TileInhabitant>(guard));
        TileInhabitantIdentity actual = Identities.TileInhabitantIdentityProvider.Get(DemoTypes.CreateUninitialized<TileInhabitant>(kind));

        Assert.Equal((expected.Name, expected.Symbol, expected.Color), (actual.Name, actual.Symbol, actual.Color));
    }

    [Fact]
    public void EveryAnnouncementAndPlaceOfTheBoard_HasItsText()
    {
        Assert.All(Enum.GetValues<CrierAnnouncement>(), x => Assert.False(string.IsNullOrWhiteSpace(Identities.CrierAnnouncementIdentityProvider.Get(x).Text)));
        Assert.All(Enum.GetValues<CityPlace>(), x => Assert.False(string.IsNullOrWhiteSpace(Identities.CityPlaceIdentityProvider.Get(x).Text)));
    }
}
