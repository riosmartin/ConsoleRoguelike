using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class PlateCuirass : BaseChestPiece
{
    public PlateCuirass(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality) : base(id, condition, quality, 7, 75, ItemCategory.ArmorHeavy)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.PhysicalResistance, 30));
    }
}