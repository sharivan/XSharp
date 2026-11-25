-- X2 USA. Reach both contexts through native New Game/bike movement.
-- Controlled branch probe: replace selected CBC9 terrain-query returns with3B.
-- No entity, player, camera, scene, palette or stage fields are written.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local inputs=file("inputs","trial,frame,slot,x,y,previousX,previousY,upward,flags,airborne")
local probes=file("probes","trial,phase,ordinal,x,y,originalTerrain,terrain")
local results=file("results","trial,x,y,contact")
local trial,actor,phase,counts,forcing=0,nil,0,{},{}
local function body(d)return d>=0xD18 and d<=0x1098 and r(d)>0 and r(d+10)==12 and r(d+11)==0 end
event.on_bus_exec(function()
 local d=emu.getregister("D")if trial==0 or not body(d)then return end
 actor=d phase=0 counts={}
 inputs:write(table.concat({trial,emu.framecount()+1,d,t(d+4),t(d+7),w(d+0x22),w(d+0x24),w(d+0x1C),r(d+0x11),r(d+0x2F)},",").."\n")
end,0x08CD5E,"Cannon terrain probe input","System Bus")
for _,entry in ipairs({{0x08CEB5,1},{0x08D00E,2},{0x08D14E,3}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()if actor then phase=kind end end,site,"Cannon terrain probe phase "..kind,"System Bus")
end
event.on_bus_exec(function()
 if not actor then return end
 counts[phase]=(counts[phase]or 0)+1
 local original=emu.getregister("A")&255 local value=original
 if forcing[phase]==counts[phase]then value=0x3B emu.setregister("A",value)end
 probes:write(table.concat({trial,phase,counts[phase],w(0),w(2),original,value},",").."\n")
end,0x08CBC9,"Cannon terrain probe controlled return","System Bus")
event.on_bus_exec(function()
 if not actor then return end
 results:write(table.concat({trial,t(actor+4),t(actor+7),r(actor+0x2B)},",").."\n")actor=nil
end,0x038E44,"Cannon terrain probe result","System Bus")
client.SetSoundOn(false)client.speedmode(800)client.unpause()
if state then
 assert(savestate.load(state,true))
else
 assert(emu.framecount()<2,"Start on a fresh ROM boot or supply a native bike state")
 local ready=false
 for i=1,4000 do
  if r(0xD1)==4 and r(0xD2)==4 and r(0x1FAD)==0 and r(0x9D9)==2 and(r(0x9FF)&127)>0 then ready=true break end
  joypad.set({Start=i%90<2},1)emu.frameadvance()
 end
 assert(ready,"Native New Game did not reach intro00")
end
assert(r(0x1FAD)==0 and r(0xD1)==4,"Expected natively initialized introductory stage")
local found=false
for i=1,1400 do
 for d=0xD18,0x1098,64 do
  if body(d)and r(d+0x3D)==6 and w(d+0x1C)==512 then found=true break end
 end
 if found then break end
 joypad.set({},1)emu.frameadvance()
end
assert(found,"Did not reach unmodified first-flight context")
assert(savestate.save(out.."/ascending.State",true))
for i=1,7 do joypad.set({},1)emu.frameadvance()end
assert(savestate.save(out.."/apex.State",true))
local cases={
 {"ascending",{}},{"ascending",{[1]=1}},{"ascending",{[1]=2}},{"ascending",{[1]=3}},
 {"ascending",{[2]=1}},{"ascending",{[2]=2}},{"ascending",{[2]=3}},{"ascending",{[1]=1,[2]=1}},
 {"apex",{[3]=1}},{"apex",{[3]=2}},{"apex",{[3]=3}},{"apex",{[1]=1,[3]=1}}
}
for i,case in ipairs(cases)do
 trial=0 actor=nil assert(savestate.load(out.."/"..case[1]..".State",true))
 forcing=case[2]trial=i joypad.set({},1)emu.frameadvance()
 assert(actor==nil,"Missing native terrain return")inputs:flush()probes:flush()results:flush()
end
trial=0 inputs:close()probes:close()results:close()client.exit()
