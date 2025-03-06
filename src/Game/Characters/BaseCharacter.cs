using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.Shared;
using GameRules.Combat;
using GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseCharacter : Character
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ResourceI Hp { get; private set; }
    public ResourceI Mp { get; private set; }
    public ResourceI Sp {get; private set; }
    public ResourceI Food { get; private set; }
    public TurnState TurnState { get; private set; }
    public bool BlocksVision { get; private set; }
    public bool AllowsItemBeneath { get; private set; }

    public BaseCharacter(string name, ResourceI hp, ResourceI mp, ResourceI sp, ResourceI food)
    {
        Id = Guid.NewGuid();
        Name = name;
        Hp = hp;
        Mp = mp;
        Food = food;
        Sp = sp;

        BlocksVision = false;
        AllowsItemBeneath = true;
    }

    public AttackResult ReceiveAttack(Attack attack, GameState gameState, EventBag eventBag)
    {
        Hp.AlterCurrentValue(-attack.Damage);
        if (Hp.CurrentValue == 0)
            OnDied(gameState, eventBag);
        
        return new AttackResult(attack.Damage);
    }

    private void OnDied(GameState gameState, EventBag eventBag)
    {
        gameState.RemoveCharacter(this);
        eventBag.AddEvent(new CharacterDiedEvent(this));
    }

    public void PerformAction(CharacterAction action, GameState gameState, EventBag eventBag)
    {
        if (Sp.CurrentValue <= 0)
            throw new Exception("Tried to execute an action without any available SP");

        action.Perform(this, gameState, eventBag);
        Sp.AlterCurrentValue(-action.SpCost);
    }

    public void StartTurn(GameState gameState, EventBag eventBag)
    {
        //Trigger start of turn buffs & effects
        Sp.AlterCurrentValue(Sp.MaxValue);
        eventBag.AddEvent(new CharacterSpChangedEvent(this, Sp.MaxValue, Sp.CurrentValue));
        TurnState = TurnState.PlayingTurn;
    }

    public void Pass(GameState gameState, EventBag eventBag)
    {
        TurnState = TurnState.EndingTurn;
    }

    public void EndTurn(GameState gameState, EventBag eventBag)
    {
        //Trigger end of turn buffs & effects
        Food.AlterCurrentValue(-1);
        TurnState = TurnState.WaitingForTurn;
    }

    public abstract CharacterAction GetAction(GameState gameState);
    public abstract Attack GetMeleeAttack();
}