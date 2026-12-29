"""Supply the Body capsule properties for dynamic admission by room $1D.

Actor $4D has no placement in the event stream. Objects-only packages keep
proximity admission when the X1 boss module is absent.
"""
import json


def apply(entries, repo):
    entities = json.loads(entries["entities/entities.json"])
    if any(e["ClassName"] == "func_capsule" and e["Properties"].get("Game") == "X1" for e in entities):
        return
    receipt = json.loads((repo / "docs/parity/x1-capsule-world-source.json").read_text())
    source = next(s for s in receipt["stages"] if s["stage"] == 2)
    entities.append({"ClassName": "func_capsule", "Properties": {
        "Game": "X1", "Part": "Body", "origin": {"x": source["x"], "y": source["y"]},
        "CameraTarget": None, "targetname": "$chameleon.body-capsule"}})
    entries["entities/entities.json"] = json.dumps(entities).encode()
