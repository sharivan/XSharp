# X1 B353 · Jedi defeat to Wolf formation

**The compiled stage 12 control signals victory after Jedi Sigma.** At d603 the
sandbox has armed a refill and the campaign has recorded the supplied level as
complete. The living player has received a victory request in all three host
modes. At that relative time the separate native formation control is still
assembling the next body in the same actor slot.

For [R206](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353),
reserve the manager's completion event for the terminal encounter. Keep the
first defeat, conversion, refill and final-form decision on separate clocks.
The ROM's surviving-player trace ends at d61 at a cartridge-service boundary.
The subsequent native timings below use a different, explicit test condition.

## The compiled signal

Use a strict X1 player, stage 12, original object slots and an empty pose fixture.
Call `Die()` at d0 on the active Jedi instance with HP already set to zero.
Run `HandleScreenEffects` on each following tick and call the boss's `OnThink`
only when sprites are unfrozen. All 31 small-effect slots stay occupied to
isolate the event. Use a fresh player and boss pair for each condition.
The sandbox and campaign use a synthetic level definition whose package is
never opened. The direct control has no manager.

| Tick after defeat | Frozen | Exploding | Counter after tick | Defeat events |
|---:|---|---|---:|---:|
| 0…60 | Yes | No | 0 | 0 |
| 61 | No | Yes | 1 | 0 |
| 374 | No | Yes | 314 | 0 |
| 504 | No | Yes | 444 | 0 |
| 602 | No | Yes | 542 | 0 |
| 603…604 | No | No | 543 | 1 |

| Handler | Player HP 16 at d603 | Player HP 0 at d603 | Manager change at either HP |
|---|---|---|---|
| Direct | Request | None | No manager |
| LevelTestGameManager | Request | None | `RefillAfterVictory` becomes true |
| CampaignGameManager | Request | None | `CompletedStages` gains `stage-12` |

[JediSigma.OnDying](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L625) selects DYING. The
[generic threshold](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L610) is 542 because `UseX1DefeatSequence`
is false even with strict player physics. [OnThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L398)
tests before incrementing. [FinishExplosion](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L590) publishes
the event wired by [AddJediSigma](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L6437).
[The manager](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Games/GameManager.cs#L394) records completion before
[the player checks HP](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/PlayerX1Victory.cs#L134). The owner
remains the same Jedi entity with no pending removal in all 3,630 samples.
These are callback and in-memory manager observations. Player updates, physical
damage delivery, real package scripts and actual scene departure are outside the test.

## From the first guard to the shared defeat handler

Use the [guard clock](b353-jedi-guard.md), with u1 at t1286. In six forks, request
[$04](../native-code/x1/x1-pool-f6a5-04.md) at `81:A10A` / `00A10A` with X at
(128,176) or (208,176). The command input itself is supplied. Clear the previous
synthetic shots' player ownership first. The first sweep leaves slot $1228 at
+$01=2 and +$30=2. The first eligible centers are (153,173) and (183,173).

| Allocation u | First eligible u | Receiver calls | Weapon +$01 / +$30 after contact | Sigma phase / raw HP |
|---:|---:|---:|---|---|
| 128 | 129 | 2 | `04/01` | `0A/20` |
| 129 | 130 | 1 | `06/00` | `0C/80` |
| 130 | 131 | 1 | `06/00` | `0C/80` |

Use the last left-origin case below. **d0 is the lethal contact at u131.**
It writes phase $0C, zeros +$02,+$03,+$3D and increments $0BD8 and $1F0C.
The shot resumes at x157 on d1 before the boss raises $1F13 and $1F15. Both
weapon and regular scans use restricted mode on d2…61. The projectile stays
at x157. The live-player case ($0BCF=$10) stops before `84:9FBF` / `021FBF`
on d61. At that point both restrictions have already cleared.

## Independent formation control

Fork the pre-d61 state, set $0BCF=$80 and reserve the remaining free small
record with an inert $0100 header. The low-seven-bit HP test now takes the
documented [zero-HP setup](../native-code/x1/x1-shared-84a76d.md). No value
is supplied for the cartridge service. The shot reaches x161 on d62 and the
slot and player count clear on d95. This branch measures actor scheduling with
the player stationary. It does not establish a simultaneous-death outcome.

At d374 ($03=$14), the parent advances $1F08 from 1 to 2. The inherited task
word at $0040 already read $0101. The observed writes prove a new request
despite the same final status. $0040 receives $10, $0042…43 receive $A7,$B0,
then $0040…41 receive $01,$01. At d377 supply the worker acknowledgement
by clearing $0040…41 and release three reserved headers. Keep both existing
$2A records. The first $43 occupies $1928, with the two $6B hands at $0EA8
and $0EE8. All three reach step 2 before the scan ends. The parent moves to
(128,62), with +$3D=$80 preventing another allocation attempt.

The fields below give the parent's +$01/+02/+03, $7F:E000/E001, +$3D, +$33,
+$27 and the three $43 steps in $1928, $1968 and $1988. Offsets, latch, HP
and effect steps are hexadecimal. The clocks and counters are decimal.

| d | u | Parent | Shared counters | Latch | Hold | HP | Effects |
|---:|---:|---|---|---|---:|---|---|
| 61 | 192 | `0C/00/04` | 120/31 | `00` | 0 | `80` | `00/00/00` |
| 181 | 312 | `0C/00/06` | 2/31 | `00` | 0 | `80` | `00/00/00` |
| 191 | 322 | `0C/00/10` | 2/31 | `00` | 0 | `80` | `00/00/00` |
| 253 | 384 | `0C/00/12` | 90/31 | `00` | 0 | `80` | `00/00/00` |
| 343 | 474 | `0C/00/12` | 0/31 | `00` | 0 | `80` | `00/00/00` |
| 344 | 475 | `0C/00/12` | 0/30 | `00` | 0 | `80` | `00/00/00` |
| 373 | 504 | `0C/00/12` | 0/1 | `00` | 0 | `80` | `00/00/00` |
| 374 | 505 | `0C/00/14` | 40/31 | `01` | 0 | `80` | `00/00/00` |
| 377 | 508 | `0C/00/14` | 37/31 | `80` | 0 | `80` | `02/00/00` |
| 414 | 545 | `0C/00/14` | 2/30 | `80` | 0 | `80` | `02/00/00` |
| 474 | 605 | `0C/00/16` | 30/0 | `80` | 0 | `80` | `02/00/00` |
| 503 | 634 | `0C/00/16` | 1/0 | `80` | 0 | `80` | `02/00/00` |
| 504 | 635 | `0E/00/00` | 0/0 | `80` | 0 | `80` | `02/00/00` |
| 505 | 636 | `0E/02/00` | 0/0 | `80` | 0 | `80` | `04/00/00` |
| 603 | 734 | `0E/02/00` | 0/0 | `80` | 0 | `80` | `04/00/00` |
| 662 | 793 | `0E/04/00` | 0/0 | `80` | 0 | `00` | `0A/08/00` |
| 903 | 1034 | `0E/06/00` | 0/0 | `80` | 0 | `00` | `0A/0E/06` |
| 956 | 1087 | `0E/08/00` | 0/0 | `80` | 0 | `00` | `0A/0E/0C` |
| 957 | 1088 | `0E/08/00` | 0/0 | `80` | 0 | `81` | `0A/0E/0C` |
| 1019 | 1150 | `0E/0A/00` | 0/0 | `80` | 30 | `A0` | `0A/0E/0C` |
| 1049 | 1180 | `10/00/00` | 0/0 | `80` | 16 | `A0` | `0A/0E/0C` |
| 1062 | 1193 | `10/00/00` | 0/0 | `80` | 3 | `20` | `0A/0E/0C` |
| 1065 | 1196 | `10/04/00` | 0/0 | `40` | 30 | `20` | `0A/0E/0C` |

* Step $12 sees zero only on entry. Reaching zero on u474 leaves 31 changes
  pending until u475. Step $14 instead acts as soon as its 40-count timer
  reaches zero, then repeats every two visits. The last 30 visits end on u635.
* At u635 [the stage gate](../native-code/x1/x1-boss-victory.md) writes
  $1F10=4 and leaves $1F23=0. Independent one-visit forks with player HP
  $00,$10,$80,$90 all skip the ordinary exit and the early release helper.
  The later helper call occurs on u1180 after the refill.
* The [previous local clock](../../../tools/parity/test_x1_sigma_handoff.py)
  begins at its own t0 with +$03=$12 and one change left. That boundary maps
  to u505 here. The three participating $43 records are nonadjacent. The same
  32 odd-tick increments run from u1088…1150 because $0B9C is the low byte of
  1285+u. Adding one to that byte in a two-visit fork delays the first point
  until u1089. The 30-visit hold starts when the final point is added.

## Hand activity changes the first decision

The [parent](../native-code/x1/x1-actor-65.md) enables the [hands](../native-code/x1/x1-actor-6b.md)
on u1180. Both consume the shared generator that same scan, from $28B3
through $7A2D to $6E9B. On u1193 the right hand advances $A2DD to $E8C5.
The left hand reaches $BA7F, selecting action eight on low byte $7F. Only
the right hand continues the idle draws on u1194 and u1195.

To isolate order, fork immediately before u1193, hold $1F43 at zero for zero,
one or two visits and restore it before the next scan. No RNG value is injected.
The following words are the inputs to successive parent draws during u1196.

| Visits suppressed | Left action 8 starts | Parent input words | Action | $1F40…41 | +$33 |
|---:|---:|---|---|---|---:|
| 0 | 1193 | `8F3D → ADEA → 09F3` | `04` | `0000` | 30 |
| 1 | 1194 | `2FAE → 8F3D` | `02` | `0001` | 0 |
| 2 | 1195 | `BA7F → 2FAE → 8F3D` | `06` | `0000` | 60 |

The unchanged route takes action four and loads 30 into both +$33 and $1F42.
The [second $43](../native-code/x1/x1-pool-f3cf-43.md) consumes one update
in that same sweep. The scan ends at +$33=30 and $1F42=29. The other cases
choose the right-hand command or the long volley. The generator trajectory
depends on the earlier effect capacity and the admitted passes.

## Tables and executed instructions

The two bank-local directories start at `88:C3B7` / `0443B7` for +$01 and
`84:A672` / `022672` for +$03. Each field is an even byte offset into a little-endian
word table. All listed targets execute with byte accumulator and indexes.

| Field and value | Pointer bus / offset | Entry bus / offset |
|---|---|---|
| +`01` = `0A` | `88:C3C1` / `0443C1` | `88:C6C0` / `0446C0` |
| +`01` = `0C` | `88:C3C3` / `0443C3` | `88:CA36` / `044A36` |
| +`01` = `0E` | `88:C3C5` / `0443C5` | `88:CAD1` / `044AD1` |
| +`01` = `10` | `88:C3C7` / `0443C7` | `88:CBC6` / `044BC6` |
| +`03` = `00` | `84:A672` / `022672` | `84:A68C` / `02268C` |
| +`03` = `02` | `84:A674` / `022674` | `84:A6CB` / `0226CB` |
| +`03` = `04` | `84:A676` / `022676` | `84:A789` / `022789` |
| +`03` = `10` | `84:A682` / `022682` | `84:A829` / `022829` |
| +`03` = `12` | `84:A684` / `022684` | `84:A917` / `022917` |
| +`03` = `14` | `84:A686` / `022686` | `84:A95D` / `02295D` |
| +`03` = `16` | `84:A688` / `022688` | `84:A9E5` / `0229E5` |

Addresses give SNES bus and headerless offset. DB is $86 in the actor fixture.
Widths give accumulator and index bits at the instruction.

| Bus / offset | A / X,Y | Decoded instruction | Meaning here |
|---|---|---|---|
| `81:A110` / `00A110` | 8/16 | `INC $0000,X` | D=$0BA8. Allocate the first free player shot at X. |
| `81:A117` / `00A117` | 8/16 | `STA $000A,X` | Store ID $04 at X+$0A. |
| `80:D233` / `005233` | 8/8 | `LDX $1F13` | Test the mode byte before updating shots. |
| `80:D41C` / `00541C` | 8/8 | `BPL $80:D423` | Restricted scan. N clear for a positive header, so skip motion. |
| `88:C6F5` / `0446F5` | 8/8 | `STA $01` | D=$0E68. Select phase $0C on a lethal result. |
| `88:C6FB` / `0446FB` | 8/8 | `INC $0BD8` | Increment the player hold. $1F0C follows. |
| `88:CA36` / `044A36` | 8/8 | `JSL $84A66D` | Run the shared defeat handler once per admitted scan. |
| `84:A696` / `022696` | 8/8 | `STA $7FE000` | Load $7F:E000 with 60. |
| `84:A69A` / `02269A` | 8/8 | `INC $1F13` | Raise the weapon restriction. The regular gate follows at $84:A6A0. |
| `84:A6D4` / `0226D4` | 8/8 | `BEQ $84:A6D9` | Z set after decrement advances in the same visit. |
| `84:A756` / `022756` | 8/8 | `BEQ $84:A76D` | Z set for zero low player HP goes directly to effect setup. |
| `84:A91B` / `02291B` | 8/8 | `BEQ $84:A925` | Here zero must already be present on entry. |
| `84:A956` / `022956` | 8/8 | `INC $03` | First of two increments to +$03=$14. |
| `88:CA4C` / `044A4C` | 8/8 | `BCS $88:CA52` | Carry set for steps $14 and above permits the setup test. |
| `88:CA58` / `044A58` | 8/8 | `INC $3D` | Set +$3D to one before issuing the task. |
| `80:B09C` / `00309C` | 16/8 | `STX $0040` | D=0. Store X=$10 before registering A=$B0A7. |
| `88:CA84` / `044A84` | 16/8 | `JSL $8282D3` | Ask for the first small $43 effect. |
| `88:CA97` / `044A97` | 8/16 | `STA $3D` | Set the negative latch before requesting the hands. |
| `88:CAA8` / `044AA8` | 16/16 | `JSL $828321` | Ask for a regular $6B. Return with byte A and word X. |
| `84:A966` / `022966` | 8/8 | `BEQ $84:A96B` | Unlike the preceding step, zero after decrement changes the strip now. |
| `84:AA0B` / `022A0B` | 8/8 | `BCS $84:AA3E` | Stage $0C sets carry against $09, skipping the ordinary clear request. |
| `84:AA43` / `022A43` | 8/8 | `BEQ $84:AA49` | Stage equality skips the early player release. |
| `84:AA5D` / `022A5D` | 8/8 | `STA $1F10` | Store 4 in $1F10. |
| `88:CA3A` / `044A3A` | 8/8 | `BPL $88:CA48` | N set on the terminal $80 return skips all remaining setup attempts. |
| `88:CB68` / `044B68` | 8/8 | `BCC $88:CB83` | Carry clear skips the increment on even $0B9C ticks. |
| `88:CBAE` / `044BAE` | 8/8 | `INC $1F43` | Allow idle hands to choose independent actions. |
| `88:CBBB` / `044BBB` | 8/8 | `JSL $849FFE` | Release the player after the final refill and delay. |
| `88:E5E3` / `0465E3` | 8/8 | `JSL $849086` | D is an idle $6B hand. Advance the shared generator. |
| `88:E5ED` / `0465ED` | 8/8 | `BNE $88:E5F5` | After testing $3A, equality to $7F also starts action eight. |
| `88:CC4A` / `044C4A` | 8/8 | `BCC $88:CC5D` | Parent first draw bit 0 clear selects the projectile path. |
| `88:CC6A` / `044C6A` | 8/8 | `BCC $88:CC7C` | Third draw bit 7 clear selects the short volley. |
| `88:D0A7` / `0450A7` | 8/16 | `DEC $1F42` | The second $43 consumes one update in the same scan as the parent load. |

## Reproduction and scope

X1 USA 1.0 only. The test uses no assets, demo, save, output media or full
scheduler. The command interface is stubbed. Timings are admitted visits and
exclude external worker time. The compiled .NET 9 Release fixture uses
`ce0f310a6cdcdf87e155493f6df2f85840e8997f` and 31 checked portable PDB documents.
The relevant files are compared with `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`. Player.cs
comparison is limited to physics capture, movement stop and firing cleanup,
excluding the changed X2/X3 door condition. Boss.cs excludes the unrelated X3
palette property. The recorded host lines have SHA-256 `a4f2b030d3d93a2eb557838c74e50ad15c303290a172ebdc9025d0912dfb5feb`.

With `XSHARP_TEST_ROM_X1` set to the private project image and
`XSHARP_TEST_JEDI_BUILD` set to trusted test output with symbols, run

```sh
python -B tools/parity/native_x1_jedi_conversion.py --build "$XSHARP_TEST_JEDI_BUILD" --write
python -B tools/parity/test_x1_jedi_conversion.py -v
```

Omit `--build` for the digest-checked host results. Omit `--write` to check this page.
