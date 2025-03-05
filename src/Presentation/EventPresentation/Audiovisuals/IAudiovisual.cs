using ConsoleRoguelike.Screens;

namespace Presentation.EventPresentation.Audiovisuals;

public interface IAudiovisual
{
    public abstract bool Ended { get; }
    public abstract void Start(RootScreen rootScreen);
    public abstract void Update(TimeSpan delta);
    public abstract void Dispose();
}