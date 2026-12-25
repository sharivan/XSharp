# X3 — Walking shot admission and phase-preserving launch

In the X3 USA revision, sustained walking calls $04:A32F with selector base $0C for a pending request or a new Shot edge. Jump, fall, dash, kick and slide also call this service with their own bases. The initial limit check has a narrow exception for nonzero requests with selection $00 or $12. No such exception bypasses the $1F1E interlock. A successful build publishes the type plus one before testing player +$3D for slot activation. With the normal DB=$06 convention the byte at $06:B3DB plus that published index chooses between leaving the current pose alone, scheduling another action and switching pose rows. On the switch, the outgoing marker chooses the firing selector. The incoming marker determines the doubled index written to the shot, and the old frame countdown is restored. XSharp can therefore check the row change separately from the later phase advance.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page (D=$09D8) | +$3B | 1 | Fresh button high byte. Bit 6 admits walking to the service when +$59 is zero. | `04:8405`, `04:8407` |
| Player direct page (D=$09D8) | +$59 | 1 | Current request byte. Zero uses the new button path in sustained walk. $20 defers action $08. Other nonzero values can bypass the count comparison for two selections. | `04:8401`, `04:A32C`, `04:A342`, `04:A363`, `04:A369`, `04:A3A3`, `04:B848` |
| Player direct page (D=$09D8) | +$AC | 1 | Temporary firing block in bit 5. BIT masks this byte with $20 before any other test. | `04:A334` |
| Player direct page (D=$09D8) | +$33 | 1 | Weapon selection in even byte offsets. Zero and $12 receive exceptional checks, while $0A receives the longer pose countdown. | `04:A33A`, `04:A351`, `04:A3AF`, `04:A3CC`, `04:B82C`, `04:B850` |
| Player direct page (D=$09D8) | +$35 | 1 | Unsigned active count. Incremented only if the new record reaches activation. | `04:A346`, `04:A39B` |
| Player direct page (D=$09D8) | +$67 | 1 | Unsigned limit. Matching it already rejects a request subject to this comparison. | `04:A348`, `04:A34A` |
| Player direct page (D=$09D8) | +$A5 | 1 | Bit 2 blocks selections other than zero or $12. | `04:A359`, `04:A35B` |
| Player direct page (D=$09D8) | +$7D | 1 | Additional nonzero lock for selections other than zero or $12. | `04:A35F` |
| Player direct page (D=$09D8) | +$B8 | 1 | Deferred action byte. Written with $08 for request $20 or with the table's value if at least two. | `04:A36D`, `04:A3C8` |
| Player direct page (D=$09D8) | +$87 | 1 | Bit 6 drives an extra command. Memory BIT transfers it into V and TRB clears it before the call. | `04:A389`, `04:A38B`, `04:A38F` |
| Player direct page (D=$09D8) | +$3D | 1 | Any nonzero value skips active-count and slot writes after publishing the latch. | `04:A397`, `04:A399` |
| Player direct page (D=$09D8) | +$A9 | 1 | Auxiliary byte copied to slot +$18 for a nonzero request. | `04:A3A7` |
| Player direct page (D=$09D8) | +$B6 | 1 | Player variant byte. LDY reads a word starting here, but only the low byte is stored for selection zero. | `04:A3B3`, `04:A3B5`, `04:A3B6` |
| Player direct page (D=$09D8) | +$50 | 1 | Countdown preset $3C for selection $0A or $10 otherwise. The downstream +$50 fallback check decrements a nonnegative value and waits for underflow. | `04:A3D8` |
| Player direct page (D=$09D8) | +$6F | 1 | Pose row bias. Cleared when installing the firing row. | `04:A3DA` |
| Player direct page (D=$09D8) | +$0F | 1 | Animation marker. Its low nibble is the phase. The launch reads it once before and once after installing the selector. | `04:A3E2`, `04:A3E4`, `04:A3EE`, `04:A3F0` |
| Player direct page (D=$09D8) | +$13 | 1 | Remaining animation duration, restored after changing rows. | `04:A3DC`, `04:A400` |
| Low WRAM ($7E:0000) | +$0000 | 1 | Caller-supplied selector base. Sustained walking supplies $0C. Both phase calculations add this byte. | `04:A32F`, `04:A3E7`, `04:A3F3` |
| Low WRAM ($7E:0000) | +$0001 | 1 | Scratch copy of the outgoing frame duration, separate from player +$01. | `04:A3DE`, `04:A3FD` |
| Low WRAM ($7E:0000) | +$1F1E | 1 | A nonzero value blocks a subsequent launch. The ordinary builder publishes its type plus one here before the activation test. | `04:A34C`, `04:A383`, `04:A3B9` |
| Low WRAM ($7E:0000) | +$1F44 | 1 | Mirror of the weapon record's doubled post-switch selector byte. | `04:A3FA` |
| Weapon slot (X=$10D8 + $40*n, n=0..8) | +$00 | 1 | Activation byte. INC takes the low byte of a free word from zero to one. | `04:A39D` |
| Weapon slot (X=$10D8 + $40*n, n=0..8) | +$0B | 1 | Variant. Receives player +$B6 for selection zero, otherwise zero. | `04:A3B6` |
| Weapon slot (X=$10D8 + $40*n, n=0..8) | +$18 | 1 | Auxiliary value. Starts at zero and receives +$A9 only when +$59 is nonzero. | `04:A3A0`, `04:A3A9` |
| Weapon slot (X=$10D8 + $40*n, n=0..8) | +$3C | 1 | Byte offset equal to twice the sum of the incoming phase nibble and caller selector base, modulo 256. | `04:A3F6`, `04:A3F7` |
| ROM display decisions at $06:B3DB (DB=$06) | +$00 | 1 | One-byte decisions indexed by the type-plus-one latch. Zero leaves the row alone, one switches rows and larger values defer an action. Reviewed indices $01 through $18 have stride one. | `04:A3BF`, `04:A3C2`, `04:A3C6`, `04:A3C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:840E` | `2F A3` | `04` | `04:A32F` | `04:840D` | Sustained walk passes base $0C to the shot service before the jump check. |
| `04:A372` | `C4 D8 02` | encoded | `02:D8C4` | `04:A371` | Long call to the nine-record weapon-slot allocator, returning M8 X16. |
| `04:A378` | `02 A4` | `04` | `04:A402` | `04:A377` | Allocator failure jumps to the shared request cleanup. |
| `04:A37B` | `CA A4` | `04` | `04:A4CA` | `04:A37A` | Builder entry with the free slot in X. The ordinary successful return restores X before the caller tests Z. |
| `04:A380` | `02 A4` | `04` | `04:A402` | `04:A37F` | Builder rejection shares the allocator failure exit. |
| `04:A387` | `29 B8` | `04` | `04:B829` | `04:A386` | CPU command classification saves and restores the word-sized slot offset. |
| `04:A394` | `2B 80 01` | encoded | `01:802B` | `04:A393` | Conditional command dispatch for bit 6 of player +$87, preserving the word indices. |
| `04:A3EB` | `F4 B8` | `04` | `04:B8F4` | `04:A3EA` | Initialize the selected firing phase through the selector wrapper, which calls $04:B967. |
| `04:B859` | `2B 80 01` | encoded | `01:802B` | `04:B858` | The same preserving entry called with byte indices from the CPU command selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8401

Enter the shot service from sustained walk with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
04:8401   8   8   LDA $59           ; Read the player request in the normal D=$09D8 context.
04:8403   8   8   BNE $04:840B      ; A pending request skips the fresh-button check.
04:8405   8   8   LDA $3B
04:8407   8   8   BIT #$40
04:8409   8   8   BEQ $04:8410      ; If the request and the new Shot bit are both absent, branch straight to the jump check.
04:840B   8   8   LDA #$0C          ; Use base $0C, the firing row for sustained walking.
04:840D   8   8   JSR $A32F         ; Call before testing Jump. Both cleanup paths return with byte indices.
```

### 04:A32A

Cancel or finish a deferred request without continuing to allocation.

```asm
; Source    M   X   Instruction       Interpretation
04:A32A   8   8   SEP #$10          ; Select eight-bit X and Y on the early return path.
04:A32C   8   8   STZ $59           ; Consume the player request. A rejected request is not retained for an automatic retry.
04:A32E   8   8   RTS               ; Return to the calling action.
```

### 04:A32F

Save the caller's base selector and enforce the temporary shot block.

```asm
; Source    M   X   Instruction       Interpretation
04:A32F   8   8   STA $0000         ; Store the byte at absolute $0000. This is shared low WRAM scratch, separate from player +$00.
04:A332   8   8   LDA #$20
04:A334   8   8   BIT $AC           ; Test mask $20 against +$AC, the player's temporary firing block.
04:A336   8   8   BEQ $04:A33A      ; Only a clear bit reaches the weapon-dependent count test.
04:A338   8   8   BRA $04:A32A      ; A blocked press returns through the common early cleanup.
```

### 04:A33A

Check the unsigned active count, the shared latch and the extra locks for non-buster selections.

```asm
; Source    M   X   Instruction       Interpretation
04:A33A   8   8   LDA $33
04:A33C   8   8   BEQ $04:A342      ; Selection zero can use the nonzero-request exception.
04:A33E   8   8   CMP #$12
04:A340   8   8   BNE $04:A346      ; All selections except $00 and $12 go directly to the count comparison.
04:A342   8   8   LDA $59
04:A344   8   8   BNE $04:A34C      ; For those two selections a nonzero request bypasses only the count comparison.
04:A346   8   8   LDA $35
04:A348   8   8   CMP $67           ; Compare +$35 against the active limit at +$67 as unsigned bytes.
04:A34A   8   8   BCS $04:A32A      ; Reject equality as well as counts above the limit.
04:A34C   8   8   LDA $1F1E
04:A34F   8   8   BNE $04:A32A      ; A nonzero $1F1E blocks even the bypass case.
04:A351   8   8   LDA $33
04:A353   8   8   BEQ $04:A363      ; Selection $00 skips both additional locks.
04:A355   8   8   CMP #$12
04:A357   8   8   BEQ $04:A363      ; Selection $12 also skips them.
04:A359   8   8   LDA $A5
04:A35B   8   8   BIT #$04
04:A35D   8   8   BNE $04:A32A      ; For other selections reject when +$A5 bit 2 is set.
04:A35F   8   8   LDA $7D
04:A361   8   8   BNE $04:A32A      ; Any nonzero +$7D also rejects these selections.
```

### 04:A363

Divert request $20 to a deferred action before searching for a shot record.

```asm
; Source    M   X   Instruction       Interpretation
04:A363   8   8   LDA $59
04:A365   8   8   CMP #$20
04:A367   8   8   BNE $04:A371      ; Other requests proceed to the free-slot search.
04:A369   8   8   STZ $59           ; Clear the special request.
04:A36B   8   8   LDA #$08
04:A36D   8   8   STA $B8           ; Publish deferred action $08 at player +$B8.
04:A36F   8   8   BRA $04:A32A      ; Exit through $A32A without allocating a record.
```

### 04:A371

Change from byte indices to the allocator's word-sized slot address.

```asm
; Source    M   X   Instruction       Interpretation
04:A371   8   8   JSL $02D8C4       ; Search nine records $10D8 through $12D8 at stride $40, ending before $1318. The helper leaves M8 X16 on either return.
```

### 04:A375

Test the allocator result before running the builder.

```asm
; Source    M   X   Instruction       Interpretation
04:A375   8  16   BEQ $04:A37A      ; A zero first word makes the search return Z set with the slot base in X.
04:A377   8  16   JMP $A402         ; On exhaustion jump to $A402, which narrows X and clears +$59.
```

### 04:A37A

Use the builder's status flags, including a successful type-zero result.

```asm
; Source    M   X   Instruction       Interpretation
04:A37A   8  16   JSR $A4CA         ; The shared builder writes candidate type +$0A and may debit energy.
04:A37D   8  16   BNE $04:A382      ; Continue on Z clear. At $04:A552 TYX sets Z from the restored slot address, so A=$00 is a valid ordinary shot on that return.
04:A37F   8  16   JMP $A402         ; Rejected eligibility or debit with Z set goes to cleanup.
```

### 04:A382

Publish the built type before deciding whether to activate the record.

```asm
; Source    M   X   Instruction       Interpretation
04:A382   8  16   INC A             ; Increment the returned type byte modulo 256.
04:A383   8  16   STA $1F1E         ; Latch type plus one before the later +$3D test, reserving zero as the unlatched value on ordinary types.
04:A386   8  16   JSR $B829         ; Call $B829 with the word-sized slot in X. It saves and restores that register.
04:A389   8  16   BIT $87           ; Memory BIT copies +$87 bit 6 into V independently of A.
04:A38B   8  16   BVC $04:A397      ; Skip the extra command when V is clear.
04:A38D   8  16   LDA #$40
04:A38F   8  16   TRB $87           ; Clear only bit 6 before queueing the extra command.
04:A391   8  16   LDA #$03
04:A393   8  16   JSL $01802B       ; The command entry saves X, Y and processor flags, then restores the caller's widths.
04:A397   8  16   LDA $3D
04:A399   8  16   BNE $04:A402      ; When +$3D is nonzero, branch to cleanup after the latch and command handling but before count and activation writes.
04:A39B   8  16   INC $35           ; Increment the player count only on the activation path.
04:A39D   8  16   INC $0000,X       ; Increment the slot's free low byte from zero to one.
04:A3A0   8  16   STZ $0018,X       ; Default the slot's auxiliary value to zero.
04:A3A3   8  16   LDA $59
04:A3A5   8  16   BEQ $04:A3AC      ; A zero request keeps that default.
04:A3A7   8  16   LDA $A9
04:A3A9   8  16   STA $0018,X       ; For nonzero requests copy player +$A9 to the slot.
04:A3AC   8  16   LDY #$0000        ; Start with word Y equal to zero.
04:A3AF   8  16   LDA $33
04:A3B1   8  16   BNE $04:A3B5      ; Only selection zero loads the player variant.
04:A3B3   8  16   LDY $B6           ; Read a word from +$B6. The following byte transfer and store keep only its low byte.
04:A3B5   8  16   TYA
04:A3B6   8  16   STA $000B,X       ; Write the resulting variant byte to slot +$0B.
```

### 04:A3B9

Interpret the byte indexed by the type-plus-one latch.

```asm
; Source    M   X   Instruction       Interpretation
04:A3B9   8  16   LDA $1F1E         ; Read the value just published to $1F1E.
04:A3BC   8  16   AND #$FF          ; With M8 this mask leaves the low byte unchanged.
04:A3BE   8  16   TAY               ; Transfer to word Y. Ordinary success has cleared the accumulator high byte along the allocation and build path.
04:A3BF   8  16   LDA $B3DB,Y       ; Read one byte at DB:$B3DB + Y. With DB=$06, the normal type-zero shot uses $06:B3DC and reads $01.
04:A3C2   8  16   BEQ $04:A402      ; A zero result keeps the slot active and exits without changing the firing row. Reviewed examples are types $02, $09 and $0F.
04:A3C4   8  16   CMP #$02
04:A3C6   8  16   BCC $04:A3CC      ; The sole remaining value below two is one. It selects the phase-preserving row change.
04:A3C8   8  16   STA $B8           ; Larger values become +$B8. Types $12, $14 and $15 map to deferred codes $06, $04 and $02 respectively.
04:A3CA   8  16   BRA $04:A402      ; Deferred actions skip the inline pose switch.
```

### 04:A3CC

Select the longer shot timer for one weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:A3CC   8  16   LDA $33
04:A3CE   8  16   CMP #$0A          ; Compare the selection byte rather than the built type.
04:A3D0   8  16   BNE $04:A3D6      ; All other selections use the shorter countdown.
04:A3D2   8  16   LDA #$3C
04:A3D4   8  16   BRA $04:A3D8      ; For selection $0A enter the common timer store with $3C.
```

### 04:A3D6

Switch rows at the outgoing phase, derive the incoming index and restore the remaining duration.

```asm
; Source    M   X   Instruction       Interpretation
04:A3D6   8  16   LDA #$10          ; Default to $10 on the other selections.
04:A3D8   8  16   STA $50           ; Write the countdown consumed by the fallback-row logic at $04:A5D9.
04:A3DA   8  16   STZ $6F           ; Clear the row bias so the firing row is current.
04:A3DC   8  16   LDA $13
04:A3DE   8  16   STA $0001         ; Preserve the outgoing animation countdown in absolute scratch $0001.
04:A3E1   8  16   PHX               ; Save the word-sized slot pointer because the selector initializer uses X.
04:A3E2   8  16   LDA $0F
04:A3E4   8  16   AND #$0F          ; Discard all but the outgoing marker's four phase bits.
04:A3E6   8  16   CLC
04:A3E7   8  16   ADC $0000         ; Add the caller's selector base to the outgoing phase with carry clear.
04:A3EA   8  16   JSR $B8F4         ; $B8F4 records the selector and calls $04:B967. That routine reloads +$13, +$0F and +$17 and restores its caller's widths via PLP.
04:A3ED   8  16   PLX               ; Restore the saved 16-bit slot address.
04:A3EE   8  16   LDA $0F           ; Read the newly loaded marker for the second calculation.
04:A3F0   8  16   AND #$0F
04:A3F2   8  16   CLC
04:A3F3   8  16   ADC $0000         ; Recompute base plus phase from that incoming marker, with carry cleared again.
04:A3F6   8  16   ASL A             ; Double the sum as an eight-bit offset.
04:A3F7   8  16   STA $003C,X       ; Save the doubled value in the new weapon record.
04:A3FA   8  16   STA $1F44         ; Mirror the same byte in shared WRAM.
04:A3FD   8  16   LDA $0001
04:A400   8  16   STA $13           ; Restore the outgoing countdown. Execution falls into the $A402 cleanup that selects byte indices and clears the request.
```

### 04:B829

Preserve the selected slot while classifying a command in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
04:B829   8  16   PHX               ; Push X as a 16-bit address before narrowing the indices.
04:B82A   8  16   SEP #$10          ; Switch to byte X and Y for request and table indexing.
04:B82C   8   8   LDA $33
04:B82E   8   8   BNE $04:B846      ; Nonzero weapon selections go straight to the indexed path.
04:B830   8   8   LDA $59
04:B832   8   8   CMP #$02
04:B834   8   8   BEQ $04:B842      ; One request class uses a direct command without indexing.
04:B836   8   8   CMP #$06
04:B838   8   8   BEQ $04:B83E      ; The next direct class shares its dispatch with the following comparison.
04:B83A   8   8   CMP #$08
04:B83C   8   8   BNE $04:B846      ; Fall back to the table when no direct class matches.
04:B83E   8   8   LDA #$05
04:B840   8   8   BRA $04:B858      ; Branch to the common command call.
```

### 04:B842

Join the second direct class to the same CPU dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B842   8   8   LDA #$04
04:B844   8   8   BRA $04:B858      ; The direct path bypasses the table's sign test.
```

### 04:B846

Use an adjacent byte for request four and restore the word-sized slot register.

```asm
; Source    M   X   Instruction       Interpretation
04:B846   8   8   LDA #$00
04:B848   8   8   LDX $59           ; Use the player request as a temporary byte index.
04:B84A   8   8   CPX #$04
04:B84C   8   8   BNE $04:B84F      ; Requests other than four keep a zero bias.
04:B84E   8   8   INC A             ; Request four adds one to the weapon selection's even offset.
04:B84F   8   8   CLC
04:B850   8   8   ADC $33           ; Compute the byte index with carry clear.
04:B852   8   8   TAX
04:B853   8   8   LDA $B3C4,X       ; Read the CPU dispatch byte at DB:$B3C4 plus that index.
04:B856   8   8   BMI $04:B85C      ; A negative byte suppresses the command and proceeds to the restore.
04:B858   8   8   JSL $01802B       ; Queue only when the direct route or sign test allows it. The callee restores byte widths.
04:B85C   8   8   REP #$10          ; Restore word indices before popping X.
04:B85E   8  16   PLX               ; Recover the original slot base from the stack.
04:B85F   8  16   RTS               ; Return to $A389 with M8 X16.
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/x3-frost-shield/README.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X3WeaponLaunchTests.cs`
- `XSharp.Tests/FrostShieldIntegrationTests.cs`

## Open questions

- The XSharp player preserves the walking countdown around UpdateWeaponInput and advances the gun clock afterward. X3WalkingLaunchReadsTheNewPhaseWhenTheCountdownExpires and X3HeldShieldWalkingKeepsTheScriptCountdownAndAllTenGunOffsets cover related cases in source. This static review did not run those tests or establish full parity for admission, the +$3D gate or deferred actions.
- The normal path assumes D=$09D8, DB=$06, a free slot and the regular builder return via $04:A552. The table lookup uses a 16-bit Y. The byte AND at $04:A3BC does not itself zero the hidden accumulator high byte. The free-slot word was zero and the ordinary successful debit exits with a zero high byte. Alternate callers and out-of-domain selections were not traced.
- For $06:B3DB the reviewed indices are $01 through $18, covering types $00 through $17. The routine has no explicit bounds check. The meanings of all +$3D, +$A9 and +$87 states and the lifetime of the $1F1E latch outside this call remain open. The command helper is described only at the CPU flag and register level.
