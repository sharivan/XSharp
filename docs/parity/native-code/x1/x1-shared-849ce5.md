# X1 — Exactly coincident centers select the top of the airport support

X1 USA v1.0, $84:9CE5 at headerless file offset $021CE5. With the standing rectangle $A552 and support rectangle $DB46, a player at Y 284 and a platform at Y 288 both have center Y 283. The native routine pushes the player to 276, sets the rider latch and merges mask four. One pixel lower selects the opposite face with no change in position.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0002 | 2 | Signed vertical depth after the overlap test. | `84:9CFF`, `84:ABDB` |
| Low WRAM | $0006 | 2 | Unsigned vertical depth including one. | `84:9CF5` |
| Low WRAM | $0BAD | 2 | Integer player X after a horizontal correction. | `84:AC16` |
| Low WRAM | $0BD4 | 1 | Existing top and fresh side bits. | `84:ABE3`, `84:AC26` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:ABB3` | `0E 9C 84` | encoded | `84:9C0E` | `84:ABB2` | Axis comparisons with both signed centers. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:ABB2

Test the two descriptors and retain carry.

```asm
; Source    M   X   Instruction       Interpretation
84:ABB2   8  16   JSL $849C0E       ; The player offset is in X and the support offset is in D.
84:ABB6   8  16   BCC $84:AC29
```

### 84:9CBC

Both descriptors use signed vertical offsets. Zero separation keeps the default sign.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Player center offset minus one is negative.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save the sign-extended offset.
84:9CCC  16  16   STZ $10           ; Default to the upper face.
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Platform center offset minus five is negative.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; At player Y 284 the result is zero.
84:9CE5  16  16   BPL $84:9CED      ; BPL includes zero. Only a lower player selects the other marker.
84:9CE7  16  16   DEC $10           ; At Y 285 the result was minus one.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Test separation against a combined radius of 19.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Unsigned inclusive overlap 20 at equal centers.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; The default sign negates the inclusive depth.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Minus 20 at Y 284. Plus 19 at 285.
```

### 84:ABD9

An earlier top flag suppresses the lower-face flag.

```asm
; Source    M   X   Instruction       Interpretation
84:ABD9  16  16   SEP #$20
84:ABDB   8  16   LDA $0003         ; Consult the signed high byte.
84:ABDE   8  16   BMI $84:ABEE      ; A negative value takes the top branch, including equal centers.
84:ABE0   8  16   LDA $0BD3
84:ABE3   8  16   ORA $0BD4
84:ABE6   8  16   AND #$04
84:ABE8   8  16   BNE $84:AC29      ; At Y 285 the prior mask four prevents the second flag.
84:ABEA   8  16   LDA #$08          ; Otherwise publish mask eight.
84:ABEC   8  16   BRA $84:ABF4
```

### 84:ABF9

Right-side correction.

```asm
; Source    M   X   Instruction       Interpretation
84:ABF9  16  16   LDA $0000
84:ABFC  16  16   BMI $84:AC09      ; Negative uses the other side.
84:ABFE  16  16   DEC A             ; Remove the inclusive unit.
84:ABFF  16  16   CMP #$0009
84:AC02  16  16   BCC $84:AC12      ; Keep a correction of eight or less.
84:AC04  16  16   LDA #$0008        ; A nine-pixel penetration corrects by eight.
84:AC07  16  16   BRA $84:AC12
```

### 84:AC09

Mirror the horizontal correction and select the contact mask.

```asm
; Source    M   X   Instruction       Interpretation
84:AC09  16  16   INC A             ; Reduce magnitude before the signed cap.
84:AC0A  16  16   CMP #$FFF8
84:AC0D  16  16   BPL $84:AC12      ; Apply the same maximum of eight.
84:AC0F  16  16   LDA #$FFF8
84:AC12  16  16   CLC
84:AC13  16  16   ADC $0BAD
84:AC16  16  16   STA $0BAD         ; At offsets 21 and minus 21, the results are 29 and minus 29.
84:AC19  16  16   SEP #$20
84:AC1B   8  16   LDA $0001
84:AC1E   8  16   BMI $84:AC24      ; The original sign controls the mask.
84:AC20   8  16   LDA #$02          ; Mask two for the positive direction.
84:AC22   8  16   BRA $84:AC26
```

### 84:AC24

Either side merges the new flag with earlier contacts.

```asm
; Source    M   X   Instruction       Interpretation
84:AC24   8  16   LDA #$01          ; Mask one for the negative direction.
84:AC26   8  16   TSB $0BD4         ; No side contact sets the rider latch.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-10.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_airport_rearm.py`

## Open questions

- A16. Controlled stage 05 camera samples. Build the placement table and run the rightward scanner, then dispatch $1628 through $80:D344. Test each record separately. The placement state, support rectangle, actor snapshot, rider byte, position integrator and rearm stores are real. Player input, terrain, other actors and the outer scheduler are absent.
- The horizontal span is minus 30 through 30 inclusive. The vertical interval is minus 23 through 15. Equal penetration on both axes selects vertical. Distinctly, equal center Y selects the upper face. A horizontal penetration of eight or nine produces the same eight-pixel correction.
- Source comparison against XSharp 999a448e642383ac27becbd99b747a622864db12. XSharp.Objects.X1/X1FallingPlatform.cs Resolve uses a strict comparison between player and platform center Y. The equality case therefore selects the lower face in the managed source. An isolated .NET 9 X1Strict call to Resolve on the matching assembly returns UP and leaves Y 284. The adjacent inputs 283 and 285 give DOWN at 275 and UP at 285, consistent with the CPU on either side. A center equality is a controlled input here. Its occurrence in a normal route remains open.
