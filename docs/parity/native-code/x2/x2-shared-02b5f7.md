# X2 — Opening actor $13, Scrambler conversion and the alternative Mecha Arm target

Entry `$02:B5F7` at file offset `$0135F7` in the unheadered image. Stage 0 event 38 ($29:D516) constructs controller $06 through marker $07. Its middle item ($09, selector two) allocates a type 3 ID $13 at $07:F2C6. After the previously reviewed $02:B5DB prefix writes $7F:CD70[group]=2 and increments $1F61, this continuation initializes the body. The normal caller at $00:D1C1 uses byte A and indexes, D at the body, DBR=$06 and binary arithmetic. The item supplies motion until the actor changes in place to Scrambler or the claw takes over. A surviving weapon hit sets group bit two. This inhibits the phase-eight conversion and permits the item to carry the body into range of the Mecha Arm at event 44 ($29:D546).

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $13 | +$01 | 1 | Main phase two for active, four for retirement, zero after conversion. | `02:B674`, `02:B722`, `02:B745` |
| Type 3 ID $13 | +$02 | 1 | Action offset 0, 2, 4, 6 or 8. In phase four this becomes the retirement substep. | `02:B616`, `02:B67C`, `02:B682`, `02:B6FE`, `02:B712`, `02:B719`, `02:B76B`, `02:B790` |
| Type 3 ID $13 | +$05 | 2 | Owner integer X while following. | `02:B6AC` |
| Type 3 ID $13 | +$08 | 2 | Owner integer Y minus 28 while following. | `02:B6B5` |
| Type 3 ID $13 | +$0A | 2 | ID and parameter rewritten to $0A and one on conversion. | `02:B720`, `02:B73A` |
| Type 3 ID $13 | +$11 | 1 | Attributes merged from the saved byte, then masked on a surviving hit. | `02:B614`, `02:B625` |
| Type 3 ID $13 | +$12 | 1 | Submission selector six. | `02:B601` |
| Type 3 ID $13 | +$1A | 4 | Horizontal and upward signed speed words on release. | `02:B782`, `02:B784` |
| Type 3 ID $13 | +$1E | 2 | Vertical and horizontal acceleration bytes. | `02:B78A`, `02:B78C` |
| Type 3 ID $13 | +$20 | 2 | Collision descriptor pointer relative to DBR $06. | `02:B6E1` |
| Type 3 ID $13 | +$26 | 1 | Contact damage two. | `02:B5FD` |
| Type 3 ID $13 | +$27 | 1 | HP starts at zero and becomes four at the early stops. | `02:B5F9`, `02:B6CA` |
| Type 3 ID $13 | +$30 | 1 | Weapon test inhibition before the owner phase is nonzero. | `02:B605`, `02:B63E`, `02:B6CC` |
| Type 3 ID $13 | +$33 | 2 | Original middle item pointer. | `02:B637`, `02:B6A7` |
| Type 3 ID $13 | +$35 | 1 | Saved attributes. | `02:B612` |
| Type 3 ID $13 | +$36 | 1 | Index of the group byte in long WRAM. | `02:B627`, `02:B664`, `02:B6F2`, `02:B704`, `02:B728`, `02:B75B` |
| Type 3 ID $13 | +$38 | 1 | Cleared on initialization. Later semantics unresolved. | `02:B5F7` |
| Owner item via X | +$02 | 1 | Item action offset participates in contact admission. | `02:B649` |
| Owner item via X | +$26 | 1 | Wait timer. Exactly one enables the descriptor and conversion decisions. | `02:B6CE` |
| Owner item via X | +$2A | 1 | Nonzero stop indication. | `02:B6B9` |
| Owner item via X | +$2B | 1 | Even stop phase doubles as an offset to the descriptor table. | `02:B639`, `02:B642`, `02:B6BE`, `02:B6D7` |
| Shared WRAM | $7F:CD6A | 2 | Selected target address, distinct from actual grip. | `02:B69A`, `02:B74C`, `02:B770` |
| Shared WRAM | $7F:CD6C | 1 | Grip latch required for the early follow-to-hold route. | `02:B691` |
| Shared WRAM | $7F:CD70,X | 1 | Group bits $02 present, $04 wounded, $08 converted. Later retention varies by acquisition route. | `02:B629`, `02:B62F`, `02:B66E`, `02:B6F4`, `02:B70C`, `02:B734`, `02:B765` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:B685` | `8F B6` | `02` | `02:B68F` | `02:B618` | Follow or notice the grip. |
| `02:B687` | `1E B7` | `02` | `02:B71E` | `02:B618` | Convert this slot to Scrambler. |
| `02:B689` | `3D B7` | `02` | `02:B73D` | `02:B618` | Wait in camera range for a target pointer. |
| `02:B68B` | `6E B7` | `02` | `02:B76E` | `02:B618` | Wait for the pointer to change. |
| `02:B68D` | `93 B7` | `02` | `02:B793` | `02:B618` | Test terrain and advance the fall. |
| `02:B60A` | `90 C6 08` | encoded | `08:C690` | `02:B609` | Initialize script nine in the group installed by $00:DA22. |
| `02:B61C` | `9A D7 08` | encoded | `08:D79A` | `02:B61B` | Resolve weapon overlaps after the action even when the action changes the ID or main phase. |
| `02:B653` | `52 D7 08` | encoded | `08:D752` | `02:B652` | Run the shared contact service. |
| `02:B657` | `59 D8 00` | encoded | `00:D859` | `02:B656` | Submit through $00:D859. Skipping the contact call can also arrive with X16. This jump has fixed width. |
| `02:B65B` | `F0 E0 08` | encoded | `08:E0F0` | `02:B65A` | Request the standard impact effect and its command. |
| `02:B661` | `F5 DF 08` | encoded | `08:DFF5` | `02:B660` | Run the shared drop routine with index zero. |
| `02:B73E` | `13 D8 00` | encoded | `00:D813` | `02:B73D` | Use the shared [-64,320) by [-64,288) retention rectangle. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C389` | `034389` | `02:B6DE` | 5 | 2 | 2 | 10 | Operand `06:C387`, first byte index 2. Five collision descriptor pointers at owner offsets 2, 4, 6, 8 and 10. The first points at $06:C39D and the last four at $06:C3A7. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:B5F7

Initialize the $13 body after population accounting.

```asm
; Source    M   X   Instruction       Interpretation
02:B5F7   8   8   STZ $38           ; Clear the local byte. Its later role is unresolved.
02:B5F9   8   8   STZ $27           ; Start with zero HP until the item enters an active stop.
02:B5FB   8   8   LDA #$02
02:B5FD   8   8   STA $26           ; Contact damage two.
02:B5FF   8   8   LDA #$06
02:B601   8   8   STA $12           ; Submission selector six.
02:B603   8   8   LDA #$01
02:B605   8   8   STA $30           ; Suppress the weapon test until the owner advances.
02:B607   8   8   LDA #$09
02:B609   8   8   JSL $08C690       ; Initialize script nine in the group installed by $00:DA22.
02:B60D   8   8   STZ $02           ; Clear both action bytes. The main phase is already two.
02:B60F   8   8   STZ $03
02:B611   8   8   RTL
```

### 02:B612

Action precedes weapon damage and group signaling.

```asm
; Source    M   X   Instruction       Interpretation
02:B612   8   8   LDA $35
02:B614   8   8   TSB $11           ; Restore the saved attribute bits before any one-visit hit flash.
02:B616   8   8   LDX $02
02:B618   8   8   JSR ($B685,X)     ; Index five local words with the even byte in +$02.
02:B61B   8   8   JSL $08D79A       ; Resolve weapon overlaps after the action even when the action changes the ID or main phase.
02:B61F   8   8   BEQ $02:B633      ; Zero joins ordinary contact policy.
02:B621   8   8   BMI $02:B65A      ; Negative goes to the lethal path. A positive result preserves the actor.
02:B623   8   8   LDA #$0E
02:B625   8   8   TRB $11           ; Clear attribute mask $0E for the hit visit.
02:B627   8   8   LDX $36           ; Read the middle item group copied at construction.
02:B629   8   8   LDA $7FCD70,X
02:B62D   8   8   ORA #$04
02:B62F   8   8   STA $7FCD70,X     ; Set bit two without losing the existing group flags.
```

### 02:B633

Indirect owner reads control receiver and player contact gates.

```asm
; Source    M   X   Instruction       Interpretation
02:B633   8   8   SEP #$20
02:B635   8   8   REP #$10
02:B637   8  16   LDX $33           ; Word X holds the original item address. This path does not compare an allocation generation.
02:B639   8  16   LDA $002B,X
02:B63C   8  16   BEQ $02:B640
02:B63E   8  16   STZ $30           ; Any nonzero item phase opens weapon reception after this visit’s weapon check.
02:B640   8  16   SEP #$20
02:B642   8  16   LDA $002B,X
02:B645   8  16   CMP #$04          ; An item phase of at least four admits player contact.
02:B647   8  16   BCS $02:B650
02:B649   8  16   LDA $0002,X
02:B64C   8  16   CMP #$06
02:B64E   8  16   BCC $02:B656      ; Earlier phases require owner action six or above.
02:B650   8  16   SEP #$10          ; Narrow X for the standard player and armor interaction.
02:B652   8   8   JSL $08D752       ; Run the shared contact service.
```

### 02:B656

Common display tail.

```asm
; Source    M   X   Instruction       Interpretation
02:B656   8   8   JML $00D859       ; Submit through $00:D859. Skipping the contact call can also arrive with X16. This jump has fixed width.
```

### 02:B65A

Negative weapon result and early retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:B65A   8   8   JSL $08E0F0       ; Request the standard impact effect and its command.
02:B65E   8   8   LDA #$00
02:B660   8   8   JSL $08DFF5       ; Run the shared drop routine with index zero.
02:B664   8   8   LDX $36           ; Reload the group index after the external calls.
02:B666   8   8   LDA $7FCD70,X
02:B66A   8   8   AND #$FD          ; Clear group masks $02 and $04 but preserve all other bits.
02:B66C   8   8   AND #$FB
02:B66E   8   8   STA $7FCD70,X
02:B672   8   8   LDA #$04
02:B674   8   8   STA $01           ; Select retirement phase four.
02:B676   8   8   LDA $02
02:B678   8   8   CMP #$08
02:B67A   8   8   BCC $02:B680      ; Actions below eight bypass the fragment loop.
02:B67C   8   8   STZ $02           ; A falling body enters retirement at substep zero. This path does not set a fresh fragment count.
02:B67E   8   8   BRA $02:B684
```

### 02:B680

Short retirement entry and common return.

```asm
; Source    M   X   Instruction       Interpretation
02:B680   8   8   LDA #$02
02:B682   8   8   STA $02           ; Select a nonzero substep for direct accounting and release on the next visit.
02:B684   8   8   RTL               ; Return with the body still allocated.
```

### 02:B68F

Follow action tests an actual hold before copying the owner.

```asm
; Source    M   X   Instruction       Interpretation
02:B68F   8   8   REP #$30          ; Widen A and indexes for the shared addresses and item coordinates.
02:B691  16  16   LDA $7FCD6C
02:B695  16  16   AND #$00FF        ; Read the low byte of $7F:CD6C as the grip latch.
02:B698  16  16   BEQ $02:B6A7
02:B69A  16  16   LDA $7FCD6A       ; Capture the selected low-WRAM pointer in absolute scratch.
02:B69E  16  16   STA $0000
02:B6A1  16  16   TDC
02:B6A2  16  16   CMP $0000
02:B6A5  16  16   BEQ $02:B715      ; A held pointer matching D jumps straight to carried action six.
```

### 02:B6A7

Follow integer item coordinates and consume the last timer tick of a stop.

```asm
; Source    M   X   Instruction       Interpretation
02:B6A7  16  16   LDX $33           ; Fetch the parent item record from the persistent pointer.
02:B6A9  16  16   LDA $0005,X
02:B6AC  16  16   STA $05
02:B6AE  16  16   LDA $0008,X
02:B6B1  16  16   SEC
02:B6B2  16  16   SBC #$001C        ; Use owner X and owner Y minus 28. Neither fraction is overwritten.
02:B6B5  16  16   STA $08
02:B6B7  16  16   SEP #$20
02:B6B9   8  16   LDA $002A,X
02:B6BC   8  16   BEQ $02:B71B      ; A zero stop byte ends the action before changing HP or descriptors.
02:B6BE   8  16   LDA $002B,X
02:B6C1   8  16   STA $0000         ; Spill the owner phase to low scratch for the descriptor-dependent branch.
02:B6C4   8  16   CMP #$08
02:B6C6   8  16   BCS $02:B6CE      ; Only the first three positive stops, phases two, four and six, reload HP.
02:B6C8   8  16   LDA #$04
02:B6CA   8  16   STA $27           ; Set HP and inhibition to four. The wrapper later clears inhibition for a nonzero phase.
02:B6CC   8  16   STA $30
02:B6CE   8  16   LDA $0026,X
02:B6D1   8  16   CMP #$01
02:B6D3   8  16   BNE $02:B71B      ; Inspect the descriptor and late action only when the owner timer is one.
02:B6D5   8  16   REP #$20
02:B6D7  16  16   LDA $002B,X
02:B6DA  16  16   AND #$00FF        ; The byte phase is already a word offset. Do not double it again.
02:B6DD  16  16   TAX
02:B6DE  16  16   LDA $C387,X       ; Load a bank-$06 collision descriptor pointer. The tested stops use offsets two through ten.
02:B6E1  16  16   STA $20
02:B6E3  16  16   SEP #$20
02:B6E5   8  16   LDA $0000
02:B6E8   8  16   CMP #$0A          ; Phase ten chooses a separate stationary route.
02:B6EA   8  16   BEQ $02:B702
02:B6EC   8  16   CMP #$08
02:B6EE   8  16   BNE $02:B71B      ; Only phase eight is eligible for conversion.
02:B6F0   8  16   SEP #$10
02:B6F2   8   8   LDX $36
02:B6F4   8   8   LDA $7FCD70,X
02:B6F8   8   8   BIT #$04          ; A prior nonlethal hit inhibits the conversion through group bit two.
02:B6FA   8   8   BNE $02:B71B
02:B6FC   8   8   LDA #$02
02:B6FE   8   8   STA $02           ; Queue action two for the next visit.
02:B700   8   8   BRA $02:B71B
```

### 02:B702

Stationary phase-ten handoff.

```asm
; Source    M   X   Instruction       Interpretation
02:B702   8  16   SEP #$30          ; Restore byte registers.
02:B704   8   8   LDX $36
02:B706   8   8   LDA $7FCD70,X
02:B70A   8   8   AND #$F7          ; Clear only the group conversion flag.
02:B70C   8   8   STA $7FCD70,X
02:B710   8   8   LDA #$04
02:B712   8   8   STA $02           ; Select action four for the camera and target wait.
02:B714   8   8   RTS
```

### 02:B715

Acquired grip handoff and common return.

```asm
; Source    M   X   Instruction       Interpretation
02:B715  16  16   SEP #$20          ; Narrow A for the action write.
02:B717   8  16   LDA #$06
02:B719   8  16   STA $02           ; Set action six while the claw owns this record.
02:B71B   8  16   SEP #$10          ; Restore byte indexes on every ordinary follow exit.
02:B71D   8   8   RTS
```

### 02:B71E

Unwounded conversion happens in place.

```asm
; Source    M   X   Instruction       Interpretation
02:B71E   8   8   LDA #$0A
02:B720   8   8   STA $0A           ; Replace $13 with Scrambler ID $0A.
02:B722   8   8   STZ $01           ; Reset phase, action and substep together.
02:B724   8   8   STZ $02
02:B726   8   8   STZ $03
02:B728   8   8   LDX $36
02:B72A   8   8   LDA $7FCD70,X
02:B72E   8   8   ORA #$08          ; Set group bit three and clear masks $02 and $04.
02:B730   8   8   AND #$FD
02:B732   8   8   AND #$FB
02:B734   8   8   STA $7FCD70,X
02:B738   8   8   LDA #$01
02:B73A   8   8   STA $0B           ; Set parameter one, bypassing a second admission count at $02:B1A1.
02:B73C   8   8   RTS
```

### 02:B73D

Late stationary wait checks camera limits first.

```asm
; Source    M   X   Instruction       Interpretation
02:B73D   8   8   JSL $00D813       ; Use the shared [-64,320) by [-64,288) retention rectangle.
02:B741   8   8   BCC $02:B74A
02:B743   8   8   LDA #$04
02:B745   8   8   STA $01           ; Outside, queue phase four with a nonzero substep for short removal.
02:B747   8   8   STA $02
02:B749   8   8   RTS
```

### 02:B74A

A selected late body can become carried even before grip is asserted.

```asm
; Source    M   X   Instruction       Interpretation
02:B74A   8   8   REP #$20
02:B74C  16   8   LDA $7FCD6A       ; Read the current target independently of $7F:CD6C.
02:B750  16   8   STA $0000
02:B753  16   8   TDC
02:B754  16   8   CMP $0000         ; Compare D against the saved word.
02:B757  16   8   SEP #$30
02:B759   8   8   BNE $02:B76D      ; Remain stationary when a different slot is selected.
02:B75B   8   8   LDX $36
02:B75D   8   8   LDA $7FCD70,X
02:B761   8   8   AND #$FD          ; Clear both the presence and previous hit flags on this acquisition path.
02:B763   8   8   AND #$FB
02:B765   8   8   STA $7FCD70,X
02:B769   8   8   LDA #$06
02:B76B   8   8   STA $02           ; Wait for release in action six.
02:B76D   8   8   RTS
```

### 02:B76E

The pointer, rather than the earlier grip latch, gates release.

```asm
; Source    M   X   Instruction       Interpretation
02:B76E   8   8   REP #$20
02:B770  16   8   LDA $7FCD6A       ; Read the target again on every carried visit.
02:B774  16   8   STA $0000
02:B777  16   8   TDC
02:B778  16   8   CMP $0000
02:B77B  16   8   SEP #$20
02:B77D   8   8   BNE $02:B780      ; Only a pointer change starts the fall. Equal pointers leave placement to the claw.
02:B77F   8   8   RTS
```

### 02:B780

Release sets up a fresh fall without moving this visit.

```asm
; Source    M   X   Instruction       Interpretation
02:B780   8   8   REP #$20
02:B782  16   8   STZ $1A           ; Clear both signed velocity words. Keep the original fraction bytes.
02:B784  16   8   STZ $1C
02:B786  16   8   SEP #$30
02:B788   8   8   LDA #$40
02:B78A   8   8   STA $1E           ; Set upward-speed decrement to 64 subpixels per visit and lateral decrement to zero.
02:B78C   8   8   STZ $1F
02:B78E   8   8   LDA #$08
02:B790   8   8   STA $02           ; Select action eight. The first terrain check is on the following visit.
02:B792   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-event-07.md`
- `docs/parity/native-code/x2/x2-event-06.md`
- `docs/parity/native-code/x2/x2-actor-scrambler.md`
- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `docs/parity/native-code/x2/x2-shared-078e68.md`
- `docs/parity/native-code/x2/x2-shared-07f4f9.md`
- `docs/parity/native-code/x2/x2-shared-07f50f.md`
- `docs/parity/native-code/x2/x2-pool-f653-15.md`
- `docs/parity/native-code/x2/x2-service-08cb60.md`
- `docs/parity/native-code/x2/x2-shared-02a6b2.md`
- `docs/enemies/native/review/X2-MechaArm.md`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Scrambler.cs`
- `XSharp.Tests/X2MechaArmReviewTests.cs`
- `tools/parity/test_x2_bank02_actors.py`

## Open questions

- Replay intro_carry_samples with zero-based ticks. Admit the first marker in $1D18, then make three type 2 passes through $00:D05E. Each tick visits the weapon, item and enemy passes at $00:CEAB through $00:CF10, sampling before the separate $00:D008 small-object pass. Only the first batch is included. The camera moves horizontally from 5424 to 6112 over ticks 110 through 409 with Y=800. Admit anchor $05 at (6344,856) in $0D58 on 465. The anchor builds the actual chain and claw $0D98. These are controlled admissions and coordinates. More batches and continuous player movement are outside this trace.
- The child occupies $0D18 from tick 7, with +$33=$1578. Contact damage is two. HP becomes four at 34. On 550 place the player at (6190,951), facing $40, descriptor $A153 and HP=16. On 551 admit weapon zero with pose two, $0A0D=1, fractions $80 and $40. Its real launch reaches the body at (6215,945). The hit leaves HP=$81, then 1 on 552. Group $02 becomes $06. With no shot, tick 632 instead selects action two, 633 converts the same slot into ID $0A parameter one and group $08, and 634 enters the ordinary Scrambler setup while $1F61 stays one. Weapon one produces lethal HP=$80 and clears both group bits on 551. Retirement decrements the count on 552.
- With weapon zero and the player still at X=6190, the claw at (6344,946) sees the body at X=6294 on 667 and X=6297 on 668. The second difference is 47, so $07:8E7D records $0D18. Moving only the player to X=6310 on 668 gives $09D8 priority instead. On 677 the body has already updated when $07:8F70 asserts the grip. On 678 the body selects action six and the claw enters carry with hold=50. At hold zero on 728 the body is (6326,948). Clearing grip on 775 leaves action six. Pointer clear on 776 comes after the body visit, so the fall starts only on 777. See $02:B7A4 for the measured floor and retirement.
- MechaArm.UpdateController tests the player and calls ResetGrip if it no longer owns the player during carry. The alternate target needs an independently movable type 3 slot, the shared item decision and a pointer lifetime separate from grip. The positive route here covers the CPU fallback and contact. The engine adapter, rendered poses, background events, slot reuse and measured playthrough timing remain unverified.
