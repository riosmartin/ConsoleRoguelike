namespace ConsoleRoguelike.Application.Presentation.Identities;

public class GameIdentities
{
    public static readonly GameIdentities Instance = new GameIdentities();
    public SkillIdentityProvider SkillIdentityProvider { get; private set; }
    public AbilityIdentityProvider AbilityIdentityProvider { get; private set; }
    public CharacterResourceIdentityProvider CharacterResourceIdentityProvider { get; private set; }
    private GameIdentities()
    {
        
    }

    public void Initialize(SkillIdentityProvider skillIdentityProvider,
                           AbilityIdentityProvider abilityIdentityProvider,
                           CharacterResourceIdentityProvider characterResourceIdentityProvider)
    {
        SkillIdentityProvider = skillIdentityProvider;
        AbilityIdentityProvider = abilityIdentityProvider;
        CharacterResourceIdentityProvider = characterResourceIdentityProvider;
    }
}