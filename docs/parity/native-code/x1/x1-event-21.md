# X1 — Power plant lighting across two corridors

Static X1 USA 1.0 review, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Stage $06 places event $21 twice. Parameter one yields to another matching event, while parameter zero bypasses the duplicate check. Either surviving marker controls both outer intervals using player X. Effect $3A runs earlier in the scheduler, so a new allocation waits for a subsequent eligible pass. The effect uses its own narrower range, latched from one of four word pairs. A rising ramp publishes through 22 or 30 before clamping its counter to 23 or 31. A zero-health update selects a separate fade after the current state executes. The normal dispatcher establishes M8 and X8. Local width changes widen slot pointers, positions and table reads. The stream at $85:94D4 contains 95 entries in 72 columns before the repeated-column terminator. Records 2 and 45 map to the two packaged light markers. The duplicate exit skips the placement rearm entry.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page | +$00 | 1 | Active byte. Ordinary dispatch accepts any nonzero value. Restricted dispatch requires bit 7. Duplicate removal clears this byte and the next. | `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 event direct page | +$02 | 2 | Saved small-effect base address. Both starts clear it before allocation. A successful start stores the 16-bit X index. Conditional cleanup does not reset it. This is an address, with no generation check. | `87:FE07`, `87:FE09`, `87:FEA7`, `87:FED0`, `87:FE3F`, `87:FE61` |
| Type 2 event direct page | +$0A | 1 | Event ID $21 doubles as a scan key. It temporarily becomes $3A while scanning effects. | `80:D3BD`, `87:FDDB`, `87:FDE3`, `84:A24C` |
| Type 2 event direct page | +$0B | 1 | Placement parameter. One runs the duplicate test. Zero bypasses it. The parameter does not select a corridor. | `87:FDC7`, `87:FDC9` |
| Type 2 event direct page | +$0E | 1 | Boolean indicating a matching type anywhere in the effect pool at scan time. A successful conditional release forces it to zero. A successful launch leaves it zero until the next scan. | `87:FDEB`, `87:FDF0`, `87:FE03`, `87:FE27`, `87:FE4D`, `87:FE71` |
| Low RAM | $0000 | 62 | Scratch region for 16-bit slot addresses, indexed by a byte count. The 31-effect case can reach $003D. The helpers also write D at $002C, so a long list can overlap that scratch word. The controller only tests the byte count in Y. | `84:A21E`, `84:A222`, `84:A253`, `84:A257` |
| Low RAM | $0BAD | 2 | Integer player X in pixels for outer activation and inner intensity control. BMI and BPL use bit 15 of a 16-bit subtraction result. | `87:FDF4`, `87:FE18`, `87:F69F`, `87:F747` |
| Low RAM | $0BCF | 1 | Low seven bits of player health. Zero selects the fade state after the current effect handler completes. | `87:F604`, `87:F607`, `87:F60D` |
| Low RAM | $1F90 | 1 | Bit 6 selects the outage thresholds at initialization. Each completed ramp tests it again when deciding which state to enter. | `87:F66C`, `87:F6DD`, `87:F714` |
| Low RAM | $1928 | 992 | 31 small-effect slots of $20 bytes each. The first zero leading word is available. Allocation and scanning use both leading bytes, while the update pass checks the active byte. | `82:82D5`, `82:82D8`, `82:82DF`, `84:A242`, `80:D363` |
| Low RAM | $1D08 | 256 | 16 type 2 slots of $10 bytes each. The duplicate scan compares ID only, excludes D and stops before $1E08. | `80:D3B3`, `84:A20A`, `84:A225`, `84:A22E`, `84:A232` |
| Low RAM | $00CB | 3 | Three one-byte channel subtraction shadows. Ramps usually change the three together on alternate eligible state calls. The health-zero state uses consecutive calls. | `87:F64F`, `87:F6F4`, `87:F72F`, `87:F78D` |
| Effect $3A direct page | +$01 | 1 | Even state offset. Zero initializes, two checks the powered interval, four increases the counter, six decreases it, eight checks the outage hold and ten fades on health loss. | `87:F5FF`, `87:F65A`, `87:F6B5`, `87:F6C2`, `87:F680`, `87:F60D` |
| Effect $3A direct page | +$02 | 2 | Two independent bytes, maximum then minimum. Powered defaults are 23 and 0. Outage uses 31 and 15 with a temporary minimum of zero on exit. | `87:F666`, `87:F66A`, `87:F678`, `87:F67C`, `87:F776` |
| Effect $3A direct page | +$05 | 2 | Integer effect X set to 325 or 3584. The preceding fractional byte is outside these writes. | `87:FE9D`, `87:FEC6` |
| Effect $3A direct page | +$08 | 2 | Integer effect Y set to 1015 or 937. The preceding fractional byte is outside these writes. | `87:FEA3`, `87:FECC` |
| Effect $3A direct page | +$0A | 1 | Effect type $3A. It is used for the presence scan, the two conditional releases and the effect dispatch. | `87:FE90`, `87:FEB9`, `87:FE41`, `87:FE63`, `80:D36B` |
| Effect $3A direct page | +$0B | 1 | Variant offset zero or four. With bit 6 of $1F90 set, initialization adds eight for the threshold pair. | `87:FE95`, `87:FEBE`, `87:F671`, `87:F686` |
| Effect $3A direct page | +$10 | 1 | A nonzero value bypasses the outage hold. Initialization increments the old byte. Beginning a rise clears it and leaving the interval sets it to one. | `87:F662`, `87:F73D`, `87:F76B`, `87:F774` |
| Effect $3A direct page | +$12 | 1 | Upper-limit latch. Set when rising reaches the maximum and cleared on the step below the minimum. | `87:F660`, `87:F6D7`, `87:F70E`, `87:F763` |
| Effect $3A direct page | +$1A | 4 | Two consecutive little-endian X words copied from the range table. The left bound is inclusive and the right bound exclusive for stage coordinates. | `87:F691`, `87:F698`, `87:F6A2`, `87:F6A9`, `87:F74A`, `87:F751` |
| Effect $3A direct page | +$1E | 1 | Byte countdown in eligible effect calls. A reload of two separates ramp steps. A reload of 96 controls the hold when the bypass is clear. | `87:F684`, `87:F6C6`, `87:F6C9`, `87:F702`, `87:F741` |
| Effect $3A direct page | +$1F | 1 | Internal intensity counter. Reaching the maximum clamps this byte without updating the channel shadows on that step. | `87:F65C`, `87:F6CD`, `87:F6DB`, `87:F706`, `87:F789` |
| ROM data bank $86 | $E40A | 16 | Four consecutive threshold records of four bytes each. In byte-offset order $00, $04, $08, $0C they contain [1256,2561), [6199,6912), [515,2561) and [3743,6912). The two event-created variants keep the indexed reads within these records. | `87:F68E`, `87:F695` |
| Type 2 event direct page | +$0C | 2 | Address of a five-byte placement in bank $7E. The duplicate exit leaves the placement's claim untouched. A separate retirement entry rearms it. | `80:DDA7`, `82:838B`, `82:8394`, `87:FDD5` |
| Stage $06 event ROM | $85:94E4 | 7 | Zero-based record 2 in column $09. The parameter-zero light is at (304,895). It expands to $7E:FA0C. | `80:DD45`, `80:DD8A`, `80:DD90` |
| Stage $06 event ROM | $85:9631 | 7 | Zero-based record 45 in column $70. The parameter-one fallback is at (3598,939). It expands to $7E:FAE3. | `80:DD45`, `80:DD8A`, `80:DD90` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5F2` | `9B F6` | `80` | `80:F69B` | `80:D3C1` | Event $21 uses the program-bank word at $80:F5B0 + 2 times $21 on either eligible sweep. |
| `80:F69C` | `C7 FD 87` | encoded | `87:FDC7` | `80:F69B` | Three-byte destination of the event $21 trampoline. |
| `87:FDCE` | `05 A2 84` | encoded | `84:A205` | `87:FDCD` | Type 2 duplicate search using the current event ID. |
| `87:FDD6` | `98 83 82` | encoded | `82:8398` | `87:FDD5` | Tail call that clears the current type 2 slot. |
| `87:FDDE` | `3A A2 84` | encoded | `84:A23A` | `87:FDDD` | Occupancy scan of the separate effect pool using temporary type $3A. |
| `87:FE0C` | `83 FE` | `87` | `87:FE83` | `87:FE0B` | First variant allocation. |
| `87:FE14` | `3D FE` | `87` | `87:FE3D` | `87:FE13` | Variant zero cleanup outside the first interval. |
| `87:FE30` | `AC FE` | `87` | `87:FEAC` | `87:FE2F` | Second variant allocation. |
| `87:FE38` | `5F FE` | `87` | `87:FE5F` | `87:FE37` | Variant four cleanup outside both intervals. |
| `87:FE86` | `D3 82 82` | encoded | `82:82D3` | `87:FE85` | Allocate for the first interval. |
| `87:FEAF` | `D3 82 82` | encoded | `82:82D3` | `87:FEAE` | Allocate for the second interval. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted small-effect sweep. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small-effect sweep. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted type 2 sweep. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary type 2 sweep. |
| `80:F443` | `6D F5` | `80` | `80:F56D` | `80:D36F` | The $3A effect uses a bank-$80 program pointer at $F3CF + $74. |
| `80:F56E` | `FF F5 87` | encoded | `87:F5FF` | `80:F56D` | Long destination of the lighting effect's stub. |
| `87:F610` | `1C F6` | `87` | `87:F61C` | `87:F601` | Initialize at byte offset $00 in the effect state table. |
| `87:F612` | `9D F6` | `87` | `87:F69D` | `87:F601` | Check powered range at byte offset $02 in the effect state table. |
| `87:F614` | `C9 F6` | `87` | `87:F6C9` | `87:F601` | Increase subtraction at byte offset $04 in the effect state table. |
| `87:F616` | `02 F7` | `87` | `87:F702` | `87:F601` | Decrease subtraction at byte offset $06 in the effect state table. |
| `87:F618` | `3D F7` | `87` | `87:F73D` | `87:F601` | Check outage range and hold at byte offset $08 in the effect state table. |
| `87:F61A` | `85 F7` | `87` | `87:F785` | `87:F601` | Fade after player health reaches zero at byte offset $0A in the effect state table. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Select an allocator by the placement's type nibble. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Type 2 allocator entry at offset four of the bank-$82 address table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Normal type 2 dispatch in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; The first type 2 slot begins at $1D08.
80:D3B6  16   8   TCD               ; Assign the current slot to D.
80:D3B7  16   8   SEP #$30          ; Set M8 and X8 before each active-byte and type read.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; An empty slot skips the call.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double the current event ID in an eight-bit accumulator.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; For $21, byte offset $42 selects the little-endian word at $80:F5F2.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Advance by $10 bytes per slot.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; The exclusive bound $1E08 gives sixteen records.
80:D3CF  16   8   SEP #$30          ; Restore both byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted pass tests the slot's active sign bit.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Start at the same $1D08 base.
80:D3D7  16   8   TCD               ; Make each record the direct page.
80:D3D8  16   8   SEP #$30          ; Restore byte widths for this slot.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; Skip active bytes $00 through $7F. Only bit 7 set reaches the type table.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A             ; The same byte doubling selects the program-bank word.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Eligible ID $21 slots call the same stub.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Advance by $10.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Stop before $1E08.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F69B

Event $21 bank-switching stub.

```asm
; Source    M   X   Instruction       Interpretation
80:F69B   8   8   JSL $87FDC7       ; JSL carries M8, X8 and D pointing to this type 2 slot into the bank-$87 handler.
80:F69F   8   8   RTS               ; Return to the type 2 sweep after the handler's RTL.
```

### 87:FDC7

Only parameter 1 yields to an existing event of the same type.

```asm
; Source    M   X   Instruction       Interpretation
87:FDC7   8   8   LDA $0B           ; Read the event parameter byte from the current slot.
87:FDC9   8   8   CMP #$01
87:FDCB   8   8   BNE $87:FDD9      ; Every value other than one bypasses duplicate suppression.
87:FDCD   8   8   JSL $84A205       ; Count other occupied type 2 slots with ID $21. The other slot's parameter is not tested.
87:FDD1   8   8   CPY #$00          ; Y returns twice the number of matches, in byte mode.
87:FDD3   8   8   BEQ $87:FDD9      ; Zero means this event continues.
87:FDD5   8   8   JML $828398       ; With another matching event, clear this event and return without first cleaning up a stored effect.
```

### 87:FDD9

Look for any occupied $3A effect before reading the player position.

```asm
; Source    M   X   Instruction       Interpretation
87:FDD9   8   8   LDA #$3A
87:FDDB   8   8   STA $0A           ; Temporarily use $3A as this event's +$0A scan key.
87:FDDD   8   8   JSL $84A23A       ; Scan the separate $1928 pool by type. There is no effect variant or owner check.
87:FDE1   8   8   LDA #$21
87:FDE3   8   8   STA $0A           ; Restore event ID $21 before testing the count.
87:FDE5   8   8   CPY #$00
87:FDE7   8   8   BEQ $87:FDF0      ; No matches clears the local presence byte.
87:FDE9   8   8   LDA #$01
87:FDEB   8   8   STA $0E           ; One or more matches set +$0E to one.
87:FDED   8   8   JMP $FDF2         ; Proceed directly to the player X test.
```

### 87:FDF0

First horizontal interval takes priority.

```asm
; Source    M   X   Instruction       Interpretation
87:FDF0   8   8   STZ $0E           ; Only the no-match branch clears +$0E here.
87:FDF2   8   8   REP #$20          ; Use a 16-bit accumulator for both comparisons.
87:FDF4  16   8   LDA $0BAD         ; Read the player's integer X at $0BAD. There is no event X, player Y or camera comparison in this decision.
87:FDF7  16   8   CMP #$0130
87:FDFA  16   8   BMI $87:FE11      ; A negative result of X minus $0130 skips the first interval.
87:FDFC  16   8   CMP #$0B33
87:FDFF  16   8   BPL $87:FE11      ; A nonnegative result of X minus $0B33 also skips it. In stage coordinates the interval is [304,2867).
87:FE01  16   8   SEP #$20
87:FE03   8   8   LDA $0E
87:FE05   8   8   BNE $87:FE3A      ; If any $3A was seen, return. Even a previously stored second variant is left untouched in this interval.
87:FE07   8   8   STZ $02           ; Clear the saved pointer's low byte.
87:FE09   8   8   STZ $03           ; Clear its high byte before allocation.
87:FE0B   8   8   JSR $FE83         ; Attempt variant zero at integer coordinates (325,1015).
87:FE0E   8   8   JMP $FE3A         ; Exit without running the second cleanup.
```

### 87:FE11

Remove a tracked variant zero before testing the second interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FE11  16   8   SEP #$20          ; Narrow A on either rejected first-interval comparison.
87:FE13   8   8   JSR $FE3D         ; Inspect the saved slot for a type and variant match. A successful clear also resets +$0E.
87:FE16   8   8   REP #$20
87:FE18  16   8   LDA $0BAD         ; Read player X again after the cleanup.
87:FE1B  16   8   CMP #$0D7C
87:FE1E  16   8   BMI $87:FE35      ; A negative X minus $0D7C excludes the second interval.
87:FE20  16   8   CMP #$1BE2
87:FE23  16   8   BPL $87:FE35      ; A nonnegative X minus $1BE2 excludes its upper boundary. In stage coordinates the interval is [3452,7138).
87:FE25  16   8   SEP #$20
87:FE27   8   8   LDA $0E
87:FE29   8   8   BNE $87:FE3A      ; Use the current local presence byte. No second effect-pool count occurs after cleanup.
87:FE2B   8   8   STZ $02           ; Reset the saved pointer's low byte.
87:FE2D   8   8   STZ $03           ; Reset the high byte even if the upcoming allocation fails.
87:FE2F   8   8   JSR $FEAC         ; Attempt variant four at (3584,937).
87:FE32   8   8   JMP $FE3A         ; Skip cleanup of the second variant while inside this interval.
```

### 87:FE35

Outside both intervals attempt the second cleanup, then return.

```asm
; Source    M   X   Instruction       Interpretation
87:FE35  16   8   SEP #$20          ; Both failed second comparisons arrive with M16.
87:FE37   8   8   JSR $FE5F         ; Try to release the tracked variant four after the earlier variant-zero check.
87:FE3A   8   8   SEP #$20          ; Common exit restores byte accumulator mode. In-range returns and the second cleanup both reach this instruction with M8.
87:FE3C   8   8   RTL               ; The normal path leaves the type 2 event alive for a later sweep.
```

### 87:FE3D

Conditional release of the first tracked effect.

```asm
; Source    M   X   Instruction       Interpretation
87:FE3D   8   8   REP #$10
87:FE3F   8  16   LDX $02           ; Load the full address word at event +$02 into X. This code has no zero, occupancy, range or generation check.
87:FE41   8  16   LDA $000A,X
87:FE44   8  16   CMP #$3A
87:FE46   8  16   BNE $87:FE5C      ; Skip the release unless the addressed +$0A still equals $3A.
87:FE48   8  16   LDA $000B,X
87:FE4B   8  16   BNE $87:FE5C      ; The first cleanup requires variant zero at +$0B.
87:FE4D   8  16   STZ $0E           ; Clear this event's +$0E even if another $3A record was counted earlier.
87:FE4F   8  16   REP #$20
87:FE51  16  16   STZ $0000,X       ; Clear the referenced slot's active and primary state bytes together.
87:FE54  16  16   STZ $0002,X       ; Clear its +$02 and +$03.
87:FE57  16  16   STZ $000E,X       ; Clear its +$0E and +$0F. The type and variant survive, as does this event's saved pointer.
87:FE5A  16  16   SEP #$20
87:FE5C   8  16   SEP #$10          ; Narrow X before the return.
87:FE5E   8   8   RTS
```

### 87:FE5F

Conditional release of the second tracked effect.

```asm
; Source    M   X   Instruction       Interpretation
87:FE5F   8   8   REP #$10
87:FE61   8  16   LDX $02           ; Reload the same address word, even following the variant-zero cleanup.
87:FE63   8  16   LDA $000A,X
87:FE66   8  16   CMP #$3A
87:FE68   8  16   BNE $87:FE80      ; Skip a type mismatch.
87:FE6A   8  16   LDA $000B,X
87:FE6D   8  16   CMP #$04
87:FE6F   8  16   BNE $87:FE80      ; Require the variant byte to equal four.
87:FE71   8  16   STZ $0E           ; Clear this event's local presence byte.
87:FE73   8  16   REP #$20
87:FE75  16  16   STZ $0000,X       ; Clear the referenced record's leading word.
87:FE78  16  16   STZ $0002,X       ; Clear its second word.
87:FE7B  16  16   STZ $000E,X       ; Clear its +$0E word. This path does not invalidate the event-side pointer either.
87:FE7E  16  16   SEP #$20
87:FE80   8  16   SEP #$10          ; Restore byte index width.
87:FE82   8   8   RTS
```

### 87:FE83

Request an effect slot for the first interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FE83   8   8   REP #$10
87:FE85   8  16   JSL $8282D3       ; Find the first free effect record. X returns as a 16-bit address and Z records success.
87:FE89   8  16   BNE $87:FEA9      ; Pool exhausted. Return with the event's saved address still zero.
87:FE8B   8  16   INC $0000,X       ; Increment the free slot's low byte to one. Its primary state at +$01 remains zero.
87:FE8E   8  16   LDA #$3A
87:FE90   8  16   STA $000A,X       ; Install type $3A.
87:FE93   8  16   LDA #$00
87:FE95   8  16   STA $000B,X       ; Set variant zero.
87:FE98   8  16   REP #$20
87:FE9A  16  16   LDA #$0145
87:FE9D  16  16   STA $0005,X       ; Write X = $0145 as an integer word.
87:FEA0  16  16   LDA #$03F7
87:FEA3  16  16   STA $0008,X       ; Write Y = $03F7 as an integer word.
87:FEA6  16  16   TXA
87:FEA7  16  16   STA $02           ; Record the effect base at event +$02. This path leaves event +$0E unchanged until a later update.
87:FEA9  16  16   SEP #$30          ; Return with M8 and X8 on success or failure.
87:FEAB   8   8   RTS
```

### 87:FEAC

Request an effect slot for the second interval.

```asm
; Source    M   X   Instruction       Interpretation
87:FEAC   8   8   REP #$10
87:FEAE   8  16   JSL $8282D3       ; Use the same first-free allocator.
87:FEB2   8  16   BNE $87:FED2      ; On failure, keep the zero pointer and return to the event. A later qualifying dispatch can try again.
87:FEB4   8  16   INC $0000,X       ; Activate the allocated record with a byte increment.
87:FEB7   8  16   LDA #$3A
87:FEB9   8  16   STA $000A,X       ; Install type $3A.
87:FEBC   8  16   LDA #$04
87:FEBE   8  16   STA $000B,X       ; Set variant four, a byte offset used by the effect's range table.
87:FEC1   8  16   REP #$20
87:FEC3  16  16   LDA #$0E00
87:FEC6  16  16   STA $0005,X       ; Write X = $0E00.
87:FEC9  16  16   LDA #$03A9
87:FECC  16  16   STA $0008,X       ; Write Y = $03A9.
87:FECF  16  16   TXA
87:FED0  16  16   STA $02           ; Save the 16-bit effect base in the event.
87:FED2  16  16   SEP #$30          ; Restore both byte widths.
87:FED4   8   8   RTS
```

### 82:82D3

Allocate from 31 effect records.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; Use word accumulator and indices to compare both occupancy and slot addresses.
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; The first record with both leading bytes zero takes the common success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop when the next base reaches the exclusive bound $1D08.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; A full pool returns byte A = 1 and Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Allocation success returns X and Z.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z without narrowing X. The two callers branch on Z clear to handle failure.
82:833D   8  16   RTL
```

### 82:8398

Release a duplicate event record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the current event's active byte and state.
82:839C  16   8   STZ $02           ; Discard the saved effect address. This path does not follow it.
82:839E  16   8   STZ $0E           ; Clear the final word in this $10-byte event record.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL               ; Return long to the bank-$80 stub after the tail jump.
```

### 84:A205

Scan type 2 records for another event with the current ID.

```asm
; Source    M   X   Instruction       Interpretation
84:A205   8   8   REP #$30
84:A207  16  16   LDY #$0000        ; Y counts bytes of qualifying 16-bit addresses.
84:A20A  16  16   LDX #$1D08        ; Start at $1D08.
84:A20D  16  16   LDA $0000,X
84:A210  16  16   BEQ $84:A22C      ; Ignore a zero leading word. Occupancy here uses both bytes, unlike the scheduler's active-byte test.
84:A212  16  16   SEP #$20
84:A214   8  16   LDA $000A,X
84:A217   8  16   CMP $0A           ; Compare only the candidate ID to this event's +$0A.
84:A219   8  16   REP #$20
84:A21B  16  16   BNE $84:A22C      ; Reject a different type.
84:A21D  16  16   TXA
84:A21E  16  16   STA $0000,Y       ; Write the base to scratch at $0000 + Y before testing for self.
84:A221  16  16   TDC
84:A222  16  16   STA $002C         ; Save the caller's D in scratch at $002C.
84:A225  16  16   CPX $002C
84:A228  16  16   BEQ $84:A22C      ; A self match leaves Y unchanged.
84:A22A  16  16   INY               ; Two increments count a non-self matching word.
84:A22B  16  16   INY
84:A22C  16  16   TXA
84:A22D  16  16   CLC
84:A22E  16  16   ADC #$0010        ; Use a $10-byte stride.
84:A231  16  16   TAX
84:A232  16  16   CMP #$1E08
84:A235  16  16   BCC $84:A20D      ; The exclusive bound is $1E08. At most fifteen other records count for this caller.
84:A237  16  16   SEP #$30          ; Both widths return to 8 bits. Y remains a byte length.
84:A239   8   8   RTL
```

### 84:A23A

Scan the effect pool using the event's temporary ID.

```asm
; Source    M   X   Instruction       Interpretation
84:A23A   8   8   REP #$30
84:A23C  16  16   LDY #$0000        ; Set the qualifying byte count to zero.
84:A23F  16  16   LDX #$1928        ; First effect slot at $1928.
84:A242  16  16   LDA $0000,X
84:A245  16  16   BEQ $84:A261      ; Skip records with a zero leading word.
84:A247  16  16   SEP #$20
84:A249   8  16   LDA $000A,X
84:A24C   8  16   CMP $0A           ; Compare the candidate type only. Any $3A variant can suppress an allocation.
84:A24E   8  16   REP #$20
84:A250  16  16   BNE $84:A261      ; Other types are skipped.
84:A252  16  16   TXA
84:A253  16  16   STA $0000,Y       ; Stage the matching base in scratch. The event consumes only the count.
84:A256  16  16   TDC
84:A257  16  16   STA $002C         ; Save the current event's direct page for the self comparison.
84:A25A  16  16   CPX $002C
84:A25D  16  16   BEQ $84:A261      ; The event and effect pools are disjoint, so their bases cannot coincide in the reviewed call.
84:A25F  16  16   INY               ; Increase Y by two for each qualifying effect address.
84:A260  16  16   INY
84:A261  16  16   TXA
84:A262  16  16   CLC
84:A263  16  16   ADC #$0020        ; Step by $20 bytes.
84:A266  16  16   TAX
84:A267  16  16   CMP #$1D08
84:A26A  16  16   BCC $84:A242      ; Stop at the exclusive bound $1D08. The largest byte count is $3E.
84:A26C  16  16   SEP #$30          ; Return to M8 and X8.
84:A26E   8   8   RTL
```

### 80:D293

Select the small-effect pass before type 2 events.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the current effect selector after the player and camera services.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the normal scan.
80:D298   8   8   JSR $D380         ; Otherwise restrict the small-effect scan.
80:D29B   8   8   BRA $80:D2A0      ; Both effect passes precede the event selector at $80:D2A0.
```

### 80:D29D

Choose the type 2 pass separately from the effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Run the ordinary small-effect sweep.
80:D2A0   8   8   LDX $1F18         ; Read the separate type 2 selector after finishing the effect sweep.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero permits ordinary event dispatch.
80:D2A5   8   8   JSR $D3D2         ; Otherwise use the sign-bit filter.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary event pass.
```

### 80:D2AA

Ordinary type 2 pass follows effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; A new $3A allocation from this pass cannot reach the earlier effect scan until a later invocation.
```

### 80:D35B

Normal small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Visit the same 31 records used by the type $3A search and allocator.
80:D360  16   8   TCD               ; D now selects an effect record rather than an event record.
80:D361  16   8   SEP #$30          ; Set both widths to eight bits.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty records.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the presentation high bit at +$0E.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the type. Type $3A yields offset $74.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The bank-$80 word at $F443 leads to the lighting effect stub.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Each effect is $20 bytes long.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; End before the first event slot at $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Begin with the same pool base.
80:D385  16   8   TCD               ; Assign D to each candidate.
80:D386  16   8   SEP #$30          ; Use byte accumulator and indices on every iteration.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an inactive slot.
80:D38C   8   8   BPL $80:D39B      ; The newly allocated $3A has active byte one, so it bypasses its handler on this restricted pass.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Negative active bytes have their presentation bit cleared.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Dispatch only these exceptional slots by doubled type.
80:D399   8   8   BRA $80:D3A3      ; Bypass the positive-slot branch.
```

### 80:D39B

Positive effects can request presentation only.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; If bit 7 of the positive slot's +$0E is clear, skip the helper.
80:D39F   8   8   JSL $8280B4       ; Otherwise request presentation without running the light states.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Stop at $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F56D

Small effect $3A stub.

```asm
; Source    M   X   Instruction       Interpretation
80:F56D   8   8   JSL $87F5FF       ; The event-created child reaches its own six-way state machine in bank $87.
80:F571   8   8   RTS               ; Return to the small-effect sweep.
```

### 87:F5FF

Dispatch the lighting effect, then check player health.

```asm
; Source    M   X   Instruction       Interpretation
87:F5FF   8   8   LDX $01           ; Use the current primary state as an unscaled byte offset.
87:F601   8   8   JSR ($F610,X)     ; Six adjacent bank-$87 words precede the initialization routine. The dispatch has no local bound check.
87:F604   8   8   LDA $0BCF
87:F607   8   8   AND #$7F          ; Mask bit 7 from the player's health byte.
87:F609   8   8   BNE $87:F60F      ; A nonzero low seven-bit value preserves the state returned by the handler.
87:F60B   8   8   LDA #$0A
87:F60D   8   8   STA $01           ; Otherwise select offset $0A for the next dispatch. This write occurs after the current update.
87:F60F   8   8   RTL
```

### 87:F61C

Configure the lighting registers and default thresholds.

```asm
; Source    M   X   Instruction       Interpretation
87:F61C   8   8   STZ $00C6         ; Clear the first software window setting and the corresponding PPU register.
87:F61F   8   8   STZ $2123
87:F622   8   8   STZ $00C7
87:F625   8   8   STZ $2124         ; Zero the second window selection as well.
87:F628   8   8   LDA #$A0
87:F62A   8   8   STA $2125         ; Set $2125 to $A0.
87:F62D   8   8   STA $00C8         ; Keep the same byte at $00C8.
87:F630   8   8   STZ $212A         ; Zero $212A and $212B.
87:F633   8   8   STZ $212B
87:F636   8   8   STZ $00C1         ; Clear the software byte at $00C1.
87:F639   8   8   STZ $212E         ; Clear the main and sub screen window mask registers and their software copies.
87:F63C   8   8   STZ $00CE
87:F63F   8   8   STZ $212F
87:F642   8   8   STZ $00CF
87:F645   8   8   LDA #$AF
87:F647   8   8   STA $00CA         ; Store $AF in the color math shadow.
87:F64A   8   8   STA $2131         ; Write $AF to $2131.
87:F64D   8   8   LDA #$00
87:F64F   8   8   STA $00CB         ; Initialize all three channel shadows at $00CB..$00CD to zero.
87:F652   8   8   STA $00CC
87:F655   8   8   STA $00CD
87:F658   8   8   LDA #$02
87:F65A   8   8   STA $01           ; Default to the powered range check on a subsequent dispatch.
87:F65C   8   8   STZ $1F           ; Zero the internal counter.
87:F65E   8   8   STZ $11
87:F660   8   8   STZ $12           ; Clear the upper-limit latch.
87:F662   8   8   INC $10           ; Increment +$10, the outage entry flag. Neither allocation branch explicitly clears this byte.
87:F664   8   8   LDA #$17
87:F666   8   8   STA $02           ; Default maximum is 23.
87:F668   8   8   LDA #$00
87:F66A   8   8   STA $03           ; Default minimum is zero.
87:F66C   8   8   BIT $1F90
87:F66F   8   8   BVS $87:F676      ; BIT transfers bit 6 of $1F90 to V. When set, change the cycle and the inner threshold pair.
87:F671   8   8   LDX $0B           ; Otherwise the variant itself is the byte index, zero or four.
87:F673   8   8   JMP $F68C         ; Load the chosen pair of range words.
```

### 87:F676

Outage initialization selects the next pair of threshold records.

```asm
; Source    M   X   Instruction       Interpretation
87:F676   8   8   LDA #$1F
87:F678   8   8   STA $02           ; Set upper counter limit 31.
87:F67A   8   8   LDA #$0F
87:F67C   8   8   STA $03           ; Set lower counter limit 15.
87:F67E   8   8   LDA #$08
87:F680   8   8   STA $01           ; Select the outage hold and range state at offset eight.
87:F682   8   8   LDA #$60
87:F684   8   8   STA $1E           ; Seed a 96-update hold. A nonzero +$10 can bypass the wait.
87:F686   8   8   LDA $0B
87:F688   8   8   CLC
87:F689   8   8   ADC #$08          ; Add eight to the variant's byte offset. Variants zero and four now select offsets eight and twelve.
87:F68B   8   8   TAX               ; Pass the resulting index to the shared table reader.
```

### 87:F68C

Copy the chosen pair of inner X bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:F68C   8   8   REP #$20
87:F68E  16   8   LDA $E40A,X       ; Read one word using DBR. With the normal $86 data bank the four left edges are 1256, 6199, 515 and 3743.
87:F691  16   8   STA $1A           ; Store the inclusive lower bound.
87:F693  16   8   INX               ; The two increments advance to the right word in the same four-byte record.
87:F694  16   8   INX
87:F695  16   8   LDA $E40A,X       ; Right edges are 2561, 6912, 2561 and 6912 respectively.
87:F698  16   8   STA $1C           ; Store the exclusive upper bound.
87:F69A  16   8   SEP #$20          ; Restore byte accumulator width.
87:F69C   8   8   RTS
```

### 87:F69D

Powered state compares the player against the latched interval.

```asm
; Source    M   X   Instruction       Interpretation
87:F69D   8   8   REP #$20
87:F69F  16   8   LDA $0BAD
87:F6A2  16   8   CMP $1A
87:F6A4  16   8   BMI $87:F6BA      ; BMI tests bit 15 of player X minus the left edge.
87:F6A6  16   8   LDA $0BAD
87:F6A9  16   8   CMP $1C
87:F6AB  16   8   BPL $87:F6BA      ; BPL excludes equality with the right edge and positive results.
87:F6AD  16   8   SEP #$20
87:F6AF   8   8   LDA $12
87:F6B1   8   8   BNE $87:F6C8      ; When already at the upper limit, stay at this state inside the interval.
87:F6B3   8   8   LDA #$04
87:F6B5   8   8   STA $01           ; Otherwise select increasing subtraction at offset four.
87:F6B7   8   8   JMP $F6C4         ; Initialize the two-count delay without writing a new level.
```

### 87:F6BA

Powered state outside the interval.

```asm
; Source    M   X   Instruction       Interpretation
87:F6BA  16   8   SEP #$20
87:F6BC   8   8   LDA $12
87:F6BE   8   8   BEQ $87:F6C8      ; If the upper limit has not been latched, stay in the current state.
87:F6C0   8   8   LDA #$06
87:F6C2   8   8   STA $01           ; Otherwise select decreasing subtraction at offset six.
87:F6C4   8   8   LDA #$02
87:F6C6   8   8   STA $1E           ; Both new ramps start with a two-count delay.
87:F6C8   8   8   RTS
```

### 87:F6C9

Increase the subtraction counter on timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:F6C9   8   8   DEC $1E
87:F6CB   8   8   BNE $87:F701      ; A nonzero decremented timer takes the shared return.
87:F6CD   8   8   INC $1F           ; Increment the internal counter before comparing.
87:F6CF   8   8   LDA $1F
87:F6D1   8   8   CMP $02
87:F6D3   8   8   BMI $87:F6F4      ; Only a result below the maximum writes the channel shadows.
87:F6D5   8   8   LDA #$01
87:F6D7   8   8   STA $12           ; Set the upper-limit latch.
87:F6D9   8   8   LDA $02
87:F6DB   8   8   STA $1F           ; Clamp the internal counter to 23 or 31 without writing that limit to the channels.
87:F6DD   8   8   BIT $1F90
87:F6E0   8   8   BVC $87:F6ED      ; Recheck the current bit 6 of $1F90. Clear returns to the powered test.
87:F6E2   8   8   LDA #$08
87:F6E4   8   8   STA $01           ; Set selects the outage hold.
87:F6E6   8   8   LDA #$60
87:F6E8   8   8   STA $1E           ; Reload the hold with 96.
87:F6EA   8   8   JMP $F701         ; Skip the channel writes. From zero the largest values written on the way up are 22 and 30.
```

### 87:F6ED

Powered upper endpoint.

```asm
; Source    M   X   Instruction       Interpretation
87:F6ED   8   8   LDA #$02
87:F6EF   8   8   STA $01           ; Set offset two for another inner range test.
87:F6F1   8   8   JMP $F701         ; Return without writing a new channel value.
```

### 87:F6F4

Publish an increasing intermediate step.

```asm
; Source    M   X   Instruction       Interpretation
87:F6F4   8   8   STA $00CB         ; Write the same subtraction to the three channel shadows.
87:F6F7   8   8   STA $00CC
87:F6FA   8   8   STA $00CD         ; This is the third of the three writes.
87:F6FD   8   8   LDA #$02
87:F6FF   8   8   STA $1E           ; Reload the timer to two.
87:F701   8   8   RTS               ; Return to the player health check.
```

### 87:F702

Decrease the counter, publishing through the lower limit.

```asm
; Source    M   X   Instruction       Interpretation
87:F702   8   8   DEC $1E
87:F704   8   8   BNE $87:F73C      ; Wait while the decremented timer remains nonzero.
87:F706   8   8   DEC $1F           ; Decrement the internal byte before comparing.
87:F708   8   8   LDA $1F
87:F70A   8   8   CMP $03
87:F70C   8   8   BPL $87:F72F      ; A nonnegative difference includes equality. Thus the lower limit is published.
87:F70E   8   8   STZ $12           ; On the step below the limit, clear the upper-limit latch.
87:F710   8   8   LDA $03
87:F712   8   8   STA $1F           ; Clamp the internal byte back to the minimum.
87:F714   8   8   BIT $1F90
87:F717   8   8   BVC $87:F728      ; Read bit 6 again at this endpoint. Clear selects the powered test.
87:F719   8   8   LDA #$08
87:F71B   8   8   STA $01           ; Otherwise select the outage hold.
87:F71D   8   8   LDA #$60
87:F71F   8   8   STA $1E           ; Use 96 for the next hold.
87:F721   8   8   LDA #$0F
87:F723   8   8   STA $03           ; Restore the outage minimum to 15 after a full recovery as well.
87:F725   8   8   JMP $F73C         ; Return without publishing the underflow.
```

### 87:F728

Powered lower endpoint.

```asm
; Source    M   X   Instruction       Interpretation
87:F728   8   8   LDA #$02
87:F72A   8   8   STA $01           ; Select the powered range test at offset two.
87:F72C   8   8   JMP $F73C         ; Skip the level writes.
```

### 87:F72F

Publish a decreasing step.

```asm
; Source    M   X   Instruction       Interpretation
87:F72F   8   8   STA $00CB         ; Copy the decremented value to all three channel shadows.
87:F732   8   8   STA $00CC
87:F735   8   8   STA $00CD         ; Finish the channel writes.
87:F738   8   8   LDA #$02
87:F73A   8   8   STA $1E           ; Reload a two-count delay.
87:F73C   8   8   RTS               ; All decreasing paths return here.
```

### 87:F73D

Outage state checks the range even during a hold.

```asm
; Source    M   X   Instruction       Interpretation
87:F73D   8   8   LDA $10
87:F73F   8   8   BNE $87:F745      ; Nonzero +$10 bypasses decrementing the hold timer.
87:F741   8   8   DEC $1E           ; Otherwise decrement the timer before evaluating the range.
87:F743   8   8   BNE $87:F745      ; The relative displacement is zero. Both outcomes continue at $87:F745.
87:F745   8   8   REP #$20
87:F747  16   8   LDA $0BAD
87:F74A  16   8   CMP $1A
87:F74C  16   8   BMI $87:F770      ; Below the stored left edge selects recovery to zero.
87:F74E  16   8   LDA $0BAD
87:F751  16   8   CMP $1C
87:F753  16   8   BPL $87:F770      ; At or beyond the right edge selects that same recovery.
87:F755  16   8   SEP #$20
87:F757   8   8   LDA $10
87:F759   8   8   BNE $87:F763      ; A nonzero entry flag bypasses waiting inside the interval.
87:F75B   8   8   LDA $1E
87:F75D   8   8   BNE $87:F782      ; Otherwise a nonzero timer keeps the current level.
87:F75F   8   8   LDA #$60
87:F761   8   8   STA $1E           ; At expiry this write of 96 is superseded by the two-count ramp delay.
87:F763   8   8   LDA $12
87:F765   8   8   BNE $87:F778      ; An upper-limit latch selects the decreasing path.
87:F767   8   8   LDA #$04
87:F769   8   8   STA $01           ; Select increasing subtraction otherwise.
87:F76B   8   8   STZ $10           ; Clear the entry flag when beginning the rise.
87:F76D   8   8   JMP $F77E         ; Join the common two-count reload.
```

### 87:F770

Outage exit lowers the minimum to zero.

```asm
; Source    M   X   Instruction       Interpretation
87:F770  16   8   SEP #$20
87:F772   8   8   LDA #$01
87:F774   8   8   STA $10           ; Arm the entry bypass for a subsequent return.
87:F776   8   8   STZ $03           ; Allow recovery down to zero while outside the inner interval.
87:F778   8   8   SEP #$20          ; The in-range upper-limit path joins here with an 8-bit accumulator and retains the normal minimum.
87:F77A   8   8   LDA #$06
87:F77C   8   8   STA $01           ; Select decreasing subtraction.
87:F77E   8   8   LDA #$02
87:F780   8   8   STA $1E           ; Delay the first step by two invocations.
87:F782   8   8   SEP #$20          ; A still-active hold skips directly here.
87:F784   8   8   RTS
```

### 87:F785

Health-zero state fades one count on every dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:F785   8   8   LDA $1F
87:F787   8   8   BEQ $87:F796      ; When the counter is zero, return without clearing the slot or changing the state.
87:F789   8   8   DEC $1F           ; Decrease by one without consulting +$1E.
87:F78B   8   8   LDA $1F
87:F78D   8   8   STA $00CB         ; Write this value to the three shadows.
87:F790   8   8   STA $00CC
87:F793   8   8   STA $00CD         ; Finish publishing the fade.
87:F796   8   8   RTS               ; The normal post-state health check still follows.
```

### 80:DD29

Check the candidate Y relative to the camera strip.

```asm
; Source    M   X   Instruction       Interpretation
80:DD29  16  16   LDA ($14),Y       ; With D zero and DBR $7E, read the Y word at offset one in a five-byte placement record.
80:DD2B  16  16   SEC
80:DD2C  16  16   SBC $02           ; Subtract the strip's top coordinate, wrapping in 16 bits.
80:DD2E  16  16   CMP $04
80:DD30  16  16   BCC $80:DD3C      ; Unsigned difference below the strip height qualifies.
80:DD32  16  16   LDA $14
80:DD34  16  16   CLC
80:DD35  16  16   ADC #$0005        ; Otherwise step over one five-byte placement record.
80:DD38  16  16   STA $14
80:DD3A  16  16   BRA $80:DD22      ; Return to the column end test.
```

### 80:DD3C

Claim eligibility and allocation depend on the stage record.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; The current WRAM record's low byte is its claim state.
80:DD41  16  16   BNE $80:DDAD      ; A nonzero claim skips this candidate.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; Read the bank-$85 source address at placement offset three.
80:DD47  16  16   STA $18           ; Save the address for the following ROM reads.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Select DBR $85 for the source header.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; Both stage $06 lighting headers are $02. Masking with $F8 therefore yields zero.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; Equality with the current threshold is allowed.
80:DD5B   8  16   BCS $80:DDAA      ; Only a strictly larger value is rejected.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Take the low nibble for the allocation type.
80:DD64  16  16   ASL A             ; Double type two to obtain byte offset four.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; The allocator returns M8 and X16. Z set means X holds a free $10-byte event slot.
```

### 80:DD6A

A successful allocation links the marker and its event record.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; Failure skips the claim and all slot initialization.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Use bank $7E for the placement flag.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Write one to the claim byte at $7E:FA0C or $7E:FAE3 for the two stage markers.
80:DD77   8  16   PLB               ; Restore bank $85 for ROM source reads.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy the low Y byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy the high Y byte.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Install ID $21 from source offset three.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Source offset four selects parameter zero or one.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy the low X byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Mask to five high X bits, excluding the column terminator.
80:DD9D   8  16   STA $0006,X       ; Store the remaining high bits.
80:DDA0   8  16   INC $0000,X       ; Increment the free slot's active byte to one, eligible in the ordinary sweep.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the WRAM placement address at +$0C. This path does not initialize the effect pointer at +$02.
```

### 82:82AC

Select the type 2 allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30
82:82AE  16  16   JMP ($82B1,X)     ; The bank-$82 word at $82B1 + 4 points to the sixteen-slot event search.
```

### 82:8307

Find a free event slot before claiming a lighting marker.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; Start at $1D08.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B      ; A zero leading word branches to the same success exit used for effects.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by $10 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Scan all sixteen slots through $1DF8.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; If none is vacant return A = 1 with Z clear.
82:8320   8  16   RTL
```

### 82:8387

Generic rearming entry bypassed by the duplicate event.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Read the current event's placement link.
82:838D   8  16   BEQ $82:8398      ; No link skips the rearm operation.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Set DBR to $7E.
82:8394   8  16   STZ $0000,X       ; Only this earlier entry clears the placement claim. The direct jump from $87:FDD5 starts later at $82:8398.
82:8397   8  16   PLB               ; Restore the data bank before clearing the slot.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x1-power-plant.md`
- `XSharp/Engine/Entities/Logical/PowerPlantLight.cs`
- `XSharp/Engine/Entities/Effects/PowerPlantPulse.cs`
- `XSharpShared/Engine/Levels/PowerPlantLightControl.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `XSharp.Tests/PowerPlantLightTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/06.xlevel`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/event-activation-source.json`
- `docs/parity/native-code/x1/x1-proximity.md`

## Open questions

- PowerPlantLight.CanSpawnFromProximity rejects either marker when a matching circuit is already active or spawning. The ROM checks duplicates only for parameter one during dispatch. The managed marker uses its own pulse reference. The ROM scans for any $3A, then conditionally clears the saved address by type and variant.
- An immediate change from the second active interval to the first can leave variant four present because the first interval exits before either cleanup. PowerPlantLight.OnThink releases a pulse whose area changes. A normal traversal through the gap can avoid this difference. This is a static edge case, with no trace demonstrating such a transition.
- PowerPlantPulse stores the outage choice on spawn. The ROM latches inner bounds during initialization but rereads $1F90 bit 6 at both ramp endpoints. No evidence here shows that the bit changes during a pulse. Initialization also increments the existing +$10, while PowerPlantLightControl initializes its entry flag to true.
- The health-zero handler fades the shadows and leaves the effect slot allocated when the counter reaches zero. No emulator run, visible timing, final PPU output, slot reuse frequency or complete stage parity was measured. Data reads at $E40A assume the usual $86 bank, consistent with the ROM pairs and packaged ranges.
- The stage package marks both lights as respawnable on proximity. The ROM duplicate path releases its event slot without clearing the associated WRAM claim. A later stage rebuild or checkpoint transition might reset that claim.
