using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Character : Entity, TileInhabitant
{
    public string Name { get; }
    public ItemContainer Inventory { get; }
    public int Gold { get; }
    public TurnState TurnState { get; }
    //Derived Stats
    //Create derived stats enum

    public void AlterGold(int delta, EventBag eventBag);
    public bool HasItem(Item item);
    public void AddItem(Item item);
    public void RemoveItem(Item item);
    public int GetResourceCurrentValue(CharacterResource resource);
    public int GetResourceMaxValue(CharacterResource resource);
    public void AlterResourceCurrentValue(CharacterResource resource, int delta, EventBag eventBag);
    public void AlterResourceMaxValue(CharacterResource resource, int delta, EventBag eventBag);
    public int GetAttribute(CharacterAttribute attribute);
    public void AlterAttribute(CharacterAttribute attribute, int delta, EventBag eventBag);
    public int GetSkill(CharacterSkill skill);
    public void AlterSkill(CharacterSkill skill, int delta, EventBag eventBag);
    public int GetSkillXp(CharacterSkill skill);
    public void AlterSkillXp(CharacterSkill skill, int delta, EventBag eventBag);
    public Attack GetMeleeAttack();
    public Attack GetRangedAttack();
    public void PerformAction(CharacterAction action, GameState gamestate, EventBag eventBag);
    public void EndTurn(GameState gameState, EventBag eventBag);
    public void StartTurn(GameState gameState, EventBag eventBag);
    public void Pass(GameState gameState, EventBag eventBag);
    public CharacterAction GetAction(GameState gameState);
}