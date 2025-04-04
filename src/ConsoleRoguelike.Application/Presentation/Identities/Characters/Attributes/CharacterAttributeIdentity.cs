namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;

public class CharacterAttributeIdentity
{
    public string Name { get; private set; }

    public CharacterAttributeIdentity(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}