using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class PlayerCharacter : BaseHumanoid, Humanoid
{
    private const int FoodConsumptionRounds = 10;
    private const int StarvingDamage = 1;
    private const int ResurrectionHp = 1;
    private CharacterAction _nextAction;

    /// <summary>
    /// A dead player has no turns and isn't on any map: its <see cref="Headstone"/> is, until another player resurrects it.
    /// </summary>
    public bool IsDead { get; private set; }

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

    //The queued action belongs to the turn being played, so it isn't captured.
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("isDead", IsDead);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        IsDead = reader.Read<bool>("isDead");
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
        Point position = world.CurrentMap.GetInhabitantPosition(this);
        base.Die(world, eventBag);
        IsDead = true;
        eventBag.AddEvent(new PlayerCharacterDiedEvent(this));

        Headstone headstone = new Headstone(Guid.NewGuid(), this);
        world.CurrentMap.AddInhabitant(headstone, position);
        eventBag.AddEvent(new HeadstoneRaisedEvent(headstone, position));

        if (world.AllPlayersDead)
            eventBag.AddEvent(new AllPlayersDiedEvent());
    }

    //A dead player keeps its items, so it has them when it is resurrected.
    protected override void OnBeforeDying(World world, EventBag eventBag)
    {

    }

    /// <summary>
    /// Brings the player back to life with 1 HP and everything else as it was when it died. Placing it on the map and in the
    /// turn queue is up to the caller (<see cref="Actions.ResurrectAction"/>).
    /// </summary>
    public void Resurrect(EventBag eventBag)
    {
        IsDead = false;
        TurnState = TurnState.WaitingForTurn;
        AlterResourceCurrentValue(CharacterResource.Hp, ResurrectionHp - GetResourceCurrentValue(CharacterResource.Hp), eventBag);
    }
}