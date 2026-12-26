# X2 — Pararoid S-38 pulse gates, transformation, flight and off-center landing

Entry `$01:C8B7` at file offset `$00C8B7` in the unheadered image. After both $01:C8B1 and $01:C8B4 calls in x2-shared-01ca3a, this continuation changes animation and enters flight on the next visit. The type 3 ID $12 subtype-zero placement at $29:D7FB is (2976,352). Its aligned-camera path at $01:C42E selects +$02=$0C, +$03=0. $01:C477 calls $C823, which tail-dispatches below. The outer $C47A still advances the script once after every RTS. D selects the body, DBR=$06, A8/X8 on entry and return. Use the marker from before the local advance. The falling lookup reuses the offsets left by the previous full collision pass.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$03 | 1 | Even substep offsets 0, 2, 4, 6, 8 and 10. | `01:C823`, `01:C860`, `01:C8C5`, `01:C8E8`, `01:C8FD`, `01:C90A` |
| Body D | +$0F | 1 | Script marker. Bits 6 and 7 independently request a command and trigger the phase change. | `01:C86A`, `01:C874` |
| Body D | +$1A | 5 | Two signed velocity words followed by an unsigned gravity byte. Positive vertical speed is upward. | `01:C849`, `01:C84E`, `01:C854`, `01:C8DE`, `01:C8E4` |
| Body D | +$29 | 2 | Signed query offsets left by the full collision pass. They stay (+13,+5) through the tested ordinary descent. | `01:C8D2`, `01:C8F5` |
| Body D | +$2B | 1 | Contact summary, including ceiling response bit three. | `01:C8D6`, `01:C8DA` |
| Body D | +$2C | 1 | Settling countdown. The landing visit writes 60. | `01:C903`, `01:C906` |
| Body D | +$2F | 1 | One before flight and $FF on descent. | `01:C836`, `01:C8EF` |
| Body D | +$33 | 1 | Local damage gate retained through the settling countdown. | `01:C858` |
| Body D | +$39 | 3 | Inner selector and adjacent controls, reset to 0,4,0 at the transformation. | `01:C8B7`, `01:C8B9`, `01:C8BD`, `01:C90E` |
| Low WRAM | $0A08 | 1 | Player-control lock released when settling expires. | `01:C914` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C828` | `34 C8` | `01` | `01:C834` | `01:C825` | Initialize and poll. |
| `01:C82A` | `6A C8` | `01` | `01:C86A` | `01:C825` | Poll script markers. |
| `01:C82C` | `CE C8` | `01` | `01:C8CE` | `01:C825` | Rise and test for a ceiling. |
| `01:C82E` | `ED C8` | `01` | `01:C8ED` | `01:C825` | Fall until material $3B. |
| `01:C830` | `06 C9` | `01` | `01:C906` | `01:C825` | Settle for 60 visits. |
| `01:C832` | `66 C6` | `01` | `01:C666` | `01:C825` | Attach to the chassis. |
| `01:C85D` | `90 C6 08` | encoded | `08:C690` | `01:C85C` | Select script $13. |
| `01:C867` | `1E 85 00` | encoded | `00:851E` | `01:C866` | Enqueue command $75, then immediately test the marker. |
| `01:C871` | `1E 85 00` | encoded | `00:851E` | `01:C870` | A set V requests another $75. |
| `01:C87B` | `00 A8 2A` | encoded | `2A:A800` | `01:C87A` | Run the shared effect dispatcher with A=4. |
| `01:C884` | `34 D0 2A` | encoded | `2A:D034` | `01:C883` | On success write ID $37, subtype $B4. A failed allocation returns to the caller without skipping later attempts. |
| `01:C88A` | `34 D0 2A` | encoded | `2A:D034` | `01:C889` | On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts. |
| `01:C890` | `34 D0 2A` | encoded | `2A:D034` | `01:C88F` | On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts. |
| `01:C896` | `34 D0 2A` | encoded | `2A:D034` | `01:C895` | On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts. |
| `01:C89C` | `34 D0 2A` | encoded | `2A:D034` | `01:C89B` | On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts. |
| `01:C8A2` | `34 D0 2A` | encoded | `2A:D034` | `01:C8A1` | On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts. |
| `01:C8A8` | `34 D0 2A` | encoded | `2A:D034` | `01:C8A7` | On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts. |
| `01:C8AE` | `1E 85 00` | encoded | `00:851E` | `01:C8AD` | Queue $2C before the $CA3A cleanup and $CA6B staging calls listed in x2-shared-01ca3a. |
| `01:C8C2` | `90 C6 08` | encoded | `08:C690` | `01:C8C1` | Select script $0D before stepping into flight. |
| `01:C8CA` | `73 C6 08` | encoded | `08:C673` | `01:C8C9` | Advance once locally. $C47A advances again on return, including on the transformation visit. |
| `01:C8CF` | `8D D9 00` | encoded | `00:D98D` | `01:C8CE` | Apply gravity first, then integrate position with the new signed speed. |
| `01:C8D3` | `5E CD 08` | encoded | `08:CD5E` | `01:C8D2` | The full contact pass updates +$29/+2A as it visits the descriptor points. |
| `01:C8F2` | `8D D9 00` | encoded | `00:D98D` | `01:C8F1` | Apply gravity and move with no landing clamp. |
| `01:C8F6` | `5C CB 08` | encoded | `08:CB5C` | `01:C8F5` | Use the current integer position plus the signed bytes at +$29 and +$2A. |
| `01:C911` | `02 DD 08` | encoded | `08:DD02` | `01:C910` | Release the earlier entry control through the shared service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C823

Assembly dispatcher reached through the live body table.

```asm
; Source    M   X   Instruction       Interpretation
01:C823   8   8   LDX $03           ; Load an even byte offset into X.
01:C825   8   8   JMP ($C828,X)     ; Tail jump through one of six local words. RTS returns to the outer script tick at $01:C47A.
```

### 01:C834

Substep zero initializes once and falls through.

```asm
; Source    M   X   Instruction       Interpretation
01:C834   8   8   LDA #$01
01:C836   8   8   STA $2F           ; Set the terrain handling byte to one.
01:C838   8   8   LDA #$40
01:C83A   8   8   TSB $11           ; Set the facing bit without changing the remaining flags.
01:C83C   8   8   REP #$20
01:C83E  16   8   LDA $05
01:C840  16   8   SEC
01:C841  16   8   SBC #$0020        ; Shift only the integer X coordinate left by 32.
01:C844  16   8   STA $05
01:C846  16   8   LDA #$0140        ; Signed velocity pair, 320 right and 1024 upward, in 1/256 pixel units.
01:C849  16   8   STA $1A
01:C84B  16   8   LDA #$0400
01:C84E  16   8   STA $1C
01:C850  16   8   SEP #$20
01:C852   8   8   LDA #$30
01:C854   8   8   STA $1E           ; Subtract 48 from upward speed on each moving visit.
01:C856   8   8   LDA #$01
01:C858   8   8   STA $33           ; Start with the local damage gate nonzero.
01:C85A   8   8   LDA #$13
01:C85C   8   8   JSL $08C690       ; Select script $13.
01:C860   8   8   INC $03           ; Move the byte offset from zero to two.
01:C862   8   8   INC $03
01:C864   8   8   LDA #$75
01:C866   8   8   JSL $00851E       ; Enqueue command $75, then immediately test the marker.
```

### 01:C86A

Substep two tests two independent marker bits.

```asm
; Source    M   X   Instruction       Interpretation
01:C86A   8   8   BIT $0F           ; BIT copies marker bit six to V.
01:C86C   8   8   BVC $01:C874
01:C86E   8   8   LDA #$75
01:C870   8   8   JSL $00851E       ; A set V requests another $75.
01:C874   8   8   BIT $0F           ; Read the marker again. N clear skips the transformation and goes to the local script tick.
01:C876   8   8   BPL $01:C8C9
01:C878   8   8   LDA #$04
01:C87A   8   8   JSL $2AA800       ; Run the shared effect dispatcher with A=4.
01:C87E   8   8   STZ $0000         ; Supply zero as the common adjustment read at $2A:D048.
```

### 01:C881

Effect attempt 1 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C881   8   8   LDY #$34
01:C883   8   8   JSL $2AD034       ; On success write ID $37, subtype $B4. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C887

Effect attempt 2 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C887   8   8   LDY #$35
01:C889   8   8   JSL $2AD034       ; On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C88D

Effect attempt 3 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C88D   8   8   LDY #$35
01:C88F   8   8   JSL $2AD034       ; On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C893

Effect attempt 4 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C893   8   8   LDY #$35
01:C895   8   8   JSL $2AD034       ; On success write ID $37, subtype $B5. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C899

Effect attempt 5 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C899   8   8   LDY #$36
01:C89B   8   8   JSL $2AD034       ; On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C89F

Effect attempt 6 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C89F   8   8   LDY #$36
01:C8A1   8   8   JSL $2AD034       ; On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C8A5

Effect attempt 7 of seven.

```asm
; Source    M   X   Instruction       Interpretation
01:C8A5   8   8   LDY #$36
01:C8A7   8   8   JSL $2AD034       ; On success write ID $37, subtype $B6. A failed allocation returns to the caller without skipping later attempts.
```

### 01:C8AB

Finish the command sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:C8AB   8   8   LDA #$2C
01:C8AD   8   8   JSL $00851E       ; Queue $2C before the $CA3A cleanup and $CA6B staging calls listed in x2-shared-01ca3a.
```

### 01:C8B7

Restore the three body-control bytes and select the flight script.

```asm
; Source    M   X   Instruction       Interpretation
01:C8B7   8   8   STZ $3B           ; Clear +$3B then +$39. Set +$3A to four.
01:C8B9   8   8   STZ $39
01:C8BB   8   8   LDA #$04
01:C8BD   8   8   STA $3A
01:C8BF   8   8   LDA #$0D
01:C8C1   8   8   JSL $08C690       ; Select script $0D before stepping into flight.
01:C8C5   8   8   INC $03           ; Increment twice from offset two to four.
01:C8C7   8   8   INC $03
01:C8C9   8   8   JSL $08C673       ; Advance once locally. $C47A advances again on return, including on the transformation visit.
01:C8CD   8   8   RTS
```

### 01:C8CE

Substep four moves, resolves contacts and tests the apex.

```asm
; Source    M   X   Instruction       Interpretation
01:C8CE   8   8   JSL $00D98D       ; Apply gravity first, then integrate position with the new signed speed.
01:C8D2   8   8   JSL $08CD5E       ; The full contact pass updates +$29/+2A as it visits the descriptor points.
01:C8D6   8   8   LDA $2B
01:C8D8   8   8   AND #$08
01:C8DA   8   8   BNE $01:C8E4      ; A ceiling response in bit three cancels ascent immediately.
01:C8DC   8   8   REP #$20
01:C8DE  16   8   LDA $1C           ; Read the full upward word. SEP changes the width while retaining N.
01:C8E0  16   8   SEP #$20
01:C8E2   8   8   BPL $01:C8EC      ; Zero is still rising for this decision. Only a negative word ends ascent without contact.
01:C8E4   8   8   STZ $1C           ; Clear both bytes and advance to six, preserving the final probe offsets.
01:C8E6   8   8   STZ $1D
01:C8E8   8   8   INC $03
01:C8EA   8   8   INC $03
01:C8EC   8   8   RTS
```

### 01:C8ED

Substep six runs one material test without refreshing the descriptor offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:C8ED   8   8   LDA #$FF
01:C8EF   8   8   STA $2F           ; Set the terrain handling byte to $FF.
01:C8F1   8   8   JSL $00D98D       ; Apply gravity and move with no landing clamp.
01:C8F5   8   8   JSL $08CB5C       ; Use the current integer position plus the signed bytes at +$29 and +$2A.
01:C8F9   8   8   CMP #$3B
01:C8FB   8   8   BNE $01:C905      ; Require exact material $3B. Other results leave substep six.
01:C8FD   8   8   INC $03
01:C8FF   8   8   INC $03
01:C901   8   8   LDA #$3C
01:C903   8   8   STA $2C           ; Arm the byte wait only after changing substep to eight.
01:C905   8   8   RTS
```

### 01:C906

Substep eight counts down before testing for zero.

```asm
; Source    M   X   Instruction       Interpretation
01:C906   8   8   DEC $2C           ; A freshly armed timer is first decremented on the next visit.
01:C908   8   8   BNE $01:C917
01:C90A   8   8   INC $03           ; Select the linked handoff at byte offset ten.
01:C90C   8   8   INC $03
01:C90E   8   8   STZ $39           ; Clear the inner handoff selector.
01:C910   8   8   JSL $08DD02       ; Release the earlier entry control through the shared service.
01:C914   8   8   STZ $0A08         ; Clear the player lock byte on the same visit.
01:C917   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01ca3a.md`
- `docs/parity/native-code/x2/x2-actor-53.md`
- `docs/enemies/native/review/X2-PararoidS38.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs`
- `XSharp.Tests/PararoidS38OpeningTests.cs`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-opening.csv`
- `tools/parity/test_x2_bank01_handoffs.py`

## Open questions

- Starting at $00:D1C1, a complete enemy pass allocates the linked chassis after the player has crossed X=2848. Threshold equality waits. Backing out after crossing does not prevent entry, but camera X=2815 and 2817 both wait for exact alignment at 2816. On the original stage-one static map with player (2890,432), all 338 rows of the opening fixture match, including the pose high bit. These are repeated enemy passes with the queue cursors reset. No whole-frame scheduler timing is assumed.
- Frame 2198 selects substep 2. Command $75 occurs there and on frames 2270 and 2343. The seven effects precede command $2C at 2416, when substep four is posted. Flight first moves at 2417. The apex on 2438 leaves the last bottom sample (+13,+5) in +$29/+2A for the whole fall. At frame 2475 the body is at (3017.75,443.25). The material query reads (3030,448), loads 60, and the countdown releases the player on frame 2535. $C666 begins on the following visit.
- PararoidS38Opening.Advance uses a centered (0,+5) floor sample. Both points sit over flat ground in the existing fixture. In pararoid_landing_samples change only the two relevant material cells in test RAM for visit 278. At Y=448..463 set bit zero for X=3008..3023, bit one for X=3024..3039. The CPU returns substeps 6,6,8,8 across masks 0..3. The centered expression predicts 6,8,6,8. A separate ceiling case at frame 2417 with only X=2928..2943 and Y=336..351 solid hits the left corner, clears upward speed and snaps Y to 357. On the same row the next cell starts at X=2944. Making that cell solid first pushes X from 2945 to 2930 and sets bit zero. Across the four masks in the same order, pararoid_ceiling_samples gives substeps 4,6,4,6. The C# source checks only the center. Neither synthetic edge establishes a discrepancy in an ordinary playthrough.
- This test observes only integer command requests and slot writes. Follow-up work includes actor interactions beyond the seeded room, effect lifetime, actual rendering and any analogous X1/X3 choreography.
