using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterLearnedRecipeEventPresenter : EventPresenter<CharacterLearnedRecipeEvent>
{
    public CharacterLearnedRecipeEventPresenter(Event evt) : base(evt)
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

        string recipeName = GameIdentities.Instance.RecipeIdentityProvider.Get(_evt.Recipe).Name;
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-recipe-learned", ("recipe", recipeName)));
    }
}
