using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Abilities;

public abstract class StealthToggleAbility : SelfTargetAbility, CharacterAbility
{
    public int Cooldown => 5;
    public bool ConsumesTurn => true;
    public CharacterSkill ParentSkill => CharacterSkill.Sneaking;
    public int MinimumSkillRequired => 1;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new();

    public ActionResult ValidateCasting(Character caster, World world) => new SuccessfulActionResult();

    public void Cast(Character caster, World world, EventBag events)
    {
        if (caster.HasBuff(typeof(StealthBuff)))
            StealthCombat.BreakStealth(caster, world, events);
        else
        {
            caster.AddBuff(new StealthBuff(), events);
            world.RefreshStealth();
        }
    }
}