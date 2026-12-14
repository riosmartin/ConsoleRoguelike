using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.GameRules.Characters.Creation;

public record CharacterBuild(string Name,
                             Dictionary<CharacterAttribute, int> Attributes,
                             Dictionary<CharacterSkill, int> Skills,
                             List<int> Purchases);

