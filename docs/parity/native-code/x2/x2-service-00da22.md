# X2 — Type 3 defaults, resource lookup and slot reuse

X2 USA $00:DA22 initializes an existing actor in byte mode. It neither allocates its slot nor supplies HP. Actor ID selects a two-byte assembly and graphics record in bank $06. The graphics byte selects two independently populated WRAM bytes for the slot. For stage $04, resource set $05, the two records at $2A:B869 and $2A:B86F resolve to graphics keys $5E and $5D. The latter supplies $00 and $29 to Flame Stag at +$18 and +$11 if the resource values remain intact. The actor immediately replaces the phase, saves the masked attributes and clears HP for its later refill. Local retirement clears only three words. A separate bulk reset clears a much wider region including all fifteen type 3 records. This is static evidence from the matched X2 image.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 record at D | +$00 | 1 | Activity byte. Zero skips normal dispatch. A bulk-reset caller explicitly sets slot $0D18 active, while local retirement clears activity and phase together. | `00:D1C9`, `00:DB5E`, `00:8BFA` |
| Type 3 record at D | +$01 | 1 | Phase. Common initialization sets two. Each of the four reviewed bosses returns to zero in its own setup. | `00:DA24`, `04:BF01`, `04:B82F`, `29:9B08`, `29:A2C6`, `00:DB5E` |
| Type 3 record at D | +$02 | 2 | Action and substep bytes. Common initialization leaves both alone, local retirement clears them together and Flame Stag supplies $04,$00. | `04:BF05`, `04:BF07`, `00:DB60` |
| Type 3 record at D | +$0A | 1 | Actor ID. The dispatcher uses 2*ID while common defaults use 2*(ID-1), both with byte arithmetic. | `00:D221`, `00:DA2A`, `00:8BFF` |
| Type 3 record at D | +$0E | 2 | Visibility and animation bytes. Normal dispatch clears visibility bit 7, while retirement clears the pair. | `00:D21F`, `00:DB62` |
| Type 3 record at D | +$11 | 1 | Copied attributes from $7F:8300 + graphics key. Flame Stag immediately saves only bits 1 through 3 at +$36. | `00:DA42`, `04:BF09`, `04:BF0D` |
| Type 3 record at D | +$16 | 1 | Assembly selector from the first byte of the actor table pair. | `00:DA32` |
| Type 3 record at D | +$18 | 1 | Low tile index copied from $7F:8200 + graphics key. | `00:DA3C` |
| Type 3 record at D | +$1A | 2 | Horizontal velocity, in subpixels per update. The common setup resets the full word. | `00:DA48` |
| Type 3 record at D | +$1C | 2 | Vertical velocity, in subpixels per update. The common setup resets the full word. | `00:DA4A` |
| Type 3 record at D | +$1E | 2 | Acceleration word cleared together with both velocities. | `00:DA4C` |
| Type 3 record at D | +$26 | 1 | Contact damage. Flame Stag explicitly supplies two after the helper. | `04:BF11` |
| Type 3 record at D | +$27 | 1 | HP byte. All four callers clear it explicitly. Neither common setup nor the local retirement stores initialize it. | `04:BF13`, `04:B839`, `29:9B12`, `29:A2D0` |
| Type 3 record at D | +$28 | 1 | Default receiver row three. Agile and Serges override it with seven and nine during setup. | `00:DA28`, `04:B83F`, `29:9B18` |
| Type 3 record at D | +$30 | 1 | Receiver disable byte cleared by common setup and explicitly by Flame Stag. | `00:DA44`, `04:BF1D` |
| Bank $06 actor pair table | $A34D + 2*(ID-1) | 2 | Assembly selector and graphics key, each one byte. No pointer indirection here. IDs $36, $38, $56 and $5A use offsets $6A, $6E, $AA and $B2. | `00:DA2F`, `00:DA34` |
| WRAM bank $7F | $8000 + 2*key | 2 | Source address word used when creating entries. The transfer source bank is supplied separately as $7F. | `00:AE27`, `00:AEA1`, `00:AEAF` |
| WRAM bank $7F | $8200 + key | 1 | First 256-byte lookup array, indexed by an unscaled graphics key. The loader writes the low byte of the destination word shifted right four bits. | `00:AEF4`, `00:DA38` |
| WRAM bank $7F | $8300 + key | 1 | Second 256-byte lookup array. The loader combines the upper four destination bits, final resource byte shifted right three and $20. Key $0A gets a separate final override. | `00:AD96`, `00:ADAC`, `00:ADBE`, `00:DA3E` |
| WRAM mirror | $1FAD | 1 | Stage number used as a word-directory index. Stage $0C skips this explicit Flame Stag request. | `08:E2DF`, `00:AD51` |
| WRAM mirror | $1F18 | 1 | Resource set number within the stage. Flame Stag requests five when the stage is not $0C. | `04:BEF0`, `00:AD48` |
| WRAM mirror | $0040 | 2 | Task status at offset $10. The request first stores byte $10 and then word $0101. The actor waits on the low byte. The resource task clears that byte on completion. | `04:BEF8`, `00:AD2D`, `00:81A8`, `00:810A`, `00:813D`, `00:ADC2` |
| WRAM mirror | $0042 | 2 | Entry address for task offset $10. The scheduler's indirect jump uses program bank zero and the word stored here. | `00:AD28`, `00:81A3`, `00:8145` |
| Bank $2A stage directory | $B2D4 + 2*stage | 2 | Relative byte offset of a stage's set directory. Stage 4 uses $0092, selecting $B366. Each set entry is itself a word relative to the same $B2D4 base. | `00:AD59`, `00:AD5D`, `00:AD60` |
| Six-byte resource record in bank $2A | +$00 | 1 | Graphics key copied to $98. A single $FF here terminates the list. The stage 4 set 5 list ends at $2A:B875. | `00:AD66`, `00:AD6B`, `00:AD6D` |
| Six-byte resource record in bank $2A | +$01 | 2 | Little-endian destination. Value $8000 bypasses queue preparation while still computing both lookup bytes. | `00:AD79`, `00:AD7E`, `00:AE2F`, `00:AEEC` |
| Six-byte resource record in bank $2A | +$03 | 2 | Word assembled in Y for $01:8000. The $5D record passes $00FA. | `00:AD86`, `00:AD8A`, `00:AD8D` |
| Six-byte resource record in bank $2A | +$05 | 1 | Low-byte argument for $01:8000. Shifting this value right by three also contributes to the copied attributes. | `00:AD8F`, `00:AD92`, `00:AD96` |
| Resource direct page $0000 | +$48 | 2 | Destination copied from the current record and retained while queue entries are built. | `00:AD7C`, `00:AD81`, `00:AE2D`, `00:AEEC` |
| Resource direct page $0000 | +$4A | 1 | High part of the shifted destination, subsequently ORed with the final record byte shifted right three. | `00:AEF9`, `00:AD96`, `00:ADA8` |
| Resource direct page $0000 | +$98 | 1 | Graphics key shared by the two publishing paths. The 16-bit reads mask the adjoining byte. | `00:AD6D`, `00:AE20`, `00:AEE6`, `00:ADA5` |
| Resource direct page $0000 | +$A4 | 1 | Queue byte cursor, incremented by eight per published record. This path does not test a separate entry-count limit. | `00:AE3F`, `00:AE5E`, `00:AECF`, `00:AEE2` |
| Resource direct page $0000 | +$F0 | 2 | Accumulated transfer length in bytes, added to the source address word before each queue write. | `00:AE45`, `00:AE9F`, `00:AEA9` |
| WRAM mirror | $1F38 | 1 | Unsigned load counter. Wait if already at least $40, then add the descriptor count shifted right once. | `00:AE51`, `00:AE6D`, `00:AE85`, `00:AE88` |
| Bank $2A transfer directory | $FB02 + 2*key | 2 | Byte offset relative to $FB02. The $5D entry is $0397 at $FBBC, selecting $FE99. Two-byte descriptors may have a preceding $FF yield marker. Bit 7 of byte 1 terminates the list. | `00:AE37`, `00:AE3B`, `00:AE63`, `00:AE7A`, `00:AEB7`, `00:AEBA` |
| Queue record at $0500 + X | +$00 | 1 | Entry marker set to $80. | `00:AE7D` |
| Queue record at $0500 + X | +$01 | 2 | Low destination byte from the set record. High byte is the original high byte plus the low seven bits of the descriptor adjustment. | `00:AEB4`, `00:AEC1`, `00:AEDB` |
| Queue record at $0500 + X | +$03 | 2 | Transfer length in bytes, sixteen times the descriptor count. | `00:AE97` |
| Queue record at $0500 + X | +$05 | 3 | Source low word plus fixed bank $7F. Earlier entry lengths advance the source word. | `00:AEA1`, `00:AEAF` |
| Bulk reset range in bank $00 | $09D8 | 5534 | $0ACF zero words covering $09D8 through $1F75 inclusive. The type 3 pool at $0D18 through $10D7 lies entirely inside this larger region. | `00:DA5F`, `00:DA62`, `00:DA65`, `00:DA6B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Normal active-record dispatch. |
| `00:FBFE` | `72 FD` | `00` | `00:FD72` | `00:D225` | Event $38 entry at $FB8E plus twice the ID in program bank $00. |
| `00:FD73` | `8F BE 04` | encoded | `04:BE8F` | `00:FD72` | Long entry for the role dispatcher. |
| `04:BE98` | `9E BE` | `04` | `04:BE9E` | `04:BE94` | Role zero selects the body in the program bank. |
| `04:BEA3` | `A9 BE` | `04` | `04:BEA9` | `04:BEA0` | Mode zero leads to the step table. |
| `04:BEB0` | `F8 BE` | `04` | `04:BEF8` | `04:BEAB` | Step $02 selects the wait for resource publication. |
| `04:BEE9` | `DF E2 08` | encoded | `08:E2DF` | `04:BEE8` | Stage $0C comparison for the explicit request. |
| `04:BEF4` | `18 AD 00` | encoded | `00:AD18` | `04:BEF3` | Schedule the set selected by the body. |
| `04:BEFE` | `22 DA 00` | encoded | `00:DA22` | `04:BEFD` | Flame Stag, ID $38. The following instruction immediately resets phase. |
| `04:B82C` | `22 DA 00` | encoded | `00:DA22` | `04:B82B` | Agile, ID $36. The caller replaces row three with seven. |
| `29:9B05` | `22 DA 00` | encoded | `00:DA22` | `29:9B04` | Serges, ID $56. The caller replaces row three with nine. |
| `29:A2BF` | `22 DA 00` | encoded | `00:DA22` | `29:A2BE` | Violen, ID $5A, uses the same common entry. |
| `00:AD19` | `1C AD` | `00` | `00:AD1C` | `00:AD18` | Local request bridge in bank zero. |
| `00:AD29` | `38 AD` | `00` | `00:AD38` | `00:AD28` | Immediate callback address in A. The helper stores it in $0042 and $00:8145 later uses that RAM word in program bank zero. |
| `00:AD31` | `A0 81` | `00` | `00:81A0` | `00:AD30` | Task registration helper with X equal to $10. |
| `00:AD70` | `3F B2` | `00` | `00:B23F` | `00:AD6F` | Request processing for the current graphics key. |
| `00:AD73` | `C9 AD` | `00` | `00:ADC9` | `00:AD72` | Yield while the per-key subtask is pending. |
| `00:AD84` | `17 AE` | `00` | `00:AE17` | `00:AD83` | Build transfer records and publish the low tile byte. |
| `00:AD9E` | `00 80 01` | encoded | `01:8000` | `00:AD9D` | Separate resource service with DBR $06 and word indexes. |
| `00:ADCF` | `5F 81` | `00` | `00:815F` | `00:ADCE` | Scheduler yield with caller context on the task stack. |
| `00:AE35` | `E4 AE` | `00` | `00:AEE4` | `00:AE34` | Bypass transfer generation for $8000 while retaining publication. |
| `00:AE4F` | `E4 AE` | `00` | `00:AEE4` | `00:AE4E` | Bypass transfer generation for a zero initial descriptor. |
| `00:8BF5` | `51 DA 00` | encoded | `00:DA51` | `00:8BF4` | Long call to the bulk reset before manually activating a slot. |
| `00:DA52` | `55 DA` | `00` | `00:DA55` | `00:DA51` | Local entry for the broad memory clear. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the normal ROM data bank after boot cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Force both widths to eight bits before pushing a single bank byte.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. The actor initializer uses this bank for absolute table reads.
```

### 00:D1C1

Show how the normal pass selects a direct page and prepares byte-mode actor code.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at the first type 3 record in low WRAM.
00:D1C6  16   8   TCD               ; Use the slot base as D.
00:D1C7  16   8   SEP #$30          ; Force byte accumulator and indexes even on subsequent visits.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; A zero activity byte skips the actor even if its phase is nonzero.
00:D1CD   8   8   JSR $D211         ; Pass the current D to the actor dispatcher.
```

### 00:D1D0

Advance by one record in the ordinary slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A change in the shared scan flag redirects to the alternate path.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance D by $40 bytes per slot through the accumulator.
00:D1DB  16   8   CMP #$10D8        ; The exclusive limit $10D8 allows fifteen records beginning at $0D18.
00:D1DE  16   8   BCC $00:D1C6      ; Continue by installing the next direct page.
00:D1E0  16   8   SEP #$30          ; Restore both byte widths before returning.
00:D1E2   8   8   RTS
```

### 00:D211

Distinguish dispatch indexing by ID from graphics indexing by ID minus one.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Preserve the current X pixel word in the slot.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Preserve Y before actor-specific initialization.
00:D21B  16   8   SEP #$20          ; Return A to eight bits. X is already byte-sized from the slot pass.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the visibility byte.
00:D221   8   8   LDA $0A           ; Use the actor ID directly for dispatch.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; The program-bank table is indexed by twice the ID. For $38 the word is at $00:FBFE.
```

### 00:FD72

Follow the actor $38 dispatch stub.

```asm
; Source    M   X   Instruction       Interpretation
00:FD72   8   8   JSL $04BE8F       ; Call the Flame Stag role dispatcher with the slot direct page and byte registers.
00:FD76   8   8   RTS               ; Return to the normal slot pass.
```

### 04:BE8F

Route Flame Stag role zero to the body.

```asm
; Source    M   X   Instruction       Interpretation
04:BE8F   8   8   LDA $0B
04:BE91   8   8   AND #$7F          ; Mask the role's high bit before indexing words by even offset.
04:BE93   8   8   TAX
04:BE94   8   8   JSR ($BE98,X)     ; Role zero selects the body in bank $04.
04:BE97   8   8   RTL               ; Return to the dispatch stub.
```

### 04:BE9E

Select the actor's own mode.

```asm
; Source    M   X   Instruction       Interpretation
04:BE9E   8   8   LDX $01           ; Read the phase byte used by the common initializer.
04:BEA0   8   8   JMP ($BEA3,X)     ; Phase zero selects the admission and loading sequence.
```

### 04:BEA9

Identify the waiting step that consumes the defaults.

```asm
; Source    M   X   Instruction       Interpretation
04:BEA9   8   8   LDX $02           ; Read the step offset independently of the phase.
04:BEAB   8   8   JMP ($BEAE,X)     ; Step $02 selects the busy check. The actor subsequently replaces it with $04.
```

### 04:BEE8

Follow the conditional resource request before Flame Stag initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:BEE8   8   8   JSL $08E2DF       ; Compare the stage with $0C, preserving the byte widths.
04:BEEC   8   8   BEQ $04:BEF7      ; Stage $0C skips the explicit request. Stage $04 takes the request path.
04:BEEE   8   8   LDA #$05
04:BEF0   8   8   STA $1F18         ; On the request path set the resource selector to $05.
04:BEF3   8   8   JSL $00AD18       ; Schedule the loader. This does not initialize the actor synchronously.
04:BEF7   8   8   RTS               ; Return to the body dispatcher. The waiting step branches here while busy.
```

### 08:E2DF

Establish the condition for the explicit stage request.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD         ; Read the stage byte in the global WRAM mirror.
08:E2E2   8   8   CMP #$0C          ; The return preserves Z from comparison with $0C.
08:E2E4   8   8   RTL
```

### 04:BEF8

Wait for resources and override selected common defaults in the same update.

```asm
; Source    M   X   Instruction       Interpretation
04:BEF8   8   8   LDA $0040         ; Read the absolute busy byte. D still addresses the actor.
04:BEFB   8   8   BNE $04:BEF7      ; Return if a request is pending.
04:BEFD   8   8   JSL $00DA22       ; Invoke the common type 3 defaults with byte A and X.
04:BF01   8   8   STZ $01           ; Replace common phase $02 with $00.
04:BF03   8   8   LDA #$04
04:BF05   8   8   STA $02           ; Choose entrance step $04.
04:BF07   8   8   STZ $03           ; Clear its substep.
04:BF09   8   8   LDA $11
04:BF0B   8   8   AND #$0E
04:BF0D   8   8   STA $36           ; Preserve attribute bits 1 through 3. For a loaded $29 this stores $08.
04:BF0F   8   8   LDA #$02
04:BF11   8   8   STA $26           ; The caller supplies contact damage two.
04:BF13   8   8   STZ $27           ; The caller clears HP before its own refill.
04:BF15   8   8   STZ $35           ; Clear the local flash timer.
04:BF17   8   8   STZ $3E           ; Clear one byte of local state.
04:BF19   8   8   LDA #$06
04:BF1B   8   8   STA $12           ; Set the local byte at +$12 to $06.
04:BF1D   8   8   STZ $30           ; Enable the receiver, repeating the common clear.
```

### 00:DA22

Apply the type 3 defaults to the selected live record.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02          ; Byte entry is required. The immediate contains a single byte before STA $01.
00:DA24   8   8   STA $01           ; Set the phase to $02 without touching activity, the action or its substep.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set the initial receiver row to $03. Callers may override it immediately.
00:DA2A   8   8   LDA $0A           ; Read the ID from the current direct page.
00:DA2C   8   8   DEC A             ; One-based lookup for this table only.
00:DA2D   8   8   ASL A             ; Two bytes per record. The byte arithmetic wraps, with no range check here.
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Read the assembly selector in DBR $06. For ID $38 the address is $06:A3BB.
00:DA32   8   8   STA $16           ; Install the first record byte directly.
00:DA34   8   8   LDA $A34E,X       ; Read its neighbor, a graphics key. For $38 the key is $5D.
00:DA37   8   8   TAX               ; Replace X with the unscaled key, no longer the record offset.
00:DA38   8   8   LDA $7F8200,X     ; Read the published low tile index by key.
00:DA3C   8   8   STA $18           ; Copy it to the current slot.
00:DA3E   8   8   LDA $7F8300,X     ; Read the companion attribute byte at the same index.
00:DA42   8   8   STA $11           ; Copy attributes for the actor to refine.
00:DA44   8   8   STZ $30           ; Clear the receiver disable byte.
00:DA46   8   8   REP #$20          ; Widen A only. The index width remains eight bits.
00:DA48  16   8   STZ $1A           ; Clear the full X velocity word.
00:DA4A  16   8   STZ $1C           ; Clear the full Y velocity word.
00:DA4C  16   8   STZ $1E           ; Clear the acceleration word. HP, contact damage and the position words are untouched.
00:DA4E  16   8   SEP #$20          ; Return to byte A. X retains the resource key.
00:DA50   8   8   RTL               ; Return without allocating, freeing or zeroing the remainder of the slot.
```

### 04:B82B

Inspect the overrides in the original roaming Hunter slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B82B   8   8   JSL $00DA22       ; ID $36 selects pair $43,$49 at $06:A3B7.
04:B82F   8   8   STZ $01           ; Replace the common phase with zero.
04:B831   8   8   LDA #$06
04:B833   8   8   STA $02           ; Set the local step to $06.
04:B835   8   8   LDA #$02
04:B837   8   8   STA $12           ; Set +$12 to two.
04:B839   8   8   STZ $27           ; Clear the health byte.
04:B83B   8   8   STZ $34           ; Clear local state.
04:B83D   8   8   LDA #$07
04:B83F   8   8   STA $28           ; Replace receiver row three with seven.
```

### 29:9B04

Check the override in the separate Serges body.

```asm
; Source    M   X   Instruction       Interpretation
29:9B04   8   8   JSL $00DA22       ; ID $56 selects pair $7C,$7E at $06:A3F7.
29:9B08   8   8   STZ $01           ; Replace the default phase with zero.
29:9B0A   8   8   LDA #$02
29:9B0C   8   8   STA $02           ; Set step two.
29:9B0E   8   8   LDA #$02
29:9B10   8   8   STA $12           ; Set +$12 to two.
29:9B12   8   8   STZ $27           ; Clear the health byte.
29:9B14   8   8   STZ $34           ; Clear local state.
29:9B16   8   8   LDA #$09
29:9B18   8   8   STA $28           ; Replace receiver row three with nine.
```

### 29:A2BE

Check the Violen body's use of the same service.

```asm
; Source    M   X   Instruction       Interpretation
29:A2BE   8   8   JSL $00DA22       ; ID $5A selects pair $72,$4E at $06:A3FF.
29:A2C2   8   8   JSL $08DCDD       ; Call a separate setup routine before phase override.
29:A2C6   8   8   STZ $01           ; Replace phase two with zero.
29:A2C8   8   8   LDA #$02
29:A2CA   8   8   STA $02           ; Set local step two.
29:A2CC   8   8   LDA #$02
29:A2CE   8   8   STA $12           ; Set +$12 to two.
29:A2D0   8   8   STZ $27           ; Clear HP. A later receiver choice is not established by this prefix.
```

### 00:AD18

Bridge the long request to the local loader scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:AD18   8   8   JSR $AD1C         ; Schedule deferred resource processing.
00:AD1B   8   8   RTL
```

### 00:AD1C

Publish the callback address with an independent direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:AD1C   8   8   PHX
00:AD1D   8   8   PHY
00:AD1E   8   8   PHP               ; Save byte register widths before changing A and D.
00:AD1F   8   8   PHD
00:AD20   8   8   REP #$20
00:AD22  16   8   SEP #$10
00:AD24  16   8   LDA #$0000
00:AD27  16   8   TCD               ; Use direct page zero for the request record.
00:AD28  16   8   LDA #$AD38        ; Put the callback address $AD38 in A. The bank-zero task dispatcher supplies the bank.
00:AD2B  16   8   LDX #$10          ; Select task offset $10, so $30,X and $32,X are $0040 and $0042.
00:AD2D  16   8   STX $0040         ; Write $10 to the status byte before the request helper replaces the status word with $0101.
00:AD30  16   8   JSR $81A0         ; Submit the task with 16-bit A and 8-bit indexes.
00:AD33  16   8   PLD               ; Restore the body direct page.
00:AD34  16   8   PLP               ; Restore caller status before pulling the byte indexes.
```

### 00:AD35

Finish returning from the actor's request.

```asm
; Source    M   X   Instruction       Interpretation
00:AD35   8   8   PLY               ; The saved actor context uses byte indexes.
00:AD36   8   8   PLX
00:AD37   8   8   RTS               ; Return to the long-call wrapper.
```

### 00:81A0

Install the task entry and pending status.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0  16   8   PHP               ; Preserve the caller's widths.
00:81A1  16   8   REP #$20
00:81A3  16   8   STA $32,X         ; Store the low word of the program-bank callback at $0042 for offset $10.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Arm its status word at $0040 with $0101. The actor polls the low byte.
00:81AA  16   8   PLP               ; Restore the incoming 16-bit A and 8-bit indexes for this caller.
```

### 00:81AB

Return after restoring request context.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB  16   8   RTS               ; Resume the scheduling caller.
```

### 00:810A

Check the task status before the first call.

```asm
; Source    M   X   Instruction       Interpretation
00:810A   8   8   LDA $30,X         ; Read the low status byte at $0040 for offset $10.
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; Status one selects a fresh entry at $00:8139.
```

### 00:8139

Enter a ready task using its stack and program-bank callback.

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Publish the selected task index.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X         ; Mark the task running with status three.
00:813F   8   8   LDA $37,X         ; Assemble the stack high byte via XBA.
00:8141   8   8   XBA
00:8142   8   8   LDA $36,X         ; Load the stack low byte.
00:8144   8   8   TCS               ; Switch to the selected task's stack.
00:8145   8   8   JMP ($0032,X)     ; At index $10 the indirect operand is the RAM word at $0042, populated with $AD38. The program bank stays $00.
```

### 00:AD38

Resolve stage and resource selector through two bank-$2A relative directories.

```asm
; Source    M   X   Instruction       Interpretation
00:AD38   8   8   REP #$30          ; The scheduler enters with byte registers. Force both to 16 bits here.
00:AD3A  16  16   LDA #$0000
00:AD3D  16  16   TCD               ; Use direct page zero throughout resource processing.
00:AD3E  16  16   PEA $062A         ; Push $06 and $2A with the low byte at the stack top. The final PLB selects $06.
00:AD41  16  16   PLB               ; Set DBR to $2A for both relative directories and resource records.
00:AD42  16  16   STZ $F9           ; Clear a scratch word.
00:AD44  16  16   STZ $48           ; Clear the destination word.
00:AD46  16  16   STZ $49           ; The overlapping word clear also clears $4A.
00:AD48  16  16   LDA $1F18         ; Load the low-byte set selector from global memory.
00:AD4B  16  16   AND #$00FF
00:AD4E  16  16   ASL A
00:AD4F  16  16   STA $00           ; Store two times the set selector as a byte offset.
00:AD51  16  16   LDA $1FAD         ; Load the low-byte stage number.
00:AD54  16  16   AND #$00FF
00:AD57  16  16   ASL A
00:AD58  16  16   TAX
00:AD59  16  16   LDA $B2D4,X       ; Stage $04 uses $2A:B2DC, whose word $0092 points to the directory at $2A:B366 relative to $B2D4.
00:AD5C  16  16   CLC
00:AD5D  16  16   ADC $00           ; Add the set's byte offset. Selector $05 gives $009C.
00:AD5F  16  16   TAX
00:AD60  16  16   LDA $B2D4,X       ; Read the second relative word at $2A:B370 for this case, yielding $0595.
00:AD63  16  16   TAX
00:AD64  16  16   SEP #$20          ; Narrow A while retaining word indexes for the record offset.
00:AD66   8  16   LDA $B2D4,X       ; The first record for that set is at $2A:B869. The next is six bytes later.
00:AD69   8  16   CMP #$FF
00:AD6B   8  16   BEQ $00:ADBC      ; A leading $FF ends the set. No record-count bound is tested here.
```

### 00:AD6D

Run the per-key request and publish the attribute byte after preparing the transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:AD6D   8  16   STA $98           ; Retain the graphics key. For stage 4 set 5 the keys are $5E and then $5D.
00:AD6F   8  16   JSR $B23F         ; Start a separate request for this key. Its helper preserves X, Y and caller flags.
00:AD72   8  16   JSR $ADC9         ; Yield to the task scheduler through a data-bank wrapper.
00:AD75   8  16   LDA $F5
00:AD77   8  16   BNE $00:AD72      ; Wait until the subtask's byte at $F5 is clear.
00:AD79   8  16   LDA $B2D5,X
00:AD7C   8  16   STA $48           ; Copy record byte 1 into the destination low byte.
00:AD7E   8  16   LDA $B2D6,X
00:AD81   8  16   STA $49           ; Copy byte 2 into the high byte. The $5D record supplies $1000.
00:AD83   8  16   JSR $AE17         ; Build the transfer entries if needed and publish $7F:8200 + key.
00:AD86   8  16   LDA $B2D8,X       ; Assemble record bytes 3 and 4 into Y, high byte first via XBA.
00:AD89   8  16   XBA
00:AD8A   8  16   LDA $B2D7,X
00:AD8D   8  16   TAY
00:AD8E   8  16   PHX               ; Protect the current record offset before changing X.
00:AD8F   8  16   LDA $B2D9,X       ; Read record byte 5. Its low byte is passed to the helper through X.
00:AD92   8  16   TAX
00:AD93   8  16   LSR A
00:AD94   8  16   LSR A
00:AD95   8  16   LSR A
00:AD96   8  16   TSB $4A           ; OR that byte shifted right three with the high part of the computed tile index at $4A.
00:AD98   8  16   PHB
00:AD99   8  16   LDA #$06
00:AD9B   8  16   PHA
00:AD9C   8  16   PLB               ; Select data bank $06 temporarily.
00:AD9D   8  16   JSL $018000       ; Call the resource helper with a word Y, word X and byte A. Its entry masks X to the low byte.
00:ADA1   8  16   PLB               ; Restore DBR $2A.
00:ADA2   8  16   LDA #$00
00:ADA4   8  16   XBA               ; Arrange a zero high byte before TAX so only the graphics key selects the output.
00:ADA5   8  16   LDA $98
00:ADA7   8  16   TAX
00:ADA8   8  16   LDA $4A
00:ADAA   8  16   ORA #$20          ; Set bit 5 in addition to the previously combined bits.
00:ADAC   8  16   STA $7F8300,X     ; Store the attribute byte in the second per-key array. For $5D, $01 OR $08 OR $20 gives $29.
00:ADB0   8  16   PLX               ; Recover the record offset.
00:ADB1   8  16   INX
00:ADB2   8  16   INX
00:ADB3   8  16   INX
00:ADB4   8  16   INX
00:ADB5   8  16   INX
00:ADB6   8  16   INX               ; The six increments advance to the next record.
00:ADB7   8  16   JSR $ADC9         ; Yield after each record.
00:ADBA   8  16   BRA $00:AD66      ; Repeat the leading-key test with A still byte-sized.
```

### 00:ADBC

Release the waiting actor after publishing all records.

```asm
; Source    M   X   Instruction       Interpretation
00:ADBC   8  16   LDA #$04
00:ADBE   8  16   STA $7F830A       ; Force attributes for key $0A to $04 on completion.
00:ADC2   8  16   STZ $0040         ; Clear the status byte the actor checks at $04:BEF8.
00:ADC5   8  16   PLB               ; Pull the remaining $06 byte from the PEA at entry.
00:ADC6   8  16   JMP $8157         ; Transfer to the scheduler's task completion path.
```

### 00:ADC9

Yield while preserving the resource table's bank.

```asm
; Source    M   X   Instruction       Interpretation
00:ADC9   8  16   PHB               ; Save DBR $2A on the task stack.
00:ADCA   8  16   LDA #$06
00:ADCC   8  16   PHA
00:ADCD   8  16   PLB               ; Use DBR $06 for the shared scheduler.
00:ADCE   8  16   JSR $815F         ; Yield with byte accumulator and word indexes. The resumed task restores its saved status before pulling indexes.
00:ADD1   8  16   PLB               ; Restore the resource bank before returning.
00:ADD2   8  16   RTS
```

### 00:AE17

Read the resource key and detect a record that needs no transfer entries.

```asm
; Source    M   X   Instruction       Interpretation
00:AE17   8  16   PHX               ; Preserve the 16-bit set record offset.
00:AE18   8  16   PHY
00:AE19   8  16   PHD               ; Save D before forcing direct page zero.
00:AE1A   8  16   REP #$20
00:AE1C  16  16   LDA #$0000
00:AE1F  16  16   TCD
00:AE20  16  16   LDA $98
00:AE22  16  16   AND #$00FF        ; Mask the key to a byte before doubling it.
00:AE25  16  16   ASL A
00:AE26  16  16   TAX
00:AE27  16  16   LDA $7F8000,X     ; Load the per-key word at $7F:8000 + 2*key.
00:AE2B  16  16   STA $EE           ; Keep the source offset for later queue entries.
00:AE2D  16  16   LDA $48
00:AE2F  16  16   CMP #$8000        ; A destination of $8000 skips transfer setup. This is the stage 4 set 5 record for key $5E.
00:AE32  16  16   BNE $00:AE37      ; The next record, key $5D with $1000, takes the ordinary path.
00:AE34  16  16   JMP $AEE4         ; Still publish the per-key result. This edge reaches REP at $00:AEE4 with word A.
```

### 00:AE37

Resolve the bank-local transfer description and initialize queue state.

```asm
; Source    M   X   Instruction       Interpretation
00:AE37  16  16   LDA $FB02,X       ; Use DBR $2A with the doubled key. At $2A:FBBC the word for $5D is $0397.
00:AE3A  16  16   CLC
00:AE3B  16  16   ADC #$FB02        ; Offset is relative to $FB02, giving $2A:FE99 for $5D.
00:AE3E  16  16   TAY               ; Use Y as the 16-bit descriptor cursor.
00:AE3F  16  16   LDA $A4
00:AE41  16  16   AND #$00FF
00:AE44  16  16   TAX               ; Use the low byte of $A4 as the queue byte offset in X.
00:AE45  16  16   STZ $F0           ; Begin with zero bytes consumed.
00:AE47  16  16   SEP #$20
00:AE49   8  16   LDA $0000,Y       ; Read the first descriptor byte.
00:AE4C   8  16   BNE $00:AE51      ; A nonzero first byte begins the capacity checks.
00:AE4E   8  16   JMP $AEE4         ; A zero first byte skips queue writes but retains the publication path.
```

### 00:AE51

Throttle the next transfer entry by the current load counter.

```asm
; Source    M   X   Instruction       Interpretation
00:AE51   8  16   LDA $1F38
00:AE54   8  16   CMP #$40
00:AE56   8  16   BCC $00:AE63      ; Continue when $1F38 is unsigned below $40. This checks the old value before adding the next entry.
00:AE58   8  16   JSR $ADC9         ; Yield when at or above the threshold.
00:AE5B   8  16   LDA #$00
00:AE5D   8  16   XBA
00:AE5E   8  16   LDA $A4
00:AE60   8  16   TAX               ; Reload X from the current queue cursor with zero high byte.
00:AE61   8  16   BRA $00:AE51      ; Check the new load before consuming the same descriptor.
```

### 00:AE63

Honor a forced yield marker within the descriptor stream.

```asm
; Source    M   X   Instruction       Interpretation
00:AE63   8  16   LDA $0000,Y
00:AE66   8  16   CMP #$FF          ; Check the leading byte for $FF.
00:AE68   8  16   BNE $00:AE7B      ; A normal entry starts immediately.
00:AE6A   8  16   JSR $ADC9         ; A marker forces at least one yield even below the counter threshold.
00:AE6D   8  16   LDA $1F38
00:AE70   8  16   CMP #$40
00:AE72   8  16   BCS $00:AE6A      ; Keep yielding while the byte counter is at least $40.
00:AE74   8  16   LDA #$00
00:AE76   8  16   XBA
00:AE77   8  16   LDA $A4
00:AE79   8  16   TAX               ; Recover the queue cursor.
00:AE7A   8  16   INY               ; Skip exactly the one-byte marker before consuming the descriptor.
```

### 00:AE7B

Build an eight-byte queue entry for each two-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:AE7B   8  16   LDA #$80
00:AE7D   8  16   STA $0500,X       ; Write entry flag $80.
00:AE80   8  16   LDA $0000,Y
00:AE83   8  16   LSR A             ; Shift the descriptor count right once for the load budget.
00:AE84   8  16   CLC
00:AE85   8  16   ADC $1F38
00:AE88   8  16   STA $1F38         ; Accumulate the contribution in a single byte.
00:AE8B   8  16   LDA $0000,Y
00:AE8E   8  16   REP #$20
00:AE90  16  16   AND #$00FF        ; Zero-extend that same count for the byte length computation.
00:AE93  16  16   ASL A
00:AE94  16  16   ASL A
00:AE95  16  16   ASL A
00:AE96  16  16   ASL A
00:AE97  16  16   STA $0503,X       ; Store count times sixteen as the transfer length. The $5D list specifies seven 1024-byte entries and a final 864-byte entry.
00:AE9A  16  16   STA $00           ; Retain the length for the next source address.
00:AE9C  16  16   LDA $EE
00:AE9E  16  16   CLC
00:AE9F  16  16   ADC $F0           ; Add the cumulative length to the source offset in 16 bits.
00:AEA1  16  16   STA $0505,X       ; Write the source low word.
00:AEA4  16  16   LDA $F0
00:AEA6  16  16   CLC
00:AEA7  16  16   ADC $00
00:AEA9  16  16   STA $F0           ; Increment the cumulative byte length.
00:AEAB  16  16   SEP #$20
00:AEAD   8  16   LDA #$7F
00:AEAF   8  16   STA $0507,X       ; The transfer source bank is always $7F on this path.
00:AEB2   8  16   LDA $48
00:AEB4   8  16   STA $0501,X       ; Write the low destination byte from the parent record.
00:AEB7   8  16   LDA $0001,Y       ; Read descriptor byte 1. Its high bit marks the last entry.
00:AEBA   8  16   BMI $00:AED4      ; Final entries branch to $00:AED4. The $5D description ends with $36,$EE.
00:AEBC   8  16   AND #$7F
00:AEBE   8  16   CLC
00:AEBF   8  16   ADC $49
00:AEC1   8  16   STA $0502,X       ; Store (descriptor[1] & $7F) plus the high destination byte.
00:AEC4   8  16   REP #$21          ; Clear carry and widen A for cursor arithmetic.
00:AEC6  16  16   INY
00:AEC7  16  16   INY               ; Advance Y by two across the two increments.
00:AEC8  16  16   TXA
00:AEC9  16  16   ADC #$0008
00:AECC  16  16   TAX               ; Move X by eight, the size of a queue entry.
00:AECD  16  16   SEP #$20
00:AECF   8  16   STA $A4           ; Publish the low byte of the updated queue offset.
00:AED1   8  16   JMP $AE51         ; Check capacity before another descriptor.
```

### 00:AED4

Finish the last transfer entry without taking the loop back edge.

```asm
; Source    M   X   Instruction       Interpretation
00:AED4   8  16   SEP #$20
00:AED6   8  16   AND #$7F          ; Remove the terminal bit from the destination adjustment.
00:AED8   8  16   CLC
00:AED9   8  16   ADC $49
00:AEDB   8  16   STA $0502,X       ; Store the adjusted high byte.
00:AEDE   8  16   CLC
00:AEDF   8  16   TXA
00:AEE0   8  16   ADC #$08
00:AEE2   8  16   STA $A4           ; Publish the final cursor plus eight using byte arithmetic.
```

### 00:AEE4

Publish the first key array and retain the high tile bits for the second.

```asm
; Source    M   X   Instruction       Interpretation
00:AEE4   8  16   REP #$20          ; Normalize A to a word. This block shows the usual byte entry. The $8000 branch enters with word A and reaches the same widths.
00:AEE6  16  16   LDA $98
00:AEE8  16  16   AND #$00FF        ; Use the unscaled key this time.
00:AEEB  16  16   TAX
00:AEEC  16  16   LDA $48           ; Read the original destination word, independent of the descriptor cursor.
00:AEEE  16  16   LSR A
00:AEEF  16  16   LSR A
00:AEF0  16  16   LSR A
00:AEF1  16  16   LSR A             ; Four shifts give destination divided by sixteen.
00:AEF2  16  16   SEP #$20
00:AEF4   8  16   STA $7F8200,X     ; Publish its low byte at $7F:8200 + key. Both $1000 and $8000 yield zero in this byte.
00:AEF8   8  16   XBA               ; Swap the high byte into the visible accumulator.
00:AEF9   8  16   STA $4A           ; Save the high part in $4A, $01 for the $5D key and $08 for the $5E key.
00:AEFB   8  16   PLD               ; Restore D.
00:AEFC   8  16   PLY
00:AEFD   8  16   PLX               ; Recover the original set cursor in X.
00:AEFE   8  16   RTS               ; Return with byte A and word indexes.
```

### 00:DB5C

Check the three words cleared by local retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Widen A. The local path leaves X width unchanged.
00:DB5E  16   8   STZ $00           ; Clear activity and phase together, allowing the zero-word allocation test to succeed.
00:DB60  16   8   STZ $02           ; Clear the two subordinate state bytes.
00:DB62  16   8   STZ $0E           ; Clear visibility and animation flags. The ID, assembly, HP and motion words are outside all three stores.
00:DB64  16   8   SEP #$20          ; Return to byte A.
00:DB66   8   8   RTL
```

### 00:8BEC

Observe a reset followed by explicit activation of the first slot.

```asm
; Source    M   X   Instruction       Interpretation
00:8BEC   8   8   LDA $0A18
00:8BEF   8   8   ORA $0A38         ; Test the pair of wait bytes together.
00:8BF2   8   8   BNE $00:8BE2      ; A nonzero result repeats earlier work before the reset.
00:8BF4   8   8   JSL $00DA51       ; Call the broad memory clear using its long-call veneer.
00:8BF8   8   8   LDA #$01
00:8BFA   8   8   STA $0D18         ; Activate the first slot manually after the clear.
00:8BFD   8   8   LDA #$6C
00:8BFF   8   8   STA $0D22         ; Assign ID $6C at first-slot offset $0A.
```

### 00:DA51

Bridge a long call to the local bulk clear.

```asm
; Source    M   X   Instruction       Interpretation
00:DA51   8   8   JSR $DA55         ; Use a local subroutine so bank-zero callers can also reach it directly.
00:DA54   8   8   RTL
```

### 00:DA55

Clear the entire region in ascending little-endian words.

```asm
; Source    M   X   Instruction       Interpretation
00:DA55   8   8   PHB               ; Save DBR before changing the bank for absolute indexed stores.
00:DA56   8   8   PHP               ; Preserve the caller's register widths.
00:DA57   8   8   SEP #$30
00:DA59   8   8   LDA #$00
00:DA5B   8   8   PHA
00:DA5C   8   8   PLB               ; Switch DBR to zero.
00:DA5D   8   8   REP #$30          ; Use 16-bit accumulator and indexes for stores, cursor and count.
00:DA5F  16  16   LDX #$09D8        ; Start at $09D8, below the type 3 pool.
00:DA62  16  16   LDY #$0ACF        ; The loop count is $0ACF words or 5534 bytes.
00:DA65  16  16   STZ $0000,X       ; Each store clears two bytes. The last starts at $1F74 and includes $1F75.
00:DA68  16  16   INX
00:DA69  16  16   INX               ; Advance X by two using both increments.
00:DA6A  16  16   DEY
00:DA6B  16  16   BNE $00:DA65      ; Stop when the word count becomes zero. The exclusive end is $1F76.
00:DA6D  16  16   PLP               ; Restore caller status before the bank pull. PLB subsequently updates N and Z.
```

### 00:DA6E

Return with the original data bank and widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DA6E   8   8   PLB               ; For the $00:8BF4 caller the restored indexes are byte-sized. The clear loop does not restore their prior values.
00:DA6F   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/PlayerWeaponExtractor.CrystalHunter.cs`
- `MegaEDXCore/Research/mmx2-flame-stag.json`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/Controllers/FlameStagContact.cs`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-proximity.md`

## Open questions

- The reviewed initializer does not guard ID zero or IDs that would wrap the byte multiplication. Only the named IDs were checked. The normal actor path assumes DBR $06, consistent with the boot setup, loader completion and local ROM profile.
- The $29 attribute and $00 low index are static results for stage 4 set 5 under the documented publication order. No live scheduling, competing WRAM users, graphics transfer completion or rendered appearance was measured. The $0C stage bypasses this request. The per-key subtask and downstream consumer are outside this trace.
- FlameStagControl.cs models the loading wait and contact damage. Its combat path uses FlameStagContact.Receiver for rows 14 and 5. Those combat choices do not establish a mismatch with the common transient row three. The effective values during loading and the effects of slot reuse were not compared in a running game.
- Local retirement here describes $00:DB5C only. Other wrappers can also release the event link or clear further words. The proximity review covers allocation and event-link handling.
