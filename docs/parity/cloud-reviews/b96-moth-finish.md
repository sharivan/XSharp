# B96–B98 · X2 USA, first Pararoid fight from Slope Jumps

**The center survives as a submitted actor for 423 more updates
after its HP reaches zero. The attached parasite can then take
damage as a free body. On defeat it stays in its slot for 180
passes, submitting on 90 of them.**

## Boundary and input

The [movie](p01-moth-slope.md) ends at 568. All plus signs count
**synthetic** controller samples after that endpoint. The
[runner](../../../tools/parity/native_x2_moth_finish.py) verifies
the recorded prefix and reuses the [room entrance](b94-moth-approach.md)
and [attachment checks](b95-moth-parts.md) through +425. The
following 722 updates continue from that computed
state. No additional camera, HP, counters, actor placements or
RNG values are supplied.

| Start | End inclusive | Held input |
|---:|---:|---|
| +535 | +587 | Right |
| +589 | +643 | Fire on odd updates |
| +821 | +882 | Left |
| +907 | +939 | Right |
| +937 | +963 | Fire on odd updates |
| +947 | +963 | Jump |

Combine overlapping rows. Leave all other inputs clear through
+1147. There is one player service and one logic counter advance
on every update. The eight rewritten foreground words persist.
The observer verifies priority order against all
12,523 CPU submissions. The command model counts
46,516 component attempts and 6,651,019
ticks in this extension. A [separate display check](b164-pararoid-display.md)
now repeats the synthetic inputs on BSNESv115+ and follows
the primary command through +1146. The final command on +1147
has no paired display.

## B97 · One pixel changes the receiver

Twelve regular projectiles occupy the three slots starting at
`$10D8`. The four volleys start at +589, +603, +617 and +631.
Each creates three shots two updates apart. The [center](../native-code/x2/x2-shared-0489e9.md)
takes three points at +601, +603, +605, +615, +617, +619,
+629, +631, +633 and +643. All ten arrive at (3005, 428).
At `$08:DAD4` the byte accumulator, 16-bit X and Y, DBR 6
and D identify the receiver, projectile and damage lookup.
The center uses `$06:F4C8`. Its first raw post-hit HP is
`$9B` and its last is `$80`, with zero in the low seven bits.

**Upper control.** From +587 add Jump to +588 and +589.
The first shot deflects at `$0D98` on +599. Add Jump only
on +589 and two shots reach distinct receivers on +601.
The top accepts slot `$1118` first at (3001, 423), leaves
127 HP and changes the shot action to 4. The center then
accepts `$10D8` at (3005, 428), drops from 30 to 27 and
changes that shot action to 8. Deflection uses `$06:F456=$80`.
The same-step observations preserve this order.

**Lower control.** Fork the same +630 state twice. Remove the
remaining input stream and launch a single shot at +638 or
+639. Two older projectiles still hit at +631 and +633, leaving
three HP in both forks. At the first comparison the projectile
and both X coordinates match. The sole positional difference
is one pixel in receiver Y.

| Launch | Update | Shot | Center and lower origin | Shot action | Result |
|---:|---:|---|---|---:|---|
| +638 | +650 | (3005, 428) | (3022, 415) | 6 | Center loses its last 3 HP |
| +639 | +651 | (3005, 428) | (3022, 414) | 2 | Still travelling |
| +639 | +652 | (3011, 428) | (3022, 414) | 2 | Still travelling |
| +639 | +653 | (3017, 428) | (3024, 413) | 4 | Lower deflection, center stays at 3 |

For this projectile, (−17, +13) reaches the center and
(−17, +14) passes. At (−7, +15) the lower receiver gets
the same deflection byte as the top. Keep this separate from
the raw hitbox dimensions. The [isolated receiver tests](../../../tools/parity/test_x2_pararoid_receivers.py)
cover the descriptor boundaries and both deployments.

## B96 · The request waits for the chassis action

On +643 the center posts bit zero of chassis +`$39`. The scan
stops after the center on that lethal update. On +644 the raw
HP byte becomes zero. Both center and lower slots keep the
chassis's current integer position. Their independent +`$17`
frames continue changing. For example, the center switches
from 0 to 3 at +678, the lower from `$8F` to `$A6` at +679.
They return to 0 and `$8F` at +760 and +761. The lower
+`$11` stays `$29` in this run.

| Update | CPU decision |
|---:|---|
| +668 | First [action comparison](../native-code/x2/x2-actor-pararoid-s38.md) at `$04:85D6` |
| +806 | 139th consecutive comparison with flags equal to one |
| +807 | Flags equal three. `$04:85DC` selects lifecycle four. The final flags again equal one |
| +808, +867, +897 | Two limbs, two delayed pieces, then the top start falling |
| +899 | Attached body +`$33` wraps from 255 to zero. The body joins the center scan for one pass |
| +937 | `$04:89BC` posts `$0E` to the earlier body slot with X=`$0D18`, M8 and X16 |
| +938 | [First free action](../native-code/x2/x2-shared-01c918.md) at `$01:C918` before the first body debit |
| +1065 | [Chassis retirement](../native-code/x2/x2-shared-048994.md). The center and lower enter lifecycle four |
| +1066 | Both follower headers clear. Both still reach the priority queue and command |
| +1067 | Neither follower is submitted |

The request takes 164 updates to reach acceptance and 131 more
to reach the free controller. An unconditional delay of 225
from the same hit would expire at +868, **70 updates early**.
This gives another action history for the [earlier controlled
comparison](../native-chassis-detach/README.md).

### Motion and inherited fractions

The headers for the five released parts are vacant in the last
movie sample. Their Y fractions at +`$07` already contain 64,
0, 54, 160 and 224 at `$0E18`, `$0ED8`, `$0DD8`, `$0E98`
and `$0D98`, respectively. The CPU retains them through allocation
and integer attachment. The verified starting screen Y is
150 plus the retained fraction. The per-visit increase in
256ths is 64 times the fall age, starting at one. All five
retire on visit 33. The [camera and fraction controls](b96-moth-fall.md)
explain why the aligned fixture took 37.

### Command clipping

The [40 sampled packets](b96-moth-finish.json) include the rows
below. The center attempts twelve components, the lower eleven,
until both disappear from the command. The last four columns
count cursor increments in the resident program. A zero means
the slot was submitted. A dash means absent. Screen Y refers
to the attached pair. The last effect is the request at +1125.

| Step | Screen Y | Center | Lower | Parasite | Last effect |
|---:|---:|---:|---:|---:|---:|
| +643 | 162 | 12 | 11 | 2 | — |
| +644 | 162 | 12 | 11 | 2 | — |
| +807 | 150 | 12 | 11 | 2 | — |
| +938 | 170 | 12 | 11 | 14 | — |
| +959 | 181 | 12 | 11 | 16 | — |
| +960 | 181 | 12 | 11 | — | — |
| +961 | 182 | 12 | 11 | 16 | — |
| +980 | 191 | 12 | 9 | — | — |
| +1000 | 201 | 12 | 7 | — | — |
| +1020 | 211 | 12 | 2 | — | — |
| +1040 | 221 | 10 | 1 | — | — |
| +1065 | 234 | 7 | 0 | 16 | — |
| +1066 | 234 | 7 | 0 | — | — |
| +1067 | — | — | — | 16 | — |
| +1125 | — | — | — | 16 | 4 |
| +1137 | — | — | — | 16 | 4 |
| +1138 | — | — | — | — | 4 |
| +1139 | — | — | — | — | 4 |
| +1146 | — | — | — | — | 2 |
| +1147 | — | — | — | — | — |

The chassis descends from world Y=406 by half a pixel per
update from +898. At +1066 the last pair still passes the
CPU's [−16, 240) vertical range. The [independent sweep](../../../tools/parity/test_x2_moth_clipping.py)
changes only the camera after queueing, using 55 integer screen
heights and a fixed horizontal displacement of 96. Its first
partial lower count occurs at 191, first partial center count
at 215 and first zero lower count at 222. In the [command](../native-cx4-programs/program.md),
PC `$84` adds 15 to each component Y and `$85..86`
rejects biased values at least 239. The same-frame values
7 and 0 therefore coexist with both headers already cleared.
The model checks a 544-byte transfer each service without
retaining its contents. Final pixels, occlusion, per-line limits
and the mapping from these IDs to visible anatomy remain open.

## B98 · Last shot, alternating requests and cleanup

The released body starts with 36 HP and uses descriptor
`$06:C320`. Twelve regular hits for three at `$06:F4A2`
arrive first on +938 and then every other update from +939
through +959. Omitting the final jump from +947 leaves 15 HP
at +963. The [aligned full-HP test](../../../tools/parity/test_x2_pararoid_full_hp.py)
uses a different charged opener. Its action clocks and first
damage amount should stay attached to that fixture.

The final hit occurs on the same pass as damage to X. The
debit hook first sees X at 28. `$08:D9E9` then stores 27,
`$08:D9FF` sets bit seven, and the [HUD tail](../native-code/x2/x2-shared-00d4bb.md)
at `$00:D566` clears it. Removing only Fire on +959 leaves
the body alive with 3 HP and preserves all three writes to X.
On +960 both forks still end with X at 27.

On +959 the defeated body at (2899, 382) keeps frame `$B1`.
It has lifecycle four, HP byte `$80` and +`$30` zero.
The first countdown value at +960 is 179. Through +1138 the
body keeps that origin and frame and submits to `$0740`
on even values of `$09CC`. The first is 106 on +959. There
are 90 such submissions. Eleven explosion requests occur
every 16 updates from +965 to +1125 inclusive. The last
uses `$1838` at (2895, 398).

The last parasite submission is +1137. The body retires on
+1139 with a final scan and item word `$0002` at `$1522`.
The last effect is still submitted through +1146. It retires
on +1147. These are distinct deadlines.

## XSharp at 999a448e

The [compiled checks](../../../tools/parity/test_x2_moth_blink_managed.py)
read the Release assembly under `XSharp.Enemies.X2`.
`PararoidS38Armor.OnBreak` stores 225. Source inspection shows
`PararoidS38Components.Advance` derives its active flag from
armor health while an armor receiver exists. The compiled
`PararoidS38CenterVisual.Advance` passes that argument directly
to the visibility setter. This loses the long interval of
center submissions after the lethal hit.

`PararoidS38.OnBreak` writes visibility false. The compiled
defeat branch returns immediately after `AdvanceDefeat`, before
the later visibility-true path. The arena starts at 180 and
does not assign visibility in its own update. That countdown
agrees with the CPU lifetime. The alternating body requests
are missing. The compiled pure `DefeatEffect` function accepts
exactly 64 of 1,024 clock-and-offset combinations, consistent
with the 16-tick cadence. The four offset pairs use X deltas
−4 and 12 and Y deltas 0 and 16.

The local test projection lacks embedded enemy resources.
The comparison inspects compiled assignments and executes the
pure effect calculation. It does not run an entire managed
room, repeat its RNG history or compare rendered output.

Run `python tools/parity/native_x2_moth_finish.py` for the
public checks. With private X2 USA and the reference directory,
add `--private ROOT` to replay from the archive and test all
seven controller forks. Add `--write` to regenerate the report.
