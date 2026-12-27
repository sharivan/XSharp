using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static JsonElement X1RegistrationState(Entity actor) =>
        JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, actor),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    [Fact]
    public void MovieSceneX1VacantStorageUsesWordAvailabilityAndLeavesOwnersUntouched()
    {
        engine.UseOriginalObjectSlots = true;
        var controller = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16, OriginalGame.X1);
        var bytes = new byte[8192];
        bytes[0x1628 + 12] = 0x74;
        bytes[0x1628 + 13] = 0xFB;
        bytes[0x1628 + 47] = 0x80;
        // A clear status byte and nonzero phase are insufficient for first-free allocation.
        bytes[0x1658 + 1] = 4;
        controller.Pool.ImportInitialState(bytes);
        Assert.True(controller.Pool.TryAllocateAt(77, 2, out var owner));
        var state = X1RegistrationState(controller);
        Assert.Equal(0x1628, state.GetProperty("startAddress").GetInt32());
        Assert.Equal(48, state.GetProperty("slotSize").GetInt32());
        Assert.Equal(16, state.GetProperty("capacity").GetInt32());
        var words = state.GetProperty("vacantWords");
        Assert.Equal(16, words.GetArrayLength());
        Assert.Equal(24, words[0].GetArrayLength());
        Assert.Equal(0xFB74, words[0][6].GetInt32());
        Assert.Equal(0x8000, words[0][23].GetInt32());
        Assert.Equal(JsonValueKind.Null, words[1].ValueKind);
        Assert.Equal(JsonValueKind.Null, words[2].ValueKind);
        Assert.Equal(state.GetRawText(), X1RegistrationState(controller).GetRawText());
        Assert.Equal(14, controller.Pool.FreeCount);
        Assert.True(controller.Pool.TryGetOwnedSlot(77, out var same));
        Assert.Equal(owner, same);
        controller.Pool.WriteRetainedWord(77, 26, 0xFECC);
        controller.Pool.Release(77, default);
        Assert.Equal(0xFECC, X1RegistrationState(controller).GetProperty("vacantWords")[2][13].GetInt32());
        Assert.Equal(JsonValueKind.Null, words[2].ValueKind);
    }

    [Fact]
    public void MovieSceneX1RegistrationReadsNeitherInitializePoolsNorUseForeignOwners()
    {
        var absent = new SnesObjectPoolController();
        Assert.Equal(JsonValueKind.Null, X1RegistrationState(absent).ValueKind);
        Assert.Null(MovieSceneActors.InitializedPool(absent));
        engine.UseOriginalObjectSlots = false;
        var unbounded = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31, OriginalGame.X1);
        Assert.Equal(JsonValueKind.Null, X1RegistrationState(unbounded).ValueKind);
        engine.UseOriginalObjectSlots = true;
        var foreign = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31, OriginalGame.X3);
        Assert.Equal(JsonValueKind.Null, X1RegistrationState(foreign).ValueKind);
        Assert.Equal(31, foreign.Pool.FreeCount);
    }

    [Fact]
    public void MovieSceneX1SupportObjectsExposeReadOnlyEvidenceWithoutOwningActors()
    {
        var point = X1RegistrationState(new Checkpoint { Point = 3 });
        Assert.Equal(3, point.GetProperty("point").GetInt32());
        Assert.False(point.GetProperty("current").GetBoolean());
        var background = new BackgroundFollow();
        background.Change((17, -4), BackgroundFollowMode.HalfX);
        var state = X1RegistrationState(background);
        Assert.Equal(17 << 16, state.GetProperty("offset")[0].GetInt32());
        Assert.Equal(-4 << 16, state.GetProperty("offset")[1].GetInt32());
        Assert.Equal("HalfX", state.GetProperty("mode").GetString());
        var panel = new BossDoorSprite();
        Assert.Equal(JsonValueKind.Null, X1RegistrationState(panel).GetProperty("doorIndex").ValueKind);
        var part = new NativeMenuPartHUD();
        Assert.True(X1RegistrationState(part).GetProperty("interfaceEntity").GetBoolean());
        Assert.False(part.Alive);
    }
}
