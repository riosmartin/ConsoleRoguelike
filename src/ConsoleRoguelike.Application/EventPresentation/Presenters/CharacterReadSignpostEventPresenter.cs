using ConsoleRoguelike.Application.Presentation.Identities.Signposts;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterReadSignpostEventPresenter : EventPresenter<CharacterReadSignpostEvent>
{
    public CharacterReadSignpostEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character == _rootScreen.Session.Hero)
        {
            SignpostMessageIdentity signpostMessageIdentity = GameIdentities.Instance.SignpostMessageIdentityProvider.Get(_evt.Signpost);
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-signpost-read", ("message", signpostMessageIdentity.Text)));       
        }
    }
}