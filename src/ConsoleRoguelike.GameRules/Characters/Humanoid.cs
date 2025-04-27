using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Trades;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Humanoid : Character, Trader, Equipper, Stealable
{
    public List<BodyPart> AttackableBodyParts { get; }
    
}