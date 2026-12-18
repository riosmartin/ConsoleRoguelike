using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class MeleeAttackEventPresenter : EventPresenter<MeleeAttackEvent>
{
    private readonly AttackPresentation _presentation = new AttackPresentation();

    public MeleeAttackEventPresenter(Event evt) : base(evt)
    {

    }

    public override bool Ended => _presentation.Ended;

    public override void Dispose()
    {
        _presentation.Dispose();
    }

    public override void Update(TimeSpan delta)
    {

    }

    protected override void Start()
    {
        _presentation.Start(_rootScreen, _evt.Attacker, _evt.Target, _evt.AttackResult, isRanged: false);
    }
}
