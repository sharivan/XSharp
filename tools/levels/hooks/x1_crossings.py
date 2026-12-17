"""Attach editable callbacks for X1 type 2/04 actions without a native controller."""
import json
import uuid

# 81:F976 backward, 81:F98E forward. 86:E45B selects the X axis for all of these.
# Entering a group twice must be idempotent (multiple lines in one column).
ACTIONS = {
    3: ("RemoveFirstGroup", "CreateFirstGroup"),
    4: ("CreateFirstGroup", "RemoveFirstGroup"),
    5: ("RemoveSecondGroup", "CreateSecondGroup"),
    6: ("CreateSecondGroup", "RemoveSecondGroup"),
    7: ("RemoveFortressGroup", "CreateFortressGroup"),
    8: ("CreateFortressGroup", "RemoveFortressGroup"),
    9: ("RemoveFortressGroup", "CreateFortressGroup"),
    10: ("CreateFortressGroup", "RemoveFortressGroup"),
    11: ("EnableFortressBlend", "DisableFortressBlend"),
}


def airport_points():
    # 83:EFFE and 86:DAB5..DAFA. Spawn in descending slot order.
    rectangle = "0,-1,512;1,0,64;0,1,512;-1,0,64"
    circuit = "0,-1,96;1,-1,128;1,0,64;0,1,224;-1,0,192"
    for x, y, start, frames, route in [
        (624, 1760, 4, 176, circuit), (640, 1600, 3, 160, circuit),
        (528, 1584, 1, 48, circuit), (448, 1760, 0, 96, circuit),
        (624, 1376, 2, 128, rectangle), (624, 1184, 2, 320, rectangle),
        (624, 992, 2, 512, rectangle), (560, 1120, 0, 128, rectangle),
        (560, 1312, 0, 320, rectangle), (560, 1504, 0, 512, rectangle)
    ]:
        yield {"ClassName": "point_path_platform", "Properties": {
            "origin": {"x": x, "y": y}, "targetname": "airport_circuit",
            "Route": route, "StartSegment": start, "InitialFrames": frames, "DeckOffset": -13}}
    # 83:F1AA and 86:DB03..DB45. Slot 11 reads the next table's first word.
    lifts = [(1968, 728), (2048, 768), (2128, 864), (2224, 848), (2304, 832),
             (2624, 800), (2720, 800), (2816, 832), (2912, 800), (3024, 800),
             (3120, 848), (728, 2)]
    for i in reversed(range(len(lifts))):
        x, y = lifts[i]
        yield {"ClassName": "point_path_platform", "Properties": {
            "origin": {"x": x, "y": y}, "targetname": "airport_lifts",
            "Route": "0,-1,128;0,0,30;0,1,128;0,0,30",
            "StartSegment": 2 if i % 2 else 0, "InitialFrames": 62 if i == 11 else 64}}


def fortress_points(level):
    if level == "X1/09":
        # 83:F28C and 86:DB66..DB97. Preserve fractional overshoot across the pause.
        for center, y, offset, speed in reversed([
            (1392, 2432, 0, -1.5), (1488, 2372, 16, 1.5),
            (1584, 2312, 0, -1.125), (1464, 2240, -16, 1.125),
            (1360, 2172, -32, 1.5), (1456, 2104, 0, 1.5), (1552, 2048, 8, 1.125)
        ]):
            dx = abs(speed)
            yield {"ClassName": "point_path_platform", "Properties": {
                "origin": {"x": center + offset, "y": y}, "targetname": "fortress_platforms",
                "Route": f"-{dx},0,x{center-64};0,0,64;{dx},0,x{center+64};0,0,64",
                "StartSegment": 0 if speed < 0 else 2, "DeckOffset": 0, "DeckHalfHeight": 11}}
    elif level == "X1/10":
        # 83:F369 and 86:DBA0..DBB1. The two mirrored routes reverse horizontal steps.
        for x, y, start, dx in [(720, 1669, 2, -1), (672, 1685, 0, -1), (560, 1717, 3, 1)]:
            yield {"ClassName": "point_path_platform", "Properties": {
                "origin": {"x": x, "y": y}, "targetname": "fortress_platforms",
                "Route": f"0,-1,64;{dx},0,64;0,1,64;{-dx},0,64",
                "StartSegment": start, "DeckOffset": -13}}


def apply(entries, repo):
    level = json.loads(entries["level.json"])["id"]
    events = [e for e in json.loads(entries["events/native.json"])
              if e["type"] == 2 and e["id"] == 4 and e["subtype"] in ACTIONS]
    if not events:
        return
    entities = json.loads(entries["entities/entities.json"])
    if level == "X1/05":
        entities.extend(airport_points())
    entities.extend(fortress_points(level))
    script_id = level + "/crossings"
    target = "$level.crossings"
    entities.append({"ClassName": "logic_script",
                     "Properties": {"script": script_id, "targetname": target, "thinkfunction": ""}})
    if level == "X1/11":
        # 86:EC82 applies two video register pairs before the ordinary camera bounds.
        lock, = [e for e in entities if e["ClassName"] == "trigger_camera_lock" and
                 int(e["Properties"]["boudingBox"]["origin"]["x"]) == 1664 and
                 int(e["Properties"]["boudingBox"]["origin"]["y"]) == 656]
        lock["Properties"]["targetname"] = "fortress_blend_lock"
        lock.setdefault("Outputs", []).append({
            "id": str(uuid.uuid5(uuid.NAMESPACE_URL, "xsharp/X1/11/fortress_blend_lock")),
            "output": "TriggerEvent", "target": target, "input": "CallScriptFunction",
            "parameter": "EnableFortressBlend"})
        entities.append({"ClassName": "env_foreground_blend", "Properties": {
            "targetname": "fortress_blend", "BlendUpperBackground": True, "Active": False}})
    functions = set()
    for event in events:
        x, y = event["x"], event["y"]
        name = f"crossing_{x}_{y}"
        connections = []
        for output, function in zip(("OnBackward", "OnForward"), ACTIONS[event["subtype"]]):
            functions.add(function)
            key = f"xsharp/{level}/{name}/{output}"
            connections.append({"id": str(uuid.uuid5(uuid.NAMESPACE_URL, key)), "output": output,
                                "target": target, "input": "CallScriptFunction", "parameter": function})
        entities.append({"ClassName": "trigger_player_crossing",
                         "Properties": {"origin": {"x": x, "y": y}, "targetname": name,
                                        "orientation": "Vertical"}, "Outputs": connections})
    manifest = json.loads(entries.get("scripts/scripts.json", b"[]"))
    path = "scripts/Crossings.lua"
    manifest.append({"id": script_id, "language": "lua", "file": path})
    source = repo / "tools/levels/hooks" / level / "Crossings.lua"
    if source.is_file():
        entries[path] = source.read_bytes()
    else:
        entries[path] = "".join(f"function {name}()\n    -- Pending native action\nend\n\n"
                                for name in sorted(functions)).encode()
    entries["scripts/scripts.json"] = json.dumps(manifest).encode()
    entries["entities/entities.json"] = json.dumps(entities).encode()
