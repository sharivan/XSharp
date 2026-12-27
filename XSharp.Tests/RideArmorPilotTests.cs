using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private const BindingFlags PilotFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class PilotSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var texture = new LevelReaderTests.MemoryTexture(box.Width.Floor(), box.Height.Floor(), Format.L8);
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
            frames.Add(frame);
            return frame;
        }
    }

    private ChimeraRideArmor PrepareRideArmorPilot(PilotSheet chassis, PilotSheet art)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", PilotFlags)!.GetValue(engine)!;
        int index = sheets.IndexOf(engine.GetSpriteSheetByName(nameof(ChimeraRideArmor)));
        foreach (string model in new[] { "Chimera", "Kangaroo", "Hawk", "Frog" })
            chassis.AddFrameSquence(model).AddFrame(new Box(0, 0, 32, 64), Box.EMPTY_BOX, 54, true);
        sheets[index] = chassis;
        using var data = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        typeof(BaseEngine).GetProperty("RideArmorScripts", PilotFlags)!.SetValue(engine, new RideArmorArt(data!).Scripts);
        engine.BuildNativePlayerArmorGraphics(art);
        engine.Camera.LeftTop = Vector.NULL_VECTOR;
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.CreateResources();
        pilot.Visible = true;
        Assert.True(armor.DeployAtStation(pilot, RideArmorModels.Chimera, new Vector(128.75, 159.125)));
        return armor;
    }

    private (ITexture Texture, Palette Palette, Box Box, Matrix Transform)[] DrawRideArmor(ChimeraRideArmor armor)
    {
        var mock = Mock.Get(engine);
        mock.Invocations.Clear();
        armor.Render(null!);
        return mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite))
            .Select(c => ((ITexture)c.Arguments[0], (Palette)c.Arguments[1], (Box)c.Arguments[3], (Matrix)c.Arguments[4]))
            .ToArray();
    }

    [Fact]
    public void RideArmorPilotRendersBehindEveryChassisAndDetachesWithThePlayer()
    {
        using var chassis = new PilotSheet();
        using var art = new PilotSheet();
        var armor = PrepareRideArmorPilot(chassis, art);
        var pilot = armor.Rider;
        var palette = Mock.Of<Palette>();
        pilot.Palette = palette;
        var animation = pilot.CurrentAnimation;
        int frame = animation.CurrentFrame;
        int count = art.FrameCount;
        Assert.False(pilot.Visible);
        foreach (var model in new[] { RideArmorModels.Chimera, RideArmorModels.Kangaroo, RideArmorModels.Hawk, RideArmorModels.Frog })
        foreach (var direction in new[] { Direction.RIGHT, Direction.LEFT })
        {
            armor.Direction = direction;
            Assert.True(armor.DeployAtStation(pilot, model, armor.Origin));
            Assert.Equal(direction, pilot.Direction);
            var draws = DrawRideArmor(armor);
            Assert.Equal(2, draws.Length);
            Assert.Same(palette, draws[0].Palette);
            Assert.Same(chassis.GetFrameSequence(model.ToString())[0].Texture, draws[1].Texture);
            Assert.Equal(direction == Direction.LEFT, draws[0].Transform.M11 < 0);
            Assert.Equal(direction == Direction.RIGHT, draws[1].Transform.M11 < 0);
            Assert.Equal(new Vector(direction == Direction.RIGHT ? 116 : 122, 124), draws[0].Box.LeftTop);
            Assert.Equal(draws, DrawRideArmor(armor));
            Assert.Equal(count, art.FrameCount);
            Assert.Same(animation, pilot.CurrentAnimation);
            Assert.Equal(frame, animation.CurrentFrame);
            Assert.Equal(new Vector(128.75, 159.125), armor.Origin);
        }
        armor.InvisibleOnNextFrame = true;
        Assert.Empty(DrawRideArmor(armor));
        armor.InvisibleOnNextFrame = false;
        pilot.DismountVehicle((0, -1));
        Assert.True(pilot.Visible);
        Assert.Null(armor.Rider);
        Assert.Same(chassis.GetFrameSequence("Frog")[0].Texture, Assert.Single(DrawRideArmor(armor)).Texture);
    }
}
