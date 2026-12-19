using ConsoleRoguelike.Application.Screens.Conversations;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class TentState : MainScreenState
{
    private readonly DeployedTent _tent;
    private RestHoursScreen _hours;
    public TentState(MainScreen main, World world, RootScreen root, DeployedTent tent) : base(main, world, root) => _tent = tent;

    public override void OnStateActivated()
    {
        _hours = new RestHoursScreen(_world, 0, () =>
        {
            Close();
            _rootScreen.Session.SubmitAction(new PackTentAction(_tent));
        });
        _hours.Parent = _mainScreen;
        _hours.Position = new Point((_mainScreen.MapScreen.Width - _hours.Width) / 2, (_mainScreen.MapScreen.Height - _hours.Height) / 2);
        _hours.OnConfirm += hours => { Close(); _rootScreen.Session.SubmitAction(new TentRestAction(_tent, hours)); };
        _hours.OnBack += Close;
    }

    private void Close() => _mainScreen.SetState(new DefaultState(_mainScreen, _world, _rootScreen));
    public override void OnStateDeactivated() { _hours.Parent = null; _hours.Dispose(); }
    public override bool ProcessKeyboard(Keyboard keyboard) => _hours.ProcessKeyboard(keyboard);
    public override void OnTileMouseOver(Point tilePosition) { }
    public override void OnTileClicked(Point tilePosition) { }
    public override void OnFinishedPresentingEvents() { }
    public override void OnWorldUpdated()
    {
        if (!_world.CurrentMap.InhabitantExists(_tent)) Close();
        else _hours.Refresh();
    }
}