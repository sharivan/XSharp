# X2 — Purple Buster satellite history, pooled readers and delayed retirement

X2 USA. The $F9EA directory belongs to twelve $20-byte slots at $0B48 and has no direct stage-event family. Its ID $05 is a sampled-position reader allocated by the upgraded purple Buster satellites. A weapon $1D core in the separate $F90D table can reserve satellite subtypes two and one, each able to request three readers from $0B48. Failure can leave a partial set at either level. The $80 addresses use the mirror of the low-bank dispatcher. Initial DB=$06 follows $00:8038..803B. The history uses two 256-byte pages in $7F, each with 32 eight-byte entries. Interpreting +$3D as a next-write cursor is essential for the sample ages.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pool $0B48 ID $05 child | +$00 | 1 | Occupancy one after allocation. This enters the ordinary pass but takes the presentation-only branch on restricted visits. | `2A:C4B6`, `80:D10F`, `80:D12C` |
| Pool $0B48 ID $05 child | +$01 | 1 | Initialization latch. Zero initializes and falls through to the first sample. | `01:8539`, `01:853D` |
| Pool $0B48 ID $05 child | +$05 | 2 | Sampled integer X. The fractional byte is untouched. | `01:8572` |
| Pool $0B48 ID $05 child | +$08 | 2 | Sampled integer Y. | `01:8578` |
| Pool $0B48 ID $05 child | +$0A | 1 | Pool-local ID $05. | `2A:C4BB`, `80:D153` |
| Pool $0B48 ID $05 child | +$0B | 1 | Ordinal from two down to zero. Indexes one byte per sequence selector and one word per history displacement. | `2A:C4C4`, `01:8543`, `01:854E`, `01:8550` |
| Pool $0B48 ID $05 child | +$0C | 2 | Direct page address of the owner, used as a word index into low WRAM. | `2A:C4CF`, `01:8555` |
| Pool $0B48 ID $05 child | +$0E | 1 | Display eligibility high bit cleared by the ordinary controller pass. | `80:D151`, `80:D137` |
| Pool $0B48 ID $05 child | +$11 | 1 | Copied once from the owner before the first child update. | `2A:C4C0` |
| Pool $0B48 ID $05 child | +$12 | 1 | Fifth sample byte passed to the display service. | `01:857E`, `01:8580` |
| Pool $0B48 ID $05 child | +$16 | 1 | Shared group $54. | `01:8541` |
| Pool $0B48 ID $05 child | +$18 | 1 | Copy of owner +$18. | `2A:C4C9` |
| Pool $0B48 ID $05 child | +$1A | 2 | Buffer base in bank $7F, copied once from the owner and addressed indirectly with Y. | `2A:C4D4`, `01:8566`, `01:8576`, `01:857E` |
| ROM bank $06 | $B59E | 6 | Three little-endian signed displacement words indexed by twice the ordinal. Values -16, -24 and -32 select progressively older samples. | `01:855B` |
| ROM bank $06 | $B5A4 | 3 | Selector bytes one, zero and zero for ordinals zero, one and two. | `01:8545` |
| Weapon $1D satellite | +$01 | 1 | Even phase offset. Phase $0A drains the history. | `2A:C2FA`, `2A:C30D`, `2A:C3A5`, `2A:C3EF` |
| Weapon $1D satellite | +$02 | 1 | Secondary movement selector reused for first entry into cleanup. | `2A:C3AA`, `2A:C3C1`, `2A:C402`, `2A:C406` |
| Weapon $1D satellite | +$0B | 1 | Subtype two or one. Determines buffer page and initial displacement. | `2A:C251`, `2A:C31B`, `2A:C367` |
| Weapon $1D satellite | +$0C | 2 | Core weapon address. This is distinct from the child link in the $0B48 pool. | `2A:C261`, `2A:C460`, `2A:C473` |
| Weapon $1D satellite | +$12 | 1 | Display-order byte from the pattern, included in the position sample. | `2A:C446`, `2A:C49F` |
| Weapon $1D satellite | +$1A | 2 | Horizontal velocity, independent of the child pointer at the same offset. | `2A:C3CF`, `2A:C44D` |
| Weapon $1D satellite | +$1C | 2 | Signed vertical velocity. Independent motion updates X only. | `2A:C452` |
| Weapon $1D satellite | +$37 | 1 | Movement record byte offset, normally advanced by six. | `2A:C320`, `2A:C436`, `2A:C45B` |
| Weapon $1D satellite | +$38 | 1 | Duration during motion, then a 30-visit countdown during drain. | `2A:C324`, `2A:C432`, `2A:C441`, `2A:C40A`, `2A:C424` |
| Weapon $1D satellite | +$39 | 2 | Buffer base $B800 for subtype one and $B900 for subtype two, both in bank $7F. | `2A:C372`, `2A:C4D2`, `2A:C493`, `2A:C417` |
| Weapon $1D satellite | +$3D | 1 | Next-write offset modulo 256. The reader loads a word but discards the adjacent high byte after addition. | `2A:C37C`, `2A:C48F`, `2A:C4A8`, `2A:C422`, `01:8557` |
| History record in bank $7F | +$00 | 2 | Integer X. Initial $7F00 keeps it outside the window. A word equal to $FFFF ends this child. | `2A:C493`, `2A:C4FA`, `2A:C417`, `01:8566` |
| History record in bank $7F | +$02 | 2 | Integer Y. Not consulted if X is the sentinel. | `2A:C499`, `2A:C4F6`, `01:8576` |
| History record in bank $7F | +$04 | 1 | Copied display-order byte. No velocity or fraction is read from this record. | `2A:C4A1`, `01:857E` |
| History record in bank $7F | +$05 | 3 | Remaining bytes of the eight-byte stride initialized to zero. No use in the reviewed playback path. | `2A:C4EB`, `2A:C4EF` |
| ROM bank $06 | $BA55 | 4 | Two signed XY byte pairs for initial satellite displacement. | `2A:C337`, `2A:C34A` |
| ROM bank $06 | $BA59 | 3 | First motion-record offsets indexed by weapon subtype. | `2A:C31D` |
| ROM bank $06 | $BA5C | 85 | Fourteen six-byte records, each containing duration, display byte and XY velocity words, followed by a zero duration. | `2A:C438`, `2A:C443`, `2A:C44A`, `2A:C44F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D114` | `4D D1` | `80` | `80:D14D` | `80:D113` | Visit all occupied slots on this path. |
| `80:D133` | `4D D1` | `80` | `80:D14D` | `80:D132` | Only the sign-set case reaches the ID selector. |
| `80:D13C` | `59 D8 00` | encoded | `00:D859` | `80:D13B` | Display-window helper. |
| `80:F9F4` | `19 FA` | `80` | `80:FA19` | `80:D157` | Pool $F9EA ID $05, offset $0A. |
| `80:FA1A` | `39 85 01` | encoded | `01:8539` | `80:FA19` | Enter the controller with the slot direct page and M8/X8. |
| `01:8549` | `90 C6 08` | encoded | `08:C690` | `01:8548` | Shared initialization saves and restores the caller flags. The following REP sets both widths explicitly. |
| `01:856F` | `5C DB 00` | encoded | `00:DB5C` | `01:856E` | Tail-clear slot words +$00, +$02 and +$0E. $00:DB5C restores M8, preserving X16. |
| `01:8586` | `59 D8 00` | encoded | `00:D859` | `01:8585` | Tail-call the display-window service. Off-window rejection clears +$0E without freeing the slot. |
| `2A:C4B1` | `B1 DA 00` | encoded | `00:DAB1` | `2A:C4B0` | Search the twelve $20-byte slots at $0B48. Both returns are M8/X16 and preserve Y. |
| `80:F947` | `DB F9` | `80` | `80:F9DB` | `80:D104` | Weapon ID $1D, separate from the local history-reader ID. |
| `80:F9DC` | `E2 C1 2A` | encoded | `2A:C1E2` | `80:F9DB` | Enter bank $2A with a weapon slot selected. |
| `2A:C1E7` | `FA C2` | `2A` | `2A:C2FA` | `2A:C1E6` | A nonzero value dispatches the satellite. |
| `2A:C1EE` | `FA C1` | `2A` | `2A:C1FA` | `2A:C1EB` | Initialize core. |
| `2A:C1F0` | `8D C2` | `2A` | `2A:C28D` | `2A:C1EB` | Core motion. |
| `2A:C1F2` | `C8 C2` | `2A` | `2A:C2C8` | `2A:C1EB` | Core reaction. |
| `2A:C1F4` | `87 C2` | `2A` | `2A:C287` | `2A:C1EB` | Resume core motion. |
| `2A:C1F6` | `E8 C2` | `2A` | `2A:C2E8` | `2A:C1EB` | Transition with contact effect. |
| `2A:C1F8` | `F0 C2` | `2A` | `2A:C2F0` | `2A:C1EB` | Core retirement. |
| `2A:C219` | `2B 89 01` | encoded | `01:892B` | `2A:C218` | Resolve gun coordinates before the satellite copies. |
| `2A:C243` | `02 DB 00` | encoded | `00:DB02` | `2A:C242` | $00:DB02 scans the weapon pool. On either return A is byte-sized and indexes are words. |
| `2A:C27C` | `90 C6 08` | encoded | `08:C690` | `2A:C27B` | Select group $54 sequence two. |
| `2A:C280` | `B8 C9 08` | encoded | `08:C9B8` | `2A:C27F` | Shared update preserves the status. |
| `2A:C284` | `59 D8 00` | encoded | `00:D859` | `2A:C283` | Enter the display-window service. |
| `2A:C2ED` | `67 E1 08` | encoded | `08:E167` | `2A:C2EC` | The effect uses $08:E167 in the separate $1818 pool, not a $0B48 reader. |
| `2A:C2FF` | `0B C3` | `2A` | `2A:C30B` | `2A:C2FC` | Initialize satellite. |
| `2A:C301` | `9F C3` | `2A` | `2A:C39F` | `2A:C2FC` | Update and publish. |
| `2A:C303` | `E3 C3` | `2A` | `2A:C3E3` | `2A:C2FC` | Reaction still publishes. |
| `2A:C305` | `99 C3` | `2A` | `2A:C399` | `2A:C2FC` | Resume ordinary update. |
| `2A:C307` | `E8 C2` | `2A` | `2A:C2E8` | `2A:C2FC` | Request contact effect. |
| `2A:C309` | `02 C4` | `2A` | `2A:C402` | `2A:C2FC` | Drain the history. |
| `2A:C377` | `DF C4` | `2A` | `2A:C4DF` | `2A:C376` | Initialize all records. |
| `2A:C37A` | `AB C4` | `2A` | `2A:C4AB` | `2A:C379` | Attempt three children using a different pool. |
| `2A:C37F` | `32 C4` | `2A` | `2A:C432` | `2A:C37E` | Select the first movement record. Initial setup does not publish an actual position. |
| `2A:C388` | `90 C6 08` | encoded | `08:C690` | `2A:C387` | Select group $54 sequence one. |
| `2A:C392` | `B8 C9 08` | encoded | `08:C9B8` | `2A:C391` | Only subtype one makes this shared service call here. |
| `2A:C396` | `59 D8 00` | encoded | `00:D859` | `2A:C395` | Enter display processing. |
| `08:B096` | `51 BD` | `08` | `08:BD51` | `08:B095` | Common display reset with the slot index preserved. |
| `08:B09B` | `49 85 00` | encoded | `00:8549` | `08:B09A` | Submit the shared request. |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | A nonzero $1F25 selects restricted weapon processing. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | $80:D0A0 walks the weapon slots before the reader slots. |
| `80:CEC3` | `24 D1` | `80` | `80:D124` | `80:CEC2` | Restricted child scan. |
| `80:CEC8` | `07 D1` | `80` | `80:D107` | `80:CEC7` | Readers see the cursor after the weapon pass. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Restricted weapon pass. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | The same weapon-before-reader order applies here. |
| `80:CF09` | `24 D1` | `80` | `80:D124` | `80:CF08` | Restricted reader scan. |
| `80:CF0E` | `07 D1` | `80` | `80:D107` | `80:CF0D` | Enter the same $0B48 scan. |
| `2A:C29B` | `19 D9 00` | encoded | `00:D919` | `2A:C29A` | Accelerate and move before clamping stored velocity. |
| `2A:C2AC` | `3A D9 00` | encoded | `00:D93A` | `2A:C2AB` | Accelerate and move before the positive limit. |
| `2A:C2BD` | `73 C6 08` | encoded | `08:C673` | `2A:C2BC` | Advance the core sequence. |
| `2A:C2C1` | `B8 C9 08` | encoded | `08:C9B8` | `2A:C2C0` | Invoke the shared update. |
| `2A:C2C5` | `59 D8 00` | encoded | `00:D859` | `2A:C2C4` | Apply the display window. |
| `2A:C2D1` | `90 C6 08` | encoded | `08:C690` | `2A:C2D0` | Select sequence three. |
| `2A:C2DD` | `73 C6 08` | encoded | `08:C673` | `2A:C2DC` | Advance the sequence. |
| `2A:C2E1` | `B8 C9 08` | encoded | `08:C9B8` | `2A:C2E0` | Apply the common update. |
| `2A:C2E5` | `59 D8 00` | encoded | `00:D859` | `2A:C2E4` | Test the display window. |
| `2A:C2F7` | `67 DB 00` | encoded | `00:DB67` | `2A:C2F6` | The core retires immediately in phase ten. Satellites have a separate drain phase. |
| `2A:C3B0` | `89 C4` | `2A` | `2A:C489` | `2A:C3AF` | Publish a sample after movement, including on the switch to independent motion. |
| `2A:C3B3` | `59 D8 00` | encoded | `00:D859` | `2A:C3B2` | Reach the display service only after publication. |
| `2A:C3B6` | `BA C3` | `2A` | `2A:C3BA` | `2A:C3AC` | Motion zero tracks the core. |
| `2A:C3B8` | `DE C3` | `2A` | `2A:C3DE` | `2A:C3AC` | Motion two travels independently. |
| `2A:C3BB` | `71 C4` | `2A` | `2A:C471` | `2A:C3BA` | The helper returns Z for an occupied core slot with matching local ID. |
| `2A:C3D5` | `32 C4` | `2A` | `2A:C432` | `2A:C3D4` | Refresh the motion segment if due. |
| `2A:C3D8` | `AF D9 00` | encoded | `00:D9AF` | `2A:C3D7` | Integrate the satellite velocities. |
| `2A:C3DC` | `5E C4` | `2A` | `2A:C45E` | `2A:C3DB` | Tail-add the integer core X displacement before publishing the sample. |
| `2A:C3DF` | `E3 D9 00` | encoded | `00:D9E3` | `2A:C3DE` | Integrate X only. The sequence of movement records no longer advances. |
| `2A:C3F4` | `73 C6 08` | encoded | `08:C673` | `2A:C3F3` | Advance the sequence. |
| `2A:C3F8` | `B8 C9 08` | encoded | `08:C9B8` | `2A:C3F7` | Run the shared helper. |
| `2A:C3FC` | `89 C4` | `2A` | `2A:C489` | `2A:C3FB` | Publish one final sample even on the transition. |
| `2A:C3FF` | `59 D8 00` | encoded | `00:D859` | `2A:C3FE` | Tail-call display. |
| `2A:C42F` | `67 DB 00` | encoded | `00:DB67` | `2A:C42E` | Clear the weapon slot through the projectile retirement service. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BA55` | `033A55` | `2A:C337` | 2 | 2 | 2 | 4 | At file $033A55, X8 is 0 or 2 for satellite 1 or 2. DBR $06. The word load takes the low byte as a signed integer horizontal offset, +8 or -8. Facing does not mirror it. |
| `06:BA56` | `033A56` | `2A:C34A` | 2 | 2 | 2 | 4 | The overlapping word at file $033A56 or $033A58 supplies Y offsets -21 and +21. The high byte of the second load is $06:BA59. AND #$00FF discards it. This is a physical read, with no subtype-zero selector claim. |
| `06:BA5A` | `033A5A` | `2A:C31D` | 2 | 1 | 1 | 2 | Operand `06:BA59`, first byte index 1. DBR $06, A8/X8. At file $033A5A the two nonzero subtypes select offsets 0 and $2A. Each primes +$38 to one and runs the first fetch at $2A:C37E before publication or velocity integration. |
| `06:BA5C` | `033A5C` | `2A:C438`, `2A:C443`, `2A:C44A`, `2A:C44F` | 14 | 6 | 1 + 1 + 2 + 2 | 84 | Fourteen adjacent rows at file $033A5C. Each has duration 1, draw class 2 or 6, then signed 8.8 VX and positive-up VY. Rows 7 through 13 negate both velocities of rows 0 through 6. Only A widens for the last two reads. The cursor advances by six. The first ordinary attached motion advances again before integration and adds only the integer parent X delta. |
| `06:BAB0` | `033AB0` | `2A:C438` | 1 | 1 | 1 | 1 | Operand `06:BA5C`, first byte index 84. Only the zero duration at file $033AB0 is read. STZ +$37 and BRA reload row zero during this same update. Both satellites cross the sentinel twice in 28 attached motion updates. The detached path at $2A:C3DE leaves cursor, draw class and VY alone while integrating X. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D107

Regular $0B48 pool scan, shown in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D107   8   8   REP #$20
80:D109  16   8   LDA #$0B48        ; Begin at $0B48.
80:D10C  16   8   TCD
80:D10D  16   8   SEP #$30          ; Force byte accumulator and indexes after selecting each direct page.
80:D10F   8   8   LDA $00
80:D111   8   8   BEQ $80:D116      ; Skip empty slots.
80:D113   8   8   JSR $D14D         ; Visit all occupied slots on this path.
80:D116   8   8   REP #$21          ; Clear carry and widen A for the stride.
80:D118  16   8   TDC
80:D119  16   8   ADC #$0020
80:D11C  16   8   CMP #$0CC8        ; Stop at $0CC8 after twelve $20-byte slots.
80:D11F  16   8   BCC $80:D10C
80:D121  16   8   SEP #$30
80:D123   8   8   RTS
```

### 80:D124

Restricted pass over the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D124   8   8   REP #$20
80:D126  16   8   LDA #$0B48
80:D129  16   8   TCD
80:D12A  16   8   SEP #$30          ; Both widths are byte-sized.
80:D12C   8   8   LDA $00
80:D12E   8   8   BEQ $80:D13F      ; Zero skips the slot.
80:D130   8   8   BPL $80:D137      ; Positive occupancy bypasses dispatch.
80:D132   8   8   JSR $D14D         ; Only the sign-set case reaches the ID selector.
80:D135   8   8   BRA $80:D13F      ; Join the slot increment.
```

### 80:D137

Restricted display gate and common slot advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D137   8   8   LDA $0E
80:D139   8   8   BPL $80:D13F      ; A clear high bit in +$0E skips the display service.
80:D13B   8   8   JSL $00D859       ; Display-window helper.
80:D13F   8   8   REP #$21
80:D141  16   8   TDC
80:D142  16   8   ADC #$0020
80:D145  16   8   CMP #$0CC8        ; The exclusive limit is unchanged.
80:D148  16   8   BCC $80:D129
80:D14A  16   8   SEP #$30
80:D14C   8   8   RTS
```

### 80:D14D

Shared local ID selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear bit 7 in +$0E.
80:D153   8   8   LDA $0A           ; Double the ID in byte A with byte indexes.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Resolve the bank-local word at $F9EA plus twice the ID.
```

### 80:FA19

Local ID $05 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA19   8   8   JSL $018539       ; Enter the controller with the slot direct page and M8/X8.
80:FA1D   8   8   RTS               ; Return to the selected pool scan.
```

### 01:8539

Initialize once, compute a history offset and stop at a sentinel.

```asm
; Source    M   X   Instruction       Interpretation
01:8539   8   8   LDX $01           ; Nonzero +$01 skips initialization.
01:853B   8   8   BNE $01:854C
01:853D   8   8   INC $01           ; Mark initialized on the first visit.
01:853F   8   8   LDA #$54
01:8541   8   8   STA $16           ; Set sequence group $54.
01:8543   8   8   LDX $0B           ; Use the byte ordinal directly.
01:8545   8   8   LDA $B5A4,X       ; Fetch the selector byte under DB=$06.
01:8548   8   8   JSL $08C690       ; Shared initialization saves and restores the caller flags. The following REP sets both widths explicitly.
01:854C   8   8   REP #$30
01:854E  16  16   LDA $0B           ; The word includes adjacent link bits, masked out at $8550.
01:8550  16  16   AND #$00FF
01:8553  16  16   ASL A             ; Double the ordinal for a two-byte displacement table.
01:8554  16  16   TAY
01:8555  16  16   LDX $0C           ; Read the owner direct page address as a word.
01:8557  16  16   LDA $003D,X       ; Load a word at owner +$3D. Only its low byte contributes after the final mask.
01:855A  16  16   CLC
01:855B  16  16   ADC $B59E,Y       ; Add the ordinal displacement from $06:B59E.
01:855E  16  16   AND #$00FF        ; Wrap the sum to a byte offset before the first indirect read.
01:8561  16  16   TAY
01:8562  16  16   PEA $067F         ; Push $067F, low byte on top. This stages two fixed bank selections without using PHB.
01:8565  16  16   PLB               ; Select DB=$7F while D remains the child slot.
01:8566  16  16   LDA ($1A),Y       ; Read a 16-bit X from the buffer at +$1A plus the computed offset.
01:8568  16  16   CMP #$FFFF        ; Compare X alone with the terminator $FFFF.
01:856B  16  16   BNE $01:8572      ; Other values use the live path.
01:856D  16  16   PLB               ; Consume the remaining stack byte to select DB=$06.
01:856E  16  16   JML $00DB5C       ; Tail-clear slot words +$00, +$02 and +$0E. $00:DB5C restores M8, preserving X16.
```

### 01:8572

Apply a live sample.

```asm
; Source    M   X   Instruction       Interpretation
01:8572  16  16   STA $05           ; Write integer X.
01:8574  16  16   INY
01:8575  16  16   INY
01:8576  16  16   LDA ($1A),Y       ; Read the adjacent Y word at offset two.
01:8578  16  16   STA $08
01:857A  16  16   INY
01:857B  16  16   INY
01:857C  16  16   SEP #$20          ; Select byte A for the fifth byte.
01:857E   8  16   LDA ($1A),Y       ; Read the sample attribute.
01:8580   8  16   STA $12           ; Write the display-order field.
01:8582   8  16   PLB               ; Select DB=$06 using the other half of PEA.
01:8583   8  16   SEP #$10          ; Restore byte indexes.
01:8585   8   8   JML $00D859       ; Tail-call the display-window service. Off-window rejection clears +$0E without freeing the slot.
```

### 2A:C4AB

Reserve up to three display children in descending ordinal order.

```asm
; Source    M   X   Instruction       Interpretation
2A:C4AB   8   8   REP #$10
2A:C4AD   8  16   LDY #$0002        ; Start with word Y equal to two.
2A:C4B0   8  16   JSL $00DAB1       ; Search the twelve $20-byte slots at $0B48. Both returns are M8/X16 and preserve Y.
2A:C4B4   8  16   BNE $2A:C4DC      ; On failure stop immediately, preserving any earlier reservations.
2A:C4B6   8  16   INC $0000,X       ; Increment the low occupancy byte of a free slot.
2A:C4B9   8  16   LDA #$05
2A:C4BB   8  16   STA $000A,X       ; Assign local ID $05 in the $F9EA directory.
2A:C4BE   8  16   LDA $11
2A:C4C0   8  16   STA $0011,X       ; Copy the owner attribute byte.
2A:C4C3   8  16   TYA
2A:C4C4   8  16   STA $000B,X       ; Store the low byte of the ordinal as +$0B.
2A:C4C7   8  16   LDA $18
2A:C4C9   8  16   STA $0018,X       ; Copy owner +$18.
2A:C4CC   8  16   REP #$20
2A:C4CE  16  16   TDC
2A:C4CF  16  16   STA $000C,X       ; Store the owner direct page as a word in +$0C.
2A:C4D2  16  16   LDA $39
2A:C4D4  16  16   STA $001A,X       ; Copy the buffer base word into child +$1A. Later updates read this copy.
2A:C4D7  16  16   SEP #$20
2A:C4D9   8  16   DEY
2A:C4DA   8  16   BPL $2A:C4B0      ; Try ordinals two, one and zero until Y goes negative.
2A:C4DC   8  16   SEP #$10          ; Restore byte indexes even on allocation failure.
2A:C4DE   8   8   RTS
```

### 00:DAB1

Free-slot search for the $0B48 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAB1   8  16   REP #$30          ; Use M16/X16 internally.
00:DAB3  16  16   LDX #$0B48
00:DAB6  16  16   LDA $0000,X       ; Inspect the full occupancy and initialization word.
00:DAB9  16  16   BEQ $00:DAFF      ; A zero word branches to $00:DAFF, whose SEP sets Z and M8.
00:DABB  16  16   TXA
00:DABC  16  16   CLC
00:DABD  16  16   ADC #$0020
00:DAC0  16  16   TAX
00:DAC1  16  16   CPX #$0CC8        ; Stop at the exclusive $0CC8 limit.
00:DAC4  16  16   BCC $00:DAB6
00:DAC6  16  16   SEP #$20
00:DAC8   8  16   LDA #$01          ; Exhaustion returns one and clears Z with X16 retained.
00:DACA   8  16   RTL
```

### 80:D0F0

Weapon pool dispatch before the history readers.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05           ; The ordinary weapon pass saves previous integer coordinates at +$22 and +$24.
80:D0F4  16   8   STA $22
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
80:D0FA  16   8   SEP #$20
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit 7 of the display flags before dispatch.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Use the $F90D directory for the nine $40-byte weapon slots from $10D8 to below $1318.
```

### 80:F9DB

Weapon $1D bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9DB   8   8   JSL $2AC1E2       ; Enter bank $2A with a weapon slot selected.
80:F9DF   8   8   RTS
```

### 2A:C1E2

Classify weapon $1D by subtype.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1E2   8   8   LDA $0B
2A:C1E4   8   8   BEQ $2A:C1E9      ; Zero selects the core.
2A:C1E6   8   8   JMP $C2FA         ; A nonzero value dispatches the satellite.
```

### 2A:C1E9

Core state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1E9   8   8   LDX $01
2A:C1EB   8   8   JMP ($C1EE,X)     ; Phase is an even byte offset.
```

### 2A:C1FA

Create the weapon core and attempt a satellite pair.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1FA   8   8   LDA #$02
2A:C1FC   8   8   STA $01           ; Set phase two.
2A:C1FE   8   8   LDA #$FF
2A:C200   8   8   STA $10
2A:C202   8   8   INC $0A55         ; Increment the second active counter.
2A:C205   8   8   STZ $30
2A:C207   8   8   LDA #$04
2A:C209   8   8   STA $12
2A:C20B   8   8   LDA #$08
2A:C20D   8   8   STA $18
2A:C20F   8   8   LDA $09E9
2A:C212   8   8   AND #$70
2A:C214   8   8   ORA #$06
2A:C216   8   8   STA $11           ; Copy player orientation and priority bits.
2A:C218   8   8   JSL $01892B       ; Resolve gun coordinates before the satellite copies.
2A:C21C   8   8   REP #$20
2A:C21E  16   8   LDA #$0200
2A:C221  16   8   BIT $10
2A:C223  16   8   BVS $2A:C228
2A:C225  16   8   LDA #$FE00
2A:C228  16   8   STA $1A           ; Set horizontal speed to plus or minus 512 subpixels.
2A:C22A  16   8   STZ $1C
2A:C22C  16   8   LDA #$4000
2A:C22F  16   8   STA $1E           ; Set X acceleration byte $40.
2A:C231  16   8   LDA #$BA4D
2A:C234  16   8   STA $20
2A:C236  16   8   LDA #$9C58
2A:C239  16   8   STA $31
2A:C23B  16   8   SEP #$20
2A:C23D   8   8   REP #$10
2A:C23F   8  16   LDY #$0002        ; Request subtype two before subtype one.
2A:C242   8  16   JSL $00DB02       ; $00:DB02 scans the weapon pool. On either return A is byte-sized and indexes are words.
```

### 2A:C246

Populate secondary weapon slots, retaining partial success.

```asm
; Source    M   X   Instruction       Interpretation
2A:C246   8  16   BNE $2A:C273      ; Failure stops further satellite attempts without aborting the core.
2A:C248   8  16   INC $0000,X
2A:C24B   8  16   LDA #$1D
2A:C24D   8  16   STA $000A,X       ; Secondary slots also have ID $1D.
2A:C250   8  16   TYA
2A:C251   8  16   STA $000B,X       ; Store the subtype from Y.
2A:C254   8  16   LDA $11
2A:C256   8  16   STA $0011,X
2A:C259   8  16   LDA $18
2A:C25B   8  16   STA $0018,X
2A:C25E   8  16   REP #$20
2A:C260  16  16   TDC
2A:C261  16  16   STA $000C,X       ; Store the core address in satellite +$0C.
2A:C264  16  16   LDA $05           ; Copy integer coordinates only.
2A:C266  16  16   STA $0005,X
2A:C269  16  16   LDA $08
2A:C26B  16  16   STA $0008,X
2A:C26E  16  16   SEP #$20
2A:C270   8  16   DEY
2A:C271   8  16   BNE $2A:C242      ; Attempt the next subtype if nonzero.
2A:C273   8  16   SEP #$10          ; Force byte indexes after either outcome.
2A:C275   8   8   LDA #$54
2A:C277   8   8   STA $16
2A:C279   8   8   LDA #$02
2A:C27B   8   8   JSL $08C690       ; Select group $54 sequence two.
2A:C27F   8   8   JSL $08C9B8       ; Shared update preserves the status.
2A:C283   8   8   JML $00D859       ; Enter the display-window service.
```

### 2A:C2E8

Shared phase eight requests a separate contact effect.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2E8   8   8   LDA #$0A
2A:C2EA   8   8   STA $01           ; Select phase $0A.
2A:C2EC   8   8   JML $08E167       ; The effect uses $08:E167 in the separate $1818 pool, not a $0B48 reader.
```

### 2A:C2FA

Satellite state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2FA   8   8   LDX $01
2A:C2FC   8   8   JMP ($C2FF,X)     ; Six word targets addressed directly by +$01.
```

### 2A:C30B

Each initialized satellite owns one circular history.

```asm
; Source    M   X   Instruction       Interpretation
2A:C30B   8   8   LDA #$02
2A:C30D   8   8   STA $01           ; Enter phase two.
2A:C30F   8   8   LDA #$FF
2A:C311   8   8   STA $10
2A:C313   8   8   INC $0A0D         ; Increment both active counters.
2A:C316   8   8   INC $0A55
2A:C319   8   8   STZ $30
2A:C31B   8   8   LDX $0B
2A:C31D   8   8   LDA $BA59,X       ; Subtypes one and two select pattern offsets zero and $2A via $06:BA59 plus subtype.
2A:C320   8   8   STA $37
2A:C322   8   8   LDA #$01
2A:C324   8   8   STA $38           ; Seed duration one to force an immediate record load.
2A:C326   8   8   LDA $18
2A:C328   8   8   CLC
2A:C329   8   8   ADC #$04          ; Adjust inherited +$18 by four.
2A:C32B   8   8   STA $18
2A:C32D   8   8   REP #$20
2A:C32F  16   8   LDA $0B
2A:C331  16   8   AND #$00FF
2A:C334  16   8   DEC A
2A:C335  16   8   ASL A             ; Compute twice the subtype minus one, with subtraction before doubling.
2A:C336  16   8   TAX
2A:C337  16   8   LDA $BA55,X       ; Sign-extend the X offset byte.
2A:C33A  16   8   AND #$00FF
2A:C33D  16   8   BIT #$0080
2A:C340  16   8   BEQ $2A:C345
2A:C342  16   8   ORA #$FF00
2A:C345  16   8   CLC
2A:C346  16   8   ADC $05
2A:C348  16   8   STA $05
2A:C34A  16   8   LDA $BA56,X       ; Sign-extend Y independently. Offsets are (+8,-21) and (-8,+21).
2A:C34D  16   8   AND #$00FF
2A:C350  16   8   BIT #$0080
2A:C353  16   8   BEQ $2A:C358
2A:C355  16   8   ORA #$FF00
2A:C358  16   8   CLC
2A:C359  16   8   ADC $08
2A:C35B  16   8   STA $08
2A:C35D  16   8   LDA #$BA51
2A:C360  16   8   STA $20
2A:C362  16   8   LDA #$9C58
2A:C365  16   8   STA $31
2A:C367  16   8   LDA $0B           ; Mask subtype to a byte, subtract one and exchange bytes to scale by 256.
2A:C369  16   8   AND #$00FF
2A:C36C  16   8   DEC A
2A:C36D  16   8   XBA
2A:C36E  16   8   CLC
2A:C36F  16   8   ADC #$B800        ; Add $B800, producing $B800 or $B900.
2A:C372  16   8   STA $39           ; Save the buffer address.
2A:C374  16   8   SEP #$20
2A:C376   8   8   JSR $C4DF         ; Initialize all records.
2A:C379   8   8   JSR $C4AB         ; Attempt three children using a different pool.
2A:C37C   8   8   STZ $3D           ; Reset the write cursor even on partial or total failure.
2A:C37E   8   8   JSR $C432         ; Select the first movement record. Initial setup does not publish an actual position.
2A:C381   8   8   LDA #$54
2A:C383   8   8   STA $16
2A:C385   8   8   LDA #$01
2A:C387   8   8   JSL $08C690       ; Select group $54 sequence one.
2A:C38B   8   8   LDA $0B
2A:C38D   8   8   CMP #$01
2A:C38F   8   8   BNE $2A:C395
2A:C391   8   8   JSL $08C9B8       ; Only subtype one makes this shared service call here.
2A:C395   8   8   JML $00D859       ; Enter display processing.
```

### 08:B078

One documented origin of the core weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:B078   8  16   LDA #$08
08:B07A   8  16   STA $0018,X
08:B07D   8  16   STZ $90
08:B07F   8  16   LDA #$04
08:B081   8  16   STA $0012,X
08:B084   8  16   LDA $8F           ; Use player +$8F as an unscaled byte index.
08:B086   8  16   AND #$FF
08:B088   8  16   TAY
08:B089   8  16   LDA $AFF7,Y       ; The two nonzero stock levels at $06:AFF7 both select weapon $1D.
08:B08C   8  16   STA $000A,X       ; Store the weapon ID into the allocated slot.
08:B08F   8  16   INC A
08:B090   8  16   STA $1F1E
08:B093   8  16   STZ $8F           ; Consume the second stock.
08:B095   8  16   JSR $BD51         ; Common display reset with the slot index preserved.
08:B098   8  16   LDA #$06
08:B09A   8  16   JSL $008549       ; Submit the shared request.
08:B09E   8  16   INC $0000,X       ; Activate the slot.
08:B0A1   8  16   INC $35
08:B0A3   8  16   STZ $000B,X       ; Clear subtype so the first entry selects the core.
08:B0A6   8  16   RTS
```

### 80:CEAB

Early weapon-pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; A nonzero $1F35 bypasses this early pair of scans.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA
80:CEB5   8   8   JSR $D0C2         ; A nonzero $1F25 selects restricted weapon processing.
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Early ordinary weapon pass and child gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; $80:D0A0 walks the weapon slots before the reader slots.
80:CEBD   8   8   LDA $1F25         ; Test $1F25 again, independently of the prior choice.
80:CEC0   8   8   BEQ $80:CEC7
80:CEC2   8   8   JSR $D124         ; Restricted child scan.
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Early ordinary child pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107         ; Readers see the cursor after the weapon pass.
```

### 80:CEF1

Late weapon-pass selection.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; A zero $1F35 skips the late pair.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00
80:CEFB   8   8   JSR $D0C2         ; Restricted weapon pass.
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Late ordinary weapon pass and child gate.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; The same weapon-before-reader order applies here.
80:CF03   8   8   LDA $1F25
80:CF06   8   8   BEQ $80:CF0D
80:CF08   8   8   JSR $D124         ; Restricted reader scan.
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Late ordinary child pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107         ; Enter the same $0B48 scan.
```

### 2A:C287

Core phase six and the camera gate of phase two.

```asm
; Source    M   X   Instruction       Interpretation
2A:C287   8   8   LDA #$02
2A:C289   8   8   STA $01           ; Resume phase two and clear the damage gate.
2A:C28B   8   8   STZ $30
2A:C28D   8   8   LDA $0E
2A:C28F   8   8   BNE $2A:C296      ; A nonzero previous display flag permits movement.
2A:C291   8   8   LDA #$0A
2A:C293   8   8   STA $01           ; Schedule retirement on the next visit.
2A:C295   8   8   RTL
```

### 2A:C296

Core leftward motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C296   8   8   BIT $11
2A:C298   8   8   BVS $2A:C2AB      ; Bit $40 selects the opposite direction.
2A:C29A   8   8   JSL $00D919       ; Accelerate and move before clamping stored velocity.
2A:C29E   8   8   REP #$20
2A:C2A0  16   8   LDA #$F800
2A:C2A3  16   8   CMP $1A
2A:C2A5  16   8   BMI $2A:C2BA
2A:C2A7  16   8   STA $1A           ; Store the negative limit when needed.
2A:C2A9  16   8   BRA $2A:C2BA
```

### 2A:C2AB

Core rightward motion and common update.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2AB   8   8   JSL $00D93A       ; Accelerate and move before the positive limit.
2A:C2AF   8   8   REP #$20
2A:C2B1  16   8   LDA #$0800
2A:C2B4  16   8   CMP $1A
2A:C2B6  16   8   BPL $2A:C2BA
2A:C2B8  16   8   STA $1A           ; Limit the stored velocity to $0800.
2A:C2BA  16   8   SEP #$20          ; Rejoin with M8/X8 after SEP.
2A:C2BC   8   8   JSL $08C673       ; Advance the core sequence.
2A:C2C0   8   8   JSL $08C9B8       ; Invoke the shared update.
2A:C2C4   8   8   JML $00D859       ; Apply the display window.
```

### 2A:C2C8

Core phase four.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2C8   8   8   LDX $02
2A:C2CA   8   8   BNE $2A:C2D4
2A:C2CC   8   8   INC $02           ; Latch initial entry.
2A:C2CE   8   8   LDA #$03
2A:C2D0   8   8   JSL $08C690       ; Select sequence three.
2A:C2D4   8   8   LDA $0F
2A:C2D6   8   8   BPL $2A:C2DC
2A:C2D8   8   8   LDA #$0A
2A:C2DA   8   8   STA $01           ; A negative sequence flag selects phase $0A.
2A:C2DC   8   8   JSL $08C673       ; Advance the sequence.
2A:C2E0   8   8   JSL $08C9B8       ; Apply the common update.
2A:C2E4   8   8   JML $00D859       ; Test the display window.
```

### 2A:C2F0

Core phase ten.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2F0   8   8   DEC $0A0D         ; Balance both counters.
2A:C2F3   8   8   DEC $0A55
2A:C2F6   8   8   JML $00DB67       ; The core retires immediately in phase ten. Satellites have a separate drain phase.
```

### 2A:C399

Satellite phase six and the active camera gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:C399   8   8   LDA #$02
2A:C39B   8   8   STA $01           ; Restore phase two and clear the weapon-side gate.
2A:C39D   8   8   STZ $30
2A:C39F   8   8   LDA $0E           ; Phase two reads the previous contact flags.
2A:C3A1   8   8   BNE $2A:C3AA
2A:C3A3   8   8   LDA #$0A
2A:C3A5   8   8   STA $01           ; A zero byte arms phase $0A and resets the secondary selector. No sample is published on this path.
2A:C3A7   8   8   STZ $02
2A:C3A9   8   8   RTL
```

### 2A:C3AA

Ordinary satellite update.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3AA   8   8   LDX $02
2A:C3AC   8   8   JSR ($C3B6,X)     ; The movement byte is an offset in the two-word table.
2A:C3AF   8   8   JSR $C489         ; Publish a sample after movement, including on the switch to independent motion.
2A:C3B2   8   8   JML $00D859       ; Reach the display service only after publication.
```

### 2A:C3BA

Switch to independent travel if the core check fails.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3BA   8   8   JSR $C471         ; The helper returns Z for an occupied core slot with matching local ID.
2A:C3BD   8   8   BEQ $2A:C3D4      ; A successful check branches into tracked motion.
2A:C3BF   8   8   LDA #$02
2A:C3C1   8   8   STA $02           ; On a mismatch latch motion two.
2A:C3C3   8   8   REP #$20
2A:C3C5  16   8   LDA #$0800
2A:C3C8  16   8   BIT $10           ; Test bit $40 in +$11 via word BIT at +$10.
2A:C3CA  16   8   BVS $2A:C3CF
2A:C3CC  16   8   LDA #$F800
2A:C3CF  16   8   STA $1A           ; Set horizontal velocity to +$0800 or -$0800. This transition does not integrate.
2A:C3D1  16   8   SEP #$20
2A:C3D3   8   8   RTS
```

### 2A:C3D4

Tracked motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3D4   8   8   JSR $C432         ; Refresh the motion segment if due.
2A:C3D7   8   8   JSL $00D9AF       ; Integrate the satellite velocities.
2A:C3DB   8   8   JMP $C45E         ; Tail-add the integer core X displacement before publishing the sample.
```

### 2A:C3DE

Independent motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3DE   8   8   JSL $00D9E3       ; Integrate X only. The sequence of movement records no longer advances.
2A:C3E2   8   8   RTS
```

### 2A:C3E3

Phase four still publishes samples.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3E3   8   8   LDX $02
2A:C3E5   8   8   BNE $2A:C3E9
2A:C3E7   8   8   INC $02           ; Mark entry once.
2A:C3E9   8   8   LDA $0F
2A:C3EB   8   8   BPL $2A:C3F3      ; A sign-set sequence flag selects phase $0A and resets +$02.
2A:C3ED   8   8   LDA #$0A
2A:C3EF   8   8   STA $01
2A:C3F1   8   8   STZ $02
2A:C3F3   8   8   JSL $08C673       ; Advance the sequence.
2A:C3F7   8   8   JSL $08C9B8       ; Run the shared helper.
2A:C3FB   8   8   JSR $C489         ; Publish one final sample even on the transition.
2A:C3FE   8   8   JML $00D859       ; Tail-call display.
```

### 2A:C402

Write a single X terminator into the next history slot.

```asm
; Source    M   X   Instruction       Interpretation
2A:C402   8   8   LDX $02
2A:C404   8   8   BNE $2A:C41D      ; Later calls bypass this write.
2A:C406   8   8   INC $02           ; Mark entry once.
2A:C408   8   8   LDA #$1E
2A:C40A   8   8   STA $38           ; Start the 30-step cleanup countdown.
2A:C40C   8   8   REP #$20
2A:C40E  16   8   PEA $067F         ; Stage DB=$7F and then DB=$06.
2A:C411  16   8   PLB
2A:C412  16   8   LDY $3D           ; Y is byte-sized and holds the current cursor.
2A:C414  16   8   LDA #$FFFF
2A:C417  16   8   STA ($39),Y       ; Write only the first word $FFFF. Do not advance the cursor yet.
2A:C419  16   8   PLB               ; Restore DB to $06.
2A:C41A  16   8   SEP #$20
2A:C41C   8   8   RTL
```

### 2A:C41D

Drain the buffer before retiring the satellite.

```asm
; Source    M   X   Instruction       Interpretation
2A:C41D   8   8   LDA $3D
2A:C41F   8   8   CLC
2A:C420   8   8   ADC #$08          ; Advance the byte cursor by eight even without writing another sample.
2A:C422   8   8   STA $3D
2A:C424   8   8   DEC $38           ; Count thirty subsequent visits.
2A:C426   8   8   BNE $2A:C41C      ; While nonzero jump back to the RTL at $C41C.
2A:C428   8   8   DEC $0A0D         ; Balance both active counters.
2A:C42B   8   8   DEC $0A55
2A:C42E   8   8   JML $00DB67       ; Clear the weapon slot through the projectile retirement service.
```

### 2A:C432

Duration and rewind logic for the movement records.

```asm
; Source    M   X   Instruction       Interpretation
2A:C432   8   8   DEC $38           ; Predecrement the current duration.
2A:C434   8   8   BNE $2A:C45D      ; Keep current values if time remains.
2A:C436   8   8   LDX $37
2A:C438   8   8   LDA $BA5C,X       ; Use the byte offset into $06:BA5C.
2A:C43B   8   8   BNE $2A:C441
2A:C43D   8   8   STZ $37           ; A zero duration resets the offset, then retries immediately.
2A:C43F   8   8   BRA $2A:C436
```

### 2A:C441

Load a six-byte movement record.

```asm
; Source    M   X   Instruction       Interpretation
2A:C441   8   8   STA $38           ; Store duration and display byte.
2A:C443   8   8   LDA $BA5D,X
2A:C446   8   8   STA $12
2A:C448   8   8   REP #$20
2A:C44A  16   8   LDA $BA5E,X       ; Read signed 8.8 X and Y velocity words.
2A:C44D  16   8   STA $1A
2A:C44F  16   8   LDA $BA60,X
2A:C452  16   8   STA $1C
2A:C454  16   8   SEP #$20
2A:C456   8   8   LDA $37
2A:C458   8   8   CLC
2A:C459   8   8   ADC #$06          ; Advance the byte offset by six.
2A:C45B   8   8   STA $37
2A:C45D   8   8   RTS
```

### 2A:C45E

Add the parent displacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:C45E   8   8   REP #$30
2A:C460  16  16   LDX $0C           ; Access the core using the satellite backlink.
2A:C462  16  16   LDA $0005,X
2A:C465  16  16   SEC
2A:C466  16  16   SBC $0022,X       ; Subtract the integer X snapshot saved at +$22.
2A:C469  16  16   CLC
2A:C46A  16  16   ADC $05
2A:C46C  16  16   STA $05           ; Apply the difference to satellite integer X and restore both byte widths.
2A:C46E  16  16   SEP #$30
2A:C470   8   8   RTS
```

### 2A:C471

Validate the satellite link to the core.

```asm
; Source    M   X   Instruction       Interpretation
2A:C471   8   8   REP #$10
2A:C473   8  16   LDX $0C
2A:C475   8  16   LDA $0000,X
2A:C478   8  16   BEQ $2A:C484      ; Empty core fails.
2A:C47A   8  16   LDA $000A,X
2A:C47D   8  16   CMP $0A           ; Only compare local IDs. No subtype, generation or backlink validation is visible.
2A:C47F   8  16   BNE $2A:C484
2A:C481   8  16   SEP #$10          ; SEP leaves the comparison zero flag unchanged.
2A:C483   8   8   RTS
```

### 2A:C484

Core-link mismatch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C484   8  16   SEP #$10
2A:C486   8   8   LDA #$01          ; Return nonzero with byte indexes.
2A:C488   8   8   RTS
```

### 2A:C489

Publish one sample into the circular buffer.

```asm
; Source    M   X   Instruction       Interpretation
2A:C489   8   8   REP #$20
2A:C48B  16   8   PEA $067F         ; Stage DB=$7F then DB=$06.
2A:C48E  16   8   PLB
2A:C48F  16   8   LDY $3D           ; Read the byte cursor into Y.
2A:C491  16   8   LDA $05
2A:C493  16   8   STA ($39),Y       ; Store integer X.
2A:C495  16   8   INY
2A:C496  16   8   INY
2A:C497  16   8   LDA $08
2A:C499  16   8   STA ($39),Y       ; Store integer Y two bytes later.
2A:C49B  16   8   INY
2A:C49C  16   8   INY
2A:C49D  16   8   SEP #$20
2A:C49F   8   8   LDA $12
2A:C4A1   8   8   STA ($39),Y       ; Store display byte +$12 at offset four.
2A:C4A3   8   8   PLB               ; Restore DB=$06 without PHB.
2A:C4A4   8   8   TYA
2A:C4A5   8   8   CLC
2A:C4A6   8   8   ADC #$04          ; Add four to the already advanced Y, giving an eight-byte stride modulo 256.
2A:C4A8   8   8   STA $3D
2A:C4AA   8   8   RTS
```

### 2A:C4DF

Prepare all 32 history entries before creating children.

```asm
; Source    M   X   Instruction       Interpretation
2A:C4DF   8   8   REP #$30
2A:C4E1  16  16   PEA $067F
2A:C4E4  16  16   PLB               ; Select DB=$7F.
2A:C4E5  16  16   LDY #$00FE        ; Descend from byte offset $FE in two-byte stores.
2A:C4E8  16  16   LDA #$0000
2A:C4EB  16  16   STA ($39),Y       ; Clear bytes four through seven of each record.
2A:C4ED  16  16   DEY
2A:C4EE  16  16   DEY
2A:C4EF  16  16   STA ($39),Y
2A:C4F1  16  16   DEY
2A:C4F2  16  16   DEY
2A:C4F3  16  16   LDA #$7F00        ; Seed both integer coordinate words with $7F00. This is distinct from $FFFF retirement.
2A:C4F6  16  16   STA ($39),Y
2A:C4F8  16  16   DEY
2A:C4F9  16  16   DEY
2A:C4FA  16  16   STA ($39),Y
2A:C4FC  16  16   DEY
2A:C4FD  16  16   DEY
2A:C4FE  16  16   BPL $2A:C4E8      ; Continue until word Y underflows.
2A:C500  16  16   PLB               ; Restore DB=$06 and M8/X8.
2A:C501  16  16   SEP #$30
2A:C503   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs`
- `XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs`
- `XSharp/Engine/PlayerX2ArmBuster.cs`
- `XSharp.Tests/X2ArmBusterTests.cs`
- `XSharp.Tests/PlayerX2ArmFiringTests.cs`
- `tools/parity/test_x2_satellite_motion.py`

## Open questions

- On an ordinary pass the owner writes a sample, then increments the cursor by eight. The reader offsets -16, -24 and -32 therefore select one, two and three published samples before the newest one. The first visible sample for each ordinal follows two, three or four writes respectively when the previous entries still carry $7F00. Window admission is a separate requirement. The first free child gets ordinal two, so reduced capacity favors the oldest sample.
- Phase $0A writes one $FFFF X word at the current cursor and advances nothing on that visit. The next thirty owner visits advance by eight without writing another sample. With uninterrupted ordinary scans and no collision with another writer, ordinals zero, one and two read the terminator after two, three and four advances respectively. The reader ends on the X word alone. A real X of $FFFF would also match. The switch from motion to cleanup does not itself free the owner.
- The reader follows a raw owner address for the cursor and a copied page address for the data, without validating owner occupancy, identity or generation. Each satellite validates its own core by occupancy and local ID only. These tests establish no protection against stale links or two concurrent writers choosing the same subtype page. Actual coexistence, slot contention and interruption behavior remain unmeasured.
- X2ArmBusterControl models the unmirrored initial offsets, movement records, parent displacement, cursor increments and the 30-update drain. X2PurpleBuster synchronizes the current part and suppresses visibility in routine ten. The inspected paths do not show a corresponding 32-record history buffer or six separately reserved $0B48 readers. The managed arm tests compare TrailIndex and the root and two satellite variants. Those checks alone cannot verify delayed child coordinates or sentinel timing.
- Normal and restricted dispatch can differ. The restricted pass skips controller updates for occupancy one, even when an older display flag permits presentation. Age estimates above count cursor advances, not unconditional game frames. This is a static review with no emulator, rendered output or test execution.
- The bounded movement tests run both subtypes under both facing values. Initialization rejoins at $2A:C37E after separately testing the position and seed. Parent X deltas vary independently of orientation. Two complete periods check every reader and both rewinds, without assuming the child pool or renderer is available. The duration checks 0, 2, 128, 129 and 255 are synthetic. Zero predecrements to 255 without reading a new row.
