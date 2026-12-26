# X2 — Sea Canthller next magnitude before the current motion step

Entry `$07:DB87` at file offset `$03DB87` in the unheadered image. At $07:D81C a negative +$03 bypasses this call. Otherwise D selects body $29, DBR=$06, A and indexes are bytes and arithmetic is binary. The helper saves P and computes a word magnitude. Unsigned route cursor +$35 at or beyond $00B8 forces 256. Earlier commands use the signed low word of body X minus player X. The new value goes to +$37 before the existing velocity is integrated. PLP restores the caller flags and widths. B:A retains the word result. The helper touches neither index.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sea Canthller at D | +$03 | 1 | Negative skips this post-command service. | `07:D81C` |
| Sea Canthller at D | +$35 | 2 | Route cursor tested as an unsigned word. | `07:DB8A` |
| Sea Canthller at D | +$05 | 2 | Integer X before this motion step. | `07:DB91` |
| Sea Canthller at D | +$37 | 2 | Next movement magnitude in subpixels. | `07:DBD8` |
| Low WRAM | $09DD | 2 | Current integer player X. | `07:DB94` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D821` | `87 DB` | `07` | `07:DB87` | `07:D820` | Store the next magnitude before integration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D81C

Existing active-route gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D81C   8   8   LDA $03
07:D81E   8   8   BMI $07:D833      ; A negative control byte enters the exit branch.
07:D820   8   8   JSR $DB87         ; Store the next magnitude before integration.
```

### 07:DB87

Late-route override and nonnegative difference of at least 512.

```asm
; Source    M   X   Instruction       Interpretation
07:DB87   8   8   PHP               ; Save the caller status and force word A.
07:DB88   8   8   REP #$20
07:DB8A  16   8   LDA $35
07:DB8C  16   8   CMP #$00B8
07:DB8F  16   8   BCS $07:DBD0      ; Cursor at or beyond $B8 uses 256 without reading player X.
07:DB91  16   8   LDA $05
07:DB93  16   8   SEC
07:DB94  16   8   SBC $09DD         ; Subtract player X modulo 65536.
07:DB97  16   8   BMI $07:DBBC      ; Bit fifteen selects the negative half.
07:DB99  16   8   CMP #$0200
07:DB9C  16   8   BCC $07:DBA3      ; Unsigned 0 through 511 continue.
07:DB9E  16   8   LDA #$0300        ; At least 512 selects 768.
07:DBA1  16   8   BRA $07:DBD8
```

### 07:DBA3

Body ahead by 256 through 511.

```asm
; Source    M   X   Instruction       Interpretation
07:DBA3  16   8   CMP #$0100
07:DBA6  16   8   BCC $07:DBAD
07:DBA8  16   8   LDA #$0020        ; Use the minimum magnitude, 32.
07:DBAB  16   8   BRA $07:DBD8
```

### 07:DBAD

Body ahead by 32 through 255.

```asm
; Source    M   X   Instruction       Interpretation
07:DBAD  16   8   CMP #$0020
07:DBB0  16   8   BCC $07:DBB7
07:DBB2  16   8   LDA #$0080        ; Select 128.
07:DBB5  16   8   BRA $07:DBD8
```

### 07:DBB7

Nonnegative gap below 32.

```asm
; Source    M   X   Instruction       Interpretation
07:DBB7  16   8   LDA #$0100        ; Select 256.
07:DBBA  16   8   BRA $07:DBD8
```

### 07:DBBC

Body behind by more than 256.

```asm
; Source    M   X   Instruction       Interpretation
07:DBBC  16   8   CMP #$FF00
07:DBBF  16   8   BCS $07:DBC6      ; Exactly -256 takes the next interval.
07:DBC1  16   8   LDA #$0300        ; More negative selects 768.
07:DBC4  16   8   BRA $07:DBD8
```

### 07:DBC6

Negative difference from -256 through -33.

```asm
; Source    M   X   Instruction       Interpretation
07:DBC6  16   8   CMP #$FFE0
07:DBC9  16   8   BCS $07:DBD0      ; Exactly -32 joins the central band.
07:DBCB  16   8   LDA #$0180        ; Select 384.
07:DBCE  16   8   BRA $07:DBD8
```

### 07:DBD0

Small negative gap or late route.

```asm
; Source    M   X   Instruction       Interpretation
07:DBD0  16   8   LDA #$0100        ; Select 256.
07:DBD3  16   8   BRA $07:DBD8
```

### 07:DBD8

Common word write and return.

```asm
; Source    M   X   Instruction       Interpretation
07:DBD8  16   8   STA $37           ; Write the next magnitude. Leave both velocity components unchanged.
07:DBDA  16   8   SEP #$20
07:DBDC   8   8   PLP               ; Restore all saved caller flags.
```

### 07:DBDD

Return to the active route.

```asm
; Source    M   X   Instruction       Interpretation
07:DBDD   8   8   RTS               ; The caller receives the preserved status.
```

## Sources

- `docs/parity/native-code/x2/x2-sea-canthller.md`
- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs`
- `XSharp.Tests/SeaCanthllerRouteTests.cs`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- SeaCanthllerRoute.Magnitude agrees with the tested cutoffs, including -256 and -32. Advance computes the next magnitude from the pre-integration position. Its host difference is an int. The native difference wraps to a signed word. A cross-boundary test exercises arithmetic rather than proving such separation occurs in stage three.
- Check adjacent integers around -256, -32, 32, 256 and 512 plus both word extrema at cursors $B7, $B8 and $0100. Confirm the new magnitude is stored before $00:D9AF and that the current X velocity survives. A negative action byte must leave the magnitude unchanged.
- The preceding route command can update velocity independently. The unreachable-looking immediate at $07:DBD5 is outside these traced branch paths. Its independent reachability and Cx4 timing remain open.
