using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.Shared;
using ConsoleRoguelike.GameRules.Maps;
using GameRules.Combat;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Character : Entity, TileInhabitant
{
    public string Name { get; }
    public ResourceI Hp { get; }
    public ResourceI Mp { get; }
    public ResourceI Sp { get; }
    public ResourceI Food { get; }
    public TurnState TurnState { get; }

    public Attack GetMeleeAttack();
    public void PerformAction(CharacterAction action, GameState gamestate, EventBag eventBag);
    public void EndTurn(GameState gameState, EventBag eventBag);
    public void StartTurn(GameState gameState, EventBag eventBag);
    public void Pass(GameState gameState, EventBag eventBag);
    public CharacterAction GetAction(GameState gameState);
}