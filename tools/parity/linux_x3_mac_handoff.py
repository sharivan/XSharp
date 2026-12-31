"""Capture the X3 opening-stage handoff after a single CP1 selection.

The title dispatch is the only write. From that point the route is pad
input, including both dialogue windows. Use a private folder per mode.
"""
import csv
from hashlib import sha256
from struct import unpack_from

from linux_movie_audit import require
from linux_x3_boss_trace import BossTrace, OBJ_UPLOADS

FIRST, LAST = 3050, 5700
SITES = (0x009ABC, 0x00856D, 0x0084BC, 0x01802B, 0x03AAE9, 0x03AB59,
         0x03AB8D, 0x03ABBB, 0x03ABDA, 0x03ABF2, 0x03AC26, 0x03AC2D,
         0x3FE4A1, 0x03AC57, 0x03AC7C, 0x03ACB6, 0x03ACCE, 0x03ACDC,
         0x03ACF5, 0x08B972, 0x04A63C, 0x04A68A, 0x04B8F4, 0x04B967)
TRACE = BossTrace("IntroMac", FIRST, LAST, SITES,
    setup=" local applied,zero=false,nil\n",
    visit=r"""   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FB5,1,"WRAM")
    applied=true
   end
   if a==0x8B972 then zero=now end
   if now>=810 then
""",
    buttons=r"""  local x,y=w(0x09DD),w(0x09E0)
  local flight=n>=1090 and zero==nil
  local t=zero and n-zero or -1
  local jump=(x>2810 and x<3344 or x>3600 and x<3740) and n%51<21 or (x>=3817 and x<3876)
  local descend=flight and (x>=3495 and x<3510 and y<1312 or x>=4295 and x<4310 and y<1568)
  local back=flight and y>=1312 and y<1410 and x>3383 and x<3560 or flight and y>=1568 and y<1650 and x>4176
  local ascend=t>280 and x>=5431 and x<5442
  joypad.set({Start=n==636 or n==720,Right=flight and x<4460 and not descend and not back or t>280 and not ascend,Left=back,
    B=flight and not descend and not back and ((x<3730 or x>3890 and x<4210 and y<1568) and b(0x1F3F)>=128 and n%6<2 or jump),
    Y=flight and not descend and x<4350 and y<1568 and n%16<7 or t>=1 and t<=160 or t==185 or t==210,
    A=flight and x>4350 and y>1650 and b(0x1F3F)>=128 and n%8<4,Up=ascend,Down=descend},1)
""",
    check=" assert(applied)\n",
    extra=OBJ_UPLOADS)


def check_room(root):
    raw = (root / "low.bin").read_bytes()
    width = 8192 + 512 + 544
    require(len(raw) == width * (LAST - FIRST + 1), "Incomplete capture")

    def frame(t):
        offset = (t - FIRST) * width
        return memoryview(raw)[offset:offset + width]

    def word(page, i):
        return unpack_from("<H", page, i)[0]

    def point(page, i):
        return word(page, i + 5), word(page, i + 8)

    with (root / "calls.csv").open() as stream:
        events = [(int(row["n"]), int(row["pc"]), int(row["a"]) & 255)
                  for row in csv.DictReader(stream) if int(row["n"]) >= FIRST]
    audio = [(n, pc, a) for n, pc, a in events if pc in (0x00856D, 0x0084BC)]
    require(audio == [(4624, 0x00856D, 0xF6), (4624, 0x00856D, 0xF1), (5011, 0x0084BC, 0x31)],
            f"Unexpected audio commands {audio}")
    release = [pc for n, pc, _ in events if n == 5011 and pc in (0x03ACF5, 0x08B972, 0x0084BC)]
    require(release == [0x03ACF5, 0x08B972, 0x0084BC], "Song before control release")
    for n in range(3555, 5012):
        page = frame(n)
        shake = 3 if 4899 <= n <= 4927 and n % 2 else 0
        require((word(page, 0x1E5D), word(page, 0x1E60)) == (4384, 1536 + shake), f"Capture camera at {n}")
        require(word(page, 0x1E6A) == word(page, 0x1E6C) == 1536, f"Vertical limits at {n}")
    require(word(frame(5011), 0x1E70) == 5376, "Release bound")
    fixed = 0x0CC8
    transitions = []
    for n in range(3555, 5011):
        step = frame(n)[fixed + 2]
        if not transitions or step != transitions[-1][1]:
            transitions.append((n, step))
    require(transitions == list(zip((3555, 3556, 3575, 3695, 4219, 4298, 4358, 4478, 4503, 4589,
                                      4769, 4770, 4928, 4929, 4930, 4950, 5010), range(0, 34, 2))),
            f"Unexpected fixed actor clock {transitions}")
    require(frame(5010)[fixed] == 1 and frame(5011)[fixed] == 0, "Fixed slot retained")
    require(frame(4928)[0x1FFF] == 0 and frame(4929)[0x1FFF] == 2, "Wrong character switch")
    require(frame(4357)[0x1F22] == 0 and frame(4358)[0x1F22] == 4 and frame(4929)[0x1F22] == 0,
            "Missing HUD transition")
    for n in range(4358, 4929):
        require(frame(n)[0x1F22] == 4, f"Visible health while carried at {n}")
    for n in range(4929, 5012):
        page = frame(n)
        t, actor = n - 4929, 0x09D8
        require(page[0x90] == (3 if 1 <= t <= 17 else 0), f"Transfer priority at {n}")
        require(page[0x40] == (2 if 1 <= t < 20 else 0), f"Object reader at {n}")
        require(page[actor + 17] == 0x62 and page[0x1F22] == 0, f"Zero direction or HUD at {n}")
        travel = 39 + sum(64 * min(i, 23) for i in range(1, min(t, 42) + 1))
        require(point(page, actor) == (4464, 1520 + travel // 256 if t < 42 else 1703) and
                page[actor + 7] == travel % 256, f"Fall at {n}")
        speed = min(t, 22) * 64 if t < 82 else 0
        require(-word(page, actor + 28) & 65535 == speed, f"Stored velocity at {n}")
        require(bool(page[actor + 43] & 4) == (t >= 42), f"Landing at {n}")
    require(frame(4950)[0x50] == 2, "Missing background request")
    images = bytearray()
    for n in range(3575, 4358):
        page = frame(n)
        shock = word(page, fixed + 63)
        require(shock == 0x1858 and page[shock] == 1 and page[shock + 22] == 0x8C, f"Shock slot at {n}")
        require(page[shock + 3] == 1 - ((n - 3575) // 3 % 2), f"Spark at {n}")
        require(point(page, shock) == point(page, fixed) == (4415, 1711), f"Stun position at {n}")
        require(page[fixed + 17] == 0x62, f"Captured facing at {n}")
        require(page[shock + 23] & 127 == 16 + (n - 3575) // 3 % 3, f"Spark image at {n}")
        images.append(page[shock + 23] & 127)
    require(frame(4358)[0x1858] == 0, "Shock survived attachment")
    for n in range(4219, 4589):
        page = frame(n)
        hook = word(page, fixed + 65)
        require(hook == 0x18B8 and page[hook] == 1 and page[hook + 22] == 0x46, f"Holder at {n}")
        require(page[hook + 17] == 0x2F, f"Holder attribute at {n}")
        x, y = point(page, fixed)
        expected = (max(4412, 4640 - 4 * (n - 4219)), min(1679, 1600 + n - 4219))
        if n > 4478:
            expected = (x, y - 32)
        require(point(page, hook) == expected, f"Holder position at {n}")
        cell = (6 + (n - 4219) // 2 % 2 if n < 4358 else
                (0, 4, 1, 5, 2, 6, 3, 7)[(n - 4358) // 2 % 8])
        require(page[hook + 23] & 127 == cell, f"Holder image at {n}")
        images.append(page[hook + 23] & 127)
    require(frame(4589)[0x18B8] == 0, "Dangling carrier")
    digest = sha256(images).hexdigest()
    require(digest == "65437ba75169e17b034a6e9b331ff1a4c549514d9cc537e64a78a9f54411bfec", "Effect clocks")
    return dict(effects=digest, shock=783, holder=370, commands=audio)


if __name__ == "__main__":
    TRACE.main(__doc__, check_room)
