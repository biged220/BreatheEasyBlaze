namespace BreatheEasyBlaze.Breathing;

/// <summary>
/// Pure, deterministic mapping from elapsed time to where a looping breathing
/// pattern currently is. No timers/clocks involved, so it's trivial to unit test:
/// feed in an elapsed TimeSpan, assert the resulting phase/remaining time.
/// </summary>
public static class BreathingClock
{
    public static BreathingState GetState(BreathingPattern pattern, TimeSpan elapsed)
    {
        ArgumentNullException.ThrowIfNull(pattern);

        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), "Elapsed time cannot be negative.");
        }

        var cycleNumber = (long)(elapsed.Ticks / pattern.CycleDuration.Ticks);
        var elapsedInCycle = elapsed - (pattern.CycleDuration * cycleNumber);

        var cursor = TimeSpan.Zero;
        for (var i = 0; i < pattern.Phases.Count; i++)
        {
            var phase = pattern.Phases[i];
            var nextCursor = cursor + phase.Duration;
            var isLastPhase = i == pattern.Phases.Count - 1;

            if (elapsedInCycle < nextCursor || isLastPhase)
            {
                var timeInPhase = elapsedInCycle - cursor;
                return new BreathingState(
                    PhaseIndex: i,
                    Phase: phase,
                    TimeInPhase: timeInPhase,
                    TimeRemainingInPhase: phase.Duration - timeInPhase,
                    CycleNumber: cycleNumber);
            }

            cursor = nextCursor;
        }

        // Unreachable: the loop always returns on the last phase.
        throw new InvalidOperationException("Breathing pattern has no phases.");
    }

    /// <summary>
    /// Whether a round-limited session (roundCount full cycles of pattern) has finished
    /// by the given elapsed time. Pure arithmetic, kept alongside GetState for the same
    /// reason: no timers involved, trivial to unit test for off-by-one correctness.
    /// </summary>
    public static bool IsSessionComplete(BreathingPattern pattern, int roundCount, TimeSpan elapsed)
    {
        ArgumentNullException.ThrowIfNull(pattern);

        if (roundCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roundCount), "Round count must be positive.");
        }

        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), "Elapsed time cannot be negative.");
        }

        return elapsed >= pattern.CycleDuration * roundCount;
    }
}
