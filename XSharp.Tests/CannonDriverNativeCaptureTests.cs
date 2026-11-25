using XSharp.Engine;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverNativeCaptureTests
{
    [Fact]
    public void ActiveBodyMatchesEveryAcceptedNativeFrameWithRecordedAllocationAndCleanupContexts()
    {
        var actors=Read("actors");var rows=actors.Where(r=>r["id"]==12&&r["mode"]==2).ToArray();
        var first=rows[0];int slot=first["slot"];
        var allocations=Read("allocations").Where(r=>r["owner"]==slot).GroupBy(r=>r["frame"]).ToDictionary(g=>g.Key,g=>g.ToArray());
        var cleanup=Read("cleanup").Where(r=>r["owner"]==slot).GroupBy(r=>r["frame"]).ToDictionary(g=>g.Key,g=>g.ToArray());
        // Hit/death cues are retained in the capture but belong to the receiver/effect adapter,
        // not this body's active firing controller.
        var nativeCues=Read("cues").Where(r=>r["slot"]==slot&&r["id"]==12&&r["command"]==0x24).GroupBy(r=>r["frame"]).ToDictionary(g=>g.Key,g=>g.Select(r=>(byte)r["command"]).ToArray());
        var model=new CannonDriverBodyMotion((FixedSingle.FromSubpixels(first["x"]),FixedSingle.FromSubpixels(first["y"])),
            (first["facing"]&64)!=0?Direction.RIGHT:Direction.LEFT,(byte)first["subtype"]);
        int previous=first["tick"],shots=0;
        foreach(var row in rows)
        {
            int frame=row["frame"],delta=unchecked((byte)(row["tick"]-previous));Assert.InRange(delta,0,1);
            var expected=new Queue<Dictionary<string,int>>(allocations.GetValueOrDefault(frame,[]));var cues=new List<byte>();
            if(delta!=0)
            {
                foreach(var released in cleanup.GetValueOrDefault(frame,[]))model.ReleaseProjectile((byte)released["id"]);
                model.Advance(shot=>
                {
                    Assert.NotEmpty(expected);var allocation=expected.Dequeue();Assert.Equal(allocation["id"],shot.Id);
                    if(allocation["success"]!=0)shots++;return allocation["success"]!=0;
                },cues.Add);
            }
            Assert.Empty(expected);Assert.Equal(nativeCues.GetValueOrDefault(frame,[]),cues);
            int[] want=[row["x"],row["y"],row["f3d"],row["f3b"],row["f3c"],row["f37"],row["f38"],row["f35"],row["anim"],row["timer"],row["flags"],row["pose"]&127];
            int[] actual=[model.Origin.X.RawValue>>8,model.Origin.Y.RawValue>>8,model.HeavyStep,model.HeavyCount,model.HeavyTimer,
                model.LightCount,model.LightTimer,model.LightSelector,model.Animation.ScriptAddress,model.Animation.Remaining,model.Animation.Flags,model.Animation.Frame];
            Assert.True(want.SequenceEqual(actual),$"Native frame {frame}: expected [{string.Join(',',want)}], actual [{string.Join(',',actual)}]");
            previous=row["tick"];
        }
        Assert.Equal(917,rows.Length);Assert.Equal(23,shots);
    }

    private static Dictionary<string,int>[] Read(string name)
    {
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,"Fixtures/Enemies","cannon-driver-"+name+".csv"));
        var fields=lines[0].Split(',');
        return lines.Skip(1).Select(line=>line.Split(',').Select((value,i)=>(value,i)).Where(p=>fields[p.i]!="pool")
            .ToDictionary(p=>fields[p.i],p=>int.Parse(p.value))).ToArray();
    }
}
