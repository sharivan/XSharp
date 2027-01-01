"""Shared, exact projections for reviewed native actor fields."""


from verified_movies import require


def validate_draw(actor):
    """Absent on old traces, dormant objects and logic. Keep invalid values out of scores."""
    draw = actor.get('draw')
    if draw is not None:
        require(isinstance(draw, dict) and isinstance(draw.get('group'), str) and draw['group'].strip()
                and type(draw.get('layer')) is int and (draw['layer'] in (0, 1) or
                    draw['layer'] in (-2, -1) and draw['group'] == 'actors')
                and type(draw.get('order')) is int and draw['order'] >= 0, 'Invalid managed draw queue')
        selector = draw.get('x2Queue')
        require(selector is None or (draw['group'] == 'actors' and type(selector) is int and 0 <= selector <= 255),
                'Invalid X2 object queue selector')


def obj_priority(actor, slot, *, player=False, x3=False):
    """Live OBJ priority, not the actor's palette, direction, scene default or OAM index."""
    state = actor['state']
    draw = actor.get('draw')
    # X has a separate dispatcher. Ordinary actors can still draw during
    # phases 4, 6, 8 etc. (e.g. X1 Tombot). +$0E.7 requests submission.
    initialized = slot[1] == 2 if player else slot[1] != 0 and slot[14] & 0x80
    # X3 $02:D669 dispatches +$12 = $0C straight to RTL. This
    # includes the BG-driven treads even when +$0E still holds $81.
    if x3 and not player and slot[18] == 12:
        return None, None
    if (not initialized or not state['alive'] or state.get('spawning') or state.get('removing') or
            actor.get('visible') is not True or not draw or draw['group'] != 'actors'):
        return None, None
    # Both rear priorities (-2 and -1) precede low BG1 and BG2. World passes 0 and 1
    # surround the high foreground. A missing draw never implies priority.
    return (slot[0x11] >> 4) & 3, 2 + draw['layer']


def position(actor, slot):
    """Signed 16.8 WRAM to signed 16.16 engine coordinates. Preserve every managed bit."""
    return ([int.from_bytes(slot[k:k+3], 'little', signed=True) << 8 for k in (4, 7)],
            actor['position'])


def velocity(actor, slot):
    """Native horizontal and upward 8.8 speed to managed 16.16, positive Y down."""
    return ([int.from_bytes(slot[k:k+2], 'little', signed=True) * factor
             for k, factor in ((26, 256), (28, -256))], actor.get('velocity'))


def palette(actor, slot, *, compare_phase=False):
    """X2 / X3 MoviePaletteImport.RestoreMoviePalettes decodes active program pointers."""
    details = actor.get('nativeActor') or {}
    fields = dict(position=position(actor, slot), paletteProgram=(slot[11], details.get('program')))
    if compare_phase:
        fields['palettePhase'] = (slot[1], details.get('phase'))
        # X2 $01:F202 commits phase 4 before $08:C965/$08:C985 initialize
        # the cursor and countdown. Earlier bytes belong to the previous slot user.
        if slot[1] in (0, 2):
            return fields
    active = slot[1] == 4
    fields['paletteInstruction'] = (int.from_bytes(slot[20:22], 'little') if active else None,
                                    details.get('instruction'))
    fields['paletteRemaining'] = (slot[19] if active else None, details.get('remaining'))
    return fields
