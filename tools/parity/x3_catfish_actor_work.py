"""Price ordinary X3 lift, spark and gun calls after their shared services."""
from base64 import b64encode


class CatfishActorTrace:
    LIFT, SHOT, GUN = 0x07E3DE, 0x04F02E, 0x07C43F
    RETURNS = {LIFT: 0x07E3E3, SHOT: 0x04F033, GUN: 0x07C444}

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc in self.RETURNS:
            d = p.d
            pool = range(0x1318, 0x1518, 64) if pc == self.SHOT else range(0x0D18, 0x10D8, 64)
            if self.active or d not in pool or p.db != 6:
                self.calls = None
                return
            row = dict(Page=d, PlayerX=p.word(0x9DD))
            if pc == self.LIFT:
                row.update(Acquired=sum(bool(p.byte(i) & 64) for i in range(0x1FBC, 0x1FCC, 2)),
                           Locked=bool(p.byte(0x1FD8) & 48))
            self.active = index, pc, bytes(p.byte(d+i) for i in range(64)), row
        elif self.active:
            start, entry, before, row = self.active
            if pc == self.RETURNS[entry]:
                self.active = None
                if p.d != row["Page"]:
                    self.calls = None
                    return
                after = bytes(p.byte(p.d+i) for i in range(64))
                self.calls.append((start, index+1, before, after, row))

    def links(self, path, before):
        if before[0] != 1 or before[1] != 2:
            return None
        if path[0] == self.LIFT:
            if (before[10] != 0x26 or before[2] != 4 or before[11] not in (0, 1, 2, 3, 0x84) or
                    0x07E47F not in path or 0x04BFCB not in path or 0x04BF7C not in path or
                    0x04BF7E in path or 0x07E4BF in path):
                return None
            return ["Window", "Lifetime", "Pair"] + (["Contact"] if 0x04C0DD in path else [])
        if path[0] == self.SHOT:
            if (before[10] != 9 or before[2] or before[60] <= 1 or not before[39] or
                    0x04F10C not in path or 0x04CB3C not in path or 0x04CB59 in path):
                return None
            return ["Move", "Query"] + (["Pair"] if before[14] else []) + ["Tick", "Window"]
        if (before[10] != 0x18 or before[2] not in (0, 2) or before[53] <= 1 or
                before[2] == 2 and not before[56] or not before[15] & 128 or before[22] != 0x2A or
                0x04B967 not in path or 0x04CB50 not in path or 0x07C53A in path):
            return None
        return ["Window", "Lifetime", "Upper", "Base", "Tick", "Pair"]

    def project(self, trace, windows, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        if sum(w["Entry"] in self.RETURNS for w in result["Wrappers"]["Calls"]) != len(self.calls):
            return None
        # The shared models index each type separately. Keep a direct
        # terrain query distinct from the vehicle's complete callback.
        groups = {}
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Collisions" in result:
            for name in ("Pair", "Scan"):
                groups[name] = [r for r in trace.collisions.calls if r[2] == name + "s"]
        if "Display" in result:
            groups["Tick"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Motion" in result:
            groups["Move"] = trace.motion.calls
        if terrain := result.get("Terrain"):
            if "Contacts" in terrain:
                groups["Contact"] = trace.contacts
            groups["Query"] = [(i, trace.index(0x04BEBF, i+1)+1) for i, *_ in trace.terrain]
        calls = []
        for start, stop, before, after, row in self.calls:
            if not any(a <= start and stop <= b for a, b in windows):
                continue
            links = self.links(trace[start:stop], before)
            if not links:
                continue
            spans = sorted((a, b, name, i) for name, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a < b <= stop)
            aliases = {"Lifetime": "Window", "Upper": "Scan", "Base": "Scan"}
            if [aliases.get(name, name) for name in links] != [name for _, _, name, _ in spans]:
                continue
            refs = {key: index for key, (*_, index) in zip(links, spans, strict=True)}
            if "Pair" in refs and result["Collisions"]["Pairs"][refs["Pair"]]["Result"]["Hit"]:
                continue
            if any(result["Collisions"]["Scans"][refs[k]]["Slot"] for k in ("Upper", "Base") if k in refs):
                continue
            other -= sum(clocks[start:stop]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            calls.append(dict(row, Before=b64encode(before).decode("ascii"), After=b64encode(after).decode("ascii"),
                              **refs))
        if calls:
            return dict(Calls=calls, Skipped=len(self.calls)-len(calls), Other=other)
