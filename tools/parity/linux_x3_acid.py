"""Observe X3 USA Toxic Seahorse $57 on an isolated BSNESv115+ core."""
import csv
from hashlib import sha256

from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_boss_trace import BossTrace, MODES

FIRST, LAST = 1740, 2570
SITES = (
    0x009ABC, 0x13E493, 0x13E621, 0x13E942, 0x39A559, 0x39A7C4, 0x39A816,
    0x39A83E, 0x39A938, 0x39A9AD, 0x39A9EA, 0x39AA37, 0x02F2CE, 0x02F35B,
)
TRACE = BossTrace(
    "Seahorse", FIRST, LAST, SITES,
    setup=" local applied,lowered=false,false\n",
    visit=r"""   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,4,"WRAM")
    memory.write_u8(0x1FB5,2,"WRAM")
    applied=true
   elseif a==0x13E621 then
    local d=emu.getregisters().D
    assert(b(d+10)==0x57 and b(d+0x27)%128==32 and not lowered)
    lowered=true
    memory.write_u8(d+0x27,12,"WRAM")
   end
   if now>=@FIRST@ or a==0x13E621 or a==0x9ABC then
""",
    buttons=r"""  joypad.set({Start=n==636 or n==720,Right=n>=1180 and w(0x1E5D)<6144,Left=false,
    B=false,Y=false,A=false,Up=false,Down=false},1)
""",
    check=" assert(applied and lowered)\n",
    extra=r"""   if (n%40)==0 then
    local vr=assert(io.open(out.."vram-"..n..".bin","wb"))
    local vb=memory.read_bytes_as_array(0x8000,32768,"VRAM")
    local j=vb[0]~=nil and 0 or 1
    for p=j,32767+j,256 do vr:write(string.char(table.unpack(vb,p,p+255)))end
    vr:close()
   end
""",
)
script = TRACE.script
capture = TRACE.capture
compare = TRACE.compare


def check_room(root):
    """Follow each actual impact from $39:A9EA through the $1818 pool into OAM."""
    data = (root / "low.bin").read_bytes()
    size = 8192 + 512 + 544
    require(len(data) == size * (LAST - FIRST + 1), "Missing memory record")

    def sample(n):
        return memoryview(data)[(n - FIRST) * size:(n - FIRST + 1) * size]

    def u16(row, at):
        return int.from_bytes(row[at:at + 2], "little")

    def objects(n):
        table = sample(n)[8704:]
        for i in range(128):
            x, y, lo, flags = table[4 * i:4 * i + 4]
            high = table[512 + i // 4] >> (i % 4 * 2)
            yield (x - (high & 1) * 256, y, lo + ((flags & 1) << 8),
                   flags >> 1 & 7, flags >> 4 & 3, flags >> 6, 16 if high & 2 else 8)

    with (root / "calls.csv").open() as f:
        calls = [{k: int(v) for k, v in row.items()} for row in csv.DictReader(f)]
    hits = [r for r in calls if r["pc"] == 0x39A9EA]
    require([(r["n"], r["d"], r["xp"]) for r in hits] == [
        (1945, 0x1318, 6230), (1945, 0x1358, 6230), (1981, 0x1318, 6276),
        (1981, 0x1358, 6177), (2018, 0x1318, 6322), (2055, 0x1318, 6368)], "Wrong landings")
    require(sample(1782)[0xD3F] == 32 and sample(1783)[0xD3F] == 12, "HP setup")
    for n in range(1880, 2081, 40):
        vram = (root / f"vram-{n}.bin").read_bytes()
        require(len(vram) == 32768 and sha256(vram[0x5000:0x6000]).hexdigest() ==
                "a4945249baa18d669f4ee101afc9eeade4317966822462ba10b950a695aacce9", f"OBJ tiles at {n}")
    # The same three writes use different scratch values on descending wall
    # contact, after hitting X and on ascending wall contact.
    for n, slot, x, y in ((1927, 0x1858, 6169, 1161), (1983, 0x1958, 6177, 1190),
                          (2063, 0x18B8, 6374, 2359)):
        for i, offset in enumerate((0, 4, -4)):
            a = slot + 32 * i
            state = sample(n)
            require(state[a] and state[a + 10] == 16 and
                    (u16(state, a + 5), u16(state, a + 8)) == (x + offset, y), f"Scratch Y at {n}")
    sequence = [3] * 5 + [4] * 5 + [5] * 5 + [6] * 3 + [7] * 3 + [31] * 3
    for r in hits:
        n, x, s = r["n"], r["xp"], r["x"]
        row = sample(n)
        require((u16(row, 0x1E5D), u16(row, 0x1E60)) == (6144, 1024), "Wrong viewport")
        require(r["yp"] == 1215 and u16(row, r["d"] + 8) == 1206, f"Contact at {n}")
        require(sha256(row[8512:8544]).hexdigest() ==
                "6b67c0e8b09c40419bb39d43d537c83b204695687c4421430114e45d616ce9fe", f"OBJ row 2 at {n}")
        for i, image in enumerate((7, 7, 8, 8, 8, 9)):
            state = sample(n + i)
            require(state[s] and (u16(state, s + 5), u16(state, s + 8)) == (x, 1211) and
                    tuple(state[s + k] for k in (10, 17, 18, 22, 23)) == (16, 0xBB, 2, 0x93, image | 128),
                    f"Inverted splash at {n}+{i}")
        require(not sample(n + 6)[s], "Splash release")
        # The next PPU sample contains the just-submitted group.
        require((x - 6144 - 15, 179, 0x17B, 5, 3, 2, 8) in objects(n + 1), "Splash OAM")
        for j, dx in enumerate((0, 4, -4)):
            a = s - 96 + 32 * j
            speed = u16(row, a + 28)
            require(256 <= speed < 512 and u16(row, a + 5) == x + dx, f"Spray at {n}")
            start = 1215 * 256 + row[a + 7]
            for i, image in enumerate([3] + sequence):
                state = sample(n + i)
                require(state[a] and state[a + 22] == 0x17 and state[a + 23] == (image | 128) and
                        256 * u16(state, a + 8) + state[a + 7] == start - i * speed, f"Spray {a:#x} at {n}+{i}")
            require(not sample(n + 25)[a], "Spray release")
            px = x + dx - 6144 - 4
            py = (start - speed) // 256 - 1024 - 4
            require((px, py, 0xA8, 2, 2, (row[a + 17] >> 6) & 1, 8) in objects(n + 2), "Spray OAM")
    return {"landings": len(hits), "sprays": 3 * len(hits), "first": hits[0]["n"], "last": hits[-1]["n"]}


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
