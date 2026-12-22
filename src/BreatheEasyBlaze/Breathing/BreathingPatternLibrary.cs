namespace BreatheEasyBlaze.Breathing;

public static class BreathingPatternLibrary
{
    public const int MinBoxIntervalSeconds = 2;
    public const int MaxBoxIntervalSeconds = 7;
    public const int DefaultBoxIntervalSeconds = 4;

    public static BreathingPattern CreateBox(int secondsPerSide)
    {
        if (secondsPerSide < MinBoxIntervalSeconds || secondsPerSide > MaxBoxIntervalSeconds)
        {
            throw new ArgumentOutOfRangeException(
                nameof(secondsPerSide),
                $"Box interval must be between {MinBoxIntervalSeconds} and {MaxBoxIntervalSeconds} seconds.");
        }

        var duration = TimeSpan.FromSeconds(secondsPerSide);
        return new BreathingPattern(
            "Box Breathing",
            BreathingPatternKind.Box,
            new[]
            {
                new BreathPhase(BreathPhaseKind.Inhale, duration),
                new BreathPhase(BreathPhaseKind.HoldAfterInhale, duration),
                new BreathPhase(BreathPhaseKind.Exhale, duration),
                new BreathPhase(BreathPhaseKind.HoldAfterExhale, duration),
            });
    }

    public static readonly BreathingPattern Box = CreateBox(DefaultBoxIntervalSeconds);

    public static readonly BreathingPattern FourSevenEight = new(
        "4-7-8 Relaxation",
        BreathingPatternKind.FourSevenEight,
        new[]
        {
            new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.HoldAfterInhale, TimeSpan.FromSeconds(7)),
            new BreathPhase(BreathPhaseKind.Exhale, TimeSpan.FromSeconds(8)),
        });

    public static readonly BreathingPattern Calm46 = new(
        "Calm 4-6",
        BreathingPatternKind.Calm46,
        new[]
        {
            new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.Exhale, TimeSpan.FromSeconds(6)),
        });

    public static readonly IReadOnlyList<BreathingPattern> All = new[] { Box, FourSevenEight, Calm46 };
}
