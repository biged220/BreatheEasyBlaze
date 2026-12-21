namespace BreatheEasyBlaze.Breathing;

public readonly record struct BreathingState(
    int PhaseIndex,
    BreathPhase Phase,
    TimeSpan TimeInPhase,
    TimeSpan TimeRemainingInPhase,
    long CycleNumber);
