using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.EventPresentation.Audiovisuals;

public class CustomInstantAudiovisual : IAudiovisual
{
    private readonly Action _action;
    public bool Ended => true;

    public CustomInstantAudiovisual(Action action)
    {
        _action = action;
    }

    public void Dispose()
    {

    }

    public void Start(RootScreen rootScreen)
    {
        _action.Invoke();
    }

    public void Update(TimeSpan delta)
    {

    }
}