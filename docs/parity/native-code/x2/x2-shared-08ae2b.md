# X2 — Interrupt either airborne arm shot with Jump and test the queued wall shot

Entry `$08:AE2B` at file offset `$042E2B` in the unheadered image. X2 USA, player D=$09D8, DBR=$06, M8 X8, binary arithmetic. At action $4E or $50 step 2 the preceding code in x2-service-08beb3 tests +$3B bit 7 at $08:AE25 or $08:AF77. A fresh Jump enters these paired paths at $08:AE2B or $08:AF7D before the held-direction, contact and emission tests. The second entry is $0152 bytes after the first. Neither requires holding toward the wall. On a kick, consume pending stock now, queue a generic shot, clear the active bit and request $10 step zero. The kick reads the queue on its next visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$2C | 1 | Object side latch. Negative selects the fast path, bit 6 supplies the side. | `08:AE2B`, `08:AF7D` |
| Player at D | +$81 | 1 | Vertical probe ordinal 0, 1 or 2. Object contact forces 1. | `08:AE32`, `08:AE34`, `08:AE45`, `08:AF84`, `08:AF86`, `08:AF97` |
| Player at D | +$8A | 1 | Nonzero immunity permits a kick even on either spike material. | `08:AE5E`, `08:AE6D`, `08:AFB0`, `08:AFBF` |
| Player at D | +$26 | 1 | Nominal two damage on a vulnerable nonlethal contact. | `08:AE64`, `08:AFB6` |
| Player at D | +$3C | 1 | Nonzero authorizes the ordinary jump before the special material check. | `08:AE77`, `08:AFC9` |
| Player at D | +$4F | 1 | Saved side at kick entry. $08:BA47 applies XOR $40 to the returned Y. | `08:AE3C`, `08:AE5B`, `08:AF8E`, `08:AFAD` |
| Player at D | +$7E | 1 | Active arm bit cleared on each early exit via $08:B0A7. | `08:AE39`, `08:AE58`, `08:AE6A`, `08:AE71`, `08:AE7B`, `08:AE86`, `08:AF8B`, `08:AFAA`, `08:AFBC`, `08:AFC3`, `08:AFCD`, `08:AFD8` |
| Player at D | +$59 | 1 | Generic shot request set on pending stock conversion. Consumed by the next action. | `08:AE36`, `08:AE55`, `08:AF88`, `08:AFA7` |
| Player at D | +$A9 | 1 | Request auxiliary byte passed to the reserved weapon at +$18. | `08:AE36`, `08:AE55`, `08:AF88`, `08:AFA7` |
| Player at D | +$A5 | 1 | Spent bits $02 and $08 guard the two conversions respectively. | `08:AE36`, `08:AE55`, `08:AF88`, `08:AFA7` |
| Player at D | +$8E | 1 | First remaining stock, cleared before admission when queued. | `08:AE36`, `08:AE55` |
| Player at D | +$8F | 1 | Second remaining stock, cleared before the palette reset. | `08:AF88`, `08:AFA7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:AE37` | `34 B0` | `08` | `08:B034` | `08:AE36` | Queue $08 and clear auxiliary if pending. Preserve Y through this check. |
| `08:AE3A` | `A7 B0` | `08` | `08:B0A7` | `08:AE39` | Clear only bit 0 of +$7E. |
| `08:AE3D` | `47 BA` | `08` | `08:BA47` | `08:AE3C` | Request wall kick $10 with +$4F derived from the returned Y. |
| `08:AE40` | `B5 D5 08` | encoded | `08:D5B5` | `08:AE3F` | Test the three head offsets. |
| `08:AE46` | `73 D6 08` | encoded | `08:D673` | `08:AE45` | Positive side first, then negative. Return material in A and side in Y on contact. |
| `08:AE56` | `34 B0` | `08` | `08:B034` | `08:AE55` | Queue $08 and clear auxiliary if pending. Preserve Y through this check. |
| `08:AE59` | `A7 B0` | `08` | `08:B0A7` | `08:AE58` | Clear the active bit after the request check. |
| `08:AE5C` | `47 BA` | `08` | `08:BA47` | `08:AE5B` | Prepare action $10, passing the current Y. |
| `08:AE67` | `E4 DB 08` | encoded | `08:DBE4` | `08:AE66` | Enter the ordinary player damage routine. |
| `08:AE6B` | `A7 B0` | `08` | `08:B0A7` | `08:AE6A` | Clear the active bit and return without converting a stock. |
| `08:AE72` | `A7 B0` | `08` | `08:B0A7` | `08:AE71` | Clear the active bit. |
| `08:AE75` | `8E BA` | `08` | `08:BA8E` | `08:AE74` | Request death $0C with both status bytes set to $80. |
| `08:AE7C` | `A7 B0` | `08` | `08:B0A7` | `08:AE7B` | Clear bit 0 without reserving a weapon. |
| `08:AE7F` | `C8 B9` | `08` | `08:B9C8` | `08:AE7E` | Request ordinary Jump $06. |
| `08:AE82` | `C7 B6` | `08` | `08:B6C7` | `08:AE81` | Test exact material $0E below and then at the center. |
| `08:AE87` | `A7 B0` | `08` | `08:B0A7` | `08:AE86` | Clear bit 0 before the state change. |
| `08:AE8A` | `E0 BA` | `08` | `08:BAE0` | `08:AE89` | Request $48. Its two-visit delay is in x2-service-08b9c8. |
| `08:AF89` | `47 B0` | `08` | `08:B047` | `08:AF88` | Queue $06 and auxiliary $08 if the stock is pending. Palette reset can replace Y with zero. |
| `08:AF8C` | `A7 B0` | `08` | `08:B0A7` | `08:AF8B` | Clear only bit 0 of +$7E. |
| `08:AF8F` | `47 BA` | `08` | `08:BA47` | `08:AF8E` | Request wall kick $10 with +$4F derived from the returned Y. |
| `08:AF92` | `B5 D5 08` | encoded | `08:D5B5` | `08:AF91` | Test the three head offsets. |
| `08:AF98` | `73 D6 08` | encoded | `08:D673` | `08:AF97` | Positive side first, then negative. Return material in A and side in Y on contact. |
| `08:AFA8` | `47 B0` | `08` | `08:B047` | `08:AFA7` | Queue $06 and auxiliary $08 if the stock is pending. Palette reset can replace Y with zero. |
| `08:AFAB` | `A7 B0` | `08` | `08:B0A7` | `08:AFAA` | Clear the active bit after the request check. |
| `08:AFAE` | `47 BA` | `08` | `08:BA47` | `08:AFAD` | Prepare action $10, passing the current Y. |
| `08:AFB9` | `E4 DB 08` | encoded | `08:DBE4` | `08:AFB8` | Enter the ordinary player damage routine. |
| `08:AFBD` | `A7 B0` | `08` | `08:B0A7` | `08:AFBC` | Clear the active bit and return without converting a stock. |
| `08:AFC4` | `A7 B0` | `08` | `08:B0A7` | `08:AFC3` | Clear the active bit. |
| `08:AFC7` | `8E BA` | `08` | `08:BA8E` | `08:AFC6` | Request death $0C with both status bytes set to $80. |
| `08:AFCE` | `A7 B0` | `08` | `08:B0A7` | `08:AFCD` | Clear bit 0 without reserving a weapon. |
| `08:AFD1` | `C8 B9` | `08` | `08:B9C8` | `08:AFD0` | Request ordinary Jump $06. |
| `08:AFD4` | `C7 B6` | `08` | `08:B6C7` | `08:AFD3` | Test exact material $0E below and then at the center. |
| `08:AFD9` | `A7 B0` | `08` | `08:B0A7` | `08:AFD8` | Clear bit 0 before the state change. |
| `08:AFDC` | `E0 BA` | `08` | `08:BAE0` | `08:AFDB` | Request $48. Its two-visit delay is in x2-service-08b9c8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:AE2B

First stock, latched object side before terrain

```asm
; Source    M   X   Instruction       Interpretation
08:AE2B   8   8   LDA $2C           ; Object contact in bit 7 bypasses the head check.
08:AE2D   8   8   BPL $08:AE3F      ; A nonnegative byte takes the terrain path.
08:AE2F   8   8   AND #$40
08:AE31   8   8   TAY               ; Pass side bit 6 to Y.
08:AE32   8   8   STZ $81           ; Force sample index one in two writes.
08:AE34   8   8   INC $81
08:AE36   8   8   JSR $B034         ; Queue $08 and clear auxiliary if pending. Preserve Y through this check.
08:AE39   8   8   JSR $B0A7         ; Clear only bit 0 of +$7E.
08:AE3C   8   8   JMP $BA47         ; Request wall kick $10 with +$4F derived from the returned Y.
```

### 08:AE3F

First stock, headroom, either wall and hazard dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:AE3F   8   8   JSL $08D5B5       ; Test the three head offsets.
08:AE43   8   8   BCS $08:AE8C      ; Carry set resumes at $08:AE8C before ordinary arm motion.
08:AE45   8   8   JSL $08D673       ; Positive side first, then negative. Return material in A and side in Y on contact.
08:AE49   8   8   BCC $08:AE77      ; No side leads to the Jump allowance and material checks.
08:AE4B   8   8   CMP #$3E
08:AE4D   8   8   BEQ $08:AE5E      ; A=$3E checks immunity before requesting two damage.
08:AE4F   8   8   CMP #$3F
08:AE51   8   8   BEQ $08:AE6D      ; A=$3F tests the same immunity before death.
08:AE53   8   8   BVC $08:AE55      ; Zero displacement. Both V values reach the following call.
08:AE55   8   8   JSR $B034         ; Queue $08 and clear auxiliary if pending. Preserve Y through this check.
08:AE58   8   8   JSR $B0A7         ; Clear the active bit after the request check.
08:AE5B   8   8   JMP $BA47         ; Prepare action $10, passing the current Y.
```

### 08:AE5E

First stock, nonlethal side contact

```asm
; Source    M   X   Instruction       Interpretation
08:AE5E   8   8   LDA $8A           ; Read the immunity counter.
08:AE60   8   8   BNE $08:AE55      ; Nonzero goes back to the kick path.
08:AE62   8   8   LDA #$02
08:AE64   8   8   STA $26           ; Set the nominal damage before body-armor adjustment.
08:AE66   8   8   JSL $08DBE4       ; Enter the ordinary player damage routine.
08:AE6A   8   8   JMP $B0A7         ; Clear the active bit and return without converting a stock.
```

### 08:AE6D

First stock, lethal side contact

```asm
; Source    M   X   Instruction       Interpretation
08:AE6D   8   8   LDA $8A           ; The immunity counter is tested again on this path.
08:AE6F   8   8   BNE $08:AE55      ; Nonzero still permits the kick.
08:AE71   8   8   JSR $B0A7         ; Clear the active bit.
08:AE74   8   8   JMP $BA8E         ; Request death $0C with both status bytes set to $80.
```

### 08:AE77

First stock, ordinary jump allowance after a side miss

```asm
; Source    M   X   Instruction       Interpretation
08:AE77   8   8   LDA $3C           ; Test the remaining Jump allowance.
08:AE79   8   8   BEQ $08:AE81      ; Zero continues to the two material samples.
08:AE7B   8   8   JSR $B0A7         ; Clear bit 0 without reserving a weapon.
08:AE7E   8   8   JMP $B9C8         ; Request ordinary Jump $06.
```

### 08:AE81

First stock, optional delayed takeoff

```asm
; Source    M   X   Instruction       Interpretation
08:AE81   8   8   JSR $B6C7         ; Test exact material $0E below and then at the center.
08:AE84   8   8   BNE $08:AE8C      ; Failure returns to $08:AE8C.
08:AE86   8   8   JSR $B0A7         ; Clear bit 0 before the state change.
08:AE89   8   8   JMP $BAE0         ; Request $48. Its two-visit delay is in x2-service-08b9c8.
```

### 08:AF7D

Second stock, latched object side before terrain

```asm
; Source    M   X   Instruction       Interpretation
08:AF7D   8   8   LDA $2C           ; Object contact in bit 7 bypasses the head check.
08:AF7F   8   8   BPL $08:AF91      ; A nonnegative byte takes the terrain path.
08:AF81   8   8   AND #$40
08:AF83   8   8   TAY               ; Pass side bit 6 to Y.
08:AF84   8   8   STZ $81           ; Force sample index one in two writes.
08:AF86   8   8   INC $81
08:AF88   8   8   JSR $B047         ; Queue $06 and auxiliary $08 if the stock is pending. Palette reset can replace Y with zero.
08:AF8B   8   8   JSR $B0A7         ; Clear only bit 0 of +$7E.
08:AF8E   8   8   JMP $BA47         ; Request wall kick $10 with +$4F derived from the returned Y.
```

### 08:AF91

Second stock, headroom, either wall and hazard dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:AF91   8   8   JSL $08D5B5       ; Test the three head offsets.
08:AF95   8   8   BCS $08:AFDE      ; Carry set resumes at $08:AFDE before ordinary arm motion.
08:AF97   8   8   JSL $08D673       ; Positive side first, then negative. Return material in A and side in Y on contact.
08:AF9B   8   8   BCC $08:AFC9      ; No side leads to the Jump allowance and material checks.
08:AF9D   8   8   CMP #$3E
08:AF9F   8   8   BEQ $08:AFB0      ; A=$3E checks immunity before requesting two damage.
08:AFA1   8   8   CMP #$3F
08:AFA3   8   8   BEQ $08:AFBF      ; A=$3F tests the same immunity before death.
08:AFA5   8   8   BVC $08:AFA7      ; Zero displacement. Both V values reach the following call.
08:AFA7   8   8   JSR $B047         ; Queue $06 and auxiliary $08 if the stock is pending. Palette reset can replace Y with zero.
08:AFAA   8   8   JSR $B0A7         ; Clear the active bit after the request check.
08:AFAD   8   8   JMP $BA47         ; Prepare action $10, passing the current Y.
```

### 08:AFB0

Second stock, nonlethal side contact

```asm
; Source    M   X   Instruction       Interpretation
08:AFB0   8   8   LDA $8A           ; Read the immunity counter.
08:AFB2   8   8   BNE $08:AFA7      ; Nonzero goes back to the kick path.
08:AFB4   8   8   LDA #$02
08:AFB6   8   8   STA $26           ; Set the nominal damage before body-armor adjustment.
08:AFB8   8   8   JSL $08DBE4       ; Enter the ordinary player damage routine.
08:AFBC   8   8   JMP $B0A7         ; Clear the active bit and return without converting a stock.
```

### 08:AFBF

Second stock, lethal side contact

```asm
; Source    M   X   Instruction       Interpretation
08:AFBF   8   8   LDA $8A           ; The immunity counter is tested again on this path.
08:AFC1   8   8   BNE $08:AFA7      ; Nonzero still permits the kick.
08:AFC3   8   8   JSR $B0A7         ; Clear the active bit.
08:AFC6   8   8   JMP $BA8E         ; Request death $0C with both status bytes set to $80.
```

### 08:AFC9

Second stock, ordinary jump allowance after a side miss

```asm
; Source    M   X   Instruction       Interpretation
08:AFC9   8   8   LDA $3C           ; Test the remaining Jump allowance.
08:AFCB   8   8   BEQ $08:AFD3      ; Zero continues to the two material samples.
08:AFCD   8   8   JSR $B0A7         ; Clear bit 0 without reserving a weapon.
08:AFD0   8   8   JMP $B9C8         ; Request ordinary Jump $06.
```

### 08:AFD3

Second stock, optional delayed takeoff

```asm
; Source    M   X   Instruction       Interpretation
08:AFD3   8   8   JSR $B6C7         ; Test exact material $0E below and then at the center.
08:AFD6   8   8   BNE $08:AFDE      ; Failure returns to $08:AFDE.
08:AFD8   8   8   JSR $B0A7         ; Clear bit 0 before the state change.
08:AFDB   8   8   JMP $BAE0         ; Request $48. Its two-visit delay is in x2-service-08b9c8.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-service-08beb3.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-service-08d651.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-08b79a.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-shared-08d509.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/PlayerX2ArmBuster.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/Weapons/X2StoredBuster.cs`
- `XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs`
- `XSharp.Tests/PlayerWallArmFiringTests.cs`
- `tools/parity/test_x2_bank08_spikes.py`
- `tools/parity/test_x2_bank08_player.py`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank08_arm_shaft.py`
- `tools/parity/native_arm_kick.py`
- `tools/parity/test_native_arm_kick.py`
- `tools/parity/native_arm_shaft.py`
- `tools/parity/test_native_arm_shaft.py`
- `tools/parity/test_x2_bank08_stored_air.py`

## Open questions

- The latched object path takes side bit 6 from +$2C and forces sample index one. Otherwise $08:D5B5 checks above the player. A blocked head resumes the regular air action. Material $3C overhead with $1FD0 bit 0 set is one exception. $08:D673 tries the positive side first. With descriptor $06:A153 the samples are at X±14 and Y+8, Y−1, Y−18. Clear carry on both sides reaches the +$3C and material $0E tests. Check the result of $08:B6C7, which compares raw cell values at Y+16 then Y. The producer of the +$3C allowance and the full set of stages for $0E remain open.
- Both overflow results at $08:AE53 and $08:AFA5 execute the following JSR. The displacement is zero. The first low sample of $3C sets V in $08:D6F7. A low $3B or a higher $3C reaches $08:D6F0 and clears V. The test presents a second lethal cell on the opposite side to verify that an accepted positive-side probe ends the search.
- An unspent first level 1 or 2 becomes +$59=$08 and +$A9=0. An unspent second becomes $06 and $08. Kick entry $08:9A99 reaches $08:B79A through $08:9ADA. This supplies pose $36, decimal 54. For weapon selection +$33=0 the requests resolve to type $03 or $1D. Admission can still fail at the shot cap or after checking all nine occupied leading words. Both failures clear the queue. Freeing a slot on the next visit does not recover the stock.
- The saved side can change inside the fallback. $08:BA47 stores Y XOR $40 at +$4F. A left-side probe or object latch $C0 supplies Y=$40. The pending second stock calls $08:B047 → $08:BD51 → $08:C400 → $01:8011. The palette loop reloads Y=0 at $01:8033 before testing its terminator. The caller preserves P and X only. The zero survives into $08:BA47, giving +$4F=$40 for either wall. An empty second stock or spent bit +$A5.3 suppresses the call and preserves the left result. First stock also preserves it. With ordinary speed the kick then prepares VX=−376 for +$4F=$40 or +376 for zero. These are 1/256 pixels per visit.
- On the real static stage 9 foreground, seed the player at Y=1096 and X=1830..1837, or Y=1448 and X=2002..2009. Both closed intervals reach nonlethal material $3E. Their near neighbors X=1829 and 2010 block the head check. The far neighbors 1838 and 2001 miss the side. Starting with HP 16 and +$8A=0 writes a request for two damage and tagged HP $8E or $8F with body armor. The stock remains and +$30 becomes one. With +$8A=1 the attempted kick succeeds without damage. The separate lethal $3F control uses an injected side cell and checks +$27 and +$30 both become $80 without immunity.
- The native-arm-kick comparison uses two active air entries, level 2 and one solid cell at either side. Start at (136,192) facing right, press B on visit 1 and keep it held. The CPU enters $10 on visit 1, reserves on visit 2, sets the impulse on visit 6 and first moves X on visit 7. The .NET 9 player recognizes the wall before visit 1. AdvanceNativeArmFiring tests held direction and SnesArmFiringControl.Step has no corresponding air Jump branch. Both scripts keep running to emission on visit 7 or 8. Four controls without B or without a wall agree.
- The native-arm-shaft comparison answers the level-one question in x2-buster-storage with gameplay input. At stage 12 checkpoint zero, run 40 neutral visits, equip the arm and hold Y for 141 visits. For the first stock add a direction for the final 14 visits and B for the first 13 of those. For the second stock release the first shot at rest for 43 neutral visits, then do the same 14-visit approach without Y. Visit zero releases Y for the first shot or taps Y for the second. Release the direction and hold B from visit 1 to reach the kick. This reproduces the second-stock left-wall reversal. Starting the approach two visits later gives regular shots on visits 7 and 8 at poses 120 and 132.
- Alternatively maintain the direction from visit zero without B. Initial wall contact enters +$2B at visit 4 or 5. On visit 5 or 6 the corresponding $08:AE9A or $08:AFEC fallback queues a shot. The request survives to $08:9BD9 and $08:B6E7 on visit 6 or 7, with pose 48. The first stock still gives type $03. The managed player consumes the stock on the same wall request but already emits there, with type $01 for the first and $1D for the second, poses 120 and 132. Eight of twelve launch results differ. The shorter controls agree after the managed post-motion gun calculation. The comparison records earlier one-visit differences in jump facing and retained VX separately. It does not measure a complete weapon lifecycle or video output.
