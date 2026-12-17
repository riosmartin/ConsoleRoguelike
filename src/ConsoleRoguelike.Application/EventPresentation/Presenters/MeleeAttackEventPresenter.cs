using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using static SadConsole.AnimatedScreenObject;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class MeleeAttackEventPresenter : EventPresenter<MeleeAttackEvent>
{
    private AnimatedScreenObject _animation;
    private bool _ended;

    public MeleeAttackEventPresenter(Event evt) : base(evt)
    {

    }
    public override bool Ended => _ended;

    public override void Dispose()
    {
        if (_animation is not null)
            _rootScreen.MainScreen.MapScreen.Children.Remove(_animation);
    }

    public override void Update(TimeSpan delta)
    {

    }

    private void OnAnimationStateChanged(object sender, AnimationStateChangedEventArgs args)
    {
        if (args.NewState == AnimationState.Finished)
            _ended = true;
    }

    protected override void Start()
    {
        
        //A previous attack of the same action (e.g. with the other weapon) already killed the target.
        if (!_rootScreen.MainScreen.MapScreen.InhabitantExists(_evt.Target))
        {
            _ended = true;
            return;
        }

        Point targetPosition = _rootScreen.MainScreen.MapScreen.GetInhabitantPosition(_evt.Target);
        Point screenPosition = _rootScreen.MainScreen.MapScreen.WorldToScreenPosition(targetPosition);

        if (_rootScreen.MainScreen.MapScreen.IsOutOfScreen(screenPosition) || !_rootScreen.MainScreen.MapScreen.IsTileVisible(targetPosition))
        {
            _ended = true;
            return;
        }

        ICellSurface[] surfaces = new ICellSurface[1];
        ColoredGlyph glyph = new ColoredGlyph(Color.Red, Color.Transparent, 178);
        surfaces[0] = new CellSurface(1, 1, new ColoredGlyphBase[] { glyph });

        _animation = new AnimatedScreenObject("Animation", surfaces);
        _animation.Position = screenPosition;
        _animation.AnimationDuration = TimeSpan.FromSeconds(0.15);
        _rootScreen.MainScreen.MapScreen.Children.Add(_animation);
        _animation.AnimationStateChanged += OnAnimationStateChanged;
        _animation.Start();

        //A negated attack did no damage, and what it did has its own message, like putting out a campfire.
        if (_evt.AttackResult.Type is AttackResultType.Negated)
        {
            _ended = true;
            return;
        }
        

        if (_evt.Attacker == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-attack-by-hero", ("target", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Target)), ("damage", _evt.AttackResult.DamageDealt)));
        else if (_evt.Target == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-attack-on-hero", ("attacker", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(_evt.Attacker)), ("damage", _evt.AttackResult.DamageDealt)));

        _ended = true;
    }
}