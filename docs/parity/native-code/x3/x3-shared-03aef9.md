# X3 — Maoh handoff to fixed slot $0CC8, dialogue and same-visit victory

$03:AEF9 (headerless file offset $01AEF9). The actor $50 countdown ends without touching $1F36. Phase six of fixed ID one owns that signal. The distinction changes the first player visit. $00:D980 precedes $00:D98B, so the player can request $1A on the very visit that publishes victory. The primary enemy pass used by the eight Mavericks instead follows the player. Relative visit 1 here is t=895 counted from the lethal pellet on t=0 in test_x3_background_defeat. The test uses one ordinary fixed pass, player pass and active window pass per visit, then an admission of the text scheduler when active. D=$0CC8 in the owner, $1818 for the unobstructed window, $09D8 for the player and zero for the text worker. DBR=$06, M8/X8 on entry, decimal clear. All counts are CPU visits under these conditions.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D=$0CC8 | +$00 | 1 | Activity, decremented on body release. A negative value also passes the gated scan. | `02:EB11`, `00:DA3B`, `00:DA59`, `03:AFB3` |
| Fixed D=$0CC8 | +$01 | 1 | Bank-$03 phase. The body installs six. | `02:EB1B`, `03:A822` |
| Fixed D=$0CC8 | +$02 | 1 | Action. Even byte offsets through fourteen. | `02:EB1E`, `03:AEF9`, `03:AF7D`, `03:AF90`, `03:BAEE`, `03:A9C0`, `03:A9D6`, `03:A9FA` |
| Fixed D=$0CC8 | +$05 | 2 | Integer X. Move 48 pixels toward the opposite half relative to the supplied player. | `03:AF23`, `03:AF39`, `03:AF3C` |
| Fixed D=$0CC8 | +$08 | 2 | Integer Y. Starts 32 pixels above the camera. | `03:AF45`, `03:AF67`, `03:A9EE` |
| Fixed D=$0CC8 | +$0E | 1 | Previous in-range byte, tested after the next rise step. | `03:A9F2`, `03:A9F6` |
| Fixed D=$0CC8 | +$0F | 1 | Animation marker. A sign test gates landing and takeoff, while the dialogue loop also uses a zero test. | `03:AF89`, `03:BAE2`, `03:A9CF` |
| Fixed D=$0CC8 | +$11 | 1 | Orientation includes bit six. The setup masks it as part of a 16-bit word. | `03:AF1D`, `03:AF2E`, `03:AF99` |
| Fixed D=$0CC8 | +$1C | 2 | Signed vertical velocity, positive up, 256 units per pixel. | `03:AF58`, `03:A9DF` |
| Fixed D=$0CC8 | +$2B | 1 | Bit two is the accepted floor result. | `03:AF77`, `03:AF79` |
| Fixed D=$0CC8 | +$3C | 1 | Seven skipped floor checks, later 60 post-dialogue visits. | `03:AF16`, `03:AF6F`, `03:AFA6`, `03:A9B4` |
| Fixed D=$0CC8 | +$43 | 1 | Animation selector $50 saved until the dialogue gate opens. | `03:AFA2`, `03:BAF2` |
| Low WRAM | $0060 | 1 | Cooperative task status for slot offset $30. Cleared on termination before window close. | `00:E7B4`, `02:FB1C` |
| Low WRAM | $0A0E | 2 | Current mapped input. One bit in either high nibble can acknowledge a page. | `00:E972`, `00:E975` |
| Low WRAM | $0A41 | 1 | Bit six receives the inverse of the fixed orientation. | `03:AF96`, `03:AF9D` |
| Low WRAM | $1F36 | 1 | Victory publication and positive-result player gate. | `03:AFB6`, `04:81D0` |
| Low WRAM | $1F3F | 1 | Bit seven is the shared busy latch. A failed allocation alone does not clear it. | `03:BAD1`, `02:FB52` |
| Low WRAM | $1F50 | 2 | Selector and pause byte. $0001 enables an unconditional tick. | `03:BAD6`, `03:BADB`, `00:E78C`, `00:E7AB`, `00:E7B7`, `00:E7BC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA48` | Fixed ID one long-call bridge, also used at $00:DA6B. |
| `03:A82D` | `F9 AE` | `03` | `03:AEF9` | `03:A824` | Phase six, after Maoh. |
| `03:AEFE` | `0E AF` | `03` | `03:AF0E` | `03:AEFB` | Initialize. |
| `03:AF00` | `67 AF` | `03` | `03:AF67` | `03:AEFB` | Descend and land. |
| `03:AF02` | `89 AF` | `03` | `03:AF89` | `03:AEFB` | Wait for marker, then request. |
| `03:AF04` | `D1 BA` | `03` | `03:BAD1` | `03:AEFB` | Poll dialogue. |
| `03:AF06` | `B4 A9` | `03` | `03:A9B4` | `03:AEFB` | Count down. |
| `03:AF08` | `CF A9` | `03` | `03:A9CF` | `03:AEFB` | Wait for launch. |
| `03:AF0A` | `EE A9` | `03` | `03:A9EE` | `03:AEFB` | Rise. |
| `03:AF0C` | `B3 AF` | `03` | `03:AFB3` | `03:AEFB` | Publish victory. |
| `39:C234` | `02 E5` | `39` | `39:E502` | `00:E647` | Text command stream for selector $3C. The fixture counts reads without exporting its contents. |
| `02:EB22` | `28 D9 02` | encoded | `02:D928` | `02:EB21` | Release the main record. |
| `00:D97C` | `4E DA` | `00` | `00:DA4E` | `00:D97B` | Restricted fixed scan. |
| `00:D981` | `3B DA` | `00` | `00:DA3B` | `00:D980` | Ordinary fixed scan. |
| `00:D98C` | `00 80 04` | encoded | `04:8000` | `00:D98B` | Player after owner. |
| `00:DA7B` | `22 A8 03` | encoded | `03:A822` | `00:DA7A` | Dispatch by phase. |
| `03:AF0F` | `37 BB` | `03` | `03:BB37` | `03:AF0E` | Select family $4A. |
| `03:AF12` | `9D BA` | `03` | `03:BA9D` | `03:AF11` | Palette pair and state increment. |
| `03:AF65` | `04 BB` | `03` | `03:BB04` | `03:AF64` | Install $7D and submit. |
| `03:AF68` | `8E D7 02` | encoded | `02:D78E` | `03:AF67` | Integrate X and Y. |
| `03:AF74` | `F7 C0 04` | encoded | `04:C0F7` | `03:AF73` | Resolve the floor. |
| `03:AF84` | `04 BB` | `03` | `03:BB04` | `03:AF83` | Install $7E. |
| `03:AF87` | `11 BB` | `03` | `03:BB11` | `03:AF86` | Tick the falling script. |
| `03:AF8E` | `11 BB` | `03` | `03:BB11` | `03:AF8D` | Tick the landing script. |
| `03:AFAB` | `BA AF 03` | encoded | `03:AFBA` | `03:AFAA` | Request a window via $02:FCC8. |
| `03:AFB1` | `04 BB` | `03` | `03:BB04` | `03:AFB0` | Install $87. |
| `03:BAE7` | `4A B9 04` | encoded | `04:B94A` | `03:BAE6` | Conditional talk animation. |
| `03:BAEB` | `36 D6 02` | encoded | `02:D636` | `03:BAEA` | Submit to the presentation queue. |
| `03:A9B9` | `4A B9 04` | encoded | `04:B94A` | `03:A9B8` | Update the timer script. |
| `03:A9BD` | `36 D6 02` | encoded | `02:D636` | `03:A9BC` | Submit until the final decrement. |
| `03:A9CD` | `04 BB` | `03` | `03:BB04` | `03:A9CC` | Install $7F. |
| `03:A9D4` | `11 BB` | `03` | `03:BB11` | `03:A9D3` | Advance the exit animation. |
| `03:A9EC` | `04 BB` | `03` | `03:BB04` | `03:A9EB` | Select $7D again. |
| `03:A9EF` | `12 D8 02` | encoded | `02:D812` | `03:A9EE` | Subtract Y velocity only. |
| `03:A9F7` | `36 D6 02` | encoded | `02:D636` | `03:A9F6` | Refresh visible status. |
| `04:81E2` | `6C A8` | `04` | `04:A86C` | `04:81E1` | Install action $1A. |
| `00:E793` | `72 E9` | `00` | `00:E972` | `00:E792` | Check the held input. |
| `00:E7A7` | `62 81` | `00` | `00:8162` | `00:E7A6` | Wait one scheduler admission. |
| `00:E7C3` | `5A 81` | `00` | `00:815A` | `00:E7C2` | Retire the task. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:EB08

Last visit of the main body, D=$0D18.

```asm
; Source    M   X   Instruction       Interpretation
02:EB08   8   8   DEC $39           ; One becomes zero on t=894.
02:EB0A   8   8   BNE $02:EB25
02:EB0C   8   8   LDA #$01
02:EB0E   8   8   STA $1FD3
02:EB11   8   8   DEC $0CC8         ; The previous fixed header is decremented. Zero becomes $FF, one becomes zero, two becomes one.
02:EB14   8   8   LDA #$01
02:EB16   8   8   STA $0CD2         ; Set fixed ID one, phase six and action zero.
02:EB19   8   8   LDA #$06
02:EB1B   8   8   STA $0CC9
02:EB1E   8   8   STZ $0CCA
02:EB21   8   8   JML $02D928       ; Release the main record. The fixed pass has already run in the usual order.
```

### 00:D976

Gate the early owner pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D976   8   8   LDX $1F27         ; Nonzero selects the restricted scan. A negative header can still update.
00:D979   8   8   BEQ $00:D980
00:D97B   8   8   JSR $DA4E
00:D97E   8   8   BRA $00:D983
```

### 00:D980

Early owner and player in order.

```asm
; Source    M   X   Instruction       Interpretation
00:D980   8   8   JSR $DA3B         ; The ordinary scan runs with $1F27 zero.
00:D983   8   8   STZ $0CF4
00:D986   8   8   LDX $1F24         ; Do not skip the player when $1F24 is zero.
00:D989   8   8   BNE $00:D98F
00:D98B   8   8   JSL $048000       ; The active player sees the newly incremented $1F36 in this call.
```

### 00:DA3B

Ordinary fixed owner.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3B   8   8   LDA $0CC8
00:DA3E   8   8   BEQ $00:DA4D      ; An old value of one before the Maoh decrement blocks the entire route.
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; Replace D with $0CC8.
00:DA44   8   8   LDA $0A
00:DA46   8   8   ASL A
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; ID one becomes X=2.
00:DA4B   8   8   SEP #$30
00:DA4D   8   8   RTS
```

### 00:DA4E

Restricted fixed owner.

```asm
; Source    M   X   Instruction       Interpretation
00:DA4E   8   8   LDA $0CC8
00:DA51   8   8   BEQ $00:DA4D
00:DA53   8   8   PEA $0CC8
00:DA56   8   8   PLD
00:DA57   8   8   LDA $00
00:DA59   8   8   BMI $00:DA67      ; Negative still enters the ID table. Positive may at most resubmit.
00:DA5B   8   8   LDA $0CD3
00:DA5E   8   8   BIT #$04
00:DA60   8   8   BNE $00:DA66
00:DA62   8   8   JSL $02D636       ; This does not dispatch the owner logic.
00:DA66   8   8   RTS
```

### 00:DA67

Negative header in the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DA67   8   8   LDA $0A           ; Use the same bank-zero word table as the ordinary entry.
00:DA69   8   8   ASL A
00:DA6A   8   8   TAX
00:DA6B   8   8   JSR ($DA71,X)
00:DA6E   8   8   SEP #$30
00:DA70   8   8   RTS
```

### 00:DA7A

Fixed ID one.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7A   8   8   JSL $03A822       ; The JSL enters the owner bank and leaves D on the record.
00:DA7E   8   8   RTS
```

### 03:A822

Bank-$03 phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; The unscaled byte six selects the fourth word.
03:A824   8   8   JMP ($A827,X)
```

### 03:AEF9

Phase six action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:AEF9   8   8   LDX $02           ; Eight even displacements from zero through $0E, with a shared wait and departure tail.
03:AEFB   8   8   JMP ($AEFE,X)
```

### 03:AF0E

Visit 1, choose the landing column.

```asm
; Source    M   X   Instruction       Interpretation
03:AF0E   8   8   JSR $BB37         ; Select group $4A and transfer base $D6A8.
03:AF11   8   8   JSR $BA9D         ; Load the pair described in x3-shared-03ba9d. This also advances the action to two.
03:AF14   8   8   LDA #$07
03:AF16   8   8   STA $3C           ; Skip floor testing for seven movement passes.
03:AF18   8   8   REP #$20
03:AF1A  16   8   LDA #$0040
03:AF1D  16   8   TRB $11           ; The mask acts on a word at +$11. The high byte is unchanged.
03:AF1F  16   8   LDA $09DD
03:AF22  16   8   SEC
03:AF23  16   8   SBC $1E5D
03:AF26  16   8   CMP #$0080
03:AF29  16   8   BMI $03:AF35      ; BMI uses N after the compare. In the tested window X below camera+128 goes to the other side.
03:AF2B  16   8   LDA #$0040
03:AF2E  16   8   TSB $11           ; For the right half set the orientation bit and choose player X minus 48.
03:AF30  16   8   LDA #$FFD0
03:AF33  16   8   BRA $03:AF38
```

### 03:AF35

Visit 1, left half and common coordinate stores.

```asm
; Source    M   X   Instruction       Interpretation
03:AF35  16   8   LDA #$0030        ; Choose player X plus 48.
03:AF38  16   8   CLC
03:AF39  16   8   ADC $09DD
03:AF3C  16   8   STA $05           ; Write only integer X. The fixture has zero fractions.
03:AF3E  16   8   LDA $1E60
03:AF41  16   8   CLC
03:AF42  16   8   ADC #$FFE0
03:AF45  16   8   STA $08           ; Write integer Y at camera top minus 32. At top 256 the first origin is 224.
03:AF47  16   8   BRA $03:AF51
```

### 03:AF51

Visit 1, finish initialization.

```asm
; Source    M   X   Instruction       Interpretation
03:AF51  16   8   REP #$20
03:AF53  16   8   STZ $1A           ; No horizontal velocity.
03:AF55  16   8   LDA #$F55A
03:AF58  16   8   STA $1C           ; Store -2726 in 8.8. The motion service subtracts this word from the Y coordinate.
03:AF5A  16   8   SEP #$20
03:AF5C   8   8   LDA #$10
03:AF5E   8   8   JSL $01802B
03:AF62   8   8   LDA #$7D
03:AF64   8   8   JMP $BB04         ; Selector $7D installs image 60, duration $FF and marker $80.
```

### 03:AF67

Visits 2..8.

```asm
; Source    M   X   Instruction       Interpretation
03:AF67   8   8   JSL $02D78E       ; Move on every visit, before checking the gate.
03:AF6B   8   8   LDA $3C
03:AF6D   8   8   BEQ $03:AF73
03:AF6F   8   8   DEC $3C           ; The visit that decrements to zero still skips floor testing.
03:AF71   8   8   BRA $03:AF86
```

### 03:AF73

Visits 9..15.

```asm
; Source    M   X   Instruction       Interpretation
03:AF73   8   8   JSL $04C0F7       ; Sample the actual stage-zero foreground.
03:AF77   8   8   LDA $2B
03:AF79   8   8   BIT #$04          ; Bit two first appears on visit 15. The corrected position is 375+20/256.
03:AF7B   8   8   BEQ $03:AF86
03:AF7D   8   8   INC $02
03:AF7F   8   8   INC $02
03:AF81   8   8   LDA #$7E
03:AF83   8   8   JMP $BB04         ; Install $7E without a preliminary tick.
```

### 03:AF86

Still falling.

```asm
; Source    M   X   Instruction       Interpretation
03:AF86   8   8   JMP $BB11         ; Tick and refresh before submission.
```

### 03:AF89

Visits 16..23.

```asm
; Source    M   X   Instruction       Interpretation
03:AF89   8   8   LDA $0F           ; The test precedes the tick. The first negative marker after landing is written at 22 and observed at 23.
03:AF8B   8   8   BMI $03:AF90
03:AF8D   8   8   JMP $BB11
```

### 03:AF90

Visit 23, one request.

```asm
; Source    M   X   Instruction       Interpretation
03:AF90   8   8   INC $02           ; Advance to six before testing capacity.
03:AF92   8   8   INC $02
03:AF94   8   8   LDA #$40
03:AF96   8   8   TRB $0A41         ; Clear player bit six, then insert the complement of the owner orientation.
03:AF99   8   8   AND $11
03:AF9B   8   8   EOR #$40
03:AF9D   8   8   TSB $0A41
03:AFA0   8   8   LDA #$50
03:AFA2   8   8   STA $43           ; Save selector $50 for the eventual end of the wait.
03:AFA4   8   8   LDA #$3C
03:AFA6   8   8   STA $3C           ; Hold 60 until the wait is over.
03:AFA8   8   8   LDA #$3C
03:AFAA   8   8   JSL $03AFBA       ; The request uses selector $3C, center (128,48) and half-extents (96,32).
03:AFAE   8   8   LDA #$87
03:AFB0   8   8   JMP $BB04         ; Install selector $87 regardless of the allocation result.
```

### 03:BAD1

Dialogue wait while $1F3F is negative.

```asm
; Source    M   X   Instruction       Interpretation
03:BAD1   8   8   LDA $1F3F
03:BAD4   8   8   BPL $03:BAEE      ; The global sign alone gates the wait, including on an earlier allocation failure.
03:BAD6   8   8   LDA $1F51
03:BAD9   8   8   BNE $03:BAE2
03:BADB   8   8   LDA $1F50
03:BADE   8   8   CMP #$01
03:BAE0   8   8   BEQ $03:BAE6      ; Tick unconditionally when $1F51=0 and $1F50=1.
03:BAE2   8   8   LDA $0F
03:BAE4   8   8   BEQ $03:BAEA      ; Otherwise tick only for a nonzero marker. The test exercises $00 and $80.
03:BAE6   8   8   JSL $04B94A
03:BAEA   8   8   JML $02D636       ; Submit even when the animation is held.
```

### 03:BAEE

First visit with a clear sign.

```asm
; Source    M   X   Instruction       Interpretation
03:BAEE   8   8   INC $02           ; Advance to eight and select the saved script. The countdown has yet to start.
03:BAF0   8   8   INC $02
03:BAF2   8   8   LDA $43
03:BAF4   8   8   BRA $03:BB04
```

### 03:A9B4

Wait 60 visits.

```asm
; Source    M   X   Instruction       Interpretation
03:A9B4   8   8   DEC $3C           ; Decrement before testing, ticking and posting only for the first 59.
03:A9B6   8   8   BEQ $03:A9C0
03:A9B8   8   8   JSL $04B94A
03:A9BC   8   8   JML $02D636
```

### 03:A9C0

Countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:A9C0   8   8   INC $02           ; Start departure script $7F and advance the action to ten.
03:A9C2   8   8   INC $02
03:A9C4   8   8   LDA #$11
03:A9C6   8   8   JSL $01802B
03:A9CA   8   8   LDA #$7F
03:A9CC   8   8   JMP $BB04
```

### 03:A9CF

Departure marker.

```asm
; Source    M   X   Instruction       Interpretation
03:A9CF   8   8   LDA $0F           ; Again test the prior marker. Seven script ticks precede the successful test.
03:A9D1   8   8   BMI $03:A9D6
03:A9D3   8   8   JMP $BB11
```

### 03:A9D6

Departure launch.

```asm
; Source    M   X   Instruction       Interpretation
03:A9D6   8   8   INC $02
03:A9D8   8   8   INC $02
03:A9DA   8   8   REP #$20
03:A9DC  16   8   LDA #$0AA6
03:A9DF  16   8   STA $1C           ; Store +2726. The next update starts moving upward.
03:A9E1  16   8   SEP #$20
03:A9E3   8   8   LDA #$10
03:A9E5   8   8   JSL $01802B
03:A9E9   8   8   LDA #$7D
03:A9EB   8   8   JMP $BB04         ; Re-select $7D. The rise uses the selected image without ticking.
```

### 03:A9EE

Rise for sixteen movement visits.

```asm
; Source    M   X   Instruction       Interpretation
03:A9EE   8   8   JSL $02D812       ; Subtract velocity before checking the old visible byte.
03:A9F2   8   8   LDA $0E
03:A9F4   8   8   BEQ $03:A9FA
03:A9F6   8   8   JML $02D636       ; At Y=215, above the camera minus 32, submission clears +$0E.
```

### 03:A9FA

One last movement has reached Y=204.

```asm
; Source    M   X   Instruction       Interpretation
03:A9FA   8   8   INC $02           ; Select the release action now and return without submitting.
03:A9FC   8   8   INC $02
03:A9FE   8   8   RTL
```

### 03:AFB3

Release and signal.

```asm
; Source    M   X   Instruction       Interpretation
03:AFB3   8   8   STZ $0CC8         ; Clear the fixed header then increment the result with the player yet to run.
03:AFB6   8   8   INC $1F36
03:AFB9   8   8   RTL
```

### 04:81D0

Player entry with the newly positive result.

```asm
; Source    M   X   Instruction       Interpretation
04:81D0   8   8   LDA $1F36
04:81D3   8   8   BEQ $04:81E4
04:81D5   8   8   BMI $04:81E4      ; Zero and negative select different paths.
04:81D7   8   8   LDA $02
04:81D9   8   8   CMP #$1A
04:81DB   8   8   BEQ $04:81E4      ; A player already in $1A continues through the ordinary action table.
04:81DD   8   8   LDA $27
04:81DF   8   8   BEQ $04:81E4
04:81E1   8   8   JMP $A86C         ; A living player enters $1A, step zero. The next visit executes $04:9D12.
```

### 02:FB1C

Window offset two.

```asm
; Source    M   X   Instruction       Interpretation
02:FB1C   8   8   LDA $0060         ; One effect pass after task retirement change offset to four. No closing decrement yet.
02:FB1F   8   8   BNE $02:FB25
02:FB21   8   8   LDA #$04
02:FB23   8   8   STA $02
02:FB25   8   8   RTL
```

### 02:FB47

Window offset four, first single-extent change and free queue.

```asm
; Source    M   X   Instruction       Interpretation
02:FB47   8   8   LDA $1F38         ; A nonzero transfer budget can extend the wait.
02:FB4A   8   8   BNE $02:FB9C
02:FB4C   8   8   LDA #$06
02:FB4E   8   8   STA $02
02:FB50   8   8   LDA #$80
02:FB52   8   8   TRB $1F3F         ; Clear the flag tested by $03:BAD1. The fixed pass ran earlier in the same visit.
02:FB55   8   8   LDA #$09
02:FB57   8   8   STA $2105
02:FB5A   8   8   LDA #$04
02:FB5C   8   8   TSB $00A3
02:FB5F   8   8   JSR $FD10
02:FB62   8   8   BEQ $02:FB92      ; The tested ordinary window proceeds through the non-continuation path.
```

### 02:FB8A

Ordinary-window count release.

```asm
; Source    M   X   Instruction       Interpretation
02:FB8A   8   8   LDA $1FAE
02:FB8D   8   8   ORA $1FB5
02:FB90   8   8   BEQ $02:FB98      ; Stage zero with checkpoint zero skips both decrements.
02:FB92   8   8   DEC $1F4F         ; At checkpoints one and two both counts return from $80 to $7F under the same seeded conditions.
02:FB95   8   8   DEC $1F45
02:FB98   8   8   RTL
```

### 00:E78C

One of four confirmation commands.

```asm
; Source    M   X   Instruction       Interpretation
00:E78C   8   8   INC $1F51         ; Hold the actor animation unless its previous marker is nonzero.
00:E78F   8   8   JSR $8162
00:E792   8   8   JSR $E972         ; Poll current mapped inputs after yielding. This command has no fixed timeout.
00:E795   8   8   BNE $00:E7AB
00:E797   8   8   LDA $09CC
00:E79A   8   8   AND #$10
00:E79C   8   8   BEQ $00:E7A3
00:E79E   8   8   JSR $E930
00:E7A1   8   8   BRA $00:E7A6
```

### 00:E7A3

Cursor alternatives rejoin at the yield.

```asm
; Source    M   X   Instruction       Interpretation
00:E7A3   8   8   JSR $E92A         ; With no input the task returns to the same test on the next admission.
00:E7A6   8   8   JSR $8162
00:E7A9   8   8   BRA $00:E792
```

### 00:E7AB

Resume on input.

```asm
; Source    M   X   Instruction       Interpretation
00:E7AB   8   8   STZ $1F51         ; Release the pause before reading the next command.
00:E7AE   8   8   JSR $E92A
00:E7B1   8   8   JMP $E66F
```

### 00:E7B4

Text terminator.

```asm
; Source    M   X   Instruction       Interpretation
00:E7B4   8   8   STZ $0060         ; Clear the task and leave $1F50/$1F51 at zero/one.
00:E7B7   8   8   STZ $1F50
00:E7BA   8   8   LDA #$01
00:E7BC   8   8   STA $1F51
00:E7BF   8   8   STZ $1F5E
00:E7C2   8   8   JMP $815A
```

### 00:E972

Held input test.

```asm
; Source    M   X   Instruction       Interpretation
00:E972   8   8   LDA $0A0E         ; OR both bytes of the current mapped input and mask the high nibble. A new-press byte alone does not advance the prompt.
00:E975   8   8   ORA $0A0F
00:E978   8   8   AND #$F0
00:E97A   8   8   RTS
```

### 00:E63E

Text directory reader.

```asm
; Source    M   X   Instruction       Interpretation
00:E63E   8   8   LDA $1F46         ; Selector $3C doubles to $78 and loads the word at $39:C234. The reader uses bank $39.
00:E641   8   8   AND #$7F
00:E643   8   8   ASL A
00:E644   8   8   TAX
00:E645   8   8   REP #$20
00:E647  16   8   LDA $39C1BC,X
00:E64B  16   8   STA $68
```

## Sources

- `docs/parity/native-code/x3/x3-actor-50.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-shared-03afba.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/bosses/X3.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs`

## Open questions

- Regression. test_x3_maoh_exit.py continues the t=894 snapshot from test_x3_background_defeat. The fixed slot is $FF,6,0 with ID one. The fixture supplies a held player at (6816,375), camera (6784,256), original stage-zero foreground, $1FB3=0 and $1FB5=0. At the handoff occupied effect slots are replaced by an empty pool, the earlier palette task is marked retired, and old lists are treated as consumed. From there the copied scheduler queue service $7E:2239 drains the two short lists before each pass. No graphics or dialogue content is exported.
- Geometry. At relative X 32 and 127 the owner takes the plus-48 side and clears its bit six. At 128 and 224 it takes minus 48 and sets the bit. All four reach floor 375+20/256 on visit 15, with initial fraction zero. Landing images 61,61,66,65,64,63,62,0 cover visits 15..22. Visit 23 requests the window. The orientation mirror is checked before the player pass in the boundary cases.
- Task. Count a grant to slot offset $30 after the pass that posts it, using the real scheduler stack at $01FF. Keep the actor context on $013F and admit it before each subsequent grant, with the fixed owner preceding the player and the effect scan later. Supply mapped $0A0E=$80 at every grant. The controller initializes on visits 23..25, posts at 122 and the task ends after 234 admissions on 355. The four confirmation commands and 190 stream reads end at $39:E5C0 exclusive. In the separate task control, holding only after 240 admissions gives 424 in total. With the held bit clear and only the new-press bit set, admission 193 still waits at the first confirmation.
- Release. The window observes completion on 356 and releases its sign on 389. On 390 the fixed owner resumes before the window retires. Departure starts at 450, launch at 458 and the final two heights are 215 and 204. At 475, or t=1369 from the lethal hit, the owner signals and the live player selects action $1A before the stage check selects $D2=8 and timer 480. The next player visit executes $04:9D12 with the supplied ground bit. Stage zero with checkpoint zero retains $80 in both scene counts. The closing-branch controls with checkpoint one or two decrement them to $7F.
- Capacity. The separate final-countdown fixture fills all 40 effect headers, omits their dispatch and frees the first header immediately after the failed request on visit 23. With a clear busy sign the control resumes on 24 and selects victory on 109, equivalent to t=1003 for the same starting countdown. No retry occurs. A pre-existing negative sign instead blocks this exit until another writer clears it. Reaching a full pool by ordinary gameplay is unconfirmed.
- XSharp. docs/bosses/X3.md identifies Maoh but the reviewed X3 boss module has no Maoh registration. OnBossDefeated and BeginBossVictory are too early at main-body retirement for this scenario. The owner first needs the fixed record, independent capacity and the global wait. The capsule window geometry constants 88 by 48 differ from this request of 96 by 32. Its generic camera-independent lifetime also cannot decide when the fixed slot should signal. Compare a real stage route, checkpoint, selected input and queue pressure before assigning a display duration.
