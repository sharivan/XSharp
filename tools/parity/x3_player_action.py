"""Observe disjoint X3 player intervals around existing palette, motion and tick charges."""


class PlayerActionTrace:
    """The phase selector at $04:8054, action selector at $8241 and common return."""

    SITES = (0x048054, 0x048241, 0x048244, 0x048059)

    def __init__(self):
        self.boundaries = []
        self.prepare = self.walk = None

    @staticmethod
    def preparation(p, d):
        # Keep alternate charge, weapon, armor, request and script routes
        # measured. These predicates describe the short helper exits.
        if (p.byte(0x1F36) or p.byte(0x1FCC) & 63 or p.byte(0x1FB2) & 128 or
                not p.byte(0x1FD1) & 2 or p.byte(0x1FD7) & 16 or
                p.byte(0x1FD2) >> 2 >= p.byte(d+0x27) or p.byte(d+2) == 0x2C or
                p.byte(d+0x33) == 0x12 or p.byte(d+0x3B) & 0x4B or p.byte(d+0x3A) & 128 or
                any(p.byte(d+j) for j in (0x54, 0x56, 0x6B, 0x6E, 0x73, 0x7C, 0x7D, 0xA3, 0xB6))):
            return None
        level, held = p.byte(d+0x58), bool(p.byte(d+0x37) & 64)
        if (held and level in (4, 6)) or (not held and level == 0):
            return dict(Level=level, Timer=p.byte(d+0x57))
        return None

    @staticmethod
    def walking(p, d):
        direction = p.byte(d+0x37) & 3
        if (p.byte(d+2) != 4 or p.byte(d+3) != 2 or p.byte(d+0x59) or p.byte(d+0x3B) & 0xC0 or
                direction not in (1, 2) or p.byte(d+0x5E) & direction or not p.byte(d+0x5E) & 4 or
                p.byte(d+0x7E) & 8 or not p.byte(d+0x50) & 128):
            return None
        speed = p.word(d+0x1A)
        return dict(Left=direction == 2, Kind=p.byte(d+0x2E), Velocity=speed-65536 if speed & 0x8000 else speed)

    def observe(self, trace, pc):
        p, d = trace.cpu, 0x09D8
        if (p.d, p.db, p.m, p.ix, p.p & 8) != (d, 6, 8, 8, 0):
            return
        if pc == self.SITES[0]:
            if p.byte(d+1) != 2:
                return
            self.prepare = self.preparation(p, d)
        elif pc == self.SITES[1]:
            if self.prepare is not None:
                self.prepare.update(TimerAfter=p.byte(d+0x57), LevelAfter=p.byte(d+0x58))
            self.walk = self.walking(p, d)
        elif pc == self.SITES[2]:
            if p.byte(d+0xB8):
                return
            if self.walk is not None:
                self.walk["FacingAfter"] = p.byte(d+0x69)
            self.before = p.byte(d+0xAC)
        else:
            self.after = p.byte(d+0xAC)
        self.boundaries.append((pc, len(trace), p.s))

    def project(self, trace, windows, clocks, other):
        if (tuple(pc for pc, _, _ in self.boundaries) != self.SITES or
                tuple(s for _, _, s in self.boundaries) != (0x130, 0x12E, 0x12E, 0x130)):
            return None
        start, select, cleanup, stop = (i for _, i, _ in self.boundaries)
        if (not any(a <= start and stop <= b for a, b in windows) or
                trace[start+1:start+3] != [0x048056, 0x0481D0] or
                trace[cleanup:stop] != [0x048244, 0x048246, 0x048248, 0x04A600, 0x04A602, 0x04A604]):
            return None
        row = dict(BeforeAC=self.before, AfterAC=self.after)
        other -= sum(clocks[cleanup:stop])
        if self.prepare is not None:
            # Caller retains both indexed JSRs. Exclude $AF13 up to and
            # including its return, already handled by DisplayTrace.
            head = trace[start:select]
            if head.count(0x04AF13) == head.count(0x04AB6A) == 1:
                palette, resume = (start+head.index(pc) for pc in (0x04AF13, 0x04AB6A))
                if palette < resume and trace[palette-1] == 0x04AB67:
                    other -= sum(clocks[start:palette]) + sum(clocks[resume:select+1])
                    row["Prepare"] = self.prepare
        if self.walk is not None:
            # Exclude the inner movement and animation bodies even when
            # they take different lengths on adjacent visits.
            body = trace[select+1:cleanup]
            cuts = (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF)
            if body[0] == 0x0483E3 and all(body.count(pc) == 1 for pc in cuts):
                move, moved, tick, ticked = (select+1+body.index(pc) for pc in cuts)
                if (move < moved < tick < ticked and trace[move-1] == 0x04B862 and
                        trace[tick-1] == 0x04B8FB):
                    other -= sum(clocks[select+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:cleanup])
                    row["Walk"] = self.walk
        return dict(row, Other=other)
