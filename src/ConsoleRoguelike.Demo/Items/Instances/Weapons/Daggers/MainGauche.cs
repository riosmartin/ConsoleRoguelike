using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;

public class MainGauche : BaseDagger
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand, BodyPart.OffHand };

    public MainGauche(Guid id,
                      ItemCondition condition,
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition,
                                                  quality,
                                                  material,
                                                  0.95f,
                                                  50,
                                                  _bodyParts,
                                                  28)
    {
        Profile = new WeaponCombatProfile(Penetration: 3, Bleed: 20);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2 * material.GetMaterialMultiplier()));
        AddCharacterMutator(new StatMutator(CharacterStat.Parry, 12 * material.GetMaterialMultiplier()));
    }
}