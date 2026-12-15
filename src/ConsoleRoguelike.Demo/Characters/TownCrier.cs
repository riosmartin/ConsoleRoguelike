using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

/// <summary>
/// Tells where everything is and announces from its post. It runs away as the citizens do, and walks back once it isn't
/// hostile to anyone on its map.
/// </summary>
public class TownCrier : BaseNpc
{
    public Point Post { get; private set; } = Point.None;
    public int? LastAnnouncementRound { get; private set; }
    public CrierAnnouncement? LastAnnouncement { get; private set; }

    public TownCrier(Guid id, string name) : base(id, name, 100, 50, new TownCrierConversation(), CreateAI())
    {
        AddFaction(CharacterFaction.Citizen);
    }

    public void AssignPost(Point post)
    {
        Post = post;
    }

    public void RememberAnnouncement(CrierAnnouncement announcement, int round)
    {
        LastAnnouncement = announcement;
        LastAnnouncementRound = round;
    }

    public bool RefusesToTalk(Character character, World world)
    {
        return Lindernix.IsWanted(character, world);
    }

    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("post", Post);
        writer.Write("lastAnnouncementRound", LastAnnouncementRound);
        writer.Write("lastAnnouncement", LastAnnouncement);
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        Post = reader.Read<Point>("post");
        LastAnnouncementRound = reader.Read<int?>("lastAnnouncementRound");
        LastAnnouncement = reader.Read<CrierAnnouncement?>("lastAnnouncement");
    }

    private static CharacterAI CreateAI()
    {
        return new CharacterAI(new FleeBehavior(new CharacterDetector()),
                               new WaitWhileHostileBehavior(),
                               new AnnounceBehavior(new Random()),
                               new ReturnToPostBehavior(x => ((TownCrier)x).Post));
    }
}
