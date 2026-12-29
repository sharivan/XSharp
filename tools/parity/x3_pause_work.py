"""CPU work from the suspended X3 pause through the first active main task.

The saved state and input log are the only observations. Emit intrinsic CPU
steps, the transfer queue and sprite inputs. The consuming clock determines
display phase, refresh, DMA, HDMA, status retries and the next interruption.
"""
from base64 import b64encode

from linux_movie_audit import require
from native_probe import _BRANCH
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def intrinsic(item, unaligned, carry, following):
    op, mode = asm.OPCODES[item.raw[0]]
    if op == "MVN":
        return 52
    if op == "BRL":
        return 30
    if mode == "s":
        return 22 + item.m
    clocks = cost(item, unaligned, carry, following)
    address = int.from_bytes(item.raw[1:], "little")
    if (op not in ("JSR", "JMP", "JML") and mode in ("w", "wx", "wy", "l", "lx")
            and 0x2000 <= address < 0x6000):
        require(op in ("STA", "LDA", "STZ", "LDX", "LDY", "STX", "STY", "BIT",
                       "ADC", "SBC", "AND", "ORA", "EOR", "CMP", "CPX", "CPY"), f"Unsupported I/O {op}")
        clocks -= (item.x if op in ("STX", "STY", "LDX", "LDY", "CPX", "CPY") else item.m) // 4
    return clocks


def bus_steps(item, n):
    """Expand only reviewed bus sequences. A negative count remains indivisible."""
    op, mode = asm.OPCODES[item.raw[0]]
    if op == "MVN":
        steps = (8, 8, 8, 8, 8, 6, 6)
    elif op == "RTS":
        steps = (8, 6, 6, 8, 8, 6)
    elif op == "JSR" and item.raw[0] == 0x20:
        # Fetch opcode and both operands before the idle and two pushes.
        # $FC has a separate indexed bus sequence.
        steps = (8, 8, 8, 6, 8, 8)
    elif op == "JSL":
        steps = (8, 8, 8, 8, 6, 8, 8, 8)
    elif op in ("PHP", "PHX", "PHY", "PHB", "PHD", "PHA"):
        steps = (8, 6) + (8,) * ((n - 14) // 8)
    elif op == "XBA":
        steps = (8, 6, 6)
    elif n % 8 == 0:
        steps = (8,) * (n // 8)
    elif mode == "r" or op in ("TXA", "INX"):
        steps = (8,) * (n // 8) + (6,)
    elif op == "DEC" and mode == "d":
        steps = (8,) * (2 + item.m // 8) + (6,) + (8,) * (item.m // 8)
    elif mode in ("d", "dx", "wx", "wy"):
        steps = (8,) * len(item.raw) + (6,) + (8,) * (item.m // 8)
    else:
        return (-n,)
    return steps if sum(steps) == n else (-n,)


class PauseTrace(PlayerTrace):
    def __init__(self, cpu):
        super().__init__(cpu)
        self.commands = []
        self.branch = {}

    def clear(self):
        super().clear()
        self.commands.clear()
        self.branch.clear()

    def append(self, pc):
        if pc == 0x7E26E1:
            p = self.cpu
            count, reserved, camera = p.byte(0x6620), p.byte(0xE4), p.word(0x1E60)
            require(0 < count <= len(p.entries) and p.word(0x6623) == camera and
                    p.word(0x6627) == 4 * reserved, "Unexpected sprite command header")
            records = [dict(Group=p.byte(a+22), Frame=p.byte(a+23), Flags=p.byte(a+17), Y=p.word(a+8))
                       for _, _, a, _ in p.entries[-count:]]
            self.commands.append(dict(Camera=camera, Reserved=reserved, Records=records))
        super().append(pc)
        # $7E:25D9 branches to the next instruction. Its target alone
        # cannot distinguish an untaken branch from a taken one.
        op = self.operations[-1][0].mnemonic
        if op in _BRANCH:
            flag, sense = _BRANCH[op]
            self.branch[len(self) - 1] = 22 if bool(self.cpu.p & flag) == sense else 16

    def work(self):
        pairs = zip(self.operations, self[1:] + [self.cpu.pc], strict=True)
        for index, (operation, following) in enumerate(pairs):
            clocks = self.branch[index] if index in self.branch else intrinsic(*operation, following)
            yield operation[0], clocks


def dma_edge(cpu, opcode):
    # Both verified transfers are followed by STZ, either absolute
    # or direct page. Its opcode fetch and first operand are eight each.
    require(opcode in (0x9C, 0x64), "Unreviewed cycle after the pause DMA trigger")
    return cpu + 8, 8


def service(p, pad, post):
    p.trace = PauseTrace(p)
    post(p, pad, 0x8103)
    require(p.pc == 0x7E2042, "Expected an ordinary NMI")
    cpu, edges = 0, []
    for item, n in p.trace.work():
        cpu += n
        if item.mnemonic == "STA" and int.from_bytes(item.raw[1:], "little") == 0x420B:
            edges.append(dma_edge(cpu, p.byte(item.bus + 3)))
    transfers, ports = [], {}
    for address, value in p.writes:
        if 0x064200 <= address < 0x064380:
            ports[address & 65535] = value
        if address == 0x06420B:
            require(value == 1 and len(transfers) < len(edges), "Expected channel zero")
            at, halted = edges[len(transfers)]
            transfers.append(dict(At=at, Halted=halted, Bytes=ports[0x4305] + 256 * ports[0x4306]))
    require(len(edges) == len(transfers), "Missing DMA command")
    return dict(Service=cpu, Transfers=transfers), channel_seven(ports)


def channel_seven(ports):
    enabled = ports.get(0x420C, 0)
    if enabled:
        require(enabled == 128 and [ports.get(i) for i in range(0x4370, 0x4375)] == [1, 38, 2, 9, 0],
                "Unreviewed HDMA channel, mode or table")
    return enabled


def pending_pause(p, pad, post):
    for n, buttons in enumerate(pad[1:], 1):
        p.entries.clear()
        row, hdma = service(p, buttons, post)
        # Idle-loop PC/flags are reconstructed in C#. Either path reloads
        # the same posted value before admission.
        p.run(0x8103, stop=(0x8108,))
        require(p.pc == 0x8108, "Missing scheduler admission")
        p.run(0x8108, stop=(0x8103, 0x9C54), limit=90000)
        active = p.pc == 0x9C54
        require(active or p.pc == 0x8103, "Unknown task return")
        require(not any(a == 0x06420B for a, _ in p.writes), "Unexpected DMA in pause task")
        bus, events = [], []
        for item, clocks in p.trace.work():
            if active and item.bus == 0x9987:
                break
            if item.bus == 0x8131:
                events.append(dict(Step=len(bus), Pc=item.bus))
            bus.extend(bus_steps(item, clocks))
            if item.bus in (0x7E26D4, 0x7E26D8, 0x7E26E1, 0x7E26E5):
                events.append(dict(Step=len(bus), Pc=item.bus))
        else:
            require(not active, "Missing main-task entry")
        # The enable mask is latched by the service. The actual line table
        # is used later, after the task may have cleared the owner's flag.
        lines = bytes(p.byte(i) for i in range(0x902, 0x902+78, 3)) if hdma else b""
        yield dict(Sample=n, **row, Lines=b64encode(lines).decode("ascii"), Task=bus,
                   Events=events, Commands=p.trace.commands, Active=active)
        if active:
            return
    raise ValueError("No return from pause")
