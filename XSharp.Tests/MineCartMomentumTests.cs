using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, MineCart Cart) PrepareMineCart(int sign)
    {
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[MineCart.Data.Key] = sheets.Count;
        var sheet = new Sheet();
        sheets.Add(sheet);
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 48, 22), MineCart.Data.Hitbox, 8, true);
        var type = typeof(MineCart);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };

        for (int x = 64; x < 464; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 384), CollisionData.SOLID);
        MineCart cart = engine.Entities.Create<MineCart>(new
        {
            Origin = new Vector(256, 367),
            StartDirection = sign < 0 ? Direction.LEFT : Direction.RIGHT
        });
        cart.Spawn();
        cart.CreateResources();
        cart.NotifySpawn();
        cart.PostSpawn();
        Probe player = engine.Entities.Create<Probe>();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (256, cart.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y));
        SetSupportCollision(player, true);
        cart.UpdatePartition(true);
        player.UpdatePartition(true);
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        return (player, cart);
    }

    private static void AdvanceMineCart(MineCart cart)
    {
        cart.PreThink();
        cart.DoFrame();
        cart.PostThink();
    }

    [X1RomFact]
    public void MineCartSourceSeparatesContactCarryAndAirborneMotion()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(MineCart.Data.Art.RomSha1, rom.Sha1, ignoreCase: true);
        void Check(int address, string code)
        {
            var bytes = Convert.FromHexString(code);
            Assert.Equal(bytes, rom.Read(address, bytes.Length));
        }
        Check(0x88982C, "C538C220D011A51A8D210C");
        Check(0x818508, "2274818220009D");
        Check(0x8185D6, "2274818220009D");
        Check(0x819D00, "C2219C0000A5791003CE000065048504E220A5066D0000850660");
        Check(0x84994C, "AD1C1F10069C210C9C220C60");
    }

    [Fact]
    public void MineCartReboardingAlignsFeetBeforeResumingHorizontalCarry()
    {
        var (player, cart) = PrepareMineCart(1);
        AdvanceMineCart(cart);
        AdvanceMineCart(cart);
        player.Origin -= (0, 16);
        AdvanceMineCart(cart);
        player.Origin += (0, 16);
        var before = player.Origin;
        AdvanceMineCart(cart);
        Assert.Equal(before, player.Origin);
        AdvanceMineCart(cart);
        Assert.Equal(before.X + 1, player.Origin.X);
    }

    [Fact]
    public void MineCartMomentumAddsToSteeringAndEndsOnLanding()
    {
        var (player, support) = PrepareMovingSupport("x1-strict");
        var speed = FixedSingle.FromSubpixels(672);
        player.CarryWithMomentum(Vector.NULL_VECTOR, speed);
        player.Tick(Keys.JUMP);
        for (int frame = 0; frame < 3; frame++)
        {
            var before = player.Origin;
            player.Tick(Keys.JUMP | Keys.LEFT);
            Assert.True(player.Velocity.X < 0);
            Assert.Equal(before.X + player.Velocity.X + speed, player.Origin.X);
        }
        player.Origin = (support.Origin.X, support.Hitbox.Top - (player.Hitbox.Bottom - player.Origin.Y) - 2);
        player.Velocity = (0, 3);
        player.Fall();
        player.Tick(Keys.NONE);
        Assert.True(player.Landed);
        for (int frame = 0; frame < 8; frame++)
            player.Tick(Keys.NONE, true);
        var landed = player.Origin;
        player.Tick(Keys.JUMP);
        player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < landed.Y);
        Assert.Equal(landed.X, player.Origin.X);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void MineCartJumpKeepsSignedSpeedSeparateFromInputThroughFall(int sign)
    {
        var (player, cart) = PrepareMineCart(sign);
        AdvanceMineCart(cart);
        player.Tick(Keys.NONE);
        AdvanceMineCart(cart);
        Assert.Equal(256, player.Origin.X);
        player.Tick(Keys.NONE);
        AdvanceMineCart(cart);
        Assert.Equal(256 + sign, player.Origin.X);
        player.Tick(Keys.JUMP);
        if (player.Velocity.Y >= 0)
        {
            AdvanceMineCart(cart);
            player.Tick(Keys.JUMP);
        }
        Assert.True(player.Velocity.Y < 0);
        Assert.True(player.NormalJumping || player.GoingUp);
        for (int frame = 0; frame < 12; frame++)
        {
            var before = player.Origin;
            AdvanceMineCart(cart);
            Assert.Equal(before, player.Origin);
            player.Tick(frame < 4 ? Keys.JUMP : Keys.NONE);
            Assert.Equal(0, player.Velocity.X);
            Assert.Equal(before.X + sign, player.Origin.X);
        }
        Assert.True(player.Falling);
    }
}
