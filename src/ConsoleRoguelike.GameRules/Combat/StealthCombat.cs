using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Combat;

public static class StealthCombat
{
    public static void PrepareAttack(Attack attack, Attackable target, World world, EventBag events)
    {
        if (attack.Attacker.GetBuff<StealthBuff>() is not { } stealth)
            return;
        if (target is Character defender && !world.IsAwareOf(defender, attack.Attacker))
            attack.BackstabMultiplier = 1 + attack.Attacker.GetStat(CharacterStat.BackstabPower) /
                (attack.AttackType == AttackType.Ranged ? 200 : 100);
        BreakStealth(attack.Attacker, world, events);
    }

    public static void BreakStealth(Character character, World world, EventBag events)
    {
        if (character.GetBuff<StealthBuff>() is not { } stealth)
            return;
        character.RemoveBuff(stealth, events);
        var ability = world.Properties?.CharacterAbilities.GetAllAbilities().OfType<Characters.Abilities.StealthToggleAbility>().FirstOrDefault();
        if (ability != null)
            character.StartAbilityCooldown(ability, world.CurrentRound);
    }
}