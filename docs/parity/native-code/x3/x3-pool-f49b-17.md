# X3 — Ride Armor field modules and collection scheduling

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The type 0 item table selects ID $17 for three Ride Armor modules. I checked each seven-byte record against the matching events/native.json. Stage $03 index 36 at $3C:D9CA has Frog mask $08 at (2624,2516). Stage $04 index 61 at $3C:DE53 has Kangaroo mask $02 at (2864,852). Stage $06 index 15 at $3C:E531 has Hawk mask $04 at (976,1188). Only overlap with the requested ownership bits suppresses the item. Chimera possession is not required here. Collection writes the mask immediately, keeps the collector scheduled under the restricted item scan, counts 16 admitted updates, then releases the gates and retires on distinct visits.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type zero item slot | +$00 | 1 | Status. Bit seven keeps the collector active in the restricted pass. | `80:DAA8`, `80:DACA`, `80:DACE`, `01:F262`, `01:F297`, `02:D92A` |
| Type zero item slot | +$01 | 1 | Even outer phase. Two selects active updates and four retires the module. | `01:F0F5`, `01:F10F`, `01:F293` |
| Type zero item slot | +$02 | 1 | Action offset zero, two, four or six. | `01:F16F`, `01:F1A6`, `01:F1CE`, `01:F20F`, `01:F222` |
| Type zero item slot | +$03 | 1 | Startup flag, then an even collection substate reset on contact. | `01:F17D`, `01:F181`, `01:F1F6`, `01:F231`, `01:F244`, `01:F279` |
| Type zero item slot | +$05 | 2 | World X integer for the ordinary snapshot and retention check. | `80:DAF2`, `02:D58D` |
| Type zero item slot | +$08 | 2 | World Y integer for the ordinary snapshot and retention check. | `80:DAF6`, `02:D59C` |
| Type zero item slot | +$0A | 1 | Type zero ID. Here $17 selects the module bridge. | `80:DB00`, `80:DB02` |
| Type zero item slot | +$0B | 1 | Complete ownership mask. Only exact values one, two and four bypass the default selector. | `01:F101`, `01:F140`, `01:F23D` |
| Type zero item slot | +$0C | 2 | Optional low address of the event byte in bank $7E. Offscreen retirement releases that byte. | `02:D91B`, `02:D924` |
| Type zero item slot | +$11 | 1 | Current attribute byte assembled from the indexed stage mask and shared value. | `01:F11E`, `01:F128`, `01:F12B` |
| Type zero item slot | +$1A | 2 | Signed horizontal speed, initialized to zero. | `01:F185`, `02:D70F`, `02:D715` |
| Type zero item slot | +$1C | 2 | Signed vertical speed in subpixels per update. Negative means falling. The first downward handoff zeros both bytes. | `01:F187`, `01:F1A0`, `01:F1A8`, `01:F1AA`, `01:F1D6`, `01:F1E0`, `02:D707` |
| Type zero item slot | +$1E | 1 | Vertical acceleration $37 in subpixels per update squared. | `01:F18D`, `02:D6FC`, `02:D6FE` |
| Type zero item slot | +$20 | 2 | Bounds address in data bank $06. Active mode refreshes it even before collection substates. | `01:F134`, `01:F2AF`, `01:F2B6` |
| Type zero item slot | +$26 | 1 | Countdown initialized to 16. Reaching zero changes substate without releasing gates on the same visit. | `01:F270`, `01:F273`, `01:F279` |
| Type zero item slot | +$28 | 1 | When nonzero, choose a wider, shallower box and bypass the terrain wrapper. | `01:F113`, `01:F2A8`, `01:D614`, `01:D616` |
| Type zero item slot | +$2B | 1 | Contact bits. Bit three can bypass initial motion. Bit two selects the support branch. | `01:F192`, `01:F194`, `01:F1C4`, `01:F1C6`, `01:F207`, `01:F209` |
| Type zero item slot | +$2F | 1 | Saved attributes cleared at the supported transition. | `01:F12D`, `01:F1CA` |
| Adjacent byte beyond the item slot | +$30 | 1 | Temporary workspace protected by a save and restore. A logical neighbor is not a linked child. | `01:D618`, `01:D61B`, `01:D622` |
| Low WRAM | $1FD7 | 1 | Ownership and equipment byte. The ROM tests overlap on entry and preserves unrelated bits when granting the mask. | `01:F103`, `01:F23F` |
| Low WRAM | $1F25 | 7 | Seven pool mode bytes written to one during collection and cleared together during release. | `01:F248`, `01:F24B`, `01:F24E`, `01:F251`, `01:F254`, `01:F257`, `01:F25A`, `01:F27C`, `01:F28E` |
| Low WRAM | $1F28 | 1 | Item pool mode. Checked again after each handler so the current scan may switch modes between slots. | `80:DAAF`, `80:DADD`, `01:F251`, `01:F285` |
| Low WRAM | $1F4F | 1 | Shared item status, set to six on contact and cleared by phase four. | `01:F1BD`, `01:F1F8`, `01:F226`, `01:F29E` |
| Low WRAM | $09E6 | 1 | Player-side byte explicitly set to one on collection. | `01:F25D` |
| Low WRAM | $09FF | 1 | The low seven player HP bits must be nonzero. | `01:D69E`, `01:D6A1`, `01:D6A3` |
| Low WRAM | $1F1D | 1 | A nonzero guard suppresses pickup before overlap is evaluated. | `01:D6A5`, `01:D6A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4C9` | `1D F5` | `80` | `80:F51D` | `80:DB04` | Type zero table $F49B + 2 * $17 in the dispatcher's program bank. |
| `01:F0FB` | `01 F1` | `01` | `01:F101` | `01:F0F7` | Phase zero tests ownership. |
| `01:F0FD` | `61 F1` | `01` | `01:F161` | `01:F0F7` | Phase two runs the active controller. |
| `01:F0FF` | `9E F2` | `01` | `01:F29E` | `01:F0F7` | Phase four clears the item status and releases the slot. |
| `01:F175` | `7D F1` | `01` | `01:F17D` | `01:F171` | Action zero initializes motion. |
| `01:F177` | `C4 F1` | `01` | `01:F1C4` | `01:F171` | Action two handles falling. |
| `01:F179` | `03 F2` | `01` | `01:F203` | `01:F171` | Action four checks support. |
| `01:F17B` | `31 F2` | `01` | `01:F231` | `01:F171` | Action six runs collection. |
| `01:F237` | `3D F2` | `01` | `01:F23D` | `01:F233` | Substate zero grants ownership. |
| `01:F239` | `73 F2` | `01` | `01:F273` | `01:F233` | Substate two counts down. |
| `01:F23B` | `7C F2` | `01` | `01:F27C` | `01:F233` | Substate four restores scheduling. |
| `01:F132` | `A2 D8` | `06` | `06:D8A2` | `01:F131` | Ordinary bounds word in the standard item data bank. |
| `01:F2AD` | `DF D4` | `06` | `06:D4DF` | `01:F2AC` | Retrieval box, half extents 16 and 6. |
| `01:F2B4` | `A2 D8` | `06` | `06:D8A2` | `01:F2B3` | Restore the ordinary centered box, half extents 8 and 8. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Ordinary item dispatcher. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Restricted item dispatcher. |
| `80:F51E` | `F5 F0 01` | encoded | `01:F0F5` | `80:F51D` | The type zero bridge calls the module controller across banks. |
| `01:F109` | `28 D9 02` | encoded | `02:D928` | `01:F108` | Already-owned suppression. |
| `01:F162` | `8A D5 02` | encoded | `02:D58A` | `01:F161` | Retention before action dispatch. |
| `01:F168` | `17 D9 02` | encoded | `02:D917` | `01:F167` | Release with an optional event backlink. |
| `01:F16D` | `A6 F2` | `01` | `01:F2A6` | `01:F16C` | Bounds selection before the action. |
| `01:F199` | `F8 D6 02` | encoded | `02:D6F8` | `01:F198` | First movement request. |
| `01:F1D1` | `F8 D6 02` | encoded | `02:D6F8` | `01:F1D0` | Regular fall step. |
| `01:F1E9` | `14 D6 01` | encoded | `01:D614` | `01:F1E8` | Terrain wrapper. |
| `01:F1ED` | `9E D6 01` | encoded | `01:D69E` | `01:F1EC` | Player pickup guard. |
| `01:F1FC` | `31 F2` | `01` | `01:F231` | `01:F1FB` | Immediate collection setup while falling. |
| `01:F22A` | `31 F2` | `01` | `01:F231` | `01:F229` | Immediate collection setup while supported. |
| `01:F265` | `E8 D0 04` | encoded | `04:D0E8` | `01:F264` | Begin the shared player-side transition. |
| `01:F29A` | `30 D1 04` | encoded | `04:D130` | `01:F299` | Run the paired transition helper. |
| `01:F2A2` | `28 D9 02` | encoded | `02:D928` | `01:F2A1` | Ordinary release after collection. |
| `01:D61E` | `F7 C0 04` | encoded | `04:C0F7` | `01:D61D` | Common terrain solver. |
| `01:D6B0` | `5C CC 04` | encoded | `04:CC5C` | `01:D6AF` | Player overlap test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DAA0

Ordinary item scheduling covers sixteen $30-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Begin at $1518.
80:DAA5  16   8   TCD               ; Install the item as direct page.
80:DAA6  16   8   SEP #$30          ; Use byte A and byte indexes.
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF      ; Skip empty items.
80:DAAC   8   8   JSR $DAF0         ; Dispatch the slot through the coordinate snapshot.
80:DAAF   8   8   LDA $1F28         ; Recheck the item mode after the handler returns.
80:DAB2   8   8   BNE $80:DADD      ; A newly collected module can redirect the rest of this scan.
80:DAB4   8   8   REP #$21          ; Use word A with carry clear.
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Add one item stride.
80:DABA  16   8   CMP #$1818        ; Stop before $1818.
80:DABD  16   8   BCC $80:DAA5      ; Loop on unsigned lower.
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAC2

Restricted item scheduling selects active items with status bit 7.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518        ; Begin at the same first slot.
80:DAC7  16   8   TCD
80:DAC8  16   8   SEP #$30          ; Force byte widths for the status check.
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD      ; Empty slots advance without dispatch.
80:DACE   8   8   BPL $80:DAD5      ; A nonnegative status branches around the controller.
80:DAD0   8   8   JSR $DAFA         ; Negative status reaches the shared dispatcher after the coordinate snapshot.
80:DAD3   8   8   BRA $80:DADD      ; Continue through the restricted mode check.
```

### 80:DAD5

The scan can switch back immediately when collection unfreezes the pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DAD5   8   8   LDA $0E
80:DAD7   8   8   BPL $80:DADD      ; Test the sign of +$0E for a separate submission service.
80:DAD9   8   8   JSL $02D611       ; This path does not run the item controller.
80:DADD   8   8   LDA $1F28         ; Reload the mode after each slot.
80:DAE0   8   8   BEQ $80:DAAF      ; Zero returns to the ordinary advance path.
80:DAE2   8   8   REP #$21
80:DAE4  16   8   TDC
80:DAE5  16   8   ADC #$0030        ; Advance by the common stride.
80:DAE8  16   8   CMP #$1818        ; Use the same upper bound.
80:DAEB  16   8   BCC $80:DAC7
80:DAED  16   8   SEP #$30
80:DAEF   8   8   RTS
```

### 80:DAF0

The two modes share a bank-$80 word table for type zero.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20          ; Use word A for the ordinary position snapshot.
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Copy X to +$22.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Copy Y to +$24.
80:DAFA  16   8   SEP #$20          ; Restricted dispatch rejoins here with byte A already selected.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:DB00   8   8   LDA $0A           ; Read the type 0 ID.
80:DB02   8   8   ASL A             ; Double $17 to $2E.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Read $80:F4C9 and jump in the same program bank.
```

### 80:F51D

Item $17 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F51D   8   8   JSL $01F0F5       ; Call the bank-$01 controller with the current slot as direct page.
80:F521   8   8   RTS               ; Return to the near caller of the item dispatcher.
```

### 01:F0F5

The phase is already an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F5   8   8   LDX $01           ; Read +$01 in byte X.
01:F0F7   8   8   JSR ($F0FB,X)     ; Call initialization, active control or retirement through the program bank.
01:F0FA   8   8   RTL               ; Return across banks to the bridge.
```

### 01:F101

Suppress a module if any requested bit is already owned.

```asm
; Source    M   X   Instruction       Interpretation
01:F101   8   8   LDA $0B           ; Read the complete placement mask.
01:F103   8   8   BIT $1FD7         ; Test its overlap with $1FD7, independently of the other models.
01:F106   8   8   BEQ $01:F10D      ; Zero permits setup.
01:F108   8   8   JSL $02D928       ; Clear only the slot header and control words. This bypasses event-link release.
01:F10C   8   8   RTS               ; Return without an active phase.
```

### 01:F10D

Initialize a new module and distinguish the exact placement masks.

```asm
; Source    M   X   Instruction       Interpretation
01:F10D   8   8   LDA #$02
01:F10F   8   8   STA $01           ; Set outer phase two.
01:F111   8   8   STZ $12           ; Clear the control byte.
01:F113   8   8   STZ $28           ; Start without the alternate retrieval box.
01:F115   8   8   LDA $7F823B
01:F119   8   8   STA $18           ; Save the shared resource selector.
01:F11B   8   8   LDX $1FAE         ; Read the current stage.
01:F11E   8   8   LDA $B3A2,X       ; The ordinary data bank gives $20 for the three stage entries.
01:F121   8   8   STA $0000
01:F124   8   8   LDA $7F833B
01:F128   8   8   ORA $0000         ; Combine the shared attribute byte with the stage mask.
01:F12B   8   8   STA $11           ; Set current attributes.
01:F12D   8   8   STA $2F           ; Save the same byte at +$2F.
01:F12F   8   8   REP #$20          ; Widen A for the box address.
01:F131  16   8   LDA #$D8A2
01:F134  16   8   STA $20           ; Install $D8A2 in the ordinary data bank.
01:F136  16   8   SEP #$20          ; Return to byte A.
01:F138   8   8   JSL $02D636       ; Submit the starting position.
01:F13C   8   8   LDA #$3E
01:F13E   8   8   STA $16           ; Set the shared group selector.
01:F140   8   8   LDA $0B           ; Use exact byte comparisons for state selection.
01:F142   8   8   CMP #$01
01:F144   8   8   BEQ $01:F152      ; Mask one selects zero. This is outside the three static placements.
01:F146   8   8   CMP #$02
01:F148   8   8   BEQ $01:F156      ; Mask two selects five.
01:F14A   8   8   CMP #$04
01:F14C   8   8   BEQ $01:F15A      ; Mask four selects six.
01:F14E   8   8   LDA #$07          ; Other values including eight select seven.
01:F150   8   8   BRA $01:F15C      ; Join the shared setup call.
```

### 01:F152

Selector for mask one.

```asm
; Source    M   X   Instruction       Interpretation
01:F152   8   8   LDA #$00          ; Use selector zero.
01:F154   8   8   BRA $01:F15C
```

### 01:F156

Kangaroo selector.

```asm
; Source    M   X   Instruction       Interpretation
01:F156   8   8   LDA #$05          ; Use selector five.
01:F158   8   8   BRA $01:F15C
```

### 01:F15A

Hawk selector and common exit.

```asm
; Source    M   X   Instruction       Interpretation
01:F15A   8   8   LDA #$06          ; Use selector six.
01:F15C   8   8   JSL $04B967       ; Initialize the chosen state.
01:F160   8   8   RTS               ; Finish before any physics step.
```

### 01:F161

Every active update starts with the camera retention test.

```asm
; Source    M   X   Instruction       Interpretation
01:F161   8   8   JSL $02D58A       ; Check the wider camera window before any action.
01:F165   8   8   BCC $01:F16C      ; Carry clear admits the update.
01:F167   8   8   JSL $02D917       ; Clear the event-link byte if present and release this slot.
01:F16B   8   8   RTS               ; The offscreen service returns byte A and word indexes. Only returns follow.
```

### 01:F16C

Refresh the bounds and select an action.

```asm
; Source    M   X   Instruction       Interpretation
01:F16C   8   8   JSR $F2A6         ; Choose the ordinary or retrieval box.
01:F16F   8   8   LDX $02           ; Read the even action byte.
01:F171   8   8   JSR ($F175,X)     ; Select start, falling, supported or collection.
01:F174   8   8   RTS               ; Return to the phase handler.
```

### 01:F17D

Action zero has a separate setup update.

```asm
; Source    M   X   Instruction       Interpretation
01:F17D   8   8   LDX $03           ; Test the initial substate.
01:F17F   8   8   BNE $01:F192      ; A nonzero substate proceeds to the motion gate.
01:F181   8   8   INC $03           ; Mark initialization complete.
01:F183   8   8   REP #$20          ; Widen the accumulator for both velocity clears.
01:F185  16   8   STZ $1A           ; Zero horizontal velocity.
01:F187  16   8   STZ $1C           ; Zero vertical velocity.
01:F189  16   8   SEP #$20
01:F18B   8   8   LDA #$37
01:F18D   8   8   STA $1E           ; Set downward acceleration $37, decimal 55 subpixels per update squared.
01:F18F   8   8   STZ $1F           ; Clear the other acceleration byte.
01:F191   8   8   RTS               ; Stop before motion.
```

### 01:F192

Transition to falling when bit 3 is set or velocity has become negative.

```asm
; Source    M   X   Instruction       Interpretation
01:F192   8   8   LDA $2B
01:F194   8   8   BIT #$08          ; Test bit 3 in +$2B.
01:F196   8   8   BNE $01:F1A4      ; A set bit skips motion and goes straight to transition.
01:F198   8   8   JSL $02D6F8       ; Integrate using the common item movement service.
01:F19C   8   8   JSL $02D636       ; Submit the updated position.
01:F1A0   8   8   LDA $1D           ; Read the signed high byte of vertical speed.
01:F1A2   8   8   BPL $01:F1AD      ; Nonnegative speed leads to collision and pickup checks.
01:F1A4   8   8   LDA #$02
01:F1A6   8   8   STA $02           ; Enter falling action two.
01:F1A8   8   8   STZ $1C           ; Discard both bytes of vertical speed after integration.
01:F1AA   8   8   STZ $1D
01:F1AC   8   8   RTS               ; The transition visit skips pickup and animation.
```

### 01:F1AD

Early contact route for a nonnegative vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:F1AD   8   8   JSL $01D614       ; Run the item interaction service.
01:F1B1   8   8   JSL $01D69E       ; Check pickup eligibility.
01:F1B5   8   8   BEQ $01:F1C3      ; A zero result skips collection.
01:F1B7   8   8   LDA #$06
01:F1B9   8   8   STA $02           ; Set action six.
01:F1BB   8   8   STZ $03           ; Clear the collection substate.
01:F1BD   8   8   STA $1F4F         ; Publish six to the shared item status.
01:F1C0   8   8   JSR $F231         ; Run the first collection substate immediately.
01:F1C3   8   8   RTS
```

### 01:F1C4

Falling checks support from the previous pass, integrates and then limits the stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:F1C4   8   8   LDA $2B
01:F1C6   8   8   BIT #$04          ; Test bit two of the contact byte.
01:F1C8   8   8   BEQ $01:F1D0      ; Clear means keep falling.
01:F1CA   8   8   STZ $2F           ; Clear +$2F on the transition.
01:F1CC   8   8   LDA #$04
01:F1CE   8   8   STA $02           ; Select action four but continue the falling update.
01:F1D0   8   8   JSL $02D6F8       ; Apply movement before limiting speed.
01:F1D4   8   8   REP #$20          ; Read the complete vertical word.
01:F1D6  16   8   LDA $1C
01:F1D8  16   8   CMP #$FB00        ; Compare with $FB00, signed minus 1280 subpixels.
01:F1DB  16   8   BPL $01:F1E2      ; BPL tests bit 15 of the difference. In the normal falling range, speeds at or above minus five pixels keep their value.
01:F1DD  16   8   LDA #$FB00
01:F1E0  16   8   STA $1C           ; Clamp the stored speed to minus five pixels per update.
01:F1E2  16   8   SEP #$20
01:F1E4   8   8   JSL $02D636       ; Submit the updated position.
01:F1E8   8   8   JSL $01D614       ; Refresh interactions.
01:F1EC   8   8   JSL $01D69E       ; Check player collection.
01:F1F0   8   8   BEQ $01:F1FE      ; Without contact go directly to the final advance.
01:F1F2   8   8   LDA #$06
01:F1F4   8   8   STA $02           ; Select collection.
01:F1F6   8   8   STZ $03           ; Reset its substate.
01:F1F8   8   8   STA $1F4F         ; Publish six.
01:F1FB   8   8   JSR $F231         ; Perform collection setup on this visit.
01:F1FE   8   8   JSL $04B94A       ; Advance the state even after starting collection.
01:F202   8   8   RTS
```

### 01:F203

Supported action checks interactions before rechecking bit two.

```asm
; Source    M   X   Instruction       Interpretation
01:F203   8   8   JSL $01D614       ; Refresh interaction state.
01:F207   8   8   LDA $2B
01:F209   8   8   BIT #$04          ; Test support.
01:F20B   8   8   BNE $01:F216      ; Keep action four only when bit two remains set.
01:F20D   8   8   LDA #$02
01:F20F   8   8   STA $02           ; Return to falling.
01:F211   8   8   STZ $1C           ; Clear both vertical velocity bytes.
01:F213   8   8   STZ $1D
01:F215   8   8   RTS               ; No pickup or advance on this loss-of-support path.
```

### 01:F216

Supported item remains eligible for pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:F216   8   8   JSL $02D636       ; Request submission.
01:F21A   8   8   JSL $01D69E       ; Check the player.
01:F21E   8   8   BEQ $01:F22C      ; Skip to the shared advance on zero.
01:F220   8   8   LDA #$06
01:F222   8   8   STA $02           ; Switch to collection.
01:F224   8   8   STZ $03           ; Reset the substate.
01:F226   8   8   STA $1F4F         ; Publish six.
01:F229   8   8   JSR $F231         ; Perform collection setup immediately.
01:F22C   8   8   JSL $04B94A       ; Advance even after the first collection call.
01:F230   8   8   RTS
```

### 01:F231

Collection uses a nested table.

```asm
; Source    M   X   Instruction       Interpretation
01:F231   8   8   LDX $03           ; Read +$03 as an even offset.
01:F233   8   8   JSR ($F237,X)     ; Call setup, countdown or release.
01:F236   8   8   RTS
```

### 01:F23D

Grant ownership and restrict updates before starting the timer.

```asm
; Source    M   X   Instruction       Interpretation
01:F23D   8   8   LDA $0B           ; Reload the placement byte.
01:F23F   8   8   TSB $1FD7         ; OR its bits into $1FD7 without changing existing ownership.
01:F242   8   8   LDA #$02
01:F244   8   8   STA $03           ; Select substate two.
01:F246   8   8   LDA #$01
01:F248   8   8   STA $1F25         ; Begin setting seven consecutive scheduling bytes to one.
01:F24B   8   8   STA $1F26
01:F24E   8   8   STA $1F27
01:F251   8   8   STA $1F28         ; The item pool now checks status bit seven for continued execution.
01:F254   8   8   STA $1F29
01:F257   8   8   STA $1F2A
01:F25A   8   8   STA $1F2B         ; Set the last gate at $1F2B.
01:F25D   8   8   STA $09E6         ; Write the same one to $09E6.
01:F260   8   8   LDA #$80
01:F262   8   8   TSB $00           ; Set status bit seven without clearing the active bit.
01:F264   8   8   JSL $04D0E8       ; Invoke the shared transition service.
01:F268   8   8   LDA #$19
01:F26A   8   8   JSL $01802B       ; Issue the collection cue request.
01:F26E   8   8   LDA #$10
01:F270   8   8   STA $26           ; Load a 16-update countdown.
01:F272   8   8   RTS               ; Setup does not consume the first count.
```

### 01:F273

Each admitted countdown visit consumes one count.

```asm
; Source    M   X   Instruction       Interpretation
01:F273   8   8   DEC $26           ; Decrement the byte.
01:F275   8   8   BNE $01:F27B      ; Nonzero returns immediately.
01:F277   8   8   LDA #$04
01:F279   8   8   STA $03           ; Zero selects release substate four.
01:F27B   8   8   RTS               ; The gates remain set until another dispatch.
```

### 01:F27C

Release the scheduling restrictions before retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:F27C   8   8   STZ $1F25         ; Begin clearing all seven scheduling bytes.
01:F27F   8   8   STZ $1F26
01:F282   8   8   STZ $1F27
01:F285   8   8   STZ $1F28         ; Clear the item mode before the pool rechecks it.
01:F288   8   8   STZ $1F29
01:F28B   8   8   STZ $1F2A
01:F28E   8   8   STZ $1F2B         ; Clear the final mode byte.
01:F291   8   8   LDA #$04
01:F293   8   8   STA $01           ; Queue phase four on the next dispatch.
01:F295   8   8   LDA #$80
01:F297   8   8   TRB $00           ; Clear status bit seven only.
01:F299   8   8   JSL $04D130       ; Run the companion service. This local sequence does not explicitly clear $09E6.
01:F29D   8   8   RTS               ; The slot remains active until its phase-four visit.
```

### 01:F29E

Final retirement is distinct from the release visit.

```asm
; Source    M   X   Instruction       Interpretation
01:F29E   8   8   STZ $1F4F         ; Clear the shared item status.
01:F2A1   8   8   JSL $02D928       ; Release the ordinary slot without clearing an event backlink.
01:F2A5   8   8   RTS               ; Return to the outer dispatcher.
```

### 01:F2A6

Select the larger retrieval bounds.

```asm
; Source    M   X   Instruction       Interpretation
01:F2A6   8   8   REP #$10          ; Use word X while retaining byte A.
01:F2A8   8  16   LDA $28           ; Read the retrieval flag.
01:F2AA   8  16   BEQ $01:F2B3      ; Zero requests ordinary bounds.
01:F2AC   8  16   LDX #$D4DF
01:F2AF   8  16   STX $20           ; Install $D4DF for nonzero.
01:F2B1   8  16   BRA $01:F2B8      ; Join the width restore.
```

### 01:F2B3

Restore the ordinary box and byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:F2B3   8  16   LDX #$D8A2        ; Load the ordinary bounds.
01:F2B6   8  16   STX $20           ; Install $D8A2.
01:F2B8   8  16   SEP #$10          ; Restore byte indexes.
01:F2BA   8   8   RTS
```

### 01:D614

The item terrain wrapper protects a byte past the end of its own record.

```asm
; Source    M   X   Instruction       Interpretation
01:D614   8   8   LDA $28           ; Read the retrieval flag.
01:D616   8   8   BNE $01:D624      ; Nonzero skips the entire terrain call.
01:D618   8   8   LDA $30           ; Read direct page +$30. In the ordinary item pool this is the next record's status, or $1818 at the last slot.
01:D61A   8   8   PHA               ; Save that byte on the stack.
01:D61B   8   8   STZ $30           ; Clear the adjacent byte temporarily.
01:D61D   8   8   JSL $04C0F7       ; Run the shared terrain routine with this item's direct page.
01:D621   8   8   PLA               ; Recover the saved byte.
01:D622   8   8   STA $30           ; Restore the adjacent byte before the caller continues.
01:D624   8   8   RTL               ; Return without transferring ownership of any neighbor.
```

### 01:D69E

Contact requires positive masked HP, a clear global guard and a successful player overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D69E   8   8   LDA $09FF         ; Read the player HP byte.
01:D6A1   8   8   AND #$7F          ; Discard bit seven.
01:D6A3   8   8   BEQ $01:D6BA      ; Zero rejects the pickup.
01:D6A5   8   8   LDA $1F1D         ; Read the separate guard at $1F1D.
01:D6A8   8   8   BNE $01:D6BA      ; Nonzero rejects the pickup.
01:D6AA   8   8   REP #$10          ; Use word X for the player pointer.
01:D6AC   8  16   LDX #$09D8        ; Target player slot $09D8.
01:D6AF   8  16   JSL $04CC5C       ; Call the overlap service with the item as direct page.
01:D6B3   8  16   SEP #$10          ; Restore byte indexes without changing carry.
01:D6B5   8   8   BCC $01:D6BA      ; Carry clear rejects the pickup.
01:D6B7   8   8   LDA #$01          ; Return one for success.
01:D6B9   8   8   RTL               ; Z is clear on success.
```

### 01:D6BA

Rejected pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BA   8   8   LDA #$00          ; Return zero with Z set.
01:D6BC   8   8   RTL
```

### 02:D58A

Item retention uses unsigned translated camera-relative comparisons.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20          ; Widen A for the integer positions.
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract the foreground camera X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040        ; Add 64 modulo 65536.
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Carry set rejects X outside the ordinary interval from minus 64 through 319.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract the camera Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Carry set rejects Y outside minus 64 through 287.
02:D5A8  16   8   SEP #$20          ; Restore byte A, retaining carry.
02:D5AA   8   8   RTL               ; The caller branches on carry.
```

### 02:D917

Offscreen retirement clears the linked event byte first.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use a word index for the link.
02:D91B   8  16   LDX $0C           ; Read the low WRAM event address.
02:D91D   8  16   BEQ $02:D928      ; Skip the event clear if the address is zero.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Use bank $7E for the event write.
02:D924   8  16   STZ $0000,X       ; Clear one byte through X. The accumulator remains byte-sized.
02:D927   8  16   PLB               ; Restore the data bank. Continue with word indexes into the common release.
```

### 02:D928

The common release is also entered directly with byte indexes. No indexed operands depend on that distinction.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen A only.
02:D92A  16   8   STZ $00           ; Clear status and phase.
02:D92C  16   8   STZ $02           ; Clear action and substate.
02:D92E  16   8   STZ $0E           ; Clear +$0E and +$0F.
02:D930  16   8   SEP #$20          ; Restore byte A.
02:D932   8   8   RTL               ; Return without a separate event clear on the direct route.
```

### 02:D6F8

Apply byte accelerations to signed word velocities before integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Save the caller widths.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E           ; Read the low acceleration byte and its neighbor.
02:D6FE  16   8   AND #$00FF        ; Keep just the unsigned vertical acceleration.
02:D701  16   8   SBC $1C           ; Subtract the previous vertical speed.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; After complement and increment, store previous speed minus acceleration modulo 65536. The first value is $FFC9.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A           ; Do the same for horizontal speed.
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; The module initialized this acceleration to zero.
02:D717  16   8   BRA $02:D78F      ; Branch to the integration tail while the caller's status remains stacked.
```

## Sources

- `docs/levels/native-spatial-triggers.md`
- `XSharp/Engine/Entities/Items/RideArmorModule.cs`
- `XSharp.Tests/X3RideArmorModuleTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`

## Open questions

- RideArmorModule.OnCollecting adds the model to the session and calls Freeze(16). X3RideArmorModuleTests checks immediate removal marking and a 16-frame hold. The original slot stays active through the countdown, the separate release visit and the later cleanup. A global freeze counter alone does not establish equivalent scheduling for the remaining slots in the same scan.
- C# defines only masks two, four and eight. Its Owned property requires all requested bits and OnSpawn rejects undefined models. The ROM suppresses on any overlap, accepts the mask-one selector and falls back to seven for other values. The three verified placements do not distinguish the predicates.
- The controller checks retention before the timer on every active dispatch. If a camera change forced the offscreen branch during the countdown, the local path would bypass the gate-clearing substate. Whether that is reachable is unresolved. The external writer of the retrieval flag, player-side transition details and live update timing remain unverified.
- This is static revision-specific review. The packaged levels and existing tests were read. No runtime, movie, or HunterBaseStudio implementation parity was measured.
