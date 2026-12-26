# X2 — Morph Moth saves the base script even while the burn selector is locked

Entry `$03:B650` at file offset `$01B650` in the unheadered image. The existing MorphMoth.BaseSelector symbol covers these 13 bytes. All six near calls store byte A at +$3C before testing the sign of +$35. Nonnegative values, including an active ordinary recovery, reload the record immediately. Negative values keep the pending base script without touching the displayed record. The burn release clears +$35 before it leaves recovery state six. An action entering later in that same combat update can therefore replace the just-restored script. D is the type 3 $3B cocoon and DBR is normally $06.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cocoon D | +$02 | 2 | Action and action-local byte offset. Roll uses action two. Spin entry is six, zero. | `03:ABC8`, `03:ABCA`, `03:AC19`, `03:ACF8`, `03:AE1E`, `03:AEFF` |
| Cocoon D | +$0C | 1 | Recovery table displacement. The sequence 0,2,4,6,0 is independent of the sign test in $B650. | `03:B4F8`, `03:B54B`, `03:B564`, `03:B579`, `03:B58D` |
| Cocoon D | +$0F | 1 | Loaded record flags. Bit 7 releases the animation wait. | `03:B56A`, `03:B56C` |
| Cocoon D | +$11 | 1 | Current attribute bits. Recovery masks and merges the saved pattern. | `03:B625`, `03:B519`, `03:B51F`, `03:B55E`, `03:B587` |
| Cocoon D | +$14 | 2 | Selected script record cursor. For selectors 0,1,3,5,6 the starts are $F0D7,$F0DC,$F131,$F144,$F14C in bank $2F. | `08:C6A9`, `08:C6BF`, `08:C6C1` |
| Cocoon D | +$28 | 1 | Damage receiver row. Hit chooses five. Expiry chooses zero or $16 according to the action. | `03:B629`, `03:B532`, `03:B597`, `03:B59A` |
| Cocoon D | +$33 | 1 | Saved attribute pattern. | `03:B517`, `03:B560`, `03:B583`, `03:B58B` |
| Cocoon D | +$35 | 1 | Recovery byte. Only bit 7 inhibits selection. A positive value still allows a new script. | `03:B652`, `03:B654`, `03:B62D`, `03:B640`, `03:B575` |
| Cocoon D | +$37 | 1 | Pre-render strip index tested against five. The caller advances it later. | `03:B547`, `03:B551`, `03:B553`, `03:B57C`, `03:B57E` |
| Cocoon D | +$3C | 1 | Base script selector, overwritten even on suppression. | `03:B650`, `03:B656`, `03:B534`, `03:B56F` |
| Low WRAM | $1F2F | 1 | Column $0E, $17 or $23 chooses the $FF sentinel. | `03:B62F`, `03:B632`, `03:B636`, `03:B63A` |
| Bank $2F | $F0C9 | 14 | Seven relative script words for group $4E. Selector six starts at displacement $83. | `08:C6A5`, `08:C6BD`, `08:C6BF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:AC0F` | `17 AC` | `03` | `03:AC17` | `03:ABCA` | Swing action. |
| `03:AC11` | `F6 AC` | `03` | `03:ACF6` | `03:ABCA` | Roll action. |
| `03:AC13` | `1C AE` | `03` | `03:AE1C` | `03:ABCA` | Thread catch. |
| `03:AC15` | `FD AE` | `03` | `03:AEFD` | `03:ABCA` | Spin action. |
| `03:AC1C` | `26 AC` | `03` | `03:AC26` | `03:AC19` | Swing start. |
| `03:ACFB` | `03 AD` | `03` | `03:AD03` | `03:ACF8` | Roll start. |
| `03:ACFD` | `32 AD` | `03` | `03:AD32` | `03:ACF8` | Roll alignment. |
| `03:AE21` | `29 AE` | `03` | `03:AE29` | `03:AE1E` | Catch entry. |
| `03:AF02` | `06 AF` | `03` | `03:AF06` | `03:AEFF` | Spin start. |
| `03:AF04` | `3A AF` | `03` | `03:AF3A` | `03:AEFF` | Spin update. |
| `03:B4FD` | `05 B5` | `03` | `03:B505` | `03:B4FA` | Ordinary countdown or burn start. |
| `03:B4FF` | `4E B5` | `03` | `03:B54E` | `03:B4FA` | First strip boundary. |
| `03:B501` | `67 B5` | `03` | `03:B567` | `03:B4FA` | Wait for terminal flags. |
| `03:B503` | `7C B5` | `03` | `03:B57C` | `03:B4FA` | Final strip boundary. |
| `2F:A0EA` | `C9 F0 2F` | encoded | `2F:F0C9` | `08:C6A5` | Sheet $4E script directory, low word here and bank at $08:C6AD. |
| `03:B659` | `90 C6 08` | encoded | `08:C690` | `03:B658` | Install through the ordinary sheet reader. Its PLP restores the flags from the selector load. |
| `03:ABC6` | `F8 B4` | `03` | `03:B4F8` | `03:ABC5` | Recovery can restore a previously saved script now. |
| `03:ABCE` | `9A D7 08` | encoded | `08:D79A` | `03:ABCD` | Weapon response comes after both opportunities. |
| `03:ABD6` | `23 B6` | `03` | `03:B623` | `03:ABD5` | A nonzero nonnegative result selects ordinary or weakness handling. |
| `03:AC47` | `50 B6` | `03` | `03:B650` | `03:AC46` | Save or select script zero. |
| `03:AD2B` | `50 B6` | `03` | `03:B650` | `03:AD2A` | Save or select script zero. |
| `03:AD74` | `50 B6` | `03` | `03:B650` | `03:AD73` | Save or select script three. |
| `03:AE2A` | `63 B4` | `03` | `03:B463` | `03:AE29` | Release existing links before requesting a replacement. |
| `03:AE2F` | `50 B6` | `03` | `03:B650` | `03:AE2E` | Save or select script zero with X16. |
| `03:AE34` | `7D DA 00` | encoded | `00:DA7D` | `03:AE33` | Request a thread slot after the base request. |
| `03:AF0B` | `1E 85 00` | encoded | `00:851E` | `03:AF0A` | Submit request $70 first. |
| `03:AF11` | `50 B6` | `03` | `03:B650` | `03:AF10` | Save or select script six before calculating spin direction. |
| `03:B011` | `50 B6` | `03` | `03:B650` | `03:B010` | Return the base selector to zero. |
| `03:B646` | `1E 85 00` | encoded | `00:851E` | `03:B645` | Submit command $21. |
| `03:B64C` | `90 C6 08` | encoded | `08:C690` | `03:B64B` | Select hit script five directly. Preserve +$3C. |
| `03:B537` | `90 C6 08` | encoded | `08:C690` | `03:B536` | Use the latest +$3C, even if the action will immediately replace it. |
| `03:B53E` | `1E 85 00` | encoded | `00:851E` | `03:B53D` | Submit request $5F. |
| `03:B544` | `90 C6 08` | encoded | `08:C690` | `03:B543` | Select script one directly. |
| `03:B54F` | `9D B5` | `03` | `03:B59D` | `03:B54E` | Run the particle request before examining the strip. |
| `03:B568` | `9D B5` | `03` | `03:B59D` | `03:B567` | Continue the particle requests. |
| `03:B572` | `90 C6 08` | encoded | `08:C690` | `03:B571` | Install that script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B650

Entry M8. Index width is normally eight bits, but the thread-catch path uses X16. No instruction here has a width-dependent index operand.

```asm
; Source    M   X   Instruction       Interpretation
03:B650   8   8   STA $3C           ; Cache the latest request unconditionally.
03:B652   8   8   LDA $35           ; Examine the current recovery byte, independent of the recovery state at +$0C.
03:B654   8   8   BMI $03:B65C      ; A set sign bit returns A low equal to the recovery byte with N set and Z clear. X and Y survive.
03:B656   8   8   LDA $3C           ; Otherwise load the requested selector again, replacing N and Z.
03:B658   8   8   JSL $08C690       ; Install through the ordinary sheet reader. Its PLP restores the flags from the selector load.
03:B65C   8   8   RTS               ; Both paths preserve C, V, D, DBR and widths. On sheet $4E after selection, A low is $80, X=$EA and Y=2.
```

### 03:ABC5

Ordering within active combat after the preceding HP and scale tests.

```asm
; Source    M   X   Instruction       Interpretation
03:ABC5   8   8   JSR $B4F8         ; Recovery can restore a previously saved script now.
03:ABC8   8   8   LDX $02           ; Read the active action offset after recovery.
03:ABCA   8   8   JSR ($AC0F,X)     ; An action may immediately request a new base.
03:ABCD   8   8   JSL $08D79A       ; Weapon response comes after both opportunities.
03:ABD1   8   8   BEQ $03:ABD8
03:ABD3   8   8   BMI $03:ABEE      ; A negative result bypasses the local recovery setter.
03:ABD5   8   8   JSR $B623         ; A nonzero nonnegative result selects ordinary or weakness handling.
```

### 03:AC17

Action subtable.

```asm
; Source    M   X   Instruction       Interpretation
03:AC17   8   8   LDX $03
03:AC19   8   8   JMP ($AC1C,X)     ; Dispatch by the even byte at +$03.
```

### 03:ACF6

Action subtable.

```asm
; Source    M   X   Instruction       Interpretation
03:ACF6   8   8   LDX $03
03:ACF8   8   8   JMP ($ACFB,X)     ; Dispatch by the even byte at +$03.
```

### 03:AE1C

Action subtable.

```asm
; Source    M   X   Instruction       Interpretation
03:AE1C   8   8   LDX $03
03:AE1E   8   8   JMP ($AE21,X)     ; Dispatch by the even byte at +$03.
```

### 03:AEFD

Action subtable.

```asm
; Source    M   X   Instruction       Interpretation
03:AEFD   8   8   LDX $03
03:AEFF   8   8   JMP ($AF02,X)     ; Dispatch by the even byte at +$03.
```

### 03:AC44

First request on entry to swing.

```asm
; Source    M   X   Instruction       Interpretation
03:AC44   8   8   LDA #$00
03:AC46   8   8   JSR $B650         ; Save or select script zero.
03:AC49   8   8   LDA #$02
03:AC4B   8   8   STA $03           ; Advance even if selection was suppressed.
03:AC4D   8   8   RTS
```

### 03:AD24

Reset when entering roll alignment.

```asm
; Source    M   X   Instruction       Interpretation
03:AD24   8   8   STZ $37           ; Restart the strip group.
03:AD26   8   8   STZ $36
03:AD28   8   8   LDA #$00
03:AD2A   8   8   JSR $B650         ; Save or select script zero.
03:AD2D   8   8   LDA #$02
03:AD2F   8   8   STA $03
03:AD31   8   8   RTS
```

### 03:AD6B

Roll after alignment, with the preceding random result in A.

```asm
; Source    M   X   Instruction       Interpretation
03:AD6B   8   8   AND #$07          ; Use the low three bits plus two for a timer from two through nine.
03:AD6D   8   8   INC A
03:AD6E   8   8   INC A
03:AD6F   8   8   STA $34
03:AD71   8   8   LDA #$03
03:AD73   8   8   JSR $B650         ; Save or select script three.
03:AD76   8   8   LDA #$04
03:AD78   8   8   STA $03           ; Advance to the moving step.
03:AD7A   8   8   RTS
```

### 03:AE29

Thread catch. The clear loop returns with word indices.

```asm
; Source    M   X   Instruction       Interpretation
03:AE29   8   8   JSR $B463         ; Release existing links before requesting a replacement.
```

### 03:B480

End of the $03:B463 word loop.

```asm
; Source    M   X   Instruction       Interpretation
03:B480  16  16   SEP #$20          ; Narrow A only. The return preserves X16.
03:B482   8  16   RTS
```

### 03:AE2C

The selector and its long callee preserve this caller’s word-index status.

```asm
; Source    M   X   Instruction       Interpretation
03:AE2C   8  16   LDA #$00
03:AE2E   8  16   JSR $B650         ; Save or select script zero with X16.
03:AE31   8  16   REP #$10
03:AE33   8  16   JSL $00DA7D       ; Request a thread slot after the base request.
```

### 03:AF06

Spin entry.

```asm
; Source    M   X   Instruction       Interpretation
03:AF06   8   8   SEP #$20
03:AF08   8   8   LDA #$70
03:AF0A   8   8   JSL $00851E       ; Submit request $70 first.
03:AF0E   8   8   LDA #$06
03:AF10   8   8   JSR $B650         ; Save or select script six before calculating spin direction.
03:AF13   8   8   LDA #$01
03:AF15   8   8   STA $2C
```

### 03:B00A

Completion of the spin count.

```asm
; Source    M   X   Instruction       Interpretation
03:B00A   8   8   DEC $36           ; Only the final count changes the base.
03:B00C   8   8   BNE $03:B01D
03:B00E   8   8   LDA #$00
03:B010   8   8   JSR $B650         ; Return the base selector to zero.
03:B013   8   8   LDA #$16
03:B015   8   8   STA $28           ; Restore damage row $16 and reset both action bytes.
03:B017   8   8   STZ $02
03:B019   8   8   STZ $03
03:B01B   8   8   BRA $03:B029
```

### 03:B623

New hit, reached after the action update.

```asm
; Source    M   X   Instruction       Interpretation
03:B623   8   8   LDA #$0E
03:B625   8   8   TRB $11           ; Clear attribute bits 1 through 3.
03:B627   8   8   LDA #$05
03:B629   8   8   STA $28           ; Choose damage row five.
03:B62B   8   8   LDA #$3C
03:B62D   8   8   STA $35           ; Start with positive recovery 60.
03:B62F   8   8   LDA $1F2F         ; Compare the weapon column against three exact values.
03:B632   8   8   CMP #$0E
03:B634   8   8   BEQ $03:B63E
03:B636   8   8   CMP #$17
03:B638   8   8   BEQ $03:B63E
03:B63A   8   8   CMP #$23
03:B63C   8   8   BNE $03:B643      ; All other values use the ordinary hit branch.
03:B63E   8   8   LDA #$FF
03:B640   8   8   STA $35           ; Write $FF instead of 60. No base or animation change yet.
03:B642   8   8   RTS
```

### 03:B643

Ordinary hit.

```asm
; Source    M   X   Instruction       Interpretation
03:B643   8   8   LDA #$21
03:B645   8   8   JSL $00851E       ; Submit command $21.
03:B649   8   8   LDA #$05
03:B64B   8   8   JSL $08C690       ; Select hit script five directly. Preserve +$3C.
03:B64F   8   8   RTS
```

### 03:B4F8

Recovery dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:B4F8   8   8   LDX $0C
03:B4FA   8   8   JMP ($B4FD,X)     ; Offset zero tests +$35. The other three use strip and animation conditions.
```

### 03:B505

Initial sign test.

```asm
; Source    M   X   Instruction       Interpretation
03:B505   8   8   LDA $35
03:B507   8   8   BMI $03:B53B      ; Negative starts the burn sequence.
03:B509   8   8   BNE $03:B510      ; A positive timer decrements.
03:B50B   8   8   LDA $33
03:B50D   8   8   TSB $11           ; Zero only merges the saved attributes.
03:B50F   8   8   RTS
```

### 03:B510

Positive recovery branch.

```asm
; Source    M   X   Instruction       Interpretation
03:B510   8   8   DEC A
03:B511   8   8   STA $35           ; Store the decremented byte.
03:B513   8   8   AND #$02
03:B515   8   8   BNE $03:B51D      ; The new bit one selects the flash branch.
03:B517   8   8   LDA $33
03:B519   8   8   TSB $11           ; Otherwise restore saved attribute bits.
03:B51B   8   8   BRA $03:B521
```

### 03:B51D

Countdown exit test.

```asm
; Source    M   X   Instruction       Interpretation
03:B51D   8   8   LDA #$0E
03:B51F   8   8   TRB $11           ; Mask the flash bits on this path.
03:B521   8   8   LDA $35
03:B523   8   8   BEQ $03:B526      ; Expiry restores the damage row before the script.
03:B525   8   8   RTS
```

### 03:B526

Damage receiver after ordinary recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:B526   8   8   LDA $02
03:B528   8   8   CMP #$02
03:B52A   8   8   BEQ $03:B530      ; Roll gets row zero. Other actions get $16.
03:B52C   8   8   LDA #$16
03:B52E   8   8   BRA $03:B532
```

### 03:B530

Unconditional base restore on ordinary expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:B530   8   8   LDA #$00
03:B532   8   8   STA $28           ; Install the resolved receiver row.
03:B534   8   8   LDA $3C
03:B536   8   8   JSL $08C690       ; Use the latest +$3C, even if the action will immediately replace it.
03:B53A   8   8   RTS
```

### 03:B53B

Start of a burn while +$35 is negative.

```asm
; Source    M   X   Instruction       Interpretation
03:B53B   8   8   LDA #$5F
03:B53D   8   8   JSL $00851E       ; Submit request $5F.
03:B541   8   8   LDA #$01
03:B543   8   8   JSL $08C690       ; Select script one directly.
03:B547   8   8   STZ $37           ; Start the six-strip cycle at zero.
03:B549   8   8   LDA #$02
03:B54B   8   8   STA $0C           ; Select recovery offset two.
03:B54D   8   8   RTS
```

### 03:B54E

First strip gate.

```asm
; Source    M   X   Instruction       Interpretation
03:B54E   8   8   JSR $B59D         ; Run the particle request before examining the strip.
03:B551   8   8   LDA $37
03:B553   8   8   CMP #$05
03:B555   8   8   BEQ $03:B558      ; Only five changes the attribute mode.
03:B557   8   8   RTS
```

### 03:B558

Enter the animation wait.

```asm
; Source    M   X   Instruction       Interpretation
03:B558   8   8   LDA $11
03:B55A   8   8   AND #$F1
03:B55C   8   8   ORA #$0C          ; Replace bits 1..3 with $0C.
03:B55E   8   8   STA $11
03:B560   8   8   STA $33           ; Mirror the changed attributes.
03:B562   8   8   LDA #$04
03:B564   8   8   STA $0C           ; Offset four will wait for the terminal flag.
03:B566   8   8   RTS
```

### 03:B567

Animation wait.

```asm
; Source    M   X   Instruction       Interpretation
03:B567   8   8   JSR $B59D         ; Continue the particle requests.
03:B56A   8   8   LDA $0F
03:B56C   8   8   BMI $03:B56F      ; Bit 7 of the live record flags, independent of the remaining duration, admits restoration.
03:B56E   8   8   RTS
```

### 03:B56F

Restoration before the last recovery gate.

```asm
; Source    M   X   Instruction       Interpretation
03:B56F   8   8   LDA $3C           ; Read the latest saved base.
03:B571   8   8   JSL $08C690       ; Install that script.
03:B575   8   8   STZ $35           ; A later $B650 can now select immediately.
03:B577   8   8   LDA #$06
03:B579   8   8   STA $0C           ; Recovery still has a separate wait at offset six.
03:B57B   8   8   RTS
```

### 03:B57C

Final wait.

```asm
; Source    M   X   Instruction       Interpretation
03:B57C   8   8   LDA $37
03:B57E   8   8   CMP #$05
03:B580   8   8   BEQ $03:B583      ; The cleanup runs only when the strip byte again equals five.
03:B582   8   8   RTS
```

### 03:B583

Final release.

```asm
; Source    M   X   Instruction       Interpretation
03:B583   8   8   LDA $33
03:B585   8   8   AND #$F1
03:B587   8   8   STA $11           ; Clear the flash bits in the visible attributes.
03:B589   8   8   ORA #$08
03:B58B   8   8   STA $33           ; Keep bit 3 in the saved attributes.
03:B58D   8   8   STZ $0C           ; Return to the initial recovery offset.
03:B58F   8   8   LDA $02
03:B591   8   8   CMP #$02
03:B593   8   8   BEQ $03:B59A      ; Roll gets zero. The other actions get row $16.
03:B595   8   8   LDA #$16
03:B597   8   8   STA $28
03:B599   8   8   RTS
```

### 03:B59A

Roll release.

```asm
; Source    M   X   Instruction       Interpretation
03:B59A   8   8   STZ $28           ; Clear the receiver row without reselecting the script.
03:B59C   8   8   RTS
```

### 08:C6A5

Sheet selection in x2-service-08c690.

```asm
; Source    M   X   Instruction       Interpretation
08:C6A5  16  16   LDA $2FA000,X     ; For sheet $4E, X=$00EA and the long directory entry at $2F:A0EA supplies base $F0C9.
08:C6A9  16  16   STA $14
```

### 08:C6BD

Resolve a relative word on the selected sheet.

```asm
; Source    M   X   Instruction       Interpretation
08:C6BD  16  16   LDA ($14),Y       ; Twice the low selector byte is the displacement.
08:C6BF  16  16   ADC $14           ; Add the directory base to the word.
08:C6C1  16  16   STA $14           ; Replace the script cursor.
```

## Sources

- `MegaEDXCore/Research/mmx2-morph-moth.json`
- `docs/parity/native-code/x2/x2-pool-fa37-22.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/native_notes/x2-shared-03b364.json`
- `docs/bosses/review/morph-moth/Timing.md`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- Regression on sheet $4E with a fresh weakness recovery, +$3C=0 and ordinary six-visit strip cadence. The first visit selects one and resets the strip. Visit 6 switches to recovery offset four. The twentieth advance on visit 120 reaches the final flags. On visit 121 the recovery reinstalls script zero. If action six, step zero then begins in that visit, $03:AF10 selects script six immediately. Without another strip reset, offset six releases on visit 126. The test supplies that action explicitly, suppresses particles with $09CC=1 and models the strip increment. It does not establish natural alignment of the action and recovery.
- MorphMothControl.BaseScript always saves the base but calls Select only when burn is zero. RecoverCocoon sets burn to four after restoring the base and zeroing Recovery. A subsequent StartSpin in that window saves six without selecting it in this host path. The ROM checks the signed recovery byte, which has already become zero. Capture the point at which the next action actually starts, including calls that reset the strip.
- The hit path recognizes columns $0E, $17 and $23 as sentinel writes. Normal hits instead select script five and set recovery to 60. During a positive countdown, an incoming base change can supersede that hit script before expiry. No estimate of how often either ordering occurs in a complete fight is implied.
