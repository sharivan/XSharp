"""Join dry Frost windups with the existing independent service calls."""
from base64 import b64encode


def begin(p, routine):
    if p.byte(0x1FAE) != 5 or p.byte(0x0A8E) or p.db != 6:
        return None
    data = dict(Resident=p.byte(0x1F64), Cursor=p.byte(0xA4), Queue=p.byte(0x09D3))
    if not routine:
        data["Launch"] = dict(X=p.word(0x09DD), Y=p.word(0x09E0),
                              Pose=p.byte(0x09EF), Flags=p.byte(0x09E9))
    return data


def finish(p, data):
    data.update(NextResident=p.byte(0x1F64), NextCursor=p.byte(0xA4), NextQueue=p.byte(0x09D3))
    if data["Queue"] != data["NextQueue"]:
        data["Command"] = p.word(0x09A2 + data["Queue"])


def project(trace, result, clocks, other):
    frost = trace.frost
    if (not frost.calls or frost.active or "Wrappers" not in result or
            "Terrain" not in result or "Visibility" not in result):
        return None
    calls = [w for w in result["Wrappers"]["Calls"] if w["Pool"] == 0 and w["Entry"] == 0x01A672]
    if len(frost.calls) != len(calls):
        return None
    services = {"Window": trace.visibility.calls}
    if "Contacts" in result["Terrain"]:
        services["Contact"] = trace.contacts
    if "Motion" in result:
        services["Move"] = trace.motion.calls
    if "Display" in result:
        services["Tick"] = [r for r in trace.display.calls if r[2] == "Ticks"]

    records = []
    for start, end, page, before, after, _ in frost.calls:
        row = frost.windups.get(start)
        if not row or "Material" not in row or trace[end-1] != 0x01A9DD:
            continue
        launch = not before[1]
        if launch:
            if row["Material"] in (13, 14):
                continue
        elif (before[57] or 2 <= before[56] < 128 or row["Material"] >= 0x33 or
              before[22] != 16 or 0x01A790 in trace[start:end]):
            continue
        # A direct material read precedes the independent contact call.
        # Keep the latter's indexed queries with their existing owner.
        spans = [(name, k, a, b) for name, group in services.items()
                 for k, (a, b, *_) in enumerate(group) if start <= a and b <= end]
        spans.extend(("Query", k, i, trace.index(0x04BEBF, i+1, end)+1)
                     for k, (i, direct, *_) in enumerate(trace.terrain) if start <= i < end and direct)
        links = {name: k for name, k, _, _ in spans}
        expected = {"Window", "Query"} if launch else {"Window", "Query", "Contact", "Move", "Tick"}
        if links.keys() != expected or len(spans) != len(expected):
            continue
        if not launch:
            flags = services["Tick"][links["Tick"]][3]["After"]["Flags"]
            if flags not in (0, 1, 2, 128) or services["Contact"][links["Contact"]][2]["Flags"] & 3:
                continue
        other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for _, _, a, b in spans)
        records.append(dict(row, Page=page, Before=b64encode(before).decode("ascii"),
                            After=b64encode(after).decode("ascii"), **links))
    if records:
        previous = len(result.get("Shields", {}).get("Calls", []))
        return dict(Calls=records, Skipped=len(calls)-previous-len(records), Other=other)
