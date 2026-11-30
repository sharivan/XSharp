using System.Globalization;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SharedProtocolTests
{
    [Fact]
    public void FormerGameplayTypeNamesResolveToTheDeviceIndependentSharedAssembly()
    {
        foreach (var type in new[] { typeof(X2BusterControl), typeof(X2BusterState), typeof(NativeAnimation) })
        {
            Assert.Same(typeof(FixedSingle).Assembly, type.Assembly);
            Assert.Same(type, Type.GetType(type.FullName + ", XSharp.Gameplay.X2", throwOnError: true));
        }
    }

    [Fact]
    public void SharedFiringProtocolRetainsX2SpecificScriptsInTheOriginalNeonJumpWindow()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-neon-jump.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == "neon-jump" && int.Parse(row[1]) >= 224 && int.Parse(row[5]) == 0x4E);
        var firing = new X2ArmFiringControl();
        firing.Begin(false, false);
        int count = 0, emitted = 0;
        foreach (var row in rows)
        {
            int N(int column) => int.Parse(row[column], CultureInfo.InvariantCulture);
            var result = firing.Step(false, count == 0, false);
            Assert.Equal(count == 0, result.JumpImpulse);
            Assert.Equal(count == 0, result.DeferredMotion);
            Assert.Equal((ushort) N(15), firing.Snapshot.Script);
            Assert.Equal((byte) N(16), firing.Snapshot.Remaining);
            Assert.Equal(N(14) & 127, firing.Image & 127);
            if (result.Emit != 0)
            {
                Assert.Equal(232, N(1));
                emitted++;
            }
            var restored = new X2ArmFiringControl();
            restored.Restore(firing.Snapshot);
            firing = restored;
            count++;
        }
        Assert.Equal(22, count);
        Assert.Equal(1, emitted);
    }
}
