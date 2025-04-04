using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using SadConsole.StringParser;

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
        AbilityIdentity abilityIdentity = GameIdentities.Instance.AbilityIdentityProvider.Get(_ability);
        string text = $"< Casting {abilityIdentity.Name} >";

        IParser parser = new Default();
        return parser.Parse($"{text}");
    }
}