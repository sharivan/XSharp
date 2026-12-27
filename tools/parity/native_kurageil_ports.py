"""Trace X3 port lists from a live selector through the relocated queue reader.

Only metadata, timing, digests and counts leave the probe. Rendering and
the interrupted CPU's schedule are outside this bounded experiment.
"""
import argparse
from copy import deepcopy
from hashlib import sha256
import json

import annotated_routines as asm
from native_door_maps import _reset_copy
from native_placements import decode_directory, DIRECTORIES
from native_probe import Probe
from native_resource_streams import probe as worker
from test_x3_boss_defeat import BODY


DEST = asm.ROOT/"docs/parity/native-kurageil-ports"
ROLE = {1: (-8, -1), 2: (0, -1), 3: (30, 0), 4: (-64, 48), 5: (64, 48)}
OPEN = {1: 0, 2: 1, 3: 4, 4: 2, 5: 3}
EVENTS = {0x3CBE54: 16, 0x3CBE60: 8, 0x3CBE72: 16, 0x3CBE7E: 8, 0x3CBEA9: 8}
CHOICE = 98
SOURCE = 0x06C984
LIMIT = 0x06CC78


def check(condition, message):
    if not condition:
        raise ValueError(message)


class PortProbe(Probe):
    """Observe each source read by its CPU site and DBR, independent of the parser."""
    def run(self, *args, **kwargs):
        self.reads = []
        return super().run(*args, **kwargs)

    def byte(self, addr):
        if self.trace and self.trace[-1] in EVENTS and addr & 0xFFFF >= 0x8000:
            site = self.trace[-1]
            check(self.db == 6 and self.ix == 8 and self.m == EVENTS[site]
                  and (self.d == 0 or site == 0x3CBEA9) and addr >> 16 == 6, "Unexpected indirect access")
            self.reads.append((site, addr))
        return super().byte(addr)


def idle(image):
    cpu, _ = worker("X3", image, 0xC1)
    return bytearray(cpu.byte(0x7F0000+j) for j in range(2048))


def visit(p, t):
    p.d = 0
    p.put(0x09CC, t)
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
        p.put(a, 0)
    p.run(0x00D9CB, stop=(0x00D9D8,), limit=22000)


def ready(image):
    events = decode_directory(image, DIRECTORIES["X3"])[11][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == 0x4A]
    check((marker.x, marker.y) == (4384, 384), "Different stage 11 placement")
    p = PortProbe(image, db=6, d=BODY)
    for a, v in ((0x1FAE, 11), (0x1E5D, 4352), (0x1E60, 256), (BODY+10, marker.selector), (BODY, 1),
                 (BODY+5, marker.x), (BODY+8, marker.y), (0x09D8, 0x0201), (0x09DD, 4608), (0x09E0, 687),
                 (0x09F8, 0xB404), (0x09FF, 16), (0x1FB2, 1), (0xD2, 4)):
        p.put(a, v, 2)
    p.run(0x3CB666, limit=6000)
    check((p.word(BODY+5), p.word(BODY+8)) == (4608, 536), "Different chamber center")
    for i, value in enumerate(_reset_copy("X3", image)):
        p.put(0x7E2000+i, value)
    for t in range(CHOICE):
        if t == 6:
            # End of the camera motion supplied separately from the actor walk.
            check(p.word(0x1E78) == 456, "Missing camera minimum")
            p.put(0x1E5D, 4472, 2)
            p.put(0x1E60, 512, 2)
        visit(p, t)
        check(not p.byte(0xA5) and not p.reads, "Premature patch")
        if t == 0:
            for role in ROLE:
                slot = BODY+role*64
                check((p.byte(slot), p.byte(slot+10), p.byte(slot+11), p.word(slot+62))
                      == (1, 0x4A, role, BODY), "Missing room attachment")
        if 2 <= t < 68:
            check(p.byte(BODY+39) & 127 == (t-2)//2, "Unexpected health fill")
        if t >= 68:
            check(p.byte(BODY+1) == 2 and p.byte(BODY+57) == CHOICE-t, "Unexpected choice countdown")
    return p


def overlap(p):
    """Set one HP and place a normal pellet at the current receiver's center."""
    check(p.byte(0x10D8) == 0 and p.byte(BODY+14), "Inactive receiver or occupied weapon slot")
    p.put(BODY+39, 1)
    for address, value in ((0x10D8, 0x0201), (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(address, value, 2)
    p.put(0x10E9, 0x44)
    p.put(0x10E2, 0)
    box = 0x060000 | p.word(BODY+32)
    for i in (0, 1):
        offset = (p.byte(box+i) ^ 128)-128
        p.put(0x10DD+3*i, p.word(BODY+5+3*i)+offset, 2)


def address_range(image, bus, size, kind):
    return dict(kind=kind, fileOffset=f"{asm.offset(bus):06X}", **asm.receipt(image, bus, size))


def inspect_queue(p, role, selector, cleanup):
    """Read the committed packets, prove every original table read in order."""
    check(0 <= selector < 10 and 1 <= role <= 5 and p.trace.count(0x3CBE48) == 1, "Invalid port call")
    word = SOURCE+selector*2
    bus = 0x060000 | p.word(word)
    pos = bus
    reads = [(0x3CBE54, word), (0x3CBE54, word+1)]
    if cleanup:
        reads.insert(0, (0x3CBEA9, 0x06C97E+role))
    records, addresses = [], set()
    cursor = 0
    while True:
        check(SOURCE+20 <= pos < LIMIT and pos-bus <= 255, "Invalid packet address")
        n = p.byte(pos)
        reads.append((0x3CBE60, pos))
        if n == 0:
            break
        dest = p.word(pos+1)
        check(n % 2 == 0 and 0x5800 <= dest and dest+n//2 <= 0x5C00, "Invalid run")
        check(cursor+n+4 < 256 and pos+n+3 < LIMIT, "Queue or list overrun")
        offset = 0x600+cursor
        check(p.byte(offset) == 128 and p.word(offset+1) == dest and p.byte(offset+3) == n, "Packet mismatch")
        check(all(p.byte(pos+3+i) == p.byte(offset+4+i) for i in range(n)), "Different queued bytes")
        reads.extend((0x3CBE72, pos+j) for j in (1, 2))
        reads.extend((0x3CBE7E, pos+3+j) for j in range(n))
        cells = set(range(dest, dest+n//2))
        check(not cells & addresses, "Repeated address in packet")
        addresses.update(cells)
        records.append([cursor, dest, n])
        cursor += n+4
        pos += n+3
    check(p.reads == reads and p.byte(0xA5) == cursor, "Different CPU footprint")
    writes = [p._address(a) & 65535 for a, _ in p.writes if 0x600 <= (a & 65535) < 0x700 or a & 65535 == 0xA5]
    check(writes and writes[-1] == 0xA5 and sorted(writes[:-1]) == list(range(0x600, 0x600+cursor)),
          "Incomplete or early publication")
    return dict(selector=selector, directory=asm.label(word), length=cursor, words=len(addresses), transfers=records,
                source=address_range(p.image, bus, pos-bus+1, "portList"))


def consume(p, packet, page):
    """Run the relocated CPU consumer. Apply only its verified channel-zero requests to a shadow page."""
    save = p.a, p.x, p.y, p.p, p.db, p.d
    p.p, p.db, p.d = 0x34, 6, 0
    p.run(0x7E227F, stop=(0x7E22CC,))
    expected = [(0x4300, 1), (0x4301, 0x18)]
    for cursor, dest, size in packet["transfers"]:
        expected.extend([(0x2115, 0x80), (0x2116, dest&255), (0x2117, dest>>8), (0x4305, size),
                         (0x4306, 0), (0x4302, cursor+4), (0x4303, 6), (0x4304, 0), (0x420B, 1)])
    expected.append((0xA5, 0))
    check([(a & 65535, v) for a, v in p.writes] == expected and p.byte(0xA5) == 0, "Wrong transfer registers")
    p.a, p.x, p.y, p.p, p.db, p.d = save
    hashes = [sha256(page).hexdigest()]
    for cursor, dest, size in packet["transfers"]:
        start = 2*(dest-0x5800)
        page[start:start+size] = bytes(p.byte(0x0604+cursor+i) for i in range(size))
        hashes.append(sha256(page).hexdigest())
    return hashes


def compare_words(before, after):
    check(len(before) == len(after) == 2048, "Expected a complete BG2 page")
    return sum(before[j:j+2] != after[j:j+2] for j in range(0, 2048, 2))


def action(p, base, role, end, *, delay=160):
    """Observe a normal close or defeat on or after the selection pass."""
    dx, dy = ROLE[role]
    p.put(0x09DD, p.word(BODY+5)+dx, 2)
    p.put(0x09E0, p.word(BODY+8)+dy, 2)
    death = {"normal": None, "at": CHOICE, "next": CHOICE+1, "after": CHOICE+2}[end]
    packets = []
    page = base.copy()
    slot = BODY+64*role
    steps = []
    position = None
    for t in range(CHOICE, CHOICE+365):
        if t == death:
            overlap(p)
        if role >= 4 and t == CHOICE+delay:
            p.put(0x7FCD96, 1)
        visit(p, t)
        check(0x3CB99D in p.trace if t == CHOICE else 0x3CB99D not in p.trace, "Different decision visit")
        if t == CHOICE:
            check(p.byte(0x7FCD90) == role, "Wrong role")
            position = p.word(BODY+5)
        if t == death:
            sites = [0x04CF5C, 0x3CB971, 0x3CB913, 0x3CBEA9, 0x3CBEAC, 0x3CBE48]
            order = [p.trace.index(site) for site in sites]
            check(order == sorted(order) and p.trace.count(0x3CB913) == 1 and p.byte(BODY+1) == 4
                  and all(p.byte(BODY+64*k+1) == 4 for k in ROLE), "Expected one port cleanup after the hit")
        state = [p.byte(slot+3), p.byte(0x7FCD90), p.byte(slot+1)]
        if not steps or state != steps[-1][1:]:
            steps.append([t, *state])
        if p.byte(0xA5):
            selector = OPEN[role]
            if t == death:
                selector = 6 if role == 5 else selector+5
            elif t > CHOICE:
                selector += 5
            packet = inspect_queue(p, role, selector, t == death)
            old = page.copy()
            history = consume(p, packet, page)
            packets.append(dict(visit=t, request=packet, pageHistory=history,
                                modifiedWords=compare_words(old, page), againstIdle=compare_words(base, page)))
            if t == death or t > CHOICE:
                return dict(role=role, dx=dx, dy=dy, end=end, centerX=position, steps=steps, requests=packets)
        else:
            check(not p.reads and t != death, "Missed patch")
    raise ValueError("Unfinished port")


def collect(image):
    p, base = ready(image), idle(image)
    return {f"{role}-{label}": action(deepcopy(p), base, role, label)
            for role in ROLE for label in ("normal", "at", "next", "after")}


def verify_cases(results):
    check(set(results) == {f"{r}-{k}" for r in ROLE for k in ("normal", "at", "next", "after")},
          "Expected all five roles with four endpoints")
    packets = {}
    for name, case in results.items():
        role, end, requests = case["role"], case["end"], case["requests"]
        check(name == f"{role}-{end}" and (case["dx"], case["dy"]) == ROLE[role], "Wrong role")
        check(len(requests) == (1 if end == "at" else 2), "Unexpected request count")
        for r in requests:
            packet = r["request"]
            check(packets.setdefault(packet["selector"], packet) == packet, "Nonunique transfer")
            check(len(r["pageHistory"]) == len(packet["transfers"])+1, "Missing DMA observation")
        last = requests[-1]
        normal = (392, 392, 417, 258, 258)[role-1]
        check(last["visit"] == dict(normal=normal, at=CHOICE, next=CHOICE+1, after=CHOICE+2)[end],
              "Different transfer time")
        if end != "at":
            check(requests[0]["visit"] == CHOICE and requests[0]["request"]["selector"] == OPEN[role]
                  and requests[0]["pageHistory"][-1] == last["pageHistory"][0], "Changed handoff")
        correction = 6 if role == 5 and end != "normal" else OPEN[role]+5
        changed = 30 if role == 5 and end in ("next", "after") else 0
        check(last["request"]["selector"] == correction and last["againstIdle"] == changed,
              "Different retirement effect")
    check(set(packets) == set(range(10)), "Missing port selectors")
    return [packets[k] for k in range(10)]


def summarize(image, results):
    packets = verify_cases(results)
    spans = [address_range(image, SOURCE-5, 5, "cleanupRoles"), address_range(image, SOURCE, 20, "directory")]
    at = SOURCE+20
    for item in packets:
        record = item["source"]
        check(record == address_range(image, at, record["length"], "portList"), "Source hole or overlap")
        at += record["length"]
        spans.append(record)
    check(at == LIMIT, "Last port list boundary changed")
    return dict(game="X3", romSha1=asm.REVISIONS["X3"], ranges=spans, trials=results)


def describe(data):
    rows = []
    for role in ROLE:
        normal = data["trials"][f"{role}-normal"]["requests"]
        interrupted = data["trials"][f"{role}-after"]["requests"][-1]
        start, end = normal[0]["request"], normal[1]["request"]
        rows.append(f"| {role} | {start['selector']} / {end['selector']} | {len(start['transfers'])} "
                    f"| {start['length']} | {start['words']} | {normal[-1]['visit']} "
                    f"| {interrupted['request']['selector']} | {interrupted['againstIdle']} |")
    return """# X3 Volt Kurageil port transfers

[The actor](../native-code/x3/x3-actor-4a.md) and the
[producer and interrupt reader](../native-code/x3/x3-shared-3cbe48.md)
give the instruction-level contracts. These probes execute both sides
and keep only addresses, counters, byte counts and digests. The
[20 trials](ports.json) start from the stage 11 event at (4384,384)
with a synthetic chamber and walk the enemy slots. The
[live control](../native-kurageil-display/README.md) observes a real
transfer schedule. The [controller test](../native-kurageil-cleanup/README.md)
separates the managed page choice from the native cleanup.

| Role | Open / close | Runs | Queue bytes | VRAM words | Close visit | Defeat ID | Words left open |
|---:|---:|---:|---:|---:|---:|---:|---:|
""" + "\n".join(rows) + """

## Request and handoff

The body uses direct page `$0D18`. Its five calls to the allocator
install roles 1 through 5 in successive 64-byte slots with a word at
`+$3E` pointing back to the body. Roles 1 and 2 are upper left and
right, 3 is bottom, 4 and 5 are lower left and right. `$3C:B99D`
classifies the integer player center before the body checks weapons.
The shared byte `$7F:CD90` holds the chosen role. That port runs later
in the same actor pass.

The selector reaches `$3C:BE48` in A8 with X8 and DBR 06. The actor
direct page is saved and set to zero. `$3C:BE54` reads the indexed A16
pointer. `$3C:BE60` reads each count, including the final zero, with A8.
`$3C:BE72` reads the A16 destination. `$3C:BE7E` reads each A8 payload
byte. The three indirect readers share `($10),Y` with byte Y. Every read
is matched against the parser, including the five cleanup table bytes
`$06:C97F..C983` and the directory at `$06:C984..C997`. Entry zero of
the cleanup table has no child witness. The ten lists occupy exactly
736 bytes at `$06:C998..CC77`, file `$034998..034C77`. The next actor's
descriptor at `$06:CC78` is outside this range.

The producer commits `$A5` after filling the variable-length records
at `$0600`. The reader at `$7E:227F`, copied from `$08:827F` by the
reset loop, programs mode 1 on channel 0 with destination register
`$2118`. A record supplies VMAIN `$80`, the VRAM word and a byte
length. The reader supplies bank zero and the WRAM payload offset.
The trace checks the ordered register writes through each `$420B`
and removal of the queue at `$7E:22CA`. Only then are the requests
applied to a private comparison buffer initialized by worker ID `$C1`.
Each request contains the SHA-256 of this 2,048-byte window before
its first run and after every run. Transfers list cursor, word, bytes.

## Timing limits

The visit clock begins at the first enemy walk after the initializer.
The fixture supplies the player and camera, suppresses native sound
commands and skips player logic. It supplies the final camera position
(4472,512) on visit 6 after the actor requests minimum Y 456. It leaves
the polling service's shared counters at their fixture defaults. The
health fill completes on 66. Tracking begins on 68 with timer 30.
For selection on 98, the probe supplies the listed relative player
position. Ordinary lower closure uses an explicit return signal at +160.
The projectile itself is outside this clock. Upper and bottom closure
use the actual timers and animation flags.

For each role the normal queue is compared with a one-HP overlapping
pellet on the choice visit, one or two visits later. The scan at
`$04:CF5C` precedes `$3C:B971`, then exactly one child reaches
`$3C:B913`. A lethal hit on selection bypasses opening entirely. Later
hits on role 5 use selector 6, the ordinary upper-right close. That
request changes no word of the open lower-right page. The other four
roles return to idle. The comparison assumes an empty input queue
and drains it between visits. It makes no claim about a full queue.

Run `tools/parity/native_kurageil_ports.py` with the pinned USA X3 image.
Use `--write` to replace these two text reports. CPU state rows list
visit, local step, shared role, local mode. Reproduce the separate
PPU measurement before generalizing to other rooms or visibility masks.
"""


def documents(data):
    verify_cases(data["trials"])
    return {"README.md": describe(data), "ports.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X3")
    data = summarize(image, collect(image))
    asm.verify(documents(data), DEST, args.write)
    print("Verified 20 X3 port trials and all ten source lists")


if __name__ == "__main__":
    main()
