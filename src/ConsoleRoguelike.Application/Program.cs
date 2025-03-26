using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Skills;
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

    SkillIdentityProvider skillIdentityProvider = CreateSkillIdentityProvider();


    gameIdentities.Initialize(skillIdentityProvider);

    return new RootScreen(worldGenerator.Generate());
}

SkillIdentityProvider CreateSkillIdentityProvider()
{
    var resourceName = $"ConsoleRoguelike.Application.Files.Identities.Skills.json";

    var assembly = Assembly.GetExecutingAssembly();
    using Stream stream = assembly.GetManifestResourceStream(resourceName);
    using StreamReader reader = new StreamReader(stream);
    string skillIdentitiesString = reader.ReadToEnd();

    Dictionary<CharacterSkill, SkillIdentity> skillIdentities = JsonConvert.DeserializeObject<Dictionary<CharacterSkill, SkillIdentity>>(skillIdentitiesString);
    return new SkillIdentityProvider(skillIdentities);
}



