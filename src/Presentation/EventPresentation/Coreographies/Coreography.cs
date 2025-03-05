using ConsoleRoguelike.Screens;
using Presentation.EventPresentation.Audiovisuals;
using System.Collections.Generic;
using System.Linq;

namespace Presentation.EventPresentation.Coreographies;

public abstract class Coreography
{
    protected List<IAudiovisual> _audiovisuals;
    public bool Ended => !_audiovisuals.Any();

    public Coreography(List<IAudiovisual> audiovisuals)
    {
        _audiovisuals = audiovisuals;
    }

    public Coreography AddAudiovisual(IAudiovisual audiovisual)
    {
        _audiovisuals.Add(audiovisual);
        return this;
    }
    public abstract void Update(TimeSpan delta);
    public abstract void Start(RootScreen rootScreen);
    public abstract void Dispose();
}