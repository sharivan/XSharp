# X1 Intro carrier and foreground event slots

Two controllers use the same sixteen records as the [camera locks](camera-locks.md)
and [dynamic lines](splitter-retirement.md). The carrier waits in a slot
before the ship exists. A foreground edit keeps a slot after its source
has disappeared.

The addresses below are for USA Rev 1, ROM SHA-1
`c65216760ba99178100a10d98457cf11496c2097` after removing the copier
header. All seven archived BSNESv115+ `normal/scene.bin` files matched the
SHA-256 values in `0.json` through `6.json`. Each sample contains 8 KiB of
low WRAM. Sample zero is the saved state. Neither ID occupies a slot at
any of the seven starts.

## Dispatch order

On a normal gameplay update, `$80:D1ED` processes stage objects
(`$80:D2DE`) and enemies (`$80:D4EA`) before the camera (`$80:DDDB`).
Then `$80:D39B` visits the occupied records at `$1D08 + $10 × n`, in order
for n = 0 through 15. It doubles the ID at `+$0A` to index `$80:F59A`.
The entering-column scan at `$80:9119` calls `$80:DC36` **after** this
pass. This order explains why a new placement first appears at phase
zero while a new edit has already reached phase one.

Both allocation paths use `$82:8307`, which takes the first slot with a
zero word at `+0`. Both release through `$82:8398`, which clears the words
at `+0`, `+2` and `+$0E`. The ID and coordinates survive release. Reading
the ID alone counts dead owners.

## Event $0E, carrier request

The shipped Intro level's `events/native.json` has one type-2 record with
ID `$0E`, index 87, subtype zero at (6848, 384). The scanner stores
`$FA02 + 5 × 87 = $FBB5` at `+$0C`. On 4:745 camera left moves from 6591
to 6593, exposing the column at 6848. The light and the 6656 splitter
own the first two slots. The request takes `$1D28` and stays there when
the splitter leaves on 4:821.

| Clip and samples | Event phase | Player X | Camera left | Result |
| --- | --- | ---: | ---: | --- |
| 4:745–928 | 0 | 6721 to 7006 | 6593 to 6878 | 184 waiting observations |
| 4:929 | 1 | 7008 | 6880 | Requested limits change to 6976 and 7424 |
| 4:930 | vacant | 7009 | 6881 | Enemy `$1A` takes `$0E68` at phase zero |

The Rev 1 dispatch is `$80:F626` → `$82:FB36`. When integer player X
reaches 7008, phase zero writes `$1E5E/$1E60`, writes 2 to `$1F81`,
increments `+1` and returns. Even though scroll X already meets the
second threshold, the ship must wait. On subsequent dispatches
`$82:FB58` requires `$1E4D >= 6880` and a successful enemy reservation
at `$82:8321`. Either failure leaves phase one intact for another try.
Success releases the event immediately. The [ship's first page](carrier-slot.md)
starts on 4:931.

The placement maps to `RoadAttackerCarrier`. Its `activated` flag tracks
the request phase independently of `Spawning`. A shared event reservation
belongs to the placement until the enemy reservation succeeds. Holding
it until the carrier dies would consume a controller throughout the encounter.
The event retains `$64/$0F` at `+4/+7` from an older splitter. These bytes
do not contribute to either marker coordinate.

## Event $1B, foreground edit

The Bee Blader deck and wreck create this event directly. There is no
type-2 placement to scan. The deck landing at `$82:E6B5` and wreck
settlement at `$82:BB76` call `$83:FE75` with mode zero at `$0000`,
the patch number at `$0001`, and integer coordinates at `$002C/$002E`.
If the pool is full, the helper returns without creating an event.
On success it copies the mode to `+$0B` and the patch number to **one
byte** at `+$0C`. The `$FA` at `+$0D` is stale. The apparent words
`$FA01/$FA02` are therefore unsuitable as placement references.

| Clip and samples | Slot | Patch | Native origin | First vacant |
| --- | --- | ---: | --- | --- |
| 0:2386 | `$1D28` | 1 | (2560, 592) | 0:2387 |
| 0:2411 | `$1D28` | 2 | (2640, 544) | 0:2412 |
| 1:659–660 | `$1D38` | 1 | (3200, 592) | 1:661 |
| 1:685 | `$1D38` | 2 | (3280, 544) | 1:686 |

`$80:F667` → `$83:FE44` calls `$84:8011` with the saved coordinates
**before** testing phase. The first dispatch increments `+1`. The next
dispatch calls the patch routine again and releases the slot. All five
occupied observations have phase one. At 1:659 and 1:660 the logic byte
`$0B9C` stays at 27, then reaches 28 at 1:661. A video hold must preserve
the reservation. The deck at `$1628` or wreck at `$0E68` has already
retired on the corresponding allocation sample.

The shipped `env_map_patch` entities receive `OnDeckLand` at the deck
center minus (112, 24) and `OnWreckSettle` at the wreck position minus
(68, 32). `ApplyWithXOffset`
includes any remaining recoil. Applying `Consts.WORLD_OFFSET` converts
authored Y values 593 and 545 to 592 and 544. The earlier `OnDeckBreak`
uses patch zero directly at `$82:E64A` without reserving an event.
For Rev 1 the stage byte at `$84:B8AC` selects the pointer list at
`$84:B8B9`. Decoding `$84:C1BA`, `$84:C23A` and `$84:C2B3` gave 49, 42
and 21 ordered map writes respectively. All six exported replacement
lists matched those offsets and map IDs.

## Managed relative edit

The deck landing and wreck settlement paths in
[BeeBlader](../../../XSharp.Bosses.X1/BeeBlader.cs) request the relative
mode through [X1ForegroundEdit](../../../XSharp/Engine/Entities/Logical/X1ForegroundEdit.cs).
With original slots enabled, the request reserves the first vacant event
before the emitter retires. A failed allocation drops the request. The
direct deck break and unbounded paths keep their existing output behavior.

The first visit runs in the camera event pass. The existing end-of-update
level queue delivers the authored map writes. The request retains just the
immediate map commands in its emission range. It reuses the resolved
positions, tilemaps and replacement data on the second visit, without
raising outputs again. Release precedes the camera column scan. The retained
record keeps the old bytes at +4, +7 and +$0D. Reads from the movie observer
never dispatch an edit.

[Controller tests](../../../XSharp.Tests/X1ForegroundEditTests.cs) cover
pool exhaustion, first-free selection, reuse, retirement of the emitter,
a nonzero offset, and a second independent output. The
[reader tests](../../../tools/parity/test_movie_scene_x1_foreground_edit.py)
check owner type, phase, patch number, mode and integer position. The
[direct capture test](../../../tools/parity/test_x1_intro_foreground_edits.py)
uses XSHARP_TEST_X1_INTRO_CAPTURES as described in
[buster transitions](buster-transitions.md).

## Evidence limits

The original five occupied edit observations cover the ordinary relative
path. Pool exhaustion and a nonzero wreck offset have synthetic coverage.
The negative-mode branch to `$84:8000` and importing an edit mid-lifetime
remain unverified. Low WRAM does not show the final foreground map or
VRAM. The ROM and export comparison checks patch data only. Applying
the first write through the existing level queue leaves its exact timing
within the update unverified. These checks cannot establish pixel equality
or whole-scene parity.
