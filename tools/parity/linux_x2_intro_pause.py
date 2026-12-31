"""Collect and compare X2 Start requests on two private BSNESv115+ cold starts."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path

import linux_movie_audit as audit
from linux_probe_series import check_inputs, private
from native_x2_intro_pause import NATIVE, decision, meter, phase, require, sample


LUA = r"""local out=[[@ROOT@/]]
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
 local log=assert(io.open(out.."calls.csv","w"))
 log:write("branch,tick,frame,pc,clock,d,p,selector,hp,stage,pose,step,meter,lock,sample,inhibit,cooldown,edge,route,phase,section,charge,x,y\n")
 local applied,tick,active,branch=false,0,false,-1
 local tested,menu=false,false
 local function point(a)
  return event.on_bus_exec(function()
   if a==0x00979A and not applied then
    assert(emu.framecount()==1148)
    memory.write_u8(0x1FAD,12,"WRAM")
    memory.write_u8(0x1FAE,3,"WRAM")
    for j=0,7 do memory.write_u16_le(0x1FBA+2*j,0xDC00,"WRAM") end
    applied=true
   end
   if a==0x0098F6 then active=true end
   if a==0xC183 then menu=true end
   if a==0x9F50 then tested=true end
   if a==0x00979A or a==0x2AF0DB or b(0x1FB4)==8 then
    local r=emu.getregisters()
    log:write(table.concat({branch,tick,emu.framecount(),string.format("%06X",a),emu.totalexecutedcycles(),r.D,r.P,b(0x1FB4),b(0x9FF),
      b(0xD19),b(0xD1A),b(0xD1B),b(0xD3F),b(0xA46),b(0x1F24),b(0xA56),b(0x1F4F),w(0xA12),b(0x1F37),
      b(0x1ED9),b(0x1EDA),b(0xA7B),w(0x9DD),w(0x9E0)},","),"\n")
   end
  end,a,"Pause during the rematch","System Bus")
 end
 for _,a in ipairs({0x979A,0x2AF0DB,0x98F6,0x9905,0x9F3E,0x9F50,0x9F6C,0x9F72,0xC0A4,0xC0B8,0xC183,0xE52E,0x08E911,0x08E91A}) do
  local id=point(a)
  assert(id and #id>1)
 end
 local targets={[2318]=0,[2349]=31,[2350]=32,[2351]=33,[2382]=34,[2470]=122,[2553]=205,[2554]=206,[2583]=235,[2644]=296,[2662]=314,[2704]=356,[2764]=416,[2766]=418,[2796]=448,[2828]=480,[2829]=481,[2830]=482,[2880]=483}
 local waits={[2352]=2382,[2381]=2382,[2831]=2880,[2879]=2880}
 local save=out.."edge.State"
 local function frame(start,right,jump)
  local prior=emu.framecount()
  joypad.set({Start=start,Right=right,Left=false,B=jump,Y=false,A=false,Up=false,Down=false},1)
  emu.frameadvance()
  settings()
  assert(not client.ispaused() and emu.framecount()==prior+1)
 end
 client.unpause()
 for n=1,3000 do
  local room=b(0x1FB4)
  if b(0xD2)~=4 then tick=0 end
  local t=tick
  local right,jump=false,false
  if room==0 and t>=40 and t<=394 then
   right=true
   jump=t>=45 and t%28~=16
  elseif room==1 and t>=40 then
   right=true
   jump=t<=69 or (t>=72 and t<=98) or (t>=135 and t<=157) or (t>=160 and t<=182)
  end
  local count=n-1
  if waits[count] or targets[count] then
   assert(room==8 and b(0xD2)==4)
   local before=memory.hash_region(0,131072,"WRAM")
   assert(savestate.save(save,true))
   local function fork(label,span)
    branch=label
    menu=false
    local checks=0
    for k=1,140 do
     tested=false
     frame(k<=span,false,false)
     if tested then checks=checks+1 end
     if menu or checks>=4 then break end
    end
    log:flush()
    assert(savestate.load(save,true))
    assert(emu.framecount()==count and memory.hash_region(0,131072,"WRAM")==before)
    branch=-1
   end
   if targets[count] then
    assert(t==targets[count])
    fork(t,1)
    targets[count]=nil
   else
    fork(count,1)
    fork(10000+count,waits[count]-count+1)
    waits[count]=nil
   end
  end
  active=false
  frame(n%90==2 and n<1000 and not applied,right,jump)
  if active then tick=tick+1 end
  if n%60==0 then log:flush() end
  if room==8 and tick>=491 then break end
 end
 client.pause()
 log:close()
 assert(applied and next(targets)==nil and next(waits)==nil,"Incomplete route")
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""
RECEIPT = "88655fd72390dfb0b7ac41ce5ceebe2659a0ab302375458bff040580efe39d06"
WAITS = {2352: 2382, 2381: 2382, 2831: 2880, 2879: 2880}


def render(folder):
    require(not any(x in str(folder) for x in "[]\n\r"), "Choose a path safe for Lua")
    return LUA.replace("@ROOT@", str(folder))


def record(folder, emulator, rom, firmware):
    check_inputs("X2", rom, firmware)
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", 480, script_text=render(folder))


def segment(rows, branch, pc):
    return [r for r in rows if r["branch"] == branch and r["pc"] == pc]


def data(folder):
    require((folder/"read.lua").read_text() == render(folder), "Wrong experiment")
    check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require(warnings["waterboxHashMismatch"] == 0, "Core memory mismatch")
    with (folder/"calls.csv").open(newline="") as f:
        return [{k: int(v, 16 if k == "pc" else 10) for k, v in raw.items()} for raw in csv.DictReader(f)], warnings


def check(rows):
    require({r["branch"] for r in rows} == {-1, *NATIVE, *WAITS, *(k+10000 for k in WAITS)},
            "Wrong branch set")
    normal = [r for r in segment(rows, -1, 0x98F6) if r["selector"] == 8]
    require([(r["tick"], r["frame"]) for r in normal] == [(t, sample(t)) for t in range(491)],
            "Changed rematch schedule")
    require(not segment(rows, -1, 0x9F6C), "Unexpected pause without Start")
    for start, next_poll in WAITS.items():
        require(not segment(rows, start, 0x9F6C) and len(segment(rows, start, 0x9F50)) == 4,
                "A one-frame pulse inside the wait was admitted")
        require(not any(r["edge"] & 0x1000 for r in segment(rows, start, 0x9F50)),
                "Unexpected mapped edge during wait")
        held = segment(rows, 10000+start, 0x9F6C)
        require(len(held) == 1 and held[0]["frame"] == next_poll and held[0]["edge"] == 4096,
                "Held Start did not reach next poll")
    for label in (*NATIVE, *(k+10000 for k in WAITS)):
        t = label if label in NATIVE else 34 if WAITS[label-10000] == 2382 else 483
        store = segment(rows, label, 0x9F6C)
        require(len(store) == 1, f"Wrong count of pause stores at {label}")
        event = store[0]
        require((event["stage"], event["pose"], event["step"]) == phase(t) and
                event["meter"] == meter(t) and event["lock"] == (128 if 32 <= t < 482 else 0),
                f"Wrong actor state at {label}")
        require((event["frame"], event["selector"], event["d"], event["p"] & 0x30, event["route"],
                 event["edge"], event["hp"], event["cooldown"], event["inhibit"] & 1) ==
                (decision(t), 8, 0, 0x30, 0, 4096, 16, 0, 0), f"Wrong admission at {label}")
        first = segment(rows, label, 0x98F6)[0]
        require(first["frame"] == sample(t) and first["edge"] == 4096, "Wrong remap time")
        require([r["route"] for r in segment(rows, label, 0x9F72)] == [1], "Pause marker missing")
        active = segment(rows, label, 0xC183)
        require(len(active) == 1 and active[0]["phase"] == 2 and active[0]["d"] == 0x1ED8 and
                active[0]["frame"] == decision(t)+41,
                f"No interactive menu at {label}")


def compare(a, b):
    require(a.resolve() != b.resolve(), "Supply separate runs")
    rows, first = data(a)
    other, second = data(b)
    require(rows == other and (a/"calls.csv").read_bytes() == (b/"calls.csv").read_bytes(),
            "Cold starts disagree")
    check(rows)
    digest = sha256((a/"calls.csv").read_bytes()).hexdigest()
    require(len(rows) == 3005 and digest == RECEIPT, "Changed measured record")
    return len(rows), digest, (first, second)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folders", type=Path, nargs=2)
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    args = parser.parse_args()
    folders = tuple(private(path) for path in args.folders)
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4 and folders[0] != folders[1] and
                not any(path.exists() for path in folders), "Specify all three inputs and two new private folders")
        for folder in folders:
            record(folder, args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    print(compare(*folders))


if __name__ == "__main__":
    main()
