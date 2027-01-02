"""B73/B241/B243. Capture Crystal Snail or the Ride Chaser from power-on with two checkpoint writes."""
import argparse
from pathlib import Path

from linux_movie_audit import capture, require
from linux_probe_series import check_inputs, private


SCRIPT = r"""local out=[[@ROOT@/]]
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.FrameSkip==0 and not client.isturbo())
  assert(cfg.SpeedPercent==100 and not cfg.AutoMinimizeSkipping and not client.isseeking() and not movie.isloaded())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
 assert(cfg.PreferredCores["SNES"]=="BSNESv115+" and client.getversion()=="2.11" and emu.framecount()==0)
 local function b(a) return memory.read_u8(a,"WRAM") end
 local function w(a) return memory.read_u16_le(a,"WRAM") end

 local seen={}
 local function once(pc,addr,value)
  event.on_bus_exec(function()
   if not seen[pc] then
    seen[pc]=emu.framecount()
    memory.write_u8(addr,value,'WRAM')
    if addr==0x1FB4 and @ARMOR@>0 then memory.write_u8(0x1FD0,@ARMOR@,'WRAM') end
   end
  end,pc,"visit"..pc,"System Bus")
 end
 local transfer=@TRANSFER@
 local shaft,chaser,shot,boost=@SHAFT@,@CHASER@,@SHOT@,@BOOST@
 once(0x009761,0x1FAD,chaser and 7 or 6)
 once(0x009779,0x1FB4,chaser and 1 or (shaft and 0 or 3))
 local actors=shaft and assert(io.open(out.."actors.csv","w"))
 local cycle=shaft and assert(io.open(out.."cycle.csv","w"))
 local log=assert(io.open(out.."probe.csv","w"))
 local function actor(addr)
  return table.concat({b(addr),b(addr+1),b(addr+2),b(addr+3),w(addr+5),w(addr+8),b(addr+10),b(addr+22),b(addr+23)%128},",")
 end
 local paused=@PAUSED@
 if not paused then client.unpause() end
 for n=1,(transfer and 3510 or (shaft or chaser) and 2430 or 3569) do
  local right=(n>=1051 and n<=1150) or (n>=1421 and n<=1595) or (n>=2400 and n<3016) or (n>=3120 and n<6000)
  local left=n>=3016 and n<3059
  local jump=n>=2559 and n<2605
  if shaft or chaser then
   right=(n>=1051 and n<=1150) or n>=1421
   jump=shaft and n>=1612 and n<1632
  end
  -- Release A after the first wreck and press A+B together on the lip.
  -- X2 requires a fresh dash edge here, even when A was held on the bike.
  local dash=(boost and n>=1952 and n<2051) or (n>=2541 and n<2605) or (n>=3016 and n<3059) or (n>=3120 and n<3200)
  if transfer then
   left=@REVERSE@ and n>=3064
   if left then right=false end
   jump=n>=2058 and n<2122
   dash=(n>=1952 and n<2051) or (n>=2058 and n<2100)
  end
  joypad.set({Start=n>=281 and n<=1029 and (n-281)%44==0,Right=right,Left=left,Y=(n>=1051 and n<=1150) or (shot and n==1972),B=jump,A=dash,Down=false,Up=false},1)
  if paused then client.unpause() end
  emu.frameadvance()
  if paused then client.pause() end
  assert(client.ispaused()==paused)
  settings()
  assert(emu.framecount()==n)
  if n==1000 then
   assert(seen[0x9761]==901 and seen[0x9779]==(chaser and 945 or 935))
   log:write(seen[0x9761] or -1,",",seen[0x9779] or -1,"\n")
  end
  if shaft and n>=940 then
   local f=actors
   f:write(n,",",w(0x1e5d),",",w(0x1e60),",",b(0x9cc),",",b(0x9d8),",",b(0x9d9),",",w(0x9dd),",",w(0x9e0))
   for _,a in ipairs({0x1818,0x1858,0xd58,0xd98,0x1cf8}) do
    f:write(",",b(a),",",b(a+1),",",b(a+2),",",b(a+10),",",b(a+11),",",b(a+19),",",w(a+20),",",b(a+23),",",b(a+24),",",b(a+38),",",b(a+39))
   end
   f:write(",",b(0xd2),",",b(0xd3),",",b(0xb4),"\n")
  end
  if shaft and n>=1001 then
   local a=0x1838
   cycle:write(n,",",b(0x9cc),",",b(a),",",b(a+1),",",b(a+2),",",b(a+10),",",b(a+16),",",w(a+20),",",w(a+24),
               ",",b(0xc9),",",b(0xca),",",b(0xcb),",",b(0xcc),",",b(0xcd),"\n")
  end
  if chaser and n>=1001 then
   log:write(n,",",w(0x1e5d),",",w(0x1e60),",",b(0x9ff),",",actor(0x9d8),",",actor(0xcc8),",",b(0x9cc),",",w(0x9d6),
             ",",b(0xcef),",",b(0xcee),",",b(0xccc),",",b(0xccf),",",w(0xce2),",",w(0xce4),",",b(0xcf3),",",b(0xcf4))
   for a=0xd18,0x1098,64 do
    log:write(",",actor(a),",",b(a+4),",",b(a+7),",",w(a+26),",",w(a+28),",",w(a+51),",",b(a+60))
   end
   if transfer then log:write(",",b(0x9dc),",",b(0x9df)) end
   if not boost and (n==1969 or (not shot and (n==2018 or n==2024))) then
    for i=0,12 do
     local part=w(0x1d400+2*i)
     assert(part>=0x1818 and part<0x1d18 and b(part+10)==0x38)
     log:write(",",w(part+5),",",w(part+8))
    end
   end
   log:write("\n")
  elseif shaft and n>=1001 then
   local fragments,bridge=0,0
   for a=0xd18,0x1098,64 do if b(a)>0 and b(a+10)==0x4f then bridge=a end end
   for a=0x1818,0x1cf8,32 do if b(a)>0 and b(a+10)==0x37 then fragments=fragments+1 end end
   log:write(n,",",w(0x1e5d),",",w(0x1e60),",",b(0x9ff),",",actor(0x9d8),",",actor(0xcc8),",",b(0x9cc),",",w(0x9d6),
             ",",bridge,",",fragments,",",b(0x9dc),",",b(0x9df),",",w(0x9f2),",",w(0x9f4),",",w(0xa7f),",",b(0xccc),
             ",",b(0xccf),",",w(0xce2),",",w(0xce4),",",b(0xcf3),",",b(0xcf4),",",w(0xce8),",",b(0x1823),",",b(0x1822))
   for a=0xd18,0xe58,64 do log:write(",",actor(a)) end
   log:write(",",b(0xcef),",",actor(0x1318),",",b(0x131c),",",b(0x131f))
   log:write("\n")
  elseif n>=1001 then
   log:write(n,",",w(0x1e5d),",",w(0x1e60),",",b(0x9ff),",",actor(0x9d8),",",actor(0xd18),",",actor(0x1318),",",actor(0x1358),",",actor(0x1398),",",w(0x09D6),
             ",",b(0x9dc),",",b(0x9df),",",w(0x9f2),",",w(0x9f4),",",b(0x9d8+43),",",b(0x9d8+79),",",b(0x9d8+17),",",b(0x9d8+105),
             ",",b(0x9cc),",",b(0xd2),",",b(0xd18+39),",",b(0xd18+53),",",w(0xd18+59),",",w(0xd18+62),",",b(0x40),
             ",",b(0x1f25),",",b(0xa7b),",",b(0x9d3),",",b(0x1f24),",",b(0x1f39),"\n")
  end
  if chaser and not transfer and ((n>=(boost and 1905 or 1968) and n<=(shot and 1978 or 2010)) or n==2010 or (n>=2018 and n<=2040) or n==2050) then
   -- Four 8-pixel rows of OBJ characters and the active palette.
   local f=assert(io.open(out..n.."-slope.bin","wb"))
   local function block(address,size,domain)
    local t=memory.read_bytes_as_array(address,size,domain)
    local o=t[0]~=nil and 0 or 1
    f:write(string.char(table.unpack(t,o,o+size-1)))
   end
   for i=0,3 do block(0xe000+512*i,128,"VRAM") end
   block(384,32,"CGRAM")
   f:close()
   f=assert(io.open(out..n.."-slope-oam.bin","wb"))
   for i=0,512,128 do block(i,math.min(128,544-i),"OAM") end
   f:close()
   f=assert(io.open(out..n.."-wreck.bin","wb"))
   for i=0,9 do block(0x1818+i*128,128,"WRAM") end
   for i=0,15 do block(0xec00+128*i,128,"VRAM") end
   block(480,32,"CGRAM")
   client.screenshot(out..n.."-slope.png")
   f:close()
  end
  if transfer and n>=2783 and n<=3035 then
   client.screenshot(out..n.."-sand.png")
  end
  if transfer and n>=3034 and n<=3099 then
   local f=assert(io.open(out..n.."-effects.bin","wb"))
   for j=0x1818,0x1d17,128 do
    local t=memory.read_bytes_as_array(j,128,"WRAM")
    local o=t[0]~=nil and 0 or 1
    f:write(string.char(table.unpack(t,o,o+127)))
   end
   f:close()
  end
  local landing=shaft and ((n>=2204 and n<=2314) or (@ARMOR@==2 and n>=1900 and n<=2010))
  local retreat=@REVERSE@ and n>3100
  if retreat or landing or (transfer and ((n>=2976 and n<=2980) or (n>=3034 and n<=3100))) or (not chaser and n>=3268 and n<=3569) then
   client.screenshot(out..n..".png")
   local tired=retreat and n>=3297 and n<=3310
   local domains=tired and {"WRAM","OAM"} or retreat and n>3176 and {"OAM"} or landing and {"WRAM","VRAM","OAM","CGRAM"} or {"WRAM","VRAM","OAM","CGRAM","APURAM"}
   for _,k in ipairs(domains) do
    local size=landing and k=="WRAM" and 8192 or memory.getmemorydomainsize(k)
    local f=assert(io.open(out..n.."-"..k..".bin","wb"))
    for j=0,size-1,128 do
     local count=math.min(128,size-j)
     local t=memory.read_bytes_as_array(j,count,k)
     local o=t[0]~=nil and 0 or 1
     f:write(string.char(table.unpack(t,o,o+count-1)))
    end
    f:close()
   end
  end
  if n%60==0 then log:flush() end
 end
 if actors then actors:close() end
 if cycle then cycle:close() end
 log:close()
 client.pause()
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for option in ("root", "emulator", "rom", "cx4"):
        parser.add_argument("--" + option, required=True, type=Path)
    vehicle = parser.add_mutually_exclusive_group()
    vehicle.add_argument("--chaser", action="store_true", help="Drive right from Ostrich checkpoint one")
    vehicle.add_argument("--chaser-transfer", action="store_true", help="Jump after the first wreck and board the second bike")
    vehicle.add_argument("--chaser-reverse", action="store_true", help="Turn away from the wall after the second wreck")
    vehicle.add_argument("--chaser-boost", action="store_true", help="Hold dash on the approach to the slope")
    vehicle.add_argument("--chaser-shot", action="store_true", help="Same ride with one shot at the slope")
    vehicle.add_argument("--shaft", action="store_true", help="Ride the Rabbit through the bridge, capturing memory and displays at the landing")
    parser.add_argument("--shaft-armor", choices=("arms", "full"), help="Equip X2 parts at checkpoint selection with --shaft")
    args = parser.parse_args()
    if args.shaft_armor and not args.shaft:
        parser.error("--shaft-armor requires --shaft")
    transfer = args.chaser_transfer or args.chaser_reverse
    root = private(args.root)
    require(not root.exists() and not any(c in str(root) for c in "[]\r\n"), "Use a new private capture root")
    check_inputs("X2", args.rom, args.cx4)
    root.mkdir(mode=0o700)
    for mode in ("normal", "paused"):
        folder = root / mode
        script = SCRIPT.replace("@ROOT@", folder.as_posix()).replace("@PAUSED@", str(mode == "paused").lower())
        script = script.replace("@TRANSFER@", str(transfer).lower())
        script = script.replace("@REVERSE@", str(args.chaser_reverse).lower())
        script = script.replace("@SHAFT@", str(args.shaft).lower())
        script = script.replace("@ARMOR@", {None: "0", "arms": "2", "full": "15"}[args.shaft_armor])
        script = script.replace("@CHASER@", str(args.chaser or args.chaser_shot or args.chaser_boost or transfer).lower())
        script = script.replace("@BOOST@", str(args.chaser_boost or transfer).lower())
        script = script.replace("@SHOT@", str(args.chaser_shot).lower())
        capture(folder, args.emulator.resolve(), None, args.rom.resolve(), args.cx4.resolve(),
                "X2", "normal", 450, script_text=script, x11_shm=False)


if __name__ == "__main__":
    main()
