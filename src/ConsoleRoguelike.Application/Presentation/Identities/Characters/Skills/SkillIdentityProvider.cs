using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;

public class SkillIdentityProvider
{
    private readonly Dictionary<CharacterSkill, SkillIdentity> _identities;

    public SkillIdentityProvider(Dictionary<CharacterSkill, SkillIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(CharacterSkill)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} Skill identities when there should be {Enum.GetValues(typeof(CharacterSkill)).Length}");
    }

    public SkillIdentity Get(CharacterSkill skill)
    {
        return _identities[skill];
    }
}