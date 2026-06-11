namespace TheAdventure;

// AI-generated
public sealed class SpriteAnimation
{
    private double _timer;

    public int CurrentFrame { get; private set; }

    public void Update(double deltaSeconds, int frameCount, double secondsPerFrame)
    {
        if (frameCount <= 1)
        {
            CurrentFrame = 0;
            return;
        }

        _timer += deltaSeconds;
        while (_timer >= secondsPerFrame)
        {
            _timer -= secondsPerFrame;
            CurrentFrame = (CurrentFrame + 1) % frameCount;
        }
    }

    public void Reset()
    {
        _timer = 0;
        CurrentFrame = 0;
    }
}
// end AI-generated
