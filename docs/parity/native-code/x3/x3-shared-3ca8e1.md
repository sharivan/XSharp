# X3 — Hell Crusher consumes the launch marker even when all eight projectile records are occupied

$3C:A8E1 (headerless file offset $1E28E1). The loaded-room cases separate a failed projectile request from a successful drill that later cannot acquire a link. In the first horizontal or vertical attack, freeing a slot immediately after a refused launch produced neither a retry nor a normal return during 640 visits. If only the second, raised horizontal launch fails, the vertical drill and tracks still carry the body through the cycle. The arm remains extended. DBR=$06, binary mode and eight-bit A and indexes apply at both call sites. D=$0D58 for the arm with Y=0 or $0D18 for the body with Y=1 in these fixtures.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile slot | +$00 | 2 | Allocation requires both bytes zero. The projectile dispatcher reads only the first byte. | `02:D8E3`, `00:DC61`, `3C:A8E9` |
| Projectile slot | +$28 | 1 | Seed written only on a successful scan. | `02:D8FC` |
| Arm or body | +$0F | 1 | Marker. The launch row has duration one and marker one on both axes. | `3C:A45D`, `3C:A2EE`, `04:B9A4` |
| Arm or body | +$13 | 3 | Duration byte and current script row pointer. | `04:B94E`, `04:B958`, `04:B998`, `04:B99E` |
| Arm or body | +$17 | 1 | Image index in the low seven bits, with bit seven set on a row load. | `04:B9A9`, `04:B9AD` |
| Arm or body | +$35 | 1 | Separate substeps. Both enter two when the marker changes even if the preceding request failed. | `3C:A44D`, `3C:A471`, `3C:A2DA`, `3C:A305` |
| Body | +$39 | 1 | Idle delay. A nonzero horizontal signal skips the write of one. | `3C:A2D7` |
| WRAM | $7F:CD91 | 1 | Completion and coordination signal. The failure branch performs no write. | `3C:A47A`, `3C:A312`, `3C:A355`, `3C:A5B8` |
| WRAM | $7F:CDC0 | 4 | Two nullable words for horizontal and vertical slots, preserved on failure. | `3C:A928`, `3C:A92F`, `3C:A8E7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A457` | `5D A4` | `3C` | `3C:A45D` | `3C:A44F` | Marker check. |
| `3C:A459` | `7A A4` | `3C` | `3C:A47A` | `3C:A44F` | Wait for signal two. |
| `3C:A45B` | `93 A4` | `3C` | `3C:A493` | `3C:A44F` | Retract and await track acknowledgment. |
| `3C:A2E0` | `EE A2` | `3C` | `3C:A2EE` | `3C:A2DC` | Step zero checks the launch marker. |
| `3C:A2E2` | `12 A3` | `3C` | `3C:A312` | `3C:A2DC` | Step two waits without advancing the script. |
| `3F:821F` | `C6 AE 3F` | encoded | `3F:AEC6` | `04:B97C` | Set $B5 pose table. |
| `3C:A8E4` | `DE D8 02` | encoded | `02:D8DE` | `3C:A8E3` | Eight-slot allocator. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Projectile dispatcher. |
| `3C:A453` | `4A B9 04` | encoded | `04:B94A` | `3C:A452` | Advance after arm substep. |
| `3C:A466` | `E1 A8` | `3C` | `3C:A8E1` | `3C:A465` | Horizontal request. |
| `3C:A46B` | `2B 80 01` | encoded | `01:802B` | `3C:A46A` | Post-request command. |
| `3C:A476` | `67 B9 04` | encoded | `04:B967` | `3C:A475` | Install selector seven. |
| `3C:A485` | `2B 80 01` | encoded | `01:802B` | `3C:A484` | Return command. |
| `3C:A48F` | `67 B9 04` | encoded | `04:B967` | `3C:A48E` | Install selector eight. |
| `3C:A2F9` | `2B 80 01` | encoded | `01:802B` | `3C:A2F8` | Pre-request command. |
| `3C:A2FF` | `E1 A8` | `3C` | `3C:A8E1` | `3C:A2FE` | Vertical request. |
| `3C:A30A` | `67 B9 04` | encoded | `04:B967` | `3C:A309` | Install selector two. |
| `3C:A30E` | `4A B9 04` | encoded | `04:B94A` | `3C:A30D` | Advance after marker test. |
| `3C:A5AC` | `F3 D7 02` | encoded | `02:D7F3` | `3C:A5AB` | Horizontal integration. |
| `3C:A5B0` | `0E A7` | `3C` | `3C:A70E` | `3C:A5AF` | Compare track X with body. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C4C4` | `0344C4` | `3C:A910`, `3C:A919` | 2 | 4 | 2 + 2 | 8 | Signed word pairs (-15,11) from the arm and (-19,-50) from the body. |
| `3F:821F` | `1F821F` | `04:B97C`, `04:B984` | 1 | 3 | 2 + 1 | 3 | Operand `3F:8000`, first byte index 543. Set $B5, low word and bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:A8E1

Axis-independent reservation followed by the success-only writes.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8E1   8   8   REP #$10          ; Widen indexes. The input Y is a byte axis.
3C:A8E3   8  16   JSL $02D8DE
3C:A8E7   8  16   BNE $3C:A937      ; Z clear skips all slot initialization and both link stores. Carry is not the test.
3C:A8E9   8  16   INC $0000,X       ; On success increment the low byte of the vacant word.
3C:A8EC   8  16   LDA #$2F
3C:A8EE   8  16   STA $000A,X       ; Only the success path requests ID $2F.
3C:A8F1   8  16   LDA $18
3C:A8F3   8  16   STA $0018,X
3C:A8F6   8  16   LDA $16
3C:A8F8   8  16   STA $0016,X
3C:A8FB   8  16   LDA $38
3C:A8FD   8  16   AND #$0E
3C:A8FF   8  16   ORA $11
3C:A901   8  16   STA $0011,X
3C:A904   8  16   TYA
3C:A905   8  16   ASL A
3C:A906   8  16   STA $000B,X       ; Twice the incoming axis becomes the projectile initializer offset.
3C:A909   8  16   ASL A
3C:A90A   8  16   TAY               ; Four times the axis selects two muzzle words in bank six.
3C:A90B   8  16   REP #$20
3C:A90D  16  16   LDA $05
3C:A90F  16  16   CLC
3C:A910  16  16   ADC $C4C4,Y
3C:A913  16  16   STA $0005,X       ; Write integer coordinates only.
3C:A916  16  16   LDA $08
3C:A918  16  16   CLC
3C:A919  16  16   ADC $C4C6,Y
3C:A91C  16  16   STA $0008,X
3C:A91F  16  16   LDA $3E
3C:A921  16  16   STA $003E,X       ; Copy the body link.
3C:A924  16  16   TYA
3C:A925  16  16   BNE $3C:A92E
3C:A927  16  16   TXA
3C:A928  16  16   STA $7FCDC0       ; Publish the horizontal slot address.
3C:A92C  16  16   BRA $3C:A933
```

### 3C:A92E

Vertical success and shared success result.

```asm
; Source    M   X   Instruction       Interpretation
3C:A92E  16  16   TXA
3C:A92F  16  16   STA $7FCDC2       ; Publish the vertical slot address.
3C:A933  16  16   SEP #$30          ; The horizontal store joins here.
3C:A935   8   8   LDA #$00          ; Z set on success.
```

### 3C:A937

Failure join.

```asm
; Source    M   X   Instruction       Interpretation
3C:A937   8  16   SEP #$10          ; Failure enters M8 X16. Success has already selected X8. SEP truncates X and Y without changing NZ.
3C:A939   8   8   RTS               ; On failure B:A=$1501, X=$18 and Y remains the axis. No write here to the completion signal.
```

### 02:D8DE

Projectile allocation at $02:D8DE, file $0158DE.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Always switch to word widths.
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; A zero word is required, so even status zero with a nonzero high byte is occupied.
02:D8E6  16  16   BEQ $02:D8F8
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Records are $40 bytes apart.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; After the eighth failure X=$1518 and C is set by equality.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Only the low byte changes. A=1, B=$15, Z=N=V=0 in the measured failures.
02:D8F7   8  16   RTL
```

### 02:D8F8

Positive control.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Seed +$28 with three in the first free slot.
02:D8FF   8  16   SEP #$22          ; Explicitly set Z, leave X16.
02:D901   8  16   RTL
```

### 00:DC59

Projectiles run before the independent enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318
00:DC5E  16   8   TCD
00:DC5F  16   8   SEP #$30
00:DC61   8   8   LDA $00           ; The dispatcher reads only the low status byte. The controlled $0100 reservations occupy the allocator but execute no dummy controller.
00:DC63   8   8   BEQ $00:DC68
00:DC65   8   8   JSR $DCA9         ; A newly accepted drill runs here on the following visit.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040
00:DC73  16   8   CMP #$1518        ; Same exclusive end as the allocator.
00:DC76  16   8   BCC $00:DC5E
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 3C:A44D

Arm dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A44D   8   8   LDX $35
3C:A44F   8   8   JSR ($A457,X)     ; Use raw +$35 to select a handler in program bank $3C.
3C:A452   8   8   JSL $04B94A       ; Always advance the arm script after the handler, including a failed request and the wait state.
3C:A456   8   8   RTS
```

### 3C:A45D

Horizontal marker and return.

```asm
; Source    M   X   Instruction       Interpretation
3C:A45D   8   8   LDA $0F
3C:A45F   8   8   BEQ $3C:A479      ; Zero returns, negative switches to the wait pose. A positive marker attempts one allocation.
3C:A461   8   8   BMI $3C:A46F
3C:A463   8   8   LDY #$00
3C:A465   8   8   JSR $A8E1         ; Y zero selects the side drill.
3C:A468   8   8   LDA #$34          ; Overwrite A on either result. Command $34 follows the attempt.
3C:A46A   8   8   JSL $01802B
3C:A46E   8   8   RTS
```

### 3C:A46F

Next negative marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:A46F   8   8   LDA #$02
3C:A471   8   8   STA $35           ; Switch to wait substep two even without a drill.
3C:A473   8   8   LDA #$07
3C:A475   8   8   JSL $04B967       ; Selector seven will advance once in this pass.
3C:A479   8   8   RTS
```

### 3C:A47A

Arm wait.

```asm
; Source    M   X   Instruction       Interpretation
3C:A47A   8   8   LDA $7FCD91
3C:A47E   8   8   CMP #$02
3C:A480   8   8   BNE $3C:A492      ; Neither one nor three nor five nor four substitutes for two.
3C:A482   8   8   LDA #$32
3C:A484   8   8   JSL $01802B
3C:A488   8   8   LDA #$04
3C:A48A   8   8   STA $35           ; Only the equal branch leaves the wait.
3C:A48C   8   8   LDA #$08
3C:A48E   8   8   JSL $04B967
3C:A492   8   8   RTS
```

### 3C:A2CD

Ordinary horizontal body wait.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2CD   8   8   LDA $7FCD91
3C:A2D1   8   8   BNE $3C:A2D9      ; With signal one this returns without changing body action six or the idle countdown.
3C:A2D3   8   8   STZ $03
3C:A2D5   8   8   LDA #$01
3C:A2D7   8   8   STA $39
3C:A2D9   8   8   RTS
```

### 3C:A2DA

Vertical dispatch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2DA   8   8   LDX $35           ; Action eight uses its own +$35 table.
3C:A2DC   8   8   JSR ($A2E0,X)
3C:A2DF   8   8   RTS
```

### 3C:A2EE

Vertical marker and return.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2EE   8   8   LDA $0F
3C:A2F0   8   8   BEQ $3C:A30D
3C:A2F2   8   8   CMP #$01          ; Only one requests a launch here. Other nonzero markers choose the wait selector.
3C:A2F4   8   8   BNE $3C:A303
3C:A2F6   8   8   LDA #$34
3C:A2F8   8   8   JSL $01802B       ; Command $34 precedes this attempt.
3C:A2FC   8   8   LDY #$01
3C:A2FE   8   8   JSR $A8E1         ; Y one selects the vertical drill.
3C:A301   8   8   BRA $3C:A30D      ; Ignore the allocator result and advance the current script.
```

### 3C:A303

Vertical wait setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:A303   8   8   LDA #$02
3C:A305   8   8   STA $35           ; Select step two even when the vertical pointer is still zero.
3C:A307   8   8   LDA #$02
3C:A309   8   8   JSL $04B967       ; Install selector two.
3C:A30D   8   8   JSL $04B94A       ; Advance once before the next dispatch.
3C:A311   8   8   RTS
```

### 3C:A312

Vertical wait.

```asm
; Source    M   X   Instruction       Interpretation
3C:A312   8   8   LDA $7FCD91
3C:A316   8   8   CMP #$02
3C:A318   8   8   BNE $3C:A327      ; When the signal differs from two, exit without advancing script or counters.
3C:A31A   8   8   REP #$20
3C:A31C  16   8   LDA #$0130
3C:A31F  16   8   STA $1C           ; Only equality arms the lift at 304 upward.
3C:A321  16   8   SEP #$20
3C:A323   8   8   LDA #$04
3C:A325   8   8   STA $35
3C:A327   8   8   RTS
```

### 3C:A5AB

Raised exception, final track alignment.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5AB   8   8   JSL $02D7F3
3C:A5AF   8   8   JSR $A70E
3C:A5B2   8   8   BNE $3C:A5BC
3C:A5B4   8   8   STZ $03           ; Tracks return to the attached state.
3C:A5B6   8   8   LDA #$05
3C:A5B8   8   8   STA $7FCD91       ; This writer can produce five without a side drill.
3C:A5BC   8   8   RTS
```

### 3C:A355

Raised exception, body step six.

```asm
; Source    M   X   Instruction       Interpretation
3C:A355   8   8   LDA $7FCD91
3C:A359   8   8   CMP #$05          ; Only the body consumes five as the instruction to lower.
3C:A35B   8   8   BNE $3C:A36D
3C:A35D   8   8   REP #$20
3C:A35F  16   8   LDA $1C
3C:A361  16   8   EOR #$FFFF
3C:A364  16   8   INC A
3C:A365  16   8   STA $1C           ; Reverse Y velocity and advance to step eight.
3C:A367  16   8   SEP #$20
3C:A369   8   8   LDA #$08
3C:A36B   8   8   STA $35
3C:A36D   8   8   RTS
```

### 04:B94A

Pose countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Count down only on a call to this service.
04:B950   8   8   BNE $04:B9AF
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Increment the script cursor by three.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A positive old marker goes directly to the next row. A negative one takes the relative word.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; The wait row has displacement -3 at its successor, selecting itself.
04:B965  16   8   BRA $04:B998
```

### 04:B967

Script installation and shared row reader.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E
04:B96E  16  16   LDA $16           ; Both launchers use set $B5.
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; The three-byte record at $3F:821F points to $3F:AEC6.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X
04:B988   8  16   PHA
04:B989   8  16   PLB
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; Read a word offset at twice the selector.
04:B996  16  16   ADC $14           ; Selectors 1,2,6,7 reach $AEED, $AF0D, $AF3C, $AF4D.
04:B998  16  16   STA $14
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Install duration.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Install the marker tested on the next actor dispatch.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17           ; Install the image byte.
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17           ; Set bit seven after storing the image.
04:B9AF   8   8   PLB
04:B9B0   8   8   PLP               ; Restore the caller widths and flags.
```

### 04:B9B1

Return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The calls from these handlers use byte registers.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-shared-3ca2da.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-39b4d5.md`
- `docs/parity/native-code/x3/x3-shared-3ca9db.md`
- `docs/parity/native-code/x3/x3-actor-25.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherArt.cs`
- `XSharp.Tests/X3HellCrusherTests.cs`
- `tools/parity/test_x3_hell_crusher.py`

## Open questions

- Regression. test_x3_drill_capacity.py uses the stage 7 marker at $3C:EB77 and both loaded layers from test_x3_hell_crusher.py. Supply task completion, run 167 enemy sweeps, set body +$39=1, clear $1E89 and allow all 40 effects. Camera (4096,1280). Visit one expires idle. Set $09CB and $09CC to each visit modulo 256, clear $09D3 and run $00:DC59, $00:DCC0, $00:DB07. Reserve $1318 through $14D8 by writing $0100 to each heading word. Single-request checks with $0001 or $0241 instead also preserve the old links and signal. On all three failed launches, $3C:A8E7 sees B:A=$1501 X=$1518 P=$21. The caller resumes at $3C:A468 or $3C:A301 with X=$18 and P=$31.
- Full bank. For the ordinary horizontal and vertical attacks independently, keep all slots reserved through 640 or clear $14D8 before the next projectile sweep after the failed request. In both versions only one request occurs, both links stay zero and body +$39 stays zero. Body (4239.25,1424) and arm (4237,1424) remain stationary. Compare marker, duration and low-seven-bit image in that order below. The fixture omits unrelated enemies, player updates, damage, camera and hardware. It establishes bounded waits in this setup. An interrupted actor or an unrelated writer of the signal can change the outcome.
- Player (4160,1415). Arm selector six reaches row $3F:AF45 on 19 with ($01,$01,$0F). The failed launch on 20 advances to $AF48 ($80,$05,$0F). Visit 21 installs selector seven $AF4D ($80,$FE,$10), arm action/substep (2,2). The counter reloads $FF on 275 and 530 without changing the row. Body action six and signal one persist. Freeing the last slot before the actor sweep on 20 instead creates the horizontal drill at (4222,1435).
- Player (4160,1350). Body selector one reaches $3F:AF05 on 33 with ($01,$01,$09). The failed launch on 34 advances to $AF08 ($80,$03,$09). Visit 35 installs selector two $AF0D ($80,$FE,$0A). Body action/substep (8,2) and signal zero persist. Unlike the arm wait, +$13 stays $FE. Freeing the last slot before the actor sweep on 34 creates the vertical drill at (4220,1374).
- One initial vacancy. At player Y=1350 allow only $1318. The vertical launch on 34 succeeds. On 136 the raised arm at (4237,1361) fails to launch while the body is at (4239.25,1360.875). The earlier body pass updates the existing top drill palette at $1329. Signal three and the vertical pointer survive. Visit 137 shows arm image $10 and marker $80. Track alignment writes five on 459, which enables lowering on 460. The vertical return clears the top pointer and signals four on 583. The body enters idle on 616 while the arm still waits at (4237,1361) in (2,2). Opening $14D8 before the launch on 136 instead spawns at (4222,1372).
- XSharp. In the reviewed HellCrusher.Launch source, the failure branch calls Signal(vertical), setting horizontalReady or verticalReady immediately. On the matched request this is the first discrepancy in failure handling on 20, 34 or 136. Native code returns with Z clear and no completion write. AdvanceArm can then begin retraction in the managed path. Compare the next pose as well as the body result, because a normal return to idle on 616 can conceal the raised-arm discrepancy. This is a source comparison, not a replay of the Windows build.
