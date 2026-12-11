namespace ConsoleRoguelike.Demo.Tests.Fixtures;

public static class TestCharacters
{
    public static Hero CreateHero(int maxHp = 100, int maxSp = 100)
    {
        return new Hero(Guid.NewGuid(), "Hero", maxHp, maxSp);
    }

    public static Citizen CreateCitizen(string name = "Citizen")
    {
        return new Citizen(Guid.NewGuid(), name);
    }
}
