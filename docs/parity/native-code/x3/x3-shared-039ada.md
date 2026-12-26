# X3 — Air punch preserves facing and can keep a live weapon on landing

$03:9ADA (headerless file offset $019ADA). The script setup and allocator are described in x3-pool-f7a8-19. This traces the rest of action $0C through steering, the end marker and both ways out. The owner can enter landing even though the weapon pass still finds its previous active marker. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9ADA` |
| Vehicle | +$0B | 1 | Bit one skips movement while the script continues. | `03:9AFF`, `03:9B03` |
| Vehicle | +$0F | 1 | Bit seven requests fall. Bit six and the intermediate stage bits are consumed by the weapon sweep. | `03:9B24`, `03:9B46` |
| Vehicle | +$1A | 2 | Signed horizontal velocity. Clear both bytes on each enabled dispatch. | `03:9B07`, `03:9B09`, `03:A384` |
| Vehicle | +$1C | 2 | Upward-positive vertical velocity. The sign test uses its high byte. | `03:9B16`, `03:9B20`, `03:9B22`, `03:9B3A`, `03:9B3E` |
| Vehicle | +$2B | 2 | Union of terrain bytes. Four is support and eight is a ceiling. | `03:9AF2`, `03:9AF4`, `03:9B0E`, `03:9B10` |
| Vehicle | +$34 | 2 | Unsigned speed magnitude, $0130 in the ordinary leap. | `03:A37A` |
| Vehicle | +$37 | 1 | Held high byte. Directions in the low pair, Jump in the high bit. | `03:9B1A`, `03:A371` |
| Vehicle | +$4C | 1 | Bit four signals the occupied fall to retain the previous impulse. | `03:9B05`, `03:9B2C` |
| Low WRAM | $1F1E | 1 | Transient incremented allocator result, reset by $00:D973 on the next scheduled visit. | `03:9AE6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9522` | `DA 9A` | `03` | `03:9ADA` | `03:94EA` | Airborne melee action. |
| `03:9AE3` | `D4 A5` | `03` | `03:A5D4` | `03:9AE2` | Request ID $19 using the shared weapon allocator. |
| `03:9AEC` | `67 A2` | `03` | `03:A267` | `03:9AEB` | Update the pilot selector unless +$3E is nonzero. |
| `03:9AEF` | `67 B9 04` | encoded | `04:B967` | `03:9AEE` | Install the selected vehicle script. |
| `03:9AFD` | `72 A2` | `03` | `03:A272` | `03:9AFC` | Change action and clear step. |
| `03:9B0C` | `71 A3` | `03` | `03:A371` | `03:9B0B` | Set the horizontal speed without changing facing. |
| `03:9B43` | `F8 D6 02` | encoded | `02:D6F8` | `03:9B42` | Apply acceleration and integrate both axes. |
| `03:9B47` | `4A B9 04` | encoded | `04:B94A` | `03:9B46` | Advance the current vehicle script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94E8

Active mode in the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02           ; The action byte is already a byte offset.
03:94EA   8   8   JSR ($9516,X)     ; Read the word from program bank $03. A tail transfer inside the selected action can use this same return address.
03:94ED   8   8   JSR $A554         ; Resume without rereading the action.
```

### 03:A2B6

Selection before the first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A2B6   8   8   LDA $4B           ; Read the model supplied by the mounted slot. Bit one selects the separate ranged path.
03:A2B8   8   8   AND #$02
03:A2BA   8   8   BNE $03:A2C3
03:A2BC   8   8   LDA #$0C
03:A2BE   8   8   STA $02           ; Change the action and clear the step. No allocation occurs on this visit.
03:A2C0   8   8   STZ $03
03:A2C2   8   8   RTS
```

### 03:9ADA

First visit versus steady state.

```asm
; Source    M   X   Instruction       Interpretation
03:9ADA   8   8   LDX $03
03:9ADC   8   8   BNE $03:9AF2      ; A nonzero step reuses the existing script.
03:9ADE   8   8   INC $03           ; Commit step one before requesting any slot.
03:9AE0   8   8   LDA #$19
03:9AE2   8   8   JSR $A5D4         ; Nine 64-byte records. The first whose state word is zero wins.
03:9AE5   8   8   INC A
03:9AE6   8   8   STA $1F1E         ; Success $1A, exhaustion two. Both continue to the same selector.
03:9AE9   8   8   LDA #$05
03:9AEB   8   8   JSR $A267
03:9AEE   8   8   JSL $04B967       ; The new script has a marker even on failure.
03:9AF2   8   8   LDA $2B           ; Begin the terrain union with the first contact byte.
```

### 03:9AF4

Support precedes every gate.

```asm
; Source    M   X   Instruction       Interpretation
03:9AF4   8   8   ORA $2C
03:9AF6   8   8   BIT #$04          ; Bit two in either byte selects landing.
03:9AF8   8   8   BEQ $03:9AFF
03:9AFA   8   8   LDA #$0A
03:9AFC   8   8   JMP $A272         ; The action resets to $0A step zero but the marker stays live until a later update.
```

### 03:9AFF

Air control without a facing update.

```asm
; Source    M   X   Instruction       Interpretation
03:9AFF   8   8   LDA $0B
03:9B01   8   8   BIT #$02
03:9B03   8   8   BNE $03:9B46      ; This inhibition path skips even the marker exit. Only the script advances.
03:9B05   8   8   LDA $4C           ; The load has no test. The steering helper immediately replaces A, so +$4C bit two is not a second gate here.
03:9B07   8   8   STZ $1A           ; Begin at zero X velocity. Steering can provide a new signed word.
03:9B09   8   8   STZ $1B
03:9B0B   8   8   JSR $A371
03:9B0E   8   8   LDA $2B
03:9B10   8   8   ORA $2C
03:9B12   8   8   BIT #$08
03:9B14   8   8   BNE $03:9B20      ; A ceiling hit cancels velocity for either sign.
03:9B16   8   8   LDA $1D
03:9B18   8   8   BMI $03:9B24      ; Already descending without a ceiling hit skips the Jump test.
03:9B1A   8   8   LDA $37
03:9B1C   8   8   BIT #$80
03:9B1E   8   8   BNE $03:9B24      ; A held Jump preserves a nonnegative upward velocity.
03:9B20   8   8   STZ $1C           ; Clear both bytes before applying gravity.
03:9B22   8   8   STZ $1D
```

### 03:9B24

Exit to occupied fall.

```asm
; Source    M   X   Instruction       Interpretation
03:9B24   8   8   LDA $0F
03:9B26   8   8   BPL $03:9B35      ; A marker written later on this visit is visible here only on the next one.
03:9B28   8   8   LDX #$08          ; This X value is overwritten before being used.
03:9B2A   8   8   LDA #$10
03:9B2C   8   8   TSB $4C           ; OR bit four into the motion flags. The fall initializer can retain the ongoing vertical motion.
03:9B2E   8   8   LDX #$18
03:9B30   8   8   STX $02           ; Store $18 and zero the step without applying gravity. Return with X=$18 and Z clear from LDX.
03:9B32   8   8   STZ $03
03:9B34   8   8   RTS
```

### 03:9B35

Vertical cap and common advance.

```asm
; Source    M   X   Instruction       Interpretation
03:9B35   8   8   REP #$20
03:9B37  16   8   LDA #$FA80        ; M16 upward-positive cap of -1408 subpixels.
03:9B3A  16   8   CMP $1C
03:9B3C  16   8   BMI $03:9B40      ; BMI uses N of the wrapped subtraction, with no signed-overflow correction.
03:9B3E  16   8   STA $1C
03:9B40  16   8   SEP #$20
03:9B42   8   8   JSL $02D6F8       ; Gravity comes after the cap. With $0040 acceleration the downward magnitude can reach $05C0.
03:9B46   8   8   JSL $04B94A       ; The early inhibited route also arrives in M8.
03:9B4A   8   8   RTS
```

### 03:A371

Velocity sign from the held word alone.

```asm
; Source    M   X   Instruction       Interpretation
03:A371   8   8   LDA $37
03:A373   8   8   AND #$03          ; 00 neutral, 01 Right, 10 Left, 11 also negative.
03:A375   8   8   BEQ $03:A388      ; The caller has already cleared both bytes. Here X remains untouched.
03:A377   8   8   TAX
03:A378   8   8   REP #$20
03:A37A  16   8   LDA $34           ; Read the full magnitude with M16 while X stays narrow.
03:A37C  16   8   CPX #$01
03:A37E  16   8   BEQ $03:A384      ; Only the exact index one keeps its sign. This routine does not consult or write facing.
03:A380  16   8   EOR #$FFFF
03:A383  16   8   INC A             ; Increment the complement to negate modulo 65536.
03:A384  16   8   STA $1A
03:A386  16   8   SEP #$20
03:A388   8   8   RTS               ; Return M8. Neutral leaves A low zero and Z set. Other inputs leave X equal to the masked direction and N/Z from the chosen word.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-shared-0399b0.md`
- `docs/parity/native-code/x3/x3-shared-039d79.md`
- `docs/parity/native-code/x3/x3-shared-039b4b.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`

## Open questions

- Regression. test_x3_vehicle_strikes.py starts a mounted Chimera on the original stage 7 foreground using supplied input. From idle visit one hold Jump, pulsing Shot on ten. The action queues at ten with Y velocity +1363. Visits 11–28 integrate X by 0, +304, -304 or -304 subpixels for neutral, Right, Left or both. Facing remains right. Markers $40, $50 and $60 cover 11–12, 13–15 and 16–21. Slot $10D8 follows with descriptors $BB0A, $BB0E and $BB12, then releases at 22. The negative marker on 28 selects fall on 29 with velocity +211. Visit 30 still moves upward 147 subpixels.
- Capacity. Occupy the first eight state words with $0100 before the first action visit and $12D8 follows normally. Occupy all nine and the marker advances without a hitbox. Freeing $10D8 on visit 12 produces no retry.
- Landing case in chimera_punches. Hold Jump only through ten and Left from ten. Support arrives after the visit 13 integration. On 14 the owner enters landing with marker $50. A fresh synthetic receiver centered 32 pixels right and two down with response row $10 and descriptor $EAC7 takes five HP through $04:CB74 on either 13 or 14 in separate trials. On 15 the slot releases and the same test leaves all 17 HP. This isolates the receiver after the early weapon pass. It does not place an enemy at that location in the level.
- XSharp. ChimeraRideArmor.UpdatePunch checks Right before Left. Verify platform mapping before using simultaneous directions as a parity case. Enter(Landing) calls SelectPunch, whose release can remove the last active strike at the transition. Compare the separate early-landing trace against the engine collision order. PunchStage agrees with the eleven active updates in the uninterrupted air sequence.
