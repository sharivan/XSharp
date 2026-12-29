  local log=assert(io.open(ROOT.."events.csv","w"))
  local full=assert(io.open(ROOT.."tasks.bin","wb"))
  local display,previous,hook
  local trace={}
  for _,i in ipairs({@FRAMES@}) do trace[i]=true end
  local sites={}
  for _,pc in ipairs({@SITES@}) do sites[pc]=true end
  local function b(a) return memory.read_u8(a,"WRAM") end
  local function capture_task(writer)
    local t=memory.read_bytes_as_array(0,0x20000,"WRAM")
    local i=t[0]~=nil and 0 or 1
    for j=i,i+0x1FFFF,256 do
      writer:write(string.char(unpack_bytes(t,j,j+255)))
    end
    writer:flush()
  end
  log:write("frame,pc,previous,tick,v,h,sp,p,d,b,a,x,y,stackP,stackPC,task,logic,post,nmi,gate,hdma,mode,irq,nmitimen,slot,dma,strip,palette,fx,taskstack\n")
  local function observe(bus)
    local pc=bus%0x800000
    if sites[pc] then
      local r=emu.getregisters()
      local s=r.S or r.SP
      local t=emu.totalexecutedcycles()
      local row={display,pc,previous or -1,t,r.V,r.H,s,r.P,r.D,r.B,r.A,r.X,r.Y,b(s+1),memory.read_u24_le(s+2,"WRAM"),
                b(0x9CB),b(0x9CC),b(0x9CE),b(0x9CF),b(0x9D0),b(0xC4),b(0x9D1),b(0x9D2),b(0xC3),b(0xA0),
                b(0xA4),memory.read_u16_le(0xA6,"WRAM"),b(0xA2),b(0x9D5),memory.read_u16_le(0x34,"WRAM")}
      log:write(table.concat(row,","),"\n")
      if pc==0x9987 then capture_task(full) end
    end
    previous=pc
  end
  local initial=assert(io.open(ROOT.."initial.bin","wb"))
  capture_task(initial)
  initial:close()
  local function prepare(i)
    display=i
    if trace[i] and not hook then
      previous=nil
      hook=assert(event.on_bus_exec_any(observe,"X3 command visits","System Bus"))
    elseif not trace[i] and hook then
      event.unregisterbyid(hook)
      hook=nil
    end
  end
