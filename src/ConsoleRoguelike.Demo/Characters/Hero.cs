using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Demo.Characters;

public class Hero : PlayerCharacter
{
    public Hero(Guid id, string name, int maxHp, int maxSp) : base(id, name, maxHp, maxSp)
    {
        AddFaction(CharacterFaction.Player);
        AddEnemyFaction(CharacterFaction.Criminal);
        AddEnemyFaction(CharacterFaction.Wilderness);
    }
}