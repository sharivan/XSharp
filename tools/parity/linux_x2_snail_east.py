"""B73. Capture Crystal Snail's east wall from power-on with two checkpoint writes."""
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
   end
  end,pc,"visit"..pc,"System Bus")
 end
 once(0x009761,0x1FAD,6)
 once(0x009779,0x1FB4,3)
 local log=assert(io.open(out.."probe.csv","w"))
 local function actor(addr)
  return table.concat({b(addr),b(addr+1),b(addr+2),b(addr+3),w(addr+5),w(addr+8),b(addr+10),b(addr+22),b(addr+23)%128},",")
 end
 local paused=@PAUSED@
 if not paused then client.unpause() end
 for n=1,3569 do
  local right=(n>=1051 and n<=1150) or (n>=1421 and n<=1595) or (n>=2400 and n<3016) or (n>=3120 and n<6000)
  local left=n>=3016 and n<3059
  local jump=n>=2559 and n<2605
  joypad.set({Start=n>=281 and n<=1029 and (n-281)%44==0,Right=right,Left=left,Y=n>=1051 and n<=1150,B=jump,A=(n>=2541 and n<2605) or (n>=3016 and n<3059) or (n>=3120 and n<3200),Down=false,Up=false},1)
  if paused then client.unpause() end
  emu.frameadvance()
  if paused then client.pause() end
  assert(client.ispaused()==paused)
  settings()
  assert(emu.framecount()==n)
  if n==1000 then
   assert(seen[0x9761]==901 and seen[0x9779]==935)
   log:write(seen[0x9761] or -1,",",seen[0x9779] or -1,"\n")
  end
  if n>=1560 and (n%40==0 or n>=2380) then
   log:write(n,",",w(0x1e5d),",",w(0x1e60),",",b(0x9ff),",",actor(0x9d8),",",actor(0xd18),",",actor(0x1318),",",actor(0x1358),",",actor(0x1398),",",w(0x09D6),"\n")
  end
  if n>=3268 and n<=3569 then
   client.screenshot(out..n..".png")
   for _,k in ipairs({"WRAM","VRAM","OAM","CGRAM","APURAM"}) do
    local size=memory.getmemorydomainsize(k)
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
    args = parser.parse_args()
    root = private(args.root)
    require(not root.exists() and not any(c in str(root) for c in "[]\r\n"), "Use a new private capture root")
    check_inputs("X2", args.rom, args.cx4)
    root.mkdir(mode=0o700)
    for mode in ("normal", "paused"):
        folder = root / mode
        script = SCRIPT.replace("@ROOT@", folder.as_posix()).replace("@PAUSED@", str(mode == "paused").lower())
        capture(folder, args.emulator.resolve(), None, args.rom.resolve(), args.cx4.resolve(),
                "X2", "normal", 450, script_text=script, x11_shm=False)


if __name__ == "__main__":
    main()
