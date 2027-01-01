"""X3 USA actor diagnostics for the reviewed low-WRAM dispatchers.

An address and dispatcher can be shared by different variants and lifetimes.
Only compare registers whose meaning is known for the particular controller.
"""
import movie_scene_armor_x3 as armor
import movie_scene_ready as ready
from movie_scene_actor_fields import palette, position, velocity
from movie_scene_arm_orb_x3 import ORB, ORB_TRAIL, reader_selector, related_measurements as orb_measurements
from movie_scene_event_links import marker as source_marker


# x3-pool-f8a4-00.md and test_x3_vehicle_controls.py document the first
# three ranges. Keep these in the census even without a managed owner.
# CameraEventSpawner.X3EnemySlots, X3WeaponPool, SnesObjectPoolController,
# X3SmallEffectImport and x3-event-dispatch.md establish the subsequent
# ranges. $0D18 is an enemy slot. All range ends are exclusive.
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
ENEMY = 'XSharp.Enemies.X3.'
EFFECT = ENTITIES + 'Effects.'
WEAPON = ENTITIES + 'Weapons.'
PALETTE = ENTITIES + 'Logical.PaletteAnimation'
LIFT = ENTITIES + 'Objects.VerticalLift'
HEART_TANK = ENTITIES + 'Items.HeartTank'
GRAVITY_PLATFORM = ENTITIES + 'Objects.X3GravityWellPlatform'
MOTOR = EFFECT + 'VerticalLiftMotor'
TREAD = ENEMY + 'Caterkiller+TreadRecord'
CAPSULE_WINDOW = ENTITIES + 'HUD.X3CapsuleDialogueHUD'
CAPSULE = ENTITIES + 'Objects.ArmorCapsule'
HOLOGRAM = EFFECT + 'X3ArmorCapsuleHologramEffect'
CAPSULE_STATES = {
    CAPSULE: {(2, 2, 0): 'Idle', (2, 2, 1): 'Idle', (2, 4, 0): 'WaitForCamera', (2, 4, 2): 'OpeningStart',
              (2, 4, 4): 'Opening', (2, 6, 0): 'Open', (2, 6, 1): 'Open'},
    HOLOGRAM: {(2, 0, 0): 'MaterializeStart', (2, 0, 1): 'Materialize', (2, 2, 0): 'WaitForDialogue',
               (2, 2, 2): 'SpeakingFirst', (2, 2, 4): 'ExtensionDecision', (2, 4, 0): 'DematerializeStart',
               (2, 4, 1): 'Dematerialize', (4, 4, 1): 'Retire'}
}
LOCK = ENTITIES + 'Triggers.CameraLockTrigger'
CROSSING = ENTITIES + 'Triggers.ChangeDynamicPropertyTrigger'
SCROLL = ENTITIES + 'Triggers.BackgroundScrollTrigger'
FROST = WEAPON + 'X3FrostShieldWeapon'
DRILL = WEAPON + 'X3TornadoFangWeapon'
CROSS = WEAPON + 'X3CrossShotWeapon'
BUSTER = WEAPON + 'NativeX3Buster'
TRAIL = EFFECT + 'X3BusterTrailEffect'
IMPACT = EFFECT + 'X3WeaponImpact'
DASH_DUST = EFFECT + 'X3DashDust'
WALL_DUST = EFFECT + 'X3WallSlideDust'
WALL_FLASH = EFFECT + 'X3WallKickFlash'
DASH_SPARK = EFFECT + 'X3GroundDashSpark'
AIR_SPARK = EFFECT + 'X3AirDashSpark'
UP_SPARK = EFFECT + 'X3UpwardDashSpark'
RECOIL_SPARK = EFFECT + 'X3RecoilSpark'
# Dispatcher, subtype after setup, sheet. The two wall requests clear
# +0B at setup and keep distinct scripts on the same sheet.
MOVEMENT_EFFECTS = {
    DASH_DUST: (0x31, 0, 0x17),
    WALL_DUST: (0x10, 0, 0x17),
    WALL_FLASH: (0x10, 0, 0x17),
    DASH_SPARK: (0x0B, 1, 0x60),
    AIR_SPARK: (0x0B, 2, 0x60),
    UP_SPARK: (0x0B, 3, 0x39),
    RECOIL_SPARK: (0x0B, 0, 0x60),
}
DUST_CELLS = {0: 3, 4: 4, 9: 5, 14: 6, 17: 7, 20: 31}
CRAB = ENEMY + 'Crablaster'
SPARK = ENEMY + 'CrablasterShot'
GUNS = (ENEMY + 'HeadGunner', ENEMY + 'HeadGunnerCustomer')
SENSOR = ENEMY + 'Trapper'
SHARDS = (ENEMY + 'CrablasterShellPiece', ENEMY + 'EarthCommanderFragment',
          ENEMY + 'CaterkillerFragment', ENEMY + 'HeadGunnerFragment', ENEMY + 'MetaCapsuleFragment')

# Body IDs follow the reviewed x3-actor-* reports. The independently
# dispatched shots use their INativeProjectileContact.NativeProjectileId.
STATIC = {
    'enemy': {CAPSULE: 0x4D, HOLOGRAM: 0x5C,
              ENEMY + 'DrillWaying': 0x2B, ENEMY + 'HellCrusher': 0x30, ENEMY + 'HellCrusherPart': 0x30,
              ENEMY + 'EarthCommander': 6, ENEMY + 'Caterkiller': 0x0B, CRAB: 0x11,
              ENEMY + 'MetaCapsule': 0x16, **dict.fromkeys(GUNS, 0x18), LIFT: 0x26,
              ENEMY + 'WallShock': 0x32, GRAVITY_PLATFORM: 0x37, SENSOR: 0x3D},
    'projectile': {ENEMY + 'DrillWayingPart': 0x14, ENEMY + 'HellCrusherDrill': 0x2F,
                   ENEMY + 'EarthCommanderRotor': 3, ENEMY + 'EarthCommanderArc': 4,
                   ENEMY + 'CaterkillerShot': 5, SPARK: 9, ENEMY + 'MetaCapsuleShot': 0x0A,
                   ENEMY + 'HeadGunnerShot': 0x0B},
    'weapon': {ORB: 0x1D},
    'stage': {HEART_TANK: 0x0B, ENTITIES + 'Items.SmallAmmoRecover': 1, ENTITIES + 'Items.BigAmmoRecover': 1,
              ENTITIES + 'Items.SmallHealthRecover': 2, ENTITIES + 'Items.BigHealthRecover': 2},
    'effect': {ENEMY + 'HellCrusherLink': 0x35, EFFECT + 'X3SmallExplosionEffect': 2, IMPACT: 9,
               EFFECT + 'X3WaterSplash': 0x0C,
               **{kind: code for kind, (code, _, _) in MOVEMENT_EFFECTS.items()},
               EFFECT + 'X3DrillDebris': 0x10, EFFECT + 'CurrentParticle': 0x10,
               EFFECT + 'X3FrostTrail': 0x10, ENEMY + 'X3MovementTrail': 0x10,
               ENEMY + 'MetaCapsuleMount': 0x16, MOTOR: 0x1E, **dict.fromkeys(SHARDS, 0x2B),
               ENEMY + 'TrapperLight': 0x2D, PALETTE: 0x33, TRAIL: 0x34, EFFECT + 'X3FrostFragment': 0x37},
    'event': {LOCK: 0, SCROLL: 4}
}

CHARGE = EFFECT + 'ChargingEffect'

DYNAMIC = {
    ('pool0B48', CHARGE): (1,),
    ('effect', TREAD): (0x27,),
    ('effect', CAPSULE_WINDOW): (0x2A,),
    ('event', CROSSING): range(0x15, 0x1B),
    ('weapon', BUSTER): (0, 1, 3, 6),
    ('weapon', CROSS): (0x1F, 0x20),
    ('weapon', DRILL): (0x0E, 0x17),
    ('weapon', FROST): (0x0D, 0x16, 0x21),
}


def dispatch(pool, actor):
    kind = actor['type']
    if pool == 'effect' and kind == ready.TYPES['x3']:
        return 0x0A
    if pool == 'pool0AE8' and kind == armor.FOLLOWER:
        selector = (actor.get('nativeActor') or {}).get('dispatch')
        return 0 if type(selector) is int and selector == 0 else None
    if pool == 'effect' and kind == ORB_TRAIL:
        return reader_selector(actor)
    if kind in STATIC.get(pool, {}):
        expected = STATIC[pool][kind]
        if kind == ORB:
            # Older traces can lack the projection. Never override an explicit conflicting ID.
            declared = (actor.get('nativeActor') or {}).get('dispatch', expected)
            if type(declared) is not int or declared != expected:
                return None
        return expected
    selector = (actor.get('nativeActor') or {}).get('dispatch')
    if type(selector) is int and selector in DYNAMIC.get((pool, kind), ()):
        return selector
    return None


def word(slot, offset):
    return int.from_bytes(slot[offset:offset+2], 'little')


def lock_marker(memory, address):
    # $03:DD89 caches the rectangle pointer. $03:DDF3 leaves the
    # vertical margins on success. +0C still identifies the placement.
    slot = memory[address:address+16]
    top = word(memory, 0x1E60)
    if (slot[:4] != bytes((1, 2, 0, 0)) or slot[10] != 0 or not 0xE1EF <= word(slot, 4) < 0xF2CC
            or word(slot, 6) != (top + 320) & 65535 or word(slot, 8) != (top - 64) & 65535):
        return None
    link = word(slot, 12)
    # An unlinked second slot can still claim the same placement.
    for other in range(0x1D18, 0x1E18, 16):
        if other != address and memory[other] and word(memory, other + 12) == link:
            return None
    return source_marker('X3', memory[0x1FAE], link, 2, 0, slot[11])


def related_measurements(pool, actor, address, memory, links):
    if pool == 'event' and actor['type'] == LOCK and memory[address+1] == 2:
        return dict(marker=(lock_marker(memory, address), actor['position']))
    return orb_measurements(pool, actor, address, memory, links)


def event(actor, slot, details):
    # x3-event-00.md: the cached rectangle and retirement scratch overwrite
    # both marker words. x3-event-04.md and x3-event-14.md retain the marker.
    kind = actor['type']
    marker = None if kind == LOCK and slot[1] else [word(slot, i) << 16 for i in (5, 8)]
    fields = dict(marker=(marker, actor['position']))
    if kind in (CROSSING, SCROLL):
        fields['side'] = (slot[2] if slot[1] == 2 else None, details.get('side'))
    if kind == CROSSING:
        fields.update(forward=(slot[11] & 15, details.get('forward')),
                      backward=(slot[11] >> 4, details.get('backward')))
    return fields


def image(actor, details, sequences=('Original',)):
    # These adapters set a single frame by native image number and stop
    # the atlas clock. Never substitute its timer for the controller clock.
    if 'animationFrame' in details:
        return details['animationFrame']
    animation = actor.get('animation') or {}
    if animation.get('sequence') in sequences:
        return animation.get('frame')
    return None


def script(slot, details):
    return dict(animationRemaining=(slot[19], details.get('animationRemaining')),
                animationScript=(word(slot, 20), details.get('animationScript')),
                animationFlags=(slot[15], details.get('animationFlags')))


def weapon(actor, slot, details):
    kind = actor['type']
    fields = dict(velocity=velocity(actor, slot))
    if kind in (BUSTER, FROST, DRILL):
        fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'])
    if kind in (BUSTER, ORB, CROSS):
        control = details.get('controller') or {}
        fields.update(routine=(slot[1], control.get('routine')), state=(slot[2], control.get('state')))
        if kind != CROSS:
            fields['substate'] = (slot[3], control.get('substate'))
        if kind == BUSTER:
            fields['queue'] = (slot[18], details.get('queue'))
        else:
            fields.update(variant=(slot[11], control.get('variant')), damageFlags=(slot[48], control.get('damageFlags')))
        if kind == ORB:
            # x3-pool-f7a8-1d.md. The core and orbiters share +38.
            fields.update(renderClass=(slot[18], control.get('renderClass')), sheet=(slot[22], control.get('sheet')))
            variant = control.get('variant')
            clock = control if type(variant) is int and variant == slot[11] and variant <= 3 else {}
            if slot[11]:
                fields.update(patternTimer=(slot[56], clock.get('patternTimer')),
                              patternIndex=(slot[55], clock.get('patternIndex')))
            else:
                fields['accelerationTimer'] = (slot[56], clock.get('accelerationTimer'))
        elif kind == CROSS:
            fields['timer'] = (slot[55], control.get('timer'))
        # A buster can be in preparation with no animation yet.
        if control.get('animationScript'):
            fields.update(script(slot, control))
            fields['animationFrame'] = (slot[23] & 127, control.get('animationFrame'))
        return fields

    fields['animationFrame'] = (slot[23] & 127, image(actor, details))
    if kind == FROST:
        # $01:BC09 decrements the held shield's word. Ordinary ice and
        # the $21 child only use a byte. The water float also uses DEC.b.
        timer = word(slot, 58) if slot[10] == 0x16 and slot[2] != 10 else slot[58]
        fields.update(routine=(slot[1], details.get('routine')), phase=(slot[2], details.get('phase')),
                      timer=(timer, details.get('timer')),
                      animationRemaining=(slot[19], details.get('animationRemaining')))
    elif kind == DRILL:
        if slot[10] == 0x17:
            # The charge projects a direct image. Its retained script
            # registers need not describe that image (x3-tornado-fang.md).
            fields.update(age=(slot[55], details.get('age')),
                          contacts=(slot[59], details.get('contacts')),
                          graphicsClock=(slot[58], details.get('graphicsClock')))
        else:
            # $01:AADE advances +03 by one. $01:AB9D..ABA7 computes
            # the five-byte displacement in scratch $0000 only.
            row = details.get('motionRow')
            if type(row) is not int:
                row = None
            fields.update(phase=(slot[2], details.get('phase')), admission=(slot[58], details.get('admission')),
                          motionRow=(slot[3], row),
                          motionOffset=(slot[3] * 5 & 255, row * 5 & 255 if row is not None else None),
                          motionTimer=(slot[59], details.get('motionTimer')), timer=(slot[55], details.get('timer')),
                          contactsRemaining=(slot[39], details.get('contactsRemaining')),
                          disabled=(slot[48], details.get('disabled')),
                          animationRemaining=(slot[19], details.get('animationRemaining')),
                          animationScript=(word(slot, 20), details.get('animationScript')))
    return fields


def movement_effect(kind, actor, slot, details):
    _, subtype, sheet = MOVEMENT_EFFECTS[kind]
    fields = dict(subtype=(slot[11], subtype), sheet=(slot[22], sheet),
                  drawRequested=(bool(slot[14] & 128), actor['visible']))
    if kind in (WALL_DUST, DASH_DUST):
        # X3WallSlideDust.FrameAt selects one atlas entry per native image.
        # Stationary wall dust can retain motion from the old occupant.
        frame = image(actor, details, ('WallSlideEffect',))
        current = DUST_CELLS.get(frame) if type(frame) is int else None
        if kind == DASH_DUST:
            fields['velocity'] = velocity(actor, slot)
    else:
        # The recoil visual is part of the player's atlas. Its own slot
        # clock is unavailable in traces that predate the projection.
        current = image(actor, details, ('WallKickEffect',)) if kind == WALL_FLASH else details.get('animationFrame')
        fields.update(animationRemaining=(slot[19], details.get('animationRemaining')),
                      animationScript=(word(slot, 20), details.get('animationScript')))
    fields['animationFrame'] = (slot[23] & 127, current)
    return fields


def effect(actor, slot, details):
    kind = actor['type']
    if kind in MOVEMENT_EFFECTS:
        return movement_effect(kind, actor, slot, details)
    if kind == TREAD:
        # $07:A585 links the belt to the body. $02:F957 copies only its
        # integer position. The belt has a separate hold and retirement.
        return dict(routine=(slot[1], details.get('mode')), command=(slot[2], details.get('command')),
                    ownerSlot=(word(slot, 26), details.get('ownerSlot')), queue=(slot[18], details.get('group')),
                    drawRequested=(bool(slot[14] & 128), details.get('submitted')),
                    animationFrame=(slot[23] & 127, details.get('image')),
                    animationRemaining=(slot[19], details.get('ticks')))
    if kind == IMPACT:
        # $01:F4DE. Atlas indices 0..6 expand three images. The last
        # image retires with one script tick left, so the atlas timer
        # cannot be substituted for the native countdown.
        animation = actor.get('animation') or {}
        cell = animation.get('cell') if animation.get('sequence') == 'Impact' else None
        return dict(subtype=(slot[11], 1), sheet=(slot[22], 0x17), queue=(slot[18], details.get('queue')),
                    drawRequested=(bool(slot[14] & 128), actor['visible']), animationFrame=(slot[23] & 127, cell))
    fields = {}
    # extract_x23_movie_checks.py checks the shatter motion, flicker, and
    # detached trail. X3SmallEffectImport restores the motor's separate clock.
    if kind in SHARDS or kind in (TRAIL, EFFECT + 'X3FrostFragment', EFFECT + 'CurrentParticle'):
        fields['velocity'] = velocity(actor, slot)
    if kind in SHARDS or kind in (MOTOR, EFFECT + 'X3FrostFragment', EFFECT + 'X3FrostTrail',
                                  EFFECT + 'CurrentParticle', EFFECT + 'X3WaterSplash'):
        fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'])
    if kind == TRAIL:
        # X3BusterTrailEffect.Sync uses native image minus twelve.
        frame = image(actor, details, ('Trail',))
        fields.update(ordinal=(slot[11], details.get('ordinal')),
                      animationFrame=(slot[23] & 127, frame + 12 if type(frame) is int else None))
    elif kind == MOTOR:
        fields.update(queue=(slot[18], details.get('queue')),
                      animationFrame=(slot[23] & 127, details.get('animationFrame')),
                      animationRemaining=(slot[19], details.get('animationRemaining')))
    elif kind in SHARDS or kind in (EFFECT + 'X3FrostFragment', EFFECT + 'X3DrillDebris',
                                    EFFECT + 'X3FrostTrail', ENEMY + 'MetaCapsuleMount', ENEMY + 'TrapperLight'):
        fields['animationFrame'] = (slot[23] & 127, image(actor, details))
    if kind == EFFECT + 'X3FrostTrail':
        fields.update(queue=(slot[18], details.get('queue')),
                      animationRemaining=(slot[19], details.get('animationRemaining')))
    # Several unrelated effects use $10. Report a different sheet separately.
    if slot[10] == 0x10:
        sheet = {EFFECT + 'CurrentParticle': 0x1A, EFFECT + 'X3DrillDebris': 0x13,
                 EFFECT + 'X3FrostTrail': 0x10, ENEMY + 'X3MovementTrail': 0x17}
        fields['sheet'] = (slot[22], sheet.get(kind))
    return fields


def body(actor, slot, details):
    kind = actor['type']
    if kind in CAPSULE_STATES:
        command = tuple(slot[1:4])
        fields = dict(queue=(slot[18], details.get('queue')),
                      capsulePhase=(CAPSULE_STATES[kind].get(command), details.get('capsulePhase')),
                      drawRequested=(bool(slot[14] & 128), actor['visible']))
        # Each actor's first visit selects the OBJ attributes. The script
        # starts one visit later. Hologram blink suppresses only the draw.
        if command != ((2, 2, 0) if kind == CAPSULE else (2, 0, 0)):
            fields.update(animationFrame=(slot[23] & 127, details.get('animationFrame')),
                          animationRemaining=(slot[19], details.get('animationRemaining')),
                          animationFlags=(slot[15], details.get('animationFlags')))
        return fields
    if kind == GRAVITY_PLATFORM:
        # $01:CC5E advances the light even when the deck is offscreen.
        # The sheet at +16 is independent of the animation flags.
        values = dict(velocity=velocity(actor, slot))
        if 'animationCursor' in details:
            values.update(drawRequested=(bool(slot[14] & 128), actor['visible']),
                          animationCursor=(word(slot, 20), details.get('animationCursor')),
                          animationRemaining=(slot[19], details.get('animationRemaining')),
                          animationFrame=(slot[23] & 127, details.get('animationFrame')))
        return values
    if kind == LIFT:
        fields = dict(queue=(slot[18], details.get('queue')),
                      animationFrame=(slot[23] & 127, image(actor, details, ('Wide', 'Narrow'))))
        # X3LiftStart: routine four no longer encodes the travel phase.
        if slot[1] == 2 and slot[2] in (0, 2, 4):
            travel = details.get('travel')
            returning = (slot[53] != 0) != (travel > 0) if type(travel) is int else None
            fields.update(inTransit=(slot[2] != 4, details.get('inTransit')),
                          returning=(returning, details.get('returning')), delay=(slot[54], details.get('delay')))
        return fields

    fields = dict(animationFrame=(slot[23] & 127, image(actor, details)))
    # The dispatcher clears bit 7 before each actor visit. A skipped draw
    # can still leave bit 0 set for contact (x3-actor-meta-capsule.md).
    if kind in (ENEMY + 'EarthCommanderArc', ENEMY + 'MetaCapsuleShot', ENEMY + 'WallShock', SPARK):
        fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'])
    if kind in (CRAB, SENSOR, SPARK, ENEMY + 'Caterkiller', ENEMY + 'EarthCommander', ENEMY + 'WallShock',
                ENEMY + 'MetaCapsule', ENEMY + 'MetaCapsuleShot', ENEMY + 'EarthCommanderRotor',
                ENEMY + 'EarthCommanderArc') or kind in GUNS:
        fields['health'] = ((slot[39] & 127) << 16, actor.get('health'))
    if kind in (ENEMY + 'EarthCommander', ENEMY + 'EarthCommanderArc',
                ENEMY + 'MetaCapsuleShot', ENEMY + 'HeadGunnerShot',
                ENEMY + 'CaterkillerShot') or kind == SPARK and slot[11] == 0:
        fields['velocity'] = velocity(actor, slot)
    if kind in (ENEMY + 'WallShock', ENEMY + 'Caterkiller'):
        # Vertical movement only. The horizontal word can be stale.
        native, managed = velocity(actor, slot)
        fields['velocityY'] = (native[1], managed[1] if isinstance(managed, list) and len(managed) == 2 else None)
    if kind in (CRAB, SENSOR, SPARK):
        fields.update(script(slot, details))
    if kind == SPARK:
        fields['variant'] = (slot[11], details.get('variant'))
    if kind in GUNS:
        fields.update(customer=(bool(slot[11] & 128), details.get('isCustom')),
                      animationRemaining=(slot[19], details.get('animationRemaining')),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')))
    # +2 is an action only in the main dispatch, not the exit reason.
    if slot[1] == 2 and (kind in GUNS or kind in (CRAB, SENSOR)):
        # These three bodies use X3EnemyVisibility.BeginRetirement. Their
        # controller's submission flag is separate from Sprite.Visible.
        fields['drawRequested'] = (bool(slot[14] & 128), details.get('submitted'))
        fields['action'] = (slot[2], details.get('action'))
        if kind == CRAB:
            fields.update(attackTicks=(slot[55], details.get('attackTicks')),
                          shellBroken=(bool(slot[58]), details.get('shellBroken')),
                          ceilingMounted=(bool(slot[11] & 128), details.get('ceilingMounted')))
        elif kind == SENSOR:
            fields.update(scanTicks=(slot[52], details.get('scanTicks')),
                          scanAngle=(slot[53], details.get('scanAngle')))
        else:
            fields['attackTicks'] = (slot[53], details.get('attackTicks'))
    return fields


def measurements(pool, actor, slot):
    if pool == 'effect' and slot[10] == 0x0A and actor['type'] == ready.TYPES['x3']:
        return ready.measurements(actor, slot)
    if pool == 'pool0AE8' and actor['type'] == armor.FOLLOWER:
        return armor.measurements(actor, slot)
    details = actor.get('nativeActor') or {}
    if actor['type'] == CAPSULE_WINDOW:
        # $02:F9E3 dispatches the window from +01/+02. Its geometry
        # lives at +1A/+1B. +04 and +07 are unrelated retained bytes.
        phases = {(0, 0): 'WaitForFont', (0, 2): 'WaitForPaletteBackup', (0, 4): 'Initialize',
                  (1, 0): 'Opening', (1, 2): 'WaitForText', (1, 4): 'Closing', (1, 6): 'Cleanup'}
        window = dict(windowPhase=(phases.get((slot[1], slot[2])), details.get('windowPhase')))
        if slot[1]:
            window.update(halfWidth=(slot[26], details.get('halfWidth')),
                          halfHeight=(slot[27], details.get('halfHeight')))
        return window
    if pool == 'event':
        return event(actor, slot, details)
    if actor['type'] == PALETTE:
        fields = palette(actor, slot)
        # $00:CE33 borrows +$0B for a menu selector while +$01 is one.
        # The stage program resumes from the saved record at $00:CB54.
        overlay = (actor.get('nativeActor') or {}).get('pauseSelector')
        if slot[1] == 1 or overlay is not None:
            fields['pauseOverlay'] = (slot[1] == 1, overlay is not None)
        if slot[1] == 1:
            target, _ = fields.pop('paletteProgram')
            fields['pauseSelector'] = (target, overlay)
        return fields
    if actor['type'] == ORB_TRAIL:
        # Even the sampled coordinates require a verified producer and subtype.
        return {}
    fields = dict(position=position(actor, slot))
    # A fresh allocation may expose the previous owner's health, motion
    # and animation registers. Position is still compared at admission.
    if not slot[1] or actor['state']['spawning']:
        return fields
    if pool == 'pool0B48' and actor['type'] == CHARGE:
        # $01:8554 copies X and Y before terrain. Its own slot supplies
        # fractions, a 22-cell script and the previous weapon sample.
        fields.update(particleStage=(slot[22] - 0x6E, details.get('particleStage')),
                      particleImage=(slot[23] & 127, details.get('particleImage')),
                      animationScript=(word(slot, 20), details.get('animationScript')),
                      animationRemaining=(slot[19], details.get('animationRemaining')),
                      drawFlags=(slot[16], details.get('drawFlags')),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                      queue=(slot[18], details.get('queue')),
                      drawRequested=(bool(slot[14] & 128), actor['visible']),
                      chargeSample=(slot[30], details.get('chargeSample')),
                      weapon=(slot[31], details.get('weapon')))
    elif pool == 'weapon':
        fields.update(weapon(actor, slot, details))
    elif pool == 'effect':
        fields.update(effect(actor, slot, details))
    elif pool == 'stage' and actor['type'] == HEART_TANK:
        # $01:E884 selects $38. The four images in the shared HeartTank
        # sequence each span eleven expanded engine frames. +02 stays
        # at six after the pickup, including the final cleanup visit.
        pose = actor.get('animation') or {}
        if pose.get('sequence') != 'HeartTank':
            pose = {}
        frame = pose.get('frame')
        fields.update(velocity=velocity(actor, slot), drawRequested=(bool(slot[14] & 128), actor['visible']),
                      animationFrame=(slot[23] & 127, frame // 11 if type(frame) is int else None),
                      animationRemaining=(slot[19], pose.get('timer')),
                      queue=(slot[18], details.get('queue')), collected=(slot[2] == 6, details.get('collected')))
    elif pool == 'stage':
        # x3-pool-f49b-01.md and x3-shared-01d6cc.md. +0B bit seven
        # suppresses launch. Its low bits alone determine pickup size.
        large = actor['type'] in (ENTITIES + 'Items.BigAmmoRecover', ENTITIES + 'Items.BigHealthRecover')
        fields.update(velocity=velocity(actor, slot), drawRequested=(bool(slot[14] & 128), actor['visible']),
                      large=((slot[11] & 127) == 0, large))
    elif pool in ('enemy', 'projectile'):
        fields.update(body(actor, slot, details))
    return fields
