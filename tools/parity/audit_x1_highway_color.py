"""Validate the X1 Intro fixed-color controller against the seven pinned low-WRAM captures."""
import argparse
from bisect import bisect_left
import json
from pathlib import Path
import runpy

from audit_x1_arrival_decode import STRIDE, read_capture, read_rom, word
from compare_frame_advance import compare
from x1_buster_presentation import color


# $80:D39B dispatches ID $11 through $80:F635 to $82:FD0A. Its parameter
# starts at four. The stage does not dispatch it until READY ends.
INITIAL = bytes.fromhex('01 00 00 00 00 00 00 00 00 00 11 04 00 00 00 00')
ROOT = Path(__file__).resolve().parents[2]
# Unobstructed, textured regions at the start of the first complete
# 0..7 transition in the Jamminger movie. Track each plane independently.
PATCHES = (('BG1', 0x1E4D, 80, 180, 64, 8), ('BG2', 0x1E8D, 216, 118, 32, 8))


def read_anchors(data):
    rom = read_rom(data)
    # $86:E4BC..E4DB, sixteen little-endian foreground scroll coordinates.
    return tuple(word(rom, pos) for pos in range(0x364BC, 0x364DC, 2))


def advance(previous, scroll, anchors):
    """Advance the living-player branch of $82:FD0A. Keep its scratch words too."""
    record = bytearray(previous)
    # $82:FD52 clears +5 and scans for the first anchor >= the camera's
    # left edge. Equality and end of table both retain the old +7 word.
    index = bisect_left(anchors, scroll)
    left = anchors[index - 1] if index else 0
    level = 0
    if index < len(anchors) and scroll != anchors[index]:
        gap = anchors[index] - scroll
        record[7:9] = gap.to_bytes(2, 'little')
        distance = min(scroll - left, gap)
        # $82:FD9F..FDC8 subtracts 64, divides by 12 via $4204/$4206,
        # then caps the low quotient byte at seven.
        level = min(7, max(0, distance - 64) // 12)
    # $82:FD36..FD51 clears the left word only on a color change.
    record[5:7] = (left if level == previous[4] else 0).to_bytes(2, 'little')
    record[4] = record[11] = level
    return bytes(record)


def fixed_color(frame, level):
    # The dialogue overrides the stage shadow registers at $83:F58C and
    # $83:F645. After closing, the channel-select bits remain set in RAM.
    if frame[0x1F31]:
        window = frame[0xC6], frame[0xC9]
        if window == (0x22, 0x80):
            return bytes((0x3F, 0x5F, 0x9F))
        if window == (0, 0):
            return bytes((0x20, 0x40, 0x80))
        raise ValueError('Unknown dialogue window state')
    # $80:826C adds the channel-select bits when it writes $2132.
    return bytes((level, level, level >> 1))


def occupied(frame):
    return [i for i in range(0x1D08, 0x1E08, 16) if frame[i] and frame[i + 10] == 0x11]


def check_sample(frame, previous, anchors, *, held):
    if occupied(frame) != [0x1D08]:
        raise ValueError('Expected one fixed-color object at $1D08')
    if not held and not frame[0xBCF] & 127:
        raise ValueError('Player death branch not covered by this capture')
    expected = previous if held else advance(previous, word(frame, 0x1E4D), anchors)
    actual = frame[0x1D08:0x1D18]
    if actual != expected:
        raise ValueError(f'$1D08 record: expected {expected.hex()}, got {actual.hex()}')
    channels = fixed_color(frame, expected[4])
    if frame[0xCB:0xCE] != channels:
        raise ValueError(f'COLDATA shadow: expected {channels.hex()}, got {frame[0xCB:0xCE].hex()}')
    return expected


def audit(rom, root):
    """Check the native reference, not an XSharp renderer or pixel comparison."""
    anchors = read_anchors(rom)
    record = INITIAL
    previous = None
    results = []
    for clip in range(7):
        scene = read_capture(root / str(clip), clip)
        if previous is not None and scene[:STRIDE] != previous:
            raise ValueError(f'Broken Intro boundary at {clip}:0')
        count = len(scene) // STRIDE
        live = changes = dialogue = updates = 0
        for index in range(count):
            frame = scene[index * STRIDE:(index + 1) * STRIDE]
            # Pinned capture lifetime, including the READY reservation and
            # the final stage teardown. Never accept an early disappearance.
            if (clip == 0 and index < 70) or (clip == 6 and index >= 2922):
                if occupied(frame):
                    raise ValueError(f'Unexpected fixed-color object at {clip}:{index}')
            else:
                # A boundary sample is identical to the preceding clip's
                # final sample. A repeated $0B9C also leaves scratch RAM alone.
                held = frame[0xB9C] == previous[0xB9C]
                try:
                    current = check_sample(frame, record, anchors, held=held)
                except ValueError as error:
                    raise ValueError(f'Intro {clip}:{index}: {error}') from error
                live += 1
                updates += int(not held)
                changes += int(record[4] != current[4])
                dialogue += int(bool(frame[0x1F31]))
                record = current
            previous = frame
        results.append(dict(clip=clip, samples=count, live=live, updates=updates,
                            changes=changes, dialogueOverride=dialogue))
    return results


def check_image(reference, image, start, state):
    """Use the first unshaded image as the reference for both world patches."""
    for layer, address, x, y, width, height in PATCHES:
        dx = word(state, address) - word(start, address)
        dy = word(state, address + 3) - word(start, address + 3)
        if not (0 <= x - dx <= 256 - width and 0 <= y - dy <= 224 - height):
            raise ValueError(f'{layer} patch outside viewport')
        for row in range(y, y + height):
            for column in range(x, x + width):
                expected = reference[row * 256 + column][:3]
                if layer == 'BG1':
                    # CGADSUB=$BD: full subtraction from BG1, not BG2.
                    rgb5 = (max(0, (c >> 3) - amount) for c, amount in zip(expected, state[0xCB:0xCE]))
                    expected = color(rgb5, 15)
                actual = image[(row - dy) * 256 + column - dx][:3]
                if actual != expected:
                    raise ValueError(f'{layer} ({column-dx},{row-dy}): expected {expected}, got {actual}')


def audit_video(folder, captures):
    """Pin every normal/stepped screenshot before checking the first uninterrupted ramp."""
    receipt = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-jamminger.json').read_bytes())
    compare(folder / 'normal', folder / 'stepped', receipt, legacy=captures / '3')
    scene = read_capture(folder / 'stepped', 3)
    read_png = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']

    def frame(i):
        return scene[i * STRIDE:(i + 1) * STRIDE]

    start = frame(54)
    reference = None
    changes = []
    for index in range(55, 106):
        width, height, image = read_png(folder / 'stepped' / f'native-{index}.png')
        if (width, height) != (256, 224):
            raise ValueError(f'Unexpected viewport at {index}')
        state = frame(index - 1)
        if state[0xB3] != 15 or state[0xC9:0xCB] != bytes((0, 0xBD)):
            raise ValueError(f'Unexpected color math or brightness at {index}')
        if reference is None:
            if any(state[0xCB:0xCE]):
                raise ValueError('Reference image already shaded')
            reference = image
        try:
            check_image(reference, image, start, state)
        except ValueError as error:
            raise ValueError(f'Jamminger image {index}: {error}') from error

        # A same-update hypothesis must fail at every edge, even when given
        # the correct camera. Change only the three color shadow registers.
        now = frame(index)
        if now[0xCB] != state[0xCB]:
            early = bytearray(state)
            early[0xCB:0xCE] = now[0xCB:0xCE]
            try:
                check_image(reference, image, start, early)
            except ValueError:
                changes.append((index, now[0xCB]))
            else:
                raise ValueError(f'Indistinguishable color timing at {index}')
    if [level for _, level in changes] != list(range(1, 8)):
        raise ValueError('Incomplete Jamminger color transition')
    return dict(images=[55, 105], bg1PixelsPerImage=512, bg2PixelsPerImage=256,
                registerUpdates=[i for i, _ in changes], firstPresentations=[i + 1 for i, _ in changes])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom', type=Path, required=True, help='X1 USA Rev 1, with or without copier header')
    parser.add_argument('--captures', type=Path, required=True, help='Root of the seven numbered Intro captures')
    parser.add_argument('--jamminger-video', type=Path, help='Parent directory of normal and stepped captures')
    args = parser.parse_args()
    result = audit(args.rom.read_bytes(), args.captures)
    if args.jamminger_video:
        result = dict(clips=result, jammingerVideo=audit_video(args.jamminger_video, args.captures))
    print(json.dumps(result, indent=2))


if __name__ == '__main__':
    main()
