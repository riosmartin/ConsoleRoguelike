using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.IO.Compression;

namespace ConsoleRoguelike.Multiplayer.Saves;

/// <summary>
/// The folder with the save files. Each save is a new file, <c>name.save</c>: GZip-compressed JSON with the save's information first
/// and the world last (as <see cref="StateJsonSerializer.SerializeWorld"/> writes it), so the list of saves reads only the information.
/// A save from another protocol version is refused when loading. One from another build of the same version is loaded: the build
/// changes with any change to the code, and saves are kept across them. If that build's world can't be read, loading says so.
/// </summary>
public class SaveGameFolder
{
    public const string Extension = ".save";
    public const int MaxNameLength = 40;

    //Windows doesn't allow these as file names, whatever their extension.
    private static readonly HashSet<string> ReservedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
    };

    private const string WorldProperty = "World";

    private readonly StateJsonSerializer _states;
    private readonly string _buildFingerprint;

    public string Directory { get; }

    public SaveGameFolder(string directory, StateJsonSerializer states, string buildFingerprint)
    {
        Directory = directory ?? throw new ArgumentNullException(nameof(directory));
        _states = states ?? throw new ArgumentNullException(nameof(states));
        _buildFingerprint = buildFingerprint ?? throw new ArgumentNullException(nameof(buildFingerprint));
    }

    /// <summary>
    /// Save names have letters, digits, spaces, '-' and '_' only, so they are always valid file names.
    /// </summary>
    public static bool IsValidName(string name, out SaveGameError? error)
    {
        string trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length == 0)
            error = SaveGameError.NameMissing;
        else if (trimmed.Length > MaxNameLength)
            error = SaveGameError.NameTooLong;
        else if (!trimmed.All(x => char.IsLetterOrDigit(x) || x == ' ' || x == '-' || x == '_'))
            error = SaveGameError.NameWithInvalidCharacters;
        else if (ReservedNames.Contains(trimmed))
            error = SaveGameError.NameReserved;
        else
            error = null;
        return error is null;
    }

    private static string DescribeNameError(SaveGameError? error)
    {
        return error switch
        {
            SaveGameError.NameMissing => "Write a name for the save",
            SaveGameError.NameTooLong => $"The name can't be longer than {MaxNameLength} characters",
            SaveGameError.NameWithInvalidCharacters => "The name can only have letters, digits, spaces, '-' and '_'",
            _ => "That name can't be used for a file",
        };
    }

    /// <summary>
    /// Every save in the folder, newest first. Files that can't be read aren't listed.
    /// </summary>
    public List<SaveGameInfo> List()
    {
        if (!System.IO.Directory.Exists(Directory))
            return new List<SaveGameInfo>();

        List<SaveGameInfo> saves = new List<SaveGameInfo>();
        foreach (string path in System.IO.Directory.GetFiles(Directory, "*" + Extension))
        {
            try
            {
                saves.Add(Read(path, false).Info);
            }
            catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException or SaveGameException or UnauthorizedAccessException)
            {
                //A broken or foreign file isn't a save to offer.
            }
        }
        return saves.OrderByDescending(x => x.SavedAt).ToList();
    }

    /// <summary>
    /// Writes a new save. The name must be valid and not used yet, ignoring case.
    /// </summary>
    /// <exception cref="SaveGameException">The name is invalid or used, or the file can't be written.</exception>
    public SaveGameInfo Save(string name, bool singlePlayer, string hostName, List<string> players, WorldState world, DateTime? savedAt = null)
    {
        if (!IsValidName(name, out SaveGameError? error))
            throw new SaveGameException(error.Value, DescribeNameError(error));

        name = name.Trim();
        if (List().Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new SaveGameException(SaveGameError.NameInUse, $"There is already a save called '{name}'");

        string path = Path.Combine(Directory, name + Extension);
        SaveGameInfo info = new SaveGameInfo(name, (savedAt ?? DateTime.UtcNow).ToUniversalTime(), singlePlayer, hostName, players, GameProtocol.Version, _buildFingerprint) { FilePath = path };
        FileStream file;
        try
        {
            System.IO.Directory.CreateDirectory(Directory);
            file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        }
        catch (IOException exception) when (File.Exists(path))
        {
            throw new SaveGameException(SaveGameError.NameInUse, $"There is already a save called '{name}'", exception);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new SaveGameException(SaveGameError.NotWritable, $"The game couldn't be saved: {exception.Message}", exception);
        }

        try
        {
            using GZipStream gzip = new GZipStream(file, CompressionLevel.Optimal);
            using StreamWriter text = new StreamWriter(gzip);
            using JsonTextWriter writer = new JsonTextWriter(text);
            writer.WriteStartObject();
            writer.WritePropertyName(nameof(SaveGameInfo.Name));
            writer.WriteValue(info.Name);
            writer.WritePropertyName(nameof(SaveGameInfo.SavedAt));
            writer.WriteValue(info.SavedAt.ToString("o", CultureInfo.InvariantCulture));
            writer.WritePropertyName(nameof(SaveGameInfo.SinglePlayer));
            writer.WriteValue(info.SinglePlayer);
            writer.WritePropertyName(nameof(SaveGameInfo.HostName));
            writer.WriteValue(info.HostName);
            writer.WritePropertyName(nameof(SaveGameInfo.Players));
            writer.WriteStartArray();
            info.Players.ForEach(writer.WriteValue);
            writer.WriteEndArray();
            writer.WritePropertyName(nameof(SaveGameInfo.ProtocolVersion));
            writer.WriteValue(info.ProtocolVersion);
            writer.WritePropertyName(nameof(SaveGameInfo.BuildFingerprint));
            writer.WriteValue(info.BuildFingerprint);
            writer.WritePropertyName(WorldProperty);
            writer.WriteRawValue(_states.SerializeWorld(world));
            writer.WriteEndObject();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            //A save half written is no save.
            file.Dispose();
            File.Delete(path);
            throw new SaveGameException(SaveGameError.NotWritable, $"The game couldn't be saved: {exception.Message}", exception);
        }
        finally
        {
            file.Dispose();
        }
        return info;
    }

    /// <summary>
    /// Reads a whole save, checking it was saved with this protocol version.
    /// </summary>
    /// <exception cref="SaveGameException">The file can't be read, or is from another protocol version.</exception>
    public SaveGame Load(SaveGameInfo info)
    {
        SaveGame save;
        try
        {
            save = Read(info.FilePath ?? throw new ArgumentException("The save has no file", nameof(info)), true);
        }
        catch (SaveGameException exception) when (exception.InnerException is null)
        {
            throw new SaveGameException(SaveGameError.NotReadable, $"The save couldn't be read: {exception.Message}", exception);
        }
        catch (Exception exception) when (exception is not SaveGameException)
        {
            //Besides broken files, the world of another build may name types or values this one doesn't have.
            throw new SaveGameException(SaveGameError.NotReadable, $"The save couldn't be read: {exception.Message}", exception);
        }

        if (save.Info.ProtocolVersion != GameProtocol.Version && save.Info.ProtocolVersion != 10)
            throw new SaveGameException(SaveGameError.AnotherVersion, "This save is from another version of the game");
        return save;
    }

    private SaveGame Read(string path, bool withWorld)
    {
        using FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using GZipStream gzip = new GZipStream(file, CompressionMode.Decompress);
        using StreamReader text = new StreamReader(gzip);
        using JsonTextReader reader = new JsonTextReader(text) { DateParseHandling = DateParseHandling.None };

        if (!reader.Read() || reader.TokenType != JsonToken.StartObject)
            throw new SaveGameException(SaveGameError.NotReadable, "It isn't a save");

        Dictionary<string, JToken> values = new Dictionary<string, JToken>();
        WorldState world = null;
        while (reader.Read() && reader.TokenType == JsonToken.PropertyName)
        {
            string property = (string)reader.Value;
            reader.Read();
            if (property == WorldProperty)
            {
                if (!withWorld)
                    break;
                world = _states.DeserializeWorld(JToken.ReadFrom(reader).ToString(Formatting.None));
            }
            else
            {
                values[property] = JToken.ReadFrom(reader);
            }
        }

        SaveGameInfo info = new SaveGameInfo(Required(values, nameof(SaveGameInfo.Name)).Value<string>(),
                                             DateTime.Parse(Required(values, nameof(SaveGameInfo.SavedAt)).Value<string>(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                                             Required(values, nameof(SaveGameInfo.SinglePlayer)).Value<bool>(),
                                             Required(values, nameof(SaveGameInfo.HostName)).Value<string>(),
                                             Required(values, nameof(SaveGameInfo.Players)).ToObject<List<string>>(),
                                             Required(values, nameof(SaveGameInfo.ProtocolVersion)).Value<int>(),
                                             Required(values, nameof(SaveGameInfo.BuildFingerprint)).Value<string>()) { FilePath = path };
        if (withWorld && world is null)
            throw new SaveGameException(SaveGameError.NotReadable, "The save has no world");
        return new SaveGame(info, world);
    }

    private static JToken Required(Dictionary<string, JToken> values, string property)
    {
        return values.TryGetValue(property, out JToken value) ? value : throw new SaveGameException(SaveGameError.NotReadable, $"The save has no {property}");
    }
}
