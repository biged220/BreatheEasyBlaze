namespace BreatheEasyBlaze.Breathing;

public sealed class BreathingPattern
{
    public string Name { get; }
    public BreathingPatternKind Kind { get; }
    public IReadOnlyList<BreathPhase> Phases { get; }
    public TimeSpan CycleDuration { get; }

    public BreathingPattern(string name, BreathingPatternKind kind, IReadOnlyList<BreathPhase> phases)
    {
        if (phases.Count == 0)
        {
            throw new ArgumentException("A breathing pattern needs at least one phase.", nameof(phases));
        }

        if (phases.Any(p => p.Duration <= TimeSpan.Zero))
        {
            throw new ArgumentException("Phase durations must be positive. Omit phases that should be skipped (e.g. no hold).", nameof(phases));
        }

        Name = name;
        Kind = kind;
        Phases = phases;
        CycleDuration = phases.Aggregate(TimeSpan.Zero, (total, p) => total + p.Duration);
    }
}
