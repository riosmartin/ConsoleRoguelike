using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Lists;

public interface ListFooter
{
    public void Draw(ScreenSurface contents, List<Item> items);
}