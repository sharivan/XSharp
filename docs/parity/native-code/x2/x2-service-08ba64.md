# X2 — Ground dash entry, movement budget and auxiliary slot gates

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. $08:BA64 only installs state $14 and clears its substate. Admission is shared at $BB49, before either caller enters this veneer. The player dispatcher can then select $08:9C70 on the same update. State $14 first uses the six-byte movement record at DB:$AE99, tests a newly pressed Jump before support and checks the forward side and held input before adding horizontal speed. An uninterrupted dash integrates 33 times including the entry and expiry updates. Auxiliary requests have their own phase, pool, material and animation gates. No new emulation. In the retained right-2 CSV, steps 11, 12, 43, 44 and 45 have X values 32768, 33653, 61088, 61973 and 61973 subpixels. Step 44 records $20/$00 and retains +885. The left case first accepts -885 at step 14.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Even state byte offset into the dispatch table. Ground admission tests $00, $02, $04 and $0A. The veneer writes $14. | `08:962F`, `08:BB49`, `08:C664`, `08:BE74` |
| Player direct page $09D8 | +$03 | 1 | Cleared on request and incremented to one when ground dash initializes. | `08:C666`, `08:9C70`, `08:9C74` |
| Player direct page $09D8 | +$1A | 2 | Signed horizontal velocity at 1/256 pixel per movement step. The ground record gives +885 right or -885 left. | `08:BE8C` |
| Player direct page $09D8 | +$1C | 2 | Vertical velocity word. The transient high byte $FF is replaced by zero in the ordinary dash setup. | `08:9C78`, `08:BE91` |
| Player direct page $09D8 | +$20 | 2 | Shape offset in the inherited data bank. $B045 during the dash, $A153 restored before jump or fall. | `08:9C9E`, `08:D5B7`, `08:C3C4` |
| Player direct page $09D8 | +$29 | 2 | Adjacent signed byte offsets for horizontal and vertical terrain samples, in pixels. | `08:D5C3`, `08:D5C8`, `08:D5DC`, `08:D5F0`, `08:C219`, `08:C21D`, `08:C229` |
| Player direct page $09D8 | +$31 | 2 | Second word initialized to $9609. No dereference established by these blocks. | `08:9CA3` |
| Player direct page $09D8 | +$36 | 2 | Held mapped word. Low bit mask $80 is Dash. High byte masks $01 and $02 are Right and Left. | `08:C2F9`, `08:C304`, `08:C30A` |
| Player direct page $09D8 | +$3B | 1 | High byte of fresh mapped input. Bit 6 is Shot and bit 7 is Jump. | `08:9CB2`, `08:9CBD` |
| Player direct page $09D8 | +$52 | 1 | Remaining dash counter. Decrement occurs after a movement step. Bit 7 terminates after going from zero to $FF. | `08:9CA9`, `08:9CF2` |
| Player direct page $09D8 | +$55 | 1 | Separate byte initialized to $10 during the first ground dash dispatch. | `08:9C92` |
| Player direct page $09D8 | +$5C | 2 | Positive movement magnitude $0375 independent of the sign in +$1A. | `08:9C99` |
| Player direct page $09D8 | +$5E | 1 | Contact mask. Bit 2 is support, bits 0 and 1 indicate right and left obstructions. | `08:9CCF`, `08:9CE3` |
| Player direct page $09D8 | +$69 | 1 | Bit 6 chooses right when set. The 16-bit BIT at +$68 reads this same flag into V. | `08:BE84`, `08:9CDD`, `08:C2F3`, `08:C2FE` |
| Player direct page $09D8 | +$75 | 1 | Successful $31 allocation count for this dash. Starts at zero. The request is skipped from six onward. | `08:9C7A`, `08:C1D6`, `08:C1F5` |
| Player direct page $09D8 | +$7E | 1 | Origin bit 6, clear for the command and set for the button. The continuation test chooses its branch using V. | `08:BB2E`, `08:BBBF`, `08:C2ED` |
| Low WRAM | $09CC | 1 | Phase source. The primary auxiliary slot gate requires the two low bits to be zero. | `08:C1DC`, `08:C1DF` |
| Low WRAM | $1F40 | 2 | Unsigned height reference. Zero disables the comparison with the integer Y word. | `08:C01F`, `08:C024` |
| Movement record at DB:$AE5D | +$3C | 6 | Stride six bytes per state ordinal. For state $14, DB=$06 gives $06:AE99. Bytes 0-1 hold X magnitude, 2-3 initial Y speed, 4 acceleration. The sixth byte is unused here. | `08:BE81`, `08:BE8E`, `08:BE95` |
| Auxiliary pool in low WRAM | $1818 + n * $20 | 32 | Slot indices 0 to 39. Word zero indicates availability, +$0A is type, +$0B subtype, +$11 flags, +$05 and +$08 integer coordinates. | `00:DA99`, `00:DA9C`, `00:DAA3`, `00:DAA7`, `08:C1FC`, `08:C1FF`, `08:C204`, `08:C20E`, `08:C213`, `08:C240`, `08:C24D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9648` | `70 9C` | `08` | `08:9C70` | `08:9631` | The program-bank word at $9634+$14 selects the ground dash. The table contains 51 words from $9634 through $9699, with no local bounds check on the final index. |
| `08:BB25` | `49 BB` | `08` | `08:BB49` | `08:BB24` | Ground gate from the command route. |
| `08:BBB9` | `49 BB` | `08` | `08:BB49` | `08:BBB8` | Ground gate from the button route. |
| `08:BB31` | `64 BA` | `08` | `08:BA64` | `08:BB30` | Tail jump after clearing origin bit 6. |
| `08:BBC2` | `64 BA` | `08` | `08:BA64` | `08:BBC1` | Tail jump after setting origin bit 6. |
| `08:BA69` | `64 C6` | `08` | `08:C664` | `08:BA68` | State and substate writer in the program bank. |
| `08:9C7D` | `74 BE` | `08` | `08:BE74` | `08:9C7C` | Initial movement-record reader. |
| `08:9CAC` | `D0 C1` | `08` | `08:C1D0` | `08:9CAB` | Primary auxiliary request before contact checks. |
| `08:9CC4` | `B5 D5 08` | encoded | `08:D5B5` | `08:9CC3` | Jump headroom probe on the fresh edge path. |
| `08:9CCA` | `BF C3` | `08` | `08:C3BF` | `08:9CC9` | Shape reset before Jump. |
| `08:9CD6` | `BF C3` | `08` | `08:C3BF` | `08:9CD5` | Shape reset before fall. |
| `08:9CE8` | `ED C2` | `08` | `08:C2ED` | `08:9CE7` | Continuation based on the origin bit. |
| `08:9CED` | `72 BA` | `08` | `08:BA72` | `08:9CEC` | Request ground recovery before movement or after expiry. |
| `08:9CF0` | `10 C6` | `08` | `08:C610` | `08:9CEF` | Horizontal integration wrapper. |
| `08:9CFD` | `32 C2` | `08` | `08:C232` | `08:9CFC` | Secondary request on nonterminal movement. |
| `08:C1E4` | `1D C0` | `08` | `08:C01D` | `08:C1E3` | Height comparison helper. |
| `08:C1EB` | `19 C2` | `08` | `08:C219` | `08:C1EA` | Downward sample helper. |
| `08:C1F0` | `97 DA 00` | encoded | `00:DA97` | `08:C1EF` | First auxiliary pool search. |
| `08:C236` | `97 DA 00` | encoded | `00:DA97` | `08:C235` | Second auxiliary pool search. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

The initial DB setup establishes the bank used for the movement record interpretation.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; After the word copy loop entered with REP #$30 at $801E, select byte accumulator and indices before pushing the bank byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DBR with $06. Absolute low WRAM accesses still see the low mirror.
```

### 08:9608

The active player routine runs command parsing before the separate Dash edge routine. D=$09D8, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
08:9608   8   8   JSR $BAE7         ; The repeated-direction path can install state $14.
08:960B   8   8   JSR $BB8D         ; The fresh Dash path follows it. A prior $14 is outside the eligible ground set.
08:960E   8   8   JSR $BFAD         ; A further service and the pending-transition checks intervene before the dispatch below.
```

### 08:962F

The active state table is distinct from the outer player phase table.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Load the final byte offset after any competing transition.
08:9631   8   8   JMP ($9634,X)     ; Offset $14 selects the bank-$08 word at $9648. The target is $9C70.
```

### 08:BB24

Second direction edge. Admission precedes the command-specific facing refresh.

```asm
; Source    M   X   Instruction       Interpretation
08:BB24   8   8   JSR $BB49         ; Call the common gate with byte A and indices.
08:BB27   8   8   BNE $08:BB33      ; A nonzero result falls through to a separate airborne attempt at $BB33.
08:BB29   8   8   JSR $B96A         ; Resolve the held horizontal direction. The earlier probe already ran.
08:BB2C   8   8   LDA #$40
08:BB2E   8   8   TRB $7E           ; Clear origin bit 6. Continuation will test forward input.
08:BB30   8   8   JMP $BA64         ; Tail jump to the state writer veneer.
```

### 08:BBB8

Fresh Dash edge after the wall-buffer logic. The successful button route keeps the existing facing.

```asm
; Source    M   X   Instruction       Interpretation
08:BBB8   8   8   JSR $BB49         ; Call the same ground gate.
08:BBBB   8   8   BNE $08:BBC4      ; Failure tries the air route instead.
08:BBBD   8   8   LDA #$40
08:BBBF   8   8   TSB $7E           ; Set bit 6 of the origin latch.
08:BBC1   8   8   JMP $BA64         ; Join the same ground-state request.
```

### 08:BB49

The ground test admits exactly four incoming main states to the obstruction check.

```asm
; Source    M   X   Instruction       Interpretation
08:BB49   8   8   LDA $02
08:BB4B   8   8   BEQ $08:BB5C      ; State $00 is eligible.
08:BB4D   8   8   CMP #$02
08:BB4F   8   8   BEQ $08:BB5C      ; State $02 is eligible.
08:BB51   8   8   CMP #$04
08:BB53   8   8   BEQ $08:BB5C      ; State $04 is eligible.
08:BB55   8   8   CMP #$0A
08:BB57   8   8   BEQ $08:BB5C      ; State $0A is the final eligible value.
08:BB59   8   8   LDA #$01          ; Return one with Z clear for a disallowed or obstructed request.
08:BB5B   8   8   RTS
```

### 08:BB5C

Ground admission uses a carry result. The ground route has no boots requirement here.

```asm
; Source    M   X   Instruction       Interpretation
08:BB5C   8   8   JSL $08D60C       ; The two-point probe uses the pre-dash shape, returning with byte indices.
08:BB60   8   8   BCS $08:BB59      ; Carry set rejects the request.
08:BB62   8   8   LDA #$00          ; Return zero with Z set on success.
08:BB64   8   8   RTS
```

### 08:BA64

The assigned entry selects a state without loading movement parameters.

```asm
; Source    M   X   Instruction       Interpretation
08:BA64   8   8   SEP #$30          ; Restore M8/X8 explicitly regardless of caller.
08:BA66   8   8   LDA #$14          ; State offset $14 is decimal 20 in the existing CSV.
08:BA68   8   8   JMP $C664         ; Tail jump, leaving the parser return address in place.
```

### 08:C664

Apply the request with M8/X8 from the veneer.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Write the main state byte.
08:C666   8   8   STZ $03           ; Clear only the substate. No movement or timer update occurs here.
08:C668   8   8   RTS
```

### 08:9C70

Ground-dash entry and early jump. On entry X and A are bytes. REP widens only A for three word stores.

```asm
; Source    M   X   Instruction       Interpretation
08:9C70   8   8   LDX $03
08:9C72   8   8   BNE $08:9CAB      ; Any nonzero substate skips initialization, starting at the auxiliary gate.
08:9C74   8   8   INC $03           ; First invocation changes substate from zero to one.
08:9C76   8   8   LDA #$FF
08:9C78   8   8   STA $1D           ; Briefly set the high byte of VY. The following record load overwrites the entire velocity word.
08:9C7A   8   8   STZ $75           ; Reset the count of successful type-$31 allocations.
08:9C7C   8   8   JSR $BE74         ; Load the signed horizontal and initial vertical motion from state $14.
08:9C7F   8   8   LDA #$0A
08:9C81   8   8   JSL $008549       ; Submit a system command through a status-preserving long call.
08:9C85   8   8   JSR $B97C         ; Set the player image selector and related slots before requesting an animation.
08:9C88   8   8   LDA #$13
08:9C8A   8   8   CLC
08:9C8B   8   8   ADC $6F
08:9C8D   8   8   JSR $C65A         ; Request animation index $13 plus the byte at +$6F.
08:9C90   8   8   LDA #$10
08:9C92   8   8   STA $55           ; Initialize a separate byte to $10. It is not the dash duration.
08:9C94   8   8   REP #$20          ; Use word-sized A while keeping X and Y byte-sized.
08:9C96  16   8   LDA #$0375
08:9C99  16   8   STA $5C           ; Save the unsigned speed magnitude $0375 in the separate movement field.
08:9C9B  16   8   LDA #$B045
08:9C9E  16   8   STA $20           ; Install the dash shape offset $B045 for the later headroom check.
08:9CA0  16   8   LDA #$9609
08:9CA3  16   8   STA $31           ; Write $9609 into a second word. Its consumer is outside this trace.
08:9CA5  16   8   SEP #$20          ; Return to M8 before loading the countdown.
08:9CA7   8   8   LDA #$20
08:9CA9   8   8   STA $52           ; 32 is the initial value, including a valid zero before underflow.
08:9CAB   8   8   JSR $C1D0         ; Attempt an auxiliary allocation before all action and contact exits, even on entry.
08:9CAE   8   8   LDA $59
08:9CB0   8   8   BNE $08:9CB8      ; Nonzero +$59 goes directly to the shot-related call.
08:9CB2   8   8   LDA $3B
08:9CB4   8   8   BIT #$40
08:9CB6   8   8   BEQ $08:9CBD      ; Otherwise a missing fresh Shot bit skips the call.
08:9CB8   8   8   LDA #$13
08:9CBA   8   8   JSR $B6E7         ; Pass $13 to the shot service. A request alone does not establish projectile creation.
08:9CBD   8   8   LDA $3B           ; Start the fresh Jump test at this opcode.
08:9CBF   8   8   BIT #$80
08:9CC1   8   8   BEQ $08:9CCF      ; Without bit $80 continue to the support test.
08:9CC3   8   8   JSL $08D5B5       ; Check three overhead samples in the current shape.
08:9CC7   8   8   BCS $08:9CCF      ; Blocked headroom falls through to ordinary support handling at $9CCF.
08:9CC9   8   8   JSR $C3BF         ; Restore shape $A153 before leaving the dash.
08:9CCC   8   8   JMP $B9C8         ; Tail jump to the jump handler without testing support or applying the regular dash step.
```

### 08:9CCF

Support test after the jump opportunity.

```asm
; Source    M   X   Instruction       Interpretation
08:9CCF   8   8   LDA $5E
08:9CD1   8   8   BIT #$04
08:9CD3   8   8   BNE $08:9CDB      ; Support bit 2 set continues the ground dash.
08:9CD5   8   8   JSR $C3BF         ; Restore the ordinary shape when support is gone.
08:9CD8   8   8   JMP $BA25         ; Request fall instead of grounded recovery.
```

### 08:9CDB

Use the forward contact bit before evaluating held input.

```asm
; Source    M   X   Instruction       Interpretation
08:9CDB   8   8   LDA #$01
08:9CDD   8   8   BIT $69           ; BIT copies bit 6 of +$69 into V.
08:9CDF   8   8   BVS $08:9CE3      ; Keep mask $01 for right. Left selects $02.
08:9CE1   8   8   LDA #$02
08:9CE3   8   8   BIT $5E
08:9CE5   8   8   BNE $08:9CEC      ; A matching side contact requests recovery before movement.
08:9CE7   8   8   JSR $C2ED         ; Evaluate continuation according to the latched origin.
08:9CEA   8   8   BNE $08:9CEF      ; Z clear permits movement. Otherwise use the same recovery path.
08:9CEC   8   8   JMP $BA72         ; Request $20/$00. Unlike Jump or falling this branch does not restore shape here.
```

### 08:9CEF

Successful horizontal update and expiry. The final movement occurs before the timer result.

```asm
; Source    M   X   Instruction       Interpretation
08:9CEF   8   8   JSR $C610         ; The wrapper at $C610 adds signed +$1A to the packed horizontal coordinate.
08:9CF2   8   8   DEC $52           ; Decrement only after moving. The first step leaves $1F.
08:9CF4   8   8   BMI $08:9CEC      ; Branch on bit 7 after decrement. Step 32 leaves zero, step 33 leaves $FF and requests recovery.
08:9CF6   8   8   BIT $0F
08:9CF8   8   8   BVC $08:9CFF      ; Skip the second auxiliary request unless animation bit 6 is set.
08:9CFA   8   8   LDA #$01
08:9CFC   8   8   JSR $C232         ; Request type $0B with subtype one on the nonterminal path.
08:9CFF   8   8   LDA #$5C
08:9D01   8   8   JMP $B930         ; Pass $5C into the shared animation continuation.
```

### 08:BE74

Load the state movement record with byte indexing and a word-sized sign operation.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02
08:BE76   8   8   STA $0000         ; Save the even state byte in scratch.
08:BE79   8   8   ASL A
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000         ; Triple the byte offset. $14 selects X=$3C, or ten records of size six.
08:BE7E   8   8   TAX
08:BE7F   8   8   REP #$20          ; Widen A only. X retains the computed byte offset.
08:BE81  16   8   LDA $AE5D,X       ; At DB=$06 the word at $AE5D+$3C is $0375, exactly 885 subpixels.
08:BE84  16   8   BIT $68           ; With M16, bit 14 of the +$68 word comes from bit 6 of +$69.
08:BE86  16   8   BVS $08:BE8C      ; Keep positive motion when facing right.
08:BE88  16   8   EOR #$FFFF        ; Complement then increment to produce $FC8B for left.
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Store signed horizontal velocity.
08:BE8E  16   8   LDA $AE5F,X
08:BE91  16   8   STA $1C           ; Store the second word, zero in this record. It also overwrites the temporary +$1D byte.
08:BE93  16   8   SEP #$20          ; Narrow A before reading byte four.
08:BE95   8   8   LDA $AE61,X
08:BE98   8   8   STA $1E           ; Store zero acceleration. Byte five of this record is not read.
08:BE9A   8   8   RTS
```

### 08:C2ED

Command-origin continuation uses the held direction, independent of the Dash button.

```asm
; Source    M   X   Instruction       Interpretation
08:C2ED   8   8   BIT $7E
08:C2EF   8   8   BVS $08:C2FC      ; Bit 6 set selects the button route instead.
08:C2F1   8   8   LDA #$01
08:C2F3   8   8   BIT $69
08:C2F5   8   8   BVS $08:C2F9      ; Keep mask $01 for right or replace it with $02 for left.
08:C2F7   8   8   LDA #$02
08:C2F9   8   8   BIT $37           ; Return Z clear when the forward bit is held.
08:C2FB   8   8   RTS
```

### 08:C2FC

Button-origin continuation vetoes the opposite direction first.

```asm
; Source    M   X   Instruction       Interpretation
08:C2FC   8   8   LDA #$02
08:C2FE   8   8   BIT $69
08:C300   8   8   BVS $08:C304      ; For right facing use opposite mask $02. For left use $01.
08:C302   8   8   LDA #$01
08:C304   8   8   BIT $37
08:C306   8   8   BNE $08:C30D      ; Any opposite input forces failure.
08:C308   8   8   LDA #$80
08:C30A   8   8   BIT $36           ; Otherwise return Z clear if held Dash is set.
08:C30C   8   8   RTS
```

### 08:C30D

Explicit button-origin failure.

```asm
; Source    M   X   Instruction       Interpretation
08:C30D   8   8   LDA #$00          ; Return zero and set Z regardless of held Dash.
08:C30F   8   8   RTS
```

### 08:C3BF

Jump and loss of support both reset the shape offset immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:C3BF   8   8   REP #$20          ; Widen only A for one word.
08:C3C1  16   8   LDA #$A153
08:C3C4  16   8   STA $20           ; Restore $A153 at +$20.
08:C3C6  16   8   SEP #$20          ; Narrow A before returning.
08:C3C8   8   8   RTS
```

### 08:D5B5

Headroom sample order and exception. The caller supplies M8 and REP selects X16 for DB-relative shape reads.

```asm
; Source    M   X   Instruction       Interpretation
08:D5B5   8   8   REP #$10
08:D5B7   8  16   LDX $20           ; Read the word-sized current shape offset.
08:D5B9   8  16   LDA $0006,X
08:D5BC   8  16   SEC
08:D5BD   8  16   SBC $0008,X
08:D5C0   8  16   SEC
08:D5C1   8  16   SBC #$02
08:D5C3   8  16   STA $2A           ; Byte arithmetic computes shape[6] minus shape[8] minus 2. DB=$06 and $B045 give $EC, or -20 pixels.
08:D5C5   8  16   LDA $0005,X
08:D5C8   8  16   STA $29           ; First X sample uses shape[5], zero for $B045.
08:D5CA   8  16   JSR $CB60         ; Read the center overhead material and mask to six bits.
08:D5CD   8  16   AND #$3F
08:D5CF   8  16   CMP #$33
08:D5D1   8  16   BCS $08:D5F9      ; The first code at least $33 goes directly to classification. Later probes are skipped.
08:D5D3   8  16   LDX $20
08:D5D5   8  16   LDA $0005,X
08:D5D8   8  16   CLC
08:D5D9   8  16   ADC $0007,X
08:D5DC   8  16   STA $29           ; Second X sample uses shape[5] plus shape[7], or +6.
08:D5DE   8  16   JSR $CB60         ; Read the positive-side material.
08:D5E1   8  16   AND #$3F
08:D5E3   8  16   CMP #$33
08:D5E5   8  16   BCS $08:D5F9      ; Stop at the first code meeting the unsigned threshold.
08:D5E7   8  16   LDX $20
08:D5E9   8  16   LDA $0005,X
08:D5EC   8  16   SEC
08:D5ED   8  16   SBC $0007,X
08:D5F0   8  16   STA $29           ; Third X sample uses shape[5] minus shape[7], or -6.
08:D5F2   8  16   JSR $CB60         ; Read and mask the negative-side material.
08:D5F5   8  16   AND #$3F
08:D5F7   8  16   CMP #$33
08:D5F9   8  16   SEP #$10          ; Narrow the indices without changing carry from CMP.
08:D5FB   8   8   BCC $08:D60B      ; Carry clear returns directly, permitting Jump.
08:D5FD   8   8   CMP #$3C
08:D5FF   8   8   BNE $08:D60A      ; Any code at or above $33 other than $3C blocks the attempt.
08:D601   8   8   LDA $1FD0
08:D604   8   8   BIT #$01
08:D606   8   8   BEQ $08:D60A      ; The special $3C exception requires bit zero of $1FD0.
08:D608   8   8   CLC               ; Clear carry for that exception, without resuming the remaining probes.
08:D609   8   8   RTL
```

### 08:D60A

Common headroom result.

```asm
; Source    M   X   Instruction       Interpretation
08:D60A   8   8   SEC               ; Set carry for rejection. A successful low-code test jumps straight to RTL.
08:D60B   8   8   RTL
```

### 08:C1D0

Primary auxiliary gate, called before action testing. Unsuccessful early branches skip all slot writes.

```asm
; Source    M   X   Instruction       Interpretation
08:C1D0   8   8   LDA $70
08:C1D2   8   8   BIT #$01
08:C1D4   8   8   BNE $08:C216      ; Local flag bit zero inhibits the request.
08:C1D6   8   8   LDA $75
08:C1D8   8   8   CMP #$06
08:C1DA   8   8   BCS $08:C216      ; Do not allocate when the successful request count has reached six.
08:C1DC   8   8   LDA $09CC
08:C1DF   8   8   BIT #$03
08:C1E1   8   8   BNE $08:C216      ; Use the low two bits of absolute $09CC, independent of the local dash countdown.
08:C1E3   8   8   JSR $C01D         ; Compare the stored height word against player integer Y.
08:C1E6   8   8   BEQ $08:C1EA      ; A zero reference or exact equality both pass.
08:C1E8   8   8   BCC $08:C216      ; Reject when a nonzero reference is strictly below Y numerically.
08:C1EA   8   8   JSR $C219         ; Check material at two downward offsets before allocating.
08:C1ED   8   8   BEQ $08:C216      ; Code $11 at either sample suppresses the request.
08:C1EF   8   8   JSL $00DA97       ; The allocator returns M8/X16 on success and failure.
```

### 08:C1F3

Continue in M8/X16 after allocation. The slot index is a low WRAM address.

```asm
; Source    M   X   Instruction       Interpretation
08:C1F3   8  16   BNE $08:C216      ; Z clear means no slot, branch to the width-restoring epilogue.
08:C1F5   8  16   INC $75           ; Only successful allocations count toward the cap.
08:C1F7   8  16   INC $0000,X       ; Increment the low byte of the free slot word.
08:C1FA   8  16   LDA #$31
08:C1FC   8  16   STA $000A,X       ; Assign type $31.
08:C1FF   8  16   STZ $000B,X       ; Clear the subtype.
08:C202   8  16   LDA $11
08:C204   8  16   STA $0011,X       ; Copy committed flags from +$11.
08:C207   8  16   REP #$21          ; Widen A and clear carry before the coordinate sum.
08:C209  16  16   LDA $08
08:C20B  16  16   ADC #$000F
08:C20E  16  16   STA $0008,X       ; Write the integer player Y plus 15 pixels.
08:C211  16  16   LDA $05
08:C213  16  16   STA $0005,X       ; Write integer player X without copying the fractional bytes.
```

### 08:C216

The shown successful path arrives M16/X16. Earlier skips can arrive M8/X8 or M8/X16. SEP normalizes every path.

```asm
; Source    M   X   Instruction       Interpretation
08:C216  16  16   SEP #$30          ; Restore both byte widths before resuming dash control.
08:C218   8   8   RTS
```

### 08:C01D

Return comparison flags for the height gate with M8 restored.

```asm
; Source    M   X   Instruction       Interpretation
08:C01D   8   8   REP #$20
08:C01F  16   8   LDA $1F40         ; Read an unsigned 16-bit reference.
08:C022  16   8   BEQ $08:C026      ; Zero bypasses the comparison and returns Z set.
08:C024  16   8   CMP $08           ; Compare reference minus integer player Y.
08:C026  16   8   SEP #$20          ; Narrow A without changing the Z or C result.
08:C028   8   8   RTS
```

### 08:C219

Test the exact material value with byte A and X on this route.

```asm
; Source    M   X   Instruction       Interpretation
08:C219   8   8   STZ $29           ; Both samples use horizontal offset zero.
08:C21B   8   8   LDA #$22
08:C21D   8   8   STA $2A           ; First Y offset is +34 pixels.
08:C21F   8   8   JSL $08CB5C       ; Look up the material through the long-call wrapper.
08:C223   8   8   CMP #$11
08:C225   8   8   BEQ $08:C231      ; Code $11 returns Z set immediately, without a six-bit mask here.
08:C227   8   8   LDA #$10
08:C229   8   8   STA $2A           ; Second Y offset is +16 pixels.
08:C22B   8   8   JSL $08CB5C       ; Repeat through the same wrapper.
08:C22F   8   8   CMP #$11          ; Return the comparison result directly.
08:C231   8   8   RTS
```

### 08:C232

Secondary request invoked with subtype one after a nonterminal movement step.

```asm
; Source    M   X   Instruction       Interpretation
08:C232   8   8   STA $0000         ; Save subtype in low WRAM scratch.
08:C235   8   8   JSL $00DA97       ; Use the same allocator. This path does not test +$75.
```

### 08:C239

The second allocator call also returns byte A and 16-bit X.

```asm
; Source    M   X   Instruction       Interpretation
08:C239   8  16   BNE $08:C250      ; No slot skips all writes.
08:C23B   8  16   INC $0000,X       ; Activate the returned slot.
08:C23E   8  16   LDA #$0B
08:C240   8  16   STA $000A,X       ; Assign type $0B.
08:C243   8  16   LDA $A2
08:C245   8  16   ORA $69
08:C247   8  16   STA $0011,X       ; Use the bitwise union of +$A2 and +$69 for the slot flags.
08:C24A   8  16   LDA $0000
08:C24D   8  16   STA $000B,X       ; Write the saved subtype.
08:C250   8  16   SEP #$10          ; Narrow X before returning to the dash code.
08:C252   8   8   RTS
```

### 00:DA97

Both auxiliary calls use this low-WRAM pool scan. The first zero word wins.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Select M16/X16 before the first indexed word test.
00:DA99  16  16   LDX #$1818        ; Start at the first slot, $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Zero returns the current slot offset.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; The exclusive end is $1D18. There are 40 candidate slots, last at $1CF8.
00:DAAA  16  16   BCC $00:DA9C      ; Continue while X is below the unsigned end.
00:DAAC  16  16   SEP #$20          ; Narrow only the accumulator.
00:DAAE   8  16   LDA #$01          ; Return one with Z clear when the pool is full.
00:DAB0   8  16   RTL
```

### 00:DAFF

Success branch with a 16-bit X index.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets both M and Z. A is byte-sized, X remains the 16-bit slot address.
00:DB01   8  16   RTL
```

## Sources

- `docs/parity/command-dash/README.md`
- `docs/parity/command-dash/x2-command-dash.csv`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/CommandDashTests.cs`

## Open questions

- Player.cs around lines 2722-2730 calls StartDashSmokeEffect every fourth local dash count outside water on the non-X1 path. The native $C1D0 request instead tests $09CC modulo four before support and release checks, with a six-success cap and additional material, height and slot gates. This is a call-site difference. It does not identify the rendered content of native type $31 or establish a visible mismatch. Compare the spawned slots and rendered results separately.
- In Gator Capsule the outgoing walk loses floor contact at 1984. The fresh dash selects $14 before the jump check at $9CBD and bit test at $9CBF. Visit 1985 ends in $06/00 with image $36 and a remaining count of two. The first displacement at 1986 is 885 subpixels right and 1299 upward. X2PlatformEdgeJumpTests and X2FreshDashJumpPresentationTests cover the request and the first moving update. The managed BlockedUp predicate has not been verified against the three probes and first-hit $3C exception here.
- The DB=$06 assumption follows the boot setup and matching retained velocities. The $08 code addresses are the ROM CPU path, with no $7E relocation observed on these calls. The meaning of +$31, all writers of +$70 and +$75 outside this path, and the on-screen role of each auxiliary slot remain unverified. Other controllers can supersede the dash request before dispatch.
