# X3 Triad Thunder

The supported headerless USA image has SHA1
B226F7EC59283B05C1E276E2F433893F45027CAC. The native packet contains
the source spans, four bounded disassemblies, their recovery metadata,
11 animation scripts and 48 OAM layouts. The disassemblies omit helpers
reached by some calls. Treat the source spans as authoritative.

~~~powershell
dotnet run --project EnemyExtractor -- --rom <X3-USA.sfc> --player-weapon x3-triad-thunder --output <new-directory>
~~~

Copy X3TriadThunderData.g.cs to XSharp/Engine/Players and the other
files to this directory's native subdirectory. Set XSHARP_TEST_ROM_X3 to
the local image for TriadThunderSourceTests. The test checks that repeated
exports match, compares raw spans to the ROM and checks the generated C#
against the file used by the simulation.

## Dispatch and timing

Selection $06 indexes the fourth entry (including the buster) in the
$06:B38B and $06:B396 tables. $80:F7A8 indexes the wrapper stubs.
The base cost is $0100 at $06:B358 with $0200 extra at $06:B36E before
equipment adjustments. $04:A4CA branches to $04:A4F3 for
selection $06 on charged input and rejects nonzero player byte +3C.
The X3 Wind Turbine sets bit 0 of $0A14 (player +3C) at $07:E305
and clears it at $07:E2F3 and $07:E276. A charged release in the
updraft is rejected before spending energy. $04:A2DA checks it again
while waiting for the floor and exits through $04:A75B. The XSharp
adapter uses a source reference so removal also ends the updraft.
The basic debit at $04:A55A accepts a positive partial balance and
clamps to zero if the remainder would be negative.

| Actor | Entry | Role |
| --- | --- | --- |
| $09 | $01:9A0B | Three ordinary nodes |
| $1B | $01:9CD3 | Connecting arcs and outgoing lightning |
| $12 | $01:B167 | Charged field |
| $0F | $01:B230 | Paired ground discharges |

$01:9A1C creates two more nodes from node zero. The nodes move for eight
ticks and follow the player's integer displacement while retaining slot
fractions. They activate contact for 30 ticks before creating connecting
arcs, then wait 38 more. $01:9BE4 qualifies four held updates.
$01:9C17 allows three repeats if the leader can pay for each. The other
nodes observe the leader's phase. $01:9C53 reverses both velocity
components with $01:8CB3 for a 16-tick crossing. A broken link or
exhaustion requests outgoing arcs and a 10..17 tick randomized wait.
$02:D6F8 then accelerates the spent node downward after the speed clamp.

$01:9D04 and $01:9D48 select arc orientation from $06:B983 and $06:B995.
Outgoing arcs follow the player through the final marker and then move
independently. $01:9E8A uses the animation timer parity for diagonal
hitboxes. The odd path masks the flags with $007F, including the high
nibble. The even path can index a separate table at $06:B95C. The span
extends through $06:BA1B to retain the odd lookup for flag $34.

$04:A2B3 waits for landing before selecting animation $22. For X with
assembly $33 or $34, the table at $3F:D09E resolves this to $3F:D2B9.
Its first seven entries take 3+3+3+3+8+2+2 ticks. Flag $20 then lasts
60 ticks, flag $40 lasts 120 ticks, and the closing frames have durations
3, 3 and 3 with the last marked $80. Player state exit must be checked
against the marker. $04:A305 reads bit 7 before $04:B8FB advances
the animation. The first tick with $80 still belongs to state $72.
On the following update $04:A6EA returns to the regular player control.

An airborne request selects $57 ($3F:CF2A, image $1B) and calls
$04:AF72 with X=$AE. The entry at $06:B320 clears both speeds and
sets acceleration to $40. $04:A2ED clamps the previous downward speed
to $0580 before $04:B86C calls $02:D6F8. Consequently the actual
per-tick displacement reaches $05C0. In XSharp the waiting phase
uses the shared falling cell and keeps ordinary world collision active.

## Player graphics

The X3 package and test assembly embed the raw transfers for the eight
images of $22. The input is the tracked USA image. $06:B26C selects
$05:D334, whose signed offsets lead to the transfer descriptors. The
destination rows at VRAM $6000, $6100 and $6200 have a 512-byte stride
even for short transfers. The OBJ pointer table at $0D:8000 supplies
sheets $33 (blue), $34 (helmet), $35 (arms), $37 (legs) and $36 (body).
Only the matching X3 pieces are drawn during this action. Equipping
parts from other games does not create a corresponding X3 pose.
The X1 demo has no dependency on this optional resource.

$01:B1AF waits for player state $72 and marker $20. The next update
centers the field on the camera, enables contact and calls $04:D5A2
with A=6, X=3, Y=1 every eight ticks. Each ground actor waits separately
for marker $40 and uses selector 10. Its terrain probe is 4 by 4 while
its damage box is 26 by 30. Horizontal movement calls $02:D7F3,
vertical movement $02:D812. At a vertical edge, samples at Y+2 and
Y-2 test the $33 material threshold before reacquiring a horizontal edge.

## Interrupted triangles

$01:9C8B tests bit 7 of $1112, $1152 and $1192, the three +3A bytes.
The host tests the three linked entities together so the same rule works
without fixed slot limits. $01:9ED1 selects a list at $01:9FA0 using
the current image minus ten. Each triple gives a direction and signed
offsets. $01:9F08 multiplies the velocity table components by four,
mirrors X using $01:8CA4 and flips Y using $01:8CB3. Effect 10 subtype
$11 maps to assembly $0B selector 9 at $06:D922. These particles share
movement service $1C, the effect pool and retirement checks with Gravity
Well. The scatter test covers images 10 through 39, including empty runs.

## Projectile graphics

The X3 package embeds 3,164 bytes from the original USA image in
`Weapons/X3/TriadThunder.bin`. All 48 images use the OBJ directory
at $0D:8021 (assembly $0B). The palette loader at $00:D66E takes
selection $06 plus $40 and a destination offset of $30. Resource $46
at $06:842D supplies the 16 colors at $0C:AFE0 for CGRAM $B0.

| Request in Y | Call site | Source bytes | VRAM word destination |
| --- | --- | --- | --- |
| $44 | $04:DCD4 selection | $2C:AB00 ($300), $2C:AE00 ($40) | $6500, $6700 |
| $38 | $01:9A56 ordinary leader | $2C:A700 ($400) | $6300 |
| $3A | $01:B18D charged field | $2C:AE40 ($E0), $2C:AF20 ($80) | $6300, $6400 |

$00:872F indexes $06:97AD by byte offset. The first two selection
transfers supply all resident tiles sampled by this weapon. The last two
selection writes refer to other graphics. Images 0..43 use the resident
tiles and the ordinary transfer. Selector 10 uses images 44..47 with
the charged transfers in the same rows. The engine keeps each native
pivot, including negative offsets for arcs extending away from the actor.
Explicit atlas overrides still take priority. Without either asset the
profile is unavailable, preventing accidental precache in the X1 demo.

TriadThunderSpriteTests.cs checks the raw packet, source instructions
and four pixel digests from an independent decode on actor-centered
canvases. This covers shape, pivot, tile flips, overlap and colors
before the runtime mirror and flip applied by individual actors.

## Player palette selection

$04:B6D6 uses $100 plus the even selection byte to index the palette
directory at $06:8180. $01:805B loads 16 colors starting at CGRAM $90.
This is separate from the projectile palette at $B0. The ordinary Buster
and Hyper Charge retain the existing gold armor override. Weapon selection
uses the weapon colors, including when armor is equipped.

| Weapon | Selection | Resource | Descriptor | Colors |
| --- | --- | --- | --- | --- |
| Triad Thunder | $06 | $106 | $06:85BE | $0C:A4C0 |
| Gravity Well | $0C | $10C | $06:85CD | $0C:A520 |
| Frost Shield | $0E | $10E | $06:85D2 | $0C:A540 |
| Tornado Fang | $10 | $110 | $06:85D7 | $0C:A560 |

~~~powershell
dotnet run --project EnemyExtractor -- --rom <X3-USA.sfc> --player-weapon x3-player-palettes --output <new-directory>
~~~

Copy PlayerPalettesX3.json into XSharp.Assets.X3/Weapons. The exporter
includes all eight recolors independently of weapon availability.
The optional playerPaletteAsset field selects a packet. Its row role
matches the profile ID. The engine prepares playerPaletteName during
level precache. Tornado Fang continues using the equivalent row in its
existing atlas. X3PlayerWeaponPaletteTests checks all rows and the two
white slots exchanged in the indexed player sheet. The Triad Thunder
smoke selects each of the four weapons in turn and returns to the
original Buster palette before the first input tick.

## Runtime and regression checks

The optional X3 profile registers `triad_thunder`. The player waits for
landing, then the field drives the cast clock. Both the player and the
actors read the same script. The markers start at ticks 24, 84 and 210.
Field contact runs from 25 through 210 inclusive. Tick 211 disables
contact and tick 212 releases the actor. The camera clock
toggles on the request tick. The first displacement occurs on tick 26.
The normal leader alone debits each repeat. Each arc has a separate slot.

## Shared weapon records

$04:A44A calls $02:D8C4 for one record before the debit. The calls at
$01:9AA1 (nodes) and $01:B201 (ground actors) independently request the
two children. A partial allocation does not cancel the leader or refund
its energy. XSharp checks this with zero through three free native records.
Unbounded custom layouts keep their entity-capacity preflight.

* Ordinary nodes set +20 to $B93C and +3A to $80. Four held ticks set
  bit 6. The transition to phase 4 clears that request. A failed link
  jumps to $01:9B7E and clears +3A. Normal expiry jumps directly to
  $01:9B80 and retains bit 7 while the nodes fall. Losing a satellite
  and releasing the button consequently give different results.
* Connecting arcs initialize +20 to $B940 or $B944. Outgoing arcs jump
  from $01:9DA1 to $01:9E4E without assigning +20. In native slot mode,
  the previous box survives until $01:9E39 calls $01:9E8A. Both arc
  types clear +3A. Diagonal flags $11, $23 and $34 can address $B98C,
  $B9D4 and $BA18 respectively. Those offsets are part of the verified
  $06:B93C..BA1B span. The Kangaroo drill can reuse these same records.
* The charged field and ground actors clear both position fractions
  and write $BA72 and $BA76 respectively, preserving +3A. During windup
  $01:B2B1 writes the player's integer X and Y+16. At release $01:B2E0
  calls $04:C0F7 to resolve the probe immediately. The XSharp adapter
  sweeps down to the requested point from the player to avoid starting
  inside the floor.

The tests exercise controller state, live pool contents, reallocation
and the two ground actors separating after release. The three linked
actors model the fixed WRAM checks. Unrelated occupants at those exact
addresses during a fragmented allocation remain unverified.

~~~powershell
dotnet build XSharp.Assets.X3
$pkg = (Resolve-Path XSharp.Assets.X3/bin/Debug/net9.0/XSharp.Assets.X3.dll).Path
dotnet run --project tests/XSharp.LevelSmoke -- --penguin 0 --triad-thunder "--asset-package=$pkg"
dotnet run --project tests/XSharp.LevelSmoke -- --penguin 0 --demo-assets-only
~~~

The first smoke runs the X3 player on the Penguin map, drives ordinary and
charged shots through input, and restores a snapshot before ground release.
The second checks the X1 demo without the X3 package. TriadThunderTests,
TriadThunderArcTests and TriadThunderChargedTests cover the controllers.

The smoke also removes one satellite while three arcs are connected,
checks the nine resulting particles and tests air release, landing and
interruption. TriadThunderPlayerTests.cs checks the airborne trajectory,
every grounded pose and marker, the exit, and indexed texture hashes for
all eight images across five layers. Remaining work includes detailed
contact reactions, terrain edge cases and movie comparison.
The clock and shake checks describe the current integration. They do not
establish frame parity with the original.
