# X3 — Window state restoration, the skipped mask save and both station exits

$04:8CD4 (headerless file offset $020CD4). The long call replays twelve bytes from $7F:CD40..CD4B into low WRAM. It writes two ports immediately, $212E then $212B. With byte A and DBR=$06, D can remain on either caller’s object. No flag is tested. RTL leaves A equal to $7F:CD48 with N and Z from that last load. C, V, B, X, Y, D and DBR survive. The full save starts at $04:8C7F. Entering at $04:8C86 skips the main-screen mask, leaving the older $7F:CD4B intact. Dialogue saves $00C1 separately at allocation. The station saves and restores once for the selector and, on deployment, again for the beam.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM $7F:CD40 | +$00 | 1 | Low WRAM $00C8, WOBJSEL. | `04:8C89`, `04:8CD8` |
| WRAM $7F:CD40 | +$01 | 1 | Low WRAM $00C5, W12SEL. | `04:8C90`, `04:8CDF` |
| WRAM $7F:CD40 | +$02 | 1 | Low WRAM $1FA9, TMW. | `04:8CA5`, `04:8D1E` |
| WRAM $7F:CD40 | +$03 | 1 | Low WRAM $00C9, CGWSEL. | `04:8CAC`, `04:8CED` |
| WRAM $7F:CD40 | +$04 | 1 | Low WRAM $00CA, CGADSUB. | `04:8CB3`, `04:8CF4` |
| WRAM $7F:CD40 | +$05 | 1 | Low WRAM $00CB, first fixed-color component. | `04:8CBA`, `04:8CFB` |
| WRAM $7F:CD40 | +$06 | 1 | Low WRAM $00CC, second fixed-color component. | `04:8CC1`, `04:8D02` |
| WRAM $7F:CD40 | +$07 | 1 | Low WRAM $00CD, third fixed-color component. | `04:8CC8`, `04:8D09` |
| WRAM $7F:CD40 | +$08 | 1 | Low WRAM $1FAC, WOBJLOG. | `04:8CCF`, `04:8D28` |
| WRAM $7F:CD40 | +$09 | 1 | Low WRAM $00C2, TS. | `04:8C9E`, `04:8D17` |
| WRAM $7F:CD40 | +$0A | 1 | Low WRAM $00C6, W34SEL. | `04:8C97`, `04:8CE6` |
| WRAM $7F:CD40 | +$0B | 1 | Low WRAM $00C1, TM. | `04:8C82`, `04:8D10` |
| PPU | $212E | 1 | Main-screen window layers, written immediately after the mirror. | `04:8D21` |
| PPU | $212B | 1 | Window logic for objects and color, written last. | `04:8D2B` |
| Station D | +$35 | 1 | Selector closing tests the postdecrement for zero. Beam closing tests the old sign. | `03:D91E`, `03:DA7B`, `03:DA98` |
| Low WRAM | $1F5F | 1 | Bit 2 requests continuation. Bit 3 tracks reuse. | `02:FD10`, `02:FBCF`, `02:FBD6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:FA5F` | `86 8C 04` | encoded | `04:8C86` | `02:FA5E` | Partial save after the dialogue factory. |
| `03:B88A` | `86 8C 04` | encoded | `04:8C86` | `03:B889` | Partial save with word indexes. |
| `02:FBC0` | `D4 8C 04` | encoded | `04:8CD4` | `02:FBBF` | Final dialogue restore. |
| `03:D826` | `7F 8C 04` | encoded | `04:8C7F` | `03:D825` | Save for selection. |
| `03:D927` | `D4 8C 04` | encoded | `04:8CD4` | `03:D926` | Restore for selection. |
| `03:D97A` | `7F 8C 04` | encoded | `04:8C7F` | `03:D979` | Save for deployment. |
| `03:DA88` | `D4 8C 04` | encoded | `04:8CD4` | `03:DA87` | Restore for deployment. |
| `02:FB9E` | `10 FD` | `02` | `02:FD10` | `02:FB9D` | First continuation test. |
| `02:FBC4` | `10 FD` | `02` | `02:FD10` | `02:FBC3` | Second continuation test. |
| `03:D740` | `21 D8` | `03` | `03:D821` | `03:D739` | Selector setup. |
| `03:D746` | `1E D9` | `03` | `03:D91E` | `03:D739` | Selector close. |
| `03:D74C` | `79 D9` | `03` | `03:D979` | `03:D739` | Deployment setup. |
| `03:D75A` | `7B DA` | `03` | `03:DA7B` | `03:D739` | Deployment close. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8C7F

Full save begins seven bytes before the partial entry.

```asm
; Source    M   X   Instruction       Interpretation
04:8C7F   8   8   LDA $00C1         ; Read the current main-screen enable shadow.
04:8C82   8   8   STA $7FCD4B       ; Keep it in the last snapshot byte.
```

### 04:8C86

Shared suffix. Both entries expect byte A and have no index operands.

```asm
; Source    M   X   Instruction       Interpretation
04:8C86   8   8   LDA $00C8
04:8C89   8   8   STA $7FCD40       ; OBJ and color window selection.
04:8C8D   8   8   LDA $00C5
04:8C90   8   8   STA $7FCD41       ; BG1 and BG2 window selection.
04:8C94   8   8   LDA $00C6
04:8C97   8   8   STA $7FCD4A       ; BG3 and BG4 selection uses the nonadjacent slot +$0A.
04:8C9B   8   8   LDA $00C2
04:8C9E   8   8   STA $7FCD49       ; Subscreen enable occupies +$09.
04:8CA2   8   8   LDA $1FA9
04:8CA5   8   8   STA $7FCD42       ; Save the $212E shadow.
04:8CA9   8   8   LDA $00C9
04:8CAC   8   8   STA $7FCD43       ; Color source and window control.
04:8CB0   8   8   LDA $00CA
04:8CB3   8   8   STA $7FCD44       ; Color operator and layer selection.
04:8CB7   8   8   LDA $00CB
04:8CBA   8   8   STA $7FCD45       ; First fixed-color component.
04:8CBE   8   8   LDA $00CC
04:8CC1   8   8   STA $7FCD46       ; Second component.
04:8CC5   8   8   LDA $00CD
04:8CC8   8   8   STA $7FCD47       ; Third component.
04:8CCC   8   8   LDA $1FAC
04:8CCF   8   8   STA $7FCD48       ; Save the $212B shadow last.
04:8CD3   8   8   RTL               ; Return with A=$1FAC and N/Z from that byte.
```

### 04:8CD4

Restoration is unconditional. The order differs from both the save order and increasing snapshot offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:8CD4   8   8   LDA $7FCD40
04:8CD8   8   8   STA $00C8         ; Restore OBJ and color window selection.
04:8CDB   8   8   LDA $7FCD41
04:8CDF   8   8   STA $00C5         ; Restore BG1 and BG2 selection.
04:8CE2   8   8   LDA $7FCD4A
04:8CE6   8   8   STA $00C6         ; Restore BG3 and BG4. The adjacent $00C7 is not part of the snapshot.
04:8CE9   8   8   LDA $7FCD43
04:8CED   8   8   STA $00C9         ; Restore the color-window control shadow.
04:8CF0   8   8   LDA $7FCD44
04:8CF4   8   8   STA $00CA         ; Restore the color operator shadow.
04:8CF7   8   8   LDA $7FCD45
04:8CFB   8   8   STA $00CB         ; First component.
04:8CFE   8   8   LDA $7FCD46
04:8D02   8   8   STA $00CC         ; Second component.
04:8D05   8   8   LDA $7FCD47
04:8D09   8   8   STA $00CD         ; Third component.
04:8D0C   8   8   LDA $7FCD4B
04:8D10   8   8   STA $00C1         ; Restore the main mask even when $8C86 skipped its save.
04:8D13   8   8   LDA $7FCD49
04:8D17   8   8   STA $00C2         ; Restore the subscreen mask from +$09.
04:8D1A   8   8   LDA $7FCD42
04:8D1E   8   8   STA $1FA9         ; Restore the low WRAM mirror of TMW.
04:8D21   8   8   STA $212E         ; Immediate hardware write to TMW.
04:8D24   8   8   LDA $7FCD48       ; This final load determines the return flags N and Z.
04:8D28   8   8   STA $1FAC         ; Restore the mirror of WOBJLOG.
04:8D2B   8   8   STA $212B         ; Immediate hardware write to WOBJLOG.
04:8D2E   8   8   RTL               ; The return does not transfer the other ten shadow bytes to the PPU.
```

### 02:FCD9

The admitted dialogue record precedes the partial save.

```asm
; Source    M   X   Instruction       Interpretation
02:FCD9   8  16   LDA $00C1
02:FCDC   8  16   STA $7FCD4B       ; Preserve $C1 here before clearing BG3.
02:FCE0   8  16   LDA #$04
02:FCE2   8  16   TRB $00C1         ; Remove bit 2 in the live byte only.
```

### 02:FA59

Dialogue window setup avoids overwriting that earlier mask.

```asm
; Source    M   X   Instruction       Interpretation
02:FA59   8   8   LDA #$01
02:FA5B   8   8   STA $2105
02:FA5E   8   8   JSL $048C86       ; Save the other eleven bytes.
02:FA62   8   8   LDA #$04
02:FA64   8   8   TSB $00C1         ; Enable BG3 again.
02:FA67   8   8   LDA #$22
02:FA69   8   8   STA $00C5
02:FA6C   8   8   STZ $00C6
02:FA6F   8   8   LDA #$02
02:FA71   8   8   STA $00C8
02:FA74   8   8   STZ $212A         ; WBGLOG is zeroed. Neither this port nor its mirror is part of the twelve-byte restore.
02:FA77   8   8   STZ $1FAB
02:FA7A   8   8   STZ $212B         ; Clear WOBJLOG and then its saved mirror in low WRAM.
02:FA7D   8   8   STZ $1FAC
02:FA80   8   8   LDA #$13
02:FA82   8   8   STA $212E         ; The active window uses TMW=$13.
02:FA85   8   8   STA $1FA9
```

### 03:B877

Another partial-save caller uses 16-bit indexes at the JSL.

```asm
; Source    M   X   Instruction       Interpretation
03:B877   8   8   REP #$30          ; REP establishes word registers for the block move.
03:B879  16  16   PHB
03:B87A  16  16   LDX #$B557
03:B87D  16  16   LDY #$08D1
03:B880  16  16   LDA #$0006
03:B883  16  16   MVN $06,$00       ; Move seven control bytes.
03:B886  16  16   PLB
03:B887  16  16   SEP #$20          ; Narrow A only.
03:B889   8  16   JSL $048C86       ; The suffix has no index-dependent instructions. The incoming X width is immaterial.
03:B88D   8  16   INC $03
03:B88F   8  16   INC $03
03:B891   8  16   LDA #$13
03:B893   8  16   STA $00C1         ; Write $13 after the partial save.
03:B896   8  16   STZ $00C2
03:B899   8  16   STZ $212E
03:B89C   8  16   STZ $212F
```

### 02:FB9D

Small-record cleanup differentiates final and continuing messages.

```asm
; Source    M   X   Instruction       Interpretation
02:FB9D   8   8   JSR $FD10
02:FBA0   8   8   BEQ $02:FBC3      ; Original bit 2 set skips palette and window restoration.
02:FBA2   8   8   LDA #$04
02:FBA4   8   8   TRB $00C1
02:FBA7   8   8   STZ $1F2C
02:FBAA   8   8   REP #$30
02:FBAC  16  16   PHB
02:FBAD  16  16   LDX #$BC00
02:FBB0  16  16   LDY #$0300
02:FBB3  16  16   LDA #$001F
02:FBB6  16  16   MVN $7F,$00       ; Return the palette backup separately.
02:FBB9  16  16   PLB
02:FBBA  16  16   SEP #$30
02:FBBC   8   8   INC $00A1
02:FBBF   8   8   JSL $048CD4       ; Replay the snapshot on the noncontinuation path.
02:FBC3   8   8   JSR $FD10         ; Recheck the gate after the call.
02:FBC6   8   8   BEQ $02:FBD4
02:FBC8   8   8   LDA #$04
02:FBCA   8   8   TRB $00C1         ; Even if the saved $C1 included bit 2, the ordinary final path now removes it.
02:FBCD   8   8   LDA #$0C
02:FBCF   8   8   TRB $1F5F         ; Clear bits 2 and 3 before releasing the record.
02:FBD2   8   8   BRA $02:FBD9
```

### 02:FBD4

Continuation path.

```asm
; Source    M   X   Instruction       Interpretation
02:FBD4   8   8   LDA #$08
02:FBD6   8   8   TSB $1F5F         ; Mark reuse without reloading the scene.
02:FBD9   8   8   JML $02D928       ; Both paths release the small record.
```

### 02:FD10

Inverted continuation test.

```asm
; Source    M   X   Instruction       Interpretation
02:FD10   8   8   LDA $1F5F
02:FD13   8   8   EOR #$04          ; Invert only bit 2.
02:FD15   8   8   BIT #$04          ; Z=1 means the original bit was set.
02:FD17   8   8   RTS
```

### 03:D737

Station dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:D737   8   8   LDX $02           ; Select one of the program-bank words with the byte at +$02.
03:D739   8   8   JMP ($D73C,X)
```

### 03:D821

Station state four starts the selector.

```asm
; Source    M   X   Instruction       Interpretation
03:D821   8   8   INC $02
03:D823   8   8   INC $02
03:D825   8   8   JSL $048C7F       ; Full save before changing the window.
03:D829   8   8   JSR $DB5E         ; Reset the boundary buffer separately.
```

### 03:D91E

Selector closing at action $0A.

```asm
; Source    M   X   Instruction       Interpretation
03:D91E   8   8   DEC $35           ; The original 52-count delay expires when the decrement produces zero.
03:D920   8   8   BNE $03:D930      ; Any other value delays the restore.
03:D922   8   8   LDA $03
03:D924   8   8   STA $02           ; Publish $0C for cancel or $10 for deployment.
03:D926   8   8   JSL $048CD4       ; Restore before the boundary reset and before the selected action runs.
03:D92A   8   8   JSR $DB5E
03:D92D   8   8   JMP $DAA4
```

### 03:D930

Nonterminal close.

```asm
; Source    M   X   Instruction       Interpretation
03:D930   8   8   INC $36           ; Narrow the selector window without replaying the snapshot.
03:D932   8   8   DEC $37
03:D934   8   8   JMP $D890
```

### 03:D979

Action $10 starts the beam after the first restore.

```asm
; Source    M   X   Instruction       Interpretation
03:D979   8   8   JSL $048C7F       ; Take a fresh full snapshot.
03:D97D   8   8   JSR $DB11         ; Install the beam setup after saving.
03:D980   8   8   INC $08D1
```

### 03:DA7B

Final station action $1E waits for a negative timer byte.

```asm
; Source    M   X   Instruction       Interpretation
03:DA7B   8   8   LDA $35
03:DA7D   8   8   BPL $03:DA98      ; Zero still follows the nonnegative branch.
03:DA7F   8   8   LDA #$80
03:DA81   8   8   TRB $1F3F         ; Clear the shared busy sign.
03:DA84   8   8   STZ $08D1         ; Clear the control byte.
03:DA87   8   8   JSL $048CD4       ; Second restore on a deployment.
03:DA8B   8   8   LDA #$0E
03:DA8D   8   8   STA $02           ; Enter the release wait at $0E.
03:DA8F   8   8   JSL $04D169
03:DA93   8   8   JSR $DAA8         ; Restore a separate camera bound after the window state.
03:DA96   8   8   BRA $03:DAA4
```

### 03:DA98

Nonnegative timer, then the submission tail.

```asm
; Source    M   X   Instruction       Interpretation
03:DA98   8   8   DEC $35           ; Decrement only after the sign check, so a zero here becomes $FF.
03:DA9A   8   8   INC $38           ; Move the two edges toward one another.
03:DA9C   8   8   DEC $39
03:DA9E   8   8   JSR $DB86
03:DAA1   8   8   JSR $DB75
03:DAA4   8   8   JML $02D611       ; Submit the station on either path.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-event-1e.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`
- `XSharp.Tests/RideArmorStationTests.cs`

## Open questions

- Regression. Save distinct bytes through $8C7F, change $C1 and run $8C86. The prior $CD4B must survive. Run $8CD4 and verify all twelve destinations plus $212E and $212B in order. Test dialogue cleanup twice with the snapshot’s TM bit 2 set, once with $1F5F bit 2 clear and once with it set.
- RideArmorStation.Window models an overlay and X3CapsuleDialogueWindowControl exposes RestorePreviousScene on the noncontinuation path. Neither interface alone establishes a shared twelve-byte lifetime. The native save area is a single buffer with no local nesting protection. A live overlap and the scanline when NMI publishes each other shadow are unverified.
