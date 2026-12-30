"""B160. Optional X2 pose and READY command observer for a pinned test build."""

from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, source_bytes, documents
from annotated_routines import ROOT

REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
PATHS = (
    'XSharp.Tests/CommonEnemyIntegrationTests.cs',
    'XSharp.Tests/NativeEventActivationTests.cs',
    'XSharp.Tests/StagePaletteRetentionTests.cs',
    'XSharp.Tests/LevelReaderTests.cs',
    'XSharp.Tests/PackagedStage.cs',
    'XSharp.Tests/LadderGapPhysicsTests.cs',
    'XSharp.Tests/X2IntroBikeTests.cs',
    'XSharp.Tests/X2EncounterTerrain.cs',
    'XSharp.Tests/X2EncounterPlayer.cs',
    'XSharp.Tests/X2ViolenEncounterTests.cs',
    'XSharp.Tests/X2RoomGraphicsTests.cs',
    'XSharp.Enemies.X2/X2IntroScene.cs',
    'XSharp.Enemies.X2/X2IntroControl.cs',
    'XSharp.Enemies.X2/X2IntroRoad.cs',
    'XSharp.Enemies.X2/X2IntroBikeSignal.cs',
    'XSharp.Enemies.X2/X2IntroBike.cs',
    'XSharp/Engine/Entities/HUD/ReadyHUD.cs',
    'XSharp/Engine/Demos/StageReadySequence.cs',
    'XSharp/Engine/Entities/Player.cs',
    'XSharp/Engine/Entities/PlayerArmorGraphics.cs',
    'XSharp/Engine/Entities/PlayerControlSources.cs',
    'XSharp/Engine/Entities/IPlayerPoseEffect.cs',
    'XSharp/Engine/PlayerPoseEffects.cs',
    'XSharp/Engine/PlayerArmor.cs',
    'XSharp/Engine/Graphics/Animation.cs',
    'XSharp/Engine/Graphics/SpriteSheet.cs',
    'XSharp/Engine/Entities/Entity.cs',
    'XSharp/Engine/Entities/Sprite.cs',
    'XSharp/Engine/Entities/Camera.cs',
    'XSharp/Engine/BaseEngine.cs',
    'XSharp/Engine/NativeObjectBank.cs',
    'XSharp/Engine/NativeObjectArt.cs',
    'XSharp.LevelEditing/ProjectPng.Decode.cs',
)
BANKS = (
    "AAF7823EBE056074F56D9D14AC7FFDC9F2E9047992A320B1A43B7EE50FBBCAB2",
    "BA4312CDBA74B032A2B7863DD551A95579697460D3C2C115E8DE0EC94EF46187",
    "5E41151DFE6425562C21845FE223EA329B0B9BE8A102BE99EFA84F4FD87FC9E5",
    "5CE1A24BD69F488F18FEBE41B0D8B3A3930A58888FEBC251D4421DA5BB4B2339",
)
LEVEL = "XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel"
PROMPT = "XSharp/Assets/Sprites/HUD/Ready.png"

def records(build, banked):
    yield from documents(build,PATHS, revision=REVISION)
    yield str(ROOT/"XSharp.Tests"/"X2EncounterTerrain.cs")
    yield sha256(source_bytes(LEVEL, revision=REVISION)).hexdigest().upper()
    yield str(ROOT/PROMPT)
    yield sha256(source_bytes(PROMPT, revision=REVISION)).hexdigest().upper()
    yield str(int(banked))
    yield from BANKS


PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Enemies.X2;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Moq;
using Moq.Protected;
""" + SYMBOL_CHECK + r"""System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
var source = Console.ReadLine();
var expectedLevel = Console.ReadLine();
var level = Path.Combine(Path.GetDirectoryName(source), "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", "00.xlevel");
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(level))) != expectedLevel)
    throw new InvalidDataException("Stage 00 differs");
var png = File.ReadAllBytes(Console.ReadLine());
if (Convert.ToHexString(SHA256.HashData(png)) != Console.ReadLine())
    throw new InvalidDataException("Ready HUD source differs");
var enemy = typeof(X2IntroBike).Assembly;
var banked = Console.ReadLine()=="1";
foreach (string name in new[]{"IntroXRide","IntroXBike","IntroGreenBike","IntroFlyby"})
{
    var expected = Console.ReadLine();
    using var stream = enemy.GetManifestResourceStream($"Objects/X2/{name}.bin");
    if ((stream != null)!=banked || banked && Convert.ToHexString(SHA256.HashData(stream))!=expected)
        throw new InvalidDataException("Unexpected stage set "+name);
}
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
var graphicsType = suite.GetNestedType("StageGraphics", BindingFlags.NonPublic);
var fixtureIntro = suite.GetMethod("PrepareIntroRide",instance);
var countdown = typeof(ReadyHUD).GetField("remaining",instance);
var decode = Assembly.Load("XSharp.LevelEditing").GetType("XSharp.LevelEditing.ProjectPng").GetMethod("Decode");
var cases = new (ushort point,int mask)[]{(0,0),(0,15),(0,1),(0,2),(0,4),(0,8),(1,0),(2,0)};
foreach(var (point,mask) in cases.Take(banked?cases.Length:1))
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    using var graphics = (IDisposable)Activator.CreateInstance(graphicsType,instance,null,[engine],null);
    var mock = Mock.Get(engine);
    var actors = fixtureIntro.Invoke(fixture,[point]);
    var player = (Player)actors.GetType().GetField("Item1").GetValue(actors);
    var driver = actors.GetType().GetField("Item2").GetValue(actors);
    engine.StageSize=(256,224);
    engine.DrawScale=1;
    if(mask!=0)
    {
        var manager=new DemoGameManager("armor",new LevelDefinition("opening",()=>new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager)).SetValue(engine,manager);
        var part = new ArmorPartEquipment(OriginalGame.X2);
        engine.EquipArmor(new ArmorLoadout{Helmet=(mask&1)!=0?part:null,
            Arms=(mask&2)!=0?part:null,Body=(mask&4)!=0?part:null,Legs=(mask&8)!=0?part:null});
    }
    var advance = suite.GetMethod("AdvanceIntroClock",instance).CreateDelegate<Action>(fixture);
    if(point!=0)
    {
        // The host checkpoint path has a dummy animation from the fixture.
        // Use the same end notification as X2IntroBikeTests, never infer
        // the colors or timing of a checkpoint from this dummy animation.
        var standard=engine.ReadyHUD;
        if(standard.Arrival!=null || standard.Animating==false)
            throw new InvalidDataException("Unexpected scripted arrival");
        typeof(ReadyHUD).GetMethod("OnAnimationEnd",instance).Invoke(standard,[standard.CurrentAnimation]);
        engine.CompleteGameplaySpawns();
        var controller=(Entity)driver;
        for(int n=0;n<6;n++)
        {
            advance();
            controller.PreThink();
            controller.DoFrame();
            controller.PostThink();
            if(((IPlayerPoseEffect)driver).GetPlayerPose(player)!=null ||
               engine.Entities.OfType<X2IntroBike>().Any())
                throw new InvalidDataException("Unexpected rider at a checkpoint");
        }
        Console.WriteLine($"RETRY {point} {player.Origin.X.Floor()} {player.Origin.Y.Floor()} {engine.Camera.Left.Floor()} {engine.Camera.Top.Floor()} {(player.Alive?1:0)} {(player.PlayerSpawning?1:0)}");
        continue;
    }
    var after = suite.GetMethod("AdvanceIntroActors",instance).CreateDelegate<Action>(fixture);
    var step = player.GetType().GetMethod("Tick",instance).CreateDelegate<Action<Keys,bool>>(player);
    var drawPose = player.GetType().GetMethod("DrawPose",instance).CreateDelegate<Action>(player);
    var ready = engine.ReadyHUD;
    var lookup = (Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",instance).GetValue(engine);
    // PrepareIntroRide uses RoomObjectSheet, whose test doubles retain
    // dimensions. Rebind the four names to the packaged crop backend
    // before any rider or vehicle spawns, keeping the fixtures separate.
    var backend=tests.GetType("XSharp.Tests.PackagedStage").GetNestedType("Sheet",BindingFlags.NonPublic);
    mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet",ItExpr.IsAny<bool>(),ItExpr.IsAny<bool>())
        .Returns((bool dispose,bool precache) =>
        {
            var sheet=(SpriteSheet)Activator.CreateInstance(backend,instance,null,[dispose,precache],null);
            backend.GetProperty("KeepFrames",instance).SetValue(sheet,true);
            return sheet;
        });
    if(banked)
    {
        foreach(var key in new[]{X2IntroBike.RiderSheet, X2IntroBike.BikeSheet,
                                 X2IntroBike.PartnerSheet, "X2.IntroFlyby"})
            if(!lookup.Remove(key)) throw new InvalidDataException("Missing original fixture bank "+key);
        X2IntroBike.Precache();
    }
    lookup.Remove("Ready");
    mock.Setup(h=>h.CreateImageTextureFromStream(It.IsAny<Stream>(),It.IsAny<bool>()))
        .Returns((Stream stream, bool unused) =>
        {
            var (width,height,pixels)=((int,int,uint[]))decode.Invoke(null,[png,16777216]);
            var texture=engine.CreateEmptyTexture(width,height,Format.A8R8G8B8);
            var bytes=(byte[])texture.GetType().GetProperty("Bytes").GetValue(texture);
            var rect=texture.LockRectangle();
            try
            {
                for(int y=0;y<height;y++)
                    Buffer.BlockCopy(pixels,y*4*width,bytes,y*rect.Pitch,4*width);
            }
            finally{texture.UnlockRectangle();}
            return texture;
        });
    ReadyHUD.Precache();
    var ribbon=engine.GetSpriteSheetByName("Ready").GetFrameSequence("X1");
    var cells=Enumerable.Range(0,ribbon.Count).ToDictionary(n=>ribbon[n].Texture,n=>n+1);
    var handles=new Dictionary<ITexture,(int plane,int id)>();
    if(banked)
    {
        int plane=0;
        foreach(var sheet in new[]{X2IntroBike.RiderSheet,X2IntroBike.BikeSheet,X2IntroBike.PartnerSheet})
        {
            var group=engine.GetSpriteSheetByName(sheet).GetFrameSequence("Original");
            for(int id=0;id<group.Count;id++)
            {
                handles.Add(group[id].Texture,(plane,id));
                if(mask!=0) continue;
                var frame=group[id];
                var crop=frame.SourceBox;
                int ox=(crop.Origin.X-crop.Left).Floor(),oy=(crop.Origin.Y-crop.Top).Floor();
                var tex=frame.Texture;
                var bits=(byte[])tex.GetType().GetProperty("Bytes",instance).GetValue(tex);
                var pitch=(int)tex.GetType().GetProperty("Pitch",instance).GetValue(tex);
                if(tex.Format!=Format.L8) throw new InvalidDataException("Expected indexed texture");
                int w=tex.Width,h=tex.Height;
                var opacity=new byte[w*h];
                int count=0;
                for(int y=0;y<h;y++)
                    for(int x=0;x<w;x++)
                        if(bits[y*pitch+x]!=0)
                        {
                            count++;
                            opacity[y*w+x]=1;
                        }
                Console.WriteLine($"CUT {plane} {id} {w} {h} {ox} {oy} {count} {Convert.ToHexString(SHA256.HashData(opacity))}");
            }
            plane++;
        }
    }
    void Draw(Sprite actor,int t,int slot)
    {
        mock.Invocations.Clear();
        if(slot==0x9D8) drawPose();
        else actor.Render(null);
        foreach(var command in mock.Invocations)
        {
            if(command.Method.Name=="FillRectangle")
            {
                Console.WriteLine($"SPARK {mask} {t} {slot}");
                continue;
            }
            if(command.Method.Name!="RenderSprite") continue;
            var args0=command.Arguments;
            var texture=(ITexture)args0[0];
            var box=(Box)args0[3];
            var m=(XSharp.Math.Geometry.Matrix)args0[4];
            int x=box.Left.Floor()-engine.Camera.Left.Floor();
            int y=box.Top.Floor()-engine.Camera.Top.Floor();
            var expected=texture!=null && handles.TryGetValue(texture,out var mark) ? mark : (-1,-1);
            int cell=texture!=null && cells.TryGetValue(texture,out var index)?index:-1;
            Console.WriteLine($"DRAW {mask} {t} {slot} {cell} {expected.Item1} {expected.Item2} {x} {y} {box.Width.Floor()} {box.Height.Floor()} {m.M11} {m.M41} {m.M22} {m.M42}");
        }
    }
    engine.RNG.UpdateSeed(0x634B);
    for(int t=1;t<=164;t++)
    {
        advance();
        ready.PreThink();
        ready.DoFrame();
        ready.PostThink();
        after();
        int remaining=(int)countdown.GetValue(ready);
        Console.WriteLine($"READY {mask} {t} {remaining} {engine.Camera.Left.Floor()} {engine.Camera.Top.Floor()} {(ready.Visible?1:0)} {(player.Alive?1:0)}");
        Draw(ready,t,0x1CF8);
    }
    for(int t=0;t<(banked && (mask is 0 or 15)?692:3);t++)
    {
        advance();
        engine.RNG.NextValue();
        step(Keys.NONE,false);
        engine.Camera.PostThink();
        after();
        var released=(bool)driver.GetType().GetProperty("IntroBikeReleased",instance).GetValue(driver);
        var request=((IPlayerPoseEffect)driver).GetPlayerPose(player);
        Console.WriteLine($"PLAYER {mask} {t} {player.Origin.X.Floor()} {player.Origin.Y.Floor()} {engine.Camera.Left.Floor()} {engine.Camera.Top.Floor()} {(int)player.DefaultDirection} {(int)player.Direction} {(player.MirrorAnimationFromDirection?1:0)} {(player.CurrentAnimation.Mirrored?1:0)} {request?.Base??-1} {(request?.UseEquipment==true?1:0)} {(player.InputLocked?1:0)} {(player.Landed?1:0)} {(released?1:0)} {(int)engine.PlayerArmorParts}");
        if(request.HasValue)
        {
            if(banked) Draw(player,t,0x09D8);
            else
            {
                try{Draw(player,t,0x09D8);Console.WriteLine($"EMPTY {t} none");}
                catch(Exception ex){Console.WriteLine($"EMPTY {t} {ex.GetType().Name}");}
            }
        }
        foreach(var actor in engine.Entities.OfType<X2IntroBike>().Where(a=>a.Alive&&!a.MarkedToRemove))
        {
            if(actor.Role is not (X2IntroBike.Actor.Rider or X2IntroBike.Actor.Partner or X2IntroBike.Actor.Landing))continue;
            Console.WriteLine($"BIKE {mask} {t} {actor.Address} {actor.Role} {actor.Origin.X.Floor()} {actor.Origin.Y.Floor()} {actor.Pose} {(int)actor.DefaultDirection} {(int)actor.Direction} {(actor.Visible?1:0)} {actor.Timer}");
            Draw(actor,t,actor.Address);
        }
    }
}
"""


def commands(build, *, banked):
    """Compile only an external harness. Require matching source checksums and resources."""
    rows = run_control(build, PROGRAM, records(build, banked), x2_enemies=True, x2_gameplay=True, moq=True)
    for row in rows:
        if row:
            tag, *fields = row.split()
            yield tag, tuple(int(f) if f.lstrip("-").isdecimal() else f for f in fields)
