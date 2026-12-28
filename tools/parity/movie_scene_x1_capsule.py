"""X1 capsule observations after exact managed type and native slot matching."""
from functools import lru_cache
import json

from movie_scene_actor_fields import position
from verified_movies import ROOT

CORE = 'XSharp.Engine.Entities.'
EFFECT = CORE + 'Effects.'
CAPSULE = CORE + 'Objects.ArmorCapsule'
HOLOGRAM = EFFECT + 'X1ArmorCapsuleHologramEffect'
PORTRAIT = CORE + 'HUD.X1CapsulePortraitHUD'
WINDOW = CORE + 'HUD.X1CapsuleDialogueHUD'
OVERLAY = EFFECT + 'X1ArmorCapsuleOverlayEffect'
PARTICLE = EFFECT + 'X1ArmorCapsuleParticleEffect'
CRYSTAL = EFFECT + 'X1CapsuleCrystalEffect'
ENEMIES = {CAPSULE: 0x4D, OVERLAY: 0x4E, HOLOGRAM: 0x5C, PORTRAIT: 0x5C}
EFFECTS = {PARTICLE: 0x37, CRYSTAL: 0x10, WINDOW: 0x2A}


@lru_cache(maxsize=4)
def scripts(kind):
    source = ROOT / 'docs/parity' / f'x1-capsule-{kind}-source.json'
    data = json.loads(source.read_bytes())
    if kind == 'player':
        return [row['entries'] for row in data['animations'] if row['name'] == 'Crystal']
    return [row['entries'] for row in data['scripts' if kind == 'overlay' else 'animations']]


def script(fields, actor, slot, kind, animation, entry, remaining):
    # Resolve the host's own row, never the row addressed by the capture.
    # A missing controller cannot claim an initialized image via the atlas.
    rows = scripts(kind)
    cell = {}
    if (type(animation) is int and 0 <= animation < len(rows) and
            type(entry) is int and 0 <= entry < len(rows[animation])):
        cell = rows[animation][entry]
    fields['animationCursor'] = (int.from_bytes(slot[20:22], 'little'),
                                 int(cell['address'], 16) & 65535 if cell else None)
    fields['animationFlags'] = slot[15], cell.get('flags')
    fields['imageTimer'] = slot[19], remaining
    image = slot[23] & 127
    fields['image'] = image, cell.get('image')
    if slot[14] & 128:
        if kind == 'overlay':
            # Overlay rows share a compact atlas. The outgoing forms use
            # the last three cells. Gaps in the incoming row are omitted.
            if slot[3]:
                image = {0: 28, 9: 29, 10: 30}.get(image)
            elif image >= 11:
                image -= 2
        fields['renderedImage'] = image, (actor.get('animation') or {}).get('frame')


def measurements(actor, slot):
    name = actor['type']
    state = actor.get('nativeActor') or {}
    fields = {}
    if name == PORTRAIT:
        # HUD placement rewrites only the integer coordinates.
        fields['position'] = [int.from_bytes(slot[i:i+2], 'little') << 16 for i in (5, 8)], actor['position']
    else:
        fields['position'] = position(actor, slot)
    fields['lifecycle'] = [bool(slot[1]), not slot[1]], [actor['state']['alive'], actor['state']['spawning']]
    if not slot[1] or actor['state']['spawning']:
        return fields
    fields['visible'] = bool(slot[14] & 128), actor.get('visible')
    if name == PARTICLE:
        fields['phase'] = slot[1] // 2, state.get('phase')
        fields['growth'] = slot[11], state.get('growthStage')
        fields['targetY'] = int.from_bytes(slot[12:14], 'little'), state.get('targetY')
        fields['verticalVelocity'] = int.from_bytes(slot[28:30], 'little', signed=True), state.get('velocity')
        fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
    elif name == CRYSTAL:
        fields['parameter'] = slot[11], 0x2D if state.get('crystal') is True else None
        script(fields, actor, slot, 'player', 0, state.get('entry'), state.get('remaining'))
    elif name == OVERLAY:
        fields['phase'] = {(2, 0): 1, (2, 1): 2, (4, 1): 3}.get(tuple(slot[1:3])), state.get('phase')
        fields['reward'] = slot[11], state.get('reward')
        fields['outbound'] = slot[3] == 1, state.get('outbound')
        fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
        if slot[2] == 0:
            fields['entry'] = -1, state.get('entry')
        else:
            outbound = state.get('outbound')
            script(fields, actor, slot, 'overlay', int(outbound) if type(outbound) is bool else None,
                   state.get('entry'), state.get('remaining'))
    elif name in (HOLOGRAM, PORTRAIT):
        # $5C selects a world or portrait controller. The uninitialized
        # wait holds recycled image bytes until the first script request.
        phase = {(2, 0, 0): 1, (2, 0, 1): 2, (2, 2, 0): 3, (2, 2, 1): 4,
                 (2, 4, 0): 5, (2, 4, 1): 6, (2, 6, 0): 7, (2, 6, 1): 8,
                 (4, 4, 1): 9, (4, 6, 1): 9}.get(tuple(slot[1:4]))
        fields['phase'] = phase, state.get('phase')
        fields['portrait'] = slot[11] == 1, state.get('isPortrait')
        if name == HOLOGRAM:
            fields['blinkRemaining'] = slot[52], state.get('blinkRemaining')
            fields['blinkHidden'] = bool(slot[53]), state.get('blinkHidden')
        if phase in (1, 7):
            fields['entry'] = -1, state.get('entry')
        else:
            script(fields, actor, slot, 'hologram', state.get('animation'),
                   state.get('entry'), state.get('animationRemaining'))
    elif name == CAPSULE:
        # Idle, camera wait and opening, dialogue, then acquisition.
        fields['phase'] = slot[2], {1: 0, 2: 2, 3: 4, 4: 4, 5: 4, 6: 6, 7: 8, 8: 8}.get(state.get('phase'))
        if slot[2] in (0, 2) and not slot[3] and not (slot[14] & 128):
            # $87:CA7B admits the body one dispatch before selecting
            # animation zero. +13..+17 still describe the preceding actor.
            fields['entry'] = -1, state.get('entry')
            fields['animation'] = -1, state.get('animation')
            fields['remaining'] = 0, state.get('animationRemaining')
        elif slot[2] in (0, 2, 4, 6, 8):
            script(fields, actor, slot, 'world', state.get('animation'),
                   state.get('entry'), state.get('animationRemaining'))
    return fields
