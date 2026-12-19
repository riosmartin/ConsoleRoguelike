using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class AdrenalineRushAbility : SelfTargetAbility, CharacterAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Athletics;
    public int MinimumSkillRequired => 35;
    public int Cooldown => 20;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new();
    public ActionResult ValidateCasting(Character caster, World world) => new SuccessfulActionResult();
    public void Cast(Character caster, World world, EventBag eventBag)
        => caster.ReplaceBuff(new AdrenalineRushBuff(world.CurrentRound + 4), eventBag);
}