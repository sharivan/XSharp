# X3 — Type 3 ID $01 waits on the object-load scheduler

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The bank-$80 word for type 3 ID $01 resolves to a player-wait relay. Every admitted update tests absolute $0040. While nonzero it requests a wait for a living player and retains the actor. At zero it attempts to release an active action $1E and then clears the actor even if release was inapplicable. Its own routine, subtype, coordinates and timers never select a branch. No matching event appears among the 559 supplied type-3 tuples. The generic event writer and a separate ID-one scene slot show why the bridge alone cannot establish a spawn.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page $0D18 + $40*n | +$00 | 2 | Occupancy and routine header. The low byte selects admission. The relay never dispatches by +$01. | `80:DCC8`, `02:D8AC`, `02:D92A` |
| Enemy direct page $0D18 + $40*n | +$0A | 1 | Actor ID copied from the event source and doubled for the directory. | `80:DF5F`, `80:DD20`, `80:DD22` |
| Enemy direct page $0D18 + $40*n | +$0B | 1 | Parameter copied by the generic writer. The relay does not read it. | `80:DF65` |
| Enemy direct page $0D18 + $40*n | +$0C | 2 | Event marker offset. The direct release route leaves it and the associated marker untouched. | `80:DF7C`, `02:E117` |
| Enemy direct page $0D18 + $40*n | +$0E | 2 | Status and adjacent byte cleared on local retirement. | `80:DD1E`, `02:D92E` |
| Low WRAM | $0040 | 1 | Absolute scheduler status. The relay treats every nonzero value alike. A deferred object load registers one, runs with three and clears it on completion. | `02:E10E`, `80:B1F1`, `80:81AB`, `80:8140`, `80:B286` |
| Low WRAM | $0042 | 2 | Task pointer word for offset $10. The scheduler supplies the program bank. | `80:B1EC`, `80:81A6`, `80:8148` |
| Low WRAM | $09FF | 1 | Player HP. Only the lower seven bits gate a wait request. | `04:D1CA`, `04:D1CD` |
| Low WRAM | $09DA | 1 | Current player action at +$02. Only $1E admits release. | `04:D1EF`, `04:D1F2`, `04:B900` |
| Low WRAM | $0A7B | 1 | Pending player action at +$A3. Bit 7 marks a request. $9E means wait and $80 means action zero. | `04:D1DA`, `04:D200`, `04:8213`, `04:8229`, `04:823A` |
| Low WRAM | $0A7D | 1 | Player +$A5. Bit 4 selects alternative handling, bit 5 is a request latch and bit 7 can override the action substate. | `04:D1D4`, `04:D1EB`, `04:D20D`, `04:8230` |
| Low WRAM | $0A84 | 1 | Bit 6 set on alternative release only for an active wait. | `04:D213` |
| Low WRAM | $0A46 | 1 | Ordinary wait sets player +$6E to $80. Ordinary release clears it. | `04:D1E2`, `04:D208` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB0D` | `0E E1 02` | encoded | `02:E10E` | `80:FB0C` | Controller for ID $01. |
| `80:FA31` | `0C FB` | `80` | `80:FB0C` | `80:DD24` | Offset $02. ID $01 in the program-bank word table. |
| `04:824B` | `C7 82` | `04` | `04:82C7` | `04:8241` | Offset $00. Player action zero after release. |
| `04:8269` | `6E 93` | `04` | `04:936E` | `04:8241` | Offset $1E. Ordinary player wait. |
| `04:9373` | `79 93` | `04` | `04:9379` | `04:9370` | Offset $00. Initialize wait. |
| `04:9375` | `A4 93` | `04` | `04:93A4` | `04:9370` | Offset $02. Airborne wait. |
| `04:9377` | `C8 93` | `04` | `04:93C8` | `04:9370` | Offset $04. Grounded wait. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Offset $06. Family 3 uses the 15-record pool. |
| `80:DA73` | `7A DA` | `80` | `80:DA7A` | `80:DA48` | Offset $02. Separate fixed-slot ID one. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Actor dispatch. |
| `02:E114` | `EF D1 04` | encoded | `04:D1EF` | `02:E113` | Attempt release once. |
| `02:E118` | `28 D9 02` | encoded | `02:D928` | `02:E117` | Unconditional local retirement. |
| `02:E11C` | `CA D1 04` | encoded | `04:D1CA` | `02:E11B` | Wait request without actor retirement. |
| `04:8218` | `D4 A6` | `04` | `04:A6D4` | `04:8217` | Player admission test. |
| `04:822C` | `00 B9` | `04` | `04:B900` | `04:822B` | Install the action. |
| `80:B1F5` | `A3 81` | `80` | `80:81A3` | `80:B1F4` | Install task in page zero. |
| `80:DF3C` | `32 D8 02` | encoded | `02:D832` | `80:DF3B` | Select family allocator. |
| `80:DA7B` | `22 A8 03` | encoded | `03:A822` | `80:DA7A` | Separate fixed-slot controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Ordinary scan of 15 enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Install direct pages beginning at $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Force byte registers for the status and actor-ID reads.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip unoccupied records.
80:DCCC   8   8   JSR $DD10         ; Snapshot the integer coordinates and dispatch the actor.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero $1F27 changes the scan continuation.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Advance by $40 bytes.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Continue while the next base is below $10D8.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Dispatch by the actor ID, independent of subtype.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save integer Y.
80:DD1A  16   8   SEP #$20          ; The alternate scan joins here without saving coordinates.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the display byte.
80:DD20   8   8   LDA $0A           ; Read the byte ID at the current enemy direct page.
80:DD22   8   8   ASL A             ; Double the ID in byte mode.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Program bank $80 supplies the bridge bank. ID one uses $80:FA31.
```

### 80:FB0C

Program-bank bridge for ID $01.

```asm
; Source    M   X   Instruction       Interpretation
80:FB0C   8   8   JSL $02E10E       ; Enter the assigned controller by long call with its record in D.
80:FB10   8   8   RTS               ; Return to the slot loop.
```

### 02:E10E

Check a global scheduler byte, independent of the actor direct page.

```asm
; Source    M   X   Instruction       Interpretation
02:E10E   8   8   LDA $0040         ; Absolute $0040 is the task status. Its address is independent of the current $40-byte enemy record.
02:E111   8   8   BNE $02:E11B      ; Any nonzero value keeps the slot occupied and selects the wait request.
02:E113   8   8   JSL $04D1EF       ; On zero call the conditional player release. It preserves M8/X8.
02:E117   8   8   JML $02D928       ; Retire unconditionally after release returns. The transfer bypasses the event rearm prefix at $02:D917.
```

### 02:E11B

Busy task path.

```asm
; Source    M   X   Instruction       Interpretation
02:E11B   8   8   JML $04D1CA       ; Tail-call the player wait request. Its RTL returns directly to the bridge. No one-shot latch or timeout is written.
```

### 04:D1CA

Living player, ordinary wait request.

```asm
; Source    M   X   Instruction       Interpretation
04:D1CA   8   8   LDA $09FF
04:D1CD   8   8   AND #$7F          ; Ignore HP bit 7.
04:D1CF   8   8   BEQ $04:D1EE      ; Zero low-seven HP skips all request writes but leaves the actor live.
04:D1D1   8   8   LDA $0A7D
04:D1D4   8   8   BIT #$10
04:D1D6   8   8   BNE $04:D1E9      ; Player flag bit 4 redirects to the alternate latch.
04:D1D8   8   8   LDA #$9E
04:D1DA   8   8   STA $0A7B         ; Store pending action $9E, meaning valid bit 7 plus wait action $1E.
04:D1DD   8   8   LDA #$80
04:D1DF   8   8   TRB $0A7D         ; Clear bit 7 of the auxiliary flags without changing the accumulator.
04:D1E2   8   8   STA $0A46         ; The accumulator still holds $80. Write it to player +$6E.
04:D1E5   8   8   STZ $0A08         ; Clear player +$30. No motion is applied by this helper.
04:D1E8   8   8   RTL
```

### 04:D1E9

Alternative wait request and shared return.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$20
04:D1EB   8   8   TSB $0A7D         ; Set bit 5 of $0A7D without writing the pending action.
04:D1EE   8   8   RTL               ; The zero-HP branch also returns here.
```

### 04:D1EF

Release tests the current action, independent of any pending request.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA         ; Read player +$02, not the pending byte at +$A3.
04:D1F2   8   8   CMP #$1E
04:D1F4   8   8   BEQ $04:D1F7      ; Only action $1E selects either release path.
04:D1F6   8   8   RTL               ; Otherwise leave pending state intact. The calling actor still retires.
```

### 04:D1F7

Ordinary release queues action zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10
04:D1FC   8   8   BNE $04:D211      ; Bit 4 selects the separate release latch.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Write $80, a valid request for action zero.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Clear bit 7 of $0A7D.
04:D208   8   8   STZ $0A46         ; Clear the ordinary +$6E hold byte.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Clear bit 5 as well.
04:D210   8   8   RTL
```

### 04:D211

Alternative release.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit 6 in $0A84. This path does not write $0A7B or clear bit 5 of $0A7D.
04:D216   8   8   RTL
```

### 02:D928

Retire the local actor independently of player state.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear status and routine together.
02:D92C  16   8   STZ $02           ; Clear the next two state bytes.
02:D92E  16   8   STZ $0E           ; Clear the display and animation flags. The associated event word at +$0C is not followed.
02:D930  16   8   SEP #$20          ; Restore M8 for the bridge return.
02:D932   8   8   RTL
```

### 04:8000

Player direct-page setup for the request consumer.

```asm
; Source    M   X   Instruction       Interpretation
04:8000   8   8   PHP
04:8001   8   8   PHD
04:8002   8   8   SEP #$30          ; Select byte data and indexes.
04:8004   8   8   PEA $09D8
04:8007   8   8   PLD               ; Set D to $09D8. Local +$A3 is absolute $0A7B.
```

### 04:8213

Pending action admission during the player pass.

```asm
; Source    M   X   Instruction       Interpretation
04:8213   8   8   LDA $A3
04:8215   8   8   BPL $04:823C      ; A request needs bit 7 set.
04:8217   8   8   JSR $A6D4         ; Test current action and pending code together.
04:821A   8   8   BEQ $04:823C      ; Rejection skips the clear at $823A, leaving this request pending at this point.
04:821C   8   8   LDA $A3
04:821E   8   8   CMP #$EC
04:8220   8   8   BNE $04:8227      ; Both ordinary relay codes differ from $EC and take the standard path.
04:8222   8   8   JSR $A7D0         ; Only the unrelated special request takes this call.
04:8225   8   8   BRA $04:823A      ; Continue to the pending-byte clear.
```

### 04:A6D4

Return eligibility using the zero flag.

```asm
; Source    M   X   Instruction       Interpretation
04:A6D4   8   8   LDA $02
04:A6D6   8   8   CMP #$0C
04:A6D8   8   8   BEQ $04:A6E6      ; Current action $0C returns Z set.
04:A6DA   8   8   CMP #$58
04:A6DC   8   8   BNE $04:A6E6      ; Other actions except $58 return Z clear.
04:A6DE   8   8   LDA $A3
04:A6E0   8   8   CMP #$8C
04:A6E2   8   8   BEQ $04:A6E7      ; Action $58 admits only pending $8C here. Neither relay request matches.
04:A6E4   8   8   LDA #$00          ; Return zero for the disallowed case.
04:A6E6   8   8   RTS
```

### 04:A6E7

Special allowed request.

```asm
; Source    M   X   Instruction       Interpretation
04:A6E7   8   8   LDA #$01          ; Load one to clear Z before RTS.
04:A6E9   8   8   RTS
```

### 04:8227

Install the accepted action and dispatch the player.

```asm
; Source    M   X   Instruction       Interpretation
04:8227   8   8   LDA $A3
04:8229   8   8   AND #$7F          ; Mask off the pending bit to obtain $1E or zero.
04:822B   8   8   JSR $B900         ; Write action and reset substate.
04:822E   8   8   LDA $A5
04:8230   8   8   BPL $04:823A      ; The normal relay paths cleared this override bit. Skip any substate substitution when it remains clear.
04:8232   8   8   LDA #$80
04:8234   8   8   TRB $A5           ; Consume a separate substate override if present.
04:8236   8   8   LDA $A6
04:8238   8   8   STA $03           ; Apply the override from +$A6.
04:823A   8   8   STZ $A3           ; Clear the accepted pending request.
04:823C   8   8   JSR $A9E0         ; Run the intervening player service.
04:823F   8   8   LDX $02
04:8241   8   8   JSR ($824B,X)     ; Dispatch by the unscaled action offset in bank $04.
```

### 04:B900

Set player action.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02           ; Write the masked action.
04:B902   8   8   STZ $03           ; Start at substate zero.
04:B904   8   8   RTS
```

### 04:936E

Action $1E reaches the player wait controller.

```asm
; Source    M   X   Instruction       Interpretation
04:936E   8   8   LDX $03
04:9370   8   8   JMP ($9373,X)     ; The even substate selects setup, air or grounded processing. Those routines own motion independently of the relay.
```

### 80:B1E0

One established source of nonzero $0040, the deferred object loader.

```asm
; Source    M   X   Instruction       Interpretation
80:B1E0   8   8   PHX
80:B1E1   8   8   PHY
80:B1E2   8   8   PHP               ; Save caller widths. The sampled object-load callers use byte registers.
80:B1E3   8   8   PHD
80:B1E4   8   8   REP #$20
80:B1E6  16   8   SEP #$10
80:B1E8  16   8   LDA #$0000
80:B1EB  16   8   TCD               ; Install page zero for scheduling.
80:B1EC  16   8   LDA #$B1FC        ; Pass the worker address as a word, not a fixed long pointer in the enemy.
80:B1EF  16   8   LDX #$10          ; Choose task offset $10 from scheduler base $0030.
80:B1F1  16   8   STX $0040         ; Write $10 to $0040 before registration.
80:B1F4  16   8   JSR $81A3         ; The installer sets status and initial count to one.
80:B1F7  16   8   PLD               ; Restore direct page.
80:B1F8  16   8   PLP               ; Restore caller status.
```

### 80:81A3

Install the scheduled task.

```asm
; Source    M   X   Instruction       Interpretation
80:81A3  16   8   PHP
80:81A4  16   8   REP #$20
80:81A6  16   8   STA $32,X         ; With X=$10 store the worker offset in $0042..43.
80:81A8  16   8   LDA #$0101
80:81AB  16   8   STA $30,X         ; Write $0101 across $0040 and $0041.
80:81AD  16   8   PLP               ; Restore the status saved by PHP.
```

### 80:813C

New task activation.

```asm
; Source    M   X   Instruction       Interpretation
80:813C   8   8   STX $A0           ; Save the selected slot offset.
80:813E   8   8   LDA #$03
80:8140   8   8   STA $30,X         ; Mark the selected status as three, still nonzero for the relay.
80:8142   8   8   LDA $37,X
80:8144   8   8   XBA
80:8145   8   8   LDA $36,X
80:8147   8   8   TCS               ; Switch to the selected task stack.
80:8148   8   8   JMP ($0032,X)     ; Read the word from $0042 for slot $10. It was installed dynamically.
```

### 80:B22A

Deferred loader termination test.

```asm
; Source    M   X   Instruction       Interpretation
80:B22A   8  16   LDA $8623,X       ; The object loader uses DBR $08 here.
80:B22D   8  16   CMP #$FF
80:B22F   8  16   BEQ $80:B280      ; A record beginning with $FF enters task completion.
```

### 80:B280

Clear the watched status at completion.

```asm
; Source    M   X   Instruction       Interpretation
80:B280   8  16   LDA #$04
80:B282   8  16   STA $7F830A       ; Commit the final runtime byte before clearing the gate.
80:B286   8  16   STZ $0040         ; Write zero to the low WRAM mirror at $0040.
80:B289   8  16   PLB               ; Restore the prepared bank byte.
80:B28A   8  16   JMP $815A         ; Transfer to the scheduler exit.
```

### 80:DF1E

Generic event admission can select this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DF1E  16  16   LDA ($14)
80:DF20  16  16   AND #$00FF
80:DF23  16  16   BNE $80:DF82      ; An already admitted event skips creation.
80:DF25  16  16   INY
80:DF26  16  16   INY
80:DF27  16  16   LDA ($14),Y
80:DF29  16  16   STA $18           ; Save the event source offset.
80:DF2B  16  16   PHB
80:DF2C  16  16   SEP #$20
80:DF2E   8  16   LDA #$3C
80:DF30   8  16   PHA
80:DF31   8  16   PLB               ; Use bank $3C for the source.
80:DF32   8  16   REP #$20
80:DF34  16  16   LDA ($18)
80:DF36  16  16   AND #$000F        ; The low nibble selects a family.
80:DF39  16  16   ASL A             ; Double for a bank-$02 word index.
80:DF3A  16  16   TAX
80:DF3B  16  16   JSL $02D832       ; Family 3 uses offset six. The allocator returns M8/X16.
```

### 02:D832

Event allocator family table.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30
02:D834  16  16   JMP ($D837,X)     ; Index the four local words with the already doubled family.
```

### 02:D8A7

Choose one of the ordinary enemy records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Start at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero header word branches to the success return retaining this X.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Search strictly below $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; A full pool returns a nonzero byte.
02:D8C0   8  16   RTL
```

### 02:D8C1

Free record result.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set byte A and Z, retaining 16-bit X.
02:D8C3   8  16   RTL
```

### 80:DF3F

Generic stage writer transfers the supplied ID unchanged.

```asm
; Source    M   X   Instruction       Interpretation
80:DF3F   8  16   BNE $80:DF7F      ; Allocation failure skips both the admitted flag and all record writes.
80:DF41   8  16   SEP #$20
80:DF43   8  16   PHB
80:DF44   8  16   LDA #$7E
80:DF46   8  16   PHA
80:DF47   8  16   PLB               ; Switch to bank $7E for the event marker.
80:DF48   8  16   LDA #$01
80:DF4A   8  16   STA ($14)         ; Mark the event active.
80:DF4C   8  16   PLB               ; Restore bank $3C for source reads.
80:DF4D   8  16   LDY #$0001
80:DF50   8  16   LDA ($18),Y
80:DF52   8  16   INY
80:DF53   8  16   STA $0008,X       ; Copy the Y bytes to +$08 and +$09.
80:DF56   8  16   LDA ($18),Y
80:DF58   8  16   INY
80:DF59   8  16   STA $0009,X
80:DF5C   8  16   LDA ($18),Y
80:DF5E   8  16   INY
80:DF5F   8  16   STA $000A,X       ; Copy source byte three to actor +$0A. This can express ID one but does not create a matching event.
80:DF62   8  16   LDA ($18),Y
80:DF64   8  16   INY
80:DF65   8  16   STA $000B,X       ; Copy the parameter to +$0B.
80:DF68   8  16   LDA ($18),Y
80:DF6A   8  16   INY
80:DF6B   8  16   STA $0005,X       ; Copy low X.
80:DF6E   8  16   LDA ($18),Y
80:DF70   8  16   AND #$1F
80:DF72   8  16   STA $0006,X       ; Keep five high X bits.
80:DF75   8  16   INC $0000,X       ; Increment the slot occupancy byte.
80:DF78   8  16   REP #$20
80:DF7A  16  16   LDA $14
80:DF7C  16  16   STA $000C,X       ; Retain the event marker offset in +$0C.
```

### 80:DA3B

Exclude the separate fixed-slot ID one.

```asm
; Source    M   X   Instruction       Interpretation
80:DA3B   8   8   LDA $0CC8
80:DA3E   8   8   BEQ $80:DA4D      ; Only the fixed record at $0CC8 is tested here.
80:DA40   8   8   PEA $0CC8
80:DA43   8   8   PLD               ; Use direct page $0CC8, outside the type-3 range.
80:DA44   8   8   LDA $0A
80:DA46   8   8   ASL A
80:DA47   8   8   TAX
80:DA48   8   8   JSR ($DA71,X)     ; ID one selects $DA73 in this table, not $FA31.
80:DA4B   8   8   SEP #$30
80:DA4D   8   8   RTS
```

### 80:DA7A

Fixed-slot ID-one veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:DA7A   8   8   JSL $03A822       ; The destination is a separate scene controller in bank $03.
80:DA7E   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x3-player-wait.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-event-0c.md`
- `XSharp/Engine/Players/X3PlayerWaitControl.cs`

## Open questions

- No confirmed producer or runtime activation of the type-3 selector was found. A generic writer, type-2 terrain subgroup counts of one, and the scene record at $0CC8 are not evidence of a placed or dynamically created type-3 ID $01. The name of any intended stage interaction remains unknown.
- The player action and scheduler interfaces were checked statically. No lifetime ordering between a specific object load and this relay was demonstrated. In particular, the zero-status path does not cancel an unconsumed $9E request when the current action differs from $1E.
- X3PlayerWaitControl models a managed action lifecycle. Its RequestRelease also handles a pending state through cancellation. This does not establish a host mapping of the actor or the alternative bit-4 paths. No gameplay or integration test was run.
