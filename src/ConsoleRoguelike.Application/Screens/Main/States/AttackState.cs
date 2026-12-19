using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Application.Presentation;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

/// <summary>
/// The player chooses an inhabitant to attack with the hero's equipped weapons.
/// </summary>
public class AttackState : MainScreenState
{
    private AnimatedScreenObject _animation;
    public AttackState(MainScreen mainScreen, 
                         World world, 
                         RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {
       
    }

    public override void OnStateActivated()
    {
        _animation = StartTargetCursor();
        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    public override void OnStateDeactivated()
    {
        StopTargetCursor(_animation);
        _mainScreen.InhabitantInfoScreen.ClearAttackPreview();
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        TileInhabitant inhabitant = _world.GetKnownInhabitantAt(tilePosition);
        _animation.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);

        PlayerCharacter hero = _rootScreen.Session.Hero;
        if (inhabitant is null || inhabitant == hero || !inhabitant.CanBeAttacked())
        {
            _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant);
            return;
        }

        CharacterAction action = CreateAction(tilePosition, inhabitant);
        ActionResult result = action.Validate(hero, _world);
        if (result is not SuccessfulActionResult)
        {
            _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant, attackError: ErrorTexts.Get(result));
            return;
        }

        int distance = (int)Math.Ceiling(_world.CurrentMap.GetInhabitantPosition(hero).Distance(tilePosition));
        List<Attack> attacks = action is RangedAttackAction ? hero.GetRangedAttacks(inhabitant, distance) : hero.GetMeleeAttacks(inhabitant);
        if (attacks.Count > 0 && inhabitant is Character target && hero.HasBuff(typeof(ConsoleRoguelike.GameRules.Characters.Buffs.StealthBuff)) && !_world.IsAwareOf(target, hero))
            attacks[0].BackstabMultiplier = 1 + hero.GetStat(CharacterStat.BackstabPower) / (action is RangedAttackAction ? 200 : 100);
        _mainScreen.InhabitantInfoScreen.SetInhabitant(inhabitant, attackPredictions: attacks.Select(inhabitant.PredictAttack).ToList());
    }

    public override void OnWorldUpdated()
    {
        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.F) || keyboard.IsKeyPressed(Keys.Escape))
        {
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
            return true;
        }
        return false;
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
        TileInhabitant target = _world.GetKnownInhabitantAt(tilePosition);
        if (target is null || target == _rootScreen.Session.Hero || !target.CanBeAttacked())
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-nothing-to-attack"));
            return;
        }

        CharacterAction action = CreateAction(tilePosition, target);
        if (action is MeleeAttackAction && !_world.CurrentMap.GetInhabitantPosition(_rootScreen.Session.Hero).IsAdjacent(tilePosition))
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-too-far-to-attack"));
            return;
        }

        _rootScreen.Session.SubmitAction(action);
    }

    private CharacterAction CreateAction(Point tilePosition, TileInhabitant target)
    {
        if (_rootScreen.Session.Hero.GetEquipment(BodyPart.MainHand) is RangedWeapon)
            return new RangedAttackAction(tilePosition, target);

        return new MeleeAttackAction(tilePosition, target);
    }
}
