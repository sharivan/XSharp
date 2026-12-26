# X3 — Player action directory, capture, alignment and checkpoint-four poses

$04:823F (headerless file offset $02023F). The word table runs from $04:824B through $04:82C6. Its 62 even offsets from $00 to $7A reach 61 distinct entry addresses, including 13 that immediately return. Actions $1E and $46 share $04:936E. The tests resolve all words through the actual indirect JSR. The new handler traces below distinguish returns from waiting phases, animation-only updates and external requests.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D=$09D8 | +$02 | 1 | Current action. An even byte offset selects a word in the directory. | `04:823F`, `04:8241` |
| Player at D=$09D8 | +$03 | 1 | Phase. $16 uses 0 or 1, while $3A and $64 use even offsets. | `04:9353`, `04:9357`, `04:A127`, `04:9827` |
| Player at D=$09D8 | +$05 | 2 | Integer X. The phase-6 tolerance is evaluated before applying velocity. | `04:A16F`, `04:A18E` |
| Player at D=$09D8 | +$1A | 2 | Signed 8.8 VX, selected once at phase 4. The sign also determines the facing bit. | `04:A17D`, `04:A183` |
| Player at D=$09D8 | +$2F | 1 | Set to eight by either capture service. Cleared before alignment and during action $7A. | `04:D053`, `04:A163`, `04:985C` |
| Player at D=$09D8 | +$30 | 1 | Written as two on entry to $64. The ordinary capture service writes eight. | `04:983E` |
| Player at D=$09D8 | +$5E | 1 | Merged floor and side contacts. Bit 2 is tested on entry to $3A and while waiting in air. | `04:A13A`, `04:A151` |
| Player at D=$09D8 | +$64 | 1 | A nonzero value bypasses the final terrain pass at $04:B593. | `04:9840` |
| Player at D=$09D8 | +$69 | 1 | Facing bit 6 on approach, always set on arrival. | `04:A189`, `04:A1B0` |
| Player at D=$09D8 | +$6E | 1 | Set to $80 with the alignment request. This suppresses the movement helpers at $04:806E..8077. | `04:D233` |
| Player at D=$09D8 | +$7D | 1 | Set to two together with the other held-pose bytes. | `04:9842` |
| Player at D=$09D8 | +$A3 | 1 | Pending request $96 for capture or $BA for alignment. The low seven bits give the action. | `04:D058`, `04:D22B` |
| Player at D=$09D8 | +$A5 | 1 | Bit 4 blocks the alignment request and bit 7 would otherwise supply an alternate phase. | `04:D05D`, `04:D222`, `04:D230` |
| Player at D=$09D8 | +$AC | 1 | Epilogue clears bits selected by $29 after the indirect call. | `04:8246` |
| Player at D=$09D8 | +$B8 | 1 | One-shot deferred action selector after the epilogue. | `04:A600`, `04:A609` |
| Low WRAM | $1E5D | 2 | Foreground camera X. The approach aims for that word plus 48. | `04:A172`, `04:A191` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:A60E` | `ED A7` | `04` | `04:A7ED` | `04:A60B` | +$B8=2 installs $6E. |
| `04:A610` | `F5 A7` | `04` | `04:A7F5` | `04:A60B` | +$B8=4 installs $70. |
| `04:A612` | `FD A7` | `04` | `04:A7FD` | `04:A60B` | +$B8=6 installs $72. |
| `04:A614` | `81 A8` | `04` | `04:A881` | `04:A60B` | +$B8=8 installs $5C. |
| `04:824B` | `C7 82` | `04` | `04:82C7` | `04:8241` | Action $00. Program-bank dispatch edge verified before entry. |
| `04:824D` | `79 83` | `04` | `04:8379` | `04:8241` | Action $02. Program-bank dispatch edge verified before entry. |
| `04:824F` | `E3 83` | `04` | `04:83E3` | `04:8241` | Action $04. Program-bank dispatch edge verified before entry. |
| `04:8251` | `5C 84` | `04` | `04:845C` | `04:8241` | Action $06. Program-bank dispatch edge verified before entry. |
| `04:8253` | `DA 84` | `04` | `04:84DA` | `04:8241` | Action $08. Program-bank dispatch edge verified before entry. |
| `04:8255` | `B8 85` | `04` | `04:85B8` | `04:8241` | Action $0A. Program-bank dispatch edge verified before entry. |
| `04:8257` | `4B 92` | `04` | `04:924B` | `04:8241` | Action $0C. Program-bank dispatch edge verified before entry. |
| `04:8259` | `13 86` | `04` | `04:8613` | `04:8241` | Action $0E. Program-bank dispatch edge verified before entry. |
| `04:825B` | `37 88` | `04` | `04:8837` | `04:8241` | Action $10. Program-bank dispatch edge verified before entry. |
| `04:825D` | `58 89` | `04` | `04:8958` | `04:8241` | Action $12. Program-bank dispatch edge verified before entry. |
| `04:825F` | `29 8A` | `04` | `04:8A29` | `04:8241` | Action $14. Program-bank dispatch edge verified before entry. |
| `04:8261` | `53 93` | `04` | `04:9353` | `04:8241` | Action $16. Start or tick the captured pose. |
| `04:8263` | `64 93` | `04` | `04:9364` | `04:8241` | Action $18. Immediate RTS. The epilogue remains active. |
| `04:8265` | `FD 9C` | `04` | `04:9CFD` | `04:8241` | Action $1A. Program-bank dispatch edge verified before entry. |
| `04:8267` | `65 93` | `04` | `04:9365` | `04:8241` | Action $1C. Program-bank dispatch edge verified before entry. |
| `04:8269` | `6E 93` | `04` | `04:936E` | `04:8241` | Action $1E. Same destination as $46. |
| `04:826B` | `30 8B` | `04` | `04:8B30` | `04:8241` | Action $20. Program-bank dispatch edge verified before entry. |
| `04:826D` | `E2 91` | `04` | `04:91E2` | `04:8241` | Action $22. Program-bank dispatch edge verified before entry. |
| `04:826F` | `9D 9E` | `04` | `04:9E9D` | `04:8241` | Action $24. Program-bank dispatch edge verified before entry. |
| `04:8271` | `DD 9E` | `04` | `04:9EDD` | `04:8241` | Action $26. Program-bank dispatch edge verified before entry. |
| `04:8273` | `1C 9F` | `04` | `04:9F1C` | `04:8241` | Action $28. Program-bank dispatch edge verified before entry. |
| `04:8275` | `51 9F` | `04` | `04:9F51` | `04:8241` | Action $2A. Program-bank dispatch edge verified before entry. |
| `04:8277` | `09 A0` | `04` | `04:A009` | `04:8241` | Action $2C. Program-bank dispatch edge verified before entry. |
| `04:8279` | `1D A0` | `04` | `04:A01D` | `04:8241` | Action $2E. Immediate RTS. The epilogue remains active. |
| `04:827B` | `1F A0` | `04` | `04:A01F` | `04:8241` | Action $30. Immediate RTS. The epilogue remains active. |
| `04:827D` | `9D A0` | `04` | `04:A09D` | `04:8241` | Action $32. Immediate RTS. The epilogue remains active. |
| `04:827F` | `9E A0` | `04` | `04:A09E` | `04:8241` | Action $34. Program-bank dispatch edge verified before entry. |
| `04:8281` | `05 A1` | `04` | `04:A105` | `04:8241` | Action $36. Immediate RTS. The epilogue remains active. |
| `04:8283` | `06 A1` | `04` | `04:A106` | `04:8241` | Action $38. Program-bank dispatch edge verified before entry. |
| `04:8285` | `27 A1` | `04` | `04:A127` | `04:8241` | Action $3A. Five-phase alignment by camera X. |
| `04:8287` | `1E A0` | `04` | `04:A01E` | `04:8241` | Action $3C. Immediate RTS. The epilogue remains active. |
| `04:8289` | `20 A0` | `04` | `04:A020` | `04:8241` | Action $3E. Immediate RTS. The epilogue remains active. |
| `04:828B` | `21 A0` | `04` | `04:A021` | `04:8241` | Action $40. Program-bank dispatch edge verified before entry. |
| `04:828D` | `9A A0` | `04` | `04:A09A` | `04:8241` | Action $42. Immediate RTS. The epilogue remains active. |
| `04:828F` | `9B A0` | `04` | `04:A09B` | `04:8241` | Action $44. Immediate RTS. The epilogue remains active. |
| `04:8291` | `6E 93` | `04` | `04:936E` | `04:8241` | Action $46. Same destination as $1E. |
| `04:8293` | `D9 93` | `04` | `04:93D9` | `04:8241` | Action $48. Surface jump preparation in x3-shared-0493d9. |
| `04:8295` | `FC 93` | `04` | `04:93FC` | `04:8241` | Action $4A. Program-bank dispatch edge verified before entry. |
| `04:8297` | `81 94` | `04` | `04:9481` | `04:8241` | Action $4C. Program-bank dispatch edge verified before entry. |
| `04:8299` | `9B 98` | `04` | `04:989B` | `04:8241` | Action $4E. Program-bank dispatch edge verified before entry. |
| `04:829B` | `F4 99` | `04` | `04:99F4` | `04:8241` | Action $50. Program-bank dispatch edge verified before entry. |
| `04:829D` | `FC 9C` | `04` | `04:9CFC` | `04:8241` | Action $52. Immediate RTS. The epilogue remains active. |
| `04:829F` | `B6 8A` | `04` | `04:8AB6` | `04:8241` | Action $54. Program-bank dispatch edge verified before entry. |
| `04:82A1` | `7A 8B` | `04` | `04:8B7A` | `04:8241` | Action $56. Program-bank dispatch edge verified before entry. |
| `04:82A3` | `73 8C` | `04` | `04:8C73` | `04:8241` | Action $58. Immediate RTS. The epilogue remains active. |
| `04:82A5` | `6B 95` | `04` | `04:956B` | `04:8241` | Action $5A. Program-bank dispatch edge verified before entry. |
| `04:82A7` | `EA 94` | `04` | `04:94EA` | `04:8241` | Action $5C. Program-bank dispatch edge verified before entry. |
| `04:82A9` | `2F 9B` | `04` | `04:9B2F` | `04:8241` | Action $5E. Program-bank dispatch edge verified before entry. |
| `04:82AB` | `6A 98` | `04` | `04:986A` | `04:8241` | Action $60. Immediate RTS. The epilogue remains active. |
| `04:82AD` | `68 98` | `04` | `04:9868` | `04:8241` | Action $62. Immediate RTS. The epilogue remains active. |
| `04:82AF` | `27 98` | `04` | `04:9827` | `04:8241` | Action $64. Checkpoint-four held pose. |
| `04:82B1` | `BA A1` | `04` | `04:A1BA` | `04:8241` | Action $66. Program-bank dispatch edge verified before entry. |
| `04:82B3` | `05 8C` | `04` | `04:8C05` | `04:8241` | Action $68. Program-bank dispatch edge verified before entry. |
| `04:82B5` | `CA 8B` | `04` | `04:8BCA` | `04:8241` | Action $6A. Program-bank dispatch edge verified before entry. |
| `04:82B7` | `D0 A7` | `04` | `04:A7D0` | `04:8241` | Action $6C. Program-bank dispatch edge verified before entry. |
| `04:82B9` | `55 A2` | `04` | `04:A255` | `04:8241` | Action $6E. Program-bank dispatch edge verified before entry. |
| `04:82BB` | `46 A2` | `04` | `04:A246` | `04:8241` | Action $70. Program-bank dispatch edge verified before entry. |
| `04:82BD` | `B3 A2` | `04` | `04:A2B3` | `04:8241` | Action $72. Program-bank dispatch edge verified before entry. |
| `04:82BF` | `F8 86` | `04` | `04:86F8` | `04:8241` | Action $74. Input latch in x3-shared-0486f8. |
| `04:82C1` | `6D 8D` | `04` | `04:8D6D` | `04:8241` | Action $76. Pause character exchange in x3-shared-048d6d. |
| `04:82C3` | `9F 8E` | `04` | `04:8E9F` | `04:8241` | Action $78. Program-bank dispatch edge verified before entry. |
| `04:82C5` | `59 98` | `04` | `04:9859` | `04:8241` | Action $7A. Checkpoint-four one-visit handoff. |
| `04:A12C` | `36 A1` | `04` | `04:A136` | `04:A129` | Initialize. |
| `04:A12E` | `51 A1` | `04` | `04:A151` | `04:A129` | Airborne until contact. |
| `04:A130` | `5F A1` | `04` | `04:A15F` | `04:A129` | Choose horizontal velocity. |
| `04:A132` | `8C A1` | `04` | `04:A18C` | `04:A129` | Align within one integer pixel. |
| `04:A134` | `B9 A1` | `04` | `04:A1B9` | `04:A129` | Hold by immediate return. |
| `04:982C` | `3A 98` | `04` | `04:983A` | `04:9829` | Start $5C. |
| `04:982E` | `49 98` | `04` | `04:9849` | `04:9829` | Tick only. |
| `04:9830` | `4C 98` | `04` | `04:984C` | `04:9829` | Tick only. |
| `04:9832` | `4F 98` | `04` | `04:984F` | `04:9829` | Tick only. |
| `04:9834` | `52 98` | `04` | `04:9852` | `04:9829` | Tick only. |
| `04:9836` | `55 98` | `04` | `04:9855` | `04:9829` | Tick only. |
| `04:9838` | `58 98` | `04` | `04:9858` | `04:9829` | Return immediately. |
| `04:984A` | `FB B8` | `04` | `04:B8FB` | `04:9849` | Shared script step. |
| `04:984D` | `FB B8` | `04` | `04:B8FB` | `04:984C` | Shared script step. |
| `04:9850` | `FB B8` | `04` | `04:B8FB` | `04:984F` | Shared script step. |
| `04:9853` | `FB B8` | `04` | `04:B8FB` | `04:9852` | Shared script step. |
| `04:9856` | `FB B8` | `04` | `04:B8FB` | `04:9855` | Shared script step. |
| `04:8249` | `00 A6` | `04` | `04:A600` | `04:8248` | Resolve a deferred override. |
| `04:935A` | `3C A6` | `04` | `04:A63C` | `04:9359` | Current assembly. |
| `04:935F` | `F4 B8` | `04` | `04:B8F4` | `04:935E` | Select capture pose. |
| `04:9362` | `FB B8` | `04` | `04:B8FB` | `04:9361` | Tick capture pose. |
| `04:A147` | `F4 B8` | `04` | `04:B8F4` | `04:A146` | Begin falling animation. |
| `04:A14A` | `67 AF` | `04` | `04:AF67` | `04:A149` | Install motion row. |
| `04:A15D` | `6C B8` | `04` | `04:B86C` | `04:A15C` | Fall integration. |
| `04:A168` | `F4 B8` | `04` | `04:B8F4` | `04:A167` | Begin approach. |
| `04:A1AC` | `F4 B8` | `04` | `04:B8F4` | `04:A1AB` | End approach. |
| `04:A1B4` | `62 B8` | `04` | `04:B862` | `04:A1B3` | X integration. |
| `04:A1B7` | `FB B8` | `04` | `04:B8FB` | `04:A1B6` | Tick approach. |
| `04:9847` | `F4 B8` | `04` | `04:B8F4` | `04:9846` | Held pose. |
| `04:985A` | `3C A6` | `04` | `04:A63C` | `04:9859` | Current assembly. |
| `04:9861` | `F4 B8` | `04` | `04:B8F4` | `04:9860` | Select $50. |
| `04:9866` | `00 B9` | `04` | `04:B900` | `04:9865` | Set $1C and reset phase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

The directory and its common return path

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Within $04:8000, D=$09D8, DBR=$06, M=X=8 and decimal clear. Load the action byte without checking its range.
04:8241   8   8   JSR ($824B,X)     ; Index in bytes, reading a program-bank word. This JSR pushes $8243. Its RTS resumes at $8244.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear mask $29 from +$AC after every ordinary return, even a single-instruction action.
04:8248   8   8   JMP $A600         ; The deferred override at +$B8 can still install another action.
```

### 04:A600

No override

```asm
; Source    M   X   Instruction       Interpretation
04:A600   8   8   LDA $B8           ; A zero byte returns to the caller without a second action dispatch.
04:A602   8   8   BNE $04:A605
04:A604   8   8   RTS
```

### 04:A605

Pending override

```asm
; Source    M   X   Instruction       Interpretation
04:A605   8   8   SEC               ; Subtract two from +$B8, leaving the zero-based byte offset in X.
04:A606   8   8   SBC #$02
04:A608   8   8   TAX
04:A609   8   8   STZ $B8           ; Consume before dispatch. Values 2,4,6,8 select actions $6E,$70,$72,$5C in the controls.
04:A60B   8   8   JMP ($A60E,X)
```

### 04:A01D

Action $2E

```asm
; Source    M   X   Instruction       Interpretation
04:A01D   8   8   RTS               ; The action itself performs no state write.
```

### 04:A01F

Action $30

```asm
; Source    M   X   Instruction       Interpretation
04:A01F   8   8   RTS               ; The action itself performs no state write.
```

### 04:A09D

Action $32

```asm
; Source    M   X   Instruction       Interpretation
04:A09D   8   8   RTS               ; The action itself performs no state write.
```

### 04:A105

Action $36

```asm
; Source    M   X   Instruction       Interpretation
04:A105   8   8   RTS               ; The action itself performs no state write.
```

### 04:A01E

Action $3C

```asm
; Source    M   X   Instruction       Interpretation
04:A01E   8   8   RTS               ; The action itself performs no state write.
```

### 04:A020

Action $3E

```asm
; Source    M   X   Instruction       Interpretation
04:A020   8   8   RTS               ; The action itself performs no state write.
```

### 04:A09A

Action $42

```asm
; Source    M   X   Instruction       Interpretation
04:A09A   8   8   RTS               ; The action itself performs no state write.
```

### 04:A09B

Action $44

```asm
; Source    M   X   Instruction       Interpretation
04:A09B   8   8   RTS               ; The action itself performs no state write.
```

### 04:9CFC

Action $52

```asm
; Source    M   X   Instruction       Interpretation
04:9CFC   8   8   RTS               ; The action itself performs no state write.
```

### 04:8C73

Action $58

```asm
; Source    M   X   Instruction       Interpretation
04:8C73   8   8   RTS               ; The earlier $04:A6D4 request gate still distinguishes this action. $96 remains pending while $8C is admitted.
```

### 04:986A

Action $60

```asm
; Source    M   X   Instruction       Interpretation
04:986A   8   8   RTS               ; The action itself performs no state write.
```

### 04:9868

Action $62

```asm
; Source    M   X   Instruction       Interpretation
04:9868   8   8   RTS               ; The action itself performs no state write.
```

### 04:D04E

Alternate short capture request

```asm
; Source    M   X   Instruction       Interpretation
04:D04E   8   8   PHP               ; Save P and force both widths to 8. Absolute addresses use the low WRAM mirror.
04:D04F   8   8   SEP #$30
04:D051   8   8   LDA #$08
04:D053   8   8   STA $0A07         ; Set +$2F to eight. The longer entry $04:D034 also sets +$30 and clears +$88.
04:D056   8   8   LDA #$96
04:D058   8   8   STA $0A7B         ; The player consumes $96 as action $16 when the earlier request gate permits it.
04:D05B   8   8   LDA #$80
04:D05D   8   8   TRB $0A7D         ; Clear the alternate phase bit only, then restore the caller status.
04:D060   8   8   PLP
```

### 04:D061

Long return

```asm
; Source    M   X   Instruction       Interpretation
04:D061   8   8   RTL               ; Illustrative M=X=8 after PLP. RTL has fixed width.
```

### 04:9353

Action $16. First visit after capture

```asm
; Source    M   X   Instruction       Interpretation
04:9353   8   8   LDX $03           ; Test the byte for zero. Unlike an even phase offset, this is a one-byte latch.
04:9355   8   8   BNE $04:9361
04:9357   8   8   INC $03           ; Increment from 0 to 1 once.
04:9359   8   8   JSR $A63C         ; Refresh the selected character body.
04:935C   8   8   LDA #$7B
04:935E   8   8   JMP $B8F4         ; Start selector $7B. The test with X resolves $3F:CF1C.
```

### 04:9361

Action $16. Later visits

```asm
; Source    M   X   Instruction       Interpretation
04:9361   8   8   JMP $B8FB         ; Tick the script. There is no local expiration, displacement or release. A separate $04:D0C0 request can install fall.
```

### 04:D222

Conditional request for action $3A

```asm
; Source    M   X   Instruction       Interpretation
04:D222   8   8   LDA $0A7D         ; M=8, DBR=$06. Absolute operands act on the player independently of D. Bit 4 prevents all four stores.
04:D225   8   8   BIT #$10
04:D227   8   8   BNE $04:D239
04:D229   8   8   LDA #$BA
04:D22B   8   8   STA $0A7B         ; Set the pending byte to $BA, consumed as $3A.
04:D22E   8   8   LDA #$80
04:D230   8   8   TRB $0A7D         ; TRB clears bit 7 but keeps A=$80 for the next store.
04:D233   8   8   STA $0A46         ; Store $80 at +$6E and clear +$88. No direct caller is assumed for this test.
04:D236   8   8   STZ $0A60
04:D239   8   8   RTL
```

### 04:A127

Action $3A. Five phase offsets

```asm
; Source    M   X   Instruction       Interpretation
04:A127   8   8   LDX $03           ; X is the current phase byte. This tail dispatch retains the action return frame.
04:A129   8   8   JMP ($A12C,X)
```

### 04:A136

Initialize in air or on a floor

```asm
; Source    M   X   Instruction       Interpretation
04:A136   8   8   LDA #$50
04:A138   8   8   STA $6F           ; Set +$6F to $50.
04:A13A   8   8   LDA $5E
04:A13C   8   8   BIT #$04
04:A13E   8   8   BNE $04:A14C      ; Contact bit 2 goes directly to phase 4 without starting $57.
04:A140   8   8   LDA #$02
04:A142   8   8   STA $03
04:A144   8   8   LDA #$57
04:A146   8   8   JSR $B8F4         ; Airborne path sets phase 2 and selects $57.
04:A149   8   8   JMP $AF67         ; Read the six-byte movement row at $06:B320. Both velocities start at zero, with gravity $40.
```

### 04:A14C

Grounded entry

```asm
; Source    M   X   Instruction       Interpretation
04:A14C   8   8   LDA #$04          ; Select phase 4. The horizontal choice is deferred to the next visit.
04:A14E   8   8   STA $03
04:A150   8   8   RTS
```

### 04:A151

Phase 2. Check floor before applying motion

```asm
; Source    M   X   Instruction       Interpretation
04:A151   8   8   LDA $5E
04:A153   8   8   BIT #$04
04:A155   8   8   BEQ $04:A15C      ; Continue the fall when bit 2 remains clear. The player pass supplies +$5E.
04:A157   8   8   LDA #$04
04:A159   8   8   STA $03           ; On contact, select 4 without an integration or animation tick.
04:A15B   8   8   RTS
```

### 04:A15C

Still in air

```asm
; Source    M   X   Instruction       Interpretation
04:A15C   8   8   JMP $B86C         ; The $04:B86C wrapper reaches $02:D6F8. One integration from rest gives Y plus 64 subpixels.
```

### 04:A15F

Phase 4. Select a direction once

```asm
; Source    M   X   Instruction       Interpretation
04:A15F   8   8   LDA #$06
04:A161   8   8   STA $03           ; Select phase 6 and clear +$2F.
04:A163   8   8   STZ $2F
04:A165   8   8   LDA #$5C
04:A167   8   8   JSR $B8F4         ; Start $5C and then switch to word A and indexes.
04:A16A   8   8   REP #$30
04:A16C  16  16   LDX #$0178        ; Default to +376 subpixels per visit.
04:A16F  16  16   LDA $05
04:A171  16  16   SEC
04:A172  16  16   SBC $1E5D         ; Subtract camera X in 16 bits.
04:A175  16  16   CMP #$0030
04:A178  16  16   BCC $04:A17D      ; BCC is unsigned. A relative position of minus one wraps to $FFFF and chooses negative VX.
04:A17A  16  16   LDX #$FE88
04:A17D  16  16   STX $1A           ; Store the signed 8.8 velocity. There is no position change on this visit.
04:A17F  16  16   SEP #$30
04:A181   8   8   LDA #$00
04:A183   8   8   BIT $1B           ; Memory BIT copies the high byte sign into N even with A=0. Right writes $40 to +$69, left writes zero.
04:A185   8   8   BMI $04:A189
04:A187   8   8   LDA #$40
04:A189   8   8   STA $69
04:A18B   8   8   RTS
```

### 04:A18C

Phase 6. Test the signed distance before moving

```asm
; Source    M   X   Instruction       Interpretation
04:A18C   8   8   REP #$20
04:A18E  16   8   LDA $05
04:A190  16   8   SEC
04:A191  16   8   SBC $1E5D
04:A194  16   8   SEC
04:A195  16   8   SBC #$0030        ; Compute integer X minus camera X minus 48, modulo 65536.
04:A198  16   8   BPL $04:A19E      ; Negate a result with bit 15 set. $8000 would remain $8000.
04:A19A  16   8   EOR #$FFFF
04:A19D  16   8   INC A
04:A19E  16   8   CMP #$0002        ; Compare absolute value against 2. SEP changes M and leaves carry intact.
04:A1A1  16   8   SEP #$20
04:A1A3   8   8   BCS $04:A1B3      ; A distance of two or more takes another movement step with the original velocity.
04:A1A5   8   8   LDA #$08
04:A1A7   8   8   STA $03           ; Relative X of 47,48,49 finishes without snapping the fraction.
04:A1A9   8   8   LDA #$50
04:A1AB   8   8   JSR $B8F4
04:A1AE   8   8   LDA #$40
04:A1B0   8   8   STA $69           ; Select $50, face right and hold phase 8.
04:A1B2   8   8   RTS
```

### 04:A1B3

Phase 6 movement

```asm
; Source    M   X   Instruction       Interpretation
04:A1B3   8   8   JSR $B862         ; Apply X only through $02:D7F3 before ticking the script.
04:A1B6   8   8   JSR $B8FB
```

### 04:A1B9

Phase 8 and phase 6 return

```asm
; Source    M   X   Instruction       Interpretation
04:A1B9   8   8   RTS               ; No further position or timer change at this phase.
```

### 04:9827

Action $64. Stage 0, checkpoint 4, $1FB3 unequal to 1

```asm
; Source    M   X   Instruction       Interpretation
04:9827   8   8   LDX $03           ; The seven program-bank words include five distinct tails to the same tick.
04:9829   8   8   JMP ($982C,X)
```

### 04:983A

Initial held pose

```asm
; Source    M   X   Instruction       Interpretation
04:983A   8   8   LDA #$02
04:983C   8   8   STA $03           ; Set phase, +$30, +$64 and +$7D to the same byte 2.
04:983E   8   8   STA $30
04:9840   8   8   STA $64
04:9842   8   8   STA $7D
04:9844   8   8   LDA #$5C
04:9846   8   8   JMP $B8F4         ; Start $5C at $3F:CEE3 in the X control. This does not post the next phase.
```

### 04:9849

Action $64 phase $02

```asm
; Source    M   X   Instruction       Interpretation
04:9849   8   8   JMP $B8FB         ; Tick animation and return without changing phase.
```

### 04:984C

Action $64 phase $04

```asm
; Source    M   X   Instruction       Interpretation
04:984C   8   8   JMP $B8FB         ; Tick animation and return without changing phase.
```

### 04:984F

Action $64 phase $06

```asm
; Source    M   X   Instruction       Interpretation
04:984F   8   8   JMP $B8FB         ; Tick animation and return without changing phase.
```

### 04:9852

Action $64 phase $08

```asm
; Source    M   X   Instruction       Interpretation
04:9852   8   8   JMP $B8FB         ; Tick animation and return without changing phase.
```

### 04:9855

Action $64 phase $0A

```asm
; Source    M   X   Instruction       Interpretation
04:9855   8   8   JMP $B8FB         ; Tick animation and return without changing phase.
```

### 04:9858

Action $64 phase $0C

```asm
; Source    M   X   Instruction       Interpretation
04:9858   8   8   RTS               ; No tick on this return.
```

### 04:9859

Action $7A. Stage 0, checkpoint 4, $1FB3 equal to 1

```asm
; Source    M   X   Instruction       Interpretation
04:9859   8   8   JSR $A63C         ; Refresh the X assembly on this checkpoint route.
04:985C   8   8   STZ $2F           ; Clear the local movement flag.
04:985E   8   8   LDA #$50
04:9860   8   8   JSR $B8F4         ; Initialize script $50. This call returns before $1C is written.
04:9863   8   8   LDA #$1C
04:9865   8   8   JMP $B900         ; Set action $1C and phase zero. The action handler itself runs on a later dispatch.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-service-04b645.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-service-04a6fe.md`
- `docs/parity/native-code/x3/x3-service-04b871.md`
- `docs/parity/native-code/x3/x3-service-04c988.md`
- `docs/parity/native-code/x3/x3-actor-54.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-shared-00cf2e.md`
- `XSharp.Bosses.X3/CrushCrawfish.cs`
- `XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs`
- `XSharp.Tests/X3CrushCrawfishControlTests.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Regression. test_x3_player_actions.py checks all 62 destinations before their first instruction and executes the 13 RTS entries through the shared epilogue. $18 already has a listing in x3-boss-door. An immediate return is not evidence that an action is unused. Separate tests execute all phases listed here. No stage producer is claimed for the alternate $04:D04E entry or the $04:D222 alignment service.
- At stage zero checkpoint four, $04:8134 writes +$A2=$30 on the $7A path before the stage table replaces it with $20 at $04:816E. Both checkpoint cases position the player at (704,1872). The supplied $64 phases 4 through $0C are entry controls. Their external owner and timing remain open.
- XSharp CrushCrawfish.ApplyCapture uses TryCapture and a per-owner held pose. Native $03:D31A instead posts the $96 request through $04:D034. Track both pending and current action when testing an interruption on that visit. X3CrushCrawfishControlTests exercises an established hold and a simultaneous lethal grab. This directory test only checks isolated service entry, consumption and release. No cross-title action-number equivalence is assumed.
