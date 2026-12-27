"""Offline accounting for X1 registrations and retained pool records.

The owner comparison is authoritative for address links. A type, an age, or an
otherwise plausible role cannot turn an unlinked record into a matched actor.
"""
from collections import Counter, defaultdict
from struct import pack

from compare_movie_scene import managed_pose
from movie_scene_actors import claims, exact
from movie_scene_actors_x1 import (CORE, EDIT, EFFECT, ENEMY, ITEM, LIGHT, LINE, LOCK, OBJECT, POOLS, WEAPON,
                                   dispatch, word)
from movie_scene_globals import measurements as global_measurements
from movie_scene_x1_inventory import BANKS, GATE
from verified_movies import require


POOL = CORE + 'SnesObjectPoolController'
PANEL = CORE + 'Objects.BossDoorSprite'
DOOR = CORE + 'Objects.BossDoor'
CHARGE = EFFECT + 'ChargingEffect'
HUD = CORE + 'HUD.'
INTERFACE = {HUD + suffix for suffix in ('NativeMenuPartHUD', 'PauseSettingsHUD',
                                          'ProfileSettingsPanelHUD', 'ProfileSettingsTextHUD')}
SUPPORT = {
    POOL: 'poolController', DOOR: 'doorTrigger', CORE + 'CameraEventSpawner': 'cameraScanner',
    CORE + 'Logical.MapPatch': 'terrainListener', CORE + 'Logical.BackgroundFollow': 'background',
    CORE + 'Checkpoint': 'checkpoint', HUD + 'PlayerHealthHUD': 'healthMeter',
    HUD + 'WeaponEnergyHUD': 'weaponMeter',
}
# Only a reviewed one-to-one representation can establish a *missing type*
# in one direction. Smoke and diagonal projectiles have multiple producers.
# A candidate of the same type is never assigned an address on this basis.
TYPES = {
    'Jamminger': ENEMY + 'Jamminger', 'HoverPlatform': CORE + 'Objects.HoverPlatform',
    'BoomerKuwangerElevator': OBJECT + 'BoomerKuwangerElevator',
    'TurnCannon': ENEMY + 'TurnCannon.TurnCannon', 'BusterLemon': WEAPON + 'BusterLemon',
    'BusterSemiCharged': WEAPON + 'BusterSemiCharged', 'HeartTank': ITEM + 'HeartTank',
    'BigAmmoRecover': ITEM + 'BigAmmoRecover', 'SmallAmmoRecover': ITEM + 'SmallAmmoRecover',
    'X1SmallExplosionEffect': EFFECT + 'X1SmallExplosionEffect', 'X1LemonImpact': EFFECT + 'X1LemonImpact',
    'X1ForegroundEdit': EDIT,
    'X1DashDust': EFFECT + 'X1DashDust', 'HighwayLight': LIGHT, 'ResourceSplitter': LINE, 'CameraLock': LOCK,
}
GEOMETRY = {(start, size, (end-start)//size): name for name, start, end, size in POOLS}
SIZES = {name: size for name, _, _, size in BANKS}
NATIVE_POOLS = set(GEOMETRY.values())
# X1 $80:DF1E, docs/levels/native-spatial-triggers.md. Page rises also
# require their separate program state and have no single follow enum.
BACKGROUND_MODES = {2: 'Half', 4: 'Full', 12: 'Hold', 14: 'HalfX'}


def _life(actor):
    state = actor['state']
    if state.get('removing'):
        return 'removing'
    if state['spawning']:
        return 'pending'
    if state['alive']:
        return 'alive'
    value = state.get('dead')
    return 'dead' if value is True else 'dormant' if value is False else 'inactive'


def _metadata(actor):
    return actor.get('nativeActor') or {}


def _banks(active):
    sources = defaultdict(list)
    for actor in active.get(POOL, []):
        meta = _metadata(actor)
        if 'vacantWords' not in meta:
            continue
        geometry = tuple(meta.get(k) for k in ('startAddress', 'slotSize', 'capacity'))
        require(all(type(v) is int for v in geometry), 'Invalid pool geometry')
        start, size, count = geometry
        rows = meta['vacantWords']
        require(start >= 0 and size >= 16 and size % 2 == 0 and count > 0 and start + size * count <= 8192
                and isinstance(rows, list) and len(rows) == count, 'Invalid vacant pool dimensions')
        records = {}
        for i, words in enumerate(rows):
            if words is not None:
                require(isinstance(words, list) and len(words) == size // 2 and
                        all(type(v) is int and 0 <= v <= 65535 for v in words) and words[0] == 0,
                        'Expected a vacant record with an empty allocation word')
            records[start + i*size] = None if words is None else pack(f'<{len(words)}H', *words)
        if geometry in GEOMETRY:
            sources[GEOMETRY[geometry]].append(records)
    return sources


def _ranges(indices):
    result = []
    for i in indices:
        if result and i == result[-1][1] + 1:
            result[-1][1] = i
        else:
            result.append([i, i])
    return result


class Coverage:
    """One observer per movie. Consume the report only after receipt verification."""

    def __init__(self, *, details=False, frame=None):
        self.details = details
        self.requested = frame
        self.sample = None
        self.states = 0
        self.managed = Counter(eligible=0, inactive=0, withSlot=0, withoutSlot=0)
        self.lifecycle = Counter()
        self.without_slot = Counter()
        self.by_type = {}
        self.registrations = {}
        self.native = Counter(occupied=0, records=0)
        self.gates = Counter()
        self.storage = {}
        self.variables = {}
        self.roles = {}
        self.previous = None
        self.nonzero = set()
        self.changes = set()
        self.last_age = {}
        self.first = {}

    def _measure(self, name, expected, actual):
        entry = self.roles.setdefault(name, dict(equal=0, different=0, unavailable=0))
        if expected is None or actual is None:
            entry['unavailable'] += 1
            entry.setdefault('firstUnavailable', self.states)
        elif exact(expected, actual):
            entry['equal'] += 1
        else:
            entry['different'] += 1
            entry.setdefault('firstDifference', dict(frame=self.states, expected=expected, managed=actual))

    def _leg_projection(self, row, data, slots, player):
        # $80:D2D3 sweeps three post-pass records. In the boots-only X1
        # configuration, armor_terrain_probe.pose reads parameter 2 from
        # the sole active $5F layer. RenderPlayerArmor composes the legs
        # in the player renderer. This is a role, never an actor link.
        if not player or data[0x1F99] & 15 != 8:
            return None
        inventory = row['other'].get('globals', {}).get('inventory') or {}
        if inventory.get('armorMask') != 8:
            return None
        layer, address = slots[0x0C78], 0x0C78
        if (slots[0x0C38]['occupied'] or slots[0x0C58]['occupied'] or
                (layer['status'], layer['phase'], layer.get('selector'), layer.get('parameter'),
                 layer.get('sheet')) != (1, 1, 0, 2, 0x5F)):
            return None
        if (type(player.get('slot')) is not int or claims(player) - {0x0BA8} or
                any(_life(a) in ('alive', 'pending') and (a['type'] == CORE + 'Player' or address in claims(a))
                    for a in row['entities'].values())):
            return None

        # The copied origin consists of signed pixel words. Retain the two
        # native fraction bytes in the inventory, outside this comparison.
        pixels = [word(data, address + k, True) for k in (5, 8)]
        self._measure('legs.pixelOrigin', pixels, [v >> 16 for v in player['position']])
        self._measure('legs.image', layer['image'], managed_pose(player, 'x1')[0])
        # On a wall or recoil the applied presentation flip can differ
        # from Player.Direction. Reuse the reviewed managed projection.
        facing = global_measurements('x1', data, row).get('x1Facing')
        self._measure('legs.direction', 4 if layer['attributes'] & 64 else 1, facing[1] if facing else None)
        return address

    def _projections(self, active, data):
        # These objects expose game state or engine relationships. They need
        # no invented WRAM actor slot. Keep support checks separate.
        points = [_metadata(a) for a in active.get(CORE + 'Checkpoint', [])]
        if points:
            current = [a for a in points if a.get('current') is True]
            known = all(type(a.get('current')) is bool for a in points)
            self._measure('checkpoint.currentCount', 1, len(current) if known else None)
            selected = current[0].get('point') if known and len(current) == 1 else None
            self._measure('checkpoint.point', data[0x1F81], selected)
        for kind in ('PlayerHealthHUD', 'WeaponEnergyHUD', 'BackgroundFollow'):
            name = CORE + 'Logical.' + kind if kind == 'BackgroundFollow' else HUD + kind
            actors = active.get(name)
            if not actors:
                continue
            obj = actors[0] if len(actors) == 1 else {}
            meta = _metadata(obj)
            if kind == 'PlayerHealthHUD':
                hp = (data[0xBCF] & 127) << 16 if data[0xBA9] == 2 else None
                self._measure('health.value', hp, meta.get('value'))
                self._measure('health.capacity', data[0x1F9A] << 16, meta.get('capacity'))
            elif kind == 'WeaponEnergyHUD':
                # WeaponEnergyHUD projects no weapon as hidden, zero segments.
                base = data[0xBA9] == 2 and data[0xBDB] == 0
                self._measure('baseWeapon.visible', False if base else None, obj.get('visible'))
                self._measure('baseWeapon.value', 0 if base else None, meta.get('value'))
            elif kind == 'BackgroundFollow':
                enabled = meta.get('enabled') is True
                self._measure('background.mode', BACKGROUND_MODES.get(data[0x1E89]),
                              meta.get('mode') if enabled else None)
                # x1-checkpoint-loader, $80:E637/E643 and $80:E673/E679.
                for key, offsets in (('scroll', (0x1E8D, 0x1E90)), ('offset', (0x1E92, 0x1E94))):
                    values = [word(data, a, True) << 16 for a in offsets]
                    self._measure('background.' + key, values, meta.get(key) if enabled else None)

        # BossDoorSprite.Door is independent of Entity.Parent and trigger
        # contacts. Only an explicit, unique live relationship is usable.
        doors = {a['index']: a for a in active.get(DOOR, [])}
        panels = active.get(PANEL, [])
        refs = Counter(i for a in panels if type(i := _metadata(a).get('doorIndex')) is int)
        linked = set()
        for panel in panels:
            index = _metadata(panel).get('doorIndex')
            owner = doors.get(index) if type(index) is int and refs[index] == 1 else None
            expected = None
            if owner:
                linked.add(panel['index'])
                x, y = owner['position']
                expected = [x, y - 65536]  # BossDoor.EffectOrigin on X1
            self._measure('doorPanel.position', expected, panel['position'])
        return linked

    def _record(self, key, actor, life, role, addresses, held):
        name = actor['type']
        totals = self.by_type.setdefault(name, dict(samples=0, identities=0, lifecycle=Counter(), outcomes=Counter()))
        totals['samples'] += 1
        totals['lifecycle'][life] += 1
        totals['outcomes'][role] += 1
        if key not in self.registrations:
            totals['identities'] += 1
            self.registrations[key] = dict(type=name, first=self.states, last=self.states, intervals=[])
        entry = self.registrations[key]
        require(entry['type'] == name, 'A managed generation changed type')
        entry['last'] = self.states
        age = (actor.get('timers') or {}).get('age')
        if type(age) is int and self.last_age.get(key) == (self.states - 1, age):
            self.managed['unchangedAge'] += 1
            if held:
                self.gates['unchangedManagedAge'] += 1
        self.last_age[key] = (self.states, age)
        if self.details or self.states == self.requested:
            attrs = dict(lifecycle=life, outcome=role, claims=sorted(addresses), held=held, visible=actor['visible'])
            if self.states == self.requested:
                self.sample['registrations'][key] = dict(type=name, **attrs)
            if self.details:
                runs = entry['intervals']
                if runs and runs[-1]['end'] + 1 == self.states and runs[-1]['record'] == attrs:
                    runs[-1]['end'] = self.states
                else:
                    runs.append(dict(start=self.states, end=self.states, record=attrs))

    def _managed(self, row, data, slots, events, charge):
        active = defaultdict(list)
        candidates = Counter()
        pending = []
        for key, actor in row['entities'].items():
            life, addresses = _life(actor), claims(actor)
            self.lifecycle[life] += 1
            if life not in ('alive', 'pending'):
                self.managed['inactive'] += 1
                if addresses:
                    self.managed['inactiveWithSlot'] += 1
                self._record(key, actor, life, 'inactive', addresses, False)
                continue
            self.managed['eligible'] += 1
            candidates[actor['type']] += 1
            if addresses:
                self.managed['withSlot'] += 1
                address = next(iter(addresses)) if len(addresses) == 1 else None
                slot = slots.get(address, {})
                event = events.get(address, {})
                role = event.get('outcome', 'outsidePool') if address is not None else 'conflictingSlots'
                held = role == 'matched' and slot.get('sleeping') is True
                self._record(key, actor, life, role, addresses, held)
            else:
                self.managed['withoutSlot'] += 1
                pending.append((key, actor, life))
                active[actor['type']].append(actor)

        panels = self._projections(active, data)
        storage = _banks(active)
        native = {(s['pool'], s['selector']) for s in slots.values() if s['occupied']}
        for key, actor, life in pending:
            kind, info = actor['type'], _metadata(actor)
            role = SUPPORT.get(kind, 'unclassified')
            if kind in INTERFACE:
                role = 'unresolvedInterface'
                if info.get('interfaceEntity') is True:
                    role = 'pendingInterface' if life == 'pending' else 'interface'
            elif kind == PANEL:
                role = 'doorPanel' if actor['index'] in panels else 'unresolvedPanel'
            elif kind == CHARGE:
                role = 'playerCharge' if charge and charge['key'] == key else 'unresolvedCharge'
            elif kind in TYPES.values():
                # Shared selectors, a missing variant, and actors represented
                # in two pools cannot establish an absent owner by type alone.
                options = [(pool, code) for pool in NATIVE_POOLS
                           if (code := dispatch(pool, actor)) is not None]
                absent = len(options) == 1 and options[0] not in native
                role = 'missingNative' if absent else 'unresolvedOwner'
            if role in ('unclassified', 'missingNative') or role.startswith('unresolved'):
                self.first.setdefault(role, dict(frame=self.states, key=key, type=kind))
            self.without_slot[role] += 1
            self._record(key, actor, life, role, (), False)
        return candidates, storage

    def _storage(self, slot, data, sources):
        name, address = slot['pool'], slot['address']
        stats = self.storage.setdefault(name, dict(states=Counter(), availability=Counter(), records=Counter(),
                                                   bytes=Counter(), differentOffsets=Counter()))
        size = SIZES[name]
        native = data[address:address+size]
        free = not slot['occupied'] and slot['phase'] == 0
        status = ('active' if slot['occupied'] else 'reservedHeader' if slot['phase'] else
                  'retained' if slot['retained'] else 'zero')
        stats['states'][status] += 1
        providers = sources.get(name, ())
        managed = providers[0][address] if len(providers) == 1 else None
        vacancy = ('unavailable' if len(providers) != 1 else
                   'equal' if free == (managed is not None) else 'different')
        stats['availability'][vacancy] += 1
        if vacancy == 'different':
            stats.setdefault('firstAvailabilityDifference', dict(frame=self.states, address=address, nativeFree=free))
        if not free:
            return
        if managed is None:
            result = 'unavailable'
            stats['bytes']['unavailable'] += size
        elif native == managed:
            result = 'equal'
            stats['bytes']['equal'] += size
        else:
            result = 'different'
            for offset, (a, b) in enumerate(zip(native, managed)):
                stats['bytes']['equal' if a == b else 'different'] += 1
                if a != b:
                    stats['differentOffsets'][offset] += 1
                    stats.setdefault('firstDifference', dict(frame=self.states, address=address, offset=offset,
                                                             native=a, managed=b))
        stats['records'][result] += 1
        if self.states == self.requested and result != 'equal':
            self.sample['vacant'][address] = dict(storage=status, result=result)
            if managed is not None:
                self.sample['vacant'][address]['differences'] = {
                    k: [a, b] for k, (a, b) in enumerate(zip(native, managed)) if a != b}

    def _variables(self, slot, event):
        family = slot['family'] or f"{slot['pool']}/${slot['selector']:02X}"
        stats = self.variables.setdefault(family, {})
        fields = event.get('fields', {})
        for key, native in slot.items():
            if native is None or key in ('address', 'occupied', 'pool', 'family'):
                continue
            status = 'decodedOnly'
            pair = fields.get('visible' if key == 'drawBit' else key)
            if key == 'selector' and event.get('outcome') == 'matched':
                status = 'equal'
            elif pair and exact(pair['native'], native):
                status = pair['status']
            stats.setdefault(key, Counter())[status] += 1

    def observe(self, frame, row, data, raw, events, charge, player):
        require(frame == self.states and len(data) == 8192, 'Expected one sequential X1 coverage frame')
        if frame == self.requested:
            self.sample = dict(frame=frame, registrations={}, vacant={}, occupied={})
        slots = raw['slots']
        candidates, storage = self._managed(row, data, slots, events, charge)
        legs = self._leg_projection(row, data, slots, player)
        for address, slot in slots.items():
            self.native['records'] += 1
            self._storage(slot, data, storage)
            if not slot['occupied']:
                continue
            self.native['occupied'] += 1
            pooled = slot['pool'] in NATIVE_POOLS
            event = events.get(address, {})
            outcome = event.get('outcome', 'unsupportedPool')
            if outcome == 'unlinked' and slot['family'] in TYPES and not candidates[TYPES[slot['family']]]:
                outcome = 'missingManaged'
            if charge and charge['address'] == address:
                outcome = 'playerCharge'
            if legs == address:
                outcome = 'playerLegProjection'
            self.native[outcome] += 1
            if outcome not in ('matched', 'playerCharge', 'playerLegProjection'):
                self.first.setdefault(outcome, dict(frame=frame, address=address, pool=slot['pool'],
                                                    selector=slot['selector']))
            if pooled:
                require(event, 'An occupied pooled record was omitted from actor comparison')
            if slot['restricted']:
                self.gates['restricted'] += 1
            elif slot['pool'] in GATE and data[GATE[slot['pool']]]:
                self.gates['dispatchExempt'] += 1
            if slot['sleeping']:
                self.gates['held'] += 1
                if slot['pending']:
                    self.gates['heldPending'] += 1
            if slot.get('outsideGate'):
                self.gates['outsideGate'] += 1
            self._variables(slot, event)
            if frame == self.requested:
                self.sample['occupied'][address] = dict(outcome=outcome, held=slot['sleeping'],
                                                       restricted=slot['restricted'], pending=slot['pending'])
        self.nonzero.update(i for i, value in enumerate(data) if value)
        if self.previous is not None:
            self.changes.update(i for i, (a, b) in enumerate(zip(self.previous, data)) if a != b)
        self.previous = bytes(data)
        self.states += 1

    def report(self, comparison):
        require(comparison['states'] == self.states and comparison['wholeSceneParity'] is False and
                all(comparison['managed'].get(key, 0) == self.managed[key]
                    for key in ('eligible', 'inactive', 'withoutSlot', 'inactiveWithSlot')) and
                sum(self.without_slot.values()) == self.managed['withoutSlot'] and
                sum(self.lifecycle.values()) == self.managed['eligible'] + self.managed['inactive'],
                'Registration census disagrees with actor comparison')
        expected = sum((end-start)//size for _, start, end, size in BANKS)
        require(self.native['records'] == self.states * expected and
                self.native['matched'] == sum(p['matched'] for p in comparison['pools'].values()),
                'Native census disagrees with actor comparison')
        memory = dict(samples=self.states * 8192, everNonzero=len(self.nonzero), changed=len(self.changes))
        report = dict(wholeSceneParity=False, states=self.states, memory=memory,
                      managed=dict(self.managed, identities=len(self.registrations)), lifecycle=self.lifecycle,
                      withoutSlot=self.without_slot, byType=self.by_type, nativeOutcomes=self.native,
                      nativeGates=self.gates, storage=self.storage, variables=self.variables,
                      roles=self.roles, first=self.first,
                      scope='Each registration and scheduler record is counted. Support roles and projected '
                            'fields cannot establish actor ownership. Missing types describe the trace only. '
                            'Memory changes are observations, not verified semantics or coverage of high WRAM.')
        if self.details:
            memory.update(nonzeroRanges=_ranges(sorted(self.nonzero)), changedRanges=_ranges(sorted(self.changes)))
            report['registrations'] = self.registrations
        if self.requested is not None:
            require(self.sample is not None, 'Coverage frame was outside the movie')
            report['sample'] = self.sample
        return report
