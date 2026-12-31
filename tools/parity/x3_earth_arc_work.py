"""X3 USA Earth Commander arcs. Leave rotating arcs and damaging contacts measured."""
from base64 import b64encode
from struct import unpack_from


class EarthArcTrace:
    ENTRY, RTL = 0x04EC0A, 0x04EC11

    def __init__(self):
        self.calls = []
        self.active = None

    def observe(self, p, index, address):
        if self.calls is None:
            return
        d = p.d
        if address == self.ENTRY:
            if self.active or d not in range(0x1318, 0x1518, 64) or p.db != 6:
                self.calls = None
                return
            record = bytes(p.byte(d+i) for i in range(64))
            body = p.word(d+62)
            parent = None
            if body in range(0x0D18, 0x10D8, 64) and p.byte(body+10) == 6:
                def coord(offset):
                    return p.word(body+offset+1) * 256 + p.byte(body+offset)

                vx, vy = unpack_from("<hh", bytes(p.byte(body+i) for i in range(26, 30)))
                parent = dict(Routine=p.byte(body+1), Phase=p.byte(body+2), Visible=p.byte(body+14),
                              X=coord(4), Y=coord(7), Vx=vx, Vy=vy, Carry=bool(p.p & 1))
            self.active = index, d, record, parent
        elif self.active:
            start, page, before, parent = self.active
            if d != page:
                self.calls = None
                return
            self.calls.append((start, index+1, d, before, parent, bytes(p.byte(d+i) for i in range(64))))
            self.active = None

    @staticmethod
    def links(result, before, parent, spans):
        if before[0] != 1 or before[2] or before[3] or before[10] != 4 or before[11] > 1:
            return None
        routine = before[1]
        if routine == 0 and before[22] == 9 and not spans:
            return {}
        if routine == 4 and not spans:
            return {}
        if (routine != 2 or before[39] != 1 or before[32:34] != b"\x7D\xD1" or
                not parent or not 1 <= before[57] <= 7):
            return None
        if parent["Routine"] == 4 or not parent["Visible"]:
            return {} if not spans else None
        names = [key for _, _, key, _ in spans]
        if names[:2] != ["Ticks", "Window"]:
            return None
        lifetime = spans[1][3]
        links = dict(Ticks=spans[0][3], Lifetime=lifetime)
        if not result["Visibility"]["Checks"][lifetime]["Inside"]:
            return links if len(names) == 2 else None
        if not before[14] and names[2:] == ["Window"]:
            return dict(links, Window=spans[-1][3])
        if before[14] and names[2:] == ["Pairs", "Window"]:
            pair = spans[2][3]
            if not result["Collisions"]["Pairs"][pair]["Result"]["Hit"]:
                return dict(links, Pair=pair, Window=spans[-1][3])
        return None

    def project(self, trace, windows, result, clocks, other):
        if not self.calls or self.active:
            return None
        if result["Visits"] and "Wrappers" not in result:
            return None
        groups = {}
        if "Display" in result:
            groups["Ticks"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Collisions" in result:
            groups["Pairs"] = [r for r in trace.collisions.calls if r[2] == "Pairs"]
        calls = []
        for start, end, page, before, parent, after in self.calls:
            if not any(a <= start and end <= b for a, b in windows):
                continue
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            links = self.links(result, before, parent, spans)
            if links is None:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            calls.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                              After=b64encode(after).decode("ascii"), Parent=parent, **links))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls)-len(calls), Other=other)
        return None
