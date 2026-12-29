"""Compare the fixed X2 and X3 armor components independently of the entity registry."""
from movie_scene_actor_fields import position
from verified_movies import require


def include_followers(actors, player, game, kind):
    """A typed component owns exactly one slot for a specific player generation."""
    if not player:
        return actors
    slots = (player.get('state', {}).get('player') or {}).get(game.lower() + 'ArmorFollowers')
    if slots is None:
        return actors
    require(isinstance(slots, dict), f'Invalid {game} armor components')
    parent = player.get('index')
    identity = None
    for key, actor in slots.items():
        require(isinstance(key, str) and isinstance(actor, dict) and actor.get('type') == kind and key not in actors,
                f'Invalid {game} armor component identity')
        state, details = actor.get('state'), actor.get('nativeActor')
        require(type(parent) is int and parent >= 0 and isinstance(state, dict) and type(state.get('parent')) is int and
                state['parent'] == parent and state.get('alive') is True and state.get('spawning') is False and
                isinstance(details, dict), f'Invalid {game} armor parent')
        ordinal = details.get('ordinal')
        owner, _, suffix = key.partition('/armor/')
        prefix = f'entity:{parent}:'
        generation = owner[len(prefix):]
        if identity is None:
            identity = owner
        require(type(ordinal) is int and 0 <= ordinal < 3 and suffix == str(ordinal) and
                owner == identity and owner.startswith(prefix) and generation.isdecimal() and int(generation) > 0 and
                details.get('part') == ('Arms', 'Body', 'Legs')[ordinal] and
                type(actor.get('slot')) is int and actor['slot'] == 0xAE8 + 32 * ordinal and
                actor.get('visible', False) is None and isinstance(actor.get('position'), list) and
                len(actor['position']) == 2 and all(type(v) is int for v in actor['position']),
                f'Invalid {game} armor slot')
    return actors | slots if slots else actors


def measurements(actor, slot):
    # X2 $01:82FA and X3 $01:836B copy only the integer position words.
    # Include the untouched fractions even while the record is suppressed.
    fields = actor['nativeActor']
    values = {name: (slot[offset], fields.get(name)) for name, offset in (
        ('activation', 0), ('initialization', 1), ('ordinal', 11), ('drawGate', 14),
        ('baseSheet', 16), ('attributes', 17), ('sheet', 22), ('scratch18', 24), ('field19', 25))}
    values.update(position=position(actor, slot), image=(slot[23] & 127, fields.get('image')),
                  pending=(bool(slot[23] & 128), fields.get('pending')),
                  submitted=(bool(slot[0] and slot[14]), fields.get('submitted')))
    return values
