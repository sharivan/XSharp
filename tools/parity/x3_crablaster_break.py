"""US X3 Catfish. Follow destruction before either newly allocated pool runs."""
from base64 import b64encode


def snapshot(p, page, size):
    return b64encode(bytes(p.byte(page+i) for i in range(size))).decode("ascii")


def occupied(p, base, stride, count):
    return sum(1 << i for i in range(count) if p.word(base+i*stride))


def free(p, base, stride, count, mask, limit):
    indices = [i for i in range(count) if not mask >> i & 1][:limit]
    return [dict(Page=base+i*stride, Before=snapshot(p, base+i*stride, stride)) for i in indices]


class CrablasterBreakTrace:
    ENTRY = 0x07B68F

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, trace, address):
        p, i = trace.cpu, len(trace)
        if self.active:
            start, target, row = self.active
            if address != target:
                return
            self.active = None
            path = trace[start:i]
            if (path[-1] != 0x07B694 or 0x07B808 not in path or 0x07B812 not in path or
                    path.count(0x02D96D) != 4 or not (0x04D61A in path or 0x04D616 in path)):
                return
            for slot in row["Slots"]:
                page = slot["Page"]
                slot.update(After=snapshot(p, page, 32 if page >= 0x1818 else 48))
            link = p.word(row["Page"]+12)
            row.update(After=snapshot(p, row["Page"], 64), NextSeed=p.word(0x09D6),
                       NextQueue=p.byte(0x09D3), Command=p.word(0x09A2+row["Queue"]),
                       NextEffects=occupied(p, 0x1818, 32, 40), NextItems=occupied(p, 0x1518, 48, 16))
            if link:
                row.update(EventAfter=p.byte(0x7E0000+link))
            self.calls.append((start, i, row))
            return
        d = p.d
        if (not i or p.db != 6 or d not in range(0x0D18, 0x10D8, 64) or p.byte(d+10) != 17 or
                p.word(d+1) != 4 or p.byte(0x1FAE) != 5 or p.byte(0x06BC26+p.byte(0x1F2F)) != 1):
            return
        effects = occupied(p, 0x1818, 32, 40)
        items = occupied(p, 0x1518, 48, 16)
        slots = free(p, 0x1818, 32, 40, effects, 5) + free(p, 0x1518, 48, 16, items, 1)
        row = dict(Page=d, Before=snapshot(p, d, 64), Seed=p.word(0x09D6), StageState=p.byte(0x1F2F),
                   PlayerX=p.word(0x09DD), Queue=p.byte(0x09D3), Effects=effects, Items=items, Slots=slots)
        if link := p.word(d+12):
            row.update(EventBefore=p.byte(0x7E0000+link))
        self.active = i, trace[-1]+4, row

    def project(self, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        total = sum(w["Pool"] == 4 and w["Entry"] == self.ENTRY for w in result["Wrappers"]["Calls"])
        if total < len(self.calls):
            return None
        for start, stop, _ in self.calls:
            other -= sum(clocks[start:stop])
        return dict(Calls=[row for _, _, row in self.calls], Skipped=total-len(self.calls), Other=other)
