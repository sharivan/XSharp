# Flame Stag body control, X2

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The stage 04 and 12 body is event `38`, entry `04:BE8F`. Event `33` is a separate encounter.

## Evidence

| Source | Behavior |
| --- | --- |
| 04:BE8F–C08B | Body dispatch, stage 04 admission, stage 12 override, entry walls, landing, pose markers and HP fill. |
| 04:C08C–C24F, 06:D078–D0CB | Combat order, hit handling, recoil, attack weights and dash duration. Health below 16 enables the powered row. The height test, visibility and forced jump override it. |
| 04:C2FB–C922 | Wall jumps, descent, dash, wall rise, paired shots and grab. The grab consumes the previous contact after moving. |
| 00:D98D, 00:D9AF, 08:F625 | Vertical acceleration before movement, fixed-velocity displacement and facing comparison. |
| 08:C673, 08:C690, 2F:C17D | Group 58 selector timing. Age counts animation advances. The swing event occurs at age 7 and its terminal marker at 19. |
| 04:CB39–CB8D, 08:D963 | Lift and attachment coordinates. Contact still succeeds during the grab with no ordinary damage. |
| 04:C250–C2FA, 2A:BFCB–C081 | Freeze, grounded checks, shared effect status, delayed removal and distinct clear signals. |

SHA-256 fingerprints for review against that revision

- `04:BE8F–C922` body and dispatch `E8A7BC0DFAD397BE4516562DA4930ABB8B5433C66889775D09AE23EE93728CD3`
- `06:D078–D0CB` duration and choices `0507B0B7F9C7F23650D991B1F4F8F3FDEC5A654F25AC9E18065A2DE616713DA5`
- `2F:C17D–C303` selector and marker source `023F8AE9679F8DDE9ED573FD8D999D84F9B38165E0068691728DE940EE253B66`

## Host boundary

Call `Advance` once per update. Provide the next random byte without advancing the stream until `ConsumeRandom` is set. Supply the previous visibility, current global frame and terrain correction at each probe. Player and arena positions use integer pixels. Motion and corrected positions use 1/256 pixel units with positive velocity upward and positive world Y downward.

The host supplies accepted contact and weapon results after the behavior update, including the remaining HP and hit direction. Keep testing contact during grabs even when ordinary damage is zero. The separate impact request carries five damage points before armor handling. The host owns actual player state, hit eligibility, weapon tables, global flags, effects and audio.

Spawn requests identify the linked head flame and trail roles of event `38`, plus the dash, rising, shot and grab roles of `1A`. Positions on linked requests identify the owner. The host must allocate and execute these actors separately. `AttackSlotsFull` describes the attack pool. Trail requests use a separate allocation attempt. `TrailActive` represents the shared trail count being nonzero.

`X2FlameStagControlTests` exercises the body using synthetic terrain, including marker boundaries, row precedence, failed allocations, grab save continuity and the defeat handshake. See the [stage 04 integration](flame-stag/README.md) for the runtime, linked actors, contact, art and remaining coverage gaps.
