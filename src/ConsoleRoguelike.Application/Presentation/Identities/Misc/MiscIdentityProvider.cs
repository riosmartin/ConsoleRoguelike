namespace ConsoleRoguelike.Application.Presentation.Identities.Misc;

public class MiscIdentityProvider
{
    private readonly Dictionary<MiscElement, MiscIdentity> _identities;

    public MiscIdentityProvider(Dictionary<MiscElement, MiscIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public MiscIdentity Get(MiscElement element)
    {
        return _identities[element];
    }
}