using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation.Presenters;

public class DealDamageOnHitEffectEventPresenter : EventPresenter<DealDamageOnHitEffectEvent>
{
    public DealDamageOnHitEffectEventPresenter(Event evt) : base(evt)
    {

    }

    public override bool Ended => true;

    public override void Dispose()
    {

    }

    public override void Update(TimeSpan delta)
    {

    }

    protected override void Start()
    {
        OnHitEffectIdentity identity = GameIdentities.Instance.OnHitEffectIdentityProvider.Get(_evt.OnHitEffect);
        if (_evt.Attacker == _rootScreen.Session.Hero)
        {
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-on-hit", ("effect", identity.OnEnemyDescriptor.GetDescription(_evt.Attacker, _evt.OnHitEffect))));
        } else if (_evt.Defender == _rootScreen.Session.Hero)
        {
            _rootScreen.MainScreen.LogScreen.PrintMessage(GameTexts.Instance.Get("log-on-hit", ("effect", identity.OnSelfDescriptor.GetDescription(_evt.Attacker, _evt.OnHitEffect))));
        }
    }
}