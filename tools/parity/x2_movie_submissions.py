"""P01. Check unresolved X2 same-layer pairs against both private CPU observations."""
import argparse
import csv
import json
from io import BytesIO
from pathlib import Path

import compare_movie_scene as scene
import linux_x2_neons_display as display
from movie_scene_actors_x2 import PURPLE
from movie_scene_strike_chain_x2 import WEAPONS
from verified_movies import require


class CommandPairs:
    """Compare CPU submissions. Keep held evidence separate from new commands."""

    def __init__(self):
        self.commands = {}
        self.launches = set()
        self.retained = set()
        self.differences = []
        self.counts = dict(confirmedNativeOrder=0, additionalEqual=0, additionalDifferent=0,
                           stillUnavailable=0, strikeLaunchPairs=0, pendingCommandPairs=0)

    def command(self, frame, addresses):
        require(frame not in self.commands, f"Multiple commands for input {frame}")
        positions = self.commands[frame] = {}
        for index, address in enumerate(addresses):
            positions.setdefault(address, []).append(index)

    @staticmethod
    def strike_launch(address, before, queue, after):
        # $CF00 visits the new tip twice. $D42A reads the final image
        # from one slot on both calls. Require both active list entries.
        if address not in WEAPONS or before[address] != 0:
            return False
        row = queue[address:address + 64]
        if (row != after[address:address + 64] or row[:2] != bytes((1, 2)) or
                not row[14] & 128 or row[22] != 0x47 or (row[10], row[18]) not in ((12, 0), (21, 2))):
            return False
        index = 1 + row[18] // 2
        count = queue[0xE8 + index]
        start = 0x700 + 64 * index
        return count <= 32 and sum((queue[i] | queue[i + 1] << 8) == address
                                   for i in range(start, start + 2 * count, 2)) == 2

    def corroborate(self, stream, memory, holds):
        # presentation() has validated this stream in the same order as
        # the commands. Never read past a counter into stale WRAM.
        for index, (frame, positions) in enumerate(self.commands.items()):
            doubled = [slot for slot, visits in positions.items() if len(visits) == 2]
            if not doubled and frame + 1 not in holds:
                continue
            stream.seek(index * 8192)
            queue = stream.read(8192)
            require(len(queue) == 8192, "Missing command snapshot")
            end = frame * 8192
            before, after = memory[end - 8192:end], memory[end:end + 8192]
            for slot in doubled:
                if self.strike_launch(slot, before, queue, after):
                    self.launches.add((frame, slot))
            if frame + 1 in holds and frame + 1 not in self.commands:
                # A blocked post can complete an upload request without a
                # player dispatch. Require the same logic, player, actor
                # pools and camera from submission through the held input.
                held = memory[end + 8192:end + 16384]
                if (len(held) == 8192 and queue[0x9CC] == after[0x9CC] == held[0x9CC] and
                        queue[0x9D8:0x1D18] == after[0x9D8:0x1D18] == held[0x9D8:0x1D18] and
                        queue[0x1E5D:0x1E62] == after[0x1E5D:0x1E62] == held[0x1E5D:0x1E62] and
                        all(0x9D8 <= slot < 0x1D18 for slot in positions)):
                    self.retained.add(frame + 1)

    def observe(self, frame, address, peer, native, managed):
        source = frame - 1 if frame in self.retained else frame
        positions = self.commands.get(source, {})
        a, b = positions.get(address, []), positions.get(peer, [])
        observed = None
        if (a and b and (len(a) == 1 or (source, address) in self.launches) and
                (len(b) == 1 or (source, peer) in self.launches)):
            # Every occurrence must be on the same side of the peer.
            if a[-1] < b[0] or b[-1] < a[0]:
                observed = int(a[-1] < b[0])
        if native is not None and observed is not None:
            require(native == observed, f"List and CPU disagree at {frame} for {address:04X}/{peer:04X}")
            self.counts["confirmedNativeOrder"] += 1
        expected = native if native is not None else observed
        if expected is not None and managed is not None and expected != managed:
            self.differences.append((frame, address, peer, native is None))
        if native is not None and managed is not None:
            return
        if observed is not None and managed is not None:
            self.counts["strikeLaunchPairs"] += int(len(a) > 1 or len(b) > 1)
            self.counts["pendingCommandPairs"] += int(source != frame)
        if observed is None or managed is None:
            self.counts["stillUnavailable"] += 1
        elif observed == managed:
            self.counts["additionalEqual"] += 1
        else:
            self.counts["additionalDifferent"] += 1
            self.counts.setdefault("firstDifference", dict(frame=frame, address=address, peer=peer,
                                                          native=observed, managed=managed))

    def report(self, original):
        require(sum(self.counts[key] for key in ("additionalEqual", "additionalDifferent", "stillUnavailable"))
                == original["unavailable"], "Incomplete same-layer pair coverage")
        return dict(self.counts)


class Dispatch:
    """Compare successive logic bytes, retaining each command on its own display."""

    def __init__(self, native, players, interrupts, holds=()):
        self.native, self.players, self.interrupts = native, players, interrupts
        self.holds = holds
        self.managed = []
        self.satellites = {}

    @staticmethod
    def pending_upload(source, wait, following):
        # The previous command reached the end of the Cx4 task without
        # acknowledging it. NMI interrupted the slot loop, then the loop
        # acknowledged and the next post reached the OAM upload.
        def sites(rows):
            return [row["pc"] for row in rows]

        nmi = [0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042]
        return (sites(source[-5:]) == [0xD36D, 0x7E2680, 0x7E26B4, 0x7E26C0, 0xD2AA] and
                sites(wait[:4]) == nmi and wait[0]["stackPC"] == 0x817E and
                len(wait) >= 6 and all(row["pc"] == 0x817E for row in wait[4:-1]) and
                wait[-1]["pc"] == 0x812B and all(row["post"] == 255 for row in wait) and
                sites(following[:5]) == nmi + [0x8105] and following[0]["stackPC"] == 0x8103 and
                following[0]["post"] == 0 and source[-1]["post"] == 255 and
                all(row["logic"] == source[-1]["logic"] for row in wait + following[:5]))

    @classmethod
    def read(cls, normal, series, memory, tasks):
        # presentation() already checked command structure and uniqueness of calls.
        with (normal / "calls.csv").open(newline="") as stream:
            common = [tuple(map(int, row[:5])) for row in csv.reader(stream)
                      if int(row[1]) in (0x8105, 0xCEA4, 0xD36D)]
        native = memory[0x9CC::8192]
        players = set()
        for frame, pc, _, _, counter in common:
            if pc == 0xCEA4:
                require(counter == native[frame], f"Different player and WRAM counters at {frame}")
                players.add(frame)
        interrupts, holds = {}, set()
        if tasks is not None:
            import x2_stage_task_clock as task
            folder = tasks / Path(series.movie).stem
            require((folder / "scene-memory.bin").read_bytes() == memory, "Task and display WRAM differ")
            calls, visits = [], {}
            for event in task.read_events(folder / "tasks.csv", series.inputs):
                row = dict(zip(task.FIELDS.split(","), event, strict=True))
                # Only three consecutive displays can identify one pending
                # upload. Release the older task rows as the movie advances.
                frame = row["display"]
                if frame not in visits:
                    visits.pop(frame - 3, None)
                    visits[frame] = []
                active = visits[frame]
                active.append(row)
                if len(active) == 5 and cls.pending_upload(
                        visits.get(frame - 2, []), visits.get(frame - 1, []), active):
                    holds.add(frame - 1)
                if row["pc"] == 0x7E2000:
                    interrupts[row["display"]] = dict(tick=row["tick"], post=row["post"], stackPC=row["stackPC"])
                if row["pc"] in (0x8105, 0xCEA4, 0xD36D):
                    calls.append(tuple(row[key] for key in ("display", "pc", "tick", "x", "logic")))
            require(calls == common, "Task and display callbacks differ")
        return cls(native, players, interrupts, holds)

    def state(self, frame, row):
        require(frame == len(self.managed), "Unexpected state order")
        self.managed.append(row["other"].get("globals", {}).get("logicCounter"))

    def actor(self, event):
        if event["outcome"] != "matched" or event.get("type") != PURPLE:
            return
        fields = event["fields"]
        variant = fields.get("variant", {})
        selector = fields.get("selector", {})
        if (variant.get("status") == "equal" and variant["native"] in (1, 2)
                and fields["initialized"]["status"] == fields["drawRequested"]["status"] == "equal"
                and fields["initialized"]["native"] and fields["drawRequested"]["native"]
                and selector.get("status") == "different" and type(selector["managed"]) is int
                and selector["managed"] in (2, 6) and selector["native"] in (2, 6)):
            # A detached satellite retains its last selector. Only the
            # attached flight state advances the satellite pattern.
            self.satellites[event["frame"], event["address"]] = (
                fields["routine"]["status"] == fields["state"]["status"] == "equal"
                and fields["routine"]["native"] == 2 and fields["state"]["native"] == 0)

    def report(self, pairs):
        require(len(self.managed) == len(self.native), "Incomplete logic stream")
        steps = dict(playerCalls=len(self.players), equalSteps=0, unavailableSteps=0, differentSteps=[])
        for frame in range(1, len(self.native)):
            player = frame in self.players
            require(((self.native[frame] - self.native[frame-1]) & 255) == int(player),
                    f"Expected one logic step per player call at {frame}")
            previous, current = self.managed[frame-1:frame+1]
            if previous is None or current is None:
                steps["unavailableSteps"] += 1
            elif ((current - previous) & 255) == int(player):
                steps["equalSteps"] += 1
            else:
                detail = dict(frame=frame, player=player, command=frame in pairs.commands,
                              native=self.native[frame], previousManaged=previous, managed=current)
                if frame in self.interrupts:
                    detail["nmi"] = self.interrupts[frame]
                steps["differentSteps"].append(detail)
        groups = {}
        for frame, address, peer, additional in pairs.differences:
            value = self.managed[frame]
            delta = None if value is None else (value - self.native[frame]) & 255
            group = groups.setdefault(delta, dict(counterDelta=delta, ordinary=0, additional=0,
                                                  satelliteSelector=0, sameFlight=0))
            group["additional" if additional else "ordinary"] += 1
            satellites = [self.satellites[frame, a] for a in (address, peer) if (frame, a) in self.satellites]
            if satellites:
                group["satelliteSelector"] += 1
                group["sameFlight"] += int(all(satellites))
        return dict(steps, orderDifferences=list(groups.values()))


def compare(folder, series, trace, *, tasks=None):
    # Verify both runs, including the BK2, core, callbacks, domains and images.
    # presentation() validates queue pointers against $D42A and the next OAM upload.
    display.verify(folder, series)
    normal = folder / display.MODES[0]
    pairs = CommandPairs()
    native = display.presentation(normal, series, on_command=pairs.command)
    movie = normal / "recording.bk2"
    identity = scene.inspect_movie(movie)
    entry = next(row for row in scene.document(scene.ROOT / "docs/parity/movie-coverage.json")["movies"]
                 if row["movieSha256"] == identity["movieSha256"])
    # Check the inventory identity and extent before using the paired low.bin.
    scene.reference(identity, entry, [], scene.ROOT)
    memory = (normal / "low.bin").read_bytes()
    dispatch = Dispatch.read(normal, series, memory, tasks)
    with (normal / "queues.bin").open("rb") as stream:
        pairs.corroborate(stream, memory, dispatch.holds)
    result = scene.compare_records(trace, identity, scene.controls(movie, identity),
                                   lambda: BytesIO(memory), entry["native"]["sceneSha256"],
                                   entry, observer=dispatch.state, actor_observer=dispatch.actor,
                                   order_observer=pairs.observe)
    original = result["actorComparison"]["sameLayerOrder"]
    return dict(movie=series.movie, states=result["comparedStates"], commands=native["commands"],
                wholeSceneParity=False, sameLayerOrder=original, cpuPairs=pairs.report(original),
                dispatch=dispatch.report(pairs))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path, help="Paired display directory, with normal and paused-a")
    parser.add_argument("--movie", choices=display.MOVIES, required=True)
    parser.add_argument("--trace", type=Path, required=True, help="Unassisted XSharp JSONL or JSONL.GZ")
    parser.add_argument("--tasks", type=Path, help="Parent of optional X2 scheduler observations")
    args = parser.parse_args()
    print(json.dumps(compare(args.folder, display.MOVIES[args.movie], args.trace, tasks=args.tasks), indent=2))


if __name__ == "__main__":
    main()
