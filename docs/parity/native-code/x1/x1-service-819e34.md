# X1 — Charge particle allocation, dispatch and release

The first visible charge transition tries to allocate a particle once from a twelve-slot pool. The allocator tests a word, but the caller marks only the low byte $FF, so the initial state word becomes $00FF. This negative activity byte allows the effect to update in both pool passes. Failure leaves the player in phase $04 and control still falls through to the held-input path. The effect has no per-player pointer in the setup shown here. Its handler follows the fixed player slot, reads the live countdown and armor, and clears itself when the phase reaches zero. This pool is separate from the projectile ownership counters. The player path uses D=$0BA8 and byte widths after $81:8130. The allocator returns M8/X16 on either branch. The pool loops reset M8/X8 before each call.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player slot $0BA8 | +$37 | 1 | Held input high byte. Bit $40 controls the Shot-held path. | `81:984F`, `81:9880` |
| Player slot $0BA8 | +$57 | 1 | Unsigned charge countdown at $0BFF. A transition to $96 requests allocation. The effect uses later exact values $50 and $01. | `81:985F`, `81:98B2`, `81:A1DA`, `81:A1EA` |
| Player slot $0BA8 | +$58 | 1 | Charge phase at $0C00. Set to $04 before the effect call. Zero retires an existing actor. | `81:9869`, `81:98A4`, `81:A1CF` |
| Player slot $0BA8 | +$05 | 2 | Integer player X read by absolute address $0BAD. | `81:A201` |
| Player slot $0BA8 | +$08 | 2 | Integer player Y read at $0BB0. | `81:A206` |
| Low WRAM mirror | $1F13 | 1 | Pool scheduler selector. Zero dispatches all active slots. Nonzero still dispatches negative activity bytes. | `80:D240`, `80:D243` |
| Low WRAM mirror | $1F99 | 1 | Armor bits. Mask $02 enables the final charge presentation at countdown one. | `81:A1E1`, `81:A1E4` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$00 | 1 | Activity byte. The allocator checks this and the next byte together. DEC changes a free zero byte to $FF. The update loop tests only this byte. | `82:82F2`, `81:9E3A`, `80:D458`, `80:D475`, `82:839A` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$01 | 1 | Initialization state. Must be zero when allocated, increments on first update and clears with the activity byte. | `82:82F2`, `81:A1B5`, `81:A1B9`, `82:839A` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$05 | 2 | Integer X copied on each continuing effect update. | `81:A204` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$08 | 2 | Integer Y copied on each continuing effect update. | `81:A209` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$0A | 1 | Type ID $01. Its doubled value $02 selects the second program-bank pointer at $80:F779. | `81:9E3F`, `80:D49C`, `80:D49E` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$0E | 1 | Display flag byte. Bit seven is read on the alternate nonnegative path and cleared before actor dispatch. | `80:D480`, `80:D49A`, `82:839E` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$10 | 1 | Private mask initially zero. TSB preserves existing bits when merging $04 or $06. | `81:A1C7`, `81:A1F5`, `81:A1FD`, `81:A212` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$11 | 1 | Output attributes. Updated to (player +$11 AND $70) OR slot +$10. | `81:A1C5`, `81:A20D`, `81:A214` |
| Effect slot D=$0C98 + $20*i, i=0..11 | +$16 | 1 | Sheet selector retained between exact transitions. Starts at $6F, then $70 and optionally $71. | `81:A1C3`, `81:A1F1`, `81:A1F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:987E` | `34 9E` | `81` | `81:9E34` | `81:987D` | Near call to attempt charge particle creation after phase $04 is committed. |
| `81:9E35` | `ED 82 82` | encoded | `82:82ED` | `81:9E34` | Long call into the 12-record effect allocator. |
| `80:D246` | `6D D4` | `80` | `80:D46D` | `80:D245` | Alternate pool pass with activity sign test. |
| `80:D24B` | `50 D4` | `80` | `80:D450` | `80:D24A` | Ordinary pool pass. |
| `80:D45D` | `96 D4` | `80` | `80:D496` | `80:D45C` | Ordinary actor update through the shared dispatcher. |
| `80:D47C` | `96 D4` | `80` | `80:D496` | `80:D47B` | Same dispatcher for the alternate negative-activity path. |
| `80:F779` | `84 F7` | `80` | `80:F784` | `80:D4A0` | Second of four contiguous pointer words beginning at $F777 before the first stub at $F77F. Type $01 contributes offset two. Valid observed layout spans types $00..$03, with no explicit bound check. |
| `80:F785` | `B5 A1 81` | encoded | `81:A1B5` | `80:F784` | Long call from the type-one stub into the particle actor. |
| `81:A1CC` | `07 8F 84` | encoded | `84:8F07` | `81:A1CB` | Initialize animation zero on the first actor update. |
| `81:A1D5` | `98 83 82` | encoded | `82:8398` | `81:A1D4` | Immediate retirement on phase zero, retaining the long return to $80:F788. |
| `81:A217` | `EA 8E 84` | encoded | `84:8EEA` | `81:A216` | Advance the particle animation. |
| `81:A21B` | `B4 80 82` | encoded | `82:80B4` | `81:A21A` | Tail-jump to the same display service also used at $80:D484. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:984F

Confirm held Shot before the phase-two decrement.

```asm
; Source    M   X   Instruction       Interpretation
81:984F   8   8   LDA $37
81:9851   8   8   BIT #$40
81:9853   8   8   BNE $81:985F      ; Held bit $40 enters the timer path. Releasing it here does not reach the effect request.
```

### 81:985F

Commit the charge phase before allocating any effect.

```asm
; Source    M   X   Instruction       Interpretation
81:985F   8   8   DEC $57           ; Decrement the player countdown as a byte.
81:9861   8   8   LDA $57
81:9863   8   8   CMP #$96
81:9865   8   8   BNE $81:984E      ; Return at $984E unless the new count is exactly $96 (150).
81:9867   8   8   LDA #$04
81:9869   8   8   STA $58           ; The player is already in phase $04 before the effect slot search.
81:986B   8   8   LDA #$40
81:986D   8   8   TSB $87           ; Set the player flag bit $40. Intervening service code is outside this review.
```

### 81:9875

Attempt the effect once and resume the normal input test on either result.

```asm
; Source    M   X   Instruction       Interpretation
81:9875   8   8   LDA #$03
81:9877   8   8   STA $5B
81:9879   8   8   STA $5A           ; The two player bytes +$5B and +$5A receive $03.
81:987B   8   8   STZ $82
81:987D   8   8   JSR $9E34         ; Call the local particle request routine with M8/X8.
81:9880   8   8   LDA $37           ; Reload held input without using the allocation flags.
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; The held path reaches another decrement at $98B2.
```

### 81:98A4

Clear the phase on the release path after the shot decision.

```asm
; Source    M   X   Instruction       Interpretation
81:98A4   8   8   STZ $58           ; A later slot dispatch sees phase zero even if a shot was declined.
81:98A6   8   8   JSR $9E85         ; Restore player presentation through the shared player service.
81:98A9   8   8   STZ $5B
81:98AB   8   8   STZ $5A           ; Both charge selector bytes have been reset.
81:98AD   8   8   RTS
```

### 81:98AE

Continue the countdown without requiring a particle actor.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; A zero counter does not underflow here.
81:98B2   8   8   DEC $57           ; For a continuous hold this takes $96 to $95 in the same player update.
```

### 81:9E34

Ask for an unused short effect record.

```asm
; Source    M   X   Instruction       Interpretation
81:9E34   8   8   JSL $8282ED       ; The pool scan widens both registers and returns with the accumulator narrowed but X still 16 bits.
```

### 81:9E38

Commit the slot only when Z is set.

```asm
; Source    M   X   Instruction       Interpretation
81:9E38   8  16   BNE $81:9E42      ; Z clear skips all writes on pool exhaustion.
81:9E3A   8  16   DEC $0000,X       ; M8 turns the zero low byte into $FF. The entry-state byte at +$01 remains zero.
81:9E3D   8  16   LDA #$01
81:9E3F   8  16   STA $000A,X       ; Select effect type $01. There is no owner pointer or initial coordinate store here.
81:9E42   8  16   SEP #$10          ; Restore X8 on both branches before returning.
81:9E44   8   8   RTS
```

### 82:82ED

Scan twelve $20-byte records for a zero activity and state pair.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30          ; Force M16/X16 so the vacancy check reads both bytes.
82:82EF  16  16   LDX #$0C98        ; The first candidate is $0C98.
82:82F2  16  16   LDA $0000,X       ; Require the whole word at +$00 to be zero. A zero low byte alone is insufficient.
82:82F5  16  16   BEQ $82:833B      ; Return the candidate in X, bypassing the full-pool failure path.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020        ; Increment the address by $20 bytes with carry cleared.
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18        ; The address $0E18 is excluded. The final candidate is $0DF8.
82:8300  16  16   BCC $82:82F2      ; Repeat while the next unsigned address is below the bound.
82:8302  16  16   SEP #$20          ; Narrow A alone. X remains wide.
82:8304   8  16   LDA #$01          ; Force Z clear by loading one after exhausting all twelve candidates.
82:8306   8  16   RTL
```

### 82:833B

Signal success while retaining the 16-bit slot address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 explicitly sets both M and Z. It leaves X16, and the caller can index the slot without another REP.
82:833D   8  16   RTL
```

### 80:D240

Use the scheduler byte to pick one of two passes over the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D240   8   8   LDX $1F13
80:D243   8   8   BEQ $80:D24A      ; A zero selector takes the ordinary pass.
80:D245   8   8   JSR $D46D         ; The alternate pass dispatches negative activity bytes unconditionally.
80:D248   8   8   BRA $80:D24D      ; Rejoin the next pool without running both passes.
```

### 80:D24A

Enter the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450         ; Process all nonzero activity bytes, including $FF.
```

### 80:D450

Walk active slots using each record as the direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D450   8   8   REP #$20
80:D452  16   8   LDA #$0C98        ; Set the initial slot address in the widened accumulator.
80:D455  16   8   TCD               ; D now identifies the candidate record.
80:D456  16   8   SEP #$30          ; Restore M8/X8 before reading activity and dispatching.
80:D458   8   8   LDA $00
80:D45A   8   8   BEQ $80:D45F      ; Skip a zero activity byte. This differs from the allocator's word test.
80:D45C   8   8   JSR $D496         ; Dispatch any other byte through the shared type index.
80:D45F   8   8   REP #$21          ; Widen A and clear carry before adding the byte stride.
80:D461  16   8   TDC
80:D462  16   8   ADC #$0020
80:D465  16   8   CMP #$0E18
80:D468  16   8   BCC $80:D455      ; Continue until D+$20 reaches $0E18.
80:D46A  16   8   SEP #$30          ; Return both widths to eight bits.
80:D46C   8   8   RTS
```

### 80:D46D

The alternate pass still runs the charged effect because its activity byte is negative.

```asm
; Source    M   X   Instruction       Interpretation
80:D46D   8   8   REP #$20
80:D46F  16   8   LDA #$0C98
80:D472  16   8   TCD               ; Change D to this slot before narrowing to M8/X8.
80:D473  16   8   SEP #$30
80:D475   8   8   LDA $00
80:D477   8   8   BEQ $80:D488      ; Skip inactive records.
80:D479   8   8   BPL $80:D480      ; A nonnegative active byte takes a separate display path.
80:D47B   8   8   JSR $D496         ; Activity $FF reaches the same dispatcher used by the ordinary pass.
80:D47E   8   8   BRA $80:D488      ; Do not also run the other display path.
```

### 80:D480

Handle nonnegative active slots and advance the alternate iterator.

```asm
; Source    M   X   Instruction       Interpretation
80:D480   8   8   LDA $0E
80:D482   8   8   BPL $80:D488      ; Skip the display service when bit seven of +$0E is clear.
80:D484   8   8   JSL $8280B4       ; Call the shared display service without calling the actor handler.
80:D488   8   8   REP #$21          ; Reconstruct the next record address from D with carry clear.
80:D48A  16   8   TDC
80:D48B  16   8   ADC #$0020
80:D48E  16   8   CMP #$0E18
80:D491  16   8   BCC $80:D472      ; This pass has the same exclusive upper bound.
80:D493  16   8   SEP #$30          ; Restore M8/X8 before RTS.
80:D495   8   8   RTS
```

### 80:D496

Dispatch by a doubled eight-bit effect type.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E           ; Clear bit seven of the slot display byte before the update.
80:D49C   8   8   LDA $0A           ; Fetch the type stored by the spawning routine.
80:D49E   8   8   ASL A             ; Convert an ID to a two-byte table offset in the byte accumulator.
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; Bank $80 supplies both the indexed table and its near target. No local range check precedes this jump.
```

### 80:F784

Call the charge handler through the type-one table entry.

```asm
; Source    M   X   Instruction       Interpretation
80:F784   8   8   JSL $81A1B5       ; Long call into bank $81 preserves the direct page of the selected slot.
80:F788   8   8   RTS               ; The handler's eventual RTL returns here. RTS then resumes the chosen loop.
```

### 81:A1B5

Initialize a new charge actor, then test the owning player's phase on every visit.

```asm
; Source    M   X   Instruction       Interpretation
81:A1B5   8   8   LDX $01
81:A1B7   8   8   BNE $81:A1CF      ; An existing state skips initialization but still tests the phase.
81:A1B9   8   8   INC $01           ; The initial zero state becomes one.
81:A1BB   8   8   STZ $18
81:A1BD   8   8   LDA #$02
81:A1BF   8   8   STA $12           ; Set +$12 to $02.
81:A1C1   8   8   LDA #$6F
81:A1C3   8   8   STA $16           ; Start with selector $6F.
81:A1C5   8   8   STZ $11
81:A1C7   8   8   STZ $10           ; Clear the private attribute mask and the output attributes.
81:A1C9   8   8   LDA #$00
81:A1CB   8   8   JSL $848F07       ; Initialize animation zero only once.
81:A1CF   8   8   LDA $0C00         ; Read player +$58 by absolute address while D still points to the effect.
81:A1D2   8   8   BNE $81:A1D8      ; Any nonzero phase continues the actor.
81:A1D4   8   8   JML $828398       ; Tail-jump to immediate slot cleanup on phase zero.
```

### 81:A1D8

Promote only at exact countdown matches.

```asm
; Source    M   X   Instruction       Interpretation
81:A1D8   8   8   LDX #$70
81:A1DA   8   8   LDA $0BFF
81:A1DD   8   8   CMP #$50
81:A1DF   8   8   BEQ $81:A1F9      ; At $50, take the ordinary promotion regardless of armor.
81:A1E1   8   8   LDA $1F99
81:A1E4   8   8   BIT #$02
81:A1E6   8   8   BEQ $81:A1FF      ; Without bit $02 the count-one path is disabled.
81:A1E8   8   8   LDX #$71
81:A1EA   8   8   LDA $0BFF
81:A1ED   8   8   CMP #$01
81:A1EF   8   8   BNE $81:A1FF      ; Require exact equality with one. All other counts retain the current selector.
81:A1F1   8   8   STX $16           ; Write $71 when arms are present and the countdown is one.
81:A1F3   8   8   LDA #$06
81:A1F5   8   8   TSB $10           ; Merge $06 into the actor's private attribute mask.
81:A1F7   8   8   BRA $81:A1FF      ; Join the coordinate update without also applying the lower tier.
```

### 81:A1F9

Apply the ordinary full-charge indicator.

```asm
; Source    M   X   Instruction       Interpretation
81:A1F9   8   8   STX $16           ; X still holds $70 from the first countdown test.
81:A1FB   8   8   LDA #$04
81:A1FD   8   8   TSB $10           ; Merge $04 into the private mask.
```

### 81:A1FF

Follow the fixed player record and advance the existing effect.

```asm
; Source    M   X   Instruction       Interpretation
81:A1FF   8   8   REP #$20
81:A201  16   8   LDA $0BAD
81:A204  16   8   STA $05           ; Copy only the integer player X word.
81:A206  16   8   LDA $0BB0
81:A209  16   8   STA $08           ; Copy integer player Y without the preceding fraction.
81:A20B  16   8   SEP #$20
81:A20D   8   8   LDA $0BB9
81:A210   8   8   AND #$70          ; Keep player attribute bits four through six.
81:A212   8   8   ORA $10
81:A214   8   8   STA $11           ; Combine those bits with the saved charge mask for display.
81:A216   8   8   JSL $848EEA       ; Advance the existing animation even when the selector changed.
81:A21A   8   8   JML $8280B4       ; Tail-jump to the shared display service.
```

### 82:8398

Release the record and clear the state needed by the next allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activity and initial-state bytes together, restoring eligibility for a word-zero search.
82:839C  16   8   STZ $02           ; Clear the next two state bytes.
82:839E  16   8   STZ $0E           ; Clear display bytes +$0E and +$0F. Other record data is left intact.
82:83A0  16   8   SEP #$20          ; Return M8 before the long return to the type stub.
82:83A2   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/x1-charge-admission.md`
- `docs/parity/x1-unarmored-charge-particles.md`
- `XSharp/Engine/Entities/PlayerX1BusterCharge.cs`
- `XSharp/Engine/Players/NativeChargeParticles.cs`

## Open questions

- The strict XSharp path kills the effect immediately, while its relaxed path defers retirement. UpdateX1ChargeEffects requests a new effect whenever the palette is active and its reference is null. The native transition shown here makes one allocation attempt and continues on failure. Exhaustion behavior across the rest of the engine was not tested.
- The native actor tests an exactly zero phase after it has been created. StageX1 also suppresses phases below four. The native actor is normally created entering phase four, so this difference alone does not establish a visible mismatch.
- The local SHA-1 pinned image uses $81:A1D4 for the phase-zero jump. The Rev 1 account in x1-charge-admission.md uses $81:A1D9. No emulator comparison, live scheduling measurement, rendering check or animation internals are included. The purpose of the scheduler selector beyond these two passes remains open.
