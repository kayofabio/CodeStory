import math
import struct
import wave
from pathlib import Path

rate = 44100
length = 0.13
samples = []
for i in range(round(rate * length)):
    t = i / rate
    value = 0.0
    # Two soft ascending notes, with rounded attacks and short decays.
    for start, freq, gain, duration in [(0.0, 783.99, 0.16, 0.075), (0.035, 1046.50, 0.12, 0.085)]:
        u = t - start
        if 0 <= u < duration:
            attack = min(u / 0.004, 1.0)
            release = min((duration - u) / 0.012, 1.0)
            env = attack * release * math.exp(-u * 38)
            tone = math.sin(2 * math.pi * freq * u) + 0.14 * math.sin(2 * math.pi * freq * 3 * u)
            value += gain * env * tone
    samples.append(value)
path = Path('output/audio-previews/codestory-hover-v1.wav')
with wave.open(str(path), 'wb') as out:
    out.setnchannels(1)
    out.setsampwidth(2)
    out.setframerate(rate)
    out.writeframes(b''.join(struct.pack('<h', round(max(-1, min(1, v)) * 32767)) for v in samples))
with wave.open(str(path), 'rb') as check:
    print(f'{path.resolve()} | {check.getnframes()/check.getframerate():.2f}s | PCM 16-bit | peak {max(abs(v) for v in samples):.3f}')
