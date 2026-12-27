# X2 — Neo Sigma entry effect, room setup and player positioning

Entry `$2A:DF85` at file offset `$155F85` in the unheadered image. Stage 05 event 50 at $29:E71A places type 3 ID $67 at (3712,2048). The first $2A:DF44 visit requests player command $9E and loader selector $0F. When $0040 clears, $DF57 calls $00:DA22, keeps the actor in mode zero and selects action two. That reaches this six-word subtable with D at the actor, DBR=$06 and byte registers. The offsets are already scaled. Each handler returns long. $DFC8 widens A temporarily for camera and actor coordinates. $DF96 also tolerates the allocator returning with X16 by restoring both widths on either path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Main action advances from two to four. | `2A:E03D` |
| Actor at D | +$03 | 1 | Positioning substep, even byte offset. | `2A:DF85`, `2A:DFBE`, `2A:DFEB`, `2A:E003`, `2A:E013`, `2A:E022`, `2A:E03F` |
| Actor at D | +$05 | 2 | Relocated actor integer X. | `2A:DFD6` |
| Actor at D | +$08 | 2 | Relocated actor integer Y. | `2A:DFDB` |
| Actor at D | +$34 | 1 | Countdown with distinct pre- and post-decrement checks. | `2A:DFE7`, `2A:DFEE`, `2A:DFF3`, `2A:E00F`, `2A:E016`, `2A:E01C`, `2A:E025`, `2A:E02B` |
| Actor at D | +$35 | 1 | Palette byte offset, incremented after use. | `2A:E01E`, `2A:E030`, `2A:E035` |
| Low WRAM | $0A03 | 1 | Player support bit. | `2A:DFC1`, `2A:DFF6` |
| Low WRAM | $09DB | 1 | Player step from the forced walk. | `2A:E006` |
| Low WRAM | $1E78 | 2 | First vertical room bound. | `2A:DFCD` |
| Low WRAM | $1E7E | 2 | Second vertical room bound. | `2A:DFD0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:DF8A` | `96 DF` | `2A` | `2A:DF96` | `2A:DF87` | Small effect |
| `2A:DF8C` | `C1 DF` | `2A` | `2A:DFC1` | `2A:DF87` | Room setup |
| `2A:DF8E` | `EE DF` | `2A` | `2A:DFEE` | `2A:DF87` | Wait for second support |
| `2A:DF90` | `06 E0` | `2A` | `2A:E006` | `2A:DF87` | Wait for the player |
| `2A:DF92` | `16 E0` | `2A` | `2A:E016` | `2A:DF87` | Start palette cadence |
| `2A:DF94` | `25 E0` | `2A` | `2A:E025` | `2A:DF87` | Advance palette offsets |
| `2A:DF97` | `97 DA 00` | encoded | `00:DA97` | `2A:DF96` | Search the forty 32-byte slots. Return A8, X16 and Z set on success. |
| `2A:DFBA` | `D8 E6` | `2A` | `2A:E6D8` | `2A:DFB9` | Copy the initial bands using offset zero. |
| `2A:DFE2` | `00 A8 2A` | encoded | `2A:A800` | `2A:DFE1` | Run the map worker with zeroed anchors. |
| `2A:DFFE` | `27 DD 08` | encoded | `08:DD27` | `2A:DFFD` | Use the direct $BA entry, past the optional guard. |
| `2A:E02E` | `DC E6` | `2A` | `2A:E6DC` | `2A:E02D` | Copy both bands at the current offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:DF85

Dispatch one of six mode-zero positioning steps

```asm
; Source    M   X   Instruction       Interpretation
2A:DF85   8   8   LDX $03           ; Load the substep as an even byte offset.
2A:DF87   8   8   JMP ($DF8A,X)     ; Jump through words at $2A:DF8A with the outer long return intact.
```

### 2A:DF96

Request a free small-effect slot

```asm
; Source    M   X   Instruction       Interpretation
2A:DF96   8   8   JSL $00DA97       ; Search the forty 32-byte slots. Return A8, X16 and Z set on success.
```

### 2A:DF9A

Initialize a free small effect and start both palettes

```asm
; Source    M   X   Instruction       Interpretation
2A:DF9A   8  16   BNE $2A:DFB7      ; Z clear skips the writes, still with a wide index.
2A:DF9C   8  16   INC $0000,X       ; Claim the free header.
2A:DF9F   8  16   LDA #$33          ; Select small type $33.
2A:DFA1   8  16   STA $000A,X       ; Store the selector.
2A:DFA4   8  16   LDA #$3B          ; Choose parameter $3B.
2A:DFA6   8  16   STA $000B,X       ; Store the parameter.
2A:DFA9   8  16   REP #$20          ; Use word A for the spawn point.
2A:DFAB  16  16   LDA #$0E80        ; Load X=3712.
2A:DFAE  16  16   STA $0005,X       ; Write the child integer X.
2A:DFB1  16  16   LDA #$0D00        ; Load Y=3328.
2A:DFB4  16  16   STA $0008,X       ; Write the child integer Y.
2A:DFB7  16  16   SEP #$30          ; Restore both byte widths. A is 16 bits after the stores and eight bits on exhaustion. X is still 16 bits on either path.
2A:DFB9   8   8   JSR $E6D8         ; Copy the initial bands using offset zero.
2A:DFBC   8   8   LDA #$02          ; Choose the first support wait.
2A:DFBE   8   8   STA $03           ; Install substep two.
2A:DFC0   8   8   RTL               ; Return without retrying on failure.
```

### 2A:DFC1

Handle the first grounded visit and stage change

```asm
; Source    M   X   Instruction       Interpretation
2A:DFC1   8   8   LDA $0A03         ; Read player contact bits.
2A:DFC4   8   8   BIT #$04          ; Test bit two.
2A:DFC6   8   8   BEQ $2A:DFED      ; Return until supported.
2A:DFC8   8   8   REP #$20          ; Widen A only.
2A:DFCA  16   8   LDA #$0D00        ; Prepare Y=3328.
2A:DFCD  16   8   STA $1E78         ; Set the first vertical room word.
2A:DFD0  16   8   STA $1E7E         ; Set the second to the same value.
2A:DFD3  16   8   LDA #$0EC0        ; Choose X=3776.
2A:DFD6  16   8   STA $05           ; Replace owner integer X.
2A:DFD8  16   8   LDA #$0D9F        ; Choose Y=3487.
2A:DFDB  16   8   STA $08           ; Replace owner integer Y.
2A:DFDD  16   8   SEP #$20          ; Resume byte A.
2A:DFDF   8   8   LDA #$0A          ; Select stage program ten.
2A:DFE1   8   8   JSL $2AA800       ; Run the map worker with zeroed anchors.
2A:DFE5   8   8   LDA #$1E          ; Prepare 30.
2A:DFE7   8   8   STA $34           ; Store the first delay.
2A:DFE9   8   8   LDA #$04          ; Select substep four.
2A:DFEB   8   8   STA $03           ; Advance the state.
2A:DFED   8   8   RTL               ; End this visit.
```

### 2A:DFEE

Consume the entire first wait before checking support

```asm
; Source    M   X   Instruction       Interpretation
2A:DFEE   8   8   LDA $34           ; Test the delay before decrement.
2A:DFF0   8   8   BEQ $2A:DFF6      ; Only an entry value of zero reaches the next check.
2A:DFF2   8   8   DEC A             ; Subtract one in A.
2A:DFF3   8   8   STA $34           ; Store it even if now zero.
2A:DFF5   8   8   RTL               ; Always return after the subtraction.
```

### 2A:DFF6

Issue the walk on renewed support

```asm
; Source    M   X   Instruction       Interpretation
2A:DFF6   8   8   LDA $0A03         ; Read the player contact bits again.
2A:DFF9   8   8   BIT #$04          ; Test ground.
2A:DFFB   8   8   BEQ $2A:E005      ; Leave the delay at zero on a miss.
2A:DFFD   8   8   JSL $08DD27       ; Use the direct $BA entry, past the optional guard.
2A:E001   8   8   LDA #$06          ; Select the player wait.
2A:E003   8   8   STA $03           ; Write substep six.
2A:E005   8   8   RTL               ; Return without inspecting the player step yet.
```

### 2A:E006

Wait for an exact player step

```asm
; Source    M   X   Instruction       Interpretation
2A:E006   8   8   LDA $09DB         ; Read the player's current step.
2A:E009   8   8   CMP #$08          ; Compare with eight.
2A:E00B   8   8   BNE $2A:E015      ; Unequal values leave this substep unchanged.
2A:E00D   8   8   LDA #$1E          ; Prepare 30.
2A:E00F   8   8   STA $34           ; Store the next delay.
2A:E011   8   8   LDA #$08          ; Load substep eight.
2A:E013   8   8   STA $03           ; Commit it.
2A:E015   8   8   RTL               ; Return long.
```

### 2A:E016

Restart the timer immediately at zero

```asm
; Source    M   X   Instruction       Interpretation
2A:E016   8   8   DEC $34           ; Consume one count before checking for expiry.
2A:E018   8   8   BNE $2A:E024      ; Return while nonzero.
2A:E01A   8   8   LDA #$0F          ; Prepare a period of 15.
2A:E01C   8   8   STA $34           ; Reload the counter.
2A:E01E   8   8   STZ $35           ; Start at palette offset zero.
2A:E020   8   8   LDA #$0A          ; Select the last positioning substep.
2A:E022   8   8   STA $03           ; Store offset ten.
2A:E024   8   8   RTL               ; Return.
```

### 2A:E025

Step through five paired transfers

```asm
; Source    M   X   Instruction       Interpretation
2A:E025   8   8   DEC $34           ; Consume one count.
2A:E027   8   8   BNE $2A:E041      ; Return unless it reaches zero.
2A:E029   8   8   LDA #$0F          ; Load the next period.
2A:E02B   8   8   STA $34           ; Reset to 15 before the transfer.
2A:E02D   8   8   JSR $E6DC         ; Copy both bands at the current offset.
2A:E030   8   8   LDA $35           ; Recover that offset from the actor.
2A:E032   8   8   CLC               ; Start a separate addition.
2A:E033   8   8   ADC #$20          ; Advance by one 32-byte band.
2A:E035   8   8   STA $35           ; Commit the new offset.
2A:E037   8   8   CMP #$A0          ; Test for the end after five bands.
2A:E039   8   8   BNE $2A:E041      ; Continue cycling until equality.
2A:E03B   8   8   LDA #$04          ; Select the appearance phase.
2A:E03D   8   8   STA $02           ; Store action four.
2A:E03F   8   8   STZ $03           ; Reset the secondary selector.
2A:E041   8   8   RTL               ; Return before processing the new action.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/NeoSigma.cs`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-30.md`
- `docs/parity/native-code/x2/x2-shared-08b634.md`
- `docs/parity/native-code/x2/x2-actor-4f.md`
- `tools/parity/test_x2_bank29_reunion.py`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x2_bank2a_neo.py`

## Open questions

- The test launches the original event with variant four, a grounded player at (3712,3488), camera (3584,3328), stage map and player pose supplied. Count from the first scan containing the actor. The loader is acknowledged after visit one. On visit three $00:DA97 reserves $1818 for $33/$3B at (3712,3328). Whether or not a small slot is free, $E6D8 copies the first two 32-byte bands and selects substep two. The full-slot test reserves all 40 headers by nonzero high bytes.
- On visit four $0A03 bit two permits the map change. Both vertical words become 3328. Integer actor X,Y become 3776,3487. Selector ten at $2A:A800 writes 28 bytes to the original stage foreground, checked against the decoded map program. The first 30 visits only decrement +$34. Ground must still be set on the next visit, 35, to queue $BA. The player reaches $09DB=8 on 92, before this owner's check, with X=3632 and fraction 176. A second 30-count delay reaches zero on 122 and immediately starts a 15-count period.
- The five $E6DC calls on 137,152,167,182,197 use offsets $00,$20,$40,$60,$80. The first repeats the initial bands. Only the fifth advances action two to four. This probe fixes camera, pose setup, loader and queue acknowledgements. Live entry, rendering and actual loader duration remain open. The engine's NeoSigma class is empty. Keep both ground tests and their different zero-count behavior when adding a controller.
