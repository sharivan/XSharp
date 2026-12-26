# X3 — Three timed groups in the optional stage entry

X3 USA revision 00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. None of the 559 type 3 placements across the 15 indexed streams uses $69. A separate creation path exists in the optional stage entry selected by $00D2 = 2. Its sequencer calls $01:8129 before the ordinary enemy scan. Three calls request subtypes 4,3 then 8,7,6,5 then 2,1,0. Each actor selects one of nine initial positions, velocities and timer pairs. It waits, spends one update loading a travel count, moves at constant velocity and clears its slot on the next update after travel ends. The unequal waits and travel counts for 0 through 2 synchronize their final movement on active call 22. Subtypes 3 and 4 also finish on active call 22, and 5 through 8 on call 32. These are controller-relative counts after initialization. The code establishes conditional creation, without identifying a visible character or proving a specific run.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Global low WRAM | $00D2 | 1 | Even submode offset. Two enters the optional sequence and four bypasses or leaves it. | `80:9A40`, `80:9A5A`, `80:9A6F`, `80:C1F2` |
| Global low WRAM | $00D3 | 1 | Sequence phase, an even byte offset from $00 through $12. Requests are made by phases $02, $04 and $0A. | `80:BED3`, `80:BED6`, `80:BFD4`, `80:C067`, `80:BEF9`, `80:C1F5` |
| Global low WRAM | $00A9 | 1 | The masked input condition $D0 requests early exit when the post-scan phase is in [4,18) decimal. | `80:BEEB`, `80:BEEE`, `80:BEF0` |
| Sequence working page $0D18 | +$35 | 1 | Byte counter at $0D4D. This is distinct from the generated actors' local +$34 counters. | `80:BFA5`, `80:BFBC`, `80:BFD8`, `80:C063`, `80:C06B`, `80:BEF4` |
| Global low WRAM | $1FAE | 1 | Selected stage. The sequence saves it, temporarily sets $0F, then restores it. | `80:9A4E`, `80:BF5E`, `80:BF6A`, `80:C1ED` |
| Global low WRAM | $0D3E | 1 | Saved original stage, at offset $26 in the sequence working page. | `80:BF61`, `80:C1EA` |
| Global low WRAM | $0000 | 1 | Inclusive low subtype for a creation batch. Distinct from local direct-page offsets in the sequence handler. | `80:BFC6`, `80:BFE4`, `80:C077`, `01:814E` |
| Global low WRAM | $0001 | 1 | Exclusive upper subtype on entry, decremented before every request. The loop terminates on equality with the low bound. | `80:BFCB`, `80:BFE9`, `80:C07C`, `01:812D`, `01:813C`, `01:814E` |
| Type 3 slot | +$00 | 1 | Activity byte. Allocation probes the adjacent two-byte word, while ordinary dispatch tests only this byte. | `02:D8AC`, `01:8134`, `80:DCC8`, `02:D92A` |
| Type 3 slot | +$01 | 1 | Even main offset. Zero initializes, two updates the secondary dispatcher. | `01:8142`, `01:81F1`, `01:8234`, `02:D92A` |
| Type 3 slot | +$02 | 1 | Even secondary offset. Zero waits, two moves, four clears on the following update. | `01:8145`, `01:8236`, `01:8239`, `01:825B`, `01:826C`, `02:D92C` |
| Type 3 slot | +$0A | 1 | Actor ID $69, doubled to a byte offset in the root dispatch table. | `01:8139`, `80:DD20`, `80:DD22` |
| Type 3 slot | +$0B | 1 | Subtype 0 through 8 from these callers. It selects the position, velocity, timing and animation index. | `01:813F`, `01:8202`, `01:8223`, `01:822C`, `01:8250` |
| Type 3 slot | +$04 | 3 | X fraction at +$04 followed by a two-byte integer. Initial integer X is replaced, while the retained fraction participates in every step. | `01:820C`, `02:D791`, `02:D795`, `02:D7A2` |
| Type 3 slot | +$07 | 3 | Y fraction at +$07 followed by a two-byte integer. Motion subtracts the signed speed. | `01:8211`, `02:D7A7`, `02:D7AB`, `02:D7BE` |
| Type 3 slot | +$0E | 1 | Visibility byte, separate from activity. The camera service writes zero or $81 after each phase. | `80:DD1E`, `02:D92E`, `02:D658`, `02:D65F` |
| Type 3 slot | +$1A | 2 | Signed horizontal speed, 256 units per pixel per movement update. | `01:8216`, `02:D793`, `01:8271` |
| Type 3 slot | +$1C | 2 | Signed upward speed on the same scale. The integrator subtracts it from screen Y. | `01:821B`, `02:D7A9`, `01:8273` |
| Type 3 slot | +$34 | 1 | Local byte countdown shared by wait and movement. Wait tests before decrementing. Travel tests after movement and decrement. | `01:822A`, `01:8244`, `01:8249`, `01:8257`, `01:8266` |
| ROM data bank $06 | $9B71 | 36 | Nine little-endian integer X,Y pairs, stride four. Subtypes 0 through 2 start at (128,0), 3 at (256,112), 4 at (0,112) and 5 through 8 at (128,112). | `01:8209`, `01:820E` |
| ROM data bank $06 | $9B95 | 36 | Signed VX,VY words, stride four. In whole pixels per step, 0 through 2 use (0,-6), 3 uses (-6,0), 4 uses (6,0), then 5 through 8 use (-4,4), (4,4), (4,-4), (-4,-4) respectively. Positive VY moves upward. The computed final integer positions for 0 through 8 are (128,120), (128,48), (128,84), (136,112), (120,112), (8,-8), (248,-8), (248,232), (8,232), absent outside writes. | `01:8213`, `01:8218` |
| ROM data bank $06 | $9BB9 | 18 | Wait and travel bytes in subtype order, decimal update counts. Pairs are (1,20), (13,8), (7,14), (1,20), (1,20), followed by four copies of (1,30). Final movement is on call wait + 1 + travel after initialization. | `01:8227`, `01:8254` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9A45` | `4B 9A` | `80` | `80:9A4B` | `80:9A42` | Eligibility test for submode zero. |
| `80:9A47` | `72 9A` | `80` | `80:9A72` | `80:9A42` | Submode two takes the jump to the optional sequence. |
| `80:9A73` | `CE BE` | `80` | `80:BECE` | `80:9A72` | Direct jump into the sequence wrapper. |
| `80:9A63` | `9D A4` | `80` | `80:A49D` | `80:9A62` | Build the ownership bit mask. |
| `80:BEDB` | `C0 DC` | `80` | `80:DCC0` | `80:BEDA` | Ordinary enemy scan used directly by this sequence. |
| `80:BF03` | `17 BF` | `80` | `80:BF17` | `80:BED6` | Setup at offset zero. |
| `80:BF05` | `AD BF` | `80` | `80:BFAD` | `80:BED6` | Offset two issues the first request. |
| `80:BF07` | `D8 BF` | `80` | `80:BFD8` | `80:BED6` | Offset four issues the second request. |
| `80:BF09` | `11 C0` | `80` | `80:C011` | `80:BED6` | Offset six runs the intermediate countdown. |
| `80:BF0B` | `52 C0` | `80` | `80:C052` | `80:BED6` | Offset eight sets up the last countdown. |
| `80:BF0D` | `6B C0` | `80` | `80:C06B` | `80:BED6` | Offset $0A issues the last request. |
| `80:BF15` | `D6 C1` | `80` | `80:C1D6` | `80:BED6` | Offset $12 leaves the sequence. |
| `80:BFCF` | `29 81 01` | encoded | `01:8129` | `80:BFCE` | Request [3,5) in descending order. |
| `80:BFED` | `29 81 01` | encoded | `01:8129` | `80:BFEC` | Request [5,9) in descending order. |
| `80:C080` | `29 81 01` | encoded | `01:8129` | `80:C07F` | Request [0,3) in descending order. |
| `01:8131` | `A7 D8 02` | encoded | `02:D8A7` | `01:8130` | First-free enemy record probe. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Ordinary dispatch including the pre-update snapshot. |
| `80:FB01` | `14 FD` | `80` | `80:FD14` | `80:DD24` | Root word in the dispatcher's program bank. $FA2F + 2 * $69. |
| `80:FD15` | `F1 81 01` | encoded | `01:81F1` | `80:FD14` | Long call operand in the assigned bridge. |
| `01:81FA` | `FE 81` | `01` | `01:81FE` | `01:81F3` | Main offset zero, initialize. |
| `01:81FC` | `39 82` | `01` | `01:8239` | `01:81F3` | Main offset two, secondary dispatch. |
| `01:823E` | `44 82` | `01` | `01:8244` | `01:823B` | Secondary offset zero, wait. |
| `01:8240` | `5E 82` | `01` | `01:825E` | `01:823B` | Secondary offset two, move. |
| `01:8242` | `6F 82` | `01` | `01:826F` | `01:823B` | Secondary offset four, release. |
| `01:820A` | `71 9B` | `06` | `06:9B71` | `01:8209` | First word of each position pair under DB = $06. |
| `01:820F` | `73 9B` | `06` | `06:9B73` | `01:820E` | Second word of each position pair. |
| `01:8214` | `95 9B` | `06` | `06:9B95` | `01:8213` | First signed velocity column. |
| `01:8219` | `97 9B` | `06` | `06:9B97` | `01:8218` | Second signed velocity column. |
| `01:8228` | `B9 9B` | `06` | `06:9BB9` | `01:8227` | First timing byte of each pair. |
| `01:8255` | `BA 9B` | `06` | `06:9BBA` | `01:8254` | Second timing byte of each pair. |
| `01:822F` | `67 B9 04` | encoded | `04:B967` | `01:822E` | Set the subtype selector. |
| `01:824C` | `4A B9 04` | encoded | `04:B94A` | `01:824B` | Advance the actor clock while waiting. |
| `01:825F` | `8E D7 02` | encoded | `02:D78E` | `01:825E` | Integrate one constant velocity step. |
| `01:8263` | `4A B9 04` | encoded | `04:B94A` | `01:8262` | Advance the clock after movement. |
| `01:8278` | `28 D9 02` | encoded | `02:D928` | `01:8277` | Clear the record without a placement lookup. |
| `01:81F7` | `36 D6 02` | encoded | `02:D636` | `01:81F6` | Long visibility tail after all local states. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8036

Bank evidence from reset, after the word copy loops.

```asm
; Source    M   X   Instruction       Interpretation
80:8036  16  16   SEP #$30          ; Use byte A and indexes for the bank change.
80:8038   8   8   LDA #$06          ; Load $06.
80:803A   8   8   PHA
80:803B   8   8   PLB               ; Pop that byte into DB. This is the bank assumed for the indexed parameter reads below.
```

### 80:9A40

Mode two uses byte registers and direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9A40   8   8   LDX $D2           ; Read the stage-entry submode as an even byte offset.
80:9A42   8   8   JMP ($9A45,X)     ; Offset zero tests eligibility, two enters the optional sequence and four bypasses it.
```

### 80:9A4B

Bypass stage zero or an excluded selection.

```asm
; Source    M   X   Instruction       Interpretation
80:9A4B   8   8   STZ $1FD5         ; Begin with the bypass flag clear.
80:9A4E   8   8   LDX $1FAE         ; Read the selected stage as one byte.
80:9A51   8   8   BNE $80:9A5D      ; Only a nonzero stage goes to the eligibility table.
80:9A53   8   8   LDA #$01
80:9A55   8   8   STA $1FD5         ; Raise the bypass flag.
80:9A58   8   8   LDA #$04
80:9A5A   8   8   STA $D2           ; Choose direct preparation at offset four.
80:9A5C   8   8   RTS
```

### 80:9A5D

Nonzero stage test and the dedicated route to the group sequencer.

```asm
; Source    M   X   Instruction       Interpretation
80:9A5D   8   8   LDA $891D,X       ; Of the 15 reviewed indices, only stages 1 through 8 have a nonzero byte at DB:$891D + stage.
80:9A60   8   8   BEQ $80:9A53      ; A zero entry takes the bypass.
80:9A62   8   8   JSR $A49D         ; Build the ownership mask from bit 6 of eight bytes spaced two apart at $1FBC.
80:9A65   8   8   LDX $1FAE
80:9A68   8   8   AND $892C,X       ; Intersect the returned byte with the selected stage's mask at DB:$892C + X.
80:9A6B   8   8   BNE $80:9A53      ; An acquired weapon takes the bypass.
80:9A6D   8   8   LDA #$02
80:9A6F   8   8   STA $D2           ; Choose optional entry for a later dispatch.
80:9A71   8   8   RTS
```

### 80:9A72

Selected entry for stage submode two.

```asm
; Source    M   X   Instruction       Interpretation
80:9A72   8   8   JMP $BECE         ; The word at $9A47 points here when $D2 is two. Jump to the sequence controller.
```

### 80:BECE

Sequence wrapper. The actor allocation requests precede the scan in the same wrapper call.

```asm
; Source    M   X   Instruction       Interpretation
80:BECE   8   8   PHD               ; Save D before using the first enemy record as working space.
80:BECF   8   8   PEA $0D18
80:BED2   8   8   PLD               ; Set D to $0D18. In particular +$35 now means $0D4D.
80:BED3   8   8   LDX $00D3         ; Read the even, absolute sequence phase from $00D3.
80:BED6   8   8   JSR ($BF03,X)     ; Index ten two-byte entries at $80:BF03 through $80:BF16.
80:BED9   8   8   PLD               ; Restore the saved direct page.
80:BEDA   8   8   JSR $DCC0         ; Run the ordinary 15-record enemy pass after the phase handler returns.
80:BEDD   8   8   JSR $DB07         ; Call the separate effect pass.
80:BEE0   8   8   LDA $00D3
80:BEE3   8   8   CMP #$04          ; Test the phase after both scans.
80:BEE5   8   8   BCC $80:BEFC      ; Phases below four cannot take this shortcut.
80:BEE7   8   8   CMP #$12
80:BEE9   8   8   BCS $80:BEFC      ; Exclude phase $12 and higher.
80:BEEB   8   8   LDA $00A9
80:BEEE   8   8   AND #$D0          ; Mask the input byte with $D0.
80:BEF0   8   8   BEQ $80:BEFC      ; No selected input leaves the sequence unchanged.
80:BEF2   8   8   LDA #$01
80:BEF4   8   8   STA $0D4D         ; Seed the exit timer with one.
80:BEF7   8   8   LDA #$12
80:BEF9   8   8   STA $00D3         ; Select phase $12, potentially bypassing later actor requests.
80:BEFC   8   8   PEA $0000
80:BEFF   8   8   PLD               ; Restore D to zero for the next service.
80:BF00   8   8   JMP $DD59         ; Tail-call the next common pass.
```

### 80:BF17

The sequence initially touches the first two records.

```asm
; Source    M   X   Instruction       Interpretation
80:BF17   8   8   INC $00           ; Increment the first activity byte via D = $0D18.
80:BF19   8   8   INC $0D58         ; Increment the next record's activity byte at stride $40. Exact subsequent occupancy depends on the incoming state.
```

### 80:BF5E

Preserve the selected stage during sequence setup.

```asm
; Source    M   X   Instruction       Interpretation
80:BF5E   8   8   LDA $1FAE         ; Fetch the original selection.
80:BF61   8   8   STA $0D3E         ; Save it at $0D3E for the exit handler.
80:BF64   8   8   DEC A
80:BF65   8   8   STA $1F18         ; Store the zero-based selection separately.
80:BF68   8   8   LDA #$0F
80:BF6A   8   8   STA $1FAE         ; Temporarily use stage $0F. This does not constitute a level placement for ID $69.
```

### 80:BFA5

Complete the initial phase with the working direct page restored to $0D18.

```asm
; Source    M   X   Instruction       Interpretation
80:BFA5   8   8   STZ $35           ; Clear the phase counter.
80:BFA7   8   8   LDA #$02
80:BFA9   8   8   STA $00D3         ; Select phase two.
80:BFAC   8   8   RTS
```

### 80:BFAD

A 32-count lead-in precedes the first request.

```asm
; Source    M   X   Instruction       Interpretation
80:BFAD   8   8   LDA $35
80:BFAF   8   8   CMP #$20          ; Check the counter before incrementing.
80:BFB1   8   8   BCS $80:BFBA      ; At or above $20, request the horizontal pair.
80:BFB3   8   8   LSR A
80:BFB4   8   8   STA $00B4         ; Publish the half-count while waiting.
80:BFB7   8   8   INC $35           ; Advance one count.
80:BFB9   8   8   RTS
```

### 80:BFBA

Issue the horizontal pair once the lead-in is complete.

```asm
; Source    M   X   Instruction       Interpretation
80:BFBA   8   8   LDA #$18          ; Begin the request branch with 24 decimal.
80:BFBC   8   8   STA $35           ; Initialize the next phase's countdown.
80:BFBE   8   8   LDA #$6F
80:BFC0   8   8   STA $29           ; Write the companion state byte.
80:BFC2   8   8   STZ $2A           ; Clear its neighbor.
80:BFC4   8   8   LDA #$03
80:BFC6   8   8   STA $0000         ; Inclusive lower bound three.
80:BFC9   8   8   LDA #$05
80:BFCB   8   8   STA $0001         ; Exclusive upper bound five.
80:BFCE   8   8   JSL $018129       ; The descending producer attempts subtype four then three.
80:BFD2   8   8   LDA #$04
80:BFD4   8   8   STA $00D3         ; Select phase four before returning to the actor pass.
80:BFD7   8   8   RTS
```

### 80:BFD8

Second request uses a post-decrement test.

```asm
; Source    M   X   Instruction       Interpretation
80:BFD8   8   8   DEC $35           ; Decrement the byte starting at 24.
80:BFDA   8   8   BEQ $80:BFF1      ; Zero advances to the next setup path.
80:BFDC   8   8   LDA $35
80:BFDE   8   8   CMP #$04          ; Compare the updated count with four.
80:BFE0   8   8   BNE $80:BFF0      ; All other nonzero counts return directly.
80:BFE2   8   8   LDA #$05
80:BFE4   8   8   STA $0000         ; Inclusive lower bound five.
80:BFE7   8   8   LDA #$09
80:BFE9   8   8   STA $0001         ; Exclusive upper bound nine.
80:BFEC   8   8   JSL $018129       ; Attempt subtypes eight down to five on countdown visit 20.
80:BFF0   8   8   RTS
```

### 80:C007

Continuation of the phase-four zero path.

```asm
; Source    M   X   Instruction       Interpretation
80:C007   8   8   LDA #$60
80:C009   8   8   STA $35           ; Set the next countdown to 96.
80:C00B   8   8   LDA #$06
80:C00D   8   8   STA $00D3         ; Select phase six.
80:C010   8   8   RTS
```

### 80:C011

Phase six waits for its own counter.

```asm
; Source    M   X   Instruction       Interpretation
80:C011   8   8   DEC $35
80:C013   8   8   BEQ $80:C01A      ; Zero enters the transition at $C01A.
80:C015   8   8   JSL $0180B8       ; Nonzero invokes the companion routine before returning.
80:C019   8   8   RTS
```

### 80:C027

Seed the phase-eight counter on the transition.

```asm
; Source    M   X   Instruction       Interpretation
80:C027   8   8   LDA #$1F
80:C029   8   8   STA $35           ; Load 31 before the phase switch.
```

### 80:C04C

Enter the signed countdown phase.

```asm
; Source    M   X   Instruction       Interpretation
80:C04C   8   8   LDA #$08
80:C04E   8   8   STA $00D3         ; Select offset eight.
80:C051   8   8   RTS
```

### 80:C052

Phase eight tests the signed counter before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
80:C052   8   8   LDA $35
80:C054   8   8   BMI $80:C05D      ; A negative counter selects the transition.
80:C056   8   8   JSL $01819A       ; Nonnegative values take the companion update.
80:C05A   8   8   DEC $35           ; Count down through zero.
80:C05C   8   8   RTS
```

### 80:C05D

Write the subsequent countdown twice, then advance the phase.

```asm
; Source    M   X   Instruction       Interpretation
80:C05D   8   8   LDA #$30
80:C05F   8   8   STA $35           ; Write $30. The next store replaces it before a counter read.
80:C061   8   8   LDA #$FF
80:C063   8   8   STA $35           ; The effective start for phase $0A is $FF.
80:C065   8   8   LDA #$0A
80:C067   8   8   STA $00D3         ; Advance to phase $0A.
80:C06A   8   8   RTS
```

### 80:C06B

Third request on the phase-$0A post-decrement path.

```asm
; Source    M   X   Instruction       Interpretation
80:C06B   8   8   DEC $35           ; This phase decrements before testing.
80:C06D   8   8   BEQ $80:C08B      ; Zero takes the subsequent transition.
80:C06F   8   8   LDA $35
80:C071   8   8   CMP #$18          ; Compare the remaining counter with 24 decimal.
80:C073   8   8   BNE $80:C0A7      ; Other nonzero values return. With uninterrupted decrement the request occurs on visit 231.
80:C075   8   8   LDA #$00
80:C077   8   8   STA $0000         ; Inclusive lower bound zero.
80:C07A   8   8   LDA #$03
80:C07C   8   8   STA $0001         ; Exclusive upper bound three.
80:C07F   8   8   JSL $018129       ; Attempt subtypes two, one and zero in that order.
```

### 80:C1D6

Phase $12 checks the exit timer.

```asm
; Source    M   X   Instruction       Interpretation
80:C1D6   8   8   DEC $35
80:C1D8   8   8   BNE $80:C1FE      ; A nonzero result bypasses stage restoration. The input shortcut seeds one, so the next decrement reaches zero.
```

### 80:C1EA

Restore the stage on the exit path.

```asm
; Source    M   X   Instruction       Interpretation
80:C1EA   8   8   LDA $0D3E         ; Retrieve the saved selection.
80:C1ED   8   8   STA $1FAE         ; Restore the selected stage.
80:C1F0   8   8   LDA #$04
80:C1F2   8   8   STA $00D2         ; Continue to preparation at submode four.
80:C1F5   8   8   STZ $00D3         ; Reset the sequence phase.
80:C1F8   8   8   STZ $00D4         ; Clear its nested state.
80:C1FB   8   8   STZ $00D5         ; Clear the next state byte.
```

### 01:8129

Create one type 3 record per subtype in a descending half-open interval.

```asm
; Source    M   X   Instruction       Interpretation
01:8129   8   8   SEP #$20          ; Use byte A for the bounds and actor fields.
01:812B   8   8   REP #$10          ; Keep a word-sized X for the slot address.
01:812D   8  16   DEC $0001         ; Decrement the exclusive upper bound first. The new byte is the subtype.
01:8130   8  16   JSL $02D8A7       ; Call the first-free allocator. The following instruction does not test the allocator's Z result.
01:8134   8  16   INC $0000,X       ; Increment the activity byte at the returned address.
01:8137   8  16   LDA #$69
01:8139   8  16   STA $000A,X       ; Write actor ID $69.
01:813C   8  16   LDA $0001         ; Read the decremented counter again.
01:813F   8  16   STA $000B,X       ; Store it as the new actor's subtype.
01:8142   8  16   STZ $0001,X       ; Select the initialization routine.
01:8145   8  16   STZ $0002,X       ; Clear the secondary offset.
01:8148   8  16   STZ $0003,X       ; Clear the next local state byte. Position fractions remain untouched.
01:814B   8  16   LDA $0001
01:814E   8  16   CMP $0000         ; Compare the assigned subtype to the inclusive lower bound.
01:8151   8  16   BNE $01:812D      ; Repeat until the low subtype has also been assigned.
01:8153   8  16   SEP #$10          ; Restore byte indexes before the long return.
01:8155   8   8   RTL
```

### 02:D8A7

Allocation contract at the producer call. The supplied X width is already 16 bits.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Force word A and indexes.
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X       ; Read the first word of each candidate record.
02:D8AF  16  16   BEQ $02:D8C1      ; Zero means available. Leave its address in X.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Continue while X is below $10D8, for 15 records.
02:D8BC  16  16   SEP #$20          ; On exhaustion narrow A only.
02:D8BE   8  16   LDA #$01          ; Report one with Z clear. This result does not identify a free record.
02:D8C0   8  16   RTL
```

### 02:D8C1

Allocator success exit leaves X pointing at the candidate.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; On success set Z and narrow A, keeping X wide.
02:D8C3   8  16   RTL
```

### 80:DCC0

Ordinary type 3 pass reached immediately after the sequence phase runs.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Use the same lower address as the allocator.
80:DCC5  16   8   TCD               ; Set D to the current record.
80:DCC6  16   8   SEP #$30          ; Force A, X and Y to byte width.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip only a zero activity byte.
80:DCCC   8   8   JSR $DD10         ; Dispatch an active record through its ID.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A change of the scan mode can redirect the continuation.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add the 64-byte stride to the direct-page base.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Walk forward up to the exclusive end $10D8.
80:DCDF  16   8   SEP #$30          ; Return narrow registers.
80:DCE1   8   8   RTS
```

### 80:DD10

Save the integer position before dispatching via a bank-$80 table word.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Widen A only. The caller narrowed X at $80:DCC6.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save the previous X integer.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save the previous Y integer.
80:DD1A  16   8   SEP #$20          ; Use byte A again.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the previous visibility byte.
80:DD20   8   8   LDA $0A           ; Read the actor ID.
80:DD22   8   8   ASL A             ; Double $69 to $D2 for two-byte table entries.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read $80:FA2F + $D2 = $80:FB01. The word $FD14 stays in program bank $80.
```

### 80:FD14

Verified ID $69 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD14   8   8   JSL $0181F1       ; Long call to $01:81F1 switches program bank. D still points at this enemy slot.
80:FD18   8   8   RTS               ; Return to the local scan after the actor's long return.
```

### 01:81F1

Actor main dispatch and unconditional visibility tail.

```asm
; Source    M   X   Instruction       Interpretation
01:81F1   8   8   LDX $01           ; Read the main routine byte as an already-scaled index.
01:81F3   8   8   JSR ($81FA,X)     ; Select one of two word entries in bank $01. The local subroutine returns to $81F6.
01:81F6   8   8   JML $02D636       ; All paths tail-call $02:D636, including the path that just cleared the slot.
```

### 01:81FE

Install initial integer position, constant velocity, selector and wait counter from subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:81FE   8   8   LDA #$30          ; Use fixed flags $30.
01:8200   8   8   STA $11           ; Write actor flags.
01:8202   8   8   LDA $0B           ; Use the subtype supplied by the producer.
01:8204   8   8   ASL A
01:8205   8   8   ASL A             ; Two shifts give a four-byte index from $00 through $20 for subtypes zero through eight.
01:8206   8   8   TAX
01:8207   8   8   REP #$20          ; Use word A for the coordinate and velocity pairs. X stays narrow.
01:8209  16   8   LDA $9B71,X       ; Read start X from DB:$9B71 + 4 * subtype.
01:820C  16   8   STA $05           ; Replace only integer X. Slot +$04 is retained.
01:820E  16   8   LDA $9B73,X       ; Read start Y from the second word of the same record.
01:8211  16   8   STA $08           ; Replace only integer Y, leaving +$07 intact.
01:8213  16   8   LDA $9B95,X       ; Read signed horizontal speed from the parallel table.
01:8216  16   8   STA $1A           ; Store signed X velocity.
01:8218  16   8   LDA $9B97,X       ; Read upward-positive Y speed from the second word.
01:821B  16   8   STA $1C           ; Store signed Y velocity.
01:821D  16   8   SEP #$20          ; Return to byte A.
01:821F   8   8   LDA #$A9
01:8221   8   8   STA $16           ; Select family $A9.
01:8223   8   8   LDA $0B
01:8225   8   8   ASL A             ; Double the subtype for the two-byte timing rows.
01:8226   8   8   TAX
01:8227   8   8   LDA $9BB9,X       ; Read the initial wait from the first byte.
01:822A   8   8   STA $34           ; Seed the shared countdown.
01:822C   8   8   LDA $0B
01:822E   8   8   JSL $04B967       ; Use the subtype itself as selector. The service preserves status via PHP and PLP.
01:8232   8   8   LDA #$02
01:8234   8   8   STA $01           ; Advance to the active main routine.
01:8236   8   8   STZ $02           ; Start in wait phase zero. There is no integration on this call.
01:8238   8   8   RTS
```

### 01:8239

Active phase selects one of three routines in bank $01.

```asm
; Source    M   X   Instruction       Interpretation
01:8239   8   8   LDX $02           ; Load the secondary offset directly.
01:823B   8   8   JMP ($823E,X)     ; The selected routine returns through the original JSR at $01:81F3.
```

### 01:8244

Wait while advancing the actor's local clock.

```asm
; Source    M   X   Instruction       Interpretation
01:8244   8   8   LDA $34           ; Test the counter before decrementing.
01:8246   8   8   BEQ $01:8250      ; An already zero counter takes the separate transition path.
01:8248   8   8   DEC A
01:8249   8   8   STA $34           ; Commit the decremented count, including the update that reaches zero.
01:824B   8   8   JSL $04B94A       ; Advance the script once. The actor has still not moved.
01:824F   8   8   RTS
```

### 01:8250

One transition update with neither integration nor clock advance.

```asm
; Source    M   X   Instruction       Interpretation
01:8250   8   8   LDA $0B
01:8252   8   8   ASL A             ; Double the subtype for the timing row.
01:8253   8   8   TAX
01:8254   8   8   LDA $9BBA,X       ; Read its second byte, the travel count.
01:8257   8   8   STA $34           ; Reuse the same countdown field.
01:8259   8   8   LDA #$02
01:825B   8   8   STA $02           ; Select secondary offset two and return immediately.
01:825D   8   8   RTS
```

### 01:825E

Apply one full step before testing for the end of movement.

```asm
; Source    M   X   Instruction       Interpretation
01:825E   8   8   JSL $02D78E       ; Add signed VX and subtract signed VY in 1/256-pixel units.
01:8262   8   8   JSL $04B94A       ; Advance the local clock after motion.
01:8266   8   8   DEC $34           ; Consume one travel update.
01:8268   8   8   BNE $01:826E      ; Nonzero repeats this phase on the next dispatch.
01:826A   8   8   LDA #$04
01:826C   8   8   STA $02           ; Choose offset four. The final movement has already been committed.
01:826E   8   8   RTS
```

### 01:826F

Clear motion and release the record on the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:826F   8   8   REP #$20          ; Use a word for each speed.
01:8271  16   8   STZ $1A           ; Zero VX.
01:8273  16   8   STZ $1C           ; Zero VY.
01:8275  16   8   SEP #$20
01:8277   8   8   JSL $02D928       ; Clear the slot without rearming a streamed placement.
01:827B   8   8   RTS               ; Return to $01:81F6. The shared visibility call still follows.
```

### 02:D78E

Establish the sign convention and exact fractional arithmetic for the movement call.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Preserve the caller's status.
02:D78F   8   8   REP #$21          ; Widen A and clear carry.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add signed VX to the low two bytes of X, starting at its fraction.
02:D795  16   8   STA $04           ; Store the updated low word.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Use a zero extension for nonnegative VX.
02:D79F   8   8   DEC A             ; Use $FF for negative VX.
02:D7A0   8   8   ADC $06           ; Propagate the carry into the high position byte.
02:D7A2   8   8   STA $06           ; Finish the X coordinate.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract VY from the low word of Y, making positive VY upward.
02:D7AB  16   8   STA $07           ; Store the new fractional and low integer bytes.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000         ; Prepare the sign extension in scratch.
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Nonnegative VY uses zero.
02:D7B6   8   8   DEC $0000         ; Negative VY uses $FF.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Propagate the borrow into the high Y byte.
02:D7BE   8   8   STA $09           ; Finish the Y coordinate.
02:D7C0   8   8   PLP               ; Restore the original widths.
```

### 02:D7C1

Return from the motion helper.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The caller now performs the clock advance with byte A and indexes.
```

### 02:D928

Release reached directly from secondary offset four.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Use 16-bit stores.
02:D92A  16   8   STZ $00           ; Clear activity and the main routine.
02:D92C  16   8   STZ $02           ; Clear the secondary state and adjacent byte.
02:D92E  16   8   STZ $0E           ; Clear the visibility and flag pair at +$0E. The subsequent visibility tail may rewrite +$0E.
02:D930  16   8   SEP #$20          ; Return to byte A.
02:D932   8   8   RTL
```

### 02:D636

Shared integer camera test. The caller reaches this branch after every local phase.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Bias by 32 pixels.
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned differences outside the horizontal window [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y and apply the same bias.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Inside the vertical window [-32,256), branch to the submission path.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside the window clear +$0E. This alone does not retire the actor.
02:D65A   8   8   RTL
```

### 02:D65B

Accepted visibility path, before further output processing.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Narrow A for the status store.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 to +$0E even if the actor just cleared +$00. This does not rewrite the activity byte.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/README.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-wall-shock.md`

## Open questions

- Only the supplied USA revision was examined. No emulator trace establishes entry on a particular run, available slots, actual actor overlap, frame pacing or what the display service shows. The three request sites are conditional. The later groups can be skipped.
- The producer does not branch on allocator failure. The ordinary reservation contract guarantees a valid record only on success. No exhaustion behavior was exercised or assumed. Subtype bounds come from the three callers, with no defensive index check in the actor.
- The bank-$06 interpretation follows the reset data bank and the matching contiguous records. The full data-bank history of every intervening task was not traced. The bank-$80 scheduler addresses use the high mirror of the same lower-bank instructions for this revision.
- The stage-route review establishes the optional entry, while the packet directory by itself does not show these scripted requests. No named managed equivalent, collision role or direct gameplay placement was established here.
