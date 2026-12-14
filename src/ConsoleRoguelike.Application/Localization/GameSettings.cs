using ConsoleRoguelike.Shared.Logging;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Localization;

/// <summary>
/// What the player chose for every game, kept in a JSON file (without a file, only in memory). For now, only the language.
/// A file that can't be read or written never stops the game: the default settings are used, or the choice lasts until the game closes.
/// </summary>
public class GameSettings
{
    public const string DefaultLanguage = "es";

    private readonly string _path;
    private readonly Logger _logger;

    public string Language { get; private set; } = DefaultLanguage;

    public GameSettings(string path = null, Logger logger = null)
    {
        _path = path;
        _logger = logger ?? new NullLogger();
        if (_path is not null && File.Exists(_path))
            Load();
    }

    private void Load()
    {
        try
        {
            string language = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(_path))?.GetValueOrDefault(nameof(Language));
            if (GameTexts.Instance.Languages.Contains(language))
                Language = language;
            else
                _logger.Warning($"The settings at {_path} have an unknown language ({language}), so the default one is used");
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            _logger.Warning($"The settings at {_path} couldn't be read, so the default ones are used: {exception.Message}");
        }
    }

    public void SetLanguage(string language)
    {
        Language = language ?? throw new ArgumentNullException(nameof(language));
        Save();
    }

    private void Save()
    {
        if (_path is null)
            return;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path)));
            File.WriteAllText(_path, JsonConvert.SerializeObject(new Dictionary<string, string> { { nameof(Language), Language } }, Formatting.Indented));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.Warning($"The settings couldn't be saved at {_path}, so they last until the game closes: {exception.Message}");
        }
    }
}
