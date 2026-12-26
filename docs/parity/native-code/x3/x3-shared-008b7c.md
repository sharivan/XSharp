# X3 — Opening scratch reset versus the menu’s full player-area clear

$00:8B7C (headerless file offset $000B7C). $00:8B7C clears 24 bytes in ascending order. The bank-$07 opening calls it through $00:8B78 (file $000B78). Menu completion uses $00:90DE (file $0010DE) to clear 272 bytes in descending word order before selecting the successor. Both begin at the usual player base $09D8, independently of D. In this sequence the short range is also used as opening scratch. The long clear ends immediately before the three armor records at $0AE8. These routines use DBR=$06 to reach the low WRAM mirror.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09D8 | 24 | Opening scratch window. Also the first 24 bytes of the player area. | `00:8B7E`, `00:8B9F`, `00:90E3` |
| Low WRAM | $09DE | 1 | Seeded to one only at the reviewed near call. | `00:8B87`, `00:8981` |
| Low WRAM | $09E6 | 1 | Second one-byte seed, eight bytes after the first. | `00:8B93`, `00:8984` |
| Low WRAM | $09E9 | 2 | Odd-address word from $06:B11D for the far caller. | `07:807D`, `07:8080` |
| Low WRAM | $09ED | 2 | Odd-address word from $06:B11F for opening movement. | `07:8083`, `07:8086` |
| Low WRAM | $09F0 | 248 | Additional bytes cleared only by the full loop. Includes ordinary HP at $09FF and mapped-input history at $0A0E through $0A13. | `00:90E0`, `00:90E3`, `00:90E8` |
| D zero | +$3A | 1 | Phase latch preventing repeated transition requests. | `00:8FCD`, `00:8FD3` |
| D zero | +$3C | 1 | Menu selection before scaling. | `00:8FE5`, `00:902E`, `00:903C` |
| D zero | +$70 | 1 | Nonzero task status defers the reset. | `00:8FD8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:897D` | `7C 8B` | `00` | `00:8B7C` | `00:897C` | Near reset. |
| `00:8988` | `79 88 00` | encoded | `00:8879` | `00:8987` | Yield and check Start. |
| `07:8078` | `78 8B 00` | encoded | `00:8B78` | `07:8077` | Long bridge. |
| `00:8B79` | `7C 8B` | `00` | `00:8B7C` | `00:8B78` | Same short body. |
| `00:8FD6` | `7B 86` | `00` | `00:867B` | `00:8FD5` | Request transition. |
| `00:8FDE` | `DE 90` | `00` | `00:90DE` | `00:8FDD` | Full reset. |
| `00:8FE3` | `61 85` | `00` | `00:8561` | `00:8FE2` | Queue the command. |
| `00:8FFC` | `7F 99` | `00` | `00:997F` | `00:8FFB` | Initialize life cycle. |
| `00:9026` | `87 99` | `00` | `00:9987` | `00:9025` | Dispatch with phase already set. |
| `00:9032` | `AA E9` | `00` | `00:E9AA` | `00:9031` | Third choice service. |
| `00:8FEC` | `F2 8F` | `00` | `00:8FF2` | `00:8FE9` | Choice zero. |
| `00:8FEE` | `FE 8F` | `00` | `00:8FFE` | `00:8FE9` | Choice one. |
| `00:8FF0` | `31 90` | `00` | `00:9031` | `00:8FE9` | Choice two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8B78

Long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:8B78   8   8   JSR $8B7C         ; The opening reaches the identical short reset, without an extra status save.
00:8B7B   8   8   RTL
```

### 00:8B7C

Twelve explicit word clears.

```asm
; Source    M   X   Instruction       Interpretation
00:8B7C   8   8   REP #$20          ; Only A is widened. The index width never changes.
00:8B7E  16   8   STZ $09D8         ; First two bytes at the player base.
00:8B81  16   8   STZ $09DA
00:8B84  16   8   STZ $09DC
00:8B87  16   8   STZ $09DE         ; This pair includes the byte at $09DE seeded after the near call.
00:8B8A  16   8   STZ $09E0
00:8B8D  16   8   STZ $09E2
00:8B90  16   8   STZ $09E4
00:8B93  16   8   STZ $09E6         ; This pair begins at the second byte later set to one.
00:8B96  16   8   STZ $09E8
00:8B99  16   8   STZ $09EA
00:8B9C  16   8   STZ $09EC
00:8B9F  16   8   STZ $09EE         ; Last word $09EE/$09EF.
00:8BA2  16   8   SEP #$20
00:8BA4   8   8   RTS               ; RTS with byte A. B:A, X, Y, flags other than M, D and DBR survive.
```

### 00:8969

Near caller.

```asm
; Source    M   X   Instruction       Interpretation
00:8969   8   8   REP #$20
00:896B  16   8   STZ $00B5
00:896E  16   8   STZ $00B9
00:8971  16   8   LDA #$0100        ; Set both vertical scroll words to $0100.
00:8974  16   8   STA $00B7
00:8977  16   8   STA $00BB
00:897A  16   8   SEP #$20
00:897C   8   8   JSR $8B7C         ; Clear the opening scratch without erasing these scroll values.
00:897F   8   8   LDA #$01
00:8981   8   8   STA $09DE         ; Set $09DE to one.
00:8984   8   8   STA $09E6         ; Set $09E6 to one.
00:8987   8   8   JSL $008879       ; The two stores precede the yield and Start check.
```

### 07:8074

Far caller.

```asm
; Source    M   X   Instruction       Interpretation
07:8074   8   8   INC $1FDD
07:8077   8   8   JSL $008B78       ; Use the long bridge.
07:807B   8   8   REP #$20
07:807D  16   8   LDA $B11D         ; The ordinary data bank supplies $0010.
07:8080  16   8   STA $09E9         ; Populate $09E9/$09EA after clearing.
07:8083  16   8   LDA $B11F
07:8086  16   8   STA $09ED         ; The second seed at $06:B11F is zero. This word is later decremented in opening substeps zero and one.
```

### 00:8FCD

Menu completion gate.

```asm
; Source    M   X   Instruction       Interpretation
00:8FCD   8   8   LDX $3A
00:8FCF   8   8   BNE $00:8FD8      ; A set phase skips transition installation.
00:8FD1   8   8   BRA $00:8FD3
```

### 00:8FD3

Start transition.

```asm
; Source    M   X   Instruction       Interpretation
00:8FD3   8   8   INC $3A
00:8FD5   8   8   JMP $867B         ; First visit requests the transition and leaves the record alone.
```

### 00:8FD8

Subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
00:8FD8   8   8   LDA $70
00:8FDA   8   8   BEQ $00:8FDD      ; A zero task byte is required before the full clear.
00:8FDC   8   8   RTS
```

### 00:8FDD

Post-transition menu branch.

```asm
; Source    M   X   Instruction       Interpretation
00:8FDD   8   8   JSR $90DE         ; Clear all 272 bytes regardless of menu choice.
00:8FE0   8   8   LDY #$02
00:8FE2   8   8   JSR $8561         ; Enqueue the existing ($F6,$02) command after the clear.
00:8FE5   8   8   LDA $3C
00:8FE7   8   8   ASL A             ; Double menu choice in byte A.
00:8FE8   8   8   TAX
00:8FE9   8   8   JMP ($8FEC,X)     ; The three verified offsets are zero, two and four. This code has no local bound check.
```

### 00:90DE

Descending word loop.

```asm
; Source    M   X   Instruction       Interpretation
00:90DE   8   8   REP #$30
00:90E0  16  16   LDX #$010E        ; Word X starts at byte displacement 270.
00:90E3  16  16   STZ $09D8,X       ; The first store covers $0AE6/$0AE7, the last $09D8/$09D9.
00:90E6  16  16   DEX
00:90E7  16  16   DEX
00:90E8  16  16   BPL $00:90E3      ; The zero displacement is included before X underflows to $FFFE.
00:90EA  16  16   SEP #$30          ; Truncate both indexes. The previous word DEX has set N and cleared Z.
00:90EC   8   8   RTS               ; A and B unchanged, X=$FE, Y low retained. C, V, D and DBR survive.
```

### 00:8FF2

Menu choice zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8FF2   8   8   STZ $09D9         ; The three phase bytes are explicitly cleared a second time.
00:8FF5   8   8   STZ $09DA
00:8FF8   8   8   STZ $09DB
00:8FFB   8   8   JMP $997F         ; Enter the life-cycle initializer.
```

### 00:8FFE

Menu choice one.

```asm
; Source    M   X   Instruction       Interpretation
00:8FFE   8   8   LDX #$00
00:9000   8   8   JSR $87D7
00:9003   8   8   LDX #$01
00:9005   8   8   JSR $87D7
00:9008   8   8   JSR $85C5
00:900B   8   8   JSR $8841
00:900E   8   8   JSR $8824
00:9011   8   8   JSR $86F5
00:9014   8   8   JSR $ED42
00:9017   8   8   LDA $7FCFE0       ; Test a separate long-WRAM byte after the common preparation calls.
00:901B   8   8   BNE $00:9028
00:901D   8   8   LDA #$02
00:901F   8   8   STA $D0
00:9021   8   8   STZ $D1
00:9023   8   8   STZ $D2
00:9025   8   8   JMP $9987         ; With zero, enter the dispatcher directly at phase two.
```

### 00:9028

Alternate completion of choice one.

```asm
; Source    M   X   Instruction       Interpretation
00:9028   8   8   STZ $39
00:902A   8   8   STZ $3A
00:902C   8   8   STZ $3B
00:902E   8   8   STZ $3C           ; Clear the menu choices through $3C.
00:9030   8   8   RTS
```

### 00:9031

Menu choice two.

```asm
; Source    M   X   Instruction       Interpretation
00:9031   8   8   JSR $E9AA         ; A different service precedes the reset of the menu state.
00:9034   8   8   STZ $38
00:9036   8   8   STZ $39
00:9038   8   8   STZ $3A
00:903A   8   8   STZ $3B
00:903C   8   8   STZ $3C
00:903E   8   8   LDA #$02
00:9040   8   8   STA $38           ; Continue at mode two.
00:9042   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-0084ca.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-008669.md`
- `docs/parity/native-code/x3/x3-shared-008561.md`
- `docs/parity/native-code/x3/x3-shared-00da7f.md`
- `docs/parity/native-code/x3/x3-actor-07.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. Mark both ends and adjacent bytes, check the exact write order for all 12 or 136 words, then exercise the two distinct seed paths. Hold $70 nonzero and verify all three choices only write after the gate opens.
- BizHawkStart.PlayerInitialized tests $09D9 against two for X3. Its position and HP readers use $09DC, $09DF and $09FF. The short reset can erase the position while leaving stale HP, then set the high integer X byte to one. Treat these as opening scratch unless the phase also admits gameplay. The full clear leaves equipment bytes at $1FD1 and the armor records intact. Compare the next initializer before assuming a fresh equipment state.
