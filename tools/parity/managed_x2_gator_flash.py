"""Measure the actual arguments to the X2 oil overlay on the pinned field build."""
from pathlib import Path
from tempfile import TemporaryDirectory

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes, SYMBOL_CHECK


REV="12d90e3ea87b48a14846a9298e24379a6834dbf2"
SOURCES=tuple("XSharp.Tests/"+s+".cs" for s in (
    "CommonEnemyIntegrationTests", "X2GatorOilTests", "StagePaletteRetentionTests", "LevelReaderTests"
))+tuple("XSharp/Engine/"+s+".cs" for s in ("BaseEngine", "X2GatorOil", "HighwayLighting",
    "Entities/Enemies/Bosses/Boss", "Entities/Enemies/Bosses/Boss.X2Defeat", "Graphics/X2DefeatPalette",
    "IO/JsonLevelLoader", "IO/LevelPackage", "AssetPrecache"))+(
    "XSharp.Bosses.X2/WheelGatorArena.cs","XSharp.Bosses.X2/WheelGator.cs",
    "XSharp.Bosses.X2/Controllers/WheelGatorControl.cs")
PROGRAM = r"""
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Bosses.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
""" + SYMBOL_CHECK + r"""
var fixture=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true)!;
var gfx=fixture.GetNestedType("StageGraphics",BindingFlags.NonPublic)!;
foreach(int number in new[]{12,8})
{
 var package=LevelPackage.Read(Console.ReadLine()!);
 if(package.Stage!=number) throw new InvalidDataException("Level");
 using var suite=(IDisposable)Activator.CreateInstance(fixture)!;
 var engine=(BaseEngine)fixture.GetField("engine",instance)!.GetValue(suite)!;
 using var graphics=(IDisposable)Activator.CreateInstance(gfx,instance,null,new object[]{engine},null)!;
 var mock=Mock.Get(engine);
 mock.Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
 engine.RegisterAssetAssembly(tests);
 fixture.GetMethod("LoadStageGraphics",instance)!.Invoke(suite,new object[]{package,package.DefaultResources});
 var room=(WheelGatorArena)fixture.GetMethod("PrepareGatorRoom",instance)!.Invoke(suite,null)!;
 var boss=engine.Boss;
 void Call(string name)=>typeof(BaseEngine).GetMethod(name,instance)!.Invoke(engine,null);
 void Set(string field,object value)=>typeof(Boss).GetProperty(field,instance)!.SetValue(boss,value);
 Set("Exploding",true);
 Call("PrepareHighwayLighting");
 string Print(Palette pal){
   return String.Join(" ", Enumerable.Range(1,3).Select(i=>{
     uint c=unchecked((uint)pal.GetColor(i).ToRgba());
     return (c>>3 & 31) | ((c>>11 & 31)<<5) | ((c>>19 & 31)<<10);
   }));
 }
 for(int count=0;count<=520;count++){
  Set("ExplodingFrameCounter",count+1);
  Call("BeginHighwayLighting");
  mock.Invocations.Clear();
  room.RenderSceneOverlay(engine);
  var call=mock.Invocations.Single(c=>c.Method.Name=="RenderSprite");
  var pal=(Palette)call.Arguments[1];
  var saved=engine.ForegroundPalette;
  mock.Invocations.Clear();
  Palette substituted;
  try
  {
    engine.ForegroundPalette=engine.RenderForegroundPalette;
    room.RenderSceneOverlay(engine);
    var control=mock.Invocations.Single(c=>c.Method.Name=="RenderSprite");
    substituted=(Palette)control.Arguments[1];
    for(int i=0;i<call.Arguments.Count;i++)
     if(i!=1 && !Equals(call.Arguments[i],control.Arguments[i]))
      throw new InvalidDataException($"Changed argument {i}");
  }
  finally { engine.ForegroundPalette=saved; }
  Console.WriteLine($"{number} {count} {Print(engine.ForegroundPalette)} {Print(engine.RenderForegroundPalette)} {Print(pal)} {Print(substituted)} {ReferenceEquals(pal,engine.ForegroundPalette)} {ReferenceEquals(substituted,engine.RenderForegroundPalette)}");
 }
}
"""


def run(folder):
    """Use the exact two published packages even on older research branches."""
    folder = Path(folder).resolve()
    lines = list(documents(folder, SOURCES, revision=REV))
    with TemporaryDirectory() as temp:
        for stage in (12, 8):
            path = Path(temp)/f"{stage:02}.xlevel"
            path.write_bytes(source_bytes("XSharp.LevelSandbox/Assets/Levels/X2/"+path.name, revision=REV))
            lines.append(str(path))
        return run_control(folder, PROGRAM, lines, x2_bosses=True, moq=True)
