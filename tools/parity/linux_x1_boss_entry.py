"""Check the first Mammoth stomp or the Mandrill encounter from power-on in Snes9x (Pillow required)."""
import argparse
from hashlib import sha256
from pathlib import Path
from struct import pack

from linux_movie_audit import capture, require
from linux_probe_series import check_inputs, private


SCRIPT = r"""local out=[[@ROOT@/]]
local step=@PAUSED@
local plant=@PLANT@
local defeat=@DEFEAT@
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 assert(client.getversion()=="2.11" and cfg.PreferredCores["SNES"]=="Snes9x")
 assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")
 assert(emu.framecount()==0 and not movie.isloaded())
 local function b(a)return memory.read_u8(a,"WRAM")end
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 local f=assert(io.open(out.."probe.csv","w"))
 local video
 if defeat then video=assert(io.open(out.."defeat.bin","wb")) end
 local function record(dom,start,count)
  local values=memory.read_bytes_as_array(start,count,dom)
  local base=values[0]~=nil and 0 or 1
  for p=base,count+base-1,256 do
   video:write(string.char(table.unpack(values,p,math.min(p+255,count+base-1))))
  end
 end
 for n=1,(defeat and 2879 or plant and 2596 or 2525) do
  if n==708 then memory.write_u8(0x1f7a,plant and 6 or 4,"WRAM") end
  if n==(plant and 1310 or 1319) then memory.write_u8(0x1f81,2,"WRAM") end
  if defeat and n==2336 then
   assert(b(0xe8f)==32 and b(0xe72)==49)
   memory.write_u8(0xe8f,1,"WRAM")
  end
  joypad.set({Y=defeat and n==2340,Start=n>=260 and n<=670 and n%10==0,Right=n>=1050 and n<=(plant and 1890 or 2430),Left=@LEFT@ and n>=2444 and n<=2454},1)
  while emu.framecount()<n do
   if client.ispaused() then client.unpause() end
   emu.yield()
  end
  if step then client.pause() end
  assert(emu.framecount()==n and not client.isturbo() and not client.isseeking() and client.ispaused()==step)
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping)
  local row={n,b(0x38),b(0x39),b(0x3a),b(0x3b),b(0x1f7a),b(0x1f81),
    w(0xbad),w(0xbb0),b(0xbaa),b(0xbab),w(0x1e4d),w(0x1e50),b(0xba9),b(0xb9c),b(0x1f26),
    b(0xbcf),b(0xe72),b(0xe6a),w(0xe6d),w(0xe70),b(0xbbf),b(0xbac),b(0xbaf),
    w(0xbc2),w(0xbc4),b(0xbb9),b(0xbd3)}
  if n==1420 and not plant then assert(b(0x1f0a)==4 and b(0x1f08)==3) end
  if plant then
   if n==1420 then
    assert(b(0x1f0a)==3 and b(0x1f08)==6 and w(0x352)==0x3ab3 and w(0x3e8)==0x1482)
   end
   for _,v in ipairs({b(0xe69),b(0xe6b),b(0xe7f),b(0xe8f),b(0x1428),b(0x1468),b(0xc0),b(0xb3),
                     w(0x142d),w(0x1430),b(0x143f),w(0x146d),w(0x1470),b(0x147f)}) do row[#row+1]=v end
  end
  f:write(table.concat(row,","),"\n")
  if defeat and n>=2362 then
   record("WRAM",0x300,512)
   client.screenshot(out.."body-"..n..".png")
  end
  if (plant and not defeat and ((n>=1890 and n<=2120) or (n>=2472 and n<=2595))) or
     (not plant and n>=2459 and n<=2523) then client.screenshot(out.."body-"..n..".png") end
  if n%60==0 then f:flush() end
 end
 if video then video:close() end
 f:close()
 client.pause()
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def reference(folder):
    """Hash 62 post-update positions and the 61 visible $36 cells."""
    from PIL import Image
    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    require(len(trace) == 2525 and all(len(r) == 28 and r[0] == n for n, r in enumerate(trace, 1)),
            "Missing or malformed visits")
    require(trace[2458][9:11] == [54, 0] and trace[2520][9] == 0, "Different stun window")
    # These 13 BGR555 colors distinguish X from the belt and backdrop at
    # this location. The image published by the core lags WRAM by one frame.
    colors = {(24, 24, 24), (120, 216, 240), (240, 64, 16), (32, 48, 128),
              (0, 64, 240), (128, 64, 32), (0, 128, 248), (24, 88, 176),
              (80, 160, 240), (248, 176, 128), (184, 96, 72), (224, 224, 224), (128, 128, 128)}
    digest = sha256()
    for r in trace[2459:2521]:
        n = r[0]
        require(r[5:7] == [4, 2] and r[16:18] == [16, 12], f"Wrong stage, health or boss at {n}")
        digest.update(pack("<ii", r[7] * 256 + r[22], r[8] * 256 + r[23]))
        if n == 2521:
            break
        require(r[9] == 54, f"Lost stun at {n}")
        x, y = r[7] - r[11], r[8] - r[12]
        with Image.open(folder / f"body-{n + 1}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            count = 0
            for j in range(y - 24, y + 19):
                for i in range(x - 22, x + 23):
                    pixel = tuple(v & 248 for v in im.getpixel((i, j)))
                    actor = pixel in colors
                    count += actor
                    digest.update(bytes(pixel) if actor else bytes(3))
            require(count == {51: 548, 52: 530, 75: 475, 76: 475}[r[21]], f"Unexpected mask at {n}")
    return digest.hexdigest().upper()


def mandrill_masks(poses, palette=None):
    from PIL import Image
    from struct import unpack
    import re

    from native_x1_mandrill_planes import ATLAS, SOURCE

    source = SOURCE.read_text(encoding="utf-8")
    cuts = [tuple(map(int, row.split(","))) for row in re.findall(r"new\(([\d, ]+)\)", source)]
    table = source.split("Palettes =>")[1].split("];")[0]
    data = bytes(int(v, 16) for v in re.findall(r"0x([0-9a-fA-F]{2})", table))
    colors = [tuple(((v >> shift) & 31) * 8 for shift in (0, 5, 10)) for v in unpack("<48H", data)]
    masks = {}
    with Image.open(ATLAS) as atlas:
        sheet = atlas.convert("RGBA")
        for pose in poses:
            x, y, w, h, ox, oy = cuts[pose]
            mask = []
            for j in range(h):
                for i in range(w):
                    c = sheet.getpixel((x + i, y + j))
                    if c[3]:
                        index = colors[:16].index(c[:3])
                        mask.append((i - ox, j - oy, index if palette is None else colors[16 * palette + index]))
            masks[pose] = mask
    return masks


def defeat_color(tick, index, word):
    """Working 15-bit color, including the high bit before the first blend."""
    if tick < 0:
        return word
    if 120 <= tick < 132 and tick & 2 == 0:
        return 0xFFFF
    if 128 <= index < 192:
        return word if tick < 353 else word & 0x7FFF
    body = 192 <= index < 208
    if body and 283 <= tick < 353:
        return min(31, tick - 282) * 0x421
    if tick < 353:
        word = (word & 0xFFE0) | min(31, (word & 31) + 7)
    if tick < 132:
        return word

    def channel(value):
        if tick >= 353:
            return max(value, 30 - (tick - 353) // 2)
        amount = min(31, (tick - 130) // 2)
        return max(0, value - amount) if body else min(31, value + amount)

    return sum(channel((word >> shift) & 31) << shift for shift in (0, 5, 10))


def defeat_reference(folder):
    """Filter repeated NMIs by $0B9C, then compare each visible cell to the following scanout."""
    from PIL import Image
    from struct import unpack_from

    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    require(len(trace) == 2879 and all(len(r) == 42 and r[0] == n for n, r in enumerate(trace, 1)),
            "Missing defeat observations")
    require(trace[2334][31] == 32 and all(r[31] == 1 for r in trace[2335:2362]) and
            trace[2362][31] == 0 and trace[2362][28] == 6, "Expected a lethal shot on the leap")
    rows = [r for r in trace[2362:2878] if r[14] != trace[r[0] - 2][14]]
    require(len(rows) == 505 and rows[-1][28] == 0 and
            all(r[19:21] == [7623, 910] and r[28] == 6 and r[14] == (47 + u) % 256
                for u, r in enumerate(rows[:-1])), "Unexpected defeat hold or retirement")
    require(rows[61][0] == 2424 and rows[374][0] == 2748 and rows[374][29] == 20,
            "Unexpected defeat gates")

    memory = (folder / "defeat.bin").read_bytes()
    require(len(memory) == 518 * 512, "Missing working colors")
    initial = unpack_from("<256H", memory, 512)
    for u, r in enumerate(rows):
        current = unpack_from("<256H", memory, (r[0] - 2362) * 512)
        expected = tuple(defeat_color(u - 61, index, color) for index, color in enumerate(initial))
        require(current == expected, f"Different working palette at visit {u} (video {r[0]})")
    masks = mandrill_masks(range(3, 7))
    digest = sha256()
    total = matches = complete = 0
    for u, r in enumerate(rows[:374]):
        pose = r[30] & 127
        digest.update(bytes((pose,)))
        colors = unpack_from("<16H", memory, (r[0] - 2362) * 512 + 384)
        rgb = [bytes((v >> k & 31) << 3 for k in (0, 5, 10)) for v in colors]
        hits = 0
        # Some colors are hidden by smoke and explosions. Hash the working
        # palette on the body mask, count actual matches independently.
        with Image.open(folder / f"body-{rows[u + 1][0]}.png") as im:
            for dx, dy, index in masks[pose]:
                pixel = im.getpixel((r[19] - r[11] + dx, r[20] - r[12] + dy))
                hits += bytes(c & 248 for c in pixel) == rgb[index]
                digest.update(rgb[index])
        require(hits >= 481, f"Lost Mandrill at {u}")
        total += len(masks[pose])
        matches += hits
        complete += hits == len(masks[pose])
    require((total, matches, complete) == (835922, 512139, 66), "Different defeat scanout")
    value = digest.hexdigest().upper()
    require(value == "E9F89955BFDE76D9C2E9A9892C89A88B9E44B86D2D837350CC598E58EADC8FAC",
            f"Different defeat colors: {value}")
    return value


def discharge(folder, visits):
    """Measure visible sparks and fingerprint the complete masks, including foreground and HUD."""
    from PIL import Image
    masks = mandrill_masks((25, 26), 2)

    digest = sha256()
    matches, complete = [0, 0], [0, 0]
    for r in visits:
        with Image.open(folder / f"body-{r[0] + 1}.png") as im:
            for slot, offset in enumerate((36, 39)):
                x, y, pose = r[offset:offset + 3]
                mask = masks[pose & 127]
                # Both images are horizontally symmetric.
                digest.update(bytes((x - r[11], y - r[12], pose & 127)))
                hits = 0
                for i, j, color in mask:
                    pixel = tuple(c & 248 for c in im.getpixel((x + i - r[11], y + j - r[12])))
                    digest.update(bytes(pixel))
                    hits += pixel == color
                matches[slot] += hits
                complete[slot] += hits == len(mask)
    require(matches == [37833, 55909] and complete == [21, 67], f"Unexpected arcs: {matches}, {complete}")
    value = digest.hexdigest().upper()
    require(value == "80866F13811E5AF145DF91818752A7886B8317E60D3C49D69044F97610965744",
            f"Different Mandrill discharge: {value}")


def entrance(folder):
    from PIL import Image
    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    require(len(trace) == 2596 and all(len(r) == 42 and r[0] == n for n, r in enumerate(trace, 1)),
            "Missing Mandrill observations")
    require(all(r[5:7] == [6, 2] and r[11:13] == [7424, 768] and r[17] == 49
                for r in trace[1904:2116]), "Different power plant room")
    require(all(r[32:34] == [1, 1] for r in trace[2470:2591]) and trace[2591][32:34] == [0, 0],
            "Unexpected first discharge")
    digest = sha256()
    discharge(folder, trace[2471:2591])
    quantize = bytes(i & 248 for i in range(256))
    for n in range(1906, 2118):
        with Image.open(folder / f"body-{n}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            digest.update(im.tobytes().translate(quantize))
    value = digest.hexdigest().upper()
    require(value == "7A327E19C8458B9464F43BF8A20DA3D79AB64E174BACD34DD1805579DE7E8200",
            f"Different Mandrill entrance: {value}")
    return value


def compare(root, left, plant, defeat=False):
    normal, paused = root / "normal", root / "paused"
    require((normal / "probe.csv").read_bytes() == (paused / "probe.csv").read_bytes(),
            "Different WRAM traces")
    frames = (*range(1890, 2121), *range(2472, 2596)) if plant else range(2459, 2524)
    if defeat:
        frames = range(2362, 2880)
        require((normal / "defeat.bin").read_bytes() == (paused / "defeat.bin").read_bytes(),
                "Different power plant palettes")
    for n in frames:
        name = f"body-{n}.png"
        require((normal / name).read_bytes() == (paused / name).read_bytes(), f"Different display at {n}")
    if defeat:
        return defeat_reference(normal)
    if plant:
        return entrance(normal)
    value = reference(normal)
    expected = ("C4C20A46EBA658A42B413B068E7E32D062C8D08AC1CF4B9815735777A2F951D0" if left else
                "344527468A10119D3A241BFA519A30C29DF80D42D8DC49050E78EEAD5BB9577F")
    require(value == expected, f"Different X1 stagger trajectory or colors: {value}")
    return value


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, required=True)
    route = parser.add_mutually_exclusive_group()
    route.add_argument("--mandrill", action="store_true", help="Measure the power plant reveal and first discharge")
    route.add_argument("--mandrill-defeat", action="store_true",
                       help="Set Mandrill to 1 HP and fire once during the leap")
    route.add_argument("--left", action="store_true", help="Turn around before Mammoth lands")
    parser.add_argument("--verify", action="store_true", help="Check an existing pair without launching an emulator")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    args = parser.parse_args()
    root = private(args.root)
    if not args.verify:
        require(args.emulator and args.rom, "Supply --emulator and --rom for capture")
        check_inputs("X1", args.rom, None)
        require(not root.exists() and not any(c in str(root) for c in "[]\r\n"), "Use a new private folder")
        root.mkdir(mode=0o700)
        for mode in ("normal", "paused"):
            folder = root / mode
            script = SCRIPT.replace("@ROOT@", folder.as_posix()).replace("@LEFT@", str(args.left).lower())
            script = script.replace("@PLANT@", str(args.mandrill or args.mandrill_defeat).lower())
            script = script.replace("@DEFEAT@", str(args.mandrill_defeat).lower())
            script = script.replace("@PAUSED@", str(mode == "paused").lower())
            capture(folder, args.emulator.resolve(), None, args.rom.resolve(), None, "X1", "normal", 450,
                    script_text=script, x11_shm=False)
    print(compare(root, args.left, args.mandrill, args.mandrill_defeat))


if __name__ == "__main__":
    main()
