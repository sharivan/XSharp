"""P01. Check unresolved X2 same-layer pairs against both private CPU observations."""
import argparse
import csv
import json
from io import BytesIO
from pathlib import Path

import compare_movie_scene as scene
import linux_x2_neons_display as display
from movie_scene_actors_x2 import PURPLE
from verified_movies import require


class CommandPairs:
    """Use only unique addresses submitted in the command for this exact input."""

    def __init__(self):
        self.commands = {}
        self.differences = []
        self.counts = dict(confirmedNativeOrder=0, additionalEqual=0, additionalDifferent=0,
                           stillUnavailable=0)

    def command(self, frame, addresses):
        require(frame not in self.commands, f"Multiple commands for input {frame}")
        positions = self.commands[frame] = {}
        for index, address in enumerate(addresses):
            positions[address] = index if address not in positions else None

    def observe(self, frame, address, peer, native, managed):
        positions = self.commands.get(frame, {})
        a, b = positions.get(address), positions.get(peer)
        observed = int(a < b) if a is not None and b is not None else None
        if native is not None and observed is not None:
            require(native == observed, f"List and CPU disagree at {frame} for {address:04X}/{peer:04X}")
            self.counts["confirmedNativeOrder"] += 1
        expected = native if native is not None else observed
        if expected is not None and managed is not None and expected != managed:
            self.differences.append((frame, address, peer, native is None))
        if native is not None and managed is not None:
            return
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

    def __init__(self, native, players, interrupts):
        self.native, self.players, self.interrupts = native, players, interrupts
        self.managed = []
        self.satellites = {}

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
        interrupts = {}
        if tasks is not None:
            import x2_stage_task_clock as task
            folder = tasks / Path(series.movie).stem
            require((folder / "scene-memory.bin").read_bytes() == memory, "Task and display WRAM differ")
            calls = []
            for event in task.read_events(folder / "tasks.csv", series.inputs):
                row = dict(zip(task.FIELDS.split(","), event, strict=True))
                if row["pc"] == 0x7E2000:
                    interrupts[row["display"]] = dict(tick=row["tick"], post=row["post"], stackPC=row["stackPC"])
                if row["pc"] in (0x8105, 0xCEA4, 0xD36D):
                    calls.append(tuple(row[key] for key in ("display", "pc", "tick", "x", "logic")))
            require(calls == common, "Task and display callbacks differ")
        return cls(native, players, interrupts)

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
