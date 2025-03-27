using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public class DealDamageTargetAbility : TileTargetAbility, CharacterAbility
{
    public int Range => 10;
    public int Cooldown => 3;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public Dictionary<CharacterSkill, int> RequiredSkills { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public DealDamageTargetAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 2 } , { CharacterResource.RedMana, 4 } };
        ParentSkill = CharacterSkill.RedMagic;
        MinimumSkillRequired = 15;
    }

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        TileInhabitant target = world.CurrentMap.GetInhabitantAt(tilePosition);
        AttackResult attackResult = target.ReceiveAttack(new Attack(5), world, eventBag);
        eventBag.AddEvent(new DealDamageAbilityEvent(caster, target, attackResult));
    }

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        Point casterPosition = world.CurrentMap.GetInhabitantPosition(caster);
        if (casterPosition.Distance(tilePosition) > Range)
            return new OutOfRangeResult();

        TileInhabitant target = world.CurrentMap.GetInhabitantAt(tilePosition);

        if (target is null || target is not Character)
            return new InvalidTargetResult();

        return new SuccessfulActionResult();
    }
}