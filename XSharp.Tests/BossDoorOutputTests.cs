using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class BossDoorOutputTests
{
    [Fact]
    public void DoorExposesLockAndSeparateMovementAndCompletionEvents()
    {
        var schema = EntitySchema.Describe("boss_door", typeof(BossDoor));
        Assert.Contains(schema.Properties, p => p.Name == "Locked");
        foreach (var name in new[] { "Open", "Close", "Toggle", "Lock", "Unlock" })
            Assert.Single(schema.Inputs, i => i.Name == name);
        foreach (var name in new[] { "OnOpen", "OnFullyOpen", "OnClose", "OnFullyClosed", "OnLockedUse" })
            Assert.Single(schema.Outputs, o => o.Name == name);
    }
}
