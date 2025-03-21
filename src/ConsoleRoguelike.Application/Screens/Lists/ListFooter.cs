using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Lists;

public interface ListFooter<ParentType, ChildType>
{
    public void Draw(ScreenSurface contents, ListData<ParentType,ChildType> data);
}