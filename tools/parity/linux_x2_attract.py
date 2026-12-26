"""X2 USA, clock and natural exit of the first title demo."""
import linux_movie_audit as audit
import linux_x3_attract as title
from linux_movie_audit import require

SITES = (0x008C2C, 0x008E21, 0x008E57, 0x008E98, 0x008F75, 0x008F8F, 0x00E28B,
         0x008F9A, 0x008FCE, 0x008FEE, 0x009015, 0x00902E)
BYTES = dict(task=0x30, loader=0x40, map=0x50, light=0x70, level=0xB4, family=0x38,
             index=0x39, init=0x3A, phase=0x3B, sub=0x3C, video=0x9CB, logic=0x9CC,
             stage=0x1FAD, cp=0x1FB4, skip=0x1FB5, player=0x9D8, action=0x9DA, step=0x9DB,
             hp=0x9FF, maximum=0x1FD1, state=0x18400, counter=0x18401, ready=0x1CF8,
             objectId=0x1D02, cadence=0x1F32, mask=0x1F33, gate=0x1F24, other=0x1F37,
             exit=0x1F36, done=0x1F1C, flag=0x1F39, selector=0xFFC7)
WORDS = dict(x=0x09DD, y=0x09E0, seed=0x09D6, buttons=0x0A0E, before=0x0A10, rise=0x0A12,
             cursor=0x18408, oldSeed=0x18402, savedY=0xD6, left=0x1E5D, top=0x1E60)
DEMO = title.Window(SITES, BYTES, WORDS, 32000, 12, stop=0x00902E, anchor=0x008C2C,
                    dispatch=0x008E21, reader=0x00E28B, game="X2", arm_at=1)


# Compare the last end sample of a visit. The loader can still be running
# when a long visit crosses a video frame. Exclude NMI and task fields,
# presentation state and the pre-existing selector.
START_BYTES = ("init", "phase", "sub", "logic", "stage", "cp", "skip", "action", "step", "hp", "maximum",
               "state", "counter", "ready", "objectId", "flag")
START_WORDS = ("x", "y", "seed", "cursor", "oldSeed", "savedY", "left", "top")


def check_entry(rows, image):
    from test_x2_demo_route import demo_visits
    first = rows[0]
    enter = {r["visit"]: r for r in rows if r["site"] == "008E21"}
    ends = {r["visit"]: r for r in rows if r["site"] == "end"}
    require(first["site"] == "008C2C" and first["frame"] == 5383 and
            [(enter[n]["frame"], ends[n]["frame"]) for n in (0, 1, 175, 176, 301)] ==
            [(5432, 5434), (5435, 5509), (5683, 5683), (5684, 5684), (5809, 5809)],
            "Different setup or first 126 reader visits")
    inherited = tuple(first[k] for k in ("counter", "oldSeed", "savedY"))
    require((first["logic"], first["seed"], *inherited) == (228, 3835, 61, 15696, 2048),
            "Unexpected inherited WRAM before the demonstration")
    visits = demo_visits(image, 301, clock=first["logic"], seed=first["seed"],
                         video=lambda n: enter[n]["video"], inherited=inherited)
    total = 0
    for i, p, trace in visits:
        row = ends[i]
        require(trace.count(0xE28B) == int(i >= 176), "Unexpected input call in setup")
        for names, addr, get in ((START_BYTES, BYTES, p.byte), (START_WORDS, WORDS, p.word)):
            for k in names:
                offset = addr[k]
                actual = get(offset if offset < 0x2000 else 0x7E0000+offset)
                require(actual == row[k], f"Changed X2 entry {k} at visit {i}")
                if (k in ("logic", "counter", "oldSeed") and i < 176) or (k in ("seed", "savedY") and not i):
                    continue
                total += 1
    require(total == 6718, "Missing X2 setup fields")
    return dict(first=first["frame"], loader=enter[0]["frame"], setupFields=total, firstInput=enter[176]["frame"],
                readyEnd=ends[175]["frame"], finalEntrySample=ends[301]["frame"])


def gaps(rows):
    calls = [r["frame"] for r in rows if r["site"] == "00E28B"]
    require(calls and calls == sorted(set(calls)), "Repeated input call on one video frame")
    dispatch = {r["frame"] for r in rows if r["site"] == "008E21"}
    ends = {r["frame"]: r for r in rows if r["site"] == "end"}
    missed = sorted(set(range(calls[0], calls[-1]+1))-set(calls))
    stable = ("visit", "reads", "phase", "state", "counter", "cursor", "oldSeed")
    for frame in missed:
        require(frame not in dispatch and all(ends[frame][k] == ends[frame-1][k] for k in stable),
                f"Playback advanced on an apparent gap at {frame}")
    return calls, missed


def check_exit(rows, image):
    from test_x2_demo_route import terminal_visits
    ends = {r["frame"]: r for r in rows if r["site"] == "end"}
    calls, missed = gaps(rows)
    require((calls[0], calls[-1], len(calls), len(missed)) == (5684, 11560, 5833, 44) and
            list(ends) == list(range(5383, 11574)), "Different first X2 playback")
    branch = [r for r in rows if r["site"] in ("008FCE", "009015", "00902E")]
    require([(r["frame"], r["site"], r["phase"], r["logic"]) for r in branch] ==
            [(11560, "008FCE", 4, 38), (11561, "009015", 6, 38), (11561, "00902E", 6, 40)],
            "Unexpected final visit or no phase-six exit")
    last = [r for r in rows if r["site"] in ("00E28B", "008F9A") and r["frame"] == calls[-1]]
    require([(r["site"], r["state"], r["counter"], r["cursor"], r["seed"]) for r in last] ==
            [("00E28B", 2, 1, 620, 8509), ("008F9A", 4, 0, 622, 36590)], "Changed terminal cursor")
    source = last[0]
    require((source["logic"], source["hp"], source["exit"], source["done"]) == (37, 2, 0, 0),
            "Changed terminal inputs")
    checked = 0
    for i, p, _ in terminal_visits(image, clock=source["logic"], seed=source["seed"],
                                   hp=source["hp"], flag=source["exit"]):
        end = ends[11560+i]
        for fields, addresses, read in ((("index", "init", "phase", "sub", "logic", "state", "counter"), BYTES, p.byte),
                                        (("cursor", "oldSeed", "seed", "buttons", "before", "rise"), WORDS, p.word)):
            for key in fields:
                address = addresses[key]
                require(read(address if address < 0x2000 else address+0x7E0000) == end[key],
                        f"Changed terminal {key} at visit {i}")
                checked += 1
    require(checked == 26, "Incomplete terminal control")
    require([(ends[n]["level"], ends[n]["logic"], ends[n]["task"]) for n in range(11561, 11574)] ==
            [(14-k//2, 40, 2) for k in range(13)], "Different ending brightness or clock")
    return dict(lastReader=calls[-1], active=calls[-1]+1-calls[0], gaps=missed, lastFields=checked,
                terminalHp=source["hp"], nextSeed=ends[calls[-1]]["seed"])


def check(run, image, folder):
    from linux_x3_attract_stop import check_reader
    rows = run["states"]
    return dict(**check_entry(rows, image), **check_exit(rows, image), **check_reader(rows, image, game="X2"))


def verify(base):
    return title.verify_window(base, DEMO, check)


def describe(data):
    require((data["calls"], data["active"], data["verified"], data["setupFields"], data["lastFields"],
             data["terminalCounter"], data["terminalCursor"], data["recovery"], data["nextSeed"]) ==
            (5833, 5877, 122483, 6718, 26, 0, 622, 0x8EEE, 0xAC9A), "Review the X2 demo receipt")
    return f"""# X2 from the opening copy to the end of the first demo

On the USA cartridge, the first demonstration uses **stage 00, checkpoint
two**. From frame {data['firstInput']} through {data['lastReader']} there
are {data['active']:,} video frames and {data['calls']:,} input calls.
The {len(data['gaps'])} frames without a new call preserve the dispatch
index, logical input state, count, cursor and saved seed. Use the reader
counter to align input. A frame number alone will drift. See the
[list of gaps](x2-playback.json) and [reader study](x2.md).

| Frame or inclusive range | Zero-based `$00:8E21` visit | Observed event |
| --- | ---: | --- |
| 5383 | before | `$00:8C2C` starts the copy with clock 228 and seed `$0EFB` |
| 5432–5434 | 0 | Initialization sets the checkpoint to two |
| 5435–5509 | 1 | `$00:8E98` loads the seed, camera top ends at −256 |
| 5510–5517 | 2–9 | Eight camera steps bring the top to zero |
| 5518 | 10 | The player appears at (7304, 0) |
| 5519–5683 | 11–175 | READY sequence leaves phase four and `$1F39 = 1` |
| 5684 | 176 | First `$00:E28B`. The reader sets the clock and saves `$8EEE` |
| 5809 | 301 | Player (7304, 736), camera (7168, 544), seed `$B261` |
| 11560 | 6008 | Last call returns with state four and cursor 622 |
| 11561 | 6009 | `$00:9015` starts at clock 38. `$00:902E` sees 40 and 2 HP |
| 11573 | no new visit | Brightness shadow eight, no further reader calls |

## What the CPU comparison measures

[The setup control](../../../tools/parity/test_x2_demo_route.py)
uses the measured clock, seed, residual count, old seed and saved camera
word from the entry callback. It compares the last frame-end sample of
each visit through 301. All {data['setupFields']:,} checks agree after
excluding the inherited fields until their first replacement. The
external video clock, selector, worker states and brightness are outside
this comparison. Graphics work and queue draining use controlled inputs.

The [reader](../native-code/x2/x2-shared-008fdb.md) is executed from
the project image across the whole stream. The comparison checks
{data['verified']:,} values at entry and return, excluding the first
inputs and the {data['seedChanges']:,} subsequent seeds provided by
gameplay. These are separate tests and their totals overlap.

On the final visit the caller enters `$00:E28B` with clock 37, seed
`$213D`, cursor 620 and count one. At `$00:8F9A` the saved seed is
restored. At `$00:8FCE` it has already changed to `$AC9A` and the
clock is 38. The independent two-pass control checks {data['lastFields']}
more values with empty actor pools and external player, camera, map and
OAM work omitted. It predicts the second increment pair even without a
reader on visit 6009. Frame-end brightness drops every other frame for
the 13 recorded exit samples.

{title.reproduction(data, '', 'XSHARP_TEST_X2_TITLE_PAIR', 'X2')}
"""


if __name__ == "__main__":
    title.run_cli(__doc__, "x2-playback", 4200, DEMO, verify, describe)
