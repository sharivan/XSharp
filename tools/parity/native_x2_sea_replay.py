"""P04. Predict the first Sea Canthller gate from the X2 archive before reading any callbacks."""
from collections import Counter
from dataclasses import replace

from linux_movie_audit import require
import linux_x2_sea_timing as live
from native_cx4_segments import data_rom
from native_x2_sea_clock import Bridge, Sea, SeaScan, PAGE_WORK, RETRY, completion, cx, game, rx, saved_cache, seed


def origin(image, movie, firmware):
    data = rx.read_verified_state(movie, live.MOVIE)
    p, phase, pc_mar, debt, page = seed.restore(Sea, image, data, (0x9E00, 0xE200), odd=True)
    seed.verify_stack(page, ((0xEE8, 0x10EBB8), (0xF18, 0x33DE5)))
    require(pc_mar == (0x8105, 0x8104) and debt == 2 and
            (p.a, p.x, p.y, p.byte(0x1F18)) == (0x100, 255, 0, 7),
            "Different Sea scheduler state")
    # A taken BEQ has fetched the opcode and half of the displacement.
    # Its own sample is too early. The following LDA accepts the interrupt.
    offset = 22-(8+4+debt)+32+94
    p.unit = Bridge(image, data_rom(firmware), saved_cache(data))
    p.sites = frozenset(live.SITES)
    p.extra_sites = p.sites.difference(seed.moth.SITES)
    pads = seed.slope.pads(movie, 6086)
    return p, phase, game.ready.BRANCH, offset, pads


def predict(image, directory, last=live.LAST, *, fork=None):
    """Only use the verified image, read-only archive and firmware in this step."""
    require(1 <= last <= live.LAST, "Invalid Sea replay length")
    p, phase, pc, offset, pads = origin(image, directory/"recording.bk2",
                                        directory/"emulator/Firmware/SNES_cx4.rom")
    initial = game.low_wram(p)
    with p.unit.attach(p):
        rows = []
        for row in game.advance(p, phase, pc, offset, pads[:last]):
            rows.append(row)
            if fork is not None and row.phase.display == 247:
                fork(p, row, pads[247:249])
    return p, initial, rows


def polls(row, pc, stamps):
    """Two sprite loops before HDMA is enabled use the algebraic retry counts."""
    if pc not in (0x7E26C1, 0x7E26CD) or stamps[1]:
        return stamps
    cmd = row.command
    cost = cmd.cost
    first = cmd.entry+396
    count = cost.page_reads
    if pc == 0x7E26CD:
        first += 126+(count-1)*RETRY
        count = cost.command_reads
    return cx.stamp(row.phase, first), count, cx.stamp(row.phase, first+(count-1)*RETRY)


def check(p, rows, initial, low, calls):
    """Check CPU event order, register state, poll groups, clock and each output byte."""
    require(initial == live.block(low, 0), "Different initial Sea memory")
    events = iter(calls)
    marks = iter(p.marks)
    sites = Counter()
    counts = Counter()
    for row in rows:
        n = row.phase.display
        want = live.block(low, n)
        if row.low != want:
            i = next(i for i in range(8192) if row.low[i] != want[i])
            raise ValueError(f"Different WRAM at display {n}, address ${i:04X}")
        for site, tick, a, x, y, status, direct, _, stack in row.schedule:
            if site not in p.sites:
                continue
            event = next(events)
            mark = next(marks)
            require(site == mark[0], f"Lost mark at {n} ${site:06X}")
            expected = (n, site, tick, *event[3:5], direct, a, x, y, status, stack,
                        *mark[1:5], *polls(row, site, mark[5:]))
            if event != expected:
                fields = [name for name, i, j in zip(live.HEADER.split(","), expected, event) if i != j]
                raise ValueError(f"Different callback at {n} ${site:06X} {fields}")
            require(row.phase.matches(dict(frame=n, cycles=tick, v=event[3], h=event[4])),
                    f"Different beam at {n} ${site:06X}")
            sites[site] += 1
            if expected[16]:
                counts[site] += expected[16]
    require(next(events, None) is None and next(marks, None) is None and not p.pending, "Trailing event")
    return sites, counts


def cancel_work(p, row, pads, pages, *, waive_hdma=False):
    """Waive either page charges or CPU halts on display 248 only, retaining command inputs."""
    from native_x2_wire_seed import after, fork

    class FreeWindow(SeaScan):
        def pay(self, step):
            # Issue every request at its scheduled point, retaining the
            # registers and data. Skip its CPU debit only on display 248.
            if self.phase.display == 248 and self.pending:
                self.index += 1
                self.pending = False
                return
            super().pay(step)

    class Control(Bridge):
        def execute(self, cpu, pc):
            super().execute(cpu, pc)
            if cpu.display == 248 and pc == 0x22:
                old = self.costs[-1]
                require(old.misses == 7 and old.work == 9632, "Different first-hold work")
                ticks = old.work+PAGE_WORK*(old.misses-pages)
                lines, ready = completion(cpu.phase, old.dispatch, ticks)
                self.costs[-1] = replace(old, lines=lines, ready=ready)

    require(row.phase.display == 247 and p.unit.slot == 0 and len(pads) == 2 and
            type(pages) is int and 0 <= pages <= 7 and not (waive_hdma and pages),
            "Unexpected control fork")
    q = fork(p)
    if waive_hdma:
        q.scan_type = FreeWindow
    # The active write observer closes over its own host. Install a fresh
    # observer in the copy. All scalar inputs of the next command are reloaded.
    if "_write" in vars(q):
        del q._write
    q.unit = Control(q.image, p.unit.core.firmware, (p.unit.locked, p.unit.slot))
    pc, offset = after(row)
    with q.unit.attach(q):
        a, b = game.advance(q, row.phase.at(248), pc, offset, pads)
    require(q.unit.costs[0].pc == 0x22 and q.unit.costs[0].display == 248, "Missing first window")
    if waive_hdma:
        require(q.windows[-2] == [248, 226, 0, 0] and q.windows[-1][2], "Unexpected HDMA fork")
    return a, b
