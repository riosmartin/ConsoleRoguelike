using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Multiplayer.Client;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class GameServerRangedAttackTests : IAsyncDisposable
{
    private GameTestHost _game;

    public ValueTask DisposeAsync() => _game?.DisposeAsync() ?? ValueTask.CompletedTask;

    private async Task ActAsync(TimeMode mode, GameClient client, CharacterAction action, GameClient[] everyone)
    {
        Assert.True(await client.SubmitActionAsync(action));
        if (mode is TimeMode.Continuous)
        {
            await Task.Delay(80);
            _game.Update(everyone);
            await _game.TickAsync(everyone);
        }
        else
            await _game.UntilAsync(() => !client.IsActionPending, everyone);

        await _game.SettleAsync(everyone);
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public async Task RangedAttack_AmmoCriticalDamageAndRejectionsAreSynced(TimeMode mode)
    {
        _game = new GameTestHost(names => TestGames.CreateWorld(names, world =>
        {
            PlayerCharacter hero = world.Players[0];
            EventBag events = new EventBag();
            ShortBow bow = new ShortBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Bronze);
            hero.AddItem(bow);
            hero.EquipItem(bow, BodyPart.MainHand, events);
            hero.AlterStat(CharacterStat.RangedHit, 100, events);
            hero.AlterStat(CharacterStat.RangedCrit, 100, events);
            world.Players[1].AlterStat(CharacterStat.BleedingResistance, 100, events);
            hero.AddItem(new Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
            hero.AddItem(new Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        }), timeMode: mode);

        GameClient[] clients = (await _game.StartGameAsync("Ana", "Bo")).ToArray();
        GameClient ana = clients[0];
        GameClient bo = clients[1];
        List<ActionResult> rejections = new List<ActionResult>();
        ana.ActionRejected += (_, result) => rejections.Add(result);
        Point position = ana.World.CurrentMap.GetInhabitantPosition(ana.World.Players[1]);
        RangedAttackAction first = new RangedAttackAction(position, ana.World.Players[1]);
        await ActAsync(mode, ana, first, clients);
        RangedAttackEvent shot = Assert.Single(_game.Events[bo].OfType<RangedAttackEvent>());
        RangedProjectileEvent flight = Assert.Single(_game.Events[bo].OfType<RangedProjectileEvent>());
        Assert.Equal(position, flight.Path.Last());
        Assert.Equal(flight.Path, Assert.Single(_game.Events[ana].OfType<RangedProjectileEvent>()).Path);
        Assert.True(flight.ReachesTarget);
        Assert.True(shot.AttackResult.IsCritical);
        Assert.Equal(48, shot.AttackResult.DamageDealt);
        Assert.Equal(TimeMode.TurnBased, ana.World.TimeMode);
        mode = TimeMode.TurnBased;
        Assert.Single(bo.World.Players[0].GetItems().OfType<Arrow>());
        Assert.Equal(52, bo.Hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(16, SkillExperience.CurrentXp(ana.Hero.GetBaseSkill(CharacterSkill.Bows)));
        Assert.Equal(16, SkillExperience.CurrentXp(bo.World.Players[0].GetBaseSkill(CharacterSkill.Bows)));
        Assert.Equal(0, SkillExperience.CurrentXp(bo.Hero.GetBaseSkill(CharacterSkill.Athletics)));
        await _game.AssertInSyncAsync(clients);

        StateJsonSerializer serializer = new StateJsonSerializer(DemoContent.TypeNames);
        WorldState saved = serializer.DeserializeWorldCompressed(serializer.SerializeWorldCompressed(await _game.Server.CaptureWorldAsync()));
        World loaded = World.RestoreState(saved, DemoContent.CreateProperties());
        Assert.Single(loaded.Players[0].GetItems().OfType<Arrow>());
        Assert.Equal(ana.Hero.GetBaseSkill(CharacterSkill.Bows), loaded.Players[0].GetBaseSkill(CharacterSkill.Bows));
        float perception = loaded.Players[0].GetBaseSkill(CharacterSkill.Perception);
        loaded.UpdatePlayerDiscoveries(new EventBag());
        Assert.Equal(perception, loaded.Players[0].GetBaseSkill(CharacterSkill.Perception));

        if (bo.Hero.GetBuff<ConsoleRoguelike.GameRules.Characters.Buffs.HamstringBuff>() != null)
        {
            await ActAsync(mode, bo, new PassAction(), clients);
            await ActAsync(mode, ana, new PassAction(), clients);
        }
        await ActAsync(mode, bo, new WalkAction(new Point(0, 1)), clients);
        await ActAsync(mode, ana, first, clients);
        Assert.IsType<InvalidTargetResult>(Assert.Single(rejections));
        Assert.Single(ana.Hero.GetItems().OfType<Arrow>());
        Assert.Equal(16, SkillExperience.CurrentXp(ana.Hero.GetBaseSkill(CharacterSkill.Bows)));

        Point moved = ana.World.CurrentMap.GetInhabitantPosition(ana.World.Players[1]);
        RangedAttackAction second = new RangedAttackAction(moved, ana.World.Players[1]);
        await ActAsync(mode, ana, second, clients);
        Assert.Empty(bo.World.Players[0].GetItems().OfType<Arrow>());
        Assert.Equal(4, bo.Hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(32, SkillExperience.CurrentXp(ana.Hero.GetBaseSkill(CharacterSkill.Bows)));
        if (mode is TimeMode.TurnBased)
            await ActAsync(mode, bo, new PassAction(), clients);
        await ActAsync(mode, ana, second, clients);
        Assert.IsType<NotEnoughAmmoResult>(rejections.Last());
        Assert.Equal(2, _game.Events[bo].OfType<RangedAttackEvent>().Count());
        await _game.AssertInSyncAsync(clients);
    }
}

