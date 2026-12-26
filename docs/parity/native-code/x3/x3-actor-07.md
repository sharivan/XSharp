# X3 — Type 3 $07 opening sequence and menu object in the first actor slot

The X3 USA stage tuples contain zero type 3 events with ID $07. Two task paths write that ID directly to $0D22. The three-choice menu sets argument zero and places the object at (222,70). The other path sets argument 2, starts at (320,134), reverses horizontal motion, waits for two transitions and moves opposite the BG2 scroll until reaching the same (222,70). It signals completion at $0D55. The parent polls that exact byte before a 126-yield wait. Neither path asks for a free slot or links a child. The bank $00 callers execute the LoROM mirror of the bank $80 directory. The controller uses its own initialization instead of the general type 3 statistics initializer.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at $0D18 | +$00 | 1 | Nonzero activates the first $40-byte slot. Both callers write 1. | `00:8F0E`, `07:8120`, `80:DCC8` |
| Actor at $0D18 | +$01 | 1 | Primary offset 0 initializes, 2 moves and 4 submits without motion. | `00:8851`, `07:9D66`, `07:9DAD`, `07:9DC9` |
| Actor at $0D18 | +$03 | 1 | Even action offset from 0 to 8. Starts at zero from the common clear. | `00:8851`, `07:9DCC`, `07:9DEC`, `07:9E09`, `07:9E2A`, `07:9E63` |
| Actor at $0D18 | +$04 | 3 | X in 1/256 pixel units. +$05 is the integer word read by the thresholds and moved directly in the last action. | `07:9DA1`, `07:9DBE`, `07:9DDB`, `07:9DE1`, `07:9E1D`, `07:9E7A` |
| Actor at $0D18 | +$07 | 3 | Y in 1/256 pixel units. Only the integer word changes during the last action. | `07:9D9B`, `07:9DC3`, `07:9E7E` |
| Actor at $0D18 | +$0A | 1 | ID $07 in the $FA2F directory. The two callers address this as $0D22. | `00:8F13`, `07:812A`, `80:DD20` |
| Actor at $0D18 | +$0B | 1 | Argument zero for the stationary variant and 2 for the moving variant. Any nonzero value takes the same local branch. | `00:8F16`, `07:8125`, `07:9D95` |
| Actor at $0D18 | +$11 | 1 | Attribute starts at $3F. Motion sets $0F and restores $3F when speed reaches zero. | `07:9D8D`, `07:9DB2`, `07:9E12` |
| Actor at $0D18 | +$12 | 1 | Queue selector 6 for the shared submission service. | `07:9D91`, `07:9E8C` |
| Actor at $0D18 | +$1A | 2 | Signed horizontal speed in 1/256 pixel per integration. Ramps from -6 to +6 in integer pixel steps. | `07:9DB9`, `07:9DFA`, `07:9DFC`, `07:9E00` |
| Actor at $0D18 | +$34 | 1 | Pass count 0 then 1 then 2. Increment only when the carry clears. | `07:9D93`, `07:9E26`, `07:9E45`, `07:9E51`, `07:9E5D` |
| Actor at $0D18 | +$3D | 1 | Completion flag at $0D55. Cleared and polled by the parent. Written on the first final-action tick that starts at zero scroll. | `07:812D`, `07:815B`, `07:9E88` |
| Low WRAM | $00B9 | 2 | BG2 horizontal scroll. Seed 64, decrement twice per late motion step. | `07:8101`, `07:8104`, `07:9E69`, `07:9E6E`, `07:9E71` |
| Low WRAM | $00BB | 2 | BG2 vertical scroll. Seed -64, increment twice per late motion step. | `07:8109`, `07:810E`, `07:9E74`, `07:9E77` |
| Low WRAM | $0A5F | 1 | Separate parent countdown 126 after completion, subject to interruption. | `07:8162`, `07:8169`, `07:816C` |
| Transition scratch | $0008 | 2 | Word count 16. Y counts iterations and the terminal comparison reads the low byte. | `07:9E96`, `02:E01C`, `02:E0AC` |
| Transition scratch | $000A | 2 | Count of words equal before changes on this invocation. | `02:E019`, `02:E02B`, `02:E0AF` |
| Low WRAM | $04E0 | 32 | Sixteen working words. The target comparison uses $0300 + $01E0. | `07:9D74`, `07:9D7D`, `07:9E99`, `02:E026` |
| Bank $7F | $CB20 | 32 | Target words reached as $C940 + $01E0. First filled in descending index order and later replaced from backup. | `07:9E33`, `07:9EA9`, `07:9EAF`, `02:E022` |
| Bank $7F | $CD20 | 32 | Backup of the initial working words for the second pass. | `07:9D77`, `07:9D7D`, `07:9EA6`, `07:9EAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Normal dispatch for each active slot. |
| `80:FA3D` | `2A FB` | `80` | `80:FB2A` | `80:DD24` | Program-bank word at $FA2F plus twice ID $07. |
| `80:FB2B` | `66 9D 07` | encoded | `07:9D66` | `80:FB2A` | Three-byte operand at the bank $80 bridge. |
| `07:9D6B` | `71 9D` | `07` | `07:9D71` | `07:9D68` | Primary table offset 0 selects setup. |
| `07:9D6D` | `CC 9D` | `07` | `07:9DCC` | `07:9D68` | Primary table offset 2 selects movement. |
| `07:9D6F` | `8A 9E` | `07` | `07:9E8A` | `07:9D68` | Primary table offset 4 selects submission. |
| `07:9DD1` | `DB 9D` | `07` | `07:9DDB` | `07:9DCE` | Action table offset 0 selects initial left movement. |
| `07:9DD3` | `F1 9D` | `07` | `07:9DF1` | `07:9DCE` | Action table offset 2 selects acceleration. |
| `07:9DD5` | `17 9E` | `07` | `07:9E17` | `07:9DCE` | Action table offset 4 selects right movement. |
| `07:9DD7` | `45 9E` | `07` | `07:9E45` | `07:9DCE` | Action table offset 6 selects two transition passes. |
| `07:9DD9` | `67 9E` | `07` | `07:9E67` | `07:9DCE` | Action table offset 8 selects scroll and finish. |
| `07:9DA8` | `67 B9 04` | encoded | `04:B967` | `07:9DA7` | Apply the stationary selector. |
| `07:9DDC` | `F3 D7 02` | encoded | `02:D7F3` | `07:9DDB` | Integrate horizontal speed only. |
| `07:9E40` | `2B 80 01` | encoded | `01:802B` | `07:9E3F` | Submit a single control request. |
| `07:9E4A` | `91 9E` | `07` | `07:9E91` | `07:9E49` | First transition. |
| `07:9E4F` | `A3 9E` | `07` | `07:9EA3` | `07:9E4E` | Change the target between passes. |
| `07:9E59` | `91 9E` | `07` | `07:9E91` | `07:9E58` | Second transition. |
| `07:9E8D` | `36 D6 02` | encoded | `02:D636` | `07:9E8C` | Visibility and priority queue service. |
| `07:9E9D` | `16 E0 02` | encoded | `02:E016` | `07:9E9C` | Compare and step the word buffer. |
| `00:8870` | `14 8E` | `00` | `00:8E14` | `00:8866` | Menu path for offset 2. |
| `00:8872` | `74 88` | `00` | `00:8874` | `00:8866` | Offset 4 enters the alternate parent. |
| `00:8875` | `00 80 07` | encoded | `07:8000` | `00:8874` | Bank $07 task entry. |
| `00:8E19` | `1F 8E` | `00` | `00:8E1F` | `00:8E16` | Initialize the menu. |
| `00:8E1B` | `36 8F` | `00` | `00:8F36` | `00:8E16` | Read the three-choice selection. |
| `00:8E46` | `41 88` | `00` | `00:8841` | `00:8E45` | Clear before menu setup. |
| `00:8F1E` | `C0 DC` | `00` | `00:DCC0` | `00:8F1D` | Scan the first slot through the low-bank mirror. |
| `00:8F24` | `62 81` | `00` | `00:8162` | `00:8F23` | Yield within the four-pass loop. |
| `07:811B` | `3D 88 00` | encoded | `00:883D` | `07:811A` | Call the same slot reset through a long bridge. |
| `07:8150` | `79 88 00` | encoded | `00:8879` | `07:814F` | Yield and test for interruption. |
| `07:8154` | `4F DD 00` | encoded | `00:DD4F` | `07:8153` | Scan with parent D preserved. |
| `00:DD51` | `C0 DC` | `00` | `00:DCC0` | `00:DD50` | Near scan call through the low-bank mirror. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Select the first actor and walk the ordinary 15-slot loop, also mapped in bank $00.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; The first direct page is $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Select M8/X8 on entry and before every slot.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip inactive actors.
80:DCCC   8   8   JSR $DD10         ; Call the type 3 dispatcher. Its final JMP preserves this near return.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; Nonzero $1F27 selects a separate scan tail.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance D by $40.
80:DCDA  16   8   CMP #$10D8        ; Stop at the exclusive end $10D8.
80:DCDD  16   8   BCC $80:DCC5
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Snapshot integer coordinates and dispatch by ID in the current program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save X at +$22.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save Y at +$24.
80:DD1A  16   8   SEP #$20          ; Return to byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the previous submission bit.
80:DD20   8   8   LDA $0A           ; Read ID $07 from $0D22 in the first slot.
80:DD22   8   8   ASL A             ; Double it to word displacement $0E.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; The word at $FA3D leads to $FB2A.
```

### 80:FB2A

Bridge the near call into bank $07.

```asm
; Source    M   X   Instruction       Interpretation
80:FB2A   8   8   JSL $079D66       ; Full long operand for the controller. Bank $00 sees the same instruction.
80:FB2E   8   8   RTS               ; Return to the slot loop after the controller RTL.
```

### 07:9D66

Dispatch by primary mode with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
07:9D66   8   8   LDX $01           ; Use the even mode byte directly.
07:9D68   8   8   JMP ($9D6B,X)     ; Three words at $07:9D6B select initialization, motion or stationary submission.
```

### 07:9D71

Save a working buffer and set the slot defaults.

```asm
; Source    M   X   Instruction       Interpretation
07:9D71   8   8   REP #$30          ; Both register widths are 16 during the copy.
07:9D73  16  16   PHB               ; Preserve the caller data bank across MVN.
07:9D74  16  16   LDX #$04E0
07:9D77  16  16   LDY #$CD20
07:9D7A  16  16   LDA #$001F        ; MVN copies A + 1 bytes.
07:9D7D  16  16   MVN $00,$7F       ; Encoded destination bank $7F, source bank $00. Back up 32 bytes from $00:04E0 at $7F:CD20.
07:9D80  16  16   PLB               ; Restore DB before narrowing registers.
07:9D81  16  16   SEP #$30
07:9D83   8   8   LDA #$03
07:9D85   8   8   STA $16           ; Set +$16 directly without consulting a statistics row.
07:9D87   8   8   LDA #$40
07:9D89   8   8   STA $18           ; Set +$18 directly.
07:9D8B   8   8   LDA #$3F
07:9D8D   8   8   STA $11           ; Default attribute byte $3F.
07:9D8F   8   8   LDA #$06
07:9D91   8   8   STA $12           ; Select queue offset 6.
07:9D93   8   8   STZ $34           ; Clear the transition pass counter.
07:9D95   8   8   LDA $0B
07:9D97   8   8   BNE $07:9DB0      ; Only zero takes the stationary path.
```

### 07:9D99

Set the stationary variant to the moving variant's final integer position.

```asm
; Source    M   X   Instruction       Interpretation
07:9D99   8   8   LDA #$46
07:9D9B   8   8   STA $08           ; Integer Y becomes 70 with a zero high byte.
07:9D9D   8   8   STZ $09
07:9D9F   8   8   LDA #$DE
07:9DA1   8   8   STA $05           ; Integer X becomes 222 with a zero high byte.
07:9DA3   8   8   STZ $06
07:9DA5   8   8   LDA #$00
07:9DA7   8   8   JSL $04B967       ; Select sequence zero with A. This service restores status.
07:9DAB   8   8   LDA #$04
07:9DAD   8   8   STA $01           ; Mode 4 goes straight to submission on future dispatches.
07:9DAF   8   8   RTL
```

### 07:9DB0

Initialize the moving variant using integer coordinates and signed fixed-point horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:9DB0   8   8   LDA #$0F
07:9DB2   8   8   STA $11           ; Override the default attribute byte.
07:9DB4   8   8   REP #$20
07:9DB6  16   8   LDA #$FA00
07:9DB9  16   8   STA $1A           ; $FA00 is -6 pixels per integration at 256 units per pixel.
07:9DBB  16   8   LDA #$0140
07:9DBE  16   8   STA $05           ; Start at integer X 320.
07:9DC0  16   8   LDA #$0086
07:9DC3  16   8   STA $08           ; Start at integer Y 134.
07:9DC5  16   8   SEP #$20
07:9DC7   8   8   LDA #$02
07:9DC9   8   8   STA $01           ; Primary mode 2. The enclosing slot clear supplies action 0.
07:9DCB   8   8   RTL
```

### 07:9DCC

Select one of five actions by the even byte at +$03.

```asm
; Source    M   X   Instruction       Interpretation
07:9DCC   8   8   LDX $03           ; This is the fourth slot byte. The usual +$02 is not used here.
07:9DCE   8   8   JMP ($9DD1,X)     ; Word displacements 0, 2, 4, 6 and 8 in bank $07.
```

### 07:9DDB

Move left before checking the strict threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:9DDB   8   8   JSL $02D7F3       ; $02:D7F3 adds signed +$1A to the three-byte X position and restores P.
07:9DDF   8   8   REP #$21
07:9DE1  16   8   LDA $05
07:9DE3  16   8   CMP #$0058
07:9DE6  16   8   BCS $07:9DEE      ; An unsigned integer X of 88 or greater stays in action zero.
07:9DE8  16   8   SEP #$20
07:9DEA   8   8   LDA #$02
07:9DEC   8   8   STA $03           ; With the caller defaults the 39th step gives X 86 and selects action 2.
07:9DEE   8   8   JMP $9E8A         ; A may be 8 or 16 bits here. The common tail immediately selects M8.
```

### 07:9DF1

Integrate first and then increase velocity by one pixel per update.

```asm
; Source    M   X   Instruction       Interpretation
07:9DF1   8   8   JSL $02D7F3       ; Use the old velocity for this update.
07:9DF5   8   8   REP #$21          ; Widen A and clear carry.
07:9DF7  16   8   LDA #$0100
07:9DFA  16   8   ADC $1A
07:9DFC  16   8   STA $1A           ; Store the new velocity without clamping.
07:9DFE  16   8   BEQ $07:9E0E      ; On the sixth step it reaches zero at X 65.
07:9E00  16   8   CMP #$0600
07:9E03  16   8   BNE $07:9E14      ; Any other speed except exactly +6 goes directly to submission.
07:9E05  16   8   SEP #$20
07:9E07   8   8   LDA #$04
07:9E09   8   8   STA $03           ; After 12 integrations X is 80 and the next action is 4.
07:9E0B   8   8   JMP $9E8A
```

### 07:9E0E

Change the attribute byte once at zero speed.

```asm
; Source    M   X   Instruction       Interpretation
07:9E0E  16   8   SEP #$20
07:9E10   8   8   LDA #$3F
07:9E12   8   8   STA $11           ; Restore $3F while keeping action 2.
07:9E14   8   8   JMP $9E8A         ; The other incoming branch has M16. Neither width changes this absolute jump.
```

### 07:9E17

Run right until integer X reaches at least 154 and initialize the first transition.

```asm
; Source    M   X   Instruction       Interpretation
07:9E17   8   8   JSL $02D7F3       ; Continue at +6 pixels per dispatch.
07:9E1B   8   8   REP #$21
07:9E1D  16   8   LDA $05
07:9E1F  16   8   CMP #$009A
07:9E22  16   8   BCC $07:9E8A      ; Lower X keeps this action. Starting at 80 gives 158 after 13 steps.
07:9E24  16   8   SEP #$20
07:9E26   8   8   STZ $34           ; Restart pass counting.
07:9E28   8   8   LDA #$06
07:9E2A   8   8   STA $03           ; Next dispatch runs action 6.
07:9E2C   8   8   REP #$20
07:9E2E  16   8   LDX #$1E          ; Use an 8-bit descending even index from 30 to 0.
07:9E30  16   8   LDA #$7FFF
07:9E33  16   8   STA $7FCB20,X     ; Fill 16 target words beginning at $7F:CB20 with the maximum 15-bit value.
07:9E37  16   8   DEX
07:9E38  16   8   DEX
07:9E39  16   8   BPL $07:9E33      ; The second decrement underflows after storing index zero.
07:9E3B  16   8   SEP #$20
07:9E3D   8   8   LDA #$41
07:9E3F   8   8   JSL $01802B       ; Submit one control request to the command queue on entry to action 6.
07:9E43   8   8   BRA $07:9E8A      ; End this tick without running a transition step yet.
```

### 07:9E45

Run the first pass until the shared service returns carry clear.

```asm
; Source    M   X   Instruction       Interpretation
07:9E45   8   8   LDA $34
07:9E47   8   8   BNE $07:9E55      ; A nonzero pass counter takes the second path.
07:9E49   8   8   JSR $9E91         ; Step the current words towards the first target.
07:9E4C   8   8   BCS $07:9E8A      ; Carry set keeps the pass unchanged.
07:9E4E   8   8   JSR $9EA3         ; On completion restore the saved words to the target buffer. This helper leaves X16.
```

### 07:9E51

Continue after the restore with wide indexes.

```asm
; Source    M   X   Instruction       Interpretation
07:9E51   8  16   INC $34           ; Increment the byte counter to one despite X16.
07:9E53   8  16   BRA $07:9E8A      ; The common tail handles both index widths.
```

### 07:9E55

Check for the second pass and run one step towards the saved values.

```asm
; Source    M   X   Instruction       Interpretation
07:9E55   8   8   DEC A             ; Decrement A only, preserving the stored counter.
07:9E56   8   8   BNE $07:9E61      ; Any incoming counter above one selects the final action.
07:9E58   8   8   JSR $9E91
07:9E5B   8   8   BCS $07:9E8A      ; Carry set means at least one word differed on entry.
07:9E5D   8   8   INC $34           ; Advance to counter two. Action 6 remains selected this tick.
07:9E5F   8   8   BRA $07:9E8A
```

### 07:9E61

Spend a separate update switching to final motion.

```asm
; Source    M   X   Instruction       Interpretation
07:9E61   8   8   LDA #$08
07:9E63   8   8   STA $03           ; Set action 8 without changing coordinates.
07:9E65   8   8   BRA $07:9E8A
```

### 07:9E67

Move the background and actor in opposite directions while horizontal scroll is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
07:9E67   8   8   REP #$20
07:9E69  16   8   LDA $00B9         ; Read the entire horizontal shadow word.
07:9E6C  16   8   BEQ $07:9E84      ; Zero is checked before stepping. With the caller seed it takes 32 steps and one further check.
07:9E6E  16   8   DEC $00B9         ; Two decrements reduce horizontal scroll by two.
07:9E71  16   8   DEC $00B9
07:9E74  16   8   INC $00BB         ; Two increments raise vertical scroll by two.
07:9E77  16   8   INC $00BB
07:9E7A  16   8   INC $05           ; Add two to integer X and preserve its fraction.
07:9E7C  16   8   INC $05
07:9E7E  16   8   DEC $08           ; Subtract two from integer Y and preserve its fraction.
07:9E80  16   8   DEC $08
07:9E82  16   8   BRA $07:9E8A      ; The tick reaching zero still bypasses the completion write.
```

### 07:9E84

Signal that scrolling has finished.

```asm
; Source    M   X   Instruction       Interpretation
07:9E84  16   8   SEP #$20
07:9E86   8   8   LDA #$01
07:9E88   8   8   STA $3D           ; Write 1 at $0D55. There is no local release or action change.
```

### 07:9E8A

Normalize A and make the common visibility and submission call.

```asm
; Source    M   X   Instruction       Interpretation
07:9E8A   8   8   SEP #$20          ; Entries include M16 and, just after the restore, X16. This instruction sets only M8.
07:9E8C   8   8   JSL $02D636       ; $02:D636 checks camera-relative bounds and uses +$12 on the visible path. The outer slot scan reselects widths before indexing again.
07:9E90   8   8   RTL               ; Return to the JSL bridge.
```

### 07:9E91

Step a 16-word transition and preserve the returned carry.

```asm
; Source    M   X   Instruction       Interpretation
07:9E91   8   8   REP #$30
07:9E93  16  16   LDA #$0010
07:9E96  16  16   STA $0008         ; Set absolute scratch $0008 to 16 words.
07:9E99  16  16   LDX #$01E0        ; Byte displacement $01E0 maps $0300 to $04E0 and $7F:C940 to $7F:CB20.
07:9E9C  16  16   JSL $02E016       ; $02:E016 compares each word before adjusting the three five-bit components by at most one each.
07:9EA0  16  16   SEP #$30          ; Restore M8/X8 without disturbing carry.
07:9EA2   8   8   RTS
```

### 07:9EA3

Restore the original values as the second target.

```asm
; Source    M   X   Instruction       Interpretation
07:9EA3   8   8   REP #$30
07:9EA5  16  16   PHB
07:9EA6  16  16   LDX #$CD20        ; Read from the backup.
07:9EA9  16  16   LDY #$CB20        ; Write to the active target.
07:9EAC  16  16   LDA #$001F
07:9EAF  16  16   MVN $7F,$7F       ; Both banks are $7F. A = 31 copies 32 bytes.
07:9EB2  16  16   PLB
07:9EB3  16  16   SEP #$20          ; Only A returns to eight bits. X remains 16 through the following INC and BRA.
07:9EB5   8  16   RTS
```

### 00:8864

Route the enclosing task using the word table at $00:886E.

```asm
; Source    M   X   Instruction       Interpretation
00:8864   8   8   LDX $38           ; Read the high-level mode with X8.
00:8866   8   8   JSR ($886E,X)     ; Offset 2 selects the menu and 4 enters the bank $07 path.
00:8869   8   8   JSR $8162         ; One scheduler yield between dispatches.
00:886C   8   8   BRA $00:8864
```

### 00:8874

Enter the alternate parent.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   JSL $078000       ; The long call leads to the nonzero-argument setup in bank $07.
00:8878   8   8   RTS
```

### 00:8879

Handle one scheduler yield and the parent interrupt check.

```asm
; Source    M   X   Instruction       Interpretation
00:8879   8   8   LDA #$01
00:887B   8   8   JSR $816E         ; Pass one to the task scheduler.
00:887E   8   8   LDA $AD
00:8880   8   8   BIT #$10          ; Test input bit $10 after the yield.
00:8882   8   8   BEQ $00:88A1      ; When clear the parent resumes at the next instruction.
00:8884   8   8   JSR $88CF
00:8887   8   8   JSR $88A6
00:888A   8   8   REP #$10
00:888C   8  16   LDX $8067
00:888F   8  16   TXS               ; The other path replaces the stack pointer.
00:8890   8  16   SEP #$10
00:8892   8   8   LDA #$02
00:8894   8   8   STA $38           ; Select menu mode 2.
00:8896   8   8   STZ $39
00:8898   8   8   STZ $3A
00:889A   8   8   STZ $3B
00:889C   8   8   STZ $3C
00:889E   8   8   JMP $8864         ; Resume task dispatch directly. This path bypasses the normal completion wait.
```

### 00:88A1

Resume the parent in the uninterrupted case.

```asm
; Source    M   X   Instruction       Interpretation
00:88A1   8   8   RTL               ; Return from the yield wrapper.
```

### 00:8E14

Route the menu state.

```asm
; Source    M   X   Instruction       Interpretation
00:8E14   8   8   LDX $39           ; Use the byte at +$39 as an even offset.
00:8E16   8   8   JMP ($8E19,X)     ; State 0 runs setup. State 2 handles a three-choice selection.
```

### 00:8E1F

Identify slot reset before the stationary setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8E1F   8   8   LDA #$02
00:8E21   8   8   STA $39           ; Next menu state is 2.
00:8E23   8   8   STZ $3C           ; Initial selection zero.
00:8E25   8   8   LDA #$1E
00:8E27   8   8   JSR $81C0
00:8E2A   8   8   JSR $8641
00:8E2D   8   8   LDY #$02
00:8E2F   8   8   JSR $8561
00:8E32   8   8   STZ $09D1
00:8E35   8   8   LDX #$00
00:8E37   8   8   JSR $87D7
00:8E3A   8   8   LDX #$01
00:8E3C   8   8   JSR $87D7
00:8E3F   8   8   JSR $8590
00:8E42   8   8   JSR $85C5
00:8E45   8   8   JSR $8841         ; The common clear covers the full actor array, including +$01 and +$03.
```

### 00:8F0C

Write argument zero to the first slot and perform four scheduled scans.

```asm
; Source    M   X   Instruction       Interpretation
00:8F0C   8   8   LDA #$01
00:8F0E   8   8   STA $0D18         ; Activate the first slot directly, with no free-slot search.
00:8F11   8   8   LDA #$07
00:8F13   8   8   STA $0D22         ; ID $07 goes at +$0A.
00:8F16   8   8   STZ $0D23         ; Argument +$0B is zero.
00:8F19   8   8   LDX #$04          ; Loop count 4.
00:8F1B   8   8   PHX
00:8F1C   8   8   PHD
00:8F1D   8   8   JSR $DCC0         ; Use the bank $00 mirror of $80:DCC0.
00:8F20   8   8   JSR $DD59
00:8F23   8   8   JSR $8162         ; Yield after each scan.
00:8F26   8   8   PLD
00:8F27   8   8   PLX
00:8F28   8   8   DEX
00:8F29   8   8   BNE $00:8F1B      ; The counter saved across the scan controls the loop.
00:8F2B   8   8   STZ $00B4
00:8F2E   8   8   JSR $8669
00:8F31   8   8   LDA #$FF
00:8F33   8   8   STA $3B           ; Initialize the enclosing menu countdown.
00:8F35   8   8   RTS
```

### 00:8F36

Identify the three-choice input path.

```asm
; Source    M   X   Instruction       Interpretation
00:8F36   8   8   LDA $AD
00:8F38   8   8   BIT #$08          ; Test the decrement input.
00:8F3A   8   8   BEQ $00:8F45
00:8F3C   8   8   LDA $3C
00:8F3E   8   8   DEC A
00:8F3F   8   8   BPL $00:8F52      ; Use a nonnegative result directly.
00:8F41   8   8   LDA #$02          ; Wrap below zero to index two.
00:8F43   8   8   BRA $00:8F52
```

### 00:8F45

Check the opposite direction.

```asm
; Source    M   X   Instruction       Interpretation
00:8F45   8   8   BIT #$24
00:8F47   8   8   BEQ $00:8F6D      ; With neither input, continue to the acceptance test.
00:8F49   8   8   LDA $3C
00:8F4B   8   8   INC A
00:8F4C   8   8   CMP #$03          ; The first out-of-range choice is three.
00:8F4E   8   8   BNE $00:8F52
00:8F50   8   8   LDA #$00          ; Wrap to zero.
```

### 00:8F6D

Choose between acceptance and another slot scan.

```asm
; Source    M   X   Instruction       Interpretation
00:8F6D   8   8   LDA $AD
00:8F6F   8   8   BIT #$10
00:8F71   8   8   BEQ $00:8F81      ; When the bit is clear continue into the actor loop.
00:8F73   8   8   LDA #$04
00:8F75   8   8   STA $39           ; Acceptance selects menu state 4.
00:8F77   8   8   LDA #$3C
00:8F79   8   8   STA $3B
00:8F7B   8   8   LDA #$08
00:8F7D   8   8   STA $0A31
00:8F80   8   8   RTS
```

### 00:8F81

Keep scanning the stationary object while the selection remains open.

```asm
; Source    M   X   Instruction       Interpretation
00:8F81   8   8   PHD
00:8F82   8   8   JSR $DCC0         ; Submit active actors again.
00:8F85   8   8   PLD
00:8F86   8   8   JSR $DD59
00:8F89   8   8   JSL $04BE35
00:8F8D   8   8   DEC $3B           ; The enclosing menu owns this timer, independently of the actor.
00:8F8F   8   8   BEQ $00:8F92
00:8F91   8   8   RTS
```

### 00:883D

Bridge the slot reset call.

```asm
; Source    M   X   Instruction       Interpretation
00:883D   8   8   JSR $8841         ; Call the same clear used during menu initialization.
00:8840   8   8   RTL
```

### 00:8841

Verify a zero mode and action in the first actor record before use.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB
00:8842   8   8   PHP
00:8843   8   8   SEP #$30
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; Select DB $00.
00:8849   8   8   REP #$30
00:884B  16  16   LDX #$09D8        ; Start at $09D8, below the actor array.
00:884E  16  16   LDY #$0ACF        ; Clear $0ACF consecutive words.
00:8851  16  16   STZ $0000,X       ; Includes the mode, action, fractions and completion byte of the first record.
00:8854  16  16   INX
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851
00:8859  16  16   PLP               ; Restore the incoming register widths.
```

### 00:885A

Return with the previous data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; Restore DB.
00:885B   8   8   RTS
```

### 07:8000

Identify the bank $07 parent entry.

```asm
; Source    M   X   Instruction       Interpretation
07:8000   8   8   LDA #$00
07:8002   8   8   XBA               ; Clear the hidden accumulator byte as well.
07:8003   8   8   LDA #$00
07:8005   8   8   TCD               ; Use D = 0 for the enclosing task.
```

### 07:80FF

Seed the BG2 scroll and clear the object area before activation.

```asm
; Source    M   X   Instruction       Interpretation
07:80FF   8   8   LDA #$40
07:8101   8   8   STA $00B9         ; Set $00B9 to $0040 with the next byte clear.
07:8104   8   8   STZ $00BA
07:8107   8   8   LDA #$C0
07:8109   8   8   STA $00BB         ; Set $00BB to $FFC0 with the high byte written below.
07:810C   8   8   LDA #$FF
07:810E   8   8   STA $00BC
07:8111   8   8   JSL $008879
07:8115   8   8   LDA $0040
07:8118   8   8   BNE $07:8111      ; Yield until $0040 is zero.
07:811A   8   8   JSL $00883D       ; Clear the slot range including $0D18.
```

### 07:811E

Run the moving variant in a fixed slot, wait for completion and switch parent state.

```asm
; Source    M   X   Instruction       Interpretation
07:811E   8   8   LDA #$01
07:8120   8   8   STA $0D18         ; Activate slot one directly.
07:8123   8   8   LDA #$02
07:8125   8   8   STA $0D23         ; Set argument 2.
07:8128   8   8   LDA #$07
07:812A   8   8   STA $0D22         ; Write ID $07 to the same slot as the menu.
07:812D   8   8   STZ $0D55         ; Clear the flag at slot +$3D.
07:8130   8   8   LDY #$02
07:8132   8   8   JSL $01805B
07:8136   8   8   LDA #$04
07:8138   8   8   STA $1F22
07:813B   8   8   LDA #$04
07:813D   8   8   STA $1F23
07:8140   8   8   JSL $00DD55
07:8144   8   8   STZ $00E4
07:8147   8   8   STZ $00E6
07:814A   8   8   LDA #$08
07:814C   8   8   STA $1F22
07:814F   8   8   JSL $008879       ; The yield can transfer out early on input bit $10.
07:8153   8   8   JSL $00DD4F       ; Invoke the normal scan with D saved.
07:8157   8   8   JSL $00DD55
07:815B   8   8   LDA $0D55         ; Poll slot +$3D after the scan.
07:815E   8   8   BEQ $07:814F      ; Wait for a nonzero result.
07:8160   8   8   LDA #$7E
07:8162   8   8   STA $0A5F         ; Load a separate 126-yield delay.
07:8165   8   8   JSL $008879
07:8169   8   8   DEC $0A5F         ; Consume one per uninterrupted return.
07:816C   8   8   BNE $07:8165      ; No explicit actor scan in this delay loop.
07:816E   8   8   STZ $0038         ; Reset the high-level mode and set the next task state bytes to 4.
07:8171   8   8   LDA #$04
07:8173   8   8   STA $0039
07:8176   8   8   LDA #$04
07:8178   8   8   STA $003A
07:817B   8   8   STZ $003B
07:817E   8   8   STZ $003C
07:8181   8   8   JSL $0088A2
07:8185   8   8   RTL               ; Return to the outer task.
```

### 00:DD4F

Protect parent D across the actor loop.

```asm
; Source    M   X   Instruction       Interpretation
00:DD4F   8   8   PHD
00:DD50   8   8   JSR $DCC0         ; Near call in bank $00 executes the same bytes as the bank $80 scan.
00:DD53   8   8   PLD               ; Restore the enclosing direct page.
00:DD54   8   8   RTL
```

### 02:E016

Establish why the transition can take one further dispatch after the last update.

```asm
; Source    M   X   Instruction       Interpretation
02:E016  16  16   PHP
02:E017  16  16   REP #$20
02:E019  16  16   STZ $000A         ; Clear the number of already matching words.
02:E01C  16  16   LDY $0008         ; Use the caller count of 16.
02:E01F  16  16   STZ $0000
02:E022  16  16   LDA $7FC940,X     ; Load a target word at the supplied byte displacement.
02:E026  16  16   CMP $0300,X       ; Compare with the current word before any channel changes.
02:E029  16  16   BNE $02:E031      ; A mismatch enters the component adjustment path at $02:E031, which writes $0300,X and joins at $02:E09D.
02:E02B  16  16   INC $000A         ; Count equality only on entry.
02:E02E  16  16   JMP $E09D
```

### 02:E09D

Iterate across two-byte entries.

```asm
; Source    M   X   Instruction       Interpretation
02:E09D  16  16   INX               ; Increment twice to select the next word.
02:E09E  16  16   INX
02:E09F  16  16   DEY
02:E0A0  16  16   BEQ $02:E0A5      ; After all 16, check the count.
02:E0A2  16  16   JMP $E01F
```

### 02:E0A5

Return a carry result based on how many entries already matched.

```asm
; Source    M   X   Instruction       Interpretation
02:E0A5  16  16   SEP #$20
02:E0A7   8  16   LDA #$01
02:E0A9   8  16   STA $00A1         ; Mark the buffer for publication.
02:E0AC   8  16   LDA $0008
02:E0AF   8  16   CMP $000A         ; Compare the count bytes. With 16 entries there is no count truncation.
02:E0B2   8  16   BEQ $02:E0B7      ; Equality restores P and explicitly clears carry.
02:E0B4   8  16   PLP
```

### 02:E0B5

Tell this caller to repeat the same pass.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B5  16  16   SEC               ; Carry set after PLP.
02:E0B6  16  16   RTL
```

### 02:E0B7

Restore caller status on equality.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B7   8  16   PLP               ; PLP restores M16/X16 on this call.
```

### 02:E0B8

Report pass completion.

```asm
; Source    M   X   Instruction       Interpretation
02:E0B8  16  16   CLC               ; Clear carry only after the status restore.
02:E0B9  16  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-volt-catfish.md`

## Open questions

- This review establishes callers and CPU-visible state statically. No runtime frame count, final display or particular depicted subject was verified. Other computed callers cannot be excluded.
- For unmodified 15-bit words, let d be the maximum component distance from the first transition target. Each pass takes d + 1 calls including the final equal-on-entry check. The moving path then takes 101 + 2d actor dispatches through the first done write, including initialization. This assumes a cleared slot, no outside changes or skipped updates, and no interruption by the parent. The initial contents were not sampled.
- The immediate ID $07 writes at $04:B6B5, $07:A7F7 and $07:A84B follow allocators for other pools. The loop around $01:A64B handles slots starting at $1818 with stride $20. These do not establish additional callers of the $FA2F table.
- The normal pass through $00:DCC0 is shown. Its alternate scan for nonzero $1F27 and other objects sharing the transition service are outside this review.
