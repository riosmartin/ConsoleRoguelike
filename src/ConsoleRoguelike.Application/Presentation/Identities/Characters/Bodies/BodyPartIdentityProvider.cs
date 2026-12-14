using ConsoleRoguelike.GameRules.Characters.Bodies;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Bodies;

public class BodyPartIdentityProvider
{
    private readonly Dictionary<BodyPart, BodyPartIdentity> _identities;

    public BodyPartIdentityProvider(Dictionary<BodyPart, BodyPartIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(BodyPart)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} BodyPart identities when there should be {Enum.GetValues(typeof(BodyPart)).Length}");
    }

    public BodyPartIdentity Get(BodyPart bodyPart)
    {
        return _identities[bodyPart];
    }
}
