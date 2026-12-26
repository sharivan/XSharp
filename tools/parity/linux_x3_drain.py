"""Master-clock and image receipts for the X3 stage-04 BG3 release on BizHawk 2.11."""
from collections import Counter, defaultdict
from dataclasses import dataclass
from hashlib import sha256
import json
import re

import linux_probe_series as series
from linux_probe_series import Trial, digest, require, u16
from linux_x3_water import pilot

TRIALS = {
    "pilot": Trial("85c43de05eef71eb0567b53ca3bcfebf95ae8a83cd9170b5a72f6b91403c22b7",
        pilot_hash="6E20AC76E01FCE3E0AB80C2DDA919DDD9EA2AC675345582E237361C4F72E4546"),
    "walk": Trial("7e423683e87d8cf3b3b02e7e269ff382fdc52f656c99db9bbcdbcc3761513d3d", "pilot", 4380),
    "walk-no-water": Trial("ac95af97b97b87b1239f5113472defa5bd130b6d9865ad38c3689cf7ca323562", "walk", 4993),
    "walk-observer": Trial("c6ae4741a679ce6bb85b6ff7b501d81a67bb83f31d0a0170bfe40863dc272ee0", "walk", 4993),
    "walk-md": Trial("9a18ee65da608621d757750ac28b09faed59a504e8b7f965350ee8793208c676", "walk", 4993),
    "walk-hd": Trial("ac3b40f2343944c22e0870d6dbd2b3f2d7d1a333b06dc5681fe036a3da1536c8", "walk", 4993),
    "wait": Trial("026fd7b855651db56fd2a813a0dfde1b1dcbec561db6f654f61d10a43dc490ee", "pilot", 4380),
    "wait-no-water": Trial("2082b38ae581bae21743dce8f8d0857722be22bc785e9150388ed7cd34340b8e", "wait", 5001),
    "wait-observer": Trial("61a72280c70b423c541adbc55a0d8f3115819e4a9fe96d37511ca7e877279cea", "wait", 5001),
    "duck": Trial("97cdaf4ed94af252aac23d7fd92ba7ff05f6f926def673a0902f530b25668645", "pilot", 4380),
    "duck-no-water": Trial("16eb250bb392af2db1b805f53b66e86a9262e47477f8c549678dd0fc01096f19", "duck", 5012),
    "duck-observer": Trial("06b920e56c11a9d2f4aa3f8ea4c0128d9eb57b1e2ecd4a22ea1f0c09e4aeb784", "duck", 5012),
    "sprint": Trial("88f7075fed3bd02242dfd220d1ad47452a755462de07a8e5484c211c9936dd4e", "pilot", 4380),
    "sprint-no-water": Trial("3b1450fea7847c3c805124d204d17c48d2a10b3a71af66abbf45dd77c0848592", "sprint", 4960),
    "sprint-observer": Trial("349db13c114b7c9a5367c02921106cb8b3c7cff7211c0d929214e0ab0e1410a7", "sprint", 4960),
    "sprint-md": Trial("2da85989c283fcab425f96446ffd224a2c95118dc77573b2ebdc3da4ee55aced", "sprint", 4960),
    "sprint-hd": Trial("30e8ff6813a53336e38c0fc5155feefa3343c4837ead832a76f3ed4bb05bbacb", "sprint", 4960),
    "jump": Trial("46eb4ae4842e9ac3d49ad6b0f7debbf91eb750e9c8749c6b8fd48f1fa0eb0bbc", "pilot", 4380),
    "jump-no-water": Trial("a4f44e31510e6a2be04720403bbaa21dd70c10bb96661bf7e71a4710d7f0476f", "jump", 4998),
    "jump-observer": Trial("6e89f847f11f9c850fa35f7dd705a722c3e4a8807008ba4d59608eecd21f23d7", "jump", 4998),
    "jump-md": Trial("cd7c5edc4484f97a21121d187f7f0cb25f60ac285a7b3244d5c8ec1d66219e34", "jump", 4998),
    "jump-hd": Trial("0eb5360f0289d96654e45f86d47c136edd82d9b43996dc07493cebd08566d822", "jump", 4998),
    "charge": Trial("35bf2af3fa8560759d6c7c2738e6bdd10af6941d300ba46b0cba46a7f93d7b14", "pilot", 4380),
    "charge-no-water": Trial("638c972418b4c46ac4852e308bf65d2a1f1abba32ce2645bb48c274896910a09", "charge", 5023),
    "charge-observer": Trial("5de392bb8e626c57d46c304b8057ecd85442a6b1ff67b1b6bdf4c0c1731e3f90", "charge", 5023),
    "charge-md": Trial("2b30ab0c30c4e5b357566517a5aee5c7a931aab1152786d3f54d387619f39a11", "charge", 5023),
    "charge-hd": Trial("d7d0ea9ea9c3a47509f8d43bf015acc6fd942aebd03897e62a49dd25a53a0cbe", "charge", 5023),
    "charge-pal": Trial("89bc0ea34692ac3013a700d3761ad5a9b6a24707487218615b406ebe362f8bd8", "charge", 5023),
    "charge-oam": Trial("d045837e8e91bc9cab7e0c330f7d10b83dc5bc72d744f0acebb14d2f002a84b5", "charge", 5023),
    "charge-nopalette": Trial("703c0d5b4229fea17ef2375753a2d32d740c169f86100fb3e2eca2db555c7b4c", "charge", 5023),
    "charge-cancel": Trial("089d029ad1d1422926563061f57189f5e4e929c060b3f5ba1bd9883abc7a93fc", "charge", 5023),
    "walk-one": Trial("0bb07d722ed524aaad917ce1a7020178af6beba5cd0e56008d1bf8aa72027579", "walk", 4993),
    "walk-one-no-water": Trial("3b0bb2565bd081a84d2133810826922e132b6d730948baa62ac9027d6d6e8d84", "walk", 4993),
    "walk-eight": Trial("b9a6bc20647e6cd4aa4e7d6871d6460164b130efd82a17c952cbbe0b0550ef32", "walk", 4993),
    "walk-eight-no-water": Trial("955de302efa684de4cd06b59ab86bee1c355b5f879ac7fb112336f9c21367233", "walk", 4993),
    "walk-bit": Trial("86acc1b47c1a9ad0273c62ae6fb5856cf97cfe76851d325f9a5f94810a4d0e6b", "walk", 4993),
    "walk-bit-no-water": Trial("4e3964c4acd55cd47fbc5f70d3983a1ccccb140a5789b3b348a8f6f2824615b8", "walk", 4993),
    "walk-other": Trial("115ba800676dfd9bf9e748bde9adfe8f392c86fb17a96937c43142567439e2a7", "walk", 4993),
    "walk-other-no-water": Trial("5fd123301136ea6802168a68f4c0b8de75a9aaf3eae308d4e339bfaf8b208512", "walk", 4993),
    "charge-small": Trial("57f35ff273aaf9971c1058b1fb08277f217874323e5e17b610109d4795c97d3b", "charge", 5023),
    "charge-small-no-water": Trial("2aae17979beb5684d9e97f55cf23b822a60a500ebaf319693fb2acb7efbc45ae", "charge", 5023),
    "charge-small-low": Trial("f89c16a0d6378fdab6f43ea5ffa804e190bfd0b6c3490fe10a1ebfc1bb15665d", "charge", 5023),
    "charge-small-low-no-water": Trial("2f78a84aef68bf071d925258cbab41e823bd714dd72584b5556880b73d4a31bc", "charge", 5023),
    "walk-len528": Trial("ada97968640f2e9339bdef218cb43fba58d366391e0573f8a28da6f8f41a7bb8", "walk", 4993),
    "walk-len528-no-water": Trial("047ef0fc8864ac878dd936157c57c0847970d80424bed9259885af2cc30e5b0a", "walk", 4993),
    "charge-len500": Trial("8db0f8ae910dd9a8c4fcfddd4e8662a96a5bc14fd416b12b0dcf29c865b921bb", "charge", 5023),
    "charge-len500-no-water": Trial("7b8e59232cd8650f809df83b7d71d7d67398adb01673f2f238900c2e793096eb", "charge", 5023),
    "wait-len531": Trial("86d0dedbfb3774fac419640fd8ed656d63fc97e41a3e5506213615f5517bb3c1", "wait", 5001),
    "wait-len531-no-water": Trial("836abf6e8acdc22aa7bef9ac013a7cdfd7057694d946a411fbd56b3adc4d7078", "wait", 5001),
    "walk-len527": Trial("660a84974f486dece456aeaaf411f40742026a177165ec45d3a857adc9673233", "walk", 4993),
    "walk-len527-no-water": Trial("433d0e2a85e1afbd124bf3dca4cbac17d0ec4b9995bcb06870c61f93fe523076", "walk", 4993),
    "walk-len529": Trial("391288cc5c96778bec0df9bf58478a089c5616918b04c6152b6055e285f8b147", "walk", 4993),
    "walk-len529-no-water": Trial("5de7558a8c4afef2489056439a243069642d962e754ca7f04fb52289bec9d10e", "walk", 4993),
}

ROUTES = ("walk", "wait", "duck", "sprint", "jump", "charge")
# "duck" is the recipe filename for intermittent shots. It never presses Down.
NAMES = ("Walk", "Delay 7", "Delay 16 and Y pulses", "Dash", "Jump and shoot", "Hold Y")
LIMITS = ("wait-len531", "walk-len527", "walk-len528", "charge-len500", "walk-len529")
EXTRA = ("walk-one", "walk-eight", "walk-bit", "walk-other", "charge-small", "charge-small-low")
FIELDS = "frame lag stage playerX playerY cameraX cameraY bg3x bg3y math window".split()
LISTING = ("001FF3", "7E2000", "7E2073", "7E20B6", "7E2316", "7E233E", "39B861",
           "39B876", "04D1EF", "04D1F7", "04D1FE", "04D210", "04D211", "04D216",
           "39B87A", "39B81C", "39B826", "W06212C", "39B829", "39B860")
WALK = ("04D1EF", "04D1F2", "04D1F4", "04D1F7", "04D1FA", "04D1FC", "04D1FE",
        "04D200", "04D203", "04D205", "04D208", "04D20B", "04D20D", "04D210")
BRANCHES = {"other": (*WALK[:3], "04D1F6"), "bit": (*WALK[:6], "04D211", "04D213", "04D216"),
            "normal": WALK}
SLOTS = ((0x0B48, 0x0CC8, 32), (0x0D18, 0x10D8, 64), (0x10D8, 0x1318, 64),
         (0x1318, 0x1518, 64), (0x1518, 0x1818, 48), (0x1818, 0x1D18, 32),
         (0x1D18, 0x1E18, 16))


@dataclass(frozen=True)
class Edge:
    site: str
    tick: int
    v: int
    h: int
    pc: int
    a: int
    x: int
    y: int
    d: int
    p: int
    value: int
    counter: int
    action: int
    step: int
    control: int
    input_ce: int
    input_d0: int
    input_d1: int
    input_d5: int
    tm: int
    ts: int
    enable: int
    wet: int
    height: int
    descriptor: int
    status: int

    def when(self, base):
        return [self.tick-base, self.v, self.h]


def read_log(folder):
    lines = [s.split() for s in (folder/"receipt.txt").read_text("ascii").splitlines()]
    require(lines[0] == ["core", "2.11", "BSNESv115+", "Lua", "5.4"], "Different core")
    starts = [int(s[1]) for s in lines if s[0] == "begin"]
    require(len(starts) == 1 and lines[-1] == ["end", str(starts[0]+3)], "Incomplete exit")
    initial = starts[0]
    events, before, other = defaultdict(list), {}, defaultdict(list)
    for s in lines:
        require(s and s[0] in {"core", "begin", "end", "loaded", "edge", "before", "entry",
                               "advance", "mask", "unmask", "omit", "prior", "undo", "suppress",
                               "restore", "length", "restoreY"}, "Unknown event")
        if s[0] == "edge":
            require(len(s) == 28, "Bad observation width")
            hit = Edge(s[2], *map(int, s[3:]))
            require(0 <= hit.h <= 339 and 0 <= hit.v < 262 and not (hit.tick & 1),
                    "Out-of-range PPU observation")
            require((hit.site.startswith("W") and 0 <= hit.value <= 255)
                    or (hit.pc == int(hit.site, 16) and hit.value == -1), "PC or port mismatch")
            events[int(s[1])].append(hit)
        elif s[0] == "before":
            require(len(s) == 15 and int(s[1]) not in before, "Bad inventory")
            before[int(s[1])] = (*map(int, s[2:14]), s[14])
        else:
            other[s[0]].append(s[1:])
    numbers = list(range(initial, initial+4))
    require(list(before) == numbers and (not events or list(events) == numbers), "Observation order")
    return initial+2, events, before, other


def trace(folder, initial):
    """Segment the execution callbacks at the WRAM trampoline in bank zero."""
    paths = defaultdict(list)
    i = initial-1
    last = -1
    for row in (folder/"cycles.csv").read_text("ascii").splitlines():
        t, pc = row.split(",")
        t = int(t)
        require(t > last and not t & 1 and re.fullmatch("[0-9A-F]{6}", pc), "Invalid CPU clock")
        if pc == "001FF3":
            i += 1
        paths[i].append((t, pc))
        last = t
    require(list(paths) == list(range(initial, initial+4)), "Expected four distinct NMIs")
    for rows, stop in zip(paths.values(), ("39B871", "39B871", "39B860", "7E233E")):
        require(rows[1] == (rows[0][0]+32, "7E2000") and rows[-1][1] == stop, "Wrong trace endpoint")
    return paths


def beam(phase, elapsed, short):
    """NTSC non-interlace onset at V=225. Only V=240 can be four clocks short."""
    count = phase+elapsed
    if short and count >= 15*1364:
        if count < 16*1364-4:
            return 240, (count-15*1364)//4
        count += 4
    line, x = divmod(count, 1364)
    return (225+line) % 262, (x-2*(x > 1292)-2*(x > 1310))//4


def infer(edges):
    """Resolve the two-clock phase and, when visible, the short-field choice."""
    first = edges[0]
    require(first.site == "001FF3" and first.v == 225 and first.h < 100, "Unexpected NMI onset")
    valid = [(ph, skip) for ph in (4*first.h, 4*first.h+2) for skip in (False, True)
             if all(beam(ph, h.tick-first.tick, skip) == (h.v, h.h) for h in edges)]
    require(len({ph for ph, _ in valid}) == 1, "Inconsistent or ambiguous master phase")
    return valid[0][0], valid[0][1] if len(valid) == 1 else None


def only(edges, key):
    hits = [h for h in edges if h.site == key]
    require(len(hits) == 1, f"Expected exactly one {key}")
    return hits[0]


def summary(edges, path, end):
    phase, short = infer(edges)
    by_time = dict(path)
    require(all(by_time.get(h.tick) == h.site for h in edges if not h.site.startswith("W")),
            "PC and register callbacks disagree")
    require([q.tick for q in edges] == sorted(q.tick for q in edges), "Unordered callback")
    anchor = only(edges, "7E2000")
    require((anchor.tick, anchor.site) == path[1], "Wrong interrupt origin")
    enable = [h.value for h in edges if h.site == "W06420C"]
    mdma = [h.value for h in edges if h.site == "W06420B"]
    require(len(enable) == 2 and enable[0] == 0 and enable[1] in (0, 128), "HDMA order")
    if end:
        require(enable[1] == 0 and only(edges, "7E233E").enable == 0, "Late HDMA release")
    else:
        require(short is not None and only(edges, "39B861").height == anchor.height,
                "Missing field transition or wrong pre-increment height")
    stop = edges[-1]
    return dict(jumpTick=path[0][0], phase=phase, shortLine240=short, origin=anchor.tick,
                nmiVH=[anchor.v, anchor.h], count=len(path), end=stop.site,
                endAt=stop.when(anchor.tick), mdma=mdma, hdma=enable,
                action=anchor.action, control=anchor.control, logic=anchor.counter,
                before=anchor.height, after=stop.height, descriptor=stop.descriptor, c4=stop.enable)


def render_rows(v, line_clock):
    """Fast PPU queues a line after stepping to clock 512. The first visible line is V=1."""
    require(1 <= v <= 224 and 0 <= line_clock < 1364 and line_clock % 2 == 0, "Invalid beam time")
    return v - int(line_clock <= 512)


def release(edges, path):
    """Check CPU branch and identify the end of the store separately from its callback."""
    anchor = only(edges, "7E2000")
    start = only(edges, "39B861")
    entered = only(edges, "39B876")
    helper = only(edges, "04D1EF")
    shared = only(edges, "39B81C")
    op, hook, bus = (only(edges, key) for key in ("39B826", "W06212C", "39B829"))
    end = only(edges, "39B860")
    require(start.height == 1534 and entered.height == 1535 and start.d == 0x1D78
            and start.p & 0x30 == 0x30 and start.counter == (anchor.counter+1) % 256,
            "Different release slot or widths")
    require((op.a & 255, op.tm, hook.value, hook.pc, bus.pc) == (19, 19, 19, 0x39B829, 0x39B829)
            and (hook.tick-op.tick == 24 or (hook.tick-op.tick == 64 and op.h < 135 < hook.h))
            and bus.tick-hook.tick == 6, "Unexpected TM store phase")
    require((end.descriptor, end.status, end.wet, end.enable) == (0, 65, 0, 128)
            and (op.descriptor, op.wet, op.enable) == (1, 1, 128), "Deferred release mismatch")
    require(start.tick < entered.tick < helper.tick < shared.tick < op.tick, "Wrong release order")
    pcs = [p for t, p in path if helper.tick <= t < only(edges, "39B87A").tick]
    branch = "other" if helper.action != 30 else ("bit" if helper.control & 16 else "normal")
    require(tuple(pcs) == BRANCHES[branch], "Different action path")
    select = {h.site: h.when(anchor.tick) for h in edges if h.site in LISTING}
    require(len(select) == sum(h.site in LISTING for h in edges), "Repeated release tap")
    ports = [[h.site[1:], h.value, *h.when(anchor.tick)] for h in edges if h.site.startswith("W")]
    require([p[:2] for p in ports[-6:]] ==
            [["06212C", 19], ["06212D", 0], ["062124", 0], ["062130", 0],
             ["062131", 0], ["06212E", 0]], "Release ports")
    phase, short = infer(edges)
    require(short is not None, "Unobserved line 240")
    raw = phase+bus.tick-edges[0].tick-(262-225+bus.v)*1364+4*short
    require(beam(phase, bus.tick-edges[0].tick, short) == (bus.v, bus.h), "Beam mismatch")
    return dict(elapsed=bus.tick-anchor.tick, writeClock=bus.tick, v=bus.v, h=bus.h,
                lineClock=raw, predictedRows=render_rows(bus.v, raw),
                fromEvent=bus.tick-start.tick, helperPath=branch, helperInstructions=len(pcs),
                action=helper.action, control=helper.control, visit=select, ports=ports)


def span(path, start, stop):
    pcs = [p for _, p in path]
    a = pcs.index(start)
    b = pcs.index(stop, a+1)
    return dict(clocks=path[b][0]-path[a][0], instructions=b-a)


def changes(base, control):
    """Compare intervals sharing the exact same PCs up to and including the next fetch."""
    def through(path):
        result = []
        for t, p in path:
            result.append((t, p))
            if p == "39B829":
                return result
        raise ValueError("No fetch after release")
    a, b = through(base), through(control)
    require([p for _, p in a] == [p for _, p in b], "Different path under DMA control")
    shifts, other = Counter(), []
    for (t, pc), (u, _), (x, _), (y, _) in zip(a, a[1:], b, b[1:]):
        d = (u-t)-(y-x)
        if abs(d) == 40:
            shifts[d] += 1
        elif d:
            other.append(dict(pc=pc, normal=u-t, control=y-x, difference=d))
    combined = sum(k*v for k, v in shifts.items())+sum(e["difference"] for e in other)
    require(combined == (a[-1][0]-a[1][0])-(b[-1][0]-b[1][0]), "Missing stall intervals")
    return dict(earlierBy=combined, plus40=shifts[40], minus40=shifts[-40], others=other)


def inventory(w, omitted):
    records = []
    for lo, hi, stride in SLOTS:
        for p in range(lo, hi, stride):
            if w[p] and p not in omitted:
                records.append(f"{p:04X}={w[p]:02X}.{w[p+10]:02X}.{w[p+1]:02X}.{w[p+2]:02X}")
    return records


def check_control(key, n, other, prior, entered):
    """Check modifications against the actual pre-advance state, including the small-effect pool."""
    base = key.split("-")[0]
    count = {"walk-one": 1, "walk-eight": 8}.get(key, 0)
    omitted = [p for p in range(0x1818, 0x1D18, 32) if prior[p] and prior[p+10] == 51][:count]
    expect = [[str(n), f"{p:04X}", *[str(prior[p+j]) for j in (0, 10, 1, 2)]] for p in omitted]
    require(len(omitted) == count and other["omit"] == expect, "Wrong effect budget")
    slots = inventory(prior, omitted)
    require(",".join(s for s in slots if int(s[:4], 16) >= 0xD18) == entered[-1],
            "Mismatch in six recorded pools")
    small = [s for s in slots if int(s[:4], 16) < 0xCC8]
    require(small == (["0B48=FF.01.01.00"] if base == "charge" else []), "Wrong charge slot")
    mask = key in ("charge-small", "charge-small-low")
    require(other["mask"] == ([[str(n), "00DC2B", "255", "1"]] if mask else [])
            and other["unmask"] == ([[str(n), "00DC3E", "0", "1"]] if mask else []),
            "Unmatched charge slot restore")
    writes = {"walk-other": ["09DA", "30", "28"], "walk-bit": ["0A7D", "0", "16"],
              "charge-cancel": ["0A7D", "1"], "charge-small-low": ["00A2", "1"],
              "charge-nopalette": ["00A2", "1"]}
    change = writes.get(key)
    require(other["prior"] == ([[str(n), *change]] if change else []), "Unexpected input change")
    undo = change and len(change) == 3
    require(other["undo"] == ([[str(n), change[0], change[2], change[1]]] if undo else []),
            "Unexpected helper restore")
    length = int(key.split("len")[1]) if key in LIMITS else 544
    require(other["length"] == ([[str(n), "7E2059", "544", str(length), "36"]] if length != 544 else [])
            and other["restoreY"] == ([[str(n), "7E205C", str(length), "544", "36"]]
                                      if length != 544 else []), "Wrong OAM length or Y restore")
    return dict(oamLength=length, active=slots, excluded=[f"{p:04X}" for p in omitted], chargeSkipped=mask,
                beforeHelper=change, pendingPalette=prior[0xA2],
                player=[u16(prior, 0x9DD), u16(prior, 0x9E0)],
                image=prior[0x9EF] & 127, marker=prior[0x9E7])


def suppressed(key, n, log, path):
    mode = key.partition("-")[2]
    all_dma = ["7E2073"] + (["7E20B6"] if key.startswith("charge") else [])
    required = {"hd": ["7E2316"], "md": all_dma, "pal": ["7E20B6"], "oam": ["7E2073"]}.get(mode, [])
    controls = log["suppress"]
    require([s[1] for s in controls] == required and len(controls) == len(log["restore"]),
            "Wrong disabled channels")
    table = dict(path)
    adjacent = {a: b for (a, _), (b, _) in zip(path, path[1:])}
    for change, revert in zip(controls, log["restore"]):
        frame, pc, at, a, p = change
        restored, target, next_at, modified, original, after = revert
        require(frame == restored == str(n) and original == a and p == after
                and int(a) & 255 == (128 if mode == "hd" else 1) and int(modified) == int(a) & 0xFF00
                and adjacent.get(int(at)) == int(next_at)
                and table.get(int(at)) == pc and table.get(int(next_at)) == target
                and int(pc, 16)+3 == int(target, 16), "Change to A or P leaked")
    return required


def prefix_diff(full, dry):
    """Count the residual on X=0 and reject any hole or other changed pixel."""
    require(len(full) == len(dry) == 256*224, "Wrong display dimensions")
    count = 0
    for i, (a, b) in enumerate(zip(full, dry)):
        if a != b:
            require(i == 256*count, "Unexpected water shape")
            count += 1
    return count


def compare(folders, key, samples, release_at, target):
    paired = {"normal": folders[key], "dry": folders[key+"-no-water"]}
    if key in ROUTES:
        paired["observer"] = folders[key+"-observer"]
        _, _, original, _ = read_log(paired["normal"])
        for mode in ("observer", "dry"):
            advance, events, actual, info = read_log(paired[mode])
            require(advance == release_at and not events and original == actual
                    and info["loaded"] == [[str(release_at-3)]], "Observer state mismatch")
    else:
        for name in ("cycles.csv", "receipt.txt"):
            require(digest(paired["normal"]/name) == digest(paired["dry"]/name),
                    "Different paired trace")
    require(len({digest(x/"frames.csv") for x in paired.values()}) == 1,
            "Different memory, timing or player fields")
    hashes = {p: sha256() for p in paired}
    lines = []
    for n in samples:
        images = series.colors(paired, n, hashes)
        if "observer" in paired:
            require(images["normal"] == images["observer"], "Observer affected output")
        count = prefix_diff(images["normal"], images["dry"])
        require(count == (224 if n < release_at else target if n == release_at else 0),
                f"Image and TM timing disagree in {key} at {n}")
        lines.append(count)
    if "observer" in paired:
        require(hashes["observer"].digest() == hashes["normal"].digest(), "Different raw colors")
    return dict(**series.summary(paired, hashes, samples), changedRows=lines)


def analyze_case(folders, key):
    folder = folders[key]
    cfg = json.loads((folder/"config.json").read_text("utf-8-sig"))
    sync = cfg["CoreSyncSettings"]["BizHawk.Emulation.Cores.Nintendo.BSNES.BsnesCore"]
    require(sync["FastPPU"] is True, "Expected the fast PPU")
    n, edges, before, log = read_log(folder)
    require(log["loaded"] == [[str(TRIALS[key].seed)]], "Unexpected starting state")
    paths = trace(folder, n-2)
    records = series.records(folder, FIELDS, list(paths))
    snapshots = {i: series.memory(folder, i, row)["WRAM"] for i, row in records.items()}
    times = [dict(advance=i, **summary(edges[i], paths[i], i == n+1)) for i in paths]
    require([s["before"] for s in times] == [1532, 1533, 1534, 1535] and
            [s["after"] for s in times] == [1533, 1534, 1535, 1535], "Different drain steps")
    for i, row in records.items():
        w = snapshots[i]
        require((int(row["stage"]), int(row["lag"]), int(row["window"])) == (4, 0, 1)
                and (u16(w, 0x9DD), u16(w, 0x9E0), w[0xCA]) ==
                (int(row["playerX"]), int(row["playerY"]), int(row["math"])), "Frame alignment")
        require((w[0x1D78], w[0x8D1], w[0x1F53], w[0xC4]) ==
                ((65, 1, 1, 128) if i < n else (0, 0, 0, 128 if i == n else 0)), "Late mask")
        if i > n-2:
            prior = snapshots[i-1]
            require(before[i][:-1] == tuple(prior[a] for a in
                    (0x9DA, 0xA7D, 0x9CC, 0x8D1, 0xC4, 0xA0, 0xA1, 0xA2, 0xA3))+
                    (u16(prior, 0x1D7C), u16(prior, 0x9DD), u16(prior, 0x9E0)),
                    "Previous image does not precede NMI")
    end = release(edges[n], paths[n])
    expected = (28 if key == "walk-other" else 30,
                16 if key == "walk-bit" else int(key.startswith("charge") and key != "charge-cancel"))
    restored = (30, 0) if key in ("walk-other", "walk-bit") else expected
    for pc in ("39B861", "39B876", "04D1EF", "39B87A", "39B81C", "39B826", "39B829"):
        at = only(edges[n], pc)
        pair = expected if pc in ("39B861", "39B876", "04D1EF") else restored
        require((at.action, at.control) == pair and at.d == 0x1D78 and at.p & 0x30 == 0x30,
                f"Release input, D or width mismatch at {pc}")
    control = check_control(key, n, log, snapshots[n-1], before[n])
    ports = suppressed(key, n, log, paths[n])
    require(times[2]["hdma"] == [0, 0 if "7E2316" in ports else 128], "HDMA setup")
    probes = ["7E2073"] + (["7E20B6"] if key.startswith("charge") and key not in
                            ("charge-nopalette", "charge-small-low") else [])
    require(times[2]["mdma"] == [int(p not in ports) for p in probes], "MDMA setup")
    w = snapshots[n]
    state = dict(pending=w[0xA7B], flag84=w[0xA84], control=w[0xA7D], action=w[0x9DA])
    require((state["pending"], state["flag84"]) == ({"other": (0, 0), "bit": (0, 64)}
            .get(end["helperPath"], (128, 0))), "Unexpected pending action")
    paths_at = {f"{a}-{b}": span(paths[n], a, b) for a, b in
                (("7E209C", "7E20BB"), ("04AF15", "04AF42"), ("00DC2D", "00DC3E"),
                 ("39B861", "39B829"))}
    result = dict(frame=n, traceSha256=digest(folder/"cycles.csv"),
                  traceLogSha256=digest(folder/"receipt.txt"), framesSha256=digest(folder/"frames.csv"),
                  interrupts=times, load=control, disabled=ports, release=end, state=state,
                  pathSpans=paths_at)
    if key in ROUTES:
        touch = next(s for s in log["entry"] if int(s[1]) == 4581)
        result["door"] = dict(priorToAdvance=int(touch[0]), x=int(touch[1]), y=int(touch[2]),
                              action=int(touch[3]), counter=int(touch[4]))
    if key in ROUTES or key in EXTRA or key in LIMITS:
        result["display"] = compare(folders, key, records, n, end["predictedRows"])
    return result, paths[n]


def analyze(folders):
    proof = series.provenance(folders, "X3", TRIALS)
    pilot(folders["pilot"])
    data, paths = {}, {}
    for key in TRIALS:
        if key == "pilot" or key.endswith(("-observer", "-no-water")):
            continue
        case, path = analyze_case(folders, key)
        base = key.split("-")[0]
        if key in ROUTES:
            paths[key] = path
        elif case["disabled"] or key == "charge-cancel" or key in LIMITS:
            case["comparison"] = changes(paths[base], path)
        if key not in ROUTES:
            root = data[base]
            require(case["frame"] == root["frame"] and
                    all(case["load"][f] == root["load"][f] for f in
                        ("player", "image", "marker", "pendingPalette")), "Different route control")
        data[key] = case
    return dict(provenance=proof, format=dict(origin="7E2000", units="master clocks",
                visit=["elapsed", "V", "H"], ports=["address", "value", "elapsed", "V", "H"],
                load="Before NMI, base=status.type.phase.substep, offsets +0,+10,+1,+2"),
                cases=data)


def guide(data):
    """Render the route clocks, controlled changes and original-game limits."""
    p, cases = data["provenance"], data["cases"]
    src = "https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc"
    lines = [
        "# X3 stage 04 water release on the fast PPU", "",
        f"Image SHA-1 `{p['romSha1']}`. {p['emulator']}, {p['core']}, Lua 5.4, NTSC "
        "non-interlace, fast PPU, muted Xvfb, clock throttle at 100%, frame skip off. "
        "The [machine-readable observations](linux-x3-drain.json) cover four consecutive "
        "advances per trial around the last visible column. See the "
        "[initial water check](linux-x3-water.md).", "",
        "The last column at X=0 survives for 43 rows on the original walk and 46 with Y held. "
        "The boundary in these trials depends on **when the TM store finishes**. At raw "
        "horizontal clock 512 the current line has no water. At 514 it retains water. "
        "The reported H dot is 128 in both cases. A constant row, H alone or the remaining "
        "number of instructions in the drain handler cannot capture all three effects.", "",
        "## Input-only variations from the prepared route", "",
        "Start with the same CP1 power-on recipe and branch from the state at 4380. "
        "Let d be the advance number minus 4380 minus the delay. Press Right while d is positive "
        "and player X is below 4690. The delays in table order are 0, 7, 16, 0, 4, 27. "
        "The third case pulses Y on multiples of eight including the wait. The historical "
        "key `duck` has no Down input. Dash adds A at d=2..32. Jump adds B at d=2..16 and "
        "Y when d modulo 8 is one and d is below 60. The last case holds Y throughout. "
        "No actor, status or transfer edits occur on these six branches.", "",
        "The entry sample is taken before the advance at X=4581. Action and counter at entry "
        "are bytes `$09DA` and `$09CC`. The next pair reports `$09DA/$0A7D` at `$04:D1EF`. "
        "Elapsed master clocks start at `$7E:2000`, 32 after `$00:1FF3` in each NMI. "
        "The final columns give the completed store and the image difference against BG3 hidden.", "",
        "| Input | Entry | Action / counter | Exit | Helper | Slots | Elapsed | V / H | Raw H clocks | Rows |",
        "| --- | ---: | --- | ---: | --- | ---: | ---: | --- | ---: | ---: |",
    ]
    for key, name in zip(ROUTES, NAMES):
        case = cases[key]
        first, r = case["door"], case["release"]
        lines.append(f"| {name} | {first['priorToAdvance']} | `{first['action']:02X}/{first['counter']:02X}` "
                     f"| {case['frame']} | `{r['action']:02X}/{r['control']:02X}` | "
                     f"{len(case['load']['active'])} | {r['elapsed']} | {r['v']} / {r['h']} | "
                     f"{r['lineClock']} | {case['display']['changedRows'][2]} |")
    lines.extend([
        "", "## Execution order", "",
        "Each cell gives elapsed clocks, V and H at the callback. `$39:B829` is the next fetch "
        "after `STA $212C`. Its timestamp also identifies completion of this six-clock bus access. "
        "The write hook sees PC already advanced. On the walk its absolute clock is 1785102498. "
        "The bus completes at 1785102504. In the walk HDMA control a 40-clock delay intervenes "
        "before the hook, leaving the final six clocks intact.", "",
        "| Callback | " + " | ".join(NAMES) + " |",
        "| --- |" + " ---: |"*len(ROUTES),
    ])
    for pc in ("7E2000", "39B861", "39B876", "04D1EF", "39B87A", "39B81C", "39B826", "W06212C", "39B829"):
        label = "Write hook $06:212C" if pc[0] == "W" else f"`${pc[:2]}:{pc[2:]}`"
        row = [" / ".join(map(str, cases[k]["release"]["visit"][pc])) for k in ROUTES]
        lines.append(f"| {label} | " + " | ".join(row) + " |")
    lines.extend([
        "", "The live controller has D=`$1D78`, M=1, X=1 at `$39:B861`. Its height at +4 "
        "reaches 1533 and 1534 on the preceding updates. The release increments 1534 to 1535, "
        "enters `$39:B876`, calls `$04:D1EF` and returns at `$39:B87A`. Each input-only "
        "case then reaches the TM write in 970 clocks from `$39:B861`, despite reaching "
        "that routine at different times. The NMI published TM/TS `$17/$13`. The event "
        "writes `$13` to TM and zero to TS, W34SEL, CGWSEL, CGADSUB and TMW in that order. "
        "At `$39:B860` the wet bit and `$08D1` are zero. Slot status is still `$41` and "
        "`$C4` still reads `$80`. The post-advance image has zero slot status. The next NMI "
        "has `$420C` writes 0, 0 and leaves `$C4` clear.", "",
        "## Isolating work before the store", "",
        "The seven scanned pools include short effects starting at `$0B48`. The six large "
        "ranges alone yield 16 active records on each input route. The extra charged effect "
        "is `FF.01.01.00` at `$0B48`, using status, type, phase and substep at +0, +10, +1 "
        "and +2. The path from `$00:DC2D` up to `$00:DC3E` takes 115 instructions and 3258 "
        "clocks on charge, versus one and 22 on walk. It visits `$01:84C1`, "
        "[`$04:B94A`](../native-code/x3/x3-pool-f8a4-01.md) and `$02:D636`. "
        "The pending `$A2` request adds a 96-byte CGRAM transfer. The interval from "
        "`$7E:209C` up to `$7E:20BB` takes 12 instructions and 1090 clocks versus one and 22.", "",
        "The following interventions are counterfactual controls on the release advance. "
        "They retain the same preceding player position, animation and image index as their "
        "own baseline. The first two omit one or all eight active type `$33` records before "
        "the NMI. The next two set bit 4 of `$0A7D` or set `$09DA` to `$1C` from "
        "`$39:B861` until `$39:B87A`. The last two mask only the short effect from "
        "`$00:DC2B` until `$00:DC3E`. The latter also clears `$A2` at the NMI jump.", "",
        "| Case | Elapsed | V / H | Helper instructions | From `$39:B861` | `$0A7B/$0A84` | Rows |",
        "| --- | ---: | --- | ---: | ---: | --- | ---: |",
    ])
    for key in EXTRA:
        case = cases[key]
        r, state = case["release"], case["state"]
        lines.append(f"| `{key}` | {r['elapsed']} | {r['v']} / {r['h']} | "
                     f"{r['helperInstructions']} | {r['fromEvent']} | "
                     f"`{state['pending']:02X}/{state['flag84']:02X}` | {case['display']['changedRows'][2]} |")
    lines.extend([
        "", "The ordinary helper visits 14 instructions and publishes `$80/$00` at "
        "`$0A7B/$0A84`. Clearing only bit 0 of `$0A7D` on the charged route at "
        "`$39:B861` preserves the full path and time. Clearing `$A2` alone earlier "
        f"reduces elapsed time to {cases['charge-nopalette']['release']['elapsed']} clocks. "
        "Skipping the request also removes setup code.", "",
        "### DMA and HDMA", "",
        "Each suppression clears low A for one store and restores it at the next fetch. "
        "The verifier checks P, the original A and the entire sequence of instruction PCs "
        "through `$39:B829`. `md` suppresses all observed MDMA starts in this NMI. "
        "`hd` suppresses only the `$80` re-enable at `$7E:2316`. The two single-transfer "
        "controls suppress either the 544-byte OAM start at `$7E:2073` or the palette start "
        "at `$7E:20B6`. These runs measure timing. No paired pixel claim is made for a "
        "disabled channel.", "",
        "| Case | Bus elapsed | Earlier by | V / H | +40 intervals | −40 intervals |",
        "| --- | ---: | ---: | --- | ---: | ---: |",
    ])
    for key, case in cases.items():
        if case["disabled"]:
            r, comp = case["release"], case["comparison"]
            lines.append(f"| `{key}` | {r['elapsed']} | {comp['earlierBy']} | {r['v']} / {r['h']} "
                         f"| {comp['plus40']} | {comp['minus40']} |")
    lines.extend([
        "", "The longer interval is visible **after** the instruction starting the transfer. "
        "The interval beginning at `$7E:2076` on walk spans 4574 clocks with OAM and 30 "
        "without it. On charge it spans 4566 and 30. At `$7E:20B9` on charge the pair is "
        "816 and 24. Each comparison retains intervals with other timing changes separately. "
        "A 40-clock change is consistent with moving a DRAM refresh across an instruction "
        "boundary. There is no direct per-refresh callback here. The total includes changes "
        "in alignment and HDMA. Avoid adding the isolated reductions as fixed costs.", "",
        "### Distinguishing two writes in dot 128", "",
        "For these five pairs change only the byte count presented by Y at "
        "`$7E:2059 STY $4305` and restore Y=544 at `$7E:205C`. The CPU follows the "
        "same PC sequence as on the corresponding input route. The OAM contents can "
        "change. Compare each case only with its own BG3-hidden twin.", "",
        "| Input and length | Elapsed | V | H | Raw clocks | Rows in the four images |",
        "| --- | ---: | ---: | ---: | ---: | --- |",
    ])
    for key in LIMITS:
        case = cases[key]
        r = case["release"]
        lines.append(f"| `{key}` | {r['elapsed']} | {r['v']} | {r['h']} | {r['lineClock']} | "
                     + ", ".join(map(str, case["display"]["changedRows"])) + " |")
    lines.extend([
        "", "Solve for the two-clock phase of `$00:1FF3` at V=225 and the possible 1360-clock "
        "line 240 using every recorded V/H in that NMI. Other lines use 1364 clocks. "
        "Include both long dots when predicting H. The elapsed time at the bus includes the "
        "32-clock jump when measured from `$00:1FF3`. Subtract the completed lines since V=225 "
        "and add back four clocks if line 240 was short. This gives the raw clock within V.", "",
        "For these non-interlaced, 224-row samples and the default fast PPU setting, "
        "`rows = V − (raw <= 512)`. The first visible line is V=1. In each of the 17 "
        "paired controls every changed pixel lies in the contiguous prefix at X=0. Both "
        "previous images change on all 224 rows and the following image has no change. "
        "The six additional runs with the observer removed reproduce the original memory "
        "hashes and images. This is a core-specific measurement at one window edge. "
        "Hardware, other PPU modes and XSharp whole-scene replay remain open.", "",
        "## Core sources and reproduction", "",
        f"- [Fast PPU defaults]({src}/interface/configuration.hpp#L43) and "
        f"[line preparation]({src}/ppu-fast/ppu.cpp#L69-L101).",
        f"- [CPU write ordering]({src}/cpu/memory.cpp#L51-L88), "
        f"[stepping]({src}/cpu/timing.cpp#L10-L16), [refresh]({src}/cpu/timing.cpp#L54-L61) "
        f"and [DMA scheduling]({src}/cpu/timing.cpp#L170-L210).",
        f"- [Short line]({src}/ppu/counter/counter-inline.hpp#L34-L41) and "
        f"[dot conversion]({src}/ppu/counter/counter-inline.hpp#L66-L75).", "",
        "Keep private recipes, inputs, states, observations and emulator files outside Git. "
        "Use `python -B tools/parity/linux_x3_drain.py FIRST --capture --private-recipes RECIPES "
        "--emulator PATH/EmuHawk.exe --rom X3 --cx4 CX4 --timeout 5600` with an unused directory. "
        "Repeat into another fresh directory. Verify with `FIRST --repeat SECOND`. Add "
        "`--markdown` to regenerate this guide. The two recorded runs agreed on 105 CSV files, "
        "208 PNGs, 464 memory blocks and 52 event receipts. The public tests use the checked "
        "summary and synthetic controls without shipping these files.", "",
    ])
    return "\n".join(lines)


if __name__ == "__main__":
    series.main("X3", TRIALS, analyze, guide)
