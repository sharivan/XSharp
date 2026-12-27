# X2 — Pararoid center armor, lethal signal and one-visit pose delay

Entry `$04:89E9` at file offset `$0209E9` in the unheadered image. X2 USA. Type-three ID $14 subtype four reaches this near routine through $04:8334. The first room's chassis owns a separate center at $0E58, linked back to $0D58 by +$33. D is the center, DBR=$06, M8/X8 and binary arithmetic. Byte +$01 selects initialization, attachment or clear. The center copies the current integers directly. Several ID $15 parts instead use delayed position samples. After weapon and contact checks, +$02 consumes a previously posted pose or compares the chassis pose bytes. The wrapper calls both $08:C9B8 and $00:D859 even after a clear. RTS normally leaves D unchanged and byte widths. Submission to the display path is independent of a successful hit and does not prove visible pixels.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Lifecycle zero, two or four. | `04:89E9`, `04:8A43` |
| Actor at D | +$02 | 1 | Pending pose as a byte offset. Offset eight skips selector replacement. | `04:8A43`, `04:8A84`, `04:8AA8`, `04:8AC6` |
| Actor at D | +$05 | 2 | Integer X taken from the live chassis. | `04:8A48` |
| Actor at D | +$08 | 2 | Integer Y taken from the live chassis. | `04:8A4D` |
| Actor at D | +$10 | 1 | Dynamic key $1F. | `04:8A27`, `04:89EE` |
| Actor at D | +$11 | 1 | Parent attributes at attachment, then palette mask on hit. | `04:8A1D`, `04:8A35`, `04:8A54`, `04:8A60` |
| Actor at D | +$12 | 1 | Display group four. | `04:8A21`, `04:89F2` |
| Actor at D | +$16 | 1 | Sheet $23. | `04:8A2B`, `04:8A2F` |
| Actor at D | +$20 | 2 | Contact record offset under DBR=$06. | `04:8A0F`, `04:8A58`, `04:8A80` |
| Actor at D | +$26 | 1 | Contact damage two. | `04:8A19`, `04:8A80` |
| Actor at D | +$27 | 1 | Thirty HP at initialization. Bits 0..6 represent the remaining health after a hit. | `04:8A15`, `04:8A62` |
| Actor at D | +$28 | 1 | Response class five before the separate activation signal. | `04:8A03`, `04:8A58` |
| Actor at D | +$31 | 2 | Offset into the dynamic resource directory. | `04:8A0A`, `04:89EE` |
| Actor at D | +$33 | 2 | Pointer to ID $14 chassis in mirrored low WRAM. | `04:8A39`, `04:8A74`, `04:8A9C` |
| Chassis at X | +$37 | 1 | Current pose stored by $04:8B42. | `04:8A9E` |
| Chassis at X | +$38 | 1 | Previous pose, compared as a byte. | `04:8AA1` |
| Chassis at X | +$39 | 1 | Bit zero records lethal armor contact. | `04:8A76`, `04:8A7B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:89F7` | `FD 89` | `04` | `04:89FD` | `04:89EB` | Initialize center armor. |
| `04:89F9` | `33 8A` | `04` | `04:8A33` | `04:89EB` | Follow chassis and check damage. |
| `04:89FB` | `D2 8A` | `04` | `04:8AD2` | `04:89EB` | Clear center header. |
| `04:8A8E` | `9A 8A` | `04` | `04:8A9A` | `04:8A86` | Sample chassis pose. |
| `04:8A90` | `AB 8A` | `04` | `04:8AAB` | `04:8A86` | Select four. |
| `04:8A92` | `B4 8A` | `04` | `04:8AB4` | `04:8A86` | Select one. |
| `04:8A94` | `BD 8A` | `04` | `04:8ABD` | `04:8A86` | Select two. |
| `04:8A96` | `C6 8A` | `04` | `04:8AC6` | `04:8A86` | Keep the current script. |
| `04:8A98` | `C9 8A` | `04` | `04:8AC9` | `04:8A86` | Select three. |
| `04:8A08` | `23 A5` | `05` | `05:A523` | `04:8A07` | Bank-five dynamic resource offset stored at +$31. |
| `04:8A0D` | `C5 C3` | `06` | `06:C3C5` | `04:8A0C` | Center descriptor used for weapon and player contact. |
| `04:89EF` | `B8 C9 08` | encoded | `08:C9B8` | `04:89EE` | Resolve any pending dynamic sprite update. |
| `04:89F3` | `59 D8 00` | encoded | `00:D859` | `04:89F2` | Try the normal camera-window submission, including on a clear visit. |
| `04:89FE` | `22 DA 00` | encoded | `00:DA22` | `04:89FD` | Apply shared ID defaults and set lifecycle two. |
| `04:8A30` | `90 C6 08` | encoded | `08:C690` | `04:8A2F` | Install the first record. The shared tail also advances it this visit. |
| `04:8A59` | `9A D7 08` | encoded | `08:D79A` | `04:8A58` | Scan live player weapon records. |
| `04:8A69` | `F0 E0 08` | encoded | `08:E0F0` | `04:8A68` | Call the common destruction effect and its command request. |
| `04:8A6F` | `1E 85 00` | encoded | `00:851E` | `04:8A6E` | Enqueue the command before posting the chassis signal. |
| `04:8A81` | `52 D7 08` | encoded | `08:D752` | `04:8A80` | Call the contact service even on a lethal visit. |
| `04:8A8A` | `73 C6 08` | encoded | `08:C673` | `04:8A89` | Tick the animation on every active return. |
| `04:8AAE` | `90 C6 08` | encoded | `08:C690` | `04:8AAD` | Install the selected animation. |
| `04:8AB7` | `90 C6 08` | encoded | `08:C690` | `04:8AB6` | Install the selected animation. |
| `04:8AC0` | `90 C6 08` | encoded | `08:C690` | `04:8ABF` | Install the selected animation. |
| `04:8ACC` | `90 C6 08` | encoded | `08:C690` | `04:8ACB` | Install the selected animation. |
| `04:8AD3` | `5C DB 00` | encoded | `00:DB5C` | `04:8AD2` | Clear the three header words through the returning helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:89E9

Lifecycle dispatch. Presentation is outside the lifecycle call.

```asm
; Source    M   X   Instruction       Interpretation
04:89E9   8   8   LDX $01           ; Load the byte lifecycle offset.
04:89EB   8   8   JSR ($89F7,X)     ; Call the corresponding near routine through the bank-four table.
04:89EE   8   8   JSL $08C9B8       ; Resolve any pending dynamic sprite update.
04:89F2   8   8   JSL $00D859       ; Try the normal camera-window submission, including on a clear visit.
04:89F6   8   8   RTS               ; Return to the ID $14 wrapper.
```

### 04:89FD

Initialize the independent damage receiver and fall into attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:89FD   8   8   JSL $00DA22       ; Apply shared ID defaults and set lifecycle two.
04:8A01   8   8   LDA #$05          ; Initial response class five.
04:8A03   8   8   STA $28           ; Store it until chassis activation replaces it with three.
04:8A05   8   8   REP #$20          ; Select word A.
04:8A07  16   8   LDA #$A523        ; Load the dynamic resource offset.
04:8A0A  16   8   STA $31           ; Store $A523 for the bank-five dynamic lookup.
04:8A0C  16   8   LDA #$C3C5        ; Load the collision descriptor offset.
04:8A0F  16   8   STA $20           ; Store $C3C5 for DBR=$06.
04:8A11  16   8   SEP #$20          ; Restore byte A.
04:8A13   8   8   LDA #$1E          ; Prepare decimal 30.
04:8A15   8   8   STA $27           ; Set independent armor HP.
04:8A17   8   8   LDA #$02          ; Load two.
04:8A19   8   8   STA $26           ; Set contact damage.
04:8A1B   8   8   LDA #$01          ; Prepare flag mask one.
04:8A1D   8   8   TRB $11           ; Clear bit zero of the inherited attributes.
04:8A1F   8   8   LDA #$04          ; Load group four.
04:8A21   8   8   STA $12           ; Set the display group.
04:8A23   8   8   STZ $18           ; Clear the local byte at +$18.
04:8A25   8   8   LDA #$1F          ; Select dynamic key $1F.
04:8A27   8   8   STA $10           ; Publish the key.
04:8A29   8   8   LDA #$23          ; Select sheet $23.
04:8A2B   8   8   STA $16           ; Bind the sheet for subsequent poses.
04:8A2D   8   8   LDA #$04          ; Start at selector four.
04:8A2F   8   8   JSL $08C690       ; Install the first record. The shared tail also advances it this visit.
```

### 04:8A33

Trust the slot pointer and test its leading word before copying the current coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:8A33   8   8   LDA $35           ; Read the local attribute mask.
04:8A35   8   8   TSB $11           ; Merge it temporarily. The parent byte replaces it below.
04:8A37   8   8   REP #$30          ; Use word accumulator and indexes.
04:8A39  16  16   LDX $33           ; Load the chassis pointer in X.
04:8A3B  16  16   LDA $0000,X       ; Read both header bytes at once.
04:8A3E  16  16   BNE $04:8A45      ; Any nonzero word skips the retirement request.
04:8A40  16  16   LDA #$0004        ; Schedule lifecycle four with a zero action.
04:8A43  16  16   STA $01           ; Write +$01 and +$02 as one word.
04:8A45  16  16   LDA $0005,X       ; Load chassis integer X even on the retirement path.
04:8A48  16  16   STA $05           ; Retain the center's own fraction at +$04.
04:8A4A  16  16   LDA $0008,X       ; Load chassis integer Y.
04:8A4D  16  16   STA $08           ; Retain the center's own fraction at +$07.
04:8A4F  16  16   SEP #$20          ; Narrow only A.
04:8A51   8  16   LDA $0011,X       ; Fetch the entire parent attribute byte.
04:8A54   8  16   STA $11           ; Replace local attributes.
04:8A56   8  16   SEP #$10          ; Return indexes to byte width.
```

### 04:8A58

Weapon check and lethal notification. The branch at $8A5C consumes Z from the helper.

```asm
; Source    M   X   Instruction       Interpretation
04:8A58   8   8   JSL $08D79A       ; Scan live player weapon records.
04:8A5C   8   8   BEQ $04:8A80      ; Z set skips the hit handling.
04:8A5E   8   8   LDA #$0E          ; Mask the three palette bits.
04:8A60   8   8   TRB $11           ; Clear those bits on a reported hit.
04:8A62   8   8   LDA $27           ; Load the returned health byte.
04:8A64   8   8   AND #$7F          ; Ignore the high hit marker.
04:8A66   8   8   BNE $04:8A80      ; Positive low HP skips destruction.
04:8A68   8   8   JSL $08E0F0       ; Call the common destruction effect and its command request.
04:8A6C   8   8   LDA #$24          ; Prepare command $24.
04:8A6E   8   8   JSL $00851E       ; Enqueue the command before posting the chassis signal.
04:8A72   8   8   REP #$10          ; Widen X and Y.
04:8A74   8  16   LDX $33           ; Re-read the linked chassis pointer.
04:8A76   8  16   LDA $0039,X       ; Fetch the current signal byte.
04:8A79   8  16   ORA #$01          ; Set bit zero without clearing other bits.
04:8A7B   8  16   STA $0039,X       ; Post the lethal signal to the earlier chassis slot.
04:8A7E   8  16   SEP #$10          ; Restore byte indexes.
```

### 04:8A80

Common contact and pose tail.

```asm
; Source    M   X   Instruction       Interpretation
04:8A80   8   8   JSL $08D752       ; Call the contact service even on a lethal visit.
04:8A84   8   8   LDX $02           ; Fetch the local pending pose displacement.
04:8A86   8   8   JSR ($8A8E,X)     ; Dispatch through the six-word pose table.
04:8A89   8   8   JSL $08C673       ; Tick the animation on every active return.
04:8A8D   8   8   RTS               ; Return near for the dynamic and display calls.
```

### 04:8A9A

Offset zero samples the parent once.

```asm
; Source    M   X   Instruction       Interpretation
04:8A9A   8   8   REP #$10          ; Widen indexes while keeping byte A.
04:8A9C   8  16   LDX $33           ; Fetch the parent slot.
04:8A9E   8  16   LDA $0037,X       ; Load its current pose.
04:8AA1   8  16   CMP $0038,X       ; Compare with its previous pose.
04:8AA4   8  16   SEP #$10          ; Restore byte indexes without changing Z.
04:8AA6   8   8   BEQ $04:8AAA      ; Equality leaves the local displacement zero.
04:8AA8   8   8   STA $02           ; On a difference post the current pose for the next visit.
04:8AAA   8   8   RTS               ; Return to the common tick.
```

### 04:8AAB

Apply the pending idle.

```asm
; Source    M   X   Instruction       Interpretation
04:8AAB   8   8   LDA #$04          ; Load selector 4.
04:8AAD   8   8   JSL $08C690       ; Install the selected animation.
04:8AB1   8   8   STZ $02           ; Return the pending pose to zero.
04:8AB3   8   8   RTS               ; Return to the common tick.
```

### 04:8AB4

Apply the pending first movement pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8AB4   8   8   LDA #$01          ; Load selector 1.
04:8AB6   8   8   JSL $08C690       ; Install the selected animation.
04:8ABA   8   8   STZ $02           ; Return the pending pose to zero.
04:8ABC   8   8   RTS               ; Return to the common tick.
```

### 04:8ABD

Apply the pending second movement pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8ABD   8   8   LDA #$02          ; Load selector 2.
04:8ABF   8   8   JSL $08C690       ; Install the selected animation.
04:8AC3   8   8   STZ $02           ; Return the pending pose to zero.
04:8AC5   8   8   RTS               ; Return to the common tick.
```

### 04:8AC9

Apply the pending third movement pose.

```asm
; Source    M   X   Instruction       Interpretation
04:8AC9   8   8   LDA #$03          ; Load selector 3.
04:8ACB   8   8   JSL $08C690       ; Install the selected animation.
04:8ACF   8   8   STZ $02           ; Return the pending pose to zero.
04:8AD1   8   8   RTS               ; Return to the common tick.
```

### 04:8AC6

Offset eight consumes the request without changing the script.

```asm
; Source    M   X   Instruction       Interpretation
04:8AC6   8   8   STZ $02           ; Reset the pending pose only.
04:8AC8   8   8   RTS               ; Return for a normal animation tick.
```

### 04:8AD2

Lifecycle four leaves both wrapper calls in place.

```asm
; Source    M   X   Instruction       Interpretation
04:8AD2   8   8   JSL $00DB5C       ; Clear the three header words through the returning helper.
04:8AD6   8   8   RTS               ; Return to the dynamic request and camera submission.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-048516.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-01c8b7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `tools/parity/test_x2_bank04_pararoid.py`
- `XSharp.Tests/Fixtures/Enemies/pararoid-s38-junk.csv`
- `tests/XSharp.LevelSmoke/PararoidS38Smoke.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Tests/PararoidS38ComponentTests.cs`
- `tools/parity/test_x2_pararoid_release.py`

## Open questions

- With parent facing byte $40, supplied local flags $1F at +$35 and retained fractions (127,64), the parent copy at $04:8A54 wins even on the initializing visit. The initial damage row is five. It becomes three through the chassis signal at $04:8525. A stale high header byte prevents the center from seeing a missing chassis. A zero parent word sets lifecycle four and action zero, then still copies coordinates and calls both interaction services. The next turn clears the center. If inside the display window it can leave +$0E=$81 although the header is already zero.
- The pose regression posts offsets 2, 4, 6, 8 and 10 on distinct visits. They bind selectors 4, 1, 2, no replacement, and 3 on the following turn. In the tested sequence the script pointers after that second tick are $2F:B56D, B549, B554, B554 and B559, with counters 15, 7, 3, 1 and 1. PararoidS38ComponentMotion.Advance has the same delay and mapping for its $84 adapter tag. This action is separate from the body pose and from decorative ID $15 subtype four.
- Use the stage-one combat fixture at (3024,406 + 128/256) and an ID $02 shot at (2996,406), descriptor $06:B5EA. The body is visited first. In the controlled $00:D1C1 scan the live center with ten HP receives the hit, posts the destruction effect then sets bit zero at chassis +$39. With eleven HP it retains one and never posts that bit. The attacker changes to action six or eight respectively. The body HP stays 36. The effect is independent of the timing of the later $0E request. At t0 the chassis has already taken its turn so it first sees the new bit at t1.
- PararoidS38Armor.OnBreak suppresses contact and starts a timer. PararoidS38Components uses armor health to control visibility of its separate center visual. The native receiver continues dispatching through $00:D859 while attached after lethal contact and through the header clear. Compare actual list consumption and priority before inferring a visible discrepancy. The native-chassis-detach comparison addresses the controller transition only. Check additional weapons, reversed slot orders, room two and the other games independently.
