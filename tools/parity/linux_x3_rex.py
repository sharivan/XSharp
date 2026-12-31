"""Observe X3 USA Doppler I $51 on an isolated BSNESv115+ core."""
from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_boss_trace import BossTrace, MODES

FIRST, LAST = 1180, 2460
SITES = (
    0x009ABC, 0x00A1FF, 0x00E5CB, 0x00E5EA, 0x00E5FF, 0x01E0F1, 0x01E137,
    0x01E167, 0x01E182, 0x01E18F, 0x01E22C, 0x39C030, 0x04D0E8, 0x04936E,
    0x3CCA25, 0x3CCB29, 0x3CCB47, 0x3CCB74, 0x01D390, 0x01D3B2, 0x03B077,
    0x03B0DC, 0x03B133, 0x03B176, 0x03B193, 0x03B1A5, 0x3CB4CD,
)
TRACE = BossTrace(
    "Rex", FIRST, LAST, SITES,
    setup=" local applied=false\n",
    visit=r"""   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,10,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,0,"WRAM")
    applied=true
   end
   if applied then
    local function set(addr,v)memory.write_u16_le(addr,v,"WRAM")end
    if a==0xA1FF then
     memory.write_u8(0x1F18,3,"WRAM")
     memory.write_u8(0x1F1A,1,"WRAM")
    elseif a==0xE5CB then
     for _,addr in ipairs({0x1E5D,0x1E7A,0xB5,0x1E66,0x1E68,0x1E6E,0x1E70})do set(addr,2304)end
     for _,addr in ipairs({0x1E60,0x1E7C,0xB7,0x1E6A,0x1E78,0x1E6C,0x1E7E})do set(addr,512)end
     for _,addr in ipairs({0x1E9D,0x1EBA,0xB9})do set(addr,1280)end
     for _,addr in ipairs({0x1EA0,0x1EBC,0xBB})do set(addr,1536)end
     set(0x1EA2,384)
     set(0x1EA4,768)
    elseif a==0xE5EA then
     set(0x09DD,2512)
     set(0x09E0,480)
    elseif a==0xE5FF and now<1230 then
     set(0x1E6A,512)
     set(0x1E78,512)
    end
   end
   if now>=@FIRST@ or a==0xA1FF or a==0xE5CB or a==0xE5EA or a==0x9ABC then
""",
    buttons=r"""  joypad.set({Start=n==636 or n==720,Right=n>=1230 and w(0x1E5D)<2560,Left=false,
    B=n>=1530 and n%6<2,Y=n>=2200 and n%24<3,A=false,Up=false,Down=false},1)
""",
    check=" assert(applied)\n",
)
script = TRACE.script
capture = TRACE.capture
compare = TRACE.compare


def check_room(root):
    """Check the item, player and two enemy records on their own visits."""
    data = (root / "low.bin").read_bytes()
    size = 8192 + 512 + 544
    require(len(data) == size * (LAST - FIRST + 1), "Missing memory record")

    def sample(n):
        return memoryview(data)[(n - FIRST) * size:(n - FIRST + 1) * size]

    for n, mode, action, request, x, sub, speed, left in (
            (1246, 2, 4, 0, 2532, 40, 376, 2304),
            (1247, 4, 4, 0x98, 2533, 160, 376, 2304),
            (1248, 6, 24, 0x9C, 2533, 160, 116, 2304),
            (1249, 6, 28, 0, 2534, 20, 116, 2306),
            (1250, 6, 28, 0, 2534, 136, 116, 2309),
            (1365, 6, 28, 0, 2586, 164, 116, 2560),
            (1366, 8, 28, 0x9E, 2587, 24, 116, 2560),
            (1367, 8, 30, 0, 2587, 24, 0, 2560),
            (1447, 8, 30, 0, 2587, 24, 0, 2560),
            (1448, 0, 30, 0x9E, 2587, 24, 376, 2560)):
        row = sample(n)

        def word(addr):
            return int.from_bytes(row[addr:addr + 2], "little")

        actual = (row[0x1519], row[0x9DA], row[0xA7B], word(0x9DD), row[0x9DC], word(0x9F2), word(0x1E5D))
        require(actual == (mode, action, request, x, sub, speed, left), f"Crossing at {n}: {actual}")

    n = 1366
    for image, duration in ((8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
                            (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)):
        for _ in range(duration):
            require(sample(n)[0x1519] == 8 and sample(n)[0x152F] & 127 == image, f"Closing image at {n}")
            n += 1
    require(n == 1448 and sample(n)[0xD1A] == 2 and sample(n)[0xD2B] == 8, "Late actor handoff")
    for n, step, image in ((1770, 2, 60), (1786, 4, 61), (1794, 6, 0), (2226, 8, 0),
                           (2227, 10, 3), (2293, 12, 8)):
        row = sample(n)
        require(row[0xCCA] == step and row[0xCDF] & 127 == image, f"Partner state at {n}")
    for n in range(2314, 2377):
        row = sample(n)
        flash = n == 2315 or (2315 < n < 2375 and n % 4 < 2)
        require(row[0xD4F] == (max(0, 2375 - n) if n >= 2315 else 0), f"Damage timer at {n}")
        require((row[0xD29] & 14, row[0x1829] & 14) == ((0, 2) if flash else (8, 10)),
                f"Pilot selector at {n}")
    return {"admission": 1247, "closing": 1366, "start": 1448, "first_message": 1794, "damage": 2315}


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
