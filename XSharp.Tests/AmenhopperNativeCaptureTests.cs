using XSharp.Engine;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperNativeCaptureTests
{
    private static Dictionary<string,int>[] Read(string part)
    {
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,$"Fixtures/Enemies/amenhopper-ground-{part}.csv"));
        var header=lines[0].Split(',');return lines.Skip(1).Where(s=>s.Length>0)
            .Select(s=>s.Split(',').Select((v,i)=>(header[i],int.Parse(v))).ToDictionary(x=>x.Item1,x=>x.Item2)).ToArray();
    }
    [Fact]
    public void GroundBodyMatchesEveryNativeUpdateUsingRecordedTerrainAndAllocatorContexts()
    {
        var rows=Read("actors");var first=rows[0];
        var contexts=Read("contexts").ToDictionary(r=>r["frame"]);
        var inputs=Read("terrain-inputs").ToDictionary(r=>r["frame"]);
        var results=Read("terrain-results").ToDictionary(r=>r["frame"]);
        var randoms=Read("random").GroupBy(r=>r["frame"]).ToDictionary(g=>g.Key,g=>g.ToArray());
        var allocations=Read("allocations").GroupBy(r=>r["frame"]).ToDictionary(g=>g.Key,g=>g.ToArray());
        var body=new AmenhopperMotion((FixedSingle.FromSubpixels(first["x"]),FixedSingle.FromSubpixels(first["y"])),
            (first["resourceFlags"]&64)!=0?Direction.RIGHT:Direction.LEFT);
        int terrainCalls=0,rngCalls=0,projectiles=0;
        foreach(var row in rows)
        {
            int frame=row["frame"];var context=contexts[frame];Assert.Equal(body.Mode,context["mode"]);
            var rng=new Queue<Dictionary<string,int>>(randoms.GetValueOrDefault(frame,[]));
            var shots=new Queue<Dictionary<string,int>>(allocations.GetValueOrDefault(frame,[]));
            body.Advance((ushort)context["playerX"],(byte)context["water"],q=>
            {
                terrainCalls++;var input=inputs[frame];var result=results[frame];
                Assert.Equal(input["x"],q.Moved.X.RawValue>>8);Assert.Equal(input["y"],q.Moved.Y.RawValue>>8);
                Assert.Equal(input["vx"],unchecked((ushort)q.Horizontal));Assert.Equal(input["upward"],unchecked((ushort)q.Upward));
                Assert.Equal(input["gravity"],q.Gravity);Assert.Equal(input["airborne"]!=0,q.Airborne);
                return new((FixedSingle.FromSubpixels(result["x"]),FixedSingle.FromSubpixels(result["y"])),
                    (byte)result["contact"],(byte)result["below"],result["airborne"]!=0);
            },_=>throw new InvalidOperationException("Ground fixture requested a water side probe."),()=>
            {
                rngCalls++;Assert.NotEmpty(rng);return (ushort)rng.Dequeue()["value"];
            },_=>throw new InvalidOperationException("Ground fixture emitted a water splash."),p=>
            {
                projectiles++;Assert.NotEmpty(shots);var shot=shots.Dequeue();Assert.Equal(2,shot["kind"]);
                Assert.Equal(shot["x"],p.X.Floor());Assert.Equal(shot["y"],p.Y.Floor());return shot["success"]!=0;
            });
            Assert.Empty(rng);Assert.Empty(shots);
            int[] want=[row["mode"],row["step"],row["x"],row["y"],row["vx"],row["upward"],row["gravity"],row["drag"],row["wait"],row["dropClock"],row["anchor"],row["jumped"],row["airborne"]!=0?1:0,row["anim"],row["remaining"],row["pose"]&127,row["flags"]];
            int[] actual=[body.Mode,body.Step,body.Origin.X.RawValue>>8,body.Origin.Y.RawValue>>8,unchecked((ushort)body.Horizontal),unchecked((ushort)body.Upward),body.Gravity,body.Drag,body.Wait,body.DropClock,body.AnchorX,body.JumpedFromLand?1:0,body.Airborne?1:0,body.Animation.ScriptAddress,body.Animation.Remaining,body.Animation.Frame,body.Animation.Flags];
            Assert.True(want.SequenceEqual(actual),$"Amenhopper frame{frame}: expected [{string.Join(',',want)}], actual [{string.Join(',',actual)}]");
        }
        Assert.Equal(1800,rows.Length);Assert.Equal(349,terrainCalls);Assert.Equal(9,rngCalls);Assert.Equal(6,projectiles);
    }
}
