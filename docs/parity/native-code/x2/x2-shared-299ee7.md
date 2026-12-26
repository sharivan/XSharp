# X2 — Serges platform, paired end contacts and rider correction

Entry `$29:9EE7` at file offset `$149EE7` in the unheadered image. Actor $56 dispatches role two from $29:9AE2. With D at the platform and DBR=$06, +$0C names the body. The body requests role two at $29:9B3D. This platform requests role four using the other entry of the same allocator. Body +$37 bit 6 selects how the platform follows. With the bit set the platform takes body X and body Y plus 28 and skips the contact sequence. With it clear the platform resolves support and both end contacts at the old position, then takes body X while keeping its own Y. +$2C bit zero authorizes the subsequent displacement of the rider.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Phase offset. Body state six requests offset four for the following visit. | `29:9EE7`, `29:9F20` |
| Actor at D | +$0C | 2 | Body pointer, a low WRAM address. | `29:9F15`, `29:9F3A`, `29:9F56` |
| Actor at D | +$20 | 2 | Near rectangle. Center for support, two temporary end descriptors for damage. | `29:9F06`, `29:A0C4`, `29:A0CF`, `29:A0DA` |
| Actor at D | +$26 | 2 | Unit damage and nonzero contact gate. | `29:9EFD`, `29:9EFF` |
| Actor at D | +$2C | 1 | Support bit zero and bit seven suppressing a branch of the common resolver. | `29:9F3C`, `29:9F47`, `29:9F6D` |
| Actor at D | +$05 | 2 | Integer X copied every live update after contact logic. | `29:9F5B` |
| Actor at D | +$08 | 2 | Integer Y only copied and adjusted when body flag $40 is set. | `29:9F69` |
| Body via +$0C | +$37 | 1 | Bit 7 selects sequence eight, bit zero otherwise selects seven, and bit 6 locks the platform beneath the body. | `29:9F23`, `29:9F2F`, `29:9F3E`, `29:9F5D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:9EEC` | `F2 9E` | `29` | `29:9EF2` | `29:9EE9` | Phase offset 0. |
| `29:9EEE` | `13 9F` | `29` | `29:9F13` | `29:9EE9` | Phase offset 2. |
| `29:9EF0` | `7D 9F` | `29` | `29:9F7D` | `29:9EE9` | Phase offset 4. |
| `29:A0D8` | `CF D8` | `06` | `06:D8CF` | `29:A0D7` | Near rectangle for the central support or one of its two ends. |
| `29:A0C2` | `D3 D8` | `06` | `06:D8D3` | `29:A0C1` | Near rectangle for the central support or one of its two ends. |
| `29:A0CD` | `D7 D8` | `06` | `06:D8D7` | `29:A0CC` | Near rectangle for the central support or one of its two ends. |
| `29:9EF3` | `22 DA 00` | encoded | `00:DA22` | `29:9EF2` | Common type 3 header setup. |
| `29:9EF7` | `DE 9E` | `29` | `29:9EDE` | `29:9EF6` | Adjust the shared attribute byte. |
| `29:9F0B` | `4D 9E` | `29` | `29:9E4D` | `29:9F0A` | Request a second $56 actor with role four. |
| `29:9F10` | `86 A2` | `29` | `29:A286` | `29:9F0F` | Initialize the control cursor through $08:C690. |
| `29:9F2B` | `86 A2` | `29` | `29:A286` | `29:9F2A` | Preserve status through the initializer. |
| `29:9F38` | `86 A2` | `29` | `29:A286` | `29:9F37` | Reinitialize even on consecutive matching visits. |
| `29:9F4A` | `7F CC 08` | encoded | `08:CC7F` | `29:9F49` | Resolve central support with the old integer position. |
| `29:9F4E` | `51 D6 08` | encoded | `08:D651` | `29:9F4D` | Publish horizontal contact flags. |
| `29:9F52` | `BF A0` | `29` | `29:A0BF` | `29:9F51` | Test both side rectangles and restore the default. |
| `29:9F73` | `2E CD 08` | encoded | `08:CD2E` | `29:9F72` | Add the platform’s integer displacement since the $00:D211 snapshot to the player. |
| `29:9F77` | `8B A2` | `29` | `29:A28B` | `29:9F76` | Advance animation once. |
| `29:9F7A` | `59 D8 00` | encoded | `00:D859` | `29:9F79` | Tail to camera admission. |
| `29:9F7E` | `5C DB 00` | encoded | `00:DB5C` | `29:9F7D` | Tail to the common type 3 clear. |
| `29:A0C7` | `52 D7 08` | encoded | `08:D752` | `29:A0C6` | Use the standard contact service and its receiver gates. |
| `29:A0D2` | `52 D7 08` | encoded | `08:D752` | `29:A0D1` | Recheck the same gates after the first end has had a chance to hit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:9E4D

Second entry of the linked actor producer documented with introductory shot $27

```asm
; Source    M   X   Instruction       Interpretation
29:9E4D   8   8   LDA #$04          ; Choose role four for the next child of this platform.
29:9E4F   8   8   STA $0000         ; Scratch $0000 holds the role through the free-slot search.
29:9E52   8   8   BRA $29:9E59      ; Reuse the allocator that stores D in child +$0C and this record’s +$0C in child +$3A.
```

### 29:9EE7

Platform phase offset dispatch

```asm
; Source    M   X   Instruction       Interpretation
29:9EE7   8   8   LDX $01           ; Load byte offset zero, two or four.
29:9EE9   8   8   JMP ($9EEC,X)     ; Local words select setup, tracking or release.
```

### 29:9EF2

Set up a moving platform and request its companion

```asm
; Source    M   X   Instruction       Interpretation
29:9EF2   8   8   JSL $00DA22       ; Common type 3 header setup.
29:9EF6   8   8   JSR $9EDE         ; Adjust the shared attribute byte.
29:9EF9   8   8   STZ $12           ; Reset the local list selector.
29:9EFB   8   8   LDA #$01          ; Set unit values for the contact path.
29:9EFD   8   8   STA $27           ; Enable the +$27 gate.
29:9EFF   8   8   STA $26           ; Raw damage one.
29:9F01   8   8   REP #$20          ; Widen A for the near pointer.
29:9F03  16   8   LDA #$D8CF        ; Default rectangle in bank $06.
29:9F06  16   8   STA $20           ; Store the center descriptor.
29:9F08  16   8   SEP #$20          ; Restore byte A.
29:9F0A   8   8   JSR $9E4D         ; Request a second $56 actor with role four.
29:9F0D   8   8   LDA #$07          ; Select sequence seven.
29:9F0F   8   8   JSR $A286         ; Initialize the control cursor through $08:C690.
29:9F12   8   8   RTL               ; Wait for a later visit before tracking.
```

### 29:9F13

Read the body state and schedule deferred removal

```asm
; Source    M   X   Instruction       Interpretation
29:9F13   8   8   REP #$10          ; Use word X for the low WRAM owner.
29:9F15   8  16   LDX $0C           ; Body address from the platform parent link.
29:9F17   8  16   LDA $0001,X       ; Fetch byte state +$01.
29:9F1A   8  16   CMP #$06          ; Only six schedules release here.
29:9F1C   8  16   BNE $29:9F23      ; Keep processing for any other value.
29:9F1E   8  16   LDA #$04          ; Choose release offset four.
29:9F20   8  16   STA $01           ; Keep the slot occupied until its next dispatch.
29:9F22   8  16   RTL               ; Return with X still 16-bit along this edge.
```

### 29:9F23

Bit seven takes precedence

```asm
; Source    M   X   Instruction       Interpretation
29:9F23   8  16   LDA $0037,X       ; Read the parent flags.
29:9F26   8  16   BPL $29:9F2F      ; Nonnegative continues to bit zero.
29:9F28   8  16   LDA #$08          ; Choose cursor sequence eight.
29:9F2A   8  16   JSR $A286         ; Preserve status through the initializer.
29:9F2D   8  16   BRA $29:9F3A      ; Skip the lower-priority test.
```

### 29:9F2F

Bit zero selects seven and bit six gates interactions

```asm
; Source    M   X   Instruction       Interpretation
29:9F2F   8  16   LDA $0037,X       ; Re-read parent +$37.
29:9F32   8  16   LSR A             ; Move bit zero into carry.
29:9F33   8  16   BCC $29:9F3A      ; Clear leaves the existing sequence alone.
29:9F35   8  16   LDA #$07          ; Select cursor seven.
29:9F37   8  16   JSR $A286         ; Reinitialize even on consecutive matching visits.
29:9F3A   8  16   LDX $0C           ; Refresh word X from the parent link.
29:9F3C   8  16   STZ $2C           ; Clear the support flags for this visit.
29:9F3E   8  16   BIT $0037,X       ; BIT copies bit six to V.
29:9F41   8  16   BVS $29:9F54      ; Skip all four contact calls while V is set.
```

### 29:9F43

Resolve support and then inspect the ends before following the parent

```asm
; Source    M   X   Instruction       Interpretation
29:9F43   8  16   SEP #$10          ; Return to byte indices.
29:9F45   8   8   LDA #$80          ; Prepare the high-bit control for the shared solid resolver.
29:9F47   8   8   STA $2C           ; On top contact the resolver can also set bit zero.
29:9F49   8   8   JSL $08CC7F       ; Resolve central support with the old integer position.
29:9F4D   8   8   JSL $08D651       ; Publish horizontal contact flags.
29:9F51   8   8   JSR $A0BF         ; Test both side rectangles and restore the default.
```

### 29:9F54

Take parent X unconditionally and Y only in lock mode

```asm
; Source    M   X   Instruction       Interpretation
29:9F54   8   8   REP #$30          ; Force both widths to words. The direct branch from $9F41 arrives with X already wide.
29:9F56  16  16   LDX $0C           ; Reload body address.
29:9F58  16  16   LDA $0005,X       ; Body integer X.
29:9F5B  16  16   STA $05           ; Leave the platform X fraction intact.
29:9F5D  16  16   BIT $0036,X       ; Word BIT samples bit 6 of the high byte, body +$37.
29:9F60  16  16   BVC $29:9F6B      ; Retain the current Y when it is clear.
29:9F62  16  16   LDA $0008,X       ; Read body integer Y.
29:9F65  16  16   CLC               ; Clear carry explicitly.
29:9F66  16  16   ADC #$001C        ; Follow 28 pixels below the body.
29:9F69  16  16   STA $08           ; Store word Y without copying its fraction.
29:9F6B  16  16   SEP #$30          ; Both widths back to bytes.
```

### 29:9F6D

Carry a rider and advance the platform control cursor

```asm
; Source    M   X   Instruction       Interpretation
29:9F6D   8   8   LDA $2C           ; Test this visit’s support byte.
29:9F6F   8   8   LSR A             ; C receives bit zero.
29:9F70   8   8   BCC $29:9F76      ; Skip displacement when no rider was latched.
29:9F72   8   8   JSL $08CD2E       ; Add the platform’s integer displacement since the $00:D211 snapshot to the player.
29:9F76   8   8   JSR $A28B         ; Advance animation once.
29:9F79   8   8   JML $00D859       ; Tail to camera admission.
```

### 29:9F7D

Release on a later visit

```asm
; Source    M   X   Instruction       Interpretation
29:9F7D   8   8   JML $00DB5C       ; Tail to the common type 3 clear.
```

### 29:A0BF

Temporarily install the negative-X end

```asm
; Source    M   X   Instruction       Interpretation
29:A0BF   8   8   REP #$10          ; Widen X only.
29:A0C1   8  16   LDX #$D8D3        ; Offset (-19,-1), extents (5,6), before orientation.
29:A0C4   8  16   STX $20           ; Replace the center rectangle.
29:A0C6   8  16   JSL $08D752       ; Use the standard contact service and its receiver gates.
```

### 29:A0CA

Repeat the test for positive X

```asm
; Source    M   X   Instruction       Interpretation
29:A0CA   8   8   REP #$10          ; Restore word indices after the first call.
29:A0CC   8  16   LDX #$D8D7        ; Offset (+19,-1) with the same extents.
29:A0CF   8  16   STX $20           ; Select the other box.
29:A0D1   8  16   JSL $08D752       ; Recheck the same gates after the first end has had a chance to hit.
```

### 29:A0D5

Restore the central support descriptor

```asm
; Source    M   X   Instruction       Interpretation
29:A0D5   8   8   REP #$10          ; Prepare another pointer.
29:A0D7   8  16   LDX #$D8CF        ; Offset (0,-1), extents (16,8).
29:A0DA   8  16   STX $20           ; Restore the default, irrespective of which end made contact.
29:A0DC   8  16   SEP #$10          ; Restore byte indices.
29:A0DE   8   8   RTS               ; Return to the position update.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-fa37-25.md`
- `docs/parity/native-code/x2/x2-pool-fa37-26.md`
- `docs/parity/native-code/x2/x2-pool-fa37-27.md`
- `docs/parity/native-code/x2/x2-actor-1c.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_serges.py`

## Open questions

- Stage 01 row 116 with $1FD7=$21 admits the selector at $0D18 and the body at $0D58. The body setup requests the platform at $0D98. Visit one of descent initializes it, requests the role-four actor at $0DD8 and the same ascending scan initializes that actor. The control at $29:9F81 checks a different owner for retirement. See $29:A0E3 for player and resource boundaries.
- Controlled contact uses platform (4048,683), next body (4051,601), descriptor $A153 and HP 16. Centered at Y=661 the player follows the three-pixel change. At 660 the player stays at X=4048. With body bit 6 set the platform instead goes to (4051,629) without support. In the same fixture at Y=683, starting player X offsets from -32 to 32 lead to one point of damage only for [-30,-2] and [2,30] after the preceding horizontal push. These are post-resolution observations. They are not raw hitbox widths.
- Sequence seven and eight select cursors $BF81 and $BF86. Flag $81 selects eight because bit 7 wins over bit zero. Body state six schedules removal but the platform stays allocated until another dispatch. The reviewed X2BossesModule has no $56 actor registration. Check support order, box restoration and delayed removal in a future implementation. The event and linkage are specific to X2.
