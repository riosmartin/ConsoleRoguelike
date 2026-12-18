using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;

public class BerrycraftAbility : SelfTargetAbility, CharacterAbility
{
    public int Cooldown => 5;
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> AbilityCosts { get; private set; }
    public CharacterSkill ParentSkill { get; private set; }
    public int MinimumSkillRequired { get; private set; }

    public BerrycraftAbility()
    {
        AbilityCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.GreenMana, 1 } };
        ParentSkill = CharacterSkill.GreenMagic;
        MinimumSkillRequired = 1;
    }

    public void Cast(Character caster, World world, EventBag eventBag)
    {
        Humanoid humanoid = (Humanoid)caster;
        BaseBerry berry = CreateRandomBerry(caster);
        humanoid.AddItem(berry);
        eventBag.AddEvent(new BerrycraftAbilityEvent(caster, berry));
        SkillExperience.Award(caster, ParentSkill, SkillExperience.DirectXp, eventBag);
    }

    private BaseBerry CreateRandomBerry(Character caster)
    {
        Random random = new Random();
        int berryIndex = random.Next(0, 4);
        int qualityDelta = caster.GetSkill(ParentSkill) / 2;
        int quality = Math.Clamp(random.Next(25 + qualityDelta, 50 + qualityDelta), 0, 100);

        BaseBerry berry = berryIndex switch
        {
            0 => new BlackBerry(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality)),
            1 => new BlueBerry(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality)),
            2 => new RedBerry(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality)),
            3 => new GreenBerry(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(quality)),
            _ => throw new Exception("Berry index out of bounds"),
        };
        return berry;
    }

    public ActionResult ValidateCasting(Character caster, World world)
    {
        if (caster is not Humanoid)
            return new InvalidPerformerResult(caster);

        return new SuccessfulActionResult();
    }
}
