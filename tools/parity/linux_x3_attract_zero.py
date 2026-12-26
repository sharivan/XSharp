"""Verify the X3 opening switch, task suspensions, landing and final player pass."""
import argparse
from collections import Counter
import csv
from hashlib import sha256
import json
from pathlib import Path

import linux_x3_attract as title
from linux_movie_audit import digest, require
from linux_probe_series import private

METER_SITES = (0x008BE1, 0x0588B2, 0x008D63, 0x008D6C, 0x00D970, 0x008D72, 0x008D7F,
         0x008DE1, 0x008DFA, 0x038FED, 0x039005, 0x03904E, 0x039077,
         0x048DE8, 0x048DEE, 0x048DF1, 0x04DBC1, 0x03AEC9, 0x03B344)
BYTES = dict(title.BYTES, capacity=0x1FD2, meter=0x1F22, otherMeter=0x1F23, route=0x1F18,
             phase2=0x9DB, savedHp=0xA95, bit=0x1FE1, identity=0x1FFF, playerFlag=0x9E7,
             request=0xA7B, owner=0x1F2B, lock=0x1F24, pickup=0x1F71, grant=0x1FB2)
METER = title.Window(METER_SITES, BYTES, title.WORDS, 18800, 12, stop=0x008DFA,
                      anchor=0x008BE1, dispatch=0x008BE1, arm_at=16210)

VELOCITY = dict(BYTES, subX=0x9DC, subY=0x9DF, gravity=0x9F6, frozen=0xA3C, script=0xCC8)
WORDS = dict(title.WORDS, vy=0x9F4, vx=0x9F2, limitY=0x1E6A)

DROP_SITES = (0x008BE1, 0x0588B2, 0x008D63, 0x008D6C, 0x00D970, 0x008D72, 0x008D7F,
         0x038FED, 0x03AC67, 0x03AC79, 0x03AC7C, 0x03AC8F, 0x03AC9D,
         0x04B58A, 0x04B59B, 0x04B5A7, 0x04B5A9, 0x04B5AC, 0x04D178, 0x04D1DD, 0x04B902,
         0x04D169, 0x04D1CA, 0x048054, 0x0480C5, 0x04DBC1, 0x04C0F7, 0x00818F)
DROP_FIELDS = dict(VELOCITY, playerPhase=0x9D9, hearts=0x1FD4, zeroFlag=0xA8E, visible=0x9E6, x37=0xA37,
              x38=0xA38, x54=0xA54, index45=0x1F45, index4f=0x1F4F, condition=0xCD3,
              x7d=0xA7D, lock1d=0x1F1D, cd0=0xCD0, cd1=0xCD1, cd2=0xCD2,
              x63=0xA3B, x65=0xA3D, x60high=0xA39, extra=0xA3F, actorNext=0xCF0)
DROP_WIDE = dict(WORDS, task60=0x60, task70=0x70, actorD=0xCCD, actorE=0xCD0)
DROP = title.Window(DROP_SITES, DROP_FIELDS, DROP_WIDE, 16900, 98, stop=0x008BE1, anchor=0x008BE1,
                      dispatch=0x008BE1, arm_at=16238)

FADE_SITES = (0x008BE1, 0x0588B2, 0x008D63, 0x008D6C, 0x00D970, 0x008D72, 0x008D7F,
         0x008DE1, 0x008DFA, 0x038FED, 0x039005, 0x03904E, 0x039077,
         0x048054, 0x0480C5, 0x04DBC1, 0x0390BF, 0x00865A, 0x008662, 0x008669)
FADE_FIELDS = dict(VELOCITY, playerPhase=0x9D9, hearts=0x1FD4, zeroFlag=0xA8E, stageExit=0x1F36, done=0x1F1C)
FADE_WIDE = dict(WORDS, task60=0x60, task70=0x70)
FADE = title.Window(FADE_SITES, FADE_FIELDS, FADE_WIDE, 18800, 36, stop=0x008DFA, anchor=0x008BE1,
                    dispatch=0x008BE1, arm_at=18340)

JOB_SITES = (0x008BE1, 0x008187, 0x00818F, 0x008178, 0x00B75A, 0x00B762, 0x00B7DD,
         0x00B1FC, 0x008106, 0x00B47A, 0x008D63, 0x00B4FA, 0x00D970)
JOB_BYTES = dict(task=0x30, loader=0x40, next=0x50, light=0x70, family=0x38, index=0x39, phase=0x3B,
             video=0x09CB, logic=0x09CC, action=0x9DA, step=0x9DB, actor=0xCC8, route=0x1F18,
             selector=0x98, pending=0xA0, status=0x9CE, meter=0x1F22, player=0x1FFF)
JOB_WORDS = dict(f5=0xF5, fb=0xFB, dest=0xF9, counter=0xA0, source=0x10, x=0x9DD, y=0x9E0)
JOB = title.Window(JOB_SITES, JOB_BYTES, JOB_WORDS, 16700, 38, stop=0x008BE1,
                      anchor=0x008BE1, dispatch=0x008BE1, reader=0x008187, arm_at=16236)

OBSERVE = r"""
 local changes=assert(io.open(out.."changes.csv","w"))
 changes:write("frame,address,value,pc,d,p,a,x,y\n")
 local function arm()
  for _,reg in ipairs({0x09DA,0x09DB,0x09FF,0x0A95,0x1F22,0x1FD2,0x1FFF,0x1FE1,0x0A7B})do
   for _,bank in ipairs({0,0x030000,0x040000,0x060000,0x070000,0x080000,0x3F0000,0x7E0000})do
    local address=bank+reg
    local key=event.on_bus_write(function(at,value)
     changes:write(table.concat({emu.framecount()+1,at,value%256,emu.getregister("PC"),
      emu.getregister("D"),emu.getregister("P"),emu.getregister("A"),emu.getregister("X"),emu.getregister("Y")},","),"\n")
     changes:flush()
    end,address,"Title HP "..address,"System Bus")
    assert(key)
    ids[#ids+1]=key
   end
  end
 end
"""

# The long window observes a few mirrored bus writes. The three shorter
# windows cover the scheduler, player motion and the end of the fade.
WINDOWS = {"meter": METER, "jobs": JOB, "drop": DROP, "fade": FADE}
WRITE_HEADER = ["frame", "address", "value", "pc", "d", "p", "a", "x", "y"]


def render(folder, mode, window):
    code = title.render(folder, mode, window)
    if window is METER:
        for old, new in ((' local armed=false', OBSERVE+' local armed=false'),
                         ('i>=16210 then', 'i>=16210 then\n   arm()'),
                         (' progress:close()', ' changes:close()\n progress:close()')):
            require(code.count(old) == 1, "Check HP observer boundaries")
            code = code.replace(old, new)
    return code


def read_writes(folder):
    f = folder/"changes.csv"
    signature = digest(f)
    require(signature == digest(folder.parent/"paused"/f.name), "Bus writes differ")
    rows = []
    with f.open(encoding="ascii", newline="") as stream:
        samples = csv.reader(stream)
        require(next(samples, []) == WRITE_HEADER, "Changed write header")
        last = 16210
        for sample in samples:
            require(len(sample) == len(WRITE_HEADER), "Missing write field")
            r = dict(zip(WRITE_HEADER, map(int, sample), strict=True))
            require(last <= r["frame"] <= 18361 and 0 <= r["value"] < 256 and 0 <= r["p"] < 256
                    and 0 <= r["pc"] < 1 << 24 and 0 <= r["address"] < 1 << 24 and
                    all(0 <= r[k] < 65536 for k in ("d", "a", "x", "y")), "Invalid write")
            rows.append(r)
            last = r["frame"]
    return rows, signature


def select(rows, *fields):
    return [tuple(row[k] for k in fields) for row in rows]


def by_frame(states, site="end"):
    result = {}
    for r in states:
        if r["site"] == site:
            require(r["frame"] not in result, f"Duplicate {site} on {r['frame']}")
            result[r["frame"]] = r
    return result


def check_writes(writes):
    # A write callback's PC has already advanced. Preserve that PC
    # separately from the instruction address observed on execution.
    observed = [(r["address"] & 65535, r["value"]) for r in writes if r["frame"] == 16242]
    caller = [r for r in writes if r["frame"] == 16242]
    require([r["pc"] for r in caller[:12]] == [
        0x03AC7C, 0x03AC81, 0x03AC84, 0x03AC89, 0x03AC8C, 0x03AC8F, 0x04D178, 0x04D1DD,
        0x04B902, 0x04B904, 0x04823C, 0x04938F] and
        [r["d"] for r in caller[:12]] == [0xCC8]*8+[0x09D8]*4 and
        all(r["p"] & 0x30 == 0x30 for r in caller[:12]), "Changed player handoff contexts")
    for field, pc, value in ((0x1FFF, 0x03AC7C, 2), (0x1FD2, 0x03AC89, 28)):
        require([(r["frame"], r["pc"], r["value"]) for r in writes if r["address"] & 65535 == field]
                == [(16242, pc, value)], "Unexpected identity or capacity write")
    hp = [(r["frame"], r["pc"], r["value"]) for r in writes if r["address"] & 65535 == 0x09FF]
    frames = [i for i in range(16242, 18350) if i not in (17666, 17984)]
    cycle = ((0x039014, 0x9C), (0x03907A, 28), (0x0390C1, 28))
    require(hp == [(16242, 0x03AC8C, 28)]+[(i, pc, v) for i in frames for pc, v in cycle],
            "Changed flag, clamp or indirect HP store")
    return observed[:12], frames


def check_meter(run, folder, cpu):
    writes, signature = read_writes(folder)
    values, active = check_writes(writes)
    require(cpu["writes"] == values, "Different actor-to-player write order")
    rows = run["states"]
    ends = by_frame(rows)
    for site, value in (("039005", 28), ("03904E", 156), ("039077", 156)):
        fields = by_frame(rows, site)
        require(list(fields) == active and all(r["hp"] == value for r in fields.values()),
                "Unexpected HP before a meter instruction")
    require(not by_frame(rows, "04DBC1"), "Player capacity recomputed during the switch")
    history = {k: title.changes(list(ends.values()), k) for k in
               ("meter", "hp", "capacity", "identity", "route", "grant", "otherMeter")}
    require(history == dict(meter=[[16210, 4], [16242, 0]], hp=[[16210, 16], [16242, 28]],
                            capacity=[[16210, 16], [16242, 28]], identity=[[16210, 0], [16242, 2]],
                            route=[[16210, 2], [16243, 15], [16324, 2], [16455, 3], [17295, 4]],
                            grant=[[16210, 1], [18349, 0]], otherMeter=[[16210, 4]]),
            "Unexpected change in the measured player fields")
    return dict(writes=len(writes), writeLogSha256=signature, switchWrites=len(values),
                flaggedCycles=len(active), changes=history)


def check_jobs(rows, cpu):
    checks = [r for r in rows if r["site"] == "00818F"]
    tasks = cpu["reader"]
    require(select(checks, "frame", "reads", "counter", "selector", "fb") ==
            [(16243+i, poll, task, record, left) for poll, i, task, record, left, _ in tasks["pauses"]],
            "Changed interruption or remaining size")
    counts = Counter(r["site"] for r in rows)
    require(tuple(counts[k] for k in ("00B762", "00B7DD", "00818F")) == tasks["counts"] and
            counts["008187"] == tasks["polls"] == 1567 and counts["00B1FC"] == 1 and
            17 == len(checks) and tasks["entries"] == 20, "Unexpected resource reader counts")
    return dict(polls=tasks["polls"], grants=tasks["entries"], counts=list(tasks["counts"]),
                checkpoints=[list(r) for r in select(checks, "frame", "reads", "fb")])


def check_fade(rows, image):
    from test_x3_title_exit import exit_path
    start = by_frame(rows, "008BE1")[18349]
    require(tuple(start[k] for k in ("state", "logic", "level", "meter", "playerPhase", "hearts",
                                     "identity", "grant", "action", "phase2", "hp", "capacity",
                                     "playerFlag", "otherMeter", "seed", "done", "stageExit")) ==
            (4, 198, 15, 0, 2, 0, 2, 1, 24, 0, 28, 28, 6, 4, 0xE80A, 0, 0),
            "Changed player on entry to phase six")
    p = exit_path(image, grant=start["grant"])
    require(not any(r["site"] in ("0480C5", "04DBC1") for r in rows) and
            0x0480C5 not in p.trace and 0x04DBC1 not in p.trace, "Player initialized during the fade")
    ends = by_frame(rows)
    labels = ("task", "level", "index", "init", "phase", "logic", "state")
    segment = [ends[i] for i in range(18349, 18380)]
    require(select(segment, *labels) == p.grants and len(p.grants) == 31, "Changed fade grant")
    same = (p.byte(0x09FF), p.byte(0x1FD2), p.byte(0x1FFF), p.byte(0x1FB2))
    require(same == (28, 28, 2, 0) and select(segment, "hp", "capacity", "identity", "grant") == [same]*31,
            "Divergence in the held player fields")
    require(list(by_frame(rows, "00865A")) == list(range(18349, 18379, 2)) and
            list(by_frame(rows, "008662")) == [18379] and
            select([ends[i] for i in (18379, 18380, 18381)], "level", "index", "playerPhase", "hp") ==
            [(128, 0, 2, 28), (128, 0, 2, 28), (0, 2, 0, 0)], "Changed forced blank or next title task")
    return dict(grants=len(segment), grantFields=len(labels)*len(segment), blankFrame=18379,
                playerClear=18381, phase=start["playerPhase"], heartMask=start["hearts"])


def check_drop(rows, cpu):
    before = by_frame(rows, "008BE1")
    after = by_frame(rows)
    require(list(by_frame(rows, "03AC7C")) == [16242] and
            list(by_frame(rows, "03AC9D")) == [16242], "No unique player switch")
    stages = [by_frame(rows, k)[16242] for k in ("03AC7C", "03AC9D", "04B58A", "04B5A7", "04B5A9", "end")]
    require(select(stages, "x", "subX", "y", "subY", "vx", "vy", "gravity") == [
        (4415, 5, 1711, 0xC2, 0x178, 0, 0), (4464, 5, 1504, 0xC2, 0x178, 0, 0),
        (4464, 5, 1504, 0xC2, 0, 0, 64), (4464, 5, 1504, 0xC2, 0, 0, 64),
        (4464, 5, 1520, 0xC2, 0, 0, 64), (4464, 5, 1520, 0xC2, 0, 0, 64)],
        "Unexpected position at the player handoff")
    require(len(cpu["statuses"]) == 83, "Changed actor sequence length")
    expected = []
    for t, (h, job, speed) in enumerate(zip(cpu["heights"], cpu["statuses"], cpu["kinematics"], strict=True)):
        (tick, x, y, sub, action, _, _, _, route) = h
        require((tick, job[0], speed[0], speed[2]) == (t, t, t, sub), "Inconsistent actor counter")
        expected.append((x, y, action & 255, action >> 8, job[1], job[2], route, *speed[1:]))
    columns = ("x", "y", "action", "phase2", "loader", "map", "route", "subX", "subY", "vx", "vy", "gravity")
    for table, first in ((after, 16242), (before, 16243)):
        for t, values in enumerate(expected):
            r = table[first+t]
            for k, v in zip(columns, values, strict=True):
                require(r[k] == v, f"Different {k} at {first+t} {r['site']}")
    return dict(start=16242, end=16324, actorVisits=len(expected), actorFields=len(expected)*len(columns),
                fraction=stages[0]["subY"], maximumY=stages[3]["limitY"], landingY=after[16324]["y"])


def crosses(states):
    # Bind the two frames of each overrun by the *same* dispatch and read
    # counters. Never charge an extra input or simulated visit here.
    scans = {r["visit"]: r for r in states if r["site"] == "00D970"}
    meters = {r["visit"]: r for r in states if r["site"] == "038FED"}
    require(len(scans) == len(meters) == 2138 and scans.keys() == meters.keys(), "Missing actor or meter call")
    result = []
    for k, r in scans.items():
        m = meters[k]
        require(r["reads"] == m["reads"] and r["frame"] <= m["frame"] <= r["frame"]+1,
                "Changed visit before the meter")
        if m["frame"] != r["frame"]:
            result.append([r["frame"], m["frame"]])
    require(result == [[17666, 17667], [17984, 17985]], "Changed frame split")
    for i, j in result:
        a, b = ([r["site"] for r in states if r["frame"] == t] for t in (i, j))
        require(a == ["008BE1", "0588B2", "008D63", "008D6C", "00D970", "end"] and
                b == ["008D72", "038FED", "039005", "03904E", "039077", "008D7F", "end"],
                "Changed last and first callback at video boundary")
    return result


def reference_frames(samples, source):
    """Check the retained suffix against the full earlier domain and PNG commitments."""
    report = json.loads((title.DEST/"exit.json").read_text(encoding="utf-8"))
    folder = private(source)/"normal"
    file = folder/"domains.csv"
    require(digest(file) == report["hashes"]["domains.csv"], "Different primary trace")
    count = 0
    images = sha256()
    with file.open(encoding="ascii", newline="") as stream:
        records = csv.reader(stream)
        require(next(records) == ["frame", *title.DOMAINS], "Missing reference domains")
        for r in records:
            frame = int(r[0])
            png = digest(folder/f"native-{frame}.png")
            images.update(png.encode("ascii"))
            if frame in samples:
                count += 1
                _, memory, image = samples[frame]
                require(memory == r and image[1] == png, f"Different primary sample at {frame}")
    require(images.hexdigest() == report["pngListSha256"] and count == len(samples) == 2152,
            "Different primary PNG series or incomplete overlap")
    return count


def verify(paths, reference):
    import test_x3_intro_identity as actor
    session, results = {}, {}
    require(set(paths) == set(WINDOWS) and len({private(p) for p in paths.values()}) == len(paths),
            "Provide four separate private directories")
    image = actor.load_game("X3")
    observed = actor.intro_passes(actor.handoff_start(image), actor.PAUSES)

    def attach(run, rom, folder):
        require(rom == image, "CPU and emulator ROMs differ")
        ends = by_frame(run["states"])
        session[key] = (window, {i: (ends[i], memory, visual) for i, memory, visual in
                                 zip(run["frames"], run["memory"], run["visual"], strict=True)})
        if key == "meter":
            return dict(**check_meter(run, folder, observed), splitFrames=crosses(run["states"]))
        if key == "jobs":
            return check_jobs(run["states"], observed)
        if key == "drop":
            return check_drop(run["states"], observed)
        return check_fade(run["states"], image)

    for key, window in WINDOWS.items():
        results[key] = title.verify_window(private(paths[key]), window, attach, script=render)
    for field in ("romSha1", "cx4Sha1", "core", "coreFileSha256", "emuHawkSha256", "modes", "domains"):
        require(all(r[field] == results["meter"][field] for r in results.values()),
                "Different runtime in one window")
    joint = {k: title.common_frames(session["meter"], session[k]) for k in ("jobs", "drop", "fade")}
    require([r["frames"] for r in joint.values()] == [39, 99, 22], "Unexpected shared window")
    anchor = reference_frames(session["meter"][1], reference)
    frames = set().union(*(set(view[1]) for view in session.values()))
    require(frames == set(range(16210, 18386)), "Incomplete title interval")
    return dict(pairs=sum(r["frames"] for r in results.values()), distinctFrames=len(frames),
                referenceFrames=anchor, overlap=joint, windows=results)


def describe(report):
    windows = report["windows"]
    m, jobs, drop, fade = (windows[k] for k in ("meter", "jobs", "drop", "fade"))
    require([report["pairs"], report["distinctFrames"], report["referenceFrames"]] == [2336, 2176, 2152] and
            (m["flaggedCycles"], m["switchWrites"], jobs["grants"], drop["actorFields"], fade["grantFields"])
            == (2106, 12, 20, 996, 217), "Review the actor handoff evidence")
    record = []
    for name, w in windows.items():
        r = report["overlap"].get(name)
        agreement = f"{r['fields']:,} shared WRAM values" if r else "Earlier exit capture"
        warnings = [s["x11BadMatch"] for s in w["warnings"].values()]
        errors = sum(s["waterboxHashMismatch"] for s in w["warnings"].values())
        record.append(f"| {name} | {w['frames']:,} | {w['callbacks']:,} | {agreement} | "
                      f"{warnings[0]} / {warnings[1]} | {errors} |")
    table = "\n".join(record)
    return f"""# X3 handoff to Zero, suspended loader and fade

In stage 00 of the [first title demo](exit.md), **frame 16242 switches
to Zero**. The initial Y is written twice in the same actor pass. A
frame-end screenshot alone misses the intermediate position. See the
[opening actor](../native-code/x3/x3-shared-03aae9.md), [handoff](../native-code/x3/x3-shared-03ac7c.md)
and [CPU experiment](../../../tools/parity/test_x3_intro_identity.py).

## Which write to follow

The active actor has direct page `$0CC8` with M8 and X8. `$03:AC79`
sets bit one at `$1FFF`. The next stores select `$09DA/$09DB = 04/00`,
write 28 to `$1FD2` and `$09FF` and clear `$1F22`. Command `$80`,
then `$9E`, goes to `$0A7B`. The player with direct page `$09D8`
loads action `$1E`, clears the command and reaches step two. All
{m['switchWrites']} writes agree in order with the CPU experiment.
BizHawk's write callback reports the next PC. For example, `$03:AC7C`
is the PC logged for the store by `$03:AC79`.

| Frame and observation point | Integer X, Y | X, Y fractions | Vertical velocity word |
| --- | --- | --- | --- |
| 16242 at `$03:AC7C` | 4415, 1711 | `$05`, `$C2` | `$0000` |
| 16242 at `$03:AC9D` | 4464, 1504 | `$05`, `$C2` | `$0000` |
| 16242 after `$04:B5A7` | 4464, 1520 | `$05`, `$C2` | `$0000` |
| 16243 at the end | 4464, 1521 | `$05`, `$02` | `$FFC0` |
| 16244 at the end | 4464, 1521 | `$05`, `$82` | `$FF80` |

The new coordinates replace the integer words and preserve the low
fractional bytes. The correction accepts 1504 + 16 below the word 1536
at `$1E6A`. The subsequent vertical acceleration is `$40`. Dropping the
fraction changes the first fall. From 16242 through 16324 all {drop['actorFields']}
field comparisons agree at frame end and again on the next main
dispatch. Each pass checks integer and fractional position, velocity,
gravity, both player action bytes, both worker states and `$1F18`.
The order finishes at Y {drop['landingY']} with the player in action zero,
step two. The test supplies the actor state and the original ceiling
edit before the measured handoff. It does not simulate the whole stage.

## Loader suspensions and spin-loop samples

The task for resource `$81` runs {jobs['grants']} times. The other job
occupies eight grants. From 16244 through 16260 the loader suspends
17 times at `$00:818F`. The [checkpoints](zero.json) record the
cumulative `$00:8187` polls and remaining word at `$FB`. Replay feeds
only those interruption boundaries to the probe. The two return stacks
remain separate. The CPU recovers every remaining count, starting at
6,130 and ending at ten. The two paths `$00:B762` and `$00:B7DD`
account for 392 and 1,175 checks respectively. Without interruptions
the same resource takes three grants. The replay validates the response
to the observed schedule. It does not predict interrupt timing.

The long window has two split visits. On 17666 and 17984 the actor scan
reaches `$00:D970` after the reader returns. Each next frame reaches
`$00:8D72`, then the meter, with the same visit and read counts as the
preceding frame. This narrows the boundary to the object or event scan.
The callbacks do not identify the exact interrupted instruction.

## Meter and forced blank

The observer checked {m['writes']:,} writes to selected bus aliases. In
{m['flaggedCycles']:,} meter updates from the switch through the last
actor pass, `$03:9011` sets bit seven of 28, `$03:9077` restores 28,
and the indirect store at `$03:90BF` writes 28 again. The instantaneous
value `$9C` includes a flag. Sampling it as a new HP total is incorrect.

At the final player pass the directly observed `$09D9 = 2` bypasses
`$04:80C5`. `$1FD4` is zero, `$1F22` is zero and capacity remains 28.
The [phase-six control](../../../tools/parity/test_x3_title_exit.py)
matches {fade['grantFields']} fields across **all 31 fade grants**.
The brightness byte becomes `$80` on 18379 and stays there on 18380.
The title index changes to two on 18381, clearing player phase and HP.
This extends the earlier 13-grant observation.

## Reproduce from private runs

Each window compares an uninterrupted power-on run with another paused
after every frame. BizHawk 2.11 on Linux used BSNESv115+, CX4, Lua 5.4,
muted sound and Xvfb without MIT-SHM. Throttle was on at 100% with
zero frame skip. Every pair agrees on WRAM, VRAM, CGRAM, OAM, APURAM,
PNG bytes and decoded RGBA. The windows overlap. Their {report['pairs']:,}
pairs represent {report['distinctFrames']:,} distinct frames. The
entire meter window also agrees with the earlier exit trace on the five
domain hashes and PNG bytes. Counts of X11 BadMatch warnings are shown
in continuous and paused order.

| Window | Pairs | Execution callbacks per run | Cross-check | BadMatch | Waterbox mismatches |
| --- | ---: | ---: | --- | --- | ---: |
{table}

Use a fresh directory outside Git. `$REFERENCE` holds the earlier
[exit pair](exit.md). Configure the project X3 image for the CPU tests.
Run the command without `--capture` for a read-only check. Add `--write`
to regenerate these two documents. Keep every private input, log,
state and image outside Git.

```sh
python -B tools/parity/linux_x3_attract_zero.py --reference "$REFERENCE" \\
  --meter "$OUT/meter" --jobs "$OUT/jobs" --drop "$OUT/drop" --fade "$OUT/fade" \\
  --capture --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
```

The paired passes measure repeatability and compare selected CPU
effects. They do not establish whole-scene parity with XSharp.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for k in (*WINDOWS, "reference"):
        parser.add_argument("--"+k, required=True, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    for k in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+k, type=Path)
    parser.add_argument("--timeout", type=int, default=4200)
    args = parser.parse_args()
    paths = {k: private(getattr(args, k)) for k in WINDOWS}
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("Provide --emulator, --rom and --cx4")
        require(len(set(paths.values())) == len(paths) and not any(p.exists() for p in paths.values()),
                "Use distinct new output directories")
        for key, window in WINDOWS.items():
            title.capture(paths[key], args.emulator, args.rom, args.cx4, args.timeout, window=window, script=render)
    data = verify(paths, args.reference)
    for name, text in (("zero.md", describe(data)), ("zero.json", json.dumps(data, indent=2)+"\n")):
        output = title.DEST/name
        if args.write:
            output.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(output.read_text(encoding="utf-8") == text, f"Changed {name}")
    print(f"Verified {data['pairs']} frame pairs over {data['distinctFrames']} distinct frames")


if __name__ == "__main__":
    main()
