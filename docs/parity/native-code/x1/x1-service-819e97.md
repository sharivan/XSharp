# X1 — Helmet ceiling probes, foreground mutation and redraw queue

X1 header revision 00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The headroom check stops at the first masked solid sample and can allow $3C with the helmet. Actual jump contact uses a separate procedure. It probes right then left at Y minus 19, compares the entire returned byte with $3C and completes each successful map change before the next probe. The map word increments even if the subsequent redraw falls outside the camera window. Each visible hit queues two four-byte payloads in 16 bytes of WRAM. Either hit sets a shared result bit and one two-update pause. In the SHA-256-verified controlled fixture for this ROM, helmet steps 8 to 9 change both map IDs from 799 to 800. At steps 9, 10 and 11 the timer reads 2, 1 and 0 while Y stays 386 and VY stays 915. Motion resumes at step 12. This is archived evidence, with no new emulator run.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$03 | 1 | Jump substate. A successful helmet interaction selects $04 and restores $02 only after the wait. | `81:84C9`, `81:851A` |
| Player direct page $0BA8 | +$05 | 2 | Integer X coordinate in pixels. Recomputed separately for X plus eight and X minus eight. | `81:9EB4`, `81:9ED3` |
| Player direct page $0BA8 | +$08 | 2 | Integer player Y coordinate. The mutation helper subtracts 19 pixels. | `81:9EE9`, `81:9EEC` |
| Player direct page $0BA8 | +$20 | 2 | Bank-local pointer to the active probe record for headroom checks. Offsets 5 through 8 supply the sample geometry. | `84:995A`, `84:9976`, `84:998A` |
| Player direct page $0BA8 | +$29 | 1 | Signed horizontal sample displacement in pixels. For a helmet hit the two values are +8 and -8 in that order. | `81:9EA8`, `81:9EC7`, `84:996B`, `84:997F`, `84:9993` |
| Player direct page $0BA8 | +$2A | 1 | Signed vertical displacement. Helmet break uses -19. The earlier clearance test derives its offset from record bytes. | `81:9EA4`, `84:9966` |
| Player direct page $0BA8 | +$5E | 1 | Saved contact bits. Mask $08 requests investigation of the ceiling during an active jump. | `81:84BC`, `81:84BE` |
| Player direct page $0BA8 | +$7E | 1 | Bit $04 accumulates success across probes. The next call clears it before checking equipment. The returned zero flag tests this bit alone. | `81:9E99`, `81:9EC3`, `81:9EE2`, `81:9EE6` |
| Player direct page $0BA8 | +$84 | 1 | Remaining pause updates. Initialized to two on success and decremented only on dispatch of the pause handler here. | `81:84CD`, `81:8514` |
| Absolute WRAM | $1F99 | 1 | Bit $01 enables both the headroom exception and the independent ceiling break path. | `84:99A4`, `81:9E9B` |
| Probe record via player +$20 | +$05 | 4 | Record bytes 5 and 6 give the X and Y origins. Byte 7 is added to or subtracted from X. Byte 8 is subtracted from Y before subtracting two more pixels. | `84:995C`, `84:9960`, `84:9968`, `84:997C`, `84:9990` |
| WRAM scratch | $0000 | 4 | Two little-endian pixel words, X then Y. Each successful side recomputes its position before calling the foreground services. | `81:9EB9`, `81:9ED8`, `81:9EEF`, `84:9174`, `84:917C`, `80:B8E7`, `80:B8FE` |
| WRAM scratch during mutation | $0010 | 3 | Long pointer for the layout lookup. The map helper stores $E800 then $007E, so the three address bytes specify $7EE800. The fourth byte is cleared as a side effect. | `84:916D`, `84:9172`, `84:91A0` |
| WRAM scratch during mutation | $0006 | 2 | Even byte offset within a scene. Each cell covers 16 by 16 pixels and occupies one map word. Rows are 32 bytes. | `84:918A`, `84:91A9` |
| Foreground WRAM | $7EE800 | 1024 | Addressed layout range. X and Y bits 8 through 12 select a column and row. The mutation reads a word but uses only the low scene byte. The redraw reads one byte. | `84:91A0`, `84:91A2`, `80:BA8A`, `80:B94F` |
| Placed map at $7E2000 plus X | +$0000 | 2 | Map ID at scene offset plus row times 32 plus column times two. The mutation uses long indexed addressing and increments this word with no bounds check. | `84:9138`, `84:913C`, `84:913D`, `84:91AB` |
| Absolute WRAM | $1FA3 | 4 | Camera X and Y words from $1E4D and $1E50. Relative pixel coordinates are each shifted by 16 for the visibility test. | `80:BA72`, `80:BA78`, `80:B8EA`, `80:B901` |
| Absolute WRAM | $1FAD | 3 | Stage definition pointer assembled by overlapping word stores. The low word enters the offset sum. DBR receives the bank byte separately. | `80:BA96`, `80:BA9C`, `80:B985`, `80:B98D`, `80:B992` |
| WRAM scratch during refresh | $0010 | 2 | First destination in VRAM words. The second row starts 32 words later. This scratch replaces the previous layout pointer. | `80:B9EE`, `80:B92C`, `80:B92E`, `80:B936` |
| WRAM scratch during refresh | $0014 | 2 | Scene pointer low word. The corresponding bank is $7E, selected explicitly before the indirect byte read. | `80:BA06`, `80:B94E`, `80:B94F` |
| WRAM scratch during refresh | $0018 | 2 | Bank $7E pointer low word to the post-mutation cell. | `80:B975`, `80:B97F` |
| WRAM scratch during refresh | $001C | 2 | Definition pointer low word. The code adds the map ID times eight to the definition base and advances by two after each word. | `80:B989`, `80:B995`, `80:B997`, `80:B9B3` |
| Absolute WRAM via data bank | $00A5 | 2 | Queue length and next insertion position in bytes. A visible mutation advances the cursor by 16. A clipped one exits without publishing a record. | `80:B91C`, `80:B9BD`, `80:B9C4` |
| Queue record at $7EF000 plus insertion offset | +$00 | 1 | Control byte $80, written for each of the two records at an eight-byte stride. | `80:B921`, `80:B925` |
| Queue record at $7EF000 plus insertion offset | +$01 | 2 | Destination word in little-endian order. The second record uses the first destination plus $20. | `80:B92E`, `80:B936` |
| Queue record at $7EF000 plus insertion offset | +$03 | 1 | Payload size of four bytes for each row. | `80:B940`, `80:B944` |
| Queue record at $7EF000 plus insertion offset | +$04 | 4 | Two definition words per record. The pair of records holds four consecutive words. | `80:B99B`, `80:B9A5`, `80:B9AF`, `80:B9B9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8582` | `58 99 84` | encoded | `84:9958` | `81:8581` | Long headroom call on the falling path, before side eligibility. |
| `84:996E` | `A4 90` | `84` | `84:90A4` | `84:996D` | Local terrain sample used for the center point, with the same target for both side probes. |
| `81:84C3` | `97 9E` | `81` | `81:9E97` | `81:84C2` | Jump contact calls the two-sided helmet procedure in program bank $81. |
| `81:84D2` | `33 A3 84` | encoded | `84:A333` | `81:84D1` | Single shake request after combining both probe outcomes. |
| `81:9EAB` | `A0 90 84` | encoded | `84:90A0` | `81:9EAA` | Long entry of the terrain sampler for the right point. |
| `81:9ECA` | `A0 90 84` | encoded | `84:90A0` | `81:9EC9` | Long entry of the terrain sampler for the left point. |
| `81:9EBD` | `E9 9E` | `81` | `81:9EE9` | `81:9EBC` | Right point calls the coordinate and mutation helper in bank $81. |
| `81:9EDC` | `E9 9E` | `81` | `81:9EE9` | `81:9EDB` | Left point reuses the helper with a different X word. |
| `81:9EF3` | `29 91 84` | encoded | `84:9129` | `81:9EF2` | Long call commits a foreground word before requesting redraw. |
| `81:9EF7` | `D7 B8 80` | encoded | `80:B8D7` | `81:9EF6` | Long call offers the updated location to the refresh producer. |
| `81:9F03` | `0E 9F` | `81` | `81:9F0E` | `81:9F02` | Helmet entry to the debris path in bank $81. |
| `84:912A` | `2D 91` | `84` | `84:912D` | `84:9129` | Bank-local word mutation routine behind the long-call veneer. |
| `84:9136` | `6A 91` | `84` | `84:916A` | `84:9135` | Foreground cell resolution from the coordinate pair. |
| `80:B8D8` | `DB B8` | `80` | `80:B8DB` | `80:B8D7` | Bank-local foreground refresh producer. |
| `80:B8E5` | `69 BA` | `80` | `80:BA69` | `80:B8E4` | Populate foreground camera and address parameters. |
| `80:B916` | `CB B9` | `80` | `80:B9CB` | `80:B915` | Calculate the two pointers after passing both camera gates. |
| `80:B913` | `C7 B9` | `80` | `80:B9C7` | `80:B912` | Bottom-edge rejection joins the common status and bank restore path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8581

Headroom gate on the falling wall-kick path.

```asm
; Source    M   X   Instruction       Interpretation
81:8581   8   8   JSL $849958       ; Call with byte accumulator and indexes before checking the side wall.
81:8585   8   8   BCS $81:85B4      ; Carry set bypasses the wall-kick probe.
81:8587   8   8   JSL $849A24       ; With headroom admitted, test the sides separately.
81:858B   8   8   BCC $81:85AD      ; Carry clear here means the wall test failed.
```

### 84:9958

Probe center, positive X and negative X for overhead clearance.

```asm
; Source    M   X   Instruction       Interpretation
84:9958   8   8   REP #$10          ; Keep the accumulator short and widen indexes for the record pointer at +$20.
84:995A   8  16   LDX $20
84:995C   8  16   LDA $0006,X
84:995F   8  16   SEC
84:9960   8  16   SBC $0008,X
84:9963   8  16   SEC
84:9964   8  16   SBC #$02
84:9966   8  16   STA $2A           ; Set signed Y offset to record byte 6 minus byte 8 minus two.
84:9968   8  16   LDA $0005,X
84:996B   8  16   STA $29           ; Start at record X offset, byte 5.
84:996D   8  16   JSR $90A4         ; Sample the center. The local terrain helper restores its entry widths.
84:9970   8  16   AND #$3F          ; Only six low material bits participate in this admission test.
84:9972   8  16   CMP #$34
84:9974   8  16   BCS $84:999C      ; The first value at least $34 goes straight to the exception test.
84:9976   8  16   LDX $20
84:9978   8  16   LDA $0005,X
84:997B   8  16   CLC
84:997C   8  16   ADC $0007,X
84:997F   8  16   STA $29           ; Try byte 5 plus byte 7.
84:9981   8  16   JSR $90A4         ; Sample the positive side.
84:9984   8  16   AND #$3F
84:9986   8  16   CMP #$34
84:9988   8  16   BCS $84:999C      ; Stop here if this material reaches $34.
84:998A   8  16   LDX $20
84:998C   8  16   LDA $0005,X
84:998F   8  16   SEC
84:9990   8  16   SBC $0007,X
84:9993   8  16   STA $29           ; Try byte 5 minus byte 7.
84:9995   8  16   JSR $90A4         ; Sample the negative side.
84:9998   8  16   AND #$3F
84:999A   8  16   CMP #$34          ; Leave the final threshold result in carry.
84:999C   8  16   SEP #$10          ; Restore short indexes without disturbing carry.
84:999E   8   8   BCC $84:99AE      ; All three below threshold return carry clear.
```

### 84:99A0

Apply the helmet exception to the first solid sample.

```asm
; Source    M   X   Instruction       Interpretation
84:99A0   8   8   CMP #$3C
84:99A2   8   8   BNE $84:99AD      ; Any encountered solid other than masked $3C blocks.
84:99A4   8   8   LDA $1F99
84:99A7   8   8   BIT #$01
84:99A9   8   8   BEQ $84:99AD      ; The $3C exception requires equipment bit $01.
84:99AB   8   8   CLC               ; Allow clearance immediately without changing a map or probing any remaining side.
84:99AC   8   8   RTL
```

### 84:99AD

Return a blocked result or use the shared clear exit.

```asm
; Source    M   X   Instruction       Interpretation
84:99AD   8   8   SEC               ; Set carry for a blocking sample. A clear path enters directly at the RTL.
84:99AE   8   8   RTL
```

### 81:84BC

On prior ceiling contact, test for a successful helmet break.

```asm
; Source    M   X   Instruction       Interpretation
81:84BC   8   8   LDA $5E
81:84BE   8   8   BIT #$08          ; The saved contact mask uses bit $08 for ceiling.
81:84C0   8   8   BEQ $81:84D9      ; Without that bit resume regular air control.
81:84C2   8   8   JSR $9E97         ; The active jump controller calls the helmet routine with byte widths.
81:84C5   8   8   BEQ $81:84D6      ; Branch on the returned zero flag. The accumulator itself may contain unrelated bits.
81:84C7   8   8   LDA #$04
81:84C9   8   8   STA $03           ; Enter jump substate $04 once, even on a double hit.
81:84CB   8   8   LDA #$02
81:84CD   8   8   STA $84           ; Load two more stationary updates.
81:84CF   8   8   LDA #$0F
81:84D1   8   8   JSL $84A333       ; Request camera shake with argument $0F.
81:84D5   8   8   RTS               ; Return before ordinary movement and pose advancement.
```

### 81:84D6

Ordinary ceiling contact selects the fall request.

```asm
; Source    M   X   Instruction       Interpretation
81:84D6   8   8   JMP $9658         ; No helmet success sends control to the state $08 setter.
```

### 81:8514

Defer motion for both countdown updates.

```asm
; Source    M   X   Instruction       Interpretation
81:8514   8   8   DEC $84           ; Spend one count on each dispatch of jump substate $04.
81:8516   8   8   BNE $81:851C      ; Return immediately if time remains.
81:8518   8   8   LDA #$02
81:851A   8   8   STA $03           ; At zero restore substate $02. This update still returns without integrating movement.
81:851C   8   8   RTS
```

### 81:9E97

Clear the per-call result and process the right probe.

```asm
; Source    M   X   Instruction       Interpretation
81:9E97   8   8   LDA #$04
81:9E99   8   8   TRB $7E           ; Clear only +$7E bit $04, including when the helmet is missing.
81:9E9B   8   8   LDA $1F99
81:9E9E   8   8   BIT #$01
81:9EA0   8   8   BEQ $81:9EE4      ; Equipment bit $01 clear skips both probes and reports failure.
81:9EA2   8   8   LDA #$ED
81:9EA4   8   8   STA $2A           ; The signed displacement $ED is minus 19 pixels.
81:9EA6   8   8   LDA #$08
81:9EA8   8   8   STA $29           ; First horizontal displacement is plus eight.
81:9EAA   8   8   JSL $8490A0       ; Sample material at the player integer coordinates plus these signed bytes.
81:9EAE   8   8   CMP #$3C
81:9EB0   8   8   BNE $81:9EC5      ; Skip this mutation unless the unmasked result equals $3C. The left probe still runs.
81:9EB2   8   8   REP #$21          ; Widen the accumulator and clear carry, keeping indexes short.
81:9EB4  16   8   LDA $05
81:9EB6  16   8   ADC #$0008
81:9EB9  16   8   STA $0000         ; Pass the integer X coordinate plus eight in scratch word $0000.
81:9EBC  16   8   JSR $9EE9         ; Complete the right change and its side effects before testing the left.
81:9EBF  16   8   SEP #$20          ; Restore byte operations after the word helper.
81:9EC1   8   8   LDA #$04
81:9EC3   8   8   TSB $7E           ; Remember success in bit $04.
```

### 81:9EC5

Test the left probe independently at the same Y.

```asm
; Source    M   X   Instruction       Interpretation
81:9EC5   8   8   LDA #$F8
81:9EC7   8   8   STA $29           ; Replace only the horizontal offset with minus eight.
81:9EC9   8   8   JSL $8490A0       ; Resample after any right-side map change.
81:9ECD   8   8   CMP #$3C
81:9ECF   8   8   BNE $81:9EE4      ; A miss keeps any earlier success.
81:9ED1   8   8   REP #$21          ; Use word A and clear carry for the signed offset.
81:9ED3  16   8   LDA $05
81:9ED5  16   8   ADC #$FFF8
81:9ED8  16   8   STA $0000         ; Pass X minus eight in $0000.
81:9EDB  16   8   JSR $9EE9         ; Apply the same complete transaction on this side.
81:9EDE  16   8   SEP #$20          ; Switch back to byte A.
81:9EE0   8   8   LDA #$04
81:9EE2   8   8   TSB $7E           ; Set the same success bit for a Boolean result across both probes.
```

### 81:9EE4

Return the combined outcome in Z.

```asm
; Source    M   X   Instruction       Interpretation
81:9EE4   8   8   LDA $7E
81:9EE6   8   8   BIT #$04          ; BIT immediate makes Z clear if either side succeeded without masking A itself.
81:9EE8   8   8   RTS
```

### 81:9EE9

Apply a hit at the supplied X and at player Y minus 19.

```asm
; Source    M   X   Instruction       Interpretation
81:9EE9  16   8   LDA $08
81:9EEB  16   8   CLC
81:9EEC  16   8   ADC #$FFED        ; The preceding caller already selected 16-bit A. Add signed $FFED.
81:9EEF  16   8   STA $0002         ; Complete the pixel coordinate pair at $0000 and $0002.
81:9EF2  16   8   JSL $849129       ; Increment the foreground word first. The service preserves M16 X8 for this caller.
81:9EF6  16   8   JSL $80B8D7       ; Offer a camera-clipped refresh of the updated word. The service restores entry widths.
81:9EFA  16   8   SEP #$20          ; Select byte A before the event request.
81:9EFC   8   8   LDA #$23
81:9EFE   8   8   JSL $8088CD       ; Submit the CPU-side event after the refresh attempt.
81:9F02   8   8   JSR $9F0E         ; Enter the helmet debris path with byte A and short indexes.
81:9F05   8   8   REP #$20          ; Return with word A, matching both call sites.
81:9F07  16   8   RTS
```

### 84:9129

Long-call entry for placed map increment.

```asm
; Source    M   X   Instruction       Interpretation
84:9129  16   8   JSR $912D         ; Enter the bank-local mutation helper. Widths shown follow the helmet caller.
84:912C  16   8   RTL
```

### 84:912D

Increment a 16-bit foreground entry in WRAM.

```asm
; Source    M   X   Instruction       Interpretation
84:912D  16   8   PHP               ; Save the entry status before changing widths.
84:912E  16   8   PHD
84:912F  16   8   REP #$30          ; Use word accumulator and indexes.
84:9131  16  16   LDA #$0000
84:9134  16  16   TCD               ; Use direct page zero for the supplied pixel words and scratch.
84:9135  16  16   JSR $916A         ; Resolve the caller coordinates to X, an even byte offset.
84:9138  16  16   LDA $7E2000,X     ; Read the current map word from the explicit long WRAM base.
84:913C  16  16   INC A             ; Increment modulo 65536 without consulting a successor table.
84:913D  16  16   STA $7E2000,X     ; Commit immediately, before redraw eligibility is known.
84:9141  16  16   PLD               ; Restore the player direct page.
84:9142  16  16   PLP               ; Restore entry widths. The boots caller instead enters with both widths at 16.
```

### 84:9143

Return to the map mutation veneer.

```asm
; Source    M   X   Instruction       Interpretation
84:9143  16   8   RTS               ; RTS returns to the RTL at $84912C.
```

### 84:916A

Resolve a 32 by 32 scene layout and a 16 by 16 cell grid per scene.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Install the foreground layout low word $E800.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12           ; The low byte here supplies bank $7E for the indirect long read.
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; The local row contributes (Y & $F0) shifted left once, or 32 bytes per cell row.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE        ; Drop the final within-cell X bit. The result is twice the local column.
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Keep the even within-scene byte offset, from $0000 through $01FE.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F
84:9192  16  16   STA $04           ; Reuse scratch for the five scene-column bits of X.
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00
84:9199  16  16   LSR A             ; Three right shifts turn the selected Y bits into the scene-row contribution with stride 32.
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04
84:919F  16  16   TAY               ; Y is now a layout byte index from $0000 through $03FF.
84:91A0  16  16   LDA [$10],Y       ; Read through $7EE800 plus Y as a word and retain only the low scene byte.
84:91A2  16  16   AND #$00FF
84:91A5  16  16   TAY               ; Preserve the scene ID in Y.
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; Swap then shift to multiply the ID by $0200 in 16-bit arithmetic.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06           ; Add the local offset. The 16-bit result retains only seven scene-ID bits after scaling.
84:91AB  16  16   TAX               ; Return this byte offset in X for use with base $7E2000.
84:91AC  16  16   RTS
```

### 80:B8D7

Long-call entry for one foreground refresh request.

```asm
; Source    M   X   Instruction       Interpretation
80:B8D7  16   8   JSR $B8DB         ; Call the local producer with the same coordinates as the map change.
80:B8DA  16   8   RTL
```

### 80:B8DB

Save caller state and test the left edge of the refresh window.

```asm
; Source    M   X   Instruction       Interpretation
80:B8DB  16   8   PHB               ; Save the data bank before selecting WRAM and stage data.
80:B8DC  16   8   PHD
80:B8DD  16   8   PHP
80:B8DE  16   8   REP #$30          ; Use 16-bit arithmetic and indexes.
80:B8E0  16  16   LDA #$0000
80:B8E3  16  16   TCD               ; Set direct page to zero for scratch and input words.
80:B8E4  16  16   JSR $BA69         ; Copy the foreground camera and map base parameters.
80:B8E7  16  16   LDA $00
80:B8E9  16  16   SEC
80:B8EA  16  16   SBC $1FA3
80:B8ED  16  16   CLC
80:B8EE  16  16   ADC #$0010        ; Form (X minus camera X plus 16) modulo 65536.
80:B8F1  16  16   BPL $80:B8F6      ; Only nonnegative results reach the upper bound.
80:B8F3  16  16   JMP $B9C7         ; Outside the window, restore caller state without touching the queue.
```

### 80:B8F6

Bound the shifted horizontal coordinate.

```asm
; Source    M   X   Instruction       Interpretation
80:B8F6  16  16   CMP #$0120
80:B8F9  16  16   BMI $80:B8FE      ; For a nonnegative input the negative subtraction result admits shifted X below $0120.
80:B8FB  16  16   JMP $B9C7         ; Reject relative X at or above 272 pixels in the ordinary coordinate range.
```

### 80:B8FE

Check the top edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B8FE  16  16   LDA $02
80:B900  16  16   SEC
80:B901  16  16   SBC $1FA5
80:B904  16  16   CLC
80:B905  16  16   ADC #$0010        ; Compute Y minus camera Y plus 16.
80:B908  16  16   BPL $80:B90D      ; Only nonnegative shifted Y proceeds.
80:B90A  16  16   JMP $B9C7         ; Reject coordinates above the 16-pixel margin.
```

### 80:B90D

Check the bottom edge.

```asm
; Source    M   X   Instruction       Interpretation
80:B90D  16  16   CMP #$0100
80:B910  16  16   BMI $80:B915      ; Require shifted Y below $0100. Together the tests admit relative X from -16 to 271 and Y from -16 to 239.
80:B912  16  16   JMP $B9C7         ; Reject relative Y of 240 or higher in the ordinary range.
```

### 80:B915

Build two eight-byte queue headers for the visible map.

```asm
; Source    M   X   Instruction       Interpretation
80:B915  16  16   JSR $B9CB         ; Calculate the destination word and foreground layout address.
80:B918  16  16   SEP #$20          ; Select byte A for the two control fields.
80:B91A   8  16   REP #$10
80:B91C   8  16   LDX $00A5         ; Use the existing queue length in bytes as the insertion offset.
80:B91F   8  16   LDA #$80
80:B921   8  16   STA $7EF000,X     ; Write $80 to the first record control byte.
80:B925   8  16   STA $7EF008,X     ; Write the same control byte eight bytes later.
80:B929   8  16   INX
80:B92A   8  16   REP #$20          ; Use word writes for destinations.
80:B92C  16  16   LDA $10
80:B92E  16  16   STA $7EF000,X     ; First destination is the word calculated in $10.
80:B932  16  16   CLC
80:B933  16  16   ADC #$0020
80:B936  16  16   STA $7EF008,X     ; Second destination is 32 words later.
80:B93A  16  16   INX
80:B93B  16  16   INX
80:B93C  16  16   SEP #$20          ; Return to byte A for the payload sizes.
80:B93E   8  16   LDA #$04
80:B940   8  16   STA $7EF000,X     ; First payload is four bytes.
80:B944   8  16   STA $7EF008,X     ; Second payload is four bytes.
80:B948   8  16   INX               ; X now addresses the first payload at insertion offset plus four.
80:B949   8  16   SEP #$20
```

### 80:B94B

Read the scene ID and locate the updated foreground map word.

```asm
; Source    M   X   Instruction       Interpretation
80:B94B   8  16   LDA #$7E
80:B94D   8  16   PHA
80:B94E   8  16   PLB               ; Select DBR $7E for indirect reads.
80:B94F   8  16   LDA ($14)         ; Fetch one scene byte using the pointer at $14.
80:B951   8  16   REP #$20          ; Return to 16-bit A and discard stale high bits.
80:B953  16  16   AND #$00FF
80:B956  16  16   XBA
80:B957  16  16   ASL A
80:B958  16  16   CLC
80:B959  16  16   ADC $001FAB       ; Scale the scene byte by $0200 and add foreground base $2000.
80:B95D  16  16   STA $0E           ; Keep the low word as the scene base.
80:B95F  16  16   LDA $00
80:B961  16  16   AND #$00F0
80:B964  16  16   LSR A
80:B965  16  16   LSR A
80:B966  16  16   LSR A
80:B967  16  16   CLC
80:B968  16  16   ADC $0E
80:B96A  16  16   STA $0E           ; Add the cell column times two.
80:B96C  16  16   LDA $02
80:B96E  16  16   AND #$00F0
80:B971  16  16   ASL A
80:B972  16  16   CLC
80:B973  16  16   ADC $0E
80:B975  16  16   STA $18           ; Add the cell row times 32 to produce a bank-local pointer at $18.
```

### 80:B977

Convert the updated map ID to an eight-byte definition offset.

```asm
; Source    M   X   Instruction       Interpretation
80:B977  16  16   SEP #$20
80:B979   8  16   LDA #$7E
80:B97B   8  16   PHA
80:B97C   8  16   PLB               ; Set DBR to $7E again.
80:B97D   8  16   REP #$20
80:B97F  16  16   LDA ($18)         ; Read the updated map ID as a word via ($18).
80:B981  16  16   ASL A             ; Three shifts multiply the ID by eight in the low word.
80:B982  16  16   ASL A
80:B983  16  16   ASL A
80:B984  16  16   CLC
80:B985  16  16   ADC $001FAD       ; Add the stage definition table base supplied through $1FAD.
80:B989  16  16   STA $1C           ; Keep the bank-local definition offset in $1C.
```

### 80:B98B

Fill both payloads and advance the byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
80:B98B  16  16   SEP #$20
80:B98D   8  16   LDA $001FAF       ; Select the bank byte copied from $0B97.
80:B991   8  16   PHA
80:B992   8  16   PLB               ; Switch DBR to the stage definition bank.
80:B993   8  16   REP #$20
80:B995  16  16   LDA ($1C)         ; Read word zero with DBR and the low address at $1C.
80:B997  16  16   INC $1C           ; Each pair of increments advances the low pointer by two without changing the bank.
80:B999  16  16   INC $1C
80:B99B  16  16   STA $7EF000,X     ; First payload, first word at queue offset +4.
80:B99F  16  16   LDA ($1C)         ; Read definition word one.
80:B9A1  16  16   INC $1C
80:B9A3  16  16   INC $1C
80:B9A5  16  16   STA $7EF002,X     ; First payload, second word at +6.
80:B9A9  16  16   LDA ($1C)         ; Read definition word two.
80:B9AB  16  16   INC $1C
80:B9AD  16  16   INC $1C
80:B9AF  16  16   STA $7EF008,X     ; Second payload, first word at +12.
80:B9B3  16  16   LDA ($1C)         ; Read definition word three.
80:B9B5  16  16   INC $1C
80:B9B7  16  16   INC $1C
80:B9B9  16  16   STA $7EF00A,X     ; Second payload, second word at +14.
80:B9BD  16  16   LDA $00A5         ; Read the cursor through the current bank low-memory mirror.
80:B9C0  16  16   CLC
80:B9C1  16  16   ADC #$0010
80:B9C4  16  16   STA $00A5         ; Publish both records by advancing the byte count by $10. No capacity test appears in this producer.
```

### 80:B9C7

Join all rejection paths and the successful append.

```asm
; Source    M   X   Instruction       Interpretation
80:B9C7  16  16   PLP               ; Restore the caller status. The helmet caller resumes at M16 X8.
```

### 80:B9C8

Return from the producer.

```asm
; Source    M   X   Instruction       Interpretation
80:B9C8  16   8   PLD               ; Restore the saved direct page.
80:B9C9  16   8   PLB               ; Restore the previous data bank.
80:B9CA  16   8   RTS
```

### 80:B9CB

Compute tilemap destination and foreground scene address.

```asm
; Source    M   X   Instruction       Interpretation
80:B9CB  16  16   LDA $00
80:B9CD  16  16   AND #$0100        ; X bit 8 chooses the horizontal screen half.
80:B9D0  16  16   ASL A
80:B9D1  16  16   ASL A
80:B9D2  16  16   CLC
80:B9D3  16  16   ADC $1FA1
80:B9D6  16  16   STA $10           ; Start with $5000 plus $0400 when that bit is set.
80:B9D8  16  16   LDA $00
80:B9DA  16  16   AND #$00F0
80:B9DD  16  16   LSR A
80:B9DE  16  16   LSR A
80:B9DF  16  16   LSR A
80:B9E0  16  16   STA $0E           ; Each 16-pixel cell column advances the word address by two.
80:B9E2  16  16   LDA $02
80:B9E4  16  16   AND #$00F0
80:B9E7  16  16   ASL A             ; Two shifts of the masked Y byte contribute 64 words per cell row.
80:B9E8  16  16   ASL A
80:B9E9  16  16   CLC
80:B9EA  16  16   ADC $0E
80:B9EC  16  16   ADC $10
80:B9EE  16  16   STA $10           ; Save the first destination word at $10.
80:B9F0  16  16   LDA $00
80:B9F2  16  16   XBA
80:B9F3  16  16   AND #$001F
80:B9F6  16  16   STA $0E           ; Extract X bits 8 through 12 as the scene column.
80:B9F8  16  16   LDA $02
80:B9FA  16  16   AND #$1F00
80:B9FD  16  16   LSR A
80:B9FE  16  16   LSR A
80:B9FF  16  16   LSR A
80:BA00  16  16   CLC
80:BA01  16  16   ADC $0E           ; Add the scene column to the scene row times 32.
80:BA03  16  16   ADC $1FB0         ; Add layout base $E800.
80:BA06  16  16   STA $14           ; Save the resulting address $E800 through $EBFF for the subsequent bank $7E byte read.
80:BA08  16  16   RTS
```

### 80:BA69

Load foreground refresh parameters from live stage state.

```asm
; Source    M   X   Instruction       Interpretation
80:BA69  16  16   LDA #$5000
80:BA6C  16  16   STA $1FA1         ; The foreground destination starts at word $5000.
80:BA6F  16  16   LDA $1E4D
80:BA72  16  16   STA $1FA3         ; Copy the integer camera X word from $1E4D.
80:BA75  16  16   LDA $1E50
80:BA78  16  16   STA $1FA5         ; Copy the integer camera Y word from $1E50.
80:BA7B  16  16   LDA $1E6A
80:BA7E  16  16   STA $1FA7         ; Copy the companion word from $1E6A. This refresh branch does not test it.
80:BA81  16  16   LDA $1E6C
80:BA84  16  16   STA $1FA9         ; Copy the companion word from $1E6C.
80:BA87  16  16   LDA #$E800
80:BA8A  16  16   STA $1FB0         ; The scene layout starts at $E800 in bank $7E.
80:BA8D  16  16   LDA #$2000
80:BA90  16  16   STA $1FAB         ; Placed map words start at $2000 in bank $7E.
80:BA93  16  16   LDA $0B95
80:BA96  16  16   STA $1FAD         ; Copy the low two definition pointer bytes from $0B95.
80:BA99  16  16   LDA $0B96
80:BA9C  16  16   STA $1FAE         ; Overlapping word copy completes $1FAD through $1FAF from $0B95 through $0B97.
80:BA9F  16  16   RTS
```

## Sources

- `docs/parity/player-armor-source.json`
- `docs/parity/x1-breakables-source.json`
- `XSharp/Engine/Entities/PlayerArmorTerrain.cs`
- `XSharp/Engine/Players/X1ArmorTerrainControl.cs`
- `XSharp.Tests/ArmorTerrainTests.cs`
- `XSharp.Tests/Fixtures/Armor/x1-armor-terrain-capture.json`
- `XSharp.Tests/Fixtures/Armor/x1-armor-terrain.csv`

## Open questions

- The fixture changes inventory and placed maps in a prepared stage. It does not trace queue writes, camera clipping, address wrapping, mixed headroom materials or the frame on which a redraw becomes visible. The DMA consumer at $80BA09, collision lookup, debris creation and shake internals belong to separate routines.
- X1ArmorTerrainControl.HeadProbe and AdvancePause agree with the measured offsets and countdown. PlayerArmorTerrain.UpdateArmorHeadBonk invokes TryBreakMap through BreakArmorMap for each side and applies WORLD_OFFSET. ArmorTerrainTests also covers authored breaksTo overrides. The native routine increments the placed word unconditionally once the probe passes. These host files do not establish native redraw scheduling, queue capacity behavior or equivalence for custom successors.
- Low absolute addresses rely on a WRAM mirror, including the final queue cursor update while DBR still holds the stage definition bank. The code supplies no local scene-ID limit, queue fullness check or definition-bank rollover handling. Arithmetic is described for valid stage data.
