"""B164/B165. Isolated X2 USA submission order of the seven attached components."""
from pathlib import Path
import os
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents


CA = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2PararoidS38SmokeTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/Demos/MovieSceneGlobals.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
) + tuple("XSharp.Enemies.X2/Enemies/Functional/PararoidS38"+key+".cs" for key in (
    "", "Junk", "JunkMotion", "ComponentMotion", "Components", "CenterVisual", "Part", "Limb"))
PROGRAM = r"""
using XSharp.Enemies.X2;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
foreach (bool bounded in new[] { false, true })
{
    using var suite = (IDisposable)Activator.CreateInstance(fixture)!;
    var engine = (BaseEngine)fixture.GetField("engine", instance)!.GetValue(suite)!;
    void Call(string name, params object[] args) => fixture.GetMethod(name, instance)!.Invoke(suite, args);
    T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name, instance)!.GetValue(engine)!;
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    if (engine.CurrentGame != OriginalGame.X2) throw new InvalidOperationException("Check the selected game");
    engine.PlayerProfile = PlayerProfile.X2;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.UseOriginalObjectSlots = bounded;
    var alive = typeof(BaseEngine).GetField("aliveEntities", instance)!;
    alive.SetValue(engine, Activator.CreateInstance(alive.FieldType));
    Call("Set", "sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    Call("Set", "huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS)
         .Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
    Call("Prepare", typeof(PararoidS38));
    var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(PararoidS38Junk), typeof(PararoidS38Components),
        typeof(PararoidS38Part), typeof(PararoidS38CenterVisual), typeof(PararoidS38Limb) })
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
    foreach (var data in new[] { PararoidS38Part.Data, PararoidS38CenterVisual.Data })
    {
        var sheetType = fixture.GetNestedType("MemorySheet", BindingFlags.NonPublic)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(sheetType, true)!;
        EnemyDefinition.AddSequences(sheet, data);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
    }
    var body = engine.Entities.Create<PararoidS38>().Target;
    var chassis = engine.Entities.Create<PararoidS38Junk>().Target;
    chassis.Initialize(body, (100, 100));
    chassis.Spawn();
    engine.CompleteGameplaySpawns();
    var components = engine.Entities.Create<PararoidS38Components>().Target;
    components.Initialize(chassis, (100, 100));
    components.Spawn();
    var draws = new Dictionary<Sprite, BaseEngine.MovieDraw>();
    for (int t = 0; t < 6; ++t)
    {
        components.Advance((100 + t * 2, 100 - t), t < 2 || t == 5 ? Direction.LEFT : Direction.RIGHT, 2);
        engine.CompleteGameplaySpawns();
        engine.ObserveMovieDrawQueues(draws);
        foreach (var pair in draws.OrderBy(v => v.Value.Order))
        {
            var actor = pair.Key;
            int kind = actor switch {
                PararoidS38Part part => part.Motion.Subtype,
                PararoidS38Limb limb => limb.Motion.Subtype,
                PararoidS38CenterVisual => 132,
                _ => -1
            };
            if (kind < 0) continue;
            var draw = pair.Value;
            Console.WriteLine($"{(bounded ? 1 : 0)} {t} {kind} {draw.Group} {draw.Layer} {draw.Order} " +
                $"{actor.ControllerPriority} {(int?)actor.ReleasedQueue ?? -1} {(int?)actor.OriginalObjectPriority ?? -1} " +
                $"{(actor.Alive && actor.Visible ? 1 : 0)} {(actor.Direction == Direction.RIGHT ? 1 : 0)} " +
                $"{actor.Origin.X.Floor()} {actor.Origin.Y.Floor()} {actor.CurrentAnimation.CurrentFrame}");
        }
    }
}

public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X2;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
"""


def sample(directory, revision):
    folder = Path(directory).resolve(strict=True)
    return run_control(folder, PROGRAM, documents(folder, SOURCES, revision=revision), x2_enemies=True)



# For the center only, 0x84 is the host control's tag for type $14, subtype $04.
NATIVE_FRONT = (0, 2, 6, 0x84, 4, 8, 10)
HOST_BACK = (10, 8, 6, 0, 0x84, 4, 2)
ANIM = {0: 0, 2: 3, 4: 6, 6: 9, 8: 12, 10: 15, 0x84: 0}


class ComponentOrder(unittest.TestCase):
    def check(self, key, revision):
        rows = sample(os.environ[key], revision)
        self.assertEqual(len(rows), 84)
        for index, record in enumerate(rows):
            group, rank = divmod(index, 7)
            mode, turn = divmod(group, 6)
            part = HOST_BACK[rank]
            delay = 0 if part in (10, 0x84) else 2 if part in (6, 8) else 1
            previous = max(0, turn-delay)
            self.assertEqual(record.split(), list(map(str, [
                mode, turn, part, "actors", 0, rank, int(part in (0, 6, 8, 10)), 4, -1,
                1, int(2 <= turn < 5), 100+2*previous, 100-previous, ANIM[part],
            ])))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply ca446c28 .NET 9 test output")
    def test_ca446c28(self):
        self.check("XSHARP_TEST_CA_BUILD", CA)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Supply b278f85d .NET 9 test output")
    def test_b278f85d(self):
        self.check("XSHARP_TEST_B2_BUILD", B2)

    def test_changed_pairs_do_not_include_the_rear_arm(self):
        changes = [(a, b) for i, a in enumerate(NATIVE_FRONT) for b in NATIVE_FRONT[i+1:]
                   if HOST_BACK.index(a) < HOST_BACK.index(b)]
        self.assertEqual(changes, [(0, 2), (0, 0x84), (0, 4), (6, 0x84), (6, 4), (0x84, 4)])
        self.assertNotIn(8, {part for pair in changes for part in pair})


if __name__ == "__main__":
    unittest.main()
