# X3 — Worm Seeker-R chain retirement, effect gates and item outcome

$39:954C (headerless file offset $1C954C). A lethal head hit is visible to all five followers in the same sweep. The common worker suppresses sixty later follower visits. Their repeated requests are filtered inside $04:D6FB. Each record retires on the first positive head marker. The head itself requires the negative marker. test_x3_miniboss_defeat.py supplies the original stage-eight foreground and a centered one-HP hit after the complete chain has allocated. Timing is in enemy visits from t=0.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Head | +$27 | 1 | 64 before the injected pellet. The live three-damage case preserves bit seven in the result. | `39:9274`, `39:9374` |
| Long WRAM | $7F:CFFC | 1 | 32 on the sole setup store. This test does not assign HUD meaning to the value. | `39:9277` |
| Head | +$34 | 1 | Time-zero marker. On visit 582 its new positive value is observed by all five followers. | `39:93A0`, `39:9572`, `39:94F7` |
| Head | +$3E | 2 | Word guard read before the first request, low byte increment afterward. | `39:96B9`, `39:96C7` |
| Follower | +$3B | 1 | One-based ordinal from the predecessor. Five blocks the next request. | `39:96E4`, `39:9667`, `39:9669` |
| Follower | +$3C | 2 | Head link shared by every record. Used for both mode and terminal tests. | `39:96FA`, `39:952F`, `39:9570` |
| Follower | +$3E | 2 | Separate predecessor link consumed after the next allocation attempt. | `39:96FE`, `39:9654`, `39:9672` |
| Follower | +$39 | 1 | After path movement this becomes a 40-count timer. The zero branch writes it back to one. | `39:9545`, `39:954C`, `39:9550` |
| Shared WRAM | $0008 | 1 | Request mask controls the actual small record search. | `39:9567`, `04:D716` |
| Shared WRAM | $09CC | 1 | Two independent clock tests use low four and low five bits in this case. | `04:D6FE`, `04:D713` |
| Item record | +$0A | 2 | A successful control writes $02/$02 in ID and subtype bytes. | `04:D636`, `04:D63C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:93AB` | `2D 95` | `39` | `39:952D` | `39:9364` | Segment action six. |
| `39:93AD` | `4C 95` | `39` | `39:954C` | `39:9364` | Segment action eight. |
| `39:94C7` | `CD 94` | `39` | `39:94CD` | `39:94C3` | Delay setup. |
| `39:94C9` | `EB 94` | `39` | `39:94EB` | `39:94C3` | Wait and poll. |
| `39:94CB` | `23 95` | `39` | `39:9523` | `39:94C3` | Remove head. |
| `04:D5FF` | `1A D6` | `04` | `04:D61A` | `04:D5FA` | Row-one selected item entry in this replay. |
| `39:9267` | `DC B1 00` | encoded | `00:B1DC` | `39:9266` | Request set three. |
| `39:96C5` | `CC 96` | `39` | `39:96CC` | `39:96C4` | Head allocation. |
| `39:966E` | `CC 96` | `39` | `39:96CC` | `39:966D` | Next allocation. |
| `39:96CF` | `A7 D8 02` | encoded | `02:D8A7` | `39:96CE` | Find a free enemy header. |
| `39:9375` | `74 CB 04` | encoded | `04:CB74` | `39:9374` | Scan eligible weapons. |
| `39:956B` | `FB D6 04` | encoded | `04:D6FB` | `39:956A` | Apply the time gate. |
| `39:957A` | `28 D9 02` | encoded | `02:D928` | `39:9579` | Release follower. |
| `04:D752` | `AE D6 04` | encoded | `04:D6AE` | `04:D751` | Apply actual allocation. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Find a free small record. |
| `39:94F4` | `C9 E1 3F` | encoded | `3F:E1C9` | `39:94F3` | Run terminal worker. |
| `39:9503` | `E5 D5 04` | encoded | `04:D5E5` | `39:9502` | Choose item. |
| `39:950D` | `EF D1 04` | encoded | `04:D1EF` | `39:950C` | Restore control. |
| `39:9529` | `28 D9 02` | encoded | `02:D928` | `39:9528` | Retire head. |
| `04:D62C` | `3F D8 02` | encoded | `02:D83F` | `04:D62B` | Find an item slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B473` | `033473` | `04:D5F0` | 16 | 1 | 1 | 16 | Rows zero and one, eight weights each. The sampled path reads the first two bytes in the second row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:9259

Head setup in slot $0D18, M8/X8, DBR=$06, native decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
39:9259   8   8   DEC $39           ; The 60-count entrance expires on the 61st room visit.
39:925B   8   8   BNE $39:926A
39:925D   8   8   LDA #$03
39:925F   8   8   STA $1F18
39:9262   8   8   LDA #$04
39:9264   8   8   STA $02
39:9266   8   8   JSL $00B1DC       ; Set three receives eight admissions from here.
39:926A   8   8   RTS
```

### 39:926B

First active pass after resource retirement.

```asm
; Source    M   X   Instruction       Interpretation
39:926B   8   8   LDA $0040
39:926E   8   8   BNE $39:926A
39:9270   8   8   JSL $02E15C       ; Record loads HP 64 and receiver $21.
39:9274   8   8   LDA $27
39:9276   8   8   LSR A
39:9277   8   8   STA $7FCFFC       ; Store 32 once. It remains 32 across both the controlled survival and the death checks.
39:927B   8   8   JSL $02E13F
39:927F   8   8   LDA $11
39:9281   8   8   STA $38
39:9283   8   8   LDA $28
39:9285   8   8   STA $1F57
```

### 39:96B7

Attempt the first segment only at path index eight with a clear latch.

```asm
; Source    M   X   Instruction       Interpretation
39:96B7   8   8   REP #$20
39:96B9  16   8   LDA $3E
39:96BB  16   8   BNE $39:96C9      ; A previous attempt blocks this case.
39:96BD  16   8   LDA $34
39:96BF  16   8   CMP #$0008
39:96C2  16   8   BNE $39:96C9
39:96C4  16   8   JSR $96CC         ; First allocation at room visit 84. M16 on call and M8 on return.
```

### 39:96C7

Post-search latch.

```asm
; Source    M   X   Instruction       Interpretation
39:96C7   8   8   INC $3E           ; The byte increment is unconditional even on exhaustion. A newly freed slot cannot cause a retry here.
39:96C9   8   8   SEP #$20
39:96CB   8   8   RTS
```

### 39:9654

Each dependent request comes from its predecessor.

```asm
; Source    M   X   Instruction       Interpretation
39:9654   8   8   LDA $3E
39:9656   8   8   BEQ $39:9674      ; Only a nonzero predecessor link arms this trigger.
39:9658   8   8   REP #$20
39:965A  16   8   LDA $39
39:965C  16   8   SEC
39:965D  16   8   SBC #$0005
39:9660  16   8   CMP #$0008        ; After subtracting five the comparison requires eight. Each new link follows after 13 visits.
39:9663  16   8   BNE $39:9674
39:9665  16   8   SEP #$20
39:9667   8   8   LDA $3B
39:9669   8   8   CMP #$05
39:966B   8   8   BEQ $39:9674      ; Ordinal five takes the exit without allocating.
39:966D   8   8   JSR $96CC
39:9670   8   8   REP #$20
39:9672  16   8   STZ $3E           ; For earlier ordinals clear the link even on failure.
39:9674  16   8   SEP #$20
39:9676   8   8   RTS
```

### 39:96CC

Shared helper, M16 on the head call or M8 from a follower.

```asm
; Source    M   X   Instruction       Interpretation
39:96CC  16   8   REP #$10          ; The main allocator returns M8/X16 and Z indicates success.
39:96CE  16  16   JSL $02D8A7
```

### 39:96D2

Initialize the next link only on success.

```asm
; Source    M   X   Instruction       Interpretation
39:96D2   8  16   BNE $39:9711      ; A later free slot cannot rescue either already-consumed request.
39:96D4   8  16   INC $0000,X
39:96D7   8  16   LDA #$27
39:96D9   8  16   STA $000A,X
39:96DC   8  16   LDA #$06
39:96DE   8  16   STA $0002,X
39:96E1   8  16   LDA $3B
39:96E3   8  16   INC A
39:96E4   8  16   STA $003B,X       ; Ordinals one through five at $0D58, $0D98, $0DD8, $0E18 and $0E58.
39:96E7   8  16   LDA #$01
39:96E9   8  16   STA $000B,X
39:96EC   8  16   REP #$20
39:96EE  16  16   LDA $05
39:96F0  16  16   STA $0005,X
39:96F3  16  16   LDA $08
39:96F5  16  16   STA $0008,X
39:96F8  16  16   LDA $3C
39:96FA  16  16   STA $003C,X       ; All five inherit the original head address.
39:96FD  16  16   TDC
39:96FE  16  16   STA $003E,X       ; Keep the direct predecessor separately.
39:9701  16  16   SEP #$20
39:9703   8  16   LDA $7FCD90
39:9707   8  16   STA $0005,X
39:970A   8  16   LDA $7FCEB0
39:970E   8  16   STA $0008,X
39:9711   8  16   SEP #$30          ; Both widths return to eight.
39:9713   8   8   RTS
```

### 39:9362

Action and submission precede the head damage check.

```asm
; Source    M   X   Instruction       Interpretation
39:9362   8   8   LDX $02
39:9364   8   8   JSR ($93A5,X)
39:9367   8   8   LDA $00
39:9369   8   8   BEQ $39:9380
39:936B   8   8   JSR $97FF         ; The head and four already visible segments reach queues on t=0.
39:936E   8   8   LDA $02
39:9370   8   8   CMP #$08
39:9372   8   8   BEQ $39:9380      ; Segments now in offset eight skip the combat calls.
39:9374   8   8   JSL $04CB74       ; Column zero costs three HP on this head.
39:9378   8   8   BMI $39:9390      ; Lethal result from HP three or one. HP four is the survival control.
39:937A   8   8   BNE $39:9381
39:937C   8   8   JSL $04CB31
39:9380   8   8   RTS
```

### 39:9381

Nonlethal branch.

```asm
; Source    M   X   Instruction       Interpretation
39:9381   8   8   LDA #$21          ; 96-count flash with the same receiver row.
39:9383   8   8   JSL $018000
39:9387   8   8   LDA #$60
39:9389   8   8   STA $37
39:938B   8   8   LDA #$0E
39:938D   8   8   TRB $11
39:938F   8   8   RTS
```

### 39:9390

Head hit.

```asm
; Source    M   X   Instruction       Interpretation
39:9390   8   8   LDA #$7F
39:9392   8   8   STA $1F45         ; Both $1F45 and $1F4F receive $7F.
39:9395   8   8   STA $1F4F
39:9398   8   8   LDA #$04
39:939A   8   8   STA $01           ; The later records read mode four immediately.
39:939C   8   8   STZ $02
39:939E   8   8   STZ $03
39:93A0   8   8   STZ $34           ; The marker low byte is zero until hiding.
39:93A2   8   8   STZ $3B
39:93A4   8   8   RTS
```

### 39:952D

Segment follows the head until the lethal visit.

```asm
; Source    M   X   Instruction       Interpretation
39:952D   8   8   REP #$10
39:952F   8  16   LDX $3C
39:9531   8  16   LDA $0001,X       ; Read mode from the common head link, not the direct predecessor.
39:9534   8  16   CMP #$04
39:9536   8  16   BEQ $39:9541      ; Every live link sees mode four before its timer setup on t=0.
39:9538   8  16   SEP #$10
39:953A   8   8   JSR $9615
39:953D   8   8   JSR $9794
39:9540   8   8   RTS
```

### 39:9541

All five start the same countdown.

```asm
; Source    M   X   Instruction       Interpretation
39:9541   8   8   SEP #$10          ; Store 40, change to action eight and return without a decrement.
39:9543   8   8   LDA #$28
39:9545   8   8   STA $39
39:9547   8   8   LDA #$08
39:9549   8   8   STA $02
39:954B   8   8   RTS
```

### 39:954C

Segment retirement path.

```asm
; Source    M   X   Instruction       Interpretation
39:954C   8   8   DEC $39
39:954E   8   8   BNE $39:957D      ; Nine remain on t=31. The restricted pass prevents this decrement on t=32..91.
39:9550   8   8   INC $39           ; Keep the timer at one after it first reaches zero on t=100.
39:9552   8   8   REP #$20
39:9554  16   8   STZ $0000
39:9557  16   8   STZ $0002
39:955A  16   8   LDA #$0010
39:955D  16   8   STA $0004
39:9560  16   8   STA $0006
39:9563  16   8   SEP #$20
39:9565   8   8   LDA #$1F
39:9567   8   8   STA $0008         ; Filter mask $1F permits the allocation path only every 32 clock ticks.
39:956A   8   8   JSL $04D6FB       ; Five calls on each of 483 visits. Only 75 reach the allocator in this fixture.
39:956E   8   8   REP #$10
39:9570   8  16   LDX $3C
39:9572   8  16   LDA $0034,X       ; A nonzero byte is enough. At 582 the main slot has already set it to one.
39:9575   8  16   SEP #$10
39:9577   8   8   BEQ $39:957D
39:9579   8   8   JSL $02D928       ; Remove all five in this pass before checking their usual queue eligibility.
39:957D   8   8   RTS
```

### 04:D6FB

The filter is inside the requested helper.

```asm
; Source    M   X   Instruction       Interpretation
04:D6FB   8   8   PHP
04:D6FC   8   8   SEP #$30
04:D6FE   8   8   LDA $09CC
04:D701   8   8   BIT #$0F          ; The independent command path uses the 16-visit clock gate.
04:D703   8   8   BNE $04:D713
04:D705   8   8   JSL $04BE35
04:D709   8   8   AND #$01
04:D70B   8   8   TAX
04:D70C   8   8   LDA $B471,X
04:D70F   8   8   JSL $018000
04:D713   8   8   LDA $09CC
04:D716   8   8   BIT $0008         ; AND for flags only. Test the byte supplied in $0008.
04:D719   8   8   BNE $04:D755      ; On a nonzero masked result skip placement.
04:D71B   8   8   REP #$20
04:D71D  16   8   JSL $04BE35
04:D721  16   8   AND $0004         ; Mask $0010 supplies either zero or 16 for the first displacement.
04:D724  16   8   STA $0004
04:D727  16   8   LDA $05
04:D729  16   8   CLC
04:D72A  16   8   ADC $0000
04:D72D  16   8   CLC
04:D72E  16   8   ADC $0004
04:D731  16   8   STA $0000
04:D734  16   8   JSL $04BE35
04:D738  16   8   AND $0006         ; Same two choices for the second displacement.
04:D73B  16   8   STA $0006
04:D73E  16   8   LDA $08
04:D740  16   8   CLC
04:D741  16   8   ADC $0002
04:D744  16   8   CLC
04:D745  16   8   ADC $0006
04:D748  16   8   STA $0002
04:D74B  16   8   LDA #$0508
04:D74E  16   8   STA $0004
04:D751  16   8   JSL $04D6AE       ; Only visits 128,160,...,576 from this caller reach the allocator.
```

### 04:D6AE

Small-record request after both displacement calculations.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE   8   8   PHP
04:D6AF   8   8   REP #$10
04:D6B1   8  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; The prior smoke sweep may have freed headers.
04:D6B7   8  16   BNE $04:D6DE
04:D6B9   8  16   INC $0000,X       ; All five calls at each admitted clock find space here.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; The packed word $0508 selects group eight and subtype five.
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X
```

### 39:94C1

Head defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
39:94C1   8   8   LDX $3B           ; Three even offsets indexed by the head byte formerly zero.
39:94C3   8   8   JSR ($94C7,X)
39:94C6   8   8   RTS
```

### 39:94CD

First defeat visit.

```asm
; Source    M   X   Instruction       Interpretation
39:94CD   8   8   STZ $00CB
39:94D0   8   8   STZ $00CC
39:94D3   8   8   STZ $00CD
39:94D6   8   8   LDA #$02
39:94D8   8   8   STA $3B
39:94DA   8   8   LDA #$01
39:94DC   8   8   STA $0B           ; Use subtype one during the worker.
39:94DE   8   8   LDA #$1E
39:94E0   8   8   STA $39           ; 30 future decrements. No immediate player hold after the hit.
39:94E2   8   8   LDA $38
39:94E4   8   8   TSB $11
39:94E6   8   8   JSL $02D636
39:94EA   8   8   RTS
```

### 39:94EB

Read before subtracting.

```asm
; Source    M   X   Instruction       Interpretation
39:94EB   8   8   LDA $39           ; t=31 reaches zero but does not yet enter the worker.
39:94ED   8   8   BEQ $39:94F3
39:94EF   8   8   DEC $39
39:94F1   8   8   BRA $39:94E6
```

### 39:94F3

Common worker from t=32.

```asm
; Source    M   X   Instruction       Interpretation
39:94F3   8   8   JSL $3FE1C9
39:94F7   8   8   LDA $34           ; Unlike the segment test, this load requires a negative result.
39:94F9   8   8   BMI $39:94FC      ; On 674 enter the release tail without another visit.
39:94FB   8   8   RTS
```

### 39:94FC

Tail on t=674.

```asm
; Source    M   X   Instruction       Interpretation
39:94FC   8   8   LDA #$04
39:94FE   8   8   STA $3B
39:9500   8   8   LDA #$01
39:9502   8   8   JSL $04D5E5       ; Row one of the item service. The specific control reaches $04:D61A.
39:9506   8   8   LDA #$19
39:9508   8   8   JSL $0084BC
39:950C   8   8   JSL $04D1EF       ; Post $80 before clearing encounter bits and the record.
39:9510   8   8   STZ $0B
39:9512   8   8   REP #$10
39:9514   8  16   LDX #$00A0
39:9517   8  16   LDY #$001C
39:951A   8  16   JSL $01804A       ; Palette row $1C with 16-bit indexes.
39:951E   8  16   SEP #$10
39:9520   8   8   STZ $1F2C
39:9523   8   8   LDA #$81          ; The next state is already in the fall-through path.
39:9525   8   8   TRB $1F5F
39:9528   8   8   JSL $02D928       ; Retire the head without a stage victory signal.
39:952C   8   8   RTS
```

### 04:D5E5

Item row one for the sampled RNG history.

```asm
; Source    M   X   Instruction       Interpretation
04:D5E5   8   8   ASL A
04:D5E6   8   8   ASL A
04:D5E7   8   8   ASL A
04:D5E8   8   8   DEC A
04:D5E9   8   8   TAX
04:D5EA   8   8   JSL $04BE35       ; The resulting RNG word is $5105.
04:D5EE   8   8   INX
04:D5EF   8   8   SEC
04:D5F0   8   8   SBC $B473,X       ; Row starts with zero then 60. The supplied low byte five borrows on the second subtraction.
04:D5F3   8   8   BCS $04:D5EE
04:D5F5   8   8   TXA
04:D5F6   8   8   AND #$07
04:D5F8   8   8   ASL A
04:D5F9   8   8   TAX
04:D5FA   8   8   JMP ($D5FD,X)     ; Use program-bank word one.
```

### 04:D61A

Selected local item subtype.

```asm
; Source    M   X   Instruction       Interpretation
04:D61A   8   8   LDA #$02          ; Pass two to the item creator.
04:D61C   8   8   JMP $D626
```

### 04:D626

Item creation with a free first record.

```asm
; Source    M   X   Instruction       Interpretation
04:D626   8   8   REP #$10
04:D628   8  16   STA $0000
04:D62B   8  16   JSL $02D83F       ; Search the separate $30-byte pool.
04:D62F   8  16   BNE $04:D64D
04:D631   8  16   INC $0000,X
04:D634   8  16   LDA #$02
04:D636   8  16   STA $000A,X       ; ID two, subtype two in $1518.
04:D639   8  16   LDA $0000
04:D63C   8  16   STA $000B,X
04:D63F   8  16   REP #$20
04:D641  16  16   LDA $05
04:D643  16  16   STA $0005,X
04:D646  16  16   LDA $08
04:D648  16  16   STA $0008,X       ; The actual head origin at retirement is (2759,829).
04:D64B  16  16   SEP #$20
04:D64D   8  16   SEP #$10
04:D64F   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-actor-27.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-shared-05b050.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- Regression. Use original foreground row eight, placement #49 (2768,880), camera (2560,768), player (2610,927), DBR=$06 and $09D6=$0D37. Admit set three from visit 61. After the eight grants the head enters combat on 69. Run the enemy and small effect sweeps through 138 with pending player requests. The five records start on 84,97,110,123,136. A separate last-slot control fills every header, then frees one immediately after the failed request. No retry occurs at the same trigger. Re-arming the isolated guard permits one last-slot creation. Ordinals three and five differ in whether the predecessor link survives a full pool.
- Hit. Restart $09CC=t and supply a centered column-zero pellet with HP one. The head has already submitted when $04:CF5C executes. Each later segment sees phase four. The first four are visible at that time and the fifth is still at room Y=19, outside the submission range. Actual packed pointers in order are $0F:BDC2, $0F:BF1C and three instances of $0F:BFE9. The first post-hit visit repeats those five pointers. The test keeps the CX4 index fixed at zero and observes the CPU writes.
- Clock. t=32 first worker pass, t=33 player request $98, t=93 job post and hold $9E. The measured status schedule is replayed before the actor. Periodic bursts 94..580, moving smoke 96..336, last head submission 581, hide 582, restored status 614 and final result 674. The follower countdown skips t=32..91 because the worker restricts the later entries on the same pass. At 92 it resumes with eight remaining. All five retire at 582. Across t=100..582 inclusive the 2,415 service calls contain 150 command-gate entries and 75 successful small allocations. The last group is at 576.
- End. With no unrelated RNG steps, no combat after t=0 and a free first item slot, t=674 yields a type-two subtype-two item. The next supplied player visit resumes at $00/02. No $1F36 signal. This is one deterministic history. It does not predict the normal item across seeds, door state, possible pickup or the timing of a rendered image.
- XSharp. There is no named Worm Seeker-R registration in the reviewed X3 boss and enemy registries. The segment mark, frozen interval and filtered spawns are independent of the primary retirement counter. The engine integration should compare the real primary and child update order and item capacity before assuming the same visible effects.
