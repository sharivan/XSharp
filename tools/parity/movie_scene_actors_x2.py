"""X2 USA. Reviewed projections from X2SceneMemory and the three XSharp.MovieParity audits."""
from movie_scene_actor_fields import palette, position, velocity
from movie_scene_strike_chain_x2 import (HOOK, LINK, hook_selector, strike_chain,
                                         related_measurements as related_measurements)
import movie_scene_armor_x2 as armor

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
BIG_HEALTH = ENTITIES + 'Items.BigHealthRecover'
SMALL_HEALTH = ENTITIES + 'Items.SmallHealthRecover'
VERTICAL_DOOR = ENTITIES + 'Objects.X2VerticalDoor'
SINKING_PLATFORM = ENTITIES + 'Objects.X2SinkingPlatform'
DOOR_PHASES = {0: 'Pending', 2: 'Contact', 4: 'Opening', 6: 'Crossing', 8: 'Closing', 12: 'Inactive'}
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
SUPPORT = X2 + 'HangedReploidSupport'
ROBOT = X2 + 'GarakutaRobot'
PIECE = X2 + 'GarakutaPiece'
GAMEPLAY = 'XSharp.Gameplay.X2.'
WEATHER = GAMEPLAY + 'WeatherSelectionController'
WIND = X2 + 'X2WeatherHelper'
OBSERVER = X2 + 'X2RightodObserver'
LIGHTNING = X2 + 'X2RightodLightning'
VOLCANO_TRANSFER = X2 + 'X2VolcanoTransfer'
BEETRON = X2 + 'Beetron'
BEETRON_LINK = X2 + 'X2BeetronCompanion'
BUSTER = GAMEPLAY + 'NativeBuster'
LEMON = ENTITIES + 'Weapons.BusterLemon'
CHARGE = ENTITIES + 'Weapons.X2StoredBuster'
CHARGE_PARTICLE = ENTITIES + 'Effects.ChargingEffect'
SPARK = ENTITIES + 'Effects.X2LemonImpact'
BUSTER_SELECTORS = {BUSTER: (0, 1, 3, 6), LEMON: (0, 6), CHARGE: (1, 3)}
STATIC = {
    'pool0B48': {CHARGE_PARTICLE: 1, LINK: 3},
    'enemy': {SCRIVER: 9, ACLANDA: 0x5B, DISK_BOY: 0x49, SHIELD: 0x4A, HANGING: 0x11, ROBOT: 0x16,
              LIGHTNING: 0x2B},
    'projectile': {SHOT: 0x29, DISK: 0x20, PIECE: 4, WIND: 0x19},
    'stage': {BIG_HEALTH: 2, SMALL_HEALTH: 2, VERTICAL_DOOR: 7, SINKING_PLATFORM: 0x12},
    'effect': {BEETRON_LINK: 0x10, PALETTE: 0x33, TARGET: 0x3B, WEATHER: 0x19, OBSERVER: 0x21,
               'XSharp.Enemies.X2.X2EnemyExplosion': 2, SUPPORT: 0x0F,
               GAMEPLAY+'NativeWallSlideDust': 0x10, GAMEPLAY+'NativeWallKickDust': 0x10,
               GAMEPLAY+'NativeDashDust': 0x31, GAMEPLAY+'NativeDashSpark': 0x0B,
               GAMEPLAY+'NativeImpactSpark': 9, SPARK: 9},
    'event': {LOCK: 0, PALETTE: 0x12},
}


def dispatch(pool, actor):
    """Use a reviewed adapter or the original X2 roster ID. Do not infer IDs from slot contents."""
    kind = actor['type']
    if pool == 'pool0AE8' and kind == armor.FOLLOWER:
        selector = (actor.get('nativeActor') or {}).get('dispatch')
        return 0 if type(selector) is int and selector == 0 else None
    if kind in STATIC.get(pool, {}):
        return STATIC[pool][kind]
    details = actor.get('nativeActor') or {}
    if kind in (HOOK, LINK):
        return hook_selector(details) if pool == 'weapon' and kind == HOOK else None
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
    # $01:BE59 installs the one-way link only after the small-slot
    # request succeeds. Action zero can retain an unrelated old value.
    if kind == HANGING and slot[2] in (2, 4, 6, 8):
        fields['support'] = (word(slot, 0x36), control.get('support'))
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
    if pool == 'pool0AE8' and kind == armor.FOLLOWER:
        return armor.measurements(actor, slot)
    if pool == 'event':
        return event(actor, slot, details)
    if kind == BEETRON and slot[1] == 0 and slot[2] == 4:
        # $07:D170. The body waits with two independently allocated links.
        return dict(position=position(actor, slot), waiting=(True, control.get('waiting')),
                    firstLink=(word(slot, 0x36), control.get('firstLink')),
                    secondLink=(word(slot, 0x38), control.get('secondLink')),
                    health=((slot[39] & 127) << 16, actor.get('health')))
    if kind == BEETRON_LINK:
        fields = dict(position=position(actor, slot), tracking=(slot[3], flag_byte(control.get('tracking'))))
        if slot[1] == 1 and slot[2] == 12 and slot[3] == 0:
            fields.update(idleCell=(slot[23] & 127, control.get('cell')),
                          idleRemaining=(slot[19], control.get('remaining')))
        return fields
    if kind == VOLCANO_TRANSFER:
        # $01:ACB9. Pending duplicates retain the previous owner's timer.
        phase = {0: 'Pending', 2: 'Cycling', 4: 'Releasing'}.get(slot[1], slot[1])
        fields = dict(position=position(actor, slot), transferPhase=(phase, control.get('phase')))
        if slot[1] in (2, 4):
            fields.update(transferPage=(slot[23] & 127, control.get('page')),
                          transferRemaining=(slot[19], control.get('remaining')),
                          transferPending=(bool(slot[23] & 128), control.get('pending')))
        return fields
    # X2 US $02:C640 and $02:C866. The type-1 observer and type-3
    # lightning share a placement but have independent gates and lifetimes.
    if kind == OBSERVER:
        return dict(initialized=(slot[1] != 0, actor['state']['alive'] and not actor['state']['spawning']))
    if kind == LIGHTNING:
        waiting = slot[1] == 2 and slot[2] == 0 and slot[3] in (0, 2)
        return dict(lightningSkip=(slot[0x37], flag_byte(control.get('skipped'))),
                    lightningStep=(slot[3] if waiting else None, control.get('step')),
                    lightningWait=(slot[0x33] if waiting and slot[3] == 2 else None, control.get('remaining')))
    # X2 US $07:F6C9 and $08:FD4C. Both logical actors use selector
    # $19 in different pools. Neither uses its recycled position for motion.
    if kind == WEATHER:
        # Pending owners have no initialized queue. The candidate and $1F53
        # differ from the current queue code even when all three are known.
        state = details if slot[1] == 2 else {}
        return dict(weatherAction=(slot[2], state.get('action')),
                    weatherPhase=(slot[3], state.get('phase')),
                    weatherRegion=(slot[16], state.get('region')),
                    weatherTransition=(slot[30], state.get('transition')),
                    weatherHold=(slot[31], state.get('hold')))
    if kind == WIND:
        # This helper never switches to a +01 update routine.
        return dict(owner=(word(slot, 0x37), control.get('owner')),
                    response=(slot[0x28], control.get('response')))
    if kind in (HOOK, LINK):
        fields = strike_chain(actor, slot)
        if slot[1]:
            fields.update(animation(slot, control))
        return fields
    if kind in (DISK_BOY, SHIELD, DISK, HANGING, ROBOT, PIECE):
        return linked_controller(actor, slot, details, control)
    if kind == PALETTE:
        return palette(actor, slot)
    fields = dict(position=position(actor, slot))
    if kind == TARGET:
        return fields
    if pool == 'pool0B48' and kind == CHARGE_PARTICLE:
        # $2A:C16B steps the same 22-cell sequence on entry and promotion.
        # Read the actual rendered stage and cell independently of X's clock.
        fields.update(initialized=(slot[1] == 1, actor['state']['alive'] and not actor['state']['spawning']),
                      particleStage=(slot[22] - 0x6E, details.get('particleStage')),
                      particleImage=(slot[23] & 127, details.get('particleImage')),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')))
        return fields
    if pool == 'stage' and kind == SINKING_PLATFORM:
        # $02:DF75. Pending speed words belong to the previous owner.
        # The independent periodic countdown starts only on setup.
        phase = {0: 'Pending', 4: 'Releasing'}.get(slot[1], 'Unknown')
        if slot[1] == 2:
            phase = {0: 'Waiting', 2: 'Holding', 4: 'Descending'}.get(slot[2], 'Unknown')
        if slot[11]:
            phase = 'UnreviewedParameter'
        fields.update(phase=(phase, details.get('phase')), velocity=velocity(details, slot),
                      drawRequested=(bool(slot[14] & 128), details.get('drawRequested')))
        if slot[1] in (2, 4):
            fields['periodicTicks'] = (slot[47], details.get('periodicTicks'))
        return fields
    if pool == 'stage' and kind == VERTICAL_DOOR:
        # $01:DFB6 stores the original integer X in +1A. The next word
        # belongs to the previous occupant. Neither describes velocity.
        fields.update(phase=(DOOR_PHASES.get(slot[1], slot[1]), details.get('phase')),
                      startsBossBattle=(bool(slot[11] & 128), details.get('startsBossBattle')),
                      keepsSlotOffscreen=(slot[11] == 0x87, details.get('keepsSlotOffscreen')))
        return fields
    if pool == 'stage' and kind in (BIG_HEALTH, SMALL_HEALTH):
        # $01:D452 and D5A4 mask the placement bit. The slot retains its
        # position fractions and speed words even during allocation.
        small = bool(slot[11] & 127)
        fields.update(velocity=velocity(actor, slot), smallPickup=(small, kind == SMALL_HEALTH))
        hidden = actor['state'].get('hiddenNext')
        if slot[1] and type(hidden) is bool and type(actor['visible']) is bool:
            fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'] and not hidden)
        # The supported animation repeats its middle image. Its cursor
        # and two-visit countdown distinguish all eight ticks of the loop.
        cell, remainder = divmod(word(slot, 20) - (0xBB6F if small else 0xBB5C), 3)
        if slot[1] and slot[22] == 0x12 and not remainder and 0 <= cell <= 3 and slot[19] in (1, 2):
            pulse = actor.get('animation') or {}
            sequence = 'SmallHealthRecoverIdle' if kind == SMALL_HEALTH else 'BigHealthRecoverIdle'
            frame = pulse.get('frame') if pulse.get('sequence') == sequence else None
            fields['pulseFrame'] = ((2 * cell + 1 - slot[19]) % 8, frame)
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
        if kind == SUPPORT:
            # $01:ED04 stores the Y anchor where other effects store VX.
            fields.update(anchorY=(word(slot, 0x1A), control.get('anchorY')),
                          verticalStep=(word(slot, 0x1C), control.get('verticalStep')),
                          supportRemaining=(slot[0x1F], control.get('remaining')))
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
