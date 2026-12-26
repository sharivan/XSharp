# X3 — Volt Catfish charge effect in the scene pool

X3 USA has zero direct type-one placements for $0D. Two type-three $58 placements, stage $05 index 150 and stage $0C index 71, supply possible Volt Catfish encounters. The charge landing routine requests scene $0D independently of the projectile pool. It descends from 48 pixels above the camera, snaps to the live owner Y once, then waits at that position. The first two global termination checks bypass submission. The last check occurs inside the phase and allows a final submit and animation advance.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene record | +$00 | 1 | Zero is empty. The ordinary scan runs all nonzero statuses, the alternate scan runs only statuses with bit seven set. | `80:DB0F`, `80:DB34`, `80:DB38` |
| Scene record | +$01 | 1 | Primary mode. Zero initializes, two updates and four retires. Six, eight and ten alias two. | `01:CF28`, `01:CF3F`, `01:CF66` |
| Scene record | +$0A | 1 | Pool-local identifier doubled for the $80:F527 word table. | `80:DB17`, `80:DB3E` |
| Scene record | +$0E | 1 | Bit seven controls resubmission for positive statuses in the alternate pass. | `80:DB15`, `80:DB47` |
| Low WRAM | $1F54 | 2 | Two separately tested bytes. Main mode four or action ten suppresses the current update and schedules retirement. | `01:CF56`, `01:CF5D` |
| Scene record | +$02 | 1 | Even step offset zero descends and two waits without following the owner. | `01:CF69`, `01:CF9C` |
| Scene record | +$05 | 2 | Integer X copied at creation. No tracking in the two movement steps. | `13:F22A` |
| Scene record | +$08 | 2 | Integer Y replaced with camera Y minus 48 before descent. The final snap reads the live owner. | `13:F22F`, `01:CF4C`, `01:CF82`, `01:CF8F`, `01:CF96` |
| Scene record | +$1E | 2 | Absolute low-RAM address of the owning actor. Used for the live Y comparison and snap. | `13:F233`, `01:CF7C`, `01:CF7E`, `01:CF93` |
| Scene record | +$0B | 1 | The creator writes zero. Neither active phase indexes this byte. | `13:F204` |
| Scene record | +$11 | 1 | Initial attributes derived from the two owner flag bytes. | `13:F21D` |
| Scene record | +$16 | 1 | Directory index copied from the owner and incremented by one. | `13:F223` |
| Low WRAM | $1F56 | 1 | The third owner byte ends the attached phase when equal to $0E. | `01:CFA7` |
| Volt Catfish direct page | +$39 | 1 | Delay set to 20 even if the effect pool is full. | `13:EF67` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F541` | `F0 F5` | `80` | `80:F5F0` | `80:DB1B` | Offset $1A in the $F527 directory is shared with the alternate pass at $80:DB42. |
| `80:F5F1` | `28 CF 01` | encoded | `01:CF28` | `80:F5F0` | Scene ID $0D entry. |
| `01:CF2D` | `39 CF` | `01` | `01:CF39` | `01:CF2A` | Initialize. |
| `01:CF2F` | `56 CF` | `01` | `01:CF56` | `01:CF2A` | Update. |
| `01:CF31` | `B3 CF` | `01` | `01:CFB3` | `01:CF2A` | Remove. |
| `01:CF33` | `56 CF` | `01` | `01:CF56` | `01:CF2A` | Alias of active mode. |
| `01:CF35` | `56 CF` | `01` | `01:CF56` | `01:CF2A` | Alias of active mode. |
| `01:CF37` | `56 CF` | `01` | `01:CF56` | `01:CF2A` | Alias of active mode. |
| `01:CF53` | `67 B9 04` | encoded | `04:B967` | `01:CF52` | Initialize selector six. |
| `01:CF6F` | `36 D6 02` | encoded | `02:D636` | `01:CF6E` | Submit the scene record. |
| `01:CF73` | `4A B9 04` | encoded | `04:B94A` | `01:CF72` | Advance after submission. |
| `01:CFB4` | `28 D9 02` | encoded | `02:D928` | `01:CFB3` | Clear the slot. |
| `01:CF76` | `7A CF` | `01` | `01:CF7A` | `01:CF6B` | Descend in eight-pixel steps until the live owner is close. |
| `01:CF78` | `A7 CF` | `01` | `01:CFA7` | `01:CF6B` | Wait for owner substate fourteen. |
| `01:CFA1` | `67 B9 04` | encoded | `04:B967` | `01:CFA0` | Switch to selector fourteen on the snap update. |
| `13:F1FC` | `59 D8 02` | encoded | `02:D859` | `13:F1FB` | Search for a 32-byte scene record. |
| `13:F202` | `0A F2` | `13` | `13:F20A` | `13:F201` | Initialize only a free record. |
| `13:EF63` | `F9 F1` | `13` | `13:F1F9` | `13:EF62` | Try one charge effect after landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB07

Walk 40 scene slots from $1818 to $1CF8 inclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Start at the first 32-byte record.
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30          ; Dispatch uses byte A and byte indexes.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Ignore zero status.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear bit seven of +$0E before running the record.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A             ; Double ID $0D to $1A.
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Use word $F541 of the program bank directory.
80:DB1E   8   8   REP #$21          ; Use 16-bit A with carry clear to compute the next direct page.
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stop before $1D18.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Run the alternate pass over the same scene slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Empty entries proceed to the next slot.
80:DB38   8   8   BPL $80:DB47      ; Only negative status executes the handler on this pass.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same word directory and two-byte stride.
80:DB45   8   8   BRA $80:DB4F      ; Proceed directly to the next slot.
```

### 80:DB47

Consider submission without a controller update.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Skip submission if bit seven of +$0E is clear.
80:DB4B   8   8   JSL $02D636       ; Submit the retained state when that bit is set.
```

### 80:DB4F

Advance the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Add 32 bytes in 16-bit A.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; A new slot restores byte widths before dispatch.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F5F0

Call scene controller $0D in bank $01.

```asm
; Source    M   X   Instruction       Interpretation
80:F5F0   8   8   JSL $01CF28       ; The long call retains the record as direct page.
80:F5F4   8   8   RTS               ; Return to the selected slot loop.
```

### 01:CF28

Dispatch six main modes by even byte offsets.

```asm
; Source    M   X   Instruction       Interpretation
01:CF28   8   8   LDX $01
01:CF2A   8   8   JMP ($CF2D,X)     ; Four of six words resolve to one active handler.
```

### 01:CF39

Set the initial position relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
01:CF39   8   8   LDA #$04
01:CF3B   8   8   STA $12           ; Set group four.
01:CF3D   8   8   LDA #$02
01:CF3F   8   8   STA $01           ; Select active mode two.
01:CF41   8   8   STZ $18           ; Clear +$18.
01:CF43   8   8   REP #$20
01:CF45  16   8   LDA $1E60
01:CF48  16   8   SEC
01:CF49  16   8   SBC #$0030        ; Subtract 48 from camera Y as a word.
01:CF4C  16   8   STA $08           ; Replace the initial integer Y. The creator supplied X.
01:CF4E  16   8   SEP #$20
01:CF50   8   8   LDA #$06
01:CF52   8   8   JML $04B967       ; Start selector six without an active movement call.
```

### 01:CF56

Check two published owner bytes before any local phase.

```asm
; Source    M   X   Instruction       Interpretation
01:CF56   8   8   LDA $1F54
01:CF59   8   8   CMP #$04
01:CF5B   8   8   BEQ $01:CF64      ; Main mode four requests removal unconditionally.
01:CF5D   8   8   LDA $1F55
01:CF60   8   8   CMP #$0A
01:CF62   8   8   BNE $01:CF69      ; Otherwise only owner action ten requests removal here.
01:CF64   8   8   LDA #$04
01:CF66   8   8   STA $01           ; Select mode four and return without submitting or advancing.
01:CF68   8   8   RTL
```

### 01:CF69

Run the selected step, submit, then advance the script.

```asm
; Source    M   X   Instruction       Interpretation
01:CF69   8   8   LDX $02
01:CF6B   8   8   JSR ($CF76,X)     ; Use +$02 as an even byte offset into a same-bank subroutine table.
01:CF6E   8   8   JSL $02D636       ; Submit the result of the step.
01:CF72   8   8   JML $04B94A       ; Advance after submission.
```

### 01:CFB3

Retire the scene record.

```asm
; Source    M   X   Instruction       Interpretation
01:CFB3   8   8   JML $02D928       ; Tail transfer to the common header clear.
```

### 01:CF7A

Compare owner Y with the scene Y before any displacement.

```asm
; Source    M   X   Instruction       Interpretation
01:CF7A   8   8   REP #$30
01:CF7C  16  16   LDX $1E           ; Load the saved 16-bit slot address, with no local type or generation check.
01:CF7E  16  16   LDA $0008,X       ; Read the live owner Y.
01:CF81  16  16   SEC
01:CF82  16  16   SBC $08           ; Compute the 16-bit owner minus scene difference.
01:CF84  16  16   CMP #$0030
01:CF87  16  16   BMI $01:CF93      ; Use bit fifteen of difference minus 48. In ordinary room coordinates a gap below 48 snaps, including a negative gap.
01:CF89  16  16   LDA $08
01:CF8B  16  16   CLC
01:CF8C  16  16   ADC #$0008
01:CF8F  16  16   STA $08           ; At exactly 48 the effect still descends eight pixels.
01:CF91  16  16   BRA $01:CFA4      ; Skip the snap and normalize widths.
```

### 01:CF93

Snap directly to owner Y and change scripts.

```asm
; Source    M   X   Instruction       Interpretation
01:CF93  16  16   LDA $0008,X
01:CF96  16  16   STA $08           ; Write the current owner Y, with no subsequent tracking in phase two.
01:CF98  16  16   SEP #$30          ; Restore byte A and indexes before the script request.
01:CF9A   8   8   LDA #$02
01:CF9C   8   8   STA $02           ; Select phase two.
01:CF9E   8   8   LDA #$0E
01:CFA0   8   8   JSL $04B967       ; Start selector fourteen. The common tail still advances on this same update.
```

### 01:CFA4

Restore byte widths on both descent paths.

```asm
; Source    M   X   Instruction       Interpretation
01:CFA4   8   8   SEP #$30          ; The eight-pixel path reaches this SEP with word A and indexes. The snap path has already restored byte widths.
01:CFA6   8   8   RTS
```

### 01:CFA7

Inspect the third published byte only after the snap.

```asm
; Source    M   X   Instruction       Interpretation
01:CFA7   8   8   LDA $1F56
01:CFAA   8   8   CMP #$0E          ; Compare with substate fourteen.
01:CFAC   8   8   BNE $01:CFB2      ; All other values leave the effect in place.
01:CFAE   8   8   LDA #$04
01:CFB0   8   8   STA $01           ; Schedule removal. Unlike the main mode and action gates this path returns through submission and advancement.
01:CFB2   8   8   RTS
```

### 13:F1F9

Attempt the landing effect once from Volt Catfish.

```asm
; Source    M   X   Instruction       Interpretation
13:F1F9   8   8   REP #$10
13:F1FB   8  16   JSL $02D859       ; Probe the scene pool independently of projectile allocation.
13:F1FF   8  16   BNE $13:F207      ; Failure skips construction and the form write.
13:F201   8  16   JSR $F20A
13:F204   8  16   STZ $000B,X       ; Select form zero on success.
13:F207   8  16   SEP #$10          ; Restore byte indexes on both paths.
13:F209   8   8   RTS
```

### 13:F20A

Populate the 32-byte effect record and retain a link to the owner.

```asm
; Source    M   X   Instruction       Interpretation
13:F20A   8  16   REP #$10
13:F20C   8  16   LDA #$01
13:F20E   8  16   STA $0000,X       ; Activate with positive status one.
13:F211   8  16   LDA #$0D
13:F213   8  16   STA $000A,X       ; Store ID $0D in the scene pool.
13:F216   8  16   LDA $11
13:F218   8  16   ORA $38
13:F21A   8  16   CLC
13:F21B   8  16   ADC #$02
13:F21D   8  16   STA $0011,X       ; Combine both owner flag bytes by OR, then add two.
13:F220   8  16   LDA $16
13:F222   8  16   INC A
13:F223   8  16   STA $0016,X       ; Use the owner directory plus one.
13:F226   8  16   REP #$20
13:F228  16  16   LDA $05
13:F22A  16  16   STA $0005,X       ; Copy integer X once.
13:F22D  16  16   LDA $08
13:F22F  16  16   STA $0008,X       ; The copied Y will be replaced on initialization.
13:F232  16  16   TDC
13:F233  16  16   STA $001E,X       ; Store the owner direct page at the last word of the 32-byte record.
13:F236  16  16   SEP #$20          ; Restore byte A, retaining wide indexes for the form write.
13:F238   8  16   RTS
```

### 13:EC64

Publish Volt Catfish state for the effect before the owner animation advances.

```asm
; Source    M   X   Instruction       Interpretation
13:EC64   8   8   LDA $01
13:EC66   8   8   STA $1F54         ; Publish primary mode.
13:EC69   8   8   LDA $02
13:EC6B   8   8   STA $1F55         ; Publish current action.
13:EC6E   8   8   LDA $03
13:EC70   8   8   STA $1F56         ; Publish the nested step.
13:EC73   8   8   JSL $02D636
13:EC77   8   8   JSL $04B94A       ; The state snapshot precedes this animation advance.
13:EC7B   8   8   JML $04BCA2
```

### 13:EF5A

Request the charge effect at the end of the landing sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:EF5A   8   8   LDA $0F
13:EF5C   8   8   BPL $13:EF75      ; The landing marker must have bit seven set.
13:EF5E   8   8   LDA #$08
13:EF60   8   8   STA $03           ; Select step eight before requesting the effect.
13:EF62   8   8   JSR $F1F9         ; Run the one-shot scene allocation.
13:EF65   8   8   LDA #$14
13:EF67   8   8   STA $39           ; The parent delay becomes 20 regardless of allocation success.
13:EF69   8   8   LDA #$74
13:EF6B   8   8   JSL $01802B
13:EF6F   8   8   LDA #$0C
13:EF71   8   8   JSL $04B967       ; Start the next owner script.
13:EF75   8   8   RTS
```

### 02:D859

Search the same 40-record pool visited by the scene dispatchers.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; First record at $1818.
02:D85E  16  16   LDA $0000,X       ; A free slot requires a zero header word, including the mode byte.
02:D861  16  16   BEQ $02:D8C1      ; Branch to the success exit with Z set.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Add $20 for each occupied record.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Stop before $1D18.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return one with Z clear on failure.
02:D872   8  16   RTL
```

### 02:D8C1

Return the free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP #$22 sets Z explicitly, restores eight-bit A and retains 16-bit X for the constructor.
02:D8C3   8  16   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-volt-catfish.md`
- `docs/bosses/encounters/X3-VoltCatfish.md`
- `XSharp.Bosses.X3/VoltCatfishCharge.cs`
- `XSharp.Bosses.X3/VoltCatfish.cs`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`
- `XSharp.Tests/X3VoltCatfishControlTests.cs`

## Open questions

- The native scene slot carries a raw address and reads a global state triple. VoltCatfishCharge also checks a live entity reference and uses named owner phases. The effect of a slot reuse or a stale triple was not measured.
- The port obtains camera Y during Start. The native handler samples it on the first scene pass. A moving camera between allocation and initialization, a full pool, a gap of exactly 48 and an owner step change during the snap would distinguish the relevant boundaries. No live timing or hosted replay was tested.
- The other immediate $0D constructor at $07:D2D3 uses the projectile allocator and a different record size. Its ID does not select this scene handler.
