"""Estimate X1 carrier graphics work from ROM and check it against low-WRAM samples."""
import argparse
import hashlib
import json
from dataclasses import dataclass
from pathlib import Path

SHA1 = 'C65216760BA99178100A10D98457CF11496C2097'
STRIDE = 8192


def read_rom(data):
    if len(data) == 0x180200:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError('Unsupported revision, expected X1 USA Rev 1')
    return data


def word(data, pos):
    return int.from_bytes(data[pos:pos + 2], 'little')


def literal_counts(data, pos, groups):
    # $80:B28F. Each flag byte precedes a repeated value and the literal bytes.
    total = through_poll = 0
    for remaining in range(groups, 0, -1):
        count = data[pos].bit_count()
        pos += 2 + count
        total += count
        if remaining % 32 == 0:  # $80:B2C6 tests before decrementing.
            through_poll = total
    return total, through_poll


def uploads(data, pos):
    # $80:B183..B21C. Even an empty map gets a palette update.
    ticks = [0]
    if data[pos]:
        while True:
            if ticks[-1] >= 32:
                ticks.append(0)
            if data[pos] == 0xFF:
                ticks.append(0)
                pos += 1
            ticks[-1] += data[pos] >> 1
            if data[pos + 1] & 0x80:
                break
            pos += 2
    return tuple(ticks)


@dataclass(frozen=True)
class Job:
    key: int
    groups: int
    literals: int
    through_poll: int
    transfers: tuple[int, ...]

    def decode(self, previous_tiles, budget=267500):
        # FastROM clock estimate. See docs/parity/x1-intro/arrival-decode.md.
        overhead = 5000 + 256 * previous_tiles + 328 * (self.groups // 32)
        total = overhead + 1804 * self.groups + 40 * self.literals
        prefix = overhead + 1804 * max(0, self.groups - 31) + 40 * self.through_poll
        ticks = (total + budget - 1) // budget
        return ticks, ticks > (prefix + budget - 1) // budget


def queue(rom, stage=0, group=8):
    # $80:B091 uses two relative offsets from $86:ACEE. The descriptor and
    # upload tables are at $86:F6F7 and $86:F1B7. Addresses below are file offsets.
    base = 0x32CEE
    pos = base + word(rom, base + word(rom, base + 2 * stage) + 2 * group)
    while (key := rom[pos]) != 0xFF:
        descriptor = 0x376F7 + 5 * key
        groups = (word(rom, descriptor) + 7) // 8
        bank = rom[descriptor + 4]
        source = (bank & 127) * 0x8000 + (word(rom, descriptor + 2) & 0x7FFF)
        commands = 0x371B7 + word(rom, 0x371B7 + 2 * key)
        yield Job(key, groups, *literal_counts(rom, source, groups), uploads(rom, commands))
        pos += 6


@dataclass(frozen=True)
class Tick:
    key: int
    busy: bool = False
    dma_tiles: int = 0
    hold: bool = False


def schedule(jobs):
    previous_tiles = 0
    for job in jobs:
        duration, tail = job.decode(previous_tiles)
        for _ in range(duration - 1):
            yield Tick(job.key, busy=True)
        yield Tick(job.key, hold=tail)
        for count in job.transfers:
            yield Tick(job.key, dma_tiles=count)
        previous_tiles = job.transfers[-1]
    yield Tick(0xFF)  # $80:B10B clears $40. The carrier reads it on the next update.


def read_capture(directory, clip):
    meta = json.loads((directory / 'metadata.json').read_bytes())
    reference = Path(__file__).resolve().parents[2] / f'docs/parity/x1-intro/{clip}.json'
    pinned = json.loads(reference.read_bytes())['source']['scene_sha256']
    raw = (directory / 'scene.bin').read_bytes()
    if (meta['rom_sha1'] != SHA1 or meta['core'] != 'BSNESv115+'
            or meta['scene_bytes_per_frame'] != STRIDE or len(raw) != (meta['frames'] + 1) * STRIDE
            or hashlib.sha256(raw).hexdigest().upper() != pinned or meta['scene_sha256'] != pinned):
        raise ValueError('Incompatible or altered X1 reference')
    return memoryview(raw)


def survey(rom, root):
    """Check whether the quiet carrier budget generalizes to the other Intro queues."""
    for clip in range(7):
        frames = read_capture(root / str(clip), clip)
        start = None
        # Use the same gameplay window as audit_video_holds. The startup
        # queue runs before the first stage dispatch and has a different clock.
        for i in range(234 if clip == 0 else 1, len(frames) // STRIDE):
            a = frames[(i-1)*STRIDE:i*STRIDE]
            b = frames[i*STRIDE:(i+1)*STRIDE]
            if not a[0x40] and b[0x40]:
                start, group = i, b[0x1F08]
                plan = list(schedule(queue(rom, group=group)))
                tails, other = [], []
            if start is None:
                continue
            if a[0xB9C] == b[0xB9C]:
                if a[0x90] == 3 and 0 < word(a, 0xFA) < 32 and word(b, 0xFA) == 0:
                    tails.append(i)
                else:
                    other.append(i)
            if not b[0x40]:
                yield dict(clip=clip, group=group, start=start, observed=i-start+1,
                           predicted=len(plan), tails=tails, other=other,
                           predictedTails=[start+k for k, tick in enumerate(plan) if tick.hold])
                start = None
        if start is not None:
            raise ValueError(f'Incomplete graphics queue in clip {clip}')


def check(directory, plan):
    frames = read_capture(directory, 6)

    def sample(i):
        return frames[i * STRIDE:(i + 1) * STRIDE]

    def carrier(data, step):
        return any(data[s] and data[s + 10] == 0x1A and data[s + 2] == 10 and data[s + 3] == step
                   for s in range(0xE68, 0x1228, 64))

    starts = [i for i in range(1, len(frames) // STRIDE)
              if sample(i)[0x1F08] == 8 and carrier(sample(i-1), 6) and carrier(sample(i), 8)]
    if len(starts) != 1:
        raise ValueError('Expected one arrival queue')
    start = starts[0]
    end = start + len(plan)
    if end >= len(frames) // STRIDE or not carrier(sample(end), 10):
        raise ValueError('Incorrect passenger handoff time')
    holds = []
    for i, tick in enumerate(plan, start):
        a, b = sample(i-1), sample(i)
        if (not carrier(b, 8) or b[0x1F08] != 8 or (b[0xB9E] - a[0xB9E]) % 256 != 1
                or (b[0xB9C] - a[0xB9C]) % 256 != int(not tick.hold)
                or b[0x40] != (0 if tick.key == 0xFF else 2)
                or (tick.key != 0xFF and b[0x98] != tick.key)
                or b[0x1F25] != tick.dma_tiles or b[0xF4] != int(tick.busy)
                or b[0x90] != (3 if tick.busy else 0)):
            raise ValueError(f'Queue mismatch at {i}, predicted {tick}')
        if tick.hold:
            if not (a[0x90] == 3 and 0 < word(a, 0xFA) < 32 and word(b, 0xFA) == 0):
                raise ValueError(f'No unfinished decoder tail before {i}')
            holds.append(i)
    return start, end, holds


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom', type=Path, required=True)
    source = parser.add_mutually_exclusive_group(required=True)
    source.add_argument('--capture', type=Path, help='Vile low-WRAM capture directory')
    source.add_argument('--survey', type=Path, help='Root of all seven Intro captures')
    args = parser.parse_args()
    rom = read_rom(args.rom.read_bytes())
    if args.survey:
        print(json.dumps(list(survey(rom, args.survey)), indent=2))
        return
    jobs = list(queue(rom))
    plan = list(schedule(jobs))
    start, end, holds = check(args.capture, plan)
    print(json.dumps(dict(start=start, arrival=end, holds=holds, jobs=[vars(j) for j in jobs]), indent=2))


if __name__ == '__main__':
    main()
