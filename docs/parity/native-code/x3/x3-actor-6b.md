# X3 — Seven-step transfer with a separate task caller

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. No type 3 ID $6B appeared in the 15 placement streams. The same long target is directly called from $00:B112 with a global counter pair initialized by $00:B100. Byte widths follow the dispatch, immediate index operands and byte setup writes. With DBR $06 as installed at $00:8038, the seven 32-byte transfers visit four distinct offsets and retrace the first three. For uninterrupted calls from the initialized state, transfers occur on invocations 75, 79, 83, 87, 91, 95 and 99. The final call returns one and leaves the task on an RTS vector. This service has no local slot allocation, motion or retirement. A placement-only search misses the direct caller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor D | +$0A | 1 | Family-local selector. The type 3 path doubles this byte. | `80:DD20` |
| Active direct page | +$10 | 3 | Working long pointer assembled low, high, bank. PHD and PLD preserve D but leave the overwritten bytes changed. | `07:FBE8`, `07:FBEC`, `07:FBF0`, `07:FBFA` |
| Task direct page | +$D4 | 1 | Outer jump-table offset 0, 2 or 4. | `00:B071`, `00:B0C5`, `00:B0D0` |
| Task direct page | +$D5 | 1 | Inner byte offset. Six repeats until a nonzero result. Eight is a bare RTS. | `00:B0D8`, `00:B10F`, `00:B11A` |
| Task direct page | +$E0 | 1 | Fourteen-tick lead-in before the inner state machine. | `00:B0C1`, `00:B0CA` |
| Low WRAM | $1F55 | 1 | Zero-based step before transfer. The caller stops when the post-increment value is seven. | `00:B105`, `07:FBF2`, `07:FC0B` |
| Low WRAM | $1F56 | 1 | Calls remaining. First interval 75, later intervals four. | `00:B10A`, `07:FBDB`, `07:FBE2` |
| Data bank $06 | $D0F8 | 7 | Byte offsets into the source region. Only seven entries are used by the direct caller. | `07:FBF5` |
| Low WRAM | $0340 | 32 | Destination subrange of the 512-byte upload buffer. | `07:FBFC`, `08:8088` |
| Low WRAM | $00A1 | 1 | Upload request set to one by the producer and cleared by the NMI consumer. | `07:FC08`, `08:8079`, `08:8096` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB05` | `1A FD` | `80` | `80:FD1A` | `80:DD24` | Program-bank type 3 word for ID $6B. |
| `80:FD1B` | `DB FB 07` | encoded | `07:FBDB` | `80:FD1A` | Full long operand of the type 3 veneer. |
| `00:B113` | `DB FB 07` | encoded | `07:FBDB` | `00:B112` | Direct long call from offset six of the task loop. |
| `00:B0DE` | `62 81` | `00` | `00:8162` | `00:B0DD` | Scheduler handoff in bank zero. |
| `00:B076` | `7C B0` | `00` | `00:B07C` | `00:B073` | Outer offset 0, two-byte local vector. |
| `00:B078` | `CA B0` | `00` | `00:B0CA` | `00:B073` | Outer offset 2, two-byte local vector. |
| `00:B07A` | `D5 B0` | `00` | `00:B0D5` | `00:B073` | Outer offset 4, two-byte local vector. |
| `00:B0E2` | `EC B0` | `00` | `00:B0EC` | `00:B0DA` | Inner offset 0, two-byte local vector. |
| `00:B0E4` | `F6 B0` | `00` | `00:B0F6` | `00:B0DA` | Inner offset 2, two-byte local vector. |
| `00:B0E6` | `00 B1` | `00` | `00:B100` | `00:B0DA` | Inner offset 4, two-byte local vector. |
| `00:B0E8` | `12 B1` | `00` | `00:B112` | `00:B0DA` | Inner offset 6, two-byte local vector. |
| `00:B0EA` | `1C B1` | `00` | `00:B11C` | `00:B0DA` | Inner offset 8, two-byte local vector. |
| `00:B0EF` | `91 86` | `00` | `00:8691` | `00:B0EE` | Shared setup call for ordinal 1. |
| `00:B0F9` | `91 86` | `00` | `00:8691` | `00:B0F8` | Shared setup call for ordinal 2. |
| `00:B103` | `91 86` | `00` | `00:8691` | `00:B102` | Shared setup call for ordinal 3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Regular type 3 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; The ordinary $40-byte slot pass reaches this code with byte indices. Addresses are given in the $80 LoROM mirror.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save current actor integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save current actor integer Y.
80:DD1A  16   8   SEP #$20          ; Return to byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 in the actor submission byte.
80:DD20   8   8   LDA $0A           ; Load the type 3 ID from its current direct page.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX               ; Double the ID as a byte offset. Here $6B selects $D6.
80:DD24   8   8   JMP ($FA2F,X)     ; Program-bank relative table. The indexed word is at $80:FB05.
```

### 80:FD1A

Type 3 bridge for ID $6B.

```asm
; Source    M   X   Instruction       Interpretation
80:FD1A   8   8   JSL $07FBDB       ; Call the same service as the separate state machine at $00:B112.
80:FD1E   8   8   RTS               ; Return to the dispatch caller. The bridge does not switch the direct page.
```

### 07:FBDB

Countdown and one 32-byte transfer.

```asm
; Source    M   X   Instruction       Interpretation
07:FBDB   8   8   DEC $1F56         ; Decrement a global byte. A zero initial value would wrap to 255.
07:FBDE   8   8   BNE $07:FC22      ; Until it reaches zero return A=0 without writing any transfer data.
07:FBE0   8   8   LDA #$04
07:FBE2   8   8   STA $1F56         ; Subsequent updates are four calls apart.
07:FBE5   8   8   PHD               ; Save D, leaving D unchanged while constructing the long pointer.
07:FBE6   8   8   LDA #$60
07:FBE8   8   8   STA $10           ; Low pointer byte $60 at direct-page offset $10.
07:FBEA   8   8   LDA #$B3
07:FBEC   8   8   STA $11           ; High byte $B3.
07:FBEE   8   8   LDA #$0C
07:FBF0   8   8   STA $12           ; Bank byte $0C. Only the source address and control flow are reviewed.
07:FBF2   8   8   LDX $1F55         ; Load the global step as a byte index.
07:FBF5   8   8   LDY $D0F8,X       ; Data bank $06 gives the byte offset at $06:D0F8 plus step. The seven offsets in use are 0, 32, 64, 96, 64, 32, 0.
07:FBF8   8   8   LDX #$00          ; Reset the destination index for each transfer.
07:FBFA   8   8   LDA [$10],Y       ; Read from the constructed 24-bit source plus byte Y.
07:FBFC   8   8   STA $0340,X       ; Replace one byte at $0340 plus X.
07:FBFF   8   8   INY               ; Advance source Y.
07:FC00   8   8   INX
07:FC01   8   8   CPX #$20          ; Stop when X reaches 32.
07:FC03   8   8   BNE $07:FBFA      ; Copy exactly 32 bytes into $0340 through $035F.
07:FC05   8   8   PLD               ; Restore D only. The three direct-page writes remain.
07:FC06   8   8   LDA #$01
07:FC08   8   8   STA $00A1         ; Request upload through the absolute byte $00A1.
07:FC0B   8   8   INC $1F55         ; Advance the step after copying.
07:FC0E   8   8   LDA $1F55
07:FC11   8   8   CMP #$07
07:FC13   8   8   BNE $07:FC18      ; Only the transition to step 7 returns nonzero.
07:FC15   8   8   LDA #$01          ; The instruction sets Z clear for the direct caller. There is no internal stop latch.
07:FC17   8   8   RTL
```

### 07:FC18

First-transfer notification.

```asm
; Source    M   X   Instruction       Interpretation
07:FC18   8   8   CMP #$01
07:FC1A   8   8   BNE $07:FC22      ; Skip the command unless the new step is one.
07:FC1C   8   8   LDA #$1D
07:FC1E   8   8   JSL $01802B       ; Issue a single command through the shared queue. The following instruction overwrites A.
```

### 07:FC22

Incomplete status.

```asm
; Source    M   X   Instruction       Interpretation
07:FC22   8   8   LDA #$00          ; A=0 sets Z for the caller. Neither a waiting tick nor a nonfinal transfer advances its phase.
07:FC24   8   8   RTL
```

### 00:B0A6

Set up the outer delay after the scene setup calls.

```asm
; Source    M   X   Instruction       Interpretation
00:B0A6   8   8   REP #$20          ; Use word stores to reset the existing scroll state.
00:B0A8  16   8   STZ $1E5D         ; Reset camera X.
00:B0AB  16   8   STZ $1E60         ; Reset camera Y.
00:B0AE  16   8   STZ $00B5         ; Clear the primary scroll output words.
00:B0B1  16   8   STZ $00B7
00:B0B4  16   8   STZ $00B9         ; Clear the secondary scroll output words.
00:B0B7  16   8   STZ $00BB
00:B0BA  16   8   SEP #$20          ; Resume byte state updates.
00:B0BC   8   8   STZ $1F54         ; Reset the preceding global control byte.
00:B0BF   8   8   LDA #$0E
00:B0C1   8   8   STA $E0           ; Wait 14 updates before switching outer phase.
00:B0C3   8   8   LDA #$02
00:B0C5   8   8   STA $D4           ; Set outer byte offset two.
00:B0C7   8   8   JMP $861F         ; Exit via the common helper.
```

### 00:B071

Outer control loop.

```asm
; Source    M   X   Instruction       Interpretation
00:B071   8   8   LDX $D4           ; Use the outer state byte as an even offset.
00:B073   8   8   JMP ($B076,X)     ; The local word table has three observed destinations before the setup at $B07C.
```

### 00:B0CA

Wait for the initial delay to expire.

```asm
; Source    M   X   Instruction       Interpretation
00:B0CA   8   8   DEC $E0           ; Decrement the separate outer countdown.
00:B0CC   8   8   BNE $00:B0D4      ; Keep phase two while nonzero.
00:B0CE   8   8   LDA #$04
00:B0D0   8   8   STA $D4           ; Choose phase four on expiry.
00:B0D2   8   8   STZ $D5           ; Reset its substate to zero.
00:B0D4   8   8   RTS
```

### 00:B0D5

Select one local step per iteration.

```asm
; Source    M   X   Instruction       Interpretation
00:B0D5   8   8   INC $09CC         ; Increment the shared low clock byte.
00:B0D8   8   8   LDX $D5           ; Use the byte offset stored at D+$D5.
00:B0DA   8   8   JSR ($B0E2,X)     ; Five consecutive words cover offsets 0, 2, 4, 6 and 8.
00:B0DD   8   8   JSR $8162         ; Yield through the task scheduler after the selected routine returns.
00:B0E0   8   8   BRA $00:B0D5      ; Resume the same loop, including after the terminal offset is installed.
```

### 00:B0EC

First setup substate.

```asm
; Source    M   X   Instruction       Interpretation
00:B0EC   8   8   LDA #$48
00:B0EE   8   8   JSR $8691         ; Submit selector $48 to the common setup helper.
00:B0F1   8   8   LDA #$02
00:B0F3   8   8   STA $D5           ; Advance to offset two.
00:B0F5   8   8   RTS
```

### 00:B0F6

Second setup substate.

```asm
; Source    M   X   Instruction       Interpretation
00:B0F6   8   8   LDA #$49
00:B0F8   8   8   JSR $8691         ; Submit selector $49.
00:B0FB   8   8   LDA #$04
00:B0FD   8   8   STA $D5           ; Advance to offset four.
00:B0FF   8   8   RTS
```

### 00:B100

Initialize the global counters.

```asm
; Source    M   X   Instruction       Interpretation
00:B100   8   8   LDA #$4A
00:B102   8   8   JSR $8691         ; Submit selector $4A.
00:B105   8   8   STZ $1F55         ; Set the step to zero.
00:B108   8   8   LDA #$4B
00:B10A   8   8   STA $1F56         ; Load $4B, giving a first transfer on service invocation 75.
00:B10D   8   8   LDA #$06
00:B10F   8   8   STA $D5           ; Select substate six for the following iteration.
00:B111   8   8   RTS
```

### 00:B112

Direct caller independent of stage placement.

```asm
; Source    M   X   Instruction       Interpretation
00:B112   8   8   JSL $07FBDB       ; Call the bank-$07 routine without a type 3 object dispatch.
00:B116   8   8   BEQ $00:B11C      ; Z set keeps substate six.
00:B118   8   8   LDA #$08
00:B11A   8   8   STA $D5           ; After the seventh transfer choose the final return-only entry.
```

### 00:B11C

Terminal substate eight.

```asm
; Source    M   X   Instruction       Interpretation
00:B11C   8   8   RTS               ; The vector is $B11C itself. The adjacent code beginning at $B11D is not executed by this entry.
```

### 08:8079

Consumer of the shared upload request.

Executed from `7E:2079` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8079  7E:2079   8  16   LDA $A1           ; ROM source for the relocated NMI path at $7E:2079, with D zero and 16-bit indices from $08:8043.
08:807B  7E:207B   8  16   BEQ $08:809A      ; Skip this upload when the request is clear.
08:807D  7E:207D   8  16   STZ $2121         ; Reset the destination address.
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301         ; Select the CPU-side transfer port.
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302         ; Start at low WRAM $0300, which includes the modified subrange at offset $40.
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305         ; Set the transfer length to $0200 bytes.
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; Start the transfer on channel zero.
08:8096  7E:2096   8  16   STZ $A1           ; Clear the flag consumed here.
08:8098  7E:2098   8  16   STZ $A2           ; Also clear its neighboring flag.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-proximity.md`

## Open questions

- No actor identity or actual activation of the outer state machine was established. A programmatic type 3 dispatch would use the same globals and write three bytes to the current direct page. No such spawn was traced.
- Equality with seven is a one-time completion indication. A caller that continues invoking the service could access offsets past the seven observed entries. No transfer payload, rendered result or wall-clock timing was examined.
