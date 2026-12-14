using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;

public class SkillIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;
    private readonly string _levelingBenefitsKey;
    private readonly string _trainedByKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string Description => GameTexts.Instance.Get(_descriptionKey);
    public List<string> LevelingBenefits => GetLines(_levelingBenefitsKey);
    public List<string> TrainedBy => GetLines(_trainedByKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color BrightColor { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color DarkColor { get; private set; }
    public char Symbol { get; private set; }
    public SkillIdentity(string nameKey, string descriptionKey, string levelingBenefitsKey, string trainedByKey, Color brightColor, Color darkColor, char symbol)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey ?? throw new ArgumentNullException(nameof(descriptionKey));
        _levelingBenefitsKey = levelingBenefitsKey ?? throw new ArgumentNullException(nameof(levelingBenefitsKey));
        _trainedByKey = trainedByKey ?? throw new ArgumentNullException(nameof(trainedByKey));
        BrightColor = brightColor;
        DarkColor = darkColor;
        Symbol = symbol;
    }

    private static List<string> GetLines(string key)
    {
        return GameTexts.Instance.Get(key).Split('\n').ToList();
    }

    public string GetSymbolString()
    {
        return $"[c:r f:{BrightColor.GetColorString()}]{Symbol}[c:u]";
    }
}