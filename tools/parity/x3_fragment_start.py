"""US X3 fragment setup at $02:FD23 and $02:FD2B, before the integration path."""
from base64 import b64encode


class FragmentStartTrace:
    BODIES = (0x02FD23, 0x02FD2B)

    def __init__(self):
        self.active = None
        self.calls = []

    @staticmethod
    def slot(p):
        return b64encode(bytes(p.byte(p.d+i) for i in range(32))).decode("ascii")

    def observe(self, trace, address):
        if self.calls is None:
            return
        p, i = trace.cpu, len(trace)
        if self.active:
            start, target, row = self.active
            if address != target:
                return
            self.active = None
            if trace[-1] != 0x02FD94 or p.d != row["Page"]:
                self.calls = None
                return
            row.update(After=self.slot(p), NextSeed=p.word(0x09D6))
            self.calls.append((start, i, row))
            return
        if address == 0x02FD2B and i and trace[-1] == 0x02FD26:
            return  # The checked entry falls through to the common setup.
        checked = address == 0x02FD23
        if p.byte(p.d+1) or checked and p.byte(0x1F5F) & 64:
            return
        if (not i or p.d not in range(0x1818, 0x1D18, 32) or p.db != 6 or p.p & 0x30 != 0x30 or
                p.byte(p.d+10) != (0x37 if checked else 0x2B)):
            self.calls = None
            return
        row = dict(Page=p.d, Checked=checked, Before=self.slot(p), Seed=p.word(0x09D6))
        if not p.byte(p.d+17) & 15:
            row["Palette"] = p.byte(0x7F8300+p.x)
        self.active = i, trace[-1]+4, row

    def project(self, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        total = sum(w["Pool"] == 5 and w["Entry"] in self.BODIES for w in result["Wrappers"]["Calls"])
        if total < len(self.calls):
            return None
        for start, stop, _ in self.calls:
            other -= sum(clocks[start:stop])
        return dict(Calls=[row for _, _, row in self.calls], Skipped=total-len(self.calls), Other=other)
