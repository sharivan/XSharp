"""Exact X1 observations after unique address + dispatcher-selector matching.

Only observe fields owned by the current native controller. Recycled slots can
still hold the preceding owner's animation or speeds on their reservation tick.
"""
from movie_scene_actor_fields import position, velocity
import movie_scene_ready as ready
import movie_scene_x1_capsule as capsule


# BizHawkImport, CameraEventSpawner, X1SmallEffectSlots and X1IntroCameraLocks.
POOLS = (
    ('enemy', 0x0E68, 0x1228, 64), ('shot', 0x1228, 0x1428, 64),
    ('child', 0x1428, 0x1628, 64), ('item', 0x1628, 0x1928, 48),
    ('effect', 0x1928, 0x1D08, 32), ('event', 0x1D08, 0x1E08, 16)
)
CORE = 'XSharp.Engine.Entities.'
ENEMY = CORE + 'Enemies.'
X1 = 'XSharp.Enemies.X1.'
BOSS = 'XSharp.Bosses.X1.'
OBJECT = 'XSharp.Objects.X1.'
EFFECT = CORE + 'Effects.'
ITEM = CORE + 'Items.'
TRIGGER = CORE + 'Triggers.'
WEAPON = CORE + 'Weapons.'
LIGHT = CORE + 'Logical.HighwayLight'
EDIT = CORE + 'Logical.X1ForegroundEdit'
MARKER = CORE + 'Logical.X1StageSlotMarker'
DOOR = CORE + 'Objects.X1VerticalDoor'
PENGUIN_LEVER = ENEMY + 'Bosses.ChillPenguin.PenguinLever'
PENGUIN_SHARD = ENEMY + 'Bosses.ChillPenguin.PenguinIceExplosionEffect'
PENGUIN_BLOCK = ENEMY + 'Bosses.ChillPenguin.PenguinFrozenBlock'
PENGUIN_ICE = ENEMY + 'Bosses.ChillPenguin.PenguinIce'
PENGUIN_SNOW = ENEMY + 'Bosses.ChillPenguin.PenguinSnow'
PENGUIN_SCULPTURE = ENEMY + 'Bosses.ChillPenguin.PenguinSculpture'
FLASH = EFFECT + 'X1MovementFlash'
ARMOR_TRAIL = X1 + 'IntroArmorTrail'
ARMOR_DUST = OBJECT + 'RideArmorDust'
ARMOR_EFFECT = OBJECT + 'RideArmorEffect'
WALL_DUST = EFFECT + 'X1WallSlideDust'
READY = ready.TYPES['x1']
TOMBOT_DUST = ENEMY + 'Tombot.TombotTakeoffDust'
TOMBOT_FRAGMENT = ENEMY + 'Tombot.TombotLoad'
ARMOR_FLASH = X1 + 'IntroArmorFlash'
DIALOGUE = CORE + 'HUD.Dialogue'
WINDOW_PHASES = {'WaitForResources': [0, 0], 'Initialize': [0, 1], 'Opening': [1, 0],
                 'WaitForText': [1, 2], 'Closing': [1, 4], 'Cleanup': [1, 6]}
TORTOISE_LAUNCH = ENEMY + 'MegaTortoise.X1MegaTortoiseLaunch'
BATTON_TRAIL = X1 + 'BattonBoneTrail'
SNOWBALL_DUST = ENEMY + 'Snowball.SnowballDustEffect'
SNOWBALL_DEBRIS = ENEMY + 'Snowball.SnowballDebrisEffect'
LOCK = TRIGGER + 'CameraLockTrigger'
LINE = TRIGGER + 'ChangeDynamicPropertyTrigger'
CHECKPOINT = TRIGGER + 'CheckpointTriggerOnce'

# Exact CLR names from common-enemy-inventory.json, the content registrations,
# audit_x1_lifetimes, run_x1_validated_replay and the X1 controller audits.
# Selectors are local to one pool. Some dispatchers have multiple subtypes.
SELECTORS = {
    'enemy': {
        **capsule.ENEMIES,
        ENEMY + 'Hoganmer.Hoganmer': 0x01, ENEMY + 'Bosses.ChillPenguin.ChillPenguin': 0x02,
        ENEMY + 'Flammingle.Flammingle': 0x04, ENEMY + 'AxeMax.AxeMax': 0x0B,
        X1 + 'Crusher': 0x0F, ENEMY + 'SineFaller': 0x10, X1 + 'GroundSineFaller': 0x10,
        X1 + 'RoadAttacker': 0x11, X1 + 'RoadAttackerBody': 0x12,
        X1 + 'DodgeBlaster': 0x13, ENEMY + 'Spiky': 0x15,
        CORE + 'Objects.HoverPlatform': 0x16, ENEMY + 'TurnCannon.TurnCannon': 0x17,
        ENEMY + 'BombBeen.BombBeen': 0x19, X1 + 'RoadAttackerCarrier': 0x1A,
        X1 + 'RoadAttackerClamp': 0x1B,
        BOSS + 'BeeBlader': 0x22, X1 + 'BallDeVoux': 0x27, ENEMY + 'GunVolt.GunVolt': 0x29,
        X1 + 'BattonBone': 0x2D, X1 + 'BattonM501': 0x2D,
        X1 + 'ArmorSoldier': 0x2F, X1 + 'ArmorSoldierPilot': 0x2F, OBJECT + 'RideArmor': 0x2F,
        X1 + 'RoadAttackerPassenger': 0x32, 'XSharp.NPCs.X1.Zero': 0x33,
        ENEMY + 'Jamminger': 0x36, ENEMY + 'Tombot.Tombot': 0x3A, X1 + 'LadderYadder': 0x3B,
        X1 + 'IntroDialoguePortrait': 0x3C,
        OBJECT + 'BoomerKuwangerElevator': 0x3D, X1 + 'SlideCannon': 0x3F, X1 + 'SlideCannonBase': 0x3F,
        X1 + 'RayField': 0x42, X1 + 'RayFieldBeam': 0x43, X1 + 'RayTrap': 0x44,
        X1 + 'SkyClawBlast': 0x4A,
        ENEMY + 'RayBit.RayBit': 0x51,
        ENEMY + 'SnowShooter.SnowShooter': 0x53, ENEMY + 'Snowball.Snowball': 0x54,
        ENEMY + 'Igloo': 0x57, ENEMY + 'MegaTortoise.MegaTortoise': 0x5B,
    },
    'shot': {
        WEAPON + 'BusterSemiCharged': 1, WEAPON + 'X1FullCharge': 3, X1 + 'IntroRescueShot': 0x1C
    },
    'child': {
        X1 + 'DodgeBlasterShot': 2, ENEMY + 'Flammingle.FlammingleShot': 3,
        PENGUIN_ICE: 6, PENGUIN_SNOW: 0x1A, PENGUIN_SCULPTURE: 0x1A,
        ENEMY + 'AxeMax.AxeMaxTrunkBase': 8, ENEMY + 'AxeMax.AxeMaxTrunk': 8,
        X1 + 'CrusherHead': 9, X1 + 'RoadAttackerShot': 0x0A, ENEMY + 'BombBeen.BombBeenBomb': 0x0B,
        BOSS + 'BeeBladerShot': 0x0D,
        X1 + 'IntroStunShot': 0x16, X1 + 'RayTrapLaser': 0x1C, ENEMY + 'RayBit.RayBitShot': 0x22,
        ENEMY + 'SnowShooter.SnowShooterShot': 0x23, ENEMY + 'MegaTortoise.X1MegaTortoiseBomb': 0x25
    },
    'item': {
        MARKER: 0, DOOR: 7, PENGUIN_LEVER: 0x12,
        ITEM + 'BigAmmoRecover': 1, ITEM + 'SmallAmmoRecover': 1,
        ITEM + 'BigHealthRecover': 2, ITEM + 'SmallHealthRecover': 2,
        BOSS + 'BeeBladerDeck': 8, X1 + 'HighwayCollapse': 9, ITEM + 'HeartTank': 0x0B
    },
    'effect': {
        **capsule.EFFECTS,
        EFFECT + 'X1SmallExplosionEffect': 2, EFFECT + 'X1LemonImpact': 9, EFFECT + 'X1BossSmoke': 9,
        ENEMY + 'TurnCannon.TurnCannonSmoke': 9, EFFECT + 'X1HurtPulse': 0x0B,
        X1 + 'RoadAttackerDebris': 0x0F, X1 + 'CrusherBurst': 0x10, TORTOISE_LAUNCH: 0x10,
        SNOWBALL_DUST: 0x10, SNOWBALL_DEBRIS: 0x2B, BATTON_TRAIL: 0x10,
        READY: 0x0A, WALL_DUST: 0x10, TOMBOT_DUST: 0x31, TOMBOT_FRAGMENT: 0x30,
        PENGUIN_SHARD: 8, PENGUIN_BLOCK: 8,
        X1 + 'CrusherChain': 0x11, X1 + 'CrusherDebris': 0x12, LIGHT: 0x19,
        BOSS + 'BeeBladerRotor': 0x1F, X1 + 'HighwayCar': 0x21,
        X1 + 'IntroArmorFragment': 0x2B, ARMOR_FLASH: 0x2C, ARMOR_DUST: 9,
        X1 + 'IntroBoardingClamp': 0x2D, EFFECT + 'X1DashDust': 0x31
    },
    'event': {LOCK: 0, CHECKPOINT: 0x0B, LIGHT: 0x11, EDIT: 0x1B}
}


def dispatch(pool, actor):
    """Resolve the managed dispatch independently of WRAM, without suffix guesses."""
    name = actor['type']
    details = actor.get('nativeActor') or {}
    if pool == 'child' and name == ENEMY + 'TurnCannon.TurnCannonShot':
        # TurnCannonShot.UsesDiagonalSlot uses the managed Y speed. The
        # original horizontal admission leaves its old WRAM Y word intact.
        speed = actor.get('velocity')
        if not (isinstance(speed, list) and len(speed) == 2 and
                all(type(v) is int for v in speed) and any(speed)):
            return None
        return 0x27 if speed[1] else 0x13
    if pool == 'shot' and name == WEAPON + 'BusterLemon':
        dash = details.get('dashLemon')
        return (6 if dash else 0) if type(dash) is bool else None
    if pool == 'effect' and name == ARMOR_EFFECT:
        variant = details.get('parameter')
        if type(variant) is int and variant in (11, 12, 13):
            return 0x10 if variant == 11 else 0x2C
        return None
    if pool == 'effect' and name == ARMOR_TRAIL:
        jump = details.get('jump')
        return (0x2C if jump else 0x10) if type(jump) is bool else None
    if pool == 'effect' and name == DIALOGUE:
        phase = details.get('window')
        return 0x2A if (isinstance(phase, str) and phase in WINDOW_PHASES and
                        type(details.get('introFarewell')) is bool) else None
    if pool == 'effect' and name == FLASH:
        kick = details.get('wallKick')
        return (0x10 if kick else 0x0B) if type(kick) is bool else None
    if pool == 'effect' and name == X1 + 'HighwayCollapseEffect':
        debris = details.get('debris')
        return (0x23 if debris else 0x22) if type(debris) is bool else None
    if pool == 'effect' and name == BOSS + 'HighwayImpactDebris':
        kind = details.get('kind')
        return kind if type(kind) is int and kind in (0x24, 0x25) else None
    if pool == 'event' and name == LINE:
        code = details.get('dispatch')
        return code if type(code) is int and 0x15 <= code <= 0x1A else None
    return SELECTORS.get(pool, {}).get(name)


def word(slot, offset, signed=False):
    return int.from_bytes(slot[offset:offset+2], 'little', signed=signed)


def lifecycle(actor, slot):
    return [bool(slot[1]), not slot[1]], [actor['state']['alive'], actor['state']['spawning']]


def event_fields(actor, slot, details):
    # $82:FD0A uses phase zero in ordinary play. +4..9 are scratch fields,
    # not placement coordinates. See X1HighwayColor.RestoreFromSlots.
    name = actor['type']
    if name == LIGHT:
        return {key: (value, details.get(key)) for key, value in (
            ('phase', slot[1]), ('level', slot[4]), ('left', word(slot, 5)),
            ('gap', word(slot, 7)), ('wait', slot[9]), ('parameter', slot[11]))}
    if name == EDIT:
        # $83:FE75 writes only +$0C. The high byte, +4 and +7 can
        # belong to a previous camera region or splitter.
        return {'lifecycle': lifecycle(actor, slot), 'phase': (slot[1], details.get('phase')),
                'position': ([word(slot, k, True) << 16 for k in (5, 8)], actor['position']),
                'mode': (slot[11], details.get('mode')), 'patch': (slot[12], details.get('patch'))}
    # $81:F6B8 replaces a live region's position with a pointer and bounds.
    # Other type 2 records retain integer positions, with no subpixel fields.
    active_phase = 1 if name == CHECKPOINT else 2
    fields = {'lifecycle': lifecycle(actor, slot),
              'phase': (slot[1], 0 if actor['state']['spawning'] else active_phase)}
    if name != LOCK or not slot[1]:
        fields['position'] = ([word(slot, i, True) << 16 for i in (5, 8)], actor['position'])
    if name == LOCK:
        fields['region'] = slot[11], details.get('region')
    elif name == LINE:
        fields['forward'] = slot[11] & 15, details.get('forward')
        fields['backward'] = slot[11] >> 4, details.get('backward')
        if slot[1]:
            fields['side'] = slot[2], details.get('side')
    elif name == CHECKPOINT:
        modes = ('PastX', 'PastY', 'AtOrBeforeX', 'AtOrBeforeY')
        fields['activation'] = modes[slot[11] >> 6], details.get('activation')
        fields['target'] = slot[11] & 63, details.get('target')
    return fields


def clock(fields, slot, script):
    fields['image'] = slot[23] & 127, script.get('image')
    fields['imageTimer'] = slot[19], script.get('remaining')
    fields['animationCursor'] = word(slot, 20), script.get('cursor')
    fields['animationFlags'] = slot[15], script.get('flags')


def vertical(actor, slot):
    speed = actor.get('velocity')
    return -word(slot, 28, True) << 8, speed[1] if isinstance(speed, list) and len(speed) == 2 else None


def horizontal(actor, slot):
    speed = actor.get('velocity')
    return word(slot, 26, True) << 8, speed[0] if isinstance(speed, list) and len(speed) == 2 else None


def carrier_fields(actor, slot, details):
    # x1_intro_carrier: loading the BG2 pages can take many dispatches at
    # +1 == 0. No normal actor lifecycle or sprite visibility applies here.
    fields = {}
    if slot[1] or slot[2]:
        fields['position'] = position(actor, slot)
        fields['retired'] = slot[14], details.get('retired')
        fields['engineTimer'] = slot[0x39], details.get('engineTimer')
    if slot[1] and slot[2] in (2, 4, 6, 8, 10):
        phase, step = slot[2:4]
        fields['phase'] = phase, details.get('phase')
        fields['step'] = step, details.get('step')
        fields['bob'] = word(slot, 0x37, True), details.get('bob')
        fields['finished'] = slot[1] == 4, details.get('finished')
        # Compare in raw units so a stray fractional bit cannot be truncated.
        h = details.get('horizontal')
        fields['horizontalVelocity'] = word(slot, 26, True) << 8, h << 13 if type(h) is int else None
        if phase >= 4:
            fields['dropTimer'] = word(slot, 0x35), details.get('drop')
        if phase >= 6:
            turn = slot[0x33] if phase == 10 and 4 <= step < 10 else word(slot, 0x33)
            fields['turnTimer'] = turn, details.get('turn')
    return fields


def penguin_fields(actor, slot, fields):
    # The reviewed action ordering is different from ChillPenguinState.
    # Compare only the combat dispatcher. Entry and defeat have other layouts.
    if slot[1] == 4:
        actions = {2: 0, 6: 2, 4: 4, 5: 6, 3: 8, 7: 10}
        state = actor['state'].get('id')
        fields['action'] = slot[2], actions.get(state) if type(state) is int else None
        fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
    if slot[1] in (2, 4):
        # The reviewed table names a native image for each managed sequence
        # tick. Loading it does not run the assisted replay audit.
        from audit_x1_penguin_fight import BODY_IMAGES
        anim = actor.get('animation') or {}
        ticks = BODY_IMAGES.get(anim.get('name'), ())
        tick = anim.get('frame')
        image = ticks[tick] if type(tick) is int and 0 <= tick < len(ticks) else None
        fields['image'] = slot[23] & 127, image
        fields['velocity'] = velocity(actor, slot)


def enemy_fields(actor, slot, details, fields):
    code = slot[10]
    if code in (0x4A, 0x5B):
        # $87:C70A and $87:EBFE. The temporary explosion reuses stale
        # parameter and placement bytes. Only the body has a wait counter.
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
        fields['velocity'] = velocity(actor, slot)
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['phase'] = slot[1], details.get('phase')
        clock(fields, slot, details.get('script') or {})
        if code == 0x5B:
            fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
            fields['subphase'] = slot[2], details.get('subphase')
            fields['counter'] = slot[0x34], details.get('counter')
        return
    if code == 0x3D:
        # $87:AE31..AEB4. Managed phase 3 is the moving substate of native
        # phase 2. The delay and motor clocks are initialized upon boarding.
        phase = details.get('phase')
        fields['phase'] = slot[2], 2 if type(phase) is int and phase == 3 else phase
        fields['velocity'] = velocity(actor, slot)
        if slot[2] == 2:
            fields['boardingDelay'] = slot[0x33], details.get('delay')
            fields['motorDelay'] = slot[0x34], details.get('motorDelay')
            fields['motorInterval'] = slot[0x35], details.get('motorInterval')
        # +$03 = 2 is the delay-expired update before movement. Phase 4
        # has its own settlement latch. Do not derive either from velocity.
        fields['step'] = slot[3], details.get('step')
        fields['supported'] = bool(slot[0x2C] & 4), details.get('supported')
        return

    if code in (2, 4, 0x0F, 0x11, 0x15, 0x19, 0x22, 0x27, 0x29, 0x36, 0x51, 0x53, 0x54, 0x57):
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
    if code in (0x0F, 0x11, 0x15, 0x19, 0x22, 0x27, 0x36, 0x3A, 0x51, 0x54):
        fields['velocity'] = velocity(actor, slot)
    if code in (4, 0x0F, 0x11, 0x12, 0x15, 0x19, 0x36, 0x3A, 0x3C, 0x51, 0x53, 0x54):
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
    if code in (4, 0x11, 0x12, 0x15, 0x17, 0x36, 0x3A, 0x51, 0x53):
        fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
    if code in (4, 0x11, 0x15, 0x36, 0x3A, 0x51, 0x53):
        clock(fields, slot, details.get('script') or {})
    if code in (0x11, 0x15, 0x19, 0x29, 0x36, 0x3A, 0x51, 0x53, 0x57):
        fields['phase'] = slot[1], details.get('phase')
    if code in (0x15, 0x36):
        fields['subphase'] = slot[2], details.get('subphase')

    if code == 2:
        penguin_fields(actor, slot, fields)
    elif code == 4:
        # Flammingle has a routine outside the action dispatcher.
        fields['routine'] = slot[1], details.get('routine')
        fields['phase'] = slot[2], details.get('phase')
        fields['subphase'] = slot[3], details.get('subphase')
        fields['feedback'] = slot[0x35], details.get('pendingFeedback')
    elif code == 0x0B:
        fields['health'] = (slot[0x27] & 127) << 16, details.get('bodyHealth')
        fields['phase'] = slot[1], details.get('phase')
        fields['subphase'] = slot[2], details.get('subphase')
        fields['actionTimer'] = slot[0x3B], details.get('actionTimer')
        fields['regenerationTimer'] = slot[11], details.get('regenerationTimer')
    elif code == 0x0F and slot[14] & 128:
        fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
    elif code == 0x11:
        fields['step'] = slot[2], details.get('step')
    elif code == 0x12:
        fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
    elif code == 0x15:
        # x1_spiky: the death latch reuses +34. The exposed wheel can
        # retain the high bit in the spent HP byte for one last update.
        for field, offset in (('slopePhase', 3), ('grade', 0x38), ('contact', 0x2B), ('below', 0x2E),
                              ('side', 0x2D), ('airborne', 0x2F), ('gravity', 0x1E)):
            fields[field] = slot[offset], details.get(field)
        death = details.get('deathCounter')
        fields['deathCounter'] = slot[0x34] if slot[0x3B] else 0, death
        fields['destruction'] = bool(slot[0x3D]), details.get('destruction')
        fields['suppressDrop'] = bool(slot[0x3E]), details.get('suppressDrop')
        # $84:9EA2 also marks a surviving shell. Older exports can
        # identify a lethal wheel hit but not a one-HP shell hit.
        spent = details.get('hitMarker')
        if 'hitMarker' in details:
            if type(spent) is not bool:
                raise ValueError('Invalid X1 Spiky hit marker')
        elif type(death) is int and actor.get('health') == 0 and death > 0:
            spent = True
        fields['spentHealth'] = bool(slot[0x27] & 128), spent
    elif code == 0x19:
        # x1_bomb_carrier: the countdown changes storage with the attack.
        if slot[1] in (2, 4, 6, 8):
            fields['counter'] = slot[0x35 if slot[1] in (4, 6) else 0x38], details.get('counter')
        fields['history'] = slot[0x37], details.get('history')
        fields['image'] = slot[23] & 127, details.get('image')
        if slot[1] == 6:
            fields['salvo'] = slot[2], details.get('salvo')
            fields['aimLeft'] = bool(slot[0x39] & 128), details.get('aimLeft')
    elif code in (0x22, 0x27):
        fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
    elif code == 0x29:
        fields['idleTicks'] = slot[52], details.get('idleTicks')
        fields['history'] = slot[55], details.get('history')
        if slot[1] != 2:
            fields['remainingMissiles'] = slot[53], details.get('remainingMissiles')
            fields['pattern'] = slot[54], details.get('pattern')
        fields['image'] = slot[23] & 127, details.get('image')
        fields['imageTimer'] = slot[19], details.get('remaining')
    elif code == 0x32:
        # The displayed OBJ may be held during transfers. Only observe the
        # passenger's live controller pose here, never the held presentation.
        fields['action'] = slot[2], details.get('action')
        fields['step'] = slot[3], details.get('step')
        fields['velocity'] = velocity(actor, slot)
        fields['submitted'] = bool(slot[14] & 128), details.get('submitted')
        fields['image'] = slot[23] & 127, details.get('image')
        fields['imageTimer'] = slot[19], details.get('remaining')
        if slot[1] == 2:
            fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
            # $83:CF78 inherits +$3C. $83:D01A subsequently consumes it
            # even during the descent. +$36 is separate from stored VX.
            fields['flashCooldown'] = slot[0x3C], details.get('flashCooldown')
            if slot[2] not in (0, 2, 0x24):
                fields['armorRecoil'] = word(slot, 0x36, True), details.get('recoil')
    elif code == 0x33:
        # $88:A39C clears the image during the initialized, hidden visit.
        # $88:A65D can change it before the next $82:80B4 submission.
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
        fields['velocity'] = velocity(actor, slot)
        fields['image'] = slot[23] & 127, details.get('image')
        fields['submitted'] = bool(slot[14] & 128), details.get('submitted')
        fields['action'] = slot[2], details.get('action')
        fields['step'] = slot[3], details.get('step')
        if (slot[2], slot[3]) in ((10, 4), (2, 4), (6, 2), (6, 4)):
            fields['allyWait'] = slot[0x34], details.get('wait')
        if slot[2] == 6 and slot[3] in (8, 10):
            fields['speechRemaining'] = slot[19], details.get('speechRemaining')
    elif code == 0x3C:
        # $87:ABAE installs the speaker before selecting its first script.
        # At phase zero the animation bytes still belong to the last owner.
        fields['speaker'] = slot[11], details.get('speaker')
        fields['phase'] = slot[2], details.get('phase')
        if slot[2]:
            script = details.get('script') or {}
            # $84:8FCA already consumed the upload bit. Keep the sprite
            # and its controller independent, as in x1_intro_portraits.
            fields['image'] = slot[23], (actor.get('animation') or {}).get('frame')
            fields['controllerImage'] = slot[23], script.get('image')
            fields['imageTimer'] = slot[19], script.get('remaining')
            fields['animationCursor'] = word(slot, 20), script.get('cursor')
            fields['animationFlags'] = slot[15], script.get('flags')
    elif code == 0x36:
        fields['counter'] = slot[0x34], details.get('counter')
        fields['homeX'] = word(slot, 0x37), details.get('homeX')
        fields['pendingContact'] = bool(slot[0x35]), details.get('pendingContact')
        if slot[1] == 4:
            # $83:DE30/DE43. These bytes are live only during slowdown.
            fields['quadrant'] = slot[0x36], details.get('quadrant')
            fields['slowdownHorizontal'] = slot[0x1F], details.get('slowdownHorizontal')
            fields['slowdownUpward'] = slot[0x1E], details.get('slowdownUpward')
    elif code == 0x53:
        fields['counter'] = slot[0x33], details.get('counter')
    elif code == 0x54:
        # The rolling/falling motion byte is +2. Destruction changes the
        # outer routine to 4 and resets the motion byte.
        fields['phase'] = 4 if slot[1] == 4 else slot[2], details.get('phase')
        for field, offset in (('groundTick', 0x34), ('growthStep', 0x33), ('gravity', 0x1E), ('contact', 0x2B)):
            fields[field] = slot[offset], details.get(field)
        fields['image'] = slot[23] & 127, details.get('image')
        fields['imageTimer'] = slot[19], details.get('remaining')
    elif code == 0x57:
        fields['remaining'] = word(slot, 0x33), details.get('remaining')
        if slot[1] == 4:
            fields['spawnCounter'] = slot[0x35], details.get('spawnCounter')


def item_fields(actor, slot, details, fields):
    code = slot[10]
    if code in (1, 2):
        fields['small'] = bool(slot[11] & 127), actor['type'] in (ITEM + 'SmallHealthRecover', ITEM + 'SmallAmmoRecover')
        # Ammo enters action 6 on pickup. $81:E05D can hold this action
        # during timed credit before the retirement phase is selected.
        collected = slot[2] == 6 and (code == 1 or slot[1] == 4)
        fields['collected'] = collected, details.get('collected')
        if code == 1 and not (slot[11] & 127) and actor['type'] == ITEM + 'BigAmmoRecover':
            # $AF:A819 repeats image 2. Both cursor and timer select the
            # host frame. $81:DF11..DF2E skips submission during launch even
            # though Item.Visible remains true (see Item.OnPostRender).
            index, extra = divmod(word(slot, 20) - 0xA819, 3)
            tick = None
            if (not extra and 0 <= index < 4 and slot[19] in (1, 2) and slot[22] == 7
                    and slot[23] & 127 == (1, 2, 3, 2)[index] and slot[15] == (128 if index == 3 else 0)):
                tick = index * 2 + 2 - slot[19]
            fields['animationFrame'] = tick, (actor.get('animation') or {}).get('frame')
            visible, hidden = actor.get('visible'), actor['state'].get('hiddenNext')
            enabled = visible and not hidden if type(visible) is bool and type(hidden) is bool else None
            fields['drawEnabled'] = bool(slot[14] & 128), enabled
    elif code == 9:
        fields['mode'] = slot[1], details.get('mode')
        fields['delay'] = slot[47], details.get('delay')
        fields['attributes'] = slot[17], details.get('attributes')
        fields['palette'] = slot[24], details.get('palette')
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['verticalVelocity'] = vertical(actor, slot)
    elif code == 0x0B:
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['collected'] = slot[2] == 6, details.get('collected')
        # HeartTank's four native images each span eleven host ticks.
        image, ticks = slot[23] & 127, slot[19]
        if image < 4 and 1 <= ticks <= 11 and slot[22] == 0x38 and word(slot, 20) == 0xBEB6 + 3 * image:
            fields['animationFrame'] = image * 11 + 11 - ticks, (actor.get('animation') or {}).get('frame')
        else:
            fields['animationFrame'] = None, None


def penguin_child_fields(actor, slot, details):
    # $81:BF18/BF52 initialize the link and integer coordinates on
    # reservation. Both $1A variants preserve the previous list at +12.
    name = actor['type']
    parameter = int(name == PENGUIN_SCULPTURE)
    if slot[11] != parameter:
        return {'parameter': (slot[11], parameter)}
    fields = {'position': position(actor, slot), 'lifecycle': lifecycle(actor, slot),
              'parameter': (slot[11], parameter), 'bossLink': (word(slot, 12), details.get('bossLink')),
              'phase': (slot[1], details.get('phase'))}
    if not slot[1] or actor['state']['spawning']:
        return fields
    fields['visible'] = bool(slot[14] & 128), actor.get('visible')
    fields['queue'] = slot[18], details.get('queue')
    fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
    if name != PENGUIN_SNOW:
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
    # $81:BC56 stores VY for the arcs. Linear ice and breath only update
    # X. Sculpture velocity remains stale until the first descent.
    if name == PENGUIN_SCULPTURE:
        if slot[1] >= 6:
            fields['velocity'] = velocity(actor, slot)
    elif name == PENGUIN_ICE and slot[1] in (2, 4):
        fields['velocity'] = velocity(actor, slot)
    else:
        fields['horizontalVelocity'] = horizontal(actor, slot)
    if name == PENGUIN_SNOW:
        fields['lifetime'] = slot[0x34], details.get('lifetime')

    # $AF:D097/D0B9/D100. Derive the script cell from the displayed
    # sequence and expanded frame, independently of the movement clock.
    anim = actor.get('animation') or {}
    frame, sequence = anim.get('frame'), anim.get('sequence')
    script = {}
    if type(frame) is int:
        if name == PENGUIN_SNOW and sequence == 'Snow' and 0 <= frame < 15:
            script = dict(image=32 + frame if frame < 10 else 17 + frame, remaining=1,
                          cursor=0xD0B9 + 3 * frame, flags=128 if frame == 14 else 0)
        elif name == PENGUIN_SCULPTURE and sequence == 'Sculpture' and 0 <= frame <= 57:
            image = frame // 19
            script = dict(image=image, remaining=details.get('remaining'),
                          cursor=0xD100 + 3 * image, flags=128 if image == 3 else 0)
        elif name == PENGUIN_ICE and sequence == 'Ice' and frame == 0:
            script = dict(image=21, remaining=4, cursor=0xD097, flags=128)
    clock(fields, slot, script)
    return fields


def child_fields(actor, slot, details, fields):
    code = slot[10]
    if code in (0x13, 0x27):
        # $83:A674 / $83:AE5C initialize 96 on dispatch one. The zero
        # remainder retires the record, so no live age follows from zero.
        left = slot[0x39 if code == 0x13 else 0x38]
        age = 97 - left if 1 <= left <= 96 else None
        fields['shotAge'] = age, (actor.get('timers') or {}).get('age')
    elif code == 0x25:
        # $83:AD88 initializes these fields on the first projectile visit.
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
        fields['phase'] = slot[1], details.get('phase')
        fields['subphase'] = slot[2], details.get('subphase')
        fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        clock(fields, slot, details.get('script') or {})
    elif code in (3, 0x22, 0x23):
        fields['velocity'] = velocity(actor, slot)
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        clock(fields, slot, details.get('script') or {})
    elif code == 0x0A:
        # $82:8BF3 initializes only VX. VY is stale even in flight.
        fields['horizontalVelocity'] = horizontal(actor, slot)
    elif code == 0x0B:
        fields['phase'] = slot[1], details.get('phase')
        fields['image'] = slot[23] & 127, details.get('image')
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        if slot[1] in (4, 6, 8):
            fields['fuseStage'] = slot[0x37], details.get('fuseStage')
            fields['fuseRemaining'] = slot[0x38], details.get('fuseRemaining')
    elif code == 0x16:
        fields['imageTimer'] = slot[19], details.get('remaining')
        # x1_intro_stun: the two host sequences index separate portions
        # of assembly $52, including the attached, hidden contact phase.
        anim = actor.get('animation') or {}
        start = {'Stun': 53, 'Shock': 55}.get(anim.get('sequence'))
        frame = anim.get('frame')
        fields['step'] = slot[2], {53: 0, 55: 2}.get(start)
        fields['image'] = slot[23] & 127, start + frame if start and type(frame) is int else None


def explosion_age(slot):
    # X1SmallExplosionEffect.Import. The same image occurs twice at
    # different script addresses. Neither image alone determines the age.
    durations = (1, 2, 3, 3, 3, 3, 3, 2, 2)
    images = (5, 6, 5, 7, 8, 9, 10, 11, 13)
    index, remainder = divmod(word(slot, 20) - 0xA85D, 3)
    if (not remainder and 0 <= index < len(durations) and 1 <= slot[19] <= durations[index]
            and slot[22] == 8 and slot[23] & 127 == images[index]):
        return sum(durations[:index+1]) - slot[19]
    return None


def effect_fields(actor, slot, details, fields):
    code = slot[10]
    name = actor['type']
    if code in (0x22, 0x23, 0x24, 0x25):
        # $82:F618 leaves stationary impacts' prior speeds intact. The
        # moving pieces also advance on hidden dispatches.
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['velocity'] = velocity(actor, slot)
        clock(fields, slot, details)
        for field, offset in (('attributes', 17), ('sheet', 22), ('gravity', 30)):
            fields[field] = slot[offset], details.get(field)
        if code in (0x22, 0x23):
            fields['palette'] = slot[24], details.get('palette')
        else:
            fields['animationFrame'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
        return
    if code == 0x21:
        fields['visible'] = bool(slot[14]), actor.get('visible')
        fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
        return
    if code in (2, 9, 0x0B, 0x0F, 0x10, 0x11, 0x12, 0x1F, 0x2B, 0x2C, 0x2D, 0x30, 0x31):
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
    if name == ARMOR_EFFECT:
        # $83:CD18 writes a source word only for followers. The landing
        # trail keeps both old speed words and the previous +$0C.
        if code == 0x2C:
            fields['source'] = word(slot, 12), details.get('source')
        fields['sheet'] = slot[22], details.get('sheet')
        clock(fields, slot, details)
        return
    if name in (TOMBOT_DUST, TOMBOT_FRAGMENT):
        # $88:EA48 toggles +$0B before each fragment's bounds test. The
        # takeoff plume instead uses $82:F905 and keeps the old X speed.
        clock(fields, slot, details.get('script') or {})
        fields['gravity'] = slot[30], details.get('gravity')
        if name == TOMBOT_FRAGMENT:
            fields['velocity'] = velocity(actor, slot)
            fields['parameter'] = slot[11], details.get('parameter')
            fields['tick'] = slot[2], details.get('tick')
            fields['queue'] = slot[18], details.get('queue')
        else:
            fields['verticalVelocity'] = vertical(actor, slot)
        return
    if name in (FLASH, BATTON_TRAIL, TORTOISE_LAUNCH, ARMOR_TRAIL, ARMOR_FLASH, ARMOR_DUST, WALL_DUST,
                EFFECT + 'X1HurtPulse', EFFECT + 'X1DashDust', EFFECT + 'X1BossSmoke',
                ENEMY + 'TurnCannon.TurnCannonSmoke'):
        clock(fields, slot, details)
    if code == 2 and slot[11] == 5:
        age = explosion_age(slot)
        frame = min(21, age + 1) if age is not None else None
        fields['explosionAge'] = age, (actor.get('timers') or {}).get('age')
        fields['animationFrame'] = frame, (actor.get('animation') or {}).get('frame')
    elif code == 0x31:
        fields['verticalVelocity'] = vertical(actor, slot)
    elif code in (0x0F, 0x12, 0x2B, 0x2D):
        fields['velocity'] = velocity(actor, slot)
        if name == SNOWBALL_DEBRIS:
            # $83:F9AC replaces the spawn variant with slot parity.
            fields['parameter'] = slot[11], details.get('parity')
            fields['tick'] = slot[16], details.get('tick')
            fields['sheet'] = slot[22], details.get('sheet')
            fields['gravity'] = slot[30], details.get('gravity')
            clock(fields, slot, details)
        if code in (0x0F, 0x2D):
            fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
        if code == 0x2D:
            # $83:FA36 installs the script immediately. +$0B is residue,
            # while +$02 and +$10 are the live clamp phase and countdown.
            fields['phase'] = slot[2], details.get('phase')
            fields['clampTimer'] = slot[16], details.get('timer')
            fields['controllerImage'] = slot[23] & 127, details.get('image')
            fields['imageTimer'] = slot[19], details.get('remaining')
            fields['animationCursor'] = word(slot, 20), details.get('cursor')
            fields['animationFlags'] = slot[15], details.get('flags')
    elif name == EFFECT + 'X1LemonImpact':
        # $84:A524 writes a pointer here, not a horizontal velocity.
        fields['sourceShot'] = word(slot, 26), details.get('sourceShot')
        image, ticks = slot[23] & 127, slot[19]
        # x1_lemon_impacts: seven submitted poses, counted before the
        # managed animation advances. Keep unreviewed cursors unavailable.
        age = {(0, 4): 0, (0, 3): 1, (0, 2): 2, (0, 1): 3, (1, 2): 4, (1, 1): 5, (2, 2): 6}.get((image, ticks))
        if slot[22] != 0x17 or word(slot, 20) != 0xAE57 + 3 * image or slot[15] != (128 if image == 2 else 0):
            age = None
        fields['impactAge'] = age, (actor.get('timers') or {}).get('age')


def semi_fields(actor, slot, details, fields):
    # x1-intro/semicharged.md and BusterSemiCharged.RenderAnimation.
    # Contact can change +01 to 8 before the old script is replaced.
    cursor, image = word(slot, 20), slot[23] & 127
    native = cell = None
    if slot[22] == 14:
        if cursor in range(0xAB41, 0xAB50, 3) and image <= 3:
            native, cell = 0, image
        elif cursor in range(0xAB52, 0xAB5E, 3) and 4 <= image <= 6:
            native, cell = 1, image
        elif cursor in range(0xAB60, 0xAB6C, 3) and image <= 1:
            native, cell = 2, image + 7

    state = actor['state'].get('id')
    age = (actor.get('timers') or {}).get('age')
    ticks = details.get('impactTicks')
    pose = script = None
    if type(state) is int:
        if state == 0 and type(age) is int and 1 <= age <= 10:
            index, elapsed = divmod(age - 1, 2)
            pose = min(index, 3)
            script = [0xAB41 + 3 * index, 2 - elapsed, (0, 4, 8, 12, 140)[index]]
        elif state == 1 and type(age) is int and age > 10:
            # $81:A377 consumes the first flight tick on entry.
            tick = (age - 10) % 6
            pose = (4, 4, 5, 6, 6, 5)[tick]
            index = (0, 0, 1, 2, 2, 3)[tick]
            script = [0xAB52 + 3 * index, 2 if tick in (0, 3) else 1, 128 if tick == 5 else 0]
        elif state == 2 and type(ticks) is int and 1 <= ticks <= 10:
            # $81:A3D9. The impact has its own countdown. Its final
            # two entries use the same cell and different script flags.
            if ticks > 8:
                index, left = 0, ticks - 8
            elif ticks > 4:
                index, left = 1, ticks - 4
            elif ticks > 2:
                index, left = 2, ticks - 2
            else:
                index, left = 3, ticks
            pose = 8 if index == 1 else 7
            script = [0xAB60 + 3 * index, left, 128 if index == 3 else 0]
    fields['semiState'] = native, state
    fields['semiCell'] = cell, pose
    if native in (0, 1):
        fields['semiClock'] = [cursor, slot[19], slot[15]], script
    return pose - 7 if state == 2 and pose is not None else pose, script


def semi_dispatch(actor, details, state, age):
    # $81:A320 restores the previous action after a lethal hit. Neither
    # the saved point nor the scan exclusion can identify that one visit.
    if state == 2:
        ticks = details.get('impactTicks')
        if type(ticks) is int and 1 <= ticks <= 10:
            return 8, 4 if ticks == 1 else 2, 0
        return None, None, None
    if state not in (0, 1) or not (1 <= age <= 10 if state == 0 else age > 10):
        return None, None, None
    if details.get('pendingImpact') is not None:
        return 8, 0, 0  # $84:9E7F clears both the action and latch.
    kill = actor['timers'].get('kill')
    if actor.get('visible') is False and type(kill) is int and kill > 0:
        return 8, 4, int(age not in (1, 10))  # $81:A331 leaves +3 alone.
    pierced = details.get('pierced')
    phase = (6 if pierced else 2) if type(pierced) is bool else None
    # $81:A352 selects free flight before $81:A371 initializes it.
    return phase, 2 if age >= 10 else 0, int(age not in (1, 10))


def shot_record_fields(actor, slot, details, fields, image, script):
    # $80:D439 saves the previous integer words. $84:9ED3..9EDC only
    # replaces the contact words on a hit, so they can outlive the shooter.
    record = details.get('shotRecord') or {}
    fields['status'] = slot[0], record.get('status')
    fields['scanExclusion'] = slot[48], record.get('scanExclusion')
    for name, at in (('previousPixels', 0x22), ('contactWords', 0x33)):
        fields[name] = [word(slot, at, True), word(slot, at + 2, True)], record.get(name)

    state = actor['state'].get('id')
    age = (actor.get('timers') or {}).get('age')
    basic = type(details.get('gunPose')) is int and type(state) is int and type(age) is int and age > 0
    phase = action = step = pointer = table = None
    if not basic:
        image = script = None
    elif slot[10] == 1:
        table = 14
        phase, action, step = semi_dispatch(actor, details, state, age)
        # $81:A368 follows the descriptor selected by the actual hitbox.
        # It remains latched during the terminal sequence.
        contact = details.get('contactAge')
        if type(contact) is int and 0 <= contact <= 10 and state in (0, 1, 2):
            pointer = 0xBE31 if contact == 10 else 0xBE21 + 4 * min(3, contact // 2)
    else:
        table, pointer = 8, 0xBE1D
        speed = actor.get('velocity')
        if (isinstance(speed, list) and len(speed) == 2 and type(speed[1]) is int and speed[1] == 0
                and state in (0, 1)):
            # $81:A28F advances once per visible flight visit. Reflection
            # uses $81:A294 and has no comparable uninterrupted clock.
            tick = (age - 1) % 4
            image = 12 if tick < 2 else 4
            script = [0xA855 if tick < 2 else 0xA858, 2 - (tick & 1), 0 if tick < 2 else 128]
            exclusion = record.get('scanExclusion')
            if state == 0:
                phase = 2
            elif details.get('pendingImpact') is not None and type(exclusion) is int:
                phase = {0: 6, 1: 8}.get(exclusion)

    fields['parameter'] = slot[11], 0 if basic else None  # $81:93EB / $81:947B
    fields['phase'] = slot[1], phase
    if slot[10] == 1:
        fields['action'] = slot[2], action
        fields['step'] = slot[3], step
    fields['hitboxPointer'] = word(slot, 32), pointer
    fields['animationTable'] = slot[22], table
    cursor, remaining, flags = script or (None, None, None)
    clock(fields, slot, dict(image=image, cursor=cursor, remaining=remaining, flags=flags))


def buster_fields(actor, slot, details, fields):
    # $81:941E stores an already doubled byte offset, as in X1ArmBusterControl.GunPose.
    fields['direction'] = 4 if slot[17] & 64 else 1, actor['state'].get('direction')
    fields['gunPose'] = slot[0x3C], details.get('gunPose')
    image = script = None
    if slot[10] == 0:
        fields['lemonState'] = {2: 0, 4: 0, 6: 1, 8: 1}.get(slot[1]), actor['state'].get('id')
        pending = slot[1] in (6, 8)
    else:
        image, script = semi_fields(actor, slot, details, fields)
        # $81:A3C4. The immediate offscreen release (8, 4) has no contact.
        pending = slot[1] == 8 and slot[2] == 0
    shot_record_fields(actor, slot, details, fields, image, script)
    if pending:
        fields['pendingImpact'] = [word(slot, k, True) for k in (0x33, 0x35)], details.get('pendingImpact')


def measurements(pool, actor, slot):
    """Return native and managed pairs only after the common selector check."""
    details = actor.get('nativeActor') or {}
    name, code = actor['type'], slot[10]
    if name in (SNOWBALL_DUST, BATTON_TRAIL) and (pool != 'effect' or code != 0x10):
        return {}
    if pool == 'event':
        return event_fields(actor, slot, details)
    if pool == 'item' and name == PENGUIN_LEVER:
        # $81:B5CC reserves an item, retaining the previous position,
        # parameter and queue. $87:EF92 initializes the script next pass.
        fields = {'position': position(actor, slot), 'lifecycle': lifecycle(actor, slot),
                  'visible': (bool(slot[14] & 128), actor.get('visible')),
                  'phase': (slot[1], details.get('phase')),
                  'bossLink': (word(slot, 12), details.get('bossLink')),
                  'queue': (slot[18], details.get('queue'))}
        if slot[1] and not actor['state']['spawning']:
            fields['travelTicks'] = slot[0x1A], details.get('travelTicks')
            fields['pullRequest'] = bool(slot[0x1B]), details.get('pullRequested')
            fields['stormDirection'] = bool(slot[17] & 64), details.get('stormDirection')
            clock(fields, slot, details)
        return fields
    if pool == 'item' and name in (MARKER, DOOR):
        # $80:F364 returns without setting a phase on selector 00.
        # $80:D329 skips the two position stores on frozen door visits.
        fields = {'position': position(actor, slot),
                  'status': (slot[0], details.get('status')),
                  'phase': (slot[1], details.get('phase')),
                  'parameter': (slot[11], details.get('parameter')),
                  'eventLink': (word(slot, 12), details.get('eventLink')),
                  'previous': ([word(slot, 0x22), word(slot, 0x24)], details.get('previous'))}
        if name == DOOR:
            fields['lifecycle'] = lifecycle(actor, slot)
            fields['anchor'] = word(slot, 0x1A), details.get('anchor')
            fields['entrySpeed'] = word(slot, 0x1C), details.get('entrySpeed')
        return fields
    if name == LIGHT:
        # Temporary effect $19 occupies a marker, not the light's own position.
        return {}
    if pool == 'enemy' and code == 0x1A:
        return carrier_fields(actor, slot, details)
    if pool == 'effect' and code == 0x0A and name == READY:
        return ready.measurements(actor, slot)
    if pool == 'effect' and code == 8 and name in (PENGUIN_BLOCK, PENGUIN_SHARD):
        # $81:BF8F can allocate behind the small-effect scan. The owner,
        # integer positions and launch speeds are valid before dispatch.
        fields = {'position': position(actor, slot), 'lifecycle': lifecycle(actor, slot),
                  'phase': (slot[1], details.get('phase')),
                  'parameter': (slot[11], details.get('parameter')),
                  'bossLink': (word(slot, 12), details.get('bossLink'))}
        if slot[11] != details.get('parameter') or bool(slot[11]) != (name == PENGUIN_SHARD):
            return fields
        if name == PENGUIN_SHARD:
            fields['velocity'] = velocity(actor, slot)
        if slot[1] and not actor['state']['spawning']:
            fields['visible'] = bool(slot[14] & 128), actor.get('visible')
            fields['attributes'] = slot[17], details.get('attributes')
            fields['queue'] = slot[18], details.get('queue')
            fields['sheet'] = slot[22], details.get('sheet')
            fields['tile'] = slot[24], details.get('tile')
            if name == PENGUIN_SHARD:
                fields['gravity'] = slot[30], details.get('gravity')
            else:
                fields['freezeTicks'] = word(slot, 26), details.get('freezeTicks')
            clock(fields, slot, details)
        return fields
    if pool == 'effect' and code == 0x2A:
        # $83:F51A..F74A. The small record drives an HDMA task. +1/+2
        # are a dispatch pair, +6 selects the short window. Positions and
        # submission bits belong to neither the panel nor its portraits.
        fields = {'windowPhase': ([slot[1], slot[2]], WINDOW_PHASES.get(details.get('window')))}
        if name != capsule.WINDOW:
            fields['introFarewell'] = {0: True, 1: False}.get(slot[6]), details.get('introFarewell')
        if slot[1]:
            fields['windowExtent'] = [slot[26], slot[27]], [details.get('halfWidth'), details.get('halfHeight')]
        return fields

    if name in capsule.ENEMIES or name in capsule.EFFECTS:
        return capsule.measurements(actor, slot)

    if pool == 'child' and code in (6, 0x1A) and name in (PENGUIN_ICE, PENGUIN_SNOW, PENGUIN_SCULPTURE):
        return penguin_child_fields(actor, slot, details)
    if pool == 'child' and code == 9:
        # The Crusher head is already a live sprite during the undrawn
        # setup tick. $82:85B4 only initializes HP on the next dispatch.
        fields = {'position': position(actor, slot), 'velocity': velocity(actor, slot),
                  'visible': (bool(slot[14] & 128), actor.get('visible'))}
        if slot[1] and not actor['state']['spawning']:
            fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
            if slot[14] & 128:
                fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
        return fields
    fields = {'position': position(actor, slot), 'lifecycle': lifecycle(actor, slot)}
    if pool == 'child' and code == 0x16:
        # $81:B3E3 replaces the inherited speeds and health on the
        # hidden aim pass. Attachment keeps the programmed speeds.
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['velocity'] = velocity(actor, slot)
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
    if pool == 'shot' and code == 0x1C:
        # $88:A744 stores the shooter's address. +$1A/+1C keep the
        # previous weapon's words until $81:A5CA, before movement starts.
        fields['source'] = word(slot, 12), details.get('source')
        fields['phase'] = slot[1], details.get('phase')
        fields['step'] = slot[2], details.get('step')
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['velocity'] = velocity(actor, slot)
        if slot[1] and not actor['state']['spawning']:
            fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
            fields['imageTimer'] = slot[19], details.get('remaining')
        return fields
    if (pool == 'item' and code == 8) or (pool == 'child' and code == 0x0D):
        # The ship reserves the deck without touching its coordinates. A
        # child gets integer muzzle coordinates. Both retain HP and speed
        # until the next dispatch, with submission disabled in the meantime.
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        fields['health'] = (slot[0x27] & 127) << 16, actor.get('health')
        missile = False
        if pool == 'child':
            missile = details.get('missile')
            parameter = (0x0D if missile else 0) if type(missile) is bool else None
            fields['parameter'] = slot[11], parameter
            if slot[11] != parameter:
                return fields
        if pool == 'item':
            # The reservation uses twice the parent subtype. Custom geometry
            # without an original placement leaves this field unavailable.
            fields['parameter'] = slot[11], details.get('parameter')
        if not missile:
            fields['phase'] = slot[1], details.get('phase')
            fields['velocity'] = velocity(actor, slot)
        if slot[1] and not actor['state']['spawning']:
            fields['image'] = slot[23] & 127, (actor.get('animation') or {}).get('frame')
            if pool == 'item':
                fields['gravity'] = slot[30], details.get('gravity')
        return fields
    if pool == 'enemy' and code == 0x0B and slot[1]:
        # run_x1_penguin_begin_replay.verify_axemax_clocks: the pile stays
        # at the old root while its lumberjack owns the active body record.
        fields['position'] = fields['position'][0], details.get('bodyPosition')
    if pool == 'enemy' and code == 0x22:
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
    if pool == 'effect' and code == 0x21:
        fields['horizontalVelocity'] = horizontal(actor, slot)
    if pool == 'effect' and code in (0x22, 0x23, 0x24, 0x25):
        fields['phase'] = slot[1], details.get('phase')
        fields['parameter'] = slot[11], details.get('variant')
    if pool == 'effect':
        # Some effects share dispatchers but use incompatible scratch layouts.
        snow = code == 0x10 and slot[11] == 0x27
        if snow and dispatch(pool, actor) != code:
            return {}
        expected = {EFFECT + 'X1SmallExplosionEffect': 5, EFFECT + 'X1LemonImpact': 1,
                    ENEMY + 'TurnCannon.TurnCannonSmoke': 0,
                    FLASH: 14 if code == 0x10 else 1, EFFECT + 'X1HurtPulse': 0,
                    EFFECT + 'X1DashDust': 0, EFFECT + 'X1BossSmoke': 0x80,
                    ARMOR_FLASH: 0x0D, ARMOR_TRAIL: 0x0C if code == 0x2C else 0x0B,
                    ARMOR_DUST: 0, ARMOR_EFFECT: details.get('parameter'), WALL_DUST: 13, TOMBOT_DUST: 0,
                    X1 + 'CrusherBurst': 0,
                    TORTOISE_LAUNCH: 0x28, SNOWBALL_DUST: 0x27, BATTON_TRAIL: 0x0C}.get(name)
        if expected is not None:
            fields['parameter'] = slot[11], expected
            if slot[11] != expected:
                if snow or name == SNOWBALL_DUST:
                    return {'parameter': fields['parameter']}
                return fields
    elif pool == 'child' and code == 0x13:
        # $87:9AAB stores five at admission. The diagonal constructor
        # uses script five directly and leaves +0B unmodified.
        fields['horizontalVelocity'] = horizontal(actor, slot)
        fields['parameter'] = slot[11], 5
        if slot[11] != 5:
            return fields
    elif pool == 'child' and code == 8:
        fields['part'] = slot[12], 2 if name == ENEMY + 'AxeMax.AxeMaxTrunkBase' else 3
    elif pool == 'enemy' and code == 0x2D:
        fields['bone'] = bool(slot[11]), name == X1 + 'BattonBone'

    # These adapters explicitly keep the old speed until the first dispatch.
    if ((pool == 'child' and code in (8, 0x0B, 0x25, 0x27)) or (pool == 'item' and code in (1, 2, 0x0B))
            or (pool == 'enemy' and code == 0x16) or name == EFFECT + 'X1BossSmoke'):
        fields['velocity'] = velocity(actor, slot)
    if not slot[1] or actor['state']['spawning']:
        return fields

    if pool == 'enemy':
        enemy_fields(actor, slot, details, fields)
    elif pool == 'item':
        item_fields(actor, slot, details, fields)
    elif pool == 'shot':
        fields['visible'] = bool(slot[14] & 128), actor.get('visible')
        if code in (0, 1):
            buster_fields(actor, slot, details, fields)
        fields['velocity'] = velocity(actor, slot)
    elif pool == 'child':
        child_fields(actor, slot, details, fields)
    elif pool == 'effect':
        effect_fields(actor, slot, details, fields)
    return fields
