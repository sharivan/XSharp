"""P04. Independent route totals after each complete low-WRAM comparison."""
from collections import Counter


# Same nine low-WRAM pools as movie_scene_actors_x3.py at 999a448e.
POOLS = (
    (0x0AE8, 0x0B48, 0x20),
    (0x0B48, 0x0CC8, 0x20),
    (0x0CC8, 0x0D18, 0x50),
    (0x0D18, 0x10D8, 0x40),
    (0x10D8, 0x1318, 0x40),
    (0x1318, 0x1518, 0x40),
    (0x1518, 0x1818, 0x30),
    (0x1818, 0x1D18, 0x20),
    (0x1D18, 0x1E18, 0x10),
)


class Census:
    """Count occupied slots per observation, including retained, offscreen and retiring actors."""

    def __init__(self, prior):
        self.task = prior[0x09CB]
        self.logic = prior[0x09CC]
        self.occurrences = Counter()
        self.weapons = Counter()
        self.advances = Counter()
        self.requests = []
        self.launches = []
        self.slots = {}

    def visit(self, t, p):
        for start, end, stride in POOLS:
            for s in range(start, end, stride):
                if p.byte(s):
                    self.occurrences[start] += 1
                    if start == 0x10D8:
                        selector = p.byte(s + 10)
                        self.weapons[selector] += 1
                        if self.slots.get(s) != selector:
                            self.launches.append((t, s, selector))
                        self.slots[s] = selector
                elif start == 0x10D8:
                    self.slots.pop(s, None)
        task, logic = p.byte(0x09CB), p.byte(0x09CC)
        self.advances[(task - self.task) & 255, (logic - self.logic) & 255] += 1
        self.task, self.logic = task, logic
        if 0x04A78A in p.trace:
            self.requests.append(t)

    def totals(self):
        return tuple(self.occurrences[start] for start, _, _ in POOLS)
