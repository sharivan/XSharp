"""Generate private inputs for X3TaskClockCaptureTests from verified CPU visits.

Only the ordinary $9987..$9C54 prefix uses an instruction count. The C#
clock must determine list, CX4, interrupt, DMA and resume work independently.
"""
from base64 import b64encode
from copy import deepcopy
from itertools import repeat
import json
from struct import unpack_from

from compare_movie_scene import BUTTONS, controls
from linux_movie_audit import require
from linux_x3_task_clock import RAM, collect, private, review_samples
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_sprite_list_work import SpriteTask
from test_x3_task_resume import asm
import x3_air_action_work as air
from x3_camera_lock_work import CameraLockTrace
from x3_catfish_actor_work import CatfishActorTrace
from x3_crablaster_work import CrablasterTrace
from x3_crablaster_break import CrablasterBreakTrace
from x3_fragment_start import FragmentStartTrace
from x3_dash_dust_work import DashDustTrace, MovementSparkTrace
from x3_earth_arc_work import EarthArcTrace
import x3_frost_windup as windup
from x3_player_action import PlayerActionTrace
from x3_player_taps import project as project_taps
from x3_marker_work import CameraMarkerTrace
from x3_recovery_sweep import recovery


def joy1(folder, ref):
    keys = controls(folder / "recording.bk2", dict(movieSha256=ref["movie_sha256"].lower(), inputs=ref["inputs"]))
    bits = [BUTTONS[name] for name in ("B", "Y", "Select", "Start", "Up", "Down", "Left", "Right", "A", "X", "L", "R")]
    return [0] + [sum(0x8000 >> i for i, mask in enumerate(bits) if pad & mask) for pad in keys[1:]]


def setup(image, ram):
    require(len(ram) == RAM and ram[0x2000:0x2624] == asm.read(image, 0x088000, 0x624) and
            ram[0x26A0:0x27EF] == asm.read(image, 0x00D770, 0x14F), "Unexpected relocated code")
    p = SpriteTask(image)
    p.calls.clear()
    p._ram = dict(enumerate(ram, 0x7E0000))
    p.waits = repeat(0)
    return p


def fork_ready_task(p):
    # setup() supplies an always-ready port. Python 3.14 cannot deepcopy
    # itertools.repeat, so give the fork its own identical response stream.
    return deepcopy(p, {id(p.waits): repeat(0)})


def entry(event, phase):
    origin, short = phase
    line = (event.v - 225) % 262
    h = event.tick - origin - line * 1364 + 4 * (short and line > 15)
    return dict(Start=event.tick, V=event.v, H=h, Odd=short ^ (event.v < 225))


def memory(p, start, count):
    return bytes(p._ram.get(0x7E0000 + i, 0) for i in range(start, start + count))


class DisplayTrace:
    """Measure independent script ticks, pose uploads and the player's charge palette."""

    def __init__(self):
        self.calls = []
        self.active = None

    @staticmethod
    def tick(p):
        d = p.d
        return dict(Page=d, Timer=p.byte(d+0x13), Pointer=p.word(d+0x14),
                    Flags=p.byte(d+0x0F), Pose=p.byte(d+0x17))

    @staticmethod
    def transfer(p, alternate):
        return dict(Page=p.d, Alternate=alternate, Pose=p.byte(p.d+0x17), Table=p.word(p.d+0x31),
                    Cursor=p.byte(0xA4), Units=p.byte(0x1F38))

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc in (0x04AF13, 0x04B94A, 0x04BCA2, 0x04BC95, 0x048090, 0x01A7BF, 0x02FDE1):
            if self.active or p.d > 0x1FCD:
                self.calls = None
                return
            if pc == 0x048090:
                require(p.d == 0x09D8, "Pose request outside player dispatch")
                gate = dict(Table=p.byte(p.d+0x31), SavedTable=p.byte(p.d+0xB3),
                            Pose=p.byte(p.d+0x17), SavedPose=p.byte(p.d+0xA4))
                self.active = index, "Requests", dict(Before=gate)
            elif pc == 0x01A7BF:
                gate = dict(Page=p.d, Timer=p.byte(p.d+0x3A), Pad=p.byte(0xA0F),
                            Speed=unpack_from("<h", memory(p, p.d+0x1C, 2))[0])
                self.active = index, "Steering", dict(Before=gate)
            elif pc == 0x02FDE1:
                gate = dict(Page=p.d, Alternate=p.byte(p.d+0x0B), Counter=p.byte(p.d+0x10))
                self.active = index, "Flicker", dict(Before=gate)
            elif pc == 0x04AF13:
                if p.d != 0x09D8 or p.db != 6 or p.p & 0x30 != 0x30:
                    self.calls = None
                    return
                before = dict(Level=p.byte(0xA33), Timer=p.byte(0xA32), Next=p.byte(0xA5A),
                              Weapon=p.byte(0xA0B), Zero=bool(p.byte(0xA8E)), Chips=p.byte(0x1FD7),
                              First=p.byte(0xA66), Second=p.byte(0xA67), Saber=p.byte(0xA8F),
                              Health=p.byte(0x9FF), Logic=p.byte(0x9CC))
                self.active = index, "Palette", dict(Before=before, Copied=None, Notify=False)
            elif pc == 0x04B94A:
                self.active = index, "Ticks", dict(Before=self.tick(p))
            else:
                self.active = index, "Transfers", dict(Before=self.transfer(p, pc == 0x04BC95))
        elif self.active:
            start, kind, call = self.active
            stop = index + 1
            if kind == "Requests" and pc in (0x04809E, 0x0480A2):
                # Charge the JSL here. Its body has its own transfer entry.
                call.update(Requested=pc == 0x04809E)
                if not call["Requested"]:
                    stop = index
            elif kind == "Steering" and pc == 0x01A7DE:
                stop = index
                call.update(Timer=p.byte(p.d+0x3A), Speed=unpack_from("<h", memory(p, p.d+0x1C, 2))[0])
            elif kind == "Flicker" and pc in (0x02FDEE, 0x02FDF2):
                call.update(Submitted=pc == 0x02FDEE)
            elif kind == "Palette":
                if pc == 0x04AF23:
                    call["Copied"] = p.x
                if pc == 0x01802B:
                    call["Notify"] = True
                if pc != 0x04AF66:
                    return
                call.update(Timer=p.byte(0xA32), Next=p.byte(0xA5A))
            elif kind == "Ticks" and pc == 0x04B9B1:
                call.update(After=self.tick(p))
            elif kind == "Transfers" and pc in (0x04BC94, 0x04BD4E):
                call.update(After=self.transfer(p, call["Before"]["Alternate"]))
            else:
                return
            self.calls.append((start, stop, kind, call))
            self.active = None

    def project(self, windows, clocks, other):
        if not self.calls or self.active:
            return None
        result = dict(Palette=[], Ticks=[], Transfers=[], Requests=[], Steering=[], Flicker=[])
        for start, stop, kind, call in self.calls:
            if not any(a <= start and stop <= b for a, b in windows):
                return None
            result[kind].append(call)
            other -= sum(clocks[start:stop])
        return dict(result, Other=other)


class MotionTrace:
    """Read the ten $02:D6F8..D831 motion services independently of actor type."""

    entries = (0x02D6F8, 0x02D719, 0x02D736, 0x02D753, 0x02D76C,
               0x02D77F, 0x02D78E, 0x02D7C2, 0x02D7F3, 0x02D812)
    returns = (0x02D7C1, 0x02D809, 0x02D811, 0x02D829, 0x02D831)

    def __init__(self):
        self.calls = []
        self.active = None

    @staticmethod
    def state(p):
        x = int.from_bytes(memory(p, p.d+4, 3), "little")
        y = int.from_bytes(memory(p, p.d+7, 3), "little")
        vx, vy = unpack_from("<hh", memory(p, p.d+0x1A, 4))
        return dict(X=x, Y=y, Vx=vx, Vy=vy)

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc in self.entries:
            if self.active or p.d > 0x1FE0:
                self.calls = None
                return
            service = dict(Page=p.d, Kind=self.entries.index(pc), Ay=p.byte(p.d+0x1E), Ax=p.byte(p.d+0x1F))
            self.active = index, dict(Entry=service, Before=self.state(p))
        elif self.active and pc in self.returns:
            start, call = self.active
            require(p.d == call["Entry"]["Page"], "Motion service changed its direct page")
            call.update(After=self.state(p))
            self.calls.append((start, index+1, call))
            self.active = None

    def project(self, windows, clocks, other):
        if not self.calls or self.active:
            return None
        moves = []
        for start, stop, call in self.calls:
            if not any(a <= start and stop <= b for a, b in windows):
                return None
            moves.append(call)
            other -= sum(clocks[start:stop])
        return dict(Moves=moves, Other=other)


class WindowTrace:
    """Observe the visibility and lifetime branches, including rejected actors."""

    entries = (0x02D58A, 0x02D5AB, 0x02D5DA, 0x02D611, 0x02D636)
    returns = (0x02D5AA, 0x02D5D9, 0x02D635, 0x02D65A, 0x02D68E,
               0x02D6A3, 0x02D6B8, 0x02D6CD, 0x02D6E2, 0x02D6F7)

    def __init__(self):
        self.calls = []
        self.active = None
        self.counts = bytes(6)

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc in self.entries:
            # Rebuild only complete lists. Another producer between
            # services must leave this pass in the measured interval.
            if self.active or p.d > 0x1FED or memory(p, 0xE8, 6) != self.counts:
                self.calls = None
                return
            kind = self.entries.index(pc)
            entry = dict(Kind=kind, Page=p.d, X=p.word(p.d+5), Y=p.word(p.d+8),
                         CameraX=p.word(0x1E5D), CameraY=p.word(0x1E60),
                         Margin=p.a & 255 if kind in (1, 2) else 0, Priority=p.byte(p.d+0x12))
            self.active = index, entry
        elif self.active and pc in self.returns:
            start, entry = self.active
            require(p.d == entry["Page"], "Window check changed its direct page")
            if entry["Kind"] < 2:
                inside = not (p.p & 1)
            else:
                flag = p.byte(p.d + 14)
                require(flag in (0, 0x81), "Unexpected actor visibility flag")
                inside = flag != 0
            self.counts = memory(p, 0xE8, 6)
            self.calls.append((start, index+1, dict(Entry=entry, Inside=inside)))
            self.active = None

    def project(self, p, windows, clocks, other):
        if not self.calls or self.active or memory(p, 0xE8, 6) != self.counts:
            return None
        checks = []
        for start, stop, call in self.calls:
            if not any(a <= start and stop <= b for a, b in windows):
                return None
            checks.append(call)
            other -= sum(clocks[start:stop])
        return dict(Checks=checks, Other=other)


class CollisionTrace:
    """$04:CB74 owns its nested pair checks. Other callers use $CC5C directly."""

    def __init__(self):
        self.calls = []
        self.scan = None
        self.pair = None

    @staticmethod
    def box(p, page):
        return dict(X=p.word(page+5), Y=p.word(page+8), Flags=p.byte(page+17),
                    Descriptor=p.word(page+32))

    def shot(self, p, page):
        if not p.byte(page):
            return None
        return dict(Family=p.byte(page+10), Disabled=p.byte(page+48), Collider=self.box(p, page))

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc == 0x04CB74:
            if self.scan or self.pair or p.db != 6 or not (p.p & 0x20) or p.d > 0x1FCF:
                self.calls = None
                return
            d = p.d
            receiver = dict(Page=d, Health=p.byte(d+39), Disabled=p.byte(d+48),
                            Visible=p.byte(d+14), Exclusion=p.byte(d+47), Collider=self.box(p, d))
            shots = [self.shot(p, page) for page in range(0x10D8, 0x1318, 64)]
            self.scan = index, dict(Before=receiver, Shots=shots, Checks=[])
        elif pc == 0x04CC5C:
            if self.pair or p.db != 6 or p.p & 0x30 != 0x20 or max(p.d, p.x) > 0x1FDE:
                self.calls = None
                return
            first, second = self.box(p, p.d), self.box(p, p.x)
            if any(box["Descriptor"] and not 0x8000 <= box["Descriptor"] <= 0xFFFC for box in (first, second)):
                self.calls = None
                return
            self.pair = index, p.x, dict(Page=p.d, First=first, Second=second)
        elif self.pair and pc in (0x04CC63, 0x04CC6B, 0x04CD64):
            start, page, pair = self.pair
            require((p.d, p.x) == (pair["Page"], page), "Contact changed an actor base")
            x, y = unpack_from("<hh", memory(p, 0, 4)) if pc == 0x04CD64 else (None, None)
            check = dict(Hit=bool(p.p & 1), OverlapX=x, OverlapY=y)
            if self.scan:
                self.scan[1]["Checks"].append(dict(Slot=page, Result=check))
            else:
                self.calls.append((start, index+1, "Pairs", dict(Before=pair, Result=check)))
            self.pair = None
        elif self.scan and pc in (0x04CBC3, 0x04CBB0):
            start, call = self.scan
            require(call["Before"]["Page"] == p.d and not self.pair, "Unclosed receiver pair")
            # Include the jump to $CEDC, leaving damage to its own service.
            call.update(Slot=p.x if pc == 0x04CBB0 else 0, Health=p.byte(p.d+39))
            self.calls.append((start, index+1, "Scans", call))
            self.scan = None

    def project(self, windows, clocks, other):
        if not self.calls or self.scan or self.pair:
            return None
        result = dict(Pairs=[], Scans=[])
        for start, stop, key, call in self.calls:
            if not any(a <= start and stop <= b for a, b in windows):
                return None
            result[key].append(call)
            other -= sum(clocks[start:stop])
        return dict(result, Other=other)


class WrapperTrace:
    """Collect the native family before an admitted record can replace itself."""

    CALLS = (0xDBAB, 0xDC12, 0xDC65, 0xDAAC, 0xDCCC, 0xDB1B, 0xDB6D, 0xDA8F)
    JUMPS = (0xDC03, 0xDC56, 0xDCBD, 0xDB04, 0xDD24)

    def __init__(self):
        self.entries = {}

    def observe(self, p, index, pc):
        group = self.CALLS.index(pc)
        self.entries[index + 1] = group, p.byte(p.d+10)

    def project(self, trace, windows, clocks, other):
        if not self.entries:
            return None
        bodies = dict(windows)
        calls = []
        for start, (group, family) in self.entries.items():
            stop = bodies.get(start, start)
            # Five wrappers tail-jump through their family table. The
            # last three walkers have already indexed it in the JSR.
            if group < len(self.JUMPS):
                try:
                    dispatch = trace.index(self.JUMPS[group], start, stop) + 1
                except ValueError:
                    return None
            else:
                dispatch = start
            if dispatch >= stop or trace.operations[stop-1][0].raw[0] != 0x60:
                return None
            stub = trace[dispatch]
            if dispatch == stop - 1:
                entry = 0
            else:
                op = trace.operations[dispatch][0].raw
                if op[0] != 0x22 or trace[stop-1] != stub + 4:
                    return None
                entry = int.from_bytes(op[1:], "little")
                other -= clocks[dispatch]
            other -= sum(clocks[start:dispatch]) + clocks[stop-1]
            calls.append(dict(Pool=group, Family=family, Stub=stub, Entry=entry))
        return dict(Calls=calls, Other=other)


class FragmentTrace:
    """$02:FD23/FD2B updates before integration. Keep the four nested services separate."""

    def __init__(self):
        self.active = None
        self.calls = []

    @staticmethod
    def state(p):
        d = p.d
        return dict(Active=p.byte(d), Age=p.byte(d+16), Y=p.word(d+8), Limit=p.word(d+12),
                    Vy=unpack_from("<h", memory(p, d+28, 2))[0], Count=p.byte(0x0A82))

    def observe(self, p, index, pc):
        if self.calls is None:
            return
        if pc in (0x02FD23, 0x02FD2B):
            if self.active and pc == 0x02FD2B and self.active[1]["Entry"]["Checked"]:
                return
            checked = pc == 0x02FD23
            d = p.d
            if self.active or d > 0x1FE0 or p.p & 0x30 != 0x30:
                self.calls = None
                return
            if not p.byte(d+1) and not (checked and p.byte(0x1F5F) & 64):
                return  # The creation path uses different services.
            entry = dict(Page=d, Checked=checked, Family=p.byte(d+10), Flags=p.byte(0x1F5F),
                         X=p.word(d+5), CameraX=p.word(0x1E5D), CameraY=p.word(0x1E60), Gravity=p.byte(d+30))
            self.active = [(index, None)], dict(Entry=entry, Before=self.state(p))
        elif self.active:
            spans, call = self.active
            require(p.d == call["Entry"]["Page"], "Fragment changed its direct page")
            if pc == 0x02FDCA:
                spans.append((index, None))
                return
            if pc == 0x02FDDD:
                spans.append((index, index+1))
                self.calls.append(self.active)
                self.active = None
                return
            start, stop = spans[-1]
            require(stop is None, "Unexpected fragment return")
            spans[-1] = (start, index+1)
            if pc == 0x02FDC6:
                return
            # FDD9 precedes integration. FDD5 precedes retirement.
            call.update(After=self.state(p), Moves=pc == 0x02FDD9)
            if not call["Moves"]:
                self.calls.append(self.active)
                self.active = None

    def project(self, windows, clocks, other):
        if not self.calls or self.active:
            return None
        calls = []
        for spans, call in self.calls:
            if not any(a <= spans[0][0] and spans[-1][1] <= b for a, b in windows):
                return None
            other -= sum(sum(clocks[start:stop]) for start, stop in spans)
            calls.append(call)
        return dict(Calls=calls, Other=other)


def main_input(p):
    return dict(Held=p.word(0x0A0E), Previous=p.word(0x0A10), Pressed=p.word(0x0A12), Seed=p.word(0x09D6))


class ArmorTrace:
    """Follow the fixed armor records from their long call until they return to bank zero."""

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, p, index, address):
        if self.calls is None:
            return
        if address == 0x01836B:
            if (self.active or p.db != 6 or p.d not in (0x0AE8, 0x0B08, 0x0B28) or
                    not p.byte(p.d) or p.byte(p.d+10) != 0 or p.byte(p.d+16) not in (0x35, 0x5D) or
                    p.d != 0x0AE8 + 32 * p.byte(p.d+11)):
                self.calls = None
                return
            self.active = index, dict(Page=p.d, Player=b64encode(memory(p, 0x09D8, 32)).decode("ascii"),
                                      Before=b64encode(memory(p, p.d, 32)).decode("ascii"))
        elif self.active and address < 0x10000:
            start, call = self.active
            call["After"] = b64encode(memory(p, call["Page"], 32)).decode("ascii")
            self.calls.append((start, index, call))
            self.active = None

    def project(self, wrappers, clocks, other):
        if not self.calls or self.active or not wrappers:
            return None
        admitted = [w for w in wrappers["Calls"] if w["Pool"] == 7 and w["Entry"] == 0x01836B]
        if len(admitted) != len(self.calls):
            return None
        return dict(Calls=[call for _, _, call in self.calls],
                    Other=other - sum(sum(clocks[a:b]) for a, b, _ in self.calls))


class ChargeTrace:
    """Isolate the charge effect between its wrapper and the separate drawing services."""

    def __init__(self):
        self.calls = []
        self.active = None

    def observe(self, p, index, address):
        if self.calls is None:
            return
        if address == 0x0184C1:
            page = p.d
            if (self.active or page not in range(0x0B48, 0x0CC8, 32) or p.byte(page+10) != 1 or
                    p.byte(page) != 255 or p.byte(page+1) not in (0, 1)):
                self.calls = None
                return
            entry = dict(Page=page, Initializing=not p.byte(page+1), Health=p.byte(0x9FF),
                         Selection=p.byte(0xA0B), Counter=p.byte(0xA2F), Phase=p.byte(0xA30),
                         Zero=bool(p.byte(0xA8E)), Arms=bool(p.byte(0x1FD1) & 2), Saber=bool(p.byte(0xA8F)))
            self.active = index, dict(Entry=entry, Before=b64encode(memory(p, page, 32)).decode("ascii"))
        elif self.active and address < 0x10000:
            start, call = self.active
            page = call["Entry"]["Page"]
            call["After"] = b64encode(memory(p, page, 32)).decode("ascii")
            self.calls.append((start, index, call))
            self.active = None

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        calls = result["Wrappers"]["Calls"]
        if len(self.calls) != sum(w["Pool"] == 1 and w["Entry"] == 0x0184C1 for w in calls):
            return None
        if "Display" not in result or "Visibility" not in result:
            return None
        for a, b, _ in self.calls:
            # A continuing effect has a script tick, then a window check.
            # A retiring one has neither. Leave partial intervals measured.
            ticks = [(i, j) for i, j, kind, _ in trace.display.calls if a <= i and j <= b and kind == "Ticks"]
            checks = [(i, j) for i, j, _ in trace.visibility.calls if a <= i and j <= b]
            if len(ticks) != len(checks) or len(ticks) > 1 or ticks and ticks[0][1] > checks[0][0]:
                return None
            other -= sum(clocks[a:b]) - sum(sum(clocks[i:j]) for i, j in ticks + checks)
        return dict(Calls=[call for _, _, call in self.calls], Other=other)


class FrostTrace:
    """Pair each shield body with the services already charged in the same sweep."""

    def __init__(self):
        self.active = None
        self.calls = []
        self.windups = {}

    @staticmethod
    def effects(p):
        return sum(1 << i for i in range(40) if p.byte(0x1818+32*i))

    def observe(self, trace, address):
        if self.calls is None:
            return
        p, index = trace.cpu, len(trace)
        if address == 0x01A672:
            if self.active or p.d not in range(0x10D8, 0x1318, 64) or p.byte(p.d+10) != 13:
                self.calls = None
                return
            before = memory(p, p.d, 64)
            burst = None
            if before[1] in (4, 6) and not before[59]:
                burst = dict(Occupied=self.effects(p), Count=p.byte(0xA82))
            self.active = index, p.d, before, burst
            # $00:872F is a nested upload in the first three visits.
            # Close this call only at the return from the family JSL.
            self.return_pc = trace[-1] + 4 if trace else None
            if before[1] in (0, 2) and not before[2] and not before[3]:
                self.windups[index] = windup.begin(p, before[1])
        elif self.active:
            start, page, before, burst = self.active
            if address != self.return_pc:
                if address in (0x01A6BA, 0x01A732) and self.windups.get(start):
                    self.windups[start]["Material"] = p.a & 255
                return
            if self.windups.get(start):
                windup.finish(p, self.windups[start])
            if burst:
                burst.update(Next=self.effects(p), Total=p.byte(0xA82))
            self.calls.append((start, index, page, before, memory(p, page, 64), burst))
            self.active = None

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active or "Wrappers" not in result:
            return None
        calls = result["Wrappers"]["Calls"]
        if len(self.calls) != sum(w["Pool"] == 0 and w["Entry"] == 0x01A672 for w in calls):
            return None

        # Link by interval and ordinal. A second traversal can revisit a
        # page, so the page number alone cannot identify its nested calls.
        services = {}
        if "Contacts" in result.get("Terrain", {}):
            services["Contact"] = trace.contacts
        if "Motion" in result:
            services["Move"] = trace.motion.calls
        if "Visibility" in result:
            services["Window"] = trace.visibility.calls
        if "Display" in result:
            for kind in ("Ticks", "Steering"):
                services[kind] = [r for r in trace.display.calls if r[2] == kind]

        records = []
        for start, end, page, before, after, burst in self.calls:
            routine, phase = before[1:3]
            needed = set()
            if routine == 2:
                if before[3] or before[56] < 128 or phase not in (2, 4, 6, 8, 10, 12):
                    continue
                if phase in (2, 4, 6, 8, 10):
                    needed.add("Contact")
                if phase != 12 or before[58] != 1:
                    needed.add("Window")
                    if phase in (2, 4, 12):
                        needed.add("Move")
                    if phase in (2, 6, 8, 12):
                        needed.add("Ticks")
                    if phase == 2:
                        needed.add("Steering")
            elif routine in (4, 6):
                if burst:
                    needed.add("Window")
            else:
                continue
            spans = [(name, k, a, b) for name, group in services.items()
                     for k, (a, b, *_) in enumerate(group) if start <= a and b <= end]
            links = {name: k for name, k, _, _ in spans}
            if len(links) != len(spans) or links.keys() != needed:
                continue
            if "Contact" in links:
                contact = services["Contact"][links["Contact"]][2]["Flags"]
                if phase == 2 and contact & 3 or phase in (6, 8, 10) and not contact & 4:
                    continue
            if routine == 2 and phase in (6, 8):
                flags = services["Ticks"][links["Ticks"]][3]["After"]["Flags"]
                if flags & 127 > 3:
                    continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for _, _, a, b in spans)
            records.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                                After=b64encode(after).decode("ascii"), Burst=burst, **links))
        if records:
            return dict(Calls=records, Skipped=len(self.calls) - len(records), Other=other)
        return None


class EnvironmentTrace:
    """Pair idle platforms and palette programs with the same sweep's nested calls."""

    PLATFORM = 0x01CBA9
    PALETTE = 0x02FE6C
    BODIES = (PLATFORM, PALETTE)

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, p, index, address):
        if self.calls is None:
            return
        if address in self.BODIES:
            length = 64 if address == self.PLATFORM else 32
            if self.active or not 0 <= p.d <= 8192 - length:
                self.calls = None
                return
            owner = memory(p, p.d, length)
            player = dict(X=p.word(0x09DD), Y=p.word(0x09E0), Health=p.byte(0x09FF))
            self.active = index, address, p.d, owner, player
        elif self.active and address < 0x10000:
            start, entry, page, before, player = self.active
            self.calls.append((start, index, entry, page, before, memory(p, page, len(before)), player))
            self.active = None

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active:
            return None
        direct = {}
        if "Wrappers" in result:
            wrappers = result["Wrappers"]["Calls"]
            if len(self.calls) != sum(w["Entry"] in self.BODIES for w in wrappers):
                return None
        else:
            # During a stopped walk, only completed calls can be isolated.
            # Keep the admission code measured and retain each observed entry
            # in order. A nested call is not another direct dispatch.
            if result["Visits"] or any(not a or trace[a-1] >= 0x10000 for a, *_ in self.calls):
                return None
            entries = [pc for pc in trace if pc in self.BODIES]
            if entries != [entry for _, _, entry, *_ in self.calls]:
                return None
            direct["DirectEntries"] = entries
        services = {}
        if "Visibility" in result:
            services["Window"] = trace.visibility.calls
        if "Display" in result:
            services["Ticks"] = [row for row in trace.display.calls if row[2] == "Ticks"]
        if "Collisions" in result:
            services["Pair"] = [row for row in trace.collisions.calls if row[2] == "Pairs"]

        records = []
        for start, end, entry, page, before, after, player in self.calls:
            if entry == self.PALETTE:
                if before[10] != 0x33 or before[1] != 4:
                    continue
                required = set()
            else:
                if before[10] != 0x37 or before[1] != 2 or before[2]:
                    continue
                required = {"Window", "Ticks"}
                if player["Health"] & 127:
                    required.add("Pair")
            spans = [(key, i, a, b) for key, group in services.items()
                     for i, (a, b, *_) in enumerate(group) if start <= a and b <= end]
            links = {key: i for key, i, _, _ in spans}
            if len(links) != len(spans) or links.keys() != required:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for _, _, a, b in spans)
            records.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                                After=b64encode(after).decode("ascii"), **player, **links))
        if records and (not direct or len(records) == len(self.calls)):
            return dict(Calls=records, Skipped=len(self.calls) - len(records), Other=other, **direct)
        return None


class RotorTrace:
    """Direct Earth Commander rotor and small explosion bodies."""

    ROTOR = 0x04EB26
    EXPLOSION = 0x01F31C
    BODIES = (ROTOR, EXPLOSION)

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, p, index, address):
        if self.calls is None:
            return
        if address in self.BODIES:
            rotor = address == self.ROTOR
            size = 64 if rotor else 32
            if self.active or not 0 <= p.d <= 8192 - size:
                self.calls = None
                return
            before = memory(p, p.d, size)
            owner = None
            if rotor and before[1] != 4:
                target = p.word(p.d+62)
                if target in range(0x0D18, 0x10D8, 64) and p.byte(target) == 1 and p.byte(target+10) == 6:
                    owner = p.byte(target+1)
            self.active = index, address, p.d, before, owner
        elif self.active and address < 0x10000:
            start, entry, page, before, owner = self.active
            self.calls.append((start, index, entry, page, before, memory(p, page, len(before)), owner))
            self.active = None

    def links(self, result, entry, page, before, owner, spans):
        names = [name for _, _, name, _ in spans]
        if before[0] != 1 or before[3]:
            return None
        routine, phase = before[1:3]
        if entry == self.EXPLOSION:
            if (page not in range(0x1818, 0x1D18, 32) or phase or
                    (before[10], before[11], before[22]) != (2, 5, 8)):
                return None
            if routine == 0 and names == ["Window"]:
                return dict(Window=spans[0][3])
            if routine == 1 and names and names[0] == "Ticks":
                tick = spans[0][3]
                last = result["Display"]["Ticks"][tick]["After"]["Flags"] & 128
                if last and names == ["Ticks"]:
                    return dict(Ticks=tick)
                if not last and names == ["Ticks", "Window"]:
                    return dict(Ticks=tick, Window=spans[1][3])
            return None

        if page not in range(0x1318, 0x1518, 64) or before[10] != 3 or before[11] > 1:
            return None
        if routine == 0 and not phase and owner == 2 and not names:
            return {}
        if routine == 4 and phase in (1, 4) and not names:
            return {}
        if routine != 2 or phase or before[39] != 12 or names[:2] != ["Ticks", "Window"]:
            return None
        lifetime = spans[1][3]
        if not result["Visibility"]["Checks"][lifetime]["Inside"]:
            return None
        if owner == 4 and len(names) == 2:
            return dict(Ticks=spans[0][3], Lifetime=lifetime)
        if owner == 2 and names[2:] == ["Scans", "Window"]:
            scan = spans[2][3]
            if result["Collisions"]["Scans"][scan]["Slot"] == 0:
                return dict(Ticks=spans[0][3], Lifetime=lifetime, Scan=scan, Window=spans[3][3])
        return None

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active:
            return None
        direct = {}
        if "Wrappers" in result:
            entries = [w["Entry"] for w in result["Wrappers"]["Calls"] if w["Entry"] in self.BODIES]
        else:
            if result["Visits"] or any(not a or trace[a-1] >= 0x10000 for a, *_ in self.calls):
                return None
            entries = [pc for pc in trace if pc in self.BODIES]
            direct["DirectEntries"] = entries
        if entries != [entry for _, _, entry, *_ in self.calls]:
            return None
        groups = {}
        if "Display" in result:
            groups["Ticks"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Collisions" in result:
            for kind in ("Scans", "Pairs"):
                groups[kind] = [r for r in trace.collisions.calls if r[2] == kind]
        records = []
        for start, end, entry, page, before, after, owner in self.calls:
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            links = self.links(result, entry, page, before, owner, spans)
            if links is None:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            records.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                                After=b64encode(after).decode("ascii"), Owner=owner, **links))
        if records and (not direct or len(records) == len(self.calls)):
            return dict(Calls=records, Skipped=len(self.calls) - len(records), Other=other, **direct)
        return None


class HealthItemTrace:
    """Link launched health calls to the services visited within their own JSL."""

    ENTRY = 0x01D6BD

    def __init__(self):
        self.active = None
        self.calls = []

    def observe(self, p, index, address, previous):
        if self.calls is None:
            return
        if address == self.ENTRY:
            if self.active or previous is None or previous >= 0x10000 or p.d not in range(0x1518, 0x1818, 48):
                self.calls = None
                return
            meters = dict(Health=p.byte(0x9FF) & 127, Capacity=p.byte(0x1FD2),
                          Reserve=p.byte(0x1FB7), SavedAction=p.byte(0xA42))
            self.active = previous+4, index, p.d, memory(p, p.d, 48), meters
        elif self.active and address == self.active[0]:
            _, start, page, before, meters = self.active
            finish = dict(Health=p.byte(0x9FF) & 127, Reserve=p.byte(0x1FB7), Request=p.byte(0xA7B))
            self.calls.append((start, index, page, before, memory(p, page, 48), meters, finish))
            self.active = None

    @staticmethod
    def links(result, before, meters, spans):
        active, routine, phase, mode = before[:4]
        kind, timer, counter = before[11], before[38], before[39]
        prior = before[43]
        health, capacity, reserve = meters["Health"], meters["Capacity"], meters["Reserve"]
        healing = routine == 2 and phase == 6 and mode in (2, 4)
        if (before[10] != 2 or kind not in (0, 2) or prior not in (0, 4) or
                not 0 < health <= capacity <= 32 or active != (129 if healing else 1)):
            return None
        links = {}
        for _, _, name, ordinal in spans:
            if name == "Window":
                check = result["Visibility"]["Checks"][ordinal]
                if not check["Inside"] or check["Entry"]["Kind"] not in (0, 4):
                    return None
                if not check["Entry"]["Kind"]:
                    name = "Lifetime"
            if name in links:
                return None
            links[name] = ordinal
        order = list(links)
        if (routine, phase, mode) == (0, 0, 0):
            return links if order == ["Window"] else None
        if routine == 4 and phase == 6 and mode in (0, 4):
            return links if not order else None
        if routine != 2 or order[:1] != ["Lifetime"]:
            return None
        if (phase, mode) == (0, 0):
            return links if len(order) == 1 else None
        if phase == 6 and len(order) == 1 and 1 <= timer <= 4:
            if mode == 2 and 0 < counter <= (2 if kind else 8):
                due = kind == 0 and health+1 == capacity or kind == 2 and health+1 < capacity
                if timer > 1 or due:
                    return links
            if mode == 4 and timer == 4 and meters["SavedAction"] in (4, 6, 0x14):
                return links
            if mode == 6 and not kind:
                return links
            return None
        speed = int.from_bytes(before[28:30], "little", signed=True)
        if (phase, mode) == (0, 1) and 0 <= speed < 55:
            return links if order[1:] == ["Move", "Window"] else None
        if "Contact" not in links or "Pair" not in links:
            return None
        flags = result["Terrain"]["Contacts"][links["Contact"]]["Flags"]
        hit = result["Collisions"]["Pairs"][links["Pair"]]["Result"]["Hit"]
        if phase in (0, 2):
            if mode != 1 or flags not in (0, 4) or order[1:] != ["Move", "Window", "Contact", "Pair"]:
                return None
            if phase == 0:
                return links if speed >= 55 and not flags and not hit else None
            if not 55-5*256 <= speed <= 0 or timer != 255 or prior and flags != 4:
                return None
            if not hit:
                return links
            if flags:
                return None
            if health < capacity:
                return links if kind == 2 else None
            return links if not kind and 0x80 <= reserve < 0x8E and reserve != 0x8C else None
        if phase != 4 or mode > 1 or prior != 4 or flags != 4 or not 1 < timer <= 240:
            return None
        blink = timer < 60
        draw = not blink or counter & 1
        if blink and kind or not mode and (timer != 240 or hit):
            return None
        if hit and (not draw or blink and health < capacity):
            return None
        if hit and health == capacity and not 0x80 <= reserve < (0x8D if kind else 0x8C):
            return None
        expected = ["Contact"] + (["Window"] if draw else []) + ["Pair"] + ([] if hit else ["Tick"])
        return links if order[1:] == expected else None

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active:
            return None
        direct = {}
        if "Wrappers" in result:
            entries = [w["Entry"] for w in result["Wrappers"]["Calls"] if w["Entry"] == self.ENTRY]
        else:
            if result["Visits"] or any(not a or trace[a-1] >= 0x10000 for a, *_ in self.calls):
                return None
            entries = [pc for pc in trace if pc == self.ENTRY]
            direct["DirectEntries"] = entries
        if len(entries) != len(self.calls):
            return None
        groups = {}
        if "Display" in result:
            groups["Tick"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Collisions" in result:
            groups["Pair"] = [r for r in trace.collisions.calls if r[2] == "Pairs"]
        if "Motion" in result:
            groups["Move"] = trace.motion.calls
        if "Contacts" in result.get("Terrain", {}):
            groups["Contact"] = trace.contacts
        records = []
        for start, end, page, before, after, meters, finish in self.calls:
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            links = self.links(result, before, meters, spans)
            if links is None:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            records.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                                After=b64encode(after).decode("ascii"), Meters=meters, **finish, **links))
        if records and (not direct or len(records) == len(self.calls)):
            return dict(Calls=records, Skipped=len(self.calls)-len(records), Other=other, **direct)
        return None


class EarthCommanderTrace:
    """Direct $07:995D bodies including the first-fit projectile requests."""

    ENTRY = 0x07995D
    SLOTS = range(0x1318, 0x1518, 64)

    def __init__(self):
        self.active = None
        self.calls = []

    def occupied(self, p):
        return sum(int(p.word(slot) != 0) << i for i, slot in enumerate(self.SLOTS))

    def observe(self, p, index, address, previous):
        if self.calls is None:
            return
        if address == self.ENTRY:
            if self.active or previous is None or previous >= 0x10000 or p.d not in range(0x0D18, 0x10D8, 64):
                self.calls = None
                return
            before = memory(p, p.d, 64)
            rotor = None
            if before[1] == 2 and before[2] in (0, 2):
                owner = p.word(p.d+60)
                if (owner in self.SLOTS and p.byte(owner) == 1 and p.byte(owner+10) == 3 and
                        p.word(owner+62) == p.d):
                    rotor = p.byte(owner+1)
            reserve = before[1] == 0 or before[1] == 2 and (before[57] == 0 or rotor == 4)
            mask = self.occupied(p) if reserve else None
            self.active = previous+4, index, p.d, before, p.word(0x09DD), rotor, mask
        elif self.active and address == self.active[0]:
            _, start, page, before, x, rotor, mask = self.active
            added = None
            if mask is not None:
                added = self.occupied(p) & ~mask
                for i, slot in enumerate(self.SLOTS):
                    if added & (1 << i):
                        if p.word(slot+62) != page or p.byte(slot+10) != (3 if before[1] == 0 else 4):
                            added = None
                            break
            self.calls.append((start, index, page, before, memory(p, page, 64), x, rotor, mask, added))
            self.active = None

    @staticmethod
    def links(result, before, x, rotor, mask, added, spans):
        active, routine, phase, side = before[:4]
        if active != 1 or before[10:12] != bytes((6, 0)) or side > 1:
            return None
        if mask is not None and added is None:
            return None
        if routine == 0 and not phase and mask is not None and not spans:
            return {}
        if routine == 4 and phase == 4 and not spans:
            return {}
        if routine != 2 or before[39] != 5 or before[57] > 23:
            return None

        links = {}
        for _, _, key, ordinal in spans:
            if key == "Contact":
                key = "Last" if "First" in links else "First"
            if key in links:
                return None
            links[key] = ordinal
        order = list(links)
        if phase in (0, 2):
            if rotor not in (2, 4) or rotor == 4 and not before[57]:
                return None
            if phase == 2 and (before[53] > 3 or not before[53] and (before[54] > 31 or before[55] > 6)):
                return None
            expected = [] if phase == 2 and before[53] == 2 else ["Move"]
        elif phase in (4, 6):
            if phase == 6 and not before[56]:
                return None
            expected = [] if phase == 6 and before[56] == 1 else ["First", "Move", "Last"]
            if expected:
                if "First" not in links or "Last" not in links:
                    return None
                contacts = result["Terrain"]["Contacts"]
                first, last = contacts[links["First"]], contacts[links["Last"]]
                if phase == 4:
                    if first["Flags"] or last["Flags"] not in (0, 4) or last["Flags"] and x >= last["X"]:
                        return None
                elif first["Flags"] != 4 or last["Flags"] != 4 or not -512 <= int.from_bytes(
                        before[26:28], "little", signed=True) < 0:
                    return None
        else:
            return None
        expected.extend(("Tick", "Scan"))
        if "Pair" in links:
            if not before[14] or result["Collisions"]["Pairs"][links["Pair"]]["Result"]["Hit"]:
                return None
            expected.append("Pair")
        expected.append("Window")
        if order != expected or result["Collisions"]["Scans"][links["Scan"]]["Slot"]:
            return None
        return links

    def project(self, trace, result, clocks, other):
        if not self.calls or self.active:
            return None
        direct = {}
        if "Wrappers" in result:
            entries = [w["Entry"] for w in result["Wrappers"]["Calls"] if w["Entry"] == self.ENTRY]
        else:
            if result["Visits"] or any(not a or trace[a-1] >= 0x10000 for a, *_ in self.calls):
                return None
            entries = [pc for pc in trace if pc == self.ENTRY]
            direct["DirectEntries"] = entries
        if len(entries) != len(self.calls):
            return None
        groups = {}
        if "Display" in result:
            groups["Tick"] = [r for r in trace.display.calls if r[2] == "Ticks"]
        if "Visibility" in result:
            groups["Window"] = trace.visibility.calls
        if "Collisions" in result:
            groups["Pair"] = [r for r in trace.collisions.calls if r[2] == "Pairs"]
            groups["Scan"] = [r for r in trace.collisions.calls if r[2] == "Scans"]
        if "Motion" in result:
            groups["Move"] = trace.motion.calls
        if "Contacts" in result.get("Terrain", {}):
            groups["Contact"] = trace.contacts
        records = []
        for start, end, page, before, after, x, rotor, mask, added in self.calls:
            spans = sorted((a, b, key, i) for key, group in groups.items()
                           for i, (a, b, *_) in enumerate(group) if start <= a and b <= end)
            links = self.links(result, before, x, rotor, mask, added, spans)
            if links is None:
                continue
            other -= sum(clocks[start:end]) - sum(sum(clocks[a:b]) for a, b, _, _ in spans)
            records.append(dict(Page=page, Before=b64encode(before).decode("ascii"),
                                After=b64encode(after).decode("ascii"), X=x, Rotor=rotor,
                                Occupied=mask, Allocated=added, **links))
        if records and (not direct or len(records) == len(self.calls)):
            return dict(Calls=records, Skipped=len(self.calls)-len(records), Other=other, **direct)
        return None


class PlayerPrepassTrace:
    """$04:8000 up to the call at $804B. Leave the three map lookups to Terrain."""

    CHECKS = (0x04B1B3, 0x04B214, 0x04B26F)
    WATCH = (0x048000, 0x04804B, *CHECKS)

    def __init__(self):
        self.start = self.stop = None
        self.hits = []

    def observe(self, trace, pc):
        p = trace.cpu
        page = 0x09D8
        if pc == 0x048000:
            if not trace or trace[-1] != 0xD98B or self.start is not None:
                return
            self.start = len(trace)
            self.entry = dict(VelocityX=unpack_from("<h", memory(p, page + 0x1A, 2))[0],
                              Flags11=p.byte(page+0x11), Kind2E=p.byte(page+0x2E),
                              Contact2B=p.byte(page+0x2B), Contact2C=p.byte(page+0x2C),
                              Gate1F1D=p.byte(0x1F1D), Gate30=p.byte(page+0x30), Gate88=p.byte(page+0x88),
                              Water=p.word(0x1F40), Y=p.word(page+8), Gravity1E=p.byte(page+0x1E),
                              History72=p.byte(page+0x72), HistoryAE=p.byte(page+0xAE), HistoryAF=p.byte(page+0xAF),
                              Held36=p.word(page+0x36), Pressed3A=p.word(page+0x3A),
                              Held9C=p.word(page+0x9C), Pressed9E=p.word(page+0x9E))
        elif self.start is not None and self.stop is None and p.d == page:
            if pc in self.CHECKS:
                self.hits.append((pc, p.a & 255))
            elif pc == 0x04804B:
                self.stop = len(trace)
                self.after = dict(Index65=p.byte(page+0x65), Contact5E=p.byte(page+0x5E), Gate8A=p.byte(page+0x8A),
                                  Gravity1E=p.byte(page+0x1E), History72=p.byte(page+0x72),
                                  HistoryAE=p.byte(page+0xAE), HistoryAF=p.byte(page+0xAF),
                                  OffsetX=p.byte(page+0x29), OffsetY=p.byte(page+0x2A),
                                  Held36=p.word(page+0x36), Pressed3A=p.word(page+0x3A), PreviousA0=p.word(page+0xA0))

    def project(self, trace, windows, clocks, other):
        first, end = self.start, self.stop
        if (end is None or trace.count(0x048000) != 1 or
                not any(a <= first and end <= b for a, b in windows)):
            return None
        if (tuple(pc for pc, _ in self.hits) != self.CHECKS or
                any(value == marker for (_, value), marker in zip(self.hits, (0x0E, 0x30, 0x31)))):
            return None
        # A carried $31 effect or active +74 takes another branch, even
        # when all three lookups currently miss. Require the ordinary exits.
        path = trace[first:end]
        if (path.count(0x04B206) != 3 or 0x04B336 not in path[:-1] or
                path[path.index(0x04B336) + 1] != 0x04B37D):
            return None
        lookups = [(i, direct, x, y) for i, direct, x, y in trace.terrain if first <= i < end]
        if [row[1:] for row in lookups] != [(True, 0, 8), (True, 0, 8), (True, 0, -8)]:
            return None
        work = sum(clocks[first:end])
        for (i, *_), limit in zip(lookups, (lookups[1][0], lookups[2][0], end)):
            try:
                exit_site = trace.index(0x04BEBF, i+1, limit)
            except ValueError:
                return None
            work -= sum(clocks[i:exit_site+1])
        return dict(Entry=self.entry, After=self.after, Other=other-work)


class PlayerShoulderTrace:
    """$04:804B through $8053, including the three JSRs and their returns."""

    SITES = (0x04804B, 0x04804E, 0x048051, 0x048054)
    # Charge cancellation, live-count handlers and allocation need separate clocks.
    LONG_CHARGE = (0x04B7B6, 0x04B777, 0x04B788, 0x04B7EC, 0x04B7FD)

    def __init__(self):
        self.boundaries = []

    def observe(self, trace, pc):
        p = trace.cpu
        if (p.d, p.db, p.m, p.ix, p.p & 8) != (0x09D8, 6, 8, 8, 0):
            return
        self.boundaries.append((pc, len(trace), p.s))
        if pc == self.SITES[0]:
            self.delay = p.byte(p.d+0xAB)
        elif pc == self.SITES[1]:
            # Both guards read the weapon after shoulder selection. On a
            # switch the list loader itself remains in the residual.
            self.entry = dict(Action=p.byte(p.d+2), Weapon=p.byte(p.d+0x33), Active=p.byte(p.d+0x35),
                              Held37=p.byte(p.d+0x37), Pressed3A=p.byte(p.d+0x3A), Charge=p.byte(p.d+0x58),
                              Blink=p.byte(p.d+0x5B), Lock6E=p.byte(p.d+0x6E), Flags7E=p.byte(p.d+0x7E),
                              LockAA=p.byte(p.d+0xAA), Zero=p.byte(p.d+0xB6), Gate1F36=p.byte(0x1F36),
                              Gate1F45=p.byte(0x1F45), Gate1F71=p.byte(0x1F71),
                              CursorCount=p.byte(p.d+0x89), FangCount=p.byte(p.d+0xC4),
                              CursorEnergy=p.byte(0x1FBE), FangEnergy=p.byte(0x1FCA))
        elif pc == self.SITES[-1]:
            self.after = p.byte(p.d+0xAB)

    def project(self, trace, windows, clocks, other):
        if (tuple(pc for pc, _, _ in self.boundaries) != self.SITES or
                len({s for _, _, s in self.boundaries}) != 1):
            return None
        start, cursor, fang, stop = (i for _, i, _ in self.boundaries)
        if not any(a <= start and stop <= b for a, b in windows):
            return None
        if (trace[start+1], trace[cursor+1], trace[fang+1]) != (0x04AFBF, 0x04B753, 0x04B7C5):
            return None
        if (trace[cursor-1] not in (0x04AFBE, 0x04AFC5, 0x04B096) or
                trace[fang-1] != 0x04B7B5 or trace[stop-1] != 0x04B828 or
                any(pc in self.LONG_CHARGE for pc in trace[cursor:stop])):
            return None
        selector = 0x04B0A5 not in trace[start:cursor]
        work = sum(clocks[start if selector else cursor:stop])
        return dict(Entry=dict(self.entry, Delay=self.delay), DelayAfter=self.after,
                    Selector=selector, Other=other-work)


class PlayerTailTrace:
    """The caller around the pose request. Display owns the gate, JSL and transfer."""

    SITES = (0x048059, 0x048090, 0x0480A2, 0x0480BE)

    def __init__(self):
        self.boundaries = []

    def observe(self, trace, pc):
        p, d = trace.cpu, 0x09D8
        if (p.db, p.m, p.ix, p.p & 8) != (6, 8, 8, 0):
            return
        if pc == self.SITES[-1]:
            if p.d or p.s != 0x133 or p.word(p.s+1) != 0xD98E or p.byte(p.s+3):
                return
            self.after = dict(Flags11=p.byte(d+0x11), Flags7E=p.byte(d+0x7E), SavedPose=p.byte(d+0xA4),
                              SavedTable=p.byte(d+0xB3), Copy66=p.byte(d+0x66), Gate19=p.byte(d+0x19),
                              Contact2C=p.byte(d+0x2C), Held9C=p.word(d+0x9C), Pressed9E=p.word(d+0x9E))
        elif p.d != d or p.s != 0x130:
            return
        elif pc == self.SITES[0]:
            if p.word(0x1F40) or p.byte(d+0x70) or p.byte(0x0CD3) & 0x40:
                return
            action, inhibit = p.byte(d+2), p.byte(d+0x6E)
            if not inhibit and action not in (0x6E, 0x70, 0x72) and (p.word(d+0xA7) or p.word(d+0xB4)):
                return
            self.entry = dict(Action=action, Inhibit=inhibit, Index65=p.byte(d+0x65))
        elif pc == self.SITES[2]:
            # Use the post-transfer pose. The service may have cleared bit seven.
            self.saved = dict(Flags11=p.byte(d+0x11), Flags7E=p.byte(d+0x7E), FlagsA2=p.byte(d+0xA2),
                              Flags69=p.byte(d+0x69), Pose=p.byte(d+0x17), Table=p.byte(d+0x31))
        self.boundaries.append((pc, len(trace)))

    def project(self, windows, clocks, other):
        if tuple(pc for pc, _ in self.boundaries) != self.SITES:
            return None
        start, gate, save, rtl = (i for _, i in self.boundaries)
        if not any(a <= start and rtl < b for a, b in windows):
            return None
        work = sum(clocks[start:gate]) + sum(clocks[save:rtl+1])
        return dict(Entry=dict(self.entry, **self.saved), After=self.after, Other=other-work)


class SweepServiceTrace:
    """The vehicle dispatch and camera anchor, inside the sweep's JSRs."""

    EMPTY = (0xDA3B, 0xDA3E, 0xDA4D)
    IDLE = (0xDD27, 0xDD29, 0xDD2C, 0xDD4C, 0xDD4E)
    APPLY = IDLE[:3] + (0xDD2E, 0xDD31, 0xDD34, 0xDD35, 0xDD38, 0xDD3B,
                        0xDD3E, 0xDD3F, 0xDD42, 0xDD43, 0xDD46, 0xDD49) + IDLE[3:]

    def __init__(self):
        self.calls = []

    def observe(self, trace, pc):
        p = trace.cpu
        if not trace:
            return
        if pc == 0xDA3B and trace[-1] == 0xD980:
            state = p.byte(0x0CC8)
            if state == 0 and p.p & 0x20:
                self.calls.append((len(trace), self.EMPTY, 0xD983, "Vehicle", state))
        elif pc == 0xDD27 and trace[-1] == 0xDA10:
            page = p.word(0x1F42)
            if page > 0x1FEA:
                return
            entry = dict(Owner=page)
            if page:
                entry.update(CameraX=p.word(0x1E5D), CameraY=p.word(0x1E60), X=p.word(page+5),
                             Y=p.word(page+8), ReferenceX=p.word(page+18), ReferenceY=p.word(page+20))
            self.calls.append((len(trace), self.APPLY if page else self.IDLE, 0xDA13, "Anchor", entry))
        elif pc == 0xDA13 and self.calls:
            start, path, _, name, entry = self.calls[-1]
            if name == "Anchor" and entry["Owner"] and len(trace) == start + len(path):
                entry.update(After=p.word(0x1F42), ScrollX=p.word(0x1E9D), ScrollY=p.word(0x1EA0))

    def project(self, trace, windows, clocks, other):
        result = {}
        for start, path, back, name, entry in self.calls:
            stop = start + len(path)
            if (stop >= len(trace) or trace[stop] != back or tuple(trace[start:stop]) != path
                    or not any(a <= start and stop <= b for a, b in windows)):
                continue
            if name in result:
                return None
            if name == "Anchor" and entry["Owner"] and "After" not in entry:
                continue
            result[name] = entry
            other -= sum(clocks[start:stop])
        return dict(result, Other=other) if result else None


class CameraTrace(PlayerTrace):
    """Separate ordinary camera work from the remaining actor prefix."""

    def __init__(self, cpu):
        super().__init__(cpu)
        self.camera = None
        self.controls = None
        self.display = DisplayTrace()
        self.motion = MotionTrace()
        self.visibility = WindowTrace()
        self.fragments = FragmentTrace()
        self.armor = ArmorTrace()
        self.charge = ChargeTrace()
        self.frost = FrostTrace()
        self.air = None
        self.locks = CameraLockTrace()
        self.catfish = CatfishActorTrace()
        self.crabs = CrablasterTrace()
        self.breaks = CrablasterBreakTrace()
        self.fragment_starts = FragmentStartTrace()
        self.environment = EnvironmentTrace()
        self.rotor = RotorTrace()
        self.health_item = HealthItemTrace()
        self.commander = EarthCommanderTrace()
        self.sweep_services = SweepServiceTrace()
        self.prepass = PlayerPrepassTrace()
        self.shoulders = PlayerShoulderTrace()
        self.tail = PlayerTailTrace()
        self.action = PlayerActionTrace()
        self.arcs = EarthArcTrace()
        self.dust = DashDustTrace()
        self.sparks = MovementSparkTrace()
        self.markers = CameraMarkerTrace()
        self.wrappers = WrapperTrace()
        self.collisions = CollisionTrace()
        self.terrain = []
        self.contacts = []
        self.contact = None

    def append(self, address):
        p = self.cpu
        if address in PlayerPrepassTrace.WATCH:
            self.prepass.observe(self, address)
        if address in PlayerShoulderTrace.SITES:
            self.shoulders.observe(self, address)
        if address in PlayerTailTrace.SITES:
            self.tail.observe(self, address)
        if address in PlayerActionTrace.SITES or address in (0x04B42F, 0x04B497):
            self.action.observe(self, address)
        if address in (EarthArcTrace.ENTRY, EarthArcTrace.RTL):
            self.arcs.observe(p, len(self), address)
        if address == DashDustTrace.ENTRY or self.dust.active:
            self.dust.observe(p, len(self), address, WindowTrace.returns)
        if address == MovementSparkTrace.ENTRY or self.sparks.active:
            self.sparks.observe(p, len(self), address, WindowTrace.returns)
        if address in CameraMarkerTrace.ENTRY or address in CameraMarkerTrace.RETURNS:
            self.markers.observe(p, len(self), address)
        if address in (0xDA3B, 0xDD27, 0xDA13):
            self.sweep_services.observe(self, address)
        if address == EarthCommanderTrace.ENTRY or self.commander.active:
            self.commander.observe(p, len(self), address, self[-1] if self else None)
        if address == HealthItemTrace.ENTRY or self.health_item.active:
            self.health_item.observe(p, len(self), address, self[-1] if self else None)
        if address in RotorTrace.BODIES or self.rotor.active:
            self.rotor.observe(p, len(self), address)
        if address in EnvironmentTrace.BODIES or self.environment.active:
            self.environment.observe(p, len(self), address)
        if address == 0x01A672 or self.frost.active:
            self.frost.observe(self, address)
        if address == 0x048241:
            self.air = air.enter(p)
        elif address == 0x048244 and self.air:
            self.air["NextTimer"] = p.byte(p.d+0x4E)
        if address in (self.locks.ENTRY, self.locks.RETURN):
            self.locks.observe(p, len(self), address)
        if address in self.catfish.RETURNS or self.catfish.active:
            self.catfish.observe(p, len(self), address)
        if address == self.crabs.ENTRY or self.crabs.active:
            self.crabs.observe(self, address)
        if address == self.breaks.ENTRY or self.breaks.active:
            self.breaks.observe(self, address)
        if address in FragmentStartTrace.BODIES or self.fragment_starts.active:
            self.fragment_starts.observe(self, address)
        if address == 0x0184C1 or self.charge.active:
            self.charge.observe(p, len(self), address)
        if address == 0x01836B or self.armor.active:
            self.armor.observe(p, len(self), address)
        if address == 0x9987 and not self:
            self.controls = dict(Entry=dict(Pad=p.word(0xA8), Gate=p.byte(0x1F24)),
                                 Bindings=b64encode(memory(p, 0xFFC0, 6)).decode("ascii"),
                                 Before=main_input(p))
        elif address == 0xD957 and self.controls:
            self.controls["After"] = main_input(p)
        if address in (0x02FD23, 0x02FD2B, 0x02FDC6, 0x02FDCA, 0x02FDD5, 0x02FDD9, 0x02FDDD):
            self.fragments.observe(p, len(self), address)
        elif address in WrapperTrace.CALLS:
            self.wrappers.observe(p, len(self), address)
        elif address in (0x04CB74, 0x04CC5C, 0x04CC63, 0x04CC6B, 0x04CD64, 0x04CBC3, 0x04CBB0):
            self.collisions.observe(p, len(self), address)
        elif 0x02D58A <= address <= 0x02D6F7:
            self.visibility.observe(p, len(self), address)
        elif 0x02D6F8 <= address <= 0x02D831:
            self.motion.observe(p, len(self), address)
        if address in (0x04AF13, 0x04B94A, 0x04BCA2, 0x04BC95, 0x04AF23, 0x01802B,
                       0x04AF66, 0x04B9B1, 0x04BC94, 0x04BD4E, 0x048090, 0x04809E,
                       0x0480A2, 0x01A7BF, 0x01A7DE, 0x02FDE1, 0x02FDEE, 0x02FDF2):
            self.display.observe(p, len(self), address)
        if address == 0xDFC6:
            require(self.camera is None and not p.byte(0x1F2B), "Repeated or gated primary camera")
            self.camera = dict(X=p.word(0x9DD), Y=p.word(0x9E0), PreviousX=p.word(0x9FA),
                               PreviousY=p.word(0x9FC), Health=p.byte(0x9FF),
                               Planes=b64encode(memory(p, 0x1E58, 128)).decode("ascii"))
        elif address == 0xE0F2:
            require(self.camera is not None, "Secondary camera without ordinary primary")
            self.camera.update(NextX=p.word(0x9DD),
                               Expected=b64encode(memory(p, 0x1E58, 128)).decode("ascii"))
        elif address == 0x04C0F7 and self.contacts is not None:
            # Save the actor at call entry. Neither the generated
            # offsets nor the resulting contact mask are inputs.
            if self.contact or p.db != 6 or p.d > 0x1FD0:
                self.contacts = None
            else:
                actor = b64encode(memory(p, p.d, 48)).decode("ascii")
                self.contact = len(self), dict(Page=p.d, Actor=actor, Control=p.byte(0x1F2E))
        elif address == 0x04C116 and self.contact and self.contacts is not None:
            start, call = self.contact
            require(call["Page"] == p.d, "Terrain dispatcher did not restore D")
            call.update(X=p.word(p.d+5), Y=p.word(p.d+8), Flags=p.byte(p.d+0x2B))
            self.contacts.append((start, len(self)+1, call))
            self.contact = None
        elif address in (0x04BE53, 0x04BE62) and self.terrain is not None:
            direct = address == 0x04BE53
            actor = p.d if direct else p.x
            # The indexed entry expects an aligned scratch page at zero.
            if (not direct and p.d) or actor > 0x1FD5:
                self.terrain = None
            else:
                dx, dy = unpack_from("bb", memory(p, actor + 0x29, 2))
                self.terrain.append((len(self), direct, dx, dy))
        super().append(address)

    def sweep(self, clocks):
        """Split out the ordinary $D957 walker without guessing actor costs."""
        # $1F35 is read twice. Setting it after the first check can
        # admit both weapon and $0B48 walks a second time. Capture the
        # actual activity masks again after the intervening actors.
        early = self.count(0xD9A1), self.count(0xD9AE)
        late = self.count(0xD9E7), self.count(0xD9F4)
        twice = early == late == (1, 1)
        if not twice and (early, late) not in (((1, 1), (0, 0)), ((0, 0), (1, 1))):
            return None
        calls = (0xD980, 0xD98B, 0xDA01, 0xDA10)
        ordinary = (0xD957, 0xD962, 0xD9BB, 0xD9C8, 0xD9D5,
                    0xD9F7, 0xDA0D, 0xDA13, 0xDA20, 0xDA2D, 0xDA30, 0xDA3A)
        if any(self.count(pc) != 1 for pc in ordinary + calls):
            return None
        head, end = self.index(0xD957), self.index(0xDA3A)
        # A stop flag can also be set on the final record.
        gates = (0xDBB1, 0xDC6B, 0xDAB2, 0xDCD2)
        if any(self[i] in gates and self[i+1] != self[i] + 2 for i in range(head, end)):
            return None

        # Read visits in dispatch order. An earlier record can allocate
        # or remove a later one, so an initial or final slot count fails.
        masks, repeated = [], []
        jobs = [self.index(pc) for pc in calls]
        for branch, count, call in ((0xDBA9, 9, 0xDBAB), (0xDC10, 12, 0xDC12),
                                    (0xDC63, 8, 0xDC65), (0xDAAA, 16, 0xDAAC),
                                    (0xDCCA, 15, 0xDCCC), (0xDB11, 40, 0xDB1B),
                                    (0xDB67, 16, 0xDB6D), (0xDA89, 3, 0xDA8F)):
            tests = [i for i in range(head, end) if self[i] == branch]
            size = 2 * count if twice and len(masks) < 2 else count
            if len(tests) != size:
                return None
            mask = sum(1 << j for j, i in enumerate(tests) if self[i+1] == branch + 2)
            entries = [i for i in range(head, end) if self[i] == call]
            if mask.bit_count() != len(entries):
                return None
            masks.append(mask & ((1 << count) - 1))
            if size > count:
                repeated.append(mask >> count)
            jobs.extend(entries)

        # Count only the calls' contents. $DFC6 and $E0C6 have their own
        # model. The input pass before $D957 is independent of each pool.
        windows = [(0, head), (end + 1, len(self))]
        for i in jobs:
            after = self[i] + len(self.operations[i][0].raw)
            windows.append((i+1, self.index(after, i+1, end)))
        result = self.services(clocks, windows, masks)
        if repeated:
            result["Repeated"] = repeated
        return result

    def services(self, clocks, windows, masks):
        """Keep dispatch measured on a stopped walk while projecting complete nested services."""
        measured = sum(sum(clocks[a:b]) for a, b in windows)
        result = dict(Visits=masks, Measured=measured)
        if self.terrain:
            queries, remainder = [], measured
            for i, direct, dx, dy in self.terrain:
                stop = self.index(0x04BEBF, i+1) + 1
                if not any(a <= i and stop <= b for a, b in windows):
                    return result
                remainder -= sum(clocks[i:stop])
                queries.append(dict(Direct=direct, WideIndex=self.operations[i][0].x == 16,
                                    OffsetX=dx, OffsetY=dy))
            terrain = result["Terrain"] = dict(Queries=queries, Other=remainder)
            if self.contacts and not self.contact:
                # A direct lookup stays independent. Each indexed read
                # must belong to one of the ordinary contact calls.
                if any(not any(a <= i and stop <= b for a, b in windows)
                       for i, stop, _ in self.contacts):
                    return result
                if any(direct == any(a <= i < b for a, b, _ in self.contacts)
                       for i, direct, _, _ in self.terrain):
                    return result
                residual = measured - sum(sum(clocks[a:b]) for a, b, _ in self.contacts)
                for i, direct, _, _ in self.terrain:
                    if direct:
                        residual -= sum(clocks[i:self.index(0x04BEBF, i+1)+1])
                terrain.update(Contacts=[call for _, _, call in self.contacts], Residual=residual)
        terrain = result.get("Terrain", {})
        residual = terrain.get("Residual", terrain.get("Other", measured))
        display = self.display.project(windows, clocks, residual)
        if display:
            result["Display"] = display
            residual = display["Other"]
        motion = self.motion.project(windows, clocks, residual)
        if motion:
            result["Motion"] = motion
            residual = motion["Other"]
        visibility = self.visibility.project(self.cpu, windows, clocks, residual)
        if visibility:
            result["Visibility"] = visibility
            residual = visibility["Other"]
        collisions = self.collisions.project(windows, clocks, residual)
        if collisions:
            result["Collisions"] = collisions
            residual = collisions["Other"]
        wrappers = self.wrappers.project(self, windows, clocks, residual) if masks else None
        if wrappers:
            result["Wrappers"] = wrappers
            residual = wrappers["Other"]
        fragments = self.fragments.project(windows, clocks, residual)
        if fragments:
            result["Fragments"] = fragments
            residual = fragments["Other"]
        if self.controls and "After" in self.controls:
            # A synthetic entry directly at $D957 has no input pass.
            stop = self.index(0xD957)
            prefix = self[:stop]
            mapped = not self.controls["Entry"]["Gate"]
            if prefix.count(0xE49E) == int(mapped) and prefix.count(0x04BE35) == 1:
                residual -= sum(clocks[:stop])
                result["Input"] = dict(self.controls, Other=residual)
        armor = self.armor.project(wrappers, clocks, residual)
        if armor:
            result["Armor"] = armor
            residual = armor["Other"]
        particles = self.charge.project(self, result, clocks, residual)
        if particles:
            result["Particles"] = particles
            residual = particles["Other"]
        shields = self.frost.project(self, result, clocks, residual)
        if shields:
            result["Shields"] = shields
            residual = shields["Other"]
        environment = self.environment.project(self, result, clocks, residual)
        if environment:
            result["Environment"] = environment
            residual = environment["Other"]
        post = self.player_post(result, clocks, residual)
        if post:
            result["PlayerPost"] = post
            residual = post["Other"]
        parts = self.rotor.project(self, result, clocks, residual)
        if parts:
            result["Rotor"] = parts
            residual = parts["Other"]
        items = self.health_item.project(self, result, clocks, residual)
        if items:
            result["HealthItems"] = items
            residual = items["Other"]
        commanders = self.commander.project(self, result, clocks, residual)
        if commanders:
            result["Commanders"] = commanders
            residual = commanders["Other"]
        services = self.sweep_services.project(self, windows, clocks, residual)
        if services:
            result["Services"] = services
            residual = services["Other"]
        if terrain.get("Queries"):
            prepass = self.prepass.project(self, windows, clocks, residual)
            if prepass:
                result["Prepass"] = prepass
                residual = prepass["Other"]
        shoulders = self.shoulders.project(self, windows, clocks, residual)
        if shoulders:
            result["Shoulders"] = shoulders
            residual = shoulders["Other"]
        tail = self.tail.project(windows, clocks, residual)
        if tail:
            result["Tail"] = tail
            residual = tail["Other"]
        action = self.action.project(self, windows, clocks, residual)
        if action:
            result["Action"] = action
            residual = action["Other"]
        arcs = self.arcs.project(self, windows, result, clocks, residual)
        if arcs:
            result["Arcs"] = arcs
            residual = arcs["Other"]
        dust = self.dust.project(self, windows, result, clocks, residual)
        if dust:
            result["Dust"] = dust
            residual = dust["Other"]
        sparks = self.sparks.project(self, windows, result, clocks, residual)
        if sparks:
            result["Sparks"] = sparks
            residual = sparks["Other"]
        if markers := self.markers.project(self, windows, result, clocks, residual):
            result["Markers"] = markers
            residual = markers["Other"]
        if idle := self.action.project_idle(self, result, clocks, residual):
            result["Idle"] = idle
            residual = idle["Other"]
        if not masks:
            dispatch = recovery(self, clocks, residual)
            if dispatch:
                result["Recovery"] = dispatch
                residual = dispatch["Other"]
        if taps := project_taps(self, result, clocks, residual):
            result["Taps"] = taps
            residual = taps["Other"]
        if warm := windup.project(self, result, clocks, residual):
            result["Windups"] = warm
            residual = warm["Other"]
        if crabs := self.crabs.project(self, result, clocks, residual):
            result["Crabs"] = crabs
            residual = crabs["Other"]
        if starts := self.fragment_starts.project(result, clocks, residual):
            result["FragmentStarts"] = starts
            residual = starts["Other"]
        if breaks := self.breaks.project(result, clocks, residual):
            result["CrabBreaks"] = breaks
            residual = breaks["Other"]
        if actors := self.catfish.project(self, windows, result, clocks, residual):
            result["Catfish"] = actors
            residual = actors["Other"]
        if locks := self.locks.project(self, windows, result, clocks, residual):
            result["CameraLocks"] = locks
            residual = locks["Other"]
        if action := air.project(self, result, clocks, residual):
            result["Air"] = action
        return result

    def player_post(self, result, clocks, other):
        """$04:B58A body only. A contact link proves +64 admitted terrain."""
        if (not self.camera or "Contacts" not in result.get("Terrain", {}) or
                self.count(0x04B58A) != 1 or self.count(0xDA05) != 1):
            return None
        start, stop = self.index(0x04B58A), self.index(0xDA05)
        if start == 0 or self[start-1] != 0xDA01 or stop <= start:
            return None
        matches = [(i, a, b) for i, (a, b, item) in enumerate(self.contacts)
                   if start <= a and b <= stop and item["Page"] == 0x09D8]
        if len(matches) != 1:
            return None
        index, a, b = matches[0]
        return dict(Contact=index, Other=other - sum(clocks[start:stop]) + sum(clocks[a:b]))

    def actor_windows(self):
        require(self.camera is not None and "Expected" in self.camera, "Missing camera visits")
        first, end, second, finish = [self.index(pc) for pc in (0xDFC6, 0xDFFD, 0xE0C6, 0xE0F2)]
        require(first < end < second < finish, "Unexpected camera dispatch order")
        # Retain the three caller JSRs and $DD27 between the planes.
        return [(0, first), (end+1, second), (finish+1, len(self))]

    def project_actors(self, clocks):
        if self.camera is None:
            # $1F2B suppresses both camera services during recovery.
            require(self.count(0xD957) == self.count(0xDA3A) == 1 and 0xDA0D not in self and 0xDA13 not in self,
                    "Incomplete X3 camera dispatch")
            return dict(Restricted=self.services(clocks, [(0, len(self))], []))
        windows = self.actor_windows()
        other = sum(sum(clocks[a:b]) for a, b in windows)
        sweep = self.sweep(clocks) or self.services(clocks, windows, [])
        return dict(CameraVisit=dict(self.camera, Other=other, Sweep=sweep))


def prefix(p, first, second, *, project_camera=False):
    require(p.s == 0x13D and p.d == 0 and p.db == 6 and p.p & 0x34 == 0x34 and
            p.word(0x30) == 3 and p.byte(0x9CE) == 255 and not p.calls, "Expected the active main task")
    p.entries.clear()
    p.trace = CameraTrace(p) if project_camera else PlayerTrace(p)
    p.run(0x9987, stop=(0x9C54,), limit=45000)
    costs = (cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc]))
    extra = {}
    if project_camera:
        costs = list(costs)
        extra = p.trace.project_actors(costs)
    clocks = sum(costs)
    require(p.pc == 0x9C54 and p.s == 0x13B and p.word(0x13C) == 0x998B and
            not any((a & 0xFFFF) == 0x420B for a, _ in p.writes), "Unsupported main task work")
    p.trace = []
    linked = bytes(p.byte(0x7EFA02 + 5 * i) for i in range(151))
    return dict(Front=clocks, Memory=b64encode(memory(p, 0, 8192)).decode("ascii"),
                Links=b64encode(linked).decode("ascii"), First=first, Second=second, **extra)


def visits(folder, ref, events, beam, image, pad):
    samples = review_samples(ref)
    if ref["movie"] == "Frost Shield.bk2":
        samples = sorted(samples + [722, 732, 735])
    starts = [e for e in events if e.pc == 0x9987]
    with (folder / "tasks.bin").open("rb") as stream:
        for n, start, vector, _ in collect(events, samples):
            index = starts.index(start)
            stream.seek(index * RAM)
            p = setup(image, stream.read(RAM))
            p.s, p.p, p.a, p.x, p.y, p.d, p.db = start.sp, start.p, start.a, start.x, start.y, start.d, start.b
            require((p.byte(0x9CB), p.byte(0x9CC), p.byte(0x9CF)) == (start.task, start.logic, start.nmi),
                    "Unexpected task snapshot")
            state = prefix(p, pad[n+1], pad[n+2], project_camera=True)
            following = starts[index+1]
            require(following.frame == n + 1 + bool(vector.post), "Incomplete return interval")
            joy = unpack_from("<HHH", stream.read(RAM), 0xA8)
            active = events[events.index(start):events.index(following)]
            camera, = [r for r in active if r.pc == 0x9C54]
            counts = [sum(r.pc == pc for r in active) for pc in (0x7E26B6, 0x7E26D8, 0x7E26E5)]
            final = next(r for r in reversed(active) if r.pc == 0x7E26E5)
            require(counts[0] == 1 and min(counts) > 0, "Unexpected CX4 call")
            yield dict(Sample=n, **entry(start, beam[n]), **state, Camera=camera.tick,
                       Pages=counts[1], Reads=counts[2], Poll=final.tick, Pc=vector.stackPC,
                       Stack=vector.sp + 4, Held=bool(vector.post), Vector=vector.tick, Next=following.tick, Joy=joy)


def suspended_emitter(vector, memory):
    """A stale inner return does not identify the current list or fixed-slot record."""
    pc, sp = vector.stackPC, vector.sp + 4
    if not 0x038F70 <= pc < 0x038FE2:
        return None
    require(sp in (0x12F, 0x131), "Unexpected sprite emitter stack depth")
    saved_x, inner, outer = unpack_from("<HHH", memory, 0x130)
    # PHX at $8FA4 protects the live slot while TAX at $8FB0 selects
    # a sprite directory entry. Before TAX or after PLX the register
    # itself is authoritative, including an interrupt just after PHX.
    if 0x038FB1 <= pc <= 0x038FBD:
        require(sp == 0x12F, "Missing saved slot pointer during the directory lookup")
        slot = saved_x
    else:
        slot = vector.x
    require(0x09D8 <= slot < 0x1D18, "Missing live sprite slot")
    return dict(Slot=slot, Event=memory[slot+10], EmitReturn=inner, CallerReturn=outer)


def handlers(folder, ref, events, beam):
    """Independent handler checks. Keep the task inputs separate from the expected results."""
    with (folder / "scene-memory.bin").open("rb") as ram:
        for n, _, vector, resume in collect(events, review_samples(ref)):
            if not vector.post:
                continue
            probes = [e for e in events if e.pc == 0x7E25DC and vector.tick < e.tick < resume.tick]
            require(probes and all(e.frame == vector.frame for e in probes), "Missing controller poll")
            ram.seek(n * 8192)
            memory = ram.read(8192)
            require(len(memory) == 8192, "Missing pre-vector memory")
            yield dict(Sample=n, **entry(vector, beam[vector.frame]), Retries=len(probes)-1,
                       Rti=resume.tick, Emitter=suspended_emitter(vector, memory))


def post(p, pad, pc):
    p.put(0x4218, pad, 2)
    p.put(0x2142, p.byte(0x7EFFFE))
    p.interrupt(pc)


class BeforeVector:
    """Disambiguate repeated visits to the same instruction in the sprite lists."""

    def __init__(self, cpu, edge):
        self.cpu, self.edge = cpu, edge
        # Both STA dp instructions are 16-bit in this part of the emitter.
        # The second overlaps the bank byte with the following byte.
        self.address = {(0x038FB5, 0x038FB7): 0x1C, (0x038FBB, 0x038FBD): 0x1E}.get(
            (edge.previous, edge.stackPC))
        self.prior = None

    def __contains__(self, pc):
        p, e = self.cpu, self.edge
        if self.address is not None:
            if pc == e.previous:
                require(p.d == 0 and not p.p & 0x20, "Unexpected pointer store mode")
                self.prior = memory(p, self.address, 2)
            elif pc != e.stackPC:
                self.prior = None
        return pc == e.stackPC and (p.s, p.x, p.y, p.a, p.d, p.db, p.p) == (
            e.sp + 4, e.x, e.y, e.a, e.d, e.b, e.stackP)


    def pending_write(self):
        """Validate the completed write and retain the pre-store bytes for the video sample."""
        if self.address is None:
            return None
        require(self.prior is not None and
                memory(self.cpu, self.address, 2) == self.edge.a.to_bytes(2, "little"),
                "Unexpected pointer store at the interrupted instruction")
        return self.address, self.prior


def changes(p, stream, pending=None):
    expected, actual = stream.read(8192), memory(p, 0, 8192)
    require(len(expected) == 8192, "Missing low WRAM sample")
    if pending is not None:
        # Reconstruct the earlier sample from the CPU's own memory.
        # Neither the live CPU nor any byte of the reference is changed.
        start, prior = pending
        actual = actual[:start] + prior + actual[start+len(prior):]
    return {i for i in range(8192) if not 0x100 <= i < 0x300 and expected[i] != actual[i]}


def continuation(p, stream, events, pad, cameras, *, complete=False, terminal=None, project_actors=False):
    """Resume the positive control from the first interrupted CPU pass.

    Observed vectors position the CPU for *later* actor inputs only. The
    managed clock has no vector input and must predict every admission,
    including the last STZ. No later memory sample is imported.
    """
    vectors = {e.frame - 1: e for e in events if e.pc == 0x1FF3}
    options = {"project_camera": True} if project_actors else {}
    n = 733
    stream.seek(n * 8192)
    while True:
        edge = vectors.get(n)
        pending = None
        if edge and edge.post:
            stop = BeforeVector(p, edge)
            p.run(0x9C54, stop=stop, limit=45000)
            require(not changes(p, stream, stop.pending_write()), f"Unexpected interrupted state at {n}")
            post(p, pad[n+1], edge.stackPC)
            p.run(edge.stackPC, stop=(0x8103,), limit=45000)
            n += 1
        else:
            if edge and (edge.previous, edge.stackPC) == (0x812E, 0x8131):
                # STZ $09CE starts before the vector and finishes after sampling.
                p.run(0x9C54, stop=(0x812E,), limit=45000)
                pending = 0x09CE, memory(p, 0x09CE, 1)
                p.run(0x812E, stop=(0x8103,), limit=45000)
                require(pending[1] == bytes([255]) and not p.byte(0x09CE), "Unexpected STZ at display entry")
            else:
                p.run(0x9C54, stop=(0x8103,), limit=45000)
        require(not changes(p, stream, pending), f"Unexpected resumed state at {n}")
        if not complete and n == 828:
            break
        n += 1
        post(p, pad[n], 0x8103)
        p.run(0x8103, stop=(0x9987,), limit=65000)
        if n == len(pad) - 1:
            # The recording ends before the next controller sample.
            # Export only work through the last acknowledgement.
            row = prefix(p, None, None, **options)
            del row["First"], row["Second"]
            require(terminal is not None and not terminal, "Unexpected terminal task")
            terminal.append(dict(Sample=n, **row, Camera=cameras.get(n, 0)))
            p.run(0x9C54, stop=(0x8103,), limit=45000)
            require(not changes(p, stream), f"Unexpected terminal state at {n}")
            require(not stream.read(1), "Extra terminal WRAM samples")
            break
        second = pad[n+2] if n+2 < len(pad) else None
        yield dict(Sample=n, **prefix(p, pad[n+1], second, **options), Camera=cameras.get(n, 0))


def suspended_pause(folder, image):
    p = setup(image, (folder / "initial.bin").read_bytes())
    require(p.word(0x30) == 0x302 and p.word(0x34) == 0x12B and not p.byte(0x9CE) and
            [p.word(i) for i in (0x12F, 0x135, 0x137, 0x13C)] == [0xCCDE, 0xCB2A, 0xC5DA, 0x998B],
            "Expected a suspended pause close")
    p.calls = [("RTS", s) for s in (0x13B, 0x136, 0x134, 0x12E)]
    p.s, p.x, p.y, p.a, p.p = 0x2FF, 0xFF, 6, 0x100, 0x36
    return p


def continuous(folder, events, beam, image, pad, *, complete=False, terminal=None, project_actors=False):
    """Use only the startup state and pad log up to the first missed post.

    At startup the pause-close handler is suspended. Resume via the actual
    scheduler with its four short-call frames, including the menu dispatch.
    One ordinary post per input should first disagree at the command boundary.
    """
    p = suspended_pause(folder, image)
    starts = {r.frame: r for r in events if r.pc == 0x9987}
    cameras = {r.frame: r.tick for r in events if r.pc == 0x9C54}
    with (folder / "scene-memory.bin").open("rb") as stream:
        for n in range(735):
            if n:
                # Ready communication port and a single normal display grant.
                post(p, pad[n], 0x8103)
                p.run(0x8103, stop=(0x9987, 0x80FB), limit=60000)
                if p.pc == 0x80FB:
                    p.run(0x80FB, stop=(0x8103,))
                elif n < 13:
                    p.run(0x9987, stop=(0x8103,), limit=64000)
                else:
                    state = prefix(p, pad[n+1], pad[n+2], project_camera=project_actors)
                    if n <= 733:
                        # The isolated control starts here. The saved-state test checks the phase.
                        initial = entry(starts[n], beam[n]) if n == 13 else {}
                        yield dict(Sample=n, **initial, **state, Camera=cameras.get(n, 0))
                    if n == 733:
                        interrupted = fork_ready_task(p)
                    p.run(0x9C54, stop=(0x8103,), limit=50000)
            expected = stream.read(8192)
            actual = memory(p, 0, 8192)
            # The interrupted idle-loop PC and saved flags can vary with
            # physical phase. Exclude the entire task and scheduler stack.
            if n < 733:
                require(actual[:0x100] == expected[:0x100] and actual[0x300:] == expected[0x300:],
                        f"Earlier disagreement at display {n}")
            elif n == 733:
                changes = {i for i in range(8192) if not 0x100 <= i < 0x300 and expected[i] != actual[i]}
                require(changes == {0x30, 0x31, 0xE4, 0xE9, 0xEA, 0xEB, 0xEC, 0x9CE},
                        "Unexpected first task boundary")
            else:
                x = slice(0x111C, 0x111F)
                require(int.from_bytes(expected[x], "little") == 492592 and
                        int.from_bytes(actual[x], "little") == 493632 and
                        actual[0x9DC:0x9DF] != expected[0x9DC:0x9DF], "Missing extra update")
        yield from continuation(interrupted, stream, events, pad, cameras, complete=complete,
                                terminal=terminal, project_actors=project_actors)


def export(folder, ref, events, beam, target, *, complete_frost=False):
    """Write test inputs only to a fresh directory outside version control."""
    output = private(target) / folder.name
    output.mkdir(mode=0o700, parents=True)
    image = (folder / "source.sfc").read_bytes()
    pad = joy1(folder, ref)

    def write(name, rows, *, through=None):
        with (output / name).open("x", encoding="ascii") as stream:
            for row in rows:
                stream.write(json.dumps(row, separators=(",", ":")) + "\n")
                if row["Sample"] == through:
                    break

    write("visits.jsonl", visits(folder, ref, events, beam, image, pad))
    write("handlers.jsonl", handlers(folder, ref, events, beam))
    if ref["movie"] == "Frost Shield.bk2":
        from x3_pause_work import pending_pause
        write("pause.jsonl", pending_pause(suspended_pause(folder, image), pad, post))
        terminal = []
        rows = continuous(folder, events, beam, image, pad, complete=complete_frost,
                          terminal=terminal, project_actors=complete_frost)
        write("continuous.jsonl", rows, through=828 if complete_frost else None)
        if complete_frost:
            write("continuation.jsonl", rows)
            require(len(terminal) == 1, "Missing terminal acknowledgement")
            write("terminal.jsonl", terminal)
