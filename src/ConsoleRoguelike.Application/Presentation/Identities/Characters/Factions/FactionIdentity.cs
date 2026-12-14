using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;

public class FactionIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public FactionIdentity(string nameKey, Color color)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Color = color;
    }
}
