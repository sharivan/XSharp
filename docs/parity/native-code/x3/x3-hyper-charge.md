# X3 — Hyper Charge selection, stock latches and conditional energy debit

USA X3 uses three different tests on the resource at $1FCB. Shoulder cycling admits selection $12 when bit 6 of $1FCC is set. Phase zero requires ($1FCC & $7F) == $5C to activate, and the dispatcher clears an existing phase when ($1FCC & $3F) == 0. A charged emission reaching the debit helper instead tests all 14 energy bits. With DB=$06, its cost is $0400 or $0200 with armor mask $05, with no extra charge at index $12. The shot builder can skip this helper entirely when player +$AC bit $08 is set. XSharp comparisons should keep this bypass and the optional third stock separate from the two ordinary shots. The existing capture has 16 unpatched resource decreases across 1,687 CPU-entry rows. Its SHA-256 matches the receipt. All assembly findings here are static.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$33 | 1 | Selected weapon as an even byte offset. Hyper is $12 and the absolute alias is $0A0B. | `04:B012`, `04:B03E`, `04:AA62`, `04:A534`, `04:A566` |
| Player direct page $09D8 | +$BE | 1 | Phase byte with values $00 idle, $02 ready, $04 stock consumption, $06 resume. | `04:AA4D`, `04:AA4F`, `04:AA90`, `04:AB3A`, `04:AB47`, `04:AB5B`, `04:B0AB` |
| Player direct page $09D8 | +$AC | 1 | Flags include $80 active, $04 initialization latch, temporary $20 firing block and $08 debit bypass. The state callback is followed by clearing mask $29. | `04:AAA1`, `04:AA98`, `04:AA73`, `04:AB13`, `04:AE85`, `04:AE90`, `04:A527`, `04:8246` |
| Player direct page $09D8 | +$37 | 1 | Held input high byte. Bit 6 allows starting the pair in phase two. | `04:AAEF`, `04:AAF1` |
| Player direct page $09D8 | +$8E | 2 | Two separate stock bytes at +$8E and +$8F. Both start at $02 and clear independently. | `04:AAFB`, `04:AAFD`, `04:AB1D`, `04:AE77`, `04:AB3D`, `04:AB3F` |
| Player direct page $09D8 | +$B7 | 1 | Third stock. Initialized to $02 only with $1FB2 bit 7 set, included in the return-to-ready check. | `04:AAFF`, `04:AB04`, `04:AB08`, `04:AB41` |
| Player direct page $09D8 | +$59 | 1 | Shot request passed to the debit helper. Request $04 additionally invokes the surcharge table. | `04:AB17`, `04:AE73`, `04:A52D`, `04:A59F` |
| Weapon resource words $1FB9 | +$12 | 2 | Hyper resource at $1FCB. Low byte is fractional. High byte bits 0 through 5 hold whole points, bit 6 marks selectable, and both high flags are set on debit. | `04:B014`, `04:B040`, `04:AA46`, `04:AA68`, `04:A57F`, `04:A593`, `04:A5C7` |
| Armor inventory | $1FD1 | 1 | Only the low byte is significant in the word loads. Helmet $01 and body $04 together enable the base discount. Helmet alone discounts the extra table. | `04:A571`, `04:A574`, `04:A5AA`, `04:A5AD` |
| Base cost table $06:B352 | +$12 | 2 | Word at $06:B364 is $0400, four whole energy units. | `04:A56B` |
| Additional cost table $06:B368 | +$12 | 2 | Word at $06:B37A is $0000 for Hyper, including request $04. | `04:A5A4` |
| Shot slot indexed by Y | +$0A | 1 | Candidate shot type retained for Hyper even though its selection byte is nonzero. | `04:A50A`, `04:A519`, `04:A538`, `04:A54F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8205` | `46 AA` | `04` | `04:AA46` | `04:8204` | Player update calls the Hyper dispatcher in bank $04. |
| `04:B004` | `A5 B0` | `04` | `04:B0A5` | `04:B003` | Outgoing selection cleanup for descending cycling. |
| `04:B032` | `A5 B0` | `04` | `04:B0A5` | `04:B031` | Outgoing selection cleanup for ascending cycling. |
| `04:AA54` | `5C AA` | `04` | `04:AA5C` | `04:AA51` | Phase $00 checks the selection and full bar. |
| `04:AA56` | `BF AA` | `04` | `04:AABF` | `04:AA51` | Phase $02 waits for held fire. |
| `04:AA58` | `3D AB` | `04` | `04:AB3D` | `04:AA51` | Phase $04 watches the three stocks. |
| `04:AA5A` | `4A AB` | `04` | `04:AB4A` | `04:AA51` | Phase $06 restores presentation after the menu. |
| `04:AB0B` | `EB AD` | `04` | `04:ADEB` | `04:AB0A` | Classify the first release, preserving two result flags. |
| `04:AB5E` | `92 AA` | `04` | `04:AA92` | `04:AB5D` | Resume uses this interior entry to preserve the chosen phase. |
| `04:AE8A` | `07 A4` | `04` | `04:A407` | `04:AE89` | Second wall shot for player state $10. |
| `04:AE95` | `2F A3` | `04` | `04:A32F` | `04:AE94` | Second wall shot for player state $12. |
| `04:A37B` | `CA A4` | `04` | `04:A4CA` | `04:A37A` | First launcher uses the common builder after a successful slot lookup. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Second launcher reaches the same builder. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Conditional resource debit. The empty return sets C and Z. |
| `04:A372` | `C4 D8 02` | encoded | `02:D8C4` | `04:A371` | Long call to find the free shot record before evaluating the debit. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Long call to find the free shot record before evaluating the debit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8002

Establish the player direct page. SEP forces both registers to byte width regardless of entry flags.

```asm
; Source    M   X   Instruction       Interpretation
04:8002   8   8   SEP #$30          ; The player path starts with byte accumulator and indexes.
04:8004   8   8   PEA $09D8         ; The stacked word is the player base.
04:8007   8   8   PLD               ; Set D to $09D8. In particular, +$33 aliases $0A0B.
```

### 04:8204

Call the Hyper dispatcher before the shared charge handlers.

```asm
; Source    M   X   Instruction       Interpretation
04:8204   8   8   JSR $AA46         ; Dispatch by +$BE before ordinary charge processing.
04:8207   8   8   JSR $AB61         ; The callee starts with the stored-shot handlers.
```

### 04:823F

State dispatch and cleanup of transient gates.

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; The current player state indexes a bank $04 word table.
04:8241   8   8   JSR ($824B,X)     ; Call this state's handler before clearing temporary bits.
04:8244   8   8   LDA #$29
04:8246   8   8   TRB $AC           ; Clear mask $29 including the debit bypass bit $08.
04:8248   8   8   JMP $A600         ; Continue common player processing.
```

### 04:AFFD

Cycle downward by even selection offsets with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
04:AFFD   8   8   LDA $3A
04:AFFF   8   8   BIT #$20          ; Test the first shoulder input bit.
04:B001   8   8   BEQ $04:B02D      ; Try the other direction when clear.
04:B003   8   8   JSR $B0A5         ; Clear the old Hyper state before scanning.
04:B006   8   8   LDA $33
04:B008   8   8   BEQ $04:B01B      ; From zero start at the final entry.
04:B00A   8   8   CMP #$02
04:B00C   8   8   BEQ $04:B021      ; Selection $02 falls back to the buster.
04:B00E   8   8   DEC $33           ; Two decrements move by one 16-bit resource record.
04:B010   8   8   DEC $33
04:B012   8   8   LDX $33
04:B014   8   8   BIT $1FBA,X       ; BIT copies high-byte bit 6 into V. At index $12 this reads $1FCC.
04:B017   8   8   BVS $04:B045      ; Accept the marked entry without comparing its amount.
04:B019   8   8   BRA $04:B006      ; Otherwise continue scanning.
```

### 04:B01B

Wrap the descending scan.

```asm
; Source    M   X   Instruction       Interpretation
04:B01B   8   8   LDA #$14
04:B01D   8   8   STA $33           ; Start with offset $14.
04:B01F   8   8   BRA $04:B012      ; Test this entry before decrementing.
```

### 04:B021

Select the buster at the end of a scan.

```asm
; Source    M   X   Instruction       Interpretation
04:B021   8   8   JSR $B0A5         ; Apply the outgoing selection cleanup.
04:B024   8   8   STZ $33           ; Select offset zero.
04:B026   8   8   LDA #$04
04:B028   8   8   STA $1F23         ; Set the selection change byte to $04.
04:B02B   8   8   BRA $04:B06E      ; Continue with the new weapon.
```

### 04:B02D

Cycle upward using the same availability bit.

```asm
; Source    M   X   Instruction       Interpretation
04:B02D   8   8   BIT #$10
04:B02F   8   8   BEQ $04:B096      ; No second shoulder bit ends the scan.
04:B031   8   8   JSR $B0A5         ; Retire any outgoing Hyper state.
04:B034   8   8   LDA $33
04:B036   8   8   CMP #$14
04:B038   8   8   BEQ $04:B021      ; Wrap the last entry to the buster.
04:B03A   8   8   INC $33           ; Advance the selection by two bytes.
04:B03C   8   8   INC $33
04:B03E   8   8   LDX $33
04:B040   8   8   BIT $1FBA,X       ; Test the high byte of the next resource word.
04:B043   8   8   BVC $04:B034      ; Keep scanning while bit 6 is absent.
```

### 04:B0A5

Clear Hyper latches when leaving selection $12.

```asm
; Source    M   X   Instruction       Interpretation
04:B0A5   8   8   LDA $33
04:B0A7   8   8   CMP #$12
04:B0A9   8   8   BNE $04:B0C4      ; Other selections skip this cleanup.
04:B0AB   8   8   STZ $BE           ; Return to phase zero without resetting energy.
04:B0AD   8   8   LDA #$86
04:B0AF   8   8   TRB $AC           ; Clear bits $80, $04 and $02.
04:B0B1   8   8   STZ $8E           ; Clear the first stored shot.
04:B0B3   8   8   STZ $8F           ; Clear the second stored shot.
04:B0B5   8   8   STZ $B7           ; Also clear the additional stock.
04:B0B7   8   8   STZ $58           ; Clear common charge state, palette phase, timer and counter.
04:B0B9   8   8   STZ $5B
04:B0BB   8   8   STZ $5A
04:B0BD   8   8   STZ $57
04:B0BF   8   8   JSR $AD76         ; Invoke common charge cleanup with bit $80 now clear.
04:B0C2   8   8   BRA $04:B0C4      ; Branch to the shared return.
```

### 04:B0C4

Return to the selection scan.

```asm
; Source    M   X   Instruction       Interpretation
04:B0C4   8   8   RTS               ; Both cleanup and non-Hyper paths return here.
```

### 04:AA46

Retire an empty active phase and dispatch, using byte indexes as established by the player update.

```asm
; Source    M   X   Instruction       Interpretation
04:AA46   8   8   LDA $1FCC         ; Read the high byte of selection $12 independently of the current weapon.
04:AA49   8   8   AND #$3F          ; Discard both flag bits and ignore the fractional low byte.
04:AA4B   8   8   BNE $04:AA4F      ; Any whole point retains the phase.
04:AA4D   8   8   STZ $BE           ; Reset phase before indexing the table.
04:AA4F   8   8   LDX $BE
04:AA51   8   8   JMP ($AA54,X)     ; Index the four little-endian words by byte offsets 0, 2, 4 or 6.
```

### 04:AA5C

Phase zero checks selection and full resource, then handles incomplete activation.

```asm
; Source    M   X   Instruction       Interpretation
04:AA5C   8   8   LDA $02
04:AA5E   8   8   CMP #$2C
04:AA60   8   8   BEQ $04:AABE      ; Player state $2C skips this phase.
04:AA62   8   8   LDA $33
04:AA64   8   8   CMP #$12
04:AA66   8   8   BNE $04:AABE      ; Only selection $12 proceeds.
04:AA68   8   8   LDA $1FCC
04:AA6B   8   8   AND #$7F          ; Ignore bit 7 but keep the selection marker in bit 6.
04:AA6D   8   8   CMP #$5C
04:AA6F   8   8   BEQ $04:AA8E      ; The masked high byte must equal $5C. The low byte is never read here.
04:AA71   8   8   LDA #$20
04:AA73   8   8   TSB $AC           ; Set the $20 firing block for this update.
04:AA75   8   8   LDA #$80
04:AA77   8   8   TRB $AC           ; Clear the active bit.
04:AA79   8   8   LDA #$04
04:AA7B   8   8   TRB $AC           ; Test the previous $04 bit while clearing it.
04:AA7D   8   8   BEQ $04:AABE      ; If it was clear, skip the stock and palette cleanup.
04:AA7F   8   8   STZ $8E           ; Clear all three stock bytes.
04:AA81   8   8   STZ $8F
04:AA83   8   8   STZ $B7
04:AA85   8   8   STZ $5B           ; Zero the palette phase, timer and selector.
04:AA87   8   8   STZ $5A
04:AA89   8   8   STZ $82
04:AA8B   8   8   JMP $B6D6         ; Tail-call the normal palette selector.
```

### 04:AA8E

Enter ready mode or resume common initialization from phase six.

```asm
; Source    M   X   Instruction       Interpretation
04:AA8E   8   8   LDA #$02
04:AA90   8   8   STA $BE           ; Store the ready phase. Resume jumps directly to $AA92.
04:AA92   8   8   LDA #$02
04:AA94   8   8   TSB $AC           ; Set flag $02.
04:AA96   8   8   LDA #$04
04:AA98   8   8   TSB $AC           ; Latch $04 and test its previous value.
04:AA9A   8   8   BNE $04:AA9F      ; Skip duplicate initialization if it was already set.
04:AA9C   8   8   JSR $B6A2         ; Request the associated actor via the bank-local helper.
04:AA9F   8   8   LDA #$80
04:AAA1   8   8   TSB $AC           ; Set the Hyper active flag.
04:AAA3   8   8   STZ $57           ; Clear charge progress.
04:AAA5   8   8   LDA #$04
04:AAA7   8   8   STA $5B           ; Initialize the common phase and timer to four.
04:AAA9   8   8   STA $5A
04:AAAB   8   8   BIT $1FB2
04:AAAE   8   8   BPL $04:AAB4      ; When $1FB2 bit 7 is clear choose selector four.
04:AAB0   8   8   LDA #$08
04:AAB2   8   8   BRA $04:AAB6      ; Otherwise retain selector eight.
```

### 04:AAB4

Finish charge presentation setup.

```asm
; Source    M   X   Instruction       Interpretation
04:AAB4   8   8   LDA #$04
04:AAB6   8   8   STA $82           ; Write the chosen palette selector.
04:AAB8   8   8   LDA #$02
04:AABA   8   8   JSL $01802B       ; Submit command $02.
04:AABE   8   8   RTS               ; Also the early return of phase zero.
```

### 04:AABF

Ready phase admission gates before sampling the held input.

```asm
; Source    M   X   Instruction       Interpretation
04:AABF   8   8   LDA $6E
04:AAC1   8   8   BNE $04:AB3C      ; A nonzero +$6E defers the pair.
04:AAC3   8   8   LDA $A3
04:AAC5   8   8   BMI $04:AB3C      ; A negative +$A3 also defers it.
04:AAC7   8   8   LDA $02
04:AAC9   8   8   CMP #$0E          ; Reject player states $0E, $4A, $4E, $4C, $50, $5C and $5E.
04:AACB   8   8   BEQ $04:AB3C
04:AACD   8   8   CMP #$4A
04:AACF   8   8   BEQ $04:AB3C
04:AAD1   8   8   CMP #$4E
04:AAD3   8   8   BEQ $04:AB3C
04:AAD5   8   8   CMP #$4C
04:AAD7   8   8   BEQ $04:AB3C
04:AAD9   8   8   CMP #$50
04:AADB   8   8   BEQ $04:AB3C
04:AADD   8   8   CMP #$5C
04:AADF   8   8   BEQ $04:AB3C
04:AAE1   8   8   CMP #$5E
04:AAE3   8   8   BEQ $04:AB3C
04:AAE5   8   8   LDX $7D
04:AAE7   8   8   BEQ $04:AAEF      ; Only a zero +$7D reaches the held-button test.
04:AAE9   8   8   LDA #$20
04:AAEB   8   8   TSB $AC           ; A busy count raises the $20 firing block instead.
04:AAED   8   8   BRA $04:AB3C      ; Return without starting the pair.
```

### 04:AAEF

Latch the requested shots from the held input.

```asm
; Source    M   X   Instruction       Interpretation
04:AAEF   8   8   LDA $37
04:AAF1   8   8   BIT #$40          ; Test held Shot at +$37 bit 6.
04:AAF3   8   8   BEQ $04:AB3C      ; No held input leaves the phase ready.
04:AAF5   8   8   LDA #$01
04:AAF7   8   8   TSB $AC           ; Mark the start in +$AC bit 0.
04:AAF9   8   8   LDA #$02
04:AAFB   8   8   STA $8E           ; Both ordinary stock bytes receive $02.
04:AAFD   8   8   STA $8F
04:AAFF   8   8   BIT $1FB2
04:AB02   8   8   BPL $04:AB08      ; Without $1FB2 bit 7, discard the additional stock.
04:AB04   8   8   STA $B7           ; The optional third stock also receives $02.
04:AB06   8   8   BRA $04:AB0A      ; Join the release classifier without clearing +$B7.
```

### 04:AB08

Route the first shot, including the wall case.

```asm
; Source    M   X   Instruction       Interpretation
04:AB08   8   8   STZ $B7           ; Clear the optional stock.
04:AB0A   8   8   JSR $ADEB         ; Classify player state via Z and V.
04:AB0D   8   8   BNE $04:AB2E      ; A nonmatch needs the airborne classifier.
04:AB0F   8   8   BVC $04:AB27      ; A match with V clear uses the ground routine.
04:AB11   8   8   LDA #$08
04:AB13   8   8   TSB $AC           ; For a wall match set the $08 debit bypass bit.
04:AB15   8   8   LDA #$06
04:AB17   8   8   STA $59           ; Queue request $06.
04:AB19   8   8   LDA #$08
04:AB1B   8   8   STA $A9           ; Store $08 in the shot's auxiliary source byte.
04:AB1D   8   8   STZ $8E           ; Consume the first stock.
04:AB1F   8   8   LDA #$05
04:AB21   8   8   JSL $01802B       ; Submit command $05.
04:AB25   8   8   BRA $04:AB38      ; Commit the in-progress phase.
```

### 04:AB27

Ground shot route.

```asm
; Source    M   X   Instruction       Interpretation
04:AB27   8   8   STZ $90           ; Clear the shared firing substate.
04:AB29   8   8   JSR $A873         ; Start the grounded sequence.
04:AB2C   8   8   BRA $04:AB38      ; Join the in-progress phase.
```

### 04:AB2E

Air route and common phase commit.

```asm
; Source    M   X   Instruction       Interpretation
04:AB2E   8   8   JSR $AE1F         ; Test the remaining player states for an airborne release.
04:AB31   8   8   BNE $04:AB3C      ; An unsupported state skips the phase write.
04:AB33   8   8   STZ $90           ; Clear the firing substate for an air shot.
04:AB35   8   8   JSR $A888         ; Begin the airborne sequence.
04:AB38   8   8   LDA #$04
04:AB3A   8   8   STA $BE           ; Store phase $04 after an accepted route.
04:AB3C   8   8   RTS               ; Return to the player update.
```

### 04:AB3D

Phase four checks all three stocks.

```asm
; Source    M   X   Instruction       Interpretation
04:AB3D   8   8   LDA $8E           ; Start the aggregate with the first stock.
04:AB3F   8   8   ORA $8F           ; Include the second shot.
04:AB41   8   8   ORA $B7           ; An optional third stock also keeps the phase busy.
04:AB43   8   8   BNE $04:AB49      ; Wait while any stock remains.
04:AB45   8   8   LDA #$02
04:AB47   8   8   STA $BE           ; Return to ready without a second full-bar check.
04:AB49   8   8   RTS
```

### 04:AB4A

Phase six waits on the ladder.

```asm
; Source    M   X   Instruction       Interpretation
04:AB4A   8   8   LDA $02
04:AB4C   8   8   CMP #$22          ; Check ladder state $22.
04:AB4E   8   8   BNE $04:AB51      ; A different state may resume immediately.
04:AB50   8   8   RTS               ; Leave phase six latched for the next update.
```

### 04:AB51

Choose the post-menu phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AB51   8   8   LDA $8E
04:AB53   8   8   BEQ $04:AB59      ; No first stock selects phase four.
04:AB55   8   8   LDA #$02
04:AB57   8   8   BRA $04:AB5B      ; A retained first stock selects phase two.
```

### 04:AB59

Resume without overwriting the chosen phase.

```asm
; Source    M   X   Instruction       Interpretation
04:AB59   8   8   LDA #$04
04:AB5B   8   8   STA $BE           ; Store phase two or four.
04:AB5D   8   8   JMP $AA92         ; Reinitialize from $AA92, bypassing the phase-two store at $AA90.
```

### 04:ADFB

Wall release classification and the ordinary V-clear return.

```asm
; Source    M   X   Instruction       Interpretation
04:ADFB   8   8   CMP #$10
04:ADFD   8   8   BEQ $04:AE1C      ; State $10 branches to set V with Z still set.
04:ADFF   8   8   CMP #$12
04:AE01   8   8   BEQ $04:AE1C      ; State $12 has the same wall return.
04:AE03   8   8   CMP #$14
04:AE05   8   8   BEQ $04:AE19      ; Other matches continue to the V-clear return.
04:AE07   8   8   CMP #$68
04:AE09   8   8   BEQ $04:AE19
04:AE0B   8   8   CMP #$6A
04:AE0D   8   8   BEQ $04:AE19
04:AE0F   8   8   CMP #$20
04:AE11   8   8   BEQ $04:AE19
04:AE13   8   8   CMP #$54
04:AE15   8   8   BEQ $04:AE19
04:AE17   8   8   CMP #$56
04:AE19   8   8   REP #$40          ; Clear V while preserving the comparison's Z result.
04:AE1B   8   8   RTS
```

### 04:AE1C

Wall return from the classifier.

```asm
; Source    M   X   Instruction       Interpretation
04:AE1C   8   8   SEP #$40          ; Set only V. Equality survives for the caller's BNE and BVC pair.
04:AE1E   8   8   RTS
```

### 04:AE5F

The second stored wall shot uses the same classifier.

```asm
; Source    M   X   Instruction       Interpretation
04:AE5F   8   8   JSR $ADEB         ; This path follows the stored-shot and selection checks.
04:AE62   8   8   BNE $04:AEB2      ; Test the airborne alternative when Z is clear.
04:AE64   8   8   BVC $04:AEAD      ; Branch to the ground handler when V is clear.
04:AE66   8   8   LDA $B6
04:AE68   8   8   BNE $04:AE71      ; A nonzero character byte uses request $08.
04:AE6A   8   8   LDX $8F
04:AE6C   8   8   LDA $B332,X       ; For X, the second stock indexes the request table in DB=$06.
04:AE6F   8   8   BRA $04:AE73      ; Join the common request setup.
```

### 04:AE71

Route a second wall shot through one of two launchers.

```asm
; Source    M   X   Instruction       Interpretation
04:AE71   8   8   LDA #$08
04:AE73   8   8   STA $59           ; Store the chosen request.
04:AE75   8   8   STZ $A9           ; Clear the auxiliary byte and second stock.
04:AE77   8   8   STZ $8F
04:AE79   8   8   LDA #$05
04:AE7B   8   8   STA $67           ; Temporarily set the limit to five.
04:AE7D   8   8   LDA $02
04:AE7F   8   8   CMP #$12
04:AE81   8   8   BEQ $04:AE8E      ; State $12 selects the wall-slide launcher.
04:AE83   8   8   LDA #$08
04:AE85   8   8   TSB $AC           ; Raise bit $08 before the wall-jump launcher.
04:AE87   8   8   LDA #$22
04:AE89   8   8   JSR $A407         ; Call with selector $22.
04:AE8C   8   8   BRA $04:AE97      ; Join post-launch handling.
```

### 04:AE8E

Wall-slide launcher.

```asm
; Source    M   X   Instruction       Interpretation
04:AE8E   8   8   LDA #$08
04:AE90   8   8   TSB $AC           ; Set the same $08 bit on the slide route.
04:AE92   8   8   LDA #$1F
04:AE94   8   8   JSR $A32F         ; Call with selector $1F.
04:AE97   8   8   LDA #$20
04:AE99   8   8   TSB $AC           ; Block another shot with $20 after either wall route.
```

### 04:A371

Wall-slide launch path after request checks.

```asm
; Source    M   X   Instruction       Interpretation
04:A371   8   8   JSL $02D8C4       ; Search for an available shot slot. Both returns leave M8 and X16.
```

### 04:A375

Handle slot search failure.

```asm
; Source    M   X   Instruction       Interpretation
04:A375   8  16   BEQ $04:A37A      ; A zero result flag indicates the found slot in X.
04:A377   8  16   JMP $A402         ; Leave without a debit when the pool is exhausted.
```

### 04:A37A

Build the projectile for the first launcher.

```asm
; Source    M   X   Instruction       Interpretation
04:A37A   8  16   JSR $A4CA         ; Call the common builder with the selected slot.
04:A37D   8  16   BNE $04:A382      ; A nonzero result continues the launch.
04:A37F   8  16   JMP $A402         ; A zero result takes the cleanup route.
```

### 04:A44A

Wall-jump launch path after request checks.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Search the same pool before attempting to spend.
```

### 04:A44E

Second launcher shares the builder.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; Leave on pool exhaustion.
04:A450   8  16   JSR $A4CA         ; Build the shot using a 16-bit slot offset.
04:A453   8  16   BEQ $04:A4C5      ; A rejected result also exits.
04:A455   8  16   INC A             ; Bias an accepted result by one.
```

### 02:D8C4

Search shot slots from $10D8 through $12D8 in steps of $40.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8   8   REP #$30          ; Use word accumulator and indexes to test the slot header.
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X
02:D8CC  16  16   BEQ $02:D8C1      ; An empty header takes the Z-set return at $D8C1.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Move to the next $40-byte record.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; The upper bound $1318 is exclusive.
02:D8D9  16  16   SEP #$20          ; Restore the byte accumulator but keep 16-bit indexes.
02:D8DB   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D8DD   8  16   RTL
```

### 02:D8C1

Return the free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z without narrowing the 16-bit slot offset.
02:D8C3   8  16   RTL
```

### 04:A4CA

Common builder entry uses M8 and X16 from the slot search.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Requests zero and one take the direct builder path.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7
04:A4D2   8  16   LDA $33
04:A4D4   8  16   BEQ $04:A4F7      ; Ordinary buster also bypasses the special-weapon checks.
04:A4D6   8  16   CMP #$04
04:A4D8   8  16   BEQ $04:A4F0
04:A4DA   8  16   CMP #$10
04:A4DC   8  16   BEQ $04:A4F0
04:A4DE   8  16   CMP #$06
04:A4E0   8  16   BEQ $04:A4F3
04:A4E2   8  16   CMP #$12
04:A4E4   8  16   BEQ $04:A4F3      ; Selection $12 reaches the +$3C test for other requests.
04:A4E6   8  16   LDA $35
04:A4E8   8  16   BNE $04:A4F0      ; Other selection classes have count checks of their own.
04:A4EA   8  16   LDA $7D
04:A4EC   8  16   ORA $AA
04:A4EE   8  16   BEQ $04:A4F7      ; Proceed when their combined flags are clear.
04:A4F0   8  16   LDA #$00          ; Return zero on rejection.
04:A4F2   8  16   RTS
```

### 04:A4F3

Seed the shot record, check the transient debit bypass, then preserve the Hyper shot type.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F3   8  16   LDA $3C
04:A4F5   8  16   BNE $04:A4F0      ; A nonzero +$3C rejects this request before charging.
04:A4F7   8  16   TXY               ; Retain the 16-bit slot offset in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006         ; Compute four times the character byte.
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006         ; Add the request divided by two.
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; Read the candidate type in the DB=$06 table.
04:A50A   8  16   STA $000A,Y       ; Seed shot +$0A before the debit.
04:A50D   8  16   BNE $04:A51C      ; A nonzero type needs no fallback.
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C      ; A clear +$55 skips fallback.
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C      ; A nonzero +$63 also skips fallback.
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y       ; Otherwise use type six.
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y       ; Clear shot +$12.
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; The ordinary buster jumps over the debit.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Bit $08 of +$AC skips the debit helper even for a nonzero selection.
04:A52D   8  16   LDA $59           ; Pass the request byte as A.
04:A52F   8  16   JSR $A55A         ; Use the common resource helper.
04:A532   8  16   BCS $04:A553      ; Carry set takes the rejection return.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Hyper keeps the seeded type and skips the ordinary special-weapon remap.
```

### 04:A54A

Return the seeded shot type or finish a rejected debit.

```asm
; Source    M   X   Instruction       Interpretation
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y       ; Clear the auxiliary shot byte.
04:A54F   8  16   LDA $000A,Y       ; Read the selected type back into A.
04:A552   8  16   TYX               ; Restore the free slot offset to X.
04:A553   8  16   SEP #$20          ; The debit rejection enters directly here with Z already set.
04:A555   8  16   RTS
```

### 04:A55A

Common debit entered from $A52F. Keep the caller's 16-bit Y and status across byte indexing.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8  16   PHY               ; Save the slot offset before changing index width.
04:A55B   8  16   PHP
04:A55C   8  16   REP #$20          ; Use word arithmetic for both cost and energy.
04:A55E  16  16   SEP #$10          ; Select a byte index for even weapon offsets.
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006         ; Preserve the zero-extended request in scratch.
04:A566  16   8   LDX $0A0B         ; Read the player selection, not the character or shot type.
04:A569  16   8   BEQ $04:A5D0      ; No selection returns success without a debit.
04:A56B  16   8   LDA $B352,X       ; DB=$06 plus offset $12 addresses $06:B364, a little-endian $0400.
04:A56E  16   8   STA $0002         ; Copy the base cost to scratch.
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005        ; Keep the helmet and body bits only.
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F      ; Both are required to halve the base cost.
04:A57C  16   8   LSR $0002         ; At selection $12 the discounted value is $0200.
04:A57F  16   8   LDA $1FB9,X       ; For Hyper the indexed word is $1FCB.
04:A582  16   8   AND #$3FFF        ; Discard the upper two flags but retain the fractional byte.
04:A585  16   8   BEQ $04:A5D4      ; Exactly zero rejects the debit, even if both flags were set.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002         ; Subtract cost from any positive remainder.
04:A58B  16   8   BPL $04:A590      ; Keep nonnegative results.
04:A58D  16   8   LDA #$0000        ; Clamp an underfunded final payment to zero.
04:A590  16   8   ORA #$C000        ; Set both high flags regardless of the incoming flags.
04:A593  16   8   STA $1FB9,X       ; Commit the base debit.
04:A596  16   8   STZ $0004         ; Reset the ordinary remap offset.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Only request four continues to the additional cost table.
04:A5A4  16   8   LDA $B368,X       ; For Hyper, $06:B368+$12 gives $06:B37A and its word is zero.
04:A5A7  16   8   STA $0002         ; Replace the scratch debit with the extra cost.
04:A5AA  16   8   LDA $1FD1
04:A5AD  16   8   BIT #$0001
04:A5B0  16   8   BEQ $04:A5B5      ; A helmet alone (mask $01) enables the extra cost discount.
04:A5B2  16   8   LSR $0002         ; Halving the zero Hyper surcharge still leaves zero.
04:A5B5  16   8   LDA $1FB9,X       ; Reload the already-debited resource.
04:A5B8  16   8   AND #$3FFF
04:A5BB  16   8   SEC
04:A5BC  16   8   SBC $0002         ; Subtract the additional cost.
04:A5BF  16   8   BPL $04:A5C4      ; Apply the same saturating rule.
04:A5C1  16   8   LDA #$0000
04:A5C4  16   8   ORA #$C000
04:A5C7  16   8   STA $1FB9,X       ; Store the flagged result again.
04:A5CA  16   8   LDA #$000B
04:A5CD  16   8   STA $0004         ; Set remap offset $0B, unused by the Hyper return at $A538.
04:A5D0  16   8   PLP               ; Restore the caller's status before restoring Y.
```

### 04:A5D1

Successful return to the shot builder with M8 and X16 restored.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8  16   PLY               ; Pull the full slot offset.
04:A5D2   8  16   CLC               ; Clear carry to accept.
04:A5D3   8  16   RTS
```

### 04:A5D4

Zero-resource rejection restores the same saved status.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; Restore entry widths before pulling Y.
```

### 04:A5D5

Reject with both carry and zero set.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8  16   PLY
04:A5D6   8  16   SEP #$03          ; Set C for the builder's BCS and Z for the launcher's branch.
04:A5D8   8  16   RTS
```

## Sources

- `docs/parity/player-armor-source.json`
- `XSharpShared/Engine/Players/X3/X3HyperChargeControl.cs`
- `XSharp/Engine/NativeHyperCharge.cs`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp.Tests/X3HyperChargeTests.cs`
- `XSharp.Tests/Fixtures/Armor/x3-hyper-charge-capture.json`
- `XSharp.Tests/Fixtures/Armor/x3-hyper-charge.csv`

## Open questions

- The retained trace uses setup writes. Full and arms-only first fall at step 18, from $DC00 to $DA00 and $D800 respectively. The drain case patches $C001 before step 26. Its transition is excluded from the 16 debits. The switch case never changed selection.
- No new emulation. The trace does not establish wall-shot billing, the optional +$B7 path, or which states prevent allocation in a complete scene. A wall request may span updates, so the +$AC bit $08 test must be evaluated at the builder itself.
- The cost interpretation uses the normal DB=$06 table mapping in the armor receipt. No deduction about arbitrary callers with a different data bank or malformed resource values is intended.
- Damage absorption, actor execution after a shot is built, and the live timing of palette or sound effects are outside this review.
