"""X3/04 event 0E markers all activate one current field (39:BB61)."""
import json
import uuid


def apply(entries, repo):
    markers = [(e["x"], e["y"]) for e in json.loads(entries["events/native.json"])
               if e["type"] == 2 and e["id"] == 14]
    if sorted(markers) != [(x, y) for x in (3328, 4032) for y in (640, 896, 1152, 1408)]:
        raise ValueError("Unexpected X3/04 current activation sites")
    groups = [e for e in json.loads(entries["events/native.json"]) if e["type"] == 2 and e["id"] == 12]
    if len(groups) != 1 or groups[0]["subtype"] != 3:
        raise ValueError("Unexpected X3/04 current controllers")
    key = "entities/entities.json"
    entities = [e for e in json.loads(entries[key]) if e["ClassName"] != "trigger_push"
                or e["Properties"].get("targetname") not in ("upper_current", "lower_current")]
    entities = [e for e in entities if e["ClassName"] not in ("func_breakable", "env_map_patch")
                or e["Properties"].get("targetname") not in ("upper_current_motor", "lower_current_motor", "upper_current_motor_patch", "lower_current_motor_patch")]
    # 06:E06B, signed 8.8. Adjacent equal strengths share one volume.
    for target, y in [("upper_current", 1088), ("lower_current", 1152)]:
        for x, width, speed in [(3200, 128, -0.25), (3328, 256, -0.5), (3584, 128, -1),
                                (3712, 128, -2), (3840, 128, -4), (3968, 58, -8)]:
            origin = {"x": x, "y": y}
            entities.append({"ClassName": "trigger_push", "Properties": {
                "origin": origin, "targetname": target, "OnlyMoving": True, "Push": {"x": speed, "y": 0},
                "Hitbox": {"origin": origin, "mins": {"x": 0, "y": 0}, "maxs": {"x": width, "y": 64}}}})
        # 06:BF61/71 and foreground patch 05:EB58, relative to the motor center.
        motor = target + "_motor"
        writes = [(-32, -16, 0), (-32, 0, 0)]
        writes.extend((-16, dy, 0) for dy in (-32, -16, 0, 16))
        writes.extend((0, -32 + i * 16, 13 + i) for i in range(4))
        entities.append({"ClassName": "func_breakable", "Properties": {
            "origin": {"x": 4048, "y": y + 32}, "targetname": motor,
            "StartingHealth": 15, "AcceptedWeapons": "ride_armor", "WeaponDamage": "ride_armor=16",
            "RejectedWeapons": "Reflect", "KillOnOffscreen": False,
            "Bounds": {"origin": {"x": 0, "y": 0}, "mins": {"x": -16, "y": -32}, "maxs": {"x": 16, "y": 32}},
            "ReplaceMapOnBreak": False},
            "Outputs": [{"id": str(uuid.uuid5(uuid.NAMESPACE_URL, "xsharp/X3/04/" + motor)),
                         "output": "OnBreak", "target": target, "input": "Disable", "parameter": ""},
                        {"id": str(uuid.uuid5(uuid.NAMESPACE_URL, "xsharp/X3/04/" + motor + "_patch")),
                         "output": "OnBreak", "target": motor + "_patch", "input": "Apply", "delay": 4 / 60}]})
        entities.append({"ClassName": "env_map_patch", "Properties": {
            "origin": {"x": 4048, "y": y + 32}, "targetname": motor + "_patch",
            "MapReplacements": ";".join(f"{dx},{dy},{tile}" for dx, dy, tile in writes)}})
    entries[key] = json.dumps(entities).encode()
