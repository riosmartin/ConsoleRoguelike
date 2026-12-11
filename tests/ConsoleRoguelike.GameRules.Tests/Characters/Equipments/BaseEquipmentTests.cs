namespace ConsoleRoguelike.GameRules.Tests.Characters.Equipments;

public class BaseEquipmentTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructor_AssignsBodyPartsAndStartsWithoutMutators()
    {
        TestEquipment equipment = new TestEquipment(BodyPart.Hands, BodyPart.Feet);

        Assert.Equal(new[] { BodyPart.Hands, BodyPart.Feet }, equipment.BodyParts);
        Assert.Empty(equipment.CharacterMutators);
    }

    [Fact]
    public void AddAndRemoveCharacterMutator_UpdateTheMutatorList()
    {
        TestEquipment equipment = new TestEquipment(BodyPart.Head);
        StatMutator mutator = new StatMutator(CharacterStat.Dodge, 1);

        equipment.AddCharacterMutator(mutator);
        Assert.Equal(new CharacterMutator[] { mutator }, equipment.CharacterMutators);

        equipment.RemoveCharacterMutator(mutator);
        Assert.Empty(equipment.CharacterMutators);
    }

    [Fact]
    public void OnEquippedAndOnUnequipped_ApplyAndRevertEveryMutator()
    {
        TestCreature character = new TestCreature(maxHp: 100);
        TestEquipment equipment = new TestEquipment(BodyPart.Head);
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2));
        equipment.AddCharacterMutator(new MaxResourceValueMutator(CharacterResource.Hp, 10));
        equipment.AddCharacterMutator(new BonusSkillMutator(CharacterSkill.Swords, 3));

        equipment.OnEquipped(character, _eventBag);
        Assert.Equal(2, character.GetStat(CharacterStat.Dodge));
        Assert.Equal(110, character.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(3, character.GetSkill(CharacterSkill.Swords));

        equipment.OnUnequipped(character, _eventBag);
        Assert.Equal(0, character.GetStat(CharacterStat.Dodge));
        Assert.Equal(100, character.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(0, character.GetSkill(CharacterSkill.Swords));
    }
}
