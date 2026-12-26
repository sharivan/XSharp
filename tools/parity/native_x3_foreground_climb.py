"""Optional X3 USA CP0 visit comparison for stage 04 and foreground event #6.

Run without arguments to write a CSV of CPU measurements to standard output.
Keep that CSV and any emulator observations in private scratch. Compare against
a stage.csv with one state row per video frame by passing --compare STAGE and
optionally --cpu CSV to reuse an existing CPU run. The default frame mapping
is t0=1184 for state rows indexed by their requested controller visit.
The independent run always executes one pass per requested frame. A separate
--repeat-logic experiment skips a pass when consecutive state samples show
the same $09CC counter. This uses an observed schedule and does not predict
which frames repeat. No player, camera or object state is copied.

The independent run uses only controller input throughout the climb. The foreground test
fixture supplies CP0, a ready controller map, output consumption, and one
scheduler pass per visit. The Probe does not execute an asynchronous NMI,
audio driver or graphics processor. Coordinates use the game's integer anchor.
"""
import argparse
import csv
from pathlib import Path
import sys

import annotated_routines as asm
from test_x3_foreground_band import pad, step, start


END = 3970
FIELDS = ("x y vx vy hp action step flags left top tm ts c9 ca door slot phase substep link").split()


def climb_input(t):
    """Hold Dash, tap Jump and Shot after the initial shaft descent."""
    if t <= 914:
        return pad(t, True)
    if 2753 <= t <= 2882:
        return 0x0800
    left = 1312 <= t <= 1611 or 1913 <= t <= 2172 or 2633 <= t <= 2752 or 2971 <= t <= 3202
    buttons = 0x0280 if left else 0x0180
    if 2633 <= t <= 2752:
        buttons |= 0x0800
    if t >= 918 and (t - 918) % 30 < 28:
        buttons |= 0x8000
    if t % 8 == 0:
        buttons |= 0x4000
    return buttons


def signed(word):
    return word - 65536 if word >= 32768 else word


def sample(p, t):
    """Take the CPU sample after the gameplay pass, before the next NMI."""
    slot = next((a for a in range(0x1D18, 0x1E18, 16)
                 if p.byte(a) and p.word(a + 10) == 0x8008), 0)
    return dict(
        t=t, buttons=climb_input(t),
        x=p.word(0x09DD), y=p.word(0x09E0),
        vx=signed(p.word(0x09F2)), vy=signed(p.word(0x09F4)), hp=p.byte(0x09FF),
        action=p.byte(0x09DA), step=p.byte(0x09DB), flags=p.byte(0x0A03),
        left=p.word(0x1E5D), top=p.word(0x1E60), tm=p.byte(0xC1), ts=p.byte(0xC2),
        c9=p.byte(0xC9), ca=p.byte(0xCA), door=p.byte(0x1F2A), slot=slot,
        phase=p.byte(slot + 1) if slot else 0, substep=p.byte(slot + 2) if slot else 0,
        link=p.word(0x7EFA20), subx=p.byte(0x09DC), suby=p.byte(0x09DF),
        pending=p.byte(0x0A7B), pose=p.byte(0x09EF) & 127, object_state=p.word(0x1518),
        restricted_pass=int(0x00DB7E in p.trace), event_pass=int(0x39B9FD in p.trace),
        release=int(0x39BA03 in p.trace))


def climb(image, *, repeats=()):
    p = start(image)
    for t in range(END + 1):
        if t not in repeats:
            step(p, t, climb_input(t))
        row = sample(p, t)
        if t in repeats:
            # Preserve the state bytes without attributing a new call.
            row.update(restricted_pass=0, event_pass=0, release=0)
        yield row


def write_cpu(rows, output):
    writer = None
    for row in rows:
        if writer is None:
            writer = csv.DictWriter(output, list(row), lineterminator="\n")
            writer.writeheader()
        writer.writerow(row)


def load_cpu(source):
    for expected, row in enumerate(csv.DictReader(source)):
        fields = {key: int(value) for key, value in row.items()}
        if fields["t"] != expected or fields["buttons"] != climb_input(expected):
            raise ValueError(f"Unexpected CPU sequence or controller at visit {expected}")
        yield fields


def compare(rows, stage, frame_zero=1184):
    """Compare consecutive state samples, ignoring instruction callbacks.

    Require a CPU visit for every observed frame in the route window and report
    the number outside that interval. Track the HUD refresh bit separately
    from numeric HP because the scheduler slice omits $03:9118.
    """
    source = iter(rows)
    row = None
    first = last = None
    differences = {}
    refresh = {}
    outside = 0
    previous_logic = None
    repeats, jumps = [], []
    for observed in csv.DictReader(stage):
        if observed["site"] != "state":
            continue
        frame = int(observed["frame"])
        if not 0 <= frame - frame_zero <= END:
            outside += 1
            continue
        if (int(observed["stage"]), int(observed["cp"])) != (4, 0):
            raise ValueError(f"Unexpected stage or checkpoint at frame {frame}")
        if last is not None and frame != last + 1:
            raise ValueError(f"Expected frame {last + 1}, found {frame}")
        if first is None:
            first = frame
        last = frame
        visit = frame - frame_zero
        if "logic" in observed:
            current = int(observed["logic"])
            if not 0 <= current <= 255:
                raise ValueError(f"Bad $09CC counter at frame {frame}")
            if previous_logic == current:
                repeats.append(frame)
            elif previous_logic is not None and current != (previous_logic + 1) % 256:
                jumps.append(frame)
            previous_logic = current
        while row is None or row["t"] < visit:
            row = next(source, None)
            if row is None:
                raise ValueError(f"No CPU row for frame {frame}, visit {visit}")
        if row["t"] != visit:
            raise ValueError(f"CPU visit {visit} missing")
        for key in FIELDS:
            actual = int(observed[key])
            cpu = row[key]
            if key == "hp":
                if (cpu ^ actual) & 0x80:
                    refresh.setdefault("first", dict(t=visit, frame=frame, cpu=cpu, observed=actual))
                    refresh["count"] = refresh.get("count", 0) + 1
                cpu &= 127
                actual &= 127
            if cpu != actual:
                mismatch = differences.setdefault(key, dict(
                    t=visit, frame=frame, cpu=cpu, observed=actual, count=0))
                mismatch["count"] += 1
    if first is None:
        raise ValueError("No state rows to compare")
    return dict(frame_zero=frame_zero, first=first, last=last, samples=last - first + 1,
                outside_route=outside, fields=FIELDS, differences=differences, hud_refresh=refresh,
                repeated_logic=repeats, other_logic_jumps=jumps)


def repeated_visits(stage, frame_zero):
    """Use consecutive $09CC samples only. Assume one pass outside the observation window."""
    seen = set()
    last = previous = None
    for row in csv.DictReader(stage):
        if row["site"] != "state":
            continue
        frame = int(row["frame"])
        t = frame - frame_zero
        if t < 0 or t > END:
            continue
        if last is not None and frame != last + 1:
            raise ValueError(f"Expected frame {last + 1}, found {frame}")
        current = int(row["logic"])
        if not 0 <= current <= 255:
            raise ValueError(f"Bad $09CC counter at frame {frame}")
        if current == previous:
            seen.add(t)
        elif previous is not None and current != (previous + 1) % 256:
            raise ValueError(f"$09CC advanced more than one at frame {frame}")
        last, previous = frame, current
    if last is None:
        raise ValueError("No frame counters to use")
    return seen


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare", type=Path, metavar="STAGE", help="Read private state rows from STAGE")
    parser.add_argument("--cpu", type=Path, metavar="CSV", help="Reuse a private CPU trace with --compare")
    parser.add_argument("--frame-zero", type=int, default=1184, help="Frame number for controller visit zero")
    parser.add_argument("--repeat-logic", action="store_true",
                        help="Replay the measured $09CC holds from STAGE as a separate control")
    args = parser.parse_args()
    if args.repeat_logic and (args.compare is None or args.cpu is not None):
        parser.error("--repeat-logic requires --compare and a fresh CPU run")
    if args.compare is None:
        if args.cpu is not None:
            parser.error("--cpu requires --compare")
        write_cpu(climb(asm.load_game("X3")), sys.stdout)
        return
    import json
    with args.compare.open(newline="", encoding="utf-8-sig") as stage:
        if args.cpu is None:
            repeats = repeated_visits(stage, args.frame_zero) if args.repeat_logic else set()
            stage.seek(0)
            result = compare(climb(asm.load_game("X3"), repeats=repeats), stage, args.frame_zero)
        else:
            with args.cpu.open(newline="", encoding="utf-8-sig") as source:
                result = compare(load_cpu(source), stage, args.frame_zero)
    result["applied_repeats"] = args.repeat_logic
    print(json.dumps(result, indent=2))


if __name__ == "__main__":
    main()
