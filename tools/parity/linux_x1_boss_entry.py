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
local rematch=@REMATCH@
local approach=@APPROACH@
local armor=@ARMOR@
local equipped=armor~=0
local armoredChest=armor%8>=4
local finish=rematch and defeat
local leaving=@EXIT@
local shoot=armoredChest and 2043 or 2046
local last=approach and 1352 or leaving and 3150 or finish and (armoredChest and 2670 or equipped and 2620 or 2587)
           or rematch and (equipped and not armoredChest and 2150 or 2230)
           or defeat and 2879 or plant and 2596 or 2525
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
 if defeat and not rematch then video=assert(io.open(out.."defeat.bin","wb")) end
 if rematch and not approach then video=assert(io.open(out.."release.bin","wb")) end
 local function record(dom,start,count)
  local values=memory.read_bytes_as_array(start,count,dom)
  local base=values[0]~=nil and 0 or 1
  for p=base,count+base-1,256 do
   video:write(string.char(table.unpack(values,p,math.min(p+255,count+base-1))))
  end
 end
 for n=1,last do
  if equipped and n==731 then memory.write_u8(0x1f99,armor,"WRAM") end
  if n==708 then memory.write_u8(0x1f7a,rematch and 11 or plant and 6 or 4,"WRAM") end
  if n==(rematch and 730 or plant and 1310 or 1319) then memory.write_u8(0x1f81,2,"WRAM") end
  if defeat and n==(finish and shoot+23 or 2336) then
   assert(b(0xe8f)==32 and b(0xe72)==49)
   memory.write_u8(0xe8f,1,"WRAM")
  end
  local right=n>=1050 and n<=(plant and 1890 or 2430)
  local left=@LEFT@ and n>=2444 and n<=2454
  if rematch then
   right=(n>=1000 and n<=1042) or (n>=1139 and n<=1399) or (leaving and n>=2587)
   left=n>=1050 and n<=1125
  end
  joypad.set({Y=defeat and n==(finish and shoot or 2340),Start=n>=260 and n<=670 and n%10==0,Right=right,Left=left},1)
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
  if n==1420 and not plant and not rematch then assert(b(0x1f0a)==4 and b(0x1f08)==3) end
  if plant or rematch then
   if n==1420 and plant then
    assert(b(0x1f0a)==3 and b(0x1f08)==6 and w(0x352)==0x3ab3 and w(0x3e8)==0x1482)
   end
   for _,v in ipairs({b(0xe69),b(0xe6b),b(0xe7f),b(0xe8f),b(0x1428),b(0x1468),b(0xc0),b(0xb3),
                     w(0x142d),w(0x1430),b(0x143f),w(0x146d),w(0x1470),b(0x147f)}) do row[#row+1]=v end
  end
  if rematch then
   for _,v in ipairs({w(0xba6),b(0xe6c),b(0xe6f),w(0x1f0e),w(0xead),w(0xeb0)}) do row[#row+1]=v end
   if approach and n>=1122 then
    assert(b(0xef2)==13)
    row[#row+1]=w(0xeed)*256+b(0xeec)
    row[#row+1]=w(0xef0)*256+b(0xeef)
   end
   if approach and n>=1116 then
    for slot=0x1428,0x1468,64 do
     local active=b(slot)~=0 and b(slot+1)==2
     if active then assert(b(slot+10)==20 and b(slot+18)==2) end
     row[#row+1]=active and w(slot+5)*256+b(slot+4) or -1
     row[#row+1]=active and w(slot+8)*256+b(slot+7) or -1
    end
   end
   if leaving then
    if n>=2587 then record("WRAM",0x700,544) record("WRAM",0xba8,160) end
   elseif finish and n>=shoot then
    record("WRAM",0x700,544)
    record("WRAM",0x1928,992)
   elseif equipped then
    row[#row+1]=b(0x1f99)
    if n>=2050 then record("WRAM",0x700,544) record("WRAM",0xba8,160) end
   elseif n>=2054 and n<=2061 then record("WRAM",0x300,512) end
  end
  f:write(table.concat(row,","),"\n")
  if defeat and not rematch and n>=2362 then
   record("WRAM",0x300,512)
   record("WRAM",0xba6,2)
   record("WRAM",0x700,544)
   record("WRAM",0x1928,992)
   client.screenshot(out.."body-"..n..".png")
  end
  if (rematch and n>=(leaving and 2587 or finish and shoot or equipped and 2050 or 1612)) or (plant and not defeat and ((n>=1890 and n<=2120) or (n>=2472 and n<=2595))) or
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


def defeat_slots(memory, rows):
    """Check the RNG, small pool and shadow OAM before each video transfer."""
    from native_obj_order import unpack

    seed = sha256()
    excess = {}
    require(int.from_bytes(memory[512:514], "little") == 59876, "Unexpected seed before impact")
    for u, row in enumerate(rows):
        start = 2050 * (row[0] - 2362) + 512
        seed.update(memory[start:start+2])
        counts = [0] * 224
        for part in unpack(memory[start+2:start+546]):
            if not -part.side <= part.x < 256:
                continue
            for y in range(part.y, part.y + part.side):
                if (y & 255) < 224:
                    counts[y & 255] += part.side // 8
        if max(counts) > 34:
            excess[u] = (sum(c > 34 for c in counts), max(counts))
        pool = memory[start+546:start+1538]
        if u in (1, 60, 61):
            require(pool[10:12] == bytes((9, 1)), "Missing impact in the first small slot")
        if u in (61, 82, 83):
            require(pool[64] == int(u < 83) and (u == 83 or pool[74:76] == bytes((2, 5))),
                    "Unexpected first burst lifetime")
    require(seed.hexdigest().upper() == "42437901C9B083090C2BDA08EF557EE489574853A095FD61A8D85BAA2AE3B377",
            "Unexpected sequence of scatter draws")
    require(excess == {115: (3, 37), 122: (4, 37), 123: (5, 39), 130: (9, 35), 131: (7, 36)},
            f"Different OBJ column limits: {excess}")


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
    if len(memory) == 518 * 2050:
        defeat_slots(memory, rows)
        memory = b"".join(memory[i:i+512] for i in range(0, len(memory), 2050))
    require(len(memory) == 518 * 512, "Missing working colors")
    initial = unpack_from("<256H", memory, 512)
    for u, r in enumerate(rows):
        current = unpack_from("<256H", memory, (r[0] - 2362) * 512)
        expected = tuple(defeat_color(u - 61, index, color) for index, color in enumerate(initial))
        require(current == expected, f"Different working palette at visit {u} (video {r[0]})")
    # RGB after the global flash, including the last queued frame of
    # each retiring effect. Compare the five significant bits per channel.
    screen = sha256()
    truncate = bytes(x & 248 for x in range(256))
    for n in [r[0] for r in rows[1:]] + [2879]:
        with Image.open(folder / f"body-{n}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            screen.update(im.tobytes().translate(truncate))
    require(screen.hexdigest().upper() == "8B208E24FDD79A27DBCAF39139BA40D70737478629E5CE69BDA034C884498845",
            "Different defeat scene")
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


def rematch_reference(folder):
    """From the second checkpoint of Sigma 3, through the two hits and the door."""
    from PIL import Image
    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    require(len(trace) == 2230 and all(len(r) == 48 and r[0] == n for n, r in enumerate(trace, 1)),
            "Missing rematch observations")
    require(all(r[5:7] == [11, 2] for r in trace[999:]) and
            [trace[n - 1][16] for n in (1000, 1200, 1300)] == [16, 14, 11], "Different approach")
    require([trace[n - 1][9] for n in (1352, 1353, 1404, 1405, 1522, 1523)] == [4, 24, 24, 28, 28, 30],
            "Unexpected door motion")
    route = sha256()
    for r in trace[1352:1607]:
        route.update(pack("<5i", 256 * r[7] + r[22], 256 * r[8] + r[23], r[11], r[12], r[16]))
    require(route.hexdigest().upper() == "B8C045017A3E7158861A7D54CDA331609FEEB122364EC3E2AFEDE9EC33AB0CFA",
            "Different crossing")
    require(all(r[11:13] == [1280, 512] and r[17] == 49 and r[19:21] == [1488, 584]
                for r in trace[1606:1823]), "Unexpected boss or room")
    require(trace[1606][21] == 1 and trace[1611][21] == 0, "Different outgoing blink")
    digest = sha256()
    quantize = bytes(i & 248 for i in range(256))
    previous = None
    for n in range(1612, 1825):
        with Image.open(folder / f"body-{n}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            pixels = im.tobytes().translate(quantize)
        if n == 1620:
            require(pixels == previous and trace[n - 2][14] == trace[n - 3][14], "Missing repeated field")
        else:
            digest.update(pixels)
        previous = pixels
    value = digest.hexdigest().upper()
    require(value == "B6146BE775D0F4511A6CAC8CED3F120CBE2CB82F0BE14A8C8604FE72C02A1DFC",
            f"Different fortress entrance: {value}")
    require(trace[1319][19:21] == [1194, 604] and trace[1319][43:45] == [0, 0] and
            trace[1319][46:] == [1232, 684], "Different miners")
    # The first entrance tick also closes the door. Four video fields
    # during loading and one repeated field do not advance the logic.
    clock = trace[952:1607] + [r for r in trace[1611:1823] if r[0] != 1619]
    require(len(clock) == 866 and clock[0][42] == 63635 and
            sha256(b"".join(pack("<HB", r[42], r[14]) for r in clock)).hexdigest().upper() ==
            "B242F63EAA76D16BE3CF6F5B0B280E3A6DDD60B4E677D1E60F3A25EF65FE84B4",
            "Different clock from checkpoint to reveal")
    require(trace[1822][42] == 62291 and trace[1860][45] == 0 and trace[1861][45] == 0xE68,
            "Unexpected seed or meter owner")
    require(sha256((folder / "release.bin").read_bytes()).hexdigest() ==
            "a3ce28a02b83fd0cd2bbf10a25b582b2fdcf28341c66fc214d4ba39120f999f2", "Changed release palettes")
    logic, display, recoil = sha256(), sha256(), sha256()
    visits = [r for r in trace[1823:-1] if r[14] != trace[r[0] - 2][14]]
    require(len(visits) == 400 and visits[215][0] == 2039 and visits[216][0] == 2046,
            "Unexpected battle clock")
    for t, r in enumerate(visits, 213):
        logic.update(pack("<6i", r[42], r[14], r[7] * 256 + r[22], r[8] * 256 + r[23], r[16], r[31]))
        with Image.open(folder / f"body-{r[0] + 1}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            frame = im.tobytes().translate(quantize)
            if 478 <= t <= 508:
                recoil.update(frame)
            display.update(frame)
    require(logic.hexdigest().upper() == "35F66365A3458DC293ECFFEE04EC2AAAFBA9C69EEF576033D8823748891E9490",
            "Different motion or random stream")
    require(display.hexdigest().upper() == "EDB6BC0DA586C78A1A61D36793052192BF35E4A3E8F99C7822666030015EACDB",
            "Different release or climb")
    require(recoil.hexdigest().upper() == "96907A77F02C28AA276932259C70250FFB7B699AEF10692B00DFC3D1DF012549",
            "Changed full recoil reference")
    return value


def rematch_defeat_reference(folder, armor=0):
    """Fire once on release. Change only HP on the actual contact visit."""
    from PIL import Image

    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    # Without the chest the shot lands during discharge. With the
    # complete suit, the same input hits Mandrill on the way up.
    leap = armor == 15
    start, end, duration, counter = {
        0: (2046, 2587, 2587, 70),
        11: (2046, 2605, 2620, 70),
        15: (2043, 2602, 2670, 64),
    }[armor]
    require(len(trace) == duration and all(len(r) == 48 and r[0] == n and r[5:7] == [11, 2]
            for n, r in enumerate(trace[start-1:], start)), "Missing rematch visits")
    rows = [r for r in trace[start-1:end-1] if r[14] != trace[r[0] - 2][14]]
    require(len(rows) == 528 and rows[23][0] == start + 23 and rows[-1][0] == end - 1 and
            all(r[14] == (counter + i) % 256 and r[31] == (32 if i < 23 else 0)
                for i, r in enumerate(rows)), "Unexpected shot or hold")
    require(rows[23][28:30] == [6, 0] and rows[23][32:34] == ([0, 0] if leap else [1, 1]) and
            rows[24][32:34] == [0, 0] and rows[397][29] == 20 and rows[-1][29] == 24,
            "Changed attack or exit")
    raw = (folder / "release.bin").read_bytes()
    expected = {
        0: "d249d0c89cb003fffb9acee119d75c86c5a090e23f362523f537a470a27383ba",
        11: "dc9b204d9ca1c1b87537e6e3d2fc4a76a4629688690f2e132502888b4c9e41fe",
        15: "1060e9c6f5eb0a6a36cc5c37c12e8359ceaf13716e4ab1920350bfc9bffd0e9f",
    }[armor]
    require(sha256(raw).hexdigest() == expected, "Changed OAM or small effects")
    if armor == 11:
        from native_obj_order import unpack
        offset = (2230 - 2046) * 1536
        player = unpack(raw[offset:offset + 544])[60:76]
        require([sum(e.side // 8 for e in player if e.y <= y < e.y + e.side)
                 for y in range(151, 191)] == [1]*8 + [2]*8 + [4]*4 + [6]*4 + [7]*4 + [5]*4 + [8]*8,
                "Different equipped idle columns")

    seeds, screen = sha256(), sha256()
    quantize = bytes(x & 248 for x in range(256))
    # As in the power plant, the next counter edge supplies the completed
    # scanout. Stop before the room resumes and removes the empty meter.
    for r, next_row in zip(rows, rows[1:] + [trace[end-1]]):
        seeds.update(pack("<H", r[42]))
        with Image.open(folder / f"body-{next_row[0]}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            screen.update(im.tobytes().translate(quantize))
    expected_seed = ("6CF7B7F89F1ABCA1FF960E9A5AD7D63A307F3AB40D73DD2D650E11C5E25EDD82" if leap else
                     "4A566CEC0A1C18456215AE1F99AF0B91D9D54BA012B73DBE4A7144F2AE8D5EE4")
    require(seeds.hexdigest().upper() == expected_seed, "Different rematch random stream")
    value = screen.hexdigest().upper()
    expected = {
        0: "2D2412C529F74725438CEEC956C3449A9482F32FC783D3818C377E99E75E725C",
        11: "6BAABABC017517AD147A987DA77F09B70AA54A2A2DC60E81BF23D1B0646A719D",
        15: "5FDD09D3D2D0759E1DC837BE0F7EFCCADAAA28038869CFAD79082A406E5D08CF",
    }[armor]
    require(value == expected, f"Different rematch defeat: {value}")
    return value


def exit_reference(folder):
    """Continue with Right through the three gate rows and the next pool."""
    from PIL import Image

    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    require(len(trace) == 3150 and all(len(r) == 48 and r[0] == n and r[5] == 11 and
                                      r[6] == (2 if n < 2673 else 3)
                                      for n, r in enumerate(trace[2585:], 2586)), "Changed exit checkpoint")
    rows = [r for r in trace[2586:-1] if r[14] != trace[r[0] - 2][14]]
    require(len(rows) == 555 and rows[0][0] == 2594 and rows[-1][0] == 3149 and
            all(r[14] == (86 + i) % 256 for i, r in enumerate(rows)), "Changed exit holds")
    state, screen = sha256(), sha256()
    quantize = bytes(i & 248 for i in range(256))
    for r in rows:
        state.update(pack("<7i", r[42], r[14], 256 * r[7] + r[22], 256 * r[8] + r[23], r[11], r[12], r[16] & 127))
        with Image.open(folder / f"body-{r[0] + 1}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            screen.update(im.tobytes().translate(quantize))
    require(state.hexdigest().upper() == "1E77CE1310864833C963684B61342A7F923E5CD2BBF10A72E0D68A45C16085FC",
            "Different movement or camera after the rematch")
    value = screen.hexdigest().upper()
    require(value == "8539FE9E05833F710403C37DB8EB20ABD72A164E6931D6EC3617F1B75421348E",
            f"Different rematch exit: {value}")
    return value


def armor_reference(folder, armor):
    """The chest changes both the entrance and the first attack. Compare consecutive visits."""
    from PIL import Image
    trace = [list(map(int, line.split(","))) for line in (folder / "probe.csv").read_text().splitlines()]
    end = 2230 if armor & 4 else 2150
    require(len(trace) == end and all(len(r) == 49 and r[0] == n and r[5:7] == [11, 2] and r[48] == armor
                                     for n, r in enumerate(trace[730:], 731)), "Different equipment or route")
    # Count video fields without a player update separately on the
    # approach and during the room transfer. Equal final counters can
    # hide distinct delays, e.g. a helmet vs. arms and boots.
    approach = {6: [1129], 10: [1129], 11: [1129], 12: [1129], 13: [1129],
                14: [1129, 1132, 1134, 1139, 1143], 15: [1129, 1133, 1138]}
    entrance = 1606 if armor == 14 else 1604 if armor & 4 else 1607
    holds = [i + 1 for i in range(979, entrance + 4) if trace[i][14] == trace[i - 1][14]]
    require(holds == approach.get(armor, []) + list(range(entrance + 1, entrance + 5)),
            "Different player advances before FadeIn")
    visits, expected, picture = {
        1: (100, "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
            "25F4298653B9AA4D00C700945EDC75B9A71EDB391133F403170DB52C8F3E601E"),
        2: (100, "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
            "E957BA1FE273068E173597304BC06EC2A3397A4D5287FD01FB2BE9EB9A7A5448"),
        3: (100, "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
            "94CBF54CBF6753DA7870071E3F3122B3521079F5044369061BA88E5C05BECB90"),
        4: (176, "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
            "F35173C83702EAFCF1A9A88974326C40269F81BEF249BD54E644F5185B68FF80"),
        5: (176, "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
            "04C02C929B87F5A881D4CBE88C40CDCB7A3111C86ECB77E5BEA640EFA33209A1"),
        6: (176, "68A4D5642A73CCAAB6887772AD887D84002E9B7B4BB28016F7EC46ABA44DB0F0",
            "AAAAFE355908C64F44FD2E897FCEB608E6EB41D48F543306D0CC3312A2D98D81"),
        7: (176, "069A82173327CB34218FFCC44867BF27381D1D0A741A839C6DB03EFA9D612B8A",
            "F9B02CC47269218B888C28258DE5286DEBE8408FA53A1718B727686FDE392D15"),
        8: (100, "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
            "C5D0EC52270E038C798675CD8F6F437A0E2C850D557EAB61115F71B490F55B87"),
        9: (100, "40546642B0986D7F3FCC82E87A7999FE39EE5785B2413D5D43365F2CA1A2190E",
            "325645C7A55ECD4375272B14F1ED58C6A647C018C807AD2C8827E7D6C6E0D053"),
        10: (100, "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
            "C1A1BB15957E74EC56B7DAA6B0F4FB5810BCB9A881ED5E49682BFA4E6DFCEAAC"),
        11: (100, "B3BDDFE9B9880C079DA48111B709C08F39CAA2025543C67382016A887DCA863B",
            "64CD6A45B129954A30822F5BA0F865E9BDB20424A1FB12585B823C56F6D872B0"),
        12: (176, "2A113D68BBFF96F5604FF068A9B5FC9AC4C629FD999A144279BDD0EB54E8CF61",
            "4089118B3C3223161734CF4F57249264FD34747EFD7A948AD9F0421E13B8C906"),
        13: (176, "2A113D68BBFF96F5604FF068A9B5FC9AC4C629FD999A144279BDD0EB54E8CF61",
            "13E855245B05FC11812429450C3D3BA572D3589A0A53F21F9CC634CA04851051"),
        14: (177, "BBEB0E964A4E434F3EAFD07177FB3073F9842ED32C750E91D4D065117D8BC6A2",
            "AD3EEA7134D985CB669EDADBED96D8FF18271F343AA77C595C614D536B994C3F"),
        15: (177, "79ED183D21BFF1271D1B63861B8CC36A0176B6112811C090EB7270C399228CDD",
            "1A4A085FD7CBA083CFFDD8002BEE0D90A53E9EA9C1CEF16E3089E67187665EC6"),
    }[armor]
    data = (folder / "release.bin").read_bytes()
    require(len(data) == (end - 2049) * 704, "Incomplete OAM or player records")
    # n2053 is an idle display on all 15 routes. The helmet changes
    # the names but keeps the same geometry. Concatenating these vectors
    # for $1F99 = 1..15 gives the digest checked by X1MandrillStageTests.
    from native_obj_order import unpack
    player = [e for e in unpack(data[704*3:704*3+544])
              if e.slot >= 12 and e.attr & 14 == 2 and 0 <= e.x < 48 and 145 <= e.y < 200]
    columns = "".join(str(sum(e.side // 8 for e in player if e.y <= y < e.y + e.side))
                      for y in range(151, 191))
    require(columns == (
        "1111111122222222444444443333333344444444",
        "1111111122222222444466665555333344444444",
        "1111111122222234666666654444443344444444",
        "1111111122222234666688876666443344444444",
        "1111111122222222444444445555555588888888",
        "1111111122222222444466667777555588888888",
        "1111111122222234666666656666665588888888",
        "1111111122222234666688878888665588888888",
    )[armor >> 1], "Unexpected idle OBJ layout")
    if armor == 4:
        # n2108 leaves the recoil against the wall. The action lock
        # outlasts the impact and prevents a second request for $36.
        def field(n, offset):
            return data[(n - 2050) * 704 + 544 + offset]
        require(field(2108, 0x5E) == 6 and all(field(n, 2) == 0 and field(n, 0x8A) == 8
                for n in range(2108, 2169)) and field(2169, 0x8A) == 0, "Different post-hit protection")
    state, screen = sha256(), sha256()
    quantize = bytes(i & 248 for i in range(256))
    for r in trace[2049:2049 + visits]:
        state.update(pack("<8i", r[42], r[14], r[7] * 256 + r[22], r[8] * 256 + r[23],
                          r[16] & 127, r[31], r[19], r[20]))
        with Image.open(folder / f"body-{r[0] + 1}.png") as im:
            require(im.size == (256, 224) and im.mode == "RGB", "Unexpected Snes9x format")
            screen.update(im.tobytes().translate(quantize))
    require(state.hexdigest().upper() == expected, "Different armored contact route")
    require(screen.hexdigest().upper() == picture, "Different equipped recoil")
    return expected


def compare(root, left, plant, defeat=False, rematch=False, approach=False, armor=0, leaving=False):
    normal, paused = root / "normal", root / "paused"
    require((normal / "probe.csv").read_bytes() == (paused / "probe.csv").read_bytes(),
            "Different WRAM traces")
    if approach:
        rows = [list(map(int, line.split(","))) for line in (normal / "probe.csv").read_text().splitlines()]
        require(len(rows) == 1352 and all(r[0] == n and r[5:7] == [11, 2] and len(r) == 54
                                        for n, r in enumerate(rows[1121:], 1122)), "Different approach")
        axes = sha256()
        for r in rows[1115:]:
            for slot, (x, y) in zip((0x1428, 0x1468), (r[-4:-2], r[-2:])):
                if x >= 0:
                    axes.update(pack("<4i", r[0], slot, x, y))
        require(axes.hexdigest().upper() == "0BCF398D06CBA69186AC877B2014FFD53577D059D9699CD9A99CD21C9311B47F",
                "Different pickaxe trajectories")
        digest = sha256()
        for r in rows[1121:]:
            digest.update(pack("<5i", 256 * r[7] + r[22], 256 * r[8] + r[23], r[16], *r[48:50]))
        value = digest.hexdigest().upper()
        require(value == "D89ADDDF2FE268685D3AD503251DB1844322CA3EBA95D9763B7C0AF559AE2C0C",
                f"Changed Rush Roader approach: {value}")
        return value
    frames = (*range(1890, 2121), *range(2472, 2596)) if plant else range(2459, 2524)
    if rematch:
        frames = range(2046, 2588) if defeat else range(1612, 2231)
        if leaving:
            frames = range(2587, 3151)
        elif armor and defeat:
            frames = range(2043, 2671) if armor == 15 else range(2046, 2621)
        elif armor:
            frames = range(2050, 2231 if armor & 4 else 2151)
        require((normal / "release.bin").read_bytes() == (paused / "release.bin").read_bytes(),
                "Different rematch records")
    elif defeat:
        frames = range(2362, 2880)
        require((normal / "defeat.bin").read_bytes() == (paused / "defeat.bin").read_bytes(),
                "Different power plant palettes")
    for n in frames:
        name = f"body-{n}.png"
        require((normal / name).read_bytes() == (paused / name).read_bytes(), f"Different display at {n}")
    if leaving:
        return exit_reference(normal)
    if armor and defeat:
        return rematch_defeat_reference(normal, armor)
    if armor:
        return armor_reference(normal, armor)
    if rematch:
        return rematch_defeat_reference(normal) if defeat else rematch_reference(normal)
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
    route.add_argument("--rematch-defeat", action="store_true",
                       help="Reach the rematch from checkpoint 2 and land a lethal lemon during the discharge")
    route.add_argument("--rematch-equipped-defeat", action="store_true",
                       help="Repeat the same lethal shot with the helmet, arms and boots")
    route.add_argument("--rematch-full-defeat", action="store_true",
                       help="Land the first shot during the leap with the complete X1 suit")
    route.add_argument("--rematch-exit", action="store_true",
                       help="Continue through the fortress gate to CP3 and the pool")
    route.add_argument("--rematch-armor", type=int, choices=range(1, 16), default=0,
                       help="Set the X1 equipment byte at CP2 and check the first Mandrill attack")
    route.add_argument("--mandrill-rematch", action="store_true", help="Walk from fortress CP2 to Mandrill")
    route.add_argument("--fortress-approach", action="store_true", help="Check both hits before the rematch door")
    route.add_argument("--left", action="store_true", help="Turn around before Mammoth lands")
    parser.add_argument("--verify", action="store_true", help="Check an existing pair without launching an emulator")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    args = parser.parse_args()
    if args.rematch_equipped_defeat or args.rematch_full_defeat:
        args.rematch_armor = 15 if args.rematch_full_defeat else 11
        args.rematch_defeat = True
    defeat = args.mandrill_defeat or args.rematch_defeat or args.rematch_exit
    rematch = args.mandrill_rematch or args.rematch_defeat or args.rematch_exit or bool(args.rematch_armor)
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
            script = script.replace("@DEFEAT@", str(defeat).lower())
            script = script.replace("@EXIT@", str(args.rematch_exit).lower())
            script = script.replace("@REMATCH@", str(rematch or args.fortress_approach).lower())
            script = script.replace("@ARMOR@", str(args.rematch_armor))
            script = script.replace("@APPROACH@", str(args.fortress_approach).lower())
            script = script.replace("@PAUSED@", str(mode == "paused").lower())
            capture(folder, args.emulator.resolve(), None, args.rom.resolve(), None, "X1", "normal", 450,
                    script_text=script, x11_shm=False)
    print(compare(root, args.left, args.mandrill, defeat,
                  rematch, args.fortress_approach, args.rematch_armor, args.rematch_exit))


if __name__ == "__main__":
    main()
