"""Resolve X2 USA placement links independently of the actor's current position."""
from movie_scene_event_links import marker


def lock_marker(stage, selector, link, rectangle):
    # $00:DD92 retains the admission row even after $02:EB51 overwrites
    # the marker with a bank-$02 rectangle pointer. A selector can recur.
    if not 0xEE6F <= rectangle < 0xFAE4:
        return None
    return marker('X2', stage, link, 2, 0, selector)


def life_marker(memory, address):
    # $00:DD92 stores the same admission link for family zero. Reject
    # conflicting active claims even if the other row has no managed owner.
    if memory[address+11] != 0x80:
        return None
    link = int.from_bytes(memory[address+12:address+14], 'little')
    if link < 0xFA02 or (link - 0xFA02) % 5:
        return None
    for other in range(0x1518, 0x1818, 0x30):
        if other != address and memory[other] and int.from_bytes(memory[other+12:other+14], 'little') == link:
            return None
    return marker('X2', memory[0x1FAD], link, 0, 4, 0x80)
