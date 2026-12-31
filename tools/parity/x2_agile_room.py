"""Controlled X2 USA entry and first attack from the stage 11 actor directory.

The room loader and actors share WRAM. The player is a controlled receiver,
not a simulated input stream. Sound and transfer services are observed at
their calls, without the hardware consumer or a live PPU.
"""

from native_probe import M, X
from test_x2_bank02_actors import foreground, place, placements
from test_x2_bank07_snail_entry import _RoomLoader, body_turn
from test_x2_boss_exceptions import BODY, LEFT, RIGHT, actor_call
from test_x2_boss_victory import clear_queues


def enter(image):
    p = foreground(image, 11)
    directory = placements.decode_directory(image, placements.DIRECTORIES["X2"])
    place(p, BODY, directory[11][2][104])
    for address in (0x1E5D, 0x1E60):
        p.put(address, 3072, 2)
    p.put(0x1FAD, 11)
    p.put(0x09DD, 3136, 2)
    p.put(0x09E0, 3231, 2)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)
    body_turn(p, 0)
    _RoomLoader(p, lambda t: body_turn(p, t))
    for clock in range(1, 356):
        body_turn(p, clock)
        for arm in (LEFT, RIGHT):
            if p.byte(arm):
                actor_call(p, arm)
        if p.byte(BODY + 1) == 2:
            p.first_attack_clock = clock + 1
            return p
    raise AssertionError("Agile Flyer did not reach the action dispatcher")


def tick(p, frame, observe=None, *, services=None):
    """Visit live shots before the boss family, including later child slots."""
    clear_queues(p)
    p.put(0x09CC, (p.first_attack_clock + frame) & 255)
    p.commands, p.copies = [], []
    hooks = {0x849D: lambda c: c.commands.append(c.a & 255),
             0x8457: lambda c: c.commands.append(c.a & 255),
             0x08E39B: lambda c: c.copies.append(c.a & 255)}
    if services:
        hooks.update(services)
    for start, slots in ((0xD1AA, range(0x1318, 0x1518, 64)), (0xD211, range(0x0D18, 0x1318, 64))):
        for slot in slots:
            if not p.byte(slot):
                continue
            if start == 0xD1AA and p.byte(slot + 10) != 0x2A:
                raise AssertionError("Unexpected projectile family")
            p.d = slot
            p.p |= M | X
            p.run(start, hooks=hooks, limit=13000)
            if observe is not None:
                observe(p, slot)
