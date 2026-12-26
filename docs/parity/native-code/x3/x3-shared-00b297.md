# X3 — Resource-offset and actor-attribute reset before stage preparation

$00:B297 (headerless file offset $003297). Both byte-mode callers clear $7F:8000 through $7F:83FF in one descending loop. The first 512 bytes hold 256 staging words. Two further 256-byte arrays provide the tile-base low byte and companion flags read by actor initialization. Clearing this table does not visit existing actors. The caller at $8E54 then clears separate foreground arrays through $00:9101 (file $001101) and $00:90ED (file $0010ED). The stage caller at $A212 instead starts group $20 immediately. The reviewed callers use D zero and DBR=$06. The long stores in $B297 have neither dependency.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $8000 | 512 | Staging word by twice the resource ID. | `00:B2A0`, `00:B745`, `00:B2EB` |
| Bank $7F | $8200 | 256 | Low tile base by ID. | `00:B2A0`, `00:B3B8`, `02:E19B` |
| Bank $7F | $8300 | 256 | Companion flags by ID, including the special $0A row. | `00:B2A0`, `00:B270`, `00:B282`, `02:E1A1` |
| Actor at D | +$11 | 1 | Cached flags. The reset never visits the actor copy. | `02:E1A5` |
| Actor at D | +$18 | 1 | Cached low tile base. | `02:E19F` |
| Bank $7E | $E800 | 1024 | Foreground layout bytes. The adjacent $EC00 background range survives this call. | `00:9107`, `00:910A` |
| Bank $7E | $2800 | 32256 | Foreground scene words, stopping immediately before $A600. | `00:90F3`, `00:90F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8E55` | `97 B2` | `00` | `00:B297` | `00:8E54` | Reset all three resource arrays. |
| `00:8E58` | `01 91` | `00` | `00:9101` | `00:8E57` | Clear foreground layout. |
| `00:8E5B` | `ED 90` | `00` | `00:90ED` | `00:8E5A` | Clear foreground scene definitions. |
| `00:A213` | `97 B2` | `00` | `00:B297` | `00:A212` | Reset all three resource arrays. |
| `00:A218` | `7A B4` | `00` | `00:B47A` | `00:A217` | Load group $20. |
| `00:A21B` | `62 81` | `00` | `00:8162` | `00:A21A` | Yield. |
| `00:B2F9` | `A8 B3` | `00` | `00:B3A8` | `00:B2F8` | Publish the low tile base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B297

Clear 512 words.

```asm
; Source    M   X   Instruction       Interpretation
00:B297   8   8   PHP               ; Save complete processor status.
00:B298   8   8   REP #$30
00:B29A  16  16   LDX #$03FE        ; Start at the last even byte displacement.
00:B29D  16  16   LDA #$0000
00:B2A0  16  16   STA $7F8000,X     ; Write the low then high byte of zero.
00:B2A4  16  16   DEX
00:B2A5  16  16   DEX
00:B2A6  16  16   BPL $00:B2A0      ; Include displacement zero. X wraps to $FFFE on exit.
00:B2A8  16  16   PLP               ; Restore status including both widths. Incoming byte indexes truncate X to $FE.
```

### 00:B2A9

Return shown with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B2A9   8   8   RTS               ; B:A=0, Y, D and DBR unchanged. No other WRAM reset follows by fallthrough.
```

### 00:8E4E

First setup path.

```asm
; Source    M   X   Instruction       Interpretation
00:8E4E   8   8   STZ $1FD1
00:8E51   8   8   STZ $1FD7         ; Clear the two progression bytes before resetting the graphics tables.
00:8E54   8   8   JSR $B297         ; Clear the bank $7F tables.
00:8E57   8   8   JSR $9101         ; Then the first bank $7E layout.
00:8E5A   8   8   JSR $90ED         ; Finally the first bank $7E scene-definition area.
```

### 00:9101

Clear $7E:E800..EBFF.

```asm
; Source    M   X   Instruction       Interpretation
00:9101   8   8   REP #$30
00:9103  16  16   PEA $067E         ; Push $06 then $7E.
00:9106  16  16   PLB               ; Select data bank $7E.
00:9107  16  16   LDX #$03FE        ; Clear 512 words in descending order.
00:910A  16  16   STZ $E800,X
00:910D  16  16   DEX
00:910E  16  16   DEX
00:910F  16  16   BPL $00:910A      ; Proceed while the decremented word offset is nonnegative.
00:9111  16  16   PLB               ; Select bank $06 explicitly. The resulting N and Z are both clear.
00:9112  16  16   SEP #$30
00:9114   8   8   RTS               ; A survives, X=$FE, Y low survives and both widths are byte. C and V are unchanged.
```

### 00:90ED

Clear $7E:2800..A5FF.

```asm
; Source    M   X   Instruction       Interpretation
00:90ED   8   8   REP #$30
00:90EF  16  16   PEA $067E         ; Push $06 then $7E.
00:90F2  16  16   PLB               ; Select data bank $7E.
00:90F3  16  16   LDX #$7DFE        ; Clear 16128 words in descending order.
00:90F6  16  16   STZ $2800,X
00:90F9  16  16   DEX
00:90FA  16  16   DEX
00:90FB  16  16   BPL $00:90F6      ; Proceed while the decremented word offset is nonnegative.
00:90FD  16  16   PLB               ; Select bank $06 explicitly. The resulting N and Z are both clear.
00:90FE  16  16   SEP #$30
00:9100   8   8   RTS               ; A survives, X=$FE, Y low survives and both widths are byte. C and V are unchanged.
```

### 00:A204

Ordinary stage path.

```asm
; Source    M   X   Instruction       Interpretation
00:A204   8   8   LDA #$04
00:A206   8   8   STA $1F23         ; Hide the weapon meter.
00:A209   8   8   STZ $1F22         ; Request player HP setup.
00:A20C   8   8   STZ $1F1F
00:A20F   8   8   STZ $1F20
00:A212   8   8   JSR $B297         ; Clear all three graphics arrays.
00:A215   8   8   LDY #$20
00:A217   8   8   JSR $B47A         ; Start the reviewed group $20 setup.
00:A21A   8   8   JSR $8162
```

### 00:B730

Existing worker publication.

```asm
; Source    M   X   Instruction       Interpretation
00:B730   8   8   REP #$30
00:B732  16  16   LDA #$0000
00:B735  16  16   TCD
00:B736  16  16   LDA $98
00:B738  16  16   AND #$00FF
00:B73B  16  16   STA $00
00:B73D  16  16   ASL A             ; Twice the zero-extended resource ID.
00:B73E  16  16   TAX
00:B73F  16  16   ASL A
00:B740  16  16   ADC $98
00:B742  16  16   TAY
00:B743  16  16   LDA $F9
00:B745  16  16   STA $7F8000,X     ; Publish the WRAM staging offset at that word index.
```

### 00:B2DB

Existing scattered-transfer service.

```asm
; Source    M   X   Instruction       Interpretation
00:B2DB   8  16   PHX
00:B2DC   8  16   PHY
00:B2DD   8  16   PHD
00:B2DE   8  16   REP #$20
00:B2E0  16  16   LDA #$0000
00:B2E3  16  16   TCD
00:B2E4  16  16   LDA $98
00:B2E6  16  16   AND #$00FF
00:B2E9  16  16   ASL A
00:B2EA  16  16   TAX
00:B2EB  16  16   LDA $7F8000,X     ; Read the staging word for this ID.
00:B2EF  16  16   STA $EE
00:B2F1  16  16   LDA $48
00:B2F3  16  16   CMP #$8000
00:B2F6  16  16   BNE $00:B2FB
00:B2F8  16  16   JMP $B3A8         ; The $8000 destination bypasses transfers but still publishes a tile base.
```

### 00:B3A8

Publish the second array.

```asm
; Source    M   X   Instruction       Interpretation
00:B3A8  16  16   REP #$20
00:B3AA  16  16   LDA $98
00:B3AC  16  16   AND #$00FF
00:B3AF  16  16   TAX
00:B3B0  16  16   LDA $48           ; Read the destination word.
00:B3B2  16  16   LSR A
00:B3B3  16  16   LSR A
00:B3B4  16  16   LSR A
00:B3B5  16  16   LSR A
00:B3B6  16  16   SEP #$20
00:B3B8   8  16   STA $7F8200,X     ; Low byte of the destination shifted right four.
00:B3BC   8  16   XBA
00:B3BD   8  16   STA $4A           ; Keep the remaining high byte separately.
00:B3BF   8  16   PLD
00:B3C0   8  16   PLY
00:B3C1   8  16   PLX
00:B3C2   8  16   RTS
```

### 00:B266

Publish the third array.

```asm
; Source    M   X   Instruction       Interpretation
00:B266   8  16   LDA #$00
00:B268   8  16   XBA
00:B269   8  16   LDA $98
00:B26B   8  16   TAX               ; Undoubled resource ID.
00:B26C   8  16   LDA $4A
00:B26E   8  16   ORA #$20
00:B270   8  16   STA $7F8300,X     ; Publish the adjusted flags with bit five set.
00:B274   8  16   PLX
```

### 00:B280

Fixed override on task completion.

```asm
; Source    M   X   Instruction       Interpretation
00:B280   8  16   LDA #$04
00:B282   8  16   STA $7F830A       ; The reserved entry for ID $0A becomes four after processing the task.
00:B286   8  16   STZ $0040
```

### 02:E15C

Example actor consumer.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A           ; Take actor ID from the low byte.
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Five times ID minus one, with subtraction performed before scaling.
02:E16F  16  16   STA $0000
```

### 02:E172

Resolve and cache the attributes.

```asm
; Source    M   X   Instruction       Interpretation
02:E172  16  16   TAX
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Load the animation set from the metadata row.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; The next byte is the resource ID. Actor $35 reads $8A from $06:E393.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the same two byte arrays as the earlier-title initializer at $82:8293.
02:E19F   8  16   STA $18           ; Store the cached low part.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Store the cached flags.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30
02:E1AB   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-00b1dc.md`
- `docs/parity/native-code/x3/x3-shared-00a52b.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x1/x1-actor-08.md`
- `EnemyExtractor/X3StageSpriteUploads.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`

## Open questions

- Regression. Check both M and index widths, guards at $7F:7FFF/$8400 and the exact 1,024 writes. Initialize actor $35 with nonzero resource flags, reset the tables and initialize a second record. Only the new record sees zeros. Compare the additional bank-$7E clears with the separate stage path.
- X3StageSpriteUploads.Read enumerates upload records and JsonLevelLoader.SelectGraphics binds prepared layer sets. These local operations do not establish when existing actor caches acquire new attributes. Compare the last pre-reset and first post-reset slots before attributing a visible transition to these stores.
