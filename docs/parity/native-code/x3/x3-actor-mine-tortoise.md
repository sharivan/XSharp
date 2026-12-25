# X3 — Mine Tortoise return width and failed effect requests

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The 15 native streams matched the packaged ID $1C enemies, 13 on stage 4 and eight on stage 11, all subtype zero. Bank $06 follows boot at $00:8038. This review corrects the earlier full-pool interpretation. At $07:CFC4 a failed vacancy scan branches to $CFE5, where PLP is followed by CLC. The success path reaches the same return. The set-carry sequence at $CFE8 is not selected. Consequently the upper probe submits its command and latches the splash attempt even if no effect exists. The next qualifying pass skips that probe. The wake path also spends its attempt before the scan and lacks a valid returned child pointer on failure. Separately, acquisition uses 16-bit operands but the later horizontal home check uses only low bytes. A separation of 256 pixels would pass that narrow test.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D, stride $40 | +$01 | 1 | Primary even byte offset. | `07:CB66`, `07:CB85`, `07:CD4B` |
| Enemy D, stride $40 | +$02 | 1 | Active substate or nonzero removal marker. | `07:CBBD`, `07:CD3A`, `07:CD47`, `07:D000` |
| Enemy D, stride $40 | +$05 | 2 | Integer X. Fraction at +$04. | `07:CB91`, `07:CCCC`, `07:CF2D` |
| Enemy D, stride $40 | +$08 | 2 | Integer Y. Fraction at +$07. | `07:CB95`, `07:CDB2`, `07:CDC1` |
| Enemy D, stride $40 | +$0A | 1 | Enemy ID $1C. | `00:DD20`, `02:E160` |
| Enemy D, stride $40 | +$0F | 1 | Script flags. Negative ends a stroke, zero holds motion. | `07:CC95`, `07:CCB1`, `07:CCFB` |
| Enemy D, stride $40 | +$11 | 1 | Bit 6 controls facing. | `07:CD08`, `07:CE84`, `07:CE91` |
| Enemy D, stride $40 | +$1A | 4 | Signed 8.8 speed words X then Y, positive Y upward. | `07:CE56`, `07:CE5C`, `07:CDD4`, `07:CE02` |
| Enemy D, stride $40 | +$1E | 2 | Signed drag bytes Y then X, subtracted from the speeds. | `07:CE68`, `07:CE8F`, `07:CD86`, `07:CD8A` |
| Enemy D, stride $40 | +$20 | 2 | Bank $06 collision pointer, $C0D9 then $C0E3. Records are ten bytes apart. | `07:CB9C`, `07:CD91` |
| Enemy D, stride $40 | +$27 | 1 | Initial health 9, then 16 after successful clearance. | `02:E187`, `07:CD32` |
| Enemy D, stride $40 | +$28 | 1 | Receiver $03 then $0E. | `02:E18C`, `07:CD3E` |
| Enemy D, stride $40 | +$35 | 1 | Drift countdown, return budget or release protection according to substate. | `07:CC08`, `07:CC28`, `07:CCC0`, `07:CD36`, `07:CE16` |
| Enemy D, stride $40 | +$36 | 4 | Saved integer home X and Y. Only X low is rechecked at a return boundary. | `07:CB93`, `07:CB97`, `07:CCCE` |
| Enemy D, stride $40 | +$3A | 1 | Post-turn substate. | `07:CC22`, `07:CC43`, `07:CD0A` |
| Enemy D, stride $40 | +$3B | 1 | Heading from 0 through 31 for the opposite wake vector. | `07:CE6F`, `07:CF7C` |
| Enemy D, stride $40 | +$3C | 1 | Wake attempt count reused as the splash latch. The word increment also spans +$3D. | `07:CE6C`, `07:CF5C`, `07:CD7A`, `07:CDAB`, `07:CF4A` |
| Enemy D, stride $40 | +$3D | 1 | Bob phase byte. Bits 5 and 6 select four signed table entries. | `07:CDDE`, `07:CDEF`, `07:CDFA` |
| Low WRAM | $0000 | 2 | Scratch subtype, replaced by the effect address only after a successful claim. | `07:CF28`, `07:CF60`, `07:CFB8`, `07:CFE2`, `07:CF6C` |
| Effect pool | $1818 | 32 | First of 40 records ending before $1D18. The allocator tests both leading bytes. ID at +$0A and subtype at +$0B. | `02:D85B`, `02:D85E`, `02:D869`, `07:CFCB`, `07:CFD1` |
| Low WRAM | $1F53 | 1 | Water enable bit 0 for both body probes. | `02:DF4E` |
| Low WRAM | $1F40 | 2 | Optional absolute water line for the effects. | `01:F683`, `01:F6C3` |
| Data bank $06 | $C0F5 | 12 | Three signed X/Y word pairs (10,13), (-16,9), (-3,13), before facing adjustment. | `07:CF9C`, `07:CFA9` |
| Data bank $06 | $E18E | 128 | 32 signed X/Y speed pairs at stride four. | `07:CE52`, `07:CE58`, `07:CF8B`, `07:CF91` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA67` | `93 FB` | `00` | `00:FB93` | `00:DD24` | ID $1C doubled into the program-bank word directory. |
| `00:FB94` | `66 CB 07` | encoded | `07:CB66` | `00:FB93` | Far actor entry. |
| `07:CB6B` | `77 CB` | `07` | `07:CB77` | `07:CB68` | Primary byte offset $00 selects initialization. |
| `07:CB6D` | `B7 CB` | `07` | `07:CBB7` | `07:CB68` | Primary byte offset $02 selects active dispatch. |
| `07:CB6F` | `00 D0` | `07` | `07:D000` | `07:CB68` | Primary byte offset $04 selects removal. |
| `07:CB71` | `A1 CB` | `07` | `07:CBA1` | `07:CB68` | Primary byte offset $06 selects alternate countdown. |
| `07:CB73` | `AD CB` | `07` | `07:CBAD` | `07:CB68` | Primary byte offset $08 selects resume. |
| `07:CB75` | `B3 CB` | `07` | `07:CBB3` | `07:CB68` | Primary byte offset $0A selects shared alternate handler. |
| `07:CBC2` | `D2 CB` | `07` | `07:CBD2` | `07:CBBF` | Active byte offset $00 selects decision. |
| `07:CBC4` | `60 CC` | `07` | `07:CC60` | `07:CBBF` | Active byte offset $02 selects drift. |
| `07:CBC6` | `8F CC` | `07` | `07:CC8F` | `07:CBBF` | Active byte offset $04 selects chase. |
| `07:CBC8` | `AB CC` | `07` | `07:CCAB` | `07:CBBF` | Active byte offset $06 selects return. |
| `07:CBCA` | `F5 CC` | `07` | `07:CCF5` | `07:CBBF` | Active byte offset $08 selects turn. |
| `07:CBCC` | `76 CD` | `07` | `07:CD76` | `07:CBBF` | Active byte offset $0A selects release. |
| `07:CBCE` | `99 CD` | `07` | `07:CD99` | `07:CBBF` | Active byte offset $0C selects rise. |
| `07:CBD0` | `EF CD` | `07` | `07:CDEF` | `07:CBBF` | Active byte offset $0E selects float. |
| `07:CBDF` | `C7 CE` | `07` | `07:CEC7` | `07:CBDE` | Word range test. |
| `07:CCD1` | `C7 CE` | `07` | `07:CEC7` | `07:CCD0` | Byte range test. |
| `07:CDBF` | `27 CF` | `07` | `07:CF27` | `07:CDBE` | Upper probe requests a splash. |
| `07:CF3F` | `BD CF` | `07` | `07:CFBD` | `07:CF3E` | Splash entry saves word mode. |
| `07:CF66` | `99 CF` | `07` | `07:CF99` | `07:CF65` | Wake entry saves byte mode. |
| `07:CC83` | `99 CF` | `07` | `07:CF99` | `07:CC82` | Drift offsets. |
| `07:D007` | `EB CF` | `07` | `07:CFEB` | `07:D006` | Removal effects. |
| `07:D00A` | `04 CF` | `07` | `07:CF04` | `07:D009` | Debris batch. |
| `07:CB78` | `5C E1 02` | encoded | `02:E15C` | `07:CB77` | Initialize the descriptor. |
| `07:CFC1` | `59 D8 02` | encoded | `02:D859` | `07:CFC0` | Scan the shared effect pool. |
| `07:CDB9` | `16 DF 02` | encoded | `02:DF16` | `07:CDB8` | Upper water probe. |
| `07:CDC8` | `16 DF 02` | encoded | `02:DF16` | `07:CDC7` | Lower water probe. |
| `07:D00E` | `17 D9 02` | encoded | `02:D917` | `07:D00D` | Retire and rearm. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD10

Enemy dispatch with D at a live slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; The regular loop at $00:DCC0 sets D from $0D18 in $40-byte steps below $10D8 and establishes byte indices at $DCC6.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save the previous integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save the previous integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 before the dispatch.
00:DD20   8   8   LDA $0A           ; Actor ID $1C becomes byte offset $38.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; The word at $00:FA67 selects a local long-call veneer.
```

### 00:FB93

ID $1C entry.

```asm
; Source    M   X   Instruction       Interpretation
00:FB93   8   8   JSL $07CB66       ; Enter the primary phase dispatcher without changing D.
00:FB97   8   8   RTS               ; Return to the slot loop.
```

### 07:CB66

Dispatch on the phase byte.

```asm
; Source    M   X   Instruction       Interpretation
07:CB66   8   8   LDX $01           ; Use the raw byte at +$01, with no extra doubling.
07:CB68   8   8   JMP ($CB6B,X)     ; Six consecutive program-bank words. No local index check.
```

### 07:CB77

Seed both the physical body and its home.

```asm
; Source    M   X   Instruction       Interpretation
07:CB77   8   8   JSL $02E15C       ; Common initializer selects the five-byte descriptor at $06:E315 for ID $1C and returns in byte modes.
07:CB7B   8   8   LDA $11
07:CB7D   8   8   STA $10           ; Save the initial flags for later restoration.
07:CB7F   8   8   LDA #$04
07:CB81   8   8   STA $12           ; Set the submission selector to 4.
07:CB83   8   8   LDA #$02
07:CB85   8   8   STA $01           ; Choose active phase $02.
07:CB87   8   8   STZ $02           ; Start in decision substate zero.
07:CB89   8   8   STZ $03
07:CB8B   8   8   LDA #$F0
07:CB8D   8   8   STA $1F           ; Initial signed horizontal drag byte = -16.
07:CB8F   8   8   REP #$20
07:CB91  16   8   LDA $05
07:CB93  16   8   STA $36           ; Remember only integer X.
07:CB95  16   8   LDA $08
07:CB97  16   8   STA $38           ; Remember only integer Y.
07:CB99  16   8   LDA #$C0D9
07:CB9C  16   8   STA $20           ; Select the initial terrain descriptor at $06:C0D9.
07:CB9E  16   8   SEP #$20
07:CBA0   8   8   RTL
```

### 02:E15C

Index the five-byte enemy records.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the two bytes starting at +$30.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert the masked actor ID to zero based.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Two shifts and one addition give five times (ID minus one).
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; ID $1C supplies byte offset $87.
02:E173  16  16   STZ $1A           ; Clear both velocity words and the two drag bytes.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20          ; Switch to byte field stores, keeping word X.
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Enter primary phase two.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Descriptor byte 2 is 2 here.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Descriptor byte 3 initializes HP to 9.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Descriptor byte 4 initializes receiver $03.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Store selector $31 from byte zero.
02:E193   8  16   LDA $E28F,X
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX               ; Use the zero-extended second byte $30 for two WRAM lookups.
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Store the first lookup result.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Store the second result as the current flags.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Both registers return to byte widths.
02:E1AB   8   8   RTL
```

### 07:CBA1

Alternate phase six.

```asm
; Source    M   X   Instruction       Interpretation
07:CBA1   8   8   LDA $33
07:CBA3   8   8   BMI $07:CBA9      ; Negative +$33 transfers immediately.
07:CBA5   8   8   DEC $30           ; Otherwise decrement +$30.
07:CBA7   8   8   BNE $07:CBB7      ; A surviving count continues active processing.
07:CBA9   8   8   JML $02DB3F       ; Transfer to the shared handler when negative or expired.
```

### 07:CBAD

Phase eight.

```asm
; Source    M   X   Instruction       Interpretation
07:CBAD   8   8   LDA #$02
07:CBAF   8   8   STA $01           ; Restore primary phase two.
07:CBB1   8   8   BRA $07:CBB7      ; Continue without clearing the substate.
```

### 07:CBB3

Phase ten.

```asm
; Source    M   X   Instruction       Interpretation
07:CBB3   8   8   JML $02DDF6       ; Tail-call the alternate shared routine.
```

### 07:CBB7

Select active substate.

```asm
; Source    M   X   Instruction       Interpretation
07:CBB7   8   8   LDA $10
07:CBB9   8   8   AND #$0E
07:CBBB   8   8   TSB $11           ; Reapply saved bits 1 to 3.
07:CBBD   8   8   LDX $02           ; Read the raw even byte offset.
07:CBBF   8   8   JMP ($CBC2,X)     ; Eight little-endian words in bank $07 select the active behavior.
```

### 07:CBD2

Wide acquisition windows.

```asm
; Source    M   X   Instruction       Interpretation
07:CBD2   8   8   REP #$30          ; Use both 16-bit widths, including inside $CEC7.
07:CBD4  16  16   LDA #$00C0
07:CBD7  16  16   STA $0000         ; Full width $00C0 yields inclusive distances -96 through +96.
07:CBDA  16  16   LDA $05
07:CBDC  16  16   LDX $36
07:CBDE  16  16   JSR $CEC7         ; Compare current X with home X.
07:CBE1  16  16   BCC $07:CC12      ; Return immediately takes priority when outside.
07:CBE3  16  16   LDA $08
07:CBE5  16  16   LDX $38
07:CBE7  16  16   JSR $CEC7         ; Repeat for home Y.
07:CBEA  16  16   BCC $07:CC12      ; A miss again selects home.
07:CBEC  16  16   LDA $05
07:CBEE  16  16   LDX $09DD
07:CBF1  16  16   JSR $CEC7         ; Compare against the player integer X.
07:CBF4  16  16   BCC $07:CC00      ; Out of range selects drift.
07:CBF6  16  16   LDA $08
07:CBF8  16  16   LDX $09E0
07:CBFB  16  16   JSR $CEC7         ; Compare player Y only after X passed.
07:CBFE  16  16   BCS $07:CC37      ; Both in range select chase.
07:CC00  16  16   SEP #$20
07:CC02   8  16   LDA #$02
07:CC04   8  16   STA $02           ; Store drift substate.
07:CC06   8  16   LDA #$5A
07:CC08   8  16   STA $35           ; Start at 90.
07:CC0A   8  16   LDA #$00
07:CC0C   8  16   JSL $04B967       ; Select the drift script.
07:CC10   8  16   BRA $07:CC60      ; Consume the first drift tick now.
```

### 07:CC12

Begin a return requiring a turn.

```asm
; Source    M   X   Instruction       Interpretation
07:CC12  16  16   JSR $CE27         ; Aim home.
07:CC15  16  16   JSR $CE73         ; Carry reports a facing mismatch.
07:CC18  16  16   SEP #$20
07:CC1A   8  16   BCC $07:CC26      ; No mismatch takes the direct return path.
07:CC1C   8  16   LDA #$08
07:CC1E   8  16   STA $35           ; Budget eight strokes.
07:CC20   8  16   LDA #$06
07:CC22   8  16   STA $3A           ; Save return substate six for after the turn.
07:CC24   8  16   BRA $07:CC53      ; Enter the shared turn.
```

### 07:CC26

Begin a direct return.

```asm
; Source    M   X   Instruction       Interpretation
07:CC26   8  16   LDA #$08
07:CC28   8  16   STA $35           ; Budget eight strokes.
07:CC2A   8  16   LDA #$06
07:CC2C   8  16   STA $02           ; Select return.
07:CC2E   8  16   LDA #$01
07:CC30   8  16   JSL $04B967       ; Select motion script one.
07:CC34   8  16   JMP $CCAF         ; Evaluate its first flags without advancing the script.
```

### 07:CC37

Choose chase direction.

```asm
; Source    M   X   Instruction       Interpretation
07:CC37  16  16   JSR $CE44         ; Aim at the player.
07:CC3A  16  16   JSR $CE73         ; Test the saved direction against the heading.
07:CC3D  16  16   SEP #$20
07:CC3F   8  16   BCC $07:CC47      ; No turn needed.
07:CC41   8  16   LDA #$04
07:CC43   8  16   STA $3A           ; Remember chase substate four.
07:CC45   8  16   BRA $07:CC53      ; Turn before moving.
```

### 07:CC47

Begin a direct chase.

```asm
; Source    M   X   Instruction       Interpretation
07:CC47   8  16   LDA #$04
07:CC49   8  16   STA $02           ; Select chase.
07:CC4B   8  16   LDA #$01
07:CC4D   8  16   JSL $04B967       ; Start motion script one.
07:CC51   8  16   BRA $07:CC93      ; Skip the script advance on this entry.
```

### 07:CC53

Begin a turn.

```asm
; Source    M   X   Instruction       Interpretation
07:CC53   8  16   LDA #$08
07:CC55   8  16   STA $02           ; Select turn.
07:CC57   8  16   LDA #$02
07:CC59   8  16   JSL $04B967       ; Load script two.
07:CC5D   8  16   JMP $CCF9         ; Evaluate the first turn flag immediately.
```

### 07:CC60

Sink and stagger three bubble attempts.

```asm
; Source    M   X   Instruction       Interpretation
07:CC60   8   8   SEP #$30          ; Reset both widths, also on direct entry from the decision.
07:CC62   8   8   JSR $CEB1         ; Add one eighth pixel to Y.
07:CC65   8   8   DEC $35
07:CC67   8   8   BEQ $07:CC88      ; After 90 decrements return to decision.
07:CC69   8   8   LDX #$00
07:CC6B   8   8   LDA $35
07:CC6D   8   8   CMP #$52
07:CC6F   8   8   BEQ $07:CC7B      ; 82 remaining selects row zero on tick 8.
07:CC71   8   8   INX
07:CC72   8   8   CMP #$3C
07:CC74   8   8   BEQ $07:CC7B      ; 60 remaining selects row one on tick 30.
07:CC76   8   8   INX
07:CC77   8   8   CMP #$1E
07:CC79   8   8   BNE $07:CC85      ; Only 30 remaining selects row two on tick 60.
07:CC7B   8   8   TXA
07:CC7C   8   8   ASL A
07:CC7D   8   8   ASL A
07:CC7E   8   8   TAX               ; Multiply row by four for a pair of signed words.
07:CC7F   8   8   STZ $0000         ; Clear the low subtype byte.
07:CC82   8   8   JSR $CF99         ; Attempt a bubble regardless of allocation outcome.
07:CC85   8   8   JMP $CD16         ; Join the swimmer tail.
```

### 07:CC88

Finish drift.

```asm
; Source    M   X   Instruction       Interpretation
07:CC88   8   8   LDA #$00
07:CC8A   8   8   STA $02           ; Reconsider the target on the next pass.
07:CC8C   8   8   JMP $CD16         ; Continue to submission.
```

### 07:CC8F

Chase stroke.

```asm
; Source    M   X   Instruction       Interpretation
07:CC8F   8   8   JSL $04B94A       ; Advance the script on continuing updates.
07:CC93   8   8   SEP #$30          ; Normalize byte widths on both entries.
07:CC95   8   8   LDA $0F
07:CC97   8   8   BMI $07:CCA4      ; Negative flags finish the stroke.
07:CC99   8   8   BEQ $07:CCA8      ; Zero flags skip movement.
07:CC9B   8   8   JSL $02D7C2       ; Apply drag and integrate.
07:CC9F   8   8   JSR $CF4E         ; Attempt a wake effect after motion.
07:CCA2   8   8   BRA $07:CCA8      ; Join the swimmer tail.
```

### 07:CCA4

Finish chase.

```asm
; Source    M   X   Instruction       Interpretation
07:CCA4   8   8   LDA #$00
07:CCA6   8   8   STA $02           ; Select decision.
07:CCA8   8   8   JMP $CD16         ; Join the swimmer tail.
```

### 07:CCAB

Return stroke.

```asm
; Source    M   X   Instruction       Interpretation
07:CCAB   8   8   JSL $04B94A       ; Advance the motion script.
07:CCAF   8   8   SEP #$30          ; Both widths become eight and stay eight through the next home test.
07:CCB1   8   8   LDA $0F
07:CCB3   8   8   BMI $07:CCC0      ; Terminal flag selects the return budget check.
07:CCB5   8   8   BEQ $07:CCF3      ; Zero skips movement.
07:CCB7   8   8   JSL $02D7C2       ; Integrate displacement.
07:CCBB   8   8   JSR $CF4E         ; Attempt the wake effect.
07:CCBE   8   8   BRA $07:CCF3      ; Skip terminal processing.
```

### 07:CCC0

Low-byte return test and optional turn.

```asm
; Source    M   X   Instruction       Interpretation
07:CCC0   8   8   DEC $35
07:CCC2   8   8   BEQ $07:CCEF      ; Stop once the stroke budget is exhausted.
07:CCC4   8   8   LDA #$20
07:CCC6   8   8   STA $0000         ; Set the full width to 32.
07:CCC9   8   8   STZ $0001         ; The high scratch byte is cleared, but the following loads and helper remain narrow.
07:CCCC   8   8   LDA $05           ; Only current integer X low is loaded.
07:CCCE   8   8   LDX $36           ; Only home X low enters X.
07:CCD0   8   8   JSR $CEC7         ; $CEC7 executes with M8/X8 here. Home minus current plus 16 wraps at 256.
07:CCD3   8   8   BCS $07:CCEF      ; Finish on unsigned result 0 through 32 inclusive, even across a multiple of 256. No Y comparison.
07:CCD5   8   8   JSR $CE27         ; Otherwise compute a fresh full-width heading home.
07:CCD8   8   8   JSR $CE73         ; Test whether that heading requires turning.
07:CCDB   8   8   SEP #$20
07:CCDD   8   8   BCC $07:CCF3      ; Carry clear goes directly to submission.
07:CCDF   8   8   LDA $02
07:CCE1   8   8   STA $3A           ; Save the current substate.
07:CCE3   8   8   LDA #$08
07:CCE5   8   8   STA $02           ; Enter turn.
07:CCE7   8   8   LDA #$02
07:CCE9   8   8   JSL $04B967       ; Select turn script two.
07:CCED   8   8   BRA $07:CCF3      ; Do not sink on this transition.
```

### 07:CCEF

Stop or continue a return stroke.

```asm
; Source    M   X   Instruction       Interpretation
07:CCEF   8   8   LDA #$00
07:CCF1   8   8   STA $02           ; Clear active substate.
07:CCF3   8   8   BRA $07:CD16      ; Join swimmer processing.
```

### 07:CCF5

Turn and sink.

```asm
; Source    M   X   Instruction       Interpretation
07:CCF5   8   8   JSL $04B94A       ; Advance the turn script.
07:CCF9   8   8   SEP #$30
07:CCFB   8   8   LDA $0F
07:CCFD   8   8   BMI $07:CD04      ; A terminal flag skips descent.
07:CCFF   8   8   JSR $CEB1         ; Otherwise descend by one eighth pixel.
07:CD02   8   8   BRA $07:CD16      ; Submit.
```

### 07:CD04

Finish the turn.

```asm
; Source    M   X   Instruction       Interpretation
07:CD04   8   8   LDA $11
07:CD06   8   8   EOR #$40
07:CD08   8   8   STA $11           ; Toggle direction bit 6.
07:CD0A   8   8   LDA $3A
07:CD0C   8   8   STA $02           ; Restore the requested stroke.
07:CD0E   8   8   LDA #$01
07:CD10   8   8   JSL $04B967       ; Select motion script one.
07:CD14   8   8   BRA $07:CD16      ; Fall through via a zero-distance branch.
```

### 07:CD16

Swimmer submission and lifetime.

```asm
; Source    M   X   Instruction       Interpretation
07:CD16   8   8   SEP #$20
07:CD18   8   8   JSL $02D636       ; Submit the current actor.
07:CD1C   8   8   JSL $02D58A       ; Test the wider retention rectangle independently.
07:CD20   8   8   BCS $07:CD47      ; Outside increments substate to mark a no-effects removal.
07:CD22   8   8   JSR $CEEA         ; Check both contacts in order.
07:CD25   8   8   BCC $07:CD46      ; No lethal result returns immediately.
07:CD27   8   8   JSR $CD4E         ; Lethal swimmer damage checks upper clearance.
07:CD2A   8   8   BCC $07:CD30      ; Both probes clear allows a mine in the same slot.
07:CD2C   8   8   STZ $02           ; A blocked probe selects the lethal effects path.
07:CD2E   8   8   BRA $07:CD49      ; Set removal phase four.
```

### 07:CD30

Prepare a mine in place.

```asm
; Source    M   X   Instruction       Interpretation
07:CD30   8   8   LDA #$10
07:CD32   8   8   STA $27           ; Replace current HP with 16.
07:CD34   8   8   LDA #$1E
07:CD36   8   8   STA $35           ; Initialize the protection count to 30.
07:CD38   8   8   LDA #$0A
07:CD3A   8   8   STA $02           ; Release is the next substate.
07:CD3C   8   8   LDA #$0E
07:CD3E   8   8   STA $28           ; Change receiver to $0E before the release update.
07:CD40   8   8   LDA #$03
07:CD42   8   8   JSL $04B967       ; Select script three. The collision descriptor changes on the following release pass.
07:CD46   8   8   RTL
```

### 07:CD47

Mark swimmer removal.

```asm
; Source    M   X   Instruction       Interpretation
07:CD47   8   8   INC $02           ; An offscreen swimmer increments an even substate to a nonzero value.
07:CD49   8   8   LDA #$04
07:CD4B   8   8   STA $01           ; Phase four tests that value before submitting effects.
07:CD4D   8   8   RTL
```

### 07:CD4E

Check the upper corners.

```asm
; Source    M   X   Instruction       Interpretation
07:CD4E   8   8   LDA $C0E0         ; Use +17 from the swimmer record in data bank $06.
07:CD51   8   8   STA $29           ; Apply positive horizontal offset.
07:CD53   8   8   LDA $C0E1
07:CD56   8   8   EOR #$FF
07:CD58   8   8   INC A
07:CD59   8   8   STA $2A           ; Negate the vertical extent for Y minus 17.
07:CD5B   8   8   JSL $04BE4F       ; Read the complete material byte.
07:CD5F   8   8   CMP #$33
07:CD61   8   8   BCS $07:CD74      ; Unsigned values at least $33 block release.
07:CD63   8   8   LDA $29
07:CD65   8   8   EOR #$FF
07:CD67   8   8   INC A
07:CD68   8   8   STA $29           ; Mirror X to -17 without changing Y.
07:CD6A   8   8   JSL $04BE4F       ; Read the opposite corner.
07:CD6E   8   8   CMP #$33
07:CD70   8   8   BCS $07:CD74      ; Apply the same unsigned threshold.
07:CD72   8   8   CLC               ; Both clear.
07:CD73   8   8   RTS
```

### 07:CD74

Blocked clearance.

```asm
; Source    M   X   Instruction       Interpretation
07:CD74   8   8   SEC               ; Set carry to select destructive removal.
07:CD75   8   8   RTS
```

### 07:CD76

Start the rising mine.

```asm
; Source    M   X   Instruction       Interpretation
07:CD76   8   8   INC $02
07:CD78   8   8   INC $02           ; Advance substate by two in total.
07:CD7A   8   8   STZ $3C           ; Reuse the wake counter as a zero splash latch.
07:CD7C   8   8   JSL $04D6E0       ; Request the shared explosion.
07:CD80   8   8   LDA #$23
07:CD82   8   8   JSL $018000       ; Make the additional command request.
07:CD86   8   8   STZ $1F           ; No horizontal drag.
07:CD88   8   8   LDA #$F0
07:CD8A   8   8   STA $1E           ; Signed vertical drag -16 increases positive upward speed.
07:CD8C   8   8   REP #$20
07:CD8E  16   8   LDA #$C0E3
07:CD91  16   8   STA $20           ; Select the second ten-byte collision record in bank $06.
07:CD93  16   8   STZ $1A           ; Zero horizontal speed.
07:CD95  16   8   STZ $1C           ; Zero vertical speed.
07:CD97  16   8   BRA $07:CE0C      ; Join the protected tail without moving this pass.
```

### 07:CD99

Rise, test collision and then check water.

```asm
; Source    M   X   Instruction       Interpretation
07:CD99   8   8   JSL $04B94A       ; Advance the mine script.
07:CD9D   8   8   JSL $02D7C2       ; Apply the acceleration and integrate before the stored-speed limit.
07:CDA1   8   8   JSL $04C0F7       ; Resolve contact using the mine record.
07:CDA5   8   8   LDA $2B
07:CDA7   8   8   BNE $07:CDE8      ; Any nonzero flag schedules destruction before either water probe.
07:CDA9   8   8   REP #$20
07:CDAB  16   8   LDA $3C
07:CDAD  16   8   AND #$00FF        ; Keep only the low latch byte.
07:CDB0  16   8   BNE $07:CDC1      ; An attempted splash skips later upper probes.
07:CDB2  16   8   LDA $08
07:CDB4  16   8   CLC
07:CDB5  16   8   ADC #$FFFC
07:CDB8  16   8   JSL $02DF16       ; Sample integer Y minus four.
07:CDBC  16   8   BCS $07:CDC1      ; Carry set means still submerged.
07:CDBE  16   8   JSR $CF27         ; Attempt one splash. A full effect pool also latches the attempt.
07:CDC1  16   8   LDA $08
07:CDC3  16   8   CLC
07:CDC4  16   8   ADC #$0004
07:CDC7  16   8   JSL $02DF16       ; Independently sample integer Y plus four.
07:CDCB  16   8   BCC $07:CDD8      ; Carry clear selects floating immediately.
07:CDCD  16   8   LDA #$0100
07:CDD0  16   8   CMP $1C
07:CDD2  16   8   BPL $07:CE0C      ; Keep stored upward speed if $0100 minus velocity has its sign clear.
07:CDD4  16   8   STA $1C           ; Otherwise cap the stored speed at one pixel per update.
07:CDD6  16   8   BRA $07:CE0C      ; Continue to the mine tail.
```

### 07:CDD8

Switch to floating.

```asm
; Source    M   X   Instruction       Interpretation
07:CDD8  16   8   SEP #$20
07:CDDA   8   8   INC $02
07:CDDC   8   8   INC $02           ; Advance the substate from $0C to $0E.
07:CDDE   8   8   STZ $3D           ; Clear phase +$3D independently of the splash latch.
07:CDE0   8   8   LDA #$04
07:CDE2   8   8   JSL $04B967       ; Choose script four.
07:CDE6   8   8   BRA $07:CE0C      ; Join submission.
```

### 07:CDE8

Terrain impact.

```asm
; Source    M   X   Instruction       Interpretation
07:CDE8   8   8   STZ $02           ; Zero substate requests effects.
07:CDEA   8   8   LDA #$04
07:CDEC   8   8   STA $01           ; Enter removal phase four.
07:CDEE   8   8   RTL
```

### 07:CDEF

Floating motion.

```asm
; Source    M   X   Instruction       Interpretation
07:CDEF   8   8   INC $3D           ; Increment the phase as a byte before sampling.
07:CDF1   8   8   REP #$30
07:CDF3  16  16   LDA $3D           ; The word load spans +$3D and +$3E.
07:CDF5  16  16   LSR A
07:CDF6  16  16   LSR A
07:CDF7  16  16   LSR A
07:CDF8  16  16   LSR A
07:CDF9  16  16   LSR A
07:CDFA  16  16   AND #$0003        ; Only bits 5 and 6 of +$3D survive the shifts and mask.
07:CDFD  16  16   ASL A
07:CDFE  16  16   TAX               ; Convert the quarter index to a word offset.
07:CDFF  16  16   LDA $C0ED,X       ; Four signed words at $06:C0ED give 0, -32, 0, +32 in upward-positive 8.8 units.
07:CE02  16  16   STA $1C           ; Store vertical speed.
07:CE04  16  16   JSL $02D812       ; Subtract the speed from Y with fractional carry.
07:CE08  16  16   JSL $04B94A       ; Advance the floating script.
```

### 07:CE0C

Submit and count down protection.

```asm
; Source    M   X   Instruction       Interpretation
07:CE0C  16   8   SEP #$20          ; Byte A for every path. The float path enters with word indices, which this tail does not address directly.
07:CE0E   8   8   JSL $02D636       ; Submit without a separate wide retirement test.
07:CE12   8   8   LDA $35
07:CE14   8   8   BEQ $07:CE1A      ; Only a count already zero admits contacts.
07:CE16   8   8   DEC $35           ; The release update consumes the first count.
07:CE18   8   8   BRA $07:CE1F      ; Skip contacts on the update that reaches zero.
```

### 07:CE1A

Accept mine contacts.

```asm
; Source    M   X   Instruction       Interpretation
07:CE1A   8   8   JSR $CEEA         ; Use the same contact order as the swimmer.
07:CE1D   8   8   BCS $07:CE20      ; Carry set destroys the mine without a second transformation.
07:CE1F   8   8   RTL
```

### 07:CE20

Lethal mine hit.

```asm
; Source    M   X   Instruction       Interpretation
07:CE20   8   8   STZ $02           ; Schedule effects.
07:CE22   8   8   LDA #$04
07:CE24   8   8   STA $01           ; Enter removal phase.
07:CE26   8   8   RTL
```

### 07:CE27

Aim home.

```asm
; Source    M   X   Instruction       Interpretation
07:CE27   8   8   PHP
07:CE28   8   8   REP #$30          ; Use word sizes internally for both the first decision and a narrow return check.
07:CE2A  16  16   LDA $05
07:CE2C  16  16   STA $0000         ; Supply the current integer X.
07:CE2F  16  16   LDA $08
07:CE31  16  16   STA $0002         ; Supply the current integer Y.
07:CE34  16  16   LDA $36
07:CE36  16  16   STA $0004         ; Target the original integer X.
07:CE39  16  16   LDA $38
07:CE3B  16  16   STA $0006         ; Target the original integer Y.
07:CE3E  16  16   JSL $04D323       ; Compute a heading from the supplied coordinates.
07:CE42  16  16   BRA $07:CE4B      ; Share velocity and wake setup.
```

### 07:CE44

Aim at the player and decode velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:CE44  16  16   PHP
07:CE45  16  16   REP #$30
07:CE47  16  16   JSL $04D308       ; Use the player-target heading routine.
07:CE4B  16  16   AND #$001F        ; Limit the heading to 0 through 31.
07:CE4E  16  16   TAY
07:CE4F  16  16   ASL A
07:CE50  16  16   ASL A
07:CE51  16  16   TAX               ; Multiply by four for signed X and Y velocity words.
07:CE52  16  16   LDA $06E18E,X
07:CE56  16  16   STA $1A           ; Set horizontal speed from long bank $06.
07:CE58  16  16   LDA $06E190,X
07:CE5C  16  16   STA $1C           ; Set vertical speed.
07:CE5E  16  16   SEP #$20
07:CE60   8  16   BMI $07:CE66      ; BMI still sees the sign of the vertical word load. SEP changed only M.
07:CE62   8  16   LDA #$0C
07:CE64   8  16   BRA $07:CE68      ; Positive or zero vertical speed selects drag +12.
```

### 07:CE66

Complete stroke setup.

```asm
; Source    M   X   Instruction       Interpretation
07:CE66   8  16   LDA #$F4          ; Negative vertical speed selects drag -12.
07:CE68   8  16   STA $1E           ; Store vertical drag.
07:CE6A   8  16   LDA #$02
07:CE6C   8  16   STA $3C           ; Allow two wake attempts.
07:CE6E   8  16   TYA
07:CE6F   8  16   STA $3B           ; Save the heading byte.
07:CE71   8  16   PLP               ; Restore the byte or word caller widths.
```

### 07:CE72

Return the heading.

```asm
; Source    M   X   Instruction       Interpretation
07:CE72   8   8   RTS               ; RTS is independent of restored width.
```

### 07:CE73

Compare heading and facing.

```asm
; Source    M   X   Instruction       Interpretation
07:CE73  16  16   PHP
07:CE74  16  16   SEP #$30          ; Byte arithmetic for either caller.
07:CE76   8   8   STZ $0000         ; Clear the turn request.
07:CE79   8   8   TAY
07:CE7A   8   8   AND #$1F
07:CE7C   8   8   CMP #$10
07:CE7E   8   8   BMI $07:CE8D      ; Headings below 16 take the positive horizontal branch.
07:CE80   8   8   LDA #$F4
07:CE82   8   8   STA $1F           ; Otherwise set drag -12.
07:CE84   8   8   BIT $11
07:CE86   8   8   BVC $07:CE98      ; Bit 6 clear already matches.
07:CE88   8   8   INC $0000         ; Request a turn for bit 6 set.
07:CE8B   8   8   BRA $07:CE98      ; Continue to near-vertical handling.
```

### 07:CE8D

Finish the horizontal drag test.

```asm
; Source    M   X   Instruction       Interpretation
07:CE8D   8   8   LDA #$0C
07:CE8F   8   8   STA $1F           ; Set drag +12.
07:CE91   8   8   BIT $11
07:CE93   8   8   BVS $07:CE98      ; Bit 6 set already matches.
07:CE95   8   8   INC $0000         ; Otherwise request a turn.
07:CE98   8   8   TYA
07:CE99   8   8   AND #$0F
07:CE9B   8   8   SEC
07:CE9C   8   8   SBC #$02
07:CE9E   8   8   BMI $07:CEA4      ; A low nibble of 0 or 1 clears drag.
07:CEA0   8   8   CMP #$0E
07:CEA2   8   8   BMI $07:CEA6      ; All remaining nibble values give 0 through 13 after subtracting two.
07:CEA4   8   8   STZ $1F           ; Suppress horizontal drag near vertical.
07:CEA6   8   8   LDA $0000
07:CEA9   8   8   BNE $07:CEAE      ; A mismatch returns carry set.
07:CEAB   8   8   PLP               ; Restore original status before setting the result.
```

### 07:CEAC

Matching direction.

```asm
; Source    M   X   Instruction       Interpretation
07:CEAC   8   8   CLC               ; Clear carry.
07:CEAD   8   8   RTS
```

### 07:CEAE

Restore status for mismatch.

```asm
; Source    M   X   Instruction       Interpretation
07:CEAE   8   8   PLP               ; Restore the original widths.
```

### 07:CEAF

Turn needed.

```asm
; Source    M   X   Instruction       Interpretation
07:CEAF   8   8   SEC               ; Set carry.
07:CEB0   8   8   RTS
```

### 07:CEB1

Sink during drift and turn.

```asm
; Source    M   X   Instruction       Interpretation
07:CEB1   8   8   PHP
07:CEB2   8   8   REP #$20
07:CEB4  16   8   LDA $07
07:CEB6  16   8   CLC
07:CEB7  16   8   ADC #$0020        ; Add 32 subpixels.
07:CEBA  16   8   STA $07           ; Store the fraction and low integer byte.
07:CEBC  16   8   LDA $09
07:CEBE  16   8   ADC #$0000        ; Propagate carry.
07:CEC1  16   8   SEP #$20
07:CEC3   8   8   STA $09           ; Store only the high integer byte.
07:CEC5   8   8   PLP
```

### 07:CEC6

Return after sinking.

```asm
; Source    M   X   Instruction       Interpretation
07:CEC6   8   8   RTS               ; The saved mode is restored before RTS.
```

### 07:CEC7

Width-dependent centered range test.

```asm
; Source    M   X   Instruction       Interpretation
07:CEC7  16  16   PHP               ; PHP saves status but never widens operands. Shown for $CBDE. At $CCD0 all loads, arithmetic and stores here instead use bytes.
07:CEC8  16  16   STA $0002         ; Save current coordinate at caller width.
07:CECB  16  16   LDA $0000
07:CECE  16  16   LSR A
07:CECF  16  16   STA $0004         ; Save half the requested span.
07:CED2  16  16   TXA
07:CED3  16  16   SEC
07:CED4  16  16   SBC $0002         ; Target minus current wraps at the caller width.
07:CED7  16  16   CLC
07:CED8  16  16   ADC $0004         ; Add half the span, again at caller width.
07:CEDB  16  16   BMI $07:CEE7      ; Exclude sign-set results.
07:CEDD  16  16   CMP $0000
07:CEE0  16  16   BEQ $07:CEE4      ; Include the upper endpoint.
07:CEE2  16  16   BCS $07:CEE7      ; Reject above the span.
07:CEE4  16  16   PLP               ; Restore status before setting the return carry.
```

### 07:CEE5

Inside range.

```asm
; Source    M   X   Instruction       Interpretation
07:CEE5  16  16   SEC               ; Carry set means within the window.
07:CEE6  16  16   RTS
```

### 07:CEE7

Restore outside range.

```asm
; Source    M   X   Instruction       Interpretation
07:CEE7  16  16   PLP               ; Restore caller status.
```

### 07:CEE8

Outside range.

```asm
; Source    M   X   Instruction       Interpretation
07:CEE8  16  16   CLC               ; Clear carry.
07:CEE9  16  16   RTS
```

### 07:CEEA

Shared contact interpretation.

```asm
; Source    M   X   Instruction       Interpretation
07:CEEA   8   8   SEP #$20
07:CEEC   8   8   JSL $04CB31       ; Test player contact before weapons.
07:CEF0   8   8   JSL $04CB74       ; Evaluate weapon contact. The callee establishes its own index width.
07:CEF4   8   8   BEQ $07:CF02      ; Zero result is nonlethal.
07:CEF6   8   8   BVS $07:CF02      ; Overflow set also bypasses the lethal branch.
07:CEF8   8   8   BMI $07:CF00      ; Only the remaining negative result sets carry.
07:CEFA   8   8   LDA #$0E
07:CEFC   8   8   TRB $11           ; Clear bits 1 to 3 on a positive ordinary result.
07:CEFE   8   8   BRA $07:CF02      ; Return nonlethal.
```

### 07:CF00

Lethal contact.

```asm
; Source    M   X   Instruction       Interpretation
07:CF00   8   8   SEC               ; Return carry set.
07:CF01   8   8   RTS
```

### 07:CF02

Other contact.

```asm
; Source    M   X   Instruction       Interpretation
07:CF02   8   8   CLC               ; Return carry clear.
07:CF03   8   8   RTS
```

### 07:CF04

Four consecutive debris attempts.

```asm
; Source    M   X   Instruction       Interpretation
07:CF04   8   8   PHP
07:CF05   8   8   SEP #$20
07:CF07   8   8   LDA $12
07:CF09   8   8   STA $0000         ; Copy the submission selector.
07:CF0C   8   8   LDA #$2B
07:CF0E   8   8   STA $0001         ; Prepare the effect ID byte.
07:CF11   8   8   LDA #$05
07:CF13   8   8   JSL $02D9C0       ; First selector five attempt.
07:CF17   8   8   JSL $02D9C0       ; Repeat without a local allocation check.
07:CF1B   8   8   LDA #$06
07:CF1D   8   8   JSL $02D9C0       ; First selector six attempt.
07:CF21   8   8   JSL $02D9C0       ; Repeat independently.
07:CF25   8   8   PLP
```

### 07:CF26

Return after debris.

```asm
; Source    M   X   Instruction       Interpretation
07:CF26   8   8   RTS               ; The saved mode is restored.
```

### 07:CF27

Splash request and unconditional latch after the shared clear-carry return.

```asm
; Source    M   X   Instruction       Interpretation
07:CF27  16   8   PHP
07:CF28  16   8   STZ $0000         ; The rising caller has M16, so this clears a full word for subtype zero.
07:CF2B  16   8   REP #$21
07:CF2D  16   8   LDA $05
07:CF2F  16   8   STA $0002         ; Use the current integer X.
07:CF32  16   8   LDA $08
07:CF34  16   8   CLC
07:CF35  16   8   ADC #$0008
07:CF38  16   8   AND #$FFF0        ; Round integer Y to a multiple of sixteen, ties upward numerically.
07:CF3B  16   8   STA $0004         ; Store the proposed splash Y.
07:CF3E  16   8   JSR $CFBD         ; Attempt effect $0C through the splash entry.
07:CF41  16   8   BCS $07:CF4C      ; Both observed exits of this allocation path clear carry, so neither takes the skip branch.
07:CF43  16   8   LDA #$0014
07:CF46  16   8   JSL $01802B       ; Submit the command even when the scan found no vacancy. The helper restores the saved M16 via PLP at $01:8046.
07:CF4A  16   8   INC $3C           ; Increment the word beginning at +$3C. The low latch becomes nonzero even when no effect was created.
07:CF4C  16   8   PLP               ; Restore word A for the lower water test.
```

### 07:CF4D

Return to the lower water probe.

```asm
; Source    M   X   Instruction       Interpretation
07:CF4D  16   8   RTS               ; No allocation result is propagated to the caller.
```

### 07:CF4E

Wake setup assumes a returned child address.

```asm
; Source    M   X   Instruction       Interpretation
07:CF4E   8   8   PHP
07:CF4F   8   8   SEP #$30
07:CF51   8   8   LDA $3C
07:CF53   8   8   BEQ $07:CF97      ; Skip with no remaining attempts.
07:CF55   8   8   LDA $09CC
07:CF58   8   8   AND #$01
07:CF5A   8   8   BNE $07:CF97      ; Only even clock values qualify.
07:CF5C   8   8   DEC $3C           ; Spend one attempt before scanning for a free record.
07:CF5E   8   8   LDA #$40
07:CF60   8   8   STA $0000         ; Set bit 6 for inherited motion.
07:CF63   8   8   LDX #$08          ; Use the third offset pair.
07:CF65   8   8   JSR $CF99         ; Build the position and enter the common allocation body.
07:CF68   8   8   BCS $07:CF97      ; The reviewed allocator clears carry on both exits. This branch does not protect the following writes after exhaustion.
07:CF6A   8   8   REP #$10
07:CF6C   8  16   LDY $0000         ; On success this is a child address. On failure it is still scratch, so no valid child association is established.
07:CF6F   8  16   LDA $1F
07:CF71   8  16   EOR #$FF
07:CF73   8  16   INC A
07:CF74   8  16   STA $001F,Y       ; The intended child receives negated parent horizontal drag.
07:CF77   8  16   LDA #$F0
07:CF79   8  16   STA $001E,Y       ; Vertical drag -16 accelerates upward.
07:CF7C   8  16   LDA $3B
07:CF7E   8  16   CLC
07:CF7F   8  16   ADC #$10
07:CF81   8  16   AND #$1F          ; Add a half turn and wrap the saved heading at 32.
07:CF83   8  16   ASL A
07:CF84   8  16   ASL A
07:CF85   8  16   REP #$20
07:CF87  16  16   AND #$00FF
07:CF8A  16  16   TAX               ; Use four bytes per vector.
07:CF8B  16  16   LDA $E18E,X
07:CF8E  16  16   STA $001A,Y       ; Write the opposite X velocity.
07:CF91  16  16   LDA $E190,X
07:CF94  16  16   STA $001C,Y       ; Write the opposite Y velocity.
07:CF97  16  16   PLP               ; Restore the calling mode.
```

### 07:CF98

Wake return.

```asm
; Source    M   X   Instruction       Interpretation
07:CF98   8   8   RTS               ; Resume the swimmer tail.
```

### 07:CF99

Bubble position and subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:CF99   8   8   PHP               ; Save byte caller mode before joining the splash allocator after its PHP.
07:CF9A   8   8   REP #$20
07:CF9C  16   8   LDA $C0F5,X       ; Read signed X at $06:C0F5 plus 0, 4 or 8.
07:CF9F  16   8   JSL $018CA4       ; Mirror X when word BIT at $01:8CA7 sees actor +$11 bit 6 set.
07:CFA3  16   8   CLC
07:CFA4  16   8   ADC $05
07:CFA6  16   8   STA $0002         ; Write the proposed integer X.
07:CFA9  16   8   LDA $C0F7,X       ; Read the adjacent signed Y word.
07:CFAC  16   8   CLC
07:CFAD  16   8   ADC $08
07:CFAF  16   8   STA $0004         ; Write the proposed integer Y.
07:CFB2  16   8   LDA #$0002
07:CFB5  16   8   ORA $0000         ; Combine bit 1 with the caller subtype.
07:CFB8  16   8   STA $0000         ; The low byte is $02 for drift or $42 for wake.
07:CFBB  16   8   BRA $07:CFBE      ; Bypass the extra PHP at $CFBD.
```

### 07:CFBD

Shared allocation, splash entry.

```asm
; Source    M   X   Instruction       Interpretation
07:CFBD  16   8   PHP               ; Save the incoming word A mode for a splash. Bubbles already saved status.
07:CFBE  16   8   SEP #$30          ; Begin the shared scan with byte widths.
07:CFC0   8   8   JSL $02D859       ; The scanner returns M8/X16, Z set on vacancy or clear on exhaustion.
```

### 07:CFC4

Allocate only on Z set, then restore mode on both paths.

```asm
; Source    M   X   Instruction       Interpretation
07:CFC4   8  16   BNE $07:CFE5      ; The encoded displacement is +$1F from $CFC6, reaching $CFE5 on exhaustion. The set-carry sequence at $CFE8 is not this branch target.
07:CFC6   8  16   INC $0000,X       ; Claim the vacant effect slot.
07:CFC9   8  16   LDA #$0C
07:CFCB   8  16   STA $000A,X       ; Assign effect $0C.
07:CFCE   8  16   LDA $0000
07:CFD1   8  16   STA $000B,X       ; Store the low subtype byte.
07:CFD4   8  16   REP #$20
07:CFD6  16  16   LDA $0002
07:CFD9  16  16   STA $0005,X       ; Copy only integer X, preserving the fraction.
07:CFDC  16  16   LDA $0004
07:CFDF  16  16   STA $0008,X       ; Copy only integer Y.
07:CFE2  16  16   STX $0000         ; Return the slot address in scratch on success only.
07:CFE5  16  16   PLP               ; PLP also receives the failure branch, which skipped every initialization store.
```

### 07:CFE6

Shared allocation return.

```asm
; Source    M   X   Instruction       Interpretation
07:CFE6  16   8   CLC               ; Clear carry unconditionally after PLP. Shown for the splash caller. Bubble calls restore M8 instead.
07:CFE7  16   8   RTS
```

### 02:D859

Actual effect vacancy result.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Scan with 16-bit A and indices.
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X       ; Both status bytes must be zero.
02:D861  16  16   BEQ $02:D8C1      ; A vacancy transfers to SEP #$22.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by one $20-byte slot.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclusive end $1D18 gives 40 records.
02:D86C  16  16   BCC $02:D85E      ; Continue below the end.
02:D86E  16  16   SEP #$20          ; Restore byte A but keep word X.
02:D870   8  16   LDA #$01          ; Exhaustion loads 1, clearing Z. The caller tests Z before restoring status.
02:D872   8  16   RTL
```

### 02:D8C1

Vacant effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together. X still holds the word-sized candidate address.
02:D8C3   8  16   RTL
```

### 07:CFEB

Lethal effects update.

```asm
; Source    M   X   Instruction       Interpretation
07:CFEB   8   8   SEP #$30
07:CFED   8   8   INC $02           ; Increment the removal substate again.
07:CFEF   8   8   LDA #$02
07:CFF1   8   8   JSL $04D5E5       ; Use the shared drop helper with selection two.
07:CFF5   8   8   JSL $04D6E0       ; Request the explosion before debris.
07:CFF9   8   8   LDA #$23
07:CFFB   8   8   JSL $018000       ; Submit an additional command request.
07:CFFF   8   8   RTS
```

### 07:D000

Removal phase.

```asm
; Source    M   X   Instruction       Interpretation
07:D000   8   8   LDA $02
07:D002   8   8   BNE $07:D00D      ; A nonzero substate bypasses all drop and debris work.
07:D004   8   8   INC $02           ; Prevent another pass from repeating the sequence.
07:D006   8   8   JSR $CFEB         ; Process drop and explosion.
07:D009   8   8   JSR $CF04         ; Make four debris attempts and retain the slot this pass.
07:D00C   8   8   RTL
```

### 07:D00D

Release the actor.

```asm
; Source    M   X   Instruction       Interpretation
07:D00D   8   8   JML $02D917       ; Tail-call rearm and retirement after offscreen removal or the effects pass.
```

### 02:DF16

Water test for the rising body.

```asm
; Source    M   X   Instruction       Interpretation
02:DF16  16   8   PHP
02:DF17  16   8   REP #$20
02:DF19  16   8   STA $0002         ; Save the word probe Y.
02:DF1C  16   8   LDA $1FAE
02:DF1F  16   8   AND #$00FF        ; Isolate stage ID.
02:DF22  16   8   CMP #$0004
02:DF25  16   8   BNE $02:DF2F      ; Only stage four uses this first line.
02:DF27  16   8   LDA #$03C0
02:DF2A  16   8   STA $0000         ; Use Y=960.
02:DF2D  16   8   BRA $02:DF4E      ; Check the water enable bit.
```

### 02:DF2F

Second stage with this water test.

```asm
; Source    M   X   Instruction       Interpretation
02:DF2F  16   8   CMP #$000B
02:DF32  16   8   BNE $02:DF4C      ; Other stage IDs return clear.
02:DF34  16   8   LDA $1E5D         ; Use camera X, independent of the actor X.
02:DF37  16   8   CMP #$1000
02:DF3A  16   8   BCS $02:DF44      ; Unsigned camera X at least 4096 selects the second surface.
02:DF3C  16   8   LDA #$0830
02:DF3F  16   8   STA $0000         ; Otherwise use Y=2096.
02:DF42  16   8   BRA $02:DF4E      ; Continue to the enable check.
```

### 02:DF44

Later stage 11 surface.

```asm
; Source    M   X   Instruction       Interpretation
02:DF44  16   8   LDA #$0200
02:DF47  16   8   STA $0000         ; Use Y=512.
02:DF4A  16   8   BRA $02:DF4E      ; Check the water enable bit.
```

### 02:DF4C

No stage match.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4C  16   8   BRA $02:DF61      ; Return dry without checking a map material.
```

### 02:DF4E

Require both the stage line and the enable bit.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4E  16   8   LDA $1F53
02:DF51  16   8   BIT #$0001        ; Test bit zero of the word at $1F53.
02:DF54  16   8   BEQ $02:DF61      ; Disabled water returns clear even below the nominal line.
02:DF56  16   8   LDA $0002
02:DF59  16   8   CMP $0000         ; Compare the probe Y against the chosen threshold.
02:DF5C  16   8   BMI $02:DF61      ; A negative 16-bit difference returns dry. Equality remains submerged in ordinary stage coordinates.
02:DF5E  16   8   PLP
```

### 02:DF5F

Submerged.

```asm
; Source    M   X   Instruction       Interpretation
02:DF5F  16   8   SEC               ; Return set carry after restoring status.
02:DF60  16   8   RTL
```

### 02:DF61

Dry status.

```asm
; Source    M   X   Instruction       Interpretation
02:DF61  16   8   PLP               ; Restore caller flags first.
```

### 02:DF62

Dry.

```asm
; Source    M   X   Instruction       Interpretation
02:DF62  16   8   CLC               ; Return clear carry.
02:DF63  16   8   RTL
```

### 01:F677

Effect-side water override for an allocated splash.

```asm
; Source    M   X   Instruction       Interpretation
01:F677   8   8   JSL $04B94A       ; Advance the effect script.
01:F67B   8   8   LDA $0B
01:F67D   8   8   BIT #$02
01:F67F   8   8   BNE $01:F696      ; Subtype bit 1 routes bubbles to motion.
01:F681   8   8   REP #$20
01:F683  16   8   LDA $1F40
01:F686  16   8   BEQ $01:F68A      ; A zero override preserves the original rounded Y.
01:F688  16   8   STA $08           ; A nonzero word at $1F40 replaces the integer Y independently of the rising body test.
01:F68A  16   8   SEP #$20
01:F68C   8   8   LDA $0F
01:F68E   8   8   BPL $01:F6D4      ; Nonterminal script flags continue to submission.
01:F690   8   8   STZ $19           ; Clear the local byte on terminal flags.
01:F692   8   8   JML $02D928       ; Release the effect.
```

### 01:F696

Bubble motion and dry-material exception.

```asm
; Source    M   X   Instruction       Interpretation
01:F696   8   8   JSL $02D7C2       ; Integrate motion.
01:F69A   8   8   LDA #$02
01:F69C   8   8   CMP $1D
01:F69E   8   8   BEQ $01:F6A6      ; An integer speed of two stops acceleration while preserving the fraction.
01:F6A0   8   8   BPL $01:F6A8      ; Use the sign of two minus the high speed byte.
01:F6A2   8   8   STA $1D           ; Clamp excessive upward speed.
01:F6A4   8   8   STZ $1C           ; Discard its fraction.
01:F6A6   8   8   STZ $1E           ; Stop vertical acceleration.
01:F6A8   8   8   LDA $1A
01:F6AA   8   8   AND #$F0
01:F6AC   8   8   ORA $1B
01:F6AE   8   8   BNE $01:F6B6      ; Only the range zero through fifteen clears horizontal motion.
01:F6B0   8   8   STZ $1A           ; Clear the two speed bytes and drag.
01:F6B2   8   8   STZ $1B
01:F6B4   8   8   STZ $1F
01:F6B6   8   8   JSR $F6DD         ; Read the material three pixels above the actor.
01:F6B9   8   8   CMP #$0D
01:F6BB   8   8   BEQ $01:F6D4      ; Material $0D permits submission.
01:F6BD   8   8   CMP #$0E
01:F6BF   8   8   BEQ $01:F6D4      ; Material $0E also permits submission.
01:F6C1   8   8   REP #$20
01:F6C3  16   8   LDA $1F40
01:F6C6  16   8   BEQ $01:F6CA      ; A zero override leaves Z set through SEP.
01:F6C8  16   8   CMP $08           ; Compare nonzero override against integer effect Y.
01:F6CA  16   8   SEP #$20
01:F6CC   8   8   BEQ $01:F6D0      ; Zero override or equality retires.
01:F6CE   8   8   BCC $01:F6D4      ; On other materials an unsigned Y strictly greater than the nonzero override still reaches submission.
01:F6D0   8   8   JML $02D928       ; Release the effect.
```

### 01:F6D4

Effect submission.

```asm
; Source    M   X   Instruction       Interpretation
01:F6D4   8   8   JSL $02D636       ; Submit the effect.
01:F6D8   8   8   LDA $0E
01:F6DA   8   8   BEQ $01:F6D0      ; Retire if the submission byte is zero.
01:F6DC   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-MineTortoise.md`
- `XSharp.Enemies.X3/Enemies/Functional/MineTortoise.cs`
- `XSharp/Engine/X3Water.cs`
- `XSharp.Tests/X3WaterEffectTests.cs`
- `XSharp.Tests/X3MineTortoiseReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/11.xlevel`

## Open questions

- CheckWaterLine and X3MineTortoiseSplashWaitsForAFreeSlotThenRequestsOneCueBeforeFloat require a successful allocation before latching. The native carry flow differs. A live full-pool trace and any wider consequences of failed wake setup remain open.
- Swim uses a 16-bit Within test. The byte alias requires a large separation whose reachability in an ordinary stroke is unproven.
- The controller passes the game identity to Surface instead of the native water bit. CanSubmitBubble lacks the nonzero $1F40 exception. Actual water flag changes and alternate phase ownership, impact feedback and end-to-end timing remain unverified. Static analysis only.
