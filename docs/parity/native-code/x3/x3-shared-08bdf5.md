# X3 — Snow Rider ice holds its terminal pose while escape and attachment continue

$08:BDF5 (headerless file offset $043DF5). Rear projectile $01 advances assembly $21 selector two until the first negative marker. Subsequent updates still follow the player and sample input. The same review verifies the mounted producer at $07:DFD4 (file $03DFD4) against the two physical foreground layouts for Blizzard Buffalo. The ordinary enemy sweep reaches the previously documented upper-cell stop on movement 45 for marker 91 with a fixed camera and synthetic admission. D is the projectile at $1318+$40*n or mounted owner at $0D18+$40*n. DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile D | +$34 | 1 | One-way completion latch for the capture animation. | `08:BD68`, `08:BDF5`, `08:BE01` |
| Projectile D | +$35 | 2 | Alternative Y offset zero or eight. | `08:BD8C`, `08:BD93`, `08:BDA2` |
| Projectile D | +$38 | 1 | Count of nonempty input samples. | `08:BD66`, `08:BE5F`, `08:BE65`, `08:BE6F` |
| Projectile D | +$3A | 1 | Visits remaining in the current window. | `08:BD64`, `08:BE61`, `08:BE6D` |
| Projectile D | +$3C | 2 | Unchecked shooter pointer. Low bit of its +$3B is toggled. | `08:BE06`, `08:BE08`, `08:BE0D` |
| Projectile D | +$0F | 1 | Negative marker on the frame-six record. | `08:BDF9`, `08:BDFD`, `08:BDFF` |
| Mounted enemy D | +$29 | 2 | Signed X and Y probe offsets. | `07:E192`, `07:E196`, `07:E1A0` |
| Mounted enemy D | +$35 | 1 | Stop timer tested as a signed result after decrement. | `07:DFF2`, `07:DFFA`, `07:DFFC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:BD19` | `1F BD` | `08` | `08:BD1F` | `08:BD15` | Free motion. |
| `08:BD1B` | `75 BD` | `08` | `08:BD75` | `08:BD15` | Hold. |
| `08:BD1D` | `BC BD` | `08` | `08:BDBC` | `08:BD15` | Three pieces. |
| `08:BD5C` | `04 BE` | `08` | `08:BE04` | `08:BD5B` | Initial toggle. |
| `08:BD5F` | `CA D1 04` | encoded | `04:D1CA` | `08:BD5E` | Request capture. |
| `08:BD71` | `67 B9 04` | encoded | `04:B967` | `08:BD70` | Start ice sequence. |
| `08:BDA9` | `F5 BD` | `08` | `08:BDF5` | `08:BDA8` | Advance presentation. |
| `08:BDAC` | `57 BE` | `08` | `08:BE57` | `08:BDAB` | Count inputs. |
| `08:BDB1` | `EF D1 04` | encoded | `04:D1EF` | `08:BDB0` | Request release. |
| `08:BDB5` | `04 BE` | `08` | `08:BE04` | `08:BDB4` | Final toggle. |
| `08:BDFA` | `4A B9 04` | encoded | `04:B94A` | `08:BDF9` | Advance current sequence. |
| `08:BDCB` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDCA` | First fragment. |
| `08:BDD1` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDD0` | Second fragment. |
| `08:BDD7` | `C0 D9 02` | encoded | `02:D9C0` | `08:BDD6` | Third fragment. |
| `07:DFD5` | `F3 D7 02` | encoded | `02:D7F3` | `07:DFD4` | Horizontal integration. |
| `07:DFD9` | `0A E1` | `07` | `07:E10A` | `07:DFD8` | Rear fire. |
| `07:DFDC` | `68 E1` | `07` | `07:E168` | `07:DFDB` | Trail timer. |
| `07:DFE1` | `92 E1` | `07` | `07:E192` | `07:DFE0` | Upper probe. |
| `07:DFE8` | `92 E1` | `07` | `07:E192` | `07:DFE7` | Lower probe. |
| `07:DFF8` | `0A E1` | `07` | `07:E10A` | `07:DFF7` | Stationary fire. |
| `07:E1A3` | `4F BE 04` | encoded | `04:BE4F` | `07:E1A2` | Map resolver. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:BD13

Projectile dispatch after the bounds service.

```asm
; Source    M   X   Instruction       Interpretation
08:BD13   8   8   LDX $02
08:BD15   8   8   JSR ($BD19,X)     ; The raw even phase selects free motion, capture or shatter.
08:BD18   8   8   RTS
```

### 08:BD5B

After a successful rear contact.

```asm
; Source    M   X   Instruction       Interpretation
08:BD5B   8   8   JSR $BE04         ; Toggle owner byte +$3B before requesting the hold.
08:BD5E   8   8   JSL $04D1CA
08:BD62   8   8   LDA #$1E
08:BD64   8   8   STA $3A           ; Initialize 30 calls, zero accepted inputs and zero animation latch.
08:BD66   8   8   STZ $38
08:BD68   8   8   STZ $34
08:BD6A   8   8   LDA #$02
08:BD6C   8   8   STA $02
08:BD6E   8   8   LDA #$02
08:BD70   8   8   JSL $04B967       ; Selector two of assembly $21 starts at $3F:91AE with duration two, no marker and frame three.
08:BD74   8   8   RTS
```

### 08:BD75

Hold preconditions.

```asm
; Source    M   X   Instruction       Interpretation
08:BD75   8   8   SEP #$20
08:BD77   8   8   LDA $09DA
08:BD7A   8   8   CMP #$1E
08:BD7C   8   8   BNE $08:BDB4      ; A changed player action jumps directly to the owner toggle.
08:BD7E   8   8   LDA $0A14
08:BD81   8   8   AND #$01
08:BD83   8   8   BNE $08:BDB0      ; Status bit zero still calls the release helper first.
08:BD85   8   8   LDA $0A8E
08:BD88   8   8   REP #$20
08:BD8A  16   8   BNE $08:BD90      ; REP leaves Z from the byte read of $0A8E. Zero selects an adjustment of zero.
08:BD8C  16   8   STZ $35
08:BD8E  16   8   BRA $08:BD95
```

### 08:BD90

Alternative vertical adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:BD90  16   8   LDA #$0008        ; Nonzero $0A8E adds eight pixels.
08:BD93  16   8   STA $35
08:BD95  16   8   LDA $09DD
```

### 08:BD98

Write the anchor before the two independent services.

```asm
; Source    M   X   Instruction       Interpretation
08:BD98  16   8   STA $05           ; Player integer X only. The projectile and player fractions are unrelated.
08:BD9A  16   8   LDA $09E0
08:BD9D  16   8   SEC
08:BD9E  16   8   SBC #$0001
08:BDA1  16   8   CLC
08:BDA2  16   8   ADC $35
08:BDA4  16   8   STA $08           ; Player integer Y minus one plus the adjustment.
08:BDA6  16   8   SEP #$20
08:BDA8   8   8   JSR $BDF5         ; Only the presentation can latch off.
08:BDAB   8   8   JSR $BE57         ; The input service runs every eligible visit, including the marker visit and the release visit.
08:BDAE   8   8   BCC $08:BDBB
08:BDB0   8   8   JSL $04D1EF
08:BDB4   8   8   JSR $BE04         ; Raw pointer toggle precedes a change to offset four. Shattering waits for another dispatch.
08:BDB7   8   8   LDA #$04
08:BDB9   8   8   STA $02
08:BDBB   8   8   RTS
```

### 08:BDF5

Presentation gate.

```asm
; Source    M   X   Instruction       Interpretation
08:BDF5   8   8   LDA $34
08:BDF7   8   8   BNE $08:BE03      ; Any nonzero byte bypasses all animation work. N/Z then describe the existing latch.
08:BDF9   8   8   JSL $04B94A       ; Advance once. This service preserves P and DBR. Its sequence reads three bytes per record.
08:BDFD   8   8   LDA $0F           ; Read the new marker on this same visit.
08:BDFF   8   8   BPL $08:BE03      ; A nonnegative marker leaves +$34 clear.
08:BE01   8   8   INC $34           ; The first negative marker changes zero to one, leaving N/Z clear. The current duration of five is never consumed on this branch.
08:BE03   8   8   RTS               ; C/V and both widths preserved, A and indexes are scratch on the advance path. D and DBR unchanged.
```

### 08:BE04

Raw owner handshake.

```asm
; Source    M   X   Instruction       Interpretation
08:BE04   8   8   REP #$10
08:BE06   8  16   LDX $3C           ; Use the word copied by $07:E162. No current selector or generation check.
08:BE08   8  16   LDA $003B,X
08:BE0B   8  16   EOR #$01          ; Toggle only the low bit of owner +$3B.
08:BE0D   8  16   STA $003B,X
08:BE10   8  16   SEP #$10
08:BE12   8   8   RTS
```

### 08:BE57

Independent escape window.

```asm
; Source    M   X   Instruction       Interpretation
08:BE57   8   8   LDA $00AC
08:BE5A   8   8   ORA $00AD         ; Zero or one accepted event from the two input bytes, even when both are nonzero.
08:BE5D   8   8   BEQ $08:BE61
08:BE5F   8   8   INC $38
08:BE61   8   8   DEC $3A           ; Count this visit before decrementing the timer.
08:BE63   8   8   BNE $08:BE71
08:BE65   8   8   LDA $38
08:BE67   8   8   CMP #$08
08:BE69   8   8   BPL $08:BE73      ; BPL examines the sign of the difference from eight. In an ordinary 30-call interval, eight or more presses release.
08:BE6B   8   8   LDA #$1E
08:BE6D   8   8   STA $3A
08:BE6F   8   8   STZ $38           ; Failure restores the full interval and clears the count, leaving the animation latch set.
08:BE71   8   8   CLC
08:BE72   8   8   RTS
```

### 08:BE73

Successful interval.

```asm
; Source    M   X   Instruction       Interpretation
08:BE73   8   8   SEC               ; Carry tells the caller to request release.
08:BE74   8   8   RTS
```

### 08:BDBC

Later shatter visit.

```asm
; Source    M   X   Instruction       Interpretation
08:BDBC   8   8   SEP #$20
08:BDBE   8   8   LDA #$02
08:BDC0   8   8   STA $0000
08:BDC3   8   8   LDA #$2B
08:BDC5   8   8   STA $0001
08:BDC8   8   8   LDA #$03
08:BDCA   8   8   JSL $02D9C0       ; Three attempts with selector three, even when early reservations fail.
08:BDCE   8   8   LDA #$03
08:BDD0   8   8   JSL $02D9C0
08:BDD4   8   8   LDA #$03
08:BDD6   8   8   JSL $02D9C0
08:BDDA   8   8   LDA #$04
08:BDDC   8   8   STA $01           ; Queue primary state four. The following dispatch enters $08:BD09 to clear the projectile.
08:BDDE   8   8   RTS
```

### 07:DFD4

Mounted owner before any rear projectile can be created.

```asm
; Source    M   X   Instruction       Interpretation
07:DFD4   8   8   JSL $02D7F3       ; Apply 8.8 speed to X before testing either material.
07:DFD8   8   8   JSR $E10A         ; The independent firing and trail intervals have defaults 48 and 16.
07:DFDB   8   8   JSR $E168
07:DFDE   8   8   LDA #$0A
07:DFE0   8   8   JSR $E192
07:DFE3   8   8   BNE $07:DFEC      ; A nonzero low two-bit mask at upper Y+10 skips the lower read and stops immediately.
07:DFE5   8   8   LDA #$12
07:DFE7   8   8   JSR $E192
07:DFEA   8   8   BNE $07:DFF4      ; Only clear upper and nonzero lower permit continued travel.
07:DFEC   8   8   LDA #$02
07:DFEE   8   8   STA $02
07:DFF0   8   8   LDA #$80
07:DFF2   8   8   STA $35           ; Start at $80. The next active visit decrements to $7F.
07:DFF4   8   8   RTS
```

### 07:DFF5

Stop without motion.

```asm
; Source    M   X   Instruction       Interpretation
07:DFF5   8   8   SEP #$20
07:DFF7   8   8   JSR $E10A         ; Keep counting toward shots while the trail timer is frozen.
07:DFFA   8   8   DEC $35
07:DFFC   8   8   BPL $07:E018      ; BPL holds for 128 visits. On the 129th visit $00 wraps to $FF and the phase changes.
07:DFFE   8   8   REP #$20
07:E000  16   8   LDA $38
07:E002  16   8   EOR #$FFFF
07:E005  16   8   INC A
07:E006  16   8   STA $38
07:E008  16   8   STZ $1A           ; Clear speed before entering acceleration, then toggle facing and its saved copy.
07:E00A  16   8   SEP #$20
07:E00C   8   8   LDA $11
07:E00E   8   8   EOR #$40
07:E010   8   8   STA $11
07:E012   8   8   STA $10
07:E014   8   8   LDA #$04
07:E016   8   8   STA $02
07:E018   8   8   RTS
```

### 07:E192

Offset and mask.

```asm
; Source    M   X   Instruction       Interpretation
07:E192   8   8   STA $2A
07:E194   8   8   LDA #$E0          ; Default is -32 pixels. Facing bit six selects +16 instead.
07:E196   8   8   STA $29
07:E198   8   8   LDA $11
07:E19A   8   8   BIT #$40
07:E19C   8   8   BEQ $07:E1A2
07:E19E   8   8   LDA #$10
07:E1A0   8   8   STA $29
07:E1A2   8   8   JSL $04BE4F       ; The shared probe resolves the actual scene, map and material.
07:E1A6   8   8   BIT #$03          ; Test the low two bits only. $3B supplies a hit and $04 misses.
07:E1A8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-snow-rider.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `XSharp.Enemies.X3/Enemies/Functional/SnowRider.cs`
- `XSharp.Tests/X3SnowRiderReviewTests.cs`
- `tools/parity/native_layouts.py`
- `tools/parity/native_placements.py`
- `docs/parity/native-layouts/x3.md`

## Open questions

- Regression. After selector initialization, frames four, five and six begin on hold visits 2, 5 and 9. The counter remains five at $3F:91B7. Seven input samples restart the window. An eighth on visit 30 releases. Verify following, raw owner replacement, interruption and delayed shatter separately.
- SnowRiderPellet.AdvanceIce reproduces the held frame and timing for an ordinary anchor. It follows Y minus one without the native $0A8E adjustment. The nonzero byte is injected here. Verify that a qualifying held player can also have that byte set before changing the engine.
- The mounted test expands rows 2 and 14 with $00:BD90. Place event $3C:D7BC at (5168,910), player X 4992 and camera (4992,800). Movement 44 reads $00 then $BB at X 5026. Movement 45 stops at X 5055.5 with upper point (5023,920), scene 29, block 684, map 174 and material $14:D8AE=$3B. This tests two real foregrounds under conditional admission and fixed camera.
- SnowRider.UpdateController accepts either supported cell. For the first vector in X3SnowRiderChecksBothForwardCellsAfterMoving the native positions in snow_rider_upper_steps remain X=102.5 for the first four calls, while the host test requires X=105 on call two. The shot clock continues while waiting. Replay the actual placement to establish how frequently this affects fire and capture.
