"""Collect complete $01:FE20 visits without charging the three shared services twice."""
from base64 import b64encode


class DashDustTrace:
    ENTRY = 0x01FE20

    def __init__(self):
        self.calls = []
        self.active = None

    def observe(self, p, index, address, window_returns):
        if self.calls is None:
            return
        d = p.d
        if address == self.ENTRY:
            if self.active or d not in range(0x1818, 0x1D18, 32):
                self.calls = None
                return
            self.active = index, d, bytes(p.byte(d+i) for i in range(32))
        elif self.active:
            start, page, before = self.active
            # Initialization jumps directly to the script setup routine.
            # Its RTL also ends ordinary ticks, which continue into motion.
            if (address == 0x04B9B1 and not before[1] or address == 0x02D932 or address in window_returns):
                if d != page:
                    self.calls = None
                    return
                self.calls.append((start, index+1, page, before, bytes(p.byte(page+i) for i in range(32))))
                self.active = None

    def project(self, trace, windows, result, clocks, other):
        if not self.calls or self.active or result["Visits"] and "Wrappers" not in result:
            return None
        groups = {}
        if "Display" in result:
            groups["Ticks"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Motion" in result:
            groups["Move"] = trace.motion.calls
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        calls = []
        for start, end, page, before, after in self.calls:
            if (not any(a <= start and end <= b for a, b in windows) or before[0] != 1 or
                    before[1] > 1 or before[10] != 0x31 or before[11] > 1):
                continue
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            active = before[1] and not before[15] & 128
            expected = ["Ticks", "Move", "Window"] if active else []
            if [name for _, _, name, _ in spans] != expected:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            calls.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                              After=b64encode(after).decode("ascii"), **{key: i for _, _, key, i in spans}))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls)-len(calls), Other=other)
        return None
