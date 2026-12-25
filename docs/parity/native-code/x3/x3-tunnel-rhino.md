# X3 — Tunnel Rhino charge, drill allocation and impact velocity

Static analysis of the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC. The body integrates a charge before choosing wall contact or a world-X bit test. Braking reaches zero one update before the follow-up decision. Projectile $26 uses two distinct three-slot policies. Staggered shots reserve three before firing and attempt each slot independently. Spread shots stop on the first failed allocation and then reserve three regardless. Preserve byte-sized launch corrections, subpixel carry and signed rounding in XSharp. Body and drill state dispatches use 8-bit A and index registers as evidenced by immediate operands, state-byte loads and two-byte table strides. REP widens the allocator index or the arithmetic accumulator locally. SEP restores the byte widths on return. The external data references use bank $86 as identified in the existing review and checked against the local table contents.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tunnel Rhino direct page | +$03 | 1 | Even byte offset in the active action table. The same byte indexes distinct charge and firing tables. | `3F:E85D`, `3F:E8BA`, `3F:E8D9`, `3F:EA11`, `3F:EA8F` |
| Tunnel Rhino direct page | +$05 | 2 | Integer world X. Its low-byte bit 7 is the braking threshold, independent of the high byte. | `3F:E8C1`, `3F:E8C7`, `3F:EB30`, `3F:EB50`, `3F:EC6C` |
| Tunnel Rhino direct page | +$1A | 2 | Signed X velocity in 1/256 pixel per update. The charge starts at +1024 or -1024 and loses 64 units on each nonzero braking step. | `3F:EB40`, `3F:EB4E`, `3F:E8E5`, `3F:E8EF`, `3F:E8F7` |
| Tunnel Rhino direct page | +$2B | 1 | Contact bits. The body tests only mask $03 when charging or choosing a heading. | `3F:E89C`, `3F:EB27`, `3F:E90D` |
| Tunnel Rhino direct page | +$35 | 1 | Nonzero bypasses the brake latch and forces the contact test. Staggered fire completion increments it, wall impact clears it. | `3F:E890`, `3F:E8B6`, `3F:EA59` |
| Tunnel Rhino direct page | +$39 | 1 | Wall delay in action updates. Initialized to 60, decremented before testing for zero. | `3F:E8A4`, `3F:E910`, `3F:E902` |
| Tunnel Rhino direct page | +$3B | 1 | Optional brake latch from the low random bit. Reset on ineligible starts and after staggered fire. | `3F:EB60`, `3F:EB63`, `3F:E894`, `3F:EA5B` |
| Tunnel Rhino direct page | +$0F | 1 | Animation marker. Bit 7 completes a phase and bit 6 enables firing. A new substate prevents repeated firing on the same marker. | `3F:E87A`, `3F:EA29`, `3F:EA39`, `3F:EA42`, `3F:EA7A` |
| Tunnel Rhino direct page | +$3A | 1 | Descending projectile ordinal. Independent attempts consume the ordinal after the first two calls. The spread loop consumes it only on successful initialization. | `3F:EA0B`, `3F:EA32`, `3F:EA4B`, `3F:EA73`, `3F:EC10`, `3F:EC42` |
| Tunnel Rhino direct page | +$3D | 1 | Outstanding reservation count. Staggered fire writes three on preparation. Spread fire writes three after the loop. Child release decrements a nonzero count through its owner link. | `3F:EA0D`, `3F:EA85`, `3F:E8FE`, `08:AE06`, `08:AE0B` |
| Drill slot | +$0A | 1 | Projectile identifier $26. The dispatch stub calls bank $08. | `3F:EC51` |
| Drill slot | +$0B | 1 | Ordinal from 3 down to 1. Subtract one before indexing the launch tables. | `3F:EC12`, `3F:EC3F`, `08:AC37`, `08:AD70` |
| Drill slot | +$11 | 1 | Initial flags are (owner[+$11] OR owner[+$38]) + 2 modulo 256. Bit 6 controls directional offsets. | `3F:EC67`, `08:AC1D`, `08:AD7D`, `08:AD91` |
| Drill slot | +$38 | 2 | Address of the owner direct page captured with TDC. Release loads it as a 16-bit index to access owner +$3D. | `3F:EC76`, `3F:EC77`, `08:AE04`, `08:AE0B` |
| Drill slot | +$3C | 1 | Even byte offset of the drill mode. Zero selects staggered, two carry and four spread. The special teardown value six bypasses the table. | `3F:EC0D`, `3F:EC3A`, `08:ABDA`, `08:ABDF` |
| Drill direct page | +$01 | 1 | Lifecycle offset. New slots use zero, initialized slots use two, and owner release writes four. | `3F:EC54`, `08:AB9B`, `08:ABAE`, `08:AE12` |
| Drill direct page | +$03 | 1 | Even byte offset into the active mode subroutine table. The same offset can have different meanings in each mode. | `08:ABB2`, `08:ABEA`, `08:AC4C`, `08:AC83`, `08:ACCE`, `08:AD4C`, `08:ADC7`, `08:ADE6` |
| Drill direct page | +$05 | 2 | Integer X. The spread launch correction wraps the low byte alone. Its later spread displacement and the staggered launch displacement are full word additions. | `3F:EC35`, `08:AC2C`, `08:ADAD` |
| Drill direct page | +$08 | 2 | Integer Y. The staggered launch subtracts eight in byte arithmetic while the spread adds its signed displacement in word arithmetic. | `08:AC35`, `08:ADB5` |
| Drill direct page | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Staggered drift uses $0050 or $FF50. Spread impact replaces the full word. | `08:AC12`, `08:ACAA`, `08:ACBC`, `08:ACC4`, `08:ACCA`, `08:ADA0`, `08:AE56` |
| Drill direct page | +$1C | 2 | Signed vertical velocity in 1/256 pixel per update with positive values upward. The staggered high byte is cleared on transition to flight. | `08:AC14`, `08:AC48`, `08:AC7F`, `08:ADA5`, `08:AE65` |
| Drill direct page | +$1F | 1 | Signed staggered acceleration. The word read masks out the adjacent byte, then explicitly sign extends the remaining byte. | `08:AC7D`, `08:AC9A`, `08:AC9C`, `08:ACA4` |
| Drill direct page | +$3A | 1 | Ordinary launch delay, then a wrapping post-impact counter. Set to zero on contact in both movement modes. | `08:AC43`, `08:AC6D`, `08:ACD0`, `08:ACEA`, `08:ADE8`, `08:ADFF` |
| Drill direct page | +$3B | 1 | Number of remaining vertical separation updates. The middle drill starts at zero. | `08:AC3E`, `08:AC61`, `08:AC65` |
| Data bank $86 | +$EFDA | 4 | Pair of signed little-endian horizontal pixel offsets -46 and +46 indexed by zero or two from facing bit 6. | `08:AC26` |
| Data bank $86 | +$EFDE | 3 | Separation ticks per ordinal minus one, in order 16, 16, 0. | `08:AC3B` |
| Data bank $86 | +$EFE1 | 3 | Stationary ticks per ordinal minus one, in order 96, 96, 160. | `08:AC40` |
| Data bank $86 | +$EFE4 | 3 | Signed whole-pixel upward velocities by ordinal minus one, in order -1, +1, 0. | `08:AC45` |
| Drill direct page | +$0E | 1 | A zero value after drift integration routes either mode into owner release. The origin of this flag is outside the reviewed code. | `08:ACD7`, `08:ADEF` |
| Drill direct page | +$2B | 1 | Both drill modes test the full byte for nonzero contact after integration. | `08:ACB6`, `08:ADDD` |
| Data bank $86 | +$EFD6 | 4 | Byte offsets $20, $10, $70, $60 into the velocity table. Rows zero and three are the two headings of ordinal one. Ordinals two and three select rows one and two. | `08:AD93`, `08:AE37` |
| Data bank $86 | +$EFE7 | 16 | Four signed (X,Y) integer displacement pairs with four-byte stride. In order these are (40,-8), (14,-24), (-18,-24), (-40,-8). The Y component is at row +2. | `08:ADA7`, `08:ADAF` |
| Data bank $86 | +$E1AE | 4 | Signed little-endian velocity pair (512, 0) in 1/256 pixel per update. The second word uses positive-up Y. Launch and contact both fetch this row from $E18E plus the selected byte offset. | `08:AD9D`, `08:ADA2`, `08:AE3D`, `08:AE42` |
| Data bank $86 | +$E19E | 4 | Signed little-endian velocity pair (361, 361) in 1/256 pixel per update. The second word uses positive-up Y. Launch and contact both fetch this row from $E18E plus the selected byte offset. | `08:AD9D`, `08:ADA2`, `08:AE3D`, `08:AE42` |
| Data bank $86 | +$E1FE | 4 | Signed little-endian velocity pair (-361, 361) in 1/256 pixel per update. The second word uses positive-up Y. Launch and contact both fetch this row from $E18E plus the selected byte offset. | `08:AD9D`, `08:ADA2`, `08:AE3D`, `08:AE42` |
| Data bank $86 | +$E1EE | 4 | Signed little-endian velocity pair (-512, 0) in 1/256 pixel per update. The second word uses positive-up Y. Launch and contact both fetch this row from $E18E plus the selected byte offset. | `08:AD9D`, `08:ADA2`, `08:AE3D`, `08:AE42` |
| Moving actor direct page | +$04 | 3 | World X with the fractional byte first, followed by the little-endian integer word. The horizontal helper updates the low word and propagates sign and carry to byte three. | `02:D7F6`, `02:D7FA`, `02:D802`, `02:D806`, `02:D80A`, `02:D80E` |
| Moving actor direct page | +$07 | 3 | World Y with one fractional byte and two integer bytes. The integrator subtracts positive-up velocity and propagates the borrow. | `02:D7A7`, `02:D7AB`, `02:D7B9`, `02:D7BE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E862` | `6C E8` | `3F` | `3F:E86C` | `3F:E85F` | Offset $00 in the program-bank word table selects charge setup. |
| `3F:E864` | `7A E8` | `3F` | `3F:E87A` | `3F:E85F` | Offset $02 in the program-bank word table selects windup completion. |
| `3F:E866` | `89 E8` | `3F` | `3F:E889` | `3F:E85F` | Offset $04 in the program-bank word table selects horizontal charge. |
| `3F:E868` | `DC E8` | `3F` | `3F:E8DC` | `3F:E85F` | Offset $06 in the program-bank word table selects braking. |
| `3F:E86A` | `10 E9` | `3F` | `3F:E910` | `3F:E85F` | Offset $08 in the program-bank word table selects wall recovery. |
| `3F:E86D` | `27 EB` | `3F` | `3F:EB27` | `3F:E86C` | Same-bank setup helper used by charge entry. |
| `3F:E88A` | `F3 D7 02` | encoded | `02:D7F3` | `3F:E889` | Long call to the horizontal fixed-point integrator. |
| `3F:E9F9` | `05 EA` | `3F` | `3F:EA05` | `3F:E9F6` | Offset $00 in the program-bank word table selects preparation. |
| `3F:E9FB` | `1A EA` | `3F` | `3F:EA1A` | `3F:E9F6` | Offset $02 in the program-bank word table selects windup end. |
| `3F:E9FD` | `29 EA` | `3F` | `3F:EA29` | `3F:E9F6` | Offset $04 in the program-bank word table selects the first shot. |
| `3F:E9FF` | `39 EA` | `3F` | `3F:EA39` | `3F:E9F6` | Offset $06 in the program-bank word table selects the first end marker. |
| `3F:EA01` | `42 EA` | `3F` | `3F:EA42` | `3F:E9F6` | Offset $08 in the program-bank word table selects the paired shots. |
| `3F:EA03` | `55 EA` | `3F` | `3F:EA55` | `3F:E9F6` | Offset $0A in the program-bank word table selects the final end marker. |
| `3F:EA67` | `6D EA` | `3F` | `3F:EA6D` | `3F:EA64` | Offset $00 in the program-bank word table selects spread setup. |
| `3F:EA69` | `7A EA` | `3F` | `3F:EA7A` | `3F:EA64` | Offset $02 in the program-bank word table selects the spread fire marker. |
| `3F:EA6B` | `92 EA` | `3F` | `3F:EA92` | `3F:EA64` | Offset $04 in the program-bank word table selects the spread completion wait. |
| `3F:EA30` | `02 EC` | `3F` | `3F:EC02` | `3F:EA2F` | Attempt a single staggered drill through a same-bank call. |
| `3F:EA81` | `1A EC` | `3F` | `3F:EC1A` | `3F:EA80` | Enter the same-bank spread allocator loop. |
| `3F:EC1D` | `DE D8 02` | encoded | `02:D8DE` | `3F:EC1C` | Projectile slot allocation with a 16-bit returned X. |
| `3F:EC23` | `48 EC` | `3F` | `3F:EC48` | `3F:EC22` | Initialize the slot selected by X while D still denotes the body. |
| `00:F9F8` | `9B AB 08` | encoded | `08:AB9B` | `00:F9F7` | Bank-$08 projectile dispatch reached by the $26 stub. |
| `08:ABA0` | `AC AB` | `08` | `08:ABAC` | `08:AB9D` | Offset $00 in the program-bank word table selects initialization. |
| `08:ABA2` | `CF AB` | `08` | `08:ABCF` | `08:AB9D` | Offset $02 in the program-bank word table selects active movement. |
| `08:ABA4` | `15 AE` | `08` | `08:AE15` | `08:AB9D` | Offset $04 in the program-bank word table selects retirement. |
| `08:ABE4` | `EA AB` | `08` | `08:ABEA` | `08:ABE1` | Offset $00 in the program-bank word table selects staggered drills. |
| `08:ABE6` | `ED AC` | `08` | `08:ACED` | `08:ABE1` | Offset $02 in the program-bank word table selects the carry drill. |
| `08:ABE8` | `4C AD` | `08` | `08:AD4C` | `08:ABE1` | Offset $04 in the program-bank word table selects the spread. |
| `08:AC08` | `10 AC` | `08` | `08:AC10` | `08:ABEC` | Offset $00 in the program-bank word table selects staggered launch. |
| `08:AC0A` | `61 AC` | `08` | `08:AC61` | `08:ABEC` | Offset $02 in the program-bank word table selects separation and delay. |
| `08:AC0C` | `8C AC` | `08` | `08:AC8C` | `08:ABEC` | Offset $04 in the program-bank word table selects accelerated flight. |
| `08:AC0E` | `D3 AC` | `08` | `08:ACD3` | `08:ABEC` | Offset $06 in the program-bank word table selects post-contact drift. |
| `08:AC68` | `8E D7 02` | encoded | `02:D78E` | `08:AC67` | Long call to the two-axis fixed-point integrator during separation. |
| `08:ACAD` | `F3 D7 02` | encoded | `02:D7F3` | `08:ACAC` | Long call to the X-only integrator after acceleration. |
| `08:AD6A` | `70 AD` | `08` | `08:AD70` | `08:AD4E` | Offset $00 in the program-bank word table selects spread launch. |
| `08:AD6C` | `D5 AD` | `08` | `08:ADD5` | `08:AD4E` | Offset $02 in the program-bank word table selects spread flight. |
| `08:AD6E` | `EB AD` | `08` | `08:ADEB` | `08:AD4E` | Offset $04 in the program-bank word table selects spread drift. |
| `08:ADE2` | `2A AE` | `08` | `08:AE2A` | `08:ADE1` | The first contact reloads the vector and quarters it before drift. |
| `08:AD64` | `02 AE` | `08` | `08:AE02` | `08:AD63` | Spread removal uses the same reservation release as staggered removal. |
| `08:AC02` | `02 AE` | `08` | `08:AE02` | `08:AC01` | Staggered removal accesses the shared owner release routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E85D

Dispatch the body charge.

```asm
; Source    M   X   Instruction       Interpretation
3F:E85D   8   8   LDX $03           ; Use the stored byte offset directly.
3F:E85F   8   8   JMP ($E862,X)     ; Read one of five bank-$3F words at $E862.
```

### 3F:E86C

Choose a heading and start the windup.

```asm
; Source    M   X   Instruction       Interpretation
3F:E86C   8   8   JSR $EB27         ; Calculate signed speed and whether this run can brake.
3F:E86F   8   8   LDA #$02
3F:E871   8   8   STA $03           ; Continue at offset $02.
3F:E873   8   8   LDA #$01
3F:E875   8   8   JSL $04B967       ; Select animation 1.
3F:E879   8   8   RTS
```

### 3F:E87A

Wait for the windup marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:E87A   8   8   LDA $0F
3F:E87C   8   8   BPL $3F:E888      ; Bit 7 clear keeps the current substate.
3F:E87E   8   8   LDA #$04
3F:E880   8   8   STA $03           ; Advance to offset $04.
3F:E882   8   8   LDA #$02
3F:E884   8   8   JSL $04B967       ; Select animation 2.
3F:E888   8   8   RTS
```

### 3F:E889

Move first, then choose a brake test or contact query.

```asm
; Source    M   X   Instruction       Interpretation
3F:E889   8   8   JSL $02D7F3       ; Advance X only. The vertical speed is untouched.
3F:E88D   8   8   JSR $EC7D         ; Run the shared local charge helper before branching.
3F:E890   8   8   LDA $35
3F:E892   8   8   BNE $3F:E898      ; A nonzero override forces contact handling.
3F:E894   8   8   LDA $3B
3F:E896   8   8   BNE $3F:E8BD      ; A pending brake bypasses this wall query.
3F:E898   8   8   JSL $04C0F7       ; Refresh contact flags.
3F:E89C   8   8   LDA $2B
3F:E89E   8   8   BIT #$03
3F:E8A0   8   8   BEQ $3F:E8DB      ; Return unless at least one of the two low bits is set.
3F:E8A2   8   8   LDA #$3C
3F:E8A4   8   8   STA $39           ; Arm 60 decrements.
3F:E8A6   8   8   LDA #$32
3F:E8A8   8   8   LDX #$02
3F:E8AA   8   8   LDY #$01
3F:E8AC   8   8   JSL $04D580       ; Invoke the impact helper with A=$32, X=2 and Y=1.
3F:E8B0   8   8   LDA #$49
3F:E8B2   8   8   JSL $01802B       ; Submit the impact cue.
3F:E8B6   8   8   STZ $35           ; Clear the override.
3F:E8B8   8   8   LDA #$08
3F:E8BA   8   8   STA $03           ; Enter wall recovery.
3F:E8BC   8   8   RTS
```

### 3F:E8BD

Test the velocity sign against the current X low byte.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8BD   8   8   LDA $1B
3F:E8BF   8   8   BPL $3F:E8C7      ; A nonnegative X speed uses the opposite test.
3F:E8C1   8   8   LDA $05
3F:E8C3   8   8   BMI $3F:E8DB      ; Leftward travel continues while bit 7 of X is set.
3F:E8C5   8   8   BRA $3F:E8CB      ; Start braking once the bit clears.
```

### 3F:E8C7

Begin braking on the far half of the X low-byte range.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8C7   8   8   LDA $05
3F:E8C9   8   8   BPL $3F:E8DB      ; Rightward travel continues until bit 7 is set.
3F:E8CB   8   8   LDA #$05
3F:E8CD   8   8   JSL $04B967       ; Select animation 5.
3F:E8D1   8   8   LDA #$72
3F:E8D3   8   8   JSL $018000       ; Submit the transition cue.
3F:E8D7   8   8   LDA #$06
3F:E8D9   8   8   STA $03           ; Offset $06 enters deceleration on the next dispatch.
3F:E8DB   8   8   RTS
```

### 3F:E8DC

Integrate at the old speed, then reduce its magnitude.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8DC   8   8   JSL $02D7F3       ; Advance X before the zero test.
3F:E8E0   8   8   JSR $EC7D         ; Reuse the running helper.
3F:E8E3   8   8   REP #$20          ; Widen A to read both speed bytes.
3F:E8E5  16   8   LDA $1A
3F:E8E7  16   8   BEQ $3F:E8FC      ; Only a speed already equal to zero selects the follow-up.
3F:E8E9  16   8   BMI $3F:E8F3      ; Negative values must increase toward zero.
3F:E8EB  16   8   SEC
3F:E8EC  16   8   SBC #$0040        ; Subtract 64 units of 1/256 pixel.
3F:E8EF  16   8   STA $1A
3F:E8F1  16   8   BRA $3F:E8F9      ; Restore byte width without rechecking the new speed.
```

### 3F:E8F3

Apply the negative-speed step and restore A.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8F3  16   8   CLC
3F:E8F4  16   8   ADC #$0040        ; Add 64 subpixels per update to a negative velocity.
3F:E8F7  16   8   STA $1A
3F:E8F9  16   8   SEP #$20          ; Both signs converge on this width reset.
3F:E8FB   8   8   RTS
```

### 3F:E8FC

Choose the follow-up at rest.

```asm
; Source    M   X   Instruction       Interpretation
3F:E8FC  16   8   SEP #$20          ; The zero branch arrives with a word accumulator.
3F:E8FE   8   8   LDA $3D
3F:E900   8   8   BEQ $3F:E907      ; A zero reservation count allows the action change.
3F:E902   8   8   STZ $39           ; Clear the timer before calling the shared decision path.
3F:E904   8   8   JMP $EB94         ; Tail-jump with outstanding drill reservations.
```

### 3F:E907

Prepare the staggered drill action.

```asm
; Source    M   X   Instruction       Interpretation
3F:E907   8   8   LDA #$06
3F:E909   8   8   STA $02           ; Write action offset $06.
3F:E90B   8   8   STZ $03           ; Restart its local state at zero.
3F:E90D   8   8   STZ $2B           ; Discard prior contact bits.
3F:E90F   8   8   RTS
```

### 3F:E910

Decrement the wall delay and process recovery.

```asm
; Source    M   X   Instruction       Interpretation
3F:E910   8   8   DEC $39
3F:E912   8   8   BNE $3F:E923      ; Any nonzero remainder uses the waiting path.
3F:E914   8   8   LDA $36
3F:E916   8   8   BEQ $3F:E91E      ; Skip the conditional helper when the flag is clear.
3F:E918   8   8   STZ $36
3F:E91A   8   8   JSL $04D1EF       ; Call after clearing the flag.
3F:E91E   8   8   STZ $36
3F:E920   8   8   JMP $EB94         ; Transfer to the common decision routine.
```

### 3F:E923

Continue wall recovery.

```asm
; Source    M   X   Instruction       Interpretation
3F:E923   8   8   JMP $EB66         ; Take the separate nonzero-timer path.
```

### 3F:EB27

Resolve facing on wall contact.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB27   8   8   LDA $2B
3F:EB29   8   8   BIT #$03
3F:EB2B   8   8   BEQ $3F:EB3C      ; No lateral contact delegates facing to the shared helper.
3F:EB2D   8   8   LDA $11
3F:EB2F   8   8   ASL A
3F:EB30   8   8   EOR $05           ; Compare shifted facing bit 6 with world X bit 7.
3F:EB32   8   8   BMI $3F:EB40      ; Different bits keep the current heading.
3F:EB34   8   8   LDA $11
3F:EB36   8   8   EOR #$40
3F:EB38   8   8   STA $11           ; Matching bits invert facing.
3F:EB3A   8   8   BRA $3F:EB40      ; Proceed directly to speed selection.
```

### 3F:EB3C

Choose the positive speed branch.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB3C   8   8   JSL $02E13F       ; Resolve the heading without wall contact.
3F:EB40   8   8   STZ $1A           ; Clear the fractional velocity byte.
3F:EB42   8   8   LDA $11
3F:EB44   8   8   BIT #$40
3F:EB46   8   8   BEQ $3F:EB4C      ; A clear facing bit selects the negative speed.
3F:EB48   8   8   LDA #$04
3F:EB4A   8   8   BRA $3F:EB4E      ; Use high byte $04 for +4 pixels per update.
```

### 3F:EB4C

Gate a random brake by starting half and prior latch.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB4C   8   8   LDA #$FC          ; High byte $FC encodes -4 pixels per update.
3F:EB4E   8   8   STA $1B           ; Both headings write the integral velocity byte.
3F:EB50   8   8   EOR $05
3F:EB52   8   8   BIT #$80
3F:EB54   8   8   BNE $3F:EB63      ; Different speed-sign and X bit 7 clear the brake latch.
3F:EB56   8   8   LDA $3B
3F:EB58   8   8   BNE $3F:EB63      ; An existing latch also prevents a new draw.
3F:EB5A   8   8   JSL $04BE35       ; Draw only on the eligible starting half.
3F:EB5E   8   8   AND #$01
3F:EB60   8   8   STA $3B           ; Store only the low bit of the result.
3F:EB62   8   8   RTS
```

### 3F:EB63

Disable the brake on the ineligible path.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB63   8   8   STZ $3B           ; Clear the latch before returning.
3F:EB65   8   8   RTS
```

### 3F:E9F4

Dispatch staggered fire by its local state.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9F4   8   8   LDX $03
3F:E9F6   8   8   JMP ($E9F9,X)     ; Six words at $E9F9 are indexed by even state values.
```

### 3F:EA05

Reserve the entire staggered volley before firing.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA05   8   8   JSL $02E13F       ; Resolve facing.
3F:EA09   8   8   LDA #$03
3F:EA0B   8   8   STA $3A           ; Set the first drill ordinal to three.
3F:EA0D   8   8   STA $3D           ; Reserve all three counts before any slot request.
3F:EA0F   8   8   LDA #$02
3F:EA11   8   8   STA $03           ; Enter the windup wait.
3F:EA13   8   8   LDA #$06
3F:EA15   8   8   JSL $04B967       ; Select animation 6.
3F:EA19   8   8   RTS
```

### 3F:EA1A

Advance to the firing animation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA1A   8   8   LDA $0F
3F:EA1C   8   8   BPL $3F:EA28      ; Wait for bit 7 of the marker.
3F:EA1E   8   8   LDA #$04
3F:EA20   8   8   STA $03           ; Set the state for the first fire marker.
3F:EA22   8   8   LDA #$07
3F:EA24   8   8   JSL $04B967       ; Select animation 7.
3F:EA28   8   8   RTS
```

### 3F:EA29

Attempt the middle drill on the first fire marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA29   8   8   LDA $0F
3F:EA2B   8   8   BIT #$40
3F:EA2D   8   8   BEQ $3F:EA38      ; Without marker bit 6, return.
3F:EA2F   8   8   JSR $EC02         ; Attempt ordinal 3 once.
3F:EA32   8   8   DEC $3A           ; Decrease the ordinal even if no slot was available.
3F:EA34   8   8   LDA #$06
3F:EA36   8   8   STA $03           ; Wait for the end marker.
3F:EA38   8   8   RTS
```

### 3F:EA39

Separate the two fire markers.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA39   8   8   LDA $0F
3F:EA3B   8   8   BPL $3F:EA41      ; Remain here until bit 7 is set.
3F:EA3D   8   8   LDA #$08
3F:EA3F   8   8   STA $03           ; Enable the paired shots.
3F:EA41   8   8   RTS
```

### 3F:EA42

Attempt the two outer drills on one marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA42   8   8   LDA $0F
3F:EA44   8   8   BIT #$40
3F:EA46   8   8   BEQ $3F:EA54      ; Require marker bit 6.
3F:EA48   8   8   JSR $EC02         ; Attempt ordinal 2.
3F:EA4B   8   8   DEC $3A           ; Advance to ordinal 1 even on failure.
3F:EA4D   8   8   JSR $EC02         ; Attempt the last slot independently.
3F:EA50   8   8   LDA #$0A
3F:EA52   8   8   STA $03           ; Enter the completion wait.
3F:EA54   8   8   RTS
```

### 3F:EA55

Release the firing action.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA55   8   8   LDA $0F
3F:EA57   8   8   BPL $3F:EA41      ; Stay in this state while marker bit 7 is clear.
3F:EA59   8   8   INC $35           ; Set up forced wall handling for the next charge.
3F:EA5B   8   8   STZ $3B           ; Remove the brake request.
3F:EA5D   8   8   STZ $03
3F:EA5F   8   8   STZ $02           ; Reset the body action after clearing its substate.
3F:EA61   8   8   RTS
```

### 3F:EA62

Dispatch spread fire.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA62   8   8   LDX $03
3F:EA64   8   8   JMP ($EA67,X)     ; The spread uses a different three-word table.
```

### 3F:EA6D

Prepare the spread ordinal.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA6D   8   8   JSL $02E13F       ; Resolve heading.
3F:EA71   8   8   LDA #$03
3F:EA73   8   8   STA $3A           ; Start the descending allocation loop at three.
3F:EA75   8   8   LDA #$02
3F:EA77   8   8   STA $03           ; Wait for the fire marker.
3F:EA79   8   8   RTS
```

### 3F:EA7A

Attempt the spread and reserve three on return.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA7A   8   8   LDA $0F
3F:EA7C   8   8   BIT #$40
3F:EA7E   8   8   BEQ $3F:EA91      ; Wait for marker bit 6.
3F:EA80   8   8   JSR $EC1A         ; Try the entire descending sequence in one call.
3F:EA83   8   8   LDA #$03
3F:EA85   8   8   STA $3D           ; Always write three regardless of how many attempts succeeded.
3F:EA87   8   8   LDA #$70
3F:EA89   8   8   JSL $01802B       ; Submit the spread cue.
3F:EA8D   8   8   LDA #$04
3F:EA8F   8   8   STA $03           ; Enter the final wait.
3F:EA91   8   8   RTS
```

### 3F:EA92

Wait for spread completion.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA92   8   8   LDA $0F
3F:EA94   8   8   BPL $3F:EA99      ; A nonnegative marker branches to the return.
3F:EA96   8   8   JMP $EB94         ; Bit 7 transfers to the shared decision path.
```

### 3F:EA99

Return while waiting.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA99   8   8   RTS               ; No change to the reservation count.
```

### 3F:EC02

Allocate one staggered shot.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC02   8   8   REP #$10          ; Widen X for the returned slot address.
3F:EC04   8  16   JSL $02D8DE       ; Request a free projectile.
3F:EC08   8  16   BNE $3F:EBFF      ; Failure returns through the shared width reset.
3F:EC0A   8  16   JSR $EC48         ; Copy owner data into the slot.
3F:EC0D   8  16   STZ $003C,X       ; Mode zero selects staggered flight.
3F:EC10   8  16   LDA $3A
3F:EC12   8  16   STA $000B,X       ; Copy the current ordinal to the child.
3F:EC15   8  16   BRA $3F:EBFF      ; Leave decrementing the ordinal to the caller.
```

### 3F:EC1A

Allocate one spread child before deciding whether to loop.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC1A   8   8   REP #$10          ; Enable word index registers.
3F:EC1C   8  16   JSL $02D8DE       ; Request a free slot.
3F:EC20   8  16   BNE $3F:EBFF      ; Exit the loop at the first failure.
3F:EC22   8  16   JSR $EC48         ; Initialize the common fields.
3F:EC25   8  16   LDA $11
3F:EC27   8  16   BIT #$40
3F:EC29   8  16   BEQ $3F:EC2F      ; Facing clear uses the negative launch correction.
3F:EC2B   8  16   LDA #$04
3F:EC2D   8  16   BRA $3F:EC31      ; Facing set uses +4.
```

### 3F:EC2F

Apply the spawn correction and advance the spread loop.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC2F   8  16   LDA #$FC          ; Use $FC for a -4 correction.
3F:EC31   8  16   CLC
3F:EC32   8  16   ADC $0005,X       ; Only the low byte of integer X participates. Carry is discarded.
3F:EC35   8  16   STA $0005,X
3F:EC38   8  16   LDA #$04
3F:EC3A   8  16   STA $003C,X       ; Mode $04 selects spread motion.
3F:EC3D   8  16   LDA $3A
3F:EC3F   8  16   STA $000B,X       ; Save the ordinal before decrementing.
3F:EC42   8  16   DEC $3A           ; Only a successful allocation consumes an ordinal here.
3F:EC44   8  16   BNE $3F:EC1A      ; Retry for the remaining ordinals.
3F:EC46   8  16   BRA $3F:EBFF      ; Route success through the same width reset as failure.
```

### 3F:EBFF

Restore byte-width registers for the body.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBFF   8  16   SEP #$30          ; Both allocator paths use SEP #$30. The unrelated carry path can also enter with M=16.
3F:EC01   8   8   RTS
```

### 3F:EC48

Seed the common projectile slot while preserving the owner direct page.

```asm
; Source    M   X   Instruction       Interpretation
3F:EC48   8  16   REP #$10          ; Keep the slot index wide.
3F:EC4A   8  16   LDA #$41
3F:EC4C   8  16   STA $0000,X       ; Install the slot header byte $41.
3F:EC4F   8  16   LDA #$26
3F:EC51   8  16   STA $000A,X       ; Identify projectile $26.
3F:EC54   8  16   STZ $0001,X       ; Initialization is deferred to the projectile dispatcher.
3F:EC57   8  16   LDA $18
3F:EC59   8  16   STA $0018,X       ; Copy the owner byte at +$18.
3F:EC5C   8  16   LDA $16
3F:EC5E   8  16   STA $0016,X       ; Copy the owner byte at +$16.
3F:EC61   8  16   LDA $11
3F:EC63   8  16   ORA $38           ; Combine the owner flags with its +$38 byte.
3F:EC65   8  16   INC A
3F:EC66   8  16   INC A
3F:EC67   8  16   STA $0011,X       ; Store the combined byte after adding two modulo 256.
3F:EC6A   8  16   REP #$20          ; Use word loads for integer coordinates and the link.
3F:EC6C  16  16   LDA $05
3F:EC6E  16  16   STA $0005,X       ; Copy integer X without the fractional byte.
3F:EC71  16  16   LDA $08
3F:EC73  16  16   STA $0008,X       ; Copy integer Y.
3F:EC76  16  16   TDC               ; Transfer the owner direct-page register to A.
3F:EC77  16  16   STA $0038,X       ; Store the 16-bit owner address in the child.
3F:EC7A  16  16   SEP #$20          ; Restore byte A while retaining the word slot index.
3F:EC7C   8  16   RTS
```

### 00:F9F7

Bridge from the projectile dispatch stub to the bank-$08 implementation.

```asm
; Source    M   X   Instruction       Interpretation
00:F9F7   8   8   JSL $08AB9B       ; The projectile $26 entry calls the drill routine long and returns near.
00:F9FB   8   8   RTS
```

### 08:AB9B

Select the current projectile lifecycle phase.

```asm
; Source    M   X   Instruction       Interpretation
08:AB9B   8   8   LDX $01           ; Load the even phase byte.
08:AB9D   8   8   JMP ($ABA0,X)     ; Use the bank-$08 word table at $ABA0.
```

### 08:ABAC

Initialize without executing any movement.

```asm
; Source    M   X   Instruction       Interpretation
08:ABAC   8   8   LDA #$02
08:ABAE   8   8   STA $01           ; Select active processing on the next dispatch.
08:ABB0   8   8   STZ $02           ; Clear the local action.
08:ABB2   8   8   STZ $03           ; Start movement at substate zero.
08:ABB4   8   8   LDA #$0D
08:ABB6   8   8   STA $28           ; Install the initial +$28 value.
08:ABB8   8   8   RTL
```

### 08:ABCF

Check the global teardown condition before mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:ABCF   8   8   LDA $1F54
08:ABD2   8   8   CMP #$04
08:ABD4   8   8   BNE $08:ABDF      ; Values other than four permit normal dispatch.
08:ABD6   8   8   STA $01           ; Reuse the compared value as the retirement phase.
08:ABD8   8   8   LDA #$06
08:ABDA   8   8   STA $3C           ; Write special mode six without indexing the three-entry mode table.
08:ABDC   8   8   JMP $AE15         ; Jump directly to retirement.
```

### 08:ABDF

Select the projectile family.

```asm
; Source    M   X   Instruction       Interpretation
08:ABDF   8   8   LDX $3C
08:ABE1   8   8   JMP ($ABE4,X)     ; Use the mode as an even byte displacement.
```

### 08:ABEA

Dispatch staggered motion before testing for removal.

```asm
; Source    M   X   Instruction       Interpretation
08:ABEA   8   8   LDX $03
08:ABEC   8   8   JSR ($AC08,X)     ; Call the substate at offset 0, 2, 4 or 6.
08:ABEF   8   8   JSL $04CB74       ; Test removal after the movement routine returns.
08:ABF3   8   8   BMI $08:AC01      ; Negative result enters owner release.
08:ABF5   8   8   JSL $04CB31       ; Run the first shared post-motion helper.
08:ABF9   8   8   JSL $02D636       ; Run the second shared helper.
08:ABFD   8   8   JML $04B94A       ; Tail-call the animation update.
```

### 08:AC01

Release a staggered child on the negative helper result.

```asm
; Source    M   X   Instruction       Interpretation
08:AC01   8   8   JSR $AE02         ; Notify the owner first.
08:AC04   8   8   JML $04D6E0       ; Continue into shared cleanup.
```

### 08:AC10

Place a staggered drill and load its ordinal-dependent counters.

```asm
; Source    M   X   Instruction       Interpretation
08:AC10   8   8   REP #$20          ; Widen A only. Index registers remain bytes.
08:AC12  16   8   STZ $1A           ; Zero both horizontal velocity bytes.
08:AC14  16   8   STZ $1C           ; Zero both vertical velocity bytes.
08:AC16  16   8   LDA #$EFC2
08:AC19  16   8   STA $20           ; Install the $EFC2 word.
08:AC1B  16   8   LDY #$00
08:AC1D  16   8   LDA $11
08:AC1F  16   8   BIT #$0040
08:AC22  16   8   BEQ $08:AC26      ; Choose displacement index zero when facing is clear.
08:AC24  16   8   LDY #$02          ; Otherwise skip one word.
08:AC26  16   8   LDA $EFDA,Y       ; $86:EFDA holds -46 and +46 pixels.
08:AC29  16   8   CLC
08:AC2A  16   8   ADC $05
08:AC2C  16   8   STA $05           ; Write full integer X, preserving carry across its low byte.
08:AC2E  16   8   SEP #$20          ; Switch to byte operations for the Y displacement and tables.
08:AC30   8   8   LDA $08
08:AC32   8   8   SEC
08:AC33   8   8   SBC #$08
08:AC35   8   8   STA $08           ; Subtract eight from integer Y low only, without propagating borrow.
08:AC37   8   8   LDA $0B
08:AC39   8   8   DEC A             ; Ordinals 1, 2 and 3 map to indices 0, 1 and 2.
08:AC3A   8   8   TAX
08:AC3B   8   8   LDA $EFDE,X       ; $86:EFDE supplies 16, 16 and 0 separation updates.
08:AC3E   8   8   STA $3B
08:AC40   8   8   LDA $EFE1,X       ; $86:EFE1 supplies 96, 96 and 160 wait updates.
08:AC43   8   8   STA $3A
08:AC45   8   8   LDA $EFE4,X       ; $86:EFE4 contains $FF, $01 and $00.
08:AC48   8   8   STA $1D           ; Set the signed high byte of positive-up vertical velocity.
08:AC4A   8   8   LDA #$02
08:AC4C   8   8   STA $03           ; Enable separation and delay.
08:AC4E   8   8   LDA #$04
08:AC50   8   8   STA $26           ; Initialize the three consecutive parameters to $04, $12 and $0D.
08:AC52   8   8   LDA #$12
08:AC54   8   8   STA $27
08:AC56   8   8   LDA #$0D
08:AC58   8   8   STA $28
08:AC5A   8   8   LDA #$0F
08:AC5C   8   8   JSL $04B967       ; Select animation $0F.
08:AC60   8   8   RTS
```

### 08:AC61

Move for each remaining separation update.

```asm
; Source    M   X   Instruction       Interpretation
08:AC61   8   8   LDA $3B
08:AC63   8   8   BEQ $08:AC6D      ; A zero counter starts the wait on this update.
08:AC65   8   8   DEC $3B           ; Decrease the separation counter before integrating.
08:AC67   8   8   JSL $02D78E       ; Apply X and positive-up Y velocities, including on the final decrement.
08:AC6B   8   8   BRA $08:AC8B      ; Skip the wait decrement on each moving update.
```

### 08:AC6D

Start acceleration on expiration of the wait.

```asm
; Source    M   X   Instruction       Interpretation
08:AC6D   8   8   DEC $3A
08:AC6F   8   8   BNE $08:AC8B      ; Remain stationary while the decremented byte is nonzero.
08:AC71   8   8   LDA $11
08:AC73   8   8   BIT #$40
08:AC75   8   8   BEQ $08:AC7B      ; Facing clear selects negative acceleration.
08:AC77   8   8   LDA #$40
08:AC79   8   8   BRA $08:AC7D      ; Facing set selects +64 subpixels per update squared.
```

### 08:AC7B

Store acceleration without integrating on this update.

```asm
; Source    M   X   Instruction       Interpretation
08:AC7B   8   8   LDA #$C0          ; $C0 represents -64 when sign extended.
08:AC7D   8   8   STA $1F           ; Store the signed acceleration byte.
08:AC7F   8   8   STZ $1D           ; Stop vertical separation.
08:AC81   8   8   LDA #$04
08:AC83   8   8   STA $03           ; Enable accelerated motion on the following update.
08:AC85   8   8   LDA #$0C
08:AC87   8   8   JSL $04B967       ; Select animation $0C.
08:AC8B   8   8   RTS
```

### 08:AC8C

Accelerate to an exact speed endpoint before moving and checking contact.

```asm
; Source    M   X   Instruction       Interpretation
08:AC8C   8   8   REP #$20
08:AC8E  16   8   LDA $1A
08:AC90  16   8   CMP #$0400
08:AC93  16   8   BEQ $08:ACAC      ; At exactly +1024 skip the acceleration.
08:AC95  16   8   CMP #$FC00
08:AC98  16   8   BEQ $08:ACAC      ; Exactly -1024 also skips it. There is no general clamp.
08:AC9A  16   8   LDA $1F
08:AC9C  16   8   AND #$00FF        ; Discard the unrelated adjacent byte fetched with the acceleration.
08:AC9F  16   8   BIT #$0080
08:ACA2  16   8   BEQ $08:ACA7      ; Skip sign extension for a nonnegative byte.
08:ACA4  16   8   ORA #$FF00        ; Set the high byte for a negative acceleration.
08:ACA7  16   8   CLC
08:ACA8  16   8   ADC $1A
08:ACAA  16   8   STA $1A           ; Write the new speed before integrating.
08:ACAC  16   8   JSL $02D7F3       ; Integrate X with a word accumulator on entry.
08:ACB0  16   8   SEP #$20          ; Restore byte A for the contact test.
08:ACB2   8   8   JSL $04C0F7       ; Refresh the contact byte.
08:ACB6   8   8   LDA $2B
08:ACB8   8   8   BEQ $08:ACD2      ; Any nonzero bit triggers impact, unlike the body mask.
08:ACBA   8   8   LDA #$50
08:ACBC   8   8   STA $1A           ; Both signs use the same low byte $50.
08:ACBE   8   8   LDA $11
08:ACC0   8   8   BIT #$40
08:ACC2   8   8   BEQ $08:ACC8      ; Facing clear needs high byte $FF.
08:ACC4   8   8   STZ $1B           ; Facing set gives $0050, or +80 subpixels.
08:ACC6   8   8   BRA $08:ACCC      ; Proceed to set the post-impact state.
```

### 08:ACC8

Finish the drift transition.

```asm
; Source    M   X   Instruction       Interpretation
08:ACC8   8   8   LDA #$FF
08:ACCA   8   8   STA $1B           ; $FF50 represents -176 subpixels, asymmetric with +80.
08:ACCC   8   8   LDA #$06
08:ACCE   8   8   STA $03           ; Both headings enter offset six.
08:ACD0   8   8   STZ $3A           ; Reuse the delay byte as the periodic counter.
08:ACD2   8   8   RTS
```

### 08:ACD3

Continue moving after staggered contact.

```asm
; Source    M   X   Instruction       Interpretation
08:ACD3   8   8   JSL $02D7F3       ; Advance X with the stored drift velocity.
08:ACD7   8   8   LDA $0E
08:ACD9   8   8   BNE $08:ACDE      ; A nonzero +$0E takes the periodic path.
08:ACDB   8   8   JMP $AE02         ; Otherwise tail-jump to release.
```

### 08:ACDE

Process the staggered post-contact counter.

```asm
; Source    M   X   Instruction       Interpretation
08:ACDE   8   8   LDA $3A
08:ACE0   8   8   AND #$1F
08:ACE2   8   8   BNE $08:ACEA      ; Skip the cue when the low five bits are nonzero.
08:ACE4   8   8   LDA #$73
08:ACE6   8   8   JSL $01802B       ; Request the cue at counter zero and every 32 updates thereafter.
08:ACEA   8   8   INC $3A           ; Increment after the test.
08:ACEC   8   8   RTS
```

### 08:AD4C

Dispatch spread movement.

```asm
; Source    M   X   Instruction       Interpretation
08:AD4C   8   8   LDX $03
08:AD4E   8   8   JSR ($AD6A,X)     ; Call one of the three spread handlers.
08:AD51   8   8   JSL $04CB74       ; Test removal after the handler.
08:AD55   8   8   BMI $08:AD63      ; Negative result selects owner release.
08:AD57   8   8   JSL $04CB31       ; Run the first shared post-motion helper.
08:AD5B   8   8   JSL $02D636       ; Run the second shared helper.
08:AD5F   8   8   JML $04B94A       ; Tail-call the animation update.
```

### 08:AD63

Notify the owner before cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:AD63   8   8   JSR $AE02         ; Release a reservation.
08:AD66   8   8   JML $04D6E0       ; Transfer to common cleanup.
```

### 08:AD70

Select the horizontal drill row.

```asm
; Source    M   X   Instruction       Interpretation
08:AD70   8   8   LDY $0B
08:AD72   8   8   DEY               ; Subtract one from the ordinal.
08:AD73   8   8   BNE $08:AD87      ; Ordinals two and three retain their own diagonal rows.
08:AD75   8   8   LDA #$C2
08:AD77   8   8   STA $20           ; Write $EFC2 as a low and high byte pair.
08:AD79   8   8   LDA #$EF
08:AD7B   8   8   STA $21
08:AD7D   8   8   LDA $11
08:AD7F   8   8   BIT #$40
08:AD81   8   8   BNE $08:AD93      ; Facing set retains row zero.
08:AD83   8   8   LDY #$03          ; Facing clear remaps the horizontal row to three.
08:AD85   8   8   BRA $08:AD93      ; Join the velocity lookup.
```

### 08:AD87

Derive velocity and spawn position from two different table indices.

```asm
; Source    M   X   Instruction       Interpretation
08:AD87   8   8   LDA #$B8
08:AD89   8   8   STA $20           ; The diagonal pair receives $EFB8.
08:AD8B   8   8   LDA #$EF
08:AD8D   8   8   STA $21
08:AD8F   8   8   LDA #$40
08:AD91   8   8   TRB $11           ; Clear facing bit 6 for both diagonal rows.
08:AD93   8   8   LDA $EFD6,Y       ; Map rows 0..3 to byte offsets $20, $10, $70 and $60.
08:AD96   8   8   TAX               ; X keeps the byte offset for the velocity pair.
08:AD97   8   8   TYA
08:AD98   8   8   ASL A
08:AD99   8   8   ASL A
08:AD9A   8   8   TAY               ; Y holds four times the row number for the displacement pair.
08:AD9B   8   8   REP #$20          ; Widen A for the signed words. X and Y stay bytes.
08:AD9D  16   8   LDA $E18E,X       ; Horizontal components are 512, 361, -361 and -512 subpixels.
08:ADA0  16   8   STA $1A
08:ADA2  16   8   LDA $E190,X       ; Positive-up components are 0, 361, 361 and 0.
08:ADA5  16   8   STA $1C
08:ADA7  16   8   LDA $EFE7,Y       ; The four X displacements are +40, +14, -18 and -40 pixels.
08:ADAA  16   8   CLC
08:ADAB  16   8   ADC $05
08:ADAD  16   8   STA $05           ; Add to the already corrected launch X.
08:ADAF  16   8   LDA $EFE9,Y       ; Y displacements are -8, -24, -24 and -8 pixels.
08:ADB2  16   8   CLC
08:ADB3  16   8   ADC $08
08:ADB5  16   8   STA $08           ; Apply a full word Y correction.
08:ADB7  16   8   SEP #$20          ; Restore byte A.
08:ADB9   8   8   LDA #$04
08:ADBB   8   8   STA $26           ; Initialize the consecutive parameters to $04, $10 and $0D.
08:ADBD   8   8   LDA #$10
08:ADBF   8   8   STA $27
08:ADC1   8   8   LDA #$0D
08:ADC3   8   8   STA $28
08:ADC5   8   8   LDA #$02
08:ADC7   8   8   STA $03           ; Advance to flight.
08:ADC9   8   8   LDA $0B
08:ADCB   8   8   AND #$03          ; Choose animation from the original ordinal, independent of the row remap.
08:ADCD   8   8   CLC
08:ADCE   8   8   ADC #$0B
08:ADD0   8   8   JSL $04B967       ; Select $0C, $0D or $0E.
08:ADD4   8   8   RTS
```

### 08:ADD5

Advance the spread until contact.

```asm
; Source    M   X   Instruction       Interpretation
08:ADD5   8   8   JSL $02D78E       ; Integrate both axes before contact.
08:ADD9   8   8   JSL $04C0F7       ; Refresh contact.
08:ADDD   8   8   LDA $2B
08:ADDF   8   8   BEQ $08:ADEA      ; Return when the entire contact byte is zero.
08:ADE1   8   8   JSR $AE2A         ; Reconstruct and quarter the launch velocity.
08:ADE4   8   8   LDA #$04
08:ADE6   8   8   STA $03           ; Enter drift.
08:ADE8   8   8   STZ $3A           ; Restart the periodic counter.
08:ADEA   8   8   RTS
```

### 08:ADEB

Continue two-axis drift.

```asm
; Source    M   X   Instruction       Interpretation
08:ADEB   8   8   JSL $02D78E       ; Integrate both axes with reduced velocity.
08:ADEF   8   8   LDA $0E
08:ADF1   8   8   BEQ $08:AE02      ; Zero +$0E branches to owner release.
08:ADF3   8   8   LDA $3A
08:ADF5   8   8   AND #$1F
08:ADF7   8   8   BNE $08:ADFF      ; Only multiples of 32 run the cue path.
08:ADF9   8   8   LDA #$73
08:ADFB   8   8   JSL $01802B       ; Request the periodic cue.
08:ADFF   8   8   INC $3A           ; Increment the counter after the test.
08:AE01   8   8   RTS
```

### 08:AE02

Release an owner reservation without underflow.

```asm
; Source    M   X   Instruction       Interpretation
08:AE02   8   8   REP #$10          ; Use word-sized X for the saved owner address.
08:AE04   8  16   LDX $38           ; Load the original owner direct page.
08:AE06   8  16   LDA $003D,X
08:AE09   8  16   BEQ $08:AE0E      ; A zero count bypasses the decrement.
08:AE0B   8  16   DEC $003D,X       ; Decrement the linked body byte, not the local slot.
08:AE0E   8  16   SEP #$10          ; Restore byte X.
08:AE10   8   8   LDA #$04
08:AE12   8   8   STA $01           ; Enter retirement even if the counter was already zero.
08:AE14   8   8   RTS
```

### 08:AE15

Retire a drill.

```asm
; Source    M   X   Instruction       Interpretation
08:AE15   8   8   LDA $3C
08:AE17   8   8   CMP #$06
08:AE19   8   8   BEQ $08:AE22      ; Special mode six forces the cleanup call.
08:AE1B   8   8   LDA $1F54
08:AE1E   8   8   CMP #$04
08:AE20   8   8   BNE $08:AE26      ; Other modes skip it unless the global byte is four.
08:AE22   8   8   JSL $04D6E0       ; Run shared cleanup.
08:AE26   8   8   JML $02D933       ; Tail-call the shared slot retirement path.
```

### 08:AE2A

Reload the launch vector before dividing the X component by four.

```asm
; Source    M   X   Instruction       Interpretation
08:AE2A   8   8   LDY $0B
08:AE2C   8   8   DEY
08:AE2D   8   8   BNE $08:AE37      ; Diagonal ordinals keep rows one and two.
08:AE2F   8   8   LDA $11
08:AE31   8   8   BIT #$40
08:AE33   8   8   BNE $08:AE37      ; For ordinal one retain row zero when facing is set.
08:AE35   8   8   LDY #$03          ; Otherwise use row three.
08:AE37   8   8   LDA $EFD6,Y       ; Recompute the velocity offset, independent of the current speed.
08:AE3A   8   8   TAX
08:AE3B   8   8   REP #$20          ; Read full signed words into A.
08:AE3D  16   8   LDA $E18E,X
08:AE40  16   8   STA $1A           ; Replace the old X velocity.
08:AE42  16   8   LDA $E190,X
08:AE45  16   8   STA $1C           ; Replace the old positive-up Y velocity.
08:AE47  16   8   REP #$20
08:AE49  16   8   LDA $1A
08:AE4B  16   8   BPL $08:AE54      ; Skip sign restoration for nonnegative X.
08:AE4D  16   8   LSR A
08:AE4E  16   8   LSR A
08:AE4F  16   8   ORA #$C000        ; Restore both sign bits after two logical shifts. -361 yields -91.
08:AE52  16   8   BRA $08:AE56      ; Join the nonnegative path at the word store.
```

### 08:AE54

Finish the X quotient and handle negative Y.

```asm
; Source    M   X   Instruction       Interpretation
08:AE54  16   8   LSR A             ; Positive components use two plain right shifts.
08:AE55  16   8   LSR A
08:AE56  16   8   STA $1A           ; The four resulting X values are 128, 90, -91 and -128.
08:AE58  16   8   LDA $1C
08:AE5A  16   8   BPL $08:AE63      ; Nonnegative Y takes the logical-shift path for all four observed rows.
08:AE5C  16   8   LSR A
08:AE5D  16   8   LSR A
08:AE5E  16   8   ORA #$C000        ; The negative path also restores the two high bits.
08:AE61  16   8   BRA $08:AE65      ; Join the common Y store.
```

### 08:AE63

Store the signed positive-up Y quotient.

```asm
; Source    M   X   Instruction       Interpretation
08:AE63  16   8   LSR A
08:AE64  16   8   LSR A
08:AE65  16   8   STA $1C           ; Store Y as 0, 90, 90 or 0 before conversion to screen displacement.
08:AE67  16   8   SEP #$20          ; Restore byte A before returning.
08:AE69   8   8   RTS
```

### 02:D78E

Apply a signed two-axis displacement in the shared movement helper.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save caller status before changing accumulator width.
02:D78F   8   8   REP #$21          ; Widen A and clear carry before X addition.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add horizontal velocity to the fractional and low integer bytes.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; For negative velocity the extension byte becomes $FF.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate the low-word carry into the high X byte.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC               ; Start Y subtraction with no borrow.
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract positive-up velocity from screen Y.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Initialize the temporary extension byte.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; A nonnegative Y velocity leaves the extension zero.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the sign extension with the low-word borrow.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore caller flags and widths.
```

### 02:D7C1

Return from two-axis integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Return with the caller status restored. Both reviewed drill callers enter with byte A and byte indices.
```

### 02:D7F3

Apply horizontal movement without updating Y.

```asm
; Source    M   X   Instruction       Interpretation
02:D7F3   8   8   PHP               ; Save caller status. The body enters with byte A, while accelerated drills enter with word A.
02:D7F4   8   8   REP #$21          ; Force word A and clear carry regardless of caller.
02:D7F6  16   8   LDA $04
02:D7F8  16   8   ADC $1A           ; Add the full signed velocity to fractional X and the integer low byte.
02:D7FA  16   8   STA $04
02:D7FC  16   8   SEP #$20
02:D7FE   8   8   BIT $1B
02:D800   8   8   BMI $02:D80A      ; Branch on the speed sign without disturbing the carry.
02:D802   8   8   LDA $06
02:D804   8   8   ADC #$00          ; Propagate carry for a nonnegative speed.
02:D806   8   8   STA $06
02:D808   8   8   PLP               ; Restore the saved caller status.
```

### 02:D809

Return from nonnegative horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D809   8   8   RTL               ; Return with restored width. The body caller is shown.
```

### 02:D80A

Extend negative X velocity onto the high coordinate byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D80A   8   8   LDA $06
02:D80C   8   8   ADC #$FF          ; Add $FF with the carry from the low word.
02:D80E   8   8   STA $06
02:D810   8   8   PLP               ; Restore the caller status.
```

### 02:D811

Return from negative horizontal integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D811   8   8   RTL               ; Return with restored width. The body caller is shown.
```

## Sources

- `docs/bosses/review/X3-TunnelRhino.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The live data-bank value, upstream attack selection and caller scheduling were not measured. The decoded word tables for control flow are relative to the program bank.
- The shared allocation, contact and visibility helpers are treated by their observed call sites. This note does not establish pool exhaustion frequency, room clipping thresholds or all possible changes to the owner count.
- The carry drill, audio effects and alternate teardown triggered by $1F54 are outside the movement analysis. No emulator replay or XSharp runtime comparison was performed.
