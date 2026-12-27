# X2 — Overdrive Ostrich single blade steering, signed projection and retirement

Entry `$08:FB12` at file offset `$047B12` in the unheadered image. X2 USA projectile $17, subtype zero. $00:D15A admits active 64-byte slots from $1318 through $14D8. $08:FB06 chooses the primary routine by the low subtype nibble. Here D is the projectile, DBR=$06, M8/X8, decimal clear. An even +$01 selects one of three subroutines. Only phase four dispatches the five steering states in +$02. Each RTS rejoins the effect call and visibility refresh before RTL. Motion uses the updated 16-bit heading and previous magnitude through CX4 command $10. The host takes two low words and negates the second modulo 65536 before the subtract-upward integrator. The upper heading byte survives even though the projection is periodic. The rise turn compares the full heading and can pass the equivalent nine-bit angle without changing state. Positive body contact still proceeds to the ordinary retirement check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $17 at D | +$01 | 1 | Even displacement in the local motion phase table. | `08:FB12`, `08:FB28`, `08:FB88` |
| Projectile $17 at D | +$10 | 1 | Object resource key $4F. | `08:FB43` |
| Projectile $17 at D | +$11 | 1 | Orientation bits retained above the resource-derived attributes. | `08:FB30`, `08:FB3B`, `08:FB63`, `08:FBD8`, `08:FC15` |
| Projectile $17 at D | +$12 | 1 | Render queue class six. | `08:FB3F` |
| Projectile $17 at D | +$16 | 1 | Animation group $4B. | `08:FB7A` |
| Projectile $17 at D | +$18 | 1 | Per-resource metadata copied from $7F:824F. | `08:FB2E` |
| Projectile $17 at D | +$20 | 2 | Near pointer to the bank $06 contact descriptor. | `08:FB59` |
| Projectile $17 at D | +$26 | 1 | Base player damage of two. | `08:FB47` |
| Projectile $17 at D | +$27 | 1 | Local live value also initialized to two, required by contact dispatch. | `08:FB49` |
| Projectile $17 at D | +$28 | 1 | Response row zeroed on admission. | `08:FB4B` |
| Projectile $17 at D | +$30 | 1 | Clear the previous local contact gate. | `08:FB4D` |
| Projectile $17 at D | +$31 | 2 | Bank $05 frame directory pointer. | `08:FB54` |
| WRAM object cache | $7F:824F | 1 | Resource $4F metadata copied to +$18. | `08:FB2A` |
| WRAM object cache | $7F:834F | 1 | Base attribute combined with the two orientation bits. | `08:FB34` |
| Projectile $17 at D | +$02 | 1 | Secondary steering offset with values 0,2,4,6,8. | `08:FB95`, `08:FBCC`, `08:FBEF`, `08:FC09`, `08:FC2B` |
| Projectile $17 at D | +$05 | 2 | Pre-movement integer X. | `08:FBF4` |
| Projectile $17 at D | +$08 | 2 | Pre-movement integer Y. | `08:FBC1` |
| Projectile $17 at D | +$0F | 1 | End marker read before advancing the script. | `08:FB82` |
| Projectile $17 at D | +$1A | 2 | Signed projected X component. | `08:FD2E` |
| Projectile $17 at D | +$1C | 2 | Signed upward speed from the negated low word. | `08:FD37` |
| Projectile $17 at D | +$37 | 2 | Current heading modulo 65536. | `08:FB6F`, `08:FBD1`, `08:FBD6`, `08:FBDC`, `08:FBE2`, `08:FBE4`, `08:FC0E`, `08:FC13`, `08:FC19`, `08:FC1F`, `08:FC21`, `08:FD0F` |
| Projectile $17 at D | +$39 | 2 | Current magnitude. First 640, next 1280, then increments. | `08:FB74`, `08:FD14`, `08:FD39`, `08:FD47` |
| Projectile $17 at D | +$3B | 2 | Final target heading. Right $01E0, left $0120. | `08:FB5E`, `08:FB6A`, `08:FC23` |
| Low WRAM | $09DD | 2 | Player integer X in the column check. | `08:FBF7` |
| Low WRAM | $09E0 | 2 | Player integer Y in the first turn check. | `08:FBC3` |
| CX4 register window | $7F80 | 3 | Zero-extended heading. | `08:FD11`, `08:FD1B` |
| CX4 register window | $7F83 | 3 | Zero-extended magnitude. | `08:FD16`, `08:FD1E` |
| CX4 register window | $7F86 | 2 | First signed component low word. | `08:FD2B` |
| CX4 register window | $7F89 | 2 | Second signed component low word. | `08:FD30` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:FB20` | `26 FB` | `08` | `08:FB26` | `08:FB14` | Single blade motion phase 0. |
| `08:FB22` | `82 FB` | `08` | `08:FB82` | `08:FB14` | Single blade motion phase 2. |
| `08:FB24` | `95 FB` | `08` | `08:FB95` | `08:FB14` | Single blade motion phase 4. |
| `08:FBB5` | `BF FB` | `08` | `08:FBBF` | `08:FB97` | Single blade steering state 0. |
| `08:FBB7` | `CF FB` | `08` | `08:FBCF` | `08:FB97` | Single blade steering state 2. |
| `08:FBB9` | `F2 FB` | `08` | `08:FBF2` | `08:FB97` | Single blade steering state 4. |
| `08:FBBB` | `0C FC` | `08` | `08:FC0C` | `08:FB97` | Single blade steering state 6. |
| `08:FBBD` | `2E FC` | `08` | `08:FC2E` | `08:FB97` | Single blade steering state 8. |
| `08:FB52` | `68 A5` | `05` | `05:A568` | `08:FB51` | Bank $05 frame directory. |
| `08:FB57` | `B8 E0` | `06` | `06:E0B8` | `08:FB56` | Single collision center at (X,Y+1) with half extents 14 and 6. |
| `08:FB18` | `B8 C9 08` | encoded | `08:C9B8` | `08:FB17` | Invoke the shared effect helper. |
| `08:FB1C` | `59 D8 00` | encoded | `00:D859` | `08:FB1B` | Refresh visibility after the subroutine. |
| `08:FB7F` | `90 C6 08` | encoded | `08:C690` | `08:FB7E` | Initialize and fall through to the first spin-up visit. |
| `08:FB8D` | `90 C6 08` | encoded | `08:C690` | `08:FB8C` | Initialize selector zero. |
| `08:FB91` | `73 C6 08` | encoded | `08:C673` | `08:FB90` | Advance the current pose once. |
| `08:FB9B` | `0D FD` | `08` | `08:FD0D` | `08:FB9A` | Generate velocity and update the next speed. |
| `08:FB9E` | `AF D9 00` | encoded | `00:D9AF` | `08:FB9D` | Apply both velocity words to the fractional positions. |
| `08:FBA2` | `52 D7 08` | encoded | `08:D752` | `08:FBA1` | Offer contact using the preceding display latch. |
| `08:FBA6` | `13 D8 00` | encoded | `00:D813` | `08:FBA5` | Test the larger camera bounds even after contact. |
| `08:FBAC` | `67 DB 00` | encoded | `00:DB67` | `08:FBAB` | Clear the header and selected control fields. |
| `08:FBB1` | `73 C6 08` | encoded | `08:C673` | `08:FBB0` | Advance repeat script zero. |
| `08:FD26` | `83 26 7E` | encoded | `7E:2683` | `08:FD25` | Invoke the copied WRAM wrapper and return on completion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:FB12

Dispatch the single and finish both service calls even if the child retired.

```asm
; Source    M   X   Instruction       Interpretation
08:FB12   8   8   LDX $01           ; Use the even phase byte as a byte displacement.
08:FB14   8   8   JSR ($FB20,X)     ; Call a word from the three-entry bank $08 table.
08:FB17   8   8   JSL $08C9B8       ; Invoke the shared effect helper.
08:FB1B   8   8   JSL $00D859       ; Refresh visibility after the subroutine.
08:FB1F   8   8   RTL               ; Return to the caller.
```

### 08:FB26

Prepare the contact shape, turn target and starting pose.

```asm
; Source    M   X   Instruction       Interpretation
08:FB26   8   8   LDA #$02          ; Request spin-up.
08:FB28   8   8   STA $01           ; Store phase two.
08:FB2A   8   8   LDA $7F824F       ; Read object metadata for resource $4F.
08:FB2E   8   8   STA $18           ; Install it in the slot.
08:FB30   8   8   LDA $11           ; Read the caller-supplied attributes.
08:FB32   8   8   AND #$C0          ; Keep both orientation bits.
08:FB34   8   8   ORA $7F834F       ; Merge the cached resource attributes.
08:FB38   8   8   CLC               ; Clear carry.
08:FB39   8   8   ADC #$02          ; Apply the byte adjustment of two.
08:FB3B   8   8   STA $11           ; Commit the attributes.
08:FB3D   8   8   LDA #$06          ; Choose queue six.
08:FB3F   8   8   STA $12           ; Store the rendering queue.
08:FB41   8   8   LDA #$4F          ; Choose key $4F.
08:FB43   8   8   STA $10           ; Store the object resource.
08:FB45   8   8   LDA #$02          ; Load the common value two.
08:FB47   8   8   STA $26           ; Set base damage.
08:FB49   8   8   STA $27           ; Set the local live byte.
08:FB4B   8   8   STZ $28           ; Clear the prior response row.
08:FB4D   8   8   STZ $30           ; Clear the contact gate.
08:FB4F   8   8   REP #$20          ; Widen A for pointers and command inputs.
08:FB51  16   8   LDA #$A568        ; Load the frame directory.
08:FB54  16   8   STA $31           ; Store the bank $05 near pointer.
08:FB56  16   8   LDA #$E0B8        ; Load the wide single-shot descriptor.
08:FB59  16   8   STA $20           ; Store the bank $06 pointer.
08:FB5B  16   8   LDA #$01E0        ; Default to the right-facing climb target.
08:FB5E  16   8   STA $3B           ; Store the complete target word.
08:FB60  16   8   LDA #$0030        ; Start toward the right with heading $0030.
08:FB63  16   8   BIT $10           ; Test bit 6 of +$11 as V from the high byte.
08:FB65  16   8   BVS $08:FB6F      ; Keep both right-facing words if V is set.
08:FB67  16   8   LDA #$0120        ; Otherwise use climb target $0120.
08:FB6A  16   8   STA $3B           ; Override the target word.
08:FB6C  16   8   LDA #$00D0        ; Start toward the left with heading $00D0.
08:FB6F  16   8   STA $37           ; Store the chosen heading.
08:FB71  16   8   LDA #$0280        ; Begin at magnitude 640.
08:FB74  16   8   STA $39           ; Retain for the first actual projection.
08:FB76  16   8   SEP #$20          ; Restore byte width.
08:FB78   8   8   LDA #$4B          ; Load group $4B.
08:FB7A   8   8   STA $16           ; Set the animation group.
08:FB7C   8   8   LDA #$01          ; Choose script one.
08:FB7E   8   8   JSL $08C690       ; Initialize and fall through to the first spin-up visit.
```

### 08:FB82

Spin in place. Changing to the flight script consumes a duration unit.

```asm
; Source    M   X   Instruction       Interpretation
08:FB82   8   8   BIT $0F           ; Read N from the current marker.
08:FB84   8   8   BPL $08:FB90      ; Remain in spin-up while clear.
08:FB86   8   8   LDA #$04          ; Select the motion phase.
08:FB88   8   8   STA $01           ; Store phase four.
08:FB8A   8   8   LDA #$00          ; Use the repeating flight script.
08:FB8C   8   8   JSL $08C690       ; Initialize selector zero.
08:FB90   8   8   JSL $08C673       ; Advance the current pose once.
08:FB94   8   8   RTS               ; Return without a movement on this pass.
```

### 08:FB95

Steer and integrate before the contact and retirement checks.

```asm
; Source    M   X   Instruction       Interpretation
08:FB95   8   8   LDX $02           ; Read the secondary byte displacement.
08:FB97   8   8   JSR ($FBB5,X)     ; Call the selected steering subroutine in bank $08.
08:FB9A   8   8   JSR $FD0D         ; Generate velocity and update the next speed.
08:FB9D   8   8   JSL $00D9AF       ; Apply both velocity words to the fractional positions.
08:FBA1   8   8   JSL $08D752       ; Offer contact using the preceding display latch.
08:FBA5   8   8   JSL $00D813       ; Test the larger camera bounds even after contact.
08:FBA9   8   8   BCC $08:FBB0      ; Carry clear retains the shot.
08:FBAB   8   8   JSL $00DB67       ; Clear the header and selected control fields.
08:FBAF   8   8   RTS               ; Return through the effect and visibility tail.
```

### 08:FBB0

In-range motion completes its animation step.

```asm
; Source    M   X   Instruction       Interpretation
08:FBB0   8   8   JSL $08C673       ; Advance repeat script zero.
08:FBB4   8   8   RTS               ; Return to the effect and visibility calls.
```

### 08:FBBF

Seek the player's integer height before motion.

```asm
; Source    M   X   Instruction       Interpretation
08:FBBF   8   8   REP #$20          ; Use 16-bit coordinates.
08:FBC1  16   8   LDA $08           ; Current whole projectile Y.
08:FBC3  16   8   CMP $09E0         ; Compare against player Y.
08:FBC6  16   8   SEP #$20          ; Restore byte A without changing N.
08:FBC8   8   8   BMI $08:FBCE      ; Continue the original heading when the result is negative.
08:FBCA   8   8   LDA #$02          ; Otherwise enter the level turn.
08:FBCC   8   8   STA $02           ; The new state will execute next visit.
08:FBCE   8   8   RTS               ; Return before projection.
```

### 08:FBCF

Turn by two toward a zero low heading byte.

```asm
; Source    M   X   Instruction       Interpretation
08:FBCF   8   8   REP #$21          ; Clear carry and enable A16.
08:FBD1  16   8   LDA $37           ; Fetch heading.
08:FBD3  16   8   ADC #$0002        ; Add two for the left path.
08:FBD6  16   8   STA $37           ; Store the tentative angle.
08:FBD8  16   8   BIT $10           ; Test the right-facing attribute in V.
08:FBDA  16   8   BVC $08:FBE4      ; Keep the increment on the left.
08:FBDC  16   8   LDA $37           ; Reload the incremented heading.
08:FBDE  16   8   SEC               ; Start subtraction without borrow.
08:FBDF  16   8   SBC #$0004        ; Subtract four for net minus two.
08:FBE2  16   8   STA $37           ; Commit right-facing heading.
08:FBE4  16   8   LDA $37           ; Reload the final angle.
08:FBE6  16   8   AND #$00FF        ; Only the low byte controls this transition.
08:FBE9  16   8   SEP #$20          ; Restore A8.
08:FBEB   8   8   BNE $08:FBF1      ; Continue turning if the masked word was nonzero.
08:FBED   8   8   LDA #$04          ; Choose the column search.
08:FBEF   8   8   STA $02           ; Store phase four in the secondary field.
08:FBF1   8   8   RTS               ; Return to project the new heading.
```

### 08:FBF2

Wait for absolute integer X separation strictly below 32.

```asm
; Source    M   X   Instruction       Interpretation
08:FBF2   8   8   REP #$20          ; Enable A16.
08:FBF4  16   8   LDA $05           ; Read pre-move X.
08:FBF6  16   8   SEC               ; Begin subtraction without borrow.
08:FBF7  16   8   SBC $09DD         ; Subtract integer player X.
08:FBFA  16   8   BPL $08:FC00      ; Nonnegative differences skip negation.
08:FBFC  16   8   EOR #$FFFF        ; Complement the complete word.
08:FBFF  16   8   INC A             ; Increment to finish the absolute magnitude.
08:FC00  16   8   CMP #$0020        ; Compare against 32 pixels.
08:FC03  16   8   SEP #$20          ; Restore A8 preserving N.
08:FC05   8   8   BPL $08:FC0B      ; Nonnegative leaves the search active.
08:FC07   8   8   LDA #$06          ; Start climbing on the following visit.
08:FC09   8   8   STA $02           ; Publish steering offset six.
08:FC0B   8   8   RTS               ; Return with no immediate angle change.
```

### 08:FC0C

Continue the same signed turn until full-word equality.

```asm
; Source    M   X   Instruction       Interpretation
08:FC0C   8   8   REP #$21          ; Enable word A and clear carry.
08:FC0E  16   8   LDA $37           ; Read current heading.
08:FC10  16   8   ADC #$0002        ; Add two.
08:FC13  16   8   STA $37           ; Commit the tentative result.
08:FC15  16   8   BIT $10           ; Read horizontal facing in V.
08:FC17  16   8   BVC $08:FC21      ; Keep plus two on the left.
08:FC19  16   8   LDA $37           ; Reload the provisional heading.
08:FC1B  16   8   SEC               ; Set carry to avoid an extra borrow.
08:FC1C  16   8   SBC #$0004        ; Net minus two on the right.
08:FC1F  16   8   STA $37           ; Store the full result including wrap.
08:FC21  16   8   LDA $37           ; Read back the complete heading.
08:FC23  16   8   CMP $3B           ; Compare against the unmasked target.
08:FC25  16   8   SEP #$20          ; Restore A8 preserving Z.
08:FC27   8   8   BNE $08:FC2D      ; Keep turning unless all 16 bits agree.
08:FC29   8   8   LDA #$08          ; Choose a fixed heading.
08:FC2B   8   8   STA $02           ; Publish secondary offset eight.
08:FC2D   8   8   RTS               ; Return to projection.
```

### 08:FC2E

Hold the selected heading.

```asm
; Source    M   X   Instruction       Interpretation
08:FC2E   8   8   RTS               ; Return immediately. The caller still projects and moves.
```

### 08:FD0D

Project first, then increment magnitude and conditionally replace it.

```asm
; Source    M   X   Instruction       Interpretation
08:FD0D   8   8   REP #$20          ; Use A16 for the two input words.
08:FD0F  16   8   LDA $37           ; Load the current heading.
08:FD11  16   8   STA $7F80         ; Write its low word to the first CX4 input.
08:FD14  16   8   LDA $39           ; Read pre-increment magnitude.
08:FD16  16   8   STA $7F83         ; Write the second input low word.
08:FD19  16   8   SEP #$20          ; Return to A8.
08:FD1B   8   8   STZ $7F82         ; Zero-extend heading to 24 bits.
08:FD1E   8   8   STZ $7F85         ; Zero-extend magnitude to 24 bits.
08:FD21   8   8   LDA #$02          ; Select command page two.
08:FD23   8   8   LDY #$10          ; Choose command $10.
08:FD25   8   8   JSL $7E2683       ; Invoke the copied WRAM wrapper and return on completion.
08:FD29   8   8   REP #$20          ; Read two 16-bit result words.
08:FD2B  16   8   LDA $7F86         ; Take the first component low word.
08:FD2E  16   8   STA $1A           ; Store it as horizontal speed.
08:FD30  16   8   LDA $7F89         ; Take the second component low word.
08:FD33  16   8   EOR #$FFFF        ; Complement the second word.
08:FD36  16   8   INC A             ; Complete the 16-bit negation for a subtract-upward integrator.
08:FD37  16   8   STA $1C           ; Store the signed upward velocity.
08:FD39  16   8   LDA $39           ; Reload magnitude.
08:FD3B  16   8   CLC               ; Clear carry before incrementing.
08:FD3C  16   8   ADC #$0001        ; Increment with word wrap.
08:FD3F  16   8   CMP #$0300        ; Compare with $0300.
08:FD42  16   8   BPL $08:FD47      ; Nonnegative subtraction result keeps the increment.
08:FD44  16   8   LDA #$0500        ; Otherwise replace it with $0500.
08:FD47  16   8   STA $39           ; Commit magnitude for the next movement.
08:FD49  16   8   SEP #$20          ; Restore byte A.
08:FD4B   8   8   RTS               ; Return to the integrator.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-shared-08ea62.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `docs/bosses/review/X2-OverdriveBlade.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveBladeControl.cs`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/OverdriveBlade.cs`
- `XSharp.Tests/X2OverdriveBladeControlTests.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_bank07_snail_entry.py`
- `docs/parity/native-code/x2/x2-shared-08f152.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `tools/parity/native_cx4_bridge.py`
- `tools/parity/native_cx4_polar.py`
- `tools/parity/test_x2_bank29_serges.py`
- `tools/parity/test_x2_ostrich_blades.py`

## Open questions

- The neutral CP3 route emits at t974 into the retired $1318 slot. Initial origin is (5940,875), player (5944,939), camera (5880,792). Admission t975 starts group $4B selector one and advances it. T981 selects zero with one tick left. First movement t982 projects ($00D0,$0280) into (-533,+349) after the two native host conversions and integration. The threshold at player height is crossed by the pre-motion check on t1006. T1011 projects ($00DA,$051C), moves outside the left edge and retires. The retained coordinate is (5815 + 2/256,954 + 161/256). Its fractions survive the five-shot emission at t1108.
- The long route replays the argument writes only at the first host read. A second test attaches the same mathematical bridge directly during each start write. Both execute the ROM command segment with an analytic sine input and the loaded WRAM wrapper. Device busy timing, unrelated transformation output and final display are not inferred. Only arithmetic and controller state are compared here.
- In a separate controller test, keep the camera centered and align the target with the pre-movement origin. Visit eight first changes the steering byte. The level turn completes on visit 32, both grab the column on 33, and on 49 left reaches $0120 and holds while right reaches $FFE0 and continues against $01E0. Feed offsets ±31 and ±32 separately to exercise the exclusive horizontal threshold. A preserved low angle byte is insufficient to identify the final state.
- OverdriveBladeControl.Steer compares the complete final word. In the historical Project method the conditional selects $0500 for an increment reaching or exceeding $0300. The CPU stores $0500 for the negative comparison result at $0281 and keeps $0501 after the second projection. On the CP3 shot with the same stationary target, the first positions agree through visit eight. The post-projection magnitudes already differ there, 1280 and 641. First heading changes occur on visits 33 and 55. Retirement occurs on visits 37 and 64 in the CPU and managed probes respectively. The controlled neighborhood $02FE,$02FF,$0300 and the signed wrap cases show N after subtraction. This path does not reach those injected values.
