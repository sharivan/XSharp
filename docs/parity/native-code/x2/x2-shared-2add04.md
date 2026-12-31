# X2 — Sigma Virus BG3 mask, scroll window and hidden intervals

Entry `$2A:DD04` at file offset `$155D04` in the unheadered image. Actor $67 allocates type 3 $5E without a stage record. Both calls from this second controller use D at the large actor, DBR $06 and byte registers. They follow the fixed Cx4 row writes even when +$3B is zero. Zero forces TM=$13. All other values enter the long wrapper over the existing Chop Register test. An actor within the inclusive range -95..352 relative to the camera on each axis gets new BG3 scroll words and TM=$17. Both failure paths leave the old scroll untouched. Each STA replaces all eight bits of the mask.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Sigma Virus D | +$01 | 3 | Mode, action and local offset. Tables take unscaled byte displacements. | `2A:D0D4`, `2A:D1C5`, `2A:D302`, `2A:D679`, `2A:D7BB`, `2A:D894`, `2A:D896`, `2A:D89D`, `2A:D89F` |
| Sigma Virus D | +$05 | 2 | Full X used by the scroll check. Relocation replaces only the low byte. | `29:85FA`, `2A:D348`, `2A:D35C`, `2A:D7CC`, `2A:D885` |
| Sigma Virus D | +$08 | 2 | Full Y, with the same low-byte relocation. | `29:860C`, `2A:D34D`, `2A:D361`, `2A:D7D1`, `2A:D889` |
| Sigma Virus D | +$39 | 1 | Countdown initialized to 63 or 60 on the two hidden paths. The terminal path separately loads 240 and advances when it decrements to zero. | `2A:D32F`, `2A:D339`, `2A:D7B9`, `2A:D7C5`, `2A:D881`, `2A:D899` |
| Sigma Virus D | +$3B | 1 | Nonzero permits a camera test. The rows are produced even at zero. | `2A:D195`, `2A:D331`, `2A:D363`, `2A:D7B5`, `2A:D7D9`, `2A:DD04` |
| Sigma Virus D | +$3C | 3 | Local phase bytes. The middle value receives an additional bias during publication. | `2A:D18B`, `2A:D7D3`, `2A:D949` |
| Low WRAM | $00BD | 2 | BG3 horizontal scroll. The NMI service at source $08:80E6 uses D=0 and writes both bytes to $2111. | `29:8625` |
| Low WRAM | $00BF | 2 | BG3 vertical scroll sent to $2112 by the same service. | `29:8636` |
| Low WRAM | $00C1 | 1 | Main-screen mask read by copied code from $08:8334 and sent to $212C. | `2A:D188`, `2A:DD0A`, `29:863D`, `29:8645`, `2A:D879` |
| Low WRAM | $0883 | 1 | First-row scale. Both hidden intervals begin with this still equal to one. | `2A:D320`, `2A:D335`, `2A:D7AC`, `2A:D7C1` |
| Low WRAM | $089D | 2 | Six-bit bias index and nonzero advance enable. | `2A:D943`, `2A:DB72`, `2A:DB7D`, `2A:D7DB` |
| Low WRAM | $08A2 | 2 | X and Y low bytes consumed by mode four. | `2A:D7C9`, `2A:D7CE` |
| Low WRAM | $08A4 | 1 | Mode four post-action bypass. Suppresses all four calls when set. | `2A:D67E`, `2A:D681`, `2A:D87C` |
| Low WRAM | $1E5D | 2 | Camera X. | `29:85F3`, `29:861A` |
| Low WRAM | $1E60 | 2 | Camera Y. | `29:8605`, `29:862B` |
| Low WRAM | $1F69 | 1 | Pending row bytes. Mask failure does not undo this addition. | `2A:D9A7`, `2A:D9AC` |
| Low WRAM | $08A5 | 1 | Incremented on terminal repositioning. Its later consumer is outside this path. | `2A:D88B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D0DD` | `E3 D0` | `2A` | `2A:D0E3` | `2A:D0D6` | Initialization. |
| `2A:D0DF` | `C1 D1` | `2A` | `2A:D1C1` | `2A:D0D6` | Mode two. |
| `2A:D0E1` | `74 D6` | `2A` | `2A:D674` | `2A:D0D6` | Mode four. |
| `2A:D1E3` | `02 D3` | `2A` | `2A:D302` | `2A:D1C7` | Mode two action six. |
| `2A:D307` | `0F D3` | `2A` | `2A:D30F` | `2A:D304` | Entry. |
| `2A:D309` | `1F D3` | `2A` | `2A:D31F` | `2A:D304` | Reduce first-row scale. |
| `2A:D30B` | `39 D3` | `2A` | `2A:D339` | `2A:D304` | Wait and change low coordinate bytes. |
| `2A:D30D` | `79 D3` | `2A` | `2A:D379` | `2A:D304` | Return from relocation. |
| `2A:D35A` | `B4 DA` | `06` | `06:DAB4` | `2A:D359` | Eight low-coordinate pairs for the alternate draw. |
| `2A:D6B0` | `51 D7` | `2A` | `2A:D751` | `2A:D67B` | Reduce scale after a local delay. |
| `2A:D6B2` | `C5 D7` | `2A` | `2A:D7C5` | `2A:D67B` | Wait for relocation. |
| `2A:D6C0` | `72 D8` | `2A` | `2A:D872` | `2A:D67B` | Terminal reduction and bypass. |
| `2A:D94C` | `27 DB` | `06` | `06:DB27` | `2A:D94B` | 32 signed row offsets in DBR $06. |
| `2A:D1CB` | `18 DA` | `2A` | `2A:DA18` | `2A:D1CA` | Advance all running phase counters. |
| `2A:D1CE` | `39 D9` | `2A` | `2A:D939` | `2A:D1CD` | Write rows using the previous auxiliary index. |
| `2A:D1D1` | `72 DB` | `2A` | `2A:DB72` | `2A:D1D0` | Then advance the index if enabled. |
| `2A:D1D4` | `04 DD` | `2A` | `2A:DD04` | `2A:D1D3` | Update TM after those writes. |
| `2A:D33E` | `42 CB 08` | encoded | `08:CB42` | `2A:D33D` | Read a random byte only at expiry. |
| `2A:D352` | `42 CB 08` | encoded | `08:CB42` | `2A:D351` | A new low three-bit index selects one of eight pairs. |
| `2A:D684` | `18 DA` | `2A` | `2A:DA18` | `2A:D683` | Advance active phase counters. |
| `2A:D687` | `72 DB` | `2A` | `2A:DB72` | `2A:D686` | Increment the auxiliary index if enabled. |
| `2A:D68A` | `39 D9` | `2A` | `2A:D939` | `2A:D689` | Publish using that updated index. |
| `2A:D68D` | `04 DD` | `2A` | `2A:DD04` | `2A:D68C` | Update TM independently of row publication. |
| `2A:DD10` | `ED 85 29` | encoded | `29:85ED` | `2A:DD0F` | Use the long wrapper over the near helper used by Chop Register. |
| `29:85EE` | `F1 85` | `29` | `29:85F1` | `29:85ED` | The existing helper returns near. |
| `2A:D6C2` | `99 D8` | `2A` | `2A:D899` | `2A:D67B` | Offset $1A. Wait for the 240-count delay. |
| `2A:D6C4` | `A2 D8` | `2A` | `2A:D8A2` | `2A:D67B` | Offset $1C. The next handler submits a separate request. |
| `2A:D891` | `1E 85 00` | encoded | `00:851E` | `2A:D890` | Submit command $7C after the position writes. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:DB27` | `035B27` | `2A:D94B` | 32 | 1 | 1 | 32 | Both fixed rows use the same 32 signed biases at file $035B27. The $089E gate freezes or advances $089D modulo 64. The two adjacent phases per table entry produce peaks +8 at 16 and 17 and -8 at 48 and 49. This A8/X8 absolute indexed read uses DBR $06. The paired reader and arithmetic tests are shared with x2-shared-2ada71. Count the interval once. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:E589

Successful allocation by actor $67. The allocator and retirement path are covered by x2-pool-fa37-2d.

```asm
; Source    M   X   Instruction       Interpretation
2A:E589   8  16   LDA #$5E          ; Install the new type 3 selector.
2A:E58B   8  16   STA $000A,X
2A:E58E   8  16   REP #$20
2A:E590  16  16   LDA #$0E80        ; Initialize integer X at $0E80.
2A:E593  16  16   STA $0005,X
2A:E596  16  16   LDA #$0D80        ; Initialize integer Y at $0D80.
2A:E599  16  16   STA $0008,X
2A:E59C  16  16   SEP #$30
```

### 2A:D0D4

Second controller.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Use the mode byte directly as a displacement into the program bank.
```

### 2A:D186

Initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:D186   8   8   LDA #$13
2A:D188   8   8   STA $00C1         ; Set the initial mask with BG3 hidden.
2A:D18B   8   8   STZ $3C           ; Clear all three local phase bytes.
2A:D18D   8   8   STZ $3D
2A:D18F   8   8   STZ $3E
2A:D191   8   8   STZ $12
2A:D193   8   8   LDA #$01
2A:D195   8   8   STA $3B           ; Enable the camera test for the next phase.
```

### 2A:D1C5

Mode two runs an action before updating the rows and mask. See x2-shared-2ada71 for the phase planner.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1C5   8   8   LDX $02
2A:D1C7   8   8   JSR ($D1DD,X)     ; Action six indexes a further table with +$03.
2A:D1CA   8   8   JSR $DA18         ; Advance all running phase counters.
2A:D1CD   8   8   JSR $D939         ; Write rows using the previous auxiliary index.
2A:D1D0   8   8   JSR $DB72         ; Then advance the index if enabled.
2A:D1D3   8   8   JSR $DD04         ; Update TM after those writes.
```

### 2A:D302

Action six.

```asm
; Source    M   X   Instruction       Interpretation
2A:D302   8   8   LDX $03
2A:D304   8   8   JMP ($D307,X)     ; Select the next step by an even offset.
```

### 2A:D31F

Mode two shrink step.

```asm
; Source    M   X   Instruction       Interpretation
2A:D31F   8   8   SEC
2A:D320   8   8   LDA $0883
2A:D323   8   8   SBC #$06          ; Subtract six.
2A:D325   8   8   BCC $2A:D329      ; A borrow takes the same path as a zero result.
2A:D327   8   8   BNE $2A:D335
2A:D329   8   8   INC $03
2A:D32B   8   8   INC $03
2A:D32D   8   8   LDA #$3F          ; Next step lasts 63 visits.
2A:D32F   8   8   STA $39
2A:D331   8   8   STZ $3B           ; Disable the camera test on this very dispatch.
2A:D333   8   8   LDA #$01          ; Saturate the scale at one, which is still published.
2A:D335   8   8   STA $0883
2A:D338   8   8   RTS
```

### 2A:D339

Countdown gate and player-relative choice.

```asm
; Source    M   X   Instruction       Interpretation
2A:D339   8   8   DEC $39
2A:D33B   8   8   BNE $2A:D378      ; Each nonfinal decrement keeps the latch zero.
2A:D33D   8   8   JSL $08CB42       ; Read a random byte only at expiry.
2A:D341   8   8   AND #$03
2A:D343   8   8   BEQ $2A:D351      ; Two clear low bits choose a second draw.
2A:D345   8   8   LDA $09DD         ; The other three outcomes copy only player X and Y low bytes.
2A:D348   8   8   STA $05
2A:D34A   8   8   LDA $09E0
2A:D34D   8   8   STA $08
2A:D34F   8   8   BRA $2A:D363
```

### 2A:D351

Alternative location and common re-enable step.

```asm
; Source    M   X   Instruction       Interpretation
2A:D351   8   8   JSL $08CB42       ; A new low three-bit index selects one of eight pairs.
2A:D355   8   8   AND #$07
2A:D357   8   8   ASL A
2A:D358   8   8   TAX
2A:D359   8   8   LDA $DAB4,X       ; Get the low X byte under DBR $06.
2A:D35C   8   8   STA $05
2A:D35E   8   8   LDA $DAB5,X       ; Copy the adjacent Y byte without replacing its high byte.
2A:D361   8   8   STA $08
2A:D363   8   8   INC $3B           ; Rearm before the phase reset and the next mask test.
```

### 2A:D679

Mode four reverses the publication and index updates.

```asm
; Source    M   X   Instruction       Interpretation
2A:D679   8   8   LDX $02
2A:D67B   8   8   JSR ($D6A8,X)     ; Run the action first, including any terminal mask write.
2A:D67E   8   8   LDA $08A4
2A:D681   8   8   BNE $2A:D68F      ; A nonzero bypass skips all four calls.
2A:D683   8   8   JSR $DA18         ; Advance active phase counters.
2A:D686   8   8   JSR $DB72         ; Increment the auxiliary index if enabled.
2A:D689   8   8   JSR $D939         ; Publish using that updated index.
2A:D68C   8   8   JSR $DD04         ; Update TM independently of row publication.
```

### 2A:D7A4

Mode four action eight after movement.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7A4   8   8   LDA $39
2A:D7A6   8   8   BEQ $2A:D7AB      ; Only a byte already at zero admits the shrink.
2A:D7A8   8   8   DEC $39           ; If this reaches zero, defer one more visit.
2A:D7AA   8   8   RTS
```

### 2A:D7AB

Mode four shrink step.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7AB   8   8   SEC
2A:D7AC   8   8   LDA $0883
2A:D7AF   8   8   SBC #$02          ; Subtract two per eligible visit.
2A:D7B1   8   8   BEQ $2A:D7B5      ; Zero or borrow starts the hidden interval.
2A:D7B3   8   8   BCS $2A:D7C1
2A:D7B5   8   8   STZ $3B           ; Hide now.
2A:D7B7   8   8   LDA #$3C          ; Set 60 visits at offset $0A.
2A:D7B9   8   8   STA $39
2A:D7BB   8   8   INC $02
2A:D7BD   8   8   INC $02
2A:D7BF   8   8   LDA #$01          ; Again leave a scale of one.
2A:D7C1   8   8   STA $0883
2A:D7C4   8   8   RTS
```

### 2A:D7C5

Mode four countdown and release.

```asm
; Source    M   X   Instruction       Interpretation
2A:D7C5   8   8   DEC $39
2A:D7C7   8   8   BNE $2A:D7E2      ; Wait for post-decrement zero.
2A:D7C9   8   8   LDA $08A2         ; Use two saved low bytes this time.
2A:D7CC   8   8   STA $05
2A:D7CE   8   8   LDA $08A3
2A:D7D1   8   8   STA $08
2A:D7D3   8   8   STZ $3C           ; Zero all three phase bytes.
2A:D7D5   8   8   STZ $3D
2A:D7D7   8   8   STZ $3E
2A:D7D9   8   8   INC $3B           ; Rearm before the camera check.
2A:D7DB   8   8   INC $089E         ; Enable the auxiliary advance and move to offset $0C.
2A:D7DE   8   8   INC $02
2A:D7E0   8   8   INC $02
2A:D7E2   8   8   RTS
```

### 2A:D872

Mode four offset $18 takes priority over the mask setter.

```asm
; Source    M   X   Instruction       Interpretation
2A:D872   8   8   DEC $0880
2A:D875   8   8   BNE $2A:D898      ; Continue normal publication until this decrement reaches zero.
2A:D877   8   8   LDA #$13
2A:D879   8   8   STA $00C1         ; Force TM=$13 directly.
2A:D87C   8   8   INC $08A4         ; Suppress publication and the camera check in the caller on this visit too.
2A:D87F   8   8   LDA #$F0
2A:D881   8   8   STA $39           ; Initialize the following countdown to 240.
```

### 2A:D883

Terminal repositioning on the same visit. D remains on the actor and M8/X8 are unchanged.

```asm
; Source    M   X   Instruction       Interpretation
2A:D883   8   8   LDA #$80
2A:D885   8   8   STA $05           ; Replace only X low. The page byte survives.
2A:D887   8   8   LDA #$80
2A:D889   8   8   STA $08           ; Likewise set only Y low to $80.
2A:D88B   8   8   INC $08A5         ; Increment the byte next to the bypass, including wrap from $FF to zero.
2A:D88E   8   8   LDA #$7C
2A:D890   8   8   JSL $00851E       ; Submit command $7C after the position writes.
2A:D894   8   8   INC $02           ; Advance the offset twice from $18 to $1A.
2A:D896   8   8   INC $02
2A:D898   8   8   RTS               ; The nonterminal branch at $D875 reaches this return directly. The caller tests $08A4 after both routes.
```

### 2A:D899

The next offset runs on later dispatches, with a 240-visit delay.

```asm
; Source    M   X   Instruction       Interpretation
2A:D899   8   8   DEC $39           ; Predecrement the byte loaded at $D881.
2A:D89B   8   8   BNE $2A:D8A1      ; Any nonzero value holds this action.
2A:D89D   8   8   INC $02           ; Advance by two only at zero. The following offset reaches $D8A2, covered in x2-shared-02e7b4.
2A:D89F   8   8   INC $02
2A:D8A1   8   8   RTS               ; Return to the common gate without writing $08A4.
```

### 2A:D943

One field of the first row. The same value is written again at $2A:D981.

```asm
; Source    M   X   Instruction       Interpretation
2A:D943   8   8   LDA $089D
2A:D946   8   8   LSR A             ; Use the previous or new index divided by two.
2A:D947   8   8   TAX
2A:D948   8   8   CLC
2A:D949   8   8   LDA $3D
2A:D94B   8   8   ADC $DB27,X       ; Add a signed bias from zero up to eight, down to minus eight and back toward zero.
2A:D94E   8   8   STA $1E2A         ; This addition does not alter the stored phase at +$3D.
```

### 2A:D9A6

End of fixed-row publication.

```asm
; Source    M   X   Instruction       Interpretation
2A:D9A6   8   8   CLC
2A:D9A7   8   8   LDA $1F69
2A:D9AA   8   8   ADC #$10          ; Count another sixteen bytes regardless of +$3B, with byte wrap.
2A:D9AC   8   8   STA $1F69
2A:D9AF   8   8   RTS
```

### 2A:DB72

Auxiliary index advance.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB72   8   8   LDA $089E
2A:DB75   8   8   BEQ $2A:DB82      ; Zero freezes the index.
2A:DB77   8   8   INC $089D
2A:DB7A   8   8   LDA $089D
2A:DB7D   8   8   AND #$3F          ; Retain six bits on advance.
2A:DB7F   8   8   STA $089D
2A:DB82   8   8   RTS
```

### 2A:DD04

Shared mask setter.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD04   8   8   LDA $3B           ; Check the entire latch byte.
2A:DD06   8   8   BNE $2A:DD0F      ; Any nonzero value enables both axis tests.
2A:DD08   8   8   LDA #$13
2A:DD0A   8   8   STA $00C1         ; Store the complete mask. Keep both previous scroll words.
2A:DD0D   8   8   BRA $2A:DD13      ; No coordinate reads on this path. C and V survive.
```

### 2A:DD0F

Enabled path and common exit.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD0F   8   8   JSL $2985ED       ; Use the long wrapper over the near helper used by Chop Register.
2A:DD13   8   8   RTS               ; Return A low equal to the chosen mask, N=Z=0, byte widths. X, Y, D and DBR survive.
```

### 29:85ED

Bridge for callers outside bank $29.

```asm
; Source    M   X   Instruction       Interpretation
29:85ED   8   8   JSR $85F1         ; The existing helper returns near.
29:85F0   8   8   RTL               ; Pass the result unchanged across banks.
```

### 29:85F1

Acceptance criterion in x2-actor-chop-register, applied here to the $5E actor.

```asm
; Source    M   X   Instruction       Interpretation
29:85F1   8   8   REP #$21          ; Widen A and clear carry.
29:85F3  16   8   LDA $1E5D
29:85F6  16   8   ADC #$0080
29:85F9  16   8   SEC
29:85FA  16   8   SBC $05           ; Subtract integer actor X from camera X plus 128.
29:85FC  16   8   CLC
29:85FD  16   8   ADC #$00E0
29:8600  16   8   CMP #$01C0        ; Accept (352 - relativeX) modulo 65536 below 448.
29:8603  16   8   BCS $29:8641      ; On X rejection do not read Y.
29:8605  16   8   LDA $1E60
29:8608  16   8   ADC #$0080        ; X success left carry clear for this addition.
29:860B  16   8   SEC
29:860C  16   8   SBC $08
29:860E  16   8   CLC
29:860F  16   8   ADC #$00E0
29:8612  16   8   CMP #$01C0
29:8615  16   8   BCS $29:8641      ; Apply exactly the same test to Y.
```

### 29:8617

Accepted on both axes.

```asm
; Source    M   X   Instruction       Interpretation
29:8617  16   8   SEC
29:8618  16   8   LDA $05
29:861A  16   8   SBC $1E5D
29:861D  16   8   EOR #$FFFF        ; Negate relative X.
29:8620  16   8   INC A
29:8621  16   8   CLC
29:8622  16   8   ADC #$0030
29:8625  16   8   STA $00BD         ; Write 48 minus relative X.
29:8628  16   8   SEC
29:8629  16   8   LDA $08
29:862B  16   8   SBC $1E60
29:862E  16   8   EOR #$FFFF
29:8631  16   8   INC A
29:8632  16   8   CLC
29:8633  16   8   ADC #$0030        ; C and V on return come from this last addition.
29:8636  16   8   STA $00BF         ; Write 48 minus relative Y.
29:8639  16   8   SEP #$30
29:863B   8   8   LDA #$17
29:863D   8   8   STA $00C1         ; Select the mask that includes BG3.
29:8640   8   8   RTS
```

### 29:8641

Either axis rejected.

```asm
; Source    M   X   Instruction       Interpretation
29:8641  16   8   SEP #$30          ; Narrow without disturbing C=1 from the comparison.
29:8643   8   8   LDA #$13
29:8645   8   8   STA $00C1         ; Leave scroll unchanged and disable BG3.
29:8648   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-2d.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-pool-f653-20.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/native_notes/x2-shared-04cb8e.json`
- `docs/bosses/X2.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Enemies.X2/Enemies/Functional/ChopRegister.cs`
- `tools/parity/test_x2_shared_services.py`
- `tools/parity/test_x2_bank00_high.py`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`

## Open questions

- The tests start at camera $FFF0, wrap the actor position through zero and check each boundary on each axis, including latch $80. Compare $00BD..C1 before and after a rejected frame. With latch zero and $089D=$089E=1, +$3D=$20 and idle phase counters, mode two publishes $20 in both rows while mode four publishes $21. The rows are still counted with BG3 hidden.
- Mode two restores the latch on the 63rd countdown visit. Mode four restores it on the 60th. Both copy only low integer bytes. Tests seed different high bytes in the player and actor and observe that the latter survive. The alternative random pair and the precise scheduler intervals between visits require a live trace.
- SigmaVirus.cs is an empty subclass. XSharp.Bosses.X2 does not register this controller. ChopRegister.Sync uses a nonzero scale for visibility, which alone would miss both the latch and the camera condition here. The related $04:CBE8 computes the same acceptance window but writes different shadows. Compare TM and both scroll ports at NMI, including any later writer in the same frame, before inferring final visibility.
- The terminal continuation at $2A:D883 (file $155883) sets the two low position bytes to $80 while retaining both high bytes. Command $7C is intercepted on the CPU side. In the regression the $08A4 increment changes zero to one, suppressing publication on that visit and during all 240 countdown calls. Seeding $FF instead proves a byte wrap reopens publication immediately. This artificial initial value is not established in normal play.
