using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillsListScreen : ListScreen<SkillWithAbilities, SkillUnlock>
{
    public SkillsListScreen(int width,
                            int height,
                            PlayerCharacter hero, World world = null) : base(GameTexts.Instance.Get("ui-skills-title"), width, height, CreateColumns(hero, world), new ListOptions(false), CreateFooter(hero))
    {

    }

    private static List<ListColumn<SkillWithAbilities, SkillUnlock>> CreateColumns(PlayerCharacter hero, World world)
    {
        return new List<ListColumn<SkillWithAbilities, SkillUnlock>>()
        {
            new SkillAbilityNameColumn(97, hero, world),
        };
    }

    private static ListFooter<SkillWithAbilities> CreateFooter(PlayerCharacter hero)
    {
        return new SkillsListFooter(hero);
    }

    public void SetAbilities(IEnumerable<CharacterAbility> abilities, CraftingRecipes recipes = null)
    {
        List<SkillWithAbilities> data = new List<SkillWithAbilities>();

        foreach (CharacterSkill skill in Enum.GetValues(typeof(CharacterSkill)))
        {
            List<SkillUnlock> skillAbilities = abilities.Where(x => x.ParentSkill == skill)
                .Select(x => new SkillUnlock(skill, x.MinimumSkillRequired, x, null)).ToList();
            if (recipes is not null)
                skillAbilities.AddRange(recipes.GetRecipesForSkill(skill).Select(x =>
                    new SkillUnlock(skill, x.UnlockedBy.Where(r => r.Skill == skill).Max(r => r.RequiredAmount), null, x)));
            skillAbilities = skillAbilities.OrderBy(x => x.RequiredLevel).ToList();
            SkillWithAbilities skillWithAbilities = new SkillWithAbilities(skill, skillAbilities);

            data.Add(skillWithAbilities);
        }

        SetData(data);
    }

}
