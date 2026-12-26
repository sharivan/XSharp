"""Execute the original X3 menu trajectory through page 02 distance and normalization commands."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from math import isqrt

import annotated_routines as asm
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_segments import data_rom, signed


DEST = asm.ROOT/"docs/parity/native-cx4-preview"
D = 0x0D98


class SquareRoot:
    """Only the mathematical term requested by these two entries, with no firmware dependency."""

    def __init__(self):
        self.requests = Counter()

    def __getitem__(self, index):
        if not 0x101 <= index <= 0x1FF:
            raise ValueError(f"Unexpected data ROM index {index:03X}")
        self.requests[index] += 1
        return isqrt((index-0x100) << 40)


def launch(image, cursor, fraction=(0, 0), firmware=None):
    if not 0 <= cursor < 10 or not all(0 <= v <= 255 for v in fraction):
        raise ValueError("Expected a menu row and byte fractions")
    p = cpu("X3", image, D)
    p.put(D+1, 2)
    p.put(D+22, 0x57)
    p.put(D+52, 9*cursor)
    p.put(D+53, 9*cursor)
    p.put(D+62, 15)
    p.put(D+4, fraction[0])
    p.put(D+7, fraction[1])
    probe = SynchronousMath(image, SquareRoot() if firmware is None else firmware)
    with probe.attach(p):
        p.run(0x03827C)
        if p.byte(D+62) != 16 or probe.calls:
            raise ValueError("Expected old-counter 15 to delay publication")
        p.run(0x03827C)
    return p, probe


def total(p, offset):
    return 256*p.word(D+offset+1)+p.byte(D+offset)


def trajectory(image, cursor, fraction=(0, 0), firmware=None):
    p, probe = launch(image, cursor, fraction, firmware)
    if not probe.calls:
        if (p.byte(D+1), p.byte(D+62)) != (2, 0):
            raise ValueError("Unexpected state after a non-preview tag")
        return dict(cursor=cursor, commands=0)
    if [(r.page, r.pc) for r in probe.calls] != [(2, 0x15), (2, 0x0D)]:
        raise ValueError("Unexpected preview service sequence")
    first, second = probe.calls
    x, y = p.word(D+5), p.word(D+8)
    goal = (p.word(D+54), p.word(D+56))
    dx, dy = goal[0]-x, goal[1]-y
    length = isqrt(dx*dx+dy*dy)
    vx, up = signed(p.word(D+26), 16), signed(p.word(D+28), 16)
    if (first.args != (dx & 65535, dy & 65535) or first.result[0] != length
            or second.args != (dx & 65535, -dy & 65535, length*6)
            or tuple(signed(w) for w in second.result[3:5]) != (vx, up)):
        raise ValueError("Unexpected result from the two command calls")
    if (vx, up) != (6*dx, -6*dy) or goal != (208 if x < 128 else 48, 112):
        raise ValueError("Revisit the distance and speed relation")
    if (p.byte(D+1), p.byte(D+62), p.byte(D+4), p.byte(D+7)) != (4, 6, *fraction):
        raise ValueError("Preview changed an initial fraction")
    xf, yf = x*256+fraction[0], y*256+fraction[1]
    observed = []
    prior = None
    for visit in range(1, 62):
        p.run(0x03837E)
        moved = 0x02D78E in p.trace
        if moved != (visit > 6):
            raise ValueError("Unexpected movement during the initial delay")
        if moved:
            xf, yf = xf+vx, yf-up
        error = (xf//256-goal[0], yf//256-goal[1])
        arrived = abs(error[0]) < 4 and error[1] == 0
        live_x, live_y = total(p, 4), total(p, 7)
        expected = (goal[0]*256+xf%256, goal[1]*256+yf%256) if arrived else (xf, yf)
        if (live_x, live_y) != expected or p.byte(D+1) != (6 if arrived else 4):
            raise ValueError(f"Unexpected trajectory at {cursor}/{visit}")
        observed.append([visit, live_x, live_y, p.byte(D+1), p.word(D+58), p.byte(D+62), p.byte(D+63)])
        if arrived:
            if (p.word(D+58), p.byte(D+62)) != (0x1002, 6) or 0x0383D1 not in p.trace:
                raise ValueError("Missing phase six handoff")
            return dict(cursor=cursor, commands=len(probe.calls), x=x, y=y, target=list(goal), distance=length,
                        vx=vx, up=up, visit=visit, previous=list(prior), beforeSnap=list(error),
                        retained=[xf%256, yf%256], sha256=sha256(json.dumps(observed, separators=(",", ":")).encode()).hexdigest())
        prior = error
    raise ValueError("No direct arrival within the preview visit budget")


ACTIVE = (0, 1, 3, 4, 5, 6, 8, 9)
# Retain the dispatcher, animation, group selection and slice counter. The graphics transfer
# and device rendering services have their own probes. No rendering or DMA bytes enter this study.
EXTERNAL = (0x7E26A0, 0x7E26A9, 0x04D98B, 0x04D8F3)


def sequence(image, cursors, firmware=None):
    if not cursors or any(i not in ACTIVE for i in cursors) or any(a == b for a, b in zip(cursors, cursors[1:])):
        raise ValueError("Expected distinct consecutive preview rows")
    p = cpu("X3", image, 0x1E58)
    probe = SynchronousMath(image, SquareRoot() if firmware is None else firmware)
    captures, records = [], []

    def omit(c):
        captures.append((c.a & 255, c.d))

    hooks = {address: omit for address in EXTERNAL}
    time = 0
    with probe.attach(p):
        for i in cursors:
            p.put(D+52, 9*i)
            before = (p.byte(D+4), p.byte(D+7))
            issued = len(probe.calls)
            launch_at = None
            previous = []
            steps = []
            for _ in range(71):
                captures.clear()
                time += 1
                p.run(0x03822D, hooks=hooks, limit=1600)
                if p.d != 0x1E58 or p.m != 8 or p.ix != 8 or len(captures) not in (3, 4):
                    raise ValueError("Unexpected dispatch or output path")
                phase = p.byte(D+1)
                state = [time, phase, total(p, 4), total(p, 7), p.word(D+58), p.byte(D+62), p.byte(D+63)]
                steps.append(state)
                if 0x038315 in p.trace:
                    launch_at = time
                    start = [p.word(D+5), p.word(D+8)]
                    goal = [p.word(D+54), p.word(D+56)]
                    if (p.byte(D+4), p.byte(D+7)) != before or phase != 4:
                        raise ValueError("Integer setup cleared a retained fraction")
                if 0x0383D1 in p.trace:
                    if (launch_at is None or phase != 6 or len(probe.calls) != issued+2 or
                            [r.pc for r in probe.calls[issued:]] != [0x15, 0x0D]):
                        raise ValueError("Missing handoff")
                    dx, dy = (b-a for a, b in zip(start, goal, strict=True))
                    moved = time-launch_at-6
                    xf, yf = before[0]+moved*6*dx, before[1]+moved*6*dy
                    if (moved != (42 if 0 <= before[1]-4*dy < 256 else 43)
                            or (p.byte(D+4), p.byte(D+7)) != (xf%256, yf%256)
                            or [p.word(D+5), p.word(D+8)] != goal):
                        raise ValueError("Unexplained arrival or fraction change")
                    records.append(dict(cursor=i, launch=launch_at, arrival=time, elapsed=time-launch_at,
                                        startFraction=list(before), endFraction=[xf%256, yf%256],
                                        previous=previous, final=state, digest=sha256(
                                            json.dumps(steps, separators=(",", ":")).encode()).hexdigest()))
                    break
                previous = state
            else:
                raise ValueError("No arrival within preview visit budget")
    return records


def catalogue(image, firmware=None):
    direct = [trajectory(image, i, firmware=firmware) for i in range(10)]
    pairs = [sequence(image, [a, b], firmware) for a in ACTIVE for b in ACTIVE if a != b]
    boundaries = []
    for row in direct:
        if not row["commands"]:
            continue
        cutoff = 4*(row["target"][1]-row["y"]) % 256
        if cutoff:
            for k in (cutoff-1, cutoff):
                result = trajectory(image, row["cursor"], (0, k), firmware)
                boundaries.append(dict(cursor=row["cursor"], fraction=k, elapsed=result["visit"], digest=result["sha256"]))
    return dict(romSha1=asm.REVISIONS["X3"], initial=direct, routes=pairs, controls=boundaries)


def documents(data):
    if data["romSha1"] != asm.REVISIONS["X3"]:
        raise ValueError("Different X3 revision")
    first = data["initial"]
    flights = [r for r in first if r["commands"]]
    pairs = {(a["cursor"], b["cursor"]): (a, b) for a, b in data["routes"]}
    if (len(pairs) != len(data["routes"]) or set(pairs) != {(a, b) for a in ACTIVE for b in ACTIVE if a != b}
            or [r["cursor"] for r in flights] != list(ACTIVE)):
        raise ValueError("Expected the eight previews and all directed transitions")
    changed = [(a, b) for (a, b), (_, to) in pairs.items() if to["elapsed"] != first[b]["visit"]]
    times = Counter(b["elapsed"] for a, b in pairs.values())
    lines = [
        "# X3 Stage Select arrival depends on the previous cursor", "",
        f"In {len(changed)} of {len(pairs)} ordered transitions the second preview arrives one visit "
        "earlier than it does from zero fractions. On arrival the game snaps integer coordinates "
        "to the target and retains both fractional bytes. A later launch replaces just the integer "
        "coordinates. The two CX4 commands supply the same velocity for that cursor in both trials.", "",
        "[CPU listing](../native-code/x3/x3-shared-03822d.md) · [Page 02](../native-cx4-programs/program.md#page-02) · "
        "[Page 09](../native-cx4-programs/program.md#page-09) · [All transitions](x3.json) · "
        "[Probe](../../../tools/parity/native_cx4_preview.py)", "",
        "## From a cursor row to velocity", "",
        "Use X3 USA. The cursor variable at `$0DCC` is nine times the row number. With D=`$0D98`, DBR 06 "
        "and 8-bit A and indices, `$03:827C` admits the same cursor only when the old +3E is at least "
        "16. A changed cursor bypasses the wait. The tag comes from `$06:9C0C,X`. Rows 2 and 7 have "
        "tags 80 and FF hex and issue neither math command.", "",
        "For an ordinary row, define dx and dy as target minus source in screen pixels. The target X "
        "is 208 for source X below 128 and 48 otherwise. Target Y is 112. Both calls use the installed "
        "service at `$7E:26A3`. Its page word is 02. The low 16-bit input components are signed even "
        "though the host writes zero to their high extension bytes.", "",
        "1. At `$03:8315` command 15 takes (dx, dy) in R0 and R1. The two SXW instructions extend "
        "the words. `09:8E` sums the low halves of squares, `02:32` computes a fixed-point root "
        "and `02:1D` shifts it right 12. The response in R0 is the integer distance for every row.",
        "2. At `$03:834B` command 0D takes (dx, −dy, 6 × distance) in R0 through R2. "
        "`09:00` forms the products and normalizes them using the repeated root. The host reads "
        "the low words of R3 and R4 at `$7F89` and `$7F8C`. The resulting (+1A, +1C) is "
        "(6 × dx, −6 × dy) for these eight inputs. Positive stored Y velocity means up.", "",
        "| Cursor | Source | Target | Distance | VX / up in 1/256 px | Arrival | Fraction after snap |",
        "| ---: | --- | --- | ---: | ---: | ---: | --- |"]
    for r in flights:
        lines.append(f'| {r["cursor"]} | ({r["x"]}, {r["y"]}) | {tuple(r["target"])} | {r["distance"]} | '
                     f'{r["vx"]} / {r["up"]} | {r["visit"]} | {tuple(r["retained"])} |')
    lines += ["", "## Entry and arrival", "",
              "Count visits to phase 04 from one after launch. Six visits decrement +3E without "
              "moving, including the visit that reaches zero. Then `$02:D78E` moves the preview "
              "before `$03:840F` checks the integer coordinates. The strict conditions are "
              "`abs(X − targetX) < 4` and `Y == 112`. At `$03:83D1` the routine replaces +05 and "
              "+08 with the targets, retains +04 and +07, sets +3A to 1002 hex and enters phase 06 "
              "with a six-visit hold.", "",
              "On visit 48 the preview has moved 42 times. If the starting Y fraction is f, the "
              "residual at that point is `f − 4 × dy` subpixels. X is already inside its tolerance. "
              "A residual from 0 through 255 passes. Any other value in the tested range passes one "
              "visit later. For example, 96 plus 42 increments of 96/256 is 111.75. In contrast, "
              "136 minus 42 increments of 144/256 is 112.375. Only the latter has integer Y=112.", "",
              "| Cursor | Lower f | Visit | Next f | Visit |",
              "| ---: | ---: | ---: | ---: | ---: |"]
    for low, high in zip(data["controls"][::2], data["controls"][1::2], strict=True):
        if low["cursor"] != high["cursor"] or low["fraction"]+1 != high["fraction"]:
            raise ValueError("Missing adjacent fraction control")
        lines.append(f'| {low["cursor"]} | {low["fraction"]} | {low["elapsed"]} | '
                     f'{high["fraction"]} | {high["elapsed"]} |')
    lines += ["", "## Ordered transitions", "",
              "Start at `$03:822D` with D=`$1E58`, DBR 06, map-motion gate clear, phase zero and a selected "
              "cursor. The first launch occurs on dispatch 16. Change only the cursor byte immediately "
              "after arrival. The next dispatch returns to phase 02. Its successor admits the second "
              "cursor. This supplies a controlled cursor schedule and does not establish pad reachability.", "",
              f'The second flight takes 48 visits in {times[48]} transitions and 49 in {times[49]}. '
              "The transitions that differ from a fresh start are "+", ".join(f"{a}→{b}" for a, b in changed)+".", "",
              "| Route | First arrival | Second launch | Initial fraction | Second arrival | Elapsed |",
              "| --- | ---: | ---: | --- | ---: | ---: |"]
    for a, b in [(0, 4), *changed]:
        u, v = pairs[a, b]
        lines.append(f'| {a}→{b} | {u["arrival"]} | {v["launch"]} | {tuple(v["startFraction"])} | '
                     f'{v["arrival"]} | {v["elapsed"]} |')
    lines += ["", "## Scope and verification", "",
              "The direct trajectories run phases 02 and 04 with no output routine. The paired routes "
              "run the complete dispatcher and slice counter. Four graphics and transfer calls are "
              "intercepted at `$7E:26A0`, `$7E:26A9`, `$04:D98B` and `$04:D8F3`. The two math calls "
              "run through the WRAM service and the HG51B word interpreter with the busy flag clear. "
              "Per-visit digests cover the visit, phase, both positions in subpixels, parameter, "
              "countdown and slice for paired routes. Direct digests put phase after both positions. "
              "The ordered calls are measured in controller visits and provide no GPU or full-scene comparison.", "",
              "Compare the cursor, phase, snap and fractional bytes before changing menu animation. "
              "The existing XSharp stage exit rules alone do not demonstrate a matching preview.", "",
              "Run `python -B tools/parity/native_cx4_preview.py` with the X3 USA image configured. "
              "For these calls the only data ROM lookup needed is the square-root term at "
              "`0x100+n`, computed as `isqrt(n << 40)` for positive n below 256. The two command "
              "paths reject every other lookup in this control. Pass `--cx4 PATH` for an independent "
              "repeat with the private device data. Add `--write` to regenerate.", ""]
    return {"README.md": "\n".join(lines), "x3.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--cx4")
    opts = parser.parse_args()
    image = asm.load_game("X3")
    data = catalogue(image)
    if opts.cx4 and catalogue(image, data_rom(opts.cx4)) != data:
        raise ValueError("Firmware and arithmetic control differ")
    asm.verify(documents(data), DEST, opts.write)


if __name__ == "__main__":
    main()
