"""US X3. Crablaster setup and volleys with the shared services excluded."""
from base64 import b64encode


def occupied(p):
    return sum(1 << i for i in range(8) if p.word(0x1318 + i*64))


def shot(p, slot):
    d = 0x1318 + slot*64
    return dict(Page=d, Active=p.byte(d), X=p.word(d+5), Y=p.word(d+8),
                Family=p.byte(d+10), Type=p.byte(d+11), Flags=p.byte(d+17),
                Priority=p.byte(d+18), Group=p.byte(d+22), Texture=p.byte(d+24),
                Receiver=p.byte(d+40), Selector=p.byte(d+56))


class CrablasterTrace:
    ENTRY = 0x07B68F

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, trace, address):
        if self.calls is None:
            return
        p, i = trace.cpu, len(trace)
        if address == self.ENTRY:
            d = p.d
            if (self.active or not i or d not in range(0x0D18, 0x10D8, 64) or
                    p.db != 6 or p.byte(d+10) != 17 or p.byte(0x1FAE) != 5):
                self.calls = None
                return
            before = bytes(p.byte(d+k) for k in range(64))
            row = dict(Page=d, PlayerX=p.word(0x09DD), Shots=occupied(p), Queue=p.byte(0x09D3))
            if not before[1]:
                row.update(Texture=p.byte(0x7F8211), Flags=p.byte(0x7F8311))
            self.active = i, trace[-1]+4, d, before, row
            return
        start, target, d, before, row = self.active
        if address == 0x04CEDC and p.x in range(0x10D8, 0x1318, 64):
            row["Weapon"] = dict(Page=p.x, Routine=p.byte(p.x+1), Action=p.byte(p.x+2))
        if address == target:
            self.active = None
            if weapon := row.get("Weapon"):
                w = weapon["Page"]
                weapon.update(Next=p.byte(w+1), X=p.word(w+51), Y=p.word(w+53))
            row.update(NextShots=occupied(p), NextQueue=p.byte(0x09D3))
            row["Spawns"] = [shot(p, j) for j in range(8) if (row["NextShots"] & ~row["Shots"]) >> j & 1]
            row["Commands"] = [p.word(0x09A2 + ((row["Queue"] + offset) & 30))
                               for offset in range(0, (row["NextQueue"] - row["Queue"]) & 30, 2)]
            after = bytes(p.byte(d+k) for k in range(64))
            self.calls.append((start, i, before, after, row))

    @staticmethod
    def supported(path, before, row, links):
        if path[-1] != 0x07B694 or before[1] not in (0, 2):
            return False
        if not before[1]:
            return not links and 0x07B6A1 in path
        if (before[2] != 4 or before[39] != 12 or before[59] or before[58] or
                not 1 <= before[55] <= 48 or before[56] > 1 or 0x07B817 not in path or
                links.keys() != {"Window", "Tick", "Scan", "Pair"}):
            return False
        window, scan, pair = links["Window"][-1], links["Scan"][-1], links["Pair"][-1]
        if not window["Inside"] or scan["Before"]["Health"] != 12:
            return False
        if not scan["Slot"]:
            return 0x04CB31 in path and not pair["Result"]["Hit"] and "Weapon" not in row
        # Limit the effect anchor to the measured left edge and vertical
        # centre. Other contact paths retain their measured remainder.
        weapon = row.get("Weapon")
        return (weapon and weapon["Page"] == scan["Slot"] and weapon["Routine"] == 2 and
                weapon["Action"] == 2 and pair["Result"]["Hit"] and
                pair["Before"]["Second"]["Descriptor"] == 0xB9F4 and
                all(pc in path for pc in (0x04D784, 0x04D7D8, 0x04D87F, 0x07B74F)))

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        total = sum(w["Entry"] == self.ENTRY and w["Pool"] == 4 for w in result["Wrappers"]["Calls"])
        if total != len(self.calls):
            return None
        groups = {}
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Display" in result:
            groups["Tick"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Collisions" in result:
            for kind in ("Scan", "Pair"):
                groups[kind] = [r for r in trace.collisions.calls if r[2] == kind+"s"]
        calls = []
        for start, stop, before, after, row in self.calls:
            spans = [(name, k, a, b, r[-1]) for name, group in groups.items()
                     for k, r in enumerate(group) for a, b in (r[:2],) if start <= a and b <= stop]
            links = {s[0]: s[1:] for s in spans}
            if len(links) != len(spans) or not self.supported(trace[start:stop], before, row, links):
                continue
            other -= sum(clocks[start:stop]) - sum(sum(clocks[a:b]) for _, _, a, b, _ in spans)
            calls.append(dict(row, Before=b64encode(before).decode("ascii"),
                              After=b64encode(after).decode("ascii"), **{s[0]: s[1] for s in spans}))
        if calls:
            return dict(Calls=calls, Skipped=total-len(calls), Other=other)
