# X3 — De Voux impact pieces, signed launch draws and rejected allocations

$07:EE2E (headerless file offset $03EE2E). Actor $29 enters with D on the body, byte registers and DBR=$06. Both ordinary floor paths request two pieces after adding 22 to Y low without carrying into the next page. The factory uses selector $85, which suppresses the later default launch. Each request consumes an orientation draw and two launch draws even when no slot is available. The Ice and Iwan reviews already describe the launch masks. The new trace distinguishes the temporary selector pair from a successful pointer and identifies the CPU addresses written after rejection.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D | +$08 | 1 | Temporary low-Y displacement. Position high byte is unchanged. | `07:EE2E`, `07:EE35`, `07:EE55` |
| Body at D | +$38 | 1 | Saved original Y low, retained after return. | `07:EE30`, `07:EE53` |
| Low WRAM | $0002 | 2 | Selector $85 and ID $2B, replaced by a slot address only on success. | `02:D9C5`, `02:D9CA`, `02:DA12`, `07:EE5A` |
| Low WRAM | $09D6 | 2 | Persistent random state. Each burst advances six times. | `04:BE38`, `04:BE43`, `04:BE4A` |
| Bank $06 | $A746 | 1 | Column three for actor $29 gives five before restoring the high flag. | `02:D99A`, `02:D9A3` |
| Accepted slot at X | +$1A | 4 | Horizontal and upward launch words computed from the two accumulator values. | `07:EE61`, `07:EE69`, `07:EE70`, `07:EE78` |
| Accepted slot at X | +$1E | 2 | Vertical acceleration 32, horizontal zero. | `07:EE7F`, `07:EE82` |
| Bus bank $06 | $2B9F | 6 | On exhaustion X=$2B85 addresses these six bytes outside the low WRAM mirror. The probe logs bus writes only. No effect on an occupied slot or device is inferred. | `07:EE5A`, `07:EE69`, `07:EE78`, `07:EE7F`, `07:EE82` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:EB9C` | `2E EE` | `07` | `07:EE2E` | `07:EB9B` | First ordinary landing. |
| `07:EC07` | `2E EE` | `07` | `07:EE2E` | `07:EC06` | Later rebound. |
| `07:EE44` | `6D D9 02` | encoded | `02:D96D` | `07:EE43` | First allocation. |
| `07:EE48` | `58 EE` | `07` | `07:EE58` | `07:EE47` | First launch. |
| `07:EE4D` | `6D D9 02` | encoded | `02:D96D` | `07:EE4C` | Second allocation. |
| `07:EE51` | `58 EE` | `07` | `07:EE58` | `07:EE50` | Second launch. |
| `07:EE5E` | `35 BE 04` | encoded | `04:BE35` | `07:EE5D` | Horizontal draw. |
| `07:EE6D` | `35 BE 04` | encoded | `04:BE35` | `07:EE6C` | Vertical draw. |
| `02:D992` | `35 BE 04` | encoded | `04:BE35` | `02:D991` | Orientation draw. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Scan the small pool. |
| `02:FD5F` | `67 B9 04` | encoded | `04:B967` | `02:FD5E` | Timing selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:EE2E

Two manual launch requests.

```asm
; Source    M   X   Instruction       Interpretation
07:EE2E   8   8   LDA $08
07:EE30   8   8   STA $38           ; Save only Y low at +$38. The previous scratch byte is lost.
07:EE32   8   8   CLC
07:EE33   8   8   ADC #$16          ; Add 22 modulo 256.
07:EE35   8   8   STA $08           ; Integer Y high and the position fraction remain untouched.
07:EE37   8   8   LDA #$02
07:EE39   8   8   STA $0000         ; The generic helper overwrites this literal with the parent priority.
07:EE3C   8   8   LDA #$2B
07:EE3E   8   8   STA $0001         ; The next byte is overwritten by the orientation draw.
07:EE41   8   8   LDA #$83          ; Bit seven requests manual velocity. Low two bits select column three.
07:EE43   8   8   JSL $02D96D
07:EE47   8   8   JSR $EE58         ; No carry check after the first allocation.
07:EE4A   8   8   LDA #$83
07:EE4C   8   8   JSL $02D96D
07:EE50   8   8   JSR $EE58         ; The second launch also runs regardless of carry.
07:EE53   8   8   LDA $38           ; Recover the original Y low. N/Z on return follow this byte.
07:EE55   8   8   STA $08
07:EE57   8   8   RTS               ; C reports only the second allocation. V comes from the low-byte addition at $07:EE33. X is the low byte of the last scratch pair, Y, D and DBR survive. B is the high byte of the second vertical launch word.
```

### 07:EE58

Launch words for each request.

```asm
; Source    M   X   Instruction       Interpretation
07:EE58   8   8   REP #$30
07:EE5A  16  16   LDX $0002         ; Load a full word, either the child address or the unmodified $2B85 pair.
07:EE5D  16  16   JSL $04BE35       ; First launch draw, using both B and A.
07:EE61  16  16   AND #$80F0        ; Keep the sign and bits four through seven.
07:EE64  16  16   BPL $07:EE69
07:EE66  16  16   EOR #$7FFF        ; Negative gives minus the unsigned low magnitude minus one.
07:EE69  16  16   STA $001A,X       ; Store the horizontal word at DBR:(X + $1A).
07:EE6C  16  16   JSL $04BE35       ; Independent vertical draw.
07:EE70  16  16   AND #$83F0        ; Keep the sign and bits four through nine.
07:EE73  16  16   BPL $07:EE78
07:EE75  16  16   EOR #$7FFF        ; Apply the same complement rule.
07:EE78  16  16   STA $001C,X       ; Vertical speed is positive up.
07:EE7B  16  16   SEP #$20
07:EE7D   8  16   LDA #$20
07:EE7F   8  16   STA $001E,X       ; Gravity 32.
07:EE82   8  16   STZ $001F,X       ; Clear horizontal acceleration.
07:EE85   8  16   SEP #$10          ; Return to byte indexes. Neither mask, complement nor store changes carry.
07:EE87   8   8   RTS
```

### 07:EB85

First landing.

```asm
; Source    M   X   Instruction       Interpretation
07:EB85   8   8   LDA #$49
07:EB87   8   8   JSL $01802B       ; Send the command before classifying the support.
07:EB8B   8   8   LDA #$13
07:EB8D   8   8   STA $2A
07:EB8F   8   8   STZ $29
07:EB91   8   8   JSL $04BE4F       ; Probe 19 pixels below the body.
07:EB95   8   8   AND #$7F
07:EB97   8   8   CMP #$3F
07:EB99   8   8   BEQ $07:EBAE      ; Material $3F or $BF skips the pair.
07:EB9B   8   8   JSR $EE2E         ; Request both pieces before clearing the body’s speed.
07:EB9E   8   8   STZ $1C
07:EBA0   8   8   STZ $1D
07:EBA2   8   8   STZ $1A
07:EBA4   8   8   STZ $1B
07:EBA6   8   8   STZ $1E
07:EBA8   8   8   LDA #$08
07:EBAA   8   8   STA $02           ; Select action eight.
07:EBAC   8   8   RTS
```

### 07:EBAE

First spike landing.

```asm
; Source    M   X   Instruction       Interpretation
07:EBAE   8   8   LDA #$0A
07:EBB0   8   8   STA $02
07:EBB2   8   8   LDA #$78
07:EBB4   8   8   STA $36           ; Count 120 visits without the ordinary reset.
07:EBB6   8   8   RTS
```

### 07:EBF0

Subsequent floor contact.

```asm
; Source    M   X   Instruction       Interpretation
07:EBF0   8   8   LDA #$13
07:EBF2   8   8   STA $2A
07:EBF4   8   8   STZ $29
07:EBF6   8   8   JSL $04BE4F
07:EBFA   8   8   AND #$7F
07:EBFC   8   8   CMP #$3F
07:EBFE   8   8   BEQ $07:EC2C      ; Here the spike branch also skips the command.
07:EC00   8   8   LDA #$49
07:EC02   8   8   JSL $01802B
07:EC06   8   8   JSR $EE2E         ; Request the same pair.
07:EC09   8   8   REP #$20
07:EC0B  16   8   LDA #$0380
07:EC0E  16   8   STA $1C           ; Rebound at +$0380.
07:EC10  16   8   SEP #$20
07:EC12   8   8   LDA #$20
07:EC14   8   8   STA $1E           ; Apply 32 subpixels of downward acceleration per update.
07:EC16   8   8   RTS
```

### 07:EC2C

Later spike landing.

```asm
; Source    M   X   Instruction       Interpretation
07:EC2C   8   8   LDA #$0A
07:EC2E   8   8   STA $02
07:EC30   8   8   LDA #$78
07:EC32   8   8   STA $36           ; Use the same 120 count.
07:EC34   8   8   RTS
```

### 02:D98C

Relevant indexed factory path from the shatter review.

```asm
; Source    M   X   Instruction       Interpretation
02:D98C   8  16   LDA $12
02:D98E   8  16   STA $0000         ; Parent priority replaces the caller’s two.
02:D991   8  16   JSL $04BE35       ; Draw orientation before the slot scan.
02:D995   8  16   AND #$C0
02:D997   8  16   STA $0001
02:D99A   8  16   LDA $06A69F,X     ; $06:A69F + 4 × $29 + 3 = $06:A746. Value five is nonnegative.
02:D99E   8  16   BPL $02:D9A3
```

### 02:D9A3

Carry the selector high bit through the lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A3   8  16   ORA $0004         ; $05 OR $80 gives $85.
02:D9A6   8  16   BRA $02:D9C1
```

### 02:D9C1

Staged pair before scanning.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C1   8  16   SEP #$20
02:D9C3   8  16   REP #$10
02:D9C5   8  16   STA $0002         ; Selector $85 at $0002.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003         ; ID $2B at $0003.
02:D9CD   8  16   JSL $02D859
02:D9D1   8  16   BNE $02:DA18      ; Failure preserves both bytes.
```

### 02:DA08

Success tail.

```asm
; Source    M   X   Instruction       Interpretation
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X       ; Copy the temporarily adjusted Y word.
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Only success replaces $2B85 with the address of the new slot.
02:DA15   8  16   PLP
```

### 02:DA16

Accepted.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry.
02:DA17   8   8   RTL
```

### 02:DA18

Rejected.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore the original width and overflow flag.
```

### 02:DA19

Failure signal.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry. The caller still invokes $07:EE58.
02:DA1A   8   8   RTL
```

### 04:BE35

Word caller’s draw. For seed s let t be 3s modulo 65536.

```asm
; Source    M   X   Instruction       Interpretation
04:BE35  16  16   PHP
04:BE36  16  16   REP #$20
04:BE38  16  16   LDA $09D6
04:BE3B  16  16   ASL A
04:BE3C  16  16   CLC
04:BE3D  16  16   ADC $09D6         ; Compute t.
04:BE40  16  16   XBA               ; B becomes t low and A becomes t high.
04:BE41  16  16   SEP #$20
04:BE43   8  16   STA $09D7         ; Store t high in the seed’s high byte.
04:BE46   8  16   CLC
04:BE47   8  16   ADC $09D6         ; Add t high to s low modulo 256.
04:BE4A   8  16   STA $09D6         ; This byte becomes both new seed low and A. B still holds t low.
04:BE4D   8  16   PLP               ; Restore C and V from before the draw. The launch masks use B:A, which generally differs from the updated seed.
```

### 04:BE4E

Word caller return.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4E  16  16   RTL               ; Both widths are 16 for the two launch draws.
```

### 02:FD40

New piece initialization on later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:FD40  16  16   LDA $0B
02:FD42  16  16   AND #$007F        ; Mask the subtype to select row five.
02:FD45  16  16   TAY
02:FD46  16  16   SEP #$20
02:FD48   8  16   LDA #$00
02:FD4A   8  16   XBA
02:FD4B   8  16   LDA $11
02:FD4D   8  16   BIT #$0F
02:FD4F   8  16   BNE $02:FD5D
02:FD51   8  16   AND #$71
02:FD53   8  16   STA $11
02:FD55   8  16   LDA $7F8300,X
02:FD59   8  16   AND #$0F
02:FD5B   8  16   TSB $11
02:FD5D   8  16   TYA
02:FD5E   8  16   JSL $04B967       ; For group $5A the base is $3F:9E9B. Relative word $004B reaches $3F:9EE6 with initial frame seven.
02:FD62   8  16   STZ $10
02:FD64   8  16   REP #$20
02:FD66  16  16   BIT $0A           ; Word BIT samples the high bit of the subtype.
02:FD68  16  16   BMI $02:FD89      ; The high bit bypasses default gravity and both default velocity draws.
```

### 02:FD89

Retain the manual velocities.

```asm
; Source    M   X   Instruction       Interpretation
02:FD89  16  16   TDC
02:FD8A  16  16   SEC
02:FD8B  16  16   SBC #$1818
02:FD8E  16  16   SEP #$20
02:FD90   8  16   AND #$20
02:FD92   8  16   STA $0B           ; Replace the subtype with alternating slot parity for future submission.
02:FD94   8  16   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-actor-iwan-de-voux.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-07cb3f.md`
- `docs/parity/native-code/x3/x3-actor-mud-pourer.md`
- `docs/enemies/native/review/X3-IceDeVoux.md`
- `docs/enemies/native/review/X3-IwanDeVoux.md`
- `XSharp.Enemies.X3/Enemies/Functional/DeVoux.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVouxEffect.cs`
- `XSharp.Tests/X3DeVouxEffectTests.cs`

## Open questions

- Regression. Reuse the managed seeds $7777 and $0D37. Try zero, one and two vacancies. Count six draws, then none on initialization of each admitted child. Verify the number, addresses and values of the rejected writes, along with Y low wrap and the final carry.
- DeVouxEffect.Impact models all six draws, the low-byte position wrap and the manual velocity masks. A rejected managed piece makes no bus writes. Establish whether these addresses affect anything on the actual cartridge before treating this as an observable mismatch.
