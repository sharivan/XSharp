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


def apply(entries, repo):
    level = json.loads(entries["level.json"])["id"]
    events = [e for e in json.loads(entries["events/native.json"])
              if e["type"] == 2 and e["id"] == 4 and e["subtype"] in ACTIONS]
    if not events:
        return
    entities = json.loads(entries["entities/entities.json"])
    script_id = level + "/crossings"
    target = "$level.crossings"
    entities.append({"ClassName": "logic_script",
                     "Properties": {"script": script_id, "targetname": target, "thinkfunction": ""}})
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
