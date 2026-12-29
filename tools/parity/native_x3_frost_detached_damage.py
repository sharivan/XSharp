"""Private P04 comparison. Change one damage-column offset on detached contact."""
from dataclasses import dataclass
from functools import cache

import annotated_routines as asm
from native_x3_catfish_replay import TaskProbe, replay_tasks, vectors
from native_x3_catfish_scenes import FROST, load_scene
from test_x3_frost_receiver_recording import ChangedPath


FIRST, LAST = 5032, 5515
BODY, HELD, ICE, ITEM = 0x0D58, 0x10D8, 0x1118, 0x1518
SELECT = 0x04CEFB
WATCH = {0x04CEE9, SELECT, 0x04CF11, 0x04CF40, 0x04CF42, 0x04CF44, 0x04CF4E, 0x04CF60}


@dataclass(frozen=True)
class Contact:
    pc: int
    data: int
    offset: int
    status: int
    column: int
    hp: int


class DetachedContact(TaskProbe):
    change_column = False

    def __init__(self, image, prior):
        super().__init__(image, prior)
        self.hits = []
        self.edits = 0
        probe = self

        class History(list):
            def append(self, pc):
                if pc in WATCH and probe.d == BODY and probe.x == ICE:
                    probe.contact(pc)
                super().append(pc)

        self.trace = History()

    def contact(self, pc):
        if pc == SELECT:
            actual = (self.db, self.m, self.ix, self.byte(BODY + 10), self.byte(BODY + 40),
                      self.word(ICE + 10), self.word(ICE + 1), self.y, self.a)
            expected = (6, 16, 16, 17, 2, 0x8021, 0x0C02, 0xD9, 0xD9)
            if actual != expected:
                raise ValueError(f"Unexpected detached contact {actual}")
            if self.change_column:
                # The real slot, scratch byte and published weapon ID stay $21.
                # Repoint only the index for both LDA and SBC. Y is positive
                # and nonzero in both cases. This intervention has no clock cost.
                self.y = self.y - 0x21 + 0x16
                self.edits += 1
        self.hits.append(Contact(pc, self.a, self.y, self.p, self.byte(0x1F2F), self.byte(BODY + 39)))


class HeldColumn(DetachedContact):
    change_column = True


@cache
def outcome(root, *, change_column):
    """Return immutable low-WRAM observations. The only injection point is in the first visit."""
    reference = load_scene(root, FROST)
    start = HeldColumn if change_column else DetachedContact
    scene = ChangedPath(reference) if change_column else reference
    stop = LAST if change_column else FIRST + 3
    rows = []
    for t, p in replay_tasks(asm.load_game("X3"), scene, FIRST, stop, vectors(FROST), prepare=start):
        if t == FIRST:
            if p.edits != int(change_column) or sum(c.pc == SELECT for c in p.hits) != 1:
                raise AssertionError("Expected a single detached hit")
            hit = tuple(p.hits)
            p.trace = []
        rows.append(p.low())
    return hit, tuple(rows)
