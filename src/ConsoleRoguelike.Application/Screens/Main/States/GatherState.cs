using ConsoleRoguelike.Application.Presentation;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class GatherState : MainScreenState
{
    private ScreenSurface _cursor;

    public GatherState(MainScreen mainScreen, World world, RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {
    }

    public override void OnStateActivated()
    {
        _cursor = StartTargetCursor();
        SetTargetValidity(_cursor, false);
        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
        else
            _mainScreen.InhabitantInfoScreen.SetInhabitant(null, gatheringPreview: new[] { GameTexts.Instance.Get("ui-gather-select") });
    }

    public override void OnStateDeactivated()
    {
        StopTargetCursor(_cursor);
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.H))
        {
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
            return true;
        }
        return false;
    }

    public override void OnWorldUpdated()
    {
        if (!_world.CurrentMap.InhabitantExists(_rootScreen.Session.Hero))
        {
            _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
            return;
        }

        if (_mainScreen.MapScreen.HoveredPosition is Point hoveredPosition)
            OnTileMouseOver(hoveredPosition);
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        _cursor.Position = _mainScreen.MapScreen.WorldToScreenPosition(tilePosition);
        _cursor.IsVisible = !_world.CurrentMap.IsOutOfBounds(tilePosition);
        SetTargetValidity(_cursor, false);
        if (_world.GetKnownInhabitantAt(tilePosition) is not ResourceNode node)
        {
            _mainScreen.InhabitantInfoScreen.SetInhabitant(null, gatheringPreview: new[] { GameTexts.Instance.Get("log-nothing-to-gather") });
            return;
        }

        PlayerCharacter hero = _rootScreen.Session.Hero;
        GatheringTool tool = ChooseTool(hero, node);
        List<string> preview = new List<string>
        {
            GameTexts.Instance.Get("ui-gather-yield", ("item", GameIdentities.Instance.ItemIdentityProvider.Get(node.ProductType).Name)),
            GameTexts.Instance.Get("ui-gather-depletion", ("chance", GameTexts.Instance.FormatDecimal(GatheringRules.GetDepletionChance(hero) * 100, "0.#"))),
        };

        ActionResult result = new GatherAction(tilePosition, node.Id, tool?.Id ?? Guid.Empty).Validate(hero, _world);
        SetTargetValidity(_cursor, result is SuccessfulActionResult);
        if (tool is not null)
        {
            string name = StringParsing.Parse(GameIdentities.Instance.ItemIdentityProvider.Get(tool).GetFullName(tool)).String;
            preview.Add(GameTexts.Instance.Get("ui-gather-tool", ("tool", name)));
            preview.Add(GameTexts.Instance.Get("ui-gather-condition", ("condition", tool.Condition.CurrentValue), ("cost", GatheringRules.GetConditionCost(tool))));
            preview.Add(GameTexts.Instance.Get("ui-gather-quality", ("min", GatheringRules.GetQuality(tool, -GatheringRules.QualityVariation)),
                                             ("max", GatheringRules.GetQuality(tool, GatheringRules.QualityVariation))));
        }
        if (result is not SuccessfulActionResult)
            preview.Add(ErrorTexts.Get(result));

        _mainScreen.InhabitantInfoScreen.SetInhabitant(node, gatheringPreview: preview);
    }

    public override void OnTileClicked(Point tilePosition)
    {
        if (RefuseIfTargetMoved(tilePosition))
            return;

        if (_world.GetKnownInhabitantAt(tilePosition) is not ResourceNode node)
        {
            _mainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-nothing-to-gather"));
            return;
        }

        PlayerCharacter hero = _rootScreen.Session.Hero;
        GatheringTool tool = ChooseTool(hero, node);
        GatherAction action = new GatherAction(tilePosition, node.Id, tool?.Id ?? Guid.Empty);
        ActionResult result = action.Validate(hero, _world);
        if (result is not SuccessfulActionResult)
        {
            _mainScreen.LogScreen.PrintMessage(ErrorTexts.Get(result));
            return;
        }

        _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
        _rootScreen.Session.SubmitAction(action);
    }

    private static GatheringTool ChooseTool(PlayerCharacter hero, ResourceNode node)
    {
        return GatheringRules.SelectTool(hero, node) ?? GatheringRules.SelectTool(hero, node, false);
    }

    public override void OnFinishedPresentingEvents()
    {
    }
}
