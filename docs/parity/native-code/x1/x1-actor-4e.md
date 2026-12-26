# X1 — Capsule overlay $4E and the two award updates

X1 USA family 3 has zero direct $4E placements. Its $4D capsule parent requests an incoming overlay at countdown $14 and an outgoing one after a separate wait expires. The first free actor receives the direction and a stage-derived part index. Each incoming update with flag $40 reasserts ownership and performs the part-specific side effect. Ordinary arms, body and legs increment an auxiliary slot byte each time. Stage $03 reuses the arms mask and sets the Hadouken bit. XSharp carries both requests through its overlay controller and effect callback. The four sequence table entries converge at $AF:B115. Counting the first active update as one, the duration and flag bytes yield incoming requests at 64 and 65, retirement selection at 68, and outgoing retirement selection at 13 with no request. The four family 3 parent tuples in decimal (stage, index, type, ID, parameter, X, Y) are (3,108,3,77,0,4844,2386), (4,15,3,77,0,2363,659), (5,77,3,77,0,4040,720) and (8,30,3,77,0,2528,624). The separate $87:FB40 route can create a $4D dynamically. Its body ownership test agrees with the stage 2 part mapping.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Child direct page | +$00 | 1 | Occupancy byte. The allocator tests both this byte and +$01 before the spawner increments this byte. | `82:8326`, `87:CED6`, `80:D508`, `82:839A` |
| Child direct page | +$01 | 1 | Byte offset in the phase table. Values 0, 2 and 4 initialize, update and retire. | `87:D012`, `87:D01F`, `87:D0A3`, `82:839A` |
| Child direct page | +$02 | 1 | Animation startup latch. The standard release clears it. The allocator tests only the previous word and does not initialize this latch itself. | `87:D082`, `87:D086`, `82:839C` |
| Child direct page | +$03 | 1 | Direction copied from absolute scratch. Zero starts incoming and one starts outgoing. | `87:CEE1`, `87:D088`, `87:D092`, `82:839C` |
| Child direct page | +$05 | 2 | Player integer X sampled once during initialization. | `87:D056`, `82:80B7` |
| Child direct page | +$08 | 2 | Player integer Y minus 64, sampled once. | `87:D051`, `82:80C6` |
| Child direct page | +$0A | 1 | Actor ID $4E within this dispatch pool. | `87:CEDB`, `80:D556` |
| Child direct page | +$0B | 1 | Part index 0 helmet, 1 arms or Hadouken, 2 body, 3 legs. Different lookups use the index or twice its value. | `87:CEED`, `87:D02B`, `87:D058`, `87:D071`, `87:D0AD`, `87:D0BD` |
| Child direct page | +$0E | 1 | Visibility byte set to $81 inside the biased camera rectangle or zero outside. | `82:80D6`, `82:80DD`, `80:D554` |
| Child direct page | +$0F | 1 | Marker flags. Bit 0 switches the selector, bit 6 requests the award, and bit 7 schedules retirement. | `84:8F44`, `87:D06C`, `87:D09D`, `87:D0A5` |
| Child direct page | +$10 | 1 | Initially $7C, overwritten by the part-specific selector when bit 0 is set. | `87:D036`, `87:D078` |
| Child direct page | +$11 | 1 | Working attributes restored every active pass and masked on award updates. | `87:D045`, `87:D067`, `87:D0AB` |
| Child direct page | +$13 | 1 | Current duration in active updates. A decrement to zero loads the next record. | `84:8F3E`, `84:8EEE` |
| Child direct page | +$14 | 2 | Sequence cursor in bank $AF for these four selectors. Three-byte entries supply a duration and flags. | `84:8F20`, `84:8F34`, `84:8F38`, `84:8EF8` |
| Child direct page | +$16 | 1 | Selector for the three-byte timing pointer table. | `87:D032`, `84:8F0E` |
| Child direct page | +$31 | 2 | Part word loaded from $86:D3C5 + 2*part. The four values are $B19C, $B1ED, $B23E and $B28F. | `87:D05F`, `87:D062` |
| Child direct page | +$34 | 1 | Saved combination of player attribute bits and the indexed bank $7F byte. | `87:D047`, `87:D065` |
| Capsule parent direct page | +$02 | 1 | Substate offset. Contact changes six to eight. | `87:CAE2`, `87:CB53`, `87:CCA0` |
| Capsule parent direct page | +$03 | 1 | Acquisition step offset while substate is eight. The overlay uses a separate record. | `87:CCA2`, `87:CCB2`, `87:CCCB`, `87:CD2A`, `87:CD54`, `87:CD76`, `87:CDA1` |
| Capsule parent direct page | +$33 | 1 | Predecremented step countdown. Incoming spawns at $14 remaining, outgoing at zero after the 30-update wait. | `87:CCEA`, `87:CD24`, `87:CD2E`, `87:CD4E`, `87:CD5B`, `87:CD70`, `87:CD7A`, `87:CD9B` |
| Low WRAM | $0000 | 1 | Direction saved across the allocator. Absolute addressing keeps this distinct from occupancy. | `87:CECD`, `87:CEDE` |
| Low WRAM | $1F7A | 1 | Stage byte selects a part and distinguishes the special arms route during the award. | `87:CA86`, `87:CEE4`, `87:D0D2` |
| Low WRAM | $1F7E | 1 | Visit count capped at five for the qualifying route. The special award sets bit 7. | `87:CA8D`, `87:CA93`, `87:CA9C`, `87:D0DB` |
| Low WRAM | $1F99 | 1 | Ownership byte. Part masks $01, $02, $04 and $08 are ORed here. The stage $03 gate also requires the whole byte set. | `87:CA9F`, `87:CABF`, `87:D0B2`, `87:FC44` |
| Low WRAM | $0BBE | 1 | Helmet route writes $18. | `87:D0CE` |
| Auxiliary records at $0C38, $0C58 and $0C78 | +$00 | 1 | Incremented on each matching award. No preceding free-slot test or edge detection. | `87:D0DF`, `87:D0F1`, `87:D105` |
| Auxiliary records at $0C38, $0C58 and $0C78 | +$01 | 1 | Clear the selected record phase. | `87:D0E8`, `87:D0FC`, `87:D110` |
| Auxiliary records at $0C38, $0C58 and $0C78 | +$0A | 1 | Cleared on each award. | `87:D0E2`, `87:D0F4`, `87:D108` |
| Auxiliary records at $0C38, $0C58 and $0C78 | +$0B | 1 | Subtype zero for arms, one for body, two for legs. | `87:D0E5`, `87:D0F9`, `87:D10D` |
| Auxiliary records at $0C38, $0C58 and $0C78 | +$10 | 1 | Shared constant $5D. | `87:D0ED`, `87:D101`, `87:D115` |
| ROM bank $86 | $D362 | 9 | Stage bytes 0 through 8 map to FF FF 02 01 01 00 FF FF 03. Only valid stage indices should reach the four-part tables. | `87:CAB9`, `87:CEEA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F98D` | `48 FB` | `80` | `80:FB48` | `80:D55A` | Capsule parent slot $4D. |
| `80:F98F` | `4D FB` | `80` | `80:FB4D` | `80:D55A` | Overlay slot $4E at $F8F3 + 2*$4E. |
| `80:FB49` | `7B CA 87` | encoded | `87:CA7B` | `80:FB48` | Parent phase entry. |
| `80:FB4E` | `12 D0 87` | encoded | `87:D012` | `80:FB4D` | Overlay phase entry. |
| `80:F688` | `40 FB 87` | encoded | `87:FB40` | `80:F687` | Separate spawner bridge. |
| `87:FB4D` | `1E FC` | `87` | `87:FC1E` | `87:FB42` | Spawner phase eight allocates $4D. |
| `87:FB4F` | `44 FC` | `87` | `87:FC44` | `87:FB42` | Spawner phase ten waits for body ownership. |
| `87:CA80` | `86 CA` | `87` | `87:CA86` | `87:CA7D` | Parent phase zero checks eligibility. |
| `87:CA82` | `16 CB` | `87` | `87:CB16` | `87:CA7D` | Parent phase two reaches the contact dispatch. |
| `87:CA84` | `4F CE` | `87` | `87:CE4F` | `87:CA7D` | Parent phase four. |
| `87:CB66` | `84 CC` | `87` | `87:CC84` | `87:CB55` | Contact substate. |
| `87:CB68` | `B2 CC` | `87` | `87:CCB2` | `87:CB55` | Acquisition substate. |
| `87:CCB7` | `C9 CC` | `87` | `87:CCC9` | `87:CCB4` | Acquisition step offset 0. |
| `87:CCB9` | `24 CD` | `87` | `87:CD24` | `87:CCB4` | Acquisition step offset 2. |
| `87:CCBB` | `49 CD` | `87` | `87:CD49` | `87:CCB4` | Acquisition step offset 4. |
| `87:CCBD` | `6B CD` | `87` | `87:CD6B` | `87:CCB4` | Acquisition step offset 6. |
| `87:CCBF` | `9B CD` | `87` | `87:CD9B` | `87:CCB4` | Acquisition step offset 8. |
| `87:CCC1` | `AD CD` | `87` | `87:CDAD` | `87:CCB4` | Acquisition step offset 10. |
| `87:CCC3` | `BE CD` | `87` | `87:CDBE` | `87:CCB4` | Acquisition step offset 12. |
| `87:CCC5` | `ED CD` | `87` | `87:CDED` | `87:CCB4` | Acquisition step offset 14. |
| `87:CCC7` | `40 CE` | `87` | `87:CE40` | `87:CCB4` | Acquisition step offset 16. |
| `87:CD64` | `CD CE` | `87` | `87:CECD` | `87:CD63` | Incoming request. |
| `87:CDAA` | `CD CE` | `87` | `87:CECD` | `87:CDA9` | Outgoing request. |
| `87:CED1` | `21 83 82` | encoded | `82:8321` | `87:CED0` | Common actor search. |
| `87:D017` | `1D D0` | `87` | `87:D01D` | `87:D014` | Initialize. |
| `87:D019` | `65 D0` | `87` | `87:D065` | `87:D014` | Active update. |
| `87:D01B` | `B9 D0` | `87` | `87:D0B9` | `87:D014` | Retire. |
| `87:D06A` | `82 D0` | `87` | `87:D082` | `87:D069` | Marker processing. |
| `87:D095` | `07 8F 84` | encoded | `84:8F07` | `87:D094` | Select the initial timing sequence. |
| `87:D09A` | `EA 8E 84` | encoded | `84:8EEA` | `87:D099` | Advance or hold the sequence. |
| `87:D0BA` | `98 83 82` | encoded | `82:8398` | `87:D0B9` | Release. |
| `87:D0C4` | `CC D0` | `87` | `87:D0CC` | `87:D0C1` | Helmet. |
| `87:D0C6` | `D2 D0` | `87` | `87:D0D2` | `87:D0C1` | Arms or Hadouken. |
| `87:D0C8` | `F1 D0` | `87` | `87:D0F1` | `87:D0C1` | Body. |
| `87:D0CA` | `05 D1` | `87` | `87:D105` | `87:D0C1` | Legs. |
| `AF:A05A` | `15 B1 AF` | encoded | `AF:B115` | `84:8F1C` | Timing table for part 0. The bank byte comes from $84:8F24. |
| `AF:A186` | `15 B1 AF` | encoded | `AF:B115` | `84:8F1C` | Timing table for part 1. The bank byte comes from $84:8F24. |
| `AF:A0B7` | `15 B1 AF` | encoded | `AF:B115` | `84:8F1C` | Timing table for part 2. The bank byte comes from $84:8F24. |
| `AF:A09F` | `15 B1 AF` | encoded | `AF:B115` | `84:8F1C` | Timing table for part 3. The bank byte comes from $84:8F24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Set up the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 into the low accumulator byte.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB installs the value used for absolute high-address data. Indexed code vectors use the program bank.
```

### 80:D500

Walk fifteen $40-byte actor records in increasing order.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First direct page is $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Normalize both widths before each slot.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive slots. A new child ahead of its parent can run this pass. An earlier slot must wait.
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21          ; Recover a wide accumulator regardless of the handler return width.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; Stop before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot integer coordinates and dispatch family 3.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old horizontal coordinate.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the old vertical coordinate.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:D556   8   8   LDA $0A           ; Read the actor ID, double it in eight bits and transfer it to X.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Bank $80 word vectors at $F8F3 plus $9A for the capsule or $9C for the overlay.
```

### 80:FB48

Family 3 parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB48   8   8   JSL $87CA7B       ; Long call with D still on the $4D record.
80:FB4C   8   8   RTS               ; Complete the slot JSR.
```

### 80:FB4D

Family 3 child bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB4D   8   8   JSL $87D012       ; Long call on the $4E direct page.
80:FB51   8   8   RTS               ; RTS works even after a wide accumulator return from initialization.
```

### 87:CA7B

Select the capsule phase.

```asm
; Source    M   X   Instruction       Interpretation
87:CA7B   8   8   LDX $01           ; Read an even phase from +$01.
87:CA7D   8   8   JMP ($CA80,X)     ; Index bank $87 vectors by byte offset.
```

### 87:CA86

Check the special stage and its visit gate.

```asm
; Source    M   X   Instruction       Interpretation
87:CA86   8   8   LDX $1F7A
87:CA89   8   8   CPX #$03
87:CA8B   8   8   BNE $87:CAB9      ; Other stages use the ordinary ownership test.
87:CA8D   8   8   LDA $1F7E
87:CA90   8   8   BMI $87:CAC4      ; An existing bit 7 suppresses this capsule.
87:CA92   8   8   INC A
87:CA93   8   8   STA $1F7E         ; Increment the stored attempt count before testing.
87:CA96   8   8   CMP #$05
87:CA98   8   8   BCC $87:CAC4      ; Reject below five and clamp qualifying counts to five.
87:CA9A   8   8   LDA #$05
87:CA9C   8   8   STA $1F7E
87:CA9F   8   8   LDA $1F99
87:CAA2   8   8   AND $1F9C
87:CAA5   8   8   CMP #$FF
87:CAA7   8   8   BNE $87:CAC4      ; The bytes at $1F99 and $1F9C must both be $FF.
87:CAA9   8   8   BIT $1F7C
87:CAAC   8   8   BVC $87:CAC4      ; Require bit 6 of $1F7C.
87:CAAE   8   8   LDA $0BCF
87:CAB1   8   8   AND #$7F
87:CAB3   8   8   CMP #$20
87:CAB5   8   8   BNE $87:CAC4      ; Low seven bits of $0BCF must equal $20.
87:CAB7   8   8   BRA $87:CAC8      ; Proceed to common initialization.
```

### 87:CAB9

Apply the ordinary stage mask and remove rejected capsules.

```asm
; Source    M   X   Instruction       Interpretation
87:CAB9   8   8   LDY $D362,X       ; Index $86:D362 with the stage.
87:CABC   8   8   LDA $D3D5,Y       ; Look up a one-bit mask from $86:D3D5.
87:CABF   8   8   AND $1F99
87:CAC2   8   8   BEQ $87:CAC8      ; Accept an unowned part.
87:CAC4   8   8   JML $828398       ; All refusals use the common release routine.
```

### 87:CAC8

Start an accepted capsule.

```asm
; Source    M   X   Instruction       Interpretation
87:CAC8   8   8   JSL $82827D       ; The setup helper writes +$01 = $02.
```

### 82:827D

Common setup prefix used by the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Select the active phase on the caller direct page.
```

### 87:CB53

Active capsule substate dispatch after collision processing.

```asm
; Source    M   X   Instruction       Interpretation
87:CB53   8   8   LDX $02           ; Read the even offset at +$02 after SEP #$20 at $87:CB51.
87:CB55   8   8   JSR ($CB60,X)     ; Execute the bank $87 substate for contact or acquisition.
87:CB58   8   8   JSL $848FCA
87:CB5C   8   8   JML $82808F       ; Finish through the common actor tail.
```

### 87:CC84

Trigger the acquisition sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:CC84   8   8   LDX $03
87:CC86   8   8   BNE $87:CC90      ; Select the contact animation once.
87:CC88   8   8   INC $03
87:CC8A   8   8   LDA #$02
87:CC8C   8   8   JSL $848F07
87:CC90   8   8   LDA #$3A
87:CC92   8   8   STA $20
87:CC94   8   8   LDA #$D3
87:CC96   8   8   STA $21
87:CC98   8   8   JSL $849B03       ; Invoke the contact test with +$20 set to $D33A.
87:CC9C   8   8   BEQ $87:CCAD      ; No match skips acquisition.
87:CC9E   8   8   LDA #$08
87:CCA0   8   8   STA $02           ; Enter the acquisition substate at offset $08.
87:CCA2   8   8   STZ $03           ; Start its internal step at zero.
87:CCA4   8   8   STA $1F49         ; Publish $08 to three scene bytes.
87:CCA7   8   8   STA $0BD8
87:CCAA   8   8   STA $1F3B
87:CCAD   8   8   JSL $848EEA
87:CCB1   8   8   RTS
```

### 87:CCB2

Dispatch the acquisition step.

```asm
; Source    M   X   Instruction       Interpretation
87:CCB2   8   8   LDX $03
87:CCB4   8   8   JMP ($CCB7,X)     ; Use +$03 directly as an even offset in the $87:CCB7 word table.
```

### 87:CCC9

Acquisition entry and player alignment.

```asm
; Source    M   X   Instruction       Interpretation
87:CCC9   8   8   LDA #$02
87:CCCB   8   8   STA $03           ; Advance to offset $02.
87:CCCD   8   8   STZ $1F49
87:CCD0   8   8   REP #$20
87:CCD2  16   8   LDA $05
87:CCD4  16   8   STA $0BAD         ; Align the player X word to the parent.
87:CCD7  16   8   STZ $00A7
87:CCDA  16   8   STZ $00A9
87:CCDD  16   8   STZ $00AB
87:CCE0  16   8   STZ $0BDE
87:CCE3  16   8   STZ $0BE0
87:CCE6  16   8   SEP #$20
87:CCE8   8   8   LDA #$14
87:CCEA   8   8   STA $33           ; Initialize a 20-update wait. The remaining scene setup continues at $87:CCF2.
87:CCEC   8   8   STA $1F48
87:CCEF   8   8   STA $1F31
```

### 87:CD24

Count down the entry wait.

```asm
; Source    M   X   Instruction       Interpretation
87:CD24   8   8   DEC $33
87:CD26   8   8   BNE $87:CD48      ; Nonzero countdown returns without changing steps.
87:CD28   8   8   LDA #$04
87:CD2A   8   8   STA $03           ; Select the incoming charge.
87:CD2C   8   8   LDA #$FF
87:CD2E   8   8   STA $33           ; Seed its byte timer with 255.
87:CD30   8   8   LDA #$08
87:CD32   8   8   STA $38
87:CD34   8   8   STA $37
87:CD36   8   8   LDA #$03
87:CD38   8   8   STA $3A
87:CD3A   8   8   STZ $39
87:CD3C   8   8   LDA #$08
87:CD3E   8   8   STA $36
87:CD40   8   8   LDA #$08
87:CD42   8   8   STA $35
87:CD44   8   8   LDA #$01
87:CD46   8   8   STA $34
87:CD48   8   8   RTS
```

### 87:CD49

Advance the charge step.

```asm
; Source    M   X   Instruction       Interpretation
87:CD49   8   8   LDA #$00
87:CD4B   8   8   JSR $CE53
87:CD4E   8   8   DEC $33           ; Decrement before both comparisons.
87:CD50   8   8   BNE $87:CD5B      ; Nonzero continues to the incoming trigger.
87:CD52   8   8   LDA #$06
87:CD54   8   8   STA $03           ; Zero moves to the next step.
87:CD56   8   8   LDA #$80
87:CD58   8   8   STA $33           ; Load a separate 128-update timer.
87:CD5A   8   8   RTS
```

### 87:CD5B

Request one incoming child.

```asm
; Source    M   X   Instruction       Interpretation
87:CD5B   8   8   LDA $33
87:CD5D   8   8   CMP #$14          ; Only the 235th decrement from $FF reaches $14.
87:CD5F   8   8   BNE $87:CD66
87:CD61   8   8   LDA #$00
87:CD63   8   8   JSR $CECD         ; Pass selector zero. Failure consumes this timer opportunity.
87:CD66   8   8   LDX #$00
87:CD68   8   8   JMP $CEF3         ; Continue the shared charge tail regardless of allocation.
```

### 87:CD6B

Complete the 128-update step and start a wait.

```asm
; Source    M   X   Instruction       Interpretation
87:CD6B   8   8   LDA #$01
87:CD6D   8   8   JSR $CE53
87:CD70   8   8   DEC $33
87:CD72   8   8   BNE $87:CD96      ; Nonzero branches to the shared tail.
87:CD74   8   8   LDA #$08
87:CD76   8   8   STA $03           ; Select step $08.
87:CD78   8   8   LDA #$1E
87:CD7A   8   8   STA $33           ; Load 30 for the outgoing wait.
87:CD7C   8   8   REP #$30
87:CD7E  16  16   LDY #$0160
87:CD81  16  16   JSL $828011
87:CD85  16  16   LDA $0BDB
87:CD88  16  16   AND #$00FF
87:CD8B  16  16   ADC #$0100
87:CD8E  16  16   TAY
87:CD8F  16  16   JSL $828011
87:CD93  16  16   SEP #$30          ; Restore narrow registers before returning.
87:CD95   8   8   RTS
```

### 87:CD96

Continue the nonzero path.

```asm
; Source    M   X   Instruction       Interpretation
87:CD96   8   8   LDX #$01
87:CD98   8   8   JMP $CEF3         ; Select variant one of the shared charge tail.
```

### 87:CD9B

Request one outgoing child.

```asm
; Source    M   X   Instruction       Interpretation
87:CD9B   8   8   DEC $33
87:CD9D   8   8   BNE $87:CDAC      ; Wait until the decrement reaches zero.
87:CD9F   8   8   LDA #$0A
87:CDA1   8   8   STA $03           ; Advance before allocation, so failure does not retry.
87:CDA3   8   8   LDA #$1E
87:CDA5   8   8   STA $33           ; Seed the following step with another 30.
87:CDA7   8   8   LDA #$01
87:CDA9   8   8   JSR $CECD         ; Pass selector one to the same allocator helper.
87:CDAC   8   8   RTS
```

### 87:CECD

Save the requested direction across allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:CECD   8   8   STA $0000         ; Absolute $0000 is scratch, independent of D.
87:CED0   8   8   JSL $828321       ; Return M8, X16 and Z set only on success.
```

### 82:8321

Search the same fifteen records as the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Read +$00 and +$01 together as a word.
82:8329  16  16   BEQ $82:833B      ; A zero word selects the free slot and leaves the hidden high accumulator byte zero.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Reject the exclusive upper bound.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Return nonzero on exhaustion.
82:833A   8  16   RTL
```

### 82:833B

Return the free slot in wide X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving X and Y wide.
82:833D   8  16   RTL
```

### 87:CED4

Populate the new $4E actor without storing a parent pointer.

```asm
; Source    M   X   Instruction       Interpretation
87:CED4   8  16   BNE $87:CEF0      ; Skip all slot writes on failure.
87:CED6   8  16   INC $0000,X       ; Set occupancy to one.
87:CED9   8  16   LDA #$4E
87:CEDB   8  16   STA $000A,X       ; Identify family 3 actor $4E.
87:CEDE   8  16   LDA $0000
87:CEE1   8  16   STA $0003,X       ; Copy the saved direction to the new +$03.
87:CEE4   8  16   LDA $1F7A
87:CEE7   8  16   AND #$FF
87:CEE9   8  16   TAY               ; Wide Y receives the stage with zero high byte from the successful search. AND #$FF itself is only eight bits.
87:CEEA   8  16   LDA $D362,Y       ; Use the stage as a byte index in bank $86.
87:CEED   8  16   STA $000B,X       ; Store the part at +$0B, leaving position to the child.
87:CEF0   8  16   SEP #$10          ; Restore narrow indexes on either path.
87:CEF2   8   8   RTS
```

### 87:FC1E

A second source of $4D actors.

```asm
; Source    M   X   Instruction       Interpretation
87:FC1E   8   8   DEC $07
87:FC20   8   8   BNE $87:FC36      ; A nonzero timer returns at $87:FC36.
87:FC22   8   8   JSL $828321       ; The zero case calls the same actor allocator.
```

### 87:FC26

Create the capsule parent dynamically.

```asm
; Source    M   X   Instruction       Interpretation
87:FC26   8  16   BNE $87:FC37      ; Exhaustion branches away before any indexed writes.
87:FC28   8  16   INC $0000,X
87:FC2B   8  16   LDA #$4D
87:FC2D   8  16   STA $000A,X       ; Install ID $4D in this allocated record.
87:FC30   8  16   STX $0C           ; Save the full 16-bit slot address at the spawner +$0C.
87:FC32   8  16   LDA #$0A
87:FC34   8  16   STA $01           ; Select the next spawner phase.
87:FC36   8  16   RTL
```

### 87:FC37

Handle failure to create the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:FC37   8  16   LDA #$0C
87:FC39   8  16   STA $01           ; Move to phase $0C.
87:FC3B   8  16   LDA #$06
87:FC3D   8  16   STA $04
87:FC3F   8  16   LDA #$02
87:FC41   8  16   STA $07           ; Load two into the local timer.
87:FC43   8  16   RTS               ; This path uses a short return. Its calling stack needs independent confirmation.
```

### 87:FC44

Ownership test adjacent to that spawn path.

```asm
; Source    M   X   Instruction       Interpretation
87:FC44   8   8   LDA $1F99
87:FC47   8   8   AND #$04          ; Mask $04 matches the body award.
87:FC49   8   8   BEQ $87:FC63      ; When clear, skip the transition.
```

### 87:D012

Dispatch the overlay lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
87:D012   8   8   LDX $01           ; Read the phase as an unscaled byte offset.
87:D014   8   8   JMP ($D017,X)     ; Three bank $87 words cover offsets zero, two and four. No bounds check.
```

### 87:D01D

Initialize the overlay and cache combined attributes.

```asm
; Source    M   X   Instruction       Interpretation
87:D01D   8   8   LDA #$02
87:D01F   8   8   STA $01           ; Select the active phase for the next dispatch.
87:D021   8   8   LDA #$20
87:D023   8   8   STA $18
87:D025   8   8   LDA #$02
87:D027   8   8   STA $12
87:D029   8   8   STZ $26           ; Clear +$26 independently of the +$02 latch.
87:D02B   8   8   LDA $0B           ; Double the part index into a two-byte record offset.
87:D02D   8   8   ASL A
87:D02E   8   8   TAX
87:D02F   8   8   LDA $D3CD,X       ; Read the animation selector at $86:D3CD + 2*part.
87:D032   8   8   STA $16
87:D034   8   8   LDA #$7C
87:D036   8   8   STA $10           ; Begin with selector $7C.
87:D038   8   8   LDA $D3CE,X       ; Use the other byte of the pair as the next lookup index.
87:D03B   8   8   TAX
87:D03C   8   8   LDA $0BB9
87:D03F   8   8   AND #$70
87:D041   8   8   ORA $7F8300,X     ; Merge player bits $70 with the byte in bank $7F.
87:D045   8   8   STA $11
87:D047   8   8   STA $34           ; Save a baseline that every active update restores.
```

### 87:D049

Sample integer position once and take one metadata word.

```asm
; Source    M   X   Instruction       Interpretation
87:D049   8   8   REP #$21          ; Widen A and clear carry.
87:D04B  16   8   LDA $0BB0
87:D04E  16   8   ADC #$FFC0        ; Compute player Y minus 64 modulo 65536.
87:D051  16   8   STA $08
87:D053  16   8   LDA $0BAD
87:D056  16   8   STA $05           ; Copy player X directly.
87:D058  16   8   LDA $0B
87:D05A  16   8   AND #$00FF        ; Discard adjacent +$0C before doubling.
87:D05D  16   8   ASL A
87:D05E  16   8   TAX
87:D05F  16   8   LDA $D3C5,X       ; Index four data words at $86:D3C5.
87:D062  16   8   STA $31
87:D064  16   8   RTL               ; Return with M16 and X8. The bridge RTS has no immediate operand.
```

### 87:D065

Process every active overlay update.

```asm
; Source    M   X   Instruction       Interpretation
87:D065   8   8   LDA $34
87:D067   8   8   STA $11           ; Restore the saved attributes before processing markers.
87:D069   8   8   JSR $D082         ; Either start the requested animation or advance it.
87:D06C   8   8   LDA $0F
87:D06E   8   8   LSR A
87:D06F   8   8   BCC $87:D07A      ; Bit zero clear preserves the current +$10.
87:D071   8   8   LDA $0B
87:D073   8   8   ASL A
87:D074   8   8   TAX
87:D075   8   8   LDA $D3CE,X
87:D078   8   8   STA $10           ; When set, replace +$10 with the part selector.
87:D07A   8   8   JSL $848FCA       ; The common update still runs on a terminal marker.
87:D07E   8   8   JML $8280B4       ; Tail-call the position check.
```

### 87:D082

First active update, selected by +$02 equal to zero.

```asm
; Source    M   X   Instruction       Interpretation
87:D082   8   8   LDX $02
87:D084   8   8   BNE $87:D099      ; A nonzero latch selects the running path.
87:D086   8   8   INC $02           ; Latch once before testing direction.
87:D088   8   8   LDA $03
87:D08A   8   8   BNE $87:D092      ; Outgoing skips command $44.
87:D08C   8   8   LDA #$44
87:D08E   8   8   JSL $8088A2       ; Incoming issues a single control command.
87:D092   8   8   LDA $03
87:D094   8   8   JSL $848F07       ; Select the sequence by +$03. This path does not inspect the award bit.
87:D098   8   8   RTS
```

### 87:D099

Apply markers after advancing the sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:D099   8   8   JSL $848EEA       ; The timer helper can leave the previous flags in place.
87:D09D   8   8   LDA $0F
87:D09F   8   8   BPL $87:D0A5      ; A clear sign bit leaves the phase alone.
87:D0A1   8   8   LDA #$04
87:D0A3   8   8   STA $01           ; Schedule removal on the next dispatch.
87:D0A5   8   8   BIT $0F
87:D0A7   8   8   BVC $87:D0B8      ; Test bit 6 independently, even if bit 7 was set.
87:D0A9   8   8   LDA #$0E
87:D0AB   8   8   TRB $11           ; Clear bits $0E in the temporary attributes.
87:D0AD   8   8   LDX $0B
87:D0AF   8   8   LDA $D3D5,X       ; Fetch mask 1, 2, 4 or 8 using the undoubled part.
87:D0B2   8   8   TSB $1F99         ; OR into ownership every marked update.
87:D0B5   8   8   JMP $D0BD         ; Jump into the part handler with the original JSR return still on the stack.
```

### 87:D0B8

No reward marker.

```asm
; Source    M   X   Instruction       Interpretation
87:D0B8   8   8   RTS               ; Resume the common active update.
```

### 87:D0B9

Retire the overlay.

```asm
; Source    M   X   Instruction       Interpretation
87:D0B9   8   8   JML $828398       ; Reuse the common release sequence.
```

### 82:8398

Release a slot by clearing three words.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear occupancy and phase.
82:839C  16   8   STZ $02           ; Clear both the startup latch and direction.
82:839E  16   8   STZ $0E           ; Clear both flag bytes.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 87:D0BD

Select the award side effect.

```asm
; Source    M   X   Instruction       Interpretation
87:D0BD   8   8   LDA $0B
87:D0BF   8   8   ASL A             ; Double the part index only for this dispatch.
87:D0C0   8   8   TAX
87:D0C1   8   8   JMP ($D0C4,X)     ; Select a bank $87 word, independent of the bank $86 mask lookup.
```

### 87:D0CC

Helmet award.

```asm
; Source    M   X   Instruction       Interpretation
87:D0CC   8   8   LDA #$18
87:D0CE   8   8   STA $0BBE         ; Write $18 to the player field each time.
87:D0D1   8   8   RTS
```

### 87:D0D2

Distinguish the two uses of part one.

```asm
; Source    M   X   Instruction       Interpretation
87:D0D2   8   8   LDA $1F7A
87:D0D5   8   8   CMP #$03
87:D0D7   8   8   BNE $87:D0DF      ; Use the ordinary arms slot unless the current stage equals $03.
87:D0D9   8   8   LDA #$80
87:D0DB   8   8   TSB $1F7E         ; In stage $03 set the high bit of the visit counter, preserving its count.
87:D0DE   8   8   RTS
```

### 87:D0DF

Ordinary arms award.

```asm
; Source    M   X   Instruction       Interpretation
87:D0DF   8   8   INC $0C38         ; Increment the first auxiliary record without a free check.
87:D0E2   8   8   STZ $0C42
87:D0E5   8   8   STZ $0C43         ; Select subtype zero.
87:D0E8   8   8   STZ $0C39
87:D0EB   8   8   LDA #$5D
87:D0ED   8   8   STA $0C48         ; Write $5D to its +$10.
87:D0F0   8   8   RTS
```

### 87:D0F1

Body award.

```asm
; Source    M   X   Instruction       Interpretation
87:D0F1   8   8   INC $0C58         ; Increment the second auxiliary record.
87:D0F4   8   8   STZ $0C62
87:D0F7   8   8   LDA #$01
87:D0F9   8   8   STA $0C63         ; Select subtype one.
87:D0FC   8   8   STZ $0C59
87:D0FF   8   8   LDA #$5D
87:D101   8   8   STA $0C68         ; Write $5D to its +$10.
87:D104   8   8   RTS
```

### 87:D105

Legs award.

```asm
; Source    M   X   Instruction       Interpretation
87:D105   8   8   INC $0C78         ; Increment the third auxiliary record.
87:D108   8   8   STZ $0C82
87:D10B   8   8   LDA #$02
87:D10D   8   8   STA $0C83         ; Select subtype two.
87:D110   8   8   STZ $0C79
87:D113   8   8   LDA #$5D
87:D115   8   8   STA $0C88         ; Write $5D to its +$10.
87:D118   8   8   RTS
```

### 87:CACC

Capsule initialization derives its own coordinates.

```asm
; Source    M   X   Instruction       Interpretation
87:CACC   8   8   STZ $18
87:CACE   8   8   STZ $26
87:CAD0   8   8   LDA #$02
87:CAD2   8   8   STA $12
87:CAD4   8   8   STA $30
87:CAD6   8   8   LDA #$01
87:CAD8   8   8   STA $27
87:CADA   8   8   STZ $0F
87:CADC   8   8   LDA #$25
87:CADE   8   8   STA $10
87:CAE0   8   8   LDA #$02
87:CAE2   8   8   STA $02           ; The initial substate is $02.
87:CAE4   8   8   REP #$20
87:CAE6  16   8   LDA $1F7A
87:CAE9  16   8   AND #$00FF
87:CAEC  16   8   ASL A             ; Multiply the stage byte by four for a pair of words.
87:CAED  16   8   ASL A
87:CAEE  16   8   TAX
87:CAEF  16   8   LDA $D33E,X
87:CAF2  16   8   STA $05           ; Use stage X from bank $86.
87:CAF4  16   8   LDA $D340,X
87:CAF7  16   8   STA $08           ; Use stage Y from the same record.
```

### 84:8EEA

Advance the duration and cursor only when due.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current entry duration.
84:8EF0   8   8   BNE $84:8F4F      ; While nonzero, jump straight to bank restoration without replacing +$0F.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Enter bank $AF for later reads.
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Move ahead three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; Nonterminal entries go directly to the new cursor.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Only an old negative flag selects the relative loop word.
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Resolve the initial timing sequence.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the selector in absolute scratch.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Take only the low byte of +$16.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Index the long-pointer table by three times that byte.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; All four part selectors yield the same address word.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Install the bank from the third byte.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double +$03 for a word offset.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; The words at $AF:B115 and $AF:B117 are displacements $0004 and $006C.
84:8F36  16  16   ADC $14           ; Add the table base to reach $AF:B119 or $AF:B181.
```

### 84:8F38

Commit the resolved cursor.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; The selector path has wide indexes here. The advance path has narrow indexes. Both store a word and immediately normalize widths.
```

### 84:8F3A

Transfer timing and marker fields.

```asm
; Source    M   X   Instruction       Interpretation
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Load duration before the next decrement.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Replace flags from the second entry byte.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; Restore the caller data bank.
84:8F50   8   8   PLP               ; Restore the saved status.
```

### 84:8F51

Return to the overlay.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both calls from $4E saved M8 and X8.
```

### 82:80B4

Compute the camera-relative visibility byte.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject horizontal offsets outside [-32,287] using an unsigned biased comparison.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept vertical offsets in [-16,239].
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; An outside position clears +$0E without freeing the overlay.
82:80D8   8   8   RTL
```

### 82:80D9

In-range path.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81 at +$0E.
```

### 80:F687

Long-call bridge for the extra parent spawner.

```asm
; Source    M   X   Instruction       Interpretation
80:F687   8   8   JSL $87FB40       ; Enter the bank $87 phase selector through a long call.
80:F68B   8   8   RTS
```

### 87:FB40

Dispatch the additional spawner by phase.

```asm
; Source    M   X   Instruction       Interpretation
87:FB40   8   8   LDX $01
87:FB42   8   8   JMP ($FB45,X)     ; Offsets $08 and $0A enter the timed allocation and ownership check respectively.
```

## Sources

- `docs/parity/x1-capsule-acquisition.md`
- `XSharp/Engine/Players/X1ArmorCapsuleOverlayControl.cs`
- `XSharp/Engine/Entities/Effects/X1ArmorCapsuleOverlayEffect.cs`
- `XSharp/Engine/Entities/Objects/X1CapsulePlayerScene.cs`
- `XSharp.Tests/X1CapsuleOverlayTests.cs`

## Open questions

- The placement scan and direct store search establish two scripted calls through one allocator helper. Indirect writers and other setup paths remain possible.
- The normal data bank $86 comes from startup. Following every interrupt and external routine for bank preservation is outside this trace. The consumer bank of the words stored at +$31 is unresolved.
- Static code and the local controller fixtures establish marker semantics. Runtime pool pressure, relative ordering of other slot updates, actual increments retained in auxiliary slots and host equivalence across complete scenes remain untested.
- The separate spawner failure branch ends with RTS after a long-call bridge. The normal path uses RTL. No execution trace confirms that a full pool can reach this branch.
