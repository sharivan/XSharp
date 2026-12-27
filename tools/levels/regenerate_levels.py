"""Regenerate native levels through LevelImporter and versioned per-stage hooks.

All selected packages are extracted and validated in staging before publication.
No ROM, audio/video device, or preexisting generated package is needed by a hook.
"""
import argparse
from collections import Counter
import hashlib
import importlib.util
import io
from itertools import product, zip_longest
import json
import os
from pathlib import Path
import subprocess
import tempfile
from uuid import UUID
import zipfile
import generated_sources
from hooks import x1_crossings
from palette_programs import validate_palette_programs
from scenery_programs import validate_scenery_programs

ROOT = Path(__file__).resolve().parents[2]
CONFIG = Path(__file__).with_name("native-levels.json")


def run(command):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True)
    if result.returncode:
        raise RuntimeError("Command failed: " + " ".join(map(str, command)) + "\n" + result.stdout + result.stderr)


def write_package(path, entries):
    with zipfile.ZipFile(path, "w", compression=zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for name, data in sorted(entries.items()):
            if name.endswith(".xlevel"):
                with zipfile.ZipFile(io.BytesIO(data)) as nested:
                    nested_entries = {entry: nested.read(entry) for entry in nested.namelist()}
                buffer = io.BytesIO()
                write_package(buffer, nested_entries)
                data = buffer.getvalue()
            info = zipfile.ZipInfo(name, date_time=(1980, 1, 1, 0, 0, 0))
            info.compress_type = zipfile.ZIP_DEFLATED
            archive.writestr(info, data)


def apply_hooks(entries, identity, config, repo=ROOT):
    hooks=config.get("hooks", {})
    for name in hooks.get(identity.split("/")[0]+"/*", [])+hooks.get(identity, []):
        path = (CONFIG.parent / "hooks" / name).resolve()
        if not path.is_relative_to((CONFIG.parent / "hooks").resolve()):
            raise ValueError("Hook escapes the versioned hook directory")
        spec = importlib.util.spec_from_file_location("xsharp_level_hook", path)
        module = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(module)
        module.apply(entries, repo)


# Hash the decoded X1 scene copies, X3 directory substitutions and Vile gate,
# including both map IDs, so a stale importer cannot silently publish base geometry.
FOREGROUND_VARIANTS = {
    ("X3", 11): "a2cf83b6c7a8b1bbc922fa5bb0a151748c7f58e3fc729a8c69eef428d2ddf21d",
    ("X3", 10): "da081ed100392f75cf69bd3bfd5f298e2cd3505bcc94c78ec589cf879413f765",
    ("X1", 2): "a8559e24c575aa357f78f5d3cf851f843cc81105786c0d0ec1f81139ae79bf8d",
    ("X1", 4): "cfab6011b9d940f773f0ba12718da6ed3e092754dc0c7147ffde0846ebf8e473",
    ("X1", 6): "4ccc0b2a71c5ced251f5057499d8bdc313d95b789cb43fa385728208622f2546",
    ("X3", 6): "799b4ac664a50d342a16c315eb5f9d4502aa6f4ae10f5f73d2e4ecc3604824a8",
    ("X3", 2): "c53e5dc9fc20c90619bf1f0f02a0e868c0d6f32d51c6ba74d15e816ee74ef310",
    ("X3", 3): "de016cb0501610717335a940736415fbdac650c1d0df40f63206c834908585aa",
}


def validate_foreground_variants(entries, game, stage):
    expected = FOREGROUND_VARIANTS.get((game, stage))
    if expected:
        variants = json.loads(entries.get("layouts/variants.json", "[]"))
        canonical = json.dumps(variants, sort_keys=True, separators=(",", ":")).encode()
        if hashlib.sha256(canonical).hexdigest() != expected:
            raise ValueError(f"{game}/{stage:02} missing or changed foreground variant")


def event_source_entries(source):
    return {"events/native.json": json.dumps(source["events"]).encode(),
            "entities/entities.json": json.dumps(source["entities"]).encode(),
            **{key: json.dumps(value).encode() for key, value in source["animations"].items()}}


def stage_events(path):
    """Return event-specific entries for a native ID, independent of shared stage geometry."""
    if path.parent.name == "X3" and path.stem == "14":
        with zipfile.ZipFile(path.with_name("11.xlevel")) as archive:
            source = json.loads(archive.read("events/vile-alive.json"))
        return event_source_entries(source)
    with zipfile.ZipFile(path) as archive:
        return {n: archive.read(n) for n in archive.namelist()
                if n.startswith("animations/") or n in ("events/native.json", "entities/entities.json")}


def validate_doppler_ii(native, entities, stage):
    # Both maps have a door at the same point, but $07's high subtype bit
    # switches it from the final entrance to an intermediate passage.
    doors = sorted((e["x"], e["y"], bool(e["subtype"] & 0x80))
                   for e in native if e["type"] == 0 and e["id"] == 7)
    exported = sorted((float(p["origin"]["x"]), float(p["origin"]["y"]), p.get("secondDoor", False))
                      for p in (e["Properties"] for e in entities if e["ClassName"] == "boss_door"))
    if exported != doors or sum(final for _, _, final in doors) != 1:
        raise ValueError(f"Doppler II door mismatch in X3/{stage}")

    # $49 is the separate fortress encounter, not Doppler II's $63.
    bosses = {0x49, 0x4A, 0x63}
    records = [(e["id"], e["x"], e["y"]) for e in native if e["type"] == 3 and e["id"] in bosses]
    actors = [(p["id"], float(p["origin"]["x"]), float(p["origin"]["y"]))
              for p in (e["Properties"] for e in entities if e["ClassName"] == "original_object")
              if p["id"] in bosses]
    expected = 0x4A if stage == 11 else 0x63
    if records != actors or len(records) != 1 or records[0][0] != expected:
        raise ValueError(f"Doppler II encounter mismatch in X3/{stage}")


RESOURCE_AXES = ("objectTile", "backgroundTile", "palette")
SPLITTER_AXES = {"objecttile": "objectTile", "object_tile": "objectTile",
                 "backgroundtile": "backgroundTile", "background_tile": "backgroundTile", "palette": "palette"}


def splitter_axis(value):
    # Match LevelEntityLoader without rewriting the authored property.
    axis = SPLITTER_AXES.get(value.strip().lower()) if isinstance(value, str) else None
    if axis is None:
        raise ValueError(f"Dynamic splitter has an unknown property: {value!r}")
    return axis


def validate_resource_index(identity, metadata, index, checkpoints, entities, native):
    """LevelWriter.RequiredResourceStates exports the full product for each native route."""
    label = f"{identity} resource index"
    if not isinstance(index, list):
        raise ValueError(f"{label} is missing or invalid")
    axes = {key: set() for key in RESOURCE_AXES}

    def select(key, value):
        if type(value) is not int or not 0 <= value <= 255:
            raise ValueError(f"{label} has an invalid {key} selector: {value!r}")
        axes[key].add(value)
        return value

    def state(row):
        return tuple(select(key, row.get(key, 0)) for key in RESOURCE_AXES)

    # Several states can share one snapshot. A null path uses base graphics,
    # and LevelPackage always exposes the default even without an explicit row.
    available = set()
    for row in index:
        if not isinstance(row, dict) or "path" not in row:
            raise ValueError(f"{label} has an invalid entry")
        key = state(row)
        if key in available:
            raise ValueError(f"{label} repeats state {key}")
        available.add(key)
    available.add(state(metadata))
    for checkpoint in checkpoints:
        state(checkpoint)
    for entity in entities:
        name, props = entity["ClassName"], entity["Properties"]
        if name == "trigger_change_dynamic_property":
            axis = splitter_axis(props["prop"])
            for direction in ("forward", "backward"):
                select(axis, props.get(direction))
        elif name == "env_parallax_plane" and props.get("BackgroundTileBank", -1) != -1:
            select("backgroundTile", props["BackgroundTileBank"])
        elif name == "logic_sea_attacker_spawner":
            # The spawner creates a palette splitter at runtime.
            axes["palette"].update((0, 1))
    # LevelWriter.AddOriginalEvent also reserves the encounter's object set.
    if identity == "X1/09" and any(e["type"] == 2 and e["id"] == 0x0C for e in native):
        axes["objectTile"].add(10)
    if identity == "X3/07" and any(e["type"] == 3 and e["id"] == 0x30 for e in native):
        axes["objectTile"].add(9)

    for key in product(*(sorted(axes[k]) for k in RESOURCE_AXES)):
        if key not in available:
            raise ValueError(f"{label} is missing state {key} (objectTile, backgroundTile, palette)")


def validate_background_transitions(native, entities, game, stage, checkpoints=()):
    label = f"{game}/{stage:02}"
    if label == "X1/05":
        name, page_x, page_y, modes = "airport_background", 1024, 0, "HalfX,Hold"
        rows = [(3, 576, 1280, 2), (3, 3440, 128, 0)]
        settings = {3: dict(BandMode="Vertical", MinimumY=1280, RiseAbove=True,
                            HideDuringRise=False, FollowMode="HalfX")}
    elif label == "X1/06":
        name, page_x, page_y, modes = "power_plant_background", 0, 1024, "Half,Half,Half"
        rows = [(13, 3008, 640, 0)]
        settings = {13: dict(BandMode="Vertical", MinimumY=768, MinimumX=2816, MaximumX=3104,
                             RiseAbove=False, HideDuringRise=True, FollowMode="Half")}
    elif label == "X2/02":
        name, page_x, page_y, modes = "greenhouse_background", 0, 1280, None
        rows = [(12, 1920, 640, 0), (12, 1920, 896, 0)]
        settings = {12: dict(MinimumX=1728, FirstX=2128, SecondX=2704, MaximumX=3008, MaximumY=1024)}
    else:
        name, page_x, page_y, modes = "desert_background", 0, 256, "Half,Half,Hold"
        if len(checkpoints) > 3:
            # Only the room controller's fourth record is playable. Its
            # scroll program $06:A4BF writes Hold even on a direct restart.
            if (len(checkpoints) != 4 or checkpoints[3].get("id") != 3 or
                    checkpoints[3].get("scroll") != 0x10 or not any(
                        e["type"] == 3 and e["id"] == 0x35 and e["subtype"] == 0 for e in native)):
                raise ValueError(f"{label} invalid arena checkpoint")
            modes += ",Hold"
        rows = [(14, 1536, 4784, 0), (14, 1696, 5312, 0), (15, 6112, 384, 0)]
        settings = {14: dict(BandMode="Horizontal", MinimumY=1152, FirstX=1600, SecondX=5936),
                    15: dict(BandMode="Vertical", MinimumY=256)}
    origins = [(e["id"], e["x"], e["y"], e["subtype"]) for e in native if e["type"] == 2 and e["id"] in settings]
    if origins != rows:
        raise ValueError(f"{label} background entrance table mismatch")
    receivers = [e for e in entities if e["ClassName"] == "env_background_follow"]
    if len(receivers) != 1 or receivers[0]["Properties"].get("targetname") != name:
        raise ValueError(f"{label} needs one named background receiver")
    if receivers[0]["Properties"].get("CheckpointModes") != modes:
        raise ValueError(f"{label} background checkpoint mode mismatch")
    # Each entrance observes the result of the receiver's preceding camera update.
    markers = [e for e in entities if e["ClassName"] == "env_background_transition"]
    if len(markers) != len(rows) or entities.index(receivers[0]) > entities.index(markers[0]):
        raise ValueError(f"{label} background receiver or controller order mismatch")
    for entry, (selector, _, _, seed) in zip(markers, rows):
        props = entry["Properties"]
        expected = dict(Target=name, HiddenTicks=0 if game == "X1" else 20, RisePixels=256, RiseStep=16, **settings[selector])
        if label == "X1/05":
            expected["InitialBand"] = "Following" if seed == 2 else "Rising"
        if any(not same_json(props.get(k), v) for k, v in expected.items()):
            raise ValueError(f"{label} background transition settings mismatch")
        for key, x in (("FirstPage", page_x), ("SecondPage", page_x + 256)):
            try:
                page = tuple(float(props[key][k]) for k in "xy")
            except (KeyError, TypeError, ValueError) as error:
                raise ValueError(f"{label} background transition {key} is invalid") from error
            if page != (x, page_y):
                raise ValueError(f"{label} background transition {key} mismatch")


def validate_marker_order(native, entities, game, stage, checkpoints=()):
    if game == "X3" and stage in (11, 14):
        validate_doppler_ii(native, entities, stage)
    # The scanner reserves type 2 slots in row order, even at identical coordinates.
    classes = {0: "trigger_camera_lock", 11: "trigger_checkpoint"}
    if game == "X3":
        classes.update({4: "trigger_background_scroll", 12: "logic_camera_group"})
        if stage == 2:
            classes[3] = "env_scrolling_overlay"
    elif game == "X2":
        classes.update(dict.fromkeys((28, 29), "trigger_player_crossing"))
        if stage in (2, 7):
            validate_background_transitions(native, entities, game, stage, checkpoints)
            classes.update(dict.fromkeys((12,) if stage == 2 else (14, 15), "env_background_transition"))
    if game == "X1":
        # The highway and fortress streams use the same source order. Earlier
        # X1 checkpoints can use other selectors and are validated separately.
        classes = {0: "trigger_camera_lock"}
        if stage in (5, 6):
            validate_background_transitions(native, entities, game, stage)
            classes[3 if stage == 5 else 13] = "env_background_transition"
        elif stage == 7:
            classes[30] = "logic_slide_cannon_spawner"
            placements = [(e["x"], e["y"], e["subtype"]) for e in native
                          if e["type"] == 2 and e["id"] == 30]
            if placements != [(1564, y, 1) for y in (1348, 1492, 1572, 1700, 1876, 2164, 2292, 2452)]:
                raise ValueError("X1/07 Slide Cannon event column is incomplete or out of order")
    else:
        classes.update(dict.fromkeys(range(21, 27), "trigger_change_dynamic_property"))
    expected = []
    for e in native:
        if e["type"] != 2 or e["id"] not in classes:
            continue
        detail = ()
        if e["id"] == 30:
            detail = (e["subtype"] != 0,)
        elif e["id"] in (28, 29):
            detail = ("vertical" if e["id"] == 28 else "horizontal",)
        elif e["id"] >= 21:
            detail = (RESOURCE_AXES[(e["id"] - 21) % 3],
                      "vertical" if e["id"] < 24 else "horizontal", e["subtype"] & 15, e["subtype"] >> 4)
        elif e["id"] == 11:
            detail = (e["subtype"] & 63,)
        expected.append((classes[e["id"]], e["x"], e["y"], *detail))

    actual = []
    for entry in entities:
        name = entry["ClassName"]
        if name not in classes.values():
            continue
        p = entry["Properties"]
        detail = ()
        if name == "trigger_camera_lock":
            box = p.get("boundingBox") or p["boudingBox"]
            marker = p.get("CameraEntryOffset")
            if not isinstance(marker, dict) or not {"x", "y"} <= marker.keys():
                raise ValueError(f"{game}/{stage:02} camera marker {len(actual)} requires CameraEntryOffset")
            point = [float(box["origin"][k]) + float(marker[k]) for k in "xy"]
        else:
            point = [float(p["origin"][k]) for k in "xy"]
            if name == "trigger_change_dynamic_property":
                detail = (splitter_axis(p["prop"]), p["orientation"], p["forward"], p["backward"])
            elif name == "trigger_checkpoint":
                detail = (p["id"],)
            elif name == "trigger_player_crossing":
                detail = (p["orientation"].lower(),)
            elif name == "logic_slide_cannon_spawner":
                if type(p.get("FacesRight")) is not bool or any(k.lower() == "subid" for k in p):
                    raise ValueError("X1/07 Slide Cannon direction requires a boolean FacesRight")
                detail = (p["FacesRight"],)
        actual.append((name, *point, *detail))
    if actual != expected:
        row = next((i for i, pair in enumerate(zip(expected, actual)) if pair[0] != pair[1]),
                   min(len(expected), len(actual)))
        raise ValueError(f"{game}/{stage:02} camera marker order mismatch at row {row}: "
                         f"expected {expected[row:row+1]}, got {actual[row:row+1]}")


def same_json(left, right):
    # Python equates false with 0 and true with 1. Runtime keyvalues do not.
    if isinstance(left, bool) or isinstance(right, bool):
        return left is right
    if isinstance(left, dict):
        return (isinstance(right, dict) and left.keys() == right.keys()
                and all(same_json(value, right[key]) for key, value in left.items()))
    if isinstance(left, list):
        return (isinstance(right, list) and len(left) == len(right)
                and all(same_json(a, b) for a, b in zip(left, right)))
    return left == right


def runtime_properties(entity):
    # ProjectCompiler materializes a missing anchor as (0,0) and writes numeric
    # coordinates instead of fixed-point strings. Normalize only that anchor.
    props = dict(entity["Properties"])
    if "boudingBox" in props and "boundingBox" not in props:
        props["boundingBox"] = props.pop("boudingBox")
    anchor = props
    if isinstance(props.get("boundingBox"), dict):
        anchor = props["boundingBox"] = dict(props["boundingBox"])
    origin = dict(anchor.get("origin") or {})
    for axis in "xy":
        value = origin.setdefault(axis, 0)
        if isinstance(value, str):
            origin[axis] = float(value)
    anchor["origin"] = origin
    return props


def read_guid(value, label):
    try:
        return UUID(str(value))
    except ValueError:
        raise ValueError(f"{label}: invalid GUID {value!r}") from None


def runtime_outputs(entity, label):
    # EntityOutput fills omitted defaults and serializes its Guid in D format.
    defaults = dict(parameter="", delay=0, once=False, maxFireCount=None, overrideParameter=False)
    return [defaults | output | {"id": read_guid(output.get("id"), f"{label} output {index}")}
            for index, output in enumerate(entity.get("Outputs", []))]


def validate_entity_roundtrip(original, rebuilt, identity):
    # Compare every row, including coincident actors and receivers selected by
    # GUID, wildcard or class. A targetname lookup cannot cover those bindings.
    for row, (before, after) in enumerate(zip_longest(original, rebuilt)):
        name = (before or after)["ClassName"]
        label = f"{identity} editable project changed {name} at entity {row}"
        if before is None or after is None:
            raise ValueError(f"{label}: expected {len(original)} entities, got {len(rebuilt)}")
        if name != after["ClassName"]:
            raise ValueError(f"{label}: class changed to {after['ClassName']}")
        if before.get("EditorClassName", name) != after.get("EditorClassName", name):
            raise ValueError(f"{label}: editor alias changed from {before.get('EditorClassName', name)} "
                             f"to {after.get('EditorClassName', name)}")
        # Import may assign a new ID only to a placement without one.
        if before.get("EditorId") and read_guid(before["EditorId"], label + " EditorId") != read_guid(
                after.get("EditorId"), label + " EditorId"):
            raise ValueError(f"{label}: EditorId changed")
        if not same_json(runtime_outputs(before, label), runtime_outputs(after, label)):
            raise ValueError(f"{label}: ordered output bindings changed")
        expected, actual = runtime_properties(before), runtime_properties(after)
        if not same_json(expected, actual):
            scope = "script output scope" if name == "logic_script" else "properties"
            raise ValueError(f"{label}: {scope} expected {expected}, got {actual}")


def same_snapshot(before, after):
    # write_package normalizes inner ZIP order, compression and timestamps.
    if before == after:
        return True
    with zipfile.ZipFile(io.BytesIO(before)) as left, zipfile.ZipFile(io.BytesIO(after)) as right:
        return (sorted(left.namelist()) == sorted(right.namelist())
                and all(left.read(path) == right.read(path) for path in left.namelist()))


def validate_editable_roundtrip(entries, compiled, identity):
    files = set(compiled.namelist())
    if "level.json" in entries:
        if "level.json" not in files:
            raise ValueError(f"{identity} editable project dropped level.json")
        expected, actual = json.loads(entries["level.json"]), json.loads(compiled.read("level.json"))
        for metadata in (expected, actual):
            metadata.pop("name", None)
            metadata.pop("authoring", None)
            metadata.setdefault("nativeControllers", True)
        for key in sorted(expected.keys() | actual.keys()):
            if key not in expected or key not in actual or not same_json(expected[key], actual[key]):
                raise ValueError(f"{identity} editable project changed level.json field {key}")
    # Checkpoints and native events carry selectors and activation bits that
    # are not recoverable from the corresponding entity keyvalues.
    checkpoints = "checkpoints/checkpoints.json"
    if not same_json(json.loads(entries.get(checkpoints, "[]")),
                     json.loads(compiled.read(checkpoints)) if checkpoints in files else []):
        raise ValueError(f"{identity} editable project changed {checkpoints}")
    bindings = {"events/native.json", "events/vile-alive.json", "resources/index.json",
                "layouts/variants.json", "layouts/palette-variant.json", "layouts/unresolved-map-words.json"}
    if identity == "X3/11" and "events/vile-alive.json" not in entries:
        raise ValueError(f"{identity} missing Doppler II event source")
    for path in sorted(set(entries) | files):
        if path.startswith("scripts/") and (
                path not in files or path not in entries or entries[path] != compiled.read(path)):
            raise ValueError(f"{identity} editable project changed script asset {path}")
        if (path in bindings or path.startswith("animations/")) and (
                path not in files or path not in entries or not same_json(json.loads(entries[path]), json.loads(compiled.read(path)))):
            raise ValueError(f"{identity} editable project changed {path}")
        if path.startswith("resources/") and path.endswith(".xlevel") and (
                path not in files or path not in entries or not same_snapshot(entries[path], compiled.read(path))):
            raise ValueError(f"{identity} editable project changed resource snapshot {path}")
    path = "entities/entities.json"
    if path not in entries or path not in files:
        raise ValueError(f"{identity} editable project missing {path}")
    validate_entity_roundtrip(json.loads(entries[path]), json.loads(compiled.read(path)), identity)


def validate_x3_background(stage, native, entities, checkpoints, image):
    """Check type 2/04 after marker order, including the shared stage's second stream.

    Regeneration supplies the revision-checked, unheadered image. Package-only
    callers can still check the persistent driver against the checkpoint bytes.
    See docs/levels/native-spatial-triggers.md, Background crossings.
    """
    label = f"X3/{stage:02} background"
    events = [e for e in native if e["type"] == 2 and e["id"] == 4]
    drivers = [e["Properties"] for e in entities if e["ClassName"] == "env_background_follow"]
    if len(drivers) != int(bool(events)):
        raise ValueError(f"{label} driver count disagrees with crossings")
    if not events:
        return
    modes = {2: "Half", 4: "Full", 12: "Hold", 14: "HalfX", 16: "HalfY"}
    try:
        expected = ",".join(modes[bytes.fromhex(c["nativeRecord"])[31]] for c in checkpoints)
    except (IndexError, KeyError, TypeError, ValueError) as error:
        raise ValueError(f"{label} checkpoint record is invalid") from error
    if not checkpoints or drivers[0].get("CheckpointModes") != expected:
        raise ValueError(f"{label} checkpoint modes disagree with native records")
    if image is None:
        return

    # $03:C473 reads the axis in data bank $86, but its indexed JSRs
    # resolve both dispatch tables and the signed offset writes in bank $03.
    lines = [e["Properties"] for e in entities if e["ClassName"] == "trigger_background_scroll"]
    for event, props in zip(events, lines, strict=True):
        index = event["subtype"]
        if not 0 <= index < 45:
            raise ValueError(f"{label} crossing selector out of range")
        axis = {5: "Vertical", 8: "Horizontal"}.get(image[0x35FBE + index])
        if not axis or props.get("Orientation") != axis:
            raise ValueError(f"{label} crossing {index:02X} has the wrong axis")
        for direction, table in (("Backward", 0x1F50C), ("Forward", 0x1F566)):
            pos = table + index * 2
            pc = 0x10000 + int.from_bytes(image[pos:pos + 2], "little")
            code = image[pc:pc + 20]
            if (pc < 0x18000 or len(code) != 20 or code[0] != 0xA9 or
                    code[3:7] != b"\x8d\xa2\x1e\xa9" or code[9:12] != b"\x8d\xa4\x1e" or
                    (code[12] != 0x60 and (code[12:15] != b"\xe2\x20\xa9" or
                                           code[16:] != b"\x8d\x99\x1e\x60"))):
                raise ValueError(f"{label} unexpected {direction} routine for {index:02X}")
            mode = "Unchanged" if code[12] == 0x60 else modes.get(code[15])
            expected = tuple(int.from_bytes(code[i:i + 2], "little", signed=True) for i in (1, 7))
            try:
                actual = tuple(float(props[direction + "Offset"][k]) for k in "xy")
            except (TypeError, KeyError, ValueError) as error:
                raise ValueError(f"{label} invalid {direction} offset for {index:02X}") from error
            if not mode or props.get(direction + "Mode") != mode or actual != expected:
                raise ValueError(f"{label} crossing {index:02X} changed its {direction} action")


def validate_event_placements(game, stage, native, entities, checkpoints, image, programs):
    # Preserve repeated placements, including coincident resource changes.
    expected_splitters = Counter(
        (e["x"], e["y"], RESOURCE_AXES[(e["id"] - 0x15) % 3],
         "vertical" if e["id"] < 0x18 else "horizontal", e["subtype"] & 15, e["subtype"] >> 4)
        for e in native if e["type"] == 2 and 0x15 <= e["id"] <= 0x1A)
    splitters = (e["Properties"] for e in entities if e["ClassName"] == "trigger_change_dynamic_property")
    actual_splitters = Counter(
        (float(p["origin"]["x"]), float(p["origin"]["y"]), splitter_axis(p["prop"]), p["orientation"], p["forward"], p["backward"])
        for p in splitters)
    if expected_splitters != actual_splitters:
        raise ValueError(f"Dynamic splitter mismatch in {game}/{stage:02}: "
                         f"missing {expected_splitters - actual_splitters}, extra {actual_splitters - expected_splitters}")
    validate_marker_order(native, entities, game, stage, checkpoints)
    if game == "X3":
        validate_x3_background(stage, native, entities, checkpoints, image)
    expected = sorted((e["x"], e["y"], f'animations/palette-{e["subtype"]:02X}.json')
                      for e in native if e["type"] == 1 and e["id"] == 0x33)
    if game == "X1" and stage == 10:
        expected += [(e["x"], e["y"], "animations/fortress-progress.json")
                     for e in native if e["type"] == 2 and e["id"] == 0x22]
        expected.sort()
    if game == "X2" and stage == 7:
        expected += [(e["x"], e["y"], "animations/palette-21.json")
                     for e in native if e["type"] == 1 and e["id"] == 0x32]
        expected.sort()
    if game == "X2" and stage == 8:
        expected += [(e["x"], e["y"], "animations/gator-sunset.json")
                     for e in native if e["type"] == 2 and e["id"] == 0x12]
        expected.sort()
    actors = (e["Properties"] for e in entities if e["ClassName"] == "env_palette_animation")
    actual = sorted((float(p["origin"]["x"]), float(p["origin"]["y"]), p["Program"]) for p in actors)
    if expected != actual:
        raise ValueError(f"Palette animation placements disagree with native events in {game}/{stage:02}")
    for _, _, program in expected:
        if program not in programs:
            raise ValueError("Missing extracted palette animation program: " + program)


def validate_x1_crossings(entries, stage, native, entities):
    """Check both directions against each original 2/04 event, including repeated X columns."""
    events = [e for e in native if e["type"] == 2 and e["id"] == 4 and e["subtype"] in x1_crossings.ACTIONS]
    lines = [e for e in entities if e["ClassName"] == "trigger_player_crossing"]
    label = f"X1/{stage:02} crossing"
    if len(lines) != len(events):
        raise ValueError(f"{label} count differs from the native event stream")
    if not events:
        return

    script_id = f"X1/{stage:02}/crossings"
    target = "$level.crossings"
    bindings = [e["Properties"].get("script") for e in entities
                if e["Properties"].get("targetname") == target and e["ClassName"] == "logic_script"]
    scripts = [s for s in json.loads(entries.get("scripts/scripts.json", "[]")) if s["id"] == script_id]
    if bindings != [script_id] or len(scripts) != 1 or scripts[0]["language"] != "lua":
        raise ValueError(f"{label} script binding is missing or ambiguous")
    source = entries.get(scripts[0]["file"], b"").decode("utf-8-sig")
    # A matching function name in a different scope is not sufficient.
    def check_action(row, output, function):
        actions = [o for o in row.get("Outputs", []) if o["output"] == output]
        if (len(actions) != 1 or actions[0]["target"] != target or actions[0]["input"] != "CallScriptFunction"
                or actions[0]["parameter"] != function or f"function {function}()" not in source):
            raise ValueError(f"{label} expected {output} to call {function} on {target}")

    for event, line in zip(events, lines):
        p = line["Properties"]
        if (not same_json(p["origin"], {"x": event["x"], "y": event["y"]})
                or p["orientation"].lower() != "vertical"):
            raise ValueError(f"{label} position, order or orientation differs from the native event stream")
        backward, forward = x1_crossings.ACTIONS[event["subtype"]]
        check_action(line, "OnBackward", backward)
        check_action(line, "OnForward", forward)
    if stage == 11:
        locks = [e for e in entities if e["ClassName"] == "trigger_camera_lock"
                 and e["Properties"].get("targetname") == "fortress_blend_lock"]
        if len(locks) != 1:
            raise ValueError(f"{label} requires exactly one fortress blend lock")
        check_action(locks[0], "OnApplyLimits", "EnableFortressBlend")


def validate_x2_ride_armor(native, entities, *, require_named=False):
    # X2 $03:9790 resolves the actual vehicle origin on activation. Keep
    # the marker and the ordering of pilot and armor events intact.
    expected = [(e["x"], e["y"], e["subtype"]) for e in native
                if e["type"] == 3 and e["id"] == 0x2F and e["subtype"] in (0, 1, 0x80)]
    actual = []
    for entity in entities:
        name, props = entity["ClassName"], entity["Properties"]
        if name == "original_object" and props.get("id") == 0x2F and props.get("subid") in (0, 1, 0x80):
            if require_named:
                raise ValueError("X2 Ride Armor regeneration retained a packed placement")
            subtype = props["subid"]
        elif name in ("vehicle_rabbit_ride_armor", "enemy_rideroid_g"):
            if any(key.lower() in ("id", "subid", "subtype", "armoronly") for key in props):
                raise ValueError("X2 Ride Armor placement leaked native fields")
            if name == "vehicle_rabbit_ride_armor":
                if props.get("OffsetFromApproach") is not True:
                    raise ValueError("X2 Ride Armor is missing its approach offset")
                subtype = 1
            else:
                if not isinstance(props.get("StartsMounted"), bool):
                    raise ValueError("X2 Ride Armor pilot requires a mounted state")
                subtype = 0x80 if props["StartsMounted"] else 0
        else:
            continue
        actual.append((float(props["origin"]["x"]), float(props["origin"]["y"]), subtype))
    if actual != expected:
        raise ValueError("X2 Ride Armor markers or pilot states disagree with native events")


def validate_identity(entries, game, stage, image=None, *, require_resource_index=False, require_named_placements=False):
    metadata = json.loads(entries["level.json"])
    if metadata["game"] != game or metadata["stageId"] != stage or metadata["id"] != f"{game}/{stage:02}":
        raise ValueError("Extracted package identity mismatch")
    validate_foreground_variants(entries, game, stage)
    if game == "X3" and stage == 11:
        source = json.loads(entries.get("events/vile-alive.json", "{}"))
        if source.get("stageId") != 14 or len(source.get("checkpoints", [])) != 3:
            raise ValueError("Missing Doppler II event source")
        validate_event_placements(game, 14, source["events"], source["entities"], source["checkpoints"],
                                  image, source.get("animations", {}))
        validate_resource_index("X3/14", metadata, source.get("resources"), source["checkpoints"],
                                source["entities"], source["events"])
    # Reviewed actors expose semantic properties; raw records remain in events/native.json.
    entities = json.loads(entries["entities/entities.json"])
    checkpoints = json.loads(entries.get("checkpoints/checkpoints.json", "[]"))
    native = json.loads(entries.get("events/native.json", "[]"))
    if require_resource_index or "resources/index.json" in entries:
        validate_resource_index(metadata["id"], metadata, json.loads(entries.get("resources/index.json", "null")),
                                checkpoints, entities, native)
    if "events/native.json" in entries:
        validate_event_placements(game, stage, native, entities, checkpoints, image, entries)
        if game == "X1":
            validate_x1_crossings(entries, stage, native, entities)
        if game == "X1" and stage == 6:
            expected_room = sorted((e["x"], e["y"]) for e in native if e["type"] == 3 and e["id"] == 3)
            rooms = [e["Properties"]["origin"] for e in entities if e["ClassName"] == "miniboss_thunder_slimer"]
            if sorted((int(o["x"]), int(o["y"])) for o in rooms) != expected_room:
                raise ValueError("X1/06 Thunder Slimer placement differs from the native event")
            expected_lights = sorted((e["x"], e["y"]) for e in native if e["type"] == 2 and e["id"] == 0x21)
            lights = [e["Properties"] for e in entities if e["ClassName"] == "env_power_plant_light"]
            actual_lights = sorted((int(p["origin"]["x"]), int(p["origin"]["y"])) for p in lights
                                   if p.get("Circuit") == "power_plant" and p.get("OutageWeapon") == "storm_tornado" and p.get("SpawnOnNear")
                                   and p["ActivationLeft"] <= p["OutageLeft"] < p["DarkLeft"] < p["DarkRight"]
                                   and p["DarkRight"] == p["OutageRight"] <= p["ActivationRight"])
            if actual_lights != expected_lights or len(lights) != len(expected_lights):
                raise ValueError("X1/06 lighting regions do not match the power plant events")
            directions = {1: "Right", 2: "Left", 4: "Down", 8: "Up"}
            expected_arcs = sorted((e["x"], e["y"], directions[e["subtype"] & 15], 64 if e["subtype"] & 16 else 32)
                              for e in native if e["type"] == 2 and e["id"] == 0x1F)
            emitters = [e["Properties"] for e in entities if e["ClassName"] == "env_electric_discharge"]
            actual_arcs = sorted((int(p["origin"]["x"]), int(p["origin"]["y"]), p["TravelDirection"], p["Interval"])
                            for p in emitters if p.get("DisabledByWeapon") == "storm_tornado"
                            and p.get("SpawnOnNear") and p.get("Respawnable"))
            if actual_arcs != expected_arcs or len(emitters) != len(expected_arcs):
                raise ValueError("X1/06 electric discharges do not match the power plant events")
        if game == "X1":
            for entity in entities:
                if entity["ClassName"] != "env_palette_animation":
                    continue
                policy = entity["Properties"]
                if policy.get("GateByCamera") is not False or policy.get("HorizontalOnly") is not True:
                    raise ValueError("X1 palette actors must follow player X independently of camera and Y")
                if policy.get("Program") == "animations/fortress-progress.json":
                    if (policy.get("HorizontalStep") != 128 or policy.get("StartFrame", 0) != 0
                            or policy.get("InitialDelay", 0) != 0 or policy.get("UseControllerSlot") is not True
                            or policy.get("RequireLivingPlayer") is not False or policy.get("SpawnOnNear") is not True
                            or policy.get("SpawnOnCameraColumn") is not True or policy.get("KillOnOffscreen") is not False
                            or policy.get("Respawnable") is not False):
                        raise ValueError("Invalid X1/10 fortress palette controller policy")
                elif policy.get("HorizontalStep", 0) or policy.get("UseControllerSlot"):
                    raise ValueError("X1 cyclic palette effects cannot reserve a fortress controller")
                if stage in (4, 6):
                    weapon, delta = ("shotgun_ice", 10) if stage == 4 else ("storm_tornado", 14)
                    program_id = int(Path(policy["Program"]).stem.split("-")[-1], 16)
                    alternate = f"animations/palette-{program_id + delta:02X}.json"
                    if (policy.get("AlternateWeapon") != weapon or policy.get("AlternateProgram") != alternate
                            or alternate not in entries):
                        raise ValueError(f"Missing X1/{stage:02} progress palette for {weapon}: {alternate}")
        if game == "X3" and stage == 2:
            for entity in entities:
                if entity["ClassName"] != "env_palette_animation":
                    continue
                policy = entity["Properties"]
                selector = int(Path(policy["Program"]).stem.split("-")[-1], 16)
                excluded = "triad_thunder" if selector < 0x11 else None
                required = "triad_thunder" if 0x11 <= selector < 0x20 or selector >= 0x58 else None
                if (policy.get("StartEnabled") is not True or policy.get("RequiredWeapon") != required
                        or policy.get("ExcludedWeapon") != excluded):
                    raise ValueError("Invalid X3/02 Triad Thunder palette condition")
        if game == "X2" and stage == 8 and any(e["type"] == 2 and e["id"] == 0x12 for e in native):
            phases = sorted((e["x"], e["y"], e["subtype"] // 2, 4800)
                            for e in native if e["type"] == 2 and e["id"] == 0x12)
            sunset = [e["Properties"] for e in entities if e["ClassName"] == "env_palette_animation"
                      and e["Properties"]["Program"] == "animations/gator-sunset.json"]
            settings = sorted((int(float(p["origin"]["x"])), int(float(p["origin"]["y"])),
                               p.get("StartFrame", -1), p.get("InitialDelay", -1)) for p in sunset)
            if phases != settings:
                raise ValueError("Gator sunset start phase or delay differs from the native event")
            if any(p.get("UseControllerSlot", True) is not True for p in sunset):
                raise ValueError("Gator sunset requires a controller slot")
            for name in ("env_background_scroll", "env_shake"):
                if sum(e["ClassName"] == name for e in entities) != 1:
                    raise ValueError("Gator stage is missing its unique presentation controller: " + name)
    for entity in entities:
        if entity["ClassName"] in ("miniboss_thunder_slimer", "enemy_gunvolt", "enemy_raybit", "enemy_axe_max", "enemy_aclanda", "enemy_scriver", "func_capsule_x1", "func_capsule_x3") or (
                entity["ClassName"] == "func_capsule" and "Game" in entity["Properties"]):
            if any(k.lower() in ("id", "subid", "subtype") for k in entity["Properties"]):
                raise ValueError("Reviewed placement leaked packed native fields")
    if game == "X1" and "events/native.json" in entries:
        native = json.loads(entries["events/native.json"])
        if stage == 0:
            expected = [(e["x"], e["y"]) for e in native if e["type"] == 2 and e["id"] == 14]
            carriers = [e["Properties"] for e in entities if e["ClassName"] == "logic_road_attacker_carrier"]
            if [(int(p["origin"]["x"]), int(p["origin"]["y"])) for p in carriers] != expected:
                raise ValueError("Intro Road Attacker carrier event mismatch")
            if len(carriers) != 1 or carriers[0].get("targetname") != "intro_road_carrier":
                raise ValueError("Intro requires a single named intro_road_carrier")
        for event_id, class_name, label in ((0x51,"enemy_raybit","Ray Bit"),(0x0B,"enemy_axe_max","Axe Max")):
            expected_actors = Counter((e["x"], e["y"]) for e in native if e["type"] == 3 and e["id"] == event_id)
            actors = [e["Properties"] for e in entities if e["ClassName"] == class_name]
            actual_actors = Counter((int(float(p["origin"]["x"])), int(float(p["origin"]["y"]))) for p in actors)
            if expected_actors != actual_actors or any(
                    p.get(name) is not True for p in actors for name in ("SpawnOnNear", "SpawnOnCameraColumn", "Respawnable")):
                raise ValueError(label+" placements must preserve native column activation and re-entry")
        expected = sorted((e["x"], e["y"], e["subtype"] != 0) for e in native if e["type"] == 2 and e["id"] == 15)
        actual = sorted((int(float(e["Properties"]["origin"]["x"])), int(float(e["Properties"]["origin"]["y"])), e["Properties"]["ExtendedRise"])
                        for e in entities if e["ClassName"] == "logic_sea_attacker_spawner")
        if expected != actual:
            raise ValueError("Sea Attacker emitters disagree with native type2/0F events")
        for entity in entities:
            if entity["ClassName"] == "logic_sea_attacker_spawner" and any(k.lower() in ("id", "subid", "subtype") for k in entity["Properties"]):
                raise ValueError("Sea Attacker emitter leaked native fields")
    if ((game == "X1" and stage in (2, 4, 5, 8)) or
            (game == "X2" and stage in (1, 6, 7, 8)) or
            (game == "X3" and (1 <= stage <= 8 or stage == 10))) and "events/native.json" in entries:
        native = json.loads(entries["events/native.json"])
        expected_count = sum(e["type"] == 3 and e["id"] == 0x4D for e in native)
        if game == "X1" and stage == 2 and expected_count == 0:
            expected_count = 1  # Versioned Chameleon hook; native RT-55J room admission is pending.
        capsules = [e["Properties"] for e in entities if e["ClassName"] == "func_capsule_" + game.lower() or
                    (e["ClassName"] == "func_capsule" and e["Properties"].get("Game") == game)]
        if len(capsules) != expected_count:
            raise ValueError("Ordinary capsule count disagrees with native events: " + game)
        if capsules:
            receipt = json.loads((ROOT / ("docs/parity/" + game.lower() + "-capsule-world-source.json")).read_text())
            source = next(s for s in receipt["stages"] if s["stage"] == stage)
            for properties in capsules:
                expected_sequence = "HyperChip" if stage == 10 else source["part"] + ("Chip" if source.get("enhanced", False) else "")
                origin = properties["origin"]
                if "Game" in properties:
                    expected_part = "Helmet, Arms, Body, Legs" if stage == 10 else source["part"]
                    if properties["Part"] != expected_part or properties.get("Enhanced", False) != source.get("enhanced", False) or properties.get("HyperChip", False) != (stage == 10):
                        raise ValueError("Configured capsule reward disagrees with source tables: " + game)
                    if game == "X2" and properties.get("InitialCameraMinimumX") != source.get("initialCameraMinimumX"):
                        raise ValueError("X2 rising capsule lost its initial camera boundary")
                    if game == "X1" and properties.get("RequireStrictX1Dash", False) != (stage == 8):
                        raise ValueError("X1 boots capsule lost its strict-player presence requirement")
                elif properties["Sequence"] != expected_sequence:
                    raise ValueError("Legacy capsule preset disagrees with source tables: " + game)
                if (int(float(origin["x"])), int(float(origin["y"]))) != (source["x"], source["y"]):
                    raise ValueError("Ordinary capsule sequence/origin disagrees with source tables: " + game)
                camera = properties.get("CameraTarget")
                if source["cameraX"] == 0:
                    if camera is not None:
                        raise ValueError("Ordinary capsule unexpectedly changes camera bounds: " + game)
                elif camera is None or (int(float(camera["x"])), int(float(camera["y"]))) != (source["cameraX"], source["cameraY"]):
                    raise ValueError("Ordinary capsule camera target disagrees with source tables: " + game)
    if game == "X2" and "events/native.json" in entries:
        validate_x2_ride_armor(native, entities, require_named=require_named_placements)
        expected = Counter((e["x"], e["y"], bool(e["subtype"] & 64), bool(e["subtype"] & 15))
                           for e in native if e["type"] == 3 and e["id"] == 9)
        actual = Counter((int(float(p["origin"]["x"])), int(float(p["origin"]["y"])), p["FacesRight"], p["WaitForProximity"])
                         for e in entities if e["ClassName"] == "enemy_scriver" for p in [e["Properties"]])
        if expected != actual:
            raise ValueError("Scriver facing or proximity mode disagrees with original event records")
    reviewed = {"X1": (41, "enemy_gunvolt", "KillOnOffscreen", 128), "X2": (91, "enemy_aclanda", "FacesRight", 64)}
    if game in reviewed and "events/native.json" in entries:
        native_id, classname, property_name, mask = reviewed[game]
        expected = Counter((e["x"], e["y"], bool(e["subtype"] & mask))
                           for e in json.loads(entries["events/native.json"])
                           if e["type"] == 3 and e["id"] == native_id and (game != "X2" or e["subtype"] & 15 == 0))
        actual = Counter((int(float(e["Properties"]["origin"]["x"])), int(float(e["Properties"]["origin"]["y"])),
                          not e["Properties"][property_name] if game == "X1" else e["Properties"][property_name])
                         for e in entities if e["ClassName"] == classname)
        if expected != actual:
            raise ValueError("Semantic placements disagree with original event records: " + classname)
        if game == "X1":
            for entity in entities:
                if entity["ClassName"] != classname:
                    continue
                properties = entity["Properties"]
                if properties["SpawnOnlyOnDirection"] != ("RIGHT, BOTH_VERTICAL" if properties["KillOnOffscreen"] else "BOTH"):
                    raise ValueError("Gun Volt approach gate disagrees with its native flag")


# LoROM music tables read at $80:9A07, $00:9846 and $00:9B98 respectively.
STAGE_MUSIC_TABLES = {"X1": 0x8688B0, "X2": 0x06883A, "X3": 0x86890B}


def apply_stage_music(entries, game, stage, rom):
    # A hook can supply authored timing, e.g. the Penguin package shared with the demo.
    metadata = json.loads(entries["level.json"])
    if "music" in metadata:
        return
    table = STAGE_MUSIC_TABLES[game]
    command = rom[((table >> 16) & 127) * 32768 + (table & 32767) + stage]
    root = f"Native/{game}/Music"
    manifest = json.loads((ROOT / "XSharp/Assets/Sounds" / root / "manifest.json").read_text(encoding="utf-8"))
    track = next((item for item in manifest["entries"] if item["id"] == command), None)
    if not track or not track["file"] or not track["loop"]:
        raise ValueError(f"Missing stage music for {game}/{stage:02} command {command:02X}")
    # Keep the source asset selectable in the editor. The engine resolves the
    # packaged encoding and loop samples from the installed game's manifest.
    metadata["music"] = {"file": f"{root}/{track['file']}", "nativeCommand": command}
    entries["level.json"] = json.dumps(metadata, separators=(",", ":")).encode()


def stage_file_stem(identity, stage_names):
    """Use the same canonical stage entry for both output extensions."""
    game, stage = identity.split("/")
    if game not in ("X1", "X2", "X3") or len(stage) != 2 or not stage.isascii() or not stage.isdecimal():
        raise ValueError(f"Invalid native stage identity {identity}")
    if stage_names is None:
        return stage  # Older local configurations only identify stages by number.
    row = stage_names[identity]
    title, boss = row["title"], row.get("boss")
    if not isinstance(title, str) or not title.strip() or (boss is not None and not isinstance(boss, str)):
        raise ValueError(f"Missing or invalid stage name for {identity}")
    stem = f"{stage}_{title}" + (f"_({boss})" if boss and boss.strip() else "")
    if any(char in '<>:"/\\|?*' or ord(char) < 32 for char in stem):
        raise ValueError(f"Invalid stage file name for {identity}")
    return stem.replace(" ", "_")


def refresh_catalog(data, replacements, stage_names=None):
    """Refresh selected package hashes and display names without changing unrelated rows."""
    if data.get("schema") != 1 or not isinstance(data.get("levels"), list):
        raise ValueError("Unsupported native level catalog")
    result = json.loads(json.dumps(data))
    remaining = dict(replacements)
    if "X3/11" in remaining:
        result["levels"] = [row for row in result["levels"] if row["id"] != "X3/14"]
    for entry in result["levels"]:
        if entry["id"] in remaining:
            entry["sha256"] = remaining.pop(entry["id"])
            if stage_names is not None:
                labels = stage_names[entry["id"]]
                if "asset" in entry:
                    stem = stage_file_stem(entry["id"], stage_names)
                    entry["asset"] = f"{entry['id'].split('/')[0]}/{stem}.xlevel"
                entry["title"] = labels["title"]
                if "alternate" in labels:
                    entry["alternate"] = labels["alternate"]
                else:
                    entry.pop("alternate", None)
                if labels.get("boss"):
                    entry["boss"] = labels["boss"]
                else:
                    entry.pop("boss", None)
    if remaining:
        raise ValueError("Regenerated level is missing from catalog: " + ", ".join(sorted(remaining)))
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-root", type=Path, default=ROOT / "XSharp/Assets/ROMs")
    parser.add_argument("--output", type=Path, default=ROOT / "XSharp.LevelSandbox/Assets/Levels")
    parser.add_argument("--editable-output", type=Path,
                        help="Generated .xproject snapshots (default: sibling LevelSources directory)")
    parser.add_argument("--game", choices=["X1", "X2", "X3"], action="append")
    parser.add_argument("--stage", type=int, action="append", help="Optional stage filter, applied to each selected game")
    parser.add_argument("--configuration", choices=("Debug", "Release"), default="Debug",
                        help="Build and use this ROMExporter configuration, also respected by --no-build")
    parser.add_argument("--no-build", action="store_true")
    parser.add_argument("--check", action="store_true", help="Extract and validate; report stale output without replacing it")
    args = parser.parse_args()
    config = json.loads(CONFIG.read_text())
    editable_output = (args.editable_output or args.output.resolve().parent / "LevelSources").resolve()
    games = args.game or list(config["games"])
    selection = []
    images = {}
    for game in dict.fromkeys(games):
        profile = config["games"][game]
        rom = args.rom_root / profile["rom"]
        data = rom.read_bytes()
        if len(data) % 32768 == 512:
            data = data[512:]
        if hashlib.sha1(data).hexdigest().upper() != profile["sha1"]:
            raise ValueError("Unsupported ROM revision for " + game)
        images[game] = data
        stages = sorted({11 if game == "X3" and stage == 14 else stage
                         for stage in (args.stage or range(profile["stages"]))})
        if any(stage < 0 or stage >= profile["stages"] for stage in stages):
            raise ValueError("Invalid stage for " + game)
        selection.extend((game, stage, rom) for stage in stages)
    if not args.no_build:
        run(["dotnet", "build", "ROMExporter/ROMExporter.csproj", "--configuration", args.configuration,
             "--verbosity", "quiet"])
    directory = ROOT / "ROMExporter/bin" / args.configuration / "net9.0"
    importer = directory / "ROMExporter.dll"
    if not importer.is_file():
        # The assembly is named XSharp.LevelImporter by the project.
        importer = directory / "XSharp.LevelImporter.dll"
    converter_hash = hashlib.sha256()
    for assembly in sorted(importer.parent.glob("*.dll")):
        converter_hash.update(assembly.name.encode("utf-8"))
        converter_hash.update(assembly.read_bytes())
    converter = converter_hash.hexdigest()
    stale = []
    with tempfile.TemporaryDirectory(prefix="xsharp-level-regeneration-") as temporary:
        work = Path(temporary)
        generated = []
        sources = []
        for game, stage, rom in selection:
            identity = f"{game}/{stage:02}"
            package = work / f"{game}-{stage:02}.xlevel"
            run(["dotnet", str(importer), "--rom", str(rom), "--stage", str(stage), "--output", str(package)])
            with zipfile.ZipFile(package) as archive:
                entries = {name: archive.read(name) for name in archive.namelist()}
            apply_hooks(entries, identity, config)
            apply_stage_music(entries, game, stage, images[game])
            validate_identity(entries, game, stage, images[game], require_resource_index=True, require_named_placements=True)
            validate_scenery_programs(entries, game, stage)
            validate_palette_programs(entries, game, stage, images[game])
            if identity == "X3/11":
                source = json.loads(entries["events/vile-alive.json"])
                validate_palette_programs(event_source_entries(source), game, 14, images[game])
            write_package(package, entries)
            # Validate the final hook output through the engine package reader too.
            run(["dotnet", str(importer), "--package", str(package), "--format", "runtime", "--output", str(work / "validated.xlevel")])
            # Convert the FINAL hooked package, so scripts, I/O, semantic entity
            # properties and snapshots agree in the runtime and editable products.
            source = work / "sources" / game / f"{stage:02}"
            stem = stage_file_stem(identity, config.get("stageNames"))
            project = source / f"{stem}.xproject"
            run(["dotnet", str(importer), "--package", str(package), "--format", "editable", "--output", str(project)])
            run(["dotnet", str(importer), "--project", str(project), "--output", str(work / "source-validated.xlevel")])
            with zipfile.ZipFile(work / "source-validated.xlevel") as compiled:
                validate_editable_roundtrip(entries, compiled, identity)
                validate_scenery_programs(compiled, game, stage)
                if json.loads(entries["level.json"])["music"] != json.loads(compiled.read("level.json")).get("music"):
                    raise ValueError(f"Music changed during editable round trip for {identity}")
                if "events/native.json" in entries:
                    validate_marker_order(json.loads(entries["events/native.json"]),
                                          json.loads(compiled.read("entities/entities.json")), game, stage,
                                          json.loads(entries.get("checkpoints/checkpoints.json", "[]")))
                if (game, stage) in FOREGROUND_VARIANTS:
                    path = "layouts/variants.json"
                    validate_foreground_variants({path: compiled.read(path)} if path in compiled.namelist() else {}, game, stage)
            sources.append(generated_sources.prepare(source, editable_output / game / f"{stage:02}", editable_output, package, converter))
            targets = [args.output.resolve() / game / f"{stem}.xlevel"]
            if args.output.resolve() == (ROOT / "XSharp.LevelSandbox/Assets/Levels").resolve():
                targets += [ROOT / path for path in config.get("aliases", {}).get(identity, [])]
            generated.extend((package, target) for target in targets)
            print(f"Validated {identity}", flush=True)
        paths = [str(target.resolve()).casefold() for _, target in generated]
        if len(set(paths)) != len(paths):
            raise ValueError("Two native level outputs would replace the same file")
        catalog_path = args.output.resolve() / "catalog.json"
        catalog_text = None
        if catalog_path.is_file():
            replacements = {f"{game}/{stage:02}": hashlib.sha256((work / f"{game}-{stage:02}.xlevel").read_bytes()).hexdigest().upper()
                            for game, stage, _ in selection}
            original_catalog = json.loads(catalog_path.read_text(encoding="utf-8"))
            refreshed = refresh_catalog(original_catalog, replacements, config["stageNames"])
            if refreshed != original_catalog:
                catalog_text = json.dumps(refreshed, indent=2) + "\n"
                stale.append(str(catalog_path))
        # No destination changes until every selected extraction/hook/validation succeeded.
        for plan in sources:
            if plan["changed"]:
                stale.append(str(plan["target"]))
        if not args.check:
            for plan in sources:
                generated_sources.publish(plan)
        for package, target in generated:
            data = package.read_bytes()
            if target.is_file() and target.read_bytes() == data:
                continue
            stale.append(str(target.relative_to(ROOT) if target.is_relative_to(ROOT) else target))
            if not args.check:
                target.parent.mkdir(parents=True, exist_ok=True)
                temporary_target = target.with_name(target.name + ".regenerating")
                try:
                    temporary_target.write_bytes(data)
                    os.replace(temporary_target, target)
                finally:
                    temporary_target.unlink(missing_ok=True)
        if catalog_text is not None and not args.check:
            temporary_catalog = catalog_path.with_name(catalog_path.name + ".regenerating")
            try:
                temporary_catalog.write_text(catalog_text, encoding="utf-8")
                os.replace(temporary_catalog, catalog_path)
            finally:
                temporary_catalog.unlink(missing_ok=True)
    print(f"{len(selection)} levels validated; {len(stale)} {'stale' if args.check else 'updated'} destinations")
    if args.check and stale:
        print("\n".join(stale))
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
