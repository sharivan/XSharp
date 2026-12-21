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
    # 06:E06B, signed 8.8. Adjacent equal strengths share one volume.
    for target, y in [("upper_current", 1088), ("lower_current", 1152)]:
        for x, width, speed in [(3200, 128, -0.25), (3328, 256, -0.5), (3584, 128, -1),
                                (3712, 128, -2), (3840, 128, -4), (3968, 58, -8)]:
            origin = {"x": x, "y": y}
            entities.append({"ClassName": "trigger_push", "Properties": {
                "origin": origin, "targetname": target, "OnlyMoving": True, "Push": {"x": speed, "y": 0},
                "DisplaceAfterCamera": True, "ExcludedStates": "WallJump, WallSlide, GroundArmFiring",
                "Hitbox": {"origin": origin, "mins": {"x": 0, "y": 0}, "maxs": {"x": width, "y": 64}}}})
        # The importer emits group 3 using the same terrain tables as the
        # other groups. Only the current shutdown is specific to this map.
        motor = target + "_motor"
        receiver, = [e for e in entities if e["ClassName"] == "func_breakable"
                     and e["Properties"].get("targetname") == motor]
        for event, suffix in (("OnBreak", ""), ("OnRestoreBroken", "/restore")):
            action, = [o for o in receiver["Outputs"] if o["input"] == "Apply" and o["output"] == event]
            key_id = str(uuid.uuid5(uuid.NAMESPACE_URL, "xsharp/X3/04/" + motor + suffix))
            receiver["Outputs"] = [o for o in receiver["Outputs"] if o["id"] != key_id]
            receiver["Outputs"].insert(receiver["Outputs"].index(action), {
                # 39:BB9F observes the flag before 07:BA99 commits the map.
                "id": key_id, "output": "OnRestoreDestruction" if suffix else event,
                "target": target, "input": "Disable", "parameter": ""})
    # $39:BBF2 is one camera-driven emitter, independent of player contact.
    entities = [e for e in entities if e["ClassName"] != "env_current_particles"
                or e["Properties"].get("targetname") != "dam_current_particles"]
    entities.append({"ClassName": "env_current_particles", "Properties": {
        "origin": {"x": 3328, "y": 1152}, "targetname": "dam_current_particles",
        "MinimumPlayerX": 3008, "MaximumPlayerX": 4352,
        "UpperCurrent": "upper_current", "LowerCurrent": "lower_current"}})
    entries[key] = json.dumps(entities).encode()
