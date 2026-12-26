# X2 — Rabbit Ride Armor attack collision and the $19 to $1A weapon change

Both X2 USA weapon IDs are runtime records in the $10D8 pool. A separate type 3 event, $2F, can initialize the Rabbit Ride Armor at $0CC8. Four actions of that fixed source try to create $19. The weapon samples the current source status, copies its coordinates and attribute and can switch to $1A without allocating again. Both bridge to the same code, yet a receiver can select a different response byte for each ID. The XSharp Rideroid G review treats player vehicle creation separately from the mounted enemy's own fist boxes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$00 | 1 | Ordinary activity test. Bit 7 also allows dispatch during the restricted pass. | `80:D0A8`, `80:D0CA`, `80:D0CE`, `00:DB69`, `03:8AA5` |
| Weapon D | +$01 | 1 | Even phase offset. Initialization chooses 2. A direct hit can write 8 or 6, both of which re-enter the same live test. | `01:A8DE`, `01:A8EF`, `08:DB13`, `08:DB31` |
| Weapon D | +$05 | 2 | Integer X copied from the fixed source. | `01:A920`, `01:A923` |
| Weapon D | +$08 | 2 | Integer Y copied from the fixed source. | `01:A925`, `01:A928` |
| Weapon D | +$0A | 1 | Weapon-local ID. Both $19 and $1A resolve to this entry. The live path can promote $19 to $1A. | `80:D100`, `01:A908`, `03:8AAB`, `08:DAA0` |
| Weapon D | +$0E | 1 | Dispatch clears bit 7. Phase 0 sets 1. Release clears both this and +$0F. | `80:D0FE`, `01:A8F2`, `00:DB6D` |
| Weapon D | +$11 | 1 | Attribute byte copied on every live update. | `01:A90C`, `01:A90F`, `08:D890` |
| Weapon D | +$1A | 2 | Two bytes zeroed on entry. No local integration. | `01:A8F4`, `01:A8F6` |
| Weapon D | +$20 | 2 | Runtime collision descriptor offset selected by $0CD7 bits 4 and 5. | `01:A916`, `01:A91B`, `01:A91E`, `08:D89B` |
| Weapon D | +$22 | 4 | Previous integer X and Y words. Restricted dispatch bypasses both stores. | `80:D0F4`, `80:D0F8`, `80:D0D0` |
| Weapon D | +$30 | 1 | Incoming phase saved transiently. Every live update clears it. | `01:A8F8`, `01:A90A`, `00:DB6F`, `08:D7B6`, `08:DB23` |
| Source $0CC8 | +$05 | 2 | Source integer X at $0CCD. | `01:A920`, `03:9803` |
| Source $0CC8 | +$08 | 2 | Source integer Y at $0CD0. | `01:A925`, `03:980C` |
| Source $0CC8 | +$0F | 1 | At $0CD7, bit 6 enables the weapon, bits 4 and 5 select a record and bit 3 selects $1A. | `01:A8FA`, `01:A902`, `01:A916`, `08:C6CD` |
| Source $0CC8 | +$11 | 1 | Source attribute at $0CD9. | `01:A90C` |
| WRAM | $1F25 | 1 | Restricted pass selector re-read during either traversal. | `80:CEF6`, `80:D0AF`, `80:D0DD` |
| WRAM | $1F35 | 1 | The late pass requires a nonzero byte. | `80:CEF1`, `80:CEAB` |
| Source $0CC8 | +$0A | 1 | Source controller selector, independent of weapon ID. | `80:CF58`, `80:CF5C`, `03:97E6` |
| WRAM | $1F30 | 2 | Address of the weapon selected during receiver contact. | `08:DA9D` |
| WRAM | $1F2F | 1 | Receiver-side copy of the weapon ID at contact time. | `08:DAA0`, `08:DAC9` |
| WRAM | $1F1E | 1 | Four callers increment the helper result. The stored byte is $1A on successful allocation and $02 on failure. It is not the new slot ID. | `03:826B`, `03:836C`, `03:848A`, `03:8628` |
| Source $0CC8 | +$03 | 1 | Entry latch for three actions or a nested byte offset for the fourth. The controller advances it before allocation. | `03:8263`, `03:8364`, `03:8482`, `03:8620`, `03:883A` |
| Source $0CC8 | +$02 | 1 | Source action byte. Switching writes the next action and clears the nested latch. | `03:8838`, `03:883A`, `03:80DE`, `03:80E0` |
| Receiver D | +$28 | 1 | Row selector. For row 3 the $19 and $1A columns at $06:F4E1..E2 hold $10 and $20. Row $0C instead has $05 and $10 at $06:F5EA..EB. | `08:DAB2`, `08:DAB9`, `08:DAD4`, `08:DB02` |
| Collision record in DBR $06 | +$00 | 4 | Signed center offsets and unsigned radii. In selector order the tuples (dx,dy,rx,ry) are (-7,7,21,15), (-32,2,21,15), (-40,4,21,19) and (-11,8,27,16). Facing can negate dx. | `01:A91E`, `08:D8A9`, `08:D8B4`, `08:D8BD`, `08:D8CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F93F` | `D1 F9` | `80` | `80:F9D1` | `80:D104` | ID $19 indexes $F90D + twice its value in the $80 mirror of bank $00. |
| `80:F9D2` | `DE A8 01` | encoded | `01:A8DE` | `80:F9D1` | Shared long target for weapon $19. |
| `80:F941` | `D6 F9` | `80` | `80:F9D6` | `80:D104` | ID $1A indexes $F90D + twice its value in the $80 mirror of bank $00. |
| `80:F9D7` | `DE A8 01` | encoded | `01:A8DE` | `80:F9D6` | Shared long target for weapon $1A. |
| `01:A8E3` | `ED A8` | `01` | `01:A8ED` | `01:A8E0` | Phase 0 initializes and falls through. |
| `01:A8E5` | `F8 A8` | `01` | `01:A8F8` | `01:A8E0` | Phase 2 uses the common live test. |
| `01:A8E7` | `F8 A8` | `01` | `01:A8F8` | `01:A8E0` | Phase 4 uses the common live test. |
| `01:A8E9` | `F8 A8` | `01` | `01:A8F8` | `01:A8E0` | Phase 6 uses the common live test. |
| `01:A8EB` | `F8 A8` | `01` | `01:A8F8` | `01:A8E0` | Phase 8 uses the common live test. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Ordinary update with position snapshot. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Restricted update without the snapshot. |
| `01:A92E` | `67 DB 00` | encoded | `00:DB67` | `01:A92D` | Long release tail target. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Restricted pass when scheduled late. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Ordinary pass when scheduled late. |
| `80:CF72` | `76 CF` | `80` | `80:CF76` | `80:CF5C` | First source slot word, ID 0. |
| `80:CF74` | `7B CF` | `80` | `80:CF7B` | `80:CF5C` | Second source slot word, ID 1. |
| `80:CF77` | `00 80 03` | encoded | `03:8000` | `80:CF76` | Long call to the observed source controller. |
| `80:CF7C` | `00 A0 02` | encoded | `02:A000` | `80:CF7B` | Long call for the other source type. |
| `03:8AA0` | `02 DB 00` | encoded | `00:DB02` | `03:8A9F` | Nine-slot weapon allocator. |
| `80:CE98` | `60 CF` | `80` | `80:CF60` | `80:CE97` | Restricted source call. |
| `80:CE9D` | `4F CF` | `80` | `80:CF4F` | `80:CE9C` | Normal source call. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Early restricted weapon call. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Early ordinary weapon call. |
| `03:8028` | `2E 80` | `03` | `03:802E` | `03:8018` | Initialize. |
| `03:802A` | `70 80` | `03` | `03:8070` | `03:8018` | Normal update. |
| `03:802C` | `34 87` | `03` | `03:8734` | `03:8018` | Clear the source. |
| `03:8612` | `1E 86` | `03` | `03:861E` | `03:860F` | Initialize the action and request $19. |
| `03:8614` | `34 86` | `03` | `03:8634` | `03:860F` | Nested offset 2. |
| `03:8616` | `91 86` | `03` | `03:8691` | `03:860F` | Nested offset 4. |
| `03:8618` | `CE 86` | `03` | `03:86CE` | `03:860F` | Nested offset 6. |
| `03:861A` | `DC 86` | `03` | `03:86DC` | `03:860F` | Nested offset 8. |
| `03:861C` | `91 86` | `03` | `03:8691` | `03:860F` | Nested offset 10. |
| `03:8268` | `9C 8A` | `03` | `03:8A9C` | `03:8267` | Weapon $19 request before animation 2. |
| `03:8369` | `9C 8A` | `03` | `03:8A9C` | `03:8368` | Weapon $19 request before animation 5. |
| `03:8487` | `9C 8A` | `03` | `03:8A9C` | `03:8486` | Weapon $19 request before animation 8. |
| `03:8625` | `9C 8A` | `03` | `03:8A9C` | `03:8624` | Weapon $19 request before animation $0B. |
| `03:810C` | `28 81` | `03` | `03:8128` | `03:80E0` | Source action $00. |
| `03:810E` | `8F 81` | `03` | `03:818F` | `03:80E0` | Source action $02. |
| `03:8110` | `EB 81` | `03` | `03:81EB` | `03:80E0` | Source action $04. |
| `03:8112` | `5F 82` | `03` | `03:825F` | `03:80E0` | Source action $06 requests weapon $19 on entry. |
| `03:8114` | `85 82` | `03` | `03:8285` | `03:80E0` | Source action $08. |
| `03:8116` | `ED 82` | `03` | `03:82ED` | `03:80E0` | Source action $0A. |
| `03:8118` | `60 83` | `03` | `03:8360` | `03:80E0` | Source action $0C requests weapon $19 on entry. |
| `03:811A` | `C9 83` | `03` | `03:83C9` | `03:80E0` | Source action $0E. |
| `03:811C` | `2A 84` | `03` | `03:842A` | `03:80E0` | Source action $10. |
| `03:811E` | `7E 84` | `03` | `03:847E` | `03:80E0` | Source action $12 requests weapon $19 on entry. |
| `03:8120` | `CC 84` | `03` | `03:84CC` | `03:80E0` | Source action $14. |
| `03:8122` | `F7 84` | `03` | `03:84F7` | `03:80E0` | Source action $16. |
| `03:8124` | `69 85` | `03` | `03:8569` | `03:80E0` | Source action $18. |
| `03:8126` | `0D 86` | `03` | `03:860D` | `03:80E0` | Source action $1A contains a nested $19 request. |
| `80:FBEC` | `45 FD` | `80` | `80:FD45` | `80:D225` | Type 3 actor $2F, independent of either weapon ID. |
| `80:FD46` | `90 97 03` | encoded | `03:9790` | `80:FD45` | Type 3 bridge operand. |
| `03:9795` | `9B 97` | `03` | `03:979B` | `03:9792` | Actor phase 0. |
| `03:9797` | `39 98` | `03` | `03:9839` | `03:9792` | Actor phase 2. |
| `03:9799` | `9B 9C` | `03` | `03:9C9B` | `03:9792` | Actor phase 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary weapon pass walks nine $40-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; Install each slot as D, beginning at $10D8.
80:D0A6  16   8   SEP #$30          ; Normalize M and X to byte widths.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Nonzero activity calls the position snapshot and dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A changed $1F25 can switch the next iteration to restricted rules.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; The exclusive upper address is $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass over the same records.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip zero activity.
80:D0CE   8   8   BPL $80:D0D5      ; Positive nonzero slots take only the visibility path.
80:D0D0   8   8   JSR $D0FA         ; Negative activity dispatches at $D0FA without saving a new position.
80:D0D3   8   8   BRA $80:D0DD      ; Skip visibility fallback after dispatch.
```

### 80:D0D5

Restricted visibility and loop continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Bit 7 of +$0E gates the common visibility service.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25         ; Re-read $1F25 after the slot. Zero can return to ordinary processing.
80:D0E0   8   8   BEQ $80:D0AF
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30          ; Restore byte widths before RTS.
80:D0EF   8   8   RTS
```

### 80:D0F0

Shared indexed dispatch, with optional ordinary snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save integer X to +$22.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save integer Y to +$24.
80:D0FA  16   8   SEP #$20          ; Restricted processing enters here. Normalize M before clearing bit 7 of +$0E.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E
80:D100   8   8   LDA $0A           ; Read the weapon-local ID.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Double in A8 and jump via a program-bank word. The bridge returns to the JSR that entered this routine.
```

### 80:F9D1

Weapon ID $19 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $01A8DE       ; Call the same bank $01 controller with M8/X8.
80:F9D5   8   8   RTS               ; The controller's RTL lands here for the short return to the loop.
```

### 80:F9D6

Weapon ID $1A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D6   8   8   JSL $01A8DE       ; Call the same bank $01 controller with M8/X8.
80:F9DA   8   8   RTS               ; The controller's RTL lands here for the short return to the loop.
```

### 01:A8DE

Dispatch by phase rather than ID.

```asm
; Source    M   X   Instruction       Interpretation
01:A8DE   8   8   LDX $01           ; Read +$01 as a byte offset.
01:A8E0   8   8   JMP ($A8E3,X)     ; No scale or validation. Four even nonzero offsets share a single destination.
```

### 01:A8ED

Initialize the weapon record and continue immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:A8ED   8   8   LDA #$02
01:A8EF   8   8   STA $01           ; Phase becomes 2 but X still holds entry phase 0.
01:A8F1   8   8   DEC A
01:A8F2   8   8   STA $0E           ; Set +$0E to 1.
01:A8F4   8   8   STZ $1A           ; Clear both bytes of +$1A. No velocity integration follows.
01:A8F6   8   8   STZ $1B
```

### 01:A8F8

Use the fixed source at $0CC8.

```asm
; Source    M   X   Instruction       Interpretation
01:A8F8   8   8   STX $30           ; Store the incoming phase byte at +$30. For a new slot it is zero.
01:A8FA   8   8   BIT $0CD7         ; BIT puts bit 6 of $0CD7 into V.
01:A8FD   8   8   BVC $01:A92D      ; A clear V releases the slot without reading the coordinates.
01:A8FF   8   8   LDA $0CD7
01:A902   8   8   BIT #$08
01:A904   8   8   BEQ $01:A90A      ; With bit 3 clear, preserve the current ID.
01:A906   8   8   LDA #$1A
01:A908   8   8   STA $0A           ; With bit 3 set, force $1A. There is no reverse store of $19 here.
01:A90A   8   8   STZ $30           ; Clear +$30 for any live update before copying the source attribute.
01:A90C   8   8   LDA $0CD9
01:A90F   8   8   STA $11
01:A911   8   8   REP #$21          ; Set A16 and clear carry, leaving X8.
01:A913  16   8   LDA $0CD7
01:A916  16   8   AND #$0030        ; Keep only bits 4 and 5 of $0CD7. The high byte fetched at $0CD8 does not contribute.
01:A919  16   8   LSR A
01:A91A  16   8   LSR A
01:A91B  16   8   ADC #$BA3D        ; After two right shifts the addend is 0, 4, 8 or 12 and carry is clear.
01:A91E  16   8   STA $20           ; Write the collision descriptor offset, $BA3D, $BA41, $BA45 or $BA49.
01:A920  16   8   LDA $0CCD
01:A923  16   8   STA $05           ; Copy integer X from $0CCD, leaving the fractional byte unchanged.
01:A925  16   8   LDA $0CD0
01:A928  16   8   STA $08           ; Copy integer Y from $0CD0 in the same way.
01:A92A  16   8   SEP #$20          ; Return with M8/X8.
01:A92C   8   8   RTL
```

### 01:A92D

Exit immediately when the source window closes.

```asm
; Source    M   X   Instruction       Interpretation
01:A92D   8   8   JML $00DB67       ; Tail-call the weapon clear service. Its RTL returns to either bridge.
```

### 00:DB67

Release the weapon without clearing its entire record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear words at +$00, +$02, +$0E and +$2C.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; The ID, position, collision pointer and +$30 survive. The activity word is already zero.
00:DB71  16   8   SEP #$20          ; Restore M8, preserving X8 from these two callers.
00:DB73   8   8   RTL
```

### 80:CEF1

Late weapon pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35         ; Read the ordering flag after the actor pass.
80:CEF4   8   8   BEQ $80:CF10      ; Zero skips the later weapon and secondary passes.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; A zero $1F25 selects ordinary processing.
80:CEFB   8   8   JSR $D0C2         ; Otherwise run the restricted pass.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Late ordinary weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Run the ordinary dispatcher with the weapon pool before the next secondary pool selection.
```

### 80:CF4F

Dispatch the fixed source before weapon processing.

```asm
; Source    M   X   Instruction       Interpretation
80:CF4F   8   8   LDA $0CC8
80:CF52   8   8   BEQ $80:CF5F      ; A zero byte at $0CC8 skips this source.
80:CF54   8   8   PEA $0CC8
80:CF57   8   8   PLD               ; Set D = $0CC8.
80:CF58   8   8   LDA $0A           ; Double the source's own +$0A independently of the weapon directory.
80:CF5A   8   8   ASL A
80:CF5B   8   8   TAX
80:CF5C   8   8   JSR ($CF72,X)     ; Entry zero reaches the controller with the four $19 allocation sites.
80:CF5F   8   8   RTS
```

### 80:CF60

Restricted source pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF60   8   8   LDA $0CC8
80:CF63   8   8   BEQ $80:CF5F      ; Return if $0CC8 is inactive.
80:CF65   8   8   PEA $0CC8
80:CF68   8   8   PLD
80:CF69   8   8   LDA $0E
80:CF6B   8   8   BPL $80:CF71      ; Only +$0E bit 7 permits the bounds check in this path.
80:CF6D   8   8   JSL $00D859       ; No call to the normal source controller here.
80:CF71   8   8   RTS
```

### 80:CF76

ID 0 fixed source bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:CF76   8   8   JSL $038000       ; Use D = $0CC8 to enter bank $03.
80:CF7A   8   8   RTS
```

### 80:CF7B

ID 1 fixed source bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:CF7B   8   8   JSL $02A000       ; The other source ID enters a different controller. The weapon allocator traced here belongs to ID 0.
80:CF7F   8   8   RTS
```

### 03:8000

Source controller snapshots input and position, runs an action and updates its attribute.

```asm
; Source    M   X   Instruction       Interpretation
03:8000   8   8   REP #$20
03:8002  16   8   LDA $0A0E
03:8005  16   8   STA $36           ; Copy the input words from $0A0E and $0A12 to +$36 and +$3A.
03:8007  16   8   LDA $0A12
03:800A  16   8   STA $3A
03:800C  16   8   LDA $05
03:800E  16   8   STA $22           ; Remember the source's own X and Y at +$22 and +$24.
03:8010  16   8   LDA $08
03:8012  16   8   STA $24
03:8014  16   8   SEP #$20
03:8016   8   8   LDX $01
03:8018   8   8   JSR ($8028,X)     ; Indirectly call a phase in bank $03.
03:801B   8   8   LDA #$80
03:801D   8   8   TRB $27
03:801F   8   8   LDA $11
03:8021   8   8   AND #$3F
03:8023   8   8   ORA $33
03:8025   8   8   STA $11           ; Merge (+$11 & $3F) with +$33. The weapon later samples this attribute at $0CD9.
03:8027   8   8   RTL
```

### 03:8A9C

Attempt a weapon allocation with A = $19.

```asm
; Source    M   X   Instruction       Interpretation
03:8A9C   8   8   STA $0000         ; Preserve the requested ID in scratch $0000.
03:8A9F   8   8   JSL $00DB02       ; Both allocator exits leave M8/X16 with Z reporting availability.
```

### 03:8AA3

Create a weapon slot or leave the pool untouched.

```asm
; Source    M   X   Instruction       Interpretation
03:8AA3   8  16   BNE $03:8AAE      ; Nonzero skips activation and the ID write.
03:8AA5   8  16   INC $0000,X       ; Increment a free record's +$00 from zero to one. The ordinary pass can dispatch it.
03:8AA8   8  16   LDA $0000
03:8AAB   8  16   STA $000A,X       ; Restore the requested ID. No owner pointer or position is stored here.
03:8AAE   8  16   SEP #$10          ; Restore X8 without changing A. Success returns $19 and failure returns 1.
03:8AB0   8   8   RTS
```

### 00:DB02

Find a free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Search from the first weapon at $10D8.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; The entire word +$00..01 must be zero.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Advance $40 bytes to an exclusive limit of $1318.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; No free slot returns A = 1 with X = $1318.
00:DB1B   8  16   RTL
```

### 00:DAFF

Signal availability.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow the accumulator while retaining a 16-bit slot address in X.
00:DB01   8  16   RTL
```

### 08:D79A

Receiver-side eligibility check.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Skip receivers with zero low-seven-bit HP.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Check receiver +$30 and +$0E before the scan.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0
08:D7AC   8  16   LDX #$10D8        ; Start at the same $10D8 pool with 16-bit indexes.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an inactive weapon.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; A nonzero weapon +$30 inhibits collision. Both live aliases clear it.
08:D7BB   8  16   JSL $08D865       ; Test the two descriptors and branch on carry.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; A hit enters the response lookup.
```

### 08:D7C4

Advance to the next weapon or return a miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance by $40. The next iteration narrows A at $08:D7AF.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Continue only while the next address is below $1318.
08:D7D0  16  16   SEP #$30          ; Early misses also join with A8. Normalize M/X and return zero.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:DA9B

Use the current weapon ID to index a receiver response.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Save the weapon slot address at $1F30.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Keep only the byte at weapon +$0A.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; Both $19 and $1A bypass the ID 7 special case.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read the receiver's row offset from $06:F3A4 + 2 * receiver +$28.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the live ID to the row offset.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Publish the current weapon ID at $1F2F.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Fetch the response byte. Promotion to $1A selects the next column without changing controllers.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative bytes enter the direct response. Negative entries use the separate handler dispatch at $08:DADF.
```

### 80:8036

Data bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:8036  16  16   SEP #$30
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB               ; Use DBR $06 for absolute descriptor and response data, distinct from program-bank dispatch words.
```

### 80:CE92

Choose the source pass before the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CE92   8   8   LDX $1F27
80:CE95   8   8   BEQ $80:CE9C      ; Zero at $1F27 selects the normal fixed-slot update.
80:CE97   8   8   JSR $CF60         ; Otherwise use the restricted source pass.
80:CE9A   8   8   BRA $80:CE9F
```

### 80:CE9C

Select whether to update weapons before the actors.

```asm
; Source    M   X   Instruction       Interpretation
80:CE9C   8   8   JSR $CF4F         ; Run the source controller, including potential weapon construction.
80:CE9F   8   8   LDX $1F24
80:CEA2   8   8   BNE $80:CEA8      ; A separate player update is gated by $1F24.
80:CEA4   8   8   JSL $089428
80:CEA8   8   8   STZ $0A04
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; Nonzero $1F35 skips these early passes. The flag is re-read at $80:CEF1.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero $1F25 selects the ordinary pass.
80:CEB5   8   8   JSR $D0C2         ; Otherwise use the restricted pass.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Run the early ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Weapons allocated by the source can run in this pass.
```

### 03:8070

Source phase 2 tests the active area.

```asm
; Source    M   X   Instruction       Interpretation
03:8070   8   8   JSR $8AB1         ; Evaluate the source position relative to the camera.
03:8073   8   8   BCC $03:807A      ; Carry clear permits the action pass.
03:8075   8   8   JSL $00DB5C       ; Otherwise clear this slot.
03:8079   8   8   RTS
```

### 03:860D

Nested action dispatcher for the fourth construction site.

```asm
; Source    M   X   Instruction       Interpretation
03:860D   8   8   LDX $03
03:860F   8   8   JMP ($8612,X)     ; Use +$03 as a byte offset in the bank $03 word table.
```

### 03:825F

Source action selecting animation 2.

```asm
; Source    M   X   Instruction       Interpretation
03:825F   8   8   LDX $03           ; Only a zero +$03 tries to allocate. Increment before the attempt.
03:8261   8   8   BNE $03:8277
03:8263   8   8   INC $03
03:8265   8   8   LDA #$19
03:8267   8   8   JSR $8A9C         ; Pass ID $19 to the shared constructor.
03:826A   8   8   INC A
03:826B   8   8   STA $1F1E         ; Store the returned A plus 1 at $1F1E.
03:826E   8   8   LDA #$02
03:8270   8   8   JSR $882D
03:8273   8   8   JSL $08C690       ; Select animation 2 even after allocation failure.
```

### 03:8360

Source action selecting animation 5.

```asm
; Source    M   X   Instruction       Interpretation
03:8360   8   8   LDX $03           ; Only a zero +$03 tries to allocate. Increment before the attempt.
03:8362   8   8   BNE $03:8378
03:8364   8   8   INC $03
03:8366   8   8   LDA #$19
03:8368   8   8   JSR $8A9C         ; Pass ID $19 to the shared constructor.
03:836B   8   8   INC A
03:836C   8   8   STA $1F1E         ; Store the returned A plus 1 at $1F1E.
03:836F   8   8   LDA #$05
03:8371   8   8   JSR $882D
03:8374   8   8   JSL $08C690       ; Select animation 5 even after allocation failure.
```

### 03:847E

Source action selecting animation 8.

```asm
; Source    M   X   Instruction       Interpretation
03:847E   8   8   LDX $03           ; Only a zero +$03 tries to allocate. Increment before the attempt.
03:8480   8   8   BNE $03:8496
03:8482   8   8   INC $03
03:8484   8   8   LDA #$19
03:8486   8   8   JSR $8A9C         ; Pass ID $19 to the shared constructor.
03:8489   8   8   INC A
03:848A   8   8   STA $1F1E         ; Store the returned A plus 1 at $1F1E.
03:848D   8   8   LDA #$08
03:848F   8   8   JSR $882D
03:8492   8   8   JSL $08C690       ; Select animation 8 even after allocation failure.
```

### 03:861E

Source action selecting animation $0B.

```asm
; Source    M   X   Instruction       Interpretation
03:861E   8   8   LDA #$02          ; Enter nested offset 2 before requesting the slot.
03:8620   8   8   STA $03
03:8622   8   8   LDA #$19
03:8624   8   8   JSR $8A9C         ; Pass ID $19 to the shared constructor.
03:8627   8   8   INC A
03:8628   8   8   STA $1F1E         ; Store the returned A plus 1 at $1F1E.
03:862B   8   8   LDA #$0B
03:862D   8   8   JSR $882D
03:8630   8   8   JSL $08C690       ; Select animation $0B even after allocation failure.
```

### 03:882D

Preserve the animation selector in A.

```asm
; Source    M   X   Instruction       Interpretation
03:882D   8   8   LDX $3E
03:882F   8   8   BNE $03:8837      ; Suppress the player-side stores for nonzero source +$3E.
03:8831   8   8   STA $0A53         ; Otherwise publish A at $0A53 and clear $09DB. Neither path changes A.
03:8834   8   8   STZ $09DB
03:8837   8   8   RTS
```

### 03:8838

Switch the source action.

```asm
; Source    M   X   Instruction       Interpretation
03:8838   8   8   STA $02           ; Store the next action and reset +$03 for its entry logic.
03:883A   8   8   STZ $03
03:883C   8   8   RTS
```

### 08:C6C3

Source of the control bits read by both weapon aliases.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C3  16  16   SEP #$30          ; The animation selection path arrives M16/X16. Normalize the reader to byte widths.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Write the per-step status byte to source +$0F, which is $0CD7 when D = $0CC8.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore the caller's status before RTL.
```

### 08:D875

Interpret the dynamic pointer and source-facing attribute.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Read the weapon integer coordinates, then the receiver's.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X       ; Copy the weapon attribute to scratch $0008.
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Use Y for the weapon's descriptor and X for the receiver's.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Set D to zero for the overlap arithmetic.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Combine the horizontal radii at descriptor offset 2. Vertical offsets are sign-extended separately at $08:D913.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Combine the vertical extents at offset 3.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Word load, then isolate and sign-extend the horizontal center byte.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07           ; In A16, BIT $07 tests bit 6 of the high byte at $0008 through V.
08:D8CD  16  16   BVC $08:D8D3      ; Negate the weapon center X offset when its copied attribute has bit 6 set.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
```

### 03:80DA

Source action table in phase 2.

```asm
; Source    M   X   Instruction       Interpretation
03:80DA   8   8   LDA $3E
03:80DC   8   8   BNE $03:8106      ; Nonzero +$3E skips action dispatch.
03:80DE   8   8   LDX $02
03:80E0   8   8   JSR ($810C,X)     ; Index by the even byte at +$02. The four actions leading to the constructor use $06, $0C, $12 and $1A.
```

### 03:8734

Source phase 4 retires.

```asm
; Source    M   X   Instruction       Interpretation
03:8734   8   8   JSL $00DB5C       ; Clear this source record and return to its dispatcher.
03:8738   8   8   RTS
```

### 03:97DA

One type 3 route to the fixed armor record.

```asm
; Source    M   X   Instruction       Interpretation
03:97DA   8   8   LDA $0B
03:97DC   8   8   BMI $03:981F      ; A negative parameter bypasses this setup. Stage 8 #25 (800,1888), #31 (1104,1920) and #43 (1296,1920) use $80.
03:97DE   8   8   LDA $0CC8
03:97E1   8   8   BNE $03:981F      ; Skip creation if the fixed source is already occupied.
03:97E3   8   8   INC $0CC8         ; Activate $0CC8 and select source ID 0.
03:97E6   8   8   STZ $0CD2
03:97E9   8   8   STZ $0CFB
03:97EC   8   8   REP #$31
03:97EE  16  16   LDA #$0020
03:97F1  16  16   LDX $09DD
03:97F4  16  16   CPX $05
03:97F6  16  16   BCC $03:9801      ; Player X below actor X takes the +32 branch with carry clear.
03:97F8  16  16   LDA #$0040
03:97FB  16  16   TSB $0CFB         ; Otherwise mark facing bit 6. TSB preserves carry from CPX.
03:97FE  16  16   LDA #$FFE0
03:9801  16  16   ADC $05           ; There is no CLC on the second path. For X at or above the actor, ADC uses -32 plus carry, giving -31.
03:9803  16  16   STA $0CCD
03:9806  16  16   LDA $08
03:9808  16  16   CLC
03:9809  16  16   ADC #$FFF0
03:980C  16  16   STA $0CD0         ; Set source Y to actor Y minus 16.
03:980F  16  16   STZ $0CC9         ; Clear +$01..04 of the source with two word stores.
03:9812  16  16   STZ $0CCB
03:9815  16  16   SEP #$30
03:9817   8   8   LDA $0B
03:9819   8   8   BEQ $03:9838      ; Parameter 0 continues to the pilot. Parameter 1 takes the actor release branch.
03:981B   8   8   JML $00DB4B
```

### 08:DAE7

Direct response path and the next weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004
08:DAEC   8  16   LDA $1F2F         ; Both $19 and $1A share an extra service request.
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the indexed response from the receiver's low-seven-bit HP.
08:DB05   8  16   BMI $08:DB28      ; A negative or zero result takes the depleted path.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; With HP remaining, set weapon phase 8, then clear +$02 and +$03.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; Increment weapon +$30 for either ID. The next live update at $01:A8F8 clears it again.
08:DB26   8  16   BRA $08:DB34
```

### 03:802E

Initialize the source in phase 0.

```asm
; Source    M   X   Instruction       Interpretation
03:802E   8   8   LDA #$02
03:8030   8   8   STA $01           ; Select phase 2.
03:8032   8   8   LDA #$1E
03:8034   8   8   STA $16           ; Set animation set $1E.
03:8036   8   8   STA $30
03:8038   8   8   LDA $7F8225
03:803C   8   8   STA $18
03:803E   8   8   LDA #$20
03:8040   8   8   STA $27
03:8042   8   8   LDA #$04
03:8044   8   8   STA $12
03:8046   8   8   STZ $2F
03:8048   8   8   STZ $10
03:804A   8   8   STZ $49
03:804C   8   8   STZ $48
03:804E   8   8   STZ $0B
03:8050   8   8   STZ $0C
03:8052   8   8   STZ $0D
03:8054   8   8   STZ $2C
03:8056   8   8   STZ $47
03:8058   8   8   STZ $32
03:805A   8   8   STZ $26
03:805C   8   8   STZ $3E           ; Clear the action inhibit.
03:805E   8   8   STZ $0F           ; Clear +$0F, the byte that later gates the weapon.
03:8060   8   8   STZ $1F
03:8062   8   8   LDA #$40
03:8064   8   8   STA $1E
03:8066   8   8   REP #$20
03:8068  16   8   LDA #$B2BA
03:806B  16   8   STA $20           ; This is the source body's own collision reference.
03:806D  16   8   SEP #$20
03:806F   8   8   RTS
```

### 80:D221

Separate type 3 directory for the possible producer.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The actor ID $2F leads to the Rideroid G and armor placement handler.
```

### 80:FD45

Type 3 ID $2F bridge call.

```asm
; Source    M   X   Instruction       Interpretation
80:FD45   8   8   JSL $039790       ; Enter the actor in bank $03 with the actor record as D.
```

### 80:FD49

Type 3 bridge return.

```asm
; Source    M   X   Instruction       Interpretation
80:FD49   8  16   RTS               ; The armor-only release via $00:DB4B returns M8/X16. A normal actor return can have X8.
```

### 03:9790

Select the type 3 actor phase.

```asm
; Source    M   X   Instruction       Interpretation
03:9790   8   8   LDX $01
03:9792   8   8   JMP ($9795,X)     ; Entry through +$01 = 0 selects initialization.
```

### 03:979B

Admit an armor-capable producer.

```asm
; Source    M   X   Instruction       Interpretation
03:979B   8   8   LDA $0B
03:979D   8   8   CMP #$01
03:979F   8   8   BEQ $03:97AC      ; Parameter 1 bypasses the extra scan. These markers occur at stage 6 #11 (1088,872) and stage 8 #24 (800,1696).
03:97A1   8   8   JSL $08DE15
03:97A5   8   8   TYA
03:97A6   8   8   BEQ $03:97AC      ; Zero from the scan allows initialization. Stage 8 #13 (592,1871) has parameter 0.
03:97A8   8   8   JML $00DB4B       ; Otherwise tail-call actor release.
```

### 03:97AC

Initialize the type 3 actor before testing the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:97AC   8   8   JSL $00DA22       ; Common actor setup.
03:97B0   8   8   LDA #$04
03:97B2   8   8   STA $12
03:97B4   8   8   STZ $33
03:97B6   8   8   STZ $2F
03:97B8   8   8   LDA #$02
03:97BA   8   8   STA $26
03:97BC   8   8   LDA #$03
03:97BE   8   8   STA $27
03:97C0   8   8   STA $3B
03:97C2   8   8   STZ $35
03:97C4   8   8   STZ $10
03:97C6   8   8   STZ $32
03:97C8   8   8   REP #$20
03:97CA  16   8   LDA #$CD94
03:97CD  16   8   STA $20           ; Use a separate actor collision reference.
03:97CF  16   8   STZ $36
03:97D1  16   8   STZ $38
03:97D3  16   8   LDA #$0040
03:97D6  16   8   STA $1E
03:97D8  16   8   SEP #$20          ; Return to byte operations for the fixed slot check.
```

### 08:DB28

Direct response with depleted HP.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear receiver HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon phase 6, another entry to $01:A8F8.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Both direct paths set the receiver HP status bit.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/x2-strike-chain/README.md`
- `docs/parity/x2-bubble-splash/README.md`
- `EnemyExtractor/Data/catalog.json`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`

## Open questions

- The type 3 ancestry identifies a possible producer. The two weapon IDs have no direct event family. A placement cannot prove boarding, attack selection or the duration of a particular active window.
- This static review does not establish actual pool contention, contact order, damage to any live target, other possible producers or parity of a host vehicle controller.
- Negative response codes and the remainder of the armor's input, physics and exit logic are outside this weapon review.
