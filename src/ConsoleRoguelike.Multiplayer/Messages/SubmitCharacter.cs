using ConsoleRoguelike.GameRules.Characters.Creation;

namespace ConsoleRoguelike.Multiplayer.Messages;

public record SubmitCharacter(int RequestId, int CatalogSeed, CharacterBuild Build);
