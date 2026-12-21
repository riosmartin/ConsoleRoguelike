using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class CharacterBuffChangedEventPresenter : EventPresenter<CharacterBuffChangedEvent>
{
    public CharacterBuffChangedEventPresenter(Event evt) : base(evt) { }
    public override bool Ended => true;
    public override void Dispose() { }
    public override void Update(TimeSpan delta) { }

    protected override void Start()
    {
        if (_evt.Character != _rootScreen.Session.Hero)
            return;
        string key = _evt.BuffType switch
        {
            "StealthBuff" => "ui-buff-stealth",
            "EvasionBuff" => "ui-buff-evasion",
            "CloakOfShadowsBuff" => "ui-buff-cloak",
            "AdrenalineRushBuff" => "ui-buff-adrenaline",
            "BleedingBuff" => "ui-buff-bleeding",
            "StunBuff" => "ui-buff-stun",
            "StaggerBuff" => "ui-buff-stagger",
            "HamstringBuff" => "ui-buff-hamstring",
            "ParryBuff" => "ui-buff-parry",
            _ => null,
        };
        if (key is null)
            return;
        string message = _evt.Active ? "log-buff-applied" : "log-buff-expired";
        _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get(message, ("buff", GameTexts.Instance.Get(key))));
    }
}