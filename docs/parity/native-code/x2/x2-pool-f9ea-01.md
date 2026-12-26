# X2 — Charge particle allocation, phase gates and exact counter transitions

The player schedules effect ID $01 on entry to charge phase four at 20 counted increments when +$87 bit zero is clear. The $0B48 pool creator decrements a free status to $FF, so the particle runs even in the restricted pass. It follows fixed player coordinates and checks the counter for exactly 80 and, with arms, 140. Both changes retain the existing sequence clock. Loss of health or a phase below four clears the player flag and retires the slot. The 119-byte controller and its hash match the X2 source receipt.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player effect $0B48 + $20*i | +$00 | 1 | Allocated as $FF. Both normal and restricted scans execute this status. | `08:C3F5`, `80:D10F`, `80:D12C`, `80:DB5E` |
| Player effect $0B48 + $20*i | +$01 | 1 | Initial zero becomes one on the first controller call. Any nonzero value bypasses setup. | `2A:C16B`, `2A:C16F`, `80:DB5E` |
| Player effect $0B48 + $20*i | +$05 | 2 | Integer X follows the fixed player address. | `2A:C1C8`, `80:D85C` |
| Player effect $0B48 + $20*i | +$08 | 2 | Integer Y follows the same player. | `2A:C1CD`, `80:D86B` |
| Player effect $0B48 + $20*i | +$0A | 1 | Small effect ID one is doubled at dispatch. | `08:C3FA`, `80:D153` |
| Player effect $0B48 + $20*i | +$0E | 1 | Admission marker. A high bit is cleared before execution. | `80:D151`, `80:D87B`, `80:D882` |
| Player effect $0B48 + $20*i | +$0F | 1 | Sequence record flags. Bit seven selects relative advance. | `08:C686`, `08:C6CD`, `80:DB62` |
| Player effect $0B48 + $20*i | +$10 | 1 | Accumulated mask, initially zero. OR in $04 at 80, then $06 at 140 with arms. | `2A:C17D`, `2A:C1C1`, `2A:C1B9`, `2A:C1D6` |
| Player effect $0B48 + $20*i | +$11 | 1 | Visible flags recomputed as player flags AND $70, OR local +$10. | `2A:C17B`, `2A:C1D8` |
| Player effect $0B48 + $20*i | +$12 | 1 | Queue selector two. | `2A:C175`, `80:D886` |
| Player effect $0B48 + $20*i | +$13 | 1 | Sequence duration decremented once per surviving visit. | `08:C677`, `08:C6C7` |
| Player effect $0B48 + $20*i | +$14 | 2 | Sequence pointer initialized via the original group and retained across later group changes. | `08:C6A9`, `08:C681`, `08:C6C1` |
| Player effect $0B48 + $20*i | +$16 | 1 | Group $6F on initialization, $70 at counter $50 and $71 at $8C with arms. | `2A:C179`, `2A:C1BD`, `2A:C1B5` |
| Player effect $0B48 + $20*i | +$17 | 1 | Current record index with a pending high bit. | `08:C6D2`, `08:C6D6` |
| Player effect $0B48 + $20*i | +$18 | 1 | Explicitly zeroed on initialization. | `2A:C171` |
| Player direct page $09D8 | +$01 | 1 | Outer phase two enters the active route. | `08:9479` |
| Player direct page $09D8 | +$11 | 1 | Player flags at $09E9 supply bits four through six. | `2A:C1D1` |
| Player direct page $09D8 | +$27 | 1 | Player health byte at $09FF. Low seven bits must be nonzero. | `08:95D8`, `2A:C185` |
| Player direct page $09D8 | +$33 | 1 | Nonzero weapon selection requires arms for continued charging. | `08:BBE2`, `08:BD5D` |
| Player direct page $09D8 | +$37 | 1 | Held Shot mask $40. | `08:BC1B`, `08:BC26`, `08:BC5A`, `08:BC8C`, `08:BCCF`, `08:BD13` |
| Player direct page $09D8 | +$57 | 1 | Counter at $0A2F. Player thresholds and particle equality checks are separate. | `08:BC1F`, `08:BC2F`, `08:BC79`, `08:BCAB`, `08:BD00`, `2A:C19E`, `2A:C1AE` |
| Player direct page $09D8 | +$58 | 1 | Charge phase at $0A30. The particle survives for unsigned values at least four. | `08:BC08`, `08:BC45`, `08:BC89`, `08:BCBC`, `08:BD0A`, `2A:C18C` |
| Player direct page $09D8 | +$6E | 1 | Nonzero bypasses phase dispatch. | `08:BC04` |
| Player direct page $09D8 | +$7D | 1 | Nonzero returns before the ordinary charge gate. | `08:BBD7` |
| Player direct page $09D8 | +$87 | 1 | Bit zero suppresses the initial particle request after committing phase four. | `08:BC47`, `08:BC4A` |
| Player direct page $09D8 | +$8F | 1 | A nonzero second stored shot skips parts of the palette update. | `08:BC37`, `08:BC63`, `08:BCCC` |
| Player direct page $09D8 | +$A5 | 1 | Flag at $0A7D. Set bit zero before allocation and clear it when this particle retires. | `08:BC54`, `2A:C195` |
| Player direct page $09D8 | +$05 | 2 | Integer X at $09DD. | `2A:C1C5` |
| Player direct page $09D8 | +$08 | 2 | Integer Y at $09E0. | `2A:C1CA` |
| Global WRAM | $1FD0 | 1 | Arm bit $02 controls the later player phase and the independent particle promotion. | `08:BBDB`, `08:BCB3`, `2A:C1A5` |
| Global WRAM | $1F24 | 1 | Nonzero bypasses the selected player call in this scheduler. | `80:CE9F` |
| Global WRAM | $1F25 | 1 | Selects ordinary or restricted scan. | `80:CEBD`, `80:CF03` |
| Global WRAM | $1F35 | 1 | Selects early or late weapon and effect scheduling. | `80:CEAB`, `80:CEF1` |
| Global WRAM | $00EA | 1 | Selected queue count capped at 32. | `80:D8C5`, `80:D8D6` |
| Global WRAM | $0780 | 64 | Selected list of direct-page words. | `80:D8D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9EC` | `05 FA` | `80` | `80:FA05` | `80:D157` | Player charge particle $01 dispatch word. |
| `80:FA06` | `6B C1 2A` | encoded | `2A:C16B` | `80:FA05` | Player charge particle $01 JSL operand including the target bank. |
| `08:94C6` | `CA 94` | `08` | `08:94CA` | `08:947B` | Player outer phase $00. |
| `08:94C8` | `CB 95` | `08` | `08:95CB` | `08:947B` | Player outer phase $02. |
| `08:BC0D` | `19 BC` | `08` | `08:BC19` | `08:BC0A` | Charge phase $00. |
| `08:BC0F` | `26 BC` | `08` | `08:BC26` | `08:BC0A` | Charge phase $02. |
| `08:BC11` | `5A BC` | `08` | `08:BC5A` | `08:BC0A` | Charge phase $04. |
| `08:BC13` | `8C BC` | `08` | `08:BC8C` | `08:BC0A` | Charge phase $06. |
| `08:BC15` | `CF BC` | `08` | `08:BCCF` | `08:BC0A` | Charge phase $08. |
| `08:BC17` | `13 BD` | `08` | `08:BD13` | `08:BC0A` | Charge phase $0A. |
| `80:D891` | `C5 D8` | `80` | `80:D8C5` | `80:D88C` | The program-bank word at offset two selects the $0780 queue. |
| `80:CEA5` | `28 94 08` | encoded | `08:9428` | `80:CEA4` | Player driver with the encoded target bank. |
| `08:C3F0` | `B1 DA 00` | encoded | `00:DAB1` | `08:C3EF` | Small player effect allocator with the encoded target bank. |
| `2A:C182` | `90 C6 08` | encoded | `08:C690` | `2A:C181` | Initial sequence selection with the encoded target bank. |
| `2A:C199` | `5C DB 00` | encoded | `00:DB5C` | `2A:C198` | Retirement tail transfer with the encoded target bank. |
| `2A:C1DB` | `73 C6 08` | encoded | `08:C673` | `2A:C1DA` | Sequence advance with the encoded target bank. |
| `2A:C1DF` | `59 D8 00` | encoded | `00:D859` | `2A:C1DE` | Camera admission tail transfer with the encoded target bank. |
| `08:9603` | `D1 BB` | `08` | `08:BBD1` | `08:9602` | Active player call into the charge helper. |
| `08:BC57` | `EF C3` | `08` | `08:C3EF` | `08:BC56` | Local tail jump into the effect creator. |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Normal pass enters the effect dispatcher. |
| `80:D133` | `4D D1` | `80` | `80:D14D` | `80:D132` | Restricted pass uses the same entry. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D153

Bank $80 Player charge particle $01 dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D153   8   8   LDA $0A           ; Read the live slot ID from direct page, double into X and index the program-bank word table.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; ID $01 uses the word at $80F9EC.
```

### 80:FA05

Player charge particle $01 long-call bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA05   8   8   JSL $2AC16B       ; Call the original controller, retaining the current direct page.
80:FA09   8   8   RTS               ; The controller uses RTL and this bridge returns locally.
```

### 2A:C16B

Particle initialization and continued eligibility

```asm
; Source    M   X   Instruction       Interpretation
2A:C16B   8   8   LDX $01           ; X8 from the effect pass reads only the lifecycle byte.
2A:C16D   8   8   BNE $2A:C185      ; Any nonzero value skips setup. No dispatch table for this byte.
2A:C16F   8   8   INC $01           ; Initialize once by advancing zero to one.
2A:C171   8   8   STZ $18
2A:C173   8   8   LDA #$02
2A:C175   8   8   STA $12           ; Use queue offset two.
2A:C177   8   8   LDA #$6F
2A:C179   8   8   STA $16           ; Select initial group $6F.
2A:C17B   8   8   STZ $11
2A:C17D   8   8   STZ $10           ; Start with clear accumulated flags.
2A:C17F   8   8   LDA #$00
2A:C181   8   8   JSL $08C690       ; Select sequence zero once. The first eligibility test follows in this update.
2A:C185   8   8   LDA $09FF
2A:C188   8   8   AND #$7F
2A:C18A   8   8   BEQ $2A:C193      ; Zero in the low seven player health bits retires immediately.
2A:C18C   8   8   LDA $0A30
2A:C18F   8   8   CMP #$04
2A:C191   8   8   BCS $2A:C19C      ; Unsigned charge phase four or above continues.
2A:C193   8   8   LDA #$01
2A:C195   8   8   TRB $0A7D         ; Clear just bit zero of the player flags at +$A5.
2A:C198   8   8   JML $00DB5C       ; Retire through a long jump. The service returns directly to the RTS bridge.
```

### 2A:C19C

Charge counter equality tests

```asm
; Source    M   X   Instruction       Interpretation
2A:C19C   8   8   LDX #$70          ; Prepare group $70 in byte X.
2A:C19E   8   8   LDA $0A2F
2A:C1A1   8   8   CMP #$50
2A:C1A3   8   8   BEQ $2A:C1BD      ; Only exact counter $50 takes this branch, independent of arm bit.
2A:C1A5   8   8   LDA $1FD0
2A:C1A8   8   8   BIT #$02
2A:C1AA   8   8   BEQ $2A:C1C3      ; Without the arm upgrade, leave group and accumulated flags unchanged.
2A:C1AC   8   8   LDX #$71          ; Prepare group $71.
2A:C1AE   8   8   LDA $0A2F
2A:C1B1   8   8   CMP #$8C
2A:C1B3   8   8   BNE $2A:C1C3      ; Require an exact counter of $8C for this promotion.
2A:C1B5   8   8   STX $16           ; Change the group byte without selecting a new sequence.
2A:C1B7   8   8   LDA #$06
2A:C1B9   8   8   TSB $10           ; OR $06 into the local flag accumulator.
2A:C1BB   8   8   BRA $2A:C1C3
```

### 2A:C1BD

Charge counter equality tests

```asm
; Source    M   X   Instruction       Interpretation
2A:C1BD   8   8   STX $16           ; The $50 branch writes $70.
2A:C1BF   8   8   LDA #$04
2A:C1C1   8   8   TSB $10           ; OR $04 into the flag accumulator.
```

### 2A:C1C3

Follow the player and present the effect

```asm
; Source    M   X   Instruction       Interpretation
2A:C1C3   8   8   REP #$20
2A:C1C5  16   8   LDA $09DD
2A:C1C8  16   8   STA $05           ; Copy the integer X word from player +$05.
2A:C1CA  16   8   LDA $09E0
2A:C1CD  16   8   STA $08           ; Copy player integer Y. The fractional bytes are untouched.
2A:C1CF  16   8   SEP #$20          ; Return A to byte width before combining flags.
2A:C1D1   8   8   LDA $09E9
2A:C1D4   8   8   AND #$70          ; Preserve only player bits four through six.
2A:C1D6   8   8   ORA $10
2A:C1D8   8   8   STA $11           ; Combine those bits with the latched flags at +$10.
2A:C1DA   8   8   JSL $08C673       ; Advance the existing sequence on every surviving visit, including setup and both promotions.
2A:C1DE   8   8   JML $00D859       ; Transfer to the camera test. No retirement on camera rejection.
```

### 80:CE9F

Player and early effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CE9F   8   8   LDX $1F24
80:CEA2   8   8   BNE $80:CEA8      ; Nonzero $1F24 bypasses this player update without skipping the later effect passes.
80:CEA4   8   8   JSL $089428       ; The player can claim a particle before effect iteration.
80:CEA8   8   8   STZ $0A04
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; Nonzero $1F35 defers this pair of passes.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Weapons are visited first.
80:CEB5   8   8   JSR $D0C2
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Player and early effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0
80:CEBD   8   8   LDA $1F25
80:CEC0   8   8   BEQ $80:CEC7      ; Sample $1F25 again for the effect pass.
80:CEC2   8   8   JSR $D124         ; Restricted effect pass.
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Player and early effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Ordinary effect pass.
```

### 80:CEF1

Later effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; A fresh read of $1F35 gates the later pair.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; Select the weapon pass.
80:CEFB   8   8   JSR $D0C2
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Later effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0
80:CF03   8   8   LDA $1F25
80:CF06   8   8   BEQ $80:CF0D      ; Use the current $1F25 to select the effect pass.
80:CF08   8   8   JSR $D124         ; Restricted pass still executes negative status $FF.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Later effect scheduling

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Ordinary pass.
```

### 80:D107

Scan active effect slots

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Begin at the first small player effect record.
80:D10C  16   8   TCD               ; Install the slot direct page.
80:D10D  16   8   SEP #$30          ; M8/X8 before every active status check and call.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Skip a zero status.
80:D113   8   8   JSR $D14D         ; JSR creates the local return consumed by the bridge RTS.
80:D116   8   8   REP #$21
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020        ; Add $20 to direct page.
80:D11C  16   8   CMP #$0CC8        ; End before $0CC8, after twelve slots.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted effect scan

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30          ; Force byte widths after changing the direct page.
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Skip free slots.
80:D130   8   8   BPL $80:D137      ; Positive statuses take the marker path. The producer writes negative $FF.
80:D132   8   8   JSR $D14D         ; The charge particle still updates in this pass.
80:D135   8   8   BRA $80:D13F
```

### 80:D137

Restricted effect scan

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; Check the old admission bit for a positive status.
80:D13B   8   8   JSL $00D859       ; This route only refreshes visibility.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8        ; Same bounds and stride.
80:D148  16   8   BCC $80:D129
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Common effect preamble

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20          ; SEP sets M8 explicitly. X8 is inherited from either scan.
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear only +$0E bit seven before the ID lookup.
```

### 08:9428

Player entry establishes direct page

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Force byte A and indexes.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Install player base $09D8. Its +$57 and +$58 are the globals $0A2F and $0A30 read by the particle.
```

### 08:9479

Outer player phase

```asm
; Source    M   X   Instruction       Interpretation
08:9479   8   8   LDX $01
08:947B   8   8   JSR ($94C6,X)     ; The byte at +$01 supplies an unscaled word-table offset.
```

### 08:95CB

Active player reaches the charge update

```asm
; Source    M   X   Instruction       Interpretation
08:95CB   8   8   LDA $1F36
08:95CE   8   8   BEQ $08:95DF      ; A zero mode byte enters the regular path.
08:95D0   8   8   BMI $08:95DF      ; Negative mode also enters this path.
08:95D2   8   8   LDA $02
08:95D4   8   8   CMP #$1A
08:95D6   8   8   BEQ $08:95DF
08:95D8   8   8   LDA $27
08:95DA   8   8   BEQ $08:95DF
08:95DC   8   8   JMP $BA9D         ; This state-dependent diversion bypasses the common charge call.
```

### 08:95DF

Active player reaches the charge update

```asm
; Source    M   X   Instruction       Interpretation
08:95DF   8   8   LDA $6B
08:95E1   8   8   BEQ $08:95F9      ; Skip the blink logic when the timer is zero.
08:95E3   8   8   LDA $6B
08:95E5   8   8   AND #$01
08:95E7   8   8   STA $0E
08:95E9   8   8   LDA $02
08:95EB   8   8   CMP #$18
08:95ED   8   8   BEQ $08:95F9
08:95EF   8   8   DEC $6B           ; Decrement the blink timer outside state $18.
08:95F1   8   8   BNE $08:95F9
08:95F3   8   8   LDA #$01
08:95F5   8   8   STA $0E
08:95F7   8   8   STZ $30
08:95F9   8   8   LDA $56
08:95FB   8   8   BEQ $08:95FF
08:95FD   8   8   DEC $56
08:95FF   8   8   JSR $C52E
08:9602   8   8   JSR $BBD1         ; Update charge before the later player-state dispatch.
```

### 08:BBD0

Charge input gates

```asm
; Source    M   X   Instruction       Interpretation
08:BBD0   8   8   RTS               ; Early return used by both hold gates.
```

### 08:BBD1

Charge input gates

```asm
; Source    M   X   Instruction       Interpretation
08:BBD1   8   8   JSR $BDDF         ; Process stored-shot input first.
08:BBD4   8   8   JSR $BE18         ; Advance palette state before checking charge eligibility.
08:BBD7   8   8   LDA $7D
08:BBD9   8   8   BNE $08:BBD0      ; A nonzero +$7D leaves the phase unchanged here.
08:BBDB   8   8   LDA $1FD0
08:BBDE   8   8   BIT #$02
08:BBE0   8   8   BNE $08:BBE6      ; Arm bit two permits the selected weapon path.
08:BBE2   8   8   LDA $33
08:BBE4   8   8   BNE $08:BBEF      ; Without arms, a nonzero weapon selection clears charge.
08:BBE6   8   8   LDA $7C
08:BBE8   8   8   BNE $08:BBEF      ; A nonzero +$7C also resets the phase.
08:BBEA   8   8   LDA $1F36
08:BBED   8   8   BEQ $08:BC04      ; A zero global mode passes to the remaining gate.
08:BBEF   8   8   BIT $87
08:BBF1   8   8   BVC $08:BBFD      ; Bit six controls the optional request.
08:BBF3   8   8   LDA #$40
08:BBF5   8   8   TRB $87
08:BBF7   8   8   LDA #$03
08:BBF9   8   8   JSL $008549
08:BBFD   8   8   STZ $58           ; Clear phase, level and palette timer.
08:BBFF   8   8   STZ $5B
08:BC01   8   8   STZ $5A
08:BC03   8   8   RTS
```

### 08:BC04

Charge input gates

```asm
; Source    M   X   Instruction       Interpretation
08:BC04   8   8   LDA $6E
08:BC06   8   8   BNE $08:BBD0      ; Nonzero +$6E returns without dispatch.
08:BC08   8   8   LDX $58
08:BC0A   8   8   JMP ($BC0D,X)     ; The phase is an even byte offset into six bank $08 words.
```

### 08:BC19

Arm, count and make a single allocation attempt

```asm
; Source    M   X   Instruction       Interpretation
08:BC19   8   8   LDA #$40
08:BC1B   8   8   BIT $37
08:BC1D   8   8   BEQ $08:BC25      ; Held Shot bit $40 starts charging.
08:BC1F   8   8   STZ $57           ; Reset the counter and enter phase two. This visit does not increment.
08:BC21   8   8   LDA #$02
08:BC23   8   8   STA $58
08:BC25   8   8   RTS
```

### 08:BC26

Arm, count and make a single allocation attempt

```asm
; Source    M   X   Instruction       Interpretation
08:BC26   8   8   LDA $37
08:BC28   8   8   BIT #$40
08:BC2A   8   8   BNE $08:BC2F
08:BC2C   8   8   STZ $58           ; Release before threshold cancels the phase.
08:BC2E   8   8   RTS
```

### 08:BC2F

Arm, count and make a single allocation attempt

```asm
; Source    M   X   Instruction       Interpretation
08:BC2F   8   8   INC $57           ; Increment the byte counter before testing.
08:BC31   8   8   LDA $57
08:BC33   8   8   CMP #$14
08:BC35   8   8   BCC $08:BC59      ; Return while below decimal 20.
08:BC37   8   8   LDA $8F
08:BC39   8   8   BNE $08:BC43      ; A stored second shot skips the palette setup only.
08:BC3B   8   8   LDA #$04
08:BC3D   8   8   STA $5B
08:BC3F   8   8   STA $5A
08:BC41   8   8   STZ $82
08:BC43   8   8   LDA #$04
08:BC45   8   8   STA $58           ; Commit phase four before testing the allocation gate.
08:BC47   8   8   LDA $87
08:BC49   8   8   LSR A
08:BC4A   8   8   BCS $08:BC59      ; If bit zero of +$87 is set, return without setting the particle flag or allocating.
08:BC4C   8   8   LDA #$02
08:BC4E   8   8   JSL $008549       ; Submit request two. The service restores caller widths.
08:BC52   8   8   LDA #$01
08:BC54   8   8   TSB $A5           ; Set player +$A5 bit zero before testing capacity. The old bit is not used as a branch condition.
08:BC56   8   8   JMP $C3EF         ; Jump to the allocator wrapper. Its RTS returns to $08:9605.
```

### 08:BC59

Arm, count and make a single allocation attempt

```asm
; Source    M   X   Instruction       Interpretation
08:BC59   8   8   RTS               ; No retry is scheduled here.
```

### 08:C3EF

Charge effect allocation

```asm
; Source    M   X   Instruction       Interpretation
08:C3EF   8   8   JSL $00DAB1       ; Call the small player effect allocator, returning A8 and X16.
```

### 08:C3F3

Claim a particle slot

```asm
; Source    M   X   Instruction       Interpretation
08:C3F3   8  16   BNE $08:C3FD      ; Failure leaves player +$A5 bit zero set on this path and writes no slot.
08:C3F5   8  16   DEC $0000,X       ; Decrement zero as a byte to $FF. Lifecycle +$01 stays zero.
08:C3F8   8  16   LDA #$01
08:C3FA   8  16   STA $000A,X       ; Write ID $01. There is no parameter, origin or owner pointer write.
08:C3FD   8  16   SEP #$10          ; Both outcomes restore byte indexes before returning.
08:C3FF   8   8   RTS
```

### 80:DAB1

First free player effect slot

```asm
; Source    M   X   Instruction       Interpretation
80:DAB1   8   8   REP #$30
80:DAB3  16  16   LDX #$0B48        ; Scan from $0B48 using X16.
80:DAB6  16  16   LDA $0000,X       ; Read the full status and lifecycle word.
80:DAB9  16  16   BEQ $80:DAFF      ; A zero word transfers to the success exit.
80:DABB  16  16   TXA
80:DABC  16  16   CLC
80:DABD  16  16   ADC #$0020
80:DAC0  16  16   TAX
80:DAC1  16  16   CPX #$0CC8        ; After twelve $20-byte records the first excluded address is $0CC8.
80:DAC4  16  16   BCC $80:DAB6
80:DAC6  16  16   SEP #$20
80:DAC8   8  16   LDA #$01          ; A full pool returns one with Z clear. X stays wide.
80:DACA   8  16   RTL
```

### 80:DAFF

Slot found

```asm
; Source    M   X   Instruction       Interpretation
80:DAFF  16  16   SEP #$22          ; Set Z and M8 while keeping X16 for the slot address.
80:DB01   8  16   RTL
```

### 08:BC5A

Phase four advances the counter or releases

```asm
; Source    M   X   Instruction       Interpretation
08:BC5A   8   8   LDA $37
08:BC5C   8   8   BIT #$40
08:BC5E   8   8   BNE $08:BC79      ; Continue on held Shot.
08:BC60   8   8   JSR $BD44         ; Run release preparation.
08:BC63   8   8   LDA $8F
08:BC65   8   8   BNE $08:BC6B      ; A stored shot bypasses the palette reset.
08:BC67   8   8   STZ $5B
08:BC69   8   8   STZ $5A
08:BC6B   8   8   JSR $BD79
08:BC6E   8   8   BEQ $08:BC76      ; The firing filter can skip a request, but the phase still resets.
08:BC70   8   8   LDA #$02
08:BC72   8   8   STA $59
08:BC74   8   8   STZ $A9
08:BC76   8   8   STZ $58           ; Set phase zero, observed by the later particle pass.
08:BC78   8   8   RTS
```

### 08:BC79

Phase four advances the counter or releases

```asm
; Source    M   X   Instruction       Interpretation
08:BC79   8   8   INC $57           ; Increment before comparison.
08:BC7B   8   8   LDA $57
08:BC7D   8   8   CMP #$50
08:BC7F   8   8   BCC $08:BC8B      ; A counter below $50 stays in phase four.
08:BC81   8   8   LDA #$02
08:BC83   8   8   STA $5B
08:BC85   8   8   STA $5A
08:BC87   8   8   LDA #$06
08:BC89   8   8   STA $58           ; The player uses a threshold for phase six. The particle checks equality independently.
08:BC8B   8   8   RTS
```

### 08:BC8C

Phase six requires arm parts to advance

```asm
; Source    M   X   Instruction       Interpretation
08:BC8C   8   8   LDA $37
08:BC8E   8   8   BIT #$40
08:BC90   8   8   BNE $08:BCAB      ; Held input continues counting.
08:BC92   8   8   JSR $BD44
08:BC95   8   8   LDA $8F
08:BC97   8   8   BNE $08:BC9D      ; Bypass the palette clear if the stored byte is set.
08:BC99   8   8   STZ $5B
08:BC9B   8   8   STZ $5A
08:BC9D   8   8   JSR $BD79
08:BCA0   8   8   BEQ $08:BCA8      ; A blocked request still reaches the phase reset.
08:BCA2   8   8   LDA #$08
08:BCA4   8   8   STA $59
08:BCA6   8   8   STZ $A9
08:BCA8   8   8   STZ $58           ; End charging.
08:BCAA   8   8   RTS
```

### 08:BCAB

Phase six requires arm parts to advance

```asm
; Source    M   X   Instruction       Interpretation
08:BCAB   8   8   INC $57           ; Byte increment can wrap on prolonged unarmored holds.
08:BCAD   8   8   LDA $57
08:BCAF   8   8   CMP #$8C
08:BCB1   8   8   BCC $08:BCCE      ; Wait for at least $8C.
08:BCB3   8   8   LDA $1FD0
08:BCB6   8   8   BIT #$02
08:BCB8   8   8   BEQ $08:BCCE      ; Without arm bit $02, remain in phase six.
08:BCBA   8   8   LDA #$08
08:BCBC   8   8   STA $58           ; Enter phase eight.
08:BCBE   8   8   LDA #$01
08:BCC0   8   8   STA $5B
08:BCC2   8   8   STA $5A
08:BCC4   8   8   LDA #$04
08:BCC6   8   8   STA $82
08:BCC8   8   8   LDA #$01
08:BCCA   8   8   STA $8E           ; Set both stored-shot bytes to one.
08:BCCC   8   8   STA $8F
08:BCCE   8   8   RTS
```

### 08:BCCF

Phase eight and the final counter increment

```asm
; Source    M   X   Instruction       Interpretation
08:BCCF   8   8   LDA $37
08:BCD1   8   8   BIT #$40
08:BCD3   8   8   BNE $08:BD00      ; Holding goes to the counter branch.
08:BCD5   8   8   JSR $BD44
08:BCD8   8   8   JSR $BD5D
08:BCDB   8   8   BNE $08:BD12      ; Special release may consume this path after resetting the phase.
08:BCDD   8   8   JSR $BD9A
08:BCE0   8   8   BNE $08:BCF1      ; Use the ordinary release state checks otherwise.
08:BCE2   8   8   BVC $08:BCEC
08:BCE4   8   8   LDA #$02
08:BCE6   8   8   STA $59
08:BCE8   8   8   STZ $A9
08:BCEA   8   8   BRA $08:BCFB
```

### 08:BCEC

Phase eight and the final counter increment

```asm
; Source    M   X   Instruction       Interpretation
08:BCEC   8   8   JSR $BAA4         ; One ordinary release route rejoins the phase clear.
08:BCEF   8   8   BRA $08:BCFD
```

### 08:BCF1

Phase eight and the final counter increment

```asm
; Source    M   X   Instruction       Interpretation
08:BCF1   8   8   JSR $BDC6         ; Another route tests the stored-shot condition.
08:BCF4   8   8   BNE $08:BCFB
08:BCF6   8   8   JSR $BAB2
08:BCF9   8   8   BRA $08:BCFD
```

### 08:BCFB

Phase eight and the final counter increment

```asm
; Source    M   X   Instruction       Interpretation
08:BCFB   8   8   STZ $8E
08:BCFD   8   8   STZ $58           ; Clearing the phase allows the particle to retire.
08:BCFF   8   8   RTS
```

### 08:BD00

Phase eight and the final counter increment

```asm
; Source    M   X   Instruction       Interpretation
08:BD00   8   8   INC $57
08:BD02   8   8   LDA $57
08:BD04   8   8   CMP #$C8
08:BD06   8   8   BCC $08:BD12      ; Stay in phase eight until the counter reaches $C8.
08:BD08   8   8   LDA #$0A
08:BD0A   8   8   STA $58           ; Enter phase $0A. No third particle promotion occurs at this value.
08:BD0C   8   8   LDA #$02
08:BD0E   8   8   STA $8E
08:BD10   8   8   STA $8F
08:BD12   8   8   RTS
```

### 08:BD13

Phase ten holds the count

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDA $37
08:BD15   8   8   BIT #$40
08:BD17   8   8   BNE $08:BD43      ; Held Shot returns without incrementing the counter.
08:BD19   8   8   JSR $BD44
08:BD1C   8   8   JSR $BD5D
08:BD1F   8   8   BNE $08:BD43      ; The special branch can finish release here.
08:BD21   8   8   JSR $BD9A
08:BD24   8   8   BNE $08:BD35      ; Ordinary release consults state and status flags.
08:BD26   8   8   BVC $08:BD30
08:BD28   8   8   LDA #$08
08:BD2A   8   8   STA $59
08:BD2C   8   8   STZ $A9
08:BD2E   8   8   BRA $08:BD3F
```

### 08:BD30

Phase ten holds the count

```asm
; Source    M   X   Instruction       Interpretation
08:BD30   8   8   JSR $BAA4         ; Rejoin the phase clear after the ordinary action.
08:BD33   8   8   BRA $08:BD41
```

### 08:BD35

Phase ten holds the count

```asm
; Source    M   X   Instruction       Interpretation
08:BD35   8   8   JSR $BDC6         ; Test the alternate stored-shot path.
08:BD38   8   8   BNE $08:BD3F
08:BD3A   8   8   JSR $BAB2
08:BD3D   8   8   BRA $08:BD41
```

### 08:BD3F

Phase ten holds the count

```asm
; Source    M   X   Instruction       Interpretation
08:BD3F   8   8   STZ $8E
08:BD41   8   8   STZ $58           ; Reset phase on release.
08:BD43   8   8   RTS
```

### 08:BD5D

Late special release distinction

```asm
; Source    M   X   Instruction       Interpretation
08:BD5D   8   8   LDA $33
08:BD5F   8   8   BEQ $08:BD78      ; Zero selection returns zero to continue ordinary handling.
08:BD61   8   8   STZ $5B
08:BD63   8   8   STZ $5A
08:BD65   8   8   STZ $8F
08:BD67   8   8   JSR $BD79
08:BD6A   8   8   BEQ $08:BD72      ; The state test gates the firing request only.
08:BD6C   8   8   LDA #$04
08:BD6E   8   8   STA $59
08:BD70   8   8   STZ $A9
08:BD72   8   8   STZ $8E
08:BD74   8   8   STZ $58           ; Clear the charge phase even if the request was skipped.
08:BD76   8   8   LDA #$01          ; Return nonzero to finish this release path.
08:BD78   8   8   RTS
```

### 08:C673

Advance the existing sequence

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30          ; Narrow registers after saving status and DB.
08:C677   8   8   DEC $13
08:C679   8   8   BNE $08:C6D8      ; Only an expired duration advances the record.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB               ; Use the common bank $2F.
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance the current pointer by three.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Nonnegative flags commit the next record directly.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Negative flags use the relative displacement instead. There is no group lookup on this entry.
08:C68E  16   8   BRA $08:C6C1
```

### 08:C690

Select the initial sequence

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the selector for a later low-byte read.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF        ; Use only the group byte.
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Three bytes per group directory entry.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X
08:C6A9  16  16   STA $14           ; Store the local word of the group base.
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB               ; Install the corresponding bank.
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the masked selector into a word offset.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y
08:C6BF  16  16   ADC $14           ; Form the initial record address relative to the group base.
```

### 08:C6C1

Commit the sequence and restore status

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; M16 on both paths. X16 from selection or X8 from advancement is normalized immediately afterward.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Reload the local duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Save flags for the next advance.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set the pending bit in +$17.
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore the calling particle widths.
```

### 08:C6DA

Return from the sequence service

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both particle calls return M8/X8.
```

### 80:D859

Camera admission after particle motion

```asm
; Source    M   X   Instruction       Interpretation
80:D859   8   8   REP #$20
80:D85B  16   8   SEC
80:D85C  16   8   LDA $05
80:D85E  16   8   SBC $1E5D
80:D861  16   8   CLC
80:D862  16   8   ADC #$0020
80:D865  16   8   CMP #$0140        ; Require unsigned X relative to camera plus 32 below 320.
80:D868  16   8   BCS $80:D879
80:D86A  16   8   SEC
80:D86B  16   8   LDA $08
80:D86D  16   8   SBC $1E60
80:D870  16   8   CLC
80:D871  16   8   ADC #$0010
80:D874  16   8   CMP #$0100        ; Require unsigned Y relative to camera plus 16 below 256.
80:D877  16   8   BCC $80:D87E
80:D879  16   8   SEP #$20
80:D87B   8   8   STZ $0E           ; Clear the marker only on rejection. The effect remains live.
80:D87D   8   8   RTL
```

### 80:D87E

Camera admission after particle motion

```asm
; Source    M   X   Instruction       Interpretation
80:D87E   8   8   SEP #$20
80:D880   8   8   LDA #$81
80:D882   8   8   STA $0E           ; Mark $81 before queue capacity is tested.
80:D884   8   8   SEP #$30
80:D886   8   8   LDX $12           ; Read offset two set during particle initialization.
80:D888   8   8   BPL $80:D88C
80:D88A   8   8   LDX #$0A
80:D88C   8   8   JMP ($D88F,X)     ; Select the queue by an unscaled byte offset.
```

### 80:D8C5

Queue admission for offset two

```asm
; Source    M   X   Instruction       Interpretation
80:D8C5   8   8   LDA $00EA
80:D8C8   8   8   CMP #$20
80:D8CA   8   8   BCS $80:D8D9      ; A full list drops the append without clearing $81.
80:D8CC   8   8   ASL A
80:D8CD   8   8   TAX
80:D8CE   8   8   REP #$20
80:D8D0  16   8   TDC
80:D8D1  16   8   STA $0780,X       ; Append the effect direct page as a word at twice the old count.
80:D8D4  16   8   SEP #$20
80:D8D6   8   8   INC $00EA         ; Increment the count only on successful insertion.
80:D8D9   8   8   RTL
```

### 80:DB5C

Particle retirement

```asm
; Source    M   X   Instruction       Interpretation
80:DB5C   8   8   REP #$20
80:DB5E  16   8   STZ $00           ; Clear the leading word, including status and lifecycle.
80:DB60  16   8   STZ $02           ; Reset the two action bytes.
80:DB62  16   8   STZ $0E           ; Clear admission and sequence flags. ID and origin are left in memory.
80:DB64  16   8   SEP #$20
80:DB66   8   8   RTL               ; Return through the bridge at $80:FA09.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/parity/armor-poses/x2-charge-particles.json`
- `XSharp.Tests/Fixtures/Armor/x2-charge-particles.csv`
- `XSharp/Engine/Players/NativeChargeParticles.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/Effects/ChargingEffect.cs`
- `XSharp.Tests/NativeChargeParticleTests.cs`

## Open questions

- The retained 205-row X2 charge fixture matches the receipt hash. The counter-based group and the stage rule in NativeChargeParticles agree for all rows of this uninterrupted capture. Changes occur at source frames 322, 382 and 442 for counts 20, 80 and 140. Count 200 at frame 502 changes phase without another group change. The armed path is inferred from phase eight in this trace.
- The ROM tests equality and keeps local state. NativeChargeParticles.Stage derives a minimum stage from phase and retains the higher previous stage. A skipped equality or a restored mid-charge state could separate those rules. The fixture does not establish such a divergence in play.
- Allocation failure skips the slot write after player +$A5 bit zero was set. This path has no immediate retry or flag rollback. Other player resets may clear the bit. Full-pool, suppression, death and interrupted scheduler paths were not exercised.
- The bridge is unique among the eleven $F9EA words. This effect pool has no stage placement family. The separate $08:DFD0 use of ID one targets the $00:DA7D pool. Other indirect creators have not been excluded.
- The matching HunterBaseStudio Crystal Snail metadata supports the restricted-pass identification. This is a static comparison with an existing numeric fixture. No new emulator, compiled test or live runtime parity result is claimed.
