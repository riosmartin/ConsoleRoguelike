using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract partial class BaseCharacter
{
    private CharacterAbilities _characterAbilities;
    private readonly HashSet<string> _activePassives = new();
    private readonly Dictionary<string, int> _abilityReadyRounds = new();
    private readonly Dictionary<CharacterResource, int> _pendingResourceMaxChanges = new();
    private int _skillChangeDepth;

    //Captured dictionary paths reserve dots as separators.
    private static string AbilityKey(CharacterAbility ability) => ability.GetType().FullName.Replace('.', '/');

    public void BindAbilities(CharacterAbilities abilities, EventBag events)
    {
        _characterAbilities = abilities;
        using var change = BeginSkillChange(events);
    }

    public bool IsPassiveActive(PassiveAbility ability) => _activePassives.Contains(AbilityKey(ability));

    public int GetAbilityCooldown(CharacterAbility ability, int currentRound)
        => Math.Max(0, _abilityReadyRounds.GetValueOrDefault(AbilityKey(ability)) - currentRound);

    public void StartAbilityCooldown(CharacterAbility ability, int currentRound)
    {
        if (ability is ActiveAbility { Cooldown: > 0 } active)
            _abilityReadyRounds[AbilityKey(ability)] = checked(currentRound + active.Cooldown);
    }

    protected IDisposable BeginSkillChange(EventBag events)
    {
        _skillChangeDepth++;
        return new SkillChange(this, events);
    }

    private void EndSkillChange(EventBag events)
    {
        if (--_skillChangeDepth != 0)
            return;

        //Keep resource maximums batched through the passive changes and their leveling handlers.
        _skillChangeDepth++;
        try
        {
            ReconcilePassives(events);
        }
        finally
        {
            _skillChangeDepth--;
        }
        foreach (var change in _pendingResourceMaxChanges)
            if (change.Value != 0)
                ApplyResourceMaxValue(change.Key, change.Value, events);
        _pendingResourceMaxChanges.Clear();
    }

    private void ReconcilePassives(EventBag events)
    {
        if (_characterAbilities is null)
            return;

        var passives = _characterAbilities.GetPassives().ToList();
        if (passives.Count == 0)
            return;
        var applied = passives.Where(IsPassiveActive).ToList();
        var projected = Enum.GetValues<CharacterSkill>().ToDictionary(x => x, GetBonusSkill);
        foreach (var grant in applied.SelectMany(x => x.Mutations).OfType<BonusSkillMutator>())
            projected[grant.Skill] -= grant.Value;

        //Grow from external bonuses, so even a cycle needs external support.
        HashSet<PassiveAbility> desired = new();
        bool changed;
        do
        {
            changed = false;
            foreach (PassiveAbility passive in passives)
            {
                int level = (int)Math.Round(GetBaseSkill(passive.ParentSkill) + projected[passive.ParentSkill], MidpointRounding.ToZero);
                if (level < passive.MinimumSkillRequired || !desired.Add(passive))
                    continue;

                changed = true;
                foreach (var grant in passive.Mutations.OfType<BonusSkillMutator>())
                    projected[grant.Skill] += grant.Value;
            }
        } while (changed);

        foreach (PassiveAbility passive in applied.Where(x => !desired.Contains(x)))
        {
            foreach (CharacterMutator mutation in passive.Mutations.Where(x => x is not BonusSkillMutator).Reverse())
                mutation.Unmutate(this, events);
            _activePassives.Remove(AbilityKey(passive));
            events.AddEvent(new PassiveAbilityChangedEvent(this, passive, false));
        }

        foreach (PassiveAbility passive in passives.Where(x => desired.Contains(x) && !IsPassiveActive(x)))
        {
            foreach (CharacterMutator mutation in passive.Mutations.Where(x => x is not BonusSkillMutator))
                mutation.Mutate(this, events);
            _activePassives.Add(AbilityKey(passive));
            events.AddEvent(new PassiveAbilityChangedEvent(this, passive, true));
        }

        foreach (var skill in projected)
        {
            int delta = skill.Value - GetBonusSkill(skill.Key);
            if (delta != 0)
                AlterBonusSkill(skill.Key, delta, events);
        }
    }

    private sealed class SkillChange : IDisposable
    {
        private readonly BaseCharacter _character;
        private readonly EventBag _events;

        public SkillChange(BaseCharacter character, EventBag events)
        {
            _character = character;
            _events = events;
        }

        public void Dispose() => _character.EndSkillChange(_events);
    }
}