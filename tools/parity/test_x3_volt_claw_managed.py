"""B188. Exercise b278f85d claw motion and the compiled normal shot scanner.

The private b278f85d build omitted X3GravityWellLightTests.cs after CS0103.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_volt_upper import managed, PREAMBLE

EXTRA = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs",
    "XSharp.Tests/BusterProfileTests.cs",
    "XSharp.Tests/SlidameControlTests.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/NativeX3Buster.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Sprite.cs",
)

PROG = PREAMBLE.replace("using XSharp.Math.Fixed.Geometry;", """
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
""") + r"""
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
foreach(bool right in new[]{ false,true })
foreach(int sample in new[]{173,219,265})
{
    using var suite = (IDisposable)Activator.CreateInstance(fixture);
    var engine = (BaseEngine)fixture.GetField("engine",instance).GetValue(suite);
    object Call(string key, params object[] args) => fixture.GetMethod(key,instance).Invoke(suite,args);
    engine.PlayerProfile=PlayerProfile.X3;
    engine.PlayerBuster=BusterProfile.X3;
    Call("PrepareBusterSheet");
    Call("PrepareSlidameDestruction");
    Table<Dictionary<string,int>>("precachedSoundsByName")["Small Hit"]=0;
    var owner=(Player)Call("Target");
    owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
    NativeX3Buster pellet = engine.Entities.Create<NativeX3Buster>(new {
        PlayerOwner=owner, WeaponId=(byte)0, OverrideProfile=BusterProfile.X3, Origin=new Vector(128,100)
    });
    pellet.Spawn();
    Call("StartArmWeapon",pellet);
    for(int t=0;t<3 && pellet.Damage==0;t++) { pellet.PreThink(); pellet.DoFrame(); }
    T Table<T>(string name) => (T)fixture.GetMethod("Get",instance).MakeGenericMethod(typeof(T)).Invoke(suite,[name]);
    var type = Boss("VoltKurageilShot");
    Table<Dictionary<string,PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName] = new(type) {Called=true};
    // Only the frame count matters here. All frames are blank.
    var sheet=(SpriteSheet)Activator.CreateInstance(fixture.GetNestedType("MemorySheet",BindingFlags.NonPublic));
    var seq=sheet.AddFrameSquence("Original");
    for(int i=0;i<78;i++) seq.AddFrame(new Box(0,0,16,16), Box.EMPTY_BOX,1,true);
    var sheets=Table<List<SpriteSheet>>("spriteSheets");
    Table<Dictionary<string,int>>("spriteSheetsByName")["X3.VoltKurageil.Parts"]=sheets.Count;
    sheets.Add(sheet);
    // Supply only the lower attachment sequence metadata to the private reader.
    var scripts=new byte[0x3FAE56-0x3FAD3A];
    for(int i=0x3FADD9-0x3FAD3A;i<scripts.Length;i++) scripts[i]=(byte)Read(0x3FAD3A+i,true);
    Boss("VoltKurageil").GetField("scripts",hidden).SetValue(null,scripts);
    var target = (Enemy)engine.Entities.Create(type, new { Origin=pellet.Origin }).Target;
    type.GetField("rightPort",instance).SetValue(target,right);
    var claw = Get(target,"Control");
    var boss=Choose();
    var player=new Vector(right ? 320 : 192,328);
    for(int t=98;t<=304;t++)
    {
        var step=Step(boss,player);
        if((int)Get(step,"Shot")!=0)
        {
            var port=(Vector)control.GetMethod("Position",instance).Invoke(boss,[Get(boss,"Port")]);
            int bearing=(int)aim.Invoke(null,[port+(right ? 62 : -60, -16),player]);
            shot.GetMethod("Start",instance).Invoke(claw,[Get(step,"Shot"),right,port,0,bearing]);
            target.Spawn();target.CreateResources();target.NotifySpawn();target.PostSpawn();
            Console.WriteLine($"release {right} {t} {bearing} {Get(boss,"Frame")}");
        }
        // The contact visit is supplied independently from the native foreground run.
        if(t>=173) shot.GetMethod("Advance",instance).Invoke(claw,[player,(byte)t,(Func<Vector,bool>)(_=> t==218)]);
        if(t is 172 or 173 or 218 or 264 or 265 or 304)
        {
            var pos=(Vector)Get(claw,"Origin");
            Console.WriteLine($"pos {right} {t} {pos.X.RawValue/256} {pos.Y.RawValue/256} {Get(claw,"Timer")} {Get(claw,"Done")}");
        }
        if(t==sample)
        {
            // Force center overlap at the selected phase without changing the logical trajectory.
            target.Origin=pellet.Origin;
            Console.WriteLine($"pre {target.HitResponse} {target.Health.Floor()} {pellet.Damage.Floor()} {pellet.OriginalState.Routine} {pellet.CanHit(target)} {target.Hitbox.Width.Floor()}");
            var hit = typeof(Enemy).GetMethod("CheckFirstX3Weapon",instance).Invoke(target,null);
            Console.WriteLine($"post {hit} {target.Health.Floor()} {pellet.Damage.Floor()} {pellet.OriginalState.Routine} {target.Invincible}");
        }
    }
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_B2_BUILD"),
                     "Set XSHARP_TEST_ROM_X3 and XSHARP_TEST_B2_BUILD")
class CompiledClaw(unittest.TestCase):
    def test_both_sides_three_interception_phases(self):
        expected = []
        for right in (False,True):
            sign = -1 if right else 1
            for sample in (173,219,265):
                expected.append(f"release {right} 171 {19 if right else 13} 20")
                for t in (172,173,218,219,264,265,304):
                    if t != 219:
                        travel = min(t-172,max(264-t,0))
                        dock = max(0,t-264)
                        x = 256*(350 if right else 164)+sign*(614*travel+192*dock)
                        y = 256*292 + 818*travel-64*dock
                        timer = 304-t if t>=264 else 0
                        expected.append(f"pos {right} {t} {x} {y} {timer} {t==304}")
                    if t == sample:
                        expected += ["pre ACCEPT 6 3 2 True 20", "post True 3 0 8 False"]
        self.assertEqual(managed(PROG, EXTRA), expected)


if __name__ == "__main__":
    unittest.main()
