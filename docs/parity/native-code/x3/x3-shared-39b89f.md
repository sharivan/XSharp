# X3 — The stage 04 water window, shared BG3 loads and the 255-step door drain

$39:B89F (headerless file offset $1CB89F). The main water rectangle uses high-priority Mode 1 BG3 clipped by window 1. It can average with a real sub-screen object, including the HP meter. The CPU publishes the same two resource selections in stages $04, $0A and $0B. Stage $04 also has an earlier, independent foreground/OBJ band without BG3. A controlled crossing of door #98 with #49 still active starts the release counter on the very visit the panel retires, 93 visits after horizontal scroll ends. The window retreats for 223 visits, has no interior for the next 31 and releases on visit 255. The physical test at $02:DF16 continues to report wet for the same Y until release. The scene, channel, point and control probes in test_x3_water_math extend the static x3-event-07 review. Only the CPU and bus writes are executed. Window clipping, line coordinates and RGB5 results are conditional projections. Main event entries use D=$1D18, DBR=$06, M8/X8 and binary arithmetic. The worker and copied consumers use D=0. The caller normalizes widths after each event.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Window slot D | +$00 | 4 | Status, outer phase, resource phase, descriptor displacement. The regular live slot has $41. Drain changes phase 2 to 4. | `39:B6CE`, `39:B701`, `39:B764`, `39:B789`, `39:B806` |
| Window slot D | +$04 | 2 | Word from 1280 to 1535. This overrides the event X fraction and low byte once the marker no longer needs its position. | `39:B800`, `39:B863` |
| Window slot D | +$1E | 1 | Aliases +$0E of the next slot in the controlled $1D18 fixture. Suppression at camera X>=4096 and player Y<704 sets it. Release through this guard is different from full retirement. | `39:BAAC`, `39:BABB` |
| Low WRAM | +$1F19 | 1 | Selectors one and two request work. Three indicates completion of both, with an extra visit before enabling BG3. | `39:B7A1`, `39:B7BD`, `00:B5D2` |
| Low WRAM | +$1F53 | 1 | Bit zero gates the physical test. Parameter 3 in stage $0A does not set it. Program $22 in stage 04 writes colors without changing this flag. | `39:B6F5`, `39:B85D`, `02:DF4E` |
| Low WRAM | +$1F2A | 1 | Event restriction set by door entry and removed when the panel retires, allowing immediate invocation of the pending controller. | `01:E241`, `00:DA23` |
| Low WRAM | +$000E | 2 | Current upper edge. Stage $04 starts at 960 and uses the drain counter after arming. Physical $02:DF16 independently compares to 960. | `39:B7DC`, `39:B8EB`, `39:B867`, `02:DF27` |
| Low WRAM | +$00BD | 4 | BG3 horizontal and vertical offsets. The latter holds the previous value on a failed rectangle build. | `39:B8AC`, `39:B9CE`, `08:80E8`, `08:80F2` |
| Low WRAM | +$00C1 | 2 | Main and sub masks. During the window these are $17 and $13. Earlier band values are $13 and $10. | `39:B7CE`, `39:B729`, `39:B9E6`, `39:B9EB` |
| Low WRAM | +$00C9 | 2 | CGWSEL and CGADSUB. The earlier $04 band selects $02 and $4B. The BG3 phase selects $02 and $7F. | `39:B9F0`, `39:B9F5`, `39:B739`, `39:B741` |
| Low WRAM | +$08D1 | 7 | First descriptor. Channel seven requests paired indirect WH0 and WH1 writes via $00:0902. | `39:B768`, `39:B76D`, `39:B772`, `39:B777`, `39:B781` |
| Low WRAM | +$0952 | 16 | At most five records of count and indirect pointer followed by a zero. Counts over 127 are split. Last endpoint selection remains after termination. | `39:B967`, `39:B994`, `39:B9B5`, `08:8326` |
| Low WRAM | +$0962 | 4 | Pairs (0,0) and (left,right) are published at $0912 and $0914. Treat x=0 separately when endpoints are inclusive. | `39:B935`, `39:B93D`, `39:B943` |
| Low WRAM | +$0312 | 6 | Three edge colors in stage 04. #52 program $22 advances every 14 admitted visits. With four phases the period is 56. Interior $031C stays $1840 in the isolated run. | `04:BC42`, `04:BC4F`, `39:BA52` |
| Low WRAM | +$0500 | 8 | VMAIN, word destination, byte count and 24-bit source for channel zero. The request slice is bounded by 1024 bytes. | `00:B60C`, `00:B623`, `00:B631`, `00:B63A`, `00:B64A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F6DF` | `38 F7` | `00` | `00:F738` | `00:DB6D` | Selector $08 in the program bank. |
| `00:F739` | `C4 B6 39` | encoded | `39:B6C4` | `00:F738` | Window event. |
| `39:B6E5` | `EB B6` | `39` | `39:B6EB` | `39:B6D7` | Initialization. |
| `39:B6E7` | `8B B7` | `39` | `39:B78B` | `39:B6D7` | Resource state table. |
| `39:B6E9` | `61 B8` | `39` | `39:B861` | `39:B6D7` | Door drain pass. |
| `39:B792` | `9A B7` | `39` | `39:B79A` | `39:B78F` | Issue first job. |
| `39:B794` | `B2 B7` | `39` | `39:B7B2` | `39:B78F` | Issue second when ready. |
| `39:B796` | `B2 B7` | `39` | `39:B7B2` | `39:B78F` | Wait for completion. |
| `39:B798` | `CC B7` | `39` | `39:B7CC` | `39:B78F` | Build and check the camera. |
| `39:B6CC` | `84 BA` | `39` | `39:BA84` | `39:B6CB` | Stage-specific suspension test. |
| `39:B7A5` | `A5 B5 00` | encoded | `00:B5A5` | `39:B7A4` | Secondary resource request one. |
| `39:B7C8` | `A5 B5 00` | encoded | `00:B5A5` | `39:B7C7` | Secondary resource request two. |
| `39:B7E2` | `9F B8` | `39` | `39:B89F` | `39:B7E1` | Before drain, use the static edge. |
| `39:B872` | `9F B8` | `39` | `39:B89F` | `39:B871` | During drain, use the incremented edge. |
| `39:B877` | `EF D1 04` | encoded | `04:D1EF` | `39:B876` | Post release for player action $1E. |
| `39:B848` | `4F B8` | `39` | `39:B84F` | `39:B847` | End HDMA ownership and physical gate. |
| `06:A160` | `80 FD 3E` | encoded | `3E:FD80` | `00:B634` | Character source for zero through five. |
| `06:A16B` | `00 F8 2B` | encoded | `2B:F800` | `00:B634` | Screen page, split into two DMA requests. |
| `05:8044` | `36 84` | `05` | `05:8436` | `04:BC39` | Stage 04 program $22. Destination byte $12 and count three. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DFF3` | `035FF3` | `39:B8AF`, `39:B8CD`, `39:B904`, `39:B7D9` | 4 | 8 | 2 + 2 + 2 + 2 | 32 | Eight bytes per placed rectangle. Right and left endpoints, bottom and initial edge, all in integer pixels. |
| `06:A15C` | `03215C` | `00:B5EE`, `00:B62E`, `00:B634`, `00:B647`, `00:B65E` | 1 | 9 | 2 + 2 + 2 + 1 + 2 | 9 | Operand `06:A085`, first byte index 215. Nine-byte transfer record for selector 1. Byte count, VRAM word destination, source offset, bank, then palette list offset. |
| `06:A167` | `032167` | `00:B5EE`, `00:B62E`, `00:B634`, `00:B647`, `00:B65E` | 1 | 9 | 2 + 2 + 2 + 1 + 2 | 9 | Operand `06:A085`, first byte index 226. Nine-byte transfer record for selector 2. Byte count, VRAM word destination, source offset, bank, then palette list offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB63

Regular type-two dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB63  16   8   SEP #$30
00:DB65   8   8   LDA $00
00:DB67   8   8   BEQ $00:DB70
00:DB69   8   8   LDA $0A           ; The five placed window events all have selector $08. Selector $07 has the same veneer and no placements.
00:DB6B   8   8   ASL A
00:DB6C   8   8   TAX
00:DB6D   8   8   JSR ($F6CF,X)
```

### 00:DB84

While the door holds $1F2A, the restricted pass skips the live water slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB84  16   8   SEP #$30
00:DB86   8   8   LDA $00
00:DB88   8   8   BPL $00:DB91      ; Active status $41 has bit 6 set but is positive.
00:DB8A   8   8   LDA $0A
00:DB8C   8   8   ASL A
00:DB8D   8   8   TAX
00:DB8E   8   8   JSR ($F6CF,X)
```

### 00:F738

Shared veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F738   8   8   JSL $39B6C4       ; Call in the slot context. The slot address is independent of the chosen descriptor displacement.
00:F73C   8   8   RTS
```

### 39:B6C4

Choose the marker family.

```asm
; Source    M   X   Instruction       Interpretation
39:B6C4   8   8   LDA $0B
39:B6C6   8   8   BPL $39:B6CB      ; The earlier #6 in stage $04 has parameter $80, selecting the alternate family.
39:B6C8   8   8   JMP $B9D4
```

### 39:B9DF

The $80 band is independent of the BG3 window.

```asm
; Source    M   X   Instruction       Interpretation
39:B9DF   8   8   JSR $BA6D         ; Use integer player X.
39:B9E2   8   8   BCS $39:BA03
39:B9E4   8   8   LDA #$13
39:B9E6   8   8   STA $00C1         ; TM=$13. BG1, BG2 and OBJ.
39:B9E9   8   8   LDA #$10
39:B9EB   8   8   STA $00C2         ; TS=$10. Only OBJ on sub.
39:B9EE   8   8   LDA #$02
39:B9F0   8   8   STA $00C9
39:B9F3   8   8   LDA #$4B
39:B9F5   8   8   STA $00CA         ; CGADSUB=$4B selects half addition for BG1, BG2 and the disabled BG4. Main OBJ does not request addition.
39:B9F8   8   8   LDA #$02
39:B9FA   8   8   STA $01
39:B9FC   8   8   RTL
```

### 39:BA03

Leaving the band.

```asm
; Source    M   X   Instruction       Interpretation
39:BA03   8   8   LDA #$13
39:BA05   8   8   STA $00C1
39:BA08   8   8   STZ $00C2
39:BA0B   8   8   STZ $00C9
39:BA0E   8   8   STZ $00CA         ; Clear both color controls and TS, then clear the source marker.
39:BA11   8   8   JML $02D917
```

### 39:BA6D

Band membership.

```asm
; Source    M   X   Instruction       Interpretation
39:BA6D   8   8   REP #$20
39:BA6F  16   8   LDA $09DD
39:BA72  16   8   CMP #$0400        ; Lower edge 1024 included.
39:BA75  16   8   BCC $39:BA80
39:BA77  16   8   CMP #$07F0        ; Upper edge 2032 excluded.
39:BA7A  16   8   BCS $39:BA80
39:BA7C  16   8   SEP #$20
39:BA7E   8   8   CLC
39:BA7F   8   8   RTS
```

### 39:B6CB

Ordinary setup, continuation and release.

```asm
; Source    M   X   Instruction       Interpretation
39:B6CB   8   8   JSR $BA84         ; The stage-four guard can discard this near-call return.
39:B6CE   8   8   LDX $01
39:B6D0   8   8   BNE $39:B6D7
39:B6D2   8   8   LDA $1F3F         ; A shared claim applies only to an initializing slot.
39:B6D5   8   8   BMI $39:B6DA
39:B6D7   8   8   JMP ($B6E5,X)     ; Even byte displacements 0,2,4.
```

### 39:BA84

Suspend on the upper route when camera X is at least 4096.

```asm
; Source    M   X   Instruction       Interpretation
39:BA84   8   8   LDA $1FAE
39:BA87   8   8   CMP #$04
39:BA89   8   8   BNE $39:BA95
39:BA8B   8   8   REP #$20
39:BA8D  16   8   LDA $1E5D
39:BA90  16   8   CMP #$1000
39:BA93  16   8   BPL $39:BA97      ; Camera X=4095 does not suspend, even at player Y=703.
39:BA95  16   8   BRA $39:BAB5
```

### 39:BA97

Player Y below 704 suspends this stage-four path.

```asm
; Source    M   X   Instruction       Interpretation
39:BA97  16   8   LDA $09E0
39:BA9A  16   8   CMP #$02C0
39:BA9D  16   8   BPL $39:BAB5      ; At 704 the branch resumes.
39:BA9F  16   8   SEP #$20
39:BAA1   8   8   LDA $1E
39:BAA3   8   8   BNE $39:BAB1
39:BAA5   8   8   LDA #$80
39:BAA7   8   8   TRB $1F3F
39:BAAA   8   8   STZ $01           ; Reset the phase, keeping the live slot.
39:BAAC   8   8   INC $1E           ; This is outside the $10-byte slot.
39:BAAE   8   8   JSR $B84F         ; Release the descriptor and physical flag. TM/TS and color mirrors survive this branch.
39:BAB1   8   8   REP #$20
39:BAB3  16   8   PLA               ; Pull the word $B6CD. The probe stops before the long return and checks the stack depth.
39:BAB4  16   8   RTL
```

### 39:BAB5

Resume after suspension.

```asm
; Source    M   X   Instruction       Interpretation
39:BAB5   8   8   SEP #$20
39:BAB7   8   8   LDA $1E
39:BAB9   8   8   BEQ $39:BACD
39:BABB   8   8   STZ $1E           ; Clear the latch before allowing setup again.
39:BABD   8   8   LDA #$40
39:BABF   8   8   STA $031C         ; Restore both $031C and $031E to $1840.
39:BAC2   8   8   STA $031E
39:BAC5   8   8   LDA #$18
39:BAC7   8   8   STA $031D
39:BACA   8   8   STA $031F
39:BACD   8   8   RTS
```

### 39:B6EB

Claim a rectangle and prepare display registers.

```asm
; Source    M   X   Instruction       Interpretation
39:B6EB   8   8   LDA $0B
39:B6ED   8   8   CMP #$03
39:B6EF   8   8   BEQ $39:B6F8      ; Parameter 3 skips the physical bit and initial latch clear.
39:B6F1   8   8   STZ $1E
39:B6F3   8   8   LDA #$01
39:B6F5   8   8   TSB $1F53
39:B6F8   8   8   LDA #$08
39:B6FA   8   8   STA $00CE         ; BG3 map base $0800 in VRAM words, 32 by 32 tiles.
39:B6FD   8   8   LDA #$02
39:B6FF   8   8   STA $01
39:B701   8   8   STZ $02
39:B703   8   8   LDA #$80
39:B705   8   8   TSB $1F3F
39:B708   8   8   LDA $1FAE
39:B70B   8   8   CMP #$0B
39:B70D   8   8   BNE $39:B712
39:B70F   8   8   JSR $BA4D         ; Stage $0B modifies the blue components at CGRAM indices 9,10,11,14.
39:B712   8   8   LDA #$E0
39:B714   8   8   STA $2132
39:B717   8   8   STA $00CB
39:B71A   8   8   LDA #$01
39:B71C   8   8   STA $2126         ; Start with WH0=1, WH1=0.
39:B71F   8   8   STZ $2127
39:B722   8   8   LDA #$13
39:B724   8   8   STA $00C1         ; Initially both layer masks are $13. BG3 remains disabled during loading.
39:B727   8   8   LDA #$13
39:B729   8   8   STA $00C2
39:B72C   8   8   LDA #$03
39:B72E   8   8   STA $2124         ; Window 1 inverted for BG3.
39:B731   8   8   STA $00C6
39:B734   8   8   LDA #$02
39:B736   8   8   STA $2130         ; Select sub-screen as second operand.
39:B739   8   8   STA $00C9
39:B73C   8   8   LDA #$7F
39:B73E   8   8   STA $2131         ; Half addition includes the main BG3 bit.
39:B741   8   8   STA $00CA
39:B744   8   8   LDA #$04
39:B746   8   8   STA $212E         ; Apply the mask to BG3 on main.
39:B749   8   8   STA $1FA9
39:B74C   8   8   REP #$20
39:B74E  16   8   STZ $00BF         ; Reset the two BG3 scroll mirrors.
39:B751  16   8   STZ $00BD
39:B754  16   8   SEP #$20
```

### 39:BA4D

Alter four colors on stage $0B.

```asm
; Source    M   X   Instruction       Interpretation
39:BA4D   8   8   REP #$20
39:BA4F  16   8   LDA #$1000
39:BA52  16   8   TSB $0312         ; Set bit 12 at $0312 and clear it in three other words.
39:BA55  16   8   TRB $0314
39:BA58  16   8   TRB $0316
39:BA5B  16   8   TRB $031C
39:BA5E  16   8   LDA #$2000
39:BA61  16   8   TSB $0314         ; Set bit 13 there. With the initial record this gives $38C2,$2840,$2840,$2840.
39:BA64  16   8   TSB $0316
39:BA67  16   8   TSB $031C
39:BA6A  16   8   SEP #$20
39:BA6C   8   8   RTS
```

### 39:B764

After the free-descriptor search, create the indirect pair stream.

```asm
; Source    M   X   Instruction       Interpretation
39:B764   8   8   STX $03           ; The empty fixture selects offset 0, channel seven.
39:B766   8   8   LDA #$41
39:B768   8   8   STA $08D2,X       ; Mode $41 performs indirect paired writes.
39:B76B   8   8   LDA #$26
39:B76D   8   8   STA $08D3,X       ; Start at WH0 and continue at WH1.
39:B770   8   8   LDA #$02
39:B772   8   8   STA $08D4,X       ; Use the active list at $00:0902, with indirect bank zero.
39:B775   8   8   LDA #$09
39:B777   8   8   STA $08D5,X
39:B77A   8   8   LDA #$00
39:B77C   8   8   STA $08D6,X
39:B77F   8   8   LDA #$00
39:B781   8   8   STA $08D7,X
39:B784   8   8   INC $08D1,X
39:B787   8   8   LDA #$40
39:B789   8   8   TSB $00           ; Bit 6 owns the descriptor. No bit 7 is added.
39:B78B   8   8   SEP #$20
39:B78D   8   8   LDX $02
39:B78F   8   8   JMP ($B792,X)     ; Select phases 0,2,4,6.
```

### 39:B79A

Wait for the object task to be idle.

```asm
; Source    M   X   Instruction       Interpretation
39:B79A   8   8   LDA $0040
39:B79D   8   8   BNE $39:B7B1      ; While $40 is nonzero the live descriptor exists without a request.
39:B79F   8   8   LDA #$01
39:B7A1   8   8   STA $1F19
39:B7A4   8   8   JSL $00B5A5       ; Start request 1.
39:B7A8   8   8   LDA #$70
39:B7AA   8   8   STA $1F60         ; The controller owns $1F60=$70 until cleanup.
39:B7AD   8   8   LDA #$02
39:B7AF   8   8   STA $02
39:B7B1   8   8   RTL
```

### 39:B7B2

Advance once per completed resource.

```asm
; Source    M   X   Instruction       Interpretation
39:B7B2   8   8   LDA $1F5D
39:B7B5   8   8   BIT #$04
39:B7B7   8   8   BNE $39:B7CB      ; Pending bit 2 stops both advances.
39:B7B9   8   8   INC $02
39:B7BB   8   8   INC $02
39:B7BD   8   8   INC $1F19         ; 1 to 2 issues a second request. 2 to 3 reaches phase six without a third request.
39:B7C0   8   8   LDA $1F19
39:B7C3   8   8   CMP #$03
39:B7C5   8   8   BPL $39:B7CB
39:B7C7   8   8   JSL $00B5A5
39:B7CB   8   8   RTL
```

### 00:B5A5

Request the secondary worker.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A5   8   8   JSR $B5A9         ; The following routine posts $B5CC with task displacement $20.
00:B5A8   8   8   RTL
```

### 00:B5AF

Post an ordinary resource request.

```asm
; Source    M   X   Instruction       Interpretation
00:B5AF   8   8   LDA #$04
00:B5B1   8   8   TSB $1F5D         ; Mark bit 2 pending.
00:B5B4   8   8   REP #$20
00:B5B6  16   8   SEP #$10
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD
00:B5BC  16   8   LDA #$B5CC        ; Worker PC within bank zero.
00:B5BF  16   8   LDX #$20
00:B5C1  16   8   STX $0050
00:B5C4  16   8   JSR $81A3         ; $50=$0101 and $52=$B5CC.
```

### 00:B5CC

Select a nine-byte record through the two-stage directory.

```asm
; Source    M   X   Instruction       Interpretation
00:B5CC   8   8   REP #$30
00:B5CE  16  16   LDA #$0000
00:B5D1  16  16   TCD
00:B5D2  16  16   LDA $1F19         ; Selector 1 or 2, doubled.
00:B5D5  16  16   AND #$00FF
00:B5D8  16  16   ASL A
00:B5D9  16  16   STA $00
00:B5DB  16  16   LDA $1FAE
00:B5DE  16  16   AND #$00FF
00:B5E1  16  16   ASL A
00:B5E2  16  16   TAX
00:B5E3  16  16   LDA $A085,X       ; The rows for $04,$0A,$0B start at $06:A0BF,$06:A0CF,$06:A0D5.
00:B5E6  16  16   CLC
00:B5E7  16  16   ADC $00
00:B5E9  16  16   TAX
00:B5EA  16  16   LDA $A085,X       ; Offsets $D7 and $E2 relative to $A085 point at $06:A15C and $06:A167.
00:B5ED  16  16   TAX
00:B5EE  16  16   LDA $A085,X
00:B5F1  16  16   BEQ $00:B670      ; A zero count ends the list.
00:B5F3  16  16   STA $58
00:B5F5  16  16   STZ $5A
00:B5F7  16  16   LDA $1F38
00:B5FA  16  16   AND #$00FF
00:B5FD  16  16   CMP #$0040
00:B600  16  16   BCC $00:B607      ; The tested empty queue is below the $40 threshold.
00:B602  16  16   JSR $8162
00:B605  16  16   BRA $00:B5F7
```

### 00:B607

Queue a short final slice.

```asm
; Source    M   X   Instruction       Interpretation
00:B607  16  16   LDY $A4
00:B609  16  16   LDA #$0080
00:B60C  16  16   STA $0500,Y
00:B60F  16  16   LDA $58
00:B611  16  16   SEC
00:B612  16  16   SBC #$0400        ; One request is 96 bytes and uses the remainder.
00:B615  16  16   STA $00
00:B617  16  16   BCS $00:B620
00:B619  16  16   LDA $58
00:B61B  16  16   STA $0503,Y       ; Store $0060 as the transfer size.
00:B61E  16  16   BRA $00:B626
```

### 00:B620

Map data instead uses two full slices.

```asm
; Source    M   X   Instruction       Interpretation
00:B620  16  16   LDA #$0400        ; 1024 bytes per full job.
00:B623  16  16   STA $0503,Y
00:B626  16  16   LDA $00
00:B628  16  16   STA $58
00:B62A  16  16   LDA $5A
00:B62C  16  16   LSR A
00:B62D  16  16   CLC
00:B62E  16  16   ADC $A087,X       ; Word destination advances by $0200.
00:B631  16  16   STA $0501,Y
00:B634  16  16   LDA $A089,X       ; Byte address advances by $0400. The bank is loaded unchanged at $B647.
00:B637  16  16   CLC
00:B638  16  16   ADC $5A
00:B63A  16  16   STA $0505,Y
00:B63D  16  16   LDA $5A
00:B63F  16  16   CLC
00:B640  16  16   ADC #$0400
00:B643  16  16   STA $5A
00:B645  16  16   SEP #$20
00:B647   8  16   LDA $A08B,X
00:B64A   8  16   STA $0507,Y
00:B64D   8  16   TYA
00:B64E   8  16   CLC
00:B64F   8  16   ADC #$08
00:B651   8  16   STA $A4           ; Publish eight pending bytes.
00:B653   8  16   REP #$20
00:B655  16  16   JSR $8162         ; The test pauses before this wait, calls the NMI queue consumer and resumes at $B658 with the original registers.
00:B658  16  16   LDA $58
00:B65A  16  16   BEQ $00:B65E
00:B65C  16  16   BPL $00:B5F7
00:B65E  16  16   LDY $A08C,X       ; Both records use palette selector $000C, whose list starts with count zero.
00:B661  16  16   PHX
00:B662  16  16   JSL $01805B
00:B666  16  16   PLX
00:B667  16  16   TXA
00:B668  16  16   CLC
00:B669  16  16   ADC #$0009        ; Advance nine bytes to the terminating count.
00:B66C  16  16   TAX
00:B66D  16  16   JMP $B5EE
```

### 00:B670

Finish the worker.

```asm
; Source    M   X   Instruction       Interpretation
00:B670  16  16   SEP #$20
00:B672   8  16   LDA #$04
00:B674   8  16   TRB $1F5D         ; Clear bit 2 before retiring the scheduler task.
00:B677   8  16   JMP $815A
```

### 08:8239

The relocated queue consumer issues a mode-one write to the two VRAM ports.

Executed from `7E:2239` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8239  7E:2239   8   8   LDA $A4
08:823B  7E:223B   8   8   BEQ $08:827F
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300         ; Use channel zero.
08:8247  7E:2247   8   8   LDX #$00
08:8249  7E:2249   8   8   LDA $0500,X
08:824C  7E:224C   8   8   STA $2115
08:824F  7E:224F   8   8   REP #$21
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116         ; Word targets $0000, $0800 and $0A00.
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305         ; Byte lengths $0060,$0400,$0400.
08:825D  7E:225D  16   8   LDA $0505,X
08:8260  7E:2260  16   8   STA $4302
08:8263  7E:2263  16   8   SEP #$20
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304         ; Sources $3E:FD80, $2B:F800 and $2B:FC00.
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B         ; Record the CPU request only.
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08
08:8273  7E:2273   8   8   BCS $08:8273
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4
08:8278  7E:2278   8   8   BNE $08:8249
08:827A  7E:227A   8   8   STZ $A4
08:827C  7E:227C   8   8   STZ $1F38
```

### 39:B7CC

The next visit can finally enable BG3.

```asm
; Source    M   X   Instruction       Interpretation
39:B7CC   8   8   LDA #$04
39:B7CE   8   8   TSB $00C1         ; Set TM=$17, leave TS=$13.
39:B7D1   8   8   LDA $0B
39:B7D3   8   8   ASL A
39:B7D4   8   8   ASL A
39:B7D5   8   8   ASL A
39:B7D6   8   8   TAX
39:B7D7   8   8   REP #$20
39:B7D9  16   8   LDA $DFF9,X       ; Read the initial upper Y word using parameter times eight.
39:B7DC  16   8   STA $000E
39:B7DF  16   8   SEP #$20
39:B7E1   8   8   JSR $B89F         ; Build the list before testing for release.
39:B7E4   8   8   LDA $0B
39:B7E6   8   8   BEQ $39:B7F3
39:B7E8   8   8   CMP #$03
39:B7EA   8   8   BNE $39:B80A
39:B7EC   8   8   STZ $1F60
39:B7EF   8   8   JML $02D928       ; Stage $0A #126 retires once and keeps the descriptor and source latch.
```

### 39:B89F

Clip horizontal endpoints.

```asm
; Source    M   X   Instruction       Interpretation
39:B89F   8   8   SEP #$20
39:B8A1   8   8   LDA $0B
39:B8A3   8   8   ASL A
39:B8A4   8   8   ASL A
39:B8A5   8   8   ASL A
39:B8A6   8   8   TAX
39:B8A7   8   8   REP #$20
39:B8A9  16   8   LDA $1E5D
39:B8AC  16   8   STA $00BD         ; Publish camera X before any rejection.
39:B8AF  16   8   LDA $DFF3,X
39:B8B2  16   8   SEC
39:B8B3  16   8   SBC $1E5D         ; Require camera X strictly left of the stored right edge.
39:B8B6  16   8   BCC $39:B885
39:B8B8  16   8   BEQ $39:B885
39:B8BA  16   8   CMP #$0100
39:B8BD  16   8   BCC $39:B8C2
39:B8BF  16   8   LDA #$00FF        ; Clamp the inclusive right endpoint to 255.
39:B8C2  16   8   STA $0002
39:B8C5  16   8   LDA $1E5D
39:B8C8  16   8   CLC
39:B8C9  16   8   ADC #$0100
39:B8CC  16   8   SEC
39:B8CD  16   8   SBC $DFF5,X       ; Require camera X+256 strictly greater than the left edge.
39:B8D0  16   8   BCC $39:B885
39:B8D2  16   8   BEQ $39:B885
39:B8D4  16   8   CMP #$0100
39:B8D7  16   8   BCC $39:B8DE
39:B8D9  16   8   LDA #$0000        ; Left endpoint zero if the camera is inside.
39:B8DC  16   8   BRA $39:B8E8
```

### 39:B8DE

Determine the first active row.

```asm
; Source    M   X   Instruction       Interpretation
39:B8DE  16   8   STA $0000
39:B8E1  16   8   LDA #$0100
39:B8E4  16   8   SEC
39:B8E5  16   8   SBC $0000         ; For camera X=2241 and row zero, the sole horizontal endpoint is 255.
39:B8E8  16   8   STA $0000
39:B8EB  16   8   LDA $000E
39:B8EE  16   8   SEC
39:B8EF  16   8   SBC $1E60         ; Upper line minus camera Y. A negative result uses zero.
39:B8F2  16   8   BMI $39:B8FB
39:B8F4  16   8   CMP #$00E0
39:B8F7  16   8   BCS $39:B885      ; A result at least 224 takes the one-row fallback.
39:B8F9  16   8   BRA $39:B8FE
```

### 39:B8FB

Clip above the screen or reject at the bottom.

```asm
; Source    M   X   Instruction       Interpretation
39:B8FB  16   8   LDA #$0000
39:B8FE  16   8   STA $0004         ; The count is an integer scanline distance, separate from BG3 scroll.
39:B901  16   8   LDA $1E60
39:B904  16   8   CMP $DFF7,X       ; Camera Y must be below the numerical lower bound.
39:B907  16   8   BCC $39:B90C
39:B909  16   8   JMP $B885
```

### 39:B90C

The lower boundary is beyond the viewport.

```asm
; Source    M   X   Instruction       Interpretation
39:B90C  16   8   CLC
39:B90D  16   8   ADC #$00E0
39:B910  16   8   SEC
39:B911  16   8   SBC $DFF7,X
39:B914  16   8   BCS $39:B921
39:B916  16   8   LDA #$00F0        ; Store 240 as the second run length, even if the first run has positive length.
39:B919  16   8   STA $0006
39:B91C  16   8   STA $0008
39:B91F  16   8   BRA $39:B935
```

### 39:B921

Compute the clipped second length and emit the leading run.

```asm
; Source    M   X   Instruction       Interpretation
39:B921  16   8   STA $0006
39:B924  16   8   LDA #$00E0
39:B927  16   8   SEC
39:B928  16   8   SBC $0006
39:B92B  16   8   STA $0006
39:B92E  16   8   SEC
39:B92F  16   8   SBC $0004
39:B932  16   8   STA $0008         ; Second length = bottom minus camera Y minus first count.
39:B935  16   8   STZ $0962         ; Pair zero is (0,0), a possible single column on hardware with inclusive endpoints.
39:B938  16   8   SEP #$20
39:B93A   8   8   LDA $0000
39:B93D   8   8   STA $0964
39:B940   8   8   LDA $0002
39:B943   8   8   STA $0965         ; Pair one is the visible horizontal interval.
39:B946   8   8   LDY #$00
39:B948   8   8   LDA $0004
39:B94B   8   8   BEQ $39:B977
39:B94D   8   8   BPL $39:B967      ; Split counts above 127.
39:B94F   8   8   LDA #$7F
39:B951   8   8   STA $0952,Y
39:B954   8   8   LDA #$12
39:B956   8   8   STA $0953,Y
39:B959   8   8   LDA #$09
39:B95B   8   8   STA $0954,Y
39:B95E   8   8   INY
39:B95F   8   8   INY
39:B960   8   8   INY
39:B961   8   8   LDA $0004
39:B964   8   8   SEC
39:B965   8   8   SBC #$7F
39:B967   8   8   STA $0952,Y       ; Count with pointer $0912. Skip the record entirely for zero.
39:B96A   8   8   LDA #$12
39:B96C   8   8   STA $0953,Y
39:B96F   8   8   LDA #$09
39:B971   8   8   STA $0954,Y
39:B974   8   8   INY
39:B975   8   8   INY
39:B976   8   8   INY
```

### 39:B977

Emit the water interval, restore pair zero and update VOFS.

```asm
; Source    M   X   Instruction       Interpretation
39:B977   8   8   LDA $0008
39:B97A   8   8   BPL $39:B994
39:B97C   8   8   LDA #$7F          ; A 240-line run is represented as 127 then 113.
39:B97E   8   8   STA $0952,Y
39:B981   8   8   LDA #$14
39:B983   8   8   STA $0953,Y
39:B986   8   8   LDA #$09
39:B988   8   8   STA $0954,Y
39:B98B   8   8   INY
39:B98C   8   8   INY
39:B98D   8   8   INY
39:B98E   8   8   LDA $0008
39:B991   8   8   SEC
39:B992   8   8   SBC #$7F
39:B994   8   8   STA $0952,Y       ; This count uses pointer $0914.
39:B997   8   8   LDA #$14
39:B999   8   8   STA $0953,Y
39:B99C   8   8   LDA #$09
39:B99E   8   8   STA $0954,Y
39:B9A1   8   8   INY
39:B9A2   8   8   INY
39:B9A3   8   8   INY
39:B9A4   8   8   LDA #$01
39:B9A6   8   8   STA $0952,Y       ; After water, select $0912 for one line, then terminate with that selection still active.
39:B9A9   8   8   LDA #$12
39:B9AB   8   8   STA $0953,Y
39:B9AE   8   8   LDA #$09
39:B9B0   8   8   STA $0954,Y
39:B9B3   8   8   LDA #$00
39:B9B5   8   8   STA $0955,Y
39:B9B8   8   8   REP #$20
39:B9BA  16   8   LDA $1E60
39:B9BD  16   8   SEC
39:B9BE  16   8   SBC $000E         ; VOFS=camY-currentTop. Keep -240 through 15, wrapping other cases to -240.
39:B9C1  16   8   CMP #$FF10
39:B9C4  16   8   BCS $39:B9CE
39:B9C6  16   8   CMP #$0010
39:B9C9  16   8   BCC $39:B9CE
39:B9CB  16   8   LDA #$FF10
39:B9CE  16   8   STA $00BF         ; At Y=832 and top=960 this is -128.
39:B9D1  16   8   SEP #$20
39:B9D3   8   8   RTS
```

### 39:B885

No interior interval.

```asm
; Source    M   X   Instruction       Interpretation
39:B885   8   8   REP #$20
39:B887  16   8   STZ $0962
39:B88A  16   8   LDA #$0001
39:B88D  16   8   STA $0952         ; Overlapping word stores produce 01 12 09 00. Keep the previous VOFS.
39:B890  16   8   LDA #$0012
39:B893  16   8   STA $0953
39:B896  16   8   LDA #$0009
39:B899  16   8   STA $0954
39:B89C  16   8   SEP #$20
39:B89E   8   8   RTS
```

### 08:80E6

Publish BG3 scroll and color registers in the boot copy.

Executed from `7E:20E6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80E6  7E:20E6   8  16   LDA $BD
08:80E8  7E:20E8   8  16   STA $2111         ; HOFS low then high.
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111
08:80F0  7E:20F0   8  16   LDA $BF
08:80F2  7E:20F2   8  16   STA $2112         ; VOFS low then high. Y=832 writes $80 then $FF for the 960 edge.
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112
08:80FA  7E:20FA   8  16   LDA $CF
08:80FC  7E:20FC   8  16   STA $2105         ; Mode $09 gives high-priority BG3 precedence over the OBJ priorities.
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131         ; CGADSUB=$7F during the active window.
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124         ; W34SEL=$03. Inverted window 1 removes BG3 outside the endpoints.
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20
08:811C  7E:211C   8  16   STA $2132
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40
08:8123  7E:2123   8  16   STA $2132
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80
08:812A  7E:212A   8  16   STA $2132
08:812D  7E:212D   8  16   LDA $CE
08:812F  7E:212F   8  16   STA $2109         ; BG3SC=$08.
08:8132  7E:2132   8  16   LDA $C7
08:8134  7E:2134   8  16   STA $210C         ; The character base is word zero.
08:8137  7E:2137   8  16   LDA $1FAD
08:813A  7E:213A   8  16   STA $2106
08:813D  7E:213D   8  16   LDA $1F75
08:8140  7E:2140   8  16   BEQ $08:8156
```

### 08:8314

Publish descriptors and table before the two layer masks.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; A single live first descriptor gives mask $80.
08:8319  7E:2319   8   8   BEQ $08:832B      ; When disabled, the previous table remains in memory.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy 80 bytes with DBR ending at zero. $0962 and $0964 become $0912 and $0914.
08:8329  7E:2329  16  16   SEP #$30
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100
08:8330  7E:2330   8   8   BRA $08:8334
```

### 08:8334

The active masks select BG3 only on main.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; $17 after the first build.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; $13 on sub, including OBJ.
08:833E  7E:233E   8   8   RTS
```

### 00:A2AA

HUD and world palette producers used by the two color controls.

```asm
; Source    M   X   Instruction       Interpretation
00:A2AA   8   8   LDX #$10
00:A2AC   8   8   LDY #$00
00:A2AE   8   8   JSL $01804A       ; Destination index $90. The first entry uses $0C:A400.
00:A2B2   8   8   LDX #$30
00:A2B4   8   8   LDY #$40
00:A2B6   8   8   JSL $01804A
00:A2BA   8   8   LDY #$00
00:A2BC   8   8   JSR $B47A         ; The test verifies the HUD tile job independently via its $06:F4A5 record and the resource worker.
00:A2BF   8   8   LDX #$20
00:A2C1   8   8   LDY #$1C
00:A2C3   8   8   JSL $01804A       ; Destination index $A0 using the list at $06:8385 and source $0C:B0E0.
00:A2C7   8   8   LDY #$A0
00:A2C9   8   8   JSL $01805B
```

### 03:9024

Player HP meter reservation.

```asm
; Source    M   X   Instruction       Interpretation
03:9024   8  16   LDX #$0000
03:9027   8  16   LDA #$08
03:9029   8  16   STA $6000,X       ; X coordinate eight for every record.
03:902C   8  16   LDA #$E0
03:902E   8  16   STA $6001,X
03:9031   8  16   LDA #$80
03:9033   8  16   STA $6002,X
03:9036   8  16   LDA #$34
03:9038   8  16   STA $6003,X       ; Attribute $34 selects OBJ palette 2. In the 16-point test the first full piece ends at (8,64), tile $80.
03:903B   8  16   INX
03:903C   8  16   INX
03:903D   8  16   INX
03:903E   8  16   INX
03:903F   8  16   CPX #$0040
03:9042   8  16   BNE $03:9027
```

### 03:8FE2

Pack the player command on the door opening visit.

```asm
; Source    M   X   Instruction       Interpretation
03:8FE2   8  16   LDX #$09D8
03:8FE5   8  16   LDA $0E,X
03:8FE7   8  16   BEQ $03:8FEC
03:8FE9   8  16   JSR $8F70         ; At t18 the first slot gives a command with attribute low bits $22, flip $40 and layout $0D:B9FD. The test stops before CX4 processing.
03:8FEC   8  16   RTS
```

### 04:BC34

Palette event #52 is distinct from window event #49.

```asm
; Source    M   X   Instruction       Interpretation
04:BC34  16  16   AND #$00FF
04:BC37  16  16   ASL A
04:BC38  16  16   TAX
04:BC39  16  16   LDA $8000,X       ; With program $22, bank $05 and word X=$0044 select header $8436.
04:BC3C  16  16   STA $14
04:BC3E  16  16   SEP #$20
04:BC40   8  16   LDA ($14)
04:BC42   8  16   STA $0F           ; Destination byte $12 corresponds to CGRAM index 9.
04:BC44   8  16   REP #$20
04:BC46  16  16   LDA $14
04:BC48  16  16   INC A
04:BC49  16  16   STA $14
04:BC4B  16  16   SEP #$20
04:BC4D   8  16   LDA ($14)
04:BC4F   8  16   STA $18           ; Only the three edge colors change. The interior uses index 14.
```

### 01:E222

Compare the actual final panel marker against the special door branch.

```asm
; Source    M   X   Instruction       Interpretation
01:E222   8   8   LDA $0A
01:E224   8   8   CMP #$11
01:E226   8   8   BNE $01:E22E
01:E228   8   8   LDA $0B
01:E22A   8   8   CMP #$0A          ; Door #98 has ID $11 and parameter $0A.
01:E22C   8   8   BEQ $01:E23B      ; Keep $1F25..27 and the pending-action byte intact.
01:E22E   8   8   JSL $04D1EF
01:E232   8   8   STZ $1F25
01:E235   8   8   STZ $1F26
01:E238   8   8   STZ $1F27
01:E23B   8   8   STZ $1F29
01:E23E   8   8   STZ $1F28
01:E241   8   8   STZ $1F2A         ; Clear the event restriction. The water slot immediately becomes eligible in this same update.
```

### 00:DA23

Event dispatch follows the item and camera passes.

```asm
; Source    M   X   Instruction       Interpretation
00:DA23   8   8   LDX $1F2A
00:DA26   8   8   BEQ $00:DA2D      ; At t321, the cleared byte selects the regular pass.
00:DA28   8   8   JSR $DB7E         ; The prior 303 visits used the restricted pass.
00:DA2B   8   8   BRA $00:DA30
```

### 00:DA2D

Regular event dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA2D   8   8   JSR $DB5D         ; The update sees camera X=4608 already reached at t228.
00:DA30   8   8   JSR $DA7F
```

### 39:B7F3

Arm release on the first eligible camera sample at or beyond $1200.

```asm
; Source    M   X   Instruction       Interpretation
39:B7F3   8   8   REP #$20
39:B7F5  16   8   LDA $1E5D
39:B7F8  16   8   CMP #$1200
39:B7FB  16   8   BCC $39:B80A      ; X=4607 does not suffice.
39:B7FD  16   8   LDA #$0500
39:B800  16   8   STA $04           ; Write $0500 over the X fraction and low integer byte, after the original window build.
39:B802  16   8   SEP #$20
39:B804   8   8   LDA #$04
39:B806   8   8   STA $01           ; Enter phase four without incrementing the counter.
39:B808   8   8   BRA $39:B84E
```

### 39:B861

Advance release by one on each subsequent visit.

```asm
; Source    M   X   Instruction       Interpretation
39:B861   8   8   REP #$20
39:B863  16   8   INC $04           ; The first value used for the moving edge is 1281.
39:B865  16   8   LDA $04
39:B867  16   8   STA $000E
39:B86A  16   8   CMP #$05FF
39:B86D  16   8   SEP #$20
39:B86F   8   8   BCS $39:B876      ; Equality at 1535 skips the last build.
39:B871   8   8   JSR $B89F         ; At camera Y=1280 the first 223 builds admit visible interior lines. The next 31 take the fallback.
39:B874   8   8   BRA $39:B84E
```

### 39:B876

At update 255 release the player and three masks.

```asm
; Source    M   X   Instruction       Interpretation
39:B876   8   8   JSL $04D1EF       ; Player state $041E permits the helper to queue $80.
39:B87A   8   8   STZ $1F25
39:B87D   8   8   STZ $1F26
39:B880   8   8   STZ $1F27
39:B883   8   8   BRA $39:B81C      ; Join the common release path before returning.
```

### 39:B81C

Restore the ordinary layer masks and retire the event.

```asm
; Source    M   X   Instruction       Interpretation
39:B81C   8   8   LDA #$80
39:B81E   8   8   TRB $1F3F         ; Remove the shared $1F3F claim.
39:B821   8   8   LDA #$13
39:B823   8   8   STA $00C1
39:B826   8   8   STA $212C         ; TM=$13, TS=0.
39:B829   8   8   STZ $00C2
39:B82C   8   8   STZ $212D
39:B82F   8   8   STZ $2124
39:B832   8   8   STZ $00C6
39:B835   8   8   STZ $2130
39:B838   8   8   STZ $00C9
39:B83B   8   8   STZ $2131         ; Disable color math.
39:B83E   8   8   STZ $00CA
39:B841   8   8   STZ $212E
39:B844   8   8   STZ $1FA9
39:B847   8   8   JSR $B84F         ; Remove the descriptor and physical bit.
39:B84A   8   8   JML $02D917
```

### 39:B84F

Ordinary cleanup and suspension share this helper.

```asm
; Source    M   X   Instruction       Interpretation
39:B84F   8   8   BIT $00
39:B851   8   8   BVC $39:B858
39:B853   8   8   LDX $03
39:B855   8   8   STZ $08D1,X       ; Use the descriptor offset saved in the slot.
39:B858   8   8   STZ $1F60
39:B85B   8   8   LDA #$01
39:B85D   8   8   TRB $1F53         ; Clear bit zero used by $02:DF16.
39:B860   8   8   RTS
```

### 02:DF16

Physical query with candidate integer Y supplied in A.

```asm
; Source    M   X   Instruction       Interpretation
02:DF16  16   8   PHP
02:DF17  16   8   REP #$20
02:DF19  16   8   STA $0002         ; Preserve the full word at absolute $0002.
02:DF1C  16   8   LDA $1FAE
02:DF1F  16   8   AND #$00FF
02:DF22  16   8   CMP #$0004
02:DF25  16   8   BNE $02:DF2F
02:DF27  16   8   LDA #$03C0        ; Stage 04 always compares against 960, including during the drain.
02:DF2A  16   8   STA $0000
02:DF2D  16   8   BRA $02:DF4E
```

### 02:DF2F

Stage $0B changes physical surface with camera X.

```asm
; Source    M   X   Instruction       Interpretation
02:DF2F  16   8   CMP #$000B
02:DF32  16   8   BNE $02:DF4C
02:DF34  16   8   LDA $1E5D
02:DF37  16   8   CMP #$1000        ; Use $0830 below 4096.
02:DF3A  16   8   BCS $02:DF44      ; At or beyond 4096 use $0200.
02:DF3C  16   8   LDA #$0830
02:DF3F  16   8   STA $0000
02:DF42  16   8   BRA $02:DF4E
```

### 02:DF44

Second stage $0B range.

```asm
; Source    M   X   Instruction       Interpretation
02:DF44  16   8   LDA #$0200        ; Threshold 512.
02:DF47  16   8   STA $0000
02:DF4A  16   8   BRA $02:DF4E
```

### 02:DF4E

Gate the sign test with global bit zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4E  16   8   LDA $1F53
02:DF51  16   8   BIT #$0001
02:DF54  16   8   BEQ $02:DF61      ; A disabled controller returns clear.
02:DF56  16   8   LDA $0002
02:DF59  16   8   CMP $0000
02:DF5C  16   8   BMI $02:DF61      ; Equality is wet here. The positive path restores P and sets carry.
02:DF5E  16   8   PLP
```

### 02:DF61

Dry path.

```asm
; Source    M   X   Instruction       Interpretation
02:DF61  16   8   PLP               ; Restore P before CLC and RTL.
```

## Sources

- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-03.md`
- `docs/parity/native-code/x3/x3-event-0e.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-map-animation.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-actor-hotareeca.md`
- `docs/parity/native-code/x3/x3-shared-00b67a.md`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-shared-039005.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-placements/x3.md`
- `docs/parity/native-hdma-tables/README.md`
- `docs/bosses/review/x3-room-doors/Timing.md`
- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp/Engine/X3Water.cs`
- `XSharp/Engine/SceneryOverlay.cs`

## Open questions

- Regression. test_x3_water_math checks all five placed markers. In the four regular cases, grant the real $7E:2239 queue a visit at each worker wait. The same resources yield three identical requests. At stage $04 X=2592 and Y=832 the published runs are 127+1 at (0,0), 127+113 at (0,255), and one at (0,0). At X>0 the first open line is index 128. In the projected 224-line image use (screenY+1+VOFS) modulo 256 for BG3. At index 127 that is already the top tile row, but window 1 still clips it. At 128, screen X=1,3,21 gives CGRAM $0A,$0B,$09. At index 135 the interior selects $0E. Tile descriptors $2802..2805 fill the first 32 cells, followed by 992 entries $2C01. This checks selectors and individual sample points without exporting a page.
- Color. The four $22 phases write $28C2/$1840/$1840, $3482/$1840/$2882, $1840/$1840/$28C2 and $2882/$1840/$3482. The physical stage 04 controller does not advance that independent clock. Both sampled OBJ palettes are below four. Their exemption concerns a main OBJ. With high-priority opaque BG3 on main and the sampled object on sub, $1840 plus player color $40C4 halves to $2C82 and $1840 plus HP meter color $0C63 halves to $1041. These are floor averages in each five-bit channel before brightness. The point test verifies CPU commands, resource offsets and indices. It does not resolve final OBJ coverage, priority collisions, a missing second operand or hardware presentation time.
- Door. water_drain starts at player (4560,1455) and camera (4352,1280) after supplying a cleared room, window #49 and panel #98. Hold Right. Opening begins at t18, crossing starts at t110, scroll equality at t228 and both retirement and arming occur at t321. $BD retains 4352 throughout the restricted event passes, although the camera reaches 4608. At t322..544 the first interior row runs from 1 to 223. At t545..575 only (0,0) remains. $BF stays $FF21. On t576 the channel is disabled, the Y=1455 query turns dry and $80 is pending. The active player is idle on t577. No live traversal of the preceding fight, interrupt latency or contention among display producers is assumed.
- Other stages. The $0A #126 control retires after its first built table while leaving the source latch and display state in place. $0B #22 and #83 select the same jobs but apply the blue-bit edits. The sampled CP0 words at indices 9,10,11,14 become $38C2,$2840,$2840,$2840. Treat these as explicit marker controls. Later palette writes and cleanup by other actors require stage traces.
- XSharp. BossDoorMaps and BossDoor.AdvanceHold use the same 255 count on the matching stage 04 panel. Test the lock and residual span independently because native arming requires the active event, camera threshold and player route. X3Water.Surface matches the stationary physical thresholds. The moving upper edge must be read separately for drawing. SceneryOverlay describes a snow pass followed by the HUD. Check a water renderer with the meter as a sub-screen operand before assuming that order here.
- Entrance control. In water_entrance, start at stage 04 CP1, hold Right and also B on zero-based t62..97. X=2559 to 2560 brings camera X from 2431 to 2432. This admits #49 at $1D78 on t124. Its first execution on t125 is blocked from posting by the active object task. Supply completion after t126 and each subsequent worker grant as documented in the test. The first active build at t130 has no interior. Camera Y=733 to 740 gives the first interval [220,224) at t199. At t245 the player is (2681,960), action $12/02, camera (2560,832), HDMA interval [128,224). These indices refer to CPU output and do not include a display-frame delay.
