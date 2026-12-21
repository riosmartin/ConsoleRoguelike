using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Weapons;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;

public class Arbalest : BaseCrossbow
{
    public Arbalest(Guid id,
                    ItemCondition condition,
                    ItemQuality quality,
                    Material material) : base(id,
                                                condition,
                                                quality,
                                                material,
                                                6f,
                                                279,
                                                98,
                                                10)
    {
        Profile = new WeaponCombatProfile(Accuracy: -8, Penetration: 25, Bleed: 20);
    }
}
