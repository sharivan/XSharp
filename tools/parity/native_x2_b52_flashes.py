"""B52. Interleave X2 USA stage defeats, the small pool and slot $20.

Only numeric observations leave the process. All tile and OBJ data stay local.
"""

import argparse
from collections import Counter
import json
import re
import subprocess
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
import native_obj_order as obj
from native_defeat_ink import ROWS, common_page, changed_indices
from native_probe import Probe, M, X
from native_sprite_assemblies import parts
from native_x2_moth_parts import Allocation, game
from native_x3_object_pixels import opaque_points
from test_x2_boss_victory import BODIES, body_visit, receiver
from test_x2_slidame_contact import fork, Watch

DEST = asm.ROOT / "docs/parity/cloud-reviews/b52-x2-flashes"
HOST = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
NAMES = ("Morph Moth", "Wire Sponge", "Bubble Crab", "Flame Stag",
         "Magna Centipede", "Crystal Snail", "Overdrive Ostrich", "Wheel Gator")
BURST, SMOKE = 0x0502, 0x8009
WHITE = frozenset((162, 163, 172, 173, 182, 183))
WINDOW = range(154, 186)
# First burst and immediate neighbors outside the window use the same checks.
TESTED = frozenset((1, 153, *WINDOW, 186))
VALID = bytes(0xD000) + bytes([1])*4096 + bytes(0x2000)


class PaletteTask(Probe):
    """The worker has a separate stack and register file but shares actor WRAM."""

    def __init__(self, actor):
        super().__init__(actor.image, db=6)
        self._ram = actor._ram
        self.frames = []

    def _call_stack(self):
        return self.frames

    def admit(self):
        self.x = 0x20
        self.run(0x810A, stop={0x8118}, limit=70000)
        require(self.pc == 0x8118 and self.frames, "Task did not suspend in the flash window")


def colors(p, address):
    return tuple(p.word(address+2*i) for i in range(16))


def host_palette(image):
    """Optional check of the pinned engine constants, independent of the working tree."""
    path = "XSharp/Engine/Graphics/X2DefeatPalette.cs"
    text = subprocess.check_output(["git", "show", f"{HOST}:{path}"], cwd=asm.ROOT, text=True)
    words = text.split("ReadOnlySpan<ushort> words = [", 1)[1].split("]", 1)[0]
    values = tuple(int(v, 16) for v in re.findall(r"0x[0-9A-F]{4}", words))
    require(values == colors(Probe(image, db=6), ROWS["X2"][1])[1:], "Host OBJ2 row changed")


def packets(p, ready):
    """Keep every submitted actor when assigning OAM numbers, including the boss."""
    q = fork(ready)
    q._ram = p._ram.copy()
    slots = []
    q.trace = Watch(lambda pc: slots.append(q.x) if pc == 0xD42A else None)
    q.run(0xD25A, stop={0xD29D}, limit=18000)
    require(q.pc == 0xD29D and q.byte(0x6626) == 16 and q.byte(0x6620) == len(slots),
            "Different command header")
    actors = []
    kinds = {}
    for i, slot in enumerate(slots):
        group, pose = q.byte(slot+22), q.byte(slot+23) & 127
        selector, attr, bias = q.byte(slot+18), q.byte(slot+17), q.byte(slot+24)
        a = obj.Submission(slot, selector, q.word(slot+5), q.word(slot+8), attr, group, pose, bias)
        b = 0x6220+16*i
        require((q.word(b), q.word(b+2), q.byte(b+4), q.byte(b+5), q.byte(b+6),
                 q.word(b+7) | q.byte(b+9) << 16) == (a.x, a.y, attr & 63, bias, attr & 192,
                 obj.address("X2", p.image, a)), "Different CPU sprite command")
        actors.append(a)
        kind = q.word(slot+10)
        if not 0x1818 <= slot < 0x1D18 or kind not in (BURST, SMOKE):
            continue
        require(slot not in kinds and (selector, group, attr, bias) ==
                ((0, 8, 0x24, 0) if kind == BURST else (255, 23, 0x24, 0)),
                "Unexpected small-effect metadata")
        kinds[slot] = kind
    order = [k for k in kinds if kinds[k] == SMOKE] + [k for k in kinds if kinds[k] == BURST]
    require(order == list(kinds), "Expected smoke before bursts")
    camera = q.word(0x6621), q.word(0x6623)
    projected = obj.project("X2", p.image, actors, camera, 16)
    attempted = sum(len(list(parts("X2", p.image, obj.address("X2", p.image, a)))) for a in actors)
    device = Allocation(p.image, None)
    counts = device.measure(q, SimpleNamespace(count=len(slots), parts=attempted), slots)
    actual = obj.unpack(bytes(device.data[:544]))
    require(sum(n for _, _, n in counts) == len(projected) and
            all(a.entry == actual[a.entry.slot] for a in projected), "Unexpected CX4 projection")
    effects = [a for a in projected if a.owner in kinds]
    return actors, kinds, effects


def compare(p, ready, ordinary, active):
    actors, kinds, effects = packets(p, ready)
    points = opaque_points(effects, common_page(p.image, "X2"), VALID)
    result = Counter(bursts=list(kinds.values()).count(BURST), smoke=list(kinds.values()).count(SMOKE))
    single = None
    contest = None
    for (x, y), hits in points.items():
        front, color = hits[0]
        index = color & 15
        require(color >> 4 == 10 and front.entry.priority == 2, "Expected OBJ2 with priority two")
        burst = kinds[front.owner] == BURST
        result["burstDots" if burst else "smokeDots"] += 1
        if active[index] != ordinary[index]:
            require(burst and (ordinary[index] & 31) > (ordinary[index] >> 10 & 31) and
                    (active[index] & 31) < (active[index] >> 10 & 31), "Unexpected changed color")
            result["blue"] += 1
            if single is None:
                single = [x, y, front.owner, actors[front.record].pose, front.entry.slot, color]
        else:
            require((active[index] & 31) == active[index] >> 5 & 31 == active[index] >> 10 & 31,
                    "Unexpected non-neutral color")
        # Count a point once if at least one other actor would supply a changed index.
        # A second part of the winning actor is not a second explosion.
        for back, other in hits[1:]:
            if back.owner != front.owner and active[other & 15] != ordinary[other & 15]:
                require(kinds[back.owner] == BURST and front.entry.slot < back.entry.slot,
                        "Changed pixel behind the wrong object")
                result["burstCover" if burst else "smokeCover"] += 1
                if contest is None and color != other:
                    contest = [x, y, front.owner, actors[front.record].pose, front.entry.slot, color,
                               back.owner, actors[back.record].pose, back.entry.slot, other]
                break
    return result, single, contest


def stage_result(image, stage):
    p = receiver(image, stage)
    ready = game.cx.Ready(image)
    ordinary, active = (colors(p, a) for a in ROWS["X2"])
    # Conventional player plane, command parameter and an independent stack for slot $20.
    p.put(0x09E9, 0x62)
    p.put(0x0A7A, 0x20)
    p.put(0x56, 0x2DF, 2)
    for index, value in enumerate(ordinary):
        p.put(0x0440+2*index, value, 2)
    p.put(0x0302, 0, 2)
    task = PaletteTask(p)
    release = post = first = contest = None
    totals = {"white": Counter(), "cyan": Counter()}
    edges = []
    for tick in range(1, 400):
        # The actor sees the previous task result. Do not inject the task status table.
        body_visit(p, tick)
        if 0x2AC0AE in p.trace:
            require(release is None and 0x2AC0C9 in p.trace and 0x018011 in p.trace and
                    [a & 65535 for a, _ in p.writes if 0x440 <= a & 65535 < 0x460] ==
                    list(range(0x440, 0x460)), "Unexpected palette copy")
            release = tick
        if 0x2AC016 in p.trace:
            require(post is None and release is not None and (p.word(0x50), p.word(0x52)) ==
                    (0x0101, 0x93A8), "Unexpected palette post")
            post = tick
        require(colors(p, 0x440) == (active if release else ordinary), "Wrong row at actor boundary")
        if post is None:
            continue
        age = tick-post
        p.d = 0
        p.p |= M | X
        p.run(0xD008, limit=13000)
        task.admit()
        require(colors(p, 0x440) == active, "OBJ2 changed after task dispatch")
        if age == 0:
            require(0x93A8 in task.trace and p.word(0x54) == 0x2DA, "Unexpected worker start")
        if age not in TESTED:
            continue
        score, point, pair = compare(p, ready, ordinary, active)
        bg = p.word(0x0302)
        if age == 1:
            require(score["bursts"] == 1 and point is not None and point[3] == 5,
                    "First burst not visible in the controlled view")
            first = [tick, *point]
        elif age in WINDOW:
            white = age in WHITE
            require(bg == (0x7FFF if white else 0x7FE0) and p.byte(0x58) == 2,
                    "Unexpected task window")
            totals["white" if white else "cyan"].update(score)
            if contest is None and pair:
                contest = [age, *pair]
        if age in (153, 154, 162, 185, 186):
            edges.append([age, bg, score["blue"]])
        if age == 186:
            require(contest and first, "No distinct burst overlap or first pose")
            return dict(stage=stage, copy=release, post=post, first=first, contest=contest, edges=edges,
                        **{key: dict(value) for key, value in totals.items()})
    raise ValueError("Expected the second flash group by visit 399")


SITES = (
    (0x2AC0C7, 8, "Choose palette program $C8 when releasing the hold."),
    (0x2AC0C9, 8, "Copy 32 bytes into OBJ2 before posting the task."),
    (0x0093A8, 8, "Start worker $20 with status zero."),
    (0x009424, 8, "After status two, request three pulses."),
    (0x01E695, 8, "Burst reads the player attributes."),
    (0x01E698, 8, "Preserve the two priority bits."),
    (0x01E69A, 8, "Select OBJ2. N and Z are both clear."),
    (0x01E69E, 8, "Burst queue selector at D+$12."),
    (0x01EA44, 8, "Smoke chooses the high-bit selector."),
    (0x01EA46, 8, "Store it at D+$12."),
    (0x00D291, 16, "Pack the first three queues, including smoke then bursts."),
    (0x08804E, 16, "At $7E:204E, clear OAM rotation for upload."),
)


def study(image):
    require(changed_indices(image, "X2") == frozenset(range(2, 7)), "Unexpected effect palette delta")
    p = Probe(image, db=6)
    rows = [colors(p, pc) for pc in ROWS["X2"]]
    code = []
    for pc, x, note in SITES:
        ins = asm.decode(image, pc, 8, x)
        code.append(f"{asm.offset(pc):06X}  {asm.label(pc)}  {ins.m:2} {ins.x:2}  "
                    f"{ins.mnemonic + ' ' + ins.operand:17} {note}")
    return dict(revision=asm.REVISIONS["X2"], code=code,
                colors=[[i, rows[0][i], rows[1][i]] for i in range(2, 7)],
                stages=[stage_result(image, stage) for stage in sorted(BODIES)])


def verify(data):
    rows = data["stages"]
    require(data["revision"] == asm.REVISIONS["X2"] and
            [r["stage"] for r in rows] == list(range(1, 9)), "Incomplete stage set")
    require([i for i, _, _ in data["colors"]] == list(range(2, 7)) and
            all(0 <= a < 32768 and 0 <= b < 32768 and a & 31 > a >> 10 and b & 31 < b >> 10
                for _, a, b in data["colors"]), "Unexpected channel order")
    for r in rows:
        stage = r["stage"]
        tick, x, y, slot, pose, obj_id, color = r["first"]
        require((r["copy"], r["post"], tick) == ((62, 63, 64) if stage < 3 else
                (61, 89, 90) if stage == 4 else (61, 62, 63)), "Unexpected release or post")
        require(pose == 5 and 0 <= x < 256 and 0 <= y < 224 and 0x1818 <= slot < 0x1D18 and
                16 <= obj_id < 128 and 0xA2 <= color <= 0xA6, "Invalid opening burst")
        age, x, y, a, _, front, color, b, _, back, other = r["contest"]
        require(age in WINDOW and 0 <= x < 256 and 0 <= y < 224 and a != b and
                16 <= front < back < 128 and color != other and 0xA2 <= other <= 0xA6,
                "Unexpected overlap order")
        require([(t, word) for t, word, _ in r["edges"]] ==
                [(153, 0x7FC0), (154, 0x7FE0), (162, 0x7FFF), (185, 0x7FE0), (186, 0x7FE1)]
                and all(n > 0 for _, _, n in r["edges"]), "Unexpected flash edges")
        for key, expected in (("white", (17, 48)), ("cyan", (65, 208))):
            count = r[key]
            require((count["bursts"], count["smoke"]) == expected and
                    0 < count["blue"] < count["burstDots"] and
                    0 < count["burstCover"] < count["burstDots"] and
                    count["smokeDots"] > 0 and not count.get("smokeCover"), "Unexpected flash winners")



def render(data):
    verify(data)
    link = f"https://github.com/sharivan/XSharp/blob/{HOST}"
    engine = link + "/XSharp/Engine"
    stages = data["stages"]
    mix = Counter()
    rows = []
    for r in stages:
        white, cyan = r["white"], r["cyan"]
        both = Counter(white) + Counter(cyan)
        mix.update(both)
        t, x, y, owner, _, slot, index = r["first"]
        n = r["stage"]
        rows.append(f"| {n:02d} {NAMES[n-1]} | {r['copy']} | {r['post']} | {t} | "
                    f"({x}, {y}) · `${owner:04X}` / {slot} / `${index:02X}` | {both['burstDots']} | "
                    f"{cyan['blue']} | {white['blue']} | {both['burstCover']} | {both['smokeDots']} |")
    palette = "\n".join(f"| `${160+i:02X}` | `${a:04X}` | `${b:04X}` |"
                        for i, a, b in data["colors"])
    snail = stages[5]
    age, x, y, a, image_a, slot_a, index_a, b, image_b, slot_b, index_b = snail["contest"]
    edges = ", ".join(f"{t} / `${word:04X}` / {n}" for t, word, n in snail["edges"])
    return f"""# B52 · X2 explosions in the second flash sequence

The eight stage bosses keep the blue replacement row through **all 32
visits** from task age 154 through 185. This includes three two-visit white
pulses in the test background word. Of {mix['burstDots']:,} winning burst pixels across
these visits, {mix['blue']:,} would become warmer if OBJ2 reverted to its ordinary
row. All other winning burst pixels and all {mix['smokeDots']:,} winning smoke
pixels use unchanged grays or white. The counts resolve overlap between
the two effect types only. Other actors and BG can still mask them.

## A check for the engine

For Crystal Snail at task age {age}, sample OAM coordinate ({x}, {y}).
Burst `${a:04X}` on pose {image_a} has physical slot {slot_a} with CGRAM
index `${index_a:02X}`. It beats burst `${b:04X}` on pose {image_b},
slot {slot_b} with `${index_b:02X}`. Reversing these two selects a
different index, but neither yields orange with the defeat row.
The [OAM upload](../native-code/x2/x2-service-7e2043.md) clears rotation,
so the lowest opaque slot wins here. Both entries have priority 2.

The [host row]({engine}/Graphics/X2DefeatPalette.cs#L59-L74) at
`{HOST[:9]}` matches all 15 opaque words. The
[burst]({engine}/Entities/Effects/BossDefeatExplosion.cs#L15-L25) and
[smoke]({engine}/Entities/Effects/BossDefeatSmoke.cs#L12-L23) classes
declare OBJ2 and selectors `$00` and `$FF`. The
[insertion rule]({engine}/Entities/Sprite.cs#L155-L185) places smoke in
group 0 and bursts in group 1. Within a group,
[submission order]({engine}/Entities/Sprite.X1ObjectOrder.cs#L37-L57)
can depend on assigned slots. Check those addresses in the live room.

There is an earlier difference in **when the row becomes available**.
The ROM copies the row at hold release. In the host, a standard X2
[owner]({engine}/HighwayLighting.cs#L207-L230) must be exploding and its
[palette tick]({engine}/Entities/Enemies/Bosses/Boss.cs#L435-L438)
is the explosion counter minus one. The
[override]({engine}/HighwayLighting.cs#L265-L303) requires a nonnegative
tick, a non-null source and original object palette 2. For airborne
[Flame Stag]({link}/XSharp.Bosses.X2/Controllers/FlameStagControl.cs#L658-L695),
requesting the explosion also waits for landing. This gives a concrete
interval to inspect for **existing** OBJ2 actors. The first observed
defeat burst in every fixture comes one visit after the post, so the early
difference alone does not explain orange during cyan. At the reported
frame, check the winning effect ID, source, owner and selected word before
changing the asset. No Windows render, same-queue host allocation or
screenshot match was measured.

## Measurements

Visits start at 1 after lethal contact. Posting worker `$20` defines task age 0. First
gives the first burst visit. The adjacent sample gives one changed
point on pose 5 as (x, y), WRAM owner, OAM slot and CGRAM index.
All other counts sum screen coordinates per visit across ages 154–185.
Burst and smoke count opaque winners. Cyan and white count the subset of
burst winners with changed indices at the corresponding background color.
Covered counts points where a burst hides a changed index from at least
one other burst. This can include points whose winner is also blue.

| Stage | Copy | Post | First | Opening sample | Burst | Cyan | White | Covered | Smoke |
|---|---:|---:|---:|---|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

Each boss submitted 65 bursts and 208 smoke records over the 26 cyan
visits, plus 17 bursts and 48 smoke records over the six white visits.
Count a persisting actor once per submission. Across all eight scenes
{mix['burstCover']:,} points have a burst in front of another burst's
changed index. No smoke winner covers such an index in this window.
[Numeric results](b52-x2-flashes.json) include both classes, five
boundary samples and one contested coordinate per boss. In `contest`
the fields are age, x, y, then two groups of owner address, pose,
physical slot and CGRAM index. The winning group comes first.

The black test word at `$0302` reaches cyan at age 154 and starts
adding red at 186. White pulses occupy 162–163, 172–173 and 182–183.
For Crystal Snail the samples as age / background word / blue winners
are {edges}. These are palette buffer values before display.

## Native path

X2 USA, SHA-1 `{data["revision"]}`. Selected instructions show
headerless ROM offset, SNES bus PC, accumulator and index widths in
bits, and the role of the instruction. The direct page is the effect
record at initialization and zero on worker entry, DBR `$06`,
decimal clear. The last row is the ROM source of a WRAM routine.

```text
{chr(10).join(data["code"])}
```

The [hold release](../native-code/x2/x2-shared-2ac082.md) writes every
byte of `$0440–045F`. The [worker](../native-code/x2/x2-shared-0093a8.md)
and [pulse helper](../native-code/x2/x2-shared-0095fa.md) operate on
`$0300–03FF` and `$0480–04FF`. OBJ2 lies in the gap.
These are the changed BGR555 words, from `$05:B220` (file `$02B220`)
and `$05:B9A0` (file `$02B9A0`). In each case the low red component
starts above the high blue component and ends below it.

| CGRAM | Ordinary | Defeat |
|---|---|---|
{palette}

The [isolated pose study](b52-effect-indices.md) covers X2 and X3.
[X3 Sigma](x3-b52-sigma-flashes.md) has its own admissions and timing.
This experiment covers X2 stage bosses only. X1 was outside its scope.

## Reproduction and limits

- Use [the contact fixture](../../../tools/parity/test_x2_boss_victory.py)
  with 1 HP, the default shot, adult Morph Moth, Flame Stag at Y=560,
  a grounded player, `$09E9 = $62`, `$0A7A = $20` and a fixed camera.
  Seed the worker stack pointer at `$0056` with `$02DF`, OBJ2 with
  the ordinary row, and `$0302` with black.
  Clear the previous queues, admit the body through `$00:D211`, then
  from the post onward run the small pool at `$00:D008` and slot `$20`
  through `$00:810A` with a separate stack sharing WRAM. Resume on
  each visit through task age 186. Read status from `$0058`.
- At age 1 and 153–186, run the [packer](../native-code/x2/x2-service-00d25a.md)
  and CX4 on a copy of the state. Verify the physical records against
  an independent projection starting at OAM slot 16. Keep all submitted
  actors for numbering. Resolve opaque pixels only for small records
  `$1818–1D17` with ID/variant `$02/$05` and `$09/$80` at +10/+11
  decimal. They use groups `$08` and `$17` with attribute `$24`.
  Rebuild common resource 10 privately, reject missing tiles and
  check scanline limits for this effect subset.
- This controlled schedule omits other room actors, full scanline
  contention, live VRAM transfers, BG selection, color math and stalls.
  Counts are aggregate observations. No graphics or state files are saved.

Set `XSHARP_TEST_ROM_X2` to the private unheadered revision.
The optional `--check-host` also reads the pinned Git object and
checks its opaque words. Omit `--write` for a fresh comparison.

```sh
python -B tools/parity/native_x2_b52_flashes.py --write --check-host
python -B tools/parity/test_x2_b52_flashes.py -v
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    if args.check_host:
        host_palette(image)
    data = study(image)
    for ext, value in ((".md", render(data)), (".json", json.dumps(data, indent=2, sort_keys=True)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(value, encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8") == value, f"Regenerate {path.name}")
    print(f"B52 X2: {len(data['stages'])} bosses, {len(TESTED)*len(data['stages'])} CX4 checks")


if __name__ == "__main__":
    main()
