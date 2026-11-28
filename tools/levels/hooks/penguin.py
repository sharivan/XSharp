"""Reapply authored Penguin logic from editable source after native extraction."""
import json


def apply(entries, repo):
    source = repo / "Examples/ChillPenguin/ChillPenguin.xproject"
    project = json.loads(source.read_text(encoding="utf-8-sig"))
    metadata = json.loads(entries["level.json"])
    metadata["music"] = project["metadata"]["music"]
    entries["level.json"] = json.dumps(metadata).encode()
    entities = json.loads(entries["entities/entities.json"])
    entities = [e for e in entities if not (e["ClassName"] == "logic_script" and e["Properties"].get("targetname") == "$penguin.level")]
    for entity in project["entities"]:
        if entity["className"] == "logic_script":
            if entity.get("outputs"):
                raise ValueError("Penguin script outputs require an explicit import policy")
            entities.append({"ClassName": "logic_script", "Properties": entity["properties"]})
    entries["entities/entities.json"] = json.dumps(entities).encode()
    for asset in project["assets"]:
        if asset["entry"].startswith("scripts/"):
            path = (source.parent / asset["file"]).resolve()
            if not path.is_relative_to(source.parent.resolve()):
                raise ValueError("Script asset escapes Penguin example directory")
            entries[asset["entry"]] = path.read_bytes()
