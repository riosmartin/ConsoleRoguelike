namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Combat;

public class DamageTypeIdentity
{
    public string Name { get; private set; }

    public DamageTypeIdentity(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}