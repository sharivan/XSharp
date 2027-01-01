"""The accepted stage task owns READY while the controller is active."""
from movie_scene_actor_fields import position
from verified_movies import require


TYPES = {game: f'XSharp.Engine.Demos.{game.upper()}StageOpening' for game in ('x1', 'x2', 'x3')}


def include_ready(game, actors, timing):
    """Keep older traces unlinked if the task was not observed."""
    active = timing.get('readyTask')
    if active is None:
        return actors
    key = f'stage:{game}/ready'
    slot = 0x1CE8 if game == 'x1' else 0x1CF8
    require(game in TYPES and key not in actors and type(timing.get('ready')) is int and timing['ready'] > 0 and
            isinstance(active, dict) and type(active.get('slot')) is int and active['slot'] == slot and
            all(type(active.get(name)) is bool for name in ('initialized', 'enabled')) and
            all(type(active.get(name)) is int for name in ('delay', 'remaining', 'cursor', 'image', 'flags')) and
            isinstance(active.get('position'), list) and len(active['position']) == 2 and
            all(type(v) is int for v in active['position']), 'Invalid READY controller')
    initialized = active['initialized']
    task = dict(type=TYPES[game], slot=slot, position=active['position'], nativeActor=active,
                state=dict(alive=initialized, spawning=not initialized), visible=None)
    return {**actors, key: task}


def measurements(actor, slot):
    """Compare the task even on held and blank cells, without inferring pixel visibility."""
    details = actor['nativeActor']
    state = actor['state']
    fields = {'lifecycle': ([bool(slot[1]), not slot[1]], [state['alive'], state['spawning']])}
    # Allocation writes only the selector. The script and center are
    # installed on the first visit. +$0E stays enabled during the blink.
    if slot[1] and not state['spawning']:
        fields['position'] = position(actor, slot)
        fields['enabled'] = bool(slot[14] & 128), details['enabled']
        fields['delay'] = slot[12], details['delay']
        fields['image'] = slot[23] & 127, details['image']
        fields['imageTimer'] = slot[19], details['remaining']
        fields['animationCursor'] = int.from_bytes(slot[20:22], 'little'), details['cursor']
        fields['animationFlags'] = slot[15], details['flags']
    return fields
