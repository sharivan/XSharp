"""P01. Compare all Moth worker dispatches, suspensions and descriptor admissions on X2 USA."""
import argparse
from collections import Counter
import json
from pathlib import Path

from linux_movie_audit import require
import linux_x2_moth_full as full
from native_probe import Probe

DEST, entry, live = full.DEST, full.entry, full.live
SLOT, DECODER = 0x10, 0x60
LOAD, RESUME, FINISH, YIELD = 0xAD38, 0x8156, 0x8157, 0x817E
POLL, RETAIN, COST = 0x8186, 0x819D, 0xAE88
REASONS = {0xAD74: "decoder", 0xADB9: "record", 0xAE5A: "capacity", 0xAE6C: "marker"}


def word(data, offset):
    return data[offset] | data[offset+1] << 8


def saved(low):
    """S points below P, word Y, word X, inner JSR, DB and outer JSR."""
    s = word(low, 0x44)
    require(word(low, 0x40) == 0x0102 and s in (0x174, 0x16C) and
            word(low, s+6) == 0xADD0 and low[s+8] == 0x2A, "Lost loader suspension")
    ret = word(low, s+9)
    require(ret in REASONS and (s == 0x16C) == (ret >= 0xAE00), "Unknown loader caller")
    if s == 0x16C:
        require(word(low, 0x17D) == 0xAD85, "Missing descriptor caller")
    p, x, y = low[s+1], word(low, s+4), word(low, s+2)
    require(p & 0x30 == 0x20, "Expected byte A and word indices")
    # PLY and PLX follow PLP. The flags observed at RTS come from PLX.
    flags = (p & ~0x82) | (0x80 if x & 0x8000 else 2 if x == 0 else 0)
    return REASONS[ret], s, flags, x, y


def resume(low, r):
    cause, s, flags, x, y = saved(low)
    require((r["sp"], r["p"], r["x"], r["y"], r["post"], r["db"], r["d"]) ==
            (s+5, flags, x, y, 255, 6, 0), "Loader register or stack mismatch")
    return cause, int(low[s+1] != flags)


class Stack(Probe):
    """Keep the nested JSR checks across the controlled slot-one scheduler pass."""
    def _call_stack(self):
        return self.calls


def gate(image, y, loads):
    """One attempt at $AE51 followed by real returns. Vary the peer queue between scans."""
    require(loads and len(loads) < 20 and all(type(a) is int and 0 <= a <= 255 for a in loads),
            "Expected a short series of unsigned byte budgets")
    p = Stack(image, db=0x2A, m=8, ix=16, x=24, y=y, p=4, s=0x176)
    p.calls = []
    p.put(0xA0, SLOT)
    reasons = []
    for i, amount in enumerate(loads):
        p.put(0x1F38, amount)
        p.put(0xA4, 24+8*i)
        p.run(0xAE51 if i == 0 else 0x810A, stop=(YIELD, COST), limit=100)
        if p.pc == COST:
            require(p.s == 0x176 and (p.m, p.ix, p.db) == (8, 16, 0x2A) and not p.calls,
                    "Loader did not restore the descriptor")
            return [reasons, p.x, p.y, p.a & 255]
        require(p.s == 0x16C and p.word(0x40) == 0x102 and p.word(0x44) == p.s and
                p.word(p.s+6) == 0xADD0 and p.byte(p.s+8) == 0x2A and p.db == 6 and
                p.word(p.s+9) in (0xAE5A, 0xAE6C), "Lost capacity check")
        reasons.append(REASONS[p.word(p.s+9)])
    raise ValueError("Last scan did not reach a transfer")


def controls(image):
    return [gate(image, y, levels) for y in (0xFCA8, 0xFCAA)
            for levels in ([63, 0], [64, 0, 0], [64, 64, 63, 64, 0])]


def counts(events, ports, transfers, start, end):
    rows = [r for r in events if start <= r["frame"] <= end]
    sites = Counter(f'{r["pc"]:06X}' for r in rows)
    vectors = [r for r in rows if r["pc"] == entry.VECTOR]
    blocked = [r["frame"] for r in vectors if r["post"]]
    idle = sum(r["stacked"] in (0x8100, 0x8103) for r in vectors)
    sizes = Counter()
    commands = Counter()
    for i in range(start, end+1):
        for kind, n, _ in transfers[i]:
            commands[kind] += 1
            sizes[kind] += n
    return dict(callbacks=len(rows), ports=sum(start <= r["frame"] <= end for r in ports),
                players=sites["00CEA4"], holds=blocked, retained=sites["00819D"], idle=idle,
                dma=commands.total(), payload=sizes.total(), sites=dict(sorted(sites.items())),
                byKind={k: [commands[k], sizes[k]] for k in sorted(commands)})


def check_decoder(rows, vector):
    """A set post at the negative poll is preserved through the next scheduler entry."""
    ret = [r for r in rows if r["pc"] == RETAIN]
    back = [r for r in rows if r["pc"] == RESUME and r["current"] == DECODER]
    pending = [r for r in rows if r["pc"] == POLL and r["post"]]
    require(len(ret) == len(back) == len(pending) <= 1, "Missing decoder round trip")
    if not ret:
        return
    i = vector["frame"]
    saved_row, restored = ret[0], back[0]
    require(vector["post"] == 0 and vector["current"] == DECODER and
            (saved_row["current"], saved_row["sp"], saved_row["post"], saved_row["p"] & 48) ==
            (DECODER, 0x2B5, 255, 16) and
            (restored["sp"], restored["post"], restored["p"] & 48) == (0x2BA, 0, 32),
            "Decoder stack or mode changed")
    order = [live.single(rows, i, entry.RTI), pending[0], saved_row, live.single(rows, i, entry.ADMIT),
             live.single(rows, i, entry.PLAYER), live.single(rows, i, 0x812B), restored]
    require(all(a["cycles"] < b["cycles"] for a, b in zip(order, order[1:])), "Wrong retained post order")


def workers(image, blocks, transfers, memory):
    starts, replaced, costs, deep, changed, exits = [], [], [], [], [], []
    outgoing, incoming, groups = Counter(), Counter(), Counter()
    for i, rows in blocks.items():
        before = memory[(i-1)*8192:i*8192]
        after = memory[i*8192:(i+1)*8192]
        vector = live.single(rows, i, entry.VECTOR)
        rti = live.single(rows, i, entry.RTI)
        require(all(vector[k] == before[a] for k, a in (
                ("passes", 0x9CB), ("logic", 0x9CC), ("post", 0x9CE), ("nmi", 0x9CF), ("a4", 0xA4))),
                f"WRAM to vector mismatch at {i}")
        entry.check_list(vector, rti, transfers[i])
        n = int(not vector["post"])
        require(len(live.at(rows, i, entry.ADMIT)) == n and
                len(live.at(rows, i, entry.PLAYER)) == len(live.at(rows, i, 0xCEA8)) == n*(i >= 189),
                "Player admission differs")
        check_decoder(rows, vector)
        charged = None
        for r in rows:
            pc, task = r["pc"], r["current"]
            if pc == FINISH:
                require(task in (SLOT, 0x40, DECODER) and r["sp"] == 0x13F+4*task,
                        "Task retired on an unexpected stack")
                exits.append([i, task])
            if pc == LOAD:
                require(task == SLOT and r["sp"] == 0x17F and word(before, 0x46) == r["sp"]
                        and r["p"] & 48 == 48 and r["post"] == 255, "Unexpected loader entry")
                if before[0x40] == 2:
                    require(saved(before)[0] == "decoder" and before[0xF5] == 0 and
                            before[0x1F18] != after[0x1F18], "Unknown retarget")
                    replaced.append(i)
                else:
                    require(before[0x40] in (0, 1), "Unreviewed first load")
                starts.append([i, after[0x1F18]])
            if pc == RESUME and task == SLOT:
                cause, flags = resume(before, r)
                incoming[cause] += 1
                if flags:
                    changed.append(i)
            if pc == YIELD and task == SLOT:
                cause, s, _, _, y = saved(after)
                require(r["sp"] == s and r["post"] == 255, "Suspension and stack disagree")
                outgoing[cause] += 1
                if s == 0x16C:
                    require(entry.asm.read(image, 0x2A0000+y, 1)[0] == 255, "Unreviewed deep wait")
                    amount = after[0x1F38]
                    require((amount >= 64) == (cause == "capacity"), "Changed reason for yielding")
                    deep.append([i, cause, amount])
            if pc == COST:
                require(task == SLOT and r["db"] == 0x2A and r["sp"] == 0x176 and r["p"] & 48 == 32
                        and r["x"] == r["a4"], "Changed descriptor cursor")
                charge = entry.asm.read(image, 0x2A0000+r["y"], 1)[0] >> 1
                new = r["a"] & 255
                prior = new-charge
                require(0 <= prior < 64 and (charged is None or prior == charged),
                        "Unexpected descriptor admission")
                charged = new
                costs.append([prior, charge, new])
                groups[i] += 1
        require(charged is None or after[0x1F38] == charged, "Different final load")
    return dict(starts=starts, replaced=replaced, exits=exits, flags=changed, deep=deep,
                contributions=len(costs), double=sum(v == 2 for v in groups.values()),
                excess=[r for r in costs if r[-1] >= 64],
                suspensions={k: [outgoing[k], incoming[k]] for k in REASONS.values()})


def heart(blocks, memory):
    """Find the acquisition by the slot and seven gates. Measure the next player visits."""
    def at(i):
        return memory[i*8192:(i+1)*8192]

    def coords(r):
        return [r["playerX"], r["playerY"]]

    def pos(m):
        return [int.from_bytes(m[a:a+3], "little") for a in (0x9DC, 0x9DF)]

    def points(i):
        return [coords(live.single(blocks[i], i, k)) for k in (entry.PLAYER, 0xCEA8, 0xCF49)]

    starts = [i for i in blocks if at(i)[0x1522] == 11 and at(i)[0x1518] == 0x81
              and at(i)[0x1F25:0x1F2C] == bytes([1])*7 and not at(i-1)[0x1F4F] and at(i)[0x1F4F] == 6]
    require(len(starts) == 1, "Expected one Heart Tank acquisition")
    start = starts[0]
    held = pos(at(start))
    prior = at(start-1)
    require(points(start) == [pos(prior), held, held] and pos(prior) != held and
            prior[0x9FF] == prior[0x1FD1] == 26, "Unexpected pickup step")
    for d in range(91):
        i = start+d
        m = at(i)
        require(m[0x1F25:0x1F2C] == bytes([int(d < 89)])*7 and m[0x9E6] == 1 and
                m[0x1F4F] == 6*int(d < 90) and m[0x9CC] == (prior[0x9CC]+d+1) % 256,
                "Acquisition gate or logic clock changed")
        require(m[0x9FF] == m[0x1FD1] == 26+int(d >= 84)+int(d >= 88), "Grant timing changed")
        if d < 89:
            phase = 2 if d < 80 else 4 if d < 88 else 6
            require(m[0x1518:0x151C] == bytes((129, 2, 6, phase)) and m[0x1522] == 11 and
                    m[0x153E] == (4 if d < 80 else 4-(d-80) % 4) and
                    m[0x153F] == (80-d if d < 80 else 2-(d-80)//4), "Wrong item counters")
        if 1 <= d <= 89:
            require(points(i) == [held]*3 and pos(m) == held and word(m, 0x9DA) == 0x18,
                    "Player moved during the acquisition action")
    release = points(start+90)
    require(release[0] == held and release[2] == pos(at(start+90)) != held and
            at(start+89)[0x1519] == 4 and at(start+90)[0x1518] == 0, "Missing first move or retirement")
    return dict(start=start, grants=[start+84, start+88], clear=start+89, move=start+90, heldCalls=89,
                release=release)


def measure(image, events, ports, memory, key):
    end = full.END[key]
    require(len(memory) == 8192*(end+1), "Wrong memory length")
    entry.clock(ports[0], events, ports[1:])
    transfers = entry.transfer_rows(ports[1:], end)
    blocks = entry.grouping(events, end)
    result = workers(image, blocks, transfers, memory)
    parts = [counts(events, ports, transfers, a, end) for a in (1, 189, 496)]
    return dict(**parts[0], samples=end+1, images=len(full.screens(key)), play=parts[1], late=parts[2],
                worker=result, heart=heart(blocks, memory))


def evidence(base, root):
    image = entry.asm.load_game("X2")
    cases = {}
    for key in full.END:
        events, proof = full.paired(base, root, key)
        memory = (root/Path(live.MOVIES[key][1]).stem/"scene-memory.bin").read_bytes()
        ports = full.writes(base/key/"normal", key)
        result = measure(image, events, ports, memory, key)
        require(all(result[k] == proof[k] for k in ("samples", "images", "callbacks")),
                "Different totals between paired and task checks")
        cases[key] = result
    return dict(schema=1, revision=entry.asm.REVISIONS["X2"], cases=cases, controls=controls(image))


def signature(part):
    sites = part["sites"]
    require(sum(sites.values()) == part["callbacks"] and all(len(k) == 6 and int(k, 16) in full.SITES and
            type(n) is int and n > 0 for k, n in sites.items()), "Invalid site counts")
    require(part["retained"] == sites["00819D"] and part["players"] == sites["00CEA4"] == sites["00CEA8"]
            and sites["7E2000"] == sites["7E2042"] == part["idle"]+len(part["holds"])+part["retained"]
            and sites["008105"]+len(part["holds"]) == sites["7E2000"], "Invalid task accounting")
    commands, payload = map(sum, zip(*part["byKind"].values()))
    require(commands == part["dma"] and payload == part["payload"] and
            part["byKind"]["oam"] == [sites["008105"], 544*sites["008105"]], "Invalid transfer totals")
    return tuple(part[k] for k in ("callbacks", "ports", "players", "retained", "idle", "dma", "payload"))


def verify(data):
    require(data["schema"] == 1 and data["revision"] == entry.asm.REVISIONS["X2"] and
            set(data["cases"]) == set(full.END), "Wrong movies or revision")
    require(data["controls"] == [
        [[], 24, 0xFCA8, 95], [["capacity"], 32, 0xFCA8, 32],
        [["capacity", "capacity"], 40, 0xFCA8, 95], [["marker"], 32, 0xFCAB, 32],
        [["capacity", "marker"], 40, 0xFCAB, 32],
        [["capacity", "capacity", "marker", "marker"], 56, 0xFCAB, 32]], "Changed descriptor control")
    previous = json.loads(entry.DEST.with_suffix(".json").read_bytes())
    entry.verify(previous)
    expected = {
        "MN": ((31396, 24684, 727, 65, 827, 2358, 719440), (28106, 22350, 727, 65, 662, 2193, 629680),
               (18220, 11432, 422, 63, 359, 1047, 353952)),
        "MB": ((24357, 21311, 609, 30, 744, 2084, 637488), (21067, 18977, 609, 30, 579, 1919, 547728),
               (10933, 7754, 302, 21, 281, 715, 250736))}
    for key, item in data["cases"].items():
        old = previous["cases"][key]
        mn = key == "MN"
        late, play = item["late"], item["play"]
        holds = [484, 491] if mn else []
        require(item["samples"] == full.END[key]+1 and item["images"] == len(full.screens(key)) and
                item["holds"] == [*range(1, 24), *holds] and play["holds"] == holds and not late["holds"],
                "Incorrect post windows")
        require(tuple(map(signature, (item, play, late))) == expected[key], "Inconsistent worker window")
        sites = item["sites"]
        short = sum(sites.get(f"{pc:06X}", 0)-late["sites"].get(f"{pc:06X}", 0) for pc in entry.SITES)
        require(short == old["proof"]["callbacks"] and item["ports"]-late["ports"]+1 == old["ports"] and
                item["players"]-late["players"] == old["players"] and
                all([a-b for a, b in zip(item["byKind"][name], late["byKind"][name], strict=True)] == value
                    for name, value in old["dma"].items()), "Different 495-display prefix")
        start = 686 if mn else 610
        motion = ([[254992, 151372], [254992, 152012], [254992, 151500]] if mn else
                  [[255304, 151499], [256445, 151499], [256445, 151499]])
        require(item["heart"] == dict(start=start, grants=[start+84, start+88], clear=start+89,
                move=start+90, heldCalls=89, release=motion), "Wrong pickup timing or first motion")
        worker = item["worker"]
        loads = [[491, 12], [506, 0], [548, 12]] if mn else [[484, 12]]
        exits = [491, 505, 508, 511, 525, 534, 547, 549, 561, 569, 580] if mn else [487, 503, 511, 522]
        require(worker["starts"] == loads and worker["replaced"] == [x[0] for x in loads[1:]] and
                worker["exits"] == [[54, 64], *[[i, DECODER] for i in exits], [584 if mn else 527, SLOT]]
                and sites["008157"] == len(exits)+2 and sites["00AD38"] == len(loads), "Wrong task lifetime")
        waits = [[76, 74], [9, 9], [2, 2], [6, 6]] if mn else [[34, 34], [4, 4], [1, 1], [4, 4]]
        require(worker["suspensions"] == dict(zip(REASONS.values(), waits, strict=True)) and
                worker["flags"] == ([564] if mn else [525]), "Saved loader state changed")
        # Counts include two requests to replace a suspended stack, with no RTS on the old stack.
        out, back = map(sum, zip(*waits))
        require(out-back == len(worker["replaced"]) and
                sites["008156"] == sites["008105"]+15+back+item["retained"] and
                sites["00817E"] == sites["008105"]+16+out, "Unaccounted stack change")
        deep = worker["deep"]
        require([[i, budget] for i, _, budget in deep] == (
                [[526, 69], [527, 40], [528, 32], [562, 69], [563, 0], [564, 32], [581, 32], [582, 32]]
                if mn else [[504, 32], [505, 32], [523, 66], [524, 0], [525, 32]]) and
                all(reason == ("capacity" if budget >= 64 else "marker") for _, reason, budget in deep) and
                worker["excess"] == ([[37, 32, 69]]*2 if mn else [[34, 32, 66]]) and
                worker["contributions"] == sites["00AE88"] == (18 if mn else 9) and
                worker["double"] == (3 if mn else 1), "Wrong descriptor wait")


def render(data):
    verify(data)
    cases = data["cases"]
    overview, waiting, dma, dispatch = [], [], [], []
    for key, name in (("MN", "Neons"), ("MB", "Burner")):
        item = cases[key]
        worker = item["worker"]
        for start, group in ((1, item), (189, item["play"]), (496, item["late"])):
            values = [group[k] for k in ("players", "idle", "retained")]
            values += [len(group["holds"])]
            values.extend(group[k] for k in ("callbacks", "ports", "dma", "payload"))
            overview.append(f"| {name} {start}–{full.END[key]} | "+" | ".join(f"{n:,}" for n in values)+" |")
        for i, reason, amount in worker["deep"]:
            waiting.append(f"| {name} | {i} | {reason} | {amount} | {i+1} |")
    for kind in ("oam", "full", "partial", "general", "tiles"):
        values = [f'{count:,} / {size:,}' for count, size in [c["byKind"][kind] for c in (cases["MN"], cases["MB"])]]
        dma.append(f"| {kind} | "+" | ".join(values)+" |")
    for address, reason in REASONS.items():
        values = [f"{a} / {b}" for a, b in [c["worker"]["suspensions"][reason] for c in (cases["MN"], cases["MB"])]]
        dispatch.append(f"| ${address-2:04X} | ${address:04X} | {reason} | "+" | ".join(values)+" |")
    return f"""# P01 • Which Moth workers resume and which restart

On X2 USA, **95 decoder suspensions preserve a player update**.
The only missing player calls after READY are still Neons 484 and
491. The two normal-speed captures and their individually advanced
counterparts agree through inputs 917 and 797. These are observations
of the original code. [The continuous CPU model through 495](p01-moth-gameplay.md)
and [the first switch](p01-moth-switch.md) are separate checks.

## Counts per mode

The three rows per route overlap. Idle counts saved $8100 or $8103.
Retained counts negative decoder polls that hand over a new post.
Blocked counts vectors with an earlier post still outstanding. These
three columns partition each range. The first 23 blocked entries
belong to the interrupted transfer before READY. Port counts exclude
the initial synchronization row. The original [495-display
receipt](p01-moth-entry.md) includes that row.

| Range | $CEA4 | Idle | Retained | Blocked | CPU hooks | Writes | DMA starts | DMA bytes |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(overview)}

The collector checks 918 low-WRAM samples and 38 image checkpoints
for Neons, 798 and 34 for Burner. It also checks the five memory
domains at each image checkpoint and compares both streams of
monitored writes. Each mode reported one Waterbox hash warning
and two X11 BadMatch diagnostics. The comparisons include actual
decoded RGBA and PNG digests. There is no XSharp screen comparison.

| Transfer list | Neons starts / bytes | Burner starts / bytes |
|---|---:|---:|
{chr(10).join(dma)}

## Required task order

* The [scheduler](../native-code/x2/x2-boot-scheduler.md) tests
  $0030+X in slots zero through five. State 1 starts with the stack
  at +6. State 2 decrements the byte at +1 and resumes on zero
  with the stack at +4. The final slot is different. $00:812B
  (file $00012B) clears $09CE before that dispatch. State 1 starts
  a fresh decoder, states above 1 restore it without decrement.
* Of 3,916 Neons and 1,574 Burner visits to $00:8186, 65 and 30
  see a negative post. The [yield](../native-code/x2/x2-shared-0081bd.md)
  at $00:819D (file $00019D) returns to $80F8 with S=$02B5,
  M16/X8. The post survives through admission and the player
  call. Slot six resumes after the clear at $8156 with S=$02BA,
  M8/X16. All 95 returns use this order.
* The [slot-one producer](../native-code/x2/x2-service-00da22.md)
  starts at $00:AD38 (file $002D38). The first Neons entry at
  491 runs after the interrupted slot zero finally yields. The
  pending producer is replaced twice, on 506 and 548. The selector
  changes from $0C to $00 and back. Each fresh jump uses S=$017F.
  A saved S=$0174 may remain in $0044. The new jump does not
  execute the old RTS. Burner starts once at 484. The final
  producer exits are Neons 584 and Burner 527.
* The [decoder](../native-code/x2/x2-resource-worker.md) finishes
  eleven times on Neons and four on Burner. A completed decoder
  does not imply a completed producer. On Neons 505 it finishes
  with the producer still waiting. The next fresh dispatch
  replaces the pending producer before it consumes the result.

## Why the same producer can yield four ways

$00:ADCE calls $815F after saving DB=$2A and installing DB=$06.
Read the saved return word of the outer JSR at S+9. The first two
paths use S=$0174. The descriptor builder adds eight bytes of
stack depth and yields at S=$016C. Each cell below counts outgoing
suspensions and observed returns on that stack.

| Call | Saved word | Reason | Neons out / back | Burner out / back |
|---|---|---|---:|---:|
{chr(10).join(dispatch)}

At RTS $00:8156, compare P after PLP, PLY and PLX. Saved P is at
S+1, Y at S+2, X at S+4, the inner return $ADD0 at S+6 and the
bank at S+8. Word PLX sets N/Z last. On Neons 564 and Burner 525,
X=0 turns the saved $25 into $27. The other flags survive.

### Capacity and the one-byte marker

At $00:AE51 (file $002E51) with DB=$2A, M8/X16, compare the old
$1F38 to $40 before charging. At $AE88 store the sum of the
old value and the descriptor count shifted right once. Neons
526 and 562 accept 37+32=69. Burner 523 accepts 34+32=66.
The **next** descriptor then waits at $AE58. That wait preserves
Y. The cursor X reloads from $A4 once a resume reaches $AE60.

The $FF marker at $2A:Y is a second condition. $AE6A yields at
least once even with an empty budget. At $AE72 a high counter
branches back to the same wait. Only after it drops below 64
does the producer reload X and advance Y by one. The charges
above therefore give two successive waits at the same Y. The
table distinguishes the saved return word on each display.

| Route | Yield | Reason | End $1F38 | Resume |
|---|---:|---|---:|---:|
{chr(10).join(waiting)}

The [six CPU controls](../../../tools/parity/native_x2_moth_workers.py)
start at $AE51 with X=24. At $2A:FCA8 a starting budget of 63
accepts a 32-unit charge, giving 95. With 64 it yields, then
retries the same Y. At the marker $2A:FCAA the sequence of supplied
budgets 64, 64, 63, 64, 0 gives two capacity waits and two marker
waits. Varying the peer cursor by eight per pass returns X=56,
Y=$FCAB, A=32 at $AE88. The descriptor bytes come from the pinned
ROM. The peer budgets in this control are synthetic.

## A player call can still hold position

[The Heart Tank](../native-code/x2/x2-life-cycle.md) at item slot
$1518 provides a second test of task admission in both recordings.
Keep this separate from ordinary health pickups in B99. The first
pickup update already moved X before the item sets its seven gates.
The next **89** calls at $CEA4 all return with unchanged position.
The logic counter $09CC continues advancing on every one.

| Route | Item enters | First grant | Second grant | Gates clear | Motion resumes |
|---|---:|---:|---:|---:|---:|
| Neons | 686 | 770 | 774 | 775 | 776 |
| Burner | 610 | 694 | 698 | 699 | 700 |

The first row of item state has +$26=4 and +$27=80. At +80 the
state advances to step 4. Each fourth update grants a point.
Current and maximum HP at the end of a display go from 26 through
27 to 28. $1F25..2B are all 1 through +88, then clear at +89
while player state $0018 and acquisition byte $1F4F=6 remain.
On +90 the item retires, $1F4F clears and motion resumes. $09E6
is already 1 before pickup and remains 1 throughout these windows.

On Neons 776, Y in units of 1/256 pixel goes from 151,372 at
$CEA4 to 152,012 at $CEA8. At $CF49 it is 151,500, matching
the final sample. The later correction is exactly two pixels.
Use both checkpoints before attributing the difference to the
player routine. On Burner 700, X advances from 255,304 to
256,445 and stays there at $CF49. Y remains 151,499.

The [floor writer](../native-code/x2/x2-shared-02dcde.md#08d256)
is $08:D261 (file $045261). The [isolated CPU replay](../../../tools/parity/test_x2_moth_workers.py)
uses the preceding memory sample, current interrupt and movie
input. It checks the callback clocks from RTI through $CF49.
With D=0, DB=$06, X=$09D8 and M16/X16, $D256 masks $08 with
$007F, adds the player's integer Y and subtracts $00. On Neons,
593 + 0 − 2 gives 591. The STA writes only $09E0..E1, preserving
fraction $CC in $09DF. On Burner, 591 + 6 − 6 leaves 591 with
fraction $CB. After SEP #$20, $D265 clears player +$2F.
This trace isolates the store without assuming all later actor
and camera states match.

## How to check

Use Python 3.14. Run the [collector](../../../tools/parity/linux_x2_moth_full.py)
with `--key MN` and `--key MB`, each in `--mode normal` and
`--mode paused-a`. Supply `--base` outside Git and the private
`--emulator`, `--movie`, `--image` and `--firmware` paths. Keep
the emulator, movies, original graphics, inputs, trace rows and
state files outside the repositories. The allowed automatic pause
in normal mode requires the last selected input to coincide with
the true end of the read-only movie.

```sh
python tools/parity/native_x2_moth_workers.py
python tools/parity/native_x2_moth_workers.py --base "$XSHARP_TEST_MOTH_FULL" --root "$XSHARP_TEST_SCENE_DIR" --write
python -m unittest discover -s tools/parity -p 'test_x2_moth_workers.py'
```

The second command also needs `XSHARP_TEST_ROM_X2` for the approved
USA revision `{data["revision"]}`. The [aggregate receipt](p01-moth-workers.json)
covers scheduled hooks and counters. It does not establish full
processor coverage, X1/X3 timing or whole-scene engine parity.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path)
    parser.add_argument("--root", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    require(bool(args.base) == bool(args.root) and (not args.write or args.base), "Supply both private paths")
    receipt = DEST.with_suffix(".json")
    data = evidence(args.base, args.root) if args.base else json.loads(receipt.read_bytes())
    page = render(data)
    for suffix, text in ((".json", json.dumps(data, indent=2)+"\n"), (".md", page)):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified X2 Moth worker admissions through both terminal inputs.")


if __name__ == "__main__":
    main()
