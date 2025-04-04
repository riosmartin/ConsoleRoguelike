using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;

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
    public char Symbol { get; private set; }
    public SkillIdentity(string name, string description, List<string> levelingBenefits, List<string> trainedBy, Color brightColor, Color darkColor, char symbol)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        LevelingBenefits = levelingBenefits ?? throw new ArgumentNullException(nameof(levelingBenefits));
        TrainedBy = trainedBy ?? throw new ArgumentNullException(nameof(trainedBy));
        BrightColor = brightColor;
        DarkColor = darkColor;
        Symbol = symbol;
    }

    public string GetSymbolString()
    {
        return $"[c:r f:{BrightColor.GetColorString()}]{Symbol}[c:u]";
    }
}