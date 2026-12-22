let audioContext;

export function initAudio() {
    if (!audioContext) {
        audioContext = new (window.AudioContext || window.webkitAudioContext)();
    }
    if (audioContext.state === "suspended") {
        audioContext.resume();
    }
}

export function playTone(frequency, durationMs) {
    if (!audioContext) {
        return;
    }

    scheduleTone(frequency, audioContext.currentTime, durationMs / 1000);
}

// Short ascending triad, distinct from the single-tone phase cues, so a finished
// session is unmistakable even with your eyes closed.
export function playCompletionChime() {
    if (!audioContext) {
        return;
    }

    const now = audioContext.currentTime;
    const notes = [523.25, 659.25, 783.99]; // C5, E5, G5
    notes.forEach((frequency, i) => scheduleTone(frequency, now + i * 0.12, 0.18));
}

function scheduleTone(frequency, startTime, durationSec) {
    const oscillator = audioContext.createOscillator();
    oscillator.type = "sine";
    oscillator.frequency.setValueAtTime(frequency, startTime);

    // Short linear ramp up/down avoids an audible click at start/end of the tone.
    const gainNode = audioContext.createGain();
    gainNode.gain.setValueAtTime(0, startTime);
    gainNode.gain.linearRampToValueAtTime(0.2, startTime + 0.02);
    gainNode.gain.linearRampToValueAtTime(0, startTime + durationSec);

    oscillator.connect(gainNode);
    gainNode.connect(audioContext.destination);

    oscillator.start(startTime);
    oscillator.stop(startTime + durationSec + 0.02);
}
