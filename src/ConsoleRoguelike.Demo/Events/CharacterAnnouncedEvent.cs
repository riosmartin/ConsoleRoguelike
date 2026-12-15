using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Demo.Events;

public record CharacterAnnouncedEvent : Event
{
    public Character Character { get; }
    public CrierAnnouncement Announcement { get; }
    public List<PlayerCharacter> Listeners { get; }

    public CharacterAnnouncedEvent(Character character, CrierAnnouncement announcement, List<PlayerCharacter> listeners)
    {
        Character = character ?? throw new ArgumentNullException(nameof(character));
        Announcement = announcement;
        Listeners = listeners ?? throw new ArgumentNullException(nameof(listeners));
    }
}
