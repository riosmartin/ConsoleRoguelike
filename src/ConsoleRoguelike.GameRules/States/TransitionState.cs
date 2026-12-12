namespace ConsoleRoguelike.GameRules.States;

public record TransitionState(Point Position, Guid DestinationMap, Point DestinationPosition);
