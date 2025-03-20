namespace ConsoleRoguelike.Application.Screens.Lists;

public class ListRow
{
    public bool IsSelected { get; private set; }
    public void Select()
    {
        IsSelected = true;
    }
    public void Unselect()
    {
        IsSelected = false;
    }
}