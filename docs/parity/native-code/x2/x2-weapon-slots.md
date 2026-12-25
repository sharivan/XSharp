# X2 — Player shot admission, special-weapon charge release and energy debit

On X2 USA, the player checks held Shot in a six-entry charge dispatcher. A nonzero selection needs arm bit $02 to advance. The counter transitions are 20, 80, 140 and 200 held increments after arming. Releasing at either of the last two phases routes a special selection through the same player-state filter and requests code $04 if allowed. A sample player state accepts a pending request or a fresh Shot edge. It gates occupancy, scans nine physical records, checks charge-specific conflicts, debits energy and only then normally occupies a record. XSharp can test these as distinct decisions, including rejection with a free record, fractional energy and the non-record $20 result. The player code uses 8-bit A and indexes at the input and phase dispatches, consistent with byte immediates, phase indexing and the cleanup SEP. The allocator explicitly widens both, returning with A8 and 16-bit indexes. Absolute table data is read under the X2 data-bank $06 convention, distinct from the program-bank $08 charge pointers.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$02 | 1 | Player state compared with eight values that suppress a release request. | `08:BD79` |
| Player direct page | +$33 | 1 | Even selection byte from $00 through $14. In the 16-bit load at $08:B88A the following byte is also read and must be zero for a valid table index. | `08:BBE2`, `08:BD5D`, `08:BF7D`, `08:B6F5`, `08:B88A`, `08:B904` |
| Player direct page | +$35 | 1 | Active shot or action count. Separate from the physical header scan and incremented explicitly for the $20 result. | `08:B6EA`, `08:B735`, `08:B84B`, `08:B91D` |
| Player direct page | +$37 | 1 | Held shot mask $40 drives charge progression. | `08:BC1B`, `08:BC26`, `08:BC5A`, `08:BC8C`, `08:BCCF`, `08:BD13` |
| Player direct page | +$3B | 1 | Pressed shot mask $40 can enter the example firing path when the queued request is zero. | `08:97D0` |
| Player direct page | +$3D | 1 | Nonzero skips ordinary activation after descriptor processing and the actor-plus-one write. | `08:B731` |
| Player direct page | +$57 | 1 | Byte counter of eligible held updates after arming. The thresholds are $14, $50, $8C and $C8. | `08:BC1F`, `08:BC2F`, `08:BC79`, `08:BCAB`, `08:BD00` |
| Player direct page | +$58 | 1 | Even phase offset $00, $02, $04, $06, $08 or $0A into six local code pointers. | `08:BC08`, `08:BC23`, `08:BC45`, `08:BC89`, `08:BCBC`, `08:BD0A`, `08:BD74` |
| Player direct page | +$59 | 1 | Queued shot code, separate from charge phase. Special selection uses row one and surcharge only for $04. Earlier requests $02 and $08 still pass through the second occupancy gate. | `08:97CC`, `08:BC72`, `08:BCA4`, `08:BD6E`, `08:B837`, `08:B8CC`, `08:B797` |
| Player direct page | +$5A | 1 | Charge display countdown, initialized alongside the interval. | `08:BC3F`, `08:BC85`, `08:BCC2`, `08:BD63` |
| Player direct page | +$5B | 1 | Charge display interval set to four, two and one during progression. | `08:BC3D`, `08:BC83`, `08:BCC0`, `08:BD61` |
| Player direct page | +$67 | 1 | Maximum active count loaded by the selection helper, compared as an unsigned byte. | `08:BF84`, `08:B6EC` |
| Player direct page | +$6E | 1 | When nonzero the common charge dispatcher returns before reading +$58. | `08:BC04` |
| Player direct page | +$7C | 1 | A nonzero value invokes charge cancellation on the eligible arm or slot-zero path. | `08:BBE6` |
| Player direct page | +$7D | 1 | Nonzero skips charge dispatch. The two shot admission checks have different per-selection exemptions. | `08:BBD7`, `08:B70D`, `08:B84F` |
| Player direct page | +$87 | 1 | Flags include bit $40 cleared in cleanup and $20 set for the special action result. | `08:BBEF`, `08:BBF5`, `08:B915` |
| Player direct page | +$8E | 2 | Two adjacent byte flags initialized to one at 140 and two at 200. The selected-special release clears them separately. | `08:BCCA`, `08:BCCC`, `08:BD0E`, `08:BD10`, `08:BD65`, `08:BD72` |
| Player direct page | +$A5 | 1 | Bit $04 blocks nonzero selections at the initial gate. Bit $01 can be set at the first charge threshold. | `08:B6F9`, `08:BC54` |
| Player direct page | +$A9 | 1 | Parameter copied to the record when the request is nonzero. The reviewed releases explicitly clear it. | `08:BD70`, `08:B741` |
| Player direct page | +$AA | 1 | Additional unsigned limit for selection $02. Three or more fails the descriptor check. | `08:B85C` |
| Low WRAM | $1F1D | 1 | Byte incremented twice on the $20 result. | `08:B917`, `08:B91A` |
| Low WRAM | $1F1E | 1 | Nonzero blocks entry. The ordinary success path writes actor plus one before activation. | `08:B6F0`, `08:B71D`, `08:B75E` |
| Low WRAM | $1F36 | 1 | A nonzero value at this gate cancels the phase and clears the display bytes. | `08:BBEA` |
| Low WRAM | $1FB8 + selection | 2 | Little-endian selected resource word. Low byte is fractional energy in 1/256 point units, bits 8 through 13 hold whole points, bits 14 and 15 are forced high after debits. | `08:B8A0`, `08:B8C6`, `08:B8E7`, `08:B8F9` |
| Low WRAM | $1FD0 | 1 | Equipment masks $02 for arm charge eligibility, $05 for half base cost and $01 for half surcharge. The debit code reads a word but tests only these low-byte bits. | `08:BBDB`, `08:BCB3`, `08:B892`, `08:B8DC` |
| Low WRAM | $0002 | 2 | Scratch for the current base debit, then the surcharge, both in units of 1/256 point. | `08:B88F`, `08:B89D`, `08:B8BB`, `08:B8D9`, `08:B8E4`, `08:B8EE` |
| Low WRAM | $0004 | 2 | Actor row displacement initialized to zero and changed to eleven for request $04. Only the low byte is added. | `08:B8C9`, `08:B8FF`, `08:B908` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$00 | 2 | A zero header word qualifies as free. Ordinary activation increments just its low byte. | `00:DB07`, `08:B737` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$0A | 1 | Provisional actor written before the energy check, then replaced by the ordinary selected actor. | `08:B86A`, `08:B879`, `08:B923`, `08:B929` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$0B | 1 | Subtype one when selection $0C has nonzero $1F35, otherwise zero. | `08:B75B` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$12 | 1 | Candidate byte cleared via Y before the selection-specific energy gate. | `08:B87E` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$18 | 1 | Parameter byte zeroed on activation and overwritten from player +$A9 for a nonzero request. | `08:B73A`, `08:B743` |
| Weapon record at $10D8 + $40 * i, i = 0..8 | +$30 | 1 | Selection $0C copies a nonzero $1F35 here before selecting subtype one. | `08:B754` |
| ROM bank $06 | $AF56 | 11 | Single-byte simultaneous limits ordered by selection divided by two. Buster, Bubble Splash and slots $0A and $0C have limits three, seven, two and two respectively. All other entries are one. | `08:BF81` |
| ROM bank $06 | $AF2A | 20 | Ten little-endian base costs for selection $02 through $14. Effective address $AF28 plus the even selection. Examples are $0020 for $04, $0100 for $08 and $3800 for $12. | `08:B88C` |
| ROM bank $06 | $AF40 | 20 | Ten little-endian surcharges at $AF3E plus selection. Selection $04 adds zero and $08 adds $0200 before discount. | `08:B8D6` |
| ROM bank $06 | $AF61 | 22 | Two eleven-byte actor rows indexed by selection divided by two. The charged row starts at $AF6C. Selection $04 resolves to $08 or $11, while $12 resolves to $20 in either row. | `08:B90C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:BC0D` | `19 BC` | `08` | `08:BC19` | `08:BC0A` | Program-bank word for charge phase $00. The phase itself is a byte offset in this six-entry table. |
| `08:BC0F` | `26 BC` | `08` | `08:BC26` | `08:BC0A` | Program-bank word for charge phase $02. The phase itself is a byte offset in this six-entry table. |
| `08:BC11` | `5A BC` | `08` | `08:BC5A` | `08:BC0A` | Program-bank word for charge phase $04. The phase itself is a byte offset in this six-entry table. |
| `08:BC13` | `8C BC` | `08` | `08:BC8C` | `08:BC0A` | Program-bank word for charge phase $06. The phase itself is a byte offset in this six-entry table. |
| `08:BC15` | `CF BC` | `08` | `08:BCCF` | `08:BC0A` | Program-bank word for charge phase $08. The phase itself is a byte offset in this six-entry table. |
| `08:BC17` | `13 BD` | `08` | `08:BD13` | `08:BC0A` | Program-bank word for charge phase $0A. The phase itself is a byte offset in this six-entry table. |
| `08:9603` | `D1 BB` | `08` | `08:BBD1` | `08:9602` | Player driver to the common charge update. |
| `08:97D9` | `E7 B6` | `08` | `08:B6E7` | `08:97D8` | Example state to the shot admission and pose helper. |
| `08:BCD9` | `5D BD` | `08` | `08:BD5D` | `08:BCD8` | Phase $08 to the selected-special release helper. |
| `08:BD1D` | `5D BD` | `08` | `08:BD5D` | `08:BD1C` | Phase $0A to the same release helper. |
| `08:BD68` | `79 BD` | `08` | `08:BD79` | `08:BD67` | Check for a blocked player state before queuing request $04. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Long call to the first-free physical weapon record search. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Program-bank call to the descriptor, occupancy and energy helper. |
| `08:B721` | `E9 C4` | `08` | `08:C4E9` | `08:B720` | Program-bank call after the actor-plus-one write. |
| `08:B886` | `26 B9` | `08` | `08:B926` | `08:B885` | Selection-zero bypass into the common descriptor return sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9602

Charge update in the player driver.

```asm
; Source    M   X   Instruction       Interpretation
08:9602   8   8   JSR $BBD1         ; Call the held-shot machinery before the player-state dispatch at $08:9631.
```

### 08:97CC

Example player-state firing decision.

```asm
; Source    M   X   Instruction       Interpretation
08:97CC   8   8   LDA $59           ; A pending request can enter fire handling without a new edge.
08:97CE   8   8   BNE $08:97D6      ; Skip the pressed-input test when the request is nonzero.
08:97D0   8   8   LDA $3B
08:97D2   8   8   BIT #$40          ; Check bit $40 of the pressed input byte.
08:97D4   8   8   BEQ $08:97DB      ; No request and no edge skips this call.
08:97D6   8   8   LDA #$09
08:97D8   8   8   JSR $B6E7         ; Call the first firing variant with pose argument $09.
```

### 08:BBD0

Return without dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD0   8   8   RTS               ; Shared early exit for the +$7D and +$6E gates.
```

### 08:BBD1

Pre-dispatch hold and cancellation checks.

```asm
; Source    M   X   Instruction       Interpretation
08:BBD1   8   8   JSR $BDDF         ; Process the stored-shot input helper before the common charge gate.
08:BBD4   8   8   JSR $BE18         ; Update the charge display counters.
08:BBD7   8   8   LDA $7D
08:BBD9   8   8   BNE $08:BBD0      ; A nonzero +$7D skips the remaining logic without this routine clearing the phase.
08:BBDB   8   8   LDA $1FD0
08:BBDE   8   8   BIT #$02          ; Test arm equipment bit $02.
08:BBE0   8   8   BNE $08:BBE6      ; An equipped arm bypasses the selection restriction.
08:BBE2   8   8   LDA $33
08:BBE4   8   8   BNE $08:BBEF      ; Without the arm, any nonzero selection leads to cancellation.
08:BBE6   8   8   LDA $7C
08:BBE8   8   8   BNE $08:BBEF      ; Nonzero +$7C takes the same cancellation path.
08:BBEA   8   8   LDA $1F36
08:BBED   8   8   BEQ $08:BC04      ; Enter the dispatch gate only with $1F36 clear.
08:BBEF   8   8   BIT $87
08:BBF1   8   8   BVC $08:BBFD      ; Bit 6 of +$87 decides whether to run the extra clear and service call.
08:BBF3   8   8   LDA #$40
08:BBF5   8   8   TRB $87           ; Remove flag $40.
08:BBF7   8   8   LDA #$03
08:BBF9   8   8   JSL $008549       ; Call the shared service with A=$03.
08:BBFD   8   8   STZ $58           ; Reset the phase on cancellation. The counter itself is reset when charging starts again.
08:BBFF   8   8   STZ $5B           ; Clear the display interval.
08:BC01   8   8   STZ $5A           ; Clear its countdown.
08:BC03   8   8   RTS
```

### 08:BC04

Index a program-bank table with an even phase byte.

```asm
; Source    M   X   Instruction       Interpretation
08:BC04   8   8   LDA $6E
08:BC06   8   8   BNE $08:BBD0      ; Nonzero +$6E skips dispatch.
08:BC08   8   8   LDX $58           ; Use +$58 as a byte offset, already doubled.
08:BC0A   8   8   JMP ($BC0D,X)     ; Jump via six little-endian words in bank $08. The code does not mask the index.
```

### 08:BC19

Phase $00 starts a hold.

```asm
; Source    M   X   Instruction       Interpretation
08:BC19   8   8   LDA #$40
08:BC1B   8   8   BIT $37           ; Test Shot in the held input byte.
08:BC1D   8   8   BEQ $08:BC25      ; Idle if clear.
08:BC1F   8   8   STZ $57           ; Set counter to zero. This update does not increment it.
08:BC21   8   8   LDA #$02
08:BC23   8   8   STA $58           ; Enter phase $02.
08:BC25   8   8   RTS
```

### 08:BC26

Release in phase $02.

```asm
; Source    M   X   Instruction       Interpretation
08:BC26   8   8   LDA $37
08:BC28   8   8   BIT #$40
08:BC2A   8   8   BNE $08:BC2F      ; Held input reaches the counter increment.
08:BC2C   8   8   STZ $58           ; Early release clears the phase without creating a request.
08:BC2E   8   8   RTS
```

### 08:BC2F

Phase $02 reaches the first threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:BC2F   8   8   INC $57           ; Count one eligible held update.
08:BC31   8   8   LDA $57
08:BC33   8   8   CMP #$14
08:BC35   8   8   BCC $08:BC59      ; Below 20, return without changing phase.
08:BC37   8   8   LDA $8F
08:BC39   8   8   BNE $08:BC43      ; Nonzero +$8F skips display initialization only.
08:BC3B   8   8   LDA #$04
08:BC3D   8   8   STA $5B           ; Set the display interval to four.
08:BC3F   8   8   STA $5A           ; Initialize the countdown to four.
08:BC41   8   8   STZ $82           ; Reset the display selector.
08:BC43   8   8   LDA #$04
08:BC45   8   8   STA $58           ; Advance to phase $04.
08:BC47   8   8   LDA $87
08:BC49   8   8   LSR A
08:BC4A   8   8   BCS $08:BC59      ; If bit 0 of +$87 was set, return immediately.
08:BC4C   8   8   LDA #$02
08:BC4E   8   8   JSL $008549       ; Invoke the shared service with A=$02.
08:BC52   8   8   LDA #$01
08:BC54   8   8   TSB $A5           ; Set bit 0 of +$A5.
08:BC56   8   8   JMP $C3EF         ; Tail-call the charge helper.
```

### 08:BC59

First threshold exit.

```asm
; Source    M   X   Instruction       Interpretation
08:BC59   8   8   RTS               ; Return from the short paths in phase $02.
```

### 08:BC5A

Phase $04 release before 80.

```asm
; Source    M   X   Instruction       Interpretation
08:BC5A   8   8   LDA $37
08:BC5C   8   8   BIT #$40
08:BC5E   8   8   BNE $08:BC79      ; Held input continues the count at $08:BC79.
08:BC60   8   8   JSR $BD44         ; Run release cleanup.
08:BC63   8   8   LDA $8F
08:BC65   8   8   BNE $08:BC6B      ; Preserve display bytes if +$8F is set.
08:BC67   8   8   STZ $5B           ; Clear the display interval.
08:BC69   8   8   STZ $5A           ; Clear the countdown.
08:BC6B   8   8   JSR $BD79         ; Test whether the player state suppresses a request.
08:BC6E   8   8   BEQ $08:BC76      ; A blocked state goes directly to phase reset.
08:BC70   8   8   LDA #$02
08:BC72   8   8   STA $59           ; Queue code $02. It does not select the special-weapon surcharge.
08:BC74   8   8   STZ $A9           ; Clear the accompanying parameter.
08:BC76   8   8   STZ $58           ; Return to phase zero.
08:BC78   8   8   RTS
```

### 08:BC79

Phase $04 reaches 80.

```asm
; Source    M   X   Instruction       Interpretation
08:BC79   8   8   INC $57           ; Increment the same counter across phases.
08:BC7B   8   8   LDA $57
08:BC7D   8   8   CMP #$50
08:BC7F   8   8   BCC $08:BC8B      ; Remain here while the counter is below $50.
08:BC81   8   8   LDA #$02
08:BC83   8   8   STA $5B           ; Set interval to two.
08:BC85   8   8   STA $5A           ; Reset countdown to two.
08:BC87   8   8   LDA #$06
08:BC89   8   8   STA $58           ; Advance to phase $06.
08:BC8B   8   8   RTS
```

### 08:BC8C

Phase $06 release before full special charge.

```asm
; Source    M   X   Instruction       Interpretation
08:BC8C   8   8   LDA $37
08:BC8E   8   8   BIT #$40
08:BC90   8   8   BNE $08:BCAB      ; Held input branches to $08:BCAB. The preceding $08:BCAA is RTS.
08:BC92   8   8   JSR $BD44         ; Run release cleanup.
08:BC95   8   8   LDA $8F
08:BC97   8   8   BNE $08:BC9D      ; Preserve display bytes if +$8F is set.
08:BC99   8   8   STZ $5B           ; Clear interval.
08:BC9B   8   8   STZ $5A           ; Clear countdown.
08:BC9D   8   8   JSR $BD79         ; Apply the player-state filter.
08:BCA0   8   8   BEQ $08:BCA8      ; Do not write a request for a blocked state.
08:BCA2   8   8   LDA #$08
08:BCA4   8   8   STA $59           ; Queue code $08. For a special selection this still uses the base cost and base actor row.
08:BCA6   8   8   STZ $A9           ; Clear the accompanying parameter.
08:BCA8   8   8   STZ $58           ; Reset phase.
08:BCAA   8   8   RTS
```

### 08:BCAB

Phase $06 holds until the arm threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:BCAB   8   8   INC $57           ; Increment the counter before testing it.
08:BCAD   8   8   LDA $57
08:BCAF   8   8   CMP #$8C
08:BCB1   8   8   BCC $08:BCCE      ; Below 140, stay in $06.
08:BCB3   8   8   LDA $1FD0
08:BCB6   8   8   BIT #$02
08:BCB8   8   8   BEQ $08:BCCE      ; Without arm bit $02, return without advancing phase.
08:BCBA   8   8   LDA #$08
08:BCBC   8   8   STA $58           ; With the arm enter $08.
08:BCBE   8   8   LDA #$01
08:BCC0   8   8   STA $5B           ; Switch interval to one.
08:BCC2   8   8   STA $5A           ; Set countdown to one.
08:BCC4   8   8   LDA #$04
08:BCC6   8   8   STA $82           ; Select display value four.
08:BCC8   8   8   LDA #$01
08:BCCA   8   8   STA $8E           ; Set +$8E to one.
08:BCCC   8   8   STA $8F           ; Mirror one to +$8F.
08:BCCE   8   8   RTS
```

### 08:BCCF

Phase $08 release routes nonzero selections first.

```asm
; Source    M   X   Instruction       Interpretation
08:BCCF   8   8   LDA $37
08:BCD1   8   8   BIT #$40
08:BCD3   8   8   BNE $08:BD00      ; Held input branches to the 200 threshold.
08:BCD5   8   8   JSR $BD44         ; Run release cleanup.
08:BCD8   8   8   JSR $BD5D         ; Handle the selected special before Buster-specific branches.
08:BCDB   8   8   BNE $08:BD12      ; For a nonzero selection the helper returns A=1 and the dispatcher exits.
```

### 08:BD00

Phase $08 reaches the final threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:BD00   8   8   INC $57           ; Count another held update.
08:BD02   8   8   LDA $57
08:BD04   8   8   CMP #$C8
08:BD06   8   8   BCC $08:BD12      ; Below 200 return in phase $08.
08:BD08   8   8   LDA #$0A
08:BD0A   8   8   STA $58           ; Set phase $0A.
08:BD0C   8   8   LDA #$02
08:BD0E   8   8   STA $8E           ; Write two to +$8E.
08:BD10   8   8   STA $8F           ; Mirror two to +$8F.
08:BD12   8   8   RTS               ; Also returns from the nonzero-selection release branch.
```

### 08:BD13

Phase $0A waits for release.

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDA $37
08:BD15   8   8   BIT #$40
08:BD17   8   8   BNE $08:BD43      ; Continued hold returns without another increment.
08:BD19   8   8   JSR $BD44         ; Run release cleanup.
08:BD1C   8   8   JSR $BD5D         ; Use the same selected-special helper as phase $08.
08:BD1F   8   8   BNE $08:BD43      ; A nonzero selection returns directly, bypassing stock handling.
```

### 08:BD43

Final phase return.

```asm
; Source    M   X   Instruction       Interpretation
08:BD43   8   8   RTS               ; Exit the held or selected-special path.
```

### 08:BD5D

Turn either high charge phase into a special request.

```asm
; Source    M   X   Instruction       Interpretation
08:BD5D   8   8   LDA $33
08:BD5F   8   8   BEQ $08:BD78      ; Selection zero returns Z set to continue the Buster path.
08:BD61   8   8   STZ $5B           ; Clear interval.
08:BD63   8   8   STZ $5A           ; Clear countdown.
08:BD65   8   8   STZ $8F           ; Clear +$8F before state filtering.
08:BD67   8   8   JSR $BD79         ; Check player +$02 against the blocked values.
08:BD6A   8   8   BEQ $08:BD72      ; If blocked skip both request writes, still consuming the charge phase.
08:BD6C   8   8   LDA #$04
08:BD6E   8   8   STA $59           ; Queue the unique $04 code used for the special surcharge and second actor row.
08:BD70   8   8   STZ $A9           ; Reset its parameter.
08:BD72   8   8   STZ $8E           ; Clear +$8E even for a filtered release.
08:BD74   8   8   STZ $58           ; End charging.
08:BD76   8   8   LDA #$01          ; Return A=1 to indicate the nonzero selection was handled, regardless of filtering.
08:BD78   8   8   RTS
```

### 08:BD79

Player-state filter shared by three release paths.

```asm
; Source    M   X   Instruction       Interpretation
08:BD79   8   8   LDA $02           ; Compare player state against $0E, $16, $18, $1C, $22, $2E, $36 and $42.
08:BD7B   8   8   CMP #$0E
08:BD7D   8   8   BEQ $08:BD99      ; A matching comparison branches directly to RTS and preserves Z=1.
08:BD7F   8   8   CMP #$16
08:BD81   8   8   BEQ $08:BD99
08:BD83   8   8   CMP #$18
08:BD85   8   8   BEQ $08:BD99
08:BD87   8   8   CMP #$1C
08:BD89   8   8   BEQ $08:BD99
08:BD8B   8   8   CMP #$22
08:BD8D   8   8   BEQ $08:BD99
08:BD8F   8   8   CMP #$2E
08:BD91   8   8   BEQ $08:BD99
08:BD93   8   8   CMP #$36
08:BD95   8   8   BEQ $08:BD99
08:BD97   8   8   CMP #$42          ; The last comparison supplies the return flags on fallthrough.
08:BD99   8   8   RTS               ; Callers skip the request when Z is set.
```

### 08:BF7D

Load the active-count limit on selection change.

```asm
; Source    M   X   Instruction       Interpretation
08:BF7D   8   8   LDA $33           ; Selections are even byte offsets from $00 through $14.
08:BF7F   8   8   LSR A             ; Divide by two to index the eleven single-byte limits.
08:BF80   8   8   TAX
08:BF81   8   8   LDA $AF56,X       ; Bank $06 limits are three for slot $00, seven for $04, two for $0A and $0C, one otherwise.
08:BF84   8   8   STA $67           ; Cache this value at player +$67.
```

### 08:B6E2

Reject before allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10          ; Restore eight-bit indexes.
08:B6E4   8   8   STZ $59           ; Discard the pending request.
08:B6E6   8   8   RTS
```

### 08:B6E7

Check player and selection gates before searching for a physical record.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000         ; Save the caller pose argument in absolute scratch.
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Unsigned active count at or above the selected limit rejects immediately.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A pending $1F1E also rejects immediately.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; Slot zero bypasses the special selection checks.
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2      ; Player +$A5 bit $04 blocks all nonzero selections here.
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711      ; Slot $02 bypasses this +$7D gate.
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711      ; Slot $06 also bypasses it.
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711      ; Slot $0C also bypasses it.
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; For remaining nonzero selections a nonzero +$7D rejects.
08:B711   8   8   JSL $00DB02       ; Call the physical record search before the resource routine. Both exits return A8 and 16-bit indexes.
```

### 08:B715

Test allocator and descriptor results before activation.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Search failure returns Z clear and skips the debit entirely.
08:B717   8  16   JSR $B837         ; The descriptor helper can reject the request, spend energy or redirect a special action.
08:B71A   8  16   BEQ $08:B795      ; Z set bypasses normal record activation. This tests flags rather than reloading A.
08:B71C   8  16   INC A             ; Convert the returned actor byte to actor plus one.
08:B71D   8  16   STA $1F1E         ; Publish this value before checking +$3D.
08:B720   8  16   JSR $C4E9         ; Invoke the selection service helper, which saves and restores the wide record index.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731      ; Bit 6 of +$87 controls an additional call.
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87           ; Clear bit $40.
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549       ; Invoke the shared service with A=$03.
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero +$3D skips record activation after the helper and publication. There is no refund on this exit.
```

### 08:B735

Activate the selected record and inspect the pose gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B735   8  16   INC $35           ; Increment the player active count.
08:B737   8  16   INC $0000,X       ; Increment the low byte of the previously zero record header.
08:B73A   8  16   STZ $0018,X       ; Default the record parameter to zero.
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746      ; A zero request leaves that default.
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X       ; A nonzero request copies +$A9.
08:B746   8  16   LDY #$0000        ; This immediate occupies two operand bytes because indexes remain wide.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Only selection $0C considers the $1F35 override.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A      ; Zero leaves subtype zero.
08:B754   8  16   STA $0030,X       ; Copy the nonzero ownership value to record +$30.
08:B757   8  16   LDY #$0001        ; Select subtype one.
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Write the selected subtype.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Index the bank $06 pose gate by actor plus one.
08:B767   8  16   BEQ $08:B795      ; A zero table byte omits pose setup but leaves the activated record intact.
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50           ; Set pose timer to $10.
08:B76D   8  16   STZ $6F           ; Clear pose offset before the later pose calculations.
```

### 08:B795

Common post-allocation exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Narrow the indexes again.
08:B797   8   8   STZ $59           ; Consume the request on success and rejected paths.
08:B799   8   8   RTS
```

### 00:DB02

Search nine records in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30          ; Force 16-bit A and indexes.
00:DB04  16  16   LDX #$10D8        ; Start at $10D8.
00:DB07  16  16   LDA $0000,X       ; Read the complete two-byte header.
00:DB0A  16  16   BEQ $00:DAFF      ; Only a zero word is free. Branch to the success return with X at the candidate.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Increment the pointer by the $40-byte stride.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; The exclusive bound $1318 leaves $12D8 as the final candidate.
00:DB15  16  16   BCC $00:DB07      ; Continue strictly below the end.
00:DB17  16  16   SEP #$20          ; Narrow only the accumulator.
00:DB19   8  16   LDA #$01          ; Return one with Z clear. No header is marked by this search.
00:DB1B   8  16   RTL
```

### 00:DAFF

Successful free-record result.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force A8 and Z=1. X remains a 16-bit record address.
00:DB01   8  16   RTL
```

### 08:B837

Second occupancy policy for charge requests.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Request zero bypasses the extra occupancy tests.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856      ; Request one does likewise.
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; Selection zero is exempt.
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856      ; Selection $04 is exempt.
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856      ; Selection $0E is also exempt.
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Otherwise reject any nonzero active count even below the cached limit.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; With no active count, +$7D must also be zero.
08:B853   8  16   LDA #$00          ; Reject with Z set before touching the candidate or spending energy.
08:B855   8  16   RTS
```

### 08:B856

Prepare a candidate descriptor while the header remains free.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Only selection $02 checks player +$AA.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853      ; Unsigned +$AA of three or more rejects.
08:B862   8  16   TXY               ; Save the candidate pointer in Y before X becomes a table index.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Use half of the request code as an index. The successful allocator read zero into 16-bit A, so its hidden high byte is clear.
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Read the provisional actor byte from bank $06.
08:B86A   8  16   STA $000A,Y       ; Write it into the candidate before checking special energy.
08:B86D   8  16   BNE $08:B87C      ; Nonzero skips the conditional replacement.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C      ; Keep zero when +$55 is clear.
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C      ; Also keep zero when +$63 is nonzero.
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; Otherwise replace the provisional actor with $06.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear candidate +$12 using the record pointer in Y.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero selections enter the word debit path.
08:B885   8  16   JMP $B926         ; The Buster bypasses energy and joins the common return sequence.
```

### 08:B888

Compute base cost and test the whole-point gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20          ; Widen the accumulator. Index registers already hold 16 bits.
08:B88A  16  16   LDX $33           ; Load the selection as a word from +$33 and +$34. It is already a byte offset into word tables.
08:B88C  16  16   LDA $AF28,X       ; Fetch the bank $06 base cost in units of 1/256 point.
08:B88F  16  16   STA $0002         ; Store the working debit in absolute scratch.
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0      ; Both equipment bits $01 and $04 must be set to halve this cost.
08:B89D  16  16   LSR $0002         ; Halve the word with a logical right shift.
08:B8A0  16  16   LDA $1FB8,X       ; Read the packed selected resource word.
08:B8A3  16  16   BIT #$3F00        ; Test whole points only, excluding the two upper flags and all fractional bits.
08:B8A6  16  16   BEQ $08:B8B8      ; With no whole point, exit with Z set by BIT. A itself may contain nonzero flags or a fraction.
08:B8A8  16  16   AND #$3FFF        ; Strip the two upper flags before subtraction.
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; Only selection $12 has the additional threshold.
08:B8B0  16  16   CMP #$1C00        ; Require at least $1C00, or 28 whole points, for this selection.
08:B8B3  16  16   BCS $08:B8BA      ; Proceed on unsigned equality or above.
08:B8B5  16  16   LDA #$0000        ; Otherwise set Z using a zero accumulator.
08:B8B8  16  16   BRA $08:B92D      ; The shared SEP only changes M and preserves the rejection flag.
```

### 08:B8BA

Debit and clamp the base, then optionally debit and clamp the surcharge.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002         ; Subtract the base cost from the unflagged amount.
08:B8BE  16  16   BPL $08:B8C3      ; Keep nonnegative results, otherwise clamp to zero.
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000        ; Force both high bits on writeback.
08:B8C6  16  16   STA $1FB8,X       ; Commit the base debit before considering the charged row.
08:B8C9  16  16   STZ $0004         ; Default to zero actor-table displacement.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF        ; Ignore the adjacent byte read with the request.
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only request $04 enters the surcharge path. Codes $02 and $08 remain on the ordinary row.
08:B8D6  16  16   LDA $AF3E,X       ; Fetch the surcharge from the second word table.
08:B8D9  16  16   STA $0002         ; Replace the working debit.
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7      ; This time equipment bit $01 alone suffices for a discount.
08:B8E4  16  16   LSR $0002         ; Halve the surcharge.
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF        ; Strip flags from the already-debited resource.
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002         ; Subtract the surcharge without another minimum-energy gate.
08:B8F1  16  16   BPL $08:B8F6      ; Again clamp any negative amount to zero.
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000        ; Restore both high flags.
08:B8F9  16  16   STA $1FB8,X       ; Commit the final amount.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Select the charged actor row eleven bytes later.
```

### 08:B902

Resolve the actor byte or the special $20 action.

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20          ; Return to A8 while keeping wide indexes. The preceding request mask or row constant cleared the hidden high accumulator byte.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Convert the even selection to an ordinal.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add the row displacement, zero or eleven.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Read the actor byte from the two-row bank $06 table.
08:B90F   8  16   BMI $08:B92D      ; A set sign bit jumps to the return without TYX. This is not a Z-set rejection. The negative row entry is for ordinal zero on the charged row, bypassed by the slot-zero jump.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Ordinary actor results proceed to the candidate write.
08:B915   8  16   TSB $87           ; For $20, set player flag $20 instead.
08:B917   8  16   INC $1F1D         ; Advance $1F1D once.
08:B91A   8  16   INC $1F1D         ; Advance it a second time.
08:B91D   8  16   INC $35           ; Account for the action in the active count here.
08:B91F   8  16   LDA #$00          ; Set Z so the caller omits its ordinary record activation and second count increment.
08:B921   8  16   BRA $08:B92D      ; Return without restoring X from Y.
```

### 08:B923

Publish the actor and restore the slot pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Replace the provisional actor at candidate +$0A.
08:B926   8  16   STZ $0012,X       ; This clear uses the still-current X table index, not the candidate pointer in Y.
08:B929   8  16   LDA $000A,Y       ; Return the candidate actor byte in A.
08:B92C   8  16   TYX               ; Restore the nonzero 16-bit record address to X, setting Z clear even if the actor byte was zero.
```

### 08:B92D

Shared result flags.

```asm
; Source    M   X   Instruction       Interpretation
08:B92D   8  16   SEP #$20          ; Force A8 without modifying Z. Early energy exits arrive with A16 and other paths with A8. This instruction is the same size either way.
08:B92F   8  16   RTS
```

## Sources

- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/x2-item-tracer/README.md`
- `docs/parity/x2-item-tracer-source.json`
- `docs/parity/x2-giga-crush-source.json`
- `docs/parity/x2-bubble-splash/README.md`
- `docs/parity/weapon-gameplay-regressions/native-source.json`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`

## Open questions

- Static review of the pinned X2 USA image only. No live timing, input playback or host equivalence was tested. Thresholds describe increments in eligible updates, excluding the initial phase-zero arm and skipped dispatches.
- The $08:97CC path is one example of the firing caller. Other player states, alternate pose calculation at $08:B79A, Buster stock branches, counter retirement, channel behavior and later activation of special actions require separate coverage.
- The table reads assume DBR=$06 and the word index loaded from player +$33 has a zero high byte. These sites perform no local bounds check. The meanings of the extra +$7C, +$6E, +$3D, +$AA and $1F36 gates beyond the observed tests are unresolved.
- The $08:B926 clear uses X before restoring the record index. Its absolute scratch destination depends on the prior table index. No downstream purpose or unintended behavior is inferred.
- Documentation-only offset discrepancy in docs/parity/x2-item-tracer/README.md line 19. The text places the increment at $08:BCAA, but that instruction is RTS and $08:BC90 branches to INC at $08:BCAB. This finding does not establish a managed-controller failure.
- Internal state differs during a held special charge. With the arm equipped, SnesBusterChargeControl.Step sets FirstStored and SecondStored to one at 140 and two at 200, but StepSpecial clears both immediately after Step even while held. The shared X2 path writes one to +$8E and +$8F at $08:BCCA and $08:BCCC and two at $08:BD0E and $08:BD10 even with a nonzero selection. The selected-special release at $08:BD5D clears them at $08:BD65 and $08:BD72. No gameplay effect of this representation difference has been established.
- At helper level, releasing an X2 special from phase 8 or 10 with arms=true, frozen=false and canFire=false resets the phase in Step without explicitly clearing the palette level or timer. The timer has already undergone its ordinary update. StepSpecial clears those fields only for a nonzero ArmRequest, which this path does not produce. Native $08:BD61 and $08:BD63 clear +$5B and +$5A before the state filter even when it suppresses the request. Host reachability and equivalence of canFire to that filter remain unproven.
