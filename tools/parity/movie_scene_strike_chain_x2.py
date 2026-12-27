"""X2 USA Strike Chain projections. See native-code/x2/x2-strike-chain.md and x2-strike-chain/source.json."""
from movie_scene_actor_fields import position, velocity


HOOK = 'XSharp.Engine.Entities.Weapons.X2StrikeChainWeapon'
LINK = 'XSharp.Engine.Entities.Effects.X2StrikeChainSegment'
ITEMS = {'XSharp.Engine.Entities.Items.' + name for name in
         ('SmallHealthRecover', 'BigHealthRecover', 'SmallAmmoRecover', 'BigAmmoRecover', 'LifeUp')}
WEAPONS = range(0x10D8, 0x1318, 0x40)
STAGE = range(0x1518, 0x1818, 0x30)


def hook_selector(details):
    # $80:F90D calls $01:9816 or $01:A6A4. A reserved actor without a live
    # controller does not yet tell us which of the two routines was started.
    control = details.get('controller') or {}
    charged = control.get('charged')
    if control.get('alive') is True and type(charged) is bool:
        return 0x15 if charged else 0x0C
    return None


def word(data, offset):
    return int.from_bytes(data[offset:offset+2], 'little')


def strike_chain(actor, slot):
    details = actor.get('nativeActor') or {}
    control = details.get('controller') or {}
    link = actor['type'] == LINK
    fields = {}
    if link:
        # $01:9A9D and $01:A8BA reserve links tip first. $01:849D uses
        # bit 7 to select sequence 4 or 10 and the low seven bits as index.
        fields.update(initialized=(slot[1] == 1, actor['state']['alive'] and not actor['state']['spawning']),
                      segmentIndex=(slot[11] & 127, details.get('segmentIndex')),
                      charged=(bool(slot[11] & 128), control.get('charged')))
    else:
        fields.update(routine=(slot[1], control.get('routine')), pose=(slot[0x3C], details.get('pose')))
    if not slot[1]:
        return fields

    # The atlas frame and the native animation cursor are independent.
    # The atlas timer is not the native countdown. The link reads the
    # shared coordinates and never initializes speed words at +1A/+1C.
    atlas = actor.get('animation') or {}
    fields.update(position=position(actor, slot), facingRight=(bool(slot[17] & 64), details.get('facingRight')),
                  drawRequested=(bool(slot[14] & 128), actor['visible']),
                  displayedFrame=(slot[23] & 127, atlas.get('frame') if atlas.get('sequence') == 'Original' else None))
    if link:
        return fields

    # $00:D0F0 writes the integer pre-step reference even on a return.
    # The pickup address is separately checked against the actual managed owner.
    fields.update(phase=(slot[2], control.get('phase')), velocity=velocity(actor, slot),
                  referenceX=(word(slot, 0x22), control.get('referenceX')),
                  referenceY=(word(slot, 0x24), control.get('referenceY')),
                  contact=(slot[0x2B], control.get('contact')),
                  launchFacingRight=(bool(slot[0x38] & 64), control.get('right')),
                  carrying=(word(slot, 0x3D) != 0, control.get('carrying')))
    # $01:A746 commits the post-dispatch phase. $0C never resets this byte.
    if slot[10] == 0x15:
        fields['savedPhase'] = (slot[0x3F], control.get('savedPhase'))
    # Both launch handlers retain +37 until the extension marker. +2D
    # has side-material semantics only when a side contact is present.
    if slot[2] in (2, 4, 6, 8):
        fields['timer'] = (slot[0x37], control.get('timer'))
    if slot[0x2B] & 3:
        fields['material'] = (slot[0x2D], control.get('material'))
    if slot[1] == 2:
        fields['ropeGunX'] = (word(slot, 0x39), control.get('ropeGunX'))
    return fields


def linked_slot(links, index, addresses, kinds):
    """Resolve a managed reference using unique, active pool ownership, never its registry index as an address."""
    if type(index) is not int or index < 0:
        return None
    result = None
    for address in addresses:
        owners = links.get(address, ())
        for _, candidate, count in owners:
            if type(candidate.get('index')) is not int or candidate['index'] != index:
                continue
            if len(owners) != 1 or count != 1 or result is not None or candidate['type'] not in kinds:
                return None
            if candidate['type'] == HOOK:
                details = candidate.get('nativeActor') or {}
                if hook_selector(details) is None or details['controller'].get('ropeActive') is not True:
                    return None
            result = address
    return result


def related_measurements(pool, actor, address, memory, links):
    if actor['type'] not in (HOOK, LINK):
        return {}
    details = actor.get('nativeActor') or {}
    fields = dict(slotAddress=(address, details.get('slotAddress')))
    if pool == 'pool0B48':
        # +0C is retained storage. $01:84C1 reads the single shared rope at
        # $7F:B800, outside low WRAM. $01:9855 and $01:A6DB set $1F35.
        # Only attribute a producer under this latch with one active hook.
        hooks = [a for a in WEAPONS if memory[a] and memory[a+1] in (2, 4, 6, 8, 10)
                 and memory[a+10] in (0x0C, 0x15)]
        native = hooks[0] if memory[0x1F35] == 0xFF and len(hooks) == 1 else None
        fields['hookOwner'] = (native, linked_slot(links, details.get('ownerIndex'), WEAPONS, (HOOK,)))
    elif memory[address+1]:
        # $01:987D/$01:A6FF clear this word. $01:9C51 stores the attached
        # stage slot. Missing trace metadata must not imply an empty hand.
        item = details.get('itemIndex')
        managed = 0 if 'itemIndex' in details and item is None else linked_slot(links, item, STAGE, ITEMS)
        fields['carriedSlot'] = (word(memory, address+0x3D), managed)
    return fields
