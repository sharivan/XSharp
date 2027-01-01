"""X3 $03:DD76. Keep setup and retirement in the measured remainder."""


class CameraLockTrace:
    ENTRY = 0x03DD76
    RETURN = 0x03DD84

    def __init__(self):
        self.calls = []
        self.active = None

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc == self.ENTRY:
            d = p.d
            if self.active or d not in range(0x1D18, 0x1E18, 16) or p.byte(d+10):
                self.calls = None
                return
            row = dict(Page=d, Region=p.word(d+4), X=p.word(0x9DD), Y=p.word(0x9E0),
                       CameraX=p.word(0x1E5D), CameraY=p.word(0x1E60))
            self.active = index, p.byte(d+1), row
        elif self.active:
            start, phase, row = self.active
            self.active = None
            if row["Page"] != p.d:
                self.calls = None
                return
            self.calls.append((start, index+1, phase, row))

    def project(self, trace, windows, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        if sum(w["Entry"] == self.ENTRY for w in result["Wrappers"]["Calls"]) != len(self.calls):
            return None
        calls = []
        for start, end, phase, row in self.calls:
            path = trace[start:end]
            if phase != 2 or 0x03DE39 not in path or not any(a <= start < end <= b for a, b in windows):
                continue
            other -= sum(clocks[start:end])
            calls.append(dict(row, Inside=0x03DDCB in path, Writes=path.count(0x03DDE9)))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls)-len(calls), Other=other)
