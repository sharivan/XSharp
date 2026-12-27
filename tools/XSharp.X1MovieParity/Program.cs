using System.Dynamic;
using System.Globalization;
using System.Reflection;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Objects;
using XSharp.Gameplay.X1;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys=XSharp.Engine.Keys;

// This is an explicit diagnostic clip adapter, not a general SNES-state importer.
internal static partial class Program
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    [STAThread]
    private static int Main(string[] args)
    {
        string caller=Environment.CurrentDirectory;
        try
        {
            if(args is ["--verify-muted-channel-factory"])
            {
                ReplayEngine.VerifyMutedChannelFactory();
                Console.WriteLine("Parity channel factory stays muted before startup and after logical volume restore; no playback started.");
                return 0;
            }
            bool checkReload = args is ["--intro-check-reload", _, _, _, "0", "0"];
            bool snapshots = args is ["--intro-transfer-snapshots", _, _, _, _, _];
            bool mainClock = args is ["--intro-main-clock", _, _, _, _, _];
            bool transfers = snapshots || mainClock || args is ["--intro-transfers", _, _, _, _, _];
            bool intro = checkReload || transfers || args is ["--intro" or "--intro-paced" or "--intro-clock", _, _, _, _, _];
            string introRoot = intro ? Path.GetFullPath(args[1]) : "";
            int first = intro ? int.Parse(args[4], CultureInfo.InvariantCulture) : 0;
            int last = intro ? int.Parse(args[5], CultureInfo.InvariantCulture) : 0;
            int paceUntil = !intro ? 0 : args[0] switch { "--intro-paced" => 5, "--intro-clock" => last + 1, _ => 0 };
            if (intro)
            {
                string dir = Path.Combine(introRoot, args[4]);
                args = [Path.Combine(dir, "source.bk2"), dir, args[2], args[3]];
            }
            if(args.Length<4)throw new ArgumentException("movie.bk2 reference-directory imported-level.xlevel empty-output-directory [--native-cadence | --transfer-timing] [--start-frame=N] [--end-frame=N] [--initial-camera-bounds] [--play-bizhawk-start]");
            string moviePath=Path.GetFullPath(args[0]),reference=Path.GetFullPath(args[1]),levelPath=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
            bool nativeCadence=args.Contains("--native-cadence");
            transfers |= args.Contains("--transfer-timing");
            Require(!transfers || !nativeCadence, "Transfer scheduling and assisted cadence cannot be combined.");
            bool traceFirstDifference=args.Contains("--trace-first-difference");
            bool traceActors=args.Contains("--trace-actors");
            bool initialCameraBounds=args.Contains("--initial-camera-bounds");
            bool playFromState=args.Contains("--play-bizhawk-start");
            Require(!playFromState || !initialCameraBounds && !nativeCadence && !args.Contains("--verify-recording"),
                "Console playback owns the camera, inputs and update cadence.");
            var movie=Bk2MovieFile.Read(moviePath);
            int startFrame=int.Parse(args.FirstOrDefault(a=>a.StartsWith("--start-frame=",StringComparison.Ordinal))?.Split('=')[1]??"0",CultureInfo.InvariantCulture);
            Require(startFrame>=0&&startFrame<movie.FrameCount,"Start frame must leave at least one input result");
            int endFrame=int.Parse(args.FirstOrDefault(a=>a.StartsWith("--end-frame=",StringComparison.Ordinal))?.Split('=')[1]??movie.FrameCount.ToString(CultureInfo.InvariantCulture),CultureInfo.InvariantCulture);
            Require(endFrame>startFrame&&endFrame<=movie.FrameCount,"End frame must follow start and stay within the movie");
            int comparedInputs=endFrame-startFrame,initialOffset=startFrame*8192;
            using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(reference,"metadata.json")));
            var meta=metadata.RootElement;
            Require(movie.Headers.GetValueOrDefault("SHA1") is "449A00631208FBCC8D58209E66D0D488674B7FB1" or "C65216760BA99178100A10D98457CF11496C2097","Unsupported X1 movie revision");
            Require(meta.GetProperty("movie_sha256").GetString()==Hash(moviePath),"Reference movie hash differs");
            string trace=Path.Combine(reference,"frames.csv"),scenePath=Path.Combine(reference,"scene.bin");
            Require(meta.GetProperty("trace_sha256").GetString()==Hash(trace)&&meta.GetProperty("scene_sha256").GetString()==Hash(scenePath),"Reference data hash differs");
            var lines=File.ReadAllLines(trace);var columns=lines[0].Split(',');
            var rows=lines.Skip(1).Select(line=>line.Split(',')).Select(values=>columns.Select((key,index)=>(key,values[index])).ToDictionary(p=>p.key,p=>int.Parse(p.Item2,CultureInfo.InvariantCulture))).ToArray();
            byte[] scene=File.ReadAllBytes(scenePath);
            Require(rows.Length==movie.FrameCount+1&&rows.Select((r,i)=>r["frame"]==i).All(v=>v)&&scene.Length==rows.Length*8192,"Expected consecutive complete frame-zero reference");
            bool verifyReady=args.Contains("--verify-ready");
            Require(intro || verifyReady || scene[initialOffset+0xBA9]!=0,"The reference player is not initialized; startup needs its own adapter. Use an explicit supported --start-frame=N for a bounded gameplay comparison.");
            Require(intro || rows[startFrame]["state"] is 0 or 42,"Only idle/paused-ladder initial states have an explicit adapter");
            using var package=ZipFile.OpenRead(levelPath);
            using var levelHeader=JsonDocument.Parse(package.GetEntry("level.json")!.Open());
            Require(levelHeader.RootElement.GetProperty("game").GetString()=="X1"&&levelHeader.RootElement.GetProperty("stageId").GetInt32()==rows[startFrame]["stage"],"Imported level does not match the reference stage");
            string? levelSourceSha1=levelHeader.RootElement.GetProperty("sourceSha1").GetString();
            Require(!Directory.Exists(output)||!Directory.EnumerateFileSystemEntries(output).Any(),"Use an empty output directory");
            Directory.CreateDirectory(output);
            Environment.CurrentDirectory=AppContext.BaseDirectory;
            using var form=new Form{ClientSize=new System.Drawing.Size(768,672),ShowInTaskbar=false};
            dynamic init=new ExpandoObject();init.control=form;
            BaseEngine.Initialize(typeof(ReplayEngine),init,
                new IGameContentModule[]{new XSharp.Enemies.X1.X1EnemiesModule(),new XSharp.Objects.X1.X1ObjectsModule(),new XSharp.Bosses.X1.X1BossesModule()},
                new DemoGameManager("X1.MovieParity", LevelDefinition.FromFile(levelPath))
                {
                    InitialCheckpoint = (ushort)(intro
                        ? MovieSceneTrace.StartupCheckpoint(MovieSceneTrace.RequireStartup(movie))
                        : rows[startFrame]["checkpoint"]),
                    ShowX1IntroPassword = intro && !checkReload
                },
                (Action<BaseEngine>)(engine=>
                {
                    engine.ConsoleAutoConfig=false;
                    engine.PlayerProfile=PlayerProfile.X1Strict;
                    engine.UseOriginalObjectSlots=true;
                    engine.RegisterAssetAssembly(Assembly.Load("XSharp.Assets.X1"));
                    if((scene[initialOffset+0x1F99]&8)!=0)engine.EquipArmor(ArmorParts.Legs,new(OriginalGame.X1));
                }));
            var engine=(ReplayEngine)BaseEngine.Engine;
            RequireMutedOutput(engine);
            for(int i=0;i<420;i++)BaseEngine.RunSingleFrame();
            Require(engine.CurrentGame==OriginalGame.X1&&engine.CurrentLevel==rows[startFrame]["stage"]&&engine.Player.Alive&&!engine.Player.NoClip&&!engine.Player.GodMode,"Wrong initial host/player configuration");
            engine.Console.Enqueue($"sv_x1_transfer_timing {(transfers ? 1 : 0)}");
            engine.Console.AdvanceFrame();
            Require(engine.UseX1TransferTiming == transfers, "Transfer timing setting was not applied");
            if (checkReload)
                return CheckIntroReload(engine);
            if (intro)
                return IntroSeries(engine, introRoot, output, first, last, paceUntil, snapshots, mainClock);
            var initial=rows[startFrame];var player=engine.Player;
            if (verifyReady)
            {
                Require(startFrame == 0 && movie.BizHawk != null && scene[0xBA9] == 0, "Expected a READY snapshot");
                engine.Console.Enqueue($"playdemo \"{moviePath}\" partial");
                engine.Console.AdvanceFrame();
                Require(engine.Demo.Mode == DemoMode.Playback, "READY import was rejected");
                for(int i = 0; i <= movie.FrameCount; i++)
                {
                    if (i > 0) BaseEngine.RunSingleFrame();
                    var r = rows[i];

                    // $81:89FF retains the beam through the last descent. Only the
                    // following $81:8A25 dispatch switches to the landing pose.
                    bool pose = (scene[i * 8192 + 0xBA9], r["state"], r["substate"]) switch
                    {
                        (0, _, _) => !engine.Demo.PlayerDispatched,
                        (_, 0x22, 0 or 2) => player.State == PlayerState.SPAWN,
                        (_, 0x22, 4) => player.State == PlayerState.SPAWN_END,
                        (_, 0, _) => player.State == PlayerState.STAND,
                        (_, 2, _) => player.State == PlayerState.PRE_WALK,
                        (_, 4, _) => player.State == PlayerState.WALK,
                        _ => true
                    };
                    Require(pose && engine.Demo.Position == i && player.Origin == Position(r["x"],r["y"]) &&
                        player.Velocity == Position(r["vx"],-r["vy"]) && engine.RNG.Value == r["rng"] &&
                        engine.Camera.Left.Floor() == r["camera_x"] && engine.Camera.Top.Floor() == r["camera_y"] &&
                        player.Health == (r["health"] & 127),
                        $"READY mismatch {i}: native={r["state"]:X2}/{r["substate"]:X2} index={engine.Demo.Position} pos={player.Origin} vel={player.Velocity} state={player.State} rng={engine.RNG.Value} camera={engine.Camera.LeftTop}");
                }
                Console.WriteLine($"READY and {movie.FrameCount} controller rows matched.");
                return 0;
            }
            if (args.Contains("--verify-bizhawk-start"))
            {
                Require(startFrame == 0 && movie.BizHawk != null, "Expected an initial BSNES state");
                bool boots = (scene[0x1F99] & 8) != 0;
                engine.EquipArmor(ArmorParts.Legs, boots ? null : new(OriginalGame.X1));
                engine.PlayerMaxHealthOverride = 30;
                engine.Console.Enqueue($"playdemo \"{moviePath}\" partial");
                engine.Console.AdvanceFrame();
                Require(engine.Demo.Mode == DemoMode.Playback, "Console did not start partial playback");
                Require(engine.HealthCapacity == scene[0x1F9A] && engine.PlayerArmorEquipment.Legs?.Game ==
                    (boots ? OriginalGame.X1 : (OriginalGame?)null), "Recorded capacity or boots were not restored");
                Require(player.Origin == Position(initial["x"],initial["y"]) &&
                    player.Velocity == Position(initial["vx"],-initial["vy"]) &&
                    player.Health == (initial["health"] & 127) &&
                    engine.Camera.Left.Floor() == initial["camera_x"] &&
                    engine.Camera.Top.Floor() == initial["camera_y"] && engine.Demo.Position == 0, "Imported startup differs from captured player or camera");
                BaseEngine.RunSingleFrame();
                Require(engine.Demo.Position == 1, "First controller input was not consumed");
                Console.WriteLine("Verified partial BizHawk startup and first input.");
                return 0;
            }
            int restoredIdleCapsules = 0;
            bool initialShotHeld = false;
            X1BusterChargeControl.State initialCharge = default;
            if (playFromState)
            {
                Require(startFrame == 0 && movie.BizHawk != null, "Console playback requires the original initial state.");
                engine.Console.Enqueue($"playdemo \"{moviePath}\" partial");
                engine.Console.AdvanceFrame();
                Require(engine.Demo.Mode == DemoMode.Playback && engine.Demo.Position == 0,
                    "Console did not start partial playback at frame zero.");
                // Report only what the imported state supplied. The console has
                // already applied it without any reference trace assistance.
                var ram = movie.BizHawk!.LowRam.Span;
                initialShotHeld = (ram[0xBDF] & 0x40) != 0;
                byte phase = ram[0xC00];
                if (phase != 0)
                    initialCharge = new X1BusterChargeControl.State(ram[0xBFF], phase,
                        ram[0xC03], ram[0xC02], ram[0xC2A], phase == 4);
            }
            else
            {
                Direction direction=(scene[initialOffset+0xBB9]&0x40)!=0?Direction.RIGHT:Direction.LEFT;
                player.Direction=direction;
                typeof(Player).GetProperty(nameof(Player.WalkingResumeUpdatesRemaining))!.SetValue(player,(int)scene[initialOffset+0xBF7]);
                // Restore the original logic clock and idle cursor once. The
                // checkpoint warmup can be in a different blink of the same idle.
                var initialRam = scene.AsSpan(initialOffset, 8192);
                player.AlignX1LogicClock(initialRam[0xB9C]);
                player.SetStandState(direction);
                player.RestoreX1StandPresentation(initialRam.Slice(0xBA8, 0x80));
                typeof(Player).GetMethod("ResetKeys",Private)!.Invoke(player,null);
                // X1 player +37 is the previous held mask at the movie boundary.
                // Seed Shot alone so an ongoing charge cannot create a new press.
                initialShotHeld=(scene[initialOffset+0xBDF]&0x40)!=0;
                if(initialShotHeld)
                    player.PushKeys(Keys.SHOT);
                byte phase=scene[initialOffset+0xC00];
                initialCharge=new X1BusterChargeControl.State(scene[initialOffset+0xBFF],phase,
                    scene[initialOffset+0xC03],scene[initialOffset+0xC02],scene[initialOffset+0xC2A],phase==4);
                if(phase!=0)
                    player.RestoreX1BusterCharge(initialCharge,
                        Player.MovieChargePalette(OriginalGame.X1, scene.AsSpan(initialOffset, 0x2000)));
                if(initial["state"]==42)
                    typeof(Player).GetMethod("SetState",Private,null,[typeof(PlayerState),typeof(Direction),typeof(int)],null)!
                        .Invoke(player,[PlayerState.LADDER,direction,-1]);
                player.Origin=Position(initial["x"],initial["y"]);
                player.Velocity=Position(initial["vx"],-initial["vy"]);
                player.Health=initial["health"]&127;
                engine.RNG.UpdateSeed((ushort)initial["rng"]);
                // Camera.Origin uses the square render projection; Center includes
                // the vertical viewport inset. Match MoveToLeftTop's conversion.
                engine.Camera.SetOrigin(new Vector(initial["camera_x"],initial["camera_y"])+new Vector(engine.Camera.Width,engine.Camera.Width)*FixedSingle.HALF,false);
                engine.Camera.StopMoving();
                if(initialCameraBounds)
                {
                    // X1 stores limits for the top-left corner. The engine constrains the entire viewport.
                    int Word(int address) => System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(initialOffset+address));
                    int left=Word(0x1E56),right=Word(0x1E58),top=Word(0x1E5A),bottom=Word(0x1E5C);
                    Require(left<=initial["camera_x"]&&initial["camera_x"]<=right&&top<=initial["camera_y"]&&initial["camera_y"]<=bottom,
                        "Initial camera is outside its recorded bounds; a transitioning lock needs a separate adapter.");
                    engine.CameraConstraintsBox=new(left,top,right-left+engine.Camera.Width,bottom-top+engine.Camera.Height);
                    // Joined captures can have no embedded state. Use only the
                    // selected initial scene for this explicit alignment, and
                    // keep the placement table restricted to the movie start.
                    engine.RestoreX1SceneSlots(initialRam);
                    engine.RestoreX1CameraLocks(initialRam);
                    if (startFrame == 0 && movie.BizHawk != null)
                        engine.RestoreX1EnemyPlacements(movie.BizHawk);
                    engine.RestartImportedCameraEvents([]);
                    engine.RestoreX1DynamicLines(initialRam);
                    restoredIdleCapsules=RestoreIdleCapsules(engine,initialRam);
                }
            }
            Require(SP(player.Origin.X)==initial["x"]&&SP(player.Origin.Y)==initial["y"]&&SP(player.Velocity.X)==initial["vx"]&&-SP(player.Velocity.Y)==initial["vy"],"Initial motion alignment failed");
            Require(engine.Camera.Left==initial["camera_x"]&&engine.Camera.Top==initial["camera_y"],"Initial camera alignment failed");
            if (args.Contains("--verify-recording"))
            {
                engine.Demo.StartRecording(Path.Combine(output, "recording-smoke.bk2"));
                var recorded = engine.Demo.StopRecording();
                Require(recorded.HasInitialState, "Recording did not capture its initial state");
                if (args.Contains("--verify-snapshot-restore"))
                {
                    var before = (engine.Player.Origin, engine.Player.Velocity, engine.Player.Health, engine.FrameCounter);
                    var beforeActors = engine.Entities.OfType<Sprite>().Where(s => s.Alive)
                        .Select(s => (s.Index, s.GetType().FullName, s.Origin, s.Velocity, s.Health)).OrderBy(s => s.Index).ToArray();
                    string beforeManager = engine.GameManager.CaptureState();
                    ((XSharp.Engine.Demos.IDemoStateHost)engine).RestoreDemoState(recorded.InitialState);
                    Require(before == (engine.Player.Origin, engine.Player.Velocity, engine.Player.Health, engine.FrameCounter),
                        "Snapshot restoration changed the saved player state");
                    Require(beforeActors.SequenceEqual(engine.Entities.OfType<Sprite>().Where(s => s.Alive)
                        .Select(s => (s.Index, s.GetType().FullName, s.Origin, s.Velocity, s.Health)).OrderBy(s => s.Index)),
                        "Snapshot restoration changed a live sprite state");
                    Require(beforeManager == engine.GameManager.CaptureState(), "Snapshot restoration changed game context");
                    player = engine.Player;
                    Console.WriteLine("Production recording and snapshot restore passed for live sprite states, player and game context.");
                }
            }
            int exactPosition=0,exactVelocity=0,exactMotion=0,exactCamera=0,exactRenderCamera=0,exactRng=0,heldUpdates=0;
            int? firstPosition=null,firstVelocity=null,firstCamera=null,firstRenderCamera=null,firstRng=null;
            long maxXError=0,maxYError=0;
            using var csv=new StreamWriter(Path.Combine(output,"comparison.csv"));
            csv.WriteLine("frame,input,original_x,original_y,original_vx,original_vy,xsharp_x,xsharp_y,xsharp_vx,xsharp_vy,dx,dy,dvx,dvy,x_residue,y_residue,vx_residue,vy_residue,original_state,original_substate,xsharp_state,original_camera_x,original_camera_y,xsharp_camera_x,xsharp_camera_y,original_rng,xsharp_rng,original_health,xsharp_health,alive,freezing,freeze_counter,freeze_duration,health_capacity,physical_vx,physical_vy,shooting,render_camera_x,render_camera_y");
            bool exitController=false;
            foreach(var expected in rows.Skip(startFrame).Take(comparedInputs+1))
            {
                int frame=expected["frame"];
                if(frame>startFrame)
                {
                    // $0B9C stops during the stage exit even while the player
                    // runs $81:8BB1. Detect the handoff from the boss slot.
                    if(expected["state"]==0x1A && scene[(frame-1)*8192+0xE68]==0 &&
                        scene[frame*8192+0x1F23]!=0)
                        exitController=true;
                    if(nativeCadence && (exitController ? expected["lag"]!=0 :
                        scene[frame*8192+0xB9C]==scene[(frame-1)*8192+0xB9C]))heldUpdates++;
                    else if (playFromState)
                    {
                        BaseEngine.RunSingleFrame();
                        Require(engine.Demo.Position == frame || frame == movie.FrameCount && engine.Demo.Mode != DemoMode.Playback,
                            $"Playback lost input synchronization at frame {frame}.");
                    }
                    else{engine.Input=movie[frame-1];BaseEngine.RunSingleFrame();}
                }
                RequireMutedOutput(engine);
                if(traceActors)TraceActors(engine,frame,output);
                // The demo can replace the player on a level reload.
                player = engine.Player ?? player;
                int x=SP(player.Origin.X),y=SP(player.Origin.Y),vx=SP(player.ControllerVelocity.X),vy=-SP(player.ControllerVelocity.Y);
                int xr=Residue(player.Origin.X),yr=Residue(player.Origin.Y),vxr=Residue(player.ControllerVelocity.X),vyr=Residue(player.ControllerVelocity.Y);
                bool position=x==expected["x"]&&y==expected["y"]&&xr==0&&yr==0;
                bool velocity=vx==expected["vx"]&&vy==expected["vy"]&&vxr==0&&vyr==0;
                bool camera=engine.Camera.Left==expected["camera_x"]&&engine.Camera.Top==expected["camera_y"];
                var view=engine.WorldCameraLeftTop.RoundToFloor();
                bool renderCamera=view.X==expected["camera_x"]&&view.Y==expected["camera_y"];
                bool rng=engine.RNG.Value==expected["rng"];
                if(frame>startFrame)
                {
                    if(position)exactPosition++;
                    else
                    {
                        if(firstPosition==null&&traceFirstDifference)
                            TraceFirstPositionDifference(engine,player,frame,output);
                        firstPosition??=frame;
                    }
                    if(velocity)exactVelocity++;else firstVelocity??=frame;
                    if(position&&velocity)exactMotion++;
                    if(renderCamera)exactRenderCamera++;else firstRenderCamera??=frame;
                    if(camera)exactCamera++;else firstCamera??=frame;
                    if(rng)exactRng++;else firstRng??=frame;
                    maxXError=System.Math.Max(maxXError,System.Math.Abs(player.Origin.X.RawValue-((long)expected["x"]<<8)));
                    maxYError=System.Math.Max(maxYError,System.Math.Abs(player.Origin.Y.RawValue-((long)expected["y"]<<8)));
                }
                csv.WriteLine(string.Join(',',frame,frame==startFrame?0:(int)movie[frame-1],expected["x"],expected["y"],expected["vx"],expected["vy"],x,y,vx,vy,x-expected["x"],y-expected["y"],vx-expected["vx"],vy-expected["vy"],xr,yr,vxr,vyr,expected["state"],expected["substate"],player.State,expected["camera_x"],expected["camera_y"],((double)engine.Camera.Left).ToString(CultureInfo.InvariantCulture),((double)engine.Camera.Top).ToString(CultureInfo.InvariantCulture),expected["rng"],engine.RNG.Value,expected["health"]&127,((double)player.Health).ToString(CultureInfo.InvariantCulture),player.Alive,engine.Freezing,engine.FreezingFrameCounter,engine.FreezingFrames,engine.HealthCapacity,SP(player.Velocity.X),-SP(player.Velocity.Y),player.Shooting,view.X.Floor(),view.Y.Floor()));
                if(frame>startFrame&&(frame%30==0||frame==endFrame))
                {
                    using var surface=engine.Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface,Path.Combine(output,$"xsharp-{frame}.png"),SharpDX.Direct3D9.ImageFileFormat.Png);
                }
            }
            var report=new{movie=Path.GetFileName(moviePath),movieSha256=Hash(moviePath),referenceTraceSha256=Hash(trace),referenceSceneSha256=Hash(scenePath),levelSha256=Hash(levelPath),
                referenceSha256=Hash(trace),romSha1=movie.Headers.GetValueOrDefault("SHA1"),firstComparedFrame=startFrame,lastComparedFrame=endFrame,completeMovie=startFrame==0&&endFrame==movie.FrameCount,
                firstPositionDifference=firstPosition,firstVelocityDifference=firstVelocity,firstDifference=firstPosition==null?firstVelocity:firstVelocity==null?firstPosition:System.Math.Min(firstPosition.Value,firstVelocity.Value),exactFrames=exactMotion+1,
                engineBuild=new{coreSha256=Hash(typeof(BaseEngine).Assembly.Location),toolSha256=Hash(Assembly.GetExecutingAssembly().Location)},transferTiming=transfers,timingAssistance=new{enabled=nativeCadence,heldUpdates},
                configuration=new{playerProfile=engine.PlayerProfile.Name,physicsProfile=player.Physics.Name,busterProfile=engine.PlayerBuster.Name,
                    originalObjectSlots=engine.UseOriginalObjectSlots,engine.PlayerProfile.UseOriginalX1HeartTankTiming,player.Physics.CompletePlayerPhysicsBeforeActors,player.Physics.UseOriginalLadderTiming,player.Physics.TopLadderClimbMovesBeforeTimer,
                    player.Physics.UseOriginalWallJumpTiming,player.Physics.UseOriginalWallSlideTiming,player.Physics.UseOriginalWalkingStopTiming,
                    player.Physics.UseOriginalWalkingStartTiming,player.Physics.UseOriginalWalkingResumeTiming,
                    player.Physics.PrepareGroundJumpImpulse,player.Physics.LaunchWalkingJumpImmediately,
                    player.Physics.WallJumpDuration,player.Physics.PauseOnAirTurn,player.Physics.DeferWorldCeilingContact,
                    player.Physics.UseOriginalLandingTiming,player.Physics.MovementInputLatency,player.Physics.LadderMovementInputLatency,
                    completeNativeStateImported=false,nativeX1CameraController=false},
                levelSourceSha1,movieRomSha1=movie.Headers.GetValueOrDefault("SHA1"),comparedInputFrames=comparedInputs,excludedAlignedFrameZero=startFrame==0,excludedAlignedInitialState=true,exactPosition,exactVelocity,exactMotion,exactCamera,exactRenderCamera,firstRenderCamera,exactRng,firstPosition,firstVelocity,firstCamera,firstRng,
                positionPercent=100.0*exactPosition/comparedInputs,velocityPercent=100.0*exactVelocity/comparedInputs,motionPercent=100.0*exactMotion/comparedInputs,
                maximumPositionErrorPixels=new{x=maxXError/65536.0,y=maxYError/65536.0},nativeCadenceAssistance=nativeCadence,heldUpdates,diagnostics=new{traceFirstDifference,traceActors},
                automaticWholeSceneParity=false,muted=true,noRomAtRuntime=true,
                initialCameraBounds,playFromState,initialShotHeld,initialCharge,restoredIdleCapsules,
                initialization=playFromState ? "Console playdemo partial with the movie's own inputs and saved start." :
                    "One-time X1 strict profile/boots, facing, logic clock, walking restart counter, paused-ladder or idle script, held Shot and active charge, player motion/health, camera and RNG alignment. The optional initial camera scan also imports supported resource selectors, vacant slot residues, known small effects, matching event controllers and idle capsules. Consumed enemy placements require the original movie table. Checkpoint warmup remains. Active actors, pending events and SNES state are only partially covered."};
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine(JsonSerializer.Serialize(report));return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{BaseEngine.DisposeEngine();Environment.CurrentDirectory=caller;}
    }
    private static Vector Position(int x,int y)=>(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    private static void TraceFirstPositionDifference(ReplayEngine engine,Player player,int frame,string output)
    {
        static object Point(Vector value)=>new{x=(double)value.X,y=(double)value.Y};
        var world=player.WorldCollider;
        bool worldLeft=world.BlockedLeft,worldRight=world.BlockedRight;
        var sprites=player.SpriteCollider;
        var solids=engine.Entities.OfType<Sprite>().Where(s=>s.Alive&&s.CollisionData.IsSolidBlock()&&
            (s.Origin.X-player.Origin.X).Abs<96&&(s.Origin.Y-player.Origin.Y).Abs<96).Select(s=>new {
                type=s.GetType().FullName,s.Index,origin=Point(s.Origin),velocity=Point(s.Velocity),
                material=s.CollisionData.ToString(),
                hitbox=new{left=(double)s.Hitbox.Left,top=(double)s.Hitbox.Top,right=(double)s.Hitbox.Right,bottom=(double)s.Hitbox.Bottom}
            }).ToArray();
        var data=new{frame,origin=Point(player.Origin),requested=Point(player.RequestedPhysicsOrigin),
            worldLeft,worldRight,spriteLeft=sprites.BlockedLeft,spriteRight=sprites.BlockedRight,solids,
            scope="Optional read-only engine-side diagnostic at the first divergent position; not an import or comparison of native actors."};
        File.WriteAllText(Path.Combine(output,"first-position-difference.json"),JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));
    }
    // A fresh viewport scan queues placements for the next update. At a save
    // boundary only complete placements already active in the captured pool.
    private static int RestoreIdleCapsules(ReplayEngine engine, ReadOnlySpan<byte> initial)
    {
        int restored = 0;
        for (int slot = 0xE68; slot < 0x1228; slot += 64)
        {
            var actor = initial.Slice(slot, 64);
            if (actor[0] == 0 || actor[1] == 0 || actor[10] != 0x4D || actor[2] != 2 || actor[3] != 1)
                continue;

            // Idle animation 0, three bytes per entry (x1-capsule-world-source.json).
            int offset = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(actor[20..]) - 0xB6E5;
            if (offset < 0 || offset > 9 || offset % 3 != 0)
                continue;
            int x = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(actor[5..]);
            int y = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(actor[8..]);
            var capsule = engine.Entities.OfType<ArmorCapsule>().SingleOrDefault(c =>
                c.Game == OriginalGame.X1 && c.Spawning && !c.MarkedToRemove &&
                c.Origin.X.Floor() == x && c.Origin.Y.Floor() == y);
            if (capsule == null)
                continue;

            var pending = (EntitySet<Entity>)typeof(BaseEngine).GetField("spawnedEntities", Private)!.GetValue(engine)!;
            Require(pending.Contains(capsule), "Initial capsule is missing from the spawn queue");
            // Reused X1 enemy slots retain both fractional bytes. Seed the
            // already-matched idle capsule once, before normal spawn and release.
            capsule.Origin = Position((x << 8) | actor[4], (y << 8) | actor[7]);
            pending.Remove(capsule);
            typeof(BaseEngine).GetMethod("CompleteEntitySpawn", Private)!.Invoke(engine, [capsule]);
            Require(capsule.Alive && !capsule.MarkedToRemove &&
                capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.Idle,
                "Initial capsule did not enter idle");
            var control = (X1ArmorCapsuleWorldControl)typeof(ArmorCapsule).GetField("x1Control", Private)!.GetValue(capsule)!;
            control.Restore(control.Snapshot with { Animation = 0, Entry = offset / 3, AnimationRemaining = actor[19] });
            capsule.SetCurrentAnimationByName("Original", actor[23]);
            capsule.Animating = false;
            capsule.Visible = true;
            restored++;
        }
        return restored;
    }

    private static void RequireMutedOutput(BaseEngine engine)
    {
        for(int channel=0;channel<8;channel++)
            Require(engine.GetSoundChannelByIndex(channel) is XSharp.Engine.Sound.NAudioSoundChannel { Muted:true,OutputVolume:0 },
                $"Parity output channel{channel} became audible");
    }
    private static readonly PropertyInfo NativeSlot = typeof(Entity).GetProperty("CameraEventSlotAddress", Private)!;
    private static readonly FieldInfo LiftPhase = typeof(XSharp.Objects.X1.BoomerKuwangerElevator).GetField("phase", Private)!;

    private static void TraceActors(ReplayEngine engine,int frame,string output)
    {
        var player = engine.Player;
        var dash = player?.HorizontalDashPresentation is { } pose
            ? new { image=pose.Image, sequence=pose.Sequence, ticks=pose.Ticks } : null;
        var playerState = player == null ? null : new {
            state=player.State.ToString(), sequence=player.CurrentAnimationName, tick=player.CurrentAnimation?.CurrentFrame,
            facing=player.Direction.ToString(), player.WallJumpAge, player.Shooting,
            request=player.X1RequestPresentation, slide=player.X1WallSlidePresentation, stand=player.X1StandPresentation,
            landing=player.X1LandingPresentation, air=player.X1AirPresentation, dash,
            walk=player.X1WalkingPresentationIndex, walkTimer=player.X1WalkingPresentationTicks
        };
        var controllers = engine.Entities.OfType<Entity>()
            .Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
            .Select(e => (entity:e, slot:(ushort)NativeSlot.GetValue(e)!))
            .Where(pair => pair.slot >= 0x1D08 && pair.slot < 0x1E08)
            .OrderBy(pair => pair.slot)
            .Select(pair => new {
                pair.slot, type=pair.entity.GetType().Name, pair.entity.Alive, pair.entity.Spawning,
                x=(double)pair.entity.Origin.X, y=(double)pair.entity.Origin.Y,
                line=pair.entity is XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger trigger ? new {
                    property=trigger.Property.ToString(), trigger.Forward, trigger.Backward, orientation=trigger.Orientation.ToString()
                } : null
            }).ToArray();
        // Shot ownership lives in the weapon bank rather than CameraEventSlotAddress.
        // Inspect an existing bank only. Tracing must not create an actor or a pool.
        var shots = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1228 && c.Pool.UsesNativeSlots);
        // Placed items and launched drops share the same physical bank.
        // A non-sprite event can also remain its owner indefinitely.
        var stageBank = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1628 && c.SlotSize == 48 && c.Pool.UsesNativeSlots);
        var stageSlots = engine.Entities.OfType<Entity>().Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
            .Select(e => (owner: e, address: stageBank != null && stageBank.Pool.TryGetOwnedSlot(e.Index, out var slot)
                ? slot.Address : 0))
            .Where(p => p.address != 0).OrderBy(p => p.address)
            .Select(p => new
            {
                nativeSlot = p.address, type = p.owner.GetType().Name, p.owner.Index, p.owner.Alive, p.owner.Spawning,
                x = (double)p.owner.Origin.X, y = (double)p.owner.Origin.Y,
                link = stageBank!.Pool.ReadRetainedWord(p.owner.Index, 0x0C),
                vx = p.owner is Sprite sx ? (double)sx.Velocity.X : 0,
                vy = p.owner is Sprite sy ? (double)sy.Velocity.Y : 0,
                submitted = p.owner is Sprite { Visible: true, InvisibleOnNextFrame: false },
                collected = p.owner is XSharp.Engine.Entities.Items.Item { Collected: true },
                frame = p.owner is Sprite { Alive: true } drawn ? drawn.CurrentAnimation?.CurrentFrame : null
            }).ToArray();
        // Keep inactive placements needed by the original admission checks.
        // HUD sprites use a separate layout and have no world-space lifecycle.
        var actors=engine.Entities.OfType<Sprite>().Where(s=>s is not XSharp.Engine.Entities.HUD.HUD &&
            (s.Alive || s.Spawning || s.MarkedToRemove || s is XSharp.Engine.Entities.Enemies.RayBit.RayBit
                or XSharp.Engine.Entities.Enemies.AxeMax.AxeMax)).Select(s=>new{
            type=s.GetType().Name,s.Index,s.Alive,s.Spawning,s.MarkedToRemove,s.Invincible,
            s.SpawnOnNear,s.KilledOnOffscreen,s.Visible,offscreen=s.IsOffscreen(VectorKind.ORIGIN),
            health=(double)s.Health,parent=s.Parent?.Index,
            direction=s.Direction.ToString(),actorFrame=s.FrameCounter,
            nativeSlot=s is XSharp.Engine.IX1SmallPoolEffect { NativeSlot: >= 0 } puff
                ? 0x1928 + puff.NativeSlot * 32
                : s is XSharp.Engine.Entities.Weapons.BusterWeapon && shots != null &&
                    shots.Pool.TryGetOwnedSlot(s.Index, out var shot) ? shot.Address : (ushort)NativeSlot.GetValue(s)!,
            tombot=s is XSharp.Engine.Entities.Enemies.Tombot.Tombot { Alive: true, Spawning: false, OriginalControl: { } flyer }
                ? new { phase=flyer.Phase, subphase=flyer.Subphase, timer=flyer.Counter, interval=flyer.Interval,
                    angle=flyer.Angle, turnPending=flyer.TurnPending, image=s.CurrentAnimation?.CurrentFrame,
                    cursor=flyer.Animation.ScriptAddress, remaining=flyer.Animation.Remaining } : null,
            jamminger=s is XSharp.Engine.Entities.Enemies.Jamminger { Alive: true, Spawning: false, OriginalControl: { } pursuit }
                ? new { phase=pursuit.Phase, subphase=pursuit.Subphase, timer=pursuit.Counter,
                    image=s.CurrentAnimation?.CurrentFrame, cursor=pursuit.Animation.ScriptAddress,
                    remaining=pursuit.Animation.Remaining } : null,
            capsuleOverlay=s is XSharp.Engine.Entities.Effects.X1ArmorCapsuleOverlayEffect
                { ControlState: { } upgrade } ? new { upgrade.Reward, upgrade.Outbound, upgrade.Phase,
                    upgrade.Entry, upgrade.Remaining, image=s.CurrentAnimation?.CurrentFrame } : null,
            capsuleParticle=s is XSharp.Engine.Entities.Effects.X1ArmorCapsuleParticleEffect
                { ControlState: { } beam } ? new { beam.GrowthStage, beam.Phase, beam.TargetY,
                    image=s.CurrentAnimation?.CurrentFrame } : null,
            crystal=s is XSharp.Engine.Entities.Effects.X1CapsuleCrystalEffect
                { ControlState: { } glint } ? new { glint.Entry, glint.Remaining,
                    image=s.CurrentAnimation?.CurrentFrame } : null,
            tombotEffect=(s switch
            {
                XSharp.Engine.Entities.Enemies.Tombot.TombotLoad fragment => fragment.OriginalControl,
                XSharp.Engine.Entities.Enemies.Tombot.TombotTakeoffDust takeoff => takeoff.OriginalControl,
                _ => null
            }) is { } effectClock ? new { effectClock.Kind, effectClock.Parity,
                effectClock.Animation.Frame, effectClock.Animation.Remaining,
                effectClock.Animation.ScriptAddress, effectClock.Animation.Flags,
                image=s.CurrentAnimation?.CurrentFrame } : null,
            armorEffect=s is XSharp.Objects.X1.RideArmorEffect overlay
                ? new { overlay.Selector, overlay.Image, overlay.Remaining, overlay.Cursor, overlay.Flags,
                    frame=overlay.CurrentAnimation?.CurrentFrame } : null,
            smoke=s is XSharp.Engine.Entities.Effects.X1ExpandingSmoke dust
                ? new { dust.Image, dust.Remaining, dust.Cursor } : null,
            movementEffect=s is XSharp.Engine.Entities.Effects.X1MovementFlash flash
                ? new { flash.WallKick, flash.Image, flash.Remaining, flash.Cursor, flash.Flags } : null,
            heart=s is XSharp.Engine.Entities.Items.HeartTank pickup && pickup.Alive
                ? new { pickup.Collected, frame=pickup.CurrentAnimation?.CurrentFrame } : null,
            cannon=s is XSharp.Engine.Entities.Enemies.TurnCannon.TurnCannon turret
                ? new { state=turret.State.ToString(), animation=turret.CurrentAnimationName, frame=turret.CurrentAnimation?.CurrentFrame } : null,
            penguin=s is XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin boss
                ? new { state=boss.State.ToString(), animation=boss.CurrentAnimationName, animationFrame=boss.CurrentAnimation?.CurrentFrame,
                    flash=engine.FadingControl.FadingLevel.X,
                    mapFade=engine.World.ForegroundLayout.FadingControl.FadingLevel.X } : null,
            shakeY=s is ICameraShakeSource shake ? (double)shake.CameraShakeOffset.Y : 0,
            vehicleFrame=s is XSharp.Objects.X1.RideArmor armor ? (int?)armor.Control.Animation.Frame : null,
            nativePhase=s switch {
                XSharp.Objects.X1.RideArmor vehicle => (byte?)vehicle.Control.State,
                XSharp.Objects.X1.BoomerKuwangerElevator lift => (byte?)LiftPhase.GetValue(lift),
                XSharp.Engine.Entities.Enemies.RayBit.RayBit body => (byte?)body.OriginalControl.Phase,
                XSharp.Engine.Entities.Enemies.AxeMax.AxeMaxLumberjack lumberjack => (byte?)lumberjack.OriginalControl.Phase,
                _ => null },
            nativeSubphase=s is XSharp.Engine.Entities.Enemies.AxeMax.AxeMaxLumberjack lum ? (byte?)lum.OriginalControl.Subphase : null,
            nativeActionTimer=s is XSharp.Engine.Entities.Enemies.AxeMax.AxeMaxLumberjack clock ? (byte?)clock.OriginalControl.Timer : null,
            nativeRegenerationTimer=s is XSharp.Engine.Entities.Enemies.AxeMax.AxeMaxTrunkBase pile ? (byte?)pile.NativeRegeneration.Timer : null,
            x=(double)s.Origin.X,y=(double)s.Origin.Y,vx=(double)s.Velocity.X,vy=(double)s.Velocity.Y,
            hitbox=new{left=(double)s.Hitbox.Left,top=(double)s.Hitbox.Top,right=(double)s.Hitbox.Right,bottom=(double)s.Hitbox.Bottom}
        }).ToArray();
        var smallBank = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1928 && c.Pool.UsesNativeSlots);
        var capsuleScenes = engine.Entities.OfType<XSharp.Engine.Entities.Objects.ArmorCapsule>()
            .Where(capsule => capsule.Alive && capsule.X1ControlState.HasValue)
            .Select(capsule => new
            {
                capsule.Index,
                body = capsule.X1ControlState,
                image = capsule.CurrentAnimation?.CurrentFrame,
                player = capsule.PlayerScene?.Phase,
                dialogue = capsule.X1Dialogue?.TextState,
                window = capsule.X1Dialogue?.WindowState,
                windowSlot = capsule.X1Dialogue is { } panel && smallBank != null &&
                    smallBank.Pool.TryGetOwnedSlot(panel.Index, out var windowRecord) ? windowRecord.Address : 0
            }).ToArray();
        var holograms = engine.Entities.OfType<XSharp.Engine.Entities.Effects.X1ArmorCapsuleHologramEffect>()
            .Where(effect => effect.Alive || effect.Spawning || effect.MarkedToRemove)
            .Select(effect => new { effect.Index, effect.Alive, effect.Spawning, effect.MarkedToRemove,
                nativeSlot = (ushort)NativeSlot.GetValue(effect)!, effect.Visible, image = effect.CurrentAnimation?.CurrentFrame,
                state = effect.ControlState })
            .ToArray();
        var portraits = engine.Entities.OfType<XSharp.Engine.Entities.HUD.X1CapsulePortraitHUD>()
            .Where(face => face.Alive || face.Spawning || face.MarkedToRemove)
            .Select(face => new { face.Index, face.Alive, face.Spawning, face.MarkedToRemove,
                nativeSlot = (ushort)NativeSlot.GetValue(face)!, face.Visible, image = face.CurrentAnimation?.CurrentFrame,
                state = face.ControlState })
            .ToArray();
        string directory=Path.Combine(output,"actors");Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, $"{frame}.json"), JsonSerializer.Serialize(new
        {
            frame, actors, capsuleScenes, holograms, portraits, playerState, controllers, stageSlots,
            objectTile = engine.ObjectTile, backgroundTile = engine.BackgroundTile, palette = engine.Palette
        }));
    }
    private static int SP(FixedSingle n)=>n.RawValue>>8;
    private static int Residue(FixedSingle n)=>n.RawValue&255;
    private static string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    private static void Require(bool condition,string message){if(!condition)throw new InvalidDataException(message);}
    private sealed class ReplayEngine:DX9Engine
    {
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        // The diagnostic is opt-in. Read the actual submitted texture before
        // the sprite's animation clock advances at the end of the frame.
        internal bool ObserveIntroSprites;
        internal void RecreateGraphicsDevice() => ResetDevice();
        private readonly record struct Draw(XSharp.Graphics.ITexture Texture, bool Mirrored, int Order);
        private readonly Dictionary<FadingControl, List<Draw>> submitted = new();
        private int drawOrder;

        protected override void PrepareRender()
        {
            submitted.Clear();
            drawOrder = 0;
            base.PrepareRender();
        }

        public override void RenderSprite(XSharp.Graphics.ITexture texture, XSharp.Engine.Graphics.Palette palette,
            FadingControl fading, Box box, XSharp.Math.Geometry.Matrix transform, int repeatX = 1, int repeatY = 1)
        {
            if (ObserveIntroSprites && fading != null)
            {
                if (!submitted.TryGetValue(fading, out var draws))
                    submitted[fading] = draws = [];
                draws.Add(new Draw(texture, transform.M11 < 0, drawOrder++));
            }
            base.RenderSprite(texture, palette, fading, box, transform, repeatX, repeatY);
        }

        internal int? BeeOrder(Sprite sprite) =>
            sprite is XSharp.Bosses.X1.BeeBlader or XSharp.Bosses.X1.BeeBladerRotor or XSharp.Bosses.X1.BeeBladerShot
                ? SubmissionOrder(sprite) : null;

        internal int? SubmissionOrder(Sprite sprite) =>
            submitted.TryGetValue(sprite.FadingControl, out var draws) ? draws[0].Order : null;

        internal object[]? BusterDraws(Sprite sprite) =>
            sprite is XSharp.Engine.Entities.Weapons.X1FullCharge or XSharp.Engine.Entities.Weapons.BusterLemon
                or XSharp.Engine.Entities.Weapons.BusterSemiCharged
                or XSharp.Engine.Entities.Effects.X1LemonImpact ? SpriteDraws(sprite) : null;

        internal object[]? SpriteDraws(Sprite sprite) =>
            submitted.TryGetValue(sprite.FadingControl, out var draws)
                ? draws.Select(draw => Describe(sprite.SpriteSheet, draw)).ToArray() : null;

        private static object Describe(XSharp.Engine.Graphics.SpriteSheet sheet, Draw draw)
        {
            for (int i = 0; i < sheet.FrameCount; i++)
            {
                var frame = sheet.GetFrame(i);
                if (!ReferenceEquals(frame.Texture, draw.Texture))
                    continue;
                var rect = frame.SourceBox;
                var pivot = rect.Origin - rect.LeftTop;
                return new
                {
                    left = rect.Left.Floor(), top = rect.Top.Floor(),
                    width = rect.Width.Floor(), height = rect.Height.Floor(),
                    pivotX = pivot.X.Floor(), pivotY = pivot.Y.Floor(),
                    mirrored = draw.Mirrored, order = draw.Order
                };
            }
            throw new InvalidOperationException("Sprite draw was not in the precached sheet.");
        }

        internal static void VerifyMutedChannelFactory()
        {
            var host=new ReplayEngine();
            using var channel=host.CreateSoundChannel(1);
            Require(channel is XSharp.Engine.Sound.NAudioSoundChannel { Muted:true,OutputVolume:0 },"Parity factory output was not muted before startup");
            channel.Volume=1;channel.MasterVolume=1;channel.TransitionGain=1;channel.ConsoleMuted=false;
            Require(((XSharp.Engine.Sound.NAudioSoundChannel)channel).OutputVolume==0,"Logical volume restore overrode parity host mute");
        }
        public Keys Input{get;set;}
        protected override Keys ReadFrameInput(out bool nextFrame){nextFrame=true;return Input;}
    }
}
