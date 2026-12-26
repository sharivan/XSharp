# X1 — Scene $23 and its four-location progress sequence

X1 USA v1.0 has no family 1 placement for $3D in the thirteen stage lists at $85:82C2. The scene sets $1F7A to $23 and runs its own full $1928 scan. Scene step zero requests a script with selector $8F and attempts one allocation. The sole exact LDA #$3D then STA $000A,X is at $80:A959, and the sole exact JSL to $80:A961 is the bridge at $80:F57C. The controller visits four integer locations as script progress advances from 7 to 11. Each location also waits for local marker changes. The last marker schedules release and still permits a final submission attempt. In an importer, preserve this as a runtime sequence. The separate type 3 event $3D in stage 7 at index 31 belongs to the object route that BaseEngine maps to BKElevator.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F17 | 1 | On the main update path zero selects the regular scan and nonzero selects the status-sensitive scan. | `80:D293`, `80:D296` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$00 | 1 | Positive activation from the allocator. The scene uses the full scan, which runs this sign. | `80:A956`, `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$01 | 1 | Even phase offsets zero, two and four for initialization, sequence and release. | `80:A961`, `80:A96E`, `80:AB4D`, `82:839A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$02 | 1 | Even sequence offset zero through eight. A nonzero value enables submission after a step returns. | `80:A983`, `80:A988`, `80:A9A3`, `80:AA09`, `80:AA75`, `80:AAE1`, `82:839C` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$03 | 1 | Nested location step. Zero tests the opening marker, two checks progress, four tests the closing marker. | `80:A9C0`, `80:A9D1`, `80:A9F6`, `80:AA0B`, `80:AA2C`, `80:AA77`, `80:AA98`, `80:AAE3`, `80:AB04` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$05 | 2 | Integer X at the four locations is 328, 328, 296 and 350. | `80:A9AA`, `80:AA12`, `80:AA7E`, `80:AAEA` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$08 | 2 | Integer Y is 42, 86, 108 and 170 respectively. | `80:A9AF`, `80:AA17`, `80:AA83`, `80:AAEF` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0A | 1 | Local ID $3D, used as a doubled byte index into $80:F3CF. | `80:A95B`, `80:D36B`, `80:D392` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0E | 1 | Submission marker. A full update clears bit 7 first. Positive records on the restricted pass can reuse this bit. | `80:D369`, `80:D390`, `80:D39B`, `82:80DD` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0F | 1 | Script marker. Bit 7 takes priority over bit 6 in the opening substep. Closing checks bit 7 alone. | `84:8F44`, `80:A9CB`, `80:A9DA`, `80:AA03`, `80:AA37`, `80:AA6F`, `80:AAA3`, `80:AADB`, `80:AB0F`, `80:AB47` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$11 | 1 | Initial attribute from long WRAM address $7F839C. | `80:A976`, `80:A97A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$12 | 1 | Zero queue offset. Capacity is checked separately from the marker. | `80:A97C`, `82:80E1`, `82:8110` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$13 | 1 | Common script duration decremented only when the script tick runs. | `84:8EEE`, `84:8F3E` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$14 | 2 | Current script record offset used by the common service. | `84:8F38`, `84:8F3C`, `84:8F42` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$16 | 1 | Script family byte $A9, independent of location and selector. | `80:A980` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$18 | 1 | Runtime byte copied from $7F829C. | `80:A970`, `80:A974` |
| Surrounding scene at D=$0E68 | +$01 | 1 | Primary scene phase. The active phase scans small records after its own action. | `80:A655`, `80:A670`, `80:A738` |
| Surrounding scene at D=$0E68 | +$02 | 1 | Independent scene step. The allocation attempt has already set $16 before checking capacity. | `80:A729`, `80:A763`, `80:A777` |
| Surrounding scene at D=$0E68 | +$35 | 1 | Completion byte checked at the end of each scene iteration. | `80:A65A`, `80:A91B` |
| Low WRAM | $1F3C | 1 | Script progress, cleared on initialization and termination. Exact values 7 through 11 gate the child steps. A handler can wait indefinitely if its equality is missed. | `80:E6EF`, `80:E83F`, `80:E98B`, `80:A99A`, `80:A9ED`, `80:AA59`, `80:AAC5`, `80:AB31` |
| Low WRAM | $1F32 | 1 | Saved selector. The low six bits choose the two-byte script offset. | `80:E9F4`, `80:E6D3`, `80:E6D6` |
| Script worker direct page | +$68 | 2 | Word stream offset. A temporary data bank $84 supplies the bank during each indexed byte read. | `80:E6E0`, `80:E998` |
| Low WRAM | $1E4D | 2 | Camera X initialized to 256. The scene step at progress nine decrements this by eight toward 128. | `80:A6B1`, `80:A71B`, `80:A819`, `80:A81F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Run the restricted $1928 scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Run the full $1928 scan. |
| `80:F449` | `7C F5` | `80` | `80:F57C` | `80:D36F` | ID $3D uses $80:F3CF + $7A. This is a two-byte program-bank address. |
| `80:F449` | `7C F5` | `80` | `80:F57C` | `80:D396` | ID $3D uses $80:F3CF + $7A. This is a two-byte program-bank address. |
| `80:F57D` | `61 A9 80` | encoded | `80:A961` | `80:F57C` | Three-byte JSL operand enters the assigned routine. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Refresh a marked positive-status slot without entering its controller. |
| `80:A66A` | `19 A7` | `80` | `80:A719` | `80:A657` | Scene phase $02. |
| `80:A745` | `61 A7` | `80` | `80:A761` | `80:A72B` | Scene step zero requests the child. |
| `80:A75B` | `6E A7` | `80` | `80:A76E` | `80:A72B` | Scene step $16 waits for progress two. |
| `80:A74B` | `08 A8` | `80` | `80:A808` | `80:A72B` | Scene step $06 updates camera X at progress nine. |
| `80:A65F` | `46 A9` | `80` | `80:A946` | `80:A65E` | Wait between scene updates. |
| `80:A743` | `31 A9` | `80` | `80:A931` | `80:A742` | Scan after the scene step. |
| `80:A768` | `EE E9 80` | encoded | `80:E9EE` | `80:A767` | Launch the shared script. |
| `80:A76C` | `50 A9` | `80` | `80:A950` | `80:A76B` | Attempt allocation once at this step. |
| `80:A934` | `5B D3` | `80` | `80:D35B` | `80:A933` | Run the full small-object scan. |
| `80:EA16` | `3B 81` | `80` | `80:813B` | `80:EA15` | Pass the worker entry to the scheduler. |
| `80:E700` | `94 E9` | `80` | `80:E994` | `80:E6FF` | Read the next script byte. |
| `80:E707` | `C3 E7` | `80` | `80:E7C3` | `80:E706` | Handle a high-bit command. |
| `80:E992` | `FF E6` | `80` | `80:E6FF` | `80:E991` | Resume stream consumption. |
| `80:E7E2` | `8B E9` | `80` | `80:E98B` | `80:E7CB` | Command nibble $0A under the high-bit and clear-bit-6 conditions. |
| `80:A951` | `D3 82 82` | encoded | `82:82D3` | `80:A950` | Search the $1928 pool for a free two-byte header. |
| `80:A966` | `6C A9` | `80` | `80:A96C` | `80:A963` | Phase $00. Initialize the slot. |
| `80:A968` | `83 A9` | `80` | `80:A983` | `80:A963` | Phase $02. Wait or advance the sequence. |
| `80:A96A` | `54 AB` | `80` | `80:AB54` | `80:A963` | Phase $04. Free the slot. |
| `80:A990` | `9A A9` | `80` | `80:A99A` | `80:A985` | Step $00. Wait for $1F3C = 7. |
| `80:A992` | `C0 A9` | `80` | `80:A9C0` | `80:A985` | Step $02. First location, wait for 8. |
| `80:A994` | `2C AA` | `80` | `80:AA2C` | `80:A985` | Step $04. Second location, wait for 9. |
| `80:A996` | `98 AA` | `80` | `80:AA98` | `80:A985` | Step $06. Third location, wait for 10. |
| `80:A998` | `04 AB` | `80` | `80:AB04` | `80:A985` | Step $08. Fourth location, wait for 11. |
| `80:A98D` | `B4 80 82` | encoded | `82:80B4` | `80:A98C` | Test the camera-relative submission window. |
| `80:A9B6` | `CD 88 80` | encoded | `80:88CD` | `80:A9B5` | Conditional control request at first activation. |
| `80:A9BC` | `07 8F 84` | encoded | `84:8F07` | `80:A9BB` | Set selector zero at the first location. |
| `80:A9C5` | `CB A9` | `80` | `80:A9CB` | `80:A9C2` | Location 1, substep 0. Test the opening marker. |
| `80:A9C7` | `ED A9` | `80` | `80:A9ED` | `80:A9C2` | Location 1, substep 2. Wait for progress 8. |
| `80:A9C9` | `03 AA` | `80` | `80:AA03` | `80:A9C2` | Location 1, substep 4. Test the closing marker. |
| `80:A9D6` | `07 8F 84` | encoded | `84:8F07` | `80:A9D5` | Select script 1. |
| `80:A9DF` | `CD 88 80` | encoded | `80:88CD` | `80:A9DE` | First request when marker bit 6 is set alone among the high bits. |
| `80:A9E5` | `CD 88 80` | encoded | `80:88CD` | `80:A9E4` | Second request on the same condition. |
| `80:A9E9` | `EA 8E 84` | encoded | `84:8EEA` | `80:A9E8` | Tick selector 0. |
| `80:A9FB` | `07 8F 84` | encoded | `84:8F07` | `80:A9FA` | Select script 2. |
| `80:A9FF` | `EA 8E 84` | encoded | `84:8EEA` | `80:A9FE` | Tick selector 1 or 2. |
| `80:AA1E` | `CD 88 80` | encoded | `80:88CD` | `80:AA1D` | Request on a location change. |
| `80:AA24` | `07 8F 84` | encoded | `84:8F07` | `80:AA23` | Restart script 0. |
| `80:AA28` | `EA 8E 84` | encoded | `84:8EEA` | `80:AA27` | Tick the retained or restarted script. |
| `80:AA31` | `37 AA` | `80` | `80:AA37` | `80:AA2E` | Location 2, substep 0. Test the opening marker. |
| `80:AA33` | `59 AA` | `80` | `80:AA59` | `80:AA2E` | Location 2, substep 2. Wait for progress 9. |
| `80:AA35` | `6F AA` | `80` | `80:AA6F` | `80:AA2E` | Location 2, substep 4. Test the closing marker. |
| `80:AA42` | `07 8F 84` | encoded | `84:8F07` | `80:AA41` | Select script 1. |
| `80:AA4B` | `CD 88 80` | encoded | `80:88CD` | `80:AA4A` | First request when marker bit 6 is set alone among the high bits. |
| `80:AA51` | `CD 88 80` | encoded | `80:88CD` | `80:AA50` | Second request on the same condition. |
| `80:AA55` | `EA 8E 84` | encoded | `84:8EEA` | `80:AA54` | Tick selector 0. |
| `80:AA67` | `07 8F 84` | encoded | `84:8F07` | `80:AA66` | Select script 2. |
| `80:AA6B` | `EA 8E 84` | encoded | `84:8EEA` | `80:AA6A` | Tick selector 1 or 2. |
| `80:AA8A` | `CD 88 80` | encoded | `80:88CD` | `80:AA89` | Request on a location change. |
| `80:AA90` | `07 8F 84` | encoded | `84:8F07` | `80:AA8F` | Restart script 0. |
| `80:AA94` | `EA 8E 84` | encoded | `84:8EEA` | `80:AA93` | Tick the retained or restarted script. |
| `80:AA9D` | `A3 AA` | `80` | `80:AAA3` | `80:AA9A` | Location 3, substep 0. Test the opening marker. |
| `80:AA9F` | `C5 AA` | `80` | `80:AAC5` | `80:AA9A` | Location 3, substep 2. Wait for progress 10. |
| `80:AAA1` | `DB AA` | `80` | `80:AADB` | `80:AA9A` | Location 3, substep 4. Test the closing marker. |
| `80:AAAE` | `07 8F 84` | encoded | `84:8F07` | `80:AAAD` | Select script 1. |
| `80:AAB7` | `CD 88 80` | encoded | `80:88CD` | `80:AAB6` | First request when marker bit 6 is set alone among the high bits. |
| `80:AABD` | `CD 88 80` | encoded | `80:88CD` | `80:AABC` | Second request on the same condition. |
| `80:AAC1` | `EA 8E 84` | encoded | `84:8EEA` | `80:AAC0` | Tick selector 0. |
| `80:AAD3` | `07 8F 84` | encoded | `84:8F07` | `80:AAD2` | Select script 2. |
| `80:AAD7` | `EA 8E 84` | encoded | `84:8EEA` | `80:AAD6` | Tick selector 1 or 2. |
| `80:AAF6` | `CD 88 80` | encoded | `80:88CD` | `80:AAF5` | Request on a location change. |
| `80:AAFC` | `07 8F 84` | encoded | `84:8F07` | `80:AAFB` | Restart script 0. |
| `80:AB00` | `EA 8E 84` | encoded | `84:8EEA` | `80:AAFF` | Tick the retained or restarted script. |
| `80:AB09` | `0F AB` | `80` | `80:AB0F` | `80:AB06` | Location 4, substep 0. Test the opening marker. |
| `80:AB0B` | `31 AB` | `80` | `80:AB31` | `80:AB06` | Location 4, substep 2. Wait for progress 11. |
| `80:AB0D` | `47 AB` | `80` | `80:AB47` | `80:AB06` | Location 4, substep 4. Test the closing marker. |
| `80:AB1A` | `07 8F 84` | encoded | `84:8F07` | `80:AB19` | Select script 1. |
| `80:AB23` | `CD 88 80` | encoded | `80:88CD` | `80:AB22` | First request when marker bit 6 is set alone among the high bits. |
| `80:AB29` | `CD 88 80` | encoded | `80:88CD` | `80:AB28` | Second request on the same condition. |
| `80:AB2D` | `EA 8E 84` | encoded | `84:8EEA` | `80:AB2C` | Tick selector 0. |
| `80:AB3F` | `07 8F 84` | encoded | `84:8F07` | `80:AB3E` | Select script 2. |
| `80:AB43` | `EA 8E 84` | encoded | `84:8EEA` | `80:AB42` | Tick selector 1 or 2. |
| `80:AB50` | `EA 8E 84` | encoded | `84:8EEA` | `80:AB4F` | Tick the final script. |
| `80:AB55` | `98 83 82` | encoded | `82:8398` | `80:AB54` | Release via the common record cleanup. |
| `80:A668` | `6E A6` | `80` | `80:A66E` | `80:A657` | Scene phase zero initializes the scene. |
| `80:A66C` | `1B A9` | `80` | `80:A91B` | `80:A657` | Scene phase four exits. |
| `80:E7D2` | `3C E8` | `80` | `80:E83C` | `80:E7CB` | Command nibble $02 clears the counter and terminates the worker path. |
| `80:EA13` | `C7 E6` | `80` | `80:E6C7` | `80:EA12` | Immediate word passed to $80:813B as the local worker address. The address stored at $0062 has no bank byte. |
| `84:C8A4` | `4A D0` | `84` | `84:D04A` | `80:E6DC` | Selector $8F masked to $0F gives word offset $1E in $84:C886. The fetch installs DBR $84 before following the word. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Offset zero uses the queue at $0960. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Choose the regular or restricted scanner in the main update.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the global pass selector.
80:D296   8   8   BEQ $80:D29D      ; Zero chooses the full pass.
80:D298   8   8   JSR $D380         ; A nonzero selector restricts updates to negative status slots.
80:D29B   8   8   BRA $80:D2A0      ; Skip the full pass after the restricted call.
```

### 80:D29D

Invoke the full pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; All nonzero activation bytes qualify.
```

### 80:D35B

Scan the $1928 pool in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start with D at $1928. Each record occupies $20 bytes.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Select byte A and indexes for each slot.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero status. This pass accepts either sign for every active slot.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the submission marker before running the controller.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double local ID $3D to byte offset $7A.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR reads a word in program bank $80. The bridge returns to the stride calculation.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; Stop at $1D08 exclusive after 31 records.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Use the alternate scan when status bit 7 matters.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; A zero status skips all work.
80:D38C   8   8   BPL $80:D39B      ; A positive status bypasses control logic. A negative status permits the update.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the old high marker bit only along the update path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same program-bank word as the full scan.
80:D399   8   8   BRA $80:D3A3      ; Skip the presentation-only path after the bridge returns.
```

### 80:D39B

Handle positive status without advancing controller state.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip this record unless +$0E still has bit 7 set.
80:D39F   8   8   JSL $8280B4       ; Recheck the camera window for an already marked record.
80:D3A3   8   8   REP #$21          ; Both active paths and empty records join the stride.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop back to the next TCD while below the exclusive limit.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F57C

Call the controller through the selected bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F57C   8   8   JSL $80A961       ; The JSL carries all three target bytes and leaves the current slot in D.
80:F580   8   8   RTS               ; Return from the local indexed call in either scanner.
```

### 80:A64E

Run the surrounding scene with its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:A64E   8   8   PEA $0E68
80:A651   8   8   PLD               ; Set D=$0E68. This context has different fields from the $1928 pool.
80:A652   8   8   INC $0B9C         ; Increment the global tick before the scene phase.
80:A655   8   8   LDX $01
80:A657   8   8   JSR ($A668,X)     ; Select the scene phase in the program bank.
80:A65A   8   8   LDA $35
80:A65C   8   8   BNE $80:A663      ; Leave when the scene completion byte is nonzero.
80:A65E   8   8   JSR $A946
80:A661   8   8   BRA $80:A652      ; Otherwise loop after the wait helper.
```

### 80:A663

Restore base direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:A663   8   8   PEA $0000
80:A666   8   8   PLD               ; Leave the scene with D cleared.
80:A667   8   8   RTS
```

### 80:A719

Process the scene step before scanning the small objects.

```asm
; Source    M   X   Instruction       Interpretation
80:A719   8   8   REP #$20
80:A71B  16   8   LDA $1E4D
80:A71E  16   8   STA $1E6A         ; Preserve both camera words.
80:A721  16   8   LDA $1E50
80:A724  16   8   STA $1E6C
80:A727  16   8   SEP #$20
80:A729   8   8   LDX $02
80:A72B   8   8   JSR ($A745,X)     ; Scene +$02 is an even byte offset. The initial step chooses the allocation path.
80:A72E   8   8   LDA $00A7
80:A731   8   8   ORA $00A8
80:A734   8   8   BEQ $80:A742      ; When $00A7 and $00A8 are zero, skip the phase change.
80:A736   8   8   LDA #$04
80:A738   8   8   STA $01           ; The alternate branch chooses phase four.
80:A73A   8   8   LDY #$04
80:A73C   8   8   LDA #$F6
80:A73E   8   8   JSL $80887F
80:A742   8   8   JMP $A931         ; Both routes tail-jump to a helper that runs the full pool scan.
```

### 80:A761

Start the progress producer before attempting allocation.

```asm
; Source    M   X   Instruction       Interpretation
80:A761   8   8   LDA #$16
80:A763   8   8   STA $02           ; Write scene step $16 before the reservation. A full pool does not leave the scene at the allocation step.
80:A765   8   8   LDA #$8F
80:A767   8   8   JSL $80E9EE       ; Pass selector $8F to the shared script launcher.
80:A76B   8   8   JMP $A950         ; Tail-jump to the slot request. The RTS at $80:A960 resumes at $80:A72E.
```

### 80:A76E

Follow the independent scene step after the spawn attempt.

```asm
; Source    M   X   Instruction       Interpretation
80:A76E   8   8   LDA $1F3C
80:A771   8   8   CMP #$02
80:A773   8   8   BNE $80:A77F      ; At step $16 wait for progress 2 regardless of allocation success.
80:A775   8   8   LDA #$18
80:A777   8   8   STA $02           ; Advance to step $18 without retrying the child.
80:A779   8   8   LDA #$89
80:A77B   8   8   JSL $8088CD
80:A77F   8   8   RTS
```

### 80:A808

Observe the same progress byte in a later scene step.

```asm
; Source    M   X   Instruction       Interpretation
80:A808   8   8   LDA $1F3C
80:A80B   8   8   CMP #$09
80:A80D   8   8   BNE $80:A82D      ; This step reacts only to progress nine, shared with the second location.
80:A80F   8   8   LDA #$04
80:A811   8   8   TSB $00A2
80:A814   8   8   REP #$21
80:A816  16   8   STZ $00BE
80:A819  16   8   LDA $1E4D
80:A81C  16   8   ADC #$FFF8
80:A81F  16   8   STA $1E4D         ; Decrease camera X by eight before the object scan.
80:A822  16   8   CMP #$0080
80:A825  16   8   SEP #$20
80:A827   8   8   BNE $80:A82D      ; Advance only when X equals $0080.
80:A829   8   8   LDA #$08
80:A82B   8   8   STA $02
80:A82D   8   8   RTS
```

### 80:A931

Preserve the scene page around the full scan.

```asm
; Source    M   X   Instruction       Interpretation
80:A931   8   8   PHP
80:A932   8   8   PHD               ; Save scene D before the scanner reassigns it.
80:A933   8   8   JSR $D35B         ; The new slot can initialize during the very scene invocation that created it.
80:A936   8   8   JSR $DDF1
80:A939   8   8   JSR $DEF1
80:A93C   8   8   PEA $0000
80:A93F   8   8   PLD
80:A940   8   8   JSR $D585
80:A943   8   8   PLD               ; Restore scene D.
80:A944   8   8   PLP               ; Restore the incoming flags.
```

### 80:A945

Return to the scene phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
80:A945   8   8   RTS               ; The prior jump to $A931 left the scene return on the stack.
```

### 80:A946

Wait with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A946   8   8   PHD
80:A947   8   8   PEA $0000
80:A94A   8   8   PLD
80:A94B   8   8   JSR $8100         ; The surrounding loop calls this only while scene completion remains clear.
80:A94E   8   8   PLD
80:A94F   8   8   RTS
```

### 80:E9EE

Preserve caller state and launch the script worker.

```asm
; Source    M   X   Instruction       Interpretation
80:E9EE   8   8   PHX
80:E9EF   8   8   PHY
80:E9F0   8   8   PHP
80:E9F1   8   8   PHD
80:E9F2   8   8   SEP #$30
80:E9F4   8   8   STA $1F32         ; Save selector $8F from the reviewed caller.
80:E9F7   8   8   STZ $1F35
80:E9FA   8   8   STZ $1F37
80:E9FD   8   8   LDA #$01
80:E9FF   8   8   STA $1F33
80:EA02   8   8   LDA #$02
80:EA04   8   8   STA $1F34
80:EA07   8   8   REP #$20
80:EA09  16   8   LDA #$0000
80:EA0C  16   8   TCD               ; Temporarily use direct page zero.
80:EA0D  16   8   LDX #$30
80:EA0F  16   8   STX $0060
80:EA12  16   8   LDA #$E6C7        ; Load the local routine address $E6C7 as an immediate word.
80:EA15  16   8   JSR $813B         ; Pass the worker to the scheduler.
80:EA18  16   8   PLD
80:EA19  16   8   PLP               ; Restore the caller widths for the index pulls.
```

### 80:EA1A

Restore the caller indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1A   8   8   PLY               ; The caller at $80:A767 has byte indexes.
80:EA1B   8   8   PLX
80:EA1C   8   8   RTL
```

### 80:E6C7

Initialize the progress counter and fetch commands.

```asm
; Source    M   X   Instruction       Interpretation
80:E6C7   8   8   SEP #$30
80:E6C9   8   8   JSR $E9D8
80:E6CC   8   8   JSR $8100
80:E6CF   8   8   LDA #$04
80:E6D1   8   8   TSB $C0
80:E6D3   8   8   LDA $1F32
80:E6D6   8   8   AND #$3F          ; Mask the saved selector to six bits. $8F selects index $0F.
80:E6D8   8   8   ASL A
80:E6D9   8   8   TAX
80:E6DA   8   8   REP #$20
80:E6DC  16   8   LDA $84C886,X     ; Read the word at $84:C886 + $1E for this selector.
80:E6E0  16   8   STA $68           ; Store the stream offset for the temporary bank-$84 fetch.
80:E6E2  16   8   STZ $6C
80:E6E4  16   8   STZ $6E
80:E6E6  16   8   STZ $BC
80:E6E8  16   8   STZ $BE
80:E6EA  16   8   STZ $1F38
80:E6ED  16   8   SEP #$20
80:E6EF   8   8   STZ $1F3C         ; Clear progress when starting this worker.
80:E6F2   8   8   STZ $1F3D
80:E6F5   8   8   INC $6F
80:E6F7   8   8   LDY #$00
80:E6F9   8   8   LDA $1F33
80:E6FC   8   8   STA $1F36
80:E6FF   8   8   JSR $E994         ; Fetch a byte, incrementing Y.
80:E702   8   8   BIT #$80
80:E704   8   8   BEQ $80:E709      ; Ordinary bytes continue outside this listing. A high bit enters command handling.
80:E706   8   8   JMP $E7C3
```

### 80:E994

Fetch through a temporary data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:E994   8   8   PEA $8684
80:E997   8   8   PLB               ; The first PLB takes $84 from the stack.
80:E998   8   8   LDA ($68),Y       ; Use the word at +$68 plus Y to read a byte.
80:E99A   8   8   INY
80:E99B   8   8   PLB               ; The second PLB installs $86 again.
80:E99C   8   8   RTS
```

### 80:E7C3

Select a command by its low nibble.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40
80:E7C5   8   8   BNE $80:E7E4      ; Bit 6 set uses an alternate path outside the progress update.
80:E7C7   8   8   AND #$0F
80:E7C9   8   8   ASL A             ; Double the low nibble for a program-bank word.
80:E7CA   8   8   TAX
80:E7CB   8   8   JMP ($E7CE,X)     ; Index $0A selects offset $14 and the progress increment.
```

### 80:E98B

Advance the shared progress byte.

```asm
; Source    M   X   Instruction       Interpretation
80:E98B   8   8   INC $1F3C         ; Increment $1F3C exactly once per execution of this command.
80:E98E   8   8   JSR $8100         ; Call the wait helper before fetching the next byte.
80:E991   8   8   JMP $E6FF         ; Return to the stream loop.
```

### 82:82D3

Test all 31 slots for a free first word.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the same $1928 base as the two scanners.
82:82D8  16  16   LDA $0000,X       ; Test +$00 and +$01 together with a word load.
82:82DB  16  16   BEQ $82:833B      ; Zero branches to success with M16 X16.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Advance by $20 until the exclusive $1D08 bound.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion A=1, Z clear. X is still wide.
82:82EC   8  16   RTL
```

### 82:833B

Return the free index in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, keeping X sixteen bits wide.
82:833D   8  16   RTL
```

### 80:A950

Request one runtime record from the small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
80:A950   8   8   JSL $8282D3       ; The local caller tail-jumps here. The long allocator returns M8 X16 with Z set on success.
```

### 80:A954

Create positive-status ID $3D if a slot is free.

```asm
; Source    M   X   Instruction       Interpretation
80:A954   8  16   BNE $80:A95E      ; Failure skips every child write and returns. This helper contains no retry.
80:A956   8  16   INC $0000,X       ; Raise the low byte of a free word from zero to one. The restricted scanner will not run this positive status.
80:A959   8  16   LDA #$3D
80:A95B   8  16   STA $000A,X       ; Write only the local ID after activation. There is no parameter, link, position or step initialization here.
80:A95E   8  16   SEP #$10          ; Restore byte indexes on both exits.
80:A960   8   8   RTS
```

### 80:A961

Dispatch by the primary phase.

```asm
; Source    M   X   Instruction       Interpretation
80:A961   8   8   LDX $01           ; Index with +$01 as a byte offset. No bounds check is present.
80:A963   8   8   JMP ($A966,X)     ; Three program-bank words precede the first handler.
```

### 80:A96C

Seed the record and defer its first condition check.

```asm
; Source    M   X   Instruction       Interpretation
80:A96C   8   8   LDA #$02
80:A96E   8   8   STA $01           ; Switch to the running phase for the next eligible update.
80:A970   8   8   LDA $7F829C       ; Read two long-addressed runtime bytes at index $9C.
80:A974   8   8   STA $18
80:A976   8   8   LDA $7F839C
80:A97A   8   8   STA $11
80:A97C   8   8   STZ $12           ; Use submission offset zero.
80:A97E   8   8   LDA #$A9
80:A980   8   8   STA $16           ; Set the script family byte to $A9.
80:A982   8   8   RTL               ; Return without submitting. A later idle update also branches here.
```

### 80:A983

Process the current step before testing whether to submit.

```asm
; Source    M   X   Instruction       Interpretation
80:A983   8   8   LDX $02
80:A985   8   8   JSR ($A990,X)     ; Use +$02 as a byte index in the five-word program-bank table.
80:A988   8   8   LDA $02           ; Reread the possibly changed step after the handler returns.
80:A98A   8   8   BEQ $80:A982      ; Step zero returns through the earlier RTL.
80:A98C   8   8   JML $8280B4       ; Nonzero submits on this same visit, even if phase $04 was just scheduled.
```

### 80:A99A

Enable the first location only at progress seven.

```asm
; Source    M   X   Instruction       Interpretation
80:A99A   8   8   LDA $1F3C
80:A99D   8   8   CMP #$07
80:A99F   8   8   BNE $80:A9BF      ; Equality is required. A higher counter value also keeps this step idle.
80:A9A1   8   8   LDA #$02
80:A9A3   8   8   STA $02           ; Choose step $02 without explicitly clearing +$03.
80:A9A5   8   8   REP #$20
80:A9A7  16   8   LDA #$0148
80:A9AA  16   8   STA $05           ; Set integer X to 328.
80:A9AC  16   8   LDA #$002A
80:A9AF  16   8   STA $08           ; Set integer Y to 42.
80:A9B1  16   8   SEP #$20
80:A9B3   8   8   LDA #$88
80:A9B5   8   8   JSL $8088CD       ; Issue one driver request before selector zero.
80:A9B9   8   8   LDA #$00
80:A9BB   8   8   JSL $848F07       ; Initialize the script without ticking it on this first activation.
80:A9BF   8   8   RTS
```

### 80:A9C0

Location 1 dispatches by nested step.

```asm
; Source    M   X   Instruction       Interpretation
80:A9C0   8   8   LDX $03           ; Load the byte index in +$03.
80:A9C2   8   8   JMP ($A9C5,X)     ; Select one of three local words. The selected RTS returns to the outer step dispatcher.
```

### 80:A9CB

Location 1 checks marker bit 7 before bit 6.

```asm
; Source    M   X   Instruction       Interpretation
80:A9CB   8   8   BIT $0F           ; BIT copies marker bits 7 and 6 to N and V.
80:A9CD   8   8   BPL $80:A9DA      ; A clear bit 7 preserves V for the request check.
80:A9CF   8   8   LDA #$02
80:A9D1   8   8   STA $03           ; Set nested step 2 immediately when bit 7 is set, even if both bits are set.
80:A9D3   8   8   LDA #$01
80:A9D5   8   8   JSL $848F07       ; Install selector 1 and return without a tick on this visit.
80:A9D9   8   8   RTS
```

### 80:A9DA

Location 1 checks whether two requests are due.

```asm
; Source    M   X   Instruction       Interpretation
80:A9DA   8   8   BVC $80:A9E8      ; A clear bit 6 skips both requests and still advances the script.
80:A9DC   8   8   LDA #$87
80:A9DE   8   8   JSL $8088CD       ; The requests have no local once-only latch. This path can run again while the marker persists.
80:A9E2   8   8   LDA #$8A
80:A9E4   8   8   JSL $8088CD
80:A9E8   8   8   JSL $848EEA       ; Advance the script after the optional pair.
80:A9EC   8   8   RTS
```

### 80:A9ED

Location 1 waits for progress 8.

```asm
; Source    M   X   Instruction       Interpretation
80:A9ED   8   8   LDA $1F3C
80:A9F0   8   8   CMP #$08
80:A9F2   8   8   BNE $80:A9FE      ; An unequal value still ticks the current script without advancing the substep.
80:A9F4   8   8   LDA #$04
80:A9F6   8   8   STA $03           ; Set nested step 4.
80:A9F8   8   8   LDA #$02
80:A9FA   8   8   JSL $848F07       ; Select script 2.
80:A9FE   8   8   JSL $848EEA       ; Tick on both paths, including the visit that installed selector 2.
80:AA02   8   8   RTS
```

### 80:AA03

Advance to location 2 only on a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
80:AA03   8   8   LDA $0F
80:AA05   8   8   BPL $80:AA27      ; If bit 7 is clear, tick without changing location.
80:AA07   8   8   LDA #$04
80:AA09   8   8   STA $02           ; Choose step $04.
80:AA0B   8   8   STZ $03           ; Restart nested step zero.
80:AA0D   8   8   REP #$20
80:AA0F  16   8   LDA #$0148
80:AA12  16   8   STA $05           ; Set integer X to 328.
80:AA14  16   8   LDA #$0056
80:AA17  16   8   STA $08           ; Set integer Y to 86.
80:AA19  16   8   SEP #$20
80:AA1B   8   8   LDA #$88
80:AA1D   8   8   JSL $8088CD       ; Issue the location-change request.
80:AA21   8   8   LDA #$00
80:AA23   8   8   JSL $848F07       ; Install selector 0 at the new location.
80:AA27   8   8   JSL $848EEA       ; Unlike initial activation, this reset also ticks the new selector immediately.
80:AA2B   8   8   RTS
```

### 80:AA2C

Location 2 dispatches by nested step.

```asm
; Source    M   X   Instruction       Interpretation
80:AA2C   8   8   LDX $03           ; Load the byte index in +$03.
80:AA2E   8   8   JMP ($AA31,X)     ; Select one of three local words. The selected RTS returns to the outer step dispatcher.
```

### 80:AA37

Location 2 checks marker bit 7 before bit 6.

```asm
; Source    M   X   Instruction       Interpretation
80:AA37   8   8   BIT $0F           ; BIT copies marker bits 7 and 6 to N and V.
80:AA39   8   8   BPL $80:AA46      ; A clear bit 7 preserves V for the request check.
80:AA3B   8   8   LDA #$02
80:AA3D   8   8   STA $03           ; Set nested step 2 immediately when bit 7 is set, even if both bits are set.
80:AA3F   8   8   LDA #$01
80:AA41   8   8   JSL $848F07       ; Install selector 1 and return without a tick on this visit.
80:AA45   8   8   RTS
```

### 80:AA46

Location 2 checks whether two requests are due.

```asm
; Source    M   X   Instruction       Interpretation
80:AA46   8   8   BVC $80:AA54      ; A clear bit 6 skips both requests and still advances the script.
80:AA48   8   8   LDA #$87
80:AA4A   8   8   JSL $8088CD       ; The requests have no local once-only latch. This path can run again while the marker persists.
80:AA4E   8   8   LDA #$8A
80:AA50   8   8   JSL $8088CD
80:AA54   8   8   JSL $848EEA       ; Advance the script after the optional pair.
80:AA58   8   8   RTS
```

### 80:AA59

Location 2 waits for progress 9.

```asm
; Source    M   X   Instruction       Interpretation
80:AA59   8   8   LDA $1F3C
80:AA5C   8   8   CMP #$09
80:AA5E   8   8   BNE $80:AA6A      ; An unequal value still ticks the current script without advancing the substep.
80:AA60   8   8   LDA #$04
80:AA62   8   8   STA $03           ; Set nested step 4.
80:AA64   8   8   LDA #$02
80:AA66   8   8   JSL $848F07       ; Select script 2.
80:AA6A   8   8   JSL $848EEA       ; Tick on both paths, including the visit that installed selector 2.
80:AA6E   8   8   RTS
```

### 80:AA6F

Advance to location 3 only on a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
80:AA6F   8   8   LDA $0F
80:AA71   8   8   BPL $80:AA93      ; If bit 7 is clear, tick without changing location.
80:AA73   8   8   LDA #$06
80:AA75   8   8   STA $02           ; Choose step $06.
80:AA77   8   8   STZ $03           ; Restart nested step zero.
80:AA79   8   8   REP #$20
80:AA7B  16   8   LDA #$0128
80:AA7E  16   8   STA $05           ; Set integer X to 296.
80:AA80  16   8   LDA #$006C
80:AA83  16   8   STA $08           ; Set integer Y to 108.
80:AA85  16   8   SEP #$20
80:AA87   8   8   LDA #$88
80:AA89   8   8   JSL $8088CD       ; Issue the location-change request.
80:AA8D   8   8   LDA #$00
80:AA8F   8   8   JSL $848F07       ; Install selector 0 at the new location.
80:AA93   8   8   JSL $848EEA       ; Unlike initial activation, this reset also ticks the new selector immediately.
80:AA97   8   8   RTS
```

### 80:AA98

Location 3 dispatches by nested step.

```asm
; Source    M   X   Instruction       Interpretation
80:AA98   8   8   LDX $03           ; Load the byte index in +$03.
80:AA9A   8   8   JMP ($AA9D,X)     ; Select one of three local words. The selected RTS returns to the outer step dispatcher.
```

### 80:AAA3

Location 3 checks marker bit 7 before bit 6.

```asm
; Source    M   X   Instruction       Interpretation
80:AAA3   8   8   BIT $0F           ; BIT copies marker bits 7 and 6 to N and V.
80:AAA5   8   8   BPL $80:AAB2      ; A clear bit 7 preserves V for the request check.
80:AAA7   8   8   LDA #$02
80:AAA9   8   8   STA $03           ; Set nested step 2 immediately when bit 7 is set, even if both bits are set.
80:AAAB   8   8   LDA #$01
80:AAAD   8   8   JSL $848F07       ; Install selector 1 and return without a tick on this visit.
80:AAB1   8   8   RTS
```

### 80:AAB2

Location 3 checks whether two requests are due.

```asm
; Source    M   X   Instruction       Interpretation
80:AAB2   8   8   BVC $80:AAC0      ; A clear bit 6 skips both requests and still advances the script.
80:AAB4   8   8   LDA #$87
80:AAB6   8   8   JSL $8088CD       ; The requests have no local once-only latch. This path can run again while the marker persists.
80:AABA   8   8   LDA #$8A
80:AABC   8   8   JSL $8088CD
80:AAC0   8   8   JSL $848EEA       ; Advance the script after the optional pair.
80:AAC4   8   8   RTS
```

### 80:AAC5

Location 3 waits for progress 10.

```asm
; Source    M   X   Instruction       Interpretation
80:AAC5   8   8   LDA $1F3C
80:AAC8   8   8   CMP #$0A
80:AACA   8   8   BNE $80:AAD6      ; An unequal value still ticks the current script without advancing the substep.
80:AACC   8   8   LDA #$04
80:AACE   8   8   STA $03           ; Set nested step 4.
80:AAD0   8   8   LDA #$02
80:AAD2   8   8   JSL $848F07       ; Select script 2.
80:AAD6   8   8   JSL $848EEA       ; Tick on both paths, including the visit that installed selector 2.
80:AADA   8   8   RTS
```

### 80:AADB

Advance to location 4 only on a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
80:AADB   8   8   LDA $0F
80:AADD   8   8   BPL $80:AAFF      ; If bit 7 is clear, tick without changing location.
80:AADF   8   8   LDA #$08
80:AAE1   8   8   STA $02           ; Choose step $08.
80:AAE3   8   8   STZ $03           ; Restart nested step zero.
80:AAE5   8   8   REP #$20
80:AAE7  16   8   LDA #$015E
80:AAEA  16   8   STA $05           ; Set integer X to 350.
80:AAEC  16   8   LDA #$00AA
80:AAEF  16   8   STA $08           ; Set integer Y to 170.
80:AAF1  16   8   SEP #$20
80:AAF3   8   8   LDA #$88
80:AAF5   8   8   JSL $8088CD       ; Issue the location-change request.
80:AAF9   8   8   LDA #$00
80:AAFB   8   8   JSL $848F07       ; Install selector 0 at the new location.
80:AAFF   8   8   JSL $848EEA       ; Unlike initial activation, this reset also ticks the new selector immediately.
80:AB03   8   8   RTS
```

### 80:AB04

Location 4 dispatches by nested step.

```asm
; Source    M   X   Instruction       Interpretation
80:AB04   8   8   LDX $03           ; Load the byte index in +$03.
80:AB06   8   8   JMP ($AB09,X)     ; Select one of three local words. The selected RTS returns to the outer step dispatcher.
```

### 80:AB0F

Location 4 checks marker bit 7 before bit 6.

```asm
; Source    M   X   Instruction       Interpretation
80:AB0F   8   8   BIT $0F           ; BIT copies marker bits 7 and 6 to N and V.
80:AB11   8   8   BPL $80:AB1E      ; A clear bit 7 preserves V for the request check.
80:AB13   8   8   LDA #$02
80:AB15   8   8   STA $03           ; Set nested step 2 immediately when bit 7 is set, even if both bits are set.
80:AB17   8   8   LDA #$01
80:AB19   8   8   JSL $848F07       ; Install selector 1 and return without a tick on this visit.
80:AB1D   8   8   RTS
```

### 80:AB1E

Location 4 checks whether two requests are due.

```asm
; Source    M   X   Instruction       Interpretation
80:AB1E   8   8   BVC $80:AB2C      ; A clear bit 6 skips both requests and still advances the script.
80:AB20   8   8   LDA #$87
80:AB22   8   8   JSL $8088CD       ; The requests have no local once-only latch. This path can run again while the marker persists.
80:AB26   8   8   LDA #$8A
80:AB28   8   8   JSL $8088CD
80:AB2C   8   8   JSL $848EEA       ; Advance the script after the optional pair.
80:AB30   8   8   RTS
```

### 80:AB31

Location 4 waits for progress 11.

```asm
; Source    M   X   Instruction       Interpretation
80:AB31   8   8   LDA $1F3C
80:AB34   8   8   CMP #$0B
80:AB36   8   8   BNE $80:AB42      ; An unequal value still ticks the current script without advancing the substep.
80:AB38   8   8   LDA #$04
80:AB3A   8   8   STA $03           ; Set nested step 4.
80:AB3C   8   8   LDA #$02
80:AB3E   8   8   JSL $848F07       ; Select script 2.
80:AB42   8   8   JSL $848EEA       ; Tick on both paths, including the visit that installed selector 2.
80:AB46   8   8   RTS
```

### 80:AB47

Schedule release on the last closing marker.

```asm
; Source    M   X   Instruction       Interpretation
80:AB47   8   8   LDA $0F
80:AB49   8   8   BPL $80:AB4F      ; With bit 7 clear, remain in the last location and tick.
80:AB4B   8   8   LDA #$04
80:AB4D   8   8   STA $01           ; A negative marker changes only the primary phase to $04. The location step is still $08.
80:AB4F   8   8   JSL $848EEA       ; One more script tick precedes the outer submission attempt.
80:AB53   8   8   RTS
```

### 80:AB54

Remove the slot on the following eligible dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:AB54   8   8   JML $828398       ; Clear the active word, nested steps and marker word in this slot.
```

### 80:A66E

Establish the scene phase before setup.

```asm
; Source    M   X   Instruction       Interpretation
80:A66E   8   8   LDA #$02
80:A670   8   8   STA $01           ; Enter phase $02 for the next scene pass.
80:A672   8   8   PEA $0000
80:A675   8   8   PLD               ; Use D=0 during setup and restore $0E68 before returning.
```

### 80:A6A4

Set the scene selector and initial camera.

```asm
; Source    M   X   Instruction       Interpretation
80:A6A4   8   8   LDA #$23
80:A6A6   8   8   STA $1F7A         ; The scene uses $1F7A = $23 here, outside the 13-stage placement inventory.
80:A6A9   8   8   JSR $BAD7
80:A6AC   8   8   REP #$20
80:A6AE  16   8   LDA #$0100
80:A6B1  16   8   STA $1E4D         ; Set camera X to $0100 and camera Y to zero.
80:A6B4  16   8   STZ $1E50
80:A6B7  16   8   STZ $1E8D
80:A6BA  16   8   STZ $1E90
80:A6BD  16   8   SEP #$20
```

### 80:A714

Return from scene setup.

```asm
; Source    M   X   Instruction       Interpretation
80:A714   8   8   PEA $0E68
80:A717   8   8   PLD               ; Restore D=$0E68 for the scene loop.
80:A718   8   8   RTS
```

### 80:A91B

Finish the scene loop.

```asm
; Source    M   X   Instruction       Interpretation
80:A91B   8   8   INC $35           ; Signal the loop exit checked at $80:A65A.
80:A91D   8   8   PHD
80:A91E   8   8   PEA $0000
80:A921   8   8   PLD
80:A922   8   8   JSR $8995
80:A925   8   8   LDA #$04
80:A927   8   8   STA $0039
80:A92A   8   8   LDX #$30
80:A92C   8   8   JSR $8147         ; Address scheduler slot $30 before restoring scene D.
80:A92F   8   8   PLD
80:A930   8   8   RTS
```

### 80:813B

Install the local worker address.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP
80:813C  16   8   REP #$20
80:813E  16   8   STA $32,X         ; With X=$30, the supplied word goes to direct page +$62.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Set the header at +$60 to $0101.
80:8145  16   8   PLP               ; Restore the caller status.
```

### 80:E83C

Clear the script progress on command two.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060
80:E83F   8   8   STZ $1F3C         ; Reset progress on this termination path.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Set the neighboring completion flag.
80:E847   8   8   JMP $80F8
```

### 82:80D9

Dispatch a record that passed the integer camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark the record $81 before the queue-specific capacity test.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The initialized offset zero selects the first word of the program-bank table.
```

### 82:810B

Append the slot only if queue capacity remains.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Return without appending when the count is already 32.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Write D into the queue at $0960 + 2*count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment the count after storing.
82:811F   8   8   RTL
```

### 82:8398

Free the current slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Zero the entire word tested by the allocator.
82:839C  16   8   STZ $02           ; Clear both nested steps. A normal release leaves a clean step pair for reuse.
82:839E  16   8   STZ $0E           ; Also clear the marker and script flag bytes.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 84:8EEE

Check the common script duration.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEE   8   8   DEC $13           ; The common script tick has already selected byte registers. Decrement the local duration before the test.
84:8EF0   8   8   BNE $84:8F4F      ; Nonzero skips the reload. Zero continues through the service to fetch a script record.
```

### 84:8F38

Install the common duration and marker bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; The selector and advancing paths can both reach this store with M16. This listing uses the selector route with X16.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Initialize the per-record countdown.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Install byte one of the record as the marker used by the location tests.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore the saved status.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/README.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `docs/levels/entity-proximity-activation.md`

## Open questions

- The scene name and appearance remain unassigned. The progress producer is supported by selector masking, the worker registration and its command table. The full script stream, other commands, scheduler interleaving and actual duration of each location were not traced.
- The activation path writes neither nested step byte. The reviewed cleanup clears them, but initial pool contents and unrelated reuse were not observed. Exact literal searches do not exclude computed spawns.
- Check pool exhaustion, a skipped equality, marker $C0, and entry into the restricted scan just after scheduling release. Positive status can defer release while its previous marker still requests a window check. These are static predictions with no runtime parity claim.
