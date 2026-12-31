"""Compare Neon Tiger's desperation attack in two private X3 USA recordings."""
import csv
from dataclasses import replace
from hashlib import sha256
import json
from pathlib import Path
from struct import pack, unpack_from
import sys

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
    extra=r"""   local vr=assert(io.open(out.."obj.bin",n==@FIRST@ and "wb" or "ab"))
   local vb=memory.read_bytes_as_array(0xC000,16384,"VRAM")
   local firsttile=vb[0]~=nil and 0 or 1
   for p=firsttile,16383+firsttile,256 do vr:write(string.char(table.unpack(vb,p,p+255)))end
   vr:close()
""",
    header="n,pc,clock,d,a,x,y,phase,action,step,hp,image,attributes,level,timer,clock9cb,bodyx,bodyy,playerx,playery",
    fields=("b(r.D+1),b(r.D+2),b(r.D+3),b(r.D+0x27),b(r.D+0x17),b(r.D+0x11),b(r.D+0x36),"
            "b(r.D+0x39),b(0x9CB),w(r.D+5),w(r.D+8),w(0x09DD),w(0x09E0)"),
)

# A six-visit dash gets the player in range of the rising claw.
AIR = replace(TRACE, buttons=r"""  joypad.set({Start=n==636 or n==720,
    Right=n>=1120 and (w(0x09DD)<7470 or n>=2155 and n<=2160),Left=false,
    B=false,Y=false,A=n>=2155 and n<=2160,Up=false,Down=false},1)
""")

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


def claw_fingerprint(sample, samples, *, visitor=False):
    """Match NeonTigerStageTests through the low-health charge and recovery."""
    def point(block):
        return (int.from_bytes(block[k:k+3], "little") for k in (4, 7))

    def speed(block):
        vx, vy = unpack_from("<hh", block, 26)
        return vx, -vy

    digest = sha256()
    for s in samples:
        n = s["update"]
        frame = sample(n)
        b, x = frame[0xD18:0xD58], frame[0x9D8:0xA18]
        shot = frame[0x1318:0x1358]
        require(not any(frame[a] for a in range(0x1358, 0x1518, 64)), f"Extra shot at {n}")
        values = [frame[0x9CB], frame[0x9CC], unpack_from("<H", frame, 0x9D6)[0],
                  *point(x), x[39], b[2]//2, b[3], b[23] & 127, *point(b), *speed(b),
                  b[54], b[57], b[40], int(bool(b[14])), s["palette"]]
        if shot[0]:
            require(shot[10] == 0x25 and shot[11] == int(n >= 2198) and shot[22] == 0x7A and
                    shot[14] == 0 and shot[56:58] == b"\x18\x0d", f"Claw at {n}")
            values.extend([1+shot[11], *point(shot), int(shot[1] != 0), int(bool(shot[58] & 64)), int(shot[1] == 4)])
        else:
            values.extend([0]*6)
        if visitor:
            del values[3:6]  # The X2 player has independent movement and armor damage.
        digest.update(pack("<21i" if visitor else "<24i", *values))
    return digest.hexdigest()


def composite(display, tiles, slot):
    """Decode opaque points in OAM order, retaining the body under earlier objects."""
    from linux_x3_flight import indices
    from linux_x3_tunnel import object_bounds, object_cutoffs

    front, body = {}, {}
    colors = [rgb(c) for c in unpack_from("<128H", display, 8448)]
    oam = display[8704:]
    cutoffs = object_cutoffs(oam)
    for i in range(128):
        x, y, size = object_bounds(oam, i)
        if y > 240:
            y -= 256
        if not (-size < x < 256 and -size < y < 224):
            continue
        number, flags = oam[4*i+2:4*i+4]
        row = (flags >> 1) & 7
        require(row in (1, 2, slot), "Unexpected projectile palette during charge")
        tile = number + ((flags & 1) << 8)
        for at, index in indices(tiles, [(x, y, tile, flags, size)]).items():
            if 0 <= at[0] < 256 and 0 <= at[1] < 224:
                if at[0] < cutoffs.get((i, at[1]), 256):
                    front.setdefault(at, (row, colors[row*16+index]))
                if row == slot:
                    body.setdefault(at, index)
    return front, body


def check_room(root, *, air=False):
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

    # The earlier paired capture did not include OBJ tiles. Retain its
    # conservative coverage and run the full overlap check when available.
    obj = (root / "obj.bin").read_bytes() if (root / "obj.bin").is_file() else None
    if obj is not None:
        require(len(obj) == 16384*(LAST-FIRST+1), "Partial OBJ history")
    checked = masked = exposed = covered = outside = 0
    displayed_rows = sha256()
    submitted = sha256()
    dust = 0
    for s in samples:
        n = s["update"]
        row = sample(n)
        body = row[0xD18:0xD58]
        x, y = (int.from_bytes(body[i:i+3], "little") for i in (4, 7))
        vx, vy = unpack_from("<hh", body, 26)
        player = (unpack_from("<H", row, 0x9DD)[0], unpack_from("<H", row, 0x9E0)[0])
        require(row[0x9CB] == s["clock"], f"Task clock at {n}")
        if not air or n < 2155:
            require(player == (s["playerX"], s["playerY"]), f"Player at {n}")
        if not air or n < 2198:
            require((body[2], body[3], body[23], x, y, vx, -vy, body[54], body[57], body[40]) ==
                    (2*s["action"], s["step"], s["pose"], s["x256"], s["y256"], s["vx256"], s["vy256"],
                     s["charge"], s["timer"], s["receiver"]), f"Body at {n}")
        else:
            # The aerial follow-up skips two descent visits. It does not
            # reload the charge colors until recovery starts decrementing.
            s["pose"] = body[23] & 127
            s["palette"] = min(3, body[54])
        require(bool(row[0x1318]) == (2155 <= n <= 2171 or air and 2198 <= n <= 2213),
                f"Claw lifetime at {n}")

        # WRAM selects the row one video update before OAM and CGRAM present it.
        display = sample(n+1)
        slot = (body[17] >> 1) & 7
        block = 8192 + (8+slot)*32
        colors = display[block+2:block+32]
        displayed_rows.update(colors)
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
        if obj is not None:
            start = (n+1-FIRST)*16384
            front, art = composite(display, obj[start:start+16384], slot)
        plane = bytearray(256 * 224)
        for u, v, index in pixels(s["pose"]):
            px, py = x//256 - 7424 + u, y//256 - 1280 + v
            inside = 0 <= px < 256 and 0 <= py < 224
            if inside:
                plane[py*256+px] = index
            if obj is not None:
                if not inside:
                    outside += 1
                else:
                    at = px, py
                    require(art.pop(at, None) == index, f"Tiger OBJ index at {n}, {at}")
                    owner, color = front[at]
                    require(screen.getpixel(at) == color, f"Composed OBJ at {n}, {at}")
                    if owner == slot:
                        exposed += 1
                    else:
                        if owner == 2 and air and 2161 <= n <= 2184:
                            dust += 1
                        else:
                            require(owner == 1, f"Unexpected occlusion at {n}, {at}")
                        covered += 1
            if not inside or (px, py) in mask:
                masked += 1
                continue
            require(screen.getpixel((px, py)) == palette[index], f"Tiger RGB at {n}, {px},{py}")
            checked += 1
        submitted.update(plane)
        if obj is not None:
            require(not art, f"Unexpected additional body graphics at {n}")
    result = dict(updates=len(samples), compared=checked, masked=masked,
                  plane=submitted.hexdigest(), colors=displayed_rows.hexdigest(),
                  charge=claw_fingerprint(sample, samples))
    if air:
        result["visitor"] = claw_fingerprint(sample, samples, visitor=True)
    if obj is not None:
        result["composition"] = dict(exposed=exposed, player=covered-dust, dust=dust, outside=outside)
    return result


if __name__ == "__main__":
    if sys.argv[1:2] == ["air"]:
        del sys.argv[1]
        AIR.main(__doc__, lambda root: check_room(root, air=True))
    else:
        TRACE.main(__doc__, check_room)
