using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.Application.Presentation.Identities.TimeModes;

public class TimeModeIdentityProvider
{
    private readonly Dictionary<TimeMode, TimeModeIdentity> _identities;

    public TimeModeIdentityProvider(Dictionary<TimeMode, TimeModeIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public TimeModeIdentity Get(TimeMode value)
    {
        return _identities[value];
    }
}
