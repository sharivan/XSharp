"""Reconcile X1 ordinary/charged cutter contacts, the shadow and the ice sled."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from native_stream_comparison import run_managed


DEST = asm.ROOT / "docs/parity/native-weapon-timing"
PLAYER = "XSharp/Engine/Players/"
SHARED = "XSharpShared/"
X2 = SHARED + "Engine/Players/X2/"
WEAPON = "XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs"
FILES = [
    *(PLAYER + "X1" + name + ext for name in ("BoomerangCutter", "ShotgunIce")
      for ext in ("Control.cs", "Data.g.cs")),
    PLAYER + "X3BusterAnimationData.g.cs",
    SHARED + "Serialization/SerializableAttribute.cs",
    SHARED + "Engine/Parity/SnesObjectSlotPool.cs",
    SHARED + "Util/TupleExtensions.cs",
    X2 + "X2PlayerAnimationData.cs",
    *(X2 + "X2" + part + "Data.g.cs" for part in ("ArmBuster", "GigaCrush", "ItemTracer", "SpinWheel",
                                                  "StrikeChain", "SpeedBurner", "SpeedBurnerAura",
                                                  "WaterVapor", "CrystalHunter")),
    X2 + "NativeAnimation.cs", X2 + "BusterAnimationData.cs", X2 + "X2BusterControl.cs",
    *(str(f.relative_to(asm.ROOT)) for f in sorted((asm.ROOT / SHARED / "Math/Fixed").glob("*.cs"))
      if f.name != "MathUtil.cs"),
    *(str(f.relative_to(asm.ROOT)) for f in sorted((asm.ROOT / SHARED / "Math/Fixed/Geometry").glob("*.cs"))),
]

PROGRAM = r"""
using System.Text.Json;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

int Sub(FixedSingle v) => (int)(v.DoubleValue * 256);
foreach (bool right in new[]{false,true}) {
    var sled = new X1ShotgunIceControl();
    var view = new X1ShotgunIceControl.View(0,0);
    sled.Begin((128,80), right, true, view);
    for(int i=0;i<=153;++i){
        if(i>0) sled.Step(view, (p,b) => p.Y >= 86 ? new((p.X,86),4) : new(p,0));
        Console.WriteLine(JsonSerializer.Serialize(new {kind="sled",right,tick=i,x=Sub(sled.Origin.X),
            y=Sub(sled.Origin.Y),vx=Sub(sled.Velocity.X),vy=Sub(sled.Velocity.Y),phase=sled.Phase}));
    }
    foreach (bool charged in new[]{false,true}) {
        var blade = new X1BoomerangCutterControl();
        blade.Begin((128,112), right, charged, 0);
        for(int i=0; i <= (charged ? 39 : 18); ++i) {
            Vector player = (128 + (i<17 || charged ? 0 : right ? 76 : -76),112);
            if(i > 0) blade.Step(player);
            Box weapon = new(blade.Origin, (-7,-7), (7,7));
            Box body = new(player,(-6,-15),(6,13));
            bool eligible = blade.Returning && X2BusterControl.Intersects(weapon, body);
            Console.WriteLine(JsonSerializer.Serialize(new {kind=charged?"charged":"ordinary",right,tick=i,
                x=Sub(blade.Origin.X),y=Sub(blade.Origin.Y),vx=Sub(blade.Velocity.X),vy=Sub(blade.Velocity.Y),
                phase=blade.Phase,heading=blade.Heading,image=blade.Image,eligible,
                trailX=Sub(blade.TrailPosition.X), trailY=Sub(blade.TrailPosition.Y),
                trailImage=charged ? (int)blade.TrailImage : -1}));
        }
    }
}
"""


def managed():
    return run_managed({}, FILES, PROGRAM)


KINDS = {"ordinary": 19, "charged": 40, "sled": 154}
WATCH = (WEAPON, "XSharp/Engine/Entities/Effects/X1BoomerangCutterTrail.cs",
         "XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs", "tools/parity/native_weapon_timing.py",
         "tools/parity/test_x1_bank83_weapons.py")


def samples(image):
    from test_x1_bank83_weapons import ordinary_cutter_trace, charged_cutter_trace, sled_trace

    rows = []
    for right in (False, True):
        for kind, run in zip(KINDS, (ordinary_cutter_trace, charged_cutter_trace, sled_trace), strict=True):
            rows.extend(dict(r, right=right, kind=kind) for r in run(image, right))
    return rows


def group(rows, implementation):
    """Index by direction and tick. Require each observation exactly once."""
    result = {(k, right): {} for k in KINDS for right in (False, True)}
    for row in rows:
        kind, right, tick = row["kind"], row["right"], row["tick"]
        if (type(right) is not bool or type(tick) is not int or kind not in KINDS
                or not 0 <= tick < KINDS[kind] or tick in result[kind, right]):
            raise ValueError("Invalid, repeated or out-of-range sample")
        fields = ["x", "y", "vx", "vy", "phase"]
        if kind != "sled":
            fields.append("heading")
        if kind == "charged":
            fields += ["image", "trailImage", "trailX", "trailY"]
        if kind == "ordinary":
            if not implementation:
                fields.extend(("probe", "refund"))
            elif type(row.get("eligible")) is not bool:
                raise ValueError("Missing managed contact decision")
        if any(type(row.get(k)) is not int for k in fields):
            raise ValueError("Missing or noninteger measurement")
        result[kind, right][tick] = row
    if any(len(series) != KINDS[kind] for (kind, right), series in result.items()):
        raise ValueError("Expected every movement, including initialization")
    return result


def summarize(native, actual):
    left, right = group(native, False), group(actual, True)
    summary = {}
    for (kind, direction), ref in left.items():
        obs = right[kind, direction]
        name = kind + ("Right" if direction else "Left")
        # The retired ordinary shot has no meaningful center after catch.
        fields = ["x", "y", "vx", "vy", "phase"]
        if kind != "sled":
            fields.append("heading")
        if kind == "charged":
            fields.extend(("image", "trailImage"))
        n = KINDS[kind] - int(kind == "ordinary")
        diff = [i for i in range(n) if any(ref[i][k] != obs[i][k] for k in fields)]
        item = dict(compared=n, fields=fields, different=diff)
        if kind == "ordinary":
            item.update(firstProbe=next((i for i in range(len(ref)) if ref[i]["probe"]), None),
                        firstRefund=next((i for i in range(len(ref)) if ref[i]["refund"]), None),
                        firstEligible=next((i for i in range(len(obs)) if obs[i]["eligible"]), None))
        elif kind == "charged":
            def position(record):
                return [record["trailX"], record["trailY"]]
            changes = [i for i in range(1, n) if position(ref[i]) != position(obs[i])]
            item.update(shadowCompared=n-1, shadowDifferent=len(changes),
                        firstShadow=changes[0] if changes else None,
                        examples=[[i, ref[i]["trailImage"], *position(ref[i]), *position(obs[i])] for i in (2, 3)])
        else:
            def ending(r):
                return [[i, r[i]["x"] - r[i-1]["x"], r[i]["vx"], r[i]["x"]] for i in range(150,154)]
            item.update(native=ending(ref), managed=ending(obs))
        summary[name] = item
    return summary


def report(image, actual, hashes=None):
    if hashes is None:
        hashes = {f: sha256((asm.ROOT/f).read_bytes()).hexdigest() for f in (*FILES, *WATCH)}
    native = samples(image)
    def digest(rows):
        ordered = sorted(rows, key=lambda r: (r["kind"], r["right"], r["tick"]))
        return sha256(json.dumps(ordered, sort_keys=True, separators=(",", ":")).encode()).hexdigest()
    # Store the measured inputs to the comparison, retaining no palette or image bytes.
    def compact(rows):
        by = group(rows, True)
        out = {}
        for (kind, direction), series in by.items():
            fields = ["x", "y", "vx", "vy", "phase"]
            if kind != "sled":
                fields.append("heading")
            if kind == "ordinary":
                fields.append("eligible")
            if kind == "charged":
                fields += ["image", "trailImage", "trailX", "trailY"]
            out[kind + ("Right" if direction else "Left")] = dict(
                fields=fields, samples=[[series[t][k] for k in fields] for t in range(len(series))])
        return out
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], inputs=hashes,
                nativeDigest=digest(native), summary=summarize(native, actual), managed=compact(actual))


def recorded(image):
    data = json.loads((DEST / "observations.json").read_text(encoding="utf-8"))
    actual = []
    for kind in KINDS:
        for right in (False, True):
            table = data["managed"][kind + ("Right" if right else "Left")]
            for t, row in enumerate(table["samples"]):
                values = dict(zip(table["fields"], row, strict=True))
                actual.append(dict(values, tick=t, right=right, kind=kind))
    return report(image, actual, data["inputs"])



def documents(r):
    s = r["summary"]
    lines = [
        "# X1 cutter and sled timing", "",
        "These [measurements](observations.json) use controller visits. Initialization is visit 0. "
        "The native probes enter the original projectile dispatcher with a controlled player and scene. "
        "The managed comparison compiles the existing C# controllers with .NET 9. Position and velocity "
        "are in signed screen subpixels, 256 per pixel and positive Y down. Tables use decimal values.", "",
        "## Ordinary Boomerang Cutter", "",
        "Start at (128,112) facing left or right. The player stays at that position until visit 17, "
        "then moves 76 pixels in the firing direction. There is no cargo or hit. The native capture "
        "records the first call to `$82:84C0` and the first nonzero refund byte at `$1F94`. "
        "The [history study](../native-code/x1/x1-shared-83a2c6.md) relates this boundary to "
        "the [ordinary return](../native-code/x1/x1-boomerang-cutter.md).", "",
        "| Facing | Native check | Native refund | First eligible after Step | Different motion visits through 17 |",
        "| --- | ---: | ---: | ---: | ---: |"]
    for side in ("Left", "Right"):
        t = s["ordinary"+side]
        lines.append(f"| {side} | {t['firstProbe']} | {t['firstRefund']} | {t['firstEligible']} | "
                     f"{len(t['different'])} |")
    lines.extend([
        "", "The fixture evaluates `Returning` after `Step` and calls `X2BusterControl.Intersects` "
        "with a radius-seven weapon box and the 12 × 28 player box centered one pixel above its origin. "
        "This follows the order in `X1BoomerangCutterWeapon.OnThink`. Eligibility is a measured "
        "predicate, not a live session refund. The retired native slot is excluded from the motion "
        "comparison. Verify the no-cargo and no-hit conditions when moving the return check.", "",
        "## Charged Boomerang Cutter", "",
        "Use [offset zero](../native-code/x1/x1-shared-83a232.md), both directions and an available "
        "child slot. Run the weapon pass before the [child](../native-code/x1/x1-shared-8782cc.md). "
        "The child reads the old image parity to choose a history position before advancing its marker. "
        "The measured property `TrailPosition` is read after `Step`, alongside `TrailImage`. "
        "The effect calls these through the owner in `X1BoomerangCutterTrail.Sync`. The first child "
        "visit initializes the slot, so only visits 1 through 39 compare positions.", "",
        "| Facing | Blade or marker differences out of 40 | Trail position differences out of 39 | First different visit |",
        "| --- | ---: | ---: | ---: |"])
    for side in ("Left", "Right"):
        t = s["charged"+side]
        lines.append(f"| {side} | {len(t['different'])} | {t['shadowDifferent']} | {t['firstShadow']} |")
    lines.extend(["", "| Facing | Visit | Native trail marker | Native X | Native Y | Managed X | Managed Y |",
                  "| --- | ---: | ---: | ---: | ---: | ---: | ---: |"])
    for side in ("Left", "Right"):
        for row in s["charged"+side]["examples"]:
            lines.append(f"| {side} | " + " | ".join(map(str, row)) + " |")
    lines.extend([
        "", "## Shotgun Ice", "",
        "Start the [sled](../native-code/x1/x1-shared-83a3c4.md) at (128,80) with no rider, "
        "a flat solid row at Y=96 and camera (0,0). The C# terrain callback clamps a candidate center "
        "at or below Y=86 to that height and returns floor bit 4. The native movement phase begins "
        "on visit 87. The first horizontal step is visit 88. Compare the displacement and stored "
        "velocity separately. The native acceleration can be armed again after landing.", "",
        "| Facing | Visit | Native ΔX | Managed ΔX | Native stored VX | Managed stored VX | Native X | Managed X |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
    for side in ("Left", "Right"):
        t = s["sled"+side]
        for a, b in zip(t["native"], t["managed"], strict=True):
            lines.append(f"| {side} | {a[0]} | {a[1]} | {b[1]} | {a[2]} | {b[2]} | {a[3]} | {b[3]} |")
    lines.extend([
        "", "## Verification", "",
        "Run `python -B tools/parity/native_weapon_timing.py` with the X1 USA v1.0 revision to "
        "recompute the native traces and compare against the versioned managed samples. "
        "Use `--compare-managed` to rebuild the source controllers and flag changed measurements. "
        "Use `--compare-managed --write` to record a reviewed update. The report covers the same "
        "426 samples per side of the comparison. It does not measure entity ordering outside these "
        "calls, carried items, player correction on the sled or rendering.", ""])
    return {"README.md": "\n".join(lines), "observations.json": json.dumps(r, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh .NET measurement")
    image = asm.load_game("X1")
    data = report(image, managed()) if args.compare_managed else recorded(image)
    for name, row in data["summary"].items():
        print(name, row["different"], row.get("firstEligible"), row.get("shadowDifferent"))
    asm.verify(documents(data), DEST, args.write)


if __name__ == "__main__":
    main()
