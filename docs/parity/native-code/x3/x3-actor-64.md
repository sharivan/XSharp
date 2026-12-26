# X3 — Two actor roles and a paired 32-step path

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. No direct type 3 ID $64 placements occur in the decoded stage records. Two separate creators use $02:D8A7. The bank $80 bridge selects a controller that separates roles by +$0B. With parameter zero and the player and status gates satisfied, the body and a small record follow 32 opposite pairs around ($0A8E,$0673) at successively smaller scales. The first position is written in the allocation update. Four passes use divisors 2, 4, 8 and 16, then the main role centers and waits for further signals. XSharp should preserve per-axis arithmetic shifts and the last timer test before decrement. The alternate role counts qualifying status bits and releases after four. The separate type 1 selector $30 has parameter-four placements at stage $0D index 19 ($0780,$06C0).

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$00 | 1 | Active byte. Both creators increment it only after a successful search. | `80:DCC8`, `03:C15C`, `03:B8E3` |
| Body direct page | +$01 | 1 | Zero selects initialization. Nonzero selects normal action dispatch. | `3F:ECA2`, `3F:ECA6` |
| Body direct page | +$02 | 1 | Even byte offset into fourteen words. Both alternative word stores also clear +$03. | `3F:ECA8`, `3F:ECE7`, `3F:ED12`, `3F:EE1A`, `3F:EE21`, `3F:EE71` |
| Body direct page | +$0A | 1 | Selector $64 for the $FA2F table. | `80:DD20`, `03:C161`, `03:B8E8` |
| Body direct page | +$0B | 1 | Role. Zero enters the staged sequence, any other value selects the four-event variant. | `3F:ECAA`, `03:C164`, `03:B8EB` |
| Body direct page | +$05 | 2 | Integer X, seeded by the creator and written by the sample and tracking routines. | `03:C16C`, `03:B8FB`, `3F:EF9B`, `3F:EE56` |
| Body direct page | +$08 | 2 | Integer Y. The tracking branch applies a negative eight-pixel displacement. | `03:C172`, `03:B901`, `3F:EFB7`, `3F:EE5F` |
| Body direct page | +$0F | 1 | Bit 7 permits one count of the alternate sequence. The code tests a level each call. | `3F:EF0A` |
| Body direct page | +$11 | 1 | Main role sets bit 6 and forwards this byte to its peer. The alternate role toggles bit 6, adding bit 7 on its second qualifying update. | `3F:ECBA`, `3F:EF54`, `3F:EF1F`, `3F:EF2C` |
| Body direct page | +$34 | 1 | Delays 90, 60, 90, 180 and 240 in the main role. The last delay signals on the following update. The alternate role counts four qualified events. | `3F:ECF5`, `3F:ED60`, `3F:EDB9`, `3F:EDEF`, `3F:EE7D`, `3F:EE97`, `3F:EEC5`, `3F:EF0E` |
| Body direct page | +$35 | 1 | Sample number masked to 0..31. The second slot receives a phase offset of sixteen. | `3F:ED6C`, `3F:EDA3`, `3F:ED82` |
| Body direct page | +$38 | 2 | Low WRAM address of the small effect. The paired phase clears both bytes at its end. | `3F:EF60`, `3F:ED7A`, `3F:ED8B`, `3F:EDAF`, `3F:EDB1` |
| Body direct page | +$3A | 1 | Scale as the number of arithmetic right shifts. Starts at one, increments at every wrap, and normally stops at five. | `3F:ECC4`, `3F:EDA7`, `3F:EDAD`, `3F:EF78` |
| Small effect at X | +$0C | 2 | Back-pointer to the owner link word at D+$38. | `3F:EF62`, `3F:EF64`, `3F:EF67` |
| Small effect at X | +$03 | 1 | Overwritten with $09CB bit 0 during paired motion. Only even updates also submit the main actor. | `3F:EF51`, `3F:ED8F`, `3F:ED94`, `3F:ED97` |
| Low WRAM | $1F53 | 1 | Initialization sets bits 0 and 1. Bit 1 then bit 0 must clear for progression. The last action sets bit 0 after the delay. | `3F:ECE1`, `3F:EE27`, `3F:EE3C`, `3F:EE63`, `3F:EECF` |
| Low WRAM | $0CD4 | 2 | Publishes the body address from D. | `3F:EE0B`, `3F:EE0C` |
| Data bank $06 | $CF11+4*i | 4 | Signed little-endian X,Y offsets for 32 samples in the assumed data bank. Opposite pairs sum to zero in both axes before rounding. Extrema are +/-77 in X and +/-80 in Y. | `3F:EF83`, `3F:EF9D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAF7` | `FB FC` | `80` | `80:FCFB` | `80:DD24` | Type 3 selector $64 resolves to $FCFB in the current program bank. |
| `3F:ED17` | `33 ED` | `3F` | `3F:ED33` | `3F:ED14` | Wait for player state at byte offset $00. |
| `3F:ED19` | `55 ED` | `3F` | `3F:ED55` | `3F:ED14` | Wait for the first status sign to clear at byte offset $02. |
| `3F:ED1B` | `63 ED` | `3F` | `3F:ED63` | `3F:ED14` | Delay and allocate the partner at byte offset $04. |
| `3F:ED1D` | `9E ED` | `3F` | `3F:ED9E` | `3F:ED14` | Advance the paired motion at byte offset $06. |
| `3F:ED1F` | `CD ED` | `3F` | `3F:EDCD` | `3F:ED14` | Wait at the center at byte offset $08. |
| `3F:ED21` | `E4 ED` | `3F` | `3F:EDE4` | `3F:ED14` | Poll the second status sign at byte offset $0A. |
| `3F:ED23` | `F5 ED` | `3F` | `3F:EDF5` | `3F:ED14` | Publish the owner and select a branch at byte offset $0C. |
| `3F:ED25` | `27 EE` | `3F` | `3F:EE27` | `3F:ED14` | Wait on bit 1 with ordinary placement at byte offset $0E. |
| `3F:ED27` | `63 EE` | `3F` | `3F:EE63` | `3F:ED14` | Shared status synchronization at byte offset $10. |
| `3F:ED29` | `3C EE` | `3F` | `3F:EE3C` | `3F:ED14` | Wait on bit 1 before tracking at byte offset $12. |
| `3F:ED2B` | `51 EE` | `3F` | `3F:EE51` | `3F:ED14` | Track the linked position at byte offset $14. |
| `3F:ED2D` | `8D EE` | `3F` | `3F:EE8D` | `3F:ED14` | First timed phase at byte offset $16. |
| `3F:ED2F` | `C5 EE` | `3F` | `3F:EEC5` | `3F:ED14` | Second timed phase at byte offset $18. |
| `3F:ED31` | `02 EF` | `3F` | `3F:EF02` | `3F:ED14` | Alternate actor pose countdown at byte offset $1A. |
| `80:F587` | `95 F6` | `80` | `80:F695` | `80:DB1B` | Creator selector $30 is local to table $F527. |
| `03:C0FF` | `42 C1` | `03` | `03:C142` | `03:C0F8` | Parameter four selects the branch that creates the primary role. |
| `80:DCCD` | `10 DD` | `80` | `80:DD10` | `80:DCCC` | Call the ordinary dispatcher with the slot as D. |
| `80:FCFC` | `A2 EC 3F` | encoded | `3F:ECA2` | `80:FCFB` | The full long address is $3F:ECA2. |
| `3F:ECCD` | `67 B9 04` | encoded | `04:B967` | `3F:ECCC` | Select script two. |
| `3F:ECD3` | `5B 80 01` | encoded | `01:805B` | `3F:ECD2` | Call the shared command helper with byte Y. |
| `3F:ED07` | `67 B9 04` | encoded | `04:B967` | `3F:ED06` | Select script $10. |
| `3F:ED0B` | `95 BC 04` | encoded | `04:BC95` | `3F:ED0A` | Run the shared processing call before submission. |
| `3F:ED0F` | `36 D6 02` | encoded | `02:D636` | `3F:ED0E` | End through the submission helper. |
| `3F:ED4B` | `6D 85 00` | encoded | `00:856D` | `3F:ED4A` | Issue the shared command with byte arguments. |
| `3F:ED51` | `BA AF 03` | encoded | `03:AFBA` | `3F:ED50` | Call the request helper with $50. |
| `3F:ED6F` | `32 EF` | `3F` | `3F:EF32` | `3F:ED6E` | Request a small effect. No status test separates the call from the shared coordinate update. |
| `3F:ED78` | `70 EF` | `3F` | `3F:EF70` | `3F:ED77` | Sample the actor path. The helper masks A to its low byte. |
| `3F:ED89` | `70 EF` | `3F` | `3F:EF70` | `3F:ED88` | Sample the partner path using the same shift count. |
| `3F:ED9A` | `36 D6 02` | encoded | `02:D636` | `3F:ED99` | On even updates submit the actor with word indexes still selected. |
| `3F:EDCA` | `36 D6 02` | encoded | `02:D636` | `3F:EDC9` | Submit the centered actor. |
| `3F:EDDD` | `BA AF 03` | encoded | `03:AFBA` | `3F:EDDC` | Pass $18 to the same request helper. |
| `3F:EDE1` | `36 D6 02` | encoded | `02:D636` | `3F:EDE0` | Submit the body on either path. |
| `3F:EDF2` | `36 D6 02` | encoded | `02:D636` | `3F:EDF1` | Continue submission while waiting. |
| `3F:EE06` | `97 DC 04` | encoded | `04:DC97` | `3F:EE05` | Request selector $12. |
| `3F:EE24` | `36 D6 02` | encoded | `02:D636` | `3F:EE23` | Expiry reaches this width-independent JML with word A. Earlier ticks arrive with byte A. The helper starts by widening A. |
| `3F:EE35` | `67 B9 04` | encoded | `04:B967` | `3F:EE34` | Select script one. |
| `3F:EE39` | `36 D6 02` | encoded | `02:D636` | `3F:EE38` | Submit on every pass. |
| `3F:EE4A` | `67 B9 04` | encoded | `04:B967` | `3F:EE49` | Select script one. |
| `3F:EE4E` | `36 D6 02` | encoded | `02:D636` | `3F:EE4D` | Submit even while waiting. |
| `3F:EE78` | `6D 85 00` | encoded | `00:856D` | `3F:EE77` | Pass $F6 and Y=1 to the common request. |
| `3F:EE82` | `67 B9 04` | encoded | `04:B967` | `3F:EE81` | Select script zero. |
| `3F:EE86` | `4A B9 04` | encoded | `04:B94A` | `3F:EE85` | Advance the script even while waiting. |
| `3F:EE8A` | `36 D6 02` | encoded | `02:D636` | `3F:EE89` | Submit after processing. |
| `3F:EE9A` | `99 D5 04` | encoded | `04:D599` | `3F:EE99` | One extra call occurs only on transition. |
| `3F:EEB8` | `FB D6 04` | encoded | `04:D6FB` | `3F:EEB7` | Run with scratch words -31, -31, 63, 63 and 7. |
| `3F:EEBE` | `4A B9 04` | encoded | `04:B94A` | `3F:EEBD` | Process the script. |
| `3F:EEC2` | `36 D6 02` | encoded | `02:D636` | `3F:EEC1` | Submit with byte widths. |
| `3F:EEF5` | `FB D6 04` | encoded | `04:D6FB` | `3F:EEF4` | Run with scratch words -128, -128, 255, 255 and 3. |
| `3F:EEFB` | `4A B9 04` | encoded | `04:B94A` | `3F:EEFA` | Advance the script. |
| `3F:EEFF` | `36 D6 02` | encoded | `02:D636` | `3F:EEFE` | Submit without retiring this actor. |
| `3F:EF03` | `4A B9 04` | encoded | `04:B94A` | `3F:EF02` | Step the script. |
| `3F:EF07` | `95 BC 04` | encoded | `04:BC95` | `3F:EF06` | Call the second actor service. |
| `3F:EF13` | `28 D9 02` | encoded | `02:D928` | `3F:EF12` | The fourth qualifying update transfers to slot cleanup. |
| `3F:EF2F` | `36 D6 02` | encoded | `02:D636` | `3F:EF2E` | Submit the surviving slot. |
| `3F:EF38` | `59 D8 02` | encoded | `02:D859` | `3F:EF37` | Search the $20-byte pool at $1818 with word indexes. |
| `80:F696` | `F6 C0 03` | encoded | `03:C0F6` | `80:F695` | Dispatch by creator parameter in bank $03. |
| `03:C151` | `4B D2 04` | encoded | `04:D24B` | `03:C150` | Pass $0ADB to a service that restores processor status. |
| `03:C157` | `A7 D8 02` | encoded | `02:D8A7` | `03:C156` | Use the fifteen-slot allocator. It returns word indexes. |
| `03:C178` | `17 D9 02` | encoded | `02:D917` | `03:C177` | Clean up the creator even when allocation fails. |
| `03:B8DC` | `A7 D8 02` | encoded | `02:D8A7` | `03:B8DB` | The preceding REP $30 then SEP $20 leave word indexes here. Search the same body pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Identify the active body pool and slot stride.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start at the low WRAM address $0D18.
80:DCC5  16   8   TCD               ; Select each actor by direct page.
80:DCC6  16   8   SEP #$30          ; Narrow A and both indexes before dispatch.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip slots whose active byte is zero.
80:DCCC   8   8   JSR $DD10         ; Call the ordinary dispatcher with the slot as D.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero loop flag takes the alternate continuation.
80:DCD4   8   8   REP #$21          ; Widen A and clear carry before adding the stride.
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040
80:DCDA  16   8   CMP #$10D8        ; The exclusive limit $10D8 and stride $40 give fifteen records.
80:DCDD  16   8   BCC $80:DCC5
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Read type 3 selector $64 in the regular actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Retain the previous integer X and Y words.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20          ; Return A to byte mode.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the prior display status.
80:DD20   8   8   LDA $0A           ; Read the slot ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Twice $64 is byte offset $C8 in the $FA2F word table. This is the bank $80 LoROM mirror of the bank-zero code.
```

### 80:FCFB

Enter the selector-specific controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FCFB   8   8   JSL $3FECA2       ; The full long address is $3F:ECA2.
80:FCFF   8   8   RTS               ; Return through the dispatcher after the long return.
```

### 3F:ECA2

Separate initialization from normal updates and choose a role.

```asm
; Source    M   X   Instruction       Interpretation
3F:ECA2   8   8   LDA $01
3F:ECA4   8   8   BNE $3F:ED12      ; An initialized actor dispatches by +$02.
3F:ECA6   8   8   INC $01           ; Increment the zero initialization marker.
3F:ECA8   8   8   STZ $02           ; Initial action is zero.
3F:ECAA   8   8   LDA $0B
3F:ECAC   8   8   BNE $3F:ECE5      ; Any nonzero +$0B takes the alternate setup.
3F:ECAE   8   8   LDA $7F82D7       ; Read the parameter byte at $7F:82D7.
3F:ECB2   8   8   STA $18
3F:ECB4   8   8   LDA $7F83D7
3F:ECB8   8   8   ORA #$40          ; Force bit 6 of the byte read at $7F:83D7.
3F:ECBA   8   8   STA $11           ; Store the resulting flags in +$11.
3F:ECBC   8   8   STA $10           ; Keep the same value at +$10.
3F:ECBE   8   8   LDA #$02
3F:ECC0   8   8   STA $12
3F:ECC2   8   8   LDA #$01
3F:ECC4   8   8   STA $3A           ; Start the cycle count at one.
3F:ECC6   8   8   LDA #$B8
3F:ECC8   8   8   STA $16           ; Install assembly index $B8.
3F:ECCA   8   8   LDA #$02
3F:ECCC   8   8   JSL $04B967       ; Select script two.
3F:ECD0   8   8   LDY #$C8
3F:ECD2   8   8   JSL $01805B       ; Call the shared command helper with byte Y.
3F:ECD6   8   8   REP #$20
3F:ECD8  16   8   LDA #$CF0D
3F:ECDB  16   8   STA $20           ; Store a word at +$20 for the record at $06:CF0D.
3F:ECDD  16   8   SEP #$20
3F:ECDF   8   8   LDA #$03
3F:ECE1   8   8   TSB $1F53         ; Set bits 0 and 1 in the shared control byte.
3F:ECE4   8   8   RTL
```

### 3F:ECE5

Initialize the alternate role and submit immediately.

```asm
; Source    M   X   Instruction       Interpretation
3F:ECE5   8   8   LDA #$1A
3F:ECE7   8   8   STA $02           ; Select byte offset $1A for the first active dispatch.
3F:ECE9   8   8   LDA #$FF
3F:ECEB   8   8   STA $10
3F:ECED   8   8   LDA #$A0
3F:ECEF   8   8   STA $18
3F:ECF1   8   8   STZ $12
3F:ECF3   8   8   LDA #$04
3F:ECF5   8   8   STA $34           ; Initialize the local counter to four.
3F:ECF7   8   8   REP #$20
3F:ECF9  16   8   LDA #$E5EE
3F:ECFC  16   8   STA $31           ; Write the low word $E5EE at +$31.
3F:ECFE  16   8   SEP #$20
3F:ED00   8   8   LDA #$4F
3F:ED02   8   8   STA $16           ; Use assembly $4F.
3F:ED04   8   8   LDA #$10
3F:ED06   8   8   JSL $04B967       ; Select script $10.
3F:ED0A   8   8   JSL $04BC95       ; Run the shared processing call before submission.
3F:ED0E   8   8   JML $02D636       ; End through the submission helper.
```

### 3F:ED12

Dispatch by an unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED12   8   8   LDX $02           ; Use the event action at +$02.
3F:ED14   8   8   JMP ($ED17,X)     ; The 14 consecutive program-bank words occupy $ED17..ED32. There is no local bounds check.
```

### 3F:ED33

Require a particular pair of player bytes.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED33   8   8   LDA $09DA
3F:ED36   8   8   CMP #$66
3F:ED38   8   8   BNE $3F:ED41      ; Return until $09DA is $66.
3F:ED3A   8   8   LDA $09DB
3F:ED3D   8   8   CMP #$08
3F:ED3F   8   8   BEQ $3F:ED42      ; Only $09DB equal to eight proceeds.
3F:ED41   8   8   RTL
```

### 3F:ED42

Advance before issuing two requests.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED42   8   8   INC $02           ; Increase the byte offset by two.
3F:ED44   8   8   INC $02
3F:ED46   8   8   LDY #$01
3F:ED48   8   8   LDA #$F6
3F:ED4A   8   8   JSL $00856D       ; Issue the shared command with byte arguments.
3F:ED4E   8   8   LDA #$50
3F:ED50   8   8   JSL $03AFBA       ; Call the request helper with $50.
3F:ED54   8   8   RTL
```

### 3F:ED55

Start a 90-update delay.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED55   8   8   LDA $1F3F
3F:ED58   8   8   BMI $3F:ED62      ; A negative byte at $1F3F keeps the actor here.
3F:ED5A   8   8   INC $02
3F:ED5C   8   8   INC $02
3F:ED5E   8   8   LDA #$5A
3F:ED60   8   8   STA $34           ; Initialize the timer only after advancing to offset four.
3F:ED62   8   8   RTL
```

### 3F:ED63

Check the post-decrement timer.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED63   8   8   DEC $34
3F:ED65   8   8   BEQ $3F:ED68      ; Start the paired phase as soon as the countdown reaches zero.
3F:ED67   8   8   RTL
```

### 3F:ED68

Request the second object and immediately use the link.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED68   8   8   INC $02
3F:ED6A   8   8   INC $02
3F:ED6C   8   8   STZ $35           ; Start at sample zero.
3F:ED6E   8   8   JSR $EF32         ; Request a small effect. No status test separates the call from the shared coordinate update.
```

### 3F:ED71

Update the actor and a second direct page half a turn apart.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED71   8   8   REP #$30          ; Both the initial and repeated path force word widths.
3F:ED73  16  16   TDC
3F:ED74  16  16   TAY               ; Y selects the original direct page for the first call.
3F:ED75  16  16   LDA $35
3F:ED77  16  16   JSR $EF70         ; Sample the actor path. The helper masks A to its low byte.
3F:ED7A  16  16   LDY $38           ; Use the word at +$38 as the second destination.
3F:ED7C  16  16   LDA $35
3F:ED7E  16  16   AND #$00FF
3F:ED81  16  16   CLC
3F:ED82  16  16   ADC #$0010        ; Add sixteen samples.
3F:ED85  16  16   AND #$001F        ; Wrap to the 32-entry table.
3F:ED88  16  16   JSR $EF70         ; Sample the partner path using the same shift count.
3F:ED8B  16  16   LDX $38
3F:ED8D  16  16   SEP #$20
3F:ED8F   8  16   LDA $09CB
3F:ED92   8  16   AND #$01
3F:ED94   8  16   STA $0003,X       ; Store the task counter parity in the partner byte at +$03.
3F:ED97   8  16   BNE $3F:ED9D      ; Odd updates skip the actor submission.
3F:ED99   8  16   JML $02D636       ; On even updates submit the actor with word indexes still selected.
```

### 3F:ED9D

Leave the odd-counter path.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED9D   8  16   RTL               ; Return with 16-bit indexes. The actor loop reselects byte widths per slot.
```

### 3F:ED9E

Advance the sample index and stop after four complete circuits.

```asm
; Source    M   X   Instruction       Interpretation
3F:ED9E   8   8   LDA $35
3F:EDA0   8   8   INC A
3F:EDA1   8   8   AND #$1F          ; The cursor wraps after 31.
3F:EDA3   8   8   STA $35
3F:EDA5   8   8   BNE $3F:ED71      ; Nonzero cursors do not change the scale.
3F:EDA7   8   8   INC $3A           ; A wrap increments the shift count.
3F:EDA9   8   8   LDA $3A
3F:EDAB   8   8   CMP #$05
3F:EDAD   8   8   BMI $3F:ED71      ; Counts two, three and four each begin another circuit. Five ends it.
3F:EDAF   8   8   STZ $38           ; Clear the two-byte effect link.
3F:EDB1   8   8   STZ $39
3F:EDB3   8   8   INC $02
3F:EDB5   8   8   INC $02
3F:EDB7   8   8   LDA #$3C
3F:EDB9   8   8   STA $34           ; Install a 60-update delay.
3F:EDBB   8   8   REP #$20
3F:EDBD  16   8   LDA #$0A8E
3F:EDC0  16   8   STA $05           ; Move to integer X $0A8E.
3F:EDC2  16   8   LDA #$0673
3F:EDC5  16   8   STA $08           ; Move to integer Y $0673.
3F:EDC7  16   8   SEP #$20
3F:EDC9   8   8   JML $02D636       ; Submit the centered actor.
```

### 3F:EDCD

Remain at the center through the countdown.

```asm
; Source    M   X   Instruction       Interpretation
3F:EDCD   8   8   DEC $34
3F:EDCF   8   8   BNE $3F:EDE0      ; Nonzero count joins the common draw call.
3F:EDD1   8   8   INC $02
3F:EDD3   8   8   INC $02
3F:EDD5   8   8   LDA #$40
3F:EDD7   8   8   TRB $0A41         ; On expiry clear player flag $40.
3F:EDDA   8   8   LDA #$18
3F:EDDC   8   8   JSL $03AFBA       ; Pass $18 to the same request helper.
3F:EDE0   8   8   JML $02D636       ; Submit the body on either path.
```

### 3F:EDE4

Start the second 90-update interval.

```asm
; Source    M   X   Instruction       Interpretation
3F:EDE4   8   8   LDA $1F3F
3F:EDE7   8   8   BMI $3F:EDF1      ; A negative status defers advance.
3F:EDE9   8   8   INC $02
3F:EDEB   8   8   INC $02
3F:EDED   8   8   LDA #$5A
3F:EDEF   8   8   STA $34           ; Load the timer after advancing.
3F:EDF1   8   8   JML $02D636       ; Continue submission while waiting.
```

### 3F:EDF5

Pin a camera limit and publish the actor address.

```asm
; Source    M   X   Instruction       Interpretation
3F:EDF5   8   8   DEC $34
3F:EDF7   8   8   BNE $3F:EE23      ; An unexpired timer goes straight to submission.
3F:EDF9   8   8   REP #$20
3F:EDFB  16   8   LDA $1E5D
3F:EDFE  16   8   STA $1E6E         ; Copy camera X into the horizontal limit at $1E6E.
3F:EE01  16   8   SEP #$20
3F:EE03   8   8   LDA #$12
3F:EE05   8   8   JSL $04DC97       ; Request selector $12.
3F:EE09   8   8   REP #$20
3F:EE0B  16   8   TDC
3F:EE0C  16   8   STA $0CD4         ; Publish the actor direct page at $0CD4.
3F:EE0F  16   8   LDA $1FB2
3F:EE12  16   8   BIT #$0040        ; Word BIT with mask $0040 selects between two action offsets.
3F:EE15  16   8   BNE $3F:EE1E
3F:EE17  16   8   LDA #$000E
3F:EE1A  16   8   STA $02           ; Write $000E across +$02 and +$03.
3F:EE1C  16   8   BRA $3F:EE23
```

### 3F:EE1E

Select the tracking path.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE1E  16   8   LDA #$0012
3F:EE21  16   8   STA $02           ; The set-bit branch writes $0012 across +$02 and +$03.
```

### 3F:EE23

Submit after the branch selection.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE23  16   8   JML $02D636       ; Expiry reaches this width-independent JML with word A. Earlier ticks arrive with byte A. The helper starts by widening A.
```

### 3F:EE27

Wait for the shared flag without tracking.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE27   8   8   LDA $1F53
3F:EE2A   8   8   BIT #$02
3F:EE2C   8   8   BNE $3F:EE38      ; A set bit 1 defers the switch.
3F:EE2E   8   8   LDA #$10
3F:EE30   8   8   STA $02           ; Choose offset $10 once clear.
3F:EE32   8   8   LDA #$01
3F:EE34   8   8   JSL $04B967       ; Select script one.
3F:EE38   8   8   JML $02D636       ; Submit on every pass.
```

### 3F:EE3C

Wait for the shared flag before tracking.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE3C   8   8   LDA $1F53
3F:EE3F   8   8   BIT #$02
3F:EE41   8   8   BNE $3F:EE4D      ; Stay until $1F53 bit 1 clears.
3F:EE43   8   8   LDA #$14
3F:EE45   8   8   STA $02           ; Set byte offset $14.
3F:EE47   8   8   LDA #$01
3F:EE49   8   8   JSL $04B967       ; Select script one.
3F:EE4D   8   8   JML $02D636       ; Submit even while waiting.
```

### 3F:EE51

Track a secondary position before checking status.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE51   8   8   REP #$20
3F:EE53  16   8   LDA $0CCD
3F:EE56  16   8   STA $05           ; Use the X word at $0CCD.
3F:EE58  16   8   LDA $0CD0
3F:EE5B  16   8   CLC
3F:EE5C  16   8   ADC #$FFF8
3F:EE5F  16   8   STA $08           ; Use the Y word at $0CD0 minus eight.
3F:EE61  16   8   SEP #$20
```

### 3F:EE63

Join both control paths at the same status test.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE63   8   8   LDA $1F53
3F:EE66   8   8   BIT #$01
3F:EE68   8   8   BNE $3F:EE85      ; Hold while bit 0 is set.
3F:EE6A   8   8   LDA $1F3F
3F:EE6D   8   8   BMI $3F:EE85      ; Also hold on a negative $1F3F.
3F:EE6F   8   8   LDA #$16
3F:EE71   8   8   STA $02           ; Select byte offset $16.
3F:EE73   8   8   LDY #$01
3F:EE75   8   8   LDA #$F6
3F:EE77   8   8   JSL $00856D       ; Pass $F6 and Y=1 to the common request.
3F:EE7B   8   8   LDA #$B4
3F:EE7D   8   8   STA $34           ; Set 180 updates.
3F:EE7F   8   8   LDA #$00
3F:EE81   8   8   JSL $04B967       ; Select script zero.
3F:EE85   8   8   JSL $04B94A       ; Advance the script even while waiting.
3F:EE89   8   8   JML $02D636       ; Submit after processing.
```

### 3F:EE8D

Use one parameter set for 180 updates, including expiry.

```asm
; Source    M   X   Instruction       Interpretation
3F:EE8D   8   8   DEC $34
3F:EE8F   8   8   BNE $3F:EE9D      ; A nonzero decremented count skips the transition.
3F:EE91   8   8   INC $02
3F:EE93   8   8   INC $02
3F:EE95   8   8   LDA #$F0
3F:EE97   8   8   STA $34           ; Schedule 240 updates at offset $18.
3F:EE99   8   8   JSL $04D599       ; One extra call occurs only on transition.
3F:EE9D   8   8   REP #$20
3F:EE9F  16   8   LDA #$FFE1
3F:EEA2  16   8   STA $0000
3F:EEA5  16   8   STA $0002
3F:EEA8  16   8   LDA #$003F
3F:EEAB  16   8   STA $0004
3F:EEAE  16   8   STA $0006
3F:EEB1  16   8   LDA #$0007
3F:EEB4  16   8   STA $0008
3F:EEB7  16   8   JSL $04D6FB       ; Run with scratch words -31, -31, 63, 63 and 7.
3F:EEBB  16   8   SEP #$20
3F:EEBD   8   8   JSL $04B94A       ; Process the script.
3F:EEC1   8   8   JML $02D636       ; Submit with byte widths.
```

### 3F:EEC5

Check before decrementing in the last main action.

```asm
; Source    M   X   Instruction       Interpretation
3F:EEC5   8   8   LDA $34
3F:EEC7   8   8   BEQ $3F:EECD      ; Only an already-zero count sets the flag.
3F:EEC9   8   8   DEC $34
3F:EECB   8   8   BRA $3F:EED2      ; A decrement to zero still bypasses that write.
```

### 3F:EECD

Repeat the terminal update until external state changes.

```asm
; Source    M   X   Instruction       Interpretation
3F:EECD   8   8   LDA #$01
3F:EECF   8   8   TSB $1F53         ; Reassert $1F53 bit 0 each time the timer starts at zero.
3F:EED2   8   8   INC $1E8A         ; Increment $1E8A on both paths.
3F:EED5   8   8   LDA #$30
3F:EED7   8   8   TSB $0A41         ; Set mask $30 in the player flags.
3F:EEDA   8   8   REP #$20
3F:EEDC  16   8   LDA #$FF80
3F:EEDF  16   8   STA $0000
3F:EEE2  16   8   STA $0002
3F:EEE5  16   8   LDA #$00FF
3F:EEE8  16   8   STA $0004
3F:EEEB  16   8   STA $0006
3F:EEEE  16   8   LDA #$0003
3F:EEF1  16   8   STA $0008
3F:EEF4  16   8   JSL $04D6FB       ; Run with scratch words -128, -128, 255, 255 and 3.
3F:EEF8  16   8   SEP #$20
3F:EEFA   8   8   JSL $04B94A       ; Advance the script.
3F:EEFE   8   8   JML $02D636       ; Submit without retiring this actor.
```

### 3F:EF02

Check the alternate role after two services.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF02   8   8   JSL $04B94A       ; Step the script.
3F:EF06   8   8   JSL $04BC95       ; Call the second actor service.
3F:EF0A   8   8   LDA $0F
3F:EF0C   8   8   BPL $3F:EF2E      ; A clear bit 7 bypasses the countdown.
3F:EF0E   8   8   DEC $34
3F:EF10   8   8   BNE $3F:EF16
3F:EF12   8   8   JML $02D928       ; The fourth qualifying update transfers to slot cleanup.
```

### 3F:EF16

Respond to remaining counts one and three.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF16   8   8   LDA $34
3F:EF18   8   8   DEC A
3F:EF19   8   8   BNE $3F:EF23      ; One goes directly to the toggle. Three reaches it via $EF24.
3F:EF1B   8   8   LDA $11
3F:EF1D   8   8   EOR #$40          ; Toggle bit 6 of the local flags.
3F:EF1F   8   8   STA $11
3F:EF21   8   8   BRA $3F:EF2E
```

### 3F:EF23

Give the count of two an extra flag.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF23   8   8   DEC A
3F:EF24   8   8   BNE $3F:EF1B      ; Only a remaining count of two reaches the OR.
3F:EF26   8   8   LDA $11
3F:EF28   8   8   EOR #$40
3F:EF2A   8   8   ORA #$80          ; Set bit 7 in addition to toggling bit 6.
3F:EF2C   8   8   STA $11
3F:EF2E   8   8   JML $02D636       ; Submit the surviving slot.
```

### 3F:EF32

Allocate and link a small record with selector $10.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF32   8   8   PHP
3F:EF33   8   8   SEP #$20
3F:EF35   8   8   REP #$10
3F:EF37   8  16   JSL $02D859       ; Search the $20-byte pool at $1818 with word indexes.
3F:EF3B   8  16   BNE $3F:EF6D      ; Z clear skips all link writes.
3F:EF3D   8  16   LDA #$88
3F:EF3F   8  16   STA $0000,X
3F:EF42   8  16   LDA #$10
3F:EF44   8  16   STA $000A,X       ; This ID belongs to the small record pool.
3F:EF47   8  16   LDA #$2E
3F:EF49   8  16   STA $000B,X       ; Write parameter $2E.
3F:EF4C   8  16   LDA #$1E
3F:EF4E   8  16   STA $0002,X       ; Set offset $1E.
3F:EF51   8  16   INC $0003,X
3F:EF54   8  16   LDA $11
3F:EF56   8  16   STA $0011,X       ; Forward flags.
3F:EF59   8  16   LDA $18
3F:EF5B   8  16   STA $0018,X       ; Forward the parameter originally loaded from bank $7F.
3F:EF5E   8  16   REP #$20
3F:EF60  16  16   STX $38           ; Save the allocated base.
3F:EF62  16  16   TDC
3F:EF63  16  16   CLC
3F:EF64  16  16   ADC #$0038
3F:EF67  16  16   STA $000C,X       ; Store the address of the link word, D+$38, in the new record.
3F:EF6A  16  16   PLP               ; Restore the caller widths.
```

### 3F:EF6B

Finish a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF6B   8   8   CLC               ; Clear carry before returning.
3F:EF6C   8   8   RTS
```

### 3F:EF6D

Restore status after the unsuccessful allocation.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF6D   8  16   PLP               ; The existing +$38 is unchanged.
```

### 3F:EF6E

Return after allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF6E   8   8   CLC               ; Carry is also clear on failure.
3F:EF6F   8   8   RTS
```

### 3F:EF70

Apply signed coordinate shifts to either destination.

```asm
; Source    M   X   Instruction       Interpretation
3F:EF70  16  16   REP #$30
3F:EF72  16  16   AND #$00FF        ; Mask to a byte and multiply by four for the pair stride.
3F:EF75  16  16   ASL A
3F:EF76  16  16   ASL A
3F:EF77  16  16   TAX
3F:EF78  16  16   LDA $3A
3F:EF7A  16  16   AND #$00FF
3F:EF7D  16  16   STA $0000         ; Cache the low byte of the actor shift count in absolute scratch.
3F:EF80  16  16   PHD
3F:EF81  16  16   PHY
3F:EF82  16  16   PLD               ; Switch D to the destination previously in Y.
3F:EF83  16  16   LDA $CF11,X       ; Read the first signed word using DBR.
3F:EF86  16  16   LDY $0000
3F:EF89  16  16   BEQ $3F:EF97
3F:EF8B  16  16   LSR A
3F:EF8C  16  16   BIT #$4000        ; After shifting, test the previous sign bit in position 14.
3F:EF8F  16  16   BEQ $3F:EF94
3F:EF91  16  16   ORA #$8000        ; Restore the sign, producing an arithmetic shift with floor rounding.
3F:EF94  16  16   DEY
3F:EF95  16  16   BNE $3F:EF8B
3F:EF97  16  16   CLC
3F:EF98  16  16   ADC #$0A8E
3F:EF9B  16  16   STA $05           ; Store integer X after adding $0A8E.
3F:EF9D  16  16   LDA $CF13,X       ; Read the following word at offset two.
3F:EFA0  16  16   LDY $0000
3F:EFA3  16  16   BEQ $3F:EFB3
3F:EFA5  16  16   LSR A
3F:EFA6  16  16   BIT #$4000
3F:EFA9  16  16   BEQ $3F:EFAE
3F:EFAB  16  16   ORA #$8000
3F:EFAE  16  16   DEC $0000         ; Repeat using the scratch count for Y.
3F:EFB1  16  16   BNE $3F:EFA5
3F:EFB3  16  16   CLC
3F:EFB4  16  16   ADC #$0673
3F:EFB7  16  16   STA $08           ; Store integer Y after adding $0673.
3F:EFB9  16  16   PLD               ; Restore actor D.
3F:EFBA  16  16   RTS
```

### 80:DB17

Identify a separate creator in the small slot table.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; This pass also doubles the selector before dispatch.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Selector $30 indexes the bank $80 word at $F587.
```

### 80:F695

Reach the creator through its own bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F695   8   8   JSL $03C0F6       ; Dispatch by creator parameter in bank $03.
80:F699   8   8   RTS
```

### 03:C0F6

Select the creator action by raw byte offset.

```asm
; Source    M   X   Instruction       Interpretation
03:C0F6   8   8   LDX $0B
03:C0F8   8   8   JMP ($C0FB,X)     ; Offsets zero and two both lead to $C101. Four leads to this actor creator.
```

### 03:C142

Test the player coordinate with a word subtraction.

```asm
; Source    M   X   Instruction       Interpretation
03:C142   8   8   REP #$20
03:C144  16   8   LDA $09DD
03:C147  16   8   CMP #$07F0
03:C14A  16   8   BPL $03:C14D      ; Take the branch if the high bit of ($09DD - $07F0) modulo 65536 is clear.
03:C14C  16   8   RTL               ; Otherwise return with word A.
```

### 03:C14D

Request the transition and allocate a body slot.

```asm
; Source    M   X   Instruction       Interpretation
03:C14D  16   8   LDA #$0ADB
03:C150  16   8   JSL $04D24B       ; Pass $0ADB to a service that restores processor status.
03:C154  16   8   SEP #$20
03:C156   8   8   JSL $02D8A7       ; Use the fifteen-slot allocator. It returns word indexes.
```

### 03:C15A

Commit the primary role or retire the creator on failure.

```asm
; Source    M   X   Instruction       Interpretation
03:C15A   8  16   BNE $03:C175      ; A failed search skips all new slot writes.
03:C15C   8  16   INC $0000,X
03:C15F   8  16   LDA #$64
03:C161   8  16   STA $000A,X       ; Install body ID $64.
03:C164   8  16   STZ $000B,X       ; Clear the role byte explicitly.
03:C167   8  16   REP #$20
03:C169  16  16   LDA #$07B0
03:C16C  16  16   STA $0005,X       ; Seed X with $07B0.
03:C16F  16  16   LDA #$0640
03:C172  16  16   STA $0008,X       ; Seed Y with $0640.
03:C175  16  16   SEP #$30
03:C177   8   8   JML $02D917       ; Clean up the creator even when allocation fails.
```

### 03:B8DB

Check a second producer with inherited coordinates.

```asm
; Source    M   X   Instruction       Interpretation
03:B8DB   8  16   JSL $02D8A7       ; The preceding REP $30 then SEP $20 leave word indexes here. Search the same body pool.
03:B8DF   8  16   BNE $03:B908      ; Skip the writes on failure.
03:B8E1   8  16   LDY $0C           ; Read the source slot via +$0C.
03:B8E3   8  16   INC $0000,X
03:B8E6   8  16   LDA #$64
03:B8E8   8  16   STA $000A,X       ; Write the same selector.
03:B8EB   8  16   INC $000B,X       ; Increment the existing role byte. A cleared slot yields one.
03:B8EE   8  16   LDA $0011,Y
03:B8F1   8  16   AND #$31          ; Forward only flags in mask $31.
03:B8F3   8  16   STA $0011,X
03:B8F6   8  16   REP #$20
03:B8F8  16  16   LDA $0005,Y
03:B8FB  16  16   STA $0005,X       ; Copy X from the source slot.
03:B8FE  16  16   LDA $0008,Y
03:B901  16  16   STA $0008,X       ; Copy Y from the source slot.
03:B904  16  16   TYA
03:B905  16  16   STA $000C,X       ; Save that source address in the new body.
03:B908  16  16   REP #$20
03:B90A  16  16   SEP #$10
```

### 02:D8A7

Search for a body slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X       ; A candidate must have a zero first word.
02:D8AF  16  16   BEQ $02:D8C1      ; Branch to the common successful return.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Advance by $40 until $10D8 exclusive.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return Z clear on exhaustion.
02:D8C0   8  16   RTL
```

### 02:D859

Search for a small record.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero first word takes the common successful return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Stop at $1D18 exclusive after forty $20-byte slots.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A failed scan returns one with byte A and word X.
02:D872   8  16   RTL
```

### 02:D8C1

Return success to either allocator caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, retaining the free address in word X.
02:D8C3   8  16   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The main role uses +$38 even when allocation fails. The allocator tests only a first word and does not clear the remaining record. Reachability of failure and the residual link value are unverified.
- The coordinate loads are DBR-relative. The bank $06 data interpretation matches the paired signed offsets and assumes the surrounding engine preserves DBR. The routine does not set DBR locally.
- Other writers of $1F53, the eventual retirement of the primary body and the peer response to link clearing remain outside this trace. No stage identity or runtime timing is inferred from the spawn sites.
