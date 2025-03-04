namespace ConsoleRoguelike.GameRules.Maps.MapObjects;

public class BaseMapObject<T> : MapObject<T>
{
    public Point Position { get; private set; }
    public T Object { get; private set; }

    public BaseMapObject(Point position, T @object)
    {
        Position = position;
        Object = @object;
    }

    public void Move(int deltaX, int deltaY)
    {
        Position = new Point(Position.X + deltaX, Position.Y + deltaY);
    }
}