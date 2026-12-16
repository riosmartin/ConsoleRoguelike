using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Misc;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens.Utils;

[Collection(SadConsoleCollection.Name)]
public class ListDetailsWriterUtilsTests
{
    private readonly ControlHost _controls = new ControlHost();

    public ListDetailsWriterUtilsTests()
    {
        HeadlessGameHost.Start();
        new ScreenSurface(50, 20).SadComponents.Add(_controls);
    }

    [Fact]
    public void CreateLabel_ConfiguresAndAddsAPlainLabel()
    {
        Label label = ListDetailsWriterUtils.CreateLabel("text", 10, 2, new Point(3, 4), Color.Red, HorizontalAlignment.Right, _controls);

        Assert.Equal("text", label.DisplayText);
        Assert.Equal(new Point(3, 4), label.Position);
        Assert.Equal(Color.Red, label.TextColor);
        Assert.Equal(HorizontalAlignment.Right, label.Alignment);
        Assert.False(label.FocusOnMouseClick);
        Assert.Contains(label, _controls);
    }

    [Fact]
    public void CreateLabel_WithoutControls_IsNotAdded()
    {
        ColoredLabel label = ListDetailsWriterUtils.CreateLabel(new ColoredString("text"), 10, 1, new Point(0, 0), HorizontalAlignment.Left, null);

        Assert.Equal("text", label.DisplayText.String);
        Assert.Empty(_controls);
    }

    [Fact]
    public void CreateCompoundLabel_AddsATitleAndABodySideBySide()
    {
        ListDetailsWriterUtils.CreateCompoundLabel("Title :", Color.White, " body", Color.Yellow, new Point(1, 2), _controls);

        Label title = (Label)_controls[0];
        Label body = (Label)_controls[1];
        Assert.Equal("Title :", title.DisplayText);
        Assert.Equal(" body", body.DisplayText);
        Assert.Equal(new Point(25, 2), body.Position);
    }

    [Fact]
    public void CreateDefaultLabels_AreCenteredAndFullWidth()
    {
        ColoredLabel colored = ListDetailsWriterUtils.CreateDefaultLabel("a", new Point(1, 1), Color.Red, _controls);
        ColoredLabel alignedColored = ListDetailsWriterUtils.CreateDefaultColoredLabel(new ColoredString("b"), new Point(1, 2), HorizontalAlignment.Left, _controls);
        Label tall = ListDetailsWriterUtils.CreateDefaultLabel("c", 3, new Point(1, 3), Color.Red, _controls);

        Assert.Equal(46, colored.Width);
        Assert.Equal(HorizontalAlignment.Center, colored.Alignment);
        Assert.Equal(HorizontalAlignment.Left, alignedColored.Alignment);
        Assert.Equal(46, tall.Width);
        Assert.Equal("c", tall.DisplayText);
        Assert.Equal(3, _controls.Count);
    }

    [Fact]
    public void CreatePanel_AddsAPanelForGroupedControls()
    {
        Panel panel = ListDetailsWriterUtils.CreatePanel(3, new Point(0, 5), _controls);

        Assert.Equal(46, panel.Width);
        Assert.Equal(3, panel.Height);
        Assert.Equal(new Point(0, 5), panel.Position);
        Assert.Contains(panel, _controls);
    }

    [Fact]
    public void CreateResourceCostString_ConsumingTheTurn_ShowsTheTurnSymbolBeforeEveryCost()
    {
        ColoredString cost = ListDetailsWriterUtils.CreateResourceCostString(new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 }, { CharacterResource.Hp, 3 } }, true);

        Assert.Equal($"Pay {TurnSymbol}+1{ResourceSymbol(CharacterResource.RedMana)}+3{ResourceSymbol(CharacterResource.Hp)}", cost.String);
        Assert.Equal(GameIdentities.Instance.MiscIdentityProvider.Get(MiscElement.Turn).Color, cost[4].Foreground);
    }

    [Fact]
    public void CreateResourceCostString_OnlyTheTurn_ShowsOnlyItsSymbol()
    {
        ColoredString cost = ListDetailsWriterUtils.CreateResourceCostString(new Dictionary<CharacterResource, int>(), true);

        Assert.Equal($"Pay {TurnSymbol}", cost.String);
    }

    [Fact]
    public void CreateResourceCostString_NotConsumingTheTurn_ListsOnlyTheResources()
    {
        ColoredString cost = ListDetailsWriterUtils.CreateResourceCostString(new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } }, false);

        Assert.Equal($"Pay 1{ResourceSymbol(CharacterResource.RedMana)}", cost.String);
    }

    private static char TurnSymbol => GameIdentities.Instance.MiscIdentityProvider.Get(MiscElement.Turn).Symbol;

    private static char ResourceSymbol(CharacterResource resource)
    {
        return GameIdentities.Instance.CharacterResourceIdentityProvider.Get(resource).Symbol;
    }
}
