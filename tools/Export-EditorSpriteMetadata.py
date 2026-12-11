"""Export declarative legacy frame declarations; never run a gameplay precache method.

Run from the repository: python tools/Export-EditorSpriteMetadata.py
Native roster art is read directly from its existing embedded data by the editor.
"""
import json
import pathlib
import re

root = pathlib.Path(__file__).resolve().parent.parent
records = []
for base in ("XSharp", "XSharp.Enemies.X1", "XSharp.Enemies.X2", "XSharp.Bosses.X1"):
    for source in sorted((root / base).rglob("*.cs")):
        if "obj" in source.parts or "bin" in source.parts:
            continue
        text = source.read_text(encoding="utf-8-sig")
        if "CreateSpriteSheet(" not in text or "AddFrameSquence(" not in text:
            continue
        namespace = re.search(r"namespace\s+([\w.]+)", text)
        actor = re.search(r"(?:public|internal)\s+(?:sealed\s+|abstract\s+)?class\s+(\w+)", text)
        if not namespace or not actor:
            continue
        sequence = re.search(r'AddFrameSquence\("Idle"\)', text) or re.search(r'AddFrameSquence\("([^"]+)"', text)
        if not sequence:
            continue
        frame = re.search(r"\.AddFrame\(([^;]+)\);", text[sequence.end():])
        texture = re.search(r"CreateImageTextureFromEmbeddedResource\(([^;]+)\)", text)
        if not frame or not texture:
            continue
        args = [a.strip() for a in frame[1].split(",")]
        if len(args) < 6 or not all(re.fullmatch(r"-?\d+", a) for a in args[:6]):
            continue
        between = text[sequence.end():sequence.end() + frame.start()]
        origin = re.search(r"OriginOffset\s*=\s*([^;]+)", between)
        palette = re.search(r"PrecachePalette\([^,]+,\s*([\w.]+)\)", text)
        px, py = int(args[0]), int(args[1])
        origin_text = origin[1] if origin else ""
        local = re.fullmatch(r"-([\w]+)\.Mins", origin_text)
        if local:
            box = re.search(r"var\s+" + re.escape(local[1]) + r"\s*=\s*new Box\(Vector.NULL_VECTOR,\s*(?:new Vector)?\((-?\d+),\s*(-?\d+)\)", text)
            if box:
                px -= int(box[1]); py -= int(box[2]); origin_text = ""
        records.append({"type": namespace[1] + "." + actor[1], "assembly": base,
                        "resource": re.findall(r'"([^"]+)"', texture[1])[-1],
                        "x": int(args[2]), "y": int(args[3]), "width": int(args[4]), "height": int(args[5]),
                        "pivotX": px, "pivotY": py,
                        "origin": origin_text, "palette": palette[1] if palette else "",
                        "source": source.relative_to(root).as_posix(), "sequence": sequence[1] if sequence.lastindex else "Idle"})
        if actor[1] == "AxeMax":
            for name in ("TrunkBase", "TrunkIdle"):
                start = re.search(r'AddFrameSquence\("' + name + r'"\)', text)
                part = re.search(r"\.AddFrame\(([^;]+)\);", text[start.end():])
                args2 = [int(a.strip()) for a in part[1].split(",")[:6]]
                origin2 = re.search(r"OriginOffset\s*=\s*([^;]+)", text[start.end():start.end() + part.start()])
                record = dict(records[-1])
                record.update(type=namespace[1] + "." + actor[1] + ":" + name, x=args2[2], y=args2[3], width=args2[4], height=args2[5], pivotX=args2[0], pivotY=args2[1], origin=origin2[1], sequence=name)
                records.append(record)

# Native atlas replacement invalidates hand-cropped legacy coordinates. Read
# audited initial selectors from the same OAM/script receipt as the runtime art.
from editor_sprite_metadata import native_preview, merge_previews
for actor, manifest, image, selector, sequence in (
    ("Flammingle/Flammingle.cs", "flammingle-art.json", "Flammingle.png", 1, "Idle"),
    ("Spiky.cs", "spiky-art.json", "Spiky.png", 0, "Wheeling"),
    ("Jamminger.cs", "jamminger-art.json", "Jamminger.png", 0, "Idle"),
    ("AxeMax/AxeMax.cs", "axemax-art.json", "AxeMax.png", 5, "Idle"),
    ("RayBit/RayBit.cs", "raybit-art.json", "RayBit.png", 5, "Idle"),
    ("Tombot/Tombot.cs", "tombot-art.json", "Tombot.png", 0, "LiftOff"),
    ("Snowball/Snowball.cs", "snowball-art.json", "Snowball.png", 0, "Small"),
    ("SnowShooter/SnowShooter.cs", "snow-shooter-art.json", "Snow Shooter.png", 1, "Idle"),
):
    record = native_preview(root, "XSharp/Engine/Entities/Enemies/"+actor,
        "docs/enemies/native/"+manifest, "XSharp/Assets/Sprites/Enemies/X1/"+image, selector, sequence)
    records = [row for row in records if row["type"] != record["type"]]
    records.append(record)

# Composite base/log previews use their own native selectors, not old atlas crops.
for selector,sequence in ((2,"TrunkBase"),(3,"TrunkIdle")):
    record=native_preview(root,"XSharp/Engine/Entities/Enemies/AxeMax/AxeMax.cs",
        "docs/enemies/native/axemax-art.json","XSharp/Assets/Sprites/Enemies/X1/AxeMax.png",selector,sequence)
    record["type"]+=":"+sequence
    records=[row for row in records if row["type"]!=record["type"]]
    records.append(record)

# Pickups share the weapon sheet; their first stationary frame is declared in Weapon.cs.
# Parse those declarations too rather than duplicating sprite coordinates in the editor.
weapon = root / "XSharp/Engine/Entities/Weapons/Weapon.cs"
text = weapon.read_text(encoding="utf-8-sig")
for actor, sequence_name in (("SmallHealthRecover", "SmallHealthRecoverIdle"),
                             ("BigHealthRecover", "BigHealthRecoverIdle"),
                             ("SmallAmmoRecover", "SmallAmmoRecover"),
                             ("BigAmmoRecover", "BigAmmoRecover"), ("LifeUp", "LifeUp"),
                             ("HeartTank", "HeartTank"), ("SubTankItem", "SubTank")):
    sequence = re.search(r'AddFrameSquence\("' + sequence_name + r'"\)', text)
    frame = re.search(r"\.AddFrame\(([^;]+)\);", text[sequence.end():])
    args = [int(a.strip()) for a in frame[1].split(",")[:6]]
    between = text[sequence.end():sequence.end() + frame.start()]
    origin = re.search(r"OriginOffset\s*=\s*-([\w]+)\.Mins", between)
    box = re.search(r"var\s+" + origin[1] + r"\s*=\s*new Box\(Vector.NULL_VECTOR,\s*\((-?\d+),\s*(-?\d+)\)", text)
    records.append({"type": "XSharp.Engine.Entities.Items." + actor, "assembly": "XSharp.Assets.Common",
                    "resource": "Sprites.X.Weapons.png", "x": args[2], "y": args[3], "width": args[4], "height": args[5],
                    "pivotX": args[0] - int(box[1]), "pivotY": args[1] - int(box[2]), "origin": "", "palette": "",
                    "source": weapon.relative_to(root).as_posix(), "sequence": sequence_name})

target = root / "XSharpLevelEditor/Assets/Entities/LegacySprites.json"
if target.exists():
    existing = json.loads(target.read_text(encoding="utf-8-sig"))
    retained = {row["type"] for row in existing} - {row["type"] for row in records}
    records = merge_previews(existing, records)
    if retained:
        print("Retained legacy previews outside the current declarative parser: " + ", ".join(sorted(retained)))
target.parent.mkdir(parents=True, exist_ok=True)
target.write_text(json.dumps(records, indent=2) + "\n", encoding="utf-8")
print(f"Exported {len(records)} legacy frame declarations to {target}")

# The engine's old dispatch table also contains implemented actors outside the
# optional content rosters. Retain that exact dispatch as data, without invoking it.
engine_source = root / "XSharp/Engine/BaseEngine.cs"
engine = engine_source.read_text(encoding="utf-8-sig")
dispatch = engine[engine.index("public Sprite AddObjectEvent("):engine.index("private void OnBossDefeated(")]
placements = []
for match in re.finditer(r"0x([0-9A-Fa-f]+)\s+when CurrentGame == XSharp.Engine.Content.OriginalGame\.(X[123])\s*=>\s*(Add\w+)\(", dispatch):
    method = re.search(r"public EntityReference<(\w+)>\s+" + match[3] + r"\(", engine)
    if method:
        placements.append({"game": match[2], "id": int(match[1], 16), "actor": method[1],
                           "factory": match[3], "source": engine_source.relative_to(root).as_posix()})
placement_target = target.with_name("LegacyPlacements.json")
placement_target.write_text(json.dumps(placements, indent=2) + "\n", encoding="utf-8")
print(f"Exported {len(placements)} legacy native placement bindings to {placement_target}")
