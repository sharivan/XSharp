"""B61. The player, both live weapons and the two gas scans in one Stag update."""

from linux_movie_audit import require
import native_x2_stag as stag

PLAYER, MORGUN = 0x09D8, 0x0E58
LATE, EARLY = 0x0ED8, 0x0E18
FIRST, SECOND = 0x10D8, 0x1118
TESTS = (("route", 0, 0), ("route", 0, -14),
         ("both", 0, 0), ("both", 0, -13), ("both", 0, -14),
         ("both", 1, -14), ("both", -1, -15),
         ("skip", 0, -14), ("swap", 0, -14), ("prepare", 0, -14))


def point(p, d):
    return [p.word(d+5), p.word(d+8), p.byte(d+4), p.byte(d+7), p.word(d+32)]


class Contact(stag.StagTrace):
    def append(self, pc):
        p = self.p
        if p.display == 2055:
            if pc in (0x812B, 0x812E):
                p.posts.append([pc, self.elapsed-self.edge, p.byte(0x09CE)])
            if p.d == MORGUN and pc in (0x02B986, 0x02B989, 0x02B98E, 0x02B992, 0x02B9AD):
                p.body.append([pc, p.byte(MORGUN+15), p.word(MORGUN+32), p.byte(MORGUN+59),
                               p.word(MORGUN+5), p.word(MORGUN+8)])
            if pc == 0xCEBD:
                self.alter(p)
                p.shots = [[p.byte(d+10), *point(p, d), p.byte(d+48)] for d in (FIRST, SECOND)]
            elif p.d in (EARLY, LATE) and p.x == MORGUN and pc == 0x08D805:
                p.events.append([pc, p.d, p.word(MORGUN+32), p.byte(MORGUN+59), p.p & 1])
            elif p.d == MORGUN:
                if pc == 0x02B98E:
                    p.centers = [point(p, d) for d in (PLAYER, MORGUN)]
                if pc in (0x02B98E, 0x08D963, 0x02B992, 0x02B9AD):
                    p.events.append([pc, p.byte(0x09FF), p.byte(MORGUN+39), p.byte(MORGUN+59)])
                elif pc == 0x08D7BF:
                    p.events.append([pc, p.x, p.p & 1])
                elif pc == 0x08DAD4:
                    p.events.append([pc, p.x, p.y, p.byte(0x06F3A4+p.y)])
        super().append(pc)

    @staticmethod
    def alter(p):
        """Intervene once after both weapon visits, before these actors move."""
        require(not p.shots and p.word(FIRST+32) == 0xB68C and p.word(SECOND+32) == 0xB5DA,
                "Expected both live descriptors")
        if p.variant == "prepare":
            p.put(FIRST+32, 0x88)
        elif p.variant == "skip":
            p.put(FIRST+48, 1)
        elif p.variant == "swap":
            for i in range(64):
                a, b = p.byte(FIRST+i), p.byte(SECOND+i)
                p.put(FIRST+i, b)
                p.put(SECOND+i, a)


def experiment(active, previous, pads, variant, dx, dy):
    """Start with two existing shots. The unedited test keeps all positions and eligibility."""
    require(previous.phase.display == 2054 and (variant, dx, dy) in TESTS, "Invalid fork")
    p = stag.fork(active, previous)
    p.events, p.shots, p.centers, p.variant = [], [], [], variant
    p.posts, p.body = [], []
    p.trace = Contact(p, None)
    if variant != "route":
        p.put(SECOND+5, 2646, 2)
        p.put(SECOND+8, 299, 2)
    for address, change in ((PLAYER+5, dx), (PLAYER+8, dy)):
        if change:
            p.put(address, p.word(address)+change, 2)
    results = []
    for field in stag.game.advance(p, previous.phase.at(2055), *stag.after(previous), pads[2054:2056]):
        low = field.low
        results.append([field.phase.display, field.pc, stag.vector(field), field.end,
                        list(field.edge) if field.edge else None, low[0x09CB], low[0x09CE], low[0x09DA],
                        low[0x09FF], low[MORGUN+1], low[FIRST+1], low[SECOND+1], field.kind])
    return dict(test=[variant, dx, dy], origins=p.centers, shots=p.shots, events=p.events, states=results,
                body=p.body, posts=p.posts)


def contacts(p, row, pads):
    require(all((p.byte(d), p.byte(d+10)) == (1, kind)
                for d, kind in ((FIRST, 3), (SECOND, 6), (EARLY, 0x30), (MORGUN, 0x1F), (LATE, 0x30))) and
            point(p, FIRST)[:2] == [2628, 331] and point(p, SECOND)[:2] == [2622, 333] and
            tuple(p.word(d+12) for d in (EARLY, MORGUN, LATE)) == (0xFB88, 0xFB7E, 0xFB83),
            "Unexpected positions or placements")
    return [experiment(p, row, pads, *args) for args in TESTS]


def verify(items):
    """Recompute player eligibility from the two integer centers, then check the winner and its return."""
    require(tuple(tuple(item["test"]) for item in items) == TESTS, "Different simultaneous controls")
    for item in items:
        name, dx, dy = item["test"]
        first = [3, 2628, 331, 64, 0, 0xB688 if name == "prepare" else 0xB68C, int(name == "skip")]
        other = [6, 2616 if name == "route" else 2640, 333 if name == "route" else 299, 128, 0, 0xB5DA, 0]
        shots = [other, first] if name == "swap" else [first, other]
        require(item["shots"] == shots and
                item["origins"] == [[2653+dx, 344+dy, 172, 180, 0xA153], [2648, 298, 16, 200, 0xC823]],
                "Different moving contact origins")
        x, y = item["origins"][0][:2]
        hit = abs(x-2640) <= 6+7 and abs(y-1-299) <= 14+16
        hp = 145 if hit else 18
        order = [[0x08D805, EARLY, 0xC85F, 1, 0], [0x02B98E, 18, 1, 0]]
        if hit:
            order.append([0x08D963, 18, 1, 0])
        order.append([0x02B992, hp, 1, 0])
        winner = SECOND if name in ("skip", "prepare") else FIRST
        code = shots[int(winner == SECOND)][0]
        if name == "prepare":
            order.append([0x08D7BF, FIRST, 0])
        order.extend([[0x08D7BF, winner, 1], [0x08DAD4, winner, 0x124+code, 8 if code == 3 else 5],
                      [0x02B9AD, hp, 128, 0], [0x08D805, LATE, 0xC823, 0, 1]])
        require(item["events"] == order, "Changed player, weapon or gas order")
        require(item["body"][0][2:4] == [0xC85F, 1] and all(row[2:4] == [0xC823, 0] for row in item["body"][1:])
                and [row[0] for row in item["body"]] == [0x02B986, 0x02B989, 0x02B98E, 0x02B992, 0x02B9AD],
                "Changed incoming publication")
        current, following = item["states"]
        queued = name == "prepare"
        require(current[:3] == [2055, 0x8103, 132] and current[5:] == [
            209, 255 if queued else 0, 8, hp & 127, 4, 6 if winner == FIRST else 2,
            6 if winner == SECOND else 2, "poll"
        ] and following[0] == 2056 and following[5:10] == [210, 0, 14 if hit else 8, hp & 127, 0],
                "Incorrect health, slot or reaction")
        if queued:
            require(current[3:5] == [346920, [0x812E, 2, 24, 32]] and following[1:3] == [0x8130, 126] and
                    item["posts"] == [[0x812B, -30, 255], [0x812E, 2, 0]] and following[-1] == "retained",
                    "Missed acknowledgement across the field boundary")
        else:
            require(current[4] is None and following[-1] == "poll" and item["posts"][1][1] < 0,
                    "Unexpected interrupted slot")
