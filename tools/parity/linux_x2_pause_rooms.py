"""B403. Observe Start at the decision boundaries of all eight X2 rematches."""
import argparse
import csv
from hashlib import sha256
from pathlib import Path

import linux_movie_audit as audit
from linux_probe_series import check_inputs, private
import linux_x2_intro_pause as ostrich
from linux_movie_audit import require


# Keep the same clock, start, controller and hub route as the Ostrich test.
# The shared code also checks the core, ROM and muted playback every run.
def fragment(start, end):
    text = ostrich.LUA
    require(text.count(start) == 1 and text.count(end) == 1, "Review the shared pause observer")
    return text[text.index(start):text.index(end)]


LUA = fragment("local out=", " local log=") + r"""
 local log=assert(io.open(out.."rooms.csv","w"))
 log:write("room,branch,visit,sample,frame,cycles,pc,point,phase,mode,sub,step,meter,xlock,life,edge,route,px,py,bx,by,cx,cy,rng,id\n")
 local applied,tick,active=false,0,false
 local room,branch,visit,sample,switched,done,menu=0,-1,-1,-1,false,false,false
 local targets={}
 -- Wheel Gator allocates its arena first ($45). The body ($3C) is in the next slot.
 local function body() return room==9 and 0xD58 or 0xD18 end
 local function emit(a)
  log:write(table.concat({room,branch,visit,sample,emu.framecount(),emu.totalexecutedcycles(),string.format("%06X",a),
   b(0x1FB4),b(0xD2),b(body()+1),b(body()+2),b(body()+3),b(body()+39),b(0xA46),b(0x9FF),w(0xA12),b(0x1F37),
   w(0x9DD),w(0x9E0),w(body()+5),w(body()+8),w(0x1E5D),w(0x1E60),w(0x09D6),b(body()+10)},","),"\n")
 end
 local function observe(a)
  local id=event.on_bus_exec(function()
""" + fragment("   if a==0x00979A and not applied", "   if a==0xC183") + r"""
   if room==0 then return end
   if not switched then
    if a==0x9932 and b(0x1FB4)==8 then
     emit(a)
     if room~=8 then memory.write_u8(0x1FB4,room,"WRAM") end
     switched=true
    end
    return
   end
   if b(0xD2)~=4 then return end
   if a==0xE52E then sample=emu.framecount() end
   if a==0x98F6 then visit=visit+1 end
   if a==0xC183 then menu=true end
   if a==0x9905 and branch==-1 then
    if visit==0 then targets[0]=sample end
    if b(0xA46)==128 then
     targets[1]=targets[1] or sample
     if b(body()+39)%128>0 then targets[2]=targets[2] or sample end
    elseif targets[1] then
     targets[3]=sample
     done=true
    end
   end
   if a==0x9905 or (branch>=0 and (a==0x9F6C or a==0xC183 or a==0xE52E)) then emit(a) end
  end,a,"Start on each rematch","System Bus")
  assert(id and #id>1)
 end
 for _,a in ipairs({0x979A,0x9932,0x98F6,0x9905,0x9F6C,0xC183,0xE52E}) do observe(a) end
""" + fragment(" local function frame(start,right,jump)", "  local count=n-1") + r"""
  if room==1 and t==244 and b(0xD2)==4 then break end
  active=false
  frame(n%90==2 and n<1000 and not applied,right,jump)
  if active then tick=tick+1 end
 end
 assert(applied and tick==244 and b(0x1FB4)==1,"Upper pad approach not reached")
 local function save(file)
  local state={name=out..file..".State", frame=emu.framecount(), hash=memory.hash_region(0,131072,"WRAM")}
  assert(savestate.save(state.name,true))
  return state
 end
 local function restore(state)
  assert(savestate.load(state.name,true))
  assert(state.frame==emu.framecount() and state.hash==memory.hash_region(0,131072,"WRAM"))
 end
 local hub=save("hub")
 for point=2,9 do
  room=point
  targets={}
  for pass=1,2 do
   restore(hub)
   branch,visit,sample,switched,done=-1,-1,-1,false,false
   if pass==2 then branch=-2 end
   for n=1,1250 do
    if pass==2 then
     for key=0,3 do
      if targets[key]==emu.framecount() then
       local state=save("edge")
       local previous,when=visit,sample
       branch,menu=key,false
       for wait=1,240 do
        frame(wait==1,false,false)
        if menu then break end
       end
       log:flush()
       assert(menu,"Pause did not reach the menu at "..point.." / "..key)
       restore(state)
       visit,sample,branch=previous,when,-2
      end
     end
     if targets[3] and emu.framecount()>targets[3] then break end
    end
    frame(false,not switched,false)
    if done then break end
   end
   log:flush()
   assert(switched,"Pad not reached")
   if pass==1 then assert(done and targets[2],"Missing gain or release in room "..point) end
  end
 end
 client.pause()
 log:close()
""" + ostrich.LUA[ostrich.LUA.index("end\nlocal ok,e=xpcall(main,debug.traceback)"):]


def render(folder):
    require(not any(x in str(folder) for x in "[]\n\r"), "Choose a path safe for Lua")
    return LUA.replace("@ROOT@", str(folder))


def record(folder, emulator, rom, firmware):
    check_inputs("X2", rom, firmware)
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", 900, script_text=render(folder), x11_shm=False)


def read(folder, recipe=render):
    require((folder / "read.lua").read_text() == recipe(folder), "Wrong pause recipe")
    check_inputs("X2", folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require(not warnings["waterboxHashMismatch"], "Unexpected Waterbox warning")
    with (folder / "rooms.csv").open(newline="") as source:
        rows = [{key: int(word, 16 if key == "pc" else 10) for key, word in row.items()}
                for row in csv.DictReader(source)]
    return rows, warnings


BODY_IDS = {2: 0x3B, 3: 0x23, 4: 0x1E, 5: 0x38, 6: 0x34, 7: 0x1D, 8: 0x35, 9: 0x3C}


def check(rows):
    """Compare the controls by visit. Preserve the separate sample, store and active counters."""
    require(set(r["room"] for r in rows) == set(range(2, 10)), "Incomplete room coverage")
    result = {}
    for room in range(2, 10):
        here = [r for r in rows if r["room"] == room]
        require(set(r["branch"] for r in here) == {-2, -1, 0, 1, 2, 3}, f"Missing branch in room {room}")
        normal, control = ([r for r in here if r["branch"] == key] for key in (-1, -2))
        for entry in (normal[0], control[0]):
            require((entry["pc"], entry["point"], entry["phase"]) == (0x9932, 8, 4), "Wrong source pad")
        visits = normal[1:]
        require([r["visit"] for r in visits] == list(range(len(visits))) and
                all(r["pc"] == 0x9905 and r["point"] == room and r["phase"] == 4 and
                    r["route"] == 0 and r["life"] == 16 and r["edge"] & 4096 == 0 and
                    r["sample"] <= r["frame"] for r in visits), f"Broken neutral run in room {room}")
        # Pass two stops just after the release poll. A long actor task can still be pending.
        require(len(control) in (len(normal), len(normal) - 1) and
                all(dict(r, branch=-1) == normal[i] for i, r in enumerate(control)), "Unstable neutral replay")
        require(all(r["id"] == BODY_IDS[room] for r in visits), f"Wrong actor in room {room}")
        first_lock = next((r for r in visits if r["xlock"]), None)
        first_gain = next((r for r in visits if r["xlock"] and r["meter"] & 127), None)
        require(first_lock and first_gain, f"Missing introduction in room {room}")
        final = visits[-1]
        fill = visits[first_gain["visit"]:]
        require([r["meter"] & 127 for r in fill] == [min(32, 1 + i // 2) for i in range(65)] and
                all(r["xlock"] == (128 if first_lock["visit"] <= r["visit"] < final["visit"] else 0)
                    for r in visits), "Unexpected intro timeline")
        result[room] = []
        for key, reference in enumerate((visits[0], first_lock, first_gain, final)):
            path = [r for r in here if r["branch"] == key]
            require([r["pc"] for r in path if r["pc"] != 0xE52E] == [0x9905, 0x9F6C, 0xC183] and
                    path[0]["pc"] == 0xE52E and path[0]["frame"] == reference["sample"], "Missing poll or decision")
            decision, store, menu = (r for r in path if r["pc"] != 0xE52E)
            require(dict(decision, branch=-1, edge=0) == dict(reference, edge=0) and
                    decision["edge"] == store["edge"] == 4096 and store["route"] == 0 and
                    store["frame"] == reference["frame"] and store["visit"] == reference["visit"] and
                    menu["route"] == 1 and menu["point"] == room and menu["frame"] > store["frame"],
                    f"Paused actor or wrong Start in room {room}, branch {key}")
            result[room].append((reference["visit"], reference["sample"], store["frame"], menu["frame"],
                                 store["xlock"], store["meter"]))
    return result


def compare(a, b):
    require(a.resolve() != b.resolve(), "Use independent runs")
    rows, first = read(a)
    other, second = read(b)
    raw = (a / "rooms.csv").read_bytes()
    require(rows == other and raw == (b / "rooms.csv").read_bytes(), "Different room observations")
    return len(rows), sha256(raw).hexdigest(), check(rows), (first, second)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folders", type=Path, nargs=2)
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    paths = tuple(private(folder) for folder in args.folders)
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4 and paths[0] != paths[1]
                and not any(path.exists() for path in paths), "Use two fresh folders and all three inputs")
        for folder in paths:
            record(folder, args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    print(compare(*paths))
