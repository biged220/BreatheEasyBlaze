namespace BreatheEasyBlaze.Breathing;

public static class BreathingPatternLibrary
{
    public static readonly BreathingPattern Box = new(
        "Box Breathing",
        new[]
        {
            new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.HoldAfterInhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.Exhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.HoldAfterExhale, TimeSpan.FromSeconds(4)),
        });

    public static readonly BreathingPattern FourSevenEight = new(
        "4-7-8 Relaxation",
        new[]
        {
            new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.HoldAfterInhale, TimeSpan.FromSeconds(7)),
            new BreathPhase(BreathPhaseKind.Exhale, TimeSpan.FromSeconds(8)),
        });

    public static readonly BreathingPattern Calm46 = new(
        "Calm 4-6",
        new[]
        {
            new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.FromSeconds(4)),
            new BreathPhase(BreathPhaseKind.Exhale, TimeSpan.FromSeconds(6)),
        });

    public static readonly IReadOnlyList<BreathingPattern> All = new[] { Box, FourSevenEight, Calm46 };
}
