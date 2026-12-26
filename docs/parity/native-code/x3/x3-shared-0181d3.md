# X3 — Optional stage entry, two palette requests and the three command positions

$01:81D3 (headerless file offset $0081D3). The two calls pass M8/X8, D=$0D18 and DBR=$06. The helper forces the actor X word to zero or 255 according to A low and always writes 128 into the player X word before the shared positional request. Command $2B reaches the CPU queue with companion $C0 on the first call and $3F on the second. Between them, a separate nonpositional call uses companion zero on the same command. The two palette copies at $01:81A6 and $01:81BC increment the pending byte before the corresponding positional calls. This covers request order only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Route D=$0D18 | +$05 | 2 | Synthetic X coordinate. The helper overwrites the whole word on each call. | `01:81DA`, `01:81E1`, `01:8008` |
| Route D=$0D18 | +$35 | 1 | 31 for the fixed-color ramp, then 255 for the phase with the nonpositional call. | `80:C029`, `80:C05A`, `80:C063`, `80:C06B`, `80:C092` |
| Low WRAM | $09DD | 2 | Player X replaced by 128 and left at that value. | `01:81E6`, `01:800B` |
| Low WRAM | $09A2 | 32 | Sixteen command and companion pairs for the ordinary even cursor range. | `01:8037`, `01:803B` |
| Low WRAM | $09D3 | 1 | Even byte cursor. Initial 30 wraps to zero after one pair. | `01:8034`, `01:8041`, `01:8043` |
| Low WRAM | $00A1 | 1 | Pending palette work byte. Both row helpers increment it. | `01:81B8`, `01:81CE` |
| Low WRAM | $0320 | 64 | Two adjacent 32-byte rows staged at different route boundaries. | `01:81AC`, `01:81B2`, `01:81C2`, `01:81C8` |
| Low WRAM | $00D3 | 1 | Primary state advances from six to eight, then $0A and $0C. | `00:C04E`, `80:C067`, `80:C0A4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C030` | `A6 81 01` | encoded | `01:81A6` | `80:C02F` | First palette row. |
| `00:C049` | `D3 81 01` | encoded | `01:81D3` | `00:C048` | First position. |
| `80:C080` | `29 81 01` | encoded | `01:8129` | `80:C07F` | Last actor group. |
| `80:C086` | `2B 80 01` | encoded | `01:802B` | `80:C085` | Zero companion. |
| `80:C099` | `BC 81 01` | encoded | `01:81BC` | `80:C098` | Second palette row. |
| `80:C09F` | `D3 81 01` | encoded | `01:81D3` | `80:C09E` | Second position. |
| `01:81EE` | `00 80 01` | encoded | `01:8000` | `01:81ED` | Positional queue entry. |
| `00:C040` | `62 81` | `00` | `00:8162` | `00:C03F` | First synchronization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:81D3

Test only the caller’s low byte.

```asm
; Source    M   X   Instruction       Interpretation
01:81D3   8   8   REP #$20
01:81D5  16   8   AND #$00FF        ; Clear B before testing. A high alone cannot select the second position.
01:81D8  16   8   BNE $01:81DE
01:81DA  16   8   STZ $05           ; For low zero clear the entire route X word.
01:81DC  16   8   BRA $01:81E3
```

### 01:81DE

Nonzero position and common command.

```asm
; Source    M   X   Instruction       Interpretation
01:81DE  16   8   LDA #$00FF        ; Any nonzero input gives positive 255, including $80 and $FF.
01:81E1  16   8   STA $05
01:81E3  16   8   LDA #$0080
01:81E6  16   8   STA $09DD         ; Assign the player X word 128 on both paths. Neither previous X word is restored.
01:81E9  16   8   SEP #$20
01:81EB   8   8   LDA #$2B          ; Use the same command number regardless of the selector.
01:81ED   8   8   JML $018000       ; Tail-transfer to the reviewed signed-offset entry. Its RTL returns directly to the route.
```

### 80:C01A

First setup after the phase-six countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:C01A   8   8   LDA #$17
80:C01C   8   8   STA $00C1
80:C01F   8   8   STZ $00C9
80:C022   8   8   LDA #$3F
80:C024   8   8   STA $00CA
80:C027   8   8   LDA #$1F
80:C029   8   8   STA $35           ; Start the fixed-color countdown at 31.
80:C02B   8   8   JSL $01819A       ; Publish the initial intensity.
80:C02F   8   8   JSL $0181A6       ; Stage the first 32-byte row. The mirrored bank-zero continuation changes D for a group load and yields before the command.
```

### 00:C033

First request and next state.

```asm
; Source    M   X   Instruction       Interpretation
00:C033   8   8   PEA $0000
00:C036   8   8   PLD               ; D zero for the group request.
00:C037   8   8   JSR $8824
00:C03A   8   8   LDY #$C8
00:C03C   8   8   JSR $B47A
00:C03F   8   8   JSR $8162         ; The first command follows this synchronization point.
00:C042   8   8   PEA $0D18
00:C045   8   8   PLD               ; Restore D=$0D18 before touching the route X word.
00:C046   8   8   LDA #$00
00:C048   8   8   JSL $0181D3       ; Selector zero gives difference minus 128, halved to minus 64.
00:C04C   8   8   LDA #$08
00:C04E   8   8   STA $00D3         ; Continue at state eight.
00:C051   8   8   RTS
```

### 80:C052

State eight in the fixed-color review.

```asm
; Source    M   X   Instruction       Interpretation
80:C052   8   8   LDA $35
80:C054   8   8   BMI $80:C05D      ; After 32 decrements the negative path runs on visit 33.
80:C056   8   8   JSL $01819A
80:C05A   8   8   DEC $35           ; Publish before the decrement.
80:C05C   8   8   RTS
```

### 80:C05D

State-eight exit.

```asm
; Source    M   X   Instruction       Interpretation
80:C05D   8   8   LDA #$30
80:C05F   8   8   STA $35           ; Transient value 48.
80:C061   8   8   LDA #$FF
80:C063   8   8   STA $35           ; Replace it with 255 before entering state $0A.
80:C065   8   8   LDA #$0A
80:C067   8   8   STA $00D3         ; Use the pre-decrement path next.
80:C06A   8   8   RTS
```

### 80:C06B

State $0A before expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:C06B   8   8   DEC $35
80:C06D   8   8   BEQ $80:C08B      ; A decrement to zero selects the second setup.
80:C06F   8   8   LDA $35
80:C071   8   8   CMP #$18          ; At remaining 24, visit 231 from 255, request the last actor group.
80:C073   8   8   BNE $80:C0A7
80:C075   8   8   LDA #$00
80:C077   8   8   STA $0000
80:C07A   8   8   LDA #$03
80:C07C   8   8   STA $0001
80:C07F   8   8   JSL $018129       ; Create subtypes two, one and zero as reviewed under actor $69.
80:C083   8   8   LDA #$2B
80:C085   8   8   JSL $01802B       ; Use the nonpositional entry for the intervening command. It supplies Y zero.
80:C089   8   8   BRA $80:C0A7
```

### 80:C08B

State $0A on expiry.

```asm
; Source    M   X   Instruction       Interpretation
80:C08B   8   8   LDA #$3F
80:C08D   8   8   STA $00CA
80:C090   8   8   LDA #$1F
80:C092   8   8   STA $35           ; On visit 255 reload the fixed-color countdown.
80:C094   8   8   JSL $01819A
80:C098   8   8   JSL $0181BC       ; Stage the next row before replacing the two X words.
80:C09C   8   8   LDA #$01
80:C09E   8   8   JSL $0181D3       ; Selector one gives difference 127 and companion 63.
80:C0A2   8   8   LDA #$0C
80:C0A4   8   8   STA $00D3         ; State $0C follows immediately, without another yield inside this block.
80:C0A7   8   8   RTS
```

### 01:81A6

First row.

```asm
; Source    M   X   Instruction       Interpretation
01:81A6   8   8   PHB
01:81A7   8   8   REP #$30
01:81A9  16  16   LDX #$B180        ; Source $0C:B180.
01:81AC  16  16   LDY #$0320        ; Destination $00:0320.
01:81AF  16  16   LDA #$001F
01:81B2  16  16   MVN $0C,$00       ; Move 32 bytes. The count register starts at 31.
01:81B5  16  16   SEP #$30
01:81B7   8   8   PLB               ; Restore DBR after the move.
01:81B8   8   8   INC $00A1         ; Increment the pending byte modulo 256. N/Z reflect the result.
01:81BB   8   8   RTL               ; B:A=$FFFF, X=$A0, Y=$40 and both widths eight. D, C and V survive.
```

### 01:81BC

Second row.

```asm
; Source    M   X   Instruction       Interpretation
01:81BC   8   8   PHB
01:81BD   8   8   REP #$30
01:81BF  16  16   LDX #$B1A0        ; Source $0C:B1A0.
01:81C2  16  16   LDY #$0340        ; Destination $00:0340.
01:81C5  16  16   LDA #$001F
01:81C8  16  16   MVN $0C,$00       ; Move the adjacent 32 bytes.
01:81CB  16  16   SEP #$30
01:81CD   8   8   PLB
01:81CE   8   8   INC $00A1         ; Increment the pending byte again, including possible wrap to zero.
01:81D1   8   8   RTL               ; B:A=$FFFF, X=$C0 and Y=$60. Same widths and status contract as the previous entry.
```

### 01:8000

Inputs to the previously reviewed signed-offset calculation.

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHX
01:8001   8   8   PHY
01:8002   8   8   PHP               ; Save incoming status after stacking the indexes.
01:8003   8   8   REP #$20
01:8005  16   8   SEP #$10
01:8007  16   8   PHA
01:8008  16   8   LDA $05           ; Read the selected zero or 255.
01:800A  16   8   SEC
01:800B  16   8   SBC $09DD         ; Subtract 128 as a word.
01:800E  16   8   BPL $01:801E      ; Use the positive half for the second call.
```

### 01:8010

Negative path.

```asm
; Source    M   X   Instruction       Interpretation
01:8010  16   8   LSR A
01:8011  16   8   ORA #$8000        ; Restore the sign bit after LSR to form $FFC0.
01:8014  16   8   CMP #$FF81
01:8017  16   8   BPL $01:8027      ; No saturation is needed here.
01:8019  16   8   LDA #$FF81
01:801C  16   8   BRA $01:8027
```

### 01:801E

Positive path and common positional transfer.

```asm
; Source    M   X   Instruction       Interpretation
01:801E  16   8   LSR A             ; 127 shifts to 63.
01:801F  16   8   CMP #$007F
01:8022  16   8   BMI $01:8027
01:8024  16   8   LDA #$007F
01:8027  16   8   TAY               ; Y is a byte, either $C0 or $3F on the two calls.
01:8028  16   8   PLA               ; Restore the command word. Its high byte is zero.
01:8029  16   8   BRA $01:8032
```

### 01:802B

Separate zero-companion request.

```asm
; Source    M   X   Instruction       Interpretation
01:802B   8   8   PHX
01:802C   8   8   PHY
01:802D   8   8   PHP
01:802E   8   8   SEP #$10
01:8030   8   8   LDY #$00          ; The earlier call at remaining 24 selects zero without inspecting positions.
```

### 01:8032

Shared ring writer shown with the positional widths.

```asm
; Source    M   X   Instruction       Interpretation
01:8032  16   8   SEP #$31          ; Force both widths to bytes. The nonpositional path arrives with M8.
01:8034   8   8   LDX $09D3
01:8037   8   8   STA $09A2,X       ; Write command before companion at the old cursor.
01:803A   8   8   TYA
01:803B   8   8   STA $09A3,X       ; Companion byte.
01:803E   8   8   INX
01:803F   8   8   INX
01:8040   8   8   TXA
01:8041   8   8   AND #$1E          ; Advance by two and keep the even low five bits.
01:8043   8   8   STA $09D3
01:8046   8   8   PLP               ; Restore the pre-calculation status.
```

### 01:8047

Return directly through the original long-call frame.

```asm
; Source    M   X   Instruction       Interpretation
01:8047   8   8   PLY
01:8048   8   8   PLX               ; The final index pull sets N/Z from the caller’s X.
01:8049   8   8   RTL               ; Positional return leaves A equal to the new byte cursor, B zero, X/Y restored. C, V, D, DBR and stack depth survive.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-shared-01819a.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-018000.md`
- `docs/parity/native-code/x3/x3-service-01802b.md`
- `docs/parity/native-code/x3/x3-actor-69.md`
- `XSharp/Engine/NativeSounds.cs`
- `XSharp/Engine/Sound/NativeSoundPlayback.cs`

## Open questions

- Regression. Use ring offset 28 and leave consumption disabled. Run the two positional calls with the intervening countdown. Check companion order $C0, $00, $3F and final cursor two. Exercise high-only selector bits, all 16 valid cursors, transfer bounds and pending-byte overflow.
- NativeSoundRequest carries a command, context and host metadata. There is no explicit signed companion byte on that record. Preserve the CPU-visible byte separately when comparing requests, including the intermediate zero. No playback or audible positioning is inferred.
- The fixture resumes at the post-yield PC with the staging buffer intact. Verify the actual reader schedule, palette consumption and any intervening coordinate writes in a live optional stage entry.
