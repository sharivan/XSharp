# X3 — Blast Hornet admission, wing allocation and the final refill interval

$39:9C96 (headerless file offset $1C9C96). The ordinary and rematch records both start a 335-visit opening after the wait for $0040. The rematch adds eight pending visits under the measured grant schedule. On a successful wing allocation, X remains 16-bit through placement and pose selection. The path that finds no free slot reaches the same instructions with byte indexes. Entry D=$0D18 here, DBR=$06, M8/X8 at the initial dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Global WRAM | $1F54 | 3 | Public swarm state reset on admission. | `39:9C96`, `39:9C99`, `39:9C9C`, `39:9D21` |
| Global WRAM | $1F39 | 1 | Command enable byte. | `39:9CAB`, `39:9DE9` |
| Global WRAM | $1F18 | 1 | Rematch setup selector four. | `39:9CBF` |
| Global WRAM | $0040 | 1 | Busy flag for resource slot $10. | `39:9CC7` |
| Global WRAM | $1F1F | 2 | Boss HP owner. | `39:9D14` |
| Global WRAM | $1F57 | 1 | Published damage row. | `39:9CD2` |
| Wing X | +$1E | 2 | Parent actor link. | `39:A268` |
| Body | +$02 | 1 | Mode-zero action index. | `39:9C74`, `39:9CA3`, `39:9D1F`, `39:9DD5` |
| Body | +$03 | 1 | Entry table offset. | `39:9D24`, `39:9D30`, `39:9D5B`, `39:9D74`, `39:9D8C`, `39:9D95`, `39:9DA6`, `39:9DD7` |
| Body | +$05 | 2 | Integer X. | `39:9CFC` |
| Body | +$08 | 2 | Integer Y. | `39:9D05` |
| Body | +$0F | 1 | Sign marker sampled before the pose tick. | `39:9D8F`, `39:9DA0` |
| Body | +$1C | 2 | Positive-up velocity. | `39:9D0A` |
| Body | +$27 | 1 | HP with a high bit on every award. | `39:9CD9`, `39:9DBD`, `39:9DC8` |
| Body | +$39 | 1 | Delay, descent, pause, fill and initial combat countdowns. | `39:9D1B`, `39:9D49`, `39:9D4F`, `39:9D62`, `39:9D78`, `39:9D7F`, `39:9DAA`, `39:9DB5`, `39:9DE3` |
| Body | +$3A | 1 | Braking countdown. | `39:9D53`, `39:9D69` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:9C79` | `7F 9C` | `39` | `39:9C7F` | `39:9C76` | Check admission. |
| `39:9C7B` | `C7 9C` | `39` | `39:9CC7` | `39:9C76` | Wait for the resource slot, set up body and try to allocate wings. |
| `39:9C7D` | `30 9D` | `39` | `39:9D30` | `39:9C76` | Advance the entry sequence. |
| `39:9D3D` | `49 9D` | `39` | `39:9D49` | `39:9D32` | Delay. |
| `39:9D3F` | `5E 9D` | `39` | `39:9D5E` | `39:9D32` | Descend then brake. |
| `39:9D41` | `7B 9D` | `39` | `39:9D7B` | `39:9D32` | Hold. |
| `39:9D43` | `8F 9D` | `39` | `39:9D8F` | `39:9D32` | Wait for the first marker. |
| `39:9D45` | `A0 9D` | `39` | `39:9DA0` | `39:9D32` | Wait for the recovery marker. |
| `39:9D47` | `B5 9D` | `39` | `39:9DB5` | `39:9D32` | Fill and release. |
| `39:9C80` | `CF D8 04` | encoded | `04:D8CF` | `39:9C7F` | Compare stage. |
| `39:9C8B` | `43 A1` | `39` | `39:A143` | `39:9C8A` | Already clear. |
| `39:9C93` | `CA D1 04` | encoded | `04:D1CA` | `39:9C92` | Hold the player. |
| `39:9CA8` | `0F 85 00` | encoded | `00:850F` | `39:9CA7` | Record command only. |
| `39:9CB4` | `BC 84 00` | encoded | `00:84BC` | `39:9CB3` | Optional first command. |
| `39:9CB8` | `CF D8 04` | encoded | `04:D8CF` | `39:9CB7` | Check rematch again. |
| `39:9CC3` | `DC B1 00` | encoded | `00:B1DC` | `39:9CC2` | Post the resource job. |
| `39:9CCD` | `5C E1 02` | encoded | `02:E15C` | `39:9CCC` | Load actor data. |
| `39:9CEA` | `3F E1 02` | encoded | `02:E13F` | `39:9CE9` | Face at original position. |
| `39:9CF2` | `45 A2` | `39` | `39:A245` | `39:9CF1` | Reserve a wing. |
| `39:A248` | `59 D8 02` | encoded | `02:D859` | `39:A247` | Search the effect pool. |
| `39:9D2D` | `67 B9 04` | encoded | `04:B967` | `39:9D2C` | Select script four. |
| `39:9D36` | `36 D6 02` | encoded | `02:D636` | `39:9D35` | Viewport submission. |
| `39:9D3A` | `4A B9 04` | encoded | `04:B94A` | `39:9D39` | Step the pose. |
| `39:9D65` | `8E D7 02` | encoded | `02:D78E` | `39:9D64` | Constant speed. |
| `39:9D6E` | `36 D7 02` | encoded | `02:D736` | `39:9D6D` | Gravity step. |
| `39:9D87` | `67 B9 04` | encoded | `04:B967` | `39:9D86` | First pose. |
| `39:9D9C` | `67 B9 04` | encoded | `04:B967` | `39:9D9B` | Recovery pose. |
| `39:9DB1` | `67 B9 04` | encoded | `04:B967` | `39:9DB0` | Fill pose. |
| `39:9DCD` | `2B 80 01` | encoded | `01:802B` | `39:9DCC` | Point cue. |
| `39:9DE6` | `EF D1 04` | encoded | `04:D1EF` | `39:9DE5` | Release request. |
| `39:9DF2` | `BC 84 00` | encoded | `00:84BC` | `39:9DF1` | Optional second command. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:9C74

Dispatch mode zero by even action offset.

```asm
; Source    M   X   Instruction       Interpretation
39:9C74   8   8   LDX $02
39:9C76   8   8   JMP ($9C79,X)     ; Use bank $39 for the three little-endian words.
```

### 39:9C7F

Separate the campaign bit and rematch player gate.

```asm
; Source    M   X   Instruction       Interpretation
39:9C7F   8   8   JSL $04D8CF
39:9C83   8   8   BEQ $39:9C8D      ; Stage $0C uses only the player action at this point.
39:9C85   8   8   BIT $1FBE
39:9C88   8   8   BVC $39:9C92      ; Else BIT transfers bit six to V. V clear accepts even a nonzero player action.
39:9C8A   8   8   JMP $A143         ; An already cleared ordinary room writes $FF to $1FBE, advances $1F36 and releases the slot.
```

### 39:9C8D

Admit, reset shared state and issue the optional rematch request.

```asm
; Source    M   X   Instruction       Interpretation
39:9C8D   8   8   LDA $09DA
39:9C90   8   8   BNE $39:9CC6      ; A nonzero action returns before any setup.
39:9C92   8   8   JSL $04D1CA       ; The living unencumbered player in the test receives pending action $9E.
39:9C96   8   8   STZ $1F54         ; Clear the published primary mode, action and step in order.
39:9C99   8   8   STZ $1F55
39:9C9C   8   8   STZ $1F56
39:9C9F   8   8   STZ $35
39:9CA1   8   8   LDA #$02
39:9CA3   8   8   STA $02           ; Select the wait before the command call.
39:9CA5   8   8   LDA #$58
39:9CA7   8   8   JSL $00850F       ; CPU command $58. This test records the boundary only.
39:9CAB   8   8   LDA $001F39
39:9CAF   8   8   BEQ $39:9CB7      ; With the optional flag set, send command $27 as well.
39:9CB1   8   8   LDA #$27
39:9CB3   8   8   JSL $0084BC
39:9CB7   8   8   JSL $04D8CF
39:9CBB   8   8   BNE $39:9CC6      ; Use the second stage comparison. Ordinary admission is done.
39:9CBD   8   8   LDA #$04
39:9CBF   8   8   STA $1F18         ; Setup selector four.
39:9CC2   8   8   JSL $00B1DC       ; The test finds worker $00:B1FC in slot $10.
39:9CC6   8   8   RTL
```

### 39:9CC7

Test the job latch and face the player before relocating.

```asm
; Source    M   X   Instruction       Interpretation
39:9CC7   8   8   LDA $0040
39:9CCA   8   8   BNE $39:9CC6      ; A nonzero slot returns without resetting a position.
39:9CCC   8   8   JSL $02E15C       ; Read the common actor data using the original event selector.
39:9CD0   8   8   LDA $28
39:9CD2   8   8   STA $1F57         ; Publish row $12. The following writes set contact damage three, zero HP and exclusion one.
39:9CD5   8   8   LDA #$03
39:9CD7   8   8   STA $26
39:9CD9   8   8   STZ $27
39:9CDB   8   8   STZ $37
39:9CDD   8   8   LDA #$01
39:9CDF   8   8   STA $2F
39:9CE1   8   8   LDA #$29
39:9CE3   8   8   STA $11           ; Set $29 before the facing helper modifies bit six.
39:9CE5   8   8   LDA #$06
39:9CE7   8   8   STA $12
39:9CE9   8   8   JSL $02E13F       ; The player-between control faces right even though the new body will be to its right.
39:9CED   8   8   LDA $11
39:9CEF   8   8   STA $38
39:9CF1   8   8   JSR $A245         ; One wing attempt. Success leaves X16, a miss leaves X8.
```

### 39:A245

Allocate the linked small effect.

```asm
; Source    M   X   Instruction       Interpretation
39:A245   8   8   REP #$10
39:A247   8  16   JSL $02D859
39:A24B   8  16   BNE $39:A242      ; Z=0 exits through the width reset at $39:A242 without writing a record.
39:A24D   8  16   INC $0000,X
39:A250   8  16   LDA #$1D
39:A252   8  16   STA $000A,X       ; Insert effect $1D with mode zero.
39:A255   8  16   STZ $0001,X
39:A258   8  16   STZ $0002,X
39:A25B   8  16   LDA $18
39:A25D   8  16   STA $0018,X
39:A260   8  16   LDA $11
39:A262   8  16   STA $0011,X
39:A265   8  16   REP #$20
39:A267  16  16   TDC
39:A268  16  16   STA $001E,X       ; Child +$1E receives the current actor direct page.
39:A26B  16  16   SEP #$20          ; Narrow A only on success.
39:A26D   8  16   RTS
```

### 39:A242

Shared short return after a failed reservation.

```asm
; Source    M   X   Instruction       Interpretation
39:A242   8  16   SEP #$30          ; Restore both widths to eight.
39:A244   8   8   RTS
```

### 39:9CF4

Install camera-relative coordinates and initial pose.

```asm
; Source    M   X   Instruction       Interpretation
39:9CF4   8  16   REP #$21          ; Successful allocation shown. A miss leaves X8 throughout the same sequence. No immediate index lengths differ.
39:9CF6  16  16   LDA #$00D0
39:9CF9  16  16   ADC $1E5D
39:9CFC  16  16   STA $05           ; Set integer X to camera X plus 208, retaining the fractional byte.
39:9CFE  16  16   LDA #$FFE0
39:9D01  16  16   CLC
39:9D02  16  16   ADC $1E60
39:9D05  16  16   STA $08           ; Integer Y starts 32 pixels above the camera.
39:9D07  16  16   LDA #$FA00
39:9D0A  16  16   STA $1C           ; Native vertical speed −1536 subpixels moves down six pixels per visit.
39:9D0C  16  16   STZ $1A
39:9D0E  16  16   LDA #$EAC7
39:9D11  16  16   STA $20           ; Single centered receiver $06:EAC7.
39:9D13  16  16   TDC
39:9D14  16  16   STA $1F1F         ; Publish this actor as HP owner.
39:9D17  16  16   SEP #$20
39:9D19   8  16   LDA #$3C
39:9D1B   8  16   STA $39           ; Wait count 60 starts decrementing next visit.
39:9D1D   8  16   LDA #$04
39:9D1F   8  16   STA $02
39:9D21   8  16   STA $1F55         ; Action four is public while the primary mode stays zero.
39:9D24   8  16   STZ $03
39:9D26   8  16   STZ $01
39:9D28   8  16   LDA #$04
39:9D2A   8  16   STA $0B
39:9D2C   8  16   JML $04B967       ; Begin script four. This visit does not advance that script further.
```

### 39:9D30

The current substep runs before submission and pose advancement.

```asm
; Source    M   X   Instruction       Interpretation
39:9D30   8   8   LDX $03
39:9D32   8   8   JSR ($9D3D,X)     ; All six steps return to the submission call even on combat release.
39:9D35   8   8   JSL $02D636
39:9D39   8   8   JML $04B94A
```

### 39:9D49

End the delay without moving on the transition visit.

```asm
; Source    M   X   Instruction       Interpretation
39:9D49   8   8   DEC $39
39:9D4B   8   8   BNE $39:9D5D      ; The decrement to zero sets a second count of 18.
39:9D4D   8   8   LDA #$12
39:9D4F   8   8   STA $39
39:9D51   8   8   LDA #$2C
39:9D53   8   8   STA $3A           ; The braking count is 44. Only 43 visits integrate.
39:9D55   8   8   LDA #$40
39:9D57   8   8   STA $1E           ; Install gravity low $40.
39:9D59   8   8   LDA #$02
39:9D5B   8   8   STA $03
39:9D5D   8   8   RTS
```

### 39:9D5E

Move at constant velocity for 18 visits.

```asm
; Source    M   X   Instruction       Interpretation
39:9D5E   8   8   LDA $39
39:9D60   8   8   BEQ $39:9D69
39:9D62   8   8   DEC $39
39:9D64   8   8   JSL $02D78E       ; The visit decrementing the count from one to zero still integrates.
39:9D68   8   8   RTS
```

### 39:9D69

Predecrement before applying braking.

```asm
; Source    M   X   Instruction       Interpretation
39:9D69   8   8   DEC $3A
39:9D6B   8   8   BEQ $39:9D72      ; On zero skip the motion entirely.
39:9D6D   8   8   JSL $02D736       ; Each integrated visit subtracts 64 from positive-down speed before moving.
39:9D71   8   8   RTS
```

### 39:9D72

Hold after the descent.

```asm
; Source    M   X   Instruction       Interpretation
39:9D72   8   8   LDA #$04
39:9D74   8   8   STA $03
39:9D76   8   8   LDA #$14
39:9D78   8   8   STA $39           ; The pause lasts 20 decrements plus a later zero test.
39:9D7A   8   8   RTS
```

### 39:9D7B

Return immediately on any positive pause count.

```asm
; Source    M   X   Instruction       Interpretation
39:9D7B   8   8   LDA $39
39:9D7D   8   8   BEQ $39:9D82      ; Enter pose one only on zero at entry.
39:9D7F   8   8   DEC $39
39:9D81   8   8   RTS
```

### 39:9D82

Enter pose one and step it on the shared tail.

```asm
; Source    M   X   Instruction       Interpretation
39:9D82   8   8   LDA #$01
39:9D84   8   8   STA $0B
39:9D86   8   8   JSL $04B967
39:9D8A   8   8   LDA #$06
39:9D8C   8   8   STA $03           ; The next visit reads the script marker.
39:9D8E   8   8   RTS
```

### 39:9D8F

First marker starts recovery.

```asm
; Source    M   X   Instruction       Interpretation
39:9D8F   8   8   LDA $0F
39:9D91   8   8   BPL $39:9D9F      ; N=0 keeps the current pose.
39:9D93   8   8   LDA #$08
39:9D95   8   8   STA $03
39:9D97   8   8   LDA #$07
39:9D99   8   8   STA $0B
39:9D9B   8   8   JSL $04B967       ; Start script seven.
39:9D9F   8   8   RTS
```

### 39:9DA0

Second marker arms the refill.

```asm
; Source    M   X   Instruction       Interpretation
39:9DA0   8   8   LDA $0F
39:9DA2   8   8   BPL $39:9DB4      ; Read the old marker before stepping the script.
39:9DA4   8   8   LDA #$0A
39:9DA6   8   8   STA $03
39:9DA8   8   8   LDA #$02
39:9DAA   8   8   STA $39           ; Set two. No point is added on this visit.
39:9DAC   8   8   LDA #$04
39:9DAE   8   8   STA $0B
39:9DB0   8   8   JSL $04B967
39:9DB4   8   8   RTS
```

### 39:9DB5

Award 32 HP at two-visit intervals.

```asm
; Source    M   X   Instruction       Interpretation
39:9DB5   8   8   DEC $39
39:9DB7   8   8   BNE $39:9DF5      ; On zero reload two before checking the current HP.
39:9DB9   8   8   LDA #$02
39:9DBB   8   8   STA $39
39:9DBD   8   8   LDA $27
39:9DBF   8   8   AND #$7F
39:9DC1   8   8   CMP #$20
39:9DC3   8   8   BEQ $39:9DD1      ; The release needs another whole interval after point 32.
39:9DC5   8   8   INC A
39:9DC6   8   8   ORA #$80
39:9DC8   8   8   STA $27           ; Store with the high bit set. The first and last stores are $81 and $A0.
39:9DCA   8   8   LDA #$15
39:9DCC   8   8   JSL $01802B       ; Post command $15 for each point.
39:9DD0   8   8   RTS
```

### 39:9DD1

Start the combat clock and request player release.

```asm
; Source    M   X   Instruction       Interpretation
39:9DD1   8   8   LDA #$02
39:9DD3   8   8   STA $01           ; Primary two, action and step zero.
39:9DD5   8   8   STZ $02
39:9DD7   8   8   STZ $03
39:9DD9   8   8   STZ $3A
39:9DDB   8   8   STZ $3C
39:9DDD   8   8   STZ $36
39:9DDF   8   8   STZ $34
39:9DE1   8   8   LDA #$1E
39:9DE3   8   8   STA $39           ; New count 30.
39:9DE5   8   8   JSL $04D1EF       ; $04:D1EF sends $80 only when player action and flags permit. The test lets the player consume the earlier $9E first.
39:9DE9   8   8   LDA $001F39
39:9DED   8   8   BEQ $39:9DF5
39:9DEF   8   8   LDA #$1A
39:9DF1   8   8   JSL $0084BC       ; Command $1A is conditional on the long flag.
39:9DF5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-shared-399e0f.md`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `docs/parity/native-code/x3/x3-service-04d8cf.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-pool-f527-1d.md`
- `XSharp.Tests/X3BlastHornetControlTests.cs`
- `XSharp.Bosses.X3/Module.cs`

## Open questions

- Regression. test_x3_hornet_tracker.py starts from stage 1 marker 123 or stage 12 marker 83. A fixed camera centers the placement. The enemy sweep at t0 requests $9E and an immediate test player pass consumes it as $1E/04. The final test player pass consumes $80 as $00/02. No player movement runs between these passes.
- With one grant per scan, the rematch resource worker takes nine admissions including the first. Subtract eight visits on that route. On the common timeline the wing initializes on t1 and copies the parent from t2. The body is still at camera Y minus 32 on t61. At t122 it reaches camera Y plus 97.5. Pose changes occur on t144, t248 and t269. The first and last HP stores occur on t271 and t333. Release occurs on t335, absolute rematch t343.
- The CPU captures commands at $00:850F and $00:84BC without running the transfers. The optional flag is zero in the ordinary trial and one in the rematch trial. Full effect slot words on t1 suppress the wing. Freeing one immediately afterwards produces no retry through t4.
- XSharp. The delay, positions, two pending marker tests and final refill interval agree with the isolated expectations in X3BlastHornetControlTests. BlastHornet.cs uses total entity count for the effect check. The module declines stage 12 direct creation. These tests isolate already placed actors and do not establish normal room entry, an alternate managed admission route, or wall-clock and PPU timing.
