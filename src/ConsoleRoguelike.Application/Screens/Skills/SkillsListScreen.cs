using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillsListScreen : ListScreen<SkillWithAbilities, CharacterAbility>
{
    public SkillsListScreen(int width,
                            int height,
                            PlayerCharacter hero) : base(GameTexts.Instance.Get("ui-skills-title"), width, height, CreateColumns(hero), new ListOptions(false), CreateFooter(hero))
    {

    }

    private static List<ListColumn<SkillWithAbilities, CharacterAbility>> CreateColumns(PlayerCharacter hero)
    {
        return new List<ListColumn<SkillWithAbilities, CharacterAbility>>()
        {
            new SkillAbilityNameColumn(97, hero),
        };
    }

    private static ListFooter<SkillWithAbilities> CreateFooter(PlayerCharacter hero)
    {
        return new SkillsListFooter(hero);
    }

    public void SetAbilities(IEnumerable<CharacterAbility> abilities)
    {
        List<SkillWithAbilities> data = new List<SkillWithAbilities>();

        foreach (CharacterSkill skill in Enum.GetValues(typeof(CharacterSkill)))
        {
            //TODO : This can be updated to support multi-skill requirements
            List<CharacterAbility> skillAbilities = abilities.Where(x => x.ParentSkill == skill)
                                                             .OrderBy(x => x.MinimumSkillRequired)
                                                             .ToList();
            SkillWithAbilities skillWithAbilities = new SkillWithAbilities(skill, skillAbilities);

            data.Add(skillWithAbilities);
        }

        SetData(data);
    }

    private List<ItemStack> CreateItemStacks(List<Item> items)
    {
        List<ItemStack> itemStacks = new List<ItemStack>();
        foreach (Item item in items)
        {
            ItemStack itemStack = itemStacks.SingleOrDefault(x => x.BaseItemType == item.GetType());
            if (itemStack is null)
            {
                itemStack = new ItemStack(item);
                itemStacks.Add(itemStack);
            }
            else
            {
                itemStack.AddItem(item);
            }
        }
        return itemStacks;
    }

}
