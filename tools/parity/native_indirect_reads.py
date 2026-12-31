"""Verify a small directory of contiguous records through actual (dp),Y reads.

The record size and count are supplied by a review. Only the selected entry
runs. Every executed instruction must also appear in that review with its
observed widths. Directory words are accounted for separately as pointers.
"""
import annotated_routines as asm
from native_probe import Probe


def require(condition, message):
    if not condition:
        raise ValueError(message)


def indirect_footprint(image, row, instructions):
    """Replay every byte selector, requiring the same complete field order on each path."""
    via = row.get("throughPointers")
    require(isinstance(via, dict) and set(via) == {"entry", "table", "load", "store", "dp"} and
            set(row) == {"at", "count", "stride", "uses", "throughPointers", "meaning"},
            "Invalid pointer directory declaration")
    count, step, dp = row["count"], row["stride"], via["dp"]
    require(type(dp) is int and 0 <= dp < 0x2000 and type(count) is int and 1 <= count <= 128 and
            type(step) is int and 1 <= step <= 255, "Invalid pointer directory size or initial direct page")
    start, table = asm.address(row["at"]), asm.address(via["table"])
    bank = start >> 16
    require(table >> 16 == bank and (bank & 127) < 0x40, "Expected a common bank with a low WRAM mirror")
    asm.read(image, table, 2 * count)
    span = asm.receipt(image, start, count * step)
    require(table + 2 * count <= start or start + count * step <= table, "Directory overlaps source records")
    entry, load, store = (asm.address(via[k]) for k in ("entry", "load", "store"))
    sites = [asm.address(s) for s in asm.nonempty(row["uses"])]
    require(len(sites) == len(set(sites)) and all(k in instructions for k in (entry, load, store, *sites)),
            "Expected distinct indirect readers and a reviewed entry, load and store")
    load_op, store_op = instructions[load], instructions[store]
    require(load_op.mnemonic == "LDA" and asm.OPCODES[load_op.raw[0]][1] == "wy" and
            (load_op.m, load_op.x) == (16, 8) and int.from_bytes(load_op.raw[1:], "little") == table & 65535,
            "Expected a word pointer indexed by byte Y")
    slot = int.from_bytes(store_op.raw[1:], "little")
    require(store == load + len(load_op.raw) and store_op.mnemonic == "STA" and
            asm.OPCODES[store_op.raw[0]][1] == "w" and (store_op.m, store_op.x) == (16, 8) and
            slot < 255, "Expected a word store to a direct page zero pointer")

    class Record(Probe):
        def __init__(self, index):
            super().__init__(image, d=dp, db=bank, a=index)
            self.index = index
            self.target = start + step * index
            self.fields = []
            self.position = 0
            self.stored = False

        def _data(self, name, mode, arg, pc):
            if mode == "iy" and arg == slot:
                require(pc in sites, "Undeclared read through the directory pointer")
            if pc == load:
                require(not self.stored and self.db == bank and self.y == 2 * self.index and
                        self._effective(mode, arg) == table + self.y, "A different directory word was loaded")
            elif pc == store:
                require(len(self.trace) >= 2 and self.trace[-2] == load and self.d == 0 and self.db == bank and
                        self.a == self.target & 65535, "The loaded word did not reach the pointer slot")
                self.stored = True
            elif pc in sites:
                require(self.stored and (name, mode, arg, self.d, self.db, self.ix) ==
                        ("LDA", "iy", slot, 0, bank, 8), "Unexpected indirect addressing mode or bank")
                require(self.y == self.position and self.word(slot) == self.target & 65535 and
                        self._effective(mode, arg) == self.target + self.position,
                        "Record read repeated, skipped or redirected a byte")
                width = self.m // 8
                self.fields.append((pc, width))
                self.position += width
                require(self.position <= step, "Read beyond the end of a record")
            return super()._data(name, mode, arg, pc)

    layout = None
    for index in range(count):
        p = Record(index)
        p.run(entry, limit=2048)
        for op in p.executed.values():
            source = instructions.get(op.bus)
            require(source is not None and (op.raw, op.m, op.x) == (source.raw, source.m, source.x),
                    f"Unreviewed instruction or width at {asm.label(op.bus)}")
        require((p.d, p.db, p.m, p.ix) == (dp, bank, 8, 8) and p.trace.count(load) == p.trace.count(store) == 1,
                "Expected one directory read and restored registers")
        require(p.position == step and list(dict.fromkeys(pc for pc, _ in p.fields)) == sites,
                "Incomplete record or unexpected reader order")
        if layout is None:
            layout = p.fields
        require(p.fields == layout, "Different field layout in the same directory")
    return start, layout, span
