"""Measure X1 Intro APU transfers from a local ROM and existing low-WRAM captures."""
import argparse
from collections import defaultdict
import gzip
import hashlib
import json
from pathlib import Path
from statistics import mode
from struct import unpack_from
from typing import NamedTuple

from compare_x1_intro import ROOT, SIZE, UPLOAD_CALLS, audio_transfers, check


def read_rom(data):
    if len(data) % 32768 == 512:
        data = data[512:]
    check(hashlib.sha1(data).hexdigest().upper() == 'C65216760BA99178100A10D98457CF11496C2097',
          'Unsupported ROM revision (expected X1 USA Rev 1)')
    return data


class Stream(NamedTuple):
    key: int
    length: int
    last_block: int
    end: int


def streams(rom, cue):
    # $80:87B0 reads a sequence followed by auxiliary banks in DB=$86.
    # $80:87D6 uploads auxiliaries before returning to the sequence.
    record = 0x3007B + rom[0x3006B + cue]
    banks = rom[record+1:rom.index(255, record+1)]
    result = []
    for key in [*banks, rom[record]]:
        offset, bank = unpack_from('<HB', rom, 0x48000 + 3 * key)
        cursor = 0x48000 + 32768 * bank + (offset & 0x7FFF)
        total = last = 0
        while (length := unpack_from('<H', rom, cursor)[0]):
            last = length
            total += length
            cursor += 4 + length  # count, destination, then data
        result.append(Stream(key, total, last, cursor & 0x7FFF))
    return result


def interrupted(ram, parts):
    # The NMI saves Y (stream offset), X (remaining bytes), A, P, PC.
    # The auxiliary path has six extra stack bytes above the NMI record.
    marker = ram.index(b'\xac\x87', 0x100, 0x140)
    for index, part in enumerate(parts):
        offset = marker - (10 if index == len(parts)-1 else 16)
        y, x, pc = unpack_from('<HH3xH', ram, offset)
        if (0x872B <= pc <= 0x8744 and 0 < x <= part.last_block
                and (y + x - part.end) % 32768 in (0, 1)):
            return index, x


def estimate(payload, auxiliaries, rate, auxiliary, sequence):
    # Count the first setup against the full update, overlapping the caller
    # for the in-call estimate. Neither estimate reads a movie clock.
    total = payload + auxiliaries * auxiliary + sequence
    return (total - auxiliary + rate - 1) // rate, (total + rate - 1) // rate


def penguin_victory():
    source = ROOT / 'docs/parity/penguin-fight/native'
    scene = gzip.decompress((source / 'scene.bin.gz').read_bytes())
    meta = json.loads((source / 'metadata.json').read_bytes())
    check(hashlib.sha256(scene).hexdigest().upper() == meta['scene_sha256'], 'Changed Penguin scene')
    signature = bytes.fromhex('ac 87 a8 0b 30 b2 8c 81')

    def stack(i):
        return scene[i*SIZE+0x100:i*SIZE+0x140]

    entry = next(i for i in range(len(scene)//SIZE) if b'\x21' + signature in stack(i))
    returned = next(i for i in range(entry+1, len(scene)//SIZE) if signature not in stack(i))
    return entry, returned - entry


def audit(rom_path, capture):
    rom = read_rom(rom_path.read_bytes())
    scene = (capture / 'scene.bin').read_bytes()
    check(hashlib.sha256(scene).hexdigest().upper() == '7C79004BA3A4BF712CAA5E0E7AA2AFF28DA40F618EACAE27368AA1E003D4DE7F',
          'Expected the reference X1 Intro Vile low-WRAM capture')
    calls = audio_transfers(scene)
    check([call['cue'] for call in calls] == list(UPLOAD_CALLS), 'Missing or reordered music calls')
    counts = defaultdict(list)
    for call in calls:
        parts = streams(rom, call['cue'])
        call['parts'] = {f'{part.key:02X}': part.length for part in parts}
        call['payload'] = sum(part.length for part in parts)
        previous = None
        for i in range(call['entry'], call['returned']):
            current = interrupted(scene[i*SIZE:(i+1)*SIZE], parts)
            if current and previous:
                before, left = previous
                after, remaining = current
                if after == before:
                    counts['continuous'].append(left - remaining)
                elif after == before + 1:
                    kind = 'sequence' if after == len(parts)-1 else 'auxiliary'
                    counts[kind].append(left + parts[after].length - remaining)
            previous = current
        pos = call['returned'] * SIZE
        call['oamPending'] = scene[pos+0x30] == 3 and scene[pos+0x13A:pos+0x13C] == b'\xa5\x9a'

    rate = mode(counts['continuous'])
    costs = rate, rate - mode(counts['auxiliary']), rate - mode(counts['sequence'])
    for call in calls:
        predicted = estimate(call['payload'], len(call['parts'])-1, *costs)
        check(predicted == (call['returned']-call['entry'], call['repeated']), 'Intro estimate mismatch')
        check(call['oamPending'] == (predicted[1] > predicted[0]), 'Unexpected OAM return state')

    entry, observed = penguin_victory()
    parts = streams(rom, 0x21)
    payload = sum(part.length for part in parts)
    predicted, _ = estimate(payload, len(parts)-1, *costs)
    return dict(bytesPerInterval=counts, costs=costs, intro=calls,
                penguin=dict(entry=entry, payload=payload, predicted=predicted, observed=observed))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--rom', type=Path, required=True)
    parser.add_argument('--capture', type=Path, required=True, help='Intro clip 6 capture directory')
    args = parser.parse_args()
    print(json.dumps(audit(args.rom, args.capture), indent=2))
