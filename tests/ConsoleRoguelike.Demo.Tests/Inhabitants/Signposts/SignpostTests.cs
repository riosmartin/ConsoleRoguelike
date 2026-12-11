namespace ConsoleRoguelike.Demo.Tests.Inhabitants.Signposts;

public class SignpostTests
{
    private readonly Signpost _signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);

    [Fact]
    public void Constructor_AssignsIdAndMessage()
    {
        Guid id = Guid.NewGuid();

        Signpost signpost = new Signpost(id, SignpostMessage.RickardsArmory);

        Assert.Equal(id, signpost.Id);
        Assert.Equal(SignpostMessage.RickardsArmory, signpost.Message);
    }

    [Fact]
    public void Signpost_DoesNotBlockVisionNorAllowItemsBeneath()
    {
        Assert.False(_signpost.BlocksVision);
        Assert.False(_signpost.AllowsItemBeneath);
    }

    [Fact]
    public void Signpost_CannotBeAttacked()
    {
        World world = new TestWorldBuilder().WithInhabitant(_signpost, new Point(1, 1)).Build();
        Attack attack = new Attack(TestCharacters.CreateHero(), AttackType.Melee, DamageType.True, 999, 100, 0, null);

        AttackResult result = _signpost.ReceiveAttack(attack, world, new EventBag());

        Assert.False(_signpost.CanBeAttacked());
        Assert.Equal(AttackResult.Ignored, result);
        Assert.True(world.CurrentMap.InhabitantExists(_signpost));
    }

    [Theory]
    [InlineData(Resistance.Physical)]
    [InlineData(Resistance.Magical)]
    [InlineData(Resistance.Phantasmal)]
    public void GetResistance_IsAlwaysZero(Resistance resistance)
    {
        Assert.Equal(0, _signpost.GetResistance(resistance));
    }

    [Fact]
    public void AddingAnItemBeneathASignpost_Throws()
    {
        World world = new TestWorldBuilder().WithInhabitant(_signpost, new Point(1, 1)).Build();

        Assert.ThrowsAny<Exception>(() => world.CurrentMap.AddItem(new EmptyFlask(Guid.NewGuid(), new ItemCondition(1), new ItemQuality(1)), new Point(1, 1), new EventBag()));
    }
}
