# X1 — Anglerge linked small actor and delayed retirement

X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No direct family 1 ID $1E placements were found. Regular $21 creates it through $82:B731. Stage $01 regular records 19 and 33 carry parameters $80 at (3022,633) and $82 at (4382,633), with native rows and original_object entities. A new small actor links both ways, starts at owner X and Y + 4, then receives a further 80-pixel entrance shift for these high-bit parameters. Owner actions four and six gate sequence changes. Loss of occupancy schedules release on the next actor visit. The current visit falls through with X = $0200 and can still call the display service. The movement-looking words set on that path are never integrated by this controller.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$00 | 1 | Ordinary dispatch accepts any nonzero occupancy. The filtered scan requires bit 7. | `80:D363`, `80:D388`, `80:D38C` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Pool-local selector $1E doubled to a program-bank word offset by both scans. | `80:D36B`, `80:D392` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | State offset zero for birth, two while linked and four for next-visit removal. | `82:F3C9`, `82:F3D6`, `82:F406` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$05 | 2 | Integer X copied from the owner at construction. This child updater does not follow the parent coordinates every visit. | `82:B74A` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$07 | 3 | Fractional Y followed by a little-endian pixel word. Parent entrance code updates the low two bytes using the wide child index. | `82:B753`, `82:AEA3`, `82:B78D`, `82:B794` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$0C | 2 | Low-WRAM owner address stored by TDC. The same offset can have a different purpose in stage-placed objects. | `82:B742`, `82:F3F4` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$11 | 1 | Attributes reloaded from $7F:8331. Parent status bit 7 clears bits 1 through 3. The empty-owner path reloads them. | `82:F3F0`, `82:F3FD`, `82:F40C` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$1A | 2 | Word $FEE0 seeded on loss of owner. No movement call appears on the release path. | `82:F411` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$1C | 2 | Word $0200 seeded on owner loss, also left in X for the fallthrough reads. | `82:F416`, `82:F41E` |
| X1 small slot D = $1928 + $20 * i, 0 <= i < 31 | +$1E | 2 | Written as two bytes $10 and zero when the owner is gone. | `82:F418`, `82:F41C` |
| Regular $21 owner direct page | +$00 | 1 | Nonzero occupancy is the only owner identity check. | `82:F3FF`, `82:F402` |
| Regular $21 owner direct page | +$01 | 1 | Zero suppresses animation advancement in the linked path. | `82:F41E`, `82:F421` |
| Regular $21 owner direct page | +$02 | 1 | Action four or six enables the advance path. Other values skip it. | `82:F423`, `82:F426`, `82:F437`, `82:AF97` |
| Regular $21 owner direct page | +$0F | 2 | Child link for small $1E. Distinct from the sibling links at +$1A and +$1C. | `82:B73D`, `82:AE9A`, `82:B78B` |
| Regular $21 owner direct page | +$1F | 1 | Action-six sequence selector. A zero sample selects seven, otherwise three. | `82:B087`, `82:B0A8`, `82:F443` |
| Regular $21 owner direct page | +$27 | 1 | Bit 7 requests a temporary child attribute mask. | `82:AE5D`, `82:F3F6` |
| Regular $21 owner direct page | +$2C | 1 | Sequence restart byte. Cleared on setup, raised on action entry and cleared again in the later substate. | `82:AE65`, `82:B081`, `82:B0B5`, `82:F42A`, `82:F43B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F40B` | `E1 F4` | `80` | `80:F4E1` | `80:D36F` | Selector $1E uses the word at $F3CF + 2 * $1E in the program bank. |
| `80:F40B` | `E1 F4` | `80` | `80:F4E1` | `80:D396` | Selector $1E uses the word at $F3CF + 2 * $1E in the program bank. |
| `80:F4E2` | `C9 F3 82` | encoded | `82:F3C9` | `80:F4E1` | Long operand at the selected same-bank bridge. |
| `82:F3CE` | `D4 F3` | `82` | `82:F3D4` | `82:F3CB` | Small offset zero initializes and falls into linked processing. |
| `82:F3D0` | `EC F3` | `82` | `82:F3EC` | `82:F3CB` | Offset two refreshes attributes and checks the owner. |
| `82:F3D2` | `5A F4` | `82` | `82:F45A` | `82:F3CB` | Offset four clears the record. Three words precede the first handler. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Regular ID $21 at $F8F3 + 2 * $21 in bank $80. |
| `82:AE16` | `1C AE` | `82` | `82:AE1C` | `82:AE13` | Parent primary offset zero handles the entrance. |
| `82:AE18` | `91 AF` | `82` | `82:AF91` | `82:AE13` | Parent primary offset two reaches the active action dispatcher. |
| `82:AE21` | `29 AE` | `82` | `82:AE29` | `82:AE1E` | Parent entrance offset zero creates multiple child records. |
| `82:AE25` | `54 AF` | `82` | `82:AF54` | `82:AE1E` | Parent entrance offset four translates the records. |
| `82:AFD8` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Action four shares its entry with action six. |
| `82:AFDA` | `7B B0` | `82` | `82:B07B` | `82:AF99` | Action six further selects a sequence via +$1F. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Anglerge owner entry. |
| `82:AE4F` | `31 B7` | `82` | `82:B731` | `82:AE4E` | Create the small $1E actor. |
| `82:B732` | `D3 82 82` | encoded | `82:82D3` | `82:B731` | Search for a free small slot. |
| `82:AF55` | `59 B7` | `82` | `82:B759` | `82:AF54` | Translate the three links during entrance. |
| `82:F3E9` | `07 8F 84` | encoded | `84:8F07` | `82:F3E8` | Set initial sequence three. |
| `82:F432` | `07 8F 84` | encoded | `84:8F07` | `82:F431` | Restart sequence three under action four. |
| `82:F44D` | `07 8F 84` | encoded | `84:8F07` | `82:F44C` | Choose sequence three or seven under action six. |
| `82:F451` | `EA 8E 84` | encoded | `84:8EEA` | `82:F450` | Advance the selected sequence. |
| `82:F457` | `B4 80 82` | encoded | `82:80B4` | `82:F456` | Display path including the last owner-loss visit. |
| `82:F45B` | `98 83 82` | encoded | `82:8398` | `82:F45A` | Release on the following dispatch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F4E1

Program-bank bridge for selector $1E.

```asm
; Source    M   X   Instruction       Interpretation
80:F4E1   8   8   JSL $82F3C9       ; Enter the selected controller with D addressing this pool record.
80:F4E5   8   8   RTS               ; Resume the pool scan via the local return.
```

### 80:D35B

Ordinary small-object scan. Set D to each candidate and select byte widths before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First small slot.
80:D360  16   8   TCD               ; Each slot is its own direct page.
80:D361  16   8   SEP #$30          ; Use byte accumulators and indexes for this controller.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero occupancy byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the preceding submission bit.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the ID for a two-byte table entry.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Use the program-bank word at $F40B.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by 32 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop before $1D08.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Filtered pass over the same records.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Select the slot as the direct page.
80:D386  16   8   SEP #$30          ; Set both widths to eight bits.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an empty record.
80:D38C   8   8   BPL $80:D39B      ; Positive occupancy bypasses actor updates.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the submission bit on the dispatch path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Dispatch negative occupancy through the same bank-$80 table.
80:D399   8   8   BRA $80:D3A3      ; Advance to the next record.
```

### 80:D39B

Positive records can receive display processing without a controller visit.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the display service if slot +$0E bit 7 is clear.
80:D39F   8   8   JSL $8280B4       ; Use the current coordinates without advancing the state.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by one small record.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat below the exclusive boundary.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 82:F3C9

Small $1E controller. Initial byte widths come from the bank-$80 scan.

```asm
; Source    M   X   Instruction       Interpretation
82:F3C9   8   8   LDX $01           ; Read the state byte.
82:F3CB   8   8   JMP ($F3CE,X)     ; Tail-dispatch by byte offset in the three-word bank-$82 table. Each handler returns to the bridge via a shared service.
```

### 82:F3D4

State zero initializes and falls directly into the linked update.

```asm
; Source    M   X   Instruction       Interpretation
82:F3D4   8   8   LDA #$02
82:F3D6   8   8   STA $01           ; Select offset two for future calls.
82:F3D8   8   8   LDA #$04
82:F3DA   8   8   STA $12           ; Set the display selector to four.
82:F3DC   8   8   LDA $7F8231
82:F3E0   8   8   STA $18           ; Copy the cache byte keyed by $31.
82:F3E2   8   8   LDA #$33
82:F3E4   8   8   STA $16           ; Set descriptor $33.
82:F3E6   8   8   LDA #$03
82:F3E8   8   8   JSL $848F07       ; Choose sequence three. No return separates initialization from the parent checks.
```

### 82:F3EC

State two follows parent status. An empty owner schedules state four, but this visit still reaches the display tail.

```asm
; Source    M   X   Instruction       Interpretation
82:F3EC   8   8   LDA $7F8331
82:F3F0   8   8   STA $11           ; Refresh the attribute byte every linked visit.
82:F3F2   8   8   REP #$10          ; Use word indexes for the parent pointer.
82:F3F4   8  16   LDX $0C           ; Load the owner address stored by $82:B742.
82:F3F6   8  16   LDA $0027,X
82:F3F9   8  16   BPL $82:F3FF      ; Parent status bit 7 clear leaves the cached attributes intact.
82:F3FB   8  16   LDA #$0E
82:F3FD   8  16   TRB $11           ; When set, mask away attribute bits 1 through 3.
82:F3FF   8  16   LDA $0000,X       ; Read parent occupancy. No parent ID or generation is verified here.
82:F402   8  16   BNE $82:F41E      ; Occupied parents keep X pointing to the owner.
82:F404   8  16   LDA #$04
82:F406   8  16   STA $01           ; An empty owner selects release offset four for the next dispatch.
82:F408   8  16   LDA $7F8331
82:F40C   8  16   STA $11           ; Restore the unmasked cache byte.
82:F40E   8  16   LDX #$FEE0
82:F411   8  16   STX $1A           ; Store $FEE0 as a word at +$1A.
82:F413   8  16   LDX #$0200
82:F416   8  16   STX $1C           ; Store $0200 at +$1C. X is now $0200 and no longer holds the owner address.
82:F418   8  16   STZ $1F           ; Clear the high acceleration byte.
82:F41A   8  16   LDA #$10
82:F41C   8  16   STA $1E           ; Write $10 to +$1E. No movement service consumes these words before state four releases the record.
```

### 82:F41E

Check owner phase and action. The owner-loss fallthrough indexes $0200 instead of the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:F41E   8  16   LDA $0001,X       ; Read target +$01. After owner loss this is absolute $0201 under the normal low-WRAM mirror.
82:F421   8  16   BEQ $82:F454      ; A zero phase goes straight to the display tail.
82:F423   8  16   LDA $0002,X       ; Read target +$02. There is no reload of X from +$0C.
82:F426   8  16   CMP #$04
82:F428   8  16   BNE $82:F437      ; If the byte is not four, try action six.
82:F42A   8  16   LDA $002C,X
82:F42D   8  16   BEQ $82:F450      ; A zero +$2C advances the current sequence without restarting it.
82:F42F   8  16   LDA #$03
82:F431   8  16   JSL $848F07       ; A nonzero signal on action four selects sequence three.
82:F435   8  16   BRA $82:F450      ; Advance it on this same visit.
```

### 82:F437

Action six selects between two sequences on the parent signal.

```asm
; Source    M   X   Instruction       Interpretation
82:F437   8  16   CMP #$06
82:F439   8  16   BNE $82:F454      ; Other actions skip advancement and display the current pose.
82:F43B   8  16   LDA $002C,X
82:F43E   8  16   BEQ $82:F450      ; With a zero signal just advance the existing sequence.
82:F440   8  16   LDY #$0003        ; Default to index three.
82:F443   8  16   LDA $001F,X
82:F446   8  16   BNE $82:F44B      ; A nonzero target +$1F keeps the default.
82:F448   8  16   LDY #$0007        ; Zero chooses sequence seven.
82:F44B   8  16   TYA
82:F44C   8  16   JSL $848F07       ; Initialize from the low byte of Y.
82:F450   8  16   JSL $848EEA       ; Advance after a restart or on an unsignaled action four or six.
82:F454   8  16   SEP #$10          ; Restore byte indexes for all display paths.
82:F456   8   8   JML $8280B4       ; Tail-call the display service. This controller has no subsequent display-result retirement test.
```

### 82:F45A

Offset four performs only cleanup.

```asm
; Source    M   X   Instruction       Interpretation
82:F45A   8   8   JML $828398       ; Tail-call the slot clearer. No detached motion or local lifetime countdown is present.
```

### 80:D550

Regular actor dispatch, distinct from the small-object table.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous display bit on a byte-mode regular actor.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double regular ID $21 to offset $42.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Select the regular veneer through the word at $F935.
```

### 80:FA6C

Regular ID $21 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; Enter the parent controller.
80:FA70   8   8   RTS
```

### 82:AE11

Primary dispatch of the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:AE11   8   8   LDX $01
82:AE13   8   8   JMP ($AE16,X)     ; Offset zero enters setup and two enters the active phase.
```

### 82:AE1C

Secondary dispatch during the entrance.

```asm
; Source    M   X   Instruction       Interpretation
82:AE1C   8   8   LDX $02
82:AE1E   8   8   JMP ($AE21,X)     ; Offset zero constructs the linked actors. Four drives their vertical translation.
```

### 82:AE29

Parent initialization orders three child requests before seeding combat fields.

```asm
; Source    M   X   Instruction       Interpretation
82:AE29   8   8   PHB
82:AE2A   8   8   REP #$31
82:AE2C  16  16   LDA #$CBAA
82:AE2F  16  16   STA $20           ; Set the parent collision pointer.
82:AE31  16  16   LDX #$CB74
82:AE34  16  16   LDY #$0AA1
82:AE37  16  16   LDA #$000D
82:AE3A  16  16   MVN $86,$00       ; Transfer 14 bytes of setup data with word A and indexes.
82:AE3D  16  16   LDA #$012C
82:AE40  16  16   STA $3B           ; Seed the parent word at +$3B.
82:AE42  16  16   SEP #$30          ; Restore byte widths.
82:AE44   8   8   PLB               ; Restore the prior data bank.
82:AE45   8   8   JSR $B7DB         ; Call the preceding setup service.
82:AE48   8   8   JSR $B67D         ; Request small actor $1C first. Its link is kept at parent +$1A.
82:AE4B   8   8   JSR $B706         ; Request a separate record from $82:82B9. Its link is kept at +$1C.
82:AE4E   8   8   JSR $B731         ; Request small $1E last. This link occupies parent +$0F.
82:AE51   8   8   LDA #$01
82:AE53   8   8   STA $0E           ; Set the initial parent display byte.
82:AE55   8   8   STZ $11           ; Clear the parent attributes.
82:AE57   8   8   LDA #$04
82:AE59   8   8   STA $26           ; Set contact damage to four.
82:AE5B   8   8   LDA #$40
82:AE5D   8   8   STA $27           ; Set the parent status byte to $40.
82:AE5F   8   8   STA $29           ; Store the same initial value at +$29.
82:AE61   8   8   LDA #$07
82:AE63   8   8   STA $28           ; Select control value seven.
82:AE65   8   8   STZ $2C           ; Clear the child sequence restart signal.
82:AE67   8   8   STZ $3A           ; Clear the later action-six mask control.
82:AE69   8   8   STZ $2A
82:AE6B   8   8   STZ $19
82:AE6D   8   8   LDA #$FF
82:AE6F   8   8   STA $18           ; Set the parent cache byte to $FF.
82:AE71   8   8   LDA $0B
82:AE73   8   8   BMI $82:AE7A      ; Both placed high-bit parameters branch to the extra entrance displacement.
82:AE75   8   8   LDA #$02
82:AE77   8   8   STA $01           ; The alternative enters primary offset two directly.
82:AE79   8   8   RTL
```

### 82:AE7A

Entrance bit 7 shifts all three children down by 80 pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:AE7A   8   8   LDA #$02
82:AE7C   8   8   STA $02           ; Enter secondary offset two.
82:AE7E   8   8   STA $0BA1         ; Publish the same value globally.
82:AE81   8   8   REP #$31          ; Widen A and indexes and clear carry.
82:AE83  16  16   LDX $1A
82:AE85  16  16   LDA $0008,X
82:AE88  16  16   ADC #$0050
82:AE8B  16  16   STA $0008,X       ; Shift the first child.
82:AE8E  16  16   LDX $1C
82:AE90  16  16   LDA $0008,X
82:AE93  16  16   CLC
82:AE94  16  16   ADC #$0050
82:AE97  16  16   STA $0008,X       ; Shift the second child.
82:AE9A  16  16   LDX $0F           ; Reload the small $1E address as a word.
82:AE9C  16  16   LDA $0008,X
82:AE9F  16  16   CLC
82:AEA0  16  16   ADC #$0050
82:AEA3  16  16   STA $0008,X       ; Add 80 to the integer Y initialized at parent Y plus four. At this point both placed parents yield Y = 717.
```

### 82:B731

Create the linked child from a regular actor.

```asm
; Source    M   X   Instruction       Interpretation
82:B731   8   8   JSL $8282D3       ; The small allocator returns byte A and a word X. There is no success test before the following write.
```

### 82:B735

Publish small $1E and set up both directions of the relationship.

```asm
; Source    M   X   Instruction       Interpretation
82:B735   8  16   INC $0000,X       ; Increment the low header byte immediately after allocation.
82:B738   8  16   LDA #$1E
82:B73A   8  16   STA $000A,X       ; Set the small-object ID to $1E.
82:B73D   8  16   STX $0F           ; A word STX writes the child address at parent +$0F and +$10.
82:B73F   8  16   REP #$21          ; Widen A and clear carry.
82:B741  16  16   TDC               ; Read the current parent direct page.
82:B742  16  16   STA $000C,X       ; Write that address as the child back pointer at +$0C.
82:B745  16  16   LDA $05
82:B747  16  16   ADC #$0000
82:B74A  16  16   STA $0005,X       ; Copy parent integer X with zero added.
82:B74D  16  16   LDA $08
82:B74F  16  16   CLC
82:B750  16  16   ADC #$0004
82:B753  16  16   STA $0008,X       ; Write integer Y four pixels below the parent.
82:B756  16  16   SEP #$30          ; Restore both byte widths.
82:B758   8   8   RTS
```

### 82:82D3

Search the small pool in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; First record at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A zero word gives a free slot.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Step by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop at the exclusive end $1D08. X retains this end value if exhausted.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return A = 1 and Z clear on failure.
82:82EC   8  16   RTL
```

### 82:833B

Successful small allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z without narrowing X.
82:833D   8  16   RTL
```

### 82:AF54

Entrance offset four calls the linked translation helper.

```asm
; Source    M   X   Instruction       Interpretation
82:AF54   8   8   JSR $B759         ; Translate all three linked records.
82:AF57   8   8   JSR $B82F         ; Then attempt a separate effect through another service.
```

### 82:B759

The three linked Y adjustments narrow X before the last byte of each subtraction.

```asm
; Source    M   X   Instruction       Interpretation
82:B759   8   8   REP #$30
82:B75B  16  16   LDX $1A           ; Select sibling one through parent +$1A.
82:B75D  16  16   LDA $0007,X
82:B760  16  16   SEC
82:B761  16  16   SBC #$0108
82:B764  16  16   STA $0007,X       ; Write the low position word after subtracting $0108.
82:B767  16  16   SEP #$30          ; Narrow both A and indexes, discarding the upper X byte.
82:B769   8   8   LDA $0009,X
82:B76C   8   8   SBC #$00
82:B76E   8   8   STA $0009,X       ; The byte write uses this narrowed index.
82:B771   8   8   REP #$30
82:B773  16  16   LDX $1C           ; Select sibling two through parent +$1C.
82:B775  16  16   LDA $0007,X
82:B778  16  16   SEC
82:B779  16  16   SBC #$0108
82:B77C  16  16   STA $0007,X       ; Apply the same low-word displacement.
82:B77F  16  16   SEP #$30
82:B781   8   8   LDA $0009,X
82:B784   8   8   SBC #$00
82:B786   8   8   STA $0009,X       ; The final byte again uses a narrow X.
82:B789   8   8   REP #$30
82:B78B  16  16   LDX $0F           ; Read the small $1E pointer with wide X.
82:B78D  16  16   LDA $0007,X
82:B790  16  16   SEC
82:B791  16  16   SBC #$0108
82:B794  16  16   STA $0007,X       ; Subtract 264 subpixels from the fractional and low integer Y bytes.
82:B797  16  16   SEP #$30          ; SEP #$30 truncates the child address in X to eight bits before the borrow step.
82:B799   8   8   LDA $0009,X       ; Read at absolute $0009 plus the low byte of the child pointer.
82:B79C   8   8   SBC #$00
82:B79E   8   8   STA $0009,X       ; The borrow write targets the same low address. The high byte of the child pointer has been discarded.
82:B7A1   8   8   RTS
```

### 82:AF97

Active parent secondary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:AF97   8   8   LDX $02
82:AF99   8   8   JSR ($AFD4,X)     ; Both actions read by small $1E use the same handler at $82:B07B.
```

### 82:B07B

Parent action offsets four and six set the signals consumed by small $1E.

```asm
; Source    M   X   Instruction       Interpretation
82:B07B   8   8   LDX $03
82:B07D   8   8   BNE $82:B0B5      ; A later substate branches to $82:B0B5, which clears the signal.
82:B07F   8   8   INC $03           ; Advance the action initializer.
82:B081   8   8   INC $2C           ; Raise the restart byte at +$2C.
82:B083   8   8   LDA #$78
82:B085   8   8   STA $16           ; Seed the action timer with 120.
82:B087   8   8   STA $1F           ; Write the same value to +$1F before any action-six adjustment.
82:B089   8   8   STZ $36           ; Clear the local word in two byte operations.
82:B08B   8   8   STZ $37
82:B08D   8   8   LDA $02
82:B08F   8   8   CMP #$06
82:B091   8   8   BNE $82:B0B4      ; Action four skips the action-six setup.
82:B093   8   8   STZ $0000         ; Begin with a zero mask.
82:B096   8   8   LDA $3A
82:B098   8   8   BNE $82:B09F      ; Nonzero +$3A retains zero.
82:B09A   8   8   LDA #$03
82:B09C   8   8   STA $0000         ; Otherwise use mask three.
82:B09F   8   8   STZ $3A           ; Clear the mask control.
82:B0A1   8   8   JSL $849086       ; Draw from the shared random service.
82:B0A5   8   8   AND $0000
82:B0A8   8   8   STA $1F           ; Write the masked byte. Later code can still change it before the child visit.
82:B0AA   8   8   BNE $82:B0B4      ; A nonzero result skips the zero-specific continuation.
```

### 82:B0B5

Following parent action substate.

```asm
; Source    M   X   Instruction       Interpretation
82:B0B5   8   8   STZ $2C           ; Clear +$2C, ending the sequence restart request.
```

## Sources

- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X1.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`

## Open questions

- The constructor does not branch on allocator failure. The allocator returns Z clear with X at the exclusive end on exhaustion. No runtime evidence establishes that the surrounding entrance can encounter a full pool.
- The translation helper truncates X before the final borrow operation. This is a static effective-address observation. The actual borrow, owner-loss scratch values and any visible consequence remain unmeasured.
- An active reused owner slot would satisfy the occupancy check. Slot reuse, entrance timing and a corresponding XSharp child controller were not demonstrated. The numeric selector is local to the small pool.
