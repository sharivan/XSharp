# X2 — Crystal Snail shell setup, mirrored dive alignment and all 32 launch vectors

Entry `$07:B89D` at file offset `$03B89D` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. Action $08 reasserts flight and dispatches the phase byte. Its offset zero selects $0A and meets the separate slow-time setup at $07:B89D. The existing ramp and hold in x2-service-07bdc6 eventually select phase six. Alignment compares a quantized predicted shell angle with the current player direction. A match sets phase eight and velocity, followed by one more rotation part. Movement starts on the subsequent body call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$03 | 1 | Even phase, including ten before the ramp. | `07:B882`, `07:B89B`, `07:B8C8`, `07:B951` |
| Type 3 ID $1D at D | +$05 | 2 | Body X. | `07:B955` |
| Type 3 ID $1D at D | +$08 | 2 | Body Y. | `07:B95A` |
| Type 3 ID $1D at D | +$0F | 1 | Bit seven advances the preparation phase. | `07:B8C2` |
| Type 3 ID $1D at D | +$16 | 1 | Program group. | `07:B89F` |
| Type 3 ID $1D at D | +$18 | 1 | Selector cleared before source setup. | `07:B8A7` |
| Type 3 ID $1D at D | +$1A | 2 | Signed horizontal velocity. | `07:B983` |
| Type 3 ID $1D at D | +$1C | 2 | Signed upward velocity. | `07:B989` |
| Type 3 ID $1D at D | +$2F | 1 | Flight flag consumed by terrain. | `07:B880` |
| Type 3 ID $1D at D | +$31 | 2 | Bank-$05 relative directory base. | `07:BE74` |
| Type 3 ID $1D at D | +$34 | 1 | Predicted heading, including 32 on one mirrored direction. | `07:B924`, `07:B977` |
| Type 3 ID $1D at D | +$39 | 1 | Bit six selects the unmirrored direction. | `07:B91A` |
| Type 3 ID $1D at D | +$3B | 2 | Nine-bit shell angle. | `07:B90D` |
| Type 3 ID $1D at D | +$3E | 2 | Full step word. $1818 contributes 24 modulo 512. | `07:B90F` |
| Low WRAM | $0000 | 1 | Target heading before optional offset. | `07:B92A` |
| Low WRAM | $09DD | 2 | Player integer X. | `07:B95F` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `07:B965` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B6AE` | `7E B8` | `07` | `07:B87E` | `07:B5E5` | Combat offset eight selects the rotating dive. |
| `07:B887` | `99 B8` | `07` | `07:B899` | `07:B884` | Dive offset $00. |
| `07:B889` | `D1 B8` | `07` | `07:B8D1` | `07:B884` | Dive offset $02. |
| `07:B88B` | `F2 B8` | `07` | `07:B8F2` | `07:B884` | Dive offset $04. |
| `07:B88D` | `0B B9` | `07` | `07:B90B` | `07:B884` | Dive offset $06. |
| `07:B88F` | `90 B9` | `07` | `07:B990` | `07:B884` | Dive offset $08. |
| `07:B891` | `C2 B8` | `07` | `07:B8C2` | `07:B884` | Dive offset $0A. |
| `07:BE72` | `4B A4` | `05` | `05:A44B` | `07:BE71` | Initial source-list base in the bank used by the reader. |
| `07:B8A4` | `90 C6 08` | encoded | `08:C690` | `07:B8A3` | Initialize its program one. |
| `07:B8AA` | `6F BE` | `07` | `07:BE6F` | `07:B8A9` | Set the initial source base. |
| `07:B8AD` | `B8 C9 08` | encoded | `08:C9B8` | `07:B8AC` | Submit the list. The existing $07:B8B0 tail clears attempts and rate state and switches to $A49C. |
| `07:B8CB` | `73 C6 08` | encoded | `08:C673` | `07:B8CA` | Advance program one. |
| `07:B8CF` | `C6 BD` | `07` | `07:BDC6` | `07:B8CE` | Rotate one part even on the marker. |
| `07:B927` | `6A DD 08` | encoded | `08:DD6A` | `07:B926` | Quantize the current target using the shared slope tests. |
| `07:B98E` | `C6 BD` | `07` | `07:BDC6` | `07:B98D` | Both matched and waiting visits execute the common rotation part. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F324` | `037324` | `07:B97F`, `07:B985` | 32 | 4 | 2 + 2 | 128 | Matched headings 0 through 31 each read a horizontal and an upward signed word. Direction 32 never matches the quantized target. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B5E5

Link dive to the established action dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
07:B5E5   8   8   JSR ($B6A6,X)     ; Select the indexed combat word. Dive uses offset eight.
```

### 07:B87E

Enable flight before any local handler.

```asm
; Source    M   X   Instruction       Interpretation
07:B87E   8   8   LDA #$01
07:B880   8   8   STA $2F           ; Suppress extra floor reach for this sweep, including a transition to opening.
07:B882   8   8   LDX $03           ; Read the even phase.
07:B884   8   8   JMP ($B887,X)     ; Dispatch through six bank-local words.
```

### 07:B899

Start the dive marker program or enter at $B89D for the slow route.

```asm
; Source    M   X   Instruction       Interpretation
07:B899   8   8   LDA #$0A
07:B89B   8   8   STA $03           ; Dive waits in offset ten. Slow time already selected two.
07:B89D   8   8   LDA #$2F          ; Choose the shell group.
07:B89F   8   8   STA $16           ; Publish group $2F.
07:B8A1   8   8   LDA #$01
07:B8A3   8   8   JSL $08C690       ; Initialize its program one.
07:B8A7   8   8   STZ $18           ; Clear the local selector before the source request.
07:B8A9   8   8   JSR $BE6F         ; Set the initial source base.
07:B8AC   8   8   JSL $08C9B8       ; Submit the list. The existing $07:B8B0 tail clears attempts and rate state and switches to $A49C.
```

### 07:BE6F

Stage the first source-list directory.

```asm
; Source    M   X   Instruction       Interpretation
07:BE6F   8   8   REP #$20          ; Widen A while keeping byte indexes.
07:BE71  16   8   LDA #$A44B        ; Bank $05 supplies the directory to the list reader.
07:BE74  16   8   STA $31           ; Save a 16-bit base.
07:BE76  16   8   SEP #$20          ; Restore byte A.
07:BE78   8   8   RTS
```

### 07:B8C2

Hold for the negative marker and rotate on every visit.

```asm
; Source    M   X   Instruction       Interpretation
07:B8C2   8   8   LDA $0F           ; Read shell marker sign.
07:B8C4   8   8   BPL $07:B8CA      ; Skip the phase store while clear.
07:B8C6   8   8   LDA #$02
07:B8C8   8   8   STA $03           ; Next visit enters acceleration.
07:B8CA   8   8   JSL $08C673       ; Advance program one.
07:B8CE   8   8   JMP $BDC6         ; Rotate one part even on the marker.
```

### 07:B90B

Predict the shell heading and ask for the current player direction.

```asm
; Source    M   X   Instruction       Interpretation
07:B90B   8   8   REP #$21          ; Widen A and clear carry.
07:B90D  16   8   LDA $3B           ; Load the current angle.
07:B90F  16   8   ADC $3E           ; Add the full rate word.
07:B911  16   8   AND #$01FF        ; Keep nine bits.
07:B914  16   8   LSR A             ; Divide by sixteen with four logical shifts.
07:B915  16   8   LSR A
07:B916  16   8   LSR A
07:B917  16   8   LSR A
07:B918  16   8   SEP #$20          ; Restore byte A.
07:B91A   8   8   BIT $39           ; Pending facing flows into V.
07:B91C   8   8   BVS $07:B924      ; Right facing keeps the index.
07:B91E   8   8   EOR #$FF          ; Complement before negating.
07:B920   8   8   INC A
07:B921   8   8   CLC
07:B922   8   8   ADC #$20          ; Add 32 without a final modulo operation.
07:B924   8   8   STA $34           ; Save the predicted heading.
07:B926   8   8   JSL $08DD6A       ; Quantize the current target using the shared slope tests.
07:B92A   8   8   STA $0000         ; Stage the target before the existing optional shift by three.
```

### 07:B94D

Act on the equality flag from $07:B94B.

```asm
; Source    M   X   Instruction       Interpretation
07:B94D   8   8   BNE $07:B98D      ; Any mismatch still runs one rotation part at $07:B98D.
07:B94F   8   8   LDA #$08
07:B951   8   8   STA $03           ; Commit to phase eight.
07:B953   8   8   REP #$20          ; Widen A without widening X.
07:B955  16   8   LDA $05           ; Read the body integer X.
07:B957  16   8   STA $0000         ; Start the four-word distance input.
07:B95A  16   8   LDA $08
07:B95C  16   8   STA $0002         ; Publish the body Y.
07:B95F  16   8   LDA $09DD         ; Read player X.
07:B962  16   8   STA $0004         ; Publish player X.
07:B965  16   8   LDA $09E0         ; Read player Y.
07:B968  16   8   STA $0006         ; Publish player Y. The adjacent $07:B96B call and timer store belong to the $00:CC51 distance review.
```

### 07:B977

Install a doubled signed vector before the last rotation part.

```asm
; Source    M   X   Instruction       Interpretation
07:B977  16   8   LDA $34           ; Load heading and its neighbor together.
07:B979  16   8   AND #$00FF        ; Discard the neighbor.
07:B97C  16   8   ASL A             ; Form a byte displacement of four times the heading.
07:B97D  16   8   ASL A
07:B97E  16   8   TAX               ; Use an eight-bit X index.
07:B97F  16   8   LDA $F324,X       ; Read the signed horizontal component in bank six.
07:B982  16   8   ASL A             ; Double it.
07:B983  16   8   STA $1A           ; Publish horizontal velocity.
07:B985  16   8   LDA $F326,X       ; Read the signed upward component.
07:B988  16   8   ASL A             ; Double it.
07:B989  16   8   STA $1C           ; Publish upward velocity.
07:B98B  16   8   SEP #$20          ; Restore byte A.
07:B98D   8   8   JMP $BDC6         ; Both matched and waiting visits execute the common rotation part.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-07bd72.md`
- `docs/parity/native-code/x2/x2-shared-07bd97.md`
- `docs/parity/native-code/x2/x2-shared-07bdb4.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Shell.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailContact.cs`
- `XSharp.Tests/X2CrystalSnailContactTests.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-shared-08dd85.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `tools/parity/test_x2_bank07_snail_dive.py`

## Open questions

- dive_samples uses camera (5376,512), body (5584,681+76/256), HP 32, player (5400,687), left-facing rise and $09D6=$0001. The $1F55 reaction latch is eight through t1, zero thereafter. Clock starts at zero. Each test dispatches the body through $00:D211 with the original foreground. Cx4 command setup and completion polling run against a ready status. The output transfer is recorded without copying its device data. Player input, rendering and trail lifetimes are outside this fixture.
- The 17-turn ascent ends at t48. Setup t49 enters phase ten. At t54 the marker selects phase two, t70 seeds the hold at 60, t130 selects aim with offset one, angle 284, part zero and rate $1818. From t131 the player is held at (5584,565), 48 pixels above. A left-facing zero index produces 32 without masking. The target is zero. The 192 visits through t322 see exactly headings 1..32. The part and angle return to their starting values without a match. This is a constrained stationary-target test. Its duration under actual player controls is unknown.
- Move the player to (5554,565) before t323. At t356 heading 30 matches. The two multiplier inputs are 48 and 30, the budget is 14 and the signed 8.8 vector is (−390,+944). The test also aligns one independent direction per table row. A raw target 31 plus three wraps to two only when both the forced-rush latch and offset are zero. CrystalSnailControl.Dive uses the same unmasked mirror, offset bypass and doubled components. X2CrystalSnailControlTests.AlignedDiveAdvancesFourPixelsAndStillMovesOnTimeout covers the managed horizontal case.
