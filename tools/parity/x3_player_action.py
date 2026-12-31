"""Observe disjoint X3 player intervals around existing palette, motion and tick charges."""

import x3_player_taps as taps


class PlayerActionTrace:
    """The phase selector at $04:8054, action selector at $8241 and common return."""

    SITES = (0x048054, 0x048241, 0x048244, 0x048059)

    def __init__(self):
        self.boundaries = []
        self.prepare = self.walk = self.dash = self.idle = self.taps = None

    @staticmethod
    def alternate_setup(p, d):
        # Keep alternate charge, weapon, armor, request and script routes
        # measured. These predicates describe the short helper exits.
        return (p.byte(0x1F36) or p.byte(0x1FCC) & 63 or p.byte(0x1FB2) & 128 or
                not p.byte(0x1FD1) & 2 or p.byte(0x1FD7) & 16 or
                p.byte(0x1FD2) >> 2 >= p.byte(d+0x27) or p.byte(d+2) == 0x2C or
                p.byte(d+0x33) == 0x12 or
                any(p.byte(d+j) for j in (0x56, 0x6B, 0x73, 0x7C, 0x7D, 0xA3, 0xB6)))

    @staticmethod
    def preparation(p, d):
        if p.byte(d+0x3B) & 0x4B or p.byte(d+0x54) or p.byte(d+0x6E):
            return None
        level, held = p.byte(d+0x58), bool(p.byte(d+0x37) & 64)
        if not (held and (level in (4, 6) or level == 8 and p.byte(d+0x33)) or not held and level == 0):
            return None
        row = dict(Level=level, Timer=p.byte(d+0x57))
        if p.byte(d+0x3A) & 128:
            if p.byte(d+2) != 4 or p.byte(d+3) != 2 or not p.byte(d+0x69) & 64:
                return None
            row["StartingDash"] = True
        return row

    @staticmethod
    def walking(p, d):
        direction = p.byte(d+0x37) & 3
        if (p.byte(d+2) != 4 or p.byte(d+3) != 2 or p.byte(d+0x59) or p.byte(d+0x3B) & 0xC0 or
                direction not in (1, 2) or p.byte(d+0x5E) & direction or not p.byte(d+0x5E) & 4 or
                p.byte(d+0x7E) & 8 or not p.byte(d+0x50) & 128):
            return None
        speed = p.word(d+0x1A)
        return dict(Left=direction == 2, Kind=p.byte(d+0x2E), Velocity=speed-65536 if speed & 0x8000 else speed)

    @staticmethod
    def dash_request(p, d):
        # At $B42F the startup path has already reset the dust budget.
        # Sample occupancy before the helper can claim a slot.
        if (p.byte(d+2) != 0x14 or p.byte(d+3) != 1 or p.byte(d+0x59) or p.byte(d+0x3B) & 0xC0 or
                not p.byte(d+0x36) & 128 or p.byte(d+0x37) & 3 != 1 or p.byte(d+0x5E) & 5 != 4 or
                not p.byte(d+0x69) & 64 or not p.byte(d+0x7E) & 64 or p.byte(d+0xB6) or
                p.byte(d+0x6F) not in (0, 0x50) or not p.byte(d+0x50) & 128 or p.word(0x1F40)):
            return None
        budget = p.byte(d+0x75)
        blocked, ceiling = bool(p.byte(d+0x70) & 1), bool(p.byte(d+0xAE) & 1)
        logic = p.byte(0x09CC)
        index = None
        if not (blocked or ceiling or budget >= 6 or logic & 3):
            index = next((i for i in range(40) if not p.word(0x1818+32*i)), 40)
        return dict(Budget=budget, Logic=logic, Blocked=blocked, Ceiling=ceiling, FirstFree=index)

    @staticmethod
    def terrain(trace, clocks, start, end, callers):
        # Terrain already owns $BE53..BEBF, inclusive. Require precisely
        # the direct reads on the expected side of the action selector.
        queries = [(i, direct) for i, direct, *_ in (trace.terrain or []) if start <= i < end]
        if not all(direct for _, direct in queries) or tuple(trace[i-1] for i, _ in queries) != callers:
            return None
        return sum(sum(clocks[i:trace.index(0x04BEBF, i+1, end)+1]) for i, _ in queries)

    @staticmethod
    def idle_state(trace):
        p, d = trace.cpu, 0x09D8
        return dict(Phase=p.byte(d+3), Resume=p.byte(d+0x4F), Fire=p.byte(d+0x50),
                    Offset=p.byte(d+0x6F), Selector=p.byte(d+0xAD), Velocity=p.word(d+0x1A),
                    Frame=trace.display.tick(p))

    @classmethod
    def idle_entry(cls, trace):
        p, d = trace.cpu, 0x09D8
        if p.byte(d+2) or p.byte(d+3) not in (0, 2):
            return None
        if p.byte(d+3) == 0:
            # Setup skips the grounded decisions. Only ordinary X with the
            # unmodified neutral selector installs group zero here.
            if p.byte(d+0xB6) or p.byte(0x1FD1) & 1 or p.byte(d+0x73) or p.byte(d+0x6F) != 0x50:
                return None
        elif (not p.byte(d+0x5E) & 4 or p.byte(d+0x59) or p.byte(d+0x3B) & 0xC0 or
              p.byte(d+0x37) & 15 or not p.byte(d+0x50) and (p.byte(d+0x16) or p.byte(d+0x73))):
            return None
        return dict(Before=cls.idle_state(trace), Facing=p.byte(d+0x69))

    def project_idle(self, trace, result, clocks, other):
        # The existing action checks establish the call stack and the two
        # enclosing JSRs. Keep their prices in the original field.
        if not self.idle or not result["Visits"] or "Action" not in result or "After" not in self.idle:
            return None
        if "Walk" in result["Action"] or "Dash" in result["Action"]:
            return None
        start = self.boundaries[1][1] + 1
        end = self.boundaries[2][1]
        if trace[start:start+2] != [0x0482C7, 0x0482C9]:
            return None
        entry = self.idle["Before"]
        if not entry["Phase"] or not entry["Fire"]:
            # Starting the sequence at $B967 has no nested display tick.
            ret = 0x0482F7 if not entry["Phase"] else 0x04A626
            if trace[end-1] == ret and trace[start:end].count(0x04B967) == 1:
                return dict(self.idle, Tick=None, Other=other-sum(clocks[start:end]))
            return None
        if "Display" not in result:
            return None
        ticks = [(a, b) for a, b, k, _ in trace.display.calls if k == "Ticks"]
        for i, (a, b) in enumerate(ticks):
            if start < a < b == end-1 and trace[a-1] == 0x04B8FB and trace[b] == 0x04B8FF:
                return dict(self.idle, Tick=i, Other=other-sum(clocks[start:a])-sum(clocks[b:end]))
        return None

    def observe(self, trace, pc):
        p, d = trace.cpu, 0x09D8
        if (p.d, p.db, p.m, p.ix, p.p & 8) != (d, 6, 8, 8, 0):
            return
        if pc == 0x04B497:
            if self.dash is not None and trace[-1] == 0x048AAE:
                # Dust has already reserved its own slot if admitted.
                self.dash["SparkFirstFree"] = next((i for i in range(40) if not p.word(0x1818+32*i)), 40)
            return
        if pc == 0x04B42F:
            self.dash = self.dash_request(p, d)
            return
        if pc == self.SITES[0]:
            if p.byte(d+1) != 2:
                return
            if not self.alternate_setup(p, d):
                self.prepare = self.preparation(p, d)
                if self.prepare is None:
                    self.taps = taps.enter(p, d)
        elif pc == self.SITES[1]:
            if self.prepare is not None:
                self.prepare.update(TimerAfter=p.byte(d+0x57), LevelAfter=p.byte(d+0x58))
            if self.taps is not None:
                taps.finish(p, d, self.taps)
            self.walk = self.walking(p, d)
            self.idle = self.idle_entry(trace)
        elif pc == self.SITES[2]:
            if p.byte(d+0xB8):
                return
            if self.walk is not None:
                self.walk["FacingAfter"] = p.byte(d+0x69)
            if self.dash is not None:
                self.dash["After"] = p.byte(d+0x75)
            if self.idle is not None:
                self.idle["After"] = self.idle_state(trace)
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
                terrain = 0
                if self.prepare.get("StartingDash"):
                    terrain = self.terrain(trace, clocks, start, select, (0x04CA04, 0x04CA20))
                    if 0x04A9C8 not in head or trace[select+1] != 0x048A29:
                        terrain = None
                if terrain is not None and palette < resume and trace[palette-1] == 0x04AB67:
                    other -= sum(clocks[start:palette]) + sum(clocks[resume:select+1]) - terrain
                    row["Prepare"] = self.prepare
        if self.walk is not None or self.dash is not None:
            # Exclude the inner movement and animation bodies even when
            # they take different lengths on adjacent visits.
            body = trace[select+1:cleanup]
            cuts = (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF)
            if body and all(body.count(pc) == 1 for pc in cuts):
                move, moved, tick, ticked = (select+1+body.index(pc) for pc in cuts)
                if (move < moved < tick < ticked and trace[move-1] == 0x04B862 and
                        trace[tick-1] == 0x04B8FB):
                    work = sum(clocks[select+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:cleanup])
                    if self.walk is not None and body[0] == 0x0483E3:
                        other -= work
                        row["Walk"] = self.walk
                    elif (self.dash is not None and body[0] == 0x048A29 and 0x048A99 in body and
                          0x048AB1 in body and (0x048AAE in body) == ("SparkFirstFree" in self.dash)):
                        search = self.dash["FirstFree"] is not None
                        reads = (0x04BE4F, 0x04BE4F) if search else ()
                        terrain = self.terrain(trace, clocks, select+1, cleanup, reads)
                        if terrain is not None and search == (0x04B454 in body):
                            other -= work - terrain
                            row["Dash"] = dict(self.dash, Startup=0x048A2D in body)
        return dict(row, Other=other)
