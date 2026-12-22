using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;

public class Claymore : BaseSword
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public Claymore(Guid id,
                    ItemCondition condition, 
                    ItemQuality quality,
                    Material material) : base(id, 
                                                condition,
                                                quality,
                                                material,
                                                3.2f,
                                                192,
                                                _bodyParts,
                                                80)
    {
        Profile = new WeaponCombatProfile(Accuracy: -5, CriticalChance: 2, Penetration: 20, Bleed: 12);
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 7 * material.GetMaterialMultiplier()));
    }
}