# X3 — Hanging rock release, terrain replacement and impact queue

Static review of X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. Only stage 07 in the checked packages places type 3 ID $34. Event index 32 at (1912,1864) uses subtype 0 and flags 4. Index 74 at (3464,888) uses subtype 1 and flags 0. Roster.cs maps 1 to Cavern and other values to Empty. Native table indexing uses the raw subtype. The support and falling actor are separate instances linked by copied fields, not a persistent owner pointer. A $12 hit starts 64 updates. The child rolls gravity into position before its collision and final landing dispatch. Priority 6 queues an actor pointer before the action. The later CPU consumer reads the coordinates from that slot, with no local rejection of state 4 before the coordinate copy. Whether that last submission actually reaches the display remains unverified. Support row selection adds Y in byte mode, unlike the word subtraction for landing. Both real placements stay within one Y page. The program-bank tables use byte offsets, confirmed by byte loads, SEP #$30 and adjacent state fields. DB=$06 for actor tables. The patch service explicitly installs DB=$05.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor slot | +$01 | 1 | Lifecycle table byte offset. Zero initializes, 2 updates and 4 releases. | `3C:AA18`, `3C:AA34`, `3C:AAB6`, `05:CD72`, `05:CD9D`, `05:CE1F` |
| Actor slot | +$02 | 1 | Even action offset. The support changes 0 to 2 on a field hit. The child changes 0 to 2 on terrain contact. | `3C:AA6D`, `3C:AA8F`, `05:CDC4`, `05:CDDD` |
| Actor slot | +$0B | 1 | Backdrop subtype copied verbatim. Support uses four times this byte plus the row. Landing adds 4 to this byte. | `3C:AAD8`, `3C:AADA`, `3C:AB0E`, `05:CE3B` |
| Actor slot | +$0E | 1 | Camera acceptance is set before the priority handler and can remain set even for a full queue. | `02:D658`, `02:D65F`, `02:D6D3` |
| Actor slot | +$12 | 1 | Queue byte offset $0C for the support, 6 for the projectile. | `3C:AA30`, `05:CD86`, `02:D663` |
| Actor slot | +$20 | 2 | Descriptor in bank $06. Support $C59E, falling $D3E1. | `3C:AA4B`, `05:CD91` |
| Actor slot | +$04 | 3 | Fraction and integer X. Spawn replaces the integer two bytes. | `3C:AAE1`, `02:D795`, `02:D7A2` |
| Actor slot | +$07 | 3 | Fraction and integer Y. A reused slot can supply a nonzero fraction. | `3C:AAE6`, `02:D7AB`, `02:D7BE` |
| Actor slot | +$1C | 2 | Signed 8.8 Y speed, subtracted from position. With no collision adjustment, displacement after n active moves is 32*n*(n+1) subpixels. | `05:CD8C`, `02:D7D9`, `02:D7A9` |
| Actor slot | +$1E | 2 | Signed Y and X acceleration bytes, respectively $40 and 0 for the falling actor. | `05:CD97`, `05:CD99`, `02:D7C6`, `02:D7DC` |
| Support | +$34 | 1 | Countdown of 64. The seventh action starts at 58. The 64th decrements 1 to 0. The 65th schedules cleanup. | `3C:AA8B`, `3C:AA92`, `3C:AA98`, `3C:AAB1`, `3C:AAB6` |
| Support | +$35 | 1 | Row index 0 through 3 for patching. Value 4 is still read during the final effect at count 8. | `3C:AA38`, `3C:AAEE`, `3C:AB13`, `3C:AB1E`, `3C:AB21` |
| Support | +$26 | 3 | Contact value 4, health 5 and receiver 8 from the descriptor. No player-contact call occurs in the two normal support actions. | `02:E182`, `02:E187`, `02:E18C` |
| Falling slot | +$2B | 1 | Any nonzero terrain result arms impact. There is no separate floor-only mask. | `05:CDD7`, `05:CDD9`, `05:CDDD` |
| ROM bank $06 | $C5A8 | 4 | Signed offsets +16, 0, -16 and -32. The final effect indexes the adjacent zero at $C5AC. | `3C:AB01`, `3C:AB24`, `3C:AB2E`, `3C:AB38` |
| ROM bank $06 | $C5AC | 8 | Two groups of four bytes. Incrementing each selected byte gives 1/1/1/1 or 2/2/2/3. No explicit bounds check. | `3C:AB10`, `3C:AB13`, `3C:AB16`, `3C:AB19` |
| ROM bank $05 | $E797 | 26 | Stage 7 has 13 bank-local pointer words by the adjacent row offsets $005E and $0078. These controllers use selectors 1 through 5. | `02:C42F`, `02:C433` |
| Patch descriptor | +$01 | 7 | Repeated commands contain control, X offset, Y offset and payload displacement. Each $86 command yields three horizontal words. A zero control terminates the list. | `02:C473`, `02:C47A`, `02:C493`, `02:C49C`, `02:C4A5`, `02:C4A8` |
| Scratch | $002C | 4 | World X and Y words. Support Y wraps within its page. Landing subtracts from the entire word. | `3C:AAF9`, `3C:AB06`, `05:CE2A`, `05:CE33`, `02:C496`, `02:C49F` |
| Low WRAM | $00EC | 1 | Number of queued priority-6 pointers, limited to 32. | `02:D6CE`, `02:D6D3`, `02:D6DF`, `03:8F17` |
| Low WRAM | $0800 | 64 | Word pointers to live actor slots. Reading +$05 and +$08 after the action can observe a terrain correction. | `02:D6DA`, `03:8F1D`, `03:8F9A`, `03:8F9F` |
| Low WRAM | $1F2F | 1 | Resolved weapon ID. Only $12 with a nonzero scan result activates the countdown. | `3C:AA82`, `3C:AA85`, `3C:AA87` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA97` | `0B FC` | `80` | `80:FC0B` | `80:DD24` | ID $34, table $FA2F + $68. |
| `80:F906` | `AC F9` | `80` | `80:F9AC` | `80:DCBD` | ID $17, table $F8D8 + $2E. |
| `3C:AA1E` | `2A AA` | `3C` | `3C:AA2A` | `3C:AA1A` | Support initialization. |
| `3C:AA20` | `69 AA` | `3C` | `3C:AA69` | `3C:AA1A` | Active support. |
| `3C:AA22` | `77 AA` | `3C` | `3C:AA77` | `3C:AA1A` | Support cleanup. |
| `3C:AA24` | `56 AA` | `3C` | `3C:AA56` | `3C:AA1A` | Resume and enable scanning. |
| `3C:AA26` | `5E AA` | `3C` | `3C:AA5E` | `3C:AA1A` | Resume without resetting +$30. |
| `3C:AA28` | `64 AA` | `3C` | `3C:AA64` | `3C:AA1A` | Offset $0A. |
| `3C:AA73` | `7C AA` | `3C` | `3C:AA7C` | `3C:AA6F` | Wait for the field. |
| `3C:AA75` | `92 AA` | `3C` | `3C:AA92` | `3C:AA6F` | Countdown handler. |
| `05:CD78` | `84 CD` | `05` | `05:CD84` | `05:CD74` | Falling initialization. |
| `05:CD7A` | `BC CD` | `05` | `05:CDBC` | `05:CD74` | Active fall. |
| `05:CD7C` | `CE CD` | `05` | `05:CDCE` | `05:CD74` | Falling cleanup. |
| `05:CD7E` | `AA CD` | `05` | `05:CDAA` | `05:CD74` | Resume at offset 6. |
| `05:CD80` | `B0 CD` | `05` | `05:CDB0` | `05:CD74` | Resume at offset 8. |
| `05:CD82` | `B6 CD` | `05` | `05:CDB6` | `05:CD74` | Resume at offset $0A. |
| `05:CDCA` | `D3 CD` | `05` | `05:CDD3` | `05:CDC6` | Test terrain. |
| `05:CDCC` | `E0 CD` | `05` | `05:CDE0` | `05:CDC6` | Patch and shatter. |
| `3C:AA49` | `9E C5` | `06` | `06:C59E` | `3C:AA48` | Support descriptor in DB=$06. |
| `05:CD8F` | `E1 D3` | `06` | `06:D3E1` | `05:CD8E` | Falling descriptor in DB=$06. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Queue offset $0C exits. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Queue offset 6 appends a pointer. |
| `05:E799` | `C1 EC` | `05` | `05:ECC1` | `02:C433` | Patch 1, three zero words from $05:ED4F. |
| `05:E79B` | `CA EC` | `05` | `05:ECCA` | `02:C433` | Patch 2, three $2D words from $05:ED55. |
| `05:E79D` | `D3 EC` | `05` | `05:ECD3` | `02:C433` | Patch 3, three $2C words from $05:ED5B. |
| `05:E79F` | `DC EC` | `05` | `05:ECDC` | `02:C433` | Patch 4, relative offsets $85, $8B and $91 refer to rows starting at $05:ED61. |
| `05:E7A1` | `F3 EC` | `05` | `05:ECF3` | `02:C433` | Patch 5, relative offsets $80, $86 and $8C refer to rows starting at $05:ED73. |
| `03:8F21` | `70 8F` | `03` | `03:8F70` | `03:8F20` | Convert the referenced slot into a work record. |
| `03:8DE1` | `F9 8E` | `03` | `03:8EF9` | `03:8DE0` | Consume the last group of queues. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal projectile call. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Projectile iteration. |
| `80:FC0C` | `18 AA 3C` | encoded | `3C:AA18` | `80:FC0B` | Support long call. |
| `80:F9AD` | `70 CD 05` | encoded | `05:CD70` | `80:F9AC` | Projectile long call. |
| `3C:AB1B` | `11 C4 02` | encoded | `02:C411` | `3C:AB1A` | Support patch request. |
| `05:CE41` | `11 C4 02` | encoded | `02:C411` | `05:CE40` | Landing patch request. |
| `80:DD5A` | `A0 8D 03` | encoded | `03:8DA0` | `80:DD59` | Read the submitted actors. |
| `05:CDBD` | `C2 D7 02` | encoded | `02:D7C2` | `05:CDBC` | Apply the last motion before landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD1C

Dispatch a type 3 event.

```asm
; Source    M   X   Instruction       Interpretation
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the previous submission bit.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double ID $34 for byte offset $68.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Use the bank-$80 word at $FA97.
```

### 80:FC0B

Hanging support veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FC0B   8   8   JSL $3CAA18       ; Enter the bank-$3C controller.
80:FC0F   8   8   RTS
```

### 3C:AA18

Select support lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA18   8   8   LDX $01
3C:AA1A   8   8   JSR ($AA1E,X)     ; Use +$01 directly as the byte offset into six words.
3C:AA1D   8   8   RTL
```

### 3C:AA2A

Initialize a stationary receiver.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA2A   8   8   JSL $02E15C       ; Read the five-byte event descriptor. ID $34 yields $06:E38D.
3C:AA2E   8   8   LDA #$0C
3C:AA30   8   8   STA $12           ; Set queue offset $0C, the empty handler.
3C:AA32   8   8   LDA #$02
3C:AA34   8   8   STA $01           ; Select active state.
3C:AA36   8   8   STZ $02           ; Wait for an accepted hit.
3C:AA38   8   8   STZ $35           ; Start at support row zero.
3C:AA3A   8   8   STZ $2F           ; Permit field ID $12.
3C:AA3C   8   8   STZ $36           ; Clear local scratch.
3C:AA3E   8   8   STZ $1E           ; Clear vertical acceleration.
3C:AA40   8   8   STZ $1F           ; Clear horizontal acceleration.
3C:AA42   8   8   REP #$20
3C:AA44  16   8   STZ $1C           ; Zero vertical velocity.
3C:AA46  16   8   STZ $1A           ; Zero horizontal velocity.
3C:AA48  16   8   LDA #$C59E
3C:AA4B  16   8   STA $20           ; Use descriptor $06:C59E with half extents 23 and 18.
3C:AA4D  16   8   SEP #$20
3C:AA4F   8   8   LDA #$00
3C:AA51   8   8   JSL $04B967       ; Initialize selector zero.
3C:AA55   8   8   RTS
```

### 3C:AA56

Resume from offset 6.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA56   8   8   LDA #$02
3C:AA58   8   8   STA $01           ; Restore active state.
3C:AA5A   8   8   STZ $30           ; Remove the scan inhibit.
3C:AA5C   8   8   BRA $3C:AA69      ; Continue in this update.
```

### 3C:AA5E

Resume from offset 8.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA5E   8   8   LDA #$02
3C:AA60   8   8   STA $01           ; Restore active state without clearing +$30.
3C:AA62   8   8   BRA $3C:AA69      ; Continue in this update.
```

### 3C:AA64

Special lifecycle entry.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA64   8   8   JSL $02DDF6       ; Delegate offset $0A to the shared service.
3C:AA68   8   8   RTS
```

### 3C:AA69

Submit before the support action.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA69   8   8   JSL $02D636       ; Compute current visibility even though the support has no queue record.
3C:AA6D   8   8   LDX $02
3C:AA6F   8   8   JSR ($AA73,X)     ; Dispatch +$02 at offset 0 or 2.
3C:AA72   8   8   RTS
```

### 3C:AA77

Release a retired support.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA77   8   8   JSL $02D928       ; Clear the actor slot through the ordinary release helper.
3C:AA7B   8   8   RTS
```

### 3C:AA7C

Require a nonzero weapon response and field ID.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA7C   8   8   JSL $04CB74       ; Run the shared weapon pass.
3C:AA80   8   8   BEQ $3C:AA91      ; Ignore a zero response.
3C:AA82   8   8   LDA $1F2F
3C:AA85   8   8   CMP #$12
3C:AA87   8   8   BNE $3C:AA91      ; Reject every ID except $12 in $1F2F.
3C:AA89   8   8   LDA #$40
3C:AA8B   8   8   STA $34           ; Set countdown to 64.
3C:AA8D   8   8   LDA #$02
3C:AA8F   8   8   STA $02           ; Replace the scan action with the countdown.
3C:AA91   8   8   RTS
```

### 3C:AA92

Use the count before decrement.

```asm
; Source    M   X   Instruction       Interpretation
3C:AA92   8   8   LDA $34
3C:AA94   8   8   BEQ $3C:AAB4      ; A zero on entry schedules removal.
3C:AA96   8   8   LDA $34
3C:AA98   8   8   CMP #$3A
3C:AA9A   8   8   BNE $3C:AA9F      ; Only count 58 attempts allocation.
3C:AA9C   8   8   JSR $AAB9         ; Exactly one request on active dispatch 7.
3C:AA9F   8   8   LDA $34
3C:AAA1   8   8   AND #$07
3C:AAA3   8   8   BNE $3C:AAA8      ; Skip effects outside multiples of eight.
3C:AAA5   8   8   JSR $AB21         ; Eight triplets precede any coincident row write. Dispatches 1, 9, 17, 25, 33, 41, 49 and 57 use respective Y deltas +16, 0, 0, -16, -16, -32, -32 and 0.
3C:AAA8   8   8   LDA $34
3C:AAAA   8   8   AND #$0F
3C:AAAC   8   8   BNE $3C:AAB1      ; Skip the row write outside multiples of sixteen.
3C:AAAE   8   8   JSR $AAEE         ; Change rows on dispatches 1, 17, 33 and 49, at counts 64, 48, 32 and 16.
3C:AAB1   8   8   DEC $34           ; Decrement even on allocation failure.
3C:AAB3   8   8   RTS
```

### 3C:AAB4

Schedule cleanup.

```asm
; Source    M   X   Instruction       Interpretation
3C:AAB4   8   8   LDA #$04
3C:AAB6   8   8   STA $01           ; Dispatch 65 selects mode 4. The next normal dispatch reaches $AA77.
3C:AAB8   8   8   RTS
```

### 3C:AAB9

Copy the support into a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
3C:AAB9   8   8   REP #$10
3C:AABB   8  16   JSL $02D8DE       ; Search the eight $40-byte slots starting at $1318.
3C:AABF   8  16   BNE $3C:AAEB      ; Skip all writes on failure. The caller still decrements the count.
3C:AAC1   8  16   INC $0000,X       ; Activate the low status byte.
3C:AAC4   8  16   LDA #$17
3C:AAC6   8  16   STA $000A,X       ; Select projectile $17.
3C:AAC9   8  16   LDA $18
3C:AACB   8  16   STA $0018,X       ; Copy +$18.
3C:AACE   8  16   LDA $16
3C:AAD0   8  16   STA $0016,X       ; Copy the assembly index.
3C:AAD3   8  16   LDA $11
3C:AAD5   8  16   STA $0011,X       ; Copy attributes.
3C:AAD8   8  16   LDA $0B
3C:AADA   8  16   STA $000B,X       ; Copy the raw backdrop subtype.
3C:AADD   8  16   REP #$20
3C:AADF  16  16   LDA $05
3C:AAE1  16  16   STA $0005,X       ; Set only integer X, retaining slot +$04.
3C:AAE4  16  16   LDA $08
3C:AAE6  16  16   STA $0008,X       ; Set only integer Y, retaining +$07.
3C:AAE9  16  16   SEP #$20
3C:AAEB   8  16   SEP #$10          ; Restore byte indices on either exit.
3C:AAED   8   8   RTS
```

### 3C:AAEE

Compute the support row origin and patch selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:AAEE   8   8   LDA $35
3C:AAF0   8   8   TAY               ; Use row 0 through 3 for the signed Y byte.
3C:AAF1   8   8   REP #$21
3C:AAF3  16   8   LDA $05
3C:AAF5  16   8   SEC
3C:AAF6  16   8   SBC #$0010
3C:AAF9  16   8   STA $002C         ; Store integer X minus 16 in absolute scratch.
3C:AAFC  16   8   LDA $08
3C:AAFE  16   8   SEP #$20          ; Retain the high Y byte in B.
3C:AB00   8   8   CLC
3C:AB01   8   8   ADC $C5A8,Y       ; Add the row delta modulo 256 to low Y only.
3C:AB04   8   8   REP #$20
3C:AB06  16   8   STA $002E         ; Store the recombined word with unchanged high byte. Carry cannot cross the page.
3C:AB09  16   8   AND #$00FF
3C:AB0C  16   8   SEP #$20
3C:AB0E   8   8   LDA $0B
3C:AB10   8   8   ASL A
3C:AB11   8   8   ASL A
3C:AB12   8   8   CLC
3C:AB13   8   8   ADC $35           ; Form four times the subtype plus the current row in byte arithmetic.
3C:AB15   8   8   TAY
3C:AB16   8   8   LDA $C5AC,Y       ; Read $06:C5AC plus the computed index.
3C:AB19   8   8   INC A             ; Convert the zero-based value to patch ID 1, 2 or 3.
3C:AB1A   8   8   JSL $02C411       ; Run the stage patch service.
3C:AB1E   8   8   INC $35           ; Advance the row only after the call.
3C:AB20   8   8   RTS
```

### 3C:AB21

Submit one triplet per eight counts.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB21   8   8   LDA $35
3C:AB23   8   8   TAY
3C:AB24   8   8   LDA $C5A8,Y       ; Index 4 at count 8 reads $06:C5AC, the zero at the start of the next table.
3C:AB27   8   8   XBA               ; Pack signed Y into B and signed X into A.
3C:AB28   8   8   LDA #$F0
3C:AB2A   8   8   JSL $02DED5       ; Request the left offset -16.
3C:AB2E   8   8   LDA $C5A8,Y
3C:AB31   8   8   XBA
3C:AB32   8   8   LDA #$00
3C:AB34   8   8   JSL $02DED5       ; Request the middle offset 0.
3C:AB38   8   8   LDA $C5A8,Y
3C:AB3B   8   8   XBA
3C:AB3C   8   8   LDA #$10
3C:AB3E   8   8   JSL $02DED5       ; Request the right offset +16.
3C:AB42   8   8   RTS
```

### 80:DCB3

Dispatch projectile by ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear the previous submission high bit.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double $17 to offset $2E.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Read the bank-$80 word at $F906.
```

### 80:F9AC

Falling actor veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F9AC   8   8   JSL $05CD70       ; Call the separate bank-$05 controller.
80:F9B0   8   8   RTS
```

### 05:CD70

Select projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
05:CD70   8   8   SEP #$30          ; Force byte A and indices.
05:CD72   8   8   LDX $01
05:CD74   8   8   JSR ($CD78,X)     ; Use +$01 directly in the six-word table.
05:CD77   8   8   RTL
```

### 05:CD84

Initialize the released body without movement.

```asm
; Source    M   X   Instruction       Interpretation
05:CD84   8   8   LDA #$06
05:CD86   8   8   STA $12           ; Select queue offset 6.
05:CD88   8   8   REP #$20
05:CD8A  16   8   STZ $1A           ; Reset horizontal speed.
05:CD8C  16   8   STZ $1C           ; Reset vertical speed.
05:CD8E  16   8   LDA #$D3E1
05:CD91  16   8   STA $20           ; Descriptor $06:D3E1 has half extents 16 and 20.
05:CD93  16   8   SEP #$20
05:CD95   8   8   LDA #$40
05:CD97   8   8   STA $1E           ; Apply 64 subpixels per update squared.
05:CD99   8   8   STZ $1F           ; No horizontal acceleration.
05:CD9B   8   8   LDA #$02
05:CD9D   8   8   STA $01           ; Select active state.
05:CD9F   8   8   STZ $02           ; Begin with terrain probing.
05:CDA1   8   8   STZ $03           ; Clear nested state.
05:CDA3   8   8   LDA #$00
05:CDA5   8   8   JSL $04B967       ; Initialize selector zero.
05:CDA9   8   8   RTS
```

### 05:CDAA

Resume projectile motion.

```asm
; Source    M   X   Instruction       Interpretation
05:CDAA   8   8   LDA #$02
05:CDAC   8   8   STA $01           ; Restore mode 2.
05:CDAE   8   8   BRA $05:CDBC      ; Enter the active path immediately.
```

### 05:CDB0

Resume projectile motion.

```asm
; Source    M   X   Instruction       Interpretation
05:CDB0   8   8   LDA #$02
05:CDB2   8   8   STA $01           ; Restore mode 2.
05:CDB4   8   8   BRA $05:CDBC      ; Enter the active path immediately.
```

### 05:CDB6

Resume projectile motion.

```asm
; Source    M   X   Instruction       Interpretation
05:CDB6   8   8   LDA #$02
05:CDB8   8   8   STA $01           ; Restore mode 2.
05:CDBA   8   8   BRA $05:CDBC      ; Enter the active path immediately.
```

### 05:CDBC

Integrate and submit before either projectile action.

```asm
; Source    M   X   Instruction       Interpretation
05:CDBC   8   8   JSL $02D7C2       ; Subtract the signed gravity byte from stored Y speed, then subtract that speed from Y.
05:CDC0   8   8   JSL $02D636       ; Use the proposed position for the camera test.
05:CDC4   8   8   LDX $02
05:CDC6   8   8   JSR ($CDCA,X)     ; Select terrain or impact via the byte at +$02.
05:CDC9   8   8   RTS
```

### 05:CDCE

Return the projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
05:CDCE   8   8   JSL $02D933       ; The next mode-4 update clears the projectile status.
05:CDD2   8   8   RTS
```

### 05:CDD3

Arm a landing on any terrain response.

```asm
; Source    M   X   Instruction       Interpretation
05:CDD3   8   8   JSL $04C0F7       ; Resolve terrain after the submission request.
05:CDD7   8   8   LDA $2B
05:CDD9   8   8   BEQ $05:CDDF      ; Zero flags leave probing active.
05:CDDB   8   8   LDA #$02
05:CDDD   8   8   STA $02           ; Set action 2 without clearing velocity. The next update still integrates first.
05:CDDF   8   8   RTS
```

### 05:CDE0

Patch the landing and attempt eight fragments.

```asm
; Source    M   X   Instruction       Interpretation
05:CDE0   8   8   JSR $CE22         ; Apply the landing before fragment requests.
05:CDE3   8   8   LDA #$02
05:CDE5   8   8   STA $0000         ; Set fragment priority 2.
05:CDE8   8   8   LDA #$2D
05:CDEA   8   8   STA $0001         ; The value $2D has no bits in the orientation mask $C0.
05:CDED   8   8   LDA #$08
05:CDEF   8   8   JSL $02D9C0       ; Try selector 8.
05:CDF3   8   8   LDA #$09
05:CDF5   8   8   JSL $02D9C0       ; Try selector 9.
05:CDF9   8   8   LDA #$0A
05:CDFB   8   8   JSL $02D9C0       ; Try selector 10.
05:CDFF   8   8   LDA #$0B
05:CE01   8   8   JSL $02D9C0       ; Try selector 11.
05:CE05   8   8   LDA #$08
05:CE07   8   8   JSL $02D9C0       ; Repeat selector 8 without testing carry.
05:CE0B   8   8   LDA #$09
05:CE0D   8   8   JSL $02D9C0       ; Repeat selector 9.
05:CE11   8   8   LDA #$0A
05:CE13   8   8   JSL $02D9C0       ; Repeat selector 10.
05:CE17   8   8   LDA #$0B
05:CE19   8   8   JSL $02D9C0       ; Repeat selector 11. Failure never aborts the sequence.
05:CE1D   8   8   LDA #$04
05:CE1F   8   8   STA $01           ; Set mode 4 after submission. The slot remains allocated until cleanup.
05:CE21   8   8   RTS
```

### 05:CE22

Position the landing relative to the last movement.

```asm
; Source    M   X   Instruction       Interpretation
05:CE22   8   8   REP #$21
05:CE24  16   8   LDA $05
05:CE26  16   8   SEC
05:CE27  16   8   SBC #$0010
05:CE2A  16   8   STA $002C         ; Store integer X minus 16.
05:CE2D  16   8   LDA $08
05:CE2F  16   8   SEC
05:CE30  16   8   SBC #$0020
05:CE33  16   8   STA $002E         ; Subtract 32 from the full Y word, including any page borrow.
05:CE36  16   8   AND #$00FF
05:CE39  16   8   SEP #$20
05:CE3B   8   8   LDA $0B
05:CE3D   8   8   CLC
05:CE3E   8   8   ADC #$04          ; Subtype 0 or 1 selects patch 4 or 5.
05:CE40   8   8   JSL $02C411       ; Apply a three-row patch.
05:CE44   8   8   RTS
```

### 02:C411

Resolve the current stage patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30
02:C414   8   8   XBA               ; Zero B by swapping across a zero load.
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the byte selector before widening Y.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Select DB=$05 for the directory and relative payloads.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero for scratch.
02:C424   8   8   REP #$31          ; Widen A and indices.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A             ; Stage 7 becomes offset $0E. The masked stage cannot set carry on doubling.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add row displacement $005E from $05:E747 to the doubled selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read a bank-$05 address from $E797 plus twice the selector.
02:C436  16  16   STA $20           ; Save the descriptor base.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize the first layer destination.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Copy the first layer parameter.
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; Process a nonzero initial word.
02:C44B  16  16   JMP $C4EB         ; Otherwise restore the caller context.
```

### 02:C44E

Decode one seven-byte patch command.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; All five selected descriptors begin with 1. Carry set keeps the foreground and zero bias.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; The alternate layer uses a different destination.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE         ; Copy its parameter.
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28           ; Save bias zero for the foreground.
02:C462  16  16   LDY #$0001        ; The first command follows the layer byte.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset first-visible state per command.
02:C46A  16  16   STZ $1FE4         ; Reset the visible cell count.
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Default to updating scratch X at offset zero.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F
02:C478  16  16   BEQ $02:C4EB      ; A masked zero ends the command list.
02:C47A  16  16   LSR A             ; For $86 the masked value 6 shifts to three cells.
02:C47B  16  16   BCC $02:C486      ; Bit zero clear means horizontal advance.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; For an odd command, select scratch Y at offset 2 instead.
02:C486  16  16   STX $08           ; Store the transfer stride.
02:C488  16  16   STA $0A           ; Save the cell count.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain command bits 7 and 0 separately.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; Add the signed X word to the prepared X.
02:C498  16  16   STA $00           ; Install the current cell X.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; Add the signed Y word to the prepared Y.
02:C4A1  16  16   STA $02           ; Install the current cell Y.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the payload displacement to the descriptor base, not the current command.
02:C4AA  16  16   STA $24           ; Store the resolved bank-$05 payload address.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Nonzero bias selects the alternate layer.
02:C4B3  16  16   JSL $04BF1B       ; Resolve a foreground map offset.
02:C4B7  16  16   BRA $02:C4BD      ; Join the shared cell write.
```

### 02:C4B9

Alternate layer branch.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; Not selected by the five stage 7 descriptors.
```

### 02:C4BD

Apply each word before checking screen coverage.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Restore the next command offset.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the layer bias to the returned map offset.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read the next map word.
02:C4C4  16  16   STA $7E2800,X     ; Write WRAM before any transfer visibility test.
02:C4C8  16  16   JSR $C4EF         ; Check whether the written cell contributes to a pending screen update.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the source by two bytes.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Zero selects X for these commands.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Move the selected coordinate by 16 pixels.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Repeat for all three words.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; No qualifying cells bypasses the follow-up request.
02:C4E5  16  16   JSR $C55A         ; Process the visible part of the command.
02:C4E8  16  16   JMP $C467         ; Continue at the next seven-byte command.
```

### 02:C4EB

Unwind the patch service.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DB.
02:C4EC  16  16   PLD               ; Restore the actor direct page.
02:C4ED  16  16   PLP               ; Restore the saved register widths.
```

### 02:C4EE

Return to the actor.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Both rock callers entered with byte registers.
```

### 02:C4EF

Classify the cell for the follow-up transfer.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EF  16  16   JSR $C509         ; Use flags from the coordinate test.
02:C4F2  16  16   BEQ $02:C4F6      ; Equality counts as visible before carry is tested. This includes the X upper boundary where Y was not examined.
02:C4F4  16  16   BCS $02:C508      ; Greater-than rejects the transfer only. The map write has occurred.
02:C4F6  16  16   INC $1FE4         ; Count a qualifying word.
02:C4F9  16  16   LDA $1FE6
02:C4FC  16  16   BNE $02:C508      ; Only the first such word starts the transfer parameters.
02:C4FE  16  16   INC $1FE6         ; Latch first-word processing.
02:C501  16  16   LDA $24
02:C503  16  16   STA $1C           ; Preserve that payload address.
02:C505  16  16   JSR $C719         ; Prepare the following transfer.
02:C508  16  16   RTS
```

### 02:C509

Check cell centers against the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:C509  16  16   LDA #$1E5D
02:C50C  16  16   STA $14           ; Use the primary X address by default.
02:C50E  16  16   LDA #$1E60
02:C511  16  16   STA $18           ; Use the primary Y address.
02:C513  16  16   LDA $28
02:C515  16  16   BEQ $02:C521      ; Zero layer bias keeps the foreground camera.
02:C517  16  16   LDA #$1E9D
02:C51A  16  16   STA $14           ; Install alternate X.
02:C51C  16  16   LDA #$1EA0
02:C51F  16  16   STA $18           ; Install alternate Y.
02:C521  16  16   LDA ($14)
02:C523  16  16   CLC
02:C524  16  16   ADC #$0080
02:C527  16  16   STA $22           ; Store camera X plus 128.
02:C529  16  16   LDA $00
02:C52B  16  16   AND #$FFF0
02:C52E  16  16   CLC
02:C52F  16  16   ADC #$0008
02:C532  16  16   SEC
02:C533  16  16   SBC $22
02:C535  16  16   CLC
02:C536  16  16   ADC #$0098
02:C539  16  16   CMP #$0130        ; Compare aligned X plus 32 minus camera X against 304 using word arithmetic.
02:C53C  16  16   BCS $02:C559      ; At or above 304 return immediately with X comparison flags.
02:C53E  16  16   LDA ($18)
02:C540  16  16   CLC
02:C541  16  16   ADC #$0070
02:C544  16  16   STA $22           ; Store camera Y plus 112.
02:C546  16  16   LDA $02
02:C548  16  16   AND #$FFF0
02:C54B  16  16   CLC
02:C54C  16  16   ADC #$0008
02:C54F  16  16   SEC
02:C550  16  16   SBC $22
02:C552  16  16   CLC
02:C553  16  16   ADC #$0078
02:C556  16  16   CMP #$00F0        ; Compare aligned Y plus 16 minus camera Y against 240. Equality is accepted by the caller.
02:C559  16  16   RTS
```

### 04:BF1B

Resolve the foreground cell.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Enter with 16-bit A and indices. Return a byte offset in A.
04:BF1E  16  16   RTL
```

### 04:BF2F

Convert world coordinates to a scene-relative byte address.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the low word of the scene table pointer.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Set its bank byte to $7E.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04           ; Each local 16-pixel row contributes 32 bytes.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Add twice the local column for the map-word offset.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F
04:BF57  16  16   STA $04           ; Retain five bits of the scene column.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04
04:BF64  16  16   TAY               ; Y is the scene row times 32 plus the column.
04:BF65  16  16   LDA [$10],Y       ; Read the scene number through $7E:E800.
04:BF67  16  16   AND #$00FF
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; The swap and shift multiply the byte index by 512.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the intra-scene byte offset for storage relative to $7E:2800.
04:BF70  16  16   TAX
04:BF71  16  16   RTS
```

### 02:D636

Test proposed integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject X outside camera-relative [-32,287].
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept Y in [-32,255] after adding the margin.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the submission byte on rejection.
02:D65A   8   8   RTL
```

### 02:D65B

Select the queue even for a nondrawing receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set +$0E to $81 before testing capacity.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; A nonnegative priority is already a byte offset.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Index the bank-$02 queue handler table.
```

### 02:D68E

Priority $0C.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; Return with +$0E set but no pointer appended for the support.
```

### 02:D6CE

Priority $06.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; A full queue of 32 skips submission without undoing +$0E.
02:D6D5   8   8   ASL A
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC               ; Read the current projectile direct page.
02:D6DA  16   8   STA $0800,X       ; Append a 16-bit pointer at $0800 plus twice the count. Coordinates are not copied here.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Count the new entry.
02:D6E2   8   8   RTL
```

### 80:D9B1

Choose the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero selects the ordinary loop.
80:D9B6   8   8   JSR $DC7B         ; Nonzero calls another loop.
80:D9B9   8   8   BRA $80:D9BE      ; Both paths resume at $D9BE.
```

### 80:D9BB

Run ordinary projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Call the ascending projectile loop.
```

### 80:DC59

Select the projectile direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD               ; Bind this slot.
80:DC5F  16   8   SEP #$30          ; Select byte registers.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Bypass inactive entries.
80:DC65   8   8   JSR $DCA9         ; Save the prior position before dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A mode change enters the alternate loop.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Advance by 64 up to the exclusive $1518 limit.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Save previous coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save integer X in +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save integer Y in +$24. Fall through to $DCB3 with word A.
```

### 80:9D67

One verified frame-service order.

```asm
; Source    M   X   Instruction       Interpretation
80:9D67   8   8   JSR $D957         ; Call the update service containing the projectile scan.
80:9D6A   8   8   JSR $DD59         ; Only after it returns, process the queued pointers. This example does not by itself identify the active stage 7 phase.
```

### 80:DD59

Call the submission consumer.

```asm
; Source    M   X   Instruction       Interpretation
80:DD59   8   8   JSL $038DA0       ; Enter the bank-$03 reader.
80:DD5D   8   8   RTS
```

### 03:8DA0

Set reader widths and initialize the output count.

```asm
; Source    M   X   Instruction       Interpretation
03:8DA0   8   8   PHP
03:8DA1   8   8   SEP #$20          ; Set byte A.
03:8DA3   8   8   REP #$10          ; Set word indices for actor pointers.
03:8DA5   8  16   JSR $8FED         ; Run the first setup service.
03:8DA8   8  16   JSR $919F         ; Run the second setup service.
03:8DAB   8  16   JSR $92BF         ; Run the third setup service.
03:8DAE   8  16   LDX $1E5D
03:8DB1   8  16   STX $6621         ; Record camera X.
03:8DB4   8  16   LDX $1E60
03:8DB7   8  16   STX $6623         ; Record camera Y.
03:8DBA   8  16   LDA $E4
03:8DBC   8  16   STA $6626
03:8DBF   8  16   LDA $E7
03:8DC1   8  16   STA $6625
03:8DC4   8  16   REP #$20
03:8DC6  16  16   LDA $E4
03:8DC8  16  16   ASL A
03:8DC9  16  16   ASL A
03:8DCA  16  16   STA $6627
03:8DCD  16  16   SEP #$20
03:8DCF   8  16   LDA $E6
03:8DD1   8  16   STA $6629
03:8DD4   8  16   STZ $6620         ; Reset the output record counter.
03:8DD7   8  16   JSR $8EB3         ; Process earlier queues.
03:8DDA   8  16   JSR $8F3F         ; Process the next group.
03:8DDD   8  16   JSR $8FE2         ; Process the intermediate group.
03:8DE0   8  16   JSR $8EF9         ; Continue to the queues that include priority 6.
```

### 03:8EF9

Finish the preceding queue.

```asm
; Source    M   X   Instruction       Interpretation
03:8EF9   8  16   STZ $0E
03:8EFB   8  16   LDA #$00
03:8EFD   8  16   XBA
03:8EFE   8  16   LDA $0E
03:8F00   8  16   CMP $EB
03:8F02   8  16   BCS $03:8F10      ; When this queue is exhausted, continue at $8F10.
03:8F04   8  16   ASL A
03:8F05   8  16   TAY
03:8F06   8  16   LDX $07C0,Y
03:8F09   8  16   JSR $8F70         ; Pass this entry to the shared record builder.
03:8F0C   8  16   INC $0E
03:8F0E   8  16   BRA $03:8EFB      ; Repeat with the incremented index.
```

### 03:8F10

Consume the priority 6 queue.

```asm
; Source    M   X   Instruction       Interpretation
03:8F10   8  16   STZ $0E           ; Start at index zero.
03:8F12   8  16   LDA #$00
03:8F14   8  16   XBA
03:8F15   8  16   LDA $0E
03:8F17   8  16   CMP $EC
03:8F19   8  16   BCS $03:8F27      ; Stop at the byte count $EC.
03:8F1B   8  16   ASL A
03:8F1C   8  16   TAY
03:8F1D   8  16   LDX $0800,Y       ; Read the word at $0800 plus twice the index into X.
03:8F20   8  16   JSR $8F70         ; Use X directly as the current slot address.
03:8F23   8  16   INC $0E
03:8F25   8  16   BRA $03:8F12      ; Repeat for the next pointer.
```

### 03:8F70

Read live slot data into a 16-byte work record.

```asm
; Source    M   X   Instruction       Interpretation
03:8F70   8  16   LDA #$00
03:8F72   8  16   XBA
03:8F73   8  16   LDA $6620
03:8F76   8  16   INC $6620         ; Advance the output record count.
03:8F79   8  16   REP #$20
03:8F7B  16  16   AND #$00FF
03:8F7E  16  16   ASL A
03:8F7F  16  16   ASL A
03:8F80  16  16   ASL A
03:8F81  16  16   ASL A
03:8F82  16  16   TAY               ; Use the previous index times 16 as the destination offset.
03:8F83  16  16   SEP #$20
03:8F85   8  16   LDA $11,X
03:8F87   8  16   AND #$C0
03:8F89   8  16   STA $6226,Y       ; Copy the upper attribute bits.
03:8F8C   8  16   LDA $11,X
03:8F8E   8  16   AND #$3F
03:8F90   8  16   STA $6224,Y       ; Copy the lower six bits.
03:8F93   8  16   LDA $18,X
03:8F95   8  16   STA $6225,Y       ; Copy the slot parameter.
03:8F98   8  16   REP #$20
03:8F9A  16  16   LDA $05,X
03:8F9C  16  16   STA $6220,Y       ; Copy integer X from the referenced actor now.
03:8F9F  16  16   LDA $08,X
03:8FA1  16  16   STA $6222,Y       ; Copy current integer Y. No mode-4 check precedes these coordinate copies.
```

### 02:E15C

Resolve the five-byte support initialization record.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the word at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert ID $34 to zero-based index $33.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the saved index to four times itself, giving $00FF.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Zero X speed.
02:E175  16  16   STZ $1C           ; Zero Y speed.
02:E177  16  16   STZ $1E           ; Clear both accelerations.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select mode 2.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Read raw contact value 4 from $06:E38F.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Read health 5.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Read receiver 8.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Read the first descriptor byte from $06:E38D.
02:E193   8  16   LDA $E28F,X
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Use the second byte as an unsigned resource index.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the resolved property.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Copy flags.
02:E1A7   8  16   STZ $10           ; Clear the adjacent field.
02:E1A9   8  16   SEP #$30          ; Restore byte registers.
02:E1AB   8   8   RTL
```

### 02:D7C2

Apply the stored acceleration before integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; If bit 7 is set, sign-extend the Y acceleration byte.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; The subtract followed by two's complement produces old Y speed minus $0040.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Apply the same sign extension to X.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; The zero X acceleration preserves the speed.
02:D7F1  16   8   BRA $02:D78F      ; Enter the common integrator after its status save.
```

### 02:D78F

Integrate signed 8.8 speeds into 24-bit coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add X speed to the fraction and low pixel byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Negative speed supplies $FF as the extension.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Store the high byte including carry.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the newly negative speed for downward motion.
02:D7AB  16   8   STA $07           ; Write the low word, keeping fractional precision.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Clear extension scratch.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Nonnegative speed keeps extension zero.
02:D7B6   8   8   DEC $0000         ; Negative speed sets the extension to $FF.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Store the Y high byte including borrow.
02:D7C0   8   8   PLP               ; Restore the status saved at $D7C2.
```

### 02:D7C1

Return from motion.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The falling actor enters with byte A and indices.
```

### 02:D9C0

Allocate one fragment without a random orientation draw.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Save the requested selector.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; Set effect ID $2B.
02:D9CD   8  16   JSL $02D859       ; Request a small-effect slot.
02:D9D1   8  16   BNE $02:DA18      ; Failure skips initialization.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X       ; Activate this slot.
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X       ; Copy +$16.
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X       ; Copy +$18.
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X       ; Copy priority from scratch $0000.
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Set effect ID.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X       ; Set subtype 8 through 11.
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0          ; Mask $2D by $C0, yielding zero.
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X       ; The XOR therefore copies the source flags unchanged.
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C         ; Clear the absolute scratch word at $000C.
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X       ; Copy integer X.
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy integer Y.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Expose the slot address in scratch.
02:DA15   8  16   PLP               ; Restore caller flags before clearing carry.
```

### 02:DA16

Report success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Return C clear.
02:DA17   8   8   RTL
```

### 02:DA18

Restore the failed caller.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Recover the original status.
```

### 02:DA19

Report failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Return C set. The falling actor does not branch on it.
02:DA1A   8   8   RTL
```

### 02:D859

Find the first free effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; First slot is $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Require a zero status word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Stop before $1D18 after 40 candidates.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Failure returns nonzero.
02:D872   8  16   RTL
```

### 02:D8C1

Return an available effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z explicitly, leaving word X as the slot pointer.
02:D8C3   8  16   RTL
```

### 02:D933

Clear the falling actor on the next removal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Free the status and mode word.
02:D937  16   8   STZ $02           ; Clear both action bytes.
02:D939  16   8   STZ $0E           ; Clear visibility and its neighbor.
02:D93B  16   8   STZ $2C           ; Clear scratch +$2C/2D. Neither coordinate fraction is touched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D928

Clear the support after mode 4 dispatches.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear status and lifecycle.
02:D92C  16   8   STZ $02           ; Clear actions.
02:D92E  16   8   STZ $0E           ; Clear visibility and the next byte.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-HangingRock.md`
- `XSharp.Enemies.X3/Enemies/Functional/HangingRock.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Tests/X3HangingRockTests.cs`
- `tests/XSharp.LevelSmoke/LevelAnimationSmoke.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`

## Open questions

- The CPU queue establishes when coordinates are read, not a displayed frame. In original-slot mode X3ProjectileSlots.Retire hides the managed projectile immediately. The native queued pointer can still supply coordinates on the impact update if retained until consumption. Verify a normal stage 07 frame including queue occupancy, slot state and display output before changing visibility. The native camera test precedes terrain correction. FallingRock.OnThink evaluates InDrawWindow after applying the corrected position when probing, which could change a boundary decision.
- HangingRock.OnThink uses a full coordinate addition for row Y. Across a page boundary this differs from $3C:AB01. The observed placements have low Y bytes $48 and $78, so their four rows do not cross a page. FallingRock also has a world-height retirement guard with no corresponding local check in $05:CDD3. Neither difference establishes a defect in these rooms.
- The C# receiver sets contact damage to zero whereas the shared native initializer loads 4. This is a storage difference only. The ordinary support paths do not run a player-contact pass. Native mode 4 is selected after the zero-count test, while the managed receiver calls Kill there. The host slot-release schedule needs separate measurement.
- The package and regression sources establish intended placements and checks. No build, emulator, live comparison, effect allocation stress test or runtime stage replay was performed.
