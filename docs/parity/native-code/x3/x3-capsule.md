# X3 — Capsule admission, chip refusals and reward selection

$13:C000 (headerless file offset $09C000). The pinned X3 USA revision admits a stage marker before the first body visit. Player contact requires a prior submission as well as a hit. In the stage 6 control, visit 0 sets up the body, visit 1 submits it and visit 2 can request the scene. The active object loop dispatches $4D to the capsule body and $4E to its separate reward overlay. The body chooses a stage reward, removes duplicate or ineligible Hyper Chip capsules, and keeps ordinary refusals visible with reason 1 or 2. Missing base equipment takes precedence over a different installed chip. The overlay receives the reward index, applies the matching bit mask and shares a resource update between arm chip and Hyper Chip. The body checks a saved slot address for overlay completion. In XSharp, distinguish admission, refusal, visual direction and delivery. Code uses DB $06 for the data tables as in the extraction receipts, equivalent to $86 in this LoROM image. The loop sets 8-bit accumulator and indexes before dispatch. The allocator returns 8-bit A with 16-bit indexes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Active actor direct page | +$00 | 1 | Nonzero status enters the active dispatcher. The allocator tests the combined status and state word. | `00:DCC8`, `02:D8AC`, `02:D92A` |
| Active actor direct page | +$0A | 1 | Type code used as an unsigned word-table index. Body $4D and overlay $4E occupy adjacent entries. | `00:DD20`, `13:C501` |
| Capsule body direct page | +$01 | 1 | Even main-state offset. $00 initializes, $02 updates and $04 retires. | `13:C000`, `13:C464` |
| Capsule body direct page | +$02 | 1 | Nested state. An open refusal selects acquisition state $08. | `13:C0FB`, `13:C220` |
| Capsule body direct page | +$03 | 1 | Phase byte reused by individual states. Under state $08 this is an even table offset and $10 is final. | `13:C214`, `13:C224`, `13:C261`, `13:C36E`, `13:C3A8` |
| Capsule body direct page | +$34 | 1 | Remaining count in actor updates. The inbound threshold is $14 and the phase $08 timer starts at $1E. | `13:C342`, `13:C372`, `13:C3A2`, `13:C3AC` |
| Low RAM mirror | $1FAE | 1 | Stage index. Both admission and overlay construction perform their own stage lookup. | `13:C011`, `13:C031`, `13:C095`, `13:C3AE`, `13:C50A` |
| ROM data bank $06 | $CCFA | 15 | One byte per stage. Stages 1 to 8 select IDs 4, 3, 5, 7, 2, 6, 0 and 1. Stage $0A selects 8. The remaining entries are $FF. | `13:C034`, `13:C3B1`, `13:C510` |
| ROM data bank $06 | $BBFD | 9 | One mask per ID. Helmet, arms, body and legs use bits 0 through 3 for parts and bits 4 through 7 for chips. ID 8 has all four upper bits. | `13:C037`, `13:C04A`, `05:C81D`, `05:C830` |
| ROM data bank $06 | $CCBE | 60 | Fifteen records at four bytes per stage. Each contains little-endian integer X and Y words, including $0E30 and $0692 at stage $0A. | `13:C09E`, `13:C0A3` |
| Low RAM mirror | $1FD1 | 1 | Base part ownership in the low nibble and sub-tank flags in the high nibble. The hidden capsule requires the entire byte. | `13:C018`, `13:C03E`, `13:C051`, `05:C820` |
| Low RAM mirror | $1FD4 | 1 | Heart ownership flags, all eight required for the hidden capsule. | `13:C01B` |
| Low RAM mirror | $1FD7 | 1 | Ride-model bits 0 to 3 and chip bits 4 to 7. Only the hidden capsule compares the entire byte with $0F. | `13:C022`, `13:C045`, `13:C056`, `05:C833` |
| Low RAM mirror | $09FF | 1 | Current HP used by the hidden capsule's strict equality test. | `13:C029` |
| Low RAM mirror | $1FD2 | 1 | Maximum HP compared with the current byte. | `13:C02C` |
| WRAM bank $7F | $CFFF | 1 | Admission reason. Zero allows contact, 1 signals missing base part, 2 signals another installed chip. Removal is a control-flow outcome rather than a reason code. | `13:C00D`, `13:C05F`, `13:C067`, `13:C218` |
| WRAM bank $7F | $CFFC | 2 | Saved little-endian low-RAM address of the allocated overlay. Used as X to read status at +0 and main state at +1. | `13:C519`, `13:C359`, `13:C360`, `13:C365` |
| Reward overlay slot | +$03 | 1 | Direction copied from the body request. Zero is inbound and one is outbound. | `13:C348`, `13:C3B8`, `13:C507` |
| Reward overlay slot | +$0B | 1 | Stage reward ID. Multiplied by two for dispatch but used unchanged for ownership masks. | `13:C513`, `05:C7C0`, `05:C81B`, `05:C82E` |
| Reward overlay slot | +$0F | 1 | Animation flags. Bit 6 permits the ownership dispatch. | `05:C794` |
| Low RAM mirror | $1FCC | 1 | High byte of the Hyper Charge resource, set to $FF for IDs 5 and 8. | `05:C826` |
| Low RAM mirror | $0A84 | 1 | The shared arm-chip and Hyper Chip handler sets bit 1. Its consumers are outside this review. | `05:C82B` |
| Capsule D | +$0E | 1 | Submission writes $81. Each enemy sweep clears only bit 7 before the two $04:CB31 gates read the remaining byte. | `00:DD1E`, `13:C15E`, `13:C24A` |
| Capsule D | +$0F | 1 | Clear on initialization. Opening uses bit 7 before advancing the next script row. | `13:C089`, `13:C20F` |
| Capsule D | +$20 | 2 | Temporary hit descriptor in bank $06. Outer $CCB6 and inner $CCBA replace the current solid address. | `13:C158`, `13:C15C`, `13:C244`, `13:C248` |
| Capsule D | +$26 | 2 | Contact payload zero, enabled selector one. $04:CB31 can report overlap without applying damage. | `13:C079`, `13:C087` |
| Low WRAM | $0A8E | 1 | Nonzero skips either contact check. | `13:C151`, `13:C23D` |
| Low WRAM | $1F4F | 1 | Increment on outer and inner entry. The fixture starts at zero and excludes competing control owners. | `13:C16A`, `13:C259` |
| Low WRAM | $0A08 | 1 | Set to 8 on successful inner entry. | `13:C256` |
| WRAM $7F | $F000 | 8 | Backup of four prior camera limit words, in the order $1E6E, $1E70, $1E78, $1E7E. | `13:C17C`, `13:C183`, `13:C18A`, `13:C191` |
| Low WRAM | $1E7A | 4 | Prior camera X and Y compared as separate words against $1E5D and $1E60. | `13:C1D7`, `13:C1DF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | The active actor loop calls the dispatch helper in bank $00. |
| `00:FAC9` | `88 FC` | `00` | `00:FC88` | `00:DD24` | Type $4D at $FA2F + 2 times $4D calls the capsule wrapper. |
| `00:FACB` | `8D FC` | `00` | `00:FC8D` | `00:DD24` | The next type, $4E, selects the overlay wrapper. |
| `00:FC89` | `00 C0 13` | encoded | `13:C000` | `00:FC88` | Long call to the capsule main state dispatch. |
| `00:FC8E` | `C7 C6 05` | encoded | `05:C6C7` | `00:FC8D` | Long call to the reward overlay state dispatch. |
| `13:C005` | `0B C0` | `13` | `13:C00B` | `13:C002` | Main offset $00 initializes the capsule. |
| `13:C007` | `B2 C0` | `13` | `13:C0B2` | `13:C002` | Main offset $02 selects active processing. |
| `13:C009` | `6B C4` | `13` | `13:C46B` | `13:C002` | Main offset $04 selects retirement. |
| `13:C06E` | `28 D9 02` | encoded | `02:D928` | `13:C06D` | Suppressed admission jumps to the slot-clear routine. |
| `13:C072` | `5C E1 02` | encoded | `02:E15C` | `13:C071` | Initialize the actor for both accepted and refused placements. |
| `13:C22D` | `61 C2` | `13` | `13:C261` | `13:C22C` | A refusal jumps directly into the acquisition substate switch. |
| `13:C26A` | `30 C3` | `13` | `13:C330` | `13:C263` | Phase $04 charges the beam and can request the inbound overlay. |
| `13:C26C` | `52 C3` | `13` | `13:C352` | `13:C263` | Phase $06 handles recession and waits on the recorded slot. |
| `13:C26E` | `A2 C3` | `13` | `13:C3A2` | `13:C263` | Phase $08 runs the outbound countdown. |
| `13:C276` | `5C C4` | `13` | `13:C45C` | `13:C263` | Phase $10 bypasses the reward phases on refusal. |
| `13:C34B` | `F3 C4` | `13` | `13:C4F3` | `13:C34A` | Inbound request passes zero as direction. |
| `13:C3BB` | `F3 C4` | `13` | `13:C4F3` | `13:C3BA` | Outbound request passes one, skipped for the Hyper Chip. |
| `13:C4F7` | `A7 D8 02` | encoded | `02:D8A7` | `13:C4F6` | Allocate the child from the $40-byte-stride actor pool. |
| `05:C79F` | `C0 C7` | `05` | `05:C7C0` | `05:C79E` | Tail jump from the flag-gated path into the reward table. |
| `05:C7C7` | `D9 C7` | `05` | `05:C7D9` | `05:C7C4` | Reward 0 selects Helmet. Part-specific setup branches or falls through to the common ownership write. |
| `05:C7C9` | `E0 C7` | `05` | `05:C7E0` | `05:C7C4` | Reward 1 selects Arms. Part-specific setup branches or falls through to the common ownership write. |
| `05:C7CB` | `F3 C7` | `05` | `05:C7F3` | `05:C7C4` | Reward 2 selects Body. Part-specific setup branches or falls through to the common ownership write. |
| `05:C7CD` | `08 C8` | `05` | `05:C808` | `05:C7C4` | Reward 3 selects Legs. Part-specific setup branches or falls through to the common ownership write. |
| `05:C7CF` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Reward 4 selects Helmet chip. Only the chip ownership tail runs. |
| `05:C7D1` | `24 C8` | `05` | `05:C824` | `05:C7C4` | Reward 5 selects Arm chip. Resource update followed by chip ownership. |
| `05:C7D3` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Reward 6 selects Body chip. Only the chip ownership tail runs. |
| `05:C7D5` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Reward 7 selects Leg chip. Only the chip ownership tail runs. |
| `05:C7D7` | `24 C8` | `05` | `05:C824` | `05:C7C4` | Reward 8 selects Hyper Chip. Resource update followed by chip ownership. |
| `13:C10A` | `14 C2` | `13` | `13:C214` | `13:C0FD` | Offset $06 handles the open body and checks for a refusal. |
| `13:C10C` | `61 C2` | `13` | `13:C261` | `13:C0FD` | Offset $08 runs the acquisition substate machine on subsequent updates. |
| `13:C14E` | `67 B9 04` | encoded | `04:B967` | `13:C14D` | Select the idle animation. |
| `13:C15F` | `31 CB 04` | encoded | `04:CB31` | `13:C15E` | Gate the outer contact. |
| `13:C167` | `6D 85 00` | encoded | `00:856D` | `13:C166` | CPU command request. |
| `13:C174` | `CA D1 04` | encoded | `04:D1CA` | `13:C173` | Request the scene entry action. |
| `13:C1B5` | `4A B9 04` | encoded | `04:B94A` | `13:C1B4` | Advance idle animation. |
| `13:C1F5` | `00 80 01` | encoded | `01:8000` | `13:C1F4` | Opening command. |
| `13:C1FB` | `67 B9 04` | encoded | `04:B967` | `13:C1FA` | Select the opening animation. |
| `13:C210` | `4A B9 04` | encoded | `04:B94A` | `13:C20F` | Advance while the opening marker is nonnegative. |
| `13:C234` | `67 B9 04` | encoded | `04:B967` | `13:C233` | Select the open animation. |
| `13:C24B` | `31 CB 04` | encoded | `04:CB31` | `13:C24A` | Gate the inner contact. |
| `13:C25D` | `4A B9 04` | encoded | `04:B94A` | `13:C25C` | Advance the open animation. |
| `13:C108` | `B9 C1` | `13` | `13:C1B9` | `13:C0FD` | Opening subphase dispatcher in x3-shared-13c591. |
| `13:C106` | `45 C1` | `13` | `13:C145` | `13:C0FD` | Outer contact after solid updates. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CCFB` | `034CFB` | `13:C034` | 8 | 1 | 1 | 8 | Operand `06:CCFA`, first byte index 1. Stage to reward index for the placed bodies. Unsupported $FF entries are excluded. |
| `06:CCC2` | `034CC2` | `13:C09E`, `13:C0A3` | 8 | 4 | 2 + 2 | 32 | Operand `06:CCBE`, first byte index 4. Body origin as two words, indexed by four times the stage. |
| `06:CD04` | `034D04` | `13:C034` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 10. Stage to reward index for the placed bodies. Unsupported $FF entries are excluded. |
| `06:CCE6` | `034CE6` | `13:C09E`, `13:C0A3` | 1 | 4 | 2 + 2 | 4 | Operand `06:CCBE`, first byte index 40. Body origin as two words, indexed by four times the stage. |
| `06:BBFD` | `033BFD` | `13:C037` | 9 | 1 | 1 | 9 | Y=0..8. Reward mask selected through $CCFA. The Hyper Chip uses $F0. |
| `06:CDA3` | `034DA3` | `13:C19E`, `13:C1A9` | 1 | 4 | 2 + 2 | 4 | Operand `06:CD9F`, first byte index 4. Nonzero X and corresponding Y camera limits read on outer entry. |
| `06:CDAB` | `034DAB` | `13:C19E`, `13:C1A9` | 6 | 4 | 2 + 2 | 24 | Operand `06:CD9F`, first byte index 12. Nonzero X and corresponding Y camera limits read on outer entry. |
| `06:CDC7` | `034DC7` | `13:C19E`, `13:C1A9` | 1 | 4 | 2 + 2 | 4 | Operand `06:CD9F`, first byte index 40. Nonzero X and corresponding Y camera limits read on outer entry. |
| `06:CDA7` | `034DA7` | `13:C19E` | 1 | 2 | 2 | 2 | Operand `06:CD9F`, first byte index 8. Stage 2 X is zero. The Y word is skipped. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC6

Set byte widths at the active-slot call site.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC6   8   8   SEP #$30          ; Set both M and X before checking this direct-page actor.
00:DCC8   8   8   LDA $00           ; Read the current slot status byte.
00:DCCA   8   8   BEQ $00:DCCF      ; Skip the handler for a zero status.
00:DCCC   8   8   JSR $DD10         ; Call the common actor dispatcher with this slot in D.
```

### 00:DD10

Save the last integer position and dispatch through program bank $00.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; Use words for the two position copies.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save the previous X coordinate.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save the previous Y coordinate.
00:DD1A  16   8   SEP #$20          ; Restore 8-bit A. The alternate entry also starts here.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 in the actor flag byte.
00:DD20   8   8   LDA $0A           ; Read the type ID. The body and reward overlay use adjacent entries.
00:DD22   8   8   ASL A             ; Convert the ID to a byte offset for word entries.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Use $FA2F plus twice the ID to select a bank-local trampoline.
```

### 00:FC88

Body trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FC88   8   8   JSL $13C000       ; Call the bank $13 capsule state machine for ID $4D.
```

### 00:FC8C

Return from the initialization path.

```asm
; Source    M   X   Instruction       Interpretation
00:FC8C  16   8   RTS               ; Shown with 16-bit A after successful initialization. A suppressed spawn returns with 8-bit A. RTS does not depend on either width.
```

### 00:FC8D

Reward overlay trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FC8D   8   8   JSL $05C6C7       ; Actor $4E runs a different controller in bank $05.
00:FC91   8   8   RTS               ; Return to the actor loop.
```

### 02:D8A7

Scan the fifteen possible slots for a free status word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30          ; Widen A and indexes before reading slot headers.
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X       ; Read both status and main state in a single word.
02:D8AF  16  16   BEQ $02:D8C1      ; Both bytes must be zero to use this slot.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by the $40-byte record stride.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; The upper boundary $10D8 is exclusive.
02:D8BA  16  16   BCC $02:D8AC      ; Try the next record while below the boundary.
02:D8BC  16  16   SEP #$20          ; Restore 8-bit A but leave X wide.
02:D8BE   8  16   LDA #$01          ; Return a nonzero result when the pool is full.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z explicitly and preserve the 16-bit index from the search.
02:D8C3   8  16   RTL
```

### 02:D928

Check the precise extent of retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Clear three words without disturbing index width.
02:D92A  16   8   STZ $00           ; Clear status and state together.
02:D92C  16   8   STZ $02           ; Clear both nested state bytes.
02:D92E  16   8   STZ $0E           ; Clear the pair of actor flags at $0E and $0F.
02:D930  16   8   SEP #$20          ; Leave the accumulator in byte mode.
02:D932   8   8   RTL
```

### 05:C794

Select the reward handler only when the animation exposes bit 6.

```asm
; Source    M   X   Instruction       Interpretation
05:C794   8   8   BIT $0F           ; BIT copies flag bit 6 to overflow.
05:C796   8   8   BVC $05:C7A1      ; Without the flag, return without a reward dispatch.
05:C798   8   8   LDY #$A0
05:C79A   8   8   JSL $01805B       ; Request the palette before applying the reward.
05:C79E   8   8   JMP $C7C0         ; Tail-dispatch with the overlay as current direct page.
```

### 05:C7C0

Dispatch the overlay's reward ID through nine local words.

```asm
; Source    M   X   Instruction       Interpretation
05:C7C0   8   8   LDA $0B           ; Load the copied ID from this overlay.
05:C7C2   8   8   ASL A             ; Scale by two for the handler address table.
05:C7C3   8   8   TAX
05:C7C4   8   8   JMP ($C7C7,X)     ; IDs 0 through 8 map to four part paths and two shared chip paths.
```

### 05:C81B

Common tail after the four ordinary part handlers.

```asm
; Source    M   X   Instruction       Interpretation
05:C81B   8   8   LDX $0B           ; Index with the original ID, without word scaling.
05:C81D   8   8   LDA $BBFD,X       ; Read the corresponding ordinary low-nibble mask.
05:C820   8   8   TSB $1FD1         ; OR the selected bit into part ownership, preserving sub-tank flags.
05:C823   8   8   RTS
```

### 05:C824

Select the resource update and merge acquired chip bits.

```asm
; Source    M   X   Instruction       Interpretation
05:C824   8   8   LDA #$FF
05:C826   8   8   TSB $1FCC         ; Arm and Hyper Chip set every bit of the Hyper Charge high byte.
05:C829   8   8   LDA #$02
05:C82B   8   8   TSB $0A84         ; Additionally set bit 1 of $0A84 without touching the other bits.
05:C82E   8   8   LDX $0B           ; All chip paths use the original ID to select their mask.
05:C830   8   8   LDA $BBFD,X       ; IDs 4 through 7 select a single bit and 8 selects $F0.
05:C833   8   8   TSB $1FD7         ; Accumulate chip bits without rewriting the ride-model nibble.
05:C836   8   8   RTS
```

### 13:C000

Capsule body dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C000   8   8   LDX $01           ; The state byte already holds a byte offset.
13:C002   8   8   JMP ($C005,X)     ; Three local words handle initialization, active updates and retirement.
```

### 13:C00B

Reset the refusal reason and test the hidden reward prerequisites once.

```asm
; Source    M   X   Instruction       Interpretation
13:C00B   8   8   LDA #$00
13:C00D   8   8   STA $7FCFFF       ; Clear the prior reason before testing this spawn.
13:C011   8   8   LDA $1FAE         ; Read the current stage byte.
13:C014   8   8   CMP #$0A
13:C016   8   8   BNE $13:C031      ; Only stage $0A has the extra gate.
13:C018   8   8   LDA $1FD1         ; Load the combined armor and sub-tank flags.
13:C01B   8   8   AND $1FD4         ; Intersect with heart ownership. Equality to $FF requires both inputs to be $FF.
13:C01E   8   8   CMP #$FF
13:C020   8   8   BNE $13:C06D      ; Any missing bit selects retirement.
13:C022   8   8   LDA $1FD7         ; Read ride-model and chip flags together.
13:C025   8   8   CMP #$0F
13:C027   8   8   BNE $13:C06D      ; Require exactly $0F, with all four lower bits and no upper bits.
13:C029   8   8   LDA $09FF         ; Read current HP.
13:C02C   8   8   CMP $1FD2
13:C02F   8   8   BNE $13:C06D      ; Require byte equality with maximum HP. A greater value also fails.
```

### 13:C031

Map stage to reward and test ordinary parts.

```asm
; Source    M   X   Instruction       Interpretation
13:C031   8   8   LDX $1FAE         ; Stage is a byte index into the placement table.
13:C034   8   8   LDY $CCFA,X       ; Read the reward ID from the stage row.
13:C037   8   8   LDA $BBFD,Y       ; Read the corresponding ownership mask.
13:C03A   8   8   BIT #$F0          ; Test its high nibble without modifying A.
13:C03C   8   8   BNE $13:C045      ; Chip masks, including $F0, follow the chip policy.
13:C03E   8   8   AND $1FD1         ; Intersect an ordinary part mask with acquired parts.
13:C041   8   8   BEQ $13:C071      ; Unowned normal part can initialize immediately.
13:C043   8   8   BRA $13:C06D      ; Already owned normal part goes to deletion.
```

### 13:C045

Resolve duplicate, missing prerequisite and competing chip in order.

```asm
; Source    M   X   Instruction       Interpretation
13:C045   8   8   AND $1FD7         ; Intersect the high-nibble reward mask with chip ownership.
13:C048   8   8   BNE $13:C06D      ; Any matching bit removes this capsule before refusal tests.
13:C04A   8   8   LDA $BBFD,Y       ; Reload the original mask, since AND destroyed it.
13:C04D   8   8   LSR A             ; Four shifts move the chip bits to the corresponding ordinary part bits.
13:C04E   8   8   LSR A
13:C04F   8   8   LSR A
13:C050   8   8   LSR A
13:C051   8   8   AND $1FD1         ; Test the resulting prerequisite against base ownership.
13:C054   8   8   BEQ $13:C065      ; No base bit sets reason 1, even when a different chip exists.
13:C056   8   8   LDA $1FD7         ; Read all installed chips after the prerequisite passes.
13:C059   8   8   AND #$F0          ; Exclude ride-model bits.
13:C05B   8   8   BEQ $13:C071      ; No competing chip, so accept with the cleared reason.
13:C05D   8   8   LDA #$02
13:C05F   8   8   STA $7FCFFF       ; Record reason 2 for a competing chip.
13:C063   8   8   BRA $13:C071      ; Continue into normal body setup with a refusal.
```

### 13:C065

Store the missing-part refusal.

```asm
; Source    M   X   Instruction       Interpretation
13:C065   8   8   LDA #$01
13:C067   8   8   STA $7FCFFF       ; Set reason 1. This leaves the capsule present.
13:C06B   8   8   BRA $13:C071      ; Use the same setup as an accepted capsule.
```

### 13:C06D

Terminate a suppressed spawn.

```asm
; Source    M   X   Instruction       Interpretation
13:C06D   8   8   JML $02D928       ; Tail-call the slot clearing routine. No body is initialized.
```

### 13:C071

Join the accepted and visibly refused cases.

```asm
; Source    M   X   Instruction       Interpretation
13:C071   8   8   JSL $02E15C       ; Initialize active actor fields. The shared helper ends with SEP #$30 at $02:E1A9.
```

### 13:C075

Complete $4D initialization after $02:E15C with D at the admitted enemy slot, DBR=$06, M8/X8. The two words loaded at $C093 replace the marker coordinates.

```asm
; Source    M   X   Instruction       Interpretation
13:C075   8   8   LDA #$A0          ; Common to an available capsule and both visible refusals.
13:C077   8   8   STA $18
13:C079   8   8   STZ $26           ; Zero makes $04:CD70 return a positive contact result without adding player damage.
13:C07B   8   8   LDA #$3F
13:C07D   8   8   STA $11           ; Set the body attributes before any solid resolution.
13:C07F   8   8   LDA #$02
13:C081   8   8   STA $12           ; Submission selector and matching saved byte.
13:C083   8   8   STA $30
13:C085   8   8   LDA #$01
13:C087   8   8   STA $27           ; Enable the $04:CB3A path, still gated by the prior submission byte +$0E.
13:C089   8   8   STZ $0F           ; Initial marker selects the first solid pair.
13:C08B   8   8   LDA #$88
13:C08D   8   8   STA $10
13:C08F   8   8   LDA #$02
13:C091   8   8   STA $02           ; Start at $02 so the next active dispatch selects $C145.
```

### 13:C093

Take stage-specific coordinates rather than the original event coordinates.

```asm
; Source    M   X   Instruction       Interpretation
13:C093   8   8   REP #$20          ; Load position words using 16-bit A and byte indexes.
13:C095  16   8   LDA $1FAE
13:C098  16   8   AND #$00FF        ; Discard the high byte of the stage word read.
13:C09B  16   8   ASL A             ; Multiply by four for two words per stage.
13:C09C  16   8   ASL A
13:C09D  16   8   TAX
13:C09E  16   8   LDA $CCBE,X       ; First word of the selected placement record.
13:C0A1  16   8   STA $05           ; Replace the integer X coordinate.
13:C0A3  16   8   LDA $CCC0,X       ; Second word of that same record.
13:C0A6  16   8   STA $08           ; Replace the integer Y coordinate.
13:C0A8  16   8   LDA #$CC96
13:C0AB  16   8   STA $20           ; Install the initial contact record address $CC96 in the actor.
13:C0AD  16   8   SEP #$20
13:C0AF   8   8   REP #$20          ; This initialization path returns with 16-bit A.
13:C0B1  16   8   RTL               ; Return to $00:FC8C without $02:D611. The next enemy scan restores byte widths before dispatch.
```

### 13:C0F9

Dispatch active capsule updates after the collision pass.

```asm
; Source    M   X   Instruction       Interpretation
13:C0F9  16   8   SEP #$20          ; Restore the byte accumulator before reading the nested state.
13:C0FB   8   8   LDX $02           ; Read the active phase as a byte offset.
13:C0FD   8   8   JSR ($C104,X)     ; Use the local five-word table to call the handler for this phase.
```

### 13:C145

Outer contact after the body solids. Indexed JSR at $13:C0FD selects the phase with +$02. A and both indices are eight bits on entry.

```asm
; Source    M   X   Instruction       Interpretation
13:C145   8   8   LDX $03           ; Phase $02. Start animation 0 on the first subphase only.
13:C147   8   8   BNE $13:C151
13:C149   8   8   INC $03
13:C14B   8   8   LDA #$00
13:C14D   8   8   JSL $04B967
13:C151   8   8   LDA $0A8E         ; An interaction inhibit skips even the descriptor change.
13:C154   8   8   BNE $13:C1B4
13:C156   8   8   LDA #$B6
13:C158   8   8   STA $20           ; Build $CCB6 in actor +$20, after the two body solids.
13:C15A   8   8   LDA #$CC
13:C15C   8   8   STA $21
13:C15E   8   8   JSL $04CB31       ; Read +$0E before this visit submits. Zero bypasses $04:CC5C at $04:CB3C.
13:C162   8   8   BEQ $13:C1B4      ; Z=1 covers a failed precondition or no overlap. With +$26=0 the overlap path instead returns A=1.
13:C164   8   8   LDA #$F1
13:C166   8   8   JSL $00856D       ; One CPU command request before changing control.
13:C16A   8   8   INC $1F4F         ; Increment an existing count, then select the opening phase.
13:C16D   8   8   LDA #$04
13:C16F   8   8   STA $02
13:C171   8   8   STZ $03
13:C173   8   8   JSL $04D1CA       ; The traced body posts $9E at $0A7B. Player execution is a separate service.
13:C177   8   8   REP #$20          ; Save all four camera limit words before testing the stage target.
13:C179  16   8   LDA $1E6E
13:C17C  16   8   STA $7FF000
13:C180  16   8   LDA $1E70
13:C183  16   8   STA $7FF002
13:C187  16   8   LDA $1E78
13:C18A  16   8   STA $7FF004
13:C18E  16   8   LDA $1E7E
13:C191  16   8   STA $7FF006
13:C195  16   8   LDA $1FAE         ; Low byte of stage times four. TAX retains only the low byte.
13:C198  16   8   AND #$00FF
13:C19B  16   8   ASL A
13:C19C  16   8   ASL A
13:C19D  16   8   TAX
13:C19E  16   8   LDA $CD9F,X
13:C1A1  16   8   BEQ $13:C1B2      ; A zero X target keeps all current limits and skips the Y read.
13:C1A3  16   8   STA $1E6E         ; Otherwise set both X bounds to the same word.
13:C1A6  16   8   STA $1E70
13:C1A9  16   8   LDA $CDA1,X
13:C1AC  16   8   STA $1E78         ; Clamp both Y bounds to the stage Y word.
13:C1AF  16   8   STA $1E7E
13:C1B2  16   8   SEP #$20
13:C1B4   8   8   JSL $04B94A       ; Advance even if inhibited or just accepted. The parent submits after RTS.
13:C1B8   8   8   RTS
```

### 13:C1C4

Opening $04/$00 via $C1BE. A moving camera holds the phase without advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
13:C1C4   8   8   REP #$20          ; Read the same table with the same byte-sized stage displacement.
13:C1C6  16   8   LDA $1FAE
13:C1C9  16   8   AND #$00FF
13:C1CC  16   8   ASL A
13:C1CD  16   8   ASL A
13:C1CE  16   8   TAX
13:C1CF  16   8   LDA $CD9F,X
13:C1D2  16   8   BEQ $13:C1E7      ; A zero target bypasses both scroll comparisons.
13:C1D4  16   8   LDA $1E5D
13:C1D7  16   8   CMP $1E7A         ; Compare current and previous X, not current and target.
13:C1DA  16   8   BNE $13:C1E4
13:C1DC  16   8   LDA $1E60
13:C1DF  16   8   CMP $1E7C         ; Y must also be stationary.
13:C1E2  16   8   BEQ $13:C1E7
13:C1E4  16   8   SEP #$20
13:C1E6   8   8   RTS               ; Different on either axis. Return with +$03 unchanged.
```

### 13:C1E7

No camera target or no movement.

```asm
; Source    M   X   Instruction       Interpretation
13:C1E7  16   8   SEP #$20
13:C1E9   8   8   LDA #$02
13:C1EB   8   8   STA $03           ; Schedule opening animation on the following visit.
13:C1ED   8   8   RTS
```

### 13:C1EE

Opening $04/$02 via $C1C0. Continue at the existing marker check $13:C1FE.

```asm
; Source    M   X   Instruction       Interpretation
13:C1EE   8   8   LDA #$04          ; Choose +$03=$04 first so the command runs once.
13:C1F0   8   8   STA $03
13:C1F2   8   8   LDA #$5C
13:C1F4   8   8   JSL $018000       ; CPU command $5C. The later creation of actor $5C is a separate operation.
13:C1F8   8   8   LDA #$01
13:C1FA   8   8   JSL $04B967       ; Select animation 1 before checking +$0F bit 7.
```

### 13:C20F

Nonnegative opening marker.

```asm
; Source    M   X   Instruction       Interpretation
13:C20F   8   8   JSL $04B94A       ; Advance animation once, including on the visit that started it. A newly set bit 7 is observed on the next visit.
13:C213   8   8   RTS               ; Return to $C100. The alternate path through $C208 and $C591 is traced in the hologram review.
```

### 13:C214

Route the first open-capsule update for a refusal.

```asm
; Source    M   X   Instruction       Interpretation
13:C214   8   8   LDX $03           ; Check the open-state phase.
13:C216   8   8   BNE $13:C237      ; A repeat update uses the later entry gate.
13:C218   8   8   LDA $7FCFFF       ; Read the reason saved during initialization.
13:C21C   8   8   BEQ $13:C22F      ; Zero continues to the normal contact wait.
13:C21E   8   8   LDA #$08
13:C220   8   8   STA $02           ; Select the acquisition state $08.
13:C222   8   8   LDA #$10
13:C224   8   8   STA $03           ; Enter its final $10 phase immediately on refusal.
13:C226   8   8   LDA #$02
13:C228   8   8   JSL $04B967       ; Request animation 2.
13:C22C   8   8   JMP $C261         ; Skip the normal player gate and dispatch the final phase.
```

### 13:C22F

Open body with reason zero on first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C22F   8   8   INC $03           ; Increment +$03 from zero once. Refusals instead jump directly to $C261.
13:C231   8   8   LDA #$02
13:C233   8   8   JSL $04B967       ; Select animation 2, then test inner contact on this visit.
```

### 13:C237

Recheck the reason on both initial and subsequent open visits. No caller flag is required.

```asm
; Source    M   X   Instruction       Interpretation
13:C237   8   8   LDA $7FCFFF       ; A nonzero reason here suppresses the gate without selecting a new phase.
13:C23B   8   8   BNE $13:C25C
13:C23D   8   8   LDA $0A8E         ; The same player inhibit also suppresses the inner test.
13:C240   8   8   BNE $13:C25C
13:C242   8   8   LDA #$BA
13:C244   8   8   STA $20           ; Select $CCBA, only two pixels in horizontal half-width.
13:C246   8   8   LDA #$CC
13:C248   8   8   STA $21
13:C24A   8   8   JSL $04CB31       ; Use X after any corrections from the old marker at the start of the scan.
13:C24E   8   8   BEQ $13:C25C      ; Z=1 stays in $06/$01.
13:C250   8   8   LDA #$08
13:C252   8   8   STA $02           ; An accepted contact chooses acquisition $08/$00 for the next visit.
13:C254   8   8   STZ $03
13:C256   8   8   STA $0A08         ; STZ above did not replace A. Overwrite $0A08 with eight.
13:C259   8   8   INC $1F4F         ; A second control increment. This is not an equipment write.
13:C25C   8   8   JSL $04B94A       ; Advance animation even on success, then return to the submission tail.
13:C260   8   8   RTS
```

### 13:C261

Dispatch an acquisition substate by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
13:C261   8   8   LDX $03           ; Load the phase as an existing byte offset.
13:C263   8   8   JMP ($C266,X)     ; Index the nine local words from $C266 through $C277.
```

### 13:C342

Request the inbound reward overlay at the timer threshold.

```asm
; Source    M   X   Instruction       Interpretation
13:C342   8   8   LDA $34           ; Observe the remaining timer after decrement.
13:C344   8   8   CMP #$14
13:C346   8   8   BNE $13:C34D      ; Create the overlay only at $14 remaining.
13:C348   8   8   LDA #$00          ; Direction 0 is inbound.
13:C34A   8   8   JSR $C4F3         ; Pass the direction in A and let the helper select the reward.
13:C34D   8   8   LDX #$00
13:C34F   8   8   JMP $C520         ; Tail-call the pulse palette helper.
```

### 13:C357

Test the saved overlay slot during phase $06.

```asm
; Source    M   X   Instruction       Interpretation
13:C357   8   8   REP #$30          ; Widen both registers to recover the complete slot address.
13:C359  16  16   LDA $7FCFFC       ; Recover the recorded object offset in the low RAM mirror.
13:C35D  16  16   TAX
13:C35E  16  16   SEP #$20          ; Keep the index wide while examining byte fields.
13:C360   8  16   LDA $0000,X       ; Check whether the selected slot is still occupied.
13:C363   8  16   BEQ $13:C36C      ; A free slot finishes the wait.
13:C365   8  16   LDA $0001,X       ; Read the overlay main state without testing its type ID.
13:C368   8  16   CMP #$02
13:C36A   8  16   BEQ $13:C39B      ; Keep waiting only for an occupied slot in state $02.
13:C36C   8  16   LDA #$08
13:C36E   8  16   STA $03           ; Advance to phase $08 on either completion condition.
13:C370   8  16   LDA #$1E
13:C372   8  16   STA $34           ; Start a $1E-update wait for the next phase.
```

### 13:C3A2

Skip only the outbound overlay for the Hyper Chip.

```asm
; Source    M   X   Instruction       Interpretation
13:C3A2   8   8   DEC $34           ; Decrement the phase timer.
13:C3A4   8   8   BNE $13:C3BD      ; Return until the timer expires.
13:C3A6   8   8   LDA #$0A
13:C3A8   8   8   STA $03           ; Advance to the next phase before making the reward comparison.
13:C3AA   8   8   LDA #$1E
13:C3AC   8   8   STA $34           ; Reload the timer with $1E on both paths.
13:C3AE   8   8   LDX $1FAE
13:C3B1   8   8   LDA $CCFA,X       ; Read the stage reward again.
13:C3B4   8   8   CMP #$08
13:C3B6   8   8   BEQ $13:C3BD      ; Reward $08 skips this second overlay call.
13:C3B8   8   8   LDA #$01          ; All ordinary rewards request direction 1.
13:C3BA   8   8   JSR $C4F3         ; Create the outbound overlay.
13:C3BD   8   8   RTS
```

### 13:C45C

Final open phase shared by the refused and completed paths.

```asm
; Source    M   X   Instruction       Interpretation
13:C45C   8   8   JSL $02D58A       ; Check the actor exit condition.
13:C460   8   8   BCC $13:C466      ; When carry is clear, retain the current state.
13:C462   8   8   LDA #$04
13:C464   8   8   STA $01           ; Schedule retirement through main state $04.
13:C466   8   8   JSL $04B94A       ; Run the animation update.
13:C46A   8   8   RTS
```

### 13:C46B

Retirement after the final phase.

```asm
; Source    M   X   Instruction       Interpretation
13:C46B   8   8   JML $02D928       ; Use the same status-clearing path as a suppressed spawn.
```

### 13:C4F3

Save the overlay direction and call the slot search.

```asm
; Source    M   X   Instruction       Interpretation
13:C4F3   8   8   STA $0000         ; Preserve the byte parameter in absolute scratch RAM.
13:C4F6   8   8   JSL $02D8A7       ; The search returns Z for success and X at 16-bit width.
```

### 13:C4FA

Publish the reward overlay with a copied stage reward ID.

```asm
; Source    M   X   Instruction       Interpretation
13:C4FA   8  16   BNE $13:C51D      ; On failure skip all child writes, including the saved pointer.
13:C4FC   8  16   INC $0000,X       ; Mark the free slot occupied.
13:C4FF   8  16   LDA #$4E
13:C501   8  16   STA $000A,X       ; Assign type $4E.
13:C504   8  16   LDA $0000
13:C507   8  16   STA $0003,X       ; Copy direction into the overlay phase.
13:C50A   8  16   LDA $1FAE         ; Read the stage again at allocation time.
13:C50D   8  16   AND #$FF
13:C50F   8  16   TAY
13:C510   8  16   LDA $CCFA,Y       ; Fetch its reward using Y as the stage index.
13:C513   8  16   STA $000B,X       ; Store the reward ID, distinct from the direction and refusal code.
13:C516   8  16   REP #$20          ; Use 16-bit A for the slot pointer.
13:C518  16  16   TXA
13:C519  16  16   STA $7FCFFC       ; Save the entire offset for the phase $06 wait.
```

### 13:C51D

Restore byte widths for either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
13:C51D  16  16   SEP #$30          ; Success enters with 16-bit A, failure with 8-bit A. Both return with M and X set.
13:C51F   8   8   RTS
```

## Sources

- `docs/parity/armor-capsules.md`
- `docs/parity/x3-hyper-chip.md`
- `tools/parity/extract_armor_capsule_source.py`
- `tools/parity/extract_x3_capsule_world.py`
- `docs/parity/x3-capsule-overlay-source.json`
- `docs/parity/native-code/x3/x3-shared-13c0b2.md`
- `docs/parity/native-code/x3/x3-shared-13c591.md`
- `docs/parity/native-code/x3/x3-shared-399e0f.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-event-21.md`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleWorldControl.cs`

## Open questions

- test_x3_capsule_admission.py checks all nine original markers through $00:DD75, $00:DE3A, $00:DED3, $00:DCC0 and $00:FC88. The stage $06 marker at $3C:E568 places (1328,1936) before $13:C093 changes the body to (1344,1922). The placement byte $7E:FA70 stays set on immediate removal. Inventory, scroll, player position and action are supplied. These are enemy visits, without a live route, player consumption or display.
- The installed DB register is inferred from existing source receipts and matching data, without tracing its setup. The $FF entries for stages 0, 9 and $0B through $0E are outside the supported placement set. The lookup itself has no range check.
- The allocation failure branch leaves the saved overlay address untouched. The later check reads status and state only. Prior initialization of this address, slot reuse and failure behavior in a live scene remain unverified.
- Resource conversion, the effects of the post-walkout helpers, and changes to unrelated player fields require their own traces.
- With a standing $B404 player, the $CCB6 test accepts corrected dx from -40 to 40 and dy from -32 to 50 inclusive. Even inside it, the first active scan can only submit. $00:DD1E clears bit 7, so initial +$0E=0 skips the comparator. After $02:D65F writes $81 the following scan sees 1. Changing only +$0E to 1 immediately after creation advances entry one visit. Setting $80 alone does not.
- At dx=27, dy=11, static scroll and no blockers, visits 0/1/2 initialize, submit and enter. Visit 3 schedules opening, 4..9 advance it and 10 observes the negative marker. Visit 11 selects animation 2 or sends reasons 1 and 2 to $08/$10. At dy=11 an artificial dx=8 with action $1E on visit 11 becomes 14 before $C24A. With the open marker in effect on visit 12, dx=8 succeeds and 9 misses, symmetric on the left.
- In the 62966228 .NET 9 ArmorCapsule fixture, Advance resolves solids then measures OuterContact directly. The body reports EnterScene on visit 1 for an already overlapping player. The native scan first admits the same standing control on visit 2. An approach from dx=41 to 40 on visit 2 agrees. The comparison concerns admission order for supplied positions. It does not predict whether normal movement can reach those positions at the same time in a populated stage.
