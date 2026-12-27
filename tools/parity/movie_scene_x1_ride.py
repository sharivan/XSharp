"""X1 player dispatch and pilot presentation while mounted."""
from movie_scene_actors import claims
from verified_movies import require


BODY = 'XSharp.Objects.X1.RideArmor'
PILOT = 'XSharp.Objects.X1.RideArmorRider'


def _linked(row, index, kind, slot):
    require(type(index) is int and index >= 0, 'Invalid X1 ride armor link')
    matches = [actor for actor in row['entities'].values()
               if type(actor.get('index')) is int and actor['index'] == index]
    if len(matches) != 1:
        return None
    actor = matches[0]
    state = actor['state']
    if (actor['type'] == kind and state['alive'] is True and state['spawning'] is False
            and state.get('removing') is False and claims(actor) <= {slot}):
        return actor
    return None


def measurements(data, row, raw):
    """Keep the retained Player.State separate from the effective dispatcher."""
    player = row['player']
    controller = player['state']['player']
    # $83:8605 installs $2C and the occupied collision descriptors. $83:8673
    # releases X separately. A parked vehicle is not evidence of a rider.
    occupied = data[0xBAA] == 0x2C
    if occupied:
        if (data[0xBAB] != 1 or data[0xE18:0xE1A] != bytes((1, 2)) or not data[0xE22] & 0x40
                or data[0xBC8:0xBCA] != bytes((0x56, 0xBB)) or data[0xE38:0xE3A] != bytes((0x42, 0xBB))):
            return {}
        raw = (('RIDE_ARMOR',), controller.get('controllerName'))
    if raw is None:
        return {}
    fields = {'rawStateFamily': raw}
    if 'mounted' not in controller:
        return fields
    if controller['mounted'] is None:
        fields['controllerFamily'] = (raw[0], 'ON_FOOT')
        return fields

    # Player.MountedVehicle identifies the input recipient even on older
    # traces. Only the vehicle itself knows which pilot sprite it owns.
    body = _linked(row, controller['mounted'], BODY, 0xE18)
    x1 = controller.get('x1') or {}
    if body is None or x1.get('capsuleDispatch') is not None or x1.get('heartHold'):
        return fields
    details = body.get('nativeActor')
    if details is not None:
        require(type(details.get('mounted')) is bool and type(details.get('rider')) is int and details['rider'] >= 0,
                'Invalid X1 ride armor owner')
        if not details['mounted'] or type(player.get('index')) is not int or details['rider'] != player['index']:
            return fields
    fields['controllerFamily'] = (raw[0], 'RIDE_ARMOR')
    if details is None:
        return fields
    if (not occupied or data[0xBBE] != 0x6A or details.get('pilot') is None or
            player.get('visible') is not False or controller.get('inputLocked') is not True):
        return fields
    pilot = _linked(row, details['pilot'], PILOT, 0xBA8)
    script = details.get('pilotScript')
    if pilot is None or pilot.get('visible') is not True or script is None:
        return fields
    require(isinstance(script, dict) and type(script.get('image')) is int and 0 <= script['image'] < 128 and
            type(script.get('remaining')) is int and 0 < script['remaining'] <= 255 and
            type(script.get('cursor')) is int and 0 < script['cursor'] <= 0xFFFF, 'Invalid X1 pilot script')
    # RideArmorRider.Advance selects the unexpanded Original frame, then
    # stops the atlas. Its one-tick sheet timer is not the pilot clock.
    atlas = pilot.get('animation')
    if (isinstance(atlas, dict) and atlas.get('sequence') == 'Original' and atlas.get('visible') is True
            and all(type(atlas.get(k)) is int and atlas[k] == script['image'] for k in ('frame', 'cell'))):
        fields['image'] = (data[0xBBF] & 127, script['image'])
        fields['imageTimer'] = (data[0xBBB], script['remaining'])
        fields['x1RideArmorCursor'] = (int.from_bytes(data[0xBBC:0xBBE], 'little'), script['cursor'])
    return fields
