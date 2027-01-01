"""X2 USA. Reviewed projections from X2SceneMemory and the three XSharp.MovieParity audits."""
from movie_scene_actor_fields import palette, position, velocity
import movie_scene_capsule_x2 as capsule
import movie_scene_crystal_hunter_x2 as crystal
from movie_scene_strike_chain_x2 import (HOOK, LINK, WEAPONS, hook_selector, linked_slot, strike_chain,
                                         related_measurements as strike_chain_measurements)
from movie_scene_event_links_x2 import life_marker, lock_marker
import movie_scene_armor_x2 as armor
import movie_scene_ready as ready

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
HEART_TANK = ENTITIES + 'Items.HeartTank'
LIFE_UP = ENTITIES + 'Items.LifeUp'
VERTICAL_DOOR = ENTITIES + 'Objects.X2VerticalDoor'
SINKING_PLATFORM = ENTITIES + 'Objects.X2SinkingPlatform'
DOOR_PHASES = {0: 'Pending', 2: 'Contact', 4: 'Opening', 6: 'Crossing', 8: 'Closing', 12: 'Inactive'}
PALETTE = ENTITIES + 'Logical.PaletteAnimation'
TARGET = ENTITIES + 'Logical.ItemTracerTarget'
LOCK = ENTITIES + 'Triggers.CameraLockTrigger'
CHECKPOINT = ENTITIES + 'Triggers.CheckpointTriggerOnce'
CROSSING = ENTITIES + 'Triggers.ChangeDynamicPropertyTrigger'
X2 = 'XSharp.Enemies.X2.'
SOLAR = X2 + 'SoleSolar'
SOLAR_LINK = X2 + 'SoleSolarLink'
SOLAR_SLOTS = range(0x1818, 0x1D18, 32)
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
RIGHTOD = X2 + 'Rightod'
LIGHTNING_TAIL = X2 + 'X2RightodTrail'
VOLCANO_TRANSFER = X2 + 'X2VolcanoTransfer'
MAGNETIC_TRANSFER = X2 + 'X2MagneticTransfer'
MAGNETIC_FIELD = ENTITIES + 'Logical.MagneticField'
MAGNETIC_SCRAP = ENTITIES + 'Effects.MagneticScrap'
BEETRON = X2 + 'Beetron'
BEETRON_LINK = X2 + 'X2BeetronCompanion'
TUBAMAIL = X2 + 'Tubamail'
TUBAMAIL_JET = X2 + 'TubamailLaunch'
TUBAMAIL_SMOKE = X2 + 'CannonDriverAmbient'
GAS_PIPE = X2 + 'GasPipe'
GAS_ACTION = {(0, 0): 'Waiting', (0, 2): 'Emitting', (2, 0): 'Igniting', (2, 2): 'Burning', (2, 4): 'Closing'}
SEA_BODY = X2 + 'SeaCanthller'
SEA_PART = X2 + 'SeaCanthllerPart'
BURNER = ENTITIES + 'Weapons.X2SpeedBurnerWeapon'
BUSTER = GAMEPLAY + 'NativeBuster'
LEMON = ENTITIES + 'Weapons.BusterLemon'
CHARGE = ENTITIES + 'Weapons.X2StoredBuster'
PURPLE = ENTITIES + 'Weapons.X2PurpleBuster'
ARM_TRAIL = ENTITIES + 'Effects.X2ArmTrailEffect'
CHARGE_PARTICLE = ENTITIES + 'Effects.ChargingEffect'
SPARK = ENTITIES + 'Effects.X2LemonImpact'
WATER_BAND = 'XSharp.Engine.X2WaterBand'
BREATH = ENTITIES + 'Effects.X3WaterSplash'
BUSTER_SELECTORS = {BUSTER: (0, 1, 3, 6), LEMON: (0, 6), CHARGE: (1, 3)}
STATIC = {
    'pool0B48': {CHARGE_PARTICLE: 1, LINK: 3},
    'enemy': {SCRIVER: 9, ACLANDA: 0x5B, DISK_BOY: 0x49, SHIELD: 0x4A, HANGING: 0x11, ROBOT: 0x16,
              LIGHTNING: 0x2B},
    'projectile': {SHOT: 0x29, DISK: 0x20, PIECE: 4, WIND: 0x19},
    'stage': {BIG_HEALTH: 2, SMALL_HEALTH: 2, HEART_TANK: 0x0B, VERTICAL_DOOR: 7, SINKING_PLATFORM: 0x12},
    'effect': {BEETRON_LINK: 0x10, PALETTE: 0x33, TARGET: 0x3B, WEATHER: 0x19, OBSERVER: 0x21,
               'XSharp.Enemies.X2.X2EnemyExplosion': 2, SUPPORT: 0x0F,
               GAMEPLAY+'NativeWallSlideDust': 0x10, GAMEPLAY+'NativeWallKickDust': 0x10,
               GAMEPLAY+'NativeDashDust': 0x31, GAMEPLAY+'NativeDashSpark': 0x0B,
               GAMEPLAY+'NativeImpactSpark': 9, SPARK: 9},
    'event': {LOCK: 0, CHECKPOINT: 0x0B, PALETTE: 0x12},
}


def linked_images(actors, claims):
    """Join a logical $2B to one live image without transferring slot ownership."""
    owners = {}
    for key, actor in actors.items():
        if actor['type'] != LIGHTNING:
            continue
        control = (actor.get('nativeActor') or {}).get('controller') or {}
        if 'imageIndex' in control and (control['imageIndex'] is not None or control.get('drawRequested') is True):
            owners[key] = control['imageIndex']
    if not owners:
        return {}

    candidates = {}
    for actor in actors.values():
        index = actor.get('index')
        if type(index) is int and index >= 0:
            candidates[index] = None if index in candidates else actor

    links = dict.fromkeys(owners)
    unique = {}
    for key, index in owners.items():
        if type(index) is int:
            unique[index] = None if index in unique else key
    for index, key in unique.items():
        image = candidates.get(index)
        if key is None or image is None or image['type'] != X2 + 'X2RightodBoltImage' or claims(image):
            continue
        state = image['state']
        if state['alive'] and not state['spawning'] and not state.get('removing'):
            links[key] = image
    return links


def image_measurements(image, slot):
    if image is None:
        return dict(lightningImage=(bool(slot[14] & 128), None), lightningImagePosition=(None, None))
    return dict(lightningImage=(bool(slot[14] & 128), image['visible']),
                lightningImagePosition=position(image, slot))


def dispatch(pool, actor):
    """Use a reviewed adapter or the original X2 roster ID. Do not infer IDs from slot contents."""
    kind = actor['type']
    if pool == 'effect' and kind == ready.TYPES['x2']:
        return 0x0A
    if pool == 'pool0AE8' and kind == armor.FOLLOWER:
        selector = (actor.get('nativeActor') or {}).get('dispatch')
        return 0 if type(selector) is int and selector == 0 else None
    if kind in STATIC.get(pool, {}):
        return STATIC[pool][kind]
    details = actor.get('nativeActor') or {}
    if kind in (PURPLE, ARM_TRAIL):
        expected = ('weapon', 0x1D) if kind == PURPLE else ('pool0B48', 5)
        selector = details.get('dispatch')
        return selector if type(selector) is int and (pool, selector) == expected else None
    if kind == SOLAR and 'stemIndex' in (details.get('controller') or {}):
        selector = details.get('dispatch')
        return 0x1A if (pool == details.get('pool') == 'enemy' and type(selector) is int
                        and selector == 0x1A) else None
    if kind == SOLAR_LINK:
        selector = details.get('dispatch')
        return 0x10 if (pool == details.get('pool') == 'effect' and type(selector) is int
                        and selector == 0x10) else None
    if pool == 'stage' and kind == LIGHTNING_TAIL:
        selector = details.get('dispatch')
        return 0x0A if details.get('pool') == pool and type(selector) is int and selector == 0x0A else None
    if pool == 'stage' and kind == LIFE_UP:
        # A dropped extra life has a different creator. Only the placement
        # adapter can establish that this is the family-zero $04 path.
        selector = details.get('dispatch')
        return 4 if type(selector) is int and selector == 4 else None
    if pool == 'effect' and kind in (TUBAMAIL_JET, TUBAMAIL_SMOKE):
        # Other uses of CannonDriverAmbient need their own motion context.
        subtype = 0x25 if kind == TUBAMAIL_JET else 0x14
        if details.get('dispatch') == 0x10 and (details.get('controller') or {}).get('subtype') == subtype:
            return 0x10
        return None
    if (pool == 'effect' and kind == MAGNETIC_SCRAP and details.get('pool') == pool
            and details.get('dispatch') == 0x1A):
        return 0x1A
    if (pool == 'effect' and kind == MAGNETIC_FIELD and details.get('pool') == pool
            and details.get('dispatch') == 0x1B):
        return 0x1B
    if pool == 'effect' and kind == WATER_BAND and details.get('dispatch') == 0x20:
        return 0x20
    if pool == 'effect' and kind == BREATH and details.get('dispatch') == 0x0C and details.get('selector') == 3:
        return 0x0C
    if kind in (HOOK, LINK):
        return hook_selector(details) if pool == 'weapon' and kind == HOOK else None
    if details.get('pool') == pool and pool in ('enemy', 'projectile'):
        return details.get('dispatch')
    if (pool == 'weapon' and kind == crystal.TYPE and details.get('pool') == pool
            and details.get('dispatch') == 7):
        return 7
    if (pool == 'weapon' and kind == BURNER and details.get('pool') == pool
            and details.get('dispatch') == 0x17):
        return 0x17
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


def solar_link(actor, links, charge):
    """Resolve a live reference independently of $07:B225's retained slot address."""
    control = actor['nativeActor']['controller']
    index = control.get('chargeIndex' if charge else 'stemIndex')
    released = control.get('releasedChargeAddress', 0) if charge else 0
    if type(index) is not int or type(released) is not int:
        return None
    if released:
        # No live effect is required here. During descent this slot can
        # hold a different actor, be empty, or change owners again.
        if (type(control.get('routine')) is not int or control['routine'] != 4 or index != -1
                or released not in SOLAR_SLOTS):
            return None
        return released
    if index == -1:
        return 0
    if index == actor.get('index'):
        return None
    address = linked_slot(links, index, links, (SOLAR_LINK,))
    if address not in SOLAR_SLOTS:
        return None
    linked = links[address][0][1]
    role = ((linked.get('nativeActor') or {}).get('controller') or {}).get('charge')
    return address if role is charge and dispatch('effect', linked) == 0x10 else None


def related_measurements(pool, actor, address, memory, links):
    if pool == 'weapon' and actor['type'] == crystal.TYPE and memory[address+1] == 8:
        return crystal.receiver(actor, address, memory, links)
    if pool == 'enemy' and actor['type'] == SOLAR and memory[address+1]:
        control = (actor.get('nativeActor') or {}).get('controller') or {}
        if 'stemIndex' not in control:
            return {}
        return dict(solarStem=(word(memory, address+0x33), solar_link(actor, links, False)),
                    solarCharge=(word(memory, address+0x35), solar_link(actor, links, True)))
    if actor['type'] in (PURPLE, ARM_TRAIL) and memory[address+1]:
        trail = actor['type'] == ARM_TRAIL
        details = actor['nativeActor']
        native = word(memory, address + 12)
        fields = {}
        if not trail:
            if memory[address+11] == 0:
                return {}
            # A satellite retains the slot it received at launch. Routine
            # $0A can clear +02 to begin draining after the core has gone.
            # A still-resident core must also resolve to a unique live owner.
            launch = details.get('launchCoreAddress')
            fields['launchCoreAddress'] = (native, launch if type(launch) is int and launch in WEAPONS else None)
            if memory[address+2] != 0:
                return fields
            if memory[address+1] == 10 and native in WEAPONS:
                resident = bool(memory[native] and memory[native+10] == 0x1D and memory[native+11] == 0)
                reference = details['coreIndex'] is not None if 'coreIndex' in details else None
                fields['coreResident'] = resident, reference
                if not resident:
                    return fields
        index = details.get('producer' if trail else 'coreIndex')
        managed = linked_slot(links, index, WEAPONS, (PURPLE,))
        if managed is not None:
            owner = links[managed][0][1]
            variant = ((owner.get('nativeActor') or {}).get('controller') or {}).get('variant')
            if (dispatch('weapon', owner) != 0x1D or type(variant) is not int or
                    variant not in ((1, 2) if trail else (0,))):
                managed = None
        fields['satellite' if trail else 'core'] = (native, managed)
        if trail:
            valid = (native in WEAPONS and memory[native] and memory[native + 10] == 0x1D
                     and memory[native + 11] in (1, 2))
            fields['cursor'] = (memory[native + 61] if valid else None, details.get('cursor'))
        return fields
    if pool == 'stage' and actor['type'] == LIFE_UP:
        return dict(marker=(life_marker(memory, address), actor['nativeActor'].get('marker')))
    if pool == 'event' and actor['type'] == LOCK and memory[address+1] == 2:
        marker = lock_marker(memory[0x1FAD], memory[address+11], word(memory, address+12), word(memory, address+4))
        return dict(marker=(marker, actor['position']))
    return strike_chain_measurements(pool, actor, address, memory, links)


def event(actor, slot, details):
    # Camera locks and sunset controllers repurpose the integer marker words.
    # The lock's preserved source link is resolved only after ownership checks.
    kind = actor['type']
    marker = [word(slot, 5) << 16, word(slot, 8) << 16] if not slot[1] or kind in (CROSSING, CHECKPOINT) else None
    fields = dict(marker=(marker, actor['position']))
    if kind in (LOCK, CROSSING, CHECKPOINT):
        phase = 1 if kind == CHECKPOINT else 2
        fields['phase'] = slot[1], 0 if actor['state']['spawning'] else phase
    if kind == CROSSING:
        # $01:FD39 samples the first side only on dispatch. An explicitly
        # unsampled side differs from an observed forward side (also byte 0).
        native = slot[2] if slot[1] == 2 else None
        if slot[1] == slot[2] == 0:
            native = 'Unobserved'
        managed = details.get('side')
        if actor['state']['spawning'] and not actor['state']['alive'] and 'side' in details and managed is None:
            managed = 'Unobserved'
        fields.update(forward=(slot[11] & 15, details.get('forward')),
                      backward=(slot[11] >> 4, details.get('backward')), side=(native, managed))
    elif kind == CHECKPOINT:
        modes = ('PastX', 'PastY', 'AtOrBeforeX', 'AtOrBeforeY')
        fields.update(activation=(modes[slot[11] >> 6], details.get('activation')),
                      target=(slot[11] & 63, details.get('target')))
    elif kind == PALETTE:
        fields.update(sunsetStart=(slot[11], details.get('start')),
                      sunsetTimer=(word(slot, 4) if slot[1] else None, details.get('timer')),
                      sunsetCursor=(slot[6] if slot[1] else None, details.get('cursor')))
    return fields


def linked_controller(actor, slot, details, control):
    """Reviewed x2-actor-disk-boy08, -hanged-reploid and -garakuta-robot records."""
    kind = actor['type']
    fields = dict(position=position(actor, slot))
    if kind in (ROBOT, HANGING, SHIELD):
        fields['routine'] = (slot[1], control.get('mode'))
    if kind == SHIELD or (kind in (DISK_BOY, HANGING, ROBOT) and slot[1] in (2, 6)):
        fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'])
    if kind == DISK:
        # $05:8E65 copies the facing and +37 at reservation. The disk
        # keeps its slot XY until the projectile dispatcher runs $05:9004.
        state = actor['state']
        routine = {(False, True): 0, (True, False): 2}.get((state['alive'], state['spawning']))
        # $05:8E72 copies the assembly. DiskBoy08.animations.json maps
        # the loaded script table at $2F:F2BC to group $7D.
        table = control.get('animationTable')
        assembly = 0x7D if type(table) is int and table == 0x2FF2BC else None
        fields.update(routine=(slot[1], routine), owner=(word(slot, 0x37), control.get('owner')),
                      assembly=(slot[22], assembly), drawRequested=(bool(slot[14] & 128), actor['visible']))
    # $05:8E57 still selects a pose and tests the draw window in mode 06.
    if slot[1] != 2 and not (kind == DISK_BOY and slot[1] == 6):
        if kind == DISK:
            fields['facingRight'] = (bool(slot[17] & 64), details.get('facingRight'))
        if kind in (SHIELD, PIECE) and not slot[1]:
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
    if kind in (SHIELD, PIECE):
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
        # $00:D1AA saves integer XY before dispatch, including setup.
        # $06:D5EB is centered on the disk, half extents 8 and 4.
        previous = [int.from_bytes(slot[k:k+2], 'little', signed=True) for k in (0x22, 0x24)]
        box = [-8 << 16, -4 << 16, 16 << 16, 8 << 16] if word(slot, 0x20) == 0xD5EB else None
        atlas = actor.get('animation') or {}
        fields.update(reference=(previous, control.get('reference')), lifetime=(slot[0x3A], control.get('lifetime')),
                      gravity=(slot[0x1E], control.get('gravity')), brake=(slot[0x1F], control.get('brake')),
                      contactDamage=(slot[0x26] << 16, control.get('contactDamage')),
                      hitbox=(box, control.get('hitbox')),
                      displayedFrame=(slot[23] & 127, atlas.get('frame') if atlas.get('sequence') == 'Original' else None))
        # $05:910B initializes +39 only on entering the vertical phase.
        # $05:911C decrements it to zero on the transition to aimed flight.
        if slot[2] in (4, 6):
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
    if pool == 'effect' and slot[10] == 0x0A and actor['type'] == ready.TYPES['x2']:
        return ready.measurements(actor, slot)
    kind = actor['type']
    details = actor.get('nativeActor') or {}
    control = details.get('controller') or {}
    if kind in (PURPLE, ARM_TRAIL):
        state = actor['state']
        fields = dict(initialized=(bool(slot[1]), state['alive'] and not state['spawning']))
        if not slot[1]:
            return fields
        fields.update(position=position(actor, slot),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                      drawRequested=(bool(slot[14] & 128), actor['visible']))
        if kind == ARM_TRAIL:
            # $01:855B reads a delayed point. +$1A is a history pointer, not VX.
            drawn = actor.get('animation') or {}
            frame = drawn.get('frame') if drawn.get('sequence') == 'X2/ArmTrail' else None
            fields.update(ordinal=(slot[11], details.get('ordinal')), image=(slot[23] & 127, frame),
                          selector=(slot[18], details.get('selector')))
            return fields
        fields.update(animation(slot, control))
        fields.update(velocity=velocity(actor, slot), routine=(slot[1], control.get('routine')),
                      state=(slot[2], control.get('state')), variant=(slot[11], control.get('variant')),
                      selector=(slot[18], control.get('renderClass')), damageFlags=(slot[48], control.get('damageFlags')))
        if slot[11] == 0:
            fields['pose'] = (slot[60], details.get('poseIndex'))
        else:
            fields.update(patternIndex=(slot[55], control.get('patternIndex')),
                          patternTimer=(slot[56], control.get('patternTimer')),
                          trailIndex=(slot[61], control.get('trailIndex')))
        return fields
    if pool == 'pool0AE8' and kind == armor.FOLLOWER:
        return armor.measurements(actor, slot)
    if pool == 'event':
        return event(actor, slot, details)
    if pool == 'enemy' and kind in (capsule.BODY, capsule.OVERLAY):
        return capsule.measurements(actor, slot, control)
    if pool == 'enemy' and kind == GAS_PIPE:
        # $02:CB51 can select deferred release before the timer or draw request.
        state = actor['state']
        phase = 0 if state['spawning'] and not state['alive'] else None
        if state['alive'] and not state['spawning'] and type(control.get('releasing')) is bool:
            phase = 4 if control['releasing'] else 2
        fields = dict(position=position(actor, slot), phase=(slot[1], phase))
        if slot[1]:
            action = GAS_ACTION.get((slot[51], slot[2]))
            fields.update(gasAction=(action, control.get('action')), gasTimer=(slot[52], control.get('remaining')),
                          health=((slot[39] & 127) << 16, actor.get('health')),
                          facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                          presented=(bool(slot[14] & 1), control.get('presented')),
                          drawRequested=(bool(slot[14] & 128), actor['visible']))
            # $02:CB78 selects the gas script on wait expiry. Waiting
            # slots can still contain script bytes from an older occupant.
            if action in ('Emitting', 'Igniting', 'Burning', 'Closing'):
                fields.update(animation(slot, control))
        return fields
    if pool == 'enemy' and kind == SEA_BODY:
        # $07:D7AD initializes the six-loss budget at +3F. The ordinary
        # body HP byte is a different field. Gate commands clear +3B.
        fields = dict(position=position(actor, slot))
        if slot[1] == 2:
            fields.update(partBudget=(slot[0x3F] << 16, actor.get('health')),
                          routeCursor=(word(slot, 0x35), control.get('cursor')),
                          attack=(slot[0x3B], control.get('attack')),
                          attackCooldown=(slot[0x3C], control.get('attackCooldown')),
                          velocity=velocity(actor, slot))
        return fields
    if pool == 'enemy' and kind == SEA_PART:
        # $07:D7DA..D7F0 publishes coordinates, subtype and owner. While
        # $03:90D0 waits, the HP byte and animation belong to the old record.
        fields = dict(position=position(actor, slot), subtype=(slot[11], control.get('subtype')),
                      owner=(word(slot, 0x33), control.get('owner')),
                      initialized=(slot[1] != 0, control.get('initialized')))
        if slot[1] == 2:
            fields['health'] = ((slot[39] & 127) << 16, actor.get('health'))
            fields.update(animation(slot, control))
            if slot[11] == 1 and slot[2] == 8:
                fields['sweepPhase'] = (slot[3], control.get('sweepPhase'))
        return fields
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
        elif slot[1] == 1 and slot[2] == 12 and slot[3] == 1 and type(actor.get('visible')) is bool:
            # $03:EB98 replaces or advances the script before submitting it.
            # Earlier logical-only traces carry no active pose or draw state.
            fields.update(activeCell=(slot[23] & 127, control.get('cell')),
                          activeRemaining=(slot[19], control.get('remaining')),
                          drawRequested=(bool(slot[14] & 128), actor['visible']))
        return fields
    if kind == crystal.TYPE:
        return crystal.measurements(actor, slot)
    if kind == BURNER:
        # $02:B10C copies integer XY. +$30 holds the entire contact
        # gate, including the waterline byte or the pending exit.
        fields = dict(routine=(slot[1], control.get('routine')), position=position(actor, slot),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                      drawRequested=(bool(slot[14] & 128), actor['visible']),
                      contactGate=(slot[48], control.get('contactGate')))
        fields.update(animation(slot, control))
        return fields
    if kind == MAGNETIC_SCRAP:
        # $04:D8B0 integrates only Y. +$1A holds the lower boundary.
        subtype = {'Small': 0, 'Large': 1}.get(control.get('kind'))
        up = control.get('upward')
        subtype = subtype | (128 if up else 0) if subtype is not None and type(up) is bool else None
        initialized = control.get('initialized')
        routine = int(initialized) * 2 if type(initialized) is bool else None
        fields = dict(position=position(actor, slot), routine=(slot[1], routine),
                      scrapSubtype=(slot[11], subtype), upperY=(word(slot, 12), control.get('upperY')),
                      lowerY=(word(slot, 26), control.get('lowerY')),
                      drawRequested=(bool(slot[14] & 128), actor['visible']))
        if slot[1] == 2:
            fields.update(upwardSpeed=(int.from_bytes(slot[28:30], 'little', signed=True), control.get('speed')),
                          targetSpeed=(int.from_bytes(slot[30:32], 'little', signed=True), control.get('target')))
        return fields
    if kind == MAGNETIC_FIELD:
        state = actor['state']
        fields = dict(position=position(actor, slot), initialized=(slot[1] != 0, state['alive'] and not state['spawning']))
        if slot[1] == 2:
            fields['emissionDelay'] = (slot[17], control.get('emissionDelay'))
        return fields
    if kind in (VOLCANO_TRANSFER, MAGNETIC_TRANSFER):
        # $01:ACB9. Pending duplicates retain the previous owner's timer.
        phase = {0: 'Pending', 2: 'Cycling', 4: 'Releasing'}.get(slot[1], slot[1])
        fields = dict(position=position(actor, slot), transferPhase=(phase, control.get('phase')))
        if kind == MAGNETIC_TRANSFER:
            fields['transferVariant'] = (slot[11], 7)
        if slot[1] in (2, 4):
            fields.update(transferPage=(slot[23] & 127, control.get('page')),
                          transferRemaining=(slot[19], control.get('remaining')),
                          transferPending=(bool(slot[23] & 128), control.get('pending')))
        return fields
    # X2 US $02:C640 and $02:C866. The type-1 observer and type-3
    # lightning share a placement but have independent gates and lifetimes.
    if kind == OBSERVER:
        return dict(initialized=(slot[1] != 0, actor['state']['alive'] and not actor['state']['spawning']))
    if pool == 'stage' and kind == LIGHTNING_TAIL:
        fields = dict(position=position(actor, slot), ordinal=(slot[11], control.get('ordinal')),
                      initialized=(slot[1] == 2, control.get('started')))
        if slot[1] == 2:
            fields.update(velocity=velocity(actor, slot), animationFrame=(slot[23] & 127, control.get('pose')),
                          animationRemaining=(slot[19], control.get('duration')),
                          drawRequested=(bool(slot[14] & 128), actor['visible']))
        return fields
    if kind == LIGHTNING:
        waiting = slot[1] == 2 and slot[2] == 0 and slot[3] in (0, 2, 4)
        fields = dict(lightningSkip=(slot[0x37], flag_byte(control.get('skipped'))),
                      lightningStep=(slot[3] if waiting else None, control.get('step')),
                      lightningWait=(slot[0x33] if waiting and slot[3] == 2 else None, control.get('remaining')))
        # Older wait-only traces did not publish the attack or the distance.
        if 'phase' in control:
            active = slot[1] == 2
            attack = active and slot[2] in (2, 4, 6)
            chosen = attack and (slot[2] != 4 or slot[3] >= 2)
            distance = word(slot, 0x38) if chosen else None
            target = word(slot, 0x3A) if chosen and distance < 0x7FFF else None
            hold = attack and slot[2] in (2, 6) and slot[3] == 4
            fields.update(lightningPhase=(slot[2] if active else None, control.get('phase')),
                          lightningAttackStep=(slot[3] if attack else None, control.get('attackStep')),
                          lightningDistance=(distance, control.get('distance')),
                          lightningTarget=(target, control.get('target')),
                          lightningHold=(slot[0x35] if hold else None, control.get('hold')))
            # $02:C8C1..C8C3 clears both latches on the first setup
            # of the next wait, one visit after the impact pulse ends.
            for name, offset, field in (('lightningEnergized', 0x36, 'energized'),
                                        ('lightningImpact', 0x34, 'struckReceiver')):
                if field in control:
                    fields[name] = (slot[offset] if active else None, flag_byte(control[field]))
            # $02:C938 still submits the newly entered impact marker.
            # On the next visit +$14 and +$17 hold the old script only.
            if ('animationFrame' in control and active and not slot[0x37] and
                    (slot[2] == 4 and slot[3] in (4, 6) or slot[2:4] == bytes((6, 0)))):
                fields.update(animation(slot, control))
                fields.update(position=position(actor, slot),
                              lightningVelocity=(int.from_bytes(slot[28:30], 'little', signed=True),
                                                 control.get('verticalSpeed')),
                              drawRequested=(bool(slot[14] & 128), control.get('drawRequested')))
        return fields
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
        return palette(actor, slot, compare_phase=True)
    fields = dict(position=position(actor, slot))
    if (pool == 'enemy' and kind == SOLAR and 'stemIndex' in control) or kind == SOLAR_LINK:
        state = actor['state']
        fields['initialized'] = (bool(slot[1]), state['alive'] and not state['spawning'])
        if not slot[1]:
            return fields
        fields.update(drawRequested=(bool(slot[14] & 128), actor['visible']),
                      facingRight=(bool(slot[17] & 64), details.get('facingRight')))
        fields.update(animation(slot, control))
        if kind == SOLAR:
            fields.update(routine=(slot[1], control.get('routine')),
                          homingBurst=(bool(slot[11]), control.get('homingBurst')))
        else:
            # After initialization $10 has consumed its subtype. The
            # assembly and its live cursor distinguish both attachments.
            cursor = word(slot, 20)
            role = None
            if slot[22] == 0x15:
                if cursor in (0xB168, 0xB187):
                    role = False
                elif cursor in range(0xB16D, 0xB183, 3):
                    role = True
            fields['solarChargeRole'] = (role, control.get('charge'))
        return fields
    if pool == 'enemy' and kind == RIGHTOD and 'marked' in control:
        # $02:C5FF can run even when the hatchling isn't the current target.
        # The four bytes become meaningful only after $02:C16E setup.
        live = slot[1] in (2, 4, 6)
        if 'lightningReaction' in control:
            routine = 0 if slot[1] == 2 else slot[1]
            fields['lightningReaction'] = (routine if live else None, control['lightningReaction'])
        fields.update(lightningMarked=(slot[0x3B] if live else None, flag_byte(control.get('marked'))),
                      lightningBlock=(slot[0x3C] if live else None, control.get('block')),
                      lightningReload=(slot[0x3D] if live else None, control.get('reload')),
                      lightningDivider=(slot[0x3E] if live else None, control.get('divider')))
    if pool == 'enemy' and kind == TUBAMAIL:
        # Before $08:FA16 the countdown can still belong to the launch.
        # Historical traces never published the fall controller.
        if control:
            fields.update(fallRoutine=(slot[1], control.get('routine')),
                          fallStep=(slot[2], control.get('step')),
                          drawRequested=(bool(slot[14] & 128), actor['visible']))
            if slot[1] in (4, 6) and slot[2] in (2, 4):
                fields.update(fallRemaining=(slot[0x34], control.get('remaining')),
                              velocity=velocity(actor, slot))
        return fields
    if pool == 'effect' and kind in (TUBAMAIL_JET, TUBAMAIL_SMOKE):
        fields['smokeAction'] = (slot[2], control.get('state'))
        # $03:EAC3 consumes the subtype on the setup visit.
        if slot[1] == 1:
            fields.update(animation(slot, control))
            fields.update(drawRequested=(bool(slot[14] & 128), actor['visible']),
                          facingRight=(bool(slot[17] & 64), details.get('facingRight')))
            if kind == TUBAMAIL_SMOKE:
                fields['velocity'] = velocity(actor, slot)
        return fields
    if pool == 'effect' and kind == WATER_BAND:
        if slot[1] in (2, 4):
            fields['waterReference'] = (word(slot, 20), details.get('waterReference'))
        return fields
    if pool == 'effect' and kind == BREATH:
        fields['subtype'] = (slot[11], details.get('selector'))
        if slot[1] == 1 and slot[11] == 3:
            # $2F:C869 loops through four five-tick poses. Only a phase
            # inside the loop is recoverable from the script cursor.
            pose, rem = divmod(word(slot, 20) - 0xC869, 3)
            valid = slot[22] == 0x1A and not rem and 0 <= pose < 4 and 1 <= slot[19] <= 5
            phase = pose * 5 + 6 - slot[19] if valid else None
            fields.update(velocity=velocity(actor, slot), breathPhase=(phase, details.get('breathPhase')))
        return fields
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
    if pool == 'stage' and kind in (BIG_HEALTH, SMALL_HEALTH, HEART_TANK, LIFE_UP):
        # $01:E345, $01:D439 and $01:D91D share position fractions and retained
        # velocity words even before the initialization visit.
        fields['velocity'] = velocity(actor, slot)
        hidden = actor['state'].get('hiddenNext')
        if slot[1] and type(hidden) is bool and type(actor['visible']) is bool:
            fields['drawRequested'] = (bool(slot[14] & 128), actor['visible'] and not hidden)
        if kind == HEART_TANK:
            return fields
        if kind == LIFE_UP:
            fields.update(placedSubtype=(slot[11], 0x80), phase=(slot[1], details.get('phase')))
            if slot[1] not in (2, 4):
                return fields
            fields.setdefault('drawRequested', (bool(slot[14] & 128), None))
            fields.update(movement=(slot[2], details.get('movement')),
                          launched=(slot[3], flag_byte(details.get('launched'))),
                          attached=(bool(slot[40]), details.get('attached')),
                          floor=(bool(slot[43] & 4), details.get('floor')),
                          ceiling=(bool(slot[43] & 8), details.get('ceiling')))
            # $01:D91D starts on the first of four visits at $2F:BB29.
            # The second cell redirects after four more visits at $2F:BB2C.
            cell = {0xBB29: 0, 0xBB2C: 1}.get(word(slot, 20))
            valid = slot[22] == 0x11 and cell is not None and 1 <= slot[19] <= 4
            pulse = actor.get('animation') or {}
            frame = pulse.get('frame') if pulse.get('sequence') == 'LifeUp' else None
            fields['pulseFrame'] = (4 * cell + 4 - slot[19] if valid else None, frame)
            return fields
        # $01:D452 and D5A4 mask the placement bit on ordinary health.
        small = bool(slot[11] & 127)
        fields['smallPickup'] = (small, kind == SMALL_HEALTH)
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
