"""Reconstruct the two admissions of checkpoint one on the first X1 demonstration."""
import linux_x1_attract as demo
import linux_x3_attract as title
from linux_movie_audit import require

FIRST = 12070
LAST = 14710
SLOTS = tuple(range(0x1D08, 0x1E08, 16))
BYTES = dict(demo.BYTES, marker1=0xFCFA, marker2=0xFC28, route=0x1F18,
             weapon=0xBDB, currentHi=0xBDF, block=0xC25, weaponMode=0xC03, repeatCount=0xC20,
             actionFlags=0xBC9, previousHi=0xBE1, riseHi=0xBE3)
WORDS = dict(demo.WORDS, previous=0x1E6A)
for j, d in enumerate(SLOTS):
    for k, offset in (("active", 0), ("mode", 1), ("action", 2), ("id", 10), ("parameter", 11)):
        BYTES[f"{k}{j}"] = d + offset
    for k, offset in (("x", 5), ("y", 8), ("ptr", 12)):
        WORDS[f"{k}{j}"] = d + offset
WINDOW = title.Window((), BYTES, WORDS, 15600, 0, game="X1", arm_at=FIRST)


def render(folder, mode, window=WINDOW):
    code = demo.render(folder, mode, window)
    for old, new in (("if family==0 and index==6 and stage==3 then started=true end",
                      f"if i=={FIRST} then started=true last={LAST} end"),
                     ("if active and last==0 and (index~=6 or family~=0) then last=i+0 end",
                      'assert(index==6 and stage==3 and family==0 and state==2,"Outside the first demo")')):
        require(code.count(old) == 1, "Changed observation template")
        code = code.replace(old, new)
    return code



RAPID = ("logic", "cursor", "counter", "buttons", "before", "rise", "weapon", "currentHi", "previousHi",
         "riseHi", "weaponMode", "repeatCount", "route", "hp", "block")


def check_fire(rows, image):
    from test_x1_attract_edges import rapid_trace
    stepped = rapid_trace(image)
    require([r["frame"] for r in stepped] == list(range(12184, 12386)), "Wrong hold length")
    for sample in stepped:
        t = sample["frame"]
        for k in RAPID:
            require(sample[k] == rows[t][k], f"Fire Wave field {k} differs at {t}")
    active = [rows[t] for t in range(12184, 12386)]
    skipped = [r["frame"] for r in active if r["route"]]
    require(skipped == list(range(12275, 12284)) and
            [r["frame"] for r in active if r["action"] == 0x18] == skipped, "Changed recovery interval")
    charge = title.changes(active, "weaponMode")
    gains = title.changes(active, "hp")
    require(charge == [[12184, 0], [12218, 3], [12297, 2], [12375, 1]]
            and gains == [[12184, 30], [12279, 31], [12283, 32]], "Changed charge or health timing")
    control = rapid_trace(image, hold=False)
    pulses = [r["frame"] for r in stepped if r["raw"] != r["rise"]]
    early = [r["frame"] for r in control if r["raw"] != r["rise"]]
    stop = next(r["frame"] for r in control if r["weaponMode"] == 1)
    require(pulses == list(range(12191, 12376, 2)) and len(early) == 88 and stop == 12366,
            "Recovery control did not distinguish the two paths")
    return dict(visits=len(active), fields=len(RAPID)*len(active), extra=len(pulses),
                charge=charge, hp=gains, recovery=[skipped[0], skipped[-1]], noRecoveryEnd=stop,
                noRecoveryPulses=len(early))


def check_checkpoint(rows, image):
    from test_x1_attract_edges import checkpoint_trace
    ordered = list(rows.values())
    changes = title.changes(ordered, "marker1")
    require(changes == [[FIRST, 0], [13716, 1], [14007, 0], [14602, 1], [14678, 0]] and
            title.changes(ordered, "marker2") == [[FIRST, 0]] and
            title.changes(ordered, "cp") == [[FIRST, 0], [14678, 1]], "Changed checkpoint or reservation order")
    used = set()
    active = []
    for r in ordered:
        t = r["frame"]
        slots = [j for j in range(len(SLOTS)) if r[f"ptr{j}"] == 0xFCFA and r[f"active{j}"]]
        require(len(slots) == r["marker1"], f"Unpaired checkpoint slot at {t}")
        if slots:
            j, = slots
            used.add(j)
            require([r[f"{k}{j}"] for k in ("id", "parameter", "x", "y", "action")] == [11, 1, 8016, 1392, 0]
                    and r[f"mode{j}"] == int(t not in (13716, 14602)) and r["x"] <= 8016,
                    f"Wrong checkpoint event at {t}")
            active.append(t)
    require(used == {2} and len(active) == 367, "Expected two reservations at $1D28")
    trace = checkpoint_trace(image)
    # The isolated CPU claims two preceding events first. Match the third slot by
    # reservation, without confusing the mode byte with the title state.
    names = dict(cp="cp", claim="marker1", slot="active2", init="mode2", axis="action2")
    for t, sample in trace.items():
        r = rows[t]
        require((sample["x"], sample["y"], sample["left"]) == (r["x"], r["y"], r["left"]),
                f"Different supplied coordinates at {t}")
        for source, target in names.items():
            require(sample[source] == r[target], f"Changed marker field {target} at {t}")
    require(len(trace) == 8 and [k for k, v in trace.items() if v["written"]] == [14678] and
            [rows[t]["x"] for t in (14677, 14678)] == [8014, 8018],
            "Different threshold crossing")
    return dict(markerChanges=changes, slot=SLOTS[2], reservedFrames=len(active),
                samples=len(trace), fields=len(names)*len(trace), checkpointFrame=14678)


def check(run, image, folder):
    rows = {r["frame"]: r for r in run["states"]}
    require(list(rows) == list(range(FIRST, LAST+1)) and
            all((r["state"], r["family"], r["index"], r["stage"]) == (2, 0, 6, 3) for r in rows.values()),
            "Truncated checkpoint observation")
    return dict(fire=check_fire(rows, image), checkpoint=check_checkpoint(rows, image))
