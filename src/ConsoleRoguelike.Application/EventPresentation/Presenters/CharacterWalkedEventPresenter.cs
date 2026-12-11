using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters
{
    public class CharacterWalkedEventPresenter : EventPresenter<CharacterWalkedEvent>
    {
        public CharacterWalkedEventPresenter(Event evt) : base(evt)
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
            _rootScreen.MainScreen.MapScreen.MoveInhabitant(_evt.Character, _evt.NewPosition);
        }
    }
}