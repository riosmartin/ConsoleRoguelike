using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;

public class RangedItemDetailsWriter : ElementDetailsWriter<Item>
{
    public void Write(Item element, DetailsWriterContext context, ref int row, ControlHost controls, ScreenSurface screenSurface)
    {
        if (element is not RangedWeapon weapon)
            return;

        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-ranged"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-damage", ("damage", weapon.GetRangedDamage(context.Hero))), new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-range", ("range", weapon.GetRange(context.Hero))), new Point(1, row++), Color.AnsiWhite, controls);
        string ammoName = GameIdentities.Instance.ItemIdentityProvider.Get(weapon.AmmoType).Name;
        int ammoCount = context.Hero.GetItems().Count(item => item.GetType() == weapon.AmmoType);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-ammo", ("ammo", ammoName), ("count", ammoCount)), new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-ranged-hit", ("hit", weapon.GetHitChance(context.Hero, 1))), new Point(1, row++), Color.AnsiWhite, controls);
        ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-crit", ("crit", weapon.GetCritChance(context.Hero))), new Point(1, row++), Color.AnsiWhite, controls);
        WeaponProfileDetails.Write(weapon.ScaledProfile, ref row, controls);
        if (weapon is ReloadableWeapon reloadable)
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get(reloadable.IsLoaded ? "ui-crossbow-loaded" : "ui-crossbow-unloaded"), new Point(1, row++), Color.AnsiWhite, controls);
        row++;

        if (weapon.OnHitEffects.Any())
        {
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-item-on-hit"), new Point(1, row++), ColorExtensions.DetailsTitleColor, controls);
            foreach (OnHitEffect effect in weapon.OnHitEffects)
            {
                OnHitEffectIdentity identity = GameIdentities.Instance.OnHitEffectIdentityProvider.Get(effect);
                ListDetailsWriterUtils.CreateDefaultLabel(identity.EffectDescriptor.GetDescription(context.Hero, effect), new Point(1, row++), Color.AnsiWhite, controls);
                row++;
            }
        }
        row++;
    }
}
