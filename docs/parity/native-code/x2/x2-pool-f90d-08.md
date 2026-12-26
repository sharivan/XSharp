# X2 — Normal Bubble Splash shot lifecycle and slot mask

X2 weapon ID $08 is the uncharged Bubble Splash shot. The weapon dispatcher selects it from nine player weapon slots. A separate seven-bit occupancy mask assigns a per-shot index. Six primary offsets cover setup, motion, forced burst, burst animation and cleanup. This ID is local to the weapon directory and has no stage-placement family.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Normal weapon D | +$00 | 1 | The candidate header is activated by the player. A positive byte runs in the normal scan. A negative byte can also run in the restricted scan. | `08:B737`, `80:D0A8`, `80:D0CA`, `80:D0CE`, `00:DB69` |
| Normal weapon D | +$01 | 1 | Even routine offset. Zero initializes, two flies, four and six share a forced burst entry, eight processes the burst and ten disposes. | `01:8FDB`, `01:8FF7`, `01:8FFC`, `01:90DC`, `01:90E7`, `01:911D` |
| Normal weapon D | +$02 | 1 | Flight offsets zero, two, four, six and burst offsets zero and two are distinct tables. | `01:908E`, `01:90A5`, `01:90B4`, `01:90CB`, `01:90DE`, `01:90E9`, `01:90EB`, `01:90FE` |
| Normal weapon D | +$04 | 3 | Horizontal fraction followed by integer X. The muzzle helper writes only the word. Horizontal motion adds signed velocity. | `01:8955`, `00:D9E6`, `00:D9EA`, `00:D9B2`, `00:D9C3` |
| Normal weapon D | +$07 | 3 | Vertical fraction followed by integer Y. Positive native velocity moves upward by subtraction. | `01:895E`, `00:D9C8`, `00:D9CC`, `00:D9DF` |
| Normal weapon D | +$0A | 1 | Admission writes the normal weapon code $08. The charged counterpart $11 uses another bridge. | `08:B923`, `80:D100` |
| Normal weapon D | +$0B | 1 | Normal argument zero at admission, then random expansion selector two through ten. The same selector indexes the burst lookup. | `08:B75B`, `01:907B`, `01:90B6`, `01:9106` |
| Normal weapon D | +$0E | 1 | The dispatcher removes bit 7. The inner camera test writes zero outside and $81 inside. Visibility is independent of the occupancy bit. | `80:D0FE`, `00:D87B`, `00:D882` |
| Normal weapon D | +$0F | 1 | Bit 7 is checked before the pose step in the expansion, rise and burst states. | `01:90AE`, `01:90C5`, `01:9117` |
| Normal weapon D | +$10 | 1 | Set to $FF. The word BIT starting here takes its overflow flag from bit six of +$11. | `01:9000`, `01:9045`, `01:8949` |
| Normal weapon D | +$11 | 1 | Inherit player bits $70 and OR six. Bit $40 controls the signs of the muzzle offset and horizontal speed. | `01:901C`, `01:9045`, `01:9141` |
| Normal weapon D | +$12 | 1 | Draw queue offset zero for the normal bubble. | `01:9013`, `00:D886` |
| Normal weapon D | +$16 | 1 | Family $44 with initial selector one. | `01:906F`, `01:907F`, `01:90A9` |
| Normal weapon D | +$18 | 1 | Twice the one-based index of the claimed bubble bit, distinct from the physical weapon record index. | `01:9007`, `01:9008`, `01:9009` |
| Normal weapon D | +$1A | 2 | Signed X speed, 256 subpixels plus the first random byte and the player motion contribution before the direction choice. | `01:9035`, `01:9043`, `01:904D`, `00:D9E8` |
| Normal weapon D | +$1C | 2 | Y speed starts at zero. The accelerated motion path updates it before integrating the position. | `01:904F`, `00:D960`, `00:D962`, `00:D9CA` |
| Normal weapon D | +$1E | 1 | Upward acceleration is 12 except on material $0D where it is 64. | `01:9054`, `01:9172`, `01:917E`, `00:D95B` |
| Normal weapon D | +$1F | 1 | The high byte of the initial acceleration word is zero, so the horizontal speed reduction is zero. | `01:9054`, `00:D965`, `00:D96A` |
| Normal weapon D | +$20 | 2 | Hit descriptor word $B6AE in data bank $06. Signed offsets zero and half extents seven. | `01:9056`, `01:9059` |
| Normal weapon D | +$29 | 2 | Signed X and Y collision probe offsets. The shot clears both for a center probe. | `01:9024`, `08:CB78`, `08:CB8B` |
| Normal weapon D | +$30 | 1 | Zero permits the ordinary receiver to consider this weapon. Independent of whether the shot is currently in the draw queue. | `01:9002`, `08:D7B6`, `08:DB23`, `08:DB93` |
| Normal weapon D | +$31 | 2 | Transfer task directory word $9D7A used by $08:C9B8 with bank $05. Only its control flow was inspected. | `01:905B`, `01:905E`, `01:9083` |
| Normal weapon D | +$37 | 1 | Random 6 through 21. Decrement only in flight substate six. A positive remainder permits the secondary effect on burst entry. | `01:906B`, `01:90D6`, `01:910F` |
| Normal weapon D | +$38 | 1 | Single reserved bit. Zero on the full-mask rejection. Cleared from shared occupancy only on final disposal. | `01:8FF3`, `01:900E`, `01:9127`, `01:9129` |
| Normal weapon D | +$3C | 1 | Even muzzle-pair offset determined by the player pose at activation. | `08:B78A`, `01:892B` |
| Player D=$09D8 | +$33 | 2 | The selected weapon uses even index four. Byte comparisons choose the gate and the debit path reads both bytes as a word. | `08:C452`, `08:B6F5`, `08:B88A`, `08:B904` |
| Player D=$09D8 | +$35 | 1 | Active count at absolute $0A0D. Incremented on slot activation and decremented at phase ten. | `08:B6EA`, `08:B735`, `01:9124` |
| Player D=$09D8 | +$59 | 1 | Pending request code. Four chooses the charged row in the admission helper. | `08:B837`, `08:B8CC`, `08:B797` |
| Player D=$09D8 | +$67 | 1 | Seven-shot admission limit for this selection. | `08:BF84`, `08:B6EC` |
| Player D=$09D8 | +$78 | 1 | Player repeat counter seeded to four, reloaded to two after generating a repeated press. | `08:94DA`, `08:C468`, `08:C46E` |
| Shared WRAM | $1F64 | 1 | Bits one through seven identify occupied bubble indices. A normal shot holds its bit through the entire burst. | `08:BFA9`, `01:8FEC`, `01:915E`, `01:9010`, `01:9129` |
| Shared WRAM | $0000 | 1 | The free-bit search leaves its result here. The shot copies it before the muzzle calculation reuses the scratch area. | `01:915B`, `01:9167`, `01:900B`, `01:8930` |
| Shared WRAM | $09D6 | 2 | Shared RNG seed. Launch takes three successive results for speed, duration and expansion. | `08:CB45`, `08:CB50`, `08:CB57`, `01:9037`, `01:9062`, `01:9071` |
| Vapor slot X | +$0A | 2 | Small effect code $31 and subtype zero. No backlink is installed. | `01:913B`, `01:913E`, `01:F192` |
| Receiver D | +$28 | 1 | Damage row index. Relative word offsets and weapon ID select the response byte. | `08:DAB2`, `08:DAB9`, `08:DABD`, `08:DAD4` |
| Weapon record X | +$33 | 4 | Contact coordinates written by the receiver helper immediately before the launch timer and mask. | `08:DB67`, `08:DB6D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | The ordinary pass snapshots the preceding position before dispatch. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | A negative activation byte dispatches without the ordinary coordinate snapshots. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Optionally draw a retained weapon and advance the restricted scan. |
| `80:F982` | `DB 8F 01` | encoded | `01:8FDB` | `80:F981` | The encoded long target is in bank $01 regardless of the $00 or $80 directory mirror. |
| `01:9005` | `55 91` | `01` | `01:9155` | `01:9004` | Returns a one-based index in Y and the corresponding single bit in scratch $0000. |
| `01:901F` | `2B 89 01` | encoded | `01:892B` | `01:901E` | The shared muzzle routine uses +$3C as a byte offset. It writes the integer position without initializing fractions. |
| `01:9038` | `42 CB 08` | encoded | `08:CB42` | `01:9037` | First RNG call returns with M16. Only its low byte is added to $0100 plus the travel contribution. |
| `01:9063` | `42 CB 08` | encoded | `08:CB42` | `01:9062` | Second random result supplies the duration nibble. |
| `01:9072` | `42 CB 08` | encoded | `08:CB42` | `01:9071` | Third random result supplies an index into 16 bytes of selector choices. |
| `01:9080` | `90 C6 08` | encoded | `08:C690` | `01:907F` | Begin on selector one independently of the random choice. |
| `01:9084` | `B8 C9 08` | encoded | `08:C9B8` | `01:9083` | Submit a pending pose change. The service saves and restores processor status. |
| `01:9088` | `59 D8 00` | encoded | `00:D859` | `01:9087` | Tail draw. Leaving the inner draw window alone does not free this weapon. |
| `01:908C` | `70 91` | `01` | `01:9170` | `01:908B` | Sample at the shot position before any movement on this update. |
| `01:9094` | `B8 C9 08` | encoded | `08:C9B8` | `01:9093` | Process pending pose data even if the substate just scheduled a burst. |
| `01:9098` | `59 D8 00` | encoded | `00:D859` | `01:9097` | Return via the inner draw service. |
| `01:90AA` | `90 C6 08` | encoded | `08:C690` | `01:90A9` | Restart selector one and return without motion. |
| `01:90B9` | `90 C6 08` | encoded | `08:C690` | `01:90B8` | When the bit is set, install the stored selector and change the substate to four. |
| `01:90BD` | `73 C6 08` | encoded | `08:C673` | `01:90BC` | Advance the pose even on the selector-change update. |
| `01:90C1` | `E3 D9 00` | encoded | `00:D9E3` | `01:90C0` | Apply horizontal motion only, including the transition update. The helper restores incoming status. |
| `01:90CE` | `73 C6 08` | encoded | `08:C673` | `01:90CD` | Advance the pose one more time before moving. |
| `01:90D2` | `57 D9 00` | encoded | `00:D957` | `01:90D1` | The velocity helper adds upward acceleration and applies both components. Counting starts on a later dispatch. |
| `01:90E1` | `57 D9 00` | encoded | `00:D957` | `01:90E0` | Movement still occurs on expiry. There is no separate pose step in this substate. |
| `01:90F1` | `B8 C9 08` | encoded | `08:C9B8` | `01:90F0` | This still runs on the frame scheduling cleanup. |
| `01:90F5` | `59 D8 00` | encoded | `00:D859` | `01:90F4` | Dispatch the burst substate and finish with drawing. |
| `01:9103` | `1E 85 00` | encoded | `00:851E` | `01:9102` | Issue command $41 once. |
| `01:910C` | `90 C6 08` | encoded | `08:C690` | `01:910B` | Install the burst selector without stepping it here. |
| `01:9114` | `30 91` | `01` | `01:9130` | `01:9113` | The secondary effect uses an independent pool and does not retain the shot. |
| `01:9120` | `73 C6 08` | encoded | `08:C673` | `01:911F` | Advance once more and return through the burst caller. |
| `01:912D` | `67 DB 00` | encoded | `00:DB67` | `01:912C` | The generic release clears words at +$00, +$02, +$0E and +$2C. No placement link is followed. |
| `01:9131` | `97 DA 00` | encoded | `00:DA97` | `01:9130` | Search 40 slots in ascending order from $1818 by $20. The allocator returns M8/X16 and Z set on success. |
| `01:9175` | `5C CB 08` | encoded | `08:CB5C` | `01:9174` | Read the current material before integrating movement. |
| `00:F7CD` | `77 F1 01` | encoded | `01:F177` | `00:F7CC` | This controller owns a different direct page from the incoming weapon. |
| `01:F1A4` | `90 C6 08` | encoded | `08:C690` | `01:F1A3` | Set the selector from the subtype and return through the pose service without movement. |
| `01:F1AC` | `5C DB 00` | encoded | `00:DB5C` | `01:F1AB` | Local release has no weapon occupancy side effects. |
| `01:F1B0` | `73 C6 08` | encoded | `08:C673` | `01:F1AF` | Advance the pose, then move using the same accelerated helper as the parent. |
| `01:F1B4` | `57 D9 00` | encoded | `00:D957` | `01:F1B3` | Advance and lift the effect. |
| `01:F1B8` | `59 D8 00` | encoded | `00:D859` | `01:F1B7` | No link back to the weapon is read or cleared. |
| `08:B886` | `26 B9` | `08` | `08:B926` | `08:B885` | Preserve the candidate in Y while resolving the attack code. |
| `08:CB5D` | `60 CB` | `08` | `08:CB60` | `08:CB5C` | The inner routine returns a byte material after restoring D and X. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Convert the probe to an index through the terrain service. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Search nine physical weapon records first. The return has M8/X16 and Z indicates availability. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | For a successful ordinary selection the candidate address returns in X and A holds the weapon ID. |
| `08:B721` | `E9 C4` | `08` | `08:C4E9` | `08:B720` | The helper saves X and restores the word index for later candidate writes. |
| `08:B72E` | `49 85 00` | encoded | `00:8549` | `08:B72D` | Commit an accepted weapon and store the muzzle offset. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | Call the local pose helper with X saved on the stack. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Trace how the common receiver can force an early burst. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | On successful overlap enter the damage table with X holding the weapon address. |
| `08:DAFA` | `1E 85 00` | encoded | `00:851E` | `08:DAF9` | Distinguish a surviving hit from depletion. |
| `08:DB0E` | `1E 85 00` | encoded | `00:851E` | `08:DB0D` | Distinguish a surviving hit from depletion. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Preserve the weapon slot while the contact helper writes scratch coordinates. |
| `08:DB9F` | `1E 85 00` | encoded | `00:851E` | `08:DB9E` | Apply the reflection response. |
| `80:F91D` | `81 F9` | `80` | `80:F981` | `80:D104` | Player weapon ID $08 selects a near bridge independently of event families. |
| `01:8FE0` | `EC 8F` | `01` | `01:8FEC` | `01:8FDD` | Offset zero starts the shot or schedules cleanup on a full mask. |
| `01:8FE2` | `8B 90` | `01` | `01:908B` | `01:8FDD` | Offset two handles flight. |
| `01:8FE4` | `E5 90` | `01` | `01:90E5` | `01:8FDD` | Offset four forces a burst. |
| `01:8FE6` | `E5 90` | `01` | `01:90E5` | `01:8FDD` | Offset six uses the identical forced-burst entry. |
| `01:8FE8` | `EB 90` | `01` | `01:90EB` | `01:8FDD` | Offset eight runs the burst substate. |
| `01:8FEA` | `24 91` | `01` | `01:9124` | `01:8FDD` | Offset ten releases the mask bit and frees the weapon. |
| `01:909B` | `A3 90` | `01` | `01:90A3` | `01:9090` | Flight offset zero restarts selector one. |
| `01:909D` | `AE 90` | `01` | `01:90AE` | `01:9090` | Offset two travels horizontally and watches for expansion. |
| `01:909F` | `C5 90` | `01` | `01:90C5` | `01:9090` | Offset four accelerates while the expansion pose progresses. |
| `01:90A1` | `D6 90` | `01` | `01:90D6` | `01:9090` | Offset six runs the final countdown with acceleration. |
| `01:90F8` | `FC 90` | `01` | `01:90FC` | `01:90ED` | Burst entry, command and optional secondary effect. |
| `01:90FA` | `17 91` | `01` | `01:9117` | `01:90ED` | Wait for the terminal pose and then schedule release. |
| `00:F6B5` | `CC F7` | `00` | `00:F7CC` | `00:D01C` | Small-effect ID $31 selects the vapor bridge. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Queue zero handles normal bubbles and vapor. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response offset zero reflects a normal bubble and writes weapon phase four. |
| `08:DB7B` | `A3 DB` | `08` | `08:DBA3` | `08:DADF` | Response offset two writes phase eight. No assertion that a Bubble Splash row selects this entry. |
| `01:892E` | `F6 B5` | `06` | `06:B5F6` | `01:892D` | Shared muzzle X offsets at even byte offsets. |
| `01:893A` | `F7 B5` | `06` | `06:B5F7` | `01:8939` | Signed muzzle Y offsets at the second byte of each pair. |
| `01:9057` | `AE B6` | `06` | `06:B6AE` | `01:9056` | Collision descriptor word installed at weapon +$20. |
| `01:905C` | `7A 9D` | `05` | `05:9D7A` | `01:905B` | Transfer directory word installed at +$31. Bank provided by the service. |
| `01:9079` | `B2 B6` | `06` | `06:B6B2` | `01:9078` | Sixteen flight selector bytes indexed by random nibble. |
| `01:9109` | `C2 B6` | `06` | `06:B6C2` | `01:9108` | Burst selector bytes indexed by the saved expansion selector. |
| `08:BF82` | `56 AF` | `06` | `06:AF56` | `08:BF81` | Player action caps indexed by halved selection. |
| `08:B765` | `DB AF` | `06` | `06:AFDB` | `08:B764` | Pose gate indexed by actor plus one. |
| `08:B868` | `22 AF` | `06` | `06:AF22` | `08:B867` | Provisional ID indexed by half the request code. |
| `08:B88D` | `28 AF` | `06` | `06:AF28` | `08:B88C` | Base debit words indexed by selection. |
| `08:B8D7` | `3E AF` | `06` | `06:AF3E` | `08:B8D6` | Charged surcharge words indexed by selection. |
| `08:B90D` | `61 AF` | `06` | `06:AF61` | `08:B90C` | Ordinary and charged actor rows, eleven bytes per row. |
| `08:DABA` | `A4 F3` | `06` | `06:F3A4` | `08:DAB9` | Relative damage row directory. |
| `08:DAD5` | `A4 F3` | `06` | `06:F3A4` | `08:DAD4` | Row displacement plus weapon column. |
| `08:DB03` | `A4 F3` | `06` | `06:F3A4` | `08:DB02` | Subtract damage at this row and column. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Scan the active player weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8. These $40-byte records are separate from stage placements.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Each iteration selects byte widths before testing the active byte.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; The ordinary pass snapshots the preceding position before dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A changed $1F25 can switch to the alternate loop before the next record.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; The end at $1318 is exclusive. Nine slots are scanned.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Use the restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; A zero activation byte skips the slot.
80:D0CE   8   8   BPL $80:D0D5      ; A positive activation byte bypasses the controller.
80:D0D0   8   8   JSR $D0FA         ; A negative activation byte dispatches without the ordinary coordinate snapshots.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Optionally draw a retained weapon and advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; For a positive activation byte only previous visibility bit 7 enables drawing.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; A cleared gate returns to the ordinary advance.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; The alternate loop covers the same nine pages.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Resolve the weapon-local ID through the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20          ; Save integer X and Y to +$22 and +$24 on the normal path.
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
80:D0FA  16   8   SEP #$20          ; The normal path arrives with M16 and the alternate path already has M8. Both have byte indices.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear bit 7 of visibility before running the controller.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Double ID $08 once. The near word at $F90D + $10 selects $F981 in the executing program bank.
```

### 80:F981

Call the normal Bubble Splash routine and return to the weapon loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F981   8   8   JSL $018FDB       ; The encoded long target is in bank $01 regardless of the $00 or $80 directory mirror.
80:F985   8   8   RTS               ; The handler and its tail services return long here. RTS then uses the near caller stack.
```

### 01:8FDB

Select the shot routine by even phase offset.

```asm
; Source    M   X   Instruction       Interpretation
01:8FDB   8   8   LDX $01           ; M8/X8 from the weapon pass. No local bounds check on +$01.
01:8FDD   8   8   JMP ($8FE0,X)     ; The primary directory contains six word entries, including a shared destination for two phases.
```

### 01:8FEC

Reject an exact full normal-shot mask.

```asm
; Source    M   X   Instruction       Interpretation
01:8FEC   8   8   LDA $1F64
01:8FEF   8   8   CMP #$FE          ; Compare the entire byte to $FE. Bits one through seven are used for bubbles. The search itself skips bit zero.
01:8FF1   8   8   BNE $01:8FFA
01:8FF3   8   8   STZ $38           ; Clear this shot mask so a later cleanup cannot free another bubble.
01:8FF5   8   8   LDA #$0A
01:8FF7   8   8   STA $01           ; Set phase ten and return. No movement, random draw or immediate slot release.
01:8FF9   8   8   RTL
```

### 01:8FFA

Claim the lowest unused bubble index and compute the shot origin.

```asm
; Source    M   X   Instruction       Interpretation
01:8FFA   8   8   LDA #$02
01:8FFC   8   8   STA $01           ; Select phase two, leaving the already cleared substate for the next update.
01:8FFE   8   8   LDA #$FF
01:9000   8   8   STA $10
01:9002   8   8   STZ $30           ; Clear the weapon collision gate.
01:9004   8   8   JSR $9155         ; Returns a one-based index in Y and the corresponding single bit in scratch $0000.
01:9007   8   8   TYA
01:9008   8   8   ASL A
01:9009   8   8   STA $18           ; Store twice the one-based index. This value can be 2 through 14 in the ordinary case.
01:900B   8   8   LDA $0000
01:900E   8   8   STA $38           ; Keep a local mask for cleanup before the muzzle helper reuses scratch.
01:9010   8   8   TSB $1F64         ; Claim the selected bit while retaining the other active indices.
01:9013   8   8   STZ $12           ; Choose queue offset zero.
01:9015   8   8   LDA $09E9
01:9018   8   8   AND #$70
01:901A   8   8   ORA #$06
01:901C   8   8   STA $11           ; Retain player attribute bits $70 and set $06. Bit $40 supplies the sign convention for X.
01:901E   8   8   JSL $01892B       ; The shared muzzle routine uses +$3C as a byte offset. It writes the integer position without initializing fractions.
```

### 01:9022

Compute signed velocity and consume three random draws in order.

```asm
; Source    M   X   Instruction       Interpretation
01:9022   8   8   REP #$20
01:9024  16   8   STZ $29           ; Clear the word at +$29.
01:9026  16   8   LDA $09FA
01:9029  16   8   SEC
01:902A  16   8   SBC $09DD         ; Use the wrapped word difference between the prior player X at $09FA and current X at $09DD. Negate negative results.
01:902D  16   8   BPL $01:9033
01:902F  16   8   EOR #$FFFF
01:9032  16   8   INC A
01:9033  16   8   XBA               ; Swap the bytes of the absolute difference before logical division by two. For travel below 256 pixels this contributes 128 subpixels of speed per pixel.
01:9034  16   8   LSR A
01:9035  16   8   STA $1A
01:9037  16   8   JSL $08CB42       ; First RNG call returns with M16. Only its low byte is added to $0100 plus the travel contribution.
01:903B  16   8   AND #$00FF
01:903E  16   8   CLC
01:903F  16   8   ADC #$0100
01:9042  16   8   CLC
01:9043  16   8   ADC $1A
01:9045  16   8   BIT $10           ; The word BIT tests bit 6 of +$11 via V. Negate if that bit is clear.
01:9047  16   8   BVS $01:904D
01:9049  16   8   EOR #$FFFF
01:904C  16   8   INC A
01:904D  16   8   STA $1A           ; Save signed 8.8 X speed. Y speed begins at zero.
01:904F  16   8   STZ $1C
01:9051  16   8   LDA #$000C
01:9054  16   8   STA $1E           ; Word $000C gives upward acceleration 12 and horizontal reduction zero.
01:9056  16   8   LDA #$B6AE
01:9059  16   8   STA $20           ; Use the four-byte centered descriptor at DB:$B6AE, half extents seven by seven.
01:905B  16   8   LDA #$9D7A
01:905E  16   8   STA $31           ; Set the transfer directory word used by $08:C9B8. The consumer supplies bank $05.
01:9060  16   8   SEP #$20
01:9062   8   8   JSL $08CB42       ; Second random result supplies the duration nibble.
01:9066   8   8   AND #$0F
01:9068   8   8   CLC
01:9069   8   8   ADC #$06
01:906B   8   8   STA $37           ; Store a countdown from 6 through 21, consumed only in the final flight substate.
01:906D   8   8   LDA #$44
01:906F   8   8   STA $16           ; Selector family $44.
01:9071   8   8   JSL $08CB42       ; Third random result supplies an index into 16 bytes of selector choices.
01:9075   8   8   AND #$0F
01:9077   8   8   TAX
01:9078   8   8   LDA $B6B2,X       ; Values two through eight appear twice each. Nine and ten occur once each.
01:907B   8   8   STA $0B           ; Keep the selected expansion code for both expansion and burst.
01:907D   8   8   LDA #$01
01:907F   8   8   JSL $08C690       ; Begin on selector one independently of the random choice.
01:9083   8   8   JSL $08C9B8       ; Submit a pending pose change. The service saves and restores processor status.
01:9087   8   8   JML $00D859       ; Tail draw. Leaving the inner draw window alone does not free this weapon.
```

### 01:908B

Run a single flight substate after selecting acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:908B   8   8   JSR $9170         ; Sample at the shot position before any movement on this update.
01:908E   8   8   LDX $02
01:9090   8   8   JSR ($909B,X)     ; Use +$02 directly as a byte offset. Changes inside the called substate apply at the next dispatch.
01:9093   8   8   JSL $08C9B8       ; Process pending pose data even if the substate just scheduled a burst.
01:9097   8   8   JML $00D859       ; Return via the inner draw service.
```

### 01:90A3

Restart the initial pose on the first flight update.

```asm
; Source    M   X   Instruction       Interpretation
01:90A3   8   8   LDA #$02
01:90A5   8   8   STA $02           ; Select substate two.
01:90A7   8   8   LDA #$01
01:90A9   8   8   JSL $08C690       ; Restart selector one and return without motion.
01:90AD   8   8   RTS
```

### 01:90AE

Advance horizontally until the first end marker.

```asm
; Source    M   X   Instruction       Interpretation
01:90AE   8   8   LDA $0F
01:90B0   8   8   BPL $01:90BC      ; Bit 7 clear skips the selector change.
01:90B2   8   8   LDA #$04
01:90B4   8   8   STA $02
01:90B6   8   8   LDA $0B
01:90B8   8   8   JSL $08C690       ; When the bit is set, install the stored selector and change the substate to four.
01:90BC   8   8   JSL $08C673       ; Advance the pose even on the selector-change update.
01:90C0   8   8   JSL $00D9E3       ; Apply horizontal motion only, including the transition update. The helper restores incoming status.
01:90C4   8   8   RTS
```

### 01:90C5

Run the expanding phase with accelerated motion.

```asm
; Source    M   X   Instruction       Interpretation
01:90C5   8   8   LDA $0F
01:90C7   8   8   BPL $01:90CD      ; A set frame bit 7 selects substate six.
01:90C9   8   8   LDA #$06
01:90CB   8   8   STA $02
01:90CD   8   8   JSL $08C673       ; Advance the pose one more time before moving.
01:90D1   8   8   JSL $00D957       ; The velocity helper adds upward acceleration and applies both components. Counting starts on a later dispatch.
01:90D5   8   8   RTS
```

### 01:90D6

Count the final accelerated updates.

```asm
; Source    M   X   Instruction       Interpretation
01:90D6   8   8   DEC $37           ; Predecrement one byte. Initialization excludes zero.
01:90D8   8   8   BNE $01:90E0
01:90DA   8   8   LDA #$08
01:90DC   8   8   STA $01           ; At zero set phase eight, substate zero. The burst initializer runs on the next weapon update.
01:90DE   8   8   STZ $02
01:90E0   8   8   JSL $00D957       ; Movement still occurs on expiry. There is no separate pose step in this substate.
01:90E4   8   8   RTS
```

### 01:90E5

Translate either forced phase into an immediate burst.

```asm
; Source    M   X   Instruction       Interpretation
01:90E5   8   8   LDA #$08
01:90E7   8   8   STA $01           ; Both four and six set eight.
01:90E9   8   8   STZ $02           ; Clear the substate and fall through immediately. The remaining countdown is untouched.
```

### 01:90EB

Dispatch the burst substate and finish with drawing.

```asm
; Source    M   X   Instruction       Interpretation
01:90EB   8   8   LDX $02
01:90ED   8   8   JSR ($90F8,X)     ; Two near entries select burst setup or its completion test.
01:90F0   8   8   JSL $08C9B8       ; This still runs on the frame scheduling cleanup.
01:90F4   8   8   JML $00D859
```

### 01:90FC

Start the burst and optionally request vapor.

```asm
; Source    M   X   Instruction       Interpretation
01:90FC   8   8   LDA #$02
01:90FE   8   8   STA $02           ; Set substate two before making the one-time requests.
01:9100   8   8   LDA #$41
01:9102   8   8   JSL $00851E       ; Issue command $41 once.
01:9106   8   8   LDX $0B
01:9108   8   8   LDA $B6C2,X       ; For expansion selectors 2..10 the burst table repeats 13, 11, 12 in decimal.
01:910B   8   8   JSL $08C690       ; Install the burst selector without stepping it here.
01:910F   8   8   LDA $37
01:9111   8   8   BEQ $01:9116      ; An expired timer suppresses the vapor request. A forced burst with a positive countdown attempts one allocation.
01:9113   8   8   JSR $9130         ; The secondary effect uses an independent pool and does not retain the shot.
01:9116   8   8   RTS
```

### 01:9117

Wait for the burst end marker.

```asm
; Source    M   X   Instruction       Interpretation
01:9117   8   8   LDA $0F
01:9119   8   8   BPL $01:911F      ; Check bit 7 before advancing the pose.
01:911B   8   8   LDA #$0A
01:911D   8   8   STA $01           ; Set phase ten. The shot still owns its mask bit during this update.
01:911F   8   8   JSL $08C673       ; Advance once more and return through the burst caller.
01:9123   8   8   RTS
```

### 01:9124

Release the bubble bit and the weapon record.

```asm
; Source    M   X   Instruction       Interpretation
01:9124   8   8   DEC $0A0D         ; Decrement the player weapon count, including the deferred full-mask case.
01:9127   8   8   LDA $38
01:9129   8   8   TRB $1F64         ; Clear only the bit in +$38. A zero mask leaves shared occupancy unchanged.
01:912C   8   8   JML $00DB67       ; The generic release clears words at +$00, +$02, +$0E and +$2C. No placement link is followed.
```

### 01:9130

Attempt to allocate a small vapor slot.

```asm
; Source    M   X   Instruction       Interpretation
01:9130   8   8   JSL $00DA97       ; Search 40 slots in ascending order from $1818 by $20. The allocator returns M8/X16 and Z set on success.
```

### 01:9134

Configure an independent small effect on success.

```asm
; Source    M   X   Instruction       Interpretation
01:9134   8  16   BNE $01:9152      ; Failure goes directly to SEP. There is no random draw, retry or change to the parent burst.
01:9136   8  16   INC $0000,X
01:9139   8  16   LDA #$31
01:913B   8  16   STA $000A,X       ; Set small ID $31 and clear its subtype.
01:913E   8  16   STZ $000B,X
01:9141   8  16   LDA $11
01:9143   8  16   STA $0011,X       ; Copy the parent attribute byte.
01:9146   8  16   REP #$21
01:9148  16  16   LDA $08
01:914A  16  16   STA $0008,X       ; Copy integer Y and then X. Leave the previous fraction bytes in that slot.
01:914D  16  16   LDA $05
01:914F  16  16   STA $0005,X
01:9152  16  16   SEP #$30          ; Success reaches SEP with M16/X16, failure with M8/X16. Both return M8/X8.
01:9154   8   8   RTS
```

### 01:9155

Find the first unused bit above bit zero.

```asm
; Source    M   X   Instruction       Interpretation
01:9155   8   8   PHX
01:9156   8   8   PHP
01:9157   8   8   SEP #$30
01:9159   8   8   LDA #$02
01:915B   8   8   STA $0000         ; Begin at mask $02.
01:915E   8   8   LDA $1F64
01:9161   8   8   LSR A             ; Discard bit zero once.
01:9162   8   8   LDY #$01
01:9164   8   8   LSR A             ; Shift each candidate bit into carry.
01:9165   8   8   BCC $01:916D      ; Carry clear retains the first free bit. Otherwise double the scratch mask and increment the index.
01:9167   8   8   ASL $0000
01:916A   8   8   INY
01:916B   8   8   BRA $01:9164      ; No independent upper bound inside the loop. Normal full-mask rejection occurs in the caller.
```

### 01:916D

Restore processor status after the bit search.

```asm
; Source    M   X   Instruction       Interpretation
01:916D   8   8   PLP               ; PLP restores the entry widths without changing Y.
```

### 01:916E

Restore saved X and return the index in Y.

```asm
; Source    M   X   Instruction       Interpretation
01:916E   8   8   PLX               ; The normal shot caller uses M8/X8.
01:916F   8   8   RTS
```

### 01:9170

Select per-update acceleration by collision material.

```asm
; Source    M   X   Instruction       Interpretation
01:9170   8   8   LDA #$0C
01:9172   8   8   STA $1E           ; Default to 12 subpixels per update squared.
01:9174   8   8   JSL $08CB5C       ; Read the current material before integrating movement.
01:9178   8   8   CMP #$0D
01:917A   8   8   BNE $01:9180      ; Only material $0D replaces the default.
01:917C   8   8   LDA #$40
01:917E   8   8   STA $1E           ; Use 64 in that case. The high byte at +$1F is unchanged.
01:9180   8   8   RTS
```

### 01:892B

Compute the launch coordinates from the muzzle pair.

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C           ; The weapon slot supplies a byte offset in +$3C for the shared table in DB=$06.
01:892D   8   8   LDA $B5F6,X
01:8930   8   8   STA $0000         ; Zero-extend the horizontal magnitude in scratch.
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944      ; Sign-extend the second byte, a vertical displacement.
01:8941   8   8   DEC $0003
01:8944   8   8   REP #$20
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10           ; The sign decision uses bit 6 of +$11 in a word BIT instruction.
01:894B  16   8   BVS $01:8951
01:894D  16   8   EOR #$FFFF
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD
01:8955  16   8   STA $05           ; Write only the integer X. The fractional bytes belong to this weapon slot.
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002
01:895E  16   8   STA $08           ; Add the signed Y offset to the player and restore M8 with X8 unchanged.
01:8960  16   8   SEP #$20
01:8962   8   8   RTL
```

### 00:D957

Accelerate before advancing both coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C           ; Add unsigned +$1E to the word velocity at +$1C.
00:D962  16   8   STA $1C
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A           ; The two complement operations compute +$1A minus the byte at +$1F. Here that byte is zero.
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A
00:D972  16   8   BRA $00:D9B0      ; Continue directly into the shared two-axis integration path without another PHP.
```

### 00:D9B0

Update 24-bit positions using signed 8.8 speeds.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add signed X velocity to the fraction and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Add the sign extension and carry to the high byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract Y velocity. Positive acceleration produces upward movement.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate the borrow and velocity sign to the high byte.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore the status saved at $00:D957.
```

### 00:D9E2

Return with caller status.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The normal bubble paths enter and return M8/X8.
```

### 00:DB67

Clear the generic weapon record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Word clears cover +$00..+$03, +$0E..+$0F and +$2C..+$2D.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Return M8. The next weapon loop iteration resets the index width.
00:DB73   8   8   RTL
```

### 00:D018

Confirm the independent effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; D points at a $20-byte slot in the $1818 pool. The normal pass set M8/X8 at $00:D00E.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Double ID $31 to reach the word at $00:F6B5.
```

### 00:F7CC

Call the vapor controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F7CC   8   8   JSL $01F177       ; This controller owns a different direct page from the incoming weapon.
00:F7D0   8   8   RTS
```

### 01:F177

Initialize the vapor requested by a premature burst.

```asm
; Source    M   X   Instruction       Interpretation
01:F177   8   8   LDA $01
01:F179   8   8   BNE $01:F1A7      ; A nonzero phase moves to the active test.
01:F17B   8   8   INC $01           ; Increment the phase and clear the copied slot metadata at +$18.
01:F17D   8   8   STZ $18
01:F17F   8   8   LDA $11
01:F181   8   8   AND #$70
01:F183   8   8   ORA #$04
01:F185   8   8   STA $11           ; Keep inherited attribute bits $70 and set bit 2.
01:F187   8   8   STZ $12
01:F189   8   8   REP #$20
01:F18B  16   8   STZ $1A           ; Zero both speeds.
01:F18D  16   8   STZ $1C
01:F18F  16   8   LDA #$0010
01:F192  16   8   LDX $0B
01:F194  16   8   BEQ $01:F199      ; The bubble passes subtype zero, so use $0010 upward acceleration. The nonzero variant would use $0008.
01:F196  16   8   LDA #$0008
01:F199  16   8   STA $1E
01:F19B  16   8   SEP #$20
01:F19D   8   8   LDA #$17
01:F19F   8   8   STA $16
01:F1A1   8   8   LDA $0B
01:F1A3   8   8   JML $08C690       ; Set the selector from the subtype and return through the pose service without movement.
```

### 01:F1A7

Release the vapor on the terminal frame.

```asm
; Source    M   X   Instruction       Interpretation
01:F1A7   8   8   LDA $0F
01:F1A9   8   8   BPL $01:F1AF      ; When bit 7 of +$0F is clear the effect advances. A set bit instead clears this small slot.
01:F1AB   8   8   JML $00DB5C       ; Local release has no weapon occupancy side effects.
```

### 01:F1AF

Advance and lift the effect.

```asm
; Source    M   X   Instruction       Interpretation
01:F1AF   8   8   JSL $08C673       ; Advance the pose, then move using the same accelerated helper as the parent.
01:F1B3   8   8   JSL $00D957
01:F1B7   8   8   JML $00D859       ; No link back to the weapon is read or cleared.
```

### 00:DB02

Choose a free weapon record before consuming energy.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Scan $10D8 through $12D8 by $40.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; A zero leading word qualifies. Success returns Z set with X16 still pointing at the record.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Failure sets A=1 with Z clear and X16 at the end of the nine records.
00:DB1B   8  16   RTL
```

### 00:DAFF

Report a successful header search.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z without narrowing the index registers.
00:DB01   8  16   RTL
```

### 08:B837

Pass ordinary weapon selection $04 through the shared eligibility checks.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Zero and one request codes bypass the extra test.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856      ; The Bubble Splash selection can continue even for another nonzero request code.
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856
08:B853   8  16   LDA #$00          ; Return zero for the rejected path.
08:B855   8  16   RTS
```

### 08:B856

Preserve the candidate in Y while resolving the attack code.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Selection four bypasses the separate selection-two restriction.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; X is a 16-bit candidate slot from the allocator.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; First write a provisional ID. Nonzero special-weapon selections replace it after the energy checks.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear the candidate queue offset by Y.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Selection $04 takes the shared word-debit path.
08:B885   8  16   JMP $B926
```

### 08:B888

Apply base cost and require a nonzero whole energy count.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Load the word selection index. Ordinary Bubble Splash uses $0004.
08:B88C  16  16   LDA $AF28,X       ; The base word at $06:AF2C is 32 in units of 1/256.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002         ; Both low equipment bits in mask $05 are required for half base cost.
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; The whole-count mask is $3F00. A fractional remainder alone cannot admit a new shot.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; Selection four bypasses the separate selector-$12 threshold.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D      ; Return through SEP retaining the failure flag.
```

### 08:B902

Translate the energy-approved player selection to a weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Selection $04 becomes ordinal two. An extra 11 is added for the charged row.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; DB=$06. Row zero reads $06:AF63 and returns $08. The charged row reads $06:AF6E and returns $11, dispatched elsewhere.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; An ordinary $08 goes to the candidate write. The special result $20 instead counts an action here without taking this candidate.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Install the selected ID in the weapon record.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Write ID $08 to candidate +$0A for a normal Bubble Splash shot.
08:B926   8  16   STZ $0012,X       ; This scratch clear still indexes by the table ordinal in X. For normal selection four it addresses $0014.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore the candidate address from Y. The nonzero address sets Z clear.
08:B92D   8  16   SEP #$20          ; The shared SEP also accepts early M16 exits. It leaves Z unchanged.
08:B92F   8  16   RTS
```

### 08:CB5C

Read the shot collision material.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; The inner routine returns a byte material after restoring D and X.
08:CB5F   8   8   RTL
```

### 08:CB60

Read the original slot as an indexed base under D zero.

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8   8   PHD
08:CB61   8   8   PHX
08:CB62   8   8   PHP
08:CB63   8   8   REP #$30          ; Save caller status before widening. The object direct page becomes the 16-bit index in X.
08:CB65  16  16   TDC
08:CB66  16  16   TAX
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD
08:CB6B  16  16   SEP #$20
08:CB6D   8  16   BRA $08:CB76      ; Use the ordinary collision path.
```

### 08:CB76

Calculate the material probe position and read its classification.

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; Add the signed X probe offset to the shot integer coordinate.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Add the signed Y offset. This shot initialized both offsets to zero.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Convert the probe to an index through the terrain service.
08:CBB5  16  16   LDA $7E2800,X     ; Take the map word as a lookup offset.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Read the selected entry via the runtime pointer assembled from $09C2 and $09C4.
08:CBC6  16  16   AND #$00FF
08:CBC9  16  16   PLP               ; Restore saved status. On this path the caller has byte widths.
```

### 08:CB42

Update the random state once per draw.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Read the seed word. The low byte of the swapped triple becomes the new high byte.
08:CB48  16   8   ASL A
08:CB49  16   8   CLC
08:CB4A  16   8   ADC $09D6
08:CB4D  16   8   XBA
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7
08:CB53   8   8   CLC
08:CB54   8   8   ADC $09D6         ; Add that byte to the old low byte for the new low byte.
08:CB57   8   8   STA $09D6
08:CB5A   8   8   PLP               ; Restore caller widths. The first launch draw has M16 and the following two have M8.
```

### 08:CB5B

Return the RNG result to the launch code.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; RTL is width independent. Only the low byte is used at all three call sites.
```

### 08:B8BA

Commit the base debit and choose the charged row only for request four.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002         ; Subtract the base cost and clamp at zero on a negative result.
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Set the high status bits and store the result. For selection $04 the resource word is $1FBC.
08:B8C9  16  16   STZ $0004         ; Default to the ordinary weapon-table row.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only a request code of four uses the extra debit and second row. This is separate from the selection value of four.
08:B8D6  16  16   LDA $AF3E,X       ; Selection $04 reads a zero extra charge from $06:AF42.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; The alternative row begins 11 bytes beyond the first.
```

### 08:CBCA

Restore shot index and direct page after the material lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8   8   PLX               ; On the bubble path PLP restored byte indices before PLX.
08:CBCB   8   8   PLD
08:CBCC   8   8   RTS
```

### 08:94D8

Seed the player repeat countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:94D8   8   8   LDA #$04          ; Initial count four is independent of each shot lifetime.
08:94DA   8   8   STA $78
```

### 08:C452

Generate repeated presses while holding the normal attack.

```asm
; Source    M   X   Instruction       Interpretation
08:C452   8   8   LDA $33
08:C454   8   8   CMP #$04
08:C456   8   8   BNE $08:C474      ; Only weapon selection four uses this counter.
08:C458   8   8   LDA #$40
08:C45A   8   8   BIT $37
08:C45C   8   8   BEQ $08:C474      ; The held mask must include $40. A release preserves the remaining count.
08:C45E   8   8   LDA $7D
08:C460   8   8   BNE $08:C474      ; A nonzero +$7D gate pauses the countdown.
08:C462   8   8   LDA $5B
08:C464   8   8   CMP #$01
08:C466   8   8   BEQ $08:C474      ; Player +$5B equal to one also pauses it.
08:C468   8   8   DEC $78
08:C46A   8   8   BNE $08:C474      ; A positive remainder generates no new press.
08:C46C   8   8   LDA #$02
08:C46E   8   8   STA $78           ; Reload two on the zero tick.
08:C470   8   8   LDA #$40
08:C472   8   8   TSB $3B           ; OR $40 into the pressed-input byte. Admission can still reject that request.
08:C474   8   8   RTS
```

### 08:B6E2

Reject a request before physical allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E2   8   8   SEP #$10          ; Narrow X and clear the pending request. The energy service has not run here.
08:B6E4   8   8   STZ $59
08:B6E6   8   8   RTS
```

### 08:B6E7

Distinguish player admission, physical slot capacity and bubble occupancy.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000         ; Save the supplied pose offset for a possible muzzle setup.
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject when the active action count reaches the selected limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; A pending $1F1E also blocks admission.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711
08:B6F9   8   8   LDA $A5
08:B6FB   8   8   BIT #$04
08:B6FD   8   8   BNE $08:B6E2      ; Special weapons require player +$A5 bit 2 clear.
08:B6FF   8   8   LDA $33
08:B701   8   8   CMP #$02
08:B703   8   8   BEQ $08:B711
08:B705   8   8   CMP #$06
08:B707   8   8   BEQ $08:B711
08:B709   8   8   CMP #$0C
08:B70B   8   8   BEQ $08:B711
08:B70D   8   8   LDA $7D
08:B70F   8   8   BNE $08:B6E2      ; For selection four also require +$7D zero.
08:B711   8   8   JSL $00DB02       ; Search nine physical weapon records first. The return has M8/X16 and Z indicates availability.
```

### 08:B715

Commit an accepted weapon and store the muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; A full pool skips the energy check.
08:B717   8  16   JSR $B837         ; For a successful ordinary selection the candidate address returns in X and A holds the weapon ID.
08:B71A   8  16   BEQ $08:B795
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Publish ID plus one, nine for the normal shot.
08:B720   8  16   JSR $C4E9         ; The helper saves X and restores the word index for later candidate writes.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; Nonzero +$3D skips slot activation even after the earlier energy debit.
08:B735   8  16   INC $35           ; Increment the player count and then mark the selected weapon record active.
08:B737   8  16   INC $0000,X
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000        ; Word Y is zero for selection four.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; The normal shot starts with argument zero, later replaced by a random expansion code.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y       ; Read the pose gate at $06:AFDB plus actor ID plus one. The normal shot entry is one.
08:B767   8  16   BEQ $08:B795
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A         ; Call the local pose helper with X saved on the stack.
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Store the doubled muzzle offset into the shot. The launch helper reads this byte as a byte offset into coordinate pairs.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10          ; Every branch here restores X8 and clears the pending request.
08:B797   8   8   STZ $59
08:B799   8   8   RTS
```

### 00:D9E3

Integrate horizontal motion while the shot is expanding.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add the velocity to the low position word.
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; For negative velocity extend with $FF. Positive speed propagates carry only.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP               ; Restore the caller status.
```

### 00:D9F9

Return from the positive X path.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; The shot calls this with byte registers.
```

### 00:D9FA

Sign-extend a negative X velocity.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06           ; Add $FF and the saved carry into the high coordinate byte.
00:D9FC   8   8   ADC #$FF
00:D9FE   8   8   STA $06
00:DA00   8   8   PLP
```

### 00:DA01

Return from the negative X path.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Both paths restore caller flags before RTL.
```

### 00:D859

Test the draw window without terminating the shot.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; The unsigned X difference plus 32 must be below 320.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; The Y difference plus 16 must be below 256.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility only. The weapon still runs and retains its mask.
00:D87D   8   8   RTL
```

### 00:D87E

Publish in-window visibility and select the draw queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; The accepted record receives $81 before queue capacity is known.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use the byte queue offset. The normal shot chose zero.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Select by even byte offset.
```

### 00:D8B0

Append a slot address to the first queue if space remains.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; A count at or above 32 suppresses the append without changing the previously set visibility.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; The queue holds direct-page words. Both paths return M8/X8.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9
00:D8C4   8   8   RTL
```

### 08:BF7D

Cache the per-selection admission limit.

```asm
; Source    M   X   Instruction       Interpretation
08:BF7D   8   8   LDA $33
08:BF7F   8   8   LSR A
08:BF80   8   8   TAX
08:BF81   8   8   LDA $AF56,X       ; Read index two for selection four. $06:AF58 supplies a limit of seven.
08:BF84   8   8   STA $67           ; Write the player action allowance before the later admission checks.
```

### 08:BFA9

Clear occupancy at the end of selection setup.

```asm
; Source    M   X   Instruction       Interpretation
08:BFA9   8   8   STZ $1F64         ; The shared scratch mask is reset here independently of any later individual shot release.
08:BFAC   8   8   RTS
```

### 08:D79A

Trace how the common receiver can force an early burst.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; D now identifies the receiver. The weapon record is addressed through X.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Require remaining low-seven-bit HP, receiver +$30 clear and receiver +$0E nonzero.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0
08:D7AC   8  16   LDX #$10D8
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X       ; Only occupied weapon records proceed.
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; A nonzero weapon +$30 skips the overlap call. This loop does not test the flight phase.
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; On successful overlap enter the damage table with X holding the weapon address.
```

### 08:D7C4

Advance the receiver search or return no hit.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; The end at $1318 is exclusive.
08:D7D0  16  16   SEP #$30          ; An early receiver gate can also reach this SEP directly. Both paths return byte widths.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:DA9B

Resolve the receiver row and normal bubble column.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Remember the colliding weapon slot. The low byte of its ID selects the damage column.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2      ; ID $08 skips the ID $07 backlink write. This preserves the local bubble mask at +$38.
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read a word displacement relative to $06:F3A4 at twice receiver +$28. Then add the weapon column.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Publish the weapon ID in $1F2F.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Column $08 gives $80 on receiver row zero and two on row one. These exercise different phase writes.
08:DAD7   8  16   BPL $08:DAE7      ; A nonnegative table value selects ordinary damage.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Use a negative entry with the high bit stripped as an even response offset. For $80 this is zero.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAE7

Distinguish a surviving hit from depletion.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC      ; A zero result changes scratch. Normal ID $08 skips the special handling for $19 and $1A.
08:DAE9   8  16   STZ $0004
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the unsigned damage byte from the masked receiver HP.
08:DB05   8  16   BMI $08:DB28      ; Zero or negative branches to depletion.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; A surviving ordinary hit sets weapon phase eight and clears both substate bytes.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; ID $08 is not exempt. Increment its +$30 collision gate before the next pass.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Write forced phase six on a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; The weapon will reset its burst substate at $01:90E5. This path bypasses the increment at $08:DB23.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the transient hit bit in the receiver HP.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; Use relative X instead of velocity when weapon horizontal speed is zero.
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54
```

### 08:DB4B

Resolve side from relative X for a stationary weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X       ; Compare the current weapon and receiver positions.
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54
08:DB52   8  16   BRA $08:DB44
```

### 08:DB54

Return the receiver response and store contact coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Preserve the weapon slot while the contact helper writes scratch coordinates.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Write the two contact words to weapon +$33 and +$35. The separate timer and mask remain intact.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Restore byte widths before popping the result flags and value.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA
08:DB78   8   8   RTL
```

### 08:DB7D

Apply the reflection response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Write weapon phase four and clear its substate.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; For ID $08 disable further ordinary hits by incrementing +$30.
08:DB96   8  16   STZ $0004
08:DB99   8  16   INC $0005         ; Set a distinct response flag before issuing the command.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:DBA3

Alternative negative response.

```asm
; Source    M   X   Instruction       Interpretation
08:DBA3   8  16   LDX $0000         ; The second indirect entry writes eight without updating +$30 here.
08:DBA6   8  16   LDA #$08
08:DBA8   8  16   STA $0001,X
08:DBAB   8  16   RTS
```

## Sources

- `docs/parity/x2-bubble-splash/README.md`
- `XSharp/Engine/NativeBubbleSplash.cs`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/Entities/Weapons/X2BubbleSplashWeapon.cs`
- `docs/parity/native-code/x2/x2-bubble-splash-orbit.md`
- `XSharp.Tests/BubbleSplashTests.cs`
- `XSharp/Engine/Players/X2BubbleProgram.cs`

## Open questions

- The player path selected here uses $04 and the normal row at $06:AF63. The separate charged row at $06:AF6E yields $11. ID $08 has no stage-placement family. Only the uncharged shot is followed through its full local dispatch. HunterBaseStudio also has the Bubble Splash research notes. Their presence alone does not establish runtime support.
- XSharp BubbleSlot builds occupancy from active weapon entities and rejects a full set before SpawnBubble. The ROM has an independent player count limit and a second deferred $FE rejection in $01:8FEC after the weapon slot exists. A normally synchronized count should reject an eighth shot sooner. No actual desynchronization was demonstrated.
- For ordinary travel the launch formula agrees with X2BubbleProgram.LaunchSpeed. For a hypothetical 256-pixel delta, right-facing and random byte zero, XBA followed by logical shift produces raw speed 256, while the host integer expression yields 33024 before conversion. The ROM word can also wrap for very large permitted inputs to the arithmetic. Actual firing during a discontinuity of that size is unverified.
- X2BubbleSplashWeapon.Fly preserves horizontal motion on the expansion transition and final motion on timeout. Sync sets damage to zero in Pop, Burst and Dispose. The ordinary ROM receiver increments the collision gate on reflection or surviving damage. Lethal and natural transitions do not perform that increment in the inspected paths. A second overlapping receiver before disposal is a useful trace case. The gate difference alone does not establish a second hit.
- XSharp OnHit and Reflect call Burst directly. The ROM receiver sets a phase and the weapon dispatcher performs the actual burst. BubbleSplashTests checks selectors and the early vapor branch. The existing project smoke description exercises forced impacts, while the precise update order for an unforced enemy hit, repeat admission and burst timing still needs gameplay evidence. No emulator or build was run.
