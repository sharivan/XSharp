"""Observe X2 stage 01 capsule admission on the movie's original BSNESv115+ core."""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_wram_reference import references, SIZE
from linux_x2_water import private


MOVIE = "5D939C0C7274B4C7812AB7060F68FCF40A1E244DB99D5189B8AFCD348D3A0C26"
LAST = 967
MODES = ("normal", "paused-a")
COLUMNS = "frame clock pc d a x y busy cursor owner window active sub task text".split()
SITES = (0x29B485, 0x08CA01, 0x08CA04, 0x02E521, 0x02E524, 0x02E52C,
         0x02E530, 0x02E531, 0x02E54B, 0x02E552)
OBSERVER = r"""
local events=assert(io.open(out.."events.csv","w"))
local low=assert(io.open(out.."low.bin","wb"))
events:write("@FIELDS@\n")
local function watch(pc)
 local id=event.on_bus_exec(function()
  local frame=emu.framecount()+1
  if frame<490 or frame>498 then return end
  local r=emu.getregisters()
  local fields={frame,b(0x9CC),string.format("%06X",pc),r.D,r.A&65535,r.X&65535,r.Y&65535,
   b(0x1F38),b(0xA4),b(0xD58),b(0x1838),b(0x1839),b(0x183A),b(0x60),b(0x1F50)}
  events:write(table.concat(fields,","),"\n")
  events:flush()
 end,pc,"X2 window timing","System Bus")
 assert(id and #id>1)
end
for _,pc in ipairs({@SITES@})do watch(pc)end
local function sample_low()
 local s=memory.read_bytes_as_array(0,8192,"WRAM")
 local first=s[0]~=nil and 0 or 1
 for n=0,8191,256 do low:write(string.char(table.unpack(s,first+n,first+n+255)))end
end
"""


def reference():
    ref, = [v for v in references() if v["movie_sha256"] == MOVIE]
    require((ref["game"], ref["stage"], ref["core"], ref["inputs"]) ==
            ("x2", 1, audit.CORES["X2"], LAST), "Changed capsule reference")
    return ref


def script(folder, mode):
    code = audit.render(folder, "X2", mode)
    # A full movie can auto-pause at its last input. Pause there in both
    # modes, while keeping every interior normal sample unpaused.
    for key in ("local LAST = 60", "local function sample(i)", "STEP or i==0",
                "if STEP then client.pause() end", "\nlog:close()"):
        require(code.count(key) == 1, "Review the paired Lua template")
    watch = OBSERVER.replace("@SITES@", ",".join(map(str, SITES))).replace("@FIELDS@", ",".join(COLUMNS))
    return (code.replace("local LAST = 60", f"local LAST = {LAST}")
            .replace("STEP or i==0", "STEP or i==0 or i==LAST")
            .replace("if STEP then client.pause() end", "if STEP or i==LAST then client.pause() end")
            .replace("local function sample(i)", watch+"local function sample(i)\n sample_low()")
            .replace("\nlog:close()", "\nevents:close()\nlow:close()\nlog:close()"))


def capture(base, emulator, movie, rom, cx4, timeout=480):
    require(sys.platform == "linux" and emulator.name == "EmuHawk.exe" and emulator.is_file() and timeout > 0,
            "Expected BizHawk 2.11 for Linux")
    require(digest(movie) == MOVIE and audit.inspect(movie, rom, cx4) == ("X2", LAST),
            "Use the stage 01 capsule recording, project X2 and CX4")
    base = private(base)
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for mode in MODES:
        folder = base/mode
        audit.capture(folder, emulator, movie, rom, cx4, "X2", mode, timeout, script_text=script(folder, mode))
        require(digest(folder/"low.bin") == reference()["scene_sha256"], "Changed low WRAM")
        print(mode, "complete", file=sys.stderr, flush=True)



DEST = audit.ROOT/"docs/parity/native-hologram-window"


def expected_events():
    """Pre-instruction register checks. Carry the high half of A through byte operations."""
    rows = []

    def at(frame, pc, d, a, x, y, busy=0, cursor=0, sub=0):
        values = (frame, 181+frame-493, f"{pc:06X}", d, a, x, y, busy, cursor,
                  1, int(pc != 0x29B485), 0, sub, 0, 0)
        rows.append(dict(zip(COLUMNS, values, strict=True)))

    def transfers(frame, d, offset, count, sub):
        for n in range(2):
            a = (0xA300 if n else 0) | (n+1)*count
            for pc, after in ((0x08CA01, 0), (0x08CA04, 1)):
                at(frame, pc, d, a, offset+n*6, 8*n, busy=count*(n+after), sub=sub)

    at(493, 0x29B485, 0x0D58, 0xD70D, 1, 2)
    transfers(493, 0x0D58, 0xA3A3, 8, 0)
    for pc in (0x02E521, 0x02E524, 0x02E530):
        at(493, pc, 0x1838, 0x1854 if pc == 0x02E521 else 0x1810, 0, 159, 16, 16)
    at(494, 0x02E521, 0x1838, 0x1854, 0, 159)
    at(494, 0x02E524, 0x1838, 0x1800, 0, 159)
    at(494, 0x02E52C, 0x1838, 0x1802, 0, 14, sub=2)
    at(494, 0x02E530, 0x1838, 255, 8, 7, cursor=8, sub=2)
    at(495, 0x02E531, 0x1838, 0x1854, 2, 159, sub=2)
    for n in range(32):
        at(495, 0x02E54B, 0x1838, 31-n, 0x300+n, 0xBC00+n, sub=4)
    transfers(496, 0x0D18, 0xA37A, 16, 4)
    at(496, 0x02E552, 0x1838, 0x1854, 4, 159, 32, 16, 4)
    return rows


def check_events(rows):
    expected = expected_events()
    require(len(rows) == len(expected), "Missing or additional execution callbacks")
    for i, (observed, wanted) in enumerate(zip(rows, expected, strict=True)):
        require(observed.keys() == wanted.keys(), "Unexpected event fields")
        for k in COLUMNS:
            require(observed[k] == wanted[k], f"Changed {k} at callback {i+1}, frame {wanted['frame']}")
    frame, = [r["frame"] for r in rows if r["pc"] == "02E52C"]
    return frame


def read_events(path):
    with path.open("r", encoding="ascii", newline="") as handle:
        reader = csv.DictReader(handle)
        require(reader.fieldnames == COLUMNS, "Wrong event columns")
        rows = []
        for row in reader:
            require(set(row) == set(COLUMNS) and all(row.values()), "Truncated or extra fields")
            rows.append({k: v if k == "pc" else int(v) for k, v in row.items()})
    check_events(rows)
    return rows


def timeline(data):
    require(len(data) == (LAST+1)*SIZE, "Incomplete lower WRAM")

    def b(i, a):
        return data[SIZE*i+a]

    def span(addr, actor, start, end):
        frames = [i for i in range(455, 848) if b(i, addr) and b(i, addr+10) == actor]
        require(frames == list(range(start, end+1)), f"Changed lifetime at {addr:04X}")
        return [frames[0], frames[-1]]

    def steps(addr, start, end, points, width=1):
        values = []
        for i in range(start, end+1):
            pos = i*SIZE+addr
            value = int.from_bytes(data[pos:pos+width], "little")
            if not values or value != values[-1][1]:
                values.append((i, value))
        require(values == points, f"Changed transitions at {addr:04X}")
        return [i for i, _ in values[1:]]

    stages = [(b(i, 0x1839), b(i, 0x183A), b(i, 0x1F38), b(i, 0xA4)) for i in range(493, 497)]
    require(stages == [(0, 0, 16, 16), (0, 2, 0, 8), (0, 4, 0, 0), (1, 0, 32, 16)],
            "Changed end-of-frame window setup")
    steps(0x183A, 493, 809, [(493, 0), (494, 2), (495, 4), (496, 0), (585, 2), (759, 4),
                             (808, 6), (809, 0)])
    task = steps(0x60, 493, 809, [(493, 0), (585, 2), (758, 0)])
    talk = steps(0x1F50, 493, 809, [(493, 0), (586, 1), (758, 0)])
    edge = steps(0xA0E, 493, 846, [(493, 0), (676, 0x1000), (788, 0)], width=2)
    changes = steps(0x1F51, 456, 808, [(456, 0), (680, 1), (709, 0), (710, 1), (711, 0),
                                      (717, 1), (746, 0), (747, 1), (748, 0), (757, 1)])
    return dict(owner=span(0x0D58, 0x5C, 456, 846), window=span(0x1838, 0x2A, 493, 808),
                portrait=span(0x0D98, 0x5C, 587, 759), task=task, text=talk,
                startEdges=edge, textChanges=changes)


def verify(base):
    ref = reference()
    sources = [(private(base/mode), mode) for mode in MODES]
    for folder, mode in sources:
        movie = folder/"recording.bk2"
        rom = folder/"source.sfc"
        firmware = folder/"emulator/Firmware/SNES_cx4.rom"
        require(digest(movie) == MOVIE and audit.inspect(movie, rom, firmware) == ("X2", LAST),
                f"Changed private inputs in {mode}")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
                f"Changed observation script in {mode}")
        require(digest(folder/"low.bin") == ref["scene_sha256"], f"Changed lower WRAM in {mode}")
    runs = audit.read_runs(sources, "X2", LAST, visits=LAST+1)
    for (folder, _), run in zip(sources, runs, strict=True):
        run["events"] = read_events(folder/"events.csv")
    normal, paused = runs
    audit.compare(normal, paused, MODES[1])
    for name in ("events.csv", "frames.csv", "domains.csv"):
        require(digest(base/MODES[0]/name) == digest(base/MODES[1]/name), f"Changed {name}")
    events = normal["events"]
    return dict(movieSha256=MOVIE, romSha1=normal["rom"], core=audit.CORES["X2"], cx4Sha1=audit.CX4,
                coreFileSha256=normal["core"], emuHawkSha256=normal["emulator"], frames=LAST+1,
                modes=list(MODES), domains=normal["fields"][1:], lowSha256=ref["scene_sha256"],
                callbacks=len(events), fontFrame=check_events(events),
                busy=[events[i]["busy"] for i in (1, 2, 4, 8)],
                hashes={k: digest(base/MODES[0]/k) for k in ("events.csv", "frames.csv", "domains.csv")},
                pngListSha256=sha256("".join(normal["images"].values()).encode("ascii")).hexdigest(),
                rgbaListSha256=sha256("".join(normal["pixels"]).encode("ascii")).hexdigest(),
                **timeline((base/MODES[0]/"low.bin").read_bytes()),
                warnings={k: run["warnings"] for k, run in zip(MODES, runs, strict=True)})


def describe(data):
    return f"""# X2 stage 01 · The first window pass waits one update

On frame 493 the hologram raises the transfer counter $1F38 twice. The small window
reads 16 and leaves its setup offset at zero. It requests font descriptor $0E on
frame {data['fontFrame']}, when both the count and the cursor are clear.

[CPU and managed controls](README.md) · [Public measurements](movie.json) · [Verifier](../../../tools/parity/linux_x2_hologram.py)

## Execution order

These are pre-instruction samples. An event between completed frames 492 and
493 belongs to frame 493. The clock at $09CC wraps independently of the movie
counter. The observer uses a nine-frame window, from 490 through 498, with ten
instruction sites and {data['callbacks']} hits. The window and the portrait have separate direct pages.

| Frame | Local visit | Observation |
| ---: | ---: | --- |
| 493 | 38 | $29:B485 runs at D=$0D58 with $1838 still free. The two $08:CA01 stores at the same D take $1F38 from 0 to 8 to 16. The reads at $08:CA04 confirm each store. |
| 493 | 38 | At D=$1838, $02:E521 sees $1F38=16 and $A4=16. At $02:E524 the low accumulator byte is 16. Execution reaches $02:E530 without the call at $02:E52C. |
| 494 | 39 | $02:E521 now sees 0 and 0. $02:E52C executes with Y=$0E and offset +2 already equal to 2. At $02:E530 the cursor is 8. |
| 495 | 40 | $02:E531 admits the next step. The block move at $02:E54B executes 32 times, from X=$0300 and Y=$BC00 through X=$031F and Y=$BC1F. |
| 496 | 41 | D=$0D18 makes a separate pair of uploads. The counter reaches 32. The window takes $02:E552 with +2=4 and finishes with +1=1, +2=0. |

### From opening through removal

Visit 1 is the first admitted update of the world actor at frame {data['owner'][0]}.
For this interval the movie frame equals visit + 455. End-of-frame WRAM shows
the following inclusive lifetimes within frames 455–847.

| Direct page | ID | First | Last |
| --- | --- | ---: | ---: |
| $0D58 | $5C | {data['owner'][0]} | {data['owner'][1]} |
| $1838 | $2A | {data['window'][0]} | {data['window'][1]} |
| $0D98 | $5C | {data['portrait'][0]} | {data['portrait'][1]} |

The worker byte $60 becomes 2 at frame {data['task'][0]}. The text flag $1F50
rises at {data['text'][0]}. Both are clear at {data['task'][1]}.
The $1F51 changes occur at {", ".join(map(str, data['textChanges']))}.
Within frames 493–846, the input word $0A0E rises to $1000 at {data['startEdges'][0]}
and returns to zero at {data['startEdges'][1]}. The controlled Start case
holds the button from visit 221 through text completion. Its managed
comparison checks the effect of the busy input. The full managed scheduler,
controller states outside this interval and whole-scene parity remain open.

## Reproduction

The two isolated Linux processes used BizHawk 2.11, Lua 5.4, BSNESv115+ and
the pinned CX4. The movie begins at a private saved state. Audio was disabled,
clock throttle was enabled at 100%, and turbo, seek and frame skipping were off.
One process paused at each sample. The other paused only at the two endpoints,
including the movie's automatic stop. All {data['frames']} consecutive images matched as
both PNG and decoded RGBA. All five memory hashes matched on each frame.
The concatenated low 8 KiB of WRAM matched the separate [prior receipt](../x23-movies/movies.json).
Both logs contain one Waterbox memory-block hash warning on load and two X11
BadMatch warnings. These warnings remain in the record. Two matching replays
establish repeatability on this setup only.

Run the [verifier](../../../tools/parity/linux_x2_hologram.py) from the repository
root with the private inputs outside Git. Use the Moth Stage recording identified
by the hash in the measurement. The output directory must be new for capture.

```sh
p=tools/parity/linux_x2_hologram.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --movie "$MOVIE" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Add `--write` to regenerate the public text and JSON from the private pair.
Set `XSHARP_TEST_X2_WINDOW_PAIR` to the same directory for the optional regression.
Only hashes, reviewed values and aggregate timing leave the private workspace.
"""


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--output", type=Path, required=True, help="Private directory outside Git")
    cli.add_argument("--capture", action="store_true")
    cli.add_argument("--write", action="store_true", help="Regenerate the aggregate and guide")
    cli.add_argument("--timeout", type=int, default=480)
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    args = cli.parse_args()
    if args.capture:
        if not (args.emulator and args.movie and args.rom and args.cx4):
            cli.error("Provide --emulator, --movie, --rom and --cx4")
        capture(args.output, args.emulator, args.movie, args.rom, args.cx4, args.timeout)
    data = verify(private(args.output))
    for name, text in (("movie.md", describe(data)), ("movie.json", json.dumps(data, indent=2)+"\n")):
        path = DEST/name
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Changed {name}")
    print(f"Verified {data['frames']} images and {data['callbacks']} callbacks")


if __name__ == "__main__":
    main()
