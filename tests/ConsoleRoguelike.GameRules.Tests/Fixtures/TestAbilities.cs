namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestAbility : CharacterAbility
{
    public CharacterSkill ParentSkill { get; }
    public int MinimumSkillRequired { get; }

    public TestAbility(CharacterSkill parentSkill, int minimumSkillRequired = 0)
    {
        ParentSkill = parentSkill;
        MinimumSkillRequired = minimumSkillRequired;
    }
}

public class OtherTestAbility : TestAbility
{
    public OtherTestAbility(CharacterSkill parentSkill, int minimumSkillRequired = 0) : base(parentSkill, minimumSkillRequired)
    {

    }
}

/// <summary>
/// Active abilities that record how they were cast and return a configurable validation result.
/// </summary>
public class TestSelfTargetAbility : SelfTargetAbility
{
    public int Cooldown => 0;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.GreenMana, 1 } };
    public bool ConsumesTurn { get; set; } = true;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<Character> Casters { get; } = new List<Character>();

    public void Cast(Character caster, World world, EventBag eventBag)
    {
        Casters.Add(caster);
    }

    public ActionResult ValidateCasting(Character caster, World world)
    {
        return ValidationResult;
    }
}

public class TestTileTargetAbility : TileTargetAbility
{
    public int Range => 3;
    public int Cooldown => 0;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 1 } };
    public bool ConsumesTurn { get; set; } = true;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<(Character Caster, Point Tile)> Casts { get; } = new List<(Character, Point)>();

    public void Cast(Character caster, Point tilePosition, World world, EventBag eventBag)
    {
        Casts.Add((caster, tilePosition));
    }

    public ActionResult ValidateCasting(Character caster, Point tilePosition, World world)
    {
        return ValidationResult;
    }
}

public class TestItemTargetAbility : ItemTargetAbility
{
    public int Cooldown => 0;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.BlueMana, 1 } };
    public bool ConsumesTurn { get; set; } = true;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<(Character Caster, Item Target)> Casts { get; } = new List<(Character, Item)>();

    public void Cast(Character caster, Item targetItem, World world, EventBag eventBag)
    {
        Casts.Add((caster, targetItem));
    }

    public ActionResult ValidateCasting(Character caster, Item targetItem, World world)
    {
        return ValidationResult;
    }

    public bool ValidateTargetItem(Item targetItem)
    {
        return true;
    }
}

/// <summary>
/// Kills its own caster.
/// </summary>
public class LethalAbility : SelfTargetAbility
{
    public int Cooldown => 0;
    public Dictionary<CharacterResource, int> AbilityCosts { get; } = new Dictionary<CharacterResource, int>();
    public bool ConsumesTurn => true;

    public void Cast(Character caster, World world, EventBag eventBag)
    {
        caster.ReceiveAttack(new Attack(caster, AttackType.True, DamageType.True, 9999, 100, 0, null), world, eventBag);
    }

    public ActionResult ValidateCasting(Character caster, World world)
    {
        return new SuccessfulActionResult();
    }
}

public class TestPassive : PassiveAbility
{
    public CharacterSkill ParentSkill => CharacterSkill.Swords;
    public int MinimumSkillRequired => 20;
    public IReadOnlyList<ConsoleRoguelike.GameRules.Characters.Mutators.CharacterMutator> Mutations { get; } =
        new ConsoleRoguelike.GameRules.Characters.Mutators.CharacterMutator[]
        {
            new ConsoleRoguelike.GameRules.Characters.Mutators.BonusSkillMutator(CharacterSkill.Athletics, 5)
        };
}
