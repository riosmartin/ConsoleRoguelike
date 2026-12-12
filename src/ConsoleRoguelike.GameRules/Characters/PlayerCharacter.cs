using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class PlayerCharacter : BaseHumanoid, Humanoid
{
    private const int FoodConsumptionRounds = 10;
    private const int StarvingDamage = 1;
    private CharacterAction _nextAction;

    protected PlayerCharacter(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp, null)
    {
        _nextAction = null;
    }

    public override CharacterAction GetAction(World world)
    {
        CharacterAction action = _nextAction;
        _nextAction = null;
        return action;
    }

    public void SetNextAction(CharacterAction action)
    {
        _nextAction = action;
    }

    public override void EndTurn(World world, EventBag eventBag)
    {
        ProcessFoodConsumption(world, eventBag);
        base.EndTurn(world, eventBag);
    }

    //Only the player needs to eat. Starving isn't an attack, it just takes HP.
    private void ProcessFoodConsumption(World world, EventBag eventBag)
    {
        if (GetResourceCurrentValue(CharacterResource.Food) == 0)
        {
            //Create a "Starve" action or something like that to encapsulate
            //the behaviour and create its own CharacterStarvedEvent.
            AlterResourceCurrentValue(CharacterResource.Hp, -StarvingDamage, eventBag);

            if (GetResourceCurrentValue(CharacterResource.Hp) == 0)
                Die(world, eventBag);
        }
        else if (world.CurrentRound % FoodConsumptionRounds == 0)
        {
            AlterResourceCurrentValue(CharacterResource.Food, -1, eventBag);
        }
    }

    public override void Die(World world, EventBag eventBag)
    {
        base.Die(world, eventBag);
        eventBag.AddEvent(new PlayerCharacterDiedEvent(this));
    }
}