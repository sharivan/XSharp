using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperProjectileCaptureTests
{
    private static Dictionary<string,int>[] Read(string part)
    {
        var lines=File.ReadAllLines(Path.Combine(AppContext.BaseDirectory,$"Fixtures/Enemies/amenhopper-{part}.csv"));
        var header=lines[0].Split(',');return lines.Skip(1).Where(s=>s.Length>0)
            .Select(s=>s.Split(',').Select((v,i)=>(header[i],int.Parse(v))).ToDictionary(x=>x.Item1,x=>x.Item2)).ToArray();
    }
    [Fact]
    public void EveryGroundProjectileUpdateMatchesNativeInitializationFuseReceiversAndRemoval()
    {
        var inputs=Read("projectile-inputs");
        var outputs=Read("projectiles").ToDictionary(r=>(r["life"],r["frame"]));
        var cleanup=Read("projectile-cleanup").ToDictionary(r=>(r["life"],r["frame"]));
        var terrainInputs=Read("projectile-terrain-inputs").ToDictionary(r=>(r["life"],r["frame"]));
        var terrainResults=Read("projectile-terrain-results").ToDictionary(r=>(r["life"],r["frame"]));
        var random=Read("projectile-random").ToDictionary(r=>(r["life"],r["frame"]));
        var services=Read("projectile-services").GroupBy(r=>(r["life"],r["frame"]))
            .ToDictionary(g=>g.Key,g=>g.ToArray());
        var cues=Read("projectile-cues").ToDictionary(r=>(r["life"],r["frame"]));
        int removals=0,draws=0,randoms=0,resolutions=0,lives=0;
        foreach(var life in inputs.GroupBy(r=>r["life"]))
        {
            var first=life.First();var shot=new AmenhopperProjectileMotion((FixedSingle.FromSubpixels(first["x"]),FixedSingle.FromSubpixels(first["y"])));lives++;
            foreach(var input in life)
            {
                var key=(input["life"],input["frame"]);Assert.Equal(input["mode"],shot.Mode);
                if(shot.Mode!=0)Compare(input,shot);
                var calls=new Queue<Dictionary<string,int>>(services.GetValueOrDefault(key,[]));
                bool Service(int kind)
                {
                    Assert.NotEmpty(calls);var row=calls.Dequeue();Assert.Equal(kind,row["kind"]);return row["value"]!=0;
                }
                shot.Advance(()=>{randoms++;return (ushort)random[key]["value"];},q=>
                {
                    resolutions++;var before=terrainInputs[key];var after=terrainResults[key];
                    Assert.Equal(before["x"],q.Moved.X.RawValue>>8);Assert.Equal(before["y"],q.Moved.Y.RawValue>>8);
                    Assert.Equal(before["upward"],unchecked((ushort)q.Upward));Assert.Equal(before["gravity"],q.Gravity);
                    Assert.Equal(before["airborne"]!=0,q.Airborne);
                    return new((FixedSingle.FromSubpixels(after["x"]),FixedSingle.FromSubpixels(after["y"])),
                        (byte)after["contact"],(byte)after["below"],after["airborne"]!=0);
                },()=>Service(1),()=>
                {
                    Assert.False(Service(2),"Fixture unexpectedly includes weapon damage; capture its actual drop-row return first.");return null;
                },_=>Assert.Fail("Ground fuse fixture requested a weapon drop."),()=>Service(3));
                Assert.Empty(calls);
                if(cleanup.TryGetValue(key,out var final))
                {
                    Compare(final,shot);Assert.True(shot.Finished);Assert.True(shot.RequestsExplosion);Assert.False(shot.RequestsDraw);
                    Assert.Equal(0x23,cues[key]["command"]);removals++;
                }
                else
                {
                    Compare(outputs[key],shot);Assert.False(shot.Finished);Assert.False(shot.RequestsExplosion);Assert.True(shot.RequestsDraw);draws++;
                }
            }
            Assert.True(shot.Finished);
        }
        Assert.Equal(6,lives);Assert.Equal(254,inputs.Length);Assert.Equal(6,randoms);Assert.Equal(6,resolutions);
        Assert.Equal(6,removals);Assert.Equal(248,draws);Assert.Equal(6,cues.Count);
    }
    private static void Compare(Dictionary<string,int> row,AmenhopperProjectileMotion shot)
    {
        int[] want=[row["mode"],row["x"],row["y"],row["upward"],row["gravity"],row["remaining"],row["anchor"],row["contact"],row["anim"],row["animRemaining"],row["pose"],row["flags"]];
        int[] actual=[shot.Mode,shot.Origin.X.RawValue>>8,shot.Origin.Y.RawValue>>8,unchecked((ushort)shot.Upward),shot.Gravity,shot.Remaining,shot.AnchorY,shot.Contact,shot.Animation.ScriptAddress,shot.Animation.Remaining,shot.Animation.Frame,shot.Animation.Flags];
        Assert.True(want.SequenceEqual(actual),$"Projectile life{row["life"]}/frame{row["frame"]}: expected [{string.Join(',',want)}], actual [{string.Join(',',actual)}]");
        Assert.Equal(1,row["hp"]);
    }
}
