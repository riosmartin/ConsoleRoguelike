using ConsoleRoguelike.Application.Presentation.Identities;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class SkillIdentity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public List<string> LevelingBenefits { get; private set; }
    public List<string> TrainedBy { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color BrightColor { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color DarkColor { get; private set; }

    public SkillIdentity(string name, string description, Color brightColor, Color darkColor)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        BrightColor = brightColor;
        DarkColor = darkColor;
    }
}