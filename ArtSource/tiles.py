"""Draws the walls, floors, platforms, doors, paint splash, HP drops, buttons and panel of The Painter's Journey.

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
    'c': (0xF0, 0xDF, 0xB8),  # cream
    'Y': (0xF2, 0xD2, 0x7A),  # yellow
    'O': (0xE0, 0x60, 0x3A),  # orange-red
    'b': (0x7E, 0xC8, 0xE3),  # sky blue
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


def grow(shape):
    """The same shape with one more pixel all around. A shape is a set of (x, y)."""
    return shape | {(x + dx, y + dy) for x, y in shape for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))}


def shrink(shape):
    """The same shape without its outermost pixels."""
    return {(x, y) for x, y in shape
            if {(x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)} <= shape}


def paint(art, shape, colour):
    for x, y in shape:
        art[y][x] = colour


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


# Doors

def door_frame():
    """A light frame with a dark hole. Both doors stand in it, so only the inside changes."""
    art = blank(32, 64, '#')
    rect(art, 1, 1, 30, 63, 'm')
    rect(art, 3, 3, 28, 63, '#')
    return art


def door_closed():
    """Three old boards with two iron bands and a handle."""
    art = door_frame()
    for x in (5, 13, 21):
        rect(art, x, 5, x + 5, 63, 'd')
    for y in (13, 47):
        rect(art, 5, y - 1, 26, y + 4, '#')
        rect(art, 5, y, 26, y + 3, 'm')
        for x in (7, 15, 23):
            rect(art, x, y + 1, x + 1, y + 2, '#')
    rect(art, 6, 30, 9, 36, 'm')
    rect(art, 7, 32, 8, 35, '#')
    return art


def door_open():
    """The same frame, full of light. The door is swung to the right, seen from its thin side."""
    art = door_frame()
    rect(art, 4, 4, 21, 63, 'Y')
    rect(art, 8, 10, 17, 63, 'c')
    rect(art, 24, 5, 26, 63, 'd')
    for y in (13, 47):
        rect(art, 24, y, 26, y + 3, 'm')
    return art


# Paint

def splash():
    """What a blob leaves for a moment where it hits the room."""
    return from_text('''
        ................
        ...OO.......OO..
        ...OO...O...OO..
        ........O.......
        .OO...OOOO..O...
        .OOO.OOOOOOOO...
        ..OOOOYYOOOO....
        ...OOYYOOOOOO...
        ...OOYOOOOOOOOO.
        ..OOOOOOOOOOOOO.
        .OOOOOOOOOOO....
        .OO..OOOOOOO....
        ......OO..OOO...
        .OO...OO...OO.O.
        .OO...........O.
        ................''')


# Buttons. The game stretches only their middle (9-slice, border 4), so the corners keep their shape.

def framed(size, frame, thickness, fill):
    """A box with a near-black outline, a frame and cut corners."""
    art = blank(size, size, '#')
    last = size - 1
    rect(art, 1, 1, last - 1, last - 1, frame)
    inner = 1 + thickness
    rect(art, inner, inner, last - inner, last - inner, fill)
    for x in (0, last):
        for y in (0, last):
            art[y][x] = CLEAR
    for x in (1, last - 1):
        for y in (1, last - 1):
            art[y][x] = '#'
    return art


def button():
    return framed(16, 'm', 1, 'd')


def button_selected():
    """Full of yellow light, for near-black text."""
    return framed(16, 'c', 1, 'Y')


def panel():
    """The dark board behind the credits, with a stud in each corner. Its 9-slice border is 8."""
    art = framed(24, 'm', 1, '#')
    for x in (3, 18):
        for y in (3, 18):
            rect(art, x, y, x + 2, y + 2, 'm')
    return art


# HP drops

def drop_shape():
    """The inside of the drop, as a set of (x, y). It leaves room for an outline."""
    half_widths = (1, 1, 2, 2, 3, 4, 5, 5, 6, 6, 6, 5, 5, 3)
    return {(x, y) for y, half in enumerate(half_widths, 1) for x in range(8 - half, 8 + half)}


def hp_full():
    art = blank(16, 16)
    shape = drop_shape()
    paint(art, grow(shape), '#')
    paint(art, shape, 'b')
    rect(art, 4, 8, 5, 11, 'c')
    rect(art, 6, 7, 6, 8, 'c')
    return art


def hp_empty():
    art = blank(16, 16)
    shape = drop_shape()
    paint(art, grow(shape), '#')
    paint(art, shape, 'm')
    paint(art, shrink(shape), '#')
    return art


# name: (function, folder, width, height, tiles sideways, tiles up and down)
PICTURES = {
    'wall': (wall, 'Tiles', 32, 32, True, True),
    'floor': (floor, 'Tiles', 32, 32, True, False),
    'platform': (platform, 'Tiles', 32, 16, True, False),
    'platform-moving': (platform_moving, 'Tiles', 32, 16, True, False),
    'door-closed': (door_closed, 'Tiles', 32, 64, False, False),
    'door-open': (door_open, 'Tiles', 32, 64, False, False),
    'splash': (splash, 'Sprites', 16, 16, False, False),
    'button': (button, 'UI', 16, 16, False, False),
    'button-selected': (button_selected, 'UI', 16, 16, False, False),
    'panel': (panel, 'UI', 24, 24, False, False),
    'hp-full': (hp_full, 'UI', 16, 16, False, False),
    'hp-empty': (hp_empty, 'UI', 16, 16, False, False),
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
