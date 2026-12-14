using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities;

public class UseAbilityOnItemFooter : ListFooter<ItemStack>
{
    private ItemTargetAbility _ability;

    public void SetAbility(ItemTargetAbility ability)
    {
        _ability = ability;
    }

    public void Draw(ScreenSurface contents, List<ItemStack> data)
    {
        ColoredString footerText = CreateFooterString(data);
        contents.Print(contents.Width / 2 - footerText.Length / 2, contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(List<ItemStack> items)
    {
        string text;

        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(_ability);
        if (_ability is CharacterAbility characterAbility)
        {   
            SkillIdentity skillIdentity = GameIdentities.Instance.SkillIdentityProvider.Get(characterAbility.ParentSkill);
            text = GameTexts.Instance.Get("ui-casting-footer", ("ability", StringParsing.SetColor(skillIdentity.BrightColor, abilityIdentity.Name)));
        } else
        {
            text = GameTexts.Instance.Get("ui-casting-footer", ("ability", abilityIdentity.Name));
        }

        return StringParsing.Parse($"{text}");
    }
}