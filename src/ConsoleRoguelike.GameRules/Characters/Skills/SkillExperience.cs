using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters.Skills;

public static class SkillExperience
{
    public const int MaxLevel = 100;
    public const int DirectXp = 16;
    public const int IndirectXp = 8;
    public const int ArmorPieceXp = 8;
    private const int FailureDivisor = 4;
    private const int ValuePerUnit = 50;
    private const int XpPerValueUnit = 8;

    public static int RequiredXp(int baseLevel) => baseLevel >= MaxLevel ? 0 : 80 + 4 * baseLevel + baseLevel * baseLevel / 20;

    public static int CurrentXp(float baseSkill)
    {
        int level = (int)baseSkill;
        int required = RequiredXp(level);
        return required == 0 ? 0 : Math.Clamp((int)Math.Round((baseSkill - level) * required), 0, required - 1);
    }

    public static int FailedXp(int xp) => xp / FailureDivisor;

    public static int ValueXp(IReadOnlyCollection<Item> items)
    {
        if (items.Count == 0)
            return 0;

        long value = items.Sum(x => (long)x.Value);
        long units = Math.Clamp((value + ValuePerUnit - 1) / ValuePerUnit, 1, int.MaxValue / XpPerValueUnit);
        return (int)units * XpPerValueUnit;
    }

    //Gameplay rewards are for players. The character's XP API also works for other characters.
    public static void Award(Character character, CharacterSkill skill, int xp, EventBag eventBag)
    {
        if (character is PlayerCharacter)
            character.AddSkillXp(skill, xp, eventBag);
    }

    public static void AwardAttack(Attack attack, Attackable target, AttackResult result, EventBag eventBag)
    {
        if (target is not Character defender || defender.Id == attack.Attacker.Id || result.Type == AttackResultType.Ignored)
            return;

        int xp = result.Type == AttackResultType.Hit ? DirectXp : FailedXp(DirectXp);
        if (attack.TrainingSkill is { } skill)
            Award(attack.Attacker, skill, xp, eventBag);
        if (attack.IsDualWielded)
            Award(attack.Attacker, CharacterSkill.DualWeapons, xp, eventBag);
    }

    public static void AwardDefense(Character defender, Attack attack, AttackResult result, EventBag eventBag)
    {
        if (defender is not PlayerCharacter player || defender.Id == attack.Attacker.Id || result.Type == AttackResultType.Ignored)
            return;

        if (attack.AttackType is AttackType.Melee or AttackType.Ranged)
        {
            if (result.Type == AttackResultType.Dodged)
                Award(player, CharacterSkill.Evasion, DirectXp, eventBag);
            else if (result.Type == AttackResultType.Hit)
                Award(player, CharacterSkill.Evasion, FailedXp(DirectXp), eventBag);
        }

        if (attack.DamageType != DamageType.Physical)
            return;

        int xp = result.Type == AttackResultType.Hit ? ArmorPieceXp : FailedXp(ArmorPieceXp);
        List<Item> armor = Enum.GetValues<BodyPart>().Select(player.GetEquipment).Where(x => x is not null).ToList();
        Award(player, CharacterSkill.LightArmor, xp * armor.Count(x => x.Category == ItemCategory.ArmorLight), eventBag);
        Award(player, CharacterSkill.HeavyArmor, xp * armor.Count(x => x.Category == ItemCategory.ArmorHeavy), eventBag);
    }
}
