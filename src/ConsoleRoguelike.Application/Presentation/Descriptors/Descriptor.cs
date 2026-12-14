using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors;

/// <summary>
/// Describes an element with a text that depends on it, or on the character looking at it: a <see cref="GameTexts"/> template
/// and the arguments it uses.
/// </summary>
public abstract class Descriptor
{
    private readonly string _templateKey;
    private readonly Type _expectedElementType;

    protected Descriptor(string templateKey, Type expectedElementType)
    {
        _templateKey = templateKey ?? throw new ArgumentNullException(nameof(templateKey));
        _expectedElementType = expectedElementType ?? throw new ArgumentNullException(nameof(expectedElementType));
    }

    public string GetDescription(Character character, object element)
    {
        if (!element.GetType().IsAssignableTo(_expectedElementType))
            throw new InvalidDescriptorElementException(this, _expectedElementType);

        return BuildDescription(character, element);
    }

    protected virtual string BuildDescription(Character character, object element)
    {
        return GameTexts.Instance.Get(_templateKey, GetArguments(character, element));
    }

    /// <summary>
    /// The values the template uses. None by default.
    /// </summary>
    protected virtual (string Name, object Value)[] GetArguments(Character character, object element)
    {
        return Array.Empty<(string, object)>();
    }
}
