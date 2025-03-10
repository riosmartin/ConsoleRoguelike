using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.EventPresentation;

public interface IEventPresenter
{
    public abstract bool Ended { get; }
    void Start(RootScreen rootScreen);
    void Update(TimeSpan delta);
    void Dispose();
}