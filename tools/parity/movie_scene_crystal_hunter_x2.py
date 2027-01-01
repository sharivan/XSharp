"""X2 USA weapon $07. See docs/parity/native-code/x2/x2-crystal-hunter.md."""
from movie_scene_actor_fields import position, velocity
from movie_scene_strike_chain_x2 import linked_slot

TYPE = 'XSharp.Engine.Entities.Weapons.X2CrystalHunterWeapon'
ENEMIES = range(0x0D18, 0x10D8, 64)


def receiver(actor, address, memory, links):
    # +$38 is a pointer to a live captive only after a successful bind.
    control = (actor.get('nativeActor') or {}).get('controller') or {}
    native = int.from_bytes(memory[address+56:address+58], 'little')
    managed = linked_slot(links, control.get('receiverIndex'), ENEMIES, (control.get('receiverType'),))
    return dict(receiver=(native, managed))


def dispatch(control):
    phase = control.get('phase')
    if phase == 'Flight':
        # $01:8D8E leaves 29 after its own decrement. The managed
        # reflection request sets 30 before that visit.
        cooldown = control.get('reflectionCooldown')
        return (None if cooldown is None else 4 if cooldown == 30 else 2), None
    if phase == 'Retired':
        # A lethal impact and an excluded target both await release.
        pending = control.get('impactPending')
        return (6 if pending is True else 10 if pending is False else None), None
    if phase == 'Capture':
        started = control.get('captureStarted')
        return 8, 2 if started is True else 0 if started is False else None
    action = {'Falling': 4, 'Bounce': 6, 'Settled': 8, 'Shatter': 10}.get(phase)
    return (8 if action is not None else None), action


def measurements(actor, slot):
    details = actor.get('nativeActor') or {}
    control = details.get('controller') or {}
    routine, action = dispatch(control)
    fields = dict(routine=(slot[1], routine), position=position(actor, slot), velocity=velocity(actor, slot),
                  facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                  drawRequested=(bool(slot[14] & 128), actor['visible']),
                  animationRemaining=(slot[19], control.get('animationRemaining')),
                  animationFrame=(slot[23] & 127, control.get('animationFrame')),
                  animationFlags=(slot[15], control.get('animationFlags')),
                  animationScript=(int.from_bytes(slot[20:22], 'little'), control.get('animationScript')),
                  receiverExcluded=(bool(slot[48]), control.get('receiverExcluded')))
    if slot[1] == 8:
        fields['action'] = (slot[2], action)
        if slot[2] >= 2:
            contact = control.get('contact')
            fields.update(floorContact=(bool(slot[43] & 4), bool(contact & 4) if type(contact) is int else None),
                          expiry=(slot[58], control.get('expiry')))
    return fields
