namespace ConsoleRoguelike.Multiplayer.Tests.Serialization;

public class GameTypeNamesTests
{
    [Fact]
    public void UniqueTypes_AreWrittenByTheirSimpleName()
    {
        GameTypeNames names = DemoContent.TypeNames;

        Assert.Equal("WalkAction", names.Shorten(typeof(WalkAction).FullName));
        Assert.Equal("Hero", names.Shorten(typeof(Hero).FullName));
        Assert.Equal(typeof(WalkAction).FullName, names.Expand("WalkAction"));
        Assert.Equal(typeof(Hero).FullName, names.Expand("Hero"));
    }

    [Fact]
    public void TypesWhoseNameIsRepeated_AreWrittenByTheirFullName()
    {
        GameTypeNames names = new GameTypeNames(DemoContent.Assembly, typeof(GameTypeNamesTests).Assembly);

        Assert.Equal(typeof(WalkAction).FullName, names.Shorten(typeof(WalkAction).FullName));
        Assert.Equal(typeof(Duplicates.WalkAction).FullName, names.Shorten(typeof(Duplicates.WalkAction).FullName));
        Assert.Throws<TypeLoadException>(() => names.Expand("WalkAction"));
    }

    [Fact]
    public void TypesOutsideTheGameAssemblies_AreWrittenByTheirFullName()
    {
        Assert.Equal(typeof(GameTypeNamesTests).FullName, DemoContent.TypeNames.Shorten(typeof(GameTypeNamesTests).FullName));
        Assert.Equal(typeof(GameTypeNamesTests).FullName, DemoContent.TypeNames.Expand(typeof(GameTypeNamesTests).FullName));
    }
}
