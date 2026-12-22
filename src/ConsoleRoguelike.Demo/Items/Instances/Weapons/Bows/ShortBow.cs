using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class ShortBow : BaseBow
{
    public ShortBow(Guid id, 
                    ItemCondition condition, 
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition, 
                                                quality,
                                                material,
                                                0.5f,
                                                22,
                                                40,
                                                6)
    {
        Profile = new WeaponCombatProfile(Accuracy: 18, CriticalChance: 10, CriticalDamage: 15, Penetration: 20, Bleed: 22, Hamstring: 30);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 6 * material.GetMaterialMultiplier()));
    }
}
