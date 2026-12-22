using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class MeleeItemDetailsWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (element is not MeleeWeapon meleeWeapon)
            return;

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-melee"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        ColoredString costMessage = ListDetailsWriterUtils.CreateResourceCostString(new Dictionary<CharacterResource, int>(), true);
        ListDetailsWriterUtils.CreateDefaultColoredLabel(costMessage, new Point(1, row++), HorizontalAlignment.Center, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-damage", ("damage", meleeWeapon.GetMeleeDamage(context.Hero))), new Point(1, row++), Color.AnsiWhite, controls);
        WeaponProfileDetails.Write(meleeWeapon.ScaledProfile, ref row, controls);
        row++;

        if (meleeWeapon.OnHitEffects.Any())
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-on-hit"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);

            foreach(OnHitEffect onHitEffect in meleeWeapon.OnHitEffects)
            {
                OnHitEffectIdentity onHitEffectIdentity = GameIdentities.Instance.OnHitEffectIdentityProvider.Get(onHitEffect);
                ListDetailsWriterUtils.CreateDefaultLabel($"{onHitEffectIdentity.EffectDescriptor.GetDescription(context.Hero, onHitEffect)}", new Point(1, row++), Color.AnsiWhite, controls);
                row++;
            }

        }
        row++;
    }
}