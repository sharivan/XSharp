"""P01. Check unresolved X2 same-layer pairs against both private CPU observations."""
import argparse
import json
from pathlib import Path

import compare_movie_scene as scene
import linux_x2_neons_display as display
from verified_movies import require


class CommandPairs:
    """Use only unique addresses submitted in the command for this exact input."""

    def __init__(self):
        self.commands = {}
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


def compare(folder, series, trace):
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
    result = scene.compare_records(trace, identity, scene.controls(movie, identity),
                                   lambda: (normal / "low.bin").open("rb"), entry["native"]["sceneSha256"],
                                   entry, order_observer=pairs.observe)
    original = result["actorComparison"]["sameLayerOrder"]
    return dict(movie=series.movie, states=result["comparedStates"], commands=native["commands"],
                wholeSceneParity=False, sameLayerOrder=original, cpuPairs=pairs.report(original))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path, help="Paired display directory, with normal and paused-a")
    parser.add_argument("--movie", choices=display.MOVIES, required=True)
    parser.add_argument("--trace", type=Path, required=True, help="Unassisted XSharp JSONL or JSONL.GZ")
    args = parser.parse_args()
    print(json.dumps(compare(args.folder, display.MOVIES[args.movie], args.trace), indent=2))


if __name__ == "__main__":
    main()
