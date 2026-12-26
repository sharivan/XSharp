# X1 — Flammingle head, flame feedback and crossed death offsets

The X1 USA 1.0 image (SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1) links type 3 ID $04 to $81:C02A. The local Flammingle source receipt independently pairs this entry with projectile $03 at $81:AB24. The body waits 120 countdown decrements, tests overlap and spawns a flame on an animation flag. Child feedback can replace the wait with two reaction cycles. A static difference affects the secondary death positions. Let i and j be the low two bits of the first and second offset draws. The native requests use (x+dx[i], y-dy[j]) and (x+dx[j], y+dy[i]). The pushes and pulls exchange the two indices. For the existing test origin (100,100) and draws 2,3 the first request is (92,76), the second (96,120). X1FlammingleControl.DeathEffects and its test expect (92,124) for the second. Twelve of the sixteen ordered index pairs differ. These are requested integer positions before any effect allocation failure. All 17 packaged placements have ID $04, subtype zero. With stages in hex and tuples (row,x,y) in decimal, stage $03 has (16,1158,636), (27,1904,667), (32,2136,667), (39,2383,588). Stage $06 has (26,1703,604), (27,1872,636), (29,2303,620), (32,2652,604), (37,2959,636). Stage $08 has (44,3341,603), (49,3538,667), (50,3704,731), (53,3991,891). Stage $0A has (3,360,1676), (7,944,1628), (13,1225,1676), (21,1445,1372). Flags are $04 except for row 37 in stage $06, which has zero. These rows do not prove activation.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D=$0E68+$40*i, 0<=i<15 | +$01 | 1 | Main state offset, $00 initialization, $02 active, $04 destruction. | `81:C02A`, `81:C0A4`, `81:C0C1` |
| Body D=$0E68+$40*i, 0<=i<15 | +$02 | 1 | Active phase offset, $00 idle, $02 attack, $04 turn, $06 feedback. | `81:C063`, `81:C0F4`, `81:C105`, `81:C121` |
| Body D=$0E68+$40*i, 0<=i<15 | +$03 | 1 | Entry marker, also an even substate offset 0, 2 or 4 during feedback. | `81:C0D0`, `81:C170`, `81:C17D`, `81:C18A` |
| Body D=$0E68+$40*i, 0<=i<15 | +$0F | 1 | Frame flags. Bits 0..5 select a head descriptor via a doubled offset, bit six requests emission in the attack phase and bit seven marks the end. | `81:C07C`, `81:C13C`, `81:C143`, `81:C184` |
| Body D=$0E68+$40*i, 0<=i<15 | +$11 | 1 | Body attributes. Bit six supplies facing through a 16-bit BIT starting one byte earlier. | `81:C078`, `81:C223` |
| Body D=$0E68+$40*i, 0<=i<15 | +$20 | 2 | Current descriptor low word. Temporarily $C551 for activation, pose-dependent for the head, then $C555 for the base. | `81:C086`, `81:C0AB`, `81:C114`, `81:C126` |
| Body D=$0E68+$40*i, 0<=i<15 | +$26 | 1 | Contact value three. | `81:C040` |
| Body D=$0E68+$40*i, 0<=i<15 | +$27 | 1 | Eight initial HP. Both damage paths mask to seven bits before deciding on death. | `81:C03C`, `81:C09C`, `81:C0B9` |
| Body D=$0E68+$40*i, 0<=i<15 | +$30 | 1 | Projectile scan exclusion. Cleared before head hits and set to $0E if the first scan reported a hit. | `81:C08E`, `81:C09A`, `81:C1FD` |
| Body D=$0E68+$40*i, 0<=i<15 | +$33 | 1 | Facing mask. Zero initially, toggled by $40 when a turn finishes. | `81:C054`, `81:C076`, `81:C165` |
| Body D=$0E68+$40*i, 0<=i<15 | +$34 | 1 | Countdown in eligible idle updates. Starts at $78. The activation test occurs after an update that decrements it to zero. | `81:C0D8`, `81:C0F9`, `81:C10A` |
| Body D=$0E68+$40*i, 0<=i<15 | +$35 | 1 | Wrapping feedback count. Consumed only when the idle countdown is still nonzero. Multiple reports merge into a single reaction. | `81:C048`, `81:C0FD`, `81:C101`, `81:AB93` |
| Flame D=$1428+$40*i, 0<=i<8 | +$01 | 1 | Main state offset. $04 retires on a later dispatch. | `81:AB24`, `81:AB32`, `81:AB80`, `81:AB9A`, `81:ABEE` |
| Flame D=$1428+$40*i, 0<=i<8 | +$02 | 1 | Zero aims once. Two keeps moving without further aiming. | `81:AB62`, `81:ABB8` |
| Flame D=$1428+$40*i, 0<=i<8 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units per update. | `81:ABD9` |
| Flame D=$1428+$40*i, 0<=i<8 | +$1C | 2 | Signed vertical velocity, positive upward, in 1/256 pixel units per update. | `81:ABDE` |
| Flame D=$1428+$40*i, 0<=i<8 | +$3A | 2 | Absolute low WRAM address of the parent, used for horizontal range and feedback. | `81:C239`, `81:AB69`, `81:AB91` |
| Flame D=$1428+$40*i, 0<=i<8 | +$3C | 1 | Cached launch attributes, restored before motion. | `81:AB42`, `81:AB5E` |
| DBR $86 | $C551 | 4 | Activation descriptor in pixels. Signed X and Y offsets followed by unsigned half-width and half-height. | `81:C111`, `81:C114` |
| DBR $86 | $C555 | 4 | Base descriptor with signed center (1,14) and half-size (5,22). Nine recorded head descriptors start at $C559. The code does not clamp its six-bit selector to that data span. | `81:C083`, `81:C0A8` |
| DBR $86 | $C57D | 8 | Four signed X offsets at stride two, 0, 4, -8, -4 pixels. X indexes the first draw for the upper request and the second draw for the lower request. | `81:C1C4`, `81:C1E4` |
| DBR $86 | $C585 | 8 | Four signed Y magnitudes at stride two, 16, 10, 20, 24 pixels. Subtract using the second draw, add using the first. | `81:C1CD`, `81:C1ED` |
| WRAM scratch | $0000 | 4 | Two little-endian integer coordinates, X then Y. Each secondary call supplies a fresh pair. | `81:C1C7`, `81:C1D0`, `81:C1E7`, `81:C1F0`, `84:A49D`, `84:A4A3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8FB` | `DB F9` | `80` | `80:F9DB` | `80:D55A` | Type 3 ID $04 at $F8F3+2*$04 in program bank $80. |
| `80:F9DC` | `2A C0 81` | encoded | `81:C02A` | `80:F9DB` | Body JSL operand followed by the bridge RTS. |
| `80:F799` | `03 F8` | `80` | `80:F803` | `80:D4FD` | Enemy projectile $03 at $F793+2*$03 in the separate projectile directory. |
| `80:F804` | `24 AB 81` | encoded | `81:AB24` | `80:F803` | Projectile JSL operand followed by the bridge RTS. |
| `81:C030` | `36 C0` | `81` | `81:C036` | `81:C02C` | Initialize body. Offset 0 in the 3-word bank $81 table at $C030. |
| `81:C032` | `63 C0` | `81` | `81:C063` | `81:C02C` | Update active body. Offset 2 in the 3-word bank $81 table at $C030. |
| `81:C034` | `A4 C1` | `81` | `81:C1A4` | `81:C02C` | Destroy body. Offset 4 in the 3-word bank $81 table at $C030. |
| `81:C0C8` | `D0 C0` | `81` | `81:C0D0` | `81:C065` | Idle. Offset 0 in the 4-word bank $81 table at $C0C8. |
| `81:C0CA` | `2F C1` | `81` | `81:C12F` | `81:C065` | Attack. Offset 2 in the 4-word bank $81 table at $C0C8. |
| `81:C0CC` | `50 C1` | `81` | `81:C150` | `81:C065` | Turn. Offset 4 in the 4-word bank $81 table at $C0C8. |
| `81:C0CE` | `70 C1` | `81` | `81:C170` | `81:C065` | Feedback. Offset 6 in the 4-word bank $81 table at $C0C8. |
| `81:C175` | `7B C1` | `81` | `81:C17B` | `81:C172` | Start reaction. Offset 0 in the 3-word bank $81 table at $C175. |
| `81:C177` | `84 C1` | `81` | `81:C184` | `81:C172` | First reaction cycle. Offset 2 in the 3-word bank $81 table at $C175. |
| `81:C179` | `97 C1` | `81` | `81:C197` | `81:C172` | Second reaction cycle. Offset 4 in the 3-word bank $81 table at $C175. |
| `81:AB2A` | `30 AB` | `81` | `81:AB30` | `81:AB26` | Initialize flame. Offset 0 in the 3-word bank $81 table at $AB2A. |
| `81:AB2C` | `5E AB` | `81` | `81:AB5E` | `81:AB26` | Active flame. Offset 2 in the 3-word bank $81 table at $AB2A. |
| `81:AB2E` | `F7 AB` | `81` | `81:ABF7` | `81:AB26` | Retire flame. Offset 4 in the 3-word bank $81 table at $AB2A. |
| `81:ABB2` | `B6 AB` | `81` | `81:ABB6` | `81:AB64` | Aim then move. Offset 0 in the 2-word bank $81 table at $ABB2. |
| `81:ABB4` | `E2 AB` | `81` | `81:ABE2` | `81:AB64` | Move only. Offset 2 in the 2-word bank $81 table at $ABB2. |
| `81:C141` | `00 C2` | `81` | `81:C200` | `81:C140` | Near call to the allocation helper on bit six. |
| `81:C201` | `58 83 82` | encoded | `82:8358` | `81:C200` | Search the eight enemy projectile slots. |
| `81:C11A` | `0E 9C 84` | encoded | `84:9C0E` | `81:C119` | Activation overlap test against the player. |
| `81:C091` | `43 9B 84` | encoded | `84:9B43` | `81:C090` | Head hit scan. |
| `81:C0B0` | `43 9B 84` | encoded | `84:9B43` | `81:C0AF` | Fixed base hit scan. |
| `81:C1A7` | `7F A3 84` | encoded | `84:A37F` | `81:C1A6` | Attempt an ordinary drop using row zero. |
| `81:C1B1` | `86 90 84` | encoded | `84:9086` | `81:C1B0` | First offset draw. |
| `81:C1BA` | `86 90 84` | encoded | `84:9086` | `81:C1B9` | Second offset draw. |
| `81:C1DC` | `62 A4 84` | encoded | `84:A462` | `81:C1DB` | Upper effect, before the register exchange. |
| `81:C1F4` | `62 A4 84` | encoded | `84:A462` | `81:C1F3` | Lower effect, after the register exchange. |
| `81:C1FA` | `87 83 82` | encoded | `82:8387` | `81:C1F9` | Clear the optional external activity byte and the body slot. |
| `81:ABBB` | `7C A0 84` | encoded | `84:A07C` | `81:ABBA` | Compute the initial direction toward the player. |
| `81:ABF8` | `A3 83 82` | encoded | `82:83A3` | `81:ABF7` | Separate projectile retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Visit the ordinary enemy pool in increasing direct-page order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start with $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Set byte A and indexes for the activity check and call.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; The ordinary wrapper snapshots coordinates before entering $D550.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Use a $40-byte stride.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Fifteen records end immediately before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D550

Dispatch a type 3 actor by its doubled ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the high display flag.
80:D556   8   8   LDA $0A           ; Load the actor ID from this record.
80:D558   8   8   ASL A             ; ID $04 produces byte offset eight.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The two-byte entry at $80:F8FB points into program bank $80.
```

### 80:F9DB

Type 3 ID $04 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9DB   8   8   JSL $81C02A       ; Enter bank $81 with the body slot in D and byte registers.
80:F9DF   8   8   RTS               ; Return to the pool wrapper.
```

### 81:C02A

Choose body initialization, active processing or destruction.

```asm
; Source    M   X   Instruction       Interpretation
81:C02A   8   8   LDX $01           ; Read an even byte offset, not a word index.
81:C02C   8   8   JSR ($C030,X)     ; Select one of three program-bank words at $81:C030.
81:C02F   8   8   RTL               ; The destruction path returns X16. This RTL needs no index operand.
```

### 81:C036

Initialize a stationary body.

```asm
; Source    M   X   Instruction       Interpretation
81:C036   8   8   JSL $82827D       ; Shared setup assigns main state $02 and the default damage class.
81:C03A   8   8   LDA #$08
81:C03C   8   8   STA $27           ; Set eight HP.
81:C03E   8   8   LDA #$03
81:C040   8   8   STA $26           ; Set contact value three.
81:C042   8   8   LDA #$02
81:C044   8   8   STA $12           ; Set display selector $02.
81:C046   8   8   STZ $2F
81:C048   8   8   STZ $35           ; Clear pending child feedback.
81:C04A   8   8   LDA $7F8302
81:C04E   8   8   STA $11           ; Use the runtime attribute byte at $7F:8302.
81:C050   8   8   REP #$20
81:C052  16   8   LDX #$00
81:C054  16   8   STX $33           ; Only A was widened. STX clears one facing byte at +$33.
81:C056  16   8   JSL $8280B4       ; Call the common visibility routine. It narrows A before returning.
```

### 81:C05A

Start the idle program without advancing it.

```asm
; Source    M   X   Instruction       Interpretation
81:C05A   8   8   SEP #$20
81:C05C   8   8   LDA #$01
81:C05E   8   8   JSL $848F07       ; Select program one and return. The idle substate sets its delay on a later call.
81:C062   8   8   RTS
```

### 81:C063

Run the behavior before constructing contact boxes.

```asm
; Source    M   X   Instruction       Interpretation
81:C063   8   8   LDX $02
81:C065   8   8   JSR ($C0C8,X)     ; Raw offsets $00, $02, $04 and $06 select four word entries. Some idle paths return X16.
```

### 81:C068

Refresh display and test the pose-dependent head.

```asm
; Source    M   X   Instruction       Interpretation
81:C068   8   8   JSL $8280B4       ; X8 is shown. The idle countdown and feedback paths can arrive X16. The code up to the contact call has no index-dependent operands.
81:C06C   8   8   LDA $7F8302
81:C070   8   8   STA $11           ; Restore the runtime attribute byte.
81:C072   8   8   LDA $11
81:C074   8   8   AND #$3F
81:C076   8   8   ORA $33
81:C078   8   8   STA $11           ; Retain the low six bits and merge the stored facing mask.
81:C07A   8   8   REP #$20
81:C07C  16   8   LDA $0F
81:C07E  16   8   AND #$003F        ; Read only the low six flag bits despite the word load.
81:C081  16   8   ASL A
81:C082  16   8   CLC
81:C083  16   8   ADC #$C559        ; Descriptor address is $C559+2*(flags AND $3F). The nine recorded four-byte head boxes correspond to even values 0..16.
81:C086  16   8   STA $20           ; Install the moving descriptor in +$20.
81:C088  16   8   SEP #$20
81:C08A   8   8   JSL $849B03       ; Check player or vehicle contact for this head pose.
81:C08E   8   8   STZ $30           ; Clear the exclusion byte before scanning for projectile hits.
81:C090   8   8   JSL $849B43       ; First projectile scan uses the moving descriptor.
```

### 81:C094

Resolve head and base hits separately, then defer destruction.

```asm
; Source    M   X   Instruction       Interpretation
81:C094   8   8   BEQ $81:C0A6      ; Z set skips the head response.
81:C096   8   8   LDA #$0E
81:C098   8   8   TRB $11           ; Remove attribute bits $0E on a hit.
81:C09A   8   8   STA $30           ; Store $0E in +$30. The second projectile scan checks this byte before looking for overlaps.
81:C09C   8   8   LDA $27
81:C09E   8   8   AND #$7F
81:C0A0   8   8   BNE $81:C0A6      ; A surviving head hit still proceeds to the base descriptor.
81:C0A2   8   8   LDA #$04
81:C0A4   8   8   STA $01           ; Zero effective HP requests state $04 on a later dispatch.
81:C0A6   8   8   REP #$20
81:C0A8  16   8   LDA #$C555
81:C0AB  16   8   STA $20           ; Install the fixed $C555 descriptor regardless of the first result.
81:C0AD  16   8   SEP #$20
81:C0AF   8   8   JSL $849B43       ; Check weapons again. A nonzero +$30 blocks a second hit in the common scan.
81:C0B3   8   8   BEQ $81:C0C3      ; A zero result reaches the base contact call.
81:C0B5   8   8   LDA #$0E
81:C0B7   8   8   TRB $11
81:C0B9   8   8   LDA $27
81:C0BB   8   8   AND #$7F
81:C0BD   8   8   BNE $81:C0C3      ; Keep the active state for nonzero effective HP.
81:C0BF   8   8   LDA #$04
81:C0C1   8   8   STA $01           ; Otherwise request death on the next main dispatch.
81:C0C3   8   8   JSL $849B03       ; Test player or vehicle contact at the base.
81:C0C7   8   8   RTS
```

### 81:C0D0

Start the idle wait.

```asm
; Source    M   X   Instruction       Interpretation
81:C0D0   8   8   LDX $03
81:C0D2   8   8   BNE $81:C0E1      ; An existing idle state bypasses setup.
81:C0D4   8   8   INC $03
81:C0D6   8   8   LDA #$78
81:C0D8   8   8   STA $34           ; Store $78 (120). The first decrement comes on another call.
81:C0DA   8   8   LDA #$01
81:C0DC   8   8   JSL $848F07       ; Select program one again on idle entry.
81:C0E0   8   8   RTS
```

### 81:C0E1

An unconditional branch bypasses the local turn request.

```asm
; Source    M   X   Instruction       Interpretation
81:C0E1   8   8   REP #$10
81:C0E3   8  16   LDA #$00
81:C0E5   8  16   LDX $0BAD         ; X16 receives integer player X.
81:C0E8   8  16   CPX $05
81:C0EA   8  16   BCC $81:C0EE      ; Prepare zero for a player on the left or $40 otherwise.
81:C0EC   8  16   LDA #$40
81:C0EE   8  16   CMP $33           ; Compare that candidate to the stored facing.
81:C0F0   8  16   BRA $81:C0F9      ; BRA ignores the comparison and always skips $C0F2..$C0F8. X stays 16-bit.
```

### 81:C0F2

Skipped code that would select turning.

```asm
; Source    M   X   Instruction       Interpretation
81:C0F2   8  16   LDA #$04
81:C0F4   8  16   STA $02           ; Would select phase $04 and reset its entry marker. Not reached from the preceding BRA.
81:C0F6   8  16   STZ $03
81:C0F8   8  16   RTS
```

### 81:C0F9

Pending feedback interrupts a nonzero wait only.

```asm
; Source    M   X   Instruction       Interpretation
81:C0F9   8  16   LDA $34
81:C0FB   8  16   BEQ $81:C10E      ; At zero go directly to the overlap test, leaving any feedback untouched.
81:C0FD   8  16   LDA $35
81:C0FF   8  16   BEQ $81:C10A      ; Without feedback decrement the delay.
81:C101   8  16   STZ $35           ; Collapse all pending feedback to one reaction.
81:C103   8  16   LDA #$06
81:C105   8  16   STA $02           ; Request phase $06 without decrementing the timer.
81:C107   8  16   STZ $03
81:C109   8  16   RTS               ; Return with X16 and no animation advance on this path.
```

### 81:C10A

Decrement the delay before advancing animation.

```asm
; Source    M   X   Instruction       Interpretation
81:C10A   8  16   DEC $34
81:C10C   8  16   BRA $81:C12A      ; Jump past the X8 restoration. Even the decrement to zero does not test overlap on this visit.
```

### 81:C10E

Temporarily replace the contact descriptor with the activation region.

```asm
; Source    M   X   Instruction       Interpretation
81:C10E   8  16   LDX $20
81:C110   8  16   PHX               ; Save the old pointer as a word.
81:C111   8  16   LDX #$C551
81:C114   8  16   STX $20           ; Use $86:C551. The signed center is (-51,-12), with half extents 46 and 40 pixels before facing reflection.
81:C116   8  16   LDX #$0BA8
81:C119   8  16   JSL $849C0E       ; Compare the descriptor with player $0BA8 using X16.
81:C11D   8  16   BCC $81:C125      ; Carry clear leaves idle active.
81:C11F   8  16   LDA #$02
81:C121   8  16   STA $02           ; Overlap requests attack phase $02.
81:C123   8  16   STZ $03
81:C125   8  16   PLX
81:C126   8  16   STX $20           ; Restore the previous descriptor on either outcome.
81:C128   8  16   SEP #$10          ; Only this route restores X8 before the advance.
```

### 81:C12A

Advance after the countdown or activation test.

```asm
; Source    M   X   Instruction       Interpretation
81:C12A   8   8   JSL $848EEA       ; Overlap path enters X8. Countdown path enters X16. The advance routine saves and restores status around its byte work.
81:C12E   8   8   RTS
```

### 81:C12F

Start the attack program.

```asm
; Source    M   X   Instruction       Interpretation
81:C12F   8   8   LDX $03
81:C131   8   8   BNE $81:C13C      ; Skip entry setup on subsequent updates.
81:C133   8   8   INC $03
81:C135   8   8   LDA #$02
81:C137   8   8   JSL $848F07       ; Select program two. The emission test begins on later visits.
81:C13B   8   8   RTS
```

### 81:C13C

Test the previous frame flags before advancing.

```asm
; Source    M   X   Instruction       Interpretation
81:C13C   8   8   BIT $0F
81:C13E   8   8   BVC $81:C143      ; Bit six clear suppresses emission.
81:C140   8   8   JSR $C200         ; Attempt to allocate one projectile, even when bit seven is also set.
81:C143   8   8   LDA $0F
81:C145   8   8   BPL $81:C14B      ; Only bit seven ends the attack.
81:C147   8   8   STZ $02
81:C149   8   8   STZ $03           ; Reset both phase bytes to idle.
81:C14B   8   8   JSL $848EEA       ; Advance after the emission and end tests.
81:C14F   8   8   RTS
```

### 81:C150

Turning is a distinct addressable phase.

```asm
; Source    M   X   Instruction       Interpretation
81:C150   8   8   LDX $03
81:C152   8   8   BNE $81:C15D      ; Active turn updates skip initialization.
81:C154   8   8   INC $03
81:C156   8   8   LDA #$03
81:C158   8   8   JSL $848F07       ; Select program three.
81:C15C   8   8   RTS
```

### 81:C15D

Finish the turn on bit seven.

```asm
; Source    M   X   Instruction       Interpretation
81:C15D   8   8   LDA $0F
81:C15F   8   8   BPL $81:C16B      ; Wait for the program's end flag.
81:C161   8   8   LDA $33
81:C163   8   8   EOR #$40
81:C165   8   8   STA $33           ; Toggle bit six in the persistent facing mask.
81:C167   8   8   STZ $02
81:C169   8   8   STZ $03           ; Return both phase bytes to zero.
81:C16B   8   8   JSL $848EEA       ; Advance after the test.
81:C16F   8   8   RTS
```

### 81:C170

Reaction subdispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:C170   8   8   LDX $03
81:C172   8   8   JMP ($C175,X)     ; Three program-bank words indexed by +$03 at byte offsets 0, 2 and 4.
```

### 81:C17B

Start the first feedback cycle.

```asm
; Source    M   X   Instruction       Interpretation
81:C17B   8   8   LDA #$02
81:C17D   8   8   STA $03           ; The same A=$02 selects the next substate and program two.
81:C17F   8   8   JSL $848F07       ; This phase never calls the projectile helper.
81:C183   8   8   RTS
```

### 81:C184

Restart program two when its first cycle ends.

```asm
; Source    M   X   Instruction       Interpretation
81:C184   8   8   LDA $0F
81:C186   8   8   BPL $81:C192      ; Without bit seven, advance the current cycle.
81:C188   8   8   LDA #$04
81:C18A   8   8   STA $03           ; Move to reaction substate $04.
81:C18C   8   8   LDA #$02
81:C18E   8   8   JSL $848F07       ; Restart selector two.
81:C192   8   8   JSL $848EEA       ; Advance even on the restart visit.
81:C196   8   8   RTS
```

### 81:C197

Finish the second reaction cycle.

```asm
; Source    M   X   Instruction       Interpretation
81:C197   8   8   LDA $0F
81:C199   8   8   BPL $81:C19F      ; Wait for bit seven.
81:C19B   8   8   STZ $02
81:C19D   8   8   STZ $03           ; Return to idle without emitting on bit six.
81:C19F   8   8   JSL $848EEA       ; Advance before the common contact checks.
81:C1A3   8   8   RTS
```

### 81:C1A4

Exchange the two random indices between the upper and lower effect requests.

```asm
; Source    M   X   Instruction       Interpretation
81:C1A4   8   8   LDA #$00
81:C1A6   8   8   JSL $84A37F       ; Request drop row zero before drawing either offset.
81:C1AA   8   8   JSL $84A4AB       ; Request the main effect at the body origin.
81:C1AE   8   8   REP #$21          ; Set M16 and clear carry while retaining X8.
81:C1B0  16   8   JSL $849086       ; First offset draw. The random helper preserves caller status.
81:C1B4  16   8   AND #$0003
81:C1B7  16   8   ASL A
81:C1B8  16   8   TAX               ; X=2*i for i equal to the low two bits of this draw.
81:C1B9  16   8   JSL $849086       ; Second offset draw. No further offset draws follow.
81:C1BD  16   8   AND #$0003
81:C1C0  16   8   ASL A
81:C1C1  16   8   TAY               ; Y=2*j. The preceding shift of 0..3 also clears carry for the first ADC.
81:C1C2  16   8   LDA $05
81:C1C4  16   8   ADC $C57D,X       ; Upper X adds dx[i] to the body integer X.
81:C1C7  16   8   STA $0000
81:C1CA  16   8   LDA $08
81:C1CC  16   8   SEC
81:C1CD  16   8   SBC $C585,Y       ; Upper Y subtracts dy[j] from the integer Y.
81:C1D0  16   8   STA $0002
81:C1D3  16   8   LDA #$0508
81:C1D6  16   8   STA $0004         ; Write the two-byte effect parameters to scratch.
81:C1D9  16   8   PHX               ; Push the first byte index X=2*i.
81:C1DA  16   8   PHY               ; Push Y=2*j on top of the saved X.
81:C1DB  16   8   JSL $84A462       ; The effect helper restores the caller's M16/X8, including on exhaustion.
81:C1DF  16   8   PLX               ; PLX takes the last byte pushed, so X becomes 2*j.
81:C1E0  16   8   PLY               ; PLY takes the original X, so Y becomes 2*i.
81:C1E1  16   8   LDA $05
81:C1E3  16   8   CLC
81:C1E4  16   8   ADC $C57D,X       ; The lower X therefore adds dx[j].
81:C1E7  16   8   STA $0000
81:C1EA  16   8   LDA $08
81:C1EC  16   8   CLC
81:C1ED  16   8   ADC $C585,Y       ; The lower Y adds dy[i].
81:C1F0  16   8   STA $0002
81:C1F3  16   8   JSL $84A462       ; Request the second effect with the swapped indices. Success depends on the separate effect pool.
81:C1F7  16   8   SEP #$20
81:C1F9   8   8   JSL $828387       ; Clear the body and its optional placement link. The cleanup helper leaves X16.
```

### 81:C1FD

Finish the body after cleanup.

```asm
; Source    M   X   Instruction       Interpretation
81:C1FD   8  16   STZ $30           ; Clear the projectile exclusion byte even after the linked slot cleanup.
81:C1FF   8  16   RTS
```

### 84:A462

Verify the saved widths at the effect helper boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:A462  16   8   PHP               ; Push the caller status before changing either width.
84:A463  16   8   REP #$10
84:A465  16  16   SEP #$20
84:A467   8  16   JSL $8282D3       ; Seek one $20-byte record in the separate pool from $1928 to below $1D08.
84:A46B   8  16   BNE $84:A4A9      ; A full pool branches to the same PLP at $A4A9. The caller still swaps its saved index bytes.
```

### 84:A49B

Copy the two scratch coordinates on a successful effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
84:A49B   8  16   REP #$20
84:A49D  16  16   LDA $0000
84:A4A0  16  16   STA $0005,X       ; Copy the requested integer X into the new effect.
84:A4A3  16  16   LDA $0002
84:A4A6  16  16   STA $0008,X       ; Copy the requested integer Y.
84:A4A9  16  16   PLP               ; Restore caller status on both paths. Success enters M16/X16 and failure M8/X16. Both secondary callers saved M16/X8.
```

### 84:A4AA

Return to the offset caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A4AA  16   8   RTL               ; RTL has no width-dependent operands. M16/X8 shown for the two secondary calls.
```

### 81:C200

Attempt an enemy projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:C200   8   8   JSL $828358       ; $82:8358 searches $1428..$15E8 in $40-byte steps and returns M8/X16 with Z set on success.
```

### 81:C204

Initialize a flame and preserve a raw back-reference.

```asm
; Source    M   X   Instruction       Interpretation
81:C204   8  16   BNE $81:C23E      ; Z clear skips all projectile writes. Both paths restore X8.
81:C206   8  16   INC $0000,X       ; Activate a zero slot without touching the stored position fractions.
81:C209   8  16   LDA #$03
81:C20B   8  16   STA $000A,X       ; Set projectile ID $03, distinct from the main enemy directory.
81:C20E   8  16   LDA $18
81:C210   8  16   STA $0018,X       ; Copy the parent resource byte.
81:C213   8  16   LDA $11
81:C215   8  16   AND #$F0
81:C217   8  16   ORA $7F8302
81:C21B   8  16   STA $0011,X       ; Merge the parent's high attribute nibble with the runtime default.
81:C21E   8  16   REP #$21          ; Widen A and clear carry before constructing the launch origin.
81:C220  16  16   LDA #$0010
81:C223  16  16   BIT $10           ; BIT at +$10 in word mode gets V from bit six of +$11.
81:C225  16  16   BVS $81:C22A      ; Keep +16 pixels for right or replace with -16 for left.
81:C227  16  16   LDA #$FFF0
81:C22A  16  16   ADC $05
81:C22C  16  16   STA $0005,X       ; Store integer X only.
81:C22F  16  16   LDA $08
81:C231  16  16   SEC
81:C232  16  16   SBC #$0010
81:C235  16  16   STA $0008,X       ; Store body Y minus 16 pixels.
81:C238  16  16   TDC               ; TDC reads the full parent slot address.
81:C239  16  16   STA $003A,X       ; Store that address at projectile +$3A without a generation tag.
81:C23C  16  16   SEP #$20
81:C23E   8  16   SEP #$10          ; Return the indexes to byte width.
81:C240   8   8   RTS
```

### 80:D4F3

Dispatch enemy projectiles separately from bodies.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3   8   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the previous high display flag.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A             ; Double projectile ID $03 to offset six.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; The program-bank directory begins at $F793. Its entry $F799 is the flame bridge.
```

### 80:F803

Projectile $03 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F803   8   8   JSL $81AB24       ; Enter the companion handler in bank $81 with a projectile direct page.
80:F807   8   8   RTS
```

### 81:AB24

Run the flame's own main state.

```asm
; Source    M   X   Instruction       Interpretation
81:AB24   8   8   LDX $01
81:AB26   8   8   JSR ($AB2A,X)     ; Offsets $00, $02 and $04 select the three near handlers.
81:AB29   8   8   RTL
```

### 81:AB30

Initialize a damageable flame.

```asm
; Source    M   X   Instruction       Interpretation
81:AB30   8   8   LDA #$02
81:AB32   8   8   STA $01           ; Enter active state $02.
81:AB34   8   8   LDA #$04
81:AB36   8   8   STA $27           ; Set four HP.
81:AB38   8   8   LDA #$02
81:AB3A   8   8   STA $26           ; Set contact value two.
81:AB3C   8   8   LDA #$03
81:AB3E   8   8   STA $28           ; Select damage class three.
81:AB40   8   8   LDA $11
81:AB42   8   8   STA $3C           ; Save starting attributes for later updates.
81:AB44   8   8   STZ $12
81:AB46   8   8   REP #$10
81:AB48   8  16   LDX #$C06E
81:AB4B   8  16   STX $20           ; Install the projectile descriptor at $86:C06E using X16.
81:AB4D   8  16   SEP #$10
81:AB4F   8   8   JSL $8280B4       ; Check visibility before starting the program.
81:AB53   8   8   LDA #$09
81:AB55   8   8   STA $16
81:AB57   8   8   LDA #$00
81:AB59   8   8   JSL $848F07       ; Initialize selector zero without moving the projectile.
81:AB5D   8   8   RTS
```

### 81:AB5E

Run movement before testing horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
81:AB5E   8   8   LDA $3C
81:AB60   8   8   STA $11           ; Restore saved attributes each active visit.
81:AB62   8   8   LDX $02
81:AB64   8   8   JSR ($ABB2,X)     ; Substate zero selects aim and motion. Substate two reuses the velocity.
81:AB67   8   8   REP #$30
81:AB69  16  16   LDX $3A           ; Read the parent's absolute address.
81:AB6B  16  16   LDA $0005,X
81:AB6E  16  16   SEC
81:AB6F  16  16   SBC $05           ; Subtract integer projectile X from current parent X.
81:AB71  16  16   BPL $81:AB77      ; Interpret the wrapped word as signed and take its magnitude.
81:AB73  16  16   EOR #$FFFF
81:AB76  16  16   INC A
81:AB77  16  16   CMP #$0120        ; Compare against $0120 (288 pixels).
81:AB7A  16  16   SEP #$30
81:AB7C   8   8   BCC $81:AB85      ; Strictly below 288 continues to contact tests.
81:AB7E   8   8   LDA #$04
81:AB80   8   8   STA $01           ; Greater or equal schedules retirement without feedback.
81:AB82   8   8   STZ $02
81:AB84   8   8   RTS               ; Return before any contact call at this distance.
```

### 81:AB85

Accepted player contact notifies the owner and retires the shot.

```asm
; Source    M   X   Instruction       Interpretation
81:AB85   8   8   JSL $8280B4       ; Refresh display state.
81:AB89   8   8   JSL $849B03       ; Check the target contact.
81:AB8D   8   8   BEQ $81:AB9F      ; Zero result tries projectile damage instead.
81:AB8F   8   8   REP #$10
81:AB91   8  16   LDX $3A           ; Use the stored parent address without checking what now occupies that record.
81:AB93   8  16   INC $0035,X       ; Increment the parent's feedback byte in M8, wrapping at 256.
81:AB96   8  16   SEP #$10
81:AB98   8   8   LDA #$04
81:AB9A   8   8   STA $01           ; Schedule cleanup on the next projectile dispatch.
81:AB9C   8   8   STZ $02
81:AB9E   8   8   RTS
```

### 81:AB9F

Differentiate a fatal incoming hit from a surviving one.

```asm
; Source    M   X   Instruction       Interpretation
81:AB9F   8   8   JSL $849B43       ; Read the weapon response.
81:ABA3   8   8   BEQ $81:ABB1      ; A zero result returns unchanged.
81:ABA5   8   8   BPL $81:ABAD      ; A nonzero positive result changes attributes only.
81:ABA7   8   8   JSL $84A4AB       ; A negative result requests the death effect.
81:ABAB   8   8   BRA $81:AB8F      ; Share the same parent notification and retirement branch as accepted contact.
```

### 81:ABAD

A surviving hit does not notify the owner.

```asm
; Source    M   X   Instruction       Interpretation
81:ABAD   8   8   LDA #$0E
81:ABAF   8   8   TRB $11           ; Clear the indicated attribute mask and keep moving.
81:ABB1   8   8   RTS
```

### 81:ABB6

Choose velocity only once.

```asm
; Source    M   X   Instruction       Interpretation
81:ABB6   8   8   LDA #$02
81:ABB8   8   8   STA $02           ; Set +$02 to two before aiming.
81:ABBA   8   8   JSL $84A07C       ; Compute the player-relative 32-sector angle. The helper reads the player integer origin.
81:ABBE   8   8   STA $0000
81:ABC1   8   8   LDA #$00
81:ABC3   8   8   BIT $11
81:ABC5   8   8   BVC $81:ABC9      ; The right-facing half adds $20 to the raw angle.
81:ABC7   8   8   LDA #$20
81:ABC9   8   8   CLC
81:ABCA   8   8   ADC $0000
81:ABCD   8   8   TAX
81:ABCE   8   8   LDA $C072,X       ; Read $86:C072..C0B1. The two halves restrict angles to $16..$1A and $06..$0A respectively.
81:ABD1   8   8   ASL A
81:ABD2   8   8   ASL A
81:ABD3   8   8   TAX               ; Multiply the selected sector by four to index a pair of signed little-endian words.
81:ABD4   8   8   REP #$20
81:ABD6  16   8   LDA $EEB7,X
81:ABD9  16   8   STA $1A           ; Store horizontal speed. The outer sectors have magnitude 472 and the central sector 512 subpixels per update.
81:ABDB  16   8   LDA $EEB9,X
81:ABDE  16   8   STA $1C           ; Store positive-up vertical speed. Magnitudes are 0, 99 or 195 subpixels per update.
81:ABE0  16   8   SEP #$20          ; Fall through to the same motion step used by later updates.
```

### 81:ABE2

Move, test the wide camera window and advance animation.

```asm
; Source    M   X   Instruction       Interpretation
81:ABE2   8   8   JSL $82820A       ; Integrate both axes at the chosen constant velocity.
81:ABE6   8   8   JSL $82806E       ; Carry set means outside the 64-pixel camera margin.
81:ABEA   8   8   BCC $81:ABF2      ; Inside the margin, skip retirement.
81:ABEC   8   8   LDA #$04
81:ABEE   8   8   STA $01           ; Schedule cleanup instead of immediately clearing the slot.
81:ABF0   8   8   STZ $02
81:ABF2   8   8   JSL $848EEA       ; Advance before the parent's distance check, even when removal was requested.
81:ABF6   8   8   RTS
```

### 81:ABF7

Retire the projectile on its next main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:ABF7   8   8   JSL $8283A3       ; The projectile cleanup clears words +$00, +$02, +$0E and +$2C. It does not notify the parent.
81:ABFB   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/enemies/native/flammingle-controller.md`
- `docs/enemies/native/flammingle-source.json`
- `tools/parity/extract_x1_flammingle_source.py`
- `XSharpShared/Engine/Enemies/X1/X1FlammingleControl.cs`
- `XSharp/Engine/Entities/Enemies/Flammingle/Flammingle.cs`
- `XSharp.Tests/X1FlammingleControlTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`

## Open questions

- The equal-offset description in the earlier controller note and extraction script agrees with the current C# but misses the stack exchange at $81:C1D9..C1E0. The comparison uses the local ROM bytes and static arithmetic. No C# source, test or receipt was changed. No emulator, rendered comparison or test run was performed.
- The flame stores a raw slot address. No identity or generation check precedes its parent coordinate read or feedback write here. Parent slot reuse, precise active-update timing, display order and the outcome of slot contention were not measured.
- Data reads follow normal DBR $86. The indexed dispatch sites use program bank $80 or $81 instead. No live DBR trace or exhaustive account of all external writes to the body phase and frame flags was collected. The turn path is present but ordinary idle skips its local selector write.
