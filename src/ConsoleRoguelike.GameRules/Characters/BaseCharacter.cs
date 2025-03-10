using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Characters.Bodies;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class BaseCharacter : Character
{
    private readonly Dictionary<Skill, int> _skills;
    private readonly Dictionary<Skill, int> _skillsXp;
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public ResourceI Hp { get; private set; }
    public ResourceI Mp { get; private set; }
    public ResourceI Sp {get; private set; }
    public ResourceI Food { get; private set; }
    public TurnState TurnState { get; private set; }
    public bool BlocksVision { get; private set; }
    public bool AllowsItemBeneath { get; private set; }

    public ItemContainer Inventory { get; private set; }

    public int Strength => throw new NotImplementedException();

    public int Dexterity => throw new NotImplementedException();

    public int Agility => throw new NotImplementedException();

    public int Vitality => throw new NotImplementedException();

    public int Intelligence => throw new NotImplementedException();

    public int Dodge => throw new NotImplementedException();

    public int Detection => throw new NotImplementedException();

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

        _skills = new Dictionary<Skill, int>();
        _skillsXp = new Dictionary<Skill, int>();

        foreach (Skill skill in Enum.GetValues(typeof(Skill)))
        {
            _skills[skill] = 0;
            _skillsXp[skill] = 0;
        }

        Inventory = new ItemContainer();

    }

    public void AddItem(Item item)
    {
        Inventory.AddItem(item);
    }

    public int GetSkill(Skill skill)
    {
        return _skills[skill];
    }

    public void AlterSkill(Skill skill, int delta, EventBag eventBag)
    {
        _skills[skill] += delta;
        eventBag.AddEvent(new CharacterSkillChangedEvent(this, skill, delta));
    }

    public int GetSkillXp(Skill skill)
    {
        return _skillsXp[skill];
    }

    public void AlterSkillXp(Skill skill, int delta, EventBag eventBag)
    {
        _skillsXp[skill] += delta;
        while (_skillsXp[skill] > 100)
        {
            _skillsXp[skill] -= 100;
            AlterSkill(skill, 1, eventBag);
        }
        eventBag.AddEvent(new CharacterSkillXpChangedEvent(this, skill, delta, _skillsXp[skill]));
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
    public abstract Attack GetRangedAttack();
}