using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;

public class Labrys : BaseAxe
{
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.MainHand };
    public override bool IsTwoHanded => true;

    public Labrys(Guid id, 
                  ItemCondition condition, 
                  ItemQuality quality,
                  Material material) : base(id,
                                              condition, 
                                              quality, 
                                              material,
                                              3.5f,
                                              219,
                                              _bodyParts,
                                              86)
    {
        Profile = new WeaponCombatProfile(Accuracy: -8, CriticalChance: 2, Penetration: 28, Bleed: 12, Stagger: 10);
    }
}