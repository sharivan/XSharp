"""Trace X3 nonlethal spikes from floor and wall contact to player HP."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture

DEST = asm.ROOT / "docs/parity/native-spike-damage"
STAGE = {0: 8, 1: 4}
CONTACT = {0: "Floor", 1: "Right wall"}
ARMOR = ("None", "Body", "Enhanced")
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
         "XSharp/Engine/Entities/PlayerBodyBarrier.cs", "XSharpShared/Engine/Consts.cs",
         "XSharp/Engine/Collision/SpriteCollider.cs", "XSharp/Engine/PlayerArmor.cs",
         "XSharp.Tests/PlayerCaptureTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "tools/parity/test_x3_collision_dynamic.py", "tools/parity/native_managed_fixture.py",
         "tools/parity/native_spike_damage.py")
FIXTURE = r"""
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.Levels;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0,0)]
    [InlineData(0,1)]
    [InlineData(0,2)]
    [InlineData(0,3)]
    [InlineData(0,4)]
    [InlineData(0,5)]
    [InlineData(1,0)]
    [InlineData(1,1)]
    [InlineData(1,2)]
    [InlineData(1,3)]
    [InlineData(1,4)]
    [InlineData(1,5)]
    public void ResearchNonLethalSpike(int side, int mode)
    {
        var manager = new DemoGameManager("spikes", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x3");
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        if (mode % 2 != 0) player.MakeInvincible(60);
        if (mode >= 2) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3, mode >= 4));
        Assert.Equal((FixedSingle)16, player.Health);
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.NON_LETHAL_SPIKE);
        if (side == 0)
        {
            player.Fall();
            player.Origin = (136, 80);
            player.Origin += (0, 95 - player.CollisionBox.Bottom);
            player.Velocity = (0, 1);
        }
        else
        {
            player.Walk(Direction.RIGHT);
            player.Origin = (112, 104);
            player.Origin += (127 - player.CollisionBox.Right, 0);
            player.Velocity = (1, 0);
        }
        var rows = new List<int[]>();
        for (int visit = 1; visit <= 4; visit++)
        {
            player.Tick(side == 0 ? Keys.NONE : Keys.RIGHT);
            rows.Add([visit, player.Health.Floor(), player.TakingDamage ? 1 : 0,
                      player.LandedOnNonLethalSpike ? 1 : 0, player.TouchingNonLethalSpikeRight ? 1 : 0,
                      player.Origin.X.RawValue, player.Origin.Y.RawValue, player.IsDamageImmune ? 1 : 0]);
        }
        var root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"spike-{side}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def collect(root):
    return {f"{side}-{mode}": json.loads((root/f"spike-{side}-{mode}.json").read_text(encoding="utf-8"))
            for side in STAGE for mode in range(6)}


def managed():
    return run_fixture({"SpikeResearch.cs": FIXTURE}, "FullyQualifiedName~ResearchNonLethalSpike", collect)


def native(image):
    from test_x3_collision_dynamic import spike_damage
    return spike_damage(image)


def recorded():
    data = json.loads((DEST/"comparison.json").read_text(encoding="utf-8"))
    return {r["key"]: r["managedVisits"] for r in data["cases"]}, data["inputs"]


def report(events, measured, hashes=None):
    expected = {(stage, armor, immune) for stage in STAGE.values() for armor in range(3)
                for immune in (False, True)}
    if set(events) != expected or set(measured) != {f"{s}-{m}" for s in STAGE for m in range(6)}:
        raise ValueError("Incomplete armor and immunity matrix")
    if hashes is None:
        hashes = {path: sha256((asm.ROOT/path).read_bytes()).hexdigest() for path in FILES}
    cases = []
    for side, stage in STAGE.items():
        for mode in range(6):
            armor, flag = divmod(mode, 2)
            raw, hp, barrier = events[stage, armor, bool(flag)]
            key = f"{side}-{mode}"
            visits = measured[key]
            if (len(visits) != 4 or any(
                    len(row) != 8 or any(type(v) is not int for v in row)
                    or row[0] != visit or not 0 <= row[1] <= 16
                    or any(row[col] not in (0, 1) for col in (2, 3, 4, 7))
                    for visit, row in enumerate(visits, 1))):
                raise ValueError(f"Invalid or incomplete spike trajectory for {key}")
            if flag and not any(row[3+side] for row in visits):
                raise ValueError(f"An immune control must actually touch the spike for {key}")
            first = next((row[0] for row in visits if row[1] != 16), None)
            cases.append(dict(key=key, side=CONTACT[side], stage=stage, armor=ARMOR[armor], immune=bool(flag),
                              requested=raw, nativeHP=hp, barrierFlags=barrier, managedHP=visits[-1][1],
                              firstLoss=first, deltaHP=visits[-1][1]-hp, managedVisits=visits))
    return dict(game="X3", romSha1=asm.REVISIONS["X3"], inputs=hashes, cases=cases)


def documents(events, measured, hashes=None):
    data = report(events, measured, hashes)
    lines = [
        "# X3 player damage on nonlethal spikes", "",
        "Compare the remaining HP after a single contact from 16 HP. The "
        "[recorded observations](comparison.json) include all four managed physics visits. "
        "The native and managed paths start at different distances from the hazard. "
        "The first managed loss is a fixture visit number, separate from the damage comparison.", "",
        "| Surface | Body | Immune | Native request | Native HP | Barrier bits | Managed HP | First loss | Δ HP |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for r in data["cases"]:
        lines.append(f"| {r['side']} | {r['armor']} | {'Yes' if r['immune'] else 'No'} | "
                     f"{r['requested']} | {r['nativeHP']} | `{r['barrierFlags']:02X}` | {r['managedHP']} | "
                     f"{r['firstLoss'] or '–'} | {r['deltaHP']:+d} |")
    lines += [
        "", "## Native contact", "",
        "Load the original foreground in stage 04 or 08. Use descriptor `$B404` and run "
        "`$00:D9F7` up to `$00:DA08`. The stage 04 right wall is tested from (4025,1136) "
        "to (4026,1136). Stage 08 uses (5688,1184) to (5688,1185) for a floor contact. "
        "In both cases the [collision code](../native-code/x3/x3-shared-04c8e4.md) writes 2 "
        "to `$09FE` before admission. Immunity leaves this request in memory but skips "
        "[damage](../native-code/x3/x3-service-04d06f.md) at `$04:D06F`.", "",
        "Test the body flag `$1FD1.2` and enhancement `$1FD7.6` with `$0A62` zero and one. "
        "The result is the low seven bits of `$09FF`. Bit 7 asks for a display refresh. "
        "The test executes `$03:8FED` and checks that the displayed HP remains 14, 15 or 16. "
        "The barrier column contains the byte at `$1FFF` in hexadecimal. These contacts "
        "do not require wall kicking, an attack or a lethal tile.", "",
        "## Managed contact", "",
        "Use the X3 physics profile with the actual Player test subclass and one "
        "`CollisionData.NON_LETHAL_SPIKE` tile at (128,96). Approach from the top at X=136 "
        "with bottom 95 and downward velocity 1, or from the left at Y=104 with right edge "
        "127 and horizontal velocity 1. The floor case ticks with no buttons. Hold Right for "
        "the side case. Equipment is assigned through `EquipArmor`. Immune controls call "
        "`MakeInvincible(60)` before the first tick. Audio uses in-memory mocks.", "",
        "Check `Player.OnBlockedRight` and `Player.OnLanded`, both of which pass "
        "`NON_LETHAN_SPIKE_DAMAGE` to the ordinary damage pipeline. Compare the base amount "
        "before changing `ApplyArmorDamage`. The common constant also has callers in other "
        "profiles. Keep X1 and X2 separate until their own contact paths have been measured.", "",
        "The final column subtracts native HP from managed HP. Managed rows give visit, HP, "
        "taking damage, floor and right spike flags, raw X and Y in 1/65536 pixels, and immunity. "
        "Recoil can move X away from the tile on the first damage visit. The immune controls "
        "verify both material tests independently of that displacement. This comparison omits "
        "full stage playback, death, barrier expiration and subsequent hits.", "",
        "## Recheck", "",
        "Use `python -B tools/parity/native_spike_damage.py` with the pinned X3 image. "
        "Use `--compare-managed` for a fresh device-free .NET 9 build. "
        "After reviewing new measurements, use `--compare-managed --write` to publish them.", ""]
    return {"README.md": "\n".join(lines), "comparison.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-managed", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Recording requires .NET")
    events = native(asm.load_game("X3"))
    measured, hashes = (managed(), None) if args.compare_managed else recorded()
    docs = documents(events, measured, hashes)
    asm.verify(docs, DEST, args.write)
    for case in json.loads(docs["comparison.json"])["cases"]:
        print(case["key"], case["nativeHP"], case["managedHP"])


if __name__ == "__main__":
    main()
