using ConsoleRoguelike.Demo.Characters.Actions.Results;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

/// <summary>
/// The entire party rents beds and advances the world clock together.
/// </summary>
public class RestAction : TimeAdvancingAction
{
    public const int PricePerHour = 3;
    public const int MinimumHours = 4;
    public const int MaximumHours = 24;
    public const int DefaultHours = 8;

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
    public int Hours { get; }

    public RestAction(Innkeeper innkeeper, int hours = DefaultHours)
    {
        Innkeeper = innkeeper ?? throw new ArgumentNullException(nameof(innkeeper));
        Hours = hours;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        int price = Hours * PricePerHour;
        foreach (PlayerCharacter guest in world.Players)
            guest.AlterGold(-price, eventBag);
        Innkeeper.AlterGold(price * world.Players.Count, eventBag);

        RestParty((PlayerCharacter)performer, world, eventBag, Hours, price);
    }

    public static void RestParty(PlayerCharacter performer, World world, EventBag eventBag, int hours, int price)
    {
        world.Rest(performer, hours, eventBag);
        foreach (PlayerCharacter guest in world.Players)
        {
            foreach (CharacterResource resource in _recoveredResources)
            {
                int recovery = (int)Math.Ceiling(guest.GetResourceMaxValue(resource) * Math.Min(hours, 8) / 8.0);
                int amount = Math.Min(GetMissing(guest, resource), recovery);
                if (amount > 0)
                    guest.AlterResourceCurrentValue(resource, amount, eventBag);
            }
            eventBag.AddEvent(new CharacterRestedEvent(guest, price, hours, world.CurrentRound));
        }
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter)
            return new InvalidPerformerResult(performer);

        if (!Innkeeper.Serves(performer, world))
            return new InvalidTargetResult();

        if (Hours < MinimumHours || Hours > MaximumHours)
            return new InvalidRestDurationResult();

        Premises inn = world.CurrentMap.Premises.SingleOrDefault(x => x.Owner == Innkeeper.Id && x.AlwaysOpen);
        foreach (PlayerCharacter guest in world.Players)
        {
            if (inn is null || guest.IsDead || !world.CurrentMap.InhabitantExists(guest) || !inn.Interior.Contains(world.CurrentMap.GetInhabitantPosition(guest)))
                return new PartyMemberOutsideInnResult(guest);
            if (guest.Gold < Hours * PricePerHour)
                return new PartyMemberCannotPayRestResult(guest);
        }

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
