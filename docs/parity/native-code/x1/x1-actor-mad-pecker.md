# X1 — Mad Pecker population scan, attack and retained child

Static X1 USA 1.0 analysis of enemy $1E, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The directory reaches $82:A7D4, before the older controller span. The parent runs its selected mode before checking weapon results and scheduling mode 8. Eligibility temporarily replaces its own ID with $1F, yet the shared scanner excludes the current direct page from the counted list. The limit is six other matching slots across the entire enemy pool. The separate allocation search runs after 18 attack updates and can fail even when the population test passed. Normal release rewrites only integer child X and clears the retained link. Destruction releases in place. The shared choice table gives five accepting retry indices and eleven rejecting ones. Rejection reloads and decrements in the same update, as in the corrected C# review.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mad Pecker direct page | +$00 | 1 | Activation byte. A zero after returning from a state prevents the common weapon and contact passes. | `82:A7DD`, `82:839A` |
| Mad Pecker direct page | +$01 | 1 | Mode byte, also the even byte offset into a five-word call table. Values 0, 2, 4, 6 and 8 select initialization, idle, attack, cooldown and destruction. | `82:A7D8`, `82:827F`, `82:A860`, `82:A88B`, `82:A8FA`, `82:A920`, `82:A7F4` |
| Mad Pecker direct page | +$02 | 1 | Attack substate. Zero waits for allocation, 1 waits for the release flag. Success and failure leave different substate bytes during cooldown. | `82:A862`, `82:A877`, `82:A87F`, `82:A88D`, `82:A922` |
| Mad Pecker direct page | +$05 | 2 | Integer X in pixels, following fraction +$04. Used for the initial offset, range tests, child positioning and camera comparison. | `82:A82F`, `82:A84A`, `82:A8AF`, `82:A8D6`, `82:A8DE`, `82:A957`, `82:A969`, `82:8071` |
| Mad Pecker direct page | +$08 | 2 | Integer Y in pixels, preceding the child and camera offsets. It does not participate in attack eligibility. | `82:A8B4`, `82:8080` |
| Mad Pecker direct page | +$0A | 1 | Normally enemy ID $1E. Becomes $1F during the population call so that the shared query can search for Creepers. | `80:D556`, `82:A97A`, `84:A1E2`, `82:A982` |
| Mad Pecker direct page | +$0C | 2 | Optional address of a WRAM bank $7E byte cleared on retirement. Its wider lifecycle is outside the analysis. | `82:838B`, `82:8394` |
| Mad Pecker direct page | +$0F | 1 | Animation flag byte. Any nonzero value after successful allocation triggers the normal release path. | `82:A8CA`, `82:839E` |
| Mad Pecker direct page | +$11 | 1 | Bit 6 supplies facing. Mask $0E is saved after common setup, restored before each state and cleared on a nonzero weapon result. | `82:829D`, `82:A80C`, `82:A839`, `82:A7D6`, `82:A7EA`, `82:A8BF`, `82:A8CE`, `82:A95D` |
| Mad Pecker direct page | +$20 | 2 | Slot reference initialized to $CB46. Its consumer is outside the reviewed parent instructions. | `82:A829` |
| Mad Pecker direct page | +$26 | 1 | Contact damage initialized to 2. | `82:A818` |
| Mad Pecker direct page | +$27 | 1 | Health initialized to 6. Only the low seven bits are used to schedule destruction after a hit. | `82:A814`, `82:A7EC`, `82:A7EE` |
| Mad Pecker direct page | +$31 | 2 | Retained low-WRAM child base. Initially zero, written on a successful search and cleared by normal release. Destruction checks zero and uses the address without a second ID comparison. | `82:A831`, `82:A8C6`, `82:A8E4`, `82:A8E9`, `82:A941` |
| Mad Pecker direct page | +$33 | 1 | Timer in actor updates. The attack starts at 18. A fresh cooldown starts at 60 and a rejected draw ends at 59. | `82:A866`, `82:A87B`, `82:A891`, `82:A8F6`, `82:A908`, `82:A90A`, `82:A91C` |
| Mad Pecker direct page | +$35 | 1 | Saved mask of setup flag bits 1 through 3. | `82:A810`, `82:A7D4` |
| Candidate enemy slot at X | +$00 | 2 | Activation and mode pair. The pool tests both bytes together, then the parent increments only the first byte on success. | `84:A1D8`, `82:8326`, `82:A894` |
| Retained child slot at X | +$01 | 1 | The parent writes 4 on release, with or without the normal horizontal reposition. | `82:A8EF`, `82:A947` |
| Retained child slot at X | +$05 | 2 | Child integer X initialized from parent X and changed to parent X plus or minus 18 on normal release only. | `82:A8B1`, `82:A8E6` |
| Retained child slot at X | +$08 | 2 | Child integer Y initialized to parent Y minus 9 and left untouched by both release branches. | `82:A8BA` |
| Enemy slot at X | +$0A | 1 | Child ID $1F for the new slot and for all peer matches counted by the global query. | `82:A899`, `84:A1DF` |
| Retained child slot at X | +$0B | 1 | Launch subtype 0, 1 or 2 from the low-nibble table, corresponding to the managed Fast, Medium or Slow cases. | `82:A8A7`, `82:A8AA` |
| Retained child slot at X | +$11 | 1 | Child receives the parent facing mask $40 only. The parent does not copy its other flags. | `82:A8C1`, `82:A8C3` |
| Low WRAM | $0BAD | 2 | Integer player X compared as an unsigned word. | `82:A82B`, `82:A953`, `82:A965` |
| Low WRAM | $0000 + Y | 2 | Slot-address list with two bytes per counted match. The temporary self entry can be overwritten. Only the prefix of length Y at return is valid. | `84:A1E9`, `84:A1F3`, `84:A1F5` |
| Low WRAM | $002C | 2 | Temporary current direct page address used to exclude the querying actor from the list length. | `84:A1ED`, `84:A1F0` |
| Data bank $86 | $CB4A | 16 | Sixteen one-byte choices indexed by the low four bits of an RNG result. The same table supplies child subtypes and the zero versus nonzero retry decision. | `82:A8A4`, `82:A8A7`, `82:A912`, `82:A915` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92F` | `5D FA` | `80` | `80:FA5D` | `80:D55A` | Object $1E directory word at $80:F8F3 plus $3C. The jump uses program bank $80. |
| `82:A7FE` | `08 A8` | `82` | `82:A808` | `82:A7DA` | Initialize at byte offset 0 in the five-word table in program bank $82. |
| `82:A800` | `4F A8` | `82` | `82:A84F` | `82:A7DA` | Idle at byte offset 2 in the five-word table in program bank $82. |
| `82:A802` | `73 A8` | `82` | `82:A873` | `82:A7DA` | Attack at byte offset 4 in the five-word table in program bank $82. |
| `82:A804` | `FD A8` | `82` | `82:A8FD` | `82:A7DA` | Cooldown at byte offset 6 in the five-word table in program bank $82. |
| `82:A806` | `35 A9` | `82` | `82:A935` | `82:A7DA` | Destruction at byte offset 8 in the five-word table in program bank $82. |
| `80:FA5E` | `D4 A7 82` | encoded | `82:A7D4` | `80:FA5D` | Long-call the controller with D on the current enemy. |
| `82:A7E3` | `43 9B 84` | encoded | `84:9B43` | `82:A7E2` | Invoke the shared weapon pass after the state, including after a possible normal release. |
| `82:A7F7` | `03 9B 84` | encoded | `84:9B03` | `82:A7F6` | Invoke the shared player contact check. |
| `82:A7FB` | `B4 80 82` | encoded | `82:80B4` | `82:A7FA` | Tail-call the common presentation and visibility service. |
| `82:A809` | `7D 82 82` | encoded | `82:827D` | `82:A808` | The common initializer sets mode 2, loads slot flags and clears both velocities. |
| `82:A821` | `07 8F 84` | encoded | `84:8F07` | `82:A820` | Initialize selector 0. |
| `82:A850` | `EA 8E 84` | encoded | `84:8EEA` | `82:A84F` | Advance animation once. |
| `82:A854` | `51 A9` | `82` | `82:A951` | `82:A853` | Check facing, distance and population. |
| `82:A85B` | `07 8F 84` | encoded | `84:8F07` | `82:A85A` | Start selector 1 before storing mode 4. |
| `82:A869` | `6E 80 82` | encoded | `82:806E` | `82:A868` | Check the camera even if an attack was just armed. |
| `82:A86F` | `87 83 82` | encoded | `82:8387` | `82:A86E` | Retire outside the camera window. The service can leave X wide. |
| `82:A874` | `EA 8E 84` | encoded | `84:8EEA` | `82:A873` | Advance animation before checking the substate. |
| `82:A882` | `21 83 82` | encoded | `82:8321` | `82:A881` | Find a slot with a zero initial word. Both exits return M8/X16, with success indicated by Z. |
| `82:A89D` | `86 90 84` | encoded | `84:9086` | `82:A89C` | Only a successful allocation consumes the subtype draw. |
| `82:A8FE` | `EA 8E 84` | encoded | `84:8EEA` | `82:A8FD` | Advance animation once for this update. |
| `82:A902` | `51 A9` | `82` | `82:A951` | `82:A901` | Reuse the same eligibility helper as idle. |
| `82:A90F` | `86 90 84` | encoded | `84:9086` | `82:A90E` | Only expiry consumes a retry draw. |
| `82:A927` | `07 8F 84` | encoded | `84:8F07` | `82:A926` | Start selector 1. |
| `82:A92B` | `6E 80 82` | encoded | `82:806E` | `82:A92A` | Check the camera on either retry result. |
| `82:A931` | `87 83 82` | encoded | `82:8387` | `82:A930` | Out of range, call the slot cleanup service. |
| `82:A938` | `7F A3 84` | encoded | `84:A37F` | `82:A937` | Call the first shared destruction service with argument 1. |
| `82:A93C` | `AB A4 84` | encoded | `84:A4AB` | `82:A93B` | Run the second shared destruction service before testing the retained address. |
| `82:A94B` | `87 83 82` | encoded | `82:8387` | `82:A94A` | Retire the parent slot. |
| `82:A97D` | `D0 A1 84` | encoded | `84:A1D0` | `82:A97C` | Collect matching slot addresses, excluding the current D from the returned length. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D550

Index the enemy directory from an active slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Narrow A. The caller at $80:D52B reaches here after SEP #$30 at $80:D523, so X is also narrow on that route.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the transient slot byte before dispatch.
80:D556   8   8   LDA $0A           ; Read the enemy ID, $1E for this actor.
80:D558   8   8   ASL A             ; Double to byte offset $3C into the directory of words.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Resolve in program bank $80. The entry at $80:F92F selects the Mad Pecker veneer.
```

### 80:FA5D

Call the parent controller in bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:FA5D   8   8   JSL $82A7D4       ; Long-call the controller with D on the current enemy.
80:FA61   8   8   RTS               ; Return to the enemy caller. RTS does not depend on the widths returned by the selected path.
```

### 82:A7D4

Restore saved flags, run one state and check retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:A7D4   8   8   LDA $35           ; Load saved bits 1 through 3.
82:A7D6   8   8   TSB $11           ; Merge these bits with the current flags before the state call.
82:A7D8   8   8   LDX $01           ; Read the already-scaled byte offset.
82:A7DA   8   8   JSR ($A7FE,X)     ; Call one of five program-bank words beginning at $82:A7FE.
82:A7DD   8   8   LDA $00           ; Test the active byte after the selected state returns. A camera removal can leave X wide, which does not affect this direct load.
82:A7DF   8   8   BNE $82:A7E2      ; Continue to the common collision path only if still active.
82:A7E1   8   8   RTL               ; Return immediately following retirement.
```

### 82:A7E2

Process weapon and contact checks after state work.

```asm
; Source    M   X   Instruction       Interpretation
82:A7E2   8   8   JSL $849B43       ; Invoke the shared weapon pass after the state, including after a possible normal release.
82:A7E6   8   8   BEQ $82:A7F6      ; Skip the hit response on a zero result.
82:A7E8   8   8   LDA #$0E
82:A7EA   8   8   TRB $11           ; Clear flag bits 1 through 3 for this hit. The saved mask is merged at the next dispatch.
82:A7EC   8   8   LDA $27
82:A7EE   8   8   AND #$7F          ; Test only the low seven HP bits.
82:A7F0   8   8   BNE $82:A7F6      ; A surviving actor keeps its selected mode.
82:A7F2   8   8   LDA #$08
82:A7F4   8   8   STA $01           ; Schedule mode 8 for a later state dispatch. Destruction is not called inline here.
82:A7F6   8   8   JSL $849B03       ; Invoke the shared player contact check.
82:A7FA   8   8   JML $8280B4       ; Tail-call the common presentation and visibility service.
```

### 82:A808

Initialize the parent, clear its link and offset its integer origin.

```asm
; Source    M   X   Instruction       Interpretation
82:A808   8   8   JSL $82827D       ; The common initializer sets mode 2, loads slot flags and clears both velocities.
82:A80C   8   8   LDA $11
82:A80E   8   8   AND #$0E
82:A810   8   8   STA $35           ; Remember bits $0E for the next common update.
82:A812   8   8   LDA #$06
82:A814   8   8   STA $27           ; Set 6 HP.
82:A816   8   8   LDA #$02
82:A818   8   8   STA $26           ; Set contact damage 2.
82:A81A   8   8   LDA #$04
82:A81C   8   8   STA $12           ; Set auxiliary byte +$12 to 4.
82:A81E   8   8   LDA #$00
82:A820   8   8   JSL $848F07       ; Initialize selector 0.
82:A824   8   8   REP #$20
82:A826  16   8   LDA #$CB46
82:A829  16   8   STA $20           ; Store $CB46 in the two-byte slot reference at +$20.
82:A82B  16   8   LDA $0BAD
82:A82E  16   8   SEC
82:A82F  16   8   SBC $05           ; Unsigned player X minus original parent X sets carry at equality or to the right.
82:A831  16   8   STZ $31           ; Clear the complete child slot address. STZ and SEP do not disturb the comparison carry.
82:A833  16   8   SEP #$20
82:A835   8   8   LDA #$00
82:A837   8   8   ROR A
82:A838   8   8   ROR A             ; After two rotations the comparison carry is in bit 6 of the byte.
82:A839   8   8   TSB $11           ; OR this bit into the existing flags. A left-side comparison does not by itself clear a previously set bit.
82:A83B   8   8   ASL A
82:A83C   8   8   ASL A             ; After two shifts the original comparison bit has returned to carry.
82:A83D   8   8   REP #$20
82:A83F  16   8   LDA #$000E
82:A842  16   8   BCC $82:A847      ; A player left of the original origin keeps the +14 offset.
82:A844  16   8   LDA #$FFF2        ; Equality or right of the origin selects -14.
82:A847  16   8   CLC
82:A848  16   8   ADC $05
82:A84A  16   8   STA $05           ; Write only the parent integer X, leaving the fraction at +$04 intact.
82:A84C  16   8   SEP #$20
82:A84E   8   8   RTS
```

### 82:827D

Resolve initial flags and mode using the common enemy setup.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Install mode 2.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Initialize +$28 to 3.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Compute twice (ID minus one) as the byte offset of a two-byte entry.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; For ID $1E and DBR $86, read $2C from $86:A61E.
82:828D   8   8   STA $16           ; Store that first entry byte at +$16.
82:828F   8   8   LDA $A5E5,X       ; The second byte at $86:A61F is $2A and becomes the WRAM index.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Store the first WRAM lookup at +$18.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Initialize flags using the byte at $7F:832A for this ID.
82:829F   8   8   STZ $30           ; Reset the auxiliary counter.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both bytes of X velocity.
82:82A5  16   8   STZ $1C           ; Clear both bytes of Y velocity.
82:82A7  16   8   STZ $1E           ; Clear the next two-byte motion field.
82:82A9  16   8   SEP #$20          ; Return in byte accumulator mode.
82:82AB   8   8   RTL
```

### 82:A84F

Mode 2 checks eligibility and begins the first windup without a draw.

```asm
; Source    M   X   Instruction       Interpretation
82:A84F   8   8   JSL $848EEA       ; Advance animation once.
82:A853   8   8   JSR $A951         ; Check facing, distance and population.
82:A856   8   8   BCS $82:A868      ; Carry set skips attack setup but still checks the camera.
82:A858   8   8   LDA #$01
82:A85A   8   8   JSL $848F07       ; Start selector 1 before storing mode 4.
82:A85E   8   8   LDA #$04
82:A860   8   8   STA $01           ; Enter the attack.
82:A862   8   8   STZ $02           ; Clear its child-attempt substate.
82:A864   8   8   LDA #$12
82:A866   8   8   STA $33           ; Load 18 attack updates. No decrement occurs here.
82:A868   8   8   JSL $82806E       ; Check the camera even if an attack was just armed.
82:A86C   8   8   BCC $82:A872      ; Carry clear keeps the actor.
82:A86E   8   8   JSL $828387       ; Retire outside the camera window. The service can leave X wide.
82:A872   8   8   RTS
```

### 82:A873

Mode 4 waits for a single allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
82:A873   8   8   JSL $848EEA       ; Advance animation before checking the substate.
82:A877   8   8   LDA $02
82:A879   8   8   BNE $82:A8CA      ; Once the attempt succeeded, skip the timer and go straight to the release test.
82:A87B   8   8   DEC $33           ; Decrement the attack timer only before allocation.
82:A87D   8   8   BNE $82:A8FC      ; Return while it remains nonzero. There is no local camera check in this mode.
82:A87F   8   8   INC $02           ; Advance the substate to 1 before trying the pool.
82:A881   8   8   JSL $828321       ; Find a slot with a zero initial word. Both exits return M8/X16, with success indicated by Z.
```

### 82:A885

On exhaustion enter cooldown without a draw or release test.

```asm
; Source    M   X   Instruction       Interpretation
82:A885   8  16   BEQ $82:A894      ; A set zero flag takes the successful allocation path with X still wide.
82:A887   8  16   SEP #$10          ; Restore byte indices on failure.
82:A889   8   8   LDA #$06
82:A88B   8   8   STA $01           ; Set mode 6.
82:A88D   8   8   STZ $02           ; Reset the attack substate to zero on failure.
82:A88F   8   8   LDA #$3C
82:A891   8   8   STA $33           ; Store 60 without the immediate retry decrement.
82:A893   8   8   RTS               ; Exit before the animation flag test and the choice-table draw.
```

### 82:A894

Initialize one child slot and retain its address.

```asm
; Source    M   X   Instruction       Interpretation
82:A894   8  16   INC $0000,X       ; Activate the free slot by incrementing its low byte. Mode is still zero pending child initialization.
82:A897   8  16   LDA #$1F
82:A899   8  16   STA $000A,X       ; Assign child ID $1F.
82:A89C   8  16   JSL $849086       ; Only a successful allocation consumes the subtype draw.
82:A8A0   8  16   XBA
82:A8A1   8  16   LDA #$00
82:A8A3   8  16   XBA               ; The XBA, zero load and XBA sequence clears the hidden high accumulator byte for a wide TAY.
82:A8A4   8  16   AND #$0F          ; Mask the random byte to an index from 0 through 15.
82:A8A6   8  16   TAY
82:A8A7   8  16   LDA $CB4A,Y       ; Read a byte at $86:CB4A plus Y under the X1 data-bank convention. Indices 0..4 return 0, 5..9 return 1 and 10..15 return 2.
82:A8AA   8  16   STA $000B,X       ; Store the subtype, retaining the wide child base in X.
82:A8AD   8  16   REP #$20
82:A8AF  16  16   LDA $05
82:A8B1  16  16   STA $0005,X       ; Copy the parent integer X only. The destination fraction remains untouched.
82:A8B4  16  16   LDA $08
82:A8B6  16  16   SEC
82:A8B7  16  16   SBC #$0009
82:A8BA  16  16   STA $0008,X       ; Write parent integer Y minus 9 without copying the Y fraction.
82:A8BD  16  16   SEP #$20
82:A8BF   8  16   LDA $11
82:A8C1   8  16   AND #$40
82:A8C3   8  16   STA $0011,X       ; Write only the parent facing bit into the new slot flags.
82:A8C6   8  16   STX $31           ; Keep the entire child slot address in parent +$31..+$32.
82:A8C8   8  16   SEP #$10          ; Narrow both indices before testing the animation flag on this same update.
```

### 82:A8CA

Hold the child until any nonzero animation flag.

```asm
; Source    M   X   Instruction       Interpretation
82:A8CA   8   8   LDA $0F           ; Test the entire flag byte, not a timer or a single mask.
82:A8CC   8   8   BEQ $82:A8FC      ; A zero flag leaves the retained link in place.
82:A8CE   8   8   LDA $11
82:A8D0   8   8   AND #$40          ; Isolate the facing bit.
82:A8D2   8   8   REP #$30
82:A8D4  16  16   BEQ $82:A8DE      ; The preceding REP preserves zero. Branch for left-facing.
82:A8D6  16  16   LDA $05
82:A8D8  16  16   CLC
82:A8D9  16  16   ADC #$0012        ; Right-facing uses parent integer X plus 18.
82:A8DC  16  16   BRA $82:A8E4      ; Join the normal release with A and X wide.
```

### 82:A8DE

Compute left-facing release position.

```asm
; Source    M   X   Instruction       Interpretation
82:A8DE  16  16   LDA $05           ; Read the current parent integer X.
82:A8E0  16  16   SEC
82:A8E1  16  16   SBC #$0012        ; Subtract 18 in word arithmetic.
```

### 82:A8E4

Release once and begin the full cooldown.

```asm
; Source    M   X   Instruction       Interpretation
82:A8E4  16  16   LDX $31           ; Recover the child slot address. Normal release assumes the retained link is valid.
82:A8E6  16  16   STA $0005,X       ; Replace child integer X only. Child Y and both fraction bytes are untouched.
82:A8E9  16  16   STZ $31           ; Clear the two-byte parent link before changing the child mode.
82:A8EB  16  16   SEP #$20
82:A8ED   8  16   LDA #$04
82:A8EF   8  16   STA $0001,X       ; Write mode 4 to the child through the saved wide X register.
82:A8F2   8  16   SEP #$10          ; Return to narrow indices.
82:A8F4   8   8   LDA #$3C
82:A8F6   8   8   STA $33           ; Load 60 updates. The successful path leaves the attack substate at 1.
82:A8F8   8   8   LDA #$06
82:A8FA   8   8   STA $01           ; Set parent mode 6. The cooldown starts decrementing on the next dispatch.
82:A8FC   8   8   RTS               ; Also serves as the early return before the timer expires or while the release flag is zero.
```

### 82:A8FD

Mode 6 reloads, decrements and conditionally retries.

```asm
; Source    M   X   Instruction       Interpretation
82:A8FD   8   8   JSL $848EEA       ; Advance animation once for this update.
82:A901   8   8   JSR $A951         ; Reuse the same eligibility helper as idle.
82:A904   8   8   BCC $82:A90A      ; An eligible parent skips the reload and decrements the existing count.
82:A906   8   8   LDA #$3C
82:A908   8   8   STA $33           ; Both ineligibility and a rejected random choice reload 60 here.
82:A90A   8   8   DEC $33           ; Immediately decrement a reload to 59.
82:A90C   8   8   BNE $82:A92A      ; A nonzero result goes straight to the camera check.
82:A90E   8   8   JSL $849086       ; Only expiry consumes a retry draw.
82:A912   8   8   AND #$0F          ; Use its low nibble.
82:A914   8   8   TAX
82:A915   8   8   LDA $CB4A,X       ; Read the same 16-byte table used for child subtype. Five indices accept another attack.
82:A918   8   8   BNE $82:A906      ; Both nonzero outputs loop back to the reload, after the animation and eligibility calls. There is no second draw on this update.
82:A91A   8   8   LDA #$12
82:A91C   8   8   STA $33           ; Set a new 18-update attack timer.
82:A91E   8   8   LDA #$04
82:A920   8   8   STA $01           ; Set mode 4.
82:A922   8   8   STZ $02           ; Clear the attack substate for a fresh allocation.
82:A924   8   8   LDA #$01
82:A926   8   8   JSL $848F07       ; Start selector 1.
82:A92A   8   8   JSL $82806E       ; Check the camera on either retry result.
82:A92E   8   8   BCC $82:A934      ; In range, return without clearing the slot.
82:A930   8   8   JSL $828387       ; Out of range, call the slot cleanup service.
82:A934   8   8   RTS
```

### 82:A935

Mode 8 releases a retained child without the normal reposition.

```asm
; Source    M   X   Instruction       Interpretation
82:A935   8   8   LDA #$01
82:A937   8   8   JSL $84A37F       ; Call the first shared destruction service with argument 1.
82:A93B   8   8   JSL $84A4AB       ; Run the second shared destruction service before testing the retained address.
82:A93F   8   8   REP #$10
82:A941   8  16   LDX $31           ; Load the complete child address with wide indices.
82:A943   8  16   BEQ $82:A94A      ; If the link is zero, skip the child write.
82:A945   8  16   LDA #$04
82:A947   8  16   STA $0001,X       ; Release into child mode 4 without changing its X or Y. The parent link itself is not explicitly zeroed on this path.
82:A94A   8  16   JSL $828387       ; Retire the parent slot.
82:A94E   8  16   SEP #$10          ; Restore byte indices before returning.
82:A950   8   8   RTS
```

### 82:A951

Check unsigned side, distance and the global number of other Creepers.

```asm
; Source    M   X   Instruction       Interpretation
82:A951   8   8   REP #$20
82:A953  16   8   LDA $0BAD
82:A956  16   8   SEC
82:A957  16   8   SBC $05           ; Subtract the parent integer X from the current player X.
82:A959  16   8   SEP #$20
82:A95B   8   8   ROR A
82:A95C   8   8   ROR A             ; Two byte rotations place the word comparison carry into bit 6. Equal X counts as the right side.
82:A95D   8   8   EOR $11           ; XOR with the facing flags.
82:A95F   8   8   AND #$40
82:A961   8   8   BNE $82:A987      ; A mismatch rejects without running the population scan.
82:A963   8   8   REP #$20
82:A965  16   8   LDA $0BAD
82:A968  16   8   SEC
82:A969  16   8   SBC $05           ; Recompute the word displacement after the byte test.
82:A96B  16   8   BCS $82:A971      ; Player X at or above parent X already yields the absolute unsigned distance.
82:A96D  16   8   EOR #$FFFF
82:A970  16   8   INC A             ; After complementing the negative difference, increment for its two-complement magnitude.
82:A971  16   8   CMP #$0040
82:A974  16   8   SEP #$20
82:A976   8   8   BCS $82:A987      ; Reject 64 pixels and above. No Y comparison occurs.
82:A978   8   8   LDA #$1F
82:A97A   8   8   STA $0A           ; Temporarily change this parent ID to $1F as the scan key.
82:A97C   8   8   JSL $84A1D0       ; Collect matching slot addresses, excluding the current D from the returned length.
82:A980   8   8   LDA #$1E
82:A982   8   8   STA $0A           ; Restore parent ID $1E before returning the comparison.
82:A984   8   8   CPY #$0C          ; Y is a byte length. Six other matches produce $0C and set carry, while five produce $0A and clear it.
82:A986   8   8   RTS
```

### 82:A987

Return ineligible on facing or distance failure.

```asm
; Source    M   X   Instruction       Interpretation
82:A987   8   8   SEC               ; Force carry set independently of the previous comparison.
82:A988   8   8   RTS
```

### 84:A1D0

Count matching occupied slots while excluding the querying parent.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y starts as zero bytes of valid output.
84:A1D5  16  16   LDX #$0E68        ; Scan from the first enemy slot.
84:A1D8  16  16   LDA $0000,X       ; Read a full word, covering activation and mode.
84:A1DB  16  16   BEQ $84:A1F7      ; A zero initial word skips the candidate.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Compare a single candidate ID byte with the current direct-page search key.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Skip a different ID. REP has preserved the byte comparison flags.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Store the candidate base as a two-byte list entry before the self check.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Store D as a word at absolute scratch $002C.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; The parent now matches its temporary ID too. On matching D, skip both increments so this speculative list entry is outside the counted prefix.
84:A1F5  16  16   INY               ; Increment Y twice for each other match, irrespective of which parent created it.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance by 64 bytes.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228        ; The exclusive end $1228 gives fifteen candidate slots, ending at $11E8.
84:A200  16  16   BCC $84:A1D8      ; Repeat below the end.
84:A202  16  16   SEP #$30          ; Narrow both indices. For a parent in this pool, at most fourteen other matches yield 28 valid bytes.
84:A204   8   8   RTL
```

### 82:8321

Use the same pool layout for the actual allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Widen A and both indices.
82:8323  16  16   LDX #$0E68        ; Restart at the first enemy slot, independent of the earlier population check.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; Only a completely zero activation and mode word is free.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Move to the next 64-byte candidate.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Compare with the exclusive pool end.
82:8334  16  16   BCC $82:8326      ; Search ascending slot addresses through $11E8.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return byte value 1 and Z clear on exhaustion, with X still wide.
82:833A   8  16   RTL
```

### 82:833B

Report a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. The caller reserves the slot itself.
82:833D   8  16   RTL
```

### 82:806E

Compute the idle and cooldown camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the camera left from integer X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Compare the word result after adding 64 with 384.
82:807D  16   8   BCS $82:808C      ; Carry set rejects the horizontal position without checking Y.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract the camera top from integer Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; After adding 64, reject a word result of 352 or greater. For nearby coordinates the accepted relative rectangle is X -64 through 319 and Y -64 through 287.
82:808C  16   8   SEP #$20          ; Restore byte A without changing comparison carry.
82:808E   8   8   RTL
```

### 82:8387

Clear the optional WRAM marker and retire the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the separate word at +$0C with wide X. It is not the retained child address.
82:838D   8  16   BEQ $82:8398      ; Zero skips the external clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Use bank $7E while clearing the associated byte.
82:8394   8  16   STZ $0000,X       ; Clear the pointed-to byte.
82:8397   8  16   PLB               ; Restore the incoming data bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear active and mode bytes together.
82:839C  16  16   STZ $02           ; Clear offsets 2 and 3.
82:839E  16  16   STZ $0E           ; Clear offsets $0E and $0F. The retained address at +$31 is outside these three clears.
82:83A0  16  16   SEP #$20          ; Restore byte A. Index registers remain wide.
82:83A2   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X1-MadPecker.md`
- `docs/enemies/native/x1-direct-ai-source.json`
- `docs/enemies/native/x1-direct-ai-ports.md`
- `XSharp.Enemies.X1/Enemies/Functional/MadPecker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MadPeckerControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/MadPeckerData.cs`
- `XSharp.Enemies.X1/Enemies/Functional/Creeper.cs`
- `XSharp.Tests/X1MadPeckerReviewTests.cs`

## Open questions

- MadPecker.UpdateController uses the global entity count below MAX_ENTITIES minus 8 as its allocation input and counts alive or spawning Creepers that are not marked for removal. The ROM inspects activation and mode words in fifteen fixed slots. Equal behavior under competing allocations or pending destruction is not established.
- The managed parent assigns a full vector on spawn and normal release. The ROM writes integer positions only on spawn and only integer X on normal release. Actual fractional differences depend on initial slot contents. OnBroke and OnDeath release through engine callbacks, while the native weapon path schedules mode 8 after state processing. Exact frame order remains untested.
- The native initializer merges the comparison bit with flags from WRAM. XSharp explicitly chooses a direction. Equivalence for a player on the left depends on the initial bit 6 in $7F:832A. DBR $86 for the absolute tables follows the X1 source catalog. No runtime bank trace was taken.
- This review covers the parent and its writes into the child slot. It does not establish all stage placements, resource activation, the subsequent child controller, combat services, culling order or rendered parity. No games, builds or test projects were run.
