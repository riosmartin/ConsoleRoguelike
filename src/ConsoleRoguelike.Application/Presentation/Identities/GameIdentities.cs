using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class GameIdentities
{
    public static readonly GameIdentities Instance = new GameIdentities();
    public SkillIdentityProvider SkillIdentityProvider { get; private set; }
    public AbilityIdentityProvider AbilityIdentityProvider { get; private set; }
    public CharacterResourceIdentityProvider CharacterResourceIdentityProvider { get; private set; }
    public CharacterAttributeIdentityProvider CharacterAttributeIdentityProvider { get; private set; }
    private GameIdentities()
    {
        
    }

    public void Initialize(SkillIdentityProvider skillIdentityProvider,
                           AbilityIdentityProvider abilityIdentityProvider,
                           CharacterResourceIdentityProvider characterResourceIdentityProvider,
                           CharacterAttributeIdentityProvider characterAttributeIdentityProvider)
    {
        SkillIdentityProvider = skillIdentityProvider;
        AbilityIdentityProvider = abilityIdentityProvider;
        CharacterResourceIdentityProvider = characterResourceIdentityProvider;
        CharacterAttributeIdentityProvider = characterAttributeIdentityProvider;
    }
}