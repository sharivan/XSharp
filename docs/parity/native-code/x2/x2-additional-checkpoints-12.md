# X2 — Stage 12 transport pads and rematch checkpoints

Static review of X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage $0C has ten records at $06:ABC8 through $06:ACDF. The default 12.xlevel contains only checkpoint zero and no alternate checkpoint list. All nine further selectors are present in the original stage stream and events/native.json as type 1 ID $40 subtypes 1 through 9. Each can request a type 0 ID $0D pad. Only the larger pad slot tests contact and publishes the unchanged subtype to $1FB4 after two timed phases. Checkpoint 1 also receives surviving-life retries and all eight rematch returns. For selectors 2 through 9 the completion bit at $1FD9 is 1 shifted by selector minus two. Selector 1 has a distinct overlapping mask $14. The all-clear check belongs to a separate type 0 ID $0E. Actor dispatch sets byte A and indices, the allocators return byte A and 16-bit X, and local REP or SEP select the documented exceptions. Data table reads assume the normal DBR $06 established at $00:8036. The event stream uses DBR $29 and indexed jump words use the executing program bank.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage $0C event stream | $29:FD30 | 1 | First column header of the stage list. The nine seven-byte type 1 ID $40 rows interleave with other actors and column headers. Placement indices are zero-based. Coordinates are decimal pixels, ID and mask bytes are hex. | `00:DBA1`, `00:DD75`, `00:DD7B` |
| Type 1 marker | +$0B | 1 | Unscaled checkpoint selector read directly from placement byte 4, then forwarded unchanged to the type 0 slot on successful allocation. | `00:DD7B`, `2A:F185`, `2A:F1B3`, `2A:F1B5` |
| Type 0 pad | +$0A | 1 | ID $0D uses a different dispatch table from the source marker's ID $40. | `2A:F1B0`, `00:D001` |
| Type 0 pad | +$05 | 2 | Integer X inherited from the marker. | `08:E2D6` |
| Type 0 pad | +$08 | 2 | Integer Y inherited from the marker. | `08:E2DB` |
| Interactive pad | +$0B | 1 | Same selector used for the mask tests and ultimately written to $1FB4. | `2A:F1B5`, `2A:F04A`, `2A:F0D9` |
| Interactive pad | +$01 | 1 | Zero sets up the descriptor and returns. Nonzero enables the action table. | `2A:F02D`, `2A:F031` |
| Interactive pad | +$02 | 1 | Even phase offset for overlap, wait for floor, displacement ramp and countdown. | `2A:F03D`, `2A:F068`, `2A:F086`, `2A:F0A2` |
| Interactive pad | +$20 | 2 | Data-bank-relative contact descriptor at $06:E696 with zero center offsets and half extents 2 by 20 pixels. | `2A:F038`, `2A:F05E` |
| Mask table under DBR $06 | $E698 + selector | 1 | Direct byte index with no local bound check. Subtype 1 reads $E699, shared with the descriptor height. Its $14 mask blocks when bit 2 or 4 is set. Subtypes 2 through 9 use $E69A through $E6A1, one bit each. | `2A:F187`, `2A:F04C` |
| Interactive pad | +$26 | 1 | Unsigned displacement in integer pixels. It rises from 0 to 24, then holds at 24 during the second countdown. | `2A:F088`, `2A:F098`, `2A:F0B1` |
| Interactive pad | +$10 | 1 | Countdown in scheduled visits. The last decrement writes the selector after 24 ramp visits and 24 countdown visits, excluding the floor wait. | `2A:F0A6`, `2A:F0D5` |
| Room RAM | $1FD9 | 1 | One completion bit per rematch. The small marker and interactive pad both test this byte. The separate type 0 ID $0E requires all bits set. | `2A:F18A`, `2A:F04F`, `2A:EFD3` |
| Player RAM | $0A03 | 1 | Player terrain byte at +$2B. Bit 2 gates both the pad ramp and the independent all-clear check. | `2A:F07D`, `2A:EFCC` |
| Player RAM | $09DD | 2 | Integer X is snapped to the pad and later overwritten relative to that fixed center. Fractional X is outside these writes. | `2A:F06E`, `2A:F0CF` |
| Camera RAM | $1E6E | 4 | Adjacent little-endian lower and upper horizontal limit words. The pad sets both to current camera X before the ramp. | `2A:F08F`, `2A:F092` |
| Stage $0C list at $06:A549 | +$02 | 2 | Type 1 #0 at $29:FD31 (200,410) uses subtype 1. Hub return mask $14 is the union of the flags for selectors 4 and 6. $06:ABE7 gives player (512,768) and camera (384,768), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674` |
| Stage $0C list at $06:A549 | +$04 | 2 | Type 1 #3 at $29:FD47 (344,634) uses subtype 2. Mask $01. Morph Moth placement #22, type 3 ID $3B at (1152,1296). $06:AC06 gives player (1072,1280) and camera (1024,1280), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `29:8D91` |
| Stage $0C list at $06:A549 | +$06 | 2 | Type 1 #4 at $29:FD4E (344,762) uses subtype 3. Mask $02. Wire Sponge placement #19, type 3 ID $23 at (896,1159). $06:AC25 gives player (816,1024) and camera (768,1024), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `04:A752` |
| Stage $0C list at $06:A549 | +$08 | 2 | Type 1 #5 at $29:FD55 (344,890) uses subtype 4. Mask $04. Bubble Crab placement #7, type 3 ID $1E at (384,1175). $06:AC44 gives player (304,1088) and camera (256,1024), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `07:CA69` |
| Stage $0C list at $06:A549 | +$0A | 2 | Type 1 #10 at $29:FD7A (440,922) uses subtype 5. Mask $08. Flame Stag placement #23, type 3 ID $38 at (1408,1176). $06:AC63 gives player (1328,1024) and camera (1280,1024), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `04:C2F1` |
| Stage $0C list at $06:A549 | +$0C | 2 | Type 1 #14 at $29:FD99 (584,922) uses subtype 6. Mask $10. Magna Centipede placement #18, type 3 ID $34 at (704,1210). $06:AC82 gives player (560,1024) and camera (512,1024), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `04:B1F3` |
| Stage $0C list at $06:A549 | +$0E | 2 | Type 1 #17 at $29:FDAF (680,890) uses subtype 7. Mask $20. Crystal Snail placement #2, type 3 ID $1D at (208,1056). $06:ACA1 gives player (48,1056) and camera (0,1024), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `07:BD6B` |
| Stage $0C list at $06:A549 | +$10 | 2 | Type 1 #16 at $29:FDA8 (680,762) uses subtype 8. Mask $40. Overdrive Ostrich placement #24, type 3 ID $35 at (1576,1932). $06:ACC0 gives player (1584,1792) and camera (1536,1792), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `08:F0AE` |
| Stage $0C list at $06:A549 | +$12 | 2 | Type 1 #15 at $29:FDA1 (680,634) uses subtype 9. Mask $80. Wheel Gator placement #21, type 3 ID $3C at (896,1384). Companion ID $45 at the same coordinates precedes ID $3C. $06:ACDF gives player (816,1280) and camera (768,1280), in decimal pixels. | `2A:F187`, `2A:F04C`, `2A:F0DB`, `00:E6AC`, `00:E66F`, `00:E674`, `03:BFDF` |
| Room RAM | $1FB4 | 1 | Checkpoint ID within the current stage. Pad, rematch and surviving-life retry each have a direct writer. The resolver widens the byte only for lookup. | `2A:F0DB`, `08:E2FA`, `00:99C6`, `00:9CD6`, `00:E692` |
| Room RAM | $1F36 | 1 | A negative value requests the room transfer task after a nonzero raw HP check. The transfer clears this byte by clearing the surrounding work region. | `2A:F0E0`, `08:E2FF`, `00:9929`, `00:DA65` |
| Stage direct page | +$D2 | 1 | Even task offset. $04 is normal processing, $06 handles death and $0E performs room transfer. | `00:9785`, `00:9915`, `00:9932`, `00:9D09` |
| Stage direct page | +$D3 | 1 | When task is $0E, subtask values are $00 for setup, $02 for camera travel and $04 for final wait. | `00:9C0B`, `00:9C18`, `00:9CCD`, `00:9D0B` |
| Stage direct page | +$D6 | 2 | Saved camera Y in integer pixels during the transfer. Equality visits the scanner before a subsequent overshoot restores this exact value. | `00:9C6F`, `00:9C8D`, `00:9C98` |
| Directory under DBR $06 | $A4DD | 2 | Stage $0C word relative to $A4C5. Value $0084 selects the ten-word list at $A549. Entries range from $0703 to $081A with record stride 31 bytes. These are offsets rather than complete addresses. | `00:E6A4`, `00:E6A8`, `00:E6AC` |
| Selected record | +$00 | 4 | Object, tile, palette and fourth setup selectors. The first value drives additional stage-$0C tests for 4 and 9. | `00:9D7B`, `00:9D81`, `00:9D87`, `00:9D8D`, `00:9DDB`, `00:9E4B` |
| Selected record | +$04 | 8 | Four little-endian integer words for player X, player Y, camera X and camera Y, in pixels. | `00:E66F`, `00:E674`, `00:E5F1`, `00:E5FD` |
| Selected record | +$1C | 3 | Camera-program table byte offset, guard count and player +$69 value. Checkpoint 8 is the sole nonzero selector that uses camera program $00. | `00:E64E`, `00:E663`, `00:E668` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D3E9` | `30 FD` | `29` | `29:FD30` | `00:DBA1` | Event stream pointer for stage $0C. LDA uses DBR $29 at $D3D1 plus twice the stage ID. |
| `00:F6D3` | `17 F8` | `00` | `00:F817` | `00:D01C` | Type 1 ID $40 at $F653 + 2*$40. |
| `00:F818` | `85 F1 2A` | encoded | `2A:F185` | `00:F817` | Long call from the marker veneer. |
| `2A:F1A6` | `7D DA 00` | encoded | `00:DA7D` | `2A:F1A5` | Allocate the interactive type 0 actor. |
| `2A:F1BB` | `D4 E2 08` | encoded | `08:E2D4` | `2A:F1BA` | Copy the marker position. |
| `2A:F1C1` | `5C DB 00` | encoded | `00:DB5C` | `2A:F1C0` | Retire the type 1 marker. |
| `00:F5B4` | `0D F6` | `00` | `00:F60D` | `00:D005` | Type 0 ID $0D at $F59A + 2*$0D. |
| `00:F5B6` | `12 F6` | `00` | `00:F612` | `00:D005` | Type 0 ID $0E, next word. |
| `00:F60E` | `2D F0 2A` | encoded | `2A:F02D` | `00:F60D` | Long call to active pad logic. |
| `00:F613` | `C1 EF 2A` | encoded | `2A:EFC1` | `00:F612` | Long call to all-clear logic. |
| `2A:F042` | `4A F0` | `2A` | `2A:F04A` | `2A:F03F` | Pad phase $00, check admission. |
| `2A:F044` | `7D F0` | `2A` | `2A:F07D` | `2A:F03F` | Pad phase $02, wait for floor. |
| `2A:F046` | `98 F0` | `2A` | `2A:F098` | `2A:F03F` | Pad phase $04, ramp. |
| `2A:F048` | `D5 F0` | `2A` | `2A:F0D5` | `2A:F03F` | Pad phase $06, countdown and publish. |
| `2A:F05F` | `65 D8 08` | encoded | `08:D865` | `2A:F05E` | Contact check against the player. |
| `2A:F079` | `DD DC 08` | encoded | `08:DCDD` | `2A:F078` | Player action request. |
| `2A:F0AC` | `E4 F0` | `2A` | `2A:F0E4` | `2A:F0AB` | Try the auxiliary actor. |
| `2A:F0E5` | `97 DA 00` | encoded | `00:DA97` | `2A:F0E4` | Reserve a short slot. |
| `2A:EFC6` | `CC EF` | `2A` | `2A:EFCC` | `2A:EFC3` | All-clear phase $00. |
| `2A:EFC8` | `E9 EF` | `2A` | `2A:EFE9` | `2A:EFC3` | All-clear phase $02. |
| `2A:EFCA` | `FA EF` | `2A` | `2A:EFFA` | `2A:EFC3` | All-clear phase $04, common continuation. |
| `29:8D8C` | `F1 E2 08` | encoded | `08:E2F1` | `29:8D8B` | Morph Moth return helper. |
| `04:A74D` | `F1 E2 08` | encoded | `08:E2F1` | `04:A74C` | Wire Sponge return helper. |
| `07:CA64` | `F1 E2 08` | encoded | `08:E2F1` | `07:CA63` | Bubble Crab return helper. |
| `04:C2EC` | `F1 E2 08` | encoded | `08:E2F1` | `04:C2EB` | Flame Stag return helper. |
| `04:B1EE` | `F1 E2 08` | encoded | `08:E2F1` | `04:B1ED` | Magna Centipede return helper. |
| `07:BD66` | `F1 E2 08` | encoded | `08:E2F1` | `07:BD65` | Crystal Snail return helper. |
| `08:F0A9` | `F1 E2 08` | encoded | `08:E2F1` | `08:F0A8` | Overdrive Ostrich return helper. |
| `03:BFDA` | `F1 E2 08` | encoded | `08:E2F1` | `03:BFD9` | Wheel Gator return helper. |
| `00:978E` | `D6 98` | `00` | `00:98D6` | `00:9787` | Task $04, ordinary stage update. |
| `00:9790` | `86 99` | `00` | `00:9986` | `00:9787` | Task $06, player death. |
| `00:9798` | `0B 9C` | `00` | `00:9C0B` | `00:9787` | Task $0E, room transfer. |
| `00:9C10` | `16 9C` | `00` | `00:9C16` | `00:9C0D` | Setup subtask. |
| `00:9C12` | `82 9C` | `00` | `00:9C82` | `00:9C0D` | Camera subtask. |
| `00:9C14` | `EF 9C` | `00` | `00:9CEF` | `00:9C0D` | Final wait subtask. |
| `00:9C3C` | `55 DA` | `00` | `00:DA55` | `00:9C3B` | Clear actors before loading the destination. |
| `00:9C5E` | `6E 9D` | `00` | `00:9D6E` | `00:9C5D` | Load the selected checkpoint. |
| `00:9CC7` | `5B E6 00` | encoded | `00:E65B` | `00:9CC6` | Initialize the player from the destination record. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the four setup bytes. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Read the initial camera geometry. |
| `00:E5ED` | `90 E6` | `00` | `00:E690` | `00:E5EC` | Camera-directory lookup. |
| `00:E661` | `90 E6` | `00` | `00:E690` | `00:E660` | Player-directory lookup. |
| `00:E681` | `90 E6` | `00` | `00:E690` | `00:E680` | Deferred bound lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB94

Resolve the stage event list in its own data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DB94   8   8   SEP #$30          ; Set byte accumulator and indices before changing the data bank.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Select bank $29.
00:DB9A   8   8   LDA $1FAD
00:DB9D   8   8   ASL A             ; Double stage $0C to byte displacement $18.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Read the stream word at $29:D3E9. It points to $29:FD30.
00:DBA4  16   8   STA $10           ; Keep the stream offset in scratch.
```

### 00:DD72

Publish the placement ID, parameter and horizontal position in the admitted slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Event byte 3 goes to slot +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Event byte 4 goes to +$0B without scaling. For ID $40 this is the pad selector.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy the low integer X byte.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Remove packed event flags from high X.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Activate the slot.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Store the event-row reference separately from its subtype.
```

### 00:D008

Type 1 scans forty short slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Start at the first $20-byte slot.
00:D00D  16   8   TCD
00:D00E  16   8   SEP #$30          ; Force byte widths for the actor call.
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip free slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A           ; Read the event ID.
00:D01A   8   8   ASL A             ; Double it for a table of bank-zero words.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; ID $40 selects the veneer at $F817.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance by $20 bytes.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Continue below $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F817

Bridge the stage marker to its type 1 service.

```asm
; Source    M   X   Instruction       Interpretation
00:F817   8   8   JSL $2AF185       ; The marker's direct page contains the placement subtype at +$0B.
00:F81B   8   8   RTS
```

### 2A:F185

Reject used destinations before requesting a pad.

```asm
; Source    M   X   Instruction       Interpretation
2A:F185   8   8   LDX $0B           ; Use the subtype byte directly as X.
2A:F187   8   8   LDA $E698,X       ; Index the mask at DBR:$E698 with no bounds test.
2A:F18A   8   8   BIT $1FD9         ; Test the accumulated rematch flags.
2A:F18D   8   8   BEQ $2A:F1A5      ; Zero intersection allows the allocation attempt.
2A:F18F   8   8   REP #$20
2A:F191  16   8   LDA $05
2A:F193  16   8   STA $002C         ; Blocked markers copy integer X to absolute scratch.
2A:F196  16   8   LDA $08
2A:F198  16   8   STA $002E         ; Copy integer Y as well.
2A:F19B  16   8   SEP #$20
2A:F19D   8   8   LDA #$03
2A:F19F   8   8   JSL $2AA811       ; Call the separate service with A=3.
2A:F1A3   8   8   BRA $2A:F1C0      ; Retire the marker without creating the interactive slot.
```

### 2A:F1A5

Attempt allocation from the type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1A5   8   8   JSL $00DA7D       ; The $00:DA7D search returns 8-bit A and 16-bit X, with Z set for a vacant record.
```

### 2A:F1A9

Copy the selector into a larger slot and retire the source marker.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1A9   8  16   BNE $2A:F1BE      ; Pool exhaustion skips all child writes and still retires the marker.
2A:F1AB   8  16   INC $0000,X       ; Set the new slot occupied.
2A:F1AE   8  16   LDA #$0D
2A:F1B0   8  16   STA $000A,X       ; Create type 0 ID $0D, distinct from the type 1 marker.
2A:F1B3   8  16   LDA $0B
2A:F1B5   8  16   STA $000B,X       ; Pass the subtype through unchanged.
2A:F1B8   8  16   REP #$20
2A:F1BA  16  16   JSL $08E2D4       ; Copy the two integer coordinate words with A and X wide.
2A:F1BE  16  16   SEP #$30          ; Restore byte widths, including the failed path.
2A:F1C0   8   8   JML $00DB5C       ; Clear the source slot without an explicit event rearm.
```

### 08:E2D4

Copy integer coordinates from the marker to the pad.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Copy X to destination +$05 without touching the fractional byte.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Copy Y to destination +$08.
08:E2DE  16  16   RTL
```

### 00:CFA1

Type 0 uses a separate scan of sixteen larger slots.

```asm
; Source    M   X   Instruction       Interpretation
00:CFA1   8   8   REP #$20
00:CFA3  16   8   LDA #$1518        ; First type 0 slot is $1518.
00:CFA6  16   8   TCD
00:CFA7  16   8   SEP #$30          ; Each dispatched actor starts with byte A and indices.
00:CFA9   8   8   LDA $00
00:CFAB   8   8   BEQ $00:CFB0      ; Skip free slots.
00:CFAD   8   8   JSR $CFF1         ; Dispatch the active slot.
00:CFB0   8   8   LDA $1F28
00:CFB3   8   8   BNE $00:CFDE      ; A changed hold byte can redirect the scan.
00:CFB5   8   8   REP #$21
00:CFB7  16   8   TDC
00:CFB8  16   8   ADC #$0030        ; Stride $30 contains the pad's +$20 and +$26 fields.
00:CFBB  16   8   CMP #$1818
00:CFBE  16   8   BCC $00:CFA6      ; Continue while the next slot is below $1818.
00:CFC0  16   8   SEP #$30
00:CFC2   8   8   RTS
```

### 00:D001

Index the type 0 jump words by doubled ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D001   8   8   LDA $0A           ; Load ID $0D for a pad or $0E for the all-clear actor.
00:D003   8   8   ASL A
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; The two consecutive bank-zero words select different services.
```

### 00:F60D

Bridge the interactive pad.

```asm
; Source    M   X   Instruction       Interpretation
00:F60D   8   8   JSL $2AF02D       ; Call the $30-byte pad controller.
00:F611   8   8   RTS
```

### 00:F612

Bridge the independent all-clear actor.

```asm
; Source    M   X   Instruction       Interpretation
00:F612   8   8   JSL $2AEFC1       ; This placement is type 0 ID $0E, with no pad selector.
00:F616   8   8   RTS
```

### 2A:F02D

Install the pad contact descriptor once.

```asm
; Source    M   X   Instruction       Interpretation
2A:F02D   8   8   LDX $01
2A:F02F   8   8   BNE $2A:F03D      ; Any nonzero initialization byte proceeds to active dispatch.
2A:F031   8   8   INC $01           ; Mark initialization complete.
2A:F033   8   8   REP #$20
2A:F035  16   8   LDA #$E696
2A:F038  16   8   STA $20           ; Store descriptor word $E696. In bank $06 its first four bytes are 0,0,2,20 decimal.
2A:F03A  16   8   SEP #$20
2A:F03C   8   8   RTL               ; No overlap test on this initialization visit.
```

### 2A:F03D

Dispatch the active pad by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
2A:F03D   8   8   LDX $02           ; Read phase $00, $02, $04 or $06.
2A:F03F   8   8   JMP ($F042,X)     ; Select one of four bank $2A words.
```

### 2A:F04A

Repeat the completion-mask test before capturing the player.

```asm
; Source    M   X   Instruction       Interpretation
2A:F04A   8   8   LDX $0B           ; Read the inherited subtype.
2A:F04C   8   8   LDA $E698,X       ; Reuse the marker's byte mask table.
2A:F04F   8   8   BIT $1FD9
2A:F052   8   8   BNE $2A:F07C      ; Any completed bit in the selected mask blocks admission.
2A:F054   8   8   LDA $0A60
2A:F057   8   8   BNE $2A:F07C      ; A nonzero player byte at $0A60 also returns without advancing.
2A:F059   8   8   REP #$10
2A:F05B   8  16   LDX #$09D8        ; Use the player slot at $09D8 as the other operand.
2A:F05E   8  16   JSL $08D865       ; Test contact with byte A and wide X.
2A:F062   8  16   SEP #$10
2A:F064   8   8   BCC $2A:F07C      ; Only carry set enters the transition.
2A:F066   8   8   LDA #$02
2A:F068   8   8   STA $02           ; Select the floor wait before calling the player helper.
2A:F06A   8   8   REP #$20
2A:F06C  16   8   LDA $05
2A:F06E  16   8   STA $09DD         ; Snap integer player X to pad X.
2A:F071  16   8   LDA $08
2A:F073  16   8   STA $09E0         ; Snap integer player Y to pad Y.
2A:F076  16   8   SEP #$20
2A:F078   8   8   JSL $08DCDD       ; Request the player transition. This caller does not branch on a returned success flag.
2A:F07C   8   8   RTL
```

### 2A:F07D

Wait for player floor contact and constrain horizontal camera movement.

```asm
; Source    M   X   Instruction       Interpretation
2A:F07D   8   8   LDA $0A03
2A:F080   8   8   BIT #$04
2A:F082   8   8   BEQ $2A:F097      ; Stay here while player +$2B bit 2 is clear.
2A:F084   8   8   LDA #$04
2A:F086   8   8   STA $02           ; Select the increasing displacement phase.
2A:F088   8   8   STZ $26           ; Start its byte counter at zero.
2A:F08A   8   8   REP #$20
2A:F08C  16   8   LDA $1E5D
2A:F08F  16   8   STA $1E6E         ; Copy current camera X to the requested lower X limit.
2A:F092  16   8   STA $1E70         ; Use the same value for the requested upper limit.
2A:F095  16   8   SEP #$20
2A:F097   8   8   RTL
```

### 2A:F098

Run a 24-visit displacement ramp.

```asm
; Source    M   X   Instruction       Interpretation
2A:F098   8   8   INC $26           ; Increment before comparing.
2A:F09A   8   8   LDA $26
2A:F09C   8   8   CMP #$18
2A:F09E   8   8   BCC $2A:F0AF      ; Values 1 through 23 dispatch the alternating offset.
2A:F0A0   8   8   LDA #$06
2A:F0A2   8   8   STA $02           ; At 24 select the countdown phase.
2A:F0A4   8   8   LDA #$18
2A:F0A6   8   8   STA $10           ; Seed 24 further visits in a different byte.
2A:F0A8   8   8   STZ $09E6         ; Clear the player presentation byte at +$0E.
2A:F0AB   8   8   JSR $F0E4         ; Try an auxiliary allocation. Neither success nor failure changes the pending selector.
2A:F0AE   8   8   RTL
```

### 2A:F0AF

Alternate the player X offset by frame parity.

```asm
; Source    M   X   Instruction       Interpretation
2A:F0AF   8   8   REP #$20
2A:F0B1  16   8   LDA $26
2A:F0B3  16   8   AND #$00FF        ; Use only the low byte of the amplitude word load.
2A:F0B6  16   8   STA $0000         ; Store the positive displacement as a word.
2A:F0B9  16   8   LDA $09CC
2A:F0BC  16   8   LSR A             ; Move logic frame bit zero into carry.
2A:F0BD  16   8   BCC $2A:F0C9      ; Even frames keep the positive displacement.
2A:F0BF  16   8   LDA $0000
2A:F0C2  16   8   EOR #$FFFF
2A:F0C5  16   8   INC A
2A:F0C6  16   8   STA $0000         ; Odd frames store its two's complement.
2A:F0C9  16   8   LDA $0000
2A:F0CC  16   8   CLC
2A:F0CD  16   8   ADC $05
2A:F0CF  16   8   STA $09DD         ; Write integer player X as pad X plus signed amplitude, without accumulation.
2A:F0D2  16   8   SEP #$20
2A:F0D4   8   8   RTL
```

### 2A:F0D5

Commit the subtype as a checkpoint only at the countdown endpoint.

```asm
; Source    M   X   Instruction       Interpretation
2A:F0D5   8   8   DEC $10           ; Decrement the second timer.
2A:F0D7   8   8   BNE $2A:F0AF      ; The first 23 nonzero remainders reuse amplitude 24 unchanged.
2A:F0D9   8   8   LDA $0B           ; Read the original subtype, with no clamp or translation.
2A:F0DB   8   8   STA $1FB4         ; Publish checkpoint 1 through 9 for the supplied placements.
2A:F0DE   8   8   LDA #$80
2A:F0E0   8   8   STA $1F36         ; Set the negative transfer flag after the checkpoint write.
2A:F0E3   8   8   RTL
```

### 2A:F0E4

Try a separate short-slot allocation on the phase boundary.

```asm
; Source    M   X   Instruction       Interpretation
2A:F0E4   8   8   JSL $00DA97       ; The type 1 allocator returns byte A and a wide index.
```

### 2A:F0E8

Initialize the auxiliary actor if space exists.

```asm
; Source    M   X   Instruction       Interpretation
2A:F0E8   8  16   BNE $2A:F101      ; Z clear bypasses the writes and restores index width.
2A:F0EA   8  16   INC $0000,X       ; Activate the free slot.
2A:F0ED   8  16   LDA #$10
2A:F0EF   8  16   STA $000A,X       ; Set ID $10.
2A:F0F2   8  16   LDA #$2C
2A:F0F4   8  16   STA $000B,X       ; Set variant $2C.
2A:F0F7   8  16   LDA #$1A
2A:F0F9   8  16   STA $0002,X       ; Set phase $1A.
2A:F0FC   8  16   LDA #$30
2A:F0FE   8  16   STA $0011,X       ; Copy flags $30.
2A:F101   8  16   SEP #$10          ; Restore 8-bit indices before returning.
2A:F103   8   8   RTS
```

### 2A:EFC1

Dispatch the separate all-clear placement.

```asm
; Source    M   X   Instruction       Interpretation
2A:EFC1   8   8   LDX $01
2A:EFC3   8   8   JMP ($EFC6,X)     ; The actor at stage row 11 uses a three-word table in bank $2A.
```

### 2A:EFCC

Require all eight completion flags for onward progress.

```asm
; Source    M   X   Instruction       Interpretation
2A:EFCC   8   8   LDA $0A03
2A:EFCF   8   8   BIT #$04
2A:EFD1   8   8   BEQ $2A:EFE8      ; Wait for player floor contact.
2A:EFD3   8   8   LDA $1FD9
2A:EFD6   8   8   CMP #$FF
2A:EFD8   8   8   BNE $2A:EFE8      ; Only $1FD9 equal to $FF passes.
2A:EFDA   8   8   LDA #$02
2A:EFDC   8   8   STA $01           ; Change to phase $02.
2A:EFDE   8   8   JSL $08DCDD       ; Request the player transition.
2A:EFE2   8   8   LDA #$30
2A:EFE4   8   8   JSL $02E7B4       ; Invoke the follow-up with A=$30.
2A:EFE8   8   8   RTL
```

### 2A:EFE9

Send the all-clear route through a different transition flag.

```asm
; Source    M   X   Instruction       Interpretation
2A:EFE9   8   8   LDA $1F3F
2A:EFEC   8   8   BMI $2A:EFFA      ; A negative $1F3F skips the state and selector writes.
2A:EFEE   8   8   LDA #$04
2A:EFF0   8   8   STA $01           ; Advance to phase $04.
2A:EFF2   8   8   INC $1F36         ; Increment the flag instead of writing $80. An initial zero becomes positive one.
2A:EFF5   8   8   LDA #$04
2A:EFF7   8   8   STA $1FAE         ; Set the stage variant byte to four. This sequence does not write $1FB4.
```

### 08:E2DF

Return the stage comparison in Z.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD
08:E2E2   8   8   CMP #$0C          ; Equality with $0C selects the rematch path.
08:E2E4   8   8   RTL
```

### 08:E2F1

Return to checkpoint 1 after a rematch.

```asm
; Source    M   X   Instruction       Interpretation
08:E2F1   8   8   LDA $8846
08:E2F4   8   8   JSL $008457       ; Call the shared command service before the room writes.
08:E2F8   8   8   LDA #$01
08:E2FA   8   8   STA $1FB4         ; All eight rematch branches select checkpoint 1.
08:E2FD   8   8   LDA #$80
08:E2FF   8   8   STA $1F36         ; Publish the same negative transfer value as an activated pad.
08:E302   8   8   RTL
```

### 29:8D76

Choose the Morph Moth rematch result.

```asm
; Source    M   X   Instruction       Interpretation
29:8D76   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
29:8D7A   8   8   BEQ $29:8D8B      ; Only equality enters this rematch branch.
```

### 29:8D8B

Morph Moth return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
29:8D8B   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
29:8D8F   8   8   LDA #$01
29:8D91   8   8   TSB $1FD9         ; Set bit 0 ($01) for the pad with selector 2.
29:8D94   8   8   BRA $29:8D86      ; Continue to actor cleanup.
```

### 04:A739

Choose the Wire Sponge rematch result.

```asm
; Source    M   X   Instruction       Interpretation
04:A739   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
04:A73D   8   8   BEQ $04:A74C      ; Only equality enters this rematch branch.
```

### 04:A74C

Wire Sponge return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
04:A74C   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
04:A750   8   8   LDA #$02
04:A752   8   8   TSB $1FD9         ; Set bit 1 ($02) for the pad with selector 3.
04:A755   8   8   BRA $04:A747      ; Continue to actor cleanup.
```

### 07:CA51

Choose the Bubble Crab rematch result.

```asm
; Source    M   X   Instruction       Interpretation
07:CA51   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
07:CA55   8   8   BEQ $07:CA63      ; Only equality enters this rematch branch.
```

### 07:CA63

Bubble Crab return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
07:CA63   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
07:CA67   8   8   LDA #$04
07:CA69   8   8   TSB $1FD9         ; Set bit 2 ($04) for the pad with selector 4.
07:CA6C   8   8   JML $00DB5C       ; Continue to actor cleanup.
```

### 04:C2D8

Choose the Flame Stag rematch result.

```asm
; Source    M   X   Instruction       Interpretation
04:C2D8   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
04:C2DC   8   8   BEQ $04:C2EB      ; Only equality enters this rematch branch.
```

### 04:C2EB

Flame Stag return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
04:C2EB   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
04:C2EF   8   8   LDA #$08
04:C2F1   8   8   TSB $1FD9         ; Set bit 3 ($08) for the pad with selector 5.
04:C2F4   8   8   BRA $04:C2E6      ; Continue to actor cleanup.
```

### 04:B1DA

Choose the Magna Centipede rematch result.

```asm
; Source    M   X   Instruction       Interpretation
04:B1DA   8   8   LDA $1FAD         ; Read the stage for a local comparison with $0C.
04:B1DD   8   8   CMP #$0C
04:B1DF   8   8   BEQ $04:B1ED      ; Only equality enters this rematch branch.
```

### 04:B1ED

Magna Centipede return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
04:B1ED   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
04:B1F1   8   8   LDA #$10
04:B1F3   8   8   TSB $1FD9         ; Set bit 4 ($10) for the pad with selector 6.
04:B1F6   8   8   JML $00DB5C       ; Continue to actor cleanup.
```

### 07:BD52

Choose the Crystal Snail rematch result.

```asm
; Source    M   X   Instruction       Interpretation
07:BD52   8   8   LDA $1FAD         ; Read the stage for a local comparison with $0C.
07:BD55   8   8   CMP #$0C
07:BD57   8   8   BEQ $07:BD65      ; Only equality enters this rematch branch.
```

### 07:BD65

Crystal Snail return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
07:BD65   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
07:BD69   8   8   LDA #$20
07:BD6B   8   8   TSB $1FD9         ; Set bit 5 ($20) for the pad with selector 7.
07:BD6E   8   8   JML $00DB5C       ; Continue to actor cleanup.
```

### 08:F095

Choose the Overdrive Ostrich rematch result.

```asm
; Source    M   X   Instruction       Interpretation
08:F095   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
08:F099   8   8   BEQ $08:F0A8      ; Only equality enters this rematch branch.
```

### 08:F0A8

Overdrive Ostrich return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
08:F0A8   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
08:F0AC   8   8   LDA #$40
08:F0AE   8   8   TSB $1FD9         ; Set bit 6 ($40) for the pad with selector 8.
08:F0B1   8   8   BRA $08:F0A3      ; Continue to actor cleanup.
```

### 03:BFC3

Choose the Wheel Gator rematch result.

```asm
; Source    M   X   Instruction       Interpretation
03:BFC3   8   8   JSL $08E2DF       ; Test for stage $0C through the shared comparison.
03:BFC7   8   8   BEQ $03:BFD9      ; Only equality enters this rematch branch.
```

### 03:BFD9

Wheel Gator return and completion mask.

```asm
; Source    M   X   Instruction       Interpretation
03:BFD9   8   8   JSL $08E2F1       ; Queue checkpoint 1 first.
03:BFDD   8   8   LDA #$80
03:BFDF   8   8   TSB $1FD9         ; Set bit 7 ($80) for the pad with selector 9.
03:BFE2   8   8   BRA $03:BFD4      ; Continue to actor cleanup.
```

### 00:9785

Dispatch ordinary stage processing or a room transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; Read the even stage task byte.
00:9787   8   8   JMP ($978A,X)     ; The table has eight word entries through offset $0E.
```

### 00:98F6

Check the raw player HP byte before consuming a transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:98F6   8   8   LDA $1F37
00:98F9   8   8   BNE $00:9948      ; An active alternate path at $1F37 bypasses this normal pass.
00:98FB   8   8   JSL $08CB42       ; Advance the common random source.
00:98FF   8   8   JSR $CE73         ; Run the actor scheduler, including pads and bosses on their enabled passes.
00:9902   8   8   JSR $DC50         ; Run the camera and event scan.
00:9905   8   8   JSR $9F3E
00:9908   8   8   JSR $D25A         ; Submit the current frame's object processing.
00:990B   8   8   STZ $1F71         ; Clear the per-frame byte.
00:990E   8   8   LDA $09FF
00:9911   8   8   BNE $00:9929      ; Any nonzero raw player HP byte reaches the transfer test.
00:9913   8   8   LDA #$06
00:9915   8   8   STA $D2           ; Zero selects death task $06 instead.
00:9917   8   8   LDA #$F0
00:9919   8   8   STA $D6           ; Seed the death countdown.
00:991B   8   8   REP #$20
00:991D  16   8   STZ $0A0E         ; Clear the first of three player input words.
00:9920  16   8   STZ $0A10
00:9923  16   8   STZ $0A12
00:9926  16   8   SEP #$20
00:9928   8   8   RTS
```

### 00:9929

Consume the negative transfer flag on the normal stage path.

```asm
; Source    M   X   Instruction       Interpretation
00:9929   8   8   LDA $1F36
00:992C   8   8   BEQ $00:9947      ; Zero leaves the stage task unchanged.
00:992E   8   8   BPL $00:9938      ; A positive result takes the separate task $08 path.
00:9930   8   8   LDA #$0E
00:9932   8   8   STA $D2           ; A negative value such as $80 selects task $0E.
00:9934   8   8   STZ $1F24         ; Release the player update hold. This block does not clear the subtask byte.
00:9937   8   8   RTS
```

### 00:99AA

With lives remaining, stage $0C retries start at checkpoint 1.

```asm
; Source    M   X   Instruction       Interpretation
00:99AA   8   8   LDA $1FB3
00:99AD   8   8   BEQ $00:99DF      ; With no lives left this checkpoint store is bypassed.
00:99AF   8   8   DEC $1FB3         ; Consume one life.
00:99B2   8   8   LDA #$04
00:99B4   8   8   STA $D1           ; Set the stage-loading mode.
00:99B6   8   8   STZ $D2           ; Reset the task.
00:99B8   8   8   STZ $D3           ; Reset the subtask.
00:99BA   8   8   JSR $8619         ; Run the common transition helper.
00:99BD   8   8   LDA $1FAD
00:99C0   8   8   CMP #$0C
00:99C2   8   8   BNE $00:99C9      ; Other stages retain their checkpoint in this branch.
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4         ; Stage $0C writes checkpoint 1 independently of pad subtype or rematch flags.
00:99C9   8   8   LDX #$00
00:99CB   8   8   JSR $87AF
00:99CE   8   8   LDX #$01
00:99D0   8   8   JSR $87AF
00:99D3   8   8   JSR $859D
00:99D6   8   8   JSR $DA55         ; Clear the actor region.
00:99D9   8   8   JSR $87FC
00:99DC   8   8   JMP $86CD         ; Continue the reload.
```

### 00:9C0B

Dispatch the three subtasks of task $0E.

```asm
; Source    M   X   Instruction       Interpretation
00:9C0B   8   8   LDX $D3
00:9C0D   8   8   JMP ($9C10,X)     ; Subtask offsets $00, $02, $04 select setup, camera motion and final wait.
```

### 00:9C16

Preserve HP through room reload and start the camera above its destination.

```asm
; Source    M   X   Instruction       Interpretation
00:9C16   8   8   LDA #$02
00:9C18   8   8   STA $D3           ; Advance the subtask to $02 before teardown.
00:9C1A   8   8   JSR $8619         ; Begin the transition.
00:9C1D   8   8   LDA #$F1
00:9C1F   8   8   JSR $8507
00:9C22   8   8   LDA #$20
00:9C24   8   8   JSR $81BD
00:9C27   8   8   LDX #$00
00:9C29   8   8   JSR $87AF
00:9C2C   8   8   LDX #$01
00:9C2E   8   8   JSR $87AF
00:9C31   8   8   LDA $09FF
00:9C34   8   8   STA $7FBE00       ; Save the raw HP byte outside the cleared actor region.
00:9C38   8   8   JSR $859D
00:9C3B   8   8   JSR $DA55         ; Clear the actor and working region, including $1F36, but preserving $1FB4 and $1FD9.
00:9C3E   8   8   JSR $87FC
00:9C41   8   8   LDY #$20
00:9C43   8   8   JSR $AFB6
00:9C46   8   8   JSR $86CD
00:9C49   8   8   JSR $815F
00:9C4C   8   8   LDA #$00
00:9C4E   8   8   STA $7F8400       ; Reset the separate work byte at $7F:8400.
00:9C52   8   8   REP #$20
00:9C54  16   8   LDA $09D6
00:9C57  16   8   STA $7F8406       ; Save the word from $09D6.
00:9C5B  16   8   SEP #$20
00:9C5D   8   8   JSR $9D6E         ; Load the selected record's stage resources and camera.
00:9C60   8   8   LDA $7FBE00
00:9C64   8   8   STA $09FF         ; Restore the saved HP byte.
00:9C67   8   8   JSR $D25A
00:9C6A   8   8   REP #$20
00:9C6C  16   8   LDA $1E60
00:9C6F  16   8   STA $D6           ; Save destination camera Y as a word in $D6.
00:9C71  16   8   SEC
00:9C72  16   8   SBC #$0100
00:9C75  16   8   STA $1E60         ; Begin 256 pixels above that Y.
00:9C78  16   8   SEC
00:9C79  16   8   SBC #$0020
00:9C7C  16   8   STA $1E7C         ; Initialize the second camera Y copy another 32 pixels higher.
00:9C7F  16   8   SEP #$20
00:9C81   8   8   RTS
```

### 00:DA55

Clear $0ACF words from the actor base during transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:DA55   8   8   PHB
00:DA56   8   8   PHP
00:DA57   8   8   SEP #$30
00:DA59   8   8   LDA #$00
00:DA5B   8   8   PHA
00:DA5C   8   8   PLB               ; Switch DBR to the low RAM mirror in bank zero.
00:DA5D   8   8   REP #$30
00:DA5F  16  16   LDX #$09D8        ; Start at $09D8.
00:DA62  16  16   LDY #$0ACF        ; Clear 2767 words, ending at $1F75 inclusive.
00:DA65  16  16   STZ $0000,X       ; This clears the transfer flag at $1F36, but the higher selector and mask bytes lie outside the interval.
00:DA68  16  16   INX
00:DA69  16  16   INX
00:DA6A  16  16   DEY
00:DA6B  16  16   BNE $00:DA65      ; Loop after advancing by two bytes.
00:DA6D  16  16   PLP               ; Restore the caller's status.
```

### 00:DA6E

Finish the clearing call.

```asm
; Source    M   X   Instruction       Interpretation
00:DA6E   8   8   PLB               ; Restore DBR after the status restore.
00:DA6F   8   8   RTS
```

### 00:9C82

Move toward the saved camera Y in 32-pixel steps.

```asm
; Source    M   X   Instruction       Interpretation
00:9C82   8   8   REP #$21
00:9C84  16   8   LDA $1E60
00:9C87  16   8   ADC #$0020        ; Add 32 pixels to the camera word.
00:9C8A  16   8   STA $1E60         ; Publish the stepped Y.
00:9C8D  16   8   CMP $D6
00:9C8F  16   8   BEQ $00:9C93      ; The eighth 32-pixel increment reaches equality. It still takes the scan path, so the ninth visit clamps the overshoot.
00:9C91  16   8   BPL $00:9C98      ; For these stage coordinates, the first overshoot reaches the final clamp.
00:9C93  16   8   SEP #$20
00:9C95   8   8   JMP $DC50         ; Tail-call the scanner while at or below the target.
```

### 00:9C98

Clamp both camera words on overshoot.

```asm
; Source    M   X   Instruction       Interpretation
00:9C98  16   8   LDA $D6           ; This branch arrives from $9C91 with a wide accumulator.
00:9C9A  16   8   STA $1E60         ; Replace the stepped value with the saved target.
00:9C9D  16   8   STA $1E7C         ; Update the companion Y word as well.
00:9CA0  16   8   LDA $09D6
00:9CA3  16   8   STA $700006
00:9CA7  16   8   LDA #$0060
00:9CAA  16   8   STA $1E80
00:9CAD  16   8   LDA #$0080
00:9CB0  16   8   STA $1E82
00:9CB3  16   8   LDA #$0080
00:9CB6  16   8   STA $1E84
00:9CB9  16   8   LDA #$0080
00:9CBC  16   8   STA $1E86
00:9CBF  16   8   SEP #$20          ; Restore byte A before the player handoff.
```

### 00:9CC1

Apply the player spawn and additional setup for selector 9.

```asm
; Source    M   X   Instruction       Interpretation
00:9CC1   8   8   PHD
00:9CC2   8   8   PEA $09D8
00:9CC5   8   8   PLD               ; Select player direct page $09D8.
00:9CC6   8   8   JSL $00E65B       ; Read the chosen spawn, guard and player flags.
00:9CCA   8   8   PLD               ; Restore the prior direct page.
00:9CCB   8   8   LDA #$04
00:9CCD   8   8   STA $D3           ; Select final wait subtask $04.
00:9CCF   8   8   LDA $1FAD
00:9CD2   8   8   CMP #$0C
00:9CD4   8   8   BNE $00:9CEC      ; Only consider extra setup on stage $0C.
00:9CD6   8   8   LDA $1FB4
00:9CD9   8   8   CMP #$09
00:9CDB   8   8   BNE $00:9CEC      ; Only checkpoint 9 reaches both additional calls.
00:9CDD   8   8   LDA #$93
00:9CDF   8   8   XBA
00:9CE0   8   8   LDA #$71
00:9CE2   8   8   LDX #$50
00:9CE4   8   8   JSL $0081AC       ; First checkpoint-9-only service with index $50.
00:9CE8   8   8   JSL $01E31D       ; Second checkpoint-9-only service.
00:9CEC   8   8   JMP $8641         ; Rejoin the common handoff.
```

### 00:9CEF

Run the short actor pass during the final wait.

```asm
; Source    M   X   Instruction       Interpretation
00:9CEF   8   8   PHP
00:9CF0   8   8   PHD
00:9CF1   8   8   JSR $D008         ; The type 1 placement can be processed here before ordinary stage dispatch resumes.
00:9CF4   8   8   JSR $DDDC         ; Call the next scheduled service.
00:9CF7   8   8   JSR $DEDC
00:9CFA   8   8   PLD
00:9CFB   8   8   PLP               ; Restore the incoming status after the direct page.
```

### 00:9CFC

Return from the final wait to ordinary play.

```asm
; Source    M   X   Instruction       Interpretation
00:9CFC   8   8   JSR $D25A
00:9CFF   8   8   LDA $B4
00:9D01   8   8   AND #$0F
00:9D03   8   8   CMP #$0F
00:9D05   8   8   BNE $00:9D15      ; Wait until the low nibble of $B4 equals fifteen.
00:9D07   8   8   LDA #$04
00:9D09   8   8   STA $D2           ; Restore task $04.
00:9D0B   8   8   STZ $D3           ; Reset the subtask to zero for a later transfer.
00:9D0D   8   8   INC $1F39         ; Increment $1F39.
00:9D10   8   8   LDX #$40
00:9D12   8   8   JMP $81B6         ; Tail-call the final service.
```

### 00:9D15

Stay on the transfer wait subtask.

```asm
; Source    M   X   Instruction       Interpretation
00:9D15   8   8   RTS               ; Return without changing task or subtask.
```

### 00:9D6E

Read four load selectors for the destination.

```asm
; Source    M   X   Instruction       Interpretation
00:9D6E   8   8   REP #$10          ; Use 16-bit indices for both lookup levels.
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF
00:9D75   8  16   STZ $09D1
00:9D78   8  16   JSR $E690         ; Resolve the selected checkpoint record as an offset from $06:A4C5.
00:9D7B   8  16   LDA $A4C5,X
00:9D7E   8  16   STA $1F18         ; Write the first selector. It equals the pad number for 2 through 9, but is zero for 1.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; The second selector is zero for all ten records.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; The palette selector is one for checkpoint 2 and zero for the other nine.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; The fourth selector is two for all ten records.
00:9D93   8  16   SEP #$10
```

### 00:9DCC

Stage $0C selector 4 shares a setup path with stages $03 and $0A.

```asm
; Source    M   X   Instruction       Interpretation
00:9DCC   8   8   LDA $1FAD
00:9DCF   8   8   CMP #$03
00:9DD1   8   8   BEQ $00:9DE2      ; Stage $03 goes directly to the shared path.
00:9DD3   8   8   CMP #$0A
00:9DD5   8   8   BEQ $00:9DE2      ; Stage $0A also goes directly there.
00:9DD7   8   8   CMP #$0C
00:9DD9   8   8   BNE $00:9DF6      ; Only stage $0C reaches the additional selector test.
00:9DDB   8   8   LDA $1F18
00:9DDE   8   8   CMP #$04
00:9DE0   8   8   BNE $00:9DF6      ; Within stage $0C, only the record with first selector four qualifies.
00:9DE2   8   8   LDA #$13
00:9DE4   8   8   STA $C1
00:9DE6   8   8   LDY #$6A
00:9DE8   8   8   JSR $AFB6         ; Request setup index $6A.
00:9DEB   8   8   JSR $815F
00:9DEE   8   8   LDY #$22
00:9DF0   8   8   JSR $AFB6         ; Follow with index $22.
00:9DF3   8   8   JSR $815F
```

### 00:9E40

Stage $0C selector 9 shares an additional setup with stage $08.

```asm
; Source    M   X   Instruction       Interpretation
00:9E40   8   8   LDA $1FAD
00:9E43   8   8   CMP #$08
00:9E45   8   8   BEQ $00:9E52      ; Stage $08 uses this setup without testing the selector.
00:9E47   8   8   CMP #$0C
00:9E49   8   8   BNE $00:9E63      ; Only stage $0C tests the first selector here.
00:9E4B   8   8   LDA $1F18
00:9E4E   8   8   CMP #$09
00:9E50   8   8   BNE $00:9E63      ; Require the value nine for this stage.
00:9E52   8   8   LDA #$13
00:9E54   8   8   STA $C1
00:9E56   8   8   LDY #$30
00:9E58   8   8   JSR $AFB6         ; Request index $30.
00:9E5B   8   8   JSR $815F
00:9E5E   8   8   LDY #$32
00:9E60   8   8   JSR $AFB6         ; Then request index $32.
00:9E63   8   8   JSR $815F
```

### 00:9E82

Load the camera during stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9E82   8   8   JSR $E5E2         ; The common setup calls the camera reader before the transfer saves its target Y.
00:9E85   8   8   JSR $B347
00:9E88   8   8   JSR $B350
00:9E8B   8   8   JSR $815F
```

### 00:E690

Resolve two relative offsets with a wide index.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20
00:E692  16  16   LDA $1FB4         ; Mask off the adjacent high byte after reading the checkpoint word.
00:E695  16  16   AND #$00FF
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Save twice the checkpoint number.
00:E69C  16  16   LDA $1FAD         ; Read and mask the stage in the same way.
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; Stage $0C reads $0084 at $06:A4DD.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; Add the doubled checkpoint to the relative list offset.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read the final relative record offset from $06:A549 plus twice the point number.
00:E6AF  16  16   TAX               ; Return it in X with no range check. The stage has ten physical words.
00:E6B0  16  16   SEP #$20
00:E6B2   8  16   RTS
```

### 00:E5E2

Seed the camera from the selected record.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Default camera control byte is two.
00:E5EC   8  16   JSR $E690         ; Resolve the same directory entry.
00:E5EF   8  16   REP #$20
00:E5F1  16  16   LDA $A4CD,X
00:E5F4  16  16   STA $1E5D         ; Read integer camera X from record +$08.
00:E5F7  16  16   STA $1E7A
00:E5FA  16  16   STA $00B5
00:E5FD  16  16   LDA $A4CF,X
00:E600  16  16   STA $1E60         ; Copy initial camera Y from +$0A.
00:E603  16  16   STA $1E7C
00:E606  16  16   STA $00B7
00:E609  16  16   STA $1E6A         ; Both initial minimum-Y words use that camera Y.
00:E60C  16  16   STA $1E78         ; Checkpoint 1 therefore starts at 768 and checkpoint 2 at 1280 before any deferred adjustment.
```

### 00:E627

Load the bounds and camera-program offset.

```asm
; Source    M   X   Instruction       Interpretation
00:E627  16  16   LDA $A4D5,X
00:E62A  16  16   STA $1E66
00:E62D  16  16   STA $1E6E         ; Set the first requested X limit alongside its effective copy.
00:E630  16  16   LDA $A4D7,X
00:E633  16  16   STA $1E68
00:E636  16  16   STA $1E70         ; Set the second requested X limit.
00:E639  16  16   LDA $A4DB,X
00:E63C  16  16   STA $1E6C
00:E63F  16  16   STA $1E7E         ; Install the maximum Y.
00:E642  16  16   LDA $A4DD,X
00:E645  16  16   STA $1EA2         ; Write the first background parameter.
00:E648  16  16   LDA $A4DF,X
00:E64B  16  16   STA $1EA4         ; Write the second background parameter.
00:E64E  16  16   LDA $A4E1,X       ; Record +$1C is the byte offset into the setup word table.
00:E651  16  16   AND #$00FF
00:E654  16  16   TAY
00:E655  16  16   JSL $01820B       ; Under DBR $06, checkpoint 8 uses list $00 and keeps control 2. The other eight extra records select $0E, changing control to 4.
00:E659  16  16   PLP               ; Restore the original widths.
```

### 00:E65A

Return from the camera reader.

```asm
; Source    M   X   Instruction       Interpretation
00:E65A   8   8   RTS               ; The illustrated $9E82 caller uses 8-bit A and indices.
```

### 00:E65B

Apply the player portion of the selected checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B   8   8   PHP
00:E65C   8   8   SEP #$20
00:E65E   8   8   REP #$10
00:E660   8  16   JSR $E690         ; Resolve the directory offset using wide X.
00:E663   8  16   LDA $A4E2,X
00:E666   8  16   STA $64           ; Copy the eight-visit teleport guard.
00:E668   8  16   LDA $A4E3,X
00:E66B   8  16   STA $69           ; Copy $40 to player +$69.
00:E66D   8  16   REP #$20
00:E66F  16  16   LDA $A4C9,X
00:E672  16  16   STA $05           ; Set player integer X from record +$04.
00:E674  16  16   LDA $A4CB,X
00:E677  16  16   STA $08           ; Set player integer Y from record +$06.
00:E679  16  16   PLP               ; Restore the caller's widths.
```

### 00:E67A

Return to the transfer handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:E67A   8   8   RTL               ; Return with player direct page still selected until the caller restores it.
```

### 00:E67B

Separate deferred minimum-Y service.

```asm
; Source    M   X   Instruction       Interpretation
00:E67B   8   8   PHP
00:E67C   8   8   SEP #$20
00:E67E   8   8   REP #$10
00:E680   8  16   JSR $E690         ; Re-read the current record when this separate service runs.
00:E683   8  16   REP #$20
00:E685  16  16   LDA $A4D9,X       ; Use stored minimum Y at record +$14. Points 1 and 2 contain 512 and 1024, respectively.
00:E688  16  16   STA $1E6A         ; Update the first minimum-Y word.
00:E68B  16  16   STA $1E78         ; Update the companion word.
00:E68E  16  16   PLP               ; Restore the incoming status.
```

### 00:E68F

Return from the deferred bounds update.

```asm
; Source    M   X   Instruction       Interpretation
00:E68F   8   8   RTL               ; The player-side byte-width call is catalogued separately in the checkpoint loader review.
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/levels/native-spatial-triggers.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`
- `XSharp.Bosses.X2/Module.cs`
- `docs/bosses/encounters/X2-MagnaCentipede.md`
- `docs/bosses/encounters/X2-MorphMoth.md`
- `docs/bosses/encounters/X2-WheelGator.md`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/X2.md`

## Open questions

- All nine selectors have static producers, conditioned on placement admission, free slots, overlap, contact flags and continued scheduling. No controller run verifies that every pad can be approached or that a particular rematch always spawns.
- The 12.xlevel entities list lacks these nine pad placements. XSharp.Bosses.X2/Module.cs handles stage 12 for Overdrive Ostrich but explicitly excludes that stage or requires an ordinary stage for the other seven bodies. These findings concern this package and registration code only.
- The meaning of the special $14 mask for selector 1 beyond its two tested bits, the blocked-pad service at $2A:A811 and the external setup calls for checkpoint 9 are not resolved. Coordinate and mask associations identify expected rooms, not a guarantee of runtime ownership.
