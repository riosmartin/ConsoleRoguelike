using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

public class StarterCharactersTests
{
    [Fact]
    public void DraftsSharePricesButHaveIndependentInventory()
    {
        var properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft first = StarterCharacters.CreateDraft(properties, 53, "First");
        CharacterDraft second = StarterCharacters.CreateDraft(properties, 53, "Second");

        Assert.Equal(first.InStock.Select(x => (x.Item.GetType(), x.Item.Enchantment?.GetType(), x.Price)),
                     second.InStock.Select(x => (x.Item.GetType(), x.Item.Enchantment?.GetType(), x.Price)));
        Assert.Equal(10, first.InStock.Count(x => x.Item.Enchantment?.Rarity == ItemRarity.Uncommon));
        Assert.Equal(3, first.InStock.Count(x => x.Item.Enchantment?.Rarity == ItemRarity.Rare));
        Assert.All(first.InStock, x =>
        {
            Assert.Equal(100, x.Item.Condition.CurrentValue);
            Assert.Equal(50, x.Item.Quality.CurrentValue);
            Assert.Equal(x.Item.Value, x.Price);
            if (x.Item is MadeOfMaterial material)
                Assert.Equal(Material.Wood, material.Material);
            if (x.Item is MadeOfFabric fabric)
                Assert.Equal(Fabric.Cloth, fabric.Fabric);
        });

        StarterOffer unit = first.InStock.First(x => x.Price < CharacterDraft.StartingGold);
        Assert.True(first.TryAlterSkill(CharacterSkill.Persuasion, 30));
        Assert.False(first.TryTrade(new[] { unit.Id, unit.Id }, true));
        Assert.True(first.TryTrade(new[] { unit.Id }, true));
        Assert.Equal(CharacterDraft.StartingGold - unit.Price, first.Hero.Gold);
        Assert.Same(unit.Item, Assert.Single(first.Hero.GetItems()));
        Assert.Empty(second.Hero.GetItems());
        Assert.True(first.TryTrade(new[] { unit.Id }, false));
        Assert.Equal(CharacterDraft.StartingGold, first.Hero.Gold);
    }

    [Fact]
    public void Draft_ReplaysTheFinalAllocation_AndFillsResources()
    {
        var properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 10, "Tester");
        Assert.True(draft.TryAlterAttribute(CharacterAttribute.Vitality, 10));
        Assert.False(draft.TryAlterAttribute(CharacterAttribute.Agility, 1));
        Assert.True(draft.TryAlterAttribute(CharacterAttribute.Vitality, -3));
        Assert.True(draft.TryAlterSkill(CharacterSkill.RedMagic, 15));
        Assert.True(draft.TryAlterSkill(CharacterSkill.RedMagic, -2));

        CharacterDraft replay = StarterCharacters.CreateDraft(properties, 10, "Different default");
        Assert.True(replay.TryApplyBuild(draft.CaptureBuild()));
        PlayerCharacter hero = replay.Finish();
        Assert.Equal(7, hero.GetAttribute(CharacterAttribute.Vitality));
        Assert.Equal(13, hero.GetSkill(CharacterSkill.RedMagic));
        Assert.Equal(107, hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(13, hero.GetResourceCurrentValue(CharacterResource.RedMana));
    }
}
