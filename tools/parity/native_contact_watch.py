"""Track a DP+$20 pointer until an original rectangle reader consumes it.

Use only bounded CPU tests with the pinned cartridge. The ROM-specific
producer checks and instruction addresses come from each game's review.
"""
from collections import defaultdict
from dataclasses import dataclass
import unittest
from unittest.mock import patch

import annotated_routines as asm
from native_probe import Probe


@dataclass(frozen=True)
class Reader:
    game: str
    bank: int
    current: int
    peer: int
    reads: dict

    def counts(self, measurement):
        role = measurement["index"]
        fields = {f"{pc:06X}": offsets for pc, (r, offsets) in self.reads.items() if r == role}
        counts = measurement["reads"]
        if (role not in ("X", "Y") or counts.keys() != fields.keys()
                or any(type(c) is not int for c in counts.values())):
            raise ValueError("Unexpected rectangle role, count type or instruction")
        by_field = {offsets: counts[k] for k, offsets in fields.items()}
        x, y = by_field[(0, 1)], by_field[(1, 2)]
        if x <= 0 or not 0 <= y <= x or by_field[(2,)] != x or by_field[(3,)] != x:
            raise ValueError("Incomplete receipt at extent or offset operand")
        return x, y

    def receipt(self, image, role, base, instructions):
        pcs = {offsets: f"{pc:06X}" for pc, (r, offsets) in self.reads.items() if r == role}
        # The second word load only follows an accepted X comparison. Its
        # bytes are already included in the three unconditional operands.
        uses = [pcs[(0, 1)], pcs[(2,)], pcs[(3,)]]
        group = dict(at=f"{self.bank:02X}0000", uses=uses, firstIndex=base & 65535, count=1, stride=4)
        address, readers, span = asm.table_footprint(image, group, instructions)
        if address != base or [size for _, size in readers] != [2, 1, 1]:
            raise ValueError("Unexpected physical descriptor interval")
        return dict(span, fileOffset=f"{asm.offset(base):06X}", kind="contactBox")


def instructions(image, game, name, targets):
    note = asm.read_note(asm.ROOT / f"tools/parity/native_notes/{name}.json")
    found = {}
    for block in note["blocks"]:
        start = asm.address(block["at"])
        if start > max(targets) or start + 4 * block["count"] <= min(targets):
            continue
        for op in asm.walk(image, start, block["count"], block["m"], block["x"], block["notes"]):
            if op.bus in targets:
                found[op.bus] = op
    if found.keys() != targets or note["id"] != name or note["game"] != game:
        raise ValueError(f"Missing canonical producer or consumer instructions in {name}")
    return found


def _key(addr):
    """Only the ordinary low-WRAM window can hold a tracked direct-page pointer."""
    lo = addr & 0xFFFF
    bank = addr >> 16
    return lo if lo < 0x2000 and (bank == 0x7E or bank & 127 < 64) else None


def _forget(p, addr, size):
    if not getattr(p, "_contact_stores", None):
        return
    for offset in range(size):
        key = _key(addr + offset)
        if key is not None:
            p._contact_stores.pop(key, None)
            p._contact_stores.pop(key - 1, None)


class Observation(unittest.TestResult):
    """Record only CPU reads made inside named tests against the pinned immutable image."""
    def __init__(self, image, reader, producer, cases):
        self.reader, self.producer, self.cases = reader, producer, cases
        self.first_pc = min(reader.current, reader.peer)
        self.last_pc = max(reader.reads)
        super().__init__()
        self.image = image
        self.case = None
        self.hits = defaultdict(lambda: defaultdict(int))

    def startTest(self, test):
        super().startTest(test)
        self.case = test.id()

    def stopTest(self, test):
        self.case = None
        super().stopTest(test)

    def begin(self, p):
        p._record_contact = bool(self.case and isinstance(p.image, bytes) and p.image == self.image
                                 and hasattr(p.trace, "__getitem__"))
        if not p._record_contact or getattr(p, "_contact_case", None) != self.case:
            p._contact_stores = {}
        p._contact_case = self.case
        p._contact_slots = {}

    def observe(self, p, addr):
        pc = p.trace[-1]
        if pc in (self.reader.current, self.reader.peer):
            # Before PHD / PLD, local D and the original X identify the records.
            role, slot = ("X", p.d) if pc == self.reader.current else ("Y", p.x)
            if _key(addr) == slot + 0x20:
                p._contact_slots[role] = slot
            return
        if pc not in self.reader.reads or p.db != self.reader.bank or p.ix != 16 or p.d != 0:
            return
        role, offsets = self.reader.reads[pc]
        pointer = p.x if role == "X" else p.y
        slot = p._contact_slots.get(role)
        if slot is None or pointer < 0x8000:
            return
        offset = addr - ((self.reader.bank << 16) + pointer)
        if offset not in offsets or p.m != 8 * len(offsets):
            raise ValueError("Unexpected rectangle operand or width")
        retained = p._contact_stores.get(slot + 0x20)
        if not retained or retained[0] != pointer:
            kind, source, store = "input", 0, 0
        else:
            _, kind, source, store = retained
        self.hits[self.case, role, slot, pointer, kind, source, store][pc, offset] += 1

    def execute(self, names=None):
        if names is None:
            names = self.cases
        suite = unittest.defaultTestLoader.loadTestsFromNames(list(names))
        original_run, original_write, original_put, original_byte = Probe.run, Probe._write, Probe.put, Probe.byte

        def run(p, *args, **kwargs):
            self.begin(p)
            try:
                return original_run(p, *args, **kwargs)
            finally:
                p._record_contact = False

        def put(p, addr, value, size=1):
            result = original_put(p, addr, value, size)
            _forget(p, addr, size)
            return result

        def write(p, addr, value, bits):
            result = original_write(p, addr, value, bits)
            if addr & 0xFFFF < 0x2000:
                _forget(p, addr, bits // 8)
                if bits == 16 and value & 0x8000 and _key(addr) == p.d + 0x20 and getattr(p, "_record_contact", False):
                    target = value & 0xFFFF
                    p._contact_stores[p.d + 0x20] = (target, *self.producer(p, target))
            return result

        def byte(p, addr):
            value = original_byte(p, addr)
            if getattr(p, "_record_contact", False) and p.trace and self.first_pc <= p.trace[-1] <= self.last_pc:
                self.observe(p, addr)
            return value

        with patch.object(Probe, "put", put), patch.object(Probe, "_write", write), \
                patch.object(Probe, "byte", byte), patch.object(Probe, "run", run):
            suite.run(self)
        if (not self.wasSuccessful() or self.skipped or self.expectedFailures or not self.testsRun
                or self.testsRun != len(names)):
            raise ValueError(f"Incomplete contact replay {self.errors} {self.failures} {self.skipped}")
        return self.rows()

    def rows(self):
        result = []
        for key, raw in sorted(self.hits.items()):
            case, role, slot, pointer, kind, source, store = key
            counts = {}
            for pc, (target, offsets) in self.reader.reads.items():
                if target != role:
                    continue
                values = {raw[pc, i] for i in offsets}
                if len(values) != 1:
                    raise ValueError("Partial word fetch in a rectangle test")
                counts[f"{pc:06X}"] = values.pop()
            result.append(dict(test=case, index=role, slot=f"{slot:04X}", at=f"{self.reader.bank:02X}{pointer:04X}", origin=kind,
                               source=f"{source:06X}" if source else None, store=f"{store:06X}" if store else None,
                               reads=counts))
        return result
