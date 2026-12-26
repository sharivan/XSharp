# X2 — Actor $63 in the Serges Tank encounter

No $63 appears among 550 X2 type 3 placements. Stage $0A event index 69 (decimal) places $61 subtype 0 at ($0A40,$0170). The catalog and boss documentation associate that entry with Serges Tank. Its setup at $03:D218 requests $63 subtype 0, which in turn requests a same-ID subtype 2 follower holding a word back-pointer. The controller waits for a signal, fills health, coordinates four heights with component flags, gains contact and weapon checks after the outer phase changes, then handles a delayed defeat. The controlled allocation test joins the receiver at $02:CF35, file $014F35, to the defeat callback at $02:D045, file $015045. Both use D at the controller, DBR=$06, M8 X8 and decimal clear. Dialogue, debris, fall and landing precede the common task.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 record, $40-byte stride | +$00 | 1 | Activation byte tested by the scheduler. The allocator tests a full word. | `80:D1C9`, `03:D21C`, `02:CCF9` |
| Type 3 record, $40-byte stride | +$0A | 1 | Type 3 ID $63 stored first by $61 then by $63. | `80:D221`, `03:D221`, `02:CCFE` |
| Type 3 record, $40-byte stride | +$0B | 1 | Even subtype offset, zero for controller and 2 for follower. | `03:D224`, `02:CD03`, `02:CC84` |
| Controller direct page | +$01 | 1 | Phase offsets 0, 2, 4, 6 and 8 select introduction, component coordination, armed phase, defeat and exit. | `02:CC99`, `02:CCC6`, `02:CD60`, `02:CDD3`, `02:CF6C`, `02:D105` |
| Controller direct page | +$02 | 1 | Setup step then action offset. Action 8 tests a row in phase 2 and requests a projectile in phase 4. | `02:CCA8`, `02:CD1E`, `02:CDB3`, `02:CE47`, `02:CF1E`, `02:CF59`, `02:D038` |
| Controller direct page | +$03 | 1 | Nested step, usually 0 on entry and 2 while active. | `02:CE15`, `02:CE20`, `02:CE59`, `02:CEA5`, `02:CED3`, `02:CFBC`, `02:CFF4` |
| Controller direct page | +$05 | 2 | Horizontal pixel position sampled from tank X minus eight. | `02:CD34`, `02:CD8B`, `02:CEF6`, `02:D017` |
| Controller direct page | +$08 | 2 | Vertical pixel position starting at $0157. Moves in 30-pixel intervals. | `02:CD39`, `02:CDE2`, `02:CE7C`, `02:CF83`, `02:D01F` |
| Controller direct page | +$0F | 1 | Bit 7 permits restoration after hit reaction. | `02:CFCA` |
| Controller direct page | +$11 | 1 | Flags. Hit timer selectively sets or clears mask $0E. | `02:CCC0`, `02:D202`, `02:D20D`, `02:D215` |
| Controller direct page | +$1C | 2 | Signed vertical speed $0200 or $FE00 subtracted in native movement. | `02:CE2D`, `02:CE66`, `02:D0BF` |
| Type 3 record, $40-byte stride | +$20 | 2 | Configuration word $DBFD for controller and $DC07 for follower. | `02:CCF1`, `02:D15C` |
| Type 3 record, $40-byte stride | +$27 | 1 | Health count in bits 0 to 6. Fill sets bit 7 on each increment. Follower starts with 4. | `02:CC93`, `02:CCCC`, `02:CD55`, `02:CF41`, `02:D153` |
| Type 3 record, $40-byte stride | +$28 | 1 | Phase 4 contact parameter 9 or 5 according to flash timer. Follower starts at zero. | `02:CF2B`, `02:D155` |
| Controller direct page | +$2B | 1 | Post-collision bit 2 gates defeat progress. | `02:D0D9`, `02:D0DB` |
| Controller direct page | +$33 | 1 | Duration for fill, motion, row action, projectile action and defeat. Completion helper writes $FF for exit. | `02:CD22`, `02:CD42`, `02:CE33`, `02:CEA1`, `02:CFF0`, `02:D06C`, `02:D0E9`, `02:D120`, `2A:C07F` |
| Controller direct page | +$34 | 1 | Flash timer set to 60 and decremented on the hit update. Final helper reuses it. | `02:CF25`, `02:CF49`, `02:D1FC`, `02:D20F`, `2A:C065` |
| Controller direct page | +$35 | 1 | Saved +$11 bits for the final flash update. | `02:CCC4`, `02:D200`, `02:D213` |
| Controller direct page | +$36 | 1 | Cooldown decrements until zero. Row action sets 120 and projectile action sets 90. | `02:CDB1`, `02:CE41`, `02:CE9D`, `02:CF1C`, `02:CFEC` |
| Controller direct page | +$37 | 1 | Independent 60-update interruption timer. | `02:CECF`, `02:CEDB` |
| Controller direct page | +$38 | 1 | Interrupted action. | `02:CD9B`, `02:CEDF`, `02:CF51`, `02:CFCE` |
| Controller direct page | +$39 | 1 | Interrupted step. Reused for defeat and exit. | `02:CD9F`, `02:CEE3`, `02:CF55`, `02:CFD2`, `02:CF6E`, `02:D045`, `02:D10E` |
| Subtype 2 direct page | +$01 | 1 | Phase for initialization, tracking or passive return. | `02:D138`, `02:D143` |
| Subtype 2 direct page | +$02 | 1 | Commands 0, 2, 4, 6, 8 and $0A select sequences 3, 4, 0, 1, 2 and $1A. | `02:D17E`, `02:D182`, `02:D186`, `02:D188` |
| Subtype 2 direct page | +$03 | 1 | Command latch reset on command change and incremented once. | `02:D14D`, `02:D184`, `02:D1A8`, `02:D1EE` |
| Subtype 2 direct page | +$34 | 2 | Parent direct-page address. Word reads at parent +$05 and +$08 have no local liveness check. | `02:CD09`, `02:D16C`, `02:D16E`, `02:D173` |
| Shared encounter WRAM | $7FCD90 | 2 | Tank X sampled by controller. The controller chooses its own Y independently of $7FCD92. | `03:D26F`, `03:D275`, `02:CD2C`, `02:CD83`, `02:CEEE` |
| Shared encounter WRAM | $7FCD94 | 1 | Signal 1 releases introduction, 2 acknowledges completed fill, 3 enables phase change on action zero. | `03:D13D`, `03:D289`, `02:CD0E`, `02:CD68`, `03:D30E`, `02:CDC9` |
| Shared encounter WRAM | $7FCD95 | 1 | Row index initially $FF. Published before checking availability. | `02:CCD8`, `02:CE8D` |
| Shared encounter WRAM | $7FCD96 | 1 | Follower command also written by the outer tank transition. | `02:CCDE`, `03:D314`, `02:CDD9`, `02:CEAF`, `02:CEBB`, `02:CFC6`, `02:CFD8`, `02:CFFE`, `02:D03C`, `02:D0B9`, `02:D17A` |
| Shared encounter WRAM | $7FCD97 | 1 | Interruption request consumed when switching to action $0A. | `03:D465`, `02:CD8F`, `02:CDA9`, `02:CEFA`, `02:CF14` |
| Shared encounter WRAM | $7FCD98 | 4 | One byte per row. A nonzero entry blocks the row action. The writer halves the component offset. | `03:D145`, `03:D151`, `03:D46B`, `03:D46F`, `02:CE92`, `02:CE96` |
| Shared encounter WRAM | $7FCD9C | 1 | Defeat progress marker. | `03:D155`, `02:D0E3` |
| Shared encounter WRAM | $7FCD9E | 1 | Raw health mirror captured before action and damage processing. | `02:CC93`, `02:CC95` |
| Shared encounter WRAM | $1F1F | 2 | Direct-page address published after first nonzero encounter signal. | `02:CD16`, `02:CD17` |
| Actor $61 subtype 0 | +$35 | 2 | Creator uses its own 240-update timer before setting signal 1. | `03:D22C`, `03:D279` |
| Projectile record returned by $00:DB1C | +$0A | 1 | Projectile ID $2B. Adjacent +$0B receives subtype 8 on allocation success. | `02:D006`, `02:D00D`, `02:D012` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC54` | `40 FE` | `80` | `80:FE40` | `80:D225` | Actor $63 at $FB8E plus $C6. |
| `80:FE41` | `84 CC 02` | encoded | `02:CC84` | `80:FE40` | Long call to the assigned entry. |
| `80:FC50` | `36 FE` | `80` | `80:FE36` | `80:D225` | Actor $61 at $FB8E plus $C2. |
| `80:FE37` | `CE D0 03` | encoded | `03:D0CE` | `80:FE36` | Long call to the creator. |
| `03:D0D4` | `DC D0` | `03` | `03:D0DC` | `03:D0D0` | Creator subtype zero. |
| `03:D0E1` | `E7 D0` | `03` | `03:D0E7` | `03:D0DE` | Creator phase zero. |
| `03:D0EC` | `F4 D0` | `03` | `03:D0F4` | `03:D0E9` | Offset $00 selects Arm the setup step. |
| `03:D0EE` | `14 D1` | `03` | `03:D114` | `03:D0E9` | Offset $02 selects Gate setup and initialize the shared encounter. |
| `03:D0F0` | `40 D2` | `03` | `03:D240` | `03:D0E9` | Offset $04 selects Check the creator position gate. |
| `03:D0F2` | `63 D2` | `03` | `03:D263` | `03:D0E9` | Offset $06 selects Publish position and release the wait. |
| `03:D219` | `E5 DA 00` | encoded | `00:DAE5` | `03:D218` | Request controller slot. |
| `02:CCF6` | `E5 DA 00` | encoded | `00:DAE5` | `02:CCF5` | Request follower slot. |
| `02:CE36` | `AF D9 00` | encoded | `00:D9AF` | `02:CE35` | Integrate current speed. |
| `02:CF36` | `9A D7 08` | encoded | `08:D79A` | `02:CF35` | Scan weapons in phase 4. |
| `02:CF5E` | `FC D1` | `02` | `02:D1FC` | `02:CF5D` | Same-bank flash update. |
| `02:D003` | `1C DB 00` | encoded | `00:DB1C` | `02:D002` | Request projectile. |
| `02:D127` | `CB BF 2A` | encoded | `2A:BFCB` | `02:D126` | Shared completion helper. |
| `2A:BFD9` | `65 C0` | `2A` | `2A:C065` | `2A:BFD2` | Completion state 4 writes the terminal value. |
| `02:D134` | `5C DB 00` | encoded | `00:DB5C` | `02:D133` | Release controller slot. |
| `02:CC8A` | `8E CC` | `02` | `02:CC8E` | `02:CC86` | Offset $00 selects Publish health and dispatch the controller phase. |
| `02:CC8C` | `38 D1` | `02` | `02:D138` | `02:CC86` | Offset $02 selects Dispatch subtype 2 follower. |
| `02:CC9E` | `A8 CC` | `02` | `02:CCA8` | `02:CC9B` | Offset $00 selects Update the introduction. |
| `02:CCA0` | `81 CD` | `02` | `02:CD81` | `02:CC9B` | Offset $02 selects Process component interruptions. |
| `02:CCA2` | `EC CE` | `02` | `02:CEEC` | `02:CC9B` | Offset $04 selects Update phase 4 and evaluate weapon contact. |
| `02:CCA4` | `45 D0` | `02` | `02:D045` | `02:CC9B` | Offset $06 selects Dispatch defeat. |
| `02:CCA6` | `0E D1` | `02` | `02:D10E` | `02:CC9B` | Offset $08 selects Dispatch final phase. |
| `02:CCB2` | `B8 CC` | `02` | `02:CCB8` | `02:CCAA` | Offset $00 selects Initialize and request another actor. |
| `02:CCB4` | `0E CD` | `02` | `02:CD0E` | `02:CCAA` | Offset $02 selects Wait and track tank X. |
| `02:CCB6` | `42 CD` | `02` | `02:CD42` | `02:CCAA` | Offset $04 selects Raise health in steps. |
| `02:CDBD` | `C9 CD` | `02` | `02:CDC9` | `02:CDB5` | Offset $00 selects Check the phase handoff. |
| `02:CDBF` | `B1 CF` | `02` | `02:CFB1` | `02:CDB5` | Offset $02 selects Dispatch hit reaction. |
| `02:CDC1` | `15 CE` | `02` | `02:CE15` | `02:CDB5` | Offset $04 selects Dispatch upward motion. |
| `02:CDC3` | `4E CE` | `02` | `02:CE4E` | `02:CDB5` | Offset $06 selects Dispatch downward motion. |
| `02:CDC5` | `6F CE` | `02` | `02:CE6F` | `02:CDB5` | Offset $08 selects Dispatch the row action. |
| `02:CDC7` | `C4 CE` | `02` | `02:CEC4` | `02:CDB5` | Offset $0A selects Dispatch interruption. |
| `02:CE1A` | `1E CE` | `02` | `02:CE1E` | `02:CE17` | Offset $00 selects Start moving up. |
| `02:CE1C` | `35 CE` | `02` | `02:CE35` | `02:CE17` | Offset $02 selects Integrate one movement update. |
| `02:CE53` | `57 CE` | `02` | `02:CE57` | `02:CE50` | Offset $00 selects Start moving down. |
| `02:CE55` | `35 CE` | `02` | `02:CE35` | `02:CE50` | Offset $02 selects Integrate one movement update. |
| `02:CE74` | `78 CE` | `02` | `02:CE78` | `02:CE71` | Offset $00 selects Calculate row from height. |
| `02:CE76` | `B3 CE` | `02` | `02:CEB3` | `02:CE71` | Offset $02 selects Time the row action. |
| `02:CEC9` | `CD CE` | `02` | `02:CECD` | `02:CEC6` | Offset $00 selects Start interruption. |
| `02:CECB` | `DB CE` | `02` | `02:CEDB` | `02:CEC6` | Offset $02 selects Resume interrupted action. |
| `02:CF75` | `7F CF` | `02` | `02:CF7F` | `02:CF20` | Offset $00 selects Choose phase 4 direction. |
| `02:CF77` | `B1 CF` | `02` | `02:CFB1` | `02:CF20` | Offset $02 selects Dispatch hit reaction. |
| `02:CF79` | `15 CE` | `02` | `02:CE15` | `02:CF20` | Offset $04 selects Dispatch upward motion. |
| `02:CF7B` | `4E CE` | `02` | `02:CE4E` | `02:CF20` | Offset $06 selects Dispatch downward motion. |
| `02:CF7D` | `E1 CF` | `02` | `02:CFE1` | `02:CF20` | Offset $08 selects Dispatch phase 4 attack. |
| `02:CFB6` | `BA CF` | `02` | `02:CFBA` | `02:CFB3` | Offset $00 selects Start hit reaction. |
| `02:CFB8` | `CA CF` | `02` | `02:CFCA` | `02:CFB3` | Offset $02 selects Poll hit reaction. |
| `02:CFE6` | `EA CF` | `02` | `02:CFEA` | `02:CFE3` | Offset $00 selects Start phase 4 attack. |
| `02:CFE8` | `32 D0` | `02` | `02:D032` | `02:CFE3` | Offset $02 selects Count down the attack. |
| `02:D04F` | `5B D0` | `02` | `02:D05B` | `02:D047` | Offset $00 selects Initialize defeat. |
| `02:D051` | `6E D0` | `02` | `02:D06E` | `02:D047` | Offset $02 selects Wait for timer underflow. |
| `02:D053` | `86 D0` | `02` | `02:D086` | `02:D047` | Offset $04 selects Wait on the global flag. |
| `02:D055` | `90 D0` | `02` | `02:D090` | `02:D047` | Offset $06 selects Begin the falling sequence. |
| `02:D057` | `D1 D0` | `02` | `02:D0D1` | `02:D047` | Offset $08 selects Move until contact. |
| `02:D059` | `F0 D0` | `02` | `02:D0F0` | `02:D047` | Offset $0A selects Delay final handoff. |
| `02:D113` | `17 D1` | `02` | `02:D117` | `02:D110` | Offset $00 selects Prepare final wait. |
| `02:D115` | `1E D1` | `02` | `02:D11E` | `02:D110` | Offset $02 selects Poll completion. |
| `02:D13D` | `43 D1` | `02` | `02:D143` | `02:D13A` | Offset $00 selects Initialize follower. |
| `02:D13F` | `6A D1` | `02` | `02:D16A` | `02:D13A` | Offset $02 selects Follow parent and process commands. |
| `02:D141` | `FB D1` | `02` | `02:D1FB` | `02:D13A` | Offset $04 selects Return from follower phase 4. |
| `02:D198` | `A4 D1` | `02` | `02:D1A4` | `02:D188` | Offset $00 selects Apply follower command $00. |
| `02:D19A` | `B2 D1` | `02` | `02:D1B2` | `02:D188` | Offset $02 selects Apply follower command $02. |
| `02:D19C` | `C0 D1` | `02` | `02:D1C0` | `02:D188` | Offset $04 selects Apply follower command $04. |
| `02:D19E` | `CE D1` | `02` | `02:D1CE` | `02:D188` | Offset $06 selects Apply follower command $06. |
| `02:D1A0` | `DC D1` | `02` | `02:D1DC` | `02:D188` | Offset $08 selects Apply follower command $08. |
| `02:D1A2` | `EA D1` | `02` | `02:D1EA` | `02:D188` | Offset $0A selects Apply follower command $0A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Walk active type 3 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip empty slots.
80:D1CD   8   8   JSR $D211         ; Enter dispatch with narrow A and X.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; Nonzero $1F27 diverts to another path.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance $40 bytes.
80:D1DB  16   8   CMP #$10D8        ; Stop before $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Snapshot coordinates and dispatch the actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save X in +$22.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save Y in +$24.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D221   8   8   LDA $0A           ; Load +$0A.
80:D223   8   8   ASL A             ; Double $63 to $C6.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Read the bank $80 word at $FB8E plus the byte offset.
```

### 80:FE40

Enter the assigned actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FE40   8   8   JSL $02CC84       ; Call $02:CC84 with the current record as direct page.
80:FE44   8   8   RTS               ; Return to the actor loop.
```

### 80:FE36

Identify the placed creator.

```asm
; Source    M   X   Instruction       Interpretation
80:FE36   8   8   JSL $03D0CE       ; ID $61 calls the documented tank routine in bank $03.
80:FE3A   8   8   RTS               ; Resume scanning.
```

### 03:D0CE

Select creator subtype.

```asm
; Source    M   X   Instruction       Interpretation
03:D0CE   8   8   LDX $0B           ; The placement supplies zero.
03:D0D0   8   8   JSR ($D0D4,X)     ; Use bank $03.
03:D0D3   8   8   RTL               ; Return to the bank $80 stub.
```

### 03:D0DC

Select the creator phase.

```asm
; Source    M   X   Instruction       Interpretation
03:D0DC   8   8   LDX $01
03:D0DE   8   8   JMP ($D0E1,X)     ; Phase zero enters setup.
```

### 03:D0E7

Select the creator setup step.

```asm
; Source    M   X   Instruction       Interpretation
03:D0E7   8   8   LDX $02
03:D0E9   8   8   JMP ($D0EC,X)     ; Offset 2 leads to the allocation path.
```

### 03:D0F4

Arm the setup step.

```asm
; Source    M   X   Instruction       Interpretation
03:D0F4   8   8   LDA #$02
03:D0F6   8   8   STA $02           ; Set offset 2.
03:D0F8   8   8   LDA #$61
03:D0FA   8   8   JSL $00849D
03:D0FE   8   8   LDA $001F39
03:D102   8   8   BEQ $03:D10A
03:D104   8   8   LDA #$26
03:D106   8   8   JSL $008457
03:D10A   8   8   LDA #$01
03:D10C   8   8   STA $1F18         ; Set the global setup flag.
03:D10F   8   8   JSL $00AD18
03:D113   8   8   RTS               ; Return until the next call.
```

### 03:D114

Gate setup and initialize the shared encounter.

```asm
; Source    M   X   Instruction       Interpretation
03:D114   8   8   LDA $0040
03:D117   8   8   BNE $03:D113      ; Wait for $0040 to clear.
03:D119   8   8   LDA #$02
03:D11B   8   8   TRB $00C1
03:D11E   8   8   LDA #$02
03:D120   8   8   TRB $00C2
03:D123   8   8   LDA #$7F
03:D125   8   8   STA $27
03:D127   8   8   LDA #$04
03:D129   8   8   STA $26
03:D12B   8   8   STZ $28
03:D12D   8   8   STZ $30
03:D12F   8   8   LDA #$01
03:D131   8   8   STA $0E
03:D133   8   8   LDA #$0A
03:D135   8   8   STA $1E99
03:D138   8   8   STA $1EAA
03:D13B   8   8   LDA #$00
03:D13D   8   8   STA $7FCD94       ; Clear shared encounter state.
03:D141   8   8   STA $7FCD97       ; Clear the pending interruption.
03:D145   8   8   STA $7FCD98       ; Clear four consecutive component flags.
03:D149   8   8   STA $7FCD99
03:D14D   8   8   STA $7FCD9A
03:D151   8   8   STA $7FCD9B
03:D155   8   8   STA $7FCD9C       ; Reset the defeat marker.
03:D159   8   8   LDA #$FF
03:D15B   8   8   STA $7FCD95       ; Invalidate row selection.
03:D15F   8   8   REP #$20
03:D161  16   8   LDA #$DB5B
03:D164  16   8   STA $20
03:D166  16   8   LDA #$0280
03:D169  16   8   STA $12
03:D16B  16   8   LDA #$0480
03:D16E  16   8   STA $14
03:D170  16   8   LDA #$0BE0
03:D173  16   8   STA $05
03:D175  16   8   STA $7FCD90       ; Publish initial X.
03:D179  16   8   LDA #$0160
03:D17C  16   8   STA $08
03:D17E  16   8   STA $7FCD92       ; Publish initial Y.
03:D182  16   8   LDA #$0004
03:D185  16   8   STA $1F53         ; Set the count to four.
03:D188  16   8   STA $34
03:D18A  16   8   LDA #$FF80
03:D18D  16   8   STA $1A
03:D18F  16   8   STZ $1C
03:D191  16   8   SEP #$20
03:D193   8   8   REP #$10          ; Widen the indexes for allocations.
```

### 03:D195

Prepare the component records.

```asm
; Source    M   X   Instruction       Interpretation
03:D195   8  16   LDY #$0000
03:D198   8  16   JSL $00DA7D       ; First loop uses another pool.
03:D19C   8  16   INC $0000,X
03:D19F   8  16   LDA #$17
03:D1A1   8  16   STA $000A,X
03:D1A4   8  16   TYA
03:D1A5   8  16   STA $000B,X
03:D1A8   8  16   REP #$20
03:D1AA  16  16   LDA $DB90,Y
03:D1AD  16  16   STA $0005,X
03:D1B0  16  16   LDA #$0180
03:D1B3  16  16   STA $0008,X
03:D1B6  16  16   SEP #$20
03:D1B8   8  16   INY
03:D1B9   8  16   INY
03:D1BA   8  16   CPY #$0008
03:D1BD   8  16   BNE $03:D198
03:D1BF   8  16   LDY #$0000
03:D1C2   8  16   JSL $00DAE5       ; Request four $61 subtype 2 records.
03:D1C6   8  16   INC $0000,X
03:D1C9   8  16   LDA #$61
03:D1CB   8  16   STA $000A,X
03:D1CE   8  16   LDA #$02
03:D1D0   8  16   STA $000B,X
03:D1D3   8  16   TYA
03:D1D4   8  16   STA $0036,X       ; Store offsets 0, 2, 4 and 6.
03:D1D7   8  16   REP #$20
03:D1D9  16  16   TDC
03:D1DA  16  16   STA $0034,X       ; Save the creator direct page.
03:D1DD  16  16   SEP #$20
03:D1DF   8  16   INY
03:D1E0   8  16   INY
03:D1E1   8  16   CPY #$0008
03:D1E4   8  16   BNE $03:D1C2      ; Stop once Y reaches 8.
03:D1E6   8  16   JSL $00DAE5       ; Request $61 subtype 4.
03:D1EA   8  16   INC $0000,X
03:D1ED   8  16   LDA #$61
03:D1EF   8  16   STA $000A,X
03:D1F2   8  16   LDA #$04
03:D1F4   8  16   STA $000B,X
03:D1F7   8  16   REP #$20
03:D1F9  16  16   TDC
03:D1FA  16  16   STA $0034,X
03:D1FD  16  16   SEP #$20
03:D1FF   8  16   JSL $00DAE5       ; Request $61 subtype 6.
03:D203   8  16   INC $0000,X
03:D206   8  16   LDA #$61
03:D208   8  16   STA $000A,X
03:D20B   8  16   LDA #$06
03:D20D   8  16   STA $000B,X
03:D210   8  16   REP #$20
03:D212  16  16   TDC
03:D213  16  16   STA $0034,X
03:D216  16  16   SEP #$20          ; Continue to the $63 request with X still wide.
```

### 03:D218

Create the subtype zero controller.

```asm
; Source    M   X   Instruction       Interpretation
03:D218   8  16   JSL $00DAE5       ; Request a $40-byte actor record via $00:DAE5.
03:D21C   8  16   INC $0000,X       ; Increment activation without checking for exhaustion.
03:D21F   8  16   LDA #$63
03:D221   8  16   STA $000A,X       ; Store actor ID $63.
03:D224   8  16   STZ $000B,X       ; Clear subtype.
03:D227   8  16   REP #$20
03:D229  16  16   LDA #$00F0
03:D22C  16  16   STA $35           ; Seed a 240-update word timer on the creator.
03:D22E  16  16   LDA #$0A00
03:D231  16  16   STA $1E6E
03:D234  16  16   LDA #$0A80
03:D237  16  16   STA $1E70
03:D23A  16  16   SEP #$30
03:D23C   8   8   LDA #$04
03:D23E   8   8   STA $02           ; Enter step 4 and continue.
```

### 03:D240

Check the creator position gate.

```asm
; Source    M   X   Instruction       Interpretation
03:D240   8   8   REP #$20
03:D242  16   8   LDA $1E5D
03:D245  16   8   CMP #$0A80
03:D248  16   8   SEP #$20
03:D24A   8   8   BNE $03:D25E      ; Wait for $1E5D to equal $0A80.
03:D24C   8   8   LDA #$02
03:D24E   8   8   TSB $00C1
03:D251   8   8   LDA #$02
03:D253   8   8   TSB $00C2
03:D256   8   8   LDA #$06
03:D258   8   8   STA $02           ; Advance to step 6 upon equality.
03:D25A   8   8   JSL $08DCDD
03:D25E   8   8   JSL $00E26D
03:D262   8   8   RTS
```

### 03:D263

Publish position and release the wait.

```asm
; Source    M   X   Instruction       Interpretation
03:D263   8   8   JSL $00D9AF
03:D267   8   8   JSL $00E26D
03:D26B   8   8   REP #$20
03:D26D  16   8   LDA $05
03:D26F  16   8   STA $7FCD90       ; Share X.
03:D273  16   8   LDA $08
03:D275  16   8   STA $7FCD92       ; Share Y separately.
03:D279  16   8   DEC $35           ; Decrement the creator word timer.
03:D27B  16   8   SEP #$20
03:D27D   8   8   BNE $03:D28D      ; Continue while nonzero.
03:D27F   8   8   LDA #$02
03:D281   8   8   STA $01
03:D283   8   8   STZ $02
03:D285   8   8   STZ $03
03:D287   8   8   LDA #$01
03:D289   8   8   STA $7FCD94       ; Write encounter signal 1.
03:D28D   8   8   RTS
```

### 03:D2FC

Signal the component phase change.

```asm
; Source    M   X   Instruction       Interpretation
03:D2FC   8   8   LDA $34
03:D2FE   8   8   CMP $1F53
03:D301   8   8   BEQ $03:D356      ; An unchanged count bypasses this code.
03:D303   8   8   LDA $1F53
03:D306   8   8   BNE $03:D342      ; A nonzero count takes another path.
03:D308   8   8   LDA #$04
03:D30A   8   8   STA $02
03:D30C   8   8   LDA #$03
03:D30E   8   8   STA $7FCD94       ; Write signal 3.
03:D312   8   8   LDA #$04
03:D314   8   8   STA $7FCD96       ; Send command 4.
```

### 03:D463

Publish an interruption.

```asm
; Source    M   X   Instruction       Interpretation
03:D463   8   8   LDA #$01
03:D465   8   8   STA $7FCD97       ; Set the request to 1.
03:D469   8   8   LDA $36
03:D46B   8   8   LSR A             ; Halve the component offset for a byte index.
03:D46C   8   8   TAX
03:D46D   8   8   LDA #$01
03:D46F   8   8   STA $7FCD98,X     ; Mark the corresponding row.
```

### 02:CC84

Dispatch by subtype.

```asm
; Source    M   X   Instruction       Interpretation
02:CC84   8   8   LDX $0B           ; Byte X takes +$0B directly.
02:CC86   8   8   JSR ($CC8A,X)     ; Resolve one of two words at $02:CC8A.
02:CC89   8   8   RTL               ; Return to bank $80.
```

### 02:CC8E

Publish health and dispatch the controller phase.

```asm
; Source    M   X   Instruction       Interpretation
02:CC8E   8   8   LDA #$10
02:CC90   8   8   TSB $09E9         ; Set bit $10 at $09E9.
02:CC93   8   8   LDA $27
02:CC95   8   8   STA $7FCD9E       ; Mirror raw +$27 before this update changes health.
02:CC99   8   8   LDX $01           ; Use +$01 as an even byte offset.
02:CC9B   8   8   JMP ($CC9E,X)     ; Select one of five phases.
```

### 02:CCA8

Update the introduction.

```asm
; Source    M   X   Instruction       Interpretation
02:CCA8   8   8   LDX $02
02:CCAA   8   8   JSR ($CCB2,X)     ; Index three setup steps with +$02.
02:CCAD   8   8   JSL $00D859       ; Submit the actor after each step.
02:CCB1   8   8   RTS
```

### 02:CCB8

Initialize and request another actor.

```asm
; Source    M   X   Instruction       Interpretation
02:CCB8   8   8   JSL $00DA22       ; Initialize via $00:DA22.
02:CCBC   8   8   LDA $11
02:CCBE   8   8   ORA #$32
02:CCC0   8   8   STA $11           ; Set +$11 bits $32.
02:CCC2   8   8   AND #$0E
02:CCC4   8   8   STA $35           ; Save bits $0E for flashing.
02:CCC6   8   8   STZ $01           ; Override the initializer phase to zero.
02:CCC8   8   8   LDA #$02
02:CCCA   8   8   STA $02           ; Set step 2.
02:CCCC   8   8   STZ $27           ; Begin at zero health.
02:CCCE   8   8   LDA #$04
02:CCD0   8   8   STA $26           ; Set +$26 to 4.
02:CCD2   8   8   LDA #$02
02:CCD4   8   8   STA $12           ; Set +$12 to 2.
02:CCD6   8   8   LDA #$FF
02:CCD8   8   8   STA $7FCD95       ; Invalidate row index with $FF.
02:CCDC   8   8   LDA #$00
02:CCDE   8   8   STA $7FCD96       ; Reset follower command.
02:CCE2   8   8   STA $7FCD9D       ; Clear $7F:CD9D.
02:CCE6   8   8   LDA #$05
02:CCE8   8   8   JSL $08C690       ; Start sequence 5.
02:CCEC   8   8   REP #$20
02:CCEE  16   8   LDA #$DBFD
02:CCF1  16   8   STA $20           ; Set +$20 to $DBFD.
02:CCF3  16   8   SEP #$20
02:CCF5   8   8   JSL $00DAE5       ; Request another actor, returning X wide.
```

### 02:CCF9

Link another $63 to the controller.

```asm
; Source    M   X   Instruction       Interpretation
02:CCF9   8  16   INC $0000,X       ; Activate without checking allocation success.
02:CCFC   8  16   LDA #$63
02:CCFE   8  16   STA $000A,X       ; Store ID $63.
02:CD01   8  16   LDA #$02
02:CD03   8  16   STA $000B,X       ; Give the follower subtype 2.
02:CD06   8  16   REP #$20
02:CD08  16  16   TDC               ; Capture this direct page.
02:CD09  16  16   STA $0034,X       ; Store the parent address at child +$34.
02:CD0C  16  16   SEP #$20          ; Narrow A only.
```

### 02:CD0E

Wait and track tank X.

```asm
; Source    M   X   Instruction       Interpretation
02:CD0E   8   8   LDA $7FCD94       ; The table enters with narrow X. The creation path falls through with wide X.
02:CD12   8   8   BEQ $02:CD2A      ; Zero signal bypasses registration and timer setup.
02:CD14   8   8   REP #$20
02:CD16  16   8   TDC
02:CD17  16   8   STA $1F1F         ; Publish the direct page at $1F1F.
02:CD1A  16   8   SEP #$20
02:CD1C   8   8   LDA #$04
02:CD1E   8   8   STA $02           ; Enter step 4.
02:CD20   8   8   LDA #$3C
02:CD22   8   8   STA $33           ; Seed a 60-update delay.
02:CD24   8   8   LDA #$06
02:CD26   8   8   JSL $08C690       ; Select sequence 6.
02:CD2A   8   8   REP #$20
02:CD2C  16   8   LDA $7FCD90
02:CD30  16   8   SEC
02:CD31  16   8   SBC #$0008
02:CD34  16   8   STA $05           ; Set X eight pixels left of shared X.
02:CD36  16   8   LDA #$0157
02:CD39  16   8   STA $08           ; Set Y to $0157.
02:CD3B  16   8   SEP #$20
02:CD3D   8   8   JSL $08C673       ; Advance the sequence.
02:CD41   8   8   RTS
```

### 02:CD42

Raise health in steps.

```asm
; Source    M   X   Instruction       Interpretation
02:CD42   8   8   DEC $33           ; Decrement delay.
02:CD44   8   8   BNE $02:CD7C      ; While nonzero go to the sequence tick.
02:CD46   8   8   LDA #$02
02:CD48   8   8   STA $33           ; Reload 2.
02:CD4A   8   8   LDA $27
02:CD4C   8   8   AND #$7F
02:CD4E   8   8   CMP #$20          ; Compare low seven health bits with 32.
02:CD50   8   8   BEQ $02:CD5E      ; A later comparison at full health completes setup.
02:CD52   8   8   INC A
02:CD53   8   8   ORA #$80
02:CD55   8   8   STA $27           ; Increment health and set its high bit.
02:CD57   8   8   LDA #$15
02:CD59   8   8   JSL $00851E       ; Send a command on each increment.
02:CD5D   8   8   RTS
```

### 02:CD5E

Hand control back to the encounter.

```asm
; Source    M   X   Instruction       Interpretation
02:CD5E   8   8   LDA #$02
02:CD60   8   8   STA $01           ; Enter phase 2.
02:CD62   8   8   STZ $02           ; Set action zero.
02:CD64   8   8   STZ $03           ; Reset nested step.
02:CD66   8   8   LDA #$02
02:CD68   8   8   STA $7FCD94       ; Send signal 2.
02:CD6C   8   8   JSL $08DD02
02:CD70   8   8   LDA $001F39
02:CD74   8   8   BEQ $02:CD7C      ; Skip optional command when $001F39 is zero.
02:CD76   8   8   LDA #$1B
02:CD78   8   8   JSL $008457
02:CD7C   8   8   JSL $08C673       ; Tick sequence.
02:CD80   8   8   RTS
```

### 02:CD81

Process component interruptions.

```asm
; Source    M   X   Instruction       Interpretation
02:CD81   8   8   REP #$20
02:CD83  16   8   LDA $7FCD90
02:CD87  16   8   SEC
02:CD88  16   8   SBC #$0008
02:CD8B  16   8   STA $05           ; Refresh X from shared X less eight.
02:CD8D  16   8   SEP #$20
02:CD8F   8   8   LDA $7FCD97
02:CD93   8   8   BEQ $02:CDAD      ; Skip on zero signal.
02:CD95   8   8   LDA $02
02:CD97   8   8   CMP #$0A
02:CD99   8   8   BEQ $02:CDAD      ; Do not nest action $0A.
02:CD9B   8   8   STA $38           ; Save action.
02:CD9D   8   8   LDA $03
02:CD9F   8   8   STA $39           ; Save step.
02:CDA1   8   8   LDA #$0A
02:CDA3   8   8   STA $02           ; Select action $0A.
02:CDA5   8   8   STZ $03           ; Restart the action.
02:CDA7   8   8   LDA #$00
02:CDA9   8   8   STA $7FCD97       ; Acknowledge signal.
02:CDAD   8   8   LDA $36
02:CDAF   8   8   BEQ $02:CDB3      ; Hold cooldown at zero.
02:CDB1   8   8   DEC $36           ; Otherwise decrement it.
02:CDB3   8   8   LDX $02
02:CDB5   8   8   JSR ($CDBD,X)     ; Dispatch by +$02.
02:CDB8   8   8   JSL $00D859       ; Submit.
02:CDBC   8   8   RTS
```

### 02:CDC9

Check the phase handoff.

```asm
; Source    M   X   Instruction       Interpretation
02:CDC9   8   8   LDA $7FCD94
02:CDCD   8   8   CMP #$03
02:CDCF   8   8   BNE $02:CDDE      ; Only signal 3 advances the phase.
02:CDD1   8   8   LDA #$04
02:CDD3   8   8   STA $01           ; Enable phase 4.
02:CDD5   8   8   STZ $02           ; Reset action.
02:CDD7   8   8   LDA #$06
02:CDD9   8   8   STA $7FCD96       ; Issue command 6.
02:CDDD   8   8   RTS
```

### 02:CDDE

Choose a row relative to player Y.

```asm
; Source    M   X   Instruction       Interpretation
02:CDDE   8   8   STZ $03
02:CDE0   8   8   REP #$20
02:CDE2  16   8   LDA $08
02:CDE4  16   8   SEC
02:CDE5  16   8   SBC $09E0         ; Subtract player Y from actor Y.
02:CDE8  16   8   SEP #$20
02:CDEA   8   8   BMI $02:CDFD      ; Negative difference selects the lower-row test.
02:CDEC   8   8   REP #$20
02:CDEE  16   8   LDA $08
02:CDF0  16   8   SEC
02:CDF1  16   8   SBC #$0139
02:CDF4  16   8   SEP #$20
02:CDF6   8   8   BEQ $02:CE10      ; At the top choose action 8.
02:CDF8   8   8   LDA #$04
02:CDFA   8   8   STA $02           ; Otherwise request upward motion.
02:CDFC   8   8   RTS
```

### 02:CDFD

Check the lowest row.

```asm
; Source    M   X   Instruction       Interpretation
02:CDFD   8   8   REP #$20
02:CDFF  16   8   LDA $08
02:CE01  16   8   SEC
02:CE02  16   8   SBC #$0139        ; Subtract $0139 as a word.
02:CE05  16   8   SEP #$20
02:CE07   8   8   CMP #$5A          ; Compare low byte with 90.
02:CE09   8   8   BEQ $02:CE10      ; At the bottom choose action 8.
02:CE0B   8   8   LDA #$06
02:CE0D   8   8   STA $02           ; Otherwise request downward motion.
02:CE0F   8   8   RTS
```

### 02:CE10

Request row action.

```asm
; Source    M   X   Instruction       Interpretation
02:CE10   8   8   LDA #$08
02:CE12   8   8   STA $02           ; Set action 8.
02:CE14   8   8   RTS
```

### 02:CE15

Dispatch upward motion.

```asm
; Source    M   X   Instruction       Interpretation
02:CE15   8   8   LDX $03
02:CE17   8   8   JMP ($CE1A,X)     ; Index by +$03.
```

### 02:CE1E

Start moving up.

```asm
; Source    M   X   Instruction       Interpretation
02:CE1E   8   8   LDA #$02
02:CE20   8   8   STA $03           ; Set step 2.
02:CE22   8   8   LDA #$05
02:CE24   8   8   JSL $08C690       ; Select sequence 5.
02:CE28   8   8   REP #$20
02:CE2A  16   8   LDA #$0200
02:CE2D  16   8   STA $1C           ; Set Y speed to $0200.
02:CE2F  16   8   SEP #$20
02:CE31   8   8   LDA #$0F
02:CE33   8   8   STA $33           ; Load 15 and continue directly into movement.
```

### 02:CE35

Integrate one movement update.

```asm
; Source    M   X   Instruction       Interpretation
02:CE35   8   8   JSL $00D9AF       ; Subtract signed vertical speed from Y.
02:CE39   8   8   DEC $33           ; Count down 15 integrations.
02:CE3B   8   8   BNE $02:CE49      ; Continue while nonzero.
02:CE3D   8   8   STZ $02           ; Reset action.
02:CE3F   8   8   STZ $03           ; Clear step.
02:CE41   8   8   LDA $36
02:CE43   8   8   BNE $02:CE49      ; A live cooldown prevents immediate action 8.
02:CE45   8   8   LDA #$08
02:CE47   8   8   STA $02           ; At zero cooldown request action 8.
02:CE49   8   8   JSL $08C673       ; Tick sequence.
02:CE4D   8   8   RTS
```

### 02:CE4E

Dispatch downward motion.

```asm
; Source    M   X   Instruction       Interpretation
02:CE4E   8   8   LDX $03
02:CE50   8   8   JMP ($CE53,X)     ; Step 2 shares the movement code.
```

### 02:CE57

Start moving down.

```asm
; Source    M   X   Instruction       Interpretation
02:CE57   8   8   LDA #$02
02:CE59   8   8   STA $03           ; Select step 2.
02:CE5B   8   8   LDA #$05
02:CE5D   8   8   JSL $08C690       ; Select sequence 5.
02:CE61   8   8   REP #$20
02:CE63  16   8   LDA #$FE00
02:CE66  16   8   STA $1C           ; Set speed $FE00 for two pixels downward.
02:CE68  16   8   SEP #$20
02:CE6A   8   8   LDA #$0F
02:CE6C   8   8   STA $33           ; Seed 15 integrations.
02:CE6E   8   8   RTS               ; Defer first integration to the next call.
```

### 02:CE6F

Dispatch the row action.

```asm
; Source    M   X   Instruction       Interpretation
02:CE6F   8   8   LDX $03
02:CE71   8   8   JMP ($CE74,X)     ; Select initialization or countdown.
```

### 02:CE78

Calculate row from height.

```asm
; Source    M   X   Instruction       Interpretation
02:CE78   8   8   REP #$20
02:CE7A  16   8   LDY #$00          ; Start narrow Y at zero.
02:CE7C  16   8   LDA $08
02:CE7E  16   8   SEC
02:CE7F  16   8   SBC #$0139        ; Subtract $0139 as a word.
02:CE82  16   8   SEP #$20
02:CE84   8   8   BEQ $02:CE8C      ; Exit on zero.
02:CE86   8   8   INY               ; Increment row.
02:CE87   8   8   SEC
02:CE88   8   8   SBC #$1E          ; Continue with byte subtractions of 30.
02:CE8A   8   8   BRA $02:CE84      ; Heights $0139, $0157, $0175 and $0193 give rows 0 to 3. No explicit bounds check.
```

### 02:CE8C

Consult the component flags.

```asm
; Source    M   X   Instruction       Interpretation
02:CE8C   8   8   TYA
02:CE8D   8   8   STA $7FCD95       ; Publish row.
02:CE91   8   8   TAX
02:CE92   8   8   LDA $7FCD98,X     ; Test the indexed flag.
02:CE96   8   8   BEQ $02:CE9B      ; Zero allows the action.
02:CE98   8   8   STZ $02           ; Otherwise reset action.
02:CE9A   8   8   RTS
```

### 02:CE9B

Start the row action.

```asm
; Source    M   X   Instruction       Interpretation
02:CE9B   8   8   LDA #$78
02:CE9D   8   8   STA $36           ; Set cooldown 120.
02:CE9F   8   8   LDA #$3C
02:CEA1   8   8   STA $33           ; Set duration 60.
02:CEA3   8   8   LDA #$02
02:CEA5   8   8   STA $03           ; Advance to step 2.
02:CEA7   8   8   LDA #$07
02:CEA9   8   8   JSL $08C690       ; Select sequence 7.
02:CEAD   8   8   LDA #$02
02:CEAF   8   8   STA $7FCD96       ; Send command 2.
```

### 02:CEB3

Time the row action.

```asm
; Source    M   X   Instruction       Interpretation
02:CEB3   8   8   DEC $33           ; Count setup in the duration.
02:CEB5   8   8   BNE $02:CEBF      ; Keep command while nonzero.
02:CEB7   8   8   LDA #$00
02:CEB9   8   8   STA $02           ; Reset action on expiry.
02:CEBB   8   8   STA $7FCD96       ; Restore command zero.
02:CEBF   8   8   JSL $08C673       ; Advance sequence.
02:CEC3   8   8   RTS
```

### 02:CEC4

Dispatch interruption.

```asm
; Source    M   X   Instruction       Interpretation
02:CEC4   8   8   LDX $03
02:CEC6   8   8   JMP ($CEC9,X)     ; Use +$03 to start or wait.
```

### 02:CECD

Start interruption.

```asm
; Source    M   X   Instruction       Interpretation
02:CECD   8   8   LDA #$3C
02:CECF   8   8   STA $37           ; Set a separate countdown of 60, preserving +$33.
02:CED1   8   8   LDA #$02
02:CED3   8   8   STA $03           ; Advance the step.
02:CED5   8   8   LDA #$06
02:CED7   8   8   JSL $08C690       ; Select sequence 6.
```

### 02:CEDB

Resume interrupted action.

```asm
; Source    M   X   Instruction       Interpretation
02:CEDB   8   8   DEC $37           ; Count the setup call.
02:CEDD   8   8   BNE $02:CEE7      ; While nonzero leave saved state alone.
02:CEDF   8   8   LDA $38
02:CEE1   8   8   STA $02           ; Restore action.
02:CEE3   8   8   LDA $39
02:CEE5   8   8   STA $03           ; Restore step.
02:CEE7   8   8   JSL $08C673       ; Advance sequence.
02:CEEB   8   8   RTS
```

### 02:CEEC

Update phase 4 and evaluate weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
02:CEEC   8   8   REP #$20
02:CEEE  16   8   LDA $7FCD90
02:CEF2  16   8   SEC
02:CEF3  16   8   SBC #$0008
02:CEF6  16   8   STA $05           ; Track shared X less eight.
02:CEF8  16   8   SEP #$20
02:CEFA   8   8   LDA $7FCD97
02:CEFE   8   8   BEQ $02:CF18      ; Skip if no interrupt.
02:CF00   8   8   LDA $02
02:CF02   8   8   CMP #$0A
02:CF04   8   8   BEQ $02:CF18      ; Skip nested interruption.
02:CF06   8   8   STA $38           ; Save action.
02:CF08   8   8   LDA $03
02:CF0A   8   8   STA $39           ; Save step.
02:CF0C   8   8   LDA #$0A
02:CF0E   8   8   STA $02           ; Write $0A. No sixth action word is established here.
02:CF10   8   8   STZ $03
02:CF12   8   8   LDA #$00
02:CF14   8   8   STA $7FCD97       ; Clear request.
02:CF18   8   8   LDA $36
02:CF1A   8   8   BEQ $02:CF1E      ; Skip zero cooldown.
02:CF1C   8   8   DEC $36           ; Decrement a live cooldown.
02:CF1E   8   8   LDX $02
02:CF20   8   8   JSR ($CF75,X)     ; Dispatch via $CF75.
02:CF23   8   8   LDA #$09
02:CF25   8   8   LDX $34
02:CF27   8   8   BEQ $02:CF2B      ; Zero flash timer retains 9.
02:CF29   8   8   LDA #$05
02:CF2B   8   8   STA $28           ; Store 5 while flashing and 9 otherwise.
02:CF2D   8   8   JSL $08E2E5       ; Run player health check.
02:CF31   8   8   JSL $08D752       ; Run player contact.
02:CF35   8   8   JSL $08D79A       ; Scan weapons.
02:CF39   8   8   BEQ $02:CF5D      ; Zero skips hit handling.
02:CF3B   8   8   LDA #$21
02:CF3D   8   8   JSL $00851E
02:CF41   8   8   LDA $27
02:CF43   8   8   AND #$7F
02:CF45   8   8   BEQ $02:CF65      ; Zero remaining low seven health bits enters defeat.
02:CF47   8   8   LDA #$3C
02:CF49   8   8   STA $34           ; Start 60 flash updates.
02:CF4B   8   8   LDA $02
02:CF4D   8   8   CMP #$02
02:CF4F   8   8   BEQ $02:CF5D      ; Leave existing hit action in progress.
02:CF51   8   8   STA $38           ; Save action.
02:CF53   8   8   LDA $03
02:CF55   8   8   STA $39           ; Save step.
02:CF57   8   8   LDA #$02
02:CF59   8   8   STA $02           ; Enter action 2.
02:CF5B   8   8   STZ $03
02:CF5D   8   8   JSR $D1FC         ; Process flashing on this same update.
02:CF60   8   8   JSL $00D859       ; Submit.
02:CF64   8   8   RTS
```

### 02:CF65

Enter defeat.

```asm
; Source    M   X   Instruction       Interpretation
02:CF65   8   8   LDA #$01
02:CF67   8   8   STA $1F1D         ; Set $1F1D to 1.
02:CF6A   8   8   LDA #$06
02:CF6C   8   8   STA $01           ; Select phase 6.
02:CF6E   8   8   STZ $39           ; Repurpose +$39 for defeat step.
02:CF70   8   8   JSL $00D859       ; Submit without a flash tick.
02:CF74   8   8   RTS
```

### 02:CF7F

Choose phase 4 direction.

```asm
; Source    M   X   Instruction       Interpretation
02:CF7F   8   8   STZ $03
02:CF81   8   8   REP #$20
02:CF83  16   8   LDA $08
02:CF85  16   8   SEC
02:CF86  16   8   SBC $09E0         ; Subtract player Y from controller Y.
02:CF89  16   8   SEP #$20
02:CF8B   8   8   BPL $02:CF9E      ; A nonnegative result selects the bottom test, reversing phase 2 branch sense.
02:CF8D   8   8   REP #$20
02:CF8F  16   8   LDA $08
02:CF91  16   8   SEC
02:CF92  16   8   SBC #$0139
02:CF95  16   8   SEP #$20
02:CF97   8   8   BEQ $02:CFAC      ; At the top move down.
02:CF99   8   8   LDA #$04
02:CF9B   8   8   STA $02           ; Otherwise move up.
02:CF9D   8   8   RTS
```

### 02:CF9E

Reverse at the bottom row.

```asm
; Source    M   X   Instruction       Interpretation
02:CF9E   8   8   REP #$20
02:CFA0  16   8   LDA $08
02:CFA2  16   8   SEC
02:CFA3  16   8   SBC #$0139
02:CFA6  16   8   SEP #$20
02:CFA8   8   8   CMP #$5A          ; Compare low byte of Y less $0139 with $5A.
02:CFAA   8   8   BEQ $02:CF99      ; At the bottom move up.
02:CFAC   8   8   LDA #$06
02:CFAE   8   8   STA $02           ; Otherwise move down.
02:CFB0   8   8   RTS
```

### 02:CFB1

Dispatch hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:CFB1   8   8   LDX $03
02:CFB3   8   8   JMP ($CFB6,X)     ; Use +$03 to start or continue.
```

### 02:CFBA

Start hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:CFBA   8   8   LDA #$02
02:CFBC   8   8   STA $03           ; Set step 2.
02:CFBE   8   8   LDA #$08
02:CFC0   8   8   JSL $08C690       ; Select sequence 8.
02:CFC4   8   8   LDA #$06
02:CFC6   8   8   STA $7FCD96       ; Send command 6.
```

### 02:CFCA

Poll hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
02:CFCA   8   8   LDA $0F
02:CFCC   8   8   BPL $02:CFDC      ; While +$0F bit 7 is clear proceed to the sequence tick.
02:CFCE   8   8   LDA $38
02:CFD0   8   8   STA $02           ; Restore saved action.
02:CFD2   8   8   LDA $39
02:CFD4   8   8   STA $03           ; Restore saved step.
02:CFD6   8   8   LDA #$04
02:CFD8   8   8   STA $7FCD96       ; Send command 4.
02:CFDC   8   8   JSL $08C673       ; Tick sequence after testing the flag.
02:CFE0   8   8   RTS
```

### 02:CFE1

Dispatch phase 4 attack.

```asm
; Source    M   X   Instruction       Interpretation
02:CFE1   8   8   LDX $03
02:CFE3   8   8   JMP ($CFE6,X)     ; Select setup or countdown.
```

### 02:CFEA

Start phase 4 attack.

```asm
; Source    M   X   Instruction       Interpretation
02:CFEA   8   8   LDA #$5A
02:CFEC   8   8   STA $36           ; Set cooldown 90.
02:CFEE   8   8   LDA #$3C
02:CFF0   8   8   STA $33           ; Load duration 60.
02:CFF2   8   8   LDA #$02
02:CFF4   8   8   STA $03           ; Set step 2.
02:CFF6   8   8   LDA #$09
02:CFF8   8   8   JSL $08C690       ; Start sequence 9.
02:CFFC   8   8   LDA #$08
02:CFFE   8   8   STA $7FCD96       ; Send command 8.
02:D002   8   8   JSL $00DB1C       ; Request a projectile record. The result uses wide X.
```

### 02:D006

Configure the projectile if allocated.

```asm
; Source    M   X   Instruction       Interpretation
02:D006   8  16   BNE $02:D030      ; A nonzero result skips all writes but still reaches the timer.
02:D008   8  16   INC $0000,X       ; Activate record.
02:D00B   8  16   LDA #$2B
02:D00D   8  16   STA $000A,X       ; Set ID $2B.
02:D010   8  16   LDA #$08
02:D012   8  16   STA $000B,X       ; Set subtype 8.
02:D015   8  16   REP #$21          ; Widen A and clear carry.
02:D017  16  16   LDA $05
02:D019  16  16   ADC #$0003
02:D01C  16  16   STA $0005,X       ; Copy X plus three.
02:D01F  16  16   LDA $08
02:D021  16  16   CLC
02:D022  16  16   ADC #$000A
02:D025  16  16   STA $0008,X       ; Copy Y plus ten.
02:D028  16  16   SEP #$30          ; Restore narrow registers on success.
02:D02A   8   8   LDA #$74
02:D02C   8   8   JSL $00851E
02:D030   8   8   SEP #$30          ; Normalize both widths on either path.
```

### 02:D032

Count down the attack.

```asm
; Source    M   X   Instruction       Interpretation
02:D032   8   8   DEC $33           ; Include setup in the duration.
02:D034   8   8   BNE $02:D040      ; Wait while nonzero.
02:D036   8   8   LDA #$00
02:D038   8   8   STA $02           ; Reset action.
02:D03A   8   8   LDA #$04
02:D03C   8   8   STA $7FCD96       ; Send command 4.
02:D040   8   8   JSL $08C673       ; Advance sequence.
02:D044   8   8   RTS
```

### 02:D045

Dispatch defeat.

```asm
; Source    M   X   Instruction       Interpretation
02:D045   8   8   LDX $39
02:D047   8   8   JSR ($D04F,X)     ; Use +$39 for six steps.
02:D04A   8   8   JSL $00D859       ; Submit on return.
02:D04E   8   8   RTS
```

### 02:D05B

Initialize defeat.

```asm
; Source    M   X   Instruction       Interpretation
02:D05B   8   8   STZ $02           ; Clear action.
02:D05D   8   8   STZ $03           ; Clear step.
02:D05F   8   8   LDA #$02
02:D061   8   8   STA $39           ; Advance defeat step to 2.
02:D063   8   8   JSL $2AC082       ; Call helper.
02:D067   8   8   STZ $1EAA         ; Clear $1EAA.
02:D06A   8   8   LDA #$3C
02:D06C   8   8   STA $33           ; Seed 60 and continue.
```

### 02:D06E

Wait for timer underflow.

```asm
; Source    M   X   Instruction       Interpretation
02:D06E   8   8   DEC $33           ; Decrement +$33.
02:D070   8   8   BPL $02:D085      ; BPL includes zero, so 61 calls from 60 are needed.
02:D072   8   8   JSL $2AC0AE       ; Call helper on the negative result.
02:D076   8   8   LDA #$04
02:D078   8   8   STA $39           ; Advance to step 4.
02:D07A   8   8   LDA #$0A
02:D07C   8   8   STA $1EAA         ; Set $1EAA to ten.
02:D07F   8   8   LDA #$3A
02:D081   8   8   JSL $02E7B4       ; Call $02:E7B4 with A equal to $3A.
02:D085   8   8   RTS
```

### 02:D086

Wait on the global flag.

```asm
; Source    M   X   Instruction       Interpretation
02:D086   8   8   LDA $1F3F
02:D089   8   8   BMI $02:D08F      ; Wait while $1F3F bit 7 is set.
02:D08B   8   8   LDA #$06
02:D08D   8   8   STA $39           ; Admit offset six after observing a clear sign. It runs on the next visit.
02:D08F   8   8   RTS
```

### 02:D090

Begin the falling sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:D090   8   8   JSL $08E0F0       ; Request $02/$05 at the current origin before the four $37 requests. The test sees this on t68 after a controlled dialogue close.
02:D094   8   8   STZ $0000         ; Clear absolute $0000.
02:D097   8   8   LDY #$30
02:D099   8   8   JSL $2AD034       ; Make three requests with Y equal to $30.
02:D09D   8   8   LDY #$30
02:D09F   8   8   JSL $2AD034
02:D0A3   8   8   LDY #$30
02:D0A5   8   8   JSL $2AD034
02:D0A9   8   8   LDA #$39
02:D0AB   8   8   STA $11           ; Set +$11 to $39.
02:D0AD   8   8   LDY #$31
02:D0AF   8   8   JSL $2AD034       ; Request with Y equal to $31.
02:D0B3   8   8   LDA #$3B
02:D0B5   8   8   STA $11           ; Set +$11 to $3B.
02:D0B7   8   8   LDA #$0A
02:D0B9   8   8   STA $7FCD96       ; Set command $0A.
02:D0BD   8   8   REP #$20
02:D0BF  16   8   STZ $1C           ; Clear Y speed.
02:D0C1  16   8   SEP #$20
02:D0C3   8   8   LDA #$20
02:D0C5   8   8   STA $1E           ; Set +$1E to $20.
02:D0C7   8   8   LDA #$08
02:D0C9   8   8   STA $39           ; Advance to step 8.
02:D0CB   8   8   LDA #$08
02:D0CD   8   8   JSL $08C690       ; Select sequence 8.
```

### 02:D0D1

Move until contact.

```asm
; Source    M   X   Instruction       Interpretation
02:D0D1   8   8   JSL $00D98D       ; Apply motion.
02:D0D5   8   8   JSL $08CD5E       ; Run collision helper.
02:D0D9   8   8   LDA $2B
02:D0DB   8   8   AND #$04
02:D0DD   8   8   BEQ $02:D0EB      ; Continue while +$2B bit 2 is clear.
02:D0DF   8   8   LDA #$0A
02:D0E1   8   8   STA $39           ; Select step $0A.
02:D0E3   8   8   STA $7FCD9C       ; Publish $0A.
02:D0E7   8   8   LDA #$28
02:D0E9   8   8   STA $33           ; Seed 40.
02:D0EB   8   8   JSL $08C673       ; Tick sequence.
02:D0EF   8   8   RTS
```

### 02:D0F0

Delay final handoff.

```asm
; Source    M   X   Instruction       Interpretation
02:D0F0   8   8   DEC $33
02:D0F2   8   8   BNE $02:D109      ; Wait for zero.
02:D0F4   8   8   LDA #$60
02:D0F6   8   8   LDX #$03
02:D0F8   8   8   LDY #$01
02:D0FA   8   8   JSL $08DFB2       ; Invoke $08:DFB2.
02:D0FE   8   8   STZ $1EAA         ; Clear $1EAA.
02:D101   8   8   STZ $33
02:D103   8   8   LDA #$08
02:D105   8   8   STA $01           ; Select phase 8.
02:D107   8   8   STZ $39           ; Reset +$39.
02:D109   8   8   JSL $08C673       ; Tick sequence.
02:D10D   8   8   RTS
```

### 02:D10E

Dispatch final phase.

```asm
; Source    M   X   Instruction       Interpretation
02:D10E   8   8   LDX $39
02:D110   8   8   JMP ($D113,X)     ; Use +$39 for two steps.
```

### 02:D117

Prepare final wait.

```asm
; Source    M   X   Instruction       Interpretation
02:D117   8   8   LDA #$02
02:D119   8   8   STA $39           ; Advance to step 2.
02:D11B   8   8   STZ $33           ; Clear +$33.
02:D11D   8   8   RTS
```

### 02:D11E

Poll completion.

```asm
; Source    M   X   Instruction       Interpretation
02:D11E   8   8   LDA $33
02:D120   8   8   BMI $02:D12B      ; Branch to cleanup if bit 7 of +$33 is set.
02:D122   8   8   JSL $08C673       ; Otherwise tick sequence.
02:D126   8   8   JSL $2ABFCB       ; Call shared final helper.
02:D12A   8   8   RTS
```

### 2A:BFCB

Dispatch shared completion logic.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFCB   8   8   LDA #$7F
2A:BFCD   8   8   STA $1F4F         ; Set $1F4F to $7F.
2A:BFD0   8   8   LDX $02
2A:BFD2   8   8   JMP ($BFD5,X)     ; Dispatch using +$02.
```

### 2A:C065

Signal completion in helper step 4.

```asm
; Source    M   X   Instruction       Interpretation
2A:C065   8   8   DEC $34
2A:C067   8   8   BNE $2A:C081      ; Return until +$34 reaches zero.
2A:C069   8   8   LDA $09FF
2A:C06C   8   8   AND #$7F
2A:C06E   8   8   BEQ $2A:C07D      ; Skip the boundary updates if low seven player health bits are zero.
2A:C070   8   8   REP #$20
2A:C072  16   8   LDA $1E5D
2A:C075  16   8   STA $1E70
2A:C078  16   8   STA $1E6E
2A:C07B  16   8   SEP #$20
2A:C07D   8   8   LDA #$FF
2A:C07F   8   8   STA $33           ; Write $FF, enabling the negative test on the next controller call.
2A:C081   8   8   RTL
```

### 02:D12B

Release the controller record.

```asm
; Source    M   X   Instruction       Interpretation
02:D12B   8   8   INC $1F36         ; Increment $1F36.
02:D12E   8   8   LDA #$02
02:D130   8   8   STA $1FAE         ; Set $1FAE to 2.
02:D133   8   8   JSL $00DB5C       ; $00:DB5C clears slot words +$00, +$02 and +$0E.
02:D137   8   8   RTS
```

### 02:D138

Dispatch subtype 2 follower.

```asm
; Source    M   X   Instruction       Interpretation
02:D138   8   8   LDX $01
02:D13A   8   8   JMP ($D13D,X)     ; Index three words with +$01.
```

### 02:D143

Initialize follower.

```asm
; Source    M   X   Instruction       Interpretation
02:D143   8   8   JSL $00DA22       ; Slot initializer advances +$01 to 2.
02:D147   8   8   LDA $11
02:D149   8   8   ORA #$30
02:D14B   8   8   STA $11           ; Set +$11 bits $30.
02:D14D   8   8   STZ $03           ; Clear command latch.
02:D14F   8   8   LDA #$04
02:D151   8   8   STA $26           ; Set +$26 to 4.
02:D153   8   8   STA $27           ; Set +$27 to 4.
02:D155   8   8   STZ $28           ; Clear +$28.
02:D157   8   8   REP #$20
02:D159  16   8   LDA #$DC07
02:D15C  16   8   STA $20           ; Store $DC07 in +$20.
02:D15E  16   8   SEP #$20
02:D160   8   8   LDA #$00
02:D162   8   8   STA $12           ; Clear +$12.
02:D164   8   8   LDA #$03
02:D166   8   8   JSL $08C690       ; Select sequence 3 and continue.
```

### 02:D16A

Follow parent and process commands.

```asm
; Source    M   X   Instruction       Interpretation
02:D16A   8   8   REP #$30
02:D16C  16  16   LDX $34           ; Load word parent address from +$34.
02:D16E  16  16   LDA $0005,X
02:D171  16  16   STA $05           ; Copy parent X.
02:D173  16  16   LDA $0008,X
02:D176  16  16   STA $08           ; Copy parent Y.
02:D178  16  16   SEP #$30          ; Narrow both registers.
02:D17A   8   8   LDA $7FCD96       ; Read shared command.
02:D17E   8   8   CMP $02
02:D180   8   8   BEQ $02:D186      ; Keep latch if unchanged.
02:D182   8   8   STA $02           ; Store new command.
02:D184   8   8   STZ $03           ; Reset latch.
02:D186   8   8   LDX $02
02:D188   8   8   JSR ($D198,X)     ; Use command as byte offset.
02:D18B   8   8   JSL $08D752       ; Run player contact.
02:D18F   8   8   JSL $08D79A       ; Scan weapons.
02:D193   8   8   JSL $00D859       ; Submit.
02:D197   8   8   RTS
```

### 02:D1A4

Apply follower command $00.

```asm
; Source    M   X   Instruction       Interpretation
02:D1A4   8   8   LDA $03
02:D1A6   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1A8   8   8   INC $03           ; Latch once.
02:D1AA   8   8   LDA #$03
02:D1AC   8   8   JSL $08C690       ; Start sequence $03.
02:D1B0   8   8   BRA $02:D1F6      ; Join the common tick.
```

### 02:D1B2

Apply follower command $02.

```asm
; Source    M   X   Instruction       Interpretation
02:D1B2   8   8   LDA $03
02:D1B4   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1B6   8   8   INC $03           ; Latch once.
02:D1B8   8   8   LDA #$04
02:D1BA   8   8   JSL $08C690       ; Start sequence $04.
02:D1BE   8   8   BRA $02:D1F6      ; Join the common tick.
```

### 02:D1C0

Apply follower command $04.

```asm
; Source    M   X   Instruction       Interpretation
02:D1C0   8   8   LDA $03
02:D1C2   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1C4   8   8   INC $03           ; Latch once.
02:D1C6   8   8   LDA #$00
02:D1C8   8   8   JSL $08C690       ; Start sequence $00.
02:D1CC   8   8   BRA $02:D1F6      ; Join the common tick.
```

### 02:D1CE

Apply follower command $06.

```asm
; Source    M   X   Instruction       Interpretation
02:D1CE   8   8   LDA $03
02:D1D0   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1D2   8   8   INC $03           ; Latch once.
02:D1D4   8   8   LDA #$01
02:D1D6   8   8   JSL $08C690       ; Start sequence $01.
02:D1DA   8   8   BRA $02:D1F6      ; Join the common tick.
```

### 02:D1DC

Apply follower command $08.

```asm
; Source    M   X   Instruction       Interpretation
02:D1DC   8   8   LDA $03
02:D1DE   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1E0   8   8   INC $03           ; Latch once.
02:D1E2   8   8   LDA #$02
02:D1E4   8   8   JSL $08C690       ; Start sequence $02.
02:D1E8   8   8   BRA $02:D1F6      ; Join the common tick.
```

### 02:D1EA

Apply follower command $0A.

```asm
; Source    M   X   Instruction       Interpretation
02:D1EA   8   8   LDA $03
02:D1EC   8   8   BNE $02:D1F6      ; If latched, go directly to the sequence tick.
02:D1EE   8   8   INC $03           ; Latch once.
02:D1F0   8   8   LDA #$1A
02:D1F2   8   8   JSL $08C690       ; Start sequence $1A.
```

### 02:D1F6

Tick follower sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:D1F6   8   8   JSL $08C673       ; All six commands converge here.
02:D1FA   8   8   RTS
```

### 02:D1FB

Return from follower phase 4.

```asm
; Source    M   X   Instruction       Interpretation
02:D1FB   8   8   RTS               ; No local update on this branch.
```

### 02:D1FC

Apply flash mask.

```asm
; Source    M   X   Instruction       Interpretation
02:D1FC   8   8   LDA $34
02:D1FE   8   8   BEQ $02:D217      ; Return when +$34 is zero.
02:D200   8   8   LDA $35
02:D202   8   8   TSB $11           ; Reapply saved bits.
02:D204   8   8   LDA $09CC
02:D207   8   8   LSR A
02:D208   8   8   LSR A
02:D209   8   8   BCC $02:D20F      ; Bit 1 of $09CC controls mask clearing.
02:D20B   8   8   LDA #$0E
02:D20D   8   8   TRB $11           ; Clear bits $0E if that bit was set.
02:D20F   8   8   DEC $34           ; Decrement timer.
02:D211   8   8   BNE $02:D217
02:D213   8   8   LDA $35
02:D215   8   8   TSB $11           ; Reapply saved mask at expiry.
02:D217   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/bosses/X2.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-actor-61.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-actor-53.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `tools/parity/test_x2_boss_exceptions.py`

## Open questions

- Clock origin. Load both stage-$0A map layers, run $03:D114 and exercise the allocations. With otherwise vacant enemy slots the $61 body occupies $0D18, the controller $0ED8 and the linked follower $0F18. Seed the final gun-count change from one to zero at body X=2824. $03:D2FC executes edits 4, 5 and 6 before the $63 handoff. Earlier gun destruction and approach timing are excluded. With X=2816 and Y=343, a centered buster against one HP at t0 gives $80 and mode six. Offset +78 misses. HP 24 gives $97 and timer 59. The hit still submits source $11:B98E.
- The first freeze starts at t1 and clears $1EAA. t61 releases, sets $1EAA=$0A and requests dialogue $3A. Supply the last close visit at $02:E642 after t66 to control the reader delay. If no small slot is free, a prior clear sign at $1F3F permits immediate progress and a prior set sign keeps the wait. t67 sees the close. t68 requests $02/$05 at $08:E0F0, then $37/$B0 three times and $37/$B1 once via $2A:D034. It selects pose eight, resolves terrain, advances and submits $11:B9D0. These early debris requests are separate from the later common burst.
- The follower consumes $7F:CD96=$0A in the later slot on t68. At t101 the controller is at Y=417. t102 hits the floor at Y=419 and writes $0A to $7F:CD9C. In the ordered peer probe the earlier owner remains mode two at Y=352 until t103, then changes to four and Y=360. t142 enters mode eight. Its first visit initializes another offset. The common machine begins on t144 and registers the palette task at R=205. $09CC=t gives the first common burst at t206 and the independent $09/$80 opportunity at t208.
- The body-only clock supplies the measured shared-task statuses on the next actor visit. Status five reaches the controller at t694. Final palette restoration is t725. Status $FF is read at t726 and +$33 becomes negative at t786. Victory t787 increments $1F36 and writes two at $1FAE. Grounded player t788 selects $1A/$00 and t789 runs $08:B0C2 to $1A/$04. Elapsed dialogue time, camera and the chosen height can shift these values. Queue captures use fixed device reads. No live gameplay or playable XSharp parity is claimed.
- The $61 association comes from dispatch and initialization. No independent character name or playable XSharp parity was established from the reviewed module and roster.
- $00:DAE5 scans words in $0D18 through $10D7 in $40-byte steps, returning M8 and X16. Neither $03:D21C nor $02:CCF9 checks success. The projectile request checks Z and uses a separate $1318 through $1517 pool. Other initial pool pressures remain open.
- Uninterrupted setup step 4 increments health on call 60, reaches 32 on call 122 and advances on call 124. Upward motion integrates immediately while downward motion waits one call. These counts assume actor updates, independent of displayed frames.
- In phase 4, $02:CF0E could set action $0A on a late interrupt. Only five action words precede code at $02:CF7F. No late producer or execution of another entry was established. The row loop relies on valid aligned coordinates.
- Follower phase four entry, cleanup order beyond the measured handoff and subsequent projectile behavior remain unresolved.
