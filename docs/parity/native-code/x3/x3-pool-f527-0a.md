# X3 — Delayed camera-center effect from player action $5A

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The type 1 placement inventory contains no $0A row. Player action $5A substate $1C provides an explicit producer after a 20-count delay. Its only attempt selects subtype one and advances the parent even if all 40 records are occupied. On the first actual effect dispatch the actor takes a world-space snapshot of the view center. It waits 32 further controller calls, then either retires on a stored negative flag or advances its script and submits. A positive slot does not advance in the restricted pass. The same numeric ID written through $02:D8A7 or $02:D8DE belongs to a different pool. XSharp comparisons should count controller invocations separately from rendered frames and model a failed request without retry.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small object D=$1818 + $20 times slot index | +$00 | 1 | Activity one after allocation. It is positive, so the restricted pass skips logic. | `04:9774`, `80:DB0F`, `80:DB34` |
| Small object D=$1818 + $20 times slot index | +$01 | 1 | Local phase. Any nonzero value enters the delay and script handler. | `01:F56E`, `01:F572` |
| Small object D=$1818 + $20 times slot index | +$05 | 2 | World X sampled once from camera X plus 128. | `01:F58A` |
| Small object D=$1818 + $20 times slot index | +$08 | 2 | World Y sampled once from camera Y plus 112. | `01:F593` |
| Small object D=$1818 + $20 times slot index | +$0A | 1 | Family-local ID $0A used by both passes. | `04:9779`, `80:DB17`, `80:DB3E` |
| Small object D=$1818 + $20 times slot index | +$0B | 1 | Player producer writes one. Initialization distinguishes zero from all nonzero bytes. | `04:977E`, `01:F57A` |
| Small object D=$1818 + $20 times slot index | +$0C | 1 | Hold timer set to 32 and tested before decrement. | `01:F599`, `01:F5A5`, `01:F5A9` |
| Small object D=$1818 + $20 times slot index | +$0E | 1 | Submission flag. Its sign controls restricted resubmission. | `80:DB15`, `80:DB47`, `02:D92E` |
| Small object D=$1818 + $20 times slot index | +$0F | 1 | Previously stored script flag. A negative byte selects release before any advance. | `01:F5AC`, `01:F5AE` |
| Small object D=$1818 + $20 times slot index | +$11 | 1 | Constant flags $32. | `01:F576` |
| Small object D=$1818 + $20 times slot index | +$16 | 1 | Script group $19. | `01:F59D` |
| Small object D=$1818 + $20 times slot index | +$18 | 1 | Variant field, zero or $60. | `01:F580` |
| Player D=$09D8 | +$03 | 1 | Substate byte indexing the action-specific word list. The allocation state is $1C. | `04:956B`, `04:9754`, `04:9793` |
| Player D=$09D8 | +$4E | 1 | Countdown reused for the 60, 20 and 220 intervals. | `04:9746`, `04:9758`, `04:976A`, `04:9785`, `04:979C` |
| Low WRAM | $1F29 | 1 | Nonzero selects restricted dispatch. | `80:DA16` |
| Low WRAM | $0CC8 | 1 | A nonzero value holds substate $1A before the allocation timer is initialized. | `04:974D` |
| Low WRAM | $1E5D | 2 | Primary camera integer X. | `01:F584` |
| Low WRAM | $1E60 | 2 | Primary camera integer Y. | `01:F58C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F53B` | `E1 F5` | `80` | `80:F5E1` | `80:DB1B` | Both type 1 passes use ID $0A times two in bank $80. |
| `80:F53B` | `E1 F5` | `80` | `80:F5E1` | `80:DB42` | Both type 1 passes use ID $0A times two in bank $80. |
| `80:F5E2` | `6E F5 01` | encoded | `01:F56E` | `80:F5E1` | Long operand of the ID $0A bridge. |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Restricted pass from the object scheduler. |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Ordinary pass from the same scheduler. |
| `04:9572` | `9C 97` | `04` | `04:979C` | `04:956D` | Action $5A substate $02 uses this program-bank vector. |
| `04:9578` | `9C 97` | `04` | `04:979C` | `04:956D` | Action $5A substate $08 uses this program-bank vector. |
| `04:9586` | `1C 97` | `04` | `04:971C` | `04:956D` | Action $5A substate $16 uses this program-bank vector. |
| `04:9588` | `9C 97` | `04` | `04:979C` | `04:956D` | Action $5A substate $18 uses this program-bank vector. |
| `04:958A` | `4D 97` | `04` | `04:974D` | `04:956D` | Action $5A substate $1A uses this program-bank vector. |
| `04:958C` | `6A 97` | `04` | `04:976A` | `04:956D` | Action $5A substate $1C uses this program-bank vector. |
| `04:958E` | `9C 97` | `04` | `04:979C` | `04:956D` | Action $5A substate $1E uses this program-bank vector. |
| `04:9590` | `A5 97` | `04` | `04:97A5` | `04:956D` | Action $5A substate $20 uses this program-bank vector. |
| `01:F5A2` | `67 B9 04` | encoded | `04:B967` | `01:F5A1` | Initialize script zero. |
| `01:F5B1` | `28 D9 02` | encoded | `02:D928` | `01:F5B0` | Release without event-marker processing. |
| `01:F5B5` | `4A B9 04` | encoded | `04:B94A` | `01:F5B4` | Step the script after the delay. |
| `01:F5B9` | `36 D6 02` | encoded | `02:D636` | `01:F5B8` | Test submission against the current camera. |
| `04:976F` | `59 D8 02` | encoded | `02:D859` | `04:976E` | Player-side allocation of the actual type 1 pool. |
| `04:978E` | `DC B1 00` | encoded | `00:B1DC` | `04:978D` | Shared scheduling helper. |
| `04:97C4` | `EA A6` | `04` | `04:A6EA` | `04:97C3` | Local player exit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DA16

Choose the restricted small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29         ; A nonzero gate at $1F29 selects the pass with an activity sign test.
80:DA19   8   8   BEQ $80:DA20      ; Zero chooses the ordinary pass.
80:DA1B   8   8   JSR $DB2C         ; Only negative activity bytes receive a controller call in this pass.
80:DA1E   8   8   BRA $80:DA23      ; Do not also process the ordinary pass.
```

### 80:DA20

Select the ordinary small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Dispatch every nonzero slot in order.
```

### 80:DB07

Ordinary type 1 pass in the $80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; First of forty slots.
80:DB0C  16   8   TCD               ; The slot is the direct page.
80:DB0D  16   8   SEP #$30          ; Set both widths to byte before reading the slot.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip zero activity.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear the old submission high bit.
80:DB17   8   8   LDA $0A           ; Read the ID from +$0A.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX               ; Double it into a byte offset.
80:DB1B   8   8   JSR ($F527,X)     ; ID $0A selects word $80:F53B.
80:DB1E   8   8   REP #$21          ; Restore word A and clear carry for the pool stride.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Advance $20 bytes.
80:DB24  16   8   CMP #$1D18        ; Stop at exclusive end $1D18.
80:DB27  16   8   BCC $80:DB0C      ; Repeat below the limit.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Restricted pass through the same type 1 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818        ; Restart at $1818.
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30          ; Use byte A and indices.
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip inactive records.
80:DB38   8   8   BPL $80:DB47      ; A positive activity byte bypasses logic and can only resubmit.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Negative activity permits a fresh controller pass.
80:DB3E   8   8   LDA $0A           ; Read the same family-local selector.
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same bank-relative directory.
80:DB45   8   8   BRA $80:DB4F      ; Go to the slot advance.
```

### 80:DB47

Restricted resubmission and slot advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Without bit 7 set at +$0E the positive slot does nothing.
80:DB4B   8   8   JSL $02D636       ; Submit the previous state without touching the controller timer.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Stride $20.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Continue through the forty-slot pool.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F5E1

Type 1 ID $0A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F5E1   8   8   JSL $01F56E       ; Use the long target under bank $01.
80:F5E5   8   8   RTS               ; Return to the selected small-object loop.
```

### 01:F56E

Capture the view center exactly once.

```asm
; Source    M   X   Instruction       Interpretation
01:F56E   8   8   LDA $01
01:F570   8   8   BNE $01:F5A5      ; Any nonzero local phase skips initialization.
01:F572   8   8   INC $01           ; Advance zero to one.
01:F574   8   8   LDA #$32
01:F576   8   8   STA $11           ; Write flags $32.
01:F578   8   8   LDA #$00
01:F57A   8   8   LDX $0B
01:F57C   8   8   BEQ $01:F580      ; Parameter zero preserves the zero in A.
01:F57E   8   8   LDA #$60
01:F580   8   8   STA $18           ; Set +$18 to zero or $60. The reviewed player producer supplies one and selects $60.
01:F582   8   8   REP #$21          ; Enable word A and clear carry for X addition.
01:F584  16   8   LDA $1E5D
01:F587  16   8   ADC #$0080
01:F58A  16   8   STA $05           ; Set integer X to primary camera X plus 128.
01:F58C  16   8   LDA $1E60
01:F58F  16   8   CLC
01:F590  16   8   ADC #$0070
01:F593  16   8   STA $08           ; Set integer Y to primary camera Y plus 112. The two fractional bytes are untouched.
01:F595  16   8   SEP #$20
01:F597   8   8   LDA #$20
01:F599   8   8   STA $0C           ; Start the waiting counter at 32.
01:F59B   8   8   LDA #$19
01:F59D   8   8   STA $16           ; Use script group $19.
01:F59F   8   8   LDA #$00
01:F5A1   8   8   JML $04B967       ; Tail-call selector zero initialization. The initial pass does not submit the slot or consume a hold tick.
```

### 01:F5A5

Hold for 32 additional dispatches.

```asm
; Source    M   X   Instruction       Interpretation
01:F5A5   8   8   LDA $0C
01:F5A7   8   8   BEQ $01:F5AC      ; The countdown must already be zero before the terminal flag is tested.
01:F5A9   8   8   DEC $0C           ; Decrement and return even when reaching zero.
01:F5AB   8   8   RTL               ; The first possible flag check is controller invocation 34 including initialization.
```

### 01:F5AC

Retire on the previously stored script flag.

```asm
; Source    M   X   Instruction       Interpretation
01:F5AC   8   8   LDA $0F
01:F5AE   8   8   BPL $01:F5B4      ; A clear sign bit continues.
01:F5B0   8   8   JML $02D928       ; Tail-call the direct release entry. It clears slot header words and does not consult a marker at +$0C.
```

### 01:F5B4

Advance the script before submission.

```asm
; Source    M   X   Instruction       Interpretation
01:F5B4   8   8   JSL $04B94A       ; Only the old flag gated this call. A newly negative flag is observed on the next logic pass.
01:F5B8   8   8   JML $02D636       ; Submit the original world coordinate relative to the current camera. A failed draw test alone does not select retirement.
```

### 02:D928

Marker-independent retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and phase.
02:D92C  16   8   STZ $02           ; Clear +$02 and +$03.
02:D92E  16   8   STZ $0E           ; Clear submission and script flags together.
02:D930  16   8   SEP #$20          ; Return with a byte accumulator.
02:D932   8   8   RTL
```

### 04:956B

Player action $5A substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:956B   8   8   LDX $03           ; The player direct page is $09D8. Use its raw even substate byte with byte indices.
04:956D   8   8   JMP ($9570,X)     ; Jump through the word table at $04:9570. Three of the nearby entries use the same countdown routine.
```

### 04:971C

Prior substate $16 establishes the long wait.

```asm
; Source    M   X   Instruction       Interpretation
04:971C   8   8   LDA #$55
04:971E   8   8   JSR $A5D9         ; Invoke the player helper with A=$55.
04:9721   8   8   JSL $02D6F8       ; Call the movement helper.
04:9725   8   8   REP #$20
04:9727  16   8   LDA #$FA80
04:972A  16   8   CMP $1C           ; Compare $FA80 against the stored vertical word.
04:972C  16   8   BMI $04:9730      ; Skip the replacement when the wrapped subtraction is negative.
04:972E  16   8   STA $1C           ; Otherwise replace the stored vertical word.
04:9730  16   8   SEP #$20
04:9732   8   8   LDA $5E
04:9734   8   8   BIT #$04
04:9736   8   8   BEQ $04:9748      ; Require bit 2 at +$5E before advancing.
04:9738   8   8   INC $03
04:973A   8   8   INC $03           ; Move from substate $16 to $18.
04:973C   8   8   LDA #$00
04:973E   8   8   CLC
04:973F   8   8   ADC $6F
04:9741   8   8   JSR $B8F4         ; Use the current byte at +$6F for this selection.
04:9744   8   8   LDA #$3C
04:9746   8   8   STA $4E           ; Set +$4E to 60 for the next countdown routine.
04:9748   8   8   JSL $04B94A       ; Advance the player script.
04:974C   8   8   RTS
```

### 04:974D

Substate $1A waits for the $0CC8 record.

```asm
; Source    M   X   Instruction       Interpretation
04:974D   8   8   LDA $0CC8
04:9750   8   8   BNE $04:9769      ; Return unchanged while the tested byte is nonzero.
04:9752   8   8   INC $03
04:9754   8   8   INC $03           ; Advance to substate $1C.
04:9756   8   8   LDA #$14
04:9758   8   8   STA $4E           ; Set a 20-call delay before the single allocation attempt.
04:975A   8   8   LDA #$DC
04:975C   8   8   STA $00F2         ; Write $DC to absolute $00F2.
04:975F   8   8   PHD
04:9760   8   8   PEA $0000
04:9763   8   8   PLD               ; Temporarily use direct page zero.
04:9764   8   8   JSL $00B4FF       ; Run the common helper with the temporary direct page.
04:9768   8   8   PLD               ; Restore the player slot.
04:9769   8   8   RTS
```

### 04:976A

Request one small object when the countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
04:976A   8   8   DEC $4E
04:976C   8   8   BNE $04:979B      ; A nonzero remainder skips the attempt and all following phase changes.
04:976E   8   8   JSL $02D859       ; Search the $1818 pool. The helper returns byte A and word X, with Z set only on a vacancy.
```

### 04:9772

Failure skips the object stores only.

```asm
; Source    M   X   Instruction       Interpretation
04:9772   8  16   BNE $04:9781      ; A full pool jumps to the same continuation without a child.
04:9774   8  16   INC $0000,X       ; A vacant word starts with byte zero, so activity becomes positive one.
04:9777   8  16   LDA #$0A
04:9779   8  16   STA $000A,X       ; Write ID $0A into the child record.
04:977C   8  16   LDA #$01
04:977E   8  16   STA $000B,X       ; Use parameter one. No owner address is stored here.
04:9781   8  16   SEP #$10          ; Restore byte indices on both paths.
```

### 04:9783

Advance the player even when the pool is full.

```asm
; Source    M   X   Instruction       Interpretation
04:9783   8   8   LDA #$DC
04:9785   8   8   STA $4E           ; Set the next delay to 220.
04:9787   8   8   STZ $1F22         ; Clear the byte at $1F22.
04:978A   8   8   STZ $1F18         ; Clear the object resource selector.
04:978D   8   8   JSL $00B1DC       ; Schedule the related task through the shared helper.
04:9791   8   8   INC $03
04:9793   8   8   INC $03           ; Advance the player by another two to substate $1E.
04:9795   8   8   LDY #$AE
04:9797   8   8   JSL $01805B       ; Issue the next command regardless of allocation success.
04:979B   8   8   RTS               ; No retry state is installed.
```

### 04:979C

Shared countdown in the player sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:979C   8   8   DEC $4E
04:979E   8   8   BNE $04:97A4      ; A nonzero post-decrement value keeps the same substate.
04:97A0   8   8   INC $03
04:97A2   8   8   INC $03           ; On expiry advance the substate by two in total.
04:97A4   8   8   RTS
```

### 04:97A5

Substate $20 waits for another global byte.

```asm
; Source    M   X   Instruction       Interpretation
04:97A5   8   8   LDA $0040
04:97A8   8   8   BEQ $04:97AB      ; A zero value permits cleanup.
04:97AA   8   8   RTS               ; Otherwise remain in this substate.
```

### 04:97AB

Finish the reviewed player sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:97AB   8   8   STZ $30           ; Clear the three player control bytes.
04:97AD   8   8   STZ $64
04:97AF   8   8   STZ $7D
04:97B1   8   8   STZ $1F4F         ; Clear the two global control bytes.
04:97B4   8   8   STZ $1F45
04:97B7   8   8   LDA $1F54
04:97BA   8   8   STA $09D6         ; Restore the low saved byte at $09D6.
04:97BD   8   8   LDA $1F55
04:97C0   8   8   STA $09D7         ; Restore the high byte at $09D7.
04:97C3   8   8   JMP $A6EA         ; Hand off to the shared player exit.
```

### 02:D859

Search only the forty small-object records.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30          ; Use word A and indices.
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Require both activity and phase to be zero.
02:D861  16  16   BEQ $02:D8C1      ; A zero word selects the success exit.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Add the $20-byte record stride.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; The exclusive upper bound is $1D18.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A=1 clears Z on exhaustion. X remains word sized.
02:D872   8  16   RTL
```

### 02:D8C1

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, preserving the word address in X.
02:D8C3   8  16   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-actor-helit.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- The specific route into action $5A and actual occupancy on the spawn tick remain unverified. No additional producer for the zero variant was established.
- The data for the selected script and its exact termination time were not inspected. This is a static control-flow review without a rendered or in-game identity claim.
