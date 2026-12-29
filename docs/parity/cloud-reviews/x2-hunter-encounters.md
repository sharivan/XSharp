# X2 · Roaming Hunter encounters

Type three $36 owns the room. The [selector](x2-hunter-selection.md)
chooses the current Hunter and starts one object transfer. Agile
continues in that slot. Serges and Violen take a second slot. A full
pool postpones the child's admission and leaves the transfer count
unchanged. The fortress selectors $59, $61 and $5A keep their own
encounters.

The room holds X while the graphics load. The first speech marks the
meeting before attempting to allocate the text actor. A full scene pool
leaves the sign clear, so the room can proceed on the next poll. The
opening uses two afterimages for Agile, two escorts for Serges or seven
links for Violen. Control returns after the health bar reaches 32.
Departure puts X back into the wait sequence. The reward, exit tiles,
restored graphics and previous stage boss have separate owners.

## A shot during recovery

The [CPU controls](../../../tools/parity/test_x2_hunter_weapon_rows.py)
insert a fresh overlapping weapon before the actor scan. With Agile
or Serges starting at 32 HP the sequence is as follows.

| Weapon columns | $00 | $00 | $04 | $04 | $04 | $04 |
|---|---:|---:|---:|---:|---:|---:|
| Remaining HP | 31 | 31 | 23 | 15 | 7 | 0 |
| Weapon routine | 8 | 8 | 8 | 8 | 8 | 6 |

The body uses receiver 5 after the first hit. The new pellet is
consumed despite the unchanged HP. Column four continues to deal eight
points. The lethal contact leaves the projectile in routine 6. With a
dead player the scanner leaves the weapon untouched. Only the first
eligible weapon is processed on an actor visit.

Serges's shield writes the gate for the next body visit. In the
controlled route the body has 59 protected visits left after update 208.
The shield still has a zero submission byte at that point. On 209 and
210 its byte is $81 and $01 respectively. Either nonzero value permits
reflection on the following scan. At 260 the spin handler at $29:9D60
clears the gate before weapon contact, even with time left. The shield
can still write it back at $29:9FE0.

## Scope

The managed checks use a controlled room, including the native slot
pool and unrestricted allocation. They cover entrance, recovery,
shield timing, room release, reward ownership, and the distinction
between the mine and other projectiles under Magnet Mine displacement.
The release controls check the three recipients separately and require
the previous stage boss to remain dormant. These tests do not establish
continuous movie playback, every possible action or pixel order for the
three fights.
