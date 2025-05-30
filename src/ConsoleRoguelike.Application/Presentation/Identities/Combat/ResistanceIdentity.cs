
namespace ConsoleRoguelike.Application.Presentation.Identities.Combat;

public class ResistanceIdentity
{
    public string Name { get; private set; }
    public string FullName { get; private set; }

    public ResistanceIdentity(string name, string fullName)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
    }
}