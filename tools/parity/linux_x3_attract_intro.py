"""Measure the X3 title selector, opening task and return to the attract loader."""
from hashlib import sha256
import json

import linux_x3_attract as title
from linux_movie_audit import require

SITES = (0x008913, 0x00891E, 0x008928, 0x008935, 0x00893F, 0x008944, 0x00897C,
         0x0089A8, 0x0089BE, 0x0089D0, 0x078000, 0x0780CC, 0x0780E4, 0x0780EA,
         0x0780F5, 0x078111, 0x07814F, 0x078165, 0x07816E, 0x0089E0, 0x0089EC, 0x7E24AE)
BYTES = dict(title.BYTES, pending=0x1FDD, serial=0x1FDC, palette=0xA1, phase0=0xA18,
             phase1=0xA38, worker=0xA5E, hold=0xA5F, gate=0xD55, extra=0x1F18)
WORDS = dict(title.WORDS, vector=0x1FF8, layers=0xC1, mix=0xC9, main=0xB5, next=0xB9,
             scroll=0xB7, second=0xBB)
INTRO = title.Window(SITES, BYTES, WORDS, 13000, 0, stop=0x0089EC,
                     anchor=0x008913, dispatch=0x008913, reader=0x0780E4)


def handoff(member):
    """Identify the frame shared by two different observation windows."""
    site = next(r for r in member["states"] if r["site"] == "0089EC")
    index = member["frames"].index(site["frame"])
    end = next(r for r in member["states"] if r["site"] == "end" and r["frame"] == site["frame"])
    fields = [*title.BYTES, *title.WORDS]
    payload = [[r[k] for k in fields] for r in (site, end)]
    payload.extend([member["memory"][index], member["visual"][index]])
    return sha256(json.dumps(payload, separators=(",", ":")).encode("ascii")).hexdigest()


def events(states):
    sites = {f"{k:06X}": [] for k in SITES}
    sites["end"] = []
    for row in states:
        sites[row["site"]].append(row)
    return sites


def timeline(states):
    sites = events(states)
    ends = sites["end"]
    def sequence(k, first, count):
        require([r["frame"] for r in sites[k]] == list(range(first, first+count)), f"Changed interval at {k}")
    sequence("end", 10812, 783)
    for k, first, count in (("008935", 10812, 11), ("00893F", 10823, 1), ("008944", 10824, 1),
                            ("00897C", 10825, 1), ("0089BE", 10888, 150), ("0089D0", 11038, 1),
                            ("078000", 11039, 1), ("078111", 11178, 95), ("07814F", 11273, 163),
                            ("078165", 11436, 126), ("07816E", 11562, 1), ("0089E0", 11563, 1),
                            ("0089EC", 11594, 1)):
        sequence(k, first, count)
    require([(r["frame"], r["index"], r["init"]) for r in sites["008913"]] ==
            [(10812, 4, 0), (10888, 4, 2), (11563, 4, 4)], "Changed opening dispatch")
    require([r["site"] for r in states[:5]] == ["008913", "00891E", "008928", "008935", "end"],
            "Different first transition")
    require([r["savedY"] for r in states[:3]] == [1024]*3 and all(r["savedY"] == 1279 for r in states[3:]),
            "Expected the low-byte write between $8928 and the first $8935")
    require(all((r["logic"], r["seed"], r["state"]) == (200, 10478, 80) for r in states),
            "Inherited title fields changed")
    require([r["loader"] for r in sites["008935"]] == [1]+[2]*10 and sites["00893F"][0]["loader"] == 0,
            "Early task completion")
    screen = sites["00897C"][0]
    require([screen[k] for k in ("main", "scroll", "next", "second", "layers", "mix")] ==
            [0, 256, 0, 256, 0x1213, 0x6302], "Changed screen setup")
    require([r["hold"] for r in sites["078165"]] == list(range(126, 0, -1)) and
            all(r["loader"] == 2 for r in sites["078111"]), "Changed worker or countdown")
    require(title.changes(ends, "gate") == [[10812, 0], [11436, 1]] and
            title.changes(ends, "stage") == [[10812, 17], [11594, 0]], "Changed scene transition")
    for i, r in enumerate(sites["7E24AE"]):
        require(r["serial"] == i % 256 and r["vector"] == 0x24AE, "Changed IRQ ordering")
    irq = sites["7E24AE"]
    requests, returns = sites["0780E4"], sites["0780EA"]
    require(len(irq) == 277 and len(requests) == len(returns) == len(sites["0780CC"]) == 48,
            "Changed line request or IRQ count")
    require(all(a["reads"] == b["reads"] == i and b["pending"] == 1 and a["frame"] <= b["frame"]
                for i, (a, b) in enumerate(zip(requests, returns, strict=True), 1)), "Line consumption order")
    polls = sites["0780F5"]
    require([r["reads"] for r in polls if r["pending"] == 0] == list(range(1, 49)) and
            all(r["pending"] in (0, 1) for r in polls) and polls[-1]["vector"] == 0x23C0,
            "Missing release or IRQ restoration")
    retries = [r["reads"] for r in polls if r["pending"]]
    require(retries == [5, 20, 21, 22, 23, 27, 35, 36, 37], "Changed pending-upload retries")
    spans = {k: [rows[0]["frame"], rows[-1]["frame"], len(rows)] for k, rows in sites.items() if k != "end"}
    return dict(sites=spans, delayedPolls=retries, task40Grants=[11, 95],
                pendingAtIrq=[sum(r["pending"] for r in irq if r["serial"] % 2 == i) for i in (0, 1)],
                dispatch=[r["frame"] for r in sites["008913"]],
                changes={k: title.changes(ends, k) for k in ("family", "index", "init", "level", "gate", "vector")},
                received={k: states[0][k] for k in ("savedY", "logic", "seed", "state")},
                carriedY=sites["0089EC"][0]["savedY"])


def check(run, image, folder):
    from test_x3_title_transition import logo_path
    result = timeline(run["states"])
    first = result["received"]
    p = logo_path(image, first["savedY"], first["logic"], first["seed"], first["state"])
    expected = [(0, 4, 2, 0, 0), (4, 0, 0, 0, 0), (0, 4, 4, 0, 0), (0, 6, 0, 0, 0)]
    boundaries = (10887, 11038, 11562, 11594)
    checkpoints = {r["frame"]: r for r in run["states"] if r["site"] == "end"}
    checkpoints[11594] = next(r for r in run["states"] if r["site"] == "0089EC")
    for frame, row, mode in zip(boundaries, p.returns, expected, strict=True):
        q = checkpoints[frame]
        require(row[0] == mode == tuple(q[k] for k in ("family", "index", "init", "phase", "sub")) and
                row[1:] == tuple(q[k] for k in ("stage", "extra", "savedY", "logic", "seed", "state")),
                f"Changed opening boundary at frame {frame}")
    counts = {k: p.trace.count(int(k, 16)) for k in result["sites"] if k not in ("7E24AE", "0089EC")}
    counts["7E24AE"] = len(p.irq)
    require(p.pc == 0x89EC and p.d6_writes == [(0x8928, 0xD6, 255)], "Wrong synthetic handoff")
    result["cpuDifferences"] = {k: [n, result["sites"][k][-1]] for k, n in counts.items()
                                if result["sites"][k][-1] != n}
    return dict(**result, handoffSha256=handoff(run))


def verify(base):
    return title.verify_window(base, INTRO, check)



def describe(data):
    require(data["pendingAtIrq"] == [12, 48] and data["cpuDifferences"] == {
        "008935": [1, 11], "0780F5": [48, 57], "078111": [1, 95], "7E24AE": [96, 277]},
        "Review opening timing differences")
    return f"""# X3 opening before the first demo

At frame 10812 the old word at `$D6` is `$0400`. The [selector](../native-code/x3/x3-shared-008913.md)
sets `$3A` to two and stores a single byte at `$00:8928`. The first worker wait
already sees `$04FF`. The word stays there through entry to `$00:89EC`,
including the intervening bank-seven scene. The old high byte explains the
one unmatched field in the [short test](movie.md). It is not a camera target
at this point. See the [continuous run](exit.md) for the later owner.

| Observed CPU site | Frames, inclusive | Calls | Evidence |
| --- | --- | ---: | --- |
| `$00:8913` | 10812, 10888, 11563 | 3 | Byte offsets 0, 2 and 4 |
| `$00:8935` | 10812–10822 | 11 | First slot reports 1 once and 2 ten times |
| `$00:893F` | 10823 | 1 | Slot clear before list `$06:F571` |
| `$00:897C` | 10825 | 1 | Main and sub masks `$13` and `$12` |
| `$00:89BE` | 10888–11037 | 150 | Two active animation records |
| `$07:80E4` | 11039–11174 | 48 | Return from command five before processing the line records |
| `$7E:24AE` | 11039–11177 | 277 | Interrupt index increments modulo 256 |
| `$07:80F5` | 11041–11178 | 57 | 48 releases and nine busy polls |
| `$07:8111` | 11178–11272 | 95 | Slot still busy on every yield |
| `$07:814F` | 11273–11435 | 163 | Wait for `$0D55` |
| `$07:8165` | 11436–11561 | 126 | Countdown from 126 to one |
| `$07:816E` | 11562 | 1 | Restore family zero, index four, substate four |
| `$00:89EC` | 11594 | 1 | Stage still 17. It is zero by frame end |

The nine extra polls follow calls {", ".join(map(str, data['delayedPolls']))} at
`$07:80E4`, starting with call one. The pending byte is set at 12 even
and 48 odd handler entries. At the last poll the vector is already back
at `$7E:23C0`. The [expiry path](../native-code/x3/x3-shared-0088a2.md)
also clears `$1FDD`. Do not infer 48 distinct hardware transfers by counting
successful polls.

## CPU control

Start with the observed word, clock `$C8`, RNG `$28EE` and playback byte `$50`.
Run the reset copy and enter the main scheduler at `$00:8864`. All eleven
fields agree at each of the four handoffs at frames 10887, 11038, 11562
and the loader call on frame 11594. The CPU test checks the 8-bit store
again with four distinct high bytes and delayed worker controls.

The isolated worker retires on its own stack at the first opportunity.
The probe supplies one sample per line and the two halves of the IRQ on
each main grant while the vector is active. It sees one wait instead of
eleven at `$8935`, 48 polls instead of 57 at `$80F5`, one yield instead of
95 at `$8111` and 96 handler calls instead of 277. The remaining counted
sites agree. The synthetic run does not measure rendering time, CX4
arithmetic, Start interruption or XSharp scene behavior.

{title.reproduction(data, "intro", "XSHARP_TEST_X3_INTRO_PAIR")}
"""


if __name__ == "__main__":
    title.run_cli(__doc__, "intro", 2400, INTRO, verify, describe)
