"""Device-free Lua behavior tests. Requires `python -m pip install lupa`.

The API doubles and synthetic metadata do not emulate the SNES. Native tests
remain separate evidence for CPU redirects, input remapping and stage reload.
"""
from pathlib import Path
import unittest

from lupa import LuaRuntime

SCRIPT = Path(__file__).parents[1] / "MMX2_Debug_BizHawk.lua"
HARNESS = r'''
ram, rom, writes, controls, handlers, registers = {}, {}, {}, {}, {}, {PC=0x89430,D=0x9D8}
local nextHandle,nextEvent=0,0
local function read(a,d) return (d=='CARTROM' and rom[a] or ram[a]) or 0 end
local function write(a,v) ram[a]=v%256;writes[#writes+1]=a end
function set8(a,v) ram[a]=v%256 end
function set16(a,v) set8(a,v);set8(a+1,math.floor(v/256)) end
function set24(a,v) set16(a,v);set8(a+2,math.floor(v/65536)) end
function get16(a) return read(a)+read(a+1)*256 end
function get24(a) return get16(a)+read(a+2)*65536 end
local function ro(a,v) rom[math.floor(a/65536)%128*32768+a%32768]=v end
local function rw(a,v) ro(a,v%256);ro(a+1,math.floor(v/256)%256) end
local function rl(a,v) rw(a,v);ro(a+2,math.floor(v/65536)) end
-- Thirteen stage lists; deliberately exchange two stage offsets.
for s=0,12 do
 local index=s==3 and 4 or s==4 and 3 or s
 local list=26+index*6
 rw(0x86A4C5+s*2,list)
 for cp=0,2 do
  local offset=104+(s*3+cp)*31
  rw(0x86A4C5+list+cp*2,offset)
  rw(0x86A4C5+offset+4,256+cp*256)
  rw(0x86A4C5+offset+6,300)
 end
 rl(0x868888+s*3,0x128000+s*16)
 ro(0x128000+s*16,25);ro(0x128001+s*16,5)
end
memory={
 read_bytes_as_array=function(a,n,d)local t={}for i=1,n do t[i]=read(a+i-1,d)end return t end,
 write_bytes_as_array=function(a,t,d)assert(d=='WRAM');for i,v in ipairs(t)do write(a+i-1,v)end end,
 usememorydomain=function(d) return d=='WRAM' end,
 getmemorydomainsize=function(d) assert(d=='CARTROM');return 0x180000 end,
 read_u8=read,
 read_u16_le=function(a,d) return read(a,d)+read(a+1,d)*256 end,
 read_u24_le=function(a,d) return read(a,d)+read(a+1,d)*256+read(a+2,d)*65536 end,
 write_u8=function(a,v,d) assert(d=='WRAM');write(a,v) end,
 write_u16_le=function(a,v,d) assert(d=='WRAM');write(a,v);write(a+1,math.floor(v/256)) end,
 write_u24_le=function(a,v,d) assert(d=='WRAM');write(a,v);write(a+1,math.floor(v/256));write(a+2,math.floor(v/65536)) end
}
bit={band=function()error('Deprecated bit.band logs every call')end,bor=function()error('Deprecated bit.bor logs every call')end}
hash='637079014421563283CDED6AEAA0604597B2E33C'
gameinfo={getromhash=function()return hash end}
emu={getsystemid=function()return 'SNES' end,getregister=function(k)return registers[k] end,
 setregister=function()error('Snes9x has no register override')end,frameadvance=function()error('Unexpected automatic frame')end}
local function control(text,cb)
 nextHandle=nextHandle+1;controls[nextHandle]={text=text,callback=cb};return nextHandle
end
forms={newform=function(w,h,t,cb)return control(t,cb)end,
 label=function(f,t,...)return control(t)end,button=function(f,t,cb,...)return control(t,cb)end,
 settext=function(h,t)assert(controls[h]);controls[h].text=t end,
 destroy=function(h)controls[h]=nil end}
local function add(kind,cb,address)
 nextEvent=nextEvent+1;handlers[nextEvent]={kind=kind,callback=cb,address=address};return nextEvent
end
event={on_bus_exec=function()error('CPU callbacks disable the fast path and are unavailable in Snes9x')end,
 onframestart=function(cb)return add('start',cb)end,onframeend=function(cb)return add('frame',cb)end,onloadstate=function(cb)return add('load',cb)end,
 onexit=function(cb)return add('exit',cb)end,unregisterbyid=function(id)handlers[id]=nil end}
function fire(kind,address)
 for _,e in pairs(handlers)do if e.kind==kind and (not address or e.address==address)then e.callback()end end
end
function press(keys) tool.poll(keys);tool.refresh() end
joypad={get=function()return pad or {}end,getimmediate=function()error('No synchronous host polling')end}
function noclip(directions,dash)
 pad={Left=(directions&2)~=0,Right=(directions&1)~=0,Up=(directions&8)~=0,Down=(directions&4)~=0,A=dash or false}
 fire('start');fire('frame')
end
set8(0xD1,4);set8(0xD2,4);set8(0x9D9,2);set8(0x9FF,18)
set8(0xFFC2,32);set8(0x1FAD,2);set8(0x1FB4,1);set8(0x1FB3,2);set8(0x9E9,0x62)
set24(0x9DC,100*256+73);set24(0x9DF,200*256+91)
for i,a in ipairs({0x1E66,0x1E68,0x1E6A,0x1E6C,0x1E6E,0x1E70,0x1E78,0x1E7E})do set16(a,i*16)end
'''


class DebugLuaTests(unittest.TestCase):
    def setUp(self):
        self.lua = LuaRuntime(unpack_returned_tuples=True)
        self.lua.execute(HARNESS)
        self.lua.globals().source = SCRIPT.read_text(encoding="utf-8-sig")
        self.lua.execute("tool=assert(load(source))({manual=true})")

    def check(self, code):
        self.lua.execute(code)

    def test_open_has_no_ram_writes_and_constructs_form(self):
        self.check("assert(#writes==0 and tool.form and controls[tool.form]);assert(not tool.noClip and not tool.cameraUnlocked)")

    def test_rom_guard_precedes_hooks_and_writes(self):
        lua = LuaRuntime(unpack_returned_tuples=True)
        lua.execute(HARNESS)
        lua.globals().source = SCRIPT.read_text(encoding="utf-8-sig")
        lua.execute("hash='wrong';local ok=pcall(assert(load(source)),{manual=true});assert(not ok and #writes==0 and next(handlers)==nil)")

    def test_unordered_checkpoint_lists_are_counted_by_next_greater_offset(self):
        self.check("for stage=0,12 do local d=tool.stageData(stage);assert(d.count==3 and d.width==6400 and d.height==1280) end;assert(tool.stageData(13)==nil)")

    def test_camera_hotkey_is_debounced_and_restores_original_bounds(self):
        self.check("press({M=true});press({M=true});assert(tool.cameraUnlocked);tool.prepare();assert(get16(0x1E70)==6144 and get16(0x1E7E)==1056);press({});press({M=true});assert(not tool.cameraUnlocked and get16(0x1E70)==96 and get16(0x1E7E)==128)")

    def test_new_trigger_requests_are_retained_during_unlock(self):
        self.check("tool.toggleCamera();tool.prepare();set16(0x1E6E,300);set16(0x1E70,900);tool.prepare();tool.toggleCamera();assert(get16(0x1E6E)==300 and get16(0x1E70)==900)")

    def test_new_vertical_trigger_does_not_replace_saved_horizontal_limits_with_debug_bounds(self):
        self.check("tool.toggleCamera();tool.prepare();set16(0x1E78,300);tool.prepare();tool.toggleCamera();assert(get16(0x1E6E)==80 and get16(0x1E70)==96 and get16(0x1E78)==300)")

    def test_ctrl_n_does_not_toggle_no_clip_or_repeat_while_held(self):
        self.check("press({N=true,ControlKey=true});assert(not tool.noClip and ram[0x1FB4]==2 and ram[0xD2]==6 and ram[0xD6]==1);press({N=true,ControlKey=true});assert(ram[0x1FB4]==2);press({N=true});assert(not tool.noClip)")

    def test_checkpoint_wraps_both_directions_and_preserves_lives(self):
        self.check("tool.changeCheckpoint(1);tool.changeCheckpoint(1);assert(ram[0x1FB4]==0);tool.changeCheckpoint(-1);assert(ram[0x1FB4]==2);set8(0x1FB3,1);fire('frame');assert(ram[0x1FB3]==2);set8(0x1FB4,0);tool.prepare();assert(ram[0x1FB4]==2)")

    def test_checkpoint_completes_only_after_native_loading_and_active_player(self):
        self.check("tool.changeCheckpoint(1);fire('frame');set8(0xD2,4);set8(0x9D9,1);fire('frame');assert(not tool.status:find('carregado%.'));set8(0x9D9,2);fire('frame');assert(tool.status:find('carregado%.'))")

    def test_no_clip_motion_uses_remapped_dash_and_retains_subpixels(self):
        self.check("tool.toggleNoClip();local x=get24(0x9DC);local y=get24(0x9DF);noclip(1,false);assert(get24(0x9DC)==x+1536 and get24(0x9DF)==y and registers.PC==0x89430);noclip(1,true);assert(get24(0x9DC)==x+5376);noclip(8,true);assert(get24(0x9DF)==y-3840 and get16(0x9F4)==3840)")

    def test_horizontal_reversal_holds_one_update_while_vertical_motion_continues(self):
        self.check("tool.toggleNoClip();local x=get24(0x9DC);local y=get24(0x9DF);noclip(2+4,false);assert(get24(0x9DC)==x and get24(0x9DF)==y+1536);noclip(2,false);assert(get24(0x9DC)==x-1536 and get16(0x9F2)==65536-1536)")

    def test_fixed_boost_button_has_same_15_pixel_magnitude(self):
        self.check("tool.toggleNoClip();tool.toggleMaximumSpeed();local x=get24(0x9DC);noclip(1,false);assert(get24(0x9DC)==x+3840);tool.toggleMaximumSpeed();noclip(1,false);assert(get24(0x9DC)==x+5376)")

    def test_dash_boost_follows_the_game_button_mapping(self):
        self.check("tool.toggleNoClip();set8(0xFFC2,16);local x=get24(0x9DC);pad={Right=true,X=true};fire('start');fire('frame');assert(get24(0x9DC)==x+3840);pad={Right=true,A=true};fire('start');fire('frame');assert(get24(0x9DC)==x+5376)")

    def test_form_preserves_an_already_running_session(self):
        lua = LuaRuntime(unpack_returned_tuples=True)
        lua.execute(HARNESS)
        lua.globals().source = SCRIPT.read_text(encoding="utf-8-sig")
        lua.execute("resumed=0;client={ispaused=function()return false end,unpause=function()resumed=resumed+1 end};tool=assert(load(source))({manual=true});assert(resumed==1)")

    def test_no_clip_is_bounded_by_world_and_disables_late_collision(self):
        self.check("tool.toggleNoClip();set24(0x9DC,6400*256-2);noclip(1,true);assert(get24(0x9DC)==6400*256-1);set24(0x9DF,1);noclip(8,true);assert(get24(0x9DF)==0);assert(ram[0x9DA]==0x18 and ram[0xA3C]==1);for _,e in pairs(handlers)do assert(e.kind~='exec')end")

    def test_native_camera_damage_is_repaired_before_a_death_update(self):
        self.check("tool.toggleNoClip();noclip(1,false);set8(0x9FF,0);set8(0xD2,6);fire('frame');assert(ram[0x9FF]==18 and ram[0xD2]==4 and ram[0x9DA]==0x18)")

    def test_zero_lives_reload_uses_temporary_life_and_restores_zero(self):
        self.check("set8(0x1FB3,0);tool.changeCheckpoint(1);assert(ram[0x1FB3]==1);set8(0xD2,0);fire('frame');assert(ram[0x1FB3]==0)")

    def test_hooks_do_not_move_player_during_menu_spawn_or_death(self):
        self.check("tool.toggleNoClip();local n=#writes;set8(0xD1,2);noclip(1,true);assert(#writes==n);set8(0xD1,4);set8(0x9D9,1);noclip(1,true);assert(#writes==n);set8(0x9D9,2);set8(0x9FF,0);noclip(1,true);assert(#writes==n)")

    def test_no_clip_release_enters_falling_instead_of_stale_ladder_state(self):
        self.check("tool.toggleNoClip();set8(0x9DA,0x2A);set8(0xA3C,8);tool.toggleNoClip();assert(ram[0x9DA]==8 and (ram[0x9DB] or 0)==0 and get16(0x9F2)==0 and ram[0xA3C]==0)")

    def test_no_clip_release_while_paused_does_not_leave_the_freeze_controller(self):
        self.check("tool.toggleNoClip();set8(0x1F37,1);tool.toggleNoClip();assert(ram[0x9DA]==8 and ram[0xA3C]==0 and ram[0xA43]==0)")

    def test_save_load_disarms_controls_without_writing_into_loaded_state(self):
        self.check("tool.toggleNoClip();tool.toggleCamera();tool.toggleMaximumSpeed();tool.prepare();local n=#writes;fire('load');assert(#writes==n and not tool.noClip and not tool.cameraUnlocked and not tool.maximumSpeed);noclip(1,true);tool.prepare();assert(#writes==n)")

    def test_stage_change_disarms_and_close_removes_all_callbacks(self):
        self.check("tool.toggleNoClip();tool.toggleCamera();set8(0x1FAD,7);fire('frame');assert(not tool.noClip and not tool.cameraUnlocked);tool.shutdown();assert(tool.closed and next(handlers)==nil and controls[tool.form]==nil);local n=#writes;tool.poll({N=true});assert(#writes==n)")


if __name__ == "__main__":
    unittest.main()
