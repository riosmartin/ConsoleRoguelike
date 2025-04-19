using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Descriptors;

public abstract class Descriptor
{
    protected readonly string _template;
    private readonly Type _expectedElementType;

    private static readonly string _hpToken = "{hp}";
    private static readonly string _foodToken = "{food}";
    private static readonly string _blackManaToken = "{blackMana}";
    private static readonly string _redManaToken = "{redMana}";
    private static readonly string _blueManaToken = "{blueMana}";
    private static readonly string _greenManaToken = "{greenMana}";

    protected Descriptor(string template, Type expectedElementType)
    {
        _template = template ?? throw new ArgumentNullException(nameof(template));
        _expectedElementType = expectedElementType ?? throw new ArgumentNullException(nameof(expectedElementType));
    }

    protected abstract string BuildDescription(Character character, object element);

    public string GetDescription(Character character, object element)
    {
        if (!element.GetType().IsAssignableTo(_expectedElementType))
            throw new InvalidDescriptorElementException(this, _expectedElementType);
        
        return ReplaceCommonTokens(BuildDescription(character, element));
    }

    private string ReplaceCommonTokens(string template)
    {
        template = ReplaceHpToken(template);
        template = ReplaceFoodToken(template);
        template = ReplaceManaTokens(template);
        return template;
    }

    private string ReplaceHpToken(string template)
    {
        return template.Replace(_hpToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Hp).GetColoredSymbolString());
    }

    private string ReplaceFoodToken(string template)
    {
        return template.Replace(_foodToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Food).GetColoredSymbolString());
    }

    private string ReplaceManaTokens(string template)
    {
        return template
                .Replace(_blackManaToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.BlackMana).GetColoredSymbolString())
                .Replace(_redManaToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.RedMana).GetColoredSymbolString())
                .Replace(_blueManaToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.BlueMana).GetColoredSymbolString())
                .Replace(_greenManaToken, GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.GreenMana).GetColoredSymbolString());
    }

}