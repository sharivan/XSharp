# X3 — Blizzard Buffalo, decisions before the second charge or grab

$03:CAA7 (headerless file offset $01CAA7). Command zero selects an offset into a six-word jump table. The first decision, an offscreen body, live shards and the sign of the player Y low byte have distinct paths. Choosing a beam can consume a second random draw for a timed charge instead.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $52, D | +$0E | 1 | Remaining prior submission flag after +$0E bit 7 is cleared. | `03:CAB1` |
| Type 3 ID $52, D | +$11 | 1 | Facing bit 6 affects the next X velocity. | `03:CEA7`, `03:CEE4`, `03:CEE8`, `03:CEFE` |
| Type 3 ID $52, D | +$1A | 2 | Signed 8.8 velocity. | `03:CEB0`, `03:CF07` |
| Type 3 ID $52, D | +$2B | 1 | Prior collision result. Bits 0 and 1 select the short reverse. | `03:CACD` |
| Type 3 ID $52, D | +$39 | 1 | Duration only reset on a bounded charge. | `03:CEE2`, `03:CEF7` |
| Type 3 ID $52, D | +$3A | 1 | Shared counter. One or two after the long charge draw. | `03:CEF3` |
| Type 3 ID $52, D | +$3B | 1 | Shard count in bits 0..1, prior charge in bit 2. | `03:CAA7`, `03:CAC2`, `03:CF0D`, `03:CF24` |
| Type 3 ID $52, D | +$27 | 1 | HP with high update bit. | `03:CF1C` |
| Type 3 ID $52, D | +$28 | 1 | Beam receiver, also copied to $1F57. | `03:CF38`, `03:CF3A` |
| $06:0000 | $09E0 | 1 | Low byte of player Y only. | `03:CAC8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:CAED` | `EC CE` | `03` | `03:CEEC` | `03:CAEA` | Timed charge. |
| `03:CAEF` | `A2 CE` | `03` | `03:CEA2` | `03:CAEA` | Until a wall. |
| `03:CAF3` | `46 CF` | `03` | `03:CF46` | `03:CAEA` | Volley. |
| `03:CAF5` | `1C CF` | `03` | `03:CF1C` | `03:CAEA` | Conditional beam. |
| `03:CAF7` | `E0 CE` | `03` | `03:CEE0` | `03:CAEA` | Short reverse. |
| `03:CAB6` | `35 BE 04` | encoded | `04:BE35` | `03:CAB5` | Update native RNG. |
| `03:CAE0` | `35 BE 04` | encoded | `04:BE35` | `03:CADF` | Update native RNG. |
| `03:CEED` | `35 BE 04` | encoded | `04:BE35` | `03:CEEC` | Update native RNG. |
| `03:CEB7` | `67 B9 04` | encoded | `04:B967` | `03:CEB6` | Select pose. |
| `03:CF18` | `67 B9 04` | encoded | `04:B967` | `03:CF17` | Select pose. |
| `03:CF42` | `67 B9 04` | encoded | `04:B967` | `03:CF41` | Select pose. |
| `03:CF2D` | `00 80 01` | encoded | `01:8000` | `03:CF2C` | Signal beam preparation. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EAA5` | `036AA5` | `03:CABC` | 2 | 1 | 1 | 2 | Even offsets 2,8 select charge-to-wall or conditional beam. |
| `06:EAA7` | `036AA7` | `03:CAE6` | 4 | 1 | 1 | 4 | Even offsets 4,8,6,2 select grab, conditional beam, volley, charge-to-wall. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:CAA7

First choice bypasses visibility, shard and position tests.

```asm
; Source    M   X   Instruction       Interpretation
03:CAA7   8   8   LDA $3B           ; D=type-three $52 owner, DBR=$06 and M8/X8. $03:CA0A uses command zero, so this path ends by returning to the weapon scan at $03:CA0D.
03:CAA9   8   8   BIT #$04          ; BIT immediate changes only Z. Bit 2 set denotes a prior timed or reversed charge.
03:CAAB   8   8   BNE $03:CAB1
03:CAAD   8   8   LDX #$00
03:CAAF   8   8   BRA $03:CAEA      ; Offset zero selects $CEEC. This consumes one draw for the counter without choosing among attacks.
```

### 03:CAB1

On subsequent decisions, a zero +$0E invokes the two-way table.

```asm
; Source    M   X   Instruction       Interpretation
03:CAB1   8   8   LDA $0E           ; Test the remaining byte after the $00:DD10 wrapper clears bit 7. The current draw submission is later in this pass.
03:CAB3   8   8   BNE $03:CAC2
03:CAB5   8   8   JSL $04BE35       ; $04:BE35 updates the two bytes at $09D6. The low result bit is used as a byte index.
03:CAB9   8   8   AND #$01
03:CABB   8   8   TAY
03:CABC   8   8   LDA $EAA5,Y       ; In DBR=$06 return offset two or eight. Beam eligibility is tested later.
03:CABF   8   8   TAX
03:CAC0   8   8   BRA $03:CAEA
```

### 03:CAC2

With a nonzero status, live shards take precedence over player Y.

```asm
; Source    M   X   Instruction       Interpretation
03:CAC2   8   8   LDA $3B
03:CAC4   8   8   AND #$03          ; Mask away the charge and hold flags. Either low bit sends the body to an unbounded charge.
03:CAC6   8   8   BNE $03:CADB
03:CAC8   8   8   LDA $09E0         ; M8. Read the low byte of the player world Y, even if the high byte is positive.
03:CACB   8   8   BMI $03:CADF      ; N set selects a random table at $CADF.
03:CACD   8   8   LDA $2B
03:CACF   8   8   BIT #$03          ; Only lateral flags in bits zero and one choose the reversal. Floor contact alone does not.
03:CAD1   8   8   BNE $03:CAD7
03:CAD3   8   8   LDX #$06
03:CAD5   8   8   BRA $03:CAEA      ; Use offset six for volley entry.
```

### 03:CAD7

Lateral contact with low Y byte below 128.

```asm
; Source    M   X   Instruction       Interpretation
03:CAD7   8   8   LDX #$0A          ; Offset ten flips direction and grants 30 visits.
03:CAD9   8   8   BRA $03:CAEA
```

### 03:CADB

Live-shard rule.

```asm
; Source    M   X   Instruction       Interpretation
03:CADB   8   8   LDX #$02          ; Offset two starts command six without resetting its timer.
03:CADD   8   8   BRA $03:CAEA
```

### 03:CADF

The high half of the Y low-byte range takes a four-way draw.

```asm
; Source    M   X   Instruction       Interpretation
03:CADF   8   8   JSL $04BE35
03:CAE3   8   8   AND #$03          ; Zero through three indexes bytes, not words.
03:CAE5   8   8   TAY
03:CAE6   8   8   LDA $EAA7,Y       ; Read the byte offset into the local code table. Index zero goes to existing grab setup $CEC1.
03:CAE9   8   8   TAX
```

### 03:CAEA

Reuse the jump site from x3-blizzard-buffalo for the other five words.

```asm
; Source    M   X   Instruction       Interpretation
03:CAEA   8   8   JMP ($CAED,X)     ; X8 contains an even offset rather than the command stored by the destination. PB remains $03.
```

### 03:CEA2

Offset two, charge until terrain contact.

```asm
; Source    M   X   Instruction       Interpretation
03:CEA2   8   8   REP #$10          ; Only the index width changes.
03:CEA4   8  16   LDY #$FD00
03:CEA7   8  16   LDA $11
03:CEA9   8  16   BIT #$40          ; Facing bit 6 chooses plus three, otherwise minus three.
03:CEAB   8  16   BEQ $03:CEB0
03:CEAD   8  16   LDY #$0300
03:CEB0   8  16   STY $1A           ; Store the full signed 8.8 velocity and narrow indices.
03:CEB2   8  16   SEP #$10
03:CEB4   8   8   LDA #$04
03:CEB6   8   8   JSL $04B967       ; Pose four precedes the command writes on this path.
03:CEBA   8   8   LDA #$06
03:CEBC   8   8   STA $02           ; Command six skips the timer test at $CB80. +$39 and +$3A remain unchanged.
03:CEBE   8   8   STZ $03
03:CEC0   8   8   RTS
```

### 03:CEE0

Offset ten, short reverse.

```asm
; Source    M   X   Instruction       Interpretation
03:CEE0   8   8   LDA #$1E
03:CEE2   8   8   STA $39           ; 30 movement opportunities. No fresh seed at +$3A.
03:CEE4   8   8   LDA $11
03:CEE6   8   8   EOR #$40
03:CEE8   8   8   STA $11           ; Flip bit 6 only and join the timed path after the random draw.
03:CEEA   8   8   BRA $03:CEF9
```

### 03:CEEC

Offset zero or denied beam.

```asm
; Source    M   X   Instruction       Interpretation
03:CEEC   8   8   JSL $04BE35       ; The fallback repeats the RNG call even if the beam decision already drew.
03:CEF0   8   8   AND #$01
03:CEF2   8   8   INC A
03:CEF3   8   8   STA $3A           ; Store one or two. Later successful grab setup at $CEC1 can inherit this count.
03:CEF5   8   8   LDA #$78
03:CEF7   8   8   STA $39           ; 120 movement opportunities after preparation.
```

### 03:CEF9

Timed charge and short reverse share this entry.

```asm
; Source    M   X   Instruction       Interpretation
03:CEF9   8   8   REP #$10
03:CEFB   8  16   LDY #$FD00        ; X16 for the velocity constant. M is still eight.
03:CEFE   8  16   LDA $11
03:CF00   8  16   BIT #$40
03:CF02   8  16   BEQ $03:CF07
03:CF04   8  16   LDY #$0300
03:CF07   8  16   STY $1A           ; Write the two-byte velocity before SEP.
03:CF09   8  16   SEP #$10
03:CF0B   8   8   LDA #$04
03:CF0D   8   8   TSB $3B           ; Mark prior charge, preserving shard bits.
03:CF0F   8   8   LDA #$04
03:CF11   8   8   STA $02           ; Command four selects a bounded charge. Step zero waits for the pose marker.
03:CF13   8   8   STZ $03
03:CF15   8   8   LDA #$04
03:CF17   8   8   JSL $04B967       ; Select pose four after the state writes.
03:CF1B   8   8   RTS
```

### 03:CF1C

Offset eight, conditional beam.

```asm
; Source    M   X   Instruction       Interpretation
03:CF1C   8   8   LDA $27
03:CF1E   8   8   AND #$7F          ; Ignore the HP publication bit.
03:CF20   8   8   CMP #$11
03:CF22   8   8   BPL $03:CEEC      ; On the masked 0..127 input, BPL after subtracting 17 rejects HP 17 and higher.
03:CF24   8   8   LDA $3B
03:CF26   8   8   AND #$03
03:CF28   8   8   BNE $03:CEEC      ; Nonzero shard count rejects the beam independently, including on the offscreen branch.
03:CF2A   8   8   LDA #$71
03:CF2C   8   8   JSL $018000       ; Send command $71 only on the accepted path.
03:CF30   8   8   LDA #$0C
03:CF32   8   8   STA $02           ; Command twelve, step zero.
03:CF34   8   8   STZ $03
03:CF36   8   8   LDA #$0D
03:CF38   8   8   STA $28           ; Set active receiver and the backup used after flash expiry to $0D.
03:CF3A   8   8   STA $1F57
03:CF3D   8   8   STZ $30           ; Clear the hit gate before selecting pose one.
03:CF3F   8   8   LDA #$01
03:CF41   8   8   JSL $04B967
03:CF45   8   8   RTS
```

### 03:CF46

Offset six, schedule the volley.

```asm
; Source    M   X   Instruction       Interpretation
03:CF46   8   8   LDA #$08
03:CF48   8   8   STA $02           ; Command eight, step zero. The next body visit initializes its count.
03:CF4A   8   8   STZ $03
03:CF4C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-blizzard-buffalo.md`
- `docs/parity/native-code/x3/x3-boss-damage.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs`
- `XSharp.Tests/X3BlizzardBuffaloControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-20.md`

## Open questions

- Regression. test_selection_tables_thresholds_fallback_and_draw_count supplies decision states after loading the actual owner. Y=895 and 911 exercise opposite branches despite both being positive. Count visits to $04:BE35 to distinguish a denied beam from an ordinary charge.
- XSharp. BlizzardBuffaloControl.Choose matches the branch order in these controls. Its Visible input is Boolean. Native +$0E semantics still depend on prior submission, and the tests do not exhaust camera clipping or the live projectile retirement pass.
