using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters;

public abstract class PlayerCharacter : BaseHumanoid, Humanoid
{
    //Slow for continuous time at its fastest speed, until it is balanced.
    private const int FoodConsumptionRounds = 50;
    private const int StarvingDamage = 1;
    private const int ResurrectionHp = 1;
    //Enough to survive the end of the turn in which it comes back, and some more.
    private const int ResurrectionMinimumFood = 10;
    private CharacterAction _nextAction;
    private int _athleticsSteps;
    private int _survivalSteps;
    private int _foodProgress;
    private readonly List<Recipe> _learnedRecipes;
    private readonly HashSet<Guid> _discoveredCharacters;

    /// <summary>
    /// A dead player has no turns and isn't on any map: its <see cref="Headstone"/> is, until another player resurrects it.
    /// </summary>
    public bool IsDead { get; private set; }

    protected PlayerCharacter(Guid id, string name, int maxHp) : base(id, name, maxHp, null)
    {
        _nextAction = null;
        _learnedRecipes = new List<Recipe>();
        _discoveredCharacters = new HashSet<Guid>();
    }

    public override CharacterAction GetAction(World world)
    {
        CharacterAction action = _nextAction;
        _nextAction = null;
        return action;
    }

    //The queued action belongs to the turn being played, so it isn't captured.
    public override void CaptureState(StateWriter writer)
    {
        base.CaptureState(writer);
        writer.Write("isDead", IsDead);
        writer.Write("athleticsSteps", _athleticsSteps);
        writer.Write("survivalSteps", _survivalSteps);
        writer.Write("foodProgress", _foodProgress);
        //In a fixed order, so every copy hashes the same.
        writer.Write("learnedRecipes", _learnedRecipes.OrderBy(x => x.GetType().FullName, StringComparer.Ordinal).ToList());
        writer.Write("discoveredCharacters", _discoveredCharacters.OrderBy(x => x).ToList());
    }

    public override void RestoreState(StateReader reader)
    {
        base.RestoreState(reader);
        IsDead = reader.Read<bool>("isDead");
        _athleticsSteps = reader.Read<int>("athleticsSteps");
        _survivalSteps = reader.Read<int>("survivalSteps");
        _foodProgress = reader.Read<int>("foodProgress");
        _learnedRecipes.Clear();
        _learnedRecipes.AddRange(reader.Read<List<Recipe>>("learnedRecipes"));
        _discoveredCharacters.Clear();
        if (reader.Has("discoveredCharacters"))
            _discoveredCharacters.UnionWith(reader.Read<List<Guid>>("discoveredCharacters"));
    }

    public bool DiscoverCharacter(Character character, EventBag eventBag)
    {
        if (character.Id == Id || !character.CanBeAttacked() || !_discoveredCharacters.Add(character.Id))
            return false;

        AddSkillXp(CharacterSkill.Perception, SkillExperience.DirectXp, eventBag);
        return true;
    }

    /// <summary>
    /// Whether it learned the recipe itself, by reading it.
    /// </summary>
    public bool HasLearnedRecipe(Recipe recipe)
    {
        return _learnedRecipes.Any(x => x.GetType() == recipe.GetType());
    }

    /// <summary>
    /// Whether it can craft the recipe: it is known from the start, it was learned, or the base skills unlock it. Bonuses don't
    /// count, so a recipe doesn't leave with a ring.
    /// </summary>
    public bool KnowsRecipe(Recipe recipe)
    {
        return recipe.IsKnownFromStart
               || (recipe.CanLearnFromItem && HasLearnedRecipe(recipe))
               || (recipe.UnlockedBy.Any() && recipe.UnlockedBy.All(x => GetBaseSkill(x.Skill) >= x.RequiredAmount));
    }

    public void LearnRecipe(Recipe recipe, EventBag eventBag)
    {
        if (!recipe.CanLearnFromItem || HasLearnedRecipe(recipe))
            return;

        _learnedRecipes.Add(recipe);
        eventBag.AddEvent(new CharacterLearnedRecipeEvent(this, recipe));
    }

    /// <summary>
    /// Whether an action is queued and hasn't been asked for yet.
    /// </summary>
    public bool HasNextAction => _nextAction is not null;
    public bool HasTimeAdvancingAction => _nextAction is TimeAdvancingAction;

    public void SetNextAction(CharacterAction action)
    {
        _nextAction = action;
    }

    public void TrainWalking(World world, EventBag events)
    {
        if (++_athleticsSteps == 5)
        {
            _athleticsSteps = 0;
            AddSkillXp(CharacterSkill.Athletics, 1, events);
        }
        if (world.CurrentMap.IsWilderness && ++_survivalSteps == 5)
        {
            _survivalSteps = 0;
            AddSkillXp(CharacterSkill.Survival, 1, events);
        }
        if (HasBuff(typeof(Buffs.StealthBuff)))
        {
            world.RefreshStealth();
            if (world.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Any(x =>
                x.IsHostileTo(this, world) && world.CanSee(x, world.CurrentMap.GetInhabitantPosition(this)) && !world.IsAwareOf(x, this)))
                AddSkillXp(CharacterSkill.Sneaking, 2, events);
        }
    }

    public override void EndTurn(World world, EventBag eventBag)
    {
        ProcessFoodConsumption(world, eventBag);
        base.EndTurn(world, eventBag);
    }

    //Only the player needs to eat. Starving isn't an attack, it just takes HP.
    private void ProcessFoodConsumption(World world, EventBag eventBag)
    {
        float digestion = Math.Clamp(GetStat(CharacterStat.Digestion), 0f, 100f);
        if (digestion >= 100)
            return;
        if (GetResourceCurrentValue(CharacterResource.Food) == 0)
        {
            //Create a "Starve" action or something like that to encapsulate
            //the behaviour and create its own CharacterStarvedEvent.
            AlterResourceCurrentValue(CharacterResource.Hp, -StarvingDamage, eventBag);

            if (GetResourceCurrentValue(CharacterResource.Hp) == 0)
                Die(world, eventBag);
        }
        else
        {
            _foodProgress += 10000 - (int)Math.Round(digestion * 100);
            if (_foodProgress >= FoodConsumptionRounds * 10000)
            {
                _foodProgress -= FoodConsumptionRounds * 10000;
                AlterResourceCurrentValue(CharacterResource.Food, -1, eventBag);
            }
        }
    }

    public override void Die(World world, EventBag eventBag)
    {
        Point position = world.CurrentMap.GetInhabitantPosition(this);
        base.Die(world, eventBag);
        IsDead = true;
        _nextAction = null;
        eventBag.AddEvent(new PlayerCharacterDiedEvent(this));

        Headstone headstone = new Headstone(Guid.NewGuid(), this);
        world.CurrentMap.AddInhabitant(headstone, position);
        eventBag.AddEvent(new HeadstoneRaisedEvent(headstone, position));

        if (world.AllPlayersDead)
            eventBag.AddEvent(new AllPlayersDiedEvent());
    }

    //A dead player keeps its items, so it has them when it is resurrected.
    protected override void OnBeforeDying(World world, EventBag eventBag)
    {

    }

    /// <summary>
    /// Brings the player back to life with 1 HP, at least 10 food and everything else as it was when it died. Placing it on the map
    /// and in the turn queue is up to the caller (<see cref="Actions.ResurrectAction"/>).
    /// </summary>
    public void Resurrect(EventBag eventBag)
    {
        IsDead = false;
        TurnState = TurnState.WaitingForTurn;

        int missingFood = ResurrectionMinimumFood - GetResourceCurrentValue(CharacterResource.Food);
        if (missingFood > 0)
            AlterResourceCurrentValue(CharacterResource.Food, missingFood, eventBag);

        AlterResourceCurrentValue(CharacterResource.Hp, ResurrectionHp - GetResourceCurrentValue(CharacterResource.Hp), eventBag);
    }
}
