namespace ConsoleRoguelike.Application.Screens.Lists;

public interface ListFooter<ParentType>
{
    public void Draw(ScreenSurface contents, List<ParentType> data);
}