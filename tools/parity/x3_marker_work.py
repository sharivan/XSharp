"""X3 type-two side tests around the already priced lifetime window."""
from base64 import b64encode


class CameraMarkerTrace:
    ENTRY = (0x39BF8D, 0x03C473)
    RETURNS = (0x39BFA2, 0x03C488)

    def __init__(self):
        self.calls = []
        self.active = None

    @staticmethod
    def read(p, page):
        source = p.word(page + 12)
        return dict(Slot=b64encode(bytes(p.byte(page + i) for i in range(16))).decode("ascii"),
                    Link=p.byte(0x7E0000 + source) if source else 0,
                    Palette=p.byte(0x1F1A), Flags=p.word(0xA1))

    def observe(self, p, index, address):
        if self.calls is None:
            return
        page = p.d
        if address in self.ENTRY:
            if self.active or page not in range(0x1D18, 0x1E18, 16):
                self.calls = None
                return
            self.active = (index, address, page, p.byte(0x1FAE), p.byte(page + 10), p.byte(page + 11),
                           p.byte(page + 1), p.byte(page + 2), p.word(0x9DD), p.word(0x9E0), self.read(p, page))
        elif self.active:
            start, entry, owner, *fields = self.active
            if page != owner or address != self.RETURNS[self.ENTRY.index(entry)]:
                self.calls = None
                return
            self.calls.append((start, index + 1, page, *fields, self.read(p, page)))
            self.active = None

    def project(self, trace, windows, result, clocks, other):
        if (not self.calls or self.active or not result["Visits"] or
                "Wrappers" not in result or "Visibility" not in result):
            return None
        calls = []
        for start, end, page, stage, kind, param, phase, side, x, y, before, after in self.calls:
            if stage != 5 or kind not in (4, 0x15, 0x17) or kind == 4 and param != 0x10:
                continue
            if phase not in (0, 2) or side not in (0, 2) or not phase and side:
                continue
            if not any(a <= start and end <= b for a, b in windows):
                continue
            # A side change may start a separate graphics upload, background
            # program or a palette list. Only the last has a price here.
            crossing = any(pc in (0x03C4B0, 0x03C4BF, 0x39BFCE, 0x39BFE1) for pc in trace[start:end])
            if crossing and (kind != 0x17 or 0x00B67A not in trace[start:end]):
                continue
            inside = [(a, b, i) for i, (a, b, _) in enumerate(trace.visibility.calls) if start <= a < b <= end]
            if len(inside) != 1:
                continue
            a, b, index = inside[0]
            other -= sum(clocks[start:a]) + sum(clocks[b:end])
            calls.append(dict(Page=page, Stage=stage, X=x, Y=y, Before=before, After=after, Window=index))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls) - len(calls), Other=other)
        return None
