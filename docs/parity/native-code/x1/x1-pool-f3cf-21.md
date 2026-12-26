# X1 — Highway traffic admission, speed and exhaust order

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. Type 1 selector $21 is a passing highway car. The first visit admits only cars with integer X strictly greater than player X, then runs the ordinary moving path immediately. A damaged car requests smoke on each global eight-tick boundary, including a qualifying first update or its final out-of-range step. Allocation precedes two random draws and movement. The order matters to the shared effect pool and the next actor consuming RNG. The four stage-zero records are 1 at $8582EB with $11 and (319,360), 2 at $8582F3 with $05 and (383,368), 3 at $8582FB with $11 and (479,360), 5 at $85830A with $27 and (511,363). Stage 00 event indices 1, 2, 3 and 5 are at $85:82EB, $85:82F3, $85:82FB and $85:830A (file $0282EB, $0282F3, $0282FB and $02830A). The reviewed speed and model reads span $86:DE9B..DEB5 (file $035E9B..035EB5). The scanner sets the flag at $7E:FA02+5*i before dispatch. The first car update reaches $82:F54D (file $01754D) with M8/X8, D at the 32-byte slot and DBR $86. CMP uses the integer word. Carry set, including equality, discards the body before any model or speed read. Unlike the Bee Blader body release, this branch jumps straight to $82:8398 without clearing the flag.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small-effect direct page | +$00 | 1 | Activity. Nonzero for normal dispatch, bit seven required for alternate dispatch. | `80:D363`, `80:D388`, `80:D38C` |
| Small-effect direct page | +$0A | 1 | Effect selector. Doubled as an eight-bit table displacement. | `80:D36B`, `80:D36D`, `80:D392` |
| Car direct page | +$01 | 1 | Zero means pending initial admission. Every later visit skips the player comparison. | `82:F54D`, `82:F54F`, `82:F560` |
| Car direct page | +$04 | 3 | 16.8 X coordinate in little-endian byte order. The player test and child origin use only the upper two bytes. | `82:F556`, `82:F5F4`, `82:8245`, `82:8259` |
| Car direct page | +$08 | 2 | Integer Y used for the camera and smoke offset. | `82:F601`, `82:80A1` |
| Car direct page | +$0B | 1 | Bits 0..2 choose priority and speed. Bits 4..5 select the model. Bits 3, 6 and 7 are not read by the two masks. | `82:F562`, `82:F564`, `82:F578`, `82:F57A` |
| Car direct page | +$0E | 1 | Zero after the expanded visibility check retires the effect. | `82:F5B5`, `82:80B1`, `82:80DD` |
| Car direct page | +$12 | 1 | Display selector $04 or $FE. A negative selector takes the alternate shared presentation group. | `82:F56A`, `82:80E1`, `82:80E5` |
| Car direct page | +$16 | 1 | Group $3A, $3B or $3C for the three observed models. Only masked $3C emits. | `82:F59A`, `82:F5A2`, `82:F5A4` |
| Car direct page | +$1A | 2 | Signed 8.8 horizontal velocity. All eight table entries move left. | `82:F574`, `82:8243` |
| ROM bank $86 | $DE9B | 3 | Observed model keys $39, $3A and $3B. The mask admits index three, whose address coincides with the next table's first byte. No placed car here uses it. | `82:F584`, `82:F567` |
| ROM bank $86 | $DE9E | 8 | One display byte per speed index. Indices 0..3 yield $04, 4..7 yield $FE. | `82:F567`, `82:F56A` |
| ROM bank $86 | $DEA6 | 16 | Signed words in subpixels per update, stride two. In index order they are -576, -512, -640, -768, -464, -512, -640 and -896. | `82:F56D`, `82:F571` |
| Low WRAM mirror | $0B9C | 1 | Clock byte, tested modulo eight rather than against car age. | `82:F5C1`, `82:F5C4` |
| Smoke record indexed by X | +$0B | 1 | Value $80. Its low seven bits select script zero. | `82:F5D8`, `81:F00E`, `81:F010` |
| Smoke record indexed by X | +$0C | 1 | Cleared as a byte. No parent address is written in the emission routine. | `82:F5DB` |
| Smoke record indexed by X | +$05 | 2 | Integer X from the pre-move car, 17 through 32 pixels to the right. | `82:F5F4`, `82:F5FB`, `82:F5FE` |
| Smoke record indexed by X | +$08 | 2 | Integer Y four through nineteen pixels above the pre-move car. | `82:F601`, `82:F604`, `82:F608`, `82:F60B` |
| Car direct page | +$0C | 2 | Scanner backlink. $80:DDA7 writes the low word of $7E:FA02+5*i. Direct retirement clears the words at +$00, +$02 and +$0E only. The flag and this backlink survive both car retirement branches. | `82:F55C`, `82:F5B9`, `82:8398` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F411` | `F0 F4` | `80` | `80:F4F0` | `80:D36F` | ID $21 uses a word in $80:F3CF. The alternate indexed call at $80:D396 reads this same slot. |
| `80:F3E1` | `84 F4` | `80` | `80:F484` | `80:D36F` | Small-effect ID nine dispatches through the same bank $80 pool table as the emitting car. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | The alternate pass updates only negative activity bytes. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Dispatch all nonzero activity bytes in pool order. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Present without running the controller. |
| `80:F4F1` | `4D F5 82` | encoded | `82:F54D` | `80:F4F0` | Dispatch selector $21 to the bank $82 car routine. |
| `82:F55D` | `98 83 82` | encoded | `82:8398` | `82:F55C` | Equality and a player farther right both immediately release the slot. |
| `82:F59F` | `07 8F 84` | encoded | `84:8F07` | `82:F59E` | Start selector zero. Initialization falls through to movement. |
| `82:F5AB` | `C1 F5` | `82` | `82:F5C1` | `82:F5AA` | Attempt smoke at the old integer position. |
| `82:F5AE` | `3E 82 82` | encoded | `82:823E` | `82:F5AD` | Integrate signed horizontal speed into the 16.8 position. |
| `82:F5B2` | `8F 80 82` | encoded | `82:808F` | `82:F5B1` | Test the moved car against the expanded camera rectangle. |
| `82:F5BA` | `98 83 82` | encoded | `82:8398` | `82:F5B9` | Release on a zero result even if smoke was just created. |
| `82:F5BE` | `EA 8E 84` | encoded | `84:8EEA` | `82:F5BD` | Tail-call the animation clock only on a surviving update. |
| `82:F5C9` | `D3 82 82` | encoded | `82:82D3` | `82:F5C8` | Find the first free 32-byte slot. The service returns M8/X16 and Z set on success. |
| `82:F5E1` | `86 90 84` | encoded | `84:9086` | `82:F5E0` | First draw. PHP and PLP in the generator preserve the caller's word widths. |
| `82:F5EB` | `86 90 84` | encoded | `84:9086` | `82:F5EA` | Make a separate draw for Y. |
| `80:F485` | `F1 EF 81` | encoded | `81:EFF1` | `80:F484` | Long-call the small-effect smoke handler. |
| `81:F013` | `07 8F 84` | encoded | `84:8F07` | `81:F012` | Initialize the selected script. |
| `82:F585` | `9B DE` | `86` | `86:DE9B` | `82:F584` | Three used object-set keys. Test the two-bit selector only for the three models actually placed. |
| `82:F568` | `9E DE` | `86` | `86:DE9E` | `82:F567` | Display priority by parameter & 7. Markers cover 1, 5 and 7. Controlled cases exercise 0, 2, 3, 4 and 6. |
| `82:F572` | `A6 DE` | `86` | `86:DEA6` | `82:F571` | Signed horizontal speed words. X8 is twice the low three bits. All eight verified with M16. Only three indexes are placed. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DE9B` | `035E9B` | `82:F584` | 3 | 1 | 1 | 3 | Three used object-set keys. Test the two-bit selector only for the three models actually placed. |
| `86:DE9E` | `035E9E` | `82:F567` | 8 | 1 | 1 | 8 | Display priority by parameter & 7. Markers cover 1, 5 and 7. Controlled cases exercise 0, 2, 3, 4 and 6. |
| `86:DEA6` | `035EA6` | `82:F571` | 8 | 2 | 2 | 16 | Signed horizontal speed words. X8 is twice the low three bits. All eight verified with M16. Only three indexes are placed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Gate the small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the small-effect pass selector.
80:D296   8   8   BEQ $80:D29D      ; Zero chooses the ordinary visitor.
80:D298   8   8   JSR $D380         ; The alternate pass updates only negative activity bytes.
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary visit.
```

### 80:D29D

Run the ordinary visitor.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Dispatch all nonzero activity bytes in pool order.
```

### 80:D35B

Ordinary small-effect slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928.
80:D360  16   8   TCD               ; D addresses the current record.
80:D361  16   8   SEP #$30          ; Force byte A and byte indexes for each dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip inactive records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear status bit seven before running the effect.
80:D36B   8   8   LDA $0A           ; Read the effect ID, local to this pool.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The doubled ID indexes two-byte words in program bank $80.
80:D372   8   8   REP #$21          ; Clear carry for the slot increment.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; The exclusive end $1D08 yields 31 slots.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate small-effect visitor.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Install D for this record.
80:D386  16   8   SEP #$30          ; Force M8/X8.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; A zero header skips the record.
80:D38C   8   8   BPL $80:D39B      ; Positive activity skips the controller, retaining a presentation-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit seven before dispatching a negative header.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative activity uses the same bank $80 table.
80:D399   8   8   BRA $80:D3A3      ; Skip the presentation-only path.
```

### 80:D39B

Optional presentation for positive activity.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Only a negative status byte reaches the presentation call.
80:D39F   8   8   JSL $8280B4       ; Present without running the controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance 32 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Visit the same 31 records as the ordinary pass.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4F0

Highway traffic bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4F0   8   8   JSL $82F54D       ; Dispatch selector $21 to the bank $82 car routine.
80:F4F4   8   8   RTS               ; Return to the small-effect loop.
```

### 82:F54D

Admit traffic once, before decoding the model.

```asm
; Source    M   X   Instruction       Interpretation
82:F54D   8   8   LDX $01           ; Load a byte phase with X8.
82:F54F   8   8   BNE $82:F5A2      ; Any nonzero phase bypasses the player test and initialization.
82:F551   8   8   REP #$20          ; Widen A only.
82:F553  16   8   LDA $0BAD
82:F556  16   8   CMP $05           ; Unsigned comparison of player integer X against the car's integer X.
82:F558  16   8   SEP #$20
82:F55A   8   8   BCC $82:F560      ; Preserve carry across SEP. Borrow admits the car.
82:F55C   8   8   JML $828398       ; Equality or a player farther right releases the slot through the common header clear. The marker remains claimed.
```

### 82:F560

Initialize model-independent motion and the two-bit model.

```asm
; Source    M   X   Instruction       Interpretation
82:F560   8   8   INC $01           ; Increment phase from zero to one.
82:F562   8   8   LDA $0B
82:F564   8   8   AND #$07          ; Extract index i = parameter AND 7.
82:F566   8   8   TAX
82:F567   8   8   LDA $DE9E,X       ; Read one of eight byte values in bank $86.
82:F56A   8   8   STA $12           ; Set the display ordering byte.
82:F56C   8   8   TXA
82:F56D   8   8   ASL A
82:F56E   8   8   TAX               ; Twice i selects a little-endian velocity word.
82:F56F   8   8   REP #$20
82:F571  16   8   LDA $DEA6,X       ; Read signed 8.8 velocity.
82:F574  16   8   STA $1A           ; Install X speed without resetting the stored coordinate fraction.
82:F576  16   8   SEP #$20
82:F578   8   8   LDA $0B
82:F57A   8   8   AND #$30          ; Keep bits four and five, independently of i.
82:F57C   8   8   LSR A
82:F57D   8   8   LSR A
82:F57E   8   8   LSR A
82:F57F   8   8   LSR A
82:F580   8   8   STA $0000         ; After four shifts cache the two-bit model number.
82:F583   8   8   TAX
82:F584   8   8   LDA $DE9B,X       ; Lookup the model's resource key. The observed indices are zero through two.
82:F587   8   8   TAX               ; Use that byte as an index in both runtime tables.
82:F588   8   8   LDA $7F8200,X
82:F58C   8   8   STA $18           ; Install the first lookup byte.
82:F58E   8   8   LDA $7F8300,X
82:F592   8   8   STA $11           ; Install the status byte from the parallel lookup.
82:F594   8   8   LDA #$3A
82:F596   8   8   CLC
82:F597   8   8   ADC $0000
82:F59A   8   8   STA $16           ; Assign group $3A plus the model number.
82:F59C   8   8   LDA #$00
82:F59E   8   8   JSL $848F07       ; Start selector zero. Initialization falls through to movement.
```

### 82:F5A2

Emit before moving and decide retirement after moving.

```asm
; Source    M   X   Instruction       Interpretation
82:F5A2   8   8   LDA $16
82:F5A4   8   8   AND #$7F          ; Ignore group bit seven.
82:F5A6   8   8   CMP #$3C
82:F5A8   8   8   BNE $82:F5AD      ; Only masked group $3C runs the exhaust test.
82:F5AA   8   8   JSR $F5C1         ; Attempt smoke at the old integer position.
82:F5AD   8   8   JSL $82823E       ; Integrate signed horizontal speed into the 16.8 position.
82:F5B1   8   8   JSL $82808F       ; Test the moved car against the expanded camera rectangle.
82:F5B5   8   8   LDA $0E
82:F5B7   8   8   BNE $82:F5BD      ; Nonzero presentation status permits animation.
82:F5B9   8   8   JML $828398       ; Release on a zero result, even after emitting smoke. This exit also leaves the placement flag set.
```

### 82:F5BD

Animation continuation.

```asm
; Source    M   X   Instruction       Interpretation
82:F5BD   8   8   JML $848EEA       ; Tail-call the animation clock only on a surviving update.
```

### 82:F5C1

Gate smoke by the shared clock.

```asm
; Source    M   X   Instruction       Interpretation
82:F5C1   8   8   LDA $0B9C
82:F5C4   8   8   AND #$07          ; Keep the low three clock bits.
82:F5C6   8   8   BNE $82:F610      ; Return with no draw or allocation on the other seven residues.
82:F5C8   8   8   JSL $8282D3       ; Find the first free 32-byte slot. The service returns M8/X16 and Z set on success.
```

### 82:F5CC

Commit a smoke child before consuming any random values.

```asm
; Source    M   X   Instruction       Interpretation
82:F5CC   8  16   BNE $82:F60E      ; Failure skips both random calls and every child write.
82:F5CE   8  16   INC $0000,X       ; Activate the first free record.
82:F5D1   8  16   LDA #$09
82:F5D3   8  16   STA $000A,X       ; Select small-effect ID nine.
82:F5D6   8  16   LDA #$80
82:F5D8   8  16   STA $000B,X       ; Set the parameter to $80.
82:F5DB   8  16   STZ $000C,X       ; Clear only the byte at +$0C. Offset $0D is not part of this store.
82:F5DE   8  16   REP #$20          ; Use word A for masking and position writes.
82:F5E0  16  16   JSL $849086       ; First draw. PHP and PLP in the generator preserve the caller's word widths.
82:F5E4  16  16   AND #$000F        ; Discard everything except the low nibble.
82:F5E7  16  16   STA $0000         ; Store the X variation.
82:F5EA  16  16   JSL $849086       ; Make a separate draw for Y.
82:F5EE  16  16   AND #$000F
82:F5F1  16  16   STA $0002         ; Save the second low nibble.
82:F5F4  16  16   LDA $05
82:F5F6  16  16   CLC
82:F5F7  16  16   ADC #$0011        ; Add 17 pixels to the car's old integer X.
82:F5FA  16  16   CLC
82:F5FB  16  16   ADC $0000
82:F5FE  16  16   STA $0005,X       ; Set child integer X from car X + 17..32, preserving the old fraction.
82:F601  16  16   LDA $08
82:F603  16  16   CLC
82:F604  16  16   ADC #$FFED        ; Add signed -19 pixels to old integer Y.
82:F607  16  16   CLC
82:F608  16  16   ADC $0002
82:F60B  16  16   STA $0008,X       ; Store child integer Y from car Y minus 4..19, leaving its fraction untouched.
82:F60E  16  16   SEP #$30          ; Restore M8/X8 on allocation failure or success.
```

### 82:F610

Return to car motion.

```asm
; Source    M   X   Instruction       Interpretation
82:F610   8   8   RTS               ; The clock skip arrives here already in byte mode.
```

### 82:808F

Expanded camera test used by traffic.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D         ; Subtract camera left in word arithmetic.
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Compare wrapped X plus 96 against 448.
82:809E  16   8   BCS $82:80AF      ; Reject equality and larger values before considering Y.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50         ; Subtract camera top.
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Compare wrapped Y plus 80 against 384.
82:80AD  16   8   BCC $82:80D9      ; Strictly smaller values take the presentation path.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Clear the full visibility byte on either rejection.
82:80B3   8   8   RTL
```

### 82:80D9

Admitted display path.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Start with status $81.
82:80DF   8   8   SEP #$30          ; Force byte widths before the priority switch.
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Use a nonnegative ordering byte directly.
82:80E5   8   8   LDX #$0A          ; Replace any negative byte, including $FE, with $0A.
82:80E7   8   8   JMP ($80EA,X)     ; Continue through the shared presentation table.
```

### 82:823E

Integrate the fractional byte and low integer byte together.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP               ; Preserve entry status.
82:823F   8   8   REP #$21          ; Widen A and clear carry.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the signed 8.8 word to the lower 16 position bits.
82:8245  16   8   STA $04           ; Commit both bytes while retaining carry.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B
82:824B   8   8   BMI $82:8255      ; Negative speeds take the sign-extension branch.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00
82:8251   8   8   STA $06           ; Store the upper byte for nonnegative speeds.
82:8253   8   8   PLP               ; Restore incoming flags.
```

### 82:8254

Nonnegative return.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; This path is not selected by any of the eight car velocities.
```

### 82:8255

Negative X velocity extension.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; Add $FF plus the lower-word carry to the highest coordinate byte.
82:8259   8   8   STA $06           ; Commit the integer X high byte.
82:825B   8   8   PLP               ; Restore entry status.
```

### 82:825C

Car movement return.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; Return at M8/X8 for the car.
```

### 82:82D3

Find the first free small-effect record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Select word widths.
82:82D5  16  16   LDX #$1928        ; Scan from $1928 regardless of the car slot.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero initial word goes to the shared success exit.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Test through $1CE8 inclusive.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Nonzero A on failure leaves Z clear, with the index still a word.
82:82EC   8  16   RTL
```

### 82:833B

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z, preserving the word index in X.
82:833D   8  16   RTL
```

### 80:F484

Child ID nine bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F484   8   8   JSL $81EFF1       ; Long-call the small-effect smoke handler.
80:F488   8   8   RTS
```

### 81:EFF1

Initial smoke parameter use.

```asm
; Source    M   X   Instruction       Interpretation
81:EFF1   8   8   LDA $01
81:EFF3   8   8   BNE $81:F03B      ; A running child skips setup.
81:EFF5   8   8   INC $01           ; Advance its phase.
81:EFF7   8   8   STZ $18           ; Reset resource byte.
81:EFF9   8   8   LDA $0BB9
81:EFFC   8   8   AND #$30
81:EFFE   8   8   ORA #$04
81:F000   8   8   STA $11           ; Install status based on player flags.
81:F002   8   8   LDA #$17
81:F004   8   8   STA $16           ; Set child group.
81:F006   8   8   LDA #$FF
81:F008   8   8   STA $12           ; Use negative display order.
81:F00A   8   8   LDA #$78
81:F00C   8   8   STA $1E           ; Set the child motion parameter.
81:F00E   8   8   LDA $0B
81:F010   8   8   AND #$7F          ; Mask off parameter bit seven. The car's $80 selects script zero.
81:F012   8   8   JSL $848F07       ; Initialize the selected script.
```

### 82:8398

Release a skipped or culled car.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and phase as a word.
82:839C  16   8   STZ $02           ; Clear the next two bytes.
82:839E  16   8   STZ $0E           ; Reset status and marker. Neither position word nor coordinate fraction is cleared.
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

## Sources

- `docs/parity/x1-intro/highway-cars.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/HighwayCar.cs`
- `XSharp/Engine/Entities/Effects/X1BossSmoke.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_x1_highway_emitters.py`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp.Enemies.X1/Module.cs`
- `tools/parity/native_traffic_reentry.py`

## Open questions

- These four type 1 records were decoded from the stage streams, not from an executed movie. Their model and speed combinations are compact at -2 pixels per update, standard at -2 and damaged at -3.5. No unplaced model is inferred from the two-bit mask.
- HighwayCar.OnThink and X1BossSmoke.EmitExhaust follow the first-update test, pre-move offsets and allocation-before-RNG order. The managed camera uses configurable dimensions while the ROM uses fixed bounds with 16-bit wrap. Negative or wrapped positions and a missing player could distinguish them.
- test_x1_highway_emitters.py uses the original camera walker, four markers and set zero metadata. A later $09/80 child reaches $81:EFF1 in the same ascending pass. An earlier free slot waits. At clock 8, seed $45F1 produces $D1C2 and $7537 and writes the integer pair (530,351) before the damaged car moves. No free slot means zero draws. The restricted pass can refresh visibility without advancing a positive activity byte.
- For event 2 at X=383, a rightward step from 95 to 96 or a leftward step from 384 to 383 reserves the car before testing player X. Rejection leaves the placement claimed through a step away and back. Holding the camera still also retires an accepted car after 192 or 49 calls respectively and leaves the flag set. An initially full pool instead leaves the marker free. Releasing its final slot permits admission on the next crossing. The controls move the player and camera directly and do not establish a normal route or a lifetime beyond the sampled interval.
- native_traffic_reentry.py measures event 2 against the historical HighwayCar callbacks on both edges. The recorded 18 pairs agree through first dispatch and removal. After equality rejection or normal expiration the repeat scan reclaims the managed slot while the cartridge leaves it free. Ten comparisons diverge at that checkpoint only. The eight active or capacity controls agree throughout. The exported prop_highway_car has Respawnable enabled and RetireForProximity marks an offscreen kill. The $86:DE9B..DEB5 layout and the eight-word speed vector have no verbatim copies in the approved X2 and X3 images. This does not exclude other encodings or similar behavior.
