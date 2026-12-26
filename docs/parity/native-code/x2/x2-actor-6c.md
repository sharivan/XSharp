# X2 — Opening actor $6C and its completion signal

X2 USA, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. None of 550 supplied type 3 placement tuples names $6C. Three executable paths write this ID directly into the first enemy slot. The bank $07 sequence clears the argument, runs the actor until $0D54 changes, then starts a separate delay. On an uninterrupted fresh start, one initialization, 50 moving updates and four settled updates give 55 actor calls to the signal. A menu setup path writes argument one to skip travel. The input guard can replace the running sequence before the handshake completes. Routine offsets and indexes are bytes, as established by the slot loop and explicit SEP. ROM bank $80 is the high mirror of the bank-zero selector, directory and bridge used here. Absolute data reads use the reset DBR $06. The Cx4 control calls run from WRAM, distinct from the actor itself in bank $02.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D=$0D18 | +$01 | 1 | Even phase byte. Zero initializes, two moves and four stays active after signaling. | `02:D301`, `02:D342`, `02:D351`, `02:D373` |
| Actor D=$0D18 | +$05 | 2 | Signed integer X starts at -28, moves in steps of five and finishes at 220. No subpixel field is updated here. | `02:D31F`, `02:D347`, `02:D349`, `02:D35C`, `02:D361`, `02:D36F` |
| Actor D=$0D18 | +$08 | 2 | Integer Y set to 79 for either variant. | `02:D324` |
| Actor D=$0D18 | +$0B | 1 | Zero for motion, any nonzero value for immediate settling. The direct menu writer supplies one. | `02:D332` |
| Actor D=$0D18 | +$11 | 1 | Set to $31. Each upper table turn toggles bit 6. | `02:D318`, `02:D3D7`, `02:D3DB` |
| Actor D=$0D18 | +$33 | 2 | First parameter. Its high byte traverses seven values with a direction reversal. The full word resets to $1000 on arrival. | `02:D329`, `02:D377`, `02:D379`, `02:D3CC`, `02:D3E9`, `02:D45D`, `02:D462` |
| Actor D=$0D18 | +$35 | 2 | Second parameter held at $1000 by this controller. | `02:D32E`, `02:D46A`, `02:D46F` |
| Actor D=$0D18 | +$37 | 1 | Parity, normally zero or one. Selects an output parameter and a copy row before toggling. | `02:D336`, `02:D3B8`, `02:D484`, `02:D497`, `02:D49F`, `02:D4A5` |
| Actor D=$0D18 | +$38 | 1 | Direction index zero ascending and one descending. Doubled only for the word dispatch. | `02:D33A`, `02:D3BC`, `02:D3DD`, `02:D3EF` |
| Actor D=$0D18 | +$39 | 1 | Byte index zero through six. The forward lookahead checks the following byte. | `02:D33E`, `02:D3C7`, `02:D3CE`, `02:D3DF`, `02:D3E1`, `02:D3E4`, `02:D3EB`, `02:D3F3` |
| Actor D=$0D18 | +$3B | 1 | Settled countdown. Decrements from four to zero once, then stays at zero. | `02:D34D`, `02:D37D`, `02:D3AC`, `02:D3B0` |
| First type 3 record | $0D18 | 1 | Activity byte, set to one explicitly at all three sites. The normal pass skips zero. | `00:8BFA`, `00:9124`, `07:810F`, `00:D1C9` |
| First type 3 record | $0D22 | 1 | Type byte at +$0A. All three sites choose $6C without reading a stage event. | `00:8BFF`, `00:9129`, `07:8114`, `80:D221` |
| First type 3 record | $0D23 | 1 | Argument byte at +$0B. The opening reset also clears this byte. | `00:912E`, `07:8117`, `02:D332` |
| Absolute low WRAM | $0D54 | 1 | Completion byte. Only when D is $0D18 does this fixed address alias actor +$3C. | `07:811A`, `02:D3B4`, `07:8148` |
| Absolute low WRAM | $0A5F | 1 | Separate counter initialized to 126 after completion in the bank $07 path. | `07:814F`, `07:8156` |
| ROM bank $06 | $DDE2 | 2 | Two byte values $00 and $20, indexed by parity. | `02:D486` |
| ROM bank $06 | $DDE4 | 8 | Seven parameter values $10,$14,$20,$30,$50,$90,$F0 and sentinel $FF. The sentinel is read by lookahead only. | `02:D3C9`, `02:D3D0`, `02:D3E6` |
| Cx4 interface | $7F5E | 1 | Status bit 6 controls busy polling. | `02:D3F6` |
| Cx4 parameter area | $7F8F | 2 | Low and high byte copies of the first parameter before the step. | `02:D45F`, `02:D464` |
| Cx4 parameter area | $7F92 | 2 | Low and high byte copies of the fixed second parameter. | `02:D46C`, `02:D471` |
| Cx4 parameter area | $7F95 | 2 | Alternating little-endian value $2000 or $2020. | `02:D481`, `02:D489` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8827` | `74 88` | `00` | `00:8874` | `00:881F` | Offset zero enters the opening substate dispatch. |
| `00:8829` | `43 90` | `00` | `00:9043` | `00:881F` | Offset two enters the menu dispatcher. |
| `00:882B` | `2D 88` | `00` | `00:882D` | `00:881F` | Offset four enters the bank $07 sequence wrapper. |
| `00:882E` | `00 80 07` | encoded | `07:8000` | `00:882D` | Long entry into the sequence containing the completion loop. |
| `00:8899` | `4D 8B` | `00` | `00:8B4D` | `00:8876` | Opening substate four. |
| `00:8B54` | `CC 8B` | `00` | `00:8BCC` | `00:8B4F` | Second of three local words. |
| `00:8BF5` | `51 DA 00` | encoded | `00:DA51` | `00:8BF4` | Bulk record reset before the first explicit ID store. |
| `00:9048` | `4E 90` | `00` | `00:904E` | `00:9045` | Initialization includes the direct fast-path setup. |
| `00:904A` | `54 91` | `00` | `00:9154` | `00:9045` | Menu input supplies subsequent actor passes. |
| `00:904C` | `BC 91` | `00` | `00:91BC` | `00:9045` | Confirmed selection still processes the actor pool. |
| `00:9075` | `55 DA` | `00` | `00:DA55` | `00:9074` | Near reset including the first actor record. |
| `00:913C` | `C1 D1` | `00` | `00:D1C1` | `00:913B` | Normal actor update in the four-pass loop. |
| `00:919B` | `C1 D1` | `00` | `00:D1C1` | `00:919A` | Subsequent ordinary actor processing. |
| `07:810A` | `51 DA 00` | encoded | `00:DA51` | `07:8109` | Long reset before selecting the moving variant. |
| `07:813D` | `32 88 00` | encoded | `00:8832` | `07:813C` | The input escape can abandon this loop. |
| `07:8141` | `50 D2 00` | encoded | `00:D250` | `07:8140` | Long entry to the actor pass. |
| `07:8145` | `56 D2 00` | encoded | `00:D256` | `07:8144` | Separate long entry to display processing. |
| `00:8858` | `1D 88` | `00` | `00:881D` | `00:8857` | Resume at the task selector on escape. |
| `00:D252` | `C1 D1` | `00` | `00:D1C1` | `00:D251` | First slot starts at $0D18. |
| `00:D257` | `5A D2` | `00` | `00:D25A` | `00:D256` | Display-list service. |
| `80:FC66` | `6D FE` | `80` | `80:FE6D` | `80:D225` | Word slot $80:FC66 for type 3 ID $6C. |
| `80:FE6E` | `01 D3 02` | encoded | `02:D301` | `80:FE6D` | Actor $6C long entry, bank supplied by the operand. |
| `02:D306` | `0C D3` | `02` | `02:D30C` | `02:D303` | Routine zero initializes the record. |
| `02:D308` | `54 D3` | `02` | `02:D354` | `02:D303` | Routine two advances the moving variant. |
| `02:D30A` | `A5 D3` | `02` | `02:D3A5` | `02:D303` | Routine four keeps submitting after the one-shot notification. |
| `02:D313` | `90 C6 08` | encoded | `08:C690` | `02:D312` | Script initialization preserving the caller widths. |
| `02:D355` | `25 D4` | `02` | `02:D425` | `02:D354` | Prepare the alternating operation and submit current coordinates. |
| `02:D358` | `B8 D3` | `02` | `02:D3B8` | `02:D357` | Update the parameter for the next visit. |
| `02:D3A6` | `25 D4` | `02` | `02:D425` | `02:D3A5` | Settled path keeps the alternating operation active. |
| `02:D3A9` | `59 D8 00` | encoded | `00:D859` | `02:D3A8` | Additional submission on settled visits. |
| `02:D3C3` | `C7 D3` | `02` | `02:D3C7` | `02:D3C0` | Forward traversal of the seven live values. |
| `02:D3C5` | `E4 D3` | `02` | `02:D3E4` | `02:D3C0` | Backward traversal after hitting the sentinel. |
| `02:D421` | `89 26 7E` | encoded | `7E:2689` | `02:D420` | Runtime address, nine bytes into the $00:CCF2 to $7E:2680 startup copy. |
| `02:D426` | `F6 D3` | `02` | `02:D3F6` | `02:D425` | Near helper for the fixed request and busy flag. |
| `02:D493` | `80 26 7E` | encoded | `7E:2680` | `02:D492` | RAM entry copied from $00:CCF2 at startup. |
| `02:D49C` | `9B E3 08` | encoded | `08:E39B` | `02:D49B` | Copy by counter before parity changes. |
| `02:D4AC` | `03 E3 08` | encoded | `08:E303` | `02:D4AB` | Queue the combined region using template $06:B160. |
| `02:D4B0` | `59 D8 00` | encoded | `00:D859` | `02:D4AF` | Common draw-window and submission helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:881D

Select the opening, menu or bank $07 sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:881D   8   8   LDX $38           ; Read the even task state in direct page zero.
00:881F   8   8   JSR ($8827,X)     ; Three program-bank words at $8827.
00:8822   8   8   JSR $815F         ; Yield before repeating the dispatch.
00:8825   8   8   BRA $00:881D
```

### 00:882D

Route state four to the long sequence controller.

```asm
; Source    M   X   Instruction       Interpretation
00:882D   8   8   JSL $078000       ; The direct slot writes occur later at $07:810D.
00:8831   8   8   RTS
```

### 00:8874

Call the opening substate before testing input.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   LDX $39
00:8876   8   8   JSR ($8895,X)     ; Offset four reaches the second-level selector.
00:8879   8   8   LDX $39
00:887B   8   8   BEQ $00:8894      ; Substate zero bypasses the later input test.
00:887D   8   8   LDA $AD
00:887F   8   8   BIT #$10
00:8881   8   8   BEQ $00:8894      ; A clear bit 4 returns without switching mode.
```

### 00:8B4D

Dispatch the current opening step.

```asm
; Source    M   X   Instruction       Interpretation
00:8B4D   8   8   LDX $3A
00:8B4F   8   8   JMP ($8B52,X)     ; Offset two leads to a setup that directly selects $6C.
```

### 00:8BCC

First direct creation site, after two earlier records finish.

```asm
; Source    M   X   Instruction       Interpretation
00:8BCC   8   8   STZ $0A19
00:8BCF   8   8   LDA #$01
00:8BD1   8   8   STA $0A39
00:8BD4   8   8   LDA #$01
00:8BD6   8   8   STA $0A18         ; Enable both records at $0A18 and $0A38.
00:8BD9   8   8   STA $0A38
00:8BDC   8   8   STZ $0A20
00:8BDF   8   8   STZ $0A40
00:8BE2   8   8   JSR $8C80         ; Start the repeated pair of local calls.
00:8BE5   8   8   JSR $8DF8
00:8BE8   8   8   JSL $008832       ; Yield with the input escape enabled.
00:8BEC   8   8   LDA $0A18
00:8BEF   8   8   ORA $0A38
00:8BF2   8   8   BNE $00:8BE2      ; Repeat while either active byte is nonzero.
00:8BF4   8   8   JSL $00DA51       ; Clear $09D8 through $1F75 inclusive. This also zeroes +$01, +$0B, +$37 and +$3C in the first slot.
00:8BF8   8   8   LDA #$01
00:8BFA   8   8   STA $0D18         ; Mark $0D18 active.
00:8BFD   8   8   LDA #$6C
00:8BFF   8   8   STA $0D22         ; Store actor $6C at $0D18 + $0A. The argument remains zero from the reset.
00:8C02   8   8   LDY #$02
00:8C04   8   8   JSL $018011
00:8C08   8   8   LDA #$04
00:8C0A   8   8   STA $38           ; Set outer state four and clear the nested task bytes. There is no actor dispatch between the ID store and this transition.
00:8C0C   8   8   STZ $39
00:8C0E   8   8   STZ $3A
00:8C10   8   8   STZ $3B
00:8C12   8   8   STZ $3C
00:8C14   8   8   RTS
```

### 00:9043

Select the menu initialization or later input processing.

```asm
; Source    M   X   Instruction       Interpretation
00:9043   8   8   LDX $39
00:9045   8   8   JMP ($9048,X)     ; Three words use offsets zero, two and four.
```

### 00:904E

Reset the pool before menu setup.

```asm
; Source    M   X   Instruction       Interpretation
00:904E   8   8   LDA #$02
00:9050   8   8   STA $39           ; Schedule substate two for the next menu visit.
00:9052   8   8   STZ $3C           ; Reset the choice byte.
00:9054   8   8   LDA #$1E
00:9056   8   8   JSR $81BD
00:9059   8   8   JSR $8619
00:905C   8   8   LDY #$02
00:905E   8   8   JSR $84EF
00:9061   8   8   STZ $09D1
00:9064   8   8   LDX #$00
00:9066   8   8   JSR $87AF
00:9069   8   8   LDX #$01
00:906B   8   8   JSR $87AF
00:906E   8   8   JSR $8568
00:9071   8   8   JSR $859D
00:9074   8   8   JSR $DA55         ; Call the near form of the same broad clear. The later ID stores follow additional initialization.
```

### 00:9122

Second direct creation site, with argument one and four actor passes.

```asm
; Source    M   X   Instruction       Interpretation
00:9122   8   8   LDA #$01
00:9124   8   8   STA $0D18         ; Set the first record active.
00:9127   8   8   LDA #$6C
00:9129   8   8   STA $0D22         ; Set the type byte to $6C.
00:912C   8   8   LDA #$01
00:912E   8   8   STA $0D23         ; Pass one to suppress the moving phase.
00:9131   8   8   LDY #$02
00:9133   8   8   JSL $018011
00:9137   8   8   LDX #$04          ; Load a four-pass counter after the external request.
00:9139   8   8   PHX               ; Save the counter and D around the actor, display and yield calls.
00:913A   8   8   PHD
00:913B   8   8   JSR $D1C1         ; Run the ordinary actor pool.
00:913E   8   8   JSR $D25A         ; Build display records.
00:9141   8   8   JSR $815F
00:9144   8   8   PLD               ; Restore the caller direct page and counter.
00:9145   8   8   PLX
00:9146   8   8   DEX
00:9147   8   8   BNE $00:9139      ; Repeat until four passes are complete. A fresh slot uses the first for initialization.
00:9149   8   8   STZ $00B4
00:914C   8   8   JSR $8641
00:914F   8   8   LDA #$FF
00:9151   8   8   STA $3B           ; Set the menu timer at task +$3B. This is separate from actor +$3B.
00:9153   8   8   RTS
```

### 00:9185

Test for a menu confirmation.

```asm
; Source    M   X   Instruction       Interpretation
00:9185   8   8   LDA $AD
00:9187   8   8   BIT #$10
00:9189   8   8   BEQ $00:9199      ; Bit 4 clear permits the current actor pass.
00:918B   8   8   LDA #$04
00:918D   8   8   STA $39           ; Otherwise choose the next substate and return before that pass.
00:918F   8   8   LDA #$3C
00:9191   8   8   STA $3B
00:9193   8   8   LDA #$08
00:9195   8   8   STA $0A31
00:9198   8   8   RTS
```

### 00:9199

Continue actor processing while the menu waits.

```asm
; Source    M   X   Instruction       Interpretation
00:9199   8   8   PHD
00:919A   8   8   JSR $D1C1         ; Another normal actor pass can complete the four settled decrements.
00:919D   8   8   PLD               ; Restore D before display setup.
00:919E   8   8   JSR $D25A
00:91A1   8   8   JSL $08CB42
00:91A5   8   8   DEC $3B
00:91A7   8   8   BEQ $00:91AA      ; Zero timer enters menu timeout handling.
00:91A9   8   8   RTS
```

### 07:8100

Third direct creation site, paired with an explicit handshake.

```asm
; Source    M   X   Instruction       Interpretation
07:8100   8   8   JSL $008832       ; Input can leave this sequence before allocation.
07:8104   8   8   LDA $0040
07:8107   8   8   BNE $07:8100      ; Wait until $0040 is zero.
07:8109   8   8   JSL $00DA51       ; The bulk reset clears all actor records.
07:810D   8   8   LDA #$01
07:810F   8   8   STA $0D18         ; Activate slot $0D18.
07:8112   8   8   LDA #$6C
07:8114   8   8   STA $0D22         ; Store ID $6C.
07:8117   8   8   STZ $0D23         ; Explicitly zero its argument to request travel.
07:811A   8   8   STZ $0D54         ; Clear the exact absolute signal tested at $07:8148.
07:811D   8   8   LDY #$02
07:811F   8   8   JSL $018011
07:8123   8   8   LDA #$04
07:8125   8   8   STA $1F22
07:8128   8   8   LDA #$04
07:812A   8   8   STA $1F23
07:812D   8   8   JSL $00D256       ; This call prepares display data without an actor pass.
07:8131   8   8   STZ $00E4
07:8134   8   8   STZ $00E6
07:8137   8   8   LDA #$08
07:8139   8   8   STA $1F22         ; Update the global state before entering the loop.
```

### 07:813C

Run until the actor signals completion or input diverts the task.

```asm
; Source    M   X   Instruction       Interpretation
07:813C   8   8   JSL $008832       ; Yield and test the input escape before every actor call.
07:8140   8   8   JSL $00D250       ; Process the normal actor pool with direct-page preservation.
07:8144   8   8   JSL $00D256       ; Prepare display data before reading the signal.
07:8148   8   8   LDA $0D54
07:814B   8   8   BEQ $07:813C      ; Repeat while $0D54 is zero.
07:814D   8   8   LDA #$7E
07:814F   8   8   STA $0A5F         ; A separate 126-count delay follows. Its loop has no explicit $D250 actor call.
07:8152   8   8   JSL $008832
07:8156   8   8   DEC $0A5F
07:8159   8   8   BNE $07:8152      ; Repeat the input-aware delay.
07:815B   8   8   STZ $0038         ; Restore task state zero with nested offsets four and four.
07:815E   8   8   LDA #$04
07:8160   8   8   STA $0039
07:8163   8   8   LDA #$04
07:8165   8   8   STA $003A
07:8168   8   8   STZ $003B
07:816B   8   8   STZ $003C
07:816E   8   8   JSL $00885B       ; Restore IRQ setup and return.
07:8172   8   8   RTL
```

### 00:8832

The input escape can bypass the remaining actor delay.

```asm
; Source    M   X   Instruction       Interpretation
00:8832   8   8   LDA #$01
00:8834   8   8   JSR $816B         ; Yield once before testing input.
00:8837   8   8   LDA $AD
00:8839   8   8   BIT #$10
00:883B   8   8   BEQ $00:885A      ; Clear bit 4 returns to the current sequence.
00:883D   8   8   JSR $8883
00:8840   8   8   JSR $885F         ; Restore interrupt configuration.
00:8843   8   8   REP #$10          ; Widen X to fetch the stack word.
00:8845   8  16   LDX $8067
00:8848   8  16   TXS               ; Replace the stack instead of unwinding the nested callers.
00:8849   8  16   SEP #$10
00:884B   8   8   LDA #$02
00:884D   8   8   STA $38           ; Choose task state two and clear the nested bytes.
00:884F   8   8   STZ $39
00:8851   8   8   STZ $3A
00:8853   8   8   STZ $3B
00:8855   8   8   STZ $3C
00:8857   8   8   JMP $881D         ; Jump directly back into task dispatch.
```

### 00:885A

Continue the calling sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   RTL               ; This is the normal no-escape return.
```

### 00:D250

Preserve the direct page around the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D250   8   8   PHD
00:D251   8   8   JSR $D1C1         ; Enter the same routine used by the menu.
00:D254   8   8   PLD               ; Restore the task direct page.
00:D255   8   8   RTL
```

### 00:D256

Separate display entry.

```asm
; Source    M   X   Instruction       Interpretation
00:D256   8   8   JSR $D25A         ; Calls $D25A instead of the actor loop.
00:D259   8   8   RTL
```

### 00:D1C1

Choose actor records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Begin at $0D18.
00:D1C6  16   8   TCD
00:D1C7  16   8   SEP #$30          ; Force byte widths before dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip inactive records.
00:D1CD   8   8   JSR $D211         ; Call the selector. The high mirror is shown at $80:D211.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero global flag changes the remaining scan after this slot.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Records have stride $40.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Fifteen records fit below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 80:D211

Resolve the ordinary type 3 ID in the high LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Snapshot old integer X and Y using word loads.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Return to byte mode.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the previous submission bit.
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A             ; Double $6C to obtain $D8.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Table $FB8E plus $D8 selects $FC66. Program bank $00 uses the same bytes as the shown $80 mirror.
```

### 80:FE6D

Bridge from the table to the bank $02 controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FE6D   8   8   JSL $02D301       ; Long call with D at the chosen record.
80:FE71   8   8   RTS               ; Return to the near scheduler after the actor RTL.
```

### 02:D301

Select one of three controller states.

```asm
; Source    M   X   Instruction       Interpretation
02:D301   8   8   LDX $01           ; X is an eight-bit byte offset, not an ordinal.
02:D303   8   8   JMP ($D306,X)     ; Indirect jump uses three little-endian words in bank $02. Each handler returns directly with RTL.
```

### 02:D30C

Set the common state and select travel for a zero argument.

```asm
; Source    M   X   Instruction       Interpretation
02:D30C   8   8   LDA #$01
02:D30E   8   8   STA $16           ; Set assembly index one.
02:D310   8   8   LDA #$00
02:D312   8   8   JSL $08C690       ; Enter the script helper with selector zero. It saves the caller status and data bank.
02:D316   8   8   LDA #$31
02:D318   8   8   STA $11           ; Store attribute byte $31.
02:D31A   8   8   REP #$20
02:D31C  16   8   LDA #$FFE4
02:D31F  16   8   STA $05           ; Initialize integer X to -28.
02:D321  16   8   LDA #$004F
02:D324  16   8   STA $08           ; Initialize integer Y to 79.
02:D326  16   8   LDA #$1000
02:D329  16   8   STA $33           ; First parameter word starts at $1000.
02:D32B  16   8   LDA #$1000
02:D32E  16   8   STA $35           ; Second parameter word also starts at $1000.
02:D330  16   8   SEP #$20
02:D332   8   8   LDA $0B
02:D334   8   8   BNE $02:D345      ; Nonzero takes the direct settled path.
02:D336   8   8   STZ $37           ; Initialize transfer parity only on the moving branch.
02:D338   8   8   LDA #$00
02:D33A   8   8   STA $38           ; Select the ascending table pass.
02:D33C   8   8   LDA #$00
02:D33E   8   8   STA $39           ; Start at table index zero.
02:D340   8   8   LDA #$02
02:D342   8   8   STA $01           ; Schedule routine two. This call does not move the object.
02:D344   8   8   RTL
```

### 02:D345

Skip the travel phase for a nonzero argument.

```asm
; Source    M   X   Instruction       Interpretation
02:D345   8   8   LDA #$DC
02:D347   8   8   STA $05           ; Low X becomes $DC and high X becomes zero, giving 220.
02:D349   8   8   STZ $06
02:D34B   8   8   LDA #$04
02:D34D   8   8   STA $3B           ; Arm four settled visits.
02:D34F   8   8   LDA #$04
02:D351   8   8   STA $01           ; Enter routine four without the moving path display writes. This branch relies on the previous clear for +$37.
02:D353   8   8   RTL
```

### 02:D354

Submit the previous position and parameters before advancing X.

```asm
; Source    M   X   Instruction       Interpretation
02:D354   8   8   JSR $D425         ; Run the shared operation and first position submission.
02:D357   8   8   JSR $D3B8         ; Inspect the newly toggled parity before changing the next parameter.
02:D35A   8   8   REP #$21          ; Set word accumulator and clear carry.
02:D35C  16   8   LDA $05
02:D35E  16   8   ADC #$0005        ; Add five integer pixels.
02:D361  16   8   STA $05
02:D363  16   8   SEP #$20
02:D365   8   8   LDA $06
02:D367   8   8   BMI $02:D3A4      ; A negative high byte defers the low-byte comparison.
02:D369   8   8   LDA #$DC
02:D36B   8   8   CMP $05
02:D36D   8   8   BCS $02:D3A4      ; The comparison is $DC minus low X. Carry set includes equality and continues moving.
02:D36F   8   8   STA $05           ; Starting from -28 the 49th update gives 217. Update 50 gives 222, clamped to 220.
02:D371   8   8   LDA #$04
02:D373   8   8   STA $01           ; Schedule settled state four.
02:D375   8   8   LDA #$10
02:D377   8   8   STZ $33
02:D379   8   8   STA $34           ; Reset the first parameter to $1000.
02:D37B   8   8   LDA #$04
02:D37D   8   8   STA $3B           ; Arm four subsequent visits. No decrement occurs here.
02:D37F   8   8   REP #$20
02:D381  16   8   STZ $00BD         ; Clear both words at $00BD and $00BF.
02:D384  16   8   STZ $00BF
02:D387  16   8   SEP #$20
02:D389   8   8   LDY #$12
02:D38B   8   8   JSL $018011       ; First of two transition-only calls, with Y=$12 then $2E.
02:D38F   8   8   LDY #$2E
02:D391   8   8   JSL $018011
02:D395   8   8   LDA #$38
02:D397   8   8   STA $00CE         ; Set $00CE to $38.
02:D39A   8   8   LDA #$03
02:D39C   8   8   STA $00C7         ; Set $00C7 to three.
02:D39F   8   8   LDA #$17
02:D3A1   8   8   STA $00C1         ; Set $00C1 to $17 and return.
02:D3A4   8   8   RTL
```

### 02:D3A5

Signal after four settled visits and remain active.

```asm
; Source    M   X   Instruction       Interpretation
02:D3A5   8   8   JSR $D425         ; The shared operation already calls $00:D859.
02:D3A8   8   8   JSL $00D859       ; Request a second submission before testing the countdown.
02:D3AC   8   8   LDA $3B
02:D3AE   8   8   BEQ $02:D3B7      ; Zero skips both decrement and signal. Subsequent visits still issue the two requests.
02:D3B0   8   8   DEC $3B
02:D3B2   8   8   BNE $02:D3B7      ; Nonzero after decrement keeps waiting.
02:D3B4   8   8   INC $0D54         ; Increment absolute $0D54 once. This is +$3C only for the first slot. No retirement or state change follows.
02:D3B7   8   8   RTL
```

### 02:D3B8

Step the parameter on even moving visits only.

```asm
; Source    M   X   Instruction       Interpretation
02:D3B8   8   8   LDA $37
02:D3BA   8   8   BNE $02:D3E3      ; The preceding helper changed +$37. Its nonzero value skips the step.
02:D3BC   8   8   LDA $38
02:D3BE   8   8   ASL A             ; Double the 0 or 1 direction index.
02:D3BF   8   8   TAX
02:D3C0   8   8   JMP ($D3C3,X)     ; Dispatch through bank $02 words.
```

### 02:D3C7

Advance to the upper endpoint and reverse direction.

```asm
; Source    M   X   Instruction       Interpretation
02:D3C7   8   8   LDX $39
02:D3C9   8   8   LDA $DDE4,X       ; Read the current byte from $06:DDE4 + X.
02:D3CC   8   8   STA $34           ; Replace only the high byte of the first parameter.
02:D3CE   8   8   INC $39           ; Increment the stored index while X remains the old one.
02:D3D0   8   8   LDA $DDE5,X       ; Peek at the next table byte, not the newly written high byte.
02:D3D3   8   8   CMP #$FF
02:D3D5   8   8   BNE $02:D3E3      ; Skip reversal unless the next byte is $FF.
02:D3D7   8   8   LDA $11
02:D3D9   8   8   EOR #$40
02:D3DB   8   8   STA $11           ; Toggle attribute bit 6 at index six.
02:D3DD   8   8   INC $38           ; Switch to descending.
02:D3DF   8   8   DEC $39           ; Two decrements after the earlier increment leave index five, avoiding a duplicate upper endpoint.
02:D3E1   8   8   DEC $39
02:D3E3   8   8   RTS
```

### 02:D3E4

Return to the lower endpoint.

```asm
; Source    M   X   Instruction       Interpretation
02:D3E4   8   8   LDX $39
02:D3E6   8   8   LDA $DDE4,X
02:D3E9   8   8   STA $34           ; Copy the current table value to +$34.
02:D3EB   8   8   DEC $39
02:D3ED   8   8   BPL $02:D3F5      ; A nonnegative decremented index continues downward.
02:D3EF   8   8   STZ $38           ; Underflow at zero restores the ascending mode.
02:D3F1   8   8   LDA #$01
02:D3F3   8   8   STA $39           ; Restart at index one, avoiding a duplicate lower endpoint. With zero-initialized parity, upper turns occur on moving visits 14 and 38.
02:D3F5   8   8   RTS
```

### 02:D3F6

Wait for the Cx4 interface and stage the fixed request.

```asm
; Source    M   X   Instruction       Interpretation
02:D3F6   8   8   BIT $7F5E         ; Memory BIT places status bit 6 into V.
02:D3F9   8   8   BVS $02:D3F6      ; Poll while busy.
02:D3FB   8   8   LDA #$00
02:D3FD   8   8   STA $7F40         ; Write a seven-byte request starting at $7F40.
02:D400   8   8   LDA #$B0
02:D402   8   8   STA $7F41
02:D405   8   8   LDA #$28
02:D407   8   8   STA $7F42
02:D40A   8   8   LDA #$00
02:D40C   8   8   STA $7F43
02:D40F   8   8   LDA #$06
02:D411   8   8   STA $7F44
02:D414   8   8   LDA #$00
02:D416   8   8   STA $7F45
02:D419   8   8   LDA #$66
02:D41B   8   8   STA $7F46         ; Last byte at $7F46.
02:D41E   8   8   LDA #$00
02:D420   8   8   JSL $7E2689       ; A zero argument enters the RAM copy at $7E:2689. Its source BRL at $00:CCFB resolves to $00:CDF1, relocated to $7E:277F.
02:D424   8   8   RTS
```

### 02:D425

Alternate two work ranges and queue a combined transfer.

```asm
; Source    M   X   Instruction       Interpretation
02:D425   8   8   JSR $D3F6         ; Stage the first request before filling the next parameter area.
02:D428   8   8   STZ $7F80         ; Clear the first parameter bytes beginning at $7F80.
02:D42B   8   8   STZ $7F81
02:D42E   8   8   STZ $7F82
02:D431   8   8   LDA #$18
02:D433   8   8   STA $7F83
02:D436   8   8   STZ $7F84
02:D439   8   8   STZ $7F85
02:D43C   8   8   LDA #$20
02:D43E   8   8   STA $7F86
02:D441   8   8   STZ $7F87
02:D444   8   8   STZ $7F88
02:D447   8   8   LDA #$30
02:D449   8   8   STA $7F89
02:D44C   8   8   STZ $7F8A
02:D44F   8   8   STZ $7F8B
02:D452   8   8   LDA #$40
02:D454   8   8   STA $7F8C
02:D457   8   8   STZ $7F8D
02:D45A   8   8   STZ $7F8E
02:D45D   8   8   LDA $33
02:D45F   8   8   STA $7F8F         ; Copy +$33 and +$34 into $7F8F and $7F90 in low-byte order.
02:D462   8   8   LDA $34
02:D464   8   8   STA $7F90
02:D467   8   8   STZ $7F91
02:D46A   8   8   LDA $35
02:D46C   8   8   STA $7F92         ; Copy +$35 and +$36 into $7F92 and $7F93.
02:D46F   8   8   LDA $36
02:D471   8   8   STA $7F93
02:D474   8   8   STZ $7F94
02:D477   8   8   LDA #$00
02:D479   8   8   STA $7F95
02:D47C   8   8   STZ $7F97
02:D47F   8   8   LDA #$20
02:D481   8   8   STA $7F96         ; Write the high byte $20 of the alternating parameter.
02:D484   8   8   LDX $37
02:D486   8   8   LDA $DDE2,X       ; Read $00 or $20 at $06:DDE2 + old parity.
02:D489   8   8   STA $7F95         ; The pair at $7F95 is $2000 or $2020.
02:D48C   8   8   LDA #$03
02:D48E   8   8   LDX #$01
02:D490   8   8   LDY #$00
02:D492   8   8   JSL $7E2680       ; Runtime $7E:2680 enters with A=3, X=1, Y=0. ROM source $00:CCF2 branches to $00:CD07, relocated to $7E:2695.
02:D496   8   8   CLC
02:D497   8   8   LDA $37
02:D499   8   8   ADC #$06          ; Add six to the old parity for copy index six or seven.
02:D49B   8   8   JSL $08E39B       ; The copy service uses eight-byte rows at $06:B1A0. Rows six and seven copy $300 bytes each into $7F:C040 and $7F:C340.
02:D49F   8   8   INC $37           ; Increment parity after the copy.
02:D4A1   8   8   LDA $37
02:D4A3   8   8   AND #$01
02:D4A5   8   8   STA $37           ; Retain bit zero only.
02:D4A7   8   8   BNE $02:D4AF      ; Odd result skips queue submission.
02:D4A9   8   8   LDX #$10
02:D4AB   8   8   JSL $08E303       ; On wrap to zero use the $10 template offset. Eight $C0-byte transfers cover both $300-byte copies.
02:D4AF   8   8   JSL $00D859       ; Submit with the current coordinates before the calling action increments X.
02:D4B3   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`

## Open questions

- The timing is in completed actor calls with no interruption or external writes. It is not a count of display frames. The menu setup loop alone supplies only four calls, including initialization, so a freshly reset fast path still has one settled call left.
- The three stores establish programmatic creation sites. A playthrough invoking each site, the on-screen identity, emulator timing and host equivalence are unverified. A combat name is not inferred from the use of the enemy directory.
- Both phases call a common submission helper, and settled visits call it again. Two requests do not establish two visible objects. The busy waits, queue consumption and output of the coprocessor were not simulated.
