# X3 — Sub-tank ownership, recovery drops and pause transfer

US X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Item $05 marks the first free reserve byte owned and ORs its separate event mask into $1FD1. A health drop ($02) chooses HP or reserve service once, on contact. A full-health pickup adds one or two units to just the first owned nonfull slot. HP recovery that reaches capacity does not send its remainder to storage. Pause use takes one step every two transfer calls. Exactly 14 stored units provide 28 steps. Drain continues after HP reaches capacity. Completion pools only the owned prefix, clears all four payloads and writes packed groups of 14. A reduced arithmetic check matched HP, four raw slots, substate, countdown, remaining, full and lock in all 1152 action=none rows of the existing X3 trace, including the injected ownership gap. No new emulator run.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB7 | 4 | Four one-byte slots in ascending order. Bit 7 denotes ownership. Normal energy is 0 through 14 and the use and pooling masks are $1F. | `01:DC33`, `01:DC3A`, `01:D84A`, `01:D85C`, `01:D869`, `00:C8B4`, `00:C928`, `00:CEB1`, `00:CECB`, `00:CEED` |
| Low WRAM | $1FD1 | 1 | Tank identity flags in the high nibble. Collection ORs the item mask into this byte, preserving other equipment bits. | `01:DAE1`, `01:DC3F`, `00:F1E3` |
| Low WRAM | $09FF | 1 | Player health. Admission checks the low seven bits. A recovery drop sets bit 7 on write while the menu compares and increments the raw byte. | `01:DC2A`, `01:D82D`, `01:D8EA`, `00:C8A8`, `00:C90F`, `00:C918` |
| Low WRAM | $1FD2 | 1 | Current health capacity in HP. | `01:D832`, `01:D8DC`, `00:C8AD`, `00:C912` |
| Low WRAM | $0A8E | 1 | Nonzero blocks the tank overlap entry, full-health storage and reserve use. | `01:D699`, `01:D837`, `00:C8A3` |
| Low WRAM | $1F25 | 7 | Seven consecutive bytes set during acquisition or ordinary HP refill and cleared on release. | `01:DC54`, `01:DC66`, `01:DC88`, `01:DC9A`, `01:D891`, `01:D8A3`, `01:D8FC`, `01:D90E` |
| Low WRAM | $1F4F | 1 | Collection latch. The resting tank writes 6 on contact and the ordinary HP hold writes $7F. Both later clear it. | `01:DC17`, `01:DCAA`, `01:D8AB`, `01:D911` |
| Low WRAM | $0000 | 1 | Temporary size selector for recovery storage or, in the independent menu routine, the pooled energy sum. | `01:D845`, `01:D863`, `00:CEAC`, `00:CEBC`, `00:CEE8` |
| Item direct page | +$0A | 1 | Item ID doubled to index the two-byte program-bank dispatch table. | `00:DB00` |
| Item direct page | +$0B | 1 | Tank identity mask or recovery size. For a health drop the low seven bits select large when zero and small otherwise. | `01:DAE4`, `01:DC3D`, `01:D841`, `01:D8B8` |
| Item direct page | +$01 | 1 | Primary routine byte offset. 4 selects retirement in both reviewed tables. | `01:DAD2`, `01:D6BD`, `01:DC9F`, `01:D880` |
| Item direct page | +$02 | 1 | Action byte offset. Resting overlap sets 6 on both item types. | `01:DB2E`, `01:DC13`, `01:D71D`, `01:D815` |
| Item direct page | +$03 | 1 | Acquisition or recovery substate byte offset. Recovery offset 6 delays retirement after a two-unit deposit. | `01:DC1F`, `01:DC50`, `01:DC85`, `01:D820`, `01:D872`, `01:D88D` |
| Item direct page | +$26 | 1 | Recovery item countdown. Four calls per HP or four calls to delayed cleanup after both reserve units are stored. | `01:D876`, `01:D921`, `01:D8B4`, `01:D8CE` |
| Item direct page | +$27 | 1 | Tank acquisition hold count of 80 calls or the ordinary health drop budget of two or eight points. | `01:DC76`, `01:DC7F`, `01:D8C0`, `01:D8F3` |
| Reserve menu direct page | +$03 | 1 | Menu substate. 0 accepts input and 2 services a transfer. | `00:C830`, `00:C8CE`, `00:C934` |
| Reserve menu direct page | +$0A | 1 | Cursor code $16 plus twice the reserve index. | `00:C83C`, `00:C890` |
| Reserve menu direct page | +$2A | 1 | Menu countdown, reset to two on each HP opportunity. | `00:C8C8`, `00:C901`, `00:C907` |
| Reserve menu direct page | +$2B | 1 | Remaining opportunities. Full tanks provide 28. The decrement precedes the odd or even debit test. | `00:C8C4`, `00:C91B`, `00:C921`, `00:C92B` |
| Reserve menu direct page | +$2C | 1 | Selected reserve index 0 through 3 in a valid cursor state. | `00:C8BB`, `00:C926` |
| Reserve menu direct page | +$2D | 1 | Full mode is one only for a starting value of 14 units. | `00:C8B2`, `00:C8C1`, `00:C91D` |
| Reserve menu direct page | +$34 | 1 | Transfer lock. Set to 2 on entry and cleared after the packing call. | `00:C8CA`, `00:C932` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F49F` | `D7 F4` | `00` | `00:F4D7` | `00:DB04` | Item $02 health drop, table byte offset 4. |
| `00:F4A5` | `E1 F4` | `00` | `00:F4E1` | `00:DB04` | Item $05 sub-tank, table byte offset 10. |
| `00:F4D8` | `BD D6 01` | encoded | `01:D6BD` | `00:F4D7` | Health item long call. |
| `00:F4E2` | `D2 DA 01` | encoded | `01:DAD2` | `00:F4E1` | Tank item long call. |
| `01:DADB` | `E1 DA` | `01` | `01:DAE1` | `01:DAD4` | Initialization checks the identity mask. |
| `01:DADD` | `23 DB` | `01` | `01:DB23` | `01:DAD4` | Active tank behavior at offset 2. |
| `01:DADF` | `AA DC` | `01` | `01:DCAA` | `01:DAD4` | Retirement at offset 4. |
| `01:DB37` | `D5 DB` | `01` | `01:DBD5` | `01:DB30` | Resting tank action at offset 4. |
| `01:DB39` | `1F DC` | `01` | `01:DC1F` | `01:DB30` | Acquisition action at offset 6. |
| `01:DC0C` | `99 D6 01` | encoded | `01:D699` | `01:DC0B` | Contact with the extra character check. |
| `01:DC24` | `2A DC` | `01` | `01:DC2A` | `01:DC21` | Acquire the first unowned slot. |
| `01:DC26` | `7F DC` | `01` | `01:DC7F` | `01:DC21` | Acquisition countdown. |
| `01:DC28` | `88 DC` | `01` | `01:DC88` | `01:DC21` | Release and schedule retirement. |
| `01:D6C8` | `09 D7` | `01` | `01:D709` | `01:D6BF` | Active health pickup behavior at offset 2. |
| `01:D6CA` | `2E D9` | `01` | `01:D92E` | `01:D6BF` | Direct health pickup retirement at offset 4. |
| `01:D726` | `C7 D7` | `01` | `01:D7C7` | `01:D71F` | Resting drop at byte offset 4. |
| `01:D728` | `20 D8` | `01` | `01:D820` | `01:D71F` | Recovery transaction at offset 6. |
| `01:D80E` | `9E D6 01` | encoded | `01:D69E` | `01:D80D` | Contact without the extra character gate. |
| `01:D825` | `2D D8` | `01` | `01:D82D` | `01:D822` | Decide reserve storage versus HP. |
| `01:D827` | `C7 D8` | `01` | `01:D8C7` | `01:D822` | Ordinary HP interval. |
| `01:D829` | `FC D8` | `01` | `01:D8FC` | `01:D822` | Ordinary HP release. |
| `01:D82B` | `21 D9` | `01` | `01:D921` | `01:D822` | Delayed retirement after a two-unit deposit. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | Reserve cursor and admission at offset 0. |
| `00:C83A` | `01 C9` | `00` | `00:C901` | `00:C832` | Active transfer at offset 2. |
| `00:C930` | `AC CE` | `00` | `00:CEAC` | `00:C92F` | Local compaction call after the last opportunity. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB00

Dispatch the item ID in bank $00. The SEP at $00:DAFA selects byte A and the item loop uses byte indices.

```asm
; Source    M   X   Instruction       Interpretation
00:DB00   8   8   LDA $0A           ; D identifies the current item. Read the ID.
00:DB02   8   8   ASL A             ; Double the ID for two-byte entries.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; Item $02 selects $00:F4D7 and $05 selects $00:F4E1. This jump does not check the ID.
```

### 00:F4D7

Health pickup bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F4D7   8   8   JSL $01D6BD       ; Enter the health-drop actor with the caller direct page intact.
00:F4DB   8   8   RTS
```

### 00:F4E1

Sub-tank pickup bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F4E1   8   8   JSL $01DAD2       ; Enter the reserve acquisition actor.
00:F4E5   8   8   RTS
```

### 01:DAD2

Select tank initialization, active behavior or retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:DAD2   8   8   LDX $01           ; Read the primary byte offset.
01:DAD4   8   8   JSR ($DADB,X)     ; The three words at $01:DADB cover offsets 0, 2 and 4.
01:DAD7   8   8   JSR $DCB2         ; Refresh the local pointer at +$20 after the selected routine returns.
01:DADA   8   8   RTL
```

### 01:DAE1

Check whether the physical pickup was already claimed.

```asm
; Source    M   X   Instruction       Interpretation
01:DAE1   8   8   LDA $1FD1         ; Read equipment and collected-tank flags together.
01:DAE4   8   8   AND $0B           ; Use the item mask directly. It is separate from the compact slot number.
01:DAE6   8   8   BEQ $01:DAED      ; No overlapping bit allows initialization.
01:DAE8   8   8   JSL $02D928       ; An existing flag sends the duplicate to retirement.
01:DAEC   8   8   RTS
```

### 01:DAED

Initialize a newly admitted tank.

```asm
; Source    M   X   Instruction       Interpretation
01:DAED   8   8   LDA #$02
01:DAEF   8   8   STA $01           ; Select active routine 2.
01:DAF1   8   8   STZ $12
01:DAF3   8   8   STZ $18
01:DAF5   8   8   STZ $28           ; Clear the alternate pointer selector.
01:DAF7   8   8   LDA #$FF
01:DAF9   8   8   STA $26           ; Seed the local lifetime byte with $FF.
01:DAFB   8   8   STA $2F
```

### 01:DB23

Apply the common object gate before active tank behavior.

```asm
; Source    M   X   Instruction       Interpretation
01:DB23   8   8   JSL $02D58A
01:DB27   8   8   BCC $01:DB2E      ; Carry clear admits the action dispatch.
01:DB29   8   8   JSL $02D917       ; The alternate route calls the exit service and returns.
01:DB2D   8   8   RTS
```

### 01:DB2E

Dispatch by the tank action byte.

```asm
; Source    M   X   Instruction       Interpretation
01:DB2E   8   8   LDX $02
01:DB30   8   8   JMP ($DB33,X)     ; Action 4 covers the resting pickup. Action 6 is the acquisition sequence.
```

### 01:DBE8

A nonzero tank mask bypasses the resting lifetime countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:DBE8   8   8   LDA $28
01:DBEA   8   8   BNE $01:DC07      ; The alternate pointer selector also bypasses expiry.
01:DBEC   8   8   LDA $0B
01:DBEE   8   8   BNE $01:DC07      ; A nonzero event parameter jumps straight to the visibility update.
01:DBF0   8   8   LDA $26
01:DBF2   8   8   CMP #$3C
01:DBF4   8   8   BCS $01:DBF8      ; Only the last 59 positive lifetime values also decrement +$27.
01:DBF6   8   8   DEC $27
01:DBF8   8   8   DEC $26
01:DBFA   8   8   BNE $01:DC01      ; Continue while time remains.
01:DBFC   8   8   LDA #$04
01:DBFE   8   8   STA $01           ; On expiry request primary routine 4.
01:DC00   8   8   RTS
```

### 01:DC07

Latch tank contact for a later action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:DC07   8   8   JSL $02D636       ; Refresh the item before testing overlap.
01:DC0B   8   8   JSL $01D699       ; Use the entry that additionally tests $0A8E.
01:DC0F   8   8   BEQ $01:DC1A      ; No overlap skips all acquisition state writes.
01:DC11   8   8   LDA #$06
01:DC13   8   8   STA $02           ; Set action 6. The tank award waits for another dispatch.
01:DC15   8   8   STZ $03           ; Start the acquisition substate at offset zero.
01:DC17   8   8   STA $1F4F         ; Publish the contact value 6.
01:DC1A   8   8   JSL $04B94A       ; Run the common update and return.
01:DC1E   8   8   RTS
```

### 01:D699

The tank contact entry adds a character gate. Health drops enter directly at $01:D69E.

```asm
; Source    M   X   Instruction       Interpretation
01:D699   8   8   LDA $0A8E
01:D69C   8   8   BNE $01:D6BA      ; A nonzero character selector rejects tank contact.
01:D69E   8   8   LDA $09FF
01:D6A1   8   8   AND #$7F
01:D6A3   8   8   BEQ $01:D6BA      ; Reject zero low-seven-bit HP.
01:D6A5   8   8   LDA $1F1D
01:D6A8   8   8   BNE $01:D6BA      ; The shared inhibit byte must also be clear.
01:D6AA   8   8   REP #$10          ; Widen the indices before loading the full player slot address.
01:D6AC   8  16   LDX #$09D8
01:D6AF   8  16   JSL $04CC5C       ; Test overlap against player slot $09D8.
01:D6B3   8  16   SEP #$10          ; Restore byte indices without changing the overlap carry.
01:D6B5   8   8   BCC $01:D6BA      ; A clear carry rejects contact. Otherwise return one.
01:D6B7   8   8   LDA #$01
01:D6B9   8   8   RTL
```

### 01:D6BA

Common rejection exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BA   8   8   LDA #$00          ; Return zero so the item leaves its acquisition state untouched.
01:D6BC   8   8   RTL
```

### 01:DC1F

Choose the grant, hold or release substate.

```asm
; Source    M   X   Instruction       Interpretation
01:DC1F   8   8   LDX $03
01:DC21   8   8   JMP ($DC24,X)     ; The three entries use byte offsets 0, 2 and 4.
```

### 01:DC2A

Grant the first unused raw reserve byte to a living player.

```asm
; Source    M   X   Instruction       Interpretation
01:DC2A   8   8   LDA $09FF
01:DC2D   8   8   AND #$7F
01:DC2F   8   8   BEQ $01:DC49      ; Recheck HP because contact and grant are separate calls.
01:DC31   8   8   LDX #$00          ; Start at reserve slot zero.
01:DC33   8   8   LDA $1FB7,X
01:DC36   8   8   BMI $01:DC44      ; Bit 7 means already owned, regardless of stored energy.
01:DC38   8   8   LDA #$80
01:DC3A   8   8   STA $1FB7,X       ; Write $80 to claim this byte with no energy.
01:DC3D   8   8   LDA $0B
01:DC3F   8   8   TSB $1FD1         ; OR the original mask into $1FD1. The code does not construct a bit from the slot index.
01:DC42   8   8   BRA $01:DC4E      ; Proceed to the acquisition hold only on success.
```

### 01:DC44

Bound the first-free scan and retire on failure.

```asm
; Source    M   X   Instruction       Interpretation
01:DC44   8   8   INX
01:DC45   8   8   CPX #$04
01:DC47   8   8   BNE $01:DC33      ; Continue at stride one until X reaches four.
01:DC49   8   8   LDA #$04
01:DC4B   8   8   STA $01           ; Zero HP or four occupied slots select retirement without setting a new bit.
01:DC4D   8   8   RTS
```

### 01:DC4E

Enter a timed acquisition hold.

```asm
; Source    M   X   Instruction       Interpretation
01:DC4E   8   8   LDA #$02
01:DC50   8   8   STA $03           ; Select the countdown substate.
01:DC52   8   8   LDA #$01
01:DC54   8   8   STA $1F25         ; Set seven consecutive control bytes from $1F25 through $1F2B to one.
01:DC57   8   8   STA $1F26
01:DC5A   8   8   STA $1F27
01:DC5D   8   8   STA $1F28
01:DC60   8   8   STA $1F29
01:DC63   8   8   STA $1F2A
01:DC66   8   8   STA $1F2B
01:DC69   8   8   STA $09E6         ; Write one to the player control byte as well.
01:DC6C   8   8   LDA #$80
01:DC6E   8   8   TSB $00           ; Set bit 7 of the active item status.
01:DC70   8   8   JSL $04D0E8       ; Invoke the shared hold helper before starting the timer.
01:DC74   8   8   LDA #$50
01:DC76   8   8   STA $27           ; Load $50 for 80 calls of the countdown substate.
```

### 01:DC7F

Schedule release when the hold countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
01:DC7F   8   8   DEC $27           ; Consume one hold call.
01:DC81   8   8   BNE $01:DC87      ; A nonzero count keeps the hold active.
01:DC83   8   8   LDA #$04
01:DC85   8   8   STA $03           ; Change the substate to 4. Release runs on the following dispatch.
01:DC87   8   8   RTS
```

### 01:DC88

Release the acquisition hold and schedule retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:DC88   8   8   STZ $1F25         ; Clear the seven control bytes written on acquisition.
01:DC8B   8   8   STZ $1F26
01:DC8E   8   8   STZ $1F27
01:DC91   8   8   STZ $1F28
01:DC94   8   8   STZ $1F29
01:DC97   8   8   STZ $1F2A
01:DC9A   8   8   STZ $1F2B
01:DC9D   8   8   LDA #$04
01:DC9F   8   8   STA $01           ; Select primary routine 4.
01:DCA1   8   8   LDA #$80
01:DCA3   8   8   TRB $00           ; Clear item status bit 7.
01:DCA5   8   8   JSL $04D130       ; Call the paired release helper.
01:DCA9   8   8   RTS
```

### 01:DCAA

Finish acquisition retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:DCAA   8   8   STZ $1F4F         ; Clear the contact latch.
01:DCAD   8   8   JSL $02D928       ; Retire the item through the common service.
01:DCB1   8   8   RTS
```

### 00:F1E1

Rebuild an empty contiguous inventory from the upper four ownership bits.

```asm
; Source    M   X   Instruction       Interpretation
00:F1E1   8   8   LDA $2C
00:F1E3   8   8   STA $1FD1         ; Copy the supplied equipment and tank mask.
00:F1E6   8   8   AND #$F0          ; Keep only the high nibble for the tank pass.
00:F1E8   8   8   STA $3C
00:F1EA   8   8   STZ $1FB7         ; Clear all four current reserve bytes before rebuilding.
00:F1ED   8   8   STZ $1FB8
00:F1F0   8   8   STZ $1FB9
00:F1F3   8   8   STZ $1FBA
00:F1F6   8   8   LDX #$00          ; Start the compact output at slot zero.
00:F1F8   8   8   LDA $3C
00:F1FA   8   8   AND #$80
00:F1FC   8   8   BEQ $00:F202      ; A clear source bit skips both the slot write and output increment.
00:F1FE   8   8   STA $1FB7,X       ; Each set bit emits one empty owned byte, $80.
00:F201   8   8   INX
00:F202   8   8   ASL $3C           ; Shift the remaining ownership bits up by one.
00:F204   8   8   BNE $00:F1F8      ; Repeat while any source bit remains. At most four slots can be emitted.
```

### 01:D6BD

Select the health recovery routine.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BD   8   8   LDX $01
01:D6BF   8   8   JSR ($D6C6,X)     ; The word at offset 2 selects the active pickup.
01:D6C2   8   8   JSR $D67B         ; Update the item pointer after the selected routine returns.
01:D6C5   8   8   RTL
```

### 01:D709

Handle the initial health-drop gate.

```asm
; Source    M   X   Instruction       Interpretation
01:D709   8   8   JSL $02D58A
01:D70D   8   8   BCC $01:D71D      ; Carry clear dispatches the movement or collection action.
01:D70F   8   8   LDA $0B
01:D711   8   8   BPL $01:D718      ; Bit 7 of the parameter distinguishes exit handling. The later quantity test masks it out.
01:D713   8   8   JSL $02D917       ; Call the alternate exit helper.
01:D717   8   8   RTS
```

### 01:D718

Retire an ordinary drop on the gate exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D718   8   8   LDA #$04
01:D71A   8   8   STA $01           ; Select the cleanup routine.
01:D71C   8   8   RTS
```

### 01:D71D

Select an action by byte offset in the four-word table.

```asm
; Source    M   X   Instruction       Interpretation
01:D71D   8   8   LDX $02
01:D71F   8   8   JMP ($D722,X)     ; The collection action at offset 6 enters the recovery substate dispatch.
```

### 01:D80D

Enter the recovery decision immediately on accepted resting contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D80D   8   8   JSL $01D69E       ; This overlap entry skips the tank-specific character check.
01:D811   8   8   BEQ $01:D81B      ; A missed contact branches away from collection.
01:D813   8   8   LDA #$06
01:D815   8   8   STA $02           ; Latch the collection action.
01:D817   8   8   STZ $03           ; Select its first substate.
01:D819   8   8   BRA $01:D820      ; Evaluate HP and capacity on this same call.
```

### 01:D820

Dispatch the recovery transaction.

```asm
; Source    M   X   Instruction       Interpretation
01:D820   8   8   LDX $03
01:D822   8   8   JMP ($D825,X)     ; Offsets 0, 2, 4 and 6 select admission, HP service, release and delayed retirement.
```

### 01:D82D

Route to storage only at exactly full HP.

```asm
; Source    M   X   Instruction       Interpretation
01:D82D   8   8   LDA $09FF
01:D830   8   8   AND #$7F          ; Discard the high status bit for this comparison.
01:D832   8   8   CMP $1FD2
01:D835   8   8   BNE $01:D88B      ; Any inequality takes the HP path. It cannot later reuse the unused quantity as reserve energy.
01:D837   8   8   LDA $0A8E
01:D83A   8   8   BEQ $01:D841      ; At capacity only a zero character selector permits storage.
01:D83C   8   8   LDA #$04
01:D83E   8   8   STA $01           ; An ineligible character retires the pickup without adding reserve energy.
01:D840   8   8   RTS
```

### 01:D841

Find the first owned reserve byte below the full value.

```asm
; Source    M   X   Instruction       Interpretation
01:D841   8   8   LDA $0B
01:D843   8   8   AND #$7F          ; Mask off the high event bit. Zero identifies the larger pickup and nonzero the smaller.
01:D845   8   8   STA $0000         ; Save the size selector across the scan.
01:D848   8   8   LDX #$00          ; Start with the first reserve byte.
01:D84A   8   8   LDA $1FB7,X
01:D84D   8   8   BPL $01:D879      ; Skip a missing slot. Unlike compaction, the pickup scan can pass a gap.
01:D84F   8   8   CMP #$8E
01:D851   8   8   BCS $01:D879      ; Skip a raw byte at or above $8E.
01:D853   8   8   PHA               ; Preserve the eligible raw byte across the notification.
```

### 01:D856

Apply one unit and conditionally a second unit to that same slot.

```asm
; Source    M   X   Instruction       Interpretation
01:D856   8   8   JSL $01802B       ; CPU notification call returns with the index restored.
01:D85A   8   8   PLA               ; Recover the original byte.
01:D85B   8   8   INC A
01:D85C   8   8   STA $1FB7,X       ; Commit the first increment immediately.
01:D85F   8   8   CMP #$8E
01:D861   8   8   BEQ $01:D883      ; Reaching $8E stops here even for the larger pickup. There is no spill to a second tank.
01:D863   8   8   LDY $0000
01:D866   8   8   BNE $01:D87E      ; A nonzero size selector ends the smaller pickup after one unit.
01:D868   8   8   INC A
01:D869   8   8   STA $1FB7,X       ; For size zero add the second unit to the original slot.
01:D86C   8   8   CMP #$8E
01:D86E   8   8   BEQ $01:D883      ; A full result bypasses the delayed retirement path.
01:D870   8   8   LDA #$06
01:D872   8   8   STA $03           ; Only a two-unit addition still below capacity selects substate 6.
01:D874   8   8   LDA #$04
01:D876   8   8   STA $26           ; Wait four subsequent calls. Both energy writes have already occurred.
01:D878   8   8   RTS
```

### 01:D879

Finish a reserve scan or retire an accepted one-unit pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D879   8   8   INX
01:D87A   8   8   CPX #$04
01:D87C   8   8   BNE $01:D84A      ; Advance one byte at a time, stopping at index four.
01:D87E   8   8   LDA #$04
01:D880   8   8   STA $01           ; Retire the pickup even if no reserve had room.
01:D882   8   8   RTS
```

### 01:D885

Retire as soon as a reserve becomes full.

```asm
; Source    M   X   Instruction       Interpretation
01:D885   8   8   JSL $01802B       ; Issue the completion notification.
01:D889   8   8   BRA $01:D87E      ; Return through the common retirement selector.
```

### 01:D921

Wait before the delayed retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D921   8   8   DEC $26           ; Decrement the four-call timer.
01:D923   8   8   BNE $01:D92D      ; Nonzero returns immediately. No reserve byte is touched.
```

### 01:D927

Finish the delayed path.

```asm
; Source    M   X   Instruction       Interpretation
01:D927   8   8   JSL $01802B       ; Notify only after the delay.
01:D92B   8   8   BRA $01:D92E      ; Jump straight to the cleanup helper.
```

### 01:D92D

Return while still waiting.

```asm
; Source    M   X   Instruction       Interpretation
01:D92D   8   8   RTS               ; No further work on this call.
```

### 01:D92E

Common health pickup cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:D92E   8   8   JSL $02D928       ; Retire the actor directly.
01:D932   8   8   RTS
```

### 01:D88B

Prepare an HP-only refill when below capacity.

```asm
; Source    M   X   Instruction       Interpretation
01:D88B   8   8   LDA #$02
01:D88D   8   8   STA $03           ; Select HP substate 2.
01:D88F   8   8   LDA #$01
01:D891   8   8   STA $1F25         ; Set the seven control bytes and then the player control byte.
01:D894   8   8   STA $1F26
01:D897   8   8   STA $1F27
01:D89A   8   8   STA $1F28
01:D89D   8   8   STA $1F29
01:D8A0   8   8   STA $1F2A
01:D8A3   8   8   STA $1F2B
01:D8A6   8   8   STA $09E6
01:D8A9   8   8   LDA #$7F
01:D8AB   8   8   STA $1F4F         ; Use $7F for the shared collection latch.
01:D8AE   8   8   LDA #$80
01:D8B0   8   8   TSB $00           ; Set bit 7 of the item status.
01:D8B2   8   8   LDA #$04
01:D8B4   8   8   STA $26           ; Start a four-call interval per HP point.
01:D8B6   8   8   LDX #$08          ; Default to a budget of eight HP.
01:D8B8   8   8   LDA $0B
01:D8BA   8   8   AND #$7F
01:D8BC   8   8   BEQ $01:D8C0      ; A zero low-seven-bit selector retains eight. Other values replace it with two.
01:D8BE   8   8   LDX #$02
01:D8C0   8   8   STX $27           ; Store the HP budget separately from the interval.
01:D8C2   8   8   JSL $04D0E8       ; Begin the shared hold.
01:D8C6   8   8   RTS
```

### 01:D8C7

Advance the HP-only branch at four-call intervals.

```asm
; Source    M   X   Instruction       Interpretation
01:D8C7   8   8   LDA $09FF
01:D8CA   8   8   AND #$7F
01:D8CC   8   8   BEQ $01:D8F7      ; Zero HP aborts the refill.
01:D8CE   8   8   DEC $26
01:D8D0   8   8   BNE $01:D8FB      ; Wait until the interval expires.
01:D8D2   8   8   LDA #$04
01:D8D4   8   8   STA $26           ; Restore the four-call interval.
01:D8D6   8   8   LDA $09FF
01:D8D9   8   8   AND #$7F
01:D8DB   8   8   INC A             ; Add one to the masked HP.
01:D8DC   8   8   CMP $1FD2
01:D8DF   8   8   BCC $01:D8E8      ; Below capacity the new HP is accepted directly.
01:D8E1   8   8   LDA #$04
01:D8E3   8   8   STA $03           ; At capacity select release even when the item budget is not exhausted.
01:D8E5   8   8   LDA $1FD2         ; Clamp to the capacity byte.
01:D8E8   8   8   ORA #$80
01:D8EA   8   8   STA $09FF         ; Store HP with bit 7 set. The pause transfer uses a different raw-byte write.
```

### 01:D8EF

End HP service on exhaustion or the earlier release decision.

```asm
; Source    M   X   Instruction       Interpretation
01:D8EF   8   8   JSL $01802B
01:D8F3   8   8   DEC $27           ; Consume one unit of the item budget.
01:D8F5   8   8   BNE $01:D8FB      ; Return while units remain without undoing any release already selected.
01:D8F7   8   8   LDA #$04
01:D8F9   8   8   STA $03           ; An empty budget or aborted refill also selects release.
01:D8FB   8   8   RTS
```

### 01:D8FC

Release the ordinary HP hold.

```asm
; Source    M   X   Instruction       Interpretation
01:D8FC   8   8   STZ $1F25         ; Clear the seven control bytes.
01:D8FF   8   8   STZ $1F26
01:D902   8   8   STZ $1F27
01:D905   8   8   STZ $1F28
01:D908   8   8   STZ $1F29
01:D90B   8   8   STZ $1F2A
01:D90E   8   8   STZ $1F2B
01:D911   8   8   STZ $1F4F         ; Reset the shared collection latch.
01:D914   8   8   LDA #$04
01:D916   8   8   STA $01           ; Select primary retirement.
01:D918   8   8   LDA #$80
01:D91A   8   8   TRB $00           ; Clear the held status bit.
01:D91C   8   8   JSL $04D130       ; Release through the common helper. There is no branch back to storage.
01:D920   8   8   RTS
```

### 00:C830

Dispatch the pause reserve substate through two program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03
00:C832   8   8   JSR ($C838,X)     ; Offset 0 handles input. Offset 2 advances a transfer.
00:C835   8   8   JMP $CF2E         ; Both return into the common menu continuation.
```

### 00:C83C

Convert the even cursor code into a byte slot index.

```asm
; Source    M   X   Instruction       Interpretation
00:C83C   8   8   LDA $0A
00:C83E   8   8   STA $36           ; Save the previous cursor code.
00:C840   8   8   SEC
00:C841   8   8   SBC #$16          ; Subtract $16 from $16, $18, $1A or $1C.
00:C843   8   8   LSR A             ; Divide by two for index 0 through 3.
00:C844   8   8   TAX
00:C845   8   8   LDA $0A13         ; Read the input byte once for the subsequent tests.
00:C848   8   8   BIT #$0C
00:C84A   8   8   BEQ $00:C852      ; No vertical input leaves the current X intact for further tests.
00:C84C   8   8   TXA
00:C84D   8   8   EOR #$02          ; Toggle the row by XOR with 2.
00:C84F   8   8   TAX
00:C850   8   8   BRA $00:C886      ; Test whether the target slot is owned.
```

### 00:C852

Test the horizontal input bit $02.

```asm
; Source    M   X   Instruction       Interpretation
00:C852   8   8   BIT #$02
00:C854   8   8   BEQ $00:C866      ; If clear test the other direction.
00:C856   8   8   DEX
00:C857   8   8   TXA
00:C858   8   8   LSR A
00:C859   8   8   BCC $00:C886      ; An even decremented index can select a tank in the same pair.
00:C85B   8   8   LDA $28
00:C85D   8   8   STA $0A
00:C85F   8   8   JSR $C80C
00:C862   8   8   LDA #$00
00:C864   8   8   BRA $00:C878      ; Otherwise leave the reserve group.
```

### 00:C866

A lack of directional input permits the use test.

```asm
; Source    M   X   Instruction       Interpretation
00:C866   8   8   BIT #$01
00:C868   8   8   BEQ $00:C89F      ; Branch to $00:C89F with the original input byte still in A and the selected slot in X.
00:C86A   8   8   INX
00:C86B   8   8   TXA
00:C86C   8   8   LSR A
00:C86D   8   8   BCS $00:C886      ; An odd incremented index can select a tank in the same pair.
00:C86F   8   8   LDA #$1E
00:C871   8   8   STA $0A           ; The alternate route moves the cursor out of the reserve group.
00:C873   8   8   JSR $C987
00:C876   8   8   LDA #$04
00:C878   8   8   STA $02           ; Store the new menu group.
00:C87A   8   8   STZ $03           ; Reset the local substate.
00:C87C   8   8   JSR $C8D1
00:C87F   8   8   LDA #$3C
00:C881   8   8   JSR $D415
00:C884   8   8   BRA $00:C898
```

### 00:C886

Test ownership on navigation and publish the new cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C886   8   8   LDA $1FB7,X
00:C889   8   8   BPL $00:C86F      ; A nonnegative candidate byte leaves the group rather than selecting an absent slot.
00:C88B   8   8   TXA
00:C88C   8   8   ASL A
00:C88D   8   8   CLC
00:C88E   8   8   ADC #$16          ; Encode the accepted index as $16 plus twice the index.
00:C890   8   8   STA $0A           ; Install the cursor for a later use test.
00:C892   8   8   JSR $C8D1
00:C895   8   8   JSR $C8E9
```

### 00:C89F

Start a transfer for a nonempty reserve while health differs from capacity.

```asm
; Source    M   X   Instruction       Interpretation
00:C89F   8   8   BIT #$40
00:C8A1   8   8   BEQ $00:C8D0      ; Require input bit $40.
00:C8A3   8   8   LDA $0A8E
00:C8A6   8   8   BNE $00:C8D0      ; A nonzero character selector blocks use.
00:C8A8   8   8   LDA $09FF
00:C8AB   8   8   AND #$7F
00:C8AD   8   8   CMP $1FD2
00:C8B0   8   8   BEQ $00:C8D0      ; Compare masked HP for equality with capacity. No separate zero-HP guard appears in this fragment.
00:C8B2   8   8   STZ $2D           ; Clear the full-tank mode before checking energy.
00:C8B4   8   8   LDA $1FB7,X
00:C8B7   8   8   AND #$1F          ; Read the low five bits of the selected raw byte. This use test does not repeat the navigation ownership check.
00:C8B9   8   8   BEQ $00:C8D0      ; Zero units leave the menu idle.
00:C8BB   8   8   STX $2C           ; Latch the selected byte index.
00:C8BD   8   8   CMP #$0E
00:C8BF   8   8   BNE $00:C8C4      ; Only exactly 14 units earn double recovery.
00:C8C1   8   8   INC $2D           ; Set full mode to one.
00:C8C3   8   8   ASL A             ; Convert 14 units to 28 one-HP opportunities.
00:C8C4   8   8   STA $2B           ; Store remaining opportunities. A partial tank uses its unit count directly.
00:C8C6   8   8   LDA #$02
00:C8C8   8   8   STA $2A           ; Initialize the countdown to two.
00:C8CA   8   8   STA $34           ; Set the menu lock to two.
00:C8CC   8   8   LDA #$02
00:C8CE   8   8   STA $03           ; Select the transfer handler.
00:C8D0   8   8   RTS
```

### 00:C901

Count menu service calls in pairs.

```asm
; Source    M   X   Instruction       Interpretation
00:C901   8   8   DEC $2A
00:C903   8   8   BNE $00:C936      ; Skip HP and reserve writes until the countdown reaches zero.
00:C905   8   8   LDA #$02
00:C907   8   8   STA $2A           ; Restore two before servicing this opportunity.
```

### 00:C90B

Process one opportunity and compact after the final one.

```asm
; Source    M   X   Instruction       Interpretation
00:C90B   8   8   JSL $01802B       ; The CPU notification precedes even a step at capacity.
00:C90F   8   8   LDA $09FF
00:C912   8   8   CMP $1FD2         ; Compare the raw HP byte to capacity here, unlike the masked admission comparison.
00:C915   8   8   BEQ $00:C91B      ; Equality skips the HP increment only. The budget is still spent.
00:C917   8   8   INC A
00:C918   8   8   STA $09FF         ; Increase HP by one.
00:C91B   8   8   DEC $2B           ; Decrement the budget before choosing whether to drain energy.
00:C91D   8   8   LDA $2D
00:C91F   8   8   BEQ $00:C926      ; Partial mode always consumes a unit.
00:C921   8   8   LDA $2B
00:C923   8   8   LSR A             ; In full mode carry receives bit 0 of the new remaining count.
00:C924   8   8   BCC $00:C92B      ; Even remainder skips the unit debit. The first debit is on 28 to 27.
00:C926   8   8   LDX $2C
00:C928   8   8   DEC $1FB7,X       ; Subtract one from the selected raw reserve byte.
00:C92B   8   8   LDA $2B
00:C92D   8   8   BNE $00:C936      ; Continue while opportunities remain, independent of current HP.
00:C92F   8   8   JSR $CEAC         ; Pool and repack immediately on the last opportunity.
00:C932   8   8   STZ $34           ; Unlock the menu.
00:C934   8   8   STZ $03           ; Return to input substate zero.
00:C936   8   8   LDA #$30
00:C938   8   8   JSR $D521         ; The update tail runs on both countdown and service calls.
00:C93B   8   8   JSR $D485         ; Refresh the reserve presentation after mutation.
00:C93E   8   8   RTS
```

### 00:CEAC

Sum the contiguous owned prefix, then clear energy in every physical slot.

```asm
; Source    M   X   Instruction       Interpretation
00:CEAC   8   8   STZ $0000         ; Zero the byte accumulator in absolute scratch.
00:CEAF   8   8   LDX #$00
00:CEB1   8   8   LDA $1FB7,X
00:CEB4   8   8   BPL $00:CEC4      ; The first unowned byte ends summation immediately. Later energy is excluded.
00:CEB6   8   8   AND #$1F          ; Retain only the low five energy bits.
00:CEB8   8   8   CLC
00:CEB9   8   8   ADC $0000
00:CEBC   8   8   STA $0000         ; Accumulate the sum, at most 56 for four normal tanks.
00:CEBF   8   8   INX
00:CEC0   8   8   CPX #$04
00:CEC2   8   8   BNE $00:CEB1      ; Stop after four consecutive owned slots.
00:CEC4   8   8   LDX #$00          ; Restart from zero for a separate clearing loop.
00:CEC6   8   8   LDA #$80
00:CEC8   8   8   AND $1FB7,X
00:CECB   8   8   STA $1FB7,X       ; Keep only each ownership bit, including those after a gap.
00:CECE   8   8   INX
00:CECF   8   8   CPX #$04
00:CED1   8   8   BNE $00:CEC6      ; Clear all four payloads regardless of the earlier stop.
00:CED3   8   8   LDX #$00          ; Pack the retained sum from physical slot zero.
00:CED5   8   8   LDA $0000
00:CED8   8   8   BEQ $00:CEF3      ; A zero remainder ends packing.
00:CEDA   8   8   CMP #$0E
00:CEDC   8   8   BCS $00:CEE5      ; At least 14 units emit another full slot.
00:CEDE   8   8   ORA #$80
00:CEE0   8   8   STA $1FB7,X       ; Write the final partial value with ownership set.
00:CEE3   8   8   BRA $00:CEF3      ; A partial output finishes the pass.
```

### 00:CEE5

Emit a full reserve and advance.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE5   8   8   SEC
00:CEE6   8   8   SBC #$0E          ; Subtract 14 from the outstanding sum.
00:CEE8   8   8   STA $0000         ; Keep the remainder for the next iteration.
00:CEEB   8   8   LDA #$8E
00:CEED   8   8   STA $1FB7,X       ; Write $8E, a full owned slot.
00:CEF0   8   8   INX
00:CEF1   8   8   BRA $00:CED5      ; Repeat at the next byte. Valid four-slot energy totals bound the loop.
```

### 00:CEF3

Return to the transfer completion path.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF3   8   8   RTS               ; The caller clears the lock and menu substate.
```

## Sources

- `docs/levels/x3-event-review.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/pause-menus/native-reserve-transfers.json`
- `docs/parity/pause-menus/x3-reserve-transfer.csv`
- `XSharp/Engine/SubTanks.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Entities/Items/SmallHealthRecover.cs`
- `XSharp/Engine/Entities/Items/BigHealthRecover.cs`
- `XSharp.Tests/NativeReserveTransferTests.cs`

## Open questions

- Static control flow and an offline check against the existing controlled trace. The check used the initial raw inventory and selected slot from each group. It excluded alternate input actions, rendering, audio, lag and cursor pixels.
- XSharp CompactSubTanks sums every slot in OrderedSubTanks. The ROM stops summing at the first missing ownership flag. The existing managed comparison excludes the injected ownership gap. The ordinary first-free pickup produces a contiguous inventory, so the gap is not evidence of a normal campaign fault.
- BaseEngine.TryStoreSubTankHealth and TryUseSubTank do not locally express the $0A8E test. Other layers may already constrain the player character. The raw HP comparisons also differ between admission and transfer. No observed gameplay discrepancy is claimed.
- Stage placements, admission into the item scheduler and the full set of movement and cleanup helper effects were not traced. The inventory reconstruction fragment shows the high-nibble packing rule without identifying every path that enters it.
