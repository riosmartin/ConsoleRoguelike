using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Bodies;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Signposts;
using ConsoleRoguelike.Application.Presentation.Identities.TimeModes;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

/// <summary>
/// Providers whose identities are keyed by an enum value.
/// </summary>
public class EnumIdentityProvidersTests
{
    private static Dictionary<TKey, TIdentity> CreateIdentities<TKey, TIdentity>(Func<TKey, TIdentity> factory) where TKey : struct, Enum
    {
        return Enum.GetValues<TKey>().ToDictionary(x => x, factory);
    }

    private static SkillIdentity CreateSkillIdentity(CharacterSkill skill)
    {
        return new SkillIdentity($"skill-{skill}", $"skill-{skill}.description", $"skill-{skill}.leveling-benefits", $"skill-{skill}.trained-by", Color.White, Color.Gray, 's');
    }

    [Fact]
    public void Constructors_NullIdentities_ThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new CharacterAttributeIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new CharacterResourceIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new SkillIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new StatIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new FactionIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new BodyPartIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new DamageTypeIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ResistanceIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new FabricIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new MaterialIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new ItemCategoryIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new TileIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new MapBorderIdentityProvider(null));
        Assert.Throws<ArgumentNullException>(() => new SignpostMessageIdentityProvider(null));
    }

    [Fact]
    public void ProvidersWithCompletenessCheck_MissingIdentities_ThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new SkillIdentityProvider(new Dictionary<CharacterSkill, SkillIdentity> { { CharacterSkill.Swords, CreateSkillIdentity(CharacterSkill.Swords) } }));
        Assert.Throws<ArgumentException>(() => new StatIdentityProvider(new Dictionary<CharacterStat, StatIdentity> { { CharacterStat.Dodge, new StatIdentity("Dodge", "") } }));
        Assert.Throws<ArgumentException>(() => new DamageTypeIdentityProvider(new Dictionary<DamageType, DamageTypeIdentity> { { DamageType.True, new DamageTypeIdentity("True") } }));
        Assert.Throws<ArgumentException>(() => new ResistanceIdentityProvider(new Dictionary<Resistance, ResistanceIdentity> { { Resistance.Physical, new ResistanceIdentity("Phys", "Physical") } }));
        Assert.Throws<ArgumentException>(() => new BodyPartIdentityProvider(new Dictionary<BodyPart, BodyPartIdentity> { { BodyPart.Head, new BodyPartIdentity("body-part-Head") } }));
        Assert.Throws<ArgumentException>(() => new FactionIdentityProvider(new Dictionary<CharacterFaction, FactionIdentity> { { CharacterFaction.Prey, new FactionIdentity("Prey", Color.Red) } }));
        Assert.Throws<ArgumentException>(() => new MapBorderIdentityProvider(new Dictionary<MapBorder, TileIdentity> { { MapBorder.North, new TileIdentity("North", Color.Red, 'n') } }));
    }

    [Fact]
    public void ProvidersWithoutCompletenessCheck_AcceptPartialIdentities_ButThrowForMissingKeys()
    {
        CharacterAttributeIdentityProvider provider = new CharacterAttributeIdentityProvider(new Dictionary<CharacterAttribute, CharacterAttributeIdentity>
        {
            { CharacterAttribute.Strength, new CharacterAttributeIdentity("attribute-Strength", "attribute-Strength.description") },
        });

        Assert.Equal("Strength", provider.Get(CharacterAttribute.Strength).Name);
        Assert.Throws<KeyNotFoundException>(() => provider.Get(CharacterAttribute.Agility));
    }

    [Fact]
    public void Get_ReturnsTheIdentityOfEachKey()
    {
        CharacterAttributeIdentityProvider attributes = new CharacterAttributeIdentityProvider(CreateIdentities<CharacterAttribute, CharacterAttributeIdentity>(x => new CharacterAttributeIdentity($"attribute-{x}", $"attribute-{x}.description")));
        CharacterResourceIdentityProvider resources = new CharacterResourceIdentityProvider(CreateIdentities<CharacterResource, CharacterResourceIdentity>(x => new CharacterResourceIdentity($"resource-{x}", 'r', Color.Red)));
        SkillIdentityProvider skills = new SkillIdentityProvider(CreateIdentities<CharacterSkill, SkillIdentity>(CreateSkillIdentity));
        StatIdentityProvider stats = new StatIdentityProvider(CreateIdentities<CharacterStat, StatIdentity>(x => new StatIdentity($"stat-{x}")));
        FactionIdentityProvider factions = new FactionIdentityProvider(CreateIdentities<CharacterFaction, FactionIdentity>(x => new FactionIdentity($"faction-{x}", Color.Red)));
        DamageTypeIdentityProvider damageTypes = new DamageTypeIdentityProvider(CreateIdentities<DamageType, DamageTypeIdentity>(x => new DamageTypeIdentity($"damage-type-{x}")));
        ResistanceIdentityProvider resistances = new ResistanceIdentityProvider(CreateIdentities<Resistance, ResistanceIdentity>(x => new ResistanceIdentity($"resistance-{x}", $"resistance-{x}.full-name")));
        FabricIdentityProvider fabrics = new FabricIdentityProvider(CreateIdentities<Fabric, FabricIdentity>(x => new FabricIdentity($"fabric-{x}", $"fabric-{x}.item-name")));
        MaterialIdentityProvider materials = new MaterialIdentityProvider(CreateIdentities<Material, MaterialIdentity>(x => new MaterialIdentity($"material-{x}", $"material-{x}.item-name")));
        ItemCategoryIdentityProvider categories = new ItemCategoryIdentityProvider(CreateIdentities<ItemCategory, ItemCategoryIdentity>(x => new ItemCategoryIdentity($"item-category-{x}", 'c')));
        TileIdentityProvider tiles = new TileIdentityProvider(CreateIdentities<Tile, TileIdentity>(x => new TileIdentity($"tile-{x}", Color.Green, 't')));

        Assert.Equal("Vitality", attributes.Get(CharacterAttribute.Vitality).Name);
        Assert.Equal("Food", resources.Get(CharacterResource.Food).Name);
        Assert.Equal("Crafting", skills.Get(CharacterSkill.Crafting).Name);
        Assert.Equal("Stealing", stats.Get(CharacterStat.Stealing).Name);
        Assert.Equal("Hunter", factions.Get(CharacterFaction.Hunter).Name);
        Assert.Equal("Phantasmal", damageTypes.Get(DamageType.Phantasmal).Name);
        Assert.Equal("Magical", resistances.Get(Resistance.Magical).Name);
        Assert.Equal("Leather", fabrics.Get(Fabric.Leather).Name);
        Assert.Equal("Steel", materials.Get(Material.Steel).Name);
        Assert.Equal("Shield", categories.Get(ItemCategory.Shield).Name);
        Assert.Equal("Water", tiles.Get(Tile.Water).Name);
    }

    [Fact]
    public void SignpostMessageProvider_Get_UsesTheSignpostMessage()
    {
        SignpostMessageIdentity identity = new SignpostMessageIdentity("signpost-RickardsArmory");
        SignpostMessageIdentityProvider provider = new SignpostMessageIdentityProvider(new Dictionary<SignpostMessage, SignpostMessageIdentity>
        {
            { SignpostMessage.RickardsArmory, identity },
        });

        Assert.Same(identity, provider.Get(new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory)));
    }

    [Fact]
    public void TimeModes_EachHaveANameAColorAndTheirTexts()
    {
        Assert.Throws<ArgumentNullException>(() => new TimeModeIdentityProvider(null));

        foreach (TimeMode timeMode in Enum.GetValues<TimeMode>())
        {
            TimeModeIdentity identity = GameIdentities.Instance.TimeModeIdentityProvider.Get(timeMode);

            Assert.False(string.IsNullOrWhiteSpace(identity.Name));
            Assert.NotEqual(default, identity.Color);
            Assert.False(string.IsNullOrWhiteSpace(identity.GetSwitchedByHeroText()));
            Assert.Contains("Bo", identity.GetSwitchedByPlayerText("Bo"));
            Assert.False(string.IsNullOrWhiteSpace(identity.GetChangedText()));
        }
    }
}
