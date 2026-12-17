"""X2 checkpoint byte 3 and type 2 events 1C/1D select local debris material."""
import json
import uuid


def apply(entries, repo):
    level = json.loads(entries["level.json"])["id"]
    if not level.startswith("X2/"):
        return
    target = "x2_debris"
    key = "entities/entities.json"
    entities = [e for e in json.loads(entries[key])
                if not e["Properties"].get("targetname", "").startswith(target + "_native_")]
    points = json.loads(entries["checkpoints/checkpoints.json"])
    materials = {p["id"]: bytes.fromhex(p["nativeRecord"])[3] for p in points}
    settings = target + "_native_material"
    entities.append({"ClassName": "env_debris_material", "Properties": {
        "targetname": settings,
        "CheckpointMaterials": ",".join(str(materials[i]) for i in range(len(points)))}})
    for event in json.loads(entries["events/native.json"]):
        if event["type"] != 2 or event["id"] not in (0x1C, 0x1D):
            continue
        x, y = event["x"], event["y"]
        orientation = "Vertical" if event["id"] == 0x1C else "Horizontal"
        name = f"{target}_native_{orientation}_{x}_{y}"
        outputs = []
        for side, shift in (("OnForward", 0), ("OnBackward", 4)):
            outputs.append({"id": str(uuid.uuid5(uuid.NAMESPACE_URL, f"xsharp/{level}/{name}/{side}")),
                            "output": side, "target": settings, "input": "SetMaterial",
                            "parameter": str((event["subtype"] >> shift) & 15)})
        entities.append({"ClassName": "trigger_player_crossing", "Properties": {
            "targetname": name, "origin": {"x": x, "y": y}, "orientation": orientation},
            "Outputs": outputs})
    entries[key] = json.dumps(entities).encode()
