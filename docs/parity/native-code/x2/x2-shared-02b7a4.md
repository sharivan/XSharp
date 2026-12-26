# X2 — Opening actor $13 terrain impact, ten fragment reservations and retirement

Entry `$02:B7A4` at file offset `$0137A4` in the unheadered image. After Mecha Arm clears the selected pointer, $02:B780 zeros velocity and sets gravity $40. On each subsequent action-eight visit $02:B793 tests the current material before movement. Any nonzero byte enters $02:B7A4. It schedules ten type 1 ID $2B records, one per successful phase-four dispatch through $02:B7AF. Allocation failure retries without decrement. D is the original $13 body, DBR=$06 and A and indices are eight bits on entry. A successful fragment visit returns with word indexes. The outer enemy walker resets both widths before the next actor.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Opening body | +$01 | 1 | Four posts retirement after an impact. | `02:B7AA` |
| Opening body | +$02 | 1 | Zero retries reservations. A positive value retires immediately. | `02:B7AC`, `02:B7AF`, `02:B7B9` |
| Opening body | +$05 | 2 | Integer impact X. | `02:B7EC` |
| Opening body | +$08 | 2 | Integer impact Y. | `02:B7F1` |
| Opening body | +$11 | 1 | Attributes inherited by the fragments. | `02:B7FF` |
| Opening body | +$29 | 2 | Two signed offsets, both zero at the material sample. | `02:B793`, `02:B795` |
| Opening body | +$39 | 1 | Remaining successful reservations, initially ten. | `02:B7A6`, `02:B7B5`, `02:B7D8`, `02:B7DB`, `02:B7FB` |
| Type 1 child via X | +$00 | 1 | Occupied flag set to one. | `02:B7D0` |
| Type 1 child via X | +$05 | 2 | Parent integer X. | `02:B7EE` |
| Type 1 child via X | +$08 | 2 | Parent integer Y. | `02:B7F3` |
| Type 1 child via X | +$0A | 2 | ID $2B with high-bit argument and descriptor group 2, 1 or 0. | `02:B7D5`, `02:B7E1` |
| Type 1 child via X | +$0C | 2 | No stage placement backlink. | `02:B7E9` |
| Type 1 child via X | +$11 | 1 | Parent attributes OR the per-count mask. | `02:B805` |
| Low WRAM | $1F61 | 1 | Shared population also used by ordinary Scramblers. | `02:B809`, `02:B80F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:B798` | `5C CB 08` | encoded | `08:CB5C` | `02:B797` | Read the complete material byte at the actor origin. |
| `02:B7A0` | `19 D9 00` | encoded | `00:D919` | `02:B79F` | On zero subtract the two acceleration bytes and integrate signed velocity once. |
| `02:B7BC` | `F0 E0 08` | encoded | `08:E0F0` | `02:B7BB` | The common impact routine itself calls $00:851E with command $23. |
| `02:B7C2` | `1E 85 00` | encoded | `00:851E` | `02:B7C1` | Issue a second $23 CPU request by tail call. Queue acceptance is outside this observation. |
| `02:B7C8` | `97 DA 00` | encoded | `00:DA97` | `02:B7C7` | Scan for a zero word in the first two bytes of each small-object slot. |
| `02:B813` | `5C DB 00` | encoded | `00:DB5C` | `02:B812` | Retire the current slot via the shared cleaner. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C3B1` | `0343B1` | `02:B801` | 10 | 1 | 1 | 10 | Orientation masks applied to the saved parent attributes, indexed by post-decrement count 0 through 9. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:B793

Terrain entry from the last $02:B685 action table word.

```asm
; Source    M   X   Instruction       Interpretation
02:B793   8   8   STZ $29           ; Zero signed local offsets for the foreground test.
02:B795   8   8   STZ $2A
02:B797   8   8   JSL $08CB5C       ; Read the complete material byte at the actor origin.
02:B79B   8   8   CMP #$00
02:B79D   8   8   BNE $02:B7A4      ; Any nonzero result suppresses the gravity step.
02:B79F   8   8   JSL $00D919       ; On zero subtract the two acceleration bytes and integrate signed velocity once.
02:B7A3   8   8   RTS               ; Return to $02:B61B for weapon resolution.
```

### 02:B7A4

Impact posts retirement for the following visit.

```asm
; Source    M   X   Instruction       Interpretation
02:B7A4   8   8   LDA #$0A
02:B7A6   8   8   STA $39           ; Seed ten future fragment allocations.
02:B7A8   8   8   LDA #$04
02:B7AA   8   8   STA $01           ; Choose main phase four.
02:B7AC   8   8   STZ $02           ; Start in the retrying zero substep.
02:B7AE   8   8   RTS
```

### 02:B7AF

Phase-four dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:B7AF   8   8   LDX $02
02:B7B1   8   8   BNE $02:B809      ; Any nonzero substep skips all reservations and proceeds to population accounting.
```

### 02:B7B3

A zero count after all fragments requests a final effect.

```asm
; Source    M   X   Instruction       Interpretation
02:B7B3   8   8   SEP #$30          ; Normalize both widths before testing the counter.
02:B7B5   8   8   LDA $39
02:B7B7   8   8   BNE $02:B7C5      ; A positive number requests one allocation.
02:B7B9   8   8   INC $02           ; Advance to retirement, leaving the body alive for this visit.
02:B7BB   8   8   JSL $08E0F0       ; The common impact routine itself calls $00:851E with command $23.
02:B7BF   8   8   LDA #$23
02:B7C1   8   8   JML $00851E       ; Issue a second $23 CPU request by tail call. Queue acceptance is outside this observation.
```

### 02:B7C5

Reserve one type 1 slot or retry indefinitely.

```asm
; Source    M   X   Instruction       Interpretation
02:B7C5   8   8   REP #$10          ; Widen the slot index.
02:B7C7   8  16   JSL $00DA97       ; Scan for a zero word in the first two bytes of each small-object slot.
02:B7CB   8  16   BEQ $02:B7D0      ; Z set returns the free address in X.
02:B7CD   8  16   SEP #$10          ; Failure restores byte indexes and preserves the counter and substep.
02:B7CF   8   8   RTL
```

### 02:B7D0

The new remaining count controls both child fields.

```asm
; Source    M   X   Instruction       Interpretation
02:B7D0   8  16   INC $0000,X       ; Set activity to one while the high header byte remains zero.
02:B7D3   8  16   LDA #$2B
02:B7D5   8  16   STA $000A,X       ; Use small actor ID $2B.
02:B7D8   8  16   LDA $39
02:B7DA   8  16   DEC A
02:B7DB   8  16   STA $39           ; Only a successful reservation consumes one count.
02:B7DD   8  16   LSR A
02:B7DE   8  16   LSR A
02:B7DF   8  16   ORA #$80          ; OR $80 with the remaining count divided by four, giving two $82, four $81 and four $80.
02:B7E1   8  16   STA $000B,X
02:B7E4   8  16   REP #$20
02:B7E6  16  16   LDA #$0000
02:B7E9  16  16   STZ $000C,X       ; Clear the two-byte placement link.
02:B7EC  16  16   LDA $05
02:B7EE  16  16   STA $0005,X       ; Copy integer X without touching fractional storage.
02:B7F1  16  16   LDA $08
02:B7F3  16  16   STA $0008,X       ; Copy integer Y at impact.
02:B7F6  16  16   SEP #$20
02:B7F8   8  16   LDA #$00
02:B7FA   8  16   XBA               ; Clear hidden accumulator high B before the upcoming byte-to-word TAX.
02:B7FB   8  16   LDA $39
02:B7FD   8  16   TXY               ; Save the allocated address in word Y.
02:B7FE   8  16   TAX
02:B7FF   8  16   LDA $11
02:B801   8  16   ORA $C3B1,X       ; Combine inherited attributes with a mask indexed by the full count 9 down to zero.
02:B804   8  16   TYX               ; Restore the address from Y.
02:B805   8  16   STA $0011,X
02:B808   8  16   RTL               ; Return with A8 and X16. There is no further decrement this visit.
```

### 02:B809

Retire after balancing the shared count.

```asm
; Source    M   X   Instruction       Interpretation
02:B809   8   8   LDA $1F61
02:B80C   8   8   BEQ $02:B812      ; Avoid underflow if an independent reset already cleared the population.
02:B80E   8   8   DEC A
02:B80F   8   8   STA $1F61         ; Release exactly one reservation.
02:B812   8   8   JML $00DB5C       ; Retire the current slot via the shared cleaner.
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

- Use the $02:B5F7 route with weapon zero. Tick 777 selects action eight at (6401,915). For 25 successful falling visits the downward subpixel displacement after n integrations is 32*n*(n+1). The body is at Y=996+64/256 on 802, with stored upward speed $F9C0. The next visit sees nonzero foreground material at the integer origin before applying another step. On 803 phase four begins with count ten. Ticks 804 through 813 each issue one fragment, 814 requests the common effect followed by the direct command and 815 clears the record and population count.
- With all 80 small slots occupied, $02:B7CF returns without spending one of the ten counts. Free a single slot per visit to observe all ten arguments and attribute masks. The test verifies the four header and argument stores, integer origins and that the inherited $11 byte is combined by OR. Neither these records nor the CPU requests establish fragment pixels, duration, or any downstream output.
- The alternate Mecha Arm target and its release path are missing from the reviewed player-centric controller. Reproduce by releasing at (6401,915) with zero fractions on stage 0, using the current material byte before the fall step, keeping $1F61 occupied until the last retirement visit, and treating small-pool exhaustion as a stall. The caller also checks weapon damage on the action-eight visit, so its lethal path may use a different initial count.
