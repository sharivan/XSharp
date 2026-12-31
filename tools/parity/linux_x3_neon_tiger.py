"""Compare Neon Tiger's desperation attack in two private X3 USA recordings."""
import csv
from hashlib import sha256
import json
from pathlib import Path
from struct import pack, unpack_from

from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_boss_trace import BossTrace, MODES

ROOT = Path(__file__).resolve().parents[2]
FIRST, LAST = 2070, 2340
SITES = (
    0x009ABC, 0x13DD56, 0x13DE20, 0x13DE40, 0x13E0E2, 0x13E109, 0x13E10D,
    0x13E3BF, 0x13E3E8, 0x13E400, 0x13DEA5,
)
TRACE = BossTrace(
    "Tiger", FIRST, LAST, SITES,
    setup=" local applied,encounter,armed=false,nil,nil\n",
    visit=r"""   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,8,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,2,"WRAM")
    applied=true
   end
   if now>=1140 or a==0x9ABC then
    if a==0x13DE40 and not encounter then
     local d=emu.getregisters().D
     assert(d==0xD18 and b(d+10)==0x56)
     memory.write_u8(d+0x27,0x89,"WRAM")
     encounter=now
    end
    if a==0x13E0E2 and not armed then armed=now end
""",
    buttons=r"""  joypad.set({Start=n==636 or n==720,Right=n>=1120 and w(0x09DD)<7470,Left=false,
    B=false,Y=false,A=false,Up=false,Down=false},1)
""",
    check=" assert(applied and encounter==1806 and armed==2077)\n",
    header="n,pc,clock,d,a,x,y,phase,action,step,hp,image,attributes,level,timer,clock9cb,bodyx,bodyy,playerx,playery",
    fields=("b(r.D+1),b(r.D+2),b(r.D+3),b(r.D+0x27),b(r.D+0x17),b(r.D+0x11),b(r.D+0x36),"
            "b(r.D+0x39),b(0x9CB),w(r.D+5),w(r.D+8),w(0x09DD),w(0x09E0)"),
)

# SHA-256 of the fifteen opaque SNES colors in each charge row.
CHARGED = {
    1: "2e44c7a1c1c64998df24cc9e8db746a0ba494d8be9c0f50704e4885807251d3c",
    2: "bef1847780c404892db00251d613ebe3d093b5b65c03569ea6761c55fd05751c",
    3: "fe0e09f0d21a357d75dfab3b784bc892e352d2a9f992a75ebd383c5e6003b98c",
}


def objects(oam):
    for i in range(128):
        x, y, _, attributes = oam[i*4:i*4+4]
        flags = oam[512+i//4] >> (2*(i % 4))
        x -= (flags & 1) << 8
        size = 16 if flags & 2 else 8
        if -size < x < 256 and y < 224:
            yield x, y, (attributes >> 1) & 7, size


def rgb(word):
    return tuple((c << 3) | (c >> 2) for c in (word & 31, (word >> 5) & 31, (word >> 10) & 31))


def check_room(root):
    from PIL import Image

    data = (root / "low.bin").read_bytes()
    require(len(data) == (LAST-FIRST+1)*9248, "Incomplete WRAM/CGRAM/OAM trace")
    asset = ROOT / "XSharp.Bosses.X3/Assets/Enemies/NeonTiger"
    meta = json.loads(asset.with_suffix(".json").read_text())
    with Image.open(asset.with_suffix(".png")) as image:
        sheet = image.convert("RGBA")
    base = pack("<15H", *((r >> 3) | ((g >> 3) << 5) | ((b >> 3) << 10)
                           for r, g, b, _ in meta["Palette"][1:]))
    indices = {tuple(color): i for i, color in enumerate(meta["Palette"])}
    poses = {}
    with (ROOT / "docs/bosses/review/neon-tiger/charge.csv").open() as f:
        samples = [{k: int(v) for k, v in row.items()} for row in csv.DictReader(f)]
    require([s["update"] for s in samples] == list(range(2076, 2312)), "Charge fixture gap")

    def sample(n):
        return data[(n-FIRST)*9248:(n-FIRST+1)*9248]

    def pixels(pose):
        if pose not in poses:
            f = meta["Frames"][pose]
            poses[pose] = [(u-f["OriginX"], v-f["OriginY"], indices[c])
                           for v in range(f["Height"]) for u in range(f["Width"])
                           if (c := sheet.getpixel((f["Left"]+u, f["Top"]+v)))[3]]
        return poses[pose]

    checked = masked = 0
    for s in samples:
        n = s["update"]
        row = sample(n)
        body = row[0xD18:0xD58]
        x, y = (int.from_bytes(body[i:i+3], "little") for i in (4, 7))
        vx, vy = unpack_from("<hh", body, 26)
        player = (unpack_from("<H", row, 0x9DD)[0], unpack_from("<H", row, 0x9E0)[0])
        require(player == (s["playerX"], s["playerY"]) and row[0x9CB] == s["clock"], f"Player or clock at {n}")
        require((body[2], body[3], body[23], x, y, vx, -vy, body[54], body[57], body[40]) ==
                (2*s["action"], s["step"], s["pose"], s["x256"], s["y256"], s["vx256"], s["vy256"],
                 s["charge"], s["timer"], s["receiver"]), f"Body at {n}")
        if 2155 <= n <= 2171:
            require(row[0x1322] == 0x25 and row[0x1326] == 0, f"Ground claw at {n}")

        # WRAM selects the row one video update before OAM and CGRAM present it.
        display = sample(n+1)
        slot = (body[17] >> 1) & 7
        block = 8192 + (8+slot)*32
        colors = display[block+2:block+32]
        code = s["palette"]
        if code in CHARGED:
            require(sha256(colors).hexdigest() == CHARGED[code], f"Charge palette at {n}")
        else:
            require(colors == (bytes(30) if code == 255 else base), f"Base or black palette at {n}")
        palette = [None] + [rgb(word) for word in unpack_from("<15H", colors)]
        # Omit every rectangle touched by another object, even its transparent
        # pixels, so the comparison excludes possible player and HUD occlusion.
        visible = list(objects(display[8704:]))
        require({k for _, _, k, _ in visible if k in (4, 6)} == {slot}, f"Body OAM at {n}")
        mask = {(xx, yy) for u, v, k, size in visible if k not in (4, 6)
                for yy in range(v, v+size) for xx in range(u, u+size)}
        with Image.open(root/f"native-{n+1}.png") as pic:
            screen = pic.convert("RGB")
        for u, v, index in pixels(s["pose"]):
            px, py = x//256 - 7424 + u, y//256 - 1280 + v
            if not (0 <= px < 256 and 0 <= py < 224) or (px, py) in mask:
                masked += 1
                continue
            require(screen.getpixel((px, py)) == palette[index], f"Tiger RGB at {n}, {px},{py}")
            checked += 1
    return dict(updates=len(samples), compared=checked, masked=masked)


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
