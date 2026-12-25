# X3 — Stage 03 scrolling BG3 overlay

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 ID $1E has two stage 03 placements, (2688,2688) and (3968,2112), both parameter zero. The handler tests other occupied slots with the same ID and a piecewise camera region. It does not read the placement parameter. Selectors 2 and 3 precede a 32-call delay, a 12-call rise, steady scrolling, a 16-call decay and a separate cleanup call. Only initialization and steady state test the camera region. A direct-page byte at +$1E lies outside the normal 16-byte event record and aliases the next slot's +$0E except at the end of the pool. Nominal timing assumes no intervening writes to this byte. This is a static CPU review. Both directory call sites force M8 X8, the handler also forces byte widths, and local word arithmetic is explicitly delimited. The shared retirement path returns M8 X16.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D = $1D18 + $10 times index 0 through 15 | +$00 | 1 | Active byte. The two dispatch passes test nonzero and bit 7 respectively. The duplicate scan uses a wider leading word. | `80:DB65`, `80:DB86`, `04:D3F0`, `02:D92A` |
| Type 2 slot | +$01 | 1 | Main state byte offset. Zero initializes, two runs, four restores screen settings before retirement. | `04:E1E7`, `04:E204`, `04:E35E` |
| Type 2 slot | +$02 | 1 | Substate word-table byte offset. Values $00, $02, $04, $06, $08, $0A and $0C select start, two waits, delay, rise, steady and decay. | `04:E206`, `04:E278`, `04:E2A0`, `04:E2AA`, `04:E2CB`, `04:E30E`, `04:E321`, `04:E360` |
| Type 2 slot | +$03 | 1 | Remaining calls. Starts at 32 for the startup delay and is reloaded with 16 on the first steady-state sample outside. | `04:E230`, `04:E2BD`, `04:E31D`, `04:E358` |
| Type 2 slot | +$05 | 2 | First placement coordinate word, cleared on successful initialization. | `04:E23C` |
| Type 2 slot | +$08 | 2 | Second placement coordinate word, also cleared. | `04:E23E` |
| Type 2 slot | +$0A | 1 | ID byte. Duplicate detection keys on this value alone after checking the leading word. | `80:DB69`, `80:DB8A`, `04:D3F7`, `04:D3FA` |
| Type 2 slot | +$0C | 2 | Optional little-endian offset into bank $7E. Retirement clears the pointed-to byte only when nonzero. | `02:D91B`, `02:D924` |
| Type 2 slot | +$0E | 2 | Last word of the slot, cleared on retirement. Its low byte can be the previous slot's overlay counter. | `02:D92E` |
| Current event direct page D | +$1E | 1 | Rise step. The word reads at +$1E mask out +$1F. Writes touch one byte, from $1D36 for the first record to $1E26 for the last. Outside the 16-byte slot allocation. | `04:E232`, `04:E2DA`, `04:E2EE`, `04:E304`, `04:E306` |
| WRAM | $1E5D | 2 | Unsigned camera X in pixels. The overlay accepts $0A00 inclusive through $0F80 exclusive, splitting the range at $0E00. | `04:E369`, `04:E398` |
| WRAM | $1E60 | 2 | Unsigned camera Y in pixels. The exclusive upper limits are $0AC0 for the left rectangle and $0880 for the right. | `04:E37B`, `04:E385` |
| WRAM | $1E7A | 2 | Camera X reference subtracted before the scroll update. Only the low word of the result is retained. | `04:E39C` |
| WRAM | $00BD | 2 | BG3 horizontal offset. Each moving call adds current camera X minus reference X minus two, modulo 65536. | `04:E239`, `04:E3A2`, `04:E3AD` |
| WRAM | $00BF | 2 | Vertical offset initialized to zero. The shared scroll operation modifies only the horizontal word. | `04:E236` |
| WRAM | $00C1 | 2 | Main and subscreen byte mirrors for $212C and $212D. The main mask remains $13 and the subscreen changes from zero to four and back. | `04:E21A`, `04:E220`, `04:E2C3`, `04:E251`, `04:E257` |
| WRAM | $00C9 | 2 | Two byte mirrors for CGWSEL and CGADSUB. The setup pair is $02 and $3F. Both are zeroed on normal restoration. | `04:E20A`, `04:E212`, `04:E268`, `04:E26E` |
| WRAM | $00CE | 1 | BG3SC mirror. The handler writes $09 at entry and $08 at restoration. | `04:E228`, `04:E25F` |
| WRAM | $0302 | 6 | Three little-endian 16-bit tone words at stride two. One increment is $0421. The unperturbed rise ends at $35AD, $2529 and $2108. Decay uses an exact equality check against $0421 for each word. | `04:E243`, `04:E246`, `04:E249`, `04:E2D7`, `04:E2EB`, `04:E2FF`, `04:E335`, `04:E344`, `04:E353` |
| WRAM | $0040 | 1 | Nonzero blocks the first selector launch. The later waits use a separate bit in $1F5D. | `04:E28B` |
| WRAM | $1F19 | 1 | Selector number. The overlay requests two and three, then reaches four without scheduling it. | `04:E292`, `04:E2AE`, `04:E2B1`, `00:B5D2` |
| WRAM | $1F5D | 1 | Bit 2 is set when scheduling, polled by both waits and cleared on task completion. | `00:B5B1`, `04:E2A3`, `00:B674` |
| WRAM | $1F60 | 1 | Written with $64 on the first selector request, cleared on normal restoration. | `04:E29B`, `04:E271` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F70B` | `93 F7` | `80` | `80:F793` | `80:DB6D` | ID $1E indexes $80:F6CF plus $3C. The alternative pass at $80:DB8E reads the same little-endian word. |
| `80:F794` | `E5 E1 04` | encoded | `04:E1E5` | `80:F793` | The only matching veneer long-calls the stage 03 BG3 handler and then returns to the directory. |
| `04:E1F0` | `F6 E1` | `04` | `04:E1F6` | `04:E1E9` | Program-bank word for primary offset 0 to initialize and check duplicates. |
| `04:E1F2` | `78 E2` | `04` | `04:E278` | `04:E1E9` | Program-bank word for primary offset 2 to dispatch the current substate. |
| `04:E1F4` | `4F E2` | `04` | `04:E24F` | `04:E1E9` | Program-bank word for primary offset 4 to restore registers and retire. |
| `04:E27D` | `8B E2` | `04` | `04:E28B` | `04:E27A` | Program-bank word for substate offset $00 selects the initial selector launch. |
| `04:E27F` | `A3 E2` | `04` | `04:E2A3` | `04:E27A` | Program-bank word for substate offset $02 selects the first completion check. |
| `04:E281` | `A3 E2` | `04` | `04:E2A3` | `04:E27A` | Program-bank word for substate offset $04 selects the second completion check. |
| `04:E283` | `BD E2` | `04` | `04:E2BD` | `04:E27A` | Program-bank word for substate offset $06 selects the 32-call delay. |
| `04:E285` | `CE E2` | `04` | `04:E2CE` | `04:E27A` | Program-bank word for substate offset $08 selects the staggered rise. |
| `04:E287` | `16 E3` | `04` | `04:E316` | `04:E27A` | Program-bank word for substate offset $0A selects the steady camera check. |
| `04:E289` | `27 E3` | `04` | `04:E327` | `04:E27A` | Program-bank word for substate offset $0C selects the 16-call decay. |
| `04:E1F7` | `E8 D3 04` | encoded | `04:D3E8` | `04:E1F6` | Count other occupied events sharing this ID. |
| `04:E1FE` | `66 E3` | `04` | `04:E366` | `04:E1FD` | Apply the initial two-region camera test. |
| `04:E317` | `66 E3` | `04` | `04:E366` | `04:E316` | Repeat the camera test only in steady state. |
| `04:E1ED` | `17 D9 02` | encoded | `02:D917` | `04:E1EC` | Retire on rejected initialization. |
| `04:E275` | `17 D9 02` | encoded | `02:D917` | `04:E274` | Retire after normal restoration. |
| `04:E296` | `A5 B5 00` | encoded | `00:B5A5` | `04:E295` | Schedule selector two. |
| `04:E2B9` | `A5 B5 00` | encoded | `00:B5A5` | `04:E2B8` | Schedule selector three. |
| `00:B5A6` | `A9 B5` | `00` | `00:B5A9` | `00:B5A5` | Invoke the scheduling helper in bank zero. |
| `00:B5C5` | `A3 81` | `00` | `00:81A3` | `00:B5C4` | Install the task entry using the fixed descriptor index. |
| `04:E313` | `93 E3` | `04` | `04:E393` | `04:E312` | Update scroll during rise. |
| `04:E324` | `93 E3` | `04` | `04:E393` | `04:E323` | Update scroll on every steady sample. |
| `04:E363` | `93 E3` | `04` | `04:E393` | `04:E362` | Update scroll during decay. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB65

Ordinary type 2 directory call.

```asm
; Source    M   X   Instruction       Interpretation
80:DB65   8   8   LDA $00           ; The loop starts with D at $1D18, forces byte widths at $80:DB63 and steps by $10 up to $1E18 exclusive.
80:DB67   8   8   BEQ $80:DB70      ; Skip a zero active byte.
80:DB69   8   8   LDA $0A           ; Load the slot ID.
80:DB6B   8   8   ASL A             ; Double $1E to obtain byte index $3C.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; Program-bank pointer at $80:F70B resolves to the $F793 veneer.
```

### 80:DB86

Alternative dispatcher uses the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB86   8   8   LDA $00           ; Byte widths were selected at $80:DB84.
80:DB88   8   8   BPL $80:DB91      ; This pass skips a slot unless its high bit is set.
80:DB8A   8   8   LDA $0A           ; Load the same event ID.
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; The scaled ID reads the same $80:F70B word. The veneer is shared.
```

### 80:F793

Single ID $1E veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F793   8   8   JSL $04E1E5       ; Long-call the actual handler in bank $04.
80:F797   8   8   RTS               ; Return to the directory caller. RTS is width independent, including after the X16 retirement path.
```

### 04:E1E5

Main state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:E1E5   8   8   SEP #$30          ; Select byte accumulator and indices.
04:E1E7   8   8   LDX $01           ; Use the already scaled state offset, normally zero, two or four.
04:E1E9   8   8   JMP ($E1F0,X)     ; Three words in program bank $04 select initialize, run or restore.
```

### 04:E1EC

Rejected activation.

```asm
; Source    M   X   Instruction       Interpretation
04:E1EC   8   8   JML $02D917       ; Retire immediately without touching the overlay register configuration.
```

### 04:E1F6

Check for duplicates and position before preparing the overlay.

```asm
; Source    M   X   Instruction       Interpretation
04:E1F6   8   8   JSL $04D3E8       ; The shared scan returns twice the other matching slot count in Y and restores byte widths.
04:E1FA   8   8   TYA
04:E1FB   8   8   BNE $04:E1EC      ; Reject any other occupied slot with this ID.
04:E1FD   8   8   JSR $E366         ; Test the camera position before any display writes.
04:E200   8   8   BCS $04:E1EC      ; Carry set means outside both rectangles.
04:E202   8   8   LDA #$02
04:E204   8   8   STA $01           ; Advance the main state to running.
04:E206   8   8   STZ $02           ; Select the initial loader substate.
04:E208   8   8   LDA #$02
04:E20A   8   8   STA $00C9         ; Mirror $02 in $00C9.
04:E20D   8   8   STA $2130         ; Set CGWSEL to $02 for subscreen color math.
04:E210   8   8   LDA #$3F
04:E212   8   8   STA $00CA         ; Mirror $3F in $00CA.
04:E215   8   8   STA $2131         ; Set CGADSUB to $3F, selecting addition without halving.
04:E218   8   8   LDA #$13
04:E21A   8   8   STA $00C1         ; Store the main-screen enable mask.
04:E21D   8   8   STA $212C         ; Enable BG1, BG2 and OBJ on the main screen.
04:E220   8   8   STZ $00C2         ; Clear the subscreen mirror.
04:E223   8   8   STZ $212D         ; Disable subscreen layers during loading.
04:E226   8   8   LDA #$09
04:E228   8   8   STA $00CE         ; Remember BG3SC value $09.
04:E22B   8   8   STA $2109         ; Apply the wider BG3 tilemap setting.
04:E22E   8   8   LDA #$20
04:E230   8   8   STA $03           ; Seed the later delay with 32 calls. Loader waits do not decrement it.
04:E232   8   8   STZ $1E           ; Clear D+$1E. At a $10 stride this reaches the following slot's +$0E, or $1E26 from the last slot.
04:E234   8   8   REP #$20          ; Change to 16-bit accumulator stores.
04:E236  16   8   STZ $00BF         ; Clear the vertical scroll word.
04:E239  16   8   STZ $00BD         ; Clear the horizontal scroll word.
04:E23C  16   8   STZ $05           ; Clear words at D+$05 and D+$08. These overlap the usual placement coordinate fields.
04:E23E  16   8   STZ $08
04:E240  16   8   LDA #$0421
04:E243  16   8   STA $0302         ; Set the first tone to one unit, $0421.
04:E246  16   8   STA $0304         ; Initialize the second tone identically.
04:E249  16   8   STA $0306         ; Initialize the third tone identically.
04:E24C  16   8   SEP #$20          ; Restore the byte accumulator before returning.
04:E24E   8   8   RTL
```

### 04:E24F

Restore fixed screen settings, then retire.

```asm
; Source    M   X   Instruction       Interpretation
04:E24F   8   8   LDA #$13
04:E251   8   8   STA $00C1         ; Write the main-screen mirror again.
04:E254   8   8   STA $212C         ; Keep the main mask at $13.
04:E257   8   8   STZ $00C2         ; Clear the subscreen mirror.
04:E25A   8   8   STZ $212D         ; Turn off the subscreen.
04:E25D   8   8   LDA #$08
04:E25F   8   8   STA $00CE         ; Set the BG3SC mirror to $08.
04:E262   8   8   STA $2109         ; Restore the narrower tilemap setting.
04:E265   8   8   STZ $2130         ; Clear CGWSEL.
04:E268   8   8   STZ $00C9         ; Clear its mirror.
04:E26B   8   8   STZ $2131         ; Clear CGADSUB.
04:E26E   8   8   STZ $00CA         ; Clear its mirror.
04:E271   8   8   STZ $1F60         ; Clear the global byte initially set to $64.
04:E274   8   8   JML $02D917       ; Tail-call slot retirement. This exit has no final scroll or tone reset.
```

### 04:E278

Seven substate entries.

```asm
; Source    M   X   Instruction       Interpretation
04:E278   8   8   LDX $02           ; Use the even byte offset at +$02.
04:E27A   8   8   JMP ($E27D,X)     ; Words at $04:E27D cover $00 through $0C. Offsets two and four deliberately share code.
```

### 04:E28B

Wait for a free start condition, then launch selector two.

```asm
; Source    M   X   Instruction       Interpretation
04:E28B   8   8   LDA $0040
04:E28E   8   8   BNE $04:E2A2      ; Remain here while $0040 is nonzero.
04:E290   8   8   LDA #$02
04:E292   8   8   STA $1F19         ; Set the selector to two.
04:E295   8   8   JSL $00B5A5       ; Launch the task through $00:B5A5. The helper sets $1F5D bit 2.
04:E299   8   8   LDA #$64
04:E29B   8   8   STA $1F60         ; Write decimal 100 to $1F60.
04:E29E   8   8   LDA #$02
04:E2A0   8   8   STA $02           ; Move to substate two and return.
04:E2A2   8   8   RTL
```

### 04:E2A3

Poll the same completion bit twice.

```asm
; Source    M   X   Instruction       Interpretation
04:E2A3   8   8   LDA $1F5D
04:E2A6   8   8   BIT #$04
04:E2A8   8   8   BNE $04:E2BC      ; As long as bit 2 is set, leave both the selector and substate unchanged.
04:E2AA   8   8   INC $02           ; Advance the substate by two using two byte increments.
04:E2AC   8   8   INC $02
04:E2AE   8   8   INC $1F19         ; Advance the selector once.
04:E2B1   8   8   LDA $1F19
04:E2B4   8   8   CMP #$04
04:E2B6   8   8   BCS $04:E2BC      ; After selector three completes, the increment to four bypasses the launch.
04:E2B8   8   8   JSL $00B5A5       ; After selector two completes, launch selector three.
04:E2BC   8   8   RTL
```

### 04:E2BD

Count 32 dispatches after both selector waits.

```asm
; Source    M   X   Instruction       Interpretation
04:E2BD   8   8   DEC $03           ; Decrement the counter seeded during initialization.
04:E2BF   8   8   BNE $04:E2CD      ; Return until the result is zero.
04:E2C1   8   8   LDA #$04
04:E2C3   8   8   STA $00C2         ; Set the subscreen layer mirror to BG3 alone.
04:E2C6   8   8   STA $212D         ; Enable BG3 on the subscreen.
04:E2C9   8   8   LDA #$08
04:E2CB   8   8   STA $02           ; Select the rise for the next dispatch.
04:E2CD   8   8   RTL
```

### 04:E2CE

Raise three tone words with staggered starting calls.

```asm
; Source    M   X   Instruction       Interpretation
04:E2CE   8   8   REP #$20
04:E2D0  16   8   LDA $0302
04:E2D3  16   8   CLC
04:E2D4  16   8   ADC #$0421
04:E2D7  16   8   STA $0302         ; Add $0421 to the first word on every rise call.
04:E2DA  16   8   LDA $1E
04:E2DC  16   8   AND #$00FF        ; The read spans +$1E and +$1F, but only the low byte is used.
04:E2DF  16   8   CMP #$0004
04:E2E2  16   8   BCC $04:E302      ; Skip both later tones while the old count is below four.
04:E2E4  16   8   LDA $0304
04:E2E7  16   8   CLC
04:E2E8  16   8   ADC #$0421
04:E2EB  16   8   STA $0304         ; Add the same unit to the second word on counts 4 through 11.
04:E2EE  16   8   LDA $1E
04:E2F0  16   8   AND #$00FF
04:E2F3  16   8   CMP #$0005
04:E2F6  16   8   BCC $04:E302      ; At count four skip the third word.
04:E2F8  16   8   LDA $0306
04:E2FB  16   8   CLC
04:E2FC  16   8   ADC #$0421
04:E2FF  16   8   STA $0306         ; Add one unit to the third word on counts 5 through 11.
04:E302  16   8   SEP #$20
04:E304   8   8   INC $1E           ; Advance the byte after all three tests.
04:E306   8   8   LDA $1E
04:E308   8   8   CMP #$0C
04:E30A   8   8   BNE $04:E312      ; Until the incremented count equals 12, remain in the rise.
04:E30C   8   8   LDA #$0A
04:E30E   8   8   STA $02           ; Select the steady state. Nominal levels now equal 13, 9 and 8 units.
04:E310   8   8   BRA $04:E312      ; Branch to the same scroll call on the last rise step.
```

### 04:E312

Rise tail.

```asm
; Source    M   X   Instruction       Interpretation
04:E312   8   8   JSR $E393         ; Every rise call updates horizontal scroll, including the last one.
04:E315   8   8   RTL
```

### 04:E316

Steady state is the only post-setup camera admission test.

```asm
; Source    M   X   Instruction       Interpretation
04:E316   8   8   JSR $E366         ; Repeat the two-rectangle test.
04:E319   8   8   BCC $04:E323      ; Inside the region, continue scrolling without changing state.
04:E31B   8   8   LDA #$10
04:E31D   8   8   STA $03           ; On the first outside sample, set the decay counter to sixteen.
04:E31F   8   8   LDA #$0C
04:E321   8   8   STA $02           ; Start the decay on the next dispatch.
04:E323   8   8   JSR $E393         ; Still advance the scroll on the departure sample.
04:E326   8   8   RTL
```

### 04:E327

Subtract one unit from each non-baseline tone for sixteen dispatches.

```asm
; Source    M   X   Instruction       Interpretation
04:E327   8   8   REP #$20
04:E329  16   8   LDA $0302
04:E32C  16   8   CMP #$0421
04:E32F  16   8   BEQ $04:E338      ; Skip the first subtraction only when the word equals $0421.
04:E331  16   8   SEC
04:E332  16   8   SBC #$0421
04:E335  16   8   STA $0302         ; Subtract one packed unit from tone one.
04:E338  16   8   LDA $0304
04:E33B  16   8   CMP #$0421
04:E33E  16   8   BEQ $04:E347      ; Test tone two against the same exact baseline.
04:E340  16   8   SEC
04:E341  16   8   SBC #$0421
04:E344  16   8   STA $0304         ; Subtract one unit from tone two.
04:E347  16   8   LDA $0306
04:E34A  16   8   CMP #$0421
04:E34D  16   8   BEQ $04:E356      ; Skip tone three if already at the baseline. This is equality, not an unsigned clamp.
04:E34F  16   8   SEC
04:E350  16   8   SBC #$0421
04:E353  16   8   STA $0306         ; Subtract one unit from tone three.
04:E356  16   8   SEP #$20
04:E358   8   8   DEC $03           ; Count down in byte mode. No camera recheck interrupts the decay.
04:E35A   8   8   BNE $04:E362      ; On a nonfinal call, skip the state transition.
04:E35C   8   8   LDA #$04
04:E35E   8   8   STA $01           ; Set main state four to restore screen registers next time.
04:E360   8   8   STZ $02           ; Clear the former substate.
04:E362   8   8   JSR $E393         ; Even the last decay call scrolls before returning.
04:E365   8   8   RTL
```

### 04:E366

Compare unsigned camera position against a piecewise upper boundary.

```asm
; Source    M   X   Instruction       Interpretation
04:E366   8   8   PHP
04:E367   8   8   REP #$20          ; Use 16-bit camera coordinates.
04:E369  16   8   LDA $1E5D
04:E36C  16   8   CMP #$0A00
04:E36F  16   8   BCC $04:E390      ; Reject camera X below $0A00.
04:E371  16   8   CMP #$0F80
04:E374  16   8   BCS $04:E390      ; Reject X at or above $0F80.
04:E376  16   8   CMP #$0E00
04:E379  16   8   BCS $04:E385      ; At $0E00 and above take the lower Y limit.
04:E37B  16   8   LDA $1E60
04:E37E  16   8   CMP #$0AC0
04:E381  16   8   BCS $04:E390      ; For X in [$0A00,$0E00), reject Y at or above $0AC0.
04:E383  16   8   BRA $04:E38D      ; The remaining first-region positions are admitted.
```

### 04:E385

Second rectangle and successful status restore.

```asm
; Source    M   X   Instruction       Interpretation
04:E385  16   8   LDA $1E60
04:E388  16   8   CMP #$0880
04:E38B  16   8   BCS $04:E390      ; For X in [$0E00,$0F80), reject Y at or above $0880.
04:E38D  16   8   PLP               ; Restore caller widths before setting the result flag.
```

### 04:E38E

Inside result.

```asm
; Source    M   X   Instruction       Interpretation
04:E38E   8   8   CLC               ; Return carry clear for an admitted camera.
04:E38F   8   8   RTS
```

### 04:E390

Outside status restore.

```asm
; Source    M   X   Instruction       Interpretation
04:E390  16   8   PLP               ; Restore the saved caller status on rejection.
```

### 04:E391

Outside result.

```asm
; Source    M   X   Instruction       Interpretation
04:E391   8   8   SEC               ; Return carry set for an outside camera.
04:E392   8   8   RTS
```

### 04:E393

Accumulate camera delta minus two into the BG3 scroll word.

```asm
; Source    M   X   Instruction       Interpretation
04:E393   8   8   PHP
04:E394   8   8   REP #$20          ; Use word arithmetic while retaining byte indices.
04:E396  16   8   SEP #$10
04:E398  16   8   LDA $1E5D
04:E39B  16   8   SEC
04:E39C  16   8   SBC $1E7A         ; Subtract the camera reference at $1E7A from current X. The copy at $02:E87F records $1E5D there.
04:E39F  16   8   STA $0000         ; Keep the difference modulo 65536 in absolute scratch, independent of the event direct page.
04:E3A2  16   8   LDA $00BD
04:E3A5  16   8   SEC
04:E3A6  16   8   SBC #$0002        ; Subtract two from the prior offset.
04:E3A9  16   8   CLC
04:E3AA  16   8   ADC $0000         ; Add the difference with a fresh carry clear.
04:E3AD  16   8   STA $00BD         ; Store the low word. Leftward movement and overflow both wrap naturally.
04:E3B0  16   8   PLP               ; Restore the caller flags before returning.
```

### 04:E3B1

Scroll return.

```asm
; Source    M   X   Instruction       Interpretation
04:E3B1   8   8   RTS               ; Resume the rise, steady or decay caller with byte widths.
```

### 04:D3E8

Detect other occupied slots with the same event ID.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Widen the accumulator and both indices.
04:D3EA  16  16   LDY #$0000        ; Y begins at zero and counts bytes of matching pointers.
04:D3ED  16  16   LDX #$1D18        ; Walk sixteen records starting at $1D18.
04:D3F0  16  16   LDA $0000,X
04:D3F3  16  16   BEQ $04:D40F      ; A zero leading word skips this slot. This predicate includes +$01 as well as +$00.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X
04:D3FA   8  16   CMP $0A           ; Compare the candidate ID byte against the current slot ID.
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; A different ID does not count. The parameter at +$0B is never compared.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Copy the matching slot address to the scratch list before testing whether this is the caller.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Save D at $002C for the self comparison.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Do not advance the output index for the current slot.
04:D40D  16  16   INY               ; Advance Y by two bytes for every other match.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Advance X by one $10-byte record.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; Stop at $1E18 exclusive. For a caller in the pool Y cannot exceed 30.
04:D41A  16  16   SEP #$30          ; Return M8 X8. The count remains in the low byte of Y.
04:D41C   8   8   RTL
```

### 02:D917

Retire the type 2 record and release its optional source byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Select word indices and a byte accumulator.
02:D91B   8  16   LDX $0C           ; Read the optional 16-bit offset from +$0C.
02:D91D   8  16   BEQ $02:D928      ; A zero pointer skips the external write.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Temporarily set the data bank to $7E.
02:D924   8  16   STZ $0000,X       ; Clear one source byte at $7E:0000 plus X.
02:D927   8  16   PLB               ; Restore the caller data bank.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear the activity byte and primary state together.
02:D92C  16  16   STZ $02           ; Clear the substate and countdown.
02:D92E  16  16   STZ $0E           ; Clear the last word of this slot. This can overlap the preceding slot's D+$1E.
02:D930  16  16   SEP #$20          ; Return M8 X16. The subsequent veneer RTS is independent of the index width.
02:D932   8  16   RTL
```

### 00:B5A5

Selector service long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A5   8   8   JSR $B5A9         ; Invoke the scheduling helper in bank zero.
00:B5A8   8   8   RTL               ; Return to the event with its saved widths.
```

### 00:B5A9

Mark a selector request busy and install its task.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A9   8   8   PHX               ; Save the caller indices, flags and direct page.
00:B5AA   8   8   PHY
00:B5AB   8   8   PHP
00:B5AC   8   8   PHD
00:B5AD   8   8   SEP #$20
00:B5AF   8   8   LDA #$04
00:B5B1   8   8   TSB $1F5D         ; Set bit 2 of $1F5D before scheduling.
00:B5B4   8   8   REP #$20
00:B5B6  16   8   SEP #$10
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD               ; Use direct page zero for the scheduler descriptor.
00:B5BC  16   8   LDA #$B5CC        ; Load the 16-bit task address $B5CC.
00:B5BF  16   8   LDX #$20
00:B5C1  16   8   STX $0050         ; Write the descriptor index $20 as a byte.
00:B5C4  16   8   JSR $81A3         ; The scheduler stores the task address at $32+X and $0101 at $30+X.
00:B5C7  16   8   PLD               ; Restore the event direct page.
00:B5C8  16   8   PLP               ; Restore the event widths before pulling saved indices.
```

### 00:B5C9

Return to the selector veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:B5C9   8   8   PLY               ; Restore Y and X with the same widths used by the caller.
00:B5CA   8   8   PLX
00:B5CB   8   8   RTS
```

### 00:81A3

Install the selector task in a scheduler descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Store the supplied entry at $0052 when X is $20 and D is zero.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Set the corresponding status word at $0050.
00:81AD  16   8   PLP               ; Restore the immediate scheduling caller's widths.
```

### 00:81AE

Scheduler helper return.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Return to $00:B5C7 with X unchanged.
```

### 00:B5CC

The scheduled selector lookup uses two byte-scaled indices.

```asm
; Source    M   X   Instruction       Interpretation
00:B5CC  16   8   REP #$30          ; Force word widths for the task.
00:B5CE  16  16   LDA #$0000
00:B5D1  16  16   TCD               ; Select direct page zero.
00:B5D2  16  16   LDA $1F19
00:B5D5  16  16   AND #$00FF
00:B5D8  16  16   ASL A
00:B5D9  16  16   STA $00           ; Store twice the low byte of $1F19.
00:B5DB  16  16   LDA $1FAE
00:B5DE  16  16   AND #$00FF
00:B5E1  16  16   ASL A
00:B5E2  16  16   TAX               ; Use twice the low byte of $1FAE as the first word index.
00:B5E3  16  16   LDA $A085,X       ; Read a table-relative offset from DB:$A085 plus X.
00:B5E6  16  16   CLC
00:B5E7  16  16   ADC $00           ; Add the doubled selector to the first offset.
00:B5E9  16  16   TAX
00:B5EA  16  16   LDA $A085,X       ; Read the second offset relative to the same base.
00:B5ED  16  16   TAX
00:B5EE  16  16   LDA $A085,X       ; Use this offset for a word read. No transfer payload is interpreted here.
00:B5F1  16  16   BEQ $00:B670      ; A zero word reaches the completion path that releases the busy flag.
```

### 00:B670

Selector task completion.

```asm
; Source    M   X   Instruction       Interpretation
00:B670  16  16   SEP #$20          ; Select the byte accumulator on the direct completion branch.
00:B672   8  16   LDA #$04
00:B674   8  16   TRB $1F5D         ; Clear bit 2 of $1F5D so the overlay can advance.
00:B677   8  16   JMP $815A         ; Tail-call the task exit.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-open-event-audit.md`
- `docs/levels/native-level-animation.md`
- `XSharp/Engine/Entities/Logical/ScrollingOverlay.cs`

## Open questions

- ScrollingOverlay.Advance in XSharp/Engine/Entities/Logical/ScrollingOverlay.cs models the two rectangles, 32 updates of delay, staggered 12-step rise, horizontal delta minus two and 16-step decay. The persistent non-snow actor begins that delay directly. It omits the per-slot duplicate scan, the $0040 wait, both selector completion checks and the separate native teardown dispatch. No runtime alignment or visible-frame comparison was made.
- Camera visibility alone does not prove native placement admission. The event allocator, per-frame order of the two dispatcher passes and exact lifetime of the source flag were not traced. Whether neighboring slot writes actually disturb the aliased ramp counter in stage 03 is unknown.
- The CPU selector launch and busy-bit handshake were checked. Transfer contents, duration, screen composition and hardware timing were not measured. The purpose of $1F60 beyond its writes here is unresolved. $1E7A is a camera snapshot, but its exact age at every event dispatch was not established.
- Absolute low-memory references assume the ordinary low WRAM and I/O mirrors. Program-bank jump words are independent of that data-bank assumption.
