"""Audit receiver/weapon lookups on the three pinned cartridges."""
from collections import Counter
from contextlib import contextmanager
from copy import deepcopy
from importlib.util import find_spec
from io import StringIO
from unittest.mock import patch
import csv
from dataclasses import dataclass
from hashlib import sha1
from pathlib import Path
import argparse
import json

import annotated_routines as asm
import native_dispatch as dispatch
from native_probe import Probe, N, Z


DEST = asm.ROOT / "docs/parity/native-damage-rows"


@dataclass(frozen=True)
class Profile:
    game: str
    rows: int
    columns: int
    base: int
    first: int
    end: int
    directory: int
    actor: int
    weapon: int
    entry: int
    offset_load: int
    byte_load: int
    subtract: int
    finish: int
    handler_table: int
    cue: int
    saved: int
    note: str

    @property
    def bank(self):
        return self.base >> 16


PROFILES = {
    "X1": Profile("X1", 20, 30, 0x86EF37, 0x86EF7D, 0x86F1B7, 0x80F6A5,
                  0x0E68, 0x1228, 0x849E10, 0x849E25, 0x849E40, 0x849E6E, 0x849EA4,
                  0x849EE5, 0x8088A2, 0x1F1E, "x1-pool-f793-06"),
    "X2": Profile("X2", 32, 38, 0x06F3A4, 0x06F40A, 0x06F831, 0x80F90D,
                  0x0D18, 0x10D8, 0x08DA9B, 0x08DAB9, 0x08DAD4, 0x08DB02, 0x08DB38,
                  0x08DB79, 0x00851E, 0x1F30, "x2-boss-damage"),
    "X3": Profile("X3", 35, 38, 0x06E4A5, 0x06E4EB, 0x06EA1D, 0x80F7A8,
                  0x0D18, 0x10D8, 0x04CEDE, 0x04CEF3, 0x04CF0E, 0x04CF3D, 0x04CFA3,
                  0x04CFE4, 0x018000, 0x1F30, "x3-pool-f7a8-04"),
}
COMPANION = 0x04CF7E
HEADERS = ("row", "column", "address", "value", "route", "handler", "hpByte", "result", "secondary",
           "weaponPhase", "weapon2", "weapon3", "weapon30", "weapon38", "actorPhase", "actor30",
           "actor33", "extraRead", "requests")


def _require(ok, description):
    if not ok:
        raise ValueError(description)


def _word(image, address):
    return int.from_bytes(asm.read(image, address, 2), "little")


def _hex(number, width=2):
    return f"{number:0{width}X}"


def _opcode(image, pc, bits, base, opcode):
    ins = asm.decode(image, pc, bits, 16)
    _require(ins.raw[0] == opcode and int.from_bytes(ins.raw[1:], "little") == base & 65535,
             f"Unexpected table instruction at {asm.label(pc)}")
    return ins


def _readers(image, spec):
    code = {spec.offset_load: _opcode(image, spec.offset_load, 16, spec.base, 0xB9),
            spec.byte_load: _opcode(image, spec.byte_load, 8, spec.base, 0xB9),
            spec.subtract: _opcode(image, spec.subtract, 8, spec.base, 0xF9)}
    if spec.game == "X3":
        code[COMPANION] = _opcode(image, COMPANION, 8, spec.base, 0xB9)
    return code


def layout(image, spec):
    """Reject an unsupported profile or a row that would borrow an adjacent table."""
    _require(spec == PROFILES.get(spec.game), "Unsupported receiver profile")
    _require(sha1(image).hexdigest() == asm.REVISIONS[spec.game], "Wrong cartridge revision")
    tables = [d for d in dispatch.DISPATCH[spec.game] if d.table == spec.directory]
    _require(len(tables) == 1 and len(dispatch.decode(image, tables[0])) == spec.columns,
             "Unexpected weapon dispatch width")
    starts = tuple(spec.base + _word(image, spec.base + 2*r) for r in range(spec.rows))
    _require(min(starts) == spec.first and max(starts) + spec.columns == spec.end,
             "Unexpected bounds of response rows")
    for start in starts:
        _require(start >> 16 == (start+spec.columns-1) >> 16 == spec.bank, "Response row crossed DBR")
    aliases = [[i for i, n in enumerate(starts) if n == start] for start in sorted(set(starts))]
    expected = {"X1": [[1, 2]], "X2": [[3, 4, 17, 18, 19]], "X3": []}
    _require([group for group in aliases if len(group) > 1] == expected[spec.game],
             "Unexpected receiver aliases")
    unique = sorted(set(starts))
    uneven = [(a, b) for a, b in zip(unique, unique[1:]) if b-a != spec.columns]
    _require(uneven == ([(0x06F5AC, 0x06F5D1)] if spec.game == "X2" else []),
             "Unexpected spacing of response rows")
    return starts


def cell_address(spec, starts, row, column):
    if (type(row) is not int or type(column) is not int or not 0 <= row < spec.rows or
            not 0 <= column < spec.columns):
        raise ValueError("Selector outside the reviewed receiver or weapon range")
    if len(starts) != spec.rows or not spec.first <= starts[row] <= spec.end-spec.columns:
        raise ValueError("Response pointer outside the reviewed table")
    return starts[row] + column


def _inspect_read(p, spec, pc, address):
    """Snapshot the registers at the original ROM read, independent of the synthetic caller."""
    width = 16 if pc == spec.offset_load else 8
    _require((p.m, p.ix, p.db) == (width, 16, spec.bank), "Unexpected response instruction ABI")
    _require(spec.base+p.y <= address < spec.base+p.y+width//8, "Wrong effective response address")
    return pc, address, p.d, p.x, p.y


class Reader(Probe):
    def __init__(self, image, spec):
        super().__init__(image, db=spec.bank, d=spec.actor, x=spec.weapon, ix=16)
        self.spec = spec
        self.accesses = []
        self.sites = (spec.offset_load, spec.byte_load, spec.subtract, COMPANION)

    def byte(self, addr):
        if self.trace and self.trace[-1] in self.sites:
            self.accesses.append(_inspect_read(self, self.spec, self.trace[-1], addr))
        return super().byte(addr)


def direct(image, spec, starts, row, column, *, hp=32):
    """Run one forced pair after collision acceptance. Stop at the merge before common cleanup."""
    _require(type(hp) is int and 0 <= hp <= 255, "Expected a receiver HP byte")
    actor, shot = spec.actor, spec.weapon
    word = spec.base+row*2 if type(row) is int else 0
    address = cell_address(spec, starts, row, column)
    p = Reader(image, spec)
    p.put(actor+39, hp)
    p.put(actor+40, row | 0xAD00, 2)
    p.put(shot+10, column | 0xCB00, 2)
    p.put(shot+1, 0xA35502, 3)
    commands = []

    def request(q):
        commands.append(q.a & 255)

    p.run(spec.entry, stop=(spec.finish,), hooks={spec.cue: request}, limit=200)
    _require((p.pc, p.d, p.db, p.m, p.ix, p.s) == (spec.finish, actor, spec.bank, 8, 16, 0x1FF),
             "Unbalanced response branch")
    _require(p.word(spec.saved) == shot and p.byte(spec.saved-1) == column, "Wrong published weapon")
    response = asm.read(image, address, 1)[0]
    want = [(spec.offset_load, word+i, actor, shot, row*2) for i in (0, 1)]
    want.append((spec.byte_load, address, actor, shot, address-spec.base))
    handler = ""
    extra = ""
    if response & 128:
        route = "reflect" if response == 128 else "link"
        _require(response in ((128, 130, 132, 134) if spec.game == "X3" else (128,)),
                 "Unexpected indirect response")
        target = (spec.entry & 0xFF0000) | _word(image, spec.handler_table + (response & 127))
        _require(target in p.trace and spec.subtract not in p.trace, "Wrong special handler")
        handler = asm.label(target)
        _require(p.byte(actor+39) == hp and p.byte(4) == 0, "Special response changed HP or status")
    else:
        want.append((spec.subtract, address, actor, shot, address-spec.base))
        low = max(0, (hp & 127)-response)
        route = "deplete" if not low else "damage" if response else "zero"
        _require((p.p & (N | Z)) == (N | Z), "Unexpected flags after numeric TSB")
        _require((p.byte(actor+39), p.byte(4)) == (0x80 | low, 255 if not low else int(response != 0)),
                 "Wrong numeric response")
        if spec.game == "X3" and low and column == 4:
            want.append((COMPANION, address+1, actor, shot, address+1-spec.base))
            extra = asm.label(address+1)
    _require(p.accesses == want, "Missing, repeated or misdirected table read")
    return [_hex(row), _hex(column), asm.label(address), _hex(response), route, handler,
            p.byte(actor+39), p.byte(4), p.byte(5), p.byte(shot+1), p.byte(shot+2), p.byte(shot+3),
            p.byte(shot+48), p.word(shot+56), p.byte(actor+1), p.byte(actor+48), p.word(actor+51),
            extra, len(commands)]


def matrix(image, spec):
    starts = layout(image, spec)
    _readers(image, spec)
    return [direct(image, spec, starts, row, col)
            for row in range(spec.rows) for col in range(spec.columns)]


# PC list limited to the paths in the bounded fixtures. Only the last write
# of each selector is eligible. In particular, X1 replaces the initial Buster
# index on the same allocation when a special weapon is selected.
X1_STORES = (0x81C547, 0x888739, 0x83B30B, 0x879314, 0x87D9B5, 0x889D8D, 0x878C41, 0x81B639)
X1_REQUESTS = ((0, 0), (0, 2), (0, 4), (14, 0), (16, 0), (14, 4), (16, 4))
BODY_STORES = {"X1": X1_STORES, "X2": (0x01AE4B,), "X3": (0x02E18C, 0x13DF02)}
SHOT_STORES = {"X1": (0x8194BC, 0x81952C, 0x819D54), "X2": (0x08B86A,), "X3": (0x04A50A,)}
PLAYERS = {"X1": 0xBA8, "X2": 0x9D8, "X3": 0x9D8}


class Origins:
    """Remember observed writes to two low bytes, tracing mirrors and intervening writes."""

    def __init__(self, image, spec):
        self.spec = spec
        self.starts = layout(image, spec)
        self.shot = spec.weapon
        self.offset = spec.offset_load - 7
        self.column = spec.entry + 5
        self.events = []
        self.active = False
        self.pcs = {self.column, self.offset, spec.offset_load, spec.byte_load, spec.subtract}
        if spec.game == "X3":
            self.pcs.add(COMPANION)
        _require(asm.read(image, self.column, 3) == b"\xBD\x0A\x00" and
                 asm.read(image, self.offset, 2) == b"\xA5\x28", "Unrecognized selector loads")

    def _forget(self, p, addr, size):
        origins = getattr(p, "_damage_origins", None)
        if origins:
            for i in range(size):
                origins.pop(Probe._address((addr+i) & 0xFFFFFF), None)

    def _remember(self, p, pc):
        spec = self.spec
        addr, value = p.writes[-1]
        body = pc in BODY_STORES[spec.game]
        if body:
            raw = b"\x86\x28" if pc == 0x888739 else b"\x85\x28"
            width = 16 if pc == 0x02E18C else 8
            d, target = spec.actor, spec.actor+40
        else:
            raw = b"\x99\x0A\x00"
            width, d = 16, PLAYERS[spec.game]
            if pc == 0x819D54:
                raw = bytes((0x9D, 10, 0))
                _require(p.x == spec.weapon+64, "Unexpected muzzle slot")
                target = (spec.bank << 16) + p.x + 10
            else:
                _require(p.y == spec.weapon, "Unexpected allocation slot")
                target = (spec.bank << 16) + spec.weapon + 10
        _require((addr, p.d, p.db, p.m, p.ix) == (target, d, spec.bank, 8, width)
                 and asm.read(p.image, pc, len(raw)) == raw, "Unreviewed selector store")
        if not hasattr(p, "_damage_origins"):
            p._damage_origins = {}
        p._damage_origins[Probe._address(addr)] = (pc, value)

    def _observe(self, p, addr, value, pc):
        s = self.spec
        if not self.events:
            self.shot = p.x
            _require(p.x == s.weapon or (s.game == "X1" and p.x == s.weapon+64), "Unexpected shot slot")
        _require((p.d, p.x, p.db, p.ix) == (s.actor, self.shot, s.bank, 16), "Wrong actor or shot")
        store = 0
        if pc in (self.column, self.offset):
            key = self.shot+10 if pc == self.column else s.actor+40
            target = key if pc == self.offset else (s.bank << 16) + key
            _require(p.m == 16 and addr in (target, target+1), "Unexpected selector byte")
            if addr == target:
                origin = getattr(p, "_damage_origins", {}).get(Probe._address(addr))
                _require(origin is not None and origin[1] == value, "Selector lost native provenance")
                store = origin[0]
        else:
            _inspect_read(p, s, pc, addr)
        self.events.append((pc, addr, value, store))

    @contextmanager
    def watch(self):
        put, write, byte, data = Probe.put, Probe._write, Probe.byte, Probe._data
        stores = set(BODY_STORES[self.spec.game] + SHOT_STORES[self.spec.game])

        def seed(p, addr, value, size=1):
            put(p, addr, value, size)
            self._forget(p, addr, size)

        def replace(p, addr, value, bits):
            write(p, addr, value, bits)
            self._forget(p, addr, bits//8)

        def op(p, name, mode, arg, pc):
            data(p, name, mode, arg, pc)
            if pc in stores:
                self._remember(p, pc)

        def consume(p, addr):
            value = byte(p, addr)
            if self.active and p.trace and p.trace[-1] in self.pcs:
                self._observe(p, addr, value, p.trace[-1])
            return value

        with (patch.object(Probe, "put", seed), patch.object(Probe, "_write", replace),
              patch.object(Probe, "_data", op), patch.object(Probe, "byte", consume)):
            yield self

    def begin(self):
        self.active = True
        self.events.clear()

    def quiet(self):
        self.active = False
        _require(not self.events, "Premature response read")

    def finish(self, p, *, stage, request, visit, before):
        self.active = False
        e, s = self.events, self.spec
        seq = [self.column]*2 + [self.offset]*2 + [s.offset_load]*2 + [s.byte_load]
        _require([pc for pc, *_ in e[:7]] == seq and p.trace.count(s.entry) == 1,
                 "Expected a single native hit")
        col, row = e[0][2], e[2][2]
        word, cell = s.base+row*2, cell_address(s, self.starts, row, col)
        addr = (s.bank << 16) + self.shot + 10
        _require([v[1] for v in e[:7]] == [addr, addr+1, s.actor+40, s.actor+41, word, word+1, cell],
                 "Selector and actual addresses disagree")
        _require(e[4][2] + 256*e[5][2] == cell-col-s.base, "Directory value disagrees with ROM")
        value = e[6][2]
        extra = []
        if value < 128:
            extra = [(s.subtract, cell, value, 0)]
        _require(e[7:] == extra, "Unexpected secondary use in an actor test")
        _require(p.byte(s.saved-1) == col and p.word(s.saved) == self.shot, "Wrong impact slot")
        return dict(stage=_hex(stage), actor=_hex(p.byte(s.actor+10)), request=request, visit=visit,
                    bodyStore=_hex(e[2][3], 6), shotStore=_hex(e[0][3], 6), row=_hex(row), column=_hex(col),
                    pointer=_hex(word, 6), response=_hex(cell, 6), value=_hex(value),
                    subtract=bool(extra), hpBefore=before, hpAfter=p.byte(s.actor+39),
                    receiverAfter=_hex(p.byte(s.actor+40)), slot=_hex(self.shot, 4), weaponPhase=_hex(p.byte(self.shot+1)),
                    hitbox=_hex(p.word(self.shot+32), 4))


def _x1(image, audit):
    from test_x1_boss_victory import B, P, W, CASES, BOUNDARIES, _opening, _scan, weapon_visit

    stops = (*BOUNDARIES, 0x8087A2, 0x818246, 0x818526, 0x81816B, 0x849D07, 0x80CF02)
    for stage in range(1, 9):
        base, x, y, shape = _opening.__wrapped__(image, stage)
        for request in (*X1_REQUESTS, (0, 4, 7)):
            selected, charge = request[:2]
            reserved = len(request) == 3
            p = deepcopy(base)
            _require(p.byte(P+53) == p.byte(W) == p.byte(0x1F0D) == 0, "Weapon pool not ready")
            if selected:
                p.put(0x1F85+selected, 0xDC00, 2)
            for a, value in ((5, x-16), (8, y+3), (32, 0xA552), (51, selected)):
                p.put(P+a, value, 2)
            p.put(P+17, 64)
            p.put(P+103, 1)
            p.put(P+89, charge)
            p.put(B+39, 24)
            if reserved:
                for slot in range(W+64, W+512, 64):
                    _require(not p.byte(slot), "Unexpected occupied weapon slot")
                    p.put(slot, 1)
            p.d, p.a = P, 0
            p.run(0x8193A8, limit=10000, stop=stops)
            _require(p.pc == 0x81942A and 0x8193E8 in p.trace, "No X1 admission")
            if reserved:
                _require(0x819D49 in p.trace and 0x819D54 not in p.trace, "Expected a failed muzzle request")
                for slot in range(W+64, W+512, 64):
                    p.put(slot, 0)
            weapon_visit(p, sweep=True, stop=stops)
            _require(p.pc == 0x80D40F, "Unexpected X1 weapon boundary")
            weapon_visit(p, trails=True, stop=stops)
            _require(p.pc == 0x80D46C, "Unexpected X1 trail boundary")
            audit.begin()
            _scan(p, CASES[stage][2], stop=stops)
            _require(p.pc == 0x80D50F and CASES[stage][3] in p.trace and p.word(B+32) == shape,
                     "Missed first X1 receiver")
            if reserved:
                audit.quiet()
                _require(p.byte(W+10) == 2 and p.word(W+32) == 0xBE7D and (p.byte(B+39) & 127) == 24,
                         "Unexpected first contact with the wave alone")
                continue
            yield audit.finish(p, stage=stage, request=[selected, charge], visit=1, before=24)


def _x2(image, audit):
    from test_x2_slidame_exit import BODY, encounter, markers, visit
    from test_x2_bank08_charge_switch import PLAYER, arm

    base = encounter(image, markers(image)[0])
    for t in range(22):
        visit(base, t+51)
    control = arm(image, 0)
    _require((base.word(BODY+5), base.word(BODY+8), base.byte(BODY+39)) == (6528, 632, 1),
             "Unexpected Slidame admission")
    for charge in (0, 2, 4):
        p = deepcopy(base)
        for i in (0, 1, 17, 30, 39, 43, 51, 55, 103, 105, 32, 33, 92, 93, 95, 96):
            p.put(PLAYER+i, control.byte(PLAYER+i))
        p.put(PLAYER+5, 6512, 2)
        p.put(PLAYER+8, 633, 2)
        p.put(PLAYER+89, charge)
        for age in (1, 2):
            for addr in (0xE9, 0xEA, 0x9D3, 0xA4, 0xA5, 0xA6, 0xA7, 0x1F38):
                p.put(addr, 0)
            p.put(0x09CC, 72+age)
            if age == 1:
                p.d = PLAYER
                p.run(0x08B711, limit=5000)
                _require(0x08B737 in p.trace, "No X2 admission")
            audit.begin()
            p.run(0x00CEAB, stop=(0x00CEF1,), limit=40000)
            _require(p.pc == 0x00CEF1 and 0x00D0A0 in p.trace and 0x00D1C1 in p.trace,
                     "Missing X2 weapon or enemy pass")
            if age == 1 and charge == 4:
                audit.quiet()
                _require(p.byte(BODY+39) == 1 and not p.word(0x10F8), "Premature X2 contact")
                continue
            yield audit.finish(p, stage=0, request=[0, charge], visit=age, before=1)
            break


def _x3(image, audit):
    from test_x3_boss_defeat import BODY, CASES, prepare
    from test_x3_saber_motion import inputs

    for actor in range(0x52, 0x5A):
        base = prepare(image, actor, hp=32)
        for charge in (0, 0x044F):
            p = deepcopy(base)
            # prepare() supplies a pellet. Erase it completely before issuing real player commands.
            for address in range(0x10D8, 0x1118):
                p.put(address, 0)
            for address, value in ((0x09F6, 64), (0x0A41, 64), (0x0A3F, 3), (0x0A03, 4),
                                   (0x1FD2, 16), (0x09DB, 2), (0x7EFFC2, 0x20)):
                p.put(address, value)
            p.put(0x09DD, p.word(BODY+5)-25, 2)
            p.put(0x09E0, p.word(BODY+8)+6, 2)
            p.put(0x7EFFC0, 0x8040, 2)
            p.put(0x0A2F, charge, 2)
            for age in (1, 2):
                inputs(p, age, 0 if charge else 0x4000)
                audit.begin()
                p.run(0x009C40, stop=(0x009C54,), limit=22500)
                _require(p.pc == 0x009C54 and CASES[actor][1] in p.trace, "Missing X3 body pass")
                if age == 1 and charge:
                    audit.quiet()
                    _require(p.byte(BODY+39) == 32 and not p.word(0x10F8), "Premature X3 contact")
                    continue
                yield audit.finish(p, stage=CASES[actor][0], request=[0, charge], visit=age, before=32)
                break


def replay(image, spec):
    with Origins(image, spec).watch() as audit:
        return list({"X1": _x1, "X2": _x2, "X3": _x3}[spec.game](image, audit))


def _paths(game):
    """Scenario contracts independent of last-write attribution and table contents."""
    if game == "X1":
        from test_x1_boss_victory import CASES
        columns = (0, 1, 29, 13, 14, 22, 23)
        boxes = (0xBE1D, 0xBE21, 0xC052, 0xBF68, 0xBF6C, 0xC01C, 0xC020)
        for stage, row in enumerate((12, 6, 11, 8, 7, 10, 13, 9), 1):
            for request, col, box in zip(X1_REQUESTS, columns, boxes, strict=True):
                pc = 0x81952C if request[0] else 0x819D54 if col == 29 else 0x8194BC
                yield stage, CASES[stage][1], request, 1, row, col, X1_STORES[stage-1], pc, box
    elif game == "X2":
        for i, box in enumerate((0xB5DA, 0xB5DE, 0xB688)):
            yield 0, 4, (0, 2*i), (1, 1, 2)[i], 3, (0, 1, 3)[i], 0x01AE4B, 0x08B86A, box
    else:
        from test_x3_boss_defeat import CASES
        for actor, row in enumerate((19, 18, 23, 24, 25, 21, 22, 20), 0x52):
            stage = CASES[actor][0]
            yield stage, actor, (0, 0), 1, row, 0, 0x02E18C, 0x04A50A, 0xB7FB
            last = 0x13DF02 if actor == 0x56 else 0x02E18C
            yield stage, actor, (0, 0x044F), 2, 13 if actor == 0x56 else row, 1, last, 0x04A50A, 0xB7FF


def validate_witnesses(image, spec, witnesses):
    starts = layout(image, spec)
    expected = list(_paths(spec.game))
    _require(len(witnesses) == len(expected), "Missing or repeated actor witness")
    for row, path in zip(witnesses, expected, strict=True):
        stage, actor, request, visit, receiver, col, body, shot, box = path
        slot = spec.weapon + (64 if shot == 0x819D54 else 0)
        cell = cell_address(spec, starts, receiver, col)
        response = asm.read(image, cell, 1)[0]
        guard = body == 0x13DF02
        hp = {"X1": 24, "X2": 1, "X3": 32}[spec.game]
        _require(response == 0x80 if guard else 0 < response < 128, "Unexpected actor response")
        after = receiver if spec.game != "X3" or guard else 1
        remaining = hp if guard else 128 + max(0, hp - response)
        phase = 4 if guard else 6 if hp <= response else 8
        _require(row == dict(stage=_hex(stage), actor=_hex(actor), request=list(request), visit=visit,
                             bodyStore=_hex(body, 6), shotStore=_hex(shot, 6), row=_hex(receiver),
                             column=_hex(col), pointer=_hex(spec.base+2*receiver, 6), response=_hex(cell, 6),
                             value=_hex(response), subtract=not guard, hpBefore=hp, hpAfter=remaining,
                             receiverAfter=_hex(after), slot=_hex(slot, 4), weaponPhase=_hex(phase),
                             hitbox=_hex(box, 4)), "Actor witness disagrees with producer or cell")


def _spans(image, spec, rows, cells):
    """Restrict each stride to the union of actual indexed loads at one PC."""
    code = _readers(image, spec)
    result = []
    for pc, starts, width, kind in ((spec.offset_load, {spec.base+2*i for i in rows}, 2, "damageDirectory"),
                                    (spec.byte_load, cells, 1, "damageResponse")):
        blocks = []
        for first in sorted(starts):
            if not blocks or first != blocks[-1][-1]+width:
                blocks.append([])
            blocks[-1].append(first)
        for block in blocks:
            first = block[0]
            table = dict(at=_hex(spec.base, 6), use=_hex(pc, 6), firstIndex=first-spec.base,
                         count=len(block), stride=width)
            bus, readers, receipt = asm.table_footprint(image, table, code)
            _require(bus == first and readers == [(pc, width)] and receipt["length"] == width*len(block),
                     "Unexpected indexed range")
            result.append(dict(receipt, fileOffset=_hex(asm.offset(bus), 6), kind=kind,
                               uses=[_hex(pc, 6)]))
    return result


def offsets(ranges):
    result = set()
    for span in ranges:
        start = int(span["fileOffset"], 16)
        current = set(range(start, start+span["length"]))
        _require(result.isdisjoint(current), "A physical byte was counted twice")
        result.update(current)
    return result


def hashes(game):
    files = {"annotated_routines", "native_dispatch", "native_probe", "native_layouts", "native_placements"}
    files.update({
        "X1": ("test_x1_boss_victory", "test_x1_bank81_effects", "test_x1_bank82_successors",
               "test_x1_bank83_weapons"),
        "X2": ("test_x2_slidame_exit", "test_x2_slidame_pressure", "test_x2_bank08_charge_switch",
               "test_x2_bank02_actors", "test_x2_bank01_pickups"),
        "X3": ("test_x3_boss_defeat", "test_x3_saber_motion", "test_x3_bank01_pickups"),
    }[game])
    sources = [Path(find_spec(name).origin) for name in sorted(files)] + [Path(__file__)]
    return {source.name: asm.source_sha256(source) for source in sources}


def report(image, spec, witnesses):
    validate_witnesses(image, spec, witnesses)
    starts = layout(image, spec)
    simulated = matrix(image, spec)
    entries = {(int(w["row"], 16), int(w["column"], 16)): i for i, w in enumerate(witnesses)}
    _require(len(entries) == len(witnesses), "Expected distinct actor / weapon pairs")
    rows = {row for row, _ in entries}
    cells = {cell_address(spec, starts, *pair) for pair in entries}
    spans = _spans(image, spec, rows, cells)
    controlled = {cell_address(spec, starts, i, j) for i in range(spec.rows) for j in range(spec.columns)}
    full = _spans(image, spec, range(spec.rows), controlled)
    touched, forced = offsets(spans), offsets(full)
    _require(touched <= forced and len(forced) == 2*spec.rows + len(controlled), "Physical count mismatch")
    detail = StringIO()
    writer = csv.writer(detail, lineterminator="\n")
    writer.writerow((*HEADERS, "actorWitness"))
    for line in simulated:
        key = int(line[0], 16), int(line[1], 16)
        writer.writerow((*line, entries.get(key, "")))
    aliases = {}
    for i, bus in enumerate(starts):
        aliases.setdefault(_hex(bus, 6), []).append(_hex(i))
    gap = spec.base + 2*spec.rows
    metadata = dict(game=spec.game, romSha1=asm.REVISIONS[spec.game], hashes=hashes(spec.game),
                    reader=spec.note, db=_hex(spec.bank), directory=_hex(spec.base, 6),
                    directoryPC=_hex(spec.offset_load, 6), responsePC=_hex(spec.byte_load, 6),
                    subtractPC=_hex(spec.subtract, 6), rowsByAddress=aliases,
                    distinctBytes=len(touched), ranges=spans, witnesses=witnesses,
                    controls=dict(entry=_hex(spec.entry, 6), stopBefore=_hex(spec.finish, 6),
                                  rows=spec.rows, columns=spec.columns, cases=len(simulated),
                                  forcedOnly=len(simulated)-len(witnesses),
                                  routes=dict(sorted(Counter(line[4] for line in simulated).items())),
                                  extraReads=sum(bool(line[-2]) for line in simulated),
                                  unreferenced=dict(first=_hex(gap, 6), length=spec.first-gap)
                                  if spec.first != gap else None,
                                  distinctBytes=len(forced), controlOnlyBytes=len(forced - touched),
                                  syntheticRanges=full))
    return metadata, detail.getvalue()


def recorded(spec):
    previous = json.loads((DEST / f"{spec.game.lower()}.json").read_text(encoding="utf-8"))
    _require(previous["hashes"] == hashes(spec.game), "Witness inputs changed. Replay before accepting.")
    return previous["witnesses"]


def documents(results):
    files = {}
    lines = [
        "# Damage table reads after a weapon reaches a receiver", "",
        "Each USA cartridge has two observed lookup instructions and a second read on numeric hits. "
        "The six files here separate controlled actor encounters from deliberately selected table indices. "
        "Only the JSON `ranges` come from the actor encounters. The control sweep alone does not "
        "demonstrate that an attack reaches an enemy in a stage.", "",
        "| Game | Directory | Headerless offset | Matrix | Actor pairs | Actor bytes | Forced pairs only | "
        "Bytes in entire sweep | Bytes only in sweep |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, (data, detail) in results.items():
        name, spec, c = game.lower(), PROFILES[game], data["controls"]
        files[f"{name}.json"] = json.dumps(data, indent=2)+"\n"
        files[f"{name}.csv"] = detail
        lines.append(f"| [{game}]({name}.json) | `{asm.label(spec.base)}` | `${asm.offset(spec.base):06X}` | "
                     f"[{spec.rows} × {spec.columns}]({name}.csv) | {len(data['witnesses'])} | "
                     f"{data['distinctBytes']} | {c['forcedOnly']} | {c['distinctBytes']} | {c['controlOnlyBytes']} |")
    lines.extend([
        "", "## Traced stores and accepted hits", "",
        "Each witness links the last observed CPU stores of D+$28 and X+$0A to the two word loads. "
        "Both selector bytes are masked with $00FF. The observation follows the physical WRAM byte, "
        "including mirrors and writes crossing it. Any subsequent fixture assignment, even the same value, "
        "invalidates the origin. The probe checks the actor, weapon slot, widths, DBR, read addresses and "
        "values of the directory word and response byte. It checks the subtraction separately. "
        "The recorded receiver after the hit can differ from the row used for lookup.", "",
        "The visit count starts on the weapon admission pass. Health is the raw byte including bit 7. "
        "These setups fix selected initial conditions and skip parts of a full frame. They do not replay "
        "controller input from reset or measure the display.", "",
        "### X1", "",
        "Run each original stage 01–08 entrance up to its first weapon check using "
        "`test_x1_boss_victory._opening`. Aim from 16 pixels left and three below the measured hitbox "
        "center. Supply standing pose, right facing, health 24 for the receiver, one available shot, "
        "and $DC00 energy for a selected special. Submit the decimal request pair [+33h, +59h] "
        "to $81:93A8 without simulating the charge buildup. Run both weapon and trail passes and the "
        "actor update including the real overlap check. Stage 05 starts at its room event, the others "
        "use an admitted body at the original placement. The clocks follow the entrance test.", "",
        "| Stage | Actor | Row | Store | ID 00 | 01 | 1D | 0D | 0E | 16 | 17 |",
        "| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ])
    data = results["X1"][0]["witnesses"]
    for i in range(0, len(data), 7):
        w = data[i]
        values = " | ".join(str(int(r["value"], 16)) for r in data[i:i+7])
        lines.append(f"| {w['stage']} | {w['actor']} | {w['row']} | {asm.label(int(w['bodyStore'], 16))} | "
                     f"{values} |")
    lines.extend([
        "", "The seven columns correspond to the ordinary and intermediate Buster, the upgraded "
        "[muzzle](../native-code/x1/x1-pool-f6a5-1d.md), ordinary Boomerang Cutter and Shotgun Ice, "
        "then the charged forms of those two weapons. Power four with selection zero leaves wave ID $02 "
        "in $1228, but the damage read comes from the additional ID $1D in $1268 written at $81:9D54. "
        "As a negative control, reserve the other seven slots only during admission and release them "
        "before the weapon pass. All eight actors then see no lookup on that visit, despite the live "
        "wave descriptor $BE7D. No conclusion about later wave contacts follows from this check.", "",
        "### X2", "",
        "Use the first Slidame marker in stage 00, variant zero. Replay 22 visits of "
        "`test_x2_slidame_exit` with initial clock 51 and the original map. Body $0D18 has one HP, "
        "position (6528,632) and row 03 from $01:AE4B. Supply rightward player pose at (6512,633) "
        "and a selection and charge pair to $08:B711. The store at $08:B86A precedes activation. "
        "Execute $00:CEAB through the enemy pass, stopping before $00:CEF1. IDs 00 and 01 read "
        "$06:F4C8 and $06:F4C9 for 3 and 5 respectively at (6528,630). The power-four ID 03 has no "
        "descriptor on visit one. It reads $06:F4CB for 8 on visit two. All three tests leave the "
        "body at $80 and the weapon in phase 6. X2BusterProfile in `XSharp/Engine/Players/BusterProfile.cs` "
        "also has 3, 5 and 8 as outgoing values. This one receiver cannot establish a universal rule.", "",
        "### X3", "",
        "Use the eight marker positions and controlled combat state in `test_x3_boss_defeat.prepare`. "
        "This includes a supplied body descriptor and 32 HP, with the original $02:E15C header routine "
        "setting +$28 at $02:E18C. Erase the prepared weapon slot. Position X at body (−25,+6), facing "
        "right. Submit Y or release a supplied charge word $044F at $0A2F. Run the player pass "
        "$00:9C40 up to $00:9C54 including weapon and actor passes. In these requests the first item is "
        "the selection, the second the decimal charge word. $04:A50A writes column zero or one. "
        "The ordinary pellet takes one HP on visit one. The second setup starts with no active hitbox "
        "and resolves on visit two. Seven receivers take one HP then. Their post-hit row 01 cannot "
        "be used to recover the preceding response.", "",
        "Neon Tiger instead writes $0D at $13:DF02 before that later contact. The lookup reads "
        "$06:E668 = $80, preserves 32 HP and selects weapon phase four. The controlled row $19, "
        "column 01 uses $06:E856 = $01. `NeonTigerControl.Idle` selects $0D under guard and "
        "`NeonTigerContact.Response` distinguishes these two rows. The matching branches leave "
        "open the timing of player input, projectile admission and actor scheduling in the engine.", "",
        "## Lookup instructions and boundaries", "",
        "| Game | Entry | Relative word | Response | Numeric reread | Handler table | Stop before |",
        "| --- | --- | --- | --- | --- | --- | --- |",
    ])
    for g, spec in PROFILES.items():
        targets = (spec.entry, spec.offset_load, spec.byte_load, spec.subtract, spec.handler_table, spec.finish)
        lines.append(f"| [{g}](../native-code/{g.lower()}/{spec.note}.md) | " +
                     " | ".join(f"`{asm.label(bus)}`" for bus in targets) + " |")
    lines.extend([
        "", "M8, X16 on entry. D is the actor, X the weapon. DBR is $86 in X1 and $06 in X2 and X3. "
        "REP $20 precedes the two selector loads. The actor row times two indexes a little-endian "
        "displacement from the directory itself. Adding the unsigned weapon byte yields Y for the "
        "response load after SEP $20. The numeric route rereads the same address with SEC and SBC. "
        "The negative bit instead selects a handler via the low seven bits as a byte offset. "
        "The stop is a merge inside the routine, before subsequent feedback logic, with restored "
        "X, M8 and X16. JSL requests to the command interface are counted in the sweep only. "
        "Other systems and devices are outside the comparison.", "",
        "The sweep supplies raw receiver HP 32, weapon phase 2, substate bytes $55 and $A3, "
        "and high-byte sentinels $AD and $CB on the two input words. It enters after filter and "
        "overlap tests. These inputs deliberately include skipped columns and implausible pairings. "
        "In particular X3 IDs $0C and $15 can end a scan before the table is reached. "
        "See `test_x3_victoroid_drop` for those gates and `test_x3_sigma_hits` for other receivers.", "",
        "| Game | Positive survivor | Zero | Depletion | Reflect | Link | Extra reads |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ])
    for g, (data, _) in results.items():
        cfg = data["controls"]
        counts = [cfg["routes"].get(route, 0) for route in ("damage", "zero", "deplete", "reflect", "link")]
        lines.append(f"| {g} | " + " | ".join(map(str, [*counts, cfg["extraReads"]])) + " |")
    lines.extend([
        "", "Numeric subtraction starts from the low seven HP bits. A positive remainder selects "
        "weapon phase 8 and clears +2 and +3 even for a zero response. Zero also clears the primary "
        "result. A zero or negative remainder selects phase 6, leaves +2 and +3 in place and sets "
        "result $FF. Both branches finish with LDA #$80 and TSB +$27. N remains set and Z is set "
        "because the previous HP byte had bit 7 clear. Response $80 leaves HP alone and sets secondary "
        "result one. Phase four records a reflection request, without asserting future motion.", "",
        "X3 responses $82, $84 and $86 are five controlled column-08 cases. All dispatch to "
        "$04:D00E and form a bidirectional link. For surviving numeric column 04, $04:CF7E reads "
        "column 05 into actor +$33. This additional read is already in the cell set. "
        "No extra bytes are counted. See also the [Saber wave](../native-code/x3/x3-pool-f7a8-04.md) "
        "and [Blady](../native-code/x3/x3-actor-blady.md) studies.", "",
        "## Physical byte accounting", "",
        "The [weapon dispatch directories](../native-dispatch/README.md) bound the column counts. "
        "The row counts are explicit reviewed hypotheses. X1 includes row $13 from "
        "`test_x1_sigma_handoff` and X2 includes [Violen row $1F](../native-code/x2/x2-shared-29ae6d.md). "
        "In X3 the first response row starts immediately after 35 words. These limits do not assert "
        "that every row has a stage caller. The generator verifies every stored displacement and "
        "rejects a changed cartridge, directory, alias pattern, width or extent.", "",
        "- X1 rows 01 and 02 alias. The 19 distinct rows occupy $86:EF7D..F1B6. The 30 bytes "
        "$86:EF5F..EF7C lack a pointer in this set and receive no credit.",
        "- X2 rows 03, 04, 11, 12 and 13 alias. The 28 distinct bases cover $06:F40A..F830. "
        "Row 0B column 25 and row 0C column 00 both read $06:F5D1 = $80. The union counts that "
        "byte once. [Vehicle release](../native-code/x2/x2-pool-f90d-25.md) can create ID $25. "
        "No joint reachability of ID $25 and row 0B is assumed. $06:F3E4..F409 remains uncredited.",
        "- X3 has 35 distinct bases, $06:E4EB..EA1C. No additional word beginning at $06:E4EB "
        "is inferred from the data there.", "",
        "Each JSON `ranges` list contains only the verified actor selector words and response bytes. "
        "The separate `controls.syntheticRanges` list covers the whole forced sweep, including overlap "
        "with the actor paths. Counts are unions of headerless file offsets within each image. "
        "They cannot be added to other reports without a fresh union.", "",
        "CSV row, column, address, value and handler are hexadecimal. Other numeric outputs are decimal. "
        "Result and secondary are bytes $0004 and $0005. Slot field suffixes are hexadecimal offsets. "
        "The last field indexes the JSON witness array from zero if both selectors were independently "
        "seen in an actor replay. The CSV result always describes the forced HP-32 run, even on those rows.", "",
        "## Reproduction", "",
        "Set the three XSHARP_TEST_ROM_X1, XSHARP_TEST_ROM_X2 and XSHARP_TEST_ROM_X3 paths privately. "
        "The default reruns all forced cases and checks the existing witness contracts and input hashes. "
        "Use --replay for fresh actor observations, or --write to replay and publish the seven files.", "",
        "~~~sh",
        "python -B tools/parity/native_damage_rows.py",
        "python -B tools/parity/native_damage_rows.py --replay",
        "python -B -m unittest discover -s tools/parity -p test_native_damage_rows.py",
        "~~~", "",
    ])
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="Rebuild actor evidence from the original routines")
    parser.add_argument("--write", action="store_true", help="Replay and replace the seven generated files")
    args = parser.parse_args()
    results = {}
    for game, spec in PROFILES.items():
        image = asm.load_game(game)
        witnesses = replay(image, spec) if args.replay or args.write else recorded(spec)
        results[game] = report(image, spec, witnesses)
    asm.verify(documents(results), DEST, args.write)
    print("Verified 75 actor pairs and 3,146 controlled response trials.")


if __name__ == "__main__":
    main()
