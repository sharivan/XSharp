"""Test the two stage 02 camera pairs and falling-rock map changes in X1."""
import argparse
from copy import deepcopy
from functools import lru_cache
from hashlib import sha1
import json

import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
import test_x1_stage_admission as entry
from test_x1_anglerge import STOP, _require
from test_x1_bank82_successors import ITEM, select
from test_x1_bank83_riders import ACTOR, SMALL, level
from test_x1_bee_capacity import Reads, WEAPON, weapon_visit


DEST = asm.ROOT / "docs/parity/native-x1-cave"
B, C = ACTOR, ACTOR+64
RIGHT, LEFT = 0x7E63B0, 0x7E63AE
STOP_AT = (*STOP, 0x8087A2)
FIRST, AFTER = 0x86CA9C, 0x86CAFA


@lru_cache(maxsize=1)
def initial(image):
    _require(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Expected the reviewed USA X1 image")
    p = level(image, 2)
    p.put(0x0BC8, 0xA552, 2)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[2][2]
    # Supply object metadata only, including resource $4D for animation group $4E.
    # The intervening object-set crossings and uploads are omitted.
    sets = programs.catalogue("X1", image)
    objects, _ = programs.probe_set("X1", image, sets, 2, 2)
    for addr, value in objects.writes:
        if 0x7F8200 <= addr < 0x7F8400:
            p.put(addr, value)
    return p, rows


def admit(image, i=19):
    base, rows = initial(image)
    p = deepcopy(base)
    a, b = rows[i:i+2]
    _require((a.kind, a.selector, a.parameter, a.y, b.kind, b.selector, b.parameter, b.x, b.y) ==
             (3, 24, 1, 608, 0, 13, 0, a.x, 616), "Unexpected marker pair")
    left = (a.column-8)*32
    p.put(0x0BA6, 0x1234, 2)
    claims = entry._right(p, rows, left, 512, left+128)
    _require(claims == [(i, B), (i+1, ITEM)], "Expected an actor and an item record")
    return p


def sweep(p, tick):
    select(p, 0)
    entry._clear_lists(p)
    p.put(0x1F19, 1)
    p.put(0x0B9C, tick & 255)
    p.run(0x80D25A, stop=(*STOP_AT, 0x80D2AD), limit=50000)
    _require((p.pc, p.m, p.ix, p.db, p.s) == (0x80D2AD, 8, 8, 0x86, 0x1FF), "Unexpected dispatch")


def _signed(value):
    return (value ^ 0x8000)-0x8000


def _queue(p):
    count = p.word(0xA5)
    _require(count in (0, 16, 32), "Unexpected screen queue length")
    return [f"{p.word(0x7EF001+k):04X}" for k in range(0, count, 8)]


def _map_writes(p):
    return [f"{addr:06X}" for addr, _ in p.writes if 0x7E2000 <= addr < 0x7EA800 and not addr & 1]


def _cell(p, addr):
    index = p.word(addr)
    table = p.word(0x0B92) | p.byte(0x0B94) << 16
    return dict(index=f"{index:04X}", collision=f"{p.byte(table+index):02X}")


@lru_cache(maxsize=1)
def sequence(image):
    p = admit(image)
    samples, seen, states = [], [], {}
    for t in range(1, 113):
        if t == 2:
            entry.layers._camera(p, 1536, 512, 1792)
            p.put(0xBB0, 630, 2)
        with Reads(p, FIRST, AFTER) as reads:
            sweep(p, t)
        seen.extend(reads)
        if t in (1, 30, 46, 60, 69, 82, 90, 112):
            samples.append(dict(visit=t, selected=f"{p.byte(ITEM+11):02X}", timer=p.byte(ITEM+26),
                                seed=f"{p.word(0xBA6):04X}", phase=p.byte(C+1), x=p.word(C+5), y=p.word(C+8),
                                up=_signed(p.word(C+28)), written=_map_writes(p), queue=_queue(p),
                                left=_cell(p, LEFT), right=_cell(p, RIGHT)))
        if t in (30, 82, 112):
            states[t] = deepcopy(p)
    return states, seen, samples


def pellet(p, x, y):
    p.put(WEAPON, 1)
    p.put(0x0BAD, x-16, 2)
    p.put(0x0BB0, y+3, 2)
    p.put(0x0BB9, 64)
    p.put(0x0BCF, 16)
    p.put(0x0BDD, 1)
    weapon_visit(p)
    _require((p.word(WEAPON+5), p.word(WEAPON+8), p.word(WEAPON+32)) == (x, y, 0xBE1D),
             "Wrong pellet center")


def scanner(p):
    select(p, B)
    entry._clear_lists(p)
    p.run(0x80D546, stop=STOP_AT, limit=25000)
    _require((p.pc, p.s) == (0x80FA43, 0x1FF), "Unexpected scanner return")


def fire(source, x, *, seed=None, capacity=31):
    """Only the placed scanner executes after the player weapon constructor."""
    _require(0 <= capacity <= 31, "Invalid small-effect capacity")
    p = deepcopy(source)
    pellet(p, x, 728)
    if seed is not None:
        p.put(0x0BA6, seed, 2)
    for slot in range(SMALL+32*capacity, 0x1D08, 32):
        p.put(slot, 1)
    with Reads(p, FIRST, AFTER) as reads:
        scanner(p)
    return p, reads


def _contact(p, x):
    fragments = [s for s in range(SMALL, SMALL+992, 32) if p.byte(s) and p.byte(s+10) == 43]
    return dict(x=x, probes=p.trace.count(0x83BE4B), overlaps=p.trace.count(0x84A544), written=_map_writes(p),
                weaponPhase=p.byte(WEAPON+1), finalImpact=[p.word(WEAPON+51), p.word(WEAPON+53)],
                requests=p.trace.count(0x8282D3), fragments=len(fragments), queue=_queue(p),
                burstX=[p.word(s+5) for s in fragments[::4]], left=_cell(p, LEFT), right=_cell(p, RIGHT))


def report(image):
    states, observed, samples = sequence(image)
    contacts, seen = [], list(observed)
    for x in (1663, 1664, 1665):
        p, log = fire(states[112], x)
        seen.extend(log)
        contacts.append(_contact(p, x))
    spans = []
    descriptors = {a for _, a in seen if a < 0x86CAAA}
    roles = ((0x86CA9C, "falling body"), (0x86CAA1, "vertical terrain"), (0x86CAA6, "weapon grid"))
    for addr, role in roles:
        pcs = sorted({asm.label(pc) for pc, a in seen if addr <= a < addr+4})
        spans.append(dict(role=role, readers=pcs, fileOffset=f"{asm.offset(addr):06X}",
                          **asm.receipt(image, addr, 4)))
    _require(descriptors == {a+i for a, _ in roles for i in range(4)}, "Unexpected descriptor evidence")
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], ranges=spans, sequence=samples, contacts=contacts)


def documents(data):
    lines = [
        "# X1 stage 02 cave and weapon scan", "",
        f"USA 1.0, SHA-1 `{data['romSha1']}`. The camera column at X=1216 admits marker 19 "
        "(`$85:884F`, file `02884F`) and 20 (`$85:8856`, file `028856`). "
        "The trace uses the original foreground and set 2 metadata, seed `$1234`, camera top 512 and "
        "one item, actor, small-effect and event pass per visit. On visit two it moves the camera "
        "directly to X=1536 and holds the player at (1792, 630). Player updates and hardware display "
        "transfers are outside this probe.", "",
        "## Item before actor", "",
        "The scanner occupies `$0E68` and the generator `$1628`. The first available actor slot "
        "`$0EA8` receives a rock on 30. It is released on 82 and reused on 90. The second rock "
        "uses `$0EE8` and settles on 112. Positive vertical speed points up in 1/256 pixel per visit.", "",
        "| Visit | Excluded nibble | Timer | $0EA8 phase | X | Y | Up | Foreground edit | VRAM word destinations |",
        "| ---: | --- | ---: | ---: | ---: | ---: | ---: | --- | --- |",
    ]
    for s in data["sequence"]:
        lines.append(f"| {s['visit']} | `${s['selected']}` | {s['timer']} | {s['phase']} | {s['x']} | "
                     f"{s['y']} | {s['up']} | {', '.join(s['written'])} | {', '.join(s['queue'])} |")
    lines += [
        "",
        "The adjacent cells at `$7E:63AE` and `$7E:63B0` begin with map indices `$0286` and "
        "`$0287`, both class zero. Settlement writes `$0227` with collision class `$34`. "
        "The screen update queues two eight-byte records per edit. A phase-zero slot in the table "
        "can retain earlier coordinates and velocity.", "",
        "## Single pellet after both landings", "",
        "These controls clone the state after visit 112. They initialize an ordinary ID zero pellet at "
        "Y=728 and dispatch only the scanner. Each run makes nine grid calls and two overlap "
        "calculations. The middle row proceeds right to left. Writing weapon phase six does not "
        "interrupt the remaining candidates.", "",
        "| Pellet X | Writes in order | Fragment centers X | Last impact X | Children | Screen queue bytes |",
        "| ---: | --- | --- | ---: | ---: | ---: |",
    ]
    for s in data["contacts"]:
        lines.append(f"| {s['x']} | {', '.join(s['written'])} | {', '.join(map(str, s['burstX']))} | "
                     f"{s['finalImpact'][0]} | {s['fragments']} | {len(s['queue'])*8} |")
    lines += [
        "",
        "At X=1664 the two overlaps produce a single edit. After the first change to `$0226`, "
        "the next check no longer sees class `$34` at that contact location. At X=1663 and 1665 "
        "the two edits target distinct cells. Each effect request can fail independently of the "
        "already committed map and weapon writes. The [observations](x1.json) include the queue "
        "destinations and twelve distinct descriptor bytes. No probe in the vertical path reads "
        "`$86:CAA0` or `$86:CAA5`. The [actor note](../native-code/x1/x1-actor-18.md) verifies "
        "the additional 80 indexed bytes with four controlled RNG selections.", "",
        "## Reproduction", "",
        "Set `XSHARP_TEST_ROM_X1` to the approved image.", "",
        "```sh",
        "python -B tools/parity/native_x1_cave.py --write",
        "python -B tools/parity/native_x1_cave.py",
        "python -B -m unittest discover -s tools/parity -p test_x1_cave.py",
        "```", "",
    ]
    return {"README.md": "\n".join(lines), "x1.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    data = report(asm.load_game("X1"))
    asm.verify(documents(data), DEST, args.write)
    print("Verified the two settlements and three single-pellet controls.")


if __name__ == "__main__":
    main()
