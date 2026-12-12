namespace ConsoleRoguelike.Multiplayer.Tests;

public class NetworkIdsTests
{
    [Fact]
    public void Assign_GivesConsecutiveIdsAndKeepsThem()
    {
        NetworkIds ids = new NetworkIds();
        Guid first = Guid.NewGuid();
        Guid second = Guid.NewGuid();

        Assert.Equal(0, ids.Assign(first));
        Assert.Equal(1, ids.Assign(second));
        Assert.Equal(0, ids.Assign(first));
        Assert.Equal(2, ids.Count);
        Assert.Equal(1, ids.GetId(second));
        Assert.Equal(second, ids.GetGuid(1));
        Assert.True(ids.Contains(first));
    }

    [Fact]
    public void UnknownIds_Throw()
    {
        NetworkIds ids = new NetworkIds();

        Assert.Throws<KeyNotFoundException>(() => ids.GetId(Guid.NewGuid()));
        Assert.Throws<KeyNotFoundException>(() => ids.GetGuid(0));
        Assert.Throws<KeyNotFoundException>(() => ids.GetGuid(-1));
    }

    [Fact]
    public void FromState_NumbersTheMapsAndThenTheEntitiesInTheirOrder()
    {
        WorldState state = new MessageTestWorld().World.CaptureState();

        NetworkIds ids = NetworkIds.FromState(state);

        Assert.Equal(state.Maps.Count + state.Entities.Count, ids.Count);
        Assert.Equal(0, ids.GetId(state.Maps[0].Id));
        Assert.Equal(state.Maps.Count, ids.GetId(state.Entities[0].Id));
        Assert.Equal(state.Entities.Last().Id, ids.GetGuid(ids.Count - 1));
    }
}
