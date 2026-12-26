# X3 — Player charge effect in small slot type $01

USA X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F8A4 pool has no stage placement family. When held charge reaches raw 20, the player enters phase four. With +$87 bit zero clear, it sets $0A7D bit zero and attempts one allocation. Failure leaves that bit and phase set. The controller follows player position and derives a private charge sample every visit. An unchanged weapon subtracts one, so exact effect thresholds 80, 140 and 200 correspond to raw counts 81, 141 and 201. A changed weapon instead caps the sample at 140. Zero HP, weapon $12, a phase below four or phase twelve retire the effect. The initialization write at $01:84D0 crosses the small slot boundary.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$00 | 1 | Status. $FF after activation allows both passes and ensures a nonzero OR in the selection-change branch. | `04:B697`, `80:DC2B`, `01:84F7`, `02:D92A` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$01 | 1 | Initialization latch. The allocator tests both status and latch together. | `01:84C1`, `01:84C5`, `02:D92A` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$05 | 2 | Integer X copied from the player. | `01:8559` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$08 | 2 | Integer Y copied from the player. | `01:855E` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$0A | 1 | ID one for the $F8A4 table only. | `04:B69C`, `80:DC52` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$0E | 1 | Previous submission flags. The restricted fallback requires bit seven. | `80:DC36`, `80:DC50`, `02:D92E` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$10 | 1 | Local flag contribution zero or four. | `01:84D8`, `01:853D`, `01:854A`, `01:8552`, `01:856C` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$11 | 1 | Player orientation and flag bits $70 combined with +$10. | `01:84D6`, `01:856E` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$12 | 1 | Queue selector two. | `01:84CB` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$16 | 1 | Starts at $6F. Exact sample matches select $70 or $71. | `01:84D4`, `01:8539`, `01:854E` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$18 | 1 | Cleared on initial activation. | `01:84C7` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$1E | 1 | Per-visit charge sample. Matching selection subtracts one, changed selection caps at $8C. | `01:84E3`, `01:8503`, `01:8507`, `01:851F`, `01:8533` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$1F | 1 | Cached weapon byte written on the surviving path. No explicit setup or release clear. | `01:84F3`, `01:8565` |
| Small effect D = $0B48 + $20*n, n = 0..11 | +$33 | 1 | One-time selection write beyond the $20 stride. Equivalent to next slot +$13 for slots zero through ten. Slot eleven writes $0CDB. | `01:84D0` |
| Player D = $09D8 | +$02 | 1 | Player action checked before a shot request. | `04:ADCA` |
| Player D = $09D8 | +$05 | 2 | Integer X at $09DD. | `01:8556` |
| Player D = $09D8 | +$08 | 2 | Integer Y at $09E0. | `01:855B` |
| Player D = $09D8 | +$11 | 1 | Display flags at $09E9. | `01:8567` |
| Player D = $09D8 | +$27 | 1 | Player HP at $09FF. The effect tests its low seven bits. | `01:84E5` |
| Player D = $09D8 | +$33 | 1 | Weapon selection at $0A0B. $12 excludes this effect. | `04:ABA0`, `01:84CD`, `01:84EC`, `01:8562` |
| Player D = $09D8 | +$37 | 1 | Bit six indicates held input. | `04:ABC5`, `04:ABD6`, `04:AC10`, `04:AC46`, `04:ACB8`, `04:AD2C` |
| Player D = $09D8 | +$57 | 1 | Raw counter at $0A2F. Hold thresholds are 20, 80, 140 and 200, followed by repeated 201. | `04:ABD3`, `04:ABE3`, `04:AC33`, `04:AC8E`, `04:ACFC`, `04:AD2A`, `01:84E0` |
| Player D = $09D8 | +$58 | 1 | Charge phase at $0A30. Even offsets 0 through 12. | `04:ABB0`, `04:ABFB`, `04:AC43`, `04:ACA3`, `04:AD06`, `04:AD6C`, `01:8509` |
| Player D = $09D8 | +$59 | 1 | Shot request byte. | `04:AC28`, `04:AC5E`, `04:ACD3`, `04:ADBF` |
| Player D = $09D8 | +$5A | 2 | Palette state bytes, updated separately. | `04:ABF3`, `04:ABF5`, `04:AC3D`, `04:AC3F` |
| Player D = $09D8 | +$82 | 1 | Palette index. | `04:ABF7`, `04:AC80`, `04:ACAD`, `04:AD1F`, `04:AD25` |
| Player D = $09D8 | +$87 | 1 | Bit zero blocks effect creation. Cleanup clears bit six. | `04:ABFD`, `04:AD7D` |
| Player D = $09D8 | +$8E | 2 | Two independently written retained-shot bytes. | `04:ACB1`, `04:ACB3`, `04:AD0A`, `04:AD0C` |
| Player D = $09D8 | +$A5 | 1 | Bit zero of $0A7D is set before allocation and cleared on ordinary effect retirement. | `04:AC0A`, `01:8516` |
| Player D = $09D8 | +$B6 | 1 | Character selector at $0A8E. | `04:AB6E`, `04:AC96`, `01:8525` |
| Player D = $09D8 | +$B7 | 1 | Retained value at $0A8F. A nonzero value permits the local $C8 flag clear and can hold phase twelve. | `04:AC78`, `04:ACB5`, `04:AD1B`, `04:AD62`, `01:8545` |
| Low WRAM | +$1FD1 | 1 | Bit one admits higher thresholds for character zero. | `04:AB77`, `04:AC9A`, `01:852A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8A6` | `BF F8` | `80` | `80:F8BF` | `80:DC56` | Byte offset $02. Small-effect one bridge. |
| `04:ABB5` | `C3 AB` | `04` | `04:ABC3` | `04:ABB2` | Byte offset $00. Start the charge. |
| `04:ABB7` | `D6 AB` | `04` | `04:ABD6` | `04:ABB2` | Byte offset $02. Phase two hold test. |
| `04:ABB9` | `10 AC` | `04` | `04:AC10` | `04:ABB2` | Byte offset $04. Phase four release. |
| `04:ABBB` | `46 AC` | `04` | `04:AC46` | `04:ABB2` | Byte offset $06. Phase six release. |
| `04:ABBD` | `B8 AC` | `04` | `04:ACB8` | `04:ABB2` | Byte offset $08. Phase eight release. |
| `04:ABBF` | `28 AD` | `04` | `04:AD28` | `04:ABB2` | Byte offset $0A. Phase ten continuation. |
| `04:ABC1` | `6F AD` | `04` | `04:AD6F` | `04:ABB2` | Byte offset $0C. Phase twelve. |
| `80:DC13` | `4C DC` | `80` | `80:DC4C` | `80:DC12` | Route any other value to the local dictionary. |
| `80:DC32` | `4C DC` | `80` | `80:DC4C` | `80:DC31` | Status $FF qualifies. |
| `80:DC3B` | `36 D6 02` | encoded | `02:D636` | `80:DC3A` | Submit without running the controller. |
| `80:F8C0` | `C1 84 01` | encoded | `01:84C1` | `80:F8BF` | Call bank $01 with D still set to this $20-byte record. |
| `01:84DD` | `67 B9 04` | encoded | `04:B967` | `01:84DC` | Initialize selector zero. |
| `01:851A` | `28 D9 02` | encoded | `02:D928` | `01:8519` | Release three words of the record. |
| `01:8571` | `4A B9 04` | encoded | `04:B94A` | `01:8570` | Advance the script. |
| `01:8575` | `36 D6 02` | encoded | `02:D636` | `01:8574` | Submit the resulting state. |
| `04:AB62` | `38 AE` | `04` | `04:AE38` | `04:AB61` | Run the first charge helper. |
| `04:AB65` | `BD AE` | `04` | `04:AEBD` | `04:AB64` | Run the second helper. |
| `04:AB68` | `13 AF` | `04` | `04:AF13` | `04:AB67` | Run the third helper. |
| `04:AB96` | `2B 80 01` | encoded | `01:802B` | `04:AB95` | Send a control command. |
| `04:AC05` | `2B 80 01` | encoded | `01:802B` | `04:AC04` | Send the start command. |
| `04:AC0D` | `91 B6` | `04` | `04:B691` | `04:AC0C` | Tail jump to the allocator wrapper. No retry occurs in phase four. |
| `04:B692` | `73 D8 02` | encoded | `02:D873` | `04:B691` | Search for a zero first word. Return with M8 X16 and Z indicating success. |
| `04:AC17` | `76 AD` | `04` | `04:AD76` | `04:AC16` | Run charge cleanup. |
| `04:AC22` | `CA AD` | `04` | `04:ADCA` | `04:AC21` | Check the player's action. |
| `04:AC4D` | `76 AD` | `04` | `04:AD76` | `04:AC4C` | Run charge cleanup. |
| `04:AC58` | `CA AD` | `04` | `04:ADCA` | `04:AC57` | Check the player's action. |
| `04:ACBF` | `76 AD` | `04` | `04:AD76` | `04:ACBE` | Run charge cleanup. |
| `04:ACC2` | `AC AD` | `04` | `04:ADAC` | `04:ACC1` | Handle a selected weapon first. |
| `04:ACC7` | `EB AD` | `04` | `04:ADEB` | `04:ACC6` | Check the player action with the alternate service. |
| `04:ACE5` | `73 A8` | `04` | `04:A873` | `04:ACE4` | Invoke the first request service. |
| `04:ACEA` | `1F AE` | `04` | `04:AE1F` | `04:ACE9` | Check whether a further request is allowed. |
| `04:ACEF` | `88 A8` | `04` | `04:A888` | `04:ACEE` | Invoke the alternate request service. |
| `04:AD39` | `76 AD` | `04` | `04:AD76` | `04:AD38` | Run cleanup. |
| `04:AD3C` | `AC AD` | `04` | `04:ADAC` | `04:AD3B` | Handle a selected weapon. |
| `04:AD41` | `EB AD` | `04` | `04:ADEB` | `04:AD40` | Check the player action. |
| `04:AD52` | `73 A8` | `04` | `04:A873` | `04:AD51` | Invoke the first request service. |
| `04:AD57` | `1F AE` | `04` | `04:AE1F` | `04:AD56` | Check the alternate request. |
| `04:AD5C` | `88 A8` | `04` | `04:A888` | `04:AD5B` | Issue the request on zero. |
| `04:AD82` | `2B 80 01` | encoded | `01:802B` | `04:AD81` | Issue the stop command. |
| `04:AD86` | `D6 B6` | `04` | `04:B6D6` | `04:AD85` | Continue into the charge service. |
| `04:ADB9` | `CA AD` | `04` | `04:ADCA` | `04:ADB8` | Test whether a shot may be issued. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC06

Ordinary small-effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC06   8   8   REP #$20
80:DC08  16   8   LDA #$0B48        ; Begin at $0B48.
80:DC0B  16   8   TCD
80:DC0C  16   8   SEP #$30
80:DC0E   8   8   LDA $00
80:DC10   8   8   BEQ $80:DC15      ; Skip a zero first byte.
80:DC12   8   8   JSR $DC4C         ; Route any other value to the local dictionary.
80:DC15   8   8   REP #$21
80:DC17  16   8   TDC
80:DC18  16   8   ADC #$0020        ; Advance $20 per slot.
80:DC1B  16   8   CMP #$0CC8
80:DC1E  16   8   BCC $80:DC0B      ; Repeat below $0CC8, twelve slots.
80:DC20  16   8   SEP #$30
80:DC22   8   8   RTS
```

### 80:DC23

Restricted small-effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:DC23   8   8   REP #$20
80:DC25  16   8   LDA #$0B48
80:DC28  16   8   TCD
80:DC29  16   8   SEP #$30
80:DC2B   8   8   LDA $00
80:DC2D   8   8   BEQ $80:DC3E      ; Skip a zero status byte.
80:DC2F   8   8   BPL $80:DC36      ; Only negative status reaches the controller.
80:DC31   8   8   JSR $DC4C         ; Status $FF qualifies.
80:DC34   8   8   BRA $80:DC3E      ; Join the stride.
```

### 80:DC36

Fallback submission

```asm
; Source    M   X   Instruction       Interpretation
80:DC36   8   8   LDA $0E
80:DC38   8   8   BPL $80:DC3E      ; Positive records need a negative prior submission byte.
80:DC3A   8   8   JSL $02D636       ; Submit without running the controller.
80:DC3E   8   8   REP #$21
80:DC40  16   8   TDC
80:DC41  16   8   ADC #$0020
80:DC44  16   8   CMP #$0CC8
80:DC47  16   8   BCC $80:DC28      ; Iterate the same twelve records.
80:DC49  16   8   SEP #$30
80:DC4B   8   8   RTS
```

### 80:DC4C

Small-effect dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   SEP #$20
80:DC4E   8   8   LDA #$80
80:DC50   8   8   TRB $0E           ; Clear the previous submission flag.
80:DC52   8   8   LDA $0A           ; Double this slot's local ID in A.
80:DC54   8   8   ASL A
80:DC55   8   8   TAX
80:DC56   8   8   JMP ($F8A4,X)     ; The program-bank table at $80:F8A4 uses $80:F8A6 for ID one. Bank $80 mirrors $00 here.
```

### 80:F8BF

Small-effect one bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F8BF   8   8   JSL $0184C1       ; Call bank $01 with D still set to this $20-byte record.
80:F8C3   8   8   RTS               ; Return to the slot pass.
```

### 01:84C1

Initialize once and derive the charge sample

```asm
; Source    M   X   Instruction       Interpretation
01:84C1   8   8   LDX $01
01:84C3   8   8   BNE $01:84E0      ; Skip initialization when +$01 is nonzero.
01:84C5   8   8   INC $01           ; Latch initialization.
01:84C7   8   8   STZ $18
01:84C9   8   8   LDA #$02
01:84CB   8   8   STA $12           ; Choose queue two.
01:84CD   8   8   LDA $0A0B         ; Read player weapon selection.
01:84D0   8   8   STA $33           ; Write D+$33. With a $20 stride this reaches the next slot's +$13, outside this allocation.
01:84D2   8   8   LDA #$6F
01:84D4   8   8   STA $16           ; Start with family $6F.
01:84D6   8   8   STZ $11
01:84D8   8   8   STZ $10           ; Clear the local flag contribution.
01:84DA   8   8   LDA #$00
01:84DC   8   8   JSL $04B967       ; Initialize selector zero.
01:84E0   8   8   LDA $0A2F         ; Fetch raw charge every visit.
01:84E3   8   8   STA $1E           ; Local sample is recomputed before any adjustment.
01:84E5   8   8   LDA $09FF
01:84E8   8   8   AND #$7F
01:84EA   8   8   BEQ $01:8514      ; Reject zero HP after masking bit 7.
01:84EC   8   8   LDA $0A0B
01:84EF   8   8   CMP #$12
01:84F1   8   8   BEQ $01:8514      ; Reject weapon $12.
01:84F3   8   8   CMP $1F           ; Compare against local +$1F. The earlier +$33 store does not initialize this byte.
01:84F5   8   8   BEQ $01:8507      ; Matching selection goes to decrement.
01:84F7   8   8   ORA $00           ; An OR with active status cannot yield zero for a dispatched slot.
01:84F9   8   8   BEQ $01:8507
01:84FB   8   8   LDA $1E
01:84FD   8   8   CMP #$8C
01:84FF   8   8   BCC $01:8509      ; A changed selection below $8C keeps the raw sample.
01:8501   8   8   LDA #$8C
01:8503   8   8   STA $1E           ; Otherwise clamp to $8C.
01:8505   8   8   BRA $01:8509      ; Skip the decrement.
```

### 01:8507

Check the phase and retire invalid effects

```asm
; Source    M   X   Instruction       Interpretation
01:8507   8   8   DEC $1E           ; Subtract one from the local copy only. This wraps from zero to $FF.
01:8509   8   8   LDA $0A30         ; Read the player charge phase.
01:850C   8   8   CMP #$0C
01:850E   8   8   BEQ $01:8514      ; Phase $0C, decimal twelve, retires the effect.
01:8510   8   8   CMP #$04
01:8512   8   8   BCS $01:851D      ; Unsigned phase four or higher is accepted after the explicit exclusion.
01:8514   8   8   LDA #$01
01:8516   8   8   TRB $0A7D         ; Clear only bit zero at $0A7D.
01:8519   8   8   JML $02D928       ; Release three words of the record.
```

### 01:851D

Select exact charge thresholds

```asm
; Source    M   X   Instruction       Interpretation
01:851D   8   8   LDX #$70
01:851F   8   8   LDA $1E
01:8521   8   8   CMP #$50
01:8523   8   8   BEQ $01:854E      ; A local sample of $50 selects family $70 before any upgrade check.
01:8525   8   8   LDA $0A8E
01:8528   8   8   BNE $01:8531      ; A nonzero character selector bypasses the next bit test.
01:852A   8   8   LDA $1FD1
01:852D   8   8   BIT #$02
01:852F   8   8   BEQ $01:8554      ; Character zero also needs $1FD1 bit one for the higher thresholds.
01:8531   8   8   LDX #$71
01:8533   8   8   LDA $1E
01:8535   8   8   CMP #$8C
01:8537   8   8   BNE $01:8541      ; Test equality with $8C.
01:8539   8   8   STX $16           ; Select family $71.
01:853B   8   8   LDA #$04
01:853D   8   8   STA $10           ; Add flag four.
01:853F   8   8   BRA $01:8554      ; Proceed directly to player tracking.
```

### 01:8541

Check the final threshold

```asm
; Source    M   X   Instruction       Interpretation
01:8541   8   8   CMP #$C8
01:8543   8   8   BNE $01:8554      ; Only local $C8 can reach the conditional clear.
01:8545   8   8   LDA $0A8F
01:8548   8   8   BEQ $01:8554      ; Require nonzero $0A8F.
01:854A   8   8   STZ $10           ; Clear the flag contribution without changing family.
01:854C   8   8   BRA $01:8554      ; Join player tracking.
```

### 01:854E

First threshold

```asm
; Source    M   X   Instruction       Interpretation
01:854E   8   8   STX $16           ; Select family $70.
01:8550   8   8   LDA #$04
01:8552   8   8   STA $10           ; Store flag four. The script initializer is not called again.
```

### 01:8554

Follow the player and submit

```asm
; Source    M   X   Instruction       Interpretation
01:8554   8   8   REP #$20
01:8556  16   8   LDA $09DD
01:8559  16   8   STA $05           ; Copy integer X.
01:855B  16   8   LDA $09E0
01:855E  16   8   STA $08           ; Copy integer Y.
01:8560  16   8   SEP #$20
01:8562   8   8   LDA $0A0B
01:8565   8   8   STA $1F           ; Remember the current weapon only on the surviving path.
01:8567   8   8   LDA $09E9
01:856A   8   8   AND #$70          ; Keep player flag bits four through six.
01:856C   8   8   ORA $10           ; Merge the local contribution.
01:856E   8   8   STA $11           ; Store effect flags.
01:8570   8   8   JSL $04B94A       ; Advance the script.
01:8574   8   8   JML $02D636       ; Submit the resulting state.
```

### 02:D928

Release small effects

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear status and initialization together.
02:D92C  16   8   STZ $02           ; Clear the next word.
02:D92E  16   8   STZ $0E           ; Reset visibility and the adjacent byte. The local selection cache at +$1F survives.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 04:AB60

Preserve charge phase

```asm
; Source    M   X   Instruction       Interpretation
04:AB60   8   8   RTS               ; Return without running the phase dispatch.
```

### 04:AB61

Player charge admission

```asm
; Source    M   X   Instruction       Interpretation
04:AB61   8   8   JSR $AE38         ; Run the first charge helper.
04:AB64   8   8   JSR $AEBD         ; Run the second helper.
04:AB67   8   8   JSR $AF13         ; Run the third helper.
04:AB6A   8   8   LDA $7D
04:AB6C   8   8   BNE $04:AB60      ; A nonzero player +$7D stops this update.
04:AB6E   8   8   LDA $B6
04:AB70   8   8   BNE $04:AB82      ; Character selection affects weapon admission.
04:AB72   8   8   LDA $1FB2
04:AB75   8   8   BMI $04:AB82      ; A negative $1FB2 bypasses the selection restriction.
04:AB77   8   8   LDA $1FD1
04:AB7A   8   8   BIT #$02
04:AB7C   8   8   BNE $04:AB82      ; Bit one of $1FD1 also bypasses it.
04:AB7E   8   8   LDA $33
04:AB80   8   8   BNE $04:AB8B      ; Otherwise a nonzero selected weapon cancels.
04:AB82   8   8   LDA $7C
04:AB84   8   8   BNE $04:AB8B      ; Player +$7C also cancels.
04:AB86   8   8   LDA $1F36
04:AB89   8   8   BEQ $04:ABA0      ; Continue only with $1F36 zero.
04:AB8B   8   8   BIT $87
04:AB8D   8   8   BVC $04:AB99      ; Bit six guards the command.
04:AB8F   8   8   LDA #$40
04:AB91   8   8   TRB $87
04:AB93   8   8   LDA #$03
04:AB95   8   8   JSL $01802B       ; Send a control command.
04:AB99   8   8   STZ $58           ; Clear charge phase and palette bytes.
04:AB9B   8   8   STZ $5B
04:AB9D   8   8   STZ $5A
04:AB9F   8   8   RTS
```

### 04:ABA0

Player charge dispatch

```asm
; Source    M   X   Instruction       Interpretation
04:ABA0   8   8   LDA $33
04:ABA2   8   8   CMP #$12
04:ABA4   8   8   BEQ $04:AB60      ; Skip weapon $12.
04:ABA6   8   8   LDA $A3
04:ABA8   8   8   CMP #$8E
04:ABAA   8   8   BEQ $04:AB60      ; Skip +$A3 equal to $8E.
04:ABAC   8   8   LDA $6E
04:ABAE   8   8   BNE $04:AB60      ; Skip nonzero +$6E.
04:ABB0   8   8   LDX $58           ; Load the even phase byte at player +$58.
04:ABB2   8   8   JMP ($ABB5,X)     ; Seven word pointers cover offsets zero through twelve.
```

### 04:ABC3

Start the charge

```asm
; Source    M   X   Instruction       Interpretation
04:ABC3   8   8   LDA #$40
04:ABC5   8   8   BIT $37
04:ABC7   8   8   BEQ $04:ABD3      ; Require held bit six.
04:ABC9   8   8   LDA $8F
04:ABCB   8   8   ORA $B7
04:ABCD   8   8   BNE $04:ABD3      ; Refuse when either retained value is set.
04:ABCF   8   8   LDA #$02
04:ABD1   8   8   STA $58           ; Select phase two.
04:ABD3   8   8   STZ $57           ; Reset the raw counter even on the rejected path.
04:ABD5   8   8   RTS
```

### 04:ABD6

Phase two hold test

```asm
; Source    M   X   Instruction       Interpretation
04:ABD6   8   8   LDA $37
04:ABD8   8   8   BIT #$40
04:ABDA   8   8   BNE $04:ABDF      ; Continue while held.
04:ABDC   8   8   STZ $58           ; Early release returns to phase zero.
04:ABDE   8   8   RTS
```

### 04:ABDF

Request the effect at raw count 20

```asm
; Source    M   X   Instruction       Interpretation
04:ABDF   8   8   LDA #$20
04:ABE1   8   8   TSB $AC
04:ABE3   8   8   INC $57           ; Increment the player counter.
04:ABE5   8   8   LDA $57
04:ABE7   8   8   CMP #$14
04:ABE9   8   8   BCC $04:AC0F      ; Return for values below 20.
04:ABEB   8   8   LDA $8F
04:ABED   8   8   ORA $B7
04:ABEF   8   8   BNE $04:ABF9      ; The retained values can bypass the initial palette setup.
04:ABF1   8   8   LDA #$04
04:ABF3   8   8   STA $5B
04:ABF5   8   8   STA $5A
04:ABF7   8   8   STZ $82
04:ABF9   8   8   LDA #$04
04:ABFB   8   8   STA $58           ; Commit phase four before requesting the slot.
04:ABFD   8   8   LDA $87
04:ABFF   8   8   LSR A
04:AC00   8   8   BCS $04:AC0F      ; Skip both command and allocation when player +$87 bit zero is set.
04:AC02   8   8   LDA #$02
04:AC04   8   8   JSL $01802B       ; Send the start command.
04:AC08   8   8   LDA #$01
04:AC0A   8   8   TSB $A5           ; Set player +$A5 bit zero, absolute $0A7D, before allocation.
04:AC0C   8   8   JMP $B691         ; Tail jump to the allocator wrapper. No retry occurs in phase four.
```

### 04:AC0F

Finish the threshold check

```asm
; Source    M   X   Instruction       Interpretation
04:AC0F   8   8   RTS               ; Return to the caller of the charge controller.
```

### 04:B691

Allocate a small effect

```asm
; Source    M   X   Instruction       Interpretation
04:B691   8   8   JSL $02D873       ; Search for a zero first word. Return with M8 X16 and Z indicating success.
```

### 04:B695

Activate ID one

```asm
; Source    M   X   Instruction       Interpretation
04:B695   8  16   BNE $04:B69F      ; On exhaustion skip both writes, leaving the flag and phase already set.
04:B697   8  16   DEC $0000,X       ; Decrement zero to $FF, enabling the restricted pass.
04:B69A   8  16   LDA #$01
04:B69C   8  16   STA $000A,X       ; Set the local ID. The wrapper leaves +$1F alone.
04:B69F   8  16   SEP #$10          ; Restore byte indices.
04:B6A1   8   8   RTS
```

### 02:D873

Small-effect search

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8   8   REP #$30
02:D875  16  16   LDX #$0B48        ; First possible slot is $0B48.
02:D878  16  16   LDA $0000,X       ; Test status and latch as one word.
02:D87B  16  16   BEQ $02:D8C1      ; Return the first free address in X.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Step by $20.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8        ; Stop before $0CC8.
02:D886  16  16   BCC $02:D878
02:D888  16  16   SEP #$20
02:D88A   8  16   LDA #$01          ; A one result clears Z on failure.
02:D88C   8  16   RTL
```

### 02:D8C1

Report an available slot

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and narrow A while leaving X wide.
02:D8C3   8  16   RTL
```

### 04:AC10

Phase four release

```asm
; Source    M   X   Instruction       Interpretation
04:AC10   8   8   LDA $37
04:AC12   8   8   BIT #$40
04:AC14   8   8   BNE $04:AC2F      ; Holding continues to the raw 80 comparison.
04:AC16   8   8   JSR $AD76         ; Run charge cleanup.
04:AC19   8   8   LDA $8F
04:AC1B   8   8   BNE $04:AC21      ; A retained value preserves palette state.
04:AC1D   8   8   STZ $5B
04:AC1F   8   8   STZ $5A
04:AC21   8   8   JSR $ADCA         ; Check the player's action.
04:AC24   8   8   BEQ $04:AC2C
04:AC26   8   8   LDA #$02
04:AC28   8   8   STA $59           ; Request shot state two if allowed.
04:AC2A   8   8   STZ $A9
04:AC2C   8   8   STZ $58           ; Return to phase zero.
04:AC2E   8   8   RTS
```

### 04:AC2F

Phase four held

```asm
; Source    M   X   Instruction       Interpretation
04:AC2F   8   8   LDA #$20
04:AC31   8   8   TSB $AC
04:AC33   8   8   INC $57           ; Increment the raw count.
04:AC35   8   8   LDA $57
04:AC37   8   8   CMP #$50
04:AC39   8   8   BCC $04:AC45      ; Stop below $50.
04:AC3B   8   8   LDA #$02
04:AC3D   8   8   STA $5B           ; Write the two palette bytes.
04:AC3F   8   8   STA $5A
04:AC41   8   8   LDA #$06
04:AC43   8   8   STA $58           ; Move to phase six.
04:AC45   8   8   RTS
```

### 04:AC46

Phase six release

```asm
; Source    M   X   Instruction       Interpretation
04:AC46   8   8   LDA $37
04:AC48   8   8   BIT #$40
04:AC4A   8   8   BNE $04:AC8A      ; Holding continues to the raw 140 comparison.
04:AC4C   8   8   JSR $AD76         ; Run charge cleanup.
04:AC4F   8   8   LDA $8F
04:AC51   8   8   BNE $04:AC57
04:AC53   8   8   STZ $5B
04:AC55   8   8   STZ $5A
04:AC57   8   8   JSR $ADCA         ; Check the player's action.
04:AC5A   8   8   BEQ $04:AC87
04:AC5C   8   8   LDA #$08
04:AC5E   8   8   STA $59           ; Request shot state eight.
04:AC60   8   8   STZ $A9
04:AC62   8   8   LDX $B6
04:AC64   8   8   BNE $04:AC87      ; Only character zero continues.
04:AC66   8   8   LDA $33
04:AC68   8   8   BNE $04:AC87      ; Require weapon zero.
04:AC6A   8   8   LDA $1FB2
04:AC6D   8   8   BPL $04:AC87      ; Require a negative $1FB2.
04:AC6F   8   8   LDA $1FD1
04:AC72   8   8   BIT #$02
04:AC74   8   8   BNE $04:AC87      ; Require $1FD1 bit one clear.
04:AC76   8   8   LDA #$01
04:AC78   8   8   STA $B7           ; Set the retained state.
04:AC7A   8   8   STA $5B
04:AC7C   8   8   STA $5A
04:AC7E   8   8   LDA #$08
04:AC80   8   8   STA $82
04:AC82   8   8   LDA #$0C
04:AC84   8   8   STA $58           ; Phase twelve is terminal for the effect.
04:AC86   8   8   RTS
```

### 04:AC87

Ordinary phase six release

```asm
; Source    M   X   Instruction       Interpretation
04:AC87   8   8   STZ $58           ; Clear the phase, another terminal value for the effect.
04:AC89   8   8   RTS
```

### 04:AC8A

Phase six held

```asm
; Source    M   X   Instruction       Interpretation
04:AC8A   8   8   LDA #$20
04:AC8C   8   8   TSB $AC
04:AC8E   8   8   INC $57           ; Increment the raw count.
04:AC90   8   8   LDA $57
04:AC92   8   8   CMP #$8C
04:AC94   8   8   BCC $04:ACB7      ; Stop below $8C.
04:AC96   8   8   LDA $B6
04:AC98   8   8   BNE $04:ACA1      ; A nonzero character passes the upgrade test.
04:AC9A   8   8   LDA $1FD1
04:AC9D   8   8   BIT #$02
04:AC9F   8   8   BEQ $04:ACB7      ; Otherwise require $1FD1 bit one. Failure stays in phase six.
04:ACA1   8   8   LDA #$08
04:ACA3   8   8   STA $58           ; Set phase eight.
04:ACA5   8   8   LDA #$01
04:ACA7   8   8   STA $5B           ; Update palette bytes.
04:ACA9   8   8   STA $5A
04:ACAB   8   8   LDA #$0C
04:ACAD   8   8   STA $82
04:ACAF   8   8   LDA #$01
04:ACB1   8   8   STA $8E           ; Seed the two retained shot values.
04:ACB3   8   8   STA $8F
04:ACB5   8   8   STZ $B7           ; Clear the last retained value.
04:ACB7   8   8   RTS
```

### 04:ACB8

Phase eight release

```asm
; Source    M   X   Instruction       Interpretation
04:ACB8   8   8   LDA $37
04:ACBA   8   8   BIT #$40
04:ACBC   8   8   BNE $04:ACF8      ; Holding continues to the raw 200 comparison.
04:ACBE   8   8   JSR $AD76         ; Run charge cleanup.
04:ACC1   8   8   JSR $ADAC         ; Handle a selected weapon first.
04:ACC4   8   8   BNE $04:AD27
04:ACC6   8   8   JSR $ADEB         ; Check the player action with the alternate service.
04:ACC9   8   8   BNE $04:ACE9
04:ACCB   8   8   BVC $04:ACE4
04:ACCD   8   8   LDA $B6
04:ACCF   8   8   BNE $04:ACD7      ; Nonzero character uses a table.
04:ACD1   8   8   LDA #$06
04:ACD3   8   8   STA $59           ; Request shot state six.
04:ACD5   8   8   BRA $04:ACDE      ; Join the delay setup.
```

### 04:ACD7

Character-dependent release

```asm
; Source    M   X   Instruction       Interpretation
04:ACD7   8   8   LDX $8F
04:ACD9   8   8   LDA $B332,X       ; Read the request byte using the retained level.
04:ACDC   8   8   STA $59           ; Install it.
04:ACDE   8   8   LDA #$08
04:ACE0   8   8   STA $A9           ; Set delay eight.
04:ACE2   8   8   BRA $04:ACF3      ; Join cleanup.
```

### 04:ACE4

Phase eight first fallback

```asm
; Source    M   X   Instruction       Interpretation
04:ACE4   8   8   JSR $A873         ; Invoke the first request service.
04:ACE7   8   8   BRA $04:ACF5      ; Clear phase.
```

### 04:ACE9

Phase eight second fallback

```asm
; Source    M   X   Instruction       Interpretation
04:ACE9   8   8   JSR $AE1F         ; Check whether a further request is allowed.
04:ACEC   8   8   BNE $04:ACF3
04:ACEE   8   8   JSR $A888         ; Invoke the alternate request service.
04:ACF1   8   8   BRA $04:ACF5      ; Clear phase.
```

### 04:ACF3

Finish phase eight release

```asm
; Source    M   X   Instruction       Interpretation
04:ACF3   8   8   STZ $8E           ; Clear the first retained value.
04:ACF5   8   8   STZ $58           ; Clear phase.
04:ACF7   8   8   RTS
```

### 04:ACF8

Phase eight held

```asm
; Source    M   X   Instruction       Interpretation
04:ACF8   8   8   LDA #$20
04:ACFA   8   8   TSB $AC
04:ACFC   8   8   INC $57           ; Increment the raw count.
04:ACFE   8   8   LDA $57
04:AD00   8   8   CMP #$C8
04:AD02   8   8   BCC $04:AD27      ; Stop below $C8.
04:AD04   8   8   LDA #$0A
04:AD06   8   8   STA $58           ; Enter phase ten.
04:AD08   8   8   LDA #$02
04:AD0A   8   8   STA $8E           ; Set both retained values to two.
04:AD0C   8   8   STA $8F
04:AD0E   8   8   LDA $B6
04:AD10   8   8   BNE $04:AD1B      ; Nonzero character skips the next selection checks.
04:AD12   8   8   LDA $33
04:AD14   8   8   BNE $04:AD27      ; For character zero a nonzero weapon skips the final changes.
04:AD16   8   8   LDA $1FB2
04:AD19   8   8   BPL $04:AD23      ; A clear sign selects the alternate palette index.
04:AD1B   8   8   STA $B7           ; Copy the qualifying value into +$B7.
04:AD1D   8   8   LDA #$08
04:AD1F   8   8   STA $82           ; Use index eight.
04:AD21   8   8   BRA $04:AD27      ; Return.
```

### 04:AD23

Alternate palette index

```asm
; Source    M   X   Instruction       Interpretation
04:AD23   8   8   LDA #$04
04:AD25   8   8   STA $82           ; Use index four.
04:AD27   8   8   RTS
```

### 04:AD28

Phase ten continuation

```asm
; Source    M   X   Instruction       Interpretation
04:AD28   8   8   LDA #$C9
04:AD2A   8   8   STA $57           ; Write raw $C9 every visit. With unchanged selection the effect sees $C8.
04:AD2C   8   8   LDA $37
04:AD2E   8   8   BIT #$40
04:AD30   8   8   BEQ $04:AD38      ; Release branches into the retained-shot checks.
04:AD32   8   8   LDA #$20
04:AD34   8   8   TSB $AC
04:AD36   8   8   BRA $04:AD6E      ; Keep phase ten while held.
```

### 04:AD38

Phase ten release

```asm
; Source    M   X   Instruction       Interpretation
04:AD38   8   8   JSR $AD76         ; Run cleanup.
04:AD3B   8   8   JSR $ADAC         ; Handle a selected weapon.
04:AD3E   8   8   BNE $04:AD6E
04:AD40   8   8   JSR $ADEB         ; Check the player action.
04:AD43   8   8   BNE $04:AD56
04:AD45   8   8   BVC $04:AD51
04:AD47   8   8   LDA #$06
04:AD49   8   8   STA $59           ; Request shot state six.
04:AD4B   8   8   LDA #$08
04:AD4D   8   8   STA $A9           ; Set delay eight.
04:AD4F   8   8   BRA $04:AD60      ; Join retained-state handling.
```

### 04:AD51

Phase ten first fallback

```asm
; Source    M   X   Instruction       Interpretation
04:AD51   8   8   JSR $A873         ; Invoke the first request service.
04:AD54   8   8   BRA $04:AD62      ; Test retained state.
```

### 04:AD56

Phase ten second fallback

```asm
; Source    M   X   Instruction       Interpretation
04:AD56   8   8   JSR $AE1F         ; Check the alternate request.
04:AD59   8   8   BNE $04:AD60
04:AD5B   8   8   JSR $A888         ; Issue the request on zero.
04:AD5E   8   8   BRA $04:AD62      ; Test retained state.
```

### 04:AD60

Retention test

```asm
; Source    M   X   Instruction       Interpretation
04:AD60   8   8   STZ $8E           ; Clear the first retained value.
04:AD62   8   8   LDA $B7
04:AD64   8   8   BNE $04:AD6A      ; Nonzero +$B7 selects phase twelve.
04:AD66   8   8   STZ $58           ; Otherwise set phase zero.
04:AD68   8   8   BRA $04:AD6E      ; Return.
```

### 04:AD6A

Defer final release

```asm
; Source    M   X   Instruction       Interpretation
04:AD6A   8   8   LDA #$0C
04:AD6C   8   8   STA $58           ; Select phase twelve.
04:AD6E   8   8   RTS
```

### 04:AD6F

Phase twelve

```asm
; Source    M   X   Instruction       Interpretation
04:AD6F   8   8   LDA $B7
04:AD71   8   8   BNE $04:AD75      ; Hold while +$B7 is nonzero.
04:AD73   8   8   STZ $58           ; Return to phase zero after consumption.
04:AD75   8   8   RTS
```

### 04:AD76

Check charge cleanup permission

```asm
; Source    M   X   Instruction       Interpretation
04:AD76   8   8   LDA $AC
04:AD78   8   8   BPL $04:AD7B      ; A negative +$AC bypasses cleanup.
04:AD7A   8   8   RTS
```

### 04:AD7B

Charge cleanup

```asm
; Source    M   X   Instruction       Interpretation
04:AD7B   8   8   LDA #$40
04:AD7D   8   8   TRB $87           ; Clear bit six of player +$87.
04:AD7F   8   8   LDA #$03
04:AD81   8   8   JSL $01802B       ; Issue the stop command.
04:AD85   8   8   JMP $B6D6         ; Continue into the charge service.
```

### 04:ADAC

Release a selected weapon

```asm
; Source    M   X   Instruction       Interpretation
04:ADAC   8   8   LDA $33
04:ADAE   8   8   BEQ $04:ADC9      ; Zero weapon returns Z set immediately.
04:ADB0   8   8   STZ $5B
04:ADB2   8   8   STZ $5A
04:ADB4   8   8   STZ $8F           ; Clear retained values.
04:ADB6   8   8   STZ $B7
04:ADB8   8   8   JSR $ADCA         ; Test whether a shot may be issued.
04:ADBB   8   8   BEQ $04:ADC3
04:ADBD   8   8   LDA #$04
04:ADBF   8   8   STA $59           ; Request shot state four.
04:ADC1   8   8   STZ $A9
04:ADC3   8   8   STZ $8E
04:ADC5   8   8   STZ $58           ; Clear phase.
04:ADC7   8   8   LDA #$01          ; Return nonzero.
04:ADC9   8   8   RTS
```

### 04:ADCA

Reject listed actions

```asm
; Source    M   X   Instruction       Interpretation
04:ADCA   8   8   LDA $02           ; Compare action with $0E, $16, $18, $1C, $22, $2E, $36 and $42.
04:ADCC   8   8   CMP #$0E
04:ADCE   8   8   BEQ $04:ADEA
04:ADD0   8   8   CMP #$16
04:ADD2   8   8   BEQ $04:ADEA
04:ADD4   8   8   CMP #$18
04:ADD6   8   8   BEQ $04:ADEA
04:ADD8   8   8   CMP #$1C
04:ADDA   8   8   BEQ $04:ADEA
04:ADDC   8   8   CMP #$22
04:ADDE   8   8   BEQ $04:ADEA
04:ADE0   8   8   CMP #$2E
04:ADE2   8   8   BEQ $04:ADEA
04:ADE4   8   8   CMP #$36
04:ADE6   8   8   BEQ $04:ADEA
04:ADE8   8   8   CMP #$42
04:ADEA   8   8   RTS               ; Z set tells callers to skip the shot request.
```

## Sources

- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Players/X3BusterChargeControl.cs`
- `XSharp.Tests/X3BusterChargeTests.cs`

## Open questions

- SnesBusterChargeControl exposes a coarse EffectLevel. Its phase and counter state and X3BusterChargeTests support comparison of the charge thresholds, but they alone do not verify the native sample adjustments, allocation failure or neighboring slot write.
- The address calculation for D+$33 is exact. No runtime observation establishes the next slot's occupant, whether its +$13 is live when overwritten, or the meaning of the last slot's $0CDB destination. The initialization and release code leave +$1F untouched until the surviving update. Its first comparison can depend on previous contents.
- The reader and producer are connected by WRAM. First visible timing depends on the relative scheduling of the player and effect passes. Additional reset writers, the complete shot services and rendered results are outside this static review.
