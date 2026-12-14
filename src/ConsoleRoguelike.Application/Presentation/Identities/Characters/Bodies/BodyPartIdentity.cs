namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Bodies;

public class BodyPartIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);

    public BodyPartIdentity(string nameKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
    }

    /// <summary>
    /// The name, to be used in a sentence.
    /// </summary>
    public LocalizedName GetLocalizedName()
    {
        return new LocalizedName(Name, GameTexts.Instance.GetGender(_nameKey), Name[0]);
    }
}
