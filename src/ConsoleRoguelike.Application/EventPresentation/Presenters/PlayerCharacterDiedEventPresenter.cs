using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

/// <summary>
/// The game is only over when every player is dead (<see cref="AllPlayersDiedEventPresenter"/>). Until then, a dead hero can be resurrected.
/// </summary>
public class PlayerCharacterDiedEventPresenter : EventPresenter<PlayerCharacterDiedEvent>
{
    public PlayerCharacterDiedEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character == _rootScreen.Session.Hero && !_rootScreen.World.AllPlayersDead)
            _rootScreen.MainScreen.LogScreen.PrintMessage("You are dead. Another player can resurrect you at your headstone.");
    }
}