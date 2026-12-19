"""Project the X1 Intro buster draws from a managed scene onto the SNES viewport."""
from functools import lru_cache
from pathlib import Path
import runpy


ROOT = Path(__file__).resolve().parents[2]
SHOTS = ('BusterLemon', 'X1FullCharge', 'X1LemonImpact')


@lru_cache(1)
def _atlas(rows):
    read_png = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
    return read_png(ROOT / 'XSharp/Assets/Sprites/X/Weapons.png', max_rows=rows)


def color(rgb5, brightness):
    """Apply INIDISP in five-bit space before expanding to the captured RGB."""
    def expand(channel):
        value = (channel * brightness + 7) // 15
        return value << 3 | value >> 2
    return tuple(map(expand, rgb5))


@lru_cache(256)
def _crop(left, top, width, height, brightness):
    # The current X1 crops end at row 344 of 2048. Permit later atlas layouts.
    stride, rows, image = _atlas(max(345, top + height))
    if not (0 <= left < left + width <= stride and 0 <= top < top + height <= rows):
        raise ValueError(f'Invalid X Weapons crop {(left, top, width, height)}')
    pixels = []
    for y in range(height):
        for x in range(width):
            r, g, b, alpha = image[(top + y) * stride + left + x]
            if alpha:
                pixels.append((x, y, color((r >> 3, g >> 3, b >> 3), brightness)))
    return pixels


def buster_pixels(scene, camera, *, occluders=None):
    """Return {(screen_x, screen_y): (rgb, entity_type)} in RenderSprite order.

    A null draw means no sprite was submitted. A missing field on an active
    shot indicates an incompatible trace and must not silently mask a mismatch.
    """
    draws = []
    for entity in scene['entities']:
        if entity['type'] not in SHOTS or entity['MarkedToRemove']:
            continue
        sprite = entity['sprite']
        if sprite and sprite['Visible']:
            draws.extend((draw, entity) for draw in sprite['busterDraws'] or ())

    pixels = {}
    for draw, entity in sorted(draws, key=lambda item: item[0]['order']):
        ox = entity['x'] // 65536 - camera[0]
        oy = entity['y'] // 65536 - camera[1] - draw['pivotY']
        for u, v, rgb in _crop(draw['left'], draw['top'], draw['width'], draw['height'],
                               scene['GameplayBrightness']):
            # Reflect the whole pixel cell around the unmirrored pivot.
            dx = u - draw['pivotX']
            x = ox + (-dx - 1 if draw['mirrored'] else dx)
            y = oy + v
            if 0 <= x < 256 and 0 <= y < 224:
                if occluders is not None and occluders.get((x, y), -1) > draw['order']:
                    continue
                pixels[x, y] = (rgb, entity['type'])
    return pixels
