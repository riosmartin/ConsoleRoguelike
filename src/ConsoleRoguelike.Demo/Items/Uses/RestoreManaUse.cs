using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Uses;

public class RestoreManaUse : BaseSelfTargetItemUse
{
    private static readonly List<CharacterResource> ValidResources = new List<CharacterResource> {
        CharacterResource.RedMana,
        CharacterResource.BlueMana,
        CharacterResource.BlackMana,
        CharacterResource.GreenMana
    };

    public override Dictionary<CharacterResource, int> UseCost { get; }
    public CharacterResource ManaType { get; }
    public RestoreManaUse(int cooldown, int remainingCooldown, int spCost, CharacterResource manaType) : base(cooldown, remainingCooldown)
    {
        UseCost = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, spCost } };
        if (!ValidResources.Contains(manaType))
            throw new ArgumentException($"Invalid mana type {manaType} for RestoreManaUse");
        ManaType = manaType;
    }

    public override void AfterUsed(Humanoid user, Item item, World world)
    {
        base.AfterUsed(user, item, world);
        if (item.Category == ItemCategory.ConsumablePotion)
        {
            user.RemoveItem(item);
            user.AddItem(new EmptyFlask(100, 100));
            return;
        }

    }

    public override void Use(Humanoid user, Item item, World world, EventBag eventBag)
    {
        user.AlterResourceCurrentValue(ManaType, )
    }

    public override ActionResult ValidateUse(Humanoid user, Item item, World world)
    {
        throw new NotImplementedException();
    }
}