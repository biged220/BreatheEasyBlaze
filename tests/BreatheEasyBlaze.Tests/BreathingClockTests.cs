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
            new BreathingPattern("Invalid", BreathingPatternKind.Box, new[] { new BreathPhase(BreathPhaseKind.Inhale, TimeSpan.Zero) }));
    }

    [Fact]
    public void BreathingPattern_WithNoPhases_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new BreathingPattern("Empty", BreathingPatternKind.Box, Array.Empty<BreathPhase>()));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(7)]
    public void CreateBox_WithinRange_ProducesSymmetricPatternOfThatDuration(int secondsPerSide)
    {
        var pattern = BreathingPatternLibrary.CreateBox(secondsPerSide);

        Assert.Equal(BreathingPatternKind.Box, pattern.Kind);
        Assert.Equal(4, pattern.Phases.Count);
        Assert.All(pattern.Phases, p => Assert.Equal(TimeSpan.FromSeconds(secondsPerSide), p.Duration));
        Assert.Equal(TimeSpan.FromSeconds(secondsPerSide * 4), pattern.CycleDuration);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8)]
    public void CreateBox_OutOfRange_Throws(int secondsPerSide)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BreathingPatternLibrary.CreateBox(secondsPerSide));
    }

    [Theory]
    [InlineData(15, false)] // Box cycle is 16s; one second before 1 round done
    [InlineData(16, true)]  // exactly 1 round done
    [InlineData(17, true)]  // past 1 round done
    public void IsSessionComplete_OneRound_TriggersAtExactCycleBoundary(int elapsedSeconds, bool expectedComplete)
    {
        var result = BreathingClock.IsSessionComplete(BreathingPatternLibrary.Box, roundCount: 1, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedComplete, result);
    }

    [Theory]
    [InlineData(63, false)] // 4 rounds of Box = 64s
    [InlineData(64, true)]
    public void IsSessionComplete_MultipleRounds_TriggersAtExactCycleBoundary(int elapsedSeconds, bool expectedComplete)
    {
        var result = BreathingClock.IsSessionComplete(BreathingPatternLibrary.Box, roundCount: 4, TimeSpan.FromSeconds(elapsedSeconds));

        Assert.Equal(expectedComplete, result);
    }

    [Fact]
    public void IsSessionComplete_ZeroOrNegativeRoundCount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BreathingClock.IsSessionComplete(BreathingPatternLibrary.Box, roundCount: 0, TimeSpan.Zero));
    }

    [Fact]
    public void IsSessionComplete_NegativeElapsed_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BreathingClock.IsSessionComplete(BreathingPatternLibrary.Box, roundCount: 1, TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void IsSessionComplete_NullPattern_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            BreathingClock.IsSessionComplete(null!, roundCount: 1, TimeSpan.Zero));
    }
}
