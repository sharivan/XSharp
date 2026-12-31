"""B406. Follow the real X2StageCampaign completion callback to BaseEngine.LevelLoading."""
import argparse
from hashlib import sha256
from pathlib import Path
from typing import NamedTuple

import annotated_routines as asm
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
import managed_x2_sigma_departure as host
from native_x1_factory_chute import check


DEST = asm.ROOT / "docs/parity/cloud-reviews/b406-rematch-reload.md"
PACKAGE = "XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel"
PACKAGE_ID = "b82a9cfb0b0467106cd5954a6325913513d07a21c1ec53d6970e969aa9debdd1"
ADDITIONAL = tuple("XSharp/Engine/" + name + ".cs" for name in (
    "AssetPrecache", "IO/JsonLevelLoader", "IO/LevelPackage", "IO/X2RematchRooms", "Entities/Checkpoint"
)) + ("XSharp.Tests/X2WaterStageTests.cs", "XSharpShared/Engine/Consts.cs",
      "XSharp.Gameplay.X2/X2StageProgress.cs", "XSharp.Gameplay.X2/X2StageProgress.Handoff.cs",
      "XSharp.Gameplay.X2/X2SelectedStage.cs")


def check_sources():
    host.check_sources()
    for file in ADDITIONAL:
        check(source_bytes(file, revision=host.BUILD) == source_bytes(file, revision=host.REVISION),
              f"Unexpected source difference in {file}")
    for ref in (host.BUILD, host.REVISION):
        check(sha256(source_bytes(PACKAGE, revision=ref)).hexdigest() == PACKAGE_ID,
              "Unexpected stage-12 package revision")


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var checkpointRef = suite.GetNestedType("X2WaterCheckpointReference", BindingFlags.NonPublic);
var path = Console.ReadLine();
var package = LevelPackage.Read(path);
X2StageCampaign Select(LevelDefinition stage)
{
    var block = new byte[X2StageProgress.ByteCount];
    void Set(int a, byte b) => block[a - X2StageProgress.Address] = b;
    Set(0x1FAD, 12);
    Set(0x1FAE, 3);
    Set(0x1FB3, 3);
    Set(0x1FD1, 16);
    Set(0x1FD2, 1);
    Set(0x1FD5, 63);
    for (int i = 0; i < 8; i++) Set(0x1FBB + 2*i, 0xDC);
    var progress = X2StageProgress.Read(block);
    int presses = 0;
    var selector = progress.Selector;
    for (int i = 0; i < 800 && selector.Handoff is null; i++)
    {
        if (selector.PendingWork is {} work) selector.CompleteWork(work);
        else
        {
            bool press = selector.Mode == 0 && selector.Phase == 10;
            if (press) presses++;
            selector.Advance(press ? Keys.START : Keys.NONE);
        }
    }
    var selected = progress.PrepareStage(stage);
    if (presses != 1 || selected.Handoff.Stage != 12 || selected.Handoff.Checkpoint != 0)
        throw new InvalidDataException("Unexpected entry route");
    return selected.CreateCampaign("fortress");
}

while (Console.ReadLine() is string input)
{
    var control = input.Split(' ');
    bool bypass = control[0] == "short", map = control[1] == "yes";
    int current = int.Parse(control[2]), fallback = int.Parse(control[3]);
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    foreach (string name in new[] {"Victory", "PreTeleporting"})
        engine.GetSpriteSheetByName("X").AddFrameSquence(name)
            .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
    var room = suite.GetMethod("PrepareX2VictoryRoom", instance).Invoke(fixture, new object[]{(ushort)12});
    var player = (Player)room.GetType().GetField("Item1").GetValue(room);
    var stage = LevelDefinition.FromFile(path);
    var selection = new LevelDefinition("map", () => throw new InvalidDataException("Selection requested"));
    var manager = new X2StageCampaign("fortress", [stage, selection], stage.Id) {
        StageSelectionLevelId = map ? selection.Id : null
    };
    bool selected = control[1] == "selected";
    if (selected) manager = Select(stage);
    else manager.Context.NativeStageVariant = 3;
    bool CompleteInventory() =>
        manager.Context.DefeatedMavericks.TryGetValue(OriginalGame.X2, out var cleared) &&
        cleared.SetEquals(Enumerable.Range(1, 8)) && manager.Context.WeaponEnergy.Count == 8;
    if (manager.Context.NativeStageVariant != 3 || CompleteInventory() != selected)
        throw new InvalidDataException("Unexpected entry campaign");
    void Property(string key, object value) => typeof(BaseEngine).GetProperty(key, instance).SetValue(engine, value);
    void Field(string key, object value) => typeof(BaseEngine).GetField(key, instance).SetValue(engine, value);

    // Empty collections normally initialized on startup and cleared by UnloadLevel.
    foreach (var key in new[] {"aliveEntities", "freezingSpriteExceptions", "checkpoints", "precachedPalettes"})
        Field(key, Activator.CreateInstance(typeof(BaseEngine).GetField(key, instance).FieldType));
    foreach (var key in new[] {"sprites", "huds"})
    {
        var type = typeof(BaseEngine).GetField(key, instance).FieldType.GetElementType();
        var layers = Array.CreateInstance(type, Consts.NUM_SPRITE_LAYERS);
        for (int i = 0; i < layers.Length; i++) layers.SetValue(Activator.CreateInstance(type), i);
        Field(key, layers);
    }
    Property(nameof(BaseEngine.GameManager), manager);
    Property(nameof(BaseEngine.CurrentLevelDefinition), stage);
    Property(nameof(BaseEngine.FadingControl), new FadingControl());
    Property(nameof(BaseEngine.CurrentLevelPackage), package);
    Property("X2RematchMask", (byte)255);
    var loader = new JsonLevelLoader(package.ForResources(package.DefaultResources), package);
    int count = loader.CheckpointCount;
    if (loader.Stage != 12 || count != 10 || !package.HasX2RematchHub)
        throw new InvalidDataException("Unexpected checkpoint directory");
    Field("customLevel", loader);
    Field("customCheckpoint", (ushort)fallback);
    Field("customLevelPath", path);
    if (current >= 0) Field("currentCheckpoint", Activator.CreateInstance(checkpointRef, (ushort)current));
    if ((engine.CurrentCheckpoint?.Point ?? 65535) != (current < 0 ? 65535 : current))
        throw new InvalidDataException("Current checkpoint mismatch");

    player.Visible = true;
    engine.Camera.Top = player.Origin.Y.Floor() - 159;
    engine.FinishX2Rematches(player);
    if (bypass) player.X2VictoryBypass = true;
    var tick = player.GetType().GetMethod("Tick", instance);
    var phase = typeof(Player).GetField("x2VictoryPhase", instance);
    int visits = 0, fadeCalls = 0;
    bool Complete() => manager.Context.CompletedStages.Contains(stage.Id);
    void VerifyProgress()
    {
        if (engine.X2RematchMask != 255 || !Complete() || manager.Context.NativeStageVariant != 4)
            throw new InvalidDataException("Unexpected progress before the callback");
    }
    engine.LevelLoading += e => {
        var checkpoint = typeof(BaseEngine).GetField("customCheckpoint", instance).GetValue(e);
        Console.WriteLine($"{input} {count} {visits} {fadeCalls} {e.CurrentStage} {checkpoint} " +
            $"{e.X2RematchMask} {manager.Context.NativeStageVariant} {Complete()} {e.CurrentLevelDefinition == stage} {CompleteInventory()}");
        throw new LoadObserved();
    };
    try
    {
        for (; visits < 400 && phase.GetValue(player).ToString() != "Fade"; visits++)
        {
            VerifyProgress();
            tick.Invoke(player, new object[]{Keys.NONE, true});
        }
        if (visits == 400 || player.Visible) throw new InvalidDataException("Missing departure");
        for (fadeCalls = 1; fadeCalls <= 62; fadeCalls++)
        {
            VerifyProgress();
            engine.FadingControl.DoFrame();
        }
        throw new InvalidDataException("Missing load");
    }
    catch (LoadObserved) {}
}
class LoadObserved : Exception {}
"""


class Trial(NamedTuple):
    speed: str
    map_id: str
    current: int
    fallback: int

    def text(self):
        return " ".join(map(str, self))


CASES = (
    Trial("normal", "no", -1, 0), Trial("normal", "yes", -1, 0),
    Trial("normal", "yes", -1, 1), Trial("normal", "yes", 0, 1),
    Trial("normal", "yes", 1, 0), Trial("normal", "no", 1, 0),
    Trial("short", "yes", 0, 1), Trial("short", "yes", 1, 0),
    Trial("normal", "selected", 1, 0), Trial("short", "selected", 1, 0),
)


def expected():
    return [f"{c.text()} 10 {66 if c.speed == 'short' else 388} 61 12 "
            f"{c.fallback if c.current < 0 else c.current} 0 4 True True {c.map_id == 'selected'}"
            for c in CASES]


def replay(directory):
    check_sources()
    directory = Path(directory).expanduser().resolve(strict=True)
    path = asm.ROOT / PACKAGE
    check(sha256(path.read_bytes()).hexdigest() == PACKAGE_ID, "Expected the pinned stage-12 input")
    records = list(documents(directory, host.SOURCES + ADDITIONAL, revision=host.REVISION))
    records.extend((str(path), *(c.text() for c in CASES)))
    rows = list(run_control(directory, PROGRAM, records, x2_gameplay=True))
    check(rows == expected(), f"Unexpected X2 campaign reload {rows}")
    return rows

def check_departure(directory):
    """Replay the complete B406 comparison with the newer binary and PDB documents."""
    directory = Path(directory).expanduser().resolve(strict=True)
    inputs = documents(directory, host.SOURCES, revision=host.REVISION)
    rows = list(run_control(directory, host.PROGRAM, inputs, x2_gameplay=True))
    check(rows == host.expected(), "Departure timings differ between field builds")
    return host.digest(rows)


def table():
    rows = []
    for line in expected():
        mode, manager, current, fallback, _, visits, fade, stage, point, mask, var, _, _, inventory = line.split()
        rows.append(f"| {mode} | {manager} | {'none' if current == '-1' else current} | {fallback} | "
                    f"{visits} | {fade} | {stage} | {point} | {mask} | {var} | {inventory} |")
    return "\n".join(rows)


def render():
    root = f"https://github.com/sharivan/XSharp/blob/{host.REVISION}"
    engine = root + "/XSharp/Engine"
    selector = root + "/XSharp.Gameplay.X2"
    return f"""# B406 · The compiled X2 campaign reloads the rematch room

**The stage-12 callback selects stage 12 again and clears the rematch
mask.** In the hub control the requested checkpoint is one. The campaign
keeps variant four, the completed level ID, the eight weapon entries and
the eight recorded Maverick defeats. Enabling the short departure changes
the timing alone. Registering a map destination alone also leaves this
load request unchanged.

This follows [the native exit and selector comparison](b406-sigma-departure.md).
That study ended its host run at the campaign callback. Here the
production `X2StageCampaign` receives the callback and the observer stops
at the **next level-load request**. Hooking `LevelLoading` gives the stage,
checkpoint and progression before camera, player or room creation. The
test makes no claim about the visible scene after installation.

## Measurement on the December 31 build

The [tested build `{host.REVISION[:9]}`]({root.replace('/blob/', '/tree/')}) has all ten checkpoint
entries, including the hub. Its portable symbols identify
{len(host.SOURCES + ADDITIONAL)} source documents used for the probe. The check also pins the existing
stage-12 package. The 461 player, callback and selector records of the
[earlier build](b406-sigma-departure.md#compiled-host-comparison) replay
identically on this binary, including the extra celebration, the long wait
and the short-path control. This addresses that comparison's pending
binary check. It does not establish general equality of the two builds.

The grounded test player enters `FinishX2Rematches` with a full room mask
and variant three. The campaign gets credit and variant four immediately.
The stock path uses neutral player ticks. The short control sets only
`X2VictoryBypass` after that call. From the initial request through the
last call before load, the probe checks that mask $FF, the credit and
variant four remain in place. The player clock stops on the first visit
in `Fade`, then an independent loop advances `FadingControl.DoFrame`.

- `no` and `yes` are campaigns constructed with the existing package.
  Only `yes` registers an explicit stage-selection destination. Neither
  preloads the eight acquired weapons. An attempted map open would stop
  these controls at its own marker.
- `selected` starts with the real stage selector. A 45-byte progression
  fixture supplies variant three, an open map, cursor 63, prior stage 12,
  three lives, 16 HP and eight acquired weapon words of $DC00. One Start
  edge chooses stage 12, checkpoint zero. The test uses
  [`PrepareStage`]({selector}/X2StageProgress.Handoff.cs#L18) and
  [`CreateCampaign`]({selector}/X2SelectedStage.cs) to bind the package.
  The resulting context starts with all eight weapons and defeats. The
  last column checks the eight weapon entries and exact set of cleared
  stage numbers again at load.
- The current checkpoint in the exit room comes from a test reference.
  The fallback is `customCheckpoint`. Opposing values expose precedence.
  The battle, arrival at the hub, message and selector presentation are
  outside these host controls. [B405](b405-sigma-hub.md) covers the
  native message.

| path | map or entry | current | fallback | player ticks | fade calls | requested stage | requested point | mask | variant | all eight retained |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
{table()}

In every row the level definition is still the original stage package
and the completion flag remains recorded. A present checkpoint wins over
the fallback, including a current zero. The controls with neither weapons
nor defeat credits start and end without a full inventory.

## Where the two decisions diverge

1. [`FinishX2Rematches`]({engine}/X2RematchProgress.cs#L52) marks the
   level complete and records variant four. The long player path is a
   separate issue at [`SkipX2VictoryPose`]({engine}/StageProgress.cs#L159).
2. The [fade callback]({engine}/BaseEngine.cs#L7509) delegates to the
   installed manager. In this ordinary rematch the
   [campaign handler]({engine}/Games/GameManager.cs#L601) falls through to
   [`ReloadLevel`]({engine}/Games/GameManager.cs#L382). The registered map
   does not receive this callback in the tested context.
3. The [package reload]({engine}/BaseEngine.cs#L3062) forwards the current
   stage and checkpoint or its fallback. The
   [rematch preparation]({engine}/X2RematchProgress.cs#L31) clears the
   mask for a fresh load. The [load event]({engine}/BaseEngine.cs#L3164)
   then exposes stage 12 with zero bits set.
4. The [selector branch]({selector}/X2StageSelectControl.cs#L249) can
   resolve stage five on a **new** confirmation with variant four. The
   separate native and managed confirmation controls in B406 demonstrate
   this. None of these ten callback paths invokes that selection before
   requesting the original package.

For the engine, test these as two separate changes. After correcting the
celebration, inspect the post-fade destination and preserve the selected
campaign context. Determine the native transition immediately following
the final stage scan before prescribing a particular map or direct-load
policy. The independent stage-five confirmation does not prove that
transition is automatic. The next useful host endpoint is the first
controllable player visit in the newly installed level.

## Reproduction

Provide a trusted .NET 9 test build of `{host.REVISION}` with
portable symbols and the X2 rematch metadata enabled. The standard
stage-12 package must match the original file in this repository. No
package is modified, rendered, copied to a report or installed as a new
level. Use an external temporary directory. The default page and
offline tests use the checked records. The live option compares all ten
load requests and all 461 earlier records again.

```sh
python tools/parity/managed_x2_rematch_reload.py --write
python tools/parity/managed_x2_rematch_reload.py --build "$XSHARP_TEST_X2_RELOAD_BUILD"
python -m unittest tools/parity/test_x2_rematch_reload.py -v
```

| observation | SHA-256 |
|---|---|
| stage input file | `{PACKAGE_ID}` |
| ten load records, ASCII with LF | `{host.digest(expected())}` |
| 461 replay records, ASCII with LF | `{host.digest(host.expected())}` |
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--build")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.build:
        replay(args.build)
        check_departure(args.build)
    else:
        check_sources()
    page = render()
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate B406 rematch reload with --write")


if __name__ == "__main__":
    main()
