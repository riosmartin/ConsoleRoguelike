namespace ConsoleRoguelike.Demo.Tests.Characters.Blueprints;

/// <summary>
/// Covers the Demo humanoid blueprints. Their starting items are random, so each test creates many humanoids
/// and checks what must always hold.
/// </summary>
public class HumanoidBlueprintsTests
{
    private const int Iterations = 60;

    private readonly World _world = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build();

    private static int CountOf<T>(Humanoid humanoid)
    {
        return humanoid.GetItems().Count(x => x is T);
    }

    [Fact]
    public void Blueprints_CreateTheirHumanoidType()
    {
        Assert.Equal(typeof(Bandit), new BanditBlueprint().HumanoidType);
        Assert.Equal(typeof(Citizen), new CitizenBlueprint().HumanoidType);
        Assert.Equal(typeof(Blacksmith), new BlacksmithBlueprint().HumanoidType);
        Assert.Equal(typeof(Guard), new GuardBlueprint().HumanoidType);
    }

    [Fact]
    public void BanditBlueprint_Create_ArmsTheBandit()
    {
        for (int i = 0; i < Iterations; i++)
        {
            Guid id = Guid.NewGuid();

            Bandit bandit = Assert.IsType<Bandit>(new BanditBlueprint().Create(id, "Bandit", _world));

            Assert.Equal(id, bandit.Id);
            Assert.Equal("Bandit", bandit.Name);
            Item weapon = Assert.Single(bandit.GetItems(), x => x is BaseMeleeWeapon);
            Assert.Same(weapon, bandit.GetEquipment(BodyPart.MainHand));
            Assert.InRange(CountOf<Apple>(bandit), 2, 6);
            Assert.InRange(bandit.Gold, 1, 50);
            Assert.DoesNotContain(bandit.GetItems(), x => x is GoldPouch);
            Assert.All(bandit.GetItems().OfType<BaseLightArmor>(), x => Assert.Same(x, bandit.GetEquipment(x.BodyParts[0])));
        }
    }

    [Fact]
    public void CitizenBlueprint_Create_DoesNotThrowAndGivesAMaterialWeapon()
    {
        for (int i = 0; i < Iterations; i++)
        {
            Citizen citizen = Assert.IsType<Citizen>(new CitizenBlueprint().Create(Guid.NewGuid(), "Citizen", _world));

            BaseMeleeWeapon weapon = Assert.IsAssignableFrom<BaseMeleeWeapon>(Assert.Single(citizen.GetItems(), x => x is BaseMeleeWeapon));
            Assert.Contains(weapon.Material, Enum.GetValues<Material>());
            Assert.Same(weapon, citizen.GetEquipment(BodyPart.MainHand));
            Assert.InRange(CountOf<Vest>(citizen), 0, 1);
            Assert.InRange(CountOf<Apple>(citizen), 2, 6);
            Assert.InRange(citizen.Gold, 25, 100);
        }
    }

    [Fact]
    public void CitizenBlueprint_Create_SometimesGivesAVestOfAFabric()
    {
        Vest vest = null;

        for (int i = 0; i < 200 && vest is null; i++)
        {
            Citizen citizen = (Citizen)new CitizenBlueprint().Create(Guid.NewGuid(), "Citizen", _world);
            vest = citizen.GetItems().OfType<Vest>().SingleOrDefault();
        }

        Assert.NotNull(vest);
        Assert.Contains(vest.Fabric, Enum.GetValues<Fabric>());
        Assert.InRange(vest.Condition.CurrentValue, 25, 75);
    }

    [Fact]
    public void GuardBlueprint_Create_ArmsTheGuardWithIron()
    {
        for (int i = 0; i < Iterations; i++)
        {
            Guard guard = Assert.IsType<Guard>(new GuardBlueprint().Create(Guid.NewGuid(), "Guard", _world));

            LongSword sword = Assert.IsType<LongSword>(guard.GetEquipment(BodyPart.MainHand));
            Assert.InRange(sword.GetMeleeDamage(guard), 60, 80);
            Assert.Equal(70, guard.GetMeleeAttacksCost());
            Assert.IsType<Platemail>(guard.GetEquipment(BodyPart.Chest));
            Assert.All(guard.GetItems().OfType<MadeOfMaterial>(), x => Assert.Equal(Material.Iron, x.Material));
            Assert.All(guard.GetItems().OfType<BaseHeavyArmor>(), x => Assert.Same(x, guard.GetEquipment(x.BodyParts[0])));
            Assert.InRange(CountOf<Apple>(guard), 1, 3);
            Assert.InRange(guard.Gold, 10, 50);
        }
    }

    [Fact]
    public void BlacksmithBlueprint_Create_EquipsTheBlacksmith()
    {
        for (int i = 0; i < Iterations; i++)
        {
            Blacksmith blacksmith = Assert.IsType<Blacksmith>(new BlacksmithBlueprint().Create(Guid.NewGuid(), "Rickard", _world));

            Assert.IsType<BlacksmithConversation>(blacksmith.Conversation);
            Assert.IsAssignableFrom<BaseMeleeWeapon>(blacksmith.GetEquipment(BodyPart.MainHand));
            Assert.IsType<Platemail>(blacksmith.GetEquipment(BodyPart.Chest));
            Assert.IsType<Ring>(blacksmith.GetEquipment(BodyPart.LeftFinger));
            Assert.IsType<Necklace>(blacksmith.GetEquipment(BodyPart.Neck));
            Assert.InRange(CountOf<Apple>(blacksmith), 2, 6);
            Assert.InRange(blacksmith.Gold, 25, 100);
        }
    }
}
