"""B169. Device-free shell frames and released exhaust actors with local symbols."""
from hashlib import sha256

from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes


REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
PATHS = (
    "XSharp.Bosses.X2/CrystalSnail.cs",
    "XSharp.Bosses.X2/CrystalSnailShot.cs",
    "XSharp.Bosses.X2/CrystalSnailAtlas.cs",
    "XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs",
    "XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs",
    "XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs",
    "XSharp.Bosses.X2/Controllers/CrystalSnailAnimation.cs",
    "XSharp.Tests/X2CrystalSnailTerrainTests.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Tests/PackagedStage.cs",
    "XSharp.Tests/StagePaletteRetentionTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.LevelEditing/ProjectPng.Decode.cs",
    "XSharp/Engine/Graphics/SpriteSheet.cs",
    "XSharp/Engine/Graphics/Palette.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
)
LEVEL = "XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel"


def records(build):
    yield from documents(build, PATHS, revision=REVISION)
    sheet = source_bytes("XSharp/Assets/Sprites/Enemies/Bosses/X2/Crystal Snail.png", revision=REVISION)
    yield sha256(sheet).hexdigest().upper()
    if (ROOT/LEVEL).read_bytes() != source_bytes(LEVEL, revision=REVISION):
        raise ValueError("Unexpected Stage 06 package")
    yield str(ROOT/"XSharp.Tests"/"X2CrystalSnailTerrainTests.cs")
    yield str(ROOT/LEVEL)


def observations(build):
    return run_control(build, PROGRAM, records(build), x2_bosses=True, x2_gameplay=True, moq=True)


PROGRAM = r"""
#nullable disable
using XSharp.Bosses.X2;
using Moq;
using Moq.Protected;
using XSharp.Graphics;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Collision;
using System.Security.Cryptography;
using static XSharp.Bosses.X2.CrystalSnailControl;
using Result = XSharp.Bosses.X2.CrystalSnailTerrain.Result;
using XSharp.Engine.IO;
""" + SYMBOL_CHECK + r"""
System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
var assembly = typeof(CrystalSnailAtlas).Assembly;
using var png = assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.CrystalSnail.png");
if (Convert.ToHexString(SHA256.HashData(png)) != Console.ReadLine())
    throw new InvalidDataException("Unexpected Crystal Snail sheet");
using var bank = assembly.GetManifestResourceStream("Objects/X2/CrystalSnailShell.bin");
if (Convert.ToHexString(SHA256.HashData(bank)) != "02F3986B0D9279EAA382C58CBECA1F7071B532B893BC21ACEBE1963B7523D50D")
    throw new InvalidDataException("Unexpected Crystal Snail pages");
var load = tests.GetType("XSharp.Tests.X2CrystalSnailTerrainTests").GetMethod("Arena", hidden);
var arena = (Func<int,int,CollisionData>) load.Invoke(null, [false, Console.ReadLine()]);
var level = LevelPackage.Read(Console.ReadLine());
Console.WriteLine($"ROOM {(int)arena(5584,703)} {(int)arena(5584,704)}");
foreach (int mode in new[] {0,1,2})
{
    bool right = mode == 2;
    var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    suite.GetMethod("PrepareEventSpawning", instance).Invoke(fixture, null);
    typeof(BaseEngine).GetField("customLevel", instance).SetValue(engine, new JsonLevelLoader(level));
    if (engine.CurrentGame != XSharp.Engine.Content.OriginalGame.X2)
        throw new InvalidDataException("Expected X2");
    engine.UseOriginalObjectSlots = true;
    engine.StageSize = (256, 224);
    engine.Camera.SetOrigin((5504,640),false);
    var actions = (Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",instance).GetValue(engine);
    foreach (var type in new[]{typeof(CrystalSnail), typeof(CrystalSnailShot), typeof(XSharp.Engine.Entities.Enemies.Bosses.BossHealthHUD), typeof(SnesObjectPoolController)})
        actions[type.AssemblyQualifiedName] = new PrecacheAction(type) {Called = true};
    var graphicsType = suite.GetNestedType("StageGraphics",BindingFlags.NonPublic);
    using var graphics = (IDisposable) Activator.CreateInstance(graphicsType,instance,null,[engine],null);
    var backend = tests.GetType("XSharp.Tests.PackagedStage").GetNestedType("Sheet",BindingFlags.NonPublic);
    var mock = Mock.Get(engine);
    var decode = Assembly.Load("XSharp.LevelEditing").GetType("XSharp.LevelEditing.ProjectPng").GetMethod("Decode");
    mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet",ItExpr.IsAny<bool>(),ItExpr.IsAny<bool>())
        .Returns((bool dispose,bool precache) =>
        {
            var result=(SpriteSheet)Activator.CreateInstance(backend,instance,null,[dispose,precache],null);
            backend.GetProperty("KeepFrames",instance).SetValue(result,true);
            return result;
        });
    mock.Setup(h=>h.CreateImageTextureFromStream(It.IsAny<Stream>(),It.IsAny<bool>()))
        .Returns((Stream stream, bool unused) =>
        {
            using var raw=new MemoryStream();
            stream.CopyTo(raw);
            var (width,height,words)=((int,int,uint[]))decode.Invoke(null,[raw.ToArray(),16777216]);
            var texture=engine.CreateEmptyTexture(width,height,Format.A8R8G8B8);
            var bytes=(byte[])texture.GetType().GetProperty("Bytes").GetValue(texture);
            var rect=texture.LockRectangle();
            try
            {
                for(int y=0;y<height;y++) Buffer.BlockCopy(words,y*4*width,bytes,y*rect.Pitch,4*width);
            }
            finally{texture.UnlockRectangle();}
            return texture;
        });
    bool banked = mode != 0;
    mock.Setup(h=>h.CreateAtlasSource(It.IsAny<int>(),It.IsAny<int>()))
        .Returns((int w, int h) => banked ? engine.CreateEmptyTexture(w,h,Format.A8R8G8B8) : null);
    typeof(CrystalSnailAtlas).GetMethod("Precache",hidden).Invoke(null,[engine]);
    var sheet = ((List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", instance).GetValue(engine)).Last();
    var sequence = sheet.GetFrameSequence("Body");
    Console.WriteLine($"FRAMES {sequence.Count}");
    foreach (int id in new[] {42,43,46,47,48,49,50,51})
    {
        var frame = sequence[id];
        var box=frame.SourceBox;
        var texture = frame.Texture;
        var rect=texture.LockRectangle();
        int w=texture.Width, h=texture.Height;
        int ox=(box.Origin.X-box.Left).Floor(),oy=(box.Origin.Y-box.Top).Floor();
        var samples=new List<(int x,int y)>();
        var mask=new byte[w*h];
        try
        {
            for(int y=0;y<h;y++)
            for(int x=0;x<w;x++)
                if (System.Runtime.InteropServices.Marshal.ReadByte(rect.DataPointer+y*rect.Pitch+x)!=0)
                {
                    mask[y*w+x]=1;
                    samples.Add((x-ox,y-oy));
                }
        }
        finally{texture.UnlockRectangle();}
        Console.WriteLine($"CUT {(banked?1:0)} {id} {w} {h} {ox} {oy} {samples.Count} {samples.Min(p=>p.x)} {samples.Min(p=>p.y)} {samples.Max(p=>p.x)} {samples.Max(p=>p.y)} {Convert.ToHexString(SHA256.HashData(mask))}");
    }
    if (!banked) continue;
    var boss = engine.Entities.Create<CrystalSnail>().Target;
    boss.Origin = (5584,512);
    boss.Alive = true;
    var body = boss.Control;
    var handle = typeof(CrystalSnailShot).GetMethod("Handle",hidden);
    var step = typeof(CrystalSnailShot).GetMethod("AdvanceEffect",instance);
    var slot = typeof(CrystalSnailShot).GetField("slot",instance);
    var begin = suite.GetMethod("FinishSpawn",instance);
    var leave = suite.GetMethod("FinishRemoval",instance);
    int Key(CrystalSnailShot s) => ((SnesObjectSlot)slot.GetValue(s)).Address;

    var sync = typeof(CrystalSnail).GetMethod("SyncBody",instance);
    var textures = Enumerable.Range(0,sequence.Count).ToDictionary(id => sequence[id].Texture);
    engine.DrawScale = 1;
    boss.CreateResources();
    Console.WriteLine($"CAMERA {engine.Camera.Left.Floor()} {engine.Camera.Top.Floor()}");
    void Draw(Sprite sprite, int run, int tick, int key)
    {
        mock.Invocations.Clear();
        sprite.Render(null);
        foreach(var call in mock.Invocations.Where(item=>item.Method.Name=="RenderSprite"))
        {
            var frame = textures[(ITexture)call.Arguments[0]];
            var bounds = (Box)call.Arguments[3];
            var m = (XSharp.Math.Geometry.Matrix)call.Arguments[4];
            Console.WriteLine($"DRAW {run} {tick} {key} {frame} {bounds.Left.Floor()} {bounds.Top.Floor()} {bounds.Width.Floor()} {bounds.Height.Floor()} {m.M11} {m.M22} {m.M41} {m.M42}");
        }
    }

    var result = default(Result);
    var playerX = (ushort) (right ? 5608 : 5400);
    void Tick(int t, int run)
    {
        var before = body.State;
        var previous = body.Position;
        var input = new Input(playerX, 687, (byte)t, Grounded: result.Grounded, Wall: result.Wall,
            Ceiling: result.Ceiling, ForceRush: run > 0 && t < 2, CameraX: 5376, CameraY: 512);
        var output = body.Advance(input, () => 31);
        var moved = body.Position;
        if ((output.Requests & Request.SweepTerrain) != 0)
        {
            result = CrystalSnailTerrain.Resolve(body, previous, arena, result.Flight, before);
            body.ApplyTerrain(result.Corrected);
        }
        if (body.Animation>=0 && (run > 0 || !right))
        {
            sync.Invoke(boss,null);
            Draw(boss,run,t,0xD18);
        }
        if (run > 0)
        {
            handle.Invoke(null,[boss,output]);
            foreach (var shot in engine.Entities.OfType<CrystalSnailShot>().OrderBy(Key).ToArray())
            {
                int at = Key(shot);
                if (shot.Spawning) begin.Invoke(fixture,[shot]);
                else step.Invoke(shot,null);
                if (shot.MarkedToRemove)
                {
                    Console.WriteLine($"KILL {run} {t} {at}");
                    leave.Invoke(fixture,[shot]);
                    continue;
                }
                Draw(shot,run,t,at);
                Console.WriteLine($"SHOT {run} {t} {at} {shot.Origin.X.RawValue>>8} {shot.Origin.Y.RawValue>>8} {shot.Velocity.X.RawValue>>8} {shot.Velocity.Y.RawValue>>8} {shot.CurrentAnimation?.CurrentFrame} {(shot.Visible?1:0)} {(int)shot.Direction}");
            }
        }

        var pos = body.Position;
        int pose = body.Animation < 0 ? -1 : body.DisplayPose;
        if (run > 0 || !right)
            Console.WriteLine($"ROW {run} {t} {moved.X} {moved.Y} {pos.X} {pos.Y} {pose} {body.PublishedAngle} {body.Angle} {(int)output.Requests} {(body.Right?1:0)} {pos.Horizontal} {pos.Upward} {body.State} {body.Step} {CrystalSnailContact.CollisionBox(body).Height.Floor()/2}");
    }
    for (int t=0; t<692; t++) Tick(t, 0);
    if (body.State != Phase.Idle) throw new InvalidDataException("Unexpected phase");
    typeof(CrystalSnailControl).GetProperty("Right", instance).SetValue(body, right);
    body.ApplyTerrain(body.Position with {X=(right?5424:5584)<<8});
    for (int t=0; t<293; t++) Tick(t, right?2:1);
}
"""
