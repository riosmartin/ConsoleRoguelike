using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.TimeModes;

public class TimeModeIdentity
{
    private readonly string _nameKey;
    private readonly string _switchedByHeroKey;
    private readonly string _switchedByPlayerKey;
    private readonly string _changedKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public TimeModeIdentity(string nameKey, string switchedByHeroKey, string switchedByPlayerKey, string changedKey, Color color)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _switchedByHeroKey = switchedByHeroKey ?? throw new ArgumentNullException(nameof(switchedByHeroKey));
        _switchedByPlayerKey = switchedByPlayerKey ?? throw new ArgumentNullException(nameof(switchedByPlayerKey));
        _changedKey = changedKey ?? throw new ArgumentNullException(nameof(changedKey));
        Color = color;
    }

    public string GetSwitchedByHeroText()
    {
        return GameTexts.Instance.Get(_switchedByHeroKey);
    }

    public string GetSwitchedByPlayerText(string playerName)
    {
        return GameTexts.Instance.Get(_switchedByPlayerKey, ("player", playerName));
    }

    /// <summary>
    /// For when nobody chose it, as after a tick failed.
    /// </summary>
    public string GetChangedText()
    {
        return GameTexts.Instance.Get(_changedKey);
    }
}
