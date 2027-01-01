"""Check diagnostic MovieSceneTrace output against BK2 inputs and pinned low WRAM offline."""
import argparse
from collections import Counter
from contextlib import nullcontext
from functools import lru_cache
import gzip
import hashlib
import io
import json
from pathlib import Path
import re
import zipfile
import zlib

try:
    from compression import zstd
except ImportError:  # Keep uncompressed and gzip traces available before Python 3.14.
    zstd = None

from movie_identity import inspect_movie
from movie_scene_actors import claims
from movie_scene_actor_fields import obj_priority, validate_draw
import movie_scene_controller_x1
import movie_scene_controller_x2
import movie_scene_controller_x3
import movie_scene_globals
from movie_scene_x1_password import PasswordComparison
from x1_password_screen import intro_password
from verified_movies import ROOT, require, unique_fields


SIZE = 8192
# DemoStart values printed after the managed BK2 decoder validates the archive.
MOVIE_STARTS = ('PowerOn', 'CoreState', 'SaveRam', 'InputsOnly', 'XSharpSnapshot')
BUTTONS = dict(zip(('Left', 'Up', 'Right', 'Down', 'Y', 'B', 'A', 'X', 'L', 'R', 'Start', 'Select'),
                   (1 << bit for bit in range(12))))
DEFAULT_KEY = 'LogKey:#Reset|Power|#P1 Up|P1 Down|P1 Left|P1 Right|P1 Select|P1 Start|P1 Y|P1 B|P1 X|P1 A|P1 L|P1 R|'
# Reviewed controller families only. Substates and actor-specific transitions are separate domains.
FAMILIES = {0: ('STAND',), 2: ('PRE_WALK',), 4: ('WALK',), 6: ('JUMP', 'GOING_UP'), 8: ('FALL',)}
X23 = {**FAMILIES, 0x10: ('WALL_JUMP',), 0x12: ('WALL_SLIDE',),
       0x14: ('PRE_DASH', 'DASH'), 0x20: ('POST_DASH',)}
# The X1 wall and dash records share these states. Only the reviewed
# climbing and moving ladder actions are projected from X1.
X1 = {**X23, 10: ('LAND',), 14: ('TAKING_DAMAGE',),
      0x26: ('TOP_LADDER_CLIMB',), 0x2A: ('LADDER',)}
X1_ACTIVITY = {(False, False): 'bothInactive', (True, True): 'bothActive',
               (False, True): 'managedOnly', (True, False): 'nativeOnly'}
# X2-specific landing, ladder and teleport families are also used by the
# CSV-only reader. See physics-ladders.md, physics-top-ladder-descent.md
# and LevelAnimationSmoke.RunX2Opening.
X2 = {**X23, 0x0A: ('LAND',), 0x24: ('PRE_LADDER_CLIMB',),
      0x26: ('TOP_LADDER_CLIMB',), 0x28: ('TOP_LADDER_DESCEND',), 0x2A: ('LADDER',)}
# X3 $04:85B8 handles landing and $04:861C enters recoil.
X3 = {**X23, 0x0A: ('LAND',), 0x0E: ('TAKING_DAMAGE',)}
FIELDS = ('position', 'velocity', 'health', 'camera', 'rng', 'stage', 'checkpoint', 'controllerFamily',
          'image', 'imageTimer', 'bounds', 'requestedBounds', 'motionCameraHealthRng',
          'playerObjPriority') + movie_scene_globals.FIELDS
ERRORS = (OSError, EOFError, ValueError, TypeError, KeyError, IndexError, AttributeError, zlib.error, zipfile.BadZipFile)
if zstd is not None:
    ERRORS += (zstd.ZstdError,)


def document(path):
    return json.loads(path.read_text(encoding='utf-8-sig'), object_pairs_hook=unique_fields)


def controls(path, identity):
    """Decode by name as in Bk2MovieFile.ReadInput. Compare the keys, not just the length."""
    raw = path.read_bytes()
    require(hashlib.sha256(raw).hexdigest() == identity['movieSha256'], 'BK2 changed during inspection')
    with zipfile.ZipFile(io.BytesIO(raw)) as archive:
        lines = [s.strip() for s in archive.read('Input Log.txt').decode('utf-8-sig').splitlines() if s.strip()]
    require(lines and lines[0] == '[Input]' and lines[-1] == '[/Input]', 'Bad BK2 timeline')
    key = lines[1] if lines[1].startswith('LogKey:') else DEFAULT_KEY
    schema = [[name.strip() for name in group.split('|') if name.strip()]
              for group in key[7:].split('#') if group]
    names = [name for group in schema for name in group]
    values = {'P1 ' + name: bit for name, bit in BUTTONS.items()}
    require(len(set(names)) == len(names) and any(name in values for name in names) and
            all(name in values or name in ('Reset', 'Power') or name.startswith('P2 ') for name in names),
            'Unsupported BK2 schema')
    result = [None]
    for line in lines[2 if lines[1].startswith('LogKey:') else 1:-1]:
        fields = line.split('|')
        require(len(fields) == len(schema) + 2 and not fields[0] and not fields[-1], 'Bad BK2 groups')
        keys = 0
        for buttons, chars in zip(schema, fields[1:-1]):
            require(len(buttons) == len(chars), 'Bad BK2 input width')
            for name, value in zip(buttons, chars):
                if value not in '. ':
                    require(name in values, 'Unsupported pressed control')
                    keys |= values[name]
        result.append(keys)
    require(len(result) == identity['inputs'] + 1, 'BK2 input count mismatch')
    return result


def reference(identity, entry, captures, root):
    """Resolve a complete raw capture by movie hash. Never substitute another movie with a similar name."""
    native = (entry or {}).get('native') or {}
    key, inputs = identity['movieSha256'], identity['inputs']
    pinned = native.get('sceneSha256')
    if entry:
        require(all(identity[k] == entry[k] for k in ('movieSha256', 'inputs', 'game', 'romSha1', 'core')),
                'Inventory and BK2 disagree')
    if pinned:
        require(native['kind'] == 'low-wram' and native['firstFrame'] == 0 and native['lastFrame'] == inputs,
                'Expected a full low WRAM receipt')
    if native.get('scenePath'):
        path = root / native['scenePath']
        if path.is_file():
            require(pinned, 'Missing retained WRAM digest')
            return path, pinned
    stem = Path(identity['movie']).stem
    for folder in captures:
        for directory in (folder / key, folder / stem, folder / identity['game'].upper() / stem, folder):
            meta = directory / 'metadata.json'
            digest = pinned
            if meta.is_file():
                data = document(meta)
                if data.get('movie_sha256', '').lower() != key:
                    if directory == folder:  # A single capture root can belong to another movie.
                        continue
                    raise ValueError('Wrong movie in capture metadata')
                memory = data.get('scene_memory', {})
                require(data['rom_sha1'].upper() == identity['romSha1'] and
                        data.get('core', data.get('header', {}).get('Core')) == identity['core'] and
                        data.get('input_frames', data.get('frames')) == inputs and
                        data.get('first_captured_frame', 0) == 0 and
                        memory.get('bytes_per_frame', data.get('scene_bytes_per_frame')) == SIZE and
                        memory.get('first_frame', 0) == memory.get('first_address', 0) == 0 and
                        memory.get('frame_count', inputs + 1) == inputs + 1 and memory.get('domain', 'WRAM') == 'WRAM',
                        'Inconsistent native capture metadata')
                digest = memory.get('sha256', data.get('scene_sha256', '')).lower()
                require(digest and (not pinned or pinned == digest), 'Capture conflicts with pinned digest')
            elif (directory == folder and directory.name not in (key, stem)) or not pinned:
                continue
            for name in ('scene.bin', 'scene.bin.gz', 'scene-memory.bin', 'scene-memory.bin.gz'):
                path = directory / name
                if path.is_file():
                    return path, digest
    return None, None


def open_binary(path):
    suffix = path.suffix.lower()
    if suffix == '.zst':
        require(zstd is not None, 'Reading a Zstandard archive requires Python 3.14')
        return zstd.open(path, 'rb')
    return gzip.open(path, 'rb') if suffix == '.gz' else path.open('rb')


# Player.cs builds these atlas rows. Each entry holds the exclusive frame
# limit, atlas cell and X2 sprite-00 image ($2F:A464/A46C/A477/A482).
# Require both the sequence and its actual cell to identify the reviewed sheet.
LADDER_ROWS = {
    'PreLadderClimbing': ((8, 89, 67),),
    'LadderMoving': ((8, 90, 71), (11, 91, 70), (14, 92, 69), (22, 93, 68), (25, 94, 69), (28, 95, 70)),
    'TopLadderClimbing': ((4, 97, 72), (8, 98, 73)),
    'TopLadderDescending': ((4, 99, 73), (8, 100, 72)),
}


def ladder_pose(animation, player):
    sequence = animation['sequence']
    frame = animation.get('frame')
    if type(frame) is not int or frame < 0 or type(animation.get('cell')) is not int:
        return None, None
    for end, cell, image in LADDER_ROWS[sequence]:
        if frame >= end:
            continue
        if animation.get('cell') != cell:
            return None, None
        # The mount stops the atlas and runs a separate counter. The
        # controller also distinguishes the last top cell from its marker.
        ticks = player.get('ladderTicks')
        if sequence == 'PreLadderClimbing' or (ticks is not None and sequence != 'LadderMoving'):
            return image, ticks
        # Older rows omit the phase. A completed climb still reports an
        # animating atlas at frame 7, while descent stops on that frame.
        if frame == 7 and 'ladderTicks' not in player and (
                sequence == 'TopLadderClimbing' or sequence == 'TopLadderDescending' and not animation.get('animating')):
            return image, None
        return image, animation.get('timer')
    return None, None


def x1_spawn_pose(controller, pose, *, rendered=False):
    """Read the selected X1LandingPose, otherwise the current sheet cell."""
    require(isinstance(pose, dict), 'Invalid X1 spawn pose')
    sequence = pose.get('sequence')
    frame = pose.get('index' if rendered else 'frame')
    if type(frame) is not int:
        return None, None
    if controller == 'SPAWN' and sequence == 'Spawn' and frame == 0:
        cell, image = 0, 60
    elif controller == 'SPAWN_END' and sequence == 'SpawnEnd' and 1 <= frame <= 9:
        # Player.AddPlayerSequences expands SpawnEnd into a beam, a
        # double cell, four singles and a triple. Do not shift the clock.
        cell = min(7, max(2, frame))
        image = (61, 66, 65, 64, 63, 62)[cell - 2]
    else:
        return None, None
    if rendered:
        # RenderX1Cell uses the sequence index. A conflicting declared
        # image cannot be confirmed by the underlying running animation.
        if type(pose.get('image')) is not int or pose['image'] != image:
            return None, None
        ticks = pose.get('ticks')
        require(ticks is None or type(ticks) is int and 1 <= ticks <= 255, 'Invalid X1 spawn clock')
        return image, ticks
    if type(pose.get('cell')) is not int or pose['cell'] != cell:
        return None, None
    if sequence == 'Spawn':
        # The atlas repeats one tick. It does not expose the $AF:A345 hold marker.
        return image, None
    timer = pose.get('timer')
    require(timer is None or type(timer) is int and 1 <= timer <= 3, 'Invalid X1 touchdown clock')
    return image, timer


def managed_pose(actor, game):
    """Project only reviewed presentation choices. Atlas offsets are not native image IDs."""
    x = actor['state']['player']
    if game == 'x1' and x.get('mounted') is not None:
        # The separately registered pilot owns this pose.
        return None, None
    clocks = x if game == 'x2' else (x.get('x1') or {}) if game == 'x1' else {}
    if game == 'x1' and clocks.get('capsule') is not None:
        # The last prepared pose provider wins before armor and movement.
        # Both helmet and bare base frames share the same source image.
        pose = clocks['capsule']
        require(isinstance(pose, dict), 'Invalid X1 capsule pose')
        image, ticks = pose.get('image'), pose.get('ticks')
        base, sheet = pose.get('base'), pose.get('sheet')
        cells = {0: (0, 80), 1: (5, 4), 2: (10, 8), 27: (15, 4), 80: (0, 48)}
        require(type(image) is int and image in cells, 'Invalid X1 capsule image')
        offset, duration = cells[image]
        sheets = ('X1/Capsule/CapsuleCelebrationX1', 'X2/Capsule/CapsuleCelebrationX2',
                  'X3/Capsule/ArmorCapsulePlayerX3') if image == 80 else (
                  'X1/Capsule/CapsuleWaitX1', 'X2/Capsule/CapsuleWaitX2', 'X3/Capsule/CapsuleWaitX3')
        require(type(base) is int and base in (offset, offset + 1) and sheet in sheets and
                type(ticks) is int and 1 <= ticks <= duration, 'Invalid X1 capsule cell or clock')
        return image, ticks
    if game == 'x2' and x.get('x2Scene') is not None:
        pose = x['x2Scene']
        require(isinstance(pose, dict) and type(pose.get('image')) is int and 0 <= pose['image'] < 128 and
                type(pose.get('ticks')) is int and 0 < pose['ticks'] <= 255, 'Invalid X2 scene pose')
        return pose['image'], pose['ticks']
    if x.get('armorImage') is not None:
        arm = x.get('arm', {})
        if arm.get('active'):
            return x['armorImage'], arm.get('remaining')
        ticks = x.get(game + 'ArmorTicks') if game in ('x2', 'x3') else None
        require(ticks is None or type(ticks) is int and 0 < ticks <= 255, f'Invalid {game.upper()} armor clock')
        return x['armorImage'], ticks
    if game == 'x1' and clocks.get('victory') is not None:
        pose = clocks['victory']
        require(isinstance(pose, dict) and type(pose.get('image')) is int and 0 <= pose['image'] < 128 and
                type(pose.get('ticks')) is int and 0 < pose['ticks'] <= 255 and
                type(pose.get('cursor')) is int and 0x8000 <= pose['cursor'] <= 0xFFFF, 'Invalid X1 victory pose')
        return pose['image'], pose['ticks']
    if x.get('dashImage') is not None:
        return x['dashImage'], x.get('x3DashTicks') if game == 'x3' else clocks.get('dashTicks')
    if game == 'x1':
        for name in ('recoil', 'preWalkFiring'):
            pose = clocks.get(name)
            if pose is not None:
                require(isinstance(pose, dict) and type(pose.get('image')) is int and 0 <= pose['image'] < 128 and
                        type(pose.get('ticks')) is int and 0 < pose['ticks'] <= 255, 'Invalid X1 transition pose')
                return pose['image'], pose['ticks']
    if game == 'x3' and x.get('x3Recoil') is not None:
        pose = x['x3Recoil']
        require(isinstance(pose, dict) and type(pose.get('image')) is int and 51 <= pose['image'] <= 53 and
                type(pose.get('ticks')) is int and 0 < pose['ticks'] <= 13, 'Invalid X3 recoil pose')
        return pose['image'], pose['ticks']
    if game == 'x1' and x.get('controllerName') in ('SPAWN', 'SPAWN_END') and x.get('landing') is not None:
        return x1_spawn_pose(x['controllerName'], x['landing'], rendered=True)
    for name in ('landing', 'ladderRequest', 'groundRequest', 'request', 'wall', 'stand', 'air'):
        if x.get(name):
            return x[name]['image'], x[name].get('ticks')
    animation = actor.get('animation') or {}
    sequence = animation.get('sequence')
    if game == 'x1' and sequence in ('Spawn', 'SpawnEnd'):
        return x1_spawn_pose(x.get('controllerName'), animation)
    # X1 $AF:A329 and $AF:A313 use the same atlas rows and durations.
    if game == 'x2' and sequence in LADDER_ROWS or (
            game == 'x1' and 'ladderTicks' in clocks and sequence in ('LadderMoving', 'TopLadderClimbing')):
        return ladder_pose(animation, clocks)
    walk = (0, 1, 3, 6, 9, 12, 14, 16, 19, 22)
    if sequence in ('Walking', 'ShootWalking') and x.get('walkIndex') in walk:
        return (3 if sequence == 'Walking' else 13) + walk.index(x['walkIndex']), x.get('walkTicks')
    if sequence == 'PreWalking':
        return 0x51, x.get('x3PreWalkTicks') if game == 'x3' else clocks.get('preWalkTicks')
    # X2 $2F:A4D1..A4F2 and X3 $3F:CEBD use twelve idle cells.
    # The final X2 loop marker follows the twelfth entry at $2F:A4F5.
    if sequence == 'Stand' and game in ('x2', 'x3'):
        ends = (80, 84, 92, 96, 144, 148, 152, 156, 160, 164, 168, 172)
        t = animation.get('frame')
        if type(t) is not int or t < 0:
            return None, None
        for i, end in enumerate(ends):
            if t < end:
                image = (0, 1, 2, 1)[i % 4]
                if game == 'x3':
                    return image, end - t
                # Older X2 reports identify only the first five cells by
                # frame alone. Require the actual atlas ID for later blinks.
                cell = animation.get('cell')
                if (i >= 5 or 'cell' in animation) and (type(cell) is not int or cell != 8 + i):
                    return None, None
                ticks = animation.get('timer')
                return image, ticks if type(ticks) is int else None
    return None, None


def raw_position(data, address):
    return [int.from_bytes(data[address+k:address+k+3], 'little') << 8 for k in (4, 7)]


X1_TIMERS = {'actionTimer': 0x4E, 'walkingResume': 0x4F, 'dashTimer': 0x52, 'slideTimer': 0x77}


def x1_timer_fields(slot, controller):
    """Compare the managed controller clocks directly with their saved bytes."""
    timers = (controller.get('x1') or {}).get('timers')
    if timers is None:
        return {}
    require(isinstance(timers, dict), 'Invalid X1 movement timers')
    observed = {}
    for name, offset in X1_TIMERS.items():
        value = timers.get(name)
        if value is None:
            continue
        require(type(value) is int and 0 <= value <= 255, f'Invalid X1 movement timer {name}')
        observed['x1' + name[0].upper() + name[1:]] = (slot[offset], value)
    return observed


def x1_saved_controller(controller):
    """Read the independently saved action. Legacy exports kept it in Player.State."""
    x1 = controller.get('x1') or {}
    if 'savedControllerName' in x1:
        return x1['savedControllerName']
    raw = controller.get('controllerName')
    return None if raw in ('HEART_HOLD', 'DOOR_HOLD', 'BOSS_HOLD') else raw


def x1_suspended_owner(data):
    """Identify the caller of $84:9F8A from running records, independently of Player.State."""
    # $81:E725 enters the opening routine. A second door may be in view
    # already, but it has neither negative activity nor phase four.
    for base in range(0x1628, 0x1928, 48):
        if data[base] == 0xFF and data[base+1] == 4 and data[base+10] == 7:
            return 'DOOR_HOLD'
    # $81:BB57 -> $84:A696. Only the initial $02 substate of the
    # defeated Penguin owns the lock, before the first explosion.
    for base in range(0x0E68, 0x1228, 64):
        if (data[base] == 0xFF and data[base+1] == 6 and data[base+3] == 2
                and data[base+10] == 2):
            return 'BOSS_HOLD'
    return None


X1_CAPSULE_DISPATCH = {
    'Queued': 'CAPSULE_WAIT_REQUEST', 'Pending': 'CAPSULE_WAIT_REQUEST',
    'Air': 'CAPSULE_AIR_WAIT', 'Grounded': 'CAPSULE_WAIT', 'Reinitialize': 'CAPSULE_WAIT_REQUEST',
    'CelebrationRequest': 'CAPSULE_CELEBRATION_REQUEST', 'Celebration': 'CAPSULE_CELEBRATION',
    'IdleInitialization': 'STAND',
}


def x1_capsule_family(state, substate, data):
    """Only an active $4D body in the corresponding scene phase identifies a capsule wait."""
    if state not in (0x1E, 0x38) or data is None:
        return None
    for base in range(0x0E68, 0x1228, 64):
        if data[base] != 1 or data[base+1] != 2 or data[base+10] != 0x4D:
            continue
        phase, step = data[base+2], data[base+3]
        # $87:CA7B..CE52. Opening and the message use $1E before
        # acquisition. $87:CCD4 requests it again when centering X.
        # Phase six outlives the message. Only a running $5C hologram
        # can retain the wait there. Its portrait has subtype one.
        dialogue = phase == 6 and step in (0, 1) and any(
            data[n] == 1 and data[n+1] == 2 and data[n+10] == 0x5C and data[n+11] == 0
            for n in range(0x0E68, 0x1228, 64))
        waiting = ((phase == 4 and step in (0, 2, 4)) or dialogue or
                   (phase == 8 and step in (2, 4, 6, 8, 10)))
        if state == 0x1E and waiting:
            return {0: ('CAPSULE_WAIT_REQUEST',), 2: ('CAPSULE_AIR_WAIT',), 4: ('CAPSULE_WAIT',)}.get(substate)
        if state == 0x38 and (phase, step) == (8, 12):
            return {0: ('CAPSULE_CELEBRATION_REQUEST',), 1: ('CAPSULE_CELEBRATION',)}.get(substate)
    return None


def x1_carrier_family(state, substate, data):
    """$84:9FEB requests $1E, then $81:8B79 binds the grounded wait."""
    if (state != 0x1E or substate not in (0, 4) or data is None or len(data) <= 0x1F7A or
            data[0x1F7A] != 0 or data[0xBA9] != 2 or data[0xC16] != 0x1E):
        return None
    # Only a live $1A after both deliveries can own this handoff. Empty
    # records can retain the same action, actor ID or camera limits.
    owners = [a for a in range(0x0E68, 0x1228, 64)
              if data[a] == 1 and data[a+1] == 2 and data[a+10] == 0x1A]
    if len(owners) != 1:
        return None
    a = owners[0]
    step, ticks = data[a+3], data[a+0x33]
    if data[a+2] != 10 or data[a+14] < 2:
        return None
    if substate == 0:
        return ('CARRIER_WAIT_REQUEST',) if step == 4 and ticks == 60 else None
    # The requested edges meet while the displayed bounds still converge.
    if data[0x1E5E:0x1E60] != data[0x1E60:0x1E62]:
        return None
    if (step == 4 and 0 < ticks < 60) or step in (6, 8, 10, 12, 14):
        return ('CARRIER_WAIT',)
    return None


def x1_carrier_dispatch(entities):
    """An explicit null reports no hold. Older captures lack the ownership signal."""
    known = False
    active = []
    for actor in (entities or {}).values():
        if actor.get('type') != 'XSharp.Enemies.X1.RoadAttackerCarrier':
            continue
        detail = actor.get('nativeActor') or {}
        if 'playerHold' not in detail:
            continue
        known = True
        state = actor.get('state') or {}
        slot = actor.get('slot')
        if (not state.get('alive') or state.get('removing') or state.get('spawning') or
                slot not in range(0x0E68, 0x1228, 64) or slot not in (actor.get('ownedSlots') or ())):
            continue
        action = detail['playerHold']
        require(action in (None, 'Request', 'Waiting'), 'Invalid X1 carrier command')
        if action is not None:
            active.append('CARRIER_WAIT_REQUEST' if action == 'Request' else 'CARRIER_WAIT')
    require(len(active) <= 1, 'Multiple X1 carrier commands')
    return known, active[0] if active else None


def x1_controller_fields(state, substate, controller, dispatch=None, saved=None, data=None, entities=None):
    """X1 $84:9F8A saves the current action before a caller suspends the six pools."""
    capsule = x1_capsule_family(state, substate, data)
    carrier = x1_carrier_family(state, substate, data)
    family = capsule or carrier or X1.get(state)
    # X1 $81:89FF distinguishes beam setup, descent and touchdown.
    if state == 0x22 and substate in (0, 2, 4):
        family = ('SPAWN_END',) if substate == 4 else ('SPAWN',)
    x1 = controller.get('x1') or {}
    hold = x1.get('heartHold')
    require(hold is None or type(hold) is bool, 'Invalid heart tank hold')
    # $81:EAD3 and $81:EB62. $18 alone also occurs outside pickups.
    # An older trace without the independent engine flag cannot identify this hold.
    suspended = state == 0x18 and substate == 2 and dispatch == bytes([1]) * 6
    owner = x1_suspended_owner(data) if suspended and data is not None else None
    if owner is not None:
        family = (owner,)
    elif suspended and hold is not None:
        family = ('HEART_HOLD',)
    observed = controller_fields(family, controller, hold)
    # The managed movement command is independent of both WRAM and the
    # currently selected display layer. Preserve the raw State comparison.
    action = x1.get('capsuleDispatch')
    if action is not None:
        require(isinstance(action, str) and action in X1_CAPSULE_DISPATCH, 'Invalid X1 capsule dispatch')
        if family:
            observed['controllerFamily'] = family, X1_CAPSULE_DISPATCH[action]
    elif capsule and 'capsuleDispatch' not in x1:
        observed['controllerFamily'] = family, None
    if (family and not capsule and action is None and data is not None and
            len(data) > 0x1F7A and data[0x1F7A] == 0):
        known, command = x1_carrier_dispatch(entities)
        if command is not None or (carrier and not known):
            observed['controllerFamily'] = family, command
    # Doors and the stage exit retain an unrelated motion command.
    # Existing capsule and carrier ownership take precedence at $1E.
    if not capsule and not carrier and not suspended and action is None:
        script = movie_scene_controller_x1.dispatch(state, substate, x1.get('scripted'), family)
        if script is not None:
            observed['controllerFamily'] = script
    # $84:9FAD restores +$6A. Its stale value after release is irrelevant.
    if suspended and saved in X1:
        observed['x1SavedControllerFamily'] = (X1[saved], x1_saved_controller(controller))
    step = x1.get('kickSubstate')
    if state == 0x10 and step is not None:
        require(type(step) is int and 0 <= step <= 255, 'Invalid X1 wall kick substate')
        observed['x1WallKickSubstate'] = (substate, step)
    return observed


def x2_controller_fields(state, substate, controller, data=None):
    family = X2.get(state)
    if state == 0x22 and substate in (0, 2, 4):
        family = ('SPAWN_END',) if substate == 4 else ('SPAWN',)
    observed = controller_fields(family, controller)
    observed.update(movie_scene_controller_x2.action_fields(
        state, substate, data, controller, observed.get('controllerFamily')))
    observed.update(movie_scene_controller_x2.script_fields(data, controller))
    observed.update(movie_scene_controller_x2.graphics_fields(data, controller))
    observed.update(movie_scene_controller_x2.horizontal_fields(data, controller))
    return observed


def x3_controller_fields(state, substate, controller, data=None):
    family = X3.get(state)
    # $04:8101 posts the teleport. $04:9216..9224 selects its contact phase.
    if state == 0x22 and substate in (0, 2, 4):
        family = ('SPAWN_END',) if substate == 4 else ('SPAWN',)
    observed = controller_fields(family, controller)
    action = movie_scene_controller_x3.dispatch(state, substate, data, controller, observed.get('controllerFamily'))
    if action is not None:
        observed['controllerFamily'] = action
        # $04:D10F saves the request or action in +$6A. $04:D130..D138
        # posts it again on release. Only a verified pickup owns that byte.
        expected, actual = action
        if state == 0x18 and expected in (('HEART_HOLD',), ('HEALTH_HOLD',)):
            saved = X3.get(data[0xA42] & 0x7F)
            if saved:
                retained = controller.get('controllerName') if actual in expected else None
                observed['x3SavedControllerFamily'] = saved, retained
    return observed


def controller_fields(family, controller, hold=False):
    """Compare the active dispatcher and the retained Player.State separately."""
    if not family:
        return {}
    # Legacy and X3 traces can retain the outgoing state for the first
    # two visits. Keep the effective dispatcher independent of the raw
    # state comparison. The exit request already selects the next action.
    age = controller.get('wallJumpAge', 0)
    require(type(age) is int and age >= 0, 'Invalid wall jump age')
    raw = controller.get('controllerName')
    active = 'HEART_HOLD' if hold else raw
    if active not in ('HEART_HOLD', 'DOOR_HOLD', 'BOSS_HOLD') and age in (1, 2):
        active = 'WALL_JUMP'
    return {'controllerFamily': (family, active), 'rawStateFamily': (family, raw)}


def measurements(game, data, row):
    """Use signed 16.16, positive Y down. Compare a captured controller speed even during an encounter hold."""
    def word(a, signed=False):
        return int.from_bytes(data[a:a+2], 'little', signed=signed)

    first = game == 'x1'
    slot, view = (0xBA8, 0x1E4D) if first else (0x9D8, 0x1E5D)
    camera, player, other = row['camera'], row['player'], row['other']
    observed = {}
    if first:
        # BizHawkStart.PlayerInitialized uses +1. An alive bootstrap
        # player exists even through the last READY sample (remaining=0).
        dispatched = other['timing'].get('dispatched')
        if data[slot+1] in (0, 2):
            active = dispatched if player and player['state']['alive'] else False
            observed['x1PlayerActive'] = (data[slot+1] == 2, active)
        # Keep legacy observations when the gate was not exported. Exclude
        # an explicitly undispatched player from all player-derived fields.
        if dispatched is False:
            player = None
            row = dict(row, player=None)
    # $80:EFBE now uses the camera direct page for a menu controller.
    # Compare the actual viewport and both HUD banks in PasswordComparison.
    if camera and not (first and intro_password(data)):
        # X1 Rev 1 $80:E184 writes $1E50 and X2 $00:E104 writes $1E5D
        # after clamping. Legacy exports supply only the tracking position.
        scroll = camera.get('foreground', camera['position']) if game in ('x1', 'x2') else camera['position']
        observed['camera'] = ([word(view) << 16, word(view + 3) << 16], scroll)
        if not first:
            # X2SceneMemory and X3CameraBoundsController store top-left limits in WRAM.
            for field, addresses in [('bounds', (0x1E66, 0x1E68, 0x1E6A, 0x1E6C)),
                                     ('requestedBounds', (0x1E6E, 0x1E70, 0x1E78, 0x1E7E))]:
                left, right, top, bottom = (word(a) for a in addresses)
                if left <= right and top <= bottom:
                    observed[field] = ([left << 16, top << 16, (right + 256) << 16, (bottom + 224) << 16],
                                       camera.get(field))
    observed['rng'] = (word(slot-2), other['rng'])
    observed.update(movie_scene_globals.measurements(game, data, row))
    observed['stage'] = (data[{'x1': 0x1F7A, 'x2': 0x1FAD, 'x3': 0x1FAE}[game]], other['level']['stage'])
    observed['checkpoint'] = (data[{'x1': 0x1F81, 'x2': 0x1FB4, 'x3': 0x1FB5}[game]],
                              other['level'].get('checkpoint'))
    if data[slot+1] == 2 and player and player['state']['alive']:
        x = player['state']['player']
        observed['playerObjPriority'] = obj_priority(player, data[slot:slot+0x80], player=True)
        observed['position'] = (raw_position(data, slot), player['position'])
        observed['velocity'] = ([word(slot+26, True) << 8, -word(slot+28, True) << 8],
                                x.get('controllerVelocity'))
        observed['health'] = ((data[slot+0x27] & 127) << 16, player['health'])
        if first:
            controller = x1_controller_fields(data[slot+2], data[slot+3], x, data[0x1F13:0x1F19],
                                              data[slot+0x6A], data, row.get('entities'))
            if data[slot+2] == 0x2C or x.get('mounted') is not None:
                import movie_scene_x1_ride
                observed.update(movie_scene_x1_ride.measurements(data, row, controller.get('rawStateFamily')))
                return observed
            observed.update(controller)
            observed.update(x1_timer_fields(data[slot:slot+0x80], x))
        elif game == 'x2':
            observed.update(x2_controller_fields(data[slot+2], data[slot+3], x, data))
        else:
            observed.update(x3_controller_fields(data[slot+2], data[slot+3], x, data))
        image, timer = managed_pose(player, game)
        observed['image'] = (data[slot+0x17] & 127, image)
        observed['imageTimer'] = (data[slot+0x13], timer)
    return observed


def score(metrics, frame, observed):
    for key, record in metrics.items():
        if key == 'motionCameraHealthRng':
            parts = [observed.get(k, (None, None)) for k in FIELDS[:5]]
            expected, actual = map(list, zip(*parts))
            if None in actual:
                actual = None
        else:
            expected, actual = observed.get(key, (None, None))
        if key == 'x1PlayerActive' and actual is not None:
            category = X1_ACTIVITY[expected, actual]
            record[category] = record.get(category, 0) + 1
        if actual is None:
            record['unavailable'] += 1
            record.setdefault('firstUnavailable', frame)
        elif (actual in expected if key in ('controllerFamily', 'rawStateFamily',
                                           'x1SavedControllerFamily', 'x2SavedControllerFamily',
                                           'x3SavedControllerFamily')
              else type(actual) is type(expected) and actual == expected):
            record['equal'] += 1
        else:
            record['different'] += 1
            record.setdefault('firstDifference', dict(frame=frame, native=expected, managed=actual))


ENTITY_KEY = re.compile(r'entity:(0|[1-9][0-9]*):([1-9][0-9]*)')


@lru_cache(maxsize=1024)
def _entity_parts(key):
    # Only the numeric parts of a canonical key are stable across frames and movies.
    match = ENTITY_KEY.fullmatch(key)
    return (int(match[1]), int(match[2])) if match else None


def check_identities(row, frame, registry):
    """MovieSceneTrace.Identity assigns generations per managed factory index, independent of WRAM."""
    actors = row['entities']
    message = f'Invalid managed identity at frame {frame}'
    require(isinstance(actors, dict) and row['other']['triggers'].keys() <= actors.keys(), message)
    player = (row['player'] or {}).get('index')
    require(player is None or type(player) is int and player >= 0, message)
    seen = set()
    for key, actor in actors.items():
        require(isinstance(actor, dict) and isinstance(actor.get('type'), str) and actor['type'].strip(), message)
        parts = _entity_parts(key)
        require(parts is not None, message)
        index, generation = parts
        declared = actor.get('index', index)
        require(type(declared) is int and declared == index and index != player and index not in seen, message)
        seen.add(index)
        # The player and camera have separate domains. A generation can
        # advance by more than one between appearances in this registry.
        previous = registry.get(index)
        owner = generation, actor['type']
        require(previous is None or previous == owner or generation > previous[0], message)
        registry[index] = owner


def inventory(actors, data, game, observations):
    # Census only. A link to the same address never proves a slot's identity or its state.
    require(isinstance(actors, dict), 'Expected managed entities by identity')
    links = {}
    logical = hidden = pending = 0
    for key, actor in actors.items():
        require(key and isinstance(actor, dict) and actor.get('type') and vector(actor.get('position'))
                and type(actor.get('slot')) is int and 'visible' in actor and
                (actor['visible'] is None or type(actor['visible']) is bool) and
                type(actor.get('state', {}).get('spawning')) is bool and type(actor['state'].get('alive')) is bool,
                'Invalid managed actor')
        validate_draw(actor)
        if actor['visible'] is None:
            logical += 1
        elif actor['visible'] is False:
            hidden += 1
        state = actor['state']
        if state['spawning']:
            pending += 1
        if data and (state['alive'] or state['spawning']) and not state.get('removing', False):
            # A slot can be recorded on the entity, its allocation metadata,
            # or both. Retain ambiguous addresses for the empty-slot census,
            # but never compare their positions or infer a selector.
            addresses = claims(actor)
            for address in addresses:
                links[address] = actor if len(addresses) == 1 and address not in links else None
    # Update the shared counters once per populated frame. Preserve zero counts
    # when actors exist and omit these keys when the entire movie has none.
    if actors:
        observations['actors'] += len(actors)
        observations['logical'] += logical
        observations['hiddenSprites'] += hidden
        observations['pending'] += pending
    if not data:
        return
    start, end = {'x1': (0xE68, 0x1228), 'x2': (0xD18, 0x10D8), 'x3': (0xD58, 0x10D8)}[game]
    for address in range(start, end, 64):
        candidate = links.get(address)
        if data[address]:
            observations['occupiedEnemySlots'] += 1
            if candidate is None:
                observations['noUniqueManagedLink'] += 1
            elif candidate['position'] == raw_position(data, address):
                observations['linkedPositionsEqual'] += 1
            else:
                observations['linkedPositionsDifferent'] += 1
        elif address in links:
            observations['linksToEmptySlots'] += 1


def reject_fraction(value):
    raise ValueError('The trace requires exact integer values')


def vector(value, count=2):
    if not isinstance(value, list) or len(value) != count:
        return False
    if count == 2:
        return type(value[0]) is int and type(value[1]) is int
    return all(type(n) is int for n in value)


def check_domains(row, frame):
    require(isinstance(row, dict) and {'player', 'camera', 'entities', 'other'} <= row.keys(),
            f'Missing managed state at frame {frame}')
    other = row['other']
    require(isinstance(other, dict) and type(other.get('rng')) is int and
            type(other.get('timing', {}).get('engineFrame')) is int and
            type(other.get('level', {}).get('stage')) is int and isinstance(other.get('triggers'), dict),
            f'Invalid managed globals at frame {frame}')
    if other['level'].get('game') == 'X1' and 'dispatched' in other['timing']:
        require(type(other['timing']['dispatched']) is bool, f'Invalid X1 player dispatch at frame {frame}')
    player = row['player']
    if player is not None:
        require(isinstance(player, dict) and vector(player.get('position')) and vector(player.get('velocity'))
                and type(player.get('health')) is int and type(player.get('state', {}).get('alive')) is bool and
                isinstance(player['state'].get('player'), dict) and 'animation' in player,
                f'Invalid managed player at frame {frame}')
        validate_draw(player)
        speed = player['state']['player'].get('controllerVelocity')
        require(speed is None or vector(speed), f'Invalid controller speed at frame {frame}')
    movie_scene_globals.validate(other, player, frame)
    camera = row['camera']
    if camera is not None:
        require(isinstance(camera, dict) and vector(camera.get('position')) and
                ('foreground' not in camera or vector(camera['foreground'])) and
                all(camera.get(k) is None or vector(camera[k], 4) for k in ('bounds', 'requestedBounds')),
                f'Invalid managed camera at frame {frame}')


def compare(movie, trace, entry, captures, root=ROOT, *, observer=None, actor_observer=None,
            order_observer=None):
    """Pass each checked (frame, row) to an optional offline reader.

    actor_observer receives one diagnostic record per occupied or linked slot.
    order_observer receives the recorded and managed order of each same-layer pair.
    Discard any reader results if this function raises. Length and digest
    validation necessarily complete after the final observation.
    """
    identity = inspect_movie(movie)
    inputs = controls(movie, identity)
    source, pin = reference(identity, entry, captures, root)
    read_native = (lambda: open_binary(source)) if source else None
    return compare_records(trace, identity, inputs, read_native, pin, entry, root,
                           observer=observer, actor_observer=actor_observer, order_observer=order_observer)


def compare_records(trace, identity, inputs, read_native, pin, entry=None, root=ROOT, *,
                    observer=None, actor_observer=None, order_observer=None):
    """Check identified records. Only compare() authenticates a BK2 here.

    order_observer receives (frame, address, peer, native, managed) for
    each same-layer pair. Discard all observations if validation fails.
    """
    if read_native:
        from movie_scene_actors import ActorComparison
        actor_comparison = ActorComparison(identity['game'], actor_observer, order_observer=order_observer)
    metrics = {key: dict(equal=0, different=0, unavailable=0) for key in FIELDS}
    metrics['rawStateFamily'] = dict(equal=0, different=0, unavailable=0)
    if identity['game'] == 'x3':
        for field in ('x3SavedControllerFamily', 'x3ResourceRequest', 'x3IdleResourceKey'):
            metrics[field] = dict(equal=0, different=0, unavailable=0)
    if identity['game'] == 'x2':
        for field in ('x2SavedControllerFamily', 'x2ResourceRequest', 'x2IdleResourceKey',
                      'x2BodyScriptAddress', 'x2BodyScriptFlags', 'x2BodyScriptImage',
                      'x2BodyCachedFrame', 'x2BodyFramePending', 'x2DisplayPost', 'x2PreviousScroll',
                      'x2MagneticResistance', 'x2TerrainSides',
                      *movie_scene_globals.X2_BACKGROUND_FIELDS):
            metrics[field] = dict(equal=0, different=0, unavailable=0)
    if identity['game'] == 'x1':
        metrics['x1PlayerActive'] = dict(equal=0, different=0, unavailable=0)
        metrics['x1RideArmorCursor'] = dict(equal=0, different=0, unavailable=0)
        metrics['x1SavedControllerFamily'] = dict(equal=0, different=0, unavailable=0)
        metrics['x1WallKickSubstate'] = dict(equal=0, different=0, unavailable=0)
        for name in X1_TIMERS:
            metrics['x1' + name[0].upper() + name[1:]] = dict(equal=0, different=0, unavailable=0)
    animation = None
    password = PasswordComparison() if read_native and identity['game'] == 'x1' else None
    observations = Counter()
    registry = {}
    digest = hashlib.sha256()
    engine_digest = hashlib.sha256()
    missing = set()
    with open_binary(trace) as stream, (read_native() if read_native else nullcontext()) as native:
        for frame, keys in enumerate(inputs):
            line = stream.readline()
            require(line, f'Missing managed frame {frame}')
            engine_digest.update(line)
            row = json.loads(line, object_pairs_hook=unique_fields,
                             parse_float=reject_fraction, parse_constant=reject_fraction)
            check_domains(row, frame)
            require(type(row['frame']) is int and row['frame'] == frame and
                    type(row['inputs']) is int and row['inputs'] == len(inputs)-1 and
                    type(row['input']) is type(keys) and row['input'] == keys and
                    row['movieSha256'] == identity['movieSha256'] and row['core'] == identity['core'] and
                    row['other']['level']['game'] == identity['game'].upper(),
                    f'Incorrect movie, cursor or input at frame {frame}')
            require(row['complete'] is False and row['assisted'] is False and
                    isinstance(row['unmapped'], list) and row['unmapped'] and
                    all(isinstance(k, str) and k.strip() for k in row['unmapped']),
                    f'Invalid diagnostic coverage at frame {frame}')
            check_identities(row, frame, registry)
            missing.update(row['unmapped'])
            data = native.read(SIZE) if native else None
            if native:
                require(len(data) == SIZE, f'Native length mismatch at frame {frame}')
                digest.update(data)
                score(metrics, frame, measurements(identity['game'], data, row))
                if password is not None:
                    password.observe(frame, row, data, score)
            inventory(row['entities'], data, identity['game'], observations)
            if frame == 0 and identity['game'] == 'x2':
                import movie_x2_animation
                animation = movie_x2_animation.begin(root, identity, row['entities'])
            if animation is not None:
                animation.observe(frame, row['entities'], data, score, row['player'])
            if native:
                from movie_scene_ready import include_ready
                actors = include_ready(identity['game'], row['entities'], row['other']['timing'])
                if identity['game'] == 'x2':
                    from movie_scene_armor_x2 import include_followers
                    actors = include_followers(actors, row['player'])
                elif identity['game'] == 'x3':
                    from movie_scene_armor_x3 import include_followers
                    actors = include_followers(actors, row['player'])
                player = row['player'] if row['other']['timing'].get('dispatched') is not False else None
                actor_comparison.observe(frame, actors, data, player)
            if observer is not None:
                observer(frame, row)
        require(not stream.readline(), 'Unexpected managed frames after movie end')
        if native:
            require(not native.read(1), 'Excess native length')
            require(digest.hexdigest() == pin, 'Wrong native scene digest')
    result = dict(**identity, wholeSceneParity=False, unmapped=sorted(missing),
                  status='compared' if read_native else 'managed-only', observedStates=len(inputs),
                  comparedStates=len(inputs) if read_native else 0, observations=dict(observations),
                  traceSha256=engine_digest.hexdigest())
    if animation is not None:
        result['x2PlayerAnimation'] = animation.report()
    if password is not None and password.states:
        result['x1Password'] = password.report()
    if read_native:
        result.update(sceneSha256=pin, metrics=metrics, actorComparison=actor_comparison.report())
    else:
        kind = ((entry or {}).get('native') or {}).get('kind', 'none')
        result['reason'] = f'No usable complete low WRAM file (inventory kind {kind})'
    return result


def batch(movies, traces, entries, captures, root=ROOT, *, single=None):
    results = []
    for path in movies:
        result = dict(movie=path.name, observedStates=0, comparedStates=0, wholeSceneParity=False)
        try:
            source = inspect_movie(path)
            result.update(source)
            key = source['movieSha256']
            paths = [single] if single else [traces / (label + ext) for label in (path.stem, key)
                                             for ext in ('.jsonl', '.jsonl.gz', '.jsonl.zst')]
            candidates = [p for p in paths if p.is_file()]
            failure = traces / (path.stem + '.failure.json')
            require(len(candidates) + int(failure.is_file()) <= 1, 'Conflicting trace and failure artifacts')
            if candidates:
                result = compare(path, candidates[0], entries.get(key), captures, root)
            elif failure.is_file():
                error = document(failure)
                require(error.get('movieSha256', key) == key and
                        type(error['exitCode']) is int and error['exitCode'] != 0 and
                        isinstance(error['reason'], str) and error['reason'].strip(), 'Invalid replay failure')
                if 'movieStart' in error:
                    start = error['movieStart']
                    require(error.get('movieSha256') == key and start in MOVIE_STARTS,
                            'Invalid movie start in replay failure')
                    if start != 'CoreState':
                        require(not source['startsFromSavestate'] and error.get('stage') is None and
                                error.get('checkpoint') is None, 'Movie start conflicts with stage or savestate')
                    result['movieStart'] = start
                result.update(status='failed', reason=error['reason'], exitCode=error['exitCode'], stage=error.get('stage'))
            else:
                result.update(status='missing', reason='No managed trace or failure record')
        except ERRORS as error:
            result.update(status='invalid', reason=str(error))
        results.append(result)
    return dict(schema='xsharp-movie-scene-diagnostic-v1', wholeSceneParity=False, movieCount=len(results),
                scope='Complete input timeline where available. Selected player, camera and RNG fields only. '
                      'Partial actor diagnostics compare selected fields on unique slot and selector links. '
                      'Neither these links nor the older census prove complete identity or state.',
                byStatus=dict(Counter(r['status'] for r in results)),
                statesIncludingStarts=sum(r['inputs']+1 for r in results if 'inputs' in r),
                unknownInputCounts=sum('inputs' not in r for r in results),
                observedStates=sum(r['observedStates'] for r in results),
                comparedStates=sum(r['comparedStates'] for r in results), movies=results)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    movies = parser.add_mutually_exclusive_group(required=True)
    movies.add_argument('--movie', type=Path)
    movies.add_argument('--movies', type=Path)
    parser.add_argument('--trace', type=Path)
    parser.add_argument('--traces', type=Path)
    parser.add_argument('--captures', type=Path, action='append', default=[])
    parser.add_argument('--inventory', type=Path, default=ROOT / 'docs/parity/movie-coverage.json')
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    if bool(args.movie) != bool(args.trace) or bool(args.movies) != bool(args.traces):
        parser.error('Use --movie with --trace or --movies with --traces')
    cases = [args.movie] if args.movie else sorted(p for p in args.movies.iterdir()
                                                  if p.is_file() and p.suffix.lower() == '.bk2')
    require(cases, 'No BK2 movies found')
    entries = document(args.inventory)['movies']
    index = {e['movieSha256']: e for e in entries}
    require(len(index) == len(entries), 'Duplicate BK2 digest in inventory')
    report = batch(cases, args.traces or args.trace.parent, index, args.captures, single=args.trace)
    with args.output.open('x', encoding='utf-8', newline='\n') as out:
        json.dump(report, out, indent=2, allow_nan=False)
        out.write('\n')
    print(json.dumps({k: v for k, v in report.items() if k != 'movies'}))
    return int('invalid' in report['byStatus'])


if __name__ == '__main__':
    raise SystemExit(main())
