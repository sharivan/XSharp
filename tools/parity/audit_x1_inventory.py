"""Offline X1 actor inventory from a compare_movie_scene receipt and its pinned logs."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import re

import compare_movie_scene as scene
import movie_scene_globals
from movie_identity import GAMES_BY_SHA1
from movie_scene_actors import ActorComparison, claims, exact
from movie_scene_ready import include_ready
from movie_scene_x1_inventory import BUSTERS, snapshot
from verified_movies import require, unique_fields


# run_x1_wall_replay.STATES, Iceless ladder-source and wall-source.
ACTIONS = {**scene.X1, 0x10: ('WALL_JUMP',), 0x12: ('WALL_SLIDE',), 0x14: ('PRE_DASH', 'DASH'),
           0x20: ('POST_DASH',), 0x26: ('TOP_LADDER_CLIMB',), 0x2A: ('LADDER',)}


def _active(actor):
    state = actor['state']
    return not state.get('removing', False) and (state['spawning'] or state['alive'])


def _player(row):
    actor = row.get('player')
    if (actor and actor.get('type') == 'XSharp.Engine.Entities.Player' and actor['state']['alive'] is True
            and not actor['state'].get('removing') and not actor['state'].get('spawning')
            and isinstance(actor['state'].get('player'), dict)
            and type(actor.get('index')) is int and actor['index'] >= 0):
        return actor
    return {}


def _mobile_pose(animation):
    # TurnCannon.UpdateCycle selects an absolute tick. The diagonal muzzle
    # cell spans two native commands (1+4), merged in the sheet. Its sheet
    # countdown therefore cannot stand in for the controller countdown.
    tick = animation.get('frame')
    if type(tick) is not int:
        return None
    name = animation.get('name')
    if name == 'TurningToShotDiagonallyMobile' and 0 <= tick < 49:
        return [4, 0, (2 + tick // 8) % 4, 8 - tick % 8]
    if name == 'ShootingDiagonallyMobile' and 0 <= tick < 69:
        end = next(i for i in (32, 33, 37, 69) if tick < i)
        return [6, 4, 4 if 32 <= tick < 37 else 0, end - tick]
    return None


class Inventory:
    """The native census is independent. Unique owner checks use the common actor observer."""

    def __init__(self, *, details=False, frame=None, observer=None):
        self.observer = observer
        self.requested = frame
        self.sample = None
        self.states = 0
        self.details = details
        self.metrics = {}
        self.pools = {}
        self.families = {}
        self.holds = Counter()
        self.managed = Counter()
        self.no_slot = Counter()
        self.events = []
        self.comparison = ActorComparison('x1', self.events.append)
        self.history = {}

    def _measure(self, key, native, managed, address=None, *, family=False):
        metric = self.metrics.setdefault(key, dict(equal=0, different=0, unavailable=0))
        context = dict(frame=self.states)
        if address is not None:
            context['address'] = address
        if native is None or managed is None:
            metric['unavailable'] += 1
            metric.setdefault('firstUnavailable', context)
        elif (managed in native if family else exact(native, managed)):
            metric['equal'] += 1
        else:
            metric['different'] += 1
            metric.setdefault('firstDifference', dict(context, native=native, managed=managed))

    def _global(self, raw, row, memory):
        player, controls = raw['player'], raw['controllers']
        actor = _player(row)
        live = actor if player['phase'] == 2 else {}
        state = live.get('state', {})
        controller = state.get('player', {})
        image, timer = scene.managed_pose(live, 'x1') if live else (None, None)
        for field, value in (('position', live.get('position')), ('velocity', controller.get('controllerVelocity')),
                             ('direction', state.get('direction')), ('health', live.get('health')),
                             ('image', image), ('imageTimer', timer)):
            self._measure('player.' + field, player.get(field), value)
        # The current state and a held, saved action have distinct meanings.
        # $84:9F85 stores the pre-hold action in +6A and +6E, then selects $18.
        action, name = player.get('action'), controller.get('controllerName')
        active = ACTIONS.get(action)
        if action == 0x18:
            observed = scene.x1_controller_fields(action, player['step'], controller, memory[0x1F13:0x1F19])
            active = observed.get('rawStateFamily', (None, None))[0]
        self._measure('player.controllerFamily', active, name, family=True)
        if action == 0x10:
            self._measure('player.kickAge', player.get('kickAge'), controller.get('wallJumpAge'))
        if action == 0x18:
            old = player['savedAction']
            family = ACTIONS.get(old) if old == memory[0xC16] else None
            self._measure('player.savedFamily', family, scene.x1_saved_controller(controller), family=True)
        step = (controller.get('x1') or {}).get('kickSubstate') if action == 0x10 else None
        self._measure('player.step', player.get('step'), step)
        for field in ('contact', 'precedingContact', 'actionClock', 'walkResume'):
            self._measure('player.' + field, player.get(field), None)

        camera = row.get('camera') or {}
        follow = controls['cameraPhase'] == 2
        self._measure('camera.position', controls['camera'] if follow else None, camera.get('position'))
        for field in ('bounds', 'requestedBounds'):
            box = controls[field]
            valid = follow and box[0] + (256 << 16) <= box[2] and box[1] + (224 << 16) <= box[3]
            self._measure('camera.' + field, box if valid else None, camera.get(field))
        holds = controls['dispatchHolds']
        self.holds[','.join(map(str, holds))] += 1
        # Only compare a recognized acquisition. Other holds may have a
        # different purpose even when the bytes have the same values.
        if any(slot['family'] == 'HeartTank' and slot.get('action') == 6 for slot in raw['slots'].values()):
            freeze = row['other']['timing'].get('freeze')
            self._measure('heart.dispatchHolds', holds, [int(freeze)]*6 if type(freeze) is bool else None)
        values = row['other'].get('globals', {})
        self._measure('inventory.healthCapacity', controls['healthCapacity'], values.get('healthCapacity'))
        fields = movie_scene_globals.measurements('x1', memory, row) if values and live else {}
        self._measure('inventory.resourceKey', controls['resources'], fields.get('resourceKey', (None, None))[1])

    def _managed(self, row):
        seen = set()
        if _player(row):
            seen.add(row['player']['index'])
        for key, actor in row['entities'].items():
            index = actor.get('index')
            require(type(index) is int and index >= 0 and index not in seen and
                    re.fullmatch(fr'entity:{index}:[1-9][0-9]*', key), 'Duplicate or invalid managed owner identity')
            seen.add(index)
            if not _active(actor):
                self.managed['inactive'] += 1
                continue
            self.managed['pending' if actor['state']['spawning'] else 'active'] += 1
            if actor['visible'] is None:
                self.managed['logical'] += 1
            elif actor['visible'] is False:
                self.managed['hidden'] += 1
            if not claims(actor):
                self.no_slot[actor['type']] += 1

    def _charge_role(self, raw, row, memory, owner):
        # ChargingEffect does not own a managed slot. $81:A1D8..A209 and
        # ChargingEffect.OnSpawn establish a single player role, never an
        # address claim. Keep its evidence outside ActorComparison.links.
        native = [slot for slot in raw['slots'].values() if slot['family'] == 'ChargingEffect']
        active = [(key, a) for key, a in row['entities'].items() if _active(a)]
        managed = [(k, a) for k, a in active if a['type'] == 'XSharp.Engine.Entities.Effects.ChargingEffect']
        self._measure('ChargingEffect.occupancy', len(native), len(managed))
        if not native and not managed:
            return None

        slot = native[0] if len(native) == 1 else {}
        key, actor = managed[0] if len(managed) == 1 else (None, {})
        address = slot.get('address')
        state = actor.get('state', {})
        details = actor.get('nativeActor') or {}
        parent = state.get('parent')
        charger = details.get('charger')
        charge = owner.get('state', {}).get('player', {}).get('x1Charge')
        phase = charge.get('phase') if isinstance(charge, dict) else None
        valid = (slot.get('status') == 0xFF and slot.get('phase') == 1 and memory[0xC00] == 4
                 and type(phase) is int and phase == 4 and state.get('alive') is True and not state.get('spawning')
                 and not claims(actor) and not any(address in claims(a) for _, a in active))
        expected = owner.get('index') if valid else None
        self._measure('ChargingEffect.parentIndex', expected, parent if type(parent) is int else None, address)
        self._measure('ChargingEffect.chargerIndex', expected, charger if type(charger) is int else None, address)

        # charge_particle_probe scans every auxiliary slot. Reject an
        # ambiguous or uninitialized record, missing phase, mistyped ID,
        # disagreement with an explicit charger, or conflicting slot claim.
        linked = (type(parent) is int and parent == expected
                  and ('charger' not in details or exact(parent, charger)))
        if not linked:
            actor = state = details = {}
        age = (actor.get('timers') or {}).get('age')
        # NativeChargeParticles.Image is based on simulation age, independent
        # of the host animation tick. The 22-entry $AF:D20D loop lasts one
        # update per command. The direct image field is checked separately.
        clock = None
        if type(age) is int and age >= 0:
            image = (age + 1) % 22
            clock = [image, 0xD20D + 3 * image, 1, 128 if image == 21 else 0]
        script = None
        if 'image' in slot:
            script = [slot[k] for k in ('image', 'animationCursor', 'imageTimer', 'animationFlags')]
        for name, original, observed in (
                ('position', slot.get('position'), actor.get('position')),
                ('direction', slot.get('direction'), state.get('direction')),
                ('visible', slot.get('drawBit'), actor.get('visible')),
                ('image', slot.get('image'), details.get('image')),
                ('stage', slot.get('stage'), details.get('stage')),
                ('scriptFromAge', script, clock)):
            self._measure('ChargingEffect.' + name, original, observed, address)
        return dict(address=address, key=key, playerIndex=expected) if linked else None

    def _remember(self, slot, link, key):
        if not self.details or not (slot['occupied'] or slot.get('retained') or link == 'emptyLinked'):
            return
        fields = {k: slot.get(k) for k in ('pool', 'occupied', 'status', 'phase', 'selector', 'parameter',
                                          'family', 'placementIndex', 'parentSlot', 'pending', 'restricted',
                                          'sleeping', 'drawBit', 'sheet', 'retained')}
        fields.update(outcome=link, managedKey=key)
        runs = self.history.setdefault(f"{slot['address']:04X}", [])
        if runs and runs[-1]['end'] == self.states - 1 and runs[-1]['record'] == fields:
            runs[-1]['end'] = self.states
        else:
            runs.append(dict(start=self.states, end=self.states, record=fields))

    def _census(self, slot, by_address, row, player_index):
        address = slot['address']
        if slot['pool'] not in self.pools:
            self.pools[slot['pool']] = Counter(occupied=0, vacant=0, retained=0)
        pool = self.pools[slot['pool']]
        pool['records'] += 1
        event = by_address.get(address, {})
        outcome = event.get('outcome', 'unsupportedPool' if slot['occupied'] else 'vacant')
        self._remember(slot, outcome, event.get('key'))
        if not slot['occupied']:
            pool['vacant'] += 1
            pool['retained'] += int(slot['retained'] is not None)
            if slot['phase']:
                pool['vacantWithNonzeroPhase'] += 1
            return
        pool['occupied'] += 1
        family = slot['family'] or f"{slot['pool']}/${slot['selector']:02X}"
        records = self.families.setdefault(family, dict(samples=0, first=self.states, links=Counter(),
                                                       slots=Counter(), states=Counter(), placements=Counter()))
        records['samples'] += 1
        records['last'] = self.states
        records['links'][outcome] += 1
        records['slots'][f'{address:04X}'] += 1
        if slot['placementIndex'] is not None:
            records['placements'][slot['placementIndex']] += 1
        states = records['states']
        for field in ('sleeping', 'pending', 'restricted'):
            if slot[field]:
                states[field] += 1
        if slot['pool'] == 'event':
            states['logical'] += 1
        if slot['drawBit'] is not None:
            states['drawBitSet' if slot['drawBit'] else 'drawBitClear'] += 1
        if slot['pending'] is None:
            states['lifecycleUnavailable'] += 1
        elif not slot['pending'] and not slot['sleeping']:
            states['active'] += 1

        # Player, placement, managed ID and parent slot are separate namespaces.
        # Never substitute an apparent match by location or an old slot pointer.
        if family in BUSTERS.values():
            # The native player-shot bank is owned by X. Compare the host
            # shooter's ID only for a uniquely linked, matching projectile.
            shot = row['entities'][event['key']] if outcome == 'matched' else {}
            shooter = (shot.get('nativeActor') or {}).get('shooter')
            self._measure(family + '.shooterIndex', player_index, shooter if type(shooter) is int else None, address)
        if family == 'TurnCannon' and slot['parameter'] & 128:
            gun = row['entities'][event['key']] if outcome == 'matched' else {}
            parent = by_address.get(slot['parentSlot'], {})
            owner = row['entities'][parent['key']] if parent.get('outcome') == 'matched' else {}
            expected = owner.get('index')
            actual = gun.get('state', {}).get('parent')
            self._measure('TurnCannon.parentIndex', expected, actual if type(actual) is int else None, address)
            if slot['phase'] in (4, 6):
                self._measure('TurnCannon.health', slot['health'], gun.get('health'), address)
                if slot['parameter'] == 0x80 and slot['animationTable'] == 0x8D:
                    native = [slot[k] for k in ('phase', 'action', 'image', 'imageTimer')]
                    self._measure('TurnCannon.mobilePose', native, _mobile_pose(gun.get('animation') or {}), address)

    def observe(self, frame, row, data):
        require(type(frame) is int and type(row['frame']) is int and frame == self.states == row['frame'] and
                row['other']['level']['game'] == 'X1' and row['complete'] is False and row['assisted'] is False and
                isinstance(row['unmapped'], list) and row['unmapped'] and
                all(isinstance(k, str) and k.strip() for k in row['unmapped']), 'Expected the next partial X1 frame')
        scene.check_domains(row, frame)
        scene.inventory(row['entities'], None, 'x1', Counter())
        raw = snapshot(data)
        self._managed(row)
        self._global(raw, row, data)
        player = _player(row) if raw['player']['phase'] == 2 else {}
        charge = self._charge_role(raw, row, data, player)
        self.events.clear()
        self.comparison.observe(frame, include_ready('x1', row['entities'], row['other']['timing']), data)
        by_address = {event['address']: event for event in self.events}
        if frame == self.requested:
            self.sample = dict(frame=frame, native=raw, links=by_address, chargeRole=charge)
        for slot in raw['slots'].values():
            self._census(slot, by_address, row, player.get('index'))
        if self.observer is not None:
            self.observer(frame, row, data, raw, by_address, charge, player)
        self.states += 1

    def report(self):
        result = dict(wholeSceneParity=False, states=self.states, pools=self.pools, families=self.families,
                      metrics=self.metrics, managed=self.managed, managedWithoutSlot=self.no_slot,
                      holdPatterns=self.holds, actorComparison=self.comparison.report(),
                      scope='Low WRAM scheduler snapshots and selected exact managed fields. Draw bits are not '
                            'pixels. Sleeping and pending may overlap. A placement index is a pointer decoding. '
                            'The charge role verifies a player relationship, not slot ownership. '
                            'Slot generations, high-WRAM placement flags and inactive managed storage are unverified.')
        if self.details:
            result['intervals'] = self.history
        if self.requested is not None:
            require(self.sample is not None, 'Requested frame was outside the movie')
            result['sample'] = self.sample
        return result


def _read(line):
    return json.loads(line, object_pairs_hook=unique_fields, parse_float=scene.reject_fraction,
                      parse_constant=scene.reject_fraction)


def audit(trace, scene_path, receipt, *, details=False, frame=None, coverage=False):
    """Recheck a historical report's two digests. No input reconstruction or emulator."""
    count = receipt['inputs']
    require(receipt['game'] == 'x1' and GAMES_BY_SHA1.get(receipt['romSha1']) == 'x1' and
            receipt['status'] == 'compared' and receipt['wholeSceneParity'] is False and
            type(count) is int and count >= 0 and re.fullmatch('[0-9a-f]{64}', receipt['movieSha256']) and
            all(type(receipt[key]) is int and receipt[key] == count + 1
                for key in ('observedStates', 'comparedStates')),
            'Expected a complete diagnostic X1 pair')
    require(frame is None or type(frame) is int and 0 <= frame <= count, 'Requested frame was outside the movie')
    review = None
    if coverage:
        from movie_scene_x1_coverage import Coverage
        review = Coverage(details=details, frame=frame)
    inventory = Inventory(details=details, frame=frame, observer=review.observe if review else None)
    managed_digest, original_digest = sha256(), sha256()
    with scene.open_binary(trace) as managed, scene.open_binary(scene_path) as native:
        for frame in range(count + 1):
            line, data = managed.readline(), native.read(scene.SIZE)
            require(line and len(data) == scene.SIZE, f'Missing state at {frame}')
            managed_digest.update(line)
            original_digest.update(data)
            row = _read(line)
            require(type(row['inputs']) is int and row['inputs'] == count and
                    row['core'] == receipt['core'] and row['movieSha256'] == receipt['movieSha256'] and
                    (row['input'] is None if frame == 0 else type(row['input']) is int), f'Invalid row at {frame}')
            inventory.observe(frame, row, data)
        require(not native.read(1) and not managed.read(1), 'Trailing states')
    require(managed_digest.hexdigest() == receipt['traceSha256'] and
            original_digest.hexdigest() == receipt['sceneSha256'], 'Wrong managed or native digest')
    result = inventory.report()
    if review is not None:
        result['coverage'] = review.report(result['actorComparison'])
    return dict(result, **{k: receipt[k] for k in ('movieSha256', 'romSha1', 'core', 'inputs',
                                                  'traceSha256', 'sceneSha256')})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('report', 'trace', 'scene'):
        parser.add_argument('--' + name, type=Path, required=True)
    parser.add_argument('--coverage', action='store_true', help='Account for managed registrations and vacant storage')
    parser.add_argument('--details', action='store_true', help='Include occupied and retained slot intervals')
    parser.add_argument('--frame', type=int, help='Include one native snapshot and exact link diagnostics')
    args = parser.parse_args()
    with scene.open_binary(args.trace) as stream:
        movie_hash = _read(stream.readline())['movieSha256']
    rows = [r for r in scene.document(args.report)['movies'] if r.get('movieSha256') == movie_hash]
    require(len(rows) == 1, 'Expected a single matching movie receipt')
    print(json.dumps(audit(args.trace, args.scene, rows[0], details=args.details, frame=args.frame,
                           coverage=args.coverage), indent=2))


if __name__ == '__main__':
    main()
