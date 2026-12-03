"""Capture original pause-menu state, inputs and PPU assets in a private muted BizHawk.

An optional movie supplies an initialized native state; its private copy is stopped
before menu inputs are applied. No source movie, ROM or user config is modified.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import zipfile


_BACKGROUND = runpy.run_path(str(Path(__file__).resolve().parents[1] / "bizhawk" / "background_process.py"))
BackgroundProcess = _BACKGROUND["BackgroundProcess"]
run_background = _BACKGROUND["run_background"]

REVISIONS = {
    "449A00631208FBCC8D58209E66D0D488674B7FB1": "X1",
    "C65216760BA99178100A10D98457CF11496C2097": "X1",
    "637079014421563283CDED6AEAA0604597B2E33C": "X2",
    "B226F7EC59283B05C1E276E2F433893F45027CAC": "X3",
}


def preferred_core(game):
    if game == "X1": return "Snes9x"
    if game in ("X2", "X3"): return "BSNESv115+"
    raise ValueError("Unsupported original game")


def validate_state_core(path, expected):
    with zipfile.ZipFile(path) as archive:
        settings=json.loads(archive.read("SyncSettings.json"))
    kind=settings.get("o",{}).get("$type","").lower()
    actual="Snes9x" if "snes9x" in kind else "BSNESv115+" if "bsnes" in kind else None
    if actual!=expected:
        raise ValueError(f"State core {actual or 'unknown'} differs from {expected}; recreate a prepared state in the selected core. Existing captures remain valid for offline analysis.")


def armor_dash_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("armor_dash_probe.py")))["armor_dash_probe"](game)


def buster_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("buster_probe.py")))["buster_probe"](game)


def buster_charge_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("buster_probe.py")))["buster_charge_probe"](game)


def buster_arms_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("buster_arms_probe.py")))["buster_arms_probe"](game)


def charge_particle_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("charge_particle_probe.py")))["charge_particle_probe"](game)


def player_armor_pose_probe(game, reload_stage=False, checkpoint=None):
    return runpy.run_path(str(Path(__file__).with_name("player_armor_pose_probe.py")))["player_armor_pose_probe"](game, reload_stage, checkpoint)


def armor_neon_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("armor_neon_probe.py")))["armor_neon_probe"](game)


def armor_body_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("armor_body_probe.py")))["armor_body_probe"](game)


def armor_head_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("armor_head_probe.py")))["armor_head_probe"](game)


def armor_terrain_probe(game):
    return runpy.run_path(str(Path(__file__).with_name("armor_terrain_probe.py")))["armor_terrain_probe"](game)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def buffer_probe(game, first_offset=0, last_offset=48, actions=None):
    base = 0xBA8 if game == "X1" else 0x9D8
    actions = actions or ["B", "A", "Y"]
    if any(action not in ("B", "A", "Y", "Start") for action in actions):
        raise ValueError("Unsupported buffering action")
    return r'''
 local buffer=assert(io.open(ROOT.."/buffering.csv","w"))
 buffer:write("action,style,offset,relative_frame,video_frame,lag,state,substate,x,y,vx,vy,input_scratch,brightness,menu_phase,mapped,mapped_previous,mapped_pressed\n")
 local function scratch()
  local data=memory.read_bytes_as_array(0xA0,32,"WRAM")
  local first=data[0]~=nil and 0 or 1
  local bytes={}
  for a=first,first+31 do bytes[#bytes+1]=string.format("%02X",data[a]) end
  return table.concat(bytes)
 end
 for _,action in ipairs({@ACTIONS@}) do
  for _,style in ipairs({"pulse","held"}) do
   for offset=@FIRST@,@LAST@ do
    assert(savestate.load(ROOT.."/opened.State",true))
    for relative=0,95 do
     local pad={Start=relative<2}
     -- Preserve the initial close command when Start itself is the tested action.
     pad[action]=pad[action] or relative>=offset and (style=="held" or relative==offset)
     step("buffer-"..action.."-"..style.."-"..offset.."-"..relative,pad)
     local row={action,style,offset,relative,emu.framecount(),emu.islagged()and 1 or 0,
      memory.read_u8(@PLAYER@+2,"WRAM"),memory.read_u8(@PLAYER@+3,"WRAM"),
      memory.read_u24_le(@PLAYER@+4,"WRAM"),memory.read_u24_le(@PLAYER@+7,"WRAM"),
      memory.read_s16_le(@PLAYER@+26,"WRAM"),memory.read_s16_le(@PLAYER@+28,"WRAM"),scratch(),
      memory.read_u8(@BRIGHT@,"WRAM"),memory.read_u8(@MENU@+1,"WRAM"),
      memory.read_u16_le(@PLAYER@+54,"WRAM"),memory.read_u16_le(@PLAYER@+56,"WRAM"),memory.read_u16_le(@PLAYER@+58,"WRAM")}
     buffer:write(table.concat(row,",").."\n")
    end
    buffer:flush()
   end
  end
 end
 buffer:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@PLAYER@", str(base)).replace("@FIRST@", str(first_offset)).replace("@LAST@", str(last_offset)).replace("@ACTIONS@", ",".join(json.dumps(a) for a in actions)).replace("@BRIGHT@", str(0xB3 if game == "X1" else 0xB4)).replace("@MENU@", str(0x1EC8 if game == "X1" else 0x1ED8))


def zero_parts_probe(game):
    if game != "X2": raise ValueError("Zero-part collection targets the X2 equipment menu")
    return r'''
 for _,armor in ipairs({0,15}) do for inventory=0,1 do for parts=0,7 do
  assert(savestate.load(ROOT.."/before.State",true))
  for slot=0,9 do memory.write_u8(0x1FBB+slot*2,inventory==1 and 0x5C or 0,"WRAM") end
  memory.write_u8(0x1FD0,armor,"WRAM")
  for part=0,2 do memory.write_u8(0x1FD6+part,parts&(1<<part)~=0 and 0x80 or 0,"WRAM") end
  for i=1,2 do step("zero-parts-open",{Start=true}) end
  for i=1,60 do step("zero-parts-settle") end
  dump("zero-parts-"..armor.."-"..inventory.."-"..parts)
 end end end
 local trace=assert(io.open(ROOT.."/zero-parts-idle.csv","w"))
 trace:write("relative,visible_objects\n")
 for relative=0,127 do
  if relative>0 then step("zero-parts-idle") end
  local objects={}
  for index=0,127 do
   local at=index*4 local y=memory.read_u8(at+1,"OAM")
   if y<224 then
    local high=(memory.read_u8(512+index//4,"OAM")>>(index%4*2))&3
    objects[#objects+1]=string.format("%02X%02X%02X%02X%02X%02X",index,memory.read_u8(at,"OAM"),y,memory.read_u8(at+2,"OAM"),memory.read_u8(at+3,"OAM"),high)
   end
  end
  trace:write(relative..","..table.concat(objects).."\n")
 end
 trace:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def reserve_transfer_probe(game, images_only=False):
    if game not in ("X2", "X3"):
        raise ValueError("This transfer probe targets the X2/X3 reserve dispatcher")
    tanks, capacity, sound = (0x1FB6,0x1FD1,0x008549) if game == "X2" else (0x1FB7,0x1FD2,0x01802B)
    return r'''
 local f=assert(io.open(ROOT.."/reserve-transfer.csv","w"))
 f:write("layout,health,action,selected,relative,hp,tank0,tank1,tank2,tank3,cursor,substate,countdown,remaining,full,lock,mapped,previous,pressed,cues\n")
 local cues={}
 event.on_bus_exec(function() cues[#cues+1]=emu.getregister("A")&255 end,@SOUND@,"Reserve sound commands","System Bus")
 local layouts={
  {name="first-full",values={14,7,3,0},selected=0},
  {name="first-partial",values={7,14,3,0},selected=0},
  {name="second-full",values={7,14,3,0},selected=1},
  {name="third-partial",values={7,14,3,0},selected=2},
  {name="empty",values={7,14,3,0},selected=3},
  {name="ownership-gap",values={7,-1,14,3},selected=2}}
 for _,layout in ipairs(@LAYOUTS@) do for _,hp in ipairs(@HEALTH@) do
  for _,action in ipairs(@ACTIONS@) do
   assert(savestate.load(ROOT.."/before.State",true))
   for slot=0,3 do local value=layout.values[slot+1] memory.write_u8(@TANKS@+slot,value<0 and 0 or 0x80|value,"WRAM") end
   memory.write_u8(0x09FF,hp,"WRAM") memory.write_u8(@CAPACITY@,32,"WRAM")
   for i=1,2 do step("transfer-open",{Start=true}) end
   for i=1,@OPEN_WAIT@ do step("transfer-opening") end
   -- Enter the reserve pane through its native navigation so label layers,
   -- palette attributes and window state are updated, not only the cursor byte.
   local path={"Right"}
   if layout.selected%2==1 then path[#path+1]="Right" end
   if layout.selected>=2 then path[#path+1]="Down" end
   for _,button in ipairs(path) do step("transfer-navigate",{[button]=true}) step("transfer-release") end
   for i=1,4 do step("transfer-prepare") end
   assert(memory.read_u8(0x1EE2,"WRAM")==2*(11+layout.selected),"Native reserve route selected the wrong slot")
   for relative=0,63 do
    cues={}
    local pad={Y=relative==0}
    if action=="held-start" and relative>=4 then pad.Start=true end
    if action=="pulse-down" and relative==4 then pad.Down=true end
    step("transfer",pad)
    local row={layout.name,hp,action,layout.selected,relative,memory.read_u8(0x09FF,"WRAM")}
    for slot=0,3 do row[#row+1]=memory.read_u8(@TANKS@+slot,"WRAM") end
    row[#row+1]=memory.read_u8(0x1EE2,"WRAM")/2
    for _,at in ipairs({0x1EDB,0x1F02,0x1F03,0x1F05,0x1F0C}) do row[#row+1]=memory.read_u8(at,"WRAM") end
    for at=0xA0E,0xA12,2 do row[#row+1]=memory.read_u16_le(at,"WRAM") end
    row[#row+1]=table.concat(cues,"|")
    f:write(table.concat(row,",").."\n")
    if layout.name=="second-full" and hp==31 and action=="none" and (relative==0 or relative==2 or relative==28 or relative==56 or relative==60) then
     dump("transfer-second-full-"..relative)
    end
   end
  end
 end end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@LAYOUTS@", "{layouts[3]}" if images_only else "layouts").replace("@HEALTH@", "{31}" if images_only else "{1,31,32}").replace("@ACTIONS@", '{"none"}' if images_only else '{"none","held-start","pulse-down"}').replace("@OPEN_WAIT@",str(42 if game=="X2" else 47)).replace("@TANKS@",str(tanks)).replace("@CAPACITY@",str(capacity)).replace("@SOUND@",str(sound))


def opening_input_probe(game):
    mapped = 0xBDE if game == "X1" else 0xA0E
    active = {"X1": 33, "X2": 40, "X3": 45}[game]
    return r'''
 local f=assert(io.open(ROOT.."/opening-input.csv","w"))
 f:write("action,style,offset,relative,mapped,previous,pressed\n")
 for _,action in ipairs({"Down","Start"}) do for _,style in ipairs({"pulse","held"}) do
  for offset=0,@ACTIVE@+2 do
   assert(savestate.load(ROOT.."/before.State",true))
   for relative=0,@ACTIVE@+3 do
    local pad={Start=relative==0}
    if relative>=offset and (style=="held" or relative==offset) then pad[action]=true end
    step("opening-input",pad)
    local row={action,style,offset,relative}
    for at=@MAPPED@,@MAPPED@+4,2 do row[#row+1]=memory.read_u16_le(at,"WRAM") end
    f:write(table.concat(row,",").."\n")
   end
  end
 end end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@MAPPED@",str(mapped)).replace("@ACTIVE@",str(active))


def restore_queue_probe(game):
    if game != "X2": raise ValueError("Restore queue tracing currently targets the pinned X2 driver")
    return r'''
 assert(savestate.load(ROOT.."/opened.State",true))
 local trace=assert(io.open(ROOT.."/restore-queues.csv","w"))
 trace:write("relative,label,pc,dp,a,x,y,p,f5,q40,q50,object_selector,background_selector,transfer_budget,gfx_id,gfx_destination,gfx_destination_high,stage,palette_selector,decompressed_remaining,scheduler_signal\n")
 local relative=-1 local active=true
 local points={{0xC46E,"enter"},{0xC484,"background-init"},{0xC487,"background-start"},
  {0xC491,"background-done"},{0xC4A1,"stage-palette"},{0xC4A5,"graphics-start"},
  {0xC4B0,"graphics-done"},{0xC4BB,"dynamic-done"},{0xC4E8,"done"},
  {0xAD66,"graphics-entry"},{0xADC9,"graphics-chunk"},{0xAE17,"graphics-upload"},
  {0xB123,"background-entry"},{0xB13C,"background-chunk"},
  {0x818C,"decompression-yield"},{0x815F,"wait"}}
 for _,point in ipairs(points) do
  local label=point[2]
  event.on_bus_exec(function()
   if not active then return end
   local row={relative,label,emu.getregister("PC"),emu.getregister("D"),emu.getregister("A"),emu.getregister("X"),emu.getregister("Y"),emu.getregister("P")}
   for _,at in ipairs({0xF5,0x40,0x50,0x1F18,0x1F19,0x1F38,0x98}) do row[#row+1]=memory.read_u8(at,"WRAM") end
   row[#row+1]=memory.read_u16_le(0x48,"WRAM")
   for _,at in ipairs({0x49,0x1FAD,0x1F1A}) do row[#row+1]=memory.read_u8(at,"WRAM") end
   row[#row+1]=memory.read_u16_le(0xFB,"WRAM") row[#row+1]=memory.read_u8(0x9CE,"WRAM")
   trace:write(table.concat(row,",").."\n")
  end,point[1],"Restore queue "..label,"System Bus")
 end
 for frame=0,95 do relative=frame step("restore-queues",frame<2 and {Start=true} or nil) end
 active=false trace:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def restore_context_probe(game, contexts):
    """Controlled transfer workloads, not native stage traversal or scene references."""
    stage, obj, background, menu, bright, maximum = {
        "X1": (0x1F7A, 0x1F08, 0x1F09, 0x1EC9, 0xB3, 12),
        "X2": (0x1FAD, 0x1F18, 0x1F19, 0x1ED9, 0xB4, 12),
        "X3": (0x1FAE, 0x1F18, 0x1F19, 0x1ED9, 0xB4, 14)}[game]
    rows = []
    for case in contexts:
        values = [case[name] for name in ("stage", "objectTile", "backgroundTile")]
        if any(type(value) is not int or value < 0 or value > 255 for value in values) or values[0] > maximum:
            raise ValueError("Invalid native resource context")
        rows.append("{" + ",".join(map(str, values)) + "}")
    if not rows or len(rows) > 256: raise ValueError("Expected 1..256 bounded restore contexts")
    return r'''
 local f=assert(io.open(ROOT.."/restore-contexts.csv","w"))
 f:write("stage,objectTile,backgroundTile,repeat,restoredAt,fadeInFirst\n")
 for _,context in ipairs({@CONTEXTS@}) do for repeatIndex=1,2 do
  assert(savestate.load(ROOT.."/opened.State",true))
  -- Only the private restore transaction sees these selectors. Restore before
  -- gameplay; these images are never classified as valid native stage scenes.
  memory.write_u8(@STAGE@,context[1],"WRAM")
  memory.write_u8(@OBJECT@,context[2],"WRAM")
  memory.write_u8(@BACKGROUND@,context[3],"WRAM")
  @RESTORE_CONTEXT@
  local restored=nil local fade=nil
  for relative=0,255 do
   step("restore-context",relative<2 and {Start=true} or nil)
   local phase=memory.read_u8(@MENU@,"WRAM")
   if relative>10 and phase==0 and restored==nil then restored=relative end
   if restored and memory.read_u8(@BRIGHT@,"WRAM")==2 then fade=relative break end
  end
  if not restored or not fade then
   dump("restore-failed")
   error(string.format("Resource restore timeout: stage=%d object=%d background=%d repeat=%d restored=%s phase=%d brightness=%d F5=%d Q40=%d Q50=%d music=%d PC=%X",
    context[1],context[2],context[3],repeatIndex,tostring(restored),memory.read_u8(@MENU@,"WRAM"),memory.read_u8(@BRIGHT@,"WRAM"),
    memory.read_u8(0xF5,"WRAM"),memory.read_u8(0x40,"WRAM"),memory.read_u8(0x50,"WRAM"),memory.read_u8(0x1F60,"WRAM"),emu.getregister("PC")))
  end
  f:write(table.concat({context[1],context[2],context[3],repeatIndex,restored,fade},",").."\n") f:flush()
 end end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@CONTEXTS@", ",".join(rows)).replace("@STAGE@", str(stage)).replace("@OBJECT@", str(obj)).replace("@BACKGROUND@", str(background)).replace("@MENU@", str(menu)).replace("@BRIGHT@", str(bright)).replace("@RESTORE_CONTEXT@",
    '-- X3 $00:A32A..A335 saves this on admission; the intro source did not.\n  if context[1]==2 then memory.write_u8(0x1F5B,15,"WRAM") end' if game == 'X3' else '')


def exit_restore_context_probe(game, contexts):
    """Isolate the native Escape restore path with reviewed resource selectors."""
    stage, obj, background, cursor, exit_cursor, pending, bright, mapped, maximum = {
        "X1": (0x1F7A, 0x1F08, 0x1F09, 0x1ED2, 9, 0x1EE9, 0xB3, 0xBDE, 12),
        "X2": (0x1FAD, 0x1F18, 0x1F19, 0x1EE2, 30, 0x1EFF, 0xB4, 0xA0E, 12),
        "X3": (0x1FAE, 0x1F18, 0x1F19, 0x1EE2, 30, 0x1EFF, 0xB4, 0xA0E, 14)}[game]
    # Reuse the bounded selector validation; Escape is available only in stages 1..8.
    restore_context_probe(game, contexts)
    if any(case['stage'] not in range(1, 9) for case in contexts):
        raise ValueError("Escape workloads require an eligible Maverick stage")
    rows = ["{" + ",".join(str(case[name]) for name in ('stage', 'objectTile', 'backgroundTile')) + "}" for case in contexts]
    return r'''
 local f=assert(io.open(ROOT.."/exit-restore-contexts.csv","w"))
 f:write("stage,objectTile,backgroundTile,repeat,loadInputAt,readyAt\n")
 local trace=assert(io.open(ROOT.."/exit-restore-frames.csv","w"))
 trace:write("stage,objectTile,backgroundTile,repeat,relative,brightness,pending,mapped,mapped_previous,mapped_pressed\n")
 for _,context in ipairs({@CONTEXTS@}) do for repeatIndex=1,2 do
  assert(savestate.load(ROOT.."/opened.State",true))
  memory.write_u8(@STAGE@,context[1],"WRAM")
  memory.write_u8(@OBJECT@,context[2],"WRAM")
  memory.write_u8(@BACKGROUND@,context[3],"WRAM")
  memory.write_u8(@CURSOR@,@EXIT_CURSOR@,"WRAM")
  @SET_STATE@
  step("exit-workload-prepare")
  local loadInput=nil local ready=nil
  for relative=0,511 do
   step("exit-workload",relative==0 and {Start=true} or nil)
   local pending=memory.read_u8(@PENDING@,"WRAM")
   if relative==0 then assert(pending~=0,"Escape denied; use full native weapon inventory") end
   local row={context[1],context[2],context[3],repeatIndex,relative,memory.read_u8(@BRIGHT@,"WRAM"),pending}
   for at=@MAPPED@,@MAPPED@+4,2 do row[#row+1]=memory.read_u16_le(at,"WRAM") end
   trace:write(table.concat(row,",").."\n")
   if relative>61 and loadInput==nil and row[9]==0 then loadInput=relative end
   if relative>90 and pending==0 then ready=relative break end
  end
  assert(loadInput and ready,"Escape workload failed to finish within its budget")
  f:write(table.concat({context[1],context[2],context[3],repeatIndex,loadInput,ready},",").."\n") f:flush()
 end end
 f:close() trace:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace('@CONTEXTS@', ','.join(rows)).replace('@STAGE@', str(stage)).replace('@OBJECT@', str(obj)).replace('@BACKGROUND@', str(background)).replace('@CURSOR@', str(cursor)).replace('@EXIT_CURSOR@', str(exit_cursor)).replace('@PENDING@', str(pending)).replace('@BRIGHT@', str(bright)).replace('@MAPPED@', str(mapped)).replace('@SET_STATE@', '' if game == 'X1' else 'memory.write_u8(0x1EDA,4,"WRAM") memory.write_u8(0x1EDB,0,"WRAM")')


def music_volume_probe(game):
    return r'''
 local domains=memory.getmemorydomainlist() local apu=nil
 for _,name in ipairs(domains) do if name:lower():find("apu") and memory.getmemorydomainsize(name)==65536 then apu=name break end end
 assert(apu,"Native APU RAM domain unavailable")
 local f=assert(io.open(ROOT.."/music-volume.csv","w"))
 f:write("transition,relative,d9,da,db,dc,dd,de,df\n")
 assert(savestate.load(ROOT.."/before.State",true))
 for _,transition in ipairs({"opening","closing"}) do
  for relative=0,159 do
   step("music-volume",relative<2 and {Start=true} or nil)
   local row={transition,relative}
   for at=0xD9,0xDF do row[#row+1]=memory.read_u8(at,apu) end
   f:write(table.concat(row,",").."\n")
  end
 end
 f:close() assert(savestate.load(ROOT.."/opened.State",true))
'''


def navigation_video_probe(game):
    """Record CPU input/cursors and consecutive, accurately rendered NMI images."""
    cursor, mapped = (0x1ED2, 0xBDE) if game == 'X1' else (0x1EE2, 0xA0E)
    return r'''
 assert(savestate.load(ROOT.."/opened.State",true))
 local f=assert(io.open(ROOT.."/navigation-video.csv","w"))
 f:write("index,button,relative,pressed,cursor\n")
 local index=0
 for _,button in ipairs({"Down","Right","Down","Left","Up"}) do
  for relative=0,2 do
   index=index+1 step("navigation-video",relative==0 and {[button]=true} or nil)
   f:write(table.concat({index,button,relative,memory.read_u16_le(@MAPPED@+4,"WRAM"),memory.read_u8(@CURSOR@,"WRAM")@DIVISOR@},",").."\n")
   dump("navigation-video-"..string.format("%02d",index))
  end
 end
 f:close() assert(savestate.load(ROOT.."/opened.State",true))
 @CLOSING@
'''.replace('@MAPPED@',str(mapped)).replace('@CURSOR@',str(cursor)).replace('@DIVISOR@','' if game=='X1' else '//2').replace('@CLOSING@',r'''
 local closing=assert(io.open(ROOT.."/navigation-close.csv","w"))
 closing:write("index,pressed,cursor\n")
 for index=1,6 do
  step("navigation-close",index==1 and {Down=true} or index==2 and {Start=true} or nil)
  closing:write(table.concat({index,memory.read_u16_le(0xA12,"WRAM"),memory.read_u8(0x1EE2,"WRAM")//2},",").."\n")
  dump("navigation-close-"..string.format("%02d",index))
 end
 closing:close() assert(savestate.load(ROOT.."/opened.State",true))
''' if game=='X2' else '')


def lighting_probe(game):
    if game != 'X3': raise ValueError('Saved scene brightness currently targets the reviewed X3 stage-2 branch')
    return r'''
 local f=assert(io.open(ROOT.."/scene-brightness.csv","w"))
 f:write("target,transition,relative,brightness,menu_phase,mapped,mapped_previous,mapped_pressed,saved_target\n")
 local savedAvailability=nil local lightingActive=true
 -- Match the engine's explicit unavailable-Zero policy through the native
 -- availability branch, then restore its condition before any gameplay runs.
 event.on_bus_exec(function()
  if not lightingActive then return end
  savedAvailability=memory.read_u8(0x1F5D,"WRAM")
  memory.write_u8(0x1F5D,savedAvailability|0x80,"WRAM")
 end,0xCBB2,"Lighting: unavailable Zero","System Bus")
 event.on_bus_exec(function()
  if savedAvailability==nil then return end
  memory.write_u8(0x1F5D,savedAvailability,"WRAM") savedAvailability=nil
 end,0xCC03,"Lighting: restore availability condition","System Bus")
 for target=0,15 do
  assert(savestate.load(ROOT.."/before.State",true))
  -- Admission itself must save the stage-2 brightness ($00:A32A..A335).
  memory.write_u8(0x1FAE,2,"WRAM") memory.write_u8(0xB4,target,"WRAM")
  for _,transition in ipairs({"opening","closing"}) do
   for relative=0,95 do
    step("scene-brightness",relative<2 and {Start=true} or nil)
    local row={target,transition,relative,memory.read_u8(0xB4,"WRAM"),memory.read_u8(0x1ED9,"WRAM")}
    for at=0xA0E,0xA12,2 do row[#row+1]=memory.read_u16_le(at,"WRAM") end
    row[#row+1]=memory.read_u8(0x1F5B,"WRAM")
    f:write(table.concat(row,",").."\n")
   end
   if transition=="opening" then
    assert(memory.read_u8(0x1ED9,"WRAM")==2,"Lighting experiment did not enter the native menu")
    assert(memory.read_u8(0x1F5B,"WRAM")==target,"Native admission did not preserve the requested brightness")
   end
  end
 end
 lightingActive=false f:close() assert(savestate.load(ROOT.."/opened.State",true))
'''


def timing_probe(game):
    player, mapped, menu = (0xBA8, 0xBDE, 0x1EC8) if game == "X1" else (0x9D8, 0xA0E, 0x1ED8)
    return """
 local f=assert(io.open(ROOT.."/timing.csv","w"))
 f:write("transition,relative,video,lag,d0,d1,d2,d3,brightness,menu_phase,menu_state,raw,raw_pressed,mapped,mapped_previous,mapped_pressed,x,y,vx,vy\\n")
 for _,transition in ipairs({"opening","closing"}) do
  assert(savestate.load(ROOT..(transition=="opening" and "/before.State" or "/opened.State"),true))
  for relative=0,95 do
   step("timing-"..transition,relative<2 and {Start=true} or nil)
   local row={transition,relative,emu.framecount(),emu.islagged()and 1 or 0}
   for a=0xD0,0xD3 do row[#row+1]=memory.read_u8(a,"WRAM") end
   row[#row+1]=memory.read_u8(@BRIGHTNESS@,"WRAM")
   row[#row+1]=memory.read_u8(@MENU@+1,"WRAM") row[#row+1]=memory.read_u8(@MENU@+2,"WRAM")
   row[#row+1]=memory.read_u16_le(@RAW@,"WRAM") row[#row+1]=memory.read_u16_le(@RAW@+4,"WRAM")
   for a=@MAPPED@,@MAPPED@+4,2 do row[#row+1]=memory.read_u16_le(a,"WRAM") end
   row[#row+1]=memory.read_u24_le(@PLAYER@+4,"WRAM") row[#row+1]=memory.read_u24_le(@PLAYER@+7,"WRAM")
   row[#row+1]=memory.read_s16_le(@PLAYER@+26,"WRAM") row[#row+1]=memory.read_s16_le(@PLAYER@+28,"WRAM")
   f:write(table.concat(row,",").."\\n")
  end
 end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
""".replace("@PLAYER@", str(player)).replace("@MAPPED@", str(mapped)).replace("@RAW@", str(0xA7 if game == "X1" else 0xA8)).replace("@MENU@", str(menu)).replace("@BRIGHTNESS@", str(0xB3 if game == "X1" else 0xB4))


def control_trace(game):
    player = 0xBA8 if game == "X1" else 0x9D8
    return '''
 local trace=assert(io.open(ROOT.."/control-writes.csv","w"))
 trace:write("frame,address,value,pc,dp,p,d0,d1,d2,d3,input,pressed,player_held,player_previous,player_pressed,label\\n")
 for _,address in ipairs({0xD1,0xD2,0xD3,0xB4,0x1ED9,0x1EDA,0x1EDB,0x1F37,@PLAYER@+0x36,@PLAYER@+0x38,@PLAYER@+0x3A}) do
  for _,bank in ipairs({0,0x7E0000,0x800000}) do
   event.on_bus_write(function(at,value)
    local row={emu.framecount()+1,at,value,emu.getregister("PC"),emu.getregister("D"),emu.getregister("P")}
    for a=0xD0,0xD3 do row[#row+1]=memory.read_u8(a,"WRAM") end
    row[#row+1]=memory.read_u16_le(@INPUT@,"WRAM")
    row[#row+1]=memory.read_u16_le(@INPUT@+4,"WRAM")
    for a=@PLAYER@+0x36,@PLAYER@+0x3A,2 do row[#row+1]=memory.read_u16_le(a,"WRAM") end
    row[#row+1]=traceLabel
    trace:write(table.concat(row,",").."\\n") trace:flush()
   end,address+bank,"Pause control "..address..":"..bank,"System Bus")
  end
 end
'''.replace("@PLAYER@", str(player)).replace("@INPUT@", str(0xA7 if game == "X1" else 0xA8))


def page_probe():
    return '''
 for _,button in ipairs({"R","L","Right","Left"}) do
  assert(savestate.load(ROOT.."/opened.State",true))
  for i=1,72 do
   step("page-"..button,i<=2 and {[button]=true} or nil)
   if i%8==0 then client.screenshot(ROOT.."/page-"..button.."-"..i..".png") end
  end
  dump("page-"..button.."-settled")
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def inventory_setup(game):
    # Controlled inventory experiment, not a controller-only gameplay route.
    if game == "X1":
        return '''
 for slot=0,7 do memory.write_u8(0x1F88+slot*2,0x5C,"WRAM") end
 for slot=0,3 do memory.write_u8(0x1F83+slot,0x8E,"WRAM") end
 memory.write_u8(0x1F99,0x0F,"WRAM")
 memory.write_u8(0x1F9A,0x20,"WRAM")
 memory.write_u8(0xBCF,0x20,"WRAM")
'''
    if game == "X3":
        return """
 for slot=0,8 do memory.write_u8(0x1FBC+slot*2,0x5C,"WRAM") end
 for slot=0,3 do memory.write_u8(0x1FB7+slot,0x8E,"WRAM") end
 memory.write_u8(0x1FD1,0x0F,"WRAM")
 memory.write_u8(0x1FD2,0x20,"WRAM")
 memory.write_u8(0x9FF,0x20,"WRAM")
"""
    if game != "X2":
        raise ValueError("Unsupported full-inventory game")
    return '''
 for slot=0,9 do memory.write_u8(0x1FBB+slot*2,0x5C,"WRAM") end
 for slot=0,3 do memory.write_u8(0x1FB6+slot,0x8E,"WRAM") end
 memory.write_u8(0x1FD0,0x0F,"WRAM")
 memory.write_u8(0x1FD1,0x20,"WRAM")
 memory.write_u8(0x9FF,0x20,"WRAM")
'''


def armor_probe(game):
    if game not in ("X1", "X2", "X3"):
        raise ValueError("Unsupported armor game")
    return '''
 for mask=0,15 do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(@ARMOR@,mask,"WRAM")
  for i=1,2 do step("armor-open",{Start=true}) end
  for i=1,90 do step("armor-settle") end
  dump("armor-"..mask)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@ARMOR@", str({"X1": 0x1F99, "X2": 0x1FD0, "X3": 0x1FD1}[game]))


def meter_probe(game):
    if game == "X1":
        return '''
 for value=0,28 do
  assert(savestate.load(ROOT.."/before.State",true))
  for slot=0,7 do memory.write_u8(0x1F88+slot*2,0x40|value,"WRAM") end
  for slot=0,3 do memory.write_u8(0x1F83+slot,0x80|(value%15),"WRAM") end
  local capacity=16+2*(value%9)
  memory.write_u8(0x1F9A,capacity,"WRAM")
  memory.write_u8(0xBCF,math.min(capacity,math.max(1,value+1)),"WRAM")
  memory.write_u8(0x1F80,value%10,"WRAM")
  for i=1,2 do step("meter-open",{Start=true}) end
  for i=1,90 do step("meter-settle") end
  dump("meter-"..value)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''
    if game == "X3":
        return meter_probe("X2").replace("0x1FBB", "0x1FBC").replace("0x1FB6", "0x1FB7").replace("0x1FD1", "0x1FD2").replace("0x1FB3", "0x1FB4")
    if game != "X2":
        raise ValueError("Unsupported meter game")
    return '''
 for value=0,28 do
  assert(savestate.load(ROOT.."/before.State",true))
  for slot=0,9 do memory.write_u8(0x1FBB+slot*2,0x40|value,"WRAM") end
  for slot=0,3 do memory.write_u8(0x1FB6+slot,0x80|(value%15),"WRAM") end
  local capacity=16+2*(value%9)
  memory.write_u8(0x1FD1,capacity,"WRAM")
  memory.write_u8(0x9FF,math.min(capacity,math.max(1,value+1)),"WRAM")
  memory.write_u8(0x1FB3,value%10,"WRAM")
  for i=1,2 do step("meter-open",{Start=true}) end
  for i=1,90 do step("meter-settle") end
  dump("meter-"..value)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def preview_probe(game):
    if game == "X1":
        return '''
 for cursor=0,8 do
  assert(savestate.load(ROOT.."/opened.State",true))
  if cursor>=5 then
   for i=1,2 do step("preview-right",{Right=true}) end
   for i=1,12 do step("preview-settle") end
  end
  for row=1,cursor>=5 and cursor-5 or cursor do
   for i=1,2 do step("preview-down",{Down=true}) end
   for i=1,12 do step("preview-settle") end
  end
  dump("preview-"..cursor)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''
    if game not in ("X2", "X3"):
        raise ValueError("Unsupported preview game")
    return '''
 assert(savestate.load(ROOT.."/opened.State",true))
 dump("preview-0")
 for cursor=1,10 do
  for i=1,2 do step("preview-down",{Down=true}) end
  for i=1,12 do step("preview-settle") end
  dump("preview-"..cursor)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def navigation_probe(game):
    if game in ("X2", "X3"):
        source = """
 local f=assert(io.open(ROOT.."/navigation.csv","w"))
 f:write("layout,from,button,to,phase,mapped,raw\\n")
 local observedMapped,observedRaw=0,0
 for _,pc in ipairs({0x00C75E,0x00C83C,0x00C93F}) do
  event.on_bus_exec(function()
   observedMapped=observedMapped|memory.read_u16_le(0x0A12,"WRAM")
   observedRaw=observedRaw|memory.read_u16_le(0x00A8,"WRAM")
  end,pc,"X3 mapped menu input "..pc,"System Bus")
 end
 local buttons={{"up",{Up=true}},{"down",{Down=true}},{"left",{Left=true}},{"right",{Right=true}},
  {"up-down",{Up=true,Down=true}},{"left-right",{Left=true,Right=true}}}
 for _,layout in ipairs({"full","sparse","no-tanks"}) do
  for cursor=0,15 do if cursor~=10 then for _,button in ipairs(buttons) do
   assert(savestate.load(ROOT.."/opened.State",true))
   for slot=0,8 do
    memory.write_u8(0x1FBC+slot*2,layout=="sparse" and (slot==0 or slot==2 or slot==6) and 0x5C or layout=="sparse" and 0 or 0x5C,"WRAM")
   end
   for slot=0,3 do
    memory.write_u8(0x1FB7+slot,layout=="no-tanks" and 0 or layout=="sparse" and (slot%2==0 and 0x80 or 0x87) or 0x8E,"WRAM")
   end
   memory.write_u8(0x1EE2,cursor*2,"WRAM")
   memory.write_u8(0x1EDA,cursor<11 and 0 or cursor<15 and 2 or 4,"WRAM")
   memory.write_u8(0x1EDB,0,"WRAM") memory.write_u8(0x1F00,0,"WRAM")
   step("navigation-prepare")
   observedMapped=0 observedRaw=0
   for i=1,2 do step("navigation-"..button[1],button[2]) end
   f:write(table.concat({layout,cursor,button[1],memory.read_u8(0x1EE2,"WRAM")/2,memory.read_u8(0x1ED9,"WRAM"),observedMapped,observedRaw},",").."\\n")
  end end end
 end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
"""
        if game == 'X2':
            source = source.replace('0x00C75E,0x00C83C,0x00C93F','0x00C1C1,0x00C253,0x00C301')
            source = source.replace('X3 mapped menu input','X2 mapped menu input').replace('for slot=0,8 do','for slot=0,9 do')
            source = source.replace('if cursor~=10 then','if true then').replace('0x1FBC','0x1FBB').replace('0x1FB7','0x1FB6')
        return source

    if game != "X1":
        raise ValueError("Cursor table experiments are currently reviewed for X1 only")
    return '''
 local f=assert(io.open(ROOT.."/navigation.csv","w"))
 f:write("layout,from,button,to,phase\\n")
 local buttons={
  {"up",{Up=true}},{"down",{Down=true}},{"left",{Left=true}},{"right",{Right=true}},
  {"up-down",{Up=true,Down=true}},{"left-right",{Left=true,Right=true}}}
 for _,layout in ipairs({"full","sparse","no-tanks"}) do
  for cursor=0,13 do for _,button in ipairs(buttons) do
   assert(savestate.load(ROOT.."/opened.State",true))
   for slot=0,7 do
    memory.write_u8(0x1F88+slot*2,layout=="sparse" and (slot==0 or slot==2 or slot==6) and 0x5C or layout=="sparse" and 0 or 0x5C,"WRAM")
   end
   for slot=0,3 do
    memory.write_u8(0x1F83+slot,layout=="no-tanks" and 0 or layout=="sparse" and (slot%2==0 and 0x80 or 0x87) or 0x8E,"WRAM")
   end
   memory.write_u8(0x1ED2,cursor,"WRAM")
   step("navigation-prepare")
   for i=1,2 do step("navigation-"..button[1],button[2]) end
   f:write(table.concat({layout,cursor,button[1],memory.read_u8(0x1ED2,"WRAM"),memory.read_u8(0x1EC9,"WRAM")},",").."\\n")
  end end
 end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def ride_armor_probe(game):
    if game != "X3":
        raise ValueError("Ride Armor menu icons are reviewed for X3 only")
    return """
 for mask=0,15 do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1FD7,mask,"WRAM")
  for i=1,2 do step("ride-armor-open",{Start=true}) end
  for i=1,90 do step("ride-armor-settle") end
  dump("ride-armor-"..mask)
 end
 assert(savestate.load(ROOT.."/opened.State",true))
"""


def reserve_activation_probe(game):
    if game != "X1":
        raise ValueError("Reserve activation experiments are currently reviewed for X1 only")
    return '''
 local f=assert(io.open(ROOT.."/reserve-activation.csv","w"))
 f:write("health,index,loaded,health_per_step,first_gain,updates_until_gain\\n")
 local index,loaded,perStep
 event.on_bus_exec(function()
  index=emu.getregister("X")%256 loaded=emu.getregister("A")%256
 end,0x80C706,"X1 reserve activation read","System Bus")
 event.on_bus_exec(function() perStep=memory.read_u8(0x1ED9,"WRAM") end,0x80C70E,"X1 reserve activation result","System Bus")
 for health=1,31 do
  assert(savestate.load(ROOT.."/opened.State",true))
  memory.write_u8(0xBCF,health,"WRAM") memory.write_u8(0x1ED2,10,"WRAM")
  index=nil loaded=nil perStep=nil
  step("reserve-prepare") step("reserve-activate",{Y=true})
  local gain,age=0,0
  for i=1,16 do
   step("reserve-drain")
   gain=memory.read_u8(0xBCF,"WRAM")%128-health age=i
   if gain~=0 then break end
  end
  assert(index~=nil and loaded~=nil and perStep~=nil,"Native reserve activation hook did not execute")
  f:write(table.concat({health,index,loaded,perStep,gain,age},",").."\\n") f:flush()
 end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def exit_timing_probe(game):
    stage,cursor,value,pending,bright,menu,player,mapped = {
      "X1":(0x1F7A,0x1ED2,9,0x1EE9,0xB3,0x1EC8,0xBA8,0xBDE),
      "X2":(0x1FAD,0x1EE2,30,0x1EFF,0xB4,0x1ED8,0x9D8,0xA0E),
      "X3":(0x1FAE,0x1EE2,30,0x1EFF,0xB4,0x1ED8,0x9D8,0xA0E)}[game]
    return """
 assert(savestate.load(ROOT.."/opened.State",true))
 local originalStage=memory.read_u8(@STAGE@,"WRAM")
 -- An intro reference temporarily passes only the paused eligibility read. Restore its stage
 -- before the wait/fade/resource reload, so no scene is loaded with another stage's context.
 if originalStage==0 then memory.write_u8(@STAGE@,1,"WRAM") end
 memory.write_u8(@CURSOR@,@VALUE@,"WRAM")
 @SET_STATE@
 step("exit-timing-prepare")
 local f=assert(io.open(ROOT.."/exit-timing.csv","w"))
 f:write("relative,lag,brightness,menu_phase,menu_state,pending,d0,d1,d2,d3,player_state,player_substate,x,y,mapped,mapped_previous,mapped_pressed,stage\\n")
 for relative=0,239 do
  step("exit-timing",relative==0 and {Start=true} or nil)
  if relative==0 then
   assert(memory.read_u8(@PENDING@,"WRAM")~=0,"Native exit was denied")
   memory.write_u8(@STAGE@,originalStage,"WRAM")
  end
  local row={relative,emu.islagged()and 1 or 0,memory.read_u8(@BRIGHT@,"WRAM"),memory.read_u8(@MENU@+1,"WRAM"),
   memory.read_u8(@MENU@+2,"WRAM"),memory.read_u8(@PENDING@,"WRAM")}
  for at=0xD0,0xD3 do row[#row+1]=memory.read_u8(at,"WRAM") end
  row[#row+1]=memory.read_u8(@PLAYER@+2,"WRAM") row[#row+1]=memory.read_u8(@PLAYER@+3,"WRAM")
  row[#row+1]=memory.read_u24_le(@PLAYER@+4,"WRAM") row[#row+1]=memory.read_u24_le(@PLAYER@+7,"WRAM")
  for at=@MAPPED@,@MAPPED@+4,2 do row[#row+1]=memory.read_u16_le(at,"WRAM") end
  row[#row+1]=memory.read_u8(@STAGE@,"WRAM")
  f:write(table.concat(row,",").."\\n")
 end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
""".replace("@STAGE@",str(stage)).replace("@CURSOR@",str(cursor)).replace("@VALUE@",str(value)).replace("@PENDING@",str(pending)).replace("@BRIGHT@",str(bright)).replace("@MENU@",str(menu)).replace("@PLAYER@",str(player)).replace("@MAPPED@",str(mapped)).replace("@SET_STATE@", "" if game=="X1" else 'memory.write_u8(0x1EDA,4,"WRAM") memory.write_u8(0x1EDB,0,"WRAM")')


def exit_eligibility_probe(game):
    addresses = {"X1": (0x1F7A,0x1F7B,0x1ED2,9,0x1EE9,0x1F88,8),
                 "X2": (0x1FAD,0x1FAE,0x1EE2,30,0x1EFF,0x1FBB,10),
                 "X3": (0x1FAE,0x1FAF,0x1EE2,30,0x1EFF,0x1FBC,9)}[game]
    stage,variant,cursor,exit_cursor,pending,weapons,count = addresses
    return """
 local f=assert(io.open(ROOT.."/exit-eligibility.csv","w"))
 f:write("stage,variant,inventory,allowed\\n")
 for stage=0,14 do for _,variant in ipairs({0,4}) do for owned=0,@COUNT@+1 do
  assert(savestate.load(ROOT.."/opened.State",true))
  -- Only the paused eligibility reader sees these private context bytes. Restore before any stage transition.
  memory.write_u8(@STAGE@,stage,"WRAM") memory.write_u8(@VARIANT@,variant,"WRAM")
  for slot=0,@LAST@ do memory.write_u8(@WEAPONS@+slot*2,(owned==1 or owned>=2 and slot==owned-2) and 0x5C or 0,"WRAM") end
  memory.write_u8(@CURSOR@,@EXIT_CURSOR@,"WRAM")
  @SET_STATE@
  step("exit-prepare") step("exit-admission",{Start=true})
  f:write(table.concat({stage,variant,owned,memory.read_u8(@PENDING@,"WRAM")~=0 and 1 or 0},",").."\\n")
 end end end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
""".replace("@STAGE@",str(stage)).replace("@VARIANT@",str(variant)).replace("@COUNT@",str(count)).replace("@LAST@",str(count-1)).replace("@WEAPONS@",str(weapons)).replace("@CURSOR@",str(cursor)).replace("@EXIT_CURSOR@",str(exit_cursor)).replace("@PENDING@",str(pending)).replace("@SET_STATE@", "" if game=="X1" else 'memory.write_u8(0x1EDA,4,"WRAM") memory.write_u8(0x1EDB,0,"WRAM")')


def empty_reserve_probe(game):
    if game != "X1":
        raise ValueError("Empty reserve underflow is reviewed for X1 only")
    return """
 local f=assert(io.open(ROOT.."/empty-reserve.csv","w"))
 f:write("layout,health,selected,relative,hp,cursor,state,gain_step,tank0,tank1,tank2,tank3\\n")
 local layouts={{name="all-empty",selected=0,values={0,0,0,0}},
  {name="before-fill",selected=0,values={0,7,0,0}},
  {name="last-empty",selected=3,values={7,7,7,0}}}
 for _,layout in ipairs(layouts) do for _,hp in ipairs({1,10,12,31}) do
  assert(savestate.load(ROOT.."/before.State",true))
  for slot=0,3 do memory.write_u8(0x1F83+slot,0x80|layout.values[slot+1],"WRAM") end
  memory.write_u8(0xBCF,hp,"WRAM")
  for i=1,2 do step("empty-reserve-open",{Start=true}) end
  for i=1,90 do step("empty-reserve-opening") end
  memory.write_u8(0x1ED2,10+layout.selected,"WRAM")
  step("empty-reserve-prepare")
  for relative=0,68 do
   step("empty-reserve-transfer",relative==0 and {Y=true} or nil)
   local row={layout.name,hp,layout.selected,relative,memory.read_u8(0xBCF,"WRAM"),memory.read_u8(0x1ED2,"WRAM"),
    memory.read_u8(0x1ECA,"WRAM"),memory.read_u8(0x1ED9,"WRAM")}
   for slot=0,3 do row[#row+1]=memory.read_u8(0x1F83+slot,"WRAM") end
   f:write(table.concat(row,",").."\\n")
   if hp==10 and (relative==4 or relative==60 or relative==64) then dump("empty-"..layout.name.."-"..relative) end
  end
 end end
 f:close()
 assert(savestate.load(ROOT.."/opened.State",true))
"""


def lua(output, wait, boot, stage=None, settle=150, skip_dialogue=0, probe="", state="", trace="", inventory="", game=None, stage_armor=None):
    root = output.as_posix()
    if "]]" in root:
        raise ValueError("Lua delimiter in output path")
    return '''local ROOT = [[%s]]
local function main()
 local traceLabel="prepare"
 client.SetSoundOn(false)
 if movie.isloaded() then movie.stop() end
 %s
 client.unpause()
 %s
 event.onframeend(function()
  if emu.framecount()%%120==0 then
   local f=assert(io.open(ROOT.."/progress.txt","w"))
   f:write(emu.framecount()..":"..memory.read_u8(0xD1,"WRAM")..":"..memory.read_u8(0xD2,"WRAM")) f:close()
  end
 end,"Pause capture progress")
 %s
 local log=assert(io.open(ROOT.."/frames.csv","w"))
 log:write("frame,label,buttons,d0,d1,d2,d3,d4,d5,d6,d7\\n")
 local function step(label,pad)
  traceLabel=label
  local buttons={Up=false,Down=false,Left=false,Right=false,A=false,B=false,X=false,Y=false,L=false,R=false,Start=false,Select=false}
  for k,v in pairs(pad or {}) do buttons[k]=v end
  joypad.set(buttons,1) emu.frameadvance()
  if label:sub(1,7)=="buffer-" then return end
  local row={emu.framecount(),label,pad and next(pad) or ""}
  for i=0xD0,0xD7 do row[#row+1]=memory.read_u8(i,"WRAM") end
  log:write(table.concat(row,",").."\\n")
 end
 local function dump(label)
  local dir=ROOT.."/"..label
  client.screenshot(dir..".png")
  local available={}
  for _,domain in pairs(memory.getmemorydomainlist()) do available[domain]=true end
  -- Some cores do not expose CGRAM/OAM. An unknown name silently falls
  -- back to the current domain in this host; never label WRAM as PPU evidence.
  local inventory=assert(io.open(ROOT.."/memory-domains.txt","w"))
  for _,domain in pairs(memory.getmemorydomainlist()) do
   inventory:write(domain..","..memory.getmemorydomainsize(domain).."\\n")
  end
  inventory:close()
  for _,domain in ipairs({"WRAM","VRAM","CGRAM","OAM"}) do
   if available[domain] then
   local n=memory.getmemorydomainsize(domain)
   local f=assert(io.open(dir.."-"..domain..".bin","wb"))
   for at=0,n-1,1024 do
    local bytes=memory.read_bytes_as_array(at,math.min(1024,n-at),domain)
    local first=bytes[0]~=nil and 0 or 1 local chars={}
    for j=first,first+math.min(1024,n-at)-1 do chars[#chars+1]=string.char(bytes[j]) end
    f:write(table.concat(chars))
   end
   f:close()
   end
  end
  local f=assert(io.open(dir.."-DMA.bin","wb"))
  for at=0x4300,0x437F do f:write(string.char(memory.read_u8(at,"System Bus"))) end
  f:close()
  savestate.save(dir..".State",true)
 end
 client.unpause()
 local boot=%s
 for i=1,%d do
  step("prepare",boot and {Start=i%%120<4} or nil)
  if boot and memory.read_u8(0xD1,"WRAM")==4 and memory.read_u8(0xD2,"WRAM")==4 then break end
 end
 if boot then for i=1,%d do step("settle") end end
 for i=1,%d do step("skip-dialogue",{Start=true}) end
 if %d>0 then for i=1,240 do step("after-dialogue") end end
 %s
 dump("before")
 for i=1,2 do step("open",{Start=true}) end
 for i=1,90 do
  step("opening")
  if i<=40 and i%%2==0 then client.screenshot(ROOT.."/opening-"..i..".png") end
 end
 %s
 dump("opened")
 %s
 for _,button in ipairs({"Down","Down","Right","Down","Left","Up","L","R"}) do
  for i=1,2 do step(button,{[button]=true}) end
  for i=1,12 do step("settle") end
  dump("input-"..button.."-"..emu.framecount())
 end
 for i=1,2 do step("close",{Start=true}) end
 for i=1,90 do step("closing") end
 dump("closed") log:close()
 local done=assert(io.open(ROOT.."/done.txt","w")) done:write("OK") done:close()
end
local ok,err=xpcall(main,debug.traceback)
if not ok then local f=assert(io.open(ROOT.."/error.txt","w")) f:write(tostring(err)) f:close() end
client.exit()
''' % (root, state, trace, ('local route=assert(loadfile([[' + (Path(__file__).resolve().parents[1] / 'bizhawk/MMX1_StageRoute.lua').as_posix() + ']]))(); route.prepareStageSelect(ROOT); ' + (f'memory.write_u8(0x1F99,{stage_armor},"WRAM"); ' if stage_armor is not None else '') + 'route.selectStage(ROOT,' + str(stage) + ')') if stage is not None else '', "true" if boot else "false", wait, settle, skip_dialogue, skip_dialogue, inventory,
       f'assert(memory.read_u8({0x1EC9 if game == "X1" else 0x1ED9},"WRAM")=={4 if game == "X1" else 2},"Native equipment menu did not open; verify gameplay preparation")' if game else '', probe)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("rom", "output", "bizhawk"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--movie", type=Path)
    parser.add_argument("--state", type=Path)
    parser.add_argument("--wait-frames", type=int, default=120)
    parser.add_argument("--timeout-seconds", type=int, help="Bound a long private capture explicitly (60..7200 seconds)")
    parser.add_argument("--boot", action="store_true")
    parser.add_argument("--settle-frames", type=int, default=150)
    parser.add_argument("--skip-dialogue-frames", type=int, default=0)
    parser.add_argument("--probe-buffering", action="store_true")
    parser.add_argument("--buffer-action", action="append", choices=("B", "A", "Y", "Start"), help="Repeat to select buffering actions; default B/A/Y")
    parser.add_argument("--buffer-offset-start", type=int, default=0)
    parser.add_argument("--buffer-offset-end", type=int, default=48)
    parser.add_argument("--probe-pages", action="store_true")
    parser.add_argument("--probe-opening-input", action="store_true", help="Trace mapped input sampling during native menu entry")
    parser.add_argument("--probe-timing", action="store_true", help="Record original opening/closing brightness, lag and input clocks")
    parser.add_argument("--probe-scene-brightness", action="store_true", help="Trace all 16 saved X3 scene brightness values through native admission and return")
    parser.add_argument("--probe-music-volume", action="store_true", help="Read native APU music-volume envelope during pause/resume")
    parser.add_argument("--probe-navigation-video", action="store_true", help="Capture consecutive CPU cursor and native NMI navigation images; requires accurate video")
    parser.add_argument("--trace-restore-queues", action="store_true", help="Trace X2 pause restore subroutines and native transfer queues")
    parser.add_argument("--probe-restore-contexts", type=Path, help="JSON list of controlled stage/objectTile/backgroundTile transfer workloads; not scene captures")
    parser.add_argument("--probe-exit-restore-contexts", type=Path, help="Controlled Escape restore workloads, requires full inventory and eligible stages")
    parser.add_argument("--trace-control", action="store_true")
    parser.add_argument("--full-inventory", action="store_true", help="Controlled reviewed inventory flags; not a controller-only route")
    parser.add_argument("--probe-armor", action="store_true", help="Capture sixteen reviewed armor combinations")
    parser.add_argument("--probe-armor-dash", action="store_true", help="Controlled X2/X3 inventory and jump/dash input traces")
    parser.add_argument("--probe-buster", action="store_true", help="Controlled X3 unarmored normal/semi/charged projectile traces")
    parser.add_argument("--probe-buster-charge", action="store_true", help="Controlled X3 charge/admission boundaries and arm-state traces")
    parser.add_argument("--probe-buster-arms", action="store_true", help="Equipped X1/X2/X3 arm-upgrade projectile dispatch traces")
    parser.add_argument("--probe-charge-particles", action="store_true", help="Observe equipped X2/X3 charge particle sheets, attributes and native palette snapshots")
    parser.add_argument("--probe-player-armor-poses", action="store_true", help="Capture native upgraded firing and X3 upward-dash image/PPU pairs")
    parser.add_argument("--reload-armor-pose-stage", action="store_true", help="Rebuild native stage resources after each controlled armor inventory change")
    parser.add_argument("--armor-pose-checkpoint", type=int, help="Select an original checkpoint within the already initialized stage during armor pose reload")
    parser.add_argument("--probe-armor-neon", action="store_true", help="Equipped X2/X3 arms/boots Neon Jump input trace")
    parser.add_argument("--probe-saber-neon", action="store_true", help="X3 stored saber and horizontal/upward dash jump-window trace")
    parser.add_argument("--probe-armor-body", action="store_true", help="Controlled X3 post-hit body-barrier recovery and lifetime")
    parser.add_argument("--probe-armor-head", action="store_true", help="Controlled X3 helmet-chip health and reserve recovery")
    parser.add_argument("--probe-hyper-charge", action="store_true", help="Controlled X3 Hyper Charge inventory/energy and normal Shot inputs; logic-only")
    parser.add_argument("--probe-item-tracer", action="store_true", help="Controlled X2 helmet/menu selection and ordinary Shot inputs")
    parser.add_argument("--probe-armor-terrain", action="store_true", help="Controlled X1 head/boot breakable-map interaction")
    parser.add_argument("--giga-window-boundaries", action="store_true", help="Controlled Player-relative Y writes to isolate Giga window boundary arithmetic")
    parser.add_argument("--giga-raster", action="store_true", help="Capture completed X2 Giga window/PPU buffers at the native Player dispatcher")
    parser.add_argument("--giga-pose-armor", type=int, choices=range(16), help="Rebuild original X2 stage resources with this inventory before Giga pose capture")
    parser.add_argument("--probe-giga-crush", action="store_true", help="Controlled X2 body-weapon admission through the original menu")
    parser.add_argument("--probe-meters", action="store_true", help="Capture reviewed HP, capacity, lives and energy meter combinations")
    parser.add_argument("--probe-preview", action="store_true", help="Capture reviewed weapon-preview palettes; requires full inventory")
    parser.add_argument("--x2-zero-parts", type=int, help="Controlled X2 recovered-part mask before menu initialization (0..7)")
    parser.add_argument("--probe-zero-parts", action="store_true", help="Capture X2 Zero-part display masks before/after all eight stage weapons")
    parser.add_argument("--probe-ride-armor", action="store_true", help="Capture reviewed X3 Ride Armor menu icons")
    parser.add_argument("--probe-navigation", action="store_true", help="Generate reviewed X1/X2/X3 cursor transition tables")
    parser.add_argument("--probe-exit-timing", action="store_true", help="Record native exit confirmation wait/fade and player return")
    parser.add_argument("--probe-exit-eligibility", action="store_true", help="Trace paused native stage-exit admission without traversing scenes")
    parser.add_argument("--probe-empty-reserve", action="store_true", help="Trace X1 empty-reserve underflow and compaction")
    parser.add_argument("--accurate-video", action="store_true", help="Throttle the private emulator to render dynamic reference frames without fast-forward skipping")
    parser.add_argument("--probe-reserve-images", action="store_true", help="Capture a focused X2/X3 reserve display sequence")
    parser.add_argument("--probe-reserve-transfer", action="store_true", help="Trace X2/X3 reserve transfer, compaction, mapped input and sound")
    parser.add_argument("--probe-reserve", action="store_true", help="Trace reviewed X1 reserve activation and first HP gain")
    parser.add_argument("--x1-stage", type=int, choices=range(1, 9))
    parser.add_argument("--x1-stage-armor", type=int, choices=range(16), help="Set inventory at Stage Select before native X1 stage/graphics initialization")
    args = parser.parse_args()
    if args.giga_window_boundaries and not (args.giga_raster and args.probe_giga_crush):
        raise ValueError("Giga boundaries require --probe-giga-crush --giga-raster")
    if args.giga_raster and not args.probe_giga_crush:
        raise ValueError("Giga raster capture requires --probe-giga-crush")
    if args.giga_pose_armor is not None and not args.probe_giga_crush:
        raise ValueError("Giga pose inventory requires --probe-giga-crush")
    if args.timeout_seconds is not None and not 60 <= args.timeout_seconds <= 7200:
        raise ValueError("Capture timeout must be between 60 and 7200 seconds")
    if args.reload_armor_pose_stage and not args.probe_player_armor_poses:
        raise ValueError("Armor pose stage reload requires --probe-player-armor-poses")
    if args.armor_pose_checkpoint is not None and not args.reload_armor_pose_stage:
        raise ValueError("Armor pose checkpoint selection requires --reload-armor-pose-stage")
    if args.probe_navigation_video and not args.accurate_video:
        raise ValueError("Consecutive navigation images require --accurate-video")
    rom, emulator, output = (p.resolve() for p in (args.rom, args.bizhawk, args.output))
    payload = rom.read_bytes()
    if len(payload) % 32768 == 512:
        payload = payload[512:]
    sha1 = hashlib.sha1(payload).hexdigest().upper()
    game = REVISIONS.get(sha1)
    if game is None or not 0 <= args.wait_frames <= 10000 or not 0 <= args.settle_frames <= 10000 or not 0 <= args.skip_dialogue_frames <= 3600:
        raise ValueError("Unsupported ROM revision or preparation length")
    core=preferred_core(game)
    if args.state:validate_state_core(args.state,core)
    if (args.probe_restore_contexts or args.probe_exit_restore_contexts) and sha1 == "C65216760BA99178100A10D98457CF11496C2097":
        raise ValueError("Restore workload addresses target X1 USA revision 0, not revision 1")
    if args.probe_exit_restore_contexts and not args.full_inventory:
        raise ValueError("Escape workload capture requires --full-inventory")
    if not 0 <= args.buffer_offset_start <= args.buffer_offset_end <= 95:
        raise ValueError("Invalid buffering offset range")
    if args.x2_zero_parts is not None and (game != "X2" or not 0 <= args.x2_zero_parts <= 7):
        raise ValueError("Recovered-part setup requires X2 and a mask from 0 through 7")
    if args.probe_preview and not args.full_inventory:
        raise ValueError("Weapon preview capture requires --full-inventory")
    if output.exists() and any(output.iterdir()):
        raise ValueError("Use an absent or empty capture directory")
    output.mkdir(parents=True, exist_ok=True)
    user_config = emulator.parent / "config.ini"
    protected = {p: digest(p) for p in (rom, user_config)}
    config = json.loads(user_config.read_text(encoding="utf-8-sig"))
    for entry in config["PathEntries"]["Paths"]:
        if entry["Type"] == "Firmware":
            p = Path(entry["Path"])
            entry["Path"] = str(p if p.is_absolute() else (emulator.parent / p).resolve())
        else:
            p = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            p.mkdir(parents=True, exist_ok=True)
            entry["Path"] = str(p)
    config.update(SoundEnabled=False, SoundThrottle=False, ClockThrottle=args.accurate_video,
                  VSyncThrottle=False, Unthrottled=not args.accurate_video, SpeedPercent=100, RunInBackground=True,
                  AcceptBackgroundInput=False, SingleInstanceMode=False, StartPaused=True,
                  SkipLagFrame=False, FrameSkip=0, AutoMinimizeSkipping=False)
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    config["PreferredCores"]["SNES"] = core
    private_config = output / "config.json"
    private_config.write_text(json.dumps(config), encoding="utf-8")
    script = output / "capture.lua"
    if args.x1_stage is not None and (args.movie or game != "X1" or sha1 != "449A00631208FBCC8D58209E66D0D488674B7FB1"):
        raise ValueError("The Stage Select route requires the pinned X1 USA fresh boot")
    if args.x1_stage_armor is not None and args.x1_stage is None:
        raise ValueError("Stage armor requires the native X1 Stage Select route")
    if args.state and (args.movie or args.boot or args.x1_stage):
        raise ValueError("A native state cannot be combined with movie or boot routing")
    state_lua = ""
    if args.state:
        source_state = args.state.resolve()
        protected[source_state] = digest(source_state)
        state_copy = output / "source.State"
        shutil.copyfile(source_state, state_copy)
        if "]]" in state_copy.as_posix():
            raise ValueError("Lua delimiter in state path")
        state_lua = "assert(savestate.load([[" + state_copy.as_posix() + "]],true))"
    script.write_text(lua(output, args.wait_frames, args.boot, args.x1_stage, args.settle_frames, args.skip_dialogue_frames,
                          (buffer_probe(game, args.buffer_offset_start, args.buffer_offset_end, args.buffer_action) if args.probe_buffering else "") +
                          (page_probe() if args.probe_pages else "") + (timing_probe(game) if args.probe_timing else "") +
                          (restore_queue_probe(game) if args.trace_restore_queues else "") +
                          (restore_context_probe(game, json.loads(args.probe_restore_contexts.read_text(encoding="utf-8"))) if args.probe_restore_contexts else "") +
                          (exit_restore_context_probe(game, json.loads(args.probe_exit_restore_contexts.read_text(encoding="utf-8"))) if args.probe_exit_restore_contexts else "") +
                          (lighting_probe(game) if args.probe_scene_brightness else "") +
                          (music_volume_probe(game) if args.probe_music_volume else "") +
                          (navigation_video_probe(game) if args.probe_navigation_video else "") +
                          (opening_input_probe(game) if args.probe_opening_input else "") + (armor_probe(game) if args.probe_armor else "") +
                          (armor_dash_probe(game) if args.probe_armor_dash else "") +
                          (buster_probe(game) if args.probe_buster else "") +
                          (buster_charge_probe(game) if args.probe_buster_charge else "") +
                          (buster_arms_probe(game) if args.probe_buster_arms else "") +
                          (charge_particle_probe(game) if args.probe_charge_particles else "") +
                          (player_armor_pose_probe(game, args.reload_armor_pose_stage, args.armor_pose_checkpoint) if args.probe_player_armor_poses else "") +
                          (armor_neon_probe(game) if args.probe_armor_neon else "") +
                          (runpy.run_path(str(Path(__file__).with_name("saber_neon_probe.py")))["saber_neon_probe"](game) if args.probe_saber_neon else "") +
                          (armor_body_probe(game) if args.probe_armor_body else "") +
                          (armor_head_probe(game) if args.probe_armor_head else "") +
                          (runpy.run_path(str(Path(__file__).with_name("hyper_charge_probe.py")))["hyper_charge_probe"](game) if args.probe_hyper_charge else "") +
                          (runpy.run_path(str(Path(__file__).with_name("item_tracer_probe.py")))["item_tracer_probe"](game) if args.probe_item_tracer else "") +
                          (armor_terrain_probe(game) if args.probe_armor_terrain else "") +
                          (runpy.run_path(str(Path(__file__).with_name("giga_crush_probe.py")))["giga_crush_probe"](game,args.giga_pose_armor,args.giga_raster,args.giga_window_boundaries) if args.probe_giga_crush else "") +
                          (meter_probe(game) if args.probe_meters else "") + (preview_probe(game) if args.probe_preview else "") +
                          (navigation_probe(game) if args.probe_navigation else "") +
                          (ride_armor_probe(game) if args.probe_ride_armor else "") +
                          (zero_parts_probe(game) if args.probe_zero_parts else "") +
                          (reserve_activation_probe(game) if args.probe_reserve else "") +
                          (reserve_transfer_probe(game, args.probe_reserve_images) if args.probe_reserve_transfer or args.probe_reserve_images else "") +
                          (empty_reserve_probe(game) if args.probe_empty_reserve else "") +
                          (exit_eligibility_probe(game) if args.probe_exit_eligibility else "") +
                          (exit_timing_probe(game) if args.probe_exit_timing else ""),
                          state_lua, control_trace(game) if args.trace_control else "",
                          (inventory_setup(game) if args.full_inventory else "") + ("\n" + "\n".join(f'memory.write_u8({0x1FD6+part},{128 if args.x2_zero_parts & (1<<part) else 0},"WRAM")' for part in range(3)) if args.x2_zero_parts is not None else ""), game=game, stage_armor=args.x1_stage_armor), encoding="utf-8")
    command = [str(emulator), "--gdi", "--chromeless", "--config=" + str(private_config)]
    if args.movie:
        movie = args.movie.resolve()
        with zipfile.ZipFile(movie) as archive:
            header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        if header.get("SHA1", "").upper() != sha1 or header.get("Core") != core:
            raise ValueError("Movie ROM/core differs from this capture")
        protected[movie] = digest(movie)
        private_movie = output / "source.bk2"
        shutil.copyfile(movie, private_movie)
        command.append("--movie=" + str(private_movie))
    command += ["--lua=" + str(script), str(rom)]
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    # Run this research instance without administrative privileges. Some local
    # installations have a per-user RUNASADMIN compatibility flag; no system or
    # user settings are changed and all writable paths are private to the capture.
    environment = dict(os.environ, __COMPAT_LAYER="RunAsInvoker")
    try:
        with (output / "process.log").open("w") as log:
            process = BackgroundProcess(command, cwd=emulator.parent, stdout=log, stderr=log, startupinfo=startup, env=environment)
            print("BizHawk PID", process.pid, flush=True)
            try:
                timeout = args.timeout_seconds or (600 if args.probe_buffering or args.probe_meters or args.probe_opening_input or args.probe_reserve_transfer or args.probe_restore_contexts or args.probe_exit_restore_contexts else 180)
                process.wait(timeout=timeout)
            except subprocess.TimeoutExpired:
                process.terminate()
                process.wait()
                raise
    finally:
        if any(digest(p) != expected for p, expected in protected.items()):
            raise RuntimeError("A protected source changed")
    if (output / "error.txt").exists():
        raise RuntimeError((output / "error.txt").read_text())
    if process.returncode != 0 or not (output / "done.txt").exists():
        raise RuntimeError("Capture did not complete; inspect process.log")
    read_png = runpy.run_path(str(Path(__file__).resolve().parents[1] / "Compare-NativeSpritePixels.py"))["read_png"]
    width, height, pixels = read_png(output / "opened.png")
    if (width, height) != (256, 224):
        raise RuntimeError("Expected a native 256x224 reference; disable display scaling/filters in the private config")
    bgra = bytes(channel for r, g, b, a in pixels for channel in (b, g, r, a))
    (output / "opened.bgra").write_bytes(bgra)
    manifest = dict(schema=1, game=game, romSha1=sha1, core=core, controlledFullInventory=args.full_inventory, accurateVideoRequested=args.accurate_video,
                    bufferingProbe=(dict(actions=args.buffer_action or ["B", "A", "Y"], firstOffset=args.buffer_offset_start, lastOffset=args.buffer_offset_end) if args.probe_buffering else None),
                    controlledGigaCrush=args.probe_giga_crush,controlledGigaRaster=args.giga_raster,controlledGigaWindowBoundaries=args.giga_window_boundaries,
                    controlledGigaPoseArmor=args.giga_pose_armor,
                    controlledHyperCharge=args.probe_hyper_charge,
                    controlledSaberNeon=args.probe_saber_neon,
                    controlledItemTracer=args.probe_item_tracer,
                    controlledRestoreContexts=bool(args.probe_restore_contexts or args.probe_exit_restore_contexts),
                    controlledPlayerArmorPoseInventory=args.probe_player_armor_poses,
                    controlledPlayerArmorPoseReload=args.reload_armor_pose_stage,
                    controlledPlayerArmorPoseCheckpoint=args.armor_pose_checkpoint,
                    controlledChargeParticleInventory=args.probe_charge_particles,
                    scriptSha256=digest(script),
                    reference=dict(width=width, height=height, pngSha256=digest(output / "opened.png"),
                                   bgraSha256=digest(output / "opened.bgra")),
                    files={p.name: digest(p) for p in sorted(output.glob("*.bin"))},
                    traces={p.name: digest(p) for p in sorted(output.glob("*.csv"))},
                    scope=("Controlled native restore transactions only; temporary resource selectors are restored before gameplay. Not stage-scene references."
                           if args.probe_restore_contexts or args.probe_exit_restore_contexts else "Original menu with controller input; state/PPU captures are evidence, not a C# implementation."))
    (output / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    print(game, "pause capture complete:", output)


if __name__ == "__main__":
    main()
