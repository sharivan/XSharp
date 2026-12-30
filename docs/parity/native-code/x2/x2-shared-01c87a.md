# X2 — Pararoid S-38 central tube change before the first flight

X2 USA, $01:C87A at headerless file offset $00C87A. The first opening reaches two marker pulses before the $80 marker calls the foreground worker. It changes eight index words once. The new words survive flight, a free player Jump and attachment. The adjacent sampled columns and material bytes stay unchanged. The second placement skips this opening.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D=$0D18 | +$0F | 1 | Animation flags immediately before the CPU gate. | `01:C86A`, `01:C874` |
| Scratch at D=0 | +$20 | 2 | Command start in DBR=$04. | `2A:A836`, `2A:A847`, `2A:A873`, `2A:A8A8` |
| Scratch at D=0 | +$24 | 2 | Current cell source in DBR=$04. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB` |
| Low WRAM | $1FDE | 2 | Foreground layer base. | `2A:A83B` |
| Low WRAM | $1FEA | 2 | Foreground definition base word. | `2A:A841` |
| WRAM bank $7E | $32AC | 8 | Map words at X=2912 through 2960, Y=336. | `2A:A8C4` |
| WRAM bank $7E | $32CC | 8 | Same four columns at Y=352. | `2A:A8C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C884` | `34 D0 2A` | encoded | `2A:D034` | `01:C883` | One of seven sequential requests. |
| `01:C88A` | `34 D0 2A` | encoded | `2A:D034` | `01:C889` | One of seven sequential requests. |
| `01:C890` | `34 D0 2A` | encoded | `2A:D034` | `01:C88F` | One of seven sequential requests. |
| `01:C896` | `34 D0 2A` | encoded | `2A:D034` | `01:C895` | One of seven sequential requests. |
| `01:C89C` | `34 D0 2A` | encoded | `2A:D034` | `01:C89B` | One of seven sequential requests. |
| `01:C8A2` | `34 D0 2A` | encoded | `2A:D034` | `01:C8A1` | One of seven sequential requests. |
| `01:C8A8` | `34 D0 2A` | encoded | `2A:D034` | `01:C8A7` | One of seven sequential requests. |
| `01:C871` | `1E 85 00` | encoded | `00:851E` | `01:C870` | Pulse request. |
| `01:C87B` | `00 A8 2A` | encoded | `2A:A800` | `01:C87A` | Unshifted foreground command. |
| `01:C8AE` | `1E 85 00` | encoded | `00:851E` | `01:C8AD` | Transformation request. |
| `01:C8C2` | `90 C6 08` | encoded | `08:C690` | `01:C8C1` | Select script $0D. |
| `01:C8CA` | `73 C6 08` | encoded | `08:C673` | `01:C8C9` | Advance once locally. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Find foreground cell. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Try to include this cell in the queued run. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Finish an accepted strip. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Read another strip or restore. |
| `04:DE5E` | `90 E1` | `04` | `04:E190` | `2A:A833` | Stage 01 selector four. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `04:DE26` | `025E26` | `2A:A82F` | 1 | 2 | 2 | 2 | Operand `04:DE24`, first byte index 2. Stage 01 byte displacement. |
| `04:DE5E` | `025E5E` | `2A:A833` | 1 | 2 | 2 | 2 | Operand `04:DE24`, first byte index 58. The selected bank-local command pointer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C86A

First placement, D=$0D18 and DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
01:C86A   8   8   BIT $0F           ; On 2270 and 2343 marker bit six sets V.
01:C86C   8   8   BVC $01:C874
01:C86E   8   8   LDA #$75
01:C870   8   8   JSL $00851E       ; The indexed frames change to $BA then $BB. The map still contains the original eight words.
01:C874   8   8   BIT $0F           ; Only the later visit with bit seven set can fall through the next branch.
01:C876   8   8   BPL $01:C8C9
01:C878   8   8   LDA #$04          ; Select entry four on visit 2416.
01:C87A   8   8   JSL $2AA800       ; The call returns before any of the seven following allocation attempts.
01:C87E   8   8   STZ $0000         ; Zero the shared request adjustment.
```

### 01:C881

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C881   8   8   LDY #$34
01:C883   8   8   JSL $2AD034       ; Y is $34 at entry.
```

### 01:C887

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C887   8   8   LDY #$35
01:C889   8   8   JSL $2AD034       ; Y is $35 at entry.
```

### 01:C88D

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C88D   8   8   LDY #$35
01:C88F   8   8   JSL $2AD034       ; Y is $35 at entry.
```

### 01:C893

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C893   8   8   LDY #$35
01:C895   8   8   JSL $2AD034       ; Y is $35 at entry.
```

### 01:C899

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C899   8   8   LDY #$36
01:C89B   8   8   JSL $2AD034       ; Y is $36 at entry.
```

### 01:C89F

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C89F   8   8   LDY #$36
01:C8A1   8   8   JSL $2AD034       ; Y is $36 at entry.
```

### 01:C8A5

Request a small actor after the foreground rewrite.

```asm
; Source    M   X   Instruction       Interpretation
01:C8A5   8   8   LDY #$36
01:C8A7   8   8   JSL $2AD034       ; Y is $36 at entry.
```

### 01:C8AB

Finish the request sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:C8AB   8   8   LDA #$2C
01:C8AD   8   8   JSL $00851E       ; Precedes the cleanup and staging calls.
```

### 01:C8B7

Return from staging. Begin the rising sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:C8B7   8   8   STZ $3B
01:C8B9   8   8   STZ $39
01:C8BB   8   8   LDA #$04
01:C8BD   8   8   STA $3A
01:C8BF   8   8   LDA #$0D
01:C8C1   8   8   JSL $08C690       ; Select the script that yields index $AD by the end of this pass.
01:C8C5   8   8   INC $03           ; Moving visits start after this switch.
01:C8C7   8   8   INC $03
01:C8C9   8   8   JSL $08C673       ; A local advance precedes the normal outer advance.
01:C8CD   8   8   RTS
```

### 2A:A800

Effect prologue.

```asm
; Source    M   X   Instruction       Interpretation
2A:A800   8   8   PHP
2A:A801   8   8   SEP #$30
2A:A803   8   8   STZ $002C         ; The body supplies no recipe displacement. Both words are cleared here.
2A:A806   8   8   STZ $002D
2A:A809   8   8   STZ $002E
2A:A80C   8   8   STZ $002F
2A:A80F   8   8   BRA $2A:A814      ; Keep A=4 for the common path.
```

### 2A:A814

Resolve this call to its stage 01 command.

```asm
; Source    M   X   Instruction       Interpretation
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double in byte mode, after clearing the high byte.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DBR to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Use D=0 while processing the command.
2A:A824   8   8   REP #$31          ; Clear carry and select M16/X16.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A             ; The stage word masked to one byte is 1.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; X=2. Add the $0032 directory word at $04:DE26 to A=8.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; X=$003A. The pointer at $04:DE5E yields $E190.
2A:A836  16  16   STA $20           ; Keep $E190 as the command base.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Set the layer base to $5000.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Copy $9D20 from $09C5. This layout uses bank $18.
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Read the combined header and first control through D=0, DBR=$04.
2A:A849  16  16   BNE $2A:A84E      ; The selected command has a nonzero header word.
```

### 2A:A84E

Layer bit.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Carry is set after the shift. Preserve the foreground defaults and X=0.
```

### 2A:A860

Strip prologue and termination.

```asm
; Source    M   X   Instruction       Interpretation
2A:A860  16  16   STX $28           ; Foreground displacement zero.
2A:A862  16  16   LDY #$0001
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Reset the queue run for this strip.
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y       ; The first two strip controls are nonzero. The third ends the command.
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB
2A:A87A  16  16   LSR A             ; Shifting gives four cells, carry clear for horizontal traversal.
2A:A87B  16  16   BCC $2A:A886
```

### 2A:A886

Initialize one strip then find the layout displacement for each cell.

```asm
; Source    M   X   Instruction       Interpretation
2A:A886  16  16   STX $08           ; Keep a $20 step between the two queued rows.
2A:A888  16  16   STA $0A           ; Four cells.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Queue control $80 for this horizontal pair.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C
2A:A898  16  16   STA $00           ; Start each strip at X=2912.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E
2A:A8A1  16  16   STA $02           ; Y=336 then 352.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20
2A:A8AA  16  16   STA $24           ; Initial sources $E1A0 and $E1A8.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9
2A:A8B3  16  16   JSL $08CC28       ; Resolve the foreground address each time.
2A:A8B7  16  16   BRA $2A:A8BD
```

### 2A:A8BD

Eight individually watched stores before queue clipping.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Indirect data at $04:E1A0 through $04:E1AF. Each read is a map index word.
2A:A8C4  16  16   STA $7E2800,X     ; For Y=336 use X=$0AAC,$0AAE,$0AB0,$0AB2. The second row adds $20. Store sequential values 23 through 30.
2A:A8C8  16  16   JSR $A8EF         ; Now test the scroll and prepare the queue.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Add 16 to the horizontal coordinate.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; No accepted cells skips the queue call. Both strips still update the map.
2A:A8E5  16  16   JSR $A95A         ; At aligned scroll, queue four accepted cells from each strip.
2A:A8E8  16  16   JMP $A867
```

### 2A:A8EB

Restore the original bank, direct page and status.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB
2A:A8EC  16  16   PLD
2A:A8ED  16  16   PLP               ; Restore byte widths from the caller.
```

### 2A:A8EE

Return in caller widths.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; DBR=$06 and D=$0D18 on this body path.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c8b7.md`
- `docs/parity/native-code/x2/x2-shared-01ca3a.md`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `MegaEDXCore/MegaEDX/Mmx2MapRecipes.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `tools/parity/test_x2_bank04_pararoid.py`
- `tools/parity/test_x2_bank02_actors.py`
- `tools/parity/test_x2_slidame_kick.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs`
- `tools/parity/test_x2_pararoid_tube.py`

## Open questions

- X2 USA stage 01, placed type 3 selector $12. Initialize only the chosen encounter and the actual foreground. Supply aligned scroll (2816,256) for #62 or (3840,1792) for #118, focus thresholds (0,256) and (0,224), a right-facing player in fall with 16 HP, default button assignments, a clock and empty queues. At each visit map raw input with $00:E52E, run $00:CE73 through its own return and check the scroll. The 2197 start and clock (visit − 2198 + 100) modulo 256 follow the earlier CPU opening fixture. They are local labels. No checkpoint traversal, intervening placements, asynchronous queue consumer, rendering or measured frame time is claimed.
- Enter at player (2890,431) for #62. The first script selects index $B9 on visit 2198. Marker $40 before the actor visit corresponds to $BA after 2270 and $BB after 2343. Those are candidate crack stages. At 2416 the pre-visit marker is $80, and the first post-change index is $AD. This measures script indices and map changes. Identifying each visual detail of the tube would require display evidence.
- At world Y=336 the previous index words are 243,19,20,246. At Y=352 they are 243,21,22,246. Both rows become consecutive indices 23–30. The actual stage material table at $16:E3A4 gives zero for all old and new words. Two additional cells on either side in both rows remain unchanged. This covers the sampled neighborhood and cannot identify either smaller tube.
- Pulse raw Jump on 2213 while $0A08=1. There is no impulse and the player remains in $1E/04. On 2535 the lock clears. Hold Jump on 2536–2540. The action changes to $06, Y goes from 431 to 425 then reaches 412 on 2540. The player has returned to 431 on 2552. The new cell words are still present on every checked pass up to 2553, including the attachment at (3022,444) on 2548.
- In a fresh stage 01 copy at #118 the player starts at (3914,1967), the lock clears on 2198 and the body attaches at (4032,2032) on 2211. This second entry never takes $01:C834 or $2A:A800 before attachment. A fresh fixture cannot establish persistence between rooms or after a reload.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B94. Source comparison only. PararoidS38Opening.Advance at lines 60–70 selects the rising phase, the new script and a cue on flag $80. PararoidS38.cs at lines 229–244 consumes those outputs. Neither reviewed section shows a call equivalent to stage 01 foreground entry four. Mmx2MapRecipes.ReadForeground accepts stage 1 and selector 4. Mmx2SlidameExitMaps.DecodeGroup lines 37–56 use the same table, coordinates and zero caller displacement when invoked by that reader. Check this transition first for the intact central tube. No managed runtime or display comparison is implied.
