# X2 — Vehicle shot that inherits its launch frame motion

Static X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $F90D weapon pool has no direct stage family. One construction path starts with stage 07 type 1 id $35 placements at indices 15 and 68, parameter $40, positions (824,5520) and (3544,4944). If $0CC8 is free, this scene id initializes its selector to 1. That controller can emit weapon id $24 in response to a masked input edge. Its pose timer permits new requests while nonzero and resets even on pool exhaustion. The weapon first inherits the creator's integer displacement. On the first update beginning with a negative animation marker it still follows the creator. Independent signed 8.8 horizontal motion starts on the next eligible update. Both weapon scans establish byte A and indices. The $80 mirror of $00 supplies program-bank dispatch words. Data reads assume DBR $06 retained from $00:8038..803B.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$00 | 1 | Status. Allocation tests the entire header word, then increments the low byte on success. | `00:DB07`, `02:A722`, `80:D0A8`, `80:D0CA` |
| Weapon D | +$01 | 1 | Even phase offset 00,02,04,06,08. The two exit values alias. Phase 06 returns to 02. | `01:A931`, `01:A942`, `01:A96D`, `08:DB13`, `08:DB31` |
| Weapon D | +$02 | 1 | Secondary byte offset 0 for inheritance and 2 for independent motion. Cleared on release. | `01:A979`, `01:A98C`, `00:DB6B` |
| Weapon D | +$04 | 3 | Fraction followed by integer X. Inheritance adjusts only the integer. Independent motion updates all three bytes. | `02:A765`, `01:A9A6`, `00:D9EA`, `00:D9F6`, `00:D9FE` |
| Weapon D | +$07 | 3 | Fraction and integer Y. This controller writes the integer portion on creation and during inheritance only. | `02:A779`, `01:A9B2` |
| Weapon D | +$0A | 1 | Weapon id $24, doubled to select a word under $80:F90D. | `02:A72D`, `80:D100`, `80:D104` |
| Weapon D | +$0C | 2 | Address of the creator record, obtained from D. A word index reads its current and saved coordinates. | `02:A749`, `01:A99A`, `01:A99C`, `01:A9A0` |
| Weapon D | +$0E | 1 | $81 on admission, including queue saturation. The scheduler clears bit 7 before the active check. | `80:D0FE`, `01:A971`, `00:D87B`, `00:D882` |
| Weapon D | +$0F | 1 | Animation flags sampled before ticking. A negative byte switches the motion selector for the following update. | `01:A986`, `01:A988`, `01:A98C` |
| Weapon D | +$11 | 1 | Creator +$11 masked to six bits, OR creator +$33. Its bit 6 chooses positive velocity. | `02:A736`, `01:A94D`, `01:A94F` |
| Weapon D | +$12 | 1 | Queue table byte offset. Zero at initialization. | `01:A946`, `00:D886` |
| Weapon D | +$16 | 1 | Group $22 for the launch and travel sequences. | `01:A95F`, `01:A963`, `01:A990` |
| Weapon D | +$1A | 2 | Signed 8.8 velocity, +8 or -8 pixels per independent step. | `01:A954`, `00:D9E8`, `00:D9EE` |
| Weapon D | +$20 | 2 | Rectangle pointer $BAB1, assuming DBR $06. The four bytes describe zero center offsets and half extents of six. | `01:A956`, `01:A959` |
| Weapon D | +$30 | 1 | Contact counter. Reset initially and on phase 06. Increments in phase 04 or 08 and on one receiver branch. | `01:A944`, `01:A96F`, `01:A9C0`, `08:DB23` |
| Weapon D | +$33 | 4 | Two cached integer contact words X and Y, copied to a newly allocated scene record before exit. | `08:DB67`, `08:DB6D`, `08:E181`, `08:E186` |
| Vehicle $0CC8 | +$0A | 1 | Selector 1 installed by scene id $35 and doubled for the $CF72 table. | `03:F5F2`, `80:CF58`, `80:CF5C` |
| Vehicle $0CC8 | +$10 | 1 | Bit 6 permits input retention. Bit 7 independently blocks firing. | `02:A00E`, `02:A010`, `02:A2BA`, `02:A2BC` |
| Vehicle $0CC8 | +$22 | 4 | Pre-update integer X,Y. Weapon movement subtracts these from creator +$05 and +$08. | `02:A018`, `02:A01C`, `01:A9A0`, `01:A9AC` |
| Vehicle $0CC8 | +$33 | 1 | Scene parameter copied into the vehicle. Bit 6 mirrors the signed X offset and selects positive speed through the child's flags. | `03:F600`, `02:A734`, `02:A75A`, `02:A75C` |
| Vehicle $0CC8 | +$34 | 1 | Pose base, raised by three only on the first request with a zero timer. Reversed on timer expiration. | `02:A2DA`, `02:A2FE` |
| Vehicle $0CC8 | +$39 | 2 | Buffered logical edge word, cleared with the held input if disabled. Mask $4000 permits the shot. | `00:E565`, `02:A00C`, `02:A014`, `02:A2BE`, `02:A2C0` |
| Vehicle $0CC8 | +$3C | 1 | Pose timer. Reloaded to 16 on each eligible attempt. Substate 04 services it in that same update. | `02:A049`, `02:A2C4`, `02:A2E1`, `02:A2E8`, `02:A188` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F955` | `E0 F9` | `80` | `80:F9E0` | `80:D104` | Word at $F90D + 2*$24, in bank $80. |
| `80:F9E1` | `31 A9 01` | encoded | `01:A931` | `80:F9E0` | Controller address for weapon id $24. |
| `01:A936` | `40 A9` | `01` | `01:A940` | `01:A933` | 00 initializes the shot. |
| `01:A938` | `71 A9` | `01` | `01:A971` | `01:A933` | 02 checks admission before updating. |
| `01:A93A` | `C0 A9` | `01` | `01:A9C0` | `01:A933` | 04 requests an effect and retires. |
| `01:A93C` | `6B A9` | `01` | `01:A96B` | `01:A933` | 06 resumes update after resetting +$30. |
| `01:A93E` | `C0 A9` | `01` | `01:A9C0` | `01:A933` | 08 shares the phase 04 exit. |
| `01:A957` | `B1 BA` | `06` | `06:BAB1` | `01:A956` | The immediate descriptor word goes to +$20. The shared receiver dereferences it in the data bank. |
| `01:A964` | `90 C6 08` | encoded | `08:C690` | `01:A963` | Set the launch animation. |
| `01:A968` | `59 D8 00` | encoded | `00:D859` | `01:A967` | Camera admission on initialization. |
| `01:A982` | `86 A9` | `01` | `01:A986` | `01:A97B` | Offset zero follows the linked creator. |
| `01:A984` | `B7 A9` | `01` | `01:A9B7` | `01:A97B` | Offset two moves horizontally. |
| `01:A976` | `67 DB 00` | encoded | `00:DB67` | `01:A975` | Release after loss of admission. |
| `01:A97F` | `59 D8 00` | encoded | `00:D859` | `01:A97E` | Refresh the marker after either motion phase. |
| `01:A9B8` | `E3 D9 00` | encoded | `00:D9E3` | `01:A9B7` | Fixed-point horizontal step. |
| `01:A9C3` | `67 E1 08` | encoded | `08:E167` | `01:A9C2` | Conditional scene allocation using cached coordinates. |
| `01:A9C7` | `67 DB 00` | encoded | `00:DB67` | `01:A9C6` | Release regardless of scene allocation outcome. |
| `80:F6BD` | `E0 F7` | `80` | `80:F7E0` | `80:D01C` | Scene word $F653 + 2*$35, also used at $80:D043. |
| `80:F7E1` | `E8 F5 03` | encoded | `03:F5E8` | `80:F7E0` | Source scene for selector 1. |
| `80:CF74` | `7B CF` | `80` | `80:CF7B` | `80:CF5C` | Selector 1 uses the second word of $CF72. |
| `80:CF7C` | `00 A0 02` | encoded | `02:A000` | `80:CF7B` | Singleton parent controller. |
| `02:A025` | `2B A0` | `02` | `02:A02B` | `02:A022` | Vehicle phase zero initializes. |
| `02:A027` | `74 A0` | `02` | `02:A074` | `02:A022` | Phase two is the update path with firing substates. |
| `02:A029` | `5F A2` | `02` | `02:A25F` | `02:A022` | Phase four bypasses the phase-two dispatcher. |
| `02:A0EC` | `F8 A0` | `02` | `02:A0F8` | `02:A0AE` | Vehicle substate 00. |
| `02:A0EE` | `3F A1` | `02` | `02:A13F` | `02:A0AE` | Vehicle substate 02. |
| `02:A0F0` | `6B A1` | `02` | `02:A16B` | `02:A0AE` | Vehicle substate 04, conditional firing call. |
| `02:A0F2` | `8E A1` | `02` | `02:A18E` | `02:A0AE` | Vehicle substate 06, firing call at $A1A1. |
| `02:A0F4` | `C2 A1` | `02` | `02:A1C2` | `02:A0AE` | Vehicle substate 08, firing call at $A1D5. |
| `02:A0F6` | `08 A2` | `02` | `02:A208` | `02:A0AE` | Vehicle substate 0A. |
| `02:A2DD` | `1C A7` | `02` | `02:A71C` | `02:A2DC` | Request site for the vehicle shot. |
| `02:A71D` | `02 DB 00` | encoded | `00:DB02` | `02:A71C` | First free word in the weapon pool. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | First queue word selected by +$12 equal to zero. |
| `08:E16D` | `97 DA 00` | encoded | `00:DA97` | `08:E16C` | Optional effect allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8.
80:D0A5  16   8   TCD               ; D is the active weapon record.
80:D0A6  16   8   SEP #$30          ; Byte accumulator and indices.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip free records.
80:D0AC   8   8   JSR $D0F0         ; Save coordinates, then dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; Use the other loop tail when $1F25 is set.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Add the $40-byte stride.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Nine slots before $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Restore byte widths per slot.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip free records.
80:D0CE   8   8   BPL $80:D0D5      ; Positive status bypasses the controller.
80:D0D0   8   8   JSR $D0FA         ; Negative status skips the ordinary coordinate snapshot.
80:D0D3   8   8   BRA $80:D0DD      ; Rejoin the loop tail.
```

### 80:D0D5

Restricted presentation and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Require bit 7 of the old display marker for presentation.
80:D0D9   8   8   JSL $00D859       ; Run just the camera gate.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Return to the ordinary loop tail when the global switch clears.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Walk the same nine slots.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot the previous integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Save integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Save integer Y. Fall through to the common dispatch.
```

### 80:D0FA

Shared controller dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA   8   8   SEP #$20          ; Byte A. X is already 8-bit.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear only bit 7 of the admission marker.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A             ; Double the weapon id for word indexing.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Indexed jump via the program bank. The bridge RTS returns to the scan.
```

### 80:F9E0

Weapon selector $24 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E0   8   8   JSL $01A931       ; Long call into bank $01.
80:F9E4   8   8   RTS               ; Pop the original scan's local return.
```

### 01:A931

Primary phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:A931   8   8   LDX $01           ; Read the even byte offset directly.
01:A933   8   8   JMP ($A936,X)     ; Five words in bank $01. No index check.
```

### 01:A940

Initialize without a movement tick.

```asm
; Source    M   X   Instruction       Interpretation
01:A940   8   8   LDA #$02
01:A942   8   8   STA $01           ; Advance to primary phase 02.
01:A944   8   8   STZ $30           ; Reset the contact counter.
01:A946   8   8   STZ $12           ; Choose queue offset zero.
01:A948   8   8   REP #$20
01:A94A  16   8   LDA #$0800
01:A94D  16   8   BIT $10           ; Word BIT, so V reads bit 6 of +$11.
01:A94F  16   8   BVS $01:A954      ; Keep +$0800 if set.
01:A951  16   8   LDA #$F800        ; Otherwise select -$0800.
01:A954  16   8   STA $1A           ; Store horizontal 8.8 velocity.
01:A956  16   8   LDA #$BAB1
01:A959  16   8   STA $20           ; Select a centered descriptor with half extents 6,6 under DBR $06.
01:A95B  16   8   SEP #$20
01:A95D   8   8   LDA #$22
01:A95F   8   8   STA $16           ; Set animation group $22.
01:A961   8   8   LDA #$21
01:A963   8   8   JSL $08C690       ; Initialize sequence $21. The helper restores P.
01:A967   8   8   JML $00D859       ; Tail-call camera admission. RTL returns to the bridge.
```

### 01:A96B

Continue after phase 06.

```asm
; Source    M   X   Instruction       Interpretation
01:A96B   8   8   LDA #$02
01:A96D   8   8   STA $01           ; Re-enter primary phase 02.
01:A96F   8   8   STZ $30           ; Clear the counter without resetting the movement phase. Fall through.
```

### 01:A971

Check the residual admission marker.

```asm
; Source    M   X   Instruction       Interpretation
01:A971   8   8   LDA $0E
01:A973   8   8   BNE $01:A979      ; A previous $81 survives the scan as $01.
01:A975   8   8   JML $00DB67       ; Zero immediately releases the record.
```

### 01:A979

Advance movement, then test the camera again.

```asm
; Source    M   X   Instruction       Interpretation
01:A979   8   8   LDX $02
01:A97B   8   8   JSR ($A982,X)     ; Two word calls indexed by the raw secondary phase.
01:A97E   8   8   JML $00D859       ; Both RTS paths return with byte A and indices.
```

### 01:A986

Inherit creator displacement through the transition tick.

```asm
; Source    M   X   Instruction       Interpretation
01:A986   8   8   LDA $0F
01:A988   8   8   BPL $01:A994      ; Test the sign before animation advancement.
01:A98A   8   8   LDA #$02
01:A98C   8   8   STA $02           ; Negative selects independent motion for the next dispatch.
01:A98E   8   8   LDA #$1E
01:A990   8   8   JSL $08C690       ; Initialize sequence $1E on transition.
01:A994   8   8   JSL $08C673       ; Advance animation on both branches, including the switch.
01:A998   8   8   REP #$30          ; Read word indices and coordinates.
01:A99A  16  16   LDX $0C           ; Use the creator pointer directly, with no status check.
01:A99C  16  16   LDA $0005,X
01:A99F  16  16   SEC
01:A9A0  16  16   SBC $0022,X       ; Subtract its saved X from current X.
01:A9A3  16  16   CLC
01:A9A4  16  16   ADC $05
01:A9A6  16  16   STA $05           ; Add the signed delta to the shot's current integer X.
01:A9A8  16  16   LDA $0008,X
01:A9AB  16  16   SEC
01:A9AC  16  16   SBC $0024,X       ; Repeat for Y.
01:A9AF  16  16   CLC
01:A9B0  16  16   ADC $08
01:A9B2  16  16   STA $08           ; Leave both fractional bytes intact.
01:A9B4  16  16   SEP #$30          ; Restore byte widths before returning.
01:A9B6   8   8   RTS
```

### 01:A9B7

Independent motion.

```asm
; Source    M   X   Instruction       Interpretation
01:A9B7   8   8   JSL $00D9E3       ; Apply horizontal velocity only, preserving P.
01:A9BB   8   8   JSL $08C673       ; Advance animation after moving.
01:A9BF   8   8   RTS
```

### 01:A9C0

Common exit for phases 04 and 08.

```asm
; Source    M   X   Instruction       Interpretation
01:A9C0   8   8   INC $30           ; Increment the counter even if the scene pool is full.
01:A9C2   8   8   JSL $08E167       ; Try to spawn scene id $09, parameter 1.
01:A9C6   8   8   JML $00DB67       ; Always release the weapon.
```

### 80:D00E

Ordinary scene call site, after D installation.

```asm
; Source    M   X   Instruction       Interpretation
80:D00E   8   8   SEP #$30          ; Force byte widths.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip free scene records.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the display sign bit.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Word dispatch by doubled scene id.
```

### 80:D033

Restricted scene call site.

```asm
; Source    M   X   Instruction       Interpretation
80:D033   8   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip free records.
80:D039   8   8   BPL $80:D048      ; Only a negative status executes the handler in this pass.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Same table as the ordinary scan.
```

### 80:F7E0

Scene id $35 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7E0   8   8   JSL $03F5E8       ; Long call to the vehicle initializer.
```

### 80:F7E4

Scene bridge return.

```asm
; Source    M   X   Instruction       Interpretation
80:F7E4   8  16   RTS               ; Returns from $00:DB4B with word indices. The scan reestablishes byte widths before the next dispatch.
```

### 03:F5E8

Create the singleton vehicle if available.

```asm
; Source    M   X   Instruction       Interpretation
03:F5E8   8   8   LDA $0CC8
03:F5EB   8   8   BNE $03:F611      ; An occupied record consumes the scene without replacing the vehicle.
03:F5ED   8   8   INC $0CC8         ; Activate $0CC8.
03:F5F0   8   8   LDA #$01
03:F5F2   8   8   STA $0CD2         ; Set its +$0A to 1.
03:F5F5   8   8   STZ $0CC9
03:F5F8   8   8   STZ $0CCA
03:F5FB   8   8   STZ $0CCB         ; Clear the three phase bytes.
03:F5FE   8   8   LDA $0B
03:F600   8   8   STA $0CFB         ; Copy the scene parameter to +$33.
03:F603   8   8   REP #$20
03:F605  16   8   LDA $05
03:F607  16   8   STA $0CCD         ; Copy integer X.
03:F60A  16   8   LDA $08
03:F60C  16   8   STA $0CD0         ; Copy integer Y.
03:F60F  16   8   SEP #$20
03:F611   8   8   JML $00DB4B       ; Tail-call scene cleanup on both branches.
```

### 00:DB4B

Scene release and index width on return.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Word indices even if the optional link is zero.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; Skip backing marker cleanup for a null link.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear the byte through bank $7E.
00:DB5B   8  16   PLB               ; Restore DBR.
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E           ; Finish clearing three record words.
00:DB64  16  16   SEP #$20          ; Return with byte A and word indices.
00:DB66   8  16   RTL
```

### 80:CF4F

Singleton vehicle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CF4F   8   8   LDA $0CC8
80:CF52   8   8   BEQ $80:CF5F      ; No update for an empty record.
80:CF54   8   8   PEA $0CC8
80:CF57   8   8   PLD               ; Set D to $0CC8.
80:CF58   8   8   LDA $0A
80:CF5A   8   8   ASL A
80:CF5B   8   8   TAX
80:CF5C   8   8   JSR ($CF72,X)     ; Use the doubled selector in the program bank.
80:CF5F   8   8   RTS
```

### 80:CF7B

Vehicle selector 1.

```asm
; Source    M   X   Instruction       Interpretation
80:CF7B   8   8   JSL $02A000       ; Call the input and state controller.
80:CF7F   8   8   RTS
```

### 00:E52E

Input history before remapping.

```asm
; Source    M   X   Instruction       Interpretation
00:E52E   8   8   REP #$20
00:E530  16   8   LDA $0A0E
00:E533  16   8   STA $0A10         ; Save the old logical word before the remapping pass.
00:E536  16   8   SEP #$30
```

### 00:E55A

Newly asserted input bits.

```asm
; Source    M   X   Instruction       Interpretation
00:E55A   8   8   REP #$20
00:E55C  16   8   LDA $0A10
00:E55F  16   8   EOR #$FFFF        ; Complement the previous logical word.
00:E562  16   8   AND $0A0E         ; Keep current bits absent from the old word.
00:E565  16   8   STA $0A12         ; Write the edge word. Its high byte becomes vehicle +$3A.
00:E568  16   8   SEP #$20
00:E56A   8   8   RTS
```

### 02:A000

Cache input and pre-update coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:A000   8   8   REP #$20
02:A002  16   8   SEP #$10
02:A004  16   8   LDA $0A0E
02:A007  16   8   STA $37           ; Store held input.
02:A009  16   8   LDA $0A12
02:A00C  16   8   STA $39           ; Store new edges.
02:A00E  16   8   BIT $0F
02:A010  16   8   BVS $02:A016      ; Word BIT tests bit 6 of +$10 via V. Retain both inputs only if set.
02:A012  16   8   STZ $37
02:A014  16   8   STZ $39           ; Otherwise clear both word copies.
02:A016  16   8   LDA $05
02:A018  16   8   STA $22           ; Record previous integer X.
02:A01A  16   8   LDA $08
02:A01C  16   8   STA $24           ; Record previous integer Y.
02:A01E  16   8   SEP #$20
02:A020   8   8   LDX $01
02:A022   8   8   JMP ($A025,X)     ; Raw byte offsets into the three-word primary table.
```

### 02:A02B

Vehicle initialization excerpt.

```asm
; Source    M   X   Instruction       Interpretation
02:A02B   8   8   LDA #$02
02:A02D   8   8   STA $01           ; Set the primary phase to two.
02:A02F   8   8   LDA #$22
02:A031   8   8   STA $16
02:A033   8   8   STA $30
02:A035   8   8   LDA $7F8223
02:A039   8   8   STA $18
02:A03B   8   8   LDA #$04
02:A03D   8   8   STA $12
02:A03F   8   8   STZ $2F
02:A041   8   8   STZ $2C
02:A043   8   8   STZ $10           ; Clear the flag byte controlling input.
02:A045   8   8   STZ $26
02:A047   8   8   STZ $3B
02:A049   8   8   STZ $3C           ; Reset the firing pose timer.
```

### 02:A074

Vehicle update guard.

```asm
; Source    M   X   Instruction       Interpretation
02:A074   8   8   JSR $A4A9
02:A077   8   8   BCC $02:A07D      ; Continue at $A07D when the bounds test clears carry.
02:A079   8   8   JML $00DB5C       ; Otherwise clear the record.
```

### 02:A0A6

Vehicle substate call after the update guard.

```asm
; Source    M   X   Instruction       Interpretation
02:A0A6   8   8   LDA $2B
02:A0A8   8   8   ORA $2C
02:A0AA   8   8   STA $19           ; Merge the two status masks.
02:A0AC   8   8   LDX $02
02:A0AE   8   8   JSR ($A0EC,X)     ; Six word targets indexed by even offset.
```

### 02:A16B

Substate 04 gate.

```asm
; Source    M   X   Instruction       Interpretation
02:A16B   8   8   JSR $A82B
02:A16E   8   8   LDA $19
02:A170   8   8   BIT #$04
02:A172   8   8   BNE $02:A179      ; Status bit 2 permits the firing path.
02:A174   8   8   LDA #$08
02:A176   8   8   JMP $A42C         ; Otherwise transfer to a state change.
```

### 02:A179

Substate 04 order.

```asm
; Source    M   X   Instruction       Interpretation
02:A179   8   8   JSR $A2BA         ; Check the request before the later animation tick.
02:A17C   8   8   JSR $A5E3
02:A17F   8   8   JSR $A339
02:A182   8   8   JSR $A381
02:A185   8   8   JSR $A67A
02:A188   8   8   JSR $A2E4         ; Service the pose timer in the same update.
02:A18B   8   8   JMP $A4CA         ; Tail-branch into the common end of this path.
```

### 02:A18E

Substate 06 firing site.

```asm
; Source    M   X   Instruction       Interpretation
02:A18E   8   8   LDX $03
02:A190   8   8   BNE $02:A19D      ; Skip one-time setup on later visits.
02:A192   8   8   INC $03
02:A194   8   8   REP #$20
02:A196  16   8   LDA #$0040
02:A199  16   8   STA $1E
02:A19B  16   8   SEP #$20
02:A19D   8   8   LDA #$01
02:A19F   8   8   STA $2F
02:A1A1   8   8   JSR $A2BA         ; Check the input on either path.
```

### 02:A1C2

Substate 08 firing site.

```asm
; Source    M   X   Instruction       Interpretation
02:A1C2   8   8   LDX $03
02:A1C4   8   8   BNE $02:A1D1      ; Skip one-time setup on later visits.
02:A1C6   8   8   INC $03
02:A1C8   8   8   REP #$20
02:A1CA  16   8   LDA #$0040
02:A1CD  16   8   STA $1E
02:A1CF  16   8   SEP #$20
02:A1D1   8   8   LDA #$01
02:A1D3   8   8   STA $2F
02:A1D5   8   8   JSR $A2BA         ; Use the same request gate.
```

### 02:A2BA

Request gate and pose refresh.

```asm
; Source    M   X   Instruction       Interpretation
02:A2BA   8   8   LDA $10
02:A2BC   8   8   BMI $02:A2E3      ; Reject when +$10 is negative.
02:A2BE   8   8   LDA $3A
02:A2C0   8   8   BIT #$40
02:A2C2   8   8   BEQ $02:A2E3      ; Require bit 6 of the buffered high edge byte.
02:A2C4   8   8   LDA $3C
02:A2C6   8   8   BNE $02:A2DC      ; A running timer skips pose selection only. Allocation still runs.
02:A2C8   8   8   LDA $0F
02:A2CA   8   8   AND #$0F
02:A2CC   8   8   CLC
02:A2CD   8   8   ADC $34
02:A2CF   8   8   CLC
02:A2D0   8   8   ADC #$03
02:A2D2   8   8   JSR $A619         ; Select current animation nibble plus base plus three.
02:A2D5   8   8   LDA $34
02:A2D7   8   8   CLC
02:A2D8   8   8   ADC #$03
02:A2DA   8   8   STA $34           ; Advance pose base by three.
02:A2DC   8   8   JSR $A71C         ; Try to emit a weapon.
02:A2DF   8   8   LDA #$10
02:A2E1   8   8   STA $3C           ; Reload 16 even when the allocator failed.
02:A2E3   8   8   RTS
```

### 02:A2E4

Pose expiration and animation tick.

```asm
; Source    M   X   Instruction       Interpretation
02:A2E4   8   8   LDA $3C
02:A2E6   8   8   BEQ $02:A300      ; Zero skips the countdown.
02:A2E8   8   8   DEC $3C
02:A2EA   8   8   BNE $02:A300      ; Restore the prior pose only on the one-to-zero transition.
02:A2EC   8   8   LDA $0F
02:A2EE   8   8   AND #$0F
02:A2F0   8   8   CLC
02:A2F1   8   8   ADC $34
02:A2F3   8   8   CLC
02:A2F4   8   8   ADC #$FD
02:A2F6   8   8   JSR $A619         ; Select the sequence three positions earlier.
02:A2F9   8   8   LDA $34
02:A2FB   8   8   CLC
02:A2FC   8   8   ADC #$FD
02:A2FE   8   8   STA $34           ; Reduce base modulo 256.
02:A300   8   8   JSL $08C673       ; Advance animation on all three paths.
02:A304   8   8   RTS
```

### 02:A619

Local animation adapter.

```asm
; Source    M   X   Instruction       Interpretation
02:A619   8   8   JSL $08C690       ; Shared selector restores processor status before RTL.
02:A61D   8   8   RTS
```

### 02:A71C

Try the weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:A71C   8   8   JSL $00DB02       ; Returns M8 X16 on both exits. X is a slot address only when Z is set.
```

### 02:A720

Construct the child on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:A720   8  16   BNE $02:A77C      ; On failure go straight to the byte-width epilogue.
02:A722   8  16   INC $0000,X       ; Zero header becomes status 1.
02:A725   8  16   LDA #$7A
02:A727   8  16   JSL $00851E       ; Issue control request $7A. The saved index returns intact after PLP, PLY, PLX at $00:8564.
02:A72B   8  16   LDA #$24
02:A72D   8  16   STA $000A,X       ; Set id $24 in the weapon pool.
02:A730   8  16   LDA $11
02:A732   8  16   AND #$3F
02:A734   8  16   ORA $33
02:A736   8  16   STA $0011,X       ; Combine masked flags with creator +$33.
02:A739   8  16   LDA $18
02:A73B   8  16   STA $0018,X       ; Copy +$18.
02:A73E   8  16   LDA $0F
02:A740   8  16   AND #$30
02:A742   8  16   LSR A
02:A743   8  16   LSR A
02:A744   8  16   LSR A
02:A745   8  16   TAY               ; Y = (+$0F & $30) >> 3. The successful zero-word read left the hidden high byte zero.
02:A746   8  16   REP #$20
02:A748  16  16   TDC
02:A749  16  16   STA $000C,X       ; Store the current D as the creator link.
02:A74C  16  16   LDA $B32C,Y       ; Signed byte at pair offset Y in DBR $06.
02:A74F  16  16   AND #$00FF
02:A752  16  16   BIT #$0080
02:A755  16  16   BEQ $02:A75A      ; Skip sign fill for nonnegative X.
02:A757  16  16   ORA #$FF00
02:A75A  16  16   BIT $32
02:A75C  16  16   BVC $02:A762      ; Word BIT tests +$33 bit 6. If clear skip negation.
02:A75E  16  16   EOR #$FFFF
02:A761  16  16   INC A
02:A762  16  16   CLC
02:A763  16  16   ADC $05
02:A765  16  16   STA $0005,X       ; Write integer launch X.
02:A768  16  16   LDA $B32D,Y       ; Read the second signed byte of the pair.
02:A76B  16  16   AND #$00FF
02:A76E  16  16   BIT #$0080
02:A771  16  16   BEQ $02:A776      ; Skip sign fill for nonnegative Y.
02:A773  16  16   ORA #$FF00
02:A776  16  16   CLC
02:A777  16  16   ADC $08
02:A779  16  16   STA $0008,X       ; Write integer launch Y without mirroring.
```

### 02:A77C

Allocation return, success shown.

```asm
; Source    M   X   Instruction       Interpretation
02:A77C  16  16   SEP #$30          ; Normalize both widths to 8. The failure branch enters here with M8 X16.
02:A77E   8   8   RTS
```

### 00:DB02

Find the first zero header in nine weapon records.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Both status and primary phase must be zero.
00:DB0A  16  16   BEQ $00:DAFF      ; Return success with A zero.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance by $40.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Stop before $1318.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Return nonzero, byte A and word indices.
00:DB1B   8  16   RTL
```

### 00:DAFF

Shared success exit for both pools.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force byte accumulator and Z set. Leave X 16-bit.
00:DB01   8  16   RTL
```

### 00:D859

Narrow camera test.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject integer X outside [-32,287] relative to the camera.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept Y in [-16,239].
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear admission on either rejection.
00:D87D   8   8   RTL
```

### 00:D87E

Accepted before queue capacity testing.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81 before selecting a queue.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C      ; Negative selector falls back to offset $0A.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Queue 0 applies to this shot at initialization.
```

### 00:D8B0

Queue zero return.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; A full queue leaves the marker intact.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Write the record address.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9
00:D8C4   8   8   RTL               ; Return with byte widths.
```

### 00:D9E3

Signed X motion, nonnegative case.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3   8   8   PHP
00:D9E4   8   8   REP #$21          ; Clear carry and widen A.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add the signed 8.8 word to fraction and integer low byte.
00:D9EA  16   8   STA $04
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B
00:D9F0   8   8   BMI $00:D9FA      ; Choose extension from the velocity sign without disturbing carry.
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Carry into the integer high byte.
00:D9F6   8   8   STA $06
00:D9F8   8   8   PLP               ; Recover incoming widths.
```

### 00:D9F9

Return after positive step.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9   8   8   RTL               ; Shot caller supplied M8 X8.
```

### 00:D9FA

Signed X motion, negative case.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Sign-extend with $FF and include carry.
00:D9FE   8   8   STA $06
00:DA00   8   8   PLP               ; Restore processor status.
```

### 00:DA01

Return after negative step.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01   8   8   RTL               ; Restore control to the animation call.
```

### 08:DAFD

One receiver path assigning weapon phase 08.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y
08:DB05   8  16   BMI $08:DB28      ; A negative subtraction result takes the phase 06 branch.
08:DB07   8  16   BEQ $08:DB28      ; Zero also takes that branch.
08:DB09   8  16   STA $27           ; Store the positive remainder.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set the indexed weapon phase to 08.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X       ; Reset both secondary state bytes.
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34      ; Only id $0F skips the increment.
08:DB23   8  16   INC $0030,X       ; Id $24 increments +$30 here and again at $01:A9C0.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Receiver phase 06 and shared flag.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Zero the receiver value.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set the weapon to phase 06 without clearing its movement substate.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Both paths set bit 7 on the receiver.
```

### 08:DB54

Cache contact coordinates in the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Call the contact helper while preserving the weapon index on the stack.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Copy scratch X to the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Copy scratch Y.
08:DB70  16  16   SEP #$30          ; Return to byte widths.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77      ; Skip the V flag set if the stacked byte was zero.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA
08:DB78   8   8   RTL
```

### 08:E167

Try an effect at cached coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:E167   8   8   PHP               ; Save caller widths.
08:E168   8   8   SEP #$20
08:E16A   8   8   REP #$10
08:E16C   8  16   JSL $00DA97       ; Request a scene record with byte A and word X.
08:E170   8  16   BNE $08:E18F      ; Pool full skips all writes.
08:E172   8  16   INC $0000,X       ; Activate the new record.
08:E175   8  16   LDA #$09
08:E177   8  16   STA $000A,X       ; Scene id $09.
08:E17A   8  16   LDA #$01
08:E17C   8  16   STA $000B,X       ; Set parameter 1.
08:E17F   8  16   REP #$20
08:E181  16  16   LDA $33
08:E183  16  16   STA $0005,X       ; Use cached X, not current X.
08:E186  16  16   LDA $35
08:E188  16  16   STA $0008,X       ; Use cached Y.
08:E18B  16  16   TDC
08:E18C  16  16   STA $001A,X       ; Link to the weapon about to be cleared.
08:E18F  16  16   PLP               ; Restore incoming P on either path.
```

### 08:E190

Effect return.

```asm
; Source    M   X   Instruction       Interpretation
08:E190   8   8   RTL               ; Byte widths restored for the weapon caller.
```

### 00:DA97

Scan forty scene records.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero header reaches the shared success exit at $00:DAFF.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Failure returns byte 1 with 16-bit X.
00:DAB0   8  16   RTL
```

### 00:DB67

Release this weapon.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and primary phase.
00:DB6B  16   8   STZ $02           ; Clear both substate bytes.
00:DB6D  16   8   STZ $0E           ; Clear admission and animation flags.
00:DB6F  16   8   STZ $2C           ; Also clear +$2C..2D. The creator link, counter and fractions survive these stores.
00:DB71  16   8   SEP #$20          ; Return with byte A and unchanged index width.
00:DB73   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Stage records establish a possible creator chain only. No playthrough verified which vehicle instance fired, how the logical input was bound, or whether a particular request succeeded. The creator trace focuses on the firing states.
- The linked record is used without a local lifetime check. The weapon initializer does not clear fractions or the secondary state. The shared release path clears that state. An arbitrary externally prepared record could behave differently.
- Offset lookup permits four indices by arithmetic. A fourth intended pair and its reachability are unconfirmed. The receiver excerpt shows two possible phase writes and the coordinate cache. It does not enumerate all contacts or prove a given target accepts this weapon.
