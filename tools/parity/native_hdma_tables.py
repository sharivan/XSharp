"""Check direct and indirect HDMA table bounds at the CPU publication boundary."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1
import json

import annotated_routines as asm
from native_object_programs import intervals
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-hdma-tables"
GAMES = ("X1", "X2", "X3")
SCENE = 0x1E48
DESCRIPTORS = 0x0AA1
PORTS = (0, 1, 2, 3, 4, 7)


def _require(condition, message):
    if not condition:
        raise ValueError(message)


def _bytes(cpu, base, count):
    return bytes(cpu.byte(base + i) for i in range(count))


def _at(address):
    return dict(address=asm.label(address), fileOffset=f"{asm.offset(address):06X}")


@dataclass(frozen=True)
class Direct:
    length: int
    lines: int
    records: int
    transfers: int
    terminated: bool


def direct(data, width, *, lines=None):
    """Read a complete direct list or just the fields needed for an explicit line budget.

    Do not follow an indirect pointer, assume the final value is zero or read
    ahead after the requested row. The current records have no $80 control.
    """
    if not 1 <= width <= 4 or (lines is not None and not 1 <= lines <= 256):
        raise ValueError("Invalid direct table parameters")
    offset = rows = records = transfers = 0
    while lines is None or rows < lines:
        _require(offset < len(data), "Truncated HDMA count")
        count = data[offset]
        offset += 1
        if not count:
            return Direct(offset, rows, records, transfers, True)
        n = count & 127 or 128
        if lines is not None:
            n = min(n, lines - rows)
        writes = n if count & 128 else 1
        offset += width * writes
        _require(offset <= len(data), "Truncated HDMA transfer")
        rows += n
        transfers += writes
        records += 1
    return Direct(offset, rows, records, transfers, False)


def _direct_receipt(image, start, end, width, active):
    _require(start >> 16 == (end - 1) >> 16, "Direct table crosses a bank")
    data = asm.read(image, start, end - start)
    full = direct(data, width)
    needed = direct(data, width, lines=224)
    _require(full.length == len(data) and full.terminated, "Unexpected table end")
    return dict(**_at(start), length=full.length, lines=full.lines, records=full.records,
                transfers=full.transfers, published=active, bytesFor224=needed.length,
                retainedLines=224 - needed.lines, credited=needed.length if active else 0)


def _channels(cpu, mask):
    """Check every written channel byte in order against the seven live source records."""
    expected = []
    channels = {}
    for channel in range(7, 0, -1):
        base = DESCRIPTORS + 7 * (7 - channel)
        enabled = cpu.byte(base)
        _require(bool(enabled) == bool(mask & 1 << channel), "HDMAEN differs from live descriptors")
        if not enabled:
            continue
        desc = tuple(cpu.byte(base + k) for k in range(1, 7))
        expected.extend((0x4300 + 16 * channel + k, v) for k, v in zip(PORTS, desc))
        mode, port, lo, hi, bank, secondary = desc
        channels[channel] = mode, port, lo | hi << 8 | bank << 16, secondary
    observed = [(a & 65535, b) for a, b in cpu.writes if 0x4310 <= a & 65535 < 0x4380]
    _require(expected == observed, "Unexpected HDMA register order")
    return channels


def _queued_dma(cpu):
    """Read the channel-zero requests to the VRAM write ports from the bus log."""
    state, requested = {}, []
    for addr, value in cpu.writes:
        port = addr & 65535
        if port == 0x420B and value & 1 and state.get(0x4301) == 0x18:
            _require(state.get(0x4300) == 1, "Expected alternating VRAM ports")
            target = state[0x2116] | state[0x2117] << 8
            length = state[0x4305] | state[0x4306] << 8
            source = state[0x4302] | state[0x4303] << 8 | state[0x4304] << 16
            requested.append((state[0x2115], target, length, source))
        state[port] = value
    return requested


def display(cpu):
    """Enter X1's ordinary display dispatcher with NMI register widths and resume the caller."""
    saved = cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.p
    _require((cpu.m, cpu.ix, cpu.byte(0xBA1), cpu.byte(0xBA5)) == (8, 8, 0, 0),
             "Expected ordinary byte-width display entry")
    cpu.d, cpu.db = 0, 0x80
    gated = cpu.byte(0xB9D) | cpu.byte(0xBA0)
    cpu.run(0x8083D9, limit=6000)
    masks = [v for a, v in cpu.writes if a & 65535 == 0x420C]
    if gated:
        _require(not masks and 0x808404 not in cpu.trace, "Pending state did not inhibit publication")
        channels = {}
    else:
        _require(masks == [cpu.byte(0xC3)] and not masks[0] & 1, "Incorrect HDMA channel mask")
        channels = _channels(cpu, masks[0])
        _require(cpu.trace.count(0x80841C) == (80 if channels else 0), "Unexpected staged list size")
        if channels:
            _require(_bytes(cpu, 0xAD2, 80) == _bytes(cpu, 0xB22, 80), "Staged list mismatch")
    cpu.a, cpu.x, cpu.y, cpu.d, cpu.db, cpu.p = saved
    return channels, _queued_dma(cpu)


def _armor_rows(image):
    requests = {}
    for inventory in range(16):
        cpu = Probe(image, db=0x86)
        cpu.put(0x1F99, inventory)
        # Last movement in phase two. Exercise the actual fifth row and its consumer.
        cpu.put(0x1429, 2)
        cpu.put(0x1447, 1)
        cpu.run(0x80A1CA)
        _require(0x80A472 in cpu.trace and cpu.byte(0xA3) == 40, "Missing equipment DMA requests")
        index = inventory & 1 | (inventory & 4) >> 1
        source = 0x8688E8 + 40 * index
        channels, dma = display(cpu)
        expected = [(0x80, 0x5172 + n * 32, 8, source + n * 8) for n in range(5)]
        _require(not channels and dma == expected and cpu.byte(0xA3) == 0, "Equipment DMA source mismatch")
        _require(requests.setdefault(index, source) == source, "Inconsistent equipment source")
    return [dict(index=i, **_at(s), length=40, rows=5) for i, s in sorted(requests.items())]


def scene_visits(image, residue, *, occupied=0):
    """Collect channel requests after complete visits for an explicit low scheduler residue."""
    if residue not in range(4) or occupied not in range(7):
        raise ValueError("Expected two clock bits and a free HDMA slot")
    cpu = Probe(image, db=0x86, d=SCENE)
    cpu.put(SCENE, 0x0201, 2)
    cpu.put(SCENE + 16, 1, 2)
    for i in range(occupied):
        cpu.put(DESCRIPTORS + i * 7, 1)
    cpu.put(0xB9B, residue)
    cpu.run(0x80A101)
    channel = 7 - occupied
    _require((cpu.byte(SCENE + 1), cpu.byte(SCENE + 19)) == (4, 7 * occupied), "Unexpected scene slot")
    result = []
    for visit in range(81):
        updated = None
        if visit:
            cpu.put(0xB9B, residue + visit)
            cpu.run(0x80A13A)
            if not (residue + visit) & 3:
                updated = (residue + visit) // 4 - 1
            _require(cpu.trace.count(0x80A515) == int(updated is not None), "Unexpected table read")
        position = cpu.byte(SCENE + 18)
        index = max(0, position - 1)
        _require(position == (residue + visit) // 4, "Incorrect scene pointer index")
        pointer = cpu.word(0x868988 + 2 * index) | 0x860000
        _require(cpu.word(DESCRIPTORS + 7 * occupied + 3) == pointer & 65535, "Scene descriptor mismatch")
        channels, _ = display(cpu)
        active = channel in channels
        _require(active == (index < 19), "Unexpected scene channel lifetime")
        if active:
            _require(channels[channel] == (0, 0x32, pointer, 0x86), "Incorrect COLDATA table")
        result.append(dict(visit=visit, updated=updated, index=index, active=active, pointer=asm.label(pointer)))
        if not active:
            _require((cpu.byte(SCENE + 1), cpu.byte(SCENE + 16)) == (6, 60), "Missing release")
            return result
    raise ValueError("Scene channel never released")


def _preclear(image, main_pending, irq_pending):
    """Separate the synthetic pre-clear observation from the ordinary after-visit sample."""
    cpu = Probe(image, db=0x86, d=SCENE)
    cpu.run(0x80A4DF)
    cpu.put(SCENE + 1, 4)
    cpu.put(SCENE + 18, 19)
    cpu.put(0xB9D, main_pending)
    cpu.put(0xBA0, irq_pending)
    cpu.run(0x80A13A, stop=(0x80A152,))
    _require(cpu.pc == 0x80A152 and cpu.word(0xAA4) == 0x8CFF, "Missing final pointer")
    before = display(cpu)[0].get(7)
    cpu.run(0x80A152)
    cpu.put(0xB9D, 0)
    cpu.put(0xBA0, 0)
    _require(not display(cpu)[0], "Channel remained active after release")
    return before


def post_sigma(image):
    visits = [scene_visits(image, residue) for residue in range(4)]
    _require([len(path) - 1 for path in visits] == [80, 79, 78, 77], "Scene clock mismatch")
    for path in visits:
        _require([v["updated"] for v in path if v["updated"] is not None] == list(range(20)),
                 "Incomplete scene directory")
    counts = [Counter(v["index"] for v in path if v["active"]) for path in visits]
    programs = []
    for i in range(20):
        word = 0x868988 + 2 * i
        start = 0x860000 | int.from_bytes(asm.read(image, word, 2), "little")
        end = 0x860000 | int.from_bytes(asm.read(image, word + 2, 2), "little") if i < 19 else 0x868D14
        data = asm.read(image, start, end - start)
        _require(all(0 < n < 128 for n in data[:-1:2]) and all(v >> 5 == 7 for v in data[1::2]),
                 "Expected one all-component command per direct count")
        seen = [c[i] for c in counts]
        row = _direct_receipt(image, start, end, 1, bool(sum(seen)))
        programs.append(dict(index=i, word=asm.label(word), publications=seen, **row))
    for main, irq in ((0, 0), (0, 255), (255, 0), (255, 255)):
        selected = _preclear(image, main, irq)
        expected = None if main or irq else (0, 0x32, 0x868CFF, 0x86)
        _require(selected == expected, "Unexpected interrupted final visit")
    return dict(entry="80:A101", step="80:A13A", directory="86:8988", release="80:A152",
                ticksToRelease=[len(path) - 1 for path in visits], tables=programs, armor=_armor_rows(image))


class Board(Probe):
    """Log only data fetches by reviewed instructions, excluding the probe's own table checks."""
    FETCH = {
        0x80C93A: "pauseFamily", 0x80C78C: "pauseSelector",
        0x818050: "cursorPosition", 0x818058: "cursorPosition", 0x8180C0: "pageIcon",
        0x8180C6: "pageIconPosition", 0x8180CB: "pageIconPosition",
        0x80BD29: "cursor", 0x80BD2E: "cursor", 0x80C14A: "bit", 0x80C23E: "bit",
        0x80BFD2: "board", 0x80C0DF: "board", 0x80BDDF: "resource", 0x80C103: "resource",
        0x80BDFE: "palette", 0x80C130: "palette", 0x80C289: "panelDirectory", 0x80C29D: "panel",
        0x80C39B: "descriptor", 0x80C3C2: "descriptor", 0x80C3E9: "descriptor", 0x80C410: "descriptor",
    }

    def __init__(self, image):
        super().__init__(image, d=SCENE, db=0x86)
        self.reads = {k: set() for k in self.FETCH.values()}
        self.panel = []

    def byte(self, addr):
        if 0x868000 <= addr <= 0x86FFFF and self.trace and self.trace[-1] in self.FETCH:
            kind = self.FETCH[self.trace[-1]]
            self.reads[kind].add(addr)
            if kind == "panel":
                self.panel.append(addr)
        return super().byte(addr)


def _start_board(cpu, inventory, stage):
    """Prepare the board in its normal data bank. Skip separate resource preparation."""
    _require(0 <= inventory <= 255 and 1 <= stage <= 8, "Expected 8-bit inventory and one regular stage")
    cpu.put(0x1F7A, stage)
    for i in range(8):
        cpu.put(0x1F88 + 2 * i, 0x40 if inventory & 1 << i else 0)
    cpu.run(0x80BCF7, stop=(0x80BD33,))
    _require(cpu.byte(SCENE + 29) == (9 if inventory == 255 else stage), "Unexpected initial stage")
    _require(cpu.byte(SCENE + 14) == 0, "Expected initial window modifier zero")
    cpu.run(0x80BDB4, stop=(0x80BDBF,))
    _require((cpu.d, cpu.db, cpu.m, cpu.ix) == (SCENE, 0x86, 8, 8), "Lost board context")
    channels, _ = display(cpu)
    _require(set(channels) == {3, 4, 5, 6, 7}, "Missing initial board channels")
    return channels


def _window_sources(cpu, channel, mask, modifier):
    _require(channel == (0x44, 0x26, 0xAD2, 0x86), "Expected indirect window table")
    pointers = []
    rows = 0
    for k in range(6):
        address = 0xAD2 + 3 * k
        run, pointer = cpu.byte(address), cpu.word(address + 1)
        _require(run == (16 if k in (0, 5) else 48), "Unexpected window count")
        rows += run
        if k in (0, 5):
            expected = 0x9BA3
        else:
            field = mask >> (2 * (k - 1)) & 3
            expected = (0x9BA7 if k in (1, 4) else 0x9BB7 + modifier) + 4 * field
        _require(pointer == expected, "Unexpected indirect window source")
        pointers.append(0x860000 | pointer)
    _require(rows == 224 and cpu.byte(0xAE4) == 0, "Missing window terminator")
    return tuple(pointers)


def _progress(image, receipts):
    """Generate the completion mask from all inventories and navigate to all regular destinations."""
    counts = Counter()
    fields, patterns = set(), set()
    bits = asm.read(image, 0x869B8B, 8)
    _require(sorted(bits) == [1 << i for i in range(8)], "Expected distinct progress bits")
    # Rotate the initial destination across the eight regular stages, then check
    # 2,048 selections at the cursor update tail with explicit coordinates.
    for inventory in range(256):
        cpu = Board(image)
        channels = _start_board(cpu, inventory, inventory % 8 + 1)
        mask = sum(bits[i] for i in range(8) if inventory & 1 << i)
        _require((cpu.byte(SCENE + 13), cpu.byte(SCENE + 30)) == (mask, int(mask == 255)),
                 "Incorrect stage completion mask")
        fields.add(mask)
        initial = _window_sources(cpu, channels[7], mask, 0)
        cpu.run(0x80BDC2, stop=(0x80BDC5,))
        _require(_window_sources(cpu, channels[7], mask, 0) == initial,
                 "Updating the modifier unexpectedly changed the live window")
        for stage in range(1, 9):
            cpu.put(SCENE + 4, asm.read(image, 0x869B78 + stage, 1)[0])
            cpu.put(SCENE + 7, asm.read(image, 0x869B81 + stage, 1)[0])
            cpu.run(0x80BFCA)
            modifier = 16 if inventory & 1 << (stage - 1) else 0
            _require((cpu.byte(SCENE + 29), cpu.byte(SCENE + 14)) == (stage, modifier),
                     "Destination and progress modifier disagree")
            # Equal mask and modifier produce the same stage window. Check all staging writes,
            # then pass every distinct result through the ordinary consumer.
            packed = _bytes(cpu, 0xB22, 20)
            if _bytes(cpu, 0xAD2, 20) != packed:
                channels, _ = display(cpu)
            patterns.add(packed)
            selected = _window_sources(cpu, channels[7], mask, modifier)
            counts[modifier] += 1
            receipts["window"].update((addr, 4) for addr in selected)
        _collect(cpu, receipts)
    return dict(masks=len(fields), regularSelections=sum(counts.values()), unmodified=counts[0],
                modified=counts[16], uniqueRebuilds=len(patterns), stageBits=[f"{v:02X}" for v in bits])


def _collect(cpu, receipts):
    for kind, addresses in cpu.reads.items():
        receipts.setdefault(kind, set()).update((address, 1) for address in addresses)


def _fade_sources(cpu, channels, step, receipts):
    _require(set(channels) == {3, 4, 5, 6, 7}, "Missing stage transition channel")
    result = []
    for k in range(4):
        channel = 6 - k
        if channel == 3:
            mode, port, table = 0x40, 0, 0x7FD100
            source, width = 0x9FA2 + 16 * step, 1
        else:
            mode, port, table = 0x42, 0x0E + 2 * k, 0x7FD000
            source, width = 0x9EA2 + 32 * step, 2
        _require(channels[channel] == (mode, port, table, 0x86), "Incorrect transition channel")
        for i in range(14):
            addr = table + 3 * i
            _require((cpu.byte(addr), cpu.word(addr + 1)) == (0x90, source), "Unexpected indirect address")
        _require(cpu.byte(table + 42) == 0, "Missing transition terminator")
        receipts["transition"].add((0x860000 | source, 16 * width))
        result.append(asm.label(0x860000 | source))
    return result


def _fade(image, receipts):
    cpu = Board(image)
    initial = _start_board(cpu, 1, 1)
    steps = {7: _fade_sources(cpu, initial, 7, receipts)}
    cpu.run(0x80BDC2, stop=(0x80BDC5,))
    cpu.run(0x80BE07)
    downward, upward = [], []
    for visit in range(1, 25):
        cpu.run(0x80BE16)
        channels, _ = display(cpu)
        _require(cpu.byte(SCENE + 12) == 3 - visit % 3, "Unexpected stage fade delay")
        if visit == 24:
            _require(set(channels) == {7} and cpu.byte(SCENE + 1) == 4, "Expected phase four")
            break
        step = 7 - visit // 3
        _require(cpu.byte(SCENE + 15) == step, "Unexpected descending step")
        steps[step] = _fade_sources(cpu, channels, step, receipts)
        downward.append(step)
    cpu.put(SCENE + 12, 1)
    cpu.run(0x80BF00)
    for visit in range(25):
        if visit:
            cpu.run(0x80BF1F)
        channels, _ = display(cpu)
        step = min(visit // 3, 7)
        _require(cpu.byte(SCENE + 15) == step and cpu.byte(0xD2) == 2 * int(visit == 24),
                 "Unexpected ascending step")
        _require(steps[step] == _fade_sources(cpu, channels, step, receipts), "Asymmetric indirect sources")
        upward.append(step)
    _collect(cpu, receipts)
    return dict(opening=downward, closing=upward, channels=[6, 5, 4, 3], sourceAtStep=[steps[i] for i in range(8)])


def _pause(image, receipts):
    cpu = Board(image)
    cpu.d = 0x1EC8
    tables = []
    pointers = sorted(0x860000 | cpu.word(0x86A03F + 2 * i) for i in range(14))
    for cursor in range(14):
        cpu.put(0x1ED2, cursor)
        cpu.run(0x80C4A0 if cursor == 0 else 0x80C786, stop=(0x80C4B0,))
        channels, _ = display(cpu)
        address = 0x860000 | cpu.word(0x86A03F + 2 * cursor)
        _require(channels == {7: (1, 0x26, address, 0x86)}, "Unexpected pause window")
        index = pointers.index(address)
        end = pointers[index + 1] if index < 13 else 0x86A0F3
        tables.append(dict(cursor=cursor, **_direct_receipt(image, address, end, 2, True)))
        receipts["pauseWindow"].add((address, tables[-1]["credited"]))
    _collect(cpu, receipts)
    for armor in range(16):
        cpu = Board(image)
        cpu.d = 0x1EC8
        cpu.put(0x1F99, armor)
        cpu.run(0x80C8DB)
        selectors = [k for k in (4, 3, 2) if armor & (1 << (k - 1))] + [armor & 1]
        _require(cpu.reads["pauseFamily"] == {0x86A03A + k for k in selectors}, "Pause armor selector mismatch")
        _collect(cpu, receipts)
    return tables


# One sequence per starting cell. The real directional handler moves to every board cell exactly once.
ROUTES = {
    0: (1, 1, 1, 1, 4, 1, 2, 2, 4, 1, 1, 2, 4, 1, 1, 1),
    2: (1, 1, 1, 1, 4, 2, 2, 1, 4, 1, 1, 1, 8, 1, 1, 2),
    4: (1, 1, 1, 1, 4, 1, 4, 1, 2, 2, 4, 1, 1, 2, 8, 1),
}


def _cursor(cpu, pressed):
    cpu.put(0xAC, pressed)
    cpu.run(0x80BCD1, limit=7000)
    _require(cpu.d == 0 and cpu.s == 0x1FF, "Unbalanced board visit")
    return cpu.byte(SCENE + 4) + 4 * cpu.byte(SCENE + 7)


def _page(cpu, page):
    """Run the same-bank page dispatch on the command cell, bracketing its scheduler wait."""
    at, cell = {0: (0x80C01D, 0), 2: (0x80C06E, 3), 4: (0x80C0A9, 12)}[page]
    _require(cpu.byte(SCENE + 4) + 4 * cpu.byte(SCENE + 7) == cell, "Unexpected page command cell")
    cpu.d = SCENE
    cpu.run(0x80BFE8, stop=(at,), limit=2500)
    _require(cpu.pc == at and cpu.byte(SCENE + 3) == page, "Page command did not yield")
    display(cpu)
    cpu.run(at + 3, limit=2500)
    display(cpu)
    cpu.d = 0


def _run_stream(cpu, stage, execute_all):
    """Consume one panel to the first terminator. A nonempty queue goes through the normal NMI."""
    first = 0x860000 | int.from_bytes(asm.read(cpu.image, 0x869C15 + 2 * stage, 2), "little")
    cpu.panel.clear()
    cpu.put(0xAC, 0)
    origin = 0x092B
    column = row = sent = 0
    for visit in range(1, 300):
        count = len(cpu.panel)
        if execute_all:
            _cursor(cpu, 0)
        else:
            # The idle cursor does not change the page, stream or position. Isolate its
            # panel call to avoid repeatedly submitting the same two sprites.
            cpu.d = SCENE
            cpu.run(0x80C262)
            cpu.d = 0
        _require(cpu.byte(0xA3) == 0, "Unexpected resource request on an unchanged cursor")
        if len(cpu.panel) == count:
            _require(cpu.byte(0xA4) == 0, "Unexpected inline request between reads")
            continue
        current = cpu.panel[-1]
        _require(len(cpu.panel) == count + 1 and current == first + count, "Nonsequential panel read")
        value = asm.read(cpu.image, current, 1)[0]
        if value == 255:
            _require(row == 9 and cpu.byte(0xA4) == 0 and cpu.word(SCENE + 28) == current & 65535,
                     "Unexpected final panel state")
            return dict(stage=stage, **_at(first), length=count + 1, firstEnd=visit, cells=sent, breaks=row)
        if value == 254:
            _require(cpu.byte(0xA4) == 0, "Row break queued an inline packet")
            row, column = row + 1, 0
            continue
        _require(column < 10 and row < 10 and cpu.word(0x604) == 0x2C00 | value,
                 "Unexpected panel cell or packet")
        channels, dma = display(cpu)
        _require(set(channels) == {7} and dma == [(0x80, origin + 32 * row + column, 2, 0x604)],
                 "Incorrect single-cell channel-zero request")
        _require(cpu.byte(0xA4) == 0, "Inline queue was not drained")
        sent += 1
        column += 1
    raise ValueError("Panel did not terminate")


def _pages(image, receipts, execute_all):
    cpu = Board(image)
    _start_board(cpu, 0, 1)
    cpu.run(0x80BDC2, stop=(0x80BDC5,))
    cpu.run(0x80BDD8, limit=2500)
    display(cpu)
    cpu.d = 0
    for _ in range(24):
        _cursor(cpu, 0)
        display(cpu)
    routes, panel = [], []
    for page, moves in ROUTES.items():
        if page:
            for key in (4, 1, 1):
                _cursor(cpu, key)
                display(cpu)
            _page(cpu, page)
        visited = []
        for key in moves:
            cell = _cursor(cpu, key)
            visited.append(cell)
            channels, requested = display(cpu)
            _require(set(channels) == {7}, "Unexpected stage cursor channels")
            if page != 4:
                continue
            inline = [(0x80, 0x92B + row * 32, 20, 0x604 + 24 * row) for row in range(10)]
            _require(requested[-10:] == inline, "Expected ten clear packets before any panel cells")
            if cpu.byte(SCENE + 22):
                stage = cpu.byte(SCENE + 23) + 1
                panel.append(_run_stream(cpu, stage, execute_all))
        _require(sorted(visited) == list(range(16)), "Did not visit every board cell")
        routes.append(dict(page=page, pressed=list(moves), visited=visited))
    _collect(cpu, receipts)
    # The all-clear branch has a ninth palette read after its separate resource wait.
    complete = Board(image)
    _start_board(complete, 255, 1)
    complete.run(0x80BDC2, stop=(0x80BDD5,), limit=2500)
    _require(complete.pc == 0x80BDD5, "Missing all-clear wait")
    display(complete)
    complete.run(0x80BDD8, limit=2500)
    _require(0x869C16 in complete.reads["palette"], "Missing ninth palette selection")
    display(complete)
    _collect(complete, receipts)
    _require(sorted(s["stage"] for s in panel) == list(range(1, 9)), "Missing regular stage panel")
    return dict(routes=routes, streams=sorted(panel, key=lambda s: s["stage"]))


LATER = {
    "X2": (0x00801A, 0x15F979, 0x06DD24, 0x06DD4F, 56, 0xC0),
    "X3": (0x008016, 0x07FDD6, 0x06D005, 0x06D030, 127, 0x40),
}


def _latches(data, lines):
    """Model the three independent COLDATA enables on these single-write runs."""
    rows, state, offset = [], [None] * 3, 0
    while len(rows) < lines:
        _require(offset < len(data), "Missing fixed-color descriptor")
        count = data[offset]
        if not count:
            rows.extend([tuple(state)] * (lines - len(rows)))
            break
        _require(count < 128 and offset + 1 < len(data), "Expected a one-write fixed-color run")
        command = data[offset + 1]
        for component in range(3):
            if command & (32 << component):
                state[component] = command & 31
        rows.extend([tuple(state)] * min(count, lines - len(rows)))
        offset += 2
    return rows


def _later_setup(game, image):
    start, setup, header, source, spill, enable = LATER[game]
    cpu = Probe(image, db=0 if game == "X3" else 6)
    cpu.run(start, stop=(0x008047,), limit=6000)
    cpu.db = 6
    if game == "X2":
        cpu.put(0xD4, 1)
        cpu.run(0x00A361, stop=(0x0085F7,))
        _require(0x15F95A in cpu.trace and 0x15F9A0 in cpu.trace, "Missing initial X2 tables")
        cpu.put(0xD5, 2)
        cpu.put(0x0A03, 4)
        cpu.run(0x00A4EE)
    else:
        cpu.put(0xD4, 10)
        for i, word in enumerate((0, 255, 1, 158)):
            cpu.put(0xD6 + 2 * i, word, 2)
        cpu.put(0x09CB, 128)
        cpu.run(0x00AD02, hooks={0x008162: lambda q: None})
        _require(cpu.byte(0xD4) == 12, "Unexpected X3 edge count")
    _require(setup in cpu.trace, "Missing direct HDMA setup")
    table = asm.read(image, source, 73)
    _require(_bytes(cpu, 0x962, 73) == table and _bytes(cpu, 0x8D8, 7) == asm.read(image, header, 7),
             "Unexpected staged channel or list")
    cpu.run(0x7E2156)
    ports = [(a & 15, v) for a, v in cpu.writes if 0x4360 <= a & 65535 < 0x4370]
    _require(ports == list(zip(PORTS, (0, 0x32, 0x12, 9, 0, 6))), "Unexpected direct channel six")
    cpu.run(0x7E2314, stop=(0x7E232B,))
    _require([v for a, v in cpu.writes if a & 65535 == 0x420C] == [enable], "Unexpected HDMAEN")
    _require([a & 65535 for a, _ in cpu.writes[1:]] == list(range(0x902, 0x952)), "Publication size changed")
    _require(_bytes(cpu, 0x902, 80) == _bytes(cpu, 0x952, 80), "Live block differs from staging")
    _require((cpu.byte(0x952), cpu.byte(0x953)) == (spill, 0), "Unexpected adjacent staging data")
    return table, _bytes(cpu, 0x912, 66)


def _later(game, image):
    _, setup, header, source, spill, enable = LATER[game]
    table, live = _later_setup(game, image)
    mapped = direct(table, 1)
    displayed = direct(live, 1, lines=224)
    _require(all(0 < x < 128 for x in table[:-1:2]), "Unexpected fixed-color count")
    prefix_lines = sum(table[:64:2])
    _require(table[:64] == live[:64] and displayed.length == 66 and prefix_lines == 213,
             "Unexpected fixed-color prefix")
    _require(mapped.length == 73 and mapped.lines == 217 and displayed.records == 33,
             "Fixed-color list shape changed")
    reference = _latches(table, 224)
    observed = _latches(live, 224)
    different = [i for i, (a, b) in enumerate(zip(reference, observed)) if a != b]
    _require(different == list(range(213, 224)), "Unexpected clipped rows")
    _require(len(set(observed[212:])) == 1, "Unexpected fixed-color change at adjacent count")
    return dict(schemaVersion=1, game=game, romSha1=asm.REVISIONS[game],
                entry=asm.label(setup), header=asm.label(header), source=asm.label(source),
                enable=f"{enable:02X}", records=mapped.records, encodedRows=mapped.lines,
                staged=mapped.length, published=64, publishedRows=prefix_lines, visibleRecords=displayed.records,
                adjacentCount=spill, adjacentEnables=0, differentFromFullList=different,
                ranges=_ranges(image, {"descriptor": {(header, 7)}, "staging": {(source, mapped.length)}}))


def _ranges(image, receipts):
    ranges = []
    claimed = set()
    for kind, spans in sorted(receipts.items()):
        for span in intervals(image, spans):
            start = int(span["fileOffset"], 16)
            run = range(start, start + span["length"])
            _require(claimed.isdisjoint(run), "Overlapping HDMA receipts")
            claimed.update(run)
            ranges.append(dict(kind=kind, **span))
    return sorted(ranges, key=lambda r: r["fileOffset"])


def _x1(image, execute_all):
    scene = post_sigma(image)
    receipts = {
        "sceneDirectory": {(0x868988, 40)},
        "sceneColor": {(int(t["address"].replace(":", ""), 16), t["credited"])
                        for t in scene["tables"] if t["credited"]},
        "equipment": {(int(t["address"].replace(":", ""), 16), t["length"]) for t in scene["armor"]},
        "window": set(), "transition": set(), "pauseWindow": set(),
    }
    progress = _progress(image, receipts)
    fade = _fade(image, receipts)
    pages = _pages(image, receipts, execute_all)
    pause = _pause(image, receipts)
    return dict(schemaVersion=1, game="X1", romSha1=asm.REVISIONS["X1"],
                display="80:83D9", registerLoop="80:8289", enable="80:840C",
                scene=scene, progress=progress, transition=fade, board=pages, pause=pause,
                ranges=_ranges(image, receipts))


def describe(game, image, *, execute_all=False):
    _require(sha1(image).hexdigest() == asm.REVISIONS[game], f"Unexpected {game} revision")
    return _x1(image, execute_all) if game == "X1" else _later(game, image)


def render(reports):
    x1 = reports["X1"]
    scene, progress = x1["scene"], x1["progress"]
    tables = scene["tables"]
    credited = sum(t["credited"] for t in tables)
    lines = [
        "# HDMA tables and display requests", "",
        "These probes follow the CPU from the table producers to the writes that enable the channels. "
        "For indirect tables, the source bounds follow from the counts, mode, bank and addresses actually "
        "published. The line model covers 224 rows from zero. No display hardware or beam timing is emulated.", "",
        "| USA image | SHA-1 | Distinct source bytes | Report |",
        "| --- | --- | ---: | --- |",
    ]
    for game, report in reports.items():
        size = sum(span["length"] for span in report["ranges"])
        lines.append(f"| {game} | `{report['romSha1']}` | {size:,} | [{game.lower()}.json]({game.lower()}.json) |")
    lines += [
        "", "The reports include byte counts, headerless file offsets, bus addresses and SHA-256 receipts. "
        "Some ranges overlap earlier reviews. Count their union only once. A receipt establishes a read "
        "or a bounded hardware source request. It cannot establish visual parity.", "",
        "[Probe](../../../tools/parity/native_hdma_tables.py) · "
        "[Tests](../../../tools/parity/test_native_hdma_tables.py)", "",
        "## X1 post-Sigma scene", "",
        "Run [the countdown](../native-code/x1/x1-shared-80a1ca.md) at $80:A101 with D=$1E48, "
        "DBR=$86, M8/X8, phase two and one visit remaining. At zero, the scene reserves the first "
        "available slot. The ordinary path sets channel seven to direct mode zero for $2132. The "
        "[display dispatcher](../native-code/x1/x1-shared-808bcb.md) at $80:83D9 runs separately "
        "with D zero, DBR=$80, offset zero and the two pending bytes clear. It writes the enabled "
        "channels in descending order and publishes the mask at $80:840C. When the mask is nonzero "
        "it also copies 80 bytes from $0B22 to $0AD2.", "",
        "Sample immediately after setup and once after each $80:A13A visit. Advance $0B9B by one "
        "per visit. The first pointer is installed twice, first during setup and then on the first "
        "multiple of four. The table below reports the resulting number of enabled publications for "
        "the four initial residues 0, 1, 2, 3. These measurements have no wall-clock units.", "",
        "| Index | Word | List | Encoded rows | Static bytes | Bytes needed for 224 lines | Enabled publications |",
        "| ---: | --- | --- | ---: | ---: | ---: | --- |",
    ]
    for t in tables:
        counts = ", ".join(str(c) for c in t["publications"])
        lines.append(f"| {t['index']} | {t['word']} | {t['address']} | {t['lines']} | "
                     f"{t['length']} | {t['bytesFor224']} | {counts} |")
    lines += [
        "", f"Only **{credited} bytes** of the direct tables receive credit. Stop at an earlier "
        "terminator or after the run containing the last requested row. The final list at $86:8CFF "
        "receives none. The controller writes its pointer at $80:A51A, then clears the flag at "
        "$80:A152 in the same visit. Sampling in between can expose that list only in the synthetic "
        "test with both $0B9D and $0BA0 clear. Either pending flag suppresses the ordinary update. "
        "The tests do not establish the interrupt phase required to display this final list.", "",
        "The scene also uses channel zero. The last movement at $80:A1CA queues five rows. For each "
        "of the sixteen low armor nibbles, index `(armor & 1) | ((armor & 4) >> 1)` selects one "
        "of four 40-byte sources starting at $86:88E8. The [queue consumer](../native-code/x1/x1-service-8082c8.md) "
        "issues five eight-byte requests from consecutive addresses to VRAM words $5172, $5192, "
        "$51B2, $51D2 and $51F2. This step checks the channel start registers and drained cursor.", "",
        "## X1 stage selection", "",
        "Start at $80:BCF7 with D=$1E48. Stop at $80:BD33 and resume at $80:BDB4 after independent "
        "resource preparation. The stage order for bits $40 in the eight word slots starting at "
        f"$1F88 maps to progress masks `{' '.join(progress['stageBits'])}`. "
        "The [window builder](../native-code/x1/x1-shared-80c18d.md) runs before $80:BDC2 updates "
        "the modifier. The initial window therefore uses zero even on a cleared stage.", "",
        f"Check all {progress['masks']} inventories against eight regular destinations at $80:BFCA. "
        f"The {progress['regularSelections']:,} results include {progress['modified']:,} with "
        f"modifier $10 and {progress['unmodified']:,} with zero. They produce "
        f"{progress['uniqueRebuilds']} distinct rebuilt lists. The empty inventory cannot select "
        "a cleared destination and the full inventory cannot select an uncleared one. Each change "
        "is published through channel seven in mode $44, starting at $2126. The counts 16, 48, "
        "48, 48, 48, 16 hold six four-byte requests from $86:9BA3 through $86:9BD6.", "",
        "Four [additional channels](../native-code/x1/x1-shared-80c2ff.md) use the following "
        "indirect sources. Each group contains fourteen $90 runs. The data address resets on "
        "every run, so each group reads one 16-line pattern fourteen times.", "",
        "| Step | Channels 6, 5, 4 to $210E, $2110, $2112 | Channel 3 to $2100 |",
        "| ---: | --- | --- |",
    ]
    for k, values in enumerate(x1["transition"]["sourceAtStep"]):
        lines.append(f"| {k} | {values[0]} × 32 bytes | {values[3]} × 16 bytes |")
    lines += [
        "", "Opening starts with step seven. The timer decrements before the test, expires every "
        "three visits and removes the four channels on visit 24. Closing starts at zero after "
        "$80:BF00. On visit 24 at $80:BF1F, the major state advances while step seven is still "
        "published. The controller probes supply the intervening exit condition directly.", "",
        "### Board changes and channel zero", "",
        "The same board update rebuilds the window while the [information panel](../native-code/x1/x1-shared-80c262.md) "
        "queues individual cells. The directional input sequences in x1.json visit all sixteen "
        "cells once per page. For every move, run $80:BCD1 through its return, including the "
        "[two sprite slots](../native-code/x1/x1-shared-818000.md). Between page routes use "
        "down, right, right to reach the next command cell. Run $80:BFE8 in isolation and service "
        "the channel requests at the explicit wait. This leaves the game scheduler outside the test.", "",
        "Page four first requests a ten-row clear with twenty bytes per row. Each subsequent "
        "ordinary stream byte reaches the NMI as a two-byte request from $00:0604. A row break "
        "advances to the next row without a write. The first end marker leaves the pointer in "
        "place. Count visits from the next update after clearing.", "",
        "| Stage | Source | Bytes including end | Cells sent | Row breaks | First end visit |",
        "| ---: | --- | ---: | ---: | ---: | ---: |",
    ]
    for row in x1["board"]["streams"]:
        lines.append(f"| {row['stage']} | {row['address']} | {row['length']} | {row['cells']} | "
                     f"{row['breaks']} | {row['firstEnd']} |")
    lines += [
        "", "The receipt for these streams stops at $86:9E9B. It leaves the next six bytes open. "
        "Only nine of the sixteen palette-selector positions at $86:9C07 have reader evidence. "
        "The ninth comes from the completed board, with all eight flags set. The pause controls "
        "exercise fourteen [direct mode-one windows](../native-code/x1/x1-shared-808bcb.md) and "
        "the five [armor selectors](../native-code/x1/x1-shared-80c8db.md) independently.", "",
        "## X2 and X3 fixed color", "",
        "The [X2 replacement](../native-code/x2/x2-shared-15f95a.md) and [X3 phase ten](../native-code/x3/x3-shared-07fdd6.md) "
        "stage byte-identical 73-byte direct lists. Run the reset relocation in both games. In X2, "
        "enter $00:A361 with $D4=1, stop at $00:85F7, then select $D5=2 and $0A03=4 before "
        "$00:A4EE. In X3, supply phase ten, bounds (0, 255, 1, 158) and clock 128. Enter $00:AD02 "
        "with only the scheduler wait replaced. Both tests run $7E:2156 and $7E:2314 through "
        "the publication ending immediately before $7E:232B.", "",
        "| Game | Setup | Table | Enabled mask | Bytes staged | Bytes published | Rows covered | Adjacent count |",
        "| --- | --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]
    for game in ("X2", "X3"):
        r = reports[game]
        lines.append(f"| {game} | {r['entry']} | {r['source']} | `{r['enable']}` | {r['staged']} | "
                     f"{r['published']} | {r['publishedRows']} | {r['adjacentCount']} |")
    lines += [
        "", "The CPU reads all 73 source bytes. Its 80-byte publication copies $0952..09A1 to "
        "$0902..0951. Channel six starts sixteen bytes into that block at $0912. The next "
        "descriptor after 213 rows therefore comes from $0952, where the existing staging data "
        "disables all three component selections. Each component keeps its previous setting. "
        "Interpreting the uncropped ROM list instead would change the result on rows **213–223** "
        "in both 224-row projections. Only a hardware trace can establish the visible outcome.", "",
        "## XSharp checks and limits", "",
        "[SnesHdmaTable.Decode](../../../XSharpShared/Graphics/Snes/SnesHdmaTable.cs) handles "
        "direct tables. [X1PauseMenuRaster](../../../XSharpShared/Engine/Menus/X1PauseMenuRaster.cs) "
        "uses it for the cursor. Indirect sources and partial component updates require the table "
        "bank, address reset and per-component retention described here. "
        "[SnesWindowColorFrame.Configure](../../../XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs) "
        "accepts one fixed RGB triple per configuration. The controls here can change it within "
        "a frame. [GameManager](../../../XSharp/Engine/Games/GameManager.cs) can load a stage "
        "selection level, which alone does not establish the three-visit panel cadence. "
        "These are code comparisons. No managed rendering was measured.", "",
        "Use `python -B tools/parity/native_hdma_tables.py` to check the files. Add `--write` "
        "to regenerate. The default isolates $80:C262 on unchanged panel visits. Use "
        "`--execute-all` to repeat the full $80:BCD1 controller between moves as well. Both "
        "modes must produce identical reports. No table payloads, tiles or colors are exported.", "",
    ]
    return "\n".join(lines)


def documents(images, *, execute_all=False):
    reports = {g: describe(g, images[g], execute_all=execute_all) for g in GAMES}
    _require(asm.read(images["X2"], 0x06DD4F, 73) == asm.read(images["X3"], 0x06D030, 73),
             "The two fixed-color tables differ")
    files = {f"{g.lower()}.json": json.dumps(r, indent=2) + "\n" for g, r in reports.items()}
    files["README.md"] = render(reports)
    return files


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the reports")
    parser.add_argument("--execute-all", action="store_true", help="Run the full board on idle visits too")
    args = parser.parse_args()
    files = documents({g: asm.load_game(g) for g in GAMES}, execute_all=args.execute_all)
    asm.verify(files, DEST, args.write)
    print("Verified HDMA publication, stage windows and channel-zero requests.")
