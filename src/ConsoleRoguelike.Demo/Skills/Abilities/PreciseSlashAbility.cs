using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class PreciseSlashAbility : CharacterAbility, TileTargetAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Swords;
    public int MinimumSkillRequired => 12;
    public int Range => 1;
    public int Cooldown => 5;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new();

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        if (caster is not Humanoid humanoid ||
            !new[] { BodyPart.MainHand, BodyPart.OffHand }.Any(x =>
                humanoid.GetEquipment(x) is MeleeWeapon { CombatSkill: CharacterSkill.Swords }))
            return new SwordRequiredResult();

        return new MeleeAttackAction(tilePosition, world.CurrentMap.GetInhabitantAt(tilePosition)).Validate(caster, world);
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        new MeleeAttackAction(tilePosition).Perform(caster, world, eventBag, CharacterSkill.Swords, 10);
    }
}