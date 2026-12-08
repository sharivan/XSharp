"""Retain X1 Tombot, Igloo generator and small-effect30/31 source for reviewed ports."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
SHA1="449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS=[
 (0x83E404,0x83E7E1,"Tombot3A: primary/nested state dispatch, launch options, integer aim, turn marker, helper emission, horizontal home limit and phase-staggered retarget timing."),
 (0x87E354,0x87E4A9,"Igloo57: HP16/row11,60-update initial wait,288 initial active interval,288 cooldown,384 later active intervals,96-update attempts, global six-Tombot admission and deferred map destruction."),
 (0x84A1D0,0x84A205,"Count matching active native enemies in15 slots0E68..1228; returns two bytes per actor, not an actor count."),
 (0x828321,0x82833E,"First-free common-enemy allocation and success flags."),
 (0x8282D3,0x8282ED,"First-free31 small-effect slots1928..1D08,32 bytes each."),
 (0x80F42F,0x80F433,"Small-effect30/31 dispatcher pointers, separate from enemy IDs."),
 (0x80F53B,0x80F545,"Small-effect30 and31 wrappers to88EA33 and82F8FE."),
 (0x88EA33,0x88EA64,"Effect30: caller-selected frame, byte lifetime initialized0 then decremented on birth, downward acceleration30 and per-update alternating draw/cull."),
 (0x82F8FE,0x82F942,"Effect31: sprite17, expansion/compact selectors0/1, upward acceleration10/08 and old-terminal-marker retirement."),
 (0x828174,0x82827D,"Signed8.8 acceleration/movement service variants; positive vertical speed moves upward."),
 (0x84A07C,0x84A108,"Integer32-direction target helper; preserve word wrap."),
 (0x87A3EC,0x87A438,"Escape bounds: unsigned absolute X; optional native80 also reads caller-scratch Y range/anchor."),
 (0x86D16A,0x86D16F,"Tombot body collision center0,0; half extents12,7."),
 (0x86D465,0x86D46A,"Igloo collision center0,0; half extents48,24."),
 (0x86BB5A,0x86BB9A,"Integer octant lookup."),
 (0x86EE37,0x86EEB7,"Native32-direction velocity pairs; Tombot halves these, with the originalF000 sign fill."),
 (0xAFCE65,0xAFCEE8,"Tombot sprite64: all eight scripts and native duration/flags/frame bytes."),
 (0xAFAE30,0xAFAE34,"Sprite17 expansion/compact script pointers."),
 (0xAFAE40,0xAFAE62,"Sprite17 expansion/compact scripts for small31.")]


def extract(data):
    if len(data)%32768==512:data=data[512:]
    if hashlib.sha1(data).hexdigest().upper()!=SHA1:raise ValueError("Unsupported X1 revision")
    def read(a,n):
        p=((a>>16)&127)*32768+(a&32767)
        out=data[p:p+n]
        if len(out)!=n:raise ValueError("Truncated source")
        return out
    for a,h in {0x87E3B5:'A93C00',0x87E3CE:'A92001',0x87E44C:'A98001',0x87E407:'A90C',0x87E43C:'A50BA9129D0B00',0x83E7A6:'A92801',0x83E637:'C981'}.items():
        if read(a,len(bytes.fromhex(h)))!=bytes.fromhex(h):raise ValueError(f"Unreviewed source at{a:06X}")
    return dict(schema=1,game='X1',romSha1=SHA1,
        source=[dict(address=f'{a:06X}',length=b-a,bytes=read(a,b-a).hex(' ').upper(),sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(),interpretation=note) for a,b,note in SPANS],
        igloo=dict(enemyId=0x57,entry='87E354',initialWait=60,initialBurst=288,cooldown=288,laterBurst=384,spawnInterval=96,globalActiveLimit=6,firstAttempt=156,
            order='Decrement the word timer first. A zero boundary changes phase without attempting a spawn. Then count all active3A actors; six ends the burst before decrementing the spawn byte. Reset the spawn byte before attempting allocation.',
            child=dict(enemyId=0x3A,storedIntegerOffset=[0,38],nativeSubtype=0x12),
            mapAndDamage='Existing receiver, deferred destruction and foreground recipe are separately retained in docs/parity/x1-breakables-source.json.'),
        tombot=dict(enemyId=0x3A,entry='83E404',health=1,contactDamage=2,resistanceRow=1,
            launch='Ordinary spawn starts phase2/counter16/upward0180. Native10 starts phase4/subphase0/counter2; its byte STZ clears only the low byte of0180, retaining upward0100.',
            takeoff='Subphase0 waits2, then starts44-update subphase2 with accelerationX10 and counter16. The transition to subphase4 skips motion and changes decelerationX18/Y10 for16 updates.',
            pursuit='Use the integer32-direction helper and halve the native signed velocity pairs. Preserve previous velocity on a pending turn. Turning advances selector2 and flips only at flags81; it is not a fixed11-update transition.',
            retarget='32+(((nativeDirectPage>>5)+globalFrame)&7), not RNG.',horizontalHomeLimit=296,
            facing='Native01 presets right;10 ORs01 when X is at/right but does not clear an existing01 when X is left.',
            native80='Exact subtype80 clears the stored Y high byte. Bit80 also activates a Y escape test whose scratch parameters are not written by this caller; do not invent an editable interpretation without more execution context.'),
        effects=dict(pool='small',capacity=31,recordSize=32,fragmentId=0x30,takeoffDustId=0x31,
            fragment='Release two pieces with selectors6/5, integer Y+9 and X offsets+1/+9 when right or-1/-9 when left; VX is+0080/-0080 and upward starts0. Allocation precedes each child, with no RNG. Effect30 moves on initialization, starts with a hidden update, alternates visibility and tests its byte expiry before motion.',
            dust='Takeoff attempts31 when the source countdown is not1 and (counter&5)==0, at integer Y+11. It initializes without drawing. Source31 checks the previous terminal flag before advancing, accelerates upward10, moves and draws. Sprite17 uses common graphics0A/palette1C with tile bias80; its six expansion images match the retained common atlas shapes/colors exactly.'),
        resources=dict(tombot=dict(graphics=0x5F,assembly=0x64,palette=0x11E,frames=24,selectors=8),dust=dict(assembly=0x17,selectors=[0,1])),
        implementation=dict(igloo='Shared source-derived generator with legacy Core adapter; source receipt is not by itself a runtime validation.',tombot='Shared native body, two small30 fragments and small31 motion/lifetime are adapted. Native body/fragment art and six smoke OAM frames are regenerated; smoke shapes/colors match the retained common atlas exactly.'),
        limits=['No new original-emulator movie, PPU or acoustic comparison.','Complete native pool occupants/order/lag remain separate precision work.','Native OAM layer mapping and optional native80 scratch-Y escape context remain presentation/context work; no new live PPU capture was made.'])

TEMPLATE='// Generated from the supported X1 USA ROM; see docs/enemies/native/tombot-source.json.\nusing System;\nnamespace XSharp.Gameplay.X1;\npublic static class X1TombotData\n{\n    public const int AnimationTable = 0xAFCE65;\n    public const int DustAnimationTable = 0xAFAE30;\n    private static readonly byte[] Octants = Convert.FromHexString("@Octants@");\n    private static readonly byte[] Speeds = Convert.FromHexString("@Speeds@");\n    private static readonly byte[] Script = Convert.FromHexString("@Script@");\n    private static readonly byte[] DustPointers = Convert.FromHexString("@DustPointers@");\n    private static readonly byte[] DustScript = Convert.FromHexString("@DustScript@");\n    public static byte Octant(int index) => Octants[index];\n    public static short Horizontal(byte angle) => (short)((short)Read(0x86EE37+angle*4,false)>>1);\n    public static short Upward(byte angle) => (short)((short)Read(0x86EE39+angle*4,false)>>1);\n    public static int Read(int address,bool single)\n    {\n        byte Get(int a) => a>=AnimationTable && a<AnimationTable+Script.Length ? Script[a-AnimationTable]\n            : a>=0x86EE37 && a<0x86EE37+Speeds.Length ? Speeds[a-0x86EE37]\n            : a>=DustAnimationTable && a<DustAnimationTable+DustPointers.Length ? DustPointers[a-DustAnimationTable]\n            : a>=0xAFAE40 && a<0xAFAE40+DustScript.Length ? DustScript[a-0xAFAE40]\n            : throw new ArgumentOutOfRangeException(nameof(address));\n        return Get(address)|(single?0:Get(address+1)<<8);\n    }\n}\n'

def render(data):
    spans={int(row['address'],16):bytes.fromhex(row['bytes']) for row in data['source']}
    result=TEMPLATE
    for name,address in [('Octants',0x86BB5A),('Speeds',0x86EE37),('Script',0xAFCE65),('DustPointers',0xAFAE30),('DustScript',0xAFAE40)]:
        result=result.replace('@'+name+'@',spans[address].hex().upper())
    return result


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--rom',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args()
    result=json.dumps(extract(a.rom.read_bytes()),indent=2)+'\n'
    path=ROOT/'docs/enemies/native/tombot-source.json'
    for path,text in [(path,result),(ROOT/'XSharpShared/Engine/Enemies/X1/X1TombotData.g.cs',render(extract(a.rom.read_bytes())))]:
        if a.check:
            if path.read_text(encoding='utf-8-sig')!=text:raise ValueError('Stale Tombot output: '+str(path))
        else:path.write_text(text,encoding='utf-8')
    print('Verified Tombot/Igloo source' if a.check else 'Extracted Tombot/Igloo source')

if __name__=='__main__':main()
