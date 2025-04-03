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
    public const int BaseRestoration = 30;

    public BaseManaPotion(int currentCondition,
                          int quality,
                          CharacterResource manaType) : this(currentCondition, quality, new List<CharacterResource> { manaType })
    {
    }

    public BaseManaPotion(int currentCondition, 
                          int quality,
                          List<CharacterResource> manaTypes) : base(currentCondition, quality, 35)
    {
        if (manaTypes.Any(x => !_validManaTypes.Contains(x)))
            throw new Exception("Can't create a BaseManaPotion with a non-mana Resource ManaType");

        ManaTypes = manaTypes;
    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {
        int adjustedRestoration = this.GetAdjustedValue(BaseRestoration);
        foreach (CharacterResource manaType in ManaTypes)
        {
            user.AlterResourceCurrentValue(manaType, adjustedRestoration, eventBag);
        }
        eventBag.AddEvent(new PotionConsumedEvent(user, this, adjustedRestoration, new List<CharacterResource>(ManaTypes)));
    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }
}