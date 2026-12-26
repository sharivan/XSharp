# X1 — Main $3E counts and releases Tombots

On the supported X1 USA image, type 3 ID $3E leads from $80:F96F through $80:FAFD to $87:AF5D. The controller counts other main $3A records, delays opening while two already exist and closes early at two or six according to the argument. Successful allocation passes $0B unchanged to Tombot at X and Y+23. The six state words, script markers and 128-update active interval distinguish this routine from the separately placed Igloo $57 controller. No direct type 3 placement or confirmed producer of $3E appears in the checks described below.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main $3E direct page | +$00 | 1 | Activity byte. Together with phase it forms the word used to find free records and count occupied slots. | `80:D508`, `84:A1D8`, `82:8326`, `82:839A` |
| Main $3E direct page | +$01 | 1 | Even displacement from zero to $0A into six bank $87 words. No range guard is present here. | `87:AF5D`, `82:827F`, `87:B013`, `87:B03F`, `87:B053`, `87:B0C6`, `87:B0D8` |
| Main $3E direct page | +$05 | 2 | Integer X copied to each successful child. The fraction at +$04 is outside this copy. | `80:D548`, `87:B099`, `87:B109`, `87:B146`, `87:B184` |
| Main $3E direct page | +$08 | 2 | Integer Y. Main child offset is +23, initial small $38 offset is +28, final small $38 offset is +8, $2B gets the same Y. | `87:B09E`, `87:B10E`, `87:B14B`, `87:B189` |
| Main $3E direct page | +$0A | 1 | Dispatch ID $3E, temporarily $3A only during the other-record census. | `80:D556`, `87:AFF5`, `87:AFFD`, `87:B062`, `87:B06A`, `84:A1E2` |
| Main $3E direct page | +$0B | 1 | Nonzero sets attribute bit 6. Exactly 2 suppresses the first small $38. Bit 1 chooses active cap six versus two. All bits go to the main child. | `87:AFBF`, `87:AFCB`, `87:B06C`, `87:B0B1` |
| Main $3E direct page | +$0E | 1 | Visibility and interaction flags. Main dispatch clears bit 7 before state execution. | `80:D554`, `87:AF69`, `87:AF99`, `82:839E` |
| Main $3E direct page | +$0F | 1 | Script control. Bit 7 gates opening and closing transitions before each tick. Bit 0 chooses the receiver pair after the state returns. | `87:B032`, `87:B0B9`, `87:B1FA`, `84:8F44` |
| Main $3E direct page | +$11 | 1 | Attribute byte from WRAM. Apply bits 4 and optionally 6 at initialization. Surviving hits mask bits 1 to 3. | `82:829D`, `87:AFB9`, `87:AFC7`, `87:AF8B`, `87:AF93` |
| Main $3E direct page | +$12 | 1 | Display order selector initialized to four. | `87:AFDC` |
| Main $3E direct page | +$13 | 1 | Dwell ticks, decremented only by explicit calls to the advance service. | `84:8F3E`, `84:8EEE` |
| Main $3E direct page | +$14 | 2 | Script cursor. In this family the directory supplies bank $AF, and advance explicitly restores that bank for reads. | `84:8F20`, `84:8EF5`, `84:8F38` |
| Main $3E direct page | +$16 | 1 | Family $8F from the two-byte metadata pair indexed by ID minus one. | `82:828A`, `82:828D`, `84:8F0E` |
| Main $3E direct page | +$20 | 2 | Receiver offset. The post-state check selects DB:$D1AC if flag bit 0 is set, DB:$D1B1 otherwise, overriding tentative state stores. | `87:AFE8`, `87:B01E`, `87:B0E9`, `87:B207`, `87:B211` |
| Main $3E direct page | +$26 | 1 | Contact value initialized to four. | `87:AFD8` |
| Main $3E direct page | +$27 | 1 | Health six. On a reported interaction test only the low seven bits before deciding on death. | `87:AFD4`, `87:AF62`, `87:AF6F`, `87:AF71` |
| Main $3E direct page | +$28 | 1 | Receiver row overwritten with the script low bit before the interaction check. | `82:8283`, `87:B1FE` |
| Main $3E direct page | +$33 | 2 | 16-bit countdown reused for the opening wait, active duration and cooldown. Waiting pauses at the first cap. Active duration ends early at its own cap. | `87:AFE3`, `87:B006`, `87:B00D`, `87:B044`, `87:B04D`, `87:B0CB`, `87:B0D2` |
| Main $3E direct page | +$35 | 1 | Initial attempt delay 16. Later attempts cost 96 eligible visits regardless of allocator outcome. | `87:B017`, `87:B087`, `87:B08D`, `87:B0DC` |
| Main $3E direct page | +$37 | 1 | Saved attribute mask $0E for restoration and for small $38 records. | `87:AFBD`, `87:AF8F`, `87:B119`, `87:B156` |
| Main $3A child at X | +$0B | 1 | Full parameter. Its own initializer consults equality to $80, bit 1 and bit 4. | `87:B0B3`, `83:E454`, `83:E45E`, `83:E479` |
| Small record at X | +$0A | 1 | $38 for initial and death auxiliary requests, $2B for the bounded death loop. | `87:B104`, `87:B141`, `87:B17F` |
| Small record at X | +$0B | 2 | Two separate argument bytes. Initial $38 uses 0,0 and final $38 uses 1,1. $2B uses a selected argument then zero. | `87:B129`, `87:B12E`, `87:B164`, `87:B169`, `87:B1A0`, `87:B1A4` |
| Absolute scratch | $0000 | 1 | After the census the low byte of its first address is reused as a threshold for Y. The code needs only the count at this point. | `84:A1E9`, `87:B076`, `87:B07E`, `87:B082` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F96F` | `FD FA` | `80` | `80:FAFD` | `80:D55A` | Main selector $3E indexes word $F8F3+$7C in program bank $80. |
| `80:FAFE` | `5D AF 87` | encoded | `87:AF5D` | `80:FAFD` | Three-byte actor call in the main bridge. |
| `87:AFA5` | `B1 AF` | `87` | `87:AFB1` | `87:AF5F` | State 0 by byte displacement in bank $87. Initialize. |
| `87:AFA7` | `F3 AF` | `87` | `87:AFF3` | `87:AF5F` | State 2 by byte displacement in bank $87. Count and wait. |
| `87:AFA9` | `32 B0` | `87` | `87:B032` | `87:AF5F` | State 4 by byte displacement in bank $87. Opening marker. |
| `87:AFAB` | `42 B0` | `87` | `87:B042` | `87:AF5F` | State 6 by byte displacement in bank $87. Active attempts. |
| `87:AFAD` | `B9 B0` | `87` | `87:B0B9` | `87:AF5F` | State 8 by byte displacement in bank $87. Closing marker. |
| `87:AFAF` | `C9 B0` | `87` | `87:B0C9` | `87:AF5F` | State 10 by byte displacement in bank $87. Cooldown. |
| `87:AF67` | `FA B1` | `87` | `87:B1FA` | `87:AF66` | Local post-state receiver selection. |
| `87:AF6A` | `43 9B 84` | encoded | `84:9B43` | `87:AF69` | Common interaction service. |
| `87:AF7A` | `6F B1` | `87` | `87:B16F` | `87:AF79` | Local loop for up to six small records. |
| `87:AF7D` | `34 B1` | `87` | `87:B134` | `87:AF7C` | Final small $38. |
| `87:AF80` | `98 83 82` | encoded | `82:8398` | `87:AF7F` | Clear the main header. |
| `87:AFB2` | `7D 82 82` | encoded | `82:827D` | `87:AFB1` | Initialize a main record. |
| `87:AFD0` | `F7 B0` | `87` | `87:B0F7` | `87:AFCF` | Initial small $38. |
| `87:AFF8` | `D0 A1 84` | encoded | `84:A1D0` | `87:AFF7` | Opening wait census. |
| `87:B065` | `D0 A1 84` | encoded | `84:A1D0` | `87:B064` | Active population census. |
| `87:B092` | `21 83 82` | encoded | `82:8321` | `87:B091` | Main child allocator. |
| `87:B0FA` | `D3 82 82` | encoded | `82:82D3` | `87:B0F9` | Small allocator for $38. |
| `87:B137` | `D3 82 82` | encoded | `82:82D3` | `87:B136` | Death's small $38 allocator. |
| `87:B175` | `D3 82 82` | encoded | `82:82D3` | `87:B174` | Small $2B allocator. |
| `87:B025` | `07 8F 84` | encoded | `84:8F07` | `87:B024` | Start opening script. |
| `87:B037` | `EA 8E 84` | encoded | `84:8EEA` | `87:B036` | Consume a nonterminal opening tick. |
| `AF:A1AD` | `15 DE AF` | encoded | `AF:DE15` | `84:8F1C` | Directory family $8F. Low word read here, bank byte at $84:8F24. |
| `80:F967` | `E9 FA` | `80` | `80:FAE9` | `80:D55A` | Main $3A word at $F8F3+$74. |
| `80:FAEA` | `04 E4 83` | encoded | `83:E404` | `80:FAE9` | Long call to Tombot. |
| `83:E444` | `50 E4` | `83` | `83:E450` | `83:E406` | First bank $83 state word. |
| `88:C44C` | `D3 82 82` | encoded | `82:82D3` | `88:C44B` | Small pool source of the unrelated $3E. |
| `80:F44B` | `81 F5` | `80` | `80:F581` | `80:D36F` | Small $3E word at $F3CF+$7C. |
| `80:F582` | `44 EB 88` | encoded | `88:EB44` | `80:F581` | Small $3E reaches a separate bank $88 entry. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Filtered main pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Normal main pass. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Direct entry to the common ID selection. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Normal record preparation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup data-bank baseline.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Set DB to $86. This supports the absolute metadata and receiver addresses, independent of the dispatch program bank.
```

### 80:D267

Select the main pool update mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero $1F15 selects the normal pass.
80:D26C   8   8   JSR $D51D         ; Otherwise use the sign-filtered pass.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Normal main pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Walk active main slots before the subsequent small-pool call.
```

### 80:D51D

Alternate main pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538
80:D529   8   8   BPL $80:D530      ; Only negative activity reaches the handler here.
80:D52B   8   8   JSR $D550         ; Enter the common dispatch at SEP #$20 without copying the coordinates.
80:D52E   8   8   BRA $80:D538
```

### 80:D530

Alternate pass for positive activity and common step.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538
80:D534   8   8   JSL $82808F       ; Only the visibility path for a negative +$0E. The state does not run.
80:D538   8   8   REP #$21
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040
80:D53E  16   8   CMP #$1228        ; Same upper bound and stride as the normal pass.
80:D541  16   8   BCC $80:D522
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:D500

Main loop sets D for each of fifteen 64-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; The current record becomes direct page. SEP #$30 then forces byte accumulator and indices.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Dispatch only for a nonzero +$00 byte.
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Ascending order matters if a later slot is allocated on this pass.
80:D515  16   8   CMP #$1228        ; $1228 is excluded. The last candidate is $11E8.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Stage main record coordinates and tail-dispatch the local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous integer X at +$22, then Y at +$24.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E before calling the actor.
80:D556   8   8   LDA $0A           ; $3E doubles to $7C.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read a word from the program bank at $80:F8F3+$7C. No data bank override applies.
```

### 80:FAFD

Main $3E bridge with M8/X8 inherited from dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:FAFD   8   8   JSL $87AF5D       ; Long call crosses into bank $87.
80:FB01   8   8   RTS               ; Return via the stack entry made by $80:D50C or $80:D52B.
```

### 87:AF5D

Run the indexed state before body interaction, damage and removal.

```asm
; Source    M   X   Instruction       Interpretation
87:AF5D   8   8   LDX $01           ; Use the even state byte directly as a byte displacement, without doubling.
87:AF5F   8   8   JSR ($AFA5,X)     ; Program bank $87 holds six observed words. The state routines use RTS.
87:AF62   8   8   LDA $27
87:AF64   8   8   BEQ $87:AF99      ; Zero entering the check skips body interactions and goes to the visibility service.
87:AF66   8   8   JSR $B1FA         ; Select the receiver pair from the current script flags, including state changes this visit.
87:AF69   8   8   JSL $849B43       ; Shared weapon interaction tests remaining health, +$30 and +$0E.
87:AF6D   8   8   BEQ $87:AF8F      ; Zero result restores saved attribute bits.
87:AF6F   8   8   LDA $27
87:AF71   8   8   AND #$7F
87:AF73   8   8   BNE $87:AF87      ; A nonzero low-seven-bit health result takes the surviving-hit branch.
87:AF75   8   8   JSL $84A4AB       ; Death calls the common effect, then tries six small $2B records and one $38.
87:AF79   8   8   JSR $B16F
87:AF7C   8   8   JSR $B134
87:AF7F   8   8   JSL $828398       ; Clear activity, state and flag words. The death path bypasses normal contact and visibility.
87:AF83   8   8   SEP #$10
87:AF85   8   8   BRA $87:AFA4
```

### 87:AF87

Surviving-hit attribute change.

```asm
; Source    M   X   Instruction       Interpretation
87:AF87   8   8   LDA #$F1
87:AF89   8   8   AND $11
87:AF8B   8   8   STA $11           ; Clear bits 1 to 3 while preserving the other bits.
87:AF8D   8   8   BRA $87:AF95
```

### 87:AF8F

Ordinary interaction tail.

```asm
; Source    M   X   Instruction       Interpretation
87:AF8F   8   8   LDA $37
87:AF91   8   8   ORA $11
87:AF93   8   8   STA $11           ; OR saved bits into current attributes.
87:AF95   8   8   JSL $849B03       ; Shared contact check precedes the visibility update.
87:AF99   8   8   JSL $8280B4       ; Camera-relative bounds service also receives the initial zero-health path.
87:AF9D   8   8   JMP $AFA4         ; Skip the separate clear call at $87:AFA0.
```

### 87:AFA4

Return to the bank $80 bridge.

```asm
; Source    M   X   Instruction       Interpretation
87:AFA4   8   8   RTL               ; Long return. The words at $AFA5 are dispatch data.
```

### 87:AFB1

State 0 initializes the generator.

```asm
; Source    M   X   Instruction       Interpretation
87:AFB1   8   8   JSL $82827D       ; Common main initialization installs phase 2 and looks up the script family.
87:AFB5   8   8   LDA $11
87:AFB7   8   8   ORA #$10
87:AFB9   8   8   STA $11
87:AFBB   8   8   AND #$0E
87:AFBD   8   8   STA $37           ; Preserve bits 1 to 3 after setting bit 4.
87:AFBF   8   8   LDA $0B
87:AFC1   8   8   BEQ $87:AFC9      ; Any nonzero parameter sets bit 6. Zero leaves the loaded attributes alone.
87:AFC3   8   8   LDA $11
87:AFC5   8   8   ORA #$40
87:AFC7   8   8   STA $11
87:AFC9   8   8   LDA $0B
87:AFCB   8   8   CMP #$02
87:AFCD   8   8   BEQ $87:AFD2      ; Only exact value 2 suppresses the initial $38 request.
87:AFCF   8   8   JSR $B0F7
87:AFD2   8   8   LDA #$06
87:AFD4   8   8   STA $27           ; Start with six health, contact value four and +$12 set to four.
87:AFD6   8   8   LDA #$04
87:AFD8   8   8   STA $26
87:AFDA   8   8   LDA #$04
87:AFDC   8   8   STA $12
87:AFDE   8   8   REP #$20
87:AFE0  16   8   LDA #$003C
87:AFE3  16   8   STA $33           ; Initial delay is 60 eligible updates, a word.
87:AFE5  16   8   LDA #$D1AC
87:AFE8  16   8   STA $20           ; Tentative receiver offset, subject to replacement by the same visit's body check.
87:AFEA  16   8   SEP #$20
87:AFEC   8   8   LDA #$00
87:AFEE   8   8   JSL $848F07       ; Start selector 0.
87:AFF2   8   8   RTS
```

### 87:AFF3

State 2 holds the opening countdown whenever two other Tombots exist.

```asm
; Source    M   X   Instruction       Interpretation
87:AFF3   8   8   LDA #$3A
87:AFF5   8   8   STA $0A           ; Substitute $3A as the key for the shared scan.
87:AFF7   8   8   JSL $84A1D0       ; Y returns twice the number of other matching slots.
87:AFFB   8   8   LDA #$3E
87:AFFD   8   8   STA $0A           ; Restore this actor's ID before any branch.
87:AFFF   8   8   TYA
87:B000   8   8   CMP #$04
87:B002   8   8   BPL $87:B02B      ; Y ranges from zero through 28. For Y >= 4 skip the word decrement but still clock the script.
87:B004   8   8   REP #$20
87:B006  16   8   DEC $33           ; Only eligible visits consume the wait.
87:B008  16   8   BNE $87:B02B
87:B00A  16   8   LDA #$0080
87:B00D  16   8   STA $33           ; Preload 128 for phase 6. Phase 4 leaves this word alone.
87:B00F  16   8   SEP #$20
87:B011   8   8   LDA #$04
87:B013   8   8   STA $01           ; Set phase 4 and the first-attempt delay of 16.
87:B015   8   8   LDA #$10
87:B017   8   8   STA $35
87:B019   8   8   REP #$20
87:B01B  16   8   LDA #$D1B1
87:B01E  16   8   STA $20
87:B020  16   8   SEP #$20
87:B022   8   8   LDA #$01
87:B024   8   8   JSL $848F07       ; Load selector 1 immediately and skip the tick.
87:B028   8   8   JMP $B031
```

### 87:B02B

Common wait tick.

```asm
; Source    M   X   Instruction       Interpretation
87:B02B  16   8   SEP #$20          ; Normalize M8 for both the M8 population branch and the M16 timer branch.
87:B02D   8   8   JSL $848EEA       ; Advance selector 0.
87:B031   8   8   RTS
```

### 87:B032

State 4 observes the current selector 1 flag before advancing.

```asm
; Source    M   X   Instruction       Interpretation
87:B032   8   8   LDA $0F
87:B034   8   8   BMI $87:B03D      ; Bit 7 selects the transition instead of another tick.
87:B036   8   8   JSL $848EEA       ; Three nonterminal dwell counts of 8, 8 and 4 precede the terminal marker.
87:B03A   8   8   JMP $B041
```

### 87:B03D

Finish opening.

```asm
; Source    M   X   Instruction       Interpretation
87:B03D   8   8   LDA #$06
87:B03F   8   8   STA $01           ; Visit 21 selects phase 6. Its countdown starts on the next dispatch.
87:B041   8   8   RTS
```

### 87:B042

State 6 tests duration first. Reaching the population limit also takes the close path.

```asm
; Source    M   X   Instruction       Interpretation
87:B042   8   8   REP #$20
87:B044  16   8   DEC $33           ; Word decrement precedes both the count and the attempt timer.
87:B046  16   8   BNE $87:B05E      ; A nonzero result proceeds to the population scan.
87:B048  16   8   REP #$20          ; Also reached from $B085 with M8. Force M16 on both paths.
87:B04A  16   8   LDA #$0080
87:B04D  16   8   STA $33           ; Set cooldown to 128 before entering phase 8.
87:B04F  16   8   SEP #$20
87:B051   8   8   LDA #$08
87:B053   8   8   STA $01
87:B055   8   8   LDA #$02
87:B057   8   8   JSL $848F07       ; Load selector 2. No attempt occurs on the closing visit.
87:B05B   8   8   JMP $B0B6
```

### 87:B05E

State 6 repeats the global census under the temporary $3A ID.

```asm
; Source    M   X   Instruction       Interpretation
87:B05E  16   8   SEP #$20
87:B060   8   8   LDA #$3A
87:B062   8   8   STA $0A
87:B064   8   8   JSL $84A1D0       ; Count all other active main Tombots regardless of parent or parameter.
87:B068   8   8   LDA #$3E
87:B06A   8   8   STA $0A           ; Restore $3E. This write does not create a generator.
87:B06C   8   8   LDA $0B
87:B06E   8   8   AND #$02          ; Use only argument bit 1.
87:B070   8   8   CMP #$02
87:B072   8   8   BNE $87:B07C
87:B074   8   8   LDA #$0C
87:B076   8   8   STA $0000         ; Set scratch threshold to 12 bytes for six records.
87:B079   8   8   JMP $B081
```

### 87:B07C

Apply the cap and consume a due attempt before requesting the main slot.

```asm
; Source    M   X   Instruction       Interpretation
87:B07C   8   8   LDA #$04
87:B07E   8   8   STA $0000         ; Default threshold of four bytes means two records.
87:B081   8   8   TYA
87:B082   8   8   CMP $0000
87:B085   8   8   BPL $87:B048      ; At or above the threshold, close immediately even if the attempt timer is due.
87:B087   8   8   DEC $35           ; Count only nonterminal, below-limit visits.
87:B089   8   8   BNE $87:B0B6
87:B08B   8   8   LDA #$60
87:B08D   8   8   STA $35           ; Reload 96 before allocation. With no earlier cap, attempts fall on active visits 16 and 112.
87:B08F   8   8   SEP #$20
87:B091   8   8   JSL $828321       ; First free main slot returned in 16-bit X, M8 and Z set on success.
```

### 87:B095

Initialize the detached main child or drop a failed attempt.

```asm
; Source    M   X   Instruction       Interpretation
87:B095   8  16   BNE $87:B0B6      ; No slot leaves the reloaded countdown intact.
87:B097   8  16   REP #$20
87:B099  16  16   LDA $05
87:B09B  16  16   STA $0005,X       ; Copy integer X only.
87:B09E  16  16   LDA $08
87:B0A0  16  16   CLC
87:B0A1  16  16   ADC #$0017
87:B0A4  16  16   STA $0008,X       ; Add 23 to the integer Y word. No fractional bytes are copied.
87:B0A7  16  16   SEP #$20
87:B0A9   8  16   LDA #$3A
87:B0AB   8  16   STA $000A,X       ; Select main $3A and increment the empty slot's activity byte.
87:B0AE   8  16   INC $0000,X
87:B0B1   8  16   LDA $0B
87:B0B3   8  16   STA $000B,X       ; Copy the full parameter. No parent address is written.
87:B0B6   8  16   SEP #$30          ; Also reached before allocation with X8. Restore byte widths on every exit.
87:B0B8   8   8   RTS
```

### 87:B0B9

State 8 tests selector 2 before ticking.

```asm
; Source    M   X   Instruction       Interpretation
87:B0B9   8   8   LDA $0F
87:B0BB   8   8   BMI $87:B0C4      ; Bit 7 ends closing. Nonterminal durations 72 and 8 precede the test that succeeds.
87:B0BD   8   8   JSL $848EEA
87:B0C1   8   8   JMP $B0C8
```

### 87:B0C4

Enter cooldown.

```asm
; Source    M   X   Instruction       Interpretation
87:B0C4   8   8   LDA #$0A
87:B0C6   8   8   STA $01           ; Select phase $0A on visit 81. The duration word remains untouched.
87:B0C8   8   8   RTS
```

### 87:B0C9

State $0A counts down and rearms the next opening.

```asm
; Source    M   X   Instruction       Interpretation
87:B0C9   8   8   REP #$20
87:B0CB  16   8   DEC $33           ; Consume the word initialized on entry to closing.
87:B0CD  16   8   BNE $87:B0F0
87:B0CF  16   8   LDA #$0040
87:B0D2  16   8   STA $33           ; Subsequent waits require 64 eligible visits instead of the initial 60.
87:B0D4  16   8   SEP #$20
87:B0D6   8   8   LDA #$02
87:B0D8   8   8   STA $01           ; Return to phase 2 and reset +$35 to 16.
87:B0DA   8   8   LDA #$10
87:B0DC   8   8   STA $35
87:B0DE   8   8   LDA #$00
87:B0E0   8   8   JSL $848F07       ; Restart selector 0. Its flag controls the effective receiver after RTS.
87:B0E4   8   8   REP #$20
87:B0E6  16   8   LDA #$D1AC
87:B0E9  16   8   STA $20
87:B0EB  16   8   SEP #$20
87:B0ED   8   8   JMP $B0F6
```

### 87:B0F0

Cooldown tick for nonzero residual duration.

```asm
; Source    M   X   Instruction       Interpretation
87:B0F0  16   8   SEP #$20
87:B0F2   8   8   JSL $848EEA       ; Clock selector 2 until the reset visit.
87:B0F6   8   8   RTS
```

### 87:B0F7

Optional initial small $38.

```asm
; Source    M   X   Instruction       Interpretation
87:B0F7   8   8   REP #$10
87:B0F9   8  16   JSL $8282D3       ; Allocate a 32-byte record. Failure skips just this request.
87:B0FD   8  16   BNE $87:B131
87:B0FF   8  16   INC $0000,X
87:B102   8  16   LDA #$38
87:B104   8  16   STA $000A,X       ; Small selector $38 is independent of the main ID space.
87:B107   8  16   REP #$20
87:B109  16  16   LDA $05
87:B10B  16  16   STA $0005,X
87:B10E  16  16   LDA $08
87:B110  16  16   CLC
87:B111  16  16   ADC #$001C
87:B114  16  16   STA $0008,X       ; Set X unchanged and integer Y+28.
87:B117  16  16   SEP #$20
87:B119   8  16   LDA $37
87:B11B   8  16   ORA $11
87:B11D   8  16   AND #$EF
87:B11F   8  16   STA $0011,X       ; Combine saved and current attributes and clear bit 4.
87:B122   8  16   LDA #$00
87:B124   8  16   STA $0002,X
87:B127   8  16   LDA #$00
87:B129   8  16   STA $000B,X
87:B12C   8  16   LDA #$00
87:B12E   8  16   STA $000C,X       ; Set +$02, +$0B and +$0C to zero.
87:B131   8  16   SEP #$10
87:B133   8   8   RTS
```

### 87:B134

Death's small $38 request.

```asm
; Source    M   X   Instruction       Interpretation
87:B134   8   8   REP #$10
87:B136   8  16   JSL $8282D3
87:B13A   8  16   BNE $87:B16C      ; Failure still permits main cleanup.
87:B13C   8  16   INC $0000,X
87:B13F   8  16   LDA #$38
87:B141   8  16   STA $000A,X
87:B144   8  16   REP #$20
87:B146  16  16   LDA $05
87:B148  16  16   STA $0005,X
87:B14B  16  16   LDA $08
87:B14D  16  16   CLC
87:B14E  16  16   ADC #$0008
87:B151  16  16   STA $0008,X       ; X unchanged and Y+8.
87:B154  16  16   SEP #$20
87:B156   8  16   LDA $37
87:B158   8  16   ORA $11
87:B15A   8  16   STA $0011,X       ; Retain bit 4 when combining attributes.
87:B15D   8  16   LDA #$00
87:B15F   8  16   STA $0002,X
87:B162   8  16   LDA #$01
87:B164   8  16   STA $000B,X
87:B167   8  16   LDA #$01
87:B169   8  16   STA $000C,X       ; +$02 is zero, +$0B and +$0C are one.
87:B16C   8  16   SEP #$10
87:B16E   8   8   RTS
```

### 87:B16F

Bounded death requests for small $2B.

```asm
; Source    M   X   Instruction       Interpretation
87:B16F   8   8   REP #$10
87:B171   8  16   LDY #$0006        ; Use a 16-bit loop count of six.
87:B174   8  16   JSL $8282D3
87:B178   8  16   BNE $87:B1AA      ; First allocation failure ends the loop.
87:B17A   8  16   INC $0000,X
87:B17D   8  16   LDA #$2B
87:B17F   8  16   STA $000A,X       ; Initialize the small selector and copy integer X and Y.
87:B182   8  16   REP #$20
87:B184  16  16   LDA $05
87:B186  16  16   STA $0005,X
87:B189  16  16   LDA $08
87:B18B  16  16   STA $0008,X
87:B18E  16  16   SEP #$20
87:B190   8  16   PHY               ; Save the iteration counter across random selection.
87:B191   8  16   JSL $849086
87:B195   8  16   REP #$20
87:B197  16  16   AND #$0003
87:B19A  16  16   TAY
87:B19B  16  16   SEP #$20
87:B19D   8  16   LDA $D1B6,Y       ; Use a two-bit index in the four-byte argument table at DB:$D1B6.
87:B1A0   8  16   STA $000B,X
87:B1A3   8  16   PLY
87:B1A4   8  16   STZ $000C,X       ; Clear the secondary argument before decrementing the restored count.
87:B1A7   8  16   DEY
87:B1A8   8  16   BNE $87:B174
87:B1AA   8  16   SEP #$10
87:B1AC   8   8   RTS
```

### 87:B1FA

Select the active body pair on every nonzero-health visit.

```asm
; Source    M   X   Instruction       Interpretation
87:B1FA   8   8   LDA $0F
87:B1FC   8   8   AND #$01
87:B1FE   8   8   STA $28           ; Set the receiver row to the low bit of the current script flags.
87:B200   8   8   BEQ $87:B20C
87:B202   8   8   REP #$20
87:B204  16   8   LDA #$D1AC
87:B207  16   8   STA $20           ; Row one sets +$20 to $D1AC.
87:B209  16   8   JMP $B213
```

### 87:B20C

Alternative pair and common exit.

```asm
; Source    M   X   Instruction       Interpretation
87:B20C   8   8   REP #$20
87:B20E  16   8   LDA #$D1B1
87:B211  16   8   STA $20           ; Row zero sets +$20 to $D1B1.
87:B213  16   8   SEP #$20          ; Both paths restore the byte accumulator.
87:B215   8   8   RTS
```

### 84:A1D0

The census returns a byte displacement in Y.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X       ; Use the full header word as the occupied test. The actor dispatch itself tests just the low byte.
84:A1DB  16  16   BEQ $84:A1F7
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare each candidate's byte ID to the current direct-page ID.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write the matching address as a word before testing self.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; On the caller's address leave Y unchanged. This provisional list entry may be overwritten.
84:A1F5  16  16   INY               ; Two increments per counted slot, up to 14 others.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228        ; Walk $0E68 through $11E8 by $40. Restore both byte widths on return.
84:A200  16  16   BCC $84:A1D8
84:A202  16  16   SEP #$30
84:A204   8   8   RTL
```

### 82:8321

Main allocation scan.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; First zero word reaches the shared success return with X16.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Exhaustion at $1228 returns A=1 with Z clear.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01
82:833A   8  16   RTL
```

### 82:82D3

Small allocation scan for the two auxiliary selectors.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928        ; 31 slots of $20 bytes start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Take the same success return as the main allocator.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Exclusive end is $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Force byte A and Z while keeping the 16-bit address in X.
82:833D   8  16   RTL
```

### 82:827D

Main setup and index into the two-byte ID metadata.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Initial phase 2.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Default receiver row 3 will be replaced in the parent.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Index is ($3E-1)*2=$7A. Under DB=$86 the first byte at $86:A65E is $8F.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; Second byte $88 selects the entries at $7F:8288 and $7F:8388.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Install attributes before the caller changes them.
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:8F07

Script selector, directory and installation of timing and control flags.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; The family byte indexes three-byte directory records.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Family $8F uses the low word at $AF:A1AD.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Load the third directory byte as the data bank.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; The selector indexes relative words based at $AF:DE15. Selectors 0, 1 and 2 resolve to $DE23, $DE28 and $DE36.
84:8F36  16  16   ADC $14
84:8F38  16  16   STA $14           ; Common entry from advance with M16. Store the new offset.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load dwell byte.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install flags immediately. The parent checks both the sign and low bit.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore the incoming widths after restoring DB.
```

### 84:8F51

Selector and advance return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both callers here enter with byte A and indices.
```

### 84:8EEA

Advance the dwell counter by one tick.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13
84:8EF0   8   8   BNE $84:8F4F      ; When time remains, return through $8F4F preserving the flags byte.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Move three bytes to the next record.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; For a nonterminal entry read the next one directly.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Terminal entries use a relative loop word at the next address. Here the displacement is -3.
84:8F05  16   8   BRA $84:8F38
```

### 82:8398

Final clear after death requests.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear +$00 and +$01 as a word, followed by +$02/+03 and +$0E/+0F.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 80:FAE9

Main $3A bridge dispatches the newly allocated actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE9   8   8   JSL $83E404       ; The child lands at the Tombot entry documented in XSharp.
80:FAED   8   8   RTS
```

### 83:E404

Tombot's own table is in program bank $83.

```asm
; Source    M   X   Instruction       Interpretation
83:E404   8   8   LDX $01
83:E406   8   8   JSR ($E444,X)     ; The allocator required a zero header before +$00 was incremented. Initial +$01 is zero.
```

### 83:E450

First child tests of the inherited parameter.

```asm
; Source    M   X   Instruction       Interpretation
83:E450   8   8   JSL $82827D
83:E454   8   8   LDA $0B
83:E456   8   8   CMP #$80          ; Exact value $80 also clears the child Y high byte.
83:E458   8   8   BNE $83:E45C
83:E45A   8   8   STZ $09
83:E45C   8   8   LDA $0B
83:E45E   8   8   AND #$02          ; Bit 1 skips the child attribute OR when set.
83:E460   8   8   CMP #$02
83:E462   8   8   BEQ $83:E471
83:E464   8   8   LDA $11
83:E466   8   8   ORA #$10
83:E468   8   8   STA $11
83:E46A   8   8   AND #$0E
83:E46C   8   8   STA $33           ; Child +$33 here holds attribute bits. Parent +$33 is a timer.
83:E46E   8   8   JMP $E477
```

### 83:E471

Child saves the alternate attributes.

```asm
; Source    M   X   Instruction       Interpretation
83:E471   8   8   LDA $11
83:E473   8   8   AND #$0E
83:E475   8   8   STA $33           ; Save bits 1 to 3 even with argument bit 1 set.
83:E477   8   8   LDA $0B
83:E479   8   8   AND #$10          ; The next branch also consults argument bit 4.
83:E47B   8   8   BEQ $83:E49A
```

### 88:C44B

A potential $3E writer actually requests a small slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C44B   8   8   JSL $8282D3       ; JSL returns X16 into the $1928 pool.
```

### 88:C44F

Small ID $3E producer excluded from the main census.

```asm
; Source    M   X   Instruction       Interpretation
88:C44F   8  16   BNE $88:C488
88:C451   8  16   INC $0000,X
88:C454   8  16   LDA #$3E
88:C456   8  16   STA $000A,X       ; Store $3E in this small record. The following store saves X in the producer.
88:C459   8  16   STX $0C
```

### 80:D36B

Small pool selects a different word table.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Offset $7C here indexes $80:F44B.
```

### 80:F581

Small $3E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F581   8   8   JSL $88EB44       ; Absolute long operand targets $88:EB44.
80:F585   8   8   RTS
```

### 88:EB44

Distinct small $3E controller.

```asm
; Source    M   X   Instruction       Interpretation
88:EB44   8   8   LDX $01
88:EB46   8   8   JMP ($EB49,X)     ; Separate program-bank table at $88:EB49.
```

## Sources

- `docs/enemies/native/igloo-spawner-controller.md`
- `docs/enemies/native/tombot-controller.md`
- `XSharpShared/Engine/Enemies/X1/X1IglooSpawnerControl.cs`
- `XSharpShared/Engine/Enemies/X1/X1TombotControl.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`

## Open questions

- Static review of X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No type 3 $3E in 1,147 event tuples. Stage $08 has $3A at indices 63, 64, 67 and 68 and $57 at 62, 65 and 70. Those separate placements do not establish a $3E placement.
- Only $80:FAFD matches a direct long call to this entry. No direct long jump or bank $87 near call or jump to it was located. At all 62 byte matches for a long call to $82:8321, the first indexed +$0A store in the next 151 bytes had a preceding immediate other than $3E. The explicit small-pool writer at $88:C454 and the two self-restores are accounted for. This signature search cannot exclude computed IDs, alternate allocation or indirect entry.
- Timing uses uninterrupted controller visits after initialization with the observed $86 data bank, no early limit and no removal. Opening and closing take 21 and 81 visits including marker recognition. Attempts fall on visits 97 and 193. The first return to state 2 is at 418 and a later full cycle takes 422. Slot order, visibility, allocation failure, continued child occupancy and alternate passes can change observed play.
- No live execution, canonical actor name, full receiver damage matrix or downstream effect interpretation is established. HunterBaseStudio event editing separates category, ObjectId and SubId. Preserve that distinction and the independent XSharp Igloo timing when indexing the evidence.
