using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;

public class RecurveBow : BaseBow
{
    public RecurveBow(Guid id, 
                      ItemCondition condition, 
                      ItemQuality quality,
                      Material material) : base(id,
                                                  condition, 
                                                  quality,
                                                  material,
                                                  0.8f,
                                                  34,
                                                  43,
                                                7)
    {
        Profile = new WeaponCombatProfile(Accuracy: 12, CriticalChance: 8, CriticalDamage: 15, Penetration: 22, Bleed: 20, Hamstring: 22);
        AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 4 * material.GetMaterialMultiplier()));
    }
}
