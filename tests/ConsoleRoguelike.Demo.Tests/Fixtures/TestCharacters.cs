namespace ConsoleRoguelike.Demo.Tests.Fixtures;

public static class TestCharacters
{
    public static Hero CreateHero(int maxHp = 100)
    {
        return new Hero(Guid.NewGuid(), "Hero", maxHp);
    }

    public static Citizen CreateCitizen(string name = "Citizen")
    {
        return new Citizen(Guid.NewGuid(), name);
    }
}
