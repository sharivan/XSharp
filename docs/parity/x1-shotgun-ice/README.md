# X1 Shotgun Ice

The supported USA v1.0 image has SHA1
449A00631208FBCC8D58209E66D0D488674B7FB1. The extractor checks both
weapon stubs in the directory at $80:F6A5 and the effect stub at
$80:F777. Use a separate output directory.

~~~powershell
dotnet run --project EnemyExtractor -- --rom "$env:XSHARP_TEST_ROM_X1" --player-weapon x1-shotgun-ice --output <new-directory>
~~~

Copy X1ShotgunIceData.g.cs into XSharp/Engine/Players and the remaining
files into this directory's native subdirectory. ShotgunIceSourceTests
compares two exports, the generated C# and all recorded spans against
the local image. The assembly listings follow reachable instructions
and omit some helpers. Use the bytes in source.json for those routines.

## Shared X1 special weapon input

$81:97C8 tests arm bit $02 at $1F99 when the selected weapon byte
is nonzero. Without it the charge clock is cancelled, while the initial
press can still fire. $81:9880 converts the palette level to a request
through $86:BA71 on release. $81:94F4 compares that request to $04,
so releases at 31 and 101 held updates still use the ordinary actor.
The upgraded actor becomes available at 179 held updates. The XSharp
adapter accepts mixed-game arm equipment for this gate and keeps the
X1 special clock independent of the relaxed buster setting.

X1BusterChargeTests covers these input boundaries and cancellation.
The X1 package supplies Profiles/X1/shotgun-ice.json. The special weapon
registry binds it at level precache. $81:9A43 indexes $86:BAB8 by half
the weapon byte ($10 / 2). $86:BAC0 gives one simultaneous shot, and
$83:9950 increments the live count for each reflected piece. The adapter
blocks another parent until all pieces retire. Initial sounds are $01
and $02 from $86:BB1E..BB1F via $81:9FFA.

## Ordinary shot

$81:94A5..9535 selects actor $0E for weapon byte $10 and actor $17
when adding nine for charged fire. Costs at $86:BA92 and $86:BAA4
are indexed by byte offset. The base is 256 and the addition is 128
in units of 1/256 of a bar segment. A positive partial balance suffices.

$83:9816 uses sheet $44. $86:BE39 stores gun X magnitudes and signed Y
offsets. The parent moves eight pixels horizontally each update. After
moving it requests trail effect 02 on updates 1, 5, 9 and so on, before
checking the world. Terrain contact takes $83:98CD to $83:98F0, skipping
sound $78. The entity impact path through $83:98E3 requests that sound.
Both use $83:9924 to walk five directions in descending table order
starting at index four for rightward travel or nine for leftward travel.
Each child uses four times its $86:EE37 vector and moves without a
terrain test. Offscreen retirement does not request a fan.

## Charged sled

| Phase | Entry | Behavior |
| --- | --- | --- |
| 0 | $83:A450 | Advance selector 0 until the first marked frame after 50 updates. |
| 2 | $83:A463 | Fall with gravity 64/256, then limit stored downward speed to six. |
| 4 | $83:A490 | Wait 30 updates on the floor and process rider contact. |
| 6 | $83:A4A7 | Animate and accelerate by 16/256 horizontally, switching to phase 8 at an edge. |
| 8 | $83:A4CD | Preserve horizontal speed while falling and resume phase 6 on landing. |

$83:A508 moves before limiting stored horizontal speed to four. Sustained
ground displacement therefore reaches 4 + 16/256. Side contact schedules
routine 4. $83:A4F5 requests sound $4C and six debris records. $82:806E
allows a 64-pixel retirement margin. $82:80B4 has smaller draw margins
of 32 horizontally and 16 vertically.

$84:AB77 moves an existing rider by the difference between current and
previous integer sled coordinates unless the player's contact flags
already include bit 2. It clears the latch and tests overlap for the
next update. The adapter uses the world collider and moves the rider through
the same displacement pass as other moving supports. Its contact
test uses the engine's existing foot tolerance and upward-velocity gate.
Exact native latch timing at ledges and against ceilings is unverified.

## Effects and test scope

$87:8236 handles both trails and shatter debris. The trail lasts 30
updates with 29 movements. Debris consumes two RNG draws per allocated
record. Four pieces use selector 2 and two use selector 4. The initial
direction alternates. The effect pool at $0C98 has twelve 32-byte slots.
The player weapon pool at $1228 has eight 64-byte slots.

ShotgunIceTests exercises headless movement, timing, impacts, visibility,
trail and debris. The controller reports requested children before slot
allocation.

Run the muted in-level regression with the X1 package rebuilt:

~~~powershell
dotnet run --project tests/XSharp.LevelSmoke -- --penguin 0 --shotgun-ice
~~~

It selects the weapon with X1 arms, checks ammunition costs and the
first trail, invokes reflection to check five child shots, and releases
a held charge. Jump and right inputs mount the sled without moving the
player by hand. The test compares integer displacement while riding,
jumps off and invokes reflection again to check six debris actors.
It does not validate enemy-specific hit responses, audible playback
or movie parity. Graphics are procedural placeholders pending composition
of the extracted frame layouts with their original tiles and palettes.
