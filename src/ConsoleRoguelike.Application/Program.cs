using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Signposts;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using Newtonsoft.Json;
using SadConsole.Configuration;
using System.Reflection;

Settings.WindowTitle = "SadConsole Game";

// Configure how SadConsole starts up
Builder configuration = new Builder()
    .SetScreenSize(RootScreen.ScreenSize.X, RootScreen.ScreenSize.Y)
    .SetStartingScreen(CreateStartingScreen)
    .IsStartingScreenFocused(true)
    .ConfigureFonts("Fonts\\DefaultFont.font")
    ;

// Setup the engine and start the game
Game.Create(configuration);
Game.Instance.Run();
Game.Instance.Dispose();

IScreenObject CreateStartingScreen(GameHost host)
{
    //Game.Instance.ToggleFullScreen();
    WorldGenerator worldGenerator = new WorldGenerator();
    GameIdentities gameIdentities = GameIdentities.Instance;

    gameIdentities.Initialize(CreateTileInhabitantIdentityProvider(),
                              CreateTileIdentityProvider(),
                              CreateSkillIdentityProvider(),
                              CreateAbilityIdentityProvider(),
                              CreateCharacterResourceIdentityProvider(),
                              CreateCharacterAttributeIdentityProvider(),
                              CreateCharacterStatIdentityProvider(),
                              CreateItemCategoryIdentityProvider(),
                              CreateItemIdentityProvider(),
                              CreateMaterialIdentityProvider(),
                              CreateDamageTypeIdentityProvider(),
                              CreateOnHitEffectIdentityProvider(),
                              CreateItemEnchantmentIdentityProvider(),
                              CreateConversationPageIdentityProvider(),
                              CreateConversationChoiceIdentityProvider(),
                              CreateSignpostMessageIdentityProvider());

    return new RootScreen(worldGenerator.Generate());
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

CharacterResourceIdentityProvider CreateCharacterResourceIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.CharacterResources.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<CharacterResource, CharacterResourceIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterResource, CharacterResourceIdentity>>(identitiesString);
    return new CharacterResourceIdentityProvider(identities);
}

AbilityIdentityProvider CreateAbilityIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Abilities.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<string, AbilityIdentity> identitiesData = JsonConvert.DeserializeObject<Dictionary<string, AbilityIdentity>>(identitiesString);
    Dictionary<Type, AbilityIdentity> identities = new Dictionary<Type, AbilityIdentity>();

    foreach(KeyValuePair<string, AbilityIdentity> pair in identitiesData)
    {
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type abilityType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Ability Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(abilityType, pair.Value);
    }

    return new AbilityIdentityProvider(identities);
}

CharacterAttributeIdentityProvider CreateCharacterAttributeIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Attributes.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<CharacterAttribute, CharacterAttributeIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterAttribute, CharacterAttributeIdentity>>(identitiesString);
    return new CharacterAttributeIdentityProvider(identities);
}

StatIdentityProvider CreateCharacterStatIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Stats.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<CharacterStat, StatIdentity> identities = JsonConvert.DeserializeObject<Dictionary<CharacterStat, StatIdentity>>(identitiesString);
    return new StatIdentityProvider(identities);
}

ItemCategoryIdentityProvider CreateItemCategoryIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.ItemCategories.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<ItemCategory, ItemCategoryIdentity> identities = JsonConvert.DeserializeObject<Dictionary<ItemCategory, ItemCategoryIdentity>>(identitiesString);
    return new ItemCategoryIdentityProvider(identities);
}

ItemIdentityProvider CreateItemIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("ConsoleRoguelike.Demo"));
        Type itemType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Item Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(itemType, pair.Value);
    }

    return new ItemIdentityProvider(identities);
}

DamageTypeIdentityProvider CreateDamageTypeIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.DamageTypes.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<DamageType, DamageTypeIdentity> identities = JsonConvert.DeserializeObject<Dictionary<DamageType, DamageTypeIdentity>>(identitiesString);
    return new DamageTypeIdentityProvider(identities);
}

OnHitEffectIdentityProvider CreateOnHitEffectIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type onHitEffectType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"OnHitEffect Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(onHitEffectType, pair.Value);
    }

    return new OnHitEffectIdentityProvider(identities);
}

ItemEnchantmentIdentityProvider CreateItemEnchantmentIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type enchantmentType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"ItemEnchantment Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(enchantmentType, pair.Value);
    }

    return new ItemEnchantmentIdentityProvider(identities);
}

TileInhabitantIdentityProvider CreateTileInhabitantIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type abilityType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"TileInhabitant Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(abilityType, pair.Value);
    }

    return new TileInhabitantIdentityProvider(identities);
}

TileIdentityProvider CreateTileIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Tiles.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<Tile, TileIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Tile, TileIdentity>>(identitiesString);
    return new TileIdentityProvider(identities);
}

ConversationPageIdentityProvider CreateConversationPageIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type conversationPageType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Conversationpage Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(conversationPageType, pair.Value);
    }

    return new ConversationPageIdentityProvider(identities);
}

ConversationChoiceIdentityProvider CreateConversationChoiceIdentityProvider()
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
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        Type conversationChoiceType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key) ?? throw new Exception($"Conversationpage Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(conversationChoiceType, pair.Value);
    }

    return new ConversationChoiceIdentityProvider(identities);
}

SignpostMessageIdentityProvider CreateSignpostMessageIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.SignpostMessages.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<SignpostMessage, SignpostMessageIdentity> identities = JsonConvert.DeserializeObject<Dictionary<SignpostMessage, SignpostMessageIdentity>>(identitiesString);
    return new SignpostMessageIdentityProvider(identities);
}

MaterialIdentityProvider CreateMaterialIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Materials.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string identitiesString = reader.ReadToEnd();

    Dictionary<Material, MaterialIdentity> identities = JsonConvert.DeserializeObject<Dictionary<Material, MaterialIdentity>>(identitiesString);
    return new MaterialIdentityProvider(identities);
}
