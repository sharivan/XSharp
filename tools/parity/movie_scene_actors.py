"""Online actor diagnostics for validated low-WRAM movie states.

Each occupied slot is counted once per frame, including frame zero and
non-drawing controllers. A match means unique active address and selector
only. Neither subtype identity nor complete actor state is implied.
"""
from collections import Counter, defaultdict
from importlib import import_module

from movie_scene_actor_fields import obj_priority
from verified_movies import require


def profile(game):
    require(game in ('x1', 'x2', 'x3'), 'Unknown movie actor layout')
    return import_module('movie_scene_actors_' + game)


def exact(expected, actual):
    """A bool and the same integer are distinct, even inside a vector."""
    if type(expected) is not type(actual):
        return False
    if isinstance(expected, (tuple, list)):
        return len(expected) == len(actual) and all(exact(a, b) for a, b in zip(expected, actual))
    return type(expected) in (bool, int, str) and expected == actual


def claims(actor):
    """Independent sources may describe the same allocation. Never pick between conflicts."""
    details = actor.get('nativeActor')
    require(details is None or isinstance(details, dict), 'Invalid actor metadata')
    slots = set()
    for source in (actor, details or {}):
        owned = source.get('ownedSlots')
        if owned is not None:
            require(isinstance(owned, list) and all(type(a) is int and 0 < a < 8192 for a in owned),
                    'Invalid actor slot ownership')
            slots.update(owned)
    if actor['slot']:
        slots.add(actor['slot'])
    return slots


# The packer takes these lists front-to-back, inserting the player after list 2.
# Offsets are bytes, and a negative selector redirects to the first list.
SUBMISSION_GROUPS = {10: 0, 0: 1, 2: 2, 4: 4, 6: 5, 8: 6}


class SubmissionOrder:
    def __init__(self, game, observer=None):
        self.observer = observer
        self.player, self.counters, self.lists = ((0xBA8, 0xE7, 0x920) if game == 'x1'
                                                  else (0x9D8, 0xE8, 0x700))
        self.counts = dict(equal=0, different=0, unavailable=0)
        self.submitted = []
        self.positions = {}

    def begin(self, frame, memory, player):
        self.submitted.clear()
        self.positions.clear()
        slot = memory[self.player:self.player + 0x80]
        if player and slot[14]:
            self.add(frame, memory, self.player, player, obj_priority(player, slot, player=True))

    def _in_front(self, memory, a, b, group, other):
        if group is None or other is None:
            return None
        if group != other:
            return int(group < other)
        # Counters can be zero after the packer runs, with stale addresses
        # still in WRAM. Accept each pointer only once in the active prefix.
        if group not in self.positions:
            index = group if group < 3 else group - 1
            count = memory[self.counters + index]
            positions = self.positions[group] = {}
            if count <= 32:
                for i in range(count):
                    offset = self.lists + index * 64 + 2 * i
                    key = memory[offset] | memory[offset + 1] << 8
                    positions[key] = i if key not in positions else None
        positions = self.positions[group]
        if positions.get(a) is None or positions.get(b) is None:
            return None
        return int(positions[a] < positions[b])

    def add(self, frame, memory, address, actor, planes):
        plane, actual = planes
        if plane is None:
            return
        selector = memory[address + 18]
        group = 3 if address == self.player else SUBMISSION_GROUPS.get(10 if selector & 128 else selector)
        order = actor['draw'].get('order') if actual == plane else None
        for peer, priority, other, previous in self.submitted:
            if plane != priority:
                continue
            native = self._in_front(memory, address, peer, group, other)
            # Managed passes paint from the rear. Do not compare offsets
            # between different queues or choose a winner in a tie.
            managed = (int(order > previous) if order is not None and previous is not None and
                       order != previous else None)
            if self.observer is not None:
                self.observer(frame, address, peer, native, managed)
            if native is None or managed is None:
                self.counts['unavailable'] += 1
                self.counts.setdefault('firstUnavailable', dict(frame=frame, address=address, peer=peer))
            elif native == managed:
                self.counts['equal'] += 1
            else:
                self.counts['different'] += 1
                self.counts.setdefault('firstDifference', dict(frame=frame, address=address, peer=peer,
                                                              native=native, managed=managed))
        self.submitted.append((address, plane, group, order))


class ActorComparison:
    def __init__(self, game, observer=None, *, order_observer=None):
        self.layout = profile(game)
        self.x2 = game == 'x2'
        self.x3 = game == 'x3'
        self.order = SubmissionOrder(game, order_observer)
        self.related = getattr(self.layout, 'related_measurements', None)
        self.link_images = getattr(self.layout, 'linked_images', None)
        self.observer = observer
        self.managed = Counter()
        self.states = 0
        self.pools = {}
        self.slots = {}
        for name, start, end, size in self.layout.POOLS:
            require(name not in self.pools and 0 <= start < end <= 8192 and
                    size > 10 and (end-start) % size == 0, 'Invalid actor pool')
            self.pools[name] = dict(start=start, endExclusive=end, stride=size, occupied=0,
                                    unlinked=0, ambiguous=0, unmappedSelector=0, selectorMismatch=0,
                                    matched=0, matchedHidden=0, matchedLogical=0, matchedPending=0,
                                    emptyLinked=0, first={}, metrics={})
            for address in range(start, end):
                require(address not in self.slots, 'Overlapping actor pools')
                self.slots[address] = (name, size) if (address-start) % size == 0 else None
        self.slots = {key: value for key, value in self.slots.items() if value is not None}

    def observe(self, frame, actors, memory, player=None):
        require(frame == self.states and len(memory) == 8192, 'Expected the next complete actor state')
        self.order.begin(frame, memory, player)
        images = self.link_images(actors, claims) if self.link_images else {}
        links = defaultdict(list)
        for key, actor in actors.items():
            state = actor['state']
            addresses = claims(actor)
            removing = state.get('removing', False)
            require(type(removing) is bool, 'Invalid actor removal flag')
            # Kill can release the slot before the pending birth is cleaned up.
            if removing or not (state['spawning'] or state['alive']):
                self.managed['inactive'] += 1
                if addresses:
                    self.managed['inactiveWithSlot'] += 1
                continue
            self.managed['eligible'] += 1
            if not addresses:
                self.managed['withoutSlot'] += 1
            if len(addresses) > 1:
                self.managed['conflictingSlots'] += 1
            for address in addresses:
                if address not in self.slots:
                    self.managed['outsidePoolLinks'] += 1
                else:
                    links[address].append((key, actor, len(addresses)))
        for address, (name, size) in self.slots.items():
            owners = links.get(address, ())
            if memory[address] or owners:
                self._observe_slot(frame, name, address, memory[address:address+size], owners, memory, links, images)
        self.states += 1

    def _observe_slot(self, frame, name, address, slot, owners, memory, links, images):
        pool = self.pools[name]
        context = dict(frame=frame, pool=name, address=address,
                       nativeSelector=slot[10] if slot[0] else None)
        if len(owners) == 1:
            key, actor, count = owners[0]
            context.update(key=key, type=actor['type'])
        else:
            context['claims'] = len(owners)
        values = {}
        if not slot[0]:
            outcome = 'emptyLinked'
        else:
            pool['occupied'] += 1
            if not owners:
                outcome = 'unlinked'
            elif len(owners) != 1 or count != 1:
                outcome = 'ambiguous'
            else:
                selector = self.layout.dispatch(name, actor)
                require(selector is None or type(selector) is int and 0 <= selector <= 255,
                        'Invalid managed actor selector')
                context['managedSelector'] = selector
                if selector is None:
                    outcome = 'unmappedSelector'
                elif slot[10] != selector:
                    outcome = 'selectorMismatch'
                else:
                    outcome = 'matched'
                    pool['matchedHidden'] += int(actor['visible'] is False)
                    pool['matchedLogical'] += int(actor['visible'] is None)
                    pool['matchedPending'] += int(actor['state']['spawning'])
                    fields = self.layout.measurements(name, actor, slot)
                    # Only ordinary object slots carry the common +$11 attributes.
                    # Exclude event records and the specialized early X2/X3 pools.
                    # Preserve older actor reports without drawing metadata.
                    # A linked visual supplies drawing metadata only. The slot,
                    # selector, simulation fields and census stay with the owner.
                    visual = actor
                    if key in images:
                        visual = images[key]
                        fields.update(self.layout.image_measurements(visual, slot))
                    if visual and 'draw' in visual and visual['visible'] is not None and name in (
                            'enemy', 'shot', 'child', 'item', 'weapon', 'projectile', 'stage', 'effect'):
                        fields['objPriority'] = obj_priority(visual, slot, x3=self.x3)
                        self.order.add(frame, memory, address, visual, fields['objPriority'])
                    # X2 +$12 selects a submission list independently of +$11.
                    # Include the $0B48 readers without changing same-layer pair coverage.
                    if (self.x2 and visual and 'x2Queue' in (visual.get('draw') or {}) and
                            name in ('pool0B48', 'enemy', 'weapon', 'projectile', 'stage', 'effect')):
                        visible = obj_priority(visual, slot)[0] is not None
                        fields['objQueue'] = (slot[18] if visible else None, visual['draw']['x2Queue'])
                    # Some controllers retain a reference to another pool. Resolve it only
                    # after the current row's active claims and selector have been checked.
                    if self.related is not None:
                        fields.update(self.related(name, actor, address, memory, links))
                    for field, (expected, actual) in fields.items():
                        record = pool['metrics'].setdefault(field, dict(equal=0, different=0, unavailable=0))
                        if expected is None or actual is None:
                            status = 'unavailable'
                            if 'firstUnavailable' not in record:
                                record['firstUnavailable'] = context.copy()
                        elif exact(expected, actual):
                            status = 'equal'
                        else:
                            status = 'different'
                            if 'firstDifference' not in record:
                                record['firstDifference'] = dict(context, native=expected, managed=actual)
                        record[status] += 1
                        if self.observer is not None:
                            values[field] = dict(status=status, native=expected, managed=actual)
        pool[outcome] += 1
        pool['first'].setdefault(outcome, context)
        if self.observer is not None:
            self.observer(dict(context, outcome=outcome, fields=values))

    def report(self):
        return dict(states=self.states, wholeSceneParity=False, managed=dict(self.managed), pools=self.pools,
                    sameLayerOrder=self.order.counts,
                    scope='Partial actor fields only. Matched means one active managed owner at the '
                          'same pool address with the same dispatcher selector. This does not prove '
                          'subtype, generation, lifecycle or complete state parity.')
