  -- Only active for a short window of a verified X2/X3 USA movie.
  -- See docs/parity/native-code/{x2,x3}/*-{boot-scheduler,interrupts}.md.
  local scheduler_file, exec_id, write_id, display
  local last_pc, previous_pc, after_rti
  local instructions = 0
  local x3 = SCHEDULER_X3
  local sites = {
    [0x7E2000]="nmi", [0x7E23C0]="irq", [0x7E2034]="post",
    [x3 and 0x008108 or 0x008105]="pass",
    [x3 and 0x008128 or 0x008125]="ack-end",
    [x3 and 0x00812E or 0x00812B]="ack-slot",
    [x3 and 0x00813C or 0x008139]="start-task",
    [x3 and 0x00814B or 0x008148]="resume-task",
    [x3 and 0x008178 or 0x008175]="save-task",
    [x3 and 0x00B730 or 0x00B25E]="worker"
  }
  local nmi_vector = x3 and 0x1FF3 or 0x1FEF
  local irq_vector = x3 and 0x1FF7 or 0x1FF3
  sites[nmi_vector], sites[nmi_vector+0x7E0000] = "nmi-vector", "nmi-vector"
  sites[irq_vector], sites[irq_vector+0x7E0000] = "irq-vector", "irq-vector"
  if not x3 then
    sites[0x7E2468]="alternate-irq"
    sites[0x00CE75]="main"
    sites[0x00CEA4]="player"
    sites[0x00CEA8]="actors"
    sites[0x00CF1A]="late-player"
    sites[0x00CF26]="camera"
    sites[0x00CF29]="background"
    sites[0x00CF2C]="background-tiles"
    sites[0x00CF2F]="post-camera"
    sites[0x00CF39]="small"
    sites[0x00CF3C]="post-small"
    sites[0x00CF49]="armor"
    sites[0x00DC50]="event-scan"
    sites[0x00DD15]="column"
    sites[0x00DD18]="height"
    sites[0x009F3E]="pause"
    sites[0x00817E]="after-save"
    sites[0x08BE18]="charge-palette"
    sites[0x08B078]="launch"
    sites[0x00D25A]="hud"
    sites[0x00D36D]="first-lists"
    sites[0x00D49C]="player-sprite"
    sites[0x00D3B3]="last-lists"
    sites[0x00D42A]="sprite-record"
    sites[0x00D484]="sprite-index"
    sites[0x00D485]="sprite-fetch"
    sites[0x00D49B]="sprite-return"
    sites[0x7E2680]="cx4"
    sites[0x7E26B4]="cx4-command"
    sites[0x7E26C0]="cx4-ready"
    sites[0x00D2AA]="cx4-return"
    sites[0x00D859]="draw"
    sites[0x07AB75]="departure-dust"
    sites[0x00CF4E]="post-main"
    sites[0x08CB42]="rng"
  end

  local function byte(a) return memory.read_u8(a, "WRAM") end
  local function word(a) return memory.read_u16_le(a, "WRAM") end
  local function address(a) return a and string.format("%06X", a) or "" end
  local function x2_actor(a)
    -- Exact slot bases only. Avoid interpreting a scratch pointer or a
    -- low-RAM interrupt stack as a live actor.
    if a==0x09D8 then return a end
    if a>=0x0B48 and a<0x0CC8 and (a-0x0B48)%32==0 then return a end
    if a>=0x0D18 and a<0x1518 and (a-0x0D18)%64==0 then return a end
    if a>=0x1518 and a<0x1818 and (a-0x1518)%48==0 then return a end
    if a>=0x1818 and a<0x1D18 and (a-0x1818)%32==0 then return a end
  end
  local function record(kind, pc, prior, target, value)
    local r = emu.getregisters()
    local sp = r.S or r.SP
    local saved_p, saved_pc = "", ""
    if kind=="nmi" or kind=="irq" or kind=="alternate-irq" or kind=="rti" then
      -- Native P, PCL, PCH, PBR on the bank zero stack. Never read MMIO.
      if r.E==0 and sp>=0 and sp<=0x1FFB then
        saved_p = string.format("%02X", byte(sp+1))
        saved_pc = address(memory.read_u24_le(sp+2, "WRAM"))
      end
    end
    local actor
    if not x3 then
      if kind=="handler" or kind=="handler-return" or kind=="draw" or
          kind=="departure-dust" or kind=="rng" then
        actor = x2_actor(r.D)
      elseif kind:sub(1,7)=="sprite-" then
        actor = x2_actor(r.X)
      end
    end
    local function field(offset) return actor and byte(actor+offset) or "" end
    scheduler_file:write(table.concat({
      display, kind, tostring(emu.totalexecutedcycles()), instructions, address(pc or (kind~="write" and r.PC)),
      address(prior), address(r.PC), saved_p, saved_pc, address(target), value or "",
      sp, r.P, r.D, r.X, r.Y, r.A, r.H, r.V, byte(0xA0), word(0x90), byte(0x09CB),
      byte(0x09CC), byte(0x09CE), byte(0x09CF), byte(0x09D0), word(0x09D6),
      actor or "", field(0x0A), field(1), field(2), field(0x0E), field(0x16), field(0x17)
    }, ",") .. "\n")
  end

  local function scheduler_exec(pc)
    instructions = instructions + 1
    local site = pc % 0x800000
    if after_rti then
      record("resume", pc, last_pc)
      after_rti = false
    end
    local kind = sites[site]
    -- The X2 dispatch tables use bank-zero JSL/RTS trampolines. Keep
    -- either side of the long call intact, including the ROM mirror bit.
    if not x3 and last_pc and not kind then
      local from = last_pc % 0x800000
      if from>=0x00F000 and from<0x010000 and site>=0x010000 and site<0x400000 then
        kind = "handler"
      elseif site>=0x00F000 and site<0x010000 and from>=0x010000 and from<0x400000 then
        kind = "handler-return"
      end
    end
    if kind then
      record(kind, pc, last_pc)
    elseif site>=0x7E2000 and site<=0x7E25FF and byte(site-0x7E0000)==0x40 then
      -- RTI inside the relocated interrupt code, including switchable IRQ targets.
      record("rti", pc, last_pc)
      after_rti = true
    end
    previous_pc, last_pc = last_pc, pc
  end

  local function scheduler_write(a, value)
    -- Low WRAM mirrors only. Ignore unrelated banks with the same word address.
    local lo = a % 65536
    if lo<0x09CB or lo>0x09D0 or lo==0x09CD then return end
    if a % 0x800000 < 0x400000 or (a>=0x7E0000 and a<0x7E2000) then
      record("write", last_pc, previous_pc, a, value % 256)
    end
  end

  local function scheduler_begin(frame)
    display = frame
    if frame == SCHEDULER_FIRST then
      scheduler_file = assert(io.open(ROOT .. "scheduler.csv", "w"))
      scheduler_file:write("frame,event,cycles,instructions,pc,previous_pc,cpu_pc,stack_p,stack_pc,address,value,sp,p,d,x,y,a,h,v,slot,task6,passes,logic,pending,nmi_count,gate,rng,actor,actor_id,routine,action,draw_flags,sheet,image\n")
      exec_id = assert(event.on_bus_exec_any(scheduler_exec, "Movie scheduler entries", "System Bus"))
      write_id = assert(event.on_bus_write(scheduler_write, nil, "Movie scheduler writes", "System Bus"))
    end
    record("begin", nil, last_pc)
  end

  local function scheduler_end(frame)
    record("end", nil, last_pc)
    if frame == SCHEDULER_LAST then
      event.unregisterbyid(exec_id)
      event.unregisterbyid(write_id)
      scheduler_file:close()
    end
  end
