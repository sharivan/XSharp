"""Compare Thunder Slimer admission and the BG2 handoff in X1 stage 06."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_slimer_anchor as slimer


DEST = asm.ROOT / "docs/parity/native-slimer-anchor"
FILES = (
    "XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs",
    "XSharpShared/Engine/Enemies/X1/ThunderSlimerControl.cs",
    "XSharp/Engine/Entities/Logical/BackgroundFollow.cs", "XSharp/Engine/Entities/Logical/BackgroundTransition.cs",
    "XSharp/Engine/World/World.cs", "XSharp/Engine/World/Layout.cs", "XSharp/Engine/World/LayoutMapChanges.cs",
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/NativeThunderSlimer.cs", "XSharp/Engine/StageProgress.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/Entities/Player.cs", "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/StageEffectsTests.cs", "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/LocalMapChangesTests.cs",
    "XSharp.Tests/X1BackgroundTransitionTests.cs", "XSharp.Tests/X2BackgroundTransitionTests.cs",
    "XSharp.Tests/VolumeControllerTests.cs", "XSharp.Tests/ThunderSlimerTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_layouts.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/test_x1_bank81_successors.py",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_carrier_readers.py",
    "tools/parity/native_checkpoints.py", "tools/parity/native_x1_flooded_pools.py",
    "tools/parity/test_x1_bomb_slot_order.py", "tools/parity/test_x1_pool_transfers.py",
    "tools/parity/test_x1_plant_pages.py", "tools/parity/test_x1_slimer_anchor.py",
    "tools/parity/native_slimer_anchor.py",
)
CS_NAME = "SlimerAnchorResearch.cs"
FILTER = "FullyQualifiedName~ResearchSlimerAnchor"
CASES = ("slimer_live", "slimer_anchor")
COLUMNS = slimer.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Moq;
using Moq.Protected;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SlimerAnchorResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResearchSlimerAnchor(bool diagnostic)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        void Set(string name, object value) => typeof(BaseEngine).GetField(name, Local)!.SetValue(engine, value);
        Set("playerProfile", PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, Activator.CreateInstance(typeof(World), Local, null, [8, 16], null));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(2816, 768, 2816, 224);
        for (int i = 0; i <= 198; i++) engine.World.ForegroundLayout.AddMap();
        foreach (int x in new[] { 2896, 3072 })
            for (int y = 912; y <= 944; y += 16)
                engine.World.ForegroundLayout.AddMap((x, y));
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        player.NoClip = true;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((2880, 753), false);
        var spawn = Host.GetMethod("SpawnTestController", Local)!;
        var follow = (BackgroundFollow)spawn.MakeGenericMethod(typeof(BackgroundFollow)).Invoke(host, null)!;
        follow.TargetName = "power_plant_background";
        follow.Change((0,384), BackgroundFollowMode.Half);
        var marker = (BackgroundTransition)spawn.MakeGenericMethod(typeof(BackgroundTransition)).Invoke(host, null)!;
        marker.Target = follow.TargetName;
        marker.BandMode = BackgroundBandMode.Vertical;
        marker.MinimumY = 768;
        marker.MinimumX = 2816;
        marker.MaximumX = 3104;
        marker.HiddenTicks = 0;
        marker.FirstPage = (0, 1024);
        marker.SecondPage = (256, 1024);
        var pass = Host.GetMethod("AdvanceBackgroundEntrance", Local)!;
        void Background() => pass.Invoke(host, [follow, marker]);
        player.Origin = (2880, 768);
        for (int i = 0; i < 35; i++) Background();
        Assert.True(follow.BackgroundVisible);
        Assert.Equal(new Vector(256, 1024), follow.BackgroundCameraPosition);
        Assert.Equal(BackgroundFollowMode.Hold, follow.Mode);

        Host.GetMethod("PrepareFacingSprite", Local)!.MakeGenericMethod(typeof(ThunderSlimer))
            .Invoke(host, ["X1.ThunderSlimer", "Original", 1]);
        var dummy = new byte[128];
        for (int i = 0; i < 64; i += 2) dummy[i] = 64;
        dummy[64] = 255;
        Set("slimerScripts", dummy);
        var enemy = engine.Entities.Create<ThunderSlimer>(new { Origin = new Vector(3126, 929) }).Target;
        typeof(Entity).GetProperty("CameraEventSlotAddress", Local)!.SetValue(enemy, (ushort)0x0E68);
        enemy.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [enemy]);
        typeof(ThunderSlimer).GetField("outage", Local)!.SetValue(enemy, true);
        // Measured rightward player inputs and camera coordinates from the native trace.
        // Camera movement is supplied separately before and after the actor update.
        int[] playerX =
        [
            2976, 2977, 2978, 2979, 2980, 2980, 2981, 2982, 2984, 2985, 2987, 2988,
            2990, 2991, 2993, 2994, 2996, 2997, 2999, 3000, 3002, 3003, 3004, 3006,
            3007, 3009, 3010, 3012, 3013, 3015, 3016, 3018, 3019, 3021, 3022, 3024,
            3025, 3027, 3028, 3029, 3031, 3032, 3034, 3035, 3037, 3038, 3040, 3041,
            3043, 3044, 3046, 3047, 3049, 3050, 3051, 3053, 3054, 3056, 3057, 3059,
            3060, 3062, 3063, 3065, 3066, 3068, 3069, 3071, 3072, 3074, 3075, 3076,
            3078, 3079, 3081, 3082, 3084, 3085, 3087, 3088, 3090, 3091, 3093, 3094,
            3096, 3097, 3098, 3100, 3101, 3103, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104,
            3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3104, 3105, 3106, 3107,
            3108, 3108, 3110, 3111, 3113, 3114, 3116, 3117, 3119, 3120, 3122, 3123,
            3125, 3126, 3127, 3129, 3130, 3132, 3133, 3135, 3136, 3138, 3139, 3141,
            3142, 3144, 3145, 3147, 3148, 3149, 3151, 3152, 3154, 3155, 3157, 3158,
            3160, 3161, 3163, 3164, 3166, 3167, 3169, 3170, 3172, 3173, 3174, 3176,
            3177, 3179, 3180, 3182, 3183, 3185, 3186, 3188, 3189, 3191, 3192, 3194,
            3195, 3196, 3198, 3199, 3201, 3202, 3204, 3205, 3207, 3208, 3210, 3211,
            3213, 3214, 3216, 3217, 3219, 3220, 3221, 3223, 3224, 3226, 3227, 3229,
            3230, 3232, 3233, 3235, 3236, 3238, 3239, 3241, 3242, 3243, 3245, 3246,
            3248, 3249, 3251, 3252, 3254, 3255, 3257, 3258, 3260, 3261, 3263, 3264,
            3266, 3267, 3268, 3270, 3271, 3273, 3274, 3276, 3277, 3279, 3280, 3282,
            3283, 3285, 3286, 3288, 3289, 3290, 3292, 3293, 3295, 3296, 3298, 3299,
        ];
        var rows = new List<int[]>();
        var align = typeof(Player).GetMethod("AlignX1LogicClock", Local)!;
        engine.RNG.UpdateSeed(0x1234);
        int left = 2848, top = 768;
        void CameraAt(int x, int y)
        {
            engine.Camera.SetOrigin((x + 128, y + 128), false);
            Assert.Equal(new Vector(x, y), engine.Camera.LeftTop);
        }
        for (int t = 1; t <= playerX.Length; t++)
        {
            int px = playerX[t - 1];
            int next = t < 91 ? px - 128 : System.Math.Min(3072, 2976 + (t - 91) * 2);
            int ntop = t is (>= 197 and <= 199) or (>= 204 and <= 207) ? 769 : 768;
            player.Origin = (px, 943);
            align.Invoke(player, [unchecked((byte)t)]);
            Assert.Equal(unchecked((byte)t), player.X1LogicCounter);
            CameraAt(left, top);
            foreach (string action in new[] { "PreThink", "DoFrame", "PostThink" })
                typeof(Entity).GetMethod(action, Local)!.Invoke(enemy, null);
            CameraAt(next, ntop);
            if (diagnostic && t >= 26)
                follow.ApplyCameraAnchor(new Vector(72, 1112) - enemy.Origin.RoundToFloor());
            if (t <= 91) Background();
            else Host.GetMethod("StepScenery", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [follow]);
            rows.Add([t, px, left, next, top, ntop, enemy.Origin.X.Floor(), enemy.Origin.Y.Floor(),
                follow.BackgroundCameraPosition.X.Floor(), follow.BackgroundCameraPosition.Y.Floor(),
                follow.BackgroundVisible ? 1 : 0, enemy.ContactDamage != 0 ? 1 : 0]);
            left = next;
            top = ntop;
        }
        string key = diagnostic ? "slimer_anchor" : "slimer_live";
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    rows = slimer.slimer_trace(asm.load_game("X1"))[0]
    return {key: rows for key in CASES}


def _check(rows):
    visits.require_visits(rows, slimer.END, len(COLUMNS))
    last = [2848, 768]
    for row in rows:
        if [row[2], row[4]] != last:
            raise ValueError("Discontinuous camera coordinates")
        last = [row[3], row[5]]
        if any(v not in (0, 1) for v in row[10:]):
            raise ValueError("Invalid visibility or damage field")
        if any(v < -32768 or v > 32767 for v in row[1:10]):
            raise ValueError("Invalid pixel coordinate")


def _changes(pairs, start, end):
    positions = [a[0] for a, b in pairs if a[start:end] != b[start:end]]
    return dict(count=len(positions), first=positions[0] if positions else None,
                last=positions[-1] if positions else None)


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected scenario")
    result = {}
    for key in CASES:
        a, b = samples[key], observations[key]
        _check(a)
        _check(b)
        if a != samples["slimer_live"]:
            raise ValueError("Different native histories across controls")
        pairs = list(zip(a, b))
        if any(ra[:6] != rb[:6] for ra, rb in pairs):
            raise ValueError("Unpaired player or camera coordinates")
        if key == "slimer_anchor":
            for rb, production in zip(b, observations["slimer_live"]):
                if rb[:8] != production[:8] or rb[10:] != production[10:]:
                    raise ValueError("Diagnostic changed another output")
                expected = production[8:10] if rb[0] < 26 else [rb[3]+72-rb[6], rb[5]+1112-rb[7]]
                if rb[8:10] != expected:
                    raise ValueError("Diagnostic missed the post-camera anchor")
        result[key] = dict(rows=len(a), body=_changes(pairs, 6, 8), background=_changes(pairs, 8, 10),
                           contact=_changes(pairs, 11, 12), any=_changes(pairs, 6, 12),
                           fields={name: sum(r[i] != s[i] for r, s in pairs) for i, name in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Thunder Slimer and the held background", "",
        "In Spark Mandrill’s stage, event 40 leaves BG2 at (256, 1024). Actor 41 starts "
        "closing the corridor. Visit 1 is the first actor call after admission. "
        "Each cell gives the number of differing visits out of 300 and, where applicable, "
        "the first and last mismatch.", "",
        "| Managed scenario | Body | BG2 coordinates | Contact value enabled | Any field |",
        "| --- | ---: | ---: | ---: | ---: |",
    ]

    def span(d):
        if not d["count"]:
            return "0"
        label = str(d["first"]) if d["first"] == d["last"] else f"{d['first']}–{d['last']}"
        return f"{d['count']} ({label})"

    for key, label in zip(CASES, ("Controller callbacks", "External anchor control")):
        line = " | ".join(span(result[key][field]) for field in ("body", "background", "contact", "any"))
        lines.append(f"| {label} | {line} |")
    lines.extend([
        "", "## Call order", "",
        "Native map requests 4, 5 and 6 run on visits 1, 9 and 17. Visit 25 changes "
        "the substate. On 26 the body moves to (3200, 832), sets its pivot to (72, 1112) "
        "and stores the contact descriptor at $84:AEF3. The held background accepts "
        "the actor only if $1F27 is zero and $1E89 equals 12. After the action, "
        "$84:B40E publishes the current slot in $1F2E. After the camera moves, "
        "$80:D55D consumes that word and clears it. The resulting scroll is the "
        "new camera top left plus the pivot minus the actor’s new integer center.", "",
        "| Visit | Player X | Camera before → after | Body ROM / XSharp | BG2 ROM / XSharp / control |",
        "| ---: | ---: | --- | --- | --- |",
    ])

    def point(values):
        return f"({values[0]}, {values[1]})"

    for t in (1, 25, 26, 91, 139, 140, 164, 197, 200, 287, 288, 300):
        a = samples["slimer_live"][t-1]
        b, c = (observations[key][t-1] for key in CASES)
        lines.append(f"| {t} | {a[1]} | {point(a[2:6:2])} → {point(a[3:6:2])} | "
                     f"{point(a[6:8])} / {point(b[6:8])} | "
                     f"{point(a[8:10])} / {point(b[8:10])} / {point(c[8:10])} |")
    lines.extend([
        "", "The left edge moves 2879 → 2881 on visit 26. Reading it early would give "
        "−249 instead of −247. On visit 91 the transition retires at player X 3104. "
        "The camera reaches X 3072 after the actor on 139. The controller observes "
        "it on 140, requests maps 0, 1 and 2 on 140, 148 and 156 and releases the hold "
        "on 164. Camera top rises numerically by one on visits 197–199 and 204–207. "
        "On 288 the first pursuit step moves the body from X 3200 to 3201 before the "
        "slot is read. BG2 moves from −56 to −57 on that visit.", "",
        "The external control calls BackgroundFollow.ApplyCameraAnchor after the actor and "
        "camera from visit 26 onward. It uses the managed actor’s center and the same pivot. "
        "The regular path calls only the existing actor, transition and follow callbacks. "
        "Their difference isolates the scroll update in that path. This comparison stops at "
        "the controller coordinates. Separate line effects, graphics transfers and display "
        "output need independent measurements.", "",
        "The contact flag records nonzero native +$26 or managed ContactDamage. The ROM "
        "examines the second axis on visits 209–255 and misses the player vertically. "
        "A separate control places the target at the actor center just before visit 26. "
        "The original descriptor store then reaches the damage entry, where execution "
        "stops. Early damage during ordinary play remains unproven.", "",
        "## Inputs and limits", "",
        "Both sides advance the preceding background event to hold. On the ROM side a "
        "controlled camera jump admits marker 41. Corridor limits come from stage 06 CP1. "
        "The test starts a supported player at (2976, 945), requests Right every visit, "
        "runs the original action on stage collision data and omits the independent "
        "post-action device path and secondary contact source. The camera, actor and "
        "event sweeps run in their scheduler order. The step between the two markers, "
        "initial outage bit and player state are supplied, without playing through the shaft.", "",
        "The .NET 9 fixture supplies the recorded integer target X with Y 943, the camera "
        "coordinates on each side of the actor pass, and the outage flag. Both paths start "
        "with seed $1234 and use the low byte of the visit as the logic clock. The fixture "
        "creates ThunderSlimer at (3126, 929) and calls PreThink, DoFrame and PostThink, "
        "then steps BackgroundTransition and BackgroundFollow until marker retirement and "
        "only BackgroundFollow afterward. Blank map cells and an inert in-memory pose "
        "support these calls. Global frame scheduling, map rendering, random draw parity "
        "and projectile interactions remain outside the comparison.", "",
        "The native CSV carries the header shared with the managed CSV. Coordinates are "
        "integer pixels. Signed scroll values preserve the unwrapped offsets. The same "
        "native run supplies both scenarios. The comparison JSON records the input hashes. "
        "Set XSHARP_TEST_ROM_X1 to the approved image to replay the native side.", "",
        "~~~sh",
        "python -B tools/parity/native_slimer_anchor.py",
        "python -B tools/parity/native_slimer_anchor.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p 'test*slimer_anchor.py'",
        "~~~", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
