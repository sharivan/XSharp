"""Shared, exact projections for reviewed native actor fields."""


def position(actor, slot):
    """Signed 16.8 WRAM to signed 16.16 engine coordinates. Preserve every managed bit."""
    return ([int.from_bytes(slot[k:k+3], 'little', signed=True) << 8 for k in (4, 7)],
            actor['position'])


def velocity(actor, slot):
    """Native horizontal and upward 8.8 speed to managed 16.16, positive Y down."""
    return ([int.from_bytes(slot[k:k+2], 'little', signed=True) * factor
             for k, factor in ((26, 256), (28, -256))], actor.get('velocity'))


def palette(actor, slot):
    """X2 / X3 MoviePaletteImport.RestoreMoviePalettes decodes active program pointers."""
    details = actor.get('nativeActor') or {}
    active = slot[1] == 4
    return {
        'position': position(actor, slot),
        'paletteProgram': (slot[11], details.get('program')),
        'paletteInstruction': (int.from_bytes(slot[20:22], 'little') if active else None,
                               details.get('instruction')),
        'paletteRemaining': (slot[19] if active else None, details.get('remaining')),
    }
