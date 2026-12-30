using System.Diagnostics;

namespace Vultaik;

public sealed class GameTime
{
    private readonly Stopwatch _clock = new();
    private double _previousTime;

    public float DeltaTime { get; private set; }
    public double TotalTime => _clock.Elapsed.TotalSeconds;

    public void Reset()
    {
        _clock.Restart();
        _previousTime = 0.0;
        DeltaTime = 0.0f;
    }

    public void Update()
    {
        double currentTime = _clock.Elapsed.TotalSeconds;
        float elapsed = (float)(currentTime - _previousTime);

        _previousTime = currentTime;
        DeltaTime = Math.Min(elapsed, 0.1f);
    }
}