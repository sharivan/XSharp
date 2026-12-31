# B318. The missing Thunder Slimer shell in X1

**The entire shell is present in the packaged level.** In the ordinary
map order at `79557df3a`, low foreground covers all 4,680 opaque
shell samples at the centered position. The native high BG2 layer wins
at those same coordinates. It also mixes with the body underneath.
An opaque replacement drawn above the body would hide the body.

This is a CPU, source and indexed-pixel comparison for headerless X1
USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The
[tool](../../../tools/parity/native_x1_slimer_shell.py) reads the private
image and the tracked [06.xlevel](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel) in memory. The
[tests](../../../tools/parity/test_x1_slimer_shell.py) save no pictures.

## Separate the four sources

| Source | Native owner | Evidence |
| --- | --- | --- |
| Shell | High BG2, palette 7 | Placement 40 at `85:960B`, file `02960B`, loads the page pair through the [transition](../native-code/x1/x1-event-0d.md). |
| Body | OBJ2, palette 4 | Placement 41 at `85:9613`, file `029613`, admits controller `$0E68`. Its +`$31` points to [small ID 32](../native-code/x1/x1-pool-f3cf-32.md) at `$1928`. Child +`$0C` points back. |
| Four thrown bubbles | OBJ3, palette 5 | Four [ID 19](../native-code/x1/x1-pool-f793-19.md) records at `$1428..$14E8`, stride `$40`. They can cover the shell. |
| Powered spark | OBJ3, palette 5 | Small ID `$10` at `$1948` in the sampled spark poses. |

The two rises build 136 transfers. Each of 2,048 destination words
matches the stage descriptor. The common patterns plus [stage resource
60](../native-stage-jobs/x1.md) give 19,968 bytes of character data in
the private probe. The first 256-pixel page contains the entire bubble.
The second page is transparent. Relative to (72,1112), the nonzero
indices span X -39…38 and Y -37…36 inclusive.
All 12 used indices and both package palette variants agree
with the stage row. The check walks the package scene, block, map and
tile, including flips. It compares the indices at **all 131,072 page
coordinates** and separately checks the high flag and palette for every
opaque point. Local tile numbers need not be equal.

## Where the host loses it

At body (3200,832) and camera (3072,768), BG2 scroll is (−56,1048).
The [anchor study](../native-slimer-anchor/README.md) checked the
offset. The current comparison adds the page pixels and the plane order.

1. [ThunderSlimer](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs#L160-L163) publishes the pivot.
   The [follow controller](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Logical/BackgroundFollow.cs#L129-L166)
   can apply that anchor without setting a repeating scene row.
2. The [upper terrain flag](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Logical/BackgroundFollow.cs#L25-L30)
   requires a repeating row and the [actor override](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/IBackgroundScrollSource.cs#L8-L16)
   defaults to false. The package has one follow entity and no blend entity.
3. With these defaults and the ordinary visible layers, the
   [world pass](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/BaseEngine.cs#L3760-L3781) sends upper BG2 to
   [the lower pass](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/SnesColorComposition.cs#L173-L194).
   [The map renderer](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/PowerPlantLighting.cs#L38-L47) draws it
   before the low foreground. At each shell position the foreground
   has an opaque low tile in the package and the ROM. This predicts zero
   surviving shell pixels before the actors even draw.
4. Check that the held Slimer page uses the high BG2 priority and
   blends specifically against eligible OBJ. Preserve higher projectiles,
   BG1 high and the separate camera handoff. Also check the shell outside
   the body. At t164 there are 2,254 shell pixels with no sampled OBJ.

This prediction assumes the cited host path, visible layers and the
recorded camera. It does not measure the live renderer or exclude
another fault before the map pass.

## Two simultaneous screens

The regular publisher writes `TM=$17 TS=$10 CGWSEL=$02`.
For BG mode 1 with high BG3, isolate the main-screen order
OBJ3, BG1 high, BG2 high, OBJ2, BG1 low. The second screen supplies
OBJ. The [controller](../native-code/x1/x1-actor-03.md) initially writes
`CGADSUB=$42` for half-add. Powered recovery toggles between `$02`
and `$42`. The outage branch never toggles in this window. These are
layer operations. No whole-screen fade is required for this effect.

| Route | t | $2131 | Body / bubbles / spark OAM | Shell only | Shell over body | Higher OBJ | Max OBJ / 8px columns |
| --- | ---: | --- | --- | ---: | ---: | ---: | --- |
| Powered | 139 | `42` | 35 / 0 / 0 | 2254 | 2426 | 0 | 9 / 12 |
| Powered | 164 | `42` | 35 / 0 / 0 | 2254 | 2426 | 0 | 8 / 12 |
| Powered | 192 | `42` | 46 / 0 / 0 | 2422 | 2258 | 0 | 14 / 18 |
| Powered | 193 | `42` | 46 / 4 / 0 | 2102 | 2185 | 393 | 14 / 18 |
| Powered | 197 | `42` | 47 / 4 / 0 | 2126 | 2381 | 173 | 14 / 19 |
| Powered | 198 | `02` | 47 / 4 / 0 | 2147 | 2408 | 125 | 14 / 19 |
| Powered | 199 | `42` | 47 / 4 / 0 | 2183 | 2414 | 83 | 14 / 19 |
| Powered | 200 | `02` | 47 / 4 / 0 | 2226 | 2414 | 40 | 14 / 19 |
| Powered | 217 | `42` | 47 / 4 / 6 | 2266 | 2296 | 118 | 16 / 25 |
| Powered | 218 | `02` | 47 / 4 / 6 | 2259 | 2302 | 119 | 18 / 27 |
| Powered | 256 | `02` | 47 / 4 / 0 | 2266 | 2414 | 0 | 14 / 19 |
| Powered | 257 | `42` | 46 / 4 / 6 | 2420 | 2142 | 118 | 17 / 21 |
| Outage | 198 | `42` | 47 / 4 / 0 | 2147 | 2408 | 125 | 14 / 19 |
| Outage | 217 | `42` | 47 / 4 / 0 | 2266 | 2414 | 0 | 14 / 22 |

The three pixel columns partition the shell. The first opaque OBJ in
OAM order supplies the comparison after transparency and flips.
For example at t198, position (106,31), high BG2 is `$214C`
and the underlying body is `$14A5`. Half-add gives
`$18E8` in the outage control. Powered full-add gives
`$35F1`. The calculation uses five-bit channels before brightness.
On t217 the spark and all four outgoing projectiles coexist with the
shell. No sampled shell line reaches the 32-object or 34-column limit.

## Weapon response

The shell has no separate hit record in these probes. A centered fresh
pellet on t163 leaves 48 HP, row 10 and +`$30=2`. On t164 the seal
clears before collision, HP drops to 47 and the eight-count response
already reads seven. The same one-point result occurs for individual
t198 and t199 controls with both math settings and on the outage route.

The centered receiver at `86:C4CB`, file `0344CB`, has radii 28 and
24. The ordinary pellet at `86:BE1D`, file `033E1D`, adds four per axis.
At the actual collision visit, offsets ±32 horizontally and ±28 vertically
hit. Moving one further pixel misses in all four directions. The visible
rim extends beyond this box. After a t164 hit, separate centered retries
on t165–171 still reach the weapon resolver without reducing HP. The
counter reaches zero **after** the t171 test. The next pellet on t172
takes HP to 46. Check the [host weapon row](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs#L166-L185)
against that ordering, especially on the last protected visit.

## Reproduction and scope

Use `python -B tools/parity/native_x1_slimer_shell.py --write --check-host`
with the private image and pinned revision. Omit `--write` to compare.
Omit `--check-host` to run without the pinned Git object. Run
`python -B tools/parity/test_x1_slimer_shell.py` for regressions.

Reuse the [controlled approach](../../../tools/parity/test_x1_slimer_anchor.py)
with player (2976,945), Right, CP1 corridor limits and marker 41 as t1.
Seed `$0BA6=$1236` once. Group 2 supplies OBJ resource `$5C`.
With no damage, the third 64-step check yields `$D778` on t192 and
offers the four projectiles before they submit on t193. Vary only
`$1F90` bit 6 for the outage comparison. It is a controller input,
without replaying a different level layout. Each pellet control
launches independently, restores the player record, omits the player
update and allows the normal four-pixel weapon motion.

Use the CPU scroll convention and OAM row coordinates for the pixel
projection. No unsampled OBJ, window mask, BG3 occlusion, interrupt,
device latency, scanline phase or complete display is inferred. Both
distortion controls are clear at the sampled visits. The simulated
admission omits the shaft between events. X2 and X3 are outside scope.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
| 84:AE57 | 022E57 | 8/8 | STA $30 | Inhibit weapon responses during the seals. |
| 84:AEB1 | 022EB1 | 8/8 | STA $00C1 | TS selects only OBJ for the second screen. |
| 84:AEB6 | 022EB6 | 8/8 | STA $00C9 | Select the second screen for math. |
| 84:AEBB | 022EBB | 8/8 | STA $00CA | Enable BG2 addition and the half bit. |
| 84:B41F | 02341F | 8/16 | STA $000A,X | Assign small actor $32 to the first vacancy. |
| 84:B427 | 023427 | 8/16 | STX $31 | Save the 16-bit body link. |
| 84:B40E | 02340E | 16/8 | STA $1F2E | Post the regular controller to the anchor consumer. |
| 80:D56E | 00556E | 16/16 | STA $1E8D | Commit BG2 X after the camera. |
| 80:D57C | 00557C | 16/16 | STA $1E90 | Commit BG2 Y after the camera. |
| 84:B110 | 023110 | 8/8 | BIT $1F90 | Read the outage bit into V. BVS bypasses both flash and spark. |
| 84:B118 | 023118 | 8/8 | EOR #$40 | Toggle the half bit while leaving BG2 enabled. |
| 84:B64D | 02364D | 8/8 | JSR $B657 | Attempt four ID $19 projectiles separately from the held plane. |
| 84:AF26 | 022F26 | 8/8 | JSL $849B43 | Run the regular weapon check after the action. |
| 84:AF41 | 022F41 | 8/8 | DEC $38 | Decrement even on the damage update. |
