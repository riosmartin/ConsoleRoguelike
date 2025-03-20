namespace ConsoleRoguelike.Application.Screens.Lists;

public class ListOptions
{
    public readonly bool AllowMultiselect;

    public ListOptions(bool allowMultiselect)
    {
        AllowMultiselect = allowMultiselect;
    }
}