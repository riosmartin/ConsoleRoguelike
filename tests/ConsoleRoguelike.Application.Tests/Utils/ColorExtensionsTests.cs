using ConsoleRoguelike.Application.Utils;

namespace ConsoleRoguelike.Application.Tests.Utils;

public class ColorExtensionsTests
{
    [Theory]
    [InlineData(0, 0, 0, 255, 255, 255)]
    [InlineData(255, 255, 255, 0, 0, 0)]
    [InlineData(10, 100, 200, 245, 155, 55)]
    public void InvertColor_InvertsEveryChannel(int r, int g, int b, int expectedR, int expectedG, int expectedB)
    {
        Color inverted = new Color(r, g, b).InvertColor();

        Assert.Equal(new Color(expectedR, expectedG, expectedB), inverted);
    }

    [Fact]
    public void GetColorString_ReturnsCommaSeparatedChannels()
    {
        Assert.Equal("10,20,30", new Color(10, 20, 30).GetColorString());
    }

    [Theory]
    [InlineData(ItemRarity.Common)]
    [InlineData(ItemRarity.Uncommon)]
    [InlineData(ItemRarity.Rare)]
    [InlineData(ItemRarity.Epic)]
    [InlineData(ItemRarity.Unique)]
    public void GetItemRarityColor_ReturnsTheRarityColor(ItemRarity rarity)
    {
        Dictionary<ItemRarity, Color> expectedColors = new Dictionary<ItemRarity, Color>
        {
            { ItemRarity.Common, Color.AnsiWhiteBright },
            { ItemRarity.Uncommon, Color.AnsiGreenBright },
            { ItemRarity.Rare, Color.AnsiBlueBright },
            { ItemRarity.Epic, Color.AnsiMagentaBright },
            { ItemRarity.Unique, Color.Orange },
        };

        Assert.Equal(expectedColors[rarity], ColorExtensions.GetItemRarityColor(rarity));
    }

    [Fact]
    public void GetItemRarityColor_UnknownRarity_Throws()
    {
        Assert.Throws<Exception>(() => ColorExtensions.GetItemRarityColor((ItemRarity)999));
    }

    [Fact]
    public void DetailsColors_AreDefined()
    {
        Assert.Equal(Color.AnsiCyanBright, ColorExtensions.DetailsActionColor);
        Assert.Equal(Color.AnsiWhiteBright, ColorExtensions.DetailsTitleColor);
    }
}
