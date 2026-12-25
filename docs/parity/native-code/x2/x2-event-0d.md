# X2 — Unplaced BG2 controller with two rising pages

X2 USA, headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Only type 2 ID $0D in the 35-word directory reaches $2A:FA49. Within unsigned player X [$0B00,$0C20), player Y below $0300 selects mode $02 half-speed tracking. Y at or above $0300 starts two hidden BG2 rises at (0,$0400) and ($0100,$0400), then enables BG2 on the main screen and holds the second page. The local band transition rewrites the action before dispatch on the same update. A stable band reaches an idle RTS after its action. The left exit clears linked placement status, while the right exit leaves it unchanged. This root reads neither the source parameter nor the marker position. All 13 X2 native event streams matched the inventory hashes and contained 529 type 2 placements, none for $0D. The entry is verified statically without evidence of normal stage activation.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$00 | 1 | Ordinary dispatch accepts any nonzero status. Restricted dispatch requires bit 7. The usual stream path turns the leading zero byte into one. | `00:DD8B`, `80:D066`, `80:D087`, `00:DB5E` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$01 | 1 | Initialization latch. First entry increments zero, and retirement clears it as part of the leading word. | `2A:FA49`, `2A:FA4D`, `00:DB5E` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$02 | 1 | Even action offset. Values $00, $02 and $04 select follow, rise phases and idle respectively. | `2A:FA51`, `2A:FA77`, `2A:FA90`, `2A:FADB`, `2A:FAFD`, `00:DB60` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$03 | 1 | Nested phase offset. Zero starts the first rise, two waits to start the second and four waits to reveal the page. | `2A:FA93`, `2A:FAA0`, `2A:FAC3`, `2A:FAFF` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$04 | 1 | Current Y band. Initial sentinel four guarantees the first in-range classification differs from zero or two. | `2A:FA55`, `2A:FA70`, `2A:FAF7` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$05 | 1 | Streamed marker X low byte repurposed as the previous band. The original coordinate is overwritten before the band comparison. | `00:DD81`, `2A:FA72`, `2A:FAF9` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$0A | 1 | Stream ID. Selector $0D becomes byte offset $1A after doubling. | `00:DD75`, `80:D06A`, `80:D08B` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$0B | 1 | Parameter copied verbatim from the stream. No access to this offset occurs in the reviewed event handler or its classifier. | `00:DD7B` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$0C | 2 | Optional bank-$7E link to the source status. The left exit clears one byte there if the link is nonzero. | `00:DD92`, `00:DB4F`, `00:DB58` |
| Type 2 slot, D=$1D18+$10*i for i=0 through 15 | +$0E | 2 | Last word cleared by either retirement route. | `00:DB62` |
| Low WRAM | $09DD | 2 | Player integer X in pixels, tested unsigned against the right edge first and then the left edge. | `2A:FA59`, `2A:FA5C`, `2A:FA65` |
| Low WRAM | $09E0 | 2 | Player integer Y in pixels, tested unsigned. Increasing values move downward. | `2A:FAEB`, `2A:FAEE` |
| ROM $06:F174 | +$00 | 2 | Little-endian threshold $0300 under normal DBR=$06. This comparison uses X=0 and no alternative threshold. | `2A:FAE9`, `2A:FAEE` |
| Low WRAM | $00C1 | 1 | Main-screen mask mirror. Bit $02 controls BG2 on the main screen. This does not determine visibility through every other display path. | `2A:FAB4`, `2A:FADF`, `08:849E`, `08:84A1` |
| Low WRAM | $1F2A | 1 | Zero selects the ordinary type 2 pass and nonzero selects the restricted pass. | `00:CF3C`, `00:CF3F` |
| Low WRAM | $1F3A | 2 | The low byte is a busy flag set to six by a rise request and polled for zero. Completion clears two bytes with M=16. The adjacent high byte is not polled by this controller. | `00:E032`, `2A:FABC`, `2A:FAD4`, `00:E005` |
| Secondary camera, D=$1E98 | +$00 | 1 | Update gate at $1E98. The follow action increments it, while hold clears it. | `2A:FA8B`, `00:E014`, `00:DEF5` |
| Secondary camera, D=$1E98 | +$01 | 1 | Selector at $1E99. Byte offsets $02, $06 and $0C request tracking, rising and holding. | `2A:FA85`, `00:E00E`, `00:E02C`, `00:DEF0`, `00:E001` |
| Secondary camera, D=$1E98 | +$02 | 1 | Rise substate at $1E9A. Zero initializes and two steps toward the saved endpoint. | `00:E02F`, `00:DFDB`, `00:DFF0`, `00:E003` |
| Secondary camera, D=$1E98 | +$03 | 1 | Previous mode at $1E9B. Restored through X before the combined phase and saved-mode word is cleared. | `00:E027`, `00:DFFF`, `00:E003` |
| Secondary camera, D=$1E98 | +$05 | 2 | Integer BG2 X at $1E9D. First page X is zero and the second is $0100, assembled in two byte writes. | `2A:FAA7`, `2A:FAC7`, `2A:FACC`, `00:E082`, `00:DEFC` |
| Secondary camera, D=$1E98 | +$08 | 2 | Integer BG2 Y at $1EA0. The first rise is requested at $0400. The second request preserves the current Y. | `2A:FAAD`, `00:E08C`, `00:DFE4`, `00:DFEC`, `00:DFF9`, `00:DF01` |
| Secondary camera, D=$1E98 | +$0A | 2 | Horizontal offset added to half the foreground X coordinate. The event does not reset it. | `00:E080` |
| Secondary camera, D=$1E98 | +$0C | 2 | Vertical offset added to half the foreground Y coordinate. | `00:E08A` |
| Secondary camera, D=$1E98 | +$12 | 1 | Gate at $1EAA. Zero permits snapshots of both current coordinates before dispatch. | `2A:FA88`, `00:E011`, `00:DEE4` |
| Secondary camera, D=$1E98 | +$1C | 2 | Saved integer Y used to end one rise. | `00:DFE6`, `00:DFFB` |
| Secondary camera, D=$1E98 | +$22 | 2 | Previous X word used for page and movement corrections. | `00:DEEA`, `00:DF2D` |
| Secondary camera, D=$1E98 | +$24 | 2 | Previous Y word used for the corresponding vertical checks. | `00:DEEE`, `00:DF72` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F852` | `BB F8` | `80` | `80:F8BB` | `80:D06E` | Only ID $0D among the 35 program-bank words at $80:F838 reaches this veneer. The restricted loop at $80:D08F uses the same table. Bank $00 is its LoROM mirror. |
| `80:F8BC` | `49 FA 2A` | encoded | `2A:FA49` | `80:F8BB` | Long destination for the sole matching JSL followed by RTS. |
| `2A:FA62` | `5C DB 00` | encoded | `00:DB5C` | `2A:FA61` | Right edge uses direct retirement, preserving linked status. |
| `2A:FA6B` | `4B DB 00` | encoded | `00:DB4B` | `2A:FA6A` | Left edge retires and rearms a nonzero source link. |
| `2A:FA75` | `E7 FA` | `2A` | `2A:FAE7` | `2A:FA74` | Compute the Y classification before reading the action offset. |
| `2A:FA7D` | `83 FA` | `2A` | `2A:FA83` | `2A:FA79` | Action offset zero selects half-speed tracking. |
| `2A:FA7F` | `93 FA` | `2A` | `2A:FA93` | `2A:FA79` | Action offset two selects the nested rise dispatcher. |
| `2A:FA81` | `BB FA` | `2A` | `2A:FABB` | `2A:FA79` | Action offset four targets a shared RTS, without invoking the first rise. |
| `2A:FA98` | `9E FA` | `2A` | `2A:FA9E` | `2A:FA95` | Phase zero starts the first hidden rise. |
| `2A:FA9A` | `BC FA` | `2A` | `2A:FABC` | `2A:FA95` | Phase two waits for the first completion and starts the second rise. |
| `2A:FA9C` | `D4 FA` | `2A` | `2A:FAD4` | `2A:FA95` | Phase four waits for the second completion and enables BG2. |
| `2A:FAB8` | `19 E0 00` | encoded | `00:E019` | `2A:FAB7` | Long request for the first vertical rise. |
| `2A:FAD0` | `19 E0 00` | encoded | `00:E019` | `2A:FACF` | Long request for the second vertical rise. |
| `2A:FAE3` | `09 E0 00` | encoded | `00:E009` | `2A:FAE2` | Install the hold mode after restoring the display bit. |
| `00:E01A` | `1D E0` | `00` | `00:E01D` | `00:E019` | Shared short initializer for both requests. |
| `00:CF2D` | `DC DE` | `00` | `00:DEDC` | `00:CF2C` | The camera step precedes the type 2 pass when $1F2B is clear. |
| `00:DF0B` | `24 DF` | `00` | `00:DF24` | `00:DEF2` | Secondary selector $02 reaches the half-camera tracking code. |
| `00:DF0F` | `DB DF` | `00` | `00:DFDB` | `00:DEF2` | Secondary selector $06 dispatches rise phases. |
| `00:DF15` | `23 DF` | `00` | `00:DF23` | `00:DEF2` | Secondary selector $0C holds the page through a direct RTS. |
| `00:DF25` | `85 E0` | `00` | `00:E085` | `00:DF24` | Calculate the vertical half-speed target. |
| `00:DF28` | `7B E0` | `00` | `00:E07B` | `00:DF27` | Calculate the horizontal half-speed target. |
| `00:DFE0` | `E4 DF` | `00` | `00:DFE4` | `00:DFDD` | Rise offset zero snapshots Y and adds one page. |
| `00:DFE2` | `F3 DF` | `00` | `00:DFF3` | `00:DFDD` | Rise offset two moves upward and acknowledges completion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8BB

Enter the controller from the type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F8BB   8   8   JSL $2AFA49       ; Call $2A:FA49 with D still pointing at the small event record. The inventory uses the $80 mirror of bank $00.
80:F8BF   8   8   RTS               ; Return to the indexed JSR in the slot loop, including after an RTL from a retirement tail.
```

### 2A:FA49

Initialize once, then test the exclusive right edge first.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA49   8   8   LDX $01           ; Index width is eight bits from the slot loop. Read only the initialization byte.
2A:FA4B   8   8   BNE $2A:FA57      ; A nonzero latch skips both initial values.
2A:FA4D   8   8   INC $01           ; Mark the first visit.
2A:FA4F   8   8   LDA #$04
2A:FA51   8   8   STA $02           ; Seed action offset four, the idle entry.
2A:FA53   8   8   LDA #$04
2A:FA55   8   8   STA $04           ; Seed band four, distinct from either possible classification.
2A:FA57   8   8   REP #$20          ; Widen A while retaining a byte X.
2A:FA59  16   8   LDA $09DD         ; Read the integer player X coordinate, independent of the marker.
2A:FA5C  16   8   CMP #$0C20        ; Compare against 3104 pixels.
2A:FA5F  16   8   BCC $2A:FA65      ; Unsigned values below this limit still need the left-edge test.
2A:FA61  16   8   JML $00DB5C       ; X at or beyond the right edge frees the slot without clearing linked status.
```

### 2A:FA65

Apply the inclusive left edge.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA65  16   8   CMP #$0B00        ; Reuse the same X word and compare against 2816 pixels.
2A:FA68  16   8   BCS $2A:FA6E      ; X equal to $0B00 is inside the active interval.
2A:FA6A  16   8   JML $00DB4B       ; A smaller coordinate takes the linked-status reset tail.
```

### 2A:FA6E

Classify and dispatch within the same update.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA6E  16   8   SEP #$20          ; Incoming A is a word from the X comparisons. SEP restores byte A.
2A:FA70   8   8   LDA $04           ; Load the previously remembered band.
2A:FA72   8   8   STA $05           ; Save it over the original low byte of marker X.
2A:FA74   8   8   JSR $FAE7         ; Recompute the band from player Y and reset the action on a change.
2A:FA77   8   8   LDX $02           ; Read the resulting byte offset after classification.
2A:FA79   8   8   JSR ($FA7D,X)     ; Call one of three program-bank words at $FA7D. No local bounds check is present.
2A:FA7C   8   8   RTL               ; Return to the veneer after the action's RTS.
```

### 2A:FA83

Action zero selects half-speed camera following.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA83   8   8   LDA #$02
2A:FA85   8   8   STA $1E99         ; Store mode $02 in the secondary camera.
2A:FA88   8   8   STZ $1EAA         ; Clear the byte that blocks copying the previous BG2 position.
2A:FA8B   8   8   INC $1E98         ; Increment the secondary update byte. This is an increment, so repeated transitions can accumulate.
2A:FA8E   8   8   LDA #$04
2A:FA90   8   8   STA $02           ; Return the local action to idle. No write to $00C1 or $1F3A occurs in this action.
2A:FA92   8   8   RTS
```

### 2A:FA93

Action two dispatches its own phase.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA93   8   8   LDX $03           ; Read the phase as an even byte offset.
2A:FA95   8   8   JMP ($FA98,X)     ; Tail-dispatch via three bank-$2A words. Each phase returns to $FA7C.
```

### 2A:FA9E

Start the first hidden rise and share the terminating RTS with idle.

```asm
; Source    M   X   Instruction       Interpretation
2A:FA9E   8   8   LDA #$02
2A:FAA0   8   8   STA $03           ; Save phase two before issuing the request.
2A:FAA2   8   8   REP #$20          ; Widen only A for both coordinate stores.
2A:FAA4  16   8   LDA #$0000
2A:FAA7  16   8   STA $1E9D         ; Write the first BG2 page X as zero.
2A:FAAA  16   8   LDA #$0400
2A:FAAD  16   8   STA $1EA0         ; Write the target Y as $0400, or 1024 pixels.
2A:FAB0  16   8   SEP #$20          ; Restore byte A.
2A:FAB2   8   8   LDA #$02
2A:FAB4   8   8   TRB $00C1         ; Clear bit 1 of the main-screen mask mirror, excluding BG2 there.
2A:FAB7   8   8   JSL $00E019       ; Request mode $06 through the shared rise initializer.
2A:FABB   8   8   RTS               ; Action offset four targets this RTS directly, bypassing all phase work.
```

### 2A:FABC

Wait for the first rise and select the second page.

```asm
; Source    M   X   Instruction       Interpretation
2A:FABC   8   8   LDA $1F3A         ; Read the shared busy byte.
2A:FABF   8   8   BNE $2A:FAD3      ; Any nonzero value defers the second request.
2A:FAC1   8   8   LDA #$04
2A:FAC3   8   8   STA $03           ; Set phase four.
2A:FAC5   8   8   LDA #$00
2A:FAC7   8   8   STA $1E9D         ; Clear the low X byte.
2A:FACA   8   8   LDA #$01
2A:FACC   8   8   STA $1E9E         ; Set the high X byte to one. The full X word is now $0100, while Y is left at its current value.
2A:FACF   8   8   JSL $00E019       ; Start another rise from the current BG2 Y.
2A:FAD3   8   8   RTS
```

### 2A:FAD4

Wait for the second rise and hold the result.

```asm
; Source    M   X   Instruction       Interpretation
2A:FAD4   8   8   LDA $1F3A         ; Test shared completion again.
2A:FAD7   8   8   BNE $2A:FAE6      ; Stay in phase four until the shared byte is zero.
2A:FAD9   8   8   LDA #$04
2A:FADB   8   8   STA $02           ; Make the main action idle.
2A:FADD   8   8   LDA #$02
2A:FADF   8   8   TSB $00C1         ; Set bit 1 of the main-screen mask mirror, leaving other bits unchanged.
2A:FAE2   8   8   JSL $00E009       ; Call the BG2 hold initializer. It resets the update gate and selects $0C.
2A:FAE6   8   8   RTS
```

### 2A:FAE7

Classify player Y and restart the action on band changes.

```asm
; Source    M   X   Instruction       Interpretation
2A:FAE7   8   8   REP #$20          ; Use word A with byte indexes.
2A:FAE9  16   8   LDX #$00          ; X starts at zero. The indexed comparison therefore reads a single word.
2A:FAEB  16   8   LDA $09E0         ; Load integer player Y, increasing downward.
2A:FAEE  16   8   CMP $F174,X       ; Under normal DBR=$06, $06:F174 contains $0300. The following word is not indexed by this routine.
2A:FAF1  16   8   BCC $2A:FAF5      ; Unsigned Y below 768 pixels retains offset zero.
2A:FAF3  16   8   LDX #$02          ; At or below that line on screen select offset two.
2A:FAF5  16   8   SEP #$20          ; Restore byte A.
2A:FAF7   8   8   STX $04           ; Remember the current band.
2A:FAF9   8   8   CPX $05           ; Compare with the previous band saved in +$05.
2A:FAFB   8   8   BEQ $2A:FB01      ; No change preserves the running phase or idle state.
2A:FAFD   8   8   STX $02           ; On a change use the band directly as the new action offset.
2A:FAFF   8   8   STZ $03           ; Restart the nested action at phase zero.
2A:FB01   8   8   RTS
```

### 00:DD72

Populate a streamed slot after the allocator succeeds.

```asm
; Source    M   X   Instruction       Interpretation
00:DD72   8  16   LDA ($18),Y       ; The stream reader has advanced past the two Y bytes. Bank $29 contains the source.
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy the event ID to +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the parameter to +$0B. This controller never reads it.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy the low X byte, later reused for the previous band.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Keep five upper X bits.
00:DD88   8  16   STA $0006,X       ; Complete the marker X coordinate.
00:DD8B   8  16   INC $0000,X       ; Activate an empty record by incrementing its first byte.
00:DD8E   8  16   REP #$20          ; Widen A for the status link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Save the offset used by the left-edge reset in bank $7E.
```

### 00:CF21

Establish the order of camera processing and later event calls.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; A nonzero camera gate bypasses all three calls.
00:CF26   8   8   JSR $DDDC         ; Run foreground camera logic first.
00:CF29   8   8   JSR $D228         ; Apply any pending coordinate handoff. Its return restores byte registers.
00:CF2C   8   8   JSR $DEDC         ; Execute the secondary camera before this update's type 2 pass.
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; Choose the preceding type 1 pass.
00:CF34   8   8   JSR $D02D         ; Run its restricted form.
00:CF37   8   8   BRA $00:CF3C      ; Continue to the type 2 gate.
```

### 00:CF39

Select the restricted type 2 loop.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Finish the ordinary type 1 pass when applicable.
00:CF3C   8   8   LDX $1F2A         ; Read the type 2 restriction gate.
00:CF3F   8   8   BEQ $00:CF46      ; A clear gate runs the ordinary loop.
00:CF41   8   8   JSR $D07F         ; Otherwise call the loop requiring bit 7.
00:CF44   8   8   BRA $00:CF49      ; Skip the ordinary loop.
```

### 00:CF46

Select ordinary type 2 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; Call $00:D05E, shown below in the same $80 mirror as the directory.
```

### 80:D05E

Scan all nonempty type 2 slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20          ; Widen A for the initial direct page.
80:D060  16   8   LDA #$1D18        ; Start at $1D18.
80:D063  16   8   TCD               ; Use this slot as D.
80:D064  16   8   SEP #$30          ; Restore byte A and indexes before inspecting the record.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Skip free slots.
80:D06A   8   8   LDA $0A           ; Read the event ID, independent of its parameter.
80:D06C   8   8   ASL A             ; Double the ID for a two-byte word entry.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; Index the program-bank directory at $F838. ID $0D uses byte offset $1A.
80:D071   8   8   REP #$21          ; Widen A and clear carry regardless of which exit the handler used.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; Advance one sixteen-byte record.
80:D077  16   8   CMP #$1E18        ; Use exclusive end $1E18.
80:D07A  16   8   BCC $80:D063      ; Loop while below that end.
80:D07C  16   8   SEP #$30          ; Normalize both widths before returning.
80:D07E   8   8   RTS
```

### 80:D07F

The restricted loop dispatches only records with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20
80:D081  16   8   LDA #$1D18        ; Begin at the same first slot.
80:D084  16   8   TCD               ; Set D to the slot base.
80:D085  16   8   SEP #$30          ; Force byte A and indexes for dispatch.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Skip entries with bit 7 clear, including newly streamed status $01.
80:D08B   8   8   LDA $0A           ; Read the selector.
80:D08D   8   8   ASL A             ; Convert it to a byte offset.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the same $F838 directory.
80:D092   8   8   REP #$21          ; Restore word A and clear carry for the address update.
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010        ; Advance by $10.
80:D098  16   8   CMP #$1E18        ; Use the same exclusive end.
80:D09B  16   8   BCC $80:D084      ; Continue the scan.
80:D09D  16   8   SEP #$30          ; Return with byte registers.
80:D09F   8   8   RTS
```

### 00:DB4B

Left-edge exit can rearm a linked event.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B  16   8   SEP #$20          ; Use byte A for bank selection and status clearing.
00:DB4D   8   8   REP #$10          ; Widen indexes for the WRAM link.
00:DB4F   8  16   LDX $0C           ; Load the full offset at +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link skips the external status write.
00:DB53   8  16   PHB               ; Preserve the caller's data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear exactly one linked status byte.
00:DB5B   8  16   PLB               ; Restore the data bank before falling through.
```

### 00:DB5C

Common record retirement, shown with direct right-exit widths.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C  16   8   REP #$20          ; Force word A. The left exit can instead arrive with byte A and word X, which is unused here.
00:DB5E  16   8   STZ $00           ; Clear the leading status and initialization latch.
00:DB60  16   8   STZ $02           ; Clear action and phase.
00:DB62  16   8   STZ $0E           ; Clear the final word at +$0E. The cached bands and link are untouched.
00:DB64  16   8   SEP #$20          ; Restore byte A. The slot loop will normalize index width.
00:DB66   8   8   RTL               ; Return to the veneer using the existing long return address.
```

### 00:E009

Hold the selected BG2 page.

```asm
; Source    M   X   Instruction       Interpretation
00:E009   8   8   PHP               ; Preserve the incoming processor status.
00:E00A   8   8   SEP #$20          ; Force byte stores.
00:E00C   8   8   LDA #$0C
00:E00E   8   8   STA $1E99         ; Set the secondary camera selector to $0C.
00:E011   8   8   STA $1EAA         ; Also store $0C in the previous-position gate.
00:E014   8   8   STZ $1E98         ; Disable the optional background update call.
00:E017   8   8   PLP               ; Restore the incoming status.
```

### 00:E018

Return to the final phase.

```asm
; Source    M   X   Instruction       Interpretation
00:E018   8   8   RTL               ; The phase caller used byte registers.
```

### 00:E019

Forward both rise requests to the short initializer.

```asm
; Source    M   X   Instruction       Interpretation
00:E019   8   8   JSR $E01D         ; Initialize the shared rise state in bank zero.
00:E01C   8   8   RTL               ; Return to the current phase.
```

### 00:E01D

Arm mode six and save an earlier mode for completion.

```asm
; Source    M   X   Instruction       Interpretation
00:E01D   8   8   PHP
00:E01E   8   8   SEP #$30          ; Use byte registers for selector and latch changes.
00:E020   8   8   LDA $1E99         ; Read the current BG2 selector.
00:E023   8   8   CMP #$06
00:E025   8   8   BEQ $00:E02A      ; An existing mode six does not replace its saved return mode.
00:E027   8   8   STA $1E9B         ; Preserve the old selector at camera +$03.
00:E02A   8   8   LDA #$06
00:E02C   8   8   STA $1E99         ; Request mode six.
00:E02F   8   8   STZ $1E9A         ; Clear its nested phase.
00:E032   8   8   STA $1F3A         ; Set the busy byte to $06. The event polls this byte for zero, without counting it down.
00:E035   8   8   PLP               ; Restore status.
```

### 00:E036

Return to the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:E036   8   8   RTS               ; The wrapper returns control to the event.
```

### 00:DEDC

Run the BG2 controller with a separate direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:DEDC   8   8   PHP               ; Save processor status and the incoming direct page.
00:DEDD   8   8   PHD
00:DEDE   8   8   REP #$20          ; Use word A with byte indexes. The preceding $D228 helper returns byte registers.
00:DEE0  16   8   LDA #$1E98
00:DEE3  16   8   TCD               ; Set D to $1E98. No event-local fields are addressed in this routine.
00:DEE4  16   8   LDX $12           ; Read camera +$12, the byte at $1EAA.
00:DEE6  16   8   BNE $00:DEF0      ; A nonzero value prevents the previous-position snapshots.
00:DEE8  16   8   LDA $05
00:DEEA  16   8   STA $22           ; Cache the previous horizontal coordinate.
00:DEEC  16   8   LDA $08
00:DEEE  16   8   STA $24           ; Cache the previous vertical coordinate.
00:DEF0  16   8   LDX $01           ; Read the secondary mode byte.
00:DEF2  16   8   JSR ($DF09,X)     ; Index the bank-zero word table with this unscaled offset.
00:DEF5  16   8   LDX $00           ; Test the update gate after the mode routine returns.
00:DEF7  16   8   BEQ $00:DEFC      ; Zero skips the extra update.
00:DEF9  16   8   JSR $B3B7         ; Call the additional background service when enabled.
00:DEFC  16   8   LDA $05
00:DEFE  16   8   STA $00B9         ; Write the resulting BG2 X word to its output mirror.
00:DF01  16   8   LDA $08
00:DF03  16   8   STA $00BB         ; Write the resulting BG2 Y word to its output mirror.
00:DF06  16   8   PLD               ; Restore the prior direct page.
00:DF07  16   8   PLP               ; Restore caller status.
```

### 00:DF08

Return to the update loop.

```asm
; Source    M   X   Instruction       Interpretation
00:DF08   8   8   RTS               ; The reviewed caller had byte registers.
```

### 00:DF23

Mode $0C holds the selected background position.

```asm
; Source    M   X   Instruction       Interpretation
00:DF23  16   8   RTS               ; This mode points directly to RTS, bypassing target calculation and rise motion.
```

### 00:DF24

Mode two computes half-camera targets and checks horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DF24  16   8   JSR $E085         ; Compute half the foreground Y word plus the vertical offset.
00:DF27  16   8   JSR $E07B         ; Compute half the foreground X word plus the horizontal offset.
00:DF2A  16   8   SEC               ; Start horizontal correction with a fresh subtraction.
00:DF2B  16   8   LDA $05
00:DF2D  16   8   SBC $22           ; Subtract the previous X word from the target.
00:DF2F  16   8   BMI $00:DF4F      ; Negative differences go to magnitude conversion.
00:DF31  16   8   CMP #$0010
00:DF34  16   8   BMI $00:DF6F      ; For ordinary distances below $10, keep the target.
00:DF36  16   8   CMP #$0108
00:DF39  16   8   BMI $00:DF45      ; Below $0108, move at most $10 from the previous position.
00:DF3B  16   8   SEC
00:DF3C  16   8   LDA $05
00:DF3E  16   8   SBC #$0100        ; For larger positive differences, subtract one $0100 page from the target.
00:DF41  16   8   STA $05           ; Write the corrected X.
00:DF43  16   8   BRA $00:DF6F      ; Continue with Y.
```

### 00:DF45

Limit a positive X step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF45  16   8   CLC
00:DF46  16   8   LDA $22
00:DF48  16   8   ADC #$0010        ; Add sixteen to the previous X.
00:DF4B  16   8   STA $05           ; Write the limited result.
00:DF4D  16   8   BRA $00:DF6F      ; Continue with Y.
```

### 00:DF4F

Handle negative X differences.

```asm
; Source    M   X   Instruction       Interpretation
00:DF4F  16   8   EOR #$FFFF        ; Complement and increment to form the magnitude.
00:DF52  16   8   INC A
00:DF53  16   8   CMP #$0010
00:DF56  16   8   BMI $00:DF6F      ; Below sixteen, retain the target.
00:DF58  16   8   CMP #$0108
00:DF5B  16   8   BMI $00:DF67      ; Below $0108, apply the negative step limit.
00:DF5D  16   8   CLC
00:DF5E  16   8   LDA $05
00:DF60  16   8   ADC #$0100        ; Otherwise add one page to the target.
00:DF63  16   8   STA $05           ; Store the page-adjusted X.
00:DF65  16   8   BRA $00:DF6F      ; Continue with Y.
```

### 00:DF67

Finish the negative X step and check Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DF67  16   8   SEC
00:DF68  16   8   LDA $22
00:DF6A  16   8   SBC #$0010        ; Subtract sixteen from the previous X.
00:DF6D  16   8   STA $05           ; Store the limited X.
00:DF6F  16   8   SEC               ; Begin the common Y check.
00:DF70  16   8   LDA $08
00:DF72  16   8   SBC $24           ; Subtract the previous Y word.
00:DF74  16   8   BMI $00:DF94      ; Negative differences use the other magnitude path.
00:DF76  16   8   CMP #$0010
00:DF79  16   8   BMI $00:DFB4      ; A difference below sixteen leaves the Y target unchanged.
00:DF7B  16   8   CMP #$0108
00:DF7E  16   8   BMI $00:DF8A      ; Below $0108, apply the positive limit.
00:DF80  16   8   SEC
00:DF81  16   8   LDA $08
00:DF83  16   8   SBC #$0100        ; Otherwise subtract one page from the target.
00:DF86  16   8   STA $08           ; Store Y.
00:DF88  16   8   BRA $00:DFB4      ; Return through the common RTS.
```

### 00:DF8A

Limit a positive Y step.

```asm
; Source    M   X   Instruction       Interpretation
00:DF8A  16   8   CLC
00:DF8B  16   8   LDA $24
00:DF8D  16   8   ADC #$0010        ; Add sixteen to the previous Y.
00:DF90  16   8   STA $08           ; Commit the new position.
00:DF92  16   8   BRA $00:DFB4      ; Return through $DFB4.
```

### 00:DF94

Handle negative Y differences.

```asm
; Source    M   X   Instruction       Interpretation
00:DF94  16   8   EOR #$FFFF        ; Complement and increment to form the magnitude.
00:DF97  16   8   INC A
00:DF98  16   8   CMP #$0010
00:DF9B  16   8   BMI $00:DFB4      ; Below sixteen, keep the target.
00:DF9D  16   8   CMP #$0108
00:DFA0  16   8   BMI $00:DFAC      ; Below $0108, limit the negative step.
00:DFA2  16   8   CLC
00:DFA3  16   8   LDA $08
00:DFA5  16   8   ADC #$0100        ; For a larger negative difference add one page to the target.
00:DFA8  16   8   STA $08           ; Store Y.
00:DFAA  16   8   BRA $00:DFB4      ; Return through $DFB4.
```

### 00:DFAC

Limit a negative Y step and finish tracking.

```asm
; Source    M   X   Instruction       Interpretation
00:DFAC  16   8   SEC
00:DFAD  16   8   LDA $24
00:DFAF  16   8   SBC #$0010        ; Subtract sixteen from the prior Y.
00:DFB2  16   8   STA $08           ; Store the adjusted Y.
00:DFB4  16   8   RTS               ; Return to the camera driver.
```

### 00:E07B

Compute the mode-two X target.

```asm
; Source    M   X   Instruction       Interpretation
00:E07B  16   8   LDA $1E5D         ; Read the foreground camera X.
00:E07E  16   8   LSR A             ; Logical right shift halves the unsigned value, discarding bit zero.
00:E07F  16   8   CLC
00:E080  16   8   ADC $0A           ; Add the secondary horizontal offset.
00:E082  16   8   STA $05           ; Store the target for correction.
00:E084  16   8   RTS
```

### 00:E085

Compute the mode-two Y target.

```asm
; Source    M   X   Instruction       Interpretation
00:E085  16   8   LDA $1E60         ; Read the foreground camera Y.
00:E088  16   8   LSR A             ; Halve the unsigned coordinate.
00:E089  16   8   CLC
00:E08A  16   8   ADC $0C           ; Add the secondary vertical offset.
00:E08C  16   8   STA $08           ; Store the target for correction.
00:E08E  16   8   RTS
```

### 00:DFDB

Mode six dispatches its own two-phase rise.

```asm
; Source    M   X   Instruction       Interpretation
00:DFDB  16   8   LDX $02           ; Load the phase byte in the camera record.
00:DFDD  16   8   JMP ($DFE0,X)     ; Select initialization or stepping through two bank-zero words.
```

### 00:DFE4

Begin one rise with a one-page displacement.

```asm
; Source    M   X   Instruction       Interpretation
00:DFE4  16   8   LDA $08           ; Read BG2 Y at the time this camera handler runs.
00:DFE6  16   8   STA $1C           ; Remember that Y as the endpoint.
00:DFE8  16   8   CLC
00:DFE9  16   8   ADC #$0100        ; Add $0100 pixels.
00:DFEC  16   8   STA $08           ; Store the displaced Y.
00:DFEE  16   8   LDX #$02
00:DFF0  16   8   STX $02           ; Set the phase byte to two, leaving the saved return mode intact.
00:DFF2  16   8   RTS               ; Do not subtract a step on the initialization call.
```

### 00:DFF3

Subtract sixteen per camera update and acknowledge arrival.

```asm
; Source    M   X   Instruction       Interpretation
00:DFF3  16   8   LDA $08
00:DFF5  16   8   SEC
00:DFF6  16   8   SBC #$0010        ; Subtract sixteen from BG2 Y with word arithmetic.
00:DFF9  16   8   STA $08           ; Commit the new position.
00:DFFB  16   8   CMP $1C           ; Compare with the original Y endpoint.
00:DFFD  16   8   BNE $00:E008      ; Return while unequal. Without other writers, sixteen stepping calls follow the initialization call.
00:DFFF  16   8   LDX $03           ; Read the saved return mode before the following word clear.
00:E001  16   8   STX $01           ; Restore the one-byte selector through byte X.
00:E003  16   8   STZ $02           ; A is still a word. Clear both the phase and saved selector.
00:E005  16   8   STZ $1F3A         ; Clear the complete word at $1F3A, including $1F3B. The event observes its low byte.
00:E008  16   8   RTS               ; Return to the caller, which later runs eligible type 2 updates.
```

### 08:849E

The interrupt path publishes the main-screen mask.

Executed from `7E:249E` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:849E  7E:249E   8   8   LDA $00C1         ; This ROM source executes from the relocated WRAM copy at $7E:249E.
08:84A1  7E:24A1   8   8   STA $212C         ; Write the byte to $212C, including the BG2 enable bit changed by the event.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/x2-open-event-audit.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`

## Open questions

- No source marker was found in any X2 package. The three direct JSL $00:DACB allocation sites at $01:FB0E, $01:FE32 and $04:DC3A write IDs $03, $1B and $06 respectively. The nearby $2A:F1AE write of ID $0D follows a different pool allocation through $00:DA7D. This does not exclude an indirect writer or a scripted activation elsewhere.
- MMXCoreLoader.cs handles type 2 ID $0D under Type == 2 and Level == 0 for X3. The X2 branch for $0C binds the separate Wire Sponge controller. BackgroundTransition.OnThink uses X bands, a Y gate and a hidden wait for its tracking branch. No direct X2 $0D binding was identified. A reusable rise effect alone does not establish parity.
- Leaving the lower band during a rise does not explicitly restore the screen mask or clear $1F3A in this root. Returning to the upper band requests tracking immediately, so an interrupted rise can cease receiving mode-$06 updates. Neither retirement tail cleans up BG2. Other controllers can still write these globals. No on-screen consequence or live reachability has been measured.
- The $0300 cutoff assumes the ordinary DBR=$06 set at initialization. Neither the dispatcher nor this handler selects a private data bank for $F174. Alternate bank contexts, interrupts and competing camera writers have not been traced dynamically.
- The camera correction code uses the N flag on word differences and comparisons. The described step and page ranges assume ordinary level coordinates. Crossing the signed overflow boundary was not evaluated.
