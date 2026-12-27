using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;

/// <summary>Coverage inventory only: an original object with no draw request still needs a semantic audit.</summary>
internal sealed class X2UnmappedObjectAudit
{
    public sealed class Entry
    {
        public int Observations { get; set; }
        public int DrawRequests { get; set; }
        public int FirstFrame { get; init; }
        public int LastFrame { get; set; }
        public int? FirstDrawFrame { get; set; }
        public SortedSet<string> Addresses { get; }=[];
        public SortedSet<string> SmallObjectSpriteSheets { get; }=[];
    }
    public Dictionary<string,Entry> Types { get; }=[];
    public string Scope => "Original non-player pool/dispatch types without an active class-specific audit. Draw request means bit 80 of native slot 0E; absence of drawing does not prove that a controller is irrelevant. Existing audits cover selected fields, not entire raw slots or pixels.";

    public void Observe(int frame,X2SceneObservation scene)
    {
        foreach(var actor in scene.Objects)
        {
            if(actor.Address==X2SceneMemory.PlayerAddress || HasClassAudit(actor)) continue;
            string key=$"{actor.Pool:X4}/{actor.DispatchId:X2}";
            if(!Types.TryGetValue(key,out var entry)) Types.Add(key,entry=new() {FirstFrame=frame});
            entry.Observations++;entry.LastFrame=frame;entry.Addresses.Add(actor.Address.ToString("X4"));
            var slot = Convert.FromHexString(actor.RawHex);
            if (actor.Pool == 0x1818)
                entry.SmallObjectSpriteSheets.Add(slot[22].ToString("X2"));
            if((slot[14]&128)!=0)
            {
                entry.DrawRequests++;entry.FirstDrawFrame??=frame;
            }
        }
    }

    private static bool HasClassAudit(X2ObjectObservation actor) => actor.Pool switch
    {
        0x0D18 => actor.DispatchId is 9 or 0x5B,
        0x10D8 => actor.DispatchId is 0 or 1 or 3 or 6,
        0x1318 => actor.DispatchId==0x29,
        0x1818 when actor.DispatchId == 0x10 => NativeWallSlideDust.SupportsOriginalSlot(Convert.FromHexString(actor.RawHex)),
        0x1818 => actor.DispatchId is 0x2B or 0x37 or 0x31 or 0x0B or 2 or 9,
        _ => false
    };
}
