using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Signposts;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class GameIdentities
{
    public static readonly GameIdentities Instance = new GameIdentities();
    public TileIdentityProvider TileIdentityProvider { get; private set; }
    public TileInhabitantIdentityProvider TileInhabitantIdentityProvider { get; private set; }
    public SkillIdentityProvider SkillIdentityProvider { get; private set; }
    public ItemCategoryIdentityProvider ItemCategoryIdentityProvider { get; private set; }
    public MaterialIdentityProvider MaterialIdentityProvider { get; private set; }
    public ItemIdentityProvider ItemIdentityProvider { get; private set; }
    public AbilityIdentityProvider AbilityIdentityProvider { get; private set; }
    public CharacterResourceIdentityProvider CharacterResourceIdentityProvider { get; private set; }
    public CharacterAttributeIdentityProvider CharacterAttributeIdentityProvider { get; private set; }
    public StatIdentityProvider StatIdentityProvider { get; private set; }
    public DamageTypeIdentityProvider DamageTypeIdentityProvider { get; private set; }
    public OnHitEffectIdentityProvider OnHitEffectIdentityProvider { get; private set; }
    public ItemEnchantmentIdentityProvider ItemEnchantmentIdentityProvider { get; private set; }
    public ConversationPageIdentityProvider ConversationPageIdentityProvider { get; private set; }
    public ConversationChoiceIdentityProvider ConversationChoiceIdentityProvider { get; private set; }
    public SignpostMessageIdentityProvider SignpostMessageIdentityProvider { get; private set; }
    
    private GameIdentities()
    {
        
    }

    public void Initialize(TileInhabitantIdentityProvider tileInhabitantIdentityProvider,
                           TileIdentityProvider tileIdentityProvider,
                           SkillIdentityProvider skillIdentityProvider,
                           AbilityIdentityProvider abilityIdentityProvider,
                           CharacterResourceIdentityProvider characterResourceIdentityProvider,
                           CharacterAttributeIdentityProvider characterAttributeIdentityProvider,
                           StatIdentityProvider statIdentityProvider,
                           ItemCategoryIdentityProvider itemCategoryIdentityProvider,
                           ItemIdentityProvider itemIdentityProvider,
                           MaterialIdentityProvider materialIdentityProvider,
                           DamageTypeIdentityProvider damageTypeIdentityProvider,
                           OnHitEffectIdentityProvider onHitEffectIdentityProvider,
                           ItemEnchantmentIdentityProvider itemEnchantmentIdentityProvider,
                           ConversationPageIdentityProvider conversationPageIdentityProvider,
                           ConversationChoiceIdentityProvider conversationChoiceIdentityProvider,
                           SignpostMessageIdentityProvider signpostMessageIdentityProvider)
    {
        TileInhabitantIdentityProvider = tileInhabitantIdentityProvider;
        TileIdentityProvider = tileIdentityProvider;
        SkillIdentityProvider = skillIdentityProvider;
        AbilityIdentityProvider = abilityIdentityProvider;
        CharacterResourceIdentityProvider = characterResourceIdentityProvider;
        CharacterAttributeIdentityProvider = characterAttributeIdentityProvider;
        ItemCategoryIdentityProvider = itemCategoryIdentityProvider;
        MaterialIdentityProvider = materialIdentityProvider;
        ItemIdentityProvider = itemIdentityProvider;
        StatIdentityProvider = statIdentityProvider;
        DamageTypeIdentityProvider = damageTypeIdentityProvider;
        OnHitEffectIdentityProvider = onHitEffectIdentityProvider;
        ItemEnchantmentIdentityProvider = itemEnchantmentIdentityProvider;
        ConversationPageIdentityProvider = conversationPageIdentityProvider;
        ConversationChoiceIdentityProvider = conversationChoiceIdentityProvider;
        SignpostMessageIdentityProvider = signpostMessageIdentityProvider;
    }
}