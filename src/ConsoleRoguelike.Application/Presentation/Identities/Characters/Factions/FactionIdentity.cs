using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;

public class FactionIdentity
{
    public string Name { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public FactionIdentity(string name, Color color)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Color = color;
    }
}
