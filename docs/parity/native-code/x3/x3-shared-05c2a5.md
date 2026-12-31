# X3 — Vile fortress deadline, digit scheduling and shared palette target

$05:C2A5 (headerless file offset $02C2A5). The Trapper review identified a different actor at $05:C109. This is stage $09 event $40. Both roles of the countdown copy the same 224 bytes before consulting their parameter. Only the units role initializes and decrements the word at $7F:CDA4. The tens role has an independent phase and screen transfer. In ascending slot order, a later child misses the tens transfer at 540 remaining, while a newly allocated earlier child misses it at 539. These are CPU probes with synthetic slot layouts. DBR=$06, D=$0D18 + $40*n for n=0..14, binary M8/X8 at the actor dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D | +$0B | 1 | Zero owns the clock. One is the tens child. | `05:C12C`, `05:C231` |
| Enemy D | +$34 | 2 | Local interval. Both begin at 60. Tens refills with 600. | `05:C144`, `05:C15A`, `05:C1AD`, `05:C202` |
| Enemy D | +$36 | 1 | Displayed digit, independent of upload. | `05:C14C`, `05:C16A`, `05:C1B8`, `05:C1CF`, `05:C206` |
| Enemy D | +$37 | 1 | Stops local decrement, while the transfer and comparison paths remain reachable. | `05:C19C`, `05:C1EF`, `05:C1F5`, `05:C21C` |
| Enemy D | +$38 | 1 | Tens role byte offset in the color schedule. | `05:C164`, `05:C2B8`, `05:C2E3` |
| Enemy D | +$39 | 1 | Owner byte offset in the command schedule, read before decrement. | `05:C30F`, `05:C326`, `05:C328` |
| Bank $7F | $CDA4 | 2 | Global deadline written by the owner, also compared by the child. | `05:C13D`, `05:C1A2`, `05:C1A7`, `05:C2BF`, `05:C318` |
| Bank $7F | $C960 | 224 | Color target for entries 16 through 127. | `05:C2B1`, `05:C2D6` |
| Page zero | $A5 | 1 | Unbounded byte cursor for the $0600 command buffer. | `05:C341`, `05:C374` |
| Low WRAM | $1F5D | 1 | Bit one protects against the terminal damage request. | `05:C1DD`, `05:C1E0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FAAF` | `47 FC` | `00` | `00:FC47` | `00:DD24` | Event $40. The placed body has parameter zero. |
| `05:C10F` | `1B C1` | `05` | `05:C11B` | `05:C10B` | Initialize. |
| `05:C111` | `7F C1` | `05` | `05:C17F` | `05:C10B` | Active. |
| `05:C113` | `90 C1` | `05` | `05:C190` | `05:C10B` | Release. |
| `05:C115` | `6D C1` | `05` | `05:C16D` | `05:C10B` | Resume. |
| `05:C117` | `73 C1` | `05` | `05:C173` | `05:C10B` | Resume. |
| `05:C119` | `79 C1` | `05` | `05:C179` | `05:C10B` | Resume. |
| `05:C134` | `38 C1` | `05` | `05:C138` | `05:C130` | Units and deadline. |
| `05:C136` | `55 C1` | `05` | `05:C155` | `05:C130` | Tens and tint. |
| `05:C18C` | `99 C1` | `05` | `05:C199` | `05:C181` | Units. |
| `05:C18E` | `F2 C1` | `05` | `05:C1F2` | `05:C181` | Tens. |
| `00:FC48` | `09 C1 05` | encoded | `05:C109` | `00:FC47` | Countdown body. |
| `05:C11C` | `5C E1 02` | encoded | `02:E15C` | `05:C11B` | Common actor setup. |
| `05:C12A` | `A5 C2` | `05` | `05:C2A5` | `05:C129` | Palette target copy. |
| `05:C14F` | `E8 C2` | `05` | `05:C2E8` | `05:C14E` | Prepare display. |
| `05:C152` | `1F C2` | `05` | `05:C21F` | `05:C151` | Reserve tens. |
| `05:C189` | `47 C2` | `05` | `05:C247` | `05:C188` | Burst. |
| `05:C19A` | `0D C3` | `05` | `05:C30D` | `05:C199` | Owner command clock. |
| `05:C1CA` | `2D C3` | `05` | `05:C32D` | `05:C1C9` | Units. |
| `05:C1DB` | `2D C3` | `05` | `05:C32D` | `05:C1DA` | Last units change. |
| `05:C1EA` | `65 D0 04` | encoded | `04:D065` | `05:C1E9` | Timeout damage. |
| `05:C1F3` | `B8 C2` | `05` | `05:C2B8` | `05:C1F2` | Tint. |
| `05:C217` | `2D C3` | `05` | `05:C32D` | `05:C216` | Tens. |
| `05:C222` | `A7 D8 02` | encoded | `02:D8A7` | `05:C221` | Enemy allocator. |
| `05:C252` | `59 D8 02` | encoded | `02:D859` | `05:C251` | Small record allocator. |
| `05:C274` | `35 BE 04` | encoded | `04:BE35` | `05:C273` | X draw. |
| `05:C285` | `35 BE 04` | encoded | `04:BE35` | `05:C284` | Y draw. |
| `05:C29D` | `67 B9 04` | encoded | `04:B967` | `05:C29C` | Burst animation. |
| `05:C2D7` | `16 E0 02` | encoded | `02:E016` | `05:C2D6` | Advance colors. |
| `05:C2F3` | `FF B4 00` | encoded | `00:B4FF` | `05:C2F2` | Transfer program. |
| `05:C323` | `2B 80 01` | encoded | `01:802B` | `05:C322` | Alarm command. |
| `06:C84E` | `62 C8` | `06` | `06:C862` | `05:C339` | Transfer for digit 0. |
| `06:C850` | `6A C8` | `06` | `06:C86A` | `05:C339` | Transfer for digit 1. |
| `06:C852` | `72 C8` | `06` | `06:C872` | `05:C339` | Transfer for digit 2. |
| `06:C854` | `7A C8` | `06` | `06:C87A` | `05:C339` | Transfer for digit 3. |
| `06:C856` | `82 C8` | `06` | `06:C882` | `05:C339` | Transfer for digit 4. |
| `06:C858` | `8A C8` | `06` | `06:C88A` | `05:C339` | Transfer for digit 5. |
| `06:C85A` | `92 C8` | `06` | `06:C892` | `05:C339` | Transfer for digit 6. |
| `06:C85C` | `9A C8` | `06` | `06:C89A` | `05:C339` | Transfer for digit 7. |
| `06:C85E` | `A2 C8` | `06` | `06:C8A2` | `05:C339` | Transfer for digit 8. |
| `06:C860` | `AA C8` | `06` | `06:C8AA` | `05:C339` | Transfer for digit 9. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C76E` | `03476E` | `05:C2B1` | 224 | 1 | 1 | 224 | Saved target colors, ending immediately before the digit directory. |
| `06:C6FC` | `0346FC` | `05:C2BC` | 21 | 2 | 2 | 42 | Twenty accepted deadlines and the first unreachable next deadline in the uninterrupted countdown. |
| `06:C73C` | `03473C` | `05:C315` | 27 | 2 | 2 | 54 | Positive deadlines, one zero and the next unmatched comparison. The last two reads overlap the color source. |
| `06:C862` | `034862` | `05:C345`, `05:C357`, `05:C367`, `05:C367`, `05:C367`, `05:C367`, `05:C345` | 10 | 8 | 1 + 2 + 1 + 1 + 1 + 1 + 1 | 80 | Directory `06:C84E`, entry `05:C32D`. Readers in byte order. Ten decimal selectors from the stage 09 deadline. Read the length, the destination word, four payload bytes and the zero terminator. The second count read is the terminator. Changing the tens adjustment or wrapping the queue cursor changes neither the source pointer nor the order of these eight bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Unrestricted ascending pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD               ; TCD selects the next body each time.
00:DCC6  16   8   SEP #$30
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF
00:DCCC   8   8   JSR $DD10         ; Resolve the live slot now. A child reserved into a higher slot can initialize later in this pass.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; The ordering test keeps $1F27 zero. The restricted branch is outside the timing claim.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040
00:DCDA  16   8   CMP #$10D8        ; Fifteen records, stride 64, exclusive stop $10D8.
00:DCDD  16   8   BCC $00:DCC5
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD20

Body dispatch from the saved position path.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; ID $40 doubles to byte offset $80. Bank zero aliases the $80 directory used by x3-actor-trapper.
```

### 00:FC47

Long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FC47   8   8   JSL $05C109       ; Both roles share this route.
00:FC4B   8   8   RTS
```

### 05:C109

Body state.

```asm
; Source    M   X   Instruction       Interpretation
05:C109   8   8   LDX $01
05:C10B   8   8   JSR ($C10F,X)     ; Even byte index into six near addresses.
05:C10E   8   8   RTL
```

### 05:C11B

Shared setup.

```asm
; Source    M   X   Instruction       Interpretation
05:C11B   8   8   JSL $02E15C       ; Initialize this ID from the ordinary enemy record.
05:C11F   8   8   LDA #$0C
05:C121   8   8   STA $12
05:C123   8   8   LDA #$02
05:C125   8   8   STA $01
05:C127   8   8   STZ $02
05:C129   8   8   JSR $C2A5         ; The palette copy is unconditional, even when this record is the tens child.
05:C12C   8   8   LDA $0B
05:C12E   8   8   ASL A
05:C12F   8   8   TAX
05:C130   8   8   JSR ($C134,X)     ; Parameter zero is the placed owner. One is created by $C21F.
05:C133   8   8   RTS
```

### 05:C138

Owner initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:C138   8   8   REP #$20
05:C13A  16   8   LDA #$0BB8
05:C13D  16   8   STA $7FCDA4       ; Write 3000. The first decrement is on the next active visit.
05:C141  16   8   LDA #$003C
05:C144  16   8   STA $34           ; Use 60 for the first digit change.
05:C146  16   8   SEP #$20
05:C148   8   8   STZ $37
05:C14A   8   8   LDA #$00
05:C14C   8   8   STA $36
05:C14E   8   8   JSR $C2E8         ; Stage the BG program before attempting the second record.
05:C151   8   8   JSR $C21F         ; Failure leaves the owner active.
05:C154   8   8   RTS
```

### 05:C155

Tens initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:C155   8   8   REP #$20
05:C157  16   8   LDA #$003C
05:C15A  16   8   STA $34           ; The initial interval is 60, subsequent intervals 600.
05:C15C  16   8   SEP #$20
05:C15E   8   8   LDA #$02
05:C160   8   8   STA $02           ; Active substate two selects the tens handler.
05:C162   8   8   STZ $37
05:C164   8   8   STZ $38
05:C166   8   8   STZ $39
05:C168   8   8   LDA #$05          ; Begin with five in the tens column.
05:C16A   8   8   STA $36
05:C16C   8   8   RTS
```

### 05:C16D

Resume at active state two.

```asm
; Source    M   X   Instruction       Interpretation
05:C16D   8   8   LDA #$02          ; Rewrite the main state without clearing the role, counters or pending display.
05:C16F   8   8   STA $01
05:C171   8   8   BRA $05:C17F
```

### 05:C173

Resume at active state two.

```asm
; Source    M   X   Instruction       Interpretation
05:C173   8   8   LDA #$02          ; Rewrite the main state without clearing the role, counters or pending display.
05:C175   8   8   STA $01
05:C177   8   8   BRA $05:C17F
```

### 05:C179

Resume at active state two.

```asm
; Source    M   X   Instruction       Interpretation
05:C179   8   8   LDA #$02          ; Rewrite the main state without clearing the role, counters or pending display.
05:C17B   8   8   STA $01
05:C17D   8   8   BRA $05:C17F
```

### 05:C17F

Active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:C17F   8   8   LDX $02
05:C181   8   8   JSR ($C18C,X)     ; The role performs its own time and transfer tests before visibility work.
05:C184   8   8   JSL $02D636
05:C188   8   8   JSR $C247         ; Each active role requests its own burst, including after its digit stops.
05:C18B   8   8   RTS
```

### 05:C190

Release.

```asm
; Source    M   X   Instruction       Interpretation
05:C190   8   8   LDA $02
05:C192   8   8   BNE $05:C194      ; Both outcomes reach the same slot clear.
05:C194   8   8   JSL $02D928
05:C198   8   8   RTS
```

### 05:C199

Units tick.

```asm
; Source    M   X   Instruction       Interpretation
05:C199   8   8   JSR $C30D         ; Compare the command schedule before testing the stop latch. This admits one last command on the visit after expiry.
05:C19C   8   8   LDA $37
05:C19E   8   8   BNE $05:C1C0
05:C1A0   8   8   REP #$20
05:C1A2  16   8   LDA $7FCDA4
05:C1A6  16   8   DEC A
05:C1A7  16   8   STA $7FCDA4       ; Write the decremented 16-bit deadline before branching. Starting at zero without the stop latch wraps to $FFFF.
05:C1AB  16   8   BEQ $05:C1CD
05:C1AD  16   8   DEC $34           ; Only a nonterminal visit decrements the local counter.
05:C1AF  16   8   BNE $05:C1C0
05:C1B1  16   8   LDA #$003C
05:C1B4  16   8   STA $34
05:C1B6  16   8   SEP #$20
05:C1B8   8   8   DEC $36           ; Zero becomes nine on an ordinary interval boundary.
05:C1BA   8   8   BPL $05:C1C0
05:C1BC   8   8   LDA #$09
05:C1BE   8   8   STA $36
05:C1C0   8   8   REP #$20          ; All entries here normalize A to word width.
05:C1C2  16   8   STZ $0002
05:C1C5  16   8   SEP #$20
05:C1C7   8   8   LDA $36
05:C1C9   8   8   JSR $C32D         ; The units destination subtracts zero.
05:C1CC   8   8   RTS
```

### 05:C1CD

Expiry before the local interval update.

```asm
; Source    M   X   Instruction       Interpretation
05:C1CD  16   8   SEP #$20
05:C1CF   8   8   DEC $36           ; The ordinary sequence takes one to zero here without the nine wrap.
05:C1D1   8   8   REP #$20
05:C1D3  16   8   STZ $0002
05:C1D6  16   8   SEP #$20
05:C1D8   8   8   LDA $36
05:C1DA   8   8   JSR $C32D         ; Queue the final digit before testing protection.
05:C1DD   8   8   LDA $1F5D
05:C1E0   8   8   BIT #$02
05:C1E2   8   8   BNE $05:C1ED      ; Only bit one of $1F5D bypasses the damage call.
05:C1E4   8   8   LDA #$7F
05:C1E6   8   8   STA $09FE
05:C1E9   8   8   JSL $04D065       ; Apply requested damage $7F through the existing player routine.
05:C1ED   8   8   LDA #$01
05:C1EF   8   8   STA $37           ; Latch expiry on either path.
05:C1F1   8   8   RTS
```

### 05:C1F2

Tens tick.

```asm
; Source    M   X   Instruction       Interpretation
05:C1F2   8   8   JSR $C2B8         ; Observe the global deadline at this slot’s turn, including after the local stop latch.
05:C1F5   8   8   LDA $37
05:C1F7   8   8   BNE $05:C20A
05:C1F9   8   8   REP #$20
05:C1FB  16   8   DEC $34
05:C1FD  16   8   BNE $05:C20A
05:C1FF  16   8   LDA #$0258        ; The next refill is 600 visits.
05:C202  16   8   STA $34
05:C204  16   8   SEP #$20
05:C206   8   8   DEC $36
05:C208   8   8   BEQ $05:C21A      ; A newly zero tens digit skips exactly this transfer.
05:C20A   8   8   REP #$20
05:C20C  16   8   LDA #$0001
05:C20F  16   8   STA $0002         ; Subtract one from the common destination to address the column on the left.
05:C212  16   8   SEP #$20
05:C214   8   8   LDA $36
05:C216   8   8   JSR $C32D
05:C219   8   8   RTS
```

### 05:C21A

Tens stop.

```asm
; Source    M   X   Instruction       Interpretation
05:C21A   8   8   LDA #$01
05:C21C   8   8   STA $37           ; Latch without queuing zero. The next visit takes the normal transfer path.
05:C21E   8   8   RTS
```

### 05:C21F

Independent enemy reservation.

```asm
; Source    M   X   Instruction       Interpretation
05:C21F   8   8   REP #$10
05:C221   8  16   JSL $02D8A7       ; The first free header word wins. Its relation to owner D is unchecked.
05:C225   8  16   BNE $05:C244
05:C227   8  16   INC $0000,X
05:C22A   8  16   LDA #$40
05:C22C   8  16   STA $000A,X
05:C22F   8  16   LDA #$01
05:C231   8  16   STA $000B,X       ; Same ID, parameter one.
05:C234   8  16   REP #$20
05:C236  16  16   LDA $05
05:C238  16  16   SEC
05:C239  16  16   SBC #$0010
05:C23C  16  16   STA $0005,X       ; World X minus sixteen, same integer Y. BG destinations come from the separate transfer routine.
05:C23F  16  16   LDA $08
05:C241  16  16   STA $0008,X
05:C244  16  16   SEP #$30
05:C246   8   8   RTS
```

### 05:C247

Per-body burst.

```asm
; Source    M   X   Instruction       Interpretation
05:C247   8   8   PHP
05:C248   8   8   LDA $09CC
05:C24B   8   8   AND #$0F          ; Use the global clock low nibble. No random draws before a successful small-slot search.
05:C24D   8   8   BNE $05:C2A1
05:C24F   8   8   REP #$10
05:C251   8  16   JSL $02D859
05:C255   8  16   BNE $05:C2A1
05:C257   8  16   INC $0000,X
05:C25A   8  16   LDA #$10
05:C25C   8  16   STA $000A,X       ; Actor $10 with phase one, assembly eight and selector five.
05:C25F   8  16   STZ $0018,X
05:C262   8  16   LDA #$08
05:C264   8  16   STA $0016,X
05:C267   8  16   LDA #$24
05:C269   8  16   STA $0011,X
05:C26C   8  16   LDA #$01
05:C26E   8  16   STA $0001,X
05:C271   8  16   REP #$20
05:C273  16  16   JSL $04BE35
05:C277  16  16   LDA $09D7         ; Use the newly written high seed byte as unsigned X displacement from the camera.
05:C27A  16  16   AND #$00FF
05:C27D  16  16   CLC
05:C27E  16  16   ADC $1E5D
05:C281  16  16   STA $0005,X
05:C284  16  16   JSL $04BE35
05:C288  16  16   LDA $09D7         ; A second independent draw sets integer Y.
05:C28B  16  16   AND #$00FF
05:C28E  16  16   CLC
05:C28F  16  16   ADC $1E60
05:C292  16  16   STA $0008,X
05:C295  16  16   PHD
05:C296  16  16   TXA
05:C297  16  16   TCD               ; Borrow the reserved record as D for animation setup.
05:C298  16  16   SEP #$30
05:C29A   8   8   LDA #$05
05:C29C   8   8   JSL $04B967
05:C2A0   8   8   PLD
05:C2A1   8   8   SEP #$10
05:C2A3   8   8   PLP               ; Recover incoming flags. No caller tests a success flag.
```

### 05:C2A4

Near return.

```asm
; Source    M   X   Instruction       Interpretation
05:C2A4   8   8   RTS               ; D and DBR restored after success or refusal.
```

### 05:C2A5

Common target copy.

```asm
; Source    M   X   Instruction       Interpretation
05:C2A5   8   8   REP #$30
05:C2A7  16  16   PHB               ; Save DBR before MVN changes it to the destination bank.
05:C2A8  16  16   LDX #$C76E
05:C2AB  16  16   LDY #$C960
05:C2AE  16  16   LDA #$00DF
05:C2B1  16  16   MVN $06,$7F       ; A+1 = 224 bytes, from $06:C76E..C84D to $7F:C960..CA3F.
05:C2B4  16  16   PLB               ; PLB restores $06 and clears N/Z. C and V survive.
05:C2B5  16  16   SEP #$30
05:C2B7   8   8   RTS               ; A=$FFFF, X=$4E, Y=$40 after truncation. D unchanged.
```

### 05:C2B8

Sequential color trigger.

```asm
; Source    M   X   Instruction       Interpretation
05:C2B8   8   8   LDY $38
05:C2BA   8   8   REP #$20
05:C2BC  16   8   LDA $C6FC,Y       ; Read exactly one comparison word. The word at offset 40 is 4046, above the initial deadline. Normal progress stops there after 20 matches.
05:C2BF  16   8   CMP $7FCDA4
05:C2C3  16   8   BNE $05:C2E5
05:C2C5  16   8   SEP #$20
05:C2C7   8   8   LDA #$80
05:C2C9   8   8   TSB $1F5F
05:C2CC   8   8   REP #$20
05:C2CE  16   8   LDA #$0070
05:C2D1  16   8   STA $0008         ; 112 colors, starting at X=$20. The final word starts at $FE before the byte index wraps.
05:C2D4  16   8   LDX #$20
05:C2D6  16   8   JSL $02E016       ; Approach the saved target by one unit per component. Ignore returned carry.
05:C2DA  16   8   SEP #$20
05:C2DC   8   8   LDA #$80
05:C2DE   8   8   TSB $1F5F         ; Set bit seven on both sides of the helper.
05:C2E1   8   8   INC $38
05:C2E3   8   8   INC $38           ; Advance the byte offset by two only after equality.
05:C2E5   8   8   SEP #$20
05:C2E7   8   8   RTS
```

### 05:C2E8

Owner display preparation.

```asm
; Source    M   X   Instruction       Interpretation
05:C2E8   8   8   PHD
05:C2E9   8   8   PEA $0000
05:C2EC   8   8   PLD
05:C2ED   8   8   LDA #$CA
05:C2EF   8   8   STA $00F2
05:C2F2   8   8   JSL $00B4FF       ; Run program $CA with D=0.
05:C2F6   8   8   PLD               ; Restore actor D before changing the absolute display mirrors.
05:C2F7   8   8   LDA #$17
05:C2F9   8   8   STA $00C1
05:C2FC   8   8   REP #$20
05:C2FE  16   8   STZ $00BF
05:C301  16   8   STZ $00BD
05:C304  16   8   LDA #$00CA
05:C307  16   8   STA $1F60         ; Record the selected program as a word.
05:C30A  16   8   SEP #$20
05:C30C   8   8   RTS
```

### 05:C30D

Sequential alarm check.

```asm
; Source    M   X   Instruction       Interpretation
05:C30D   8   8   REP #$30
05:C30F  16  16   LDA $39
05:C311  16  16   AND #$00FF
05:C314  16  16   TAY
05:C315  16  16   LDA $C73C,Y       ; The 25 positive deadlines include 688. Index 50 reads zero at the beginning of the copied target data.
05:C318  16  16   CMP $7FCDA4
05:C31C  16  16   BNE $05:C32A
05:C31E  16  16   SEP #$30
05:C320   8   8   LDA #$55
05:C322   8   8   JSL $01802B       ; Command $55. The next word after that zero is unequal, so further expired visits do not repeat it.
05:C326   8   8   INC $39
05:C328   8   8   INC $39           ; Advance by two after each match.
05:C32A   8   8   SEP #$30
05:C32C   8   8   RTS
```

### 05:C32D

One transfer per nonempty entry.

```asm
; Source    M   X   Instruction       Interpretation
05:C32D   8   8   PHD
05:C32E   8   8   STA $0000
05:C331   8   8   ASL A
05:C332   8   8   TAY
05:C333   8   8   PEA $0000
05:C336   8   8   PLD               ; Borrow D=0. Keep DBR=$06 to dereference the short list address.
05:C337   8   8   REP #$20
05:C339  16   8   LDA $C84E,Y       ; Use the digit times two. The ten verified lists each have one four-byte payload and a zero terminator.
05:C33C  16   8   STA $0010
05:C33F  16   8   SEP #$20
05:C341   8   8   LDX $A5
05:C343   8   8   LDY #$00
05:C345   8   8   LDA ($10),Y       ; Zero count publishes the new cursor.
05:C347   8   8   BEQ $05:C374
05:C349   8   8   STA $00
05:C34B   8   8   STA $0603,X
05:C34E   8   8   INY
05:C34F   8   8   LDA #$81
05:C351   8   8   STA $0600,X       ; Command $81, two destination bytes and a count precede the payload.
05:C354   8   8   INX
05:C355   8   8   REP #$20
05:C357  16   8   LDA ($10),Y
05:C359  16   8   SEC
05:C35A  16   8   SBC $0002         ; Destination $0890 for units or $088F for tens.
05:C35D  16   8   STA $0600,X
05:C360  16   8   SEP #$20
05:C362   8   8   INX
05:C363   8   8   INX
05:C364   8   8   INX
05:C365   8   8   INY
05:C366   8   8   INY
05:C367   8   8   LDA ($10),Y
05:C369   8   8   STA $0600,X
05:C36C   8   8   INY
05:C36D   8   8   INX               ; The byte cursor wraps without a capacity check. A header at $06FC wraps its payload to $0600.
05:C36E   8   8   DEC $00
05:C370   8   8   BNE $05:C367
05:C372   8   8   BRA $05:C345
```

### 05:C374

Publish the queue.

```asm
; Source    M   X   Instruction       Interpretation
05:C374   8   8   STX $A5
05:C376   8   8   PLD               ; PLD restores the owner or child direct page and sets N/Z. Return M8/X8.
05:C377   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-trapper.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-service-04d06f.md`
- `docs/levels/native-stage-variants.md`
- `XSharp/Engine/Entities/HUD/VileCountdown.cs`
- `XSharp/Engine/NativeVileCountdown.cs`
- `tests/XSharp.LevelSmoke/VileCountdownSmoke.cs`
- `tools/parity/test_x3_bank05.py`
- `tools/parity/test_native_indirect_reads.py`

## Open questions

- Regression. Run the first two real $00:DCC0 passes and then only the two active handlers in slot order through 3002 visits. Force either allocation order and a failed reservation. Check all 26 command times, the 20 color matches, both digit columns, expiry protection, cursor wrap and the RNG state with zero, one and two free burst slots.
- The native-stage-variants reference, VileCountdown.OnThink and VileCountdownSmoke describe the later child order. For an earlier child, initialization is deferred one scan and colors observe the deadline before the owner tick. All 20 matches then finish a scan one count lower. The tens role skips at 539 and uploads zero at 538. The managed controller updates both digits within the owner and uses 539 for the zero write.
- The earlier free slot is synthetic. Capture allocator order during a normal corridor entry before classifying this as a reachable discrepancy. The probes drain the BG queue between visits and inspect commands without rendering. The burst producer uses effect $10 with immediate animation setup. XSharp uses X3SmallExplosionEffect, so compare first presentation and retirement separately.
