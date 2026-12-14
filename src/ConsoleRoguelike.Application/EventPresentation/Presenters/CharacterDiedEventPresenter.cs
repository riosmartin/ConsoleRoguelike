using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterDiedEventPresenter : EventPresenter<CharacterDiedEvent>
{
    public CharacterDiedEventPresenter(Event evt) : base(evt)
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
        bool isVisible = _rootScreen.MainScreen.MapScreen.IsTileVisible(_rootScreen.MainScreen.MapScreen.GetInhabitantPosition(_evt.Character));
        _rootScreen.MainScreen.MapScreen.RemoveInhabitant(_evt.Character);

        if (isVisible)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-character-died", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Character))));
    }
}