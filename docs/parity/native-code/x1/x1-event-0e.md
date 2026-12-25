# X1 — Intro carrier request, checkpoint and enemy reservation

X1 USA 1.0 (SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1). The sole packaged type 2 selector $0E is stage 00, source row 87 at (6848,384), parameter zero, match zero, flags four. The handler uses neither those coordinates nor the parameter as its threshold. At integer player X >= 7008 it requests horizontal camera limits 6976..7424, stores checkpoint 2 and advances the local phase. It always returns at that point. A later eligible visit needs camera X >= 6880 and a free enemy record. Failure retains the event for another visit. Success activates enemy $1A and retires the event without copying location or parameter. The enemy pass precedes this event pass, so the regular enemy dispatch cannot run the new carrier earlier in that same pass. The USA Rev 1 Intro evidence uses different code addresses. All code and data addresses below were checked against USA 1.0.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event D=$1D08 + $10 * i, 0 <= i < 16 | +$00 | 1 | Active byte. Nonzero for normal dispatch and bit 7 set for restricted dispatch. Cleared by the low half of a word store on success. | `80:D3B9`, `80:D3DA`, `82:839A` |
| Event D=$1D08 + $10 * i, 0 <= i < 16 | +$01 | 1 | Phase tested as a byte. Zero waits for player X. Every nonzero value waits for camera X and allocation. The transition uses a 16-bit increment into +$02 without a carry. | `82:FB2F`, `82:FB4E`, `82:839A` |
| Event D=$1D08 + $10 * i, 0 <= i < 16 | +$02 | 2 | The first byte is preserved by the high half of INC at +$01. Both bytes clear on retirement. | `82:FB4E`, `82:839C` |
| Event D=$1D08 + $10 * i, 0 <= i < 16 | +$0A | 1 | Type 2 ID $0E. Both paths double this value to index the event table. Retirement leaves this byte untouched. | `80:D3BD`, `80:D3DE` |
| Event D=$1D08 + $10 * i, 0 <= i < 16 | +$0E | 2 | Trailing word reset on event retirement. Its previous value is not examined by this handler. | `82:839E` |
| Enemy record X=$0E68 + $40 * i, 0 <= i < 15 | +$00 | 2 | Availability test uses a zero word. The claim increments only the low byte, leaving the initial high byte zero. | `82:8326`, `82:FB61` |
| Enemy record X=$0E68 + $40 * i, 0 <= i < 15 | +$0A | 1 | The event installs enemy ID $1A in the allocated record, subsequently indexed by the enemy dispatcher. | `82:FB66`, `80:D556` |
| Low WRAM | $0BAD | 2 | Integer player X in pixels, read unsigned at the first gate. | `82:FB35`, `82:FB38` |
| Low WRAM | $1E4D | 2 | Current integer camera left, compared unsigned with 6880 in the second phase. | `82:FB53`, `82:FB56`, `80:E61F` |
| Low WRAM | $1E5E | 2 | Requested minimum camera left in pixels. Set to 6976. | `82:FB40` |
| Low WRAM | $1E60 | 2 | Requested maximum camera left in pixels. Set to 7424. | `82:FB46` |
| Low WRAM | $1F81 | 1 | Checkpoint byte overwritten with two at the gate. The later checkpoint lookup masks away the adjacent byte. | `82:FB4B`, `80:E6A6`, `80:E6A9` |
| Low WRAM | $1F18 | 1 | Zero selects the ordinary type 2 scan and nonzero selects its restricted variant. | `80:D2A0`, `80:D2A3` |
| Low WRAM | $1F15 | 1 | Separate update selector for the enemy bank. | `80:D267`, `80:D26A` |
| DB=$86, checkpoint directory $A780 | +$001E | 2 | Relative word for stage zero, checkpoint two. Its $00AC offset resolves to record $86:A82C by adding the same table base. | `80:E6B8`, `80:E6BC`, `80:E6C0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | The 35-word event table starts at $80:F5B0. Selector $0E indexes byte offset $1C. The restricted JSR at $80:D3E2 uses this same word. |
| `80:F63D` | `2F FB 82` | encoded | `82:FB2F` | `80:F63C` | Three-byte operand of the event veneer JSL. |
| `82:FB5C` | `21 83 82` | encoded | `82:8321` | `82:FB5B` | Reserve by scanning the enemy records for a free leading word. |
| `82:FB6A` | `98 83 82` | encoded | `82:8398` | `82:FB69` | Tail transfer to the three-word event cleanup on success only. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 scan. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 scan. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted enemy scan. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemy scan. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Ordinary enemy dispatch with prior-position copies. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Restricted enemy dispatch bypasses the position copies. |
| `80:F927` | `49 FA` | `80` | `80:FA49` | `80:D55A` | The bank $80 enemy directory at $F8F3 uses two bytes per ID. Enemy $1A selects this word at offset $34. |
| `80:FA4A` | `A4 93 88` | encoded | `88:93A4` | `80:FA49` | Long transfer from enemy $1A veneer to the carrier controller. |
| `80:E618` | `A4 E6` | `80` | `80:E6A4` | `80:E617` | Call the separate checkpoint record lookup. |
| `80:E6B9` | `80 A7` | `86` | `86:A780` | `80:E6B8` | DB-relative base operand for the stage directory, indexed by twice the stage number. |
| `80:E6C1` | `80 A7` | `86` | `86:A780` | `80:E6C0` | The second indexed read uses the same base and adds the selected stage offset and twice the checkpoint number. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2A0

Choose the type 2 scan after the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the type 2 update selector in byte X.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero chooses the ordinary nonzero-occupancy scan.
80:D2A5   8   8   JSR $D3D2         ; Nonzero chooses only slots whose leading byte has bit 7 set.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the alternate call and join the next subsystem.
```

### 80:D2AA

Call the ordinary event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Visit occupied slots in increasing address order.
```

### 80:D3B1

Ordinary scan of sixteen direct-page records.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Set the initial direct page from a 16-bit literal.
80:D3B6  16   8   TCD               ; TCD also receives the next record address on the loop back edge.
80:D3B7  16   8   SEP #$30          ; Reestablish byte A and indexes before inspecting each record.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip an inactive record without touching its stale selector.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the selector in byte A to index a program-bank word table.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; For selector $0E, X=$1C and $80:F5CC points to $80:F63C. No local bounds check precedes this indirect JSR.
80:D3C4   8   8   REP #$21          ; The incoming widths shown fit an empty slot. Handlers may return with other widths. REP widens A and clears carry before reading D.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step by 16 bytes independently of the handler return value.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Stop before $1E08. The final record starts at $1DF8.
80:D3CF  16   8   SEP #$30          ; Normalize both widths for the scheduler.
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted scan of the same records and selector table.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same $1D08 base.
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30          ; Force byte registers before testing the leading byte.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Only a negative leading byte is dispatched.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; Double the one-byte selector.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The indirect call uses the same bank $80 directory.
80:D3E5   8   8   REP #$21          ; Reset carry and widen A regardless of the returned mode.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Use the same stride and exclusive upper bound.
80:D3F0  16   8   SEP #$30          ; Normalize A and indexes before return.
80:D3F2   8   8   RTS
```

### 80:F63C

Enter the carrier event through its type 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F63C   8   8   JSL $82FB2F       ; Long call from the bank $80 word-table target. The dispatcher has forced M=8 and X=8. D is the current event, not the player.
```

### 80:F640

Return from the veneer to the selected scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F640  16   8   RTS               ; RTS has no width-dependent operand. The phase-zero route shown returns M=16 and X=8. The camera and allocation routes return M=8 and X=16. Both scans normalize the widths before reading the next slot.
```

### 82:FB2F

Wait for the player, publish the request once and stop this visit.

```asm
; Source    M   X   Instruction       Interpretation
82:FB2F   8   8   LDX $01           ; Read the one-byte phase from the event slot with byte X.
82:FB31   8   8   BNE $82:FB51      ; Any nonzero phase goes straight to the camera gate. The player threshold is never retested there.
82:FB33   8   8   REP #$20          ; Widen only A. X remains eight bits for the checkpoint store.
82:FB35  16   8   LDA $0BAD         ; Read integer player X at $0BA8 + 5, excluding its fractional byte.
82:FB38  16   8   CMP #$1B60
82:FB3B  16   8   BCC $82:FB50      ; Unsigned X below $1B60 leaves all event and request fields unchanged. Equality qualifies.
82:FB3D  16   8   LDA #$1B40
82:FB40  16   8   STA $1E5E         ; Request minimum camera left $1B40, decimal 6976. This does not set the current camera position.
82:FB43  16   8   LDA #$1D00
82:FB46  16   8   STA $1E60         ; Request maximum camera left $1D00, decimal 7424.
82:FB49  16   8   LDX #$02
82:FB4B  16   8   STX $1F81         ; Write one byte, checkpoint $02. There is no comparison with the prior checkpoint.
82:FB4E  16   8   INC $01           ; INC uses M=16, so the write spans +$01 and +$02. The tested low byte is zero, so it becomes one without carrying into the adjacent byte.
82:FB50  16   8   RTL               ; Return even when the camera already qualifies. The later failed gates branch to this same width-independent RTL with M=8 and X=16.
```

### 82:FB51

Wait for the camera and an available carrier slot.

```asm
; Source    M   X   Instruction       Interpretation
82:FB51   8   8   REP #$10          ; This branch left the entry before REP #$20. Widen only indexes and keep A eight bits.
82:FB53   8  16   LDX $1E4D         ; Read the current integer camera left, distinct from both requested limits.
82:FB56   8  16   CPX #$1AE0
82:FB59   8  16   BCC $82:FB50      ; Unsigned left below $1AE0, decimal 6880, returns with the event still active.
82:FB5B   8  16   JSL $828321       ; Search the separate 64-byte enemy bank. The allocator returns byte A and 16-bit X.
82:FB5F   8  16   BNE $82:FB50      ; Nonzero result leaves the event in its current phase and retries on a later eligible dispatch.
82:FB61   8  16   INC $0000,X       ; Success left X at a slot whose leading word is zero. Increment its first byte to one. D still points to the event.
82:FB64   8  16   LDA #$1A
82:FB66   8  16   STA $000A,X       ; Set the enemy selector to $1A. This branch writes no enemy coordinates, parameter or back pointer.
82:FB69   8  16   JML $828398       ; Tail-call the event cleanup. Its RTL returns to the veneer without another call frame.
```

### 82:8321

Scan the enemy bank by first free word, returning a failure byte on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8  16   REP #$30          ; Use 16-bit A and indexes to test occupancy and calculate slot addresses.
82:8323  16  16   LDX #$0E68        ; Begin with X=$0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero leading word qualifies. A zero first byte alone does not guarantee allocation.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Continue while X is below $1228. There are 15 candidates, ending at $11E8.
82:8336  16  16   SEP #$20          ; Narrow A only.
82:8338   8  16   LDA #$01          ; Return A=1 and Z clear for the caller BNE.
82:833A   8  16   RTL
```

### 82:833B

Report a free slot without occupying it.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X remains 16 bits and points at the free record. The caller performs the claim.
82:833D   8  16   RTL
```

### 82:8398

Retire only the event direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20          ; Use word stores for the three clears.
82:839A  16  16   STZ $00           ; Clear +$00 and +$01, disabling future dispatch and resetting the phase.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. The middle bytes +$04 through +$0D, including the selector, are left alone.
82:83A0  16  16   SEP #$20          ; Narrow A and retain 16-bit X.
82:83A2   8  16   RTL               ; Return directly to the RTS at $80:F640.
```

### 80:D267

Select the enemy update path earlier in the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Read the separate enemy update selector.
80:D26A   8   8   BEQ $80:D271      ; Zero calls the ordinary enemy pass at $80:D271.
80:D26C   8   8   JSR $D51D         ; Nonzero calls the restricted pass. The newly allocated positive byte $01 cannot by itself qualify for its negative-byte dispatch.
80:D26F   8   8   BRA $80:D274      ; Both enemy paths rejoin at $80:D274 before the type 2 scan.
```

### 80:D271

Call the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; This pass runs before the branch at $80:D2A0 in the reviewed scheduler.
```

### 80:D500

Visit the same bank searched by the event allocator.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at the first enemy record.
80:D505  16   8   TCD               ; Install its direct page.
80:D506  16   8   SEP #$30          ; Force 8-bit A and indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip a zero leading byte.
80:D50C   8   8   JSR $D546         ; A positive occupancy byte also receives normal dispatch.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Use the same $40-byte stride as the allocator.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Terminate at $1228 exclusive.
80:D51A  16   8   SEP #$30          ; Return to the scheduler in byte mode.
80:D51C   8   8   RTS
```

### 80:D51D

Restricted enemy path checks bit 7 before dispatching an actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Use the same starting address.
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip vacant slots.
80:D529   8   8   BPL $80:D530      ; A positive occupancy byte takes the alternate branch to $80:D530 instead of the actor dispatcher.
80:D52B   8   8   JSR $D550         ; Negative occupancy reaches the selector dispatch directly.
80:D52E   8   8   BRA $80:D538      ; Resume the restricted loop increment.
```

### 80:D546

Resolve the new enemy selector on a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05           ; Copy the integer position words into the prior-position fields on ordinary dispatch.
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20          ; The restricted dispatch enters here. Select byte A.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of enemy +$0E.
80:D556   8   8   LDA $0A           ; Read +$0A of the enemy, now $1A.
80:D558   8   8   ASL A             ; Twice $1A is byte offset $34.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the distinct enemy table at $80:F8F3. Its word at $80:F927 selects $80:FA49.
```

### 80:FA49

Follow the enemy $1A veneer to its own controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FA49   8   8   JSL $8893A4       ; The first carrier instruction is reached through a separate long call to $88:93A4 on USA 1.0. Event $0E never calls this controller directly.
```

### 80:E60D

A separate checkpoint load uses the saved selector later.

```asm
; Source    M   X   Instruction       Interpretation
80:E60D   8   8   PHP               ; Save flags. The following SEP and REP establish the widths for the lookup.
80:E60E   8   8   SEP #$20
80:E610   8   8   REP #$10          ; Enable 16-bit X and Y.
80:E612   8  16   LDA #$02
80:E614   8  16   STA $1E89         ; Write the loader control byte before the lookup.
80:E617   8  16   JSR $E6A4         ; Resolve the checkpoint record index. This is a consumer of $1F81, not a direct call from the carrier.
80:E61A   8  16   REP #$20
80:E61C  16  16   LDA $A787,X       ; Read the camera X word seven bytes into the selected record.
80:E61F  16  16   STA $1E4D         ; Publish it as current camera X during checkpoint loading.
```

### 80:E6A4

Convert stage and checkpoint bytes to a record offset in DB=$86.

```asm
; Source    M   X   Instruction       Interpretation
80:E6A4   8  16   REP #$20          ; Use 16-bit A. The caller already enabled 16-bit indexes.
80:E6A6  16  16   LDA $1F81
80:E6A9  16  16   AND #$00FF        ; Keep only the checkpoint byte from the word at $1F81.
80:E6AC  16  16   ASL A
80:E6AD  16  16   STA $0000         ; Save twice the checkpoint number, four for checkpoint two.
80:E6B0  16  16   LDA $1F7A
80:E6B3  16  16   AND #$00FF        ; Mask the stage at $1F7A to one byte.
80:E6B6  16  16   ASL A             ; Double it for a word offset into the stage directory.
80:E6B7  16  16   TAX
80:E6B8  16  16   LDA $A780,X       ; For stage zero read relative offset $001A at $86:A780.
80:E6BB  16  16   CLC
80:E6BC  16  16   ADC $0000         ; Add the checkpoint byte offset to get $001E. No local range check is performed.
80:E6BF  16  16   TAX
80:E6C0  16  16   LDA $A780,X       ; Read $00AC from $86:A79E for stage zero and checkpoint two.
80:E6C3  16  16   TAX               ; Return the record offset in X, relative to $86:A780. The example resolves to $86:A82C.
80:E6C4  16  16   SEP #$20          ; Narrow A and leave X 16 bits.
80:E6C6   8  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/x1-intro/event-reservations.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`

## Open questions

- Static evidence only. The Intro capture in event-reservations.md identifies USA Rev 1 at $80:F626 and $82:FB36. Its movie frames and observed event slot are not timings or fixed slot identities for the checked USA 1.0 image.
- The package row and dispatcher establish the route once admitted. The scanner window, allocation of that placement, changes to the restricted-update flags and exact first eligible update were not replayed. The child controller beyond $88:93A4 is out of scope.
- The exporter maps the stage 00 selector to logic_road_attacker_carrier. RoadAttackerCarrier.OnThink uses separate activation and startup returns, waits for camera left 6880 and reserves a 15-slot enemy pool when original slots are enabled. Without that option it can advance without a native reservation. Its camera right edge 7680 corresponds to the requested maximum left 7424 plus a 256-pixel viewport. The strict profile can defer publishing the camera bounds.
- The reviewed managed activation branch does not visibly assign checkpoint 2. Whether another subsystem mirrors that byte at the same time is unresolved. The selector lookup below illustrates a later use if stage and checkpoint remain 0 and 2. The event does not itself reload the checkpoint or call that lookup.
