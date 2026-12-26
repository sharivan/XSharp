# X3 — Held Frost Shield, first scan, dry expiry and slot-sensitive child timing

$01:BAD9 (headerless file offset $00BAD9). The earlier charged-shield extraction identifies the state tables. The timed test adds a complete CPU history from supplied charge release through the two dry retirements. An allocation during the weapon pass initializes on that pass only when the free slot lies later in address order. The contact path changes the phase without restoring primary mode two.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at D | +$01 | 1 | Even primary mode. Contact mode six can persist during normal dry scans. | `01:BAC8`, `01:BADB`, `01:BC17`, `01:BCDF` |
| Weapon at D | +$02 | 1 | Even active phase. In retirement, zero waits and one releases. | `01:BB5B`, `01:BBED`, `01:BD0D`, `01:BD33` |
| Weapon at D | +$0A | 1 | Parent ID $16 or detached ID $21. | `01:BD02`, `01:BD4E` |
| Weapon at D | +$0B | 1 | A negative parameter selects the detached constructor. | `01:BB08`, `01:BD53` |
| Weapon at D | +$0E | 1 | Submission status, zero on range rejection. | `01:BCEF` |
| Weapon at D | +$0F | 1 | Pose marker, observed after advancing in initial formation but before advancing in the subsequent wait. | `01:BB85`, `01:BBDF`, `01:BCF9` |
| Weapon at D | +$13 | 1 | Remaining formation ticks on the current image. | `01:BB89` |
| Weapon at D | +$1A | 2 | Horizontal child speed and grounded boost. | `01:BB2E`, `01:BCD7` |
| Weapon at D | +$1C | 2 | Upward child speed. | `01:BB33`, `01:BCA0`, `01:BCBE` |
| Weapon at D | +$1E | 2 | Child acceleration. | `01:BB38` |
| Weapon at D | +$20 | 2 | Selected descriptor, $BACA for the held dry shield or $BAD8 for detached ice. | `01:BBA1`, `01:BBA5`, `01:BB4B`, `01:BB4F` |
| Weapon at D | +$30 | 1 | Receiver lock, cleared for the held scan and in the detached initializer. | `01:BAE3`, `01:BB43`, `01:BC13`, `01:BC27`, `01:BD0F` |
| Weapon at D | +$39 | 1 | Wet flag selects fragment and contact phase. | `01:BAFA`, `01:BD08`, `01:BDAB` |
| Weapon at D | +$3A | 2 | Word countdown on the parent. Only the low byte governs the detached loop. | `01:BB11`, `01:BB15`, `01:BB3E`, `01:BC09`, `01:BCA8` |
| Low WRAM | $09CC | 1 | Global byte for every eighth grounded update. | `01:BCC2` |
| Low WRAM | $0A0D | 1 | Shared weapon count. Child admission increments it independently. | `01:BB40`, `01:BD36` |
| Low WRAM | $0A28 | 1 | Pose hold. Missing the socket after the marker still increments the hold. Expiry clears it. | `01:BB7A`, `01:BBF1`, `01:BC1B` |
| Low WRAM | $0A55 | 1 | Count incremented during both charged constructors. | `01:BAE7`, `01:BD39` |
| Low WRAM | $0A82 | 1 | Shared fragment occupancy. | `01:BD2E` |
| Low WRAM | $1F35 | 1 | Count scheduling the weapon walker after the other pools. | `01:BAEA`, `01:BD3C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BACD` | `D9 BA` | `01` | `01:BAD9` | `01:BACA` | Common setup for $16 and $21. |
| `01:BACF` | `5B BB` | `01` | `01:BB5B` | `01:BACA` | Active phase dispatcher. |
| `01:BAD1` | `19 BD` | `01` | `01:BD19` | `01:BACA` | Shared impact route described by x3-service-04d757. |
| `01:BAD3` | `FE BC` | `01` | `01:BCFE` | `01:BACA` | Receiver contact. |
| `01:BAD5` | `19 BD` | `01` | `01:BD19` | `01:BACA` | Reflection via shared impact. |
| `01:BAD7` | `2A BD` | `01` | `01:BD2A` | `01:BACA` | Wait for shards and release. |
| `01:BB60` | `6E BB` | `01` | `01:BB6E` | `01:BB5D` | Formation. |
| `01:BB62` | `DF BB` | `01` | `01:BBDF` | `01:BB5D` | Dry marker wait. |
| `01:BB64` | `07 BC` | `01` | `01:BC07` | `01:BB5D` | Held timer and scan. |
| `01:BB66` | `DF BB` | `01` | `01:BBDF` | `01:BB5D` | Wet marker wait. |
| `01:BB68` | `2F BC` | `01` | `01:BC2F` | `01:BB5D` | Water rise entry. |
| `01:BB6A` | `5F BC` | `01` | `01:BC5F` | `01:BB5D` | Water surface entry. |
| `01:BB6C` | `9B BC` | `01` | `01:BC9B` | `01:BB5D` | Detached movement. |
| `01:BAF7` | `99 8B 01` | encoded | `01:8B99` | `01:BAF6` | Prepare weapon attributes. |
| `01:BB1A` | `67 B9 04` | encoded | `04:B967` | `01:BB19` | Select parent sequence. |
| `01:BB1E` | `A2 BC 04` | encoded | `04:BCA2` | `01:BB1D` | Update the selected pose. |
| `01:BB22` | `36 D6 02` | encoded | `02:D636` | `01:BB21` | Submit the parent. |
| `01:BB2B` | `A4 8C 01` | encoded | `01:8CA4` | `01:BB2A` | Adjust launch sign. |
| `01:BB54` | `67 B9 04` | encoded | `04:B967` | `01:BB53` | Select child sequence. |
| `01:BB58` | `36 D6 02` | encoded | `02:D636` | `01:BB57` | Submit the child. |
| `01:BB6F` | `24 8C` | `01` | `01:8C24` | `01:BB6E` | Sample the formation socket. |
| `01:BB7E` | `4A B9 04` | encoded | `04:B94A` | `01:BB7D` | Advance formation. |
| `01:BB82` | `A2 BC 04` | encoded | `04:BCA2` | `01:BB81` | Refresh formation. |
| `01:BB94` | `16 DF 02` | encoded | `02:DF16` | `01:BB93` | Classify attached Y. |
| `01:BBAA` | `67 B9 04` | encoded | `04:B967` | `01:BBA9` | Select dry sequence. |
| `01:BBAE` | `A2 BC 04` | encoded | `04:BCA2` | `01:BBAD` | Refresh dry pose. |
| `01:BBB2` | `36 D6 02` | encoded | `02:D636` | `01:BBB1` | Submit the dry phase. |
| `01:BBDC` | `36 D6 02` | encoded | `02:D636` | `01:BBDB` | Submit unfinished formation. |
| `01:BBE4` | `4A B9 04` | encoded | `04:B94A` | `01:BBE3` | Advance until the marker. |
| `01:BBE8` | `A2 BC 04` | encoded | `04:BCA2` | `01:BBE7` | Refresh during marker wait. |
| `01:BBF5` | `24 8C` | `01` | `01:8C24` | `01:BBF4` | Reattach after the scan or marker check. |
| `01:BBFA` | `36 D6 02` | encoded | `02:D636` | `01:BBF9` | Submit the held weapon. |
| `01:BBFE` | `9E BD` | `01` | `01:BD9E` | `01:BBFD` | Break after socket loss. |
| `01:BC1F` | `9E BD` | `01` | `01:BD9E` | `01:BC1E` | Attempt expiry fragments. |
| `01:BC22` | `43 BD` | `01` | `01:BD43` | `01:BC21` | Attempt a child. |
| `01:BC2A` | `0E CC 04` | encoded | `04:CC0E` | `01:BC29` | Scan hostile projectile slots. |
| `01:BCAD` | `F8 D6 02` | encoded | `02:D6F8` | `01:BCAC` | Integrate detached gravity. |
| `01:BCB1` | `F7 C0 04` | encoded | `04:C0F7` | `01:BCB0` | Probe terrain. |
| `01:BCCC` | `65 BD` | `01` | `01:BD65` | `01:BCCB` | Request the periodic trail. |
| `01:BCD4` | `A4 8C 01` | encoded | `01:8CA4` | `01:BCD3` | Apply boost facing. |
| `01:BCE6` | `9E BD` | `01` | `01:BD9E` | `01:BCE5` | Attempt detached break fragments. |
| `01:BCEC` | `36 D6 02` | encoded | `02:D636` | `01:BCEB` | Refresh detached submission. |
| `01:BD12` | `5B BB` | `01` | `01:BB5B` | `01:BD11` | Resume via the phase table. |
| `01:BD15` | `9E BD` | `01` | `01:BD9E` | `01:BD14` | Attempt detached contact fragments. |
| `01:BD40` | `33 D9 02` | encoded | `02:D933` | `01:BD3F` | Clear retired record. |
| `01:BD44` | `C4 D8 02` | encoded | `02:D8C4` | `01:BD43` | Allocate a weapon slot. |
| `01:BD69` | `59 D8 02` | encoded | `02:D859` | `01:BD68` | Allocate a small effect. |
| `01:BDB1` | `A8 D9 02` | encoded | `02:D9A8` | `01:BDB0` | Fragment one. |
| `01:BDB5` | `A8 D9 02` | encoded | `02:D9A8` | `01:BDB4` | Fragment two. |
| `01:BDB9` | `A8 D9 02` | encoded | `02:D9A8` | `01:BDB8` | Fragment three. |
| `01:BDBD` | `A8 D9 02` | encoded | `02:D9A8` | `01:BDBC` | Fragment four. |
| `01:BDC3` | `2B 80 01` | encoded | `01:802B` | `01:BDC2` | Submit control command. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BAE2` | `033AE2` | `01:BDAD` | 1 | 1 | 1 | 1 | Dry index zero selects fragment $0E. |
| `06:BAE4` | `033AE4` | `01:BD0A` | 1 | 1 | 1 | 1 | Dry contact resumes phase four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BAC8

Anchor the existing bridge to the state table.

```asm
; Source    M   X   Instruction       Interpretation
01:BAC8   8   8   LDX $01           ; The ID $16/$21 wrapper at $00:F862 is listed in x3-service-04d757. D is the weapon slot, DBR=$06, M=X=8. The primary byte is already an even table offset.
01:BACA   8   8   JMP ($BACD,X)
```

### 01:BAD9

Common constructor and parent or child branch.

```asm
; Source    M   X   Instruction       Interpretation
01:BAD9   8   8   LDA #$02
01:BADB   8   8   STA $01           ; Install primary mode two.
01:BADD   8   8   LDA #$FF
01:BADF   8   8   STA $10
01:BAE1   8   8   STZ $18
01:BAE3   8   8   INC $30           ; Increment the weapon receiver lock before formation.
01:BAE5   8   8   STZ $12
01:BAE7   8   8   INC $0A55         ; Increment the arm occupancy and weapon ordering counts. A zero-to-one transition can trigger the later weapon pass this same update.
01:BAEA   8   8   INC $1F35
01:BAED   8   8   LDA $09E9
01:BAF0   8   8   AND #$70
01:BAF2   8   8   ORA #$06
01:BAF4   8   8   STA $11           ; Keep player attribute bits $70 and set $06 before the weapon setup call.
01:BAF6   8   8   JSL $018B99
01:BAFA   8   8   STZ $39           ; Clear the wet flag. Select group $10 and set the adjacent pair at +$31 to $E485.
01:BAFC   8   8   LDA #$10
01:BAFE   8   8   STA $16
01:BB00   8   8   LDA #$85
01:BB02   8   8   STA $31
01:BB04   8   8   LDA #$E4
01:BB06   8   8   STA $32
01:BB08   8   8   LDA $0B
01:BB0A   8   8   BMI $01:BB25      ; Negative parameter selects detached initialization.
```

### 01:BB0C

Start the parent countdown without spending it.

```asm
; Source    M   X   Instruction       Interpretation
01:BB0C   8   8   STZ $1F64         ; Clear shared $1F64.
01:BB0F   8   8   LDA #$68
01:BB11   8   8   STA $3A           ; Write $0168 in two byte stores. The first decrement waits for phase four.
01:BB13   8   8   LDA #$01
01:BB15   8   8   STA $3B
01:BB17   8   8   LDA #$0A
01:BB19   8   8   JSL $04B967       ; Select sequence $0A and submit the first pose.
01:BB1D   8   8   JSL $04BCA2
01:BB21   8   8   JML $02D636       ; Tail-call the range and submission helper.
```

### 01:BB25

Initialize detached ice on its own first visit.

```asm
; Source    M   X   Instruction       Interpretation
01:BB25   8   8   REP #$20
01:BB27  16   8   LDA #$FF00
01:BB2A  16   8   JSL $018CA4       ; Use signed horizontal velocity $FF00 or its facing-adjusted inverse.
01:BB2E  16   8   STA $1A
01:BB30  16   8   LDA #$0300
01:BB33  16   8   STA $1C           ; Upward speed 768 and acceleration 32, both words.
01:BB35  16   8   LDA #$0020
01:BB38  16   8   STA $1E
01:BB3A  16   8   SEP #$20
01:BB3C   8   8   LDA #$B4
01:BB3E   8   8   STA $3A           ; Write the low timer byte only. The detached loop counts it as a byte.
01:BB40   8   8   INC $0A0D         ; Increment the weapon count independently from the counters incremented by common setup.
01:BB43   8   8   STZ $30
01:BB45   8   8   LDA #$0C
01:BB47   8   8   STA $02           ; Install phase $0C, collision descriptor $06:BAD8 and sequence $0F.
01:BB49   8   8   LDA #$D8
01:BB4B   8   8   STA $20
01:BB4D   8   8   LDA #$BA
01:BB4F   8   8   STA $21
01:BB51   8   8   LDA #$0F
01:BB53   8   8   JSL $04B967
01:BB57   8   8   JML $02D636
```

### 01:BB5B

Dispatch active phase.

```asm
; Source    M   X   Instruction       Interpretation
01:BB5B   8   8   LDX $02           ; The active byte is an even offset into seven words in bank $01. Both formation branches converge at $BBDF.
01:BB5D   8   8   JMP ($BB60,X)
```

### 01:BB6E

Check for a gun socket before formation.

```asm
; Source    M   X   Instruction       Interpretation
01:BB6E   8   8   JSR $8C24         ; $01:8C24 updates facing and integer position. Carry set reports a missing socket.
01:BB71   8   8   BCC $01:BB7A
01:BB73   8   8   LDA #$0A
01:BB75   8   8   STA $01           ; Enter retirement without requesting ice fragments or a child.
01:BB77   8   8   STZ $02
01:BB79   8   8   RTL
```

### 01:BB7A

Advance formation and branch on the current water state.

```asm
; Source    M   X   Instruction       Interpretation
01:BB7A   8   8   INC $0A28         ; Increment the player's pose hold.
01:BB7D   8   8   JSL $04B94A
01:BB81   8   8   JSL $04BCA2
01:BB85   8   8   LDA $0F           ; Require the new marker sign bit and one remaining animation tick.
01:BB87   8   8   BPL $01:BBDB
01:BB89   8   8   LDA $13
01:BB8B   8   8   CMP #$01
01:BB8D   8   8   BNE $01:BBDB
01:BB8F   8   8   REP #$20
01:BB91  16   8   LDA $08           ; Supply the attached integer Y to $02:DF16.
01:BB93  16   8   JSL $02DF16
01:BB97  16   8   SEP #$20
01:BB99   8   8   BCS $01:BBB5      ; Carry set enters $BBB5. The controlled dry case continues below.
```

### 01:BB9B

Select the dry formation phase and box.

```asm
; Source    M   X   Instruction       Interpretation
01:BB9B   8   8   LDA #$02
01:BB9D   8   8   STA $02           ; Install phase two.
01:BB9F   8   8   LDA #$CA
01:BBA1   8   8   STA $20           ; Store $06:BACA as two bytes. The pointer is unavailable during phase zero in the clean test slot.
01:BBA3   8   8   LDA #$BA
01:BBA5   8   8   STA $21
01:BBA7   8   8   LDA #$0C
01:BBA9   8   8   JSL $04B967       ; Select sequence $0C and submit it.
01:BBAD   8   8   JSL $04BCA2
01:BBB1   8   8   JML $02D636
```

### 01:BBDB

Initial marker still pending.

```asm
; Source    M   X   Instruction       Interpretation
01:BBDB   8   8   JML $02D636       ; Tail-call the same submission helper without leaving phase zero.
```

### 01:BBDF

Advance while the previous marker is nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
01:BBDF   8   8   LDA $0F
01:BBE1   8   8   BMI $01:BBED      ; Test the old flag before advancing. A negative byte skips both calls and promotes the phase.
01:BBE3   8   8   JSL $04B94A
01:BBE7   8   8   JSL $04BCA2
01:BBEB   8   8   BRA $01:BBF1      ; Follow the common reattachment path.
```

### 01:BBED

Promote the phase or join directly at the attachment request.

```asm
; Source    M   X   Instruction       Interpretation
01:BBED   8   8   INC $02           ; Advance two phase bytes. The dry path selects four, without decrementing its timer here.
01:BBEF   8   8   INC $02
01:BBF1   8   8   INC $0A28         ; Both the promotion and the non-expiring held scan request another arm pose.
01:BBF4   8   8   JSR $8C24
01:BBF7   8   8   BCS $01:BBFD      ; Carry set reaches the post-formation loss path.
01:BBF9   8   8   JML $02D636
```

### 01:BBFD

Lose the socket after formation.

```asm
; Source    M   X   Instruction       Interpretation
01:BBFD   8   8   JSR $BD9E         ; Attempt debris and enter primary mode $0A without allocating a child. The preceding INC $0A28 already ran.
01:BC00   8   8   LDA #$0A
01:BC02   8   8   STA $01
01:BC04   8   8   STZ $02
01:BC06   8   8   RTL
```

### 01:BC07

Count down as a word. Expiry takes priority over scan and socket loss.

```asm
; Source    M   X   Instruction       Interpretation
01:BC07   8   8   REP #$20
01:BC09  16   8   DEC $3A           ; A supplied zero wraps to $FFFF. Only a starting word of one expires now.
01:BC0B  16   8   BNE $01:BC25
01:BC0D  16   8   SEP #$20
01:BC0F   8   8   LDA #$B4
01:BC11   8   8   STA $3A           ; Write $B4 to the low byte with high byte already zero. Copy it to the receiver lock.
01:BC13   8   8   STA $30
01:BC15   8   8   LDA #$0A
01:BC17   8   8   STA $01           ; Schedule retirement and reset the phase.
01:BC19   8   8   STZ $02
01:BC1B   8   8   STZ $0A28         ; Clear the pose hold instead of incrementing it.
01:BC1E   8   8   JSR $BD9E         ; Attempt all four fragments before attempting a weapon slot.
01:BC21   8   8   JSR $BD43         ; A full pool causes a permanent miss. Mode $0A has no retry.
```

### 01:BC24

Return after the allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:BC24   8  16   RTL               ; The allocator leaves word indexes. The next normal weapon slot resets the widths.
```

### 01:BC25

Check shots at the previous arm location.

```asm
; Source    M   X   Instruction       Interpretation
01:BC25  16   8   SEP #$20
01:BC27   8   8   STZ $30           ; The held scan always clears the weapon lock first.
01:BC29   8   8   JSL $04CC0E       ; The projectile scan can destroy one record, based on the previous attachment and submission.
01:BC2D   8   8   BRA $01:BBF1      ; Ignore the return flags. The next gun lookup can still fail after interception.
```

### 01:BC9B

Tick detached ice before checking terrain.

```asm
; Source    M   X   Instruction       Interpretation
01:BC9B   8   8   REP #$20
01:BC9D  16   8   LDA #$F800        ; Compare $F800 against native upward speed using N of their difference. A test input $F700 is replaced by $F800.
01:BCA0  16   8   CMP $1C
01:BCA2  16   8   BMI $01:BCA6
01:BCA4  16   8   STA $1C
01:BCA6  16   8   SEP #$20
01:BCA8   8   8   DEC $3A           ; Decrement only the low byte. Zero expires before velocity integration.
01:BCAA   8   8   BEQ $01:BCDD
01:BCAC   8   8   JSL $02D6F8       ; Subtract acceleration and advance the 8.8 motion.
01:BCB0   8   8   JSL $04C0F7       ; Check the moved box. Either low side bit branches to the shared break.
01:BCB4   8   8   LDA $2B
01:BCB6   8   8   BIT #$03
01:BCB8   8   8   BNE $01:BCDD
01:BCBA   8   8   BIT #$04
01:BCBC   8   8   BEQ $01:BCDB      ; Only bit two permits the grounded path.
```

### 01:BCBE

Latch ground and check the global clock.

```asm
; Source    M   X   Instruction       Interpretation
01:BCBE   8   8   STZ $1C           ; Clear vertical speed regardless of tick alignment.
01:BCC0   8   8   STZ $1D
01:BCC2   8   8   LDA $09CC
01:BCC5   8   8   AND #$07          ; When the low three bits are zero, attempt a trail and replace horizontal speed.
01:BCC7   8   8   BNE $01:BCDB
01:BCC9   8   8   LDA #$00
01:BCCB   8   8   JSR $BD65         ; Supply parameter zero. The caller will accelerate even if the small-effect pool is full.
```

### 01:BCCE

Apply the horizontal boost.

```asm
; Source    M   X   Instruction       Interpretation
01:BCCE   8  16   REP #$20          ; Use $FD00 or the opposite sign for the next movement. Earlier branches join at $BCDB with byte indexes.
01:BCD0  16  16   LDA #$FD00
01:BCD3  16  16   JSL $018CA4
01:BCD7  16  16   STA $1A
01:BCD9  16  16   SEP #$20
01:BCDB   8  16   BRA $01:BCE9
```

### 01:BCDD

Break on the detached timer or side collision.

```asm
; Source    M   X   Instruction       Interpretation
01:BCDD   8   8   LDA #$0A          ; Write mode and lock $0A and clear the phase, then request the four fragments.
01:BCDF   8   8   STA $01
01:BCE1   8   8   STZ $02
01:BCE3   8   8   STA $30
01:BCE5   8   8   JSR $BD9E
01:BCE8   8   8   RTL
```

### 01:BCE9

End movement or queue retirement on leaving range.

```asm
; Source    M   X   Instruction       Interpretation
01:BCE9   8   8   SEP #$30          ; Normalize widths regardless of the trail path.
01:BCEB   8   8   JSL $02D636
01:BCEF   8   8   LDA $0E           ; Zero submission selects retirement without the fragment helper.
01:BCF1   8   8   BNE $01:BCF9
01:BCF3   8   8   LDA #$0A
01:BCF5   8   8   STA $01
01:BCF7   8   8   STZ $02
01:BCF9   8   8   LDA $0F
01:BCFB   8   8   STA $37           ; Keep the new marker in the saved byte.
01:BCFD   8   8   RTL
```

### 01:BCFE

Resume a parent after receiver contact.

```asm
; Source    M   X   Instruction       Interpretation
01:BCFE   8   8   LDA #$01
01:BD00   8   8   STA $30           ; Set the lock before checking the ID.
01:BD02   8   8   LDA $0A
01:BD04   8   8   CMP #$21
01:BD06   8   8   BEQ $01:BD14      ; ID $21 takes the detached break.
01:BD08   8   8   LDY $39
01:BD0A   8   8   LDA $BAE4,Y       ; $06:BAE4 indexed by wet flag provides the phase. Dry index zero gives four.
01:BD0D   8   8   STA $02
01:BD0F   8   8   STZ $30           ; Clear the lock but leave primary mode six in place.
01:BD11   8   8   JMP $BB5B         ; Dispatch again through +$02 on this same visit.
```

### 01:BD14

Break detached ice on contact.

```asm
; Source    M   X   Instruction       Interpretation
01:BD14   8   8   JSR $BD9E         ; Attempt fragments before joining $01:BD21 in x3-service-04d757. This route leaves receiver lock one and timer unchanged.
01:BD17   8   8   BRA $01:BD21
```

### 01:BD2A

Wait for the shared shard count.

```asm
; Source    M   X   Instruction       Interpretation
01:BD2A   8   8   LDA $02
01:BD2C   8   8   BNE $01:BD36      ; A nonzero phase advances directly to release.
01:BD2E   8   8   LDA $0A82         ; Wait while any ice fragment holds the counter.
01:BD31   8   8   BNE $01:BD35
01:BD33   8   8   INC $02           ; On zero, increment once and return. Release is deferred one more weapon visit.
01:BD35   8   8   RTL
```

### 01:BD36

Release the three shared counts.

```asm
; Source    M   X   Instruction       Interpretation
01:BD36   8   8   DEC $0A0D         ; Decrement active-weapon, active-arm and delayed-pass counts, then invoke the shared record clear.
01:BD39   8   8   DEC $0A55
01:BD3C   8   8   DEC $1F35
01:BD3F   8   8   JML $02D933
```

### 01:BD43

Request a weapon record.

```asm
; Source    M   X   Instruction       Interpretation
01:BD43   8   8   JSL $02D8C4       ; Select the first zero word from nine slots starting at $10D8.
```

### 01:BD47

Install a detached request or leave without a retry.

```asm
; Source    M   X   Instruction       Interpretation
01:BD47   8  16   BNE $01:BD62      ; Nonzero means no allocation. A remains narrow on failure.
01:BD49   8  16   INC $0000,X       ; Set live byte one. ID $21 uses the same primary vector with parameter $80.
01:BD4C   8  16   LDA #$21
01:BD4E   8  16   STA $000A,X
01:BD51   8  16   LDA #$80
01:BD53   8  16   STA $000B,X
01:BD56   8  16   REP #$20
01:BD58  16  16   LDA $05
01:BD5A  16  16   STA $0005,X       ; Copy only integer position words. The child owns its fractional bytes.
01:BD5D  16  16   LDA $08
01:BD5F  16  16   STA $0008,X
01:BD62  16  16   SEP #$20          ; Force byte A without resetting the index width.
01:BD64   8  16   RTS
```

### 01:BD65

Attempt the periodic trail.

```asm
; Source    M   X   Instruction       Interpretation
01:BD65   8   8   STA $0000         ; Remember its parameter and request a small-effect record.
01:BD68   8   8   JSL $02D859
```

### 01:BD6C

Link the trail to the detached weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:BD6C   8  16   BNE $01:BD9B      ; An allocation failure skips all record writes.
01:BD6E   8  16   LDA #$88
01:BD70   8  16   STA $0000,X       ; Set live flags $88, ID $10, supplied parameter and inherited attributes.
01:BD73   8  16   LDA #$10
01:BD75   8  16   STA $000A,X
01:BD78   8  16   LDA $0000
01:BD7B   8  16   STA $000B,X
01:BD7E   8  16   LDA $11
01:BD80   8  16   STA $0011,X
01:BD83   8  16   LDA #$12
01:BD85   8  16   STA $0002,X       ; Set state $12 and clear +$18.
01:BD88   8  16   STZ $0018,X
01:BD8B   8  16   REP #$20
01:BD8D  16  16   TDC
01:BD8E  16  16   STA $000C,X       ; Store the weapon's direct page as owner and copy integer X and Y.
01:BD91  16  16   LDA $05
01:BD93  16  16   STA $0005,X
01:BD96  16  16   LDA $08
01:BD98  16  16   STA $0008,X
01:BD9B  16  16   SEP #$20          ; Return narrow A and wide indexes.
01:BD9D   8  16   RTS
```

### 01:BD9E

Attempt four fragments, then issue the control request.

```asm
; Source    M   X   Instruction       Interpretation
01:BD9E   8   8   PHP
01:BD9F   8   8   SEP #$20
01:BDA1   8   8   LDA $12           ; Use the queue category and $2B as effect inputs in low WRAM.
01:BDA3   8   8   STA $0000
01:BDA6   8   8   LDA #$2B
01:BDA8   8   8   STA $0001
01:BDAB   8   8   LDY $39
01:BDAD   8   8   LDA $BAE2,Y       ; Select by dry or wet byte. Dry index zero reads $0E.
01:BDB0   8   8   JSL $02D9A8       ; The four calls are unconditional. Successful allocation increments $0A82.
01:BDB4   8   8   JSL $02D9A8
01:BDB8   8   8   JSL $02D9A8
01:BDBC   8   8   JSL $02D9A8
01:BDC0   8   8   LDA #$2C
01:BDC2   8   8   JSL $01802B       ; Submit command $2C regardless of available effect capacity.
01:BDC6   8   8   PLP               ; Restore original status.
```

### 01:BDC7

Return after the four requests.

```asm
; Source    M   X   Instruction       Interpretation
01:BDC7   8   8   RTS               ; The expiry caller proceeds to weapon allocation independently of effect success.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/x3-frost-shield/native/charged.asm`
- `XSharp/Engine/Players/X3ChargedFrostShieldControl.cs`
- `XSharp.Tests/X3ChargedFrostShieldTests.cs`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `docs/parity/native-code/x3/x3-service-04d757.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-0b.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-shared-04a6bf.md`
- `XSharp/Engine/Players/X3WeaponHitboxes.cs`
- `XSharp/Engine/Entities/Weapons/X3SpecialWeapon.cs`
- `XSharp/Engine/NativeFrostShield.cs`

## Open questions

- Regression in test_x3_frost_scan.py. Stage 01 terrain, stationary X at (2495,1439), camera (2304,1280), weapon selector $0E, charge release four and $1FC7=$5C00. Tick zero starts at $00:D98B with no ambient actors. Both weapon passes run on that tick as $1F35 becomes one. Cost is $0300. The held box appears on 10. Phase four begins on 43 with count 360. Only 44..402 call the projectile scan. On 403 the word reaches zero, the arm hold clears and both fragments and a child are attempted.
- The 512 visits supply both clock bytes equal to the low tick byte, consume queues, skip camera work at $00:DA08..15 and resume effect passes at $00:DA16. Fragment count falls on 454,461,472,477. Phase one is armed on 478 and the parent releases on 479. The child requests trails on 456,464,...,504 and remains submitted at X=2272 on 508. Three pixels farther left on 509 it enters retirement. All three shared weapon counts return to zero on 511. These are bounded CPU observations without an emulator frame clock or renderer.
- Capacity controls use an already formed shield and set its timer to one. A later free slot enters phase $0C immediately. A free earlier address waits until the next pass. A pool with zero active bytes but nonzero mode bytes still rejects allocation. Reopening a slot after failure does not retry. Two free effect slots permit two fragments independently. A separate installed child uses lock one on a forced mode-six contact and lock ten when its low timer expires.
- XSharp X3ChargedFrostShieldControl.Step has the separate formation and 360-tick dry timer, and the gameplay weapon delegates child admission to SpawnFrostShield. Contact handling restores Routine two in the controller. Native dry mode six returns directly to the phase table without changing +$01. In the stage test an admitted body at (2481,1447) reaches mode six on 47. The body retires, yet visits 49..55 reenter $01:BCFE while the countdown continues. Distinguish that internal difference from a change in motion. Water and control-transfer paths need independent measurement.
