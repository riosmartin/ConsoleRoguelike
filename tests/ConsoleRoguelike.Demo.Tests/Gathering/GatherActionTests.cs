using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Tests.Gathering;

public class GatherActionTests
{
    private readonly Hero _hero = TestCharacters.CreateHero();
    private readonly Point _origin = new Point(2, 2);
    private readonly Point _target = new Point(3, 2);

    private World CreateWorld(ResourceNode node, Tile tile = Tile.ForestFloor)
    {
        return new TestWorldBuilder().WithInhabitant(_hero, _origin).WithInhabitant(node, _target).WithTile(_target, tile).Build();
    }

    [Theory]
    [InlineData(typeof(Tree), typeof(HandAxe), typeof(WoodLog), 1)]
    [InlineData(typeof(Tree), typeof(ShortSword), typeof(WoodLog), 5)]
    [InlineData(typeof(Tree), typeof(Pugio), typeof(WoodLog), 5)]
    [InlineData(typeof(CopperVein), typeof(Pickaxe), typeof(CopperOre), 1)]
    [InlineData(typeof(TinVein), typeof(Pickaxe), typeof(TinOre), 1)]
    [InlineData(typeof(CoalVein), typeof(Pickaxe), typeof(Coal), 1)]
    [InlineData(typeof(IronVein), typeof(Pickaxe), typeof(IronOre), 1)]
    [InlineData(typeof(SmallFishingSpot), typeof(FishingRod), typeof(SmallFish), 1)]
    [InlineData(typeof(BigFishingSpot), typeof(FishingRod), typeof(BigFish), 1)]
    public void Gather_GivesTheResourceAndWearsTheChosenTool(Type nodeType, Type toolType, Type productType, int cost)
    {
        ResourceNode node = (ResourceNode)Activator.CreateInstance(nodeType, Guid.NewGuid());
        GatheringTool tool = (GatheringTool)Activator.CreateInstance(toolType, Guid.NewGuid(), new ItemCondition(cost), new ItemQuality(50), Material.Iron);
        World world = CreateWorld(node);
        _hero.AddItem(tool);
        GatherAction action = new GatherAction(_target, node.Id, tool.Id);
        Assert.True(action.ConsumesTurn);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));

        EventBag events = new EventBag();
        action.Perform(_hero, world, events);

        Item resource = Assert.Single(_hero.GetItems(), x => x != tool);
        Assert.IsType(productType, resource);
        Assert.Equal(100, resource.Condition.CurrentValue);
        Assert.InRange(resource.Quality.CurrentValue, GatheringRules.GetQuality(tool, -5), GatheringRules.GetQuality(tool, 5));
        Assert.Equal(0, tool.Condition.CurrentValue);
        CharacterGatheredResourceEvent evt = Assert.Single(events.Events.OfType<CharacterGatheredResourceEvent>());
        Assert.Equal(evt.Depleted, !world.CurrentMap.InhabitantExists(node));
        Assert.IsNotType<SuccessfulActionResult>(action.Validate(_hero, world));
    }

    [Fact]
    public void Selection_PrefersUsableAxesAndFallsBackToSwordsAndDaggers()
    {
        Tree tree = new Tree(Guid.NewGuid());
        HandAxe axe = new HandAxe(Guid.NewGuid(), new ItemCondition(1), new ItemQuality(1), Material.Bronze);
        ShortSword sword = new ShortSword(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100), Material.Steel);
        _hero.AddItem(sword);
        _hero.AddItem(axe);
        Assert.Same(axe, GatheringRules.SelectTool(_hero, tree));
        Assert.Equal(30, GatheringRules.GetQuality(axe, -5));
        Assert.InRange(GatheringRules.GetQuality(sword, 5), 1, 25);
        axe.AlterCondition(-1, new EventBag());
        Assert.Same(sword, GatheringRules.SelectTool(_hero, tree));
    }

    [Fact]
    public void Gather_RejectsMissingWrongOrWornToolAndStaleNode()
    {
        Tree tree = new Tree(Guid.NewGuid());
        World world = CreateWorld(tree);
        Pickaxe pickaxe = new Pickaxe(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
        ShortSword worn = new ShortSword(Guid.NewGuid(), new ItemCondition(4), new ItemQuality(50), Material.Iron);
        _hero.AddItem(pickaxe);
        _hero.AddItem(worn);
        Assert.IsType<GatheringToolRequiredResult>(new GatherAction(_target, tree.Id, Guid.Empty).Validate(_hero, world));
        Assert.IsType<GatheringToolRequiredResult>(new GatherAction(_target, tree.Id, pickaxe.Id).Validate(_hero, world));
        Assert.IsType<NotEnoughConditionResult>(new GatherAction(_target, tree.Id, worn.Id).Validate(_hero, world));
        Assert.IsType<OutOfRangeResult>(new GatherAction(_target + new Point(0, 1), tree.Id, worn.Id).Validate(_hero, world));
        _hero.RemoveItem(worn);
        Assert.IsType<GatheringToolRequiredResult>(new GatherAction(_target, tree.Id, worn.Id).Validate(_hero, world));
        world.CurrentMap.RemoveInhabitant(tree);
        Assert.IsType<InvalidTargetResult>(new GatherAction(_target, tree.Id, worn.Id).Validate(_hero, world));
        Assert.Equal(4, worn.Condition.CurrentValue);
    }

    [Fact]
    public void Gather_DepletesApproximatelyHalfTheNodesAndNeverChangesTheTerrain()
    {
        CopperVein first = new CopperVein(Guid.NewGuid());
        World world = CreateWorld(first, Tile.CavernWall);
        int depleted = 0;
        ResourceNode node = first;
        Pickaxe tool = new Pickaxe(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
        _hero.AddItem(tool);
        for (int i = 0; i < 100; i++)
        {
            GatherAction action = new GatherAction(_target, node.Id, tool.Id);
            EventBag events = new EventBag();
            Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, world));
            action.Perform(_hero, world, events);
            if (Assert.Single(events.Events.OfType<CharacterGatheredResourceEvent>()).Depleted)
            {
                depleted++;
                Assert.Null(world.CurrentMap.GetInhabitantAt(_target));
                node = new CopperVein(Guid.NewGuid());
                world.CurrentMap.AddInhabitant(node, _target);
            }
            Assert.Equal(Tile.CavernWall, world.CurrentMap.GetTile(_target));
        }

        Assert.InRange(depleted, 25, 75);
        Assert.Equal(100, _hero.GetItems().OfType<CopperOre>().Count());
        Assert.Equal(0, tool.Condition.CurrentValue);
    }

    [Fact]
    public void NodesAndTools_RoundTrip()
    {
        Tree tree = CapturedStates.AssertRoundTrip(new Tree(Guid.NewGuid()));
        Assert.False(tree.CanBeAttacked());
        Assert.True(tree.BlocksVision);
        Pickaxe pickaxe = CapturedStates.AssertRoundTrip(new Pickaxe(Guid.NewGuid(), new ItemCondition(17), new ItemQuality(80), Material.Steel));
        Assert.Equal(Material.Steel, pickaxe.Material);
        Assert.Equal(17, pickaxe.Condition.CurrentValue);
    }
}
