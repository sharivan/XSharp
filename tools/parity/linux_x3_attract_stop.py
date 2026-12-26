"""Observe X3's first cold-start attract scene until the actual exit, without exporting inputs."""
from hashlib import sha256
import json

import linux_x3_attract as title
from linux_movie_audit import require

SITES = (*title.SITES, 0x008D63, 0x008D57, 0x008D97, 0x008DB7, 0x008DE1, 0x008DFA)
BYTES = dict(title.BYTES, counter=0x18401, cadence=0x1F32, mask=0x1F33, gate=0x1F24,
             other=0x1F37, exit=0x1F36, done=0x1F1C)
WORDS = dict(title.WORDS, cursor=0x18408, oldSeed=0x18402, before=0xA10, rise=0xA12)
LIMIT = 23500
POST = 12
EXIT = title.Window(SITES, BYTES, WORDS, LIMIT, POST, stop=0x008DFA)


OWNED = dict(state=0x7F8400, counter=0x7F8401, logic=0x09CC, stage=0x1FAE, cp=0x1FB5)
PAIRS = dict(cursor=0x7F8408, oldSeed=0x7F8402, buttons=0x0A0E, before=0x0A10, rise=0x0A12, seed=0x09D6)


def check_reader(states, image, *, game="X3"):
    """Carry the native reader across every observed pair of calls on X2 or X3."""
    import native_attract_inputs as native
    require(game in ("X2", "X3"), "Expected a bus with execution callbacks")
    report = native.catalogue(game, image)
    p = native.PROFILES[game]
    owned = dict(OWNED, logic=p.clock, stage=p.stage, cp=p.checkpoint)
    resume = "008F9A" if game == "X2" else "008D63"
    entry = f"{p.entry:06X}"
    cpu = native.load(image, report, 0)
    count = 0
    fields = 0
    seed_changes = 0
    pairs = 0
    waiting = None
    first = None
    for row in states:
        site = row["site"]
        if site == entry:
            require(waiting is None and row["gate"] == 0, "Nested or blocked input read")
            if not count:
                first = row
                for k, address in owned.items():
                    cpu.put(address, row[k])
                for k, address in PAIRS.items():
                    cpu.put(address, row[k], 2)
            else:
                seed_changes += cpu.word(p.random) != row["seed"]
                # The prior call left $09CC at the start of an update.
                cpu.put(p.clock, (cpu.byte(p.clock)+1) & 255)
                cpu.put(p.random, row["seed"], 2)
            count += 1
            require(row["reads"] == count and row["phase"] == 4, "Unexpected input phase or call count")
            waiting = row
        elif site == resume:
            require(waiting is not None and row["visit"] == waiting["visit"] and
                    row["reads"] == count and row["frame"] == waiting["frame"], "Unpaired input return")
            cpu.run(p.entry, limit=300)
            pairs += cpu.word(0x7F8408) != waiting["cursor"]
            waiting = None
        else:
            require(waiting is None, "Unexpected event inside the input call")
            continue
        for group, read in ((owned, cpu.byte), (PAIRS, cpu.word)):
            for k, address in group.items():
                require(read(address) == row[k],
                        f"Reader mismatch at frame {row['frame']}, call {count}, {site}, {k}")
                fields += 1
    require(waiting is None and count == report["visits"] and cpu.byte(0x7F8400) == 4 and
            cpu.word(0x7F8408) == report["pairBytes"] and cpu.word(p.random) == first["seed"] and
            native.controller(cpu, p) == (0, 0, 0), "Unfinished input stream")
    return dict(calls=count, terminalCursor=cpu.word(0x7F8408), terminalCounter=cpu.byte(0x7F8401),
                cursorChanges=pairs, seedChanges=seed_changes, recovery=first["seed"],
                # All entry fields on the first call and each subsequent entry seed were supplied.
                verified=fields-len(owned)-len(PAIRS)-(count-1))


def historical_prefix(member, folder):
    reference = json.loads((title.DEST/"movie.json").read_text(encoding="utf-8"))
    n = reference["frames"]
    first = reference["loader"]
    last = reference["reader"][1]
    require(member["frames"][:n] == list(range(first, last+1)), "Changed first title interval")
    allowed = {"end"} | {f"{address:06X}" for address in title.SITES}
    rows = [",".join(title.COLUMNS)]
    rows.extend(",".join(str(row[field]) for field in title.COLUMNS) for row in member["states"]
                if row["frame"] <= last and row["site"] in allowed)
    digests = {"states.csv": sha256(("\n".join(rows)+"\n").encode("ascii")).hexdigest().upper()}
    for name in ("progress.csv", "domains.csv"):
        with (folder/name).open("rb") as f:
            checksum = sha256(next(f))
            for line in f:
                if int(line.split(b",", 1)[0]) > last:
                    break
                checksum.update(line)
        digests[name] = checksum.hexdigest().upper()
    require(digests == reference["hashes"], "Changed short reference state, pre-roll or memory")
    for i, kind in enumerate(("png", "rgba"), 1):
        hashes = "".join(v[i] for v in member["visual"][:n])
        require(sha256(hashes.encode("ascii")).hexdigest() == reference[kind+"ListSha256"],
                "Changed short image reference")
    return n


def continuous_entry(image, states, inherited):
    from test_x3_attract_entry import Visits
    from test_x3_title_transition import Logo

    class Chained(Visits):
        started = False
        first = None

        def __contains__(self, pc):
            p = self.p
            if pc == 0x8BE1:
                self.started = True
            if not self.started:
                if pc == 0x89EC:
                    require((p.word(0xD6), p.byte(0x1FAE), p.byte(0x39)) == (1279, 17, 6),
                            "Changed opening boundary")
                return False
            if pc == 0x0588B2 and self.first is None:
                self.first = {k: p.byte(a) for k, a in OWNED.items()}
                self.first.update({k: p.word(a) for k, a in PAIRS.items()})
            return super().__contains__(pc)

    p = Logo(image, old_top=inherited["savedY"], clock=inherited["logic"],
             seed=inherited["seed"], state=inherited["state"])
    # No producer for the unused bytes of old work RAM is assumed.
    p.put(0x7F8401, states[0]["counter"])
    p.put(0x7F8402, states[0]["oldSeed"], 2)
    trace = Chained(p)
    p.run(0x8864, stop=trace, limit=4000000, hooks=p.hooks)
    first = next(r for r in states if r["site"] == "0588B2")
    require(trace.first == {k: first[k] for k in (*OWNED, *PAIRS)}, "Changed initial reader boundary")
    last = {r["visit"]: r for r in states if r["site"] == "end" and r["visit"] < 183}
    require(len(trace.visits) == 183 and set(last) == set(range(-1, 183)), "Incomplete checkpoint")
    checked = sum(title.match_visit(row, last[i], i) for i, row in enumerate(trace.visits))
    require(trace.visits[0]["camera"][0] == last[0]["savedY"] == 1279, "Incorrect inherited camera byte")
    return checked+1


def check_exit(states):
    by_site = {f"{pc:06X}": [] for pc in SITES}
    by_site["end"] = []
    for row in states:
        by_site[row["site"]].append(row)
    ends = {r["frame"]: r for r in by_site["end"]}
    dispatch = by_site["008BE1"]
    readers = by_site["0588B2"]
    require(len(dispatch) == 6594 and [r["visit"] for r in readers] == list(range(176, 6593)) and
            all(dispatch[r["visit"]]["frame"] == r["frame"] for r in readers), "Missing input or dispatch")
    require(not by_site["008D57"] and not by_site["008DB7"] and
            all(not any(row[k] for k in ("gate", "cadence", "mask", "other", "exit", "done"))
                for row in readers), "Unexpected alternate update or input suppression")
    pauses = sorted(set(range(readers[0]["frame"], readers[-1]["frame"]+1))-{r["frame"] for r in readers})
    require(pauses == [17667, 17985] and readers[0]["frame"] == 11930, "Changed video intervals")
    gaps = []
    for frame in pauses:
        before, here = ends[frame-1], ends[frame]
        require((before["task"], here["task"]) == (3, 2) and before["seed"] != here["seed"] and
                all(before[k] == here[k] for k in ("visit", "reads", "logic", "video", "counter", "cursor")),
                "Expected a continued task with no next dispatch yet")
        gaps.append(dict(frame=frame, afterRead=here["reads"], visit=here["visit"]))
    tail = [r for r in states if r["frame"] >= readers[-1]["frame"] and r["site"] != "end"]
    require([r["site"] for r in tail] ==
            ["008BE1", "0588B2", "008D63", "008D97", "008BE1", "008DE1", "008DFA"],
            "Different exit path")
    require([r["frame"] for r in tail] == [18348]*4+[18349]*3 and
            [r["state"] for r in tail] == [2, 2, 4, 4, 4, 4, 4] and
            [r["logic"] for r in tail] == [197, 197, 197, 198, 198, 198, 200] and
            all(r["hp"] == 28 and r["exit"] == 0 and r["done"] == 0 for r in tail),
            "Wrong playback stop, HP or exit condition")
    require(ends[18348]["phase"] == 6 and ends[18349]["phase"] == ends[18349]["index"] == 0 and
            ends[18361]["level"] == 8 and all(ends[f]["reads"] == 6417 for f in range(18348, 18362)),
            "Unexpected phase after termination")
    require(tail[2]["seed"] == tail[2]["oldSeed"] and tail[3]["seed"] != tail[2]["seed"] and
            all(not any(r[k] for k in ("buttons", "before", "rise")) for r in tail[2:]),
            "Unexpected terminal controller words or seed")
    return dict(gaps=gaps, visits=len(dispatch), first=readers[0]["frame"], finalRead=tail[1]["frame"],
                exitFrame=tail[-1]["frame"], terminalHp=tail[-1]["hp"], changedSeed=tail[3]["seed"],
                activeFrames=tail[1]["frame"]-readers[0]["frame"]+1,
                transitions={k: title.changes(list(ends.values()), k) for k in ("phase", "state", "hp")})


def check(run, image, folder):
    from linux_x3_attract_intro import handoff
    from test_x3_title_exit import exit_path
    intro = json.loads((title.DEST/"intro.json").read_text(encoding="utf-8"))
    link = handoff(run)
    require(link == intro["handoffSha256"], "Changed shared frame at the loader")
    states = run["states"]
    tail = exit_path(image)
    require((tail.byte(0x1FD2), tail.byte(0x09FF), tail.byte(0x1FFF)) == (28, 28, 2)
            and 0x04DBC1 not in tail.trace and 0x039077 in tail.trace, "Changed active-player control")
    fields = ("task", "level", "index", "init", "phase", "logic", "state")
    grants = [tuple(r[k] for k in fields) for r in states if r["site"] == "end" and r["frame"] >= 18349]
    require(tail.clock == [(0x8DE1, 199), (0xD970, 200)] and len(grants) == 13 and
            grants == tail.grants[:13], "Changed final task, clock or fade")
    return dict(fadeFields=len(fields)*len(grants), handoffSha256=link, prefixFrames=historical_prefix(run, folder),
                comparedFields=continuous_entry(image, states, intro["received"]),
                **check_exit(states), **check_reader(states, image))


def verify(base):
    return title.verify_window(base, EXIT, check)


def describe(data):
    require(data["calls"] == 6417 and data["activeFrames"] == 6419 and data["comparedFields"] == 3294 and
            data["verified"] == 134747 and data["terminalCursor"] == 794 and data["terminalCounter"] == 0 and
            data["seedChanges"] == 6416 and data["recovery"] == 63522 and data["changedSeed"] == 59402,
            "Review the natural end of playback")
    return f"""# X3 first demo through its natural exit

On the USA revision, the first demo in stage 00, checkpoint 1, consumes
**6,417 reader calls in 6,419 video frames**, counting both endpoints.
The two gaps are continuations of a running task. The trace contains
no new dispatcher call in either gap, no execution of the cadence skip
at `$00:8D57` and no blocked call at `$00:8D5A`. Do not advance the input
cursor just because a new image is available.

| Video frame | Reader count | Observation |
| ---: | ---: | --- |
| 11594 | 0 | Enter `$00:89EC` with the prior word `$04FF` |
| 11930 | 1 | First `$05:88B2` call, zero-based dispatch visit 176 |
| 17667 | 5737 | Visit 5912 finishes, task byte changes from 3 to 2 |
| 17985 | 6054 | Visit 6229 finishes, task byte changes from 3 to 2 |
| 18348 | 6417 | Input reader stops. Visit 6592 selects phase six |
| 18349 | 6417 | Visit 6593 runs `$00:8DE1` then `$00:8DFA` and clears the title index |
| 18361 | 6417 | Twelve more frames without another read, brightness shadow 8 |

At both gaps the video byte at `$09CB`, logic clock at `$09CC`, repeat
counter and cursor stay unchanged from the previous frame end. The RNG
word changes. The two gaps alone do not identify the slow instruction.

## Exit order

- At the [last call](../native-code/x3/x3-service-0588b2.md), state two
  becomes four, the byte counter reaches zero, the word cursor reaches
  794 and the three controller words clear. The saved RNG word `$F822`
  is visible at `$00:8D63`. It has already changed to `$E80A` at `$00:8D97`
  on the same video frame. Compare at the return site to test restoration.
- The [scene dispatcher](../native-code/x3/x3-service-0089f3.md) selects
  phase six with 28 HP remaining and zero in `$1F36` and `$1F1C`. The next
  visit sees reader state four. It takes the shared [exit](../native-code/x3/x3-shared-0084ca.md)
  without requiring either a death or an external completion flag.
- A separate CPU replay uses the real table and loader. The first
  captured input boundary supplies eleven fields. Subsequent entries
  supply only the intervening game RNG. The probe carries its own cursor,
  state, counter and controller words, and advances the byte clock once
  between calls. It checks {data['verified']:,} other field values at
  entry and return. All 6,416 intervening seed values differ from the
  preceding return. This does not independently simulate the intervening
  enemy or player updates.

The final scheduler visit advances the clock twice. The INC at
`$00:8DE1` produces 199. The [actor scan](../native-code/x3/x3-event-dispatch.md)
then increments it at `$00:D970` to 200. An isolated phase-six control
with an empty actor pool and an active player reproduces the two
increments, cancellation of the words at `$60` and `$70`, and the [fade](../native-code/x3/x3-shared-008641.md).
It matches {data['fadeFields']} clock, task, playback and brightness values
on the first 13 grants from frames 18349–18361. The control reaches
forced blank on grant 31, beyond the captured interval.

In this control, player phase `$09D9 = 2` bypasses
[`$04:80C5`](../native-code/x3/x3-service-04b645.md). Meter mode
`$1F22 = 0` therefore clamps 28 HP against an unchanged capacity of 28.
Setting the player phase to zero calls `$04:DBA6` and rebuilds capacity
as 16 plus twice the population count of `$1FD4`. With an empty mask,
mode zero clamps HP to 16. Supplying meter mode two would leave 28 HP
against a capacity of 16 and hide that difference. Player phase, mask,
identity, capacity and meter mode are supplied outside this capture.

## Connection to the earlier tests

The first {data['prefixFrames']} frames match the [short test](movie.md)
after projection to its four callback sites and field set. The verifier
also checks its pre-roll, memory and image hashes. Frame 11594 is shared
with the [opening capture](intro.md). The loader and frame-end fields,
five memory hashes and image hashes agree at that boundary.

A second CPU check runs from the opening selector through the first
seven reader calls with a continuous scheduler stack. It uses the
preceding scene's observed inputs and two old work areas from the
loader boundary. All {data['comparedFields']:,} fields across 183 visits
agree, including the inherited high byte of `$D6` that the shorter CPU
test left unspecified. This comparison uses task visits and still makes
the synthetic grants and device assumptions described in the opening
test. Neither comparison injects the demo into XSharp.

{title.reproduction(data, "stop", "XSHARP_TEST_X3_EXIT_PAIR")}
"""


if __name__ == "__main__":
    title.run_cli(__doc__, "exit", 2700, EXIT, verify, describe)
