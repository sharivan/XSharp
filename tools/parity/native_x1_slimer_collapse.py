"""B320. X1 Thunder Slimer lethals with the held body and both live effect chains."""
import argparse
import csv
import io
from collections import Counter
from copy import deepcopy
from functools import lru_cache
import subprocess

import annotated_routines as asm
import native_x1_oam_order as oam
from native_x1_oam_order import require
from native_x1_slimer_shell import (A, BODY, STOP, ROOT, ACTOR, ENGINE, _tick, _select, hit_start, setup, stage,
                                    _mask, Package)
from test_x1_sky_claw_capture import CaptureWindow
from test_x1_cave_path import Passage

DEST = asm.ROOT / "docs/parity/cloud-reviews/b320-slimer-collapse.md"
LEDGER = DEST.with_name("b320-slimer-effects.csv")
SMALL = tuple(range(0x1928, 0x1D08, 32))


def position(p, s):
    return p.word(s+5), p.word(s+8)


class Activity(list):
    def __init__(self, p):
        super().__init__()
        self.cpu = p
        self.calls = []
        self.births = []
        self.bounces = []
        self.frees = []
        self.peak = 0
        self.boundaries = 0
        self.maps = []

    def append(self, pc):
        p = self.cpu
        if pc in (0x8088A2, 0x8088CD):
            self.calls.append((self[-1], p.d, p.a & 255))
        if pc == 0x80D35B:
            self.peak = sum(bool(p.word(s)) for s in SMALL)
            for s in SMALL:
                if p.word(s) == 1 and p.byte(s+10) in (2, 43):
                    self.births.append((s, p.byte(s+10), *position(p, s), p.byte(s+4), p.byte(s+7)))
        if pc == 0x83F9BF:
            self.bounces.append(p.d)
        if pc == 0x82839A and p.d in SMALL and p.byte(p.d+10) in (2, 43):
            self.frees.append(p.d)
        super().append(pc)


def _visit(p, t, *, tail=False):
    _select(p, 0)
    stage._clear_lists(p)
    p.put(0xB9C, t)
    p.trace = log = Activity(p)
    trace = []
    pc = 0x80D35B if tail else 0x809A96
    # Each successful ID 02 request reaches the cartridge independently.
    # Resume only at the common activation suffix, keeping the return stack.
    while True:
        CaptureWindow.run(p, pc, hooks={0x81812E: lambda c: None}, stop=(0x809AA0, *STOP), limit=75000)
        trace.extend(p.trace)
        log.maps.extend(a for a, v in p.writes if 0x7E2000 <= a < 0x7EA600 and not a & 1)
        if p.pc != 0x84A46D:
            break
        require((p.trace[-1], p.m, p.ix, p.byte(p.x)) == (0x84A46B, 8, 16, 0), "Effect allocation")
        log.boundaries += 1
        pc = 0x84A484
    require((p.pc, p.s, p.db) == (0x80D37F if tail else 0x809AA0, 0x1FF, 0x86) and not p.frames,
            f"Exit {p.pc:06X} t{t}")
    _select(p, 0)
    p.trace = []
    packed = oam.pack(p)
    return trace, log, packed


def _setup(image):
    graphics = oam.ObjResource(image, 6, 2, 0x5C)
    p = setup(image, graphics, 0x1234)
    forks = {}
    for t in range(1, 199):
        _tick(p, t)
        _select(p, 0)
        oam.pack(p)
        if t in (197, 198):
            forks[t+1] = deepcopy(p)
    return forks


def _project(p, widths, stamped):
    # Consume the ordinary publication with other transfer queues drained
    # on a copy. Unknown data at the first even visit remains unknown.
    q = Passage(p)
    stage._clear_lists(q)
    oam.stages._publish(q)
    channels = oam.stages._channels(q)
    if q.byte(0xAA1):
        require(channels == {7: (0x42, 0x10, 0xAD2, 0x7F)} and not q.byte(0xAA8), "HDMA assignment")
        require([(q.byte(b), q.word(b+1)) for b in (0xAD2, 0xAD5, 0xAD8)] ==
                [(0xF0, 0xD000), (0xF0, 0xD0E0), (1, 0xD1C0)] and not q.byte(0xADB), "HDMA table")
        require(q.word(0xB8) == 0xFFC8, "Unexpected horizontal offset")
        if not stamped:
            return None
        rows = [(i+q.word(0x7FD000+2*i)) & 255 for i in range(224)]
    else:
        require(not channels, "Unexpected HDMA owner")
        rows = [(i+q.word(0xBA)) & 255 for i in range(224)]
    return len(set(rows)), sum(bool(widths[i]) for i in rows), sum(widths[i] for i in rows)


def _case(start, t0, widths):
    p = Passage(hit_start(start, hp=1))
    held = {}
    effects, cues, timeline, profiles = [], [], {}, {}
    stamped = False
    full = None
    for u in range(425):
        t = t0+u
        tail = not p.word(A)
        pcs, log, packed = _visit(p, t, tail=tail)
        body = len(packed.parts(BODY))
        if tail and u <= released + 20:
            # The moving camera changes culling after release. Keep the
            # ordinary continuation separate from the fixed-camera ledger.
            _visit(full, t)
            if u == released+1:
                require((p.word(0x1E4D), full.word(0x1E4D)) == (3072, 3070) and
                        all(p.byte(i) == full.byte(i) for s in held for i in range(s, s+32)),
                        "First camera control")
            if u == released+20:
                require(any(full.word(s) == 0 for s in held), "No culling difference")
        if u <= 39 or u in (274, 275, 276, 277, 278):
            stamped |= 0x84B82B in pcs
            if p.word(A):
                profiles[u] = _project(p, widths, stamped)
            elif not tail:
                _project(p, widths, stamped)
        for slot, kind, x, y, fx, fy in log.births:
            require(slot not in held, "Unexpected slot reuse")
            row = dict(slot=slot, birth=u, kind=kind, x=x, y=y, fx=fx, fy=fy,
                       bounce=None, first=None, last=None, submitted=0)
            held[slot] = row
            effects.append(row)
        for slot in log.bounces:
            require(held[slot]["bounce"] is None and held[slot]["kind"] == 43, "Unexpected bounce")
            held[slot]["bounce"] = u
        for slot in log.frees:
            held.pop(slot)["end"] = u
        for slot, row in held.items():
            if packed.parts(slot):
                if row["first"] is None:
                    row["first"] = u
                row["last"] = u
                row["submitted"] += 1
        require(set(held) == {s for s in SMALL if p.word(s) and p.byte(s+10) in (2,43)}, "Untraced effect")
        cues.extend((u, pc, owner, cmd) for pc, owner, cmd in log.calls)
        timeline[u] = dict(body=body, phase=p.byte(A+2), timer=p.byte(A+24),
                           hp=p.byte(A+39), flags=(p.byte(0x1E89), p.byte(0xAA1), p.byte(0xAA8)),
                           active=p.word(A), linked=p.word(BODY), peak=log.peak,
                           boundaries=log.boundaries, motion=position(p,A),
                           scroll=(p.word(0xB8),p.word(0xBA)), calls=tuple(a for a in pcs if a in
                           (0x84AF30, 0x84B31E, 0x84B378, 0x84B791, 0x84B82B, 0x84B87F,
                            0x84B39D, 0x84A37F, 0x84B3EF, 0x82F99B, 0x82F9B8, 0x84B40E)))
        if not tail and not p.word(A):
            released = u
            full = Passage(p)
            maps = tuple((a, p.word(a)) for a in log.maps)
            camera = tuple(p.word(a) for a in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E))
        if tail and not held:
            return dict(released=released, timeline=timeline, effects=effects, cues=cues, profiles=profiles,
                        maps=maps, camera=camera)
    raise ValueError("Still live at the end of the observation")


@lru_cache(maxsize=1)
def describe(image):
    _, mask, _ = _mask(image, Package())
    widths = Counter(y+88 for x, y in mask)
    return {t: _case(p, t, widths) for t, p in _setup(image).items()}


def ledger(routes):
    out = io.StringIO()
    writer = csv.writer(out, lineterminator="\n")
    writer.writerow(("lethal", "birth", "clockHex", "slotHex", "idHex", "x", "y", "fractionX", "fractionY",
                     "firstOam", "lastOam", "oamVisits", "bounce", "free", "scatterCueHex"))
    for t, route in routes.items():
        requests = {u: cmd for u, pc, owner, cmd in route["cues"] if pc == 0x84A4DA}
        for row in route["effects"]:
            u = row["birth"]
            writer.writerow((t, u, f"{(t+u)&255:02X}", f"{row['slot']:04X}", f"{row['kind']:02X}",
                             row["x"], row["y"], row["fx"], row["fy"], row["first"], row["last"],
                             row["submitted"], row["bounce"], row["end"],
                             f"{requests[u]:02X}" if row["kind"] == 2 and u in requests else None))
    return out.getvalue()


def check_host():
    def source(path):
        return subprocess.check_output(["git", "show", f"{ENGINE}:{path}.cs"], cwd=asm.ROOT, text=True)

    actor = source(ROOT + ACTOR)
    control = source("XSharpShared/Engine/Enemies/X1/ThunderSlimerControl")
    require("Control.Phase != SlimerPhase.Dying || (clock & 1) == 0" in actor
            and "Control.Exploding && (clock & 3) == 0" in actor
            and "RandomByte() % 64 - 32, RandomByte() % 64 - 32" in actor
            and "Control.Phase != SlimerPhase.Dying && Engine.CurrentGame" in actor
            and "CreateExplosionEffect((3320, 912 + i * 16), ExplosionEffectSound.NONE)" in actor
            and "Phase == SlimerPhase.Dying && deathStep < 3" in control
            and "sound = 0x21; deathStep = 1; Timer = 15;" in control
            and "deathStep = 3; Timer = 239;" in control, "Unexpected host branch")


def _sites(image):
    for pc, m, x, note in (
        (0x84AF30, 8, 8, "Negative result arms mode 4 and the next instruction clears the phase."),
        (0x84B31E, 8, 8, "Submit $21 once before growing the shell."),
        (0x84B341, 16, 16, "Move ten bytes of the indirect list into staging."),
        (0x84B350, 8, 8, "Carry clear skips the growth increment on even clocks."),
        (0x84B845, 16, 16, "Write one vertical scroll word above the center."),
        (0x84B866, 16, 16, "Write the complementary span below the center."),
        (0x84B889, 16, 16, "Set VOFS to minus the line number for one residue modulo eight."),
        (0x82F99B, 8, 16, "Change the linked body to held state before this visit's submission."),
        (0x82F9D3, 8, 16, "Skip the held submission when the clock low bit was clear."),
        (0x84A4DA, 8, 8, "Post the random command before drawing the two offsets."),
        (0x84B7D9, 16, 16, "Give the fragment one bounce at integer Y 952."),
        (0x83F9BF, 16, 8, "Clamp integer Y before clearing the threshold."),
        (0x84B39D, 8, 8, "Apply exit map program 3 before the three fixed requests."),
        (0x84B3EF, 16, 8, "Release the controller before the same update's small sweep."),
    ):
        item = asm.decode(image, pc, m, x)
        yield (f"| {asm.label(pc)} | {asm.offset(pc):06X} | {m}/{x} | "
               f"{item.mnemonic} {item.operand} | {note} |")


def _span(effects, field):
    values = [field(row) for row in effects]
    return f"{min(values)}–{max(values)}"


def render(image, routes):
    github = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    engine = github + "/" + ROOT
    profiles, tails = [], []
    for start, route in routes.items():
        for u in (0, 1, 2, 7, 8, 27, 28, 29, 30, 33, 35, 36, 37, 38, 275):
            r = route["timeline"][u]
            sample = route["profiles"][u]
            values = " | ".join(str(v) for v in sample) if sample else "— | — | —"
            profiles.append(f"| {start} | {u} | {r['phase']} | {r['timer']} | {r['body']} | {values} |")
        for kind in (2, 43):
            effects = [r for r in route["effects"] if r["kind"] == kind]
            life = _span(effects, lambda e: e["end"]-e["birth"])
            visible = _span(effects, lambda e: e["submitted"])
            tails.append(f"| {start} | `${kind:02X}` | {len(effects)} | {life} | {visible} | "
                         f"{sum(e['bounce'] is not None for e in effects)} | "
                         f"{max(e['last'] for e in effects)} | {max(e['end'] for e in effects)} |")
    return f"""# B320. Thunder Slimer's shell, body and debris after a lethal hit

**The three retire at different times.** On the powered t198 control
the held BG2 shell has no opaque samples from u36. The linked body
still submits on odd clocks through u275. The room opens on u276.
Moving fragments can still occupy their own slots after release.

This follows [the active shell](b318-slimer-shell.md) and the
[effect request study](../native-code/x1/x1-shared-84b791.md) into
the ordinary small sweep, OAM writer and HDMA publisher. The
[effect table](b320-slimer-effects.csv) records every successful
`$02` and `$2B` child through its own retirement across two runs.
The input is X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.

## Lethal visit and room release

Use the [controlled stage 06 approach](../native-slimer-anchor/README.md)
with group 2 and seed `$1234`. No outgoing slime is live at the lethal
visit. Hold Right through t197 or t198. From the next update supply
one HP, one ordinary pellet at X−4 from the body and no player pass.
Preserve the old player record. The weapon moves four pixels before
collision. u0 denotes this lethal update, at stage visit 198 or 199.

- On u0 the [controller](../native-code/x1/x1-actor-03.md) takes
  the negative weapon return, writes mode 4 and clears the phase.
  The ordinary anchor has already run. The body still submits.
- On u1 the controller sets HP `$FF`, requests `$21` once and starts
  distortion. [The linked body](../native-code/x1/x1-pool-f3cf-32.md)
  at `$1928` changes to held state but still submits on that visit,
  even if the clock is even. Starting on u2 it submits on **odd**
  `$0B9C` only. The controller remains at (3200,832).
- For t198 / t199 the first double decrement runs on u29 / u30.
  The last contraction update is u36 / u37. The long wait starts
  on u37 / u38 with 239 already remaining. The regular actor keeps
  scheduling effects throughout that wait.
- At u276 / u277 the room runs map program 3, requests the drop
  and three fixed bursts at X 3320 and Y 912, 928, 944. The same
  visit clears both HDMA controls and selects mode 2. The controller
  restores limits (2816,5376,768,768) and releases before the small sweep. The linked body then sees zero HP
  and frees itself. No last body submission occurs on that update.

## Distortion and body timing

The independent publisher writes channel 7 with DMAP `$42`, BBAD
`$10`, table `$00:0AD2` and indirect bank `$7F`. Two `$F0`
counts select 112 words each from `$D000` and `$D0E0`. The next
single-word request at `$D1C0` is outside the 224 tested rows.

For line i, use source row `(i + VOFS[i]) & 255` in the held pair.
Horizontal scroll remains −56. Count nonzero BG2 indices before OBJ,
foreground, blending and windows. The columns show the number of
distinct source rows, the number of output lines with ink and the
total opaque samples. The body column counts accepted OAM entries.
The first even update enables the channel before filling its words.
Previous RAM contents there remain unknown.

| Lethal t | u | +02 | +18 | Body | Source rows | Lines with ink | BG2 samples |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(profiles)}

The early loop samples fewer source rows across an increasing number
of output lines. During contraction, each call replaces 28 words spaced
eight lines apart. Their offsets become `−i`, selecting transparent
row zero. After eight visits this holds for the entire output, even
though the channel stays active. A blank shell is therefore compatible
with an allocated body and continuing effects.

## Effect lifetimes and requests

| Lethal t | ID | Births | Allocated visits | Visits with OAM | Bounces | Last OAM u | Last release u |
| ---: | --- | ---: | --- | --- | ---: | ---: | ---: |
{chr(10).join(tails)}

Each run has 35 scattered `$02` effects and three at the exit.
The scatter path posts `$93`, `$94`, `$95`, `$96` respectively
7, 8, 9 and 11 times, before trying for a slot. The secondary path
admits 69 `$2B` fragments. Each crosses Y 952 once, clamps its
integer position and bounces. Peak occupancy at the small sweep is
29 of 31 slots. No artificial vacancy or saturation is required.

The CSV uses absolute t for the lethal marker and relative u for all
other visit columns, except the eight-bit clock in hex. X and Y are
integer world coordinates at the start of the small sweep. Fractions
are retained low bytes. Blank cells denote absent operations. A slot
can be reused. Identify an effect by lethal marker, birth and slot.
The first and last OAM visits count accepted pieces before line limits.
`free` is exclusive for lifetime calculations. For instance, t198
admits both kinds on u2. The `$02` at `$1968` submits u2–23 and
frees on u24. The `$2B` at `$1988` first submits on u4, bounces on
u50, last submits on u56 and frees on u87.

## Host checks at 79557df3a

The [countdowns]({github}/XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs#L235-L248)
and [fixed exit requests]({engine}{ACTOR}.cs#L88-L105) agree at the
level of the controller steps and integer coordinates. Compare the
following separately.

- [Dying visibility]({engine}{ACTOR}.cs#L131-L146) uses even clocks,
  opposite to the held-body test after u1 when clocks are aligned.
- [Exploding]({github}/XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs#L30-L38)
  excludes the long wait. The actor tests the low two clock bits and
  requests one [generic explosion]({engine}Entities/Effects/ExplosionEffect.cs#L37-L51)
  with two random offsets and sound NONE. The native burst and fragment
  paths use different periods, draws, lifetimes and submission gates.
- [Anchor publication]({engine}{ACTOR}.cs#L160-L163) stops during
  defeat. Test the held BG2 displacement independently of that anchor.
  Check a mid-wait frame as well as the final map change.

## Reproduction and limits

Run `python -B tools/parity/native_x1_slimer_collapse.py --write --check-host`
to regenerate both files. Omit `--write` to compare or `--check-host`
on a branch without the pinned Git object. The [tool](../../../tools/parity/native_x1_slimer_collapse.py)
and [tests](../../../tools/parity/test_x1_slimer_collapse.py) require
the approved private X1 image.

Each successful `$02` request stops before `$84:A46D`. The separate
[activation suffix](../../../tools/parity/test_x1_cave_path.py) starts at
`$84:A484` and forbids reads of the omitted counter. After room release
the independent small sweep keeps the last camera and advances the
clock until the last tracked slot frees. A separate ordinary continuation moves
camera X from 3072 to 3070 on its first update while the tracked slot
bytes still agree. By the twentieth update an occupied slot in the
fixed-camera continuation is free with ordinary camera motion. The CSV
therefore bounds lifetimes only for the stationary camera.
Command calls are observations at the CPU interface. No device reply,
audio playback, complete picture, movie parity, live host run or
behavior in the other games is inferred.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
{chr(10).join(_sites(image))}
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    options = parser.parse_args()
    image = asm.load_game("X1")
    if options.check_host:
        check_host()
    routes = describe(image)
    for file, output in ((DEST, render(image, routes)), (LEDGER, ledger(routes))):
        if options.write:
            file.write_text(output, encoding="utf-8", newline="\n")
        require(file.read_text(encoding="utf-8") == output, f"Regenerate {file.name}")


if __name__ == "__main__":
    main()
