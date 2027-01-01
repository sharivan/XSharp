"""X3 $1D orbiter and $32 logical reader joins. See native-code/x3/x3-pool-f527-32.md."""
from movie_scene_actor_fields import position
from verified_movies import require


ORB = 'XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon'
ORB_TRAIL = 'XSharp.Engine.Entities.Effects.X3ArmOrbTrail'
WEAPONS = range(0x10D8, 0x1318, 0x40)


def reader_selector(actor):
    """Only X3ArmOrbTrail.DescribeMovieActor supplies this projection."""
    details = actor.get('nativeActor')
    if details is None:
        return None
    message = 'Invalid X3 arm orb reader'
    # Older logical readers recorded null. A sprite must report the
    # exact submission bit, including the two empty history samples.
    require(isinstance(details, dict) and 'visible' in actor and
            (actor['visible'] is None or actor['visible'] is details.get('submitted')) and
            all(type(details.get(k)) is int and 0 <= details[k] <= 255
                for k in ('dispatch', 'subtype', 'cursor', 'selector')) and
            details['dispatch'] == 0x32 and details['subtype'] in (0, 1) and details['cursor'] % 8 == 0 and
            type(details.get('submitted')) is bool and 'producer' in details, message)
    index = details['producer']
    require(index is None or type(index) is int and index >= 0, message)
    return details['dispatch']


def managed_producer(links, index):
    """Resolve the current registry reference independently of the native address."""
    if index is None:
        return None
    result = None
    for address in WEAPONS:
        owners = links.get(address, ())
        for _, actor, count in owners:
            if type(actor.get('index')) is not int or actor['index'] != index:
                continue
            state = actor['state']
            if (result is not None or count != 1 or len(owners) != 1 or actor['type'] != ORB
                    or not state['alive'] or state['spawning']):
                return None
            details = actor.get('nativeActor') or {}
            variant = (details.get('controller') or {}).get('variant')
            if (type(details.get('dispatch')) is not int or details['dispatch'] != 0x1D or
                    type(variant) is not int or variant not in (1, 2, 3)):
                return None
            result = [address, variant]
    return result


def word(data, offset):
    return int.from_bytes(data[offset:offset+2], 'little')


def native_producer(memory, slot):
    # $01:C2CB chooses one page per orbiter. The root shares the ID but
    # never owns a page. Routine ten still advances the retiring readers.
    parent = word(slot, 12)
    if (parent not in WEAPONS or not memory[parent] or memory[parent+10] != 0x1D or
            memory[parent+1] not in (2, 4, 6, 8, 10)):
        return None
    variant, page = memory[parent+11], word(slot, 26)
    if (variant not in (1, 2, 3) or page != word(memory, parent+0x39) or
            page != 0xB800 + (variant-1) * 256 or memory[parent+0x3D] % 8):
        return None
    # Two simultaneous writers to the same high-WRAM page would not
    # establish which producer supplied the retained sample.
    if any(a != parent and memory[a] and memory[a+10] == 0x1D and memory[a+11] in (1, 2, 3)
           and word(memory, a+0x39) == page for a in WEAPONS):
        return None
    return [parent, variant]


def related_measurements(pool, actor, address, memory, links):
    if pool != 'effect' or actor['type'] != ORB_TRAIL:
        return {}
    slot = memory[address:address+32]
    details = actor['nativeActor']
    # $01:8756 bypasses the reader during a forced stop. $01:8790
    # releases it before copying a $FFFF termination sample.
    initialized = (not memory[0x1F5F] & 64 and slot[0] == 0x88 and slot[1] == 1 and slot[22] == 0x3A and
                   slot[11] in (0, 1) and slot[14] in (0, 0x81) and word(slot, 5) != 0xFFFF)
    native = native_producer(memory, slot) if initialized else None
    managed = None if actor['state']['spawning'] else managed_producer(links, details['producer'])
    fields = dict(orbProducer=(native, managed), orbSubtype=(slot[11] if initialized else None, details['subtype']))
    if native is None or native != managed or slot[11] != details['subtype']:
        fields.update(dict.fromkeys(('position', 'orbCursor', 'orbSelector', 'orbSubmitted'), (None, None)))
        return fields
    # +$12 is the delayed queue selector. The next-write cursor lives on
    # the producer. +$0E records submission independently of sprite visibility.
    fields.update(position=position(actor, slot), orbCursor=(memory[native[0]+0x3D], details['cursor']),
                  orbSelector=(slot[18], details['selector']), orbSubmitted=(slot[14] == 0x81, details['submitted']))
    return fields
