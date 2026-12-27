using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SeaCanthllerOriginalBodyInitializesThenClaimsPartsThenMoves()
    {
        // $07:D776 and $07:D7BF run on separate visits before $07:D80E.
        StartSeaCanthllerPool(0);
        var body = (SeaCanthller) Spawn(typeof(SeaCanthller));
        var start = body.Origin;
        void Advance()
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Advance();
        Assert.Equal(start, body.Origin);
        Assert.Empty(engine.Entities.OfType<SeaCanthllerPart>());
        Advance();
        Assert.Equal(start, body.Origin);
        Assert.Equal(8, engine.Entities.OfType<SeaCanthllerPart>().Count());
        Advance();
        Assert.Equal(start + (FixedSingle.FromSubpixels(511), 0), body.Origin);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, SeaCanthllerEncounter Encounter) ApproachSeaCanthllerGate()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T EngineField<T>(string name) => (T)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var sheets = EngineField<List<SpriteSheet>>("spriteSheets");
        var sheet = new Sheet();
        EnemyDefinition.AddSequences(sheet, SeaCanthller.Data);
        EngineField<Dictionary<string, int>>("spriteSheetsByName")[SeaCanthller.Data.Key] = sheets.Count;
        sheets.Add(sheet);
        Set("precachedPalettes", new List<Palette> { null! });
        EngineField<Dictionary<string, int>>("precachedPalettesByName")[SeaCanthller.Data.Key] = 0;
        var actions = EngineField<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(SeaCanthller), typeof(SeaCanthllerPart),
                     typeof(SeaCanthllerEncounter), typeof(X2ActorDispatcher) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        engine.UseOriginalObjectSlots = false;
        var layout = engine.World.ForegroundLayout;
        for (int x = 304; x <= 320; x += 16)
        {
            for (int y = 112; y < 256; y += 16)
                layout.AddMap((x, y), CollisionData.WATER);
            layout.AddMap((x, 256), CollisionData.SOLID);
        }
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Fall();
        player.ClearFloorContact();
        player.Origin = (FixedSingle.FromSubpixels(80364), FixedSingle.FromSubpixels(301885) - 1024);
        player.Velocity = (0, FixedSingle.FromSubpixels(737));
        Set("player", engine.Entities.GetReferenceTo((Player) player));

        var body = engine.Entities.Create<SeaCanthller>().Target;
        body.Origin = (FixedSingle.FromPixelsAndSubPixels(384, 231), FixedSingle.FromPixelsAndSubPixels(192, 45));
        body.Alive = true;
        body.Health = 6;
        var encounter = engine.Entities.Create<SeaCanthllerEncounter>().Target;
        encounter.Initialize(body);
        encounter.Spawn();
        encounter.NotifySpawn();
        encounter.PostSpawn();
        for (int i = 0; i < 34; i++)
            encounter.Advance(313, false);
        Assert.Null(engine.GetPlayerControlSource(player));
        return (player, encounter);
    }

    [Fact]
    public void SeaCanthllerFirstGateWaitResetsAirMotionUsesWaterGravityAndReturnsControl()
    {
        // X2 USA stage 03. Frame log SHA-256
        // 273EAA00A2BC46BDFFCFF3A460F54CCD359117700DC35DDA4156448C0FA21565.
        // Translate Y by 64 map rows and count only dispatched logic updates.
        var (player, encounter) = ApproachSeaCanthllerGate();
        encounter.Advance(313, false);
        Assert.Same(encounter, engine.GetPlayerControlSource(player));
        Assert.Equal(FixedSingle.FromSubpixels(737), player.Velocity.Y);
        void Check(int y, int vy, PlayerState state)
        {
            Assert.Equal(FixedSingle.FromSubpixels(80364), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(y) - 1024, player.Origin.Y);
            Assert.Equal((FixedSingle) 0, player.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(vy), player.Velocity.Y);
            Assert.Equal(state, player.State);
        }

        // Eight strips at four updates each, then 192 body movements.
        for (int step = 1; step <= 8 * 4 + 192; step++)
        {
            Assert.Same(encounter, engine.GetPlayerControlSource(player));
            player.Tick(step is >= 10 and <= 16 ? Keys.RIGHT : Keys.NONE);
            switch (step)
            {
                case 1: Check(301885, 0, PlayerState.FALL); break;
                case 2: Check(301918, 33, PlayerState.FALL); break;
                case 10:
                    Assert.Equal(Keys.RIGHT, player.PhysicalKeys);
                    Assert.False(player.InputLocked);
                    Check(303370, 297, PlayerState.FALL);
                    break;
                case 23: Check(310234, 704, PlayerState.FALL); break;
                case 24: Check(310971, 704, PlayerState.FALL); break;
                case 41: Check(323500, 704, PlayerState.FALL); break;
                case 42: Check(323469, 704, PlayerState.FALL); break;
                case 43:
                case 224: Check(323469, 704, PlayerState.STAND); break;
            }
            encounter.Advance(313, false);
        }
        Assert.Null(engine.GetPlayerControlSource(player));
        player.Tick(Keys.NONE);
        Check(323469, 0, PlayerState.STAND);
    }

    [Fact]
    public void SeaCanthllerFirstGateDoesNotTakeOverAnIneligiblePlayerLater()
    {
        var (player, encounter) = ApproachSeaCanthllerGate();
        player.NoClip = true;
        encounter.Advance(313, false);
        player.NoClip = false;
        encounter.Advance(313, false);
        Assert.Null(engine.GetPlayerControlSource(player));
    }

    [Fact]
    public void SeaCanthllerGateDefersWaitThroughAnActiveShoryuken()
    {
        var (player, encounter) = ApproachSeaCanthllerGate();
        var attack = typeof(Player).GetField("shoryukenAction", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var shoryuken = new X2ShoryukenActionControl(true);
        shoryuken.Advance(false);
        attack.SetValue(player, shoryuken);
        encounter.Advance(313, false);
        Assert.True(player.Shoryukening);
        Assert.Null(engine.GetPlayerControlSource(player));
        attack.SetValue(player, null);
        Assert.Same(encounter, engine.GetPlayerControlSource(player));
        player.Tick(Keys.RIGHT);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void SeaCanthllerBrokenBodyGivesUpAnOwnedWait()
    {
        var (player, encounter) = ApproachSeaCanthllerGate();
        encounter.Advance(313, false);
        Assert.Same(encounter, engine.GetPlayerControlSource(player));
        encounter.Advance(313, true);
        Assert.Null(engine.GetPlayerControlSource(player));
    }
}
