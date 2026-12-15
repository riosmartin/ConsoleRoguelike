using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items;

public abstract class BaseManaPotion : BasePotion
{
    private static readonly List<CharacterResource> _validManaTypes = new List<CharacterResource>() {
        CharacterResource.BlackMana,
        CharacterResource.RedMana,
        CharacterResource.BlueMana,
        CharacterResource.GreenMana,
    };

    public List<CharacterResource> ManaTypes { get; }
    public const int BaseRestoration = 15;

    public BaseManaPotion(Guid id, 
                          ItemCondition condition,
                          ItemQuality quality,
                          CharacterResource manaType) : this(id, condition, quality, new List<CharacterResource> { manaType })
    {
    }

    public BaseManaPotion(Guid id,
                          ItemCondition condition, 
                          ItemQuality quality,
                          List<CharacterResource> manaTypes) : base(id, condition, quality, 35)
    {
        if (manaTypes.Any(x => !_validManaTypes.Contains(x)))
            throw new Exception("Can't create a BaseManaPotion with a non-mana Resource ManaType");

        ManaTypes = manaTypes;
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        int adjustedRestoration = this.GetAdjustedValue(BaseRestoration);
        Dictionary<CharacterResource, int> manaRestored = new();
        foreach (CharacterResource manaType in ManaTypes)
        {
            int previousMana = user.GetResourceCurrentValue(manaType);
            user.AlterResourceCurrentValue(manaType, adjustedRestoration, eventBag);
            manaRestored[manaType] = manaRestored.GetValueOrDefault(manaType) + user.GetResourceCurrentValue(manaType) - previousMana;
        }
        eventBag.AddEvent(new PotionConsumedEvent(user, this, manaRestored));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}