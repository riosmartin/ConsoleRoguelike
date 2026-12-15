using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// A guard that stands at its post, and returns to it after a chase.
/// </summary>
public class SentryGuard : Guard
{
    public Point Post { get; private set; } = Point.None;

    public SentryGuard(Guid id, string name) : base(id, name, new ReturnToPostBehavior(x => ((SentryGuard)x).Post))
    {

    }

    public void AssignPost(Point post)
    {
        Post = post;
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("post", Post);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        Post = reader.Read<Point>("post");
    }
}
