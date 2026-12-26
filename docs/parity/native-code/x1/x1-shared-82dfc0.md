# X1 — Bosspider defeat submission, scattered effects and fixed-color transfer

X1 USA v1.0, $82:DFC0 at headerless file offset $015FC0. The two phase-zero exits converge on a long jump to presentation. The transition is one visit later than the last decrement. Follow the owning six-entry defeat table through the 255-count burst, installation of an indirect fixed-color transfer, a 192-count expansion, 31 even-tick decrements and the replacement of the stage result. These are actor visits measured from the first defeat dispatch. The live-HP collision control starts from stage $09 row 116. The two adjacent visits use the same $D652 box. Contact reflects at t348 and can kill at t349. With small-effect capacity exhausted after the hold, the departure latch rises on t900. The next two player checks both request action $1A because the boss clears the first request during its retirement pass.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 3 | Defeat primary offset six, even phase zero through ten, resume offset zero. | `82:DC93`, `82:DC95`, `82:DC97`, `82:DF7F` |
| Actor direct page | +$0C | 1 | Intensity, one through 31 from the setup value. | `82:E02B`, `82:E045`, `82:E230`, `82:E257` |
| Actor direct page | +$0E | 1 | Visibility $81 even if no queue space remains. | `82:80D6`, `82:80DD` |
| Actor direct page | +$12 | 1 | Presentation selector four. | `82:80E1` |
| Actor direct page | +$27 | 1 | HP in the low seven bits. | `82:DC68`, `82:DC7E` |
| Actor direct page | +$35 | 1 | 40 pretested decrements, 255 burst visits, then 192 transfer visits. | `82:DCA3`, `82:DF90`, `82:DFBE`, `82:DFD1`, `82:E032`, `82:E053` |
| Low WRAM | $0000 | 9 | Scatter offsets, masks and byte cadence selector. | `82:DFDE`, `82:DFE1`, `82:DFE7`, `82:DFEA`, `82:DFF1` |
| Low WRAM | $00EA | 1 | List count with capacity 32. | `82:8135`, `82:8146` |
| Low WRAM | $09E0 | 64 | Presentation queue of direct-page words. | `82:8141` |
| Low WRAM | $0AA1 | 7 | Enabled, DMAP $40, BBAD $32 for COLDATA, list pointer $00:0AD2 and indirect bank $7F. | `82:E006`, `82:E00C`, `82:E068` |
| Low WRAM | $0B22 | 10 | Two per-line runs of 112 start at $D000 and $D070. One extra line uses $D0E0, then zero terminates. See x1-shared-80c18d for the independent live copy to $0AD2. | `82:E012`, `82:E018` |
| Low WRAM | $00CA | 4 | Mask and three color levels. | `82:E023`, `82:E026`, `82:E05F`, `82:E062`, `82:E065`, `82:E08B` |
| Low WRAM | $0B9C | 1 | Global timing byte for shake, scatter, growth and fade. | `82:DFC4`, `82:E038`, `82:E07E` |
| Low WRAM | $0BB9 | 1 | Player flags OR $30. | `82:DFB9` |
| Low WRAM | $0BCF | 1 | Player HP excluding the high bit. | `82:DC84` |
| Low WRAM | $0BD8 | 1 | Player +$30 defeat gate. | `82:DC9B`, `82:E09D` |
| Low WRAM | $1F0C | 1 | Global gate raised with player +$30. | `82:DC9E`, `82:E09A` |
| Low WRAM | $1F13 | 2 | Restricted-pass selectors. | `82:DCA7`, `82:DCAA`, `82:DF96`, `82:DF9E`, `82:DFA1` |
| Low WRAM | $1F17 | 1 | Third restricted-pass selector. | `82:DCAD`, `82:DFA4` |
| Low WRAM | $1F23 | 1 | Departure latch set to one on the last even fade decrement. | `82:E092` |
| Low WRAM | $1F10 | 1 | Result set to four on the next defeat visit. | `82:E0A6` |
| Low WRAM | $1F7B | 1 | Fortress progression value replaced with one. | `82:E0AB` |
| WRAM bank $7F | $D000 | 224 | Per-line fixed-color buffer. The extra list source at $D0E0 lies outside every write shown here. | `82:E282`, `82:E21E`, `82:E22A`, `82:E234`, `82:E245`, `82:E251`, `82:E277` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:DB81` | `7F DF` | `82` | `82:DF7F` | `82:DB78` | Defeat handler, primary offset six. |
| `82:DF84` | `90 DF` | `82` | `82:DF90` | `82:DF81` | Offset $00. Hold. |
| `82:DF86` | `C4 DF` | `82` | `82:DFC4` | `82:DF81` | Offset $02. Scatter. |
| `82:DF88` | `FC DF` | `82` | `82:DFFC` | `82:DF81` | Offset $04. Setup. |
| `82:DF8A` | `38 E0` | `82` | `82:E038` | `82:DF81` | Offset $06. Expansion. |
| `82:DF8C` | `7E E0` | `82` | `82:E07E` | `82:DF81` | Offset $08. Fade. |
| `82:DF8E` | `9A E0` | `82` | `82:E09A` | `82:DF81` | Offset $0A. Retire. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Queue four. |
| `82:DC79` | `43 9B 84` | encoded | `84:9B43` | `82:DC78` | Weapon response. |
| `82:DC8E` | `A2 88 80` | encoded | `80:88A2` | `82:DC8D` | CPU request. |
| `82:DCB1` | `85 9F 84` | encoded | `84:9F85` | `82:DCB0` | Player action. |
| `82:DCD1` | `03 9B 84` | encoded | `84:9B03` | `82:DCD0` | Player collision. |
| `82:DCD5` | `B4 80 82` | encoded | `82:80B4` | `82:DCD4` | Submit. |
| `82:DF9C` | `C0 DF` | `82` | `82:DFC0` | `82:DF9B` | Converge on submission. |
| `82:DFB0` | `7F 88 80` | encoded | `80:887F` | `82:DFAF` | CPU pair. |
| `82:DFB4` | `E6 9F 84` | encoded | `84:9FE6` | `82:DFB3` | Player hold. |
| `82:DFC1` | `B4 80 82` | encoded | `82:80B4` | `82:DFC0` | Presentation tail. |
| `82:DFCE` | `33 A3 84` | encoded | `84:A333` | `82:DFCD` | Vertical shake. |
| `82:DFF5` | `B4 80 82` | encoded | `82:80B4` | `82:DFF4` | Submit before scatter. |
| `82:DFF9` | `C6 A4 84` | encoded | `84:A4C6` | `82:DFF8` | Scatter tail. |
| `82:E01C` | `7C E2` | `82` | `82:E27C` | `82:E01B` | Clear buffer. |
| `82:E02E` | `12 E2` | `82` | `82:E212` | `82:E02D` | First injection. |
| `82:E035` | `B4 80 82` | encoded | `82:80B4` | `82:E034` | Submit. |
| `82:E050` | `CD 88 80` | encoded | `80:88CD` | `82:E04F` | CPU request. |
| `82:E071` | `12 E2` | `82` | `82:E212` | `82:E070` | Narrow. |
| `82:E074` | `B4 80 82` | encoded | `82:80B4` | `82:E073` | Submit. |
| `82:E078` | `39 E2` | `82` | `82:E239` | `82:E077` | Wide. |
| `82:E07B` | `B4 80 82` | encoded | `82:80B4` | `82:E07A` | Submit. |
| `82:E0A1` | `FE 9F 84` | encoded | `84:9FFE` | `82:E0A0` | Release. |
| `82:E0AF` | `98 83 82` | encoded | `82:8398` | `82:E0AE` | Retire. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D6A8` | `0356A8` | `82:E00C` | 7 | 1 | 1 | 7 | First indirect HDMA descriptor, installed by a word-width block move. |
| `86:D6AF` | `0356AF` | `82:E018` | 10 | 1 | 1 | 10 | Staged indirect list including the terminating zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:DB76

Primary table in x1-bosspider. D on type $63, DBR $86, M8/X8 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:DB76   8   8   LDX $01
82:DB78   8   8   JMP ($DB7B,X)     ; Offset six jumps to the defeat dispatcher.
```

### 82:DC68

After executing a battle substate.

```asm
; Source    M   X   Instruction       Interpretation
82:DC68   8   8   LDA $27
82:DC6A   8   8   BEQ $82:DCD4      ; A literal zero HP byte bypasses collision.
82:DC6C   8   8   LDA $3F
82:DC6E   8   8   BEQ $82:DC73      ; An active cooldown takes the decrement path.
82:DC70   8   8   JMP $DC76         ; Decrement before falling through to the weapon check.
```

### 82:DC73

No cooldown.

```asm
; Source    M   X   Instruction       Interpretation
82:DC73   8   8   JMP $DC78         ; Skip the decrement.
```

### 82:DC76

Weapon result and defeat transition. The tests isolate the returned Z flag and HP fields.

```asm
; Source    M   X   Instruction       Interpretation
82:DC76   8   8   DEC $3F
82:DC78   8   8   JSL $849B43       ; The shared weapon helper supplies Z. The ordinary pellet can contact before +$28 enables damage. The weapon check follows the entire battle step.
82:DC7C   8   8   BEQ $82:DCCC      ; Z set skips the damage response.
82:DC7E   8   8   LDA $27
82:DC80   8   8   AND #$7F
82:DC82   8   8   BNE $82:DCB7      ; Remaining boss HP selects the nonlethal branch.
82:DC84   8   8   LDA $0BCF
82:DC87   8   8   AND #$7F
82:DC89   8   8   BEQ $82:DCBB      ; Defer defeat when the player has zero low-seven-bit HP. Player HP $80 takes the same deferred path as zero. $81 permits entry.
82:DC8B   8   8   LDA #$13
82:DC8D   8   8   JSL $8088A2       ; Submit CPU command $13.
82:DC91   8   8   LDA #$06
82:DC93   8   8   STA $01           ; Primary offset six forces the child cleanup check in x1-bosspider. The t349 trigger leaves +$20 at $D652 while the primary state becomes six.
82:DC95   8   8   STZ $02
82:DC97   8   8   STZ $03           ; Clear both secondary and resume offsets.
82:DC99   8   8   LDA #$01
82:DC9B   8   8   STA $0BD8
82:DC9E   8   8   STA $1F0C         ; Raise the global interaction gate and player +$30.
82:DCA1   8   8   LDA #$28
82:DCA3   8   8   STA $35           ; 40 decrements.
82:DCA5   8   8   LDA #$01
82:DCA7   8   8   STA $1F13
82:DCAA   8   8   STA $1F14
82:DCAD   8   8   STA $1F17         ; Set three restricted-pass selectors reviewed in x1-service-80d2c1.
82:DCB0   8   8   JSL $849F85       ; Request player action $18.
82:DCB4   8   8   JMP $DCD4         ; Submit on the trigger visit.
```

### 82:DCB7

Nonlethal response.

```asm
; Source    M   X   Instruction       Interpretation
82:DCB7   8   8   LDA #$0E
82:DCB9   8   8   TRB $11           ; Clear the saved flag positions only on the surviving boss path.
82:DCBB   8   8   LDA #$13          ; A simultaneous zero-HP result joins here.
82:DCBD   8   8   JSL $8088A2
82:DCC1   8   8   LDA #$18
82:DCC3   8   8   STA $3F           ; Initialize 24 visits of response.
82:DCC5   8   8   LDA #$05
82:DCC7   8   8   STA $28           ; Interaction selector five.
82:DCC9   8   8   JMP $DCD0
```

### 82:DCCC

No weapon response or contact completion.

```asm
; Source    M   X   Instruction       Interpretation
82:DCCC   8   8   LDA $34
82:DCCE   8   8   TSB $11           ; Reapply saved flag bits.
82:DCD0   8   8   JSL $849B03       ; Player contact.
82:DCD4   8   8   JML $8280B4       ; Shared submission.
```

### 82:DF7F

Secondary defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:DF7F   8   8   LDX $02
82:DF81   8   8   JMP ($DF84,X)     ; Read the bank-$82 word at table base plus the even byte offset.
```

### 82:DF90

First 40 visits from x1-service-80d2c1.

```asm
; Source    M   X   Instruction       Interpretation
82:DF90   8   8   LDA $35
82:DF92   8   8   BEQ $82:DF9E      ; Test before decrement.
82:DF94   8   8   LDA #$01
82:DF96   8   8   STA $1F13         ; Reassert $1F13 only.
82:DF99   8   8   DEC $35           ; Even one to zero takes the same presentation path.
82:DF9B   8   8   JMP $DFC0         ; Reach $DFC0 without another call frame.
```

### 82:DF9E

Visit 41.

```asm
; Source    M   X   Instruction       Interpretation
82:DF9E   8   8   STZ $1F13
82:DFA1   8   8   STZ $1F14
82:DFA4   8   8   STZ $1F17         ; Release the same three pass selectors. The same-tick short pass resumes, but the earlier child pass already used the restricted selector.
82:DFA7   8   8   LDA #$02
82:DFA9   8   8   STA $02           ; Next visit begins the scattered-effect phase.
82:DFAB   8   8   LDY #$02
82:DFAD   8   8   LDA #$F6
82:DFAF   8   8   JSL $80887F       ; Publish CPU request pair $F6,$02.
82:DFB3   8   8   JSL $849FE6       ; Player action $1E, zero substate and $1E at +$6E.
82:DFB7   8   8   LDA #$30
82:DFB9   8   8   TSB $0BB9         ; OR player flags with $30 while preserving all other bits.
82:DFBC   8   8   LDA #$FF
82:DFBE   8   8   STA $35           ; 255 visits. Fall through to the same submission.
```

### 82:DFC0

Terminal transfer.

```asm
; Source    M   X   Instruction       Interpretation
82:DFC0   8   8   JML $8280B4       ; JML pushes no return. The slot and DBR survive, but A, X and arithmetic flags may change. The reached RTL returns to the outer long caller.
```

### 82:80B4

Window from x1-service-8280b4.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Accept relative X from minus 32 through 287 after word wrapping.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept relative Y from minus 16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside, clear visibility and skip the list.
82:80D8   8   8   RTL
```

### 82:80D9

Visible.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9   8   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish visibility even at capacity.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Bosspider supplies four.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch the queue in bank $82.
```

### 82:8135

Queue four.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; At 32 or above C remains set, no write.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store D in the next word.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment the byte count. C remains clear on admission.
82:8149   8   8   RTL
```

### 82:DFC4

Offset two.

```asm
; Source    M   X   Instruction       Interpretation
82:DFC4   8   8   LDA $0B9C
82:DFC7   8   8   AND #$1F          ; Every global multiple of 32.
82:DFC9   8   8   BNE $82:DFD1
82:DFCB   8   8   LDA #$20
82:DFCD   8   8   JSL $84A333       ; Refresh a 32-count vertical shake request.
82:DFD1   8   8   DEC $35           ; Decrement every visit.
82:DFD3   8   8   BNE $82:DFD9
82:DFD5   8   8   LDA #$04
82:DFD7   8   8   STA $02           ; Select offset four at zero, still processing this visit.
82:DFD9   8   8   REP #$20
82:DFDB  16   8   LDA #$FFC0
82:DFDE  16   8   STA $0000
82:DFE1  16   8   STA $0002         ; Both base offsets minus 64.
82:DFE4  16   8   LDA #$007F
82:DFE7  16   8   STA $0004
82:DFEA  16   8   STA $0006         ; Both masks 127. Admitted coordinates range from minus 64 through plus 63 relative to the boss.
82:DFED  16   8   SEP #$20
82:DFEF   8   8   LDA #$03
82:DFF1   8   8   STA $0008         ; Scatter only on multiples of four.
82:DFF4   8   8   JSL $8280B4       ; Submit even on the last decrement.
82:DFF8   8   8   JML $84A4C6       ; Tail transfer. See x1-service-84a4ab for the command and three draws before allocation.
```

### 82:DFFC

Offset four, one setup visit.

```asm
; Source    M   X   Instruction       Interpretation
82:DFFC   8   8   LDA #$06
82:DFFE   8   8   STA $02           ; Select six.
82:E000   8   8   PHB               ; Save DBR before changing it through MVN.
82:E001   8   8   REP #$30
82:E003  16  16   LDX #$D6A8
82:E006  16  16   LDY #$0AA1
82:E009  16  16   LDA #$0006
82:E00C  16  16   MVN $86,$00       ; Seven bytes to the channel-seven descriptor. A finishes at $FFFF and DBR becomes zero. The first checked publication is at t646.
82:E00F  16  16   LDX #$D6AF
82:E012  16  16   LDY #$0B22
82:E015  16  16   LDA #$0009
82:E018  16  16   MVN $86,$00       ; Ten bytes to the staged indirect list.
82:E01B  16  16   JSR $E27C         ; Clear 224 bytes in bank $7F.
82:E01E  16  16   SEP #$30
82:E020   8   8   PLB               ; Restore DBR after narrowing both registers.
82:E021   8   8   LDA #$3F
82:E023   8   8   STA $00CA         ; Enable color math mask $3F.
82:E026   8   8   STZ $00CB         ; Clear only the first level byte.
82:E029   8   8   LDA #$01
82:E02B   8   8   STA $0C           ; Seed intensity one.
82:E02D   8   8   JSR $E212         ; Inject one byte before the countdown.
82:E030   8   8   LDA #$C0
82:E032   8   8   STA $35           ; Start 192 visits.
82:E034   8   8   JML $8280B4
```

### 82:E038

Offset six.

```asm
; Source    M   X   Instruction       Interpretation
82:E038   8   8   LDA $0B9C
82:E03B   8   8   AND #$01
82:E03D   8   8   BNE $82:E047      ; Use even global ticks.
82:E03F   8   8   LDA $0C
82:E041   8   8   CMP #$1F
82:E043   8   8   BEQ $82:E047      ; Equality holds the initialized intensity at 31.
82:E045   8   8   INC $0C
82:E047   8   8   LDA $35
82:E049   8   8   CMP #$B0          ; The command compares the old timer.
82:E04B   8   8   BNE $82:E053
82:E04D   8   8   LDA #$21
82:E04F   8   8   JSL $8088CD       ; Request $21 on visit 17.
82:E053   8   8   DEC $35
82:E055   8   8   LDA $35
82:E057   8   8   BNE $82:E06C      ; The shift choice uses the new timer.
82:E059   8   8   LDA #$08
82:E05B   8   8   STA $02
82:E05D   8   8   LDA #$1F
82:E05F   8   8   STA $00CB
82:E062   8   8   STA $00CC
82:E065   8   8   STA $00CD         ; On expiry seed three levels to 31.
82:E068   8   8   STZ $0AA1         ; Disable the descriptor. The t838 publication sends the three direct levels and no longer enables this channel.
82:E06B   8   8   RTL               ; No last submission or shift.
```

### 82:E06C

Offsets $BF down to $B0 in the decremented timer.

```asm
; Source    M   X   Instruction       Interpretation
82:E06C   8   8   CMP #$B0
82:E06E   8   8   BCC $82:E077      ; Unsigned lower selects the faster helper.
82:E070   8   8   JSR $E212         ; 16 narrow shifts in addition to the setup shift.
82:E073   8   8   JML $8280B4       ; Submit.
```

### 82:E077

Timer $AF through one.

```asm
; Source    M   X   Instruction       Interpretation
82:E077   8   8   JSR $E239         ; 175 wide shifts.
82:E07A   8   8   JML $8280B4       ; Submit.
```

### 82:E07E

Offset eight, no submissions.

```asm
; Source    M   X   Instruction       Interpretation
82:E07E   8   8   LDA $0B9C
82:E081   8   8   AND #$01
82:E083   8   8   BNE $82:E099      ; Odd global ticks leave all levels alone.
82:E085   8   8   DEC $00CB
82:E088   8   8   DEC $00CC
82:E08B   8   8   DEC $00CD         ; Decrement all three, test only $CD.
82:E08E   8   8   BNE $82:E099
82:E090   8   8   LDA #$01
82:E092   8   8   STA $1F23         ; Set departure latch to one. t900 in the t349 lethal control. The earlier player check still saw zero.
82:E095   8   8   LDA #$0A
82:E097   8   8   STA $02           ; Offset ten on the following visit.
82:E099   8   8   RTL
```

### 82:E09A

Final offset.

```asm
; Source    M   X   Instruction       Interpretation
82:E09A   8   8   STZ $1F0C
82:E09D   8   8   STZ $0BD8         ; Clear the two interaction gates.
82:E0A0   8   8   JSL $849FFE       ; Release the player action, substate and +$6E. The t901 player had already requested action $1A. This call clears it while leaving $1F23 asserted.
82:E0A4   8   8   LDA #$04
82:E0A6   8   8   STA $1F10         ; Write four to the global result.
82:E0A9   8   8   LDA #$01
82:E0AB   8   8   STA $1F7B         ; Overwrite $1F7B with one.
82:E0AE   8   8   JML $828398       ; Tail retire. Clear the words at +$00, +$02 and +$0E.
```

### 82:E212

Narrow shift. M8/X8 in and out.

```asm
; Source    M   X   Instruction       Interpretation
82:E212   8   8   PHB
82:E213   8   8   REP #$30
82:E215  16  16   LDX #$D001
82:E218  16  16   LDY #$D000
82:E21B  16  16   LDA #$006F
82:E21E  16  16   MVN $7F,$7F       ; Move 112 bytes from $D001 through $D070 to $D000 through $D06F in ascending order.
82:E221  16  16   LDX #$D0DE
82:E224  16  16   LDY #$D0DF
82:E227  16  16   LDA #$006E
82:E22A  16  16   MVP $7F,$7F       ; Move 111 bytes from $D0DE down to $D070 to $D0DF down to $D071. Both halves retain the old center at their inner edge.
82:E22D  16  16   SEP #$30
82:E22F   8   8   PLB               ; Restore DBR after the moves.
82:E230   8   8   LDA $0C
82:E232   8   8   ORA #$E0          ; Select all three fixed-color components.
82:E234   8   8   STA $7FD070       ; Inject the new center. Return A low with N set, Z clear.
82:E238   8   8   RTS
```

### 82:E239

Wide shift. The two copies are sequential and overlap.

```asm
; Source    M   X   Instruction       Interpretation
82:E239   8   8   PHB
82:E23A   8   8   REP #$30
82:E23C  16  16   LDX #$D008
82:E23F  16  16   LDY #$D000
82:E242  16  16   LDA #$006C
82:E245  16  16   MVN $7F,$7F       ; 109 bytes from $D008..D074 to $D000..D06C.
82:E248  16  16   LDX #$D0D5
82:E24B  16  16   LDY #$D0DF
82:E24E  16  16   LDA #$006C
82:E251  16  16   MVP $7F,$7F       ; 109 descending from $D0D5..D069 to $D0DF..D073. Sources $D069..D06C already contain old $D071..D074.
82:E254  16  16   SEP #$30
82:E256   8   8   PLB               ; Restore the saved bank.
82:E257   8   8   LDA $0C
82:E259   8   8   ORA #$E0
82:E25B   8   8   STA $7FD06C       ; Overwrite eight destinations, including one from each move.
82:E25F   8   8   STA $7FD06D
82:E263   8   8   STA $7FD06E
82:E267   8   8   STA $7FD06F
82:E26B   8   8   STA $7FD070
82:E26F   8   8   STA $7FD071
82:E273   8   8   STA $7FD072
82:E277   8   8   STA $7FD073       ; The first surviving right positions $D074..D076 now hold old $D072..D074. From $D077 onward each byte comes from ten positions earlier.
82:E27B   8   8   RTS               ; Byte widths, A low with N set, Z clear.
```

### 82:E27C

Initialize in word widths with DBR zero.

```asm
; Source    M   X   Instruction       Interpretation
82:E27C  16  16   LDX #$00DE
82:E27F  16  16   LDA #$0000
82:E282  16  16   STA $7FD000,X     ; Last word through first by two.
82:E286  16  16   DEX
82:E287  16  16   DEX
82:E288  16  16   BPL $82:E282      ; Stop on underflow. $7F:D0E0 remains untouched.
82:E28A  16  16   RTS               ; X = $FFFE and N set.
```

## Sources

- `docs/parity/native-code/x1/x1-bosspider.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-80c18d.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `XSharp.Bosses.X1/Bosspider/Bosspider.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/test_x1_control_transfers.py`
- `tools/parity/test_x1_bosspider.py`
- `docs/parity/native-code/x1/x1-shared-82de86.md`
- `docs/parity/native-code/x1/x1-service-82e0ef.md`
- `docs/parity/native-code/x1/x1-service-8196dc.md`
- `docs/parity/native-code/x1/x1-actor-ray-field.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `XSharp.Tests/BosspiderRomTests.cs`
- `tools/parity/native_x1_stage_composition.py`

## Open questions

- Regression case. Run the first 489 defeat visits with an exhausted effect pool and a single increment of $0B9C per visit. Expect 41 transfers at $DFC0, 255 scatter calls, one setup, then 16 narrow and 175 wide shifts before the nonpresenting expiry. The last 31 even decrements require 61 or 62 further visits, followed by retirement on visit 551 or 552. Seed an ascending buffer to detect the overlap in the wide move.
- Bosspider.OnDying removes managed children then calls Boss.OnDying. The inherited UseX1DefeatSequence is false. Boss.Die requests a 60-frame freeze, the generic effect loop uses five-frame spacing, and ExplosionFinished compares against 542. The six native phases above use distinct counters and a global four-tick mask. Compare the first post-hit update and the control release before attributing a frame difference.
- The test starts at stage $09 event 116, DBR $86 and M8/X8, RNG $1234, camera (5632, 256). t0 is the first scan from $80:D233. It supplies the player and clock, holds the camera using $1F19, resets the queues and launches a normal type-zero pellet on the designated tick. $0C32 diverts body contact away from the player. The audio worker is observed by command only. These times count admitted CPU scans, independent of video interrupts.
- The experiment bosspider_axes checks 129 distinct positions at each of t348 and t349. Relative to the final body at (5784, 433), target the pellet at (5784 + dx, 423 + dy). The active box $86:D652 has half extents 26 and 19. The pellet $86:BE1D contributes four more on each axis. At both times $84:9E10 is reached through absolute X distance 30 and absolute Y distance 23 inclusive. The 107 contacts all reflect at t348 and are lethal at t349 with one HP. All four exact corners also kill at t349.
- Bosspider.GetHitbox selects OPEN_HITBOX with half extents 16 and 22 in the vulnerable state. BosspiderRomTests checks the values at $86:D657. This constant comparison cannot establish whether the active native path selected that record. The native action instead changes +$28 while retaining $D652. Compare the actual managed intersection test with these controls, including the equality cases.
- A surviving 24-HP target receives $97 and a 24-count cooldown. With target HP one and player HP zero or $80, the pellet still gives target HP $80 but primary state four remains. Player HP $81 permits defeat. An initial target byte zero bypasses the helper. An initial $80 enters it but its mask then returns zero without handling a pellet.
- After the t349 lethal shot, effect $09 is possible from the pellet at t391. The next scatter with free capacity reaches $84:A46D, the unmodeled cartridge boundary. A separate control reserves every free small slot at t391. Its release timing and color expansion are conditional on that pressure.
- The CPU publisher at $80:83D9 installs channel seven with indirect mode $40, port $2132, list $00:0AD2 and bank $7F at sampled points in t646 through t837. The first 224 source bytes are all nonzero from t674 and all $FF from t720. The extra source $7F:D0E0 remains untouched. At t838 the descriptor is disabled and direct fixed levels start at 31. Visible scanline alignment still requires a display trace.
- Calling the active player dispatcher at $81:8258 before the sweeps on t900 through t904 produces two requests at $81:96DC. The first on t901 is cleared by the retiring boss. On t902 the second survives. On t903 the player advances to $1A/$02. This covers scheduler order conditional on both the player and enemy remaining eligible. Check the outer stage flow and display timing separately.
