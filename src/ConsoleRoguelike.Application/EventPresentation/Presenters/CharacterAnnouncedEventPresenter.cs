using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterAnnouncedEventPresenter : EventPresenter<CharacterAnnouncedEvent>
{
    public CharacterAnnouncedEventPresenter(Event evt) : base(evt)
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
        if (!_evt.Listeners.Contains(_rootScreen.Session.Hero))
            return;

        string announcement = GameIdentities.Instance.CrierAnnouncementIdentityProvider.Get(_evt.Announcement).Text;
        LocalizedName crier = GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Character);
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-announcement", ("character", crier), ("announcement", announcement)));
    }
}
