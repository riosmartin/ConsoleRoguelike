using ConsoleRoguelike.Application.Screens.Creation;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Creation;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens;

[Collection(SadConsoleCollection.Name)]
public class CharacterCreationScreenTests
{
    [Theory]
    [InlineData("STATS", false)]
    [InlineData("BUY STARTER EQUIPMENT", true)]
    public void MouseWheel_ScrollsTheHoveredTable(string title, bool equipment)
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 5, "Tester");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        if (equipment)
        {
            screen.ProcessKeyboard(KeyboardInput.Press(Keys.E));
            screen.ProcessKeyboard(KeyboardInput.Press(Keys.E));
        }
        MarginContainer table = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<MarginContainer>()
            .Single(x => x.Title == title);
        IScreenSurface contents = ListSurfaces.Contents(table);
        string FirstRow() => contents.Surface.GetString(0, 0, contents.Surface.Width);
        string initial = FirstRow();

        MouseInput.Scroll(screen, contents, new Point(4, 1), -120);
        Assert.NotEqual(initial, FirstRow());

        MouseInput.Scroll(screen, ListSurfaces.Selector(table), new Point(0, 1), 120);
        Assert.Equal(initial, FirstRow());
    }

    [Fact]
    public void Keyboard_MovesBetweenTabs_AndTypesTabKeysInTheName()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 5, "A");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        CharacterBuild result = null;
        screen.Submitted += build => result = build;
        void Press(Keys key) => screen.ProcessKeyboard(KeyboardInput.Press(key));

        Press(Keys.Right);
        Press(Keys.E);
        Press(Keys.D);
        Press(Keys.Q);
        Assert.Contains("Attribute points remaining   9/10", ScreenText.All(screen));
        Press(Keys.E);
        Assert.Contains("Skill points remaining   29/30", ScreenText.All(screen));
        Press(Keys.E);
        Press(Keys.E);
        Press(Keys.Tab);
        Press(Keys.Tab);
        Press(Keys.Q);
        Press(Keys.E);
        Press(Keys.Enter);
        Press(Keys.Enter);

        Assert.Equal("Aqe", result.Name, ignoreCase: true);
        Assert.Single(result.Attributes);
        Assert.Single(result.Skills);
    }

    [Fact]
    public void Overview_FitsAttributesAndResources_AndSelectsOnlyOneTableAtATime()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 5, "OnlyOnCreateTab");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        IEnumerable<MarginContainer> tables = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<MarginContainer>();
        MarginContainer attributes = tables.Single(x => x.Title == "ATTRIBUTES");
        MarginContainer resources = tables.Single(x => x.Title == "RESOURCES");
        MarginContainer stats = tables.Single(x => x.Title == "STATS");
        void Press(Keys key) => screen.ProcessKeyboard(KeyboardInput.Press(key));

        Assert.DoesNotContain("OnlyOnCreateTab", ScreenText.All(screen));
        Assert.Equal(resources.ContainedScreen.Height, attributes.ContainedScreen.Height);
        Assert.Equal(Enum.GetValues<CharacterResource>().Length + 3, resources.ContainedScreen.Height);
        Assert.Equal(resources.AbsoluteArea.MaxExtentY + 1, stats.AbsoluteArea.Y);
        static byte HighlightAt(MarginContainer table, int row) => ListSurfaces.Contents(table).Surface.GetBackground(2, row).R;
        byte selected = HighlightAt(attributes, 0);
        byte unselected = HighlightAt(resources, 0);
        Assert.NotEqual(unselected, selected);

        ListSurfaces.ClickRow(resources, 0);
        Assert.Equal(unselected, HighlightAt(attributes, 0));
        Assert.Equal(selected, HighlightAt(resources, 0));

        ListSurfaces.ClickRow(stats, 0);
        Assert.Equal(unselected, HighlightAt(resources, 0));
        Assert.Equal(selected, HighlightAt(stats, 0));

        Press(Keys.Tab);
        Assert.Equal(selected, HighlightAt(attributes, 0));
        Press(Keys.S);
        Assert.Equal(unselected, HighlightAt(stats, 0));
        Assert.Equal(selected, HighlightAt(attributes, 1));
        Press(Keys.Right);
        Press(Keys.D);
        Assert.Equal(2, draft.Hero.GetAttribute(CharacterAttribute.Dexterity));
        Press(Keys.A);
        Assert.Equal(1, draft.Hero.GetAttribute(CharacterAttribute.Dexterity));
        Press(Keys.W);
        Assert.Equal(selected, HighlightAt(attributes, 0));

        Press(Keys.Tab);
        Assert.Equal(selected, HighlightAt(resources, 0));
        Press(Keys.Tab);
        string firstStat = ListSurfaces.Contents(stats).Surface.GetString(0, 0, 30);
        for (int i = 0; i < Enum.GetValues<CharacterStat>().Length; i++)
            Press(Keys.S);
        Assert.NotEqual(firstStat, ListSurfaces.Contents(stats).Surface.GetString(0, 0, 30));
        Press(Keys.Tab);
        Press(Keys.Tab);
        Press(Keys.Tab);
        Assert.Equal(firstStat, ListSurfaces.Contents(stats).Surface.GetString(0, 0, 30));
        Assert.Equal(selected, HighlightAt(stats, 0));
    }

    [Fact]
    public void Space_TogglesSkillAbilities_AndTheirNamesReflectTheUnlockThreshold()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 5, "Mage");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        void Press(Keys key) => screen.ProcessKeyboard(KeyboardInput.Press(key));

        Press(Keys.E);
        SkillsListScreen list = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<SkillsListScreen>().Single();
        IScreenSurface contents = ListSurfaces.Contents(list);
        Color AbilityColor(string name, int row)
        {
            int column = contents.Surface.GetString(0, row, contents.Surface.Width).IndexOf(name, StringComparison.Ordinal);
            Assert.True(column >= 0, $"{name} is missing from row {row}.");
            return contents.Surface.GetForeground(column, row);
        }

        Press(Keys.Space);
        Assert.Equal(Color.Gray, AbilityColor("Spark", 1));
        Assert.Equal(Color.Gray, AbilityColor("Red Mana Reserve", 2));
        Assert.Contains("[10] Ice Bolt", ScreenText.All(list));
        Assert.Contains("Passive", ScreenText.All(list));
        Assert.Equal(Color.Gray, AbilityColor("Apocalypse", 5));
        Assert.Contains("[100] Apocalypse", ScreenText.All(list));
        Press(Keys.D);
        Assert.Equal(Color.White, AbilityColor("Spark", 1));
        Assert.Equal(Color.Gray, AbilityColor("Apocalypse", 5));
        Press(Keys.Space);
        Assert.DoesNotContain("Apocalypse", ScreenText.All(list));

        draft.Hero.AlterBonusSkill(CharacterSkill.RedMagic, 99, new EventBag());
        Press(Keys.Space);
        Assert.Equal(Color.White, AbilityColor("Apocalypse", 5));
    }

    [Fact]
    public void Mouse_SelectsEquipmentTab_AndBuysThenReturnsAnItem()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 7, "Trader");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        ControlHost controls = screen.ContainedScreen.SadComponents.OfType<ControlHost>().Single();
        var buttons = controls.OfType<ButtonBox>().ToList();
        ButtonBox equipment = buttons.Single(x => x.Text == "Equipment");
        MouseInput.Click(screen.ContainedScreen, equipment.Position + new Point(1, 1));
        Assert.Contains("BUY STARTER EQUIPMENT", ScreenText.All(screen));
        MarginContainer list = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<MarginContainer>()
            .Single(x => x.Title == "BUY STARTER EQUIPMENT");
        int tabBottom = screen.ContainedScreen.AbsoluteArea.Y + (equipment.Position.Y + equipment.Height) * screen.ContainedScreen.FontSize.Y;
        Assert.True(list.AbsoluteArea.Y >= tabBottom);

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.B));
        Assert.Single(draft.Purchased);
        Assert.True(draft.Hero.Gold < CharacterDraft.StartingGold);
        Assert.Equal(Color.White.R, ListSurfaces.Contents(list).Surface.GetBackground(2, 0).R);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.B));
        Assert.Equal(2, draft.Purchased.Count());

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.T));
        Assert.Contains("SELL STARTER EQUIPMENT", ScreenText.All(screen));
        TradeModeScreen mode = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<TradeModeScreen>().Single();
        MouseInput.Click(mode.ContainedScreen, new Point(7, 1));
        Assert.Contains("BUY STARTER EQUIPMENT", ScreenText.All(screen));
        MouseInput.Click(mode.ContainedScreen, new Point(7, 1));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.B));
        Assert.Single(draft.Purchased);
        Assert.Equal(Color.White.R, ListSurfaces.Contents(list).Surface.GetBackground(2, 0).R);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.B));
        Assert.Empty(draft.Purchased);
        Assert.Contains("Nothing selected", ScreenText.All(screen));
        Assert.Equal(CharacterDraft.StartingGold, draft.Hero.Gold);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Q));
        Assert.Contains("Skill points remaining", ScreenText.All(screen));
    }

    [Fact]
    public void BuyingFromAnExpandedStack_KeepsTheSelectedRowAndTheStackOpen()
    {
        WorldProperties properties = new WorldGenerator().CreateWorldProperties();
        CharacterDraft draft = StarterCharacters.CreateDraft(properties, 7, "Trader");
        CharacterCreationScreen screen = new(draft, properties.CharacterAbilities);
        void Press(Keys key) => screen.ProcessKeyboard(KeyboardInput.Press(key));

        Press(Keys.E);
        Press(Keys.E);
        MarginContainer list = screen.ContainedScreen.Children.SelectMany(x => x.Children).OfType<MarginContainer>()
            .Single(x => x.Title == "BUY STARTER EQUIPMENT");
        IScreenSurface contents = ListSurfaces.Contents(list);
        int applesLeft = draft.InStock.Count(x => x.Item is ConsoleRoguelike.Demo.Items.Instances.Food.Apple) - 1;
        for (int i = 0; i < draft.InStock.Count() && !Enumerable.Range(0, contents.Surface.Height - 2).Any(row => contents.Surface.GetString(0, row, contents.Surface.Width).Contains("Apples")); i++)
            Press(Keys.S);
        int applesRow = Enumerable.Range(0, contents.Surface.Height - 2)
            .Single(row => contents.Surface.GetString(0, row, contents.Surface.Width).Contains("Apples"));
        ListSurfaces.ClickRow(list, applesRow);
        Press(Keys.Space);
        Press(Keys.S);
        Press(Keys.B);

        Assert.IsType<ConsoleRoguelike.Demo.Items.Instances.Food.Apple>(Assert.Single(draft.Purchased).Item);
        Assert.Contains(applesLeft > 1 ? $"{applesLeft} Apples" : "Apple", contents.Surface.GetString(0, applesRow, contents.Surface.Width));
        Assert.Contains("Apple", contents.Surface.GetString(0, applesRow + 1, contents.Surface.Width));
        Assert.Equal(Color.White.R, contents.Surface.GetBackground(2, applesRow + 1).R);
    }
}

