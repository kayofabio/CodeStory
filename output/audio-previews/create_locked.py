import math
import struct
import wave
from pathlib import Path

# A soft descending retro 'not yet': distinct from the ascending hover cue.
rate = 44100
duration = 0.34
samples = []
for i in range(round(rate * duration)):
    t = i / rate
    value = 0.0
    for start, frequency, length, gain in [
        (0.0, 392.0, 0.12, 0.19),
        (0.13, 261.63, 0.19, 0.21),
    ]:
        u = t - start
        if 0 <= u < length:
            envelope = min(u / 0.006, 1) * min((length - u) / 0.035, 1)
            envelope *= math.exp(-u * 7)
            phase = 2 * math.pi * frequency * u
            tone = math.sin(phase) + 0.22 * math.sin(3 * phase) + 0.07 * math.sin(5 * phase)
            value += gain * envelope * tone
    samples.append(value)

path = Path(__file__).with_name('codestory-locked-v1.wav')
with wave.open(str(path), 'wb') as output:
    output.setnchannels(1)
    output.setsampwidth(2)
    output.setframerate(rate)
    output.writeframes(b''.join(struct.pack('<h', round(v * 32767)) for v in samples))

with wave.open(str(path), 'rb') as check:
    assert check.getnframes() == len(samples)
    assert max(abs(v) for v in samples) < 1
    print(f'{path.resolve()} | {check.getnframes() / rate:.2f}s | PCM 16-bit mono | peak {max(abs(v) for v in samples):.3f}')
