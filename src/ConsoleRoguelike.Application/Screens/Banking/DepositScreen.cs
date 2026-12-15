using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Banking;

public class DepositScreen : BaseStashScreen
{
    public override int AvailableGold => _rootScreen.Session.Hero.Gold;

    public DepositScreen(World world, RootScreen rootScreen) : base(world,
                                                                   rootScreen,
                                                                   GameTexts.Instance.Get("ui-deposit-title"),
                                                                   GameTexts.Instance.Get("ui-deposit"),
                                                                   GameTexts.Instance.Get("ui-deposit-gold"),
                                                                   GameTexts.Instance.Get("ui-switch-to-withdraw", ("shortcut", "Q")))
    {

    }

    protected override List<Item> GetItemsToMove()
    {
        return _rootScreen.Session.Hero.GetItems();
    }

    protected override CharacterAction CreateItemsAction(List<Item> items)
    {
        return new DepositItemsAction(items, Vault);
    }

    protected override CharacterAction CreateGoldAction(int amount)
    {
        return new DepositGoldAction(amount, Vault);
    }
}
