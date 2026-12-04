using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareHadoukenRegressionHost()
    {
        var manager = new DemoGameManager("hadouken-regression", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X1; engine.PlayerHasHadouken = true;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX);
        for (int x = 0; x < 512; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 128), XSharp.Engine.Collision.CollisionData.SOLID);
        player.Origin = (256, 128 - Consts.HITBOX.Bottom); player.Health = 32;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        void Add(string name, string animation, int count)
        {
            var sheet = new Sheet();
            for (int i = 0; i < count; i++)
            {
                if (i == 0) sheet.AddFrameSquence(animation);
                sheet.GetFrameSequence(animation).AddFrame(new XSharp.Math.Fixed.Geometry.Box(-12, -12, 24, 24),
                    XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX, 1, true);
            }
            names[name] = sheets.Count; sheets.Add(sheet);
        }
        Add(BaseEngine.HadoukenPlayerSheet, "Original", 15);
        Add(BaseEngine.HadoukenProjectileSheet, "Original", 6);
        Add("X Weapons", "LemonShot", 1);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X1HadoukenWeapon).AssemblyQualifiedName!] = new(typeof(X1HadoukenWeapon)) { Called = true };
        // Resolve the collision box against the fixture floor before measuring motion.
        player.Tick(Keys.NONE); player.Tick(Keys.NONE);
        return player;
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void HadoukenProjectileOwnsAPreparedAnimationInsteadOfLosingItsInitialSelection(bool right)
    {
        var player = PrepareHadoukenRegressionHost(); player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var weapon = engine.Entities.Create<X1HadoukenWeapon>(new { PlayerOwner = player, Origin = player.Origin }).Target;
        weapon.CreateResources();
        typeof(X1HadoukenWeapon).GetMethod("OnSpawn", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(weapon, null);
        Assert.NotNull(weapon.CurrentAnimation);
        Assert.Equal(BaseEngine.HadoukenProjectileSheet, weapon.SpriteSheetName);
        Assert.Equal("Original", weapon.CurrentAnimationName);
        var control = (X1HadoukenProjectileControl)typeof(X1HadoukenWeapon).GetField("control", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(weapon)!;
        control.Step();
        typeof(X1HadoukenWeapon).GetMethod("Sync", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(weapon, null);
        Assert.True(weapon.Visible);
        Assert.Equal(control.Image, weapon.CurrentAnimation.CurrentFrame);
        Assert.Equal(player.Direction, weapon.Direction);
    }

    [Theory]
    [InlineData(Keys.LEFT)] [InlineData(Keys.RIGHT)] [InlineData(Keys.JUMP)] [InlineData(Keys.DASH)]
    [InlineData(Keys.NONE)]
    public void HadoukenReturnsToIdleWithoutRetainingLocomotionAfterCastCommands(Keys command)
    {
        foreach (bool right in new[] { false, true })
        {
            var player = PrepareHadoukenRegressionHost();
            player.Direction = right ? Direction.RIGHT : Direction.LEFT;
            Keys forward = right ? Keys.RIGHT : Keys.LEFT;
            void Tick(Keys input) => player.Tick(input, animate: true);
            Tick(Keys.DOWN); Tick(Keys.DOWN | forward); Tick(forward); Tick(Keys.SHOT);
            Assert.NotNull(player.TechniqueSnapshot.Action);
            var anchor = player.Origin;
            var retainedVelocity = player.Velocity;
            var castDirection = player.Direction;
            for (int frame = 2; frame <= 43; frame++)
            {
                Tick(frame < 20 ? command : Keys.NONE);
                Assert.Equal(anchor.X, player.Origin.X);
                Assert.Equal(retainedVelocity.X, player.Velocity.X);
                Assert.Equal(castDirection, player.Direction);
            }
            Assert.Null(player.TechniqueSnapshot.Action);
            for (int frame = 0; frame < 10; frame++) Tick(Keys.NONE);
            Assert.Equal(anchor.X, player.Origin.X);
            Assert.Equal(0, player.Velocity.X);
            Assert.True(player.Standing);
            foreach (var shot in engine.Entities.OfType<X1HadoukenWeapon>().ToArray()) shot.Kill();
        }
    }

    [Fact]
    public void HadoukenCompletionRetainsNativeVelocityThenRestoresTheDeferredIdleResetFromSaveState()
    {
        var player = PrepareHadoukenRegressionHost();
        player.Velocity = (1, 0);
        player.RestoreTechniques(player.TechniqueSnapshot with
        { Action = new(X1HadoukenActionControl.Phase.Release, 1, 10), Image = 84 });
        var anchor = player.Origin;
        player.Tick(Keys.NONE, animate: true);
        Assert.Null(player.TechniqueSnapshot.Action);
        Assert.True(player.TechniqueSnapshot.HadoukenIdlePending);
        Assert.Equal(1, player.Velocity.X);
        Assert.Equal(anchor, player.Origin);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerTechniqueRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerTechniqueRuntime", flags)!;
        string saved = (string)capture.Invoke(engine, null)!;
        restore.Invoke(engine, [null]);
        Assert.False(player.TechniqueSnapshot.HadoukenIdlePending);
        restore.Invoke(engine, [saved]);
        Assert.True(player.TechniqueSnapshot.HadoukenIdlePending);
        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.TechniqueSnapshot.HadoukenIdlePending);
        Assert.Equal(0, player.Velocity.X);
        Assert.Equal(anchor, player.Origin);
    }

    [Theory]
    [InlineData(PlayerState.STAND,0)] [InlineData(PlayerState.PRE_WALK,2)] [InlineData(PlayerState.WALK,4)]
    [InlineData(PlayerState.LAND,10)] [InlineData(PlayerState.DASH,20)] [InlineData(PlayerState.JUMP,255)]
    [InlineData(PlayerState.FALL,255)] [InlineData(PlayerState.WALL_SLIDE,255)] [InlineData(PlayerState.WALL_JUMP,255)]
    public void FightingTechniqueAdmissionUsesGroundLandingAndDashInsteadOfMisidentifyingAirStates(PlayerState state,byte expected)
    {
        var player=PrepareNativeChargeHost();player.State=state;
        Assert.Equal(expected,player.NativeFightingAction);
    }
    [Fact]
    public void PlayerHadoukenConsumesNativeCommandEmitsOnceAndContinuesAcrossRuntimeSnapshots()
    {
        var manager=new DemoGameManager("technique",new LevelDefinition("test",()=>new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,manager);
        var player=PrepareNativeChargeHost();
        engine.PlayerBuster=BusterProfile.X1;
        engine.PlayerHasHadouken=true;player.Health=32;
        const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        names[BaseEngine.HadoukenPlayerSheet]=sheets.Count;sheets.Add(new Sheet());
        var projectileSheet = new Sheet(); var projectileFrames = projectileSheet.AddFrameSquence("Original");
        for (int i = 0; i < 6; i++) projectileFrames.AddFrame(new XSharp.Math.Fixed.Geometry.Box(-12, -12, 24, 24),
            XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX, 1, true);
        names[BaseEngine.HadoukenProjectileSheet] = sheets.Count; sheets.Add(projectileSheet);
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(X1HadoukenWeapon).AssemblyQualifiedName!]=new(typeof(X1HadoukenWeapon)){Called=true};
        var update=typeof(Player).GetMethod("UpdateFightingTechnique",flags)!;
        var capture=typeof(BaseEngine).GetMethod("CapturePlayerTechniqueRuntime",flags)!;
        var restore=typeof(BaseEngine).GetMethod("RestorePlayerTechniqueRuntime",flags)!;
        var cues=new List<NativeSoundRequest>();engine.NativeSoundRequested+=cues.Add;
        Assert.False(Tick(Keys.DOWN));Assert.False(Tick(Keys.DOWN|Keys.RIGHT));Assert.False(Tick(Keys.RIGHT));
        Assert.True(Tick(Keys.SHOT));
        for(int tick=2;tick<=43;tick++)
        {
            string json=(string)capture.Invoke(engine,null)!;
            var before=player.TechniqueSnapshot;
            restore.Invoke(engine,[null]);restore.Invoke(engine,[json]);
            Assert.Equal(before,player.TechniqueSnapshot);
            Assert.True(Tick(Keys.NONE));
            if(tick<18) Assert.Empty(engine.Entities.OfType<X1HadoukenWeapon>());
        }
        Assert.Null(player.TechniqueSnapshot.Action);
        var weapon=Assert.Single(engine.Entities.OfType<X1HadoukenWeapon>());
        Assert.Same(player,weapon.PlayerOwner);Assert.Equal(1,player.shots);
        Assert.Equal(32,weapon.BaseDamage);Assert.Equal(4,weapon.NativeWeaponIndex);
        var cue=Assert.Single(cues);Assert.Equal(0xAF,cue.Command);Assert.Equal(OriginalGame.X1,cue.Game);
        var session=JsonSerializer.Deserialize<SessionContext>(JsonSerializer.Serialize(manager.Context))!;
        session.Validate();Assert.True(session.Hadouken);
        bool Tick(Keys keys) {player.PushKeys(keys);return (bool)update.Invoke(player,null)!;}
    }
}
