# X2 — Magna Centipede transform sampling, Cx4 command and seven transfer records

Entry `$04:B740` at file offset `$023740` in the unheadered image. Event $34 body reaches this worker from three tail jumps and two local calls. The arrival setup and teleport reentry include the last sample at unit scale. Expansion samples before the increments, so its last command uses (2026,2734) even though the following stored pair is (2056,2776). Each accepted transform sets six zero-extended arguments, issues the pose upload and program $0B command, copies $0460 result bytes to $7F:C040 and queues seven $A0-byte records. These edges extend the existing body and upload studies. D points to the large actor. Use DBR=$06, M8/X8 and binary arithmetic. The word operands are little-endian.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$02 | 2 | Introduction selector or combat action followed by the intra-action phase. | `04:AB95`, `04:ABB0`, `04:AC0D`, `04:B0C8`, `04:B0D9`, `04:B108`, `04:B12E`, `04:B180`, `04:B1B2` |
| Body D | +$16 | 2 | Assembly $42 for transforms, followed by pose with a pending bit cleared by $08:CA5C. | `04:ABB4`, `04:ABE3`, `04:B0DD`, `04:B0F8`, `04:B778`, `04:B1BB` |
| Body D | +$1A | 4 | Signed movement increments selected independently after the last expansion sample. | `04:B14F`, `04:B152`, `04:B15C`, `04:B15F` |
| Body D | +$2B | 1 | Ground bit two overrides ceiling bit three. | `04:B166`, `04:B168`, `04:B16E` |
| Body D | +$30 | 1 | Weapon gate set on teleport and cleared on return to idle. | `04:B0DF`, `04:B1BD` |
| Body D | +$31 | 2 | Pose directory $05:A4B1. Relative entries 4 and 10 select the two descriptors documented in x2-shared-08ca5c. | `04:ABC4`, `04:ABC7`, `04:B778` |
| Body D | +$34 | 1 | Predecremented teleport delay. Retry sets one. | `04:B102`, `04:B1B6` |
| Body D | +$36 | 1 | Bit one suppresses draw during movement. Bit six tracks the linked suppression path. | `04:B0FC`, `04:B132`, `04:B184`, `04:B1C8` |
| Body D | +$37 | 2 | Horizontal scale. Compared unsigned after each update. | `04:ABBD`, `04:ABFF`, `04:AC01`, `04:B0EA`, `04:B123`, `04:B1A1`, `04:B74E` |
| Body D | +$3A | 2 | Vertical scale. The threshold test uses only the horizontal word. | `04:ABC2`, `04:ABF7`, `04:B0EC`, `04:B11B`, `04:B199`, `04:B753` |
| WRAM | $1F55 | 1 | Tail-loss latch selects the transform script on teleport setup. | `04:AC21`, `04:B0F2`, `04:B0F5` |
| Cx4 window | $7F80 | 18 | Six zero-extended three-byte arguments in memory order. Values 20, 28, horizontal word, 40, 56, vertical word. | `04:B745`, `04:B74B`, `04:B750`, `04:B75B`, `04:B761`, `04:B755`, `04:B766`, `04:B775` |
| Bank $06 | $B1F8 | 6 | Three consumed words from an eight-byte copy row. Last word is $045F. | `08:E3A5`, `08:E3A9`, `08:E3AC` |
| Bank $06 | $B170 | 8 | Count seven, 24-bit source $7F:C040, size $A0 and stride $A0. | `08:E31C`, `08:E322`, `08:E328`, `08:E32E`, `08:E334`, `08:E33A`, `08:E303`, `08:E309` |
| Bank $7F | $C040 | 1120 | Result staging span, seven adjacent rows of 160 bytes. | `08:E3A9`, `08:E3B0`, `08:E322`, `08:E385` |
| Absolute WRAM | $00A4 | 1 | Exclusive byte end for $0500, advanced by 56 modulo 256. | `08:E30F`, `08:E38F`, `08:E397` |
| Absolute WRAM | $0500+Y | 8 | Control $80, destination word $7000+i*$100, count word $A0 and three-byte source $7F:C040+i*$A0. | `04:B78E`, `08:E375`, `08:E37B` |
| Absolute WRAM | $1F38 | 1 | Transfer work units. Add 35 modulo 256 before consumption. | `08:E366`, `08:E36A`, `08:E36D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AB9E` | `A8 AB` | `04` | `04:ABA8` | `04:AB97` | Arrival setup. |
| `04:ABA0` | `F0 AB` | `04` | `04:ABF0` | `04:AB97` | Arrival contraction. |
| `04:ABC5` | `B1 A4` | `05` | `05:A4B1` | `04:ABC4` | Relative pose directory for the two assembly-$42 scripts. |
| `04:B0CD` | `D7 B0` | `04` | `04:B0D7` | `04:B0CA` | Setup and first delay decrement. |
| `04:B0CF` | `02 B1` | `04` | `04:B102` | `04:B0CA` | Delay only. |
| `04:B0D1` | `11 B1` | `04` | `04:B111` | `04:B0CA` | Expansion before recentering. |
| `04:B0D3` | `64 B1` | `04` | `04:B164` | `04:B0CA` | Movement and contact. |
| `04:B0D5` | `92 B1` | `04` | `04:B192` | `04:B0CA` | Contraction and retry. |
| `06:B1F8` | `00 60` | `00` | `00:6000` | `08:E3A5` | Source word for MVN from bank zero. |
| `06:B1FA` | `40 C0` | `7F` | `7F:C040` | `08:E3A9` | Destination word for MVN into bank $7F. |
| `06:B171` | `40 C0 7F` | encoded | `7F:C040` | `08:E322` | Base of the seven rows just copied from device memory. |
| `04:B779` | `5C CA 08` | encoded | `08:CA5C` | `04:B778` | Resolve the pose through bank $05 and launch its $0460-byte transfer through $7E:2689. Return DBR=$06. |
| `04:B783` | `80 26 7E` | encoded | `7E:2680` | `04:B782` | A=$0B, X=1, Y=0 reach the relocated program vector. It polls bit six of $7F5E. |
| `04:B789` | `9B E3 08` | encoded | `08:E39B` | `04:B788` | Copy $0460 bytes from bank-zero offset $6000 with template $0B. |
| `04:B78F` | `03 E3 08` | encoded | `08:E303` | `04:B78E` | Append seven rows using template byte offset $20. |
| `04:ABA9` | `22 DA 00` | encoded | `00:DA22` | `04:ABA8` | Run the actor initialization helper. |
| `04:ABCC` | `DD DC 08` | encoded | `08:DCDD` | `04:ABCB` | Run shared introduction setup. |
| `04:ABD2` | `9D 84 00` | encoded | `00:849D` | `04:ABD1` | Send command $5B through the long wrapper. |
| `04:ABDE` | `57 84 00` | encoded | `00:8457` | `04:ABDD` | Conditional command $27. |
| `04:ABE4` | `90 C6 08` | encoded | `08:C690` | `04:ABE3` | Initialize script zero and pose byte $80. |
| `04:ABEA` | `1E 85 00` | encoded | `00:851E` | `04:ABE9` | Submit command $70. |
| `04:ABEE` | `40 B7` | `04` | `04:B740` | `04:ABED` | First tail jump samples before either subtraction. |
| `04:AC09` | `40 B7` | `04` | `04:B740` | `04:AC08` | Second tail jump. The 30th subtraction still submits (256,256). |
| `04:B0F9` | `90 C6 08` | encoded | `08:C690` | `04:B0F8` | Assembly $42 selects pose zero or one, initially marked pending. |
| `04:B0FD` | `2C B4` | `04` | `04:B42C` | `04:B0FC` | Set bit six of the linked slot +$2C and the body +$36. |
| `04:B100` | `40 B7` | `04` | `04:B740` | `04:B0FF` | First JSR samples unit size once. |
| `04:B10D` | `1E 85 00` | encoded | `00:851E` | `04:B10C` | Submit command $71. |
| `04:B112` | `40 B7` | `04` | `04:B740` | `04:B111` | Second JSR publishes the old pair. |
| `04:B148` | `42 CB 08` | encoded | `08:CB42` | `04:B147` | First independent direction draw. |
| `04:B155` | `42 CB 08` | encoded | `08:CB42` | `04:B154` | Second independent direction draw. |
| `04:B189` | `1E 85 00` | encoded | `00:851E` | `04:B188` | Submit command $70 without a transform on this visit. |
| `04:B18E` | `AF D9 00` | encoded | `00:D9AF` | `04:B18D` | Advance the motion before returning. |
| `04:B1AB` | `42 CB 08` | encoded | `08:CB42` | `04:B1AA` | First smaller value invokes the retry draw. |
| `04:B1C6` | `8F B3` | `04` | `04:B38F` | `04:B1C5` | Select action zero and clear the local phase. |
| `04:B1C9` | `3F B4` | `04` | `04:B43F` | `04:B1C8` | Clear the two linked bit-six flags. |
| `04:B1CC` | `40 B7` | `04` | `04:B740` | `04:B1CB` | Third tail jump uses the already decremented words. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CEFE` | `034EFE` | `04:B14F` | 2 | 2 | 2 | 4 | Horizontal signed word alternatives. Bit one selects the negative entry. |
| `06:CF02` | `034F02` | `04:B15C` | 2 | 2 | 2 | 4 | Vertical signed word alternatives. The second draw is independent. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B740

Shared worker. The two JSR sites resume locally. The JMP sites return through the enclosing state call.

```asm
; Source    M   X   Instruction       Interpretation
04:B740   8   8   REP #$20          ; Widen the accumulator. Keep indexes in byte mode.
04:B742  16   8   LDA #$0014
04:B745  16   8   STA $7F80         ; First argument word 20.
04:B748  16   8   LDA #$001C
04:B74B  16   8   STA $7F83         ; Second word 28.
04:B74E  16   8   LDA $37
04:B750  16   8   STA $7F86         ; Third argument is the sampled horizontal scale.
04:B753  16   8   LDA $3A
04:B755  16   8   STA $7F8F         ; Write the vertical scale to the sixth slot before filling slots four and five.
04:B758  16   8   LDA #$0028
04:B75B  16   8   STA $7F89         ; Fourth argument word 40.
04:B75E  16   8   LDA #$0038
04:B761  16   8   STA $7F8C         ; Fifth word 56.
04:B764  16   8   SEP #$20          ; Narrow for the high bytes and subsequent command ABI.
04:B766   8   8   STZ $7F82         ; Clear the upper byte of each three-byte argument independently.
04:B769   8   8   STZ $7F85
04:B76C   8   8   STZ $7F88
04:B76F   8   8   STZ $7F8B
04:B772   8   8   STZ $7F8E
04:B775   8   8   STZ $7F91         ; The vertical word is also zero-extended.
04:B778   8   8   JSL $08CA5C       ; Resolve the pose through bank $05 and launch its $0460-byte transfer through $7E:2689. Return DBR=$06.
04:B77C   8   8   LDA #$0B
04:B77E   8   8   LDX #$01
04:B780   8   8   LDY #$00
04:B782   8   8   JSL $7E2680       ; A=$0B, X=1, Y=0 reach the relocated program vector. It polls bit six of $7F5E.
04:B786   8   8   LDA #$0B
04:B788   8   8   JSL $08E39B       ; Copy $0460 bytes from bank-zero offset $6000 with template $0B.
04:B78C   8   8   LDX #$20
04:B78E   8   8   JSL $08E303       ; Append seven rows using template byte offset $20.
04:B792   8   8   RTS               ; RTS with D unchanged, DBR=$06, M8/X8, X=$20, Y=A low equal to the published cursor. B=$C4. Z set, N clear. C and V reflect the final cursor addition.
```

### 04:AB95

Introduction selector from x2-magna-centipede.

```asm
; Source    M   X   Instruction       Interpretation
04:AB95   8   8   LDX $02
04:AB97   8   8   JSR ($AB9E,X)     ; Byte offsets zero and two reach the two early tail jumps.
```

### 04:ABA8

Arrival setup. This is already a sampled update.

```asm
; Source    M   X   Instruction       Interpretation
04:ABA8   8   8   JSL $00DA22       ; Run the actor initialization helper.
04:ABAC   8   8   STZ $01
04:ABAE   8   8   LDA #$02
04:ABB0   8   8   STA $02           ; Next call enters the contraction phase.
04:ABB2   8   8   LDA #$42
04:ABB4   8   8   STA $16           ; Select assembly $42.
04:ABB6   8   8   STZ $12
04:ABB8   8   8   REP #$20
04:ABBA  16   8   LDA #$0808
04:ABBD  16   8   STA $37           ; Initial horizontal word $0808.
04:ABBF  16   8   LDA #$0AD8
04:ABC2  16   8   STA $3A           ; Initial vertical word $0AD8.
04:ABC4  16   8   LDA #$A4B1
04:ABC7  16   8   STA $31           ; Pose directory base in bank $05.
04:ABC9  16   8   SEP #$20
04:ABCB   8   8   JSL $08DCDD       ; Run shared introduction setup.
04:ABCF   8   8   LDA #$5B
04:ABD1   8   8   JSL $00849D       ; Send command $5B through the long wrapper.
04:ABD5   8   8   LDA $001F39
04:ABD9   8   8   BEQ $04:ABE1      ; Only a nonzero gate permits the next request.
04:ABDB   8   8   LDA #$27
04:ABDD   8   8   JSL $008457       ; Conditional command $27.
04:ABE1   8   8   LDA #$00
04:ABE3   8   8   JSL $08C690       ; Initialize script zero and pose byte $80.
04:ABE7   8   8   LDA #$70
04:ABE9   8   8   JSL $00851E       ; Submit command $70.
04:ABED   8   8   JMP $B740         ; First tail jump samples before either subtraction.
```

### 04:ABF0

Arrival updates. Horizontal scale alone determines the branch.

```asm
; Source    M   X   Instruction       Interpretation
04:ABF0   8   8   REP #$21          ; Use 16-bit arithmetic with initial carry clear.
04:ABF2  16   8   LDA $3A
04:ABF4  16   8   ADC #$FFAC        ; Subtract 84 modulo 65536.
04:ABF7  16   8   STA $3A
04:ABF9  16   8   LDA $37
04:ABFB  16   8   CLC
04:ABFC  16   8   ADC #$FFC4        ; Subtract 60 with a new clear carry.
04:ABFF  16   8   STA $37
04:AC01  16   8   CMP #$0100        ; Unsigned comparison includes equality.
04:AC04  16   8   SEP #$20
04:AC06   8   8   BCC $04:AC0B      ; After 31 subtractions X scale is 196, so the next code bypasses the worker.
04:AC08   8   8   JMP $B740         ; Second tail jump. The 30th subtraction still submits (256,256).
```

### 04:AC0B

Arrival branch below unit size. The remainder is outside this transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:AC0B   8   8   LDA #$04
04:AC0D   8   8   STA $02           ; Next introduction offset is four.
04:AC0F   8   8   LDA #$3F
04:AC11   8   8   STA $16           ; Return to assembly $3F.
04:AC13   8   8   LDA #$06
04:AC15   8   8   STA $28
04:AC17   8   8   STZ $27
04:AC19   8   8   STZ $36
04:AC1B   8   8   STZ $33
04:AC1D   8   8   STZ $35
04:AC1F   8   8   STZ $39
04:AC21   8   8   STZ $1F55         ; Clear the tail-loss latch.
04:AC24   8   8   REP #$20
04:AC26  16   8   TDC
04:AC27  16   8   STA $1F1F         ; Save the current slot address.
04:AC2A  16   8   LDA #$CEC8
04:AC2D  16   8   STA $20
04:AC2F  16   8   LDA #$0060
04:AC32  16   8   STA $1E
04:AC34  16   8   SEP #$20
04:AC36   8   8   LDA #$04
04:AC38   8   8   STA $26
04:AC3A   8   8   LDA #$3C
04:AC3C   8   8   STA $10           ; Initialize the next wait to sixty.
```

### 04:B0C8

Combat action $12. Select a handler by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
04:B0C8   8   8   LDX $03
04:B0CA   8   8   JMP ($B0CD,X)     ; The five existing dispatch words are also covered in the body study.
```

### 04:B0D7

Setup falls through to delay. Subsequent phase-two visits enter at $B102.

```asm
; Source    M   X   Instruction       Interpretation
04:B0D7   8   8   LDA #$02
04:B0D9   8   8   STA $03           ; Select the delay phase.
04:B0DB   8   8   LDA #$42
04:B0DD   8   8   STA $16
04:B0DF   8   8   STA $30           ; Use $42 for both assembly and the weapon gate.
04:B0E1   8   8   LDA #$01
04:B0E3   8   8   STA $35
04:B0E5   8   8   REP #$20
04:B0E7  16   8   LDA #$0100
04:B0EA  16   8   STA $37           ; Reset both sample words to 256.
04:B0EC  16   8   STA $3A
04:B0EE  16   8   SEP #$20
04:B0F0   8   8   LDA #$00
04:B0F2   8   8   LDX $1F55
04:B0F5   8   8   BEQ $04:B0F8      ; Zero tail-loss latch selects script zero. Otherwise increment to one.
04:B0F7   8   8   INC A
04:B0F8   8   8   JSL $08C690       ; Assembly $42 selects pose zero or one, initially marked pending.
04:B0FC   8   8   JSR $B42C         ; Set bit six of the linked slot +$2C and the body +$36.
04:B0FF   8   8   JSR $B740         ; First JSR samples unit size once.
04:B102   8   8   DEC $34           ; This first decrement consumes one of the ordinary 30 ticks, or the only tick of a retry.
04:B104   8   8   BNE $04:B110      ; Keep waiting without resubmitting the transform.
04:B106   8   8   LDA #$04
04:B108   8   8   STA $03           ; Select expansion on expiry.
04:B10A   8   8   LDA #$71
04:B10C   8   8   JSL $00851E       ; Submit command $71.
04:B110   8   8   RTS
```

### 04:B111

Expansion. Sixty calls starting at unit size.

```asm
; Source    M   X   Instruction       Interpretation
04:B111   8   8   JSR $B740         ; Second JSR publishes the old pair.
04:B114   8   8   REP #$21
04:B116  16   8   LDA $3A
04:B118  16   8   ADC #$002A        ; Add 42 to the vertical scale.
04:B11B  16   8   STA $3A
04:B11D  16   8   LDA $37
04:B11F  16   8   CLC
04:B120  16   8   ADC #$001E        ; Add 30 horizontally.
04:B123  16   8   STA $37
04:B125  16   8   CMP #$0800
04:B128  16   8   SEP #$20
04:B12A   8   8   BCC $04:B163      ; Repeat while the updated unsigned word remains below $0800.
04:B12C   8   8   LDA #$06
04:B12E   8   8   STA $03           ; The first crossing selects phase six.
04:B130   8   8   LDA #$02
04:B132   8   8   TSB $36           ; Set the body draw-suppression bit.
04:B134   8   8   REP #$21
04:B136  16   8   LDA $1E5D
04:B139  16   8   ADC #$0080
04:B13C  16   8   STA $05           ; Set integer X to camera left plus 128. Keep the fractional byte.
04:B13E  16   8   LDA $1E60
04:B141  16   8   CLC
04:B142  16   8   ADC #$0070
04:B145  16   8   STA $08           ; Set integer Y to camera top plus 112.
04:B147  16   8   JSL $08CB42       ; First independent direction draw.
04:B14B  16   8   AND #$0002
04:B14E  16   8   TAX
04:B14F  16   8   LDA $CEFE,X       ; Select +$0400 or -$0400 with bit one.
04:B152  16   8   STA $1A
04:B154  16   8   JSL $08CB42       ; Second independent direction draw.
04:B158  16   8   AND #$0002
04:B15B  16   8   TAX
04:B15C  16   8   LDA $CF02,X       ; Same choice for vertical velocity.
04:B15F  16   8   STA $1C
04:B161  16   8   SEP #$20
04:B163   8   8   RTS
```

### 04:B164

Movement state, including simultaneous contact priority.

```asm
; Source    M   X   Instruction       Interpretation
04:B164   8   8   LDX #$00
04:B166   8   8   LDA $2B
04:B168   8   8   BIT #$04          ; Test ground bit two first.
04:B16A   8   8   BNE $04:B172      ; Ground wins a tie and chooses clear bit seven.
04:B16C   8   8   LDX #$80
04:B16E   8   8   BIT #$08
04:B170   8   8   BEQ $04:B18D      ; Neither contact reaches the movement path.
04:B172   8   8   STX $0000
04:B175   8   8   LDA $33
04:B177   8   8   AND #$7F
04:B179   8   8   ORA $0000
04:B17C   8   8   STA $33           ; Set inversion only for ceiling without ground.
04:B17E   8   8   LDA #$08
04:B180   8   8   STA $03           ; Select reentry for the next visit.
04:B182   8   8   LDA #$02
04:B184   8   8   TRB $36           ; Clear the draw-suppression bit.
04:B186   8   8   LDA #$70
04:B188   8   8   JSL $00851E       ; Submit command $70 without a transform on this visit.
04:B18C   8   8   RTS
```

### 04:B18D

No contact.

```asm
; Source    M   X   Instruction       Interpretation
04:B18D   8   8   JSL $00D9AF       ; Advance the motion before returning.
04:B191   8   8   RTS
```

### 04:B192

Reentry subtracts before the comparison. The retry draw occurs only below unit size.

```asm
; Source    M   X   Instruction       Interpretation
04:B192   8   8   REP #$21
04:B194  16   8   LDA $3A
04:B196  16   8   ADC #$FFAC        ; Subtract 84 from the vertical scale.
04:B199  16   8   STA $3A
04:B19B  16   8   LDA $37
04:B19D  16   8   CLC
04:B19E  16   8   ADC #$FFC4        ; Subtract 60 horizontally.
04:B1A1  16   8   STA $37
04:B1A3  16   8   CMP #$0100
04:B1A6  16   8   SEP #$20
04:B1A8   8   8   BCS $04:B1CB      ; Unsigned equality at $0100 still reaches the tail jump.
04:B1AA   8   8   JSL $08CB42       ; First smaller value invokes the retry draw.
04:B1AE   8   8   AND #$03
04:B1B0   8   8   BNE $04:B1B9      ; Any nonzero low two bits release the attack.
04:B1B2   8   8   STZ $03           ; Zero chooses phase zero again.
04:B1B4   8   8   LDA #$01
04:B1B6   8   8   STA $34           ; Retry setup will consume this one immediately.
04:B1B8   8   8   RTS
```

### 04:B1B9

Exit without another command.

```asm
; Source    M   X   Instruction       Interpretation
04:B1B9   8   8   LDA #$3F
04:B1BB   8   8   STA $16           ; Return to assembly $3F.
04:B1BD   8   8   STZ $30           ; Reopen the weapon gate.
04:B1BF   8   8   LDA #$01
04:B1C1   8   8   STA $2C           ; Seed the attack timer with one.
04:B1C3   8   8   LDA #$00
04:B1C5   8   8   JSR $B38F         ; Select action zero and clear the local phase.
04:B1C8   8   8   JMP $B43F         ; Clear the two linked bit-six flags.
```

### 04:B1CB

Reentry sample.

```asm
; Source    M   X   Instruction       Interpretation
04:B1CB   8   8   JMP $B740         ; Third tail jump uses the already decremented words.
```

### 08:E39B

Use the existing block-copy helper with this worker’s row.

```asm
; Source    M   X   Instruction       Interpretation
08:E39B   8   8   PHB               ; Preserve the ROM parameter bank.
08:E39C   8   8   REP #$30
08:E39E  16  16   AND #$00FF
08:E3A1  16  16   ASL A
08:E3A2  16  16   ASL A
08:E3A3  16  16   ASL A
08:E3A4  16  16   TAX               ; $0B times eight equals $58.
08:E3A5  16  16   LDA $B1A0,X       ; Read source $6000.
08:E3A8  16  16   PHA
08:E3A9  16  16   LDY $B1A2,X       ; Destination $C040.
08:E3AC  16  16   LDA $B1A4,X       ; Count minus one is $045F.
08:E3AF  16  16   PLX
08:E3B0  16  16   MVN $00,$7F       ; Read $00:6000..$645F and write $7F:C040..$C49F.
08:E3B3  16  16   SEP #$30
08:E3B5   8   8   PLB               ; Restore DBR before reading the queue template.
08:E3B6   8   8   RTL
```

### 08:E303

Queue template header. x2-shared-03b364 covers the loop with a different count and stride.

```asm
; Source    M   X   Instruction       Interpretation
08:E303   8   8   LDA $B156,X       ; $B156+$20 supplies stride $00A0.
08:E306   8   8   STA $0006
08:E309   8   8   LDA $B157,X
08:E30C   8   8   STA $0007
08:E30F   8   8   LDY $00A4         ; Y begins at the exclusive byte cursor.
08:E312   8   8   LDA #$00
08:E314   8   8   STA $0000
08:E317   8   8   LDA #$70
08:E319   8   8   STA $0001         ; First destination is VRAM word $7000.
08:E31C   8   8   LDA $B150,X       ; $B150+$20 selects seven rows.
08:E31F   8   8   STA $0002
08:E322   8   8   LDA $B151,X       ; Low byte of source $7F:C040.
08:E325   8   8   STA $0010
08:E328   8   8   LDA $B152,X
08:E32B   8   8   STA $0011
08:E32E   8   8   LDA $B153,X       ; Source bank stays fixed when the low word advances.
08:E331   8   8   STA $0012
08:E334   8   8   LDA $B154,X       ; Row size equals stride for this template.
08:E337   8   8   STA $0004
08:E33A   8   8   LDA $B155,X
08:E33D   8   8   STA $0005
```

### 08:E366

Loop tail. No capacity check against the pending consumer.

```asm
; Source    M   X   Instruction       Interpretation
08:E366   8   8   LDA $1F38
08:E369   8   8   CLC
08:E36A   8   8   ADC $0008
08:E36D   8   8   STA $1F38         ; Add five units per record. Seven records add 35 modulo 256.
08:E370   8   8   REP #$20
08:E372  16   8   LDA $0000
08:E375  16   8   STA $0501,Y       ; Write a VRAM destination word.
08:E378  16   8   LDA $0004
08:E37B  16   8   STA $0503,Y       ; Write byte count $00A0.
08:E37E  16   8   CLC
08:E37F  16   8   LDA $0010
08:E382  16   8   ADC $0006
08:E385  16   8   STA $0010         ; Advance only the source low word by $A0.
08:E388  16   8   SEP #$20
08:E38A   8   8   INC $0001         ; Advance the VRAM word destination by $100.
08:E38D   8   8   TYA
08:E38E   8   8   CLC
08:E38F   8   8   ADC #$08          ; Increment the byte cursor by eight. On the last row this sets final C and V.
08:E391   8   8   TAY
08:E392   8   8   DEC $0002         ; DEC sets N and Z from the count.
08:E395   8   8   BNE $08:E34F
08:E397   8   8   STY $00A4         ; Publish the new exclusive end after the seventh row.
08:E39A   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-pool-fa37-16.md`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-shared-03b364.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/bosses/review/X2-MagnaCentipede.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `tools/parity/test_x2_scene_services.py`

## Open questions

- MagnaCentipedeControl.Begin, Teleport and Shrink match the observed sample order, delay and independent direction draws for normal inputs. SyncBody applies 256 divided by each sampled scale and sets visibility from Hidden. These values do not model Cx4 rasterization, transfer stalls or queue contention. Capture visible bounds and latency across the last expansion and the first visible reentry before asserting display parity.
- The regression runs the real $00:CE41 loader, both pose descriptors, both WRAM command vectors and the seven-record builder with a ready status and synthetic device output. With initial $A4=0 the copied consumer requests seven transfers. With $A4=$C8 it sees an empty queue after wrap, leaving $1F38 unchanged. With $A4=$D0 only the seventh new record drains. Verify which initial cursors occur in play.
- Separate caller probes intercept the worker or stop at the tail jump to measure the 31 arrival samples including setup, 60 expansion samples and 30 qualifying reentry samples. Synthetic inputs select both tail states, simultaneous contacts and both retry outcomes. The tests do not reproduce a full fight, the random stream or the Cx4 result.
