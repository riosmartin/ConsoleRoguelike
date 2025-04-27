using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class LeatherArmor : BaseChestPiece
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.Chest };

    public LeatherArmor(Guid id, 
                        ItemCondition condition, 
                        ItemQuality quality) : base(id, condition, quality, 4, 75, ItemCategory.ArmorLight)
    {
        AddCharacterMutator(new StatMutator(CharacterStat.PhysicalResistance, 15));
    }
}