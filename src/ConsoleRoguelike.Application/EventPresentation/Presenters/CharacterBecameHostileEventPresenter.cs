using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterBecameHostileEventPresenter : EventPresenter<CharacterBecameHostileEvent>
{
    public CharacterBecameHostileEventPresenter(Event evt) : base(evt)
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
        //An attacked guard isn't announced alone, because all of them become hostile (FactionBecameHostileEvent).
        if (_evt.Target == _rootScreen.Session.Hero && _evt.Character is not Guard)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-character-hostile", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Character))));
    }
}
