"""Bounded native-mode 65C816 subroutine probes for offline regression tests.

Feed a reviewed entry and explicit setup to Probe.run. Trace addresses and
bus writes in a private scratch map. There is no console, scheduler, interrupt,
device, cycle or media simulation. Hook calls only for stated dependencies.
Uninitialised WRAM data is zero. Device reads require a fixture. Code fetches use
the *executed* M and X widths and require ROM or explicitly populated WRAM bytes.
"""
import annotated_routines as asm

C, Z, I, D, X, M, V, N = (1 << bit for bit in range(8))
_BRANCH = {"BCS": (C, True), "BCC": (C, False), "BEQ": (Z, True), "BNE": (Z, False),
           "BVS": (V, True), "BVC": (V, False), "BMI": (N, True), "BPL": (N, False)}
_FLAGS = {"CLC": C, "SEC": C, "CLV": V, "CLI": I, "SEI": I, "CLD": D, "SED": D}


class Probe:
    """For short, explicitly bounded tests. A includes B even in byte mode."""

    def __init__(self, image, *, db, d=0, m=8, ix=8, a=0, x=0, y=0, p=0, s=0x1FF):
        if m not in (8, 16) or ix not in (8, 16):
            raise ValueError("M and X are widths in bits")
        if not all(0 <= n <= 0xFFFF for n in (a, x, y, d, s)) or not 0 <= db <= 255 or not 0 <= p <= 255:
            raise ValueError("Invalid register")
        self.image = image
        self.a, self.x, self.y = a, x, y
        self.d, self.db, self.s = d, db, s
        self._status(p & ~(X | M) | (X if ix == 8 else 0) | (M if m == 8 else 0))
        self._ram = {}
        self._ports = {}
        self.trace, self.writes = [], []
        self.ram_code = {}
        self.executed, self.branch_results = {}, {}
        self._cached_image = None
        self._instructions = {}
        self.pc = None

    @property
    def m(self):
        return 8 if self.p & M else 16

    @property
    def ix(self):
        return 8 if self.p & X else 16

    def _status(self, p):
        self.p = p
        if p & X:
            self.x &= 255
            self.y &= 255

    def _flag(self, flag, on):
        self.p = self.p | flag if on else self.p & ~flag

    def _nz(self, value, bits):
        value &= (1 << bits) - 1
        self._flag(N, value & (1 << (bits - 1)))
        self._flag(Z, not value)
        return value

    def _reg(self, name, value, bits):
        value = self._nz(value, bits)
        if name == "a" and bits == 8:
            value |= self.a & 0xFF00
        setattr(self, name, value)

    @staticmethod
    def _address(addr):
        """Return an internal WRAM or port key. Keep original addresses in the log."""
        if not 0 <= addr <= 0xFFFFFF:
            raise ValueError(f"Invalid bus address {addr:X}")
        bank, pos = addr >> 16, addr & 0xFFFF
        if bank in (0x7E, 0x7F):
            return addr
        if bank & 0x7F < 0x40 and pos < 0x8000:
            return 0x7E0000 | pos if pos < 0x2000 else pos
        if pos >= 0x8000:
            return None
        raise ValueError(f"Unmapped probe address {asm.label(addr)}")

    def byte(self, addr):
        key = self._address(addr)
        if key is None:
            return asm.read(self.image, addr, 1)[0]
        if key >= 0x7E0000:
            return self._ram.get(key, 0)
        if key not in self._ports:
            raise ValueError(f"Unmodelled device read at {asm.label(addr)}")
        return self._ports[key]

    def word(self, addr):
        return self.byte(addr) | self.byte((addr + 1) & 0xFFFFFF) << 8

    def put(self, addr, value, size=1):
        """Seed a fixture. ROM storage is always read-only."""
        if size not in (1, 2, 3):
            raise ValueError("Expected a byte, word or long pointer")
        for shift in range(size):
            key = self._address(addr + shift)
            if key is None:
                raise ValueError(f"Write to ROM at {asm.label(addr + shift)}")
            memory = self._ram if key >= 0x7E0000 else self._ports
            memory[key] = value >> (shift * 8) & 255

    def _write(self, addr, value, bits):
        # Only WRAM is persistent. Port writes are observable requests, never
        # implicitly fed back as status values by a later read.
        for i in range(bits // 8):
            dest = (addr + i) & 0xFFFFFF
            key = self._address(dest)
            if key is None:
                raise ValueError(f"Write to ROM at {asm.label(dest)}")
            byte = value >> (8 * i) & 255
            self.writes.append((dest, byte))
            if key >= 0x7E0000:
                self._ram[key] = byte

    def _push(self, value, bits):
        for shift in reversed(range(0, bits, 8)):
            self._write(self.s, value >> shift, 8)
            self.s = (self.s - 1) & 0xFFFF

    def _pull(self, bits):
        value = 0
        for shift in range(0, bits, 8):
            self.s = (self.s + 1) & 0xFFFF
            value |= self.byte(self.s) << shift
        return value

    def _pointer(self, base, long=False):
        lo = self.byte(base) | self.byte((base + 1) & 0xFFFF) << 8
        return lo | self.byte((base + 2) & 0xFFFF) << 16 if long else lo

    def _effective(self, mode, arg):
        if mode in ("d", "dx", "dy", "s"):
            base = self.s if mode == "s" else self.d
            index = self.x if mode == "dx" else self.y if mode == "dy" else 0
            return (base + arg + index) & 0xFFFF
        if mode in ("il", "ily", "iy", "di", "ix", "sy"):
            base = self.s if mode == "sy" else self.d
            ptr = (base + arg + (self.x if mode == "ix" else 0)) & 0xFFFF
            if mode in ("il", "ily"):
                return (self._pointer(ptr, long=True) + (self.y if mode == "ily" else 0)) & 0xFFFFFF
            arg = self._pointer(ptr)
            mode = "wy" if mode in ("iy", "sy") else "w"
        if mode in ("w", "wx", "wy", "l", "lx"):
            base = 0 if mode.startswith("l") else self.db << 16
            index = self.x if mode.endswith("x") else self.y if mode == "wy" else 0
            return (base + arg + index) & 0xFFFFFF
        raise ValueError(f"Unsupported addressing mode {mode}")

    def _target(self, mode, arg, bank):
        if mode == "w":
            return bank | arg
        if mode == "l":
            return arg
        if mode == "J":
            ptr = (arg + self.x) & 0xFFFF
            return bank | self.byte(bank | ptr) | self.byte(bank | ((ptr + 1) & 0xFFFF)) << 8
        if mode == "I":
            return bank | self._pointer(arg)
        if mode == "K":
            return self._pointer(arg, long=True)
        raise ValueError(f"Unsupported jump mode {mode}")

    @classmethod
    def _wram_code(cls, memory, pc, size):
        if (pc & 0xFFFF) + size > 0x10000:
            raise ValueError(f"Instruction crosses a bank at {asm.label(pc)}")
        try:
            return bytes(memory[cls._address(pc + i)] for i in range(size))
        except KeyError as ex:
            raise ValueError(f"Uninitialised instruction byte at {asm.label(ex.args[0])}") from ex

    def _call_stack(self):
        """Keep one strict return stack unless a test interleaves CPU contexts."""
        return []

    def run(self, start, *, stop=(), hooks=None, limit=1000):
        """Stop before a named boundary or at the outer RTS/RTL, without popping it.

        Each hook is a stand-in for a JSR/JSL target. It receives this probe
        before the call and is responsible for all simulated register effects.
        Returning without a hook follows the real stack for nested calls.
        """
        hooks = hooks or {}
        self.pc = start
        self.trace.clear()
        self.writes.clear()
        self.ram_code.clear()
        self.executed.clear()
        self.branch_results.clear()
        image = self.image
        cacheable = type(image) is bytes
        if self._cached_image is not image or not cacheable:
            self._instructions.clear()
            self._cached_image = image if cacheable else None
        instructions = self._instructions
        calls = self._call_stack()
        initial_s = self.s
        while self.pc not in stop:
            if len(self.trace) >= limit:
                raise ValueError(f"Instruction limit reached at {asm.label(self.pc)}")
            pc = self.pc
            key = pc, self.p & (M | X)
            # A hit can only come from an immutable ROM address with
            # these operand widths. WRAM is read again on every visit.
            op = instructions.get(key)
            if op is None:
                in_ram = pc >> 16 in (0x7E, 0x7F) or (pc >> 16 & 0x7F < 0x40 and pc & 0xFFFF < 0x2000)
                if in_ram:
                    item = asm.decode(self._ram, pc, self.m, self.ix, reader=self._wram_code)
                    # Preserve ambiguous visits for the code coverage checks.
                    if self.ram_code.setdefault(pc, item.raw) != item.raw:
                        self.ram_code[pc] = None
                else:
                    item = asm.decode(image, pc, self.m, self.ix)
                name = item.mnemonic
                mode = asm.OPCODES[item.raw[0]][1]
                arg = int.from_bytes(item.raw[1:], "little", signed=mode in ("r", "R"))
                bank = pc & 0xFF0000
                following = bank | ((pc + len(item.raw)) & 0xFFFF)
                if not in_ram and cacheable:
                    instructions[key] = item, name, mode, arg, bank, following
            else:
                item, name, mode, arg, bank, following = op
            self.executed[key] = item
            self.trace.append(pc)
            self.pc = following
            if name in ("RTL", "RTS"):
                if not calls:
                    self.pc = pc
                    if self.s != initial_s:
                        raise ValueError(f"Unbalanced stack at {asm.label(pc)}")
                    break
                expected, saved_s = calls.pop()
                if name != expected or self.s != saved_s:
                    raise ValueError(f"Unmatched {name} or stack at {asm.label(pc)}")
                dest = (self._pull(16) + 1) & 0xFFFF
                self.pc = (self._pull(8) << 16 if name == "RTL" else bank) | dest
            elif name in ("JMP", "JML", "JSR", "JSL"):
                target = self._target(mode, arg, bank)
                if name in ("JSR", "JSL"):
                    if target in hooks:
                        hooks[target](self)
                        if self.image is not image:
                            raise ValueError("Cannot change probe image during a call")
                        continue
                    if name == "JSL":
                        self._push(bank >> 16, 8)
                    self._push((self.pc - 1) & 0xFFFF, 16)
                    calls.append(("RTL" if name == "JSL" else "RTS", self.s))
                self.pc = target
            elif mode in ("r", "R"):
                dest = (self.pc + arg) & 0xFFFF
                if name == "PER":
                    self._push(dest, 16)
                elif name in ("BRA", "BRL"):
                    self.pc = bank | dest
                else:
                    flag, wanted = _BRANCH[name]
                    taken = bool(self.p & flag) == wanted
                    # Track the actual condition even when the displacement is zero.
                    self.branch_results[pc] = self.branch_results.get(pc, 0) | (2 if taken else 1)
                    if taken:
                        self.pc = bank | dest
            elif name in ("MVN", "MVP"):
                self.db = arg & 255
                self._write(self.db << 16 | self.y, self.byte((arg >> 8) << 16 | self.x), 8)
                step = 1 if name == "MVN" else -1
                self.x = (self.x + step) & ((1 << self.ix) - 1)
                self.y = (self.y + step) & ((1 << self.ix) - 1)
                self.a = (self.a - 1) & 0xFFFF
                if self.a != 0xFFFF:
                    self.pc = pc
            elif name in ("REP", "SEP"):
                self._status(self.p | arg if name == "SEP" else self.p & ~arg)
            elif name in _FLAGS:
                self._flag(_FLAGS[name], name.startswith("S"))
            elif name == "PEA":
                self._push(arg, 16)
            elif name == "PEI":
                self._push(self._pointer((self.d + arg) & 0xFFFF), 16)
            elif name.startswith(("PH", "PL")):
                reg = {"B": "db", "K": "pc"}.get(name[2], name[2].lower())
                bits = {"a": self.m, "x": self.ix, "y": self.ix, "d": 16}.get(reg, 8)
                if name.startswith("PH"):
                    self._push(bank >> 16 if reg == "pc" else getattr(self, reg), bits)
                elif reg == "p":
                    self._status(self._pull(8))
                else:
                    self._reg(reg, self._pull(bits), bits)
            elif name == "XBA":
                self.a = (self.a & 255) << 8 | self._nz(self.a >> 8, 8)
            elif name in ("INX", "INY", "DEX", "DEY"):
                reg = name[2].lower()
                self._reg(reg, getattr(self, reg) + (1 if name.startswith("I") else -1), self.ix)
            elif name in ("TAX", "TAY", "TXA", "TYA", "TXY", "TYX", "TSX", "TXS",
                          "TDC", "TCD", "TSC", "TCS"):
                src, dst = name[1:].lower().replace("c", "a")
                if dst == "s":
                    self.s = getattr(self, src)
                else:
                    bits = 16 if "C" in name else self.m if dst == "a" else self.ix
                    self._reg(dst, getattr(self, src), bits)
            elif name != "NOP":
                self._data(name, mode, arg, pc)
        return self

    def _data(self, name, mode, arg, pc):
        if mode in ("i", "b"):
            raise ValueError(f"Unsupported {name} at {asm.label(pc)}")
        bits = self.ix if name in ("LDX", "LDY", "STX", "STY", "CPX", "CPY") else self.m
        mask = (1 << bits) - 1
        acc = self.a & mask
        if mode in ("m", "x"):
            value = arg
        elif mode == "a":
            value = acc
        else:
            addr = self._effective(mode, arg)
            if name in ("STZ", "STA", "STX", "STY"):
                self._write(addr, 0 if name == "STZ" else getattr(self, name[2].lower()), bits)
                return
            value = self.word(addr) if bits == 16 else self.byte(addr)
        if name in ("LDA", "LDX", "LDY"):
            self._reg(name[2].lower(), value, bits)
        elif name in ("AND", "EOR", "ORA"):
            result = {"AND": acc & value, "EOR": acc ^ value, "ORA": acc | value}
            self._reg("a", result[name], bits)
        elif name in ("CMP", "CPX", "CPY"):
            left = acc if name == "CMP" else getattr(self, name[2].lower())
            self._flag(C, left >= value)
            self._nz(left - value, bits)
        elif name in ("ADC", "SBC"):
            if self.p & D:
                raise ValueError(f"Decimal arithmetic at {asm.label(pc)} is outside the probe")
            operand = value if name == "ADC" else value ^ mask
            result = acc + operand + (self.p & C)
            self._flag(C, result > mask)
            self._flag(V, (result ^ acc) & (result ^ operand) & (1 << (bits - 1)))
            self._reg("a", result, bits)
        elif name in ("BIT", "TSB", "TRB"):
            self._flag(Z, not (acc & value))
            if name != "BIT":
                self._write(addr, value | acc if name == "TSB" else value & ~acc, bits)
            elif mode != "m":
                self._flag(N, value & (1 << (bits - 1)))
                self._flag(V, value & (1 << (bits - 2)))
        elif name in ("INC", "DEC", "ASL", "ROL", "LSR", "ROR"):
            carry = self.p & C
            if name in ("ASL", "ROL"):
                self._flag(C, value & (1 << (bits - 1)))
                result = (value << 1) | (carry if name == "ROL" else 0)
            elif name in ("LSR", "ROR"):
                self._flag(C, value & 1)
                result = (value >> 1) | (carry << (bits - 1) if name == "ROR" else 0)
            else:
                result = value + (1 if name == "INC" else -1)
            if mode == "a":
                self._reg("a", result, bits)
            else:
                self._write(addr, self._nz(result, bits), bits)
        else:
            raise ValueError(f"Unsupported {name} at {asm.label(pc)}")
