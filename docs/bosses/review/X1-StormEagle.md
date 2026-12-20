# X1 Storm Eagle control review

## Identification

The supplied X1 USA source has SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`. The local X1 level packages under `XSharp.LevelSandbox/Assets/Levels/X1` include type 2 event `$20` in `events/native.json` for stages 05 (record 105 at 7040,160) and 10 (record 56 at 4224,624). The X1 event-handler map in `docs/levels/native-event-handlers-source.json` routes this event through `$80:F696` to `$87:FD4F`.

The event allocates an enemy slot via `$82:8321` and writes `$52` to its ID at `$87:FDBA`. The dispatch entry at `$80:F8F3 + 2 * $52` leads to `$80:FB61` and then `$87:D85C`. Searching only type 3 placements misses this body.

## Host contract

* Advance the room control once per event update. An initial player X past the threshold retires it. Otherwise a strict crossing requests a player hold and locks X to 7008 or 4192. The original stage also sets the top to 47. The event can allocate on this same update, so check both result flags. If camera alignment or a free slot is missing, keep waiting. The host owns the room-pending latch at `$1F49`, cleared on allocation, and releases player control later.
* Initialize the body with the slot position. Each call advances one actor update. Supply the current player and camera positions, a random-word source and a landing function. Return a corrected position on floor contact and null during flight. Stored velocities use positive Y down. Integer placement preserves the slot fractions. Use the request origin for the integer part of a child position.
* Feed accepted weapon results as the low seven HP bits, or null for no hit. Sample `ReceiverRow` before the step. The body applies the action before latching damage. `HitCue` represents sound `$13` independently of movement sounds. The common defeat sequence owns its completion signal. Rebind all services on continuation. Only scalar, enum and fixed-point vector fields persist.

## Reviewed transitions

| Source | Body behavior |
| --- | --- |
| `$84:AAD3`, `$87:D869..D9A0` | Reject a cleared regular stage. Count down 60 updates including admission. Enter at camera left + 208 and camera top, descend one pixel per update, wait for floor contact and selector `$0B` end at tick 47. Fill 32 HP on odd updates through 63, replace horizontal camera bounds, then release after 30 updates. |
| `$87:D9A1`, `$87:DE1F`, `$86:D41B` | Start with wind. Subtract the previous attack's four weights in descending index order from a five-bit draw. Combat requests marker cues before the weapon pass. Nonlethal hits start a 60-update cooldown with the first decrement on the hit update. |
| `$87:DA2A`, `$87:DE63` | Wind lasts 120, 240 or 360 active updates, attempts effect `$29` every third update at (0,+26), and pushes by two pixels on the facing side when player Y is below boss Y + 16 numerically. Rest for 40. Airborne ground attacks reselect at an absolute horizontal distance of 240 or more from the room center. |
| `$87:DB33` | Ascend by 1.5 to at least 48 pixels above camera top. Sample the player's height and a direction bit. Dive diagonally at (±4,+4) to top + 272. Wait 40. Execute a single pass or a batch of 6–9. Return vertically to top + 64 and hover 24 updates. |
| `$87:DC7C`, `$87:DD31` | Selector 3 requests tornado `$24` at (±39,−10) on tick 16 and finishes at 180. A grounded egg launch first climbs 90 updates. Selector 6 requests egg `$55` at (±18,−6) on tick 78 and enters a 20-update recovery at 89. Failed allocations consume the markers. |
| `$87:DE3F`, `$84:8F07`, `$84:8EEA`, `$AF:DB1B` | Abstract selector timing tracks the flagged wing cue `$58` at 26 of 32 and gust cue `$59` at 18 of 22. The dive switches from assembly `$89` to `$8A` at `$AF:DBCA`. |
| `$87:DDE0`, `$84:A66D` | A lethal result selects pose 10 and yields to shared defeat. A completed refight restores X bounds `$0D00..$1200` and requests track `$1B`. The host handles progression and audio routing. |

## Verification boundary

`X1StormEagleControlTests` exercises crossing and delayed slot allocation, fill timing, action weights, marker positions, movement, damage and continuation through a repeated dive. The optional `XSHARP_TEST_ROM_X1` case checks source ranges, dispatch and all 128 weighted decisions.

## Dynamic graphics

`EnemyExtractor --rom <X1-USA.sfc> --x1-eagle-art --output <directory>` rebuilds the two sheets and their generated C# metadata. The two rooms share the same resource records at `86:B903` and `86:AFD4`. Assembly 89 uses static transfers for graphics 82. The first transfer byte for graphics 83 at `86:F4B2` is zero. The loader at `80:B171` retains the decompressed resource for later use. The per-frame service at `84:8FCA` adds the source offset to that resource in WRAM.

The 34 entries at `85:B32E` select transfer descriptors. Frames 0 and 28 load 64 tiles from offset 0 at OBJ tile 40 hex. Frame 32 loads 47 tiles from offset 0800 at tile 40 and 12 from 0DE0 at tile 70. Frame 33 keeps that image. The other zero descriptors retain previous uploads. Selector 1 shares the tail of selector 0. The dive uses selector 2 and alternates frames 32 and 33 every two updates.

`X1EagleAtlasTests` verifies both embedded images against regenerated pixels, the two script regions, palette, damage row and 512 advances for each of 15 selectors. The [source catalog](../../../MegaEDXCore/Research/mmx1-storm-eagle.json) records 114 address ranges and SHA-256 digests. See [room tests](../encounters/X1-StormEagle.md) for coverage and limits.
