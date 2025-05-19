using ConsoleRoguelike.Demo.Inhabitants.Signposts;

namespace ConsoleRoguelike.Application.Presentation.Identities.Signposts;

public class SignpostMessageIdentityProvider
{
    private readonly Dictionary<SignpostMessage, SignpostMessageIdentity> _identities;

    public SignpostMessageIdentityProvider(Dictionary<SignpostMessage, SignpostMessageIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public SignpostMessageIdentity Get(Signpost signpost)
    {
        return _identities[signpost.Message];
    }
}