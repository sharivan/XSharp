# X3 — Map inspection, previous point, new cursor and shared map writes

X3 USA, $03:8B1B at headerless file offset $018B1B. In phase two the viewport changes first. Five numeric records still use the preceding world point and selected map. The cursor then computes a new world point. A sample command overrides the increment or decrement and can copy all sixteen bits into the next cell on this same visit. The mutable foreground word changes before the camera-dependent refresh. The final marker writes target the Cx4 window.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E18, inspection state | +$01 | 1 | Even dispatch offset. | `03:87B1` |
| D = $1E18, inspection state | +$04 | 2 | Viewport X. | `03:8886`, `03:88A0`, `03:8C99` |
| D = $1E18, inspection state | +$07 | 2 | Viewport Y. | `03:888B`, `03:88A5`, `03:8CA6` |
| D = $1E18, inspection state | +$14 | 2 | Selected map for optional writing. | `03:8B53`, `03:8CBC`, `03:8CC0`, `03:8CC5`, `03:8CD4`, `03:8CDF` |
| D = $1E18, inspection state | +$16 | 3 | Unmasked material pointer. | `03:8B8D` |
| D = $1E18, inspection state | +$1B | 2 | Previous point X, then current X. | `03:8B62`, `03:8C9E` |
| D = $1E18, inspection state | +$1D | 2 | Previous point Y, then current Y. | `03:8B67`, `03:8CAB` |
| D = $1E18, inspection state | +$1F | 2 | Unsigned cursor X and Y. | `03:8C6A`, `03:8C8F` |
| D = $1E18, inspection state | +$21 | 2 | Last full map sample. | `03:8B7C`, `03:8B8B`, `03:8CD2` |
| D = $1E58, camera | +$05 | 2 | Primary X. | `03:887E`, `03:8889` |
| D = $1E58, camera | +$08 | 2 | Primary Y. | `03:8882`, `03:888E` |
| D = $1E58, camera | +$22 | 2 | Prior X. | `03:8880` |
| D = $1E58, camera | +$24 | 2 | Prior Y. | `03:8884` |
| Low WRAM | $0000 | 4 | Destination and number while formatting, world X/Y while writing. | `03:8B1D`, `03:8B27`, `03:8C9B`, `03:8CA8` |
| Low WRAM | $0008 | 2 | Map word supplied to the patch routine. | `03:8CE1`, `03:8CE6` |
| Low WRAM | $00A5 | 1 | Inline cursor. | `03:8BA1`, `03:8C06` |
| Low WRAM | $00AD | 1 | Advance. | `03:88B5` |
| Low WRAM | $00AF | 1 | Marker direction and step. | `03:8C3D`, `03:8C49`, `03:8C6C` |
| Low WRAM | $00B2 | 1 | Increment, decrement and copy. | `03:8CAF`, `03:8CC9` |
| Low WRAM | $00B3 | 1 | Commit control. | `03:8CD8` |
| Low WRAM | $00B5 | 4 | Scroll X/Y. | `03:88A2`, `03:88A7` |
| Low WRAM | $00BD | 4 | Fine offsets. | `03:88AA`, `03:88AD` |
| DBR $06 | $61FC | 4 | Wrapped X−4, Y−4, $80 and $30. The two constants are written first. | `03:8D00`, `03:8D08`, `03:8CF3`, `03:8CF8` |
| DBR $06 | $621F | 1 | Final marker-side store. | `03:8D0B` |
| WRAM $7E | $2800 + X | 2 | Scene-indexed live foreground word. | `03:8B75` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:87DD` | `74 88` | `03` | `03:8874` | `03:87B3` | Offset $02. Viewport, point and cursor. |
| `03:8875` | `A8 8A` | `03` | `03:8AA8` | `03:8874` | Adjust the viewport, returning with M16/X8. |
| `03:8891` | `68 D7 00` | encoded | `00:D768` | `03:8890` | Secondary camera update. |
| `03:8895` | `6C D7 00` | encoded | `00:D76C` | `03:8894` | Primary seam producer. |
| `03:889C` | `1B 8B` | `03` | `03:8B1B` | `03:889B` | Publish five values before cursor motion. |
| `03:88B3` | `38 8C` | `03` | `03:8C38` | `03:88B2` | Update the cursor, selection and possible map change. |
| `03:8B30` | `A1 8B` | `03` | `03:8BA1` | `03:8B2F` | Record at $084A. |
| `03:8B47` | `A1 8B` | `03` | `03:8BA1` | `03:8B46` | Record at $086A. |
| `03:8B5E` | `A1 8B` | `03` | `03:8BA1` | `03:8B5D` | Record at $088F. |
| `03:8B72` | `1B BF 04` | encoded | `04:BF1B` | `03:8B71` | Foreground scene and cell displacement through $7E:E800. |
| `03:8B87` | `A1 8B` | `03` | `03:8BA1` | `03:8B86` | Record at $0857. |
| `03:8B9E` | `A1 8B` | `03` | `03:8BA1` | `03:8B9D` | Record at $0877. |
| `03:8CEA` | `C0 BE 04` | encoded | `04:BEC0` | `03:8CE9` | Commit the word through the current scene grid. |
| `03:8CEE` | `6C BB 00` | encoded | `00:BB6C` | `03:8CED` | Check visibility and append two refresh records if admitted. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A619` | `032619` | `03:8BC2` | 16 | 1 | 1 | 16 | DBR $06. Four shifts or the low-nibble mask constrain Y8 to 0..15. |
| `06:A619` | `032619` | `03:8BD3` | 16 | 1 | 1 | 16 | DBR $06. Four shifts or the low-nibble mask constrain Y8 to 0..15. |
| `06:A619` | `032619` | `03:8BE6` | 16 | 1 | 1 | 16 | DBR $06. Four shifts or the low-nibble mask constrain Y8 to 0..15. |
| `06:A619` | `032619` | `03:8BF7` | 16 | 1 | 1 | 16 | DBR $06. Four shifts or the low-nibble mask constrain Y8 to 0..15. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:87B1

One signaled update with D at $1E18, DBR $06, M8/X8 and binary mode. The camera study x3-shared-00b87b identifies the same phase-two entry.

```asm
; Source    M   X   Instruction       Interpretation
03:87B1   8   8   LDX $01           ; Even byte offset.
03:87B3   8   8   JSR ($87DB,X)     ; Short call through program bank $03. No bounds check.
```

### 03:8874

The movement details at $03:8AA8 are in x3-shared-00b87b. The direction byte at $00A9 chooses Y before X, the step is two or eight and simultaneous opposites favor subtraction.

```asm
; Source    M   X   Instruction       Interpretation
03:8874   8   8   JSR $8AA8         ; Adjust the viewport, returning with M16/X8.
```

### 03:8877

Copy the adjusted viewport into the primary camera record before the inspector reads its previous point.

```asm
; Source    M   X   Instruction       Interpretation
03:8877  16   8   REP #$20
03:8879  16   8   PHD               ; Save D = $1E18.
03:887A  16   8   LDA #$1E58
03:887D  16   8   TCD               ; Use D = $1E58 for both bridges.
03:887E  16   8   LDA $05
03:8880  16   8   STA $22           ; Previous X.
03:8882  16   8   LDA $08
03:8884  16   8   STA $24           ; Previous Y.
03:8886  16   8   LDA $1E1C
03:8889  16   8   STA $05           ; Current X.
03:888B  16   8   LDA $1E1F
03:888E  16   8   STA $08           ; Current Y.
03:8890  16   8   JSL $00D768       ; Secondary camera update.
03:8894  16   8   JSL $00D76C       ; Primary seam producer.
03:8898  16   8   PLD               ; Back to inspection D.
03:8899  16   8   SEP #$30
03:889B   8   8   JSR $8B1B         ; Publish five values before cursor motion.
03:889E   8   8   REP #$20
03:88A0  16   8   LDA $04
03:88A2  16   8   STA $00B5         ; X scroll shadow.
03:88A5  16   8   LDA $07
03:88A7  16   8   STA $00B7         ; Y scroll shadow.
03:88AA  16   8   STZ $00BD         ; Clear both fine scroll words.
03:88AD  16   8   STZ $00BF
03:88B0  16   8   SEP #$30
03:88B2   8   8   JSR $8C38         ; Update the cursor, selection and possible map change.
03:88B5   8   8   LDA $00AD
03:88B8   8   8   AND #$40          ; Only bit 6 advances.
03:88BA   8   8   BEQ $03:88C0
03:88BC   8   8   LDA #$04
03:88BE   8   8   STA $01           ; Select row setup for the next signaled update.
03:88C0   8   8   RTS
```

### 03:8B1B

Read the prior point. The entry code resets the selected and sampled IDs but leaves +$1B/1D untouched, so the first displayed coordinates are input-dependent.

```asm
; Source    M   X   Instruction       Interpretation
03:8B1B   8   8   LDA #$4A
03:8B1D   8   8   STA $0000
03:8B20   8   8   LDA #$08
03:8B22   8   8   STA $0001
03:8B25   8   8   LDA $1B           ; World X low and high.
03:8B27   8   8   STA $0002
03:8B2A   8   8   LDA $1C
03:8B2C   8   8   STA $0003
03:8B2F   8   8   JSR $8BA1         ; Record at $084A.
03:8B32   8   8   LDA #$6A
03:8B34   8   8   STA $0000
03:8B37   8   8   LDA #$08
03:8B39   8   8   STA $0001
03:8B3C   8   8   LDA $1D           ; World Y low and high.
03:8B3E   8   8   STA $0002
03:8B41   8   8   LDA $1E
03:8B43   8   8   STA $0003
03:8B46   8   8   JSR $8BA1         ; Record at $086A.
03:8B49   8   8   LDA #$8F
03:8B4B   8   8   STA $0000
03:8B4E   8   8   LDA #$08
03:8B50   8   8   STA $0001
03:8B53   8   8   LDA $14           ; Selected map before this visit's buttons.
03:8B55   8   8   STA $0002
03:8B58   8   8   LDA $15
03:8B5A   8   8   STA $0003
03:8B5D   8   8   JSR $8BA1         ; Record at $088F.
03:8B60   8   8   REP #$30
03:8B62  16  16   LDA $1B
03:8B64  16  16   STA $0000         ; Place X and Y in absolute $0000 and $0002.
03:8B67  16  16   LDA $1D
03:8B69  16  16   STA $0002
03:8B6C  16  16   PHD
03:8B6D  16  16   LDA #$0000
03:8B70  16  16   TCD               ; D = 0, M16/X16 for the address resolver.
03:8B71  16  16   JSL $04BF1B       ; Foreground scene and cell displacement through $7E:E800.
03:8B75  16  16   LDA $7E2800,X     ; Read live map word at that byte offset.
03:8B79  16  16   STA $02           ; Stage this word for the display.
03:8B7B  16  16   PLD               ; Restore mode D.
03:8B7C  16  16   STA $21           ; Remember this sample for the optional pickup.
03:8B7E  16  16   LDA #$0857
03:8B81  16  16   STA $0000
03:8B84  16  16   SEP #$30
03:8B86   8   8   JSR $8BA1         ; Record at $0857.
03:8B89   8   8   REP #$10
03:8B8B   8  16   LDY $21           ; Use all 16 bits as an index.
03:8B8D   8  16   LDA [$16],Y       ; Read a single unmasked material byte.
03:8B8F   8  16   STA $0002
03:8B92   8  16   STZ $0003         ; Present it with two leading zeroes.
03:8B95   8  16   LDX #$0877
03:8B98   8  16   STX $0000
03:8B9B   8  16   SEP #$10
03:8B9D   8   8   JSR $8BA1         ; Record at $0877.
03:8BA0   8   8   RTS
```

### 03:8BA1

Each record uses an eight-bit base X plus fixed absolute displacements. The payload has four uppercase digits with attribute $28, high nibble first.

```asm
; Source    M   X   Instruction       Interpretation
03:8BA1   8   8   LDX $00A5         ; Existing end offset.
03:8BA4   8   8   LDA #$80
03:8BA6   8   8   STA $0600,X       ; Control $80.
03:8BA9   8   8   LDA $0000
03:8BAC   8   8   STA $0601,X       ; Destination low and high.
03:8BAF   8   8   LDA $0001
03:8BB2   8   8   STA $0602,X
03:8BB5   8   8   LDA #$08
03:8BB7   8   8   STA $0603,X       ; Eight payload bytes.
03:8BBA   8   8   LDA $0003
03:8BBD   8   8   LSR A
03:8BBE   8   8   LSR A
03:8BBF   8   8   LSR A
03:8BC0   8   8   LSR A
03:8BC1   8   8   TAY
03:8BC2   8   8   LDA $A619,Y       ; Bits 15..12.
03:8BC5   8   8   STA $0604,X
03:8BC8   8   8   LDA #$28
03:8BCA   8   8   STA $0605,X
03:8BCD   8   8   LDA $0003
03:8BD0   8   8   AND #$0F
03:8BD2   8   8   TAY
03:8BD3   8   8   LDA $A619,Y       ; Bits 11..8.
03:8BD6   8   8   STA $0606,X
03:8BD9   8   8   LDA #$28
03:8BDB   8   8   STA $0607,X
03:8BDE   8   8   LDA $0002
03:8BE1   8   8   LSR A
03:8BE2   8   8   LSR A
03:8BE3   8   8   LSR A
03:8BE4   8   8   LSR A
03:8BE5   8   8   TAY
03:8BE6   8   8   LDA $A619,Y       ; Bits 7..4.
03:8BE9   8   8   STA $0608,X
03:8BEC   8   8   LDA #$28
03:8BEE   8   8   STA $0609,X
03:8BF1   8   8   LDA $0002
03:8BF4   8   8   AND #$0F
03:8BF6   8   8   TAY
03:8BF7   8   8   LDA $A619,Y       ; Bits 3..0.
03:8BFA   8   8   STA $060A,X
03:8BFD   8   8   LDA #$28
03:8BFF   8   8   STA $060B,X
03:8C02   8   8   TXA
03:8C03   8   8   CLC
03:8C04   8   8   ADC #$0C          ; Advance by twelve.
03:8C06   8   8   STA $00A5         ; Only the published cursor wraps at 256.
03:8C09   8   8   RTS
```

### 03:8C38

Separate movement byte for the on-screen marker. Both coordinates are unsigned bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:8C38   8   8   LDA #$02
03:8C3A   8   8   STA $0000         ; Ordinary step two.
03:8C3D   8   8   LDA $00AF
03:8C40   8   8   BIT #$80          ; Bit seven selects eight.
03:8C42   8   8   BEQ $03:8C49
03:8C44   8   8   LDA #$08
03:8C46   8   8   STA $0000
03:8C49   8   8   LDA $00AF
03:8C4C   8   8   BIT #$03          ; Horizontal movement bits.
03:8C4E   8   8   BEQ $03:8C6F
03:8C50   8   8   BIT #$02          ; Left wins a tie.
03:8C52   8   8   BEQ $03:8C60
03:8C54   8   8   LDA $1F
03:8C56   8   8   SEC
03:8C57   8   8   SBC $0000
03:8C5A   8   8   BCS $03:8C6A      ; If no borrow, keep the difference.
03:8C5C   8   8   LDA #$00          ; Otherwise clamp to zero.
03:8C5E   8   8   BRA $03:8C6A
```

### 03:8C60

Right then vertical selection.

```asm
; Source    M   X   Instruction       Interpretation
03:8C60   8   8   LDA $1F
03:8C62   8   8   CLC
03:8C63   8   8   ADC $0000
03:8C66   8   8   BCC $03:8C6A      ; No carry permits addition.
03:8C68   8   8   LDA #$FF          ; Otherwise clamp at 255.
03:8C6A   8   8   STA $1F           ; Publish X.
03:8C6C   8   8   LDA $00AF
03:8C6F   8   8   BIT #$0C
03:8C71   8   8   BEQ $03:8C91
03:8C73   8   8   BIT #$08          ; Up wins a vertical tie.
03:8C75   8   8   BEQ $03:8C83
03:8C77   8   8   LDA $20
03:8C79   8   8   SEC
03:8C7A   8   8   SBC $0000
03:8C7D   8   8   BCS $03:8C8F      ; No borrow.
03:8C7F   8   8   LDA #$00          ; Clamp up at zero.
03:8C81   8   8   BRA $03:8C8F
```

### 03:8C83

The cursor's nominal vertical range ends at 223. Either axis adds to a 16-bit viewport origin with wrap.

```asm
; Source    M   X   Instruction       Interpretation
03:8C83   8   8   LDA $20
03:8C85   8   8   CLC
03:8C86   8   8   ADC $0000
03:8C89   8   8   CMP #$E0          ; Compare the updated byte with 224.
03:8C8B   8   8   BCC $03:8C8F
03:8C8D   8   8   LDA #$DF          ; Clamp down at 223.
03:8C8F   8   8   STA $20           ; Publish Y.
03:8C91   8   8   REP #$20
03:8C93  16   8   LDA $1F
03:8C95  16   8   AND #$00FF        ; Zero-extend X.
03:8C98  16   8   CLC
03:8C99  16   8   ADC $04
03:8C9B  16   8   STA $0000         ; Absolute scratch for refresh.
03:8C9E  16   8   STA $1B           ; World X for the next point phase.
03:8CA0  16   8   LDA $20
03:8CA2  16   8   AND #$00FF        ; Zero-extend Y.
03:8CA5  16   8   CLC
03:8CA6  16   8   ADC $07
03:8CA8  16   8   STA $0002
03:8CAB  16   8   STA $1D           ; World Y for the next point phase.
03:8CAD  16   8   SEP #$20
03:8CAF   8   8   LDA $00B2
03:8CB2   8   8   BIT #$30          ; No change if both bits clear.
03:8CB4   8   8   BEQ $03:8CC9
03:8CB6   8   8   BIT #$20          ; Bit five takes precedence over bit four.
03:8CB8   8   8   REP #$20
03:8CBA  16   8   BEQ $03:8CC0      ; REP leaves the BIT zero result available.
03:8CBC  16   8   INC $14           ; Increase the selected word.
03:8CBE  16   8   BRA $03:8CC2
```

### 03:8CC0

After arithmetic clear the top three bits. The later copy input can override that limit. Only test writes to the probe's transient foreground.

```asm
; Source    M   X   Instruction       Interpretation
03:8CC0  16   8   DEC $14           ; Decrease instead.
03:8CC2  16   8   LDA #$E000
03:8CC5  16   8   TRB $14           ; Apply the thirteen-bit limit after either arithmetic command.
03:8CC7  16   8   SEP #$20
03:8CC9   8   8   LDA $00B2
03:8CCC   8   8   BIT #$80          ; Bit seven requests the old sample.
03:8CCE   8   8   BEQ $03:8CD8
03:8CD0   8   8   REP #$20
03:8CD2  16   8   LDA $21
03:8CD4  16   8   STA $14           ; Copy all 16 bits without a second mask.
03:8CD6  16   8   SEP #$20
03:8CD8   8   8   LDA $00B3
03:8CDB   8   8   AND #$40          ; Separate write command.
03:8CDD   8   8   BEQ $03:8CF1
03:8CDF   8   8   LDA $14
03:8CE1   8   8   STA $0008         ; Split the selected map into $0008/9.
03:8CE4   8   8   LDA $15
03:8CE6   8   8   STA $0009
03:8CE9   8   8   JSL $04BEC0       ; Commit the word through the current scene grid.
03:8CED   8   8   JSL $00BB6C       ; Check visibility and append two refresh records if admitted.
03:8CF1   8   8   LDA #$80
03:8CF3   8   8   STA $61FE         ; Start marker metadata.
03:8CF6   8   8   LDA #$30
03:8CF8   8   8   STA $61FF         ; Second constant byte.
03:8CFB   8   8   LDA $1F
03:8CFD   8   8   SEC
03:8CFE   8   8   SBC #$04          ; Subtract four from X with byte wrap.
03:8D00   8   8   STA $61FC
03:8D03   8   8   LDA $20
03:8D05   8   8   SEC
03:8D06   8   8   SBC #$04          ; Likewise for Y.
03:8D08   8   8   STA $61FD
03:8D0B   8   8   STZ $621F         ; Clear the associated byte. No device interpretation inferred.
03:8D0E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00b87b.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-service-01e317.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/Map.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/native-code/x1/x1-shared-848705.md`
- `tools/parity/test_x3_map_inspector.py`

## Open questions

- Regression case. Load stage two with viewport (704,560). One point visit computes (832,672) after displaying the old coordinates. The next sees $00B4 and $8C. Increment and copy together choose the sampled $00B4. Move the cursor right by eight, increment and write. $7E:3148 becomes $00B5 before refresh. The next read at (840,672) shows $008B as the material.
- The alias test sets two grid entries to scene three. A write at X = 8192 wraps to the first grid entry and changes the map seen at X = 256, but the refresh rejects the offscreen position. x3-service-01e317 shows that the refresh tail accesses $00A6 through the map descriptor bank. All 17 tested rows use low-memory mirrors. Substituting a synthetic descriptor in bank $7F moves the cursor write to $7F:00A6, leaving the low cursor unchanged.
- X1 x1-shared-848705 uses $7E:2000 and stores the marker at $08FC..08FF and $091F. X3 addresses $7E:2800 and the Cx4 window instead. Only the CPU stores were observed. Device-side marker handling remains open.
- Layout.GetMapFrom and GetMapAtCell reject coordinates outside the live dimensions. SetMap uses the scene at the requested cell. Compare alias propagation for repeated native scenes separately from level-editor updates. No production call or managed equivalent of the inspection command has been established.
