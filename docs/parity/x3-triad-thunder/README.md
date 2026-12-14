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
against the marker, not inferred from the sum of all frame durations.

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

## Runtime and regression checks

The optional X3 profile registers `triad_thunder`. The player waits for
landing, then the field drives the cast clock. The host uses ticks 24, 84
and 210 as the start of the three animation flags above. Its camera clock
toggles on the request tick. The first displacement occurs on tick 26.
With native slots enabled, initial admission requires three free records.
The normal leader alone debits each repeat. Each arc has a separate slot.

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
interruption. Remaining work includes the player slam animation,
composed projectile graphics (the fallback is procedural), detailed
contact reactions, terrain edge cases and movie comparison.
The clock and shake checks describe the current integration. They do not
establish frame parity with the original.
