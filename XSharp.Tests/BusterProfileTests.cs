using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class BusterProfileTests
{
    [Theory]
    [InlineData("custom", typeof(CustomBusterProfile), null)]
    [InlineData("x1", typeof(MegaManXBusterProfile), OriginalGame.X1)]
    [InlineData("x1-strict", typeof(StrictMegaManXBusterProfile), OriginalGame.X1)]
    [InlineData("x2", typeof(MegaManX2BusterProfile), OriginalGame.X2)]
    [InlineData("x3", typeof(MegaManX3BusterProfile), OriginalGame.X3)]
    public void ProfilesAreDistinctDescendantsAndRoundTripWithoutDevices(string name, Type type, OriginalGame? game)
    {
        BusterProfile profile = BusterProfile.FromName(name);
        profile.Validate();
        Assert.IsType(type, profile);
        Assert.Equal(game, profile.SourceGame);
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true))
        using (var serializer = new EngineBinarySerializer(writer))
            serializer.WriteValue(typeof(BusterProfile), profile);
        stream.Position = 0;
        using var reader = new BinaryReader(stream);
        using var input = new EngineBinarySerializer(reader);
        Assert.Equal(profile, Assert.IsAssignableFrom<BusterProfile>(input.ReadValue(typeof(BusterProfile))));
    }
    [Theory]
    [InlineData(typeof(BusterCharged), "OnStartFiring", 1)]
    [InlineData(typeof(BusterCharged), "OnStartShooting", 2)]
    [InlineData(typeof(BusterCharged), "OnStartHitting", 2)]
    [InlineData(typeof(BusterCharged), "OnStartExploding", 2)]
    [InlineData(typeof(BusterSemiCharged), "OnStartFiring", 2)]
    [InlineData(typeof(BusterSemiCharged), "OnStartHitting", 2)]
    [InlineData(typeof(BusterSemiCharged), "OnStartExploding", 2)]
    public void LegacySerializedCallbackSignaturesRemainResolvable(Type type, string name, int parameters)
    {
        var method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic, Enumerable.Repeat(typeof(EntityState), parameters).ToArray());
        Assert.NotNull(method);
        using var bytes = new MemoryStream();
        using (var writer = new BinaryWriter(bytes, System.Text.Encoding.UTF8, true))
        using (var output = new EngineBinarySerializer(writer))
            output.WriteMethodInfo(method!);
        bytes.Position = 0;
        using var reader = new BinaryReader(bytes);
        using var input = new EngineBinarySerializer(reader);
        Assert.Equal(method, input.ReadMethodInfo());
    }

    private sealed class CroppedSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }
    [Fact]
    public void BackendCroppingRetainsOriginalSheetCoordinatesForProfileComposition()
    {
        using var sheet = new CroppedSheet();
        Weapon.AddSequences(sheet);
        Assert.Equal((FixedSingle) (-4), sheet.GetFrameSequence("LemonShot")[0].BoundingBox.Left);
        var x1 = sheet.GetFrameSequence("X1/SemiChargedShot")[0];
        Assert.Equal((FixedSingle) 388, x1.SourceBox.Left);
        Assert.Equal((FixedSingle) 270, x1.SourceBox.Top);
        Assert.Equal((FixedSingle) (-4), x1.BoundingBox.Left);
        var x3 = sheet.GetFrameSequence("X3/LemonShot")[0];
        Assert.Equal((FixedSingle) 113, x3.SourceBox.Left);
        Assert.Equal((FixedSingle) 535, x3.SourceBox.Top);
        Assert.Equal((FixedSingle) (-4), x3.BoundingBox.Left);
    }

    [Fact]
    public void CustomConfigurationIsImmutableAndRejectsInvalidParameters()
    {
        var profile = new CustomBusterProfile { Name = "fangame", SourceGame = OriginalGame.X3, MaximumShots = 5, FullChargeFrames = 90 };
        profile.Validate();
        Assert.Equal(3, BusterProfile.Custom.MaximumShots);
        Assert.Throws<ArgumentException>(() => (profile with { MaximumShots = 0 }).Validate());
        Assert.Throws<ArgumentException>(() => (profile with { FullChargeFrames = 1 }).Validate());
        Assert.Throws<ArgumentException>(() => (profile with { LemonInitialSpeed = -1 }).Validate());
        Assert.Throws<ArgumentException>(() => BusterProfile.FromName("unknown"));
        Assert.Throws<ArgumentOutOfRangeException>(() => profile.ShotCommand((PlayerWeaponKind) 255));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("custom", PlayerWeaponKind.Lemon)]
    [InlineData("custom", PlayerWeaponKind.SemiCharged)]
    [InlineData("custom", PlayerWeaponKind.Charged)]
    [InlineData("x1", PlayerWeaponKind.Lemon)]
    [InlineData("x1", PlayerWeaponKind.SemiCharged)]
    [InlineData("x1", PlayerWeaponKind.Charged)]
    [InlineData("x2", PlayerWeaponKind.Lemon)]
    [InlineData("x2", PlayerWeaponKind.SemiCharged)]
    [InlineData("x2", PlayerWeaponKind.Charged)]
    [InlineData("x3", PlayerWeaponKind.Lemon)]
    [InlineData("x3", PlayerWeaponKind.SemiCharged)]
    [InlineData("x3", PlayerWeaponKind.Charged)]
    public void BusterSpawnsWithSelectedArtDamageAndSourceSoundWithoutABoss(string profileName, PlayerWeaponKind kind)
    {
        var profile = BusterProfile.FromName(profileName);
        engine.PlayerBuster = profile;
        PrepareBusterSheet();
        Player owner = Target();
        owner.Direction = Direction.RIGHT;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        BusterWeapon shot = kind switch
        {
            PlayerWeaponKind.Lemon => (BusterWeapon) engine.ShootLemon(owner, (120, 100), false).Target,
            PlayerWeaponKind.SemiCharged => (BusterWeapon) engine.ShootSemiCharged(owner, (120, 100)).Target,
            _ => (BusterWeapon) engine.ShootCharged(owner, (120, 100)).Target
        };
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        string animation = kind == PlayerWeaponKind.Lemon ? "LemonShot" :
            (kind == PlayerWeaponKind.SemiCharged ? "SemiChargedShot" : "ChargedShot") +
            (profileName == "x2" ? "Native" : "Firing");
        Assert.Equal(profile.Sequence(animation), shot.CurrentAnimation.Name);
        bool initializesWithoutDamage = profileName is "x2" or "x3" && kind == PlayerWeaponKind.Charged;
        Assert.Equal(initializesWithoutDamage ? 0 : profile.GetDamage(kind), shot.Damage);
        if (profileName == "x3")
            Assert.IsType<NativeX3Buster>(shot);
        Assert.Null(engine.Boss);
        if (profile.SourceGame is { } game)
        {
            var cue = Assert.Single(requests);
            Assert.Equal(game, cue.Game);
            Assert.Equal(kind == PlayerWeaponKind.Lemon ? 1 : kind == PlayerWeaponKind.SemiCharged ? 4 : game == OriginalGame.X1 ? 2 : 5, cue.Command);
            Assert.Equal(1, cue.ChannelIndex);
        }
        else
            Assert.Empty(requests);
        Assert.Equal(profile, shot.Profile);
    }

    [Theory]
    [InlineData("x1", false, 1)]
    [InlineData("x2", false, 1)]
    [InlineData("x2", true, 3)]
    [InlineData("x3", true, 3)]
    public void BasicX2ChargeWithoutAnOptionalFactoryRetainsTheRequestedMuzzleAndUsesNativeFrames(
        string physics, bool right, byte id)
    {
        engine.PlayerProfile = PlayerProfile.FromName(physics);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(physics);
        engine.PlayerBuster = BusterProfile.X2;
        using var sheet = PrepareBusterSheet();
        var owner = Target();
        owner.CapturePhysics(engine.PlayerPhysics);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var state = typeof(Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!;
        state.SetValue(owner, PlayerState.PRE_WALK);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Vector muzzle = physics == "x2" ? XSharp.Gameplay.X2.X2BusterControl.GunOrigin(owner.Origin, 58, right)
            : owner.Origin + (right ? 21 : -21, -7);
        var shot = Assert.IsType<X2StoredBuster>((id == 1
            ? engine.ShootSemiCharged(owner, muzzle)
            : engine.ShootCharged(owner, muzzle)).Target);
        owner.Direction = owner.Direction.Oposite();
        state.SetValue(owner, PlayerState.STAND);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(id, shot.OriginalState.Id);
        Assert.Equal(physics == "x2" ? 58 : 0, shot.OriginalState.PoseIndex);
        Assert.Equal(muzzle, shot.Origin);
        Assert.False(shot.Visible);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, shot.Direction);
        shot.CheckTouchingEntities = false;
        long now = engine.FrameCounter;
        int marker = id == 1 ? 9 : 5;
        for (int visit = 1; visit <= marker + 2; visit++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, now + visit);
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin + (visit, visit));
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            int movement = visit <= marker ? visit : marker +
                (right ? 1 : -1) * (id == 1 ? 6 * (visit - marker) : 8 * (visit - marker - 1));
            Assert.Equal(muzzle + (movement, 0), shot.Origin);
            Assert.True(shot.Visible);
            Assert.Equal(shot.BaseDamage, shot.Damage);
            Assert.Equal(shot.OriginalState.AnimationFrame, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal("X2 Buster", shot.PaletteName);
        }
    }

    [Fact]
    public void BusterSelectionCannotLoadAnotherBankDuringGameplay()
    {
        engine.PlayerBuster = BusterProfile.X1;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
        Assert.Throws<InvalidOperationException>(() => engine.PlayerBuster = BusterProfile.X3);
        Assert.Equal(BusterProfile.X1, engine.PlayerBuster);
    }

    [Theory]
    [InlineData(PlayerWeaponKind.Lemon)]
    [InlineData(PlayerWeaponKind.SemiCharged)]
    [InlineData(PlayerWeaponKind.Charged)]
    public void NativeX3ProjectilesExposeBusterIdentityAndDelayFullChargeDamage(PlayerWeaponKind kind)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        Player owner = Target();
        owner.Direction = Direction.LEFT;
        NativeX3Buster shot = (NativeX3Buster) (kind switch
        {
            PlayerWeaponKind.Lemon => engine.ShootLemon(owner, (120, 100), true).Target,
            PlayerWeaponKind.SemiCharged => engine.ShootSemiCharged(owner, (120, 100)).Target,
            _ => engine.ShootCharged(owner, (120, 100)).Target
        });
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(kind, shot.BusterKind);
        Assert.Equal(kind == PlayerWeaponKind.Lemon, shot.IsDashBuster);
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
        Assert.Equal(BusterProfile.X3.GetDamage(kind, kind == PlayerWeaponKind.Lemon), shot.BaseDamage);
        Assert.Equal(kind != PlayerWeaponKind.Charged, shot.Damage > 0);
        Assert.Equal(shot.OriginalState.CanDamage, shot.Damage > 0);
        // Equipment/profile selection for later shots cannot change an already spawned projectile.
        engine.PlayerBuster = BusterProfile.X1;
        Assert.Equal(BusterProfile.X3, shot.Profile);
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
    }

    [Theory]
    [InlineData((byte) 0)]
    [InlineData((byte) 1)]
    [InlineData((byte) 3)]
    public void HostedX3BusterUsesNativeMotionWithoutApplyingWorldPhysicsASecondTime(byte id)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        Player owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.Origin = (128, 112);
        NativeX3Buster shot = (NativeX3Buster) (id switch
        {
            0 => engine.ShootLemon(owner, (120, 100), false).Target,
            1 => engine.ShootSemiCharged(owner, (120, 100)).Target,
            _ => engine.ShootCharged(owner, (120, 100)).Target
        });
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        var reference = new X3BusterControl();
        reference.Initialize(id, true, shot.Origin);
        for (int frame = 0; frame < 12; frame++)
        {
            if (frame != 0)
                reference.Step(owner.RequestedPhysicsOrigin, 49, engine.Camera.Left.Floor(), engine.Camera.Top.Floor());
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(reference.Origin, shot.Origin);
            Assert.Equal(reference.Velocity, shot.Velocity);
            Assert.Equal(reference.OriginalState, shot.OriginalState);
        }
    }

    [Fact]
    public void X1BusterUsesAssemblyPivotsAndTheSixTickFlightCycle()
    {
        using var sheet = PrepareBusterSheet();
        void Check(string name, params (int Left, int X, int Y)[] expected)
        {
            var sequence = sheet.GetFrameSequence("X1/" + name);
            Assert.Equal(expected.Length, sequence.Count);
            for (int i = 0; i < expected.Length; i++)
            {
                var box = sequence[i].SourceBox;
                Assert.Equal((FixedSingle)expected[i].Left, box.Left);
                Assert.Equal(new Vector(expected[i].X, expected[i].Y), box.Origin - box.LeftTop);
            }
        }

        // $AF:E4FA selects 2,2,3,4,4,3 before looping. Its timer is
        // independent of the contact box and the arm upgrade.
        Check("ChargedShot", (199, 20, 16), (199, 20, 16), (239, 12, 16),
            (271, 22, 16), (271, 22, 16), (239, 12, 16));
        Check("ChargedShotHit", (320, 7, 10), (320, 7, 10), (341, 8, 14), (341, 8, 14),
            (320, 7, 10), (320, 7, 10), (320, 7, 10), (320, 7, 10));
        Check("LemonShotExplode", (137, 6, 6), (137, 6, 6), (137, 6, 6), (137, 6, 6),
            (154, 7, 7), (154, 7, 7), (172, 8, 8));
        var hit = sheet.GetFrameSequence("X1/ChargedShotHit")[0].X1Pieces;
        // The atlas trims one column on each side. X1 still tests the
        // original six anchors before emitting the four visible pieces.
        Assert.True(hit.NeedsSplit(255, 256, false));
        Assert.False(hit.NeedsSplit(254, 256, false));
        Assert.Equal(4, hit.Parts.Count(p => X1SpritePieces.Submitted(255 + p.X, 125 + p.Y, 256, 224)));
        Assert.Equal(7, hit.Parts[^1].Frame.SourceBox.Width.Floor());
        var muzzle = sheet.GetFrameSequence("X1/ChargedShotFiring");
        for (int i = 1; i <= 5; i++)
        {
            var box = muzzle[i].SourceBox;
            Assert.Equal(i == 1 ? new Vector(7, 10) : new Vector(8, 8), box.Origin - box.LeftTop);
        }
    }

    [Fact]
    public void ProfileSpecificRowsArePreparedAlongsideLegacyArt()
    {
        var sheet = PrepareBusterSheet();
        Assert.Equal((FixedSingle) 138, sheet.GetFrameSequence("X1/SemiChargedShotFiring")[0].BoundingBox.Left);
        Assert.Equal((FixedSingle) 274, sheet.GetFrameSequence("X2/SemiChargedShotFiring")[0].BoundingBox.Top);
        Assert.Equal((FixedSingle) 535, sheet.GetFrameSequence("X3/LemonShot")[0].BoundingBox.Top);
        Assert.Equal((FixedSingle) 253, sheet.GetFrameSequence("LemonShot")[0].BoundingBox.Top);
        Assert.Equal((FixedSingle) 199, sheet.GetFrameSequence("X1/ChargedShot")[0].BoundingBox.Left);
        Assert.Equal((FixedSingle) 193, sheet.GetFrameSequence("X3/ChargedShot")[0].BoundingBox.Left);
    }

    [Fact]
    public void X1SemiChargedUsesItsOwnMuzzleFlightAndImpactClocks()
    {
        using var sheet = PrepareBusterSheet();
        void Check(string name, params (int Left, int X, int Y)[] expected)
        {
            var sequence = sheet.GetFrameSequence("X1/SemiChargedShot" + name);
            Assert.Equal(expected.Length, sequence.Count);
            for (int i = 0; i < expected.Length; ++i)
            {
                var cell = sequence[i];
                var box = cell.SourceBox;
                Assert.Equal((FixedSingle)expected[i].Left, box.Left);
                Assert.Equal(new Vector(expected[i].X, expected[i].Y), box.Origin - box.LeftTop);
                Assert.NotNull(cell.X1Pieces);
            }
        }

        // $AF:AB41 holds its last image across two distinct launch entries.
        Check("Firing", (138, 4, 7), (138, 4, 7), (158, 4, 12), (158, 4, 12),
            (187, 4, 6), (187, 4, 6), (221, 4, 4), (221, 4, 4), (221, 4, 4), (221, 4, 4));
        // The flight handler spends the first tick of $AF:AB52 immediately.
        Check("", (388, 4, 11), (388, 4, 11), (344, 4, 6), (303, 3, 10), (303, 3, 10), (344, 4, 6));
        Check("Hit", (434, 4, 7), (434, 4, 7), (454, 4, 12), (454, 4, 12), (454, 4, 12),
            (454, 4, 12), (434, 4, 7), (434, 4, 7), (434, 4, 7), (434, 4, 7));
        Assert.Equal(0, sheet.GetFrameSequence("X1/SemiChargedShot").LoopFromFrame);
        foreach (string prefix in new[] { "", "X2/", "X3/" })
        {
            Assert.Equal(5, sheet.GetFrameSequence(prefix + "SemiChargedShotFiring").Count);
            Assert.Equal(12, sheet.GetFrameSequence(prefix + "SemiChargedShot").Count);
        }
    }

    private MemorySheet PrepareBusterSheet()
    {
        var sheet = new MemorySheet();
        Weapon.AddSequences(sheet);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X Weapons"] = sheets.Count;
        sheets.Add(sheet);
        var muzzleSheet = new MemorySheet();
        muzzleSheet.AddFrameSquence("Muzzle").AddFrame(new Box(0, 0, 128, 128), Box.EMPTY_BOX, 1, true);
        Get<Dictionary<string, int>>("spriteSheetsByName")["X1 Native Arm Muzzle"] = sheets.Count;
        sheets.Add(muzzleSheet);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(X1ArmMuzzleWeapon).AssemblyQualifiedName!] = new PrecacheAction(typeof(X1ArmMuzzleWeapon)) { Called = true };
        var armTrail = typeof(XSharp.Engine.Entities.Effects.X2ArmTrailEffect);
        actions[armTrail.AssemblyQualifiedName!] = new PrecacheAction(armTrail) { Called = true };
        foreach (var type in new[] { typeof(Weapon), typeof(BusterLemon), typeof(BusterSemiCharged), typeof(BusterCharged), typeof(NativeX3Buster), typeof(X3ArmOrbWeapon), typeof(X3CrossShotWeapon), typeof(X2StoredBuster), typeof(X2PurpleBuster), typeof(X1ArmBusterWeapon), typeof(XSharp.Engine.Entities.Effects.X3BusterTrailEffect), typeof(XSharp.Engine.Entities.Effects.X3ArmOrbTrail) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        return sheet;
    }
}
