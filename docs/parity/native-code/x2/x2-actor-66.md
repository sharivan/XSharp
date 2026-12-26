# X2 — Stage $07 large drillable receiver, ID $66, and its type 1 children

X2 USA, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The fifteen $40-byte type 3 slots start at $0D18. $00:D1C7 sets M8/X8 for each scan and $00:D1CD calls the active slot preamble. Directory and bridge addresses use the $80 LoROM mirror, following EnemyExtractor. Low-bank callers execute equivalent words in bank $00. The regular data bank is $06 from $00:8038..803B. $00:DD60 claims the proximity record with status one, $00:DD75 and $00:DD7B copy the ID and variant, and $00:DD92 installs the record link. ID $66 is the large, stationary drillable map receiver. Camera admission uses unsigned word comparisons (X - $1E5D + 64) < 384 and (Y - $1E60 + 64) < 352. Camera removal frees the event status. Lethal weapon contact leaves the current event status set, requests up to four ID $37 children, writes four map words and frees the slot. The weapon scan at $08:D79A clears HP bit 7, checks HP, +$30 and +$0E and stops at the first overlap accepted by $08:D865 in the nine $40-byte slots from $10D8 through $12D8. Rejection still consumes this overlap. No local cooldown or state progression beyond the initialization byte was found. From $29:D3DF -> $29:ECD6, the fourteen seven-byte events agree with the stage $07 package and the placement index. Decimal event indices 13,16,17,18,19,20,39,40,43,44,45,46 carry $21 and select operation $09, replacing four cells with $0020. Indices 112 and 115 carry $1E and select operation $0B, replacing them with $000E. All offsets are relative to each event origin, in order (0,0), (0,16), (16,0), (16,16).

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $66 slot | +$01 | 1 | Initialization latch, zero on first entry and one afterwards. Any nonzero value bypasses setup. | `02:D2AA`, `02:D2AE` |
| Type 3 ID $66 slot | +$05 | 2 | Integer X for camera checks, child positions and map-edit origin. | `80:D213`, `02:D2DC`, `02:D29E` |
| Type 3 ID $66 slot | +$08 | 2 | Integer Y for camera checks, child positions and map-edit origin. | `80:D217`, `02:D2E1`, `02:D29E` |
| Type 3 ID $66 slot | +$0A | 1 | Actor ID doubled for the bank-local dispatch. The value here is $66. | `80:D221`, `80:D225` |
| Type 3 ID $66 slot | +$0B | 1 | Subtype used twice, unmasked in the map comparison and as the base of the randomized child parameter. | `02:D295`, `02:D2EA`, `02:D2EC` |
| Type 3 ID $66 slot | +$0C | 2 | Link into bank $7E event status. The camera exit clears a nonzero link target. The break exit bypasses that write. | `02:D2CB`, `02:D2F6` |
| Type 3 ID $66 slot | +$0E | 1 | Contact flags start at $02. The dispatcher clears bit 7 before each visit. A zero byte can skip the weapon scan. | `80:D21F`, `02:D2B4`, `02:D2CF` |
| Type 3 ID $66 slot | +$20 | 2 | Descriptor address $DC0F in data bank $06. Its first four bytes are zero X and Y offsets and half extents $11 on each axis. | `02:D2BE`, `02:D2C1`, `02:D2CF` |
| Type 3 ID $66 slot | +$27 | 1 | Two initial hit points. The scan removes bit 7 before testing remaining health. | `02:D2B2`, `02:D2CF` |
| Type 3 ID $66 slot | +$28 | 1 | Response selector $19 for the shared indexed weapon table. | `02:D2B8`, `02:D2CF` |
| Type 3 ID $66 slot | +$30 | 1 | Byte cleared at initialization. A nonzero value inhibits weapon processing, with no countdown in this routine. | `02:D2BA`, `02:D2CF` |
| Type 1 child at X | +$00 | 1 | Occupancy incremented only after successful allocation. | `02:D274` |
| Type 1 child at X | +$0A | 1 | Child selector $37. | `02:D279` |
| Type 1 child at X | +$0B | 1 | The random subtype has bit 7 set for launch. It is replaced by slot parity after the launch setup. | `02:D295`, `02:D297`, `02:D299`, `01:F085`, `01:F0BC`, `01:F0E8` |
| Type 1 child at X | +$11 | 1 | Fixed child attribute $30. | `02:D27E` |
| Type 1 child at X | +$05 | 2 | Copy of the integer parent X position. | `02:D29E` |
| Type 1 child at X | +$08 | 2 | Copy of the integer parent Y position. | `02:D29E` |
| Low WRAM | $0000 | 1 | First random low bit used while constructing the child subtype. | `02:D287`, `02:D291` |
| Low WRAM | $002C | 2 | World X supplied to the shared map decoder. | `02:D2DE`, `02:D2F2` |
| Low WRAM | $002E | 2 | World Y supplied to the shared map decoder. | `02:D2E3`, `02:D2F2` |
| Low WRAM | $0004 | 1 | Primary status. Zero for the $80 callback, one for survival and $FF for depletion. Saved before the contact helper. | `08:DACE`, `08:DB2C`, `08:DB54`, `08:DB96` |
| Low WRAM | $0005 | 1 | Secondary status becomes one for the rejected branch, setting V. The actor only reads Z and N. | `08:DAC3`, `08:DB58`, `08:DB75`, `08:DB99` |
| Weapon slot at X | +$01 | 1 | State after weapon contact. $04 on rejection, $08 on survival or $06 on depletion. | `08:DB13`, `08:DB31`, `08:DB82` |
| Weapon slot at X | +$30 | 1 | Weapon-side gate incremented on reflected shots and surviving non-$0F hits. | `08:DB23`, `08:DB93` |
| Low WRAM | $1FAD | 1 | Low stage byte used for the relative operation directory. | `2A:A826`, `2A:A82F` |
| Low WRAM | $0020 | 2 | Recipe pointer into data bank $04 while DP is zero. | `2A:A836`, `2A:A847`, `2A:A873` |
| Low WRAM | $0024 | 2 | Recipe-relative word source advanced once after each map write. | `2A:A8AA`, `2A:A8C2`, `2A:A8CB` |
| Type 1 child at X | +$01 | 1 | Use zero for launch setup and one for subsequent motion. | `01:F068`, `01:F06F` |
| Type 1 child at X | +$0C | 2 | Optional one-time Y constraint. No parent link is established by this allocator. | `01:F0F3`, `01:F0FB`, `01:F0FD` |
| Type 1 child at X | +$10 | 1 | Incrementing counter selects alternate update counts via carry. | `01:F0B8`, `01:F10A`, `01:F127` |
| Type 1 child at X | +$1A | 2 | Signed X launch velocity in 1/256 pixels per update. | `01:F0CD`, `01:F0D0`, `01:F11F` |
| Type 1 child at X | +$1C | 2 | Signed Y launch velocity, positive upward, in 1/256 pixels per update. | `01:F0DA`, `01:F0DD`, `01:F106`, `01:F11F` |
| Type 1 child at X | +$1E | 2 | Two acceleration bytes in Y then X order. A word store initializes them to $30 and $00. | `01:F0C3`, `01:F11F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC5A` | `4F FE` | `80` | `80:FE4F` | `80:D225` | Type 3 selector $66 at $80:FB8E + 2*$66, interpreted in the program bank. |
| `80:FE50` | `AA D2 02` | encoded | `02:D2AA` | `80:FE4F` | Long call to the stage breakable logic. |
| `02:D2C6` | `13 D8 00` | encoded | `00:D813` | `02:D2C5` | Check camera bounds. |
| `02:D2CC` | `4B DB 00` | encoded | `00:DB4B` | `02:D2CB` | Reset status link on camera removal, then clear this slot. |
| `02:D2D0` | `9A D7 08` | encoded | `08:D79A` | `02:D2CF` | Shared weapon collision and damage response. |
| `02:D2D8` | `69 D2` | `02` | `02:D269` | `02:D2D7` | Allocate children under the parent direct page. |
| `02:D2F3` | `11 A8 2A` | encoded | `2A:A811` | `02:D2F2` | Decode stage map edits with absolute scratch coordinates. |
| `02:D2F7` | `5C DB 00` | encoded | `00:DB5C` | `02:D2F6` | Clear slot without clearing its linked status. |
| `02:D2FD` | `1E 85 00` | encoded | `00:851E` | `02:D2FC` | Surviving-hit request service. |
| `02:D26F` | `97 DA 00` | encoded | `00:DA97` | `02:D26E` | Find a free type 1 slot. |
| `02:D282` | `42 CB 08` | encoded | `08:CB42` | `02:D281` | First random low bit per successful allocation. |
| `02:D28B` | `42 CB 08` | encoded | `08:CB42` | `02:D28A` | Second random low bit per successful allocation. |
| `02:D29F` | `D4 E2 08` | encoded | `08:E2D4` | `02:D29E` | Copy the parent integer position into X. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | The zero callback offset of every $80 entry in the stage breakable row. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | First request on the surviving-damage path. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Compute contact position. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Rejection feedback. |
| `04:DEE0` | `5F E5` | `04` | `04:E55F` | `2A:A833` | Stage $07 operation $09 word for the twelve $21 placements. DB=$04. |
| `04:DEE4` | `9E E5` | `04` | `04:E59E` | `2A:A833` | Stage $07 operation $0B word for the two $1E placements. DB=$04. |
| `2A:A84C` | `EB A8` | `2A` | `2A:A8EB` | `2A:A84B` | Empty recipe return. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Resolve first map cell address. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Post-write helper. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Pending update helper. |
| `2A:A8E9` | `67 A8` | `2A` | `2A:A867` | `2A:A8E8` | Return to next recipe command. |
| `80:F6C1` | `EA F7` | `80` | `80:F7EA` | `80:D01C` | Regular type 1 directory at $80:F653 plus $6E for ID $37. |
| `80:F7EB` | `68 F0 01` | encoded | `01:F068` | `80:F7EA` | Shared child entry. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | Live child update. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Child X launch index. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Child Y launch index. |
| `01:F0EE` | `90 C6 08` | encoded | `08:C690` | `01:F0ED` | Child initialization tail. |
| `01:F10D` | `13 D8 00` | encoded | `00:D813` | `01:F10C` | Pre-motion camera check. |
| `01:F11C` | `5C DB 00` | encoded | `00:DB5C` | `01:F11B` | Retire the child only. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Integrate the child with both accelerations subtracted. |
| `01:F124` | `73 C6 08` | encoded | `08:C673` | `01:F123` | Advance child sequence. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | Selected display tail. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Type 3 slot preamble and actor ID dispatch through the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; Occupied slots enter with byte A and indexes from $80:D1C7. Save integer coordinates as words for the frame.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 in the current contact byte before dispatch.
80:D221   8   8   LDA $0A           ; Read the type 3 selector. Doubling $66 selects byte offset $CC.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Program-bank word at $80:FC5A chooses the bridge. The matching low-bank mirror has the same bytes.
```

### 80:FE4F

ID $66 long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE4F   8   8   JSL $02D2AA       ; Enter bank $02 with actor direct page and M8/X8. Normal dispatch uses the short return saved by JSR $D211.
80:FE53   8   8   RTS               ; Return to the slot loop after the controller or a tail retirement service returns long.
```

### 02:D2AA

Initialize once, then apply the actor window on every visit.

```asm
; Source    M   X   Instruction       Interpretation
02:D2AA   8   8   LDX $01           ; Any nonzero phase bypasses setup. This slot uses no even-offset action table.
02:D2AC   8   8   BNE $02:D2C5
02:D2AE   8   8   INC $01           ; Phase zero becomes one and falls through to the first check.
02:D2B0   8   8   LDA #$02
02:D2B2   8   8   STA $27           ; Start with two hit points.
02:D2B4   8   8   STA $0E           ; Write contact flags $02. No movement or draw service runs in this handler.
02:D2B6   8   8   LDA #$19
02:D2B8   8   8   STA $28           ; Select response row $19.
02:D2BA   8   8   STZ $30           ; Clear the weapon scan gate.
02:D2BC   8   8   REP #$20
02:D2BE  16   8   LDA #$DC0F
02:D2C1  16   8   STA $20           ; Store a 16-bit DB-relative collision descriptor pointer.
02:D2C3  16   8   SEP #$20
02:D2C5   8   8   JSL $00D813       ; $00:D813 widens A for unsigned word comparisons and returns M8 with carry set for a point outside the camera margin.
02:D2C9   8   8   BCC $02:D2CF      ; Only points inside both intervals reach the weapon scan.
02:D2CB   8   8   JML $00DB4B       ; Reset the nonzero $7E status link before clearing the actor. No children or map write.
```

### 02:D2CF

Weapon result flags and destructive branch.

```asm
; Source    M   X   Instruction       Interpretation
02:D2CF   8   8   JSL $08D79A       ; Scan eligible weapons at $10D8 through $12D8. $08:D79A returns byte status and restores byte indexes.
02:D2D3   8   8   BEQ $02:D300      ; Zero skips the request and returns, leaving the slot live.
02:D2D5   8   8   BPL $02:D2FA      ; A positive result reaches the surviving-hit path. A negative result takes the break path.
02:D2D7   8   8   JSR $D269         ; Try up to four type 1 children first. Lack of room never cancels the map edit.
02:D2DA   8   8   REP #$20
02:D2DC  16   8   LDA $05
02:D2DE  16   8   STA $002C         ; Pass integer world X through shared absolute scratch. Actor direct page remains selected here.
02:D2E1  16   8   LDA $08
02:D2E3  16   8   STA $002E         ; Pass integer world Y in the next word.
02:D2E6  16   8   SEP #$20
02:D2E8   8   8   LDA #$09          ; Default to map operation $09.
02:D2EA   8   8   LDX $0B
02:D2EC   8   8   CPX #$1E          ; Only the exact byte $1E selects operation $0B. Other values including the placed $21 take $09.
02:D2EE   8   8   BNE $02:D2F2
02:D2F0   8   8   LDA #$0B
02:D2F2   8   8   JSL $2AA811       ; Enter the stage map service with both coordinates supplied. PHP and PLP preserve M8/X8.
02:D2F6   8   8   JML $00DB5C       ; Skip the status reset used by camera removal. Clear words +$00, +$02 and +$0E.
```

### 02:D2FA

Positive response and common zero return.

```asm
; Source    M   X   Instruction       Interpretation
02:D2FA   8   8   LDA #$20          ; Select request $20 only on a nonzero nonnegative scan result.
02:D2FC   8   8   JSL $00851E       ; Submit the request through the shared service. The slot remains active. $00:8552..8561 queues two-byte records without deduplicating this request.
02:D300   8   8   RTL               ; The zero scan result returns directly here.
```

### 02:D269

Best-effort type 1 child allocation, including the last pass when Y is zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D269   8   8   REP #$10          ; Keep A short but use word indexes during allocation.
02:D26B   8  16   LDY #$0003        ; Four passes for Y=3,2,1,0. None of the three helpers in this loop changes Y.
02:D26E   8  16   JSL $00DA97       ; $00:DA97 scans $1818 to below $1D18 in $20 strides and returns M8/X16 with X at the free slot on Z=1.
02:D272   8  16   BNE $02:D2A7      ; A failed search ends the loop immediately, retaining earlier children and consuming no random draws for the failed pass.
02:D274   8  16   INC $0000,X       ; Activate the free child and write type 1 selector $37 plus attribute $30.
02:D277   8  16   LDA #$37
02:D279   8  16   STA $000A,X
02:D27C   8  16   LDA #$30
02:D27E   8  16   STA $0011,X
02:D281   8  16   JSL $08CB42       ; Take bit zero from the updated random state at $09D6. The service preserves the width flags.
02:D285   8  16   AND #$01
02:D287   8  16   STA $0000         ; Hold the first low bit in absolute scratch, outside the parent slot.
02:D28A   8  16   JSL $08CB42       ; Advance the generator again for a second low bit. The calls are consecutive, so no independence assumption is needed.
02:D28E   8  16   AND #$01
02:D290   8  16   CLC
02:D291   8  16   ADC $0000
02:D294   8  16   CLC
02:D295   8  16   ADC $0B           ; Add the parent subtype to the sum of both bits modulo 256.
02:D297   8  16   ORA #$80
02:D299   8  16   STA $000B,X       ; Bit 7 is forced high. Placed subtype $21 gives $A1..$A3 and $1E gives $9E..$A0 before the child runs.
02:D29C   8  16   REP #$20
02:D29E  16  16   JSL $08E2D4       ; $08:E2D4 copies parent words +$05 and +$08 to the same offsets in X. No parent pointer is written here.
02:D2A2  16  16   SEP #$20
02:D2A4   8  16   DEY
02:D2A5   8  16   BPL $02:D26E      ; Loop while the decremented word Y is nonnegative.
02:D2A7   8  16   SEP #$10          ; Both exits restore byte indexes before RTS.
02:D2A9   8   8   RTS
```

### 08:DAB2

Apply the $19 receiver row to the first overlapping weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; The overlap handler has zero-extended weapon +$0A into $0000. Treat only the low byte here as the row selector.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; At DB=$06, $F3A4 + 2*$19 gives $F3D6. Its $0383 word is a relative displacement, yielding row base $06:F727.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID as a byte offset. The next directory word is $03A9, delimiting 38 columns.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Default secondary result is zero.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default primary result is one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Verified nonnegative columns are $04=$10, $0A=$01, $0F=$01 and $13=$05. All remaining entries in this row are $80.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative goes to the HP path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; A row byte $80 gives index zero, selecting $08:DB7D via the bank-local callback word.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; After the callback, rejoin result staging without subtracting health.
```

### 08:DAFD

Ordinary damage route for all four positive entries in this row.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27           ; The extra $19/$1A weapon checks concern weapon IDs, independent of receiver row $19. Neither is a positive column here.
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the byte at row base plus weapon ID from the low seven HP bits.
08:DB05   8  16   BMI $08:DB28      ; A negative remainder breaks the receiver.
08:DB07   8  16   BEQ $08:DB28      ; Exact depletion takes the same route.
08:DB09   8  16   STA $27           ; The two one-point columns leave one HP on a fresh receiver.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; The shared service already submits $20 on survival. The actor submits $20 again after the return.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Put the weapon in state $08 and clear the next two state bytes.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Weapon $0F skips the weapon-side +$30 increment.
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34      ; Rejoin the marker write.
```

### 08:DB28

Lethal response and common marker.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear low HP on a lethal hit and return primary status $FF.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set the weapon state to $06 on depletion.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set bit 7 on either damage outcome. A subsequent scan masks this bit off again.
```

### 08:DB54

Recover result flags after hit-position calculation.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004         ; Save both status bytes on the stack before invoking the contact-position helper.
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; $08:E191 preserves caller flags and supplies contact coordinates to the weapon.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Force both accumulator and indexes back to eight bits.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; Set overflow when secondary status is nonzero. ID $66 only checks zero and sign.
08:DB77   8   8   PLA               ; Pull the primary result last. N and Z survive RTL into $02:D2D3.
08:DB78   8   8   RTL
```

### 08:DB7D

Row byte $80 response for rejected weapons.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Write weapon state $04 and clear +$02.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; The shared callback exempts $04 and $0F from the gate increment. Both are positive columns for this receiver and bypass this callback.
08:DB93   8  16   INC $0030,X
08:DB96   8  16   STZ $0004         ; Primary status zero and secondary status one. The actor sees a zero result with no hit-point loss.
08:DB99   8  16   INC $0005
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Submit $2A, then resume the common collision return.
08:DBA2   8  16   RTS
```

### 2A:A811

Stage-relative map operation selection for the two placed variants.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP
2A:A812   8   8   SEP #$30          ; Double the byte argument into Y after preserving caller flags.
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A
2A:A819   8   8   TAY
2A:A81A   8   8   PHD
2A:A81B   8   8   PHB
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Select data bank $04. The subsequent PLD selects direct page zero.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD
2A:A824   8   8   REP #$31
2A:A826  16  16   LDA $1FAD         ; Use the low stage byte as an index into a word displacement table.
2A:A829  16  16   AND #$00FF
2A:A82C  16  16   ASL A
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; For stage $07, add the displacement $00AA at $04:DE32 to $12 or $16. The displacement is relative to $DE24.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read the bank-$04 recipe address at $DEE0 or $DEE4.
2A:A836  16  16   STA $20           ; This is the shared low-memory pointer. The actor descriptor at slot +$20 is separate.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Both reviewed stage $07 records begin with $01, and select the first map path.
2A:A849  16  16   BNE $2A:A84E
2A:A84B  16  16   JMP $A8EB         ; Only a zero first word exits immediately.
```

### 2A:A84E

Select map base and test each command in the recipe.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Low bit set takes $A860 with X=0 for both records.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28
2A:A862  16  16   LDY #$0001        ; Skip the header byte. Commands are seven bytes apiece.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2
2A:A86A  16  16   STZ $1FE0
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6
2A:A873  16  16   LDA ($20),Y       ; Read $85 at recipe offsets 1 and 8, then $00 at offset 15.
2A:A875  16  16   AND #$007F
2A:A878  16  16   BEQ $2A:A8EB      ; End when the low seven bits are zero, ignoring the high byte of the fetch.
```

### 2A:A87A

Resolve the two columns of the four-cell break patch.

```asm
; Source    M   X   Instruction       Interpretation
2A:A87A  16  16   LSR A             ; Command $85 masked to $05 carries out bit zero and leaves a run of two.
2A:A87B  16  16   BCC $2A:A886
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6         ; Increment the axis offset twice for a vertical run.
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08
2A:A888  16  16   STA $0A
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add world X to a displacement of zero in column one and $0010 in column two.
2A:A898  16  16   STA $00
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add world Y to a zero displacement in both columns.
2A:A8A1  16  16   STA $02
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Both columns use a word stream beginning $0010 bytes after the recipe base.
2A:A8AA  16  16   STA $24
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9
2A:A8B3  16  16   JSL $08CC28       ; Resolve a cell address from the staged coordinates under the first map path.
2A:A8B7  16  16   BRA $2A:A8BD      ; Resume at the common store.
```

### 2A:A8BD

Apply recipe words to the foreground map and advance Y by one cell.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; The two words at $04:E56F are $0020 for operation $09. At $04:E5AE they are $000E for $0B.
2A:A8C4  16  16   STA $7E2800,X     ; Store map words at $7E:2800 plus the resolved offset.
2A:A8C8  16  16   JSR $A8EF         ; Run the shared update helper after the logical write.
2A:A8CB  16  16   INC $24           ; Advance the word source by two bytes.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010        ; Move the selected coordinate by $0010 pixels.
2A:A8D9  16  16   STA $00,X
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat until this column is complete.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8
2A:A8E5  16  16   JSR $A95A         ; A pending update can invoke the follow-up helper.
```

### 2A:A8E8

Next command.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8E8  16  16   JMP $A867         ; Retry command decode with the advanced index.
```

### 2A:A8EB

Map operation epilogue.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore data bank, direct page and flags before the long return.
2A:A8EC  16  16   PLD
2A:A8ED  16  16   PLP
```

### 2A:A8EE

Return to the ID $66 break exit.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; This caller entered the service at M8/X8.
```

### 80:D018

Occupied type 1 child dispatch under the regular $80:D008 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Dispatch the occupied child in byte mode after $80:D00E.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; $37 doubled is $6E. Read the target at $80:F6C1.
```

### 80:F7EA

Type 1 ID $37 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7EA   8   8   JSL $01F068       ; Child updates run under a separate direct page.
80:F7EE   8   8   RTS
```

### 01:F068

Type 1 child phase test.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; Only the initial pass reads the original subtype.
01:F06C   8   8   JMP $F0F1         ; All later visits jump to motion.
```

### 01:F06F

Select the type 1 descriptor directory and mask the parent-supplied parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Enter the live phase.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37          ; The $37 children specifically select $ED34 instead of $EB38.
01:F07A  16   8   BNE $01:F07F
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E           ; Save a pointer in slot +$0E for the following indirect reads.
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Low seven subtype bits select a four-byte row. The high bit remains available in the slot.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY
01:F08B  16  16   SEP #$20          ; The intervening initialization uses byte A and word indexes. Only the subsequent control logic is covered.
```

### 01:F0B8

Independent child launch and replacement of the input subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:F0B8   8  16   STZ $10           ; Reset the update counter.
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A           ; BIT is a word read of +$0A and +$0B. N comes from the subtype high bit, which $02:D297 forces for every child here.
01:F0BE  16  16   BPL $01:F0DF
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Initialize the word at +$1E to $0030, giving vertical acceleration $30 and horizontal acceleration zero.
01:F0C5  16  16   JSL $08CB42       ; Perform another random step, this time in the child update.
01:F0C9  16  16   AND #$000E
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Use an even offset $00..$0E for one of eight X velocity words at $06:EE38.
01:F0D0  16  16   STA $1A
01:F0D2  16  16   JSL $08CB42       ; A second launch draw supplies the Y index.
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Load one of eight Y velocity words at $06:EE48.
01:F0DD  16  16   STA $1C
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Derive the slot index parity from the distance between D and $1818.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20
01:F0E8   8  16   STA $0B           ; Replace the original parameter with $00 or $20 according to slot parity.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y
01:F0ED   8  16   JML $08C690       ; Transfer to the shared initialization service. No motion occurs on this first child pass.
```

### 01:F0F1

Type 1 child motion prelude, optional one-time height constraint and culling.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C           ; The parent helper does not install a height limit at +$0C. A nonzero word enables an unsigned comparison.
01:F0F5  16   8   BEQ $01:F108
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; If integer Y exceeds that nonzero threshold, clamp it, clear the limit and use the logical half of the negated Y velocity.
01:F0FB  16   8   STA $08
01:F0FD  16   8   STZ $0C
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Advance a byte counter with wraparound. This code does not expire a child at a fixed age.
01:F10C   8   8   JSL $00D813       ; Check the same integer camera margins before movement.
01:F110   8   8   BCC $01:F11F
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; ID $37 skips the separate ID $08 counter update.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Tail-clear the child slot without touching any status link.
```

### 01:F11F

Child integration and alternating display gate.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Subtract acceleration, add the resulting X velocity to +$04..06 and subtract Y velocity from +$07..09.
01:F123   8   8   JSL $08C673       ; Advance the shared sequence before testing frame parity.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Keep the low counter bit in carry while LDX supplies the parity test for BEQ.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132
01:F12E   8   8   BCS $01:F138      ; Odd slots skip the final service on odd counts.
01:F130   8   8   BRA $01:F134
```

### 01:F132

Shared display tail.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip the service on even counts.
01:F134   8   8   JML $00D859       ; Use the draw-window service for the selected parity.
```

### 01:F138

Return after a skipped service.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; The movement update already ran.
```

## Sources

- `XSharp/Engine/BaseEngine.cs`
- `EnemyExtractor/RomImage.cs`
- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `tools/levels/x2-breakables.json`
- `tools/levels/hooks/x2_breakables.py`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharpShared/Engine/Levels/NativeBreakableCatalog.cs`
- `XSharp/Engine/NativeBreakable.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`
- `XSharp.Tests/BreakableTests.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`

## Open questions

- For all fourteen placements, events/native.json matches the ROM tuples and entities/entities.json matches the resulting origin and four-cell map patch. The $21 source records are $29:ED3B, ED51, ED58, ED60, ED67, ED6F, EE02, EE09, EE1F, EE26, EE2E and EE36. The $1E pair is $29:F037 and F04D. The package contains one func_breakable per matching origin. No runtime traversal or spawn order was measured.
- MMXCoreLoader.cs lines 1016-1021 and the X2 route in BaseEngine.cs line 4840 through AddNativeX2Breakable use NativeBreakableCatalog. The regeneration hook also maps the numeric identity to the same behavior properties. The catalog throws for unlisted variants, as asserted by BreakableTests.cs. The native map comparison at $02:D2EC defaults every non-$1E input to $09. No other variant was found among these placements.
- The host presets agree on two HP, centered extents of 17 and reflection outside the four damaging attacks. Weapon names follow the project audit. Shoryuken $04 deals 16, Spin Wheel $0A deals 1, Giga Crush $0F deals 1 and charged Spin Wheel $13 deals 5. Breakable.TryResolveImpact matches names and variants and OnTakeDamage handles rejection. This does not establish the native first-overlap order, per-weapon state and gate bytes or the two $20 requests on a surviving hit.
- Breakable.OnExplode writes the supplied patch and disables respawning for the ungrouped preset. Native camera retirement clears the $7E status through +$0C, while destruction skips it. Neither proves permanence across a list rebuild. X2ActorCulling.IsOutsideCamera matches the unsigned thresholds, but the package uses proximity and KillOnOffscreen properties. Exact camera-edge equivalence for this receiver is unverified.
- The normal $00:CEEE type 3 pass precedes $00:CF39 type 1 processing. With $1F29 nonzero, $00:CF34 instead uses $00:D02D, whose $00:D039 branch bypasses the child controller for positive occupancy. Thus same-pass launch is conditional. $1F27 independently selects the restricted type 3 pass at $00:CEE9.
- Breakable.PlayBreakEffects invokes an output and loops over named explosion offsets. The stage $07 presets supply no such offsets and show no equivalent of $02:D269 or $01:F0C5..F0DD in the inspected receiver path. The package includes env_debris_material, which by itself does not demonstrate these per-break draws, pool limits or child motions.
- Child allocation consumes exactly two advances of $08:CB42 per success, then a separate two per child reaching launch setup. The allocator does not install a parent link. Launch X words at $06:EE38 in signed 1/256 units are -512, -256, 128, 384, -640, -384, 256, 512. Launch Y words at $06:EE48 are 768, 1024, 1408, 640, 896, 1152, 1280, 512. Pool pressure and update order determine actual consumption. The review excludes presentation data, live timing, save-state comparisons and execution of the host tests.
