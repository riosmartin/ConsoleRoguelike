using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.Demo.Items.Instances.Jewelries;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Multiplayer.Client;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class ThreePlayerSkillAbilityTests
{
    [Fact]
    public async Task EquipmentPassivesAndCooldownsStayInSyncOverTcp()
    {
        await using GameTestHost host = new(names => TestGames.CreateWorld(names, world =>
        {
            var player = world.Players[1];
            player.AlterBaseSkill(CharacterSkill.RedMagic, 9, new EventBag());
            for (int i = 0; i < 2; i++)
            {
                Ring ring = (Ring)DemoContent.CreateItem(typeof(Ring));
                ring.AddCharacterMutator(new BonusSkillMutator(CharacterSkill.RedMagic, 6));
                player.AddItem(ring);
            }
        }), timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        GameClient guest = clients[1];
        var rings = guest.Hero.GetItems().OfType<Ring>().ToList();
        var red = new RedManaCapacityAbility();
        var affinity = new ArcaneAffinityAbility();
        var blue = new BlueManaCapacityAbility();
        var berry = new BerrycraftAbility();

        async Task Act(GameClient client, CharacterAction action)
        {
            Assert.True(await client.SubmitActionAsync(action));
            await host.SettleAsync(clients);
            await host.TickAsync(clients);
            await host.UntilAsync(() => !client.IsActionPending, clients);
            await host.AssertInSyncAsync(clients);
        }

        await Act(guest, new EquipItemAction(rings[0], BodyPart.LeftFinger));
        Assert.All(clients, client =>
        {
            PlayerCharacter player = client.World.Players[1];
            Assert.Equal(15, player.GetSkill(CharacterSkill.RedMagic));
            Assert.Equal(2, player.GetSkill(CharacterSkill.BlueMagic));
            Assert.Equal(20, player.GetResourceMaxValue(CharacterResource.RedMana));
            Assert.Equal(4, player.GetResourceMaxValue(CharacterResource.BlueMana));
            Assert.True(player.IsPassiveActive(red));
            Assert.True(player.IsPassiveActive(affinity));
            Assert.True(player.IsPassiveActive(blue));
        });

        int changes = host.Events[guest].OfType<PassiveAbilityChangedEvent>().Count();
        await Act(guest, new EquipItemAction(rings[1], BodyPart.LeftFinger));
        Assert.Equal(changes, host.Events[guest].OfType<PassiveAbilityChangedEvent>().Count());
        await Act(guest, new CastSelfTargetAbilityAction(berry));
        Assert.All(clients, client =>
        {
            Assert.True(client.World.Players[1].GetAbilityCooldown(berry, client.World.CurrentRound) > 0);
            Assert.Equal(0, client.World.Players[0].GetAbilityCooldown(berry, client.World.CurrentRound));
        });
        List<ActionResult> failures = new();
        guest.ActionRejected += (_, result) => failures.Add(result);
        await Act(guest, new CastSelfTargetAbilityAction(berry));
        Assert.Contains(failures, x => x is AbilityOnCooldownResult);

        await Act(guest, new UnequipItemAction(BodyPart.LeftFinger));
        Assert.All(clients, client =>
        {
            PlayerCharacter player = client.World.Players[1];
            Assert.Equal(9, player.GetSkill(CharacterSkill.RedMagic));
            Assert.Equal(0, player.GetSkill(CharacterSkill.BlueMagic));
            Assert.False(player.IsPassiveActive(red));
            Assert.False(player.IsPassiveActive(affinity));
            Assert.False(player.IsPassiveActive(blue));
        });
        while (guest.Hero.GetAbilityCooldown(berry, guest.World.CurrentRound) > 0)
            await host.TickAsync(clients);
        await Act(guest, new CastSelfTargetAbilityAction(berry));
    }

    [Fact]
    public async Task RestExpiresCooldownOnEveryReplica()
    {
        var berry = new BerrycraftAbility();
        await using GameTestHost host = new(names =>
        {
            World world = new WorldGenerator().Generate(names);
            Premises inn = world.CurrentMap.Premises.Single(x => x.AlwaysOpen);
            foreach (PlayerCharacter player in world.Players)
                world.CurrentMap.MoveInhabitant(player, inn.Interior.First(x => !world.CurrentMap.IsOccupied(x)));
            world.Players[2].StartAbilityCooldown(berry, world.CurrentRound);
            return world;
        }, timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();
        GameClient guest = clients[2];
        Assert.All(clients, client => Assert.Equal(5, client.World.Players[2].GetAbilityCooldown(berry, client.World.CurrentRound)));
        var keeper = guest.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Innkeeper>().Single();
        Assert.True(await guest.SubmitActionAsync(new ConsoleRoguelike.Demo.Characters.Actions.RestAction(keeper, 4)));
        await host.SettleAsync(clients);
        await host.TickAsync(clients);
        await host.UntilAsync(() => clients.All(x => x.World.TimeMode == TimeMode.TurnBased), clients);
        Assert.All(clients, client => Assert.Equal(0, client.World.Players[2].GetAbilityCooldown(berry, client.World.CurrentRound)));
        await host.AssertInSyncAsync(clients);
    }

    [Fact]
    public async Task TimedBuffsStealthAndFreeTentRestStayInSync()
    {
        await using GameTestHost host = new(names => TestGames.CreateWorld(names, world =>
        {
            world.CurrentMap.HasDaylight = true;
            world.CurrentMap.IsWilderness = true;
            world.CurrentMap.MoveInhabitant(world.Players[0], new Point(4, 4));
            world.CurrentMap.MoveInhabitant(world.Players[1], new Point(3, 4));
            world.CurrentMap.MoveInhabitant(world.Players[2], new Point(3, 6));
            world.Players[1].AlterBaseSkill(CharacterSkill.Athletics, 35, new EventBag());
            world.Players[2].AlterBaseSkill(CharacterSkill.Sneaking, 35, new EventBag());
            world.Players[0].AddItem(new Tent(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50)));
        }), timeMode: TimeMode.Continuous, useTcpGuests: true);
        GameClient[] clients = (await host.StartGameAsync("Host", "Guest One", "Guest Two")).ToArray();

        async Task Act(GameClient client, CharacterAction action)
        {
            Assert.True(await client.SubmitActionAsync(action));
            await host.SettleAsync(clients);
            await host.TickAsync(clients);
            await host.UntilAsync(() => !client.IsActionPending, clients);
            await host.AssertInSyncAsync(clients);
        }

        await Act(clients[0], new UseItemOnTileAction(clients[0].Hero.GetItems().OfType<Tent>().Single(), new Point(5, 5)));
        Assert.All(clients, client => Assert.Single(client.World.CurrentMap.Inhabitants.Values.Where(x => x.Object is DeployedTent)));
        await Act(clients[1], new WalkAction(new Point(1, 1)));
        await Act(clients[2], new WalkAction(new Point(1, 0)));
        await Act(clients[1], new CastSelfTargetAbilityAction(new EvasionAbility()));
        Assert.All(clients, client => Assert.NotNull(client.World.Players[1].GetBuff<EvasionBuff>()));
        await Act(clients[2], new CastSelfTargetAbilityAction(new StealthAbility()));
        Assert.All(clients, client => Assert.NotNull(client.World.Players[2].GetBuff<StealthBuff>()));
        await Act(clients[1], new CastSelfTargetAbilityAction(new AdrenalineRushAbility()));
        Assert.All(clients, client => Assert.Equal(25, client.World.Players[1].GetStat(CharacterStat.Resilience)));
        int[] gold = clients[0].World.Players.Select(x => x.Gold).ToArray();
        DeployedTent tent = clients[2].World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<DeployedTent>().Single();
        await Act(clients[2], new TentRestAction(tent, 4));
        Assert.All(clients, client =>
        {
            Assert.Equal(TimeMode.TurnBased, client.World.TimeMode);
            Assert.Null(client.World.Players[1].GetBuff<EvasionBuff>());
            Assert.Null(client.World.Players[1].GetBuff<AdrenalineRushBuff>());
            Assert.Equal(0, client.World.Players[1].GetStat(CharacterStat.Resilience));
            Assert.Equal(gold, client.World.Players.Select(x => x.Gold));
        });
    }
}