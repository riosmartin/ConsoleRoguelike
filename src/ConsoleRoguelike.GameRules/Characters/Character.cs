using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Character : Entity, TileInhabitant
{
    public string Name { get; }
    public ResourceI Hp { get; }
    public ResourceI Mp { get; }
    public ResourceI Sp { get; }
    public ResourceI Food { get; }
    public ItemContainer Inventory { get; }
    
    //Attributs
    public int Strength { get; }
    public int Dexterity { get; }
    public int Agility { get; }
    public int Vitality { get; }
    public int Intelligence { get; }
    //Derived Stats
    public int Dodge { get; }
    public int Detection { get; }
    public TurnState TurnState { get; }

    public void AddItem(Item item);
    public int GetSkill(Skill skill);
    public int GetSkillXp(Skill skill);
    public void AlterSkill(Skill skill, int delta, EventBag eventBag);
    public void AlterSkillXp(Skill skill, int delta, EventBag eventBag);
    public Attack GetMeleeAttack();
    public Attack GetRangedAttack();
    public void PerformAction(CharacterAction action, GameState gamestate, EventBag eventBag);
    public void EndTurn(GameState gameState, EventBag eventBag);
    public void StartTurn(GameState gameState, EventBag eventBag);
    public void Pass(GameState gameState, EventBag eventBag);
    public CharacterAction GetAction(GameState gameState);
}