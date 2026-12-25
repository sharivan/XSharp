# X3 — Fixed firing poses, shot limits and deferred actions

X3 USA. $04:A407 is a shared shot launcher used by idle, ladder, recovery and scripted callers. It tests the existing limit before refreshing it. Pool failure consumes the request without a debit or pose reset. A normal builder return can succeed with type zero because TYX sets Z from the slot. Activation is separate from the pose decision. With a zero high index byte and DBR $06, alternate remaps of selections $06, $0A and $0C produce types $12, $14 and $15. Their policy codes $06, $04 and $02 dispatch to actions $72, $70 and $6E respectively. Ordinary selection $06 produces type $09 and policy zero, retaining the active record without the direct firing pose. The player entry sets DP to $09D8 and M/X to 8/8. Slot search switches to 8/16 until either cleanup exit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page ($09D8) | +$03 | 1 | Substate. Actions $40 and $5A use it as a byte offset into distinct word tables. | `04:A021`, `04:A07A`, `04:956B` |
| Player direct page ($09D8) | +$33 | 1 | Even weapon selection. Zero and $12 bypass two locks. Selection $0A lengthens the direct firing pose. | `04:A418`, `04:A426`, `04:A464`, `04:A488`, `04:A4A5`, `04:A53A` |
| Player direct page ($09D8) | +$35 | 1 | Active shot count. Compared with the previous limit before refreshing it and incremented only after the late gate. | `04:A412`, `04:A474` |
| Player direct page ($09D8) | +$3B | 1 | High byte of fresh controls. Bit 6 requests a shot if +$59 was clear. | `04:8B4F`, `04:9F71` |
| Player direct page ($09D8) | +$3D | 1 | A nonzero byte suppresses slot activation after the builder and marker writes. Its producer is outside this slice. | `04:A470` |
| Player direct page ($09D8) | +$50 | 1 | Firing timer seed, $3C for selection $0A and $10 otherwise on the direct pose path. Later pose maintenance controls expiry. | `04:A4B1` |
| Player direct page ($09D8) | +$59 | 1 | Pending request kind. Zero permits an ordinary fresh shot. Value $20 defers a support action instead of allocating a shot. Both cleanup exits clear the byte. | `04:8B4B`, `04:9F6D`, `04:A43B`, `04:A404`, `04:A4C7` |
| Player direct page ($09D8) | +$67 | 1 | Cached shot limit. Admission checks its previous value, then refreshes it from the selected weapon row. | `04:A414`, `04:A41F` |
| Player direct page ($09D8) | +$6F | 1 | Pose selector offset. Added to $29 on ladder entry and cleared on direct firing pose installation. | `04:9F68`, `04:A4B3` |
| Player direct page ($09D8) | +$73 | 1 | Offset added to the zero idle firing base before calling the launcher. | `04:830E` |
| Player direct page ($09D8) | +$7D | 1 | Nonzero blocks the allocation path for selections other than zero and $12. | `04:A434` |
| Player direct page ($09D8) | +$87 | 1 | Bit 6 is consumed on a successful builder return, before testing for selection $12 and before late activation suppression. | `04:A45C`, `04:A462` |
| Player direct page ($09D8) | +$8B | 1 | Substate countdown for action $40. Its last phase seeds 200 and attempts firing on each nonzero decrement result. | `04:A074`, `04:A07E`, `04:A081` |
| Player direct page ($09D8) | +$A5 | 1 | Bit 2 gates ordinary special-weapon attempts before testing +$7D. | `04:A42E` |
| Player direct page ($09D8) | +$A9 | 1 | Auxiliary byte copied to shot +$18 for a nonzero request. | `04:A480` |
| Player direct page ($09D8) | +$AC | 1 | Bit 5 inhibits this launcher before the count comparison. | `04:A40C` |
| Player direct page ($09D8) | +$B6 | 2 | A 16-bit Y load reads +$B6 and +$B7. Byte transfer into A and STA forward only the low character byte to shot +$0B. | `04:A48C`, `04:A48E`, `04:A48F` |
| Player direct page ($09D8) | +$B8 | 1 | Deferred action code. The policy table can select $02, $04 or $06. Support request $20 writes $08. Dispatch clears the code before tail transfer. | `04:A445`, `04:A4A1`, `04:A609` |
| Low WRAM | $0000 | 1 | Scratch byte containing the raw selector supplied by the caller. Its doubled value identifies the shot pose and its original value initializes the animation. | `04:A407`, `04:A4B5`, `04:A4BF` |
| Low WRAM | $0004 | 1 | Low byte of the remap offset prepared by the debit helper. Zero selects the basic row and $0B the alternate row. | `04:A53E` |
| Low WRAM | $1F1E | 1 | Shared shot marker, zero when available and type plus one after builder success. It is written before +$3D can prevent activation. | `04:A421`, `04:A456`, `04:A492` |
| Low WRAM | $1F44 | 1 | Mirror of the doubled firing selector also written to the active record. | `04:A4BC` |
| Shot record indexed by X ($10D8..$12D8, stride $40) | +$00 | 1 | Low byte of the slot occupancy word. Incrementing it activates a free slot after the late gate. | `04:A476` |
| Shot record indexed by Y | +$0A | 1 | Builder type. A valid nonnegative special-weapon remap replaces the candidate here. | `04:A547` |
| Shot record indexed by X | +$0B | 1 | Character byte for selection zero. Other selections store zero. | `04:A48F` |
| Shot record indexed by X | +$18 | 1 | Cleared on activation, then overwritten with +$A9 only for a pending request. | `04:A479`, `04:A482` |
| Shot record indexed by X | +$3C | 1 | Byte offset equal to twice the caller selector on the direct firing-pose path. | `04:A4B9` |
| ROM data bank $06 | $B380 | 10 | Ten verified one-byte limits for even selections $00 through $12. In order the limits are 3, 2, 1, 1, 1, 1, 1, 2, 3 and 3. The index is selection divided by two. | `04:A41C` |
| ROM data bank $06 | $B38B | 22 | Two rows with stride $0B. Ordinary even selections $02 through $10 use columns 1 through 8. The byte gives the shot type. | `04:A542` |
| ROM data bank $06 | $B3DB | 25 | Reviewed range of the byte policy table, offsets $00 through $18. Type plus one selects the row. Zero skips pose installation, one uses the caller pose and larger observed codes defer an action. This is not a proven upper bound for other callers. | `04:A498` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8311` | `07 A4` | `04` | `04:A407` | `04:8310` | Idle entry passes the selector derived from +$73. |
| `04:8B58` | `07 A4` | `04` | `04:A407` | `04:8B57` | Ground dash recovery supplies $1E. |
| `04:9F7D` | `07 A4` | `04` | `04:A407` | `04:9F7C` | Ladder firing supplies $29. |
| `04:9584` | `D0 96` | `04` | `04:96D0` | `04:956D` | Action $5A substate $14 indexes the word at $9570 + $14. |
| `04:96DA` | `07 A4` | `04` | `04:A407` | `04:96D9` | Periodic call with selector $21. |
| `04:A028` | `74 A0` | `04` | `04:A074` | `04:A023` | Action $40 substate $02 selects the window setup. |
| `04:A02A` | `81 A0` | `04` | `04:A081` | `04:A023` | Action $40 substate $04 selects the countdown and shot attempts. |
| `04:A093` | `07 A4` | `04` | `04:A407` | `04:A092` | Repeated requests supply selector zero. |
| `04:A098` | `17 A6` | `04` | `04:A617` | `04:A097` | Maintain the fallback animation after the repeated shot attempt. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Long call to search the weapon record pool before the builder. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | The common shot builder and resource gate use the 16-bit slot offset. |
| `04:A45A` | `29 B8` | `04` | `04:B829` | `04:A459` | Common command preparation before the late activation check. |
| `04:A4C3` | `F4 B8` | `04` | `04:B8F4` | `04:A4C2` | Initialize the script selected by the original byte. |
| `04:A60E` | `ED A7` | `04` | `04:A7ED` | `04:A60B` | Deferred code $02 selects action $6E. |
| `04:A610` | `F5 A7` | `04` | `04:A7F5` | `04:A60B` | Deferred code $04 selects action $70. |
| `04:A612` | `FD A7` | `04` | `04:A7FD` | `04:A60B` | Deferred code $06 selects action $72. |
| `04:A614` | `81 A8` | `04` | `04:A881` | `04:A60B` | Deferred code $08 selects action $5C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:830B

Supply the idle firing selector.

```asm
; Source    M   X   Instruction       Interpretation
04:830B   8   8   LDA #$00
04:830D   8   8   CLC
04:830E   8   8   ADC $73           ; Idle adds +$73 to a zero base with carry clear. The caller arrives on a pending request or fresh Shot.
04:8310   8   8   JSR $A407         ; Pass the resulting selector to the fixed-pose launcher with byte A and indices.
```

### 04:8B4B

Service firing during ground dash recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:8B4B   8   8   LDA $59
04:8B4D   8   8   BNE $04:8B55      ; A pending request bypasses the fresh Shot test.
04:8B4F   8   8   LDA $3B
04:8B51   8   8   BIT #$40
04:8B53   8   8   BEQ $04:8B5A      ; Without a request, skip the launcher when +$3B bit 6 is clear.
04:8B55   8   8   LDA #$1E
04:8B57   8   8   JSR $A407         ; Pass selector $1E, also used by airborne recovery at $04:8BAC.
04:8B5A   8   8   DEC $4E           ; Only then decrement the recovery timer.
```

### 04:9F51

Choose the ladder pose and service a pending or fresh shot.

```asm
; Source    M   X   Instruction       Interpretation
04:9F51   8   8   LDX $03
04:9F53   8   8   BNE $04:9F6D      ; A nonzero substate skips ladder entry.
04:9F55   8   8   INC $03           ; Mark entry complete.
04:9F57   8   8   INC $64           ; Increment +$64 and clear the current contact snapshot and its two inputs.
04:9F59   8   8   STZ $5E
04:9F5B   8   8   STZ $2B
04:9F5D   8   8   STZ $2C
04:9F5F   8   8   JSR $AF67         ; Call the ladder entry helper before restoring the air-speed reference.
04:9F62   8   8   JSR $B905         ; Restore +$5C to $0178.
04:9F65   8   8   LDA #$29
04:9F67   8   8   CLC
04:9F68   8   8   ADC $6F           ; Add the current firing pose offset to $29.
04:9F6A   8   8   JSR $B8F4         ; Initialize the ladder pose.
04:9F6D   8   8   LDA $59
04:9F6F   8   8   BNE $04:9F77      ; A pending request skips the fresh input requirement.
04:9F71   8   8   LDA $3B
04:9F73   8   8   BIT #$40
04:9F75   8   8   BEQ $04:9F7F      ; Skip firing if fresh Shot is clear.
04:9F77   8   8   JSR $A62A         ; Update facing from held Left or Right before attempting the shot.
04:9F7A   8   8   LDA #$29
04:9F7C   8   8   JSR $A407         ; The firing selector passed here is always $29, without the +$6F offset.
04:9F7F   8   8   STZ $1C           ; Clear both vertical velocity bytes regardless of the launch result.
04:9F81   8   8   STZ $1D
```

### 04:956B

Dispatch the substate of action $5A.

```asm
; Source    M   X   Instruction       Interpretation
04:956B   8   8   LDX $03           ; Use the substate directly as a byte offset into a word table.
04:956D   8   8   JMP ($9570,X)     ; Substate $14 selects the periodic firing path.
```

### 04:96D0

Gate an automatic firing request by the shared counter.

```asm
; Source    M   X   Instruction       Interpretation
04:96D0   8   8   LDA $09CC
04:96D3   8   8   AND #$07          ; Mask the three low bits of $09CC.
04:96D5   8   8   BNE $04:96DC      ; Only a multiple of eight reaches the launch call.
04:96D7   8   8   LDA #$21
04:96D9   8   8   JSR $A407         ; Supply selector $21 with no fresh Shot check at this site. The common gate can still reject the request.
```

### 04:A021

Dispatch the substate of action $40.

```asm
; Source    M   X   Instruction       Interpretation
04:A021   8   8   LDX $03           ; Load the even substate byte.
04:A023   8   8   JMP ($A026,X)     ; Offsets $00, $02 and $04 select three adjacent program-bank words.
```

### 04:A074

Prepare the repeated call window.

```asm
; Source    M   X   Instruction       Interpretation
04:A074   8   8   DEC $8B
04:A076   8   8   BNE $04:A080      ; Stay in the waiting substate until the byte timer reaches zero.
04:A078   8   8   LDA #$04
04:A07A   8   8   STA $03           ; Select the last substate.
04:A07C   8   8   LDA #$C8
04:A07E   8   8   STA $8B           ; Seed 200 ticks. The next substate decrements before testing whether to request a shot.
04:A080   8   8   RTS
```

### 04:A081

Exit the repeated request window at zero.

```asm
; Source    M   X   Instruction       Interpretation
04:A081   8   8   DEC $8B
04:A083   8   8   BNE $04:A090      ; Request a shot only for nonzero results. A window starting at 200 allows 199 attempts if uninterrupted.
04:A085   8   8   STZ $1F45         ; Clear $1F45 and $1F4F on the expiration update.
04:A088   8   8   STZ $1F4F
04:A08B   8   8   LDA #$1E
04:A08D   8   8   JMP $B900         ; Request action $1E instead of making another launch attempt.
```

### 04:A090

Attempt a shot on each continuing update.

```asm
; Source    M   X   Instruction       Interpretation
04:A090   8   8   LDA #$00
04:A092   8   8   JSR $A407         ; Pass selector zero without checking the fresh Shot bit here.
04:A095   8   8   LDA #$50
04:A097   8   8   JMP $A617         ; Then run pose maintenance with fallback $50, even after a rejected attempt.
```

### 04:A402

Consume the pending request on early exit.

```asm
; Source    M   X   Instruction       Interpretation
04:A402   8  16   SEP #$10          ; The other launcher arrives from $04:A377 or $04:A37F with 16-bit indices. The early branches below arrive with 8-bit indices. Both leave in byte mode.
04:A404   8   8   STZ $59           ; Clear the request byte only. No animation reset or slot release is performed here.
04:A406   8   8   RTS
```

### 04:A407

Save the caller selector and check the transient lock.

```asm
; Source    M   X   Instruction       Interpretation
04:A407   8   8   STA $0000         ; Store the 8-bit selector at absolute $0000, outside the player direct page.
04:A40A   8   8   LDA #$20
04:A40C   8   8   BIT $AC
04:A40E   8   8   BEQ $04:A412      ; Proceed only when +$AC bit 5 is clear.
04:A410   8   8   BRA $04:A402      ; A lock discards the request before the count check.
```

### 04:A412

Check the old shot limit before installing the table value.

```asm
; Source    M   X   Instruction       Interpretation
04:A412   8   8   LDA $35
04:A414   8   8   CMP $67           ; Compare the unsigned active count against the limit already present at +$67.
04:A416   8   8   BCS $04:A402      ; An equal or higher count rejects the request without refreshing the limit.
04:A418   8   8   LDA $33
04:A41A   8   8   LSR A             ; Divide the even selection byte by two for the byte table.
04:A41B   8   8   TAX
04:A41C   8   8   LDA $B380,X       ; DBR $06 gives the weapon limit at $06:B380 + index.
04:A41F   8   8   STA $67           ; Refresh +$67 for later calls. This does not recheck the current request.
04:A421   8   8   LDA $1F1E
04:A424   8   8   BNE $04:A402      ; Reject a second request if $1F1E is already nonzero, even after refreshing +$67.
04:A426   8   8   LDA $33
04:A428   8   8   BEQ $04:A43B      ; Selection zero bypasses both additional locks.
04:A42A   8   8   CMP #$12
04:A42C   8   8   BEQ $04:A43B      ; Hyper Charge ($12) also bypasses them.
04:A42E   8   8   LDA $A5
04:A430   8   8   BIT #$04
04:A432   8   8   BNE $04:A402      ; Other selections stop when +$A5 bit 2 is set.
04:A434   8   8   LDA $7D
04:A436   8   8   BEQ $04:A43B      ; A zero +$7D permits the request-kind test.
04:A438   8   8   JMP $A4C5         ; A nonzero +$7D skips allocation and takes the second cleanup exit.
```

### 04:A43B

Separate support request $20 from shots before the pool search.

```asm
; Source    M   X   Instruction       Interpretation
04:A43B   8   8   LDA $59
04:A43D   8   8   CMP #$20
04:A43F   8   8   BNE $04:A44A      ; Every request except $20 proceeds to the shot allocator.
04:A441   8   8   STZ $59           ; Consume the support request immediately.
04:A443   8   8   LDA #$08
04:A445   8   8   STA $B8           ; Set deferred action code $08. This code indexes the fourth word of the deferred table after subtraction.
04:A447   8   8   JMP $A4C5         ; Skip shot allocation and charging.
```

### 04:A44A

Search for a free shot record.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; The pool scans nine records at $10D8..$12D8, stride $40. It returns 8-bit A and 16-bit indices on both paths.
```

### 04:A44E

Distinguish pool exhaustion, builder rejection, record activation and pose policy.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Z clear from the pool search means no record was free. Skip the builder and any energy debit.
04:A450   8  16   JSR $A4CA         ; The common builder can seed a type byte before deciding whether to debit. X is the free slot offset on normal success.
04:A453   8  16   BEQ $04:A4C5      ; Branch on Z set. On normal success $04:A552 executes TYX, setting Z from the nonzero slot offset even if A holds type zero.
04:A455   8  16   INC A             ; Bias the returned type by one so type zero still gives a nonzero marker.
04:A456   8  16   STA $1F1E         ; Publish the marker before the late +$3D gate.
04:A459   8  16   JSR $B829         ; The command helper saves and restores 16-bit X while using byte indices internally.
04:A45C   8  16   BIT $87
04:A45E   8  16   BVC $04:A470      ; Skip the next command path if +$87 bit 6 is clear.
04:A460   8  16   LDA #$40
04:A462   8  16   TRB $87           ; Consume bit 6 before testing selection $12.
04:A464   8  16   LDA $33
04:A466   8  16   CMP #$12
04:A468   8  16   BEQ $04:A470      ; Hyper Charge skips the extra command, leaving the bit cleared.
04:A46A   8  16   LDA #$03
04:A46C   8  16   JSL $01802B       ; Submit the CPU-side command. The queue entry saves index registers and processor status.
04:A470   8  16   LDA $3D
04:A472   8  16   BNE $04:A4C5      ; A nonzero +$3D skips activation, after the marker and any builder debit. This exit does not roll either back.
04:A474   8  16   INC $35           ; Increment the active count.
04:A476   8  16   INC $0000,X       ; Activate the chosen record by incrementing its leading byte.
04:A479   8  16   STZ $0018,X       ; Default the auxiliary shot byte to zero.
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485      ; Request zero retains the default.
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X       ; For a nonzero request copy +$A9 to shot +$18.
04:A485   8  16   LDY #$0000        ; Prepare a zero subtype for nonzero selections. The immediate is a word because Y is 16-bit.
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E
04:A48C   8  16   LDY $B6           ; For selection zero load two bytes at +$B6. Only the low byte is subsequently stored.
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Write the resulting byte to shot +$0B.
04:A492   8  16   LDA $1F1E         ; Reload the type-plus-one marker.
04:A495   8  16   AND #$FF          ; A is 8-bit. This mask leaves the hidden accumulator high byte unchanged.
04:A497   8  16   TAY               ; TAY transfers to 16-bit Y. The byte-table interpretation assumes a zero high byte.
04:A498   8  16   LDA $B3DB,Y       ; Read the corresponding policy byte at $06:B3DB + Y under DBR $06.
04:A49B   8  16   BEQ $04:A4C5      ; Zero keeps the shot active and skips the firing pose.
04:A49D   8  16   CMP #$02
04:A49F   8  16   BCC $04:A4A5      ; A value of one installs the caller selector.
04:A4A1   8  16   STA $B8           ; Larger values request a deferred action through +$B8.
04:A4A3   8  16   BRA $04:A4C5      ; Skip the direct pose writes when deferring an action.
```

### 04:A4A5

Choose the extended firing timer.

```asm
; Source    M   X   Instruction       Interpretation
04:A4A5   8  16   LDA $33
04:A4A7   8  16   CMP #$0A
04:A4A9   8  16   BNE $04:A4AF      ; Only selection $0A uses the long timer.
04:A4AB   8  16   LDA #$3C
04:A4AD   8  16   BRA $04:A4B1      ; Pass 60 to the common pose setup.
```

### 04:A4AF

Install a firing pose without the moving launcher phase adjustment.

```asm
; Source    M   X   Instruction       Interpretation
04:A4AF   8  16   LDA #$10          ; Default to 16 timer units.
04:A4B1   8  16   STA $50           ; Store the chosen firing timer.
04:A4B3   8  16   STZ $6F           ; Clear the ordinary pose offset.
04:A4B5   8  16   LDA $0000         ; Reload the caller selector from scratch.
04:A4B8   8  16   ASL A
04:A4B9   8  16   STA $003C,X       ; Store twice the selector, modulo 256, at shot +$3C.
04:A4BC   8  16   STA $1F44         ; Mirror the doubled byte at $1F44.
04:A4BF   8  16   LDA $0000
04:A4C2   8  16   JSR $B8F4         ; Load the animation using the original undoubled selector. No phase nibble is added.
```

### 04:A4C5

Normalize widths and consume the request.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Post-search paths arrive with 16-bit indices. Earlier bypasses can already have byte indices.
04:A4C7   8   8   STZ $59           ; All exits through this point clear +$59, including pool exhaustion and a successful launch.
04:A4C9   8   8   RTS
```

### 04:A53A

Resolve the ordinary special-weapon type between the debit and the builder return.

```asm
; Source    M   X   Instruction       Interpretation
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Halve the even selection. The zero and $12 paths bypass this remap.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add the debit helper offset, zero normally or $0B for request four.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; With DBR $06, read the remapped type from $06:B38B plus the computed index.
04:A545   8  16   BMI $04:A553      ; A high-bit entry branches directly to $04:A553, bypassing the TYX success path. The reviewed ordinary selection rows are nonnegative.
04:A547   8  16   STA $000A,Y       ; Replace the candidate type at shot +$0A before returning through $04:A54A.
```

### 04:A605

Resolve the nonzero deferred code in the post-action service.

```asm
; Source    M   X   Instruction       Interpretation
04:A605   8   8   SEC
04:A606   8   8   SBC #$02          ; Subtract two from +$B8, already loaded and checked by $04:A600. Codes 2, 4, 6 and 8 produce word offsets 0, 2, 4 and 6.
04:A608   8   8   TAX
04:A609   8   8   STZ $B8           ; Consume the code before dispatch.
04:A60B   8   8   JMP ($A60E,X)     ; Jump through the four program-bank words at $04:A60E. No local bounds check protects arbitrary codes.
```

### 04:A7ED

Apply deferred code $02.

```asm
; Source    M   X   Instruction       Interpretation
04:A7ED   8   8   SEP #$30
04:A7EF   8   8   LDA #$6E
04:A7F1   8   8   JSR $B900         ; Request action $6E with substate zero. The charged remap for selection $0C leads here through the policy table.
04:A7F4   8   8   RTS
```

### 04:A7F5

Apply deferred code $04.

```asm
; Source    M   X   Instruction       Interpretation
04:A7F5   8   8   SEP #$30
04:A7F7   8   8   LDA #$70
04:A7F9   8   8   JSR $B900         ; Request action $70 with substate zero. The charged remap for selection $0A leads here through the policy table.
04:A7FC   8   8   RTS
```

### 04:A7FD

Apply deferred code $06.

```asm
; Source    M   X   Instruction       Interpretation
04:A7FD   8   8   SEP #$30
04:A7FF   8   8   LDA #$72
04:A801   8   8   JSR $B900         ; Request action $72 with substate zero. The charged remap for selection $06 leads here through the policy table.
04:A804   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/x3-triad-thunder/README.md`
- `XSharp/Engine/NativeFrostShield.cs`
- `XSharp/Engine/NativeAcidBurst.cs`

## Open questions

- Static analysis of the local revision. No runtime evidence here proves the frequency of the late +$3D veto, the full range of +$59, or which scripted attempts result in an active record.
- The absolute ROM loads use the ordinary DBR $06 assumption from $00:8038..803B. TAY at $04:A497 uses a 16-bit destination. A byte AND cannot independently zero the hidden accumulator high byte. The free-slot word and normal debit paths provide zero-high values, but every exceptional input has not been traced.
- The remap analysis covers ordinary even selections $02 through $10 and offsets $00 and $0B. A negative row would jump past TYX. No such path is claimed for these selections.
- NativeFrostShield.cs and NativeAcidBurst.cs enforce per-weapon count limits directly. These checks alone do not establish equivalence to the old-limit comparison followed by refresh, particularly when $04:AE7B has just set +$67 to five. The gameplay effect remains unverified.
