# X2 — Magna Centipede pull helper, resistance and two post-publication checks

Entry `$04:B254` at file offset `$023254` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $34 body or its indicated companion. The body requests a role-two actor with a fixed target. The helper starts at the player integer words and moves from the next helper visit. It publishes the new player coordinates before checking either HP, the player protection byte, both distance results or timeout. The first distance compares the freshly published integers against the same source. The second uses the stored target and must be strictly below eight. Success sets body bit seven before the helper schedules removal.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $34 role 0 | +$33 | 1 | Orientation byte sampled by two A16 BIT instructions beginning at +$32. | `04:B333`, `04:B342` |
| Type 3 ID $34 role 0 | +$36 | 1 | Helper arrival sets bit seven. | `04:B27F`, `04:B284` |
| Type 3 ID $34 role 2 | +$01 | 1 | Pull lifetime zero initializes, two moves, four releases the record on a later visit. | `04:B224`, `04:B231`, `04:B28B` |
| Type 3 ID $34 role 2 | +$04 | 3 | X fraction and integer coordinates. Held input adjusts all 24 bits. | `04:B5A5`, `04:B5AB`, `04:B5B4` |
| Type 3 ID $34 role 2 | +$0C | 2 | Raw body pointer used for the HP gate and arrival reply. | `04:B32D`, `04:B256`, `04:B27D` |
| Type 3 ID $34 role 2 | +$1A | 4 | Signed horizontal and upward speeds from device response. | `04:B52A`, `04:B533` |
| Type 3 ID $34 role 2 | +$33 | 4 | Stored target integer X and Y. | `04:B23B`, `04:B23F`, `04:B4F0`, `04:B4F5`, `04:B549`, `04:B557` |
| Type 3 ID $34 role 2 | +$37 | 1 | Countdown initialized to 120, distinct from the body timer. | `04:B235`, `04:B272` |
| Low WRAM | $09DD | 2 | Player integer X. | `04:B735`, `04:B5BB` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `04:B73A`, `04:B5CA` |
| Low WRAM | $09FF | 1 | Player HP in the low seven bits. | `04:B261` |
| Low WRAM | $0A60 | 1 | A nonzero value rejects the pull after publication. | `04:B268` |
| Low WRAM | $0A34 | 2 | Horizontal resistance magnitude. | `04:B582` |
| Low WRAM | $0A0F | 2 | Held input, bit zero right and bit one left. | `04:B58B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B229` | `2F B2` | `04` | `04:B22F` | `04:B226` | Pull role lifetime offset $00. |
| `04:B22B` | `47 B2` | `04` | `04:B247` | `04:B226` | Pull role lifetime offset $02. |
| `04:B22D` | `CE B1` | `04` | `04:B1CE` | `04:B226` | Pull role lifetime offset $04. |
| `04:B318` | `E5 DA 00` | encoded | `00:DAE5` | `04:B317` | Find a free 64-byte slot, returning X16 and Z on success. |
| `04:B242` | `35 B7` | `04` | `04:B735` | `04:B241` | Copy player integer words to the helper with A16. |
| `04:B248` | `EE B4` | `04` | `04:B4EE` | `04:B247` | Obtain the vector to the fixed target. |
| `04:B24B` | `AF D9 00` | encoded | `00:D9AF` | `04:B24A` | Integrate signed velocity into both axes. |
| `04:B24F` | `80 B5` | `04` | `04:B580` | `04:B24E` | Apply the player resistance term after movement. |
| `04:B252` | `38 B5` | `04` | `04:B538` | `04:B251` | Publish the role integers through the reviewed $B538 helper. |
| `04:B26E` | `B9 B5` | `04` | `04:B5B9` | `04:B26D` | Query current player distance, normally zero after $B538. |
| `04:B277` | `47 B5` | `04` | `04:B547` | `04:B276` | Query remaining target distance. |
| `04:B522` | `83 26 7E` | encoded | `7E:2683` | `04:B521` | Upload through the relocated Cx4 bridge. |
| `04:B572` | `83 26 7E` | encoded | `7E:2683` | `04:B571` | Call the relocated bridge. |
| `04:B5E6` | `83 26 7E` | encoded | `7E:2683` | `04:B5E5` | Upload and poll. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B317

Body-side helper request.

```asm
; Source    M   X   Instruction       Interpretation
04:B317   8   8   JSL $00DAE5       ; Find a free 64-byte slot, returning X16 and Z on success.
```

### 04:B31B

Position target for role two.

```asm
; Source    M   X   Instruction       Interpretation
04:B31B   8  16   BNE $04:B34F      ; Failed allocation returns with no new role.
04:B31D   8  16   INC $0000,X       ; Reserve the record.
04:B320   8  16   LDA #$34
04:B322   8  16   STA $000A,X       ; Store ID $34.
04:B325   8  16   LDA #$02
04:B327   8  16   STA $000B,X       ; Select role two.
04:B32A   8  16   REP #$21          ; Widen A and clear carry for X addition.
04:B32C  16  16   TDC
04:B32D  16  16   STA $000C,X       ; Set the back pointer from D.
04:B330  16  16   LDA #$0018
04:B333  16  16   BIT $32           ; Word BIT takes V from bit six of body +$33.
04:B335  16  16   BVC $04:B33A
04:B337  16  16   LDA #$FFE8        ; Right-facing negates the 24-pixel offset.
04:B33A  16  16   ADC $05
04:B33C  16  16   STA $0005,X       ; Publish the target X integer.
04:B33F  16  16   LDA #$FFD5
04:B342  16  16   BIT $32           ; The same BIT operand supplies inversion in N.
04:B344  16  16   BPL $04:B349
04:B346  16  16   LDA #$002B        ; Inversion changes −43 to +43.
04:B349  16  16   CLC
04:B34A  16  16   ADC $08
04:B34C  16  16   STA $0008,X       ; Publish target Y.
04:B34F  16  16   SEP #$30          ; Restore M8/X8 on both paths.
04:B351   8   8   RTS
```

### 04:B224

Existing role-two dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B224   8   8   LDX $01           ; Load the lifetime byte.
04:B226   8   8   JMP ($B229,X)     ; Jump through three bank-local pointers.
```

### 04:B22F

First helper visit.

```asm
; Source    M   X   Instruction       Interpretation
04:B22F   8   8   LDA #$02
04:B231   8   8   STA $01           ; Select active lifetime.
04:B233   8   8   LDA #$78
04:B235   8   8   STA $37           ; Install a separate 120-visit countdown.
04:B237   8   8   REP #$20
04:B239  16   8   LDA $05
04:B23B  16   8   STA $33           ; Cache target X before replacing it.
04:B23D  16   8   LDA $08
04:B23F  16   8   STA $35           ; Cache target Y.
04:B241  16   8   JSR $B735         ; Copy player integer words to the helper with A16.
04:B244  16   8   SEP #$20
04:B246   8   8   RTL               ; Return before projecting any displacement.
```

### 04:B735

Common initialization for both invisible roles.

```asm
; Source    M   X   Instruction       Interpretation
04:B735  16   8   LDA $09DD         ; Read player integer X.
04:B738  16   8   STA $05           ; No fraction is initialized.
04:B73A  16   8   LDA $09E0         ; Read player integer Y.
04:B73D  16   8   STA $08           ; Preserve any residual Y fraction.
04:B73F  16   8   RTS
```

### 04:B247

Active pull visit through publication, countdown and arrival.

```asm
; Source    M   X   Instruction       Interpretation
04:B247   8   8   JSR $B4EE         ; Obtain the vector to the fixed target.
04:B24A   8   8   JSL $00D9AF       ; Integrate signed velocity into both axes.
04:B24E   8   8   JSR $B580         ; Apply the player resistance term after movement.
04:B251   8   8   JSR $B538         ; Publish the role integers through the reviewed $B538 helper.
04:B254   8   8   REP #$10          ; Widen the index only.
04:B256   8  16   LDX $0C           ; Load the body pointer.
04:B258   8  16   LDA $0027,X
04:B25B   8  16   AND #$7F          ; Ignore the HP status bit.
04:B25D   8  16   SEP #$10
04:B25F   8   8   BEQ $04:B289      ; A zero body HP retires immediately.
04:B261   8   8   LDA $09FF
04:B264   8   8   AND #$7F
04:B266   8   8   BEQ $04:B289      ; The identical player HP mask can also retire the role.
04:B268   8   8   LDA $0A60
04:B26B   8   8   BNE $04:B289      ; A nonzero player protection byte rejects after publication.
04:B26D   8   8   JSR $B5B9         ; Query current player distance, normally zero after $B538.
04:B270   8   8   BCS $04:B289      ; Carry set rejects without decrement.
04:B272   8   8   DEC $37           ; Now spend one count.
04:B274   8   8   BEQ $04:B289      ; Expiry wins over arrival.
04:B276   8   8   JSR $B547         ; Query remaining target distance.
04:B279   8   8   BCS $04:B28D      ; Carry set keeps lifetime two.
04:B27B   8   8   REP #$10
04:B27D   8  16   LDX $0C
04:B27F   8  16   LDA $0036,X
04:B282   8  16   ORA #$80          ; Preserve lower body flags while setting bit seven.
04:B284   8  16   STA $0036,X       ; Notify the body on success.
04:B287   8  16   SEP #$10
04:B289   8   8   LDA #$04
04:B28B   8   8   STA $01           ; Schedule lifetime four on all terminal paths.
04:B28D   8   8   RTL               ; Return to the slot scan.
```

### 04:B4EE

Signed command inputs and conversion of the returned vertical word.

```asm
; Source    M   X   Instruction       Interpretation
04:B4EE   8   8   REP #$20
04:B4F0  16   8   LDA $33
04:B4F2  16   8   STA $0000         ; Stage fixed X in scratch.
04:B4F5  16   8   LDA $35
04:B4F7  16   8   STA $0002         ; Stage fixed Y.
04:B4FA  16   8   LDA $0000
04:B4FD  16   8   SEC
04:B4FE  16   8   SBC $05           ; Compute target minus current X.
04:B500  16   8   STA $7F80
04:B503  16   8   LDA $0002
04:B506  16   8   SEC
04:B507  16   8   SBC $08
04:B509  16   8   STA $7F83         ; Publish target minus current Y.
04:B50C  16   8   LDA #$0400
04:B50F  16   8   STA $7F86         ; Request length 1024.
04:B512  16   8   SEP #$20
04:B514   8   8   STZ $7F82         ; Clear three extension bytes independently.
04:B517   8   8   STZ $7F85
04:B51A   8   8   STZ $7F88
04:B51D   8   8   LDA #$02
04:B51F   8   8   LDY #$0D          ; Select command $0D.
04:B521   8   8   JSL $7E2683       ; Upload through the relocated Cx4 bridge.
04:B525   8   8   REP #$20
04:B527  16   8   LDA $7F89
04:B52A  16   8   STA $1A           ; Keep horizontal word unchanged.
04:B52C  16   8   LDA $7F8C
04:B52F  16   8   EOR #$FFFF        ; Negate returned downward Y for the upward-positive integrator.
04:B532  16   8   INC A
04:B533  16   8   STA $1C           ; Store the resulting signed word.
04:B535  16   8   SEP #$20
04:B537   8   8   RTS
```

### 04:B547

Target distance.

```asm
; Source    M   X   Instruction       Interpretation
04:B547   8   8   REP #$20
04:B549  16   8   LDA $33
04:B54B  16   8   SEC
04:B54C  16   8   SBC $05           ; Subtract current integer X from target X.
04:B54E  16   8   BPL $04:B554
04:B550  16   8   EOR #$FFFF        ; Convert a negative result to magnitude.
04:B553  16   8   INC A
04:B554  16   8   STA $7F80         ; Write the first word.
04:B557  16   8   LDA $35
04:B559  16   8   SEC
04:B55A  16   8   SBC $08           ; Repeat for Y.
04:B55C  16   8   BPL $04:B562
04:B55E  16   8   EOR #$FFFF
04:B561  16   8   INC A
04:B562  16   8   STA $7F83         ; Write the second word.
04:B565  16   8   SEP #$20
04:B567   8   8   STZ $7F82
04:B56A   8   8   STZ $7F85
04:B56D   8   8   LDA #$02
04:B56F   8   8   LDY #$15          ; Select command $15 with A=two.
04:B571   8   8   JSL $7E2683       ; Call the relocated bridge.
04:B575   8   8   REP #$20
04:B577  16   8   LDA $7F80
04:B57A  16   8   CMP #$0008        ; Carry set means the unsigned result is at least eight.
04:B57D  16   8   SEP #$20          ; Restore A8 without disturbing carry.
04:B57F   8   8   RTS
```

### 04:B580

Held horizontal input applied to the 24-bit coordinate.

```asm
; Source    M   X   Instruction       Interpretation
04:B580   8   8   REP #$20
04:B582  16   8   LDA $0A34         ; Load the resistance word.
04:B585  16   8   STA $0000
04:B588  16   8   STZ $0002         ; Clear the extension word.
04:B58B  16   8   LDA $0A0F         ; Read the held direction bits.
04:B58E  16   8   BIT #$0001
04:B591  16   8   BNE $04:B5A5      ; Right wins even with both held.
04:B593  16   8   BIT #$0002
04:B596  16   8   BEQ $04:B5B6      ; Return when neither key is held.
04:B598  16   8   LDA $0000
04:B59B  16   8   EOR #$FFFF        ; Negate the low word for left.
04:B59E  16   8   INC A
04:B59F  16   8   STA $0000
04:B5A2  16   8   DEC $0002         ; Set the high extension to $FF even for a zero low word.
04:B5A5  16   8   LDA $04
04:B5A7  16   8   CLC
04:B5A8  16   8   ADC $0000         ; Add the low word at the position fraction.
04:B5AB  16   8   STA $04
04:B5AD  16   8   SEP #$20
04:B5AF   8   8   LDA $06
04:B5B1   8   8   ADC $0002         ; Include the low-word carry and the sign byte.
04:B5B4   8   8   STA $06           ; Commit the top X byte.
04:B5B6   8   8   SEP #$20
04:B5B8   8   8   RTS
```

### 04:B5B9

Post-copy player distance.

```asm
; Source    M   X   Instruction       Interpretation
04:B5B9   8   8   REP #$20
04:B5BB  16   8   LDA $09DD         ; Use the player X integer just published by $B538.
04:B5BE  16   8   SEC
04:B5BF  16   8   SBC $05
04:B5C1  16   8   BPL $04:B5C7
04:B5C3  16   8   EOR #$FFFF        ; Convert negative differences to magnitudes.
04:B5C6  16   8   INC A
04:B5C7  16   8   STA $7F80         ; Write X.
04:B5CA  16   8   LDA $09E0         ; Read the corresponding player Y.
04:B5CD  16   8   SEC
04:B5CE  16   8   SBC $08
04:B5D0  16   8   BPL $04:B5D6
04:B5D2  16   8   EOR #$FFFF        ; Negate only a negative difference.
04:B5D5  16   8   INC A
04:B5D6  16   8   STA $7F83         ; Write Y.
04:B5D9  16   8   SEP #$20
04:B5DB   8   8   STZ $7F82
04:B5DE   8   8   STZ $7F85
04:B5E1   8   8   LDA #$02
04:B5E3   8   8   LDY #$15          ; Select command $15.
04:B5E5   8   8   JSL $7E2683       ; Upload and poll.
04:B5E9   8   8   REP #$20
04:B5EB  16   8   LDA $7F80
04:B5EE  16   8   CMP #$0008        ; Return carry set for eight or greater.
04:B5F1  16   8   SEP #$20          ; Restore byte width and retain comparison carry.
04:B5F3   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-shared-04b538.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/review/magna-centipede/Capture.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/MagnaCentipedeCapture.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeCaptureControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeAnimation.cs`
- `XSharp.Tests/X2MagnaCentipedeCaptureTests.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `XSharp/Engine/Entities/PlayerMagnaCapture.cs`
- `tools/parity/test_x2_bank04_pull.py`

## Open questions

- Use stage 5 with the body at (7616,1467), left-facing and upright, the player at (7636,1424), no input, HP 32 and 16 respectively. Count the first Grab visit as zero. The request on 89 targets (7640,1424). With the helper in a later slot its first visit that same scan copies the player. On 90 the actual $7E:2683 bridge submits commands $0D,$15,$15. The fixture supplies normalized words (1024,0) and distance zeros at the device boundary. The body sees the result at 91. In an earlier slot the first helper visit is 90, projection occurs on 91 and the body consumes the reply in that same scan. These CPU probes do not measure Cx4 rounding.
- With the role at (80,110), target (84,110), the same device replies and player fractions $25,$5B, the player receives (84,110) while retaining both fractions. This happens even when masked body or player HP is zero or $0A60 is nonzero. That rejection issues no distance commands. Injecting eight at the first distance exits without spending time. A timer of one exits after the first distance, and a timer of two admits a second comparison. Separate tests use responses 0, 7, 8 and $FFFF. A nonzero first distance in this setup is a synthetic fault control.
- At (20,20) with supplied vector (614,819), both direction bits and resistance $0178, integer player X becomes 23 and a prior fraction $C7 survives. Left alone and zero resistance produces a 65536-subpixel subtraction, because the high extension byte decrements even when negating zero. Right or no key with zero speed leaves the projection unchanged. Whether left with speed zero occurs in normal play remains open.
- MagnaCentipedeCaptureControl.Pull uses one target comparison, preserves right priority and decrements before testing arrival. Its left term vanishes at resistance zero. MagnaCentipedeCapture.Handle checks CanPull before applying movement and copies the entire Position including fractions. The conditional high-byte case and the order of the final native publication are distinct from the managed behavior.
