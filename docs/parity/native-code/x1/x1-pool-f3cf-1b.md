# X1 — Pool $F3CF ID $1B, parameter-selected travel and linked oscillation

X1 USA 1.0 matching EnemyExtractor and HunterBaseStudio Mmx1Profile.cs. No family 1 ID $1B placement in the 13 original streams. Two creators provide distinct routes. Stage 1 has decimal tuples (stage,index,type,id,parameter,x,y) (1,35,1,22,0,4544,656) at $85:86BD for linked producer $16, and (1,19,3,33,128,3022,633) at $85:8640 plus (1,33,3,33,130,4382,633) at $85:86AD for actor $21. All three agree with 01.xlevel. The effect uses its first active call immediately after initialization. Nonnegative parameters choose paired displacement and rate rows. Parameter $80 follows a parent, temporarily borrowing two bytes beyond the effect slot to probe terrain. Other negative parameters select a timed random path. A request for phase four still permits that call to finish, including both program advances on the row-travel path. XSharp and HunterBaseStudio can distinguish the pool-local ID, the parameter mode and the source slot when tracing these transitions. The controller at $82:F18B (file $01718B) runs M8/X8, D at the individual effect and DBR $86. Its numeric tables occupy $86:DE2B..DE8A (file $035E2B..035E8A). The camera admitted the actual stage 01 records on controlled crossings. In one item, actor, effect and event pass with the camera held and $0C32=1, the first actor requests 30 effects from t104 through t220 every four calls. The clock byte equals the one-based visit number modulo 256. The first child reaches $82:F196 after its producer on t104. From X=3010,Y=633 its first row gives X=2866,Y=681. It marks phase four on t159, integrates again on that call and disappears on t160. Fourteen children remain at the end of t223. These are dispatch counts under stated inputs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect at $1928 + $20 * slot | +$00 | 1 | The two observed producers increment a free activity byte to one. That runs in the ordinary pass. Positive slots in the restricted pass can only resubmit. | `80:D363`, `80:D38C`, `81:F64A`, `82:B63D` |
| Effect at $1928 + $20 * slot | +$01 | 1 | Even byte offset 0, 2 or 4. Phase four is a deferred release on the next controller dispatch. | `82:F18B`, `82:F198`, `82:F225`, `82:F234`, `82:F284`, `82:F2C3` |
| Effect at $1928 + $20 * slot | +$02 | 1 | Subphase offset 0 or 2 shared by both unlinked routes. No explicit zeroing at publication. The direct release clears this byte. | `82:F1D4`, `82:F1DF`, `82:F26F`, `82:F291`, `82:F2D8` |
| Effect at $1928 + $20 * slot | +$03 | 1 | Linked oscillation direction. Zero uses subtractive X acceleration, nonzero uses additive. | `82:F1B0`, `82:F2DC`, `82:F2E8`, `82:F2FF`, `82:F31A`, `82:F331` |
| Effect at $1928 + $20 * slot | +$04 | 3 | 16.8 X. Both producers overwrite only the integer word +$05. The row route measures X displacement before integration. | `81:F66D`, `82:B675`, `82:F257`, `82:F274`, `82:F286` |
| Effect at $1928 + $20 * slot | +$07 | 3 | 16.8 Y. Both producers write only the integer word +$08. A positive signed Y rate moves upward. | `81:F681`, `82:B664`, `82:F24F`, `82:F2C5` |
| Effect at $1928 + $20 * slot | +$0A | 1 | ID $1B local to $80:F3CF. Identical ID writes into other pools do not identify this controller. | `80:D36B`, `80:D392`, `81:F64F`, `82:B642` |
| Effect at $1928 + $20 * slot | +$0B | 1 | Nonnegative values index paired word tables directly. Exact $80 uses a live parent. All higher values choose the timed random path. | `82:F1A6`, `82:F1D0`, `82:F1DB`, `82:F248`, `81:F654`, `82:B656` |
| Effect at $1928 + $20 * slot | +$0C | 2 | Integer X baseline for row travel or a direct-page address for the linked variant. The latter is used as X16 into low RAM. | `82:F259`, `82:F277`, `81:F685`, `82:F1E8` |
| Effect at $1928 + $20 * slot | +$0E | 1 | Visibility bits. Bit 7 allows refresh in a restricted pass. | `80:D369`, `80:D390`, `80:D39B`, `82:F23A` |
| Effect at $1928 + $20 * slot | +$10 | 1 | Byte countdown, initially 15 for linked motion and 60 for random movement. Linked toggles reload 15 or 57. | `82:F1AE`, `82:F2B2`, `82:F2BD`, `82:F2E6`, `82:F318` |
| Effect at $1928 + $20 * slot | +$11 | 1 | Attribute byte $25 or $05 selected by the short cycle according to X rate sign. | `82:F19E`, `82:F204`, `82:F342`, `82:F34C` |
| Effect at $1928 + $20 * slot | +$12 | 1 | Queue byte offset zero or four. | `82:F19A`, `82:F20E`, `82:F344`, `82:F350` |
| Effect at $1928 + $20 * slot | +$13 | 1 | Program duration decremented by $84:8EEA. Row travel calls that service twice in a dispatch. | `82:F28A`, `82:F236` |
| Effect at $1928 + $20 * slot | +$16 | 1 | Program group $1A used with program three. | `82:F1C8`, `82:F1CC` |
| Effect at $1928 + $20 * slot | +$18 | 1 | Initial lookup byte from $7F:8218. | `82:F1A0`, `82:F1A4` |
| Effect at $1928 + $20 * slot | +$1A | 2 | Signed 8.8 X velocity. Random travel can clear the high byte separately. | `82:F1BD`, `82:F25E`, `82:F29F`, `82:F2CD`, `82:F346` |
| Effect at $1928 + $20 * slot | +$1C | 2 | Signed 8.8 Y velocity. Random travel adjusts only its high byte after movement. | `82:F1C2`, `82:F263`, `82:F2AC`, `82:F2D5` |
| Effect at $1928 + $20 * slot | +$1E | 1 | Unsigned vertical step. Zero on linked and row routes, $10 added on random travel. | `82:F1B6`, `82:F26B`, `82:F2BA` |
| Effect at $1928 + $20 * slot | +$1F | 1 | Unsigned horizontal step magnitude. $50 initially when linked, $08 under a parent condition, $10 on unlinked routes. | `82:F1B4`, `82:F208`, `82:F269`, `82:F2B6` |
| Temporary probe alias | D+$29 | 2 | Signed X and Y offsets sampled by $84:90A0. These lie outside the $20-byte slot, at +$09 and +$0A of the following slot or $1D11/$1D12 for the last slot. Preserve, zero, sample and restore in order. | `82:F215`, `82:F218`, `82:F21A`, `82:F228` |
| Linked parent at child +$0C | +$02 | 1 | Nonzero selects the short cycle, zero tests parent +$0B and uses the long cycle. | `82:F1EA`, `82:F1ED` |
| Linked parent at child +$0C | +$0B | 1 | When parent +$02 is zero, $EE or higher resets the X rate and changes its step before the long-cycle call. | `82:F1F9`, `82:F1FE`, `82:F20A` |
| Parent direct page at $81:F630 | +$03 | 1 | Eligible producer calls decrement the timer. Zero reloads 15 before allocation. | `81:F63A`, `81:F640` |
| Parent direct page at $81:F630 | +$0C | 1 | Remaining quota. Successful publication spends one. | `81:F630`, `81:F648` |
| Other producer at $82:B630 | +$02 | 1 | State six chooses $FF. Other states request a nonnegative row. | `82:B648`, `82:B64A`, `82:B64C`, `82:B656` |
| Assumed DBR $86, stride four | $DE2B | 32 | Eight (subtract X, add Y) pairs in order are (144,48), (144,-48), (96,40), (96,-40), (144,0), (64,0), (48,16), (48,-16). | `82:F24C`, `82:F254`, `82:F27D` |
| Assumed DBR $86, stride four | $DE4B | 32 | Each X rate is 256. Paired Y rates are 224,-224,240,-240,0,0,112,-112 in units of 1/256 pixel. | `82:F25B`, `82:F260` |
| Assumed DBR $86, stride four | $DE6B | 32 | Independent draws index X values -1024,-1280,-1280,-1312,-1952,-1296,-1840,-1696 and Y values -256,-384,-128,-512,0,32,128,16. | `82:F29C`, `82:F2A9` |
| Parent direct page at $81:F630 | +$0B | 1 | The active window starts at $FF. On expiry +$0B returns to $F0 and +$02 to zero, enabling the linked threshold branch. | `81:F53B`, `81:F554`, `81:F55A`, `81:F564`, `82:F1F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F405` | `D6 F4` | `80` | `80:F4D6` | `80:D36F` | ID $1B selects the little-endian word at $80:F3CF + $36. |
| `80:F405` | `D6 F4` | `80` | `80:F4D6` | `80:D396` | ID $1B selects the little-endian word at $80:F3CF + $36. |
| `80:F4D7` | `8B F1 82` | encoded | `82:F18B` | `80:F4D6` | Long operand for the effect controller. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Visibility refresh. |
| `82:F190` | `96 F1` | `82` | `82:F196` | `82:F18D` | Phase zero initializes and falls through. |
| `82:F192` | `D0 F1` | `82` | `82:F1D0` | `82:F18D` | Phase two routes by parameter. |
| `82:F194` | `D8 F2` | `82` | `82:F2D8` | `82:F18D` | Phase four releases the slot. |
| `82:F23E` | `46 F2` | `82` | `82:F246` | `82:F1D6` | Nonnegative parameter, subphase zero. |
| `82:F240` | `72 F2` | `82` | `82:F272` | `82:F1D6` | Nonnegative parameter, subphase two. |
| `82:F242` | `8F F2` | `82` | `82:F28F` | `82:F1E1` | Parameter $81..$FF, subphase zero. |
| `82:F244` | `BD F2` | `82` | `82:F2BD` | `82:F1E1` | Parameter $81..$FF, subphase two. |
| `82:F1CD` | `07 8F 84` | encoded | `84:8F07` | `82:F1CC` | Start program. |
| `82:F21B` | `A0 90 84` | encoded | `84:90A0` | `82:F21A` | Material probe. |
| `82:F22D` | `6E 80 82` | encoded | `82:806E` | `82:F22C` | Camera envelope. |
| `82:F237` | `EA 8E 84` | encoded | `84:8EEA` | `82:F236` | Program step. |
| `82:F28B` | `EA 8E 84` | encoded | `84:8EEA` | `82:F28A` | Program step. |
| `82:F23B` | `B4 80 82` | encoded | `82:80B4` | `82:F23A` | Visibility queue tail. |
| `82:F287` | `95 81 82` | encoded | `82:8195` | `82:F286` | Add horizontal step, subtract vertical step, integrate. |
| `82:F30A` | `95 81 82` | encoded | `82:8195` | `82:F309` | Add horizontal step, subtract vertical step, integrate. |
| `82:F33C` | `95 81 82` | encoded | `82:8195` | `82:F33B` | Add horizontal step, subtract vertical step, integrate. |
| `82:F294` | `86 90 84` | encoded | `84:9086` | `82:F293` | Advance random state. |
| `82:F2A2` | `86 90 84` | encoded | `84:9086` | `82:F2A1` | Advance random state. |
| `82:F2C6` | `CF 81 82` | encoded | `82:81CF` | `82:F2C5` | Add both rate steps before integration. |
| `82:F2D9` | `98 83 82` | encoded | `82:8398` | `82:F2D8` | Direct removal. |
| `82:F2F3` | `74 81 82` | encoded | `82:8174` | `82:F2F2` | Subtract both step bytes before integration. |
| `82:F325` | `74 81 82` | encoded | `82:8174` | `82:F324` | Subtract both step bytes before integration. |
| `82:F1F2` | `DC F2` | `82` | `82:F2DC` | `82:F1F1` | Short-cycle motion. |
| `82:F1F5` | `40 F3` | `82` | `82:F340` | `82:F1F4` | Choose attributes after motion. |
| `82:F211` | `0E F3` | `82` | `82:F30E` | `82:F210` | Long-cycle motion. |
| `81:F635` | `6E 80 82` | encoded | `82:806E` | `81:F634` | Producer camera gate. |
| `81:F643` | `D3 82 82` | encoded | `82:82D3` | `81:F642` | Allocate the linked effect. |
| `82:B638` | `D3 82 82` | encoded | `82:82D3` | `82:B637` | Allocate an unlinked effect. |
| `81:F65A` | `86 90 84` | encoded | `84:9086` | `81:F659` | Advance random state while preserving caller flags. |
| `81:F671` | `86 90 84` | encoded | `84:9086` | `81:F670` | Advance random state while preserving caller flags. |
| `82:B64F` | `86 90 84` | encoded | `84:9086` | `82:B64E` | Advance random state while preserving caller flags. |
| `82:B65C` | `86 90 84` | encoded | `84:9086` | `82:B65B` | Advance random state while preserving caller flags. |
| `82:B668` | `86 90 84` | encoded | `84:9086` | `82:B667` | Advance random state while preserving caller flags. |
| `80:F3FB` | `BD F4` | `80` | `80:F4BD` | `80:D36F` | Family 1 ID $16, word at $80:F3CF + $2C. |
| `80:F4BE` | `83 F4 81` | encoded | `81:F483` | `80:F4BD` | Parent entry. Its active route reaches the +$02 dispatch at $81:F4D0. |
| `81:F4D5` | `DB F4` | `81` | `81:F4DB` | `81:F4D2` | Initial delay and quota setup. |
| `81:F4D7` | `2B F5` | `81` | `81:F52B` | `81:F4D2` | Transition countdown. |
| `81:F4D9` | `43 F5` | `81` | `81:F543` | `81:F4D2` | Active spawn window. |
| `81:F599` | `30 F6` | `81` | `81:F630` | `81:F598` | Attempt a linked spawn at this candidate. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Family 3 ID $21 selects $80:F8F3 + $42. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Long call to actor $21. |
| `82:AE18` | `91 AF` | `82` | `82:AF91` | `82:AE13` | Actor phase two reaches the secondary dispatch. |
| `82:AFD8` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Actor secondary state four. |
| `82:AFDA` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Actor secondary state six. |
| `82:B0B8` | `30 B6` | `82` | `82:B630` | `82:B0B7` | Call the periodic effect producer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DE2B` | `035E2B` | `82:F254`, `82:F24C` | 8 | 4 | 2 + 2 | 32 | Horizontal distance to subtract and signed Y offset to add, in integer pixels. $82:F27D reuses the low distance byte. |
| `86:DE4B` | `035E4B` | `82:F25B`, `82:F260` | 8 | 4 | 2 + 2 | 32 | Initial X and upward rates in subpixels per move. All eight X words are $0100. |
| `86:DE6B` | `035E6B` | `82:F29C`, `82:F2A9` | 8 | 4 | 2 + 2 | 32 | Two columns of independently selected subpixel rates for the timed route. Reading both columns need not select the same row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Normal pass over 31 records at $1928 through $1CE8. Each TCD selects one direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Point D to the current record.
80:D361  16   8   SEP #$30          ; Narrow A and indexes.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero activity byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous high visibility bit.
80:D36B   8   8   LDA $0A           ; Read the local ID.
80:D36D   8   8   ASL A             ; Double in A8.
80:D36E   8   8   TAX               ; Transfer the byte offset.
80:D36F   8   8   JSR ($F3CF,X)     ; Call a bank $80 word from $F3CF.
80:D372   8   8   REP #$21          ; Select wide A and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below $1D08.
80:D37D  16   8   SEP #$30          ; Leave both register widths at eight bits.
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass dispatches only records with activity bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Begin at the same pool head.
80:D385  16   8   TCD               ; Update D.
80:D386  16   8   SEP #$30          ; Select M8/X8.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero is inactive.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Remove visibility bit 7.
80:D392   8   8   LDA $0A           ; Load ID.
80:D394   8   8   ASL A             ; Scale by two.
80:D395   8   8   TAX               ; Transfer the displacement.
80:D396   8   8   JSR ($F3CF,X)     ; Call the same table.
80:D399   8   8   BRA $80:D3A3      ; Proceed to the next slot.
```

### 80:D39B

Positive activity in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip if visibility bit 7 was clear.
80:D39F   8   8   JSL $8280B4       ; Refresh submission without advancing state or timers.
```

### 80:D3A3

Advance through the restricted pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Increment by one record.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop below the exclusive limit.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4D6

ID $1B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D6   8   8   JSL $82F18B       ; Call the controller in bank $82.
80:F4DA   8   8   RTS               ; Return to the active loop.
```

### 82:F18B

Main dispatch with A and indexes narrow.

```asm
; Source    M   X   Instruction       Interpretation
82:F18B   8   8   LDX $01           ; Read the unscaled phase byte.
82:F18D   8   8   JMP ($F190,X)     ; Jump through the bank $82 word table. No local bounds check.
```

### 82:F196

Phase zero seeds common attributes and configures motion only for $80.

```asm
; Source    M   X   Instruction       Interpretation
82:F196   8   8   LDA #$02
82:F198   8   8   STA $01           ; Arm phase two.
82:F19A   8   8   STZ $12           ; Queue offset zero.
82:F19C   8   8   LDA #$25
82:F19E   8   8   STA $11           ; Start attributes at $25.
82:F1A0   8   8   LDA $7F8218
82:F1A4   8   8   STA $18           ; Cache the runtime byte from $7F:8218.
82:F1A6   8   8   LDA $0B
82:F1A8   8   8   CMP #$80
82:F1AA   8   8   BNE $82:F1C6      ; Skip this setup unless the parameter equals $80.
82:F1AC   8   8   LDA #$0F
82:F1AE   8   8   STA $10           ; First half-cycle countdown is 15.
82:F1B0   8   8   STZ $03           ; Start in direction zero.
82:F1B2   8   8   LDA #$50
82:F1B4   8   8   STA $1F           ; Horizontal rate increment magnitude $50.
82:F1B6   8   8   STZ $1E           ; No vertical acceleration.
82:F1B8   8   8   REP #$20
82:F1BA  16   8   LDA #$047D
82:F1BD  16   8   STA $1A           ; Initial signed 8.8 X rate $047D.
82:F1BF  16   8   LDA #$0100
82:F1C2  16   8   STA $1C           ; Initial Y rate $0100, subtracted from Y.
82:F1C4  16   8   SEP #$20
```

### 82:F1C6

All parameters start the same program. Execution continues into the active routing immediately.

```asm
; Source    M   X   Instruction       Interpretation
82:F1C6   8   8   LDA #$1A
82:F1C8   8   8   STA $16           ; Select group $1A.
82:F1CA   8   8   LDA #$03
82:F1CC   8   8   JSL $848F07       ; Start program three.
```

### 82:F1D0

Route nonnegative parameters to the table-driven path.

```asm
; Source    M   X   Instruction       Interpretation
82:F1D0   8   8   LDA $0B
82:F1D2   8   8   BMI $82:F1DB      ; Bit 7 set enters the next test.
82:F1D4   8   8   LDX $02           ; Use +$02 directly as a byte displacement.
82:F1D6   8   8   JSR ($F23E,X)     ; Call initialization or travel.
82:F1D9   8   8   BRA $82:F236      ; Skip the linked probe and camera retirement checks.
```

### 82:F1DB

Separate exact $80 from other negative parameters.

```asm
; Source    M   X   Instruction       Interpretation
82:F1DB   8   8   CMP #$80
82:F1DD   8   8   BEQ $82:F1E6      ; Only $80 dereferences the stored parent.
82:F1DF   8   8   LDX $02           ; Use the even subphase directly.
82:F1E1   8   8   JSR ($F242,X)     ; Call random initialization or timed movement.
82:F1E4   8   8   BRA $82:F236      ; Go to the common program and queue tail.
```

### 82:F1E6

Parameter $80 follows a direct-page pointer saved by its creator.

```asm
; Source    M   X   Instruction       Interpretation
82:F1E6   8   8   REP #$10
82:F1E8   8  16   LDX $0C           ; X16 receives the parent address.
82:F1EA   8  16   LDA $0002,X       ; Read parent +$02 without an activity or ID check.
82:F1ED   8  16   BEQ $82:F1F9      ; Zero takes the alternate path with X16 still active.
82:F1EF   8  16   SEP #$10          ; Restore X8.
82:F1F1   8   8   JSR $F2DC         ; Run the short-cycle helper.
82:F1F4   8   8   JSR $F340         ; Choose attributes from the resulting X rate sign.
82:F1F7   8   8   BRA $82:F213      ; Join the linked origin probe.
```

### 82:F1F9

When parent +$02 is zero, inspect its parameter before running the long cycle.

```asm
; Source    M   X   Instruction       Interpretation
82:F1F9   8  16   LDA $000B,X       ; Fetch parent +$0B.
82:F1FC   8  16   SEP #$10          ; Return to byte indexes.
82:F1FE   8   8   CMP #$EE
82:F200   8   8   BCC $82:F210      ; Unsigned values below $EE keep the previous motion setup.
82:F202   8   8   LDA #$25
82:F204   8   8   STA $11           ; Otherwise restore attribute $25.
82:F206   8   8   LDA #$08
82:F208   8   8   STA $1F           ; Use horizontal acceleration magnitude eight.
82:F20A   8   8   STZ $1A           ; Clear low X velocity.
82:F20C   8   8   STZ $1B           ; Clear high X velocity.
82:F20E   8   8   STZ $12           ; Reset queue offset.
82:F210   8   8   JSR $F30E         ; Use the long-cycle helper without resetting its current timer.
```

### 82:F213

Linked path only. Temporarily use a zero probe offset, then check the camera envelope.

```asm
; Source    M   X   Instruction       Interpretation
82:F213   8   8   REP #$20
82:F215  16   8   LDA $29
82:F217  16   8   PHA               ; Preserve the word at +$29, which aliases the next pool record.
82:F218  16   8   STZ $29           ; Zero both offsets before sampling.
82:F21A  16   8   JSL $8490A0       ; Sample material at the current origin.
82:F21E  16   8   CMP #$000E        ; The comparison is 16-bit and recomputes flags after PLD.
82:F221  16   8   BNE $82:F227      ; Anything except $000E skips the first retirement request.
82:F223  16   8   LDX #$04
82:F225  16   8   STX $01           ; Mark phase four.
82:F227  16   8   PLA
82:F228  16   8   STA $29           ; Restore the saved word on both paths.
82:F22A  16   8   SEP #$20
82:F22C   8   8   JSL $82806E       ; Carry set outside relative X [-64,320) or Y [-64,288).
82:F230   8   8   BCC $82:F236      ; Carry clear keeps the current phase, including any material-triggered request.
82:F232   8   8   LDA #$04
82:F234   8   8   STA $01           ; Also request phase four on camera exit.
```

### 82:F236

All active paths still step their program and request submission, even if marked for retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:F236   8   8   JSL $848EEA       ; Advance the program timer.
82:F23A   8   8   JML $8280B4       ; Tail-call the visibility and queue helper.
```

### 82:F246

Nonnegative parameter, subphase zero. REP #$21 sets M16 and clears carry, X remains narrow.

```asm
; Source    M   X   Instruction       Interpretation
82:F246   8   8   REP #$21
82:F248  16   8   LDX $0B           ; Use the parameter as a raw byte offset, observed at multiples of four.
82:F24A  16   8   LDA $08
82:F24C  16   8   ADC $DE2D,X       ; Add the signed second displacement word to Y.
82:F24F  16   8   STA $08           ; Save displaced Y.
82:F251  16   8   LDA $05
82:F253  16   8   SEC
82:F254  16   8   SBC $DE2B,X       ; Subtract the first displacement word from X.
82:F257  16   8   STA $05           ; Save displaced X.
82:F259  16   8   STA $0C           ; Remember the new X as the travel origin.
82:F25B  16   8   LDA $DE4B,X       ; Read the first rate word at the same offset.
82:F25E  16   8   STA $1A           ; Store horizontal rate.
82:F260  16   8   LDA $DE4D,X       ; Read the paired vertical rate.
82:F263  16   8   STA $1C           ; Store vertical rate.
82:F265  16   8   SEP #$20
82:F267   8   8   LDA #$10
82:F269   8   8   STA $1F           ; Set horizontal increment $10.
82:F26B   8   8   STZ $1E           ; Clear vertical decrement.
82:F26D   8   8   LDA #$02
82:F26F   8   8   STA $02           ; Select travel next time.
82:F271   8   8   RTS
```

### 82:F272

Travel compares only the low byte of the integer X difference before moving.

```asm
; Source    M   X   Instruction       Interpretation
82:F272   8   8   REP #$20
82:F274  16   8   LDA $05
82:F276  16   8   SEC
82:F277  16   8   SBC $0C           ; Subtract the saved origin as a word.
82:F279  16   8   SEP #$20          ; Select A8 before comparing.
82:F27B   8   8   LDX $0B
82:F27D   8   8   CMP $DE2B,X       ; Compare only the low byte of integer X minus the initial X with the low distance byte. The comparison precedes this call’s accelerated movement.
82:F280   8   8   BCC $82:F286      ; Below the threshold skips retirement.
82:F282   8   8   LDA #$04
82:F284   8   8   STA $01           ; Request phase four when at or beyond the distance.
82:F286   8   8   JSL $828195       ; Still add +$1F to horizontal rate and subtract +$1E from vertical rate before integrating.
82:F28A   8   8   JSL $848EEA       ; Advance the program here and again in the common tail.
82:F28E   8   8   RTS
```

### 82:F28F

Random branch takes two independent draws, selecting X and Y from potentially different rows.

```asm
; Source    M   X   Instruction       Interpretation
82:F28F   8   8   LDA #$02
82:F291   8   8   STA $02           ; Set subphase two.
82:F293   8   8   JSL $849086       ; Draw for X.
82:F297   8   8   AND #$1C          ; Mask to byte offsets 0,4,...,$1C.
82:F299   8   8   TAX
82:F29A   8   8   REP #$20
82:F29C  16   8   LDA $DE6B,X       ; Take the signed X speed word from the first effect-local draw masked to $1C.
82:F29F  16   8   STA $1A           ; Store X rate.
82:F2A1  16   8   JSL $849086       ; Draw for Y.
82:F2A5  16   8   AND #$001C        ; Same offset mask in word mode.
82:F2A8  16   8   TAX
82:F2A9  16   8   LDA $DE6D,X       ; Take the signed upward speed from another independently selected row. The two indices can differ.
82:F2AC  16   8   STA $1C           ; Store Y rate.
82:F2AE  16   8   SEP #$20
82:F2B0   8   8   LDA #$3C
82:F2B2   8   8   STA $10           ; Initialize 60 subsequent movement calls.
82:F2B4   8   8   LDA #$10
82:F2B6   8   8   STA $1F           ; Add $10 to X rate.
82:F2B8   8   8   LDA #$10
82:F2BA   8   8   STA $1E           ; Also add $10 to Y rate.
82:F2BC   8   8   RTS
```

### 82:F2BD

Random branch subphase two. The high-byte adjustments follow integration.

```asm
; Source    M   X   Instruction       Interpretation
82:F2BD   8   8   DEC $10           ; Decrement an eight-bit timer.
82:F2BF   8   8   BNE $82:F2C5      ; Nonzero skips the retirement request.
82:F2C1   8   8   LDA #$04
82:F2C3   8   8   STA $01           ; On zero, request phase four but finish this motion.
82:F2C5   8   8   JSL $8281CF       ; Add both acceleration bytes, then add X velocity and subtract Y velocity.
82:F2C9   8   8   LDA $1B
82:F2CB   8   8   BMI $82:F2CF      ; A negative horizontal high byte is retained.
82:F2CD   8   8   STZ $1B           ; Otherwise clear only the high byte, retaining the fraction.
82:F2CF   8   8   LDA #$02
82:F2D1   8   8   CMP $1D           ; Compute the flags of 2 minus the vertical high byte.
82:F2D3   8   8   BPL $82:F2D7      ; Keep the high byte if the wrapped byte result has bit 7 clear.
82:F2D5   8   8   STA $1D           ; Otherwise replace only that high byte with two.
82:F2D7   8   8   RTS
```

### 82:F2D8

Phase four retires on its own dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:F2D8   8   8   JML $828398       ; Clear the activity, phase, auxiliary and visibility words via the direct release service.
```

### 82:F2DC

Short cycle, direction zero. The current half chooses the acceleration even on the toggle call.

```asm
; Source    M   X   Instruction       Interpretation
82:F2DC   8   8   LDX $03
82:F2DE   8   8   BNE $82:F2F7      ; Nonzero direction selects the additive helper.
82:F2E0   8   8   DEC $10           ; Decrement the shared countdown.
82:F2E2   8   8   BNE $82:F2F2      ; Nonzero leaves the velocity seed unchanged.
82:F2E4   8   8   LDA #$0F
82:F2E6   8   8   STA $10           ; Reload 15.
82:F2E8   8   8   INC $03           ; Change direction to one.
82:F2EA   8   8   LDA #$83
82:F2EC   8   8   STA $1A           ; Low byte of -$047D.
82:F2EE   8   8   LDA #$FB
82:F2F0   8   8   STA $1B           ; High byte of -$047D.
82:F2F2   8   8   JSL $828174       ; Subtract +$1F from horizontal rate before integration, including on the reseed call.
82:F2F6   8   8   RTS
```

### 82:F2F7

Short cycle, nonzero direction.

```asm
; Source    M   X   Instruction       Interpretation
82:F2F7   8   8   DEC $10           ; Decrement the countdown.
82:F2F9   8   8   BNE $82:F309      ; Nonzero avoids the toggle.
82:F2FB   8   8   LDA #$0F
82:F2FD   8   8   STA $10           ; Reload 15.
82:F2FF   8   8   STZ $03           ; Reset direction.
82:F301   8   8   LDA #$7D
82:F303   8   8   STA $1A           ; Low byte of +$047D.
82:F305   8   8   LDA #$04
82:F307   8   8   STA $1B           ; High byte of +$047D.
82:F309   8   8   JSL $828195       ; Add +$1F to horizontal rate, then integrate.
82:F30D   8   8   RTS
```

### 82:F30E

Long cycle, direction zero. The first interval can be shorter than the reload.

```asm
; Source    M   X   Instruction       Interpretation
82:F30E   8   8   LDX $03
82:F310   8   8   BNE $82:F329      ; Nonzero direction selects the other half.
82:F312   8   8   DEC $10           ; Decrement the current countdown.
82:F314   8   8   BNE $82:F324      ; Nonzero skips reseeding.
82:F316   8   8   LDA #$39
82:F318   8   8   STA $10           ; Reload $39, decimal 57.
82:F31A   8   8   INC $03           ; Set direction one.
82:F31C   8   8   LDA #$40
82:F31E   8   8   STA $1A           ; Low byte of -$01C0.
82:F320   8   8   LDA #$FE
82:F322   8   8   STA $1B           ; High byte of -$01C0.
82:F324   8   8   JSL $828174       ; Subtract the horizontal step, then integrate.
82:F328   8   8   RTS
```

### 82:F329

Long cycle, nonzero direction.

```asm
; Source    M   X   Instruction       Interpretation
82:F329   8   8   DEC $10           ; Decrement the countdown.
82:F32B   8   8   BNE $82:F33B      ; Nonzero keeps the seed.
82:F32D   8   8   LDA #$39
82:F32F   8   8   STA $10           ; Reload 57.
82:F331   8   8   STZ $03           ; Reset direction.
82:F333   8   8   LDA #$C0
82:F335   8   8   STA $1A           ; Low byte of +$01C0.
82:F337   8   8   LDA #$01
82:F339   8   8   STA $1B           ; High byte of +$01C0.
82:F33B   8   8   JSL $828195       ; Add the horizontal step, then integrate.
82:F33F   8   8   RTS
```

### 82:F340

Short cycle updates attributes after movement.

```asm
; Source    M   X   Instruction       Interpretation
82:F340   8   8   LDA #$25
82:F342   8   8   STA $11           ; Default to $25.
82:F344   8   8   STZ $12           ; Default to queue offset zero.
82:F346   8   8   LDA $1B
82:F348   8   8   BPL $82:F352      ; Keep defaults if the X rate is nonnegative.
82:F34A   8   8   LDA #$05
82:F34C   8   8   STA $11           ; Negative X rate selects $05.
82:F34E   8   8   LDA #$04
82:F350   8   8   STA $12           ; Use queue offset four.
82:F352   8   8   RTS
```

### 81:F630

One producer calls with X16. The camera and quota gate the countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:F630   8  16   LDA $0C
81:F632   8  16   BEQ $81:F68A      ; Zero quota returns.
81:F634   8  16   JSL $82806E       ; Check the current producer position.
81:F638   8  16   BCS $81:F68A      ; Outside does not decrement the timer.
81:F63A   8  16   DEC $03           ; Decrement the attempt delay.
81:F63C   8  16   BNE $81:F68A      ; Nonzero returns.
81:F63E   8  16   LDA #$0F
81:F640   8  16   STA $03           ; Reload 15 before allocation.
81:F642   8  16   JSL $8282D3       ; Find a zero word at $1928 + $20 * slot, returning Z set on success and X16.
```

### 81:F646

Publish the linked $80 variant.

```asm
; Source    M   X   Instruction       Interpretation
81:F646   8  16   BNE $81:F68A      ; Allocation failure costs the interval but preserves quota.
81:F648   8  16   DEC $0C           ; Spend one quota on success.
81:F64A   8  16   INC $0000,X       ; Activate with byte one.
81:F64D   8  16   LDA #$1B
81:F64F   8  16   STA $000A,X       ; Local effect ID $1B.
81:F652   8  16   LDA #$80
81:F654   8  16   STA $000B,X       ; Select parameter $80.
81:F657   8  16   REP #$21
81:F659  16  16   JSL $849086       ; Draw for X.
81:F65D  16  16   AND #$0007
81:F660  16  16   STA $0000         ; Remember an offset from zero to seven.
81:F663  16  16   LDA $05
81:F665  16  16   CLC
81:F666  16  16   ADC #$FFF0
81:F669  16  16   CLC
81:F66A  16  16   ADC $0000
81:F66D  16  16   STA $0005,X       ; Copy producer X minus 16 plus the offset.
81:F670  16  16   JSL $849086       ; Draw for Y.
81:F674  16  16   AND #$003F
81:F677  16  16   STA $0000         ; Remember an offset from zero to 63.
81:F67A  16  16   LDA $08
81:F67C  16  16   CLC
81:F67D  16  16   ADC $0000
81:F680  16  16   CLC
81:F681  16  16   STA $0008,X       ; Copy producer Y plus the offset.
81:F684  16  16   TDC               ; Read the current direct page.
81:F685  16  16   STA $000C,X       ; Store a live parent pointer in the child.
81:F688  16  16   SEP #$20          ; Restore A8 but keep X16.
81:F68A   8  16   RTS               ; Return to the caller.
```

### 82:B630

Second producer limits requests to ticks with the low two bits clear.

```asm
; Source    M   X   Instruction       Interpretation
82:B630   8   8   LDA $0B9C         ; Read global tick.
82:B633   8   8   AND #$03
82:B635   8   8   BNE $82:B67C      ; Skip on any nonzero low pair.
82:B637   8   8   JSL $8282D3       ; Allocate a small effect, widening indexes.
```

### 82:B63B

Publish either the timed random variant or a nonnegative row displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:B63B   8  16   BNE $82:B67A      ; Failure skips publication and restores narrow indexes.
82:B63D   8  16   INC $0000,X       ; Activate the slot.
82:B640   8  16   LDA #$1B
82:B642   8  16   STA $000A,X       ; Set local ID $1B.
82:B645   8  16   LDY #$FFFF        ; Default Y16 to $FFFF.
82:B648   8  16   LDA $02
82:B64A   8  16   CMP #$06
82:B64C   8  16   BEQ $82:B655      ; Producer +$02 equal to six preserves the default.
82:B64E   8  16   JSL $849086       ; Otherwise draw a row.
82:B652   8  16   AND #$1C          ; Choose a multiple of four up to $1C.
82:B654   8  16   TAY
82:B655   8  16   TYA
82:B656   8  16   STA $000B,X       ; Store the low byte, either $FF or a row offset.
82:B659   8  16   REP #$21
82:B65B  16  16   JSL $849086       ; Draw for Y. The random service restores the clear carry from REP #$21.
82:B65F  16  16   AND #$000F
82:B662  16  16   ADC $08
82:B664  16  16   STA $0008,X       ; Publish Y plus zero to 15.
82:B667  16  16   JSL $849086       ; Draw for X.
82:B66B  16  16   AND #$0007
82:B66E  16  16   CLC
82:B66F  16  16   ADC #$FFF4
82:B672  16  16   CLC
82:B673  16  16   ADC $05
82:B675  16  16   STA $0005,X       ; Publish X minus 12 plus zero to seven.
82:B678  16  16   SEP #$20
82:B67A   8  16   SEP #$10          ; Restore X8 after success or failure.
82:B67C   8   8   RTS
```

### 80:F4BD

Family 1 ID $16 is the linked producer.

```asm
; Source    M   X   Instruction       Interpretation
80:F4BD   8   8   JSL $81F483       ; Call the placed parent controller.
80:F4C1   8   8   RTS               ; Return to the effect pass.
```

### 81:F4D0

Parent secondary dispatch after its position and mode gates.

```asm
; Source    M   X   Instruction       Interpretation
81:F4D0   8   8   LDX $02           ; Load the parent selector.
81:F4D2   8   8   JMP ($F4D5,X)     ; Use an even byte offset in the bank $81 table.
```

### 81:F513

Earlier parent setup seeds the first delay and quota.

```asm
; Source    M   X   Instruction       Interpretation
81:F513   8   8   LDA #$25
81:F515   8   8   STA $16           ; Set a separate parent counter.
81:F517   8   8   STZ $17           ; Clear the parent motion selector.
81:F519   8   8   LDA #$01
81:F51B   8   8   STA $03           ; First eligible spawn call reaches zero.
81:F51D   8   8   LDA #$08
81:F51F   8   8   STA $0C           ; Allow eight successful allocations.
81:F521   8   8   REP #$20
81:F523  16   8   LDA #$0049
81:F526  16   8   STA $1C           ; Seed vertical velocity.
81:F528  16   8   STZ $08           ; Clear integer Y before the later row offsets.
81:F52A  16   8   RTL
```

### 81:F52B

Transition into the creator window.

```asm
; Source    M   X   Instruction       Interpretation
81:F52B   8   8   DEC $0B           ; Decrement the parent timer.
81:F52D   8   8   BNE $81:F542      ; Return if nonzero.
81:F52F   8   8   LDA #$01
81:F531   8   8   JSL $848F7D       ; Call the parent program helper.
81:F535   8   8   LDA #$04
81:F537   8   8   STA $02           ; Select phase four.
81:F539   8   8   LDA #$FF
81:F53B   8   8   STA $0B           ; Load the parent timer with $FF.
81:F53D   8   8   LDX #$10
81:F53F   8   8   JSR $F68B         ; Invoke the parent helper with X=$10.
81:F542   8   8   RTL
```

### 81:F543

Active parent phase. An expired timer resets +$02 instead of spawning.

```asm
; Source    M   X   Instruction       Interpretation
81:F543   8   8   LDA $0B9C
81:F546   8   8   AND #$0F
81:F548   8   8   BNE $81:F550      ; Skip the periodic control request unless the low nibble is zero.
81:F54A   8   8   LDA #$75
81:F54C   8   8   JSL $8088CD       ; Issue the periodic driver control call.
81:F550   8   8   JSL $848F52       ; Advance the parent program.
81:F554   8   8   DEC $0B           ; Decrement parent +$0B.
81:F556   8   8   BNE $81:F567      ; Nonzero enters the producer loop.
81:F558   8   8   LDA #$F0
81:F55A   8   8   STA $0B           ; Reload $F0. This exceeds the linked child threshold $EE.
81:F55C   8   8   LDX #$0C
81:F55E   8   8   JSR $F68B         ; Call the parent helper with X=$0C.
81:F561   8   8   STZ $0BC4         ; Clear the shared word low byte at $0BC4.
81:F564   8   8   STZ $02           ; Return parent selector to zero.
81:F566   8   8   RTL
```

### 81:F567

Set up a candidate origin before each attempt. The first offset is 12.

```asm
; Source    M   X   Instruction       Interpretation
81:F567   8   8   REP #$10
81:F569   8  16   LDX $20
81:F56B   8  16   PHX               ; Preserve the previous descriptor.
81:F56C   8  16   LDX #$DE03
81:F56F   8  16   STX $20           ; Set the descriptor base.
81:F571   8  16   LDX $08
81:F573   8  16   STX $18           ; Save integer Y.
81:F575   8  16   LDY #$000C        ; Y16 starts at row three.
81:F578   8  16   REP #$21
81:F57A  16  16   STY $0000         ; Save the row offset.
81:F57D  16  16   LDA $18
81:F57F  16  16   STA $08           ; Restore original Y.
81:F581  16  16   LDA #$DE03
81:F584  16  16   ADC $0000
81:F587  16  16   STA $20           ; Install the descriptor at base plus offset.
81:F589  16  16   LDA $DE13,Y       ; Read absolute X from the first word of the row.
81:F58C  16  16   STA $05           ; Set candidate X.
81:F58E  16  16   LDA $DE15,Y       ; Read the row Y displacement.
81:F591  16  16   CLC
81:F592  16  16   ADC $08
81:F594  16  16   STA $08           ; Set adjusted Y.
81:F596  16  16   SEP #$20
81:F598   8  16   JSR $F630         ; Try the linked spawn with A8 and X16 before testing contact.
```

### 80:D556

Separate actor dispatcher for the unlinked producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read the actor ID.
80:D558   8   8   ASL A             ; Double the byte.
80:D559   8   8   TAX               ; Select the slot.
80:D55A   8   8   JMP ($F8F3,X)     ; Use the actor table in bank $80.
```

### 80:FA6C

Family 3 ID $21 supplies the other two variants.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; Call its controller.
80:FA70   8   8   RTS               ; Return to the actor loop.
```

### 82:AE11

Actor $21 main dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01           ; Load main phase.
82:AE13   8   8   JMP ($AE16,X)     ; Use the even phase as an offset.
```

### 82:AF97

Active actor routes through its secondary table.

```asm
; Source    M   X   Instruction       Interpretation
82:AF97   8   8   LDX $02           ; Load +$02.
82:AF99   8   8   JSR ($AFD4,X)     ; Offsets four and six share the same handler.
```

### 82:B07B

Producer branch at the start of the shared handler.

```asm
; Source    M   X   Instruction       Interpretation
82:B07B   8   8   LDX $03
82:B07D   8   8   BNE $82:B0B5      ; Nonzero +$03 enters the recurring path.
82:B07F   8   8   INC $03           ; Otherwise begin one-time setup before a later update.
```

### 82:B0B5

Recurring actor call site.

```asm
; Source    M   X   Instruction       Interpretation
82:B0B5   8   8   STZ $2C           ; Clear the local byte at +$2C.
82:B0B7   8   8   JSR $B630         ; Try the unlinked producer before continuing the actor logic.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/native_x1_stage01_columns.py`
- `docs/bosses/X1.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp.Enemies.X1/Roster.cs`

## Open questions

- test_x1_anglerge fixes player position and the camera after the crossing. It applies the selected object metadata and holds $1F19=1 during the ordered sweeps. It omits player control, room streaming and freeze arbitration. Directed body-only trials vary the seed immediately before a scheduled request. They cover all eight aligned offsets, without claiming bounds enforcement for arbitrary bytes supplied by another producer.
- The row path consumes three draws before the effect runs. The negative timed path takes two for position and two more in the child. Starting from $4321 gives effect indices $1C and $04. Failure at $82:B63B consumes no draws on either route and a free slot on the next call waits for the next eligible clock. The timed child moves on 60 subsequent calls including the one marking phase four. Acceleration applies before motion. At an upward rate reaching $0300 the high byte alone drops to $02 after the move. The tested launches keep negative X rates throughout.
- The forced active column in native_x1_stage01_columns supplies a real $80 child. Its first call restores both bytes at +$29/+2A across $84:90A0, even though those addresses belong to another slot. Replacing its owner with an inactive, unrelated ID leaves the same short oscillation when +$02 stays nonzero. With +$02 zero, +$0B=$ED versus $EE changes the first X rate from +1069 to -8. These stale-owner controls establish a missing guard, not a natural reuse timeline.
- The three complete numeric tables and the following 16-byte pair for $20 have no byte-identical copies in X2 or X3. This checks representation only. The inspected X1 creation paths lack the Anglerge factory recorded in docs/bosses/X1.md. No managed child chronology or full-room parity is inferred.
