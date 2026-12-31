"""OBJ panel and 5-bit BG3 dialogue samples shared by the two Doppler I rooms."""
from functools import lru_cache
from struct import pack_into, unpack_from

from linux_movie_audit import require
from linux_x3_tunnel import object_bounds, tile_pixel


@lru_cache(maxsize=128)
def object_plane(tiles, sprites):
    # Each OBJ row can wrap horizontally on its 16-tile page.
    # The first nontransparent submission wins.
    pixels = {}
    for x, y, size, number, attr in sprites:
        for dy in range(size):
            v = size - 1 - dy if attr & 128 else dy
            for dx in range(size):
                u = size - 1 - dx if attr & 64 else dx
                if not (0 <= x + dx < 256 and 0 <= y + dy < 224):
                    continue
                tile = ((number + 16 * (v // 8)) & 240) | ((number + u // 8) & 15)
                ink = tile_pixel(tiles, 0, tile, u & 7, v & 7, 4)
                if ink:
                    pixels.setdefault((y + dy) * 256 + x + dx, ((attr >> 1) & 7) * 16 + ink)
    return pixels


def objects(data, page, panel=False):
    oam = data[8704:]
    layout = []
    for slot in range(128):
        x, y, size = object_bounds(oam, slot)
        if y > 240:
            y -= 256
        number, attr = oam[slot * 4 + 2:slot * 4 + 4]
        if not (-size < x < 256 and -size < y < 224 and attr & 1):
            continue
        palette = (attr >> 1) & 7
        if (panel and 240 <= number <= 250 and palette == 7) or (
                not panel and number < 240 and palette in (6, 7)):
            layout.append((x, y, size, number, attr))
    return object_plane(page, tuple(layout)), unpack_from("<128H", data, 8448)


def panel_image(data, page, x, y):
    # The standard panel uses tiles $F0..$FA of the second OBJ page.
    pixels, cgram = objects(data, page, panel=True)
    image = bytearray(16 * 48 * 4)
    for i, ink in pixels.items():
        u, v = i % 256 - x, i // 256 - y
        require(0 <= u < 16 and 0 <= v < 48, "Door submission outside panel")
        color = cgram[ink]
        pack_into("<4B", image, (v * 16 + u) * 4, color & 31, color >> 5 & 31, color >> 10 & 31, 1)
    return image, len(pixels)


def window_image(root, t):
    from PIL import Image, ImageChops

    # The backdrop has no all-zero color in the window area. Its four
    # black corners establish the bounds independently of the text.
    with Image.open(root / f"native-{t}.png") as image:
        center = image.convert("RGB").crop((40, 32, 217, 128)).point([v >> 3 for v in range(256)] * 3)
    r, g, b = center.split()
    black = ImageChops.lighter(ImageChops.lighter(r, g), b).point([255] + [0] * 255)
    box = black.getbbox()
    result = Image.new("RGBA", (256, 224))
    if not box:
        return result.tobytes(), 0
    require(box[0] + box[2] == 177 and box[1] + box[3] == 96, f"Off-center window at {t}")
    content = center.crop(box)
    require(content.getcolors(4) is not None, f"Unexpected dialogue colors at {t}")
    ink = sum(count for count, color in content.getcolors(4) if color != (0, 0, 0))
    content.putalpha(1)
    result.paste(content, (box[0] + 40, box[1] + 32))
    return result.tobytes(), ink
