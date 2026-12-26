# X2 — Weapon and effect reset with an ID $01 exception

Eight verified JSL sites enter $08:DF21 with byte registers. The service clears selected words of nine $40-byte weapon slots and all but ID $01 among twelve $20-byte effect slots. It temporarily installs player D=$09D8, reloads the shot limit from DB:$AF56 using the current selection, clears weapon state and releases shared flags. Callers resume with their original D and DB, M8/X8 and no status result to test.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapons $10D8..$12D8, stride $40 | +$00 | 2 | Active byte and phase, reset on every slot. | `08:DF26`, `80:D0A8` |
| Weapons $10D8..$12D8, stride $40 | +$02 | 2 | Second state word, cleared unconditionally. | `08:DF29` |
| Weapons $10D8..$12D8, stride $40 | +$0E | 2 | Flag pair. +$0E bit 7 controls restricted redraw. Both bytes are cleared. | `08:DF2C`, `80:D0D5`, `80:D0FE` |
| Effects $0B48..$0CA8, stride $20 | +$00 | 2 | Active byte and adjacent phase. Cleared only for IDs other than $01. | `08:DF48`, `2A:C16B`, `2A:C16F`, `80:D10F` |
| Effects $0B48..$0CA8, stride $20 | +$02 | 2 | Second word cleared under the same condition. | `08:DF4B` |
| Effects $0B48..$0CA8, stride $20 | +$0A | 1 | Effect dispatch ID. Mask away the adjacent byte before comparing with $01. | `08:DF3D`, `08:DF40`, `08:DF46`, `80:D153` |
| Player D=$09D8 | +$33 | 1 | Current weapon selector at $0A0B. Shift right once to index DB:$AF56. | `08:DF60`, `08:DF62`, `01:E04A`, `00:CB8E`, `29:9548`, `08:B3C5`, `00:CB7E` |
| Player D=$09D8 | +$67 | 1 | Maximum simultaneous shots at $0A3F. For the normal even selectors $00 through $14, the eleven $06:AF56 limits are 3, 1, 7, 1, 1, 2, 2, 1, 1, 1 and 1. An ID $12 producer increases the current limit. | `08:DF67`, `00:CBB8`, `29:9572`, `08:B3E0`, `08:B79F`, `08:C4B8`, `08:DF64` |
| Player D=$09D8 | +$63 | 1 | Player byte at $0A3B that can inhibit the fallback to ID six. | `08:DF69`, `00:CBBE`, `08:B873` |
| Player D=$09D8 | +$35 | 1 | Active shot count at $0A0D. Zero is below every menu limit. | `08:DF6B`, `00:CBBB`, `08:B79D`, `08:C4B4`, `01:9124` |
| Player D=$09D8 | +$7D | 1 | Secondary counter at $0A55, incremented for weapon $12 and checked for certain special selections. | `08:DF6D`, `08:B7C0`, `08:C4BA`, `08:C5BD` |
| Player D=$09D8 | +$8D | 1 | Action gate at $0A65. Clearing it removes one early rejection at $08:C5B9. | `08:DF6F`, `08:C5B9` |
| Player D=$09D8 | +$AA | 1 | Crystal Hunter actor count at $0A82. Cap three, separate from the one-outgoing-shot limit. | `08:DF71`, `08:B85C` |
| Player D=$09D8 | +$89 | 1 | ID $12 group count at $0A61. | `08:DF73`, `08:C49E`, `08:C4B6` |
| Player D=$09D8 | +$A5 | 1 | Player flags at $0A7D. Clear $04 only. ID $01 owns a separate release of $01. | `08:DF83`, `2A:C195`, `29:9568`, `08:B7AC`, `08:B7AE` |
| Low WRAM | +$1F45 | 1 | Cleared globally. Two callers immediately replace it with $7F or $0A. | `08:DF75`, `02:E5E6`, `08:B406`, `29:9545` |
| Low WRAM | +$1F32 | 1 | High bit enables the increment-and-mask test against $1F33. Cleared here. | `08:DF78`, `29:955D`, `80:8F7A`, `80:8F7F`, `80:8F84` |
| Low WRAM | +$1F64 | 1 | Slot reservation mask reset to zero. | `08:DF7B`, `29:9560`, `01:9010`, `01:9129`, `01:8FEC`, `01:915E` |
| Low WRAM | +$1F35 | 1 | Weapon and effect pass ordering flag. Cleared to zero. | `08:DF7E`, `80:CEF1`, `80:CEAB`, `29:9563` |
| Low WRAM | +$1F25 | 1 | Zero permits ordinary dispatch. Nonzero restricts logic to negative records and allows selected redraws. | `80:CEB0`, `80:CEBD`, `80:CEF6`, `80:CF03`, `80:D0AF` |
| Player D=$09D8 | +$8E | 2 | Adjacent pair outside the reset service. Two callers explicitly clear the two bytes individually. | `08:B3CF`, `08:B3D1`, `29:9557`, `29:955A` |
| Weapon D on $01:900B path | +$38 | 1 | Stored reservation mask on this weapon path. Bulk cleanup invalidates the slot and clears the global mask without touching this byte. | `01:900E`, `01:9127`, `01:8FF3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:94D5` | `21 DF 08` | encoded | `08:DF21` | `29:94D4` | Capsule action switch. |
| `29:9589` | `21 DF 08` | encoded | `08:DF21` | `29:9588` | Capsule reward setup. |
| `01:DD28` | `21 DF 08` | encoded | `08:DF21` | `01:DD27` | Hatch transition. |
| `01:E047` | `21 DF 08` | encoded | `08:DF21` | `01:E046` | Door transition. |
| `03:9EAC` | `21 DF 08` | encoded | `08:DF21` | `03:9EAB` | Actor $33 substep zero. |
| `00:CBAE` | `21 DF 08` | encoded | `08:DF21` | `00:CBAD` | Pause equipment change. |
| `02:E5E1` | `21 DF 08` | encoded | `08:DF21` | `02:E5E0` | Additional coordinate-path join. |
| `08:B3F6` | `21 DF 08` | encoded | `08:DF21` | `08:B3F5` | Player transition. |
| `01:DD1C` | `F6 DD 08` | encoded | `08:DDF6` | `01:DD1B` | Intro hatch explicitly sweeps the $0D18 pool. |
| `01:DD20` | `05 DF 08` | encoded | `08:DF05` | `01:DD1F` | Intro hatch explicitly sweeps the $1318 pool. |
| `01:E043` | `05 DF 08` | encoded | `08:DF05` | `01:E042` | The second door resets $1318 before the shared call. |
| `01:DD24` | `E9 DE 08` | encoded | `08:DEE9` | `01:DD23` | Intro hatch explicitly sweeps the $1518 pool. |
| `01:E05F` | `E9 DE 08` | encoded | `08:DEE9` | `01:E05E` | Optional $1518 reset after the shared service. |
| `80:F9EC` | `05 FA` | `80` | `80:FA05` | `80:D157` | Preserved effect ID $01, second word in the $80 mirror. |
| `80:FA06` | `6B C1 2A` | encoded | `2A:C16B` | `80:FA05` | Bridge to the exempt effect. |
| `00:CBAB` | `F3 CB` | `00` | `00:CBF3` | `00:CBAA` | Check linked slots before cleanup. |
| `2A:C199` | `5C DB 00` | encoded | `00:DB5C` | `2A:C198` | Exit the active ID $01 effect via the single-slot cleanup service. |
| `29:957A` | `00 80 01` | encoded | `01:8000` | `29:9579` | Initial call with byte indices. |
| `29:9583` | `11 80 01` | encoded | `01:8011` | `29:9582` | Second call with Y=$0100. |
| `08:B3E7` | `00 80 01` | encoded | `01:8000` | `08:B3E6` | Initial request. |
| `08:B3F0` | `11 80 01` | encoded | `01:8011` | `08:B3EF` | Word-sized Y argument. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Same-bank pool call, shown in the $80 mirror. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Same-bank pool call, shown in the $80 mirror. |
| `80:CEC3` | `24 D1` | `80` | `80:D124` | `80:CEC2` | Same-bank pool call, shown in the $80 mirror. |
| `80:CEC8` | `07 D1` | `80` | `80:D107` | `80:CEC7` | Same-bank pool call, shown in the $80 mirror. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Same-bank pool call, shown in the $80 mirror. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Same-bank pool call, shown in the $80 mirror. |
| `80:CF09` | `24 D1` | `80` | `80:D124` | `80:CF08` | Same-bank pool call, shown in the $80 mirror. |
| `80:CF0E` | `07 D1` | `80` | `80:D107` | `80:CF0D` | Same-bank pool call, shown in the $80 mirror. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Search the same weapon pool after the gates. |
| `08:C4AF` | `02 DB 00` | encoded | `00:DB02` | `08:C4AE` | Additional ID $12 allocator. |
| `01:912D` | `67 DB 00` | encoded | `00:DB67` | `01:912C` | Full single-weapon retirement. |
| `01:8FE0` | `EC 8F` | `01` | `01:8FEC` | `01:8FDD` | Local phase zero checks $1F64. |
| `01:8FEA` | `24 91` | `01` | `01:9124` | `01:8FDD` | Local phase $0A releases its bit and counts down active shots. |
| `01:9005` | `55 91` | `01` | `01:9155` | `01:9004` | Candidate bit and index for this weapon. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DF21

Shared cleanup, called with M8/X8 and caller-specific D. No incoming register arguments.

```asm
; Source    M   X   Instruction       Interpretation
08:DF21   8   8   REP #$30          ; Force both widths to 16 bits. DB remains the caller's data bank.
08:DF23  16  16   LDX #$10D8        ; First weapon. No check for ownership, activation or ID.
08:DF26  16  16   STZ $0000,X       ; Clear the active byte and adjacent phase as a word.
08:DF29  16  16   STZ $0002,X       ; Clear the second state word.
08:DF2C  16  16   STZ $000E,X       ; Reset both bytes of the flags word. No store to +$2C here.
08:DF2F  16  16   TXA
08:DF30  16  16   CLC
08:DF31  16  16   ADC #$0040        ; Advance by $40 with carry cleared.
08:DF34  16  16   TAX
08:DF35  16  16   CMP #$1318
08:DF38  16  16   BCC $08:DF26      ; Visit $10D8 through $12D8 inclusive. The first failing compare leaves X=$1318.
08:DF3A  16  16   LDX #$0B48        ; Start an independent scan at $0B48.
08:DF3D  16  16   LDA $000A,X
08:DF40  16  16   AND #$00FF        ; Ignore +$0B completely, including for inactive records.
08:DF43  16  16   CMP #$0001
08:DF46  16  16   BEQ $08:DF4E      ; ID $01 keeps the entire record. All other IDs lose just their first four bytes.
08:DF48  16  16   STZ $0000,X       ; Do not clear flags at +$0E in this pool.
08:DF4B  16  16   STZ $0002,X
08:DF4E  16  16   TXA
08:DF4F  16  16   CLC
08:DF50  16  16   ADC #$0020        ; The effect stride is $20.
08:DF53  16  16   TAX
08:DF54  16  16   CMP #$0CC8
08:DF57  16  16   BCC $08:DF3D      ; Stop at $0CC8 after slot $0CA8.
08:DF59  16  16   SEP #$30          ; Return to byte operations. The high bytes of X and Y become zero.
08:DF5B   8   8   PHD               ; Save the caller's D.
08:DF5C   8   8   PEA $09D8
08:DF5F   8   8   PLD               ; PEA and PLD install D=$09D8 for player fields.
08:DF60   8   8   LDA $33
08:DF62   8   8   LSR A             ; Unsigned divide by two. Selection bit zero becomes the final carry.
08:DF63   8   8   TAX
08:DF64   8   8   LDA $AF56,X       ; Read one byte from DB:$AF56,X. No bounds check.
08:DF67   8   8   STA $67           ; Replace the shot limit for this selection.
08:DF69   8   8   STZ $63           ; Clear +$63 and +$35 separately.
08:DF6B   8   8   STZ $35
08:DF6D   8   8   STZ $7D           ; Clear the byte at +$7D.
08:DF6F   8   8   STZ $8D           ; Clear +$8D only, leaving +$8E and +$8F intact.
08:DF71   8   8   STZ $AA           ; Clear +$AA and +$89.
08:DF73   8   8   STZ $89
08:DF75   8   8   STZ $1F45         ; Four absolute byte stores, independent of D.
08:DF78   8   8   STZ $1F32
08:DF7B   8   8   STZ $1F64
08:DF7E   8   8   STZ $1F35         ; Restore the ordinary pool order.
08:DF81   8   8   LDA #$04
08:DF83   8   8   TRB $A5           ; Clear bit 2 only. TRB tests the old bit but PLD will overwrite Z.
08:DF85   8   8   PLD               ; Restore caller D and derive N and Z from it.
08:DF86   8   8   RTL               ; M8/X8, A low=$04, X=selection >> 1, Y low preserved. In binary mode the last small ADC leaves V clear. No PLP.
```

### 00:8036

Reset establishes the usual ROM data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The relocation loop leaves both registers wide.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DB=$06. Absolute $AF56 later reads bank $06 under this convention.
```

### 00:CB7E

Unchanged pause selection bypasses both cleanup steps.

```asm
; Source    M   X   Instruction       Interpretation
00:CB7E   8   8   LDA $0A0B
00:CB81   8   8   CMP $0A
00:CB83   8   8   BEQ $00:CBC6      ; Compare the equipped weapon to the requested offset before any cleanup.
00:CB85   8   8   JSR $CBDA         ; Handle a preliminary filter for changed offsets. Then check the range.
```

### 00:CB88

Pause weapon selection and local post-call override.

```asm
; Source    M   X   Instruction       Interpretation
00:CB88   8   8   LDA $0A
00:CB8A   8   8   CMP #$16
00:CB8C   8   8   BCS $00:CBC6      ; Unsigned selectors >=$16 skip the weapon write and this sweep.
00:CB8E   8   8   STA $0A0B         ; Publish the local selector at $0A0B before the call.
00:CB91   8   8   CMP #$00
00:CB93   8   8   BEQ $00:CB9D      ; Zero skips one request and still reaches cleanup.
00:CB95   8   8   CLC
00:CB96   8   8   ADC #$3E
00:CB98   8   8   TAY
00:CB99   8   8   JSL $008707
00:CB9D   8   8   LDX #$30
00:CB9F   8   8   LDA $0A0B
00:CBA2   8   8   CLC
00:CBA3   8   8   ADC #$40
00:CBA5   8   8   TAY
00:CBA6   8   8   JSL $018000
00:CBAA   8   8   JSR $CBF3         ; Run the linked-record path before resetting the pool.
00:CBAD   8   8   JSL $08DF21       ; M8/X8. D still identifies the pause context after RTL.
00:CBB1   8   8   LDA $0A           ; Re-read the local +$0A instead of depending on A or X.
00:CBB3   8   8   LSR A
00:CBB4   8   8   TAX
00:CBB5   8   8   LDA $AF56,X       ; Use the same DB:$AF56 rule as the shared service.
00:CBB8   8   8   STA $0A3F         ; Replace $0A3F again.
00:CBBB   8   8   STZ $0A0D         ; Repeat the shot count reset.
00:CBBE   8   8   STZ $0A3B         ; Repeat the $0A3B reset.
00:CBC1   8   8   LDA #$40
00:CBC3   8   8   TSB $1F37         ; Set bit six of $1F37.
```

### 00:CBF3

Pause-only cleanup before the shared service.

```asm
; Source    M   X   Instruction       Interpretation
00:CBF3   8   8   LDA $35
00:CBF5   8   8   CMP #$02
00:CBF7   8   8   BNE $00:CC50      ; If local +$35 differs from two, return in byte mode immediately.
00:CBF9   8   8   REP #$30          ; Use word-sized X, Y and A throughout the weapon scan.
00:CBFB  16  16   LDX #$10D8
00:CBFE  16  16   LDA $0000,X
00:CC01  16  16   BEQ $00:CC43      ; Skip zero header words.
00:CC03  16  16   LDA $000A,X
00:CC06  16  16   AND #$00FF
00:CC09  16  16   CMP #$0007
00:CC0C  16  16   BNE $00:CC43      ; Test only weapon ID $07.
00:CC0E  16  16   LDA $0001,X
00:CC11  16  16   AND #$00FF
00:CC14  16  16   CMP #$0008
00:CC17  16  16   BNE $00:CC43      ; Also require phase eight.
00:CC19  16  16   LDY $0038,X       ; Read the linked pointer at +$38.
00:CC1C  16  16   LDA #$0000
00:CC1F  16  16   STA $0000,Y       ; Clear two words of the linked record.
00:CC22  16  16   STA $0002,Y
00:CC25  16  16   LDA $1E5D
00:CC28  16  16   CLC
00:CC29  16  16   ADC #$0180
00:CC2C  16  16   STA $0005,Y       ; Write $1E5D + $0180 to its +$05.
00:CC2F  16  16   LDA $000C,Y
00:CC32  16  16   TAY
00:CC33  16  16   SEP #$20          ; Narrow A, preserving the earlier zero test on Y.
00:CC35   8  16   BEQ $00:CC41      ; Skip the bank switch on a null second link.
00:CC37   8  16   PEA $067E
00:CC3A   8  16   PLB               ; Pop $7E into DB for one write.
00:CC3B   8  16   LDA #$00
00:CC3D   8  16   STA $0000,Y
00:CC40   8  16   PLB               ; Pop $06 into DB before continuing.
```

### 00:CC41

Finish the pause scan and restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:CC41   8  16   REP #$20          ; Re-widen A while indices are still 16-bit.
00:CC43  16  16   TXA
00:CC44  16  16   CLC
00:CC45  16  16   ADC #$0040
00:CC48  16  16   TAX
00:CC49  16  16   CMP #$1318
00:CC4C  16  16   BCC $00:CBFE      ; Advance by $40 up to but excluding $1318.
00:CC4E  16  16   SEP #$30          ; M8/X8 on the scanned path.
00:CC50   8   8   RTS               ; Early exit also arrives with byte registers.
```

### 00:DB5C

Single-slot effect retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the local header and state.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E           ; Clear +$0E too, unlike the bulk effect path.
00:DB64  16   8   SEP #$20          ; Restore A8.
00:DB66   8   8   RTL
```

### 00:DB67

Adjacent single-slot alternative.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; This additional word clear at +$2C is absent from the shared weapon sweep.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 01:8000

Byte-index request wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHP               ; Save caller width flags on the stack.
01:8001   8   8   PHD
01:8002   8   8   SEP #$20
01:8004   8   8   REP #$10          ; Use word indices internally.
01:8006   8  16   STX $0002
01:8009   8  16   STZ $0003
01:800C   8  16   ASL $0002
01:800F   8  16   BRA $01:801D      ; Share the restored-width exit with $01:8011.
```

### 01:8011

Alternate request wrapper, Y16 from the two reviewed callers.

```asm
; Source    M   X   Instruction       Interpretation
01:8011   8  16   PHP               ; Save M8/X16 from the caller.
01:8012   8  16   PHD
01:8013   8  16   SEP #$20
01:8015   8  16   REP #$10
01:8017   8  16   STZ $0002
01:801A   8  16   STZ $0003
01:801D   8  16   PEA $0000         ; Common direct page setup.
01:8020   8  16   PLD
01:8021   8  16   LDA $817A,Y
01:8024   8  16   STA $10
01:8026   8  16   LDA $817B,Y
01:8029   8  16   STA $11
01:802B   8  16   LDA #$05
01:802D   8  16   STA $16
01:802F   8  16   STZ $01
01:8031   8  16   SEP #$30          ; Narrow registers inside the helper.
01:8033   8   8   LDY #$00
01:8035   8   8   LDA ($10),Y
01:8037   8   8   BEQ $01:8067      ; Zero takes the shared exit that restores P.
```

### 01:8067

Exit of both request paths.

```asm
; Source    M   X   Instruction       Interpretation
01:8067   8   8   LDA #$01
01:8069   8   8   STA $A1
01:806B   8   8   PLD               ; Restore caller D.
01:806C   8   8   PLP               ; PLP restores the original index size before RTL.
```

### 01:806D

Return path selected by the two Y16 requests.

```asm
; Source    M   X   Instruction       Interpretation
01:806D   8  16   RTL               ; M8/X16 here for $01:8011. The $01:8000 path from the same callers returns M8/X8.
```

### 01:8FDB

Example of the separate mask consumer and release states.

```asm
; Source    M   X   Instruction       Interpretation
01:8FDB   8   8   LDX $01           ; Read the record's local phase as a byte offset.
01:8FDD   8   8   JMP ($8FE0,X)     ; Offset zero checks the reservation mask. Offset $0A releases it.
```

### 01:8FEC

Check reservation capacity before selecting a bit.

```asm
; Source    M   X   Instruction       Interpretation
01:8FEC   8   8   LDA $1F64
01:8FEF   8   8   CMP #$FE
01:8FF1   8   8   BNE $01:8FFA      ; If the mask differs from $FE, continue to the free-bit search.
01:8FF3   8   8   STZ $38           ; All seven bits allocated. Keep no local mask.
01:8FF5   8   8   LDA #$0A
01:8FF7   8   8   STA $01           ; Queue the release phase at offset $0A.
01:8FF9   8   8   RTL               ; Return without reserving a bit.
```

### 01:8FFA

Find the first free bit when capacity remains.

```asm
; Source    M   X   Instruction       Interpretation
01:8FFA   8   8   LDA #$02          ; Enter phase two when space remains.
01:8FFC   8   8   STA $01
01:8FFE   8   8   LDA #$FF
01:9000   8   8   STA $10
01:9002   8   8   STZ $30
01:9004   8   8   JSR $9155         ; Find the first free bit in the mask.
01:9007   8   8   TYA
01:9008   8   8   ASL A
01:9009   8   8   STA $18           ; Keep twice the bit number at +$18.
```

### 01:900B

Producer reserves a bit globally.

```asm
; Source    M   X   Instruction       Interpretation
01:900B   8   8   LDA $0000
01:900E   8   8   STA $38           ; Keep the mask in the weapon record.
01:9010   8   8   TSB $1F64         ; Set its bit in shared $1F64.
```

### 01:9124

Counter and mask release for one record.

```asm
; Source    M   X   Instruction       Interpretation
01:9124   8   8   DEC $0A0D         ; Decrement the player's active count.
01:9127   8   8   LDA $38
01:9129   8   8   TRB $1F64         ; Release only the bits in local +$38.
01:912C   8   8   JML $00DB67       ; Tail-call the larger single-record reset.
```

### 01:9155

Free-bit search with low bit excluded.

```asm
; Source    M   X   Instruction       Interpretation
01:9155   8   8   PHX
01:9156   8   8   PHP
01:9157   8   8   SEP #$30          ; Use 8-bit registers.
01:9159   8   8   LDA #$02          ; The candidate mask starts at $02.
01:915B   8   8   STA $0000
01:915E   8   8   LDA $1F64
01:9161   8   8   LSR A             ; Discard global bit zero.
01:9162   8   8   LDY #$01
01:9164   8   8   LSR A
01:9165   8   8   BCC $01:916D      ; Clear carry marks the first available bit.
01:9167   8   8   ASL $0000         ; Shift the candidate and try the next bit.
01:916A   8   8   INY
01:916B   8   8   BRA $01:9164
```

### 01:DD1B

Intro hatch clears four distinct sets of slots.

```asm
; Source    M   X   Instruction       Interpretation
01:DD1B   8   8   JSL $08DDF6       ; First clear the $0D18 pool.
01:DD1F   8   8   JSL $08DF05       ; Clear $1318 slots.
01:DD23   8   8   JSL $08DEE9       ; Also clear $1518 slots on this path.
01:DD27   8   8   JSL $08DF21       ; Reset shots and selected effects last.
01:DD2B   8   8   LDA #$FF
01:DD2D   8   8   STA $00           ; D is the hatch again. Set its status to $FF.
01:DD2F   8   8   LDA #$04
01:DD31   8   8   STA $01           ; Advance to phase four.
01:DD33   8   8   JSR $DE92
01:DD36   8   8   JSL $00D859
```

### 01:E025

Stage checks before the second door reset.

```asm
; Source    M   X   Instruction       Interpretation
01:E025   8   8   LDA $1FAD
01:E028   8   8   CMP #$07
01:E02A   8   8   BEQ $01:E042      ; Values seven, eight or four skip $08:DDF6.
01:E02C   8   8   CMP #$08
01:E02E   8   8   BEQ $01:E042
01:E030   8   8   CMP #$04
01:E032   8   8   BEQ $01:E042
01:E034   8   8   CMP #$02
01:E036   8   8   BNE $01:E03E      ; Any other value except two also runs the $0D18 reset.
01:E038   8   8   LDA $0A
01:E03A   8   8   CMP #$07
01:E03C   8   8   BNE $01:E042      ; For value two only local ID seven receives it.
01:E03E   8   8   JSL $08DDF6       ; Then all paths converge on $01:E042.
```

### 01:E042

A second door path always reaches these first two sweeps.

```asm
; Source    M   X   Instruction       Interpretation
01:E042   8   8   JSL $08DF05       ; Reset $1318 slots first.
01:E046   8   8   JSL $08DF21       ; The common sweep preserves $0A0B.
01:E04A   8   8   LDA $0A0B
01:E04D   8   8   CMP #$06
01:E04F   8   8   BNE $01:E057      ; Only selection $06 gets the two extra clears at $0A30 and $0A33.
01:E051   8   8   STZ $0A30
01:E054   8   8   STZ $0A33
01:E057   8   8   LDA $1FAD
01:E05A   8   8   CMP #$08
01:E05C   8   8   BEQ $01:E062      ; $1FAD equal to eight skips the $1518 sweep.
01:E05E   8   8   JSL $08DEE9       ; Clear this pool after shot cleanup.
01:E062   8   8   LDA #$FF
```

### 02:E5CD

Additional call context, copied-coordinate path.

```asm
; Source    M   X   Instruction       Interpretation
02:E5CD   8   8   JSR $E813
02:E5D0   8   8   BNE $02:E5DC      ; A nonzero result takes the zero-coordinate path.
02:E5D2   8   8   LDA $07
02:E5D4   8   8   STA $1A
02:E5D6   8   8   LDA $08
02:E5D8   8   8   STA $1B
02:E5DA   8   8   BRA $02:E5E0      ; Both arms lead to $02:E5E0.
```

### 02:E5DC

Additional call context, zero-coordinate path and join.

```asm
; Source    M   X   Instruction       Interpretation
02:E5DC   8   8   STZ $1A           ; Set both local bytes to zero before the shared call.
02:E5DE   8   8   STZ $1B
02:E5E0   8   8   JSL $08DF21       ; Same four-byte JSL as the assigned examples.
02:E5E4   8   8   LDA #$7F
02:E5E6   8   8   STA $1F45         ; Caller immediately replaces the cleared global with $7F.
```

### 03:9EA3

Actor $33, first visit to the local step.

```asm
; Source    M   X   Instruction       Interpretation
03:9EA3   8   8   LDA $03
03:9EA5   8   8   BNE $03:9EDB      ; A nonzero substep bypasses both calls.
03:9EA7   8   8   JSL $08DCDD       ; Run the separate player helper first.
03:9EAB   8   8   JSL $08DF21       ; Reset slots with byte registers.
03:9EAF   8   8   REP #$20          ; Widen A immediately on return.
03:9EB1  16   8   LDA $1E78
03:9EB4  16   8   STA $7FCD94       ; Begin saving the two words in bank $7F.
03:9EB8  16   8   LDA $1E7E
03:9EBB  16   8   STA $7FCD96
```

### 08:B3C1

Player-side transition initializes its own stock fields.

```asm
; Source    M   X   Instruction       Interpretation
08:B3C1   8   8   LDA #$02
08:B3C3   8   8   STA $03
08:B3C5   8   8   STZ $33           ; Set the weapon selector to zero.
08:B3C7   8   8   STZ $58           ; Clear +$58 through +$5B in the caller.
08:B3C9   8   8   STZ $59
08:B3CB   8   8   STZ $5A
08:B3CD   8   8   STZ $5B
08:B3CF   8   8   STZ $8E           ; Clear +$8E and +$8F here, outside the shared sweep.
08:B3D1   8   8   STZ $8F
08:B3D3   8   8   LDA #$04
08:B3D5   8   8   STA $1F23
08:B3D8   8   8   LDA #$03
08:B3DA   8   8   JSL $008549
08:B3DE   8   8   LDA #$03
08:B3E0   8   8   STA $67           ; Force the limit to three, matching $06:AF56[0].
```

### 08:B3E2

Additional player-side caller.

```asm
; Source    M   X   Instruction       Interpretation
08:B3E2   8   8   LDX #$30
08:B3E4   8   8   LDY #$40
08:B3E6   8   8   JSL $018000
08:B3EA   8   8   REP #$10          ; Widen indices for the next call.
08:B3EC   8  16   LDY #$0100
08:B3EF   8  16   JSL $018011
08:B3F3   8  16   SEP #$10          ; M8/X16 on entry, now narrow X and Y.
08:B3F5   8   8   JSL $08DF21       ; Byte-register call.
08:B3F9   8   8   REP #$20          ; Widen A to replace the pair at +$31.
08:B3FB  16   8   LDA #$9609
08:B3FE  16   8   STA $31
08:B400  16   8   SEP #$20          ; Narrow A again.
08:B402   8   8   LDA #$0A
08:B404   8   8   STA $8B
08:B406   8   8   STA $1F45         ; Set $1F45 to $0A after cleanup.
08:B409   8   8   STA $1F4F
```

### 08:B79A

The next player shot request tests the restored limit and release flags.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67           ; Compare unsigned +$35 against +$67.
08:B7A1   8   8   BCS $08:B795      ; Already at the limit rejects the request.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; A nonzero $1F1E still prevents allocation. $DF21 does not clear it.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4      ; Weapon zero skips the special-weapon locks.
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04
08:B7B0   8   8   BNE $08:B795      ; Bit two of +$A5 rejects a special shot when set.
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4      ; Selections two, six and $0C bypass the +$7D test.
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4
08:B7C0   8   8   LDA $7D
08:B7C2   8   8   BNE $08:B832      ; Other special weapons require +$7D zero.
08:B7C4   8   8   JSL $00DB02       ; The allocator returns with 16-bit indices.
```

### 08:B856

Additional player counters after slot search.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Only selection two checks +$AA.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853      ; Reject three or more Crystal Hunter actors. The shot limit is a separate gate.
08:B862   8  16   TXY               ; Use the free slot as destination.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y
08:B86D   8  16   BNE $08:B87C      ; A nonzero initial ID skips substitution.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C      ; Zero +$55 also skips it.
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C      ; With +$55 set, clearing +$63 permits replacing ID zero by six.
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
```

### 08:C49E

ID $12 producer increments multiple counters together.

```asm
; Source    M   X   Instruction       Interpretation
08:C49E   8   8   LDA $89
08:C4A0   8   8   BNE $08:C4DB      ; An existing +$89 can block the spawn loop.
08:C4A2   8   8   LDA $1FBF
08:C4A5   8   8   AND #$3F
08:C4A7   8   8   BEQ $08:C4DF      ; No low-six-bit value skips allocation.
08:C4A9   8   8   REP #$10          ; Use X16/Y16.
08:C4AB   8  16   LDY #$0008
08:C4AE   8  16   JSL $00DB02       ; Find a weapon record. The allocator returns M8/X16.
08:C4B2   8  16   BNE $08:C4D9      ; Stop on allocation failure.
08:C4B4   8  16   INC $35
08:C4B6   8  16   INC $89           ; Increment +$89 alongside the shot count, limit and +$7D.
08:C4B8   8  16   INC $67
08:C4BA   8  16   INC $7D
08:C4BC   8  16   INC $0000,X
08:C4BF   8  16   LDA #$12
08:C4C1   8  16   STA $000A,X       ; Set local weapon ID $12.
08:C4C4   8  16   TYA
08:C4C5   8  16   STA $000B,X
08:C4C8   8  16   REP #$20
08:C4CA  16  16   LDA $05
08:C4CC  16  16   STA $0005,X
08:C4CF  16  16   LDA $08
08:C4D1  16  16   STA $0008,X
08:C4D4  16  16   SEP #$20
08:C4D6   8  16   DEY
08:C4D7   8  16   BNE $08:C4AE      ; Try up to eight records.
08:C4D9   8  16   SEP #$10          ; Narrow indices on exit.
08:C4DB   8   8   LDA #$40
08:C4DD   8   8   TSB $3B
08:C4DF   8   8   RTS
```

### 08:C5B9

Three early restrictions on a separate player action.

```asm
; Source    M   X   Instruction       Interpretation
08:C5B9   8   8   LDA $8D
08:C5BB   8   8   BNE $08:C5E6      ; Nonzero +$8D rejects this path.
08:C5BD   8   8   LDA $7D
08:C5BF   8   8   BNE $08:C5E6      ; Nonzero +$7D also rejects it.
08:C5C1   8   8   LDA $33
08:C5C3   8   8   BNE $08:C5E6      ; Selection zero is required before checking further conditions.
```

### 08:DDF6

Earlier $0D18 service, separate from $DF21.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF6   8   8   REP #$30          ; Widen registers for fifteen slots.
08:DDF8  16  16   LDX #$0D18
08:DDFB  16  16   STZ $0000,X
08:DDFE  16  16   STZ $0002,X
08:DE01  16  16   STZ $0027,X       ; Also clear a word at +$27 here.
08:DE04  16  16   STZ $000E,X
08:DE07  16  16   TXA
08:DE08  16  16   CLC
08:DE09  16  16   ADC #$0040
08:DE0C  16  16   TAX
08:DE0D  16  16   CMP #$10D8
08:DE10  16  16   BCC $08:DDFB      ; Advance by $40 and stop before $10D8.
08:DE12  16  16   SEP #$30          ; Return M8/X8.
08:DE14   8   8   RTL
```

### 08:DEE9

Separate $1518 reset, independently gated by one caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DEE9   8   8   REP #$30          ; Force 16-bit operations.
08:DEEB  16  16   LDX #$1518
08:DEEE  16  16   STZ $0000,X       ; Clear +$00, +$02 and +$0E words.
08:DEF1  16  16   STZ $0002,X
08:DEF4  16  16   STZ $000E,X
08:DEF7  16  16   TXA
08:DEF8  16  16   CLC
08:DEF9  16  16   ADC #$0030
08:DEFC  16  16   TAX
08:DEFD  16  16   CMP #$1818
08:DF00  16  16   BCC $08:DEEE      ; Sixteen records with $30 stride stop at $1818.
08:DF02  16  16   SEP #$30          ; Return M8/X8.
08:DF04   8   8   RTL
```

### 08:DF05

Separate $1318 reset used before the shared call.

```asm
; Source    M   X   Instruction       Interpretation
08:DF05   8   8   REP #$30          ; No fall-through into $DF21.
08:DF07  16  16   LDX #$1318
08:DF0A  16  16   STZ $0000,X       ; Clear the same three words as the weapon sweep.
08:DF0D  16  16   STZ $0002,X
08:DF10  16  16   STZ $000E,X
08:DF13  16  16   TXA
08:DF14  16  16   CLC
08:DF15  16  16   ADC #$0040
08:DF18  16  16   TAX
08:DF19  16  16   CMP #$1518
08:DF1C  16  16   BCC $08:DF0A      ; Eight $40-byte records end before $1518.
08:DF1E  16  16   SEP #$30          ; M8/X8 on return.
08:DF20   8   8   RTL
```

### 29:94CA

Capsule $4D, transition to action six.

```asm
; Source    M   X   Instruction       Interpretation
29:94CA   8   8   LDA $0F
29:94CC   8   8   BPL $29:94DB      ; Nonnegative local flags bypass cleanup for this pass.
29:94CE   8   8   LDA #$06
29:94D0   8   8   STA $02           ; Install action six before the call.
29:94D2   8   8   STZ $03
29:94D4   8   8   JSL $08DF21       ; The negative case enters the same sweep as $29:9588.
29:94D8   8   8   JMP $97BF         ; Resume through the local jump without testing the returned flags.
```

### 29:953C

Capsule caller initializes fields separately before its second cleanup.

```asm
; Source    M   X   Instruction       Interpretation
29:953C  16   8   SEP #$20          ; Narrow the accumulator.
29:953E   8   8   LDA #$14
29:9540   8   8   STA $33           ; This +$33 belongs to the capsule. It is distinct from the player weapon selection.
29:9542   8   8   STA $1F63
29:9545   8   8   STA $1F45         ; Write $14 here. The later $08:DF75 clears this value.
29:9548   8   8   STZ $0A0B         ; Select the buster at $0A0B.
29:954B   8   8   STZ $0A30
29:954E   8   8   STZ $0A31
29:9551   8   8   STZ $0A32
29:9554   8   8   STZ $0A33
29:9557   8   8   STZ $0A66         ; Clear $0A66 and $0A67 in the caller.
29:955A   8   8   STZ $0A67
29:955D   8   8   STZ $1F32
29:9560   8   8   STZ $1F64
29:9563   8   8   STZ $1F35
29:9566   8   8   LDA #$04
29:9568   8   8   TRB $0A7D         ; Pre-clear bit two as well.
29:956B   8   8   LDA #$04
29:956D   8   8   STA $1F23
29:9570   8   8   LDA #$03
29:9572   8   8   STA $0A3F         ; Supply the base limit of three before cleanup reloads it.
```

### 29:9575

Capsule $4D, second call on the reward sequence.

```asm
; Source    M   X   Instruction       Interpretation
29:9575   8   8   LDX #$30
29:9577   8   8   LDY #$40
29:9579   8   8   JSL $018000
29:957D   8   8   REP #$10          ; Select 16-bit indices before supplying $0100.
29:957F   8  16   LDY #$0100
29:9582   8  16   JSL $018011
29:9586   8  16   SEP #$10          ; Restore byte indices after the call, M8/X16 at SEP.
29:9588   8   8   JSL $08DF21       ; Reset weapon and effect state for the player.
29:958C   8   8   LDA #$1B          ; Overwrite A and continue the capsule sequence.
29:958E   8   8   JSL $00851E
29:9592   8   8   JSL $08DCDD
29:9596   8   8   STZ $0A46         ; $0A46 is cleared by the caller.
29:9599   8   8   RTS
```

### 2A:C16B

Preserved effect ID $01 still has its own exit conditions.

```asm
; Source    M   X   Instruction       Interpretation
2A:C16B   8   8   LDX $01
2A:C16D   8   8   BNE $2A:C185      ; A nonzero phase skips first-use initialization.
2A:C16F   8   8   INC $01           ; Mark the initial phase complete.
2A:C171   8   8   STZ $18
2A:C173   8   8   LDA #$02
2A:C175   8   8   STA $12
2A:C177   8   8   LDA #$6F
2A:C179   8   8   STA $16
2A:C17B   8   8   STZ $11
2A:C17D   8   8   STZ $10
2A:C17F   8   8   LDA #$00
2A:C181   8   8   JSL $08C690
2A:C185   8   8   LDA $09FF
2A:C188   8   8   AND #$7F
2A:C18A   8   8   BEQ $2A:C193      ; If player status masked by $7F is zero, take the release path.
2A:C18C   8   8   LDA $0A30
2A:C18F   8   8   CMP #$04
2A:C191   8   8   BCS $2A:C19C      ; Otherwise $0A30 >= 4 retains the effect and enters its update. Lower values release it.
2A:C193   8   8   LDA #$01
2A:C195   8   8   TRB $0A7D         ; Release bit zero of the player flags. This differs from the $04 mask in $DF21.
2A:C198   8   8   JML $00DB5C       ; Tail-transfer to clear this effect's local state and flags.
```

### 80:8F7A

Consumer of global $1F32.

```asm
; Source    M   X   Instruction       Interpretation
80:8F7A   8   8   LDA $1F32
80:8F7D   8   8   BPL $80:8F92      ; Zero from the sweep bypasses the high-bit clock.
80:8F7F   8   8   INC $1F32         ; Otherwise increment and retain bit seven.
80:8F82   8   8   LDA #$80
80:8F84   8   8   TSB $1F32
80:8F87   8   8   LDA $1F32
80:8F8A   8   8   AND $1F33
80:8F8D   8   8   BEQ $80:8F92      ; A zero intersection with $1F33 takes the ordinary path.
80:8F8F   8   8   JMP $8FDB         ; Nonzero selects a different update path.
```

### 80:CEAB

Early scan gate. Bank $80 aliases the same LoROM bytes as $00.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; Nonzero $1F35 defers both passes.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero $1F25 selects ordinary weapons.
80:CEB5   8   8   JSR $D0C2         ; Otherwise the restricted weapon pass runs.
80:CEB8   8   8   BRA $80:CEBD      ; Test effects after weapons.
```

### 80:CEBA

Early weapon and effect passes.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Ordinary weapon scan.
80:CEBD   8   8   LDA $1F25
80:CEC0   8   8   BEQ $80:CEC7      ; Recheck $1F25 for the effect pass.
80:CEC2   8   8   JSR $D124         ; Nonzero chooses restricted effects.
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Ordinary early effects.

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Invoke the $0B48 pool.
```

### 80:CEF1

Conditional second chance for the same scans.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; A zero byte bypasses the late scans. The service clears this flag even when called between the two tests.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; Zero $1F25 again chooses ordinary weapons.
80:CEFB   8   8   JSR $D0C2         ; Restricted weapons.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Late weapon and effect passes.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Ordinary weapons if the early pass was deferred and this gate still permits it.
80:CF03   8   8   LDA $1F25
80:CF06   8   8   BEQ $80:CF0D      ; Choose effects using a fresh $1F25 test.
80:CF08   8   8   JSR $D124         ; Nonzero chooses restricted effects.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Ordinary late effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Same effect pool.
```

### 80:D0A0

Ordinary weapon pass confirms range and slot activation.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8
80:D0A5  16   8   TCD               ; Install weapon D.
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Swept slots are skipped.
80:D0AC   8   8   JSR $D0F0
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A change in $1F25 can redirect the remaining scan.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Same stride and exclusive end as $08:DF38.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; An inactive slot is skipped.
80:D0CE   8   8   BPL $80:D0D5      ; Positive status selects redraw logic.
80:D0D0   8   8   JSR $D0FA         ; Negative status can still dispatch directly at $D0FA with A8.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Restricted redraw and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only high bit set permits redraw.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; If $1F25 clears, resume ordinary iteration.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Same weapon range.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Normal weapon dispatch via $F90D.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save positions before logic.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
80:D0FA  16   8   SEP #$20          ; Normal entry reaches this SEP with A16. The restricted path joins with A8.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Reset the redraw bit.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; The local weapon ID selects a word. The sweep never consults it.
```

### 80:D107

Ordinary effect pass confirms the second pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Zero status now skips dispatch.
80:D113   8   8   JSR $D14D         ; A still-active ID $01 can run.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020
80:D11C  16   8   CMP #$0CC8
80:D11F  16   8   BCC $80:D10C      ; Same stride and exclusive bound as $08:DF57.
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Inactive records still skip all work.
80:D130   8   8   BPL $80:D137      ; Positive status can only trigger redraw.
80:D132   8   8   JSR $D14D         ; Negative status dispatches.
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Restricted effect redraw and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Redraw only with bit seven set.
80:D13B   8   8   JSL $00D859
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8
80:D148  16   8   BCC $80:D129      ; Step by $20.
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Effect dispatch, independent of the weapon directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear old redraw flag.
80:D153   8   8   LDA $0A
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; ID $01 uses the second word of $80:F9EA.
```

### 80:FA05

ID $01 effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA05   8   8   JSL $2AC16B       ; M8/X8 with the effect record in D.
80:FA09   8   8   RTS               ; Return to the same-bank scan.
```

## Sources

- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/PlayerWeaponPolicy.cs`
- `XSharp/Engine/NativeBubbleSplash.cs`
- `XSharp/Engine/NativeCrystalHunter.cs`
- `XSharp.Tests/PlayerWeaponPolicyTests.cs`
- `XSharp.Tests/NativeX2CapsuleAcquisitionMachine.cs`
- `docs/parity/native-code/x2/x2-capsule.md`

## Open questions

- Static X2 USA review only. The scans and masks describe memory writes. A surviving ID $01 still depends on its own status, player state and the scheduling gates. No live visibility or frame parity is established.
- NativePauseMenu routes valid selections to TrySelectWeapon. PlayerWeapons.TrySelectWeaponCore and PlayerWeaponPolicy.RemovePreviousPlayerShots retire live or spawning shots owned by the player on a changed selection by default. The opt-in multiple-family setting bypasses that removal. PlayerWeaponPolicyTests covers the policy, without proving the ROM's owner-independent word clears, ID $01 exception or ordering flag.
- NativeX2CapsuleAcquisitionMachine.External at line 131 models $08:DF21 by forcing byte widths and truncating X and Y. It does not run the slot scans, replace the $14 at $1F45 from $29:9545 with zero or recompute X from the weapon selection. Treat the capsule fixture as caller coverage only. The $29:967C clear recorded later in x2-capsule.md is a second write to the same field.
- NativeCrystalHunter checks one outgoing shot and three total actors using live entities. NativeBubbleSplash computes occupied slots from surviving bubbles. Those checks correspond to separate ROM limits and reservations, but leave the exact reset ordering and residual slot bytes unverified.
- The dispatch examples use bank $80 for the $00 LoROM mirror. Short targets stay in their caller's program bank. DB=$06 is the normal data convention. The service does not set it itself. The eight direct call sites are confirmed independently of the dispatch tables.
