"""Makes all sound effects and jingles of The Painter's Journey from numbers.

Run it from the project folder:  python3 ArtSource/sounds.py
It writes one .wav per sound into Assets/_Game/Audio/SFX/ (mono, 44100 Hz, 16 bit).
The result is always the same until a number changes. To make a sound shorter, lower or softer,
change its numbers in SOUNDS and run the script again.

A sound is made of layers that play together. The numbers of one layer:
  wave    sine and triangle are soft, saw is rough, noise has no note, box is a music-box note
  hz      the pitch, or (from, to) for a slide
  length  seconds
  vol     loudness compared to the other layers of the same sound
  at      seconds before the layer starts
  attack  seconds until it is at its loudest. Short is a hit, long is a swell
  fade    how fast it dies away. 1 is even, 3 is fast
  low     lets only what is below this pitch through, or (from, to) for a slide. Lower is darker
  band    lets only what is around this pitch through, or (from, to). For swishes and quacks
  shake   (times per second, how much from 0 to 1): the loudness goes up and down
"""
import math
import os
import random
import struct
import wave as wavefile

RATE = 44100
FOLDER = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "_Game", "Audio", "SFX")

# Notes of A minor, the dark key of the game.
A3, C4, E4, A4, C5, D5, E5, G5, A5, C6, CIS6, E6, A6 = (
    220.00, 261.63, 329.63, 440.00, 523.25, 587.33, 659.26, 783.99, 880.00, 1046.50, 1108.73, 1318.51, 1760.00)


def layer(wave, hz, length, vol=1.0, at=0.0, attack=0.004, fade=2.0, low=None, band=None, shake=None):
    return dict(wave=wave, hz=hz, length=length, vol=vol, at=at, attack=attack, fade=fade, low=low, band=band, shake=shake)


def note(hz, at, length, vol=1.0):
    return layer("box", hz, length, vol, at, attack=0.002, fade=2.5)


SOUNDS = {
    # The painter
    "footstep": [
        layer("noise", 0, 0.05, 0.6, low=(1100, 300)),
        layer("sine", (190, 110), 0.10, 1.0, fade=3)],
    "jump": [
        layer("triangle", (200, 420), 0.20, 1.0, attack=0.01, fade=1.5, low=1800),
        layer("noise", 0, 0.16, 0.5, attack=0.04, band=(500, 1400))],
    "land": [
        layer("sine", (210, 80), 0.16, 1.0, fade=2.5),
        layer("noise", 0, 0.08, 0.7, low=(1200, 250))],
    "brush-swing": [
        layer("noise", 0, 0.18, 1.0, attack=0.06, fade=1.6, band=(700, 2400))],
    "brush-hit": [
        layer("triangle", (340, 110), 0.16, 1.0, fade=2.5, low=2200),
        layer("noise", 0, 0.07, 0.9, low=(3000, 500))],
    "blob-washed": [
        layer("sine", (260, 820), 0.10, 0.9, attack=0.01),
        layer("sine", (340, 1050), 0.11, 0.8, at=0.09, attack=0.01),
        layer("noise", 0, 0.20, 0.4, attack=0.03, band=(1800, 800))],
    "hurt": [
        layer("triangle", (330, 165), 0.27, 1.0, fade=1.6, low=1600),
        layer("triangle", (350, 175), 0.27, 0.8, fade=1.6, low=1600),
        layer("noise", 0, 0.06, 0.7, low=(2000, 400))],
    "fall": [
        layer("triangle", (520, 90), 0.40, 1.0, attack=0.02, fade=1.0, low=1500),
        layer("noise", 0, 0.38, 0.4, attack=0.1, fade=1.2, band=(1500, 300)),
        layer("sine", (150, 60), 0.12, 1.2, at=0.36)],
    # The duck and the paint pot
    "duck-notices": [
        layer("saw", (250, 200), 0.13, 1.0, attack=0.01, fade=1.0, band=900),
        layer("saw", (290, 215), 0.18, 1.2, at=0.18, attack=0.01, fade=1.3, band=1000)],
    "duck-jumps": [
        layer("saw", (190, 330), 0.18, 1.0, attack=0.02, fade=1.2, band=(700, 1200)),
        layer("noise", 0, 0.10, 0.6, at=0.05, attack=0.03, band=600),
        layer("noise", 0, 0.12, 0.6, at=0.20, attack=0.04, band=500)],
    "duck-dies": [
        layer("saw", (280, 80), 0.36, 1.0, attack=0.01, fade=1.2, band=(1000, 350), shake=(22, 0.6)),
        layer("noise", 0, 0.26, 0.5, at=0.20, attack=0.05, low=(1200, 250))],
    "pot-shoots": [
        layer("sine", (130, 430), 0.12, 1.0, attack=0.01, fade=1.2),
        layer("noise", 0, 0.09, 0.4, low=(1500, 400)),
        layer("sine", (300, 160), 0.14, 0.5, at=0.11, attack=0.01)],
    "pot-dies": [
        layer("sine", 640, 0.20, 0.6, fade=4), layer("sine", 1015, 0.16, 0.5, fade=4),
        layer("sine", 1570, 0.12, 0.35, fade=4),
        layer("noise", 0, 0.10, 0.9, low=(3500, 600)),
        layer("sine", (300, 90), 0.30, 1.0, at=0.10, attack=0.01),
        layer("noise", 0, 0.30, 0.5, at=0.14, attack=0.03, low=(1400, 250))],
    "blob-splash": [
        layer("noise", 0, 0.20, 0.9, low=(2200, 300), fade=2.5),
        layer("sine", (420, 130), 0.12, 0.8)],
    # The Grey. Each warning has its own character: a growl, three small notes, two drum beats
    "boss-warns-dash": [
        layer("saw", (110, 280), 0.54, 1.0, attack=0.42, fade=1.0, low=(700, 2200), shake=(26, 0.5)),
        layer("noise", 0, 0.54, 0.35, attack=0.45, fade=1.0, band=(300, 1100))],
    "boss-warns-shots": [
        note(E5, 0.00, 0.16), note(E5, 0.12, 0.16), note(A5, 0.24, 0.20, 1.2),
        layer("sine", 165, 0.42, 0.35, attack=0.05, fade=1.0)],
    "boss-warns-slam": [
        layer("triangle", (420, 210), 0.18, 1.0, low=1600), layer("noise", 0, 0.05, 0.6, low=(1800, 400)),
        layer("triangle", (340, 160), 0.24, 1.2, at=0.20, low=1600), layer("noise", 0, 0.06, 0.7, at=0.20, low=(1800, 400)),
        layer("sine", (120, 60), 0.24, 0.5, at=0.20)],
    "boss-dash": [
        layer("noise", 0, 0.48, 1.0, attack=0.10, fade=1.6, band=(1500, 280)),
        layer("saw", (170, 70), 0.40, 0.5, attack=0.03, fade=1.5, low=(1100, 300))],
    "boss-shot": [
        layer("sine", (170, 520), 0.13, 1.0, attack=0.01, fade=1.2),
        layer("saw", (260, 130), 0.22, 0.6, at=0.05, attack=0.01, low=(1500, 400)),
        layer("noise", 0, 0.12, 0.6, low=(1800, 350))],
    "boss-slam": [
        layer("sine", (150, 45), 0.55, 0.8, fade=1.8),
        layer("triangle", (420, 130), 0.34, 1.1, low=1600),
        layer("noise", 0, 0.45, 0.8, fade=2.5, low=(2200, 120))],
    "boss-hurt": [
        layer("saw", (260, 130), 0.34, 1.0, attack=0.01, fade=1.5, low=(1600, 400)),
        layer("saw", (276, 138), 0.34, 0.8, attack=0.01, fade=1.5, low=(1600, 400)),
        layer("noise", 0, 0.08, 0.8, low=(2500, 500))],
    "boss-defeated": [
        layer("saw", (440, 110), 1.10, 1.0, attack=0.02, fade=1.0, low=(2200, 500), shake=(14, 0.5)),
        layer("noise", 0, 1.00, 0.5, attack=0.15, fade=1.4, low=(1600, 150)),
        layer("triangle", (260, 90), 0.60, 0.8, at=0.55, attack=0.02, fade=1.5, low=1200)],
    # The house and the painting
    "door-opens": [
        layer("saw", (62, 88), 0.26, 0.6, attack=0.05, fade=0.8, band=(500, 900), shake=(31, 0.9)),
        layer("sine", (180, 80), 0.16, 1.0, at=0.24),
        layer("noise", 0, 0.06, 0.6, at=0.24, low=(1500, 300)),
        note(E4, 0.28, 0.28, 0.5), note(A4, 0.36, 0.23, 0.6)],
    "light-grows": [
        layer("sine", A4, 0.48, 0.7, attack=0.16, fade=1.2), layer("sine", E5, 0.42, 0.5, at=0.06, attack=0.16, fade=1.2),
        layer("sine", A5, 0.36, 0.3, at=0.12, attack=0.14, fade=1.2)],
    "painting-wipe": [
        layer("noise", 0, 0.75, 0.6, attack=0.25, fade=1.0, band=(700, 1700)),
        layer("noise", 0, 0.75, 0.6, at=0.72, attack=0.25, fade=1.0, band=(1700, 800)),
        note(A4, 0.10, 0.5, 0.35), note(C5, 0.38, 0.5, 0.35), note(E5, 0.66, 0.5, 0.4), note(A5, 0.94, 0.54, 0.45)],
    "continue": [
        note(E5, 0.00, 0.20, 0.8), note(A5, 0.09, 0.29, 1.0)],
    "button-move": [
        layer("sine", 520, 0.07, 1.0, fade=3), layer("noise", 0, 0.015, 0.3, low=2500)],
    "button-press": [
        note(A4, 0.00, 0.15, 0.9), note(E5, 0.06, 0.18, 1.0), layer("sine", (200, 120), 0.07, 0.6)],
    # The jingles
    "jingle-lose": [
        note(A5, 0.00, 0.35), note(E5, 0.13, 0.35), note(C5, 0.26, 0.40), note(A4, 0.40, 0.48, 1.2),
        layer("triangle", (110, 104), 0.46, 0.5, at=0.40, attack=0.03, fade=1.4, low=600)],
    # Ends on the bright A major chord, so the last sound of the game is a hopeful one
    "jingle-win": [
        note(A4, 0.00, 0.6), note(C5, 0.17, 0.6), note(E5, 0.34, 0.6), note(A5, 0.51, 0.7), note(G5, 0.80, 0.5, 0.9),
        note(A5, 1.02, 1.9, 1.0), note(CIS6, 1.08, 1.85, 0.8), note(E6, 1.14, 1.8, 0.8), note(A6, 1.35, 1.5, 0.4),
        layer("sine", A3, 1.85, 0.5, at=1.02, attack=0.08, fade=1.3)],
}


def between(value, progress):
    """A single number stays the same. A pair slides from the first to the second."""
    if isinstance(value, tuple):
        return value[0] * (value[1] / value[0]) ** progress
    return value


def shape(kind, phase, chance):
    if kind == "noise":
        return chance.uniform(-1, 1)
    if kind == "triangle":
        return 4 * abs(phase % 1 - 0.5) - 1
    if kind == "saw":
        return 2 * (phase % 1) - 1
    return math.sin(2 * math.pi * phase)


def play_layer(one, chance):
    count = int(one["length"] * RATE)
    out = []
    phase = 0.0
    low = band = 0.0
    for i in range(count):
        time = i / RATE
        progress = i / count
        if one["wave"] == "box":
            # A music-box tooth: the note and two high, short overtones.
            turn = 2 * math.pi * one["hz"] * time
            x = math.sin(turn) + 0.35 * math.sin(3 * turn) * math.exp(-18 * time) + 0.15 * math.sin(5.4 * turn) * math.exp(-40 * time)
        else:
            phase += between(one["hz"], progress) / RATE if one["hz"] else 0
            x = shape(one["wave"], phase, chance)
        limit = one["band"] or one["low"]
        if limit:
            strength = 2 * math.sin(math.pi * between(limit, progress) / RATE)
            damping = 0.5 if one["band"] else 1.4
            low += strength * band
            band += strength * (x - low - damping * band)
            x = band if one["band"] else low
        loud = min(1.0, time / one["attack"])
        rest = max(0.0, (one["length"] - time) / (one["length"] - one["attack"]))
        loud *= min(1.0, rest) ** one["fade"]
        if one["shake"]:
            speed, amount = one["shake"]
            loud *= 1 - amount * (0.5 + 0.5 * math.sin(2 * math.pi * speed * time))
        out.append(x * loud * one["vol"])
    return out


def loudness(samples):
    """The loudest 50 milliseconds, so a short tick and a long rumble can be compared.
    It counts deep parts less, because small speakers can hardly play them."""
    size = RATE // 20
    deep = 0.0
    heard = []
    for s in samples:
        deep += (s - deep) * 0.028  # follows everything below about 200 Hz
        heard.append(s - deep)
    samples = heard
    return max(math.sqrt(sum(s * s for s in samples[i:i + size]) / size) for i in range(0, len(samples), size // 2))


def make(name):
    chance = random.Random(name)
    layers = SOUNDS[name]
    samples = [0.0] * int(max(one["at"] + one["length"] for one in layers) * RATE)
    for one in layers:
        start = int(one["at"] * RATE)
        for i, x in enumerate(play_layer(one, chance)):
            if start + i < len(samples):
                samples[start + i] += x
    # All files are about equally loud. SoundConfig in Unity decides how loud each one is in the game.
    scale = min(0.25 / loudness(samples), 0.9 / max(abs(s) for s in samples))
    end = RATE // 200
    return [s * scale * min(1.0, (len(samples) - 1 - i) / end) for i, s in enumerate(samples)]


if __name__ == "__main__":
    os.makedirs(FOLDER, exist_ok=True)
    for name in SOUNDS:
        samples = make(name)
        with wavefile.open(os.path.join(FOLDER, name + ".wav"), "wb") as file:
            file.setnchannels(1)
            file.setsampwidth(2)
            file.setframerate(RATE)
            file.writeframes(b"".join(struct.pack("<h", round(s * 32767)) for s in samples))
        print(f"{name:18} {len(samples) / RATE:.2f} s")
