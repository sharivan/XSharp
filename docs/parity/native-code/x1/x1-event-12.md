# X1 — Actor $23 creates a timed type 2 emitter

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No direct type 2 $12 placement appears among 417 records in the 13 X1 streams. Stage 01 has type 2 $14 at (6032,1168) with parameter 1 and (6400,608) with parameter 0. Its continuation writes actor family $23. That actor can dynamically allocate $12 at integer (X,Y+16) or (X,Y-24). The event initializes a 120-count timer and returns. Subsequent active visits decrement first, retire on zero and otherwise try one family $20 effect only when ($0B9C & 7) is zero. There are 119 eligible countdown visits, hence 14 or 15 attempts if the global counter advances once per visit. A successful attempt copies event Y and adds an unsigned random 0 through 31 to X. The small-effect pass precedes the event pass, so the new effect cannot update in that earlier pass. Its own 120-step timer is independent of the event. Stage 01 record 52 at $85:8743 (file $028743) is admitted by the ordinary rightward scanner. In the controlled sequence it supplies event $14, then head $23, then the two event $12 records. $82:FDC6 and $82:F4E0 (file $017DC6 and $0174E0) run M8/X8 with DBR $86 and D at the 16-byte event or the 32-byte effect, respectively. $86:DE8B..DE9A (file $035E8B..035E9A) is read by two independent masked draws. The first event emits 15 times and the second 14 with the clock aligned to the original marker. Starting that clock at the later head call gives the 15 plus 15 requests of the earlier head-only test.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event, 16 bytes | +$00 | 1 | Set to one when claimed. Normal dispatch accepts nonzero. Restricted dispatch requires bit 7. | `82:C362`, `80:D3DC`, `82:839A` |
| Type 2 event, 16 bytes | +$01 | 1 | A zero leading word at allocation guarantees a fresh state of zero. The initialization visit sets one. | `82:830C`, `82:FDC6`, `82:FDCA` |
| Type 2 event, 16 bytes | +$05 | 2 | Unsigned integer X copied from the actor. Random displacement is added only to the child's X. | `82:C376`, `82:FDFD` |
| Type 2 event, 16 bytes | +$08 | 2 | Integer actor Y plus the selected signed offset. Children copy this word. | `82:C371`, `82:FDF0` |
| Type 2 event, 16 bytes | +$0A | 1 | Selector $12 set by the actor and doubled for the type 2 dispatch table. | `82:C367`, `80:D3BD` |
| Type 2 event, 16 bytes | +$0E | 1 | Unsigned timer initialized to 120. The transition to zero retires before another phase test. | `82:FDCE`, `82:FDD1`, `82:839E` |
| Actor $23, 64 bytes | +$02 | 1 | Action byte used as a directory offset. Six and eight select distinct producing paths. | `82:BE15`, `82:BE42`, `82:BEFE` |
| Actor $23, 64 bytes | +$03 | 1 | Action substate. Both call sites advance it before checking event slot availability. | `82:BEA9`, `82:BEB6`, `82:BF1F`, `82:BF8F` |
| Actor $23, 64 bytes | +$0B | 1 | Parameter transferred from the upstream $14 event. Zero enables direct action-six initialization. | `82:FE61`, `82:BDF0`, `82:BE26` |
| Actor $23, 64 bytes | +$29 | 2 | Two signed probe offsets, X zero followed by Y -32. The observed material test requires $0D. | `82:BF78`, `82:BF7C`, `82:BF85` |
| Low WRAM | $0000 | 2 | Signed Y offset supplied as $0010 or $FFE8 and consumed by the shared producer. | `82:BEC4`, `82:BF97`, `82:BF9C`, `82:C36E` |
| Low WRAM | $0B9C | 1 | Global tick sampled for the event's low-three-bit phase and the effect's low-bit gate. | `82:FDD9`, `82:F53B` |
| Low WRAM | $0BA6 | 2 | Random state. The event advances this only after allocation. The child makes two further draws on initialization. | `84:9089`, `84:9094`, `84:909B` |
| Small effect, 32 bytes | +$00 | 1 | Claimed only on successful allocation. The free scan tests the entire leading word. | `82:82D8`, `82:FDE6` |
| Small effect, 32 bytes | +$01 | 1 | Even lifecycle index. Zero initializes, two advances, four releases. | `82:F4E0`, `82:F4ED`, `82:F535` |
| Small effect, 32 bytes | +$05 | 2 | Integer X set from event X plus 0 through 31. The producer leaves the preceding fraction intact. | `82:FDFF` |
| Small effect, 32 bytes | +$08 | 2 | Integer Y copied without replacing the slot's prior fractional byte. | `82:FDF2` |
| Small effect, 32 bytes | +$0A | 1 | Family $20, dispatched through the separate small-effect word table. | `82:FDEB`, `80:D36B` |
| Small effect, 32 bytes | +$10 | 1 | Independent 120-step timer decremented immediately on the first effect visit. | `82:F523`, `82:F52F` |
| Small effect, 32 bytes | +$1A | 2 | Signed horizontal speed in 1/256 pixel units from the four-word table. | `82:F507`, `82:F50A` |
| Small effect, 32 bytes | +$1C | 2 | Signed upward speed in 1/256 pixel units from a separate four-word table. | `82:F514`, `82:F517` |
| Small effect, 32 bytes | +$1E | 1 | Unsigned downward acceleration of four per update. | `82:F51D` |
| Small effect, 32 bytes | +$1F | 1 | Horizontal acceleration is zero. | `82:F51F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5D4` | `50 F6` | `80` | `80:F650` | `80:D3C1` | Type 2 directory word at $F5B0 + 2*$12. The restricted loop at $80:D3E2 consults the same table. |
| `80:F651` | `C6 FD 82` | encoded | `82:FDC6` | `80:F650` | Exact type 2 $12 entry on this image. |
| `82:FDD6` | `98 83 82` | encoded | `82:8398` | `82:FDD5` | Free this event without retaining a child reference. |
| `82:FDE1` | `D3 82 82` | encoded | `82:82D3` | `82:FDE0` | Separate small-effect pool, starting at $1928 with stride $20. |
| `82:FDF6` | `86 90 84` | encoded | `84:9086` | `82:FDF5` | Random update for horizontal displacement. |
| `80:F939` | `76 FA` | `80` | `80:FA76` | `80:D55A` | Family $23 in the actor table, distinct from the event and effect tables. |
| `80:FA77` | `64 BD 82` | encoded | `82:BD64` | `80:FA76` | Family $23 state entry. |
| `82:BD69` | `6F BD` | `82` | `82:BD6F` | `82:BD66` | Actor initialization. |
| `82:BD6B` | `13 BE` | `82` | `82:BE13` | `82:BD66` | Active actor control. |
| `82:BD70` | `7D 82 82` | encoded | `82:827D` | `82:BD6F` | Set active state before variant-specific setup. |
| `82:BEA5` | `A9 BE` | `82` | `82:BEA9` | `82:BE15` | Action six selects the positive-offset event creation path. |
| `82:BEA7` | `1F BF` | `82` | `82:BF1F` | `82:BE15` | Action eight can create the negative-offset event. |
| `82:BEAE` | `B4 BE` | `82` | `82:BEB4` | `82:BEAB` | Initial substate requests an event at Y+16. |
| `82:BEB0` | `D3 BE` | `82` | `82:BED3` | `82:BEAB` | Next substate selects a wait using an actor-specific threshold. |
| `82:BEB2` | `F8 BE` | `82` | `82:BEF8` | `82:BEAB` | Wait substate can transition to action eight. |
| `82:BECA` | `5C C3` | `82` | `82:C35C` | `82:BEC9` | Create the positive-offset event. |
| `82:BF24` | `2C BF` | `82` | `82:BF2C` | `82:BF21` | Probe setup substate. |
| `82:BF26` | `85 BF` | `82` | `82:BF85` | `82:BF21` | Material-gated event producer. |
| `82:BF86` | `A0 90 84` | encoded | `84:90A0` | `82:BF85` | Read the actor-relative material with byte widths. |
| `82:BFA0` | `5C C3` | `82` | `82:C35C` | `82:BF9F` | Create the negative-offset event. |
| `82:C35D` | `07 83 82` | encoded | `82:8307` | `82:C35C` | Find a vacant type 2 slot. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal small-effect traversal. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted event traversal. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Normal type 2 traversal. |
| `80:F40F` | `EB F4` | `80` | `80:F4EB` | `80:D36F` | Small-effect family $20 entry at $F3CF + $40. |
| `80:F4EC` | `E0 F4 82` | encoded | `82:F4E0` | `80:F4EB` | Family $20 lifecycle. |
| `82:F4E5` | `EB F4` | `82` | `82:F4EB` | `82:F4E2` | State zero initializes the effect. |
| `82:F4E7` | `2F F5` | `82` | `82:F52F` | `82:F4E2` | State two continues the countdown. |
| `82:F4E9` | `49 F5` | `82` | `82:F549` | `82:F4E2` | State four releases next visit. |
| `82:F500` | `86 90 84` | encoded | `84:9086` | `82:F4FF` | Random index for signed horizontal velocity. |
| `82:F50D` | `86 90 84` | encoded | `84:9086` | `82:F50C` | Random index for signed upward velocity. |
| `82:F538` | `74 81 82` | encoded | `82:8174` | `82:F537` | Apply downward acceleration before movement. |
| `82:F542` | `B4 80 82` | encoded | `82:80B4` | `82:F541` | Position service on odd global ticks. |
| `82:F546` | `EA 8E 84` | encoded | `84:8EEA` | `82:F545` | Advance the child sequence. |
| `82:F54A` | `98 83 82` | encoded | `82:8398` | `82:F549` | Long tail transfer to effect release. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DE8B` | `035E8B` | `82:F507` | 4 | 2 | 2 | 8 | Signed horizontal subpixel rates at byte offsets 0,2,4,6 from the first child draw. |
| `86:DE93` | `035E93` | `82:F514` | 4 | 2 | 2 | 8 | Upward subpixel rates selected separately by the next draw. Four subpixels of gravity apply before the first displacement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B7

Normal type 2 slot dispatch with D already set to the current record.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B7  16   8   SEP #$30          ; Use byte registers. The surrounding loop advances D by $10 from $1D08 to below $1E08.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; An active low byte of one is sufficient on the normal path.
80:D3BD   8   8   LDA $0A           ; Read the type 2 selector.
80:D3BF   8   8   ASL A             ; Double selector $12 to offset $24.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Read the $F5D4 word from bank $80. The directory has 35 inventoried words and no range check at this call.
```

### 80:D3D8

Restricted type 2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D8  16   8   SEP #$30          ; Force byte widths before reading activity.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip all nonnegative activity values, including a fresh $01. Its timer does not advance on that visit.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Dispatch negative activity values through the same program-bank words.
```

### 80:F650

Type 2 $12 call veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F650   8   8   JSL $82FDC6       ; Call the long target with D addressing the event slot.
80:F654   8   8   RTS               ; Return to the type 2 loop after the handler's long return.
```

### 82:FDC6

Initialize without testing the global clock.

```asm
; Source    M   X   Instruction       Interpretation
82:FDC6   8   8   LDX $01           ; LDX reads only the initialization byte at +$01.
82:FDC8   8   8   BNE $82:FDD1      ; Any nonzero state proceeds directly to the countdown.
82:FDCA   8   8   INC $01           ; Change a fresh record from state zero to one.
82:FDCC   8   8   LDA #$78
82:FDCE   8   8   STA $0E           ; Seed +$0E with 120.
82:FDD0   8   8   RTL               ; No decrement, allocation or random draw on initialization.
```

### 82:FDD1

Decrement precedes any phase check.

```asm
; Source    M   X   Instruction       Interpretation
82:FDD1   8   8   DEC $0E           ; Decrement the byte timer only on dispatched updates.
82:FDD3   8   8   BNE $82:FDD9      ; Only a nonzero remainder can reach the emission gate.
82:FDD5   8   8   JML $828398       ; Tail transfer to slot release, including on phase zero.
```

### 82:FDD9

One request on eligible global phases.

```asm
; Source    M   X   Instruction       Interpretation
82:FDD9   8   8   LDA $0B9C         ; Read the global logic counter, independent of +$0E.
82:FDDC   8   8   AND #$07
82:FDDE   8   8   BNE $82:FE06      ; Skip the request when any of the low three bits is set.
82:FDE0   8   8   JSL $8282D3       ; Search the small-effect bank. Both returns leave a byte accumulator and word indexes.
```

### 82:FDE4

Allocate family $20 and write only integer positions.

```asm
; Source    M   X   Instruction       Interpretation
82:FDE4   8  16   BNE $82:FE04      ; A full pool skips the whole spawn, including the random draw. The timer was already decremented.
82:FDE6   8  16   INC $0000,X       ; Claim the free record. X is the record address, D is still the event.
82:FDE9   8  16   LDA #$20
82:FDEB   8  16   STA $000A,X       ; Set effect family $20. This request does not copy an event subtype or an owner pointer.
82:FDEE   8  16   REP #$21          ; Use word coordinate stores with carry clear.
82:FDF0  16  16   LDA $08
82:FDF2  16  16   STA $0008,X       ; Copy integer Y only. Released slots keep fractional byte $70 into the second wave under seed zero.
82:FDF5  16  16   JSL $849086       ; Advance the random state once after allocation. PHP and PLP in the helper preserve the word widths.
82:FDF9  16  16   AND #$001F        ; Keep five low bits, yielding 0 through 31.
82:FDFC  16  16   CLC               ; Discard any carry before the unsigned offset addition.
82:FDFD  16  16   ADC $05
82:FDFF  16  16   STA $0005,X       ; Store event X plus the independently drawn low-five-bit offset without replacing the X fraction.
82:FE02  16  16   SEP #$20          ; Restore the byte accumulator.
```

### 82:FE04

Common exit from allocation success and failure.

```asm
; Source    M   X   Instruction       Interpretation
82:FE04   8  16   SEP #$10          ; Both allocator paths restore 8-bit indexes.
82:FE06   8   8   RTL               ; Off-phase visits jump here directly with byte indexes.
```

### 82:8398

Release called with D pointing to the retiring event or effect.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Select word stores.
82:839A  16   8   STZ $00           ; Clear activity and initialization, making the leading word free again.
82:839C  16   8   STZ $02           ; Clear the next two state bytes.
82:839E  16   8   STZ $0E           ; Clear the final two bytes of the event, including its timer. Position and family bytes are not cleared.
82:83A0  16   8   SEP #$20          ; Return with a byte accumulator.
82:83A2   8   8   RTL
```

### 82:82D3

Small-effect allocation scans 31 records.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force word accumulator and indexes.
82:82D5  16  16   LDX #$1928        ; First candidate is $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Require a zero leading word, not merely a zero low byte.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop at the exclusive end $1D08.
82:82E8  16  16   SEP #$20          ; Preserve the word index width.
82:82EA   8  16   LDA #$01          ; Return A=1 and Z clear when exhausted.
82:82EC   8  16   RTL
```

### 82:833B

Shared allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, retaining 16-bit X. The caller must claim the record.
82:833D   8  16   RTL
```

### 84:9086

Random helper shown at the emitter's widths.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16  16   PHP               ; Save caller status. Family $20 later calls this with 8-bit indexes.
84:9087  16  16   REP #$20
84:9089  16  16   LDA $0BA6
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times the old 16-bit state modulo 65536.
84:9091  16  16   XBA
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; After XBA, store the product's high byte as the new state high byte.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6
84:909B   8  16   STA $0BA6         ; Store the old low byte plus the new high byte modulo 256. The emitter masks this result.
84:909E   8  16   PLP               ; Restore the incoming widths and flags.
```

### 84:909F

Return with the emitter's M16 and X16.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16  16   RTL               ; The effect initialization calls return with M16 and X8 instead.
```

### 82:FE5A

Upstream link from type 2 $14, after its actor allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:FE5A   8  16   LDA #$23
82:FE5C   8  16   STA $000A,X       ; Write actor family $23. This path comes from the separate $82:FE49 event, not an authored $12 row.
82:FE5F   8  16   LDA $0B
82:FE61   8  16   STA $000B,X       ; Copy the type 2 event parameter to the actor variant.
82:FE64   8  16   BEQ $82:FE6E      ; A zero parameter skips the nonzero variant's Y override. The enclosing routine does not test the allocator's Z result.
```

### 80:D550

Actor family dispatch from a 64-byte record.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; Return to byte accumulator and keep byte indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the actor's +$0E.
80:D556   8   8   LDA $0A           ; Select the actor family.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the family $23 word at $F8F3 + $46.
```

### 80:FA76

Actor family $23 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA76   8   8   JSL $82BD64       ; Dispatch the actor that produces type 2 $12.
80:FA7A   8   8   RTS
```

### 82:BD64

Actor lifecycle directory.

```asm
; Source    M   X   Instruction       Interpretation
82:BD64   8   8   LDX $01           ; Use the byte at +$01 as an offset into the word table.
82:BD66   8   8   JMP ($BD69,X)     ; Offsets zero and two select initialization and active processing.
```

### 82:BD6F

Actor initialization begins with the shared setup.

```asm
; Source    M   X   Instruction       Interpretation
82:BD6F   8   8   JSL $82827D       ; Common initialization sets +$01 to two at $82:827F.
```

### 82:BDF0

Variant zero has a direct route into the first producing action.

```asm
; Source    M   X   Instruction       Interpretation
82:BDF0  16   8   LDA $0B
82:BDF2  16   8   AND #$00FF        ; Mask off the byte following the variant.
82:BDF5  16   8   BNE $82:BE0A      ; A nonzero variant skips this direct action selection.
82:BDF7  16   8   LDA #$0006
82:BDFA  16   8   STA $02           ; A word store sets action six and clears the substate.
82:BDFC  16   8   STZ $03           ; Clear the word starting at +$03.
82:BDFE  16   8   LDA $0BAD
82:BE01  16   8   STA $05           ; Start with the player's integer X.
82:BE03  16   8   LDA #$02E0
82:BE06  16   8   STA $08           ; Use initial integer Y $02E0.
82:BE08  16   8   INC $39           ; Increment the word at +$39 under M16.
82:BE0A  16   8   SEP #$20          ; Restore byte accumulator for subsequent actor initialization.
```

### 82:BE13

Dispatch by action and test another path to action six.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02
82:BE15   8   8   JSR ($BE9F,X)     ; Use the even offset in +$02. Actions six and eight have producer substates.
82:BE18   8   8   LDA $39
82:BE1A   8   8   BNE $82:BE46      ; An existing +$39 bypasses this contact transition.
82:BE1C   8   8   JSL $8491BE       ; Refresh collision before testing the floor bit.
82:BE20   8   8   LDA $2B
82:BE22   8   8   BIT #$04
82:BE24   8   8   BEQ $82:BE46      ; No floor contact bypasses the transition.
82:BE26   8   8   LDA $0B
82:BE28   8   8   BNE $82:BE30      ; Nonzero +$0B takes the velocity reversal path.
82:BE2A   8   8   LDA $27
82:BE2C   8   8   CMP #$24
82:BE2E   8   8   BCS $82:BE3E      ; For variant zero a +$27 byte at least $24 selects action six.
```

### 82:BE3E

Contact-triggered selection.

```asm
; Source    M   X   Instruction       Interpretation
82:BE3E   8   8   INC $39           ; Set the contact latch from zero.
82:BE40   8   8   LDA #$06
82:BE42   8   8   STA $02           ; Select action six.
82:BE44   8   8   STZ $03           ; Reset the substate to issue the first request on that action.
```

### 82:BEA9

Action six substate table.

```asm
; Source    M   X   Instruction       Interpretation
82:BEA9   8   8   LDX $03
82:BEAB   8   8   JMP ($BEAE,X)     ; Use the even substate byte in the bank $82 directory.
```

### 82:BEB4

First producer call at actor Y plus 16.

```asm
; Source    M   X   Instruction       Interpretation
82:BEB4   8   8   LDA #$02
82:BEB6   8   8   STA $03           ; Advance the substate before trying to allocate.
82:BEB8   8   8   REP #$20
82:BEBA  16   8   STZ $1A           ; Clear horizontal velocity.
82:BEBC  16   8   LDA #$FE80
82:BEBF  16   8   STA $1C           ; Set upward-positive vertical velocity to -384.
82:BEC1  16   8   LDA #$0010
82:BEC4  16   8   STA $0000         ; Write signed offset +16 to the scratch word.
82:BEC7  16   8   SEP #$20          ; Return to byte accumulator for the producer.
82:BEC9   8   8   JSR $C35C         ; Request type 2 $12. No retry loop on pool exhaustion.
82:BECC   8   8   LDA #$06
82:BECE   8   8   JSL $848F07       ; Start the actor's next sequence.
82:BED2   8   8   RTS
```

### 82:BED3

Select the wait leading to the second producing action.

```asm
; Source    M   X   Instruction       Interpretation
82:BED3   8   8   REP #$20
82:BED5  16   8   LDA $0B
82:BED7  16   8   AND #$00FF        ; Keep the low variant byte.
82:BEDA  16   8   ASL A
82:BEDB  16   8   TAX               ; Use twice the variant as a byte index.
82:BEDC  16   8   LDA $08
82:BEDE  16   8   CMP $CCBE,X       ; Compare integer Y with a DBR-relative word. Under DBR $86 the first two thresholds are $0300 and $0520.
82:BEE1  16   8   SEP #$20
82:BEE3   8   8   BCC $82:BEED      ; Below the threshold skip the wait setup.
82:BEE5   8   8   LDA #$C8
82:BEE7   8   8   STA $36           ; Seed a 200-count wait.
82:BEE9   8   8   LDA #$04
82:BEEB   8   8   STA $03           ; Select substate four.
```

### 82:BEF8

Transition to action eight.

```asm
; Source    M   X   Instruction       Interpretation
82:BEF8   8   8   DEC $36
82:BEFA   8   8   BNE $82:BF02      ; Stay in this substate while the byte countdown remains nonzero.
82:BEFC   8   8   LDA #$08
82:BEFE   8   8   STA $02           ; Select action eight on expiry.
82:BF00   8   8   STZ $03           ; Start action eight from substate zero.
```

### 82:BF1F

Action eight substate table.

```asm
; Source    M   X   Instruction       Interpretation
82:BF1F   8   8   LDX $03
82:BF21   8   8   JMP ($BF24,X)     ; Substate zero prepares the probe. Substate two tests it.
```

### 82:BF2C

Schedule the probe before the actor motion setup.

```asm
; Source    M   X   Instruction       Interpretation
82:BF2C   8   8   LDA #$02
82:BF2E   8   8   STA $03           ; Select substate two for the next visit.
82:BF30   8   8   REP #$30          ; The intermediate motion setup switches both registers to word widths.
```

### 82:BF76

Prepare a point 32 pixels above the actor.

```asm
; Source    M   X   Instruction       Interpretation
82:BF76   8  16   SEP #$10          ; Restore byte indexes before setting the offsets.
82:BF78   8   8   STZ $29           ; Zero X offset.
82:BF7A   8   8   LDA #$E0
82:BF7C   8   8   STA $2A           ; The signed Y offset $E0 is -32.
82:BF7E   8   8   LDA #$00
82:BF80   8   8   JSL $848F07       ; Start the sequence before returning.
82:BF84   8   8   RTS
```

### 82:BF85

Second producer call is conditional on raw material $0D.

```asm
; Source    M   X   Instruction       Interpretation
82:BF85   8   8   JSL $8490A0       ; Sample the actor-relative point prepared by the previous substate.
82:BF89   8   8   CMP #$0D
82:BF8B   8   8   BNE $82:BFA2      ; Any other material skips the request.
82:BF8D   8   8   LDA #$04
82:BF8F   8   8   STA $03           ; Advance to substate four before allocation.
82:BF91   8   8   LDA #$3C
82:BF93   8   8   STA $36           ; Set a 60-count wait.
82:BF95   8   8   LDA #$E8
82:BF97   8   8   STA $0000         ; Low byte of the displacement word.
82:BF9A   8   8   LDA #$FF
82:BF9C   8   8   STA $0001         ; High byte completes $FFE8, or -24 pixels.
82:BF9F   8   8   JSR $C35C         ; Create type 2 $12 at actor Y minus 24. This differs from the probe offset.
82:BFA2   8   8   JSL $82825D       ; Vertical movement occurs after the possible request.
```

### 82:C35C

Shared actor-side type 2 allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:C35C   8   8   JSL $828307       ; Search the 16-byte event pool. Return X16 with Z set if a slot is free.
```

### 82:C360

Initialize the dynamic event from the actor.

```asm
; Source    M   X   Instruction       Interpretation
82:C360   8  16   BNE $82:C37B      ; Failure jumps straight to index-width restoration. Neither caller rolls back its substate.
82:C362   8  16   INC $0000,X       ; Claim the record by incrementing its low activity byte.
82:C365   8  16   LDA #$12
82:C367   8  16   STA $000A,X       ; Write selector $12. This path does not set +$0B.
82:C36A   8  16   REP #$21          ; Use word arithmetic with carry clear.
82:C36C  16  16   LDA $08
82:C36E  16  16   ADC $0000         ; Add the supplied signed displacement to actor Y modulo 65536.
82:C371  16  16   STA $0008,X       ; Write integer event Y.
82:C374  16  16   LDA $05
82:C376  16  16   STA $0005,X       ; Copy integer actor X.
82:C379  16  16   SEP #$20          ; Restore byte accumulator on success.
82:C37B   8  16   SEP #$10          ; Restore byte indexes on both paths.
82:C37D   8   8   RTS
```

### 82:8307

Scan the 16 type 2 records.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30          ; Set M16 and X16.
82:8309  16  16   LDX #$1D08        ; First candidate $1D08.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B      ; Zero leading word selects the shared success return.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by 16 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; End $1E08 is exclusive.
82:831C  16  16   SEP #$20          ; Switch to byte accumulator on failure.
82:831E   8  16   LDA #$01          ; Return one with Z clear.
82:8320   8  16   RTL
```

### 80:D293

The effect loop precedes the event loop on the frame path.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Use the normal small-effect walk if $1F17 is zero.
80:D298   8   8   JSR $D380         ; Otherwise run the restricted small-effect walk.
80:D29B   8   8   BRA $80:D2A0      ; Both paths converge at the type 2 selector.
```

### 80:D29D

Select normal versus restricted type 2 visits.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Normal effect walk completes before the event walk starts.
80:D2A0   8   8   LDX $1F18
80:D2A3   8   8   BEQ $80:D2AA      ; When $1F18 is zero use the normal type 2 loop.
80:D2A5   8   8   JSR $D3D2         ; Nonzero selects the restricted loop.
80:D2A8   8   8   BRA $80:D2AD      ; Bypass the normal loop on this path.
```

### 80:D2AA

Normal event loop call.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Process all active low bytes including a newly created value of one.
```

### 80:D36B

Normal small-effect family dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the newly written family once the slot is visited.
80:D36D   8   8   ASL A             ; Double $20 to the word offset $40.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The bank $80 directory starts at $F3CF.
```

### 80:F4EB

Small-effect $20 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F4EB   8   8   JSL $82F4E0       ; Long call with D pointing to the effect, no longer the event.
80:F4EF   8   8   RTS
```

### 82:F4E0

Effect state is an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
82:F4E0   8   8   LDX $01
82:F4E2   8   8   JMP ($F4E5,X)     ; Three words at $F4E5 select birth, continued motion and release.
```

### 82:F4EB

Effect birth falls through into its first movement step.

```asm
; Source    M   X   Instruction       Interpretation
82:F4EB   8   8   LDA #$02
82:F4ED   8   8   STA $01           ; Select state two.
82:F4EF   8   8   STZ $12           ; Clear +$12.
82:F4F1   8   8   LDA $7F8238
82:F4F5   8   8   STA $18           ; Copy the resource field from $7F8238.
82:F4F7   8   8   LDA $7F8338
82:F4FB   8   8   STA $11           ; Copy flags from $7F8338.
82:F4FD   8   8   REP #$20          ; Use a word accumulator and keep byte indexes.
82:F4FF  16   8   JSL $849086       ; First effect-local random draw, separate from event placement.
82:F503  16   8   AND #$0006        ; Use the even byte offsets 0, 2, 4 or 6.
82:F506  16   8   TAX
82:F507  16   8   LDA $DE8B,X       ; With DBR $86 the signed horizontal words are +96, -64, +128, -128 at $86:DE8B.
82:F50A  16   8   STA $1A           ; Store the horizontal velocity in 1/256 pixel units.
82:F50C  16   8   JSL $849086       ; Make another draw for the vertical word.
82:F510  16   8   AND #$0006
82:F513  16   8   TAX
82:F514  16   8   LDA $DE93,X       ; With DBR $86 the four initial upward velocities are +128, +80, +160, +192 at $86:DE93.
82:F517  16   8   STA $1C           ; Store signed upward speed.
82:F519  16   8   SEP #$20          ; Restore byte accumulator.
82:F51B   8   8   LDA #$04
82:F51D   8   8   STA $1E           ; Set downward acceleration to four.
82:F51F   8   8   STZ $1F           ; Clear horizontal acceleration independently.
82:F521   8   8   LDA #$78
82:F523   8   8   STA $10           ; Initialize the effect's own 120-step timer.
82:F525   8   8   LDA #$39
82:F527   8   8   STA $16           ; Set the effect's sequence family.
82:F529   8   8   LDA #$00
82:F52B   8   8   JSL $848F07       ; Initialize the sequence and immediately fall through.
82:F52F   8   8   DEC $10           ; Move on the first child dispatch. In a normal pass this is one call after publication, because small effects run before events.
82:F531   8   8   BNE $82:F537      ; A nonzero remainder keeps state two.
82:F533   8   8   LDA #$04
82:F535   8   8   STA $01           ; At zero select state four without skipping this last movement.
82:F537   8   8   JSL $828174       ; Integrate acceleration and position.
82:F53B   8   8   LDA $0B9C
82:F53E   8   8   LSR A
82:F53F   8   8   BCC $82:F545      ; Skip the position helper on even logic ticks.
82:F541   8   8   JSL $8280B4       ; Run the position helper on odd ticks.
82:F545   8   8   JML $848EEA       ; Advance the sequence and return to the veneer.
```

### 82:F549

Effect release on the visit following timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:F549   8   8   JML $828398       ; Clear the effect record through the same release helper used by the event.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `tools/parity/test_x1_stage01_emitter.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- The X1 runtime coverage inventory marks $14 open and $12 unplaced. No corresponding factory route was established in the inspected exporter, loader or engine. The $12 intro case for game index 2 in MMXCoreLoader.cs is unrelated. The absence of direct X1 rows does not imply that the ROM handler is unreachable.
- The test fixes the current camera at (6272,496), player at (6400,608), seed zero and $1F19=1 for the ordered actor, effect and event passes. It applies the requested room bounds after visit three and uses object-set six metadata. It does not model preceding room streaming or a live input sequence. The first event starts at (6400,752) on t4. Material $0D admits the second at (6400,695) on t280. The events retire at t124 and t400 before a terminal emission can occur.
- Between initialization and the terminal decrement only 119 calls can emit. With $0B9C=t mod 256, successes occur every eight calls on t8..120 and t288..392. The earlier head-only test aligns the event starts to clocks 2 and 278, giving one more eligible second-wave call. A full event pool loses the head request. A full effect pool consumes the eligible timer decrement without drawing and waits for the next eligible clock. Restricting the event sweep omits an ordinary positive activity byte.
- Effects first move on the visit after publication and finish after 120 moves, releasing on the following visit. With the fixed camera the first odd-visit submission flags are zero in wave one and $81 in wave two. These flags describe CPU queue admission. The second wave reuses the first fourteen slots and keeps fractional Y=112 from wave one. The integer copy therefore starts the next move 112 subpixels below the clean-slot prediction. The next release leaves 224. The controlled seed $1234 separately demonstrates distinct child offsets four and six. No verbatim 16-byte copy of the two complete arrays was found in X2 or X3 by test_x1_anglerge.
