"""Check X2 command 22 in a private, unaltered Sea Canthller movie on Linux BizHawk 2.11."""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_wram_reference import sea_reference
from linux_x2_water import private


LAST = 660
MODES = ("normal", "paused-a")
COLUMNS = "frame clock pc slot x y phase angle cx cy px py a left right".split()
OBSERVER = r"""
local edges=assert(io.open(out.."edges.csv","w"))
edges:write("frame,clock,pc,slot,x,y,phase,angle,cx,cy,px,py,a,left,right\n")
local function observe(pc,copy)
 event.on_bus_exec(function()
  local slot=emu.getregister("D")
  local parent=u(slot+0x33)
  if b(0x1FAD)~=3 or b(slot+10)~=0x2A or b(parent+10)~=0x29 then return end
  local clock=b(0x9CC)
  local base=0x1E000+512*(clock&1)
  local left=copy and memory.hash_region(base,226,"WRAM") or "-"
  local right=copy and memory.hash_region(base+256,226,"WRAM") or "-"
  local row={emu.framecount()+1,clock,string.format("%06X",pc),slot,
    u(slot+5),u(slot+8),b(slot+3),b(slot+31),u(0x1E5D),u(0x1E60),
    u(0x9DD),u(0x9E0),emu.getregister("A")&65535,left,right}
  edges:write(table.concat(row,","),"\n")
  edges:flush()
 end,pc,"X2 CX4 command observer","System Bus")
end
observe(0x039242,true)
observe(0x039324,true)
observe(0x039512,false)
observe(0x03953E,false)
"""


def script(folder, mode):
    source = audit.render(folder, "X2", mode)
    for key in ("local LAST = 60", "local function sample(i)", "\nlog:close()"):
        require(source.count(key) == 1, "Review the paired Lua template")
    return (source.replace("local LAST = 60", f"local LAST = {LAST}")
            .replace("local function sample(i)", OBSERVER+"local function sample(i)")
            .replace("\nlog:close()", "\nedges:close()\nlog:close()"))


def capture(base, emulator, movie, rom, cx4, timeout):
    ref = sea_reference()
    require(digest(movie) == ref["movieSha256"] and audit.inspect(movie, rom, cx4) == ("X2", 6086),
            "Use the pinned X2 recording, cartridge and data ROM")
    base = private(base)
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for mode in MODES:
        folder = base/mode
        audit.capture(folder, emulator, movie, rom, cx4, "X2", mode, timeout,
                      script_text=script(folder, mode))


def entries(path):
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == COLUMNS, "Unexpected command trace header")
        previous = 0
        for fields in reader:
            require(set(fields) == set(COLUMNS) and all(fields.values()), "Incomplete command trace")
            row = {k: (int(v) if k not in ("pc", "left", "right") else v) for k, v in fields.items()}
            require(previous <= row["frame"] <= LAST and row["frame"] > 0, "Out-of-order command trace")
            require(row["pc"] in ("039242", "039324", "039512", "03953E"), "Unobserved hook")
            copy = row["pc"] in ("039242", "039324")
            for k in ("left", "right"):
                require(audit.SHA256.fullmatch(row[k]) if copy else row[k] == "-", "Bad page digest")
            require(all(0 <= row[k] <= 65535 for k in ("x", "y", "px", "py", "cx", "cy", "slot", "a"))
                    and all(0 <= row[k] <= 255 for k in ("clock", "angle", "phase")), "Unexpected CPU field")
            previous = row["frame"]
            yield row


def project(image, firmware, row):
    from native_cx4_windows import Window
    from test_x2_bank03_sea_canthller import beam, PART
    p = beam(image, (row["x"], row["y"]))
    p.put(PART+3, row["phase"])
    p.put(PART+31, row["angle"])
    p.put(0x09CC, row["clock"])
    for addr, field in ((0x1E5D, "cx"), (0x1E60, "cy"), (0x09DD, "px"), (0x09E0, "py")):
        p.put(addr, row[field], 2)
    pc = row["pc"]
    with Window(image, firmware).attach(p) as probe:
        if pc in ("039242", "039324"):
            p.run(0x0395C5 if pc == "039242" else 0x0395E9)
            p.run(0x039671)
            base = 0x7FE000+(row["clock"] & 1)*512
            sums = [sha256(bytes(p.byte(base+page+i) for i in range(226))).hexdigest().upper()
                    for page in (0, 256)]
            call, = probe.calls
            require(call.pc == 34, "Wrong command on copy")
            return sums, call.args
        p.run(0x039508 if pc == "039512" else 0x03952F)
        call, = probe.calls
        require(call.pc == 31, "Wrong command on aim test")
        return call.result[2] & 65535, call.args


def compare_observations(image, firmware, rows):
    from collections import Counter
    counts = Counter()
    first = {}
    for row in rows:
        pc = row["pc"]
        value, args = project(image, firmware, row)
        copy = pc in ("039242", "039324")
        expected = [row["left"], row["right"]] if copy else row["a"]
        require(value == expected, f'Changed command result on frame {row["frame"]} at {pc}')
        if pc not in first:
            first[pc] = [row["frame"], row["angle"], list(args)]
        counts[pc] += 1
    require(set(first) == {"039242", "039324", "039512", "03953E"}, "Missing a copy or aim path")
    copies = counts["039242"]+counts["039324"]
    return dict(counts=dict(sorted(counts.items())), first=first, copiedBytes=452*copies,
                parity=sorted({r["clock"] & 1 for r in rows if r["pc"] in ("039242", "039324")}))


def match_scene(run, scene):
    cgram = run["fields"].index("CGRAM:512")
    for i, fields in enumerate(run["states"]):
        actual = [fields[k] for k in (0, 1, 2, 3, 4, 7, 9, 10)]+[run["rows"][i][cgram]]
        expected = [scene[i][name] for name in (
            "frame", "lag", "stage", "playerX", "playerY", "playerHP", "camX", "camY", "cgram")]
        require(actual == expected, f"Scene mismatch at frame {i}")


def verify(base, scene_path):
    from linux_x2_water import read_scene
    from native_cx4_windows import data_rom
    ref = sea_reference()
    scene = read_scene(scene_path, ref)
    sources = [(private(base/mode), mode) for mode in MODES]
    for folder, mode in sources:
        movie = folder/"recording.bk2"
        cx4 = folder/"emulator/Firmware/SNES_cx4.rom"
        rom = folder/"source.sfc"
        require(digest(movie) == ref["movieSha256"] and audit.inspect(movie, rom, cx4) == ("X2", 6086),
                "Different movie or hardware")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
                "Command observer changed")
    runs = audit.read_runs(sources, "X2", 6086, visits=LAST+1)
    for (folder, _), run in zip(sources, runs, strict=True):
        match_scene(run, scene)
        run["trace"] = digest(folder/"edges.csv")
    a, b = runs
    audit.compare(a, b, MODES[1])
    require(a["trace"] == b["trace"], "Command traces differ")
    samples = list(entries(base/MODES[0]/"edges.csv"))
    result = compare_observations(rom.read_bytes(), data_rom(cx4), samples)
    for row in samples:
        require(int(scene[row["frame"]]["logic"]) == row["clock"],
                f'Unexpected logic counter at frame {row["frame"]}')
    return dict(movieSha256=a["movie"], romSha1=a["rom"], core=audit.CORES["X2"],
                cx4Sha1=audit.CX4, coreFileSha256=a["core"], emuHawkSha256=a["emulator"],
                frames=LAST+1, modes=list(MODES), firstInput=1, lastInput=LAST,
                domains=a["fields"][1:], commandTraceSha256=a["trace"],
                hashes={name: digest(base/MODES[0]/name) for name in ("frames.csv", "domains.csv")},
                pngListSha256=sha256("".join(a["images"].values()).encode("ascii")).hexdigest(),
                firstCommandFrame=samples[0]["frame"], lastCommandFrame=samples[-1]["frame"],
                **result, warnings={k: run["warnings"] for k, run in zip(MODES, runs, strict=True)})


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--output", type=Path, required=True, help="Private root outside Git")
    cli.add_argument("--scene", type=Path, required=True, help="Private full scene.csv from the X2 audit")
    cli.add_argument("--capture", action="store_true", help="Collect two new replays")
    cli.add_argument("--write", action="store_true", help="Regenerate the public aggregate from the private pair")
    cli.add_argument("--timeout", type=int, default=720)
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    args = cli.parse_args()
    if args.capture:
        if not (args.emulator and args.emulator.name == "EmuHawk.exe" and args.emulator.is_file()
                and args.movie and args.cx4 and args.rom and args.timeout > 0):
            cli.error("Use the BizHawk 2.11 executable, recording, ROM and CX4")
        capture(args.output, args.emulator.resolve(), args.movie, args.rom, args.cx4, args.timeout)
    data = verify(private(args.output), args.scene)
    if args.write:
        from native_cx4_windows import asm, DEST
        asm.verify(documents(data), DEST, True)
    print(json.dumps(data, indent=2))


def documents(data):
    counts = data["counts"]
    rows = data["first"]
    n = data["frames"]
    require(n == LAST+1 and data["firstInput"] == 1 and data["lastInput"] == LAST,
            "Unexpected movie sample count")
    require(data["movieSha256"] == sea_reference()["movieSha256"] and data["romSha1"] == audit.REVISIONS["X2"]
            and data["cx4Sha1"] == audit.CX4 and data["core"] == audit.CORES["X2"], "Unexpected input hashes")
    require(data["modes"] == list(MODES) and data["parity"] == [0, 1]
            and data["copiedBytes"] == 452*(counts["039242"]+counts["039324"]),
            "Wrong window byte count or buffer use")
    lines = [
        "# X2 Sea Canthller window and aim readback", "",
        f'All {data["copiedBytes"]:,} bytes in the two staged boundaries agreed by SHA-256, '
        f'as did all {counts["039512"]+counts["03953E"]} heading readbacks. The test replays '
        f'the first {LAST} recorded inputs and samples the initial state. '
        f'Each of the {n} frames matched between normal playback and individual frame advances '
        "in the original recording core. These comparisons cover this portion of the movie only.", "",
        "[Window listing](../native-code/x2/x2-shared-039671.md) · "
        "[Heading study](../native-cx4-polar/README.md) · [Receipt](movie.json) · "
        "[Verifier](../../../tools/parity/linux_x2_cx4.py)", "",
        "## Where to sample", "",
        "The same read-only observer runs on BizHawk 2.11 Linux, BSNESv115+ and Lua 5.4 in two separate "
        "private Xvfb processes. Both runs require sound off, speed 100%, clock throttle, no turbo, "
        "no seek and zero frame skip. The observer requires an active X2 stage 03 child with ID 2A hex "
        "whose parent has ID 29 hex. The hooks read WRAM and the accumulator. They never change the "
        "game state or controller inputs.", "",
        "| Bus | Measurement | Count | First frame | Angle | Replayed argument words |",
        "| --- | --- | ---: | ---: | ---: | --- |"]
    for pc, purpose in (("039242", "Wide edges"), ("039512", "Wide aim"),
                        ("039324", "Narrow edges"), ("03953E", "Narrow aim")):
        frame, heading, args = rows[pc]
        lines.append(f'| `{pc[:2]}:{pc[2:]}` | {purpose} | {counts[pc]} | {frame} | {heading} | '
                     +", ".join(map(str, args))+" |")
    lines.extend(["",
        "The first edge sample falls on input 220. At `03:9242` or `03:9324` the move instructions "
        "have finished. Hash 226 bytes per page from WRAM offsets 1E000 and 1E100 hex, adding 512 "
        "for odd `$09CC`. Re-run the original CPU wrappers on the recorded child position, camera, angle "
        "and clock. For the wide request subtract 128 modulo 256 and spread by 16 on either side. For the "
        "narrow request the two angle words are equal and R6 adds a 256-subpixel bias to the right edge. "
        "Command 22 uses the origin plus (23, 24). The model computes both 256-byte results, then the "
        "CPU copies the first 226 of each. Every observed digest matched. The sums quoted above count "
        "the copied bytes, not distinct addresses.", "",
        "The angle request uses Y +21, three pixels above the window origin. The observer reads A before "
        "the 16-bit comparison against 256. The input differences in the last column are unsigned word "
        "encodings. For example 65519 stands for −17. Compare each A to the unmasked command 1F result. "
        "The wide test has fewer samples because an active drawing pass need not sample player aim.", "",
        "## Independent checks", "",
        "Both runs matched in decoded RGBA, PNG file bytes, dimensions, the player and camera log, and "
        +", ".join(k.split(":")[0] for k in data["domains"])+
        ". The CPU hook log is identical. Each visit also agrees with the existing full "
        "[scene reference](../../enemies/native/sea-canthller-source.json) for lag, stage, player "
        "coordinates, HP, camera and CGRAM. All hook clocks agree with that frame's recorded logic byte.", "",
        "| Run | Waterbox hash warnings | X11 BadMatch messages |",
        "| --- | ---: | ---: |"])
    for mode in data["modes"]:
        warnings = data["warnings"][mode]
        lines.append(f'| {mode} | {warnings["waterboxHashMismatch"]} | {warnings["x11BadMatch"]} |')
    lines.extend(["",
        "These counts describe the recorded processes. A host warning is separate from the measured "
        "command and playback checks. There is no comparison with XSharp's final rendering here.", "",
        "## Private reproduction", "",
        "Use the private [scene log](../cloud-reviews/engine-replies.md#repeat-the-full-checks), "
        "the corresponding unmodified BK2 with its embedded starting state, a fresh output directory "
        "outside Git, the pinned USA image and the CX4 data ROM. Install Pillow, Xvfb, xauth and Mono.", "",
        "```sh",
        'python -B tools/parity/linux_x2_cx4.py --capture --output "$PRIVATE/windows" \\',
        '  --scene "$PRIVATE/full/Sea Canthller/scene.csv" --movie "$MOVIES/Sea Canthller.bk2" \\',
        '  --emulator "$BIZHAWK/EmuHawk.exe" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$XSHARP_TEST_CX4"',
        "```", "",
        "To recheck the same private folders, use just `--output` and `--scene`. To regenerate this page "
        "and the companion receipt from those checks, add `--write`. Keep the emulator, input files, "
        "screenshots, states and raw logs outside both repositories.", ""])
    return {"movie.md": "\n".join(lines), "movie.json": json.dumps(data, indent=2)+"\n"}


if __name__ == "__main__":
    main()
