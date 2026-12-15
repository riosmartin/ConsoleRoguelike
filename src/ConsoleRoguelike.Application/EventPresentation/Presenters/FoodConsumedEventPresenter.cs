using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class FoodConsumedEventPresenter : EventPresenter<FoodConsumedEvent>
{
    public FoodConsumedEventPresenter(Event evt) : base(evt)
    {
    }

    public override bool Ended => true;

    public override void Dispose()
    {
    }

    public override void Update(TimeSpan delta)
    {
    }

    protected override void Start()
    {
        bool isHero = _evt.Consumer == _rootScreen.Session.Hero;
        MapScreen map = _rootScreen.MainScreen.MapScreen;
        if (!isHero && (!_rootScreen.World.CurrentMap.InhabitantExists(_evt.Consumer) || !map.IsTileVisible(map.GetInhabitantPosition(_evt.Consumer))))
            return;

        LocalizedName item = GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Food).GetLocalizedName();
        string message;
        if (_evt.Food is BaseDrink)
            message = GetDrinkMessage(isHero, item);
        else if (isHero)
        {
            message = _evt.FoodRestored > 0
                ? GameTexts.Instance.Get("log-food-eaten", ("item", item), ("food", _evt.FoodRestored))
                : GameTexts.Instance.Get("log-food-eaten-without-restoration", ("item", item));
        }
        else
        {
            LocalizedName character = GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Consumer);
            message = _evt.FoodRestored > 0
                ? GameTexts.Instance.Get("log-food-eaten-by-character", ("character", character), ("item", item), ("food", _evt.FoodRestored))
                : GameTexts.Instance.Get("log-food-eaten-by-character-without-restoration", ("character", character), ("item", item));
        }

        _rootScreen.MainScreen.LogScreen.PrintMessage(message);
    }

    private string GetDrinkMessage(bool isHero, LocalizedName item)
    {
        if (isHero)
        {
            return _evt.FoodRestored > 0
                ? GameTexts.Instance.Get("log-drink-drunk", ("item", item), ("food", _evt.FoodRestored))
                : GameTexts.Instance.Get("log-drink-drunk-without-restoration", ("item", item));
        }

        LocalizedName character = GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Consumer);
        return _evt.FoodRestored > 0
            ? GameTexts.Instance.Get("log-drink-drunk-by-character", ("character", character), ("item", item), ("food", _evt.FoodRestored))
            : GameTexts.Instance.Get("log-drink-drunk-by-character-without-restoration", ("character", character), ("item", item));
    }
}
