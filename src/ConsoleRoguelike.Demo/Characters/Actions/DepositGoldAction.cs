using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class DepositGoldAction : CharacterAction
{
    public int Amount { get; }
    public BankVault Vault { get; }

    public DepositGoldAction(int amount, BankVault vault)
    {
        Amount = amount;
        Vault = vault ?? throw new ArgumentNullException(nameof(vault));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)performer;
        humanoid.AlterGold(-Amount, eventBag);
        Vault.AlterGold(Amount, eventBag);

        eventBag.AddEvent(new CharacterDepositedGoldEvent(performer, Amount));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (world.IsServiceClosed(Vault))
            return new ShopClosedResult();
        if (!Vault.Serves(performer, world))
            return new InvalidTargetResult();

        if (humanoid.Gold < Amount)
            return new InsufficientGoldResult();

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}
