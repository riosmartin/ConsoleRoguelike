using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterGatheredResourceEventPresenter : EventPresenter<CharacterGatheredResourceEvent>
{
    public CharacterGatheredResourceEventPresenter(Event evt) : base(evt)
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
        if (_evt.Depleted)
            _rootScreen.MainScreen.MapScreen.RemoveInhabitant(_evt.Node);

        if (_evt.Character != _rootScreen.Session.Hero)
            return;

        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(_evt.Depleted ? "log-resource-gathered-depleted" : "log-resource-gathered",
            ("item", GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Resource).GetLocalizedFullName(_evt.Resource)),
            ("quality", _evt.Resource.Quality.CurrentValue),
            ("tool", GameIdentities.Instance.ItemIdentityProvider.Get(_evt.Tool).GetLocalizedFullName(_evt.Tool)),
            ("condition", _evt.RemainingCondition)));
    }
}
