"""Optional B160 clean Game Start under Linux BizHawk. Only command and count telemetry."""
import argparse
from collections import Counter
from itertools import groupby
from pathlib import Path

import linux_movie_audit as audit
import linux_probe_series as series
from linux_x2_water import private
import native_obj_order as obj
from native_x2_intro_first import ANGLES, BIKE, BODY, EXTENT, INITIAL, PLAYER, SECOND

require = audit.require
BASE = 1176


LUA = r"""-- ENG field B160. Begin at power-on with no movie and no save state.
-- Use only from x2_intro_first_objects.py with a fresh private workspace.
local out = [[@ROOT@/]]
local function main()
 client.SetSoundOn(false)
 client.pause()
 client.speedmode(100)
 assert(client.getversion()=="2.11" and emu.getsystemid()=="SNES")
 assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
 assert(not movie.isloaded() and emu.framecount()==0)
 local cfg=client.getconfig()
 assert(cfg.PreferredCores["SNES"]=="BSNESv115+")
 for k,n in pairs({WRAM=131072, OAM=544, VRAM=65536}) do assert(memory.getmemorydomainsize(k)==n) end
 local records=assert(io.open(out.."actors.csv","w"))
 local clock=assert(io.open(out.."clock.csv","w"))
 local pieces=assert(io.open(out.."pieces.csv","w"))
 local marks=assert(io.open(out.."marks.csv","w"))
 local ink=assert(io.open(out.."ink.csv","w"))
 local budget=assert(io.open(out.."budget.csv","w"))
 local packed=assert(io.open(out.."packed.csv","w"))
 local function line(stream,...) stream:write(table.concat({...},","),"\n") end
 local function b(a) return memory.read_u8(a,"WRAM") end
 local function w(a) return memory.read_u16_le(a,"WRAM") end
 local function active() return b(0xD0)==2 and b(0xD1)==4 and b(0x1FAD)==0 end
 local ports={}
 for _,base in ipairs({0,0x030000,0x060000,0x070000,0x080000}) do
  for _,reg in ipairs({0x2100,0x2101,0x2103,0x2105,0x212C,0x212D,0x212E,0x212F,0x2130,0x2131}) do
   local key=event.on_bus_write(function(a,v) ports[a & 65535]=v & 255 end,base+reg,"Display register "..(base+reg),"System Bus")
   assert(key and #key>1)
  end
 end
 local function actor(f,slot,kind)
  line(records,f,slot,kind,b(slot),b(slot+1),b(slot+2),b(slot+3),b(slot+4),w(slot+5),b(slot+7),w(slot+8),
    b(slot+10),b(slot+11),b(slot+12),b(slot+14),b(slot+15),b(slot+17),b(slot+18),b(slot+19),w(slot+20),
    b(slot+22),b(slot+23),b(slot+24),b(slot+25),w(slot+26),w(slot+28))
 end
 local function mark(site)
   local key=event.on_bus_exec(function()
     if not active() then return end
     local d,x,y=emu.getregister("D"),emu.getregister("X"),emu.getregister("Y")
     local f=emu.framecount()+1
     if site==0x00D42A then
       line(packed,f,x,w(x+5),w(x+8),b(x+17),b(x+22),b(x+23),b(x+24),w(0x1E5D),w(0x1E60))
     end
     line(marks,f,site,d,x,y,b(0x09CC),b(0xD2),w(0x1E5D),w(0x09DD),w(0x9E0),b(0x1F53),b(0x0D55))
   end,site,"Arrival "..site,"System Bus")
   assert(key and #key>1)
 end
 for _,site in ipairs({0x0098B7,0x00CEAB,0x00D25A,0x00D42A,0x00D29D,0x038D9C,0x038E44,0x2AF6B8,0x01EABF,0x01EB05,0x03EB8C,0x03EB88,0x2AF6C3,0x089556,0x08A89D}) do mark(site) end
 -- Resolve only counts of opaque pixels and unoccluded OBJ pixels. No color
 -- values, masks, VRAM, OAM dumps or screenshots are retained.
 local inspect={}
 for _,n in ipairs({1178,1180,1200,1300,1641,1642,1650,1704,1705,1709,1713,1731,1732,1733,1734,1747,1748,
                     1781,1782,1783,1784,1786,1788,1790,1792,1794,1796,1798,1800,1802,1804,1814,1822,
                     1867,1909,1910,1911}) do inspect[n]=true end
 local function oam(f)
    local data=memory.read_bytes_as_array(0,544,"OAM")
    local k=data[0]~=nil and 0 or 1
    local claimed,n,t={}, {}, {}
    local v,zero=nil,nil
    if inspect[f] then
      v=memory.read_bytes_as_array(0xC000,16384,"VRAM")
      zero=v[0]~=nil and 0 or 1
    end
    for s=0,127 do
      local low=k+4*s
      local flags=(data[k+512+(s>>2)] >> (2*(s&3))) & 3
      local x=data[low]-((flags&1)<<8)
      local y,tile,attr,side=data[low+1],data[low+2],data[low+3],8<<(flags>>1)
      local visible=x+side>0 and (y<224 or y+side>256)
      if visible or (f>=1046 and f<=1054 and s>=16 and s<21) then
        line(pieces,f,s,x,y,tile,attr,side)
      end
      if v then
        local covered,front=0,0
        for dy=0,side-1 do
          local row=(y+dy) & 255
          if row<224 then
            n[row]=(n[row] or 0)+1
            t[row]=(t[row] or 0)+(side>>3)
            if visible then
              local iy=(attr & 128)~=0 and side-1-dy or dy
              for dx=math.max(0,-x),math.min(side-1,255-x) do
                local ix=(attr & 64)~=0 and side-1-dx or dx
                local c=((tile & 15)+(ix>>3)) & 15
                local r=((tile>>4)+(iy>>3)) & 15
                local a=zero+8192*(attr & 1)+(r*16+c)*32+(iy & 7)*2
                local mask=128>>(ix & 7)
                if ((v[a] | v[a+1] | v[a+16] | v[a+17]) & mask)~=0 then
                  local key=row*256+x+dx
                  covered=covered+1
                  if not claimed[key] then claimed[key]=true front=front+1 end
                end
              end
            end
          end
        end
        if visible then line(ink,f,s,covered,front) end
      end
    end
    if v then
      for y=0,223 do if n[y] then line(budget,f,y,n[y],t[y]) end end
    end
 end
 local function sample(f,pad)
   assert(emu.framecount()==f and not client.GetSoundOn() and not client.isturbo() and not client.isseeking())
   assert(cfg.ClockThrottle and cfg.SpeedPercent==100 and not cfg.Unthrottled and cfg.FrameSkip==0)
   line(clock,f,pad and 1 or 0,emu.islagged() and 1 or 0,b(0xD0),b(0xD1),b(0xD2),b(0xD3),b(0x9CB),b(0x9CC),
     b(0x1FAD),b(0x1FB4),b(0x1FD0),b(0x9DA),b(0x9DB),w(0x9DD),w(0x9E0),w(0x1E5D),w(0x1E60),
     b(0x1F53),b(0xD55),b(0x0A7B),b(0xB4),ports[0x2100] or -1,ports[0x2101] or -1,
     ports[0x2103] or -1,ports[0x2105] or -1,ports[0x212C] or -1,ports[0x212D] or -1,
     ports[0x212E] or -1,ports[0x212F] or -1,ports[0x2130] or -1,ports[0x2131] or -1)
   if active() and b(0xD2)>=2 then
     for _,slot in ipairs({0x09D8,0x0D18,0x1838,0x1858,0x1CF8}) do actor(f,slot,0) end
     for slot=0x1818,0x1CD8,32 do if b(slot)~=0 and b(slot+10)==10 then actor(f,slot,1) end end
     oam(f)
   end
   if f%60==0 then clock:flush() records:flush() pieces:flush() marks:flush() end
 end
 local entered,release=false,nil
 client.unpause()
 for i=1,4000 do
   local pad=not entered and i%90<2
   joypad.set({Start=pad},1)
   emu.frameadvance()
   sample(i,pad)
   if active() and b(0xD2)==2 then entered=true end
   if entered and active() and b(0xD2)==4 and not release then release=i end
   if release and i>=release+780 then break end
 end
 client.pause()
 records:close() clock:close() pieces:close() marks:close()
 ink:close() budget:close() packed:close()
 assert(release,"No native opening")
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def script(folder):
    root = str(folder)
    require("]]" not in root and "\n" not in root and "\r" not in root, "Choose a simple directory name")
    return LUA.replace("@ROOT@", root)


def grouped(folder, key):
    with (folder/(key+".csv")).open("r", encoding="ascii") as stream:
        values = [tuple(map(int, line.split(","))) for line in stream]
    require(all(a[0] <= b[0] for a, b in zip(values, values[1:])), "Out of order "+key)
    return {frame: tuple(chunk) for frame, chunk in groupby(values, lambda r: r[0])}


def check(folder, image):
    """Project each accepted source in call order. Never use OAM to order the actors."""
    series.check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists(), "Expected a cold start")
    require((folder/"read.lua").read_text("utf-8") == script(folder), "Different observer")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require(not warnings["waterboxHashMismatch"], "Check the active core")
    print("Startup diagnostics", warnings)
    tables = [grouped(folder, name) for name in ("clock", "actors", "marks", "packed", "pieces", "ink", "budget")]
    clock, actors, marks, packed, pieces, ink, budget = tables
    require(tuple(clock) == tuple(range(1, 1956)), "Unexpected power-on clock")
    c = {f: r for f, (r,) in clock.items()}
    require([f for f, r in c.items() if r[1]] == [f for f in range(1, 970) if f % 90 < 2], "Different Start inputs")
    a = {(f, row[1]): row for f, rows in actors.items() for row in rows}
    require(len(a) == sum(map(len, actors.values())), "Duplicate actor")
    marks_of = lambda pc: [f for f, rows in marks.items() for row in rows if row[1] == pc]
    require(marks_of(0x98B7) == list(range(1012, 1176)), "Different READY visits")
    require(marks_of(0xCEAB) == list(range(BASE, 1956)), "Different gameplay visits")
    require(marks_of(0x1EB05) == [*range(1045, 1175), *range(1780, 1910)], "READY phase changed")
    require(all(c[f][9:12] == (0, 0, 0) for f in range(1012, BASE)), "Unexpected opening inventory")
    submissions = {}
    projected = {}
    for f, rows in packed.items():
        inputs = tuple(obj.Submission(r[1], i, *r[2:8]) for i, r in enumerate(rows))
        submissions[f] = inputs
        require([sub.owner for sub in inputs] == [r[3] for r in marks[f] if r[1] == 0xD42A], "Changed pack order")
        require(all(row[8:10] == c[f][16:18] for row in rows), "Changed camera at submission")
        if f == 1955:
            continue
        predictions = obj.project("X2", image, inputs, c[f][16:18], EXTENT)
        projected[f+1] = predictions
        # The script keeps the whole used off-left prefix of the opening
        # and otherwise only the parts intersecting the 256 x 224 view.
        actual = {r[1]: obj.Entry(*r[1:]) for r in pieces[f+1] if r[1] >= EXTENT}
        if f < BASE:
            require(all(p.entry.x+p.entry.side <= 0 for p in predictions), "Initial banner entered view")
            require(all(actual[p.entry.slot] == p.entry for p in predictions), "Unexpected off-left slot")
            continue
        visible = {e.slot: e for part in predictions if (e := part.entry).x+e.side > 0 and
                   (e.y < 224 or e.y+e.side > 256)}
        require(visible == actual, f"Unexpected OBJ projection after {f}")
    require(all(e[1] < 5 or e[2]+e[6] <= 0 or 224 <= e[3] <= 256-e[6]
                for f in range(1045, BASE+1) for e in pieces[f]), "Unexpected visible non-HUD slots")
    first = [s for f, rows in submissions.items() if f < BASE for s in rows]
    require(list(f for f in packed if f < BASE) == list(range(1045, 1054)), "Initial queue visits changed")
    require(all((r.owner, r.x, r.y, r.attr, r.group, r.bias) == (INITIAL, 128, 624, 50, 25, 0)
                for r in first), "Initial READY anchor changed")
    require([r.pose for r in first] == [128,129,129,130,130,131,131,132,132], "Initial poses changed")
    require([c[f][16:18] for f in range(1012, BASE)] == [(4*i, 512) for i in range(164)],
            "Opening camera no longer advances under READY")
    require(all(c[f][11] == 0 for f in range(BASE, 1956)), "Unexpected armor after release")
    player = {f: s for f, rows in submissions.items() for s in rows if s.owner == PLAYER}
    require(list(player) == list(range(BASE, 1956)), "Player not packed every visit")
    phases = (1, 465, 473, 528, 532, 536, 571, 691)
    for pose, lo, hi in zip(ANGLES, phases, phases[1:]):
        require(all((s.group, s.pose & 127, s.attr, s.bias) == (0, pose, 98, 0)
                    for f in range(BASE+lo, BASE+hi) for s in (player[f],)), "Rider pose or flip changed")
    mounted = {f: s for f, rows in submissions.items() if f <= 1731 for s in rows if s.owner == BIKE}
    require(list(mounted) == list(range(1177, 1732)), "Changed bike lifetime")
    require(all((r.group, r.bias, r.attr) == (34, 142, 109) for r in mounted.values()), "Bike flip or bias changed")
    require(all((mounted[f].x, mounted[f].y) == (player[f].x, player[f].y)
                for f in range(1177, BASE+527)), "Different ride positions")
    require((mounted[1730].x, mounted[1731].x) == (4072, 4084), "Changed threshold crossing")
    require(marks_of(0x2AF6B8) == marks_of(0x2AF6C3) == [1731], "Different bike signal")
    signal = [(f, r[1], r[2], *r[10:12]) for f in (1731, 1732, 1733) for r in marks[f]
              if r[1] in (0x38D9C, 0x2AF6B8, 0x2AF6C3)]
    require(signal == [(1731, 0x38D9C, BODY, 0, 2), (1731, 0x2AF6B8, BIKE, 0, 2),
                       (1731, 0x2AF6C3, BIKE, 4, 2), (1732, 0x38D9C, BODY, 4, 2),
                       (1733, 0x38D9C, BODY, 4, 4)], "Different Cannon Driver signal order")
    require(a[1733, BODY][21] == 129 and a[1733, BODY][24:26] == (512, 512), "Changed recoil")
    fragments = [[r.owner for r in submissions[f] if r.group == 11 and r.owner != BODY]
                 for f in (1733, 1734, 1735)]
    require(fragments == [[], [6232, 6424, 6936, 7000], [6200, 6456, 6968, 7032]],
            "Changed fragment admission")
    require(c[1746][12:16] == (90, 8, 4016, 655) and a[1746, PLAYER][9] == 34, "Different floor contact")
    require(c[1747][12:16] == (90, 10, 4016, 655), "Different landing visit")
    require(c[1866][12:14] == (90, 10) and c[1867][12:14] == (0, 0), "Different player release")
    landing = {f: s for f, rows in submissions.items() for s in rows if s.owner == SECOND and s.group == 25}
    require(list(landing) == list(range(1780, 1910)), "Changed landing READY visits")
    require(all((r.x, r.y, r.attr, r.bias) == (4064, 624, 50, 96) for r in landing.values()),
            "Changed landing READY anchor")

    require(len(projected) == 788 and sum(map(len, projected.values())) == 34511,
            "Changed number of accepted parts")
    require(sum(e[1] >= EXTENT for f in range(1178, 1956) for e in pieces[f]) == 32595,
            "Number of on-screen parts changed")
    require(len(ink) == 37 and ink.keys() == budget.keys(), "Missing opacity checks")
    require(tuple(max(row[i] for group in budget.values() for row in group) for i in (2, 3)) == (21, 28),
            "Conservative row budget changed")
    claims = {}
    for f, group in ink.items():
        require(c[f][22:] == (15, 3, 0, 9, 19, 0, 0, 0, 0, 0), "Different observed OBJ display gates")
        # Before BG composition, retain only the lowest numbered opaque OBJ.
        parts = {part.entry.slot: part for part in projected[f]}
        totals = Counter()
        require([r[1] for r in group] == [r[1] for r in pieces[f]], "Missing front count")
        for _, slot, total, front in group:
            require(0 <= front <= total <= 256, "Invalid coverage")
            if slot >= EXTENT:
                entry = parts[slot].entry
                owner = parts[slot].owner
                totals[owner] += front
                if owner == SECOND and entry.attr & 63 == 50:
                    require(entry.priority == 3 and obj.mode1_winner(9, entry, {1: True, 2: True}) == "OBJ3",
                            "Expected READY above the enabled backgrounds")
        claims[f] = totals
    require((claims[1178][PLAYER], claims[1178][BIKE]) == (287, 501), "Changed first ride coverage")
    require([claims[f][PLAYER] for f in (1200, 1642, 1650, 1705, 1709, 1713, 1748)] ==
            [391, 393, 387, 486, 395, 460, 525], "Changed visible player poses on the OBJ plane")
    prompt = (1781, 1782, 1783, 1784, 1786, 1788, 1790, 1792, 1794, 1796, 1798, 1800, 1802,
              1804, 1814, 1822, 1867, 1909, 1910, 1911)
    require([claims[f][SECOND] for f in prompt] ==
            [20, 35, 35, 70, 106, 161, 188, 246, 263, 321, 347, 380, 392, 411, 0, 411, 0, 411, 411, 0],
            "Changed front counts for landing READY")
    require([r for r in pieces[1781] if r[1] == 23] == [(1781, 23, 108, 106, 104, 50, 8)] and
            [r for r in pieces[1782] if r[1] == 26] == [(1782, 26, 108, 111, 105, 50, 8)],
            "Unexpected glint or first R position")
    print("Verified 1,955 controller advances and 34,511 ordered parts. First glint F1781, first R F1782.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    task = parser.add_mutually_exclusive_group(required=True)
    task.add_argument("--capture", type=Path, help="new private directory for a clean emulator launch")
    task.add_argument("--check", type=Path, help="an existing private run from this observer")
    parser.add_argument("--emulator", type=Path, help="Linux BizHawk 2.11 EmuHawk.exe")
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--timeout", type=int, default=1800)
    opt = parser.parse_args()
    folder = private(opt.capture or opt.check)
    if opt.capture:
        require(opt.emulator and opt.rom and opt.cx4, "Supply --emulator, --rom and --cx4")
        series.check_inputs("X2", opt.rom, opt.cx4)
        sources = (opt.rom, opt.cx4, opt.emulator)
        before = list(map(audit.digest, sources))
        audit.capture(folder, opt.emulator, None, opt.rom, opt.cx4, "X2", "normal", opt.timeout,
                      script_text=script(folder), x11_shm=False)
        require(list(map(audit.digest, sources)) == before, "A private input changed")
    check(folder, (folder/"source.sfc").read_bytes())


if __name__ == "__main__":
    main()
