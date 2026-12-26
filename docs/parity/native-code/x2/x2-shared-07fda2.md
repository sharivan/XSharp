# X2 — Four-word component packing before the $19 controller updates its working bytes

Family one ID $19 calls $07:FDA2 at four verified bank-local sites. A8 and byte indexes enter with Y=$1A or $12. Four triples from $7F:CDA4 become four words at $0300+Y. The callers pack first, then change the twelve source bytes and increment $00A1. A final unchanged sample is required. Both mode tables include ascending and descending paths. The staging operation uses the low WRAM mirror, without direct device writes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $7F:CDA4 | 12 | Four triples of bytes a, b and c. The helper walks by three. The callers mutate individual bytes at unit stride. Reset writes all twelve bytes. | `07:FF47`, `07:FF73`, `07:FDA4`, `07:FDB2`, `07:FDC3`, `07:FB36`, `07:FBAD`, `07:FC9D`, `07:FCFF` |
| DB $06 low WRAM mirror | $0000 | 2 | Word scratch first receives ((c AND $3F) << 10), then that OR (b << 5). The helper leaves the fourth partial result here. The caller immediately replaces its low byte with a count. | `07:FDAF`, `07:FDC0`, `07:FB1F`, `07:FB9F`, `07:FC86`, `07:FCF1` |
| DB $06 low WRAM mirror | $0300+Y | 8 | Four little-endian words. Initial Y=$1A selects $031A..$0321. Initial Y=$12 selects $0312..$0319. Both actual ranges avoid index wrap. | `07:FB18`, `07:FB98`, `07:FC7F`, `07:FCEA`, `07:FDCD`, `07:FDD5` |
| DB $06 low WRAM mirror | $00A1 | 1 | Incremented once for every completed sample, including an unchanged final pass. The packer itself leaves this byte alone. | `07:FB42`, `07:FBB9`, `07:FCA9`, `07:FD0B` |
| DB $06 control tables | $E9C9 | 12 | Same ascending targets on both paths. The highest of twelve bytes is fifteen. A reset-to-target transition therefore needs fifteen changing samples followed by one unchanged sample. | `07:FB26`, `07:FC8D` |
| Controller $19, D at $1818 plus slot times $20 | +$01 | 1 | State zero checks duplicates and initializes. Two runs the request logic. | `07:F6C9`, `07:F716` |
| Controller $19, D at $1818 plus slot times $20 | +$02 | 1 | Even mode offset into $07:F810. Eight and ten reach the two packing paths. | `07:F718`, `07:F802`, `07:F806`, `07:FC00`, `07:FD15` |
| Controller $19, D at $1818 plus slot times $20 | +$03 | 1 | Current even step. Zero setup, two increasing, four holding, six decreasing and eight bypass. | `07:F766`, `07:F76D`, `07:F7F3`, `07:FA72`, `07:FC0D` |
| Controller $19, D at $1818 plus slot times $20 | +$0A | 1 | Family one ID $19, checked across other active records. A separately allocated $1318 child also receives numeric ID $19. | `80:D018`, `07:F6FC`, `07:F702`, `07:F750` |
| Controller $19, D at $1818 plus slot times $20 | +$0B | 1 | Saved step restored on ordinary updates. It is independent of a temporary override to +$03. | `07:F76B`, `07:F7F5`, `07:FA8A`, `07:FB50`, `07:FC25`, `07:FCBB`, `07:FD19` |
| Controller $19, D at $1818 plus slot times $20 | +$0C | 2 | Mode eight auxiliary pointer. In mode ten reused as a rolling position for the offset helper. | `07:FAE5`, `07:FBCD`, `07:FC5A`, `07:FE62`, `07:FE90` |
| Controller $19, D at $1818 plus slot times $20 | +$0E | 1 | Interval countdown. Initialize one, decrement before testing, reload two at each sample. The holding path leaves the count in place. | `07:FAB5`, `07:FB0E`, `07:FB16`, `07:FB90`, `07:FC4B`, `07:FC75`, `07:FC7D`, `07:FCE2` |
| Controller $19, D at $1818 plus slot times $20 | +$0F | 1 | Mode ten toggles bit zero through a word operation. Both word helpers test that bit. | `07:FC2B`, `07:FDE1`, `07:FE4B`, `07:FCD4`, `07:FCD7` |
| Controller $19, D at $1818 plus slot times $20 | +$10 | 1 | Previous threshold index. Upper neighbor of the toggle during the word XOR. | `07:F785`, `07:F7A2`, `07:FCD7` |
| Controller $19, D at $1818 plus slot times $20 | +$1E | 1 | Auxiliary allocation marker in mode eight. | `07:FACE`, `07:FB05`, `07:FBC7` |
| Controller $19, D at $1818 plus slot times $20 | +$1F | 1 | Hold counter. Twenty when the auxiliary allocation succeeds in mode eight and unconditionally in mode ten. Blocks request consumption while nonzero. | `07:F7CF`, `07:FAE9`, `07:FB5F`, `07:FC73`, `07:FCC1` |
| WRAM | $7F:CD90 | 16 | Circular mode list with four-bit indexes. The successor fetch at $07:F7E1 uses X before the head is masked. | `07:F733`, `07:F7E1`, `07:F7E7`, `07:FD5E`, `07:FD79`, `07:FD8D` |
| WRAM | $7F:CDA0 | 1 | Current request head. | `07:F727`, `07:F7D1`, `07:F7E9` |
| WRAM | $7F:CDA1 | 1 | Last queued index. | `07:F72B`, `07:F7D5`, `07:FD92` |
| WRAM | $7F:CDA2 | 1 | Transition status gating requests. Set on initialization and byte changes, cleared on completion. | `07:F7C7`, `07:FA8C`, `07:FB2D`, `07:FB57`, `07:FC27`, `07:FC94`, `07:FCB3`, `07:FD1D` |
| WRAM | $7F:CDA3 | 1 | Published current mode. Immediately precedes the twelve working bytes. | `07:F72F`, `07:F808` |
| WRAM | $7F:CDB0 | 2 | Request timer immediately following the source range. Set to one initially and reset to $0258 after queue processing. | `07:F73F`, `07:F77C`, `07:FD9B` |
| DB $06 low WRAM mirror | $1F55 | 1 | Mode eight indicator set during rising and falling. Terminal clearing on descent is conditional on the auxiliary marker. | `07:FB0B`, `07:FB52`, `07:FB8D`, `07:FBDA` |
| DB $06 control tables | $E91B | 27 | Nine records containing a threshold word and one selector base. The base in Y is loaded before the loop and on each failed comparison, before incrementing X. | `07:FF0F`, `07:FF12`, `07:FF17`, `07:FF1C` |
| DB $06 control tables | $E938 | 28 | Selector bases up to $18 plus a draw masked to three give indexes 0..27. Only values zero, two and eight occur in this range. | `07:FF26`, `07:FF2D`, `07:FF30`, `07:FF34` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F6DB` | `E2 F6` | `07` | `07:F6E2` | `07:F6DA` | Otherwise normalize widths and release. |
| `07:F6DE` | `E9 F6` | `07` | `07:F6E9` | `07:F6CB` | Controller state +$00, program-bank word. |
| `07:F6E0` | `5D F7` | `07` | `07:F75D` | `07:F6CB` | Controller state +$02, program-bank word. |
| `07:F6E5` | `5C DB 00` | encoded | `00:DB5C` | `07:F6E4` | Clear the record header. |
| `07:F746` | `1C DB 00` | encoded | `00:DB1C` | `07:F745` | Allocate in the separate $1318 pool with word X returned. |
| `07:F783` | `03 FF` | `07` | `07:FF03` | `07:F782` | Select a candidate in $0000. |
| `07:F7BE` | `27 FD 07` | encoded | `07:FD27` | `07:F7BD` | Enqueue using the explicit $07 bank byte. |
| `07:F810` | `1C F8` | `07` | `07:F81C` | `07:F80D` | Queued mode +$00, program-bank word. |
| `07:F812` | `6F F8` | `07` | `07:F86F` | `07:F80D` | Queued mode +$02, program-bank word. |
| `07:F814` | `80 F9` | `07` | `07:F980` | `07:F80D` | Queued mode +$04, program-bank word. |
| `07:F816` | `F8 F9` | `07` | `07:F9F8` | `07:F80D` | Queued mode +$06, program-bank word. |
| `07:F818` | `72 FA` | `07` | `07:FA72` | `07:F80D` | Queued mode +$08, program-bank word. |
| `07:F81A` | `0D FC` | `07` | `07:FC0D` | `07:F80D` | Queued mode +$0A, program-bank word. |
| `07:FA77` | `81 FA` | `07` | `07:FA81` | `07:FA74` | Mode eight step +$00, program-bank word. |
| `07:FA79` | `09 FB` | `07` | `07:FB09` | `07:FA74` | Mode eight step +$02, program-bank word. |
| `07:FA7B` | `55 FB` | `07` | `07:FB55` | `07:FA74` | Mode eight step +$04, program-bank word. |
| `07:FA7D` | `87 FB` | `07` | `07:FB87` | `07:FA74` | Mode eight step +$06, program-bank word. |
| `07:FA7F` | `86 FB` | `07` | `07:FB86` | `07:FA74` | Mode eight step +$08, program-bank word. |
| `07:FAB8` | `45 FF` | `07` | `07:FF45` | `07:FAB7` | Clear all source bytes. |
| `07:FAD3` | `E5 DA 00` | encoded | `00:DAE5` | `07:FAD2` | Request an auxiliary type 3 object. Both exits retain X16. |
| `07:FB1B` | `A2 FD` | `07` | `07:FDA2` | `07:FB1A` | JSR in bank $07. The current twelve bytes are read before any increment. |
| `07:FB27` | `C9 E9` | `06` | `06:E9C9` | `07:FB26` | Absolute indexed target base under DB $06 in mode eight. |
| `07:FB9B` | `A2 FD` | `07` | `07:FDA2` | `07:FB9A` | Pack the old bytes before any decrement. |
| `07:FC12` | `1C FC` | `07` | `07:FC1C` | `07:FC0F` | Mode ten step +$00, program-bank word. |
| `07:FC14` | `75 FC` | `07` | `07:FC75` | `07:FC0F` | Mode ten step +$02, program-bank word. |
| `07:FC16` | `BD FC` | `07` | `07:FCBD` | `07:FC0F` | Mode ten step +$04, program-bank word. |
| `07:FC18` | `DC FC` | `07` | `07:FCDC` | `07:FC0F` | Mode ten step +$06, program-bank word. |
| `07:FC1A` | `D9 FC` | `07` | `07:FCD9` | `07:FC0F` | Mode ten step +$08, program-bank word. |
| `07:FC4E` | `45 FF` | `07` | `07:FF45` | `07:FC4D` | Clear all twelve source bytes. |
| `07:FC82` | `A2 FD` | `07` | `07:FDA2` | `07:FC81` | Pack before moving the source toward its target. |
| `07:FC8E` | `C9 E9` | `06` | `06:E9C9` | `07:FC8D` | Same twelve-byte target base in mode ten. |
| `07:FCCD` | `46 FE` | `07` | `07:FE46` | `07:FCCC` | Call word-width sibling. |
| `07:FCD0` | `DC FD` | `07` | `07:FDDC` | `07:FCCF` | Adjacent $FDDC requires word widths and performs a separate operation. |
| `07:FCED` | `A2 FD` | `07` | `07:FDA2` | `07:FCEC` | Pack before decrement. |
| `07:FD25` | `C3 FC` | `07` | `07:FCC3` | `07:FD24` | Always continue through the common tail. |
| `07:FDA5` | `A6 CD 7F` | encoded | `7F:CDA6` | `07:FDA4` | Long-indexed component c base. Add X=0,3,6,9. |
| `07:FDB3` | `A5 CD 7F` | encoded | `7F:CDA5` | `07:FDB2` | Long-indexed component b base. A16 reads b and c. |
| `07:FDC4` | `A4 CD 7F` | encoded | `7F:CDA4` | `07:FDC3` | Long-indexed component a base. A16 reads a and b. |
| `07:FF13` | `1B E9` | `06` | `06:E91B` | `07:FF12` | Nine three-byte records followed by the $FFFF threshold sentinel. |
| `07:FF2A` | `42 CB 08` | encoded | `08:CB42` | `07:FF29` | Draw a random value. |
| `07:FF35` | `38 E9` | `06` | `06:E938` | `07:FF34` | Absolute indexed candidate table under DB $06. |
| `80:F685` | `54 F7` | `80` | `80:F754` | `80:D01C` | Family one ID $19 doubles to offset $32. The restricted $80:D043 call uses the same word. |
| `80:F755` | `C9 F6 07` | encoded | `07:F6C9` | `80:F754` | Full operand $07:F6C9 establishes physical program bank $07 for the short calls. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:F6C9

Controller state and post-update retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C9   8   8   LDX $01           ; Enter with byte registers.
07:F6CB   8   8   JSR ($F6DE,X)     ; Word table indexed by state. The active branch tail-dispatches through two more word tables.
07:F6CE   8   8   REP #$20          ; Return width varies. Mode eight movement can leave A16 X16. Preserve X here and force word A.
07:F6D0  16   8   LDA $09DD
07:F6D3  16   8   CMP #$1780        ; Subtract $1780 from integer player X for the sign test.
07:F6D6  16   8   SEP #$20          ; Narrow A while retaining N.
07:F6D8   8   8   BMI $07:F6DD      ; Negative skips retirement.
07:F6DA   8   8   JSR $F6E2         ; Otherwise normalize widths and release.
07:F6DD   8   8   RTL
```

### 07:F6E2

Release the controller.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E2  16  16   SEP #$30          ; Duplicate path A16 X16. The X threshold path enters with A8 and either index width.
07:F6E4   8   8   JSL $00DB5C       ; Clear the record header.
07:F6E8   8   8   RTS               ; Return to the local caller.
```

### 07:F6E9

Initialize only one controller of this ID.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E9   8   8   REP #$30
07:F6EB  16  16   LDX #$1818        ; Scan from $1818.
07:F6EE  16  16   LDA $0000,X
07:F6F1  16  16   BEQ $07:F707      ; Skip free headers.
07:F6F3  16  16   TDC
07:F6F4  16  16   STA $0000
07:F6F7  16  16   CPX $0000
07:F6FA  16  16   BEQ $07:F707      ; Skip this record.
07:F6FC  16  16   LDA $000A,X
07:F6FF  16  16   AND #$00FF
07:F702  16  16   CMP #$0019
07:F705  16  16   BEQ $07:F6E2      ; Another ID $19 releases this one.
07:F707  16  16   TXA
07:F708  16  16   CLC
07:F709  16  16   ADC #$0020
07:F70C  16  16   TAX
07:F70D  16  16   CPX #$1D18
07:F710  16  16   BCC $07:F6EE      ; Advance by $20 below $1D18.
07:F712  16  16   SEP #$30          ; Restore byte registers.
07:F714   8   8   LDA #$02
07:F716   8   8   STA $01           ; Main state two.
07:F718   8   8   STZ $02           ; Reset mode.
07:F71A   8   8   STZ $03           ; Reset step.
07:F71C   8   8   LDA #$01
07:F71E   8   8   STA $1F53
07:F721   8   8   LDA #$00
07:F723   8   8   STA $7FCDA2       ; Clear transition indicator.
07:F727   8   8   STA $7FCDA0       ; Initialize head.
07:F72B   8   8   STA $7FCDA1       ; Initialize tail.
07:F72F   8   8   STA $7FCDA3
07:F733   8   8   STA $7FCD90       ; First request zero.
07:F737   8   8   STZ $1F55         ; Reset global mode flag.
07:F73A   8   8   REP #$20
07:F73C  16   8   LDA #$0001
07:F73F  16   8   STA $7FCDB0       ; Start the global word timer at one.
07:F743  16   8   SEP #$20
07:F745   8   8   JSL $00DB1C       ; Allocate in the separate $1318 pool with word X returned.
```

### 07:F749

A separate child shares the numeric ID.

```asm
; Source    M   X   Instruction       Interpretation
07:F749   8  16   BNE $07:F75B      ; Either allocation result enters controller processing.
07:F74B   8  16   INC $0000,X       ; Activate a child in the other pool.
07:F74E   8  16   LDA #$19
07:F750   8  16   STA $000A,X       ; Here ID $19 uses $80:FA69 and $80:FB15 to reach $08:FD4C in another pool.
07:F753   8  16   REP #$20
07:F755  16  16   TDC
07:F756  16  16   STA $0037,X       ; Store controller pointer in child +$37.
07:F759  16  16   SEP #$20
07:F75B   8  16   SEP #$10          ; Restore byte indexes.
```

### 07:F75D

Player action override.

```asm
; Source    M   X   Instruction       Interpretation
07:F75D   8   8   LDA $09DA
07:F760   8   8   CMP #$58
07:F762   8   8   BNE $07:F76B      ; Other actions restore the remembered step.
07:F764   8   8   LDA #$08
07:F766   8   8   STA $03           ; Temporarily force step eight.
07:F768   8   8   BRL $07:F806      ; Skip the countdown and request queue.
```

### 07:F76B

Normal candidate selection.

```asm
; Source    M   X   Instruction       Interpretation
07:F76B   8   8   LDA $0B
07:F76D   8   8   STA $03           ; Restore +$03 from +$0B.
07:F76F   8   8   REP #$20
07:F771  16   8   LDA $7FCDB0
07:F775  16   8   BEQ $07:F780      ; Leave zero timer untouched.
07:F777  16   8   LDA $7FCDB0
07:F77B  16   8   DEC A
07:F77C  16   8   STA $7FCDB0       ; Decrement the global word timer otherwise.
07:F780  16   8   SEP #$20          ; Restore byte A.
07:F782   8   8   JSR $FF03         ; Select a candidate in $0000.
07:F785   8   8   CPX $10
07:F787   8   8   BNE $07:F7A2      ; Changed X enters the queue revision path.
07:F789   8   8   STX $10
07:F78B   8   8   LDA $7FCDB0
07:F78F   8   8   ORA $7FCDB1
07:F793   8   8   BNE $07:F7C1      ; Same X and nonzero timer skip candidate enqueue.
07:F795   8   8   REP #$20
07:F797  16   8   LDA #$0258
07:F79A  16   8   STA $7FCDB0       ; Reset to 600.
07:F79E  16   8   SEP #$20
07:F7A0   8   8   BRA $07:F7BD      ; Join enqueue.
```

### 07:F7A2

Queue replacement and transition decision.

```asm
; Source    M   X   Instruction       Interpretation
07:F7A2   8   8   STX $10           ; Store the changed X.
07:F7A4   8   8   LDA $7FCDA0
07:F7A8   8   8   TAX
07:F7A9   8   8   LDA $7FCD90,X
07:F7AD   8   8   CMP #$04
07:F7AF   8   8   BEQ $07:F7B5      ; Preserve a pending intermediate four or six.
07:F7B1   8   8   CMP #$06
07:F7B3   8   8   BNE $07:F7B6
07:F7B5   8   8   INX
07:F7B6   8   8   TXA
07:F7B7   8   8   AND #$0F          ; Wrap to four bits.
07:F7B9   8   8   STA $7FCDA1
07:F7BD   8   8   JSL $07FD27       ; Enqueue using the explicit $07 bank byte.
07:F7C1   8   8   SEP #$20
07:F7C3   8   8   LDA $03
07:F7C5   8   8   BEQ $07:F7F9      ; Step zero reads the current queued mode.
07:F7C7   8   8   LDA $7FCDA2
07:F7CB   8   8   BNE $07:F806      ; A pending transition skips dequeue.
07:F7CD   8   8   LDA $1F
07:F7CF   8   8   BNE $07:F806      ; The hold count also blocks dequeue.
07:F7D1   8   8   LDA $7FCDA0
07:F7D5   8   8   CMP $7FCDA1
07:F7D9   8   8   BEQ $07:F806      ; Equal indexes mean no successor.
07:F7DB   8   8   LDA $7FCDA0
07:F7DF   8   8   TAX
07:F7E0   8   8   INX
07:F7E1   8   8   LDA $7FCD90,X     ; Read the successor before wrapping the index.
07:F7E5   8   8   TAY
07:F7E6   8   8   TXA
07:F7E7   8   8   AND #$0F
07:F7E9   8   8   STA $7FCDA0       ; Commit wrapped head.
07:F7ED   8   8   CPY $02
07:F7EF   8   8   BEQ $07:F806      ; Same requested mode retains the existing step.
07:F7F1   8   8   LDA #$06
07:F7F3   8   8   STA $03           ; Choose step six for a mode change.
07:F7F5   8   8   STA $0B           ; Remember the falling step.
07:F7F7   8   8   BRA $07:F806      ; Continue to dispatch.
```

### 07:F7F9

Dispatch selected mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA $7FCDA0
07:F7FD   8   8   TAX
07:F7FE   8   8   LDA $7FCD90,X     ; Fetch the current mode from the ring.
07:F802   8   8   STA $02           ; Store +$02.
07:F804   8   8   STZ $03
07:F806   8   8   LDA $02
07:F808   8   8   STA $7FCDA3       ; Publish mode.
07:F80C   8   8   TAX
07:F80D   8   8   JMP ($F810,X)     ; Offsets eight and ten select the two branches using $FDA2.
```

### 07:FA72

Mode eight dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:FA72   8   8   LDX $03           ; Select with local +$03.
07:FA74   8   8   JMP ($FA77,X)     ; Five words. The two active transitions call $FDA2 with Y=$1A.
```

### 07:FA81

Initialize mode eight.

```asm
; Source    M   X   Instruction       Interpretation
07:FA81   8   8   LDA #$03
07:FA83   8   8   STA $1F53         ; Set the mode-specific global to three.
07:FA86   8   8   LDA #$02
07:FA88   8   8   STA $03           ; Set current step two.
07:FA8A   8   8   STA $0B           ; Retain step two at +$0B.
07:FA8C   8   8   STA $7FCDA2       ; Mark transition in progress.
07:FA90   8   8   STZ $0F           ; Clear the local toggle.
07:FA92   8   8   LDA #$1D
07:FA94   8   8   TRB $00C1
07:FA97   8   8   TRB $00C2
07:FA9A   8   8   LDA #$19
07:FA9C   8   8   TSB $00C1
07:FA9F   8   8   LDA #$04
07:FAA1   8   8   TSB $00C2
07:FAA4   8   8   LDA #$02
07:FAA6   8   8   STA $00C9
07:FAA9   8   8   LDA #$13
07:FAAB   8   8   STA $00CA
07:FAAE   8   8   LDA #$0C
07:FAB0   8   8   STA $00CE
07:FAB3   8   8   LDA #$01
07:FAB5   8   8   STA $0E           ; Initial delay one yields a call on this same dispatch.
07:FAB7   8   8   JSR $FF45         ; Clear all source bytes.
07:FABA   8   8   REP #$30          ; Widen A and indexes.
07:FABC  16  16   LDA #$0100
07:FABF  16  16   STA $00BF
07:FAC2  16  16   LDA #$0100
07:FAC5  16  16   STA $1A           ; Set X step $0100.
07:FAC7  16  16   LDA #$FF00
07:FACA  16  16   STA $1C           ; Set Y step $FF00.
07:FACC  16  16   STZ $04
07:FACE  16  16   STZ $1E           ; Clear both allocation indicator and hold timer.
07:FAD0  16  16   SEP #$20          ; Return to byte A with word indexes.
07:FAD2   8  16   JSL $00DAE5       ; Request an auxiliary type 3 object. Both exits retain X16.
```

### 07:FAD6

Handle auxiliary allocation and restore byte widths.

```asm
; Source    M   X   Instruction       Interpretation
07:FAD6   8  16   BNE $07:FB07      ; Failure skips initialization but still starts the transition.
07:FAD8   8  16   INC $0000,X       ; Activate one auxiliary slot.
07:FADB   8  16   LDA #$02
07:FADD   8  16   STA $000A,X       ; Store type 3 ID two.
07:FAE0   8  16   LDA #$03
07:FAE2   8  16   STA $000B,X       ; Write subtype three.
07:FAE5   8  16   STX $0C           ; Save its pointer.
07:FAE7   8  16   LDA #$14
07:FAE9   8  16   STA $1F           ; Load a 20-step hold only on success.
07:FAEB   8  16   LDX $0C
07:FAED   8  16   LDA #$02
07:FAEF   8  16   STA $000B,X       ; Overwrite subtype with two on this same path.
07:FAF2   8  16   STZ $0001,X       ; Clear auxiliary state.
07:FAF5   8  16   STZ $0002,X
07:FAF8   8  16   STZ $0003,X
07:FAFB   8  16   LDX #$0100
07:FAFE   8  16   STX $1A
07:FB00   8  16   LDX #$FF00
07:FB03   8  16   STX $1C
07:FB05   8  16   INC $1E           ; Record that cleanup is needed.
07:FB07   8  16   SEP #$10          ; A8 X16 to A8 X8 on either exit.
```

### 07:FB09

Mode eight rising transition.

```asm
; Source    M   X   Instruction       Interpretation
07:FB09   8   8   LDA #$01
07:FB0B   8   8   STA $1F55         ; Set global indicator.
07:FB0E   8   8   DEC $0E           ; Decrement the interval first.
07:FB10   8   8   LDA $0E
07:FB12   8   8   BNE $07:FB61      ; Skip packing and mutation on nonzero.
07:FB14   8   8   LDA #$02
07:FB16   8   8   STA $0E           ; Reload two before packing.
07:FB18   8   8   LDY #$1A          ; Y=$1A means $031A through $0321.
07:FB1A   8   8   JSR $FDA2         ; JSR in bank $07. The current twelve bytes are read before any increment.
07:FB1D   8   8   LDX #$00          ; Discard returned X.
07:FB1F   8   8   STX $0000         ; Reuse the low scratch byte as a zero change count.
07:FB22   8   8   LDA $7FCDA4,X
07:FB26   8   8   CMP $E9C9,X       ; Compare each byte against DB $06:E9C9 plus X.
07:FB29   8   8   BEQ $07:FB3D      ; Equality skips increment.
07:FB2B   8   8   LDA #$01
07:FB2D   8   8   STA $7FCDA2       ; Flag a changing transition.
07:FB31   8   8   LDA $7FCDA4,X
07:FB35   8   8   INC A
07:FB36   8   8   STA $7FCDA4,X     ; Increment each unequal byte modulo 256. No direction comparison occurs.
07:FB3A   8   8   INC $0000         ; Count changed bytes.
07:FB3D   8   8   INX
07:FB3E   8   8   CPX #$0C
07:FB40   8   8   BNE $07:FB22      ; Repeat until all twelve are checked.
07:FB42   8   8   INC $00A1         ; Increment the shared update byte even on the final unchanged call.
07:FB45   8   8   LDA $0000
07:FB48   8   8   BNE $07:FB61      ; Any change delays completion until a later packed sample.
07:FB4A   8   8   REP #$10          ; Word indexes on this completion route only.
07:FB4C   8  16   LDA #$04
07:FB4E   8  16   STA $03           ; Select hold step four.
07:FB50   8  16   STA $0B           ; Remember it.
07:FB52   8  16   STZ $1F55         ; Clear the global indicator.
07:FB55   8  16   LDA #$00          ; Direct entry for hold step four with byte registers. Rising completion can enter with word indexes.
07:FB57   8  16   STA $7FCDA2       ; Clear the transition flag.
07:FB5B   8  16   LDA $1F           ; Read remaining hold count.
07:FB5D   8  16   BEQ $07:FB61      ; Zero skips the hold decrement.
07:FB5F   8  16   DEC $1F           ; The completion dispatch may already consume one hold count.
```

### 07:FB61

Mode eight common movement tail.

```asm
; Source    M   X   Instruction       Interpretation
07:FB61   8   8   REP #$30          ; Both byte and word indexes can arrive from preceding branches. Set both widths to sixteen.
07:FB63  16  16   LDA $1C
07:FB65  16  16   CLC
07:FB66  16  16   ADC $07
07:FB68  16  16   STA $07           ; Store updated vertical accumulator.
07:FB6A  16  16   LDA $08
07:FB6C  16  16   AND #$00FF
07:FB6F  16  16   STA $00BF         ; Write low-byte-derived vertical offset as a word.
07:FB72  16  16   LDA $1A
07:FB74  16  16   CLC
07:FB75  16  16   ADC $04
07:FB77  16  16   STA $04           ; Store updated horizontal accumulator.
07:FB79  16  16   LDA $1E5D
07:FB7C  16  16   LSR A             ; Halve the camera coordinate.
07:FB7D  16  16   CLC
07:FB7E  16  16   ADC $05
07:FB80  16  16   AND #$00FF
07:FB83  16  16   STA $00BD         ; Store derived horizontal offset.
07:FB86  16  16   RTS               ; Motion path returns A16 X16. Dispatch offset eight can enter this RTS directly with byte registers.
```

### 07:FB87

Mode eight falling transition.

```asm
; Source    M   X   Instruction       Interpretation
07:FB87   8   8   LDA #$01
07:FB89   8   8   STA $7FCDA2       ; Set the transition indicator.
07:FB8D   8   8   STA $1F55
07:FB90   8   8   DEC $0E           ; Decrement the same interval.
07:FB92   8   8   BNE $07:FB61      ; Skip to movement tail for a nonzero count.
07:FB94   8   8   LDA #$02
07:FB96   8   8   STA $0E           ; Reload two.
07:FB98   8   8   LDY #$1A          ; Select $031A again.
07:FB9A   8   8   JSR $FDA2         ; Pack the old bytes before any decrement.
07:FB9D   8   8   LDX #$00
07:FB9F   8   8   STZ $0000         ; Reuse scratch low byte for the change count.
07:FBA2   8   8   LDA $7FCDA4,X
07:FBA6   8   8   BEQ $07:FBB4      ; Zero components stay zero.
07:FBA8   8   8   LDA $7FCDA4,X
07:FBAC   8   8   DEC A
07:FBAD   8   8   STA $7FCDA4,X     ; Write old component minus one.
07:FBB1   8   8   INC $0000         ; Count changed bytes.
07:FBB4   8   8   INX
07:FBB5   8   8   CPX #$0C
07:FBB7   8   8   BNE $07:FBA2      ; Scan twelve bytes.
07:FBB9   8   8   INC $00A1         ; Signal one packed sample.
07:FBBC   8   8   LDA $0000
07:FBBF   8   8   BNE $07:FB61      ; When any changed, continue through the movement tail.
07:FBC1   8   8   LDA #$01
07:FBC3   8   8   STA $7FCDA2
07:FBC7   8   8   LDA $1E
07:FBC9   8   8   BEQ $07:FBDD      ; If no auxiliary was allocated skip its reset and the $1F55 clear.
07:FBCB   8   8   REP #$30
07:FBCD  16  16   LDX $0C           ; Retrieve the word pointer.
07:FBCF  16  16   STZ $0000,X       ; Clear auxiliary header.
07:FBD2  16  16   STZ $0002,X
07:FBD5  16  16   STZ $0003,X       ; The overlapping final word store reaches +$04.
07:FBD8  16  16   SEP #$30          ; Normalize both widths.
07:FBDA   8   8   STZ $1F55         ; Only the auxiliary branch clears this global here.
07:FBDD   8   8   LDA #$1D
07:FBDF   8   8   TRB $00C1
07:FBE2   8   8   TRB $00C2
07:FBE5   8   8   LDA #$11
07:FBE7   8   8   TSB $00C1
07:FBEA   8   8   LDA #$00
07:FBEC   8   8   TSB $00C2
07:FBEF   8   8   LDA #$00
07:FBF1   8   8   STA $00C9
07:FBF4   8   8   LDA #$00
07:FBF6   8   8   STA $00CA
07:FBF9   8   8   LDA #$0A
07:FBFB   8   8   STA $00CE
07:FBFE   8   8   LDA #$00
07:FC00   8   8   STA $02           ; Return mode to zero.
07:FC02   8   8   STZ $03           ; Clear current step.
07:FC04   8   8   STZ $0B           ; Clear remembered step.
07:FC06   8   8   LDA #$00
07:FC08   8   8   STA $7FCDA2       ; Clear global transition status.
07:FC0C   8   8   RTS               ; Completion returns A8 X8.
```

### 07:FC0D

Mode ten dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:FC0D   8   8   LDX $03
07:FC0F   8   8   JMP ($FC12,X)     ; Five program-bank words. The active transitions pass Y=$12.
```

### 07:FC1C

Initialize mode ten.

```asm
; Source    M   X   Instruction       Interpretation
07:FC1C   8   8   LDA #$02
07:FC1E   8   8   STA $1F53         ; Mode-specific value two.
07:FC21   8   8   LDA #$02
07:FC23   8   8   STA $03           ; Step two.
07:FC25   8   8   STA $0B           ; Retain step in +$0B.
07:FC27   8   8   STA $7FCDA2       ; Set the transition flag.
07:FC2B   8   8   STZ $0F
07:FC2D   8   8   LDA #$1D
07:FC2F   8   8   TRB $00C1
07:FC32   8   8   TRB $00C2
07:FC35   8   8   LDA #$11
07:FC37   8   8   TSB $00C1
07:FC3A   8   8   LDA #$04
07:FC3C   8   8   TSB $00C2
07:FC3F   8   8   LDA #$02
07:FC41   8   8   STA $00C9
07:FC44   8   8   LDA #$13
07:FC46   8   8   STA $00CA
07:FC49   8   8   LDA #$01
07:FC4B   8   8   STA $0E           ; Initial interval one.
07:FC4D   8   8   JSR $FF45         ; Clear all twelve source bytes.
07:FC50   8   8   REP #$30          ; Use word widths for setup.
07:FC52  16  16   STZ $00BF
07:FC55  16  16   LDA #$0020
07:FC58  16  16   STA $1A           ; Set the horizontal step to $0020.
07:FC5A  16  16   STZ $0C
07:FC5C  16  16   LDA #$0003
07:FC5F  16  16   STA $14
07:FC61  16  16   PHB               ; Save DB before the seven-byte block transfer.
07:FC62  16  16   LDX #$E954
07:FC65  16  16   LDY #$08DF
07:FC68  16  16   LDA #$0006
07:FC6B  16  16   MVN $06,$00
07:FC6E  16  16   PLB               ; Restore DB for the following absolute reads.
07:FC6F  16  16   SEP #$30          ; Narrow both A and indexes.
07:FC71   8   8   LDA #$14
07:FC73   8   8   STA $1F           ; Set hold count twenty and fall through.
```

### 07:FC75

Mode ten rising transition.

```asm
; Source    M   X   Instruction       Interpretation
07:FC75   8   8   DEC $0E           ; Decrement before sampling.
07:FC77   8   8   LDA $0E
07:FC79   8   8   BNE $07:FCC3      ; Nonzero skips the pack and update.
07:FC7B   8   8   LDA #$02
07:FC7D   8   8   STA $0E           ; Reload two.
07:FC7F   8   8   LDY #$12          ; Y=$12 means $0312 through $0319.
07:FC81   8   8   JSR $FDA2         ; Pack before moving the source toward its target.
07:FC84   8   8   LDX #$00          ; Reset X. The caller discards the final source offset.
07:FC86   8   8   STX $0000         ; Scratch low byte counts changes.
07:FC89   8   8   LDA $7FCDA4,X
07:FC8D   8   8   CMP $E9C9,X       ; Read the same twelve target bytes.
07:FC90   8   8   BEQ $07:FCA4      ; Equal bytes do not change.
07:FC92   8   8   LDA #$01
07:FC94   8   8   STA $7FCDA2       ; Mark the transition.
07:FC98   8   8   LDA $7FCDA4,X
07:FC9C   8   8   INC A
07:FC9D   8   8   STA $7FCDA4,X     ; Store incremented component.
07:FCA1   8   8   INC $0000         ; Count one change.
07:FCA4   8   8   INX
07:FCA5   8   8   CPX #$0C
07:FCA7   8   8   BNE $07:FC89      ; Repeat twelve times.
07:FCA9   8   8   INC $00A1         ; Increment shared update byte.
07:FCAC   8   8   LDA $0000
07:FCAF   8   8   BNE $07:FCC3      ; Any change delays completion.
07:FCB1   8   8   LDA #$00
07:FCB3   8   8   STA $7FCDA2       ; Clear transition indicator.
07:FCB7   8   8   LDA #$04
07:FCB9   8   8   STA $03           ; Select step four.
07:FCBB   8   8   STA $0B           ; Save it.
07:FCBD   8   8   LDA $1F           ; Also the direct hold entry.
07:FCBF   8   8   BEQ $07:FCC3
07:FCC1   8   8   DEC $1F           ; Decrement remaining hold count when nonzero.
```

### 07:FCC3

Mode ten common tail.

```asm
; Source    M   X   Instruction       Interpretation
07:FCC3   8   8   REP #$30          ; Set A16 X16 for motion and the two separate helpers.
07:FCC5  16  16   LDA $1A
07:FCC7  16  16   CLC
07:FCC8  16  16   ADC $04
07:FCCA  16  16   STA $04           ; Advance horizontal accumulator.
07:FCCC  16  16   JSR $FE46         ; Call word-width sibling.
07:FCCF  16  16   JSR $FDDC         ; Adjacent $FDDC requires word widths and performs a separate operation.
07:FCD2  16  16   LDA $0F
07:FCD4  16  16   EOR #$0001
07:FCD7  16  16   STA $0F           ; Toggle bit zero.
07:FCD9  16  16   SEP #$30          ; Restore byte registers. The bypass step also enters here.
07:FCDB   8   8   RTS               ; Return A8 X8.
```

### 07:FCDC

Mode ten falling transition.

```asm
; Source    M   X   Instruction       Interpretation
07:FCDC   8   8   LDA #$01
07:FCDE   8   8   STA $7FCDA2       ; Set global transition indicator.
07:FCE2   8   8   DEC $0E           ; Decrement interval.
07:FCE4   8   8   BNE $07:FD24      ; Skip when nonzero.
07:FCE6   8   8   LDA #$02
07:FCE8   8   8   STA $0E           ; Reload two.
07:FCEA   8   8   LDY #$12          ; Y=$12 again.
07:FCEC   8   8   JSR $FDA2         ; Pack before decrement.
07:FCEF   8   8   LDX #$00
07:FCF1   8   8   STZ $0000         ; Reset low scratch byte.
07:FCF4   8   8   LDA $7FCDA4,X
07:FCF8   8   8   BEQ $07:FD06      ; Zero stays zero.
07:FCFA   8   8   LDA $7FCDA4,X
07:FCFE   8   8   DEC A
07:FCFF   8   8   STA $7FCDA4,X     ; Store decremented component.
07:FD03   8   8   INC $0000         ; Count changed bytes.
07:FD06   8   8   INX
07:FD07   8   8   CPX #$0C
07:FD09   8   8   BNE $07:FCF4      ; Loop over all twelve.
07:FD0B   8   8   INC $00A1         ; Count the packed sample.
07:FD0E   8   8   LDA $0000
07:FD11   8   8   BNE $07:FD24      ; Only an unchanged sample completes.
07:FD13   8   8   LDA #$06
07:FD15   8   8   STA $02           ; Select mode six.
07:FD17   8   8   STZ $03           ; Reset current step.
07:FD19   8   8   STZ $0B           ; Reset remembered step.
07:FD1B   8   8   LDA #$00
07:FD1D   8   8   STA $7FCDA2       ; Clear transition status.
07:FD21   8   8   STZ $08DF         ; Clear the lead byte of the auxiliary block.
07:FD24   8   8   JMP $FCC3         ; Always continue through the common tail.
```

### 07:FD27

Check space before enqueue.

```asm
; Source    M   X   Instruction       Interpretation
07:FD27   8   8   LDA $7FCDA1
07:FD2B   8   8   INC A
07:FD2C   8   8   AND #$0F
07:FD2E   8   8   CMP $7FCDA0
07:FD32   8   8   BEQ $07:FD96      ; Full ring skips insertion but refreshes the timer.
07:FD34   8   8   LDA $7FCDA1
07:FD38   8   8   TAX
07:FD39   8   8   LDA $7FCD90,X
07:FD3D   8   8   INX
07:FD3E   8   8   CMP $0000
07:FD41   8   8   BEQ $07:FD96      ; Duplicate skips insertion.
07:FD43   8   8   CMP #$04
07:FD45   8   8   BPL $07:FD65      ; Previous mode at least four takes the other branch.
07:FD47   8   8   LDA $0000
07:FD4A   8   8   CMP #$08
07:FD4C   8   8   BMI $07:FD86      ; Requested mode below eight needs no intermediate four here.
07:FD4E   8   8   TXA
07:FD4F   8   8   INC A
07:FD50   8   8   AND #$0F
07:FD52   8   8   CMP $7FCDA0
07:FD56   8   8   BEQ $07:FD96      ; Require space for the intermediate.
07:FD58   8   8   TXA
07:FD59   8   8   AND #$0F
07:FD5B   8   8   TAX
07:FD5C   8   8   LDA #$04
07:FD5E   8   8   STA $7FCD90,X     ; Insert four.
07:FD62   8   8   INX
07:FD63   8   8   BRA $07:FD86      ; Proceed to final candidate.
```

### 07:FD65

Alternate intermediate, final insertion and timer.

```asm
; Source    M   X   Instruction       Interpretation
07:FD65   8   8   CMP #$08
07:FD67   8   8   BMI $07:FD96      ; Previous four or six skips insertion.
07:FD69   8   8   TXA
07:FD6A   8   8   INC A
07:FD6B   8   8   AND #$0F
07:FD6D   8   8   CMP $7FCDA0
07:FD71   8   8   BEQ $07:FD96      ; Require space.
07:FD73   8   8   TXA
07:FD74   8   8   AND #$0F
07:FD76   8   8   TAX
07:FD77   8   8   LDA #$06
07:FD79   8   8   STA $7FCD90,X     ; Insert six.
07:FD7D   8   8   INX
07:FD7E   8   8   LDA $0000
07:FD81   8   8   CMP #$08
07:FD83   8   8   BMI $07:FD86      ; Request below eight keeps that intermediate.
07:FD85   8   8   DEX               ; Otherwise reuse its index.
07:FD86   8   8   TXA
07:FD87   8   8   AND #$0F          ; Wrap to sixteen positions.
07:FD89   8   8   TAX
07:FD8A   8   8   LDA $0000
07:FD8D   8   8   STA $7FCD90,X     ; Store candidate.
07:FD91   8   8   TXA
07:FD92   8   8   STA $7FCDA1       ; Publish tail.
07:FD96   8   8   REP #$20
07:FD98  16   8   LDA #$0258
07:FD9B  16   8   STA $7FCDB0       ; Reset 600 on completion or skipped insertion.
07:FD9F  16   8   SEP #$20          ; Narrow A.
07:FDA1   8   8   RTL               ; RTL ends the queue service immediately before the independent $FDA2 entry.
```

### 07:FDA2

Pack four triples into the low WRAM staging buffer.

```asm
; Source    M   X   Instruction       Interpretation
07:FDA2   8   8   LDX #$00          ; A8 X8 Y8 on entry. Reset source offset once. Y is the caller destination offset.
07:FDA4   8   8   LDA $7FCDA6,X     ; Read component c at $7F:CDA6 plus X. Successive X values are 0, 3, 6 and 9.
07:FDA8   8   8   ASL A
07:FDA9   8   8   ASL A             ; Two eight-bit shifts discard original bits seven and six.
07:FDAA   8   8   XBA               ; Move this byte to the hidden high accumulator.
07:FDAB   8   8   LDA #$00          ; Replace the low byte with zero.
07:FDAD   8   8   REP #$20          ; Change only A to sixteen bits. Both indexes remain bytes.
07:FDAF  16   8   STA $0000         ; Save ((c AND $3F) << 10) as a word.
07:FDB2  16   8   LDA $7FCDA5,X     ; Read b and its neighbor c together.
07:FDB6  16   8   AND #$00FF        ; Discard the neighbor. All eight bits of b remain, without a five-bit mask.
07:FDB9  16   8   XBA               ; Exchange bytes to form b << 8.
07:FDBA  16   8   LSR A
07:FDBB  16   8   LSR A
07:FDBC  16   8   LSR A             ; Three word shifts produce b << 5.
07:FDBD  16   8   ORA $0000         ; Combine with the high contribution by OR.
07:FDC0  16   8   STA $0000         ; Scratch now contains b and c contributions only.
07:FDC3  16   8   LDA $7FCDA4,X     ; Read a and its neighbor b.
07:FDC7  16   8   AND #$00FF        ; Keep a as an unsigned byte.
07:FDCA  16   8   ORA $0000         ; OR in the other two contributions. No saturation or field clamp.
07:FDCD  16   8   STA $0300,Y       ; Store the little-endian word at DB:$0300 plus Y.
07:FDD0  16   8   SEP #$20          ; A16 enters SEP. A8 resumes with the high byte retained in B.
07:FDD2   8   8   INX               ; Advance the source index three times.
07:FDD3   8   8   INX
07:FDD4   8   8   INX
07:FDD5   8   8   INY               ; Advance Y twice, modulo 256.
07:FDD6   8   8   INY
07:FDD7   8   8   CPX #$0C          ; Final CPX sees X=$0C. Carry and zero are set, negative is clear.
07:FDD9   8   8   BNE $07:FDA4      ; Loop to the load, skipping the initial index reset.
07:FDDB   8   8   RTS               ; RTS with X=$0C, Y advanced by eight and final low result in A. B retains its high byte. V unchanged. None of the four callers tests the result flags.
```

### 07:FDDC

Separate word-width helper after the packing routine.

```asm
; Source    M   X   Instruction       Interpretation
07:FDDC  16  16   LDX #$0000        ; Independent entry with X16. The $FDA2 loop already returned.
07:FDDF  16  16   LDA $0F
07:FDE1  16  16   LSR A
07:FDE2  16  16   BCC $07:FDE7      ; Use toggle bit zero.
07:FDE4  16  16   LDX #$0044
07:FDE7  16  16   STX $0000         ; Store offset zero or $0044 in scratch.
07:FDEA  16  16   LDX #$0014        ; Start at $14.
07:FDED  16  16   LDA #$00E0
07:FDF0  16  16   CMP #$0021
07:FDF3  16  16   BCC $07:FE22      ; Below $21 use the terminal path.
07:FDF5  16  16   CMP #$00E0
07:FDF8  16  16   BCC $07:FDFD      ; Clamp to $00E0.
07:FDFA  16  16   LDA #$00E0
07:FDFD  16  16   TAY
07:FDFE  16  16   LDA #$00A0
07:FE01  16  16   STA $0952,X
07:FE04  16  16   STA $0972,X
07:FE07  16  16   LDA #$D044
07:FE0A  16  16   CLC
07:FE0B  16  16   ADC $0000
07:FE0E  16  16   STA $0953,X       ; Store first address word.
07:FE11  16  16   CLC
07:FE12  16  16   ADC #$0088
07:FE15  16  16   STA $0973,X       ; Second address is $88 later.
07:FE18  16  16   TYA
07:FE19  16  16   INX
07:FE1A  16  16   INX
07:FE1B  16  16   INX
07:FE1C  16  16   SEC
07:FE1D  16  16   SBC #$0020        ; Consume $20.
07:FE20  16  16   BRA $07:FDF0      ; Loop with index advanced by three.
```

### 07:FE22

Terminate both lists.

```asm
; Source    M   X   Instruction       Interpretation
07:FE22  16  16   ORA #$0080        ; Mark final count.
07:FE25  16  16   STA $0952,X
07:FE28  16  16   STA $0972,X
07:FE2B  16  16   LDA #$D044
07:FE2E  16  16   CLC
07:FE2F  16  16   ADC $0000
07:FE32  16  16   STA $0953,X       ; Store the first final address.
07:FE35  16  16   CLC
07:FE36  16  16   ADC #$0088
07:FE39  16  16   STA $0973,X       ; Store the second final address.
07:FE3C  16  16   INX
07:FE3D  16  16   INX
07:FE3E  16  16   INX
07:FE3F  16  16   STZ $0952,X       ; Clear first terminator word.
07:FE42  16  16   STZ $0972,X       ; Clear second terminator.
07:FE45  16  16   RTS               ; Return with A16 X16.
```

### 07:FE46

Mode ten offset helper.

```asm
; Source    M   X   Instruction       Interpretation
07:FE46  16  16   LDX #$0000
07:FE49  16  16   LDA $0F
07:FE4B  16  16   LSR A
07:FE4C  16  16   BCC $07:FE51      ; Choose the working area from +$0F bit zero.
07:FE4E  16  16   LDX #$0044
07:FE51  16  16   LDA #$0000
07:FE54  16  16   STA $7FD086,X
07:FE58  16  16   STA $7FD10E,X
07:FE5C  16  16   LDA #$0020
07:FE5F  16  16   STA $0000         ; Write $0020 as the loop counter.
07:FE62  16  16   LDA $0C
07:FE64  16  16   AND #$001F        ; Mask the local position to five bits.
07:FE67  16  16   TAY
07:FE68  16  16   LDA $1E5D
07:FE6B  16  16   LSR A
07:FE6C  16  16   CLC
07:FE6D  16  16   ADC $E969,Y
07:FE70  16  16   CLC
07:FE71  16  16   ADC $05
07:FE73  16  16   AND #$00FF
07:FE76  16  16   STA $7FD044,X     ; Store a computed offset.
07:FE7A  16  16   TYA
07:FE7B  16  16   INC A
07:FE7C  16  16   AND #$001F
07:FE7F  16  16   TAY
07:FE80  16  16   INX
07:FE81  16  16   INX
07:FE82  16  16   DEC $0000
07:FE85  16  16   BPL $07:FE68      ; Inclusive decrement loop performs 33 writes.
07:FE87  16  16   DEC $14
07:FE89  16  16   BNE $07:FE92      ; Skip the position change until the countdown expires.
07:FE8B  16  16   LDA #$0003
07:FE8E  16  16   STA $14           ; Reload three.
07:FE90  16  16   INC $0C           ; Increment the local position.
07:FE92  16  16   RTS               ; Return A16 X16 to the $FDDC call.
```

### 07:FF03

Select a candidate by coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:FF03   8   8   REP #$20
07:FF05  16   8   LDA $09E0
07:FF08  16   8   CMP #$0400
07:FF0B  16   8   BPL $07:FF3D      ; Sign-clear distance from $0400 selects zero.
07:FF0D  16   8   LDX #$00          ; Start the three-byte threshold scan.
07:FF0F  16   8   LDY $E91D,X
07:FF12  16   8   LDA $E91B,X       ; Read a threshold word.
07:FF15  16   8   BMI $07:FF3A      ; A negative word goes straight to the return.
07:FF17  16   8   CMP $09DD
07:FF1A  16   8   BPL $07:FF24      ; Stop on the signed comparison branch.
07:FF1C  16   8   LDY $E91D,X       ; On a failed comparison, retain this row base in Y before X moves to the next threshold.
07:FF1F  16   8   INX
07:FF20  16   8   INX
07:FF21  16   8   INX
07:FF22  16   8   BRA $07:FF12      ; Advance by three.
```

### 07:FF24

Resolve a four-way choice.

```asm
; Source    M   X   Instruction       Interpretation
07:FF24  16   8   SEP #$20          ; Restore byte A after the word comparisons.
07:FF26   8   8   STY $0000         ; Save selector base from Y.
07:FF29   8   8   JSL $08CB42       ; Draw a random value.
07:FF2D   8   8   AND #$03          ; Keep two bits.
07:FF2F   8   8   CLC
07:FF30   8   8   ADC $0000
07:FF33   8   8   TAY
07:FF34   8   8   LDA $E938,Y       ; The checked range under DB $06 contains modes zero, two and eight.
07:FF37   8   8   STA $0000         ; Store the candidate in scratch.
07:FF3A   8   8   SEP #$20          ; Negative sentinel can enter this SEP with A16.
07:FF3C   8   8   RTS               ; Return with X still the threshold offset.
```

### 07:FF3D

Force mode zero for the alternate Y range.

```asm
; Source    M   X   Instruction       Interpretation
07:FF3D  16   8   SEP #$20          ; Narrow A.
07:FF3F   8   8   LDA #$00
07:FF41   8   8   STA $0000         ; Write zero. This path did not reset X.
07:FF44   8   8   RTS
```

### 07:FF45

Reset the four source triples.

```asm
; Source    M   X   Instruction       Interpretation
07:FF45   8   8   LDA #$00          ; Byte zero.
07:FF47   8   8   STA $7FCDA4       ; Begin clearing twelve consecutive bytes.
07:FF4B   8   8   STA $7FCDA5
07:FF4F   8   8   STA $7FCDA6
07:FF53   8   8   STA $7FCDA7       ; Second triple.
07:FF57   8   8   STA $7FCDA8
07:FF5B   8   8   STA $7FCDA9
07:FF5F   8   8   STA $7FCDAA       ; Third triple.
07:FF63   8   8   STA $7FCDAB
07:FF67   8   8   STA $7FCDAC
07:FF6B   8   8   STA $7FCDAD       ; Fourth triple.
07:FF6F   8   8   STA $7FCDAE
07:FF73   8   8   STA $7FCDAF       ; Final byte at $7F:CDAF.
07:FF77   8   8   RTS               ; Return to either initialization branch.
```

### 08:CB42

Candidate draw.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP               ; Save caller status.
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Commit high RNG byte.
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6
08:CB57   8   8   STA $09D6         ; Commit low RNG byte. Neither X nor Y is overwritten.
08:CB5A   8   8   PLP               ; Restore caller widths.
```

### 08:CB5B

Candidate draw return.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; Return A8 X8 to $07:FF2D.
```

### 80:D008

Normal $1818 pool traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Forty records of $20 bytes.
80:D00D  16   8   TCD               ; Make record the direct page.
80:D00E  16   8   SEP #$30          ; A16 reaches SEP. Force byte registers before dispatch.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip inactive entries.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A           ; Read pool-local selector.
80:D01A   8   8   ASL A             ; Double the byte.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; JSR indexed by ID into $F653.
80:D01F   8   8   REP #$21          ; After return, REP restores word A and clears carry regardless of previous widths.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; End before $1D18.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30          ; Force byte registers.
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050
80:D039   8   8   BPL $80:D048      ; Positive active markers skip the controller call.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Same table for negative active markers.
80:D046   8   8   BRA $80:D050      ; Move to scan continuation.
```

### 80:F754

Table $F653 bridge for $19.

```asm
; Source    M   X   Instruction       Interpretation
80:F754   8   8   JSL $07F6C9       ; Full operand $07:F6C9 establishes physical program bank $07 for the short calls.
80:F758   8   8   RTS               ; Return to the selected traversal.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `EnemyExtractor/RomImage.cs`
- `XSharpShared/Graphics/Snes/SnesTileRenderer.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp/Engine/IO/NativePalettePlacement.cs`
- `ROMExporter/NativePalettePrograms.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `docs/parity/native-code/x2/x2-pool-f653-19.md`
- `tools/parity/test_x2_weather_rows.py`

## Open questions

- For source bytes a, b, c the word is a OR (b << 5) OR ((c AND $3F) << 10). With the observed bounds this matches the field order in XSharpShared SnesTileRenderer.SubtractFixedColor and the inverse masks in Color. The ROM lacks a general five-bit clamp, so arbitrary inputs can overlap fields. The host comparison is arithmetic only.
- With uninterrupted active dispatch and reset bytes, the first rising sample occurs on setup. The other fifteen are separated by two active dispatches, giving completion on dispatch 31 counting setup as one. A descent starting from the targets and retained interval two finishes on its 32nd uninterrupted dispatch. Override step eight, restricted pool processing or the player X gate can change observed timing.
- Stage 02 family one parameter zero appears twice at index 3 (128,944) and index 61 (2688,384). Both entries are also present in the XSharp 02.xlevel native event list. Each establishes a controller placement. Queue contents and player state determine its active mode.
- XSharp PaletteAnimation.Apply interprets words supplied by imported data or frames. NativePalettePlacement.Read admits type one ID $33. The ROMExporter NativePalettePrograms reader also identifies that separate controller. These sources do not establish the ID $19 runtime ramps or a verified transfer from this staging area. The reviewed HunterBaseStudio MMX2 symbol catalogs showed no exact helper match. No live timing or transfer comparison was performed.
- The ordinary $06:E938 candidate range lacks mode ten. The enemy $20 bridge in x2-pool-f653-19 supplies it via $04:9935 for weapon responses 7 and 16. See x2-service-07fe93 and test_x2_weather_rows.py for the separate queue admission, setup and publication checks. The hit, transition timing and actual display remain conditional.
