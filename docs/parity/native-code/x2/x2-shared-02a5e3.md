# X2 — Vehicle reverse input, turn admission and same-call overrides

Entry `$02:A5E3` at file offset `$0125E3` in the unheadered image. The ground call at $02:A17C and two airborne tails share a local service at $02:A5E3. D=$0CC8, DBR=$06, byte A and indexes, binary arithmetic. Opposite held input selects the test. Facing zero requires bit zero and facing $40 requires bit one. Signed speeds in [-512,512) admit action $0A when +$2F is zero. Outside this range, adjust speed by 96 subpixels opposite the facing regardless of +$2F. Action $0A is a request. Ground code continues through boost, crest and jump. Either later launch may replace the turn before its dispatcher runs.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle at $0CC8 | +$02 | 2 | Action offset and entry byte. | `02:A42C`, `02:A42E`, `02:A208`, `02:A20C` |
| Vehicle at $0CC8 | +$0F | 1 | Bit seven ends the turn. | `02:A228`, `02:A22A` |
| Vehicle at $0CC8 | +$10 | 1 | Bit seven suppresses ordinary pose changes and shots. | `02:A210`, `02:A22E` |
| Vehicle at $0CC8 | +$1A | 2 | Signed 8.8 horizontal velocity. | `02:A5F1`, `02:A612`, `02:A614` |
| Vehicle at $0CC8 | +$2F | 1 | Airborne turn lock. Cleared on the landing visit. | `02:A19F`, `02:A1D3`, `02:A1E3`, `02:A5FD` |
| Vehicle at $0CC8 | +$33 | 1 | Bit six selects opposite direction and correction sign. | `02:A5E5`, `02:A60B`, `02:A230`, `02:A234` |
| Vehicle at $0CC8 | +$34 | 1 | Pose base $10 on turn entry, $16 on a nonflat exit. | `02:A21C`, `02:A238`, `02:A249` |
| Vehicle at $0CC8 | +$38 | 1 | High byte of held mapped input. Only bits zero and one are tested here. | `02:A5EB` |
| Vehicle at $0CC8 | +$3C | 1 | Shot pose timer cleared on turn entry. | `02:A212` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A17A` | `BA A2` | `02` | `02:A2BA` | `02:A179` | Handle firing before examining reverse input. |
| `02:A17D` | `E3 A5` | `02` | `02:A5E3` | `02:A17C` | Request a turn or adjust speed. |
| `02:A180` | `39 A3` | `02` | `02:A339` | `02:A17F` | Boost still runs after a turn request. |
| `02:A183` | `81 A3` | `02` | `02:A381` | `02:A182` | A crest can overwrite the requested action. |
| `02:A186` | `7A A6` | `02` | `02:A67A` | `02:A185` | A fresh jump can replace both the earlier phase and upward speed. |
| `02:A1BC` | `73 C6 08` | encoded | `08:C673` | `02:A1BB` | Advance the animation. |
| `02:A1C0` | `E3 A5` | `02` | `02:A5E3` | `02:A1BF` | Tail-call the reverse service with the airborne flag set. |
| `02:A1D6` | `BA A2` | `02` | `02:A2BA` | `02:A1D5` | Process the firing edge. |
| `02:A1E1` | `2C A4` | `02` | `02:A42C` | `02:A1E0` | Landing requests ground action four. |
| `02:A202` | `73 C6 08` | encoded | `08:C673` | `02:A201` | Advance animation after movement. |
| `02:A206` | `E3 A5` | `02` | `02:A5E3` | `02:A205` | The landing call can immediately replace action four with a turn. |
| `02:A604` | `2C A4` | `02` | `02:A42C` | `02:A603` | Tail-call the action store with $0A. |
| `02:A217` | `49 85 00` | encoded | `00:8549` | `02:A216` | Submit the CPU request $75. |
| `02:A221` | `19 A6` | `02` | `02:A619` | `02:A220` | Assign animation $1C. |
| `02:A226` | `31 A4` | `02` | `02:A431` | `02:A225` | Notify the controlling player with $80. |
| `02:A23D` | `19 A6` | `02` | `02:A619` | `02:A23C` | Select the flat recovery animation. |
| `02:A240` | `FA D6 08` | encoded | `08:D6FA` | `02:A23F` | Sample the terrain class. |
| `02:A24C` | `19 A6` | `02` | `02:A619` | `02:A24B` | Set the slope base and assign it immediately. |
| `02:A251` | `31 A4` | `02` | `02:A431` | `02:A250` | Notify the controlling player of the slope pose. |
| `02:A256` | `2C A4` | `02` | `02:A42C` | `02:A255` | Request ground action four and clear entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A179

Existing ground action after its support test.

```asm
; Source    M   X   Instruction       Interpretation
02:A179   8   8   JSR $A2BA         ; Handle firing before examining reverse input.
02:A17C   8   8   JSR $A5E3         ; Request a turn or adjust speed.
02:A17F   8   8   JSR $A339         ; Boost still runs after a turn request.
02:A182   8   8   JSR $A381         ; A crest can overwrite the requested action.
```

### 02:A185

Ground jump follows the crest.

```asm
; Source    M   X   Instruction       Interpretation
02:A185   8   8   JSR $A67A         ; A fresh jump can replace both the earlier phase and upward speed.
```

### 02:A19D

Rising action lock.

```asm
; Source    M   X   Instruction       Interpretation
02:A19D   8   8   LDA #$01
02:A19F   8   8   STA $2F           ; Set the airborne flag before the upper-contact check.
```

### 02:A1BB

Rising action tail.

```asm
; Source    M   X   Instruction       Interpretation
02:A1BB   8   8   JSL $08C673       ; Advance the animation.
02:A1BF   8   8   JMP $A5E3         ; Tail-call the reverse service with the airborne flag set.
```

### 02:A1D1

Falling action lock and landing.

```asm
; Source    M   X   Instruction       Interpretation
02:A1D1   8   8   LDA #$01
02:A1D3   8   8   STA $2F           ; Start each visit with the lock set.
02:A1D5   8   8   JSR $A2BA         ; Process the firing edge.
02:A1D8   8   8   LDA $19
02:A1DA   8   8   BIT #$04
02:A1DC   8   8   BEQ $02:A1F0      ; A missing floor keeps the lock and falling velocity.
02:A1DE   8   8   LDA #$04
02:A1E0   8   8   JSR $A42C         ; Landing requests ground action four.
02:A1E3   8   8   STZ $2F           ; Clear the lock before the same-visit tail.
02:A1E5   8   8   REP #$20
02:A1E7  16   8   LDA #$2000
02:A1EA  16   8   STA $1E           ; Restore the ground acceleration pair.
02:A1EC  16   8   STZ $1C           ; Zero upward speed.
02:A1EE  16   8   SEP #$20
```

### 02:A201

Falling action tail.

```asm
; Source    M   X   Instruction       Interpretation
02:A201   8   8   JSL $08C673       ; Advance animation after movement.
02:A205   8   8   JMP $A5E3         ; The landing call can immediately replace action four with a turn.
```

### 02:A5E3

Opposite input and slow-speed path.

```asm
; Source    M   X   Instruction       Interpretation
02:A5E3   8   8   LDA #$01
02:A5E5   8   8   BIT $33           ; BIT uses facing bit six as V.
02:A5E7   8   8   BVC $02:A5EB
02:A5E9   8   8   LDA #$02          ; For right facing require held bit one.
02:A5EB   8   8   BIT $38           ; The byte test accepts simultaneous opposite direction bits.
02:A5ED   8   8   BEQ $02:A618      ; No selected input returns immediately.
02:A5EF   8   8   REP #$21          ; Widen A and clear carry for the bias.
02:A5F1  16   8   LDA $1A
02:A5F3  16   8   ADC #$0200
02:A5F6  16   8   CMP #$0400        ; Biased words below $0400 represent -512 through 511.
02:A5F9  16   8   SEP #$20
02:A5FB   8   8   BCS $02:A606      ; SEP preserves the comparison carry.
02:A5FD   8   8   LDA $2F
02:A5FF   8   8   BNE $02:A618      ; A nonzero airborne flag blocks the slow turn only.
02:A601   8   8   LDA #$0A
02:A603   8   8   JMP $A42C         ; Tail-call the action store with $0A.
```

### 02:A606

Fast-speed path and shared return.

```asm
; Source    M   X   Instruction       Interpretation
02:A606   8   8   REP #$21          ; Clear carry and select word A.
02:A608  16   8   LDA #$0060
02:A60B  16   8   BIT $32           ; Word BIT uses facing as its high byte. It leaves carry clear.
02:A60D  16   8   BVC $02:A612
02:A60F  16   8   LDA #$FFA0        ; Select minus 96 for right facing and plus 96 otherwise.
02:A612  16   8   ADC $1A           ; Add to the signed 8.8 speed.
02:A614  16   8   STA $1A
02:A616  16   8   SEP #$20          ; Return to byte A. N, Z, C and V on this path describe the word addition.
02:A618   8   8   RTS               ; The no-input and locked paths return here without a speed write.
```

### 02:A42C

Existing state change helper.

```asm
; Source    M   X   Instruction       Interpretation
02:A42C   8   8   STA $02           ; Install the next action offset.
02:A42E   8   8   STZ $03           ; Reset the entry byte without changing flags.
02:A430   8   8   RTS
```

### 02:A208

Turn action when the request survives until dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:A208   8   8   LDX $03
02:A20A   8   8   BNE $02:A228      ; Skip initialization after the first entry.
02:A20C   8   8   INC $03
02:A20E   8   8   LDA #$80
02:A210   8   8   TSB $10           ; Set turn inhibition bit seven.
02:A212   8   8   STZ $3C           ; Discard the active shot pose countdown.
02:A214   8   8   LDA #$75
02:A216   8   8   JSL $008549       ; Submit the CPU request $75.
02:A21A   8   8   LDA #$10
02:A21C   8   8   STA $34           ; Reset the pose base.
02:A21E   8   8   LDA #$1C
02:A220   8   8   JSR $A619         ; Assign animation $1C.
02:A223   8   8   LDA #$80
02:A225   8   8   JSR $A431         ; Notify the controlling player with $80.
02:A228   8   8   LDA $0F
02:A22A   8   8   BPL $02:A258      ; Stay in the turn until the animation marker has its high bit set.
02:A22C   8   8   LDA #$80
02:A22E   8   8   TRB $10           ; Clear inhibition.
02:A230   8   8   LDA $33
02:A232   8   8   EOR #$40
02:A234   8   8   STA $33           ; Toggle only facing bit six.
02:A236   8   8   LDA #$10
02:A238   8   8   STA $34
02:A23A   8   8   LDA #$1D
02:A23C   8   8   JSR $A619         ; Select the flat recovery animation.
02:A23F   8   8   JSL $08D6FA       ; Sample the terrain class.
02:A243   8   8   CMP #$04
02:A245   8   8   BEQ $02:A253      ; Flat keeps the initial selection.
02:A247   8   8   LDA #$16
02:A249   8   8   STA $34
02:A24B   8   8   JSR $A619         ; Set the slope base and assign it immediately.
02:A24E   8   8   LDA #$7B
02:A250   8   8   JSR $A431         ; Notify the controlling player of the slope pose.
02:A253   8   8   LDA #$04
02:A255   8   8   JSR $A42C         ; Request ground action four and clear entry.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-code/x2/x2-pool-f653-35.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-shared-02a4ca.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `tools/parity/test_x2_banks01_03.py`

## Open questions

- RoadRiderMotion.Drive uses a 96-subpixel step after an opposite-side player test at a four-pixel threshold. This vehicle tests held input at a two-pixel threshold and supports a separate turn animation. Reusing the enemy correction would miss both the trigger and the phase transition.
- Test both facings, all combinations of the two directional bits, both lock values and signed boundary neighbors. At a grounded crest, the probe observes writes $0A then $06, followed by another $06 when the jump edge is set. The relocated C4 bridge runs with ready status and a supplied result. No coprocessor arithmetic is inferred.
- The turn test intercepts the CPU request $75 and supplies a terrain class at completion. A sign-clear animation marker leaves the facing unchanged. A sign-set marker toggles it once, clears inhibition and returns to ground action four. Confirm the marker timing and reachable overlap with the grounded launch in a live trace.
