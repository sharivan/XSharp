using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using System.Reflection;
using Xunit;
namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(428)]
    [InlineData(474)]
    [InlineData(380)]
    [InlineData(535)]
    [InlineData(205)]
    [InlineData(832)]
    public void MovieNeonLaunchMatchesMothAndCatfish(int trigger)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "neons.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => int.Parse(row[1]) == trigger).ToArray();
        Assert.Equal(trigger - 1, int.Parse(rows[0][2]));
        Assert.Equal(trigger switch { 428 => 461, 474 => 509, 380 => 406, 535 => 562, 205 => 257, 832 => 860, _ => -1 },
            int.Parse(rows[^1][2]));
        Assert.Equal(Enumerable.Range(trigger - 1, rows.Length), rows.Select(row => int.Parse(row[2])));
        var first = rows[0];
        bool x3 = first[0] == "x3";
        var game = x3 ? OriginalGame.X3 : OriginalGame.X2;
        var player = PrepareEquippedX3Arms(first[0]);
        player.CapturePhysics(PlayerPhysicsProfile.FromName(first[0]));
        engine.EquipArmor(ArmorParts.Arms, new(game));
        engine.EquipArmor(ArmorParts.Legs, new(game));
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        player.Direction = Speed(first).X < 0 ? Direction.LEFT : Direction.RIGHT;
        player.SetAirSpeed(engine.PlayerPhysics.WalkingSpeed);
        byte counter = x3 ? (byte)201 : (byte)200;
        bool second = first[3][6] != 'Y';
        player.RestoreNativeBusterCharge(second ? new(counter, 0, 1, 2, 4, 0, 2) : new(counter, 10, 1, 1, 4, 2, 2));
        player.PushKeys(second ? Keys.NONE : Keys.SHOT);
        // Initialize the recorded dash axis before applying the movie inputs.
        player.Tick((first[4] == "104" ? Keys.UP : Input(first) & ~Keys.UP) | Keys.DASH | (second ? Keys.NONE : Keys.SHOT));
        Assert.True(player.AirDashing);
        if (x3)
        {
            new JsonLevelLoader(LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "Catfish.xlevel")))
                .ApplyGeometry(engine);
            player.Origin = Position(first);
            engine.Camera.NoConstraints = true;
            engine.Camera.LeftTop = player.Origin.RoundToFloor() - new Vector(128, 112);
        }
        var offset = Position(first) - player.Origin;
        player.Velocity = Speed(first);
        foreach (var row in rows.Skip(1))
        {
            if (row[10] == "1") player.Tick(Input(row));
            var arm = player.NativeArmFiringState;
            bool pose = int.Parse(row[4]) switch
            {
                78 or 80 => arm.Active && arm.Air && arm.Second == second,
                6 => !arm.Active && player.GoingUp,
                8 => !arm.Active && player.Falling && !player.AirDashing,
                84 or 104 => !arm.Active && player.AirDashing,
                18 => !arm.Active && player.WallSliding,
                16 => !arm.Active && player.WallJumping,
                _ => false
            };
            if (arm.Active)
                Assert.True(arm.Script == ushort.Parse(row[11]) && arm.Remaining == byte.Parse(row[12]),
                    $"frame {row[2]} script {arm.Script:X4}/{arm.Remaining}, expected {ushort.Parse(row[11]):X4}/{row[12]}");
            Assert.True(pose && Position(row) == player.Origin + offset && Speed(row) == player.Velocity,
                $"frame {row[2]} got {player.State} {player.Origin+offset} {player.Velocity} arm={arm.Active} script={arm.Script:X4}/{arm.Remaining} expected {row[4]} {Position(row)} {Speed(row)}");
        }

        static Keys Input(string[] row) => (row[3][0] == 'U' ? Keys.UP : Keys.NONE)
            | (row[3][2] == 'L' ? Keys.LEFT : Keys.NONE) | (row[3][3] == 'R' ? Keys.RIGHT : Keys.NONE)
            | (row[3][6] == 'Y' ? Keys.SHOT : Keys.NONE) | (row[3][7] == 'B' ? Keys.JUMP : Keys.NONE)
            | (row[3][9] == 'A' ? Keys.DASH : Keys.NONE);
        static Vector Position(string[] row) => new(FixedSingle.FromSubpixels(int.Parse(row[6])), FixedSingle.FromSubpixels(int.Parse(row[7])));
        static Vector Speed(string[] row) => new(FixedSingle.FromSubpixels(int.Parse(row[8])), FixedSingle.FromSubpixels(-int.Parse(row[9])));
    }

    [Theory]
    [InlineData("x2", false, false)]
    [InlineData("x2", true, true)]
    [InlineData("x3", true, false)]
    [InlineData("x3", false, true)]
    public void AirShotWallTransitionRequiresHeldDirectionAndClimbableContact(string profile, bool second, bool left)
    {
        var player = PrepareEquippedX3Arms(profile);
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        engine.EquipArmor(ArmorParts.Arms, new(profile == "x2" ? OriginalGame.X2 : OriginalGame.X3));
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var toward = (left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP;
        var layout = engine.World.ForegroundLayout;
        foreach (var (material, held) in new[] { (CollisionData.UNCLIMBABLE_SOLID, true),
                                                (CollisionData.SOLID, false), (CollisionData.SOLID, true) })
        {
            for (int y = 128; y <= 224; y += 16)
                layout.AddMap((left ? 112 : 160, y), material);
            player.ClearFloorContact();
            player.Fall();
            player.Origin = (left ? 136 : 152, 200);
            player.Direction = side;
            player.SetAirSpeed(player.Physics.WalkingSpeed);
            player.Velocity = (0, -2);
            player.ResolvedWallContact = Direction.NONE;
            SnesArmFiringControl control = profile == "x2" ? new X2ArmFiringControl() : new X3ArmFiringControl();
            control.Begin(second, true);
            player.RestoreNativeArmFiring(control.Snapshot);
            for (int tick = 0; tick < 4 && player.ResolvedWallContact == Direction.NONE; tick++)
                player.Tick(toward);
            Assert.Equal(side, player.ResolvedWallContact);
            var previous = (player.Origin, player.Velocity);
            player.Tick(held ? toward : Keys.JUMP);
            bool slide = held && material == CollisionData.SOLID;
            Assert.Equal(slide, player.WallSliding);
            Assert.Equal(!slide, player.NativeArmFiringState.Active);
            if (slide) Assert.Equal(previous, (player.Origin, player.Velocity));
        }
    }

    [Fact]
    public void UpwardSecondShotResumesFromEntryBeforeTheFirstAirUpdate()
    {
        var control = new X3ArmFiringControl();
        control.Begin(true, false, upwardDash: true);
        Assert.True(control.Step(false, true, false).JumpImpulse);
        var entry = control.Snapshot;
        Assert.Equal(0xD162, entry.Script);
        Assert.Equal(76, entry.PendingSelector);
        var restored = new X3ArmFiringControl();
        restored.Restore(entry);
        Assert.Equal(entry, restored.Snapshot);
        Assert.Equal(control.Image, restored.Image);
        for (int i = 0; i < 16; i++)
        {
            Assert.Equal(control.Step(false, false, false), restored.Step(false, false, false));
            Assert.Equal(control.Snapshot, restored.Snapshot);
        }
        Assert.False(restored.Active);
    }

    public static IEnumerable<object[]> NeonOptions=>new[]
    {
        new object[]{"sv_x2_neon_jump",OriginalGame.X2,false,false},
        new object[]{"sv_x3_neon_jump_horizontal",OriginalGame.X3,false,false},
        new object[]{"sv_x3_neon_jump_up",OriginalGame.X3,true,false},
        new object[]{"sv_x3_saber_neon_horizontal",OriginalGame.X3,false,true},
        new object[]{"sv_x3_saber_neon_up",OriginalGame.X3,true,true}
    };
    [Theory,MemberData(nameof(NeonOptions))]
    public void NeonOptionsDefaultOnAreIndependentAndSurviveConsoleState(string name,OriginalGame game,bool up,bool saber)
    {
        var console=ConsoleForTest();var option=console.Variables[name];
        Assert.Equal("1",option.DefaultValue);Assert.True(option.Bool);Assert.True(option.AffectsSimulation);
        Assert.Equal(ConVarPersistence.AcrossMaps,option.Persistence);Assert.Equal(ConVarAccess.Administrator,option.WriteAccess);
        Assert.Equal("XSHARP_CVAR_"+name.ToUpperInvariant(),option.EnvironmentVariable);
        foreach(object[] row in NeonOptions)Execute(console,row[0]+" 0");
        Assert.False(engine.IsNeonJumpEnabled(game,up,saber));
        Execute(console,name+" 1");Assert.True(engine.IsNeonJumpEnabled(game,up,saber));
        foreach(object[] row in NeonOptions)
            Assert.Equal((string)row[0]==name,engine.IsNeonJumpEnabled((OriginalGame)row[1],(bool)row[2],(bool)row[3]));
        string saved=console.CaptureState();Execute(console,name+" 0");console.RestoreState(saved);
        Assert.True(engine.IsNeonJumpEnabled(game,up,saber));
        console.ApplyEnvironment(key=>key==option.EnvironmentVariable?"0":null);
        Assert.False(engine.IsNeonJumpEnabled(game,up,saber));
    }

    [Theory]
    [InlineData(OriginalGame.X2,false,false)] [InlineData(OriginalGame.X2,false,true)]
    [InlineData(OriginalGame.X3,false,false)] [InlineData(OriginalGame.X3,false,true)]
    [InlineData(OriginalGame.X3,true,false)] [InlineData(OriginalGame.X3,true,true)]
    public void ArmNeonOptionControlsTheActualAirDashReleaseImpulse(OriginalGame game,bool upward,bool enabled)
    {
        var player=PrepareEquippedX3Arms(game==OriginalGame.X2?"x2":"x3");
        engine.EquipArmor(ArmorParts.Arms,new(game));engine.EquipArmor(ArmorParts.Legs,new(game));
        string option=game==OriginalGame.X2?"sv_x2_neon_jump":upward?"sv_x3_neon_jump_up":"sv_x3_neon_jump_horizontal";
        Execute(ConsoleForTest(),option+(enabled?" 1":" 0"));
        player.ClearFloorContact();player.Fall();player.Origin=(128,320);
        player.Velocity=(0,FixedSingle.FromSubpixels(192));player.Direction=Direction.RIGHT;
        player.SetAirSpeed(engine.PlayerPhysics.WalkingSpeed);
        player.RestoreNativeBusterCharge(new(game==OriginalGame.X3?(byte)201:(byte)200,10,1,1,4,2,2));
        player.PushKeys(Keys.SHOT);player.Tick(Keys.SHOT|Keys.DASH|Keys.RIGHT|(upward?Keys.UP:0));
        Assert.True(player.AirDashing);
        player.Tick(Keys.RIGHT|Keys.JUMP|(upward?Keys.UP:0));
        Assert.True(player.NativeArmFiringState.Active);Assert.Equal(upward,player.NativeArmFiringState.UpwardDash);
        Assert.Equal(enabled?FixedSingle.FromSubpixels(-0x553):FixedSingle.ZERO,player.Velocity.Y);
        player.Tick(Keys.RIGHT|Keys.JUMP);Assert.Equal(enabled,player.Velocity.Y<0);
        if(upward)
        {
            const BindingFlags hidden=BindingFlags.NonPublic|BindingFlags.Instance;
            var state=player.NativeArmFiringState;
            string json=(string)typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime",hidden)!.Invoke(engine,null)!;
            player.RestoreNativeArmFiring(default);
            typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime",hidden)!.Invoke(engine,[json]);
            Assert.Equal(state,player.NativeArmFiringState);Assert.True(player.NativeArmFiringState.UpwardDash);
        }
    }

    [Theory]
    [InlineData(false,false)] [InlineData(false,true)] [InlineData(true,false)] [InlineData(true,true)]
    public void SaberNeonOptionControlsItsOwnDirectionWithoutDisablingTheSlash(bool upward,bool enabled)
    {
        var player=PrepareSaberNeonHost();
        string option=upward?"sv_x3_saber_neon_up":"sv_x3_saber_neon_horizontal";
        Execute(ConsoleForTest(),option+(enabled?" 1":" 0"));
        // Disable the corresponding normal Neon too: the saber has its own gate.
        Execute(engine.Console,(upward?"sv_x3_neon_jump_up":"sv_x3_neon_jump_horizontal")+" 0");
        string name=(upward?"up":"horizontal")+"-dash-0";
        var rows=File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Fixtures/Armor/x3-saber-neon.csv"))
            .Skip(1).Select(line=>line.Split(',')).Where(row=>row[0]==name).ToArray();
        int N(string[] row,int field)=>int.Parse(row[field],System.Globalization.CultureInfo.InvariantCulture);
        player.Velocity=new(FixedSingle.FromSubpixels(N(rows[0],9)),FixedSingle.FromSubpixels(-N(rows[0],10)));
        player.SetAirSpeed(FixedSingle.FromSubpixels(N(rows[0],11)));
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash,true,true,13,0,player.Velocity,Vector.NULL_VECTOR,OriginalGame.X3,upward));
        player.RestoreNativeBusterCharge(new(80,12,1,1,8,0,0,1));player.PushKeys(SaberTraceKeys(N(rows[0],4)));
        foreach(var row in rows.Skip(1).Where(row=>N(row,1)<=26))player.Tick(SaberTraceKeys(N(row,4)));
        Assert.True(player.SaberSlashing);Assert.Equal(upward,player.TechniqueSnapshot.SaberAction!.Value.UpwardDash);
        Assert.Equal(enabled,player.Velocity.Y<0);
        if(upward)
        {
            const BindingFlags hidden=BindingFlags.NonPublic|BindingFlags.Instance;
            var state=player.TechniqueSnapshot;
            string json=(string)typeof(BaseEngine).GetMethod("CapturePlayerTechniqueRuntime",hidden)!.Invoke(engine,null)!;
            player.CancelSaberAction();
            typeof(BaseEngine).GetMethod("RestorePlayerTechniqueRuntime",hidden)!.Invoke(engine,[json]);
            Assert.Equal(state,player.TechniqueSnapshot);Assert.True(player.SaberSlashing);
        }
    }

    [Theory]
    [InlineData(false,0)] [InlineData(false,1)] [InlineData(false,16)] [InlineData(false,17)]
    [InlineData(true,0)] [InlineData(true,1)] [InlineData(true,16)] [InlineData(true,17)]
    public void DisabledX2NeonRejectsEntryDashAndRecoveryWithEitherDashInput(bool command,int age)
    {
        var player=PrepareEquippedX3Arms("x2");engine.EquipArmor(ArmorParts.Arms,new(OriginalGame.X2));
        Execute(ConsoleForTest(),"sv_x2_neon_jump 0");
        player.ClearFloorContact();player.Fall();player.Origin=(128,320);
        player.Velocity=(0,FixedSingle.FromSubpixels(192));player.Direction=Direction.RIGHT;
        player.SetAirSpeed(engine.PlayerPhysics.WalkingSpeed);
        player.RestoreNativeBusterCharge(new(200,10,1,1,4,2,2));player.PushKeys(Keys.SHOT);
        if(command){player.Tick(Keys.RIGHT|Keys.SHOT);player.Tick(Keys.SHOT);}
        var held=Keys.RIGHT|(command?Keys.NONE:Keys.DASH);
        for(int i=0;i<age;i++)player.Tick(held|Keys.SHOT);
        player.Tick(held|Keys.JUMP);
        Assert.True(player.NativeArmFiringState.Active);Assert.True(player.Velocity.Y>=0);
        player.Tick(Keys.RIGHT|Keys.JUMP);Assert.True(player.Velocity.Y>=0);
    }

    [Theory]
    [InlineData(OriginalGame.X2)] [InlineData(OriginalGame.X3)]
    public void DisablingUnsupportedArmJumpsPreservesGroundJumpsAndShotEmission(OriginalGame game)
    {
        SnesArmFiringControl control=game==OriginalGame.X2?new X2ArmFiringControl():new X3ArmFiringControl();
        control.Begin(false,false);var ground=control.Step(false,true,true,allowUnsupportedJump:false);
        Assert.True(ground.JumpImpulse);
        control.Begin(false,false);var unsupported=control.Step(false,true,false,allowUnsupportedJump:false);
        Assert.False(unsupported.JumpImpulse);Assert.True(unsupported.ClearVertical);
        bool emitted=false;
        for(int i=0;i<100&&control.Active;i++)emitted|=control.Step(false,false,false,allowUnsupportedJump:false).Emit!=0;
        Assert.True(emitted);
    }
    [Fact]
    public void DirectionContextSurvivesNativeActionSnapshotsAndSaberGroundJumpsRemainAvailable()
    {
        var arm=new X3ArmFiringControl();arm.Begin(false,false,upwardDash:true);
        var restored=new X3ArmFiringControl();restored.Restore(arm.Snapshot);Assert.True(restored.UpwardDash);
        var saber=new X3SaberActionControl();saber.Begin(false,true);
        var clone=new X3SaberActionControl();clone.Restore(saber.Snapshot);Assert.True(clone.UpwardDash);
        Assert.True(clone.Step(true,true,true,allowUnsupportedJump:false).JumpImpulse);
        saber.Begin(false,true);var denied=saber.Step(true,false,true,allowUnsupportedJump:false);
        Assert.False(denied.JumpImpulse);Assert.True(denied.ClearVertical);
    }
}
