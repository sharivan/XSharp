"""B164/B165. Separate the X2 type-3 pass, six-list insertion, command order and cursor."""

from dataclasses import dataclass
from types import SimpleNamespace
from unittest.mock import patch

from linux_movie_audit import require
import native_x2_moth_parts as packing
from native_probe import M, X
from test_x2_pararoid_receivers import (
    AUX, BODY, CAP, JUNK, LIMB_A, PARTS, Watch, _clock, _enemy_pass, fork, visit,
)

SLOTS = (BODY, JUNK, *PARTS, AUX, CAP)
# Six word lists in consumption order. $00:D88F takes an even byte offset.
SELECTORS = (10, 0, 2, 4, 6, 8)
STORES = {0x00D8A7 + 21*i: i for i in range(6)}
BASE = tuple(0x700 + 64*i for i in range(6))


@dataclass(frozen=True)
class Store:
    slot: int
    selector: int
    base: int
    offset: int


@dataclass(frozen=True)
class Pass:
    tick: int
    gates: tuple[int, ...]
    stores: tuple[Store, ...]
    retired: tuple[int, ...]


@dataclass(frozen=True)
class Entry:
    """Zero-based command ordinal and half-open object cursor interval."""
    slot: int
    ordinal: int
    mirror: int
    pose: int
    attempts: int
    first: int
    stop: int


def observe(p, n, held=0, *, actors_only=False):
    """Read producer writes before they are sorted into six lists for consumption."""
    gates, stores, retired = [], [], []

    def watch(pc):
        if pc == 0x00D859 and p.d in SLOTS:
            gates.append(p.d)
        if pc == 0x00DB5C and p.d in SLOTS:
            retired.append(p.d)
        if pc in STORES and p.d in SLOTS:
            i = STORES[pc]
            require((p.a, p.m, p.ix, p.db, p.x) == (p.d, 16, 8, 6, 2*p.byte(0xE8+i)),
                    f"Unexpected list write at {pc:06X}")
            selector = p.byte(p.d+18)
            require(SELECTORS[i] == (10 if selector & 128 else selector), "Changed selector table")
            stores.append(Store(p.d, selector, BASE[i], p.x))

    with patch.object(p, "trace", Watch(watch)):
        if actors_only:
            require(not held, "No player input during an isolated actor pass")
            _enemy_pass(p, n)
        else:
            visit(p, n, held)
    actual = tuple((base, d) for base, d in packing.opening.requests(p) if d in SLOTS)
    expected = tuple((s.base, s.slot) for s in sorted(stores, key=lambda s: (s.base, s.offset)))
    require(actual == expected, f"List contents changed on {n}")
    return Pass(p.byte(0x09CC), tuple(gates), tuple(stores), tuple(retired))


def packet(p):
    """Fork low WRAM. Check every packer entry, including unrelated actors."""
    q = packing.game.cx.Ready(p.image)
    q._ram.update({k: v for k, v in p._ram.items() if 0x7E0000 <= k < 0x7E2000})
    calls = []
    lists = []

    def watch(pc):
        if pc == 0x00D291:
            lists.append(packing.opening.requests(q))
        if pc == packing.SUBMIT:
            require((q.m, q.ix, q.db, q.byte(0x6620)) == (8, 16, 6, len(calls)), "Unexpected packer entry")
            calls.append(q.x)

    q.trace = Watch(watch)
    q.run(0x00D25A, stop=(0x00D29D,), limit=20000)
    require(q.pc == 0x00D29D and lists == [packing.opening.requests(p)], "Changed list snapshot")
    low = bytes(q.byte(i) for i in range(8192))
    require(tuple(calls) == packing.ordered(low, lists[0]), "Changed command order")
    count, _ = packing.game.command_cost(q)
    command = SimpleNamespace(parts=count, count=len(calls))
    device = packing.Allocation(q.image, None)
    rows = device.measure(q, command, calls)
    result, cursor = [], q.byte(0x6626)
    for i, (d, attempted, committed) in enumerate(rows):
        at = 0x6220 + 16*i
        expected = (q.word(d+5), q.word(d+8), low[d+17] & 63, low[d+17] & 192)
        require((q.word(at), q.word(at+2), q.byte(at+4), q.byte(at+6)) == expected, "Changed packed fields")
        if d in SLOTS:
            result.append(Entry(d, i, q.byte(at+6), low[d+23], attempted, cursor, cursor+committed))
        cursor += committed
    require(device.cursor == 4*cursor, "Incomplete command")
    return tuple(result)


def retired_arm(source):
    """Isolate a falling $15/06. Let its own update decide the retirement age and residual fields."""
    p = fork(source)
    visit(p, 2197)
    require(p.word(LIMB_A+10) == 0x0615, "Missing contact arm")
    p.put(LIMB_A+1, 4, 2)
    for age in range(1, 64):
        _clock(p, 2196+age)
        p.d = LIMB_A
        p.p |= M | X
        p.x = p.y = 0
        p.run(0x00D211, limit=4000)
        if not p.byte(LIMB_A):
            require(0x00DB5C in p.trace, "Unexpected retirement path")
            return age, tuple(p.byte(LIMB_A+j) for j in range(64))
    raise ValueError("Arm never retired")


def reuse(source, prior, slot):
    """Supply one already-retired record before allocation and leave all other WRAM unchanged."""
    require(slot in (*PARTS, AUX, CAP) and len(prior) == 64 and not any(prior[:4]), "Expected a free slot")
    p = fork(source)
    for j, value in enumerate(prior):
        p.put(slot+j, value)
    return p
