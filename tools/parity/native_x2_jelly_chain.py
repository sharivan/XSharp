"""B51. A moving stage 03 Jelly Seeker against ordinary and charged Strike Chain."""

from linux_movie_audit import require
from test_x2_solar_descent import BODY, WEAPON, Watch, clear, enter, fork, late, point
from test_x2_strike_receivers import _fire, foreground, placements

CHILD = 0x1818
RELEASE, SCAN, RESULT = 0x2AC703, 0x2AC588, 0x2AC58C
W = WEAPON


def prepare(image):
    p = foreground(image, 3)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x1FAD, 3)
    p.run(0x00DB74, limit=4000)
    p.run(0x00DB8B, limit=30000)
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[3][2]
    group = [e for e in events if e.kind == 3 and e.selector == 0x32]
    require([e.index for e in group] == [49, 52, 62, 65, 73, 75, 87, 93, 94, 98], "Different stage 03 directory")
    first, opposite = group[0], group[6]
    require((first.address, first.x, first.y, first.parameter, p.byte(0x7EFAF7)) ==
            (0x29DF71, 1006, 1594, 0, 0), "Unexpected marker")
    require((opposite.address, opposite.x, opposite.y, opposite.parameter, p.byte(0x7EFBB5)) ==
            (0x29E08D, 1980, 1625, 0, 0), "Unexpected second marker")
    return p, first, opposite


def signed(raw):
    return (raw+32768) % 65536-32768


def weapon(p):
    return [p.byte(W+1), p.byte(W+2), p.byte(W+48), p.byte(W+63)]


def body(p):
    return [p.word(BODY), p.byte(BODY+39), p.byte(BODY+48), p.byte(p.jelly_marker), p.word(CHILD)]


def visit(p, age):
    clear(p, age+4)
    results, reads, rolls, observed = [], [], [], []
    previous = body(p)
    x, _ = point(p, BODY)
    before = [*point(p, W), signed(p.word(W+26)), *weapon(p)]
    energy = p.word(0x1FC4)

    def watch(pc):
        if pc == SCAN:
            require((p.d, p.m, p.ix) == (BODY, 8, 8), "Unexpected actor dispatch")
            observed.append([p.byte(BODY+14), p.word(BODY+32), p.byte(BODY+39), p.byte(BODY+48)])
        elif pc == 0x08DAD4:
            require((p.d, p.x, p.db, p.m, p.ix) == (BODY, W, 6, 8, 16), "Unexpected damage lookup")
            address = (p.db << 16)+0xF3A4+p.y
            reads.append([p.byte(BODY+40), p.byte(W+10), address, p.byte(address), p.byte(BODY+39)])
        elif pc == RESULT:
            require((p.d, p.m, p.ix) == (BODY, 8, 8), "Unexpected result widths")
            results.append([p.a & 255, p.p & 0x82, p.byte(0x1F2D), p.byte(BODY+39), *weapon(p)])
        elif pc == 0x08DFF5:
            rolls.append([p.d, p.a & 255])

    p.trace = Watch(watch)
    p.run(0x00CEAB, stop={0x00CF10}, limit=38000)
    trace = p.trace[:]
    p.trace = []
    require(len(reads) <= 1 and len(results) == len(observed) <= 1, "Repeated scan in one pass")
    if reads:
        order = [0x2AC69B, 0x2AC584, SCAN, 0x08D7C1, 0x08DAD4, 0x08DB02, 0x08DB38, RESULT,
                 0x2AC5B2 if results[0][0] == 255 else 0x2AC592, 0x00CEF1]
        require(all(a in trace for a in order) and sorted(order, key=trace.index) == order,
                "Unexpected order of movement, contact and recovery")
    row = dict(age=age, body=[x, *point(p, BODY)], tip=before, incoming=previous,
               scan=observed, lookup=reads, result=results, rolls=rolls, after=body(p),
               debit=energy-p.word(0x1FC4), late=[*point(p, W), signed(p.word(W+26)), *weapon(p)],
               release=RELEASE in trace and 0x00DB4B in trace, sync=0x2AC59A in trace, allocations=trace.count(0x00DA97))
    late(p)
    row["child"] = p.word(CHILD)
    return row, trace


def setup(initial, event, image, charged, right, distance):
    p = enter(initial, event, 6)
    p.jelly_marker = 0x7EFA02+5*event.index
    x = event.x+(-distance if right else distance)
    for address in (0x09DD, 0x09FA):
        p.put(address, x, 2)
    p.put(0x09D6, 1, 2)
    if distance > 127:
        p.put(0x1E5D, (event.x+x)//2-128, 2)
    require((p.word(BODY), p.word(BODY+10), p.word(BODY+12), p.byte(p.jelly_marker)) ==
            (1, 0x32, p.jelly_marker & 65535, 1), "Unexpected reservation")
    for age in range(-4, 0):
        visit(p, age)
    require((p.word(BODY+1), p.word(BODY+39), p.word(BODY+56), p.byte(CHILD+10)) ==
            (0x0202, 0x0304, CHILD, 0x23), "Expected an uninjured swimmer and companion")
    _fire(p, image, charged, right)
    return p


def replay(initial, event, image, charged, right, distance):
    p = setup(initial, event, image, charged, right, distance)
    states, controls = [], []
    for age in range(60):
        prefix = fork(p) if distance == 64 and not right and age in (7, 13, 14) else None
        row, _ = visit(p, age)
        states.append(row)
        if prefix is not None and row["lookup"]:
            for base, branch in ((BODY, 0x08D7A6), (W, 0x08D7B9)):
                variant = fork(prefix)
                variant.put(base+48, 1)
                changed, path = visit(variant, age)
                require(branch in path and not changed["lookup"] and changed["body"] == row["body"],
                        "Changed overlap or failed to suppress scan")
                controls.append([age, base, changed["result"][0][0], changed["after"][1], changed["debit"]])
        if not p.byte(W):
            break
    require(not p.byte(W), "Unfinished chain")
    contacts = [r["age"] for r in states if r["lookup"]]
    selected = {0, len(states)-1, *(n for i in contacts for n in (i-1, i, i+1))}
    selected.update(i for i, r in enumerate(states) if r["tip"][4] != r["late"][4])
    return dict(index=event.index, charged=charged, right=right, distance=distance, count=len(states), contacts=contacts,
                controls=controls, rows=[states[i] for i in sorted(selected)])


def verify(trial):
    right, charged, distance = trial["right"], trial["charged"], trial["distance"]
    sign = -1 if right else 1
    cross = right and distance == 176
    require(trial["index"] == (87 if cross else 49), "Unexpected test marker")
    anchor, y = (1980, 1625) if cross else (1006, 1594)
    outgoing = distance == 64
    phase = 2 if outgoing else 4
    saved = phase if charged else 0
    step = (-sign if outgoing else sign)*(6 if charged else 4)
    ages = ([13, 14, 15, 16] if charged else [7]) if outgoing else ([30] if charged else [19])
    require(trial["contacts"] == ages, "Changed order of contacts")
    rows = {r["age"]: r for r in trial["rows"]}
    require(rows[trial["count"]-1]["late"][3] == 0 and
            [age for age, row in rows.items() if row["lookup"]] == ages, "Unfinished test")
    expected = []
    if not right and outgoing:
        for n, age in enumerate(ages[:2]):
            expected.extend([age, base, 0, 4-n, 0] for base in (BODY, W))
    require(trial["controls"] == expected, "Different receiver or tip gate")
    for n, age in enumerate(ages):
        r = rows[age]
        # On the return, the second swim decision took a visit without integration.
        shift = age+3 if outgoing else age+2
        x = anchor+sign*shift
        if outgoing:
            head = anchor+sign*(33-6*n if charged else 23)
        else:
            head = anchor+sign*(49 if charged else 35)
        require(r["body"] == [x-sign, x, y] and r["tip"] == [head, y-2, step*256, 2, phase, 0, saved],
                "Wrong motion at collision")
        old = 4-n
        flagged = (old | 128) if n else old
        require(r["scan"] == [[1, 0xCDF6, flagged, 0]] and r["incoming"] == [0x0201, flagged, 0, 1, 0x0201],
                "Unexpected scan eligibility")
        require(r["lookup"] == [[3, 21, 0x06F4DD, 1, old] if charged else [3, 12, 0x06F4D4, 5, old]],
                "Unexpected response row")
        lethal = not charged or old == 1
        direction = 64 if step < 0 else 0
        result = [255, 128, direction, 128, 6, phase, 0, saved] if lethal else [
            1, 0, direction, 128+old-1, 8, 0, 1, saved]
        require(r["result"] == [result] and r["debit"] == (16 if charged else 128),
                "Unexpected scan result or resource debit")
        require(r["late"] == [head+step*charged, y-2, step*256, 2, phase, 0, saved],
                "Changed impact recovery")
        if lethal:
            require(r["after"] == [0x0401, 128, 0, 1, 0x0401] and r["child"] == 0 and
                    not r["sync"] and r["allocations"] == 8 and
                    r["rolls"] == ([[BODY, 2], [W, 7]] if charged else [[BODY, 2]]), "Different lethal pass")
            after = rows[age+1]
            require(after["incoming"] == [0x0401, 128, 0, 1, 0] and after["release"] and
                    not (after["lookup"] or after["scan"] or after["result"] or after["rolls"] or after["debit"]) and
                    after["after"] == [0, 128, 0, 0, 0] and after["body"] == [x, x, y] and
                    after["late"][0] == head+step*(1+int(charged)), "Unexpected first post-lethal visit")
        else:
            require(r["after"] == [0x0201, 128+old-1, 0, 1, 0x0201] and r["child"] == 0x0201 and
                    r["sync"] and not r["rolls"], "Unexpected survivor")
    if not outgoing:
        turn, hit = rows[ages[0]-1], rows[ages[0]]
        threshold = 17 if charged else 14
        require(turn["tip"][4] == 2 and turn["tip"][2] == -step*256 and turn["late"] == hit["tip"] and
                abs(turn["tip"][0]-turn["body"][1]) == threshold+1 and
                abs(hit["tip"][0]-hit["body"][1]) == threshold, "Missing edge on reversal")
        if charged:
            after = rows[31]
            require(abs(after["tip"][0]-after["body"][1]) == 22 and after["scan"] == [[1, 0xCDF6, 131, 0]]
                    and after["result"][0][:2] == [0, 2] and after["after"][1] == 3 and not after["debit"],
                    "Expected a live separated target")


def evidence(image):
    initial, first, opposite = prepare(image)
    # The mirrored long shot at the first event runs into the launch obstruction.
    blocked = setup(initial, first, image, True, True, 176)
    for age in range(13):
        row, path = visit(blocked, age)
        require(not row["lookup"] and not row["debit"], "Unexpected blocked hit")
        if age == 11:
            require(0x01A771 in path and row["late"][:5] == [855, 1592, 1536, 10, 0], "Missed launch gate")
    require(not blocked.byte(W), "Expected blocked retirement")

    routes = []
    for right in (False, True):
        for distance, charged in ((64, False), (64, True), (120, False), (176, True)):
            event = opposite if distance == 176 and right else first
            route = replay(initial, event, image, charged, right, distance)
            verify(route)
            routes.append(route)
    return routes
