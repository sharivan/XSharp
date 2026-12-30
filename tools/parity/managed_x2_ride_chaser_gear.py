"""B79. Observe RideChaserDrive, actual staged cells and vehicle render calls."""
from hashlib import sha256
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, source_bytes, documents

REVISION = "b278f85d130287be3f85d863e2b8356148211937"
PATHS = (
    "XSharp.Tests/X2RideChaserMotionTests.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.Tests/StagePaletteRetentionTests.cs",
    "XSharp.Tests/PackagedStage.cs",
    "XSharp.Objects.X2/RideChaser.cs",
    "XSharp.Objects.X2/RideChaserVisuals.cs",
    "XSharp.Objects.X2/RideChaserRequest.cs",
    "XSharp.Objects.X2/RideChaserDrive.cs",
    "XSharp.Objects.X2/RideChaserAttack.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/Graphics/SpriteSheet.cs",
    "XSharp/Engine/PlayerArmor.cs",
    "XSharp/Engine/Games/GameManager.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp.LevelEditing/ProjectPng.Decode.cs",
)

def records(build):
    yield from documents(build, PATHS, revision=REVISION)
    for file in ("XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel",
                 "XSharp/Assets/Sprites/Vehicles/X2/Cheval Ride Chaser.png",
                 "XSharp/Assets/Sprites/Vehicles/X2/ride-chaser.png"):
        yield sha256(source_bytes(file, revision=REVISION)).hexdigest().upper()

PROGRAM = r"""
#nullable disable
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Moq;
using Moq.Protected;
""" + SYMBOL_CHECK + r"""
System.Globalization.CultureInfo.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
var objects=Assembly.Load("XSharp.Objects.X2");
var art=objects.GetType("XSharp.Objects.X2.RideChaserVisuals",true);
var suite=tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
var factory=suite.GetMethod("ChaserArena",instance);
var step=suite.GetMethod("VisitChaser",instance);
var imported=tests.GetType("XSharp.Tests.LevelReaderTests").GetMethod("ImportedResourceLevels",hidden|BindingFlags.Public);
var levels=(IEnumerable<object[]>)imported.Invoke(null,null);
var path=levels.Select(row=>(string)row[0]).Single(p=>p.EndsWith(Path.Combine("X2","07.xlevel")));
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))!=Console.ReadLine())
    throw new InvalidDataException("Stage 07 differs");
var hashes=new HashSet<string>();
foreach(var name in new[]{"Cheval","RideChaser"})
{
    using var stream=objects.GetManifestResourceStream("XSharp.Objects.X2.Assets.Objects."+name+".png");
    var hash=Convert.ToHexString(SHA256.HashData(stream));
    if(hash!=Console.ReadLine() || !hashes.Add(hash)) throw new InvalidDataException("Different object sheet");
}
var graphicsType=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests").GetNestedType("StageGraphics", BindingFlags.NonPublic);
var backend=tests.GetType("XSharp.Tests.PackagedStage").GetNestedType("Sheet",BindingFlags.NonPublic);
var decode=Assembly.Load("XSharp.LevelEditing").GetType("XSharp.LevelEditing.ProjectPng").GetMethod("Decode");
var speed=objects.GetType("XSharp.Objects.X2.RideChaserDrive",true).GetMethod("CrestSpeed");
foreach(int grade in Enumerable.Range(0,4))
    foreach(int vx in new[]{0,1,256,456,512,864,896,960,1024,1152,1184,1536,-896,-960,-1536})
        Console.WriteLine($"CREST {grade} {vx} {speed.Invoke(null,[grade,vx])}");
var cases = new (int mode,int bits,int entry,int stop)[]{
    (0,0,15,154), (0,15,15,154), (0,1,15,154), (0,2,15,154), (0,4,15,154), (0,8,15,154),
    (1,15,15,76), (2,15,15,25), (3,15,68,8)};
foreach(var (mode,bits,entry,stop) in cases)
{
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    using var graphics=(IDisposable)Activator.CreateInstance(graphicsType,instance,null,[engine],null);
    var actors=factory.Invoke(fixture,[entry]);
    var player=(Player)actors.GetType().GetField("Item1").GetValue(actors);
    var vehicle=(Sprite)actors.GetType().GetField("Item2").GetValue(actors);
    var mock=Mock.Get(engine);
    engine.DrawScale=1;
    engine.StageSize=(256,224);
    var manager=new DemoGameManager("armor",new LevelDefinition("chaser",()=>new MemoryStream()));
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager)).SetValue(engine,manager);
    var part=new ArmorPartEquipment(OriginalGame.X2);
    engine.EquipArmor(new ArmorLoadout{Helmet=(bits&1)!=0?part:null,Arms=(bits&2)!=0?part:null,
        Body=(bits&4)!=0?part:null,Legs=(bits&8)!=0?part:null});
    mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet",ItExpr.IsAny<bool>(),ItExpr.IsAny<bool>())
        .Returns((bool dispose,bool precache) =>
        {
            var sheet=(SpriteSheet)Activator.CreateInstance(backend,instance,null,[dispose,precache],null);
            backend.GetProperty("KeepFrames",instance).SetValue(sheet,true);
            return sheet;
        });
    var observed=new HashSet<string>();
    mock.Setup(e=>e.CreateImageTextureFromStream(It.IsAny<Stream>(), It.IsAny<bool>()))
        .Returns((Stream stream,bool unused) =>
        {
            using var copy=new MemoryStream();
            stream.CopyTo(copy);
            var data=copy.ToArray();
            var digest=Convert.ToHexString(SHA256.HashData(data));
            if(!hashes.Contains(digest) || !observed.Add(digest))
                throw new InvalidDataException("Unexpected decode");
            var (width,height,pixels)=((int,int,uint[]))decode.Invoke(null,[data,16777216]);
            var texture=engine.CreateEmptyTexture(width,height,Format.A8R8G8B8);
            var bytes=(byte[])texture.GetType().GetProperty("Bytes",instance).GetValue(texture);
            var pitch=(int)texture.GetType().GetProperty("Pitch",instance).GetValue(texture);
            for(int y=0;y<height;y++) Buffer.BlockCopy(pixels,y*4*width,bytes,y*pitch,4*width);
            return texture;
        });
    foreach(var name in new[]{"spriteSheetsByName","precachedPalettesByName"})
    {
        var lookup=(Dictionary<string,int>)typeof(BaseEngine).GetField(name,instance).GetValue(engine);
        if(!lookup.Remove("X2 Cheval")) throw new InvalidDataException("Missing test fixture");
    }
    art.GetMethod("Precache",hidden).Invoke(null,[engine]);
    if(observed.Count!=2) throw new InvalidDataException("Missing object sheet");
    vehicle.SpriteSheet=engine.GetSpriteSheetByName("X2 Cheval");
    var group=vehicle.SpriteSheet.GetFrameSequence("Original");
    typeof(Animation).GetProperty("Sequence",instance).SetValue(vehicle.CurrentAnimation,group);
    typeof(Sprite).GetProperty("PaletteName",instance).SetValue(vehicle,"X2 Cheval");
    var cells=Enumerable.Range(0,group.Count).ToDictionary(id=>group[id].Texture);
    for(int i=0;i<group.Count;i++)
    {
        var texture=group[i].Texture;
        var data=(byte[])texture.GetType().GetProperty("Bytes",instance).GetValue(texture);
        int pitch=(int)texture.GetType().GetProperty("Pitch",instance).GetValue(texture);
        int w=texture.Width,h=texture.Height;
        if(texture.Format!=Format.L8 || pitch<w)
            throw new InvalidDataException("Expected padded indexed cells");
        var samples=new byte[w*h];
        for(int y=0;y<h;y++) Buffer.BlockCopy(data,y*pitch,samples,y*w,w);
        var opacity=Array.ConvertAll(samples, sample=>(byte)(sample==0?0:1));
        int sx=0,sy=0;
        for (int j=0; j<opacity.Length; j++) if(opacity[j]!=0){sx+=j%w;sy+=j/w;}
        Console.WriteLine($"CELL {mode} {bits} {i} {w} {h} {samples.Count(v=>v!=0)} {Convert.ToHexString(SHA256.HashData(samples))} {Convert.ToHexString(SHA256.HashData(opacity))} {sx} {sy}");
    }
    int Value(string name)=>(int)vehicle.GetType().GetField(name,instance).GetValue(vehicle);
    if (mode==0 && bits==15)
    {
        // Probe the native T59 entry coordinates separately, against the same level.
        var read=vehicle.GetType().GetMethod("Terrain",instance);
        CollisionData Terrain(Vector p)=>(CollisionData)read.Invoke(vehicle,[p]);
        foreach (Vector xy in new Vector[]{(994,5570),(982,5570),(982,5554)})
            Console.WriteLine($"MAP {xy.X.Floor()} {xy.Y.Floor()} {(int)Terrain(xy)}");
        var solve=objects.GetType("XSharp.Objects.X2.RideChaserDrive",true).GetMethod("ResolveTerrain");
        Func<Vector,CollisionData> observe = point =>
        {
            var material=Terrain(point);
            Console.WriteLine($"READ {point.X.Floor()} {point.Y.Floor()} {(int)material}");
            return material;
        };
        Vector now=(994,5554), before=(989,5554);
        object[] args2=[now,before,0,false,observe,false,false,false,0];
        var result=(Vector)solve.Invoke(null,args2);
        Console.WriteLine($"FLOOR {result.X.Floor()} {result.Y.Floor()} {((bool)args2[6]?1:0)} {args2[8]}");
    }
    for(int t=0;t<stop;t++)
    {
        if(t>0) engine.Camera.SetOrigin(vehicle.PixelOrigin,false);
        Keys held=mode switch
        {
            0 when t>=2=>Keys.RIGHT,
            1 when t>=20=>Keys.LEFT,
            2 when t==22=>Keys.UP,
            _=>Keys.NONE
        };
        step.Invoke(fixture,[vehicle,player,t,held,mode==2&&t==22?Keys.JUMP:Keys.NONE]);
        mock.Invocations.Clear();
        vehicle.Render(null);
        var draws=mock.Invocations.Where(r=>r.Method.Name=="RenderSprite").ToArray();
        var idx=vehicle.CurrentAnimation.CurrentFrame;
        var draw=draws.SingleOrDefault();
        int submitted=draw==null?-1:cells[(ITexture)draw.Arguments[0]];
        int x=0,y=0,flip=0;
        if(draw!=null)
        {
            var box=(Box)draw.Arguments[3];
            var matrix=(XSharp.Math.Geometry.Matrix)draw.Arguments[4];
            x=box.Left.Floor()-vehicle.Origin.X.Floor();
            y=box.Top.Floor()-vehicle.Origin.Y.Floor();
            flip=(int)matrix.M11;
        }
        Console.WriteLine($"STATE {mode} {bits} {t} {(int)engine.PlayerArmorParts} {(player.Visible?1:0)} {(vehicle.Visible?1:0)} {(player.MountedVehicle==vehicle?1:0)} {(int)player.Direction} {(int)vehicle.Direction} {vehicle.Origin.X.RawValue>>8} {vehicle.Origin.Y.RawValue>>8} {idx} {submitted} {x} {y} {flip} {Value("grade")} {Value("previousGrade")} {Value("horizontal")} {Value("upward")} {player.Origin.X.RawValue>>8} {player.Origin.Y.RawValue>>8}");
    }
}
"""


def commands(build):
    return run_control(build, PROGRAM, records(build), moq=True)
