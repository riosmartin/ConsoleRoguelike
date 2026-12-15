using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Banking;

public class WithdrawScreen : BaseStashScreen
{
    public override int AvailableGold => Vault.Gold;

    public WithdrawScreen(World world, RootScreen rootScreen) : base(world,
                                                                   rootScreen,
                                                                   GameTexts.Instance.Get("ui-withdraw-title"),
                                                                   GameTexts.Instance.Get("ui-withdraw"),
                                                                   GameTexts.Instance.Get("ui-withdraw-gold"),
                                                                   GameTexts.Instance.Get("ui-switch-to-deposit", ("shortcut", "Q")))
    {

    }

    protected override List<Item> GetItemsToMove()
    {
        return Vault.GetItems();
    }

    protected override CharacterAction CreateItemsAction(List<Item> items)
    {
        return new WithdrawItemsAction(items, Vault);
    }

    protected override CharacterAction CreateGoldAction(int amount)
    {
        return new WithdrawGoldAction(amount, Vault);
    }
}
