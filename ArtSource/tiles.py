"""Draws the walls, floors and platforms of The Painter's Journey.

    python3 ArtSource/tiles.py

It writes them into Assets/_Game/Art/. Every picture has its own function. The output is always
the same, uses only the palette of Docs/ArtStyle.md and is checked at the end. Needs nothing but
Python 3.
"""
import os
import struct
import sys
import zlib

# One letter per palette colour, so a picture can be read as text.
PALETTE = {
    '#': (0x1B, 0x1A, 0x1F),  # near black
    'd': (0x3A, 0x3A, 0x3A),  # dark grey
    'm': (0x77, 0x76, 0x7D),  # mid grey
}
CLEAR = '.'


# Drawing helpers. A picture is a list of rows, and a row is a list of letters.

def blank(width, height, colour=CLEAR):
    return [[colour] * width for _ in range(height)]


def rect(art, x0, y0, x1, y1, colour):
    """Fills a rectangle. Both corners belong to it."""
    for y in range(y0, y1 + 1):
        for x in range(x0, x1 + 1):
            art[y][x] = colour


def from_text(text):
    return [list(row) for row in text.split()]


# Walls, floor and platforms

def stone(art, x0, y0, x1, y1):
    """A near-black stone with dark grey edges. The light comes from the top left, so those are thicker."""
    rect(art, x0, y0, x1, y1, 'd')
    rect(art, x0 + 2, y0 + 2, x1 - 1, y1 - 1, '#')


def wall():
    """Big dark stones. Darker than the back walls of the rooms, so the room has a clear edge."""
    art = blank(32, 32, '#')
    stone(art, 1, 1, 30, 14)
    stone(art, 1, 17, 14, 30)
    stone(art, 17, 17, 30, 30)
    return art


def floor():
    """The stones of the wall under a bright edge of 4 pixels."""
    art = blank(32, 32, '#')
    rect(art, 0, 0, 31, 3, 'm')
    stone(art, 1, 6, 30, 17)
    stone(art, 1, 20, 14, 30)
    stone(art, 17, 20, 30, 30)
    return art


def platform():
    """Smaller stones under the same bright edge. Repeats every 16 pixels, so half a tile also fits."""
    art = blank(32, 16, '#')
    rect(art, 0, 0, 31, 3, 'm')
    stone(art, 1, 6, 14, 14)
    stone(art, 17, 6, 30, 14)
    return art


def platform_moving():
    """A row of rollers instead of boards. Repeats every 16 pixels too."""
    art = blank(32, 16, '#')
    rect(art, 0, 0, 31, 3, 'm')
    roller = from_text('''
        ..mmmm..
        .mddddm.
        mddddddm
        mddmmddm
        mddmmddm
        mddddddm
        .mddddm.
        ..mmmm..''')
    for left in (4, 20):
        for y, row in enumerate(roller):
            for x, letter in enumerate(row):
                if letter != CLEAR:
                    art[6 + y][left + x] = letter
    return art


# name: (function, folder, width, height, tiles sideways, tiles up and down)
PICTURES = {
    'wall': (wall, 'Tiles', 32, 32, True, True),
    'floor': (floor, 'Tiles', 32, 32, True, False),
    'platform': (platform, 'Tiles', 32, 16, True, False),
    'platform-moving': (platform_moving, 'Tiles', 32, 16, True, False),
}


# PNG files

def save_png(path, pixels):
    """pixels: rows of (red, green, blue, alpha)."""
    def chunk(kind, body):
        return struct.pack('>I', len(body)) + kind + body + struct.pack('>I', zlib.crc32(kind + body))
    rows = b''.join(b'\0' + bytes(value for pixel in row for value in pixel) for row in pixels)
    header = struct.pack('>IIBBBBB', len(pixels[0]), len(pixels), 8, 6, 0, 0, 0)
    with open(path, 'wb') as file:
        file.write(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', header)
                   + chunk(b'IDAT', zlib.compress(rows, 9)) + chunk(b'IEND', b''))


def load_own_png(path):
    """Reads a file that save_png wrote."""
    with open(path, 'rb') as file:
        data = file.read()
    width, height = struct.unpack('>II', data[16:24])
    length = struct.unpack('>I', data[33:37])[0]
    raw = zlib.decompress(data[41:41 + length])
    stride = 1 + 4 * width
    return [[tuple(raw[y * stride + 1 + 4 * x:y * stride + 5 + 4 * x]) for x in range(width)]
            for y in range(height)]


def to_pixels(art):
    return [[(0, 0, 0, 0) if letter == CLEAR else PALETTE[letter] + (255,) for letter in row]
            for row in art]


# Checks

def seam_fits(lines):
    """Every tile begins and ends in the same joint, so its first and last line are equal."""
    return lines[0] == lines[-1]


def check(name, pixels):
    """Returns a list of problems. An empty list means that the picture is fine."""
    _, _, width, height, sideways, upright = PICTURES[name]
    problems = []
    if len(pixels) != height or any(len(row) != width for row in pixels):
        problems.append('size')
    flat = [pixel for row in pixels for pixel in row]
    if any(pixel[3] not in (0, 255) for pixel in flat):
        problems.append('alpha')
    if any(pixel[3] == 255 and pixel[:3] not in PALETTE.values() for pixel in flat):
        problems.append('colour outside the palette')
    columns = [list(column) for column in zip(*pixels)]
    if sideways and not seam_fits(columns):
        problems.append('left and right edge')
    if upright and not seam_fits(pixels):
        problems.append('top and bottom edge')
    if name.startswith('platform') and columns[:16] != columns[16:]:
        problems.append('half a tile does not fit')
    return problems


def main():
    art = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', '_Game', 'Art')
    failed = False
    for name, (draw, folder, *_) in PICTURES.items():
        os.makedirs(os.path.join(art, folder), exist_ok=True)
        path = os.path.join(art, folder, name + '.png')
        save_png(path, to_pixels(draw()))
        pixels = load_own_png(path)
        problems = check(name, pixels)
        failed = failed or bool(problems)
        print(f'{name:16} {len(pixels[0])} x {len(pixels)}  {"FAILED: " + ", ".join(problems) if problems else "ok"}')
    sys.exit(1 if failed else 0)


if __name__ == '__main__':
    main()
