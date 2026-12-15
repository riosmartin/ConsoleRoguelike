using ConsoleRoguelike.Demo.Characters.Announcements;

namespace ConsoleRoguelike.Application.Presentation.Identities.Announcements;

public class CrierAnnouncementIdentityProvider
{
    private readonly Dictionary<CrierAnnouncement, CrierAnnouncementIdentity> _identities;

    public CrierAnnouncementIdentityProvider(Dictionary<CrierAnnouncement, CrierAnnouncementIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public CrierAnnouncementIdentity Get(CrierAnnouncement value)
    {
        return _identities[value];
    }
}
