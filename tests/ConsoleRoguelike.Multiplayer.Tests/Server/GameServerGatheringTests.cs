using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.Multiplayer.Client;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class GameServerGatheringTests : IAsyncDisposable
{
    private GameTestHost _game;

    public ValueTask DisposeAsync() => _game?.DisposeAsync() ?? ValueTask.CompletedTask;

    private async Task ActAsync(TimeMode mode, GameClient client, CharacterAction action, GameClient[] everyone)
    {
        Assert.True(await client.SubmitActionAsync(action));
        if (mode is TimeMode.Continuous)
        {
            await Task.Delay(80);
            _game.Update(everyone);
            await _game.TickAsync(everyone);
        }
        else
            await _game.UntilAsync(() => !client.IsActionPending, everyone);

        await _game.SettleAsync(everyone);
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task Gathering_ResourceWearAndDepletionAreReplicatedAndPersisted(TimeMode mode)
    {
        Point position = new Point(1, 2);
        _game = new GameTestHost(names => TestGames.CreateWorld(names, world =>
        {
            world.CurrentMap.MoveInhabitant(world.Players[1], new Point(2, 2));
            world.CurrentMap.SetTile(position.X, position.Y, Tile.CavernWall);
            world.CurrentMap.AddInhabitant(new IronVein(Guid.NewGuid()), position);
            foreach (PlayerCharacter hero in world.Players)
                hero.AddItem(new Pickaxe(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(80), Material.Steel));
            world.UpdateVisibility();
        }), timeMode: mode);

        GameClient[] clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        Guid nodeId = ana.World.CurrentMap.GetInhabitantAt(position).Id;
        GatherAction anaAction = new GatherAction(position, nodeId, ana.Hero.GetItems().OfType<Pickaxe>().Single().Id);
        GatherAction boAction = new GatherAction(position, nodeId, bo.Hero.GetItems().OfType<Pickaxe>().Single().Id);
        List<ActionResult> rejections = new List<ActionResult>();
        bo.ActionRejected += (_, result) => rejections.Add(result);

        await ActAsync(mode, ana, anaAction, clients);
        CharacterGatheredResourceEvent gathered = Assert.Single(_game.Events[bo].OfType<CharacterGatheredResourceEvent>());
        Assert.Single(bo.World.Players[0].GetItems().OfType<IronOre>());
        Assert.Equal(99, bo.World.Players[0].GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue);
        Assert.Equal(gathered.Depleted, bo.World.CurrentMap.GetInhabitantAt(position) is null);

        await ActAsync(mode, bo, boAction, clients);
        Assert.Equal(gathered.Depleted ? 0 : 1, bo.Hero.GetItems().OfType<IronOre>().Count());
        Assert.Equal(gathered.Depleted ? 100 : 99, bo.Hero.GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue);
        if (gathered.Depleted)
            Assert.IsType<InvalidTargetResult>(Assert.Single(rejections));

        //If both of the first two uses left the vein intact, keep gathering until it is depleted.
        for (int i = 0; i < 30 && ana.World.CurrentMap.GetInhabitantAt(position) is not null; i++)
        {
            GameClient next = mode is TimeMode.Continuous ? ana : GameTestHost.Current(clients);
            await ActAsync(mode, next, next == ana ? anaAction : boAction, clients);
        }
        Assert.Null(ana.World.CurrentMap.GetInhabitantAt(position));
        Assert.Null(bo.World.CurrentMap.GetInhabitantAt(position));

        await _game.AssertInSyncAsync(clients);
        StateJsonSerializer serializer = new StateJsonSerializer(DemoContent.TypeNames);
        WorldState saved = serializer.DeserializeWorldCompressed(serializer.SerializeWorldCompressed(await _game.Server.CaptureWorldAsync()));
        World loaded = World.RestoreState(saved, DemoContent.CreateProperties());
        Assert.Equal(bo.World.CurrentMap.GetInhabitantAt(position)?.Id, loaded.CurrentMap.GetInhabitantAt(position)?.Id);
        Assert.Equal(Tile.CavernWall, loaded.CurrentMap.GetTile(position));
        Assert.Equal(ana.Hero.GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue, loaded.Players[0].GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue);
        Assert.Equal(ana.Hero.GetItems().OfType<IronOre>().Count(), loaded.Players[0].GetItems().OfType<IronOre>().Count());
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task Gathering_RejectsAToolStolenAfterThePlayerChoseIt(TimeMode mode)
    {
        Point position = new Point(1, 2);
        _game = new GameTestHost(names => TestGames.CreateWorld(names, world =>
        {
            world.CurrentMap.AddInhabitant(new IronVein(Guid.NewGuid()), position);
            world.CurrentMap.SetTile(position.X, position.Y, Tile.CavernWall);
            world.Players[0].AddItem(new Pickaxe(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron));
            world.Players[1].AlterStat(CharacterStat.Stealing, 100, new EventBag());
            world.UpdateVisibility();
        }), timeMode: mode);

        GameClient[] clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        Guid nodeId = ana.World.CurrentMap.GetInhabitantAt(position).Id;
        Pickaxe tool = ana.Hero.GetItems().OfType<Pickaxe>().Single();
        GatherAction selected = new GatherAction(position, nodeId, tool.Id);
        List<ActionResult> rejections = new List<ActionResult>();
        ana.ActionRejected += (_, result) => rejections.Add(result);

        if (mode is TimeMode.TurnBased)
            await ActAsync(mode, ana, new PassAction(), clients);
        Item stolen = bo.World.Players[0].GetItems().Single(x => x.Id == tool.Id);
        await ActAsync(mode, bo, new StealItemsAction(new List<Item> { stolen }, bo.World.Players[0]), clients);
        Assert.Empty(ana.Hero.GetItems());
        await ActAsync(mode, ana, selected, clients);

        Assert.IsType<GatheringToolRequiredResult>(Assert.Single(rejections));
        Assert.Equal(nodeId, ana.World.CurrentMap.GetInhabitantAt(position).Id);
        Assert.Equal(100, bo.Hero.GetItems().OfType<Pickaxe>().Single().Condition.CurrentValue);
        Assert.Empty(ana.Hero.GetItems());
        await _game.AssertInSyncAsync(clients);
    }
}
