using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;

public class StatIdentity
{
    public string Name { get; private set; }
    public string Description { get; private set; }

    public StatIdentity(string name, string description)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }
}