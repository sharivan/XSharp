# X2 — Type one $3A effects produced by body $4C and its projectile $24

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The placement index contains no type one ID $3A. Both creation routes use the same helper at $29:920F. Body $4C can request variant zero on odd global ticks after moving. Its projectile $24 requests variant two before moving. The first variant submits on local countdown values 4, 2 and 0. The second submits only on global even ticks during three eligible visits. A failed allocation suppresses every write inside the helper, but the body still stores the sequence through the returned X. With all forty slots occupied, the allocator exits at $1D18 and that store addresses $1D32, also the second type two slot ID. This is a conditional static result.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene effect at $1818 + $20*n | +$00 | 2 | Activity and lifecycle form the allocator free word. Both producers increment a free low byte to one, so these instances bypass controller execution on the positive path of the alternate pass. | `00:DA9C`, `29:9218`, `80:D039`, `02:E8BD`, `02:E907` |
| Scene effect | +$0A | 1 | ID $3A. Both scanners use $F653 + $74, separate from the body and projectile IDs. | `29:921D`, `80:D018`, `80:D03F` |
| Scene effect | +$0B | 1 | Even variant offset. Caller scratch $0000 supplies zero from the body and two from its projectile. | `29:908D`, `29:C9CF`, `29:9223`, `02:E8A9` |
| Scene effect | +$05 and +$08 | 2 | Two integer coordinate words. Both callers supply zero offsets, so the effect copies a post-movement body position or a pre-movement projectile position. There is no retained parent link in these writes. | `29:923C`, `29:9245`, `29:9080`, `29:C9E6` |
| Scene effect | +$11 | 1 | Producer copies current attributes. On setup preserve only bits seven and six before OR with $7F8370. | `29:9229`, `02:E8C7`, `02:E8CD`, `02:E917` |
| Scene effect | +$12 | 1 | Even queue byte offset initially two. Variant zero increments by two on each odd countdown value and submits on even values. Variant two increments and submits together on even global ticks. | `02:E8D5`, `02:E8EF`, `02:E8F1`, `02:E93E`, `02:E940`, `00:D886` |
| Scene effect | +$16 | 1 | Sheet $63. Each variant invokes the sequence initializer once. No separate per-visit sequence advance occurs in either effect loop. | `02:E8D9`, `02:E923`, `02:E8DD`, `02:E927` |
| Scene effect | +$1A | 1 | Variant zero takes a direction-dependent sequence from the body. Variant two ignores this byte and selects five. | `29:90AD`, `02:E8DB`, `02:E925` |
| Scene effect | +$1C | 1 | Variant zero spends six through zero, releasing on the seventh decrement. Variant two spends four through zero and releases on the fourth decrement. | `02:E8E3`, `02:E8E5`, `02:E8E7`, `02:E92D`, `02:E92F`, `02:E931` |
| Low memory | $0000 | 7 | Scratch byte zero is the variant offset. Words at two and four are signed X and Y additions. Byte six carries the source attributes. The 16-bit BIT on +$10 tests bit six of source +$11 for horizontal negation. | `29:9220`, `29:9226`, `29:922E`, `29:9231`, `29:9242` |
| Low memory | $09CC | 1 | Clock parity selects odd ticks for variant-zero production, then even ticks for variant-two queue submission. No global parity test occurs in variant zero after it spawns. | `29:9084`, `29:9089`, `02:E937`, `02:E93C` |
| Low memory | $1D32 | 1 | If all forty effect slots are occupied, X exits at $1D18. The first producer still stores to X + $1A. This address is also the ID byte of type two slot number one, counting from zero. A possible alias, with no observation of actual saturation or a live second slot. | `00:DAA7`, `29:9248`, `29:90AD`, `00:DACD`, `00:DAD7` |
| Body $4C | +$33 | 1 | Direction, initialized to four. The first sweep decrements modulo 32. The sequence lookup rounds down to the even byte offset. A separate offset pair positions the projectile. | `29:8FF0`, `29:9058`, `29:90A7`, `29:91C9`, `29:920A` |
| Body $4C | +$39 | 2 | Initially separate interval index and delay. The first emitting step clears both and increments the low byte, then spends the resulting word. Timer zero attempts a projectile even on a tick that skipped the effect. | `29:9043`, `29:9051`, `29:907A`, `29:907E`, `29:90B4`, `29:90BA` |
| ROM data bank $06 | $D689 | 32 | Sixteen pairs of sequence number and facing mask indexed by the even part of the direction byte. Selectors range from $0B to $13. The body and its effect share the selector column. | `29:90AA`, `29:9252`, `29:9260` |
| Projectile $24 | +$37 | 1 | Initial delay twenty. The first decrement occurs on setup. The transition requires a negative result so the emission phase starts on the following visit, number 22. | `29:C9A6`, `29:C9A8`, `29:C9AA`, `29:C9AE` |
| Projectile $24 | +$39 | 1 | Four collision budget. Vertical collision bits take priority over horizontal bits and each visit spends at most one count. | `29:C9B4`, `29:C9F2`, `29:CA00`, `29:CA18` |
| Submission queues | $07C0, $0800, $0840 | 2 | At offsets four, six and eight the position service appends a direct-page word if the counter is below 32. Failing a camera or queue test does not restore the countdown or offset. | `00:D8E6`, `00:D8FB`, `00:D910` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6C7` | `F9 F7` | `80` | `80:F7F9` | `80:D01C` | Program-bank word at $F653 plus twice ID $3A. Dispatch at $80D01C uses the $80 mirror. |
| `80:F6C7` | `F9 F7` | `80` | `80:F7F9` | `80:D043` | Program-bank word at $F653 plus twice ID $3A. Dispatch at $80D043 uses the $80 mirror. |
| `02:E8AE` | `B2 E8` | `02` | `02:E8B2` | `02:E8AB` | Byte offset $00. Variant zero dispatch. |
| `02:E8B0` | `FC E8` | `02` | `02:E8FC` | `02:E8AB` | Byte offset $02. Variant two dispatch. |
| `02:E8B7` | `BB E8` | `02` | `02:E8BB` | `02:E8B4` | Byte offset $00. Initialize variant zero, then spend the first count immediately. |
| `02:E8B9` | `E5 E8` | `02` | `02:E8E5` | `02:E8B4` | Byte offset $02. Use the countdown parity for variant zero. |
| `02:E901` | `05 E9` | `02` | `02:E905` | `02:E8FE` | Byte offset $00. Initialize variant two. |
| `02:E903` | `2F E9` | `02` | `02:E92F` | `02:E8FE` | Byte offset $02. Use zero as the terminal count. |
| `80:FC26` | `D6 FD` | `80` | `80:FDD6` | `80:D225` | Type three ID $4C in the program-bank body table. |
| `80:FA7F` | `4C FB` | `80` | `80:FB4C` | `80:D1BE` | Projectile ID $24 indexes the $FA37 table. |
| `29:9014` | `18 90` | `29` | `29:9018` | `29:8FFA` | Byte offset $00. Dispatch the initial movement phases. |
| `29:9016` | `6B 90` | `29` | `29:906B` | `29:8FFA` | Byte offset $02. Dispatch a step that can produce effects or projectiles. |
| `29:901D` | `21 90` | `29` | `29:9021` | `29:901A` | Byte offset $00. Place the producer and read the next movement interval. |
| `29:901F` | `3F 90` | `29` | `29:903F` | `29:901A` | Byte offset $02. Continue at a shared instruction in this routine. |
| `29:C960` | `62 C9` | `29` | `29:C962` | `29:C95D` | Byte offset $00. Select projectile lifecycle. |
| `29:C967` | `6D C9` | `29` | `29:C96D` | `29:C964` | Byte offset $00. Initialize the second producer. |
| `29:C969` | `A8 C9` | `29` | `29:C9A8` | `29:C964` | Byte offset $02. Wait through zero before selecting the emission phase. |
| `29:C96B` | `CD C9` | `29` | `29:C9CD` | `29:C964` | Byte offset $04. Request effect variant two on each moving projectile visit. |
| `29:90AB` | `89 D6` | `06` | `06:D689` | `29:90AA` | Absolute indexed base of sixteen two-byte direction rows in normal DBR $06. |
| `29:9253` | `89 D6` | `06` | `06:D689` | `29:9252` | The body reads the same sequence column. |
| `29:8FC8` | `CE 8F` | `29` | `29:8FCE` | `29:8FC5` | Byte offset $00. Initialize the first producer. |
| `29:8FCA` | `F4 8F` | `29` | `29:8FF4` | `29:8FC5` | Byte offset $02. Run the current producer step before checking the exit signal. |
| `29:8FCC` | `61 91` | `29` | `29:9161` | `29:8FC5` | Byte offset $04. Body exit entry. |
| `29:9070` | `76 90` | `29` | `29:9076` | `29:906D` | Byte offset $00. Seed a one-visit word countdown. |
| `29:9072` | `80 90` | `29` | `29:9080` | `29:906D` | Byte offset $02. Move the body before requesting the first effect variant. |
| `29:9074` | `CA 90` | `29` | `29:90CA` | `29:906D` | Byte offset $04. Delay selection of the next target. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue offset 4 used by the effects. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Queue offset 6 used by the effects. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Queue offset 8 used by the effects. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Check the submission window. |
| `80:F7FA` | `A9 E8 02` | encoded | `02:E8A9` | `80:F7F9` | Select a type one ID $3A variant. |
| `02:E8F5` | `59 D8 00` | encoded | `00:D859` | `02:E8F4` | Check the submission window. |
| `02:E8F9` | `5C DB 00` | encoded | `00:DB5C` | `02:E8F8` | Release the effect. |
| `02:E934` | `5C DB 00` | encoded | `00:DB5C` | `02:E933` | Release the effect. |
| `02:E943` | `59 D8 00` | encoded | `00:D859` | `02:E942` | Check the submission window. |
| `29:9213` | `97 DA 00` | encoded | `00:DA97` | `29:9212` | Allocate a type one slot. |
| `29:90BB` | `AB 91` | `29` | `29:91AB` | `29:90BA` | Request a separate projectile on timer expiry. |
| `80:FDD7` | `C3 8F 29` | encoded | `29:8FC3` | `80:FDD6` | Dispatch body $4C. |
| `29:9011` | `59 D8 00` | encoded | `00:D859` | `29:9010` | Check the submission window. |
| `29:9034` | `4A 92` | `29` | `29:924A` | `29:9033` | Resolve the body sequence and facing from the same direction row. |
| `29:9037` | `98 92` | `29` | `29:9298` | `29:9036` | Convert the body direction to velocity. |
| `29:9061` | `4A 92` | `29` | `29:924A` | `29:9060` | Resolve the body sequence and facing from the same direction row. |
| `29:9064` | `98 92` | `29` | `29:9298` | `29:9063` | Convert the body direction to velocity. |
| `29:90A0` | `0F 92` | `29` | `29:920F` | `29:909F` | Request a shared type one effect while preserving the caller flags. |
| `80:FB4D` | `5B C9 29` | encoded | `29:C95B` | `80:FB4C` | Select projectile subtype. |
| `29:C9B7` | `32 CA` | `29` | `29:CA32` | `29:C9B6` | Set initial projectile velocity from the direction supplied by the body. |
| `29:C9CA` | `59 D8 00` | encoded | `00:D859` | `29:C9C9` | Check the submission window. |
| `29:C9E2` | `0F 92` | `29` | `29:920F` | `29:C9E1` | Request a shared type one effect while preserving the caller flags. |
| `29:CA2B` | `59 D8 00` | encoded | `00:D859` | `29:CA2A` | Check the submission window. |
| `29:90CF` | `5C 91` | `29` | `29:915C` | `29:90CE` | Shared helper. |
| `29:911F` | `4A 92` | `29` | `29:924A` | `29:911E` | Resolve the body sequence and facing from the same direction row. |
| `29:916E` | `59 D8 00` | encoded | `00:D859` | `29:916D` | Check the submission window. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Scan forty type one slots in the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Begin at $1818.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Enter the controller in byte mode.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip inactive slots.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit seven of +$0E before dispatch.
80:D018   8   8   LDA $0A           ; Double the slot ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Call the program-bank word at $F653 plus twice ID.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Advance by $20 bytes.
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Repeat below $1D18.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Alternate type one pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip an empty slot.
80:D039   8   8   BPL $80:D048      ; A positive activation byte bypasses controller execution.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E           ; Clear bit seven for negative active entries.
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Select the same type one table.
80:D046   8   8   BRA $80:D050      ; Continue the scan.
```

### 80:D048

Alternate handling for positive activation bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Skip the queue call if status bit seven is clear.
80:D04C   8   8   JSL $00D859       ; Only resubmit the position, with no lifetime decrement.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Advance by $20 bytes.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F7F9

Family table $F653, ID $3A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $02E8A9       ; Long call into bank $02.
80:F7FD   8   8   RTS               ; Return to the scanner via its original near call.
```

### 02:E8A9

Select a type one ID $3A variant.

```asm
; Source    M   X   Instruction       Interpretation
02:E8A9   8   8   LDX $0B
02:E8AB   8   8   JMP ($E8AE,X)     ; +$0B is already a byte offset. Values zero and two select distinct timers.
```

### 02:E8B2

Variant zero dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E8B2   8   8   LDX $01
02:E8B4   8   8   JMP ($E8B7,X)     ; +$01 selects initialization or countdown.
```

### 02:E8BB

Initialize variant zero, then spend the first count immediately.

```asm
; Source    M   X   Instruction       Interpretation
02:E8BB   8   8   LDA #$02
02:E8BD   8   8   STA $01           ; Select lifecycle two.
02:E8BF   8   8   LDA $7F8270
02:E8C3   8   8   STA $18           ; Apply the runtime byte from $7F8270.
02:E8C5   8   8   LDA $11
02:E8C7   8   8   AND #$C0          ; Preserve only the upper two bits of incoming +$11.
02:E8C9   8   8   ORA $7F8370
02:E8CD   8   8   STA $11           ; Merge $7F8370.
02:E8CF   8   8   LDA #$70
02:E8D1   8   8   STA $10
02:E8D3   8   8   LDA #$02
02:E8D5   8   8   STA $12           ; Seed queue offset two.
02:E8D7   8   8   LDA #$63
02:E8D9   8   8   STA $16           ; Select sheet $63.
02:E8DB   8   8   LDA $1A           ; Read the selector supplied in +$1A.
02:E8DD   8   8   JSL $08C690       ; Start the sequence once.
02:E8E1   8   8   LDA #$06
02:E8E3   8   8   STA $1C           ; Seed six and fall into the countdown.
```

### 02:E8E5

Use the countdown parity for variant zero.

```asm
; Source    M   X   Instruction       Interpretation
02:E8E5   8   8   DEC $1C
02:E8E7   8   8   BMI $02:E8F8      ; Only a negative result releases. Zero is still processed.
02:E8E9   8   8   LDA $1C
02:E8EB   8   8   AND #$01
02:E8ED   8   8   BEQ $02:E8F4      ; Even results 4, 2 and 0 submit at offsets 4, 6 and 8.
02:E8EF   8   8   INC $12           ; Odd results 5, 3 and 1 add two without submission.
02:E8F1   8   8   INC $12
02:E8F3   8   8   RTL
```

### 02:E8F4

Submit variant zero.

```asm
; Source    M   X   Instruction       Interpretation
02:E8F4   8   8   JML $00D859       ; Position and queue service decides final admission.
```

### 02:E8F8

Release variant zero on its seventh visit.

```asm
; Source    M   X   Instruction       Interpretation
02:E8F8   8   8   JML $00DB5C       ; The countdown has wrapped from zero to $FF.
```

### 02:E8FC

Variant two dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:E8FC   8   8   LDX $01
02:E8FE   8   8   JMP ($E901,X)     ; +$01 again selects initialization or countdown.
```

### 02:E905

Initialize variant two.

```asm
; Source    M   X   Instruction       Interpretation
02:E905   8   8   LDA #$02
02:E907   8   8   STA $01           ; Select lifecycle two.
02:E909   8   8   LDA $7F8270
02:E90D   8   8   STA $18
02:E90F   8   8   LDA $11
02:E911   8   8   AND #$C0          ; Preserve incoming high bits as for variant zero.
02:E913   8   8   ORA $7F8370
02:E917   8   8   STA $11
02:E919   8   8   LDA #$70
02:E91B   8   8   STA $10
02:E91D   8   8   LDA #$02
02:E91F   8   8   STA $12           ; Start with offset two.
02:E921   8   8   LDA #$63
02:E923   8   8   STA $16           ; Select the same sheet.
02:E925   8   8   LDA #$05
02:E927   8   8   JSL $08C690       ; Use constant sequence five instead of the per-slot selector.
02:E92B   8   8   LDA #$04
02:E92D   8   8   STA $1C           ; Seed four and fall into the countdown.
```

### 02:E92F

Use zero as the terminal count.

```asm
; Source    M   X   Instruction       Interpretation
02:E92F   8   8   DEC $1C
02:E931   8   8   BNE $02:E937      ; Only results 3, 2 and 1 test the clock.
02:E933   8   8   JML $00DB5C       ; Release immediately on visit four.
```

### 02:E937

Variant two uses global clock parity.

```asm
; Source    M   X   Instruction       Interpretation
02:E937   8   8   LDA $09CC         ; Read the global clock byte.
02:E93A   8   8   AND #$01
02:E93C   8   8   BNE $02:E946      ; Odd clock values return without changing the offset.
02:E93E   8   8   INC $12           ; On even clock values add two before submission.
02:E940   8   8   INC $12
02:E942   8   8   JML $00D859       ; Queue on the same visit as the increment.
```

### 02:E946

Odd clock exit.

```asm
; Source    M   X   Instruction       Interpretation
02:E946   8   8   RTL               ; Return without submission.
```

### 00:DA97

Allocate a type one slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Require the combined activity and lifecycle word to be zero.
00:DA9F  16  16   BEQ $00:DAFF      ; Return success through the zero-flag stub.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Search until $1D18 exclusive.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one on exhaustion with 16-bit indexes.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set the zero flag, return to byte A and retain 16-bit indexes.
00:DB01   8  16   RTL
```

### 00:DB5C

Release the effect.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear activity and lifecycle.
00:DB60  16   8   STZ $02           ; Clear the phase word.
00:DB62  16   8   STZ $0E           ; Clear the status word. This does not reset +$1A.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:D859

Check the submission window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Compare unsigned X minus camera X plus 32 with 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Compare unsigned Y minus camera Y plus 16 with 256.
00:D877  16   8   BCC $00:D87E      ; Submit only when both tests succeed.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Otherwise clear status and return.
00:D87D   8   8   RTL
```

### 00:D87E

Select the queue by +$12.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark accepted status $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Load the queue offset.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A          ; Negative values fall back to offset ten.
00:D88C   8   8   JMP ($D88F,X)     ; Use the byte as an offset in the program-bank word table.
```

### 29:920F

Request a shared type one effect while preserving the caller flags.

```asm
; Source    M   X   Instruction       Interpretation
29:920F   8  16   PHP               ; Save flags including widths.
29:9210   8  16   SEP #$20
29:9212   8  16   JSL $00DA97       ; Call the forty-slot allocator. It returns byte A and 16-bit X.
```

### 29:9216

Seed ID $3A from caller scratch and position.

```asm
; Source    M   X   Instruction       Interpretation
29:9216   8  16   BNE $29:9248      ; A failed allocation bypasses every slot write inside this helper.
29:9218   8  16   INC $0000,X       ; Occupy the free slot.
29:921B   8  16   LDA #$3A
29:921D   8  16   STA $000A,X       ; Use ID $3A.
29:9220   8  16   LDA $0000
29:9223   8  16   STA $000B,X       ; Copy the even variant offset.
29:9226   8  16   LDA $0006
29:9229   8  16   STA $0011,X       ; Copy caller attributes.
29:922C   8  16   REP #$20
29:922E  16  16   LDA $0002
29:9231  16  16   BIT $10           ; BIT in word mode reads the high bit-six flag from +$11.
29:9233  16  16   BVC $29:9239
29:9235  16  16   EOR #$FFFF        ; Negate the horizontal displacement when mirrored.
29:9238  16  16   INC A
29:9239  16  16   CLC
29:923A  16  16   ADC $05
29:923C  16  16   STA $0005,X       ; Store integer X after applying the signed displacement.
29:923F  16  16   LDA $08
29:9241  16  16   CLC
29:9242  16  16   ADC $0004
29:9245  16  16   STA $0008,X       ; Store integer Y after adding its independent displacement.
```

### 29:9248

Restore caller flags on both paths.

```asm
; Source    M   X   Instruction       Interpretation
29:9248  16  16   PLP               ; The success path arrives in M16 and failure arrives in M8. PLP restores the caller state, so the allocator zero flag is not returned.
```

### 29:9249

Return the resulting index in X.

```asm
; Source    M   X   Instruction       Interpretation
29:9249   8  16   RTS               ; Both reviewed callers use word indexes around this helper.
```

### 29:90A2

Read the per-effect selector and advance the parent timer.

```asm
; Source    M   X   Instruction       Interpretation
29:90A2   8  16   LDA #$00          ; No condition tests the allocation result before this sequence.
29:90A4   8  16   XBA
29:90A5   8  16   LDA $33
29:90A7   8  16   AND #$FE          ; Mask off bit zero of +$33 and use the even offset in Y.
29:90A9   8  16   TAY
29:90AA   8  16   LDA $D689,Y       ; Read the one-byte sequence selector in the normal data bank.
29:90AD   8  16   STA $001A,X       ; Write through the returned X even on exhaustion. At X=$1D18 the destination is $1D32.
29:90B0   8  16   SEP #$10
29:90B2   8   8   REP #$20
29:90B4  16   8   DEC $39           ; Spend one unit of the word timer.
29:90B6  16   8   SEP #$20
29:90B8   8   8   BNE $29:90C5
29:90BA   8   8   JSR $91AB         ; At zero try to spawn projectile $24.
29:90BD   8   8   LDA #$30
29:90BF   8   8   STA $39           ; Reload the low byte with 48.
29:90C1   8   8   LDA #$04
29:90C3   8   8   STA $03           ; Select the next step.
29:90C5   8   8   JSL $08C673
29:90C9   8   8   RTS
```

### 29:C9E4

Continue projectile motion after the second producer.

```asm
; Source    M   X   Instruction       Interpretation
29:C9E4   8  16   SEP #$10          ; Unlike the other producer this path does not write the returned slot.
29:C9E6   8   8   JSL $00D9AF       ; Move after the effect has copied the current coordinates.
29:C9EA   8   8   JSL $08CD5E       ; Check collision.
29:C9EE   8   8   LDA $2B
29:C9F0   8   8   AND #$0C
29:C9F2   8   8   BEQ $29:CA06      ; Test the vertical pair of bits first.
29:C9F4   8   8   REP #$20
29:C9F6  16   8   LDA $1C
29:C9F8  16   8   EOR #$FFFF
29:C9FB  16   8   INC A
29:C9FC  16   8   STA $1C           ; Reverse the vertical velocity word.
29:C9FE  16   8   SEP #$20
29:CA00   8   8   DEC $39           ; Spend one count from the collision budget.
29:CA02   8   8   BEQ $29:CA2E
29:CA04   8   8   BRA $29:CA1C
```

### 80:D211

Type three body dispatch for the first producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double the body ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $4C indexes word $FC26.
```

### 80:FDD6

Body ID $4C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDD6   8   8   JSL $298FC3       ; Invoke the bank $29 body controller.
80:FDDA   8   8   RTS
```

### 29:8FC3

Dispatch body $4C.

```asm
; Source    M   X   Instruction       Interpretation
29:8FC3   8   8   LDX $01
29:8FC5   8   8   JMP ($8FC8,X)     ; Offsets zero and two reach setup and active behavior. Exit offset four has its own path.
```

### 29:8FCE

Initialize the first producer.

```asm
; Source    M   X   Instruction       Interpretation
29:8FCE   8   8   JSL $00DA22       ; The shared setup selects active lifecycle two.
29:8FD2   8   8   LDA $11
29:8FD4   8   8   AND #$0E
29:8FD6   8   8   STA $38
29:8FD8   8   8   LDA #$7F
29:8FDA   8   8   STA $27
29:8FDC   8   8   LDA #$02
29:8FDE   8   8   STA $26
29:8FE0   8   8   LDA #$02
29:8FE2   8   8   STA $12
29:8FE4   8   8   STZ $28
29:8FE6   8   8   REP #$20
29:8FE8  16   8   LDA #$D664
29:8FEB  16   8   STA $20
29:8FED  16   8   LDA #$0004
29:8FF0  16   8   STA $33           ; Set the direction word to four initially.
29:8FF2  16   8   SEP #$20
```

### 29:8FF4

Run the current producer step before checking the exit signal.

```asm
; Source    M   X   Instruction       Interpretation
29:8FF4   8   8   LDA $38
29:8FF6   8   8   TSB $11
29:8FF8   8   8   LDX $02
29:8FFA   8   8   JSR ($9014,X)     ; +$02 selects a nested step.
29:8FFD   8   8   LDA $1F53
29:9000   8   8   BEQ $29:9008      ; A nonzero $1F53 selects lifecycle four after the step.
29:9002   8   8   LDA #$04
29:9004   8   8   STA $01
29:9006   8   8   STZ $02
29:9008   8   8   JSL $08D752       ; Continue through contact and weapon responses.
29:900C   8   8   JSL $08D79A
29:9010   8   8   JML $00D859
```

### 29:9018

Dispatch the initial movement phases.

```asm
; Source    M   X   Instruction       Interpretation
29:9018   8   8   LDX $03
29:901A   8   8   JMP ($901D,X)     ; +$03 selects setup or timer update.
```

### 29:9021

Place the producer and read the next movement interval.

```asm
; Source    M   X   Instruction       Interpretation
29:9021   8   8   LDA #$02
29:9023   8   8   STA $03
29:9025   8   8   REP #$20
29:9027  16   8   LDA #$0BB0
29:902A  16   8   STA $05           ; Set X to $0BB0.
29:902C  16   8   LDA #$038C
29:902F  16   8   STA $08           ; Set Y to $038C.
29:9031  16   8   SEP #$20
29:9033   8   8   JSR $924A
29:9036   8   8   JSR $9298
29:9039   8   8   STZ $39
29:903B   8   8   STZ $3A
29:903D   8   8   INC $3A           ; Seed one so the next decrement immediately expires.
29:903F   8   8   DEC $3A
29:9041   8   8   BNE $29:905C
29:9043   8   8   LDX $39
29:9045   8   8   LDA $D66E,X       ; Read a byte delay in normal DBR $06.
29:9048   8   8   BPL $29:9051      ; A nonnegative value continues movement.
29:904A   8   8   LDA #$02
29:904C   8   8   STA $02           ; The negative sentinel selects the second producer step.
29:904E   8   8   STZ $03           ; Reset its nested state.
29:9050   8   8   RTS
```

### 29:9051

Update the direction and move.

```asm
; Source    M   X   Instruction       Interpretation
29:9051   8   8   STA $3A
29:9053   8   8   INC $39           ; Advance the interval index.
29:9055   8   8   LDA $33
29:9057   8   8   DEC A
29:9058   8   8   AND #$1F          ; Decrement the direction modulo 32.
29:905A   8   8   STA $33
29:905C   8   8   JSL $00D9AF
29:9060   8   8   JSR $924A         ; Recompute the sequence and facing.
29:9063   8   8   JSR $9298         ; Recompute motion.
29:9066   8   8   JSL $08C673
29:906A   8   8   RTS
```

### 29:906B

Dispatch a step that can produce effects or projectiles.

```asm
; Source    M   X   Instruction       Interpretation
29:906B   8   8   LDX $03
29:906D   8   8   JMP ($9070,X)     ; +$03 offsets zero, two and four select three distinct entries.
```

### 29:9076

Seed a one-visit word countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:9076   8   8   LDA #$04
29:9078   8   8   STA $03           ; Select offset four for the subsequent phase.
29:907A   8   8   STZ $39
29:907C   8   8   STZ $3A
29:907E   8   8   INC $39           ; The following fallthrough reaches the effect path directly.
```

### 29:9080

Move the body before requesting the first effect variant.

```asm
; Source    M   X   Instruction       Interpretation
29:9080   8   8   JSL $00D9AF       ; Apply velocity before capturing coordinates.
29:9084   8   8   LDA $09CC
29:9087   8   8   AND #$01
29:9089   8   8   BEQ $29:90B2      ; Even clock values skip the attempt and continue at the timer.
29:908B   8   8   REP #$10
29:908D   8  16   STZ $0000         ; Use variant zero.
29:9090   8  16   REP #$20
29:9092  16  16   STZ $0002         ; Clear both displacement words.
29:9095  16  16   STZ $0004
29:9098  16  16   SEP #$20
29:909A   8  16   LDA $11
29:909C   8  16   STA $0006         ; Pass current attributes.
29:909F   8  16   JSR $920F         ; Request a type one slot with 16-bit indexes.
```

### 29:91AB

Request a separate projectile on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
29:91AB   8   8   PHP
29:91AC   8   8   SEP #$20
29:91AE   8   8   JSL $00DB1C       ; The projectile allocator leaves X at word width.
```

### 29:91B2

Initialize projectile $24 as a second producer.

```asm
; Source    M   X   Instruction       Interpretation
29:91B2   8  16   BNE $29:920D      ; A full projectile pool skips initialization.
29:91B4   8  16   INC $0000,X
29:91B7   8  16   LDA #$24
29:91B9   8  16   STA $000A,X       ; Write ID $24.
29:91BC   8  16   STZ $000B,X       ; Select subtype zero.
29:91BF   8  16   LDA $11
29:91C1   8  16   STA $0011,X
29:91C4   8  16   LDA #$00
29:91C6   8  16   XBA
29:91C7   8  16   LDA $33
29:91C9   8  16   AND #$1E          ; Limit the index to even offsets zero through thirty.
29:91CB   8  16   TAY
29:91CC   8  16   LDA $D6A9,Y       ; Read and sign-extend the X displacement.
29:91CF   8  16   STA $0002
29:91D2   8  16   STZ $0003
29:91D5   8  16   BIT $0002
29:91D8   8  16   BPL $29:91DF
29:91DA   8  16   LDA #$FF
29:91DC   8  16   STA $0003
29:91DF   8  16   LDA $D6AA,Y       ; Read and sign-extend the Y displacement.
29:91E2   8  16   STA $0004
29:91E5   8  16   STZ $0005
29:91E8   8  16   BIT $0004
29:91EB   8  16   BPL $29:91F2
29:91ED   8  16   LDA #$FF
29:91EF   8  16   STA $0005
29:91F2   8  16   REP #$20
29:91F4  16  16   LDA $05
29:91F6  16  16   CLC
29:91F7  16  16   ADC $0002
29:91FA  16  16   STA $0005,X       ; Apply the displacement to parent X.
29:91FD  16  16   LDA $08
29:91FF  16  16   CLC
29:9200  16  16   ADC $0004
29:9203  16  16   STA $0008,X       ; Apply the displacement to parent Y.
29:9206  16  16   SEP #$20
29:9208   8  16   LDA $33
29:920A   8  16   STA $0038,X
29:920D   8  16   PLP               ; Restore the saved widths.
```

### 29:920E

Return to the body countdown.

```asm
; Source    M   X   Instruction       Interpretation
29:920E   8   8   RTS               ; The body reload is independent of projectile allocation success.
```

### 29:924A

Resolve the body sequence and facing from the same direction row.

```asm
; Source    M   X   Instruction       Interpretation
29:924A   8   8   LDA $33
29:924C   8   8   LSR A
29:924D   8   8   ASL A             ; Round the index down to an even value.
29:924E   8   8   STA $0000
29:9251   8   8   TAX
29:9252   8   8   LDA $D689,X       ; This is the same selector later copied into effect +$1A.
29:9255   8   8   JSL $08C690
29:9259   8   8   LDA #$40
29:925B   8   8   TRB $11
29:925D   8   8   LDX $0000
29:9260   8   8   LDA $D68A,X       ; Use the next byte for facing.
29:9263   8   8   TSB $11
29:9265   8   8   RTS
```

### 80:D1AA

Projectile dispatch for the second producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E
80:D1BA   8   8   LDA $0A           ; Double the projectile ID.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; ID $24 selects word $FA7F.
```

### 80:FB4C

Projectile ID $24 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB4C   8   8   JSL $29C95B       ; Run the bank $29 projectile controller.
80:FB50   8   8   RTS
```

### 29:C95B

Select projectile subtype.

```asm
; Source    M   X   Instruction       Interpretation
29:C95B   8   8   LDX $0B
29:C95D   8   8   JMP ($C960,X)     ; The body writes zero, the single word preceding the lifecycle dispatcher.
```

### 29:C962

Select projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
29:C962   8   8   LDX $01
29:C964   8   8   JMP ($C967,X)     ; Zero initializes, two delays and four emits variant two.
```

### 29:C96D

Initialize the second producer.

```asm
; Source    M   X   Instruction       Interpretation
29:C96D   8   8   LDA #$02
29:C96F   8   8   STA $01           ; Select lifecycle two.
29:C971   8   8   LDA $7F8270
29:C975   8   8   STA $18
29:C977   8   8   LDA $11
29:C979   8   8   AND #$C0
29:C97B   8   8   ORA $7F8370
29:C97F   8   8   STA $11
29:C981   8   8   LDA #$70
29:C983   8   8   STA $10
29:C985   8   8   LDA #$00
29:C987   8   8   STA $12
29:C989   8   8   LDA #$02
29:C98B   8   8   STA $26
29:C98D   8   8   STA $27
29:C98F   8   8   STZ $28
29:C991   8   8   REP #$20
29:C993  16   8   LDA #$E177
29:C996  16   8   STA $20
29:C998  16   8   SEP #$20
29:C99A   8   8   LDA #$63
29:C99C   8   8   STA $16           ; Use sheet $63.
29:C99E   8   8   LDA #$04
29:C9A0   8   8   JSL $08C690       ; Start sequence four.
29:C9A4   8   8   LDA #$14
29:C9A6   8   8   STA $37           ; Seed twenty and fall through to decrement immediately.
```

### 29:C9A8

Wait through zero before selecting the emission phase.

```asm
; Source    M   X   Instruction       Interpretation
29:C9A8   8   8   DEC $37
29:C9AA   8   8   BPL $29:C9C5      ; Results nineteen through zero skip the switch.
29:C9AC   8   8   LDA #$04
29:C9AE   8   8   STA $01           ; Visit twenty-one selects lifecycle four.
29:C9B0   8   8   STZ $37
29:C9B2   8   8   LDA #$04
29:C9B4   8   8   STA $39           ; Seed a four-collision budget.
29:C9B6   8   8   JSR $CA32         ; Initialize velocity.
29:C9B9   8   8   LDA #$05
29:C9BB   8   8   JSL $08C690       ; Start sequence five.
29:C9BF   8   8   LDA #$2F
29:C9C1   8   8   JSL $00851E
29:C9C5   8   8   JSL $08C673
29:C9C9   8   8   JML $00D859       ; Finish this visit without emitting variant two.
```

### 29:C9CD

Request effect variant two on each moving projectile visit.

```asm
; Source    M   X   Instruction       Interpretation
29:C9CD   8   8   LDA #$02
29:C9CF   8   8   STA $0000         ; Select variant two.
29:C9D2   8   8   REP #$30
29:C9D4  16  16   STZ $0002         ; Clear both offset words.
29:C9D7  16  16   STZ $0004
29:C9DA  16  16   SEP #$20
29:C9DC   8  16   LDA $11
29:C9DE   8  16   STA $0006         ; Copy projectile attributes.
29:C9E1   8  16   JSR $920F         ; Allocate before moving, including the final collision or out-of-range visit.
```

### 29:CA06

Handle a horizontal reflection only when vertical contact was absent.

```asm
; Source    M   X   Instruction       Interpretation
29:CA06   8   8   LDA $2B
29:CA08   8   8   AND #$03
29:CA0A   8   8   BEQ $29:CA1C      ; No horizontal collision bypasses the reflection.
29:CA0C   8   8   REP #$20
29:CA0E  16   8   LDA $1A
29:CA10  16   8   EOR #$FFFF
29:CA13  16   8   INC A
29:CA14  16   8   STA $1A           ; Negate horizontal velocity.
29:CA16  16   8   SEP #$20
29:CA18   8   8   DEC $39           ; Spend one count.
29:CA1A   8   8   BEQ $29:CA2E      ; Zero removes this producer.
29:CA1C   8   8   JSL $08D752
29:CA20   8   8   JSL $08C673
29:CA24   8   8   JSL $00D813
29:CA28   8   8   BCS $29:CA2E      ; Out-of-range status also removes it.
29:CA2A   8   8   JML $00D859
```

### 29:CA2E

Release the second producer.

```asm
; Source    M   X   Instruction       Interpretation
29:CA2E   8   8   JML $00DB67       ; Use the projectile-specific reset.
```

### 29:90CA

Delay selection of the next target.

```asm
; Source    M   X   Instruction       Interpretation
29:90CA   8   8   DEC $39
29:90CC   8   8   BEQ $29:90D1      ; Zero starts the target calculation.
29:90CE   8   8   JMP $915C         ; Otherwise advance the sequence and return.
```

### 29:90D1

Select a camera-relative target and reload the movement timer.

```asm
; Source    M   X   Instruction       Interpretation
29:90D1   8   8   JSL $08CB42
29:90D5   8   8   STA $4202
29:90D8   8   8   LDA #$A0
29:90DA   8   8   STA $4203         ; Multiply the first draw by 160.
29:90DD   8   8   REP #$20
29:90DF  16   8   LDA $1E5D
29:90E2  16   8   CLC
29:90E3  16   8   ADC #$0010
29:90E6  16   8   STA $0000
29:90E9  16   8   LDA $4217
29:90EC  16   8   AND #$00FF
29:90EF  16   8   ADC $0000
29:90F2  16   8   STA $34           ; Store the first camera-relative coordinate.
29:90F4  16   8   SEP #$20
29:90F6   8   8   JSL $08CB42
29:90FA   8   8   STA $4202
29:90FD   8   8   LDA #$60
29:90FF   8   8   STA $4203         ; Multiply the next draw by 96.
29:9102   8   8   REP #$20
29:9104  16   8   LDA $1E60
29:9107  16   8   CLC
29:9108  16   8   ADC #$0010
29:910B  16   8   STA $0000
29:910E  16   8   LDA $4217
29:9111  16   8   AND #$00FF
29:9114  16   8   ADC $0000
29:9117  16   8   STA $36           ; Store the other coordinate.
29:9119  16   8   SEP #$20
29:911B   8   8   JSR $9266
29:911E   8   8   JSR $924A         ; Update the sequence from the new direction.
29:9121   8   8   JSR $92CF
29:9124   8   8   REP #$20
29:9126  16   8   LDA $34
29:9128  16   8   SEC
29:9129  16   8   SBC $05
29:912B  16   8   STA $7F80
29:912E  16   8   LDA $36
29:9130  16   8   SEC
29:9131  16   8   SBC $08
29:9133  16   8   STA $7F83
29:9136  16   8   SEP #$20
29:9138   8   8   STZ $7F82
29:913B   8   8   STZ $7F85
29:913E   8   8   LDA #$02
29:9140   8   8   LDY #$15
29:9142   8   8   JSL $7E2683       ; Request the geometry service.
29:9146   8   8   REP #$20
29:9148  16   8   LDA $7F80
29:914B  16   8   LSR A
29:914C  16   8   LSR A
29:914D  16   8   STA $39           ; Store its first result shifted right twice as a word.
29:914F  16   8   BNE $29:9156
29:9151  16   8   LDA #$0010
29:9154  16   8   STA $39           ; Use sixteen if that produced zero.
29:9156  16   8   SEP #$20
29:9158   8   8   LDA #$02
29:915A   8   8   STA $03           ; Return to the effect-producing step.
29:915C   8   8   JSL $08C673
29:9160   8   8   RTS
```

### 29:9161

Body exit entry.

```asm
; Source    M   X   Instruction       Interpretation
29:9161   8   8   LDX $02
29:9163   8   8   JSR ($9172,X)     ; The exit uses a separate phase table.
29:9166   8   8   LDA $09CC
29:9169   8   8   AND #$01
29:916B   8   8   BEQ $29:9171      ; Skip the position call on an even tick.
29:916D   8   8   JML $00D859
```

### 29:9298

Convert the body direction to velocity.

```asm
; Source    M   X   Instruction       Interpretation
29:9298   8   8   REP #$20
29:929A  16   8   LDA $33
29:929C  16   8   AND #$00FF        ; Isolate direction byte.
29:929F  16   8   ASL A
29:92A0  16   8   ASL A
29:92A1  16   8   ASL A
29:92A2  16   8   ASL A
29:92A3  16   8   STA $7F80
29:92A6  16   8   LDA #$0400
29:92A9  16   8   STA $7F83         ; Supply magnitude $0400.
29:92AC  16   8   SEP #$20
29:92AE   8   8   STZ $7F82
29:92B1   8   8   STZ $7F85
29:92B4   8   8   LDA #$02
29:92B6   8   8   LDY #$10
29:92B8   8   8   JSL $7E2683
29:92BC   8   8   REP #$20
29:92BE  16   8   LDA $7F86
29:92C1  16   8   STA $1A           ; Save X velocity.
29:92C3  16   8   LDA $7F89
29:92C6  16   8   EOR #$FFFF
29:92C9  16   8   INC A
29:92CA  16   8   STA $1C           ; Save negated vertical result.
29:92CC  16   8   SEP #$20
29:92CE   8   8   RTS
```

### 29:CA32

Set initial projectile velocity from the direction supplied by the body.

```asm
; Source    M   X   Instruction       Interpretation
29:CA32   8   8   REP #$20
29:CA34  16   8   LDA $38
29:CA36  16   8   AND #$00FE        ; Clear bit zero and ignore the adjacent byte.
29:CA39  16   8   ASL A
29:CA3A  16   8   ASL A
29:CA3B  16   8   ASL A
29:CA3C  16   8   ASL A
29:CA3D  16   8   STA $7F80
29:CA40  16   8   LDA #$0400
29:CA43  16   8   STA $7F83         ; Supply magnitude $0400.
29:CA46  16   8   SEP #$20
29:CA48   8   8   STZ $7F82
29:CA4B   8   8   STZ $7F85
29:CA4E   8   8   LDA #$02
29:CA50   8   8   LDY #$10
29:CA52   8   8   JSL $7E2683
29:CA56   8   8   REP #$20
29:CA58  16   8   LDA $7F86
29:CA5B  16   8   STA $1A           ; Store X result.
29:CA5D  16   8   LDA $7F89
29:CA60  16   8   EOR #$FFFF
29:CA63  16   8   INC A
29:CA64  16   8   STA $1C           ; Store negated Y result.
29:CA66  16   8   SEP #$20
29:CA68   8   8   RTS
```

### 80:D05E

Locate the adjoining type two slot ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20
80:D060  16   8   LDA #$1D18        ; Begin at the exclusive end of the type one pool.
80:D063  16   8   TCD
80:D064  16   8   SEP #$30
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071
80:D06A   8   8   LDA $0A           ; Read the ID byte at offset ten.
80:D06C   8   8   ASL A
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)
80:D071   8   8   REP #$21
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; The second slot starts at $1D28.
80:D077  16   8   CMP #$1E18
80:D07A  16   8   BCC $80:D063
```

### 00:DACB

Confirm the adjacent type two allocation range.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB   8   8   REP #$30
00:DACD  16  16   LDX #$1D18        ; First type two slot.
00:DAD0  16  16   LDA $0000,X
00:DAD3  16  16   BEQ $00:DAFF
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Use sixteen-byte steps.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18
00:DADE  16  16   BCC $00:DAD0      ; Stop at $1E18.
00:DAE0  16  16   SEP #$20
00:DAE2   8  16   LDA #$01
00:DAE4   8  16   RTL
```

### 00:D8DA

Append at queue offset four.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; If there are already 32 entries return.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Save the direct page as a word.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB
00:D8EE   8   8   RTL
```

### 00:D8EF

Append at queue offset six.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903      ; Skip a full queue.
00:D8F6   8   8   ASL A
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20
00:D8FA  16   8   TDC
00:D8FB  16   8   STA $0800,X       ; Write the effect slot address.
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC
00:D903   8   8   RTL
```

### 00:D904

Append at queue offset eight.

```asm
; Source    M   X   Instruction       Interpretation
00:D904   8   8   LDA $00ED
00:D907   8   8   CMP #$20
00:D909   8   8   BCS $00:D918      ; Skip a full queue.
00:D90B   8   8   ASL A
00:D90C   8   8   TAX
00:D90D   8   8   REP #$20
00:D90F  16   8   TDC
00:D910  16   8   STA $0840,X       ; Write the effect slot address.
00:D913  16   8   SEP #$20
00:D915   8   8   INC $00ED
00:D918   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-event-0e.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-actor-jelly-seeker.md`
- `docs/parity/native-code/x2/x2-actor-blecker.md`

## Open questions

- No emulator, queue-pressure trace or managed parity test was run. Slot occupancy, alternate scan usage and actual clock alignment remain unknown. A submission can fail the position or queue checks. No canonical object name was established.
- The source index also lacks a type three $4C placement. Successful body allocations write that ID at $2A:CE2C and $2A:CEE6. The full caller chain for those sites and the late exit branches of $4C were not traced here. Presence of the two producers does not establish live stage reachability.
- Check consecutive eligible updates starting on each clock parity. With an even start, variant two can submit twice at offsets four and six. An odd start gives one attempt at four. A skipped alternate scan can change this result. For a pool-pressure comparison inspect $1D32 and distinguish the post-call store at $29:90AD from the guarded helper.
