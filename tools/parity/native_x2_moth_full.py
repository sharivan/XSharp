"""ENG-20261229-05. Predict the complete X2 USA Moth entrances and scheduler continuations."""
import argparse
from collections import Counter
from dataclasses import replace
from hashlib import sha1
import json
from pathlib import Path
from zipfile import ZipFile

from linux_movie_audit import require
import linux_x2_moth_full as full
import native_x2_moth_slope as slope
import native_x2_moth_workers as observations

game, moth = slope.game, full.entry
DEST = game.DEST.parent / "p01-moth-full"
FIRST, CUT = game.FIRST, game.LAST
WORKERS = frozenset(full.WORKERS)
PRODUCER, DECODER = 0x10, 0x60
LOADER, RESTART = 0xAD38, 0x8145
HUD = frozenset(range(0x066003, 0x06601C, 4))
INITIALIZE, TOGGLE, RESTORE = 0xD4EE, 0x01E533, 0x01E541


def fresh_stack(p):
    """Forget the checker’s nested RTS frames only on an actual new start at $8145."""
    key = p.x
    if key not in p.saved:
        return False
    require(key == p.byte(0xA0) == PRODUCER and not p.calls and p.word(0x40) == 0x0103 and
            p.word(0x42) == LOADER and p.s == p.word(0x46) == 0x017F and p.word(0x44) == 0x0174 and
            p.saved[key] == (("RTS", 0x017C), ("RTS", 0x0179)), "Unexpected outstanding task at fresh start")
    del p.saved[key]
    return True


class Workers(slope.SlopeTrace):
    def append(self, pc):
        p = self.p
        if pc in WORKERS:
            self.visits.append(game.ready.state(p, pc, self.elapsed))
            p.owners.append((pc, p.byte(0xA0)))
        elif pc == RESTART and fresh_stack(p):
            p.replaced.append(p.display)
        elif pc == 0x01FDC2:
            require((p.m, p.ix, p.db, p.byte(p.d+10), p.byte(p.d+11), p.word(p.d+12)) ==
                    (8, 8, 6, 0x18, 0xC0, 0xFA2A), "Unexpected object set selection")
            p.crossings.append([p.display, p.word(0x09E0), p.byte(0x1F18), p.a & 255])
        super().append(pc)


class Entrance(game.Game):
    def __init__(self, image, low):
        super().__init__(image, low)
        self.splits, self.owners, self.crossings, self.replaced = [], [], [], []
        self.hud = Counter()
        self.trace = Workers(self, None)

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if addr in HUD:
            # Seven CPU-owned control bytes are later read by $01:E52E.
            pc = self.trace[-1]
            require(bits == 8 and pc in (INITIALIZE, TOGGLE, RESTORE), "Unexpected HUD flag writer")
            self.put(addr, value)
            self.hud[self.display, pc] += 1

    def service(self, pc, phase, offset, pad):
        self.display = phase.display
        return super().service(pc, phase, offset, pad)

    def command(self, phase, start):
        reserved = self.byte(0x6626)
        require(reserved >= len(HUD) and self.word(0x6627) == 4*reserved,
                "Command overlaps the CPU-owned HUD flags")
        # The slope control also validates all three fixed visibility gates.
        return slope.Slope.command(self, phase, start)


def start(image, archive, key):
    """Obtain the first playing instant from the pinned archive and image alone."""
    low, phase, pc, offset, first = game.begin(image, archive, key)
    data = game.boot.rx.read_state(archive, key)
    game.boot.rx.device_phase(data, phase.at(1).origin, 2)
    with ZipFile(archive) as z:
        lines = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(len(lines) == full.END[key]+3 and lines[:2] == ["[Input]", game.cx.nmi.KEY] and
            lines[-1] == "[/Input]", "Unexpected Moth input window")
    controls = tuple(map(game.cx.nmi.buttons, lines[FIRST+1:-1]))
    require(controls[:CUT-FIRST+1] == tuple(first), "Changed first input block")
    return Entrance(image, low), phase, pc, offset, controls


def predict(image, archive, key):
    args = start(image, archive, key)
    rows = list(game.advance(*args))
    require(len(rows) == full.END[key]-FIRST+1 and not rows[-1].edge, "Incomplete Moth entrance")
    return args[0], rows


def original(row):
    """Keep the 495 callback set unchanged when checking the prior publication."""
    return replace(row, schedule=tuple(a for a in row.schedule if a[0] not in WORKERS))


def retained_order(block):
    """Check both ownership and post lifetime on a resumed decoder."""
    watch = (0x819D, moth.ADMIT, 0x8156, moth.PLAYER, 0x812B)
    observed = [(e["pc"], e["current"], e["post"]) for e in block
                if e["pc"] in watch or e["pc"] == 0x8186 and e["post"]]
    require(observed == [
        (0x8186, DECODER, 255), (0x819D, DECODER, 255), (moth.ADMIT, DECODER, 255),
        (0x8156, 0, 255), (moth.PLAYER, 0, 255), (0x8156, PRODUCER, 255),
        (0x812B, PRODUCER, 255), (0x8156, DECODER, 0),
    ], "Changed decoder checkpoint, task order or post clear")


def compare(base, root, key, p, rows):
    """Open the comparison streams only after prediction. The weapon hooks have a separate study."""
    events, proof = full.paired(base, root, key)
    keep = [e for e in events if e["pc"] not in full.WEAPON]
    by_frame = moth.grouping(keep, full.END[key])
    ports = full.writes(base/key/"normal", key)
    requests = moth.transfer_rows(ports[1:], full.END[key])
    memory = (root/Path(full.live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
    require(len(memory) == (full.END[key]+1)*8192 and proof["samples"] == full.END[key]+1,
            "Incomplete comparison memory")
    actual = [(e["pc"], e["current"]) for e in keep if e["frame"] >= FIRST and e["pc"] in WORKERS]
    require(p.owners == actual, "Changed worker ownership or ordering")
    for row in rows:
        i = row.phase.display
        game.compare(row, by_frame[i], requests[i], memory)
        vector = full.live.single(by_frame[i], i, moth.VECTOR)
        rti = full.live.single(by_frame[i], i, moth.RTI)
        moth.check_list(vector, rti, requests[i])
        if row.kind == "retained":
            retained_order(by_frame[i])
    expected = json.loads(game.DEST.with_suffix(".json").read_bytes())[key]
    prior = game.summary([original(r) for r in rows if r.phase.display <= CUT])
    require(prior == expected, "Changed 189–495 result")


def code(pc):
    return f"{pc:06X}"


def producer(rows):
    """Decode slot one's predicted suspension frames and test both ways out of each."""
    pending = None
    starts, replaced, flags = [], [], []
    counts = {name: [0, 0] for name in observations.REASONS.values()}
    for row in rows:
        i, low = row.phase.display, row.low
        for pc, _, a, x, y, status, d, db, sp in row.schedule:
            if pc == LOADER:
                require((sp, x, d, db) == (0x17F, PRODUCER, 0, 6), "Changed loader entry")
                starts.append([i, low[0x1F18]])
                if pending:
                    require(pending[0] == "decoder", "Unexpected overwritten producer wait")
                    replaced.append(i)
                    pending = None
            elif pc == 0x817E and x == PRODUCER:
                name, saved, expected, xs, ys = observations.saved(low)
                require(not pending and sp == saved, "Unexpected suspended loader stack")
                counts[name][0] += 1
                pending = name, saved, expected, xs, ys, low[sp+1]
            elif pc == 0x8156 and sp in (0x179, 0x171):
                require(pending, "Missing producer wait")
                name, saved, expected, xs, ys, ps = pending
                require((a, x, y, status, d, db, sp) == (saved, xs, ys, expected, 0, 6, saved+5),
                        "Wrong register restoration before producer RTS")
                if status != ps:
                    flags.append(i)
                counts[name][1] += 1
                pending = None
    require(not pending, "Suspended loader at final input")
    return dict(starts=starts, replaced=replaced, flags=flags, suspensions=counts)


def hud_writes(p, rows):
    """Account for the CPU flags reused by the heart pickup. No transfer payloads."""
    require(all(n == len(HUD) for n in p.hud.values()), "Incomplete HUD flag update")
    initialize, toggle, restore = ([i for i, at in p.hud if at == pc]
                                   for pc in (INITIALIZE, TOGGLE, RESTORE))
    require(initialize == [row.phase.display for row in rows if row.command],
            "Changed HUD ownership before a command")
    require(len(restore) == 1 and toggle == list(range(restore[0]-8, restore[0])),
            "Expected eight consecutive heart updates and a release")
    return dict(initialize=len(initialize), toggle=toggle[0], release=restore[0])


def late_costs(prior, rows):
    """Measure usable master clocks from the simulated callbacks. Refresh has already been removed."""
    counts, delays = Counter(), []
    for row in rows:
        phase, low = row.phase, prior.low
        i = phase.display
        sites = {(pc, sp): game.elapsed(phase, t) for pc, t, *_, sp in row.schedule if pc in (0x8156, 0x817E)}
        first = {}
        for pc, t, *_ in row.schedule:
            if pc not in first:
                first[pc] = game.elapsed(phase, t)
        zero = sites[0x8156, 0x13B]
        end = sites[0x817E, 0x138]
        require(zero-first[moth.ADMIT] == 450 and first[0xCE75]-zero == 3026,
                f"Changed main task restore on {i}")
        restricted = low[0x1F2B]
        require(low[0xCC8] == low[0x1F24] == 0 and low[0x1F27] == restricted in (0, 1)
                and first[moth.PLAYER]-first[0xCE75] == 596-138*restricted,
                f"Unexpected snapshot or vehicle path on {i}")
        counts["restricted"] += restricted
        if row.kind == "retained":
            poll = first[0x8186]
            delay = poll-first[moth.RTI]-52
            require(delay >= 0 and first[0x819D]-poll == 318 and first[moth.ADMIT]-first[0x819D] == 154
                    and sites[0x8156, 0x2BA]-first[0x812B] == 360, f"Changed retained dispatch on {i}")
            delays.append(delay)
        returning = [t for (pc, sp), t in sites.items() if pc == 0x8156 and sp in (0x179, 0x171)]
        waiting = [t for (pc, sp), t in sites.items() if pc == 0x817E and sp in (0x174, 0x16C)]
        if LOADER in first:
            require(not returning and first[LOADER]-end == 428 and waiting == [first[LOADER]+1976],
                    f"Changed loader first start on {i}")
            counts["started"] += 1
        elif returning:
            require(returning == [end+554], f"Changed loader resume on {i}")
            counts["resumed"] += 1
        else:
            require(not waiting and first[0x812B]-end == 1258, f"Unexpected inactive scan on {i}")
            counts["vacant"] += 1
            prior = row
            continue
        if waiting:
            require(waiting == [first[0x812B]-1030], f"Changed post-yield scan on {i}")
            counts["suspended"] += 1
        else:
            require(first[0x8157]-returning[0] == 350 and first[0x812B]-first[0x8157] == 1106,
                    f"Changed post-exit scan on {i}")
            counts["finished"] += 1
        prior = row
    return dict(restricted=counts["restricted"], started=counts["started"], resumed=counts["resumed"],
                vacant=counts["vacant"], suspended=counts["suspended"], finished=counts["finished"],
                delays=[len(delays), min(delays), max(delays), sum(delays)])


def interval(rows):
    """Only aggregate preemption, task and transfer counts are published."""
    sites = Counter(pc for row in rows for pc, *_ in row.schedule)
    totals = Counter()
    outstanding = 0
    for row in rows:
        phase = row.phase
        i = phase.display
        vector, = (t for pc, t, *_ in row.schedule if pc == moth.VECTOR)
        require(100 <= vector-phase.origin < 160, "Unexpected interrupt phase")
        main = sum(pc == moth.PLAYER for pc, *_ in row.schedule)
        yields = sum(pc == 0x819D for pc, *_ in row.schedule)
        require(main == int(row.kind != "blocked") and yields == int(row.kind == "retained") and
                main == sum(pc == moth.ADMIT for pc, *_ in row.schedule) and
                main == sum(kind == "oam" for kind, _, _ in row.strobes),
                f"Unexpected task admission on display {i}")
        totals[row.kind] += 1
        totals["dma"] += len(row.strobes)
        totals["bytes"] += sum(n for _, n, _ in row.strobes)
        if row.command:
            totals["commands"] += 1
            totals["ticks"] += row.command.ticks
            totals["retries"] += row.command.cost.extra//slope.RETRY
        outstanding += main-int(row.command is not None)
        require(outstanding in (0, 1), "Unmatched command or overlapping tasks")
    require(outstanding == 0, "An unresolved command crossed the summary boundary")
    return dict(displays=len(rows), calls=sites[moth.PLAYER], ordinary=totals["poll"], held=totals["blocked"],
                retained=totals["retained"], callbacks=sum(sites.values()),
                workers={code(pc): sites[pc] for pc in full.WORKERS}, dma=totals["dma"], bytes=totals["bytes"],
                commands=totals["commands"], ticks=totals["ticks"], retries=totals["retries"])


def summarize(key, p, rows):
    require(not WORKERS.intersection(moth.SITES), "Overlapping callback sets")
    extra = rows[CUT-FIRST+1:]
    require(rows[0].phase.display == FIRST and extra[0].phase.display == CUT+1 and
            rows[-1].phase.display == full.END[key] and not rows[-1].edge, "Wrong extension")
    accepted = Counter()
    first = None
    for prior, row in zip(rows, rows[1:]):
        require(prior.phase.display+1 == row.phase.display, "Missing display")
        require(bool(prior.edge) == (row.kind != "poll"), "Changed preemption")
        if prior.edge is None:
            continue
        pc, start, sample, end = prior.edge
        vector, = (time-row.phase.origin for q, time, *_ in row.schedule if q == moth.VECTOR)
        require(start < sample < end and sample >= 6 and vector == end+94, "Unexpected sampling cycle")
        if row.phase.display > CUT:
            accepted[code(pc)] += 1
            if first is None:
                first = [row.phase.display, code(pc), start, sample, end, code(row.pc), vector]
            if key == "MB" and row.phase.display in (497, 508):
                require((pc, start, sample, end, row.pc, vector) ==
                        ((0xB2FE, 10, 38, 46, 0xB2FF, 140) if row.phase.display == 497 else
                         (0x818B, -4, 32, 38, 0xB30E, 132)), "Changed late stack instruction")
    require(sum(accepted.values()) == sum(row.kind == "retained" for row in extra),
            "Unexpected late interrupt class")
    owners = Counter((code(pc), slot) for pc, slot in p.owners)
    waits = producer(rows)
    require(waits["replaced"] == p.replaced, "Wrong number of obsolete frames")
    return dict(complete=interval(rows), later=interval(extra), first=first,
                costs=late_costs(rows[CUT-FIRST], extra),
                origins=p.crossings, restarts=p.replaced, producer=waits, hud=hud_writes(p, rows),
                active=[[pc, slot, n] for (pc, slot), n in sorted(owners.items())],
                instructions=len(accepted), splits=len(p.splits))


def evidence(base, root):
    result = {}
    for key in full.END:
        folder = base/key/"normal"
        image = (folder/"source.sfc").read_bytes()
        require(sha1(image).hexdigest() == moth.asm.REVISIONS["X2"], "Wrong X2 revision")
        p, rows = predict(image, folder/"recording.bk2", key)
        compare(base, root, key, p, rows)
        result[key] = summarize(key, p, rows)
    return result


def check_observations(item, evidence):
    """Join the public totals with the independent paired observations."""
    ignored = set(map(code, full.WEAPON))
    require(evidence["samples"] == item["complete"]["displays"]+FIRST, "Changed duration")
    pickup = evidence["heart"]
    require(item["hud"]["release"] == pickup["clear"] and
            item["costs"]["restricted"] == pickup["heldCalls"] == pickup["clear"]-pickup["start"],
            "Changed heart pickup gates")
    require(item["producer"] == {k: evidence["worker"][k] for k in ("starts", "replaced", "flags", "suspensions")},
            "Changed predicted producer continuations")
    for result, observed in ((item["complete"], evidence["play"]), (item["later"], evidence["late"])):
        sites = observed["sites"]
        require(result["calls"] == observed["players"] == sites[code(moth.PLAYER)] and
                result["ordinary"] == observed["idle"] and
                result["held"] == len(observed["holds"]) and result["retained"] == observed["retained"] and
                result["dma"] == observed["dma"] and result["bytes"] == observed["payload"],
                "Changed admissions or transfer work")
        require(observed["callbacks"] == sum(sites.values()) and
                result["callbacks"] == sum(count for pc, count in sites.items() if pc not in ignored) and
                result["workers"] == {code(pc): sites.get(code(pc), 0) for pc in full.WORKERS},
                "Changed observed callbacks")


def verify(data):
    previous = json.loads(game.DEST.with_suffix(".json").read_bytes())
    boot = json.loads(moth.DEST.with_suffix(".json").read_bytes())["cases"]
    observed = json.loads(full.DEST.with_suffix(".json").read_bytes())["cases"]
    require(set(data) == set(full.END), "Missing entrance")
    for key, end in full.END.items():
        mn = key == "MN"
        item, old = data[key], previous[key]
        check_observations(item, observed[key])
        all_rows, tail = item["complete"], item["later"]
        require(all_rows["displays"] == end-FIRST+1 and tail["displays"] == end-CUT,
                "Changed input window")
        require((all_rows["ordinary"], all_rows["held"], all_rows["retained"]) ==
                ((662, 2, 65) if mn else (579, 0, 30)), "Changed interrupt classification")
        require(tail["held"] == 0 and tail["retained"] == (63 if mn else 21), "New hold or lost continuation")
        require(item["hud"] == dict(initialize=all_rows["commands"], toggle=767 if mn else 691,
                                    release=775 if mn else 699), "Changed HUD flag lifetime")
        require(item["costs"] == dict(restricted=89, started=2 if mn else 0, resumed=87 if mn else 32,
                                      vacant=333 if mn else 270, suspended=88 if mn else 31, finished=1,
                                      delays=[63, 22, 3712, 78558] if mn else [21, 0, 3220, 28690]),
                "Changed checkpoint wait or loader dispatch")
        for span in (all_rows, tail):
            require(span["calls"] == span["commands"] == span["displays"]-span["held"] ==
                    span["ordinary"]+span["retained"] and span["retained"] == span["workers"]["00819D"],
                    "Changed player, restart or command count")
            require(span["bytes"] >= 544*span["calls"] and span["dma"] >= span["calls"] and
                    span["callbacks"] > sum(span["workers"].values()), "Missing work")
        head_hooks = sum(all_rows["workers"].values())-sum(tail["workers"].values())
        early_bytes = sum(pair[1] for pair in boot[key]["dma"].values())-165*544
        early_reads = old["totals"]["pageReads"]+old["totals"]["commandReads"]-2*old["totals"]["commands"]
        require(all_rows["callbacks"]-tail["callbacks"]-head_hooks == old["totals"]["callbacks"] and
                all_rows["calls"]-tail["calls"] == old["sites"]["00CEA4"] and
                all_rows["bytes"]-tail["bytes"] == early_bytes and
                all_rows["retries"]-tail["retries"] == early_reads and
                all_rows["ticks"]-tail["ticks"] == old["totals"]["device"] and
                all_rows["dma"]-tail["dma"] == sum(old["dma"].values()), "Changed published prefix")
        require(item["first"] == ([496, "00B2E6", 12, 28, 34, "00B2E8", 128] if mn else
                                  [496, "00B31E", 0, 16, 22, "00B325", 116]), "Wrong first continuation")
        require(item["origins"] == ([[490, 783, 0, 12], [506, 784, 12, 0], [548, 783, 0, 12]]
                                     if mn else [[484, 781, 0, 12]]) and
                item["restarts"] == ([506, 548] if mn else []), "Wrong object-set admission")
        expected = {
            ("008156", 0): all_rows["calls"], ("008156", PRODUCER): 91 if mn else 43,
            ("008156", DECODER): all_rows["retained"], ("008157", PRODUCER): 1,
            ("008157", DECODER): 11 if mn else 4, ("00819D", DECODER): all_rows["retained"],
            ("00AD38", PRODUCER): len(item["origins"]), ("00AE88", PRODUCER): 18 if mn else 9,
            ("00B28B", DECODER): 1086 if mn else 434,
        }
        require(item["active"] == [[pc, k, v] for (pc, k), v in sorted(expected.items())], "Worker stack order")
        require(all_rows["workers"] == {code(a): sum(n for (k, _), n in expected.items() if k == code(a))
                                       for a in full.WORKERS}, "Changed additional hook counts")
        require((tail["ticks"], tail["retries"]) == ((1958065, 32456) if mn else (1259442, 21220)),
                "Changed command work or polling cost")
        require((item["instructions"], item["splits"]) == ((43, 0) if mn else (18, 0)),
                "Changed decoder instruction or split stack write count")


def render(data):
    verify(data)
    labels = dict(MN="Neons", MB="Burner")
    totals = [item["complete"] for item in data.values()]
    later = [item["later"] for item in data.values()]
    windows = []
    for key, end in full.END.items():
        for a, section in ((FIRST, "complete"), (CUT+1, "later")):
            span = data[key][section]
            windows.append(f"| {labels[key]} | {a}–{end} | {span['ordinary']} | {span['held']} | "
                           f"{span['retained']} | {span['calls']} | {span['callbacks']:,} | {span['dma']:,} |")
    costs = []
    for key in full.END:
        span = data[key]["later"]
        costs.append(f"| {labels[key]} | {span['commands']} | {span['ticks']:,} | "
                     f"{span['retries']:,} | {span['bytes']:,} | {data[key]['instructions']} |")
    return f"""# P01 · Both X2 Moth entrances through the last input

**Neons admits 727 player calls through 917 inputs. Burner admits
609 through 797.** All {sum(r["displays"] for r in later)} inputs after
495 admit one call apiece. The two blocked displays remain Neons
484 and 491. The first new failure in the earlier CPU check on
Neons is a fresh start of the object loader on 506. Burner reaches
an unhandled interrupt sample at the end of 496.

## What crosses the cutoff

In each case 496 continues a decoder after the old post was
cleared. Times are master clocks relative to V225 H0. Sampling
begins at H6. The interrupt vector follows completion by 94 clocks.

| Route | Last instruction before interrupt | Start | Sample | End | Vector | Stacked PC |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| Neons | `$B2E6 REP #$20` | 12 | 28 | 34 | 128 | `$B2E8` |
| Burner | `$B31E BNE` taken | 0 | 16 | 22 | 116 | `$B325` |

An ordinary vector stacks `$8100` or `$8103`. A blocked vector
finds the previous post still pending and skips the transfer
pass. A retained vector interrupts the decoder with the old post
already clear. It services DMA, resumes the decoder and admits
the next player call after the worker yields. The shorter windows
are subsets of the longer ones.

| Route | Displays | Ordinary | Blocked | Retained | `$CEA4` | PC checks | DMA starts |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(windows)}

## Neons replaces a suspended producer

The [vertical crossing](../native-code/x2/x2-event-15.md) is stage
01 record 8 at `$29:D664`, event type 2, ID `$18`, parameter `$C0`.
The live slot at `$1D18` links to `$7E:FA2A`. At `$01:FD77`,
16-bit A compares the integer player Y with 784. Entering the
negative side selects the upper nibble, 12. Returning to equality
or above selects zero. A change of side triggers `$01:FDC2` even
if the chosen selector already matches `$1F18`.

* Neons first changes to 12 on 490. Its pending post delays
  the first `$AD38` entry until 491. At Y=784 on 506 it switches
  back to zero. At Y=783 on 548 it selects 12 again. Burner changes
  to 12 on 484 and never replaces a sleeping producer.
* `$AD18` installs `$AD38` in `$42` and `$0101` in `$40`.
  The [scheduler](../native-code/x2/x2-boot-scheduler.md) sees
  status one and starts slot one with byte accumulator and indexes.
  `$8144` takes S=`$017F` from `$46` and `$8145` jumps through
  the entry pointer. The previous saved S=`$0174` at `$44`
  remains in memory. A real resumption would have decremented
  the delay at `$8114`, restored S from `$44` at `$8152` and
  returned via `$8156`.
* On 506 the earlier checker reached the next `$817E` with two
  saved returns still registered at S=`$017C` and `$0179`.
  It rejected a duplicate yield. At the fresh jump the new check
  discards only these obsolete verifier entries. It changes no
  CPU state or WRAM. The separate crossing control compares
  Y=783, 784 and 785 from each side, plus a suspended producer
  whose first decode has finished.

## Worker admission after the first player call

1. **Producer, slot one.** `$AD38` reads stage and object selector,
   then visits six-byte entries. `$AD6F` calls `$B23F` to start
   the decoder. `$AD72` yields via `$ADC9 → $815F` at least
   once and repeats while `$F5` is set. `$AE51` allows a
   descriptor when the old unsigned `$1F38` is below `$40`.
   A marker also forces a yield. `$AE88` writes the updated
   count. `$ADB7` yields after each completed record and the
   terminator exits via `$8157`.
2. **Decoder, slot six.** `$812B` clears `$09CE`. Status zero
   returns to the wait loop, one starts `$B25E`, and two or
   higher restores the worker without decrementing its delay.
   The [decoder](../native-code/x2/x2-resource-worker.md) checks
   bit 7 of `$09CE` at `$8186` before each group of up to eight
   decisions and after a nonfinal copy. A newly posted bit saves
   the worker at `$90..95`. `$819D` jumps to `$80F8` with
   the post still set. The decoder clears `$F5` on completion.
3. **Retained post.** All {sum(r["retained"] for r in totals)}
   cases follow the same order. The checkpoint sees the new post,
   slot six yields, slot zero resumes and calls `$CEA4`, then
   slot one resumes. The scheduler clears the post at `$812B`
   immediately before restoring slot six. A task still running at
   V225 therefore cannot by itself predict a missed player call.

## Usable master clocks after 495

Each interval begins at the first opcode fetch and ends at the
next named fetch. Remove refresh before subtracting. These are
checks on the computed schedule, with separate counts for the two
entrances. The rows overlap.

| Interval | Clocks | Neons | Burner |
| --- | ---: | ---: | ---: |
| Negative `$8186` → `$819D` | 318 | 63 | 21 |
| `$819D` → `$8105` | 154 | 63 | 21 |
| `$8105` → slot zero `$8156` | 450 | 422 | 302 |
| Slot zero `$8156` → `$CE75` | 3,026 | 422 | 302 |
| Slot zero `$817E` → fresh `$AD38` | 428 | 2 | 0 |
| Fresh `$AD38` → slot one `$817E` | 1,976 | 2 | 0 |
| Slot zero `$817E` → slot one `$8156` | 554 | 87 | 32 |
| Slot one `$817E` → `$812B` | 1,030 | 88 | 31 |
| Slot one last `$8156` → `$8157` | 350 | 1 | 1 |
| Slot one `$8157` → `$812B` | 1,106 | 1 | 1 |
| Slot zero `$817E` → `$812B` with no producer | 1,258 | 333 | 270 |
| `$812B` → slot six `$8156` | 360 | 63 | 21 |

The variable part precedes the negative checkpoint. Deduct the
52-clock `RTI` from the interval between `$7E:2042` and the
first `$8186`. The remaining work ranges from 22 to 3,712
clocks on Neons and zero to 3,220 on Burner. The respective sums
are 78,558 and 28,690. The distinction matters when the decoder
was already past a successful test.

## Burner reaches two different final cycles

On the way to display 497 the `NOP` at `$B2FD` starts at H−4.
It samples at H4 and finishes at H10. The 16-bit `PLA` at
`$B2FE` samples at H38, ends at H46 and stacks `$B2FF`
for the vector at H140. Starting the same pair two clocks later
lets the `NOP` sample at H6. Its final idle becomes a program
read and the return PC is `$B2FE`.

On 508 the previous checkpoint has already tested the old post.
The `RTS` at `$818B` starts at H−4, takes two idles and pulls
both stack bytes before its H32 sample. Its last idle still costs
six clocks. The vector at H132 returns to `$B30E`. Continue
the decoder to the next checkpoint with the new post set.
The [instruction tests](../../../tools/parity/test_x2_moth_full.py)
also cover 16-bit `PHY` and `PLY` at their final byte.
These five timing cases use only the observed addressing modes
and cycle counts.

## The heart pickup reads CPU-owned flags

After the scheduler and sampling checks pass, both routes reach
an unmodeled read at `$01:E52E`. Neons first reaches it on 767
and Burner on 691. This time the CPU is in the item slot at
`$1518` with DBR=`$06` and byte accumulator and indexes.
It needs the seven flags at `$6003 + X` for X going from
`$18` to zero in steps of four.

The [HUD pass](../native-code/x2/x2-shared-00d4bb.md) has already
written every flag at `$00:D4EE`. Retain those seven CPU writes
through the command. Check the reservation count at `$6626`
and the starting offset at `$6627` on each submission. No byte
of the transferred image is needed. In a one-entry control the CPU
reserves 16 entries and the first CX4 store starts at byte 64.
Forcing just the offset to 24 lets the device overwrite the last
flag. With offset 28 the seven flags survive even if the count
is six. This is why the check also requires the fourfold offset.

On each of the next eight
[item visits](../native-code/x2/x2-life-cycle.md), the CPU
toggles bit two at `$01:E533` before the next HUD pass. On
Neons 775 and Burner 699 the release loop writes the original
flags at `$01:E541`. The [item and player observations](p01-moth-workers.md)
distinguish an active item gate from a missing scheduler admission.

The `$CE75 → $CEA4` interval costs 596 clocks outside the
pickup. It drops to **458** on Neons 687–775 and Burner 611–699.
Four CPU controls vary just the two input gates with no vehicle
at `$0CC8`. Setting `$1F2B` skips the integer X and Y
[snapshots](../native-code/x2/x2-actor-1c.md), saving 154 clocks
after the taken branch. Setting `$1F27` selects the
[vehicle path](../native-code/x2/x2-pool-f653-35.md) at `$CF60`
and adds 16. The isolated times are 442 and 612 respectively.
Setting the independent inhibit `$1F24` in each control
branches directly to `$CEA8` with six additional clocks. Both
movies keep that inhibit clear.

## Independent prediction and checks

The [CPU check](../../../tools/parity/native_x2_moth_full.py)
takes the X2 USA image and each pinned archive. It carries the
[bootstrap](p01-moth-boot.md), [READY](p01-moth-ready.md) and
[earlier gameplay](p01-moth-gameplay.md) forward with the same
controller log, resident CX4 pages, ready peripheral and
[absolute divider](p01-moth-slope.md). The continuation at 495
comes entirely from this run. Later interrupt PCs, register values,
worker cursors, poll counts and DMA lengths enter only the comparison.

| Route after 495 | Commands | CX4 ticks | Extra status reads | DMA bytes | Distinct interrupt instructions |
| --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(costs)}

Normal and paused advances agree in the
[paired check](p01-moth-workers.md). From 189 the model matches
all **{sum(r["callbacks"] for r in totals):,}** CPU callbacks at
the earlier sites plus six worker sites, including master clock,
beam, A, X, Y, P, D, DBR and S. It also checks the stacked PC,
post, status, controller words, worker ownership, each DMA class,
length and strobe clock and **{8192*sum(r["displays"] for r in totals):,}**
bytes of low WRAM. The separate weapon hooks are excluded from
these callback counts. Decoding the predicted suspension stacks
also reproduces the four wait classes and the two changes to the
zero flag at the final `PLX`. The [receipt](p01-moth-full.json) keeps
summary counts and the controls above. The comparison covers the
two recorded entrances and does not establish free engine parity.

Run `python3 -B tools/parity/native_x2_moth_full.py` to check
the report. With Python 3.14, add `--private BASE --reference-dir ROOT`
to repeat prediction and the paired comparison. Add `--write` to
regenerate the public receipt and this page. Keep images, inputs,
snapshots, transfer contents and detailed observations private.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path)
    parser.add_argument("--reference-dir", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    require(bool(args.private) == bool(args.reference_dir), "Provide both private directories")
    if args.private:
        data = evidence(args.private, args.reference_dir)
    else:
        require(not args.write, "Private evidence is required to regenerate")
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for ext, body in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(body, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == body, f"Stale {path.name}")
    print("Checked both complete X2 Moth entrances and the 724 later player calls.")


if __name__ == "__main__":
    main()
