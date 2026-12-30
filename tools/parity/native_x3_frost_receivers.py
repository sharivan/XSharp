"""Optional P02 counterfactuals for private X3 CPU experiments.

Create one control per run. Call before(probe, pc) immediately before each
instruction in POINTS. Default settings observe without changing WRAM.
These are direct state injections with no extra emulated instruction cost.
"""
from dataclasses import dataclass, field


SHIELD, ROTOR, BODY = 0x10D8, 0x1318, 0x0D98
RETURN, RECEIVE = 0x01BD0F, 0x04EBB0
POINTS = (RETURN, RECEIVE)


@dataclass
class ContactControl:
    reset_mode: bool = False
    block_rotor: bool = False
    zero_response: bool = False
    returns: int = field(default=0, init=False)
    encounters: int = field(default=0, init=False)

    def __post_init__(self):
        if self.zero_response and not self.block_rotor:
            raise ValueError("Changing the damage row also requires blocking early reception")

    def before(self, p, pc):
        if pc == RETURN and p.d == SHIELD:
            if (p.byte(SHIELD + 10), p.byte(SHIELD + 1), p.byte(SHIELD + 2),
                    p.byte(SHIELD + 0x39)) != (0x16, 6, 4, 0):
                return
            self.returns += 1
            if self.reset_mode:
                # Retain the real lock write, phase dispatch and timer work.
                p.put(SHIELD + 1, 2)
        elif pc == RECEIVE and p.d == ROTOR:
            # Identify this encounter by its pre-contact state, independent of a
            # movie clock and independent of whether the weapon is in mode 2 or 6.
            if (p.byte(ROTOR + 10), p.word(ROTOR + 62), p.byte(SHIELD + 10),
                    p.word(SHIELD + 58)) != (3, BODY, 0x16, 195):
                return
            if (p.word(SHIELD + 5), p.word(SHIELD + 8),
                    p.word(ROTOR + 5), p.word(ROTOR + 8)) != (1996, 1168, 2018, 1161):
                return
            self.encounters += 1
            if self.block_rotor:
                p.put(ROTOR + 0x30, 1)
                if self.zero_response:
                    p.put(ROTOR + 0x28, 0)
