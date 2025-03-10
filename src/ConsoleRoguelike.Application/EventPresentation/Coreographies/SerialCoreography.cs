using ConsoleRoguelike.Application.EventPresentation.Audiovisuals;
using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.EventPresentation.Coreographies;

public class SerialCoreography : Coreography
{
    private IAudiovisual _current;
    private RootScreen _rootScreen;
    public SerialCoreography(List<IAudiovisual> audiovisuals) : base(audiovisuals)
    {

    }

    public SerialCoreography() : base(new List<IAudiovisual>())
    {

    }

    public SerialCoreography(params IAudiovisual[] avs) : base(new List<IAudiovisual>(avs))
    {

    }

    public override void Update(TimeSpan delta)
    {
        if (_current is null)
        {
            _current = _audiovisuals.First();
            _current.Start(_rootScreen);
        }

        if (_current.Ended)
        {
            _audiovisuals.Remove(_current);
            _current.Dispose();
            _current = null;
            return;
        }

        _current.Update(delta);
    }

    public override void Start(RootScreen rootScreen)
    {
        _rootScreen = rootScreen;
        _current = null;
    }

    public override void Dispose()
    {

    }
}