# X2 — Pararoid S-38 chassis components, delayed poses and staged detachment

Type 3 ID $15 has no direct row in the decoded stages. Stage 1 rows 62 and 118 place ID $12, which creates $14 chassis that allocate seven $15 variants alongside two other $14 parts. Each $15 variant uses the chassis address at +$33. Five variants read one or two records behind a four-entry position history. Two copy the live position. The chassis orders detach requests, while individual children control their own emission, fall or retirement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 $15 component | +$00 | 1 | Activity byte set on successful allocation. | `04:83D4`, `04:84CF` |
| Type 3 $15 component | +$01 | 1 | Lifecycle byte offset. Zero initializes, two runs and four detaches or clears. | `04:8B5F`, `04:8CB1`, `04:8FE2`, `04:9082` |
| Type 3 $15 component | +$02 | 1 | Action or pose offset. The chassis resets this byte in the high half of its detach store. | `04:8863`, `04:8BC6`, `04:8C92`, `04:8D0F`, `04:8F8B`, `04:9006` |
| Type 3 $15 component | +$03 | 1 | Separate pose offset for subtype zero in action four. | `04:8BFE`, `04:8C10`, `04:8C2F` |
| Type 3 $15 component | +$05 | 2 | Integer X from history, current owner or the source of emission displacement. | `04:8BA2`, `04:8C80`, `04:8FE7`, `04:910F` |
| Type 3 $15 component | +$08 | 2 | Integer Y copied without the fractional byte. | `04:8BA8`, `04:8C85`, `04:8FEC` |
| Type 3 $15 component | +$0A | 1 | ID $15 under the type 3 table. | `04:83D9`, `04:84D4`, `80:D221` |
| Type 3 $15 component | +$0B | 1 | Unscaled even subtype selected by the chassis. | `04:83DE`, `04:84D9`, `04:8B4B` |
| Type 3 $15 component | +$0F | 1 | Sign bit queues subtype $0C retirement before stepping the sequence. | `04:8CB6` |
| Type 3 $15 component | +$11 | 1 | Owner flags OR one. Also copied or merged into new small slots. | `04:8BB5`, `04:8C8E`, `04:8FF5`, `04:90AB`, `04:9127` |
| Type 3 $15 component | +$12 | 1 | Visibility queue offset four or two for subtype $0C. | `04:8B8A`, `04:8C6F` |
| Type 3 $15 component | +$18 | 1 | Inherited by small ID $16. | `04:90A6` |
| Type 3 $15 component | +$1A | 2 | Horizontal velocity cleared on detachment. | `04:8F7F` |
| Type 3 $15 component | +$1C | 2 | Upward velocity cleared and integrated immediately. | `04:8F81`, `04:8F8D` |
| Type 3 $15 component | +$1E | 1 | Unsigned acceleration magnitude $40 during detachment. | `04:8F87` |
| Type 3 $15 component | +$20 | 2 | Contact descriptor address for subtypes $00, $06, $08 and $0A under normal DB $06. | `04:8B78`, `04:8E1A`, `04:8EDA`, `04:8FB9` |
| Type 3 $15 component | +$26 | 1 | Contact setup byte two on those same four variants. | `04:8B82`, `04:8E24` |
| Type 3 $15 component | +$27 | 1 | Contact setup byte $FF. | `04:8B7E`, `04:8E20` |
| Type 3 $15 component | +$28 | 1 | Initialization explicitly clears this byte after the common initializer. | `04:8B84`, `04:8E26` |
| Type 3 $15 component | +$33 | 2 | Direct-page base of the chassis supplied through TDC. | `04:83E4`, `04:84DF`, `04:8BAC`, `04:8FD5` |
| Type 3 $15 component | +$35 | 1 | Emission schedule index. Incremented by the shared successful $2B producer. | `04:8BE3`, `04:90DB`, `04:9149` |
| Type 3 $15 component | +$36 | 1 | Predecremented countdown in even global ticks. | `04:8BE7`, `04:90D7`, `04:90E2` |
| Type 3 $15 component | +$37 | 1 | Nonzero restricts the display service to even ticks. Subtype $0C does not explicitly initialize it here. | `04:8B86`, `04:8F7B`, `04:914E` |
| Type 3 $14 chassis | +$01 | 2 | Packed lifecycle and action read as $0602 or $0604. | `04:8BF0`, `04:8FD7`, `04:9076` |
| Type 3 $14 chassis | +$03 | 1 | Subaction six allows two more burst attempts. | `04:905A` |
| Type 3 $14 chassis | +$0E | 1 | Nonzero value releases the two waiting variants. | `04:8BDA`, `04:8CA1` |
| Type 3 $14 chassis | +$18 | 1 | Teardown countdown for staggered detach requests. | `04:8970`, `04:8976`, `04:897F`, `04:8986` |
| Type 3 $14 chassis | +$33 | 2 | Reciprocal link to parent ID $12. | `01:C38A`, `01:C65A`, `04:836C` |
| Type 3 $14 chassis | +$37 | 2 | Current and previous pose bytes, compared by each polling component. | `04:835F`, `04:8361`, `04:8B45`, `04:8B47`, `04:8C25`, `04:8C28` |
| Type 3 $14 chassis | +$39 | 1 | Nonzero skips contact calls in the affected components. | `04:835B`, `04:8BB7`, `04:8E59`, `04:8FF7` |
| Type 3 $12 parent | +$3C | 2 | Chassis address from the successful scan. | `01:C385`, `01:C655` |
| Shared WRAM | $7FCD90 | 1 | History byte cursor 0,4,8,12. | `04:83CA`, `04:84EF`, `04:84F8`, `04:8B92`, `04:8E34` |
| Shared WRAM | $7FCD91 | 16 | Four interleaved little-endian integer X and Y pairs. | `04:83A4`, `04:83B6`, `04:8501`, `04:8507`, `04:8B9E`, `04:8BA4` |
| Shared WRAM | $7FCDA1 | 14 | Seven cached slot words in address order $15/00, $14/04, $15/02, $15/06, $15/08, $15/04 and $15/0A. | `04:83E8`, `04:8408`, `04:8428`, `04:8448`, `04:8468`, `04:8488`, `04:84A8` |
| Type 1 emitted slot | +$0A | 2 | ID followed by a random parameter selected by that emitter. | `04:90A3`, `04:90B6`, `04:90F3`, `04:913E` |
| Type 1 emitted slot | +$1A | 4 | X and Y velocities for ID $2B. | `04:9106`, `04:910C` |
| Type 1 emitted slot | +$1E | 2 | ID $2B receives $0040. | `04:9141`, `04:9146` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FBB8` | `C7 FC` | `80` | `80:FCC7` | `80:D225` | Type 3 component $15 dispatch word. |
| `80:FCC8` | `4B 8B 04` | encoded | `04:8B4B` | `80:FCC7` | Type 3 component $15 JSL operand including the target bank. |
| `80:FBB2` | `B8 FC` | `80` | `80:FCB8` | `80:D225` | Pararoid S-38 $12 dispatch word. |
| `80:FCB9` | `1A C3 01` | encoded | `01:C31A` | `80:FCB8` | Pararoid S-38 $12 JSL operand including the target bank. |
| `80:FBB6` | `C2 FC` | `80` | `80:FCC2` | `80:D225` | Chassis $14 dispatch word. |
| `80:FCC3` | `32 83 04` | encoded | `04:8332` | `80:FCC2` | Chassis $14 JSL operand including the target bank. |
| `04:8338` | `40 83` | `04` | `04:8340` | `04:8334` | Chassis subtype $00. |
| `04:833A` | `40 83` | `04` | `04:8340` | `04:8334` | Chassis subtype $02. |
| `04:833C` | `E9 89` | `04` | `04:89E9` | `04:8334` | Chassis subtype $04. |
| `04:833E` | `D7 8A` | `04` | `04:8AD7` | `04:8334` | Chassis subtype $06. |
| `04:8345` | `4B 83` | `04` | `04:834B` | `04:8342` | Chassis lifecycle $00. |
| `04:8347` | `EA 84` | `04` | `04:84EA` | `04:8342` | Chassis lifecycle $02. |
| `04:8349` | `5C 89` | `04` | `04:895C` | `04:8342` | Chassis lifecycle $04. |
| `04:8961` | `69 89` | `04` | `04:8969` | `04:895E` | Chassis teardown phase $00. |
| `04:8963` | `76 89` | `04` | `04:8976` | `04:895E` | Chassis teardown phase $02. |
| `04:8965` | `86 89` | `04` | `04:8986` | `04:895E` | Chassis teardown phase $04. |
| `04:8967` | `94 89` | `04` | `04:8994` | `04:895E` | Chassis teardown phase $06. |
| `04:8B51` | `5F 8B` | `04` | `04:8B5F` | `04:8B4D` | Type 3 ID $15 subtype $00. |
| `04:8B53` | `C8 8C` | `04` | `04:8CC8` | `04:8B4D` | Type 3 ID $15 subtype $02. |
| `04:8B55` | `5D 8D` | `04` | `04:8D5D` | `04:8B4D` | Type 3 ID $15 subtype $04. |
| `04:8B57` | `F2 8D` | `04` | `04:8DF2` | `04:8B4D` | Type 3 ID $15 subtype $06. |
| `04:8B59` | `B2 8E` | `04` | `04:8EB2` | `04:8B4D` | Type 3 ID $15 subtype $08. |
| `04:8B5B` | `A0 8F` | `04` | `04:8FA0` | `04:8B4D` | Type 3 ID $15 subtype $0A. |
| `04:8B5D` | `59 8C` | `04` | `04:8C59` | `04:8B4D` | Type 3 ID $15 subtype $0C. |
| `04:8B69` | `6F 8B` | `04` | `04:8B6F` | `04:8B61` | Subtype $00 lifecycle $00. |
| `04:8B6B` | `92 8B` | `04` | `04:8B92` | `04:8B61` | Subtype $00 lifecycle $02. |
| `04:8B6D` | `72 8F` | `04` | `04:8F72` | `04:8B61` | Subtype $00 lifecycle $04. |
| `04:8B76` | `FD C3` | `06` | `06:C3FD` | `04:8B75` | Subtype $00 descriptor loaded as an immediate word. |
| `04:8CD2` | `D8 8C` | `04` | `04:8CD8` | `04:8CCA` | Subtype $02 lifecycle $00. |
| `04:8CD4` | `E8 8C` | `04` | `04:8CE8` | `04:8CCA` | Subtype $02 lifecycle $02. |
| `04:8CD6` | `72 8F` | `04` | `04:8F72` | `04:8CCA` | Subtype $02 lifecycle $04. |
| `04:8D67` | `6D 8D` | `04` | `04:8D6D` | `04:8D5F` | Subtype $04 lifecycle $00. |
| `04:8D69` | `7D 8D` | `04` | `04:8D7D` | `04:8D5F` | Subtype $04 lifecycle $02. |
| `04:8D6B` | `72 8F` | `04` | `04:8F72` | `04:8D5F` | Subtype $04 lifecycle $04. |
| `04:8E0B` | `11 8E` | `04` | `04:8E11` | `04:8DF4` | Subtype $06 lifecycle $00. |
| `04:8E0D` | `34 8E` | `04` | `04:8E34` | `04:8DF4` | Subtype $06 lifecycle $02. |
| `04:8E0F` | `72 8F` | `04` | `04:8F72` | `04:8DF4` | Subtype $06 lifecycle $04. |
| `04:8E18` | `11 C4` | `06` | `06:C411` | `04:8E17` | Subtype $06 descriptor loaded as an immediate word. |
| `04:8ECB` | `D1 8E` | `04` | `04:8ED1` | `04:8EB4` | Subtype $08 lifecycle $00. |
| `04:8ECD` | `F4 8E` | `04` | `04:8EF4` | `04:8EB4` | Subtype $08 lifecycle $02. |
| `04:8ECF` | `72 8F` | `04` | `04:8F72` | `04:8EB4` | Subtype $08 lifecycle $04. |
| `04:8ED8` | `07 C4` | `06` | `06:C407` | `04:8ED7` | Subtype $08 descriptor loaded as an immediate word. |
| `04:8FAA` | `B0 8F` | `04` | `04:8FB0` | `04:8FA2` | Subtype $0A lifecycle $00. |
| `04:8FAC` | `D3 8F` | `04` | `04:8FD3` | `04:8FA2` | Subtype $0A lifecycle $02. |
| `04:8FAE` | `91 90` | `04` | `04:9091` | `04:8FA2` | Subtype $0A lifecycle $04. |
| `04:8FB7` | `1B C4` | `06` | `06:C41B` | `04:8FB6` | Subtype $0A descriptor loaded as an immediate word. |
| `04:8C63` | `69 8C` | `04` | `04:8C69` | `04:8C5B` | Subtype $0C lifecycle $00. |
| `04:8C65` | `79 8C` | `04` | `04:8C79` | `04:8C5B` | Subtype $0C lifecycle $02. |
| `04:8C67` | `C3 8C` | `04` | `04:8CC3` | `04:8C5B` | Subtype $0C lifecycle $04. |
| `04:8BD0` | `D6 8B` | `04` | `04:8BD6` | `04:8BC8` | Subtype $00 action $00. |
| `04:8BD2` | `EC 8B` | `04` | `04:8BEC` | `04:8BC8` | Subtype $00 action $02. |
| `04:8BD4` | `10 8C` | `04` | `04:8C10` | `04:8BC8` | Subtype $00 action $04. |
| `04:8C97` | `9D 8C` | `04` | `04:8C9D` | `04:8C94` | Subtype $0C action $00. |
| `04:8C99` | `B6 8C` | `04` | `04:8CB6` | `04:8C94` | Subtype $0C action $02. |
| `04:8C9B` | `C3 8C` | `04` | `04:8CC3` | `04:8C94` | Subtype $0C action $04. |
| `04:8C15` | `21 8C` | `04` | `04:8C21` | `04:8C12` | Subtype $00 pose $00. |
| `04:8C17` | `32 8C` | `04` | `04:8C32` | `04:8C12` | Subtype $00 pose $02. |
| `04:8C19` | `3B 8C` | `04` | `04:8C3B` | `04:8C12` | Subtype $00 pose $04. |
| `04:8C1B` | `44 8C` | `04` | `04:8C44` | `04:8C12` | Subtype $00 pose $06. |
| `04:8C1D` | `4D 8C` | `04` | `04:8C4D` | `04:8C12` | Subtype $00 pose $08. |
| `04:8C1F` | `50 8C` | `04` | `04:8C50` | `04:8C12` | Subtype $00 pose $0A. |
| `04:8D19` | `25 8D` | `04` | `04:8D25` | `04:8D11` | Subtype $02 pose $00. |
| `04:8D1B` | `36 8D` | `04` | `04:8D36` | `04:8D11` | Subtype $02 pose $02. |
| `04:8D1D` | `3F 8D` | `04` | `04:8D3F` | `04:8D11` | Subtype $02 pose $04. |
| `04:8D1F` | `48 8D` | `04` | `04:8D48` | `04:8D11` | Subtype $02 pose $06. |
| `04:8D21` | `51 8D` | `04` | `04:8D51` | `04:8D11` | Subtype $02 pose $08. |
| `04:8D23` | `54 8D` | `04` | `04:8D54` | `04:8D11` | Subtype $02 pose $0A. |
| `04:8DAE` | `BA 8D` | `04` | `04:8DBA` | `04:8DA6` | Subtype $04 pose $00. |
| `04:8DB0` | `CB 8D` | `04` | `04:8DCB` | `04:8DA6` | Subtype $04 pose $02. |
| `04:8DB2` | `D4 8D` | `04` | `04:8DD4` | `04:8DA6` | Subtype $04 pose $04. |
| `04:8DB4` | `DD 8D` | `04` | `04:8DDD` | `04:8DA6` | Subtype $04 pose $06. |
| `04:8DB6` | `E6 8D` | `04` | `04:8DE6` | `04:8DA6` | Subtype $04 pose $08. |
| `04:8DB8` | `E9 8D` | `04` | `04:8DE9` | `04:8DA6` | Subtype $04 pose $0A. |
| `04:8E6E` | `7A 8E` | `04` | `04:8E7A` | `04:8E66` | Subtype $06 pose $00. |
| `04:8E70` | `8B 8E` | `04` | `04:8E8B` | `04:8E66` | Subtype $06 pose $02. |
| `04:8E72` | `94 8E` | `04` | `04:8E94` | `04:8E66` | Subtype $06 pose $04. |
| `04:8E74` | `9D 8E` | `04` | `04:8E9D` | `04:8E66` | Subtype $06 pose $06. |
| `04:8E76` | `A6 8E` | `04` | `04:8EA6` | `04:8E66` | Subtype $06 pose $08. |
| `04:8E78` | `A9 8E` | `04` | `04:8EA9` | `04:8E66` | Subtype $06 pose $0A. |
| `04:8F2E` | `3A 8F` | `04` | `04:8F3A` | `04:8F26` | Subtype $08 pose $00. |
| `04:8F30` | `4B 8F` | `04` | `04:8F4B` | `04:8F26` | Subtype $08 pose $02. |
| `04:8F32` | `54 8F` | `04` | `04:8F54` | `04:8F26` | Subtype $08 pose $04. |
| `04:8F34` | `5D 8F` | `04` | `04:8F5D` | `04:8F26` | Subtype $08 pose $06. |
| `04:8F36` | `66 8F` | `04` | `04:8F66` | `04:8F26` | Subtype $08 pose $08. |
| `04:8F38` | `69 8F` | `04` | `04:8F69` | `04:8F26` | Subtype $08 pose $0A. |
| `04:9010` | `1E 90` | `04` | `04:901E` | `04:9008` | Subtype $0A pose $00. |
| `04:9012` | `2F 90` | `04` | `04:902F` | `04:9008` | Subtype $0A pose $02. |
| `04:9014` | `38 90` | `04` | `04:9038` | `04:9008` | Subtype $0A pose $04. |
| `04:9016` | `41 90` | `04` | `04:9041` | `04:9008` | Subtype $0A pose $06. |
| `04:9018` | `4A 90` | `04` | `04:904A` | `04:9008` | Subtype $0A pose $08. |
| `04:901A` | `4D 90` | `04` | `04:904D` | `04:9008` | Subtype $0A pose $0A. |
| `04:901C` | `72 90` | `04` | `04:9072` | `04:9008` | Subtype $0A pose $0C. |
| `04:8F77` | `7B 8F` | `04` | `04:8F7B` | `04:8F74` | Detachment action $00. |
| `04:8F79` | `8D 8F` | `04` | `04:8F8D` | `04:8F74` | Detachment action $02. |
| `04:8CC4` | `5C DB 00` | encoded | `00:DB5C` | `04:8CC3` | Long operand of the retirement helper. |
| `04:8F8E` | `8D D9 00` | encoded | `00:D98D` | `04:8F8D` | Long operand of the acceleration and movement helper. |
| `04:8F96` | `13 D8 00` | encoded | `00:D813` | `04:8F95` | Long operand of the bounds test. |
| `04:8F9C` | `5C DB 00` | encoded | `00:DB5C` | `04:8F9B` | Long operand of the retirement helper. |
| `04:9092` | `5C DB 00` | encoded | `00:DB5C` | `04:9091` | Long operand of the retirement helper. |
| `04:9099` | `97 DA 00` | encoded | `00:DA97` | `04:9098` | Long operand of the small-slot allocator. |
| `04:90B1` | `42 CB 08` | encoded | `08:CB42` | `04:90B0` | Long operand of the random helper. |
| `04:90E9` | `97 DA 00` | encoded | `00:DA97` | `04:90E8` | Long operand of the small-slot allocator. |
| `04:90F9` | `42 CB 08` | encoded | `08:CB42` | `04:90F8` | Long operand of the random helper. |
| `04:9132` | `42 CB 08` | encoded | `08:CB42` | `04:9131` | Long operand of the random helper. |
| `04:915A` | `59 D8 00` | encoded | `00:D859` | `04:9159` | Long operand of the visibility service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D221

Bank $80 Type 3 component $15 dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Read the live slot ID from direct page, double into X and index the program-bank word table.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $15 uses the word at $80FBB8.
```

### 80:FCC7

Type 3 component $15 long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCC7   8   8   JSL $048B4B       ; Call the original controller, retaining the current direct page.
80:FCCB   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 80:FCB8

Pararoid S-38 $12 long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCB8   8   8   JSL $01C31A       ; Call the original controller, retaining the current direct page.
80:FCBC   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 80:FCC2

Chassis $14 long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FCC2   8   8   JSL $048332       ; Call the original controller, retaining the current direct page.
80:FCC6   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 80:D1C1

Type 3 actor passes

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00           ; Select a live slot in ascending address order with byte widths.
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; Switch progression if $1F27 becomes nonzero.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; End after fifteen $40-byte records.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D1E3

Type 3 actor passes

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE
80:D1EF   8   8   BPL $80:D1F6      ; During the alternate pass only a negative active byte executes the controller.
80:D1F1   8   8   JSR $D21B         ; This path joins after the position snapshot.
80:D1F4   8   8   BRA $80:D1FE
```

### 80:D1F6

Type 3 actor passes

```asm
; Source    M   X   Instruction       Interpretation
80:D1F6   8   8   LDA $0E
80:D1F8   8   8   BPL $80:D1FE      ; Positive statuses require a prior visibility marker to run $00D834.
80:D1FA   8   8   JSL $00D834
80:D1FE   8   8   LDA $1F27
80:D201   8   8   BEQ $80:D1D0      ; Test the pass flag again before incrementing.
80:D203   8   8   REP #$21
80:D205  16   8   TDC
80:D206  16   8   ADC #$0040
80:D209  16   8   CMP #$10D8
80:D20C  16   8   BCC $80:D1E8
80:D20E  16   8   SEP #$30
80:D210   8   8   RTS
```

### 80:D211

Actor preamble

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X and Y before the controller.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the high bit of +$0E before dispatch with M8/X8.
```

### 80:DAE5

Type 3 first free slot scan

```asm
; Source    M   X   Instruction       Interpretation
80:DAE5   8  16   REP #$30
80:DAE7  16  16   LDX #$0D18        ; Scan fifteen $40-byte slots from $0D18.
80:DAEA  16  16   LDA $0000,X
80:DAED  16  16   BEQ $80:DAFF      ; A zero leading word gives success in X16.
80:DAEF  16  16   TXA
80:DAF0  16  16   CLC
80:DAF1  16  16   ADC #$0040
80:DAF4  16  16   TAX
80:DAF5  16  16   CPX #$10D8        ; Stop before $10D8.
80:DAF8  16  16   BCC $80:DAEA
80:DAFA  16  16   SEP #$20
80:DAFC   8  16   LDA #$01          ; M8, X16 and Z clear indicate failure.
80:DAFE   8  16   RTL
```

### 80:DAFF

Type 3 first free slot scan

```asm
; Source    M   X   Instruction       Interpretation
80:DAFF   8  16   SEP #$22          ; Set Z and narrow A on success.
80:DB01   8  16   RTL
```

### 01:C374

Parent creates $14/00

```asm
; Source    M   X   Instruction       Interpretation
01:C374   8  16   JSL $00DAE5
01:C378   8  16   BNE $01:C374      ; Retry immediately if full.
01:C37A   8  16   INC $0000,X
01:C37D   8  16   LDA #$14
01:C37F   8  16   STA $000A,X       ; Type 3 ID $14 and zero subtype.
01:C382   8  16   STZ $000B,X
01:C385   8  16   STX $3C           ; Remember the chassis slot in the parent.
01:C387   8  16   REP #$20
01:C389  16  16   TDC
01:C38A  16  16   STA $0033,X       ; Save parent direct page into chassis +$33.
01:C38D  16  16   SEP #$20
01:C38F   8  16   SEP #$10
01:C391   8   8   LDA #$02
01:C393   8   8   STA $02
```

### 01:C638

Parent creates $14/02

```asm
; Source    M   X   Instruction       Interpretation
01:C638   8   8   REP #$20
01:C63A  16   8   DEC $36           ; Wait for the 16-bit countdown to reach zero.
01:C63C  16   8   SEP #$20
01:C63E   8   8   BNE $01:C665
01:C640   8   8   REP #$10
01:C642   8  16   JSL $00DAE5
01:C646   8  16   BNE $01:C642      ; A full pool repeats the call in the current update.
01:C648   8  16   INC $0000,X
01:C64B   8  16   LDA #$14
01:C64D   8  16   STA $000A,X
01:C650   8  16   LDA #$02
01:C652   8  16   STA $000B,X       ; Alternate chassis subtype $02.
01:C655   8  16   STX $3C           ; Update parent link.
01:C657   8  16   REP #$20
01:C659  16  16   TDC
01:C65A  16  16   STA $0033,X       ; Install reciprocal parent link.
01:C65D  16  16   SEP #$30
01:C65F   8   8   LDA #$06
01:C661   8   8   STA $03
01:C663   8   8   STZ $39
01:C665   8   8   RTS
```

### 04:8332

Chassis subtype selection

```asm
; Source    M   X   Instruction       Interpretation
04:8332   8   8   LDX $0B
04:8334   8   8   JSR ($8338,X)     ; The two parent-supplied subtypes share the same lifecycle dispatcher.
04:8337   8   8   RTL
```

### 04:8340

Chassis lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8340   8   8   LDX $01
04:8342   8   8   JMP ($8345,X)     ; Index by unscaled +$01.
```

### 04:834B

Chassis seeds history before allocating components

```asm
; Source    M   X   Instruction       Interpretation
04:834B   8   8   JSL $00DA22
04:834F   8   8   LDA $11
04:8351   8   8   AND #$0E
04:8353   8   8   STA $0C
04:8355   8   8   STZ $2F
04:8357   8   8   STZ $02
04:8359   8   8   STZ $03
04:835B   8   8   STZ $39           ; Enable checks gated by the owner byte.
04:835D   8   8   LDA #$02
04:835F   8   8   STA $37           ; Current and previous pose start equal at $02.
04:8361   8   8   STA $38
04:8363   8   8   REP #$10
04:8365   8  16   LDX #$C3BB
04:8368   8  16   STX $20
04:836A   8  16   STZ $0E
04:836C   8  16   LDX $33           ; Read the $12 owner through its direct-page address.
04:836E   8  16   LDA $0011,X
04:8371   8  16   AND #$40
04:8373   8  16   TSB $11
04:8375   8  16   REP #$21
04:8377  16  16   LDA $0005,X
04:837A  16  16   STA $05
04:837C  16  16   LDA $0008,X
04:837F  16  16   STA $08
04:8381  16  16   LDA $0B
04:8383  16  16   AND #$00FF
04:8386  16  16   BNE $04:83A2      ; Nonzero subtype keeps the copied owner origin.
04:8388  16  16   LDA $0005,X
04:838B  16  16   CLC
04:838C  16  16   ADC #$002E        ; Subtype $00 adds 46 horizontally and 92 vertically.
04:838F  16  16   STA $05
04:8391  16  16   LDA $0008,X
04:8394  16  16   CLC
04:8395  16  16   ADC #$005C
04:8398  16  16   STA $08
04:839A  16  16   SEP #$20
04:839C   8  16   LDA #$40
04:839E   8  16   TRB $11           ; Clear facing bit $40 on this path.
04:83A0   8  16   REP #$20
04:83A2  16  16   LDA $05
04:83A4  16  16   STA $7FCD91       ; Fill all four X words at stride four.
04:83A8  16  16   STA $7FCD95
04:83AC  16  16   STA $7FCD99
04:83B0  16  16   STA $7FCD9D
04:83B4  16  16   LDA $08
04:83B6  16  16   STA $7FCD93       ; Interleaved Y words complete the history.
04:83BA  16  16   STA $7FCD97
04:83BE  16  16   STA $7FCD9B
04:83C2  16  16   STA $7FCD9F
04:83C6  16  16   SEP #$20
04:83C8   8  16   LDA #$00
04:83CA   8  16   STA $7FCD90       ; Reset the byte cursor.
```

### 04:83CE

Chassis creation order, ID $15 subtype $00

```asm
; Source    M   X   Instruction       Interpretation
04:83CE   8  16   JSL $00DAE5
04:83D2   8  16   BNE $04:83EE      ; Skip this allocation on failure.
04:83D4   8  16   INC $0000,X       ; Activate the returned slot.
04:83D7   8  16   LDA #$15
04:83D9   8  16   STA $000A,X
04:83DC   8  16   LDA #$00
04:83DE   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:83E1   8  16   REP #$20
04:83E3  16  16   TDC
04:83E4  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:83E7  16  16   TXA
04:83E8  16  16   STA $7FCDA1       ; Cache the child address in $7FCDA1.
04:83EC  16  16   SEP #$20
```

### 04:83EE

Chassis creation order, ID $15 subtype $02

```asm
; Source    M   X   Instruction       Interpretation
04:83EE   8  16   JSL $00DAE5
04:83F2   8  16   BNE $04:840E      ; Skip this allocation on failure.
04:83F4   8  16   INC $0000,X       ; Activate the returned slot.
04:83F7   8  16   LDA #$15
04:83F9   8  16   STA $000A,X
04:83FC   8  16   LDA #$02
04:83FE   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:8401   8  16   REP #$20
04:8403  16  16   TDC
04:8404  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:8407  16  16   TXA
04:8408  16  16   STA $7FCDA5       ; Cache the child address in $7FCDA5.
04:840C  16  16   SEP #$20
```

### 04:840E

Chassis creation order, ID $15 subtype $06

```asm
; Source    M   X   Instruction       Interpretation
04:840E   8  16   JSL $00DAE5
04:8412   8  16   BNE $04:842E      ; Skip this allocation on failure.
04:8414   8  16   INC $0000,X       ; Activate the returned slot.
04:8417   8  16   LDA #$15
04:8419   8  16   STA $000A,X
04:841C   8  16   LDA #$06
04:841E   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:8421   8  16   REP #$20
04:8423  16  16   TDC
04:8424  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:8427  16  16   TXA
04:8428  16  16   STA $7FCDA7       ; Cache the child address in $7FCDA7.
04:842C  16  16   SEP #$20
```

### 04:842E

Chassis creation order, ID $14 subtype $04

```asm
; Source    M   X   Instruction       Interpretation
04:842E   8  16   JSL $00DAE5
04:8432   8  16   BNE $04:842E      ; Repeat this allocation immediately on failure.
04:8434   8  16   INC $0000,X       ; Activate the returned slot.
04:8437   8  16   LDA #$14
04:8439   8  16   STA $000A,X
04:843C   8  16   LDA #$04
04:843E   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:8441   8  16   REP #$20
04:8443  16  16   TDC
04:8444  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:8447  16  16   TXA
04:8448  16  16   STA $7FCDA3       ; Cache the child address in $7FCDA3.
04:844C  16  16   SEP #$20
```

### 04:844E

Chassis creation order, ID $15 subtype $04

```asm
; Source    M   X   Instruction       Interpretation
04:844E   8  16   JSL $00DAE5
04:8452   8  16   BNE $04:846E      ; Skip this allocation on failure.
04:8454   8  16   INC $0000,X       ; Activate the returned slot.
04:8457   8  16   LDA #$15
04:8459   8  16   STA $000A,X
04:845C   8  16   LDA #$04
04:845E   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:8461   8  16   REP #$20
04:8463  16  16   TDC
04:8464  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:8467  16  16   TXA
04:8468  16  16   STA $7FCDAB       ; Cache the child address in $7FCDAB.
04:846C  16  16   SEP #$20
```

### 04:846E

Chassis creation order, ID $15 subtype $08

```asm
; Source    M   X   Instruction       Interpretation
04:846E   8  16   JSL $00DAE5
04:8472   8  16   BNE $04:848E      ; Skip this allocation on failure.
04:8474   8  16   INC $0000,X       ; Activate the returned slot.
04:8477   8  16   LDA #$15
04:8479   8  16   STA $000A,X
04:847C   8  16   LDA #$08
04:847E   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:8481   8  16   REP #$20
04:8483  16  16   TDC
04:8484  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:8487  16  16   TXA
04:8488  16  16   STA $7FCDA9       ; Cache the child address in $7FCDA9.
04:848C  16  16   SEP #$20
```

### 04:848E

Chassis creation order, ID $15 subtype $0A

```asm
; Source    M   X   Instruction       Interpretation
04:848E   8  16   JSL $00DAE5
04:8492   8  16   BNE $04:848E      ; Repeat this allocation immediately on failure.
04:8494   8  16   INC $0000,X       ; Activate the returned slot.
04:8497   8  16   LDA #$15
04:8499   8  16   STA $000A,X
04:849C   8  16   LDA #$0A
04:849E   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:84A1   8  16   REP #$20
04:84A3  16  16   TDC
04:84A4  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:84A7  16  16   TXA
04:84A8  16  16   STA $7FCDAD       ; Cache the child address in $7FCDAD.
04:84AC  16  16   SEP #$20
```

### 04:84AE

Chassis creation order, ID $14 subtype $06

```asm
; Source    M   X   Instruction       Interpretation
04:84AE   8  16   JSL $00DAE5
04:84B2   8  16   BNE $04:84C9      ; Skip this allocation on failure.
04:84B4   8  16   INC $0000,X       ; Activate the returned slot.
04:84B7   8  16   LDA #$14
04:84B9   8  16   STA $000A,X
04:84BC   8  16   LDA #$06
04:84BE   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:84C1   8  16   REP #$20
04:84C3  16  16   TDC
04:84C4  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:84C7  16  16   SEP #$20
```

### 04:84C9

Chassis creation order, ID $15 subtype $0C

```asm
; Source    M   X   Instruction       Interpretation
04:84C9   8  16   JSL $00DAE5
04:84CD   8  16   BNE $04:84E4      ; Skip this allocation on failure.
04:84CF   8  16   INC $0000,X       ; Activate the returned slot.
04:84D2   8  16   LDA #$15
04:84D4   8  16   STA $000A,X
04:84D7   8  16   LDA #$0C
04:84D9   8  16   STA $000B,X       ; Subtype is already a byte offset.
04:84DC   8  16   REP #$20
04:84DE  16  16   TDC
04:84DF  16  16   STA $0033,X       ; Store the current chassis direct page as owner.
04:84E2  16  16   SEP #$20
```

### 04:84E4

Chassis publishes one history entry after updating

```asm
; Source    M   X   Instruction       Interpretation
04:84E4   8  16   SEP #$30          ; Restore narrow indexes, clear both actions and enter the active path.
04:84E6   8   8   STZ $02
04:84E8   8   8   STZ $03
04:84EA   8   8   LDX $02
04:84EC   8   8   JSR ($850E,X)     ; Dispatch current chassis action.
04:84EF   8   8   LDA $7FCD90
04:84F3   8   8   CLC
04:84F4   8   8   ADC #$04
04:84F6   8   8   AND #$0F          ; Advance by four modulo sixteen.
04:84F8   8   8   STA $7FCD90
04:84FC   8   8   TAX
04:84FD   8   8   REP #$20
04:84FF  16   8   LDA $05
04:8501  16   8   STA $7FCD91,X     ; Write X and Y to the new record.
04:8505  16   8   LDA $08
04:8507  16   8   STA $7FCD93,X
04:850B  16   8   SEP #$20
04:850D   8   8   RTS
```

### 04:8854

Request detachment of subtype $00

```asm
; Source    M   X   Instruction       Interpretation
04:8854   8   8   REP #$30
04:8856  16  16   LDA $7FCDA1
04:885A  16  16   TAX
04:885B  16  16   LDA $0000,X
04:885E  16  16   BEQ $04:8869      ; Refuse a free cached slot.
04:8860  16  16   LDA #$0004
04:8863  16  16   STA $0001,X       ; Write +$01 = $04 and +$02 = $00 together.
04:8866  16  16   SEP #$31
04:8868   8   8   RTS
```

### 04:8869

Request detachment of subtype $00

```asm
; Source    M   X   Instruction       Interpretation
04:8869   8   8   SEP #$30
04:886B   8   8   CLC               ; Carry clear reports refusal.
04:886C   8   8   RTS
```

### 04:886D

Request detachment of $02 and $04

```asm
; Source    M   X   Instruction       Interpretation
04:886D   8   8   REP #$30
04:886F  16  16   LDA $7FCDA7
04:8873  16  16   TAX
04:8874  16  16   LDA $000A,X
04:8877  16  16   AND #$00FF
04:887A  16  16   CMP #$0015
04:887D  16  16   BNE $04:888E      ; An ID other than $15 at CDA7 bypasses both occupancy tests.
04:887F  16  16   LDA $0000,X
04:8882  16  16   BNE $04:88A7      ; Refuse while the $15 slot at CDA7 is active.
04:8884  16  16   LDA $7FCDA5
04:8888  16  16   TAX
04:8889  16  16   LDA $0000,X
04:888C  16  16   BEQ $04:88A7      ; Also refuse a free CDA5 on this path.
04:888E  16  16   LDA $7FCDA5
04:8892  16  16   TAX
04:8893  16  16   LDA #$0004
04:8896  16  16   STA $0001,X       ; Switch CDA5 to lifecycle $04, action zero.
04:8899  16  16   LDA $7FCDAB
04:889D  16  16   TAX
04:889E  16  16   LDA #$0004
04:88A1  16  16   STA $0001,X       ; Switch CDAB without a separate occupancy test.
04:88A4  16  16   SEP #$31
04:88A6   8   8   RTS
```

### 04:88A7

Request detachment of $02 and $04

```asm
; Source    M   X   Instruction       Interpretation
04:88A7   8   8   SEP #$30
04:88A9   8   8   CLC               ; Return carry clear.
04:88AA   8   8   RTS
```

### 04:88AB

Request detachment of $06 and $08

```asm
; Source    M   X   Instruction       Interpretation
04:88AB   8   8   REP #$30
04:88AD  16  16   LDA $7FCDA7
04:88B1  16  16   TAX
04:88B2  16  16   LDA $0000,X
04:88B5  16  16   BEQ $04:88CB      ; Refuse when CDA7 has a zero leading word.
04:88B7  16  16   LDA #$0004
04:88BA  16  16   STA $0001,X       ; Set CDA7 to detach and reset its action.
04:88BD  16  16   LDA $7FCDA9
04:88C1  16  16   TAX
04:88C2  16  16   LDA #$0004
04:88C5  16  16   STA $0001,X       ; Write CDA9 without a separate occupancy test.
04:88C8  16  16   SEP #$31
04:88CA   8   8   RTS
```

### 04:88CB

Request detachment of $06 and $08

```asm
; Source    M   X   Instruction       Interpretation
04:88CB   8   8   SEP #$30
04:88CD   8   8   CLC               ; Return carry clear.
04:88CE   8   8   RTS
```

### 04:895C

Chassis teardown

```asm
; Source    M   X   Instruction       Interpretation
04:895C   8   8   LDX $02
04:895E   8   8   JMP ($8961,X)     ; Use +$02 as an even offset.
```

### 04:8969

Timed detach requests

```asm
; Source    M   X   Instruction       Interpretation
04:8969   8   8   STZ $0E
04:896B   8   8   JSR $88AB         ; Request $06 and $08. The caller does not branch on carry.
04:896E   8   8   LDA #$3C
04:8970   8   8   STA $18
04:8972   8   8   LDA #$02
04:8974   8   8   STA $02
04:8976   8   8   DEC $18           ; Decrement $3C on the entry call itself.
04:8978   8   8   BNE $04:8985
04:897A   8   8   JSR $886D         ; After 59 additional decrements request $02 and $04.
04:897D   8   8   LDA #$1E
04:897F   8   8   STA $18           ; Start a separate 30-update wait.
04:8981   8   8   LDA #$04
04:8983   8   8   STA $02
04:8985   8   8   RTS
```

### 04:8986

Timed detach requests

```asm
; Source    M   X   Instruction       Interpretation
04:8986   8   8   DEC $18
04:8988   8   8   BNE $04:8993
04:898A   8   8   JSR $8854         ; Request subtype zero and advance even on refusal.
04:898D   8   8   LDA #$06
04:898F   8   8   STA $02
04:8991   8   8   STZ $03           ; Enter phase $06 with subaction zero.
04:8993   8   8   RTS
```

### 04:8B42

Chassis pose change

```asm
; Source    M   X   Instruction       Interpretation
04:8B42   8   8   PHX
04:8B43   8   8   LDX $37
04:8B45   8   8   STX $38           ; Save the previous pose before installing A.
04:8B47   8   8   STA $37           ; The children compare these two bytes.
04:8B49   8   8   PLX
04:8B4A   8   8   RTS
```

### 04:8B4B

Component subtype selection

```asm
; Source    M   X   Instruction       Interpretation
04:8B4B   8   8   LDX $0B           ; Chassis writes even values $00 through $0C. No local bounds check.
04:8B4D   8   8   JSR ($8B51,X)     ; Indexed JSR consumes a bank $04 word.
04:8B50   8   8   RTL               ; Return across banks to the RTS bridge.
```

### 04:8B5F

Subtype $00 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8B5F   8   8   LDX $01
04:8B61   8   8   JSR ($8B69,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8B64

Subtype $00 common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8B64   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8B68   8   8   RTS
```

### 04:8B6F

Subtype $00 initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8B6F   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8B73   8   8   REP #$20
04:8B75  16   8   LDA #$C3FD
04:8B78  16   8   STA $20           ; Store the bank $06 contact descriptor word.
04:8B7A  16   8   SEP #$20
04:8B7C   8   8   LDA #$FF
04:8B7E   8   8   STA $27           ; Initialize +$27 to $FF, +$26 to two and +$28 to zero.
04:8B80   8   8   LDA #$02
04:8B82   8   8   STA $26
04:8B84   8   8   STZ $28
04:8B86   8   8   STZ $37           ; Clear the display gate.
04:8B88   8   8   LDA #$04
04:8B8A   8   8   STA $12
04:8B8C   8   8   LDA #$19
04:8B8E   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8B92

Subtype $00 active history follower

```asm
; Source    M   X   Instruction       Interpretation
04:8B92   8   8   LDA $7FCD90
04:8B96   8   8   SEC
04:8B97   8   8   SBC #$04          ; Subtract four bytes from the history cursor, wrapping modulo sixteen.
04:8B99   8   8   AND #$0F
04:8B9B   8   8   TAX
04:8B9C   8   8   REP #$20
04:8B9E  16   8   LDA $7FCD91,X
04:8BA2  16   8   STA $05           ; Copy the selected integer X.
04:8BA4  16   8   LDA $7FCD93,X
04:8BA8  16   8   STA $08           ; Copy integer Y from the same record.
04:8BAA  16   8   REP #$10
04:8BAC  16  16   LDX $33
04:8BAE  16  16   SEP #$20
04:8BB0   8  16   LDA $0011,X
04:8BB3   8  16   ORA #$01
04:8BB5   8  16   STA $11           ; Copy owner flags with bit zero forced on.
04:8BB7   8  16   LDA $0039,X
04:8BBA   8  16   SEP #$10
04:8BBC   8   8   BNE $04:8BC6      ; A nonzero owner +$39 skips contact checks here.
04:8BBE   8   8   JSL $08D752
04:8BC2   8   8   JSL $08D79A       ; This variant also runs the second interaction helper.
04:8BC6   8   8   LDX $02
04:8BC8   8   8   JSR ($8BD0,X)     ; Use the local action byte as a word-table offset.
04:8BCB   8   8   JSL $08C673       ; Advance the sequence after action processing.
04:8BCF   8   8   RTS
```

### 04:8CC8

Subtype $02 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8CC8   8   8   LDX $01
04:8CCA   8   8   JSR ($8CD2,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8CCD

Subtype $02 common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8CCD   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8CD1   8   8   RTS
```

### 04:8CD8

Subtype $02 initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8CD8   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8CDC   8   8   STZ $37
04:8CDE   8   8   LDA #$04
04:8CE0   8   8   STA $12
04:8CE2   8   8   LDA #$1A
04:8CE4   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8CE8

Subtype $02 active history follower

```asm
; Source    M   X   Instruction       Interpretation
04:8CE8   8   8   LDA $7FCD90
04:8CEC   8   8   SEC
04:8CED   8   8   SBC #$04          ; Subtract four bytes from the history cursor, wrapping modulo sixteen.
04:8CEF   8   8   AND #$0F
04:8CF1   8   8   TAX
04:8CF2   8   8   REP #$20
04:8CF4  16   8   LDA $7FCD91,X
04:8CF8  16   8   STA $05           ; Copy the selected integer X.
04:8CFA  16   8   LDA $7FCD93,X
04:8CFE  16   8   STA $08           ; Copy integer Y from the same record.
04:8D00  16   8   REP #$10
04:8D02  16  16   LDX $33
04:8D04  16  16   SEP #$20
04:8D06   8  16   LDA $0011,X
04:8D09   8  16   ORA #$01
04:8D0B   8  16   STA $11           ; Copy owner flags with bit zero forced on.
04:8D0D   8  16   SEP #$10
04:8D0F   8   8   LDX $02
04:8D11   8   8   JSR ($8D19,X)     ; Use the local action byte as a word-table offset.
04:8D14   8   8   JSL $08C673       ; Advance the sequence after action processing.
04:8D18   8   8   RTS
```

### 04:8D5D

Subtype $04 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8D5D   8   8   LDX $01
04:8D5F   8   8   JSR ($8D67,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8D62

Subtype $04 common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8D62   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8D66   8   8   RTS
```

### 04:8D6D

Subtype $04 initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8D6D   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8D71   8   8   STZ $37
04:8D73   8   8   LDA #$04
04:8D75   8   8   STA $12
04:8D77   8   8   LDA #$1B
04:8D79   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8D7D

Subtype $04 active history follower

```asm
; Source    M   X   Instruction       Interpretation
04:8D7D   8   8   LDA $7FCD90
04:8D81   8   8   SEC
04:8D82   8   8   SBC #$04          ; Subtract four bytes from the history cursor, wrapping modulo sixteen.
04:8D84   8   8   AND #$0F
04:8D86   8   8   TAX
04:8D87   8   8   REP #$20
04:8D89  16   8   LDA $7FCD91,X
04:8D8D  16   8   STA $05           ; Copy the selected integer X.
04:8D8F  16   8   LDA $7FCD93,X
04:8D93  16   8   STA $08           ; Copy integer Y from the same record.
04:8D95  16   8   REP #$10
04:8D97  16  16   LDX $33
04:8D99  16  16   SEP #$20
04:8D9B   8  16   LDA $0011,X
04:8D9E   8  16   ORA #$01
04:8DA0   8  16   STA $11           ; Copy owner flags with bit zero forced on.
04:8DA2   8  16   SEP #$10
04:8DA4   8   8   LDX $02
04:8DA6   8   8   JSR ($8DAE,X)     ; Use the local action byte as a word-table offset.
04:8DA9   8   8   JSL $08C673       ; Advance the sequence after action processing.
04:8DAD   8   8   RTS
```

### 04:8DF2

Subtype $06 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8DF2   8   8   LDX $01
04:8DF4   8   8   JSR ($8E0B,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8DF7

Subtype $06 common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8DF7   8   8   REP #$10
04:8DF9   8  16   LDX $33
04:8DFB   8  16   LDA $0039,X       ; Read the owner gate again after the lifecycle call.
04:8DFE   8  16   SEP #$10
04:8E00   8   8   BNE $04:8E06
04:8E02   8   8   JSL $08D752       ; Second possible contact call on active updates. Damage depends on helper state.
04:8E06   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8E0A   8   8   RTS
```

### 04:8E11

Subtype $06 initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8E11   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8E15   8   8   REP #$20
04:8E17  16   8   LDA #$C411
04:8E1A  16   8   STA $20           ; Store the bank $06 contact descriptor word.
04:8E1C  16   8   SEP #$20
04:8E1E   8   8   LDA #$FF
04:8E20   8   8   STA $27           ; Initialize +$27 to $FF, +$26 to two and +$28 to zero.
04:8E22   8   8   LDA #$02
04:8E24   8   8   STA $26
04:8E26   8   8   STZ $28
04:8E28   8   8   STZ $37           ; Clear the display gate.
04:8E2A   8   8   LDA #$04
04:8E2C   8   8   STA $12
04:8E2E   8   8   LDA #$1C
04:8E30   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8E34

Subtype $06 active history follower

```asm
; Source    M   X   Instruction       Interpretation
04:8E34   8   8   LDA $7FCD90
04:8E38   8   8   SEC
04:8E39   8   8   SBC #$08          ; Subtract eight bytes from the history cursor, wrapping modulo sixteen.
04:8E3B   8   8   AND #$0F
04:8E3D   8   8   TAX
04:8E3E   8   8   REP #$20
04:8E40  16   8   LDA $7FCD91,X
04:8E44  16   8   STA $05           ; Copy the selected integer X.
04:8E46  16   8   LDA $7FCD93,X
04:8E4A  16   8   STA $08           ; Copy integer Y from the same record.
04:8E4C  16   8   REP #$10
04:8E4E  16  16   LDX $33
04:8E50  16  16   SEP #$20
04:8E52   8  16   LDA $0011,X
04:8E55   8  16   ORA #$01
04:8E57   8  16   STA $11           ; Copy owner flags with bit zero forced on.
04:8E59   8  16   LDA $0039,X
04:8E5C   8  16   SEP #$10
04:8E5E   8   8   BNE $04:8E64      ; A nonzero owner +$39 skips contact checks here.
04:8E60   8   8   JSL $08D752
04:8E64   8   8   LDX $02
04:8E66   8   8   JSR ($8E6E,X)     ; Use the local action byte as a word-table offset.
04:8E69   8   8   JSL $08C673       ; Advance the sequence after action processing.
04:8E6D   8   8   RTS
```

### 04:8EB2

Subtype $08 lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8EB2   8   8   LDX $01
04:8EB4   8   8   JSR ($8ECB,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8EB7

Subtype $08 common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8EB7   8   8   REP #$10
04:8EB9   8  16   LDX $33
04:8EBB   8  16   LDA $0039,X       ; Read the owner gate again after the lifecycle call.
04:8EBE   8  16   SEP #$10
04:8EC0   8   8   BNE $04:8EC6
04:8EC2   8   8   JSL $08D752       ; Second possible contact call on active updates. Damage depends on helper state.
04:8EC6   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8ECA   8   8   RTS
```

### 04:8ED1

Subtype $08 initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8ED1   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8ED5   8   8   REP #$20
04:8ED7  16   8   LDA #$C407
04:8EDA  16   8   STA $20           ; Store the bank $06 contact descriptor word.
04:8EDC  16   8   SEP #$20
04:8EDE   8   8   LDA #$FF
04:8EE0   8   8   STA $27           ; Initialize +$27 to $FF, +$26 to two and +$28 to zero.
04:8EE2   8   8   LDA #$02
04:8EE4   8   8   STA $26
04:8EE6   8   8   STZ $28
04:8EE8   8   8   STZ $37           ; Clear the display gate.
04:8EEA   8   8   LDA #$04
04:8EEC   8   8   STA $12
04:8EEE   8   8   LDA #$1D
04:8EF0   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8EF4

Subtype $08 active history follower

```asm
; Source    M   X   Instruction       Interpretation
04:8EF4   8   8   LDA $7FCD90
04:8EF8   8   8   SEC
04:8EF9   8   8   SBC #$08          ; Subtract eight bytes from the history cursor, wrapping modulo sixteen.
04:8EFB   8   8   AND #$0F
04:8EFD   8   8   TAX
04:8EFE   8   8   REP #$20
04:8F00  16   8   LDA $7FCD91,X
04:8F04  16   8   STA $05           ; Copy the selected integer X.
04:8F06  16   8   LDA $7FCD93,X
04:8F0A  16   8   STA $08           ; Copy integer Y from the same record.
04:8F0C  16   8   REP #$10
04:8F0E  16  16   LDX $33
04:8F10  16  16   SEP #$20
04:8F12   8  16   LDA $0011,X
04:8F15   8  16   ORA #$01
04:8F17   8  16   STA $11           ; Copy owner flags with bit zero forced on.
04:8F19   8  16   LDA $0039,X
04:8F1C   8  16   SEP #$10
04:8F1E   8   8   BNE $04:8F24      ; A nonzero owner +$39 skips contact checks here.
04:8F20   8   8   JSL $08D752
04:8F24   8   8   LDX $02
04:8F26   8   8   JSR ($8F2E,X)     ; Use the local action byte as a word-table offset.
04:8F29   8   8   JSL $08C673       ; Advance the sequence after action processing.
04:8F2D   8   8   RTS
```

### 04:8FA0

Subtype $0A lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8FA0   8   8   LDX $01
04:8FA2   8   8   JSR ($8FAA,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8FA5

Subtype $0A common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8FA5   8   8   JSL $04914E       ; Run the common visibility gate after lifecycle handling, including retirement.
04:8FA9   8   8   RTS
```

### 04:8FB0

Subtype $0A initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8FB0   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8FB4   8   8   REP #$20
04:8FB6  16   8   LDA #$C41B
04:8FB9  16   8   STA $20           ; Store the bank $06 contact descriptor word.
04:8FBB  16   8   SEP #$20
04:8FBD   8   8   LDA #$FF
04:8FBF   8   8   STA $27           ; Initialize +$27 to $FF, +$26 to two and +$28 to zero.
04:8FC1   8   8   LDA #$02
04:8FC3   8   8   STA $26
04:8FC5   8   8   STZ $28
04:8FC7   8   8   STZ $37           ; Clear the display gate.
04:8FC9   8   8   LDA #$04
04:8FCB   8   8   STA $12
04:8FCD   8   8   LDA #$29
04:8FCF   8   8   JSL $08C690       ; Select the initial sequence.
```

### 04:8C59

Subtype $0C lifecycle

```asm
; Source    M   X   Instruction       Interpretation
04:8C59   8   8   LDX $01
04:8C5B   8   8   JSR ($8C63,X)     ; Select initialize, active or retirement by +$01.
```

### 04:8C5E

Subtype $0C common tail

```asm
; Source    M   X   Instruction       Interpretation
04:8C5E   8  16   JSL $04914E       ; The waiting path leaves X16 here. Other paths can return X8. This tail has no width-sensitive operand.
04:8C62   8  16   RTS
```

### 04:8C69

Subtype $0C initialization

```asm
; Source    M   X   Instruction       Interpretation
04:8C69   8   8   JSL $00DA22       ; Initialize the actor through $00DA22 and continue into its active code.
04:8C6D   8   8   LDA #$02
04:8C6F   8   8   STA $12
04:8C71   8   8   LDA #$28
04:8C73   8   8   JSL $08C690
04:8C77   8   8   STZ $02           ; Start owner polling at action zero.
```

### 04:8BD6

Subtype $00 waits, emits and enters pose following

```asm
; Source    M   X   Instruction       Interpretation
04:8BD6   8   8   REP #$10
04:8BD8   8  16   LDX $33
04:8BDA   8  16   LDA $000E,X
04:8BDD   8  16   BEQ $04:8BE9      ; Wait for nonzero chassis +$0E.
04:8BDF   8  16   LDA #$02
04:8BE1   8  16   STA $02
04:8BE3   8  16   STZ $35           ; Initialize the emission index and first countdown of one.
04:8BE5   8  16   LDA #$01
04:8BE7   8  16   STA $36
04:8BE9   8  16   SEP #$10
04:8BEB   8   8   RTS
```

### 04:8BEC

Subtype $00 waits, emits and enters pose following

```asm
; Source    M   X   Instruction       Interpretation
04:8BEC   8   8   REP #$30
04:8BEE  16  16   LDX $33
04:8BF0  16  16   LDA $0001,X
04:8BF3  16  16   CMP #$0602        ; Test owner lifecycle $02 and action $06 as one word.
04:8BF6  16  16   SEP #$20
04:8BF8   8  16   BNE $04:8C00
04:8BFA   8  16   LDA #$04
04:8BFC   8  16   STA $02           ; Queue pose mode and reset its separate index.
04:8BFE   8  16   STZ $03
04:8C00   8  16   SEP #$10
04:8C02   8   8   LDA $09CC
04:8C05   8   8   AND #$01
04:8C07   8   8   BNE $04:8C0F      ; On even global ticks also run both emitters, including a transition tick.
04:8C09   8   8   JSR $9096
04:8C0C   8   8   JSR $90D7         ; Timed type 1 ID $2B attempt follows the independent ID $16 attempt.
04:8C0F   8   8   RTS
```

### 04:8C10

Subtype $00 waits, emits and enters pose following

```asm
; Source    M   X   Instruction       Interpretation
04:8C10   8   8   LDX $03
04:8C12   8   8   JMP ($8C15,X)     ; Pose mode uses +$03 because +$02 is the outer action.
```

### 04:8C79

Subtype $0C copies current chassis position

```asm
; Source    M   X   Instruction       Interpretation
04:8C79   8   8   REP #$30
04:8C7B  16  16   LDX $33
04:8C7D  16  16   LDA $0005,X
04:8C80  16  16   STA $05           ; Copy integer X and Y without history delay.
04:8C82  16  16   LDA $0008,X
04:8C85  16  16   STA $08
04:8C87  16  16   SEP #$20
04:8C89   8  16   LDA $0011,X
04:8C8C   8  16   ORA #$01
04:8C8E   8  16   STA $11           ; Use chassis flags with bit zero set.
04:8C90   8  16   SEP #$10
04:8C92   8   8   LDX $02
04:8C94   8   8   JMP ($8C97,X)     ; Dispatch +$02.
```

### 04:8C9D

Wait for owner visibility

```asm
; Source    M   X   Instruction       Interpretation
04:8C9D   8   8   REP #$10
04:8C9F   8  16   LDX $33
04:8CA1   8  16   LDA $000E,X
04:8CA4   8  16   BEQ $04:8CAA      ; Nonzero chassis +$0E advances the action.
04:8CA6   8  16   LDA #$02
04:8CA8   8  16   STA $02
04:8CAA   8  16   LDA $0000,X
04:8CAD   8  16   BNE $04:8CB3      ; Independently test owner activity. A zero byte schedules retirement.
04:8CAF   8  16   LDA #$04
04:8CB1   8  16   STA $01
04:8CB3   8  16   REP #$10          ; REP leaves X16 on this return.
04:8CB5   8  16   RTS
```

### 04:8CB6

Advance until the sequence end flag

```asm
; Source    M   X   Instruction       Interpretation
04:8CB6   8   8   LDA $0F
04:8CB8   8   8   BPL $04:8CBE      ; Test bit seven before advancing. A set bit queues action four.
04:8CBA   8   8   LDA #$04
04:8CBC   8   8   STA $02
04:8CBE   8   8   JSL $08C673
04:8CC2   8   8   RTS
```

### 04:8CC3

Advance until the sequence end flag

```asm
; Source    M   X   Instruction       Interpretation
04:8CC3   8   8   JSL $00DB5C       ; Retire on action four or lifecycle four.
04:8CC7   8   8   RTS
```

### 04:8C21

Subtype $00 pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:8C21   8   8   REP #$10
04:8C23   8  16   LDX $33
04:8C25   8  16   LDA $0037,X
04:8C28   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:8C2B   8  16   SEP #$10
04:8C2D   8   8   BEQ $04:8C31      ; Equal poses leave the selector at zero.
04:8C2F   8   8   STA $03           ; Queue the new pose in +$03 for a subsequent dispatch.
04:8C31   8   8   RTS
```

### 04:8C32

Subtype $00 pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:8C32   8   8   LDA #$19
04:8C34   8   8   JSL $08C690       ; Select sequence $19.
04:8C38   8   8   STZ $03           ; Clear +$03 to resume polling.
04:8C3A   8   8   RTS
```

### 04:8C3B

Subtype $00 pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:8C3B   8   8   LDA #$0A
04:8C3D   8   8   JSL $08C690       ; Select sequence $0A.
04:8C41   8   8   STZ $03           ; Clear +$03 to resume polling.
04:8C43   8   8   RTS
```

### 04:8C44

Subtype $00 pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:8C44   8   8   LDA #$0B
04:8C46   8   8   JSL $08C690       ; Select sequence $0B.
04:8C4A   8   8   STZ $03           ; Clear +$03 to resume polling.
04:8C4C   8   8   RTS
```

### 04:8C4D

Subtype $00 pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:8C4D   8   8   STZ $03           ; Offset eight returns to polling without a sequence change.
04:8C4F   8   8   RTS
```

### 04:8C50

Subtype $00 pose $0A

```asm
; Source    M   X   Instruction       Interpretation
04:8C50   8   8   LDA #$0C
04:8C52   8   8   JSL $08C690       ; Select sequence $0C.
04:8C56   8   8   STZ $03           ; Clear +$03 to resume polling.
04:8C58   8   8   RTS
```

### 04:8D25

Subtype $02 pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:8D25   8   8   REP #$10
04:8D27   8  16   LDX $33
04:8D29   8  16   LDA $0037,X
04:8D2C   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:8D2F   8  16   SEP #$10
04:8D31   8   8   BEQ $04:8D35      ; Equal poses leave the selector at zero.
04:8D33   8   8   STA $02           ; Queue the new pose in +$02 for a subsequent dispatch.
04:8D35   8   8   RTS
```

### 04:8D36

Subtype $02 pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:8D36   8   8   LDA #$1A
04:8D38   8   8   JSL $08C690       ; Select sequence $1A.
04:8D3C   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8D3E   8   8   RTS
```

### 04:8D3F

Subtype $02 pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:8D3F   8   8   LDA #$0D
04:8D41   8   8   JSL $08C690       ; Select sequence $0D.
04:8D45   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8D47   8   8   RTS
```

### 04:8D48

Subtype $02 pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:8D48   8   8   LDA #$0E
04:8D4A   8   8   JSL $08C690       ; Select sequence $0E.
04:8D4E   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8D50   8   8   RTS
```

### 04:8D51

Subtype $02 pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:8D51   8   8   STZ $02           ; Offset eight returns to polling without a sequence change.
04:8D53   8   8   RTS
```

### 04:8D54

Subtype $02 pose $0A

```asm
; Source    M   X   Instruction       Interpretation
04:8D54   8   8   LDA #$0F
04:8D56   8   8   JSL $08C690       ; Select sequence $0F.
04:8D5A   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8D5C   8   8   RTS
```

### 04:8DBA

Subtype $04 pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:8DBA   8   8   REP #$10
04:8DBC   8  16   LDX $33
04:8DBE   8  16   LDA $0037,X
04:8DC1   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:8DC4   8  16   SEP #$10
04:8DC6   8   8   BEQ $04:8DCA      ; Equal poses leave the selector at zero.
04:8DC8   8   8   STA $02           ; Queue the new pose in +$02 for a subsequent dispatch.
04:8DCA   8   8   RTS
```

### 04:8DCB

Subtype $04 pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:8DCB   8   8   LDA #$1B
04:8DCD   8   8   JSL $08C690       ; Select sequence $1B.
04:8DD1   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8DD3   8   8   RTS
```

### 04:8DD4

Subtype $04 pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:8DD4   8   8   LDA #$10
04:8DD6   8   8   JSL $08C690       ; Select sequence $10.
04:8DDA   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8DDC   8   8   RTS
```

### 04:8DDD

Subtype $04 pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:8DDD   8   8   LDA #$11
04:8DDF   8   8   JSL $08C690       ; Select sequence $11.
04:8DE3   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8DE5   8   8   RTS
```

### 04:8DE6

Subtype $04 pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:8DE6   8   8   STZ $02           ; Offset eight returns to polling without a sequence change.
04:8DE8   8   8   RTS
```

### 04:8DE9

Subtype $04 pose $0A

```asm
; Source    M   X   Instruction       Interpretation
04:8DE9   8   8   LDA #$12
04:8DEB   8   8   JSL $08C690       ; Select sequence $12.
04:8DEF   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8DF1   8   8   RTS
```

### 04:8E7A

Subtype $06 pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:8E7A   8   8   REP #$10
04:8E7C   8  16   LDX $33
04:8E7E   8  16   LDA $0037,X
04:8E81   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:8E84   8  16   SEP #$10
04:8E86   8   8   BEQ $04:8E8A      ; Equal poses leave the selector at zero.
04:8E88   8   8   STA $02           ; Queue the new pose in +$02 for a subsequent dispatch.
04:8E8A   8   8   RTS
```

### 04:8E8B

Subtype $06 pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:8E8B   8   8   LDA #$1C
04:8E8D   8   8   JSL $08C690       ; Select sequence $1C.
04:8E91   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8E93   8   8   RTS
```

### 04:8E94

Subtype $06 pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:8E94   8   8   LDA #$13
04:8E96   8   8   JSL $08C690       ; Select sequence $13.
04:8E9A   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8E9C   8   8   RTS
```

### 04:8E9D

Subtype $06 pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:8E9D   8   8   LDA #$14
04:8E9F   8   8   JSL $08C690       ; Select sequence $14.
04:8EA3   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8EA5   8   8   RTS
```

### 04:8EA6

Subtype $06 pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:8EA6   8   8   STZ $02           ; Offset eight returns to polling without a sequence change.
04:8EA8   8   8   RTS
```

### 04:8EA9

Subtype $06 pose $0A

```asm
; Source    M   X   Instruction       Interpretation
04:8EA9   8   8   LDA #$15
04:8EAB   8   8   JSL $08C690       ; Select sequence $15.
04:8EAF   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8EB1   8   8   RTS
```

### 04:8F3A

Subtype $08 pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:8F3A   8   8   REP #$10
04:8F3C   8  16   LDX $33
04:8F3E   8  16   LDA $0037,X
04:8F41   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:8F44   8  16   SEP #$10
04:8F46   8   8   BEQ $04:8F4A      ; Equal poses leave the selector at zero.
04:8F48   8   8   STA $02           ; Queue the new pose in +$02 for a subsequent dispatch.
04:8F4A   8   8   RTS
```

### 04:8F4B

Subtype $08 pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:8F4B   8   8   LDA #$1D
04:8F4D   8   8   JSL $08C690       ; Select sequence $1D.
04:8F51   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8F53   8   8   RTS
```

### 04:8F54

Subtype $08 pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:8F54   8   8   LDA #$16
04:8F56   8   8   JSL $08C690       ; Select sequence $16.
04:8F5A   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8F5C   8   8   RTS
```

### 04:8F5D

Subtype $08 pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:8F5D   8   8   LDA #$17
04:8F5F   8   8   JSL $08C690       ; Select sequence $17.
04:8F63   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8F65   8   8   RTS
```

### 04:8F66

Subtype $08 pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:8F66   8   8   STZ $02           ; Offset eight returns to polling without a sequence change.
04:8F68   8   8   RTS
```

### 04:8F69

Subtype $08 pose $0A

```asm
; Source    M   X   Instruction       Interpretation
04:8F69   8   8   LDA #$18
04:8F6B   8   8   JSL $08C690       ; Select sequence $18.
04:8F6F   8   8   STZ $02           ; Clear +$02 to resume polling.
04:8F71   8   8   RTS
```

### 04:901E

Subtype $0A pose sampling

```asm
; Source    M   X   Instruction       Interpretation
04:901E   8   8   REP #$10
04:9020   8  16   LDX $33
04:9022   8  16   LDA $0037,X
04:9025   8  16   CMP $0038,X       ; Compare owner +$37 with +$38.
04:9028   8  16   SEP #$10
04:902A   8   8   BEQ $04:902E      ; Equal poses leave the selector at zero.
04:902C   8   8   STA $02           ; Queue the new pose in +$02 for a subsequent dispatch.
04:902E   8   8   RTS
```

### 04:902F

Subtype $0A pose $02

```asm
; Source    M   X   Instruction       Interpretation
04:902F   8   8   LDA #$29
04:9031   8   8   JSL $08C690       ; Select sequence $29.
04:9035   8   8   STZ $02           ; Clear +$02 to resume polling.
04:9037   8   8   RTS
```

### 04:9038

Subtype $0A pose $04

```asm
; Source    M   X   Instruction       Interpretation
04:9038   8   8   LDA #$1E
04:903A   8   8   JSL $08C690       ; Select sequence $1E.
04:903E   8   8   STZ $02           ; Clear +$02 to resume polling.
04:9040   8   8   RTS
```

### 04:9041

Subtype $0A pose $06

```asm
; Source    M   X   Instruction       Interpretation
04:9041   8   8   LDA #$22
04:9043   8   8   JSL $08C690       ; Select sequence $22.
04:9047   8   8   STZ $02           ; Clear +$02 to resume polling.
04:9049   8   8   RTS
```

### 04:904A

Subtype $0A pose reset

```asm
; Source    M   X   Instruction       Interpretation
04:904A   8   8   STZ $02           ; Offset eight returns to polling without a sequence change.
04:904C   8   8   RTS
```

### 04:8F72

Shared detachment

```asm
; Source    M   X   Instruction       Interpretation
04:8F72   8   8   LDX $02
04:8F74   8   8   JMP ($8F77,X)     ; The paired owner store supplies action zero on entry.
```

### 04:8F7B

Detach, accelerate and test removal

```asm
; Source    M   X   Instruction       Interpretation
04:8F7B   8   8   INC $37           ; Enable alternate-tick visibility.
04:8F7D   8   8   REP #$20
04:8F7F  16   8   STZ $1A           ; Reset both velocity words.
04:8F81  16   8   STZ $1C
04:8F83  16   8   SEP #$20
04:8F85   8   8   LDA #$40
04:8F87   8   8   STA $1E           ; Set the acceleration magnitude to $40.
04:8F89   8   8   LDA #$02
04:8F8B   8   8   STA $02
04:8F8D   8   8   JSL $00D98D       ; Immediately subtract $40 from Y velocity and integrate position.
04:8F91   8   8   JSL $08C673
04:8F95   8   8   JSL $00D813
04:8F99   8   8   BCC $04:8F9F      ; Retain while the bounds helper returns carry clear.
04:8F9B   8   8   JSL $00DB5C       ; Clear the slot on carry set.
04:8F9F   8   8   RTS
```

### 04:8FD3

Subtype $0A follows current chassis origin

```asm
; Source    M   X   Instruction       Interpretation
04:8FD3   8   8   REP #$30
04:8FD5  16  16   LDX $33
04:8FD7  16  16   LDA $0001,X
04:8FDA  16  16   CMP #$0604        ; Detect lifecycle $04 and action $06 in the owner.
04:8FDD  16  16   BNE $04:8FE4
04:8FDF  16  16   LDA #$0C02
04:8FE2  16  16   STA $01           ; Keep lifecycle two but force action $0C before the current dispatch.
04:8FE4  16  16   LDA $0005,X
04:8FE7  16  16   STA $05           ; Copy live X and Y.
04:8FE9  16  16   LDA $0008,X
04:8FEC  16  16   STA $08
04:8FEE  16  16   SEP #$20
04:8FF0   8  16   LDA $0011,X
04:8FF3   8  16   ORA #$01
04:8FF5   8  16   STA $11           ; Inherit flags and force bit zero.
04:8FF7   8  16   LDA $0039,X
04:8FFA   8  16   SEP #$10
04:8FFC   8   8   BNE $04:9006      ; Bypass both interaction calls while owner +$39 is nonzero.
04:8FFE   8   8   JSL $08D752
04:9002   8   8   JSL $08D79A
04:9006   8   8   LDX $02
04:9008   8   8   JSR ($9010,X)     ; Consume the pose or death action before stepping the sequence.
04:900B   8   8   JSL $08C673
04:900F   8   8   RTS
```

### 04:904D

Subtype $0A burst

```asm
; Source    M   X   Instruction       Interpretation
04:904D   8   8   JSR $90E8         ; Make three independent type 1 ID $2B allocation attempts.
04:9050   8   8   JSR $90E8
04:9053   8   8   JSR $90E8
04:9056   8   8   REP #$10
04:9058   8  16   LDX $33
04:905A   8  16   LDA $0003,X
04:905D   8  16   CMP #$06
04:905F   8  16   SEP #$10
04:9061   8   8   BNE $04:9069      ; Only owner subaction six adds two more.
04:9063   8   8   JSR $90E8
04:9066   8   8   JSR $90E8
04:9069   8   8   LDA #$1F
04:906B   8   8   JSL $08C690       ; Select $1F regardless of allocation success.
04:906F   8   8   STZ $02           ; Resume pose polling.
04:9071   8   8   RTS
```

### 04:9072

Subtype $0A terminal phase

```asm
; Source    M   X   Instruction       Interpretation
04:9072   8   8   REP #$30
04:9074  16  16   LDX $33
04:9076  16  16   LDA $0001,X
04:9079  16  16   CMP #$0604
04:907C  16  16   SEP #$20
04:907E   8  16   BEQ $04:9084      ; Remain active for owner state pair $0604.
04:9080   8  16   LDA #$04
04:9082   8  16   STA $01           ; Otherwise queue lifecycle four.
04:9084   8  16   SEP #$10
04:9086   8   8   LDA $09CC
04:9089   8   8   AND #$01
04:908B   8   8   BNE $04:9090      ; Even ticks still attempt ID $16 on the transition.
04:908D   8   8   JSR $9096
04:9090   8   8   RTS
```

### 04:9091

Subtype $0A terminal phase

```asm
; Source    M   X   Instruction       Interpretation
04:9091   8   8   JSL $00DB5C       ; Clear this slot on the following lifecycle dispatch.
04:9095   8   8   RTS
```

### 04:9096

Type 1 ID $16 emitter

```asm
; Source    M   X   Instruction       Interpretation
04:9096   8   8   REP #$10
04:9098   8  16   JSL $00DA97       ; Request one of forty $20-byte slots. X16 already selected.
04:909C   8  16   BNE $04:90D4      ; Failure skips all writes and random calls.
04:909E   8  16   INC $0000,X
04:90A1   8  16   LDA #$16
04:90A3   8  16   STA $000A,X
04:90A6   8  16   LDA $18
04:90A8   8  16   STA $0018,X       ; Copy +$18 and +$11.
04:90AB   8  16   LDA $11
04:90AD   8  16   STA $0011,X
04:90B0   8  16   JSL $08CB42
04:90B4   8  16   AND #$07
04:90B6   8  16   STA $000B,X       ; Use the low three random bits as the child parameter.
04:90B9   8  16   REP #$21
04:90BB  16  16   AND #$0007
04:90BE  16  16   ASL A
04:90BF  16  16   TAY
04:90C0  16  16   LDA $05
04:90C2  16  16   ADC $C477,Y       ; Read one of eight signed X offsets from DB $06 at stride two, from -28 through +28.
04:90C5  16  16   STA $0005,X
04:90C8  16  16   LDA $1E60
04:90CB  16  16   CLC
04:90CC  16  16   ADC #$00C0        ; Use camera Y plus 192 for the integer spawn height.
04:90CF  16  16   STA $0008,X
04:90D2  16  16   SEP #$20
04:90D4   8  16   SEP #$10
04:90D6   8   8   RTS
```

### 04:90D7

Type 1 ID $2B cadence

```asm
; Source    M   X   Instruction       Interpretation
04:90D7   8   8   DEC $36
04:90D9   8   8   BNE $04:914B      ; Only zero after decrement selects a delay.
04:90DB   8   8   LDX $35
04:90DD   8   8   LDA $C425,X       ; DB $06 delays in eligible ticks are 28,16,7,5,3,3,5,7,16,$FF.
04:90E0   8   8   BMI $04:914B      ; Negative ends this attempt with a zero countdown. The next decrement wraps.
04:90E2   8   8   STA $36           ; Reload before allocation. Failure leaves the table index unchanged.
04:90E4   8   8   JSR $90E8
04:90E7   8   8   RTS
```

### 04:90E8

Type 1 ID $2B allocation

```asm
; Source    M   X   Instruction       Interpretation
04:90E8   8   8   JSL $00DA97       ; The allocator returns A8 and X16 on either result.
```

### 04:90EC

Type 1 ID $2B payload

```asm
; Source    M   X   Instruction       Interpretation
04:90EC   8  16   BNE $04:914B      ; Skip to the common narrow-index return on failure.
04:90EE   8  16   INC $0000,X
04:90F1   8  16   LDA #$2B
04:90F3   8  16   STA $000A,X       ; Set the allocated slot ID to $2B.
04:90F6   8  16   REP #$20
04:90F8  16  16   JSL $08CB42       ; The random helper preserves widths. Mask to eight records of eight bytes.
04:90FC  16  16   AND #$0007
04:90FF  16  16   ASL A
04:9100  16  16   ASL A
04:9101  16  16   ASL A
04:9102  16  16   TAY
04:9103  16  16   LDA $C437,Y       ; Read X and Y velocity words at record offsets zero and two.
04:9106  16  16   STA $001A,X
04:9109  16  16   LDA $C439,Y
04:910C  16  16   STA $001C,X
04:910F  16  16   LDA $05
04:9111  16  16   CLC
04:9112  16  16   ADC $C43B,Y       ; Signed X displacement at offset four.
04:9115  16  16   STA $0005,X
04:9118  16  16   LDA $1E60
04:911B  16  16   CLC
04:911C  16  16   ADC #$00C0        ; Use camera Y plus 192.
04:911F  16  16   STA $0008,X
04:9122  16  16   STZ $000C,X       ; Clear the word at +$0C.
04:9125  16  16   SEP #$20
04:9127   8  16   LDA $11
04:9129   8  16   ORA $C43D,Y       ; Merge record byte six into inherited flags.
04:912C   8  16   STA $0011,X
04:912F   8  16   REP #$20
04:9131  16  16   JSL $08CB42       ; Draw a separate index for the subtype distribution.
04:9135  16  16   AND #$0007
04:9138  16  16   TAY
04:9139  16  16   SEP #$20
04:913B   8  16   LDA $C42F,Y       ; DB $06 lookup yields 5,4,4,4,4,4,3,3.
04:913E   8  16   STA $000B,X
04:9141   8  16   STZ $001F,X
04:9144   8  16   LDA #$40
04:9146   8  16   STA $001E,X       ; Child +$1E word becomes $0040.
04:9149   8  16   INC $35           ; Advance the local index only after successful allocation.
04:914B   8  16   SEP #$10          ; Restore X8 for all exits, including the cadence bypass.
04:914D   8   8   RTS
```

### 04:914E

Shared post-update visibility gate

```asm
; Source    M   X   Instruction       Interpretation
04:914E   8   8   LDA $37           ; Read the component byte even after retirement. The $0C waiting path can enter with X16.
04:9150   8   8   BEQ $04:9159      ; Zero always calls the visibility service.
04:9152   8   8   LDA $09CC
04:9155   8   8   AND #$01
04:9157   8   8   BNE $04:915D      ; Skip odd ticks when the gate is nonzero.
04:9159   8   8   JSL $00D859       ; Visibility can rewrite +$0E. Rejection preserves the incoming index width, acceptance narrows it.
04:915D   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/enemies/native/review/X2-PararoidS38.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Limb.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Debris.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Tests/PararoidS38ComponentTests.cs`
- `XSharp.Tests/PararoidS38DebrisTests.cs`

## Open questions

- PararoidS38Components and ComponentMotion agree on the history offsets and separate the $14/04 part from $15/04. Native release requests can fail and phased detachment continues even on refusal. The managed cleanup paths alone do not establish matching slot order, stale references or exact timing.
- The two possible $08:D752 calls for $06 and $08 establish call ordering only. Actual damage, collision arbitration and the timing of owner writes relative to each child require dynamic evidence.
- Descriptor and emission tables assume the normal DB $06 context. Global history and cached addresses are shared. Simultaneous chassis, full-pool retry behavior and reuse of skipped cache entries were not exercised.
- The reviewed span ends at the shared display return. Independent type 1 controllers, remaining chassis phases and other possible producers are outside this trace. Static analysis does not establish runtime parity.
