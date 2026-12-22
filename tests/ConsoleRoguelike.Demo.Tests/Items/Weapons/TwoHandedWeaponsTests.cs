namespace ConsoleRoguelike.Demo.Tests.Items.Weapons;

public class TwoHandedWeaponsTests
{
    private static readonly string[] TwoHanded =
    {
        "Claymore", "GreatSword", "GreatHammer", "GreatFlail", "Labrys", "LochaberAxe",
        "ShortBow", "LongBow", "RecurveBow", "CompoundBow", "CrabBow",
        "Arbalest", "LeverCrossbow", "LightCrossbow", "WindlassCrossbow",
        "RedStaff", "BlueStaff", "GreenStaff", "BlackStaff", "PrismaticStaff",
    };

    private static List<Equipment> AllEquipment()
    {
        return DemoItems.ConcreteTypes().Where(x => x.IsAssignableTo(typeof(Equipment))).Select(x => (Equipment)DemoItems.Create(x)).ToList();
    }

    [Fact]
    public void IsTwoHanded_OnlyTheGreatWeaponsBowsStavesAndCrossbowsButTheHandOne()
    {
        IEnumerable<string> actual = AllEquipment().Where(x => x.IsTwoHanded).Select(x => x.GetType().Name);

        Assert.Equal(TwoHanded.OrderBy(x => x), actual.OrderBy(x => x));
    }

    [Fact]
    public void TwoHandedWeapons_AreOnlyEquippedInTheMainHand()
    {
        Assert.All(AllEquipment().Where(x => x.IsTwoHanded), x => Assert.Equal(new[] { BodyPart.MainHand }, x.BodyParts));
    }

    [Fact]
    public void OtherMeleeWeapons_FitInEitherHand()
    {
        Assert.All(AllEquipment().Where(x => x is MeleeWeapon && !x.IsTwoHanded), x => Assert.Equal(new[] { BodyPart.MainHand, BodyPart.OffHand }, x.BodyParts));
    }

    [Fact]
    public void Claymore_AttacksOnce()
    {
        Hero hero = TestCharacters.CreateHero();
        hero.EquipItem(DemoItems.Create(typeof(Claymore)), BodyPart.MainHand, new EventBag());

        Assert.Single(hero.GetMeleeAttacks(TestCharacters.CreateHero()));
    }
}
