using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.LevelEditing;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Matrix = XSharp.Math.Geometry.Matrix;
using Body = XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareIndexedBossAtlas(Type type, bool atlas = true)
    {
        var mock = Mock.Get(engine);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns((bool dispose, bool precache) => new PackagedStage.Sheet(dispose, precache) { KeepFrames = true });
        mock.Setup(h => h.CreateImageTextureFromStream(It.IsAny<Stream>(), It.IsAny<bool>()))
            .Returns((Stream stream, bool _) =>
            {
                using var png = new MemoryStream();
                stream.CopyTo(png);
                var (width, height, pixels) = ProjectPng.Decode(png.ToArray());
                var texture = engine.CreateEmptyTexture(width, height, Format.A8R8G8B8);
                var rect = texture.LockRectangle();
                try
                {
                    var row = new byte[4 * width];
                    for (int y = 0; y < height; y++)
                    {
                        Buffer.BlockCopy(pixels, y * row.Length, row, 0, row.Length);
                        Marshal.Copy(row, 0, rect.DataPointer + y * rect.Pitch, row.Length);
                    }
                }
                finally { texture.UnlockRectangle(); }
                return texture;
            });
        mock.Setup(h => h.CreateAtlasSource(It.IsAny<int>(), It.IsAny<int>()))
            .Returns((int w, int h) => atlas ? engine.CreateEmptyTexture(w, h, Format.A8R8G8B8) : null!);
        type.GetMethod("Precache", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [engine]);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void CrystalSnailUsesTheCompletedBandsAndTheDirectSourceSeparately(bool right, bool atlas)
    {
        if (typeof(CrystalSnail).Assembly.GetManifestResourceInfo("Objects/X2/CrystalSnailShell.bin") == null) return;
        PrepareX2CameraPool(true);
        X2EncounterTerrain("06", new Box(5376, 512, 256, 256));
        using var graphics = new StageGraphics(engine);
        PrepareIndexedBossAtlas(typeof(CrystalSnailAtlas), atlas);
        var mock = Mock.Get(engine);
        engine.Camera.LeftTop = (5376, 512);
        engine.DrawScale = 1;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalSnail).AssemblyQualifiedName!] =
            new(typeof(CrystalSnail)) { Called = true };
        var boss = engine.Entities.Create<CrystalSnail>().Target;
        boss.Origin = (5584, 512);
        boss.Alive = true;
        boss.CreateResources();
        var sync = typeof(CrystalSnail).GetMethod("SyncBody", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(boss);
        var body = boss.Control;
        var terrain = default(CrystalSnailTerrain.Result);
        CollisionData At(int x, int y) => engine.World.ForegroundLayout
            .GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;
        void Tick(int t, bool rush)
        {
            var before = body.Position;
            var state = body.State;
            var action = body.Advance(new((ushort)(right ? 5608 : 5400), 687, (byte)t, terrain.Grounded,
                terrain.Wall, terrain.Ceiling, ForceRush: rush && t < 2, CameraX: 5376, CameraY: 512), () => 31);
            if (action.Requests.HasFlag(Body.Request.SweepTerrain))
            {
                terrain = CrystalSnailTerrain.Resolve(body, before, At, terrain.Flight, state);
                body.ApplyTerrain(terrain.Corrected);
            }
            if (body.Animation >= 0) sync();
        }

        // Indexed pixels from the three original CX4 requests after palette
        // slot 6 is aliased to 4. Padding and the final mirror are separate.
        void Check(int count, int bottom, string? digest = null)
        {
            mock.Invocations.Clear();
            boss.Render(null!);
            var call = Assert.Single(mock.Invocations, request => request.Method.Name == "RenderSprite");
            var texture = (ITexture)call.Arguments[0];
            var box = (Box)call.Arguments[3];
            var matrix = (Matrix)call.Arguments[4];
            Assert.Equal((body.Position.X >> 8) - 24, box.Left.Floor());
            Assert.Equal((body.Position.Y >> 8) - 24, box.Top.Floor());
            Assert.Equal(body.Right ? -1f : 1f, matrix.M11);
            Assert.Equal(1f, matrix.M22);
            Assert.Equal(Format.L8, texture.Format);
            Assert.True(texture.Width >= 48 && texture.Height >= 48);
            byte[] page = new byte[48 * 48];
            var block = texture.LockRectangle();
            try
            {
                for (int y = 0; y < 48; y++)
                    Marshal.Copy(block.DataPointer + block.Pitch * y, page, 48 * y, 48);
            }
            finally { texture.UnlockRectangle(); }
            Assert.Equal(count, page.Count(value => value != 0));
            Assert.Equal(bottom, Array.FindLastIndex(page, value => value != 0) / 48);
            if (digest != null) Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(page)));
        }

        const string aligned = "801E7CB67679A452759BD4CA45846CCA9AFCABD3AEE8656EE5CEB19C26ECB6EA";
        for (int t = 0; t < 692; t++)
        {
            Tick(t, false);
            if (t is 2 or 4) Check(950, 38);
            if (t is 5 or 370) Check(1020, 39, aligned);
            if (t == 8) Check(953, 40, "9B57F0671EF3CB4265491988E06CEE8E2472A61A2BBB431A2CD2D50ED583D18B");
            if (t is 385 or 413 or 437 or 457 or >= 473 and <= 503)
            {
                Assert.Equal(686, body.Position.Y >> 8);
                Check(1020, 39, aligned);
                Assert.Equal(2, 704 - (boss.PixelOrigin.Y.Floor() - 24 + 39) - 1);
            }
            if (t == 504)
            {
                Assert.Equal(681, body.Position.Y >> 8);
                Assert.Equal(44, CrystalSnailContact.CollisionBox(body).Height.Floor());
            }
        }
        Assert.Equal(Body.Phase.Idle, body.State);
        typeof(Body).GetProperty(nameof(Body.Right))!.SetValue(body, right);
        body.ApplyTerrain(body.Position with { X = (right ? 5424 : 5584) << 8 });
        for (int t = 0; t <= 233; t++)
        {
            Tick(t, true);
            if (t is 31 or 80 or 81) Check(950, 38);
            if (t is >= 82 and <= 84)
                Check(1156, 47, "503A5B534FB996FA432C413963E4AD6111540ABCC6B85A5EA88B4220D810C0FC");
            if (t == 85) Check(951, 39, "00C041DC2B4EC82E74B459FD683CC192614F18719F7636A3D2721B8FEB9A88F4");
            if (t is 175 or 176)
                Check(950, 43, "61A465B7C246746CD6FE19BB4C5F9720A408E09386B7379F2FD6807B32C38287");
            if (t is >= 177 and <= 232)
                Check(947, 43, "9137D0AAE47E29338A9DFF92CD9675920090ED90B1F56539FCE4BD76B75D814F");
            if (t is 80 or 175 or 177 or 232)
            {
                body = BossSnapshot.Restore(body);
                typeof(CrystalSnail).GetProperty(nameof(CrystalSnail.Control))!.SetValue(boss, body);
            }
            if (t == 233) Check(950, 44, "D4BE09DB236801989FE96E9E4E20940C1969211751824B23A656AB70C6915BEC");
        }
    }
}
