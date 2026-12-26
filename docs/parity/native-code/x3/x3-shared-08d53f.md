# X3 — Stage 00 checkpoint 5, paired window channels and a moving argument origin

$08:D53F (headerless file offset $04553F). The two byte-width checkpoint callers use D zero and DBR=$06. The wrapper temporarily sets D=$1518 for a three-state service after the BG2 update. Starting with $1519 zero, visits one and two prepare and configure channels four and three. Visit three fills one pair of boundary pages. Visit four fills the other pair if scheduler parity changed and enables both records. The type zero ID $09 controller has related angle arithmetic. This service takes its anchors from the current scroll, increments its own origin only on observed X changes and has no local retirement path.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM record $1518 | +$01 | 1 | Offsets zero, two and four. The last state has no internal exit. | `08:D548`, `08:D5B5`, `08:D5D9` |
| WRAM record $1518 | +$1A | 4 | Monotonic working X modulo 65536 followed by the actual last sampled X. | `08:D5A0`, `08:D5A2`, `08:D65B`, `08:D65F`, `08:D661` |
| WRAM record $1518 | +$22 | 2 | Initial horizontal snapshot separate from both changing words. | `08:D587` |
| WRAM record $1518 | +$26 | 2 | Phase byte followed by a signed direction byte. Both are read on the initial word load but only the phase survives masking. | `08:D5D1`, `08:D5D5`, `08:D618`, `08:D631`, `08:D63B` |
| WRAM record $1518 | +$28 | 4 | Fixed initial scroll plus (400, 96), as two words. | `08:D58D`, `08:D596`, `08:D670`, `08:D675` |
| WRAM record $1518 | +$2D | 2 | Word 96. Twice its low byte sets the copy length for each edge. | `08:D59B`, `08:D6A7`, `08:D6D1` |
| WRAM record $1518 | +$2F | 1 | Delay latch, initialized zero then set to one after filling the first active pair. | `08:D555`, `08:D603`, `08:D607` |
| Low WRAM | $00B9 | 4 | BG2 X and Y words, updated by the earlier checkpoint service or the surrounding stage. | `08:D584`, `08:D58F`, `08:D658`, `08:D668` |
| Low WRAM | $00C8 | 6 | OBJ and color-window selection, color-window mode, color math, then three fixed-color components. | `08:D5A8`, `08:D5AB`, `08:D5B0`, `08:D5CE`, `08:D5EB`, `08:D5F3` |
| Low WRAM | $08E6 | 14 | Two seven-byte indirect HDMA descriptors. Mode $40, targets $28 and $29, table addresses $00:0922 and $00:0926, data bank $7F. | `08:D563`, `08:D60C`, `08:D60F` |
| Low WRAM | $0972 | 8 | Two lists of control $F0, an indirect pointer word and a zero terminator. The guarded 80-byte copy at $7E:2326 places them $50 bytes lower at $0922 and $0926. | `08:D6A2`, `08:D6CC` |
| Low WRAM | $09CB | 1 | Scheduler-pass parity selects the pair of destination pages independently on every active visit. | `08:D691`, `08:D694` |
| Data bank $06 | $7F80 | 21 | Seven slots with two payload bytes and a zero third byte. The command uses the separate long-address wrapper. | `08:D642`, `08:D649`, `08:D64C`, `08:D665`, `08:D66B`, `08:D670`, `08:D675`, `08:D67C` |
| Device bank $00 | $6800 | 512 | Two input pages addressed with byte Y after MVN. Only indices one through 192 are read on the initialized path. | `08:D6AD`, `08:D6B4`, `08:D6D7`, `08:D6DE` |
| Bank $7F | $E000 | 1024 | Left and right 256-byte pages in even and odd pairs. The CPU copies 192 pairs. Each $F0 control encodes 112 HDMA lines with per-line updates. | `08:D56D`, `08:D571`, `08:D578`, `08:D57C`, `08:D6B0`, `08:D6B7`, `08:D6DA`, `08:D6E1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:919E` | `19 96` | `00` | `00:9619` | `00:919D` | Substep four scroll. |
| `00:91A1` | `3F D5 08` | encoded | `08:D53F` | `00:91A0` | Before checking status. |
| `00:91AF` | `19 96` | `00` | `00:9619` | `00:91AE` | Substep six scroll. |
| `00:91B2` | `3F D5 08` | encoded | `08:D53F` | `00:91B1` | Before checking the wait. |
| `08:D5FB` | `13 D6` | `08` | `08:D613` | `08:D5FA` | Angle. |
| `08:D5FE` | `34 D6` | `08` | `08:D634` | `08:D5FD` | Arguments. |
| `08:D601` | `8D D6` | `08` | `08:D68D` | `08:D600` | Streams. |
| `08:D650` | `54 D6` | `08` | `08:D654` | `08:D64F` | Prepare and submit. |
| `08:D689` | `A3 26 7E` | encoded | `7E:26A3` | `08:D688` | Copied command wrapper. |
| `08:D54F` | `55 D5` | `08` | `08:D555` | `08:D54A` | Seed inactive records. |
| `08:D551` | `B8 D5` | `08` | `08:D5B8` | `08:D54A` | Set masks and prepare direction. |
| `08:D553` | `FA D5` | `08` | `08:D5FA` | `08:D54A` | Repeated updates. |
| `06:D4E6` | `22 09 00` | encoded | `00:0922` | `08:D563` | Active table address for channel 4. |
| `06:D4ED` | `26 09 00` | encoded | `00:0926` | `08:D563` | Active table address for channel 3. |
| `06:D4F2` | `00 E0` | `7F` | `7F:E000` | `08:D6A2` | Bank supplied by the indirect HDMA descriptor. |
| `06:D4F6` | `00 E1` | `7F` | `7F:E100` | `08:D6A2` | Bank supplied by the indirect HDMA descriptor. |
| `06:D4FA` | `00 E2` | `7F` | `7F:E200` | `08:D6CC` | Bank supplied by the indirect HDMA descriptor. |
| `06:D4FE` | `00 E3` | `7F` | `7F:E300` | `08:D6CC` | Bank supplied by the indirect HDMA descriptor. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:D4E3` | `0354E3` | `08:D563` | 14 | 1 | 1 | 14 | Two inactive descriptors for channels four and three. |
| `06:D4F1` | `0354F1` | `08:D6A2` | 8 | 1 | 1 | 8 | Even-pass headers and terminators. |
| `06:D4F9` | `0354F9` | `08:D6CC` | 8 | 1 | 1 | 8 | Odd-pass headers and terminators. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D53F

Fixed record in bank-zero WRAM.

```asm
; Source    M   X   Instruction       Interpretation
08:D53F   8   8   REP #$20
08:D541  16   8   PHD               ; Stack the caller’s direct page as a word.
08:D542  16   8   LDA #$1518
08:D545  16   8   TCD               ; Use $1518 regardless of caller D.
08:D546  16   8   SEP #$20
08:D548   8   8   LDX $01           ; X must be byte width. The byte is an unguarded offset, already doubled.
08:D54A   8   8   JSR ($D54F,X)     ; Program-bank word at $08:D54F + X.
08:D54D   8   8   PLD               ; Restore D and set N/Z from that word. D zero gives N clear and Z set.
08:D54E   8   8   RTL               ; M8 and X8, DBR preserved. A, X and Y depend on the state.
```

### 08:D555

State zero. Seed both buffers and capture the post-scroll origin.

```asm
; Source    M   X   Instruction       Interpretation
08:D555   8   8   STZ $2F           ; Clear the active-update delay.
08:D557   8   8   REP #$30
08:D559  16  16   PHB               ; MVN changes DBR. Save it before copying.
08:D55A  16  16   LDX #$D4E3
08:D55D  16  16   LDY #$08E6
08:D560  16  16   LDA #$000D
08:D563  16  16   MVN $06,$00       ; Move fourteen bytes from $06:D4E3 to $00:08E6. Both seven-byte records start inactive.
08:D566  16  16   PLB
08:D567  16  16   LDX #$00FE
08:D56A  16  16   LDA #$FFFF
08:D56D  16  16   STA $7FE000,X     ; Initialize the even left page to $FF.
08:D571  16  16   STA $7FE200,X     ; Initialize the odd left page to $FF.
08:D575  16  16   LDA #$0000
08:D578  16  16   STA $7FE100,X     ; Right pages start at zero.
08:D57C  16  16   STA $7FE300,X
08:D580  16  16   DEX
08:D581  16  16   DEX
08:D582  16  16   BPL $08:D56A      ; 128 word pairs per page in descending index order.
08:D584  16  16   LDA $00B9
08:D587  16  16   STA $22           ; Separate initial X snapshot. The steady path below does not read it.
08:D589  16  16   CLC
08:D58A  16  16   ADC #$0190        ; Fixed X anchor at initial BG2 X plus 400.
08:D58D  16  16   STA $28
08:D58F  16  16   LDA $00BB
08:D592  16  16   CLC
08:D593  16  16   ADC #$0060        ; Fixed Y anchor at initial BG2 Y plus 96. C/V from this sum survive the state.
08:D596  16  16   STA $2A
08:D598  16  16   LDA #$0060
08:D59B  16  16   STA $2D           ; A word store sets the later byte count input to 96.
08:D59D  16  16   LDA $00B9
08:D5A0  16  16   STA $1A           ; Working X starts at the initial scroll.
08:D5A2  16  16   STA $1C           ; Previous scroll also starts here.
08:D5A4  16  16   SEP #$30
08:D5A6   8   8   LDA #$1E
08:D5A8   8   8   STA $00CB         ; Fixed-color shadows 30, 30 and 19. The display routine supplies component bits.
08:D5AB   8   8   STA $00CC
08:D5AE   8   8   LDA #$13
08:D5B0   8   8   STA $00CD
08:D5B3   8   8   LDA #$02
08:D5B5   8   8   STA $01           ; Select state two. A low two, X=$FE and Y=$F4 after the narrowing.
08:D5B7   8   8   RTS
```

### 08:D5B8

State two. Configure the second window while disabling live records.

```asm
; Source    M   X   Instruction       Interpretation
08:D5B8   8   8   STZ $08E6
08:D5BB   8   8   STZ $08ED
08:D5BE   8   8   STZ $08F4         ; Disable channels four, three and two. The last record lies outside the earlier copy.
08:D5C1   8   8   LDA #$FF
08:D5C3   8   8   STA $2128         ; Window two left edge $FF.
08:D5C6   8   8   STZ $2129         ; Window two right edge zero.
08:D5C9   8   8   LDA $00C8
08:D5CC   8   8   ORA #$80
08:D5CE   8   8   STA $00C8         ; Set bit seven of the OBJ and color-window shadow. Other bits survive.
08:D5D1   8   8   STZ $26           ; Initial angle zero.
08:D5D3   8   8   LDA #$FF
08:D5D5   8   8   STA $27           ; Initial delta minus one.
08:D5D7   8   8   LDA #$04
08:D5D9   8   8   STA $01           ; Select state four for the next visit.
08:D5DB   8   8   LDA #$17
08:D5DD   8   8   STA $1FA9
08:D5E0   8   8   STA $1FAA
08:D5E3   8   8   STA $212E         ; Window mask for the main screen.
08:D5E6   8   8   STA $212F         ; The sub screen receives the same mask.
08:D5E9   8   8   LDA #$10
08:D5EB   8   8   STA $00C9
08:D5EE   8   8   STA $2130         ; Color-window selection and corresponding shadow.
08:D5F1   8   8   LDA #$42
08:D5F3   8   8   STA $00CA
08:D5F6   8   8   STA $2131         ; Set color math here and at $00CA. A low $42, X two and Y unchanged. C and V survive.
08:D5F9   8   8   RTS
```

### 08:D5FA

State four. Both active paths refresh the boundary data first.

```asm
; Source    M   X   Instruction       Interpretation
08:D5FA   8   8   JSR $D613         ; Advance the phase.
08:D5FD   8   8   JSR $D634         ; Prepare arguments and run the WRAM command wrapper.
08:D600   8   8   JSR $D68D         ; Select parity, stage the headers and reverse-copy both streams.
08:D603   8   8   LDA $2F
08:D605   8   8   BNE $08:D60A      ; The second and later active visits turn on the two channel records.
08:D607   8   8   INC $2F           ; The first active visit sets only the delay byte. A low zero.
08:D609   8   8   RTS
```

### 08:D60A

Subsequent active visits.

```asm
; Source    M   X   Instruction       Interpretation
08:D60A   8   8   LDA #$01
08:D60C   8   8   STA $08E6         ; Channel four drives $2128.
08:D60F   8   8   STA $08ED         ; Channel three drives $2129. A low one. The adjacent channel two remains untouched here.
08:D612   8   8   RTS
```

### 08:D613

Wrap the byte phase before the two tests.

```asm
; Source    M   X   Instruction       Interpretation
08:D613   8   8   SEP #$20
08:D615   8   8   LDA $26
08:D617   8   8   CLC
08:D618   8   8   ADC $27           ; V records the signed byte addition. The following compare supplies C.
08:D61A   8   8   AND #$FF
08:D61C   8   8   STA $26
08:D61E   8   8   LDA $26
08:D620   8   8   BPL $08:D628      ; Split at bit seven of the result.
08:D622   8   8   CMP #$A0
08:D624   8   8   BCC $08:D62C      ; For $80 through $9F negate the step. With the initialized delta the negative turning point is $9F, or minus 97.
08:D626   8   8   BRA $08:D633
```

### 08:D628

Nonnegative phase and shared reversal.

```asm
; Source    M   X   Instruction       Interpretation
08:D628   8   8   CMP #$60
08:D62A   8   8   BMI $08:D633      ; Below $60 continue. At $60 through $7F reverse.
08:D62C   8   8   LDA $27
08:D62E   8   8   EOR #$FF
08:D630   8   8   INC A             ; Two’s complement modulo 256. Do not clamp the phase.
08:D631   8   8   STA $27
08:D633   8   8   RTS               ; Uninterrupted motion visits both endpoints, with 193 updates between successive turns.
```

### 08:D634

Set up the final three argument slots.

```asm
; Source    M   X   Instruction       Interpretation
08:D634   8   8   PHP               ; Save the comparison flags for return through the copy.
08:D635   8   8   REP #$20
08:D637  16   8   SEP #$10
08:D639  16   8   LDA $26
08:D63B  16   8   AND #$00FF        ; Zero-extend the angle. The adjacent signed delta is discarded.
08:D63E  16   8   SEC
08:D63F  16   8   SBC #$0010
08:D642  16   8   STA $7F8C         ; Store angle minus 16 as a word. The next helper clears the third byte.
08:D645  16   8   CLC
08:D646  16   8   ADC #$0020
08:D649  16   8   STA $7F8F         ; Store angle plus 16. These are word operations, so $FF becomes $00EF and $010F.
08:D64C  16   8   STZ $7F92         ; Seventh argument is zero.
08:D64F  16   8   JSR $D654
08:D652  16   8   PLP               ; Recover the byte-width caller status.
```

### 08:D653

Parameter wrapper return.

```asm
; Source    M   X   Instruction       Interpretation
08:D653   8   8   RTS               ; Both widths are bytes.
```

### 08:D654

Prepare scroll and anchor words, clear high bytes and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D654  16   8   REP #$20
08:D656  16   8   SEP #$10
08:D658  16   8   LDA $00B9
08:D65B  16   8   CMP $1C
08:D65D  16   8   BEQ $08:D663      ; No observed change leaves the working X untouched.
08:D65F  16   8   STA $1C           ; Remember the actual scroll even if it decreased or wrapped.
08:D661  16   8   INC $1A           ; Add one to the working X for any difference, independent of magnitude or direction.
08:D663  16   8   LDA $1A
08:D665  16   8   STA $7F80         ; First argument is the working X.
08:D668  16   8   LDA $00BB
08:D66B  16   8   STA $7F83         ; Second argument is the live Y scroll.
08:D66E  16   8   LDA $28
08:D670  16   8   STA $7F86         ; Third and fourth arguments are the initial anchors.
08:D673  16   8   LDA $2A
08:D675  16   8   STA $7F89
08:D678  16   8   SEP #$20
08:D67A   8   8   LDX #$12
08:D67C   8   8   STZ $7F82,X       ; Zero the third byte of all seven arguments, from $7F94 down through $7F82.
08:D67F   8   8   DEX
08:D680   8   8   DEX
08:D681   8   8   DEX
08:D682   8   8   BPL $08:D67C
08:D684   8   8   LDA #$02
08:D686   8   8   LDY #$22          ; Selector $22 in Y. X has underflowed to $FD.
08:D688   8   8   JSL $7E26A3       ; The copied $7E:26A3 vector uses A low two and Y low $22. It does not submit X.
08:D68C   8   8   RTS
```

### 08:D68D

Even scheduling pass.

```asm
; Source    M   X   Instruction       Interpretation
08:D68D   8   8   PHP
08:D68E   8   8   PHB
08:D68F   8   8   REP #$30
08:D691  16  16   LDA $09CB
08:D694  16  16   BIT #$0001        ; Test only bit zero of the scheduler counter, independently of the local delay.
08:D697  16  16   BNE $08:D6C1
08:D699  16  16   LDX #$D4F1
08:D69C  16  16   LDY #$0972
08:D69F  16  16   LDA #$0007
08:D6A2  16  16   MVN $06,$00       ; Copy the two four-byte list headers from $06:D4F1 to $00:0972. DBR becomes zero.
08:D6A5  16  16   SEP #$30
08:D6A7   8   8   LDA $2D
08:D6A9   8   8   ASL A             ; Double the low count modulo 256. The initialized value gives $C0.
08:D6AA   8   8   TAY
08:D6AB   8   8   LDX #$00
08:D6AD   8   8   LDA $6800,Y       ; Read $00:68C0 down through $00:6801.
08:D6B0   8   8   STA $7FE000,X     ; Write forward from $7F:E000.
08:D6B4   8   8   LDA $6900,Y       ; The right stream uses the same descending Y in the next device page.
08:D6B7   8   8   STA $7FE100,X
08:D6BB   8   8   INX
08:D6BC   8   8   DEY
08:D6BD   8   8   BNE $08:D6AD      ; With a zero initial Y this do-while would copy 256 pairs.
08:D6BF   8   8   BRA $08:D6E9
```

### 08:D6C1

Odd pass and common return.

```asm
; Source    M   X   Instruction       Interpretation
08:D6C1  16  16   REP #$30
08:D6C3  16  16   LDX #$D4F9
08:D6C6  16  16   LDY #$0972
08:D6C9  16  16   LDA #$0007
08:D6CC  16  16   MVN $06,$00       ; Use the $06:D4F9 headers for $7F:E200 and $7F:E300.
08:D6CF  16  16   SEP #$30
08:D6D1   8   8   LDA $2D
08:D6D3   8   8   ASL A
08:D6D4   8   8   TAY
08:D6D5   8   8   LDX #$00
08:D6D7   8   8   LDA $6800,Y
08:D6DA   8   8   STA $7FE200,X     ; Left stream to the odd page.
08:D6DE   8   8   LDA $6900,Y
08:D6E1   8   8   STA $7FE300,X     ; Right stream to the odd page. The last 64 bytes of each page retain their initialization.
08:D6E5   8   8   INX
08:D6E6   8   8   DEY
08:D6E7   8   8   BNE $08:D6D7
08:D6E9   8   8   PLB               ; Restore DBR after the block move.
08:D6EA   8   8   PLP               ; Restore the phase comparison status. The normal copy finishes with B=$FF, X=$C0 and Y zero.
```

### 08:D6EB

Stream return.

```asm
; Source    M   X   Instruction       Interpretation
08:D6EB   8   8   RTS               ; The next byte begins the unrelated type one ID $19 handler.
```

### 00:919D

Checkpoint substep four.

```asm
; Source    M   X   Instruction       Interpretation
00:919D   8   8   JSR $9619         ; Stage the columns first and advance X if its divider expires.
00:91A0   8   8   JSL $08D53F       ; The fixed-record service sees any newly advanced X.
00:91A4   8   8   LDA $0060
00:91A7   8   8   BNE $00:91AD      ; The gate is tested after the window update.
00:91A9   8   8   INC $3B
00:91AB   8   8   INC $3B
00:91AD   8   8   RTS
```

### 00:91AE

Checkpoint substep six.

```asm
; Source    M   X   Instruction       Interpretation
00:91AE   8   8   JSR $9619
00:91B1   8   8   JSL $08D53F       ; Same ordering after the outer substep changes.
00:91B5   8   8   LDA $D9
00:91B7   8   8   CMP #$20          ; Compare the older wait value after both services.
00:91B9   8   8   BNE $00:91BE
00:91BB   8   8   JSR $867B
00:91BE   8   8   DEC $D9           ; Only this caller steps the wait.
00:91C0   8   8   BNE $00:91D1
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-009619.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-pool-f49b-09.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `XSharp/Engine/Demos/X3StageOpening.cs`
- `tools/parity/native_cx4_windows.py`
- `tools/parity/test_x3_cx4_windows.py`
- `docs/parity/native-cx4-windows/README.md`

## Open questions

- Regression. Run both checkpoint callers through state four with the copied command service and synthetic device inputs. Exercise the $01FF to zero wrap, verify $1518+$1A reaches $0200, and check both angle turns, buffer parity, first-update delay and guarded copy into the two live table addresses.
- X3StageOpening.ReadRemaining only recognizes stage five checkpoint zero. That clock cannot reconstruct this stage zero controller. A resume path needs the independent angle, delay, scroll snapshot and both buffers, even when the outer wait is unchanged.
- Confirm the initial $1519 value, eventual cleanup and the availability of each device result in a live scene. A nonzero $1F75 lets the display service overwrite parts of $0972..$0979 before transfer. The tests isolate that consumer with the gate clear. The command study checks 194 submissions including output and reverse staging. The first nonempty computed interval precedes the first nonempty copied interval by 11 visits at the fixed scroll. Device timing and the visible boundary remain open.
