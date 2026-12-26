# X1 — Storm Eagle hatchling launch, single retarget and collision exits

In X1 USA 1.0 (SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1) no packaged type 3 event uses $56. Storm Eagle's egg $55 handles floor contact by requesting ordinary actors in a descending loop. At $87:E283 the first unsuccessful allocation stops the loop. Success writes ID $56 at $87:E28E, writes parameter 3, 2, 1 or 0 at $87:E293 and copies integer X and Y, leaving slot fractions intact. No parent pointer is installed by these writes. The child initializes once, moves on its initial diagonal for 15 travel updates, chooses a new direction before movement 16 and retains it thereafter. Player contact takes priority over weapon contact. Only the nonzero weapon result calls $84:A4AB on this path.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hatchling slot at D | +$01 | 1 | Phase byte. Common initialization sets 2. The sixteenth countdown visit sets 4 permanently. | `87:E2B9`, `87:E2C4`, `87:E30E` |
| Hatchling slot at D | +$04 | 3 | X position as a fractional byte and an integer word. Integration adds the signed X velocity. Retarget reads only the word at +$05. | `87:E32F`, `84:A07F` |
| Hatchling slot at D | +$07 | 3 | Y position as a fractional byte and an integer word. The motion service subtracts upward velocity. Retarget reads the word at +$08. | `87:E32F`, `84:A084` |
| Hatchling slot at D | +$0A | 1 | Selector $56 in the common pool, reached from the egg producer. This pool contains fifteen 64-byte records starting at $0E68. | `80:D556`, `80:D558`, `80:D55A` |
| Hatchling slot at D | +$0B | 1 | Child variant 0 through 3 for the known producer. The code trusts the argument and does not clamp it to that domain. | `87:E2CE`, `87:E2D4`, `87:E2D8` |
| Hatchling slot at D | +$0E | 1 | Visibility status. $82:80B4 accepts relative integer X from -32 through 287 and Y from -16 through 239, storing $81 on acceptance and zero on a miss. | `87:E304`, `87:E343`, `87:E347`, `87:E349` |
| Hatchling slot at D | +$11 | 1 | Attribute byte. Bits 4 and 5 are set at initialization. Bit 6 is conditionally set at launch, then explicitly recomputed once at retarget. | `87:E2CA`, `87:E2F2`, `87:E327`, `87:E32D` |
| Hatchling slot at D | +$12 | 1 | Visibility queue offset zero. | `87:E2CC` |
| Hatchling slot at D | +$1A | 2 | Signed horizontal speed in 1/256 pixels per movement call. Launch tests the low byte, retarget tests the high byte. | `87:E2DE`, `87:E2EC`, `87:E31C`, `87:E329` |
| Hatchling slot at D | +$1C | 2 | Signed upward speed with the same units. No local gravity or ongoing homing step follows selection. | `87:E2E3`, `87:E321`, `87:E32F` |
| Hatchling slot at D | +$20 | 2 | Contact descriptor pointer in DBR. Under bank $86 the four bytes at $D461 give zero center offsets, horizontal radius 8 and vertical radius 6. | `87:E2E5`, `87:E2E8` |
| Hatchling slot at D | +$26 | 1 | Contact damage one. | `87:E302`, `87:E337` |
| Hatchling slot at D | +$27 | 1 | Initial health one. The shared weapon branch is taken on the result flags, without another local health test. | `87:E300`, `87:E33D`, `87:E341` |
| Hatchling slot at D | +$33 | 1 | One-shot countdown initialized to $10. Phase 4 does not decrement or reload it. | `87:E2FC`, `87:E308`, `87:E30A` |
| Low WRAM | $0000 | 8 | Four consecutive integer words in the order actor X, actor Y, player X, player Y. | `84:A081`, `84:A086`, `84:A08C`, `84:A092` |
| Low WRAM | $0008 | 6 | Three scratch words. Absolute deltas are sorted into minor and major. The first is multiplied by eight, the second becomes the running odd multiple, and the last stores the increment. | `84:A0A8`, `84:A0BD`, `84:A0E6`, `84:A0EB`, `84:A0FA` |
| ROM data bank $86 | $BB5A | 61 | Indexed span ending at $BB96 inclusive. Only five bytes in each of eight octant groups of stride eight are selected. The resulting directions span 0 through 31. | `84:A103` |
| ROM data bank $86 | $EE37 | 128 | Thirty-two four-byte velocity pairs, horizontal then upward. Variant order 3,2,1,0 selects (-361,361), (-361,-361), (361,-361), (361,361). All 128 bytes match X1JammingerData.Speeds. | `87:E2DB`, `87:E2E0`, `87:E319`, `87:E31E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F99F` | `75 FB` | `80` | `80:FB75` | `80:D55A` | Word at $F8F3 plus twice common ID $56, read in program bank $80. |
| `80:FB76` | `B9 E2 87` | encoded | `87:E2B9` | `80:FB75` | JSL operand in the verified $56 bridge. |
| `87:E2BE` | `C4 E2` | `87` | `87:E2C4` | `87:E2BB` | Phase offset 0 initializes. |
| `87:E2C0` | `08 E3` | `87` | `87:E308` | `87:E2BB` | Phase offset 2 counts down and retargets once. |
| `87:E2C2` | `2F E3` | `87` | `87:E32F` | `87:E2BB` | Phase offset 4 bypasses aiming and continues motion. |
| `87:E2C5` | `7D 82 82` | encoded | `82:827D` | `87:E2C4` | Common phase and resource initialization. |
| `87:E2F7` | `07 8F 84` | encoded | `84:8F07` | `87:E2F6` | Set script selector 9. |
| `87:E305` | `B4 80 82` | encoded | `82:80B4` | `87:E304` | Initial visibility and queue pass. |
| `87:E311` | `7C A0 84` | encoded | `84:A07C` | `87:E310` | Player bearing from the current whole-pixel positions. |
| `87:E330` | `0A 82 82` | encoded | `82:820A` | `87:E32F` | Integrate both signed velocity components. |
| `87:E334` | `EA 8E 84` | encoded | `84:8EEA` | `87:E333` | Advance script after movement. |
| `87:E338` | `03 9B 84` | encoded | `84:9B03` | `87:E337` | Player contact gate. |
| `87:E33E` | `43 9B 84` | encoded | `84:9B43` | `87:E33D` | Player weapon scan after the player gate. |
| `87:E344` | `B4 80 82` | encoded | `82:80B4` | `87:E343` | Refresh visibility on a double miss. |
| `87:E34D` | `AB A4 84` | encoded | `84:A4AB` | `87:E34C` | Shared impact path on a nonzero weapon response. |
| `87:E351` | `98 83 82` | encoded | `82:8398` | `87:E350` | Clear local slot words and return to the bridge. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Common actor dispatch tail. The $80:D500 walker selects a 64-byte slot at D and uses byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the common actor selector.
80:D558   8   8   ASL A             ; Double ID $56 to get the byte offset $AC.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Resolve the word at $80:F99F in the $F8F3 directory.
```

### 80:FB75

The common $56 bridge enters bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:FB75   8   8   JSL $87E2B9       ; Long call into the hatchling dispatch with M8/X8.
80:FB79   8   8   RTS               ; Return to the ordinary actor walker after the child or a tail service returns.
```

### 87:E2B9

Three direct program-bank states. No fallthrough through the following six bytes of word data.

```asm
; Source    M   X   Instruction       Interpretation
87:E2B9   8   8   LDX $01           ; Load the phase as an unscaled byte offset.
87:E2BB   8   8   JMP ($E2BE,X)     ; Offsets 0, 2 and 4 select initialization, countdown and permanent travel.
```

### 87:E2C4

Initialize attributes and map the four egg arguments to four diagonal rows.

```asm
; Source    M   X   Instruction       Interpretation
87:E2C4   8   8   JSL $82827D       ; $82:827D sets +$01 to 2 and initializes the live attributes before local changes.
87:E2C8   8   8   LDA #$30
87:E2CA   8   8   TSB $11           ; Set bits 4 and 5 in the current attribute byte.
87:E2CC   8   8   STZ $12           ; Select visibility queue zero.
87:E2CE   8   8   LDA $0B           ; Read the variant supplied by the egg. The four observed inputs are 3 through 0.
87:E2D0   8   8   ASL A
87:E2D1   8   8   ASL A
87:E2D2   8   8   ASL A
87:E2D3   8   8   CLC
87:E2D4   8   8   ADC #$04          ; Add 4 to eight times the variant. The direction indices in spawn order are 28, 20, 12 and 4.
87:E2D6   8   8   ASL A
87:E2D7   8   8   ASL A
87:E2D8   8   8   TAX               ; Two further shifts produce byte offsets 112, 80, 48 and 16 for four-byte rows.
```

### 87:E2D9

Read the first velocity pair and body pointer as words.

```asm
; Source    M   X   Instruction       Interpretation
87:E2D9   8   8   REP #$20
87:E2DB  16   8   LDA $EE37,X       ; The first signed word at DBR:$EE37 + X is horizontal velocity.
87:E2DE  16   8   STA $1A           ; Store the signed horizontal component in 1/256 pixel units.
87:E2E0  16   8   LDA $EE39,X       ; The second word is positive upward.
87:E2E3  16   8   STA $1C           ; Store the signed upward component.
87:E2E5  16   8   LDA #$D461
87:E2E8  16   8   STA $20           ; Install the $D461 descriptor, centered with radii 8 and 6 under DBR $86.
```

### 87:E2EA

Set the initial direction bit, script, timer and contact properties, then queue without integrating.

```asm
; Source    M   X   Instruction       Interpretation
87:E2EA  16   8   SEP #$20          ; Return to byte reads.
87:E2EC   8   8   LDA $1A           ; The launch test reads the low byte of horizontal velocity. For the four diagonals +361 has low byte $69 and -361 has $97.
87:E2EE   8   8   BMI $87:E2F4      ; A negative low byte skips the set operation. This branch does not actively clear an inherited bit 6.
87:E2F0   8   8   LDA #$40
87:E2F2   8   8   TSB $11           ; Set bit 6 for the positive diagonals.
87:E2F4   8   8   LDA #$09
87:E2F6   8   8   JSL $848F07       ; Select animation state 9.
87:E2FA   8   8   LDA #$10
87:E2FC   8   8   STA $33           ; Seed the single-use countdown with 16.
87:E2FE   8   8   LDA #$01
87:E300   8   8   STA $27           ; Set one health point.
87:E302   8   8   STA $26           ; Set contact damage to one.
87:E304   8   8   JML $8280B4       ; Refresh visibility and return to the bridge. Position integration begins only in phase 2.
```

### 87:E308

Phase 2 uses the final countdown visit to retarget before moving.

```asm
; Source    M   X   Instruction       Interpretation
87:E308   8   8   DEC $33           ; Predecrement the byte. The first fifteen visits still have a nonzero remainder.
87:E30A   8   8   BNE $87:E32F      ; Go straight to the common motion path until the countdown reaches zero.
87:E30C   8   8   LDA #$04
87:E30E   8   8   STA $01           ; Commit phase 4 so later calls bypass the countdown and aiming.
87:E310   8   8   JSL $84A07C       ; Quantize the direction from current integer child position to player position. The helper saves and restores P.
87:E314   8   8   ASL A
87:E315   8   8   ASL A
87:E316   8   8   TAX               ; Multiply the result by four to select a velocity pair at an offset from 0 to 124.
```

### 87:E317

Replace both speed words before this same update integrates position.

```asm
; Source    M   X   Instruction       Interpretation
87:E317   8   8   REP #$20
87:E319  16   8   LDA $EE37,X       ; Use the same velocity table as launch.
87:E31C  16   8   STA $1A           ; Install the newly aimed horizontal word.
87:E31E  16   8   LDA $EE39,X
87:E321  16   8   STA $1C           ; Install the upward word.
```

### 87:E323

Retarget uses the actual sign byte and clears the old facing first.

```asm
; Source    M   X   Instruction       Interpretation
87:E323  16   8   SEP #$20
87:E325   8   8   LDA #$40
87:E327   8   8   TRB $11           ; Clear bit 6 regardless of the previous direction.
87:E329   8   8   LDX $1B           ; Test the high byte of the newly stored signed horizontal velocity.
87:E32B   8   8   BMI $87:E32F      ; A negative velocity leaves the bit clear.
87:E32D   8   8   TSB $11           ; Set the bit for nonnegative horizontal speed, including an exactly vertical aim.
```

### 87:E32F

Phase 4 and both phase-2 paths share this movement and interaction order.

```asm
; Source    M   X   Instruction       Interpretation
87:E32F   8   8   JSL $82820A       ; $82:820A adds horizontal velocity to X and subtracts upward velocity from Y while preserving fractions.
87:E333   8   8   JSL $848EEA       ; Advance script after integration.
87:E337   8   8   JSL $849B03       ; Run player contact before player weapons. The helper consults the previous +$0E.
87:E33B   8   8   BNE $87:E350      ; A nonzero contact result goes directly to cleanup, skipping the weapon and effect calls.
87:E33D   8   8   JSL $849B43       ; Only a zero player result reaches the weapon scan.
87:E341   8   8   BNE $87:E34C      ; Any nonzero weapon result enters the separate effect path without a local health comparison.
87:E343   8   8   JSL $8280B4       ; Only a double miss refreshes the visibility field and queues the actor.
87:E347   8   8   LDA $0E           ; Read the refreshed visibility byte.
87:E349   8   8   BEQ $87:E350      ; Zero selects cleanup. Otherwise retain the actor.
87:E34B   8   8   RTL               ; Return to $80:FB79.
```

### 87:E34C

The weapon path requests the shared effect before joining the two direct cleanup branches.

```asm
; Source    M   X   Instruction       Interpretation
87:E34C   8   8   JSL $84A4AB       ; Request the shared impact service at the current actor coordinates.
87:E350   8   8   JML $828398       ; Tail jump to $82:8398. This clears words +$00, +$02 and +$0E, bypassing the marker-release prelude at $82:8387.
```

### 84:A07C

The retarget service snapshots both integer positions before changing D.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Save the status packet, including the hatchling caller's M8/X8.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Source X at absolute $0000.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Source Y at $0002.
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Copy player X into $0004.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006         ; Copy player Y into $0006.
84:A095  16   8   BRA $84:A09A      ; Enter the shared direction calculation with A16, skipping the alternative entry at $84:A097.
```

### 84:A09A

Use D = 0 for scratch. X accumulates octant flags and then a local step number.

```asm
; Source    M   X   Instruction       Interpretation
84:A09A  16   8   SEP #$10          ; Use byte indexes.
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Redirect D to zero with the source actor page saved.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00
84:A0A8  16   8   STA $08           ; Store player X minus actor X as a 16-bit difference.
84:A0AA  16   8   BPL $84:A0B8      ; A nonnegative X difference needs no reflection.
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08           ; Store wrapped X magnitude.
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; Add index bit 5 for leftward targets.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06
84:A0BD  16   8   STA $0A           ; Store actor Y minus player Y so positive is upward.
84:A0BF  16   8   BPL $84:A0CD      ; A nonnegative result needs no vertical reflection.
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A           ; Store wrapped Y magnitude.
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; Add index bit 4 for a target below the actor.
84:A0CC  16   8   TAX
```

### 84:A0CD

Sort axes and compare odd multiples of the major magnitude with eight times the minor, in wrapping word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Vertical magnitude at least horizontal keeps the original order. Equal magnitudes also take this branch.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A           ; Horizontal is larger. Store it as the major axis.
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08           ; The previous vertical magnitude becomes minor.
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Mark the swap with index bit 3.
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Scale the minor magnitude by eight modulo 65536.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; The step is twice the major magnitude modulo 65536.
84:A0ED  16   8   LDY #$04          ; At most four increments can be added to the octant base.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Stop on unsigned greater than or equal, including exactly coincident coordinates.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A           ; Add twice the original major magnitude to the running word.
84:A0FC  16   8   INX               ; Move one position further into this octant.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; Retry while there is another comparison.
```

### 84:A100

Finish the direction lookup.

```asm
; Source    M   X   Instruction       Interpretation
84:A100  16   8   PLD               ; Restore the hatchling direct page.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Read one byte from $86:BB5A plus index. Reachable offsets are 8k through 8k+4 for k from 0 through 7.
84:A106   8   8   PLP               ; Restore caller status without losing the returned direction byte.
```

### 84:A107

Return to the retarget caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; Resume in byte mode for the two shifts at $87:E314.
```

## Sources

- `docs/bosses/encounters/X1-StormEagle.md`
- `docs/bosses/review/X1-StormEagle.md`
- `XSharp.Bosses.X1/EagleShot.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharpShared/Engine/Enemies/X1/X1JammingerData.g.cs`
- `docs/parity/native-code/x1/x1-dash-command.md`

## Open questions

- Static review does not prove the number of free slots, the first scheduled update after allocation or scene timing. Under the ordinary ascending common-actor scan a later slot can be visited sooner than a previously scanned slot.
- The managed EagleShot.OnThink requests an impact explosion for either contact or zero health. The ROM jumps directly from a nonzero player result to slot cleanup and calls $84:A4AB only on the weapon branch. Effects inside shared player-hit processing were not traced, so visible impact parity is unresolved.
- The ROM refreshes the visibility byte using the integer origin and the padded $82:80B4 rectangle. EagleShot uses hitbox overlap against Camera.BoundingBox and an additional live-player and boss gate. No equivalent boss check appears in this child routine. The broader original scheduler is outside the review.
- Data reads use the ordinary DBR $86 convention supported by $80:801B..801E. The dispatch tables are relative to their program banks. No live bank observation, playsession or rendering comparison was performed.
