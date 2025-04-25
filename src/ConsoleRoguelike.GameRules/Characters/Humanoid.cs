using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Trading;

namespace ConsoleRoguelike.GameRules.Characters;

public interface Humanoid : Character, Trader, Equipper
{
    public List<BodyPart> AttackableBodyParts { get; }
    
}