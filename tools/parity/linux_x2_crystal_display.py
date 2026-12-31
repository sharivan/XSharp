"""X2 USA. Observe health, effect and pause clocks on the private power-on replay."""
import argparse
from collections import Counter
import csv
from hashlib import sha256
import json
from pathlib import Path

import linux_x2_reset_movie as power
from linux_movie_audit import capture as record, digest, playback_checks, require

ROOT = power.audit.ROOT
PAGE = ROOT / "docs/parity/cloud-reviews/p04-crystal-display"
EARLY, LATE = 5820, 6470
SITES = (
    0x01D5EE, 0x01D60E, 0x01D64D, 0x01D65F, 0x01D674, 0x01D67F, 0x01D683,
    0x019CEE, 0x019D01, 0x019D20, 0x019E9B, 0x019EA3, 0x019EB0, 0x019EB4,
    0x019EBE, 0x019EC2, 0x019EE2, 0x019EF0, 0x019EFB, 0x019CD4,
    0x0098D6, 0x008F8A, 0x00C11A, 0x00CB7E, 0x00CB8E, 0x00CBAA,
    0x00CBF3, 0x00CBAD, 0x08DF21, 0x08DF75, 0x08DF78, 0x08DF86, 0x00A1BB,
)
IMAGES = (5820, 5851, 5852, 5853, 5856, 5860, 5861, 5862, 5870, 6002, 6031, 6032, 6033,
          6034, 6307, 6308, 6309, 6310, 6351, 6400, 6426, 6427, 6428, 6470)
COLUMNS = "display pc cycles d db p health gate mask lock last marker control owner clock phase timer effect weapon logic".split()


def script(folder, mode):
    """Reuse power-on validation, with read-only probes solely in the effect window."""
    body = power.script(folder, mode)
    install = 'for _,pc in ipairs({' + ','.join(map(hex, power.SITES)) + '}) do install(pc) end'
    first = body.index('    local r=emu.getregisters()')
    last = body.index('   end,pc,"X2 reset observer"', first)
    body = body[:first] + r"""    local r=emu.getregisters()
    local values={emu.framecount()+1, pc, emu.totalexecutedcycles(), r.D, r.B, r.P,
       b(0x9FF),b(0x1F32),b(0x1F33),b(0x1F25),b(0x1F2B),b(0x1F4F),b(0xA46),b(0x1F45),
       b(0xA55),b(0x10D9),b(0x1114),b(0x8D1),b(0xA0B),b(0x9CC)}
    rows:write(table.concat(values,","),"\n")
""" + body[last:]
    for old, new in (
        (install, ""),
        (','.join(power.NAMES), ','.join(COLUMNS)),
        (','.join(map(str, power.PAGES)), ','.join(map(str, IMAGES))),
        ('if i==1200 then', f'if i=={EARLY} then\n'
         '    for _,pc in ipairs({'+','.join(map(hex, SITES))+'}) do install(pc) end\n'
         f'   end\n   if i=={LATE} then'),
        ('X2 reset observer', 'X2 display clocks'),
    ):
        require(body.count(old) == 1, "Power-on observer changed")
        body = body.replace(old, new)
    return body


def capture(folder, mode, exe, movie, rom, firmware, timeout=1000):
    power.inspect(movie, rom, firmware)
    require(folder.is_absolute() and not any((p/".git").exists() for p in folder.resolve().parents),
            "Use a fresh private directory outside Git")
    record(folder, exe, movie, rom, firmware, "X2", mode, timeout, script_text=script(folder, mode))
    return playback_checks(folder, mode, "X2")


def validate_sites(lines):
    """Verify the instruction ordering and the pre-instruction register samples."""
    require(lines and all(len(r) == len(COLUMNS) for r in lines), "Incomplete callback")
    rows = [dict(zip(COLUMNS, row, strict=True)) for row in lines]
    require(all(EARLY < r["display"] <= LATE and r["pc"] in SITES and r["db"] == 6 for r in rows)
            and all(x["cycles"] < y["cycles"] and x["display"] <= y["display"]
                    for x, y in zip(rows, rows[1:])), "Unexpected callback site, bank or time")
    by_site = Counter(r["pc"] for r in rows)
    expected = Counter({p: 1 for p in SITES if p not in (0x008F8A, 0x019EF0, 0x019EFB, 0x019CD4)})
    expected.update({0x0098D6: 572, 0x019E9B: 179, 0x019EE2: 137, 0x01D64D: 1})
    require(by_site == expected, "Wrong callback multiplicity")

    def series(pc, *keys):
        return [tuple(r[k] for k in keys) for r in rows if r["pc"] == pc]

    require(series(0x01D64D, "display", "d", "health") == [(5856, 0x1578, 16), (5860, 0x1578, 17)],
            "HP stores changed")
    for pc, first, total, interval, timer, phase, effect in (
        (0x019E9B, 5853, 180, 1, 180, 2, 1), (0x019EE2, 6034, 138, 2, 240, 4, 0)
    ):
        hits = [r for r in rows if r["pc"] == pc]
        require(all((r["display"], r["d"], r["p"] & 48, r["phase"], r["effect"], r["timer"]) ==
                    (first + i * interval, 0x10D8, 48, phase, effect, timer - i) for i, r in enumerate(hits))
                and len(hits) == total, "Different effect cadence")
    for pc, lock, marker, control in (
        (0x01D65F, 1, 2, 1), (0x01D674, 0, 2, 1), (0x01D67F, 0, 0, 1), (0x01D683, 0, 0, 0)
    ):
        require(series(pc, "display", "d", "lock", "last", "marker", "control", "timer", "effect")
                == [(5861, 0x1578, lock, lock, marker, control, 171, 1)], "Different recovery release")
    require(series(0x019EBE, "display", "phase", "timer", "gate", "mask", "control")
            == [(6032, 4, 240, 128, 1, 0)], "Clock handoff changed")
    require(series(0x00CB8E, "display", "weapon", "phase", "timer") == [(6427, 2, 4, 102)]
            and series(0x08DF86, "display", "weapon", "phase", "timer", "gate", "clock", "owner")
            == [(6427, 0, 0, 102, 0, 0, 0)], "Different menu close")
    return len(lines)


def record_hash(values):
    return sha256(json.dumps(values, separators=(",", ":")).encode("ascii")).hexdigest()


def summarize(folder, mode):
    from PIL import Image
    power.inspect(folder/"recording.bk2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require((folder/"read.lua").read_text(encoding="utf8") == script(folder, mode), "Unexpected observer")
    reference = json.loads(power.DEST.with_suffix(".json").read_bytes())
    warnings = playback_checks(folder, mode, "X2")
    info = power.low.check_samples(folder, dict(inputs=power.INPUTS, game="X2", movie_sha256=power.MOVIE,
                                               scene_sha256=reference["wram"]))
    require(info["traceLfSha256"] == reference["trace"] and info["lagAfterInput"] == reference["lag"],
            "Power-on replay changed")
    for field, binary in (("emulator", "EmuHawk.exe"),
                          ("module", "dll/" + power.audit.MODULES[power.audit.CORES["X2"]] + ".zst")):
        require(digest(folder/"emulator"/binary) == reference[field], "Changed emulator or core")
    with (folder/"sites.csv").open(encoding="ascii", newline="") as f:
        header, *rows = csv.reader(f)
    require(header == COLUMNS, "Different callback fields")
    sites = [list(map(int, r)) for r in rows]
    count = validate_sites(sites)
    with (folder/"screens.csv").open(encoding="ascii", newline="") as f:
        fields, *samples = csv.reader(f)
    require(fields == ["display", "wram", "vram", "cgram", "oam"]
            and [int(r[0]) for r in samples] == list(IMAGES), "Missing image or domain")
    for r in samples:
        require(len(r) == 5 and all(power.audit.SHA256.fullmatch(v) for v in r[1:]), "Bad domain digest")
        with Image.open(folder/f"display-{r[0]}.png") as frame:
            require(frame.size == (256, 224) and frame.format == "PNG", "Unexpected frame")
            r.append(sha256(frame.convert("RGBA").tobytes()).hexdigest())
    return dict(wram=reference["wram"], trace=reference["trace"], count=count, sites=record_hash(sites),
                displays=list(IMAGES), domainsAndPixels=record_hash(samples)), warnings


def paired(path):
    runs = [summarize(path/mode, mode) for mode in power.MODES]
    require(runs[0][0] == runs[1][0], "The two playback modes differ")
    return dict(schema=1, evidence=runs[0][0], warnings={m: r[1] for m, r in zip(power.MODES, runs, strict=True)})


def render(receipt):
    reference = json.loads(power.DEST.with_suffix(".json").read_bytes())
    evidence = receipt["evidence"]
    require(receipt["schema"] == 1 and evidence["wram"] == reference["wram"]
            and evidence["trace"] == reference["trace"] and evidence["count"] == 918
            and evidence["displays"] == list(IMAGES) and all(
                power.audit.SHA256.fullmatch(evidence[k].upper()) for k in ("sites", "domainsAndPixels")),
            "Incomplete evidence")
    require(receipt["warnings"] == {m: dict(waterboxHashMismatch=0, x11BadMatch=2) for m in power.MODES},
            "Review playback warnings again")
    return """# X2 USA · Three clocks in the Crystal Hunter recording

**The health pickup releases the shared hold after nine displays.
The weapon finishes 180 distortion updates.** Slowdown then runs
for 138 admitted updates in this recording. The equipment change
ends it with 102 still available. There is no single 150-display
countdown for these events.

The [power-on movie](p04-power-on.md) is the private *Chop Register
Floor Travel With CSG* run. The two extra passes use BizHawk 2.11,
BSNESv115+, muted sound, Xvfb and the same CX4. Normal speed at 100%
and individual advances agree on all 7,601 low-WRAM samples, 918
selected CPU callbacks, and 24 decoded RGBA images with WRAM, VRAM,
CGRAM and OAM. Each process logged two X11 BadMatch warnings and no
Waterbox hash warning. The [receipt](p04-crystal-display.json)
retains aggregate checksums only. The original movies, states and
pictures remain private.

## Event order

Display zero precedes input one. CPU samples precede each instruction.
The game uses bank $06 for data at the listed sites. The clock and HP
stores below use byte A and byte indexes unless noted. File offsets
refer to the headerless USA revision in the power-on receipt.

| Display | Bus | File | Observation |
| ---: | --- | --- | --- |
| 5852 | $01:9CEE | $009CEE | Weapon record D=$10D8 enters setup. The recovery item at D=$1578 begins its hold later on the same display. |
| 5853 | $01:9D01 | $009D01 | The weapon replaces the shared marker $7F with 2. The first distortion visit starts with 180 remaining. |
| 5856 and 5860 | $01:D64D | $00D64D | STA $09FF raises HP from 16 to 17 and then 18. |
| 5861 | $01:D65F to $01:D683 | $00D65F to $00D683 | The pickup clears the seven hold bytes and the shared marker. Its release helper clears the player hold. The distortion descriptor is still enabled and the weapon timer reads 171. |
| 6032 | $01:9E9B | $009E9B | The 180th DEC $3C takes one to zero. Setup of the slow clock reloads 240 and enables alternating admission. The later release call at $01:9EBE sees the player hold already clear. |
| 6034 to 6308 | $01:9EE2 | $009EE2 | DEC $3C executes every second display, 138 times. The final value is 102. |
| 6340 | $00:C11A | $00411A | The pause menu reads weapon 2. The effect timer remains at 102 throughout the menu. |
| 6427 | $00:CB8E and $08:DF86 | $004B8E and $045F86 | The menu selects the basic weapon. The follow-up returns with the shot phase, owner counters and slow gate cleared. The remaining byte is stale. |

See the [recovery code](../native-code/x2/x2-sub-tanks.md),
[weapon clocks](../native-code/x2/x2-pool-f90d-10.md),
[pause selection](../native-code/x2/x2-pause-open.md) and
[equipment follow-up](../native-code/x2/x2-shared-08df21.md).
The [uninterrupted control](../native-crystal-clock/README.md) covers
a different lifetime. The pickup and the transition share a hold.
Only the pickup is done at display 5861. Compare motion admission,
distortion and slowdown independently. At XSharp `ce0f310a6` the
[effect](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/XSharp/Engine/Entities/Effects/X2CrystalHunterTimeEffect.cs#L29-L37)
cancels its controllers on removal. An integrated replay in XSharp is
pending. These clocks alone establish neither full CSG compatibility
nor an unexpected destination of execution.

## Verification

In `tools/parity` run `python -B linux_x2_crystal_display.py` to
check the report, and `python -B -m unittest test_x2_crystal_display`
for regression checks. Add `--private DIR` to the first command to
verify both recordings outside Git. For a new pair include
`--capture --emulator EXE --movie BK2 --rom SFC --cx4 FIRMWARE`.
Use `--write` only with both private runs. The optional test uses
`XSHARP_TEST_CRYSTAL_DISPLAY` as the private directory.
"""


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--private", type=Path)
    for key in ("emulator", "movie", "rom", "cx4"):
        p.add_argument("--" + key, type=Path)
    p.add_argument("--capture", action="store_true")
    p.add_argument("--write", action="store_true")
    args = p.parse_args()
    if args.capture:
        sources = (args.emulator, args.movie, args.rom, args.cx4)
        if not args.private or not all(sources):
            p.error("Capture requires a new private directory, emulator, movie, ROM and CX4")
        base = args.private.resolve()
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Keep private runs outside Git")
        base.mkdir(mode=0o700, parents=True, exist_ok=False)
        for mode in power.MODES:
            capture(base/mode, mode, *(p.resolve() for p in sources))
    if not args.private and args.write:
        p.error("--write requires a verified private pair")
    data = paired(args.private.resolve()) if args.private else json.loads(PAGE.with_suffix(".json").read_bytes())
    text = render(data)
    for suffix, body in [(".json", json.dumps(data, indent=2, sort_keys=True) + "\n"), (".md", text)]:
        path = PAGE.with_suffix(suffix)
        if args.write:
            path.write_text(body, encoding="utf8")
        else:
            require(path.read_text(encoding="utf8") == body, f"Refresh {path.name}")
    print("Verified P04 display clocks" + (" and both replays" if args.private else ""))


if __name__ == "__main__":
    main()
