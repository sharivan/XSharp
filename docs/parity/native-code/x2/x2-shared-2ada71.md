# X2 — Sigma Virus three-channel return to phase zero

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. In actor $5E, $2ADA71 replaces three independent countdowns and signed steps. The actor bytes themselves change later in $2ADA18, normally once after action dispatch in the same visit. Each plan chooses the shorter direction modulo 128, favors +2 at a tie and drops an odd remainder. Zero countdown therefore means finished, even when the raw phase byte differs from zero. Four local JSR sites were verified including the additional $2AD36B path. The $2AD488 barrier explicitly clears all three bytes, whereas $2AD72D advances without doing so. XSharp has an empty SigmaVirus subclass and no $5E registration in the inspected X2 module, so these transitions provide concrete implementation tests.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $5E direct page | +$01 | 1 | Even main mode offset. Mode two always calls the phase advance after its action, mode four gates that call on $08A4. | `2A:D0D4`, `2A:D1B8`, `2A:DCA7` |
| Actor $5E direct page | +$02 | 1 | Even action offset interpreted in the current mode table. | `2A:D1C5`, `2A:D3B0`, `2A:D679`, `2A:D728` |
| Actor $5E direct page | +$03 | 1 | Even substate offset, advanced twice after a zero request in active actions six and $0C. | `2A:D302`, `2A:D36E`, `2A:D469`, `2A:D483`, `2A:D53E` |
| Actor $5E direct page | +$12 | 1 | Alternation counter. Old bit zero selects the next attack. | `2A:D191`, `2A:D3A6`, `2A:D3A8` |
| Actor $5E direct page | +$14 | 2 | Low and high output bytes of command $1F. The two phase planners shift the word by two and treat the discarded carry differently. | `2A:D9D7`, `2A:D9DC`, `2A:D26E`, `2A:D3E6` |
| Actor $5E direct page | +$39 | 1 | Context timer. The movement stage ensures at least one. Its expiry sets eight. After eight eligible checks it becomes $69. | `2A:D4F3`, `2A:D533`, `2A:D53C`, `2A:D54E`, `2A:D55B` |
| Actor $5E direct page | +$3C | 3 | Three current byte phases. Planning uses low seven bits. Stepping updates all eight bits. A full return need not produce literal zero, for example $40 plus 32 steps of two produces $80. A start of one produces zero steps and stays one. | `2A:DA4D`, `2A:DA55`, `2A:DA26`, `2A:DA36`, `2A:DA46`, `2A:D493`, `2A:D495`, `2A:D497`, `2A:D93E`, `2A:D949`, `2A:D951` |
| Low WRAM scratch | $0000 | 1 | Single-channel target byte, overwritten three times with zero by the wrapper. | `2A:DA49`, `2A:DA57` |
| Low WRAM scratch | $0002 | 1 | Forward modular distance, overwritten each request. | `2A:DA51`, `2A:DA5E`, `2A:DA63` |
| WRAM | $0888 | 3 | Remaining phase advances by channel. The ordinary planner gives zero through 32. Direct stores can override that range. | `2A:DA69`, `2A:DA1D`, `2A:DA2D`, `2A:DA3D`, `2A:D282`, `2A:D488`, `2A:D543`, `2A:D562`, `2A:D72D` |
| WRAM | $088B | 3 | Signed byte steps indexed in parallel. Planner writes +2 or -2. Action four writes +4 for channel one. | `2A:DA6D`, `2A:DA23`, `2A:DA33`, `2A:DA43`, `2A:D287` |
| WRAM | $088E | 1 | Temporary channel two target bias in action $0A. The low X comparison leaves $40 or zero. | `2A:D3CC`, `2A:D3D8`, `2A:D3F3` |
| WRAM | $08A4 | 1 | Mode four update inhibit, tested after the action. A later phase increments it. | `2A:D67E`, `2A:D87C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:DA75` | `49 DA` | `2A` | `2A:DA49` | `2A:DA74` | Target zero on channel 0. Two-byte JSR uses PBR $2A. |
| `2A:DA7C` | `49 DA` | `2A` | `2A:DA49` | `2A:DA7B` | Target zero on channel 1. Two-byte JSR uses PBR $2A. |
| `2A:DA83` | `49 DA` | `2A` | `2A:DA49` | `2A:DA82` | Target zero on channel 2. Two-byte JSR uses PBR $2A. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Local enemy dispatch wrapper. |
| `80:FC4A` | `30 FE` | `80` | `80:FE30` | `80:D225` | Bank $80 actor $5E entry, mirrored by $00FC4A. The following long call enters bank $2A. |
| `80:FE31` | `D4 D0 2A` | encoded | `2A:D0D4` | `80:FE30` | Full three-byte actor entry. |
| `2A:D42A` | `83 DB` | `2A` | `2A:DB83` | `2A:D429` | Action $0A consumes the current phase bytes. |
| `2A:D0DD` | `E3 D0` | `2A` | `2A:D0E3` | `2A:D0D6` | Main mode offset $00, indexed directly in program bank $2A. |
| `2A:D0DF` | `C1 D1` | `2A` | `2A:D1C1` | `2A:D0D6` | Main mode offset $02, indexed directly in program bank $2A. |
| `2A:D0E1` | `74 D6` | `2A` | `2A:D674` | `2A:D0D6` | Main mode offset $04, indexed directly in program bank $2A. |
| `2A:D0E8` | `F2 D0` | `2A` | `2A:D0F2` | `2A:D0E5` | Setup action offset $00, indexed directly in program bank $2A. |
| `2A:D0F0` | `B5 D1` | `2A` | `2A:D1B5` | `2A:D0E5` | Setup action offset $08, indexed directly in program bank $2A. |
| `2A:D1E1` | `5E D2` | `2A` | `2A:D25E` | `2A:D1C7` | Active action offset $04, indexed directly in program bank $2A. |
| `2A:D1E3` | `02 D3` | `2A` | `2A:D302` | `2A:D1C7` | Active action offset $06, indexed directly in program bank $2A. |
| `2A:D1E5` | `A4 D3` | `2A` | `2A:D3A4` | `2A:D1C7` | Active action offset $08, indexed directly in program bank $2A. |
| `2A:D1E7` | `B5 D3` | `2A` | `2A:D3B5` | `2A:D1C7` | Active action offset $0A, indexed directly in program bank $2A. |
| `2A:D1E9` | `69 D4` | `2A` | `2A:D469` | `2A:D1C7` | Active action offset $0C, indexed directly in program bank $2A. |
| `2A:D263` | `69 D2` | `2A` | `2A:D269` | `2A:D260` | Action four phase setup offset $00, indexed directly in program bank $2A. |
| `2A:D309` | `1F D3` | `2A` | `2A:D31F` | `2A:D304` | Action six countdown offset $02, indexed directly in program bank $2A. |
| `2A:D30B` | `39 D3` | `2A` | `2A:D339` | `2A:D304` | Action six countdown offset $04, indexed directly in program bank $2A. |
| `2A:D3BA` | `C8 D3` | `2A` | `2A:D3C8` | `2A:D3B7` | Action $0A turn offset $00, indexed directly in program bank $2A. |
| `2A:D3BC` | `02 D4` | `2A` | `2A:D402` | `2A:D3B7` | Action $0A turn offset $02, indexed directly in program bank $2A. |
| `2A:D3BE` | `0F D4` | `2A` | `2A:D40F` | `2A:D3B7` | Action $0A turn offset $04, indexed directly in program bank $2A. |
| `2A:D3C0` | `17 D4` | `2A` | `2A:D417` | `2A:D3B7` | Action $0A turn offset $06, indexed directly in program bank $2A. |
| `2A:D3C2` | `29 D4` | `2A` | `2A:D429` | `2A:D3B7` | Action $0A turn offset $08, indexed directly in program bank $2A. |
| `2A:D46E` | `80 D4` | `2A` | `2A:D480` | `2A:D46B` | Action $0C phase sequence offset $00, indexed directly in program bank $2A. |
| `2A:D470` | `88 D4` | `2A` | `2A:D488` | `2A:D46B` | Action $0C phase sequence offset $02, indexed directly in program bank $2A. |
| `2A:D472` | `FA D4` | `2A` | `2A:D4FA` | `2A:D46B` | Action $0C phase sequence offset $04, indexed directly in program bank $2A. |
| `2A:D474` | `21 D5` | `2A` | `2A:D521` | `2A:D46B` | Action $0C phase sequence offset $06, indexed directly in program bank $2A. |
| `2A:D476` | `43 D5` | `2A` | `2A:D543` | `2A:D46B` | Action $0C phase sequence offset $08, indexed directly in program bank $2A. |
| `2A:D478` | `62 D5` | `2A` | `2A:D562` | `2A:D46B` | Action $0C phase sequence offset $0A, indexed directly in program bank $2A. |
| `2A:D6AA` | `F4 D6` | `2A` | `2A:D6F4` | `2A:D67B` | Mode four action offset $02, indexed directly in program bank $2A. |
| `2A:D6AC` | `04 D7` | `2A` | `2A:D704` | `2A:D67B` | Mode four action offset $04, indexed directly in program bank $2A. |
| `2A:D6AE` | `2D D7` | `2A` | `2A:D72D` | `2A:D67B` | Mode four action offset $06, indexed directly in program bank $2A. |
| `2A:D6B0` | `51 D7` | `2A` | `2A:D751` | `2A:D67B` | Mode four action offset $08, indexed directly in program bank $2A. |
| `2A:D6B2` | `C5 D7` | `2A` | `2A:D7C5` | `2A:D67B` | Mode four action offset $0A, indexed directly in program bank $2A. |
| `2A:D6C0` | `72 D8` | `2A` | `2A:D872` | `2A:D67B` | Mode four action offset $18, indexed directly in program bank $2A. |
| `2A:D36C` | `71 DA` | `2A` | `2A:DA71` | `2A:D36B` | Bank $2A local return-to-zero request for all three channels. |
| `2A:D481` | `71 DA` | `2A` | `2A:DA71` | `2A:D480` | Bank $2A local return-to-zero request for all three channels. |
| `2A:D538` | `71 DA` | `2A` | `2A:DA71` | `2A:D537` | Bank $2A local return-to-zero request for all three channels. |
| `2A:D71B` | `71 DA` | `2A` | `2A:DA71` | `2A:D71A` | Bank $2A local return-to-zero request for all three channels. |
| `2A:D27E` | `49 DA` | `2A` | `2A:DA49` | `2A:D27D` | Single-channel request. A supplies target and X supplies index. |
| `2A:D28E` | `49 DA` | `2A` | `2A:DA49` | `2A:D28D` | Single-channel request. A supplies target and X supplies index. |
| `2A:D3DF` | `49 DA` | `2A` | `2A:DA49` | `2A:D3DE` | Single-channel request. A supplies target and X supplies index. |
| `2A:D3FB` | `49 DA` | `2A` | `2A:DA49` | `2A:D3FA` | Single-channel request. A supplies target and X supplies index. |
| `2A:D557` | `49 DA` | `2A` | `2A:DA49` | `2A:D556` | Single-channel request. A supplies target and X supplies index. |
| `2A:D1CB` | `18 DA` | `2A` | `2A:DA18` | `2A:D1CA` | Post-dispatch phase advance. |
| `2A:D684` | `18 DA` | `2A` | `2A:DA18` | `2A:D683` | Post-dispatch phase advance. |
| `2A:D1CE` | `39 D9` | `2A` | `2A:D939` | `2A:D1CD` | Publish phase bytes. |
| `2A:D68A` | `39 D9` | `2A` | `2A:D939` | `2A:D689` | Publish phase bytes. |
| `2A:D1D1` | `72 DB` | `2A` | `2A:DB72` | `2A:D1D0` | Advance the independent bias index. |
| `2A:D687` | `72 DB` | `2A` | `2A:DB72` | `2A:D686` | Advance the independent bias index. |
| `2A:D26A` | `B0 D9` | `2A` | `2A:D9B0` | `2A:D269` | Prepare the input word at +$14. |
| `2A:D3E2` | `B0 D9` | `2A` | `2A:D9B0` | `2A:D3E1` | Prepare the input word at +$14. |
| `2A:D4CC` | `83 26 7E` | encoded | `7E:2683` | `2A:D4CB` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:D4EA` | `83 26 7E` | encoded | `7E:2683` | `2A:D4E9` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:D50F` | `83 26 7E` | encoded | `7E:2683` | `2A:D50E` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:D9D1` | `83 26 7E` | encoded | `7E:2683` | `2A:D9D0` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:D9E8` | `83 26 7E` | encoded | `7E:2683` | `2A:D9E7` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:DBD0` | `83 26 7E` | encoded | `7E:2683` | `2A:DBCF` | Long call to WRAM, offset three inside the $00CE41 copy. |
| `2A:D1C2` | `E5 E2 08` | encoded | `08:E2E5` | `2A:D1C1` | Pre-dispatch gate. |
| `2A:D531` | `E3 D9` | `2A` | `2A:D9E3` | `2A:D530` | Move before the next phase request. |
| `2A:D718` | `E0 DC` | `2A` | `2A:DCE0` | `2A:D717` | Cleanup before mode four request. |
| `2A:DCEC` | `67 DB 00` | encoded | `00:DB67` | `2A:DCEB` | Release temporary DP record. |
| `00:8017` | `41 CE 00` | encoded | `00:CE41` | `00:8016` | Install the WRAM bridge. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB27` | `035B27` | `2A:D97E` | 32 | 1 | 1 | 32 | Signed phase bias at file $035B27. A8/X8 in DBR $06. After LSR, X = $089D >> 1. The magnitude is 8 minus the distance from (X & 15) to 8. Bit 4 negates it. With carry cleared separately, both ADC instructions add the same byte modulo 256 to +$3D. Only $1E2A and $1E32 receive the biased channel. The probe checks all 64 phases with four base values, both effective addresses and C, Z, N and V. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:DA71

Request zero on all three channels. A8 X8 throughout.

```asm
; Source    M   X   Instruction       Interpretation
2A:DA71   8   8   LDA #$00          ; Ignore the incoming accumulator. The same zero selects target zero and index zero.
2A:DA73   8   8   TAX
2A:DA74   8   8   JSR $DA49         ; Set count $0888 and step $088B from role byte +$3C.
2A:DA77   8   8   LDA #$00          ; Reload zero because the single-channel helper returned a signed step in A.
2A:DA79   8   8   LDX #$01
2A:DA7B   8   8   JSR $DA49         ; Replace the second plan even if its former count was nonzero.
2A:DA7E   8   8   LDA #$00
2A:DA80   8   8   LDX #$02
2A:DA82   8   8   JSR $DA49         ; The last result determines return flags. X remains two.
2A:DA85   8   8   RTS               ; RTS within program bank $2A. No phase byte has been changed here.
```

### 2A:DA49

Plan a single phase change.

```asm
; Source    M   X   Instruction       Interpretation
2A:DA49   8   8   STA $0000         ; Input A is the target byte and X the channel 0, 1 or 2. Store at absolute scratch $0000, separate from direct page.
2A:DA4C   8   8   SEC               ; Subtract with no incoming borrow. Both subtractions use binary arithmetic.
2A:DA4D   8   8   SBC $3C,X
2A:DA4F   8   8   AND #$7F          ; Forward distance is (target minus current) modulo 128.
2A:DA51   8   8   STA $0002         ; Preserve the forward candidate at scratch $0002.
2A:DA54   8   8   SEC               ; Independent subtraction. LDA does not change carry.
2A:DA55   8   8   LDA $3C,X
2A:DA57   8   8   SBC $0000         ; Overflow on return derives from this byte subtraction before masking.
2A:DA5A   8   8   AND #$7F          ; Reverse distance is (current minus target) modulo 128.
2A:DA5C   8   8   LDY #$FE          ; Default to minus two.
2A:DA5E   8   8   CMP $0002
2A:DA61   8   8   BCC $2A:DA68      ; BCC selects the reverse distance only when strictly smaller. A tie of zero or 64 goes forward.
2A:DA63   8   8   LDA $0002
2A:DA66   8   8   LDY #$02          ; Use plus two for the forward case.
2A:DA68   8   8   LSR A             ; Count is floor of the shorter distance divided by two, at most 32. Carry becomes the discarded parity bit.
2A:DA69   8   8   STA $0888,X       ; Overwrite the absolute count. A distance of one produces no movement.
2A:DA6C   8   8   TYA               ; TYA sets N from the chosen sign and clears Z because neither step is zero. Carry and V survive.
2A:DA6D   8   8   STA $088B,X       ; Store a step even for zero count. A and Y both return this value while X keeps the index.
2A:DA70   8   8   RTS
```

### 2A:DA18

Advance outstanding plans in channel order.

```asm
; Source    M   X   Instruction       Interpretation
2A:DA18   8   8   LDA $0888
2A:DA1B   8   8   BEQ $2A:DA28      ; Zero skips this channel without decrement or wraparound.
2A:DA1D   8   8   DEC $0888         ; Count one still applies its last step on this visit.
2A:DA20   8   8   CLC
2A:DA21   8   8   LDA $3C
2A:DA23   8   8   ADC $088B         ; Fresh clear carry. Byte addition wraps modulo 256. No AND #$7F on the stored result.
2A:DA26   8   8   STA $3C
2A:DA28   8   8   LDA $0889
2A:DA2B   8   8   BEQ $2A:DA38      ; The second channel has its own count.
2A:DA2D   8   8   DEC $0889
2A:DA30   8   8   CLC
2A:DA31   8   8   LDA $3D
2A:DA33   8   8   ADC $088C         ; Use the second step independently of carry from channel zero.
2A:DA36   8   8   STA $3D
2A:DA38   8   8   LDA $088A
2A:DA3B   8   8   BEQ $2A:DA48      ; The final channel can remain stopped while another moves.
2A:DA3D   8   8   DEC $088A
2A:DA40   8   8   CLC
2A:DA41   8   8   LDA $3E
2A:DA43   8   8   ADC $088D         ; Use the third signed step. C and V reflect the last executed addition or remain unchanged if no channel moved.
2A:DA46   8   8   STA $3E
2A:DA48   8   8   RTS               ; A is the new third phase if it moved, otherwise its zero count. The callers use memory for completion.
```

### 80:D1C1

Ordinary enemy scan establishes the actor address and register widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; DP is a $40-byte record at $0D18 through $1098 inclusive.
80:D1C7  16   8   SEP #$30          ; A8 X8 before every occupied actor.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Snapshot positions and dispatch.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Exclusive upper address $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Dispatch in the high mirror of bank zero.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restore byte A. X is already byte-sized.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Read the actor ID. This byte is separate from the three even state offsets.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $5E doubles to $BC. The word at $80FC4A selects $80FE30.
```

### 80:FE30

Actor $5E long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE30   8   8   JSL $2AD0D4       ; The operand explicitly changes program bank to $2A.
80:FE34   8   8   RTS               ; The long return resumes the local scan.
```

### 2A:D0D4

Main actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Use the raw even mode byte to select a word in program bank $2A.
2A:D0D9   8   8   JSR $DCC7         ; Common housekeeping after the selected mode.
2A:D0DC   8   8   RTL
```

### 2A:D0E3

Initial actions.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0E3   8   8   LDX $02
2A:D0E5   8   8   JMP ($D0E8,X)     ; The first entry clears the shared control region after a player gate.
```

### 2A:D0F2

Initialize control storage.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0F2   8   8   LDA $0A03
2A:D0F5   8   8   BIT #$04
2A:D0F7   8   8   BEQ $2A:D109      ; Require bit two of $0A03.
2A:D0F9   8   8   LDX #$3F
2A:D0FB   8   8   STZ $0880,X       ; The loop clears $0880 through $08BF inclusive. This includes all counts and steps.
2A:D0FE   8   8   DEX
2A:D0FF   8   8   BPL $2A:D0FB
```

### 2A:D18B

Later setup clears the separate actor fields.

```asm
; Source    M   X   Instruction       Interpretation
2A:D18B   8   8   STZ $3C           ; Clear all three stored phases independently of the earlier absolute WRAM clear.
2A:D18D   8   8   STZ $3D
2A:D18F   8   8   STZ $3E
2A:D191   8   8   STZ $12           ; Reset the alternating action counter.
```

### 2A:D1B5

Enter active mode.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1B5   8   8   JSR $D939
2A:D1B8   8   8   INC $01           ; Two increments select the active dispatcher.
2A:D1BA   8   8   INC $01
2A:D1BC   8   8   STZ $02           ; Both action and substate start at zero.
2A:D1BE   8   8   STZ $03
2A:D1C0   8   8   RTS
```

### 2A:D1C1

Active controller order.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1C1   8   8   JSL $08E2E5       ; The preliminary long call returns with A8 X8.
2A:D1C5   8   8   LDX $02
2A:D1C7   8   8   JSR ($D1DD,X)     ; Run the action before the common phase update. A freshly planned nonzero count loses its first unit on this same visit.
2A:D1CA   8   8   JSR $DA18         ; Advance all active channels once.
2A:D1CD   8   8   JSR $D939         ; Publish the updated phase bytes before updating the auxiliary index.
2A:D1D0   8   8   JSR $DB72
2A:D1D3   8   8   JSR $DD04
2A:D1D6   8   8   JSR $DC56         ; A negative saved result on the relevant damage path can later request mode four.
2A:D1D9   8   8   JSR $DCB8
2A:D1DC   8   8   RTS
```

### 08:E2E5

Active-mode preliminary gate.

```asm
; Source    M   X   Instruction       Interpretation
08:E2E5   8   8   LDA $09FF
08:E2E8   8   8   AND #$7F
08:E2EA   8   8   BNE $08:E2F0      ; The optional role flag write does not change register widths.
08:E2EC   8   8   LDA #$01
08:E2EE   8   8   STA $30
08:E2F0   8   8   RTL
```

### 2A:D3A4

One action chooses between two consumers.

```asm
; Source    M   X   Instruction       Interpretation
2A:D3A4   8   8   LDX #$0C
2A:D3A6   8   8   LDA $12
2A:D3A8   8   8   INC $12           ; Use the previous low bit before this increment.
2A:D3AA   8   8   AND #$01
2A:D3AC   8   8   BEQ $2A:D3B0      ; Even selects $0C, odd selects $0A.
2A:D3AE   8   8   LDX #$0A
2A:D3B0   8   8   STX $02
2A:D3B2   8   8   STZ $03           ; Both start at substate zero.
2A:D3B4   8   8   RTS
```

### 2A:D469

Action $0C substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:D469   8   8   LDX $03
2A:D46B   8   8   JMP ($D46E,X)     ; Even offsets select nine program-bank words. The first six control the return, pause and next turn.
```

### 2A:D480

Action $0C, substate zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:D480   8   8   JSR $DA71         ; Schedule zero from the present three phases, then immediately change to wait substate two.
2A:D483   8   8   INC $03
2A:D485   8   8   INC $03
2A:D487   8   8   RTS               ; The active dispatcher now performs the first advance.
```

### 2A:D488

Substate two waits, then removes any residue.

```asm
; Source    M   X   Instruction       Interpretation
2A:D488   8   8   LDA $0888
2A:D48B   8   8   ORA $0889
2A:D48E   8   8   ORA $088A
2A:D491   8   8   BNE $2A:D4F9      ; OR the three counts. If any is nonzero, wait through another common advance.
2A:D493   8   8   STZ $3C           ; All counts are zero. Explicitly clear the full bytes, including parity residue and bit seven.
2A:D495   8   8   STZ $3D
2A:D497   8   8   STZ $3E
2A:D499   8   8   LDX #$00
2A:D49B   8   8   STZ $13
2A:D49D   8   8   LDA $05
2A:D49F   8   8   BPL $2A:D4A5      ; The sign of the low X coordinate byte selects a target and direction index.
2A:D4A1   8   8   INC $13
2A:D4A3   8   8   LDX #$02
2A:D4A5   8   8   REP #$20
2A:D4A7  16   8   SEC
2A:D4A8  16   8   LDA $DAB0,X       ; Absolute table in DBR $06, indexed by zero or two. Target X is $0E24 or $0EDC.
2A:D4AB  16   8   SBC $05
2A:D4AD  16   8   STA $0884
2A:D4B0  16   8   STA $7F80
2A:D4B3  16   8   SEC
2A:D4B4  16   8   LDA #$0D60        ; Target Y is $0D60. Keep both deltas for the next substate.
2A:D4B7  16   8   SBC $08
2A:D4B9  16   8   STA $0886
2A:D4BC  16   8   STA $7F83
2A:D4BF  16   8   SEP #$20
2A:D4C1   8   8   STZ $7F82
2A:D4C4   8   8   STZ $7F85
2A:D4C7   8   8   LDA #$02
2A:D4C9   8   8   LDY #$15
2A:D4CB   8   8   JSL $7E2683       ; Pass command $15 in Y to the relocated bridge. It does not change register widths.
2A:D4CF   8   8   REP #$20
2A:D4D1  16   8   LDA $7F80
2A:D4D4  16   8   STA $7F81
2A:D4D7  16   8   LDA #$0280        ; Prepare the second input word $0280.
2A:D4DA  16   8   STA $7F83
2A:D4DD  16   8   SEP #$20
2A:D4DF   8   8   STZ $7F80
2A:D4E2   8   8   STZ $7F85
2A:D4E5   8   8   LDA #$02
2A:D4E7   8   8   LDY #$05
2A:D4E9   8   8   JSL $7E2683       ; Command five uses the same A8 X8 bridge.
2A:D4ED   8   8   LDA $7F80
2A:D4F0   8   8   BNE $2A:D4F3      ; Keep a nonzero result, otherwise increment it to one before loading the timer.
2A:D4F2   8   8   INC A
2A:D4F3   8   8   STA $39
2A:D4F5   8   8   INC $03           ; Advance to offset four.
2A:D4F7   8   8   INC $03
2A:D4F9   8   8   RTS
```

### 2A:D4FA

Substate four prepares the motion input.

```asm
; Source    M   X   Instruction       Interpretation
2A:D4FA   8   8   REP #$20
2A:D4FC  16   8   LDA $0884
2A:D4FF  16   8   STA $7F80
2A:D502  16   8   LDA $0886
2A:D505  16   8   STA $7F83
2A:D508  16   8   SEP #$20
2A:D50A   8   8   LDA #$02
2A:D50C   8   8   LDY #$1F
2A:D50E   8   8   JSL $7E2683       ; Command $1F receives the saved deltas.
2A:D512   8   8   LDA $7F86
2A:D515   8   8   STA $14           ; Two consecutive byte stores retain the output word.
2A:D517   8   8   LDA $7F87
2A:D51A   8   8   STA $15
2A:D51C   8   8   INC $03           ; Select offset six.
2A:D51E   8   8   INC $03
2A:D520   8   8   RTS
```

### 2A:D521

Substate six requests zero again on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
2A:D521   8   8   REP #$20
2A:D523  16   8   LDA $14
2A:D525  16   8   STA $7F80
2A:D528  16   8   LDA #$0280
2A:D52B  16   8   STA $7F83
2A:D52E  16   8   SEP #$20
2A:D530   8   8   JSR $D9E3         ; Perform movement first. The local helper returns in byte mode.
2A:D533   8   8   DEC $39
2A:D535   8   8   BNE $2A:D542      ; A nonzero remaining timer bypasses the planning call.
2A:D537   8   8   JSR $DA71         ; Second three-channel plan in the same action. No intervening ordinary phase writes are needed after the earlier hard clear.
2A:D53A   8   8   LDA #$08
2A:D53C   8   8   STA $39           ; Set eight eligible wait visits and select offset eight.
2A:D53E   8   8   INC $03
2A:D540   8   8   INC $03
2A:D542   8   8   RTS
```

### 2A:D543

Substate eight gates an explicit single-channel turn.

```asm
; Source    M   X   Instruction       Interpretation
2A:D543   8   8   LDA $0888
2A:D546   8   8   ORA $0889
2A:D549   8   8   ORA $088A
2A:D54C   8   8   BNE $2A:D561      ; Outstanding plans pause the eight-visit timer.
2A:D54E   8   8   DEC $39
2A:D550   8   8   BNE $2A:D561      ; The eighth eligible decrement reaches zero.
2A:D552   8   8   LDA #$70
2A:D554   8   8   LDX #$00
2A:D556   8   8   JSR $DA49         ; Set only channel zero to target $70. Starting from zero this schedules eight negative steps. The first occurs later on this visit.
2A:D559   8   8   LDA #$69
2A:D55B   8   8   STA $39           ; Install 105 for the later sweep. The next wait checks the channel count separately.
2A:D55D   8   8   INC $03
2A:D55F   8   8   INC $03
2A:D561   8   8   RTS
```

### 2A:D562

Substate $0A tests only channel zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:D562   8   8   LDA $0888
2A:D565   8   8   BNE $2A:D56E      ; The first seven visits after scheduling see counts 7 through 1. The eighth sees zero.
2A:D567   8   8   STZ $0898         ; Clear an auxiliary bias, leaving the raw channel byte at $F0 for the zero-start case.
2A:D56A   8   8   INC $03
2A:D56C   8   8   INC $03
2A:D56E   8   8   RTS
```

### 2A:D9E3

Movement performed before the second zero request.

```asm
; Source    M   X   Instruction       Interpretation
2A:D9E3   8   8   LDA #$02
2A:D9E5   8   8   LDY #$10
2A:D9E7   8   8   JSL $7E2683       ; Y supplies command $10. Runtime $7E2683 begins at the copy of ROM $00CCF5.
2A:D9EB   8   8   CLC               ; Start an independent little-endian addition to the three-byte X coordinate.
2A:D9EC   8   8   LDA $04
2A:D9EE   8   8   ADC $7F86
2A:D9F1   8   8   STA $04
2A:D9F3   8   8   LDA $05
2A:D9F5   8   8   ADC $7F87
2A:D9F8   8   8   STA $05
2A:D9FA   8   8   LDA $06
2A:D9FC   8   8   ADC $7F88
2A:D9FF   8   8   STA $06
2A:DA01   8   8   CLC               ; Restart carry for the three-byte Y coordinate.
2A:DA02   8   8   LDA $07
2A:DA04   8   8   ADC $7F89
2A:DA07   8   8   STA $07
2A:DA09   8   8   LDA $08
2A:DA0B   8   8   ADC $7F8A
2A:DA0E   8   8   STA $08
2A:DA10   8   8   LDA $09
2A:DA12   8   8   ADC $7F8B
2A:DA15   8   8   STA $09
2A:DA17   8   8   RTS               ; The byte register widths reach the calling timer check unchanged.
```

### 2A:D302

Action six substate selection.

```asm
; Source    M   X   Instruction       Interpretation
2A:D302   8   8   LDX $03
2A:D304   8   8   JMP ($D307,X)     ; The additional return-to-zero site is reached from offset four.
```

### 2A:D31F

Prepare the extra caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:D31F   8   8   SEC
2A:D320   8   8   LDA $0883
2A:D323   8   8   SBC #$06
2A:D325   8   8   BCC $2A:D329      ; Borrow or equality advances to offset four.
2A:D327   8   8   BNE $2A:D335
2A:D329   8   8   INC $03
2A:D32B   8   8   INC $03
2A:D32D   8   8   LDA #$3F
2A:D32F   8   8   STA $39           ; Set a 63-visit timer.
2A:D331   8   8   STZ $3B
2A:D333   8   8   LDA #$01
2A:D335   8   8   STA $0883
2A:D338   8   8   RTS
```

### 2A:D339

Timer expiry and choice of position.

```asm
; Source    M   X   Instruction       Interpretation
2A:D339   8   8   DEC $39
2A:D33B   8   8   BNE $2A:D378      ; With time remaining return directly via the shared RTS at $2AD378.
2A:D33D   8   8   JSL $08CB42
2A:D341   8   8   AND #$03
2A:D343   8   8   BEQ $2A:D351      ; A zero masked result selects a table pair. Otherwise start from the player coordinate bytes.
2A:D345   8   8   LDA $09DD
2A:D348   8   8   STA $05
2A:D34A   8   8   LDA $09E0
2A:D34D   8   8   STA $08
2A:D34F   8   8   BRA $2A:D363      ; Both position paths converge on the explicit phase clears.
```

### 2A:D351

Alternative coordinate source.

```asm
; Source    M   X   Instruction       Interpretation
2A:D351   8   8   JSL $08CB42
2A:D355   8   8   AND #$07          ; Mask to one of eight coordinate pairs. This selection is unrelated to the phase index.
2A:D357   8   8   ASL A
2A:D358   8   8   TAX
2A:D359   8   8   LDA $DAB4,X
2A:D35C   8   8   STA $05
2A:D35E   8   8   LDA $DAB5,X
2A:D361   8   8   STA $08
```

### 2A:D363

Additional confirmed JSR site.

```asm
; Source    M   X   Instruction       Interpretation
2A:D363   8   8   INC $3B
2A:D365   8   8   STZ $3C           ; Clear the phase bytes first. Old pending plans would still apply if their counts were left intact.
2A:D367   8   8   STZ $3D
2A:D369   8   8   STZ $3E
2A:D36B   8   8   JSR $DA71         ; All three distances are now zero. This overwrites every count with zero and every step with +2.
2A:D36E   8   8   INC $03           ; Advance without testing helper flags.
2A:D370   8   8   INC $03
2A:D372   8   8   LDA #$74
2A:D374   8   8   JSL $00851E       ; Issue the command after resetting the plans.
2A:D378   8   8   RTS
```

### 2A:D25E

Action four dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:D25E   8   8   LDX $03
2A:D260   8   8   JMP ($D263,X)     ; Offset zero reaches two single-channel requests.
```

### 2A:D269

Action four independently programs each channel.

```asm
; Source    M   X   Instruction       Interpretation
2A:D269   8   8   JSR $D9B0         ; Compute the player-relative input word U at +$14.
2A:D26C   8   8   REP #$20
2A:D26E  16   8   LDA $14
2A:D270  16   8   LSR A
2A:D271  16   8   LSR A             ; The second shift leaves original bit one of U in carry.
2A:D272  16   8   SEP #$20
2A:D274   8   8   EOR #$FF
2A:D276   8   8   INC A
2A:D277   8   8   ADC #$60          ; SEP, EOR and INC preserved carry. The low-seven target is $60 minus floor(U / 4) plus original bit one, modulo 128.
2A:D279   8   8   AND #$7F
2A:D27B   8   8   LDX #$02
2A:D27D   8   8   JSR $DA49         ; Schedule channel two.
2A:D280   8   8   LDA #$FF
2A:D282   8   8   STA $0889         ; Set channel one directly to 255 remaining advances.
2A:D285   8   8   LDA #$04
2A:D287   8   8   STA $088C         ; This independent step is +4, outside the single-channel helper choices.
2A:D28A   8   8   LDA #$00
2A:D28C   8   8   TAX
2A:D28D   8   8   JSR $DA49         ; Schedule zero only on channel zero. The other two plans survive.
2A:D290   8   8   SEP #$20
2A:D292   8   8   INC $03
2A:D294   8   8   INC $03
2A:D296   8   8   RTS
```

### 2A:D3B5

Action $0A dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:D3B5   8   8   LDX $03
2A:D3B7   8   8   JMP ($D3BA,X)     ; First substate sets two plans and the second waits for those two.
```

### 2A:D3C8

Action $0A turn.

```asm
; Source    M   X   Instruction       Interpretation
2A:D3C8   8   8   LDX #$60
2A:D3CA   8   8   LDY #$40
2A:D3CC   8   8   STY $088E
2A:D3CF   8   8   LDA $09DD
2A:D3D2   8   8   CMP $05
2A:D3D4   8   8   BCC $2A:D3DB      ; Unsigned comparison of the low coordinate bytes. Below keeps target $60 and bias $40. Otherwise target $20 and bias zero.
2A:D3D6   8   8   LDX #$20
2A:D3D8   8   8   STZ $088E
2A:D3DB   8   8   TXA
2A:D3DC   8   8   LDX #$01
2A:D3DE   8   8   JSR $DA49         ; Plan channel one with the selected immediate.
2A:D3E1   8   8   JSR $D9B0
2A:D3E4   8   8   REP #$20
2A:D3E6  16   8   LDA $14
2A:D3E8  16   8   LSR A
2A:D3E9  16   8   LSR A
2A:D3EA  16   8   SEP #$20
2A:D3EC   8   8   EOR #$FF
2A:D3EE   8   8   INC A
2A:D3EF   8   8   CLC               ; Here CLC discards the shifted-out bit retained in action four.
2A:D3F0   8   8   ADC #$80
2A:D3F2   8   8   CLC
2A:D3F3   8   8   ADC $088E         ; Apply bias after a second carry clear. Target is bias minus floor(U / 4), modulo 128.
2A:D3F6   8   8   AND #$7F
2A:D3F8   8   8   LDX #$02
2A:D3FA   8   8   JSR $DA49         ; Plan channel two without disturbing channel zero.
2A:D3FD   8   8   INC $03
2A:D3FF   8   8   INC $03
2A:D401   8   8   RTS
```

### 2A:D402

Action $0A partial barrier.

```asm
; Source    M   X   Instruction       Interpretation
2A:D402   8   8   LDA $088A
2A:D405   8   8   ORA $0889
2A:D408   8   8   BNE $2A:D40E      ; Wait for channels one and two only. A pending count on channel zero does not prevent progression.
2A:D40A   8   8   INC $03
2A:D40C   8   8   INC $03
2A:D40E   8   8   RTS
```

### 2A:D9B0

Player-relative input for the two single-channel callers.

```asm
; Source    M   X   Instruction       Interpretation
2A:D9B0   8   8   REP #$20
2A:D9B2  16   8   SEC
2A:D9B3  16   8   LDA $09DD
2A:D9B6  16   8   SBC $05
2A:D9B8  16   8   STA $0884
2A:D9BB  16   8   STA $7F80         ; Supply the word player X minus actor X.
2A:D9BE  16   8   SEC
2A:D9BF  16   8   LDA $09E0
2A:D9C2  16   8   SBC $08
2A:D9C4  16   8   STA $0886
2A:D9C7  16   8   STA $7F83         ; Supply player Y minus actor Y independently.
2A:D9CA  16   8   SEP #$20
2A:D9CC   8   8   LDA #$02
2A:D9CE   8   8   LDY #$1F
2A:D9D0   8   8   JSL $7E2683       ; Issue command $1F and read a two-byte result at $7F86.
2A:D9D4   8   8   LDA $7F86
2A:D9D7   8   8   STA $14
2A:D9D9   8   8   LDA $7F87
2A:D9DC   8   8   STA $15           ; Store its high byte. The caller widens A to shift the resulting word.
2A:D9DE   8   8   RTS
```

### 2A:DCA3

Negative result enters mode four.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCA3   8   8   BPL $2A:DCB7      ; This branch uses the restored sign after PLP at $2ADCA2.
2A:DCA5   8   8   LDA #$04
2A:DCA7   8   8   STA $01           ; Select mode four, action and substate zero.
2A:DCA9   8   8   STZ $02
2A:DCAB   8   8   STZ $03
2A:DCAD   8   8   LDA #$01
2A:DCAF   8   8   STA $1F1D
2A:DCB2   8   8   LDA #$FF
2A:DCB4   8   8   STA $1F72
2A:DCB7   8   8   RTS
```

### 2A:D674

Mode four order and inhibit flag.

```asm
; Source    M   X   Instruction       Interpretation
2A:D674   8   8   LDA #$7F
2A:D676   8   8   STA $1F4F
2A:D679   8   8   LDX $02
2A:D67B   8   8   JSR ($D6A8,X)     ; Run the indexed action first.
2A:D67E   8   8   LDA $08A4
2A:D681   8   8   BNE $2A:D68F      ; Nonzero $08A4 bypasses the phase advance and the adjacent output writes.
2A:D683   8   8   JSR $DA18         ; When admitted, consume the first unit in the same visit as a new plan.
2A:D686   8   8   JSR $DB72
2A:D689   8   8   JSR $D939         ; Here the auxiliary index update precedes publication.
2A:D68C   8   8   JSR $DD04
```

### 2A:D6DF

Mode four action zero clears pending counts.

```asm
; Source    M   X   Instruction       Interpretation
2A:D6DF   8   8   STZ $089E
2A:D6E2   8   8   STZ $0888         ; Clear all three counts, preserving the steps and current phases.
2A:D6E5   8   8   STZ $0889
2A:D6E8   8   8   STZ $088A
2A:D6EB   8   8   LDA #$78
2A:D6ED   8   8   STA $39           ; Set 120 for the next wait.
2A:D6EF   8   8   INC $02
2A:D6F1   8   8   INC $02
2A:D6F3   8   8   RTS
```

### 2A:D6F4

Mode four action two.

```asm
; Source    M   X   Instruction       Interpretation
2A:D6F4   8   8   DEC $39
2A:D6F6   8   8   BNE $2A:D703      ; Wait until the decrement reaches zero.
2A:D6F8   8   8   INC $089E
2A:D6FB   8   8   JSL $2AC0AE
2A:D6FF   8   8   INC $02           ; Select action four.
2A:D701   8   8   INC $02
2A:D703   8   8   RTS
```

### 2A:D704

Mode four action four replans after cleanup.

```asm
; Source    M   X   Instruction       Interpretation
2A:D704   8   8   LDA $0A03
2A:D707   8   8   BIT #$04
2A:D709   8   8   BEQ $2A:D72C      ; Until player flag $04 is set, skip cleanup, the helper and the action change.
2A:D70B   8   8   LDX #$00
2A:D70D   8   8   LDA $09DD
2A:D710   8   8   BMI $2A:D714      ; Low X bit seven determines the byte written to $0A41.
2A:D712   8   8   LDX #$40
2A:D714   8   8   STX $0A41
2A:D717   8   8   JSR $DCE0         ; Both cleanup exits return A8 X8 and leave the current actor DP active.
2A:D71A   8   8   JSR $DA71         ; Replan from the existing phases. No explicit phase clear precedes this call.
2A:D71D   8   8   STZ $0898
2A:D720   8   8   STZ $089E
2A:D723   8   8   STZ $089D
2A:D726   8   8   STZ $33           ; Clear +$33 before advancing to the three-count barrier.
2A:D728   8   8   INC $02
2A:D72A   8   8   INC $02
2A:D72C   8   8   RTS
```

### 2A:D72D

Mode four action six waits for counts, not phase equality.

```asm
; Source    M   X   Instruction       Interpretation
2A:D72D   8   8   LDA $0888
2A:D730   8   8   ORA $0889
2A:D733   8   8   ORA $088A
2A:D736   8   8   BNE $2A:D750      ; If any count remains, defer the transition. A nonzero $08A4 would also inhibit the common decrement.
2A:D738   8   8   STZ $089F         ; The completed branch clears other state without clearing +$3C through +$3E.
2A:D73B   8   8   STZ $08A0
2A:D73E   8   8   STZ $13
2A:D740   8   8   LDA #$FF
2A:D742   8   8   STA $39           ; Install 255 and arm the next action.
2A:D744   8   8   INC $08A8
2A:D747   8   8   LDA #$01
2A:D749   8   8   STA $08A9
2A:D74C   8   8   INC $02           ; Advance to offset eight.
2A:D74E   8   8   INC $02
2A:D750   8   8   RTS
```

### 2A:D751

Next action uses the actual retained phases.

```asm
; Source    M   X   Instruction       Interpretation
2A:D751   8   8   CLC
2A:D752   8   8   LDA $3C
2A:D754   8   8   ADC #$01
2A:D756   8   8   STA $3C           ; Add one to the full channel zero byte.
2A:D758   8   8   CLC
2A:D759   8   8   LDA $3D
2A:D75B   8   8   ADC #$02
2A:D75D   8   8   STA $3D           ; Add two to the middle channel.
2A:D75F   8   8   CLC
2A:D760   8   8   LDA $3E
2A:D762   8   8   ADC #$01
2A:D764   8   8   STA $3E           ; Add one to the third. Any residue affects these initial values.
```

### 2A:D7C5

Later action explicitly removes all three residues.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7C5   8   8   DEC $39
2A:D7C7   8   8   BNE $2A:D7E2      ; Return until the timer expires.
2A:D7C9   8   8   LDA $08A2
2A:D7CC   8   8   STA $05
2A:D7CE   8   8   LDA $08A3
2A:D7D1   8   8   STA $08
2A:D7D3   8   8   STZ $3C           ; Only now clear the three phase bytes on this path.
2A:D7D5   8   8   STZ $3D
2A:D7D7   8   8   STZ $3E
2A:D7D9   8   8   INC $3B
2A:D7DB   8   8   INC $089E
2A:D7DE   8   8   INC $02
2A:D7E0   8   8   INC $02
2A:D7E2   8   8   RTS
```

### 2A:D872

A later mode four inhibit writer.

```asm
; Source    M   X   Instruction       Interpretation
2A:D872   8   8   DEC $0880
2A:D875   8   8   BNE $2A:D898      ; Wait for zero before incrementing $08A4.
2A:D877   8   8   LDA #$13
2A:D879   8   8   STA $00C1
2A:D87C   8   8   INC $08A4         ; This affects the common tail in the same visit.
```

### 2A:DCE0

Temporary change of DP during cleanup.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCE0   8   8   REP #$20
2A:DCE2  16   8   LDA $0892
2A:DCE5  16   8   BEQ $2A:DD01      ; A zero saved slot bypasses the DP change entirely.
2A:DCE7  16   8   PHD
2A:DCE8  16   8   TCD               ; The nonzero path saves DP, selects the saved slot and forces byte widths.
2A:DCE9  16   8   SEP #$30
2A:DCEB   8   8   JSL $00DB67
2A:DCEF   8   8   PLD               ; Restore the actor DP before the control flag updates.
2A:DCF0   8   8   STZ $08E6
2A:DCF3   8   8   STZ $08ED
2A:DCF6   8   8   LDA $00C4
2A:DCF9   8   8   AND #$ED
2A:DCFB   8   8   STA $00C4
2A:DCFE   8   8   LDA #$FF          ; Return $FF on this path. The zero planner ignores incoming A.
2A:DD00   8   8   RTS
```

### 2A:DD01

Empty cleanup return.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD01  16   8   SEP #$30          ; Restore byte widths before returning to $2AD71A.
2A:DD03   8   8   RTS
```

### 00:DB67

Release of the selected record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and mode together.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Leave the long caller in byte mode.
00:DB73   8   8   RTL
```

### 2A:D939

First output record reads the raw phases.

```asm
; Source    M   X   Instruction       Interpretation
2A:D939   8   8   LDA #$04
2A:D93B   8   8   STA $1E28
2A:D93E   8   8   LDA $3C
2A:D940   8   8   STA $1E29         ; Direct copy of channel zero.
2A:D943   8   8   LDA $089D
2A:D946   8   8   LSR A             ; Use half of the auxiliary index as a separate bias selector.
2A:D947   8   8   TAX
2A:D948   8   8   CLC
2A:D949   8   8   LDA $3D
2A:D94B   8   8   ADC $DB27,X
2A:D94E   8   8   STA $1E2A         ; Publish the biased second byte.
2A:D951   8   8   LDA $3E
2A:D953   8   8   STA $1E2B         ; Copy channel two without masking.
```

### 2A:D972

Second record uses an additional channel zero bias.

```asm
; Source    M   X   Instruction       Interpretation
2A:D972   8   8   CLC
2A:D973   8   8   LDA $3C
2A:D975   8   8   ADC $0898         ; Add $0898 to the raw value without changing the actor byte.
2A:D978   8   8   STA $1E31
2A:D97B   8   8   CLC
2A:D97C   8   8   LDA $3D
2A:D97E   8   8   ADC $DB27,X
2A:D981   8   8   STA $1E32         ; The second byte uses the same indexed bias as the preceding record.
2A:D984   8   8   LDA $3E
2A:D986   8   8   STA $1E33         ; The third remains a direct copy.
```

### 2A:DB72

Auxiliary index update.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB72   8   8   LDA $089E
2A:DB75   8   8   BEQ $2A:DB82      ; A zero enable leaves the index alone.
2A:DB77   8   8   INC $089D
2A:DB7A   8   8   LDA $089D
2A:DB7D   8   8   AND #$3F          ; Otherwise wrap the incremented index to six bits.
2A:DB7F   8   8   STA $089D
2A:DB82   8   8   RTS
```

### 2A:D40F

Action $0A clears the secondary bias.

```asm
; Source    M   X   Instruction       Interpretation
2A:D40F   8   8   STZ $0898         ; Start from zero after the two-channel barrier.
2A:D412   8   8   INC $03
2A:D414   8   8   INC $03
2A:D416   8   8   RTS
```

### 2A:D417

Prepare the secondary bias.

```asm
; Source    M   X   Instruction       Interpretation
2A:D417   8   8   CLC
2A:D418   8   8   LDA $0898
2A:D41B   8   8   ADC #$FF
2A:D41D   8   8   STA $0898
2A:D420   8   8   CMP #$F8
2A:D422   8   8   BCS $2A:D428      ; The first eight decrements yield $FF through $F8. The ninth yields $F7 and selects offset eight.
2A:D424   8   8   INC $03
2A:D426   8   8   INC $03
2A:D428   8   8   RTS
```

### 2A:D429

Consume the settled phases.

```asm
; Source    M   X   Instruction       Interpretation
2A:D429   8   8   JSR $DB83         ; Pass the phases through the command input routine below.
```

### 2A:DB83

Prepare command inputs.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB83   8   8   REP #$20
2A:DB85  16   8   LDA #$0000
2A:DB88  16   8   STA $7F81
2A:DB8B  16   8   LDA #$0028
2A:DB8E  16   8   STA $7F84
2A:DB91  16   8   LDA #$FFE0
2A:DB94  16   8   STA $7F87
2A:DB97  16   8   SEP #$20          ; Return to byte A before copying the phase bytes.
2A:DB99   8   8   STZ $7F80
2A:DB9C   8   8   STZ $7F83
2A:DB9F   8   8   STZ $7F86
```

### 2A:DBA2

Separate command input uses the three raw bytes.

```asm
; Source    M   X   Instruction       Interpretation
2A:DBA2   8   8   LDA $3C
2A:DBA4   8   8   STA $7F89         ; Write channels in order to the consecutive command input bytes at $7F89 through $7F8B.
2A:DBA7   8   8   LDA $3D
2A:DBA9   8   8   STA $7F8A
2A:DBAC   8   8   LDA $3E
2A:DBAE   8   8   STA $7F8B
2A:DBB1   8   8   STZ $7F8F
2A:DBB4   8   8   LDA $0880
2A:DBB7   8   8   STA $7F90
2A:DBBA   8   8   LDA $0881
2A:DBBD   8   8   STA $7F91
2A:DBC0   8   8   LDA #$10
2A:DBC2   8   8   STZ $7F8C
2A:DBC5   8   8   STA $7F8D
2A:DBC8   8   8   STZ $7F8E
2A:DBCB   8   8   LDA #$02
2A:DBCD   8   8   LDY #$2D
2A:DBCF   8   8   JSL $7E2683       ; The command number $2D in Y is distinct from an actor ID or a phase target.
```

### 00:8016

Startup installs the command bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:8016   8   8   JSL $00CE41       ; The bank zero copy runs before the separate bank $08 relocation.
```

### 00:8036

Startup data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DBR $06 selects the bank for $DAB0 and other absolute data words. Low absolute addresses map to low WRAM.
```

### 00:CE41

Specific copy for $7E2683.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; A8 X16. Copy $014F bytes in descending index order.
00:CE46   8  16   LDA $00CCF2,X     ; Source starts at $00CCF2.
00:CE4A   8  16   STA $7E2680,X     ; Destination starts at $7E2680. Offset three supplies the command entry.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46
00:CE51   8  16   SEP #$10          ; Restore byte indexes.
00:CE53   8   8   RTL
```

### 00:CCF5

ROM source of the runtime command entry.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; Executed at $7E2683. Relative displacement $004F reaches $7E26D5, the copy of $00CD47.
```

### 00:CD47

ROM source of the runtime command body.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait while bit six is set. The initial byte A is saved.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Forward the saved input byte.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Y supplies the command byte.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Wait for completion through the same bit test.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200
00:CD79  7E:2707   8   8   RTL               ; RTL with unchanged M and X widths. This route contains no REP, SEP or PLP.
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp.Bosses.X2/Module.cs`
- `EnemyExtractor/RomImage.cs`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- The arithmetic was checked over all byte pairs using the decoded binary operations. Controller timings count eligible updates. There was no live register trace, replay or host parity test. Damage, mode changes and skipped updates can interrupt a sequence.
- The three bytes feed two output records and the command $2D input. Their physical orientation and any downstream normalization are unresolved. The control path establishes the raw values and timing without reconstructing media or computing the external chip results.
- Only dispatch entries on the reviewed paths are followed. The attack effects, projectile contacts, full defeat sequence and other actor users of this shared WRAM region are outside this note. The effects of the relocated command bridge are distinguished from its caller-side calculations.
