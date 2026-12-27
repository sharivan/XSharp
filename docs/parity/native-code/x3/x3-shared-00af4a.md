# X3 — Seventeen post-scroll requests, the two task gates and the final window crossing

$00:AF4A (headerless file offset $002F4A). Mode six with $D2=$D3=2 resumes at even phase $D4=4. The object selector starts at $13 and the command counter at $69. Fifteen of seventeen iterations start the object loader. All seventeen register a message task, wait for it to retire, ramp a row of 16 colors in both directions and recheck the command counter after clearing the actor lifetime byte. DBR=$06, D zero, M8/X8, decimal clear at the indexed call. $AEC6 restores P after each handler, including the two that leave the index registers wide. See also the separate allocator and action at $00:B12E and $02:F456.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $D4 | 1 | Even byte offset. The first two words precede this part of the table. | `00:AEC1`, `00:AF7D`, `00:AFF6`, `00:B036`, `00:B03C` |
| Low WRAM | $DF | 1 | Command counter, compared after increment for both admission and exit. | `00:AF8E`, `00:AFBE`, `00:AFC9`, `00:B028` |
| Low WRAM | $E0 | 1 | Reuse for the 120, 60, 240 and final 120 waits. | `00:AF83`, `00:AF91`, `00:AFA6`, `00:AFAE`, `00:AFCD`, `00:AFFB`, `00:B026`, `00:B03F` |
| Low WRAM | $E1 | 1 | Even actor selector offset entering the admission routine. | `00:AF85`, `00:AFD9`, `00:AFDE` |
| Low WRAM | $1F18 | 1 | Object task key, incremented even on the two skipped requests. | `00:AF89`, `00:AF95`, `00:AFC6` |
| Low WRAM | $40 | 1 | Object worker status stops the second countdown. | `00:AFA9` |
| Low WRAM | $60 | 1 | Message worker status stops actor admission. | `00:AFD0` |
| Low WRAM | $0480 | 34 | Live row and the extra cleared word. Only 16 words participate in the comparison. | `00:B1B5`, `00:B1BF`, `00:AFF0`, `00:B01C` |
| WRAM $7F | $CAC0 | 34 | Target row and extra cleared word. | `00:B1B5`, `00:B1D1`, `00:AFF0`, `00:B01C` |
| Low WRAM | $1F36 | 1 | Negative byte forces the outer transition. | `00:B06D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:AEE2` | `4A AF` | `00` | `00:AF4A` | `00:AEC3` | Phase four copies two descriptors and seeds the loop. |
| `00:AEE4` | `91 AF` | `00` | `00:AF91` | `00:AEC3` | Phase six registers object work on the first fifteen passes. |
| `00:AEE6` | `A9 AF` | `00` | `00:AFA9` | `00:AEC3` | Phase eight waits for object idle and counts another sixty visits. |
| `00:AEE8` | `D0 AF` | `00` | `00:AFD0` | `00:AEC3` | Phase ten defers allocation until the message worker is idle. |
| `00:AEEA` | `E3 AF` | `00` | `00:AFE3` | `00:AEC3` | Phase twelve ramps from zero to the saved row. |
| `00:AEEC` | `FB AF` | `00` | `00:AFFB` | `00:AEC3` | Phase fourteen holds, yields and blacks the target. |
| `00:AEEE` | `0F B0` | `00` | `00:B00F` | `00:AEC3` | Phase sixteen ramps down before deciding whether to loop. |
| `00:AEF0` | `3F B0` | `00` | `00:B03F` | `00:AEC3` | Phase eighteen waits and takes the first closing step. |
| `00:AEF2` | `50 B0` | `00` | `00:B050` | `00:AEC3` | Phase twenty moves the limits toward one another. |
| `00:AF9D` | `DC B1 00` | encoded | `00:B1DC` | `00:AF9C` | Register the current object task. |
| `00:AFB7` | `A9 B1` | `00` | `00:B1A9` | `00:AFB6` | Save target colors. |
| `00:AFC3` | `7B E9 00` | encoded | `00:E97B` | `00:AFC2` | Register the message task. |
| `00:AFDC` | `2E B1` | `00` | `00:B12E` | `00:AFDB` | Admit the phase-specific actor or actors. |
| `00:AFF1` | `16 E0 02` | encoded | `02:E016` | `00:AFF0` | Converge upward to the saved row. |
| `00:B005` | `62 81` | `00` | `00:8162` | `00:B004` | Suspend the main task. |
| `00:B008` | `C9 B1` | `00` | `00:B1C9` | `00:B007` | Clear target colors. |
| `00:B01D` | `16 E0 02` | encoded | `02:E016` | `00:B01C` | Converge to zero. |
| `00:B04B` | `71 95` | `00` | `00:9571` | `00:B04A` | Set the closing window configuration. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:8972` | `030972` | `00:AF56` | 14 | 1 | 1 | 14 | First control record selected at phase four. |
| `06:8980` | `030980` | `00:AF62` | 11 | 1 | 1 | 11 | Second control record ending just before the actor selector table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:AEC1

Read the remaining words of the mode-six phase table after the two initial phases.

```asm
; Source    M   X   Instruction       Interpretation
00:AEC1   8   8   LDX $D4           ; Byte offset loaded once per outer update after both scroll records advance.
00:AEC3   8   8   JSR ($AEDE,X)     ; Use program bank zero. P was saved by the preceding PHP.
```

### 00:AF4A

Install two records. Save the incoming data bank once for the pair.

```asm
; Source    M   X   Instruction       Interpretation
00:AF4A   8   8   REP #$30          ; Widen both A and the indices before either MVN.
00:AF4C  16  16   PHB
00:AF4D  16  16   LDX #$8972
00:AF50  16  16   LDY #$08D1
00:AF53  16  16   LDA #$000D
00:AF56  16  16   MVN $06,$00       ; Fourteen bytes to $00:08D1..08DE. A is a count minus one.
00:AF59  16  16   LDX #$8980
00:AF5C  16  16   LDY #$0952
00:AF5F  16  16   LDA #$000A
00:AF62  16  16   MVN $06,$00       ; Eleven bytes to $00:0952..095C. Destination bank zero remains in DBR.
00:AF65  16  16   PLB               ; Restore the saved DBR before later absolute WRAM and ROM access.
00:AF66  16  16   SEP #$30
00:AF68   8   8   LDA #$02
00:AF6A   8   8   STA $00C9         ; Set $C9 to two and clear both $C5 and $C6.
00:AF6D   8   8   STZ $00C5
00:AF70   8   8   STZ $00C6
00:AF73   8   8   LDA #$03
00:AF75   8   8   STA $00C8
00:AF78   8   8   LDA #$03
00:AF7A   8   8   STA $00CA
00:AF7D   8   8   INC $D4           ; Advance by two. There is no implicit scaling in the dispatch.
00:AF7F   8   8   INC $D4
00:AF81   8   8   LDA #$78
00:AF83   8   8   STA $E0           ; First wait is 120 visits. Start with byte offset zero at $E1.
00:AF85   8   8   STZ $E1
00:AF87   8   8   LDA #$13
00:AF89   8   8   STA $1F18         ; First object selector. The loader will read this field again when it runs.
00:AF8C   8   8   LDA #$69
00:AF8E   8   8   STA $DF           ; Starting low seven bits for the other task.
00:AF90   8   8   RTS
```

### 00:AF91

Delay before the optional object task.

```asm
; Source    M   X   Instruction       Interpretation
00:AF91   8   8   DEC $E0           ; Byte decrement. An artificial zero reload takes 256 visits.
00:AF93   8   8   BNE $00:AFA8
00:AF95   8   8   LDA $1F18
00:AF98   8   8   CMP #$22
00:AF9A   8   8   BPL $00:AFA0      ; BPL reads N after CMP. Normal $13..21 request the task, $22 and $23 skip it.
00:AF9C   8   8   JSL $00B1DC       ; Use the shared object task registration at $40.
00:AFA0   8   8   INC $D4
00:AFA2   8   8   INC $D4
00:AFA4   8   8   LDA #$3C
00:AFA6   8   8   STA $E0           ; Both paths load the same next wait.
00:AFA8   8   8   RTS
```

### 00:AFA9

Freeze the timer while task $40 is active, then issue the second task.

```asm
; Source    M   X   Instruction       Interpretation
00:AFA9   8   8   LDA $0040
00:AFAC   8   8   BNE $00:AFCF      ; All nonzero values hold the countdown, including the suspended status.
00:AFAE   8   8   DEC $E0           ; The first idle visit already decrements.
00:AFB0   8   8   BNE $00:AFCF
00:AFB2   8   8   INC $D4
00:AFB4   8   8   INC $D4
00:AFB6   8   8   JSR $B1A9         ; Preserve the target colors before clearing the live source.
00:AFB9   8   8   LDA #$40
00:AFBB   8   8   STA $1F5E         ; Write the request parameter before the command call.
00:AFBE   8   8   LDA $DF
00:AFC0   8   8   ORA #$80
00:AFC2   8   8   JSL $00E97B       ; Pass $E9..F9 to the task registrar. No text data is needed for this contract.
00:AFC6   8   8   INC $1F18         ; Both byte selectors advance even when phase six skipped the object worker.
00:AFC9   8   8   INC $DF
00:AFCB   8   8   LDA #$F0
00:AFCD   8   8   STA $E0           ; The 240-visit hold starts counting only in phase fourteen.
00:AFCF   8   8   RTS
```

### 00:AFD0

Allocate on the first visit with worker $60 idle.

```asm
; Source    M   X   Instruction       Interpretation
00:AFD0   8   8   LDA $0060
00:AFD3   8   8   BNE $00:AFE2      ; A busy worker stops both the phase advance and the table cursor.
00:AFD5   8   8   INC $D4
00:AFD7   8   8   INC $D4
00:AFD9   8   8   LDA $E1
00:AFDB   8   8   JSR $B12E         ; Pass the old even byte offset in A, with $DF already incremented.
00:AFDE   8   8   INC $E1           ; Every outcome consumes two bytes of cursor, including allocation failure.
00:AFE0   8   8   INC $E1
00:AFE2   8   8   RTS
```

### 00:AFE3

Call the existing 16-color converger for the live row at $0480.

```asm
; Source    M   X   Instruction       Interpretation
00:AFE3   8   8   REP #$10
00:AFE5   8  16   LDX #$0180        ; Byte offset $0180 into the $0300 and $7F:C940 bases.
00:AFE8   8  16   LDA #$10
00:AFEA   8  16   STA $0008         ; Sixteen words. Write the high count byte too.
00:AFED   8  16   STZ $0009
00:AFF0   8  16   JSL $02E016
00:AFF4   8  16   BCS $00:AFFA      ; Carry remains set on the last modifying poll. Continue on an entirely equal entry.
00:AFF6   8  16   INC $D4
00:AFF8   8  16   INC $D4
00:AFFA   8  16   RTS               ; M8/X16 here. The indexed caller restores X8.
```

### 00:AFFB

Hold the row and suspend with the old target still in place.

```asm
; Source    M   X   Instruction       Interpretation
00:AFFB   8   8   DEC $E0           ; Independent of the number of preceding convergence polls.
00:AFFD   8   8   BNE $00:B00E
00:AFFF   8   8   LDA #$04
00:B001   8   8   TSB $00A3         ; Set bit two of $A3 without disturbing its other requests.
00:B004   8   8   JSR $8162         ; Real yield before the target changes. The same phase remains selected across the grant.
00:B007   8   8   JSR $B1C9         ; Clear the target on resume. The phase then advances to sixteen.
00:B00A   8   8   INC $D4
00:B00C   8   8   INC $D4
00:B00E   8   8   RTS
```

### 00:B00F

Poll toward zero before retiring the actor and checking the post-increment command.

```asm
; Source    M   X   Instruction       Interpretation
00:B00F   8   8   REP #$10
00:B011   8  16   LDX #$0180
00:B014   8  16   LDA #$10
00:B016   8  16   STA $0008
00:B019   8  16   STZ $0009
00:B01C   8  16   JSL $02E016       ; Same row, same count and the target is now zero.
00:B020   8  16   BCS $00:B03E      ; No retirement on a modifying poll.
00:B022   8  16   STZ $DE           ; Release all actors bound to $00DE before the ordinary scan.
00:B024   8  16   LDA #$78
00:B026   8  16   STA $E0           ; Both the loop and the final wait take 120 more visits.
00:B028   8  16   LDA $DF
00:B02A   8  16   CMP #$7A
00:B02C   8  16   BCC $00:B03A      ; Unsigned comparison here. $79 repeats and $7A leaves.
00:B02E   8  16   STZ $08D1         ; Disable the first descriptor and clear $C9 only for the exit path.
00:B031   8  16   STZ $00C9
00:B034   8  16   LDA #$12
00:B036   8  16   STA $D4           ; Select phase eighteen.
00:B038   8  16   BRA $00:B03E
```

### 00:B03A

The ordinary path repeats at phase six.

```asm
; Source    M   X   Instruction       Interpretation
00:B03A   8  16   LDA #$06
00:B03C   8  16   STA $D4           ; Do not repeat the descriptor copies or reseed the counters.
00:B03E   8  16   RTS               ; Shared exit including a poll that still has work.
```

### 00:B03F

Close the window in the same update that exhausts the last countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:B03F   8   8   DEC $E0
00:B041   8   8   BNE $00:B04F      ; Nonzero still skips both configuration and the first step.
00:B043   8   8   INC $D4
00:B045   8   8   INC $D4
00:B047   8   8   STZ $08D8         ; Clear $08D8 before reinstalling the short descriptor.
00:B04A   8   8   JSR $9571
00:B04D   8   8   BRA $00:B050      ; The previously reviewed $B050 adds four to the top and subtracts four from the bottom.
```

### 00:B04F

Return early during the last wait.

```asm
; Source    M   X   Instruction       Interpretation
00:B04F   8   8   RTS               ; No window step.
```

### 00:B069

The negative difference at $B064 selects this exit, including a nonwrapping crossing.

```asm
; Source    M   X   Instruction       Interpretation
00:B069  16   8   SEP #$20          ; Word comparison, then explicitly restore byte A.
00:B06B   8   8   LDA #$FF
00:B06D   8   8   STA $1F36         ; $AEC7 tests bit seven after PLP. The outer sequence advances to $D3=4 and skips the normal scan pair.
00:B070   8   8   RTS
```

### 00:B1A9

Copy 32 bytes, then clear 34 bytes at the source.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A9   8   8   REP #$30
00:B1AB  16  16   PHB
00:B1AC  16  16   LDX #$0480
00:B1AF  16  16   LDY #$CAC0
00:B1B2  16  16   LDA #$001F
00:B1B5  16  16   MVN $00,$7F       ; Move $0480..049F to $7F:CAC0..CADF. DBR becomes $7F.
00:B1B8  16  16   PLB               ; Restore DBR before the absolute indexed clears.
00:B1B9  16  16   LDX #$0020
00:B1BC  16  16   LDA #$0000
00:B1BF  16  16   STA $0480,X       ; Include $04A0..04A1 in addition to the copied region.
00:B1C2  16  16   DEX
00:B1C3  16  16   DEX
00:B1C4  16  16   BPL $00:B1BF      ; Seventeen word writes, descending by two through offset zero.
00:B1C6  16  16   SEP #$30
00:B1C8   8   8   RTS
```

### 00:B1C9

Clear 34 bytes at the target after the hold.

```asm
; Source    M   X   Instruction       Interpretation
00:B1C9   8   8   REP #$30
00:B1CB  16  16   LDX #$0020
00:B1CE  16  16   LDA #$0000
00:B1D1  16  16   STA $7FCAC0,X     ; Long addressing, starting at $7F:CAE0 and ending at $7F:CAC0.
00:B1D5  16  16   DEX
00:B1D6  16  16   DEX
00:B1D7  16  16   BPL $00:B1D1      ; As at the source, the clear includes the word beyond the converger.
00:B1D9  16  16   SEP #$30
00:B1DB   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `XSharp.Bosses.X3/Controllers/ToxicSeahorsePalette.cs`

## Open questions

- Regression. test_x3_final_slots.py checks copied ranges, active and idle workers, carry on the last changing poll, two extra cleared bytes, the suspension boundary and the 29th closing step from 0 and 224. The first 28 steps still call $03:B97C, including equality at 112. A synthetic target with bit 15 set cannot be reached by adjusting only the three color components.
- Optional --complete follows test_x3_final_return from the same supplied countdown visit. Grant 261 enters $AF4A, grant 381 starts the first object job, grants 450 through 8361 register 17 message tasks and 458 through 8365 reach the allocation gate. The last release is written at 8608. Grant 8756 crosses the bounds and 8757 enters $00:B071 after 27,177,061 scheduler instructions. Those are grants with the same mapped worker input, copied queue consumers and display drain assumptions. They are not hardware frames.
- XSharp.Bosses.X3/Controllers/ToxicSeahorsePalette.cs also compares before stepping, but its gate is the liquid attack and a body timer. This sequence calls the service once per eligible update without that gate. Do not infer a mode-six host implementation from the boss-specific helper. Device timing and the visible result remain separate.
