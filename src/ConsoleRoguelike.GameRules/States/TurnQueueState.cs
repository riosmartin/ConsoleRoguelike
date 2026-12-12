namespace ConsoleRoguelike.GameRules.States;

public record TurnQueueState(List<Guid> Characters, int CurrentIndex, bool CurrentCharacterRemoved);
