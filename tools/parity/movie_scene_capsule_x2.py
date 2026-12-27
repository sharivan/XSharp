"""X2 capsule $4D and $4E, after exact enemy bank ownership and selector checks."""
from movie_scene_actor_fields import position

BODY = 'XSharp.Engine.Entities.Objects.ArmorCapsule'
OVERLAY = 'XSharp.Engine.Entities.Effects.X2ArmorCapsuleOverlayEffect'
BODY_PHASES = {
    (2, 0): 'Idle', (2, 1): 'Idle', (4, 0): 'WaitForCamera', (4, 2): 'OpeningStart',
    (4, 4): 'Opening', (6, 0): 'Open', (6, 1): 'Open', (8, 16): 'WaitForDespawn',
}
ACQUISITION = {
    0: 'Begin', 2: 'Warmup', 4: 'Charge', 6: 'Recede', 8: 'WaitBeforeExitOverlay',
    10: 'WaitAfterExitOverlay', 12: 'ReleaseDelay', 14: 'Walkout', 16: 'Complete',
}
BODY_SCRIPTS = {0: 0xD765, 1: 0xD773, 2: 0xD78A}
PARTS = {0: 'Helmet', 1: 'Arms', 2: 'Body', 3: 'Legs'}


def animation(actor, slot, start, entry, remaining, image):
    script = start + 3 * entry if start is not None and type(entry) is int and entry >= 0 else None
    return dict(animationScript=(int.from_bytes(slot[20:22], 'little'), script),
                animationRemaining=(slot[19], remaining),
                animationFrame=(image, (actor.get('animation') or {}).get('frame')))


def overlay(actor, slot, control, fields):
    # $01:CD50 samples X on setup. $01:CDB5 selects the script one visit later.
    phase = {(2, 0): 'StartAnimation', (2, 1): 'Animate', (4, 1): 'Retire'}.get((slot[1], slot[2]))
    fields.update(overlayPhase=(phase, control.get('phase')))
    if slot[2] == 1:
        # X2CapsulePresentation uses the shared capsule atlas's two ranges.
        image = slot[23] & 127
        if slot[3] == 1:
            image = {0: 28, 9: 29, 10: 30}.get(image)
        elif 11 <= image <= 29:
            image -= 2
        elif image > 8:
            image = None
        start = {False: 0xD829, True: 0xD891}.get(control.get('outbound'))
        fields.update(animation(actor, slot, start, control.get('entry'), control.get('remaining'), image))
    return fields


def measurements(actor, slot, control):
    state = actor['state']
    phase = {(False, True): 0, (True, False): 2}.get((state['alive'], state['spawning']))
    if actor['type'] == OVERLAY and phase == 2 and control.get('phase') == 'Retire':
        phase = 4
    fields = dict(position=position(actor, slot), phase=(slot[1], phase))
    if actor['type'] == OVERLAY:
        fields.update(part=(PARTS.get(slot[11]), control.get('part')),
                      outbound=({0: False, 1: True}.get(slot[3]), control.get('outbound')))
    if not slot[1]:
        return fields
    fields['drawRequested'] = bool(slot[14] & 128), actor['visible']
    if actor['type'] == OVERLAY:
        return overlay(actor, slot, control, fields)

    # $29:93CB selects the outer branch. +$03 is a latch before
    # acquisition and a byte index into the $29:9510 table afterwards.
    action = (slot[2], slot[3])
    body = BODY_PHASES.get(action)
    if slot[2] == 8 and slot[3] in ACQUISITION:
        acquisition = ACQUISITION[slot[3]]
        if acquisition != 'Complete':
            body = 'Acquiring'
        fields['acquisition'] = acquisition, control.get('acquisition')
        if acquisition != 'Begin':
            fields['acquisitionTimer'] = slot[51], control.get('remaining')
        if acquisition in ('Walkout', 'Complete'):
            entry = control.get('walkoutEntry')
            fields.update(walkoutCursor=(slot[59], 3 * entry if type(entry) is int else None),
                          walkoutRemaining=(slot[60], control.get('walkoutRemaining')))
    fields['capsulePhase'] = body, control.get('phase')
    # No idle script is installed on $29:9300's setup visit.
    if body is not None and action != (2, 0):
        fields.update(animation(actor, slot, BODY_SCRIPTS.get(control.get('animation')),
                                control.get('entry'), control.get('animationRemaining'), slot[23] & 127))
    return fields
