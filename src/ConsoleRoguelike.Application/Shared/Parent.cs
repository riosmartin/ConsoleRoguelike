namespace ConsoleRoguelike.Application.Shared;

public interface Parent<T>
{
    public List<T> Children { get; }
}