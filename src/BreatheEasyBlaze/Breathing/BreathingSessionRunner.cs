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
    public const int MinRoundCount = 1;
    public const int MaxRoundCount = 20;

    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);

    private readonly Stopwatch _stopwatch = new();
    private CancellationTokenSource? _cts;
    private BreathingState? _lastState;

    public BreathingPattern Pattern { get; private set; } = BreathingPatternLibrary.Box;
    public int RoundCount { get; private set; } = 4;
    public int BoxIntervalSeconds { get; private set; } = BreathingPatternLibrary.DefaultBoxIntervalSeconds;
    public BreathingState? CurrentState { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsCompleted { get; private set; }

    public int? CurrentRound => CurrentState is { } state ? (int)state.CycleNumber + 1 : null;

    public event Action? StateChanged;

    public void SelectPattern(BreathingPattern pattern)
    {
        if (IsRunning)
        {
            return;
        }

        // Box's interval is adjustable, so always (re)build it from the currently
        // selected interval rather than using the fixed-duration library instance.
        Pattern = pattern.Kind == BreathingPatternKind.Box
            ? BreathingPatternLibrary.CreateBox(BoxIntervalSeconds)
            : pattern;
    }

    public void SelectRoundCount(int roundCount)
    {
        if (IsRunning || roundCount < MinRoundCount || roundCount > MaxRoundCount)
        {
            return;
        }

        RoundCount = roundCount;
    }

    public void SelectBoxIntervalSeconds(int seconds)
    {
        if (IsRunning
            || seconds < BreathingPatternLibrary.MinBoxIntervalSeconds
            || seconds > BreathingPatternLibrary.MaxBoxIntervalSeconds)
        {
            return;
        }

        BoxIntervalSeconds = seconds;
        if (Pattern.Kind == BreathingPatternKind.Box)
        {
            Pattern = BreathingPatternLibrary.CreateBox(seconds);
        }
    }

    public async Task StartAsync()
    {
        if (IsRunning)
        {
            return;
        }

        IsRunning = true;
        IsCompleted = false;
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
            // Expected when Stop() or Complete() cancels the loop.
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
        var elapsed = _stopwatch.Elapsed;

        if (BreathingClock.IsSessionComplete(Pattern, RoundCount, elapsed))
        {
            Complete();
            return;
        }

        var state = BreathingClock.GetState(Pattern, elapsed);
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

    private void Complete()
    {
        IsRunning = false;
        IsCompleted = true;
        _cts?.Cancel();
        _stopwatch.Stop();
        CurrentState = null;
        _ = audioCueService.PlayCompletionCueAsync();
        StateChanged?.Invoke();
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
