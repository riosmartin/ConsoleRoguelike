using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules.Maps;
using static SadConsole.AnimatedScreenObject;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

internal class AttackPresentation
{
    private AnimatedScreenObject _animation;
    private bool _ended;
    private RootScreen _rootScreen;

    public bool Ended => _ended;

    public void Dispose()
    {
        if (_animation is not null)
        {
            _rootScreen.MainScreen.MapScreen.ContainedScreen.Children.Remove(_animation);
            _animation.Dispose();
        }
    }

    private void OnAnimationStateChanged(object sender, AnimationStateChangedEventArgs args)
    {
        if (args.NewState == AnimationState.Finished)
            _ended = true;
    }

    public void Start(RootScreen rootScreen, Character attacker, TileInhabitant target, AttackResult result, bool isRanged)
    {
        _rootScreen = rootScreen;
        //A previous attack of the same action (e.g. with the other weapon) already killed the target.
        if (!_rootScreen.MainScreen.MapScreen.InhabitantExists(target))
        {
            _ended = true;
            return;
        }

        Point targetPosition = _rootScreen.MainScreen.MapScreen.GetInhabitantPosition(target);
        Point screenPosition = _rootScreen.MainScreen.MapScreen.WorldToScreenPosition(targetPosition);

        if (_rootScreen.MainScreen.MapScreen.IsOutOfScreen(screenPosition) || !_rootScreen.MainScreen.MapScreen.IsTileVisible(targetPosition))
        {
            _ended = true;
            return;
        }

        //A spark expands into a starburst and then fades, entirely within the target's tile.
        int[] glyphs = { 250, '*', 15, '*', 250 };
        bool missed = result.Type is AttackResultType.Missed or AttackResultType.Dodged or AttackResultType.Parried || result.Type == AttackResultType.Blocked && result.DamageDealt == 0;
        Color[] colors = missed
            ? new[] { Color.Gray, Color.LightGray, Color.LightGray, Color.Gray, Color.DarkGray }
            : new[] { Color.OrangeRed, Color.Red, Color.OrangeRed, Color.Red, Color.DarkRed };
        ICellSurface[] surfaces = new ICellSurface[glyphs.Length];
        for (int i = 0; i < glyphs.Length; i++)
        {
            ColoredGlyph glyph = new ColoredGlyph(colors[i], Color.Transparent, glyphs[i]);
            surfaces[i] = new CellSurface(1, 1, new ColoredGlyphBase[] { glyph });
        }

        _animation = new AnimatedScreenObject("Animation", surfaces);
        MapScreen map = _rootScreen.MainScreen.MapScreen;
        _animation.Position = screenPosition;
        _animation.FontSize = map.FontSize * map.CameraZoom;
        _animation.UseMouse = false;
        _animation.AnimationDuration = TimeSpan.FromSeconds(0.25);
        map.ContainedScreen.Children.Add(_animation);
        _animation.AnimationStateChanged += OnAnimationStateChanged;
        _animation.Start();

        //A negated attack did no damage, and what it did has its own message, like putting out a campfire. It ends with its animation,
        //as every attack.
        if (result.Type is AttackResultType.Negated or AttackResultType.Ignored)
            return;

        if (attacker == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(GetHeroMessage(result, isRanged), ("target", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(target)), ("damage", result.DamageDealt), ("absorbed", result.DamageAbsorbed)));
        else if (target == _rootScreen.Session.Hero)
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(GetTargetMessage(result, isRanged), ("attacker", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(attacker)), ("damage", result.DamageDealt), ("absorbed", result.DamageAbsorbed)));
    }

    private static string GetHeroMessage(AttackResult result, bool isRanged)
    {
        return result.Type switch
        {
            AttackResultType.Missed => "log-attack-missed-by-hero",
            AttackResultType.Dodged => "log-attack-dodged-by-target",
            AttackResultType.Parried => "log-attack-parried-by-target",
            AttackResultType.Blocked => "log-attack-blocked-by-target",
            _ when result.IsCritical => "log-attack-critical-by-hero",
            _ when isRanged => "log-shot-by-hero",
            _ => "log-attack-by-hero"
        };
    }

    private static string GetTargetMessage(AttackResult result, bool isRanged)
    {
        return result.Type switch
        {
            AttackResultType.Missed => "log-attack-missed-on-hero",
            AttackResultType.Dodged => "log-attack-dodged-by-hero",
            AttackResultType.Parried => "log-attack-parried-by-hero",
            AttackResultType.Blocked => "log-attack-blocked-by-hero",
            _ when result.IsCritical => "log-attack-critical-on-hero",
            _ when isRanged => "log-shot-on-hero",
            _ => "log-attack-on-hero"
        };
    }
}
