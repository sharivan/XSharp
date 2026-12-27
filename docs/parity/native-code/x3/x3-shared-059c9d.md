# X3 — Kaiser Sigma traversal, landing and response from the linked part

$05:9C9D (headerless file offset $029C9D). This landing command follows the shake request in action zero of actor $5F. The controller rises 65 pixels, traverses in one direction, falls, then counts 60 visits beginning with the first negative reply. A child can leave the previous reply intact when its command changes. The resulting full traversal takes 235 visits in the first direction and 234 on the way back. D=$0D18 at the parent, D on its linked slot at the response, DBR=$06 and byte widths throughout these dispatches.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Kaiser body | +$02 | 1 | Action offset. Zero while crossing, then two and four on alternating completions. | `05:9B55`, `05:9CEF`, `05:9CF4` |
| Kaiser body | +$03 | 1 | Even step within the action. | `05:9BBC`, `05:9C2D`, `05:9C49`, `05:9C67`, `05:9CB6`, `05:9CE3` |
| Kaiser body | +$05 | 1 | Integer X low byte. These movements stay in one 256-pixel page. | `05:9C3B`, `05:9C45`, `05:9C4F`, `05:9C59` |
| Kaiser body | +$08 | 1 | Integer Y low byte. | `05:9C0B`, `05:9C77`, `05:9C88` |
| Kaiser body | +$1C | 2 | Signed vertical velocity in 1/256 pixel steps. | `05:9C33`, `05:9C35` |
| Kaiser body | +$1E | 1 | Gravity low byte. | `05:9C31` |
| Kaiser body | +$24 | 1 | Previous integer Y low byte. | `05:9C74` |
| Kaiser body | +$39 | 1 | Wait counter, consumed first on the acknowledgement visit. | `05:9C91`, `05:9CDF` |
| Kaiser body | +$3B | 1 | One-time acknowledgement latch. | `05:9CB2`, `05:9CBF`, `05:9CC8` |
| Kaiser body | +$3C | 1 | Direction and following action. Toggle bit zero at the end of each landing wait. | `05:9C13`, `05:9CE5`, `05:9CE9` |
| Global WRAM | $1EA2 | 1 | BG2 horizontal offset low byte. | `05:9C38`, `05:9C4C`, `05:9C5D` |
| Global WRAM | $1EA4 | 1 | BG2 vertical offset low byte. | `05:9C08`, `05:9C7A`, `05:9C7D`, `05:9C8C` |
| Global WRAM | $0D08 | 3 | Commands for parts $44/00, $44/02 and $44/04 in that order. | `05:9CA5`, `05:9CAA`, `05:9CAF`, `05:9CCC`, `05:9CD1`, `05:9CD6`, `07:8ED2` |
| Global WRAM | $0D0D | 1 | Reply sign tested at both ends of each movement. | `05:9CC3`, `07:8EFE` |
| Linked part $44/04 | +$34 | 1 | Last command. | `07:8ED5`, `07:8ED9`, `07:8EF5` |
| Linked part $44/04 | +$20 | 2 | Selected descriptor pointer. | `07:8EEE`, `07:8EF3` |
| Linked part $44/04 | +$0F | 1 | Script marker sampled before the next step. | `07:8EFC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:9BB6` | `BC 9B` | `05` | `05:9BBC` | `05:9B57` | Traverse the room and wait after landing. |
| `05:9BB8` | `F7 9C` | `05` | `05:9CF7` | `05:9B57` | Attempt a simultaneous or spaced burst. |
| `05:9BBA` | `4C 9D` | `05` | `05:9D4C` | `05:9B57` | Signal the window projectile. |
| `05:9BC1` | `CF 9B` | `05` | `05:9BCF` | `05:9BBE` | Send 8, 12, 1 and choose script $18. |
| `05:9BC3` | `E9 9B` | `05` | `05:9BE9` | `05:9BBE` | Wait on $0D0D then send 6, 9, 2 and choose script $17. |
| `05:9BC5` | `08 9C` | `05` | `05:9C08` | `05:9BBE` | Rise, using only the low bytes of the integer position and the background offset. |
| `05:9BC7` | `38 9C` | `05` | `05:9C38` | `05:9BBE` | Move left through the equality case. |
| `05:9BC9` | `4C 9C` | `05` | `05:9C4C` | `05:9BBE` | Move right up to the equality case. |
| `05:9BCB` | `70 9C` | `05` | `05:9C70` | `05:9BBE` | Integrate gravity, clamp and signal the landing. |
| `05:9BCD` | `BF 9C` | `05` | `05:9CBF` | `05:9BBE` | Latch a negative response then count to zero. |
| `05:9B5B` | `10 9F` | `05` | `05:9F10` | `05:9B5A` | Independent periodic shot attempt. |
| `05:9C23` | `67 B9 04` | encoded | `04:B967` | `05:9C22` | Rightward script. |
| `05:9C6C` | `67 B9 04` | encoded | `04:B967` | `05:9C6B` | Restore the traversal script. |
| `05:9C71` | `F8 D6 02` | encoded | `02:D6F8` | `05:9C70` | Vertical motion. |
| `05:9C9A` | `99 D5 04` | encoded | `04:D599` | `05:9C99` | Override the vertical shake arguments. |
| `05:9CA0` | `2B 80 01` | encoded | `01:802B` | `05:9C9F` | Post the landing command. |
| `05:9CBB` | `67 B9 04` | encoded | `04:B967` | `05:9CBA` | Begin the landing script. |
| `05:9CDC` | `67 B9 04` | encoded | `04:B967` | `05:9CDB` | Return to script $17. |
| `07:8EF8` | `67 B9 04` | encoded | `04:B967` | `07:8EF7` | Change the child's script without copying its old marker. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EA35` | `036A35` | `07:8EEB`, `07:8EF0` | 2 | 2 | 1 + 1 | 4 | Two adjacent little-endian pointers to the linked part descriptors at $06:EA41 and $06:EA45. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:9B55

Index the action by byte offset. All three actions return to the independent projectile clock.

```asm
; Source    M   X   Instruction       Interpretation
05:9B55   8   8   LDX $02
05:9B57   8   8   JSR ($9BB6,X)     ; The JSR takes its pointer from bank $05. The secondary JMP below shares this return address.
05:9B5A   8   8   JSR $9F10         ; Even a visit waiting for a linked response may attempt projectile $2C/06.
```

### 05:9BBC

Dispatch traversal steps.

```asm
; Source    M   X   Instruction       Interpretation
05:9BBC   8   8   LDX $03
05:9BBE   8   8   JMP ($9BC1,X)     ; Seven little-endian words. No local bounds check.
```

### 05:9C08

Move up one pixel and select the first direction.

```asm
; Source    M   X   Instruction       Interpretation
05:9C08   8   8   INC $1EA4         ; The body starts at Y=2688, the BG2 offset at zero.
05:9C0B   8   8   DEC $08
05:9C0D   8   8   LDA $08
05:9C0F   8   8   CMP #$40
05:9C11   8   8   BCS $05:9C37      ; Carry stays set through Y low $40. The last step reaches $3F.
05:9C13   8   8   LDA $3C
05:9C15   8   8   BNE $05:9C20      ; A nonzero traversal flag selects the other path.
05:9C17   8   8   LDA #$03
05:9C19   8   8   STA $0D0A         ; First crossing uses command three.
05:9C1C   8   8   LDA #$06
05:9C1E   8   8   BRA $05:9C2D
```

### 05:9C20

Start the return script or complete the shared velocity reset.

```asm
; Source    M   X   Instruction       Interpretation
05:9C20   8   8   LDA #$1A
05:9C22   8   8   JSL $04B967       ; Script $1A applies only to the rightward path.
05:9C26   8   8   LDA #$04
05:9C28   8   8   STA $0D0A
05:9C2B   8   8   LDA #$08
05:9C2D   8   8   STA $03           ; Substep six or eight starts on the following visit.
05:9C2F   8   8   LDA #$40
05:9C31   8   8   STA $1E           ; Gravity low byte $40. Both bytes of vertical velocity become zero.
05:9C33   8   8   STZ $1C
05:9C35   8   8   STZ $1D
05:9C37   8   8   RTS
```

### 05:9C38

Leftward clamp consumes one extra visit.

```asm
; Source    M   X   Instruction       Interpretation
05:9C38   8   8   INC $1EA2
05:9C3B   8   8   DEC $05
05:9C3D   8   8   LDA $05
05:9C3F   8   8   CMP #$60
05:9C41   8   8   BCS $05:9C4B      ; At X=1888 the first comparison still has C=1. Keep the extra increment to $1EA2 on the following visit.
05:9C43   8   8   LDA #$60
05:9C45   8   8   STA $05           ; Rewind X from 1887 to 1888. BG2 X remains 161, one above the nominal complement.
05:9C47   8   8   LDA #$0A
05:9C49   8   8   STA $03
05:9C4B   8   8   RTS
```

### 05:9C4C

Rightward clamp rewrites the offset and resets the command.

```asm
; Source    M   X   Instruction       Interpretation
05:9C4C   8   8   DEC $1EA2
05:9C4F   8   8   INC $05
05:9C51   8   8   LDA $05
05:9C53   8   8   CMP #$B4
05:9C55   8   8   BCC $05:9C6F      ; C=1 at equality. Stop at X=1972.
05:9C57   8   8   LDA #$B4
05:9C59   8   8   STA $05
05:9C5B   8   8   LDA #$4C
05:9C5D   8   8   STA $1EA2         ; The explicit store restores 76 on this side.
05:9C60   8   8   LDA #$00
05:9C62   8   8   STA $0D0A
05:9C65   8   8   LDA #$0A
05:9C67   8   8   STA $03
05:9C69   8   8   LDA #$17
05:9C6B   8   8   JSL $04B967       ; Return to script $17.
05:9C6F   8   8   RTS
```

### 05:9C70

Use the vertical displacement to update BG2. Clamp on or beyond the landing height.

```asm
; Source    M   X   Instruction       Interpretation
05:9C70   8   8   JSL $02D6F8       ; The arithmetic uses positive-up velocity. After 23 falling visits Vy=$FA40.
05:9C74   8   8   LDA $24
05:9C76   8   8   SEC
05:9C77   8   8   SBC $08           ; Subtract the current Y low byte from its saved value, then clear carry before adding the bias.
05:9C79   8   8   CLC
05:9C7A   8   8   ADC $1EA4
05:9C7D   8   8   STA $1EA4
05:9C80   8   8   LDA $08
05:9C82   8   8   CMP #$80
05:9C84   8   8   BCC $05:9CBE      ; C=0 keeps falling. The room base has low Y=$80.
05:9C86   8   8   LDA #$80
05:9C88   8   8   STA $08
05:9C8A   8   8   LDA #$00
05:9C8C   8   8   STA $1EA4
05:9C8F   8   8   LDA #$3C
05:9C91   8   8   STA $39           ; The first decrement is a later visit.
05:9C93   8   8   LDA #$14
05:9C95   8   8   LDX #$02
05:9C97   8   8   LDY #$01
05:9C99   8   8   JSL $04D599       ; A=20, X=2, Y=1. The callee replaces X with three and writes the vertical shake fields.
05:9C9D   8   8   LDA #$49          ; Command $49 goes through the usual queue before any linked command changes.
05:9C9F   8   8   JSL $01802B
05:9CA3   8   8   LDA #$01
05:9CA5   8   8   STA $0D0A         ; Send 8, 12, 1 to the three parts. Leave the reply intact.
05:9CA8   8   8   LDA #$08
05:9CAA   8   8   STA $0D08
05:9CAD   8   8   LDA #$0C
05:9CAF   8   8   STA $0D09
05:9CB2   8   8   STZ $3B           ; Require an initial reply. Clearing this byte does not clear $0D0D.
05:9CB4   8   8   LDA #$0C
05:9CB6   8   8   STA $03
05:9CB8   8   8   LDA #$18
05:9CBA   8   8   JSL $04B967       ; Restart script $18 and return in byte widths.
05:9CBE   8   8   RTS
```

### 05:9CBF

Latch once, then decrement even if later feedback clears.

```asm
; Source    M   X   Instruction       Interpretation
05:9CBF   8   8   LDA $3B
05:9CC1   8   8   BNE $05:9CDF      ; After the first response skip the sign test.
05:9CC3   8   8   LDA $0D0D
05:9CC6   8   8   BPL $05:9CF6      ; N=0 returns before touching the countdown.
05:9CC8   8   8   INC $3B           ; The release visit sends 6, 9, 0 and immediately consumes one count.
05:9CCA   8   8   LDA #$00
05:9CCC   8   8   STA $0D0A
05:9CCF   8   8   LDA #$06
05:9CD1   8   8   STA $0D08
05:9CD4   8   8   LDA #$09
05:9CD6   8   8   STA $0D09
05:9CD9   8   8   LDA #$17
05:9CDB   8   8   JSL $04B967
05:9CDF   8   8   DEC $39
05:9CE1   8   8   BNE $05:9CF6      ; Remain in substep $0C until DEC produces Z=1.
05:9CE3   8   8   STZ $03
05:9CE5   8   8   LDA $3C
05:9CE7   8   8   EOR #$01          ; Starting at zero, toggle bit zero to choose the next action.
05:9CE9   8   8   STA $3C
05:9CEB   8   8   BNE $05:9CF2
05:9CED   8   8   LDA #$04
05:9CEF   8   8   STA $02           ; A return to zero dispatches the window action on the next visit.
05:9CF1   8   8   RTS
```

### 05:9CF2

Finish the first crossing or return from an unexpired wait.

```asm
; Source    M   X   Instruction       Interpretation
05:9CF2   8   8   LDA #$02
05:9CF4   8   8   STA $02           ; A nonzero traversal flag schedules the burst.
05:9CF6   8   8   RTS
```

### 07:8ED2

Distinguish a command change in child $44/04 from a response.

```asm
; Source    M   X   Instruction       Interpretation
07:8ED2   8   8   LDA $0D0A
07:8ED5   8   8   CMP $34
07:8ED7   8   8   BEQ $07:8EFC      ; Only equality writes the response. A change leaves the previous global byte in place.
07:8ED9   8   8   STA $34
07:8EDB   8   8   LDX #$00
07:8EDD   8   8   CMP #$02
07:8EDF   8   8   BEQ $07:8EE9
07:8EE1   8   8   CMP #$03
07:8EE3   8   8   BEQ $07:8EE9
07:8EE5   8   8   CMP #$04
07:8EE7   8   8   BNE $07:8EEB
07:8EE9   8   8   LDX #$02          ; X=2 for commands 2, 3 and 4. The other commands retain zero.
07:8EEB   8   8   LDA $EA35,X       ; The low and high bytes read the same selected word in bank $06.
07:8EEE   8   8   STA $20
07:8EF0   8   8   LDA $EA36,X
07:8EF3   8   8   STA $21
07:8EF5   8   8   LDA $34
07:8EF7   8   8   JSL $04B967       ; Reset the script before its normal step.
07:8EFB   8   8   RTS
```

### 07:8EFC

Send the existing script marker to the parent.

```asm
; Source    M   X   Instruction       Interpretation
07:8EFC   8   8   LDA $0F
07:8EFE   8   8   STA $0D0D         ; The body already ran in this enemy sweep. Its next visit can observe this write.
07:8F01   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-059948.md`
- `docs/parity/native-code/x3/x3-shared-05979c.md`
- `docs/parity/native-code/x3/x3-actor-44.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2c.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-2d.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`

## Open questions

- Regression. test_x3_kaiser_attacks.py starts with the $5F opening in the stage 13 room. Combat t1 follows resource visit 827. The player stays at (1856,2743). The ordinary projectile sweep precedes the enemy sweep. Landings occur at t175 and t667 with X=1888 and 1972. The body height plus BG2 Y is 2688 throughout. Action two begins after t235, action four after t727. These visits fix the queues and clock inputs and omit room scrolling, player logic and screen output.
- Scarcity controls select setup directly and leave zero to three noncontiguous enemy slots. The three independent requests at $05:9A28..9A2E produce subtypes 4, 0, 2 in order. With no child and a clear reply, the parent waits for all 25 observed visits even after release. Either the first child or a preloaded $80 releases it at t2. This does not establish a permanent in-game stall.
- After clearing only the opening reply, the script reaches $80 on t18, sends it on t19 and releases the parent on t20. An isolated landing with replies 0, $7F, $80, then zero holds the count at 60 twice and releases on t3. It reaches action two on t62.
- XSharp. KaiserSigma.cs has no traversal controller and neither X3 module supplies this behavior in the baseline. Compare the asymmetric clamps, inherited reply and update order before checking the rendered background. This is specific to the X3 $5E to $5F sequence.
