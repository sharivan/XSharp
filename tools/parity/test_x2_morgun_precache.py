"""B159. Isolate the first guarded Morgun projectile allocation after a cold load."""
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2MorgunPathTests.cs",
    "XSharp.Tests/X2MorgunReviewTests.cs",
    "XSharp.Tests/StagePaletteRetentionTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/Morgun.cs",
    "XSharp.Enemies.X2/Factories.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharp/Engine/Entities/EntityAssetDependencies.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Graphics/PrecacheAction.cs",
    "XSharp/Engine/AssetPrecache.cs",
    "XSharp/Engine/BaseEngine.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Enemies.X2;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
var setup = suite.GetMethod("PrepareMorgunVolley", instance);
var step = suite.GetMethod("StepMorgun", hidden);
var flame = typeof(Morgun).Assembly.GetType("XSharp.Enemies.X2.MorgunFlame", true);
var included = EntityAssetDependencies.For(typeof(Morgun)).Contains(flame);
Console.WriteLine($"discovered {included}");
foreach (bool declare in new[] {false, true})
foreach (int release in new[] {95, 98, 99, 100})
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var actor = (Morgun)setup.Invoke(fixture, [1, 0, 0]);
    var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
        .GetField("precacheActions", instance).GetValue(engine);
    if (included || !actions.Remove(flame.AssemblyQualifiedName))
        throw new InvalidOperationException("Review the fixture's explicit child action");
    if (declare) engine.CallPrecacheAction(flame);
    typeof(BaseEngine).GetProperty("LevelAssetsPrecached", instance).SetValue(engine, true);
    var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
    var pool = (ContentObjectSlotPool)typeof(X2ActorDispatcher)
        .GetField("projectileSlots", instance).GetValue(dispatcher);
    const int owner = 9001;
    if (pool.FreeCount != 1 || !pool.TryAllocate(owner, out var slot) || slot.Address != 0x1318)
        throw new InvalidOperationException("Expected one free flame slot");
    for (int t = 0; t < 100; t++)
    {
        if (t == release) pool.Release(owner, actor.Origin);
        bool failed = false;
        try { step.Invoke(null, [actor]); }
        catch (TargetInvocationException ex) when (
            ex.GetBaseException() is InvalidOperationException problem &&
            problem.Message.StartsWith($"Asset '{flame.FullName}' was not precached.") &&
            problem.StackTrace.Contains("RequireAssetPrecache") &&
            problem.StackTrace.Contains("TryCreate") && problem.StackTrace.Contains("FireOne"))
        { failed = true; }
        if (t is 95 or 98 or 99 || failed)
        {
            var index = typeof(Morgun).GetField("shotIndex", instance).GetValue(actor);
            var count = engine.Entities.Count(item => item?.GetType() == flame);
            Console.WriteLine($"{declare} {release} {t} {failed} {index} {count} {pool.FreeCount} {engine.LevelAssetsPrecached}");
        }
        if (failed) break;
    }
}
"""


def run(build, revision):
    return run_control(build, PROGRAM, documents(build, SOURCES, revision=revision), x2_enemies=True)


def expected():
    """95, 98, 99 are the three native attempts in the existing stage control."""
    yield "discovered False"
    for declared in (False, True):
        for release in (95, 98, 99, 100):
            for i, tick in enumerate((95, 98, 99)):
                due = tick >= release
                failure = due and not declared
                index = 2 * (i + int(not failure))
                count = int(due and declared)
                yield f"{declared} {release} {tick} {failure} {index} {count} {int(failure)} True"
                if failure:
                    break


class MorgunLoad(unittest.TestCase):
    @unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Requires the pinned private ca446c28 build")
    def test_cold_and_declared_volley(self):
        self.assertEqual(run(Path(os.environ["XSHARP_TEST_CA_BUILD"]), REVISION), list(expected()))


if __name__ == "__main__":
    unittest.main()
