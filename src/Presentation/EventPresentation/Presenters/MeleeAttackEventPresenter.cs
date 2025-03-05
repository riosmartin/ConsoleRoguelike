using ConsoleRoguelike.GameRules.Events;
using GameRules.Events;
using static SadConsole.AnimatedScreenObject;

namespace Presentation.EventPresentation.Presenters;

public class MeleeAttackEventPresenter : EventPresenter<MeleeAttackEvent>
{

    private AnimatedScreenObject _animation;

    public MeleeAttackEventPresenter(Event evt) : base(evt)
    {

    }

    private bool _ended;
    public override bool Ended => _ended;

    public override void Dispose()
    {
        _rootScreen.MapScreen.Children.Remove(_animation);
    }

    public override void Update(TimeSpan delta)
    {
        
    }

    private void OnAnimationStateChanged(object? sender, AnimationStateChangedEventArgs args)
    {
        if (args.NewState == AnimationState.Finished)
            _ended = true;
    }

    protected override void Start()
    {
        Point screenPosition = _rootScreen.MapScreen.WorldToScreenPosition(_rootScreen.GameState.CurrentMap.GetInhabitantPosition(_evt.Target));

        if (_rootScreen.MapScreen.OutOfBounds(screenPosition))
        {
            _ended = true;
            return;
        }

        ICellSurface[] surfaces = new ICellSurface[6];

        for (int i = 0; i < 6; i++)
        {
            ColoredGlyph glyph = new ColoredGlyph(Color.Red, Color.Transparent, 178);
            ColoredGlyphBase[] glyphs = ColoredGlyph.CreateArray(1);
            for (int j = 0; j < 1; j++)
            {
                glyphs[j] = glyph;
            }
            surfaces[i] = new CellSurface(1, 1, glyphs);
        }

        _animation = new AnimatedScreenObject("Animation", surfaces);
        _animation.Position = screenPosition;
        _animation.AnimationDuration = TimeSpan.FromSeconds(0.25);
        _rootScreen.MapScreen.Children.Add(_animation);
        _animation.AnimationStateChanged += OnAnimationStateChanged;
        _animation.Start();
        _rootScreen.LogScreen.PrintMessage($"Character {_evt.Attacker.Name} Attacked {_evt.Target.GetType().Name} For {_evt.AttackResult.DamageDealt} Damag");
    }
}