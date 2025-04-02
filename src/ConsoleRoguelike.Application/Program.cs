using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;
using SadConsole.Configuration;
using System.Reflection;

Settings.WindowTitle = "SadConsole Game";

// Configure how SadConsole starts up
Builder configuration = new Builder()
    .SetScreenSize(RootScreen.ScreenSize.X, RootScreen.ScreenSize.Y)
    .SetStartingScreen(CreateStartingScreen)
    .IsStartingScreenFocused(true)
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

    gameIdentities.Initialize(CreateSkillIdentityProvider(),
                              CreateAbilityIdentityProvider(),
                              CreateCharacterResourceIdentityProvider(),
                              CreateCharacterAttributeIdentityProvider(),
                              CreateItemCategoryIdentityProvider(),
                              CreateItemIdentityProvider());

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
        Type abilityType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key);
        if (abilityType is null)
            throw new Exception($"Ability Type {pair.Key} couldn't be found in Demo assembly");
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
        Type itemType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == pair.Key);
        if (itemType is null)
            throw new Exception($"Item Type {pair.Key} couldn't be found in Demo assembly");
        identities.Add(itemType, pair.Value);
    }

    return new ItemIdentityProvider(identities);
}