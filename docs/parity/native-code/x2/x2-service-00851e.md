# X2 — Spatial request entry and signed horizontal displacement

The X2 USA call at $08DAF9 enters $00851E with an 8-bit accumulator and 16-bit indexes. The alternate $018E77 caller has byte indexes. The routine saves both indexes at their incoming widths before forcing 16-bit A and 8-bit indexes. In binary mode take the signed 16-bit result of source X minus player X, halve with rounding toward negative infinity and clamp to -127 through +127. Y holds the signed result as a byte. A regains its original word at $008546. Entry to the common writer at $008550 is M16/X8 on this route, independent of the initial index size. The writer narrows A, uses the two low bytes and restores P before pulling the saved indexes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Contact actor direct page | +$27 | 1 | The contact path masks to seven bits, subtracts a byte and issues the second request only for a positive signed result. | `08:DAFD`, `08:DAFF`, `08:DB09` |
| Formation actor direct page | +$0F | 1 | The sign bit gates the example request on the byte-index path. | `01:8E6A`, `01:8E6C` |
| Requesting actor direct page | +$05 | 2 | Little-endian horizontal position in whole pixels. The fractional byte does not participate. | `00:8526` |
| Low RAM | $09DD | 2 | Player horizontal position in whole pixels, subtracted before halving. No vertical coordinate or explicit camera subtraction appears. | `00:8529` |
| Stack after the push at $008525 | +$01 | 2 | Accumulator word with command in its low byte. Restored before the common writer. | `00:8525`, `00:8546` |
| Stack after the push at $008525 | +$03 | 1 | Saved processor status. It precedes saved Y and X at increasing addresses. Each index occupies either one or two bytes according to the incoming X flag. | `00:851E`, `00:851F`, `00:8520` |
| CPU register Y | low byte | 1 | Signed displacement in units of two pixels, rounded down and clamped. Values range from $81 through $FF for negative results and $00 through $7F otherwise. | `00:8545`, `00:8547` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Optional contact request, M8/X16. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Positive-remainder request, M8/X16. |
| `01:8E78` | `1E 85 00` | encoded | `00:851E` | `01:8E77` | Formation marker request, M8/X8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:DAEC

First contact call with wide indexes, after the byte accumulator selection at $08DAC1.

```asm
; Source    M   X   Instruction       Interpretation
08:DAEC   8  16   LDA $1F2F         ; Test the contact classification byte. The caller has retained wide indexes.
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7      ; The first accepted value branches straight to the request.
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD      ; Skip this request if neither comparison matched.
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E       ; The long call passes the command in low A. X and Y must survive as full words.
```

### 08:DAFD

Follow the optional request to the positive-remainder path.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27           ; Read the current status and amount byte.
08:DAFF   8  16   AND #$7F          ; Retain only the low seven bits.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the byte indexed by the preserved Y.
08:DB05   8  16   BMI $08:DB28      ; A negative difference skips the second request.
08:DB07   8  16   BEQ $08:DB28      ; A zero difference also bypasses it.
08:DB09   8  16   STA $27           ; Commit the positive remainder before calling.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E       ; Use the same spatial entry for this separate request.
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Use the restored 16-bit X as the destination slot base.
08:DB16   8  16   STZ $0002,X       ; Clear the following step byte.
```

### 01:8E6A

Contrast the formation caller with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:8E6A   8   8   LDA $0F
01:8E6C   8   8   BPL $01:8E98      ; Without bit 7 of the marker, skip this whole transition.
01:8E6E   8   8   LDA #$08
01:8E70   8   8   STA $02           ; Change step before issuing the request.
01:8E72   8   8   DEC $0A0D         ; Decrement the shared counter first.
01:8E75   8   8   LDA #$43
01:8E77   8   8   JSL $00851E       ; The same entry accepts 8-bit X and Y. Its stack frame is two bytes smaller than on the contact path.
```

### 00:851E

Use the contact caller widths for the saved registers and compute the negative half.

```asm
; Source    M   X   Instruction       Interpretation
00:851E   8  16   PHX               ; Save X at the caller width, two bytes for $08DAF9 or one byte for $018E77.
00:851F   8  16   PHY               ; Save Y at the same width.
00:8520   8  16   PHP               ; Preserve the caller flags, including M and X, for the common exit.
00:8521   8  16   REP #$20          ; Widen A without changing the incoming index width.
00:8523  16  16   SEP #$10          ; Narrow indexes before assigning the signed byte to Y. Both caller paths now have identical widths.
00:8525  16   8   PHA               ; Keep the entire accumulator word, including the low request byte.
00:8526  16   8   LDA $05           ; Load integer X from the actor selected by D.
00:8528  16   8   SEC               ; Set carry to subtract without a borrow.
00:8529  16   8   SBC $09DD         ; Subtract the player X word. The next test uses bit 15 of the wrapped result, with no overflow correction.
00:852C  16   8   BPL $00:853C      ; Zero and positive results branch to the unsigned half.
00:852E  16   8   LSR A             ; Shift the negative word right once.
00:852F  16   8   ORA #$8000        ; Reinsert bit 15. This arithmetic shift gives -1 for a delta of -1 and -2 for -3.
00:8532  16   8   CMP #$FF81        ; Compare the signed half to -127. The shifted negative domain is -16384 through -1.
00:8535  16   8   BPL $00:8545      ; A nonnegative comparison result retains an in-range half, including -127.
00:8537  16   8   LDA #$FF81        ; Replace smaller values with -127, so the low byte never equals $80.
00:853A  16   8   BRA $00:8545      ; Join the positive path at the byte transfer.
```

### 00:853C

Handle zero and positive horizontal offsets.

```asm
; Source    M   X   Instruction       Interpretation
00:853C  16   8   LSR A             ; Logical shift divides a nonnegative word by two, dropping the low bit.
00:853D  16   8   CMP #$007F        ; Compare the half against +127.
00:8540  16   8   BMI $00:8545      ; Keep a strictly smaller value.
00:8542  16   8   LDA #$007F        ; Use +127 on equality or excess.
```

### 00:8545

Pack the displacement in Y and restore the original request word.

```asm
; Source    M   X   Instruction       Interpretation
00:8545  16   8   TAY               ; TAY takes the low byte because the index registers are narrow.
00:8546  16   8   PLA               ; Pull the full word saved at $008525. Only its low byte is retained by the common writer.
00:8547  16   8   BRA $00:8550      ; Branch over the separate centered prologue to $008550. SEP there normalizes the two paths. PLP at $008564 later restores the incoming widths for PLY and PLX.
```

## Sources

- `docs/bosses/review/magna-centipede/Timing.md`
- `docs/parity/x2-crystal-hunter/contact-source.json`
- `docs/parity/x2-crystal-hunter/source.json`
- `XSharp/Engine/NativeSounds.cs`

## Open questions

- The common writer and centered entry are covered separately. This review stops at the branch into the writer and concerns only CPU argument preparation and register widths.
- The sign test uses N and assumes binary subtraction. Whether opposite ends of the 16-bit coordinate range occur together in play is unverified.
- XSharp/Engine/NativeSounds.cs exposes the managed request path. This static review does not establish its handling of negative odd offsets, saturation or coordinate wrap. No runtime comparison was performed.
