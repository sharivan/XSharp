"""Normalize observed X2 resource-19 CPU paths; does not execute the C# model.

Input is the read-only instruction probe's CSV (PC, P, registers and native clocks).
Instruction costs describe aligned direct page, low slow-ROM banks and native
mode. Refresh, DMA, NMI and suspension remain in elapsed time, separately from
the uninterrupted instruction work. Unknown instructions fail explicitly.
"""

import argparse
import csv
import hashlib
import io
import json
from pathlib import Path

ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
MOVIE_SHA256 = "7A880EF4635D2B15F8AF963DF6E2915C7D37A09B43160ED37F4E5BEC62134E4E"


def instruction_cost(rom, pc, flags, next_pc):
    offset = ((pc & 0x7F0000) >> 1) | (pc & 0x7FFF)
    opcode = rom[offset]
    m, x = (1 if flags & 32 else 2), (1 if flags & 16 else 2)
    if opcode in (0x10, 0x30, 0x50, 0x70, 0x90, 0xB0, 0xD0, 0xF0):
        return 16 if next_pc == pc + 2 else 22  # Native mode: no emulation-page penalty.
    fixed = {
        0xC2: 22, 0xE2: 22, 0x8B: 22, 0xAB: 28, 0x08: 22, 0x28: 28,
        0x60: 42, 0xF4: 40, 0x20: 46, 0x4C: 24,
        0x0A: 14, 0x4A: 14, 0x8A: 14, 0xA8: 14, 0xAA: 14, 0xBB: 14,
        0x5B: 14, 0x18: 14, 0x38: 14, 0xE8: 14, 0xC8: 14, 0xEA: 14,
    }
    if opcode in fixed:
        return fixed[opcode]
    if opcode in (0xA9, 0x29):  # A immediate.
        return (1 + m) * 8
    if opcode in (0xA0, 0xA2, 0xE0):  # Index immediate.
        return (1 + x) * 8
    if opcode in (0xA5, 0x65, 0xE5, 0x85, 0x64):  # Direct read/write.
        return (2 + m) * 8
    if opcode in (0xA6, 0x86):
        return (2 + x) * 8
    if opcode in (0x06, 0xC6, 0xE6):  # Direct read/modify/write.
        return (2 + 2 * m) * 8 + 6
    if opcode == 0x9F or opcode == 0xCF:  # Long indexed write / long compare.
        return (4 + m) * 8
    if opcode == 0xB7:  # Direct long indirect indexed read.
        return (5 + m) * 8
    if opcode in (0xBD, 0xB9, 0x9D):
        if x != 2:
            raise ValueError("This profile requires 16-bit absolute indices.")
        return (3 + m) * 8 + 6
    if opcode == 0x2C:
        return (3 + m) * 8
    if opcode in (0x48, 0x5A):
        return 8 + 6 + (m if opcode == 0x48 else x) * 8
    if opcode in (0x68, 0x7A):
        return 8 + 12 + (m if opcode == 0x68 else x) * 8
    raise ValueError(f"Unsupported decoder instruction {pc:06X}: {opcode:02X}.")


def normalize(rom, rows):
    # ISR instructions are outside this set. The next retained PC identifies the
    # original branch destination even when an NMI intervenes between instructions.
    rows = [row for row in rows if 0xB25E <= int(row["pc"], 16) <= 0xB342
            or 0x8184 <= int(row["pc"], 16) <= 0x818B or int(row["pc"], 16) == 0x8156]
    output, startups = [], []
    segment = None
    request, checkpoint, startup = -1, -1, 0
    for index, row in enumerate(rows):
        pc, clocks = int(row["pc"], 16), int(row["cycles"])
        if pc == 0xB25E:
            if segment:
                raise ValueError("Unexpected replacement of an active captured task.")
            request += 1
            checkpoint, startup = -1, 0
            startup_start = clocks
        if pc in (0x8184, 0xB342):
            if segment is not None:
                segment.update(remaining=352 - int(row["X"]), source_offset=int(row["Y"]) - 0xC7C9,
                               elapsed_master_cycles=clocks - segment.pop("start_cycle"), end_frame=int(row["frame"]))
                output.append(segment)
                segment = None
            if pc == 0xB342:
                continue
            checkpoint += 1
            if checkpoint == 0:
                if int(row["Y"]) != 0xC7C9 or int(row["X"]) != 0:
                    raise ValueError("Expected resource 19 at the original zero destination.")
                startups.append(dict(request=request, cpu_master_cycles=startup, elapsed_master_cycles=clocks-startup_start))
            if int(row["signal"]) >= 128:
                continue
        if pc in (0x8184, 0x8156):
            segment = dict(request=request, checkpoint=checkpoint, returning_from_scheduler=int(pc == 0x8156),
                           cpu_master_cycles=0, start_cycle=clocks, start_frame=int(row["frame"]))
        next_pc = int(rows[index + 1]["pc"], 16) if index + 1 < len(rows) else 0
        cost = instruction_cost(rom, pc, int(row["P"]), next_pc)
        if segment is None:
            startup += cost
        else:
            segment["cpu_master_cycles"] += cost
    if segment or not output:
        raise ValueError("Incomplete decoder instruction capture.")
    return output, startups


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--trace", required=True, type=Path)
    parser.add_argument("--rom", required=True, type=Path)
    parser.add_argument("--movie", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path, help="New output directory; existing paths are rejected.")
    args = parser.parse_args()
    rom = args.rom.read_bytes()
    if len(rom) % 0x8000 == 512:
        rom = rom[512:]
    if hashlib.sha1(rom).hexdigest().upper() != ROM_SHA1 or hashlib.sha256(args.movie.read_bytes()).hexdigest().upper() != MOVIE_SHA256:
        raise ValueError("Expected the pinned X2 USA ROM and Gap Jumps movie.")
    trace = args.trace.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
    observations, startups = normalize(rom, list(csv.DictReader(io.StringIO(trace))))
    stream = io.StringIO(newline="")
    fields = ["request", "checkpoint", "returning_from_scheduler", "remaining", "source_offset", "cpu_master_cycles",
              "elapsed_master_cycles", "start_frame", "end_frame"]
    writer = csv.DictWriter(stream, fieldnames=fields, lineterminator="\n")
    writer.writeheader()
    writer.writerows(observations)
    fixture = stream.getvalue()
    metadata = dict(rom_sha1=ROM_SHA1, movie_sha256=MOVIE_SHA256,
                    instruction_trace_sha256=hashlib.sha256(trace.encode()).hexdigest().upper(),
                    fixture_sha256=hashlib.sha256(fixture.encode()).hexdigest().upper(),
                    instruction_rows=len(trace.splitlines())-1, checkpoints=len(observations), startup=startups,
                    scope="Read-only BSNESv115+ instruction paths. Intrinsic instruction costs use slow-bus 8-clock accesses and 6-clock internal cycles, native mode and aligned direct page. Actual elapsed clocks also contain refresh, interrupts and suspension. No C# decoder or timing model generates these assertion targets. This component fixture does not establish autonomous task start phase, hardware timing or whole-scene cadence.")
    args.output.mkdir(parents=True, exist_ok=False)
    (args.output / "graphics-decode-cpu-gap.csv").write_text(fixture, encoding="utf-8", newline="\n")
    (args.output / "x2-graphics-decode-cpu-source.json").write_text(json.dumps(metadata, indent=2)+"\n", encoding="utf-8")
    print(f"Normalized {len(observations)} CPU intervals from {len(startups)} original requests.")


if __name__ == "__main__":
    main()
