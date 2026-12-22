# Gravity Well source extraction

This packet was originally mislabeled Frost Shield in commit9d0556f1.
It is now identified as Gravity Well. The corrected Frost Shield sources
are retained separately in ../x3-frost-shield.

Supported source is the X3 USA headerless ROM with SHA1
B226F7EC59283B05C1E276E2F433893F45027CAC.

X3GravityWellControl implements the two projectile state machines without a
graphics or sound host. The optional X3 profile registers gravity_well.
In LevelSandbox set XSHARP_WEAPONS=gravity_well and XSHARP_WEAPON=gravity_well.
Equip X3 arms for the charged action. Hold through the first well's return
before releasing. A single active well owns the slot ($06:B380[6] = 1).

## Gameplay integration

Selection $0C reads 256 units at $06:B35E and zero additional units at
$06:B374. The native armor discounts still apply. $04:A255 selects player
state $6E. Assemblies $33 and $34 share $3F:D09E. Ground script $23 at
$3F:D26A runs 3+3+8+3+3+16 ticks before marker $40. Air script $24 at
$3F:D296 runs 3+3+3+16. The weapon counts up to the marker while holding
the firing pose. $01:8C7C reads $1FD1 bit 1 for the higher arm offset.
The ordinary return tests the 8-pixel half extents at $06:B9E0 against
the player. The field dispatches capture requests independently of direct
weapon damage and waits for hidden rising targets at charged expiry.

The X3 package supplies the ordinary vortex, charged orb and particles
from the original transfers. Native player poses and movement lock,
per-slot enemy projectile eligibility, audible cue validation and full
movie comparison still need review. The attack scans eligible engine
entities without imposing WRAM pool sizes on custom layouts.

Run the muted gameplay checks after building XSharp.Assets.X3 and the smoke host.

~~~powershell
$pkg = (Resolve-Path XSharp.Assets.X3/bin/Debug/net9.0/XSharp.Assets.X3.dll).Path
dotnet run --no-build --project tests/XSharp.LevelSmoke -- --penguin 0 --gravity-well "--asset-package=$pkg"
dotnet run --no-build --project tests/XSharp.LevelSmoke -- --penguin 0 --demo-assets-only
~~~

The first run checks input, return, cast, debits, expiry and restore using
the mounted X3 package. The second checks the absence of X3 dependencies.
GravityWellIntegrationTests exercises interrupted and completed aerial casts
with an isolated receiver.

## Shared weapon records

Ordinary actor $0C writes the bank $06 collision pointer at +20 on
launch ($01:A437, $B9E0), expansion ($01:A4D6, $B9E5) and return
($01:A540, $B9E0). The two boxes both have radii 8 and 8. Expansion
sets +3A to 180. $01:A4E8 skips the decrement if the field was already
offscreen, leaving the remaining count for the next occupant. Closing
keeps the expanded box until the return starts. Charged actor $15 stores
its 300-tick timer at +37 and leaves +20 and +3A alone. The X3 weapon
pool retains the pointer and byte across retirement for reuse by the
Kangaroo drill and Frog torpedo respectively. X3SpecialWeaponSlotTests
checks both launch paths and follows the ordinary shot through return.

## Charged particles

$01:B9EA increments the field clock. Every fourth scan $02:D859 searches
40 effect slots starting at $1818. Only a successful allocation consumes
two RNG draws. The first chooses variant 3..6. The second supplies the low
seven bits of camera-relative X. Clock bit 2 selects the half, starting on
the right. Native Y starts at camera top + 224. Wider and taller viewports
scale the horizontal sample and use the current bottom edge.

$02:F263 looks up the four entries at $06:D8EA, all assembly $0F.
Selectors 5..7 hold images 25..27. Selector 8 cycles images 28..30.
The $1C movement entry ($02:F414) tests the 64-pixel retirement margin
before advancing animation and moving up 16 pixels. It tests the 32-pixel
drawing margin after movement. At 224 pixels high with a stationary camera
the particle displays on updates 1..16 and retires on update 20.
The engine currently uses the emitter layer for all four draw queues.

GravityWellIntegrationTests checks all selectors, retained slot fractions,
a full effect pool and both margins. GravityWellSmoke saves after 13 field
updates and compares restored particles immediately and nine ticks later.
These checks cover deterministic simulation. Ordering against the other
actors in the four draw queues remains to be compared.

## Projectile graphics

X3 USA assigns sprite $0F and DMA table $05:E31D at $01:A439.
Selection program $4A loads $2C:C640 into VRAM word $6580. Its next two
entries supply the HUD and do not belong to this sprite. Palette $4C
at $06:843C points to $0C:B040. The weapon uses CGRAM $B0, independently
of the player palette. Image numbers below are decimal.

The active loop at $3F:8A7B uses images 15 through 20 interleaved with
21. Image 14 leaves the center in tiles $56/$57 and $66/$67 through
transfers to $6560 and $6660. The active loop replaces the outer parts
without overwriting those four tiles. Image 21 and particles 28 through
30 depend on the selection program. Charged images 22 through 27 use
their own two transfers.

The X3 asset project imports build/X3ProjectileResources.targets.
Rebuilding reads the local X3 source and embeds Weapons/X3/GravityWell.bin
in the optional package. A supplied GravityWellX3.json atlas still takes
precedence. The engine keeps the existing selector timing and facing.

X3ProjectileArtTests compares the packet and all 31 centered images to
independent direct decoding. GravityWellKeepsTheCoreBetweenExpansionAndTheActiveField
checks DX9 readback for images 0, 14, 15, 21, 22, 25 and 28. Neither
check compares the complete rendered scene to a movie.
With XSHARP_TEST_ROM_X3 set, X3ProjectileArtMatchesTransfersInAnimationOrder
replays selector groups 0/1/2/2/3/0 and 4/5/6/7/8 directly from the ROM
transfer records. It compares the local coordinates and pixels against the
preloaded frames, including the second pass through the active loop.

## Reviewed enemy reactions

The actor row comes from $06:E292 + 5*(event ID - 1). The word directory
at $06:E4A5 leads to the reaction byte indexed by projectile $0C or $15.
The generic routine at $02:DB3F dispatches on the low three bits.
These values select behavior rather than direct damage.

| Actors | Ordinary | Charged |
| --- | --- | --- |
| Blady, Tombort | Pull | Lift |
| Earth Commander, Notor Banger, Caterkiller, Helit, Wall Cancer, Mine Tortoise | Shake | Lift |

Crablaster has a zero response. Ray Trapper uses a private routine at
$07:B440 even though its row resembles Helit's. Projectiles sharing an
actor's graphics do not inherit its response.

The actor continues its normal updates during the initial countdown.
$02:DBB2 uses a quarter of the signed $06:E10E displacement through the
30th pull tick. $02:DBD9 then accelerates at countdowns 21 and 13.
$02:DCCE indexes horizontal shake by the global clock. $02:DD41 applies
a quarter pixel per frame squared after the initial charged shake.
GravityWellReceiverTests covers both pull directions, release, actor
selection and a simulated charged lift through retirement. Enemy-specific impact
emission, palette changes, projectile reactions and full movie parity
remain unverified.

## Dispatch

Player weapon directory 80:F7A8 maps ordinary actor 0C through wrapper 80:F830
to 01:A3CD. Charged actor 15 goes through 80:F85D to 01:B915. Selection 0C
uses those actor ids in the rows at 06:B38B and 06:B396. Both initializers select
sprite assembly 0F. Enemy projectile pools have a separate directory.

Ordinary source extends to 01:A672, the next weapon entry. Charged source
extends to 01:BAC8. Exact spans, bytes and ROM identity are in native/source.json.

The ordinary initializer stores FC00 horizontal velocity, mirrored by the
facing helper, E0 acceleration, FF00 limiting velocity and a target 64 pixels
along the firing direction. Later phases use collision pointers 06:B9E0 and 06:B9E5,
animation selectors 0..3 and a B4 lifetime byte. These values require full branch
context during adaptation. Charged initialization uses selector 4, a 012C word
timer, zero velocity and C0 acceleration.

## State table recovery

The ordinary routine table 01:A3D2 has 6 entries and secondary table 01:A457
has 5. Charged routine table 01:B91A has 6. Secondary table 01:B971 has exactly 3
pointers, to 01:B983,01:B9A5 and01:B9C0. Instructions occupy 01:B977..B982
before the first target. The first-target-distance heuristic inferred 9
entries and incorrectly interpreted these instructions as pointers.

Cpu65816.Recover now accepts reviewed per-table counts. Existing consumers
retain their default recovery policy. The exporter supplies all four counts.
Recovery remains exploratory for unresolved call return modes and other
inferred tables. Raw spans are authoritative. Instruction counts do not
measure reverse-engineering coverage.

## Controller evidence

$02:D7C2 subtracts signed acceleration before moving. $01:A46D clamps
the stored speed afterward. Travel therefore continues at 224 subpixels
per tick while stored speed reads 256. At $01:A48B ADC retains the carry
from SBC. The expansion starts when the pixel word equals target + 1.
From integral X=160 the leftward shot expands at tick 29 (97.125), the
rightward at tick 32 (225.5). A starting fraction of 192 changes the
rightward case to tick 31 (225.375). These are CPU-derived test vectors.

The two transitions wait for both the last marker and countdown 1.
Selectors 1 and 3 run 14 ticks each. The active phase counts down before
requesting capture, giving 179 scans with delay 60 at full visibility.
$01:A578 uses $04:D308 with octants $06:B42C and doubles the velocity
pair at $06:E18E. Return targeting updates every fourth global tick.

The charged release requires player state $6E and bit 6 of $09E7. $01:8C7C
keeps slot fractions and positions the orb two pixels opposite facing,
36 or 44 pixels above the player. It accelerates upward by 64 subpixels
each tick. Phase 2 reads the preceding visibility after moving. Phase 4
counts down from 300, requests delay 1 and alternates particle halves
every fourth active tick. At expiry $01:BA58 extends the timer by one
while either receiver pool contains an active routine 6 record with
zero visibility and bit 6 of +33 set. Tests supply that predicate.

## Regeneration and tests

Run with the supported local ROM.

~~~powershell
dotnet run --project EnemyExtractor -- --rom <X3-USA.sfc> --player-weapon x3-gravity-well --output <new-directory>
~~~

Copy X3GravityWellData.g.cs into XSharp/Engine/Players and the other
seven files into the native directory. The generated data includes nine
animation scripts from $3F:8A38 and the two aiming tables. The 31 OAM
images describe layout only. Run GravityWellTests in XSharp.Tests for
motion and timing, and GravityWellSourceTests in EnemyExtractor.Tests
with XSHARP_TEST_ROM_X3 set for regeneration checks.

Extractor tests include synthetic gapped-table recovery, wrong-revision rejection before
output creation, exact source-byte comparisons and byte-identical exports.
Omitting the reviewed table counts reproduces the captured regression.
Restoring them makes it pass.
