using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class MeleeAttackAction : CharacterAction
{
    public Point Target { get; }

    /// <summary>
    /// Who the performer aimed at, null for nobody. The action is invalid if a player's target isn't there any more (<see cref="World.IsIntendedTarget"/>).
    /// </summary>
    public TileInhabitant IntendedTarget { get; }

    public MeleeAttackAction(Point target, TileInhabitant intendedTarget = null)
    {
        Target = target;
        IntendedTarget = intendedTarget;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Perform(performer, world, eventBag, null, 0);
    }

    public void Perform(Character performer, World world, EventBag eventBag, CharacterSkill? weaponSkill, int hitBonus, int critBonus = 0, bool singleStrike = false)
    {
        TileInhabitant inhabitant = world.CurrentMap.GetInhabitantAt(Target);
        List<Attack> attacks = performer.GetMeleeAttacks(inhabitant);
        IEnumerable<Attack> selected = attacks.Where(x => weaponSkill is null || x.TrainingSkill == weaponSkill);
        if (singleStrike) selected = selected.Take(1);
        foreach (Attack attack in selected)
        {
            attack.HitChance += hitBonus;
            attack.CritChance += critBonus;
            StealthCombat.PrepareAttack(attack, inhabitant, world, eventBag);
            int eventIndex = eventBag.Events.Count;
            AttackResult attackResult = inhabitant.ReceiveAttack(attack, world, eventBag);
            eventBag.InsertEvent(new MeleeAttackEvent(performer, inhabitant, attackResult), eventIndex);
            
            if (attackResult.Type == AttackResultType.Hit)
            {
                foreach (OnHitEffect onHitEffect in attack.OnHitEffects)
                {
                    onHitEffect.Apply(attack.Attacker, inhabitant, world, eventBag);
                }
            }
            SkillExperience.AwardAttack(attack, inhabitant, attackResult, eventBag);
        }
    }

    public ActionResult Validate(Character performer, World world)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);

        if (!Target.IsAdjacent(performerPosition))
            return new OutOfRangeResult();

        TileInhabitant inhabitant = world.CurrentMap.GetInhabitantAt(Target);

        if (inhabitant is null || !inhabitant.CanBeAttacked())
        {
            return new InvalidTargetResult();
        }

        if (!world.IsIntendedTarget(performer, Target, IntendedTarget))
            return new InvalidTargetResult();

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
        
    }
}
