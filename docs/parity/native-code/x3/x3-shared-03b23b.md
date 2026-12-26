# X3 — Stage $0B room $5B, Zero's intervention and the saber grant

$03:B23B (headerless file offset $01B23B). The actor does not own the reward. After the additional pursuit, fixed record $0CC8 reads the marker in a retired enemy record and keeps the room active until X arrives. A held dialogue and departure precede both HP recovery and the ownership bits. test_x3_miniboss_defeat.py compares X to the alternate-character route, continuing the actor, $26 link and stock listings. Time zero is a supplied one-HP hit. These are CPU visits with declared task grants and a fixed camera, without a whole-stage replay.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Main record | +$3B | 1 | Pursuit offsets eight and ten precede the delay only for a nonzero player selector. | `08:9331`, `08:95E6`, `08:95FE`, `08:9613`, `08:96AB` |
| Main record | +$34 | 1 | Marker zero, one on hiding and $FF on the terminal result. The byte outlives the header. | `08:962F`, `01:FB07`, `03:B2AB` |
| Fixed record $0CC8 | +$01 | 1 | Phase $0E is the owner of this event. The ID used for dispatch stays one outside the match scan. | `04:DC99`, `03:A822` |
| Fixed record $0CC8 | +$02 | 1 | Even actions zero through $10. The actor can continue to run under the restricted scan because the header is negative. | `04:DCA4`, `03:B224`, `03:B29E`, `03:B2B9`, `03:B335`, `03:BAEE`, `03:B1FD`, `03:A9D6`, `03:A9FA` |
| Fixed record $0CC8 | +$1E | 2 | First live ID $5B address. Subsequent reads trust it even if its header is zero or the ID changes. | `03:B261`, `03:B266`, `03:B2A9` |
| Fixed record $0CC8 | +$3C | 1 | Counter of negative marker reads. Initialization and the first script do not spend it. | `03:B24E`, `03:B2B2` |
| Player and global WRAM | $0A8E | 1 | Player +$B6. The alternate selector two changes to zero before arrival. | `08:95F7`, `08:965B`, `03:B2F1`, `04:AD0E` |
| Player and global WRAM | $09FF | 1 | Current HP. Forced to one before the fixed story sequence, later restored from $0A95. | `08:96F7`, `03:B341`, `03:B344` |
| Player and global WRAM | $1FB2 | 1 | Only the alternate completion ORs in $C0 here. Bit seven enables the ordinary X saber stock. | `03:B34F`, `04:AD16` |
| Player $09D8 | +$B7 | 1 | The isolated maximum-charge case copies the entire merged flag byte into player storage. | `04:AD1B` |
| Global WRAM | $1F27 | 1 | Incremented during X arrival. Cleared only by the finishing action in this interval. | `03:B2BD`, `03:B352` |
| Global WRAM | $1F5F | 1 | Bit zero stays set through the main retirement in the alternate case. X clears it in the main actor instead. | `08:9655`, `08:9668`, `03:B366` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:95EB` | `F7 95` | `08` | `08:95F7` | `08:95E8` | Player test. |
| `08:95ED` | `23 96` | `08` | `08:9623` | `08:95E8` | Wait then run the worker. |
| `08:95EF` | `3D 96` | `08` | `08:963D` | `08:95E8` | 60-count tail. |
| `08:95F1` | `71 96` | `08` | `08:9671` | `08:95E8` | Retirement. |
| `08:95F3` | `75 96` | `08` | `08:9675` | `08:95E8` | Steer toward the reference height. |
| `08:95F5` | `B8 96` | `08` | `08:96B8` | `08:95E8` | Pursue and check the floor. |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA48` | Fixed ID one. |
| `03:A835` | `1C B2` | `03` | `03:B21C` | `03:A824` | Fixed phase $0E. |
| `03:B229` | `3B B2` | `03` | `03:B23B` | `03:B226` | Save the body address. |
| `03:B22B` | `97 B2` | `03` | `03:B297` | `03:B226` | Wait for pose. |
| `03:B22D` | `A7 B2` | `03` | `03:B2A7` | `03:B226` | Count negative markers. |
| `03:B22F` | `18 B3` | `03` | `03:B318` | `03:B226` | Wait for X. |
| `03:B231` | `D1 BA` | `03` | `03:BAD1` | `03:B226` | Wait on dialogue. |
| `03:B233` | `FD B1` | `03` | `03:B1FD` | `03:B226` | Change group. |
| `03:B235` | `CF A9` | `03` | `03:A9CF` | `03:B226` | Wait for sign. |
| `03:B237` | `EE A9` | `03` | `03:A9EE` | `03:B226` | Fly out. |
| `03:B239` | `3D B3` | `03` | `03:B33D` | `03:B226` | Restore, grant and retire. |
| `08:9304` | `74 CB 04` | encoded | `04:CB74` | `08:9303` | Incoming shot scan. |
| `08:962C` | `C9 E1 3F` | encoded | `3F:E1C9` | `08:962B` | Common asynchronous effects. |
| `08:96E0` | `F7 C0 04` | encoded | `04:C0F7` | `08:96DF` | Original terrain. |
| `08:96FD` | `97 DC 04` | encoded | `04:DC97` | `08:96FC` | Create fixed event. |
| `08:9672` | `28 D9 02` | encoded | `02:D928` | `08:9671` | Erase only the header and a few fields. |
| `00:DA7B` | `22 A8 03` | encoded | `03:A822` | `00:DA7A` | Fixed dispatch. |
| `03:B25B` | `B3 D3 04` | encoded | `04:D3B3` | `03:B25A` | Select matching main records. |
| `03:B286` | `81 8E 04` | encoded | `04:8E81` | `03:B285` | Reset the old player charge. |
| `03:B2C6` | `CC E5 00` | encoded | `00:E5CC` | `03:B2C5` | Player motion initialization with D temporarily changed. |
| `03:B2F8` | `D0 B6 04` | encoded | `04:B6D0` | `03:B2F7` | Refresh appearance after switching to X. |
| `03:B332` | `B1 FC 02` | encoded | `02:FCB1` | `03:B331` | Dialogue $4D. |
| `03:A9EF` | `12 D8 02` | encoded | `02:D812` | `03:A9EE` | Departure integration. |
| `03:B370` | `EF D1 04` | encoded | `04:D1EF` | `03:B36F` | Release before the same player sweep. |
| `03:B35E` | `0B 89` | `06` | `06:890B` | `03:B35D` | Stage-indexed request. The tested $0B byte is $17. Only command selection is considered. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9303

Actor $5B after its patrol action. D=$0D18, DBR=$06, M8/X8, decimal clear.

```asm
; Source    M   X   Instruction       Interpretation
08:9303   8   8   JSL $04CB74       ; Column zero costs two HP here. Negative accepts the supplied hit. A surviving three-HP control retains one HP.
08:9307   8   8   BMI $08:9329
08:9309   8   8   BNE $08:9315
08:930B   8   8   LDA $27
08:930D   8   8   BEQ $08:9329
08:930F   8   8   JSL $04CB31       ; No player contact call after either accepted result.
08:9313   8   8   BRA $08:9337
```

### 08:9329

Negative weapon result.

```asm
; Source    M   X   Instruction       Interpretation
08:9329   8   8   LDA #$04
08:932B   8   8   STA $01
08:932D   8   8   STZ $02
08:932F   8   8   STZ $03
08:9331   8   8   STZ $3B           ; Clear local defeat index before reading the player selector.
08:9333   8   8   JSL $04D1CA       ; Player hold consumed on t=1.
08:9337   8   8   LDA $01
08:9339   8   8   STA $1F54
08:933C   8   8   LDA $02
08:933E   8   8   STA $1F55
08:9341   8   8   LDA $03
08:9343   8   8   STA $1F56
08:9346   8   8   JSL $02D636       ; The first pointer captured in both contexts is $11:8F9E.
08:934A   8   8   JML $04B94A
```

### 08:95E6

Actor defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:95E6   8   8   LDX $3B           ; Use even byte offsets in the bank $08 table.
08:95E8   8   8   JMP ($95EB,X)
```

### 08:95F7

Time one for the alternate character.

```asm
; Source    M   X   Instruction       Interpretation
08:95F7   8   8   LDA $0A8E
08:95FA   8   8   BEQ $08:9608      ; X skips the pursuit.
08:95FC   8   8   LDA #$08
08:95FE   8   8   STA $3B           ; The supplied selector two enters offset eight and restarts image zero.
08:9600   8   8   LDA #$00
08:9602   8   8   JSL $04B967
08:9606   8   8   BRA $08:961B
```

### 08:9608

Common delay.

```asm
; Source    M   X   Instruction       Interpretation
08:9608   8   8   STZ $00CB
08:960B   8   8   STZ $00CC
08:960E   8   8   STZ $00CD
08:9611   8   8   LDA #$02
08:9613   8   8   STA $3B           ; Enter two on t=1 for X or t=294 for Zero in this trace.
08:9615   8   8   STA $0B
08:9617   8   8   LDA #$1E
08:9619   8   8   STA $39           ; Start at 30 and submit without decrement.
08:961B   8   8   LDA $38
08:961D   8   8   TSB $11
08:961F   8   8   JML $02D636
```

### 08:9623

Probe before decrement.

```asm
; Source    M   X   Instruction       Interpretation
08:9623   8   8   LDA $39           ; The service starts 31 visits after entering the delay.
08:9625   8   8   BEQ $08:962B
08:9627   8   8   DEC $39
08:9629   8   8   BRA $08:961F
```

### 08:962B

Both paths drive the shared worker.

```asm
; Source    M   X   Instruction       Interpretation
08:962B   8   8   JSL $3FE1C9       ; The positive marker hides the body but does not start the tail.
08:962F   8   8   LDA $34
08:9631   8   8   BMI $08:9634
08:9633   8   8   RTL
```

### 08:9634

The sign is set.

```asm
; Source    M   X   Instruction       Interpretation
08:9634   8   8   LDA #$04          ; The separate 60-count wait starts at 674 or 967.
08:9636   8   8   STA $3B
08:9638   8   8   LDA #$3C
08:963A   8   8   STA $39
08:963C   8   8   RTL
```

### 08:963D

Retire the main body after the wait.

```asm
; Source    M   X   Instruction       Interpretation
08:963D   8   8   DEC $39
08:963F   8   8   BNE $08:963C
08:9641   8   8   REP #$10
08:9643   8  16   LDX #$00A0
08:9646   8  16   LDY #$001C
08:9649   8  16   JSL $01804A       ; Restore the palette row with X and Y words.
08:964D   8  16   SEP #$10
08:964F   8   8   LDA #$06
08:9651   8   8   STA $3B
08:9653   8   8   LDA #$80
08:9655   8   8   TRB $1F5F         ; Clear the high bit only.
08:9658   8   8   STZ $1F2C
08:965B   8   8   LDA $0A8E
08:965E   8   8   BEQ $08:9662      ; X resumes immediately. Zero skips the release because the fixed actor remains.
08:9660   8   8   BRA $08:9671
```

### 08:9662

Direct release for X or retirement only when entering at $9671.

```asm
; Source    M   X   Instruction       Interpretation
08:9662   8   8   JSL $04D1EF       ; Post $80 on 734 in the X control.
08:9666   8   8   LDA #$81
08:9668   8   8   TRB $1F5F
08:966B   8   8   LDA #$17
08:966D   8   8   JSL $0084BC
08:9671   8   8   JML $02D928       ; The common eraser leaves +$34 intact. The fixed owner continues to read that byte.
```

### 08:9675

Approach world Y=$0740.

```asm
; Source    M   X   Instruction       Interpretation
08:9675   8   8   JSR $972E
08:9678   8   8   REP #$20
08:967A  16   8   LDA $08
08:967C  16   8   CMP #$0742
08:967F  16   8   BPL $08:968F      ; Y at or above $0742 numerically takes the subtraction path.
08:9681  16   8   CMP #$073E
08:9684  16   8   BPL $08:96A3      ; Values $073E..0741 start the pursuit. In this room the sampled Y is $0740.
08:9686  16   8   JSL $04BE35
08:968A  16   8   AND #$0003
08:968D  16   8   BRA $08:969A
```

### 08:96A3

Start the pursuit.

```asm
; Source    M   X   Instruction       Interpretation
08:96A3  16   8   SEP #$20          ; t=2. Compute the first velocity toward the player and keep advancing the image.
08:96A5   8   8   JSL $02E13F
08:96A9   8   8   LDA #$0A
08:96AB   8   8   STA $3B
08:96AD   8   8   JSR $9706
08:96B0   8   8   JSL $04B94A
08:96B4   8   8   JML $02D636
```

### 08:96B8

Travel and periodic direction choice.

```asm
; Source    M   X   Instruction       Interpretation
08:96B8   8   8   JSR $972E
08:96BB   8   8   JSL $02D78E       ; Integrate before choosing the next direction.
08:96BF   8   8   LDA $3A
08:96C1   8   8   INC $3A
08:96C3   8   8   AND #$03
08:96C5   8   8   BNE $08:96DF      ; Only every fourth visit reaches the choice.
08:96C7   8   8   JSL $04BE35
08:96CB   8   8   STA $0000
08:96CE   8   8   AND #$03          ; Nonzero low pair chooses the player-relative vector instead of the five-bit random index.
08:96D0   8   8   BNE $08:96DC
08:96D2   8   8   LDA $0000
08:96D5   8   8   AND #$1F
08:96D7   8   8   JSR $970A
08:96DA   8   8   BRA $08:96DF
```

### 08:96DC

Floor effect on the alternate path.

```asm
; Source    M   X   Instruction       Interpretation
08:96DC   8   8   JSR $9706
08:96DF   8   8   JSL $04C0F7       ; Resolve original stage terrain after movement. Contact occurs at (2610,1949) for the supplied seed.
08:96E3   8   8   LDA $2B
08:96E5   8   8   BEQ $08:9703
08:96E7   8   8   BIT #$03
08:96E9   8   8   BEQ $08:96EF
08:96EB   8   8   STZ $1A
08:96ED   8   8   STZ $1B
08:96EF   8   8   LDA $2B
08:96F1   8   8   BIT #$04
08:96F3   8   8   BEQ $08:9703      ; Only floor bit two takes the next stores.
08:96F5   8   8   LDA #$01
08:96F7   8   8   STA $09FF         ; Write one to current player HP. There is no HP calculation or weapon scan here.
08:96FA   8   8   LDA #$0E
08:96FC   8   8   JSL $04DC97       ; Start fixed actor phase $0E before entering the ordinary delay.
08:9700   8   8   JMP $9608
```

### 04:DC97

Install fixed ID one after its own pass.

```asm
; Source    M   X   Instruction       Interpretation
04:DC97   8   8   SEP #$30
04:DC99   8   8   STA $0CC9         ; The phase is the supplied accumulator byte.
04:DC9C   8   8   DEC $0CC8         ; A previously clear header becomes $FF. Old value one would instead produce zero.
04:DC9F   8   8   LDA #$01
04:DCA1   8   8   STA $0CD2
04:DCA4   8   8   STZ $0CCA         ; Both local state bytes start at zero.
04:DCA7   8   8   STZ $0CCB
04:DCAA   8   8   RTL
```

### 00:DA40

Ordinary fixed pass on the following visit.

```asm
; Source    M   X   Instruction       Interpretation
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; D=$0CC8. The case uses the ordinary scan first, then the negative-header route while $1F27 is set.
00:DA44   8   8   LDA $0A
00:DA46   8   8   ASL A
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; ID one calls the local veneer.
00:DA4B   8   8   SEP #$30
00:DA4D   8   8   RTS
```

### 00:DA7A

Bank switch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7A   8   8   JSL $03A822       ; The long call keeps the record in D and DBR=$06.
00:DA7E   8   8   RTS
```

### 03:A822

Fixed phase table.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01           ; Phase $0E selects $B21C.
03:A824   8   8   JMP ($A827,X)
```

### 03:B21C

Fixed owner receives control.

```asm
; Source    M   X   Instruction       Interpretation
03:B21C   8   8   LDA #$07
03:B21E   8   8   STA $1F4F         ; Republish seven to both locks before the action. The final action clears both.
03:B221   8   8   STA $1F45
03:B224   8   8   LDX $02
03:B226   8   8   JMP ($B229,X)     ; Nine offsets from zero through $10.
```

### 03:B23B

First fixed visit, t=295.

```asm
; Source    M   X   Instruction       Interpretation
03:B23B   8   8   STZ $09E6         ; Remove player visibility byte before copying the original coordinates.
03:B23E   8   8   REP #$20
03:B240  16   8   LDA $09DD
03:B243  16   8   STA $05
03:B245  16   8   LDA $09E0
03:B248  16   8   STA $08
03:B24A  16   8   SEP #$20
03:B24C   8   8   LDA #$78
03:B24E   8   8   STA $3C           ; 120 negative-marker reads will be required.
03:B250   8   8   JSR $BB49
03:B253   8   8   JSR $BAA9         ; Initialize the fixed appearance and advance +$02 by two.
03:B256   8   8   LDA #$5B
03:B258   8   8   STA $0A           ; Temporary ID $5B for the match scan, restored to one at $B26A.
03:B25A   8   8   JSL $04D3B3       ; The current main slot is still occupied when the search runs.
03:B25E   8   8   LDA $0000
03:B261   8   8   STA $1E
03:B263   8   8   LDA $0001
03:B266   8   8   STA $1F           ; Save the first returned record address. This word starts as $0D18.
03:B268   8   8   LDA #$01
03:B26A   8   8   STA $0A
03:B26C   8   8   REP #$20
03:B26E  16   8   LDA $1E5D
03:B271  16   8   CLC
03:B272  16   8   ADC #$0080
03:B275  16   8   CMP $05
03:B277  16   8   SEP #$20
03:B279   8   8   BMI $03:B281      ; The supplied original player is left of center.
03:B27B   8   8   LDA #$40
03:B27D   8   8   TSB $11
03:B27F   8   8   BRA $03:B285
```

### 03:B281

Finish the initial facing and image selection.

```asm
; Source    M   X   Instruction       Interpretation
03:B281   8   8   LDA #$40
03:B283   8   8   TRB $11
03:B285   8   8   JSL $048E81       ; Clear charge and stock bytes in the player.
03:B289   8   8   INC $0A54         ; Paired increment with the departure decrement.
03:B28C   8   8   LDA #$0D
03:B28E   8   8   JSL $01802B
03:B292   8   8   LDA #$1D
03:B294   8   8   JMP $BB04         ; Use script $1D and queue the fixed record.
```

### 04:D3B3

Find active main records with the caller ID.

```asm
; Source    M   X   Instruction       Interpretation
04:D3B3   8   8   REP #$30
04:D3B5  16  16   LDY #$0000
04:D3B8  16  16   LDX #$0D18
04:D3BB  16  16   LDA $0000,X       ; Test both header bytes at $0D18 through $1098.
04:D3BE  16  16   BEQ $04:D3DA
04:D3C0  16  16   SEP #$20
04:D3C2   8  16   LDA $000A,X
04:D3C5   8  16   CMP $0A           ; Compare only ID at +$0A. No subtype or generation test.
04:D3C7   8  16   REP #$20
04:D3C9  16  16   BNE $04:D3DA
04:D3CB  16  16   TXA
04:D3CC  16  16   STA $0000,Y       ; Write successive word addresses from absolute $0000. The caller reads only the first.
04:D3CF  16  16   TDC
04:D3D0  16  16   STA $002C
04:D3D3  16  16   CPX $002C
04:D3D6  16  16   BEQ $04:D3DA      ; The caller is outside this main pool, so it cannot discount itself.
04:D3D8  16  16   INY
04:D3D9  16  16   INY
04:D3DA  16  16   TXA
04:D3DB  16  16   CLC
04:D3DC  16  16   ADC #$0040
04:D3DF  16  16   TAX
04:D3E0  16  16   CMP #$10D8
04:D3E3  16  16   BCC $04:D3BB
04:D3E5  16  16   SEP #$30          ; Both widths return to eight.
04:D3E7   8   8   RTL
```

### 03:B297

Initial fixed pose.

```asm
; Source    M   X   Instruction       Interpretation
03:B297   8   8   LDA $0F           ; Until the sign appears, advance the old script and resubmit.
03:B299   8   8   BMI $03:B29E
03:B29B   8   8   JMP $BB11
```

### 03:B29E

Begin waiting on the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:B29E   8   8   INC $02           ; Install $1C on visit 300.
03:B2A0   8   8   INC $02
03:B2A2   8   8   LDA #$1C
03:B2A4   8   8   JMP $BB04
```

### 03:B2A7

Count only negative signs at the saved address.

```asm
; Source    M   X   Instruction       Interpretation
03:B2A7   8   8   REP #$10
03:B2A9   8  16   LDX $1E           ; X is 16 bits. No owner-header check before the dereference.
03:B2AB   8  16   LDA $0034,X       ; Load a byte through DBR=$06. Marker one does not count.
03:B2AE   8  16   BPL $03:B2B6
03:B2B0   8  16   SEP #$10
03:B2B2   8   8   DEC $3C           ; 120 decrements at t=968..1087. The final 60 read the freed record.
03:B2B4   8   8   BEQ $03:B2B9
03:B2B6   8   8   JMP $BB11         ; The no-sign branch reaches $BB11 with X16. Its SEP restores byte indexes.
```

### 03:B2B9

Reintroduce X on expiration.

```asm
; Source    M   X   Instruction       Interpretation
03:B2B9   8   8   INC $02
03:B2BB   8   8   INC $02
03:B2BD   8   8   INC $1F27         ; Restrict enemy updates before issuing player arrival.
03:B2C0   8   8   PHD
03:B2C1   8   8   PEA $09D8
03:B2C4   8   8   PLD
03:B2C5   8   8   JSL $00E5CC       ; D temporarily names $09D8 for the stage and checkpoint motion fields.
03:B2C9   8   8   PLD
03:B2CA   8   8   REP #$30
03:B2CC  16  16   LDA $1E5D
03:B2CF  16  16   CLC
03:B2D0  16  16   ADC #$0080
03:B2D3  16  16   CMP $05
03:B2D5  16  16   BMI $03:B2DC      ; At the midpoint equality follows the plus-48 branch.
03:B2D7  16  16   LDA #$0030
03:B2DA  16  16   BRA $03:B2DF
```

### 03:B2DC

Other horizontal side or continuation after choosing the signed offset.

```asm
; Source    M   X   Instruction       Interpretation
03:B2DC  16  16   LDA #$FFD0        ; Minus 48 for fixed X beyond the midpoint.
03:B2DF  16  16   TAX
03:B2E0  16  16   CLC
03:B2E1  16  16   ADC $05
03:B2E3  16  16   STA $09DD         ; Player X becomes original X plus the selected offset.
03:B2E6  16  16   LDA $1E60
03:B2E9  16  16   STA $09E0         ; Start at camera Y.
03:B2EC  16  16   SEP #$30
03:B2EE   8   8   XBA
03:B2EF   8   8   STA $33
03:B2F1   8   8   STZ $0A8E         ; Clear selector two before the player pass.
03:B2F4   8   8   STZ $1FFF
03:B2F7   8   8   JSL $04B6D0
03:B2FB   8   8   JSL $048E49
03:B2FF   8   8   LDA #$80
03:B301   8   8   TRB $0A7D
03:B304   8   8   TSB $0A9B
03:B307   8   8   LDA #$A2
03:B309   8   8   STA $0A7B         ; Post $A2. The following player update still belongs to this visit.
03:B30C   8   8   INC $09E6
03:B30F   8   8   LDA #$1C
03:B311   8   8   STA $43
03:B313   8   8   LDA #$1F
03:B315   8   8   JMP $BB04         ; The fixed pose switches again.
```

### 03:B318

Wait for player action zero.

```asm
; Source    M   X   Instruction       Interpretation
03:B318   8   8   LDA $09DA
03:B31B   8   8   BNE $03:B339      ; The player finishes landing after this poll on 1116.
03:B31D   8   8   LDA #$40
03:B31F   8   8   TRB $0A41
03:B322   8   8   LDA $11
03:B324   8   8   AND #$40
03:B326   8   8   EOR #$40
03:B328   8   8   TSB $0A41
03:B32B   8   8   JSL $04D1CA       ; On 1117 issue hold before the new player visit.
03:B32F   8   8   LDA #$4D
03:B331   8   8   JSL $02FCB1       ; Attempt message $4D then advance regardless of the return value.
03:B335   8   8   INC $02
03:B337   8   8   INC $02
03:B339   8   8   JML $02D636
```

### 03:BAD1

Window wait shared with other fixed phases.

```asm
; Source    M   X   Instruction       Interpretation
03:BAD1   8   8   LDA $1F3F         ; A set sign blocks advancement. The owner reads before the window sweep.
03:BAD4   8   8   BPL $03:BAEE
03:BAD6   8   8   LDA $1F51
03:BAD9   8   8   BNE $03:BAE2
03:BADB   8   8   LDA $1F50
03:BADE   8   8   CMP #$01
03:BAE0   8   8   BEQ $03:BAE6
03:BAE2   8   8   LDA $0F
03:BAE4   8   8   BEQ $03:BAEA
03:BAE6   8   8   JSL $04B94A
03:BAEA   8   8   JML $02D636
```

### 03:BAEE

Window released.

```asm
; Source    M   X   Instruction       Interpretation
03:BAEE   8   8   INC $02           ; At t=1784 load the saved script selector from +$43.
03:BAF0   8   8   INC $02
03:BAF2   8   8   LDA $43
03:BAF4   8   8   BRA $03:BB04
```

### 03:B1FD

Advance to step $0C.

```asm
; Source    M   X   Instruction       Interpretation
03:B1FD   8   8   INC $02           ; Switch presentation to group $4A and select $7F.
03:B1FF   8   8   INC $02
03:B201   8   8   JSR $BB37
03:B204   8   8   LDA #$11
03:B206   8   8   JSL $01802B
03:B20A   8   8   LDA #$7F
03:B20C   8   8   JMP $BB04
```

### 03:A9CF

Departure marker wait.

```asm
; Source    M   X   Instruction       Interpretation
03:A9CF   8   8   LDA $0F           ; Remain on this script while the sign is clear.
03:A9D1   8   8   BMI $03:A9D6
03:A9D3   8   8   JMP $BB11
```

### 03:A9D6

Launch the departure on t=1793.

```asm
; Source    M   X   Instruction       Interpretation
03:A9D6   8   8   INC $02           ; Velocity $0AA6 upward and selector $7D.
03:A9D8   8   8   INC $02
03:A9DA   8   8   REP #$20
03:A9DC  16   8   LDA #$0AA6
03:A9DF  16   8   STA $1C
03:A9E1  16   8   SEP #$20
03:A9E3   8   8   LDA #$10
03:A9E5   8   8   JSL $01802B
03:A9E9   8   8   LDA #$7D
03:A9EB   8   8   JMP $BB04
```

### 03:A9EE

Motion and visibility.

```asm
; Source    M   X   Instruction       Interpretation
03:A9EE   8   8   JSL $02D812       ; Move until the previous visibility byte clears.
03:A9F2   8   8   LDA $0E
03:A9F4   8   8   BEQ $03:A9FA
03:A9F6   8   8   JML $02D636
```

### 03:A9FA

Departure complete.

```asm
; Source    M   X   Instruction       Interpretation
03:A9FA   8   8   INC $02           ; Select step $10 on t=1812. The grant is on the following visit.
03:A9FC   8   8   INC $02
03:A9FE   8   8   RTL
```

### 03:B33D

Grant, cleanup and same-visit player release.

```asm
; Source    M   X   Instruction       Interpretation
03:B33D   8   8   JSL $04DBA6
03:B341   8   8   LDA $0A95
03:B344   8   8   STA $09FF         ; Restore saved HP from $0A95. The fixture uses 14, distinct from prior HP 16 and forced HP one.
03:B347   8   8   LDY #$5A
03:B349   8   8   JSL $00872F
03:B34D   8   8   LDA #$C0
03:B34F   8   8   TSB $1FB2         ; TSB merges $C0 into $11, giving $D1. It does not assign a fresh $C0.
03:B352   8   8   STZ $1F27
03:B355   8   8   STZ $00           ; Retire the fixed header.
03:B357   8   8   DEC $0A54
03:B35A   8   8   LDX $1FAE
03:B35D   8   8   LDA $890B,X       ; Stage $0B indexes the request byte with DBR=$06.
03:B360   8   8   JSL $0084BC
03:B364   8   8   LDA #$01
03:B366   8   8   TRB $1F5F         ; Release encounter bit zero before removing both locks.
03:B369   8   8   STZ $1F4F
03:B36C   8   8   STZ $1F45
03:B36F   8   8   JML $04D1EF       ; Immediate player update consumes the release and enters $00/02.
```

### 01:FAC4

Effect $26 on the lethal pass.

```asm
; Source    M   X   Instruction       Interpretation
01:FAC4   8   8   REP #$10
01:FAC6   8  16   LDX $1A
01:FAC8   8  16   LDA $0001,X
01:FACB   8  16   CMP #$04
01:FACD   8  16   BNE $01:FAD1
01:FACF   8  16   STA $01           ; The existing helper in $1818 adopts the phase it reads from $0D18.
01:FAD1   8  16   LDA $0011,X
01:FAD4   8  16   STA $11
01:FAD6   8  16   REP #$20
01:FAD8  16  16   LDA $0005,X
01:FADB  16  16   STA $05
01:FADD  16  16   LDA $0008,X
01:FAE0  16  16   STA $08
01:FAE2  16  16   SEP #$30
01:FAE4   8   8   JSL $02D636       ; This sweep comes after the main slot.
01:FAE8   8   8   JML $04B94A
```

### 01:FAEC

Linked helper on later sweeps.

```asm
; Source    M   X   Instruction       Interpretation
01:FAEC   8   8   REP #$30
01:FAEE  16  16   LDX $1A
01:FAF0  16  16   LDA $0005,X
01:FAF3  16  16   STA $05
01:FAF5  16  16   LDA $0008,X
01:FAF8  16  16   STA $08
01:FAFA  16  16   SEP #$20
01:FAFC   8  16   LDA $0011,X
01:FAFF   8  16   STA $11
01:FB01   8  16   LDA $003B,X
01:FB04   8  16   STA $0000
01:FB07   8  16   LDA $0034,X       ; The positive marker suppresses submissions, zero keeps the link and negative frees it.
01:FB0A   8  16   SEP #$10
01:FB0C   8   8   BMI $01:FB20      ; Retire on 674 for X or 967 on the alternate path.
01:FB0E   8   8   BEQ $01:FB11
01:FB10   8   8   RTL
```

### 01:FB11

Only the pursuit advances the linked script.

```asm
; Source    M   X   Instruction       Interpretation
01:FB11   8   8   LDA $0000         ; For the controlled alternate route the call runs on all visits 1..293.
01:FB14   8   8   CMP #$08
01:FB16   8   8   BMI $01:FB1C
01:FB18   8   8   JSL $04B94A
01:FB1C   8   8   JML $02D636
```

### 01:FB20

Release link.

```asm
; Source    M   X   Instruction       Interpretation
01:FB20   8   8   JML $02D928       ; The main body remains for another 60 visits.
```

### 04:ACF8

Separate maximum-charge increment using the actual post-event ownership byte.

```asm
; Source    M   X   Instruction       Interpretation
04:ACF8   8   8   LDA #$20
04:ACFA   8   8   TSB $AC
04:ACFC   8   8   INC $57
04:ACFE   8   8   LDA $57
04:AD00   8   8   CMP #$C8
04:AD02   8   8   BCC $04:AD27      ; Start with count 199. The increment reaches 200.
04:AD04   8   8   LDA #$0A
04:AD06   8   8   STA $58
04:AD08   8   8   LDA #$02
04:AD0A   8   8   STA $8E
04:AD0C   8   8   STA $8F
04:AD0E   8   8   LDA $B6
04:AD10   8   8   BNE $04:AD1B      ; The rescued character is X, so the ordinary ownership gate applies.
04:AD12   8   8   LDA $33
04:AD14   8   8   BNE $04:AD27
04:AD16   8   8   LDA $1FB2
04:AD19   8   8   BPL $04:AD23      ; Separating $51 from $91 shows that bit seven enables the stock.
04:AD1B   8   8   STA $B7           ; For the unmodified exit byte the stored stock is $D1 and the palette selector is eight.
04:AD1D   8   8   LDA #$08
04:AD1F   8   8   STA $82
04:AD21   8   8   BRA $04:AD27
```

### 04:AD23

No-ownership control.

```asm
; Source    M   X   Instruction       Interpretation
04:AD23   8   8   LDA #$04          ; The original X route keeps $11 and selects four without a saber.
04:AD25   8   8   STA $82
04:AD27   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-5b.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-26.md`
- `docs/parity/native-code/x3/x3-shared-03aef9.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp/Engine/PlayerTechniques.cs`
- `XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Tests/PlayerSaberTests.cs`

## Open questions

- Regression. Use foreground row $0B, placement 40 and camera (2560,1792). Begin with $09D6=$0D37, $1FB2=$11, current HP 16 and separate HP backup 14. The intro uses 75 enemy and effect passes, pending controls and no extra RNG call. It leaves $09D6=$275E. Supply an overlapping ID-zero rectangle at the next patrol step with one HP. Both cases reach $04:CF5C and the first packed pointer is $11:8F9E. This is an injected contact, not an assertion that the player produced this shot. The replay assumes a free fixed record and control requests enabled. Stage $0E has no equivalent placement in its original directory.
- X control. Only sweep the main and small records plus pending player requests after the hit. Advance $09CC=t. Common job P=93. First periodic burst 94 and moving smoke 96. Last body submission 581, hide 582, restoration observed 614 and terminal sign 674. At t=734 the main record ends, the player release is pending and there is no fixed intervention. $1FB2 remains $11. This run does not impose a per-visit player or RNG pass.
- Alternate. Set $0A8E=2. After the hit, call $00:9C4D through the end of $00:D957 on each visit, including the extra RNG step, fixed dispatch, player, enemy, terrain and effect sweeps. Use held $0A0E=$80 for each admitted text pass. Clock and room are fixed inputs. The native color task is represented by the status changes measured in test_x3_banks3c_3f. These counts exclude input mapping, new placements, NMI contention, real palette pixels and other actors.
- Pursuit. The first two visits enter offsets eight and ten. The effect follows. On t=294 the main slot reaches (2610,1949) with floor mask four, RNG $71CA and HP one for the player. The lowered HP precedes fixed activation. A new enemy visit is not required to select the common delay. P=386, periodic bursts 387..873, moving smoke 388..632, last submission 874, hide 875 and restored status 907. These dates depend on the supplied RNG and camera.
- The sign reaches $FF on 967 after that fixed visit, and the helper retires. The main header clears on 1027 while the fixed countdown is still 60. The sign remains until all 120 qualifying reads are complete on 1087. Separate controls use zero and nonzero headers, a different ID and marker 0, 1, $7F, $80 or $FF. Only the sign controls this decrement. This tests the consequence of reuse, not actual contention for this slot.
- At 1087 the owner switches the player to X before the player pass, allowing the $A2 request and $22/02 arrival on the same visit. Original player X values 2687,2688,2689 select 2735,2736,2641. The ordinary fixture reaches (2658,1951) with floor mask four on 1107. At 1108 it selects landing, on 1116 action zero, on 1117 hold. Dialogue $4D gets 526 grants on 1208..1733, the sign clears on 1783 and the controller resumes on 1784. Departure starts 1793 and the grant runs on 1813. It restores HP 14, sets $1FB2=$D1 and releases X in the same visit. No $1F36 stage-clear signal.
- XSharp. The reviewed boss and enemy registries have no corresponding named room owner. PlayerTechniques exposes ownership through GameManager.Context.ZSaber and the charge code tests PlayerHasZSaber. A direct setter in PlayerSaberTests does not verify the story route, the return of X or HP restoration. An implementation needs to distinguish the primary retirement from the later fixed event and retain the marker across them. The isolated $04:ACF8 control checks stock publication, not the full charge input or saber motion.
