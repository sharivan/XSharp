# X2 — The title-grid feedback record changes pose and position

Entry `$00:F4F5` at file offset `$0074F5` in the unheadered image. The active return at $00:EDE7 calls this long entry after $00:F418. The wrapper stacks P and D, selects D=$1A18 and byte registers, then restores both on the way out. DBR=$06. The first visit initializes Y=195 and group $55. Every visit restores X=78 and selects pose $0A unless $1E99 is nonzero and $1E98 differs from eight. That combination chooses X=128 and pose $0C. The routine restarts the selected pose, writes +$11=$3E and submits the record to the ordinary display culler. It never decrements the timer.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Record D | +$01 | 1 | Nonzero means the fixed group and Y are initialized. | `00:F505`, `00:F509` |
| Record D | +$04 | 3 | Fraction and integer X, refreshed every visit. | `00:F519`, `00:F51D`, `00:F51F`, `00:F531` |
| Record D | +$07 | 3 | Fraction and integer Y, set on first visit. | `00:F511`, `00:F515`, `00:F517` |
| Record D | +$11 | 1 | Attribute stored after the pose call. | `00:F53B`, `00:F53D` |
| Record D | +$16 | 1 | Group $55 for the pose lookup. | `00:F50F`, `00:F535` |
| Low WRAM | $1E98 | 2 | Selector followed by countdown. The countdown is read first. | `00:F523`, `00:F528`, `00:F52B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F500` | `05 F5` | `00` | `00:F505` | `00:F4FF` | Enter the local marker helper with byte A and indexes. |
| `00:F536` | `90 C6 08` | encoded | `08:C690` | `00:F535` | Restart the pose through group $55. |
| `00:F53E` | `59 D8 00` | encoded | `00:D859` | `00:F53D` | Cull and try appending the record. Visibility and successful insertion are separate results. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:F4F5

Save status and page before selecting the feedback record.

```asm
; Source    M   X   Instruction       Interpretation
00:F4F5   8   8   PHP               ; Caller uses byte widths. The test also verifies a word-width caller.
00:F4F6   8   8   PHD
00:F4F7   8   8   REP #$20
00:F4F9  16   8   LDA #$1A18
00:F4FC  16   8   TCD               ; Use the first record after sixteen 32-byte grid cells.
00:F4FD  16   8   SEP #$30
00:F4FF   8   8   JSR $F505         ; Enter the local marker helper with byte A and indexes.
00:F502   8   8   PLD               ; Restore D before restoring P.
00:F503   8   8   PLP
```

### 00:F504

Return through the long call.

```asm
; Source    M   X   Instruction       Interpretation
00:F504   8   8   RTL               ; No immediate operand depends on the restored widths.
```

### 00:F505

Initialize only when +$01 is zero.

```asm
; Source    M   X   Instruction       Interpretation
00:F505   8   8   LDA $01
00:F507   8   8   BNE $00:F519      ; Any nonzero value reuses the existing Y and group.
00:F509   8   8   INC $01           ; Set the initial phase to one.
00:F50B   8   8   STZ $18           ; Clear the auxiliary byte.
00:F50D   8   8   LDA #$55
00:F50F   8   8   STA $16           ; Select object group $55.
00:F511   8   8   STZ $07
00:F513   8   8   LDA #$C3          ; Y is 195 with fractional and high bytes clear.
00:F515   8   8   STA $08
00:F517   8   8   STZ $09
```

### 00:F519

Select position and pose, then attempt submission.

```asm
; Source    M   X   Instruction       Interpretation
00:F519   8   8   STZ $04           ; Reset fractional X every visit.
00:F51B   8   8   LDA #$4E
00:F51D   8   8   STA $05           ; Start with X=78.
00:F51F   8   8   STZ $06
00:F521   8   8   LDA #$0A          ; Default pose ten.
00:F523   8   8   LDX $1E99
00:F526   8   8   BEQ $00:F535      ; A zero countdown keeps the default.
00:F528   8   8   LDX $1E98
00:F52B   8   8   CPX #$08
00:F52D   8   8   BEQ $00:F535      ; A live selector eight also keeps it.
00:F52F   8   8   LDA #$80
00:F531   8   8   STA $05           ; Set X=128 on the alternate path.
00:F533   8   8   LDA #$0C          ; Alternate pose twelve.
00:F535   8   8   JSL $08C690       ; Restart the pose through group $55.
00:F539   8   8   LDA #$3E
00:F53B   8   8   STA $11           ; Set the fixed display attribute after pose setup.
00:F53D   8   8   JSL $00D859       ; Cull and try appending the record. Visibility and successful insertion are separate results.
00:F541   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0084ef.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-00f418.md`
- `docs/parity/native-code/x2/x2-shared-00f4a4.md`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp/Engine/Entities/HUD/X1PasswordHUD.cs`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `tools/parity/test_x2_bank00_high.py`
- `tools/parity/test_x2_bank00_route.py`

## Open questions

- With a clean record and camera, group $55 resolves through $2F:A0FF to $2F:D0E3. The two measured pose pointers are $2F:D133 and $2F:D13D, both with count sixteen. A changed Y survives later visits while the fractional X byte is cleared every time. Timer zero wins over selector nine. A forced selector zero with nonzero timer also takes the alternate pose, confirming the inequality test.
- With fourteen earlier entries in the zero-priority queue, the cursor and sixteen grid records leave the last word at $077E for the feedback record. With fifteen earlier entries that word already holds $19F8, and the marker cannot append. The culler still writes +$0E=$81. The two traces both call the pose and culling services eighteen times. No pixels, other priority queues or device transfer timing were measured.
- The host X1PasswordScreen stores twelve figure clocks and X1PasswordHUD renders a prompt directly. Those operations omit this separate record, repeated pose restart and queue-capacity dependency. The full-queue cases are injected boundaries, with no claim that the title normally begins with those occupancies.
