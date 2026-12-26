# X2 — Opening actor $43 periodic children and the linked phase-six request

Entry `$2A:F4F3` at file offset `$1574F3` in the unheadered image. The stage-zero role-zero actor reaches $2A:F334 with a 240-visit timer. D points at a small slot, DBR=$06, M8/X8. When the old count equals 64 the parent first requests role one through $2A:F514 (file $157514). The independent periodic call uses the decremented count, even after the phase change at zero. It attempts a slot whenever $09CC is divisible by four. CMP #$78 and BPL choose role two when the wrapped byte difference is nonnegative, hence counts 120 through 247. Other counts select role three. In the normal countdown the actual intervals are 120..239 and 0..119. Both helpers use the first available header word in the 40-slot $1818 pool and return short with M8/X8. Neither retries a missed count.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent D | +$10 | 1 | Pre-decrement count for the special request. Post-decrement count for the periodic role. | `2A:F334`, `2A:F33D`, `2A:F504` |
| Low WRAM | $09CC | 1 | Low two bits gate the periodic request. | `2A:F353`, `2A:F356` |
| Child X then D | +$00 | 2 | Word header. Low status set first, high lifecycle byte set to two then four. | `2A:F4F3`, `2A:F4F9`, `2A:F51A`, `2A:F2A5`, `2A:F3A7`, `2A:F3E4` |
| Child X then D | +$02 | 1 | Substep incremented after the first marker or on periodic setup. | `2A:F38A`, `2A:F392`, `2A:F3AA`, `2A:F3AE` |
| Child X then D | +$05 | 2 | Integer X copied from parent or randomized relative to camera. | `2A:F381`, `2A:F3CD` |
| Child X then D | +$08 | 2 | Integer Y copied from parent or initialized below camera. | `2A:F386`, `2A:F3C0` |
| Child X then D | +$0A | 2 | Local ID then role. | `2A:F4FE`, `2A:F50E`, `2A:F51F`, `2A:F524`, `2A:F2AD`, `2A:F2BB` |
| Child X then D | +$0C | 2 | Role-one parent pointer in low WRAM. | `2A:F52D`, `2A:F37C` |
| Child X then D | +$0E | 2 | Visibility and animation marker. The three roles test different bytes. | `2A:F38E`, `2A:F3A1`, `2A:F3DE` |
| Child X then D | +$11 | 1 | Attributes looked up at initialization. | `2A:F2B2` |
| Child X then D | +$12 | 1 | Submission queue selector zero or two. | `2A:F527`, `2A:F3B6` |
| Child X then D | +$16 | 1 | Animation group $9D. | `2A:F2A9` |
| Child X then D | +$1C | 2 | Upward velocity in subpixels per active movement visit. | `2A:F3D9`, `2A:F3E6` |
| Child X then D | +$1F | 1 | Nonzero suppresses submission after the role update. | `2A:F2AB`, `2A:F2C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:F29D` | `A3 F2` | `2A` | `2A:F2A3` | `2A:F29A` | Lifecycle offset 0. |
| `2A:F29F` | `BB F2` | `2A` | `2A:F2BB` | `2A:F29A` | Lifecycle offset 2. |
| `2A:F2A1` | `73 F2` | `2A` | `2A:F273` | `2A:F29A` | Lifecycle offset 4. |
| `2A:F2CF` | `D7 F2` | `2A` | `2A:F2D7` | `2A:F2BF` | Role 0. |
| `2A:F2D1` | `7A F3` | `2A` | `2A:F37A` | `2A:F2BF` | Role 1. |
| `2A:F2D3` | `AA F3` | `2A` | `2A:F3AA` | `2A:F2BF` | Role 2. |
| `2A:F2D5` | `AA F3` | `2A` | `2A:F3AA` | `2A:F2BF` | Role 3. |
| `2A:F33B` | `14 F5` | `2A` | `2A:F514` | `2A:F33A` | Attempt the owner-linked record before any periodic one. |
| `2A:F348` | `49 85 00` | encoded | `00:8549` | `2A:F347` | One control request on that transition. |
| `2A:F35B` | `F3 F4` | `2A` | `2A:F4F3` | `2A:F35A` | Pass the post-decrement count in the parent record. |
| `2A:F4F4` | `97 DA 00` | encoded | `00:DA97` | `2A:F4F3` | Scan for a zero status word. Return with byte A, word indexes and Z indicating success. |
| `2A:F515` | `97 DA 00` | encoded | `00:DA97` | `2A:F514` | The same pool is used by all three child roles. |
| `2A:F2B8` | `90 C6 08` | encoded | `08:C690` | `2A:F2B7` | Initialize without an active-role update on this visit. |
| `2A:F2C3` | `73 C6 08` | encoded | `08:C673` | `2A:F2C2` | Advance animation after the handler, including release-selection visits. |
| `2A:F2CB` | `59 D8 00` | encoded | `00:D859` | `2A:F2CA` | Otherwise test visibility and submit. |
| `2A:F397` | `49 85 00` | encoded | `00:8549` | `2A:F396` | Queue the transition request. |
| `2A:F39D` | `90 C6 08` | encoded | `08:C690` | `2A:F39C` | Select script seven before the common advance. |
| `2A:F3B1` | `42 CB 08` | encoded | `08:CB42` | `2A:F3B0` | First draw controls priority. |
| `2A:F3C3` | `42 CB 08` | encoded | `08:CB42` | `2A:F3C2` | Second draw supplies horizontal position. |
| `2A:F3E7` | `02 DA 00` | encoded | `00:DA02` | `2A:F3E6` | Still subtract the vertical velocity from the 16.8 position. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E6A2` | `0366A2` | `2A:F2AF` | 4 | 1 | 1 | 4 | One attribute byte per role. |
| `06:E6A6` | `0366A6` | `2A:F2B4` | 4 | 1 | 1 | 4 | Initial script selector per role. |
| `06:E6AA` | `0366AA` | `2A:F3D6` | 2 | 2 | 2 | 4 | Operand `06:E6A6`, first byte index 4. Speed words at doubled role indices four and six. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:F334

Phase six in the existing opening review.

```asm
; Source    M   X   Instruction       Interpretation
2A:F334   8   8   LDA $10
2A:F336   8   8   CMP #$40          ; Compare the pre-decrement count with 64.
2A:F338   8   8   BNE $2A:F33D
2A:F33A   8   8   JSR $F514         ; Attempt the owner-linked record before any periodic one.
2A:F33D   8   8   DEC $10           ; Decrease even if allocation failed.
2A:F33F   8   8   BNE $2A:F353
2A:F341   8   8   LDA #$08
2A:F343   8   8   STA $02           ; The zero visit selects phase eight.
2A:F345   8   8   LDA #$06
2A:F347   8   8   JSL $008549       ; One control request on that transition.
2A:F34B   8   8   STZ $00C9
2A:F34E   8   8   LDA #$3F
2A:F350   8   8   STA $00CA         ; Change the color arithmetic shadows.
2A:F353   8   8   LDA $09CC
2A:F356   8   8   AND #$03
2A:F358   8   8   BNE $2A:F35D      ; Only a multiple of four admits the second request.
2A:F35A   8   8   JSR $F4F3         ; Pass the post-decrement count in the parent record.
2A:F35D   8   8   RTS
```

### 2A:F4F3

Periodic call.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4F3   8   8   JSL $00DA97       ; Scan for a zero status word. Return with byte A, word indexes and Z indicating success.
```

### 2A:F4F7

Choose periodic role after successful reservation.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4F7   8  16   BNE $2A:F511      ; Skip setup on exhaustion.
2A:F4F9   8  16   INC $0000,X       ; Increment the status byte.
2A:F4FC   8  16   LDA #$43
2A:F4FE   8  16   STA $000A,X       ; Actor ID $43.
2A:F501   8  16   LDY #$0002        ; Word Y starts at two.
2A:F504   8  16   LDA $10
2A:F506   8  16   CMP #$78          ; Compute N from the wrapped byte subtraction.
2A:F508   8  16   BPL $2A:F50D      ; A clear sign bit chooses role two.
2A:F50A   8  16   LDY #$0003        ; Otherwise use role three.
2A:F50D   8  16   TYA
2A:F50E   8  16   STA $000B,X       ; Copy the low byte only.
2A:F511   8  16   SEP #$10          ; Truncate X and Y before returning.
2A:F513   8   8   RTS
```

### 2A:F514

Unique owner-linked call.

```asm
; Source    M   X   Instruction       Interpretation
2A:F514   8   8   JSL $00DA97       ; The same pool is used by all three child roles.
```

### 2A:F518

Claim an owner-linked record.

```asm
; Source    M   X   Instruction       Interpretation
2A:F518   8  16   BNE $2A:F530      ; Skip initialization if no record was available.
2A:F51A   8  16   INC $0000,X       ; Set status one.
2A:F51D   8  16   LDA #$43
2A:F51F   8  16   STA $000A,X       ; Actor ID $43.
2A:F522   8  16   LDA #$01
2A:F524   8  16   STA $000B,X       ; Role one.
2A:F527   8  16   STZ $0012,X       ; Queue selector zero.
2A:F52A   8  16   REP #$20
2A:F52C  16  16   TDC               ; Transfer the parent direct page into word A.
2A:F52D  16  16   STA $000C,X       ; Save the parent pointer.
```

### 2A:F530

Common return with M8 or M16 on arrival.

```asm
; Source    M   X   Instruction       Interpretation
2A:F530  16  16   SEP #$30          ; Normalize both widths.
2A:F532   8   8   RTS
```

### 2A:F298

Local lifecycle table.

```asm
; Source    M   X   Instruction       Interpretation
2A:F298   8   8   LDX $01
2A:F29A   8   8   JMP ($F29D,X)     ; Use the state byte as an offset in bank $2A.
```

### 2A:F2A3

Initialize local ID $43.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2A3   8   8   LDA #$02
2A:F2A5   8   8   STA $01           ; Select active state.
2A:F2A7   8   8   LDA #$9D
2A:F2A9   8   8   STA $16           ; Animation group $9D.
2A:F2AB   8   8   STZ $1F           ; Permit the ordinary draw path by default.
2A:F2AD   8   8   LDX $0B
2A:F2AF   8   8   LDA $E6A2,X       ; Attribute byte by role.
2A:F2B2   8   8   STA $11
2A:F2B4   8   8   LDA $E6A6,X       ; Script selector by role.
2A:F2B7   8   8   JML $08C690       ; Initialize without an active-role update on this visit.
```

### 2A:F2BB

Active state.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2BB   8   8   LDA $0B
2A:F2BD   8   8   ASL A             ; Double the role byte.
2A:F2BE   8   8   TAX
2A:F2BF   8   8   JSR ($F2CF,X)     ; Call the near handler.
2A:F2C2   8   8   JSL $08C673       ; Advance animation after the handler, including release-selection visits.
2A:F2C6   8   8   LDA $1F
2A:F2C8   8   8   BNE $2A:F2CE      ; Nonzero skips the draw.
2A:F2CA   8   8   JML $00D859       ; Otherwise test visibility and submit.
```

### 2A:F2CE

Suppressed submission.

```asm
; Source    M   X   Instruction       Interpretation
2A:F2CE   8   8   RTL               ; Return directly.
```

### 2A:F37A

Linked child role one.

```asm
; Source    M   X   Instruction       Interpretation
2A:F37A   8   8   REP #$30
2A:F37C  16  16   LDX $0C           ; Owner pointer. No validation.
2A:F37E  16  16   LDA $0005,X
2A:F381  16  16   STA $05           ; Copy integer X.
2A:F383  16  16   LDA $0008,X
2A:F386  16  16   STA $08           ; Copy integer Y.
2A:F388  16  16   SEP #$30
2A:F38A   8   8   LDX $02
2A:F38C   8   8   BNE $2A:F3A1      ; Later substep waits for the second marker.
2A:F38E   8   8   LDA $0F
2A:F390   8   8   BPL $2A:F3A0      ; Wait for a negative marker.
2A:F392   8   8   INC $02           ; Mark the transition.
2A:F394   8   8   LDA #$1D
2A:F396   8   8   JSL $008549       ; Queue the transition request.
2A:F39A   8   8   LDA #$07
2A:F39C   8   8   JSL $08C690       ; Select script seven before the common advance.
2A:F3A0   8   8   RTS
```

### 2A:F3A1

Linked child after its first transition.

```asm
; Source    M   X   Instruction       Interpretation
2A:F3A1   8   8   LDA $0F
2A:F3A3   8   8   BPL $2A:F3A9      ; Keep following until another negative marker.
2A:F3A5   8   8   LDA #$04
2A:F3A7   8   8   STA $01           ; Select release for the following visit.
2A:F3A9   8   8   RTS
```

### 2A:F3AA

Periodic roles two and three, first active visit.

```asm
; Source    M   X   Instruction       Interpretation
2A:F3AA   8   8   LDX $02
2A:F3AC   8   8   BNE $2A:F3DE      ; Skip both draws after initialization.
2A:F3AE   8   8   INC $02
2A:F3B0   8   8   JSL $08CB42       ; First draw controls priority.
2A:F3B4   8   8   AND #$02
2A:F3B6   8   8   STA $12           ; Store zero or two.
2A:F3B8   8   8   REP #$21
2A:F3BA  16   8   LDA $1E60
2A:F3BD  16   8   ADC #$00E0        ; Camera top plus 224.
2A:F3C0  16   8   STA $08
2A:F3C2  16   8   JSL $08CB42       ; Second draw supplies horizontal position.
2A:F3C6  16   8   AND #$00FF
2A:F3C9  16   8   CLC
2A:F3CA  16   8   ADC $1E5D         ; Add the low byte to camera left.
2A:F3CD  16   8   STA $05
2A:F3CF  16   8   LDA $0B           ; Read the role and adjacent byte.
2A:F3D1  16   8   AND #$00FF        ; Discard the adjacent byte.
2A:F3D4  16   8   ASL A
2A:F3D5  16   8   TAX               ; Use doubled role as byte X.
2A:F3D6  16   8   LDA $E6A6,X       ; Read the speed from $06:E6AA or $06:E6AC.
2A:F3D9  16   8   STA $1C           ; Store upward speed $0400 or $0600.
2A:F3DB  16   8   SEP #$20
2A:F3DD   8   8   RTS
```

### 2A:F3DE

Periodic movement and release.

```asm
; Source    M   X   Instruction       Interpretation
2A:F3DE   8   8   LDA $0E           ; Read previous visibility.
2A:F3E0   8   8   BNE $2A:F3E6
2A:F3E2   8   8   LDA #$04
2A:F3E4   8   8   STA $01           ; Zero selects release for next visit.
2A:F3E6   8   8   JSL $00DA02       ; Still subtract the vertical velocity from the 16.8 position.
2A:F3EA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-pool-f653-44.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-placements/x2.md`
- `docs/parity/native-dispatch/x2.md`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverAmbientMotion.cs`
- `tools/parity/test_x2_bank2a_services.py`

## Open questions

- All four contiguous tick alignments give 30 attempts per periodic role and one linked request on the 177th phase-six visit. With one free slot on a coincident tick, the linked request wins. Full occupancy still spends the parent timer. $2A:F514 records a direct-page pointer without checking parent identity on later reads. Child role one copies only the integer words each active visit. Its ninth dispatch selects script seven, its 18th selects release and its 19th clears the slot.
- With stationary camera, retained fractions $63/$90 and seed $A527, periodic role two lasts 65 dispatches and role three lasts 45. The first dispatch initializes. The second draws twice and sets the integer origin relative to the camera. Subsequent steps move up by four or six pixels. One more movement occurs after the previous visibility byte becomes zero. The fixed subtype $14 movement in CannonDriverAmbientMotion has a different speed and tests a script marker instead.
- The ordinary-pass regression places the parent first, seeds the color bytes for the preceding 31-count transition and advances the logic tick once per pass with phase six starting at tick zero. Resetting low submission counters between passes, 61 allocations succeed, 120 draws advance $09D6 from $A527 to $B501 and the peak child count after a pass is 16. Eleven children remain when phase eight starts. X2StageOpening models the stage-ready sequence and brightness. It has no linked-child or periodic-slot state. Measure the actual camera, first tick alignment, competing slots and scheduler before using these isolated counts as a scene trace.
