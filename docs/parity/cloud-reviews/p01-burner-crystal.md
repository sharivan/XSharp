# P01 · X2 USA · Ordinary Crystal Hunter in the Burner recording

**The shield and the body need different clocks.** The lethal hit at
402 takes 10,334 master clocks at the shield call site. The surviving
body at 419 takes 10,528, including 842 clocks for the positional
request. The [existing planner](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2MainActorWorkPlanner.cs#L35-L41)
returns 810 for the same coordinates with byte indexes. Allow **32
more** when modeling this word-indexed caller.

This continues the [Burner release](p01-burner-recovery.md). It measures
the ordinary projectile, ID `07` in `$10D8`. The [weapon review](../x2-crystal-hunter/README.md)
already documents its fractions and geometry. The [annotated assembly](../native-code/x2/x2-crystal-hunter.md)
covers the branches and tables. Charged Crystal Hunter and the other
two games are outside this control.

## Contact work belongs to the receiver

The weapon pool runs before the enemies. The first three calls below
take the horizontal miss branch. On both hits the common scan calls
`$08:D865` twice, once before and once after the response.
The [receipt](p01-burner-crystal.json) preserves the ordered visits
and clock offsets, including that second test. Each cost includes the
call to `$08:D79A` and return to the following bank-05 instruction.

| Display | Receiver D | Shot X,Y | Master clocks | A low | HP byte after | Weapon routine |
|---:|---|---|---:|---|---|---|
| 401 | `0D18` body | 691, 912 | 4,568 | `00` | `10` | `02` |
| 401 | `0DD8` shield | 691, 912 | 4,568 | `00` | `01` | `02` |
| 402 | `0D18` body | 694, 912 | 4,568 | `00` | `10` | `02` |
| 402 | `0DD8` shield | 694, 912 | 10,334 | `FF` | `80` | `06` |
| 419 | `0D18` body | 725, 908 | 10,528 | `01` | `8F` | `08` |

The receiver enters with DB `06`, byte A and byte indexes. At
`$08:D79A`, `REP #$50` widens indexes and clears V. On contact
`$08:DAAF` stores D in weapon `+38` with A16. At `$08:DB01` A is
a byte again and X still holds `10D8`. The shield's Y `0234` reads
`$06:F5D8` and the body's Y `006D` reads `$06:F411`. Both subtract
one. A zero or negative result sets weapon routine `06`. A survivor
sets `08/00` and increments weapon `+30`. Receiver `+27` gains bit
7 on either accepted branch.

A stripped receiver and one weapon reproduce the five ordered traces
at the recorded coordinates. Moving the shield probe from X 691 to
692 crosses the inclusive edge. Clearing weapon `+0E` still permits
the hit. Setting `+30` to one costs 2,240 and skips it. Clearing
receiver `+0E` returns in 356. A two-HP shield takes 11,358 and
survives. A one-HP body takes 9,504 and dies. The 1,024-clock
difference in either comparison isolates the survival branch at
fixed geometry and player position.

## Account for index width only where it changes

On 419 the call at `$08:DB0D` starts 4,644 clocks after `$05:8C90`.
Execution resumes at `$08:DB11` at 5,486. The CPU issues request
`20` with D `0D18`, DB `06`, M8 and X16. The following short
sequence explains the full 32 clocks. It measures CPU work only.

| Bus | File offset | Operation | X8 | X16 |
|---|---|---|---:|---:|
| `00:851E` | `00051E` | `PHX` saves caller X | 22 | 30 |
| `00:851F` | `00051F` | `PHY` saves caller Y | 22 | 30 |
| `00:8565` | `000565` | `PLY` after `PLP` restores width | 28 | 36 |
| `00:8566` | `000566` | `PLX` before `RTL` | 28 | 36 |

With receiver X 720, byte-index probes at player X 696, 466, 467,
720, 721, 974 and 975 give 810, 828, 810, 810, 828, 828 and 868.
The managed helper matches all seven. The word-index calls each
cost 32 more. The correction belongs at the word-index call or an
explicit width option. A global change would disturb byte-index
paths. No audio or mixing result is inferred.

## Weapon slots and contact timing

Intrinsic clocks exclude refresh, transfer stalls and interrupts.
The interval `$00:CEA8..CEBD` costs 2,462 when empty. A single
occupied slot adds 400 and its handler. The [planner](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2MainActorWorkPlanner.cs#L20-L33)
reproduces every occupied-slot increment when supplied the measured
handler, including the two visits that retire the slot. Across the
106 displays there are 91 entries, 89 live returns, 16 distinct
positive costs and 896,590 handler clocks. The entire interval
totals 1,193,962. Receiver work above belongs to a later scan.

The table gives display and call number relative to the first native
display 189. State is weapon `+01/+02` after the pool. Counts are
player `+35/+AA`. Draw is weapon `+0E`. Contact shows player and
weapon `+2C`. ΔY is the applied integer correction to the player.

| Display | Call | Pool | Handler | State | Counts | Draw | Contact | ΔY |
|---:|---:|---:|---:|---|---|---|---|---:|
| 401 | 213 | 9,862 | 7,000 | `02/00` | 1 / 1 | `81` | `00/00` | 0 |
| 402 | 214 | 5,882 | 3,020 | `02/00` | 1 / 1 | `81` | `00/00` | 0 |
| 403 | 215 | 4,448 | 1,586 | `00/00` | 0 / 0 | `00` | `00/00` | 0 |
| 404 | 216 | 2,462 | 0 | `00/00` | 0 / 0 | `00` | `00/00` | 0 |
| 418 | 230 | 2,462 | 0 | `00/00` | 0 / 0 | `00` | `00/00` | 0 |
| 419 | 231 | 9,902 | 7,040 | `02/00` | 1 / 1 | `81` | `00/00` | 0 |
| 420 | 232 | 8,112 | 5,250 | `08/02` | 1 / 1 | `81` | `00/00` | 0 |
| 421 | 233 | 10,508 | 7,646 | `08/02` | 1 / 1 | `81` | `00/00` | 0 |
| 428 | 240 | 12,836 | 9,974 | `08/02` | 1 / 1 | `81` | `00/00` | 0 |
| 431 | 243 | 13,896 | 11,034 | `08/02` | 1 / 1 | `81` | `00/00` | 0 |
| 437 | 249 | 13,896 | 11,034 | `08/02` | 1 / 1 | `81` | `00/00` | 0 |
| 438 | 250 | 13,702 | 10,840 | `08/08` | 0 / 1 | `81` | `00/00` | 0 |
| 439 | 251 | 16,836 | 13,974 | `08/08` | 0 / 1 | `81` | `C4/81` | -1 |
| 440 | 252 | 18,122 | 15,260 | `08/08` | 0 / 1 | `81` | `C4/81` | 0 |
| 441 | 253 | 16,836 | 13,974 | `08/08` | 0 / 1 | `81` | `C4/81` | 0 |
| 442 | 254 | 16,836 | 13,974 | `08/08` | 0 / 1 | `81` | `C4/81` | 0 |
| 443 | 255 | 18,068 | 15,206 | `08/08` | 0 / 1 | `81` | `C4/81` | 0 |
| 444 | 256 | 13,102 | 10,240 | `08/08` | 0 / 1 | `81` | `00/80` | 0 |
| 446 | 258 | 14,388 | 11,526 | `08/08` | 0 / 1 | `81` | `00/80` | 0 |
| 449 | 261 | 14,388 | 11,526 | `08/08` | 0 / 1 | `81` | `00/80` | 0 |
| 504 | 316 | 13,102 | 10,240 | `08/08` | 0 / 1 | `81` | `00/80` | 0 |
| 505 | 317 | 12,718 | 9,856 | `08/08` | 0 / 1 | `00` | `00/80` | 0 |
| 506 | 318 | 12,786 | 9,924 | `00/00` | 0 / 0 | `00` | `00/00` | 0 |

On 438 formation releases the outgoing count. Overlap alone would
project a two-pixel correction, but the crystal was still forming
at entry. [The host](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp/Engine/Entities/Weapons/X2CrystalHunterWeapon.cs#L92-L106)
requires solidity both before and after the visit. On 439 the real
push changes Y 857 to 856 while retaining fraction 147 and native
VY +147. Contact `C4` persists through 443. At 444 X reaches 743
and clears it. The crystal loses visibility on 505. On 506
`$01:8DD4` still calls the settled substate before `$01:8DE3`
removes the actor and releases the total count. The native slot
retains countdown 39. [The control](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharpShared/Engine/Players/X2/X2CrystalHunterControl.cs#L69-L86)
returns early and retains 40. Both actors are inactive. No visible
effect of that residual difference was established.

## Reproduction and limits

Headerless LoROM offsets are `028C90` and `028EE3` for the body
and shield calls, `04579A` for the common scan, `045AAF` for the
target pointer and `045B0D` for the request. The response bytes are
at `0375D8` and `037411`. Weapon dispatch `$01:8D1C` is at `008D1C`,
the capture substate call `$01:8DD6` at `008DD6` and cleanup
`$01:8DE3` at `008DE3`. The pool interval starts at `004EA8`.

The paired reference contains 24,357 callbacks. Through display
506 the native replay agrees at 318 low-WRAM samples of 8 KiB,
9,284 common callbacks and the transfer requests. Independent
replays from each preceding observation and mapped input match
both call costs and 67,840 bytes over 106 displays. The player and
weapon contribute 192 and 64 bytes at each return. The second
return also covers both 64-byte receiver records.

At `654638a98`, 11 source documents are checked against
portable symbols. The gameplay and shared assemblies use a
`ce0f310a6` base with the same checked host source. The independent
managed control takes the two shot origins, target at attachment,
camera, player geometry and ROM terrain as inputs. It supplies
impact after 402 and capture on 420. All 89 live snapshots agree
on alive, visible, X, Y, VX, native VY, contact, expiry, image,
script and countdown. Passing a group `10` stand-in to the
[arm-specific scan](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2ContactBox.cs#L31-L61) rejects it at
both hits. This diagnostic marks a limit of that timing adapter.
The test does not execute the full host or verify the displayed
image. A managed planner that derives the handler costs from its
own state and reproduces these two receiver decisions remains
to be checked.

Rows store display, player/pool/handler/late clocks, occupancy,
routine, substate, draw, native and managed countdown, outgoing
and total counts, player and weapon contact, input X/Y, corrected
Y, native VY, Y fraction, projected Y correction, solid gate and
cumulative terrain probes. Receiver responses store clocks, A low,
HP byte, routine, substate, mask and target. Lookup rows give
Y, DB, P and A low before `SEC`. Width controls give player X,
then total and four stack costs for each width.

```sh
cd tools/parity
python -B native_x2_burner_crystal.py --verify
python -B -m unittest test_x2_burner_crystal
python -B native_x2_burner_crystal.py --verify --rom
python -B native_x2_burner_crystal.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth captures,
independent low-memory references and a trusted Release build
with portable symbols. Use `--write` with all private arguments to
regenerate. Keep all recordings, images and raw memory private.
