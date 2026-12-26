# X3 — Ganseki Carrier recoil, release and patrol script selectors

$3C:B0F6 (headerless file offset $1E30F6). Three byte-entry RTS routines share D on the carrier and DBR=$06. Recoil reads placement +$0B even after cargo allocation failed. Release at $3C:B136 (file $1E3136) starts a 24- or 18-advance script. Patrol restore at $3C:B149 (file $1E3149) reuses the recoil tail for placement zero. The first patrol shot resumes after 16 visits to action $0C. Subsequent shots spend one extra visit there. These are state handler counts, excluding the launch pass and any skipped actor visits.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Carrier at D | +$02 | 1 | Action byte. Zero loaded, two empty, six release, eight hover, $0C recoil, $0E dive. | `3C:ABF6`, `3C:AC82`, `3C:AD5C`, `3C:AD65`, `3C:AD94`, `3C:AE04`, `3C:AE63` |
| Carrier at D | +$03 | 1 | Interrupted action during recoil or separate selector during dive. | `3C:AD61`, `3C:AD90`, `3C:AE61`, `3C:AE6E`, `3C:AEE2`, `3C:AEF1` |
| Carrier at D | +$0B | 1 | Deployment variant. A failed mine or rock admission leaves this byte alone. | `3C:AB73`, `3C:B0F6`, `3C:B136`, `3C:B149` |
| Carrier at D | +$0F | 1 | Script flags, negative upon reaching the end record. | `04:B9A4`, `3C:AE59`, `3C:ADE5`, `3C:AEE5` |
| Carrier at D | +$13 | 1 | Remaining visits to current record. Four per recoil step or six per release step. | `04:B99E`, `04:B94E` |
| Carrier at D | +$14 | 2 | Script directory then live record pointer in bank $3F. | `04:B980`, `04:B994`, `04:B998`, `04:B958` |
| Carrier at D | +$16 | 1 | Animation set $91 after carrier initialization. | `04:B96E` |
| Carrier at D | +$17 | 1 | Record pose OR $80. | `04:B9A9`, `04:B9AD` |
| Carrier at D | +$34 | 1 | Empty patrol timeout or hover countdown. | `3C:AD81`, `3C:AE00` |
| Carrier at D | +$37 | 1 | Patrol recoil latch initialized to $80, cleared on resume and set to one after reloading the patrol script. Stationary action four uses different logic. | `3C:AB71`, `3C:AE5D`, `3C:AE65`, `3C:AE6B` |
| Carrier at D | +$39 | 2 | Raw cargo slot pointer. The signal target is that slot plus $3B. | `3C:AD45`, `3C:AD49`, `3C:AEC2`, `3C:AEC6` |
| Carrier at D | +$3C | 2 | Raw attachment pointer. The signal target is that slot plus $35. | `3C:AD4E`, `3C:AD52`, `3C:AEC9`, `3C:AECD` |
| Low WRAM | $000C | 4 | Word scratch for masked set followed by unmasked B:A. | `04:B96B`, `04:B973`, `04:B98C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:81B3` | `12 A3 3F` | encoded | `3F:A312` | `04:B97C` | Set $91 directory. Its first eight words are relative offsets. |
| `3C:AB94` | `9E AB` | `3C` | `3C:AB9E` | `3C:AB77` | Mine. |
| `3C:AB96` | `B9 AB` | `3C` | `3C:ABB9` | `3C:AB77` | Rock. |
| `3C:AB98` | `D2 AB` | `3C` | `3C:ABD2` | `3C:AB77` | Stationary. |
| `3C:AB9A` | `E8 AB` | `3C` | `3C:ABE8` | `3C:AB77` | Empty. |
| `3C:AB9C` | `F9 AB` | `3C` | `3C:ABF9` | `3C:AB77` | Dive. |
| `3C:ACAF` | `1A AD` | `3C` | `3C:AD1A` | `3C:AC84` | Loaded. |
| `3C:ACB1` | `6E AD` | `3C` | `3C:AD6E` | `3C:AC84` | Empty. |
| `3C:ACB3` | `9D AD` | `3C` | `3C:AD9D` | `3C:AC84` | Stationary. |
| `3C:ACB5` | `E5 AD` | `3C` | `3C:ADE5` | `3C:AC84` | Release. |
| `3C:ACB7` | `0B AE` | `3C` | `3C:AE0B` | `3C:AC84` | Hover. |
| `3C:ACB9` | `1D AE` | `3C` | `3C:AE1D` | `3C:AC84` | Fall. |
| `3C:ACBB` | `55 AE` | `3C` | `3C:AE55` | `3C:AC84` | Recoil. |
| `3C:ACBD` | `6E AE` | `3C` | `3C:AE6E` | `3C:AC84` | Dive. |
| `3C:AE76` | `C0 AE` | `3C` | `3C:AEC0` | `3C:AE70` | Dive release. |
| `3C:AE78` | `E5 AE` | `3C` | `3C:AEE5` | `3C:AE70` | Dive retraction. |
| `3C:B109` | `67 B9 04` | encoded | `04:B967` | `3C:B108` | Load a script immediately. |
| `3C:B145` | `67 B9 04` | encoded | `04:B967` | `3C:B144` | Load a script immediately. |
| `3C:B15C` | `67 B9 04` | encoded | `04:B967` | `3C:B15B` | Load a script immediately. |
| `3C:ABF1` | `67 B9 04` | encoded | `04:B967` | `3C:ABF0` | Load a script immediately. |
| `3C:ADEC` | `67 B9 04` | encoded | `04:B967` | `3C:ADEB` | Load a script immediately. |
| `3C:AEEC` | `67 B9 04` | encoded | `04:B967` | `3C:AEEB` | Load a script immediately. |
| `3C:AE56` | `4A B9 04` | encoded | `04:B94A` | `3C:AE55` | Advance an existing script. |
| `3C:AE07` | `4A B9 04` | encoded | `04:B94A` | `3C:AE06` | Advance an existing script. |
| `3C:AEF4` | `4A B9 04` | encoded | `04:B94A` | `3C:AEF3` | Advance an existing script. |
| `3C:AD6B` | `F6 B0` | `3C` | `3C:B0F6` | `3C:AD6A` | Choose recoil after the attempt. |
| `3C:AD9A` | `F6 B0` | `3C` | `3C:B0F6` | `3C:AD99` | Choose recoil after the attempt. |
| `3C:AD58` | `36 B1` | `3C` | `3C:B136` | `3C:AD57` | Choose release after the signals. |
| `3C:AED3` | `36 B1` | `3C` | `3C:B136` | `3C:AED2` | Choose release after the signals. |
| `3C:AD68` | `A6 AF` | `3C` | `3C:AFA6` | `3C:AD67` | Request projectile $18. |
| `3C:AD97` | `A6 AF` | `3C` | `3C:AFA6` | `3C:AD96` | Request projectile $18. |
| `3C:AE69` | `49 B1` | `3C` | `3C:B149` | `3C:AE68` | Restore patrol. |
| `3C:AFA9` | `DE D8 02` | encoded | `02:D8DE` | `3C:AFA8` | Try a free projectile slot. |
| `3C:ABA1` | `75 AF` | `3C` | `3C:AF75` | `3C:ABA0` | Try a mine. |
| `3C:ABBA` | `1B AF` | `3C` | `3C:AF1B` | `3C:ABB9` | Try a rock. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:B0F6

Recoil for a moving shot.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0F6   8   8   LDA $0B           ; Read the original variant. There is no cargo-link check.
3C:B0F8   8   8   BEQ $3C:B102
3C:B0FA   8   8   CMP #$01          ; Only one selects the rock recoil.
3C:B0FC   8   8   BEQ $3C:B106
3C:B0FE   8   8   LDA #$07          ; Every variant above one selects seven.
3C:B100   8   8   BRA $3C:B108
```

### 3C:B102

Mine recoil.

```asm
; Source    M   X   Instruction       Interpretation
3C:B102   8   8   LDA #$05          ; Select five.
3C:B104   8   8   BRA $3C:B108
```

### 3C:B106

Rock recoil.

```asm
; Source    M   X   Instruction       Interpretation
3C:B106   8   8   LDA #$06          ; Select six.
```

### 3C:B108

Shared selector tail.

```asm
; Source    M   X   Instruction       Interpretation
3C:B108   8   8   JSL $04B967       ; Also reached from $B157 with zero, bypassing both recoil constants.
3C:B10C   8   8   RTS               ; The script loader restores P. For recoil, N=Z=0 and C=1 for nonzero variants. Variant zero retains incoming C.
```

### 3C:B136

Release selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:B136   8   8   LDA $0B
3C:B138   8   8   BEQ $3C:B142      ; Zero uses the same starting script as four.
3C:B13A   8   8   CMP #$04          ; Compare to the diving variant.
3C:B13C   8   8   BEQ $3C:B142
3C:B13E   8   8   LDA #$03          ; For the rock, start six visits closer to the terminal record.
3C:B140   8   8   BRA $3C:B144
```

### 3C:B142

Mine or dive release and common tail.

```asm
; Source    M   X   Instruction       Interpretation
3C:B142   8   8   LDA #$02          ; Selector two.
3C:B144   8   8   JSL $04B967       ; Load the first record without advancing.
3C:B148   8   8   RTS               ; N=Z=0. C is unchanged for zero, set for variants at least four and clear for one through three.
```

### 3C:B149

Return to patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:B149   8   8   LDA $0B           ; Use the same raw variant as recoil.
3C:B14B   8   8   BEQ $3C:B155
3C:B14D   8   8   CMP #$01
3C:B14F   8   8   BEQ $3C:B159
3C:B151   8   8   LDA #$04          ; Select the empty pose for variants above one.
3C:B153   8   8   BRA $3C:B15B
```

### 3C:B155

Mine patrol.

```asm
; Source    M   X   Instruction       Interpretation
3C:B155   8   8   LDA #$00
3C:B157   8   8   BRA $3C:B108      ; Continue at $B108. The preserved Z is one although the returned A byte is $80.
```

### 3C:B159

Rock and empty patrol tail.

```asm
; Source    M   X   Instruction       Interpretation
3C:B159   8   8   LDA #$01          ; Select one.
3C:B15B   8   8   JSL $04B967
3C:B15F   8   8   RTS               ; N=Z=0 and C=1 for these nonzero inputs. V survives all three selectors.
```

### 3C:AB6F

Initial latch and deployment dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB6F   8   8   LDA #$80
3C:AB71   8   8   STA $37           ; The first shot sees a nonzero latch.
3C:AB73   8   8   LDA $0B
3C:AB75   8   8   ASL A
3C:AB76   8   8   TAX
3C:AB77   8   8   JSR ($AB94,X)     ; Five reviewed deployment indices, without a local range check.
```

### 3C:AB9E

Mine admission.

```asm
; Source    M   X   Instruction       Interpretation
3C:AB9E   8   8   LDY #$82
3C:ABA0   8   8   JSR $AF75
3C:ABA3   8   8   BNE $3C:ABE8      ; A failed request reaches the empty patrol with variant zero still present.
```

### 3C:ABB9

Rock admission.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABB9   8   8   JSR $AF1B
3C:ABBC   8   8   BNE $3C:ABE8      ; A failed request also reaches the empty patrol, retaining variant one.
```

### 3C:ABE8

Empty patrol or failed cargo allocation.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABE8   8   8   JSR $B082
3C:ABEB   8   8   JSR $B027
3C:ABEE   8   8   LDA #$04          ; Always start from pose four.
3C:ABF0   8   8   JSL $04B967
3C:ABF4   8   8   LDA #$02
3C:ABF6   8   8   STA $02           ; Action two. This does not change +$0B or +$37.
3C:ABF8   8   8   RTS
```

### 3C:AC82

Action table after the submission gate.

```asm
; Source    M   X   Instruction       Interpretation
3C:AC82   8   8   LDX $02
3C:AC84   8   8   JSR ($ACAF,X)     ; Use the byte displacement in +$02.
```

### 3C:AD21

Loaded patrol decision order.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD21   8   8   JSR $B1A3
3C:AD24   8   8   BNE $3C:AD4C      ; When cargo retires enter $AD4C, skipping the write to cargo.
3C:AD26   8   8   JSR $B069
3C:AD29   8   8   BNE $3C:AD3F
3C:AD2B   8   8   JSR $B0C1
3C:AD2E   8   8   BNE $3C:AD3F
3C:AD30   8   8   LDA $0B
3C:AD32   8   8   BEQ $3C:AD39      ; Skip the rock-specific range check for the mine.
3C:AD34   8   8   JSR $B0DB
3C:AD37   8   8   BNE $3C:AD43      ; A rock in range takes priority over shooting.
3C:AD39   8   8   JSR $B10D
3C:AD3C   8   8   BNE $3C:AD5F      ; A nonzero aim test enters the loaded launch.
3C:AD3E   8   8   RTS
```

### 3C:AD43

Rock drop and common patrol release.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD43   8   8   REP #$10
3C:AD45   8  16   LDX $39
3C:AD47   8  16   LDA #$01
3C:AD49   8  16   STA $003B,X       ; Signal the payload.
3C:AD4C   8  16   REP #$10
3C:AD4E   8  16   LDX $3C
3C:AD50   8  16   LDA #$01
3C:AD52   8  16   STA $0035,X       ; Signal the attachment through a different slot pointer.
3C:AD55   8  16   SEP #$10
3C:AD57   8   8   JSR $B136         ; Select two for a mine or three for a rock.
3C:AD5A   8   8   LDA #$06
3C:AD5C   8   8   STA $02           ; Enter action six without consuming a timer tick.
3C:AD5E   8   8   RTS
```

### 3C:AD5F

Loaded launch.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD5F   8   8   LDA $02
3C:AD61   8   8   STA $03           ; Retain the action in +$03.
3C:AD63   8   8   LDA #$0C
3C:AD65   8   8   STA $02           ; Action $0C.
3C:AD67   8   8   JSR $AFA6         ; Attempt a projectile.
3C:AD6A   8   8   JSR $B0F6         ; Recoil is unconditional, including on allocation failure.
3C:AD6D   8   8   RTS
```

### 3C:AD8E

Empty launch.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD8E   8   8   LDA $02
3C:AD90   8   8   STA $03           ; Retain the action in +$03.
3C:AD92   8   8   LDA #$0C
3C:AD94   8   8   STA $02           ; Action $0C.
3C:AD96   8   8   JSR $AFA6         ; Attempt a projectile.
3C:AD99   8   8   JSR $B0F6         ; Recoil is unconditional, including on allocation failure.
3C:AD9C   8   8   RTS
```

### 3C:AD6E

Empty patrol decision order.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD6E   8   8   JSL $02D78E
3C:AD72   8   8   JSR $B069
3C:AD75   8   8   BNE $3C:AD8A
3C:AD77   8   8   JSR $B0C1
3C:AD7A   8   8   BNE $3C:AD8A
3C:AD7C   8   8   JSR $B10D
3C:AD7F   8   8   BNE $3C:AD8E      ; A successful aim test bypasses the countdown.
3C:AD81   8   8   DEC $34           ; Only a non-firing visit can reach the timer here.
3C:AD83   8   8   BNE $3C:AD89
3C:AD85   8   8   LDA #$06
3C:AD87   8   8   STA $02
3C:AD89   8   8   RTS
```

### 3C:AFA6

Projectile admission.

```asm
; Source    M   X   Instruction       Interpretation
3C:AFA6   8   8   REP #$10
3C:AFA8   8  16   JSL $02D8DE
3C:AFAC   8  16   BNE $3C:AFE3      ; A full pool skips the successful launch and its command.
```

### 3C:AFE3

Projectile return.

```asm
; Source    M   X   Instruction       Interpretation
3C:AFE3   8  16   SEP #$10          ; Restore byte indexes on either path.
3C:AFE5   8   8   RTS
```

### 3C:AE55

Action $0C, after the launching visit.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE55   8   8   JSL $04B94A       ; Advance first. Each four-tick selector reaches a negative flag on visit 16.
3C:AE59   8   8   LDA $0F
3C:AE5B   8   8   BPL $3C:AE6D      ; Leave action unchanged until then.
3C:AE5D   8   8   LDA $37
3C:AE5F   8   8   BEQ $3C:AE68      ; The first shot has $80, so it bypasses reloading the patrol script.
3C:AE61   8   8   LDA $03
3C:AE63   8   8   STA $02           ; Restore action zero or two.
3C:AE65   8   8   STZ $37           ; Later shots encounter zero on visit 16.
3C:AE67   8   8   RTS
```

### 3C:AE68

One more visit for later shots.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE68   8   8   JSR $B149         ; The new script already has bit seven set and a timer of $FF.
3C:AE6B   8   8   INC $37           ; Next visit drops the timer to $FE and consumes this latch.
3C:AE6D   8   8   RTS
```

### 3C:ADE5

Release to hover.

```asm
; Source    M   X   Instruction       Interpretation
3C:ADE5   8   8   LDA $0F           ; Test before advancing. Selectors two and three finish on visits 25 and 19 respectively.
3C:ADE7   8   8   BPL $3C:AE06
3C:ADE9   8   8   LDA #$04
3C:ADEB   8   8   JSL $04B967       ; Select the empty script.
3C:ADEF   8   8   LDA #$40
3C:ADF1   8   8   STA $1E
3C:ADF3   8   8   REP #$20
3C:ADF5  16   8   LDA #$0001
3C:ADF8  16   8   STA $3E           ; Set the former exhaust link to one.
3C:ADFA  16   8   STZ $1A
3C:ADFC  16   8   SEP #$20
3C:ADFE   8   8   LDA #$30
3C:AE00   8   8   STA $34           ; 48 visits of hover follow.
3C:AE02   8   8   LDA #$08
3C:AE04   8   8   STA $02
3C:AE06   8   8   JSL $04B94A       ; Also advance on the transition visit.
3C:AE0A   8   8   RTS
```

### 3C:AE6E

Dive subtable.

```asm
; Source    M   X   Instruction       Interpretation
3C:AE6E   8   8   LDX $03
3C:AE70   8   8   JSR ($AE74,X)     ; Action $0E uses +$03 as a byte displacement.
3C:AE73   8   8   RTS
```

### 3C:AEC0

Dive release.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEC0   8   8   REP #$10
3C:AEC2   8  16   LDX $39
3C:AEC4   8  16   LDA #$01
3C:AEC6   8  16   STA $003B,X       ; Release the mine.
3C:AEC9   8  16   LDX $3C
3C:AECB   8  16   LDA #$01
3C:AECD   8  16   STA $0035,X       ; Retract its attachment.
3C:AED0   8  16   SEP #$10
3C:AED2   8   8   JSR $B136         ; Variant four selects two.
3C:AED5   8   8   REP #$20
3C:AED7  16   8   LDA $1C
3C:AED9  16   8   EOR #$FFFF        ; Complement the speed with no increment.
3C:AEDC  16   8   STA $1C
3C:AEDE  16   8   SEP #$20
3C:AEE0   8   8   LDA #$04
3C:AEE2   8   8   STA $03           ; Select the retraction handler.
3C:AEE4   8   8   RTS
```

### 3C:AEE5

Dive retraction.

```asm
; Source    M   X   Instruction       Interpretation
3C:AEE5   8   8   LDA $0F           ; The same test before advancement as action six.
3C:AEE7   8   8   BPL $3C:AEF3
3C:AEE9   8   8   LDA #$04
3C:AEEB   8   8   JSL $04B967
3C:AEEF   8   8   LDA #$06
3C:AEF1   8   8   STA $03           ; On visit 25 choose ascent.
3C:AEF3   8   8   JSL $04B94A       ; The empty script has begun counting by the time the next substate runs.
3C:AEF7   8   8   RTS
```

### 04:B967

Existing script service specialized to set $91.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E         ; Save the entire B:A word. Only the low byte selects the script.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX               ; Three times $91 gives $01B3.
04:B97C  16  16   LDA $3F8000,X     ; The directory word is $A312.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; The bank byte is $3F.
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Doubling a masked byte clears carry.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; For selectors zero through seven the displacements are $26, $2B, $30, $41, $4F, $54, $65 and $76.
04:B996  16  16   ADC $14           ; Add the directory base. A word displacement here is relative to $3F:A312.
04:B998  16  16   STA $14
```

### 04:B99A

Load timer, flags and pose.

```asm
; Source    M   X   Instruction       Interpretation
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Byte countdown.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Only bit seven is tested by the carrier actions above.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Tag the pose byte.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore selector status and register widths after recovering the caller bank. For these eight initial records B:A=$A380, X=$B3 and Y=2. D is unchanged.
```

### 04:B9B1

Script return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Long return to the selector or advancing caller.
```

### 04:B94A

Existing script advance service.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13
04:B950   8   8   BNE $04:B9AF      ; A nonzero remaining time skips all record reads.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Move by three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; For an ordinary record load its successor directly.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; A terminal record instead supplies an extra relative word after it. The reviewed exits already switched action or reloaded before another terminal expiry.
04:B965  16   8   BRA $04:B998
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f8d8-18.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x3/x3-actor-rolling-rock.md`
- `docs/parity/native-code/x3/x3-shared-3cb082.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Tests/X3GansekiCarrierReviewTests.cs`

## Open questions

- Regression. Check every variant byte on each selector with both carry inputs. Launch twice from each patrol, with and without a free projectile slot. Check 16 then 17 advances, both release durations, and +$03 reaching six on the 25th dive retraction visit.
- GansekiCarrier.BeginUnload and AdvanceShot encode the ordinary timing, including the six-visit rock offset and shorter first shot. On failed cargo admission BeginPatrol uses pose four as the ROM does. FiringPose then uses the empty recoil whenever cargo is null. The native empty patrol still uses selector five or six for a failed variant zero or one. The corresponding base pose also returns on the terminal record.
- An occupied $0D58 through $1098 enemy pool forces the mismatch in a synthetic fixture. Verify actual event admission, slot pressure and the display pass in stage $07 before treating the variant-one case as an observed visible difference. Variants above four exercise the isolated selectors only.
