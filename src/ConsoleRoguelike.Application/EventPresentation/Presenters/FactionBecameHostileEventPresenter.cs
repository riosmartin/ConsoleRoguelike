using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class FactionBecameHostileEventPresenter : EventPresenter<FactionBecameHostileEvent>
{
    public FactionBecameHostileEventPresenter(Event evt) : base(evt)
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
        //The guards are the ones who defend the citizens.
        if (_evt.Faction is CharacterFaction.Citizen && _evt.TargetFaction is CharacterFaction.Player)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-guards-hostile"));
    }
}
