using System.Dynamic;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

public sealed class ScriptedBossEngine : DX9Engine
{
    public static string SourceLevel { get; set; } = "";
    protected override void LoadInitialLevel() => LoadLevelPackage(SourceLevel);
    protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
        => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
    public Keys Input { get; set; }
    protected override Keys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
}

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject(); initializers.control = form;
        try
        {
            ScriptedBossEngine.SourceLevel = args.Length == 0
                ? Path.Combine(AppContext.BaseDirectory, "Assets", "Levels", "X1", "09.xlevel")
                : Path.GetFullPath(args[0]);
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            BaseEngine.Initialize<ScriptedBossEngine>(initializers, new IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Bosses.X1.X1BossesModule()
            });
            var engine = (ScriptedBossEngine)BaseEngine.Engine;
            Require(engine.ROMPath == null && engine.CurrentGame == OriginalGame.X1 && engine.CurrentStage == 9,
                "This probe requires the imported X1 Sigma Fortress I asset, without a ROM runtime.");
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            var boss = engine.Boss as Bosspider;
            Require(boss != null, "Sigma Fortress I did not load event 63 through the X1 boss module.");
            var door = engine.Entities.OfType<BossDoor>().Single(entity => entity.StartBossBattle);
            var roomLeft = boss!.Origin.X - boss.Origin.X % Consts.SCENE_SIZE;
            Console.WriteLine($"Room event origin {boss!.Origin}, door {door.Origin}, checkpoint {engine.CurrentCheckpoint.Point}.");
            // Skip the stage route, but enter through the real second-door trigger and its full lifecycle.
            engine.NoCameraConstraints = true;
            engine.Camera.NoConstraints = true;
            engine.Camera.SetOrigin(door.Origin + (-100, -16), false);
            engine.Player.Origin = door.Origin - (24, 0);
            engine.Player.StopMoving();
            engine.Input = Keys.RIGHT;
            bool appeared = false, filling = false, vulnerable = false, retreating = false, introChecked = false;
            int frameCount;
            for (frameCount = 0; frameCount < 1600; frameCount++)
            {
                engine.Player.Invincible = true;
                if (engine.BossBattle) engine.Input = Keys.NONE;
                BaseEngine.RunSingleFrame();
                if (engine.BossBattle && !introChecked)
                {
                    RequireMusic(engine, @"OST\X1\05 - Sigma Intro 1.mp3", 16.418, 8.226);
                    introChecked = true;
                }
                appeared |= boss.Alive && boss.Visible && boss.CurrentAnimation != null &&
                    boss.Hitbox.Right >= engine.Camera.Left && boss.Hitbox.Left <= engine.Camera.Right &&
                    boss.Hitbox.Bottom >= engine.Camera.Top && boss.Hitbox.Top <= engine.Camera.Bottom;
                filling |= boss.HealthFilling;
                vulnerable |= boss.State == BosspiderState.VULNERABLE;
                retreating |= boss.State == BosspiderState.RETREATING;
                if (boss.State is BosspiderState.DESCENDING or BosspiderState.TRAVERSING or BosspiderState.VULNERABLE)
                    Require(boss.Origin.X >= roomLeft + Bosspider.GetLaneX(0) - 6 && boss.Origin.X <= roomLeft + Bosspider.GetLaneX(3) + 6, "Boss route left the original arena lanes.");
                if (appeared && filling && vulnerable && retreating && boss.State == BosspiderState.WAITING) break;
            }
            Require(frameCount < 1600, $"Room failed: alive={boss.Alive}, state={boss.State}, health={boss.Health.ToString()}, door={door.State}, battle={engine.BossBattle}.");
            Require(boss.Health == boss.MaxHealth && boss.HealthHUD.Visible, "Boss health did not fill.");
            Require(!engine.Player.InputLocked, "Battle did not release player input.");
            Require(introChecked, "Boss introduction music was not observed.");
            RequireMusic(engine, @"OST\X1\06 - Sigma Boss Battle.mp3", 55.348, 0.023);

            using var snapshot = new MemoryStream();
            engine.Serialize(new BinaryWriter(snapshot));
            var expected = new List<(Vector Origin, Vector Velocity, BosspiderState State, int Image)>();
            for (int frame = 0; frame < 180; frame++)
            {
                engine.Player.Invincible = true;
                BaseEngine.RunSingleFrame();
                expected.Add((boss.Origin, boss.Velocity, boss.State, boss.CurrentAnimation.CurrentFrame));
            }
            snapshot.Position = 0;
            engine.Deserialize(new BinaryReader(snapshot));
            boss = (Bosspider)engine.Boss;
            for (int frame = 0; frame < expected.Count; frame++)
            {
                engine.Player.Invincible = true;
                BaseEngine.RunSingleFrame();
                Require(expected[frame] == (boss.Origin, boss.Velocity, boss.State, boss.CurrentAnimation.CurrentFrame), $"Boss replay diverged at frame {frame}.");
            }
            Console.WriteLine("PASS standalone asset room event, second-door entry, visible boss, health fill, battle music, descent/open/retreat cycle and 180-frame module save-state replay without ROMs.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static void Require(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }

    private static void RequireMusic(BaseEngine engine, string path, double stop, double loop)
    {
        var stream = engine.GetSoundChannelByName("OST").Stream;
        var source = stream.Source;
        Require(source?.RelativePath == path, $"Expected track {path}; got {source?.RelativePath}.");
        Require(stream.StopPoint == engine.WaveStreamUtil.TimeToBytePosition(source!.Stream, stop), "Unexpected music stop point.");
        Require(stream.LoopPoint == engine.WaveStreamUtil.TimeToBytePosition(source.Stream, loop), "Unexpected music loop point.");
    }
}
