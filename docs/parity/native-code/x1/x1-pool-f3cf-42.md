# X1 — Short object $42 waits for every active actor $66 to clear

X1 USA 1.0. No type 1 $42 placements occur. Stage 09 index 45 places type 3 $66 with parameter 6 at (2432,1424). Row 48 places $67 at (2864,1422) with parameter 0 and can generate $66/08. A $66 actor in action $0E can create $42. The placed $66/06 normally takes a separate action and encounter state 2 overrides either subtype at initialization. The child sets fixed coordinates, advances a sequence until bit 7 is seen and subsequently borrows selector $66 for a main-actor scan. Any matching nonzero leading word keeps the child alive. The child stores no specific creator address. In XSharp or HunterBaseStudio a parent-only lifetime rule would miss additional matching actors.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 $42 | +$00 | 1 | Live flags. Zero skips both passes. A negative byte also qualifies for the restricted update. | `80:D363`, `80:D388`, `88:D82D`, `82:82D8`, `82:839A` |
| Type 1 $42 | +$0A | 1 | Local selector $42 times two indexes the word dispatch. Keep this table separate from the type 3 actor directory. Temporarily changed to $66 for the actor lookup and restored before the branch. | `80:D36B`, `80:D392`, `88:D832`, `88:D891`, `84:A1E2`, `88:D899` |
| Type 1 $42 | +$0E | 1 | Bit 7 is cleared before an ordinary update. A positive live flag in the restricted pass can request the camera check through this bit. | `80:D369`, `80:D390`, `80:D39B`, `82:80D6`, `82:80DD` |
| WRAM mirror | $1F17 | 1 | Selects restricted scanning when nonzero on this path. | `80:D293` |
| Type 1 $42 | +$01 | 1 | Even lifecycle offsets 0 for initialization, 2 for the status test, 4 for the lifetime check. | `88:D852`, `88:D85F`, `88:D885`, `82:839A` |
| Type 1 $42 | +$05 | 2 | Integer X fixed at 3044 by initialization. | `88:D870`, `82:80B7` |
| Type 1 $42 | +$08 | 2 | Integer Y fixed at 1447 by initialization. | `88:D875`, `82:80C6` |
| Type 1 $42 | +$0F | 1 | Current sequence status. A negative value selects lifecycle 4 before the next tick. | `84:8F44`, `88:D87F`, `82:839E` |
| Type 1 $42 | +$11 | 1 | Initial attributes cleared to zero. | `88:D865` |
| Type 1 $42 | +$12 | 1 | Zero selects camera list at $0960, with its count at $00E8. | `88:D863`, `82:80E1`, `82:8117` |
| Type 1 $42 | +$13 | 1 | Sequence tick counter decremented even on the first visit. | `84:8F3E`, `84:8EEE`, `88:D887` |
| Type 1 $42 | +$14 | 2 | In-bank sequence cursor. May follow a relative jump when the current status is negative and its counter expires. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8`, `84:8F03` |
| Type 1 $42 | +$16 | 1 | Directory index $AA. The three-byte entry is at $AF:A1FE. | `88:D869`, `84:8F0E` |
| Type 1 $42 | +$17 | 1 | Third sequence control byte with bit 7 forced on. | `84:8F49`, `84:8F4D` |
| Type 1 $42 | +$18 | 1 | Cleared on initialization. Further use outside this routine is unresolved. | `88:D861` |
| Main actor record | +$00 | 2 | The lifetime helper treats the first two bytes as one nonzero test. This includes the lifecycle byte. | `84:A1D8`, `84:A1DB` |
| Main actor record | +$0A | 1 | Compared to the temporarily changed selector of the short object. | `84:A1DF`, `84:A1E2`, `83:EF2A` |
| WRAM scratch | $0000 | 30 | Up to 15 matching slot addresses at two-byte stride. Y is the used length in bytes, not an object pointer. | `84:A1E9`, `84:A1F5`, `84:A1F6`, `88:D89B` |
| WRAM scratch | $002C | 2 | Current direct page used to suppress a self match. | `84:A1ED`, `84:A1F0` |
| Type 3 $66 | +$01 | 1 | Even lifecycle offsets 0, 2 and 4. The last one releases the actor. | `88:D1B1`, `88:D364`, `88:D7E8` |
| Type 3 $66 | +$02 | 1 | Initial action from subtype, replaced with $0E when encounter state equals 2 or at the end of action $0C. | `88:D206`, `88:D211`, `88:D214`, `88:D65C` |
| Type 3 $66 | +$03 | 1 | Nested phase offset. Phase $0A installs $0C before attempting the short allocation. | `88:D65E`, `88:D672`, `88:D760`, `88:D792` |
| Type 3 $66 | +$0B | 1 | Subtype byte copied as an even action offset. | `88:D204`, `83:EF2F` |
| Type 3 $66 | +$0F | 1 | Sequence status. A negative value in action $0E phase $0A causes the single child attempt. | `88:D78C` |
| Type 3 $66 | +$34 | 1 | Countdown of 60 subsequent parent phase visits, independent of whether the child exists. | `88:D79E`, `88:D7B5` |
| Type 3 $66 | +$3B | 1 | Bit $20 suppresses a common call after action dispatch. | `88:D219`, `88:D68D` |
| Type 3 $66 | +$3C | 1 | Previous $1F3D value used by phase 8 to choose the next sequence. | `88:D727`, `88:D76C`, `88:D770`, `88:D789` |
| WRAM mirror | $1F2C | 1 | Window flag. Set bit 7 on successful short $2A allocation. The nonnegative-status wait suspends its tick while this bit is set. | `83:F75D`, `88:D7A3` |
| WRAM mirror | $1F3C | 1 | Phase 8 advances to $0A only when this byte equals 2. | `88:D755`, `88:D75A` |
| WRAM mirror | $1F7D | 1 | Encounter state 2 can force action $0E. The final countdown writes state 3. | `88:D208`, `88:D7FA`, `83:E7EC` |
| WRAM mirror | $1F99 | 1 | Bit 1 selects the window variant and the effect of timer expiration. It is set on the first-time path. | `88:D73F`, `88:D7B9`, `88:D7CE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F453` | `95 F5` | `80` | `80:F595` | `80:D36F` | Normal pass. Read the little-endian bridge word for type 1 $42. |
| `80:F453` | `95 F5` | `80` | `80:F595` | `80:D396` | Restricted pass. Read the same bridge word for this selector. |
| `80:F596` | `52 D8 88` | encoded | `88:D852` | `80:F595` | Long call to the object routine. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted scan of the short slots. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal scan of the short slots. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Recheck the camera without running the handler. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | List zero dispatch word. |
| `88:D857` | `5D D8` | `88` | `88:D85D` | `88:D854` | Initialization at offset 0. |
| `88:D859` | `7F D8` | `88` | `88:D87F` | `88:D854` | Status check at offset 2. |
| `88:D85B` | `8F D8` | `88` | `88:D88F` | `88:D854` | Wait at offset 4. |
| `88:D87C` | `07 8F 84` | encoded | `84:8F07` | `88:D87B` | Set up sequence. |
| `88:D888` | `EA 8E 84` | encoded | `84:8EEA` | `88:D887` | Advance sequence. |
| `88:D88C` | `B4 80 82` | encoded | `82:80B4` | `88:D88B` | Camera and list handling. |
| `88:D894` | `D0 A1 84` | encoded | `84:A1D0` | `88:D893` | Check lifetime under a borrowed selector. |
| `88:D89F` | `98 83 82` | encoded | `82:8398` | `88:D89E` | Release when Y returns zero. |
| `88:D828` | `D3 82 82` | encoded | `82:82D3` | `88:D827` | Separate short-object allocator. |
| `AF:A1FE` | `56 E8 AF` | encoded | `AF:E856` | `84:8F1C` | Directory index $AA times three. The loader reads the word, then the separate bank byte at $84:8F24. |
| `80:F9BF` | `C5 FB` | `80` | `80:FBC5` | `80:D55A` | Actor $66 bridge word. |
| `80:FBC6` | `B1 D1 88` | encoded | `88:D1B1` | `80:FBC5` | Actor $66 entry. |
| `88:D1C3` | `C9 D1` | `88` | `88:D1C9` | `88:D1B3` | Parent initialization. |
| `88:D1C5` | `14 D2` | `88` | `88:D214` | `88:D1B3` | Parent update. |
| `88:D1C7` | `03 D8` | `88` | `88:D803` | `88:D1B3` | Parent release. |
| `88:D234` | `31 D5` | `88` | `88:D531` | `88:D216` | Preceding action $0C. |
| `88:D236` | `72 D6` | `88` | `88:D672` | `88:D216` | Final action $0E. |
| `88:D74B` | `4A F7 83` | encoded | `83:F74A` | `88:D74A` | Window request. |
| `88:D751` | `38 D8 88` | encoded | `88:D838` | `88:D750` | Request the separate main actor, using all three operand bytes. |
| `88:D83C` | `21 83 82` | encoded | `82:8321` | `88:D83B` | Main actor allocator. |
| `88:D7A1` | `27 D8` | `88` | `88:D827` | `88:D7A0` | Tail call the short creator. |
| `88:D804` | `98 83 82` | encoded | `82:8398` | `88:D803` | Clear parent words. |
| `88:D677` | `85 D6` | `88` | `88:D685` | `88:D674` | Final-action phase at byte offset 0. |
| `88:D679` | `A4 D6` | `88` | `88:D6A4` | `88:D674` | Final-action phase at byte offset 2. |
| `88:D67B` | `01 D7` | `88` | `88:D701` | `88:D674` | Final-action phase at byte offset 4. |
| `88:D67D` | `14 D7` | `88` | `88:D714` | `88:D674` | Final-action phase at byte offset 6. |
| `88:D67F` | `55 D7` | `88` | `88:D755` | `88:D674` | Final-action phase at byte offset 8. |
| `88:D681` | `8C D7` | `88` | `88:D78C` | `88:D674` | Final-action phase at byte offset 10. |
| `88:D683` | `B5 D7` | `88` | `88:D7B5` | `88:D674` | Final-action phase at byte offset 12. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal main actor pass. |
| `88:D1CA` | `7D 82 82` | encoded | `82:827D` | `88:D1C9` | Common actor setup. |
| `88:D22E` | `52 D3` | `88` | `88:D352` | `88:D216` | Placed subtype $06 action. |
| `88:D357` | `5D D3` | `88` | `88:D35D` | `88:D354` | Placed action phase zero. |
| `88:D53E` | `43 D6` | `88` | `88:D643` | `88:D533` | Action $0C phase 8. |
| `88:D540` | `5A D6` | `88` | `88:D65A` | `88:D533` | Action $0C phase $0A. |
| `83:F74B` | `D3 82 82` | encoded | `82:82D3` | `83:F74A` | Window uses the short pool. |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Actor $67 bridge word. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Actor $67 entry. |
| `83:E805` | `1F EF` | `83` | `83:EF1F` | `83:E804` | Re-entry producer. |
| `83:E856` | `1F EF` | `83` | `83:EF1F` | `83:E855` | Ordinary producer. |
| `83:EF20` | `21 83 82` | encoded | `82:8321` | `83:EF1F` | Request a main actor. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Independent $69 attempt. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Actor $67 initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Scan the normal short-object pool in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Set the direct page to this slot. SEP #$30 makes both accumulator and index registers eight bits.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Zero skips dispatch. A newly populated later slot can be seen during this pass.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 in +$0E before the update.
80:D36B   8   8   LDA $0A           ; Read the local selector and double it in eight bits.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR through words in program bank $80. Selector $42 uses $80:F453.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by $20 in [$1928,$1D08), 31 records.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Scan the same pool in the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Set D to the record and restore both short widths.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip free slots.
80:D38C   8   8   BPL $80:D39B      ; Positive live flags bypass object code. Only bit 7 set in +$00 admits this dispatch.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Same program-bank table as the normal pass.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the common stride after a dispatched return.
```

### 80:D39B

Check the non-dispatched record and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E           ; Test +$0E on the positive-flag path.
80:D39D   8   8   BPL $80:D3A3
80:D39F   8   8   JSL $8280B4       ; If bit 7 is set run the common camera helper without executing the object handler.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F595

Bridge the bank $80 subroutine to the long entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F595   8   8   JSL $88D852       ; The three operand bytes supply the entire target. RTL returns here for RTS to either scanner.
80:F599   8   8   RTS
```

### 80:D293

Choose the pass from the short-object control byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero takes the normal call. Otherwise the restricted pass handles the same records.
80:D298   8   8   JSR $D380
80:D29B   8   8   BRA $80:D2A0      ; Skip the normal call after the restricted pass.
```

### 80:D29D

Run the normal scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The shared event update selected the unrestricted scanner.
```

### 84:8F07

Resolve a sequence through a long directory and relative words.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the caller selection in absolute scratch. The subsequent mask keeps the low byte.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C         ; Use the low byte of +$16 to form index i. ASL and ADC compute 3*i.
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Load the pointer word from $AF:A000 + 3*i.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The third byte supplies the temporary data bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Index $AA resolves through $AF:A1FE to $AF:E856. Sequence zero adds the first relative word 2, producing cursor $E858.
84:8F36  16  16   ADC $14           ; Add the directory base. The masked ASL left carry clear.
84:8F38  16  16   STA $14           ; Save the cursor. The advance path arrives here with X8, selection with X16. STA is independent of index size and the next SEP normalizes both.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Install the remaining ticks.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install status including the end bit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store the third byte then set its high bit.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller data bank and status.
84:8F50   8   8   PLP
```

### 84:8F51

Return after restoring the caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; RTL serves both the initial selection and the advance paths.
```

### 84:8EEA

Advance one tick when the caller allows it.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero count restores DBR and P without replacing the record.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for this path.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonnegative status chooses the next record directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The alternate path adds an indirect displacement before joining $84:8F38.
84:8F05  16   8   BRA $84:8F38
```

### 82:8398

Release only selected words of the short slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear +$00 and +$01 together.
82:839C  16   8   STZ $02           ; Clear +$02 and +$03.
82:839E  16   8   STZ $0E           ; Clear +$0E and +$0F. The rest of the record can survive reuse.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:80B4

Check the stored position against the current camera.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject an unsigned (X - cameraX + 32) of 320 or more.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept when unsigned (Y - cameraY + 16) is below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside the rectangle clear only +$0E. This does not release the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the slot eligible and select a list.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use +$12 as a byte offset. Negative values are forced to $0A.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The destination words are in program bank $82.
```

### 82:810B

Inspect list zero when the stored offset is zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject a count of 32 or more. The eligibility byte was already set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store the direct-page slot address at $0960 plus twice the previous count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Advance the byte count.
82:811F   8   8   RTL
```

### 88:D852

Select the short object lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:D852   8   8   LDX $01           ; X8 directly loads the even lifecycle byte.
88:D854   8   8   JMP ($D857,X)     ; Index the word table at $88:D857 in program bank $88. No additional shift.
```

### 88:D85D

Install fixed coordinates and select sequence zero.

```asm
; Source    M   X   Instruction       Interpretation
88:D85D   8   8   LDA #$02
88:D85F   8   8   STA $01           ; Set lifecycle offset 2.
88:D861   8   8   STZ $18           ; Clear +$18, the list index and the attributes.
88:D863   8   8   STZ $12
88:D865   8   8   STZ $11
88:D867   8   8   LDA #$AA
88:D869   8   8   STA $16           ; Store directory selector $AA.
88:D86B   8   8   REP #$20
88:D86D  16   8   LDA #$0BE4
88:D870  16   8   STA $05           ; Write integer X=$0BE4 (3044) with M16.
88:D872  16   8   LDA #$05A7
88:D875  16   8   STA $08           ; Write integer Y=$05A7 (1447). Neither position is copied from the creator.
88:D877  16   8   SEP #$20
88:D879   8   8   LDA #$00
88:D87B   8   8   JSL $848F07       ; Set up sequence 0 with M8. Fall directly into the status test on this same visit.
```

### 88:D87F

Check the current status before advancing.

```asm
; Source    M   X   Instruction       Interpretation
88:D87F   8   8   LDA $0F
88:D881   8   8   BPL $88:D887      ; A nonnegative value keeps the lifecycle unchanged.
88:D883   8   8   LDA #$04
88:D885   8   8   STA $01           ; A negative value schedules offset 4 without skipping the current tick.
88:D887   8   8   JSL $848EEA       ; Both initial paths advance the sequence. The waiting state also rejoins here when its test passes.
88:D88B   8   8   JML $8280B4       ; Always check camera eligibility after the advance.
```

### 88:D88F

Temporarily replace the selector to perform the lifetime check.

```asm
; Source    M   X   Instruction       Interpretation
88:D88F   8   8   LDA #$66
88:D891   8   8   STA $0A           ; Change this slot selector to $66 during the helper.
88:D893   8   8   JSL $84A1D0
88:D897   8   8   LDA #$42          ; Reload the original $42 unconditionally.
88:D899   8   8   STA $0A
88:D89B   8   8   TYA               ; TYA sets Z from the returned low byte after the selector has been restored.
88:D89C   8   8   BNE $88:D887      ; A nonzero result rejoins the advance and camera path, keeping offset 4.
88:D89E   8   8   JML $828398       ; Zero tail-calls common release without advancing.
```

### 84:A1D0

Collect matching actor addresses and return the used byte count.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y is a 16-bit destination offset, initially zero.
84:A1D5  16  16   LDX #$0E68        ; Start at the first main actor.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip only when the leading word, including lifecycle, is zero.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare an eight-bit actor selector with the caller direct-page +$0A, now $66.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; REP changed width and preserved Z from CMP. Mismatch skips the append.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Store the matching 16-bit slot address at absolute $0000 + Y.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Store the caller page at $002C for a self test.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; A self match would not advance Y. This child occupies a disjoint range so all matches count.
84:A1F5  16  16   INY               ; Two increments make Y twice the number of matches.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance by $40.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop at $1228 after 15 possible records.
84:A202  16  16   SEP #$30          ; M8 and X8 restored. Y fits in 0..30 and the caller uses only zero versus nonzero.
84:A204   8   8   RTL
```

### 88:D827

Attempt a short allocation once by tail transfer from the parent.

```asm
; Source    M   X   Instruction       Interpretation
88:D827   8   8   JSL $8282D3       ; Returns X16, Z set on success. No parent address or coordinates are passed to the new record.
```

### 88:D82B

Claim the child and install its selector.

```asm
; Source    M   X   Instruction       Interpretation
88:D82B   8  16   BNE $88:D835      ; Failure skips both writes. The parent has already advanced its action and started its timer.
88:D82D   8  16   INC $0000,X       ; Increment the leading byte of a slot whose first word was zero.
88:D830   8  16   LDA #$42
88:D832   8  16   STA $000A,X       ; Write $42 to +$0A. Subtype and other stale fields remain untouched.
88:D835   8  16   SEP #$10          ; Restore X8 on either outcome and return to the parent dispatcher.
88:D837   8   8   RTS
```

### 82:82D3

Find the first free $20-byte short record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928 with 16-bit registers.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero first word admits the record.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance 32 bytes in the same order as the scanner.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Use $1D08 as an exclusive bound. Exhaustion returns A=1 with X16.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Return a successful claim candidate.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z. X16 still points at the first free record.
82:833D   8  16   RTL
```

### 80:D546

Find the creator through the main actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Use +$0A after saving both integer coordinates.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; $66*2 indexes $80:F8F3 at $80:F9BF. This table differs from the short dispatch.
```

### 80:FBC5

Type 3 $66 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC5   8   8   JSL $88D1B1       ; Call the bank $88 parent with short registers.
80:FBC9   8   8   RTS
```

### 88:D1B1

Run one parent lifecycle state and then the common tail.

```asm
; Source    M   X   Instruction       Interpretation
88:D1B1   8   8   LDX $01
88:D1B3   8   8   JSR ($D1C3,X)     ; Program-bank word dispatch indexed directly by +$01.
88:D1B6   8   8   JSL $848FCA       ; Every returning lifecycle action reaches the common helper.
88:D1BA   8   8   LDA $11
88:D1BC   8   8   AND #$3F
88:D1BE   8   8   ORA $33
88:D1C0   8   8   STA $11           ; Merge +$33 with the low six attribute bits.
88:D1C2   8   8   RTL
```

### 88:D214

Select the parent action.

```asm
; Source    M   X   Instruction       Interpretation
88:D214   8   8   LDX $02
88:D216   8   8   JSR ($D228,X)     ; Even +$02 indexes eight action words.
88:D219   8   8   LDA $3B
88:D21B   8   8   BIT #$20
88:D21D   8   8   BNE $88:D223      ; Bit $20 set in +$3B skips the intervening helper.
88:D21F   8   8   JSL $8491BE
88:D223   8   8   JSL $8280B4       ; Run the camera test after the action.
88:D227   8   8   RTS
```

### 88:D65A

Enter the final parent action from the preceding action.

```asm
; Source    M   X   Instruction       Interpretation
88:D65A   8   8   LDA #$0E
88:D65C   8   8   STA $02           ; Install +$02=$0E.
88:D65E   8   8   STZ $03           ; Clear the nested phase byte.
88:D660   8   8   RTS
```

### 88:D672

Select one of the seven final-action phases.

```asm
; Source    M   X   Instruction       Interpretation
88:D672   8   8   LDX $03
88:D674   8   8   JMP ($D677,X)     ; Use +$03 directly as a byte offset in $88:D677.
```

### 88:D685

Phase 0 sets up the location shared with the later short object.

```asm
; Source    M   X   Instruction       Interpretation
88:D685   8   8   LDA #$02
88:D687   8   8   STA $03           ; Select phase 2.
88:D689   8   8   STZ $33
88:D68B   8   8   LDA #$20
88:D68D   8   8   TSB $3B           ; Set bit $20 in +$3B.
88:D68F   8   8   REP #$20
88:D691  16   8   LDA #$0BE4
88:D694  16   8   STA $05           ; Install the fixed X used again by the child.
88:D696  16   8   LDA #$05A7
88:D699  16   8   STA $08           ; Install the corresponding Y.
88:D69B  16   8   SEP #$20
88:D69D   8   8   LDA #$0A
88:D69F   8   8   JSL $848F07       ; Select sequence $0A.
88:D6A3   8   8   RTS
```

### 88:D6A4

Phase 2 waits for player X to reach 3000.

```asm
; Source    M   X   Instruction       Interpretation
88:D6A4   8   8   REP #$20
88:D6A6  16   8   LDA $0BAD
88:D6A9  16   8   CMP #$0BB8
88:D6AC  16   8   SEP #$20
88:D6AE   8   8   BCC $88:D6FC      ; Unsigned X below $0BB8 goes to the sequence tick.
88:D6B0   8   8   LDA #$26
88:D6B2   8   8   JSL $8087A2
88:D6B6   8   8   JSL $849FE6
88:D6BA   8   8   LDA #$04
88:D6BC   8   8   STA $03           ; Select phase 4 and write the same value to three control bytes.
88:D6BE   8   8   STA $1F31
88:D6C1   8   8   STA $1F3B
88:D6C4   8   8   STA $1F49
88:D6C7   8   8   STZ $0BDB
88:D6CA   8   8   LDA #$04
88:D6CC   8   8   STA $1F12
88:D6CF   8   8   LDA #$03
88:D6D1   8   8   STA $0C0F
88:D6D4   8   8   LDX #$30
88:D6D6   8   8   LDY #$40
88:D6D8   8   8   JSL $828000
88:D6DC   8   8   JSL $84A2A7
88:D6E0   8   8   LDA #$01
88:D6E2   8   8   STA $0BB6
88:D6E5   8   8   REP #$10          ; Switch to 16-bit indices.
88:D6E7   8  16   LDY #$0100
88:D6EA   8  16   JSL $828011
88:D6EE   8  16   LDX #$0B38
88:D6F1   8  16   STX $1E5E         ; Store target $0B38 in $1E5E.
88:D6F4   8  16   SEP #$10
88:D6F6   8   8   LDA #$0B
88:D6F8   8   8   JSL $848F07       ; Select sequence $0B.
88:D6FC   8   8   JSL $848EEA       ; Advance even on the threshold visit.
88:D700   8   8   RTS
```

### 88:D701

Phase 4 tests the player flag.

```asm
; Source    M   X   Instruction       Interpretation
88:D701   8   8   LDA $0BD3
88:D704   8   8   BIT #$04
88:D706   8   8   BEQ $88:D713      ; Return while $0BD3 bit 2 is clear.
88:D708   8   8   LDA #$06
88:D70A   8   8   STA $03           ; Select 6, clear $1F49 and call the helper.
88:D70C   8   8   STZ $1F49
88:D70F   8   8   JSL $84A026
88:D713   8   8   RTS
```

### 88:D714

Phase 6 waits for a word match before issuing the window request.

```asm
; Source    M   X   Instruction       Interpretation
88:D714   8   8   REP #$20
88:D716  16   8   LDA $1E56
88:D719  16   8   CMP $1E5E
88:D71C  16   8   SEP #$20
88:D71E   8   8   BNE $88:D754      ; Unequal $1E56 and $1E5E postpone the request.
88:D720   8   8   LDA #$08
88:D722   8   8   STA $03           ; Select phase 8.
88:D724   8   8   LDA $1F3D
88:D727   8   8   STA $3C           ; Cache the current $1F3D value.
88:D729   8   8   LDA #$80
88:D72B   8   8   STA $0000
88:D72E   8   8   LDA #$50
88:D730   8   8   STA $0002
88:D733   8   8   LDA #$58
88:D735   8   8   STA $0004
88:D738   8   8   LDA #$30
88:D73A   8   8   STA $0006
88:D73D   8   8   LDX #$1C
88:D73F   8   8   LDA $1F99
88:D742   8   8   BIT #$02
88:D744   8   8   BNE $88:D747      ; $1F99 bit 1 set selects $1C. Otherwise increment to $1D.
88:D746   8   8   INX
88:D747   8   8   STX $0008
88:D74A   8   8   JSL $83F74A       ; Request the window. The caller does not branch on allocation success.
88:D74E   8   8   LDA #$06
88:D750   8   8   JSL $88D838       ; Separate long call inside bank $88 requesting actor $3C with subtype 6.
88:D754   8   8   RTS
```

### 88:D838

Save the subtype and request the separate main actor.

```asm
; Source    M   X   Instruction       Interpretation
88:D838   8   8   STA $0000         ; Use the low scratch byte.
88:D83B   8   8   JSL $828321       ; The main allocator returns a 16-bit X.
```

### 88:D83F

Complete or skip the actor $3C claim.

```asm
; Source    M   X   Instruction       Interpretation
88:D83F   8  16   BNE $88:D84F      ; Failure skips all slot writes.
88:D841   8  16   INC $0000,X
88:D844   8  16   LDA #$3C
88:D846   8  16   STA $000A,X       ; Set the actor selector.
88:D849   8  16   LDA $0000
88:D84C   8  16   STA $000B,X       ; Copy the previously saved subtype.
88:D84F   8  16   SEP #$10
88:D851   8   8   RTL
```

### 88:D755

Phase 8 checks the window state.

```asm
; Source    M   X   Instruction       Interpretation
88:D755   8   8   LDA $1F3C
88:D758   8   8   BEQ $88:D786      ; Zero only refreshes the cached value.
88:D75A   8   8   CMP #$02
88:D75C   8   8   BNE $88:D769      ; Other nonzero states except 2 take the change detector.
88:D75E   8   8   LDA #$0A
88:D760   8   8   STA $03           ; Exactly 2 selects phase $0A.
88:D762   8   8   LDA #$0C
88:D764   8   8   JSL $848F07       ; Select sequence $0C and return without ticking it here.
88:D768   8   8   RTS
```

### 88:D769

Detect changes to $1F3D.

```asm
; Source    M   X   Instruction       Interpretation
88:D769   8   8   LDA $1F3D
88:D76C   8   8   CMP $3C
88:D76E   8   8   BEQ $88:D782      ; If unchanged, skip sequence selection and proceed to the tick at $88:D782.
88:D770   8   8   LDA $3C
88:D772   8   8   BNE $88:D77C      ; A nonzero previous value selects sequence $0B.
88:D774   8   8   LDA #$0A
88:D776   8   8   JSL $848F07       ; A zero previous value selects $0A.
88:D77A   8   8   BRA $88:D782
```

### 88:D77C

Step the selected sequence and update the cache.

```asm
; Source    M   X   Instruction       Interpretation
88:D77C   8   8   LDA #$0B
88:D77E   8   8   JSL $848F07
88:D782   8   8   JSL $848EEA       ; Common tick for phase 8 when the window state is neither 0 nor 2.
88:D786   8   8   LDA $1F3D
88:D789   8   8   STA $3C           ; Refresh +$3C from $1F3D.
88:D78B   8   8   RTS
```

### 88:D78C

Phase $0A creates one short child at the end bit.

```asm
; Source    M   X   Instruction       Interpretation
88:D78C   8   8   LDA $0F
88:D78E   8   8   BPL $88:D7A3      ; Nonnegative status defers creation.
88:D790   8   8   LDA #$0C
88:D792   8   8   STA $03           ; Advance to phase $0C before attempting the allocation.
88:D794   8   8   LDY #$03
88:D796   8   8   LDA #$F6
88:D798   8   8   JSL $80887F
88:D79C   8   8   LDA #$3C
88:D79E   8   8   STA $34           ; Start a 60-visit parent countdown.
88:D7A0   8   8   JMP $D827         ; Tail jump into the only direct creator found for short selector $42.
```

### 88:D7A3

Wait for the window to permit the end sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:D7A3   8   8   LDA $1F2C
88:D7A6   8   8   BMI $88:D7B4      ; Bit 7 of $1F2C blocks both writes and the tick. The earlier negative-status branch bypasses this test.
88:D7A8   8   8   LDA #$01
88:D7AA   8   8   STA $1F3B
88:D7AD   8   8   STA $1F31         ; Write 1 to both control bytes.
88:D7B0   8   8   JSL $848EEA       ; Tick the parent sequence.
88:D7B4   8   8   RTS
```

### 88:D7B5

Phase $0C expires independently of child allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:D7B5   8   8   DEC $34
88:D7B7   8   8   BNE $88:D802      ; Nonzero remaining count returns immediately.
88:D7B9   8   8   LDA $1F99
88:D7BC   8   8   BIT #$02
88:D7BE   8   8   BEQ $88:D7CC      ; If $1F99 bit 1 is clear, take the first-time path.
88:D7C0   8   8   JSL $849FFE
88:D7C4   8   8   STZ $1F31         ; If the bit was set, clear both control bytes after the helper.
88:D7C7   8   8   STZ $1F3B
88:D7CA   8   8   BRA $88:D7E6      ; Join the common state transition.
```

### 88:D7CC

Commit the first-time effects and common parent transition.

```asm
; Source    M   X   Instruction       Interpretation
88:D7CC   8   8   LDA #$02
88:D7CE   8   8   TSB $1F99         ; Set $1F99 bit 1.
88:D7D1   8   8   INC $0C38
88:D7D4   8   8   STZ $0C42
88:D7D7   8   8   STZ $0C43
88:D7DA   8   8   STZ $0C39
88:D7DD   8   8   LDA #$5D
88:D7DF   8   8   STA $0C48         ; Write $5D after resetting the related bytes.
88:D7E2   8   8   JSL $84A038
88:D7E6   8   8   LDA #$04
88:D7E8   8   8   STA $01           ; Both paths set lifecycle 4. The actor remains present until its next lifecycle dispatch.
88:D7EA   8   8   LDA #$1A
88:D7EC   8   8   JSL $8087A2
88:D7F0   8   8   LDA #$03
88:D7F2   8   8   LDA #$F5          ; The second immediate load overrides the preceding A=3 before the call.
88:D7F4   8   8   JSL $80887F
88:D7F8   8   8   LDA #$03
88:D7FA   8   8   STA $1F7D         ; Write encounter state 3.
88:D7FD   8   8   LDA #$02
88:D7FF   8   8   STA $1F81         ; Write checkpoint 2.
88:D802   8   8   RTS
```

### 88:D803

Release the parent on lifecycle 4.

```asm
; Source    M   X   Instruction       Interpretation
88:D803   8   8   JSL $828398       ; Clear the leading actor word. The next short-pool lookup cannot match this actor unless its slot is reused.
88:D807   8   8   RTS
```

### 80:D267

Choose the main actor scan before either short pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero goes to the ordinary actor call.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274      ; After the alternate scan rejoin at $80:D274.
```

### 80:D271

Order actor updates ahead of short dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The normal actor pass can create or release before the short scanner runs.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282
80:D27E   8   8   JSL $819D5D
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; The intervening gate can bypass three calls. Either route reaches $80:D293.
80:D28A   8   8   JSR $DDF1
80:D28D   8   8   JSR $D55D
80:D290   8   8   JSR $DEF1
```

### 88:D1C9

Initialize $66 and distinguish the placed variant from re-entry.

```asm
; Source    M   X   Instruction       Interpretation
88:D1C9   8   8   JSL $82827D       ; Common initializer selects lifecycle 2.
88:D1CD   8   8   LDA #$51
88:D1CF   8   8   STA $10
88:D1D1   8   8   STZ $18
88:D1D3   8   8   LDA #$06
88:D1D5   8   8   STA $12
88:D1D7   8   8   STA $30
88:D1D9   8   8   LDA #$40
88:D1DB   8   8   STA $33
88:D1DD   8   8   STZ $2F
88:D1DF   8   8   LDA #$7F
88:D1E1   8   8   STA $27
88:D1E3   8   8   STZ $3B
88:D1E5   8   8   STZ $17
88:D1E7   8   8   REP #$20
88:D1E9  16   8   LDA #$D7BD
88:D1EC  16   8   STA $20
88:D1EE  16   8   LDA #$A96E
88:D1F1  16   8   STA $31
88:D1F3  16   8   LDA #$0040
88:D1F6  16   8   STA $1E
88:D1F8  16   8   LDA #$0880
88:D1FB  16   8   STA $05           ; Set a fixed X and then Y, replacing placement coordinates.
88:D1FD  16   8   LDA #$0500
88:D200  16   8   STA $08
88:D202  16   8   SEP #$20
88:D204   8   8   LDA $0B
88:D206   8   8   STA $02           ; Use the subtype as the initial action offset. The placed $06 and dynamic $08 normally diverge.
88:D208   8   8   LDA $1F7D
88:D20B   8   8   CMP #$02
88:D20D   8   8   BNE $88:D213      ; A state different from 2 preserves the subtype route.
88:D20F   8   8   LDA #$0E
88:D211   8   8   STA $02           ; Encounter state 2 replaces the action with $0E, the route leading to the short child.
88:D213   8   8   RTS
```

### 88:D352

Locate the ordinary placed $66/06 branch.

```asm
; Source    M   X   Instruction       Interpretation
88:D352   8   8   LDX $03
88:D354   8   8   JMP ($D357,X)     ; Index the separate action-6 phase table.
```

### 88:D35D

The placement alone does not prove a short spawn.

```asm
; Source    M   X   Instruction       Interpretation
88:D35D   8   8   LDA $1F7D
88:D360   8   8   BEQ $88:D367      ; State zero takes a separate sequence.
88:D362   8   8   LDA #$04
88:D364   8   8   STA $01           ; Nonzero here selects lifecycle 4. State 2 at initialization already bypassed this branch.
88:D366   8   8   RTS
```

### 88:D531

Find the transition into action $0E from action $0C.

```asm
; Source    M   X   Instruction       Interpretation
88:D531   8   8   LDX $03
88:D533   8   8   JMP ($D536,X)     ; The word at $88:D540 is selected by phase $0A.
```

### 88:D643

Reach the final phase of the previous action.

```asm
; Source    M   X   Instruction       Interpretation
88:D643   8   8   LDA $0B9C
88:D646   8   8   AND #$01
88:D648   8   8   BNE $88:D659      ; Odd counter values skip this countdown.
88:D64A   8   8   DEC $00CB
88:D64D   8   8   DEC $00CC
88:D650   8   8   DEC $00CD
88:D653   8   8   BNE $88:D659      ; Only the result of decrementing $00CD controls this branch.
88:D655   8   8   LDA #$0A
88:D657   8   8   STA $03           ; Zero selects phase $0A, which installs action $0E on its next visit.
88:D659   8   8   RTS
```

### 83:F74A

The earlier window uses the same short-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
83:F74A   8   8   JSL $8282D3       ; Returns X16. An exhausted pool has consequences for the later parent wait.
```

### 83:F74E

Commit the window only on allocation success.

```asm
; Source    M   X   Instruction       Interpretation
83:F74E   8  16   BNE $83:F77E      ; Failure exits without setting the window flag.
83:F750   8  16   INC $0000,X
83:F753   8  16   LDA #$2A
83:F755   8  16   STA $000A,X       ; Short selector $2A.
83:F758   8  16   STA $1F3B
83:F75B   8  16   LDA #$80
83:F75D   8  16   TSB $1F2C         ; Set bit 7 of $1F2C.
83:F760   8  16   LDA $0000
83:F763   8  16   STA $0004,X
83:F766   8  16   LDA $0002
83:F769   8  16   STA $0005,X
83:F76C   8  16   LDA $0004
83:F76F   8  16   STA $0007,X
83:F772   8  16   LDA $0006
83:F775   8  16   STA $0008,X
83:F778   8  16   LDA $0008
83:F77B   8  16   STA $0006,X       ; Copy the chosen control value from scratch.
83:F77E   8  16   SEP #$10          ; Restore short indices.
83:F780   8   8   RTL
```

### 80:FBCA

Bridge the second placed actor $67.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; The stage 09 row 48 actor has its own controller in bank $83.
80:FBCE   8   8   RTS
```

### 83:E7EC

Compare two encounter states at $67 initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D
83:E7EF   8   8   CMP #$03
83:E7F1   8   8   BEQ $83:E80B      ; State 3 retires without creating another actor.
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; Other states except 2 take the ordinary path.
83:E7F7   8   8   REP #$20
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E
83:E7FF  16   8   STA $1E60
83:E802  16   8   SEP #$20
83:E804   8   8   JSR $EF1F         ; State 2 tries to create $66/08.
83:E807   8   8   JSL $88D808       ; Also try $69, independently of whether the first attempt succeeded.
83:E80B   8   8   JML $828398       ; Release the current actor.
```

### 83:E855

The ordinary initialization path also attempts $66/08.

```asm
; Source    M   X   Instruction       Interpretation
83:E855   8   8   JSR $EF1F         ; Use the same helper before sequence setup.
83:E858   8   8   LDA #$02
83:E85A   8   8   JML $848F07
```

### 83:EF1F

Try to allocate another main actor.

```asm
; Source    M   X   Instruction       Interpretation
83:EF1F   8   8   JSL $828321       ; Returns X16. The producer has no guard against an already present $66.
```

### 83:EF23

Commit the dynamic $66 variant.

```asm
; Source    M   X   Instruction       Interpretation
83:EF23   8  16   BNE $83:EF32      ; No available slot skips creation.
83:EF25   8  16   INC $0000,X
83:EF28   8  16   LDA #$66
83:EF2A   8  16   STA $000A,X       ; Write selector $66.
83:EF2D   8  16   LDA #$08
83:EF2F   8  16   STA $000B,X       ; Subtype $08 distinguishes this actor from the placement.
83:EF32   8  16   SEP #$10
83:EF34   8   8   RTS
```

### 83:E7E1

Actor $67 lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01
83:E7E3   8   8   JMP ($E7E6,X)     ; The initial phase leads to the encounter-state test.
```

## Sources

- `docs/levels/x1-09-event-writer.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `docs/parity/x1-capsule-particle-source.json`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`

## Open questions

- Static paths only. The re-entry route is conditional on $1F7D=2 and a successful allocation. The ordinary $66/08 action sequence before $0E is only partially covered. The window lifetime and actual number of simultaneous matching actors remain unverified.
- The child tests a set of all $66 actors. No parent pointer or guaranteed one-to-one pairing was found. An exhausted window pool can skip the $1F2C bit write. Whether the parent reaches the later phase after such a failure depends on external state.
- A separate immediate selector search found one indexed $42 assignment and the direct-page restore here. Computed writes elsewhere remain possible. Sequence contents and live replay timing are outside this review.
