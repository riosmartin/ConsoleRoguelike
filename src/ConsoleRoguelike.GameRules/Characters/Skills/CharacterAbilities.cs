using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.GameRules.Characters.Skills;

public class CharacterAbilities
{
    private readonly Dictionary<Type, CharacterAbility> _abilities;

    public CharacterAbilities(Dictionary<Type, CharacterAbility> abilities)
    {
        _abilities = abilities;
    }

    public void AddAbility(CharacterAbility ability)
    {
        _abilities.Add(ability.GetType(), ability);
    }

    public CharacterAbility GetAbility(Type abilityType)
    {
        if (!abilityType.IsAssignableFrom(typeof(CharacterAbility)))
            throw new ArgumentException("Ability type must implement CharacterAbility");

        return _abilities[abilityType];
    }

    public IEnumerable<CharacterAbility> GetAbilitiesForSkill(CharacterSkill skill)
    {
        return _abilities.Values.Where(x => x.ParentSkill == skill);
    }

    public IEnumerable<CharacterAbility> GetAllAbilities()
    {
        return new List<CharacterAbility>(_abilities.Values);
    }
}