using Microsoft.JSInterop;

namespace BreatheEasyBlaze.Breathing;

public sealed class AudioCueService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private Task<IJSObjectReference>? _moduleTask;
    private bool _initialized;

    /// <summary>
    /// Loads the JS module, swallowing any failure (e.g. unsupported browser) so audio
    /// cue problems never break the breathing session itself.
    /// </summary>
    private async Task<IJSObjectReference?> GetModuleAsync()
    {
        try
        {
            return await (_moduleTask ??= jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/audio-cues.js").AsTask());
        }
        catch (JSException)
        {
            return null;
        }
    }

    /// <summary>
    /// Must be called from a user-gesture handler (e.g. the Start button click).
    /// Browsers block AudioContext creation/resume outside a user gesture.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        var module = await GetModuleAsync();
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("initAudio");
            _initialized = true;
        }
        catch (JSException)
        {
            // Run silently rather than breaking the breathing session over a missing audio cue.
        }
    }

    public async Task PlayCueAsync(BreathPhaseKind kind)
    {
        if (!_initialized)
        {
            return;
        }

        var module = await GetModuleAsync();
        if (module is null)
        {
            return;
        }

        try
        {
            var (frequency, durationMs) = ToneFor(kind);
            await module.InvokeVoidAsync("playTone", frequency, durationMs);
        }
        catch (JSException)
        {
            // Called fire-and-forget from the session timer tick - swallow so a transient
            // audio failure can't surface as an unobserved task exception.
        }
    }

    public async Task PlayCompletionCueAsync()
    {
        if (!_initialized)
        {
            return;
        }

        var module = await GetModuleAsync();
        if (module is null)
        {
            return;
        }

        try
        {
            await module.InvokeVoidAsync("playCompletionChime");
        }
        catch (JSException)
        {
            // Fire-and-forget from the session timer tick - swallow so a transient audio
            // failure can't surface as an unobserved task exception.
        }
    }

    private static (double Frequency, int DurationMs) ToneFor(BreathPhaseKind kind) => kind switch
    {
        BreathPhaseKind.Inhale => (523.25, 220),
        BreathPhaseKind.HoldAfterInhale => (659.25, 150),
        BreathPhaseKind.Exhale => (392.00, 220),
        BreathPhaseKind.HoldAfterExhale => (329.63, 150),
        _ => (440.0, 150),
    };

    public async ValueTask DisposeAsync()
    {
        if (_moduleTask is null)
        {
            return;
        }

        try
        {
            var module = await _moduleTask;
            await module.DisposeAsync();
        }
        catch (JSException)
        {
            // Module never loaded successfully - nothing to dispose.
        }
    }
}
