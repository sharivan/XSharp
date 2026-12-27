# X2 Agile Flyer in Counter Hunter Stage III

The B42 report reproduced at the actor registry. Stage 11 record 104 in
the supplied level is type 3, ID `59`, variant zero, at (3200, 3200).
The first regression returned a null actor type with all seven neighboring
Ostrich controls passing. Only this variant and stage enter the room through
the boss module. The other `59` roles, `5D` and projectile `2A` are linked.

## Evidence and behavior

| Source | Implemented boundary |
| --- | --- |
| [Hull and arms](native-code/x2/x2-actor-59.md) | The door holds X. The body pins the camera, enters at Y 3048 and descends 32 times by two pixels. Fade consumes 31 odd logic ticks. The gauge makes 32 writes and one final completion poll at two-visit intervals. |
| [Sprite and palette loads](native-object-programs/x2.json) | Selector 02 at `2A:BE14` loads resource `8D` and three palettes. [Group 81](native-sprite-assemblies/x2.json) supplies 22 poses. Only the Agile Flyer bank opts into 128-pixel assemblies. Existing static banks retain the 96-pixel limit. |
| [Camera and BG2](native-code/x2/x2-actor-59.md) | The BG2 pivot (1640, 1336) centers the existing five-by-three map group 2 through 16. The opening adds white to BG2. Charge adds red and a surviving strike flashes white. The upper plane stays separate from X, the HUD and foreground. |
| [Terrain and shake](native-code/x2/x2-shared-08df87.md) | The two arms extend independently in four-pixel steps. Their shared hold ends with opposite lengths in the six hull columns. After 30 delay visits they fall, test support and either break on X or install map 143 across their spans. The camera moves up two pixels per visit for eight visits. Longer commands replace the 14 interior maps with 189 or 185. At top 512 no further drop is selected. |
| [Split and volley](native-code/x2/x2-pool-fa37-2a.md) | A parent still holds its slot while requesting the upper and lower children. The lower split turns on support and retires at the central gap. Six horizontal routes are attempted independently. Only the tagged last route publishes the integer X, Y and signed speed at exact equality. |
| [Satellite](native-code/x2/x2-actor-5d.md) | The fourth startup visit signals ready. Two speed regimes and the three-part cycle govern the twelve scale settings. A successful hit or actual loss of X's HP requests 45 small effects. The receiver releases on the next visit. |
| [Cx4 upload](native-code/x2/x2-shared-08ca5c.md) | The local build checks the supplied image revision and transfer identities, then hashes the complete object bank. The renderer samples the packed quadrant around (47, 47) and mirrors it according to group 99. Only generated intermediate resources are used at runtime. |
| [Fortress defeat](../../tools/parity/test_x2_boss_exceptions.py) | After the thirty-visit hold the shared HUD runs message 38. The first arm reply admits the common X2 opening. Hidden sides and shown sides take different paths. The boss dispatches victory once after the common completion poll. |

The hull checks receiver rows 30, 5 and 0 through the relative directory
at `06:F3A4`. Its weapon scan ends at the first contact. The charge reverses
on actual foreground collision. The random byte selects duration, direction
and attack on distinct visits. The room releases a camera request only if
it still owns that request.

The startup waits for both arm reservations when the actor pool is full.
This host safeguard avoids a permanent missing-arm poll. A failed satellite
allocation cancels the volley. When only the tagged projectile fails, the
native satellite instead waits indefinitely. The regression keeps this
observed control-flow distinction, including after ordinary routes expire.
No timeout or substitute publisher is introduced.

## Validation and limits

Run with audio disabled. The managed tests use the supplied stage, a
device-free player, real weapon callbacks, the HUD programs and generated
object banks. The CPU tests require a locally supplied revision named by
`XSHARP_TEST_ROM_X2`. They skip when that variable is absent.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~AgileFlyer|FullyQualifiedName~X2FortressDialogue|FullyQualifiedName~X2CapsuleDialogue|FullyQualifiedName~X2OstrichEncounter'
PYTHONPATH=tools/parity python3 -B -m unittest test_x2_agile_flyer test_x2_boss_exceptions
```

The satellite motion probe isolates contact and Cx4/DMA submissions.
It covers CPU positions, scales and phases. The managed tests exercise
drawing inputs, assembly bounds, palette arithmetic, collision, occupancy
and entry/exit timing. Exact device pixels during each Cx4 transfer,
native queue delays, effect and sound timing, ordering under recycled
slots and an end-to-end Windows replay including every invisible record
remain unverified. Full movie parity remains open.
