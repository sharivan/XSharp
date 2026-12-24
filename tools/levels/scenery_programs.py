"""Check the original X3 planes in the final hooked package and the compiled project."""

import base64
import hashlib
import json
import zipfile


IMAGE = "animations/scenery.json"
PARALLAX = "env_parallax_plane"
OVERLAY = "env_scrolling_overlay"

# Decoded, row-major palette indices from the independent two-bit page references in
# NativeLevelAnimationTests.X3SceneryPlanesMatchTheNativeTwoBitTilePages. The event
# placements and controller settings are documented in docs/levels/native-level-animation.md.
# Format: width, SHA-256 of indices, type-2 event ID, ordered event coordinates.
PLANES = {
    0: (512, "09afc4ef60becebd3a71ae3605aabb2bb377815e8e673261749838f7094cef9f",
        0x10, [(6784, 384)]),
    2: (256, "be9c46ee9a532aa8a20cf025cb179f211565163aefabc94d907c305deef3ec39",
        0x03, [(3968, 800), (5120, 640), (5120, 896)]),
    3: (512, "58896cdf9df53bc9895d4f3c1b09ad79cdce17acc887254e9d06b1c81e03b606",
        0x1E, [(2688, 2688), (3968, 2112)]),
}


def _validate_indices(plane, width, digest, identity):
    prefix = f"{identity} {IMAGE}"
    if (not isinstance(plane, dict) or type(plane.get("width")) is not int or type(plane.get("height")) is not int
            or (plane["width"], plane["height"]) != (width, 256)):
        raise ValueError(f"{prefix} expected dimensions {width}x256")
    try:
        indices = base64.b64decode(plane.get("indices"), validate=True)
    except (TypeError, ValueError) as exc:
        raise ValueError(f"{prefix} invalid base64 indices") from exc
    if len(indices) != width * 256 or hashlib.sha256(indices).hexdigest() != digest:
        raise ValueError(f"{prefix} indices differ from the native tile pages")


def _point(value):
    # Exported coordinates may be fixed-point strings or JSON numbers after compilation.
    return float(value["x"]), float(value["y"])


def _bounds(box):
    x, y = _point(box["origin"])
    left, top = _point(box["mins"])
    right, bottom = _point(box["maxs"])
    return x + left, y + top, x + right, y + bottom


def _validate_controllers(entities, stage, positions, identity):
    actors = [e for e in entities if e["ClassName"] in (PARALLAX, OVERLAY)]
    name = PARALLAX if stage == 0 else OVERLAY
    count = len(positions) if stage == 2 else 1
    if [e["ClassName"] for e in actors] != [name] * count:
        raise ValueError(f"{identity} expected {count} {name} controller(s)")

    required = dict(Image=IMAGE, SpawnOnNear=stage == 2, KillOnOffscreen=False)
    regions = {}
    vectors = {}
    if stage == 0:
        required.update(ActivationX=0x1A10, BackgroundTileBank=2, BackdropRgb=0x301040,
                        BackgroundSwitchFrame=132, StartDelay=140, BackgroundFadeOutFrames=124, FadeFrames=127,
                        BackgroundRiseDelay=30, BackgroundRiseX=0x1AFE, BackgroundRisePixels=157,
                        MaxStep=16, WrapCorrection=256)
        vectors = dict(CameraScale=(0.5, 0.5), CameraOffset=(-0xA00, -0x80), InitialScroll=(0xC0, 0),
                       BackgroundOffset=(0x100, 0x3F0), RestoredBackgroundOffset=(0x80, 0x180))
    elif stage == 2:
        required.update(Snowfall=True, targetname="buffalo_snow", Respawnable=True, SpawnOnCameraColumn=True,
                        FirstTone=0x72CA, SecondTone=0x5585, ThirdTone=0x7F9C, StartDelay=1,
                        ScrollStep=1, VerticalStep=-1)
        regions = dict(ActivationBounds=(3841, 513, 5088, 769), SustainBounds=(3825, 497, 5104, 785),
                       PresenceBounds=(3521, 193, 5152, 833))
    else:
        required.update(ScrollStep=-2, StartDelay=32)
        regions = dict(ActivationBounds=(0xA00, 0, 0xE00, 0xAC0), AdditionalBounds=(0xE00, 0, 0xF80, 0x880))

    for actor in actors:
        props = actor["Properties"]
        for key, value in required.items():
            if type(props.get(key)) is not type(value) or props[key] != value:
                raise ValueError(f"{identity} {name} expected {key}={value}")
        for key, vector in vectors.items():
            if key not in props or _point(props[key]) != vector:
                raise ValueError(f"{identity} {name} changed {key}")
        for key, bounds in regions.items():
            if key not in props or _bounds(props[key]) != bounds:
                raise ValueError(f"{identity} {name} changed {key}")
        if stage == 3 and props.get("Snowfall", False) is not False:
            raise ValueError(f"{identity} {name} must not use Snowfall")

    if stage == 2:
        if [_point(e["Properties"]["origin"]) for e in actors] != positions:
            raise ValueError(f"{identity} snow placement differs from the native events")
        turbines = [e for e in entities if e["Properties"].get("targetname") == "buffalo_turbine"]
        if (len(turbines) != 1 or turbines[0]["ClassName"] != "original_object"
                or turbines[0]["Properties"].get("id") != 0x24
                or _point(turbines[0]["Properties"]["origin"]) != (4096, 864)):
            raise ValueError(f"{identity} expected a single buffalo_turbine at (4096, 864)")
        links = turbines[0].get("Outputs", [])
        if (len(links) != 1 or links[0].get("output") != "OnKilled" or links[0].get("target") != "buffalo_snow"
                or links[0].get("input") != "StopSnowfall" or links[0].get("delay", 0) != 0):
            raise ValueError(f"{identity} buffalo_turbine must stop buffalo_snow on death")


def validate_scenery_programs(entries, game, stage):
    """Validate native X3 regeneration from either a dictionary of bytes or an open compiled ZIP."""
    if game != "X3":
        return
    identity = f"X3/{stage:02}"
    archive = isinstance(entries, zipfile.ZipFile)
    names = entries.namelist() if archive else entries
    read = entries.read if archive else entries.__getitem__

    def load(path):
        try:
            return json.loads(read(path))
        except (KeyError, ValueError) as exc:
            raise ValueError(f"{identity} missing or invalid {path}") from exc

    entities = load("entities/entities.json")
    if stage not in PLANES:
        if IMAGE in names or any(e["ClassName"] in (PARALLAX, OVERLAY) for e in entities):
            raise ValueError(f"{identity} unexpected scenery plane or controller")
        return
    width, digest, event_id, positions = PLANES[stage]
    _validate_indices(load(IMAGE), width, digest, identity)
    events = load("events/native.json")
    if [(e["x"], e["y"]) for e in events if e["type"] == 2 and e["id"] == event_id] != positions:
        raise ValueError(f"{identity} events/native.json changed scenery placements")
    try:
        _validate_controllers(entities, stage, positions, identity)
    except (KeyError, TypeError, AttributeError) as exc:
        raise ValueError(f"{identity} malformed scenery controller") from exc
