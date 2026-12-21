using System.Diagnostics;

namespace BreatheEasyBlaze.Breathing;

/// <summary>
/// Drives a BreathingPattern in real time: ticks a stopwatch, maps elapsed time to a
/// BreathingState via the pure BreathingClock, and fires an audio cue whenever the phase
/// changes. This class has real-time/JS-interop side effects so it is not unit tested;
/// the state machine it wraps (BreathingClock) is.
/// </summary>
public sealed class BreathingSessionRunner(AudioCueService audioCueService) : IDisposable
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);

    private readonly Stopwatch _stopwatch = new();
    private CancellationTokenSource? _cts;
    private BreathingState? _lastState;

    public BreathingPattern Pattern { get; private set; } = BreathingPatternLibrary.Box;
    public BreathingState? CurrentState { get; private set; }
    public bool IsRunning { get; private set; }

    public event Action? StateChanged;

    public void SelectPattern(BreathingPattern pattern)
    {
        if (IsRunning)
        {
            return;
        }

        Pattern = pattern;
    }

    public async Task StartAsync()
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;
        _lastState = null;
        _stopwatch.Restart();
        _cts = new CancellationTokenSource();

        await audioCueService.InitializeAsync();

        using var timer = new PeriodicTimer(TickInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(_cts.Token))
            {
                Tick();
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when Stop() cancels the loop.
        }
    }

    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _cts?.Cancel();
        _stopwatch.Stop();
        CurrentState = null;
        StateChanged?.Invoke();
    }

    private void Tick()
    {
        var state = BreathingClock.GetState(Pattern, _stopwatch.Elapsed);
        CurrentState = state;

        var isNewPhase = _lastState is null
            || _lastState.Value.PhaseIndex != state.PhaseIndex
            || _lastState.Value.CycleNumber != state.CycleNumber;

        if (isNewPhase)
        {
            _ = audioCueService.PlayCueAsync(state.Phase.Kind);
        }

        _lastState = state;
        StateChanged?.Invoke();
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
