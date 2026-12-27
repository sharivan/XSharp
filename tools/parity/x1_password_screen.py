"""Audit X1 USA Rev 1's exit from the Intro and the password controller, not pixels."""
from collections import Counter


HUD = 'X1PasswordHUD'
SLOT = 'X1PasswordSlotHUD'
MENU_ENTITIES = Counter({'Camera': 1, HUD: 1, SLOT: 12})


def _word(data, offset):
    return int.from_bytes(data[offset:offset + 2], 'little')


def post_stage(frame):
    # $1F9B is already 4 while X is walking/teleporting. Only $80:9BCC's
    # call to $80:DB3F clears the player controller. The four blank updates
    # before $80:EFF8 assigns its menu DP are part of this transition.
    return frame[0x1F9B] == 4 and frame[0xBA9] == 0


def intro_password(frame):
    # $80:9BCC..9BF0. Other stages can clear the player during their
    # transitions too. Only this route repurposes the Intro camera here.
    return (frame[0x1F7A] == frame[0x1F7B] == 0 and frame[0x1FA0] == 0x16
            and post_stage(frame))


def gameplay_cleared(frame):
    # $80:DB3F. Exclude the two banks occupied by password figures/digits.
    return not (any(frame[0xBA8:0x1628]) or any(frame[0x1868:0x1928]) or any(frame[0x1AA8:0x1E48]))


def controller_header(frame, age):
    phase, ready = frame[0x1E49], frame[0x1629] != 0
    return (phase in (0, 2, 4) and frame[0x1E48] == int(bool(phase))
            and (phase == 0) == (age < 4) and (phase != 4 or ready)
            and _word(frame, 0x1F11) == (0x606 if ready else 0x404 if phase else 0)
            and (not phase or (frame[0x1E4C], frame[0x1E4F]) == (3, 3)))


def slot_pairs_match(frame, slots):
    if not frame[0x1629]:
        return slots == [] and not any(frame[0x1628:0x1AA8])
    if not isinstance(slots, list) or len(slots) != 12:
        return False
    # These two banks are reused as menu records. Their gameplay occupancy
    # byte is zero, including when all twelve figures are on screen.
    for i, slot in enumerate(slots):
        figure = 0x1628 + (11 - i) * 48
        digit = 0x1928 + i * 32
        for address, state, assembly in ((figure, 2, 0x4D), (digit, 1, 0x55)):
            if (_word(frame, address) != state << 8 or frame[address + 11] != i
                    or frame[address + 22] != assembly or not frame[address + 14] & 0x80):
                return False
        expected = dict(digit=frame[digit + 23] & 127, figure=frame[figure + 23] & 127,
                        flipped=bool(frame[figure + 17] & 64), palette=(frame[digit + 17] >> 1) & 7,
                        digitX=_word(frame, digit + 5), digitY=_word(frame, digit + 8),
                        figureX=_word(frame, figure + 5), figureY=_word(frame, figure + 8))
        if not isinstance(slot, dict) or any(type(slot.get(key)) is not type(value) or slot[key] != value
                                             for key, value in expected.items()):
            return False
    return True


def audit_password_screen(frame, sample, row):
    """Return presence on either side and agreement for a single WRAM sample.

    Use PasswordScreenAudit for a sequence to check the age and music edge
    independently of the reported engine age.
    """
    native = post_stage(frame)
    screen = sample.get('password')
    entities = sample['entities']
    if not native:
        present = screen is not None or any(e['type'] in (HUD, SLOT) for e in entities)
        return present, not present
    if not isinstance(screen, dict):
        return True, False
    # $80:DB3F clears gameplay, including invisible and logical actors. The
    # old camera DP at $1E48 now contains the controller, not map coordinates.
    if (not gameplay_cleared(frame)
            or row.get('alive') != 'False' or row.get('rng') != str(_word(frame, 0xBA6))
            or any(row.get(k) != '' for k in ('x65536', 'y65536', 'vx65536', 'vy65536', 'hp', 'state', 'actors'))
            or any(row.get(k) != '0' for k in ('cameraX', 'cameraY'))
            or any(sample.get(k) is not None for k in ('rescuePlayer', 'exitPhase', 'exitWait'))
            or Counter(e['type'] for e in entities) != MENU_ENTITIES):
        return True, False
    age = screen.get('Age')
    if type(age) is not int or age < 0:
        return True, False
    if any(e['MarkedToRemove'] or not (e['Alive'] or e['Spawning'])
           or (age and e['Spawning']) for e in entities):
        return True, False
    phase = frame[0x1E49]
    ready = frame[0x1629] != 0
    # $80:EFBE dispatches $80:EFF8, $80:F04D and $80:F05E. This
    # recording ends before confirmation. Unknown phases cannot match.
    if not controller_header(frame, age):
        return True, False
    expected = dict(Phase=phase, ForcedBlank=bool(frame[0xB3] & 128), Brightness=frame[0xB3] & 15,
                    Ready=ready, AcceptsInput=phase == 4, Finished=False, MusicRequested=age == 4,
                    choices=list(frame[0x1E54:0x1E60]))
    if any(screen.get(key) != value for key, value in expected.items()):
        return True, False
    return True, slot_pairs_match(frame, screen.get('slots'))


class PasswordScreenAudit:
    """Check every sample from the beginning of a run, including VBlank holds."""

    def __init__(self):
        self.age = None
        self.clock = None
        self.phase = None

    def __call__(self, frame, sample, row):
        present, matches = audit_password_screen(frame, sample, row)
        if not post_stage(frame):
            self.age = self.clock = self.phase = None
            return present, matches
        self.age = 0 if self.age is None else self.age + 1
        tick = frame[0xB9E]
        phase = frame[0x1E49]
        # The native music request is made on entry to phase 2, not on
        # every held sample while the audio transfer is pending.
        requested = self.phase == 0 and phase == 2
        consecutive = self.clock is None or tick == (self.clock + 1) & 255
        self.clock, self.phase = tick, phase
        return True, (matches and consecutive and sample['password']['Age'] == self.age
                      and sample['password']['MusicRequested'] == requested)
