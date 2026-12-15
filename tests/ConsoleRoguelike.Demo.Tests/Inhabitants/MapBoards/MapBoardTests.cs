namespace ConsoleRoguelike.Demo.Tests.Inhabitants.MapBoards;

public class MapBoardTests
{
    [Fact]
    public void MapBoard_IsLikeASignpost()
    {
        MapBoard board = new MapBoard(Guid.NewGuid());
        World world = new TestWorldBuilder().WithInhabitant(board, new Point(6, 5)).Build();

        Assert.False(board.CanBeAttacked());
        Assert.False(board.BlocksVision);
        Assert.False(board.AllowsItemBeneath);
        Assert.Equal(0, board.GetResistance(Resistance.Physical));
        Assert.Equal(AttackResult.Ignored, board.ReceiveAttack(new Attack(TestCharacters.CreateHero(), AttackType.Melee, DamageType.True, 5, 100, 0, null), world, new EventBag()));
        Assert.Equal(board.Id, CapturedStates.AssertRoundTrip(board).Id);
    }
}
