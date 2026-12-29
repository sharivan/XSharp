# X2 Strike Chain

The console ID is `strike_chain`. Both ordinary and charged forms are registered
when the optional X2 resource assembly is mounted. See
[testing and startup commands](../../player-weapon-testing.md).

The pinned USA ROM is SHA1 `637079014421563283CDED6AEAA0604597B2E33C`.
The controller is adapted from native assembly rather than a generic projectile:

- Ordinary actor0C: `01:9816..9C79`; charged actor15: `01:A6A4..A8DD`.
- The outer weapon dispatcher `00:D0F0..D106` saves integer XY into22/24 on
  every update, including return/carry updates without terrain probing. Keeping
  only the last probe reference incorrectly clamps the returning hook in place.
- Launch markers gate extension; speeds are0400/0600 and timers10/12 (hex).
  The ordinary chain retracts on shot release. The charged chain does not.
- Horizontal collisions anchor, except materials39/3A. Vertical collisions or
  range exhaustion reverse the hook. Pulling retains player control/action,
  updates integer coordinates, and stops at a wall, gun crossing or range gate.
- Ordinary outgoing/returning hooks and charged returning hooks can retrieve
  item actors01/02/04. The host admits health/ammo/life drops; hearts and other
  persistent upgrades are not silently added to that set. Attachment suppresses
  the drop's own physics and uses the source's larger16-by6 half-extents
  (`01:D3ED`, descriptor06:E282), while preserving normal player collection.
- Ordinary contact debits $0080 and charged contact debits $0010 before
  equipment discounts. Ordinary launch requests sound $46. Reflection
  requests $2A on either hook. The charged launch has no matching $46.
- Small actor03 (`01:849D..84E6`) supplies nine independently animated links.
  Placement uses wrapped unsigned dyadic midpoint arithmetic. The optional
  shared12-slot small-object pool can stop allocation partway through a rope.

Resource admission, base/additional costs and the two armor discounts are
documented in [player-weapon-energy.md](../../player-weapon-energy.md). Zero
additional charged cost does not waive the half-point base debit.

## Contact and recovery

The receiver descriptors at $06:B790 and $06:BA17 specify radii 5 and 8
on both axes. A target with radius 9 admits distances through 14 or 17
respectively. The terrain service reads offsets +5..9 from the record in
+$20. The ordinary record has a centered 7 by 8 radius and the charged
record has an 8 by 8 radius centered four pixels toward the shot. The
vertical inset is three pixels on both. The common $A068 in +$31 is
separate from the terrain pointer.

### Moving launch and wall pull

The X2 weapon pass dispatches new hooks after player motion in the same
update. The hook retains the player's pre-motion integer X and the firing
selector sampled before the animation clock advances. During charged
startup $01:A799 uses the reserved +$3C for horizontal placement while
$01:9A7E and $01:9B29 use the current $1F44 for height and rope placement.
A dash-to-jump transition can therefore leave the tip 36 pixels ahead of
the player before displacement while the rope starts 25 pixels ahead.

In the local Moth Stage slope-jump recording the first ordinary tip is at
(2045.25,854) with reference (2041,854). At sample 49 the side probe reaches
the solid cell starting at X=2112. $08:CF7D snaps its integer center to
2104. The three-pixel player displacement then puts the tip at 2107.25.
Sample 50 consumes the retained contact. Samples 51 through 54 pull X
four pixels each and retain the player's fractional Y. The second fall
pose changes the height from 855 to 854. Sample 55 clears vertical speed.
On sample 410 the charged hook follows the integrated player Y=353
before the ceiling corrects it to 354. It reaches the wall at X=2624 on
sample 415 with a twelve-pixel leading offset, then holds X=2614.25.

The hosted regressions in `X2StrikeChainMotionTests.cs` cover a translated
ordinary flight in both directions, the charged startup across the pose
change, both leading edges, mud and center-only slope sampling. See the
[side material service](../native-code/x2/x2-service-08ceb5.md) and
[floor probe review](../native-code/x2/x2-terrain-slopes.md).

### Receiver selectors

| Receiver result | Selector | Ordinary | Charged |
| --- | --- | --- | --- |
| Reflect ($08:DB7D) | 04 | Retire after debit | Restore and advance |
| Accepted lethal damage ($08:DB2F) | 06 | Resume on the next visit | Request row 7, restore and advance |
| Nonlethal damage ($08:DB11) | 08 | Retire after debit | Restore and advance |

$01:A746 saves the phase **after** dispatch. For muzzle (125,94), the
charged launch marker on visit 12 already saves 02. A reflection before
visit 13 resumes at (131,94) with timer 17. $01:A868 calls the item
service only on selector 06. The argument 07 selects row $06:B0CE.
The low byte of one RNG draw selects small health below 128 and small
weapon energy otherwise. $00:DA7D checks the sixteen $30-byte slots
at $1518 after the draw. The item retains the slot's fractional position.

## Regeneration

```powershell
python tools/parity/extract_x2_strike_chain_source.py --check
dotnet run --project EnemyExtractor -- --rom XSharp/Assets/ROMs/BestGame.mmx --player-weapon x2-strike-chain --output <empty-directory>
```

The packet contains assembly, bounded raw code/data, native geometry,11 scripts,
24 atlas frames, upload inheritance and projectile/player palettes. Runtime
assets live in `XSharp.Assets.X2/Weapons`, and generated animation data in
`XSharpShared/Engine/Players/X2`. There is no runtime ROM dependency. The native
launch clip and its matching manifest are named by the AudioExtractor catalog;
the original/new filenames remain in `docs/native-audio-renames.json`.

`X2StrikeChainControl` and `X2StrikeChainSegmentControl` have no render/audio or
entity-factory dependency. The host owns terrain probes, collectible references,
resource debits, sounds, precached drawing and allocation. Source receipts are
`source.json` and `extractor-source.json`.

## Validation boundary

Focused tests cover launch/return in both directions, range, release, terrain
material exclusions, pulls/stop gates, item lookup/carry/release, impact debits,
unsigned rope placement, retained fractions and binary continuation. The hosted
check is `tests/XSharp.LevelSmoke --penguin 0 --strike-chain` with
`--asset-package=<XSharp.Assets.X2.dll>` and the existing Sandbox content root.
Host results are recorded separately from these source findings.

Both ordinary and original-slot hosted runs passed: ordinary/charged firing,
nine rendered links, actual enemy contact, real health-drop collection with the
attached collection box,40-update full-state continuation and40-update XSharp
BK2 continuation. Asset-cache counts remain unchanged and every audio channel
stays muted. `host-validation.json` records these checks. `host-ordinary.png`
and `host-charged.png` are actual rendered frames and were inspected.
The full engine suite passes6,556 cases with34 existing skips; the latest
42 focused controller/energy cases pass. Extractor88, audio extractor60 and
12 source/audio Python cases pass. Core, Demo and Sandbox build without warnings.

## Weapon and rope allocation

With native object limits, the hook occupies one of the nine X2 weapon records
at `$10D8`. The allocation at `$08:B711` precedes the cost check. If no record
is available, neither the hook nor an energy debit is produced. Both hook
initializers (`$01:9877` and `$01:A6F9`) call `$01:892B`, which preserves the
allocated record's subpixels. The shot uses the dash startup or running dash
offset from `$06:B61E` or `$06:B622` after player movement. The hook can occupy
the last weapon record and still create links in the independent small-object
list. `X2SpecialWeaponSlotTests` exercises partial rope allocation, the two dash
poses in both directions and reuse of the hook's released record by Spin Wheel.

### Airborne shot placement and the shared X2 buster records

In the USA ROM, `$08:B781` stores the doubled sum of the controller base
and the low nibble of the animation flag in weapon byte +3C. The later
`$01:892B` pass uses it as a byte offset into `$06:B5F6`. The lookup reads
the integrated player coordinates (`$09DD` and `$09E0`), mirrors the horizontal
offset for left-facing shots and writes just the integer words at +05 and
+08. A change of player action before dispatch must not replace the saved pose.

| Controller | Animation scripts (normal / shooting) | Byte offsets | Muzzle offsets to the right |
| --- | --- | --- | --- |
| Jump | `$2F:A517` / `$2F:A5C8` | `$02`, `$04`, `$06` | (25, -6), (25, -8), (25, -8) |
| Fall | `$2F:A52A` / `$2F:A5D3` | `$08`, `$0A`, `$0C` | (25, -8), (25, -7), (25, -6) |

Flags 0, 1 and 2 last four logical updates each, then the terminal
flag repeats. In particular the middle fall offset exists even if the
presentation only has two distinct images.

`$08:B711` calls `$00:DB02`. The nine records start at `$10D8`, stride `$40`,
through `$12D8` inclusive. Clearing a record at `$00:DB67` leaves +04 and
+07 intact. With original slots enabled the basic buster, including
the optional native controller, competes with the special weapons for
these records. X2WeaponLaunchTests checks launch offsets in both
directions, allocation, imported occupancy and reuse. These are focused
controller checks. Complete movie parity, including wall and ladder poses,
remains unverified.

### Wall and ladder launches

The wall slide requests selector `$18` at `$08:9BE5` before the animation
advances. The low nibble of the flags in `$2F:A5F6` and `$2F:A609` goes
from 0 to 1 to 2 every six updates. This selects (18, -9), (15, -5)
and (19, -2) in the player's firing direction. `$08:9BED` uses bit `$40`
**after** the animation update to flip the direction. The sixth update
therefore launches away from the wall using the first offset.

Wall kicks start with fixed selector `$1B` at `$08:9ADC` and later call the
phase-aware path at `$08:9B23`. The resulting offsets are (15, -5) and
(18, -9). Ladder shots take their facing from `$08:B96A` and the fixed
selector `$22` from `$08:B321`, giving (16, -6). The mount selector `$1F`
has the same coordinates but is a different animation command.
`X2WeaponLaunchTests` checks the controller boundaries on both sides
with the basic buster, optional buster controller and normal Speed Burner.

### Ground shots and the walking cycle

In the X2 USA program, the standing controller calls `$08:B79A` at
`$08:96E9`. The tired selector is active at or below one quarter of HP
capacity (`$08:BFAD`). The first step uses the fixed selector `$1D` at
`$08:9772`. Landing at `$08:99A7` uses base 7 and then the current flag,
giving (25, -5) for three updates and (25, -4) on the last update.

Walking starts with selector 82 or 9 at `$08:97BA`. The ten durations in
`$2F:A4F7` are 2,2,3,3,3,2,2,3,3,3. The firing row at `$2F:A57D` uses
3,3,3,2,3,3,3,3,2,3. Both match X1's corresponding walking rows.
`$08:97D8` samples the flag before jump, support and direction tests.
`$08:B76F` and `$08:B930` preserve the remaining duration at +13 across
the row switch. The weapon gets twice (9 + flag) at +3C and reads its
origin later. The ten entries in `$06:B5F6` have horizontal magnitude 27
and vertical offsets -5,-6,-5,-4,-4,-5,-6,-4,-4,-4.

Frame 608 of the X2 gap captures illustrates the two observations.
`buster-placement-gap.csv` gives pose 20 (flag 1), with half a pixel
retained in the reused slot's X coordinate. `player-animation-graphics-events-gap.csv`
records one tick restored before advancing to image 15 (flag 2, three
ticks remaining). The X2Walking tests check the two directions, row
switches, firing on release or jump, the ten Speed Burner origins and
the initialized versus requested walking state on import. These checks
cover pose selection and timing. They do not compare rendered pixels
or certify the full movie.

### X2 dash shot and transition timing

Both horizontal dash controllers select script 19 plus the shooting bias.
The ground call at `$08:9CBA` precedes the jump, support and release tests.
The airborne call at `$08:9D59` precedes the obstruction and release tests.
Both use `$08:B6E7`, which preserves the current countdown when the row
changes. In the USA revision the ordinary row at `$2F:A614` and the shooting
row at `$2F:A62A` have identical flag and duration bytes.

| Completed dash updates before firing | Flag | Weapon +3C | Forward, down (px) | Ordinary / firing image at entry |
| --- | --- | --- | --- | --- |
| 0 or 1 | 00 | 38 | 29, -3 | 54 / 57 |
| 2 | 01 | 40 | 29, -3 | 55 / 58 |
| 3 | 42 | 42 | 29, -3 | 55 / 58 |
| 4 or more | 83 | 44 | 36, 1 | 56 / 59 |
| Stop controller | fixed | 46 | 30, -3 | 54 / 57 |

Flags are hexadecimal. The other table values are decimal. The low
nibble selects the pose. The final entry repeats every two updates.
The stop controllers use fixed selector `$17` via `$08:B79A` at
`$08:9DAF` and `$08:9E03`. A stop request still displays the outgoing
dash image. The first actual stop update uses the recovery row. This
also applies when the air dash is represented as FALL in the engine.

In the gap capture, frames 609–618 display images 57, 58, 58 and then
59 through jump preparation. Frame 616 launches with pose 44. In the
shorter dash starting at 665, the shot and jump at 666 use pose 38 and
image 57. The next update starts the jump row. The X2DashLaunch tests
exercise the player with the runtime animation definitions, including
the request that leaves a platform. The weapon tests cover both facings,
the two buster paths and special weapon placement after integration.

### X2 horizontal dash rendering

The shared atlas alone cannot distinguish both startup images. The X2
package now includes the original DMA bytes and the five OBJ lists per
image from the tracked USA source (SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`). The MSBuild step passes
through those existing byte ranges, in order, into `Players/X2/Dash.bin`
(4,454 bytes). It creates no replacement artwork. The game uses the
optional package during precache and never opens the ROM.

| Images (decimal) | DMA record | Start | Bytes | Reference frames |
| --- | --- | --- | ---: | --- |
| 54, 55, 57, 58 | $05:9918 | $2E:9FA0 | 1184 | 74–76, 609–611 |
| 56 | $05:992A | $2E:A440 | 1248 | 77 |
| 59 | $05:993C | $2E:A920 | 1280 | 612 |

The graphic event column `frame` in
`XSharp.Tests/Fixtures/X2/player-animation-graphics-events-gap.csv`
labels the update requesting a transfer. The sequence column counts
events. Repeated images can skip a transfer. The reference is an update
trace, not a timing measurement of the final display.

Read the sheet pointers at `$0D:8000 + 3 * sheet`, then the assembly
pointer at `table + 3 * image`. Each count precedes four-byte entries
(flags, signed X, signed Y, tile). Sheet 00 is the base, 18 the helmet
replacement, 5D the arms, 5F the boots and 5E the body. These sheet IDs
are hexadecimal. Within a layer the first opaque OBJ pixel wins. Apply
the original 4bpp indices, including 1 and 13, and mirror once about the
integer pivot to obtain the right-facing orientation of the XSharp atlas.

The base assemblies at `$0D:B99D` and `$0D:B9C2` differ by tile 30,
at (+2,+8). Its eleven opaque samples do not overlap tile 22. The
ordinary pair at `$0D:B92A` and `$0D:B94B` adds tiles 30, 31, 15
and 14 (decimal). Helmet image 58 also includes all four. The separate
legacy spark covers only 111 of the 123 added samples at the matching
alignment and is suppressed during startup when using the X2 base or
helmet. The detached spark retains its own controller.

| Image | Blue pixels | Helmet pixels | Right-facing blue top left |
| --- | ---: | ---: | --- |
| 54 | 554 | 561 | (-10,-15) |
| 55 | 677 | 684 | (-25,-15) |
| 56 | 584 | 591 | (-15,-9) |
| 57 | 581 | 588 | (-10,-15) |
| 58 | 592 | 711 | (-10,-15) |
| 59 | 601 | 608 | (-15,-9) |

The shared sustained cells had pivot (-20,-10) and recovery used
(-11,-15). X2 now translates those shared layers to the native body
anchor, including mixed equipment and hosts that omit X2 resources.
The original hitbox, velocity and world position are unchanged.
`X2DashRender` covers the device-free render calls and all 30 indexed
layers, including uploads with padded rows. The expected hashes were
calculated separately from the ROM, reading the five original lists
per image into 64 by 64 index buffers with pivot (26,16). These checks
do not establish final GPU output, animation parity for mixed equipment
or a complete movie match.

The corresponding X3 USA rows at `$3F:D03E` and `$3F:D06E` share the
ordinary image IDs. Their DMA descriptors at `$05:D17E/D190/D1A2`
select `$2E:B2E0/B7C0/BCA0` (1248, 1248 and 1312 bytes). The assemblies
and colors differ. For example, helmet image 58 contains 598 opaque
samples instead of X2's 711. The alternate rows at `$3F:D04C/D07C`
also reference images 104–111. The [X3 script selection](../x3-presentation-checks.md#horizontal-air-dash-and-damage-poses)
uses those alternate rows only with a different sheet.

Remaining checks include the special floor-material handlers, every
gun-bearing pose, and controller-only BizHawk comparisons across walls,
slopes and receiver resistance rows. The host falls back to the authored
muzzle when a native pose is unavailable. XSharp save/movie consistency
and original-game frame parity are distinct claims.

## Mounted guns and launch requests (B51, B65)

The wall and ceiling descriptions match two testable examples, Barite
Laser ($2D, stage 09 event 62) and Refleczer ($44, stage 06 event 14).
Their initializers at $07:DED0 and $2F:F65B retain class three from
$00:DA22. The previous host applied the hook defaults, 2 and 4, to
both bodies. At $08:DAB2 the row at $06:F4C8 instead gives 5 for $0C
and 1 for $15. This change is confined to positive original X2 attacks
on the two bodies. Crystal Hunter reflects separately. The beam, bosses,
invulnerability and other games keep their existing paths.

The USA CPU test runs the weapon and enemy passes at a controlled
separation. Ordinary contact kills a 4 or 5 HP mount and continues.
With 6 HP, the survivor has one point, the hook selects retirement
and the following pass releases it. Both outcomes consume 128 more
units. The charged tip restores its phase each time and spends 16 per
overlapping contact, reaching $01:A868 only on the lethal visit. The
next visit sees no receiver. Neither mount requests a terrain pull.

For stage 03 events 127 and 133 the horizontal offset of the wall
box is three pixels towards the front. The old host negated it in the
local box and again at the entity boundary. The ordinary tip reaches
16 pixels ahead and 10 behind, the charged tip 19 and 13. Refleczer
reaches 14 or 17 on both sides. The edge itself is included.

The launch command at $08:C4E9 runs after admission and before actor
activation. Selection $0C gives $FF (no request) or $47 (charged).
Only the ordinary hook requests $46 at $01:985C. Both initial costs
are 128 with at least 256 units available. Allocation and energy
failures issue neither request. The packaged-stage test records the
single Common request without enabling output. Listening and replay
of the reported route on Windows remain manual checks.

Run `test_x2_mounted_chain` and `test_x2_selected_launch` from
`tools/parity` with the private X2 USA image. The managed checks are
`X2MountedReceiverTests`, `X2StrikeChainSoundTests` and the existing
Strike Chain contact, pull, retirement and firing timer tests.

### Wall approach and contact

The first shot can encounter a different horizontal box when the
mount starts inside terrain. The old approach checked one point and
stopped one pixel short or passed the native contact. $07:DF24 moves
one pixel toward the wall, then uses $08:CD5E with the terrain half
of $06:CD8A. The five fields starting at +5 describe the contact
probes. The damage rectangle in the first four bytes is independent.

The CPU test checks both fractions at 32 placements. The eight
managed examples in `X2BariteMountTests.cs` cover both orientations
in stages 03, 05 and 09, initial overlap and free approaches of up to
twelve visits. They failed before the change. Both checks keep the
subpixel component at contact and follow the mounted position for
two further visits. The carrier path bypasses the wall approach.
