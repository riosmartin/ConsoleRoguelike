using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class HandCrossbow : BaseCrossbow
{
    public override bool IsTwoHanded => false;

    public HandCrossbow(Guid id,
                        ItemCondition condition,
                        ItemQuality quality,
                        Material material) : base(id,
                                                    condition,
                                                    quality,
                                                    material,                                                    1f,
                                                    43,
                                                    36,
                                                6)
    {
        Profile = new WeaponCombatProfile(Accuracy: 16, CriticalChance: 10, CriticalDamage: 20, Penetration: 35, Bleed: 40);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 5 * material.GetMaterialMultiplier()));
    }
}
