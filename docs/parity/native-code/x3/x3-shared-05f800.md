# X3 — Ordinary CX4 startup diagnostics and their WRAM boundaries

$05:F800 (headerless file offset $02F800). The $00:D943 long call enters with D=0, DBR=$06 and native binary M8 X8. The ordinary dispatch selected when $00AF bit seven is clear runs six checks, including the register check twice. Completion folds eight result bytes. The loop yields once even after selecting an exit. This review follows CPU accesses and the non-extended path. The test fixture supplies readback from the cartridge.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00AF | 1 | High bit selects the longer diagnostic. | `05:F856`, `05:F859` |
| Low WRAM | $00C3 | 1 | Interrupt control shadow, bit seven changed before each test and restored afterward. | `05:FADB`, `05:FAE4` |
| Low WRAM | $00D0 | 2 | Outer state and subtest byte offset. | `05:F800`, `05:F802`, `05:F80C`, `05:F86B`, `05:F887`, `05:F8EB` |
| Low WRAM | $00D6 | 1 | Zero continues, positive exits, negative waits for input. | `05:F806`, `05:F817`, `05:F8A1`, `05:F8A6`, `05:F8B1` |
| Low WRAM | $00D8 | 1 | Test number for messages and flags. | `05:FA62`, `05:FA8C` |
| Low WRAM | $00DA | 1 | Extended-mode latch. | `05:F80A`, `05:F85D`, `05:F89B`, `05:FA64` |
| Low WRAM | $1F53 | 9 | Nine cleared result bytes. The first counts register mismatches. Only offsets zero through seven affect the final fold. | `05:F850`, `05:F8AA`, `05:F8CB`, `05:F8DE`, `05:F91C`, `05:F95C`, `05:FA18`, `05:FA53` |
| CX4 window in DBR $06 | $6000 | 3072 | Working memory exercised by the sixteen descending test values at each descending address. Command $5C also supplies a 48-byte reply at the start. | `05:F94F`, `05:F952`, `05:FA0E` |
| CX4 window in DBR $06 | $7F80 | 48 | Sixteen triplets. The command $89 reply uses the first three positions. | `05:F902`, `05:F905`, `05:F908`, `05:FA3C`, `05:FA43`, `05:FA4A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:F848` | `4E F8` | `05` | `05:F84E` | `05:F80E` | Select mode. |
| `05:F84A` | `6E F8` | `05` | `05:F86E` | `05:F80E` | Extended tests. |
| `05:F84C` | `87 F8` | `05` | `05:F887` | `05:F80E` | Ordinary tests. |
| `05:F88D` | `B7 F8` | `05` | `05:F8B7` | `05:F889` | Control readback. |
| `05:F88F` | `F4 F8` | `05` | `05:F8F4` | `05:F889` | Triplet patterns. |
| `05:F891` | `3A F9` | `05` | `05:F93A` | `05:F889` | Working memory. |
| `05:F893` | `FA F9` | `05` | `05:F9FA` | `05:F889` | Command $5C. |
| `05:F895` | `2A FA` | `05` | `05:FA2A` | `05:F889` | Command $89. |
| `05:F897` | `B7 F8` | `05` | `05:F8B7` | `05:F889` | Recheck registers. |
| `05:F899` | `9B F8` | `05` | `05:F89B` | `05:F889` | Fold results. |
| `05:F873` | `B7 F8` | `05` | `05:F8B7` | `05:F870` | Control readback. |
| `05:F875` | `F4 F8` | `05` | `05:F8F4` | `05:F870` | Triplet patterns. |
| `05:F877` | `3A F9` | `05` | `05:F93A` | `05:F870` | Working memory. |
| `05:F879` | `79 F9` | `05` | `05:F979` | `05:F870` | Additional test three. |
| `05:F87B` | `90 F9` | `05` | `05:F990` | `05:F870` | Additional test four. |
| `05:F87D` | `A7 F9` | `05` | `05:F9A7` | `05:F870` | Additional test five. |
| `05:F87F` | `FA F9` | `05` | `05:F9FA` | `05:F870` | Command $5C. |
| `05:F881` | `2A FA` | `05` | `05:FA2A` | `05:F870` | Command $89. |
| `05:F883` | `B7 F8` | `05` | `05:F8B7` | `05:F870` | Recheck registers. |
| `05:F885` | `9B F8` | `05` | `05:F89B` | `05:F870` | Fold results. |
| `00:D944` | `00 F8 05` | encoded | `05:F800` | `00:D943` | Device diagnostic. |
| `05:F814` | `83 81 00` | encoded | `00:8183` | `05:F813` | Suspend through the long wrapper. |
| `05:F820` | `8D 86 00` | encoded | `00:868D` | `05:F81F` | Paired-byte message selector. |
| `05:F830` | `83 81 00` | encoded | `00:8183` | `05:F82F` | Suspend through the long wrapper. |
| `05:F862` | `8D 86 00` | encoded | `00:868D` | `05:F861` | Paired-byte message selector. |
| `05:F8BA` | `62 FA` | `05` | `05:FA62` | `05:F8B9` | Remember the test number. |
| `05:F8BD` | `E2 FA` | `05` | `05:FAE2` | `05:F8BC` | Mask the interrupt shadow. |
| `05:F8E9` | `D9 FA` | `05` | `05:FAD9` | `05:F8E8` | Publish the interrupt shadow. |
| `05:F8F2` | `7A FA` | `05` | `05:FA7A` | `05:F8F1` | Report a result. |
| `05:F8F7` | `62 FA` | `05` | `05:FA62` | `05:F8F6` | Remember the test number. |
| `05:F8FA` | `E2 FA` | `05` | `05:FAE2` | `05:F8F9` | Mask the interrupt shadow. |
| `05:F92F` | `D9 FA` | `05` | `05:FAD9` | `05:F92E` | Publish the interrupt shadow. |
| `05:F938` | `7A FA` | `05` | `05:FA7A` | `05:F937` | Report a result. |
| `05:F93D` | `62 FA` | `05` | `05:FA62` | `05:F93C` | Remember the test number. |
| `05:F940` | `E2 FA` | `05` | `05:FAE2` | `05:F93F` | Mask the interrupt shadow. |
| `05:F96E` | `D9 FA` | `05` | `05:FAD9` | `05:F96D` | Publish the interrupt shadow. |
| `05:F977` | `7A FA` | `05` | `05:FA7A` | `05:F976` | Report a result. |
| `05:F9FD` | `62 FA` | `05` | `05:FA62` | `05:F9FC` | Remember the test number. |
| `05:FA00` | `E2 FA` | `05` | `05:FAE2` | `05:F9FF` | Mask the interrupt shadow. |
| `05:FA09` | `A0 26 7E` | encoded | `7E:26A0` | `05:FA08` | Issue the three-register CX4 command. |
| `05:FA1F` | `D9 FA` | `05` | `05:FAD9` | `05:FA1E` | Publish the interrupt shadow. |
| `05:FA28` | `7A FA` | `05` | `05:FA7A` | `05:FA27` | Report a result. |
| `05:FA2D` | `62 FA` | `05` | `05:FA62` | `05:FA2C` | Remember the test number. |
| `05:FA30` | `E2 FA` | `05` | `05:FAE2` | `05:FA2F` | Mask the interrupt shadow. |
| `05:FA39` | `A0 26 7E` | encoded | `7E:26A0` | `05:FA38` | Issue the three-register CX4 command. |
| `05:FA57` | `D9 FA` | `05` | `05:FAD9` | `05:FA56` | Publish the interrupt shadow. |
| `05:FA60` | `7A FA` | `05` | `05:FA7A` | `05:FA5F` | Report a result. |
| `05:FA6E` | `8D 86 00` | encoded | `00:868D` | `05:FA6D` | Paired-byte message selector. |
| `05:FA74` | `83 81 00` | encoded | `00:8183` | `05:FA73` | Suspend through the long wrapper. |
| `05:FA89` | `9A FA` | `05` | `05:FA9A` | `05:FA88` | Set up the message row. |
| `05:FA92` | `8D 86 00` | encoded | `00:868D` | `05:FA91` | Paired-byte message selector. |
| `05:FA98` | `9A FA` | `05` | `05:FA9A` | `05:FA97` | Set up the message row. |
| `05:FADE` | `6B DA 04` | encoded | `04:DA6B` | `05:FADD` | Write the saved control byte. |
| `05:FAE7` | `74 DA 04` | encoded | `04:DA74` | `05:FAE6` | Write the masked control byte. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A652` | `032652` | `05:F8D1`, `05:F8D6` | 9 | 3 | 2 + 1 | 27 | Operand `06:A64F`, first byte index 3. Nine address words with one expected byte each. The loop reads a separate sentinel immediately afterward. |
| `06:A66F` | `03266F` | `05:FA11` | 48 | 1 | 1 | 48 | Reference span for command $5C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D943

Near startup worker calls across banks.

```asm
; Source    M   X   Instruction       Interpretation
00:D943   8   8   JSL $05F800       ; The return stack still belongs to scheduler slot zero.
00:D947   8   8   LDX #$01          ; The caller overwrites X and Y before the next transition.
00:D949   8   8   TXY
```

### 05:F800

Top-level dispatch and optional wait.

```asm
; Source    M   X   Instruction       Interpretation
05:F800   8   8   STZ $D0           ; Reset both dispatch displacements, the result, the current test and the extended-mode latch.
05:F802   8   8   STZ $D1
05:F804   8   8   STZ $D2
05:F806   8   8   STZ $D8
05:F808   8   8   STZ $DA
05:F80A   8   8   STZ $D6
05:F80C   8   8   LDX $D0
05:F80E   8   8   JSR ($F848,X)     ; Use the byte offset in X without doubling.
05:F811   8   8   LDA #$01
05:F813   8   8   JSL $008183       ; Yield once after each handler, including completion.
05:F817   8   8   LDA $D6
05:F819   8   8   BEQ $05:F80C
05:F81B   8   8   BPL $05:F835      ; A positive nonzero result exits. A negative result first requests the status message.
05:F81D   8   8   LDA #$54
05:F81F   8   8   JSL $00868D
05:F823   8   8   LDA $AC           ; Either controller word can end this wait.
05:F825   8   8   ORA $AD
05:F827   8   8   ORA $B2
05:F829   8   8   ORA $B3
05:F82B   8   8   BNE $05:F835
05:F82D   8   8   LDA #$01
05:F82F   8   8   JSL $008183       ; Poll again only after one further suspension.
05:F833   8   8   BRA $05:F823
```

### 05:F835

Common return.

```asm
; Source    M   X   Instruction       Interpretation
05:F835   8   8   STZ $D0           ; Clear all six control bytes, current test and extended-mode latch.
05:F837   8   8   STZ $D1
05:F839   8   8   STZ $D2
05:F83B   8   8   STZ $D3
05:F83D   8   8   STZ $D4
05:F83F   8   8   STZ $D5
05:F841   8   8   STZ $D8
05:F843   8   8   STZ $DA
05:F845   8   8   STZ $D6           ; STZ leaves flags alone. In particular, the positive path retains N=Z=0 from the result read.
05:F847   8   8   RTL               ; Return in M8 X8 with shared D and DBR. Do not consume A, X, Y or flags as a diagnostic API.
```

### 05:F84E

Selector and result clear.

```asm
; Source    M   X   Instruction       Interpretation
05:F84E   8   8   LDX #$08
05:F850   8   8   STZ $1F53,X       ; Clear nine result bytes. Completion checks only the first eight.
05:F853   8   8   DEX
05:F854   8   8   BPL $05:F850
05:F856   8   8   LDA $00AF
05:F859   8   8   BIT #$80          ; Bit seven in the second controller high byte selects the extended table.
05:F85B   8   8   BEQ $05:F869
05:F85D   8   8   INC $DA           ; Increment the latch initialized at entry.
05:F85F   8   8   LDA #$4B
05:F861   8   8   JSL $00868D       ; Request the message before selecting offset two.
05:F865   8   8   LDA #$02
05:F867   8   8   BRA $05:F86B
```

### 05:F869

Default to the normal tests.

```asm
; Source    M   X   Instruction       Interpretation
05:F869   8   8   LDA #$04          ; Without the bit select offset four.
05:F86B   8   8   STA $D0           ; Both branches publish a byte offset.
05:F86D   8   8   RTS
```

### 05:F86E

Extended dispatch boundary.

```asm
; Source    M   X   Instruction       Interpretation
05:F86E   8   8   LDX $D1           ; The extended table uses JMP and adds three other commands. Its device responses were not required by the normal cold-start probe.
05:F870   8   8   JMP ($F873,X)
```

### 05:F887

Short test list.

```asm
; Source    M   X   Instruction       Interpretation
05:F887   8   8   LDX $D1
05:F889   8   8   JSR ($F88D,X)     ; Seven raw word offsets include the completion check. The sixth entry repeats the first check.
05:F88C   8   8   RTS               ; A handler RTS returns to this RTS.
```

### 05:F89B

Extended completion.

```asm
; Source    M   X   Instruction       Interpretation
05:F89B   8   8   LDA $DA
05:F89D   8   8   BEQ $05:F8A4      ; Zero uses the result fold.
05:F89F   8   8   LDA #$FF          ; A nonzero latch forces the message path.
05:F8A1   8   8   STA $D6
05:F8A3   8   8   RTS
```

### 05:F8A4

Normal completion.

```asm
; Source    M   X   Instruction       Interpretation
05:F8A4   8   8   LDA #$01          ; Start at status one.
05:F8A6   8   8   STA $D6
05:F8A8   8   8   LDX #$07
05:F8AA   8   8   LDA $1F53,X       ; Inspect all eight bytes from $1F5A back to $1F53.
05:F8AD   8   8   BEQ $05:F8B3
05:F8AF   8   8   LDA #$FF
05:F8B1   8   8   STA $D6           ; Any nonzero test result changes the exit to $FF. Later successes do not clear this.
05:F8B3   8   8   DEX
05:F8B4   8   8   BPL $05:F8AA
05:F8B6   8   8   RTS
```

### 05:F8B7

Test zero, control register and nine indexed comparisons.

```asm
; Source    M   X   Instruction       Interpretation
05:F8B7   8   8   LDA #$00
05:F8B9   8   8   JSR $FA62         ; Test index zero.
05:F8BC   8   8   JSR $FAE2
05:F8BF   8   8   SEP #$20
05:F8C1   8   8   REP #$10          ; Use word X and Y for absolute addresses. A stays narrow.
05:F8C3   8  16   LDA $7F52
05:F8C6   8  16   CMP $088F         ; $088F comes from the earlier two-bank probe, independent of the table.
05:F8C9   8  16   BEQ $05:F8CE
05:F8CB   8  16   INC $1F53
05:F8CE   8  16   LDY #$0003        ; Skip the leading three-byte entry.
05:F8D1   8  16   LDX $A64F,Y       ; Read a little-endian register address. The sentinel is $FFFF at Y=30.
05:F8D4   8  16   BMI $05:F8E6
05:F8D6   8  16   LDA $A651,Y       ; Byte two supplies the expected readback.
05:F8D9   8  16   CMP $0000,X       ; The actual address is DBR=$06 plus X, never a bank $7F long pointer.
05:F8DC   8  16   BEQ $05:F8E1
05:F8DE   8  16   INC $1F53         ; Count mismatches, including any already recorded by the first pass.
05:F8E1   8  16   INY
05:F8E2   8  16   INY
05:F8E3   8  16   INY
05:F8E4   8  16   BRA $05:F8D1
```

### 05:F8E6

Finish the register check.

```asm
; Source    M   X   Instruction       Interpretation
05:F8E6   8  16   SEP #$10          ; Restore X8 before updating the interrupt shadow.
05:F8E8   8   8   JSR $FAD9
05:F8EB   8   8   INC $D1           ; Each handler advances by two before reporting the result.
05:F8ED   8   8   INC $D1
05:F8EF   8   8   LDA #$00
05:F8F1   8   8   JMP $FA7A
```

### 05:F8F4

Test one, three-byte register groups.

```asm
; Source    M   X   Instruction       Interpretation
05:F8F4   8   8   LDA #$01
05:F8F6   8   8   JSR $FA62
05:F8F9   8   8   JSR $FAE2
05:F8FC   8   8   LDX #$00
05:F8FE   8   8   LDY #$10          ; Sixteen patterns per group.
05:F900   8   8   LDA #$00
05:F902   8   8   STA $7F80,X       ; Repeat the same byte across the triplet before checking each reply.
05:F905   8   8   STA $7F81,X
05:F908   8   8   STA $7F82,X
05:F90B   8   8   CMP $7F80,X
05:F90E   8   8   BNE $05:F91A
05:F910   8   8   CMP $7F81,X
05:F913   8   8   BNE $05:F91A
05:F915   8   8   CMP $7F82,X
05:F918   8   8   BEQ $05:F921
05:F91A   8   8   LDA #$01
05:F91C   8   8   STA $1F54         ; Stop on the first mismatching byte and record one.
05:F91F   8   8   BRA $05:F92E
```

### 05:F921

Move to the next pattern or triplet.

```asm
; Source    M   X   Instruction       Interpretation
05:F921   8   8   CLC
05:F922   8   8   ADC #$11          ; Values $00, $11 through $FF.
05:F924   8   8   DEY
05:F925   8   8   BNE $05:F902
05:F927   8   8   INX
05:F928   8   8   INX
05:F929   8   8   INX
05:F92A   8   8   CPX #$30          ; Offsets zero through $2D in steps of three cover $7F80..7FAF.
05:F92C   8   8   BNE $05:F8FE
05:F92E   8   8   JSR $FAD9
05:F931   8   8   INC $D1           ; Advance even after failure.
05:F933   8   8   INC $D1
05:F935   8   8   LDA #$01
05:F937   8   8   JMP $FA7A
```

### 05:F93A

Test two, the cartridge working memory.

```asm
; Source    M   X   Instruction       Interpretation
05:F93A   8   8   LDA #$02
05:F93C   8   8   JSR $FA62
05:F93F   8   8   JSR $FAE2
05:F942   8   8   REP #$10          ; Use word indexes for $0C00 locations.
05:F944   8  16   LDX #$0BFF
05:F947   8  16   LDA #$FF          ; Start each byte with $FF and test sixteen values.
05:F949   8  16   LDY #$0010
05:F94C   8  16   STA $0000
05:F94F   8  16   STA $6000,X       ; Write $06:6BFF down through $06:6000. This is separate from both WRAM banks.
05:F952   8  16   LDA $6000,X
05:F955   8  16   CMP $0000
05:F958   8  16   BEQ $05:F95F
05:F95A   8  16   LDA #$01
05:F95C   8  16   STA $1F55         ; Record failure and keep testing.
05:F95F   8  16   LDA $0000
05:F962   8  16   SEC
05:F963   8  16   SBC #$11          ; Subtract $11 after each comparison. The final zero is checked before underflow.
05:F965   8  16   DEY
05:F966   8  16   BNE $05:F94C
05:F968   8  16   DEX
05:F969   8  16   BPL $05:F947
05:F96B   8  16   SEP #$10          ; Narrow X and Y. Successful execution checks 49152 writes.
05:F96D   8   8   JSR $FAD9
05:F970   8   8   INC $D1
05:F972   8   8   INC $D1
05:F974   8   8   LDA #$02
05:F976   8   8   JMP $FA7A
```

### 05:F9FA

Test six, command $5C.

```asm
; Source    M   X   Instruction       Interpretation
05:F9FA   8   8   LDA #$06
05:F9FC   8   8   JSR $FA62
05:F9FF   8   8   JSR $FAE2
05:FA02   8   8   LDA #$0E          ; A=$0E, Y=$5C, X=0.
05:FA04   8   8   LDY #$5C
05:FA06   8   8   LDX #$00
05:FA08   8   8   JSL $7E26A0
05:FA0C   8   8   LDX #$2F          ; Compare 48 bytes in descending order.
05:FA0E   8   8   LDA $6000,X
05:FA11   8   8   CMP $A66F,X       ; Reference in data bank $06.
05:FA14   8   8   BEQ $05:FA1B
05:FA16   8   8   LDA #$01
05:FA18   8   8   STA $1F59         ; A mismatch sticks even when later bytes match.
05:FA1B   8   8   DEX
05:FA1C   8   8   BPL $05:FA0E
05:FA1E   8   8   JSR $FAD9
05:FA21   8   8   INC $D1
05:FA23   8   8   INC $D1
05:FA25   8   8   LDA #$06
05:FA27   8   8   JMP $FA7A
```

### 05:FA2A

Test seven, command $89.

```asm
; Source    M   X   Instruction       Interpretation
05:FA2A   8   8   LDA #$07
05:FA2C   8   8   JSR $FA62
05:FA2F   8   8   JSR $FAE2
05:FA32   8   8   LDA #$0E
05:FA34   8   8   LDY #$89
05:FA36   8   8   LDX #$00
05:FA38   8   8   JSL $7E26A0       ; A=$0E, Y=$89, X=0.
05:FA3C   8   8   LDA $7F80         ; Expect the three bytes $36, $43, $05 at the cartridge interface.
05:FA3F   8   8   CMP #$36
05:FA41   8   8   BNE $05:FA51
05:FA43   8   8   LDA $7F81
05:FA46   8   8   CMP #$43
05:FA48   8   8   BNE $05:FA51
05:FA4A   8   8   LDA $7F82
05:FA4D   8   8   CMP #$05
05:FA4F   8   8   BEQ $05:FA56
05:FA51   8   8   LDA #$01
05:FA53   8   8   STA $1F5A         ; Any mismatch sets this byte to one.
05:FA56   8   8   JSR $FAD9
05:FA59   8   8   INC $D1           ; The next offset in the short table repeats the register checks.
05:FA5B   8   8   INC $D1
05:FA5D   8   8   LDA #$07
05:FA5F   8   8   JMP $FA7A
```

### 05:FA62

Per-test setup.

```asm
; Source    M   X   Instruction       Interpretation
05:FA62   8   8   STA $D8           ; Remember the supplied test number, which can differ from the table position.
05:FA64   8   8   LDA $DA
05:FA66   8   8   BEQ $05:FA79      ; Ordinary mode skips the message and wait.
05:FA68   8   8   LDA $D8
05:FA6A   8   8   CLC
05:FA6B   8   8   ADC #$4C          ; In extended mode add $4C before publishing.
05:FA6D   8   8   JSL $00868D
05:FA71   8   8   LDA #$01
05:FA73   8   8   JSL $008183
05:FA77   8   8   LDA $D8
05:FA79   8   8   RTS
```

### 05:FA7A

Per-test result.

```asm
; Source    M   X   Instruction       Interpretation
05:FA7A   8   8   STA $D8
05:FA7C   8   8   TAX               ; Index the result byte by test number.
05:FA7D   8   8   LDA $1F53,X
05:FA80   8   8   BNE $05:FA8C
05:FA82   8   8   LDA $DA
05:FA84   8   8   BEQ $05:FA8B      ; No message in the successful ordinary case.
05:FA86   8   8   LDA #$06          ; Use a six-byte entry for extended success.
05:FA88   8   8   JMP $FA9A
```

### 05:FA8B

Silent success.

```asm
; Source    M   X   Instruction       Interpretation
05:FA8B   8   8   RTS               ; Return to the short-list RTS.
```

### 05:FA8C

Failure message.

```asm
; Source    M   X   Instruction       Interpretation
05:FA8C   8   8   LDA $D8
05:FA8E   8   8   CLC               ; Use the test number stored before dispatch.
05:FA8F   8   8   ADC #$4C
05:FA91   8   8   JSL $00868D
05:FA95   8   8   LDA #$0C          ; Twelve bytes for the failure indication.
05:FA97   8   8   JMP $FA9A
```

### 05:FA9A

Choose the source.

```asm
; Source    M   X   Instruction       Interpretation
05:FA9A   8   8   CMP #$06          ; Six selects the row at zero. Otherwise use row eight.
05:FA9C   8   8   BNE $05:FAA2
05:FA9E   8   8   LDY #$00
05:FAA0   8   8   BRA $05:FAA4
```

### 05:FAA2

Append the message record.

```asm
; Source    M   X   Instruction       Interpretation
05:FAA2   8   8   LDY #$08
05:FAA4   8   8   LDX $A5           ; Byte cursor into $0600.
05:FAA6   8   8   STA $0603,X
05:FAA9   8   8   LDA #$80
05:FAAB   8   8   STA $0600,X       ; Control $80.
05:FAAE   8   8   INX
05:FAAF   8   8   REP #$20
05:FAB1  16   8   LDA $D8           ; Take the low byte of the test number and multiply by 64.
05:FAB3  16   8   AND #$00FF
05:FAB6  16   8   ASL A
05:FAB7  16   8   ASL A
05:FAB8  16   8   ASL A
05:FAB9  16   8   ASL A
05:FABA  16   8   ASL A
05:FABB  16   8   ASL A
05:FABC  16   8   CLC
05:FABD  16   8   ADC #$08F8        ; Destination word starts at $08F8.
05:FAC0  16   8   STA $0600,X
05:FAC3  16   8   INX
05:FAC4  16   8   INX
05:FAC5  16   8   INX
05:FAC6  16   8   LDA $A639,Y       ; Read word pairs in bank $06 until zero.
05:FAC9  16   8   BEQ $05:FAD4
05:FACB  16   8   STA $0600,X
05:FACE  16   8   INX
05:FACF  16   8   INX
05:FAD0  16   8   INY
05:FAD1  16   8   INY
05:FAD2  16   8   BRA $05:FAC6      ; The zero terminator is not copied.
```

### 05:FAD4

Report return.

```asm
; Source    M   X   Instruction       Interpretation
05:FAD4  16   8   STX $A5           ; Publish the cursor and restore byte A.
05:FAD6  16   8   SEP #$20
05:FAD8   8   8   RTS
```

### 05:FAD9

Re-enable the saved interrupt shadow.

```asm
; Source    M   X   Instruction       Interpretation
05:FAD9   8   8   LDA #$80          ; Set bit seven before publishing the shadow.
05:FADB   8   8   TSB $C3
05:FADD   8   8   JSL $04DA6B
05:FAE1   8   8   RTS
```

### 05:FAE2

Suppress interrupts while probing.

```asm
; Source    M   X   Instruction       Interpretation
05:FAE2   8   8   LDA #$80          ; Clear bit seven before writing the masked control register.
05:FAE4   8   8   TRB $C3
05:FAE6   8   8   JSL $04DA74
05:FAEA   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-shared-0087d7.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`

## Open questions

- Regression. test_x3_boot_tail.py runs the ordinary list as part of each startup route. Register echo, writable cartridge RAM, clear busy status and the successful $5C and $89 replies are explicit inputs. These validate CPU tests and memory boundaries only. Neither the device implementation nor the extended command sequence is established by that fixture.
- Separate probes force the mode bit, check the nine initialized bytes, flip one result at a time and supply zero readback to fail the second triplet pattern. A mismatching mapping control and one wrong vector byte give exactly two mismatches in a single register pass.
- XSharp. BizHawkStart reads saved machine state. Preexisting state is insufficient to infer which diagnostics ran or whether an earlier task touched the graphics buffer. Compare the command outcomes on hardware independently of the stage DMA history.
