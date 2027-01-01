using System.Runtime.InteropServices;
using System.Text;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

internal static class SlideCannonSmoke
{
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    // Check the actual presented pixels, not just the animation name. On a
    // right-facing patrol the existing left-facing frames are mirrored.
    private static void CheckDrawing(BaseEngine engine, SlideCannonBase platform, SlideCannon gun)
    {
        using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
        using var stream = SharpDX.Direct3D9.Surface.ToStream(surface, SharpDX.Direct3D9.ImageFileFormat.Png);
        using var screen = new System.Drawing.Bitmap(stream);
        foreach (SlideCannonPart part in new SlideCannonPart[] { platform, gun })
        {
            var type = part.GetType();
            using var atlas = engine.CreateImageTextureFromEmbeddedResource(type.Assembly, $"Enemies.{type.Name}.png");
            part.Definition.PrepareTexture!(atlas);
            var frame = part.Definition.Art.Frames[part.CurrentAnimation.CurrentFrame];
            var pixels = new int[frame.Width * frame.Height];
            var data = atlas.LockRectangle();
            try
            {
                for (int row = 0; row < frame.Height; row++)
                    Marshal.Copy(data.DataPointer + (frame.Top + row) * data.Pitch + frame.Left * 4,
                        pixels, row * frame.Width, frame.Width);
            }
            finally { atlas.UnlockRectangle(); }
            Vector center = part.Origin.RoundToFloor() - engine.Camera.LeftTop.RoundToFloor();
            int compared = 0, mismatched = 0, hidden = 0, different = 0;
            for (int y = 0; y < frame.Height; y++)
            for (int x = 0; x < frame.Width; x++)
            {
                int source = pixels[y * frame.Width + x];
                if ((source >> 24) == 0) continue;
                int px = center.X.Floor() + frame.OriginX - 1 - x;
                int py = center.Y.Floor() - frame.OriginY + y;
                var pixel = screen.GetPixel((2 * px + 1) * screen.Width / 512, (2 * py + 1) * screen.Height / 448);
                if (part.PixelOrigin.X + frame.OriginX - 1 - x < 1568)
                {
                    hidden++;
                    if (pixel.ToArgb() != source) different++;
                    continue;
                }
                compared++;
                if (pixel.ToArgb() != source) mismatched++;
            }
            Require(hidden == 0 || different > 0, $"{type.Name} visible through the wall.");
            Require((part.PixelOrigin.X < 1568 ? compared == 0 && hidden > 0 : compared > 0) && mismatched == 0, $"{type.Name} at {center}: {mismatched} of {compared} opaque pixels differ.");
        }
    }

    internal static int Run(BaseEngine engine, Action<Action?> beforePresent)
    {
        Require(engine.CurrentGame == OriginalGame.X1 && engine.CurrentStage == 7, "Expected X1 stage 07.");
        LevelAnimationSmoke.PrepareSceneryPlayer(engine);
        engine.Camera.StopMoving();
        int[] rows = [1348, 1492, 1572, 1700, 1876, 2164, 2292, 2452];
        Require(engine.Entities.OfType<SlideCannonSpawner>().Count() == rows.Length, "Wrong marker count.");

        void Step(int x, int y, int frames)
        {
            engine.Camera.SetOrigin((x, y), false);
            engine.Player.Origin = (x - 16, y);
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
        }

        foreach (int y in rows)
        {
            SlideCannonSpawner Owner() => engine.Entities.OfType<SlideCannonSpawner>().Single(o => o.Origin == new Vector(1564, y));
            T Part<T>() where T : SlideCannonPart =>
                engine.Entities.OfType<T>().Single(c => c.Alive && !c.MarkedToRemove && c.Emitter?.Target == Owner());
            SlideCannonAnchor Anchor() => engine.Entities.OfType<SlideCannonAnchor>().Single(c => c.Alive && !c.MarkedToRemove && c.Emitter?.Target == Owner());

            // The right-hand camera edge scans column 1536 on the next pixel.
            Step(1407, y + 64, 3);
            Require(!Owner().Alive, $"Marker {y} entered before its column at {engine.Camera.LeftTop}.");
            Step(1408, y + 64, 5);
            Require(Owner().Alive && Owner().FacesRight, $"Missing marker {y} at {engine.Camera.LeftTop}.");
            var platform = Part<SlideCannonBase>();
            var gun = Part<SlideCannon>();
            Require(platform.Origin == new Vector(1532, y) && gun.Origin == new Vector(1516, y - 16) &&
                Anchor().Origin == new Vector(1528, y - 8), $"Wrong placement at {y}: {platform.Origin}, {gun.Origin}, {Anchor().Origin}.");
            Require(platform.CurrentAnimation.CurrentFrame == 0 && gun.CurrentAnimation.CurrentFrame == 1 &&
                platform.Visible && gun.Visible, $"Wrong initial poses at {y}.");
            if (y == rows[0])
            {
                Require(gun.OriginalControl.Timer == platform.OriginalControl.Timer && gun.OriginalControl.Timer is > 85 and <= 90,
                    "The controller updated a child twice on creation.");
                Step(1564, y + 32, 2);
                LevelAnimationSmoke.CheckPresentedFrame(beforePresent, () => BaseEngine.RunSingleFrame(),
                    () => CheckDrawing(engine, platform, gun));
                using var snapshot = new MemoryStream();
                using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
                string[] Advance()
                {
                    var trace = new string[174];
                    bool fired = false;
                    for (int i = 0; i < trace.Length; i++)
                    {
                        if (i == 159)
                            LevelAnimationSmoke.CheckPresentedFrame(beforePresent, () => BaseEngine.RunSingleFrame(),
                                () => CheckDrawing(engine, Part<SlideCannonBase>(), Part<SlideCannon>()));
                        else
                            BaseEngine.RunSingleFrame();
                        var p = Part<SlideCannonBase>();
                        var g = Part<SlideCannon>();
                        Require(g.CurrentAnimation.CurrentFrame == g.OriginalControl.Frame &&
                            p.CurrentAnimation.CurrentFrame == p.OriginalControl.Frame, $"Wrong displayed pose at tick {i}.");
                        var laser = engine.Entities.OfType<EnemyShot>().SingleOrDefault(s => s.Alive && s.Source?.Target == g);
                        if (laser != null)
                        {
                            fired = true;
                            Require(laser.Hitbox.Width == 10 && laser.Hitbox.Height == 10, "Laser inherited its art bounds.");
                        }
                        trace[i] = $"{p.Origin}:{p.Velocity}:{p.OriginalControl.Timer}:{p.CurrentAnimation.CurrentFrame}:" +
                            $"{g.Origin}:{g.Velocity}:{g.OriginalControl.Timer}:{g.CurrentAnimation.CurrentFrame}:{Anchor().NativeSlot}:{laser?.Origin}";
                    }
                    Require(fired, "The gun did not fire.");
                    return trace;
                }
                var expected = Advance();
                Require(Part<SlideCannon>().Origin.X.Floor() > 1516, "Gun never left the initial dwell.");
                snapshot.Position = 0;
                using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
                Require(expected.SequenceEqual(Advance()), "The restored controller diverged from the first run.");
            }

            Step(1372, y + 64, 5);
            Require(!Owner().Alive && !engine.Entities.OfType<SlideCannonPart>().Any(p => p.Alive && p.Emitter?.Target == Owner()) &&
                !engine.Entities.OfType<SlideCannonAnchor>().Any(a => a.Alive && a.Emitter?.Target == Owner()), $"Orphan child at {y}.");
            Step(1408, y + 64, 5);
            Require(Owner().Alive && Part<SlideCannon>().Alive && Part<SlideCannonBase>().Alive && Anchor().Alive,
                $"The marker at {y} did not rearm.");
            Step(1372, y + 64, 5);
        }
        Console.WriteLine($"PASS: {rows.Length} markers, independent children, 174 restored ticks, retirement and re-entry, slots={engine.UseOriginalObjectSlots}.");
        return 0;
    }
}
