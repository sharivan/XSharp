# X3 — Ride Armor recoil snapshots, integration and grounded effects

$03:A554 (headerless file offset $01A554). After the selected vehicle action, X3 runs this secondary dispatcher before terrain evaluation. Offset two snapshots three motion words, loads the signed kick and returns without moving. Offset four decelerates horizontally by $40 subpixels, applies gravity and moves before checking termination. A magnitude equal to $40 still keeps the recoil active. At termination only the saved horizontal velocity and acceleration pair are restored. D=$0CC8, DBR=$06, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$0B | 1 | Bit one inhibits ordinary commands through recoil. | `03:94A5`, `03:A55E`, `03:A5B4` |
| Vehicle $0CC8 | +$1A | 4 | Signed horizontal and upward velocity words. X restoration happens after this visit’s integration. | `03:A572`, `03:A576`, `03:A583`, `03:A585`, `03:A5A3`, `03:A5BC`, `03:A5CC` |
| Vehicle $0CC8 | +$1E | 2 | Gravity then horizontal acceleration. | `03:A57A`, `03:A587`, `03:A58E`, `03:A5C0` |
| Vehicle $0CC8 | +$2B | 2 | Combined contact bytes, bit two allows the ground-specific path. | `03:A5C4`, `03:A5C6`, `03:A5C8` |
| Vehicle $0CC8 | +$31 | 1 | Successful local effects, cleared at initialization. | `03:A590`, `03:A71B`, `03:A72E` |
| Vehicle $0CC8 | +$33 | 1 | Bit six chooses the sign of acceleration. | `03:A593`, `03:A595` |
| Vehicle $0CC8 | +$3F | 1 | Signed initial X kick. Occupies the high byte of the word read at +$3E. | `03:A57E`, `03:A580` |
| Vehicle $0CC8 | +$40 | 1 | Phase zero, two or four. | `03:94A9`, `03:A55A`, `03:A561`, `03:A56E`, `03:A5B6` |
| Vehicle $0CC8 | +$41 | 6 | Saved X speed, Y speed and acceleration pair. Only the first and third words are restored here. | `03:A574`, `03:A578`, `03:A57C`, `03:A5BA`, `03:A5BE` |
| Effect X | +$0A | 2 | Selector $09 and zero subtype. | `03:A735`, `03:A738` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:A566` | `92 A5` | `03` | `03:A592` | `03:A563` | Idle return. |
| `03:A568` | `6C A5` | `03` | `03:A56C` | `03:A563` | Initialize. |
| `03:A56A` | `93 A5` | `03` | `03:A593` | `03:A563` | Integrate. |
| `03:94EE` | `54 A5` | `03` | `03:A554` | `03:94ED` | Recoil. |
| `03:94F1` | `F7 C0 04` | encoded | `04:C0F7` | `03:94F0` | Terrain. |
| `03:A588` | `B2 A7` | `03` | `03:A7B2` | `03:A587` | Gravity. |
| `03:A598` | `19 D7 02` | encoded | `02:D719` | `03:A597` | Add acceleration. |
| `03:A59E` | `F8 D6 02` | encoded | `02:D6F8` | `03:A59D` | Subtract acceleration. |
| `03:A5D1` | `1B A7` | `03` | `03:A71B` | `03:A5D0` | Ground effect. |
| `03:A729` | `59 D8 02` | encoded | `02:D859` | `03:A728` | Effect pool. |
| `03:9B74` | `1B A7` | `03` | `03:A71B` | `03:9B73` | Ordinary dash effect. |
| `03:9B77` | `5C A2` | `03` | `03:A25C` | `03:9B76` | Dismount check. |
| `03:9F11` | `1B A7` | `03` | `03:A71B` | `03:9F10` | Drill effect. |
| `03:9F14` | `5C A2` | `03` | `03:A25C` | `03:9F13` | Dismount check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94A3

Damage-response setup.

```asm
; Source    M   X   Instruction       Interpretation
03:94A3   8   8   LDA #$02
03:94A5   8   8   TSB $0B           ; Set the inhibition bit used by movement helpers.
03:94A7   8   8   LDA #$02
03:94A9   8   8   STA $40           ; Phase two is a raw offset into three words.
03:94AB   8   8   LDA #$0E
03:94AD   8   8   TRB $11
```

### 03:94E8

Existing active update order.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; The vehicle action can change the state inspected next.
03:94ED   8   8   JSR $A554         ; Recoil uses the resulting action byte.
03:94F0   8   8   JSL $04C0F7       ; Terrain processing follows the recoil decision.
```

### 03:A554

Action $26 cancels recoil.

```asm
; Source    M   X   Instruction       Interpretation
03:A554   8   8   LDA $02
03:A556   8   8   CMP #$26
03:A558   8   8   BNE $03:A561
03:A55A   8   8   STZ $40           ; Clear the phase without restoring any snapshot.
03:A55C   8   8   LDA #$02
03:A55E   8   8   TRB $0B           ; Clear the inhibition flag only. Z reports whether it was already clear.
03:A560   8   8   RTS
```

### 03:A561

Three phase destinations.

```asm
; Source    M   X   Instruction       Interpretation
03:A561   8   8   LDX $40
03:A563   8   8   JMP ($A566,X)     ; Program-bank words at $03:A566. No range or alignment check.
```

### 03:A56C

Preserve the previous motion before applying the kick.

```asm
; Source    M   X   Instruction       Interpretation
03:A56C   8   8   LDA #$04
03:A56E   8   8   STA $40           ; Next visit uses phase four.
03:A570   8   8   REP #$20
03:A572  16   8   LDA $1A
03:A574  16   8   STA $41           ; Back up horizontal velocity.
03:A576  16   8   LDA $1C
03:A578  16   8   STA $43           ; Save the vertical word separately. The local completion path never reads this backup.
03:A57A  16   8   LDA $1E
03:A57C  16   8   STA $45           ; Save the pair of vertical and horizontal acceleration bytes.
03:A57E  16   8   LDA $3E
03:A580  16   8   AND #$FF00        ; Use the high byte +$3F of this word, i.e. signed whole pixels in 8.8 form.
03:A583  16   8   STA $1A
03:A585  16   8   STZ $1C           ; Start with zero vertical speed.
03:A587  16   8   JSR $A7B2         ; The gravity helper forces M8/X8 before returning.
```

### 03:A58A

Start the horizontal deceleration and clear the emission count.

```asm
; Source    M   X   Instruction       Interpretation
03:A58A   8   8   SEP #$20
03:A58C   8   8   LDA #$40
03:A58E   8   8   STA $1F           ; Quarter-pixel change on each subsequent integration.
03:A590   8   8   STZ $31
03:A592   8   8   RTS               ; Also the idle target. The idle path leaves A low equal to the action, X=0 and Z set.
```

### 03:A593

Move toward rest from a negative kick.

```asm
; Source    M   X   Instruction       Interpretation
03:A593   8   8   BIT $33           ; Memory BIT extracts bit six into V.
03:A595   8   8   BVC $03:A59D
03:A597   8   8   JSL $02D719       ; When set, add the horizontal acceleration, reduce upward speed by gravity and integrate both axes.
03:A59B   8   8   BRA $03:A5A1
```

### 03:A59D

Opposite sign and common completion.

```asm
; Source    M   X   Instruction       Interpretation
03:A59D   8   8   JSL $02D6F8       ; Clear orientation subtracts the horizontal acceleration before integration.
03:A5A1   8   8   REP #$20
03:A5A3  16   8   LDA $1A
03:A5A5  16   8   BPL $03:A5AB      ; Convert the resulting signed speed to a word magnitude.
03:A5A7  16   8   EOR #$FFFF
03:A5AA  16   8   INC A
03:A5AB  16   8   CMP #$0040
03:A5AE  16   8   SEP #$20
03:A5B0   8   8   BCS $03:A5C4      ; Unsigned magnitude at least $40 continues, including equality.
03:A5B2   8   8   LDA #$02
03:A5B4   8   8   TRB $0B
03:A5B6   8   8   STZ $40           ; Clear phase and inhibition when below the threshold.
03:A5B8   8   8   REP #$20
03:A5BA  16   8   LDA $41
03:A5BC  16   8   STA $1A           ; Restore the saved X velocity.
03:A5BE  16   8   LDA $45
03:A5C0  16   8   STA $1E           ; Restore both acceleration bytes. Keep the integrated vertical speed unless grounded.
03:A5C2  16   8   SEP #$20
03:A5C4   8   8   LDA $2B
03:A5C6   8   8   ORA $2C
03:A5C8   8   8   BIT #$04          ; Test bit two of the combined contact bytes after movement.
03:A5CA   8   8   BEQ $03:A5D3
03:A5CC   8   8   STZ $1C
03:A5CE   8   8   STZ $1D           ; On ground force both vertical bytes to zero.
03:A5D0   8   8   JSR $A71B         ; Try a grounded effect, even on the last integration.
03:A5D3   8   8   RTS               ; Airborne exit preserves threshold C and returns Z set from BIT. The grounded helper can change flags. Registers are scratch, D, DBR and widths survive.
```

### 03:A71B

Shared effect gate at $03:A71B, file $01A71B.

```asm
; Source    M   X   Instruction       Interpretation
03:A71B   8   8   LDA $31
03:A71D   8   8   CMP #$04
03:A71F   8   8   BCS $03:A74A      ; Stop after four successes per local counter.
03:A721   8   8   LDA $09CC
03:A724   8   8   BIT #$03
03:A726   8   8   BNE $03:A74A      ; Only low clock bits zero admit a search.
03:A728   8   8   JSL $02D859       ; Scan the forty 32-byte records. A returns byte-wide and indexes word-wide.
```

### 03:A72C

Populate only on success.

```asm
; Source    M   X   Instruction       Interpretation
03:A72C   8  16   BNE $03:A74A      ; Failure does not consume the local count.
03:A72E   8  16   INC $31           ; Count successful attempts only.
03:A730   8  16   INC $0000,X
03:A733   8  16   LDA #$09
03:A735   8  16   STA $000A,X       ; ID $09 with subtype zero.
03:A738   8  16   STZ $000B,X
03:A73B   8  16   REP #$21          ; Word A, carry clear for the offset.
03:A73D  16  16   LDA $08
03:A73F  16  16   ADC #$001C
03:A742  16  16   STA $0008,X       ; Integer Y plus 28. Reused fractions survive on both axes.
03:A745  16  16   LDA $05
03:A747  16  16   STA $0005,X       ; Copy integer X unchanged.
03:A74A  16  16   SEP #$30          ; Normalize widths for all early returns.
03:A74C   8   8   RTS
```

### 03:9B73

Other use in an ordinary dash.

```asm
; Source    M   X   Instruction       Interpretation
03:9B73   8   8   JSR $A71B         ; The same count and clock gate also precedes the dismount check.
03:9B76   8   8   JSR $A25C
```

### 03:9F10

Other use in a drill dash.

```asm
; Source    M   X   Instruction       Interpretation
03:9F10   8   8   JSR $A71B         ; Shared effect before the drill’s input test.
03:9F13   8   8   JSR $A25C
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `docs/parity/native-code/x3/x3-pool-f527-2c.md`
- `tools/parity/native_notes/x3-shared-03a4b7.json`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`

## Open questions

- Regression. Seed each kick sign at one pixel and both gravity modes. Verify the stationary snapshot visit and four integrations including the exact $40 boundary. Check that the saved Y speed is still in scratch but the current Y speed reflects integration. Vary contact, counter, clock and full-pool failure independently.
- ChimeraRideArmor.Combat.UpdateRecoil spends its first visit setting the kick and uses the same quarter-pixel deceleration. On its last update the horizontal velocity comes from recoil after subtraction, while the CPU explicitly restores the pre-kick X word. Compare a moving pilot, zero-health contact and action $26 at that boundary.
- The fixture isolates integration and the pre-terrain contact bits. It does not infer a later collision correction or visibility of type $09 effects.
