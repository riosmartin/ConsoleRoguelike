using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract partial class BaseCharacter
{
    private readonly Dictionary<CharacterResource, double> _manaProgress = new();

    public void RegenerateMana(int turns, EventBag eventBag)
    {
        RegenerateMana(CharacterResource.RedMana, CharacterStat.RedManaRegeneration, turns, eventBag);
        RegenerateMana(CharacterResource.BlueMana, CharacterStat.BlueManaRegeneration, turns, eventBag);
        RegenerateMana(CharacterResource.GreenMana, CharacterStat.GreenManaRegeneration, turns, eventBag);
        RegenerateMana(CharacterResource.BlackMana, CharacterStat.BlackManaRegeneration, turns, eventBag);
    }

    private void RegenerateMana(CharacterResource resource, CharacterStat stat, int turns, EventBag eventBag)
    {
        int missing = GetResourceMaxValue(resource) - GetResourceCurrentValue(resource);
        if (missing <= 0)
        {
            _manaProgress.Remove(resource);
            return;
        }
        double rate = GetStat(stat);
        double progress = _manaProgress.GetValueOrDefault(resource) + rate * turns / 4000d;
        int restored = (int)Math.Min(missing, Math.Floor(progress + 1e-9));
        if (restored > 0)
            AlterResourceCurrentValue(resource, restored, eventBag);
        if (restored == missing)
            _manaProgress.Remove(resource);
        else
            _manaProgress[resource] = Math.Max(0, progress - restored);
    }

    private void ApplyWeaponEffects(Attack attack, EventBag eventBag)
    {
        bool deferred = TurnState != TurnState.WaitingForTurn;
        bool Rolls(float chance, CharacterStat resistance) =>
            chance > 0 && Rng.Float(0, 100) < Math.Clamp(chance, 0, 100) * (1 - Math.Clamp(GetStat(resistance), 0, resistance == CharacterStat.BleedingResistance ? 100 : 75) / 100);

        if (Rolls(attack.Profile.Bleed, CharacterStat.BleedingResistance))
        {
            if (GetBuff<BleedingBuff>() is { } bleed)
                bleed.Refresh(attack.Attacker.Id, deferred);
            else
                AddBuff(new BleedingBuff(3, deferred, 1, attack.Attacker.Id), eventBag);
        }
        if (GetBuff<StunBuff>() == null && Rolls(attack.Profile.Stun, CharacterStat.StunResistance))
            AddBuff(new StunBuff(1, deferred), eventBag);
        if (GetBuff<StaggerBuff>() == null && Rolls(attack.Profile.Stagger, CharacterStat.StaggerResistance))
            AddBuff(new StaggerBuff(1, deferred), eventBag);
        if (GetBuff<HamstringBuff>() == null && Rolls(attack.Profile.Hamstring, CharacterStat.HamstringResistance))
            AddBuff(new HamstringBuff(1, deferred), eventBag);
    }

    private void EndCombatEffects(World world, EventBag eventBag)
    {
        if (!CanBeAttacked())
            return;
        RegenerateMana(1, eventBag);
        if (GetBuff<BleedingBuff>() is { Deferred: false } bleed)
        {
            int damage = Math.Min(GetResourceCurrentValue(CharacterResource.Hp), 4 * bleed.Stacks);
            AlterResourceCurrentValue(CharacterResource.Hp, -damage, eventBag);
            eventBag.AddEvent(new BleedingDamageEvent(this, bleed.SourceId, damage, bleed.Stacks));
            if (!CanBeAttacked())
            {
                Die(world, eventBag);
                return;
            }
        }
        foreach (TurnBuff buff in Buffs.OfType<TurnBuff>().ToList())
            if (buff.Advance())
                RemoveBuff(buff, eventBag);
    }
}
