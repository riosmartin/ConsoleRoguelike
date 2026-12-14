using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Creation;

public class CharacterDraft
{
    public const int AttributeBudget = 10;
    public const int SkillBudget = 30;
    public const int StartingGold = 500;
    public const int MaxNameLength = 16;

    private readonly Dictionary<CharacterAttribute, int> _attributes = new();
    private readonly Dictionary<CharacterSkill, int> _skills = new();
    private readonly Dictionary<int, StarterOffer> _offers;
    private readonly HashSet<int> _purchases = new();

    public PlayerCharacter Hero { get; }
    public int AttributePoints => AttributeBudget - _attributes.Values.Sum();
    public int SkillPoints => SkillBudget - _skills.Values.Sum();
    public IEnumerable<StarterOffer> InStock => _offers.Values.Where(x => !_purchases.Contains(x.Id));
    public IEnumerable<StarterOffer> Purchased => _offers.Values.Where(x => _purchases.Contains(x.Id));

    public CharacterDraft(PlayerCharacter hero, IEnumerable<StarterOffer> offers)
    {
        Hero = hero;
        _offers = offers.ToDictionary(x => x.Id);
        Hero.AlterGold(StartingGold, new EventBag());
    }

    public bool TryAlterAttribute(CharacterAttribute attribute, int delta)
    {
        if (!Enum.IsDefined(attribute) || !CanAllocate(_attributes.GetValueOrDefault(attribute), delta, AttributePoints))
            return false;

        Hero.AlterAttribute(attribute, delta, new EventBag());
        _attributes[attribute] = _attributes.GetValueOrDefault(attribute) + delta;
        return true;
    }

    public bool TryAlterSkill(CharacterSkill skill, int delta)
    {
        if (!Enum.IsDefined(skill) || !CanAllocate(_skills.GetValueOrDefault(skill), delta, SkillPoints) ||
            Hero.GetBaseSkill(skill) + delta > 100)
            return false;

        Hero.AlterBaseSkill(skill, delta, new EventBag());
        _skills[skill] = _skills.GetValueOrDefault(skill) + delta;
        return true;
    }

    private static bool CanAllocate(int allocated, int delta, int remaining)
    {
        return delta != 0 && delta >= -allocated && delta <= remaining;
    }

    public bool TryTrade(IEnumerable<int> offerIds, bool buy)
    {
        List<int> ids = offerIds.ToList();
        if (ids.Count == 0)
            return true;
        if (ids.Distinct().Count() != ids.Count || ids.Any(id => !_offers.ContainsKey(id) || _purchases.Contains(id) == buy))
            return false;

        List<StarterOffer> offers = ids.Select(id => _offers[id]).ToList();
        int total = offers.Sum(x => x.Price);
        if (buy && total > Hero.Gold)
            return false;

        foreach (StarterOffer offer in offers)
        {
            if (buy)
            {
                Hero.AddItem(offer.Item);
                _purchases.Add(offer.Id);
            }
            else
            {
                Hero.RemoveItem(offer.Item);
                _purchases.Remove(offer.Id);
            }
        }
        Hero.AlterGold(buy ? -total : total, new EventBag());
        return true;
    }

    public static bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= MaxNameLength && !name.Any(char.IsControl);
    }

    public bool TrySetName(string name)
    {
        if (!IsValidName(name))
            return false;
        Hero.SetCreationName(name.Trim());
        return true;
    }

    public CharacterBuild CaptureBuild()
    {
        return new CharacterBuild(Hero.Name, _attributes.Where(x => x.Value > 0).ToDictionary(x => x.Key, x => x.Value),
                                  _skills.Where(x => x.Value > 0).ToDictionary(x => x.Key, x => x.Value), _purchases.OrderBy(x => x).ToList());
    }

    /// <summary>Replays a submitted build on a fresh draft. The caller discards the draft if validation fails.</summary>
    public bool TryApplyBuild(CharacterBuild build)
    {
        return build is not null && build.Attributes is not null && build.Skills is not null && build.Purchases is not null &&
               TrySetName(build.Name) &&
               build.Attributes.OrderBy(x => x.Key).All(x => x.Value > 0 && TryAlterAttribute(x.Key, x.Value)) &&
               build.Skills.OrderBy(x => x.Key).All(x => x.Value > 0 && TryAlterSkill(x.Key, x.Value)) &&
               TryTrade(build.Purchases, true);
    }

    public PlayerCharacter Finish()
    {
        EventBag events = new EventBag();
        foreach (CharacterResource resource in Enum.GetValues<CharacterResource>())
            Hero.AlterResourceCurrentValue(resource, Hero.GetResourceMaxValue(resource) - Hero.GetResourceCurrentValue(resource), events);
        return Hero;
    }
}
