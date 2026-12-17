using ConsoleRoguelike.Demo.Characters.Actions.Results;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

/// <summary>
/// A bed at the inn: all HP and mana at once for a price. Food and time stay as they were.
/// </summary>
public class RestAction : CharacterAction
{
    public const int Price = 50;

    //Food isn't one of them: a bed doesn't feed anyone.
    private static readonly CharacterResource[] _recoveredResources =
    {
        CharacterResource.Hp,
        CharacterResource.RedMana,
        CharacterResource.BlueMana,
        CharacterResource.GreenMana,
        CharacterResource.BlackMana,
    };

    public Innkeeper Innkeeper { get; }

    public RestAction(Innkeeper innkeeper)
    {
        Innkeeper = innkeeper ?? throw new ArgumentNullException(nameof(innkeeper));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid guest = (Humanoid)performer;
        foreach (CharacterResource resource in _recoveredResources)
        {
            int missing = GetMissing(guest, resource);
            if (missing > 0)
                guest.AlterResourceCurrentValue(resource, missing, eventBag);
        }

        guest.AlterGold(-Price, eventBag);
        Innkeeper.AlterGold(Price, eventBag);

        eventBag.AddEvent(new CharacterRestedEvent(performer, Price));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid guest)
            return new InvalidPerformerResult(performer);

        if (!Innkeeper.Serves(performer, world))
            return new InvalidTargetResult();

        if (_recoveredResources.All(x => GetMissing(guest, x) <= 0))
            return new RestNotNeededResult();

        if (guest.Gold < Price)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    private static int GetMissing(Character guest, CharacterResource resource)
    {
        return guest.GetResourceMaxValue(resource) - guest.GetResourceCurrentValue(resource);
    }
}
