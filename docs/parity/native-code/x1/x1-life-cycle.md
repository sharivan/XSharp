# X1 — Heart capacity, death completion and spare lives

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The session starts with two spare lives and 16 HP of capacity. A heart marks its mask before testing the 32-unit cap. With continuous admission and enough headroom it adds one HP and one capacity unit on updates 84 and 88 after contact, then restores on update 89. Damage can temporarily store $80 for zero HP. The display path clears the refresh bit before the full-byte death test. The player signals completion after separate 30- and 160-dispatch intervals. The gameplay loop waits for that signal before checking lives. One spare still buys a retry, preserving the checkpoint through the bounded clear. A count already at zero selects the modal game-over route and resets the stock to two after its return.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F80 | 1 | Unsigned spare lives. Two initially, up to nine via the pickup. A nonzero count permits a retry, even if the decrement reaches zero. | `80:94FB`, `81:E491`, `81:E498`, `81:E4A3`, `80:9B54`, `80:9B59`, `80:9DAA` |
| Low WRAM | $1F81 | 1 | Checkpoint index adjacent to lives. The loader masks the adjacent high byte before doubling this index. | `80:9B59`, `80:E6A6`, `80:E6A9`, `80:E6AC` |
| Low WRAM | $1F82 | 1 | Preload latch. A set latch skips the optional clear while retaining the loader call. | `80:9509`, `80:99AF`, `80:99BC`, `80:9D70` |
| Low WRAM | $1F9A | 1 | Unsigned maximum HP. New sessions start at 16. A heart gives at most two individual increments, capped at 32. | `80:9500`, `81:EADF`, `81:EB39`, `81:EB47`, `80:D854` |
| Low WRAM | $1F9C | 1 | Collected-heart bit mask. A living pickup can set this even at full capacity. | `80:950C`, `81:E98F`, `81:EADC` |
| Low WRAM | $0BCE | 1 | Damage byte in the reviewed path. A zero amount still reaches the refresh request. Equipment bit 2 at $1F99 halves a nonzero amount with rounding up. | `84:9F3D`, `84:9F40`, `84:9F48`, `84:9F4C`, `84:9F51` |
| Low WRAM | $0BCF | 1 | Player HP in the low seven bits, refresh request in bit 7. Damage, the heart and preload set the flag. The display path clears it before the raw gameplay zero test. | `84:9F5D`, `84:9F74`, `80:9DDD`, `80:D8A2`, `80:9AC2`, `81:EB4A`, `81:EB4F` |
| Low WRAM | $1F0B | 1 | Death completion signal. Terminal player processing increments it once. A nonzero value admits the lives test. The next preload clears it. | `81:8B27`, `80:9B45`, `80:9DD0` |
| Low WRAM | $1F11 | 1 | HP display phase byte. Offset zero initializes the display and two checks for refresh. | `80:9DD8`, `80:D7E7`, `80:D7F8` |
| Low WRAM | $1F13 | 6 | Six dispatch holds. Death writes three words of $0101. Heart setup writes six individual ones. Each has a corresponding release path. | `81:8A5B`, `81:8A5E`, `81:8A61`, `81:8AAD`, `81:EAF1`, `81:EB00`, `81:EB62`, `81:EB71` |
| Low WRAM | $1F3B | 1 | Shared phase indication set to six on heart contact and cleared at retirement. | `81:EABB`, `81:EB82` |
| Main direct page | +$D1 | 1 | Outer mode offset. New-session setup switches this to two. | `80:94D9`, `80:9523` |
| Main direct page | +$D2 | 1 | Major state offset, including $04 for gameplay and $0A on exhaustion. | `80:953F`, `80:9B5E`, `80:9B7F`, `80:9DAD` |
| Main direct page | +$D3 | 1 | Gameplay phase offset. Four is active, six waits for death completion and zero reloads the checkpoint. | `80:9976`, `80:9AC9`, `80:9B60`, `80:9B81` |
| Main direct page | +$D4 | 1 | Nested state. Clearing it allows the one-time preload branch. | `80:9B62`, `80:9989`, `80:998D` |
| Player direct page at $0BA8 | +$02 | 1 | State $0C enters death. State $18 is the temporary acquisition hold. | `84:9F69`, `81:829C`, `84:9F94`, `84:9FB0` |
| Player direct page at $0BA8 | +$03 | 1 | Death substate offset 0, 2, 4 or 6. Six is the no-op return. | `84:9F6F`, `81:8A45`, `81:8A54`, `81:8A98`, `81:8B25` |
| Player direct page at $0BA8 | +$8B | 1 | Death countdown in eligible player dispatches. First 30, then 160. The second interval checks multiples of 32 before decrement. | `81:8A77`, `81:8A92`, `81:8AC8`, `81:8B0D`, `81:8B1F` |
| Player direct page at $0BA8 | +$4F | 1 | Secondary countdown initialized to 60 in the long interval, then reloaded with three. | `81:8AC4`, `81:8B02`, `81:8B08` |
| Heart item direct page | +$01 | 1 | Primary routine offset. Four releases the item on the next admitted dispatch. | `81:E982`, `81:EAE8`, `81:EB76` |
| Heart item direct page | +$02 | 1 | Item phase. Six routes to the acquisition substates. | `81:E9DB`, `81:EAB7` |
| Heart item direct page | +$03 | 1 | Acquisition substate. Zero checks eligibility, two waits, four grants points and six restores. | `81:EAB9`, `81:EAC6`, `81:EAED`, `81:EB23`, `81:EB43`, `81:EB5E` |
| Heart item direct page | +$0B | 1 | Collection mask used directly by BIT and TSB. There is no local shift or bit-index conversion. | `81:E98D`, `81:EADA`, `81:EADC` |
| Heart item direct page | +$26 | 1 | Four-update interval between individual capacity and HP increments. | `81:EB0C`, `81:EB31`, `81:EB37` |
| Heart item direct page | +$27 | 1 | Starts as the 80-update wait. It becomes a two-point budget on entering substate four. | `81:EB14`, `81:EB1D`, `81:EB27`, `81:EB58` |
| Low WRAM | $0C12 | 1 | Saved player state used by restoration. The reviewed lethal damage path also writes $0C here. | `84:9F6C`, `84:9F8C`, `84:9FAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:94E3` | `E7 94` | `80` | `80:94E7` | `80:94DB` | Offset $00. New-session defaults. |
| `80:94E5` | `3F 95` | `80` | `80:953F` | `80:94DB` | Offset $02. Major mode dispatch. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Offset $00. First mode after the game-over reset. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Offset $04. Gameplay and checkpoint preload. |
| `80:954E` | `6A 9D` | `80` | `80:9D6A` | `80:9541` | Offset $0A. Out-of-lives handling. |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Offset $00. Checkpoint preload. |
| `80:997F` | `6A 9A` | `80` | `80:9A6A` | `80:9978` | Offset $04. Active gameplay containing the full-byte health test. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Offset $06. Wait for the player completion flag. |
| `80:D7EE` | `F6 D7` | `80` | `80:D7F6` | `80:D7EB` | Offset $00. Initialize HP display. |
| `80:D7F0` | `42 D8` | `80` | `80:D842` | `80:D7EB` | Offset $02. Active HP refresh. |
| `81:82AD` | `45 8A` | `81` | `81:8A45` | `81:829E` | Offset $0C. Player death state. |
| `81:8A4A` | `52 8A` | `81` | `81:8A52` | `81:8A47` | Offset $00. Set the first countdown. |
| `81:8A4C` | `88 8A` | `81` | `81:8A88` | `81:8A47` | Offset $02. Consume the first interval. |
| `81:8A4E` | `02 8B` | `81` | `81:8B02` | `81:8A47` | Offset $04. Consume the long interval. |
| `81:8A50` | `30 8B` | `81` | `81:8B30` | `81:8A47` | Offset $06. Terminal return without signaling again. |
| `81:E987` | `8D E9` | `81` | `81:E98D` | `81:E984` | Offset $00. Check for a previously collected heart. |
| `81:E989` | `D1 E9` | `81` | `81:E9D1` | `81:E984` | Offset $02. Active object. |
| `81:E98B` | `82 EB` | `81` | `81:EB82` | `81:E984` | Offset $04. Release the heart. |
| `81:E9E6` | `C6 EA` | `81` | `81:EAC6` | `81:E9DD` | Offset $06. Enter acquisition. |
| `81:EACB` | `D3 EA` | `81` | `81:EAD3` | `81:EAC8` | Offset $00. Check HP, mask and capacity. |
| `81:EACD` | `1D EB` | `81` | `81:EB1D` | `81:EAC8` | Offset $02. Initial wait. |
| `81:EACF` | `2A EB` | `81` | `81:EB2A` | `81:EAC8` | Offset $04. Grant points. |
| `81:EAD1` | `62 EB` | `81` | `81:EB62` | `81:EAC8` | Offset $06. Restore. |
| `80:9AA4` | `85 D5` | `80` | `80:D585` | `80:9AA3` | Run HP processing before testing for zero. |
| `80:D58C` | `E4 D7` | `80` | `80:D7E4` | `80:D58B` | Display phase dispatcher. |
| `81:8AD9` | `D3 82 82` | encoded | `82:82D3` | `81:8AD8` | Effect slot request. |
| `81:8B1D` | `D3 8A` | `81` | `81:8AD3` | `81:8B1C` | Repeated allocation pass. |
| `80:9B75` | `55 DB` | `80` | `80:DB55` | `80:9B74` | Clear transient state before retry. |
| `80:99B8` | `B4 9D` | `80` | `80:9DB4` | `80:99B7` | Load retained checkpoint. |
| `80:9DBA` | `A4 E6` | `80` | `80:E6A4` | `80:9DB9` | Resolve the checkpoint offset. |
| `80:9D9D` | `55 DB` | `80` | `80:DB55` | `80:9D9C` | Clear transient state on exhaustion. |
| `80:9DA6` | `D4 EF` | `80` | `80:EFD4` | `80:9DA5` | Run the modal controller before resetting lives. |
| `81:EAAE` | `0E 9C 84` | encoded | `84:9C0E` | `81:EAAD` | Check player overlap. |
| `81:EABF` | `C6 EA` | `81` | `81:EAC6` | `81:EABE` | Run acquisition in the same update. |
| `81:EB0F` | `85 9F 84` | encoded | `84:9F85` | `81:EB0E` | Save player state. |
| `81:EB7D` | `AD 9F 84` | encoded | `84:9FAD` | `81:EB7C` | Restore player state. |
| `84:9FB7` | `86 90 84` | encoded | `84:9086` | `84:9FB6` | Advance RNG during restoration. |
| `81:EB86` | `98 83 82` | encoded | `82:8398` | `81:EB85` | Release heart record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:94D1

Enter the main state loop with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
80:94D1   8   8   STZ $D1           ; Clear outer mode, major state and two subordinate bytes through $D4.
80:94D3   8   8   STZ $D2
80:94D5   8   8   STZ $D3
80:94D7   8   8   STZ $D4
80:94D9   8   8   LDX $D1           ; Use an even offset for the two short-call entries.
80:94DB   8   8   JSR ($94E3,X)     ; JSR supplies the return frame for handlers that use nested JMP tables.
80:94DE   8   8   JSR $8100         ; Run the common frame service after the selected handler returns.
80:94E1   8   8   BRA $80:94D9      ; Re-read the outer mode.
```

### 80:94E7

New-session values before the shared reset calls.

```asm
; Source    M   X   Instruction       Interpretation
80:94E7   8   8   STZ $1F7A         ; Clear the six bytes starting with the stage selector.
80:94EA   8   8   STZ $1F7B
80:94ED   8   8   STZ $1F7C
80:94F0   8   8   STZ $1F7D
80:94F3   8   8   STZ $1F7E
80:94F6   8   8   STZ $1F7F
80:94F9   8   8   LDA #$02
80:94FB   8   8   STA $1F80         ; Start with two spare lives in addition to the current attempt.
80:94FE   8   8   LDA #$10
80:9500   8   8   STA $1F9A         ; Start with 16 health units of capacity.
80:9503   8   8   STZ $1F99         ; Clear the equipment byte used by the damage calculation.
80:9506   8   8   STZ $1F9B         ; Reset the adjacent session flag.
80:9509   8   8   STZ $1F82         ; Mark the next checkpoint preload as the first one.
80:950C   8   8   STZ $1F9C         ; Clear the collected-heart mask.
80:950F   8   8   REP #$20
80:9511  16   8   STZ $1F83         ; Word clears begin at $1F83 and $1F85.
80:9514  16   8   STZ $1F85
80:9517  16   8   SEP #$20
80:9519   8   8   JSR $9F01         ; Clear the word array beginning at $1F87.
80:951C   8   8   LDA #$40
80:951E   8   8   STA $1F98         ; Initialize $1F98 to $40.
80:9521   8   8   LDA #$02
80:9523   8   8   STA $D1           ; Use outer mode 2 for subsequent dispatches.
80:9525   8   8   STZ $D2           ; Clear the major and subordinate state.
80:9527   8   8   STZ $D3
```

### 80:953F

Major mode table.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Load the unsigned byte offset directly.
80:9541   8   8   JMP ($9544,X)     ; Six bank-$80 words precede $9550. Offsets 4 and $0A are the observed post-death destinations.
```

### 80:9976

Gameplay phase table.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3           ; Read the phase installed by the gameplay or restart code.
80:9978   8   8   JMP ($997B,X)     ; Seven bank-$80 entries precede the preload routine. No local index check.
```

### 84:9F3D

One damage path marks lethal HP and sets the player death state.

```asm
; Source    M   X   Instruction       Interpretation
84:9F3D   8   8   LDA $0BCE         ; Both local prologues select M8/X8 with SEP #$30. Read the pending damage byte.
84:9F40   8   8   BEQ $84:9F72      ; Zero skips subtraction and state changes but still reaches the refresh-bit write.
84:9F42   8   8   STA $0000         ; Save the amount in absolute scratch $0000.
84:9F45   8   8   LDA $1F99
84:9F48   8   8   BIT #$04          ; Test equipment bit 2.
84:9F4A   8   8   BEQ $84:9F54      ; Clear leaves the amount unchanged.
84:9F4C   8   8   LSR $0000         ; Halve the amount.
84:9F4F   8   8   BCC $84:9F54      ; Even values need no rounding adjustment.
84:9F51   8   8   INC $0000         ; Round an odd amount up.
84:9F54   8   8   LDA $0BCF
84:9F57   8   8   AND #$7F          ; Discard the pending HP refresh bit before subtraction.
84:9F59   8   8   SEC
84:9F5A   8   8   SBC $0000
84:9F5D   8   8   STA $0BCF         ; Store the byte result before testing zero and sign.
84:9F60   8   8   BEQ $84:9F64      ; Exact depletion takes the lethal path.
84:9F62   8   8   BPL $84:9F72      ; A nonzero result with bit 7 clear bypasses death initialization.
84:9F64   8   8   STZ $0BCF         ; Clear depleted or sign-set HP.
84:9F67   8   8   LDA #$0C
84:9F69   8   8   STA $0BAA         ; Set player state $0C.
84:9F6C   8   8   STA $0C12         ; Write $0C to the saved player state as well.
84:9F6F   8   8   STZ $0BAB         ; Reset the player substate.
84:9F72   8   8   LDA #$80
84:9F74   8   8   TSB $0BCF         ; Set the refresh bit even after depletion, so the temporary byte is $80.
84:9F77   8   8   PLP               ; Restore the caller status. The next instruction is a long return.
```

### 80:9A6A

Gameplay phase 4 entry before the health check.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; Increment the gameplay clock, also incremented by the death-wait phase.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75      ; The alternate mode bypasses the first service.
80:9A72   8   8   JSR $E559         ; Call the ordinary mode helper.
80:9A75   8   8   LDA $1F9F
80:9A78   8   8   BPL $80:9A91      ; Skip the conditional writes unless bit 7 is set in $1F9F.
80:9A7A   8   8   LDA $0B9C
80:9A7D   8   8   AND #$80
80:9A7F   8   8   BEQ $80:9A91      ; The gameplay clock must also have bit 7 set.
80:9A81   8   8   JSL $849086       ; Obtain the value for the conditional bit sets.
80:9A85   8   8   TSB $0BDE         ; OR the value into $0BDE, $0BDF, $0BE2 and $0BE3. The zero-HP branch below clears all six bytes in that range.
80:9A88   8   8   TSB $0BDF
80:9A8B   8   8   TSB $0BE2
80:9A8E   8   8   TSB $0BE3
```

### 80:9A91

Active gameplay calls the HP display service before testing the entire health byte.

```asm
; Source    M   X   Instruction       Interpretation
80:9A91   8   8   LDA $1F24
80:9A94   8   8   BNE $80:9B05      ; A nonzero $1F24 takes an alternate path outside this check.
80:9A96   8   8   JSL $849086       ; Advance the shared RNG.
80:9A9A   8   8   JSR $D203         ; Dispatch actors including the player.
80:9A9D   8   8   JSR $DC4C         ; Invoke the next world update service.
80:9AA0   8   8   JSR $9E7E         ; Call the intervening gameplay helper.
80:9AA3   8   8   JSR $D585         ; The display service includes the HP refresh and capacity check.
80:9AA6   8   8   LDA $1F30
80:9AA9   8   8   CMP #$80
80:9AAB   8   8   BNE $80:9AB4      ; Only exact $80 at $1F30 takes the clear path.
80:9AAD   8   8   STZ $1F30         ; Clear the pending value.
80:9AB0   8   8   LDA #$0F
80:9AB2   8   8   STA $B3           ; Set $B3 to $0F.
80:9AB4   8   8   LDA $1F30
80:9AB7   8   8   BEQ $80:9AC2      ; Zero now continues directly to the HP test.
80:9AB9   8   8   LDA #$80
80:9ABB   8   8   STA $1F30         ; Other nonzero values arm the $80 case for the next pass.
80:9ABE   8   8   LDA #$0E
80:9AC0   8   8   STA $B3           ; Set $B3 to $0E.
80:9AC2   8   8   LDA $0BCF         ; Check the raw HP byte, unlike heart contact which masks off bit 7.
80:9AC5   8   8   BNE $80:9AE2      ; Any nonzero byte continues elsewhere.
80:9AC7   8   8   LDA #$06
80:9AC9   8   8   STA $D3           ; Select the death-wait phase. Do not spend a life yet.
80:9ACB   8   8   REP #$20
80:9ACD  16   8   STZ $0BDE         ; Clear three consecutive words at $0BDE, $0BE0 and $0BE2.
80:9AD0  16   8   STZ $0BE0
80:9AD3  16   8   STZ $0BE2
80:9AD6  16   8   LDA $70000D
80:9ADA  16   8   INC A
80:9ADB  16   8   STA $70000D       ; Increment the 16-bit value at $70:000D once on this path. Its wider meaning is not inferred.
80:9ADF  16   8   SEP #$20          ; Return to byte A.
80:9AE1   8   8   RTS
```

### 80:D585

Display service establishes widths for HP processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP               ; Preserve incoming status and bank.
80:D586   8   8   PHB
80:D587   8   8   SEP #$20          ; Select M8.
80:D589   8   8   REP #$10          ; Select X16 for the indexed display path.
80:D58B   8  16   JSR $D7E4         ; Call the HP subdispatcher before the remaining display services.
```

### 80:D7E4

HP display dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D7E4   8  16   LDA #$00
80:D7E6   8  16   XBA               ; Move zero into the hidden high accumulator byte.
80:D7E7   8  16   LDA $1F11         ; Read the low-byte phase.
80:D7EA   8  16   TAX               ; Transfer the zero-extended value into 16-bit X.
80:D7EB   8  16   JMP ($D7EE,X)     ; Use the byte offset in a bank-$80 table.
```

### 80:D7F6

HP initialization, before building display records.

```asm
; Source    M   X   Instruction       Interpretation
80:D7F6   8  16   LDA #$02
80:D7F8   8  16   STA $1F11         ; Select phase 2 for the ongoing HP update.
80:D7FB   8  16   LDA #$10
80:D7FD   8  16   STA $E4           ; Initialize the first display scratch byte.
80:D7FF   8  16   LDA #$04
80:D801   8  16   STA $E5           ; Initialize the second display scratch byte.
80:D803   8  16   LDA #$80
80:D805   8  16   TSB $0BCF         ; Force the pending refresh bit.
```

### 80:D842

Active HP refresh gate.

```asm
; Source    M   X   Instruction       Interpretation
80:D842   8  16   LDA #$10
80:D844   8  16   STA $E4           ; Reset $E4 and $E5 for the active pass.
80:D846   8  16   LDA #$04
80:D848   8  16   STA $E5
80:D84A   8  16   LDA $0BCF
80:D84D   8  16   BMI $80:D852      ; Only a set HP bit 7 requires rebuilding the gauge.
80:D84F   8  16   JMP $D902         ; Skip the calculation otherwise.
```

### 80:D852

Limit a flagged HP value to the current capacity.

```asm
; Source    M   X   Instruction       Interpretation
80:D852   8  16   AND #$7F          ; Remove bit 7 for the unsigned comparison.
80:D854   8  16   CMP $1F9A
80:D857   8  16   BCC $80:D85F      ; A lower value bypasses the capacity store.
80:D859   8  16   LDA $1F9A
80:D85C   8  16   STA $0BCF         ; Equal or larger values write the current capacity back to HP. The preload value $A0 therefore becomes capacity for the usual 16 to 32 range.
80:D85F   8  16   STA $00           ; Retain the chosen number of HP for the display loop.
80:D861   8  16   LDA #$40
80:D863   8  16   STA $01
80:D865   8  16   LDX #$0004
80:D868   8  16   LDA $00
80:D86A   8  16   BEQ $80:D8A0      ; Zero jumps straight to the flag clear. The $80 lethal result thus becomes zero before the raw gameplay check.
```

### 80:D8A0

Commit the HP refresh.

```asm
; Source    M   X   Instruction       Interpretation
80:D8A0   8  16   LDA #$80
80:D8A2   8  16   TRB $0BCF         ; Clear bit 7 in memory without changing the lower seven bits.
80:D8A5   8  16   LDA $1F9A
80:D8A8   8  16   SEC
80:D8A9   8  16   SBC $0BCF         ; Compute capacity minus current HP.
80:D8AC   8  16   STA $00           ; Save the missing amount for the following gauge work.
```

### 81:829C

Player state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Read +$02 in the player direct page rooted at $0BA8.
81:829E   8   8   JMP ($82A1,X)     ; Player state $0C selects the death controller via $81:82AD.
```

### 81:8A45

Player death substates.

```asm
; Source    M   X   Instruction       Interpretation
81:8A45   8   8   LDX $03           ; Read the substate at player +$03.
81:8A47   8   8   JMP ($8A4A,X)     ; Use four bank-$81 words indexed by 0, 2, 4 or 6.
```

### 81:8A52

Initialize the first death interval.

```asm
; Source    M   X   Instruction       Interpretation
81:8A52   8   8   LDA #$02
81:8A54   8   8   STA $03           ; Advance to substate 2.
81:8A56   8   8   REP #$20
81:8A58  16   8   LDA #$0101
81:8A5B  16   8   STA $1F13         ; Three word stores of $0101 set each byte in $1F13 through $1F18 to one.
81:8A5E  16   8   STA $1F15
81:8A61  16   8   STA $1F17
81:8A64  16   8   LDA #$A597
81:8A67  16   8   STA $31           ; Store $A597 in the player word at +$31.
81:8A69  16   8   SEP #$20
81:8A6B   8   8   STA $1F19         ; After SEP, store the low byte $97 to $1F19.
81:8A6E   8   8   JSR $9E85         ; Run the first player cleanup helper.
81:8A71   8   8   STZ $6B           ; Clear +$6B and +$58.
81:8A73   8   8   STZ $58
81:8A75   8   8   LDA #$1E
81:8A77   8   8   STA $8B           ; Initialize the countdown to 30 player dispatches.
81:8A79   8   8   STA $64           ; Mirror 30 into +$64.
81:8A7B   8   8   JSR $9E0E         ; Run the next player cleanup helper.
81:8A7E   8   8   JSR $9588         ; Call the player setup routine before selecting animation.
81:8A81   8   8   LDA #$44
81:8A83   8   8   JSL $848F07       ; Select the death animation.
81:8A87   8   8   RTS
```

### 81:8A88

First countdown and switch to the long wait.

```asm
; Source    M   X   Instruction       Interpretation
81:8A88   8   8   LDA $8B
81:8A8A   8   8   CMP #$02
81:8A8C   8   8   BNE $81:8A92      ; Only a pre-decrement value of two changes the flags.
81:8A8E   8   8   LDA #$0E
81:8A90   8   8   TRB $11           ; Clear bits 1 through 3 of player +$11.
81:8A92   8   8   DEC $8B           ; Consume one first-interval update.
81:8A94   8   8   BNE $81:8A87      ; Until zero, use the preceding RTS without initializing effects.
81:8A96   8   8   LDA #$04
81:8A98   8   8   STA $03           ; Switch to substate 4.
81:8A9A   8   8   LDA #$0A
81:8A9C   8   8   JSL $8088CD       ; Send the transition request through the shared command producer.
81:8AA0   8   8   STZ $19           ; Clear player +$19 and +$0E.
81:8AA2   8   8   STZ $0E
81:8AA4   8   8   STZ $0C38         ; Clear the bytes at $0C38, $0C58 and $0C78.
81:8AA7   8   8   STZ $0C58
81:8AAA   8   8   STZ $0C78
81:8AAD   8   8   STZ $1F13         ; Clear all seven bytes through $1F19 before the long wait.
81:8AB0   8   8   STZ $1F14
81:8AB3   8   8   STZ $1F15
81:8AB6   8   8   STZ $1F16
81:8AB9   8   8   STZ $1F17
81:8ABC   8   8   STZ $1F18
81:8ABF   8   8   STZ $1F19
81:8AC2   8   8   LDA #$3C
81:8AC4   8   8   STA $4F           ; The secondary counter begins at 60.
81:8AC6   8   8   LDA #$A0
81:8AC8   8   8   STA $8B           ; The completion countdown begins at 160.
81:8ACA   8   8   LDY #$04
81:8ACC   8   8   JSL $808A7B       ; Run the helper with Y equal to four.
81:8AD0   8   8   STZ $0000         ; The first allocation pass uses subtype base zero.
```

### 81:8AD3

Effect allocation helper shared by the initial and repeated passes.

```asm
; Source    M   X   Instruction       Interpretation
81:8AD3   8   8   REP #$10          ; Widen indexes before allocation. The first invocation falls through, later ones arrive via JSR.
81:8AD5   8  16   LDY #$0007        ; Y counts from seven down to zero.
81:8AD8   8  16   JSL $8282D3       ; Request an effect slot.
81:8ADC   8  16   BNE $81:8AFF      ; Failure ends this pass immediately. Earlier allocations remain.
81:8ADE   8  16   INC $0000,X       ; Increment the occupied byte.
81:8AE1   8  16   LDA #$0E
81:8AE3   8  16   STA $000A,X       ; Use effect ID $0E.
81:8AE6   8  16   TYA
81:8AE7   8  16   CLC
81:8AE8   8  16   ADC $0000
81:8AEB   8  16   STA $000B,X       ; Subtype equals the low byte of Y plus the current base.
81:8AEE   8  16   REP #$20
81:8AF0  16  16   LDA $05
81:8AF2  16  16   STA $0005,X       ; Copy integer player X to the effect.
81:8AF5  16  16   LDA $08
81:8AF7  16  16   STA $0008,X       ; Copy integer player Y.
81:8AFA  16  16   SEP #$20
81:8AFC   8  16   DEY
81:8AFD   8  16   BPL $81:8AD8      ; Repeat while Y remains nonnegative.
81:8AFF   8  16   SEP #$10          ; Return to byte indexes.
81:8B01   8   8   RTS
```

### 81:8B02

Second countdown signals completion once.

```asm
; Source    M   X   Instruction       Interpretation
81:8B02   8   8   DEC $4F
81:8B04   8   8   BNE $81:8B0D      ; Skip the secondary service until its countdown reaches zero.
81:8B06   8   8   LDA #$03
81:8B08   8   8   STA $4F           ; After the first 60 updates reload three each time.
81:8B0A   8   8   JSR $9C85         ; Run the periodic player helper.
81:8B0D   8   8   LDA $8B
81:8B0F   8   8   CMP #$01
81:8B11   8   8   BCC $81:8B1F      ; Skip repeat allocation for zero.
81:8B13   8   8   AND #$1F
81:8B15   8   8   BNE $81:8B1F      ; Only multiples of 32 before the decrement request another pass.
81:8B17   8   8   LDA #$08
81:8B19   8   8   STA $0000         ; Set the subtype base to eight.
81:8B1C   8   8   JSR $8AD3         ; Call the same allocation loop at counter values 160, 128, 96, 64 and 32.
81:8B1F   8   8   DEC $8B           ; Decrement the main counter irrespective of allocation success.
81:8B21   8   8   BNE $81:8B30      ; Return until the last update.
81:8B23   8   8   LDA #$06
81:8B25   8   8   STA $03           ; Enter the terminal substate whose table entry goes straight to RTS.
81:8B27   8   8   INC $1F0B         ; Increment the completion byte the major gameplay loop is polling.
81:8B2A   8   8   STZ $1F0E         ; Clear $1F0E and $1F0F.
81:8B2D   8   8   STZ $1F0F
81:8B30   8   8   RTS
```

### 80:9B39

Wait for player completion and consume one spare life if available.

```asm
; Source    M   X   Instruction       Interpretation
80:9B39   8   8   INC $0B9C         ; Increment the local gameplay clock.
80:9B3C   8   8   JSR $D203         ; Dispatch the actors before the completion poll.
80:9B3F   8   8   JSR $DC4C         ; Call the shared world update.
80:9B42   8   8   JSR $D585         ; Run the common display service.
80:9B45   8   8   LDA $1F0B
80:9B48   8   8   BEQ $80:9B85      ; Zero exits through $9B85 without testing or modifying the spare count.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873         ; Call the first transition helper with Y equal to four.
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B         ; Call the next transition helper before reading lives.
80:9B54   8   8   LDA $1F80
80:9B57   8   8   BEQ $80:9B7D      ; Zero spare lives selects the game-over route directly. A count of one still allows a retry.
80:9B59   8   8   DEC $1F80         ; Decrement one byte. The adjacent checkpoint at $1F81 is untouched.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Return to major state 4.
80:9B60   8   8   STZ $D3           ; Set phase zero to run checkpoint preload.
80:9B62   8   8   STZ $D4           ; Set the preload substate to zero as well.
80:9B64   8   8   JSR $8995         ; Begin reset services.
80:9B67   8   8   LDX #$00
80:9B69   8   8   JSR $8B90         ; Reset pass with X zero.
80:9B6C   8   8   LDX #$01
80:9B6E   8   8   JSR $8B90         ; Repeat with X one.
80:9B71   8   8   JSR $891B         ; Invoke the reset service before clearing actors.
80:9B74   8   8   JSR $DB55         ; Clear transient RAM, stopping below lives and progress.
80:9B77   8   8   JSR $8BCB         ; Invoke the next reset helper.
80:9B7A   8   8   JMP $8A45         ; Tail-call the final helper. The next major dispatch uses the new phase.
```

### 80:9B7D

Exhausted lives or incomplete wait return.

```asm
; Source    M   X   Instruction       Interpretation
80:9B7D   8   8   LDA #$0A
80:9B7F   8   8   STA $D2           ; When the original count was zero, select major state $0A without decrementing.
80:9B81   8   8   STZ $D3           ; Clear the subordinate phase and substate.
80:9B83   8   8   STZ $D4
80:9B85   8   8   RTS               ; The incomplete wait also targets this RTS, bypassing all preceding stores.
```

### 80:DB55

Bounded transient clear shared by both outcomes.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB
80:DB56   8   8   PHP
80:DB57   8   8   SEP #$30
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB               ; Install DBR zero for absolute indexed stores.
80:DB5D   8   8   REP #$30          ; Use 16-bit stores and counters.
80:DB5F  16  16   LDX #$0BA8        ; Start at the player record.
80:DB62  16  16   LDY #$09D1        ; Clear $09D1 words.
80:DB65  16  16   STZ $0000,X       ; Store two zero bytes and advance X twice.
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65      ; The final word is $1F48..49. The completion byte is cleared, while $1F80, $1F81, $1F9A and $1F9C lie outside this span.
80:DB6D  16  16   PLP               ; Restore saved byte widths on the sampled calls.
```

### 80:DB6E

Finish the transient clear.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB               ; Restore the caller data bank.
80:DB6F   8   8   RTS
```

### 80:9989

Retry re-enters preload with $D4 zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; Nonzero $D4 skips the one-time setup below.
80:998D   8   8   INC $D4           ; Mark this setup as started.
80:998F   8   8   LDX #$00
80:9991   8   8   JSR $8B90         ; Run the setup pass for X zero.
80:9994   8   8   LDX #$01
80:9996   8   8   JSR $8B90         ; Repeat for X one.
80:9999   8   8   LDY #$20
80:999B   8   8   JSR $B301         ; Request setup resources.
80:999E   8   8   JSR $8A45         ; Run the common transition helper.
80:99A1   8   8   JSR $8100         ; Call the frame service.
80:99A4   8   8   LDA #$00
80:99A6   8   8   STA $7F8400       ; Clear the byte at $7F:8400.
80:99AA   8   8   LDY #$2A
80:99AC   8   8   JSR $B301         ; Request the next setup resources.
80:99AF   8   8   LDA $1F82
80:99B2   8   8   BNE $80:99B7      ; A retained $1F82 skips only the optional clear.
80:99B4   8   8   JSR $DB70         ; Run the optional clear on the first pass.
80:99B7   8   8   JSR $9DB4         ; Both branches call the checkpoint loader.
80:99BA   8   8   LDA #$01
80:99BC   8   8   STA $1F82         ; Remember that the preload has run.
```

### 80:9DB4

Checkpoint load resets the death signal and requests full HP.

```asm
; Source    M   X   Instruction       Interpretation
80:9DB4   8   8   REP #$10
80:9DB6   8  16   STZ $0BA1         ; Clear the transition byte.
80:9DB9   8  16   JSR $E6A4         ; Resolve the stage and retained checkpoint using 16-bit X.
80:9DBC   8  16   LDA $A780,X       ; Read the first three resource bytes relative to $A780 using the resolved X.
80:9DBF   8  16   STA $1F08         ; Store the first selector.
80:9DC2   8  16   LDA $A781,X
80:9DC5   8  16   STA $1F09         ; Store the second selector.
80:9DC8   8  16   LDA $A782,X
80:9DCB   8  16   STA $1F0A         ; Store the third selector.
80:9DCE   8  16   SEP #$10
80:9DD0   8   8   STZ $1F0B         ; Reset the completion byte explicitly.
80:9DD3   8   8   LDA #$04
80:9DD5   8   8   STA $1F12         ; Initialize $1F12 to four.
80:9DD8   8   8   STZ $1F11         ; Reset the HP display phase.
80:9DDB   8   8   LDA #$A0
80:9DDD   8   8   STA $0BCF         ; Write $A0, meaning 32 and a pending refresh. This does not alter permanent capacity.
80:9DE0   8   8   STZ $1F0E         ; Clear $1F0E and $1F0F.
80:9DE3   8   8   STZ $1F0F
```

### 80:E6A4

Resolve the retained checkpoint through two relative offsets.

```asm
; Source    M   X   Instruction       Interpretation
80:E6A4   8  16   REP #$20
80:E6A6  16  16   LDA $1F81         ; Fetch the checkpoint selector and discard the adjacent byte.
80:E6A9  16  16   AND #$00FF
80:E6AC  16  16   ASL A
80:E6AD  16  16   STA $0000         ; Save twice its value in scratch.
80:E6B0  16  16   LDA $1F7A         ; Read the stage byte with the same mask.
80:E6B3  16  16   AND #$00FF
80:E6B6  16  16   ASL A
80:E6B7  16  16   TAX
80:E6B8  16  16   LDA $A780,X       ; Index the stage directory in the expected bank $86 by twice the stage.
80:E6BB  16  16   CLC
80:E6BC  16  16   ADC $0000         ; Add twice the checkpoint selector.
80:E6BF  16  16   TAX
80:E6C0  16  16   LDA $A780,X       ; Fetch the relative record offset from the second-level list.
80:E6C3  16  16   TAX               ; Return the displacement in X, not an absolute bus address.
80:E6C4  16  16   SEP #$20          ; Restore byte A, leaving X wide.
80:E6C6   8  16   RTS
```

### 80:9D6A

Game-over route resets the stock only after the modal call returns.

```asm
; Source    M   X   Instruction       Interpretation
80:9D6A   8   8   JSR $8995         ; Begin the transition for major state $0A.
80:9D6D   8   8   STZ $0BA1         ; Clear the transition byte.
80:9D70   8   8   STZ $1F82         ; Clear the preload latch, unlike the spare-life route.
80:9D73   8   8   LDA #$17
80:9D75   8   8   STA $00C0         ; Write $17 to $00C0.
80:9D78   8   8   JSR $891B         ; Call the common reset service.
80:9D7B   8   8   JSR $8BCB         ; Call the second reset helper.
80:9D7E   8   8   LDX #$10
80:9D80   8   8   LDY #$00
80:9D82   8   8   JSL $828000       ; Invoke bank-$82 setup with X equal to $10 and Y zero.
80:9D86   8   8   LDY #$12
80:9D88   8   8   JSL $828011       ; Invoke the next setup service with Y equal to $12.
80:9D8C   8   8   JSR $8100         ; Run the frame service.
80:9D8F   8   8   LDX #$00
80:9D91   8   8   JSR $8B90         ; Run the setup pass for X zero.
80:9D94   8   8   LDX #$01
80:9D96   8   8   JSR $8B90         ; Repeat with X one.
80:9D99   8   8   JSR $891B         ; Invoke the shared reset service.
80:9D9C   8   8   JSR $DB55         ; Clear the same transient range as a retry.
80:9D9F   8   8   JSR $8BCB         ; Continue the reset sequence.
80:9DA2   8   8   JSR $8A45         ; This is a short call, allowing additional work afterward.
80:9DA5   8   8   JSR $EFD4         ; Call the modal state loop rooted at direct page $1E48 before replenishing lives.
80:9DA8   8   8   LDA #$02
80:9DAA   8   8   STA $1F80         ; Restore two spare lives only after the call has returned.
80:9DAD   8   8   STZ $D2           ; Reset major state to zero.
80:9DAF   8   8   STZ $D3           ; Clear phase and substate. No direct capacity or collected-heart store occurs here.
80:9DB1   8   8   STZ $D4
80:9DB3   8   8   RTS
```

### 80:EFD4

Modal controller entry used on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
80:EFD4   8   8   PHP               ; Preserve the caller status and direct page.
80:EFD5   8   8   PHD
80:EFD6   8   8   SEP #$30          ; Each modal pass forces byte widths.
80:EFD8   8   8   PEA $1E48
80:EFDB   8   8   PLD               ; Use the local state at $1E48.
80:EFDC   8   8   LDX $01
80:EFDE   8   8   JSR ($F006,X)     ; Dispatch through the program-bank table indexed by local +$01.
80:EFE1   8   8   LDA $00
80:EFE3   8   8   BEQ $80:EFF9      ; A zero local +$00 selects the return path. The individual menu states are outside this review.
```

### 80:EFE5

Continue modal processing while the local active byte remains set.

```asm
; Source    M   X   Instruction       Interpretation
80:EFE5   8   8   PEA $0000
80:EFE8   8   8   PLD               ; Switch to direct page zero for shared services.
80:EFE9   8   8   JSL $87813B       ; Invoke the first modal service.
80:EFED   8   8   JSL $878000       ; Invoke the second modal service.
80:EFF1   8   8   JSR $D585         ; Call the display service.
80:EFF4   8   8   JSR $8100         ; Run the frame service.
80:EFF7   8   8   BRA $80:EFD6      ; Re-enter modal dispatch without re-saving caller status or direct page.
```

### 80:EFF9

Modal return path.

```asm
; Source    M   X   Instruction       Interpretation
80:EFF9   8   8   PEA $0000
80:EFFC   8   8   PLD               ; Use page zero for the common services.
80:EFFD   8   8   JSR $D585         ; Run the display service.
80:F000   8   8   JSR $8100         ; Run the frame service.
80:F003   8   8   PLD               ; Restore the original direct page.
80:F004   8   8   PLP               ; Restore the saved caller status.
```

### 80:F005

Return to the spare-life reset.

```asm
; Source    M   X   Instruction       Interpretation
80:F005   8   8   RTS               ; Short return to the instruction that loads two.
```

### 81:E48F

Extra-life pickup saturation.

```asm
; Source    M   X   Instruction       Interpretation
81:E48F   8   8   LDA #$09
81:E491   8   8   CMP $1F80         ; Compare nine against the stock as an unsigned byte.
81:E494   8   8   BEQ $81:E4A6      ; At nine skip the increment but still retire the pickup.
81:E496   8   8   BCS $81:E49D      ; With equality excluded, carry set means the stock is below nine.
81:E498   8   8   STA $1F80         ; Repair a value above nine by clamping to nine.
81:E49B   8   8   BRA $81:E4A6      ; Join the common retirement path.
```

### 81:E49D

Grant one spare life and finish the pickup.

```asm
; Source    M   X   Instruction       Interpretation
81:E49D   8   8   LDA #$28
81:E49F   8   8   JSL $8088CD       ; Only the grant route issues this command.
81:E4A3   8   8   INC $1F80         ; Increment the stock once.
81:E4A6   8   8   LDA #$04
81:E4A8   8   8   STA $01           ; Select item routine 4 even for a pickup at the cap.
81:E4AA   8   8   RTS
```

### 81:E982

Heart item routine dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:E982   8   8   LDX $01           ; Read the small-object routine as a byte offset.
81:E984   8   8   JMP ($E987,X)     ; Three program-bank words select initialization, active processing or release.
```

### 81:E98D

Suppress an already collected heart.

```asm
; Source    M   X   Instruction       Interpretation
81:E98D   8   8   LDA $0B           ; Read the item mask, not a shift count.
81:E98F   8   8   BIT $1F9C         ; Test whether any supplied bit is already present.
81:E992   8   8   BEQ $81:E998      ; No overlap allows normal initialization at $E998.
81:E994   8   8   JML $828398       ; Otherwise transfer directly to the release service.
```

### 81:E9D1

Active heart gate.

```asm
; Source    M   X   Instruction       Interpretation
81:E9D1   8   8   JSL $82806E       ; Call the shared object admission check.
81:E9D5   8   8   BCC $81:E9DB      ; Carry clear admits phase dispatch.
81:E9D7   8   8   JML $828387       ; The other path transfers to the shared object service.
```

### 81:E9DB

Heart item phase table.

```asm
; Source    M   X   Instruction       Interpretation
81:E9DB   8   8   LDX $02           ; Read the phase offset.
81:E9DD   8   8   JMP ($E9E0,X)     ; The fourth word at offset 6 selects the acquisition subdispatcher.
```

### 81:EA9D

One contact path into acquisition.

```asm
; Source    M   X   Instruction       Interpretation
81:EA9D   8   8   JSL $8280B4       ; Invoke the object service before checking the player.
81:EAA1   8   8   LDA $0BCF
81:EAA4   8   8   AND #$7F
81:EAA6   8   8   BEQ $81:EAC1      ; Zero low-seven HP skips contact.
81:EAA8   8   8   REP #$10
81:EAAA   8  16   LDX #$0BA8        ; Use the player record at $0BA8 as the comparison target.
81:EAAD   8  16   JSL $849C0E       ; Check overlap with 16-bit X.
81:EAB1   8  16   SEP #$10
81:EAB3   8   8   BCC $81:EAC1      ; Carry clear continues without acquisition.
81:EAB5   8   8   LDA #$06
81:EAB7   8   8   STA $02           ; Select item phase 6 on contact.
81:EAB9   8   8   STZ $03           ; Initialize the acquisition substate.
81:EABB   8   8   STA $1F3B         ; Publish phase 6 in the shared byte.
81:EABE   8   8   JMP $EAC6         ; Process the first acquisition substate immediately.
```

### 81:EAC6

Heart acquisition dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:EAC6   8   8   LDX $03           ; Use the local byte substate.
81:EAC8   8   8   JMP ($EACB,X)     ; Four bank-$81 entries handle start, wait, reward and restoration.
```

### 81:EAD3

Mark collection before checking capacity.

```asm
; Source    M   X   Instruction       Interpretation
81:EAD3   8   8   LDA $0BCF
81:EAD6   8   8   AND #$7F
81:EAD8   8   8   BEQ $81:EAE6      ; Zero low-seven HP skips the mask write and goes to retirement.
81:EADA   8   8   LDA $0B
81:EADC   8   8   TSB $1F9C         ; Set every bit of the item mask in the collected-heart byte before checking capacity.
81:EADF   8   8   LDA $1F9A
81:EAE2   8   8   CMP #$20
81:EAE4   8   8   BCC $81:EAEB      ; Only capacity below 32 starts the timed sequence.
81:EAE6   8   8   LDA #$04
81:EAE8   8   8   STA $01           ; Select routine 4. At full capacity a living player has already set the collection bit.
81:EAEA   8   8   RTL
```

### 81:EAEB

Hold dispatchers and start the 80-update wait.

```asm
; Source    M   X   Instruction       Interpretation
81:EAEB   8   8   LDA #$02
81:EAED   8   8   STA $03           ; Select wait substate 2.
81:EAEF   8   8   LDA #$01
81:EAF1   8   8   STA $1F13         ; The next six byte stores put one in each hold through $1F18.
81:EAF4   8   8   STA $1F14
81:EAF7   8   8   STA $1F15
81:EAFA   8   8   STA $1F16
81:EAFD   8   8   STA $1F17
81:EB00   8   8   STA $1F18
81:EB03   8   8   STA $0BB6         ; Also set player +$0E to one.
81:EB06   8   8   LDA #$80
81:EB08   8   8   TSB $00           ; Set item status bit 7 for acquisition.
81:EB0A   8   8   LDA #$04
81:EB0C   8   8   STA $26           ; Seed a four-update interval before the first HP grant.
81:EB0E   8   8   JSL $849F85       ; Save player state and select the holding state.
81:EB12   8   8   LDA #$50
81:EB14   8   8   STA $27           ; Store 80 in the dual-purpose counter.
81:EB16   8   8   LDA #$29
81:EB18   8   8   JSL $8088CD       ; Queue the acquisition request.
81:EB1C   8   8   RTL
```

### 81:EB1D

Change the wait counter into a two-point budget.

```asm
; Source    M   X   Instruction       Interpretation
81:EB1D   8   8   DEC $27
81:EB1F   8   8   BNE $81:EB29      ; Return while the initial countdown is nonzero.
81:EB21   8   8   LDA #$04
81:EB23   8   8   STA $03           ; Select the reward loop.
81:EB25   8   8   LDA #$02
81:EB27   8   8   STA $27           ; Reuse +$27 for two remaining points. No HP changes on this transition.
81:EB29   8   8   RTL
```

### 81:EB2A

Award at most two capacity and HP increments.

```asm
; Source    M   X   Instruction       Interpretation
81:EB2A   8   8   LDA $0BCF
81:EB2D   8   8   AND #$7F
81:EB2F   8   8   BEQ $81:EB5C      ; Zero low-seven HP selects restoration without another increment.
81:EB31   8   8   DEC $26
81:EB33   8   8   BNE $81:EB60      ; No award before the fourth decrement.
81:EB35   8   8   LDA #$04
81:EB37   8   8   STA $26           ; Reset the interval to four.
81:EB39   8   8   LDA $1F9A
81:EB3C   8   8   INC A             ; Increment the capacity candidate in A.
81:EB3D   8   8   CMP #$20
81:EB3F   8   8   BCC $81:EB47      ; Below 32 keep the candidate and current substate.
81:EB41   8   8   LDA #$06
81:EB43   8   8   STA $03           ; Reaching 32 schedules restoration even if a second point remains.
81:EB45   8   8   LDA #$20
81:EB47   8   8   STA $1F9A         ; Commit the candidate or the cap of 32.
81:EB4A   8   8   INC $0BCF         ; Increase current HP separately by one.
81:EB4D   8   8   LDA #$80
81:EB4F   8   8   TSB $0BCF         ; Request an HP refresh by setting bit 7.
81:EB52   8   8   LDA #$0C
81:EB54   8   8   JSL $8088CD       ; Issue the recovery request only after both writes.
81:EB58   8   8   DEC $27           ; Consume one remaining point.
81:EB5A   8   8   BNE $81:EB60      ; A point left does not undo an earlier cap-forced transition.
81:EB5C   8   8   LDA #$06
81:EB5E   8   8   STA $03           ; Select restoration on exhaustion or zero health.
81:EB60   8   8   BRA $81:EB89      ; Continue to the common per-update status toggle.
```

### 81:EB62

Restore the held controllers on the following update.

```asm
; Source    M   X   Instruction       Interpretation
81:EB62   8   8   STZ $1F13         ; Release the six holds through $1F18.
81:EB65   8   8   STZ $1F14
81:EB68   8   8   STZ $1F15
81:EB6B   8   8   STZ $1F16
81:EB6E   8   8   STZ $1F17
81:EB71   8   8   STZ $1F18
81:EB74   8   8   LDA #$04
81:EB76   8   8   STA $01           ; Retire the item on a later routine dispatch.
81:EB78   8   8   LDA #$80
81:EB7A   8   8   TRB $00           ; Clear bit 7 of the item status.
81:EB7C   8   8   JSL $849FAD       ; Restore saved player state through the shared helper.
81:EB80   8   8   BRA $81:EB9A      ; Branch to the status reset rather than toggling again.
```

### 81:EB82

Heart retirement.

```asm
; Source    M   X   Instruction       Interpretation
81:EB82   8   8   STZ $1F3B         ; Clear the shared acquisition phase byte.
81:EB85   8   8   JML $828398       ; Tail-call item release.
```

### 81:EB89

Per-update status toggle during rewards.

```asm
; Source    M   X   Instruction       Interpretation
81:EB89   8   8   LDX #$18          ; Seven offsets from $18 down to zero, step minus four.
81:EB8B   8   8   LDA $0703,X
81:EB8E   8   8   EOR #$04          ; Invert bit 2.
81:EB90   8   8   STA $0703,X       ; Write back only the selected byte.
81:EB93   8   8   DEX
81:EB94   8   8   DEX
81:EB95   8   8   DEX
81:EB96   8   8   DEX
81:EB97   8   8   BPL $81:EB8B      ; Continue while the signed index is nonnegative.
81:EB99   8   8   RTL
```

### 81:EB9A

Status reset after restoration.

```asm
; Source    M   X   Instruction       Interpretation
81:EB9A   8   8   LDX #$18
81:EB9C   8   8   LDA #$34
81:EB9E   8   8   STA $0703,X       ; Write $34 to each of the same seven addresses.
81:EBA1   8   8   DEX
81:EBA2   8   8   DEX
81:EBA3   8   8   DEX
81:EBA4   8   8   DEX
81:EBA5   8   8   BPL $81:EB9C      ; Repeat in descending steps of four.
81:EBA7   8   8   RTL
```

### 84:9F85

Player-state save used by the heart.

```asm
; Source    M   X   Instruction       Interpretation
84:9F85   8   8   LDA $0BAA
84:9F88   8   8   CMP #$18
84:9F8A   8   8   BEQ $84:9FAC      ; Already in state $18 returns without overwriting the saved state.
84:9F8C   8   8   STA $0C12         ; Save the prior player state.
84:9F8F   8   8   STA $0C16         ; Copy it into the second state byte.
84:9F92   8   8   LDA #$18
84:9F94   8   8   STA $0BAA         ; Select state $18. The remainder of the helper is outside the reward path reviewed here.
```

### 84:9FAD

Restore the previous player state.

```asm
; Source    M   X   Instruction       Interpretation
84:9FAD   8   8   LDA $0C12
84:9FB0   8   8   STA $0BAA         ; Write the saved state back to player +$02.
84:9FB3   8   8   STZ $0C16         ; Clear the second saved byte.
84:9FB6   8   8   JSL $849086       ; Advance the shared RNG before subsequent checks outside this review.
```

## Sources

- `docs/parity/x1-intro/checkpoint-restart.md`
- `docs/parity/x1-intro/password-screen.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/iceless/heart-fix/README.md`
- `XSharp/Engine/NativeX1HeartTank.cs`
- `XSharp.Tests/X1HeartTankTimingTests.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/Consts.cs`

## Open questions

- Static USA 1.0 analysis only. The checkpoint note also describes USA Rev 1, whose completion write and lives test are at $81:8B31 and $80:9B3E. Those are not the addresses decoded here. No death or game-over replay was performed.
- The display and damage blocks demonstrate one path through flagged HP. Other damage sources, skipped display phases and scheduling during unusual interruptions were not traced. The death intervals count eligible player dispatches, not verified wall-clock frames.
- The modal controller uses direct page $1E48. Its internal choices, visible screens and player inputs were not decoded. The observed reset does not by itself establish every persistent field after the modal call.
- The default XSharp GameManager.OnPlayerDeath attempts a decrement immediately. Player.Lives rejects values below zero, and LevelTestGameManager overrides the callback with an empty body. Those methods alone do not reproduce the native delayed stock decision and zero-life transition. Custom campaign handling was not evaluated.
- The XSharp strict heart timing tests cover the normal 84/88/89 sequence and the capacity limit. They do not alone demonstrate item-mask persistence at full capacity, death during a held pickup or all actor dispatch orderings.
