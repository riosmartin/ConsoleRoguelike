using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class MeleeAttackAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; private set; }
    private readonly Point _target;

    public MeleeAttackAction(Point target)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 2 } };
        _target = target;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {   
        TileInhabitant inhabitant = gameState.CurrentMap.GetInhabitantAt(_target);
        Attack attack = performer.GetMeleeAttack();
        int eventIndex = eventBag.Events.Count;
        AttackResult attackResult = inhabitant.ReceiveAttack(attack, gameState, eventBag);
        eventBag.InsertEvent(new MeleeAttackEvent(performer, inhabitant, attackResult), eventIndex);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        Point performerPosition = gameState.CurrentMap.GetInhabitantPosition(performer);

        if (!_target.IsAdjacent(performerPosition))
            return new OutOfRangeResult();

        TileInhabitant inhabitant = gameState.CurrentMap.GetInhabitantAt(_target);

        if (inhabitant is null || inhabitant is not Attackable)
        {
            return new InvalidTargetResult();
        }

        return new SuccessfulActionResult();
    }
}