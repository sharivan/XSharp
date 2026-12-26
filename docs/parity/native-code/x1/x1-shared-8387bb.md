# X1 — Ride Armor activation range and post-contact clamps

X1 USA v1.0, $83:87BB at headerless file offset $0187BB. The active handler starts by calling $83:8948 (file $018948) and ends with a jump to $83:87BB. The first rejects a slot outside a camera-relative rectangle immediately. The second can move occupied X after rider synchronization, then compares Y to the lower stage lock and schedules a separate retirement state. Three rectangles are involved when the intermediate presentation request also runs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E18 | +$00 | 4 | Status, primary, action and entry marker. | `83:8016`, `83:8071`, `83:880B`, `83:8600` |
| D = $0E18 | +$05 | 2 | Integer X. Clamp preserves fraction. | `83:894B`, `83:8749`, `83:87CB`, `83:87DD`, `83:87F1` |
| D = $0E18 | +$08 | 2 | Integer Y. No write in the lock test. | `83:895A`, `83:874E`, `83:87FD` |
| D = $0E18 | +$0A | 1 | Occupied mask $40 and destruction mask four. | `83:80ED`, `83:80FA`, `83:87BD` |
| D = $0E18 | +$0E | 1 | Submission visibility. | `82:80B1`, `82:80DD` |
| D = $0E18 | +$12 | 1 | List selector. | `82:80E1` |
| Low WRAM | $0000 | 2 | Right bound, then bottom bound. | `83:87C8`, `83:87D1`, `83:87FA`, `83:8803` |
| Low WRAM | $1E4D | 2 | Camera X. | `83:894D`, `82:8094` |
| Low WRAM | $1E50 | 2 | Camera Y. | `83:895C`, `82:80A3` |
| Low WRAM | $1E56 | 2 | Left lock. | `83:87E5`, `83:87EA` |
| Low WRAM | $1E58 | 2 | Right lock. | `83:87C1`, `83:87D6` |
| Low WRAM | $1E5C | 2 | Bottom lock. | `83:87F3` |
| Low WRAM | $0BAD | 2 | Rider X before clamp. | `83:874B` |
| Low WRAM | $00E9 | 1 | Presentation count. | `82:8120`, `82:8131` |
| Low WRAM | $09A0 | 64 | Queue two holds pointers. | `82:812C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:8028` | `2E 80` | `83` | `83:802E` | `83:8018` | Offset $00. Initialize. |
| `83:802A` | `6C 80` | `83` | `83:806C` | `83:8018` | Offset $02. Active. |
| `83:802C` | `00 86` | `83` | `83:8600` | `83:8018` | Offset $04. Retire. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Queue two. |
| `83:806D` | `48 89` | `83` | `83:8948` | `83:806C` | Check the slot before action processing. |
| `83:8072` | `98 83 82` | encoded | `82:8398` | `83:8071` | Otherwise clear activity immediately and skip the remaining active code. |
| `83:80E7` | `C4 88` | `83` | `83:88C4` | `83:80E6` | Run the recoil override. |
| `83:80EA` | `BE 91 84` | encoded | `84:91BE` | `83:80E9` | Resolve terrain. |
| `83:80F2` | `47 87` | `83` | `83:8747` | `83:80F1` | Synchronize occupied rider before either final clamp. |
| `83:80F5` | `10 88` | `83` | `83:8810` | `83:80F4` | Update rider visibility. |
| `83:80F8` | `24 88` | `83` | `83:8824` | `83:80F7` | Advance overheat. |
| `83:8106` | `8F 80 82` | encoded | `82:808F` | `83:8105` | Use the smaller presentation rectangle. |
| `83:810A` | `4C 88` | `83` | `83:884C` | `83:8109` | Run the destruction handler before the lock comparison. |
| `83:810D` | `BB 87` | `83` | `83:87BB` | `83:810C` | Tail jump. The final RTS returns to $801B. |
| `83:8601` | `98 83 82` | encoded | `82:8398` | `83:8600` | Clear the slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:8016

Normal fixed slot from x1-ride-armor, D = $0E18, DBR $86, M8/X8, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
83:8016   8   8   LDX $01
83:8018   8   8   JSR ($8028,X)     ; Primary offsets zero, two and four.
83:801B   8   8   LDA #$80
83:801D   8   8   TRB $27           ; Clear the pending damage bit after every primary result.
83:801F   8   8   LDA $11
83:8021   8   8   AND #$3F
83:8023   8   8   ORA $33
83:8025   8   8   STA $11           ; Recombine facing with the six low bits of the current flags.
83:8027   8   8   RTL
```

### 83:806C

Active primary offset two.

```asm
; Source    M   X   Instruction       Interpretation
83:806C   8   8   JSR $8948         ; Check the slot before action processing.
83:806F   8   8   BCC $83:8076      ; Carry clear enters normal logic.
83:8071   8   8   JSL $828398       ; Otherwise clear activity immediately and skip the remaining active code.
83:8075   8   8   RTS
```

### 83:8948

First rectangle.

```asm
; Source    M   X   Instruction       Interpretation
83:8948   8   8   REP #$20
83:894A  16   8   SEC
83:894B  16   8   LDA $05
83:894D  16   8   SBC $1E4D         ; Relative integer X.
83:8950  16   8   CLC
83:8951  16   8   ADC #$0080
83:8954  16   8   CMP #$0200        ; Unsigned word test of X minus camera X plus 128, modulo 65536.
83:8957  16   8   BCS $83:8966      ; Outside minus 128 through 383 returns C set without reading Y.
83:8959  16   8   SEC
83:895A  16   8   LDA $08
83:895C  16   8   SBC $1E50         ; Relative integer Y.
83:895F  16   8   CLC
83:8960  16   8   ADC #$0080
83:8963  16   8   CMP #$01E0        ; Accept minus 128 through 351.
83:8966  16   8   SEP #$20          ; Return M8/X8 with B:A holding the last biased word. Preserve C, N and Z from its CMP.
83:8968   8   8   RTS               ; X and Y registers, D, DBR and memory unchanged.
```

### 83:80E6

End of active primary offset two.

```asm
; Source    M   X   Instruction       Interpretation
83:80E6   8   8   JSR $88C4         ; Run the recoil override.
83:80E9   8   8   JSL $8491BE       ; Resolve terrain.
83:80ED   8   8   BIT $0A
83:80EF   8   8   BVC $83:80F4
83:80F1   8   8   JSR $8747         ; Synchronize occupied rider before either final clamp.
83:80F4   8   8   JSR $8810         ; Update rider visibility.
83:80F7   8   8   JSR $8824         ; Advance overheat.
83:80FA   8   8   LDA $0A
83:80FC   8   8   BIT #$04
83:80FE   8   8   BNE $83:8109      ; Destruction flag skips submission.
83:8100   8   8   LDA $26
83:8102   8   8   LSR A
83:8103   8   8   BCS $83:8109      ; An odd cooldown skips it too.
83:8105   8   8   JSL $82808F       ; Use the smaller presentation rectangle.
83:8109   8   8   JSR $884C         ; Run the destruction handler before the lock comparison.
83:810C   8   8   JMP $87BB         ; Tail jump. The final RTS returns to $801B.
```

### 83:8747

Existing occupied copy.

```asm
; Source    M   X   Instruction       Interpretation
83:8747   8   8   REP #$20
83:8749  16   8   LDA $05
83:874B  16   8   STA $0BAD         ; Write integer X as it stands before the clamp.
83:874E  16   8   LDA $08
83:8750  16   8   STA $0BB0         ; Likewise integer Y.
83:8753  16   8   SEP #$20
83:8755   8   8   LDA $33
83:8757   8   8   STA $0C11         ; Facing follows.
83:875A   8   8   RTS
```

### 82:808F

Second rectangle, presentation from x1-service-8280b4.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Relative X plus 96 must be below 448.
82:809E  16   8   BCS $82:80AF
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Relative Y plus 80 must be below 384.
82:80AD  16   8   BCC $82:80D9      ; If visible submit the slot address. Consumption can still see a later coordinate.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Outside this smaller range writes zero visibility without retiring the slot.
82:80B3   8   8   RTL
```

### 82:80D9

Visible route.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish visibility first.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Selector two from initialization.
```

### 82:8120

Fixed-slot presentation list.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20
82:8125   8   8   BCS $82:8134      ; Capacity 32.
82:8127   8   8   ASL A
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC
82:812C  16   8   STA $09A0,X       ; Store D as a slot pointer.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Increment after admission.
82:8134   8   8   RTL
```

### 83:87BB

Stage locks. Signed decisions below refer to N after word CMP without overflow correction.

```asm
; Source    M   X   Instruction       Interpretation
83:87BB   8   8   REP #$20
83:87BD  16   8   BIT $09           ; Word BIT at +$09 uses +$0A bit six for V.
83:87BF  16   8   BVC $83:87F3      ; An empty slot skips both X tests.
83:87C1  16   8   LDA $1E58
83:87C4  16   8   CLC
83:87C5  16   8   ADC #$0100
83:87C8  16   8   STA $0000         ; Right lock plus 256.
83:87CB  16   8   LDA $05
83:87CD  16   8   CLC
83:87CE  16   8   ADC #$0010
83:87D1  16   8   CMP $0000
83:87D4  16   8   BMI $83:87DF      ; For ordinary coordinates allow X plus 16 strictly below that boundary.
83:87D6  16   8   LDA $1E58
83:87D9  16   8   CLC
83:87DA  16   8   ADC #$00F0
83:87DD  16   8   STA $05           ; Otherwise set integer X to right lock plus 240, even on equality.
83:87DF  16   8   LDA $05
83:87E1  16   8   SEC
83:87E2  16   8   SBC #$0010
83:87E5  16   8   CMP $1E56         ; Compare corrected X minus 16 to the left lock.
83:87E8  16   8   BPL $83:87F3
83:87EA  16   8   LDA $1E56
83:87ED  16   8   CLC
83:87EE  16   8   ADC #$0010
83:87F1  16   8   STA $05           ; If less, set X to the left lock plus 16. This second comparison wins on incompatible limits.
83:87F3  16   8   LDA $1E5C
83:87F6  16   8   CLC
83:87F7  16   8   ADC #$00E0
83:87FA  16   8   STA $0000         ; Lower lock plus 224, regardless of rider.
83:87FD  16   8   LDA $08
83:87FF  16   8   CLC
83:8800  16   8   ADC #$FFE0
83:8803  16   8   CMP $0000         ; Compare Y minus 32.
83:8806  16   8   BMI $83:880D      ; Below the bound numerically returns unchanged. The ordinary threshold is lower lock plus 256.
83:8808  16   8   LDA #$0004
83:880B  16   8   STA $01           ; Store a word. Primary offset becomes four and action offset zero. Activity byte and entry marker are untouched.
83:880D  16   8   SEP #$20          ; M8/X8. N and Z follow the final CMP or LDA. C reflects CMP, V still reflects the preceding ADC.
83:880F   8   8   RTS
```

### 83:8600

Primary offset four on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8600   8   8   JSL $828398       ; Clear the slot.
83:8604   8   8   RTS               ; Return to postprocessing.
```

## Sources

- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-19.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `XSharp.Objects.X1/RideArmorControl.cs`
- `XSharp.Objects.X1/RideArmor.cs`
- `XSharp.Tests/RideArmorTests.cs`
- `tools/parity/native_notes/x1-shared-83875b.json`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Start mounted with X 241 and both horizontal locks at zero. At the active tail the rider receives 241 and the vehicle ends at 240. With a bottom lock of zero, Y 255 survives while 256 schedules primary four. Keep the camera near enough that the earlier rectangle admits both. Repeat with the occupied bit clear and confirm the horizontal clamp is bypassed.
- RideArmor.OnThink tests the same 128-pixel camera margins, but also calls Kill on the lower-stage test before Control.Step. The native lower test comes after the action and can leave an active record until a later primary dispatch. Check the managed MaxCameraPos.Y coordinate convention and whether another engine layer supplies the same horizontal clamp.
- Tests can intercept terrain before checking ordering. Capture the rider and vehicle together before and after the later player update to establish how long any difference lasts. The integer tests do not determine how a fractional camera is sampled. These limits belong to the X1 fixed slot.
