using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.GameRules.Characters.Skills;

public class CharacterAbilities
{
    private readonly Dictionary<Type, CharacterAbility> _abilities;

    public CharacterAbilities(Dictionary<Type, CharacterAbility> abilities)
    {
        ArgumentNullException.ThrowIfNull(abilities);
        _abilities = new Dictionary<Type, CharacterAbility>();
        foreach (CharacterAbility ability in abilities.Values)
            AddAbility(ability);
    }

    public void AddAbility(CharacterAbility ability)
    {
        ArgumentNullException.ThrowIfNull(ability);
        if (!Enum.IsDefined(ability.ParentSkill) || ability.MinimumSkillRequired < 0)
            throw new ArgumentException("Invalid ability requirement");
        if (ability is ActiveAbility { Cooldown: < 0 })
            throw new ArgumentException("Invalid ability cooldown");
        if (ability is PassiveAbility passive && passive.Mutations.Any(x =>
            x is not (Mutators.AttributeMutator or Mutators.StatMutator or Mutators.MaxResourceValueMutator or Mutators.BonusSkillMutator { Value: > 0 })))
            throw new ArgumentException("Invalid passive mutation");

        _abilities.Add(ability.GetType(), ability);
    }

    public CharacterAbility GetAbility(Type abilityType)
    {
        if (!typeof(CharacterAbility).IsAssignableFrom(abilityType))
            throw new ArgumentException("Ability type must implement CharacterAbility");

        return _abilities[abilityType];
    }

    public IEnumerable<CharacterAbility> GetAbilitiesForSkill(CharacterSkill skill)
    {
        return _abilities.Values.Where(x => x.ParentSkill == skill);
    }

    public IEnumerable<PassiveAbility> GetPassives()
    {
        return _abilities.Values.OfType<PassiveAbility>().OrderBy(x => x.GetType().FullName, StringComparer.Ordinal);
    }

    public IEnumerable<CharacterAbility> GetAllAbilities()
    {
        return new List<CharacterAbility>(_abilities.Values);
    }
}