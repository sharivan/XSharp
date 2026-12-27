"""X2 USA. Reviewed projections from X2SceneMemory and the three XSharp.MovieParity audits."""
from movie_scene_actor_fields import palette, position, velocity

# All non-player dispatcher ranges. Class-specific status bytes are not generic.
POOLS = (
    ('pool0AE8', 0x0AE8, 0x0B48, 0x20),
    ('pool0B48', 0x0B48, 0x0CC8, 0x20),
    ('pool0CC8', 0x0CC8, 0x0D18, 0x50),
    ('enemy', 0x0D18, 0x10D8, 0x40),
    ('weapon', 0x10D8, 0x1318, 0x40),
    ('projectile', 0x1318, 0x1518, 0x40),
    ('stage', 0x1518, 0x1818, 0x30),
    ('effect', 0x1818, 0x1D18, 0x20),
    ('event', 0x1D18, 0x1E18, 0x10),
)

ENTITIES = 'XSharp.Engine.Entities.'
SCRIVER = ENTITIES + 'Enemies.Scriver'
ACLANDA = ENTITIES + 'Enemies.Aclanda'
SHOT = ENTITIES + 'Enemies.AclandaProjectile'
PALETTE = ENTITIES + 'Logical.PaletteAnimation'
TARGET = ENTITIES + 'Logical.ItemTracerTarget'
LOCK = ENTITIES + 'Triggers.CameraLockTrigger'
CROSSING = ENTITIES + 'Triggers.ChangeDynamicPropertyTrigger'
X2 = 'XSharp.Enemies.X2.'
DEBRIS = X2 + 'X2EnemyDebris'
DISK_BOY = X2 + 'DiskBoy08'
SHIELD = X2 + 'DiskBoyShield'
DISK = X2 + 'DiskBoyProjectile'
HANGING = X2 + 'HangedReploid'
ROBOT = X2 + 'GarakutaRobot'
PIECE = X2 + 'GarakutaPiece'
GAMEPLAY = 'XSharp.Gameplay.X2.'
BUSTER = GAMEPLAY + 'NativeBuster'
LEMON = ENTITIES + 'Weapons.BusterLemon'
CHARGE = ENTITIES + 'Weapons.X2StoredBuster'
SPARK = ENTITIES + 'Effects.X2LemonImpact'
BUSTER_SELECTORS = {BUSTER: (0, 1, 3, 6), LEMON: (0, 6), CHARGE: (1, 3)}
STATIC = {
    'enemy': {SCRIVER: 9, ACLANDA: 0x5B, DISK_BOY: 0x49, SHIELD: 0x4A, HANGING: 0x11, ROBOT: 0x16},
    'projectile': {SHOT: 0x29, DISK: 0x20, PIECE: 4},
    'effect': {PALETTE: 0x33, TARGET: 0x3B, 'XSharp.Enemies.X2.X2EnemyExplosion': 2,
               GAMEPLAY+'NativeWallSlideDust': 0x10, GAMEPLAY+'NativeWallKickDust': 0x10,
               GAMEPLAY+'NativeDashDust': 0x31, GAMEPLAY+'NativeDashSpark': 0x0B,
               GAMEPLAY+'NativeImpactSpark': 9, SPARK: 9},
    'event': {LOCK: 0, PALETTE: 0x12},
}


def dispatch(pool, actor):
    """Use a reviewed adapter or the original X2 roster ID. Do not infer IDs from slot contents."""
    kind = actor['type']
    if kind in STATIC.get(pool, {}):
        return STATIC[pool][kind]
    details = actor.get('nativeActor') or {}
    if details.get('pool') == pool and pool in ('enemy', 'projectile'):
        return details.get('dispatch')
    if pool == 'weapon' and kind in BUSTER_SELECTORS:
        selector = details.get('dispatch')
        return selector if selector in BUSTER_SELECTORS[kind] else None
    if (pool == 'effect' and kind == DEBRIS) or (pool == 'event' and kind == CROSSING):
        return details.get('dispatch')
    return None


def word(slot, offset):
    return int.from_bytes(slot[offset:offset+2], 'little')


def flag_byte(value):
    return int(value) if type(value) is bool else None


def animation(slot, control):
    return dict(animationRemaining=(slot[19], control.get('animationRemaining')),
                animationFlags=(slot[15], control.get('animationFlags')),
                animationFrame=(slot[23] & 127, control.get('animationFrame')),
                animationScript=(word(slot, 20), control.get('animationScript')))


def event(actor, slot, details):
    # Type 2 marker admission writes integer words only. Camera lock and sunset
    # controllers subsequently repurpose these bytes. See x2-event-{00,12,15}.md.
    kind = actor['type']
    marker = [word(slot, 5) << 16, word(slot, 8) << 16] if not slot[1] or kind == CROSSING else None
    fields = dict(marker=(marker, actor['position']))
    if kind == CROSSING:
        fields.update(forward=(slot[11] & 15, details.get('forward')),
                      backward=(slot[11] >> 4, details.get('backward')),
                      side=(slot[2] if slot[1] == 2 else None, details.get('side')))
    elif kind == PALETTE:
        fields.update(sunsetStart=(slot[11], details.get('start')),
                      sunsetTimer=(word(slot, 4) if slot[1] else None, details.get('timer')),
                      sunsetCursor=(slot[6] if slot[1] else None, details.get('cursor')))
    return fields


def linked_controller(actor, slot, details, control):
    """Reviewed x2-actor-disk-boy08, -hanged-reploid and -garakuta-robot records."""
    kind = actor['type']
    fields = dict(position=position(actor, slot))
    if kind == ROBOT:
        fields['routine'] = (slot[1], control.get('mode'))
    # The dispatchers reuse the action bytes for setup and defeat. A child
    # reservation can also precede the controller's first position write.
    if slot[1] != 2:
        if kind in (SHIELD, DISK, PIECE) and not slot[1]:
            fields['position'] = (None, actor['position'])
        return fields
    if kind != PIECE:
        health = actor.get('health')
        if kind == SHIELD:
            # A shield resets sprite HP after a hit. Its own controller tracks the native HP.
            health = control['health'] << 16 if type(control.get('health')) is int else None
        fields['health'] = ((slot[39] & 127) << 16, health)
    if kind not in (PIECE, ROBOT):
        fields['action'] = (slot[2], control.get('state'))
    if kind not in (PIECE, DISK):
        fields['step'] = (slot[3], control.get('step'))
    if kind in (SHIELD, DISK, PIECE):
        fields['owner'] = (word(slot, 0x37), control.get('owner'))
    if kind == DISK_BOY:
        fields.update(proximityBand=(slot[0x34], control.get('proximityBand')),
                      shieldCondition=(slot[0x36], control.get('shieldCondition')),
                      shieldEnabled=(slot[0x37], flag_byte(control.get('shieldVisible'))),
                      diskOutstanding=(slot[0x38], flag_byte(control.get('diskOutstanding'))))
        if slot[2] == 2:
            fields['timer'] = (slot[0x35], control.get('timer'))
    elif kind == DISK:
        fields['lifetime'] = (slot[0x3A], control.get('lifetime'))
        if slot[2] == 4:
            fields['wait'] = (slot[0x39], control.get('wait'))
    elif kind == ROBOT:
        fields.update(layer=(slot[0x36], control.get('layer')),
                      flicker=(slot[0x37], flag_byte(control.get('hidden'))))
        if slot[3] in (2, 4):
            fields['spawnIndex'] = (slot[0x34], control.get('spawnIndex'))
        if slot[3] == 0 and slot[0x36]:
            fields['repairDelay'] = (slot[0x33], control.get('remaining'))
    elif kind == PIECE:
        fields.update(subtype=(slot[11], control.get('subtype')), arrivals=(slot[0x39], control.get('arrivals')))
    cursor = control.get('animation') or {}
    fields.update(velocity=velocity(actor, slot), facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                  animationRemaining=(slot[19], cursor.get('remaining')),
                  animationFlags=(slot[15], cursor.get('flags')),
                  animationFrame=(slot[23] & 127, cursor.get('frame')),
                  animationScript=(word(slot, 20), cursor.get('scriptAddress')))
    return fields


def measurements(pool, actor, slot):
    kind = actor['type']
    details = actor.get('nativeActor') or {}
    control = details.get('controller') or {}
    if pool == 'event':
        return event(actor, slot, details)
    if kind in (DISK_BOY, SHIELD, DISK, HANGING, ROBOT, PIECE):
        return linked_controller(actor, slot, details, control)
    if kind == PALETTE:
        return palette(actor, slot)
    fields = dict(position=position(actor, slot))
    if kind == TARGET:
        return fields
    # X2EnemyParityAudit. Routine zero is an allocation, not a live controller.
    # Health compares the entire managed fixed value against the native HP bits.
    if kind in (SCRIVER, ACLANDA, SHOT):
        fields['initialized'] = (slot[1] != 0, actor['state']['alive'] and not actor['state']['spawning'])
        if not slot[1]:
            return fields
        fields.update(velocity=velocity(actor, slot), health=((slot[39] & 127) << 16, actor.get('health')),
                      routine=(slot[1], control.get('mode' if kind == SCRIVER else 'routine')))
        if kind == SCRIVER:
            fields.update(substate=(slot[2], control.get('substate')),
                          idle=(slot[54], control.get('idleTimer')),
                          facingClock=(slot[51], control.get('facingClock')),
                          canFace=(slot[52], control.get('canFace')),
                          tipContact=(slot[55], flag_byte(control.get('drillTipContact'))),
                          collisionDefinition=(word(slot, 32), control.get('collisionDefinition')))
        elif kind == ACLANDA:
            fields.update(attack=(slot[2], control.get('attack')),
                          substate=(slot[3], control.get('substate')),
                          part=(slot[11] & 15, control.get('part')))
            if slot[11] & 15 == 0:
                fields.update(timer=(slot[51], control.get('timer')),
                              headLost=(slot[53], flag_byte(control.get('headLost'))))
        else:
            fields.update(timer=(slot[55], control.get('timer')),
                          flash=(slot[58], control.get('flashRemaining')))
    elif kind in BUSTER_SELECTORS:
        # X2WeaponParityAudit excludes the uninitialized full-charge fields.
        fields.update(routine=(slot[1], control.get('routine')), state=(slot[2], control.get('state')),
                      substate=(slot[3], control.get('substate')), pose=(slot[60], control.get('poseIndex')))
        if slot[10] != 3 or (slot[1] == 2 and slot[2] == 2 and slot[3] != 0 and
                             control.get('routine') == control.get('state') == 2 and control.get('substate')):
            fields['velocity'] = velocity(actor, slot)
    elif pool == 'effect':
        # X2SmallObjectParityAudit establishes the draw request only for these adapters.
        fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'])
        if kind == DEBRIS:
            fields['counter'] = (slot[16], control.get('counter'))
        if kind in (DEBRIS, GAMEPLAY + 'NativeDashDust'):
            fields['velocity'] = velocity(actor, slot)
        if kind in (GAMEPLAY + 'NativeImpactSpark', SPARK):
            fields['producer'] = (word(slot, 26), details.get('producer'))
    else:
        # Roster and projectile IDs alone do not identify a class-specific state layout.
        return fields
    fields['facingRight'] = (bool(slot[17] & 64), details.get('facingRight'))
    if kind not in BUSTER_SELECTORS or control.get('animationScript'):
        fields.update(animation(slot, control))
    return fields
