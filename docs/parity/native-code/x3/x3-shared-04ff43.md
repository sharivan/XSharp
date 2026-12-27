# X3 — A bank-04 corridor lookalike consumes its own return byte

$04:FF43 (headerless file offset $027F43). The local event head at $04:FF29 resembles stage $0A type 2 ID $21. With all four outcome bits set it calls $04:D5B4 after the shake helper's PHP. PLP consumes the low JSL return byte. No normal return to $FF47 follows. The placed event uses $3A:FA48 and a balanced duplicate scan. Its two live patches update 42 map words even when the camera admits no DMA records.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event D | +$01 | 1 | Byte displacement into three local state pointers. | `04:FF2B`, `04:FF56`, `04:FF72` |
| WRAM | $1E88 | 1 | Bit 1 written on the malformed entry before the stack fault. | `04:D5B6` |
| WRAM | $1E5D | 2 | Camera X used only by state 2 in this copy. | `04:FF5F` |
| WRAM | $002C | 4 | Two origin words. Synthetic results are ($0170,$01E0) and ($03F0,$07E0). | `04:FF86`, `04:FF90` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:FF30` | `36 FF` | `04` | `04:FF36` | `04:FF2D` | State zero. Test officer flags. |
| `04:FF32` | `5D FF` | `04` | `04:FF5D` | `04:FF2D` | State two. Check the camera window. |
| `04:FF34` | `59 FF` | `04` | `04:FF59` | `04:FF2D` | State four. Retire next visit. |
| `04:FF44` | `B4 D5 04` | encoded | `04:D5B4` | `04:FF43` | Late shake entry with no local PHP. |
| `04:FF4D` | `75 FF` | `04` | `04:FF75` | `04:FF4C` | Detached selector zero. |
| `04:FF52` | `75 FF` | `04` | `04:FF75` | `04:FF51` | Detached selector one. |
| `04:FF5A` | `28 D9 02` | encoded | `02:D928` | `04:FF59` | Retire without writing $87. |
| `04:FF9A` | `11 C4 02` | encoded | `02:C411` | `04:FF99` | Intercepted map consumer in this detached test only. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E0B0` | `0360B0` | `04:FF96` | 2 | 1 | 1 | 2 | Two adjacent selector bytes with DBR $06. |
| `06:E0B2` | `0360B2` | `04:FF7F` | 1 | 2 | 2 | 2 | Detached anchor 0 X word in bank $06. |
| `06:E0B4` | `0360B4` | `04:FF89` | 1 | 2 | 2 | 2 | Detached anchor 0 Y word in bank $06. |
| `06:E0B6` | `0360B6` | `04:FF7F` | 1 | 2 | 2 | 2 | Operand `06:E0B2`, first byte index 4. Detached anchor 1 X word in bank $06. |
| `06:E0B8` | `0360B8` | `04:FF89` | 1 | 2 | 2 | 2 | Operand `06:E0B4`, first byte index 4. Detached anchor 1 Y word in bank $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:FF29

Revisit x3-proximity's local example solely to establish its three program-bank targets.

```asm
; Source    M   X   Instruction       Interpretation
04:FF29   8   8   SEP #$30          ; Synthetic entry with D=$1D18, DBR=$06. No stage caller established.
04:FF2B   8   8   LDX $01           ; Use +1 directly as a byte displacement.
04:FF2D   8   8   JMP ($FF30,X)     ; At +1=0, $FF36 masks $1FD8 to four bits. $FF3D branches to $FF43 only for $0F. Otherwise $02:D902 marks and retires.
```

### 04:FF43

This is the failing branch of the local copy.

```asm
; Source    M   X   Instruction       Interpretation
04:FF43   8   8   JSL $04D5B4       ; Push program bank $04 then $FF46 and enter the last three operations of a different helper. The inner return address is now above any value prepared by a caller.
```

### 04:D5B4

The balanced vertical-shake entry begins at $04:D5A2 with PHP. This JSL skips it.

```asm
; Source    M   X   Instruction       Interpretation
04:D5B4   8   8   LDA #$02          ; A is a byte on the tested path. The argument stores at $D5A5..D5B1 were bypassed.
04:D5B6   8   8   TSB $1E88         ; Set $1E88 bit 1. Z reflects the previous bit only until PLP.
04:D5B9   8   8   PLP               ; Pull $46 instead of a saved P. M and X bits are clear in native mode. S is now two bytes below the value at $FF43.
```

### 04:D5BA

Unbalanced return preview for this one path.

```asm
; Source    M   X   Instruction       Interpretation
04:D5BA  16  16   RTL               ; Probe stops before this RTL and rejects it in a separate run. Popping the surviving $FF,$04 as the word would give $0500 after increment, with the bank taken from older stack data.
```

### 04:FF47

Artificial continuation only. Force a separate M8/X8 entry to inspect the code after the broken call.

```asm
; Source    M   X   Instruction       Interpretation
04:FF47   8   8   TYA               ; A zero Y byte permits both submissions. Nonzero selects plain cleanup.
04:FF48   8   8   BNE $04:FF59
04:FF4A   8   8   LDX #$00
04:FF4C   8   8   JSR $FF75         ; Selector index 0. The tests hook only the downstream map consumer here and on index 1.
04:FF4F   8   8   LDX #$01
04:FF51   8   8   JSR $FF75         ; Selector index 1. Neither index is read from the stage record.
04:FF54   8   8   LDA #$02
04:FF56   8   8   STA $01           ; Set state 2 only after both calls.
04:FF58   8   8   RTL
```

### 04:FF59

Shared by synthetic state 4 and nonzero Y.

```asm
; Source    M   X   Instruction       Interpretation
04:FF59   8   8   JML $02D928       ; Retire the slot without touching the compact event marker.
```

### 04:FF5D

State 2 can be probed directly without the malformed state-zero call.

```asm
; Source    M   X   Instruction       Interpretation
04:FF5D   8   8   REP #$20
04:FF5F  16   8   LDA $1E5D         ; Primary horizontal scroll is an unsigned word.
04:FF62  16   8   CMP #$1300
04:FF65  16   8   BCC $04:FF6E      ; Below $1300 reaches $FF6E with A wide.
04:FF67  16   8   CMP #$1600
04:FF6A  16   8   SEP #$20          ; SEP leaves the upper comparison carry intact.
04:FF6C   8   8   BCC $04:FF74      ; C clear preserves state 2 in [$1300,$1600).
```

### 04:FF6E

Defer retirement to another visit.

```asm
; Source    M   X   Instruction       Interpretation
04:FF6E  16   8   SEP #$20          ; Normalize the lower-bound M16 and upper-bound M8 arrivals.
04:FF70   8   8   LDA #$04
04:FF72   8   8   STA $01           ; The next dispatch takes the third table target.
04:FF74   8   8   RTL               ; In-range state 2 also returns here without modifying the slot.
```

### 04:FF75

Detached helper with X=0 or 1, DBR=$06. Derive two origins for an intercepted map call.

```asm
; Source    M   X   Instruction       Interpretation
04:FF75   8   8   PHP               ; This local helper has its own matching PHP and PLP.
04:FF76   8   8   SEP #$20
04:FF78   8   8   PHX               ; Save the byte index and multiply by four.
04:FF79   8   8   TXA
04:FF7A   8   8   ASL A
04:FF7B   8   8   ASL A
04:FF7C   8   8   TAX
04:FF7D   8   8   REP #$20
04:FF7F  16   8   LDA $E0B2,X       ; M16, X8. X anchors $0180 and $0400.
04:FF82  16   8   CLC
04:FF83  16   8   ADC #$FFF0
04:FF86  16   8   STA $002C         ; With carry cleared add -16 and store the word in absolute scratch.
04:FF89  16   8   LDA $E0B4,X       ; Y anchors $0200 and $0800.
04:FF8C  16   8   CLC
04:FF8D  16   8   ADC #$FFE0
04:FF90  16   8   STA $002E         ; The second independent addition subtracts 32.
04:FF93  16   8   SEP #$20
04:FF95   8   8   PLX
04:FF96   8   8   LDA $E0B0,X       ; With X restored read $20 or $40. The live event uses $06:E0A1 for $07 or $08 instead.
04:FF99   8   8   JSL $02C411       ; Observe A and the two scratch words, without treating these selectors as valid map programs.
04:FF9D   8   8   PLP               ; Recover original M8/X8 and flags.
```

### 04:FF9E

Return to the artificial suffix.

```asm
; Source    M   X   Instruction       Interpretation
04:FF9E   8   8   RTS               ; The matching short call is at $FF4C or $FF51.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-event-21.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-actor-45.md`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `tools/parity/test_x3_bank03_successors.py`
- `tools/parity/test_x3_foreground_band.py`

## Open questions

- Regression. test_x3_bank04_successors.py checks two stack depths, different pre-pushed status bytes and balanced entry at $04:D5A2. It drives the local rejection branch, both detached Y inputs, the four camera boundaries and delayed cleanup separately. This is a test of the bytes in the reviewed US revision, not a crash observed during play.
- Header revision byte $00:FFDB is zero. The prior instruction is RTS. Raw searches in bank $04 find no direct JSR or JMP to $FF29, $FF36, $FF43 or $FF47, and only the internal $FF3D branch targets any of the four. No consecutive far target bytes for these addresses in bank $04 or $84 were found in the image. This leaves computed or split dispatch unresolved. No other revision was tested.
- The 118-byte spans at $04:FF29 and $3A:FA48 differ in 17 positions. The real $00:F7A2 route calls the latter, which invokes $04:D3E8 and reads other anchors. The stage $0A admission test supplies one forced camera strip and uses the actual event and foreground. A missing low outcome bit marks $87 through rebuild. A second synthetic matching ID makes the first retire plainly, then the second submits both patches on that pass.
- All nine artificial camera positions produce identical writes to 84 distinct foreground bytes, 50 with changed values. At Y=0, X=$13BF/$13C0/$13C1 gives zero, four, zero queued records. At X=$13D0/$13E0 equality still permits four each. At $1420 and Y=1552 or 1808 there are six each. The copied $7E:244E consumer requests 28 bytes per record and clears $A6. No actual VRAM transfer or pixel result is inferred from register writes.
- Keep the XSharp BitAndByteDestroyed map variant linked to the placed event in x3-event-21. The local suffix cannot independently justify alternative map selectors in the engine. Comparing final variant data alone does not check the queue, same-pass duplicate order or delayed cleanup.
