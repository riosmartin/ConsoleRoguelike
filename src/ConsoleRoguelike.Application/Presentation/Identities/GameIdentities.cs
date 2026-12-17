using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Announcements;
using ConsoleRoguelike.Application.Presentation.Identities.Cities;
using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Bodies;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Crafting;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Misc;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Presentation.Identities.Signposts;
using ConsoleRoguelike.Application.Presentation.Identities.TimeModes;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;
using System.Reflection;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Demo.Items.Fabrics;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class GameIdentities
{
    public static readonly GameIdentities Instance = new GameIdentities();
    public TileIdentityProvider TileIdentityProvider { get; }
    public MapBorderIdentityProvider MapBorderIdentityProvider { get; }
    public TileInhabitantIdentityProvider TileInhabitantIdentityProvider { get; }
    public SkillIdentityProvider SkillIdentityProvider { get; }
    public ItemCategoryIdentityProvider ItemCategoryIdentityProvider { get; }
    public MaterialIdentityProvider MaterialIdentityProvider { get; }
    public FabricIdentityProvider FabricIdentityProvider { get; }
    public ItemIdentityProvider ItemIdentityProvider { get; }
    public AbilityIdentityProvider AbilityIdentityProvider { get; }
    public CharacterResourceIdentityProvider CharacterResourceIdentityProvider { get; }
    public CharacterAttributeIdentityProvider CharacterAttributeIdentityProvider { get; }
    public FactionIdentityProvider FactionIdentityProvider { get; }
    public BodyPartIdentityProvider BodyPartIdentityProvider { get; }
    public StatIdentityProvider StatIdentityProvider { get; }
    public DamageTypeIdentityProvider DamageTypeIdentityProvider { get; }
    public ResistanceIdentityProvider ResistanceIdentityProvider { get; }
    public OnHitEffectIdentityProvider OnHitEffectIdentityProvider { get; }
    public ItemEnchantmentIdentityProvider ItemEnchantmentIdentityProvider { get; }
    public ConversationPageIdentityProvider ConversationPageIdentityProvider { get; }
    public ConversationChoiceIdentityProvider ConversationChoiceIdentityProvider { get; }
    public SignpostMessageIdentityProvider SignpostMessageIdentityProvider { get; }
    public CrierAnnouncementIdentityProvider CrierAnnouncementIdentityProvider { get; }
    public CityPlaceIdentityProvider CityPlaceIdentityProvider { get; }
    public PlayerIdentityProvider PlayerIdentityProvider { get; }
    public MiscIdentityProvider MiscIdentityProvider { get; }
    public TimeModeIdentityProvider TimeModeIdentityProvider { get; }
    public RecipeIdentityProvider RecipeIdentityProvider { get; }
    public RecipeCategoryIdentityProvider RecipeCategoryIdentityProvider { get; }
    public CraftingSourceIdentityProvider CraftingSourceIdentityProvider { get; }
    public IngredientGroupIdentityProvider IngredientGroupIdentityProvider { get; }
    
    private GameIdentities()
    {
        TileInhabitantIdentityProvider = CreateTileInhabitantIdentityProvider();
        TileIdentityProvider = CreateTileIdentityProvider();
        MapBorderIdentityProvider = CreateMapBorderIdentityProvider();
        SkillIdentityProvider = CreateSkillIdentityProvider();
        AbilityIdentityProvider = CreateAbilityIdentityProvider();
        CharacterResourceIdentityProvider = CreateCharacterResourceIdentityProvider();
        CharacterAttributeIdentityProvider = CreateCharacterAttributeIdentityProvider();
        FactionIdentityProvider = CreateFactionIdentityProvider();
        BodyPartIdentityProvider = CreateBodyPartIdentityProvider();
        ItemCategoryIdentityProvider = CreateItemCategoryIdentityProvider();
        MaterialIdentityProvider = CreateMaterialIdentityProvider();
        FabricIdentityProvider = CreateFabricIdentityProvider();
        ItemIdentityProvider = CreateItemIdentityProvider();
        StatIdentityProvider = CreateCharacterStatIdentityProvider();
        DamageTypeIdentityProvider = CreateDamageTypeIdentityProvider();
        ResistanceIdentityProvider = CreateResistanceIdentityProvider();
        OnHitEffectIdentityProvider = CreateOnHitEffectIdentityProvider();
        ItemEnchantmentIdentityProvider = CreateItemEnchantmentIdentityProvider();
        ConversationPageIdentityProvider = CreateConversationPageIdentityProvider();
        ConversationChoiceIdentityProvider = CreateConversationChoiceIdentityProvider();
        SignpostMessageIdentityProvider = CreateSignpostMessageIdentityProvider();
        CrierAnnouncementIdentityProvider = CreateCrierAnnouncementIdentityProvider();
        CityPlaceIdentityProvider = CreateCityPlaceIdentityProvider();
        TimeModeIdentityProvider = CreateTimeModeIdentityProvider();
        PlayerIdentityProvider = CreatePlayerIdentityProvider();
        MiscIdentityProvider = CreateMiscIdentityProvider();
        RecipeIdentityProvider = CreateRecipeIdentityProvider();
        RecipeCategoryIdentityProvider = CreateRecipeCategoryIdentityProvider();
        CraftingSourceIdentityProvider = CreateCraftingSourceIdentityProvider();
        IngredientGroupIdentityProvider = CreateIngredientGroupIdentityProvider();
    }

    private CrierAnnouncementIdentityProvider CreateCrierAnnouncementIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.CrierAnnouncements.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CrierAnnouncement, CrierAnnouncementIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CrierAnnouncement, CrierAnnouncementIdentity>>(identitiesString);
        return new CrierAnnouncementIdentityProvider(identities);
    }

    private TimeModeIdentityProvider CreateTimeModeIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.TimeModes.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<TimeMode, TimeModeIdentity> identities = JsonConvert.DeserializeObject<Dictionary<TimeMode, TimeModeIdentity>>(identitiesString);
        return new TimeModeIdentityProvider(identities);
    }

    private CityPlaceIdentityProvider CreateCityPlaceIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.CityPlaces.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CityPlace, CityPlaceIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CityPlace, CityPlaceIdentity>>(identitiesString);
        return new CityPlaceIdentityProvider(identities);
    }

    private PlayerIdentityProvider CreatePlayerIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Players.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identityString = reader.ReadToEnd();

        return new PlayerIdentityProvider(JsonConvert.DeserializeObject<PlayerIdentity>(identityString));
    }

    private MiscIdentityProvider CreateMiscIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Misc.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<MiscElement, MiscIdentity> identities = JsonConvert.DeserializeObject<Dictionary<MiscElement, MiscIdentity>>(identitiesString);
        return new MiscIdentityProvider(identities);
    }


    SkillIdentityProvider CreateSkillIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Skills.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CharacterSkill, SkillIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterSkill, SkillIdentity>>(identitiesString);
        return new SkillIdentityProvider(identities);
    }

    private CharacterResourceIdentityProvider CreateCharacterResourceIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.CharacterResources.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CharacterResource, CharacterResourceIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterResource, CharacterResourceIdentity>>(identitiesString);
        return new CharacterResourceIdentityProvider(identities);
    }

    private AbilityIdentityProvider CreateAbilityIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Abilities.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, AbilityIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, AbilityIdentity>>(identitiesString);
        Dictionary<Type, AbilityIdentity> identities = new Dictionary<Type, AbilityIdentity>();

        foreach (KeyValuePair<string, AbilityIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type abilityType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Ability Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(abilityType, pair.Value);
        }

        return new AbilityIdentityProvider(identities);
    }

    private CharacterAttributeIdentityProvider CreateCharacterAttributeIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Attributes.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CharacterAttribute, CharacterAttributeIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterAttribute, CharacterAttributeIdentity>>(identitiesString);
        return new CharacterAttributeIdentityProvider(identities);
    }

    private FactionIdentityProvider CreateFactionIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Factions.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CharacterFaction, FactionIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterFaction, FactionIdentity>>(identitiesString);
        return new FactionIdentityProvider(identities);
    }

    private BodyPartIdentityProvider CreateBodyPartIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.BodyParts.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<BodyPart, BodyPartIdentity> identities = JsonConvert.DeserializeObject<Dictionary<BodyPart, BodyPartIdentity>>(identitiesString);
        return new BodyPartIdentityProvider(identities);
    }

    private StatIdentityProvider CreateCharacterStatIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Stats.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CharacterStat, StatIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterStat, StatIdentity>>(identitiesString);
        return new StatIdentityProvider(identities);
    }

    private ItemCategoryIdentityProvider CreateItemCategoryIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.ItemCategories.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<ItemCategory, ItemCategoryIdentity> identities = JsonConvert.DeserializeObject<Dictionary<ItemCategory, ItemCategoryIdentity>>(identitiesString);
        return new ItemCategoryIdentityProvider(identities);
    }

    private ItemIdentityProvider CreateItemIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Items.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, ItemIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, ItemIdentity>>(identitiesString);
        Dictionary<Type, ItemIdentity> identities = new Dictionary<Type, ItemIdentity>();

        foreach (KeyValuePair<string, ItemIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type itemType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Item Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(itemType, pair.Value);
        }

        return new ItemIdentityProvider(identities);
    }

    private DamageTypeIdentityProvider CreateDamageTypeIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.DamageTypes.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<DamageType, DamageTypeIdentity> identities = JsonConvert.DeserializeObject<Dictionary<DamageType, DamageTypeIdentity>>(identitiesString);
        return new DamageTypeIdentityProvider(identities);
    }

    private ResistanceIdentityProvider CreateResistanceIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Resistances.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<Resistance, ResistanceIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Resistance, ResistanceIdentity>>(identitiesString);
        return new ResistanceIdentityProvider(identities);
    }

    
    private OnHitEffectIdentityProvider CreateOnHitEffectIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.OnHitEffects.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, OnHitEffectIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, OnHitEffectIdentity>>(identitiesString);
        Dictionary<Type, OnHitEffectIdentity> identities = new Dictionary<Type, OnHitEffectIdentity>();

        foreach (KeyValuePair<string, OnHitEffectIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type onHitEffectType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"OnHitEffect Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(onHitEffectType, pair.Value);
        }

        return new OnHitEffectIdentityProvider(identities);
    }

    private ItemEnchantmentIdentityProvider CreateItemEnchantmentIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.ItemEnchantments.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, ItemEnchantmentIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, ItemEnchantmentIdentity>>(identitiesString);
        Dictionary<Type, ItemEnchantmentIdentity> identities = new Dictionary<Type, ItemEnchantmentIdentity>();

        foreach (KeyValuePair<string, ItemEnchantmentIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type enchantmentType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"ItemEnchantment Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(enchantmentType, pair.Value);
        }

        return new ItemEnchantmentIdentityProvider(identities);
    }

    private TileInhabitantIdentityProvider CreateTileInhabitantIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.TileInhabitants.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, TileInhabitantIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, TileInhabitantIdentity>>(identitiesString);
        Dictionary<Type, TileInhabitantIdentity> identities = new Dictionary<Type, TileInhabitantIdentity>();

        foreach (KeyValuePair<string, TileInhabitantIdentity> pair in identitiesData)
        {
            //Most inhabitants are Demo content, but some belong to the rules themselves, like the headstone.
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type abilityType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key)
                               ?? typeof(TileInhabitant).Assembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key)
                               ?? throw new Exception($"TileInhabitant Type {pair.Key} couldn't be found in Demo or GameRules assemblies");
            identities.Add(abilityType, pair.Value);
        }

        return new TileInhabitantIdentityProvider(identities);
    }

    private MapBorderIdentityProvider CreateMapBorderIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.MapBorders.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<MapBorder, TileIdentity> identities = JsonConvert.DeserializeObject<Dictionary<MapBorder, TileIdentity>>(identitiesString);
        return new MapBorderIdentityProvider(identities);
    }

    private TileIdentityProvider CreateTileIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Tiles.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<Tile, TileIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Tile, TileIdentity>>(identitiesString);
        return new TileIdentityProvider(identities);
    }

    private ConversationPageIdentityProvider CreateConversationPageIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.ConversationPages.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, ConversationPageIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, ConversationPageIdentity>>(identitiesString);
        Dictionary<Type, ConversationPageIdentity> identities = new Dictionary<Type, ConversationPageIdentity>();

        foreach (KeyValuePair<string, ConversationPageIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type conversationPageType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Conversationpage Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(conversationPageType, pair.Value);
        }

        return new ConversationPageIdentityProvider(identities);
    }

    private ConversationChoiceIdentityProvider CreateConversationChoiceIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.ConversationChoices.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, ConversationChoiceIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, ConversationChoiceIdentity>>(identitiesString);
        Dictionary<Type, ConversationChoiceIdentity> identities = new Dictionary<Type, ConversationChoiceIdentity>();

        foreach (KeyValuePair<string, ConversationChoiceIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type conversationChoiceType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Conversationpage Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(conversationChoiceType, pair.Value);
        }

        return new ConversationChoiceIdentityProvider(identities);
    }

    private SignpostMessageIdentityProvider CreateSignpostMessageIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.SignpostMessages.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<SignpostMessage, SignpostMessageIdentity> identities = JsonConvert.DeserializeObject<Dictionary<SignpostMessage, SignpostMessageIdentity>>(identitiesString);
        return new SignpostMessageIdentityProvider(identities);
    }

    private MaterialIdentityProvider CreateMaterialIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Materials.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<Material, MaterialIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Material, MaterialIdentity>>(identitiesString);
        return new MaterialIdentityProvider(identities);
    }

    private FabricIdentityProvider CreateFabricIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Fabrics.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<Fabric, FabricIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Fabric, FabricIdentity>>(identitiesString);
        return new FabricIdentityProvider(identities);
    }

    private RecipeIdentityProvider CreateRecipeIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Recipes.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, RecipeIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, RecipeIdentity>>(identitiesString);
        Dictionary<Type, RecipeIdentity> identities = new Dictionary<Type, RecipeIdentity>();

        foreach (KeyValuePair<string, RecipeIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type recipeType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Recipe Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(recipeType, pair.Value);
        }

        return new RecipeIdentityProvider(identities);
    }

    private RecipeCategoryIdentityProvider CreateRecipeCategoryIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.RecipeCategories.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<RecipeCategory, RecipeCategoryIdentity> identities = JsonConvert.DeserializeObject<Dictionary<RecipeCategory, RecipeCategoryIdentity>>(identitiesString);
        return new RecipeCategoryIdentityProvider(identities);
    }

    private CraftingSourceIdentityProvider CreateCraftingSourceIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.CraftingSources.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<CraftingSource, CraftingSourceIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CraftingSource, CraftingSourceIdentity>>(identitiesString);
        return new CraftingSourceIdentityProvider(identities);
    }

    private IngredientGroupIdentityProvider CreateIngredientGroupIdentityProvider()
    {
        var resourceName = $"ConsoleRoguelike.Application.Files.Identities.IngredientGroups.json";

        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
        string identitiesString = reader.ReadToEnd();

        Dictionary<string, IngredientGroupIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, IngredientGroupIdentity>>(identitiesString);
        Dictionary<Type, IngredientGroupIdentity> identities = new Dictionary<Type, IngredientGroupIdentity>();

        foreach (KeyValuePair<string, IngredientGroupIdentity> pair in identitiesData)
        {
            Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
            Type groupType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Ingredient group Type {pair.Key} couldn't be found in Demo assembly");
            identities.Add(groupType, pair.Value);
        }

        return new IngredientGroupIdentityProvider(identities);
    }
}