using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class GatherAction : CharacterAction
{
    public Point Target { get; }
    public Guid NodeId { get; }
    public Guid ToolId { get; }

    public GatherAction(Point target, Guid nodeId, Guid toolId)
    {
        Target = target;
        NodeId = nodeId;
        ToolId = toolId;
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter gatherer || !world.CurrentMap.InhabitantExists(performer))
            return new InvalidPerformerResult(performer);

        if (!world.CurrentMap.GetInhabitantPosition(performer).IsAdjacent(Target))
            return new OutOfRangeResult();

        if (world.CurrentMap.GetInhabitantAt(Target) is not ResourceNode node || node.Id != NodeId)
            return new InvalidTargetResult();

        GatheringTool tool = FindTool(gatherer);
        if (tool is null || tool.GatheringActivity != node.GatheringActivity)
            return new GatheringToolRequiredResult(node.GatheringActivity);

        int cost = GatheringRules.GetConditionCost(tool);
        if (tool.Condition.CurrentValue < cost)
            return new NotEnoughConditionResult(tool, cost);

        return new SuccessfulActionResult();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        PlayerCharacter gatherer = (PlayerCharacter)performer;
        ResourceNode node = (ResourceNode)world.CurrentMap.GetInhabitantAt(Target);
        GatheringTool tool = FindTool(gatherer);
        Item resource = node.CreateResource(GatheringRules.GetQuality(tool, Rng.Int(-GatheringRules.QualityVariation, GatheringRules.QualityVariation)));
        gatherer.AddItem(resource);
        tool.AlterCondition(-GatheringRules.GetConditionCost(tool), eventBag);


        bool depleted = Rng.Float(0, 1) < GatheringRules.GetDepletionChance(gatherer);
        if (depleted)
        {
            world.CurrentMap.DepletedResources.Add(new Maps.DepletedResource(node.GetType().FullName, Target));
            world.CurrentMap.RemoveInhabitant(node);
        }

        SkillExperience.Award(gatherer, CharacterSkill.Survival, 4, eventBag);
        eventBag.AddEvent(new CharacterGatheredResourceEvent(gatherer, resource, tool, node, Target, depleted, tool.Condition.CurrentValue));
    }

    private GatheringTool FindTool(Humanoid gatherer) => gatherer.GetItems().OfType<GatheringTool>().FirstOrDefault(x => x.Id == ToolId);

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer) => new Dictionary<CharacterResource, int>();
}
