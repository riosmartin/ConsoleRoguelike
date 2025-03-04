namespace ConsoleRoguelike.GameRules.Maps.MapObjects;

public interface MapObject<T>
{
    public Point Position { get; }
    public T Object { get; }
    public void Move(int deltaX, int deltaY);
}