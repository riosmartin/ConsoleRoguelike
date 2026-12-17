using ConsoleRoguelike.GameRules.Engine.Time;
using System.Reflection;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

public class TimeSystemsTests
{
    public static TheoryData<TimeMode> Modes
    {
        get
        {
            TheoryData<TimeMode> data = new TheoryData<TimeMode>();
            foreach (TimeMode mode in Enum.GetValues<TimeMode>())
            {
                data.Add(mode);
            }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Get_EveryMode_HasItsOwnSystem(TimeMode mode)
    {
        Assert.Equal(mode, TimeSystems.Get(mode).Mode);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Get_TheSystems_KeepNoState(TimeMode mode)
    {
        //One instance is shared by the server's world and every client's copy.
        Assert.Empty(TimeSystems.Get(mode).GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
    }

    [Fact]
    public void NewWorld_IsTurnBased()
    {
        Assert.Equal(TimeMode.TurnBased, new TestWorldBuilder().Build().TimeMode);
    }
}
