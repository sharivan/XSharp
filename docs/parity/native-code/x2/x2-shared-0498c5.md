# X2 — B90. Weather orb camera admission, weapon feedback and placement reuse

Entry $04:98C5 at file $0218C5, DBR $06, M8/X8 and D at the enemy. Stage 02 events 8, 22, 72 and 82 each admit ID $20 into an actor slot. The controller in the small pool is a separate placement. These controls keep a standing player 25 pixels left and six below each orb. On the third local visit the weapon pass initializes the shot, the orb takes damage and requests a weather change, then the small-slot owner processes the timer.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Orb | +$01 | 2 | Mode and step. Crystal Hunter changes both in one write. | `04:98D9`, `04:9975`, `04:9986`, `01:8E4C` |
| Orb | +$0C | 2 | Low word of the placement pointer in bank $7E. | `01:8DF0`, `01:8DFC` |
| Orb | +$11 | 1 | Attribute byte. Mask $0E is saved at +$33. | `04:98DF`, `04:98E3`, `04:990F`, `04:995D`, `04:99D8` |
| Orb | +$20 | 2 | Bank-six descriptor for player and weapon contacts. | `04:98F8`, `08:D8D7`, `08:D8A5`, `08:D8B0` |
| Orb | +$26 | 3 | Contact power, HP and damage row. | `04:98E5`, `04:98E9`, `04:98FE`, `04:9948` |
| Orb | +$36 | 3 | Long pointer to the indication source. | `04:9A03`, `04:9A09`, `04:9A15` |
| Orb | +$39 | 1 | Remaining live updates before the default returns. | `04:9902`, `04:9911`, `04:9915`, `04:9946` |
| Crystal Hunter | +$38 | 2 | Pointer to the actor under the retained weapon. | `01:8DE5`, `01:8E24`, `01:8E3D` |
| Low WRAM | $1F2F | 1 | Effective weapon ID supplying the mapping column. | `04:992E`, `04:99E5` |
| Low WRAM | $04A0 | 32 | Shared staging destination. Compare transfer offsets only. | `04:9A17` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:98CB` | `D3 98` | `04` | `04:98D3` | `04:98C7` | Main mode 0. |
| `04:98CD` | `0D 99` | `04` | `04:990D` | `04:98C7` | Main mode 2. |
| `04:98CF` | `7B 99` | `04` | `04:997B` | `04:98C7` | Main mode 4. |
| `04:98D1` | `D6 99` | `04` | `04:99D6` | `04:98C7` | Main mode 6. |
| `04:9980` | `84 99` | `04` | `04:9984` | `04:997D` | Depleted step 0. |
| `04:9982` | `C6 99` | `04` | `04:99C6` | `04:997D` | Depleted step 2. |
| `04:98D4` | `22 DA 00` | encoded | `00:DA22` | `04:98D3` | ID and key. |
| `04:9907` | `90 C6 08` | encoded | `08:C690` | `04:9906` | Select pose. |
| `04:990B` | `DF 99` | `04` | `04:99DF` | `04:990A` | Default indication. |
| `04:9921` | `7F CC 08` | encoded | `08:CC7F` | `04:9920` | Player solid response. |
| `04:9925` | `51 D6 08` | encoded | `08:D651` | `04:9924` | Player flags. |
| `04:9929` | `9A D7 08` | encoded | `08:D79A` | `04:9928` | Weapon response. |
| `04:993E` | `27 FD 07` | encoded | `07:FD27` | `04:993D` | Queue request. |
| `04:9942` | `E3 99` | `04` | `04:99E3` | `04:9941` | Shot-dependent indication. |
| `04:996A` | `4B DB 00` | encoded | `00:DB4B` | `04:9969` | Live retirement. |
| `04:998B` | `2B B1 01` | encoded | `01:B12B` | `04:998A` | First effect group. |
| `04:99A1` | `2B B1 01` | encoded | `01:B12B` | `04:99A0` | Second effect group. |
| `04:99D2` | `5C DB 00` | encoded | `00:DB5C` | `04:99D1` | Depleted retirement. |
| `04:99DB` | `59 D8 00` | encoded | `00:D859` | `04:99DA` | Draw only. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A38B` | `03238B` | `00:DA2F`, `00:DA34` | 1 | 2 | 1 + 1 | 2 | Operand `06:A34D`, first byte index 62. Type 3 ID $20. Sheet and resource key. |
| `2F:A093` | `17A093` | `08:C6A5`, `08:C6AD` | 1 | 3 | 2 + 1 | 3 | Operand `2F:A000`, first byte index 147. Sheet $31. One long pointer. |
| `06:C8B9` | `0348B9` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51385. Orb offset pair and contact radii. |
| `06:C8C3` | `0348C3` | `04:9954` | 2 | 1 | 1 | 2 | Surviving hit poses. |
| `06:C8CB` | `0348CB` | `04:9935` | 35 | 1 | 1 | 35 | All mapped and unmapped columns through ID $22 in the overlap control. |
| `06:C8C5` | `0348C5` | `04:99F3` | 2 | 1 | 1 | 2 | Local feedback source offsets for admitted commands. |
| `06:C8C9` | `0348C9` | `04:99F3` | 2 | 1 | 1 | 2 | Operand `06:C8C5`, first byte index 4. Local feedback source offsets for admitted commands. |
| `06:C8D2` | `0348D2` | `04:99EC` | 2 | 1 | 1 | 2 | Operand `06:C8CB`, first byte index 7. The second lookup only runs for a mapped hit. |
| `06:C8D7` | `0348D7` | `04:99EC` | 1 | 1 | 1 | 1 | Operand `06:C8CB`, first byte index 12. The second lookup only runs for a mapped hit. |
| `06:C8D9` | `0348D9` | `04:99EC` | 1 | 1 | 1 | 1 | Operand `06:C8CB`, first byte index 14. The second lookup only runs for a mapped hit. |
| `06:C8DB` | `0348DB` | `04:99EC` | 2 | 1 | 1 | 2 | Operand `06:C8CB`, first byte index 16. The second lookup only runs for a mapped hit. |
| `06:C8E0` | `0348E0` | `04:99EC` | 1 | 1 | 1 | 1 | Operand `06:C8CB`, first byte index 21. The second lookup only runs for a mapped hit. |
| `06:C8E2` | `0348E2` | `04:99EC` | 1 | 1 | 1 | 1 | Operand `06:C8CB`, first byte index 23. The second lookup only runs for a mapped hit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:98C5

Dispatch by the even main byte.

```asm
; Source    M   X   Instruction       Interpretation
04:98C5   8   8   LDX $01
04:98C7   8   8   JSR ($98CB,X)     ; The weapon writes byte offset six after a surviving Crystal Hunter hit.
04:98CA   8   8   RTL
```

### 04:98D3

Initialize and fall through into the live path.

```asm
; Source    M   X   Instruction       Interpretation
04:98D3   8   8   JSL $00DA22       ; ID $20 selects sheet $31 and key $3C.
04:98D7   8   8   LDA #$02
04:98D9   8   8   STA $01
04:98DB   8   8   STZ $02
04:98DD   8   8   STZ $03
04:98DF   8   8   LDA $11
04:98E1   8   8   AND #$0E
04:98E3   8   8   STA $33           ; Save mask $0E for reuse.
04:98E5   8   8   STZ $26           ; Zero contact damage.
04:98E7   8   8   LDA #$40
04:98E9   8   8   STA $27           ; Initial HP 64.
04:98EB   8   8   LDA #$04
04:98ED   8   8   STA $12           ; Queue offset four.
04:98EF   8   8   REP #$20
04:98F1  16   8   STZ $1A
04:98F3  16   8   STZ $1C
04:98F5  16   8   LDA #$C8B9
04:98F8  16   8   STA $20           ; Descriptor $06:C8B9.
04:98FA  16   8   SEP #$20
04:98FC   8   8   LDA #$01
04:98FE   8   8   STA $28           ; Use row one for incoming weapons.
04:9900   8   8   STZ $34
04:9902   8   8   STZ $39
04:9904   8   8   LDA #$00
04:9906   8   8   JSL $08C690
04:990A   8   8   JSR $99DF         ; First transfer on visit zero.
```

### 04:990D

Decide whether the default indication should be restored.

```asm
; Source    M   X   Instruction       Interpretation
04:990D   8   8   LDA $33
04:990F   8   8   TSB $11           ; Restore the saved bits at the start of another live visit.
04:9911   8   8   LDA $39
04:9913   8   8   BEQ $04:9919      ; The visit that begins with zero restores the default.
04:9915   8   8   DEC $39           ; After Bubble Splash, decrement one to zero on 62.
04:9917   8   8   BRA $04:991C
```

### 04:9919

Submit the default transfer.

```asm
; Source    M   X   Instruction       Interpretation
04:9919   8   8   JSR $99DF         ; Second transfer on visit zero, then once per live visit with no indication.
```

### 04:991C

Resolve the player, test the weapon and submit a mapped request.

```asm
; Source    M   X   Instruction       Interpretation
04:991C   8   8   LDA #$80
04:991E   8   8   TSB $2C
04:9920   8   8   JSL $08CC7F       ; Solid correction precedes weapon contact.
04:9924   8   8   JSL $08D651       ; Set player contact flags.
04:9928   8   8   JSL $08D79A
04:992C   8   8   BEQ $04:995F      ; Z clear for a hit. The first hit can be lethal.
04:992E   8   8   LDX $1F2F
04:9931   8   8   CPX #$23
04:9933   8   8   BPL $04:9948      ; Column 35 bypasses the mapping in the response control.
04:9935   8   8   LDA $C8CB,X       ; 35 one-byte mapping entries.
04:9938   8   8   BMI $04:9948
04:993A   8   8   STA $0000
04:993D   8   8   JSL $07FD27       ; The queue refresh runs even for a duplicate.
04:9941   8   8   JSR $99E3         ; Local indication is independent of queue acceptance.
04:9944   8   8   LDA #$3C
04:9946   8   8   STA $39           ; Set 60 even when player HP suppressed the transfer.
```

### 04:9948

Select the surviving pose or enter depletion.

```asm
; Source    M   X   Instruction       Interpretation
04:9948   8   8   LDA $27
04:994A   8   8   AND #$7F          ; Strip transient bit seven.
04:994C   8   8   BEQ $04:9973      ; Lethal requests arrive here after feedback.
04:994E   8   8   LSR A
04:994F   8   8   LSR A
04:9950   8   8   LSR A
04:9951   8   8   LSR A
04:9952   8   8   LSR A
04:9953   8   8   TAX
04:9954   8   8   LDA $C8C3,X       ; Pose index zero for 1 through 31 HP, one for 32 through 63.
04:9957   8   8   JSL $08C690
04:995B   8   8   LDA #$0E
04:995D   8   8   TRB $11           ; Clear the saved attribute bits for the rest of this visit.
```

### 04:995F

Common live advance and outer-range check.

```asm
; Source    M   X   Instruction       Interpretation
04:995F   8   8   JSL $08C673       ; Also reached on the lethal visit.
04:9963   8   8   JSL $00D813
04:9967   8   8   BCC $04:996E      ; In range for relative X -64 through 319.
04:9969   8   8   JSL $00DB4B       ; Clear the placement and release the slot.
```

### 04:996D

Return after live release.

```asm
; Source    M   X   Instruction       Interpretation
04:996D   8  16   RTS               ; The release helper returns with X16.
```

### 04:996E

Submit in the inner range.

```asm
; Source    M   X   Instruction       Interpretation
04:996E   8   8   JSL $00D859       ; Relative X -32 through 287.
04:9972   8   8   RTS
```

### 04:9973

Arm the depleted path.

```asm
; Source    M   X   Instruction       Interpretation
04:9973   8   8   LDA #$04
04:9975   8   8   STA $01           ; Mode four, step zero.
04:9977   8   8   STZ $02
04:9979   8   8   BRA $04:995F
```

### 04:997B

Dispatch depletion.

```asm
; Source    M   X   Instruction       Interpretation
04:997B   8   8   LDX $02
04:997D   8   8   JMP ($9980,X)     ; Step two skips allocation.
```

### 04:9984

One set of ten attempts.

```asm
; Source    M   X   Instruction       Interpretation
04:9984   8   8   LDA #$02
04:9986   8   8   STA $02           ; Advance the step before the first request.
04:9988   8   8   LDY #$36          ; First five use subtype $B6.
04:998A   8   8   JSL $01B12B
04:998E   8   8   JSL $01B12B
04:9992   8   8   JSL $01B12B
04:9996   8   8   JSL $01B12B
04:999A   8   8   JSL $01B12B
04:999E   8   8   LDY #$37          ; Last five use subtype $B7.
04:99A0   8   8   JSL $01B12B
04:99A4   8   8   JSL $01B12B
04:99A8   8   8   JSL $01B12B
04:99AC   8   8   JSL $01B12B
04:99B0   8   8   JSL $01B12B
04:99B4   8   8   LDA #$04
04:99B6   8   8   JSL $08C690       ; Residual pose four.
04:99BA   8   8   LDA #$2C
04:99BC   8   8   JSL $00851E
04:99C0   8   8   LDA #$09
04:99C2   8   8   JSL $08DFF5       ; Drop row nine runs even with zero vacancies.
```

### 04:99C6

Residual draw and outer range.

```asm
; Source    M   X   Instruction       Interpretation
04:99C6   8   8   JSL $00D813
04:99CA   8   8   BCS $04:99D1      ; A later outer miss skips rearming.
04:99CC   8   8   JSL $00D859
04:99D0   8   8   RTS
```

### 04:99D1

Retire without writing the placement.

```asm
; Source    M   X   Instruction       Interpretation
04:99D1   8   8   JSL $00DB5C       ; At event 8 the flag at $7E:FA2A stays one.
04:99D5   8   8   RTS
```

### 04:99D6

Retained after the weapon sets mode six.

```asm
; Source    M   X   Instruction       Interpretation
04:99D6   8   8   LDA $33
04:99D8   8   8   TSB $11           ; Restore attributes despite skipping the live path.
04:99DA   8   8   JSL $00D859       ; No range retirement, hit scan or indication decrement.
04:99DE   8   8   RTS
```

### 04:99DF

Default source offset.

```asm
; Source    M   X   Instruction       Interpretation
04:99DF   8   8   LDY #$00          ; Y zero.
04:99E1   8   8   BRA $04:99F7
```

### 04:99E3

Resolve a local indication.

```asm
; Source    M   X   Instruction       Interpretation
04:99E3   8   8   LDY #$00
04:99E5   8   8   LDX $1F2F
04:99E8   8   8   CPX #$23
04:99EA   8   8   BPL $04:99F7
04:99EC   8   8   LDA $C8CB,X       ; Read the same mapping a second time.
04:99EF   8   8   BMI $04:99F7
04:99F1   8   8   LSR A
04:99F2   8   8   TAX
04:99F3   8   8   LDA $C8C5,X       ; The actual mapped command indices are 0, 1, 4 and 5.
04:99F6   8   8   TAY
```

### 04:99F7

Copy 16 words to the common indication buffer.

```asm
; Source    M   X   Instruction       Interpretation
04:99F7   8   8   LDA $09FF
04:99FA   8   8   AND #$7F
04:99FC   8   8   BEQ $04:9A28      ; Zero HP bypasses all writes here.
04:99FE   8   8   REP #$20
04:9A00  16   8   LDA #$B820
04:9A03  16   8   STA $36           ; Low word of the source.
04:9A05  16   8   SEP #$20
04:9A07   8   8   LDA #$05
04:9A09   8   8   STA $38           ; Bank five completes the long pointer.
04:9A0B   8   8   REP #$20
04:9A0D  16   8   LDA #$0010
04:9A10  16   8   STA $0000
04:9A13  16   8   LDX #$00
04:9A15  16   8   LDA [$36],Y       ; M16/X8 with Y in bytes.
04:9A17  16   8   STA $04A0,X       ; Stage one word.
04:9A1A  16   8   INX
04:9A1B  16   8   INX
04:9A1C  16   8   INY
04:9A1D  16   8   INY
04:9A1E  16   8   DEC $0000
04:9A21  16   8   BNE $04:9A15
04:9A23  16   8   SEP #$20
04:9A25   8   8   INC $00A1         ; Increment the request byte after the copy.
04:9A28   8   8   RTS
```

### 00:DA22

Resolve type 3 ID and resource key.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A             ; Twice 31 gives byte index 62.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Sheet $31.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; Graphics key $3C.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X     ; Read the first publication at this key.
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X     ; Read its companion attribute byte.
00:DA42   8   8   STA $11
00:DA44   8   8   STZ $30
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20
00:DA50   8   8   RTL
```

### 08:C690

Select the script in bank $2F.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Sheet $31 gives X=$0093.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Fetch the bank byte at the next field.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; The selector displacement is relative to its base.
08:C6BF  16  16   ADC $14
08:C6C1  16  16   STA $14           ; The initial script cursor is $E73F.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP
```

### 08:C6DA

Return to the orb.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Original widths restored.
```

### 08:D8A5

Sum receiver and candidate radii.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; Receiver horizontal radius.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Receiver vertical radius.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8D7

Apply signed and mirrored X adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; Word from receiver descriptor offset zero.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
```

### 08:D925

Apply signed Y adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; Word from offset one, with the second byte masked.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
```

### 01:8DD4

Weapon dispatch and retained-object exit checks.

```asm
; Source    M   X   Instruction       Interpretation
01:8DD4   8   8   LDX $02
01:8DD6   8   8   JSR ($8E12,X)
01:8DD9   8   8   LDA $02
01:8DDB   8   8   CMP #$04
01:8DDD   8   8   BCC $01:8E0A      ; Wait until formation has left step two.
01:8DDF   8   8   LDA $0E
01:8DE1   8   8   BNE $01:8E0A      ; With the camera moved on 4, the marker is already zero when formation ends on 21.
```

### 01:8DE3

Clear the retained body and rearm its placement.

```asm
; Source    M   X   Instruction       Interpretation
01:8DE3   8   8   REP #$30
01:8DE5  16  16   LDX $38
01:8DE7  16  16   STZ $0000,X       ; Clear occupancy and mode together.
01:8DEA  16  16   STZ $0002,X
01:8DED  16  16   STZ $000E,X
01:8DF0  16  16   LDA $000C,X       ; Read the placement link after clearing the body header.
01:8DF3  16  16   TAX
01:8DF4  16  16   SEP #$20
01:8DF6   8  16   BEQ $01:8E00
01:8DF8   8  16   PEA $067E
01:8DFB   8  16   PLB
01:8DFC   8  16   STZ $0000,X       ; Rearm the marker in WRAM bank $7E.
01:8DFF   8  16   PLB
01:8E00   8  16   DEC $1F45         ; Release the retained count.
01:8E03   8  16   DEC $0A82
01:8E06   8  16   JML $00DB67
```

### 01:8E1E

Check the receiver ID on the next weapon visit.

```asm
; Source    M   X   Instruction       Interpretation
01:8E1E   8   8   LDA #$02
01:8E20   8   8   STA $02
01:8E22   8   8   REP #$10
01:8E24   8  16   LDX $38           ; Points to the orb at $0D18.
01:8E26   8  16   LDA $000A,X
01:8E29   8  16   CMP #$35
01:8E2B   8  16   SEP #$10
01:8E2D   8   8   BNE $01:8E38      ; ID $20 takes the retained branch.
01:8E2F   8   8   LDA #$0A
01:8E31   8   8   STA $01
01:8E33   8   8   JSL $08E167
01:8E37   8   8   RTS
```

### 01:8E38

Attach to the orb.

```asm
; Source    M   X   Instruction       Interpretation
01:8E38   8   8   INC $1F45         ; Increment the retained count.
01:8E3B   8   8   REP #$30
01:8E3D  16  16   LDX $38
01:8E3F  16  16   LDA $0005,X
01:8E42  16  16   STA $05
01:8E44  16  16   LDA $0008,X
01:8E47  16  16   STA $08
01:8E49  16  16   LDA #$0006
01:8E4C  16  16   STA $0001,X       ; Write word six through X before the next actor walk.
01:8E4F  16  16   LDA #$B69C
01:8E52  16  16   STA $20
01:8E54  16  16   STZ $1C
01:8E56  16  16   SEP #$30
01:8E58   8   8   STZ $3A
01:8E5A   8   8   LDA $1F72
01:8E5D   8   8   BEQ $01:8E63      ; No scene countdown in this control.
01:8E5F   8   8   LDA #$F0
01:8E61   8   8   STA $3A
01:8E63   8   8   LDA #$02
01:8E65   8   8   JSL $08C690
01:8E69   8   8   RTS
```

### 01:B12B

Each effect candidate starts a new pool scan.

```asm
; Source    M   X   Instruction       Interpretation
01:B12B   8   8   PHP
01:B12C   8   8   SEP #$30
01:B12E   8   8   JSL $00DA97       ; Word-zero vacancy test.
```

### 01:B132

Apply the caller subtype only on success.

```asm
; Source    M   X   Instruction       Interpretation
01:B132   8  16   BNE $01:B156      ; Failure skips the entire record.
01:B134   8  16   INC $0000,X
01:B137   8  16   LDA #$2B
01:B139   8  16   STA $000A,X
01:B13C   8  16   LDA $11
01:B13E   8  16   STA $0011,X
01:B141   8  16   TYA
01:B142   8  16   ORA #$80
01:B144   8  16   STA $000B,X       ; Bit seven plus $36 or $37.
01:B147   8  16   REP #$20
01:B149  16  16   STZ $000C,X       ; No placement link.
01:B14C  16  16   LDA $05
01:B14E  16  16   STA $0005,X
01:B151  16  16   LDA $08
01:B153  16  16   STA $0008,X
01:B156  16  16   PLP
```

### 01:B157

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
01:B157   8   8   RTL               ; M8/X8 for these ten requests.
```

## Sources

- `docs/parity/native-weather/README.md`
- `docs/parity/native-placements/x2.md`
- `docs/parity/native-code/x2/x2-actor-20.md`
- `docs/parity/native-code/x2/x2-pool-f653-19.md`
- `docs/parity/native-code/x2/x2-crystal-hunter.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `tools/parity/test_x2_weather_orbs.py`

## Open questions

- The two marker crossings in each case are controlled, without a continuous traversal between them. The owner is event 3 for the first two orbs or event 61 for the other two. Event 72 shares (3136,336) with type 1 ID $21 and type 3 ID $2B. Neither prevents the orb from receiving Crystal Hunter. Full actor pressure at event 8 leaves its flag clear. A later crossing can claim the row.
- The $06:A38B pair selects sheet $31 and key $3C. Resource lookup is checked with synthetic distinct values in upper WRAM. Selection zero leaves the cursor at $2F:E73F and the first live advance leaves 15. The feedback pointer is $05:B820 plus Y. The controls compare addresses, widths and transfer counts only. No displayed colors or pixels are inferred.
- A direct response control holds ordinary buster geometry fixed for IDs 0 through 35. The mapping is entered only below 35. Eight IDs produce four commands. Eighteen actual prepared firing requests at the same player position exercise seventeen contacts within visits 2 through 23. Charged Crystal Hunter selects ID $10 but never hits this orb in that window. The response-table control for $10 is separate.
- On ordinary Crystal Hunter the surviving orb still has mode two after the hit. On the next weapon dispatch $01:8E4C stores word six at orb +$01. The draw-only handler stops the 60-count indication. At event 8 moving the camera 65 pixels past the orb on visit 4 clears its draw marker. The retained weapon releases both records and rearms the placement on visit 21. Bubble Splash instead reaches zero on 62 and restores the default indication on 63.
- An isolated one-HP control with the same Crystal Hunter shot still edits the queue before changing to mode four on visit 2. On 3 it issues ten effect requests and a separate drop attempt. No failed reservation retries. An outer-range miss after that point leaves the placement consumed. The same miss while live clears the placement. Tests cover both horizontal edges of both windows.
