# X1 — Actor $48 short return after a long call in either accumulator width

X1 USA v1.0, $80:FB33 at headerless file offset $007B33. The regular and restricted scans leave different short return words on the stack, then tail-dispatch through $80:F983 to the same long call. Its initializer returns with word A. Its early movement and release exits return with byte A. The RTS at the reviewed site tolerates either width. Both callers widen A and clear C before stepping to the next record.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$00 | 2 | Status and even primary phase. | `80:D508`, `80:D525`, `87:C07A`, `82:839A` |
| Actor direct page | +$05 | 2 | Integer X. | `80:D548`, `87:C0A1` |
| Actor direct page | +$08 | 2 | Integer Y. | `80:D54C`, `87:C0A6`, `87:C0C3` |
| Actor direct page | +$0A | 1 | Type ID. | `80:D556` |
| Actor direct page | +$0E | 1 | Presentation flags. | `80:D530`, `80:D554` |
| Actor direct page | +$22 | 4 | Ordinary snapshot, integer X and Y. | `80:D54A`, `80:D54E` |
| Native stack | S-4 through S | 5 | With S measured before JSR, ascending memory contains $32, $FB, $80, $0E or $2D, $D5 during JSL. | `80:D50C`, `80:D52B`, `80:FB2F`, `80:FB33` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F983` | `2F FB` | `80` | `80:FB2F` | `80:D55A` | Actor $48. |
| `87:C07F` | `85 C0` | `87` | `87:C085` | `87:C07C` | Offset $00. Initialize. |
| `87:C081` | `AE C0` | `87` | `87:C0AE` | `87:C07C` | Offset $02. Update. |
| `87:C083` | `11 C2` | `87` | `87:C211` | `87:C07C` | Offset $04. Release. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Push $D50E and call the snapshot path for any nonzero status. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Negative status pushes $D52D, skipping the snapshot. |
| `80:D535` | `8F 80 82` | encoded | `82:808F` | `80:D534` | Broader presentation test. |
| `80:FB30` | `7A C0 87` | encoded | `87:C07A` | `80:FB2F` | JSL pushes bank $80 and word $FB32. D stays on the actor. |
| `87:C0CD` | `8F 80 82` | encoded | `82:808F` | `87:C0CC` | At or above 288 present before returning. |
| `87:C212` | `98 83 82` | encoded | `82:8398` | `87:C211` | Tail into release. Its RTL consumes the original JSL return. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary scan from x1-service-80d2c1. DBR $86, binary arithmetic. Rebind D for each record.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Record $0E68 plus $40 times its index.
80:D506  16   8   SEP #$30          ; Force M8/X8 before dispatch.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Push $D50E and call the snapshot path for any nonzero status.
80:D50F   8   8   REP #$21          ; Both incoming widths converge at REP #$21. The listing uses M8 for the normal return.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Add 64 to D with C clear.
80:D515  16   8   CMP #$1228        ; Stop before $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS               ; Return with byte widths and D still on the last record.
```

### 80:D51D

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Zero skips the slot.
80:D529   8   8   BPL $80:D530      ; Positive status bypasses action dispatch.
80:D52B   8   8   JSR $D550         ; Negative status pushes $D52D, skipping the snapshot.
80:D52E   8   8   BRA $80:D538      ; Target $D538 widens A regardless of return width.
```

### 80:D530

Restricted presentation or next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538      ; Only a negative +$0E reaches presentation here.
80:D534   8   8   JSL $82808F       ; Broader presentation test.
80:D538   8   8   REP #$21          ; Force word A, C clear.
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Repeat for the same 15 slots.
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:D546

Two main dispatch paths.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save original integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save original integer Y.
80:D550  16   8   SEP #$20          ; Restricted action entry skips these writes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear old submission bit.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $48 to $90.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the word at $80:F983. No extra stack frame.
```

### 80:FB2F

Bank bridge in x1-checkpoint-loader. M8/X8 on entry.

```asm
; Source    M   X   Instruction       Interpretation
80:FB2F   8   8   JSL $87C07A       ; JSL pushes bank $80 and word $FB32. D stays on the actor.
80:FB33   8   8   RTS               ; After RTL the JSR return remains. RTS consumes it unchanged. The listed M8 is only one arrival. M16 gives the same opcode and stack effect.
```

### 87:C07A

Primary dispatch in x1-shared-87c242.

```asm
; Source    M   X   Instruction       Interpretation
87:C07A   8   8   LDX $01
87:C07C   8   8   JMP ($C07F,X)     ; Tail-dispatch by phase within bank $87.
```

### 87:C097

Initializer after common setup and pose selection.

```asm
; Source    M   X   Instruction       Interpretation
87:C097   8   8   REP #$20
87:C099  16   8   LDA #$0100
87:C09C  16   8   STA $1C           ; Upward speed $0100.
87:C09E  16   8   LDA #$1840
87:C0A1  16   8   STA $05           ; Replace placement X with 6208.
87:C0A3  16   8   LDA #$0160
87:C0A6  16   8   STA $08           ; Replace placement Y with 352.
87:C0A8  16   8   LDA #$D29C
87:C0AB  16   8   STA $20           ; Store box pointer $D29C. A retains the word, N set and Z clear.
87:C0AD  16   8   RTL               ; RTL returns to $80:FB33 in M16 here. The movement branch also reaches this opcode with M8.
```

### 87:C0C1

Movement after secondary update.

```asm
; Source    M   X   Instruction       Interpretation
87:C0C1   8   8   REP #$20
87:C0C3  16   8   LDA $08
87:C0C5  16   8   CMP #$0120        ; Unsigned comparison against 288.
87:C0C8  16   8   SEP #$20
87:C0CA   8   8   BCC $87:C0AD      ; With Y below 288 return directly via $C0AD, M8 and C clear.
87:C0CC   8   8   JML $82808F       ; At or above 288 present before returning.
```

### 87:C211

Phase four.

```asm
; Source    M   X   Instruction       Interpretation
87:C211   8   8   JML $828398       ; Tail into release. Its RTL consumes the original JSL return.
```

### 82:8398

Release.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear first four bytes and word +$0E.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL               ; Long return with byte widths.
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-shared-87c242.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-actor-3d.md`
- `XSharp/Engine/Entities/Entity.cs`
- `tools/parity/test_x1_bank80_returns.py`

## Open questions

- Regression case. Put actor $48 at the first slot with status $81, X=5632 and Y=208. Run both scans to their first post-dispatch instruction. Old coordinates are saved only on the ordinary path. Check five stack writes and unchanged S after return for phases zero, two and four. Then use a second active slot immediately after the word-A initializer.
- Entity.Origin updates LastOrigin on assignment and Entity.OnSpawn sets it to Origin. The ordinary native path snapshots before the initializer relocates the actor. The restricted path keeps older snapshot words. Compare the first collision or interpolation consumer after spawning on the two paths, including whether the host replaces a previous value at spawn.
- This bridges the width and stack boundary left open in x1-checkpoint-loader. See x1-shared-87c242 for the subsequent movement, contact and handoff. Synthetic negative activity on a restricted visit does not establish when the real placement receives that status. Other titles need their own dispatch tables.
