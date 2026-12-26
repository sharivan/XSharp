# X3 — Two player contacts drive opposite three-step patch passes

In X3 USA, type 0 IDs $0E and $0F share the same handler. Neither ID occurs in the supplied type 0 placement list. The first overlap with the player changes the contact rectangle and starts a timed sequence of three selector 9 calls at Y plus 16, Y and Y minus 16. A second overlap with the new rectangle permits selector 10 in reverse order. Both passes leave X unchanged. Each begins with a setup visit and issues requests one, nine and seventeen visits later. With a clean slot and immediate success at each contact test, the first contact occurs during initialization, the second on visit 20, and release on visit 39 counting initialization as visit 1. No child is allocated. For XSharp and HunterBaseStudio, retain the alias pair separately from type 0 IDs $10 and $11, which share a different bridge at $80:F50E. The scripts depend on the current stage, so the same requests can even end without a map write.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Slot direct page | +$00 | 1 | Item header at $1518 plus $30 per slot. Inactive when zero. Bit 7 permits dispatch under the restricted scan. | `80:DAA8`, `80:DACA`, `80:DACE`, `02:D92A` |
| Slot direct page | +$01 | 1 | Main byte offset. Zero sets up the first descriptor, two dispatches phases, four clears the record. | `01:EA58`, `01:EA65`, `01:EB15`, `02:D92A` |
| Slot direct page | +$02 | 1 | Secondary byte offset. Contact and request phases alternate at 0, 2, 4 and 6. | `01:EA70`, `01:EA8C`, `01:EAB1`, `01:EAF5`, `02:D92C` |
| Slot direct page | +$03 | 1 | One-time setup latch for each timed pass. Cleared when the first pass reaches index zero and again on release. | `01:EA98`, `01:EA9C`, `01:EAB3`, `01:EAF8`, `01:EAFC`, `02:D92C` |
| Slot direct page | +$05 | 2 | Integer world X in pixels. The contact center changes independently of this fixed patch origin. | `01:EAC1`, `01:EB23` |
| Slot direct page | +$08 | 2 | Integer world Y in pixels. Both passes add signed byte offsets to the same anchor. | `01:EAD7`, `01:EB39` |
| Slot direct page | +$0A | 1 | Type 0 selector. The shared handler does not branch on the alias or read a separate subtype. | `80:DB00`, `80:DB02` |
| Slot direct page | +$20 | 2 | Word offset into bank $06 for the item contact rectangle. On first contact $D83F replaces $D83B. | `01:EA6C`, `01:EA93`, `04:CC5D`, `04:CC95` |
| Slot direct page | +$26 | 1 | Unsigned countdown in visits to the current timed phase. Start at 1, decrement before testing, reload 8. Requests occur on visits 1, 9 and 17 after setup. | `01:EAA4`, `01:EAA7`, `01:EAB7`, `01:EB04`, `01:EB07`, `01:EB19` |
| Slot direct page | +$27 | 1 | Byte index, seeded with 3 before descending through 2, 1, 0 and with $FF before ascending through 0, 1, 2. | `01:EAA0`, `01:EAAB`, `01:EAC6`, `01:EB00`, `01:EB0B`, `01:EB28` |
| Absolute work RAM | $002C | 2 | Horizontal origin word retained by the patch writer. | `01:EAC3`, `01:EB25` |
| Absolute work RAM | $002E | 2 | Adjusted vertical origin word retained by the patch writer. | `01:EAD9`, `01:EB3B` |
| Absolute work RAM | $1FAE | 1 | Current stage index. Doubled after masking and used with the relative table at $05:E739. | `02:C426`, `02:C429`, `02:C42C`, `02:C42F` |
| Signed displacement table | $06:D843 | 3 | Three adjacent byte offsets of minus 16, zero and plus 16 pixels. A16 loads overlap, and the mask drops the high byte even at the last index. | `01:EAC8`, `01:EACB`, `01:EB2A`, `01:EB2D` |
| Slot direct page | +$11 | 1 | Bit 6 reflects the horizontal center adjustment. The two offsets are minus 16 and plus 80 pixels when clear, plus 16 and minus 80 when set. | `04:CC8D`, `04:CC8F`, `04:CCDC`, `04:CCDE` |
| Item rectangles | $06:D83B | 8 | Two four-byte records, each with signed center offsets followed by half-width and half-height. Y offset is zero, horizontal offsets differ by 96 pixels and each half-size is 8 by 20. | `01:EA6C`, `01:EA93`, `04:CC9C`, `04:CCA7`, `04:CCCE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4B7` | `09 F5` | `80` | `80:F509` | `80:DB04` | Type 0 ID $0E enters the common bridge in bank $80. |
| `80:F4B9` | `09 F5` | `80` | `80:F509` | `80:DB04` | Type 0 ID $0F uses the very same bridge. |
| `01:EA5D` | `63 EA` | `01` | `01:EA63` | `01:EA5A` | Prime the first region and fall through. |
| `01:EA5F` | `70 EA` | `01` | `01:EA70` | `01:EA5A` | Run the current phase. |
| `01:EA61` | `48 EB` | `01` | `01:EB48` | `01:EA5A` | Release the item after both passes. |
| `01:EA75` | `7D EA` | `01` | `01:EA7D` | `01:EA72` | Wait for contact with descriptor $D83B. |
| `01:EA77` | `98 EA` | `01` | `01:EA98` | `01:EA72` | Step through patch 9. |
| `01:EA79` | `E6 EA` | `01` | `01:EAE6` | `01:EA72` | Wait for contact with descriptor $D83F. |
| `01:EA7B` | `F8 EA` | `01` | `01:EAF8` | `01:EA72` | Step through patch 10. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Dispatch normal records after saving position. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Negative headers enter the common dispatch after the snapshot. |
| `80:F50A` | `58 EA 01` | encoded | `01:EA58` | `80:F509` | Call the bank $01 dispatcher without replacing the slot direct page. |
| `01:EA83` | `5C CC 04` | encoded | `04:CC5C` | `01:EA82` | Run the shared carry-returning overlap test for the first region. |
| `01:EAE0` | `11 C4 02` | encoded | `02:C411` | `01:EADF` | Enter the stage patch writer with selector 9 and the two supplied origins. It restores A16 and X8. |
| `01:EAEC` | `5C CC 04` | encoded | `04:CC5C` | `01:EAEB` | Run the overlap test using the second descriptor installed by the first hit. |
| `01:EB42` | `11 C4 02` | encoded | `02:C411` | `01:EB41` | Enter the same stage patch service with selector 10. It restores A16 and X8. |
| `01:EB49` | `28 D9 02` | encoded | `02:D928` | `01:EB48` | Tail-call the local clear portion of the shared service. This skips the source rearm logic at $02:D917. |
| `01:EA6A` | `3B D8` | `06` | `06:D83B` | `01:EA69` | The initial word constant stored in +$20 selects the first data-bank contact box. |
| `01:EA91` | `3F D8` | `06` | `06:D83F` | `01:EA90` | The second immediate word stored in +$20 selects the replacement contact box. |
| `05:E7A9` | `25 ED` | `05` | `05:ED25` | `02:C433` | Conditional lookup only. Stage 7 selector 9, second layer, one four-cell horizontal run. |
| `05:E7AB` | `2E ED` | `05` | `05:ED2E` | `02:C433` | Conditional lookup only. Stage 7 selector 10, second layer, one four-cell horizontal run. |
| `05:E7CD` | `72 EE` | `05` | `05:EE72` | `02:C433` | Conditional lookup only. Stage $0A selector 9, foreground, three ten-cell horizontal runs at Y offsets 0, 16 and 32. |
| `05:E7CF` | `89 EE` | `05` | `05:EE89` | `02:C433` | Conditional lookup only. Stage $0A selector 10, foreground, immediate terminator with no cells requested. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DAA0

Iterate sixteen type 0 records of $30 bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Begin at $1518.
80:DAA5  16   8   TCD               ; Put the current slot in D.
80:DAA6  16   8   SEP #$30          ; Establish byte accumulator and indices before testing activity.
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF      ; Skip empty entries.
80:DAAC   8   8   JSR $DAF0         ; Dispatch normal records after saving position.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; A change to the scan restriction can affect subsequent slots.
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Advance in $30-byte increments.
80:DABA  16   8   CMP #$1818
80:DABD  16   8   BCC $80:DAA5      ; Stop before $1818.
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAC2

Restricted scan path for records with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518
80:DAC7  16   8   TCD
80:DAC8  16   8   SEP #$30
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD      ; Skip inactive entries.
80:DACE   8   8   BPL $80:DAD5      ; A positive active header bypasses the following handler call.
80:DAD0   8   8   JSR $DAFA         ; Negative headers enter the common dispatch after the snapshot.
80:DAD3   8   8   BRA $80:DADD      ; Advance to the restricted loop increment.
```

### 80:DAF0

Save coordinates only on the normal path and clear one flag on either path.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save integer X in +$22.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save integer Y in +$24.
80:DAFA  16   8   SEP #$20          ; The restricted path can enter here with A8. Both paths use X8.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear bit 7 of +$0E.
```

### 80:DB00

Select a type 0 handler from the item pool in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:DB00   8   8   LDA $0A           ; Read the ID with the slot direct page active and byte widths established by the scan.
80:DB02   8   8   ASL A             ; Double the ID to obtain a byte index. IDs $0E and $0F select offsets $1C and $1E.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Both program-bank words point to $F509. There is no range guard here.
```

### 80:F509

Both selectors share one bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F509   8   8   JSL $01EA58       ; Call the bank $01 dispatcher without replacing the slot direct page.
80:F50D   8   8   RTS               ; Return to the item scan after the long return.
```

### 01:EA58

Index the top-level state with no additional scaling.

```asm
; Source    M   X   Instruction       Interpretation
01:EA58   8   8   LDX $01           ; X8 takes the even byte directly from +$01.
01:EA5A   8   8   JMP ($EA5D,X)     ; Transfer through three bank $01 words for offsets 0, 2 and 4.
```

### 01:EA63

Initialize the active handler and fall into its secondary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:EA63   8   8   LDA #$02
01:EA65   8   8   STA $01           ; Store main state 2.
01:EA67   8   8   REP #$20
01:EA69  16   8   LDA #$D83B
01:EA6C  16   8   STA $20           ; Write the first 16-bit descriptor offset. Neither secondary state nor timer is cleared here.
01:EA6E  16   8   SEP #$20          ; Restore A8 before falling through.
```

### 01:EA70

Select the contact or patch phase.

```asm
; Source    M   X   Instruction       Interpretation
01:EA70   8   8   LDX $02           ; Load the unscaled byte from +$02.
01:EA72   8   8   JMP ($EA75,X)     ; Four local words cover offsets 0, 2, 4 and 6. The caller must initialize +$02 and +$03 correctly.
```

### 01:EA7D

Test the first descriptor against the player object.

```asm
; Source    M   X   Instruction       Interpretation
01:EA7D   8   8   REP #$10
01:EA7F   8  16   LDX #$09D8        ; Pass the player base as a 16-bit index while D still selects the item.
01:EA82   8  16   JSL $04CC5C       ; Run the shared carry-returning overlap test for the first region.
01:EA86   8  16   SEP #$10          ; Return X to byte mode without changing carry.
01:EA88   8   8   BCC $01:EA97      ; On a miss leave the phase unchanged.
01:EA8A   8   8   LDA #$02
01:EA8C   8   8   STA $02           ; On a hit schedule the descending pass.
01:EA8E   8   8   REP #$20
01:EA90  16   8   LDA #$D83F
01:EA93  16   8   STA $20           ; Replace the first descriptor with $D83F before the first patch.
01:EA95  16   8   SEP #$20
01:EA97   8   8   RTL               ; No timer is started on this contact visit.
```

### 01:EA98

Seed a descending pass once.

```asm
; Source    M   X   Instruction       Interpretation
01:EA98   8   8   LDX $03
01:EA9A   8   8   BNE $01:EAA7      ; A nonzero latch goes directly to the countdown.
01:EA9C   8   8   INC $03           ; Mark the pass initialized.
01:EA9E   8   8   LDA #$03
01:EAA0   8   8   STA $27           ; Seed 3 for a decrement before each lookup.
01:EAA2   8   8   LDA #$01
01:EAA4   8   8   STA $26           ; Give the first request a one-visit delay.
01:EAA6   8   8   RTL               ; Return without issuing a request on setup.
```

### 01:EAA7

Send three requests for patch 9 in descending index order.

```asm
; Source    M   X   Instruction       Interpretation
01:EAA7   8   8   DEC $26
01:EAA9   8   8   BNE $01:EAE5      ; A nonzero delay skips all request work.
01:EAAB   8   8   DEC $27           ; Index sequence 2, 1, 0.
01:EAAD   8   8   BNE $01:EAB5      ; Indices 2 and 1 leave the active phase unchanged.
01:EAAF   8   8   LDA #$04
01:EAB1   8   8   STA $02           ; Index 0 schedules the next contact check before submitting this final request.
01:EAB3   8   8   STZ $03           ; Clear the setup latch for later reuse.
01:EAB5   8   8   LDA #$08
01:EAB7   8   8   STA $26           ; Reload eight even on the final step.
01:EAB9   8   8   LDA #$0C
01:EABB   8   8   JSL $018000       ; Issue control request $0C on each step.
01:EABF   8   8   REP #$20
01:EAC1  16   8   LDA $05
01:EAC3  16   8   STA $002C         ; Preserve integer world X as the absolute patch origin.
01:EAC6  16   8   LDX $27           ; X remains byte-wide despite A16.
01:EAC8  16   8   LDA $D843,X       ; Fetch a word at a byte stride in data bank $06.
01:EACB  16   8   AND #$00FF        ; Discard the adjacent high byte.
01:EACE  16   8   BIT #$0080
01:EAD1  16   8   BEQ $01:EAD6      ; A nonnegative byte needs no extension.
01:EAD3  16   8   ORA #$FF00        ; Convert $F0 to the signed word for minus 16.
01:EAD6  16   8   CLC
01:EAD7  16   8   ADC $08           ; Add the relative displacement to the unchanged slot Y.
01:EAD9  16   8   STA $002E         ; Save Y plus 16, Y and Y minus 16 across the three requests.
01:EADC  16   8   LDA #$0009
01:EADF  16   8   JSL $02C411       ; Enter the stage patch writer with selector 9 and the two supplied origins. It restores A16 and X8.
01:EAE3  16   8   SEP #$20          ; Restore A8 for the parent.
01:EAE5   8   8   RTL
```

### 01:EAE6

Wait for contact with the replacement region.

```asm
; Source    M   X   Instruction       Interpretation
01:EAE6   8   8   REP #$10
01:EAE8   8  16   LDX #$09D8        ; Use the same player base with 16-bit X.
01:EAEB   8  16   JSL $04CC5C       ; Run the overlap test using the second descriptor installed by the first hit.
01:EAEF   8  16   SEP #$10
01:EAF1   8   8   BCC $01:EAF7      ; Keep waiting while carry is clear.
01:EAF3   8   8   LDA #$06
01:EAF5   8   8   STA $02           ; On a hit select phase 6 for the next update. There is no explicit leave-and-reenter requirement.
01:EAF7   8   8   RTL
```

### 01:EAF8

Prepare the ascending pass.

```asm
; Source    M   X   Instruction       Interpretation
01:EAF8   8   8   LDX $03
01:EAFA   8   8   BNE $01:EB07      ; Repeated visits branch to the countdown.
01:EAFC   8   8   INC $03           ; Set the private initialization latch.
01:EAFE   8   8   LDA #$FF
01:EB00   8   8   STA $27           ; Start at $FF. The first increment wraps to zero.
01:EB02   8   8   LDA #$01
01:EB04   8   8   STA $26           ; A delay of one makes the next visit issue the first request.
01:EB06   8   8   RTL
```

### 01:EB07

Send three requests for patch 10 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
01:EB07   8   8   DEC $26
01:EB09   8   8   BNE $01:EB47      ; A nonzero delay returns without a patch.
01:EB0B   8   8   INC $27           ; Advance the byte through 0, 1, 2.
01:EB0D   8   8   LDA $27
01:EB0F   8   8   CMP #$02
01:EB11   8   8   BNE $01:EB17      ; Indices other than 2 continue the pass.
01:EB13   8   8   LDA #$04
01:EB15   8   8   STA $01           ; Schedule main state 4 before the last request. This does not cancel the current write.
01:EB17   8   8   LDA #$08
01:EB19   8   8   STA $26           ; Reload eight visits.
01:EB1B   8   8   LDA #$0C
01:EB1D   8   8   JSL $018000       ; Repeat control request $0C on each step.
01:EB21   8   8   REP #$20
01:EB23  16   8   LDA $05
01:EB25  16   8   STA $002C         ; Supply the same integer X as before.
01:EB28  16   8   LDX $27
01:EB2A  16   8   LDA $D843,X       ; Read the same signed byte table in the opposite direction.
01:EB2D  16   8   AND #$00FF        ; Retain only the indexed byte.
01:EB30  16   8   BIT #$0080
01:EB33  16   8   BEQ $01:EB38      ; Bypass extension for zero and positive offsets.
01:EB35  16   8   ORA #$FF00        ; Extend the negative value to a word.
01:EB38  16   8   CLC
01:EB39  16   8   ADC $08
01:EB3B  16   8   STA $002E         ; Save Y minus 16, Y and Y plus 16 in order.
01:EB3E  16   8   LDA #$000A
01:EB41  16   8   JSL $02C411       ; Enter the same stage patch service with selector 10. It restores A16 and X8.
01:EB45  16   8   SEP #$20          ; Restore A8 for the item scan.
01:EB47   8   8   RTL
```

### 01:EB48

Retire on the visit after the final request.

```asm
; Source    M   X   Instruction       Interpretation
01:EB48   8   8   JML $02D928       ; Tail-call the local clear portion of the shared service. This skips the source rearm logic at $02:D917.
```

### 02:D928

Clear local words and return directly to the bridge.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear occupancy and main state.
02:D92C  16   8   STZ $02           ; Clear both secondary state bytes.
02:D92E  16   8   STZ $0E           ; Clear two flag bytes. The descriptor and timer are outside these stores.
02:D930  16   8   SEP #$20          ; Set A8 before the long return. This entry leaves the caller's X8 unchanged.
02:D932   8   8   RTL
```

### 04:CC5C

Reject contact when the item descriptor is absent.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Load the word offset in the slot.
04:CC5F   8  16   BNE $04:CC64      ; Continue for a nonzero offset.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Return clear carry on a missing offset.
04:CC63   8  16   RTL
```

### 04:CC64

Apply the same check to the supplied player base.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Read the player descriptor at $09D8 plus $20.
04:CC67   8  16   BNE $04:CC6C      ; Require both descriptors to proceed.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; Clear carry on a missing player box.
04:CC6B   8  16   RTL
```

### 04:CC87

Combine the horizontal and vertical half-extents after caching the attributes.

```asm
; Source    M   X   Instruction       Interpretation
04:CC87   8  16   LDA $0011,X       ; Read the player's orientation byte.
04:CC8A   8  16   STA $0008
04:CC8D   8  16   LDA $11           ; Read the item's own orientation byte.
04:CC8F   8  16   STA $0009         ; Save the item flags in absolute scratch $0009.
04:CC92   8  16   LDY $0020,X
04:CC95   8  16   LDX $20           ; Use X for the item descriptor and Y for the player descriptor.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Set D to zero for scratch.
04:CC9C   8  16   LDA $0002,X       ; Item half-width is 8 for both boxes.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Combine half-widths in A8.
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; Item half-height is 20 for both boxes.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y       ; Combine half-heights in A8.
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21
```

### 04:CCCE

Apply the orientation bit to the signed horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:CCCE  16  16   LDA $0000,X       ; Read the low byte at the item descriptor.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC      ; Only the first offset, minus 16, needs sign extension.
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08           ; The high byte at $09 supplies item bit 6 to V.
04:CCDE  16  16   BVC $04:CCE4      ; A clear bit keeps the signed displacement. A set bit negates it.
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add the signed offset to the cached item X.
```

### 04:CCF6

Test the horizontal distance before computing vertical contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Compare summed half-widths to the absolute center separation.
04:CCFB  16  16   INC A             ; Increment the penetration value without changing carry.
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00
04:CD08  16  16   BCC $04:CD5F      ; A borrow rejects contact. Equality proceeds to the Y test.
```

### 04:CD4D

Complete the vertical test and restore the caller's register widths.

```asm
; Source    M   X   Instruction       Interpretation
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Compare summed half-heights to absolute Y distance. Equality keeps carry set.
04:CD52  16  16   INC A
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02
04:CD5F  16  16   SEP #$20          ; The horizontal failure path also enters this cleanup with carry clear.
04:CD61   8  16   PLD               ; Restore the slot direct page.
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; Return carry to the phase handler with A8 and X16.
```

### 02:C411

Decode the stage-specific request at the caller's A16 and X8 widths.

```asm
; Source    M   X   Instruction       Interpretation
02:C411  16   8   PHP               ; Save status before forcing byte widths.
02:C412  16   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector byte to a byte offset of 18 or 20.
02:C419   8   8   TAY
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Use data bank $05 for the script directory.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Set direct page to zero to use the supplied absolute origins.
02:C424   8   8   REP #$31
02:C426  16  16   LDA $1FAE         ; Read and mask the stage ID.
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the relative stage index to the doubled selector.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Fetch the bank $05 word from the resulting address without a selector bounds check.
02:C436  16  16   STA $20           ; Install the script word in interpreter scratch.
```

### 02:C44E

Select the destination layer.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Layer byte 1 sets carry while 2 clears it.
02:C44F  16  16   BCS $02:C460      ; The foreground path retains X zero.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE
02:C45D  16  16   LDX #$7E00        ; The other path selects a $7E00 offset.
02:C460  16  16   STX $28           ; Save the destination layer offset.
```

### 02:C473

Decode the command length and direction.

```asm
; Source    M   X   Instruction       Interpretation
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Retain the low seven bits of the control byte.
02:C478  16  16   BEQ $02:C4EB      ; A terminator ends interpretation even when a layer byte was present.
02:C47A  16  16   LSR A             ; Controls $88 and $94 yield 4 and 10 cells respectively.
02:C47B  16  16   BCC $02:C486      ; Carry clear selects horizontal stepping in these examples.
```

### 02:C4EB

Restore the caller after the final control byte.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore data bank and direct page.
02:C4EC  16  16   PLD
02:C4ED  16  16   PLP               ; Restore the saved status from the 16-bit selector call.
```

### 02:C4EE

Return with the original caller widths.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE  16   8   RTL               ; Both call sites then explicitly force byte A.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-event-1b.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-boss-door.md`

## Open questions

- No spawning path or live stage assignment was established for either alias. Stage 7 and $0A script lookups below illustrate the directory, without assigning the controller to either stage.
- Timing is counted in eligible dispatches. A missing player descriptor, a failed contact or a held item can extend the wait. Setup assumes clean secondary state bytes. No runtime observations were made.
- The geometry assumes the usual data bank $06 and the current item orientation. The visible effect, screen updates and a specific gameplay name remain unresolved.
