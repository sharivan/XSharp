"""Apply reviewed X2 breakable presets from the same data embedded by C#.

Pending actor families are intentionally not inferred from their visual name or
terrain material. Adding a reviewed profile updates every X2 stage on regeneration.
"""
import json


def apply(entries, repo):
    metadata=json.loads(entries["level.json"])
    if metadata["game"]!="X2":
        return
    catalog=json.loads((repo/"tools/levels/x2-breakables.json").read_text(encoding="utf-8"))
    if metadata.get("sourceSha1")!=catalog["sourceSha1"]:
        raise ValueError("Unreviewed X2 breakable source revision")
    profiles={p["actor"]:p for p in catalog["profiles"]}
    def preset(actor, variant):
        profile=profiles[actor]
        result=dict(profile["properties"])
        if "variants" in profile:
            overrides=profile["variants"].get(str(variant))
            if overrides is None:
                raise ValueError(f"Unreviewed native breakable variant: {actor}/{variant}")
            result.update(overrides)
        return result
    positions={(r["x"],r["y"]):preset(r["id"],r["subtype"]) for r in json.loads(entries.get("events/native.json",b"[]"))
               if r["type"]==3 and r["id"] in profiles}
    entities=json.loads(entries["entities/entities.json"])
    for entity in entities:
        properties=entity["Properties"]
        if entity["ClassName"]=="original_object" and properties.get("id") in profiles:
            rules=preset(properties["id"],properties.get("subid",0))
            properties.pop("id",None)
            properties.pop("subid",None)
            properties.update(rules)
            entity["ClassName"]="func_breakable"
        elif entity["ClassName"]=="func_breakable":
            origin=properties.get("origin",{})
            rules=positions.get((float(origin.get("x",-1)),float(origin.get("y",-1))))
            if rules is not None:
                properties.update(rules)
    entries["entities/entities.json"]=(json.dumps(entities,indent=2)+"\n").encode("utf-8")
