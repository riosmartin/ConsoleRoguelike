using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Multiplayer.Client;
using ConsoleRoguelike.Multiplayer.Messages;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

/// <summary>
/// Crafting, reading and expiring through a <see cref="Multiplayer.Server.GameServer"/>, in both time modes: every client's world
/// stays the server's, and saves keep it.
/// </summary>
public class GameServerCraftingTests : IAsyncDisposable
{
    private GameTestHost _game;

    public ValueTask DisposeAsync()
    {
        return _game?.DisposeAsync() ?? ValueTask.CompletedTask;
    }

    private async Task<List<GameClient>> StartAsync(TimeMode mode, Action<World> customize)
    {
        _game = new GameTestHost(names => TestGames.CreateWorld(names, customize), timeMode: mode);
        return await _game.StartGameAsync("Ana", "Bo");
    }

    private async Task ActAsync(TimeMode mode, GameClient client, CharacterAction action, GameClient[] everyone)
    {
        Assert.True(await client.SubmitActionAsync(action));
        if (mode is TimeMode.Continuous)
        {
            //What is sent too soon after the previous action waits a little.
            await Task.Delay(80);
            _game.Update(everyone);
            await _game.TickAsync(everyone);
        }
        else
        {
            await _game.UntilAsync(() => !client.IsActionPending, everyone);
        }
        await _game.SettleAsync(everyone);
    }

    private static T Give<T>(Humanoid owner) where T : Item
    {
        T item = (T)Activator.CreateInstance(typeof(T), Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));
        owner.AddItem(item);
        return item;
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task Crafting_EveryoneHasTheSameSignedProduct(TimeMode mode)
    {
        List<GameClient> clients = await StartAsync(mode, world =>
        {
            Give<RawMeat>(world.Players[0]);
            Give<Torch>(world.Players[0]);
        });
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await ActAsync(mode, ana, new CraftAction(new CookedMeatRecipe(), ana.Hero.GetItems().Where(x => x is RawMeat).ToList()), clients.ToArray());

        await _game.AssertInSyncAsync(clients.ToArray());
        List<Item> items = bo.World.Players[0].GetItems();
        Assert.Equal("Ana", Assert.Single(items.OfType<CookedMeat>()).CrafterName);
        Assert.Empty(items.OfType<RawMeat>());
        Assert.Equal(90, Assert.Single(items.OfType<Torch>()).Condition.CurrentValue);
        Assert.Single(_game.Events[bo].OfType<CharacterCraftedItemsEvent>());
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task Reading_EveryoneKnowsWhoLearned_AndSavesKeepIt(TimeMode mode)
    {
        List<GameClient> clients = await StartAsync(mode, world => Give<MeatStewRecipeItem>(world.Players[0]));
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        await ActAsync(mode, ana, new UseItemOnSelfAction(ana.Hero.GetItems().OfType<MeatStewRecipeItem>().Single()), clients.ToArray());

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.True(bo.World.Players[0].KnowsRecipe(new MeatStewRecipe()));
        Assert.False(bo.World.Players[1].KnowsRecipe(new MeatStewRecipe()));

        StateJsonSerializer serializer = new StateJsonSerializer(DemoContent.TypeNames);
        WorldState saved = serializer.DeserializeWorldCompressed(serializer.SerializeWorldCompressed(await _game.Server.CaptureWorldAsync()));
        World loaded = World.RestoreState(saved, DemoContent.CreateProperties());
        Assert.True(loaded.Players[0].HasLearnedRecipe(new MeatStewRecipe()));
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task AStolenIngredient_IsntCrafted(TimeMode mode)
    {
        List<GameClient> clients = await StartAsync(mode, world =>
        {
            //As if Bo stole the meat after Ana chose it: the action carries an item that Ana doesn't have.
            Give<Torch>(world.Players[0]);
            Give<RawMeat>(world.Players[1]);
        });
        GameClient ana = clients[0];
        List<Item> bosMeat = ana.World.Players[1].GetItems().Where(x => x is RawMeat).ToList();

        Assert.True(await ana.SubmitActionAsync(new CraftAction(new CookedMeatRecipe(), bosMeat)));
        if (mode is TimeMode.Continuous)
            await _game.TickAsync(clients.ToArray());
        else
            await _game.UntilAsync(() => !ana.IsActionPending, clients.ToArray());

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.Empty(ana.Hero.GetItems().OfType<CookedMeat>());
        Assert.Single(ana.World.Players[1].GetItems().OfType<RawMeat>());
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task ACampfire_LitAndPutOut_IsTheSameForEveryone(TimeMode mode)
    {
        List<GameClient> clients = await StartAsync(mode, world => Give<CampfireKit>(world.Players[0]));
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        Point south = new Point(1, 2);

        await ActAsync(mode, ana, new UseItemOnTileAction(ana.Hero.GetItems().OfType<CampfireKit>().Single(), south), clients.ToArray());
        await _game.AssertInSyncAsync(clients.ToArray());
        Campfire campfire = Assert.IsType<Campfire>(bo.World.CurrentMap.GetInhabitantAt(south));

        if (mode is TimeMode.TurnBased)
            await ActAsync(mode, bo, new PassAction(), clients.ToArray());
        await ActAsync(mode, ana, new MeleeAttackAction(south, ana.World.CurrentMap.GetInhabitantAt(south)), clients.ToArray());

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.False(bo.World.CurrentMap.InhabitantExists(campfire));
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task ACampfire_ExpiresForEveryone(TimeMode mode)
    {
        List<GameClient> clients = await StartAsync(mode, world => world.CurrentMap.AddInhabitant(new Campfire(Guid.NewGuid(), 2), new Point(6, 6)));
        GameClient ana = clients[0];
        GameClient bo = clients[1];

        while (ana.World.CurrentRound < 2)
        {
            GameClient acting = mode is TimeMode.Continuous ? ana : GameTestHost.Current(clients);
            await ActAsync(mode, acting, new PassAction(), clients.ToArray());
        }

        await _game.AssertInSyncAsync(clients.ToArray());
        Assert.Null(bo.World.CurrentMap.GetInhabitantAt(new Point(6, 6)));
        Assert.Single(_game.Events[bo].OfType<InhabitantExpiredEvent>());
    }
}
