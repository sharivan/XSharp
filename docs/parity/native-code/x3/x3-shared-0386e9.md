# X3 — Stage Select shake effect requests and conditional draws

$03:86E9 (headerless file offset $0186E9). The 60-count transition phase calls the allocator on even visits before decrement. At most 30 effects and 60 random draws can originate here. Each successful allocation consumes exactly two draws. Failure suppresses both and the script setup but preserves the already issued CPU command. The X3 random helper $04:BE35 matches X2 $08:CB42 byte for byte over 26 bytes. X1 $84:9086 uses the same steps with $0BA6 in place of $09D6. Call scheduling remains specific to each scene.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu $1E58 | +$26 | 1 | Sample bit one for shake and bit zero for allocation, then decrement. | `00:C3B8`, `00:C3BF`, `00:C3DA`, `00:C3EA`, `00:C3F0` |
| Menu $1E58 | +$02 | 1 | Substate four advances to six at expiry. | `00:C3BC`, `00:C3F4` |
| Low WRAM | $00B7 | 2 | First vertical scroll shadow. | `00:C3CA`, `00:C3D2` |
| Low WRAM | $00BB | 2 | Second vertical scroll shadow. | `00:C3CD`, `00:C3D5` |
| Effect X | +$00 | 4 | New record starts 1, 2, 0, 0. | `03:86F5`, `03:86F8`, `03:86FB`, `03:86FE` |
| Effect X | +$05 | 2 | Integer X from draw one. | `03:871D`, `03:872C` |
| Effect X | +$08 | 2 | Integer Y from draw two. | `03:8720`, `03:8738` |
| Effect X | +$0A | 2 | Effect and variant. | `03:8703`, `03:8710` |
| Effect X | +$11 | 2 | Attributes $34 and category two. | `03:870B`, `03:871A` |
| Effect X | +$16 | 1 | Script assembly selector. | `03:8715`, `03:8744` |
| Low WRAM | $09D6 | 2 | Each draw triples the previous word, takes the high byte modulo 256 and adds it to the previous low byte modulo 256. These two bytes form the next seed. | `03:8723`, `03:872F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C3E3` | `2B 80 01` | encoded | `01:802B` | `00:C3E2` | Command. |
| `00:C3E7` | `E9 86 03` | encoded | `03:86E9` | `00:C3E6` | Effect attempt. |
| `03:86EE` | `59 D8 02` | encoded | `02:D859` | `03:86ED` | Forty-slot allocator. |
| `03:8724` | `35 BE 04` | encoded | `04:BE35` | `03:8723` | Draw X. |
| `03:8730` | `35 BE 04` | encoded | `04:BE35` | `03:872F` | Draw Y. |
| `03:8745` | `67 B9 04` | encoded | `04:B967` | `03:8744` | Script zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C3B6

Earlier phase initializes this transition. Menu D=$1E58, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:C3B6   8   8   LDA #$3C
00:C3B8   8   8   STA $26           ; Seed 60 after the preceding wait.
00:C3BA   8   8   LDA #$04
00:C3BC   8   8   STA $02           ; Enter substate four.
00:C3BE   8   8   RTS
```

### 00:C3BF

Shake on bit one.

```asm
; Source    M   X   Instruction       Interpretation
00:C3BF   8   8   LDA $26
00:C3C1   8   8   BIT #$02          ; The byte test survives REP.
00:C3C3   8   8   REP #$20
00:C3C5  16   8   BEQ $00:C3D2
00:C3C7  16   8   LDA #$0002
00:C3CA  16   8   STA $00B7         ; Use word stores for the two scroll shadows.
00:C3CD  16   8   STA $00BB
00:C3D0  16   8   BRA $00:C3D8
```

### 00:C3D2

Even values issue one command and one attempt.

```asm
; Source    M   X   Instruction       Interpretation
00:C3D2  16   8   STZ $00B7         ; Clear both shadows on the other half-cycle.
00:C3D5  16   8   STZ $00BB
00:C3D8  16   8   SEP #$20
00:C3DA   8   8   LDA $26
00:C3DC   8   8   AND #$01
00:C3DE   8   8   BNE $00:C3EA      ; Odd pre-decrement values skip both requests.
00:C3E0   8   8   LDA #$23
00:C3E2   8   8   JSL $01802B       ; CPU command $23 is already queued on entry to the allocator.
00:C3E6   8   8   JSL $0386E9
00:C3EA   8   8   DEC $26           ; Count down without checking success.
00:C3EC   8   8   BNE $00:C3F6
00:C3EE   8   8   LDA #$78
00:C3F0   8   8   STA $26           ; Start a separate 120-visit phase after the last odd tick.
00:C3F2   8   8   LDA #$06
00:C3F4   8   8   STA $02
00:C3F6   8   8   RTS
```

### 03:86E9

Allocate one record or return immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:86E9   8   8   SEP #$20
03:86EB   8   8   REP #$10          ; Use X16 for the pool scan, preserving the caller’s D.
03:86ED   8  16   JSL $02D859
03:86F1   8  16   BNE $03:8749      ; Z clear means all 40 leading words were nonzero. Return M8/X8 with A low=1 and X=$18. No script or draws.
03:86F3   8  16   LDA #$02
03:86F5   8  16   STA $0001,X       ; Set main phase two before incrementing activity.
03:86F8   8  16   STZ $0002,X
03:86FB   8  16   STZ $0003,X
03:86FE   8  16   INC $0000,X       ; The allocator found a zero leading word, so the new activity byte is one.
03:8701   8  16   LDA #$10
03:8703   8  16   STA $000A,X       ; Effect ID $10.
03:8706   8  16   STZ $0018,X
03:8709   8  16   LDA #$34
03:870B   8  16   STA $0011,X
03:870E   8  16   LDA #$0D
03:8710   8  16   STA $000B,X       ; Variant $0D.
03:8713   8  16   LDA #$17
03:8715   8  16   STA $0016,X       ; Use assembly selector $17.
03:8718   8  16   LDA #$02
03:871A   8  16   STA $0012,X
03:871D   8  16   STZ $0006,X       ; Clear both integer high bytes. The old fractions at +$04 and +$07 survive.
03:8720   8  16   STZ $0009,X
03:8723   8  16   JSL $04BE35       ; First shared draw. The low five bits give X=$68..87 after addition.
03:8727   8  16   AND #$1F
03:8729   8  16   CLC
03:872A   8  16   ADC #$68
03:872C   8  16   STA $0005,X
03:872F   8  16   JSL $04BE35       ; Second draw gives Y=$60..7F, independently masked.
03:8733   8  16   AND #$1F
03:8735   8  16   CLC
03:8736   8  16   ADC #$60
03:8738   8  16   STA $0008,X
03:873B   8  16   REP #$20
03:873D  16  16   PHD
03:873E  16  16   TXA
03:873F  16  16   TCD               ; Install the full slot address as D before narrowing indexes.
03:8740  16  16   SEP #$30
03:8742   8   8   LDA #$00
03:8744   8   8   JSL $04B967       ; Initialize script zero. The installer uses the child page.
03:8748   8   8   PLD               ; Restore the original D. N/Z now describe D, C/V remain clear from the small unsigned Y sum through the saved script status.
03:8749   8   8   SEP #$30
03:874B   8   8   RTL               ; Returns byte widths and unchanged DBR. A, X, Y are scratch on success. No return carry test at the caller.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-pool-f527-21.md`
- `docs/parity/native-code/x3/x3-shared-02e572.md`
- `XSharp/Engine/RNG.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`

## Open questions

- Regression. Begin with seed $1234. The first position is ($72,$6D) and the committed seed $A30D. Run all 60 visits with 30, two or zero available records and no releases. Check each pair of shadows, command count, seed steps and the terminal transition. Compare the three reviewed random helpers.
- RNG.NextValue() advances the matching word. The two-argument NextValue(start,end) projects the current state without stepping, so two calls to that overload would miss both advances. Compare RNG.Advanced notifications against successful allocations, including exhaustion on the third request.
- The fixture deliberately keeps claimed records live. Actual effect lifetimes and competition in the shared pool determine which requests succeed in a recording.
