"""B195. X3 Kaiser Sigma's redirected projectile on a recorded combat clock."""
import argparse
from copy import deepcopy
from dataclasses import dataclass
from pathlib import Path

import annotated_routines as asm
import linux_x3_kaiser_display as display
import linux_x3_kaiser_live as live
from linux_movie_audit import digest, require
import native_x3_kaiser_wall as wall
from native_x3_object_order import match
from test_x3_sigma_priority import rebuild

DEST = display.DEST.with_name("b195-kaiser-redirect.md")
HERO, BODY, WEAPON, SHOT = 0x09D8, live.BODY, wall.BUSTER, 0x1358
ROOT = 6398
CHECKS = ((0x09DA, 2), (0x09DD, 2), (0x09E0, 2), (0x09E9, 1), (0x09F4, 2),
          (0x0A2F, 2), (0x09CC, 1), (0x09D6, 2), (BODY+5, 2), (BODY+8, 2))


def prepare(scene):
    """Restore captured fields to a private CPU fixture, then repeat the unrecorded release request."""
    cpu = wall.start(scene.image)
    require((cpu.byte(0x0D0D), cpu.word(0x1318), cpu.byte(0x1322)) == (128, 65, 45),
            "Missing part 4 feedback or window reservation")
    for address in range(0x0D18, BODY):
        cpu.put(address, 0)
    low = scene.state(ROOT)[0]
    for address, size in live.RANGES:
        if address < 0x2000:
            for offset in range(size):
                cpu.put(address+offset, live.read(low, address+offset))
    require((cpu.byte(0x09CB), cpu.byte(0x09CC), cpu.word(0x09D6), cpu.word(0x09DA),
             cpu.byte(0x09FF), cpu.byte(BODY+39)) == (91, 162, 12724, 0x0866, 3, 32),
            "Different combat clocks, action or HP")
    # Outside the compact capture. Set the base capacity and execute the
    # standard priority merge and the ordinary pose-base initialization.
    cpu.put(0x1FD2, 16)
    require(rebuild(cpu) == (2, 32, 98), "Unexpected stage or facing")
    cpu.run(0x0480F3, stop=(0x0480F7,))
    require(cpu.byte(0x0A47) == 0x50, "Unexpected default pose bias")
    cpu.d = BODY
    cpu.run(0x04D169, limit=1024)
    require(cpu.byte(0x0A7B) == 128, "Missing pending release")
    return cpu


class Observe:
    """Inspect only. The CPU executes the whole room pass through the common return."""
    def __init__(self, cpu):
        self.cpu = cpu
        self.launch = []
        self.redirect = []
        self.vectors = []
        self.hurt = []
        self.checks = []
        self.responses = []

    def __contains__(self, pc):
        p = self.cpu
        if pc == 0x059F29:
            require((p.d, p.word(p.x+10), p.word(p.x+56)) == (BODY, 0x062C, BODY),
                    "Different projectile or backlink")
            self.launch.append((self.t, p.byte(0x09CC), p.x, p.a & 255, p.m, p.ix))
        elif pc == 0x04E90C and p.d == SHOT:
            require((p.m, p.ix, p.db) == (8, 8, 6), "Unexpected redirect widths")
            self.redirect.append((self.t, p.word(SHOT+5), p.word(SHOT+8), p.word(HERO+5),
                                  p.word(HERO+8), p.byte(SHOT+43), p.byte(SHOT+61)))
        elif pc == 0x04E91F and p.d == SHOT:
            require((p.m, p.ix, p.db) == (16, 8, 6), "Unexpected vector widths")
            self.vectors.append((p.x, p.word(SHOT+26), p.word(SHOT+28)))
            require(p.x % 4 == 0 and p.word(0x06E18E+p.x) == p.word(SHOT+26)
                    and p.word(0x06E190+p.x) == p.word(SHOT+28), "Different redirect table")
        elif pc == 0x04CE04 and p.x == HERO:
            require((p.m, p.ix, p.db) == (8, 16, 6), "Unexpected damage widths")
            self.hurt.append((self.t, p.d, p.word(p.d+10), p.word(p.d+32), p.word(p.d+5),
                              p.word(p.d+8), p.word(HERO+5), p.word(HERO+8),
                              p.byte(0), p.a & 255, p.p))
        elif pc == 0x04CBAE and p.d in display.KAISER and p.x == WEAPON:
            dx, dy = wall.gaps(wall.box(p, p.d), wall.box(p, p.x))
            carry = bool(p.p & 1)
            require((p.m, p.ix, p.db, p.word(WEAPON+32)) == (8, 16, 6, 0xB867)
                    and carry == (dx <= 0 and dy <= 0), "Unexpected contact width, descriptor or carry")
            self.checks.append(wall.Check(self.t, p.d, p.word(p.x+5), p.word(p.x+8),
                                          p.word(p.d+32), dx, dy, carry))
        elif pc == 0x04CF0E and p.d in display.KAISER and p.x == WEAPON:
            require((p.m, p.ix, p.db) == (8, 16, 6), "Unexpected response widths")
            self.responses.append((self.t, p.d, p.y, p.byte(0x06E4A5+p.y)))
        return pc == 0x009C54

    def step(self, t, advance, edge):
        self.t = t
        p = self.cpu
        buttons = wall.controls(t+advance, edge)
        wall.inputs(p, 162+t, buttons)
        p.put(0x09CB, 91+t)
        p.run(0x009C40, stop=self, limit=35000)
        return buttons


def compare_phase(scene, cpu):
    """Check both player and actor history through the first lethal contact."""
    probe = Observe(cpu)
    weapons, missiles = [], []
    commands = {c.start:c for c in scene.commands if ROOT < c.start <= ROOT+149}
    masks = dict(live.controls(scene.raw))
    for t in range(1, 150):
        n = t+ROOT
        require(probe.step(t, 49, 185) == masks[n], "Different replay input")
        if t == 96:
            shared = deepcopy(probe)
        for a, width in CHECKS:
            observed = cpu.word(a) if width == 2 else cpu.byte(a)
            require(observed == scene.field(n, a, width), f"Different {n} at {a:04X}")
        low = scene.state(n)[0]
        differences = {a:(cpu.byte(a), live.read(low, a)) for a in range(HERO, 0x0A40)
                       if cpu.byte(a) != live.read(low, a)}
        require(differences == ({} if t < 149 else {0x09FF:(128, 0), 0x0A0F:(128, 0), 0x0A11:(128, 0)}),
                f"Unexpected player differences at {n}")
        for a in commands[n].actors:
            if a.owner in (SHOT, WEAPON):
                origin = cpu.word(a.owner+5), cpu.word(a.owner+8)
                require((a.x, a.y) == origin, f"Different submitted coordinates at {n}")
                (weapons if a.owner == WEAPON else missiles).append(t)
    require(0x04CE17 in cpu.trace and (cpu.byte(SHOT+1), cpu.byte(0x0A7B)) == (4, 0x8C),
            "Unexpected removal or player request")
    return probe, shared, weapons, missiles


def advance_until(base, shift, edge, end):
    """Continue a copy. Keep the launch and pre-redirect observations in every branch."""
    probe = deepcopy(base)
    for t in range(probe.t+1, end+1):
        probe.step(t, shift, edge)
        if probe.hurt or probe.responses:
            break
    return probe


def evidence(base):
    """Reuse the separately verified display captures. No PNG is needed here."""
    for mode in live.MODES:
        folder = live.private(live.private(base)/mode)
        for name, expected in display.PRODUCTS.items():
            require(digest(folder/name) == expected, f"Different {name} for {mode}")
    folder = live.private(base/live.MODES[0])
    raw, visits, _, _ = live.receipt(folder, live.MODES[0])
    return display.Scene(folder, raw, visits, asm.load_game("X3"))


def late_missile(scene):
    """Trace OAM using the last complete command, including player death."""
    rows = []
    for n in range(6547, 6582):
        command, dma = scene.active(n)
        delta = n - 6547
        action = 0x0206 if not delta else 0x020C if delta <= 30 else 0x040C
        require((scene.field(n, 0x00D2), scene.field(n, 0x00D6), scene.field(n, 0x09CC),
                 scene.field(n, 0x09DA, 2), scene.field(n, 0x09FF)) ==
                (6, 240-delta, 55+2*delta, action, 0), f"Death clock mismatch at {n}")
        named = {j: a for j, a in enumerate(command.actors) if a.owner == SHOT}
        slots = tuple(i.entry.slot for i in command.project(scene.image) if i.record in named)
        require(match(scene.image, command, scene.state(n)[1]), f"Different OAM at {n}")
        require(len(named) == len(slots) <= 1, "Unexpected active missile size")
        if named:
            j, a = next(iter(named.items()))
            require(command.kinds[j] == 0x062C and (a.x, a.y) ==
                    ((1818, 2610) if n == 6547 else (1819, 2612)), f"Different missile at {n}")
        rows.append((n, command.start, dma, slots))
    return rows


@dataclass(frozen=True)
class Window:
    release: int
    check: wall.Check
    receiver: int
    response: tuple
    hp: int
    weapon: int


def boundary(base, release):
    """Fork on t=179. Move only the Y release and keep the B and direction edges fixed."""
    require(type(release) is int and 179 <= release <= 189, "Expected release in the local window")
    check = advance_until(base, 20, release+20, release+14)
    p = check.cpu
    accepted = [c for c in check.checks if c.carry]
    require(len(accepted) <= 1 and [(c.visit, c.owner) for c in accepted] ==
            [r[:2] for r in check.responses] and not check.hurt, "Unexpected simultaneous contacts")
    if accepted:
        hit, = accepted
        if hit.owner == BODY:
            require((hit.hitbox, check.responses[0][2:]) == (0xEDA8, (0x04BD, 2))
                    and 0x04CF44 in p.trace and 0x04CF5C not in p.trace,
                    "Expected body damage while the boss still has 32 HP")
        else:
            require((hit.owner, hit.hitbox, check.responses[0][2:]) == (live.PARTS[2], 0xEA3D, (0x01C5, 128))
                    and 0x04CFEC in p.trace, "Expected part 2 reflection")
    else:
        hit = next(c for c in check.checks if c.visit == release+5 and c.owner == BODY)
    return Window(release, hit, hit.owner if accepted else 0, tuple(check.responses),
                  p.byte(BODY+39), p.byte(WEAPON+1))


def measure(scene):
    early, shared, weapons, missiles = compare_phase(scene, prepare(scene))
    require(weapons == list(range(137, 150)) and missiles == list(range(96, 150)),
            "Different submission windows")
    require(early.responses == [(137, live.PARTS[2], 0x01C5, 128)]
            and [c for c in early.checks if c.carry] ==
            [wall.Check(137, live.PARTS[2], 1851, 2633, 0xEA3D, -16, -24, True)], "Different first receiver")
    aligned = advance_until(shared, 0, 185, 174)
    advanced = advance_until(shared, 20, 209, 178)
    require(not aligned.responses and not advanced.hurt and not advanced.responses,
            "Unexpected early contacts")
    options = [boundary(advanced, t) for t in range(179, 190)]
    require([o.receiver for o in options] == [0, *[BODY]*9, live.PARTS[2]], "Review the local window")
    require(early.hurt == [(149, SHOT, 0x062C, 0xF115, 1819, 2612, 1829, 2628, 8, 251, 160)]
            and aligned.hurt == [(174, SHOT, 0x062C, 0xF115, 1812, 2663, 1814, 2682, 8, 251, 160)],
            "Unexpected missile contact")
    vectors = []
    for case, coords in zip((early, aligned, advanced), ((1824, 2652), (1814, 2735), (1813, 2702)), strict=True):
        require(case.launch == [(94, 0, SHOT, 1, 8, 16)]
                and case.redirect == [(134, 1812, 2583, *coords, 2, 0)], "Unexpected periodic shot")
        vector, = case.vectors
        vectors.append(vector)
    return vectors, options, late_missile(scene)


# The exact instruction boundaries below distinguish the two unrelated
# contacts. Keep text and offsets tied to the selected private image.
SITES = (
    (0x059F10, 8, 8, "Read the actor clock after this visit's increment."),
    (0x059F13, 8, 8, "Require a zero low seven bits before trying the pool."),
    (0x059F19, 8, 16, "After REP #$10, ask for a free 64-byte record."),
    (0x059F29, 8, 16, "Copy launch index 1 to $1358+$37 on success."),
    (0x04E8FA, 8, 8, "Move before redirecting. D=$1358."),
    (0x04E902, 8, 8, "Only while +$3D is nonzero. Terrain sets +$2B to 2."),
    (0x04E90A, 8, 8, "Consume the one redirect."),
    (0x04E90C, 8, 8, "Aim at the player once. Multiply this angle by four."),
    (0x04E915, 16, 8, "Read the X velocity from DBR=$06. Y follows two bytes later."),
    (0x04CF0E, 8, 16, "D=receiver. X=$10D8. Read response at $06:E4A5+Y."),
    (0x04CF19, 8, 16, "Negative $80 selects X=0, target $04:CFEC."),
    (0x04CE01, 8, 16, "Separate hit. D=$1358, X=$09D8. Subtract eight from three."),
    (0x04CE04, 8, 16, "Briefly store $FB with N set, C clear."),
    (0x04CE17, 8, 16, "Negative or zero result clamps to zero."),
    (0x04CE1C, 8, 16, "Post $8C for the next player pass."),
    (0x04CE26, 8, 16, "Mark HP with $80 before the stage tail."),
    (0x009CE2, 8, 8, "Extra clock tick during the death wait."),
    (0x00D970, 8, 8, "Ordinary actor tick still runs on these visits."),
)


def listing(image):
    rows = ["; Bus       File    A  X   Instruction"]
    for pc, m, x, note in SITES:
        item = asm.decode(image, pc, m, x)
        code = f"{item.mnemonic} {item.operand}".strip()
        rows.append(f"${asm.label(pc)}  ${asm.offset(pc):06X} {m:2} {x:2}   {code:17} ; {note}")
    return "\n".join(rows)


def render(image, vectors, options, late):
    redirects = []
    for i, (index, vx, vy) in enumerate(vectors):
        scenario, jump, release, player, outcome = (
            ("Original display control", 97, 136, "1824,2652", "Reflect at 137, lose X at 149"),
            ("Reset the pad clock", 146, 185, "1814,2735", "Lose X at 174 before release"),
            ("Move 20 visits earlier", 126, 185, "1813,2702", "Damage the body at 190"),
        )[i]
        redirects.append(f"| {scenario} | {jump} | {release} | {player} | `${0xE18E+index:04X}` | "
                         f"`{vx:04X},{vy:04X}` | {outcome} |")
    window = []
    for s in options:
        c = s.check
        receiver = {BODY:"Body", live.PARTS[2]:"Part 2", 0:"Miss"}[s.receiver]
        window.append(f"| {s.release} | {c.visit} | {c.x},{c.y} | {c.dx},{c.dy} | {receiver} | "
                      f"`{s.hp:02X}` | `{s.weapon:02X}` |")
    require([row[0] for row in late if row[3]] == list(range(6547, 6579))
            and late[1] == (6548, 6547, 6548, (43,)), "Different physical retention window")
    return f"""# B195 · Kaiser Sigma's periodic shot changes the wall route

On the [first displayed fight](b195-kaiser-display.md), Kaiser still has
32 HP when X dies. **The returning missile kills X.** Part 2 reflects
the charge twelve updates earlier. Correcting the 49 held displays
alone would let the missile hit X *before* the intended release.
In the room CPU test, moving the directions and jumps 20 visits
earlier and keeping the same Y release reaches the body for two HP.

## Separate clocks and contacts

`t=1` is the first resumed player update at display 6399. In the
recorded branch through death, `n=6398+t`. The logic byte was 162 on
6398. It reaches zero at t94, when `$05:9F10` allocates `$1358`.
The record is `$2C/06`, launch index 1, parent `$0D58`. The first
submission is t96. The projectile travels left at two pixels per
update to (1812,2583) and consumes its one redirect at t134. The
angle sees the player **at the terrain contact**. Each later position
uses the selected signed 8.8 vector, with negative VY moving down.
See the
[producer, subtype and pointer tables](../native-code/x3/x3-pool-f8d8-2c.md).

| Case | First B | Planned Y up | X at t134 | Vector in bank $06 | VX,VY | Result |
| --- | ---: | ---: | --- | --- | --- | --- |
{chr(10).join(redirects)}

The latter two rows select the same vertical vector. X changes
position relative to the missile without changing its path. The
first row is checked against the original display capture. The
other rows vary the pad in the CPU replay. Visit numbers there make
no claim about how many video frames the emulator needs.

* On t137 (6535), the Buster at (1851,2633) meets linked `$0E18`
  before a body hit. Carry is set with gaps −16,−24. The row at
  `$06:E4A5+$01C5` yields `$80`. The negative path reflects.
* On t149 (6547), the hostile shot at (1819,2612) uses descriptor
  `$06:F115` against X at (1829,2628). On the second route the
  corresponding contact is t174 at (1812,2663) against (1814,2682).
  In both cases `P=$A0` at `$04:CE04` and HP is clamped before
  posting the player action. No HP reduction was injected into X.
* On the third route t190 reaches `$0D58`. Its row at
  `$06:E4A5+$04BD` yields 2. Subtraction at `$04:CF44` leaves
  `$9E` in +$27, or 30 HP with bit 7 set. The lethal branch
  `$04:CF5C` does not execute in this full-health CPU control.

### Only the release changes

Hold Y from t1. On the third route hold Left through t151, Right
t156–166 and B t126–145 and t150–181. Fork after t178. The table
uses the first accepted receiver or the body check five visits
after release on a miss. Zero is inclusive. The Buster hitbox is
`$06:B867`. The body and link use `$06:EDA8` and `$06:EA3D`.
The last two columns are raw `$0D7F` and `$10D9`. This local
scan does not exclude other windows outside t179–189.

| Release | Check | Shot X,Y | Gaps | First receiver | HP | Weapon state |
| ---: | ---: | --- | --- | --- | --- | --- |
{chr(10).join(window)}

### Selected instructions on the two independent hit paths

File offsets assume the headerless X3 USA image. Widths are bits.
Rows are selected sites, including nonconsecutive branches.

```asm
{listing(image)}
```

## Submission survives the hit

At the CPU stop `$00:9C54` the shot already requests state 4 and
player HP is `$80`. The recorded end of display 6547 has raw HP
zero and stage `$D2=6`, `$D6=$F0`. From 6548 through 6577 player
action `$020C` waits. Each visit decrements `$D6` once but increments
`$09CC` twice, once in [the death wait](../native-code/x3/x3-life-cycle.md)
and again in the dispatcher. Action `$040C` appears on 6578.

The command from 6547 reaches physical OAM slot 43 on 6548. The
same shot coordinate persists in commands through 6577. The last
corresponding transfer is 6578 and the first without that shot
is 6579. All 35 physical OAM states on 6547–6581 match their
completed lists. This establishes submission, independent of
whether other objects or a background cover a given pixel.

In XSharp `8a7af9301`, `DopplerSigmaFight.cs` passes the logic
counter to `Controllers/DopplerSigmaBattle.cs`. The periodic gate,
one terrain redirect and eight damage are present in
`DopplerSigmaShot.cs` and the controller. The managed shot calls
`Kill()` on a health decrease. Check the last rendered command
through player death as well as t94, t134 and the first receiver.
The `Kill()` call alone cannot date that last submission. No managed
playback or parity conclusion follows here. X1 and X2 do not use
this Kaiser room.

## Scope and regeneration

The private [opening pair](b195-kaiser-display.md) fixes the input,
room data, clocks and submissions. Both sets of five recorded file
hashes are verified. The CPU starts from the compact low-memory
ranges at display 6398 plus stage 13 collision data. The fields
outside those ranges include the assumed ordinary 16 HP capacity,
positive part feedback, the window reservation at `$1318`,
the standard pose base `$50`, stage priority, facing and pending
release request `$04:D169`. These are supplied or reconstructed.
The camera stays fixed. No emulator state is restored.

The 104 player bytes `$09D8–0A3F` agree across 148 updates,
including position, action, pose and charge. At t149 only
`$09FF`, `$0A0F` and `$0A11` differ. Each is `$80` at the CPU
stop and zero after the full display. The death entry clears
words at `$0A0E`, `$0A10` and `$0A12` on `$00:9C6F–78`.
The checks also cover the
logic byte, RNG, both boss coordinates, 54 missile and 13 Buster
submission positions through t149. Subsequent death timing comes
from the emulator log. Other WRAM ranges remain untested.

Run `python -B tools/parity/native_x3_kaiser_redirect.py --base PRIVATE`
using the opening pair directory and `XSHARP_TEST_ROM_X3`
(SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`).
Add `--write` to regenerate. Set `XSHARP_TEST_KAISER_LIVE` to
that same directory for the private test cases.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    scene = evidence(args.base)
    report = render(scene.image, *measure(scene))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    elif report != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Kaiser redirect report is stale")
    print("Verified three wall approaches and eleven charge releases")


if __name__ == "__main__":
    main()
