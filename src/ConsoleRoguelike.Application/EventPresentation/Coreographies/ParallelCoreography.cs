using ConsoleRoguelike.Application.EventPresentation.Audiovisuals;
using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.EventPresentation.Coreographies
{
    public class ParallelCoreography : Coreography
    {
        public ParallelCoreography(List<IAudiovisual> audiovisuals) : base(audiovisuals)
        {

        }

        public ParallelCoreography() : base(new List<IAudiovisual>())
        {

        }

        public ParallelCoreography(params IAudiovisual[] avs) : base(new List<IAudiovisual>(avs))
        {
        }

        public override void Start(RootScreen rootScreen)
        {
            for (int i = _audiovisuals.Count - 1; i >= 0; i--)
            {
                _audiovisuals[i].Start(rootScreen);
            }
        }

        public override void Update(TimeSpan delta)
        {
            for (int i = _audiovisuals.Count - 1; i >= 0; i--)
            {
                IAudiovisual audiovisual = _audiovisuals[i];

                if (audiovisual.Ended)
                {
                    audiovisual.Dispose();
                    _audiovisuals.Remove(audiovisual);
                }
                else
                {
                    audiovisual.Update(delta);
                }
            }

        }

        public override void Dispose()
        {

        }
    }
}