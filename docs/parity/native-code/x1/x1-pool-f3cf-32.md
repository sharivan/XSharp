# X1 — Thunder Slimer linked effect and defeat signals

X1 US 1.0 has no direct type 1 placement of $32. The sole type 3 ID $03 placement in stage $06 leads through the Thunder Slimer actor to a dynamic allocation from the 31-slot pool. The effect selects and advances its requested sequence on the same call, follows two integer position words and samples the owner countdown. Owner HP $FF requests a held pose starting on the next invocation. While held, odd $0B9C ticks call the display test, even ticks return, and HP zero releases the record. ThunderSlimer.cs instead selects or advances the animation in the actor and sets dying visibility on an even clock. These are two specific controller comparisons to check with aligned clocks and pool occupancy.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot at D | +$00 | 1 | Activity byte. The ordinary pass admits any nonzero value. The alternate controller call also requires bit 7. | `80:D363`, `80:D388`, `80:D38C` |
| Effect slot at D | +$0A | 1 | Pool-local selector $32 doubled to index the 16-bit word table in program bank $80. | `80:D36B`, `80:D392` |
| Effect slot at D | +$01 | 1 | Main state as an even byte offset. Zero initializes, 2 follows, 4 holds for release. | `82:F942`, `82:F94F`, `82:F99B`, `82:839A` |
| Effect slot at D | +$02 | 1 | Sequence substate as byte offset 0 or 2. Reset by the owner on a new request and by the child on entry to state 4. | `82:F973`, `82:F9AB`, `82:F99D`, `84:B5DE` |
| Effect slot at D | +$05 | 2 | Integer X copied at creation, then refreshed only through follow. | `84:B42D`, `82:F97F` |
| Effect slot at D | +$08 | 2 | Integer Y copied at creation, then refreshed only through follow. | `84:B432`, `82:F984` |
| Effect slot at D | +$0C | 2 | Backlink written from the owner direct page. Used as a 16-bit absolute index with no local identity check. | `84:B436`, `82:F97A`, `82:F9C4` |
| Effect slot at D | +$0E | 1 | Display bit 7 cleared on each full update. The even terminal path omits the display helper. | `80:D369`, `80:D390`, `82:839E` |
| Effect slot at D | +$10 | 1 | Owner-supplied sequence number, sampled only on substate zero. | `84:B5DB`, `82:F9AD` |
| Effect slot at D | +$11 | 1 | Initial $30 replaced each follow call by ($7F835C OR $20) AND $FD, then optionally cleared under mask $0E. | `84:B424`, `82:F971`, `82:F990` |
| Effect slot at D | +$12 | 1 | Byte seeded to $04 during setup. | `82:F953` |
| Effect slot at D | +$16 | 1 | Byte seeded to $61 during setup. | `82:F95D` |
| Effect slot at D | +$18 | 1 | One-time copy of $7F825C. | `82:F955`, `82:F959` |
| Long WRAM | $7F835C | 1 | Shared flag source. Both phases set bit 1 globally, only follow derives a local copy. | `82:F95F`, `82:F965`, `82:F969`, `82:F9BA`, `82:F9C0` |
| Low WRAM | $0B9C | 1 | Low bit gates the terminal display call while owner +$27 remains nonzero. | `82:F9CF`, `82:F9D2` |
| Thunder Slimer owner | +$27 | 1 | HP, then $FF on defeat and zero on teardown. The child uses a two-step sentinel test. | `84:AE8C`, `84:AE95`, `84:B318`, `84:B38D`, `82:F992`, `82:F9C6` |
| Thunder Slimer owner | +$31 | 2 | Pointer to the allocated effect. The allocation failure path skips this store but the caller immediately invokes the sequence writer. | `84:B427`, `84:AF0F`, `84:B5D9` |
| Thunder Slimer owner | +$38 | 1 | Owner countdown. The effect tests only bit zero when deriving local flags. | `84:AEA7`, `84:AF37`, `84:AF41`, `82:F988` |
| Thunder Slimer owner | +$18 | 2 | Defeat timer area. A word store seeds one, then the low byte reaches 16 on 15 odd ticks. Later byte phases count down from 16 by two and 240 by one. | `84:B324`, `84:B348`, `84:B352`, `84:B367`, `84:B369`, `84:B36B`, `84:B37E`, `84:B380` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Test narrow display bounds without running the selected state. |
| `80:F433` | `45 F5` | `80` | `80:F545` | `80:D36F` | Word at $80:F3CF plus twice ID $32. Both $80:D36F and $80:D396 read this entry. |
| `80:F546` | `42 F9 82` | encoded | `82:F942` | `80:F545` | Enter the long routine with byte registers and D pointing at the current 32-byte slot. |
| `82:F947` | `4D F9` | `82` | `82:F94D` | `82:F944` | Initialize once and fall into follow. |
| `82:F949` | `5F F9` | `82` | `82:F95F` | `82:F944` | Advance the sequence, copy the owner and check its sentinel. |
| `82:F94B` | `B8 F9` | `82` | `82:F9B8` | `82:F944` | Hold the last position until the owner clears +$27. |
| `82:F9A5` | `A9 F9` | `82` | `82:F9A9` | `82:F975` | Substate zero selects the sequence before advancing. |
| `82:F9A7` | `B3 F9` | `82` | `82:F9B3` | `82:F975` | Substate two skips selection and advances. |
| `82:F9A2` | `B4 80 82` | encoded | `82:80B4` | `82:F9A1` | Perform the display bounds check even on the transition call. |
| `82:F9B0` | `07 8F 84` | encoded | `84:8F07` | `82:F9AF` | Select the sequence, then fall through to an immediate step. |
| `82:F9B4` | `EA 8E 84` | encoded | `84:8EEA` | `82:F9B3` | Advance the sequence once for either substate. |
| `82:F9CC` | `98 83 82` | encoded | `82:8398` | `82:F9CB` | Retire only after observing zero in the terminal state. |
| `82:F9D6` | `B4 80 82` | encoded | `82:80B4` | `82:F9D5` | Odd ticks enter the same display helper, here with X16. |
| `80:F8F9` | `D6 F9` | `80` | `80:F9D6` | `80:D55A` | The type 3 ID $03 word for Thunder Slimer. Stage $06 has event index 41 at (3126,929) with parameter zero. |
| `80:F9D7` | `3D AE 84` | encoded | `84:AE3D` | `80:F9D6` | Dispatch the parent through the stage actor bridge. |
| `84:AE42` | `48 AE` | `84` | `84:AE48` | `84:AE3F` | Intro and linked allocation. |
| `84:AE44` | `12 AF` | `84` | `84:AF12` | `84:AE3F` | Ordinary actor update. |
| `84:AE46` | `01 B3` | `84` | `84:B301` | `84:AE3F` | Defeat sequence. |
| `84:AE4D` | `53 AE` | `84` | `84:AE53` | `84:AE4A` | Prepare the intro counters. |
| `84:AE4F` | `65 AE` | `84` | `84:AE65` | `84:AE4A` | Advance the intro counters. |
| `84:AE51` | `84 AE` | `84` | `84:AE84` | `84:AE4A` | Initialize the owner and attempt the effect spawn. |
| `84:AF0B` | `14 B4` | `84` | `84:B414` | `84:AF0A` | Try to allocate an effect slot. |
| `84:AF10` | `D7 B5` | `84` | `84:B5D7` | `84:AF0F` | Use the pointer in +$31 with no intervening success test. |
| `84:B415` | `D3 82 82` | encoded | `82:82D3` | `84:B414` | Search for a zero first word. Return with A8 and X16 on both outcomes. |
| `84:B306` | `12 B3` | `84` | `84:B312` | `84:B303` | Start defeat and set $FF. |
| `84:B308` | `26 B3` | `84` | `84:B326` | `84:B303` | First countdown. |
| `84:B30A` | `4C B3` | `84` | `84:B34C` | `84:B303` | Odd tick counter. |
| `84:B30C` | `6B B3` | `84` | `84:B36B` | `84:B303` | Double decrement. |
| `84:B30E` | `80 B3` | `84` | `84:B380` | `84:B303` | Final countdown. |
| `84:B310` | `88 B3` | `84` | `84:B388` | `84:B303` | Clear owner HP. |
| `84:B31F` | `A2 88 80` | encoded | `80:88A2` | `84:B31E` | Issue the owner control request. |
| `84:B32B` | `91 B7` | `84` | `84:B791` | `84:B32A` | Run the owner helper while waiting. |
| `84:B35B` | `2B B8` | `84` | `84:B82B` | `84:B35A` | Call the phase helper on odd nonterminal ticks. |
| `84:B35E` | `91 B7` | `84` | `84:B791` | `84:B35D` | Call the owner helper on continuing ticks. |
| `84:B372` | `7F B8` | `84` | `84:B87F` | `84:B371` | Process this phase. |
| `84:B375` | `91 B7` | `84` | `84:B791` | `84:B374` | Run the continuing owner helper. |
| `84:B385` | `91 B7` | `84` | `84:B791` | `84:B384` | Keep the owner active on continuing ticks. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Run the ordinary type 1 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD               ; Select this slot as direct page.
80:D361  16   8   SEP #$30          ; Select byte A and indexes before the state call.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty activity bytes.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear display bit 7 before invoking the controller.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double +$0A for a program-bank word index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Resolve this ID through the $80:F3CF directory.
80:D372   8   8   REP #$21          ; Widen A and clear carry.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below $1D08, giving 31 candidate slots.
80:D37D  16   8   SEP #$30          ; Restore both byte widths.
80:D37F   8   8   RTS
```

### 80:D380

Check the alternate pass before using the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same slot base.
80:D385  16   8   TCD               ; Install the slot address in D.
80:D386  16   8   SEP #$30          ; Use 8-bit A and indexes for the activity test.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Empty slots bypass all processing.
80:D38C   8   8   BPL $80:D39B      ; Nonnegative activity skips the controller on this pass.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear display bit 7 for a full update.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A             ; Double the same ID byte.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Invoke the same bank-$80 word table only for negative activity.
80:D399   8   8   BRA $80:D3A3      ; Skip the display-only route.
```

### 80:D39B

Handle the display-only path and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; If +$0E bit 7 is clear, advance immediately.
80:D39F   8   8   JSL $8280B4       ; Test narrow display bounds without running the selected state.
80:D3A3   8   8   REP #$21          ; Widen A and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by the same 32-byte stride.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Stop below the exclusive limit $1D08.
80:D3AE  16   8   SEP #$30          ; Restore both byte widths.
80:D3B0   8   8   RTS
```

### 80:F545

Call the selected effect.

```asm
; Source    M   X   Instruction       Interpretation
80:F545   8   8   JSL $82F942       ; Enter the long routine with byte registers and D pointing at the current 32-byte slot.
80:F549   8   8   RTS
```

### 82:F942

Dispatch the effect by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
82:F942   8   8   LDX $01           ; Use the state unchanged, without doubling.
82:F944   8   8   JMP ($F947,X)     ; Three bank-local words correspond to offsets 0, 2 and 4.
```

### 82:F94D

Seed the effect once.

```asm
; Source    M   X   Instruction       Interpretation
82:F94D   8   8   LDA #$02
82:F94F   8   8   STA $01           ; Enter state 2.
82:F951   8   8   LDA #$04
82:F953   8   8   STA $12           ; Store byte $04.
82:F955   8   8   LDA $7F825C       ; Read a one-time long-address source.
82:F959   8   8   STA $18           ; Save it locally.
82:F95B   8   8   LDA #$61
82:F95D   8   8   STA $16           ; Store $61 and continue without returning.
```

### 82:F95F

Prepare flags before invoking the sequence substate.

```asm
; Source    M   X   Instruction       Interpretation
82:F95F   8   8   LDA $7F835C
82:F963   8   8   ORA #$02
82:F965   8   8   STA $7F835C       ; Assert bit 1 in shared memory.
82:F969   8   8   LDA $7F835C       ; Read back the shared byte.
82:F96D   8   8   ORA #$20
82:F96F   8   8   AND #$FD
82:F971   8   8   STA $11           ; Store a separate local copy with bit 5 set and bit 1 clear.
82:F973   8   8   LDX $02
82:F975   8   8   JSR ($F9A5,X)     ; Substate already indexes words by byte offset.
```

### 82:F978

Copy owner position after the sequencing call, then sample flags and lifetime.

```asm
; Source    M   X   Instruction       Interpretation
82:F978   8   8   REP #$30          ; Use word indexes and accumulator.
82:F97A  16  16   LDX $0C           ; Resolve the 16-bit owner pointer in low memory.
82:F97C  16  16   LDA $0005,X
82:F97F  16  16   STA $05           ; Copy only the integer X word.
82:F981  16  16   LDA $0008,X
82:F984  16  16   STA $08           ; Copy only the integer Y word.
82:F986  16  16   SEP #$20          ; Return A to byte width while keeping the owner index wide.
82:F988   8  16   LDA $0038,X
82:F98B   8  16   LSR A
82:F98C   8  16   BCC $82:F992      ; Skip clearing local flags when owner +$38 bit 0 is clear.
82:F98E   8  16   LDA #$0E
82:F990   8  16   TRB $11           ; Otherwise clear bits 1 through 3 of the local copy.
82:F992   8  16   LDA $0027,X
82:F995   8  16   CMP #$FF          ; Only $FF requests state 4. Zero here does not release the slot.
82:F997   8  16   BNE $82:F99F
82:F999   8  16   LDA #$04
82:F99B   8  16   STA $01           ; Change the state for the next controller invocation.
82:F99D   8  16   STZ $02           ; Reset the sequence substate.
82:F99F   8  16   SEP #$10          ; Narrow the index before leaving.
82:F9A1   8   8   JML $8280B4       ; Perform the display bounds check even on the transition call.
```

### 82:F9A9

Select or restart the requested sequence.

```asm
; Source    M   X   Instruction       Interpretation
82:F9A9   8   8   LDA #$02
82:F9AB   8   8   STA $02           ; Latch substate 2.
82:F9AD   8   8   LDA $10           ; Take the owner-supplied selector.
82:F9AF   8   8   JSL $848F07       ; Select the sequence, then fall through to an immediate step.
```

### 82:F9B3

Run the sequence step.

```asm
; Source    M   X   Instruction       Interpretation
82:F9B3   8   8   JSL $848EEA       ; Advance the sequence once for either substate.
82:F9B7   8   8   RTS
```

### 82:F9B8

Poll the owner with X16 and A8.

```asm
; Source    M   X   Instruction       Interpretation
82:F9B8   8   8   REP #$10          ; Widen only indexes.
82:F9BA   8  16   LDA $7F835C
82:F9BE   8  16   ORA #$02
82:F9C0   8  16   STA $7F835C       ; Reassert shared bit 1 without refreshing local flags or coordinates.
82:F9C4   8  16   LDX $0C           ; Reload the same owner address.
82:F9C6   8  16   LDA $0027,X
82:F9C9   8  16   BNE $82:F9CF      ; Nonzero continues to the parity test.
82:F9CB   8  16   JML $828398       ; Retire only after observing zero in the terminal state.
```

### 82:F9CF

Display on odd ticks while the owner sentinel persists.

```asm
; Source    M   X   Instruction       Interpretation
82:F9CF   8  16   LDA $0B9C
82:F9D2   8  16   LSR A             ; Put bit 0 of the shared counter in carry.
82:F9D3   8  16   BCC $82:F9D9      ; Even ticks return without display.
82:F9D5   8  16   JML $8280B4       ; Odd ticks enter the same display helper, here with X16.
```

### 82:F9D9

Return directly on even ticks.

```asm
; Source    M   X   Instruction       Interpretation
82:F9D9   8  16   RTL               ; The pool has already cleared the prior display bit.
```

### 82:8398

Release the effect slot on the zero-owner-byte branch.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20          ; Widen A only.
82:839A  16  16   STZ $00           ; Clear activity and main state as a word.
82:839C  16  16   STZ $02           ; Clear the next two bytes.
82:839E  16  16   STZ $0E           ; Clear display status and its neighbor.
82:83A0  16  16   SEP #$20          ; Restore A8 before the long return.
82:83A2   8  16   RTL
```

### 80:D556

Resolve the verified producer in the separate type 3 actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Use the actor ID, not its effect ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Table $80:F8F3 plus twice $03.
```

### 80:F9D6

Call the actor controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D6   8   8   JSL $84AE3D       ; Dispatch the parent through the stage actor bridge.
80:F9DA   8   8   RTS
```

### 84:AE3D

Dispatch the owner state.

```asm
; Source    M   X   Instruction       Interpretation
84:AE3D   8   8   LDX $01
84:AE3F   8   8   JMP ($AE42,X)     ; Even byte offset in the program-bank table.
```

### 84:AE48

Locate the initialization substate.

```asm
; Source    M   X   Instruction       Interpretation
84:AE48   8   8   LDX $02
84:AE4A   8   8   JMP ($AE4D,X)     ; Offset 4 selects the child producer.
```

### 84:AE84

Set up the owner bytes observed from the effect.

```asm
; Source    M   X   Instruction       Interpretation
84:AE84   8   8   LDA #$02
84:AE86   8   8   STA $01           ; Enter the active state.
84:AE88   8   8   STZ $02
84:AE8A   8   8   LDA #$30
84:AE8C   8   8   STA $27           ; Set HP to 48.
84:AE8E   8   8   STA $36
84:AE90   8   8   LDA $1F9E
84:AE93   8   8   BPL $84:AE97
84:AE95   8   8   ASL $27           ; Double the HP byte only when $1F9E is negative.
84:AE97   8   8   LDA #$01
84:AE99   8   8   STA $0E
84:AE9B   8   8   LDA #$0A
84:AE9D   8   8   STA $28
84:AE9F   8   8   LDA #$05
84:AEA1   8   8   STA $26
84:AEA3   8   8   STZ $11
84:AEA5   8   8   STZ $2F
84:AEA7   8   8   STZ $38           ; Start the local countdown at zero.
84:AEA9   8   8   STZ $33
84:AEAB   8   8   STZ $10
84:AEAD   8   8   STZ $37
```

### 84:AEDC

Trace coordinates and sequence reset through the allocation call.

```asm
; Source    M   X   Instruction       Interpretation
84:AEDC  16  16   LDA #$0C80        ; The preceding $84:AEBE REP #$30 leaves both registers wide.
84:AEDF  16  16   STA $05           ; Initial integer X is 3200.
84:AEE1  16  16   LDA #$0340
84:AEE4  16  16   STA $08           ; Initial integer Y is 832.
84:AEE6  16  16   LDA #$0048
84:AEE9  16  16   STA $12
84:AEEB  16  16   LDA #$0458
84:AEEE  16  16   STA $14
84:AEF0  16  16   LDA #$C4CB
84:AEF3  16  16   STA $20
84:AEF5  16  16   LDA #$0020
84:AEF8  16  16   STA $1E
84:AEFA  16  16   PHB               ; Preserve the data bank for a short transfer.
84:AEFB  16  16   LDX #$C4D5
84:AEFE  16  16   LDY #$0AA1
84:AF01  16  16   LDA #$0006
84:AF04  16  16   MVN $86,$00       ; Copy seven bytes before allocation.
84:AF07  16  16   PLB               ; Restore the data bank.
84:AF08  16  16   SEP #$30          ; Narrow both registers.
84:AF0A   8   8   JSR $B414         ; Try to allocate an effect slot.
84:AF0D   8   8   LDA #$00          ; Request sequence zero regardless of the allocation return.
84:AF0F   8   8   JSR $B5D7         ; Use the pointer in +$31 with no intervening success test.
```

### 84:B414

Find a free effect entry.

```asm
; Source    M   X   Instruction       Interpretation
84:B414   8   8   JSL $8282D3       ; Search for a zero first word. Return with A8 and X16 on both outcomes.
```

### 82:82D3

Scan the same pool by first word, unlike the byte activity test.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the first effect.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero word takes the shared success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Skip a 32-byte record.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop at the exclusive bound $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; A nonzero result reports exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Signal allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and M, preserving the word index of the free record.
82:833D   8  16   RTL
```

### 84:B418

Install both directions of the owner link on success.

```asm
; Source    M   X   Instruction       Interpretation
84:B418   8  16   BNE $84:B439      ; Exhaustion skips all initialization, including the store to +$31.
84:B41A   8  16   INC $0000,X       ; Activate the effect with byte 1.
84:B41D   8  16   LDA #$32
84:B41F   8  16   STA $000A,X       ; Write type 1 selector $32.
84:B422   8  16   LDA #$30
84:B424   8  16   STA $0011,X       ; Seed local flags.
84:B427   8  16   STX $31           ; Store the effect address on the owner.
84:B429   8  16   REP #$20          ; Widen A for both coordinate words and the backlink.
84:B42B  16  16   LDA $05
84:B42D  16  16   STA $0005,X
84:B430  16  16   LDA $08
84:B432  16  16   STA $0008,X
84:B435  16  16   TDC               ; Copy the owner direct-page register to A.
84:B436  16  16   STA $000C,X       ; Store the owner address in the effect.
84:B439  16  16   SEP #$30          ; Restore byte widths on both paths.
84:B43B   8   8   RTS
```

### 84:B5D7

Restart the effect sequence from an owner request.

```asm
; Source    M   X   Instruction       Interpretation
84:B5D7   8   8   REP #$10
84:B5D9   8  16   LDX $31           ; Load the linked effect pointer with X16.
84:B5DB   8  16   STA $0010,X       ; Supply the byte selector in A.
84:B5DE   8  16   STZ $0002,X       ; Force the selection substate on the next follow call.
84:B5E1   8  16   SEP #$10          ; Restore the byte index.
84:B5E3   8   8   RTS
```

### 84:AF35

Inspect the countdown sampled indirectly by the effect.

```asm
; Source    M   X   Instruction       Interpretation
84:AF35   8   8   LDA #$08
84:AF37   8   8   STA $38           ; Load eight on this owner path.
84:AF39   8   8   LDA #$05
84:AF3B   8   8   STA $28
84:AF3D   8   8   LDA $38
84:AF3F   8   8   BEQ $84:AF49      ; Skip if already zero.
84:AF41   8   8   DEC $38           ; Decrement on the same call, so the initial store becomes seven.
84:AF43   8   8   BNE $84:AF49
84:AF45   8   8   LDA #$03
84:AF47   8   8   STA $28           ; Change the owner byte at +$28 on reaching zero.
```

### 84:B301

Dispatch the owner defeat sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:B301   8   8   LDX $02
84:B303   8   8   JMP ($B306,X)     ; Offset zero sets the sentinel. Offset ten clears it.
```

### 84:B312

Begin defeat and publish the sentinel.

```asm
; Source    M   X   Instruction       Interpretation
84:B312   8   8   LDA #$02
84:B314   8   8   STA $02
84:B316   8   8   LDA #$FF
84:B318   8   8   STA $27           ; Write $FF for the linked effect to see.
84:B31A   8   8   INC $30
84:B31C   8   8   LDA #$21
84:B31E   8   8   JSL $8088A2       ; Issue the owner control request.
84:B322   8   8   LDA #$01
84:B324   8   8   STA $18           ; Start at one, immediately consumed.
84:B326   8   8   DEC $18
84:B328   8   8   BEQ $84:B32E      ; The first decrement falls to zero and branches.
84:B32A   8   8   JSR $B791         ; Run the owner helper while waiting.
84:B32D   8   8   RTL
```

### 84:B34C

Count odd ticks until the next owner phase.

```asm
; Source    M   X   Instruction       Interpretation
84:B34C   8   8   LDA $0B9C
84:B34F   8   8   LSR A
84:B350   8   8   BCC $84:B35D      ; Even parity bypasses the increment.
84:B352   8   8   INC $18
84:B354   8   8   LDA $18
84:B356   8   8   CMP #$10
84:B358   8   8   BEQ $84:B361      ; Stop on equality to 16.
84:B35A   8   8   JSR $B82B         ; Call the phase helper on odd nonterminal ticks.
84:B35D   8   8   JSR $B791         ; Call the owner helper on continuing ticks.
84:B360   8   8   RTL
```

### 84:B36B

Subtract two per update.

```asm
; Source    M   X   Instruction       Interpretation
84:B36B   8   8   DEC $18
84:B36D   8   8   DEC $18           ; The second decrement supplies the sign test.
84:B36F   8   8   BMI $84:B378      ; Exit on negative, not on zero.
84:B371   8   8   JSR $B87F         ; Process this phase.
84:B374   8   8   JSR $B791         ; Run the continuing owner helper.
84:B377   8   8   RTL
```

### 84:B380

Wait for the last owner countdown.

```asm
; Source    M   X   Instruction       Interpretation
84:B380   8   8   DEC $18
84:B382   8   8   BEQ $84:B388      ; On zero jump directly to the release signal.
84:B384   8   8   JSR $B791         ; Keep the owner active on continuing ticks.
84:B387   8   8   RTL
```

### 84:B388

Publish zero before owner teardown.

```asm
; Source    M   X   Instruction       Interpretation
84:B388   8   8   LDA #$02
84:B38A   8   8   STA $1E89
84:B38D   8   8   STZ $27           ; Clear the owner HP byte the effect tests in terminal state.
84:B38F   8   8   STZ $0AA1
84:B392   8   8   STZ $0AA8
84:B395   8   8   STZ $1E9A
```

### 84:B32E

Reset the odd-tick counter and enter the next phase.

```asm
; Source    M   X   Instruction       Interpretation
84:B32E   8   8   LDA #$04
84:B330   8   8   STA $02           ; Select offset 4.
84:B332   8   8   INC $0AA1
84:B335   8   8   REP #$30          ; Use word registers for the transfer.
84:B337  16  16   PHB
84:B338  16  16   LDX #$C4E3
84:B33B  16  16   LDY #$0B22
84:B33E  16  16   LDA #$0009
84:B341  16  16   MVN $86,$00
84:B344  16  16   PLB               ; Restore the data bank.
84:B345  16  16   LDA #$0001
84:B348  16  16   STA $18           ; Start the counter at one.
84:B34A  16  16   SEP #$30          ; Restore byte widths and fall through.
```

### 84:B361

Start the double-decrement phase.

```asm
; Source    M   X   Instruction       Interpretation
84:B361   8   8   LDA #$06
84:B363   8   8   STA $02           ; Select offset 6.
84:B365   8   8   LDA #$10
84:B367   8   8   STA $18           ; Start at 16 and decrement twice immediately. The ninth pair takes the negative branch.
84:B369   8   8   STZ $19
```

### 84:B378

Enter the last countdown.

```asm
; Source    M   X   Instruction       Interpretation
84:B378   8   8   LDA #$08
84:B37A   8   8   STA $02           ; Select offset 8.
84:B37C   8   8   LDA #$F0
84:B37E   8   8   STA $18           ; Load 240. The first decrement follows on this call.
```

### 82:80B4

Inspect the bounds test from the ordinary follow entry.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; X8 on the follow path and X16 on the terminal path. This prefix does not consume X.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject relative X outside -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept relative Y from -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; An out-of-range effect loses display status but retains activity.
82:80D8   8   8   RTL
```

## Sources

- `docs/bosses/encounters/X1-ThunderSlimer.md`
- `XSharp/Engine/Entities/Enemies/Minibosses/ThunderSlimer/ThunderSlimer.cs`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`

## Open questions

- No runtime trace establishes the phase relation between the C# clock and $0B9C, exact visual timing, or first-step sequence equivalence.
- If the pool is full the allocator leaves owner +$31 unchanged and the caller still invokes the sequence writer. Prior contents, practical exhaustion and slot reuse are unresolved.
- The review follows the linked effect and the owner signals it consumes. Other owner attacks, sequence contents and the downstream display system are out of scope.
