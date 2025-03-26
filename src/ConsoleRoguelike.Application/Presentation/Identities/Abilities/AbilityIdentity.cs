namespace ConsoleRoguelike.Application.Presentation.Identities.Abilities;

public class AbilityIdentity
{
    public string Name { get; private set; }
    public string Description { get; private set; }

    public AbilityIdentity(string name, string description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }
}