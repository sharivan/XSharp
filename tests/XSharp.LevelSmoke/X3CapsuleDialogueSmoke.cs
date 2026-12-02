using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X3CapsuleDialogueSmoke
{
    private static bool continuation;
    private static readonly List<byte> messages = [];
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static X3CapsuleDialogueHUD? Hud(BaseEngine engine) => engine.Entities.OfType<X3CapsuleDialogueHUD>()
        .FirstOrDefault(h => h.Alive && !h.MarkedToRemove);
    private static void Requested(X3ArmorCapsuleHologramEffect effect, X3ArmorCapsuleHologramControl.Update step)
    {
        var engine = BaseEngine.Engine; var hud = Hud(engine);
        if (step.SetContinuation is { } flag) { continuation = flag; if (hud != null) hud.ContinuationPending = flag; }
        if (step.DialogueMessage is not { } message) return;
        messages.Add(message);
        if (hud == null)
        {
            hud = engine.Entities.Create<X3CapsuleDialogueHUD>(new { InitialMessageId = message,
                ContinuationPending = continuation, InputOverride = (Keys?)Keys.START }).Target;
            hud.Spawn();
        }
        else Require(hud.OpenMessage(message), "A consecutive dialogue could not reuse its prepared window.");
        effect.DialogueSource = hud;
    }
    internal static int Run(BaseEngine engine, string? capture)
    {
        void Mute() { for (int i=0;i<8;i++) if(engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted=true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip=engine.Player.InputLocked=engine.Player.Invincible=true;
        engine.Player.Origin=engine.Camera.Origin+new Vector(-40,40);
        int sheets=Cached("spriteSheets"), sounds=Cached("precachedSounds"), cases=0;
        var equipment=engine.PlayerArmorEquipment;
        bool restored=false, captured=false;
        var requests=new List<NativeSoundRequest>(); engine.NativeSoundRequested+=requests.Add;
        RunCase(2,ArmorCapsuleAdmission.Available,[0x0B]);
        RunCase(1,ArmorCapsuleAdmission.RequiresBasePart,[0x40,0x44,0x45]);
        Require(restored,"Dialogue did not exercise full engine restoration.");
        Require(capture==null || captured,"Dialogue did not capture a visible native text page.");
        Require(equipment==engine.PlayerArmorEquipment,"Dialogue presentation granted armor.");
        Require(Cached("spriteSheets")==sheets && Cached("precachedSounds")==sounds,"Dialogue loaded assets during gameplay.");
        Require(requests.Count(r => r.Source==typeof(X3ArmorCapsuleHologramEffect).FullName && r.Command==0x5B)==cases,
            "The hologram voice was lost or duplicated.");
        Require(requests.Any(r => r.Source==typeof(X3CapsuleDialogueHUD).FullName && r.Command==0x1E),"Native text cues were not requested.");
        Require(engine.ROMPath==null,"Dialogue opened a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3Dialogue=true,cases,preparedFont=true,windowReuse=true,
            nativeSignals=true,binaryStateAndSurfaceRestore=restored,noLateAssets=true,noRom=true,muted=true,
            scope="Hosted hologram/text/window; outer world capsule, native task order and original rendered-scene parity are not exercised." }));
        return 0;

        string Observe(X3ArmorCapsuleHologramEffect effect,X3CapsuleDialogueHUD hud) => JsonSerializer.Serialize(new
        { hologram=effect.ControlState,window=hud.WindowState,text=hud.TextState,hud.DialogueSignals,effect.Visible,hudVisible=hud.Visible });
        string SurfaceHash(X3CapsuleDialogueHUD hud)
        {
            var texture=hud.SpriteSheet.GetFrame(0).Texture; var rect=texture.LockRectangle(); byte[] raw=new byte[256*224*4];
            try { for(int y=0;y<224;y++) Marshal.Copy(IntPtr.Add(rect.DataPointer,y*rect.Pitch),raw,y*256*4,256*4); }
            finally { texture.UnlockRectangle(); }
            int ink=0;
            foreach(uint pixel in MemoryMarshal.Cast<byte,uint>(raw)) if(pixel!=0 && pixel!=0xFF000000) ink++;
            Require(ink>100,"The prepared dialogue surface has no rendered glyphs.");
            Require(hud.Offset==new Vector((engine.Camera.Width-256)/2,(engine.Camera.Height-224)/2),
                "The dialogue surface was positioned in render pixels instead of logical camera units.");
            return Convert.ToHexString(SHA256.HashData(raw));
        }
        void RunCase(int stage,ArmorCapsuleAdmission admission,byte[] expected)
        {
            cases++; continuation=false; messages.Clear();
            var effect=engine.Entities.Create<X3ArmorCapsuleHologramEffect>(new { Stage=stage,Admission=admission,
                PlayerOwner=engine.Player,Origin=engine.Camera.Origin+new Vector(40,0) }).Target;
            effect.NativeRequest+=Requested; effect.Spawn();
            for(int tick=0;(effect.Spawning || effect.Alive) && !effect.MarkedToRemove;tick++)
            {
                Require(tick<4000,"Hosted native dialogue did not finish.");
                var hud=Hud(engine);
                if(!restored && hud?.TextState?.Phase==X3CapsuleDialogueTextControl.Phase.PageWait)
                {
                    hud.InputOverride=Keys.NONE;
                    string before=Observe(effect,hud); int index=effect.Index, hudIndex=hud.Index;
                    using var snapshot=new MemoryStream();
                    using(var writer=new BinaryWriter(snapshot,System.Text.Encoding.UTF8,true)) engine.Serialize(writer);
                    for(int i=0;i<9;i++) BaseEngine.RunSingleFrame();
                    string after=Observe(effect,hud), surface=SurfaceHash(hud);
                    snapshot.Position=0;
                    using(var reader=new BinaryReader(snapshot,System.Text.Encoding.UTF8,true)) engine.Deserialize(reader);
                    Mute(); effect=engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Single(e => e.Index==index);
                    hud=engine.Entities.OfType<X3CapsuleDialogueHUD>().Single(e => e.Index==hudIndex);
                    Require(ReferenceEquals(effect.DialogueSource,hud),"Hologram dialogue reference was not resolved after restore.");
                    Require(before==Observe(effect,hud),"Dialogue state changed on restoration.");
                    for(int i=0;i<9;i++) BaseEngine.RunSingleFrame();
                    Require(after==Observe(effect,hud) && surface==SurfaceHash(hud),"Dialogue state or glyph surface diverged after restore.");
                    if(capture!=null)
                    {
                        using var target=((DX9Engine)engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(target,capture,SharpDX.Direct3D9.ImageFileFormat.Png); captured=true;
                    }
                    hud.InputOverride=Keys.START; restored=true;
                }
                BaseEngine.RunSingleFrame();
            }
            Require(messages.SequenceEqual(expected),$"Hosted stage{stage} {admission} message sequence differs: actual {string.Join(',',messages.Select(m => m.ToString("X2")))}, expected {string.Join(',',expected.Select(m => m.ToString("X2")))}.");
            Require(Hud(engine)==null,"Native dialogue left a HUD active after retirement.");
            BaseEngine.RunSingleFrame();
        }
    }
}
