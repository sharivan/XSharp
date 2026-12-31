"""Collect short effect visits with the shared services removed exactly once."""
from base64 import b64encode


class ShortEffectTrace:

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
            self.active = index, d, bytes(p.byte(d+i) for i in range(32)), self.snapshot(p)
        elif self.active:
            start, page, before, state = self.active
            if address == 0x02D932 or self.completed(address, before, window_returns):
                if d != page:
                    self.calls = None
                    return
                self.calls.append((start, index+1, page, before, bytes(p.byte(page+i) for i in range(32)), state))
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
        for start, end, page, before, after, state in self.calls:
            if not any(a <= start and end <= b for a, b in windows):
                continue
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            if [name for _, _, name, _ in spans] != self.services(before, state):
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            calls.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                              After=b64encode(after).decode("ascii"), **state,
                              **{key: i for _, _, key, i in spans}))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls)-len(calls), Other=other)
        return None


class DashDustTrace(ShortEffectTrace):
    ENTRY = 0x01FE20

    @staticmethod
    def snapshot(p):
        return {}

    @staticmethod
    def completed(address, before, window_returns):
        # Initialization jumps directly to the script setup routine.
        # Its RTL also ends ordinary ticks, which continue into motion.
        return address == 0x04B9B1 and not before[1] or address in window_returns

    @staticmethod
    def services(before, state):
        if before[0] != 1 or before[1] > 1 or before[10] != 0x31 or before[11] > 1:
            return None
        active = before[1] and not before[15] & 128
        return ["Ticks", "Move", "Window"] if active else []


class MovementSparkTrace(ShortEffectTrace):
    ENTRY = 0x01F5BC
    ACTIONS = (0x0E, 0x14, 0x54, 0x68)

    def snapshot(self, p):
        # Only upward dash falls through from script setup to submission.
        self.first_return = not p.byte(p.d+1) and p.byte(p.d+11) == 3
        return dict(Action=p.byte(0x09DA), X=p.word(0x09DD), Y=p.word(0x09E0))

    def completed(self, address, before, window_returns):
        if address != 0x04B9B1:
            return False
        if self.first_return:
            self.first_return = False
            return False
        return True

    @classmethod
    def services(cls, before, state):
        routine, kind = before[1], before[11]
        if routine > 1 or before[0] != (129 if routine else 1) or before[10] != 11 or kind > 3:
            return None
        if not routine and kind != 3:
            return []
        if cls.ACTIONS[kind] != state["Action"] or routine and before[15] & 128:
            return []
        # Unlike dust, the visibility check precedes the animation tick.
        return ["Window", "Ticks"]
