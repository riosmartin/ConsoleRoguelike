using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Buffs;

public class Buff
{
    public virtual int? ExpiresAtRound => null;
    public virtual void Apply(Character character, EventBag events) { }
    public virtual void Remove(Character character, EventBag events) { }
}