using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

/// <summary>
/// Light for the off hand and fire to craft with, which wears it out.
/// </summary>
public class Torch : BaseEquipment, CraftingSourceProvider, LightSource
{
    public const int ConditionCost = 10;
    private const int VisionBonus = 1;
    private static readonly BodyPart[] _bodyParts = new BodyPart[] { BodyPart.OffHand };

    public bool IsSpentByUse => true;
    public int LightRadius => Condition.CurrentValue > 0 ? 6 : 0;
    public Dictionary<CharacterResource, int> CraftingCosts { get; }

    public Torch(Guid id,
                 ItemCondition condition,
                 ItemQuality quality) : base(id, ItemCategory.Tool, condition, quality, 0.5f, 12, _bodyParts)
    {
        CraftingCosts = new Dictionary<CharacterResource, int>();
        AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, VisionBonus));
    }

    public bool Provides(CraftingSource source)
    {
        return source is CraftingSource.Fire;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {
        AlterCondition(-ConditionCost, eventBag);
        if (Condition.CurrentValue > 0)
            return;

        user.UnequipIfEquipped(this, eventBag);
        user.RemoveItem(this);
    }
}
