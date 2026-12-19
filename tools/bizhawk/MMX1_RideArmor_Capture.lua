local root = [[@OUTPUT@/]]
local function main()
 memory.usememorydomain('WRAM')
 client.SetSoundOn(false)
 local out=assert(io.open(root..'frames.csv','w'))
 local raw=assert(io.open(root..'scene.bin','wb'))
 local unpack_bytes=table.unpack or unpack
 out:write('frame,lag,stage,checkpoint,x,y,vx,vy,state,substate,health,rng,camera_x,camera_y,vehicle,vehicle_x,vehicle_y,vehicle_vx,vehicle_vy,vehicle_state,vehicle_substate,vehicle_flags,vehicle_health,vehicle_animation_cursor_low,vehicle_frame,vehicle_timer,logic_counter,video_counter,vehicle_contacts\n')
 local video,step,audit = @VIDEO@,@STEP@,@AUDIT@
 if video then client.invisibleemulation(false) end
 if step then client.pause() end
 local domainLog,domains=nil,{}
 if audit then
  local present={}
  for _,name in pairs(memory.getmemorydomainlist()) do present[name]=true end
  assert(present.WRAM,'WRAM not available')
  domainLog=assert(io.open(root..'domains.csv','w'))
  domainLog:write('frame')
  for _,name in ipairs({'WRAM','VRAM','CGRAM','OAM'}) do
   -- Some cores silently fall back to WRAM for an unknown domain.
   if present[name] then
    local size=memory.getmemorydomainsize(name)
    domains[#domains+1]={name,size}
    domainLog:write(',',name,':',size)
   end
  end
  domainLog:write('\n')
 end
 local function sample()
  if step then assert(client.ispaused() and not client.isturbo(),'Expected paused capture') end
  if audit then
   domainLog:write(emu.framecount())
   for _,domain in ipairs(domains) do
    domainLog:write(',',memory.hash_region(0,domain[2],domain[1]))
   end
   domainLog:write('\n')
  end
  local row={emu.framecount(),emu.islagged() and 1 or 0}
  for _,a in ipairs({0x1F7A,0x1F81}) do row[#row+1]=memory.read_u8(a) end
  row[#row+1]=memory.read_u24_le(0xBAC);row[#row+1]=memory.read_u24_le(0xBAF)
  row[#row+1]=memory.read_s16_le(0xBC2);row[#row+1]=memory.read_s16_le(0xBC4)
  for _,a in ipairs({0xBAA,0xBAB,0xBCF}) do row[#row+1]=memory.read_u8(a) end
  row[#row+1]=memory.read_u16_le(0xBA6)
  row[#row+1]=memory.read_u16_le(0x1E4D);row[#row+1]=memory.read_u16_le(0x1E50)
  row[#row+1]=memory.read_u8(0xE18)
  row[#row+1]=memory.read_u24_le(0xE1C);row[#row+1]=memory.read_u24_le(0xE1F)
  row[#row+1]=memory.read_s16_le(0xE32);row[#row+1]=memory.read_s16_le(0xE34)
  for _,a in ipairs({0xE1A,0xE1B,0xE22,0xE3F,0xE2C,0xE2F,0xE44}) do row[#row+1]=memory.read_u8(a) end
  for _,a in ipairs({0xB9C,0xB9E,0xE43}) do row[#row+1]=memory.read_u8(a) end
  out:write(table.concat(row,',')..'\n')
  local bytes=memory.read_bytes_as_array(0,0x2000,'WRAM');local first=bytes[0]~=nil and 0 or 1
  for offset=0,0x1FFF,256 do raw:write(string.char(unpack_bytes(bytes,first+offset,first+offset+255))) end
 end
 local first=emu.framecount();assert(first==0,'Capture requires movie frame zero; restart the movie before collecting data')
 sample()
 if video then client.screenshot(root..'native-'..first..'.png') end
 out:flush();raw:flush()
@SETUP@
 if not step then client.unpause() end
 local snaps={[95]=true,[132]=true,[170]=true,[215]=true,[300]=true,[340]=true,[370]=true,[452]=true,[515]=true,[616]=true,[658]=true,[691]=true,[766]=true,[820]=true,[912]=true,[985]=true,[1042]=true,[1104]=true,[1182]=true,[1280]=true,[1416]=true,[1472]=true,[1508]=true,[1540]=true,[1595]=true,[1695]=true}
 for frame=first+1,@FRAMES@ do
  -- frameadvance yields the coroutine. Leaving the client paused here
  -- would block it forever. Pause again before sampling memory and video.
  if step then client.unpause() end
  emu.frameadvance();
  if step then client.pause() end
  assert(emu.framecount()==frame,'Nonconsecutive frame')
  sample()
  if video and (audit or snaps[frame] or (frame>=@SCREEN_FIRST@ and frame<=@SCREEN_LAST@)) then client.screenshot(root..'native-'..frame..'.png') end
  if frame%120==0 then out:flush();raw:flush() end
 end
 if audit then domainLog:close() end
 out:close();raw:close()
 local done=assert(io.open(root..'done.txt','w'));done:write('OK');done:close()
 client.exit()
end
local ok,err=xpcall(main,debug.traceback)
if not ok then local f=assert(io.open(root..'error.txt','w'));f:write(tostring(err));f:close();client.exit() end
