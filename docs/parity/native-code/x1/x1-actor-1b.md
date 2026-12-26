# X1 — Road Attacker delivery clamp and its two parent links

The X1 USA type-3 table has no static $1B placements among 1,147 records. Stage $00 type-2 $0E at index 87, parameter $00, (6848,384), creates carrier $1A after two thresholds. Its delivered $11 chassis has bit 7 set and creates shell $12 before clamp $1B. Stage $00 road cars at indices 81, 82 and 84 have parameter zero and skip the clamp. The allocation instruction is $81:D6AA. The $D6A5 location cited in RoadAttacker.cs lies inside the preceding indexed store. Once active, the clamp tracks the carrier independently of the chassis. Both 170-row numeric traces in clamp.csv match the live state, step, extension and integer position equations, followed by retirement on relative tick 169. XSharp encodes those observed transition ticks directly. The ROM uses sequence flags between two 48-update legs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Clamp | +$00 | 1 | Activity byte set by the chassis, cleared on removal. | `81:D6C1`, `80:D508`, `82:839A` |
| Clamp | +$01 | 1 | State offset $00/$02/$04/$06 in a program-bank word table. | `82:A0DE`, `82:827F`, `82:A129`, `82:A145` |
| Clamp | +$02 | 1 | Step 1 indicates full extension in state $02 and active retraction in state $06. | `82:A10C`, `82:A116`, `82:A12B`, `82:A14E`, `82:A15A`, `82:839C` |
| Clamp | +$05 | 2 | Integer X initially copied from chassis, then overwritten from carrier. | `81:D6CD`, `82:A176`, `82:A179`, `82:80B7` |
| Clamp | +$08 | 2 | Integer Y initially copied from chassis. Live value equals carrier Y minus 33 plus extension. | `81:D6D2`, `82:A17B`, `82:A17F`, `82:A183`, `82:A185` |
| Clamp | +$0A | 1 | ID $1B in the $F8F3 directory. | `81:D6C6`, `80:D556`, `82:8285` |
| Clamp | +$0C | 2 | Carrier slot address passed through chassis +$0C, read as an absolute low-RAM index. | `88:953A`, `81:D6D9`, `81:D6DB`, `82:A174` |
| Clamp | +$0E | 1 | Range status $81 inside and zero outside. | `80:D554`, `82:80D6`, `82:80DD` |
| Clamp | +$0F | 1 | Bit 7 gates all three sequence transitions. | `84:8F44`, `82:A123`, `82:A139`, `82:A156` |
| Clamp | +$12 | 1 | Queue byte offset $06 indexes the fourth word at $82:80EA. | `82:A0F1`, `82:80E1`, `82:80E7` |
| Clamp | +$13 | 1 | Remaining sequence delay, decremented only during the three waits. | `84:8EEE`, `84:8F3E` |
| Clamp | +$14 | 2 | Sequence cursor. The step routine uses data bank $AF. | `84:8EF8`, `84:8F20`, `84:8F38` |
| Clamp | +$16 | 1 | Group number used as a three-byte table index after multiplication by three. | `82:828D`, `84:8F0E`, `84:8F1C` |
| Clamp | +$20 | 2 | Chassis address written once by the parent. The clamp body uses +$0C instead. | `81:D6D5`, `81:D6D6`, `82:A174` |
| Clamp | +$33 | 2 | Cleared at setup. No later read in this body. | `82:A0FF` |
| Clamp | +$35 | 2 | Word extension starts at zero. Only its low byte changes over the range 0 to 48. | `82:A101`, `82:A110`, `82:A160`, `82:A183` |
| Clamp | +$37 | 1 | Countdown for either 48-unit leg. Both expire on the decrement to zero. | `82:A0FB`, `82:A112`, `82:A15E`, `82:A162` |
| Chassis | +$0B | 1 | Parameter bit 7 selects delivery and makes clamp allocation mandatory. | `88:9534`, `81:D5D3`, `81:D627`, `81:D6A6` |
| Chassis | +$33 | 2 | Shell record address for rollback. | `81:D68C`, `81:D6B0`, `81:D6B4` |
| Carrier | +$02 | 1 | Motion substate. Drop attempt $08 returns to $06 even when allocation fails. | `88:9452`, `88:9555` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F929` | `4E FA` | `80` | `80:FA4E` | `80:D55A` | Enemy table $F8F3 + 2 times $1B in program bank $80. |
| `82:A0E3` | `EB A0` | `82` | `82:A0EB` | `82:A0E0` | Bank $82 state $00 setup. |
| `82:A0E5` | `0C A1` | `82` | `82:A10C` | `82:A0E0` | State $02 extension and first wait. |
| `82:A0E7` | `35 A1` | `82` | `82:A135` | `82:A0E0` | State $04 second wait. |
| `82:A0E9` | `4E A1` | `82` | `82:A14E` | `82:A0E0` | State $06 final wait and retraction. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | Type-2 trigger $0E, two bytes per ID. |
| `80:F927` | `49 FA` | `80` | `80:FA49` | `80:D55A` | Enemy $1A carrier. |
| `88:93AB` | `39 94` | `88` | `88:9439` | `88:93A6` | Carrier active state $02 in bank $88. |
| `88:94A1` | `11 95` | `88` | `88:9511` | `88:9454` | Carrier substate $08 in bank $88. |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Enemy $11 chassis. |
| `81:D5C1` | `D1 D5` | `81` | `81:D5D1` | `81:D547` | Chassis state $00 in bank $81. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Queue offset $06 in bank $82. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Call the per-slot dispatcher. |
| `80:FA4F` | `DE A0 82` | encoded | `82:A0DE` | `80:FA4E` | Long call sets PBR to $82. |
| `82:A0EC` | `7D 82 82` | encoded | `82:827D` | `82:A0EB` | Common enemy setup enters state $02. |
| `82:A0F6` | `07 8F 84` | encoded | `84:8F07` | `82:A0F5` | Start sequence 0. |
| `82:A106` | `71 A1` | `82` | `82:A171` | `82:A105` | Anchor once with zero extension. |
| `82:A109` | `B4 80 82` | encoded | `82:80B4` | `82:A108` | Finish via the common visibility test. |
| `82:A119` | `71 A1` | `82` | `82:A171` | `82:A118` | Recompute integer position. |
| `82:A11C` | `B4 80 82` | encoded | `82:80B4` | `82:A11B` | Run the common tail. |
| `82:A120` | `EA 8E 84` | encoded | `84:8EEA` | `82:A11F` | Advance the sequence countdown. |
| `82:A130` | `07 8F 84` | encoded | `84:8F07` | `82:A12F` | Start sequence 1. |
| `82:A136` | `EA 8E 84` | encoded | `84:8EEA` | `82:A135` | Advance the current sequence. |
| `82:A140` | `07 8F 84` | encoded | `84:8F07` | `82:A13F` | Start sequence 2. |
| `82:A148` | `71 A1` | `82` | `82:A171` | `82:A147` | Follow the carrier in either case. |
| `82:A14B` | `B4 80 82` | encoded | `82:80B4` | `82:A14A` | Exit through visibility handling. |
| `82:A153` | `EA 8E 84` | encoded | `84:8EEA` | `82:A152` | Advance sequence 2. |
| `82:A167` | `98 83 82` | encoded | `82:8398` | `82:A166` | Clear the slot at zero. There is no final zero-extension anchor. |
| `82:A16B` | `71 A1` | `82` | `82:A171` | `82:A16A` | Update integer position. |
| `82:A16E` | `B4 80 82` | encoded | `82:80B4` | `82:A16D` | Run the common tail. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Invoke the camera gate. |
| `82:FB5C` | `21 83 82` | encoded | `82:8321` | `82:FB5B` | Request an enemy record. |
| `82:FB6A` | `98 83 82` | encoded | `82:8398` | `82:FB69` | Clear the trigger. |
| `80:FA4A` | `A4 93 88` | encoded | `88:93A4` | `80:FA49` | Dispatch ID $1A into bank $88. |
| `88:944F` | `A2 88 80` | encoded | `80:88A2` | `88:944E` | Send a command only on the gated path. |
| `88:9516` | `D0 A1 84` | encoded | `84:A1D0` | `88:9515` | Return two bytes per match, excluding self. |
| `88:9522` | `4D 95` | `88` | `88:954D` | `88:9521` | At exactly two, go to the timer reset. |
| `88:9525` | `21 83 82` | encoded | `82:8321` | `88:9524` | Returns X16 and M8. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Dispatch ID $11 into bank $81. |
| `81:D5F2` | `D0 A1 84` | encoded | `84:A1D0` | `81:D5F1` | Count matching records excluding self. |
| `81:D618` | `87 83 82` | encoded | `82:8387` | `81:D617` | Ordinary placement rejection. |
| `81:D61D` | `98 83 82` | encoded | `82:8398` | `81:D61C` | Release the chassis record. |
| `81:D624` | `7D 82 82` | encoded | `82:827D` | `81:D623` | Common initialization. |
| `81:D642` | `07 8F 84` | encoded | `84:8F07` | `81:D641` | Prepare the chassis and request its shell first. |
| `81:D652` | `21 83 82` | encoded | `82:8321` | `81:D651` | Allocate the shell before considering the clamp. |
| `81:D65C` | `87 83 82` | encoded | `82:8387` | `81:D65B` | Handle an ordinary placement. |
| `81:D661` | `98 83 82` | encoded | `82:8398` | `81:D660` | Release chassis immediately. |
| `81:D682` | `98 83 82` | encoded | `82:8398` | `81:D681` | Release the old chassis so the earlier slot retries on a later pass. |
| `81:D6AB` | `21 83 82` | encoded | `82:8321` | `81:D6AA` | This is the actual clamp allocation call. |
| `81:D6BB` | `98 83 82` | encoded | `82:8398` | `81:D6BA` | Release the chassis at D. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Select each of fifteen 64-byte enemy records as direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; D is this enemy record.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; Call the per-slot dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance one $40-byte record.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save the previous integer position before enemy dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Copy +$05 into +$22.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Copy +$08 into +$24.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear status bit 7.
80:D556   8   8   LDA $0A           ; Fetch the type-3 ID.
80:D558   8   8   ASL A             ; Double to a word offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program bank $80 supplies the target bank. ID $1B selects $F929.
```

### 80:FA4E

Cross from bank $80 to the clamp routine.

```asm
; Source    M   X   Instruction       Interpretation
80:FA4E   8   8   JSL $82A0DE       ; Long call sets PBR to $82.
80:FA52   8   8   RTS               ; Return to the slot loop.
```

### 82:A0DE

Select one of four clamp states.

```asm
; Source    M   X   Instruction       Interpretation
82:A0DE   8   8   LDX $01           ; State is already an even byte offset.
82:A0E0   8   8   JMP ($A0E3,X)     ; Read a word from $82:A0E3 + X using the program bank.
```

### 82:A0EB

Set up a fresh clamp at the carrier offset.

```asm
; Source    M   X   Instruction       Interpretation
82:A0EB   8   8   JSL $82827D       ; Common enemy setup enters state $02.
82:A0EF   8   8   LDA #$06
82:A0F1   8   8   STA $12           ; Select queue offset $06.
82:A0F3   8   8   LDA #$00
82:A0F5   8   8   JSL $848F07       ; Start sequence 0.
82:A0F9   8   8   LDA #$30
82:A0FB   8   8   STA $37           ; Load the 48-update outward counter.
82:A0FD   8   8   REP #$20
82:A0FF  16   8   STZ $33           ; Clear both bytes at +$33.
82:A101  16   8   STZ $35           ; Clear extension including the high byte.
82:A103  16   8   SEP #$20
82:A105   8   8   JSR $A171         ; Anchor once with zero extension.
82:A108   8   8   JML $8280B4       ; Finish via the common visibility test.
```

### 82:A10C

State $02 first extends by one unit per update.

```asm
; Source    M   X   Instruction       Interpretation
82:A10C   8   8   LDA $02
82:A10E   8   8   BNE $82:A11F      ; A nonzero step goes directly to the sequence wait.
82:A110   8   8   INC $35           ; Increment only the low byte of extension.
82:A112   8   8   DEC $37           ; Count this update.
82:A114   8   8   BNE $82:A118      ; Keep following the carrier.
82:A116   8   8   INC $02           ; Latch step 1 on extension 48. The wait starts on the next visit.
82:A118   8   8   JSR $A171         ; Recompute integer position.
82:A11B   8   8   JML $8280B4       ; Run the common tail.
```

### 82:A11F

Hold at full extension until the first completion flag.

```asm
; Source    M   X   Instruction       Interpretation
82:A11F   8   8   JSL $848EEA       ; Advance the sequence countdown.
82:A123   8   8   LDA $0F
82:A125   8   8   BPL $82:A118      ; A clear sign bit rejoins the anchor call.
82:A127   8   8   LDA #$04
82:A129   8   8   STA $01           ; Set state $04.
82:A12B   8   8   STZ $02           ; Clear the step for the subsequent state $06 wait.
82:A12D   8   8   LDA #$01
82:A12F   8   8   JSL $848F07       ; Start sequence 1.
82:A133   8   8   BRA $82:A118      ; Rejoin the same anchor on the transition update.
```

### 82:A135

State $04 waits for the second completion flag.

```asm
; Source    M   X   Instruction       Interpretation
82:A135   8   8   JSL $848EEA       ; Advance the current sequence.
82:A139   8   8   LDA $0F
82:A13B   8   8   BPL $82:A147      ; While +$0F is nonnegative, skip the transition.
82:A13D   8   8   LDA #$02
82:A13F   8   8   JSL $848F07       ; Start sequence 2.
82:A143   8   8   LDA #$06
82:A145   8   8   STA $01           ; Set state $06 without shortening extension yet.
82:A147   8   8   JSR $A171         ; Follow the carrier in either case.
82:A14A   8   8   JML $8280B4       ; Exit through visibility handling.
```

### 82:A14E

State $06 waits for the last flag and retracts immediately on completion.

```asm
; Source    M   X   Instruction       Interpretation
82:A14E   8   8   LDA $02
82:A150   8   8   BNE $82:A160      ; A set step bypasses sequence processing for the rest of retraction.
82:A152   8   8   JSL $848EEA       ; Advance sequence 2.
82:A156   8   8   LDA $0F
82:A158   8   8   BPL $82:A16A      ; Stay fully extended while bit 7 is clear.
82:A15A   8   8   INC $02           ; Latch step 1.
82:A15C   8   8   LDA #$30
82:A15E   8   8   STA $37           ; Reload 48 updates.
82:A160   8   8   DEC $35           ; Fall through to the first decrement on this very update.
82:A162   8   8   DEC $37           ; Count one retraction unit.
82:A164   8   8   BNE $82:A16A      ; Only surviving ticks update position.
82:A166   8   8   JML $828398       ; Clear the slot at zero. There is no final zero-extension anchor.
```

### 82:A16A

Finish a live state $06 update.

```asm
; Source    M   X   Instruction       Interpretation
82:A16A   8   8   JSR $A171         ; Update integer position.
82:A16D   8   8   JML $8280B4       ; Run the common tail.
```

### 82:A171

Resolve the carrier link using 16-bit registers.

```asm
; Source    M   X   Instruction       Interpretation
82:A171   8   8   PHP               ; Preserve caller widths.
82:A172   8   8   REP #$30          ; Widen A and both indexes.
82:A174  16  16   LDX $0C           ; Load the carrier slot address from +$0C.
82:A176  16  16   LDA $0005,X       ; Read carrier integer X.
82:A179  16  16   STA $05           ; Replace only clamp integer X.
82:A17B  16  16   LDA $0008,X       ; Read carrier integer Y.
82:A17E  16  16   SEC
82:A17F  16  16   SBC #$0021        ; Subtract 33.
82:A182  16  16   CLC
82:A183  16  16   ADC $35           ; Add the word at +$35.
82:A185  16  16   STA $08           ; Store integer Y. Neither fractional byte is copied.
82:A187  16  16   PLP               ; Restore entry flags.
```

### 82:A188

Return with the saved byte widths.

```asm
; Source    M   X   Instruction       Interpretation
82:A188   8   8   RTS               ; Resume the caller at its common tail jump.
```

### 80:D3BD

Identify the preceding type-2 stage trigger.

```asm
; Source    M   X   Instruction       Interpretation
80:D3BD   8   8   LDA $0A           ; Load trigger ID.
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; ID $0E selects the $F5CC word in bank $80.
```

### 80:F63C

Stage trigger bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Invoke the camera gate.
80:F640   8   8   RTS
```

### 82:FB2F

First wait for player X at least $1B60.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01
82:FB31   8   8   BNE $82:FB51      ; A nonzero state switches to the camera gate.
82:FB33   8   8   REP #$20
82:FB35  16   8   LDA $0BAD
82:FB38  16   8   CMP #$1B60
82:FB3B  16   8   BCC $82:FB50      ; Return below threshold.
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Install left camera limit.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60         ; Install right camera limit.
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81         ; Write mode $02.
82:FB4E  16   8   INC $01           ; Advance the byte in the low half of the word.
82:FB50  16   8   RTL
```

### 82:FB51

Then wait for camera X at least $1AE0.

```asm
; Source    M   X   Instruction       Interpretation
82:FB51   8   8   REP #$10
82:FB53   8  16   LDX $1E4D
82:FB56   8  16   CPX #$1AE0
82:FB59   8  16   BCC $82:FB50      ; Retry next dispatch below threshold.
82:FB5B   8  16   JSL $828321       ; Request an enemy record.
```

### 82:FB5F

Activate the carrier only on success.

```asm
; Source    M   X   Instruction       Interpretation
82:FB5F   8  16   BNE $82:FB50      ; If full, retain the trigger for a retry.
82:FB61   8  16   INC $0000,X       ; Mark record active.
82:FB64   8  16   LDA #$1A
82:FB66   8  16   STA $000A,X       ; Set enemy ID $1A.
82:FB69   8  16   JML $828398       ; Clear the trigger.
```

### 80:FA49

Carrier bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA49   8   8   JSL $8893A4       ; Dispatch ID $1A into bank $88.
80:FA4D   8   8   RTS
```

### 88:93A4

Identify the carrier active state.

```asm
; Source    M   X   Instruction       Interpretation
88:93A4   8   8   LDX $01
88:93A6   8   8   JMP ($93A9,X)     ; State $02 selects $9439.
```

### 88:9439

Reach the carrier motion dispatch after its independent periodic gate.

```asm
; Source    M   X   Instruction       Interpretation
88:9439   8   8   DEC $39
88:943B   8   8   BNE $88:9452      ; Nonzero timer bypasses the request.
88:943D   8   8   LDA #$1E
88:943F   8   8   STA $39           ; Reset to 30.
88:9441   8   8   REP #$20
88:9443  16   8   LDA $08
88:9445  16   8   CMP #$0100
88:9448  16   8   SEP #$20
88:944A   8   8   BCC $88:9452      ; Skip below Y $0100.
88:944C   8   8   LDA #$19
88:944E   8   8   JSL $8088A2       ; Send a command only on the gated path.
88:9452   8   8   LDX $02
88:9454   8   8   JSR ($9499,X)     ; Carrier substate $08 selects the chassis attempt.
```

### 88:9511

Count other records with ID $11.

```asm
; Source    M   X   Instruction       Interpretation
88:9511   8   8   LDA #$11
88:9513   8   8   STA $0A           ; Temporarily impersonate the chassis for the count.
88:9515   8   8   JSL $84A1D0       ; Return two bytes per match, excluding self.
88:9519   8   8   LDA #$1A
88:951B   8   8   STA $0A           ; Restore $1A.
88:951D   8   8   CPY #$04
88:951F   8   8   BNE $88:9524      ; Attempt allocation unless the count is exactly two.
88:9521   8   8   JMP $954D         ; At exactly two, go to the timer reset.
```

### 84:A1D0

Return twice the number of other matching enemy records in Y.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X       ; Test the leading word.
84:A1DB  16  16   BEQ $84:A1F7
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare IDs.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Store a candidate word in the scratch list.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Skip self without advancing the list index.
84:A1F5  16  16   INY               ; Add two for a distinct match.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Loop through $11E8.
84:A202  16  16   SEP #$30          ; Restore byte widths.
84:A204   8   8   RTL
```

### 88:9524

Attempt a chassis allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:9524   8   8   JSL $828321       ; Returns X16 and M8.
```

### 88:9528

Mark a delivery chassis and install the carrier link.

```asm
; Source    M   X   Instruction       Interpretation
88:9528   8  16   BNE $88:954D      ; On failure reset the drop timer without a child.
88:952A   8  16   INC $0000,X
88:952D   8  16   LDA #$11
88:952F   8  16   STA $000A,X       ; Set chassis ID $11.
88:9532   8  16   LDA #$80
88:9534   8  16   STA $000B,X       ; Parameter $80 requests a delivery.
88:9537   8  16   REP #$20
88:9539  16  16   TDC
88:953A  16  16   STA $000C,X       ; Store carrier D as the new chassis link.
88:953D  16  16   LDA $05
88:953F  16  16   STA $0005,X       ; Copy integer X.
88:9542  16  16   LDA $08
88:9544  16  16   SEC
88:9545  16  16   SBC #$0030
88:9548  16  16   STA $0008,X       ; Start Y 48 above the carrier.
88:954B  16  16   SEP #$20
```

### 88:954D

Resume motion on either outcome.

```asm
; Source    M   X   Instruction       Interpretation
88:954D   8  16   SEP #$10          ; Normalize X after either path.
88:954F   8   8   LDA #$F0
88:9551   8   8   STA $35           ; Reload only the low timer byte with $F0.
88:9553   8   8   LDA #$06
88:9555   8   8   STA $02           ; Return to phase $06.
88:9557   8   8   RTS
```

### 80:FA1C

Chassis bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; Dispatch ID $11 into bank $81.
80:FA20   8   8   RTS
```

### 81:D541

Select the initialization handler for a fresh chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D
81:D543   8   8   TSB $11
81:D545   8   8   LDX $01
81:D547   8   8   JSR ($D5C1,X)     ; Zero selects the first word of the program-bank table.
```

### 81:D5D1

Choose between road proximity and delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D5D1   8   8   STZ $3B
81:D5D3   8   8   LDA $0B
81:D5D5   8   8   BMI $81:D5F1      ; A negative parameter bypasses the road proximity test.
```

### 81:D5F1

Check other cars before starting a new delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D5F1   8   8   JSL $84A1D0       ; Count matching records excluding self.
81:D5F5   8   8   CPY #$00
81:D5F7   8   8   BEQ $81:D60F      ; No match uses offset $06.
81:D5F9   8   8   CPY #$04
81:D5FB   8   8   BCS $81:D613      ; Two or more matches reject the chassis.
81:D5FD   8   8   REP #$10
81:D5FF   8  16   LDX $0000
81:D602   8  16   LDA $0012,X
81:D605   8  16   CMP #$06
81:D607   8  16   SEP #$10
81:D609   8   8   BNE $81:D60F      ; Use $06 unless the other offset is already $06.
81:D60B   8   8   LDA #$02
81:D60D   8   8   BRA $81:D621      ; Otherwise choose offset $02.
```

### 81:D60F

Choose the default chassis offset.

```asm
; Source    M   X   Instruction       Interpretation
81:D60F   8   8   LDA #$06
81:D611   8   8   BRA $81:D621      ; Continue to setup.
```

### 81:D613

Separate the two rejection paths.

```asm
; Source    M   X   Instruction       Interpretation
81:D613   8   8   LDA $0B
81:D615   8   8   BMI $81:D61C      ; Branch for delivery.
81:D617   8   8   JSL $828387       ; Ordinary placement rejection.
81:D61B   8   8   RTS
```

### 81:D61C

Cancel rejected delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D61C   8   8   JSL $828398       ; Release the chassis record.
81:D620   8   8   RTS
```

### 81:D621

Prepare the chassis and request its shell first.

```asm
; Source    M   X   Instruction       Interpretation
81:D621   8   8   STA $12
81:D623   8   8   JSL $82827D       ; Common initialization.
81:D627   8   8   LDA $0B
81:D629   8   8   BPL $81:D631      ; Ordinary placements skip the delivery initialization.
81:D62B   8   8   LDA #$0C
81:D62D   8   8   STA $01           ; Enter chassis state $0C.
81:D62F   8   8   STZ $35
81:D631   8   8   LDA $11
81:D633   8   8   AND #$0E
81:D635   8   8   STA $3D
81:D637   8   8   LDA #$FF
81:D639   8   8   STA $2F
81:D63B   8   8   LDA #$64
81:D63D   8   8   STA $36
81:D63F   8   8   LDA #$06
81:D641   8   8   JSL $848F07
81:D645   8   8   STZ $37
81:D647   8   8   LDA #$05
81:D649   8   8   STA $27
81:D64B   8   8   LDA #$02
81:D64D   8   8   STA $26
81:D64F   8   8   STZ $3A
81:D651   8   8   JSL $828321       ; Allocate the shell before considering the clamp.
```

### 81:D655

Handle a missing shell.

```asm
; Source    M   X   Instruction       Interpretation
81:D655   8  16   BEQ $81:D665      ; Success checks slot ordering.
81:D657   8  16   LDA $0B
81:D659   8  16   BMI $81:D660      ; A delivered chassis has its own failure path.
81:D65B   8  16   JSL $828387       ; Handle an ordinary placement.
81:D65F   8  16   RTS
```

### 81:D660

No shell for a delivered chassis.

```asm
; Source    M   X   Instruction       Interpretation
81:D660   8  16   JSL $828398       ; Release chassis immediately.
81:D664   8  16   RTS
```

### 81:D665

Keep the shell later in the record scan.

```asm
; Source    M   X   Instruction       Interpretation
81:D665   8  16   REP #$20
81:D667  16  16   TDC
81:D668  16  16   STA $0000
81:D66B  16  16   CPX $0000
81:D66E  16  16   BCS $81:D688      ; A higher free address may be used directly.
81:D670  16  16   TXY
81:D671  16  16   PHX
81:D672  16  16   LDX $0000
81:D675  16  16   LDA #$001F        ; A = 31 means 32 transferred bytes.
81:D678  16  16   PHB
81:D679  16  16   MVN $00,$00       ; Move the chassis prefix into the earlier slot.
81:D67C  16  16   PLB
81:D67D  16  16   PLX
81:D67E  16  16   STZ $0001,X       ; Reset state and step in that slot.
81:D681  16  16   JSL $828398       ; Release the old chassis so the earlier slot retries on a later pass.
```

### 81:D685

Return from relocation.

```asm
; Source    M   X   Instruction       Interpretation
81:D685   8  16   SEP #$30          ; Normalize both widths.
81:D687   8   8   RTS
```

### 81:D688

Link the shell, then request a clamp only for a delivery.

```asm
; Source    M   X   Instruction       Interpretation
81:D688  16  16   TDC
81:D689  16  16   STA $0033,X       ; Set the shell back link.
81:D68C  16  16   STX $33           ; Remember the shell in the chassis.
81:D68E  16  16   LDA #$C8DF
81:D691  16  16   STA $20
81:D693  16  16   STA $38
81:D695  16  16   SEP #$20
81:D697   8  16   INC $0000,X
81:D69A   8  16   LDA #$12
81:D69C   8  16   STA $000A,X       ; Set shell ID $12.
81:D69F   8  16   LDA $12
81:D6A1   8  16   DEC A
81:D6A2   8  16   DEC A
81:D6A3   8  16   STA $0012,X       ; Store the queue offset less two. $D6A5 is the last operand byte.
81:D6A6   8  16   LDA $0B           ; Read the chassis parameter.
81:D6A8   8  16   BPL $81:D6DE      ; A clear sign bit skips the clamp.
81:D6AA   8  16   JSL $828321       ; This is the actual clamp allocation call.
```

### 81:D6AE

Roll back a delivery if the clamp cannot be allocated.

```asm
; Source    M   X   Instruction       Interpretation
81:D6AE   8  16   BEQ $81:D6C1      ; Z set means X is the clamp slot.
81:D6B0   8  16   LDX $33           ; Reload the shell address.
81:D6B2   8  16   REP #$20
81:D6B4  16  16   STZ $0000,X       ; Clear the first shell word.
81:D6B7  16  16   STZ $0002,X       ; Clear the next word.
81:D6BA  16  16   JSL $828398       ; Release the chassis at D.
```

### 81:D6BE

Restore byte widths after rollback.

```asm
; Source    M   X   Instruction       Interpretation
81:D6BE   8  16   SEP #$30          ; Reset X width.
81:D6C0   8   8   RTS
```

### 81:D6C1

Install a clamp with two distinct links.

```asm
; Source    M   X   Instruction       Interpretation
81:D6C1   8  16   INC $0000,X       ; Claim the free slot.
81:D6C4   8  16   LDA #$1B
81:D6C6   8  16   STA $000A,X       ; Write the assigned type-3 ID $1B.
81:D6C9   8  16   REP #$20
81:D6CB  16  16   LDA $05
81:D6CD  16  16   STA $0005,X       ; Seed X from the chassis.
81:D6D0  16  16   LDA $08
81:D6D2  16  16   STA $0008,X       ; Seed Y from the chassis.
81:D6D5  16  16   TDC
81:D6D6  16  16   STA $0020,X       ; Store the chassis address at clamp +$20.
81:D6D9  16  16   LDA $0C
81:D6DB  16  16   STA $000C,X       ; Forward the carrier link to clamp +$0C.
```

### 81:D6DE

Rejoin after initialization.

```asm
; Source    M   X   Instruction       Interpretation
81:D6DE  16  16   SEP #$30          ; Reset M and X on both exits.
81:D6E0   8   8   RTS
```

### 82:8321

Search the type-3 pool without clearing arbitrary residual fields.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30
82:8323  16  16   LDX #$0E68        ; Begin at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero first word is sufficient.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance $40.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop at $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; M8 nonzero indicates failure.
82:833A   8  16   RTL
```

### 82:833B

Return the free address in X16.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force Z set and M8.
82:833D   8  16   RTL
```

### 82:827D

Initialize common fields for the clamp.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set state $02.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A           ; Index two-byte records by ID minus one.
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16           ; Cache the first byte as sequence group.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear the first motion word.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20          ; Return with M8.
82:82AB   8   8   RTL
```

### 84:8EEA

Step the delay, advancing only at zero.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current delay.
84:8EF0   8   8   BNE $84:8F4F      ; Skip the record update until expiry.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Set data bank $AF.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative previous flag selects the sequential address.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Otherwise add the indirect displacement.
84:8F05  16   8   BRA $84:8F38      ; Rejoin the record reader.
```

### 84:8F07

Initialize a sequence from its group and selector.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Mask the group to a byte.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the group base word at $AF:A000 plus three times the group.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Use the third byte as data bank.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the masked selector.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Load the corresponding relative word.
84:8F36  16  16   ADC $14           ; Add it to the group base.
```

### 84:8F38

Load the new delay and flags.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16   8   STA $14           ; Store the cursor.
84:8F3A  16   8   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Store the flags tested by the clamp.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore caller data bank.
84:8F50   8   8   PLP               ; Restore status.
```

### 84:8F51

Return to the clamp.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Caller entered with byte widths.
```

### 82:80B4

Apply unsigned range tests to the new position.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Require X minus camera X plus 32 below 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Require Y minus camera Y plus 16 below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside either range, clear the status and keep the record alive.
82:80D8   8   8   RTL
```

### 82:80D9

Choose a queue by even offset.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark in range with $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7      ; Nonnegative offset $06 survives unchanged.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the word at $82:80F0.
```

### 82:814A

Queue the clamp address if capacity remains.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; Skip insertion once 32 addresses are present.
82:8151   8   8   ASL A
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Write the direct-page address into a word array.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increment the entry count.
82:815E   8   8   RTL
```

### 82:8398

Release the slot without resetting its coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear activity and state.
82:839C  16   8   STZ $02           ; Clear step and the adjacent byte.
82:839E  16   8   STZ $0E           ; Clear status and sequence flags.
82:83A0  16   8   SEP #$20          ; Restore M8.
82:83A2   8   8   RTL
```

## Sources

- `docs/parity/x1-intro/README.md`
- `docs/parity/x1-intro/clamp.csv`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerClamp.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `docs/levels/type2-runtime-coverage.md`

## Open questions

- A targeted scan for immediate $1B stores to indexed +$0A in banks $80 through $89 found the $81:D6C4 producer after the $82:8321 allocation. Five other matches used different pools. This does not exhaust computed IDs or indirect stores.
- The fresh step assumes a cleared +$02. The allocator tests only the first word. Unlike XSharp, this body checks neither carrier activity nor ID before following +$0C. Effects of early loss, slot reuse or nonstandard initialization need traces.
- The two recorded deliveries change state at ticks 74 and 106. Retraction begins at 122, and tick 169 retains the integer coordinates of tick 168. These are offline fixture checks. Universal timing, queue pressure, all possible carrier dispatches and whole-scene parity remain unverified.
- The carrier counts two-byte entries and suppresses its attempt on equality with four. The chassis separately checks for at least four. XSharp checks for at least two cars and preflights three free records. Unusual population and ordering cases could differ.
