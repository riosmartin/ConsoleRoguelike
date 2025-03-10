using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.EventPresentation.Audiovisuals;

public class WaitAudiovisual : IAudiovisual
{
    private readonly float _duration;
    private double _timeLeft;
    public bool Ended => _timeLeft <= 0;

    public WaitAudiovisual(float duration)
    {
        _duration = duration;
    }

    public void Dispose()
    {

    }

    public void Start(RootScreen rootScreen)
    {
        _timeLeft = _duration;
    }

    public void Update(TimeSpan delta)
    {
        _timeLeft -= delta.TotalSeconds;
    }
}