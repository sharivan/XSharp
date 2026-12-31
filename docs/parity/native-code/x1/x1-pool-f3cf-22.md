# X1 — X1 small effect $22 animates in place and retires on the next negative control byte

Both $80:F3CF scans route effect $22 through $80:F413 to $80:F4F5 and $82:F611. There are no direct family 1 placements for this selector in the supplied extract. Traced runtime requests include the Armored Armadillo rock burst, Bee Blader wreck and deck impacts, and another subtype $02 path. The first update merges mask $34 with the incoming attributes, installs group $17 and the requested variant, then ticks the script immediately. Each actual update retires the record when the post-tick control is negative. Leaving the visibility window only suppresses presentation. XSharp models the same 31-record pool in original-slot mode. Its ArmadilloShot and BeeBlader emitters preserve the conditional and paired request orders. The Armored Armadillo research copies in XSharp and HunterBaseStudio include the bridge, the effect entry and the burst helper. On the stage 03 roll impact, four successful $2B allocations use one shared variant draw and two new speed draws each. The 19-byte selector window and two sixteen-word speed tables are adjacent. The independent effect initializer consumes the six subtypes as three pairs of poses before it reuses +$0B for slot parity.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$00 | 1 | Active byte. The allocator tests this byte and the latch together as a zero word. A new request increments this byte to one. A negative active value also updates on restricted scans. | `82:82D8`, `83:BBB4`, `80:D363`, `80:D38C`, `82:839A`, `80:D388` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$01 | 1 | Initialization latch, zero for a new record and set to one on the first ordinary callback. Retirement clears it along with active. | `82:F611`, `82:F615`, `82:839A` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$02 | 2 | Additional cleared state word. No new state dispatch through these bytes appears in the $22 controller. | `82:839C` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$05 | 2 | Integer X position copied from an emitter and compared as a word to camera X. The controller leaves the coordinate in place. | `83:BBC7`, `82:BB8D`, `82:E6E8`, `82:EA4A`, `82:8092`, `82:80B7` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$08 | 2 | Integer Y position. The wreck request adds $10 before publishing the position. | `83:BBCD`, `82:BB93`, `82:BB96`, `82:E6ED`, `82:EA4F`, `82:80A1`, `82:80C6` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$0A | 1 | Small-effect table selector, here $22. Numeric IDs are local to $80:F3CF. | `80:D36B`, `80:D392`, `83:BBB9`, `82:BB7E`, `82:E6D8`, `82:EA38` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$0B | 1 | Unsigned variant indexing relative script words by twice the value. Traced writers supply $00, $02, $03 and $04. | `83:BBBC`, `82:BB83`, `82:E6DD`, `82:EA3D`, `82:F621`, `84:8F32` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$0E | 1 | Visibility. The normal pass clears bit 7 first. A successful presentation check writes $81 and a miss writes zero without releasing the record. | `80:D369`, `80:D39B`, `82:80B1`, `82:80D6`, `82:80DD` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$0F | 1 | Current script control. Its sign after advancement determines retirement. This byte is cleared by the word store at +$0E. | `84:8EFD`, `84:8F44`, `82:F62B`, `82:839E` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$11 | 1 | Emitter attributes combined with $34 by a bit-set operation. Incoming $00 and $40 become $34 and $74 respectively. | `83:BBBF`, `82:BB86`, `82:E6E1`, `82:EA43`, `82:F619` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$12 | 1 | Presentation jump offset consumed unchanged when nonnegative. Negative values map to $0A. | `82:80E1`, `82:80E3`, `82:80E7` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$13 | 1 | Delay in full callbacks, decremented on the setup callback too. Zero remaining reloads from the next script record. | `84:8EEE`, `84:8EF0`, `84:8F3E` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$14 | 2 | Script index base, then cursor word. Setup loads a bank from the group table and the tick routine reloads bank $AF on advancement. | `84:8EF8`, `84:8F20`, `84:8F34`, `84:8F38` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$16 | 1 | Group $17 selects the triple at $AF:A045. The group read masks out the neighboring byte. | `82:F61F`, `84:8F0E`, `84:8F10` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$17 | 1 | Third byte of the current script entry with bit 7 asserted on each load. | `84:8F49`, `84:8F4D` |
| X1 small-effect slot at $1928 + $20 * i, i = 0..30 | +$18 | 1 | Reset once by this controller. The meaning of any prior contents is unconfirmed. | `82:F61B` |
| X1 pass controls | $1F17 | 1 | Nonzero chooses the restricted scan. In the zero case every active record receives its ordinary callback. | `80:D293`, `80:D296` |
| X1 camera | $1E4D | 2 | Camera X used in both biased unsigned comparisons. | `82:8094`, `82:80B9` |
| X1 camera | $1E50 | 2 | Camera Y used in both biased unsigned comparisons. | `82:80A3`, `82:80C8` |
| Armored Armadillo parent direct page | +$3D | 1 | Fragment count index. Four successful fragment allocations precede the $22 request. Any fragment failure ends this helper. | `83:BB3D`, `83:BB5F`, `83:BB78`, `83:BBAA` |
| Armored Armadillo burst scratch | $0000 | 4 | Two position words retained during this burst for the four fragments and optional effect. Other callers reuse this storage. | `83:B4BC`, `83:B4C1`, `83:BB94`, `83:BB9A`, `83:BBC4`, `83:BBCA` |
| Armored Armadillo burst scratch | $0004 | 1 | Single masked nibble chosen before any allocation, reused for all successful fragment variants. | `83:BB45`, `83:BB5B` |
| Rock fragment at X | +$0B | 1 | Subtype $24..$29 until $83:F9AC. Never reread this byte as a variant after initialization. | `83:BB65` |
| Rock fragment at X | +$1A | 2 | Signed horizontal velocity in 1/256 pixel per update. Negation depends on counter parity. | `83:BB79`, `83:BB7C`, `83:BB82` |
| Rock fragment at X | +$1C | 2 | Upward velocity in 1/256 pixel per update before the first $40 subtraction. | `83:BB8E`, `83:BB91`, `83:BBA4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F413` | `F5 F4` | `80` | `80:F4F5` | `80:D36F` | Selector $22 doubles to $44. Both $80:D36F and $80:D396 use this word at $F3CF + $44. |
| `80:F4F6` | `11 F6 82` | encoded | `82:F611` | `80:F4F5` | Long call operand in the $22 effect bridge. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Visibility-only call for ordinary records during the restricted pass. |
| `82:F624` | `07 8F 84` | encoded | `84:8F07` | `82:F623` | Initialize group $17 and the selected variant. |
| `82:F628` | `EA 8E 84` | encoded | `84:8EEA` | `82:F627` | Step the shared script timer on every full callback. |
| `82:F630` | `98 83 82` | encoded | `82:8398` | `82:F62F` | Long retirement tail for a negative control byte. |
| `82:F634` | `8F 80 82` | encoded | `82:808F` | `82:F633` | Long visibility tail for other control bytes. |
| `83:B4C5` | `38 BB` | `83` | `83:BB38` | `83:B4C4` | Short call with scratch position ready. |
| `83:BB49` | `D3 82 82` | encoded | `82:82D3` | `83:BB48` | Reserve a fragment before drawing its two additional samples. |
| `83:BBAF` | `D3 82 82` | encoded | `82:82D3` | `83:BBAE` | Reserve effect $22 only after four successful fragment writes. |
| `82:E6BB` | `CD E6` | `82` | `82:E6CD` | `82:E6BA` | First independent deck allocation. |
| `82:E6C0` | `CD E6` | `82` | `82:E6CD` | `82:E6BF` | Mirrored deck allocation. |
| `82:E9BC` | `27 EA` | `82` | `82:EA27` | `82:E9BB` | First threshold uses index two. |
| `82:E9D4` | `27 EA` | `82` | `82:EA27` | `82:E9D3` | Second threshold uses index zero. |
| `82:BB74` | `D3 82 82` | encoded | `82:82D3` | `82:BB73` | Reserve the wreck effect before enabling its debris spray. |
| `82:E6CE` | `D3 82 82` | encoded | `82:82D3` | `82:E6CD` | Reserve a deck effect independently for each caller. |
| `82:EA2E` | `D3 82 82` | encoded | `82:82D3` | `82:EA2D` | Reserve the variant-two effect after saving its attribute. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `84:8F1C` | Group $17 selects offset $45 in the three-byte group table. The base word comes from $84:8F1C and the bank byte from $84:8F24. Variant words are relative offsets. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C9D8` | `0349D8` | `83:BB62` | 19 | 1 | 1 | 19 | DBR $86, A8/Y16 at the stage 03 impact. Seventeen controlled seeds reach all sums 0..18 of the masked draw and the 3..0 counter. |
| `86:C9EB` | `0349EB` | `83:BB79` | 16 | 2 | 2 | 32 | Horizontal magnitudes. A16/Y16 and DBR $86. The same probes reach all even displacements 0..30. |
| `86:CA0B` | `034A0B` | `83:BB8E` | 16 | 2 | 2 | 32 | Vertical speeds. A16/Y16 and DBR $86. The second independent index reaches every even displacement 0..30. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary scan of the small-effect records. The slot address serves as direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Both the accumulator and index are byte-sized for dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip records whose first byte is zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the previous presentation sign before invoking the controller.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the kind as an eight-bit table offset.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Kind $22 selects byte offset $44 within $F3CF.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance the direct page by $20 bytes.
80:D378  16   8   CMP #$1D08        ; Stop before $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted pass. A negative active byte still enables the callback.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Inactive slots bypass both paths.
80:D38C   8   8   BPL $80:D39B      ; Ordinary positive allocations go to the visibility-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; The signed active case clears the previous visibility sign.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; The same $F413 word selects the $F4F5 bridge on this pass.
80:D399   8   8   BRA $80:D3A3      ; Rejoin the common stride.
```

### 80:D39B

Previously visible ordinary effects can be resubmitted without advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; No presentation attempt after bit 7 was cleared.
80:D39F   8   8   JSL $8280B4       ; Recheck with the narrower camera window.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Move to the next $20-byte slot.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Reload direct page before checking the next record.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4F5

Bridge from the program-bank indexed call to the effect controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F4F5   8   8   JSL $82F611       ; The long target is $82:F611. The controller returns via its selected long tail.
80:F4F9   8   8   RTS               ; Resume the scan through the short return.
```

### 82:F611

Single initialization latch followed immediately by the common script tick and retirement test.

```asm
; Source    M   X   Instruction       Interpretation
82:F611   8   8   LDA $01           ; Read the record-local initialization latch.
82:F613   8   8   BNE $82:F627      ; Subsequent updates jump directly to the clock.
82:F615   8   8   INC $01           ; Only a zero latch becomes one.
82:F617   8   8   LDA #$34
82:F619   8   8   TSB $11           ; OR $34 into the existing flags. Bit 6 supplied by a mirrored pair survives.
82:F61B   8   8   STZ $18           ; Clear the auxiliary byte once.
82:F61D   8   8   LDA #$17
82:F61F   8   8   STA $16           ; Select script group $17.
82:F621   8   8   LDA $0B           ; Pass the emitter-selected variant.
82:F623   8   8   JSL $848F07       ; Initialize the script cursor, timer and current control.
82:F627   8   8   JSL $848EEA       ; Tick even on the same invocation that installed the script.
82:F62B   8   8   LDA $0F           ; Test the control byte after the tick.
82:F62D   8   8   BPL $82:F633      ; Sign clear goes to the visibility check.
82:F62F   8   8   JML $828398       ; Sign set reaches the small-slot clear routine before presentation.
```

### 82:F633

Normal nonterminal tail.

```asm
; Source    M   X   Instruction       Interpretation
82:F633   8   8   JML $82808F       ; No movement or position write precedes the camera test.
```

### 82:808F

Wide presentation test used after a full update.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D         ; Subtract camera X from the effect X word.
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Bias by $60 and reject unsigned values at or above $1C0. Relative X must be in [-96,352).
82:809E  16   8   BCS $82:80AF
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50         ; Subtract camera Y from the effect Y word.
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Bias by $50 and require relative Y in [-80,304).
82:80AD  16   8   BCC $82:80D9      ; Both accepted coordinates reach the shared presentation routine.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Clear only the visible byte. The allocation and clock survive.
82:80B3   8   8   RTL
```

### 82:80B4

Narrow presentation test used when the controller is skipped.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Bias the horizontal displacement by $20.
82:80C0  16   8   CMP #$0140        ; Require X in [-32,288).
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Bias the vertical displacement by $10.
82:80CF  16   8   CMP #$0100        ; Require Y in [-16,240).
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear visibility on either rejection.
82:80D8   8   8   RTL
```

### 82:80D9

Shared acceptance marks the record visible before submitting it.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Coordinates were compared with a 16-bit accumulator.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 to the visibility byte.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Select the presentation handler by the byte at +$12.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; A negative selector falls back to offset $0A.
82:80E7   8   8   JMP ($80EA,X)     ; The target table handles presentation independently of the effect ID.
```

### 82:8398

Retirement resets three words, leaving position and attributes untouched here.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear active and initialization bytes together.
82:839C  16   8   STZ $02           ; Clear the word beginning at +$02.
82:839E  16   8   STZ $0E           ; Clear visibility and control together.
82:83A0  16   8   SEP #$20          ; Restore byte accumulator before returning.
82:83A2   8   8   RTL
```

### 80:D293

Mode selection for the small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the byte controlling restricted updates.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the full pass.
80:D298   8   8   JSR $D380         ; Nonzero enters the restricted scan.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Full pass call.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Invoke the ordinary scan when $1F17 is zero.
```

### 82:82D3

First-fit small-effect allocation across 31 records. Both returns leave X wide and M narrow.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; First candidate is $1928.
82:82D8  16  16   LDA $0000,X       ; Test the full activation and initialization word.
82:82DB  16  16   BEQ $82:833B      ; A completely zero word accepts this address in X.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; The exclusive bound is $1D08. Last slot is $1CE8.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure produces one and leaves Z clear.
82:82EC   8  16   RTL
```

### 82:833B

Allocator success return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set the Z and M flags together. Callers branch on Z with a 16-bit slot index.
82:833D   8  16   RTL
```

### 84:8EEA

Shared per-tick clock. Expiration advances by a three-byte entry before checking the old control.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30          ; Use byte timer and index.
84:8EEE   8   8   DEC $13           ; Predecrement the current delay. An initial zero wraps to $FF.
84:8EF0   8   8   BNE $84:8F4F      ; Nonzero leaves cursor and control unchanged.
84:8EF2   8   8   LDA #$AF          ; Use bank $AF for the advancing cursor.
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Each entry occupies three bytes.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative prior control skips the extra link.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; The negative-control route adds the indirect displacement before reloading.
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Shared setup and reload. The group chooses a 24-bit base and the variant a relative word.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the caller argument before indexing the group.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF        ; Only the low byte of +$16 participates.
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Tripling $17 yields offset $45.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; Read the base word at $AF:A045 for this effect.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; Load the bank byte separately.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF        ; Mask the requested variant to eight bits.
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Read a word at twice the variant.
84:8F36  16  16   ADC $14           ; The word is relative to the group base.
84:8F38  16  16   STA $14           ; Setup and timer expiration converge on the new cursor.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Reload delay.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Reload control before the caller tests its sign.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Store the third entry byte.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Set its high flag.
84:8F4F   8   8   PLB
84:8F50   8   8   PLP               ; Restore caller widths.
```

### 84:8F51

Return to the effect after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; The $22 callback uses byte accumulator and indexes.
```

### 83:B4AB

Armored Armadillo impact supplies the center to the fragment and effect allocator.

```asm
; Source    M   X   Instruction       Interpretation
83:B4AB   8   8   LDA $11
83:B4AD   8   8   ASL A
83:B4AE   8   8   ASL A             ; Carry now reflects bit 6 of the parent attributes.
83:B4AF   8   8   REP #$20
83:B4B1  16   8   LDA #$0010
83:B4B4  16   8   BCS $83:B4B9      ; The set side keeps +16 and the other side chooses -16.
83:B4B6  16   8   LDA #$FFF0
83:B4B9  16   8   CLC
83:B4BA  16   8   ADC $05
83:B4BC  16   8   STA $0000         ; Save the offset X coordinate in global scratch.
83:B4BF  16   8   LDA $08
83:B4C1  16   8   STA $0002         ; Reuse the parent Y word.
83:B4C4  16   8   JSR $BB38         ; Call the burst with M wide.
83:B4C7  16   8   SEP #$20
83:B4C9   8   8   JSL $849086       ; This subsequent random draw belongs to the caller.
```

### 83:BB38

One shared random nibble precedes the first attempt. A failed fragment allocation exits immediately.

```asm
; Source    M   X   Instruction       Interpretation
83:BB38  16   8   PHP               ; Save the parent widths.
83:BB39  16   8   SEP #$30
83:BB3B   8   8   LDA #$03
83:BB3D   8   8   STA $3D           ; Count from three down through zero.
83:BB3F   8   8   JSL $849086
83:BB43   8   8   AND #$0F
83:BB45   8   8   STA $0004         ; Retain the low nibble for variant selection.
83:BB48   8   8   JSL $8282D3       ; Request a $20-byte record. Later iterations already have X wide.
```

### 83:BB4F

Early burst return.

```asm
; Source    M   X   Instruction       Interpretation
83:BB4F  16   8   RTS               ; The caller at $83:B4C4 resumes with its original widths.
```

### 83:BB50

After four fragment successes, attempt one stationary subtype zero effect in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
83:BB50   8  16   INC $0000,X
83:BB53   8  16   LDA #$2B
83:BB55   8  16   STA $000A,X       ; Install fragment $2B first.
83:BB58   8  16   LDA #$00
83:BB5A   8  16   XBA
83:BB5B   8  16   LDA $0004
83:BB5E   8  16   CLC
83:BB5F   8  16   ADC $3D
83:BB61   8  16   TAY
83:BB62   8  16   LDA $C9D8,Y       ; DBR $86. Y = shared low nibble + remaining counter, in 0..18. Subtype = $24 + Y modulo six, with the modulo applied before the addition.
83:BB65   8  16   STA $000B,X
83:BB68   8  16   REP #$20
83:BB6A  16  16   STZ $000C,X
83:BB6D  16  16   JSL $849086       ; First additional draw for this accepted fragment.
83:BB71  16  16   AND #$000F
83:BB74  16  16   ASL A
83:BB75  16  16   TAY
83:BB76  16  16   LDA $3D
83:BB78  16  16   LSR A
83:BB79  16  16   LDA $C9EB,Y       ; Y is twice the next low nibble. LDA preserves carry from the counter shift. The first and third accepted velocities are negated.
83:BB7C  16  16   BCC $83:BB82      ; Counter parity determines whether to negate the horizontal word.
83:BB7E  16  16   EOR #$FFFF
83:BB81  16  16   INC A
83:BB82  16  16   STA $001A,X
83:BB85  16  16   JSL $849086       ; Second additional draw selects the vertical word.
83:BB89  16  16   AND #$000F
83:BB8C  16  16   ASL A
83:BB8D  16  16   TAY
83:BB8E  16  16   LDA $CA0B,Y       ; Y is twice a separate low nibble. Store the upward velocity before the first gravity update.
83:BB91  16  16   STA $001C,X
83:BB94  16  16   LDA $0000
83:BB97  16  16   STA $0005,X       ; Use the saved center.
83:BB9A  16  16   LDA $0002
83:BB9D  16  16   STA $0008,X
83:BBA0  16  16   SEP #$20
83:BBA2   8  16   LDA #$40
83:BBA4   8  16   STA $001E,X       ; Only the fragment receives this $40 at +$1E.
83:BBA7   8  16   STZ $001F,X
83:BBAA   8  16   DEC $3D
83:BBAC   8  16   BPL $83:BB48      ; Attempt the next fragment while the counter is nonnegative.
83:BBAE   8  16   JSL $8282D3       ; The fifth slot can still be unavailable after nine random calls.
83:BBB2   8  16   BNE $83:BBD0      ; A miss leaves the four fragments alone.
83:BBB4   8  16   INC $0000,X
83:BBB7   8  16   LDA #$22
83:BBB9   8  16   STA $000A,X       ; Install small-effect $22.
83:BBBC   8  16   STZ $000B,X       ; Use variant zero.
83:BBBF   8  16   STZ $0011,X       ; Clear the incoming attributes.
83:BBC2   8  16   REP #$20
83:BBC4  16  16   LDA $0000
83:BBC7  16  16   STA $0005,X       ; Copy the impact X word.
83:BBCA  16  16   LDA $0002
83:BBCD  16  16   STA $0008,X       ; Copy the impact Y word.
83:BBD0  16  16   PLP               ; Restore the caller flags for either exit.
```

### 83:BBD1

Normal burst return.

```asm
; Source    M   X   Instruction       Interpretation
83:BBD1  16   8   RTS               ; Return to the calling bank after status restoration.
```

### 82:BB73

Bee Blader wreck requests an effect before the second debris spray.

```asm
; Source    M   X   Instruction       Interpretation
82:BB73   8   8   JSL $8282D3       ; The allocator returns a wide X even on failure.
```

### 82:BB77

Wreck subtype $04 gates the subsequent spray on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:BB77   8  16   BNE $82:BBA4      ; A failed reservation bypasses the entire second spray.
82:BB79   8  16   INC $0000,X
82:BB7C   8  16   LDA #$22
82:BB7E   8  16   STA $000A,X       ; Write small-effect kind $22.
82:BB81   8  16   LDA #$04
82:BB83   8  16   STA $000B,X       ; Select subtype $04.
82:BB86   8  16   STZ $0011,X       ; Start with zero attributes.
82:BB89   8  16   REP #$20
82:BB8B  16  16   LDA $05
82:BB8D  16  16   STA $0005,X       ; Use the wreck X position.
82:BB90  16  16   LDA $08
82:BB92  16  16   CLC
82:BB93  16  16   ADC #$0010        ; Move the effect down 16 units.
82:BB96  16  16   STA $0008,X
82:BB99  16  16   SEP #$20
82:BB9B   8  16   LDY #$0006        ; Index width is still 16 bits. The immediate has two bytes.
82:BB9E   8  16   STY $0000
82:BBA1   8  16   JSR $BD0A         ; Only the successful path issues this debris call.
```

### 82:E6B8

Deck contact attempts a pair independently before the debris call and retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:E6B8   8   8   LDY #$00
82:E6BA   8   8   JSR $E6CD         ; First request with zero attributes.
82:E6BD   8   8   LDY #$40
82:E6BF   8   8   JSR $E6CD         ; Second request with bit 6 set even if the first failed.
82:E6C2   8   8   JSR $E6F3         ; The follow-up does not branch on either result.
82:E6C5   8   8   JML $828398       ; Clear the emitting small slot.
```

### 82:E6CD

Reserve a small slot for one member of the pair.

```asm
; Source    M   X   Instruction       Interpretation
82:E6CD   8   8   JSL $8282D3       ; Return with X wide and Y preserving the attribute value.
```

### 82:E6D1

Deck subtype $03 uses a common center and opposite bit-6 attributes.

```asm
; Source    M   X   Instruction       Interpretation
82:E6D1   8  16   BNE $82:E6F0      ; Skip writes if the allocation failed.
82:E6D3   8  16   INC $0000,X
82:E6D6   8  16   LDA #$22
82:E6D8   8  16   STA $000A,X       ; The pool selector is $22.
82:E6DB   8  16   LDA #$03
82:E6DD   8  16   STA $000B,X       ; Install variant three.
82:E6E0   8  16   TYA
82:E6E1   8  16   STA $0011,X       ; Copy the incoming Y value into attributes.
82:E6E4   8  16   REP #$20
82:E6E6  16  16   LDA $05
82:E6E8  16  16   STA $0005,X       ; Copy the emitter X word.
82:E6EB  16  16   LDA $08
82:E6ED  16  16   STA $0008,X       ; Copy the emitter Y word.
82:E6F0  16  16   SEP #$30          ; Restore narrow indexes for both paths.
82:E6F2   8   8   RTS
```

### 82:E9AB

Two independent threshold checks can request the subtype two path with distinct selector bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:E9AB   8   8   STZ $2A
82:E9AD   8   8   LDA #$20
82:E9AF   8   8   STA $29
82:E9B1   8   8   JSL $8490A0
82:E9B5   8   8   CMP #$34
82:E9B7   8   8   BCC $82:E9C3      ; Skip the first pair of calls when the comparison is below $34.
82:E9B9   8   8   LDY #$02
82:E9BB   8   8   JSR $EA27         ; Pass index two.
82:E9BE   8   8   LDY #$02
82:E9C0   8   8   JSR $EA55
82:E9C3   8   8   STZ $2A
82:E9C5   8   8   LDA #$E0
82:E9C7   8   8   STA $29
82:E9C9   8   8   JSL $8490A0
82:E9CD   8   8   CMP #$34
82:E9CF   8   8   BCC $82:E9DB      ; The second comparison can independently skip its calls.
82:E9D1   8   8   LDY #$00
82:E9D3   8   8   JSR $EA27         ; Pass index zero.
82:E9D6   8   8   LDY #$00
82:E9D8   8   8   JSR $EA55
82:E9DB   8   8   RTL
```

### 82:EA27

Preserve a table-selected attribute before allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:EA27   8   8   LDA $DA4A,Y       ; Read a byte at data-bank address $DA4A plus the incoming index.
82:EA2A   8   8   STA $0000         ; Keep the selected attribute in scratch.
82:EA2D   8   8   JSL $8282D3       ; Return with X wide.
```

### 82:EA31

On success, build subtype $02 at the emitter position.

```asm
; Source    M   X   Instruction       Interpretation
82:EA31   8  16   BNE $82:EA52      ; Failure bypasses every slot write.
82:EA33   8  16   INC $0000,X
82:EA36   8  16   LDA #$22
82:EA38   8  16   STA $000A,X       ; Install kind $22.
82:EA3B   8  16   LDA #$02
82:EA3D   8  16   STA $000B,X       ; Install variant two.
82:EA40   8  16   LDA $0000
82:EA43   8  16   STA $0011,X       ; Use the saved attribute.
82:EA46   8  16   REP #$20
82:EA48  16  16   LDA $05
82:EA4A  16  16   STA $0005,X       ; Copy the X word.
82:EA4D  16  16   LDA $08
82:EA4F  16  16   STA $0008,X       ; Copy the Y word.
82:EA52  16  16   SEP #$30          ; Both outcomes restore narrow indexes.
82:EA54   8   8   RTS
```

### 83:BB4C

Check the first-fit result with narrow accumulator and wide X.

```asm
; Source    M   X   Instruction       Interpretation
83:BB4C   8  16   BEQ $83:BB50      ; Success enters the fragment writer with M narrow and X wide.
83:BB4E   8  16   PLP               ; A failure restores status without attempting $22.
```

## Sources

- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Bosses.X1/BeeBlader.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `MegaEDXCore/Research/mmx1-armored-armadillo.json`
- `docs/bosses/encounters/X1-ArmoredArmadillo.md`
- `XSharp/Engine/Content/EnemyContentRegistry.cs`
- `tools/parity/test_x1_armadillo.py`
- `tools/parity/native_notes/x1-shared-83baca.json`
- `docs/parity/native-code/x1/x1-shared-83b4cd.md`

## Open questions

- These are four verified emitter paths. The supplied zero-count placement extract cannot exclude other dynamic producers or establish all valid variants. The identity of the $82:EA27 caller is left open.
- Script records and presentation handlers beyond the checked control flow remain outside this review. Exact per-variant durations and rendered results are unverified.
- Armored Armadillo and Bee Blader request order agrees with the cited C# code. Test first-frame ticking, the restricted resubmission window, all 31 occupied slots and same-sweep allocation on both sides of the current index before asserting parity. Engine.EmitX1SmallEffect also requires a registered and prepared actor. Availability in each encounter has not been exercised.
- The first twenty small-effect slots remain occupied in the actor-only stage 03 fixture. The new rock starts at $1BA8 on visit 360. Other room actors and earlier effect retirement can change the free slots. The two speed tables match ArmadilloFragment.BreakRock and the three host selector numbers match after native initialization. This does not establish matching palettes, culling or whole-room timing.
