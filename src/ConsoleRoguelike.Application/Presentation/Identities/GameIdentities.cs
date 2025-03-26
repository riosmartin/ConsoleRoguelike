using ConsoleRoguelike.Application.Presentation.Identities;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class GameIdentities
{
    public static readonly GameIdentities Instance = new GameIdentities();
    public SkillIdentityProvider SkillIdentityProvider { get; private set; }
    private GameIdentities()
    {
        
    }

    public void Initialize(SkillIdentityProvider skillIdentityProvider)
    {
        SkillIdentityProvider = skillIdentityProvider;
    }
}