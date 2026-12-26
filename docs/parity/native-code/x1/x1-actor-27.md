# X1 — Ball de Voux placement, release limit and movement timing

The X1 USA 1.0 entry, controller digest, 50-byte descriptor and movement region and both 30-byte response rows match the Ball de Voux source packet. All ten type 3 records for $27 have subtype $80 and start in rolling mode. Stage and zero-based event indices are 00 (43, 45), 05 (83, 85), 06 (85, 89) and 09 (32, 34, 36, 38). The separate Bee Blader $22 producer can instead create a falling actor with subtype zero. Its choice table selects the release phase for indices 21 through 31. It checks on visits 1 and 120. Each matching peer advances Y by two, so CPY #$03 rejects a third concurrent $27 before allocation. The two ordinary stage 00 placements count toward this limit when active. A nonzero argument also changes release behavior. The native rearm path clears the linked byte when +$0C is nonzero.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Producer $22 direct page | +$02 | 1 | One-time gate for the initial request. | `82:BA48`, `82:BA4C`, `82:BA80` |
| Producer $22 direct page | +$0A | 1 | Parent ID $22, temporarily replaced by $27 only for the count service. | `82:BA54`, `82:BA5C`, `82:BA6B`, `82:BA73` |
| Producer $22 direct page | +$34 | 1 | Visit countdown for the release phase. | `82:BA50`, `82:BA65`, `82:BA84` |
| New regular slot at X | +$00 | 1 | Status claimed on allocation. | `82:BC28` |
| New regular slot at X | +$0A | 1 | Type 3 ID $27. | `82:BC2D` |
| New regular slot at X | +$0B | 1 | Zero argument selects falling. | `82:BC30` |
| New regular slot at X | +$05 | 2 | Producer X plus 29. | `82:BC3B` |
| New regular slot at X | +$08 | 2 | Producer Y plus 27. | `82:BC44` |
| Actor $27 direct page | +$0C | 2 | Optional linked-byte offset for the rearm path. The helper selects WRAM bank $7E. | `82:838B`, `82:8394` |
| Actor $27 direct page | +$0E | 1 | Previous visibility gates contact before the new submission. The dispatcher clears bit 7 separately. | `80:D554`, `82:80DD` |
| WRAM mirror | $00EB | 1 | Length of the pointer queue used by this actor. | `82:814A`, `82:815B` |
| WRAM mirror | $0A20 | 64 | Thirty-two direct-page words. A full queue rejects further appends. | `82:8156` |
| Actor $27 direct page | +$01 | 1 | Primary table displacement. The valid modes in this controller are setup 0, fall 2, unfold 4 and roll 6. | `82:D1E2`, `82:D27A`, `82:D32D`, `82:D3E4`, `82:D42A`, `82:D4BE` |
| Actor $27 direct page | +$02 | 1 | Even displacement for the fall and roll subtables, a one-shot gate in mode four. | `82:D28C`, `82:D2BD`, `82:D34F`, `82:D441`, `82:D4B9`, `82:D4EA` |
| Actor $27 direct page | +$05 | 2 | Actor integer X compared against player X. | `82:D264` |
| Actor $27 direct page | +$0A | 1 | Type 3 actor ID. The $27 entry uses byte index $4E. | `80:D556` |
| Actor $27 direct page | +$0B | 1 | Subtype. Zero preserves resource facing, nonzero invokes the facing comparison and bit 7 enables direct rolling. Nonzero also selects linked release. | `82:D205`, `82:D21B`, `82:D25A`, `82:D26E` |
| Actor $27 direct page | +$0F | 1 | Sequence flags. The low nibble selects an unfolding step. Bits 6 and 7 gate extended contact and exit. Rolling interprets the low seven bits as step size. | `82:D399`, `82:D3C2`, `82:D3DE`, `82:D400`, `82:D45C`, `82:D4F1` |
| Actor $27 direct page | +$11 | 1 | Resource flags and facing bit $40. Mirroring tests bit 6 via two shifts. | `82:D1E0`, `82:D22F`, `82:D26C`, `82:D2F1`, `82:D31B`, `82:D38B`, `82:D4F9` |
| Actor $27 direct page | +$12 | 1 | Submission queue selector six. | `82:D237` |
| Actor $27 direct page | +$17 | 1 | Bit 7 marks a new sequence entry. It is independent of the terminal bit at +$0F. | `82:D339`, `82:D391`, `82:D397`, `82:D3F9`, `82:D450`, `82:D456`, `82:D505` |
| Actor $27 direct page | +$1A | 2 | Horizontal speed in 1/256 pixel units. Discrete movement writes the high byte and clears the low one. | `82:D2E4`, `82:D313`, `82:D325`, `82:D3AC`, `82:D3B3`, `82:D465`, `82:D467` |
| Actor $27 direct page | +$1C | 2 | Signed upward speed. A bounce replaces it with $0200. | `82:D2C1`, `82:D2CB`, `82:D2E6`, `82:D3B1`, `82:D3B5`, `82:D4CA` |
| Actor $27 direct page | +$1E | 1 | Gravity byte. Set to 48 in a fall and cleared for sliding. | `82:D258`, `82:D2EA`, `82:D346`, `82:D438`, `82:D4D5` |
| Actor $27 direct page | +$1F | 1 | Horizontal drag magnitude, six subpixels per supported slowdown step. | `82:D2EE` |
| Actor $27 direct page | +$20 | 2 | Body or temporary contact descriptor offset relative to data bank $86. | `82:D252`, `82:D287`, `82:D3CD`, `82:D3DA`, `82:D3ED`, `82:D4CF` |
| Actor $27 direct page | +$26 | 1 | Contact damage of one. | `82:D23D` |
| Actor $27 direct page | +$27 | 1 | Four initial HP, with the low seven bits tested after a weapon result. | `82:D241`, `82:D1F5` |
| Actor $27 direct page | +$28 | 1 | Weapon response selector. The common default is three and rolling sets one. | `82:D280`, `82:D3FD`, `82:D4C4` |
| Actor $27 direct page | +$29 | 1 | Signed X probe offset. | `82:D35D`, `82:D378`, `82:D411`, `82:D489`, `82:D498`, `82:D508` |
| Actor $27 direct page | +$2A | 1 | Signed Y probe offset. | `82:D362`, `82:D37D`, `82:D416`, `82:D47D`, `82:D49C`, `82:D4A8`, `82:D50A` |
| Actor $27 direct page | +$2B | 1 | Contact output. Bits 0 and 1 denote sides, bit 2 denotes support. | `82:D2B2`, `82:D305`, `82:D31D`, `82:D471` |
| Actor $27 direct page | +$2F | 1 | Airborne state. Setup and a fall from rolling write $FF. Ground entry clears it. | `82:D24B`, `82:D27C`, `82:D2D4`, `82:D4D9` |
| Actor $27 direct page | +$33 | 1 | Saved mask from initial flags, restored before state dispatch. | `82:D1DE`, `82:D233` |
| Actor $27 direct page | +$34 | 1 | Destruction request. Reset at initialization and set by either embedded check. | `82:D20D`, `82:D239`, `82:D4B4`, `82:D516` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F941` | `8A FA` | `80` | `80:FA8A` | `80:D55A` | Type 3 ID $27. The bank-local word selects the bridge, not the controller itself. |
| `80:FA8B` | `DE D1 82` | encoded | `82:D1DE` | `80:FA8A` | Long call through the $27 bridge to the controller. |
| `82:B8D8` | `48 BA` | `82` | `82:BA48` | `82:B89B` | Primary offset $0C of actor $22 selects the release state. |
| `82:BA57` | `D0 A1 84` | encoded | `84:A1D0` | `82:BA56` | Measure active $27 peers on entry. |
| `82:BA63` | `22 BC` | `82` | `82:BC22` | `82:BA62` | Initial allocation opportunity. |
| `82:BA6E` | `D0 A1 84` | encoded | `84:A1D0` | `82:BA6D` | Repeat the count on expiry. |
| `82:BA7A` | `22 BC` | `82` | `82:BC22` | `82:BA79` | Final allocation opportunity. |
| `82:BC23` | `21 83 82` | encoded | `82:8321` | `82:BC22` | Claim a regular enemy slot. |
| `80:F937` | `71 FA` | `80` | `80:FA71` | `80:D55A` | Producer $22 has its own word in the same normal enemy table. |
| `80:FA72` | `8F B8 82` | encoded | `82:B88F` | `80:FA71` | Bridge to the producer that checks the number of $27 actors. |
| `82:B9B1` | `F8 CB` | `86` | `86:CBF8` | `82:B9B0` | Bank $86 lookup of 32 parent mode offsets. No multiplication follows the mask. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Queue offset six selects the 32-word list at $0A20. |
| `82:D223` | `2B D2` | `82` | `82:D22B` | `82:D1E4` | Setup at byte offset $00 in this bank-local word table. |
| `82:D225` | `8C D2` | `82` | `82:D28C` | `82:D1E4` | Falling or sliding at byte offset $02 in this bank-local word table. |
| `82:D227` | `4B D3` | `82` | `82:D34B` | `82:D1E4` | Unfolding at byte offset $04 in this bank-local word table. |
| `82:D229` | `41 D4` | `82` | `82:D441` | `82:D1E4` | Rolling at byte offset $06 in this bank-local word table. |
| `82:D291` | `95 D2` | `82` | `82:D295` | `82:D28E` | Falling at byte offset $00 in this bank-local word table. |
| `82:D293` | `F1 D2` | `82` | `82:D2F1` | `82:D28E` | Deceleration at byte offset $02 in this bank-local word table. |
| `82:D446` | `4C D4` | `82` | `82:D44C` | `82:D443` | Roll travel at byte offset $00 in this bank-local word table. |
| `82:D448` | `E2 D4` | `82` | `82:D4E2` | `82:D443` | Start turn at byte offset $02 in this bank-local word table. |
| `82:D44A` | `ED D4` | `82` | `82:D4ED` | `82:D443` | Advance turn at byte offset $04 in this bank-local word table. |
| `82:D1E8` | `03 9B 84` | encoded | `84:9B03` | `82:D1E7` | Ordinary contact after state update. |
| `82:D1EC` | `43 9B 84` | encoded | `84:9B43` | `82:D1EB` | Weapon receiver after ordinary contact. |
| `82:D1FE` | `7F A3 84` | encoded | `84:A37F` | `82:D1FD` | Roll for a group-one item. |
| `82:D202` | `AB A4 84` | encoded | `84:A4AB` | `82:D201` | Request the centered destruction effect. |
| `82:D20A` | `98 83 82` | encoded | `82:8398` | `82:D209` | Clear the slot directly. |
| `82:D212` | `6E 80 82` | encoded | `82:806E` | `82:D211` | Wide retirement bounds. |
| `82:D218` | `B4 80 82` | encoded | `82:80B4` | `82:D217` | Narrow submission bounds. |
| `82:D220` | `87 83 82` | encoded | `82:8387` | `82:D21F` | Clear the optional linked byte before slot release. |
| `82:D22C` | `7D 82 82` | encoded | `82:827D` | `82:D22B` | Common initialization. |
| `82:D246` | `07 8F 84` | encoded | `84:8F07` | `82:D245` | Initial fall sequence. |
| `82:D275` | `07 8F 84` | encoded | `84:8F07` | `82:D274` | Direct rolling sequence. |
| `82:D296` | `EA 8E 84` | encoded | `84:8EEA` | `82:D295` | Advance the falling sequence. |
| `82:D29A` | `E8 81 82` | encoded | `82:81E8` | `82:D299` | Apply gravity and integrate both axes. |
| `82:D2AF` | `BE 91 84` | encoded | `84:91BE` | `82:D2AE` | Refresh falling terrain. |
| `82:D2B9` | `08 D5` | `82` | `82:D508` | `82:D2B8` | Test origin on landing. |
| `82:D2F8` | `74 81 82` | encoded | `82:8174` | `82:D2F7` | Subtract drag and integrate. |
| `82:D2FE` | `95 81 82` | encoded | `82:8195` | `82:D2FD` | Add drag and integrate. |
| `82:D302` | `BE 91 84` | encoded | `84:91BE` | `82:D301` | Refresh sliding terrain. |
| `82:D334` | `07 8F 84` | encoded | `84:8F07` | `82:D333` | Select the unfolding sequence. |
| `82:D33C` | `EA 8E 84` | encoded | `84:8EEA` | `82:D33B` | Advance it on the same visit. |
| `82:D365` | `A0 90 84` | encoded | `84:90A0` | `82:D364` | First opening probe. |
| `82:D380` | `A0 90 84` | encoded | `84:90A0` | `82:D37F` | Second opening probe. |
| `82:D38E` | `EA 8E 84` | encoded | `84:8EEA` | `82:D38D` | Advance unfolding before the entry test. |
| `82:D3B8` | `0A 82 82` | encoded | `82:820A` | `82:D3B7` | Integrate both step words. |
| `82:D3BC` | `BE 91 84` | encoded | `84:91BE` | `82:D3BB` | Resolve step terrain. |
| `82:D3C0` | `08 D5` | `82` | `82:D508` | `82:D3BF` | Test the post-step center. |
| `82:D3D2` | `03 9B 84` | encoded | `84:9B03` | `82:D3D1` | Temporary attack contact. |
| `82:D3F4` | `07 8F 84` | encoded | `84:8F07` | `82:D3F3` | Roll after unfolding. |
| `82:D419` | `A0 90 84` | encoded | `84:90A0` | `82:D418` | Unfolding support probe. |
| `82:D43D` | `07 8F 84` | encoded | `84:8F07` | `82:D43C` | Enter ordinary falling. |
| `82:D44D` | `EA 8E 84` | encoded | `84:8EEA` | `82:D44C` | Advance the rolling sequence. |
| `82:D46A` | `3E 82 82` | encoded | `82:823E` | `82:D469` | Move horizontally only. |
| `82:D46E` | `BE 91 84` | encoded | `84:91BE` | `82:D46D` | Refresh rolling terrain. |
| `82:D48C` | `A0 90 84` | encoded | `84:90A0` | `82:D48B` | Forward support probe. |
| `82:D49F` | `A0 90 84` | encoded | `84:90A0` | `82:D49E` | First vertical obstacle probe. |
| `82:D4AB` | `A0 90 84` | encoded | `84:90A0` | `82:D4AA` | Second vertical obstacle probe. |
| `82:D4DE` | `07 8F 84` | encoded | `84:8F07` | `82:D4DD` | Fall after rolling. |
| `82:D4E5` | `07 8F 84` | encoded | `84:8F07` | `82:D4E4` | Begin turning. |
| `82:D4EE` | `EA 8E 84` | encoded | `84:8EEA` | `82:D4ED` | Advance turning. |
| `82:D500` | `07 8F 84` | encoded | `84:8F07` | `82:D4FF` | Resume travel after turning. |
| `82:D50D` | `A0 90 84` | encoded | `84:90A0` | `82:D50C` | Sample the origin. |
| `82:D250` | `48 CD` | `86` | `86:CD48` | `82:D24F` | Falling and unfolding descriptor. The word assumes the normal data bank $86. |
| `82:D285` | `52 CD` | `86` | `86:CD52` | `82:D284` | Direct rolling descriptor. The word assumes the normal data bank $86. |
| `82:D3CB` | `5C CD` | `86` | `86:CD5C` | `82:D3CA` | Temporary attack descriptor. The word assumes the normal data bank $86. |
| `82:D3D8` | `48 CD` | `86` | `86:CD48` | `82:D3D7` | Restore the ordinary descriptor after extended contact. The word assumes the normal data bank $86. |
| `82:D3EB` | `52 CD` | `86` | `86:CD52` | `82:D3EA` | Use rolling collision following unfolding. The word assumes the normal data bank $86. |
| `82:D4CD` | `48 CD` | `86` | `86:CD48` | `82:D4CC` | Fall from rolling with ordinary collision. The word assumes the normal data bank $86. |
| `82:D3A5` | `5F CD` | `86` | `86:CD5F` | `82:D3A4` | Horizontal step base. Index one starts one byte beyond this operand. The word assumes the normal data bank $86. |
| `82:D3AF` | `65 CD` | `86` | `86:CD65` | `82:D3AE` | Upward step base. Index one starts one byte beyond this operand. The word assumes the normal data bank $86. |
| `82:D40A` | `6C CD` | `86` | `86:CD6C` | `82:D409` | Horizontal support offsets, indexed from zero. The word assumes the normal data bank $86. |
| `82:D414` | `73 CD` | `86` | `86:CD73` | `82:D413` | Vertical support offsets, indexed from zero. The word assumes the normal data bank $86. |
| `84:9E26` | `37 EF` | `86` | `86:EF37` | `84:9E25` | Absolute indexed operand for the shared response directory and its row bytes in DBR $86. |
| `84:9E41` | `37 EF` | `86` | `86:EF37` | `84:9E40` | Absolute indexed operand for the shared response directory and its row bytes in DBR $86. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Normal enemy dispatch from a $40-byte slot

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; The normal entry has saved +$05 and +$08 in +$22 and +$24. SEP restores byte A while X is already a byte.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear only bit 7 of the previous visibility byte.
80:D556   8   8   LDA $0A           ; ID $27 doubles to $4E.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the word at $80:F8F3 plus $4E, then transfer within bank $80.
```

### 80:FA8A

Bank $80 bridge for Ball de Voux

```asm
; Source    M   X   Instruction       Interpretation
80:FA8A   8   8   JSL $82D1DE       ; The long call enters the bank $82 controller with byte A and indices.
80:FA8E   8   8   RTS               ; Normal display and direct removal return with byte indices. The linked release route can return with X16. RTS has the same encoding in both cases.
```

### 82:D1DE

State first, contact second, weapon result before the destruction latch

```asm
; Source    M   X   Instruction       Interpretation
82:D1DE   8   8   LDA $33
82:D1E0   8   8   TSB $11           ; Merge the saved mask back into the flags before this visit.
82:D1E2   8   8   LDX $01           ; The primary state is an even byte offset in +$01.
82:D1E4   8   8   JSR ($D223,X)     ; The four bank $82 targets all return to the same contact pass.
82:D1E7   8   8   JSL $849B03       ; The standard body can contact the player or ride after state logic.
82:D1EB   8   8   JSL $849B43       ; Check weapons against the current descriptor and prior visibility.
82:D1EF   8   8   BEQ $82:D20D      ; A zero result bypasses the hit-specific path.
82:D1F1   8   8   LDA #$0E
82:D1F3   8   8   TRB $11           ; Clear bits $0E on a nonzero weapon result.
82:D1F5   8   8   LDA $27
82:D1F7   8   8   AND #$7F          ; Ignore bit 7 when testing remaining HP.
82:D1F9   8   8   BNE $82:D20D      ; A nonlethal hit still permits a pending self-destruct.
82:D1FB   8   8   LDA #$01
82:D1FD   8   8   JSL $84A37F       ; Only the lethal weapon path draws from drop group one.
82:D201   8   8   JSL $84A4AB       ; Both kinds of destruction request the centered effect.
82:D205   8   8   LDA $0B
82:D207   8   8   BNE $82:D21F      ; A nonzero subtype chooses linked release after the effect.
82:D209   8   8   JML $828398       ; Subtype zero bypasses the linked-byte clear.
```

### 82:D20D

No lethal weapon result, then self-destruct or distance checks

```asm
; Source    M   X   Instruction       Interpretation
82:D20D   8   8   LDA $34
82:D20F   8   8   BNE $82:D201      ; An embedded actor branches to the common effect, skipping the drop attempt.
82:D211   8   8   JSL $82806E       ; The wide check retains camera-relative X in [-64,319] and Y in [-64,287]. Outside that rectangle carry is set.
82:D215   8   8   BCS $82:D21B      ; Offscreen retirement skips the destruction effect.
82:D217   8   8   JML $8280B4       ; The submission test accepts X in [-32,287] and Y in [-16,239]. These ranges assume ordinary camera-relative displacements.
```

### 82:D21B

Offscreen and destruction releases share the subtype rule

```asm
; Source    M   X   Instruction       Interpretation
82:D21B   8   8   LDA $0B
82:D21D   8   8   BEQ $82:D209      ; Subtype zero clears the slot alone.
82:D21F   8   8   JML $828387       ; A nonzero subtype uses the +$0C word to clear a linked byte when present.
```

### 82:D22B

Initialize the fall state before subtype-specific overrides

```asm
; Source    M   X   Instruction       Interpretation
82:D22B   8   8   JSL $82827D       ; Common setup establishes mode 2, response row 3 and zero velocity.
82:D22F   8   8   LDA $11
82:D231   8   8   AND #$0E
82:D233   8   8   STA $33           ; Save only bits $0E from the initialized flags.
82:D235   8   8   LDA #$06
82:D237   8   8   STA $12           ; Select submission queue offset six.
82:D239   8   8   STZ $34           ; Clear the self-destruct latch.
82:D23B   8   8   LDA #$01
82:D23D   8   8   STA $26           ; Set contact damage to one.
82:D23F   8   8   LDA #$04
82:D241   8   8   STA $27           ; Start with four HP.
82:D243   8   8   LDA #$02
82:D245   8   8   JSL $848F07       ; Select sequence two before testing the subtype.
82:D249   8   8   LDA #$FF
82:D24B   8   8   STA $2F           ; Begin airborne with $FF.
82:D24D   8   8   REP #$20
82:D24F  16   8   LDA #$CD48
82:D252  16   8   STA $20           ; Install the ordinary descriptor at $86:CD48.
82:D254  16   8   SEP #$20
82:D256   8   8   LDA #$30
82:D258   8   8   STA $1E           ; Downward acceleration is $30 subpixels per update.
82:D25A   8   8   LDA $0B
82:D25C   8   8   BEQ $82:D28B      ; Zero leaves the resource facing unchanged. The next visit enters the fall table.
```

### 82:D25E

Face the player for a nonzero argument and choose rolling on bit 7

```asm
; Source    M   X   Instruction       Interpretation
82:D25E   8   8   REP #$20
82:D260  16   8   LDA $0BAD
82:D263  16   8   SEC
82:D264  16   8   SBC $05           ; Subtract actor X from player X as unsigned words. Equality sets carry.
82:D266  16   8   SEP #$20
82:D268   8   8   LDA #$00
82:D26A   8   8   ROR A             ; Move carry to bit 7 then bit 6.
82:D26B   8   8   ROR A
82:D26C   8   8   TSB $11           ; OR that bit into the existing flags. This operation alone cannot clear a preset right-facing bit.
82:D26E   8   8   LDA $0B
82:D270   8   8   BPL $82:D28B      ; A positive nonzero subtype stays in fall mode.
82:D272   8   8   LDA #$00
82:D274   8   8   JSL $848F07       ; Bit 7 chooses sequence zero. Keep its entry marker for the first roll update.
82:D278   8   8   LDA #$06
82:D27A   8   8   STA $01           ; Select mode six without calling the rolling routine on this visit.
82:D27C   8   8   STZ $2F           ; Ground the initial rolling entry.
82:D27E   8   8   LDA #$01
82:D280   8   8   STA $28           ; Rolling uses weapon response row one.
82:D282   8   8   REP #$20
82:D284  16   8   LDA #$CD52
82:D287  16   8   STA $20           ; Replace the collision descriptor with $86:CD52.
82:D289  16   8   SEP #$20
82:D28B   8   8   RTS               ; All three entry classes return to the common contact pass.
```

### 82:D28C

Fall and deceleration table

```asm
; Source    M   X   Instruction       Interpretation
82:D28C   8   8   LDX $02           ; Use +$02 as an even byte offset, distinct from the mode at +$01.
82:D28E   8   8   JMP ($D291,X)     ; The two-word table ends immediately before $D295.
```

### 82:D295

Falling physics, literal comparison and bounce

```asm
; Source    M   X   Instruction       Interpretation
82:D295   8   8   JSL $848EEA       ; Advance the sequence before applying gravity.
82:D299   8   8   JSL $8281E8       ; Subtract +$1E from signed upward velocity then integrate both axes.
82:D29D   8   8   REP #$20
82:D29F  16   8   LDA #$001C        ; The immediate word is $001C. This instruction never reads the upward velocity.
82:D2A2  16   8   CMP #$FB00
82:D2A5  16   8   BPL $82:D2AC      ; The comparison computes $051C with N clear, so the store at $D2AA is skipped.
82:D2A7  16   8   LDA #$FB00
82:D2AA  16   8   STA $1C
82:D2AC  16   8   SEP #$20
82:D2AE   8   8   JSL $8491BE       ; Refresh contact bits with the ordinary descriptor.
82:D2B2   8   8   LDA $2B
82:D2B4   8   8   AND #$04
82:D2B6   8   8   BEQ $82:D2F0      ; Only contact bit 2 permits the landing test.
82:D2B8   8   8   JSR $D508         ; Sample at the origin and latch self-destruction if embedded.
82:D2BB   8   8   LDA #$02
82:D2BD   8   8   STA $02           ; Tentatively enter the deceleration phase.
82:D2BF   8   8   REP #$20
82:D2C1  16   8   LDA $1C           ; Now read the actual upward word.
82:D2C3  16   8   CMP #$FD80
82:D2C6  16   8   BPL $82:D2D2      ; Test bit 15 of (upward minus $FD80) modulo 65536. Equality takes the ground path.
82:D2C8  16   8   LDA #$0200
82:D2CB  16   8   STA $1C           ; A negative comparison result replaces the upward speed with $0200.
82:D2CD  16   8   SEP #$20
82:D2CF   8   8   STZ $02           ; Resume fall phase zero after the bounce.
82:D2D1   8   8   RTS
```

### 82:D2D2

Begin a supported slowdown or return directly without floor contact

```asm
; Source    M   X   Instruction       Interpretation
82:D2D2  16   8   SEP #$20          ; The branch from $D2C6 arrives with a word accumulator.
82:D2D4   8   8   STZ $2F           ; Clear airborne state.
82:D2D6   8   8   LDA $11
82:D2D8   8   8   ASL A
82:D2D9   8   8   ASL A             ; Shift facing bit 6 into carry.
82:D2DA   8   8   REP #$20
82:D2DC  16   8   LDA #$0180
82:D2DF  16   8   BCS $82:D2E4      ; Keep +384 when facing right, otherwise use -384.
82:D2E1  16   8   LDA #$FE80
82:D2E4  16   8   STA $1A
82:D2E6  16   8   STZ $1C           ; Clear the upward word.
82:D2E8  16   8   SEP #$20
82:D2EA   8   8   STZ $1E           ; Zero the gravity byte, then set drag separately.
82:D2EC   8   8   LDA #$06
82:D2EE   8   8   STA $1F           ; Six subpixels per visit exhaust the initial speed after 64 uninterrupted updates.
82:D2F0   8   8   RTS               ; The missing-floor branch from $D2B6 also returns here.
```

### 82:D2F1

Choose the drag helper by facing

```asm
; Source    M   X   Instruction       Interpretation
82:D2F1   8   8   LDA $11
82:D2F3   8   8   AND #$40
82:D2F5   8   8   BEQ $82:D2FD      ; A clear bit 6 selects the left-facing helper.
82:D2F7   8   8   JSL $828174       ; The right-facing helper subtracts drag before moving.
82:D2FB   8   8   BRA $82:D301      ; Join at terrain resolution.
```

### 82:D2FD

Slide, reflect at either side and switch to unfolding at rest

```asm
; Source    M   X   Instruction       Interpretation
82:D2FD   8   8   JSL $828195       ; The left-facing helper adds drag before moving.
82:D301   8   8   JSL $8491BE       ; Resolve terrain after movement.
82:D305   8   8   LDA $2B
82:D307   8   8   AND #$03
82:D309   8   8   BEQ $82:D31D      ; Either low contact bit requests reflection.
82:D30B   8   8   REP #$20
82:D30D  16   8   LDA $1A
82:D30F  16   8   EOR #$FFFF
82:D312  16   8   INC A
82:D313  16   8   STA $1A           ; Negate the entire velocity word.
82:D315  16   8   SEP #$20
82:D317   8   8   LDA $11
82:D319   8   8   EOR #$40
82:D31B   8   8   STA $11           ; Toggle facing in the same visit.
82:D31D   8   8   LDA $2B
82:D31F   8   8   AND #$04
82:D321   8   8   BEQ $82:D340      ; Loss of floor contact interrupts deceleration.
82:D323   8   8   REP #$20
82:D325  16   8   LDA $1A           ; Read the entire speed word. The following SEP preserves Z.
82:D327  16   8   SEP #$20
82:D329   8   8   BNE $82:D33B      ; Keep animating if motion remains.
82:D32B   8   8   LDA #$04
82:D32D   8   8   STA $01           ; At zero speed, switch to mode four.
82:D32F   8   8   STZ $02
82:D331   8   8   LDA #$01
82:D333   8   8   JSL $848F07       ; Select sequence one.
82:D337   8   8   LDA #$80
82:D339   8   8   TRB $17           ; Consume its initial entry marker before the ordinary advance.
82:D33B   8   8   JSL $848EEA       ; Advance even on the visit that selected unfolding.
82:D33F   8   8   RTS
```

### 82:D340

Resume falling when the deceleration path loses support

```asm
; Source    M   X   Instruction       Interpretation
82:D340   8   8   STZ $1C           ; Clear the low and high upward bytes separately. Preserve horizontal speed.
82:D342   8   8   STZ $1D
82:D344   8   8   LDA #$30
82:D346   8   8   STA $1E           ; Restore $30 acceleration.
82:D348   8   8   STZ $02           ; Return to subphase zero without changing the primary mode.
82:D34A   8   8   RTS
```

### 82:D34B

One-time facing test before the unfolding sequence

```asm
; Source    M   X   Instruction       Interpretation
82:D34B   8   8   LDA $02
82:D34D   8   8   BNE $82:D38D      ; Skip the two opening probes once +$02 is nonzero.
82:D34F   8   8   INC $02           ; The substate is a boolean here, not a table displacement.
82:D351   8   8   LDA $11
82:D353   8   8   ASL A
82:D354   8   8   ASL A
82:D355   8   8   LDA $CD6C
82:D358   8   8   BCS $82:D35D      ; Use X offset +9 for bit 6 set, otherwise -9.
82:D35A   8   8   EOR #$FF
82:D35C   8   8   INC A
82:D35D   8   8   STA $29
82:D35F   8   8   LDA $CD73
82:D362   8   8   STA $2A           ; The first Y offset is 12.
82:D364   8   8   JSL $8490A0
82:D368   8   8   CMP #$34
82:D36A   8   8   BCC $82:D387      ; Material below $34 reverses facing immediately.
82:D36C   8   8   LDA $11
82:D36E   8   8   ASL A
82:D36F   8   8   ASL A
82:D370   8   8   LDA $CD6D         ; If the first probe was solid, test X offset +40 or -40.
82:D373   8   8   BCS $82:D378
82:D375   8   8   EOR #$FF
82:D377   8   8   INC A
82:D378   8   8   STA $29
82:D37A   8   8   LDA $CD74
82:D37D   8   8   STA $2A           ; The second Y offset is 18.
82:D37F   8   8   JSL $8490A0
82:D383   8   8   CMP #$34
82:D385   8   8   BCS $82:D38D      ; Keep the current facing only if both samples are at least $34.
82:D387   8   8   LDA $11
82:D389   8   8   EOR #$40
82:D38B   8   8   STA $11           ; A single failed sample toggles bit 6 once.
```

### 82:D38D

Consume an entry marker and perform a discrete unfold step

```asm
; Source    M   X   Instruction       Interpretation
82:D38D   8   8   JSL $848EEA       ; Advance before looking at the entry bit.
82:D391   8   8   LDA $17
82:D393   8   8   BPL $82:D400      ; A held step still checks support but skips movement and extended contact.
82:D395   8   8   AND #$7F
82:D397   8   8   STA $17           ; Acknowledge the marker before processing the low nibble.
82:D399   8   8   LDA $0F
82:D39B   8   8   AND #$0F          ; Extract the step number independently of bits 6 and 7.
82:D39D   8   8   BEQ $82:D3C2      ; Step zero bypasses the movement lookup and embedded check.
82:D39F   8   8   TAX
82:D3A0   8   8   LDA $11
82:D3A2   8   8   ASL A
82:D3A3   8   8   ASL A
82:D3A4   8   8   LDA $CD5F,X       ; Index from one. The first X byte is at $86:CD60. Positive step sizes are mirrored when bit 6 is clear.
82:D3A7   8   8   BCS $82:D3AC
82:D3A9   8   8   EOR #$FF
82:D3AB   8   8   INC A
82:D3AC   8   8   STA $1B           ; The signed step becomes the high byte of horizontal speed.
82:D3AE   8   8   LDA $CD65,X       ; The first upward byte is at $86:CD66. For indices 1 through 6 the pairs are (3,5), (8,10), (5,10), (17,6), (10,0), (0,0). Before collision adjustment this totals 43 horizontal and 31 upward pixels.
82:D3B1   8   8   STA $1D
82:D3B3   8   8   STZ $1A           ; Clear both fractional speed bytes for whole-pixel steps.
82:D3B5   8   8   STZ $1C
82:D3B7   8   8   JSL $82820A       ; Integrate both axes once, without adding gravity.
82:D3BB   8   8   JSL $8491BE       ; Resolve terrain before sampling the resulting origin.
82:D3BF   8   8   JSR $D508         ; Latch self-destruction on a blocked center. The state can still process its other flags.
```

### 82:D3C2

Brief extended contact followed by the terminal flag test

```asm
; Source    M   X   Instruction       Interpretation
82:D3C2   8   8   LDA $0F
82:D3C4   8   8   BIT #$40          ; Bit 6 requests a contact check. For uninterrupted sequence one the seven pulses are on advances 20, 24, 28, 32, 36, 40 and 44, counting $D33B as advance one.
82:D3C6   8   8   BEQ $82:D3DE
82:D3C8   8   8   REP #$20
82:D3CA  16   8   LDA #$CD5C
82:D3CD  16   8   STA $20           ; Use the four-byte extended descriptor for this call only.
82:D3CF  16   8   SEP #$20
82:D3D1   8   8   JSL $849B03       ; Check player or ride contact. No weapon receiver runs inside this override.
82:D3D5   8   8   REP #$20
82:D3D7  16   8   LDA #$CD48
82:D3DA  16   8   STA $20           ; Restore the ordinary body descriptor before testing bit 7.
82:D3DC  16   8   SEP #$20
82:D3DE   8   8   LDA $0F
82:D3E0   8   8   BPL $82:D400      ; A clear terminal bit continues to the support probe.
82:D3E2   8   8   LDA #$06
82:D3E4   8   8   STA $01           ; Uninterrupted sequence one reaches its terminal flag on advance 92 and selects rolling for the common contact pass.
82:D3E6   8   8   STZ $02
82:D3E8   8   8   REP #$20
82:D3EA  16   8   LDA #$CD52
82:D3ED  16   8   STA $20           ; Install the rolling descriptor.
82:D3EF  16   8   SEP #$20
82:D3F1   8   8   LDA #$00
82:D3F3   8   8   JSL $848F07       ; Select sequence zero.
82:D3F7   8   8   LDA #$80
82:D3F9   8   8   TRB $17           ; Suppress its first movement marker here, unlike a direct rolling placement.
82:D3FB   8   8   LDA #$01
82:D3FD   8   8   STA $28           ; Use response row one before returning.
82:D3FF   8   8   RTS
```

### 82:D400

Per-visit support probe for nonterminal unfolding

```asm
; Source    M   X   Instruction       Interpretation
82:D400   8   8   LDA $0F
82:D402   8   8   AND #$0F          ; The same low nibble selects support offsets, including index zero.
82:D404   8   8   TAX
82:D405   8   8   LDA $11
82:D407   8   8   ASL A
82:D408   8   8   ASL A
82:D409   8   8   LDA $CD6C,X       ; For indices zero through six the X magnitudes are 9, 40, 32, 28, 10, 0 and 0.
82:D40C   8   8   BCS $82:D411
82:D40E   8   8   EOR #$FF
82:D410   8   8   INC A
82:D411   8   8   STA $29
82:D413   8   8   LDA $CD73,X       ; The corresponding Y offsets are 12, 18, 28, 38, 44, 45 and 45.
82:D416   8   8   STA $2A
82:D418   8   8   JSL $8490A0
82:D41C   8   8   CMP #$00
82:D41E   8   8   BEQ $82:D428      ; Material zero starts a fall.
82:D420   8   8   CMP #$34
82:D422   8   8   BCS $82:D440      ; Values at least $34 retain support.
82:D424   8   8   CMP #$0D
82:D426   8   8   BCC $82:D440      ; Values $01 through $0C also retain support. Values $0D through $33 fall.
82:D428   8   8   LDA #$02
82:D42A   8   8   STA $01           ; Resume mode two and clear the subphase.
82:D42C   8   8   STZ $02
82:D42E   8   8   REP #$20
82:D430  16   8   STZ $1A           ; Zero both velocity words.
82:D432  16   8   STZ $1C
82:D434  16   8   SEP #$20
82:D436   8   8   LDA #$30
82:D438   8   8   STA $1E           ; Restore gravity. This route does not explicitly write +$2F.
82:D43A   8   8   LDA #$02
82:D43C   8   8   JSL $848F07       ; Use sequence two, unlike a fall from rolling.
82:D440   8   8   RTS
```

### 82:D441

Rolling table

```asm
; Source    M   X   Instruction       Interpretation
82:D441   8   8   LDX $02           ; Use the even subphase from +$02.
82:D443   8   8   JMP ($D446,X)     ; Three bank-local words select travel, turn setup or turn progress.
```

### 82:D44C

Roll only on a new entry, but check support every visit

```asm
; Source    M   X   Instruction       Interpretation
82:D44C   8   8   JSL $848EEA       ; Advance sequence zero. A direct placement consumes a seven-pixel step on its first rolling visit. A transition that cleared the marker waits until advance 12 for a six-pixel step.
82:D450   8   8   LDA $17
82:D452   8   8   BPL $82:D46D      ; A nonnegative marker skips the X update only.
82:D454   8   8   LDA #$80
82:D456   8   8   TRB $17           ; Consume bit 7 exactly once.
82:D458   8   8   LDA $11
82:D45A   8   8   ASL A
82:D45B   8   8   ASL A
82:D45C   8   8   LDA $0F
82:D45E   8   8   AND #$7F          ; The low seven flag bits give an unsigned whole-pixel step before facing.
82:D460   8   8   BCS $82:D465      ; Carry still holds original facing bit 6.
82:D462   8   8   EOR #$FF
82:D464   8   8   INC A
82:D465   8   8   STA $1B           ; Store the signed step in the high byte.
82:D467   8   8   STZ $1A
82:D469   8   8   JSL $82823E       ; Integrate X only.
82:D46D   8   8   JSL $8491BE       ; Refresh terrain even on a held entry.
82:D471   8   8   LDA $2B
82:D473   8   8   BIT #$04
82:D475   8   8   BEQ $82:D4BC      ; Loss of floor bit 2 takes priority over the side test.
82:D477   8   8   AND #$03
82:D479   8   8   BNE $82:D498      ; Either side bit skips the forward probe and enters the obstacle test.
82:D47B   8   8   LDA #$38
82:D47D   8   8   STA $2A           ; Probe 56 pixels below the origin.
82:D47F   8   8   LDA $11
82:D481   8   8   ASL A
82:D482   8   8   ASL A
82:D483   8   8   LDA #$10
82:D485   8   8   BCS $82:D489
82:D487   8   8   LDA #$F0
82:D489   8   8   STA $29           ; The X offset is 16 pixels in the facing direction.
82:D48B   8   8   JSL $8490A0
82:D48F   8   8   CMP #$00
82:D491   8   8   BEQ $82:D498      ; Zero initiates an obstacle check.
82:D493   8   8   CMP #$0E
82:D495   8   8   BEQ $82:D498      ; Only $0E does the same among nonzero materials. This differs from the unfolding support rule.
82:D497   8   8   RTS
```

### 82:D498

Distinguish a turn from a blocked body

```asm
; Source    M   X   Instruction       Interpretation
82:D498   8   8   STZ $29           ; Use the actor X coordinate for both probes.
82:D49A   8   8   LDA #$10
82:D49C   8   8   STA $2A
82:D49E   8   8   JSL $8490A0       ; Sample 16 pixels below the actor.
82:D4A2   8   8   CMP #$34
82:D4A4   8   8   BCS $82:D4B2      ; A solid first sample skips the second read.
82:D4A6   8   8   LDA #$20
82:D4A8   8   8   STA $2A
82:D4AA   8   8   JSL $8490A0       ; Otherwise sample 32 pixels below.
82:D4AE   8   8   CMP #$34
82:D4B0   8   8   BCC $82:D4B7      ; Two samples below $34 schedule a turn.
82:D4B2   8   8   LDA #$01
82:D4B4   8   8   STA $34           ; Either solid probe latches self-destruction before the common contact and weapon checks.
82:D4B6   8   8   RTS
```

### 82:D4B7

Defer the turn by one dispatch

```asm
; Source    M   X   Instruction       Interpretation
82:D4B7   8   8   LDA #$02
82:D4B9   8   8   STA $02           ; Select subphase two. The turn sequence has not started yet.
82:D4BB   8   8   RTS
```

### 82:D4BC

Falling transition specific to lost rolling support

```asm
; Source    M   X   Instruction       Interpretation
82:D4BC   8   8   LDA #$02
82:D4BE   8   8   STA $01           ; Switch to mode two, subphase zero.
82:D4C0   8   8   STZ $02
82:D4C2   8   8   LDA #$03
82:D4C4   8   8   STA $28           ; Restore weapon response row three in this visit.
82:D4C6   8   8   REP #$20
82:D4C8  16   8   STZ $1A           ; Clear both motion words.
82:D4CA  16   8   STZ $1C
82:D4CC  16   8   LDA #$CD48
82:D4CF  16   8   STA $20           ; Restore the ordinary descriptor.
82:D4D1  16   8   SEP #$20
82:D4D3   8   8   LDA #$30
82:D4D5   8   8   STA $1E           ; Restore $30 gravity.
82:D4D7   8   8   LDA #$FF
82:D4D9   8   8   STA $2F           ; Write $FF to the airborne byte.
82:D4DB   8   8   LDA #$04
82:D4DD   8   8   JSL $848F07       ; Start sequence four. Its 48-tick run links into sequence two.
82:D4E1   8   8   RTS
```

### 82:D4E2

Start a turn without moving

```asm
; Source    M   X   Instruction       Interpretation
82:D4E2   8   8   LDA #$03
82:D4E4   8   8   JSL $848F07       ; Select sequence three.
82:D4E8   8   8   LDA #$04
82:D4EA   8   8   STA $02           ; Use subphase four on the next dispatch.
82:D4EC   8   8   RTS
```

### 82:D4ED

Wait for the turn terminator before reversing

```asm
; Source    M   X   Instruction       Interpretation
82:D4ED   8   8   JSL $848EEA       ; Advance the turn without calling terrain movement.
82:D4F1   8   8   LDA $0F
82:D4F3   8   8   BPL $82:D507      ; A nonterminal flag preserves facing and phase. Sequence three first sets the terminal bit on its twelfth advance.
82:D4F5   8   8   LDA $11
82:D4F7   8   8   EOR #$40
82:D4F9   8   8   STA $11           ; Toggle horizontal facing at the terminal flag.
82:D4FB   8   8   STZ $02           ; Resume rolling phase zero.
82:D4FD   8   8   LDA #$00
82:D4FF   8   8   JSL $848F07
82:D503   8   8   LDA #$80
82:D505   8   8   TRB $17           ; Suppress the first entry marker after restarting sequence zero.
82:D507   8   8   RTS
```

### 82:D508

Shared center test after a landing or unfold displacement

```asm
; Source    M   X   Instruction       Interpretation
82:D508   8   8   STZ $29           ; Clear both signed offsets so the origin itself is sampled.
82:D50A   8   8   STZ $2A
82:D50C   8   8   JSL $8490A0
82:D510   8   8   CMP #$34
82:D512   8   8   BCC $82:D518      ; The unsigned threshold is $34.
82:D514   8   8   LDA #$01
82:D516   8   8   STA $34           ; Request destruction after the ordinary contact checks.
82:D518   8   8   RTS
```

### 82:B88F

Dynamic source of subtype zero in the introductory stage

```asm
; Source    M   X   Instruction       Interpretation
82:B88F   8   8   LDA $33
82:B891   8   8   TSB $11
82:B893   8   8   JSL $82806E       ; The separate actor $22 reaches its state table inside the active bounds.
82:B897   8   8   BCS $82:B89E
82:B899   8   8   LDX $01           ; Its primary mode is also a byte displacement.
82:B89B   8   8   JMP ($B8CC,X)     ; Offset $0C selects the child release window at $BA48.
```

### 82:BA48

Actor $22 checks for an immediate child on entry

```asm
; Source    M   X   Instruction       Interpretation
82:BA48   8   8   LDA $02
82:BA4A   8   8   BNE $82:BA65      ; Later visits bypass the first request.
82:BA4C   8   8   INC $02           ; Use the parent subphase as an entry gate.
82:BA4E   8   8   LDA #$78
82:BA50   8   8   STA $34           ; Load 120 visits before the second check.
82:BA52   8   8   LDA #$27
82:BA54   8   8   STA $0A           ; Temporarily substitute ID $27 in the parent for the counting service.
82:BA56   8   8   JSL $84A1D0       ; Y returns twice the number of other occupied slots matching $27.
82:BA5A   8   8   LDA #$22
82:BA5C   8   8   STA $0A           ; Restore parent ID $22 before deciding to spawn.
82:BA5E   8   8   CPY #$03          ; The count is even. Values zero and two permit an attempt and four already fails.
82:BA60   8   8   BCS $82:BA65
82:BA62   8   8   JSR $BC22         ; Request a new ordinary enemy only when fewer than two others match.
```

### 82:BA65

Countdown and independent final request

```asm
; Source    M   X   Instruction       Interpretation
82:BA65   8   8   DEC $34           ; Decrement even on the initializing visit, leaving 119. The allocator returns X16 on the request path. The skip path has X8 and this decrement is width independent.
82:BA67   8   8   BNE $82:BA86      ; Intermediate updates do not retry an initially rejected request.
82:BA69   8   8   LDA #$27
82:BA6B   8   8   STA $0A           ; Temporarily select $27 again at expiry.
82:BA6D   8   8   JSL $84A1D0       ; Count again. This service normalizes both return widths to bytes.
82:BA71   8   8   LDA #$22
82:BA73   8   8   STA $0A           ; Restore $22 before the second threshold test.
82:BA75   8   8   CPY #$03
82:BA77   8   8   BCS $82:BA7C      ; The identical limit applies even if the first attempt failed.
82:BA79   8   8   JSR $BC22         ; Second and last allocation opportunity during this window.
```

### 82:BA7C

Leave the release window unconditionally

```asm
; Source    M   X   Instruction       Interpretation
82:BA7C   8   8   LDA #$06
82:BA7E   8   8   STA $01           ; Return the parent to phase six whether the last attempt succeeded, failed or was skipped.
82:BA80   8   8   STZ $02           ; Clear the one-time gate.
82:BA82   8   8   LDA #$3C
82:BA84   8   8   STA $34           ; Reuse the parent counter for 60 visits. These stores are independent of the returned index width.
```

### 82:BC22

Reserve a regular enemy slot

```asm
; Source    M   X   Instruction       Interpretation
82:BC22   8   8   JSL $828321       ; The common allocator scans fifteen $40-byte records at $0E68 through $11E8 and returns a byte result with X16.
```

### 82:BC26

Initialize an independent falling actor in the returned slot

```asm
; Source    M   X   Instruction       Interpretation
82:BC26   8  16   BNE $82:BC47      ; On failure skip every child write.
82:BC28   8  16   INC $0000,X       ; Claim the free status byte.
82:BC2B   8  16   LDA #$27
82:BC2D   8  16   STA $000A,X       ; The new record selects actor $27 in the regular enemy directory.
82:BC30   8  16   STZ $000B,X       ; Subtype zero selects the falling path and direct removal.
82:BC33   8  16   REP #$20
82:BC35  16  16   LDA $05
82:BC37  16  16   CLC
82:BC38  16  16   ADC #$001D
82:BC3B  16  16   STA $0005,X       ; Copy the parent integer X plus 29.
82:BC3E  16  16   LDA $08
82:BC40  16  16   CLC
82:BC41  16  16   ADC #$001B
82:BC44  16  16   STA $0008,X       ; Copy the parent integer Y plus 27. This helper stores no parent link and copies no fractional coordinate.
82:BC47  16  16   SEP #$20          ; Only M is normalized. X stays wide across the local return.
82:BC49   8  16   RTS
```

### 84:A1D0

Interpret the parent limit as a list length in bytes

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30          ; Force both widths to sixteen before initializing the counters.
84:A1D2  16  16   LDY #$0000        ; Y is a byte displacement into a word list.
84:A1D5  16  16   LDX #$0E68
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a zero header word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare each ID against the substituted +$0A.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Write a candidate slot address before checking for self.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; Self does not advance Y, so its temporary write is outside the counted prefix.
84:A1F5  16  16   INY               ; Two increments per accepted match make Y even.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228        ; Stop before $1228.
84:A200  16  16   BCC $84:A1D8
84:A202  16  16   SEP #$30          ; Return with byte registers for the caller comparison.
84:A204   8   8   RTL
```

### 80:FA71

Source of the separate $22 dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:FA71   8   8   JSL $82B88F       ; Two stage 00 records select this controller. Its release state requests actor $27.
80:FA75   8   8   RTS               ; Return to the normal slot loop. RTS is independent of the index width on exit.
```

### 82:B9A5

Direct selection of the release state among producer actions

```asm
; Source    M   X   Instruction       Interpretation
82:B9A5   8   8   DEC $34
82:B9A7   8   8   BNE $82:B9B7      ; The decision waits for the parent countdown to expire.
82:B9A9   8   8   JSL $849086
82:B9AD   8   8   AND #$1F          ; The low five random bits select one of 32 bytes.
82:B9AF   8   8   TAX
82:B9B0   8   8   LDA $CBF8,X       ; The table at $86:CBF8 contains the literal mode displacement $0C.
82:B9B3   8   8   STA $01
82:B9B5   8   8   STZ $02           ; Clear the entry gate for the selected mode.
```

### 82:8387

Optional placement rearm and slot release

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; For a nonzero +$0B, read the linked offset as a word.
82:838D   8  16   BEQ $82:8398      ; Zero skips the indirect write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Clear one byte at $7E:0000 plus the linked offset.
82:8397   8  16   PLB
82:8398   8  16   REP #$20          ; The direct release path enters here with byte indices. Linked release has X16.
82:839A  16  16   STZ $00           ; Clear two header words and the visibility word. This leaves +$0C itself unchanged.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E
82:83A0  16  16   SEP #$20          ; Restore only byte A. X remains wide on the linked route.
82:83A2   8  16   RTL
```

### 82:80D9

Successful visibility test selects a pointer queue

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before checking queue capacity.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; The setup value is six.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Select the fourth word in the bank-local queue directory.
```

### 82:814A

Capacity check for the queue used by $27

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; At 32 queued addresses the slot remains visible but no pointer is appended.
82:8151   8   8   ASL A
82:8152   8   8   TAX
82:8153   8   8   REP #$20
82:8155  16   8   TDC
82:8156  16   8   STA $0A20,X       ; Store the direct-page address at $0A20 plus twice the count.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increment the byte counter at $00EB.
82:815E   8   8   RTL
```

### 84:9E10

How the selected response row becomes a weapon lookup

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E
84:9E15  16  16   LDA $000A,X       ; Read the attacking record ID, keeping only the low byte.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28           ; Read +$28 and mask out the adjacent probe byte.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the row selector to index a word directory.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Directory words are relative offsets. Rows one and three contain $0046 and $00A0.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon ID to the relative offset.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read one byte from the same base. The two effective rows start at $86:EF7D and $86:EFD7.
```

## Sources

- `docs/enemies/native/ball-de-voux-source.json`
- `docs/enemies/common-enemy-roster.md`
- `XSharp.Enemies.X1/Enemies/Functional/BallDeVoux.cs`
- `XSharp.Enemies.X1/Enemies/Functional/BallDeVouxMotion.cs`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp.Bosses.X1/BeeBladerMotion.cs`
- `XSharp.Tests/BallDeVouxPlacementTests.cs`
- `XSharp.Tests/BallDeVouxMotionTests.cs`
- `XSharp.Tests/BallDeVouxSourceTests.cs`
- `XSharp.Tests/IntroBeeBladerTests.cs`
- `tools/parity/audit_x1_lifetimes.py`

## Open questions

- BeeBlader.cs counts live content enemies. BeeBladerMotion.Attack compares that count directly with three. With exactly two matches the managed path allows an attempt, while the ROM count is already four and suppresses the attempt. The managed global capacity check also differs from a fifteen-slot search. IntroBeeBladerTests.DeploymentRechecksPopulationAndAnIntactDeckEndsTheFallEarly explicitly expects deployment with two on the final visit. Actual contention has not been measured.
- The lethal weapon path reaches the drop request even when the self-destruct latch was just set. BallDeVoux.OnExplode skips its drop whenever Motion.SelfDestruct is true. Simultaneous lethal contact and embedding have not been demonstrated in play.
- The sign-only landing branch differs from a signed less-than comparison for raw upward words $7D80 through $7FFF. This is a numerical edge case. Reaching those positive velocities on contact has not been established.
- All ten placements select direct rolling. The producer explains the zero-subtype path. No positive nonzero falling subtype is established by these records. Normal reset DBR $86 is assumed. The placement tests also cite a different ROM revision. No test, gameplay trace or cross-revision equivalence is claimed.
