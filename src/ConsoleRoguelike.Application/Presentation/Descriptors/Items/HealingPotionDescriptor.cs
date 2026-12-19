using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.GameRules.Characters;
namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;
public class HealingPotionDescriptor : Descriptor
{
    public HealingPotionDescriptor(string templateKey) : base(templateKey, typeof(LightHealingPotion)) { }
    protected override (string Name, object Value)[] GetArguments(Character character, object element)
        => new[] { ("healing", (object)((LightHealingPotion)element).GetRestoration(character, LightHealingPotion.BaseRestoration)) };
}