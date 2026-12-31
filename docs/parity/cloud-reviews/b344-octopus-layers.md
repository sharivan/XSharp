# B344 · Launch Octopus, smoke and burst insertion

**The Sigma III first scatter places the burst in front of the body
in this controlled order.** The same layer can reverse them if the
boss enters after an effect. Of 24 possible insertion orders with one
player, body, burst and smoke, 16 place the burst behind Octopus.
These are sensitivity tests. Their count gives no probability for a
real fight. [R197](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r197-launch-octopus-rematch-explosion-priority-b344) still needs the live order at the reported frame.

The [native overlap study](b344-sigma3-defeat.md) found a burst
winning at (164,139) on u373 before water composition. Here the
cartridge contributes every submitted slot from u0 (the lethal
pellet) through u395. The managed control separates the initial
allocation, list ordering and player plane. No GPU pixels, alpha
blending or high BG2 layer are sampled.

## First two pairs on the compiled path

X is present first. An Octopus at slot `$0E68` follows. The fixture
uses the [default player layer](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/IO/SpriteLayers.cs#L46-L51)
for each stage, strict physics, original slots, empty frame geometry,
an empty small pool and no package overrides. It calls
[AdvanceX1Explosions](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L529-L567)
at effect tick 3 (u64, global counter 480). Both new effects run
[CompleteEntitySpawn](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L2168-L2227). The
compiled body has no released queue. Smoke reports `$FF` and the
burst reports `$00`.

**B** denotes the body, **X** a player order marker, **S** smoke
and **E** a burst. Numbers are zero-based small slots, with address
`$1928 + slot × $20`. Lists read from back to front. The native
player marker reserves its position between queue groups without
asserting a player pixel. The fixture uses a live X for that marker.

| Stage | X host layer | Native smoke / burst priority | Host smoke / burst layer | First host order |
| ---: | ---: | ---: | ---: | --- |
| 1 | 1 | 3 / 3 | 0 / 1 | `B S0 X E1` |
| 11 | 0 | 2 / 2 | 0 / 0 | `X B E1 S0` |

The cartridge always gives the boss priority 2. Both new effects
sample bits 4–5 of `$0BB9` **once at creation**. Changing these
bits after u64 leaves slots 0 and 1 unchanged. Slots 2 and 3 take
the new pair at u68. Both directions are checked in both rooms.
In a separate host control the first effects remain alive, X changes
layer, and effect tick 7 creates the next pair.

| Host stage | X after change | First smoke / burst | Second smoke / burst |
| ---: | ---: | ---: | ---: |
| 1 | 0 | 0 / 1 | 0 / 0 |
| 11 | 1 | 0 / 0 | 0 / 1 |

[Small explosions](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs#L55-L70)
follow X at spawn. [Boss smoke](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Effects/X1BossSmoke.cs)
remains on layer 0. This explains the mixed planes in stage 1.
The stage 11 default already puts all four on the same plane.

## Persistent render lists

The native caller starts the regular room sweep at t1 and takes the
fatal pellet at t416. The late branch retains the previous study's
zero-player-HP control from u61. Slot membership comes from the
submitted lists, including the inactive terminal burst at u394.
The managed comparison supplies those memberships to
[the compiled insert and remove methods](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L6490-L6510).
Each member stays in its list until its last submitted visit.
A newly occupied slot creates a fresh ordering participant of the
matching type. This isolates list behavior from host particle
lifetimes, camera clipping and automatic actor admission.

| Stage | u | Native order with X marker | Host with X inserted first |
| ---: | ---: | --- | --- |
| 1 | 64 | `B X E1 S0` | `B S0 X E1` |
| 1 | 87 | `B X E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S0` | `B S10 S8 S6 S4 S2 S0 X E11 E9 E7 E5 E3` |
| 1 | 88 | `B X E12 E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S1 S0` | `B S10 S8 S6 S4 S2 S1 S0 X E12 E11 E9 E7 E5 E3` |
| 1 | 100 | `B X E14 E13 E12 E11 E9 E7 S10 S8 S6 S5 S4 S3 S1 S0` | `B S10 S8 S6 S5 S4 S3 S1 S0 X E14 E13 E12 E11 E9 E7` |
| 1 | 373 | `B X E5 E4 E3 E2 E1 E0` | `B X E5 E4 E3 E2 E1 E0` |
| 1 | 374 | `X E5 E4 E3 E2 E1 E0` | `X E5 E4 E3 E2 E1 E0` |
| 1 | 394 | `X E5` | `X E5` |
| 1 | 395 | `X` | `X` |
| 11 | 64 | `B X E1 S0` | `X B E1 S0` |
| 11 | 87 | `B X E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S0` | `X B E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S0` |
| 11 | 88 | `B X E12 E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S1 S0` | `X B E12 E11 E9 E7 E5 E3 S10 S8 S6 S4 S2 S1 S0` |
| 11 | 100 | `B X E14 E13 E12 E11 E9 E7 S10 S8 S6 S5 S4 S3 S1 S0` | `X B E14 E13 E12 E11 E9 E7 S10 S8 S6 S5 S4 S3 S1 S0` |
| 11 | 373 | `B X E5 E4 E3 E2 E1 E0` | `X B E5 E4 E3 E2 E1 E0` |
| 11 | 374 | `X E5 E4 E3 E2 E1 E0` | `X E5 E4 E3 E2 E1 E0` |
| 11 | 394 | `X E5` | `X E5` |
| 11 | 395 | `X` | `X` |

The first burst in slot 1 leaves the list at u87. Smoke reuses it
at u88. At u100 the burst in slot 7 correctly sorts ahead of the
older bursts in higher slots. In both rooms the burst stays ahead
of the boss on all 310 visits with both submitted. Stage 11 places
the unclassified body ahead of X. Stage 1 puts the smoke behind X
and the bursts on all 220 visits with smoke.

## Independent controls for queue and plane

The host [queue switch](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs#L77-L96)
classifies Chill Penguin as `$04`. Octopus reaches the null case.
[The insertion rule](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Sprite.cs#L146-L184) skips unclassified
peers. [World rendering](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/SnesColorComposition.cs#L211-L225)
iterates the list forward within a plane. Four controls use those
same methods. Each repeats the persistent trace and then starts
24 fresh lists for the permutations of `X B S0 E1`.

| Mode | Body used for ordering | Smoke layer |
| --- | --- | --- |
| N | Octopus | Observed |
| Q | Chill Penguin at the same slot | Observed |
| L | Octopus | X at birth |
| C | Chill Penguin at the same slot | X at birth |

| Stage | Mode | Changed visits / 396 | Burst behind B / 24 | Smoke behind B / 24 | Entire order correct / 24 |
| ---: | --- | ---: | ---: | ---: | ---: |
| 1 | N | 220 | 0 | 12 | 0 |
| 1 | Q | 220 | 0 | 0 | 0 |
| 1 | L | 0 | 0 | 0 | 24 |
| 1 | C | 0 | 0 | 0 | 24 |
| 11 | N | 374 | 16 | 12 | 6 |
| 11 | Q | 0 | 0 | 0 | 24 |
| 11 | L | 374 | 16 | 12 | 6 |
| 11 | C | 0 | 0 | 0 | 24 |

In stage 11 the input `X S0 B E1` yields
`X E1 S0 B`.
The earlier smoke pulls the new burst behind the unclassified body.
The same input with control Q yields
`B X E1 S0`.
These controls isolate two independent effects. Verify the actual
Octopus insertion time, any reinsertions, player layer, existing
effect slots and list indices immediately before drawing. Compare
water composition separately if the live burst already sorts in front.

## Source and reproduction

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
D selects the active body or effect during setup. At display
dispatch the writer uses DBR `$8D` with 16-bit indices. Queue
pointer arrays `$0920`, `$0960` and `$09E0` use 16-bit slot addresses.
Priority bits at `+$11` and the queue byte at `+$12` have separate
roles. This experiment makes no claim for X2 or X3.

| Bus / headerless offset | A / index bits | Instruction | Effect |
| --- | --- | --- | --- |
| `81:C46A` / `00C46A` | 8/8 | `STA $12` | Store selector $04 on the body. |
| `81:C9F0` / `00C9F0` | 8/8 | `BCS $81:C9F6` | C set from the phase comparison hides the body from u374. |
| `81:EFF9` / `00EFF9` | 8/8 | `LDA $0BB9` | Read the live player attribute at smoke initialization. |
| `81:EFFC` / `00EFFC` | 8/8 | `AND #$30` | Keep the priority pair before OR with $04. |
| `81:F008` / `00F008` | 8/8 | `STA $12` | Select queue $FF for smoke. |
| `81:EE90` / `00EE90` | 8/8 | `AND #$30` | Keep the same priority bits for the burst. |
| `81:EE96` / `00EE96` | 8/8 | `STZ $12` | Select queue $00 for the burst. |
| `82:80E1` / `0100E1` | 8/8 | `LDX $12` | Read the submitter's +$12. |
| `82:80E3` / `0100E3` | 8/8 | `BPL $82:80E7` | N clear uses X directly. N set maps $FF to $0A. |
| `80:D598` / `005598` | 8/16 | `JSR $D5F5` | Consume counts $E7–$E9, including smoke and burst. |
| `80:D59E` / `00559E` | 8/16 | `JSR $D6B2` | Visit X after the three fixed armor records. |
| `80:D5A1` / `0055A1` | 8/16 | `JSR $D63B` | Start the later group at $EA, including the boss. |

The .NET 9 Release test build is `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
The control verifies assembly identifiers and 27 source documents
through portable symbols. It compares the relevant source with
`8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b` using the player clock and physics capture
fragments and allowing the later X3 palette property on the base boss.
The SHA-256 of 3364 LF-terminated host rows is
`5201cb9db5d1f41fe88fded8ed5de3fa339902962604e08205e5f8d9463421f8`.

Set `XSHARP_TEST_ROM_X1` to the [private image](../native-code/README.md)
and `XSHARP_TEST_OCTOPUS_BUILD` to the trusted build output directory.

```sh
python -B tools/parity/native_x1_octopus_layers.py --write
python -B tools/parity/test_x1_octopus_layers.py -v
```
