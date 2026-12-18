using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterBaseSkillLevelChangedEventPresenter : EventPresenter<CharacterBaseSkillLevelChangedEvent>
{
    public CharacterBaseSkillLevelChangedEventPresenter(Event evt) : base(evt)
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
        if (_evt.Character != _rootScreen.Session.Hero)
            return;

        string skill = GameIdentities.Instance.SkillIdentityProvider.Get(_evt.Skill).Name;
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-skill-level-up", ("skill", skill), ("level", _evt.NewValue)));
    }
}
