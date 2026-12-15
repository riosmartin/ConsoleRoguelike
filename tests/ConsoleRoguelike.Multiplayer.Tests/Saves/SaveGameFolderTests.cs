using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Multiplayer.Serialization;

namespace ConsoleRoguelike.Multiplayer.Tests.Saves;

/// <summary>
/// Save files in a folder of their own: names, listing, writing a new file each time, and reading the world back.
/// </summary>
public class SaveGameFolderTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSaves-" + Guid.NewGuid().ToString("N"));
    private readonly StateJsonSerializer _states = new StateJsonSerializer(DemoContent.TypeNames);
    private readonly SaveGameFolder _folder;
    private readonly WorldState _world = TestGames.CreateWorld(new List<string> { "Ana", "Bo" }).CaptureState();

    public SaveGameFolderTests()
    {
        _folder = new SaveGameFolder(_directory, _states, "build-a");
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, true);
    }

    private SaveGameInfo Save(string name, DateTime? savedAt = null)
    {
        return _folder.Save(name, false, "Ana", new List<string> { "Ana", "Bo" }, _world, savedAt);
    }

    [Theory]
    [InlineData("First save")]
    [InlineData("save_2-b")]
    [InlineData("\u00D1and\u00FA 3")]
    public void IsValidName_LettersDigitsSpacesDashesAndUnderscores_AreValid(string name)
    {
        Assert.True(SaveGameFolder.IsValidName(name, out SaveGameError? error));
        Assert.Null(error);
    }

    [Theory]
    [InlineData("", SaveGameError.NameMissing)]
    [InlineData("   ", SaveGameError.NameMissing)]
    [InlineData(null, SaveGameError.NameMissing)]
    [InlineData("a/b", SaveGameError.NameWithInvalidCharacters)]
    [InlineData("save.old", SaveGameError.NameWithInvalidCharacters)]
    [InlineData("what?", SaveGameError.NameWithInvalidCharacters)]
    [InlineData("con", SaveGameError.NameReserved)]
    [InlineData("LPT1", SaveGameError.NameReserved)]
    [InlineData("12345678901234567890123456789012345678901", SaveGameError.NameTooLong)]
    public void IsValidName_OtherNames_AreInvalid(string name, SaveGameError expected)
    {
        Assert.False(SaveGameFolder.IsValidName(name, out SaveGameError? error));
        Assert.Equal(expected, error);
    }

    [Fact]
    public void Save_WritesANewFile_ListedWithItsInformation()
    {
        DateTime savedAt = new DateTime(2026, 5, 4, 3, 2, 1, DateTimeKind.Utc);

        SaveGameInfo saved = _folder.Save("  Before the cave ", true, "Potamia", new List<string> { "Potamia" }, _world, savedAt);

        SaveGameInfo listed = Assert.Single(_folder.List());
        Assert.Equal(Path.Combine(_directory, "Before the cave.save"), saved.FilePath);
        Assert.True(File.Exists(saved.FilePath));
        Assert.Equivalent(saved, listed);
        Assert.Equal("Before the cave", listed.Name);
        Assert.Equal(savedAt, listed.SavedAt);
        Assert.Equal(DateTimeKind.Utc, listed.SavedAt.Kind);
        Assert.True(listed.SinglePlayer);
        Assert.Equal("Potamia", listed.HostName);
        Assert.Equal(new[] { "Potamia" }, listed.Players);
        Assert.Equal(GameProtocol.Version, listed.ProtocolVersion);
        Assert.Equal("build-a", listed.BuildFingerprint);
    }

    [Fact]
    public void List_IsNewestFirst()
    {
        Save("Old", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Save("Newest", new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        Save("Middle", new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));

        Assert.Equal(new[] { "Newest", "Middle", "Old" }, _folder.List().Select(x => x.Name));
    }

    [Fact]
    public void List_WithoutTheFolder_IsEmpty()
    {
        Assert.Empty(_folder.List());
        Assert.False(Directory.Exists(_directory));
    }

    [Fact]
    public void List_SkipsFilesThatAreNotSaves()
    {
        Save("Good");
        File.WriteAllText(Path.Combine(_directory, "Broken.save"), "not a save");
        File.WriteAllText(Path.Combine(_directory, "bans.json"), "[]");

        Assert.Equal(new[] { "Good" }, _folder.List().Select(x => x.Name));
    }

    [Theory]
    [InlineData("Camp")]
    [InlineData("CAMP")]
    [InlineData(" camp ")]
    public void Save_NameAlreadyUsed_IgnoringCase_IsRefused(string name)
    {
        Save("Camp");

        SaveGameException exception = Assert.Throws<SaveGameException>(() => Save(name));

        Assert.StartsWith("There is already a save called", exception.Message);
        Assert.Equal(SaveGameError.NameInUse, exception.Error);
        Assert.Single(_folder.List());
    }

    [Fact]
    public void Save_InvalidName_IsRefused()
    {
        SaveGameException exception = Assert.Throws<SaveGameException>(() => Save("../outside"));

        Assert.Equal("The name can only have letters, digits, spaces, '-' and '_'", exception.Message);
        Assert.False(Directory.Exists(_directory));
    }

    [Fact]
    public void Load_ReadsTheSameWorldBack()
    {
        SaveGameInfo info = Save("Camp");

        SaveGame save = _folder.Load(info);

        Assert.Equivalent(info, save.Info);
        Assert.Equal(_states.SerializeWorld(_world), _states.SerializeWorld(save.World));
    }

    [Fact]
    public void Load_TheWorldCanBeRestoredAndPlayed()
    {
        SaveGame save = _folder.Load(Save("Camp"));

        World world = World.RestoreState(save.World, DemoContent.CreateProperties());

        Assert.Equal(new[] { "Ana", "Bo" }, world.Players.Select(x => x.Name));
        Assert.Same(world.Players[0], world.CurrentCharacter());
    }

    [Fact]
    public void Load_TheWholeCity_KeepsThePostsHomesStashAndLastAnnouncement()
    {
        World city = new WorldGenerator().Generate(new List<string> { "Ana", "Bo" });
        List<TileInhabitant> people = city.CurrentMap.Inhabitants.Values.Select(x => x.Object).ToList();
        BankVault vault = people.OfType<BankVault>().Single();
        Item item = city.Players[0].GetItems().First();
        vault.AddItem(item);
        vault.AlterGold(345, new EventBag());
        TownCrier crier = people.OfType<TownCrier>().Single();
        crier.RememberAnnouncement(CrierAnnouncement.NoBathingInTheMoat, 7);
        SaveGameInfo info = _folder.Save("City", false, "Ana", new List<string> { "Ana", "Bo" }, city.CaptureState());

        World loaded = World.RestoreState(_folder.Load(info).World, city.Properties);

        List<TileInhabitant> loadedPeople = loaded.CurrentMap.Inhabitants.Values.Select(x => x.Object).ToList();
        BankVault loadedVault = loadedPeople.OfType<BankVault>().Single();
        Assert.Equal((345, item.Id), (loadedVault.Gold, loadedVault.GetItems().Single().Id));
        TownCrier loadedCrier = loadedPeople.OfType<TownCrier>().Single();
        Assert.Equal((new Point(63, 38), 7, CrierAnnouncement.NoBathingInTheMoat),
                     (loadedCrier.Post, loadedCrier.LastAnnouncementRound.Value, loadedCrier.LastAnnouncement.Value));
        Assert.Equal(people.OfType<SentryGuard>().Select(x => x.Post).OrderBy(x => x.X).ThenBy(x => x.Y),
                     loadedPeople.OfType<SentryGuard>().Select(x => x.Post).OrderBy(x => x.X).ThenBy(x => x.Y));
        Assert.Equal(people.OfType<Citizen>().Select(x => x.Home).OrderBy(x => x.X).ThenBy(x => x.Y),
                     loadedPeople.OfType<Citizen>().Select(x => x.Home).OrderBy(x => x.X).ThenBy(x => x.Y));
    }

    //A save file written by hand, with the given protocol version and world.
    private string WriteFile(string name, int protocolVersion, string worldJson)
    {
        Directory.CreateDirectory(_directory);
        string path = Path.Combine(_directory, name + SaveGameFolder.Extension);
        string json = $"{{\"Name\":\"{name}\",\"SavedAt\":\"2026-01-01T00:00:00.0000000Z\",\"SinglePlayer\":true,\"HostName\":\"Ana\",\"Players\":[\"Ana\"],\"ProtocolVersion\":{protocolVersion},\"BuildFingerprint\":\"old\",\"World\":{worldJson}}}";
        using FileStream file = File.Create(path);
        using System.IO.Compression.GZipStream gzip = new System.IO.Compression.GZipStream(file, System.IO.Compression.CompressionLevel.Optimal);
        using StreamWriter writer = new StreamWriter(gzip);
        writer.Write(json);
        return path;
    }

    [Fact]
    public void Load_FromAnotherBuildOfTheSameVersion_IsLoaded()
    {
        SaveGameInfo info = Save("Camp");
        SaveGameFolder otherBuild = new SaveGameFolder(_directory, _states, "build-b");

        SaveGame save = otherBuild.Load(info);

        Assert.Equal("build-a", save.Info.BuildFingerprint);
        Assert.Equal(_states.SerializeWorld(_world), _states.SerializeWorld(save.World));
    }

    [Fact]
    public void Load_FromAnotherProtocolVersion_IsRefused()
    {
        WriteFile("Ancient", GameProtocol.Version + 1, _states.SerializeWorld(_world));
        SaveGameInfo info = Assert.Single(_folder.List());

        SaveGameException exception = Assert.Throws<SaveGameException>(() => _folder.Load(info));

        Assert.Equal("This save is from another version of the game", exception.Message);
        Assert.Equal(SaveGameError.AnotherVersion, exception.Error);
    }

    [Fact]
    public void Load_WorldThatIsNotAWorld_IsReportedAsASaveError()
    {
        WriteFile("Strange", GameProtocol.Version, "[1, 2]");
        SaveGameInfo info = Assert.Single(_folder.List());

        SaveGameException exception = Assert.Throws<SaveGameException>(() => _folder.Load(info));

        Assert.StartsWith("The save couldn't be read", exception.Message);
        Assert.Equal(SaveGameError.NotReadable, exception.Error);
    }

    [Fact]
    public void Load_BrokenFile_IsReportedAsASaveError()
    {
        string path = Path.Combine(_directory, "Broken.save");
        Directory.CreateDirectory(_directory);
        File.WriteAllText(path, "not a save");

        SaveGameException exception = Assert.Throws<SaveGameException>(() => _folder.Load(new SaveGameInfo("Broken", DateTime.UtcNow, false, "Ana", new List<string>(), 1, "build-a") { FilePath = path }));

        Assert.StartsWith("The save couldn't be read", exception.Message);
        Assert.Equal(SaveGameError.NotReadable, exception.Error);
    }

    [Fact]
    public void Constructor_WithoutItsParts_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new SaveGameFolder(null, _states, "b"));
        Assert.Throws<ArgumentNullException>(() => new SaveGameFolder(_directory, null, "b"));
        Assert.Throws<ArgumentNullException>(() => new SaveGameFolder(_directory, _states, null));
    }
}
