"""Offline X1 Intro password observations on the native and managed timelines."""
from collections import Counter

from x1_password_screen import controller_header, gameplay_cleared, intro_password, slot_pairs_match


HUD = 'XSharp.Engine.Entities.HUD.X1PasswordHUD'
SLOT = 'XSharp.Engine.Entities.HUD.X1PasswordSlotHUD'
FIELDS = ('presence', 'teardown', 'viewport', 'videoClock', 'age', 'phase', 'controller',
          'musicRequested', 'ready', 'forcedBlank', 'brightness', 'choices', 'slotOwners', 'slotPairs')


def _teardown(row, age):
    actors = row['entities'].values()
    if (row['player'] is not None or row['camera'] is None or row['other']['triggers']
            or Counter(actor['type'] for actor in actors) != {HUD: 1, SLOT: 12}):
        return False
    for actor in actors:
        state = actor['state']
        if (state.get('removing') is not False or not (state.get('alive') or state.get('spawning'))
                or (age and state.get('spawning'))):
            return False
    return True


def _owners(row, slots, ready):
    # Figure and digit share one managed widget. A slot number alone
    # cannot establish that its live owner still exists in the entity set.
    owners = [actor for actor in row['entities'].values() if actor['type'] == SLOT]
    if any(actor['state'].get('removing') is not False or
           not (actor['state'].get('alive') or not ready and actor['state'].get('spawning')) for actor in owners):
        return False
    indices = [actor.get('index') for actor in owners]
    if (len(indices) != 12 or not all(type(index) is int and index >= 0 for index in indices)
            or len(set(indices)) != 12):
        return False
    if not ready:
        return slots == []
    return (isinstance(slots, list) and len(slots) == 12
            and all(isinstance(slot, dict) and type(slot.get('index')) is int
                    and type(slot.get('slot')) is int and slot['slot'] == i for i, slot in enumerate(slots))
            and sorted(indices) == sorted(slot['index'] for slot in slots))


class PasswordComparison:
    """Count either side of a terminal transition, including one-sided reloads."""

    def __init__(self):
        self.states = self.populated = 0
        self.metrics = {key: dict(equal=0, different=0, unavailable=0) for key in FIELDS}
        self.age = self.tick = self.phase = self.previous_frame = None
        self.exiting = False

    def observe(self, frame, row, data, score):
        native = intro_password(data)
        screen = row['other'].get('globals', {}).get('x1Password')
        prior_frame, self.previous_frame = self.previous_frame, frame
        observed = {'presence': (native, isinstance(screen, dict))}
        if not native:
            self.age = self.phase = None
            self.tick = data[0xB9E]
            self.exiting = data[0x1F7A] == 0 and data[0x1F9B] == 4 and data[0xBA9] == 2
            # A surviving hidden widget also violates gameplay teardown,
            # even when the menu controller is already gone.
            if screen is None and not any(actor.get('type') in (HUD, SLOT) for actor in row['entities'].values()):
                return
            observed['presence'] = (False, True)
        else:
            # A trace beginning mid-menu cannot establish the age. Use the
            # native teardown edge and subsequent video ticks, never a host age.
            if self.exiting:
                self.age = 0
            elif self.age is not None:
                self.age += 1
            self.exiting = False
            if self.tick is not None:
                observed['videoClock'] = ((data[0xB9E] - self.tick) & 255, frame - prior_frame)
            self.tick = data[0xB9E]
            phase, ready = data[0x1E49], data[0x1629] != 0
            if ready:
                self.populated += 1
            observed['teardown'] = (True, gameplay_cleared(data) and _teardown(row, self.age))
            observed['viewport'] = ([0, 0], (row['camera'] or {}).get('position'))
            if isinstance(screen, dict):
                age = screen.get('age')
                if self.age is not None:
                    observed['age'] = (self.age, age)
                observed['phase'] = (phase, screen.get('phase'))
                if phase in (0, 2, 4):
                    observed['controller'] = (True, type(age) is int and age >= 0 and controller_header(data, age)
                                               and screen.get('finished') is False
                                               and screen.get('acceptsInput') is (phase == 4))
                    if self.phase is not None or self.age == 0:
                        observed['musicRequested'] = (self.phase == 0 and phase == 2, screen.get('musicRequested'))
                    observed['ready'] = (ready, screen.get('ready'))
                    observed['forcedBlank'] = (bool(data[0xB3] & 128), screen.get('forcedBlank'))
                    observed['brightness'] = (data[0xB3] & 15, screen.get('brightness'))
                    choices = screen.get('choices')
                    observed['choices'] = (True, isinstance(choices, list)
                                           and all(type(value) is int for value in choices)
                                           and choices == list(data[0x1E54:0x1E60]))
                    slots = screen.get('slots')
                    observed['slotOwners'] = (True, _owners(row, slots, ready))
                    observed['slotPairs'] = (True, slot_pairs_match(data, slots))
            self.phase = phase
        self.states += 1
        score(self.metrics, frame, observed)

    def report(self):
        return dict(states=self.states, populatedStates=self.populated, metrics=self.metrics, wholeSceneParity=False,
                    scope='X1 Intro teardown and password phases 0, 2 and 4. Checks the viewport, live HUD owners, '
                          'choices and both presentation banks. Excludes confirmation, rendering and audio output.')
