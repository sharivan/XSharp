# X2 — Two setup destinations and the delayed display-control write

Static X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The bank $00 transition code calls $87AF with byte A and indices. X is a byte destination selector, consumed once before the loop reuses X. With boot DBR $06, X zero selects VRAM word addresses $1000..10FF and X one selects $0000..00FF. Each call issues 16 groups of two runs of eight word stores. Fifteen caller pairs request zero then one. Two standalone calls select zero and one selects one. The $87A5 wrapper forwards incoming X with D temporarily zero. The routine temporarily masks interrupt sources, blanks the display and disables HDMA. It ends by zeroing the display shadow and enabling NMI from the current control shadow. There is no matching in-routine hardware unblank or HDMA restore. For a controller trace, distinguish writes to RAM from the later publication by relocated interrupt code.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page | +$02 | 1 | Outer count copied from A then shifted twice in each of two passes. Four shifts leave zero for all sixteen inputs. The adapter explicitly selects page zero. | `00:87A9`, `00:87CB`, `00:87D1`, `00:87D9`, `00:87EC` |
| Stack during each group | +$01 | 1 | While the saved byte is on top of the stack, S+1 holds the unshifted group count 0 through 15. Two inner passes share the same push. | `00:87CA`, `00:87EE`, `00:87EF`, `00:87F0`, `00:87F2` |
| Data bank $06 | $8176 | 2 | Two observed single-byte selectors with stride one. X zero reads $10 and X one reads $00. The selected byte becomes the high byte of the hardware word address. | `00:803B`, `00:87C2`, `00:87C5` |
| Low RAM mirror | $00B4 | 1 | Display shadow. The entry helper sets bit 7 in RAM and hardware. The exit clears RAM only. Relocated code later publishes the current value. | `00:80B2`, `08:E469`, `08:E471`, `00:87F4`, `08:832B`, `08:832D` |
| Low RAM mirror | $00C3 | 1 | Interrupt enable shadow. Observed values include $B1 and $81. Entry masks to bit 0 and exit forces bit 7 on. Neither helper writes this RAM byte. | `00:80B6`, `00:886B`, `08:E484`, `08:E47B` |
| Low RAM mirror | $00C4 | 1 | HDMA shadow, explicitly cleared by one caller. The service changes the hardware register alone. The frame path may republish this byte. | `00:88AA`, `00:88AC`, `08:8314`, `08:8316` |
| CPU I/O | $4200 | 1 | NMITIMEN. The mask helper disables the interrupt sources, preserving only automatic read enable. The restore helper uses the current shadow OR $80. | `08:E489`, `08:E480`, `00:80B8` |
| CPU I/O | $420C | 1 | HDMAEN. Disabled before the loop. Separate setup work may disable it again. The interrupt path can publish the RAM mask. | `00:87B3`, `00:8811`, `08:8316` |
| CPU I/O | $4210 | 1 | RDNMI. The first read acknowledges status. Bit 7 set selects one additional read. | `08:E461`, `08:E464`, `08:E466` |
| PPU I/O | $2100 | 1 | INIDISP. Set to forced blank immediately. A separate frame branch publishes the current shadow. | `08:E46E`, `08:832D` |
| PPU I/O | $2115 | 1 | Increment the word address after a high-port write using a step of one. | `00:87BC` |
| PPU I/O | $2116 | 2 | Word address, loaded in two byte writes. Low byte zero and indexed high byte. | `00:87BF`, `00:87C2`, `00:87C5` |
| PPU I/O | $2118 | 2 | Adjacent data ports written by one word store. X counts down through zero. Y counts two runs and the saved group count stops before 16. | `00:87E1`, `00:87E3`, `00:87E7`, `00:87EC`, `00:87F0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:87B0` | `84 E4 08` | encoded | `08:E484` | `00:87AF` | Bank $08 mask helper. The long operand includes the bank byte. |
| `00:87B7` | `61 E4 08` | encoded | `08:E461` | `00:87B6` | Bank $08 forced blank helper. |
| `00:87F8` | `7B E4 08` | encoded | `08:E47B` | `00:87F7` | Bank $08 restore helper. |
| `00:87C3` | `76 81` | `06` | `06:8176` | `00:87C2` | Base of a byte-indexed address selector. The operand carries $8176 and boot DBR supplies $06. |
| `00:87AB` | `AF 87` | `00` | `00:87AF` | `00:87AA` | Local program-bank call from the D-saving adapter. |
| `00:886F` | `7B E4 08` | encoded | `08:E47B` | `00:886E` | A second use corroborates the shadow-driven interrupt write. |
| `00:81F0` | `AF 87` | `00` | `00:87AF` | `00:81EF` | First setup pass, X zero. |
| `00:81F5` | `AF 87` | `00` | `00:87AF` | `00:81F4` | Second setup pass, X one. |
| `00:827F` | `AF 87` | `00` | `00:87AF` | `00:827E` | First setup pass, X zero. |
| `00:8284` | `AF 87` | `00` | `00:87AF` | `00:8283` | Second setup pass, X one. |
| `00:88B1` | `AF 87` | `00` | `00:87AF` | `00:88B0` | First setup pass, X zero. |
| `00:88B6` | `AF 87` | `00` | `00:87AF` | `00:88B5` | Second setup pass, X one. |
| `00:89FF` | `AF 87` | `00` | `00:87AF` | `00:89FE` | First setup pass, X zero. |
| `00:8A04` | `AF 87` | `00` | `00:87AF` | `00:8A03` | Second setup pass, X one. |
| `00:8E41` | `AF 87` | `00` | `00:87AF` | `00:8E40` | First setup pass, X zero. |
| `00:8E46` | `AF 87` | `00` | `00:87AF` | `00:8E45` | Second setup pass, X one. |
| `00:8E7A` | `AF 87` | `00` | `00:87AF` | `00:8E79` | First setup pass, X zero. |
| `00:8E7F` | `AF 87` | `00` | `00:87AF` | `00:8E7E` | Second setup pass, X one. |
| `00:9067` | `AF 87` | `00` | `00:87AF` | `00:9066` | First setup pass, X zero. |
| `00:906C` | `AF 87` | `00` | `00:87AF` | `00:906B` | Second setup pass, X one. |
| `00:9219` | `AF 87` | `00` | `00:87AF` | `00:9218` | First setup pass, X zero. |
| `00:921E` | `AF 87` | `00` | `00:87AF` | `00:921D` | Second setup pass, X one. |
| `00:969B` | `AF 87` | `00` | `00:87AF` | `00:969A` | First setup pass, X zero. |
| `00:96A0` | `AF 87` | `00` | `00:87AF` | `00:969F` | Second setup pass, X one. |
| `00:9738` | `AF 87` | `00` | `00:87AF` | `00:9737` | First setup pass, X zero. |
| `00:973D` | `AF 87` | `00` | `00:87AF` | `00:973C` | Second setup pass, X one. |
| `00:9757` | `AF 87` | `00` | `00:87AF` | `00:9756` | Standalone X one setup. |
| `00:97B0` | `AF 87` | `00` | `00:87AF` | `00:97AF` | First setup pass, X zero. |
| `00:97B5` | `AF 87` | `00` | `00:87AF` | `00:97B4` | Second setup pass, X one. |
| `00:99CC` | `AF 87` | `00` | `00:87AF` | `00:99CB` | First setup pass, X zero. |
| `00:99D1` | `AF 87` | `00` | `00:87AF` | `00:99D0` | Second setup pass, X one. |
| `00:9C2A` | `AF 87` | `00` | `00:87AF` | `00:9C29` | First setup pass, X zero. |
| `00:9C2F` | `AF 87` | `00` | `00:87AF` | `00:9C2E` | Second setup pass, X one. |
| `00:9D45` | `AF 87` | `00` | `00:87AF` | `00:9D44` | First setup pass, X zero. |
| `00:9D4A` | `AF 87` | `00` | `00:87AF` | `00:9D49` | Second setup pass, X one. |
| `00:9E7D` | `AF 87` | `00` | `00:87AF` | `00:9E7C` | Checkpoint path, X zero. |
| `00:9F39` | `AF 87` | `00` | `00:87AF` | `00:9F38` | Single X zero setup before the tail jump. |
| `00:A1CF` | `AF 87` | `00` | `00:87AF` | `00:A1CE` | First setup pass, X zero. |
| `00:A1D4` | `AF 87` | `00` | `00:87AF` | `00:A1D3` | Second setup pass, X one. |
| `00:9E80` | `5F 81` | `00` | `00:815F` | `00:9E7F` | Checkpoint continuation calls the scheduler helper. |
| `00:9F3C` | `5F 81` | `00` | `00:815F` | `00:9F3B` | This single-setup path uses a tail jump. |
| `00:88BF` | `FC 87` | `00` | `00:87FC` | `00:88BE` | Later channel reset distinct from the hardware store inside $87AF. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:87AF

Mask, blank and choose the destination.

```asm
; Source    M   X   Instruction       Interpretation
00:87AF   8   8   JSL $08E484       ; Preserve only bit 0 of the control shadow in hardware. X survives all three far helpers.
00:87B3   8   8   STZ $420C         ; Disable all HDMA channels without writing their RAM mask.
00:87B6   8   8   JSL $08E461       ; Acknowledge the NMI status and assert forced blank.
00:87BA   8   8   LDA #$80          ; Byte immediate requires M8 on entry.
00:87BC   8   8   STA $2115         ; Advance the VRAM word address by one on a high-port write.
00:87BF   8   8   STZ $2116         ; Clear the destination low byte.
00:87C2   8   8   LDA $8176,X       ; Index two observed byte choices through DBR $06. The program bank supplies the JSR target separately.
00:87C5   8   8   STA $2117         ; Install the selected address high byte.
00:87C8   8   8   LDA #$00          ; Start the outer counter at zero.
```

### 00:87CA

Save the group counter and prepare a bounded run.

```asm
; Source    M   X   Instruction       Interpretation
00:87CA   8   8   PHA               ; Save one byte per group. The matching PLA follows both runs.
00:87CB   8   8   STA $02           ; Use the direct-page byte as a disposable shift register.
00:87CD   8   8   LDY #$02          ; Two passes per counter. This immediate needs eight-bit indices.
00:87CF   8   8   LDA #$00          ; Both passes start here.
00:87D1   8   8   LSR $02           ; Shift the next decision into carry.
00:87D3   8   8   BCC $00:87D6      ; Clear carry skips the decrement.
00:87D5   8   8   DEC A
00:87D6   8   8   XBA               ; Exchange accumulator bytes to retain the first decision.
00:87D7   8   8   LDA #$00
00:87D9   8   8   LSR $02           ; The second shift replaces carry.
00:87DB   8   8   BCC $00:87DE      ; Clear carry skips the second decrement.
00:87DD   8   8   DEC A
00:87DE   8   8   XBA               ; Finish assembling the pending word.
00:87DF   8   8   LDX #$07          ; Start the eight-store run at seven, replacing the selector.
```

### 00:87E1

Write one run.

```asm
; Source    M   X   Instruction       Interpretation
00:87E1   8   8   REP #$20          ; Widen only A.
00:87E3  16   8   STA $2118         ; Each 16-bit STA touches both adjacent ports.
00:87E6  16   8   DEX               ; DEX remains eight-bit. Zero still schedules one more store.
00:87E7  16   8   BPL $00:87E3      ; Loop on nonnegative X. Exit after X wraps to $FF.
```

### 00:87E9

Advance the two nested counts.

```asm
; Source    M   X   Instruction       Interpretation
00:87E9  16   8   SEP #$20          ; Restore M8 before pulling the counter.
00:87EB   8   8   DEY
00:87EC   8   8   BNE $00:87CF      ; Repeat at $87CF with Y one and the same scratch byte.
00:87EE   8   8   PLA               ; Recover the unshifted group number after Y reaches zero.
00:87EF   8   8   INC A
00:87F0   8   8   CMP #$10          ; Compare incremented byte against 16.
00:87F2   8   8   BCC $00:87CA      ; Repeat for values below 16. Final CMP leaves C set.
```

### 00:87F4

Clear the shadow, then restore the interrupt enables.

```asm
; Source    M   X   Instruction       Interpretation
00:87F4   8   8   STZ $00B4         ; Only the RAM byte is zeroed. No store to $2100 occurs here.
00:87F7   8   8   JSL $08E47B       ; Reload the current shadow and force its NMI bit on in hardware.
00:87FB   8   8   RTS               ; M8 X8, A = [$00C3] OR $80, X = $FF, Y = 0, C = 1, N = 1, Z = 0. V, I, decimal mode, D and DBR are unchanged.
```

### 08:E484

Entry control mask.

```asm
; Source    M   X   Instruction       Interpretation
08:E484   8   8   LDA $00C3         ; Read the absolute low-RAM shadow through the caller's DBR.
08:E487   8   8   AND #$01          ; Keep only automatic controller read enable.
08:E489   8   8   STA $4200         ; Mask NMI and timer interrupt selection at the hardware register. No CPU I flag change.
08:E48C   8   8   RTL               ; RTL returns to $00:87B3 in the reviewed call.
```

### 08:E461

Acknowledge status and force blank.

```asm
; Source    M   X   Instruction       Interpretation
08:E461   8   8   LDA $4210         ; Read the NMI status register once.
08:E464   8   8   BPL $08:E469      ; Bit 7 clear goes straight to the display shadow.
08:E466   8   8   LDA $4210         ; If bit 7 was set, read a second time. No polling loop.
08:E469   8   8   LDA $00B4
08:E46C   8   8   ORA #$80          ; Preserve the shadow's other bits and set forced blank.
08:E46E   8   8   STA $2100         ; Write INIDISP immediately.
08:E471   8   8   STA $00B4         ; Mirror the same byte in low RAM.
08:E474   8   8   RTL               ; A and index widths remain byte sized.
```

### 08:E47B

Exit control mask.

```asm
; Source    M   X   Instruction       Interpretation
08:E47B   8   8   LDA $00C3         ; Reread the current shadow. The entry hardware value was never stacked.
08:E47E   8   8   ORA #$80          ; Force NMI enable. ORA sets N and clears Z without changing C or V.
08:E480   8   8   STA $4200         ; Publish to NMITIMEN, leaving the shadow unchanged.
08:E483   8   8   RTL               ; Return long to the local RTS.
```

### 00:87A5

Far-call adapter with a temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:87A5   8   8   PHD               ; Save D for the eventual RTL.
00:87A6   8   8   PEA $0000
00:87A9   8   8   PLD               ; Install D zero. No instruction normalizes the incoming widths or X.
00:87AA   8   8   JSR $87AF         ; Use the requested selector with scratch at $0002.
00:87AD   8   8   PLD               ; Restore D. PLD replaces N and Z from the restored D, preserving the service's carry.
00:87AE   8   8   RTL               ; Return long to the outer caller.
```

### 00:8038

Reset establishes the data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Load $06 after the reset SEP #$30.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; PLB selects bank $06 for absolute data operands. Program-bank calls stay in $00.
```

### 00:80B0

Initial display and interrupt shadows.

```asm
; Source    M   X   Instruction       Interpretation
00:80B0   8   8   LDA #$80
00:80B2   8   8   STA $B4           ; Seed the shadow with forced blank.
00:80B4   8   8   LDA #$B1
00:80B6   8   8   STA $C3           ; Initial control mask $B1.
00:80B8   8   8   STA $4200         ; Write the same byte to hardware.
00:80BB   8   8   JMP $80F8         ; Enter the scheduler without changing program bank.
```

### 00:8869

A later control-mask replacement.

```asm
; Source    M   X   Instruction       Interpretation
00:8869   8   8   LDA #$81          ; A different setup uses $81.
00:886B   8   8   STA $00C3         ; Update the global control shadow.
00:886E   8   8   JSL $08E47B       ; Publish via the same long helper.
00:8872   8   8   SEI               ; The caller separately sets I. This instruction is outside $87AF.
00:8873   8   8   RTS
```

### 08:8303

Relocated frame branch at $7E:2303.

Executed from `7E:2303` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8303  7E:2303   8   8   LDA $09CE         ; ROM $08:8000..85DD is copied to $7E:2000..25DD. The execution offset here is $2303.
08:8306  7E:2306   8   8   ORA $09D0         ; Test both frame-work gates.
08:8309  7E:2309   8   8   BNE $08:832B      ; Either nonzero skips the transfers and HDMA publication, reaching $7E:232B.
```

### 08:8314

Conditional HDMA publication at $7E:2314.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; Read the channel shadow on the work path.
08:8316  7E:2316   8   8   STA $420C         ; Write hardware HDMAEN.
08:8319  7E:2319   8   8   BEQ $08:832B      ; Zero goes straight to the display write. A nonzero mask first takes a copy path.
```

### 08:832B

Display publication at $7E:232B.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4           ; D is zero in this interrupt body. Read the current RAM shadow.
08:832D  7E:232D   8   8   STA $2100         ; Publish it to INIDISP even on the work-skip path.
08:8330  7E:2330   8   8   BRA $08:8334      ; Relative branch executes at $7E:2330 and lands at $7E:2334.
```

### 00:81ED

Initial task setup.

```asm
; Source    M   X   Instruction       Interpretation
00:81ED   8   8   LDX #$00          ; Pass X zero.
00:81EF   8   8   JSR $87AF         ; First range starts at word $1000.
00:81F2   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:81F4   8   8   JSR $87AF         ; Second range starts at word zero.
00:81F7   8   8   LDA #$17          ; Replace the returned A with $17.
00:81F9   8   8   STA $C1           ; Store the new byte into +$C1.
00:81FB   8   8   JSR $86CD         ; Continue through the local setup helper.
```

### 00:827C

Setup after a scheduling delay.

```asm
; Source    M   X   Instruction       Interpretation
00:827C   8   8   LDX #$00          ; Pass X zero.
00:827E   8   8   JSR $87AF         ; First range starts at word $1000.
00:8281   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:8283   8   8   JSR $87AF         ; Second range starts at word zero.
00:8286   8   8   JSR $86CD         ; Continue directly to $86CD.
00:8289   8   8   LDA #$05          ; Load a new argument, with no result test.
00:828B   8   8   JSR $8669
```

### 00:88A7

Reset with an explicit HDMA shadow clear.

```asm
; Source    M   X   Instruction       Interpretation
00:88A7   8   8   STZ $09D1         ; Clear the frame selector.
00:88AA   8   8   STZ $C4           ; Clear the channel shadow before either request.
00:88AC   8   8   STZ $C4           ; Repeat the shadow clear.
00:88AE   8   8   LDX #$00          ; Pass X zero.
00:88B0   8   8   JSR $87AF         ; First range starts at word $1000.
00:88B3   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:88B5   8   8   JSR $87AF         ; Second range starts at word zero.
00:88B8   8   8   JSR $859D         ; Start the display register reset.
00:88BB   8   8   JSR $DA55         ; Clear the object region.
00:88BE   8   8   JSR $87FC         ; Call the channel reset independently of both $87AF calls.
00:88C1   8   8   JMP $86CD         ; Transfer into the common continuation.
```

### 00:89F8

Inline phase setup.

```asm
; Source    M   X   Instruction       Interpretation
00:89F8   8   8   LDA #$1A
00:89FA   8   8   STA $3A           ; Store phase $1A before the requests.
00:89FC   8   8   LDX #$00          ; Pass X zero.
00:89FE   8   8   JSR $87AF         ; First range starts at word $1000.
00:8A01   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:8A03   8   8   JSR $87AF         ; Second range starts at word zero.
00:8A06   8   8   JSR $859D         ; Continue directly to display setup.
00:8A09   8   8   JSR $DA55         ; Clear the object region.
00:8A0C   8   8   JSR $87FC         ; Call channel reset.
00:8A0F   8   8   JSR $86CD         ; Use a JSR to the continuation here.
```

### 00:8E3B

Setup following the absolute mode write.

```asm
; Source    M   X   Instruction       Interpretation
00:8E3B   8   8   STA $1FB4         ; Save the mode byte before setup.
00:8E3E   8   8   LDX #$00          ; Pass X zero.
00:8E40   8   8   JSR $87AF         ; First range starts at word $1000.
00:8E43   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:8E45   8   8   JSR $87AF         ; Second range starts at word zero.
00:8E48   8   8   JSR $8568         ; Enter the shorter reset first.
00:8E4B   8   8   JSR $859D         ; Then run the display reset.
```

### 00:8E75

Requests after a phase increment.

```asm
; Source    M   X   Instruction       Interpretation
00:8E75   8   8   INC $3C           ; Increment the phase before calling.
00:8E77   8   8   LDX #$00          ; Pass X zero.
00:8E79   8   8   JSR $87AF         ; First range starts at word $1000.
00:8E7C   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:8E7E   8   8   JSR $87AF         ; Second range starts at word zero.
00:8E81   8   8   LDY #$20          ; Replace the exhausted Y count with $20.
00:8E83   8   8   JSR $AFB6         ; Pass that index to the next helper.
```

### 00:9061

Paired setup after clearing the frame selector.

```asm
; Source    M   X   Instruction       Interpretation
00:9061   8   8   STZ $09D1         ; Clear $09D1.
00:9064   8   8   LDX #$00          ; Pass X zero.
00:9066   8   8   JSR $87AF         ; First range starts at word $1000.
00:9069   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:906B   8   8   JSR $87AF         ; Second range starts at word zero.
00:906E   8   8   JSR $8568         ; Invoke the shorter reset.
00:9071   8   8   JSR $859D         ; Then use the common display reset.
```

### 00:9216

Paired requests followed by the full reset sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9216   8   8   LDX #$00          ; Pass X zero.
00:9218   8   8   JSR $87AF         ; First range starts at word $1000.
00:921B   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:921D   8   8   JSR $87AF         ; Second range starts at word zero.
00:9220   8   8   JSR $859D         ; Begin the display reset immediately.
00:9223   8   8   JSR $DA55         ; Clear the object region.
00:9226   8   8   JSR $87FC         ; Call channel reset.
00:9229   8   8   JSR $86CD         ; Continue setup.
```

### 00:9698

Setup before a tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:9698   8   8   LDX #$00          ; Pass X zero.
00:969A   8   8   JSR $87AF         ; First range starts at word $1000.
00:969D   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:969F   8   8   JSR $87AF         ; Second range starts at word zero.
00:96A2   8   8   JSR $859D         ; No conditional test of the service carry.
00:96A5   8   8   JSR $DA55         ; Clear the object region.
00:96A8   8   8   JSR $87FC         ; Reset channels.
00:96AB   8   8   JMP $86CD         ; Tail transfer after the resets.
```

### 00:9735

Pair preceding a later single repeat.

```asm
; Source    M   X   Instruction       Interpretation
00:9735   8   8   LDX #$00          ; Pass X zero.
00:9737   8   8   JSR $87AF         ; First range starts at word $1000.
00:973A   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:973C   8   8   JSR $87AF         ; Second range starts at word zero.
00:973F   8   8   JSR $859D         ; Run display reset.
00:9742   8   8   JSR $DA55         ; Clear the object region.
00:9745   8   8   JSR $87FC         ; Call channel reset.
00:9748   8   8   JSR $86CD         ; The later $9756 site independently selects X one.
```

### 00:9754

Standalone repeat of destination one.

```asm
; Source    M   X   Instruction       Interpretation
00:9754   8   8   LDX #$01          ; Load one explicitly.
00:9756   8   8   JSR $87AF         ; One setup request for word address zero.
00:9759   8   8   LDY #$20          ; Replace the exhausted Y count with $20.
00:975B   8   8   JSR $AFB6         ; Pass the index to $AFB6.
00:975E   8   8   JSR $815F         ; Call the scheduler helper.
```

### 00:97AB

Setup after the +$D3 phase advance.

```asm
; Source    M   X   Instruction       Interpretation
00:97AB   8   8   INC $D3           ; Increment the phase first.
00:97AD   8   8   LDX #$00          ; Pass X zero.
00:97AF   8   8   JSR $87AF         ; First range starts at word $1000.
00:97B2   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:97B4   8   8   JSR $87AF         ; Second range starts at word zero.
00:97B7   8   8   LDY #$20          ; Set Y to $20 after both requests.
00:97B9   8   8   JSR $AFB6         ; Continue with that Y.
```

### 00:99BD

The stage-specific write and both common calls.

```asm
; Source    M   X   Instruction       Interpretation
00:99BD   8   8   LDA $1FAD
00:99C0   8   8   CMP #$0C
00:99C2   8   8   BNE $00:99C9      ; Skip the $1FB4 store unless the compared byte equals $0C. Both requests still run.
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4         ; Write 1 on equality.
00:99C9   8   8   LDX #$00          ; Pass X zero.
00:99CB   8   8   JSR $87AF         ; First range starts at word $1000.
00:99CE   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:99D0   8   8   JSR $87AF         ; Second range starts at word zero.
00:99D3   8   8   JSR $859D         ; Continue with the reset sequence regardless of earlier comparison.
00:99D6   8   8   JSR $DA55         ; Clear the object region.
00:99D9   8   8   JSR $87FC         ; Call channel reset.
00:99DC   8   8   JMP $86CD         ; Tail transfer.
```

### 00:9C27

Pair before preservation of a separate byte.

```asm
; Source    M   X   Instruction       Interpretation
00:9C27   8   8   LDX #$00          ; Pass X zero.
00:9C29   8   8   JSR $87AF         ; First range starts at word $1000.
00:9C2C   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:9C2E   8   8   JSR $87AF         ; Second range starts at word zero.
00:9C31   8   8   LDA $09FF         ; Discard the service accumulator and read $09FF.
00:9C34   8   8   STA $7FBE00       ; Save it in long-addressed RAM.
00:9C38   8   8   JSR $859D         ; Proceed with the common reset.
```

### 00:9D42

Lifecycle setup continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:9D42   8   8   LDX #$00          ; Pass X zero.
00:9D44   8   8   JSR $87AF         ; First range starts at word $1000.
00:9D47   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:9D49   8   8   JSR $87AF         ; Second range starts at word zero.
00:9D4C   8   8   JSR $859D         ; Enter display setup without a return-value branch.
00:9D4F   8   8   JSR $DA55         ; Clear the object region.
00:9D52   8   8   JSR $87FC         ; Call channel reset.
00:9D55   8   8   JSR $86CD         ; Continue by local call.
```

### 00:9E7A

Checkpoint entry selecting only the first destination.

```asm
; Source    M   X   Instruction       Interpretation
00:9E7A   8   8   LDX #$00          ; Choose index zero.
00:9E7C   8   8   JSR $87AF         ; A single call covers the range beginning at word $1000.
00:9E7F   8   8   JSR $815F         ; Immediately yield via the local scheduler helper.
00:9E82   8   8   JSR $E5E2         ; Resume with the next setup call.
```

### 00:9F2D

Single setup before a scheduler tail jump.

```asm
; Source    M   X   Instruction       Interpretation
00:9F2D   8   8   INC $1E58         ; Advance the first counter.
00:9F30   8   8   INC $1E98         ; Advance the second counter.
00:9F33   8   8   JSR $DB8B         ; Call the preceding helper.
00:9F36   8   8   LDX #$00          ; Reload byte X with zero.
00:9F38   8   8   JSR $87AF         ; No companion call with X one on this path.
00:9F3B   8   8   JMP $815F         ; Jump straight to the scheduler helper.
```

### 00:A1CC

Paired reset in the $A1CC continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:A1CC   8   8   LDX #$00          ; Pass X zero.
00:A1CE   8   8   JSR $87AF         ; First range starts at word $1000.
00:A1D1   8   8   LDX #$01          ; Reload X with one after the first call exhausted it.
00:A1D3   8   8   JSR $87AF         ; Second range starts at word zero.
00:A1D6   8   8   JSR $859D         ; Directly enter the common reset.
00:A1D9   8   8   JSR $DA55         ; Clear the object region.
00:A1DC   8   8   JSR $87FC         ; Call channel reset.
00:A1DF   8   8   JSR $86CD         ; Use a local call to continue.
```

### 00:87FC

Separate channel reset in several paired callers.

```asm
; Source    M   X   Instruction       Interpretation
00:87FC   8   8   STZ $08D1         ; First of seven seven-byte-spaced fields.
00:87FF   8   8   STZ $08D8
00:8802   8   8   STZ $08DF
00:8805   8   8   STZ $08E6
00:8808   8   8   STZ $08ED
00:880B   8   8   STZ $08F4
00:880E   8   8   STZ $08FB
00:8811   8   8   STZ $420C         ; Disable HDMA once more. The $C4 shadow remains a separate control.
00:8814   8   8   RTS               ; Return locally.
```

### 00:815F

First scheduler steps after the two single X zero callers.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Save incoming byte X.
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Stack P before changing widths.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Prepare the scheduler word.
00:8169  16   8   BRA $00:8175      ; Branch to the slot update.
```

### 00:8175

Record task state and suspend.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0           ; Read the active slot offset.
00:8177  16   8   STA $30,X         ; Install its scheduler word.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Save its stack pointer.
00:817C  16   8   SEP #$30          ; Force byte widths.
00:817E   8   8   BRA $00:8118      ; Return to the dispatcher by branch.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-stage-route.md`

## Open questions

- Read-only control-flow review. No interrupt timing or physical display behavior was observed. The store count describes CPU requests. Interrupt interleaving and later writes can change what reaches hardware.
- Only selectors 0 and 1 are established in the immediate callers. No upper-bound guard is present. The source of X for the $87A5 wrapper was not established. The table interpretation assumes the boot data bank and the shown scheduler context.
- The 34 bank-zero call sites include the forwarding wrapper. This count describes matching decoded local calls in this bank, without claiming that every path executes. Identical offsets in other program banks have different targets.
