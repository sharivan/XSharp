"""Expose the reviewed Body capsule while the RT-55J room controller is pending.

The native room event creates this actor after its miniboss sequence, rather
than listing actor4D in the event stream. Keep this temporary availability hook
regenerable; replace its admission with that room's output when implemented.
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
