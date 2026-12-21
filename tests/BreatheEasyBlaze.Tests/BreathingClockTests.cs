using BreatheEasyBlaze.Breathing;

namespace BreatheEasyBlaze.Tests;

public class BreathingClockTests
{
    [Theory]
    [InlineData(0, BreathPhaseKind.Inhale, 0)]
    [InlineData(3, BreathPhaseKind.Inhale, 3)]
    [InlineData(4, BreathPhaseKind.HoldAfterInhale, 0)]
    [InlineData(7, BreathPhaseKind.HoldAfterInhale, 3)]
    [InlineData(8, BreathPhaseKind.Exhale, 0)]
    [InlineData(11, BreathPhaseKind.Exhale, 3)]
    [InlineData(12, BreathPhaseKind.HoldAfterExhale, 0)]
    [InlineData(15, BreathPhaseKind.HoldAfterExhale, 3)]
    public void Box_WithinFirstCycle_ReturnsExpectedPhaseAndTimeInPhase(int elapsedSeconds, BreathPhaseKind expectedKind, int expectedTimeInPhaseSeconds)
    {
        var state = BreathingClock.GetState(BreathingPatternLibrary.Box, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedKind, state.Phase.Kind);
        Assert.Equal(TimeSpan.FromSeconds(expectedTimeInPhaseSeconds), state.TimeInPhase);
        Assert.Equal(0, state.CycleNumber);
    }

    [Fact]
    public void Box_RemainingTime_CountsDownToZeroAtEndOfPhase()
    {
        var state = BreathingClock.GetState(BreathingPatternLibrary.Box, TimeSpan.FromSeconds(1));

        Assert.Equal(TimeSpan.FromSeconds(3), state.TimeRemainingInPhase);
    }

    [Theory]
    [InlineData(16, 1, BreathPhaseKind.Inhale)]
    [InlineData(17, 1, BreathPhaseKind.Inhale)]
    [InlineData(32, 2, BreathPhaseKind.Inhale)]
    [InlineData(31, 1, BreathPhaseKind.HoldAfterExhale)]
    public void Box_LoopsIndefinitely_AcrossCycleBoundaries(int elapsedSeconds, long expectedCycle, BreathPhaseKind expectedKind)
    {
        var state = BreathingClock.GetState(BreathingPatternLibrary.Box, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedCycle, state.CycleNumber);
        Assert.Equal(expectedKind, state.Phase.Kind);
    }

    [Theory]
    [InlineData(0, BreathPhaseKind.Inhale)]
    [InlineData(3, BreathPhaseKind.Inhale)]
    [InlineData(4, BreathPhaseKind.HoldAfterInhale)]
    [InlineData(10, BreathPhaseKind.HoldAfterInhale)]
    [InlineData(11, BreathPhaseKind.Exhale)]
    [InlineData(18, BreathPhaseKind.Exhale)]
    [InlineData(19, BreathPhaseKind.Inhale)] // next cycle: 4+7+8=19s
    public void FourSevenEight_HasNoFinalHold_AndLoopsCorrectly(int elapsedSeconds, BreathPhaseKind expectedKind)
    {
        var state = BreathingClock.GetState(BreathingPatternLibrary.FourSevenEight, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedKind, state.Phase.Kind);
    }

    [Theory]
    [InlineData(0, BreathPhaseKind.Inhale)]
    [InlineData(3, BreathPhaseKind.Inhale)]
    [InlineData(4, BreathPhaseKind.Exhale)]
    [InlineData(9, BreathPhaseKind.Exhale)]
    [InlineData(10, BreathPhaseKind.Inhale)] // next cycle: 4+6=10s
    public void Calm46_HasNoHolds_AndLoopsCorrectly(int elapsedSeconds, BreathPhaseKind expectedKind)
    {
        var state = BreathingClock.GetState(BreathingPatternLibrary.Calm46, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedKind, state.Phase.Kind);
    }

    [Fact]
    public void GetState_NegativeElapsed_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BreathingClock.GetState(BreathingPatternLibrary.Box, TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void GetState_NullPattern_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            BreathingClock.GetState(null!, TimeSpan.Zero));
    }

    [Fact]
    public void BreathingPattern_WithZeroDurationPhase_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new BreathingPattern("Invalid", new[] { new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.Zero) }));
    }

    [Fact]
    public void BreathingPattern_WithNoPhases_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new BreathingPattern("Empty", Array.Empty<BreathPhase>()));
    }
}
