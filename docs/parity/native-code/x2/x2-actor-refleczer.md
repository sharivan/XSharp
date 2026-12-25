# X2 — Refleczer beam allocation, reflection and trail ownership

X2 USA, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $2F:F653..F882 receipt matches. Among stages 0 through 12, the only type 3 ID $44 events are twelve in stage 6, using parameters 1 through 7. Index zero is covered by the C# test. The emitter tries one of eight projectile slots per shot and resets even on failure. After charging, the beam attempts a trail every second motion call, before terrain correction. An effect stores the beam address, then its action $18 decrements the outstanding count when the script marker is visible at entry. The fourth terrain report schedules removal but the outer player contact and presentation calls still execute. The emitter, beam and trail have separate dispatch tables.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Emitter slot | +$01 | 2 | Routine byte followed by the substate byte. Main offsets 0, 2, 4 select setup, live and teardown. Live substates 0 and 2 alternate. | `2F:F648`, `2F:F693`, `2F:F6A4`, `2F:F6EF`, `2F:F712`, `2F:F6D7` |
| Emitter slot | +$0B | 1 | The low pair of bits sets orientation flags. The remaining bits choose the script pair. The full byte indexes both launch tables. | `2F:F65B`, `2F:F666`, `2F:F668`, `2F:F6E2`, `2F:F736`, `2F:F755` |
| Emitter slot | +$34 | 1 | Decrement-before-test countdown. One initially, then 60 even after failed projectile reservation. | `2F:F68D`, `2F:F6DE`, `2F:F705` |
| Emitter slot | +$35 | 1 | Cleared here only on the emitter. Each projectile has a different address for the same offset. | `2F:F68F` |
| Emitter slot | +$20 | 2 | Contact descriptor offset $D54F in the inherited data bank. The second rectangle begins five bytes later. | `2F:F684`, `2F:F687` |
| Muzzle table | $06:D563 + 4 * parameter | 4 | Signed X and Y word offsets in pixels. Eight records end just before $D583. The native caller performs no clamping. | `2F:F742`, `2F:F746`, `2F:F74F` |
| Direction table | $06:D583 + parameter | 1 | Byte offsets $70, $10, $50, $30, $50, $30, $70, $10 for parameters zero through seven. These offsets are already in bytes. | `2F:F75B`, `2F:F75E`, `2F:F761` |
| Vector table | $06:F324 + direction offset | 4 | Two signed 8.8 components. Both magnitudes are 361 before scaling. Each launch produces +541 or -542 subpixels per update per axis. | `2F:F762`, `2F:F76B`, `2F:F783`, `2F:F784`, `2F:F788` |
| Beam slot | +$01 | 2 | Main and nested states. Main zero charges, two flies, four retires. Charge offset zero initializes and two waits for the marker. | `2F:F78C`, `2F:F797`, `2F:F7C8`, `2F:F7E4`, `2F:F7E6`, `2F:F7FE`, `2F:F81A` |
| Beam slot | +$0E | 1 | Presentation flag. The dispatcher clears bit 7. The flight path requires some remaining nonzero bit to move. | `00:D1B8`, `2F:F7B6`, `2F:F7E9`, `2F:F7EB` |
| Beam slot | +$1A | 4 | Signed 8.8 horizontal then vertical step. Motion adds X and subtracts Y. At a corner the vertical sign changes first and the horizontal value is retained. | `2F:F768`, `2F:F771`, `2F:F801`, `2F:F82C`, `2F:F83B` |
| Beam slot | +$20 | 2 | Contact descriptor $D559 is installed at charge completion. The second rectangle begins at $D55E and is used for terrain. | `2F:F7DB`, `2F:F7DE`, `2F:F808` |
| Beam slot | +$2B | 1 | Low collision report byte. Bits $0C take precedence over $03. Each nonzero report increments the counter once. | `2F:F80C`, `2F:F80E`, `2F:F81F`, `2F:F821`, `2F:F830` |
| Beam slot | +$35 | 1 | Outstanding trail count. Equality with six suppresses the next allocation. A successful request increments it, and the child decrements it by address when its marker is already set. | `2F:F84E`, `2F:F850`, `2F:F85A`, `03:EC4D` |
| Beam slot | +$37 | 1 | Terrain report count, cleared on initialization. Exactly four selects teardown before reflection. | `2F:F7B0`, `2F:F810`, `2F:F812`, `2F:F814`, `2F:F81A` |
| Beam slot | +$38 | 1 | Countdown in motion calls. Reset to two before the cap and allocation checks, including the failure path. | `2F:F7B4`, `2F:F846`, `2F:F84C` |
| Effect slot | +$02 | 1 | Callback byte offset $18 selects the bank $03 handler at $EC45 after setup. | `2F:F86B`, `03:EB03`, `03:EB05` |
| Effect slot | +$0B | 1 | Setup parameter $24 selects byte offset $90 in the four-byte descriptor table. Initialization clears this field. | `2F:F866`, `03:EAC9`, `03:EACB`, `03:EACF`, `03:EAD0` |
| Effect slot | +$0C | 2 | Parent beam address copied from the direct-page register. This callback uses no actor ID or generation check before decrementing the parent's byte. | `2F:F878`, `2F:F879`, `03:EC4B`, `03:EC4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F673` | `2B F7` | `00` | `00:F72B` | `00:D01C` | Effect table entry $10 at index $20. |
| `00:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `00:F72B` | Long call to the effect setup and dispatch code. |
| `00:FA71` | `29 FB` | `00` | `00:FB29` | `00:D1BE` | Projectile table entry $1D. |
| `00:FB2A` | `8C F7 2F` | encoded | `2F:F78C` | `00:FB29` | Long call to the beam. |
| `00:FC16` | `AE FD` | `00` | `00:FDAE` | `00:D225` | Bank zero enemy table slot for ID $44. |
| `00:FDAF` | `48 F6 2F` | encoded | `2F:F648` | `00:FDAE` | Long call to the emitter. |
| `03:EB20` | `45 EC` | `03` | `03:EC45` | `03:EB05` | Action $18 selects a release callback that addresses the parent slot. |
| `03:EC53` | `5C DB 00` | encoded | `00:DB5C` | `03:EC52` | Retire this effect without treating its parent pointer as a placement link. |
| `2F:F64D` | `53 F6` | `2F` | `2F:F653` | `2F:F64A` | Emitter state zero initializes the slot. |
| `2F:F64F` | `9A F6` | `2F` | `2F:F69A` | `2F:F64A` | Emitter state two handles cooldown, attack and contact. |
| `2F:F651` | `15 F7` | `2F` | `2F:F715` | `2F:F64A` | Emitter state four rearms the placement and frees the slot. |
| `2F:F69B` | `13 D8 00` | encoded | `00:D813` | `2F:F69A` | Camera retirement test for the emitter. |
| `2F:F6C8` | `1B C1 02` | encoded | `02:C11B` | `2F:F6C7` | Attempt one effect for each of six selectors. |
| `2F:F6DA` | `DE F6` | `2F` | `2F:F6DE` | `2F:F6A6` | Local substate zero handles the cooldown. |
| `2F:F6DC` | `F2 F6` | `2F` | `2F:F6F2` | `2F:F6A6` | Local substate two handles the release marker. |
| `2F:F6FB` | `19 F7` | `2F` | `2F:F719` | `2F:F6FA` | Program-bank call to the launch attempt. |
| `2F:F716` | `4B DB 00` | encoded | `00:DB4B` | `2F:F715` | Rearm the associated WRAM placement if linked, then clear the emitter. |
| `2F:F71A` | `1C DB 00` | encoded | `00:DB1C` | `2F:F719` | First-free allocation from eight 64-byte hostile projectile slots. |
| `2F:F766` | `77 F7` | `2F` | `2F:F777` | `2F:F765` | Apply the signed scale to X. |
| `2F:F76F` | `77 F7` | `2F` | `2F:F777` | `2F:F76E` | Apply the signed scale to Y. |
| `2F:F791` | `97 F7` | `2F` | `2F:F797` | `2F:F78E` | Beam state zero handles initialization and charge. |
| `2F:F793` | `E9 F7` | `2F` | `2F:F7E9` | `2F:F78E` | Beam state two integrates a live shot. |
| `2F:F795` | `83 F8` | `2F` | `2F:F883` | `2F:F78E` | Beam state four clears the projectile slot. |
| `2F:F7A0` | `A4 F7` | `2F` | `2F:F7A4` | `2F:F799` | Charge substate zero initializes the projectile. |
| `2F:F7A2` | `CB F7` | `2F` | `2F:F7CB` | `2F:F799` | Charge substate two waits for a script marker. |
| `2F:F7F2` | `01 F8` | `2F` | `2F:F801` | `2F:F7F1` | Local beam motion and terrain step. |
| `2F:F7F5` | `52 D7 08` | encoded | `08:D752` | `2F:F7F4` | Check the player after terrain processing, even on the fourth report. |
| `2F:F7F9` | `59 D8 00` | encoded | `00:D859` | `2F:F7F8` | Refresh the beam's visibility for the next pass. |
| `2F:F802` | `AF D9 00` | encoded | `00:D9AF` | `2F:F801` | Signed 8.8 motion on the full position. |
| `2F:F806` | `46 F8` | `2F` | `2F:F846` | `2F:F805` | Local trail controller runs before terrain. |
| `2F:F809` | `5E CD 08` | encoded | `08:CD5E` | `2F:F808` | Terrain report using the second descriptor. |
| `2F:F855` | `97 DA 00` | encoded | `00:DA97` | `2F:F854` | Effect slot allocator. |
| `2F:F87D` | `D4 E2 08` | encoded | `08:E2D4` | `2F:F87C` | Copy the parent's integer coordinates to the child slot. |
| `2F:F884` | `67 DB 00` | encoded | `00:DB67` | `2F:F883` | Tail call to projectile-specific slot release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D018

Dispatch the trail through the separate effect table.

```asm
; Source    M   X   Instruction       Interpretation
00:D018   8   8   LDA $0A           ; The effect loop selects byte widths at $00:D00E.
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; The doubled ID $10 selects the word at $F673.
```

### 00:D1B4

Resolve the projectile through its own table.

```asm
; Source    M   X   Instruction       Interpretation
00:D1B4  16   8   SEP #$20          ; The ordinary entry uses word A after copying the previous position. The restricted branch arrives with byte A. Both have byte indices.
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear bit 7 only. The beam later tests all remaining bits of +$0E.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A             ; Double the projectile ID.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Use a program-bank word at $FA37 plus the index.
```

### 00:D21B

Resolve the enemy through the shared byte-ID table.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; The ordinary entry arrives after a word snapshot. The restricted entry may already use byte A. Both have byte indices from the outer loop.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear presentation bit 7 before invoking the actor.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the enemy ID in byte mode.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; The program-bank word at $FB8E + 2 * $44 selects the Refleczer veneer.
```

### 00:DAFF

Return the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and select byte A while retaining word indices.
00:DB01   8  16   RTL
```

### 00:DB1C

Search the eight hostile projectile slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Normalize both widths to 16 bits.
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; A zero leading word jumps to the common success return with this address in X.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; The end is exclusive. The last candidate starts at $14D8.
00:DB2F  16  16   BCC $00:DB21      ; Continue while below $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A = 1 and Z clear.
00:DB35   8  16   RTL
```

### 00:DB67

Clear state words while preserving the trail counter.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20          ; Word stores clear selected fields only.
00:DB69  16   8   STZ $00           ; Clear the leading word so the slot can be reused.
00:DB6B  16   8   STZ $02           ; Clear both substates.
00:DB6D  16   8   STZ $0E           ; Clear the presentation and marker bytes.
00:DB6F  16   8   STZ $2C           ; The last word cleared is +$2C. No store reaches +$35.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:F72B

Call the multi-action effect handler.

```asm
; Source    M   X   Instruction       Interpretation
00:F72B   8   8   JSL $03EAC3       ; ID $10 is shared. Action +$02 identifies the trail callback.
00:F72F   8   8   RTS
```

### 00:FB29

Call the Refleczer beam.

```asm
; Source    M   X   Instruction       Interpretation
00:FB29   8   8   JSL $2FF78C       ; Projectile ID $1D enters the beam dispatcher.
00:FB2D   8   8   RTS
```

### 00:FDAE

Call the mounted emitter.

```asm
; Source    M   X   Instruction       Interpretation
00:FDAE   8   8   JSL $2FF648       ; Type 3 ID $44 calls the bank $2F dispatcher.
00:FDB2   8   8   RTS               ; RTS is independent of the widths restored by the chosen exit.
```

### 03:EAC3

Initialize the trail once without consuming its action or owner link.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Nonzero +$01 skips setup and dispatches by +$02.
03:EAC7   8   8   INC $01           ; Latch initialization.
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Consume parameter +$0B without clearing the action.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; The byte index is parameter times four, $90 for this trail.
03:EAD0   8   8   LDA $E7EF,Y       ; Read the first descriptor byte at DB:$E7EF plus that offset.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE       ; Publish the shared setup value.
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18           ; Store the selected attribute.
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; Preserve existing masked flags if any of bits 1 through 3 are set.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11           ; Otherwise merge the low attribute bits.
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Copy the fourth record byte into +$12.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Copy the assembly selector from the second byte.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Tail-call the script installer with the third byte.
```

### 03:EB03

Route the effect by its persistent action offset.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; The beam stored $18 at effect +$02.
03:EB05   8   8   JMP ($EB08,X)     ; Use the program-bank word at $EB08 + $18.
```

### 03:EC45

Release one outstanding trail against its original beam address.

```asm
; Source    M   X   Instruction       Interpretation
03:EC45   8   8   LDA $0F           ; Inspect the script flag before advancing the effect.
03:EC47   8   8   BPL $03:EC56      ; If bit 7 is clear, keep the child and advance its script.
03:EC49   8   8   REP #$10          ; Use a 16-bit slot address with byte data.
03:EC4B   8  16   LDX $0C           ; Load the saved parent address. There is no check of its live ID or generation.
03:EC4D   8  16   DEC $0035,X       ; Decrement one byte at parent +$35. This balances a successful allocation.
03:EC50   8  16   SEP #$10          ; Restore byte indices.
03:EC52   8   8   JML $00DB5C       ; Clear the effect itself through local slot teardown.
```

### 03:EC56

Advance a trail still awaiting its marker.

```asm
; Source    M   X   Instruction       Interpretation
03:EC56   8   8   JSL $08C673       ; Advance after checking the flag, so a newly set marker is seen on a later call.
03:EC5A   8   8   JML $00D859       ; Refresh presentation without decrementing the parent count.
```

### 08:E2D4

Copy the integer beam origin to the trail.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05           ; The caller already selected word A and word indices.
08:E2D6  16  16   STA $0005,X       ; Copy integer X to the child indexed by X.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Copy integer Y. Neither fractional byte is written.
08:E2DE  16  16   RTL
```

### 2F:F648

Select the emitter routine.

```asm
; Source    M   X   Instruction       Interpretation
2F:F648   8   8   LDX $01           ; The enemy loop supplies byte-sized indices. The state at +$01 is already a byte offset.
2F:F64A   8   8   JMP ($F64D,X)     ; Use the three bank $2F words immediately after this jump. No local range check.
```

### 2F:F653

Initialize the mounted emitter.

```asm
; Source    M   X   Instruction       Interpretation
2F:F653   8   8   JSL $00DA22       ; Apply type 3 defaults from the native enemy ID before setting actor-specific values.
2F:F657   8   8   LDA $11
2F:F659   8   8   STA $33           ; Retain the initial attribute byte for later bit restoration.
2F:F65B   8   8   LDA $0B
2F:F65D   8   8   LSR A
2F:F65E   8   8   LSR A
2F:F65F   8   8   CLC
2F:F660   8   8   ADC #$0A          ; Request script 10 plus the parameter shifted right twice.
2F:F662   8   8   JSL $08C690       ; Install the idle script.
2F:F666   8   8   LDA $0B
2F:F668   8   8   AND #$03          ; Isolate the two low orientation bits.
2F:F66A   8   8   ASL A
2F:F66B   8   8   ASL A
2F:F66C   8   8   ASL A
2F:F66D   8   8   ASL A
2F:F66E   8   8   ASL A
2F:F66F   8   8   ASL A
2F:F670   8   8   ORA $11           ; Set attribute bits 6 and 7 from these bits without clearing prior flags.
2F:F672   8   8   STA $11
2F:F674   8   8   LDA #$05
2F:F676   8   8   STA $27           ; Set the health byte to five.
2F:F678   8   8   LDA #$02
2F:F67A   8   8   STA $26           ; Set the damage field to two.
2F:F67C   8   8   LDA #$02
2F:F67E   8   8   STA $12           ; Select presentation offset two.
2F:F680   8   8   STZ $2F           ; Clear this emitter's contact mode byte.
2F:F682   8   8   REP #$20
2F:F684  16   8   LDA #$D54F
2F:F687  16   8   STA $20           ; Install data-bank offset $D54F for the body descriptor pair.
2F:F689  16   8   SEP #$20
2F:F68B   8   8   LDA #$01
2F:F68D   8   8   STA $34           ; The first cooldown is one eligible update.
2F:F68F   8   8   STZ $35           ; Clear +$35 of the emitter. The later trail counter is in the separate beam slot.
2F:F691   8   8   LDA #$02
2F:F693   8   8   STA $01           ; Select the live emitter routine.
2F:F695   8   8   STZ $02           ; Start in the countdown substate.
2F:F697   8   8   STZ $03           ; Clear the next local substate byte.
2F:F699   8   8   RTL
```

### 2F:F69A

Run a nearby emitter before checking its damage response.

```asm
; Source    M   X   Instruction       Interpretation
2F:F69A   8   8   JSL $00D813       ; At $00:D813 the unsigned tests require X minus camera X plus 64 below 384 and Y minus camera Y plus 64 below 352.
2F:F69E   8   8   BCS $2F:F6D5      ; Outside either bound skip the attack and schedule removal.
2F:F6A0   8   8   LDA $33
2F:F6A2   8   8   TSB $11           ; OR the saved attribute mask into the live flags.
2F:F6A4   8   8   LDX $02
2F:F6A6   8   8   JSR ($F6DA,X)     ; Choose the countdown or preparation handler using the even substate.
2F:F6A9   8   8   JSL $08D752       ; Check player contact after the attack step.
2F:F6AD   8   8   JSL $08D79A       ; Check weapon contact. The common exits at $08:D7D0 and $08:DB70 restore byte widths.
2F:F6B1   8   8   BEQ $2F:F6B9      ; Zero goes directly to presentation.
2F:F6B3   8   8   BMI $2F:F6BD      ; A negative result enters the destruction sequence.
2F:F6B5   8   8   LDA #$0E
2F:F6B7   8   8   TRB $11           ; Positive results clear bits 1 through 3.
2F:F6B9   8   8   JML $00D859       ; Use the narrower presentation rectangle.
```

### 2F:F6BD

Run the destruction requests.

```asm
; Source    M   X   Instruction       Interpretation
2F:F6BD   8   8   JSL $08E0F0       ; Request the shared transient effect.
2F:F6C1   8   8   LDX #$05          ; Count from five down to zero.
2F:F6C3   8   8   PHX
2F:F6C4   8   8   LDA $D58B,X       ; Read the six byte selectors at DB:$D58B in descending order.
2F:F6C7   8   8   JSL $02C11B       ; Attempt effect allocation with the given selector. $02:C15E restores byte widths.
2F:F6CB   8   8   PLX               ; Recover the saved byte index.
2F:F6CC   8   8   DEX
2F:F6CD   8   8   BPL $2F:F6C3      ; Repeat while the signed index remains nonnegative.
2F:F6CF   8   8   LDA #$00
2F:F6D1   8   8   JSL $08DFF5       ; Invoke the shared drop selection with group zero.
```

### 2F:F6D5

Schedule emitter teardown.

```asm
; Source    M   X   Instruction       Interpretation
2F:F6D5   8   8   LDA #$04          ; Both the distance rejection and the destruction tail select state four.
2F:F6D7   8   8   STA $01           ; Defer the linked-event clear to the next eligible dispatch.
2F:F6D9   8   8   RTL
```

### 2F:F6DE

Count down before preparing a shot.

```asm
; Source    M   X   Instruction       Interpretation
2F:F6DE   8   8   DEC $34           ; Decrement the byte timer first.
2F:F6E0   8   8   BNE $2F:F6F1      ; Nonzero leaves the idle script selected.
2F:F6E2   8   8   LDA $0B
2F:F6E4   8   8   LSR A
2F:F6E5   8   8   LSR A
2F:F6E6   8   8   CLC
2F:F6E7   8   8   ADC #$02          ; Select preparation script 2 or 3 for the eight supported orientations.
2F:F6E9   8   8   JSL $08C690       ; Install that script without advancing it on this path.
2F:F6ED   8   8   LDA #$02
2F:F6EF   8   8   STA $02           ; Substate two waits for the release marker.
2F:F6F1   8   8   RTS
```

### 2F:F6F2

Attempt one shot and reset even if no slot was found.

```asm
; Source    M   X   Instruction       Interpretation
2F:F6F2   8   8   JSL $08C673       ; Advance the preparation script.
2F:F6F6   8   8   LDA $0F
2F:F6F8   8   8   BPL $2F:F714      ; Return unless bit 7 of +$0F is set.
2F:F6FA   8   8   JSR $F719         ; Try to create a beam. Both exits restore byte widths.
2F:F6FD   8   8   LDA #$2F
2F:F6FF   8   8   JSL $00851E       ; A positional command follows the attempt unconditionally.
2F:F703   8   8   LDA #$3C
2F:F705   8   8   STA $34           ; Reload a 60-update cooldown on either outcome.
2F:F707   8   8   LDA $0B
2F:F709   8   8   LSR A
2F:F70A   8   8   LSR A
2F:F70B   8   8   CLC
2F:F70C   8   8   ADC #$0A          ; Add ten to the script-pair selector.
2F:F70E   8   8   JSL $08C690       ; Install the idle script again.
2F:F712   8   8   STZ $02           ; Return to the countdown substate.
2F:F714   8   8   RTS
```

### 2F:F715

Release an emitter scheduled for removal.

```asm
; Source    M   X   Instruction       Interpretation
2F:F715   8   8   JML $00DB4B       ; Tail-call the linked-event clear and slot teardown. Both distance retirement and the fatal path select this routine.
```

### 2F:F719

Reserve a hostile projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
2F:F719   8   8   JSL $00DB1C       ; The allocator returns Z set for a free slot. Both exits leave A at eight bits and X at sixteen.
```

### 2F:F71D

Populate the selected slot and derive the launch vector.

```asm
; Source    M   X   Instruction       Interpretation
2F:F71D   8  16   BNE $2F:F774      ; No free slot skips every child write and joins the width restore.
2F:F71F   8  16   INC $0000,X       ; Activate the selected slot.
2F:F722   8  16   LDA #$1D
2F:F724   8  16   STA $000A,X       ; Set projectile ID $1D.
2F:F727   8  16   LDA $18
2F:F729   8  16   STA $0018,X       ; Copy the emitter's +$18 attribute.
2F:F72C   8  16   LDA $16
2F:F72E   8  16   STA $0016,X       ; Copy the same assembly selector from +$16.
2F:F731   8  16   LDA $11
2F:F733   8  16   STA $0011,X       ; Inherit the emitter orientation flags.
2F:F736   8  16   LDA $0B
2F:F738   8  16   STA $000B,X       ; Keep the full parameter byte in the child.
2F:F73B   8  16   REP #$20
2F:F73D  16  16   AND #$00FF        ; Zero-extend the last loaded byte before scaling.
2F:F740  16  16   ASL A
2F:F741  16  16   ASL A
2F:F742  16  16   TAY               ; Y is four times the raw parameter. The code has no bound check.
2F:F743  16  16   LDA $05
2F:F745  16  16   CLC
2F:F746  16  16   ADC $D563,Y       ; Add the signed word offset for X to the emitter's whole-pixel coordinate.
2F:F749  16  16   STA $0005,X       ; Write integer X without copying the fraction.
2F:F74C  16  16   LDA $08
2F:F74E  16  16   CLC
2F:F74F  16  16   ADC $D565,Y       ; Add the signed word offset for Y.
2F:F752  16  16   STA $0008,X       ; Write whole-pixel Y.
2F:F755  16  16   LDA $0B
2F:F757  16  16   AND #$00FF        ; Discard the neighboring byte of the word load.
2F:F75A  16  16   TAY
2F:F75B  16  16   LDA $D583,Y       ; Read the velocity selector using the unscaled parameter.
2F:F75E  16  16   AND #$00FF        ; Only the low byte is retained, even though the fetch was a word.
2F:F761  16  16   TAY
2F:F762  16  16   LDA $F324,Y       ; Use the selector as a byte offset to a signed X component.
2F:F765  16  16   JSR $F777         ; Apply the signed three-halves scale.
2F:F768  16  16   STA $001A,X       ; Store the horizontal 8.8 step.
2F:F76B  16  16   LDA $F326,Y       ; Read the vertical component two bytes later.
2F:F76E  16  16   JSR $F777         ; Scale it using the same rounding rule.
2F:F771  16  16   STA $001C,X       ; Store the vertical step. Integration subtracts this component.
```

### 2F:F774

Normalize register widths before returning to the emitter.

```asm
; Source    M   X   Instruction       Interpretation
2F:F774  16  16   SEP #$30          ; Success arrives with word A and indices. Failure arrives with byte A and word indices. SEP makes both byte-sized for the caller.
2F:F776   8   8   RTS
```

### 2F:F777

Implement a signed half-step plus the original component.

```asm
; Source    M   X   Instruction       Interpretation
2F:F777  16  16   STA $0000         ; Save the raw signed 16-bit component.
2F:F77A  16  16   AND #$8000
2F:F77D  16  16   STA $0002         ; Preserve bit 15 separately.
2F:F780  16  16   LDA $0000
2F:F783  16  16   LSR A             ; Shift the original word right logically.
2F:F784  16  16   ORA $0002         ; Restore the old sign bit to form an arithmetic shift.
2F:F787  16  16   CLC
2F:F788  16  16   ADC $0000         ; Add the original value with carry clear. Positive 361 becomes 541 and negative 361 becomes -542.
2F:F78B  16  16   RTS
```

### 2F:F78C

Select the hostile beam routine.

```asm
; Source    M   X   Instruction       Interpretation
2F:F78C   8   8   LDX $01           ; Use the beam's +$01 byte independently of the emitter state.
2F:F78E   8   8   JMP ($F791,X)     ; The program-bank table contains charge, flight and teardown entries.
```

### 2F:F797

Charge before entering flight.

```asm
; Source    M   X   Instruction       Interpretation
2F:F797   8   8   LDX $02           ; Use a nested offset from +$02.
2F:F799   8   8   JSR ($F7A0,X)     ; Call the initializer or marker wait.
2F:F79C   8   8   JML $00D859       ; Refresh presentation after either substate. The release pass does not integrate velocity.
```

### 2F:F7A4

Initialize the beam without resetting its outstanding trail count.

```asm
; Source    M   X   Instruction       Interpretation
2F:F7A4   8   8   LDA #$01
2F:F7A6   8   8   STA $26           ; Initialize the damage byte to one. The active contact call is outside the charge state.
2F:F7A8   8   8   STA $27           ; Set health to one.
2F:F7AA   8   8   STZ $30           ; Clear +$30.
2F:F7AC   8   8   STZ $28           ; Clear +$28.
2F:F7AE   8   8   STZ $12           ; Select presentation offset zero.
2F:F7B0   8   8   STZ $37           ; Clear the contact counter. There is no corresponding clear of beam +$35 here.
2F:F7B2   8   8   LDA #$02
2F:F7B4   8   8   STA $38           ; Two movement calls until the first trail attempt.
2F:F7B6   8   8   STA $0E           ; Seed +$0E with two before the presentation pass.
2F:F7B8   8   8   STZ $04           ; Clear the horizontal fraction.
2F:F7BA   8   8   STZ $07           ; Clear the vertical fraction.
2F:F7BC   8   8   STZ $1F
2F:F7BE   8   8   STZ $1E           ; Finish clearing the word at +$1E.
2F:F7C0   8   8   LDA #$05
2F:F7C2   8   8   JSL $08C690       ; Install charge script five.
2F:F7C6   8   8   LDA #$02
2F:F7C8   8   8   STA $02           ; Advance the nested substate.
2F:F7CA   8   8   RTS
```

### 2F:F7CB

Switch to flight on the end marker.

```asm
; Source    M   X   Instruction       Interpretation
2F:F7CB   8   8   JSL $08C673       ; Advance the charge script.
2F:F7CF   8   8   LDA $0F
2F:F7D1   8   8   BPL $2F:F7E8      ; Wait while +$0F bit 7 is clear.
2F:F7D3   8   8   LDA #$04
2F:F7D5   8   8   JSL $08C690       ; Select script four.
2F:F7D9   8   8   REP #$20
2F:F7DB  16   8   LDA #$D559
2F:F7DE  16   8   STA $20           ; Install the descriptor pair at DB:$D559. The terrain box follows five bytes later.
2F:F7E0  16   8   SEP #$20
2F:F7E2   8   8   LDA #$02
2F:F7E4   8   8   STA $01           ; Select flight for the next dispatch.
2F:F7E6   8   8   STZ $02           ; Clear the charge substate.
2F:F7E8   8   8   RTS
```

### 2F:F7E9

Process one active beam pass.

```asm
; Source    M   X   Instruction       Interpretation
2F:F7E9   8   8   LDA $0E           ; The projectile dispatcher has already cleared bit 7 of +$0E.
2F:F7EB   8   8   BEQ $2F:F7FC      ; Zero skips motion and player contact. $00:D87B clears this flag outside relative X [-32,288) or Y [-16,240). Inside, $00:D882 writes $81.
2F:F7ED   8   8   LDA #$01
2F:F7EF   8   8   STA $2F           ; Set the contact mode byte.
2F:F7F1   8   8   JSR $F801         ; Integrate, attempt a trail, then test terrain.
2F:F7F4   8   8   JSL $08D752       ; The player contact service still runs if the motion routine selected teardown on contact four.
2F:F7F8   8   8   JML $00D859       ; Refresh presentation after contact. The next eligible pass uses the possibly changed state.
```

### 2F:F7FC

Schedule removal on the empty presentation flag.

```asm
; Source    M   X   Instruction       Interpretation
2F:F7FC   8   8   LDA #$04
2F:F7FE   8   8   STA $01           ; State four defers slot clearing until the next dispatch.
2F:F800   8   8   RTL               ; Return without a presentation request on this branch.
```

### 2F:F801

Count terrain reports after movement and trail placement.

```asm
; Source    M   X   Instruction       Interpretation
2F:F801   8   8   JSL $00D9AF       ; Add horizontal and subtract vertical velocity in fixed-point coordinates.
2F:F805   8   8   JSR $F846         ; Use the post-motion position before the terrain service.
2F:F808   8   8   JSL $08CD5E       ; Compute terrain flags using the second rectangle.
2F:F80C   8   8   LDA $2B
2F:F80E   8   8   BEQ $2F:F81C      ; A zero low flag byte leaves the counter unchanged.
2F:F810   8   8   INC $37           ; Increment once for a nonzero report, regardless of how many bits are set.
2F:F812   8   8   LDA $37
2F:F814   8   8   CMP #$04
2F:F816   8   8   BNE $2F:F81D      ; Any count other than four reaches the axis selection.
2F:F818   8   8   LDA #$04
2F:F81A   8   8   STA $01           ; State four wins before any negation or reflection request.
2F:F81C   8   8   RTS               ; Return to the outer contact and presentation calls.
```

### 2F:F81D

Give vertical contact priority.

```asm
; Source    M   X   Instruction       Interpretation
2F:F81D   8   8   REP #$20          ; Switch to a word accumulator.
2F:F81F  16   8   LDA $2B
2F:F821  16   8   BIT #$000C        ; Test mask $000C first, including simultaneous corner reports.
2F:F824  16   8   BEQ $2F:F830      ; Only the absence of both bits permits a horizontal reversal.
2F:F826  16   8   LDA $1C
2F:F828  16   8   EOR #$FFFF
2F:F82B  16   8   INC A
2F:F82C  16   8   STA $1C           ; Store the two's complement of the vertical step.
2F:F82E  16   8   BRA $2F:F83D      ; Skip horizontal reversal even if both axes were flagged.
```

### 2F:F830

Handle a horizontal report.

```asm
; Source    M   X   Instruction       Interpretation
2F:F830  16   8   BIT #$0003        ; Inspect bits 0 and 1 of the same flags.
2F:F833  16   8   BEQ $2F:F83D      ; A nonzero report with neither axis mask still reaches the command path.
2F:F835  16   8   LDA $1A
2F:F837  16   8   EOR #$FFFF
2F:F83A  16   8   INC A
2F:F83B  16   8   STA $1A           ; Store the negated horizontal step.
```

### 2F:F83D

Finish a nonterminal contact.

```asm
; Source    M   X   Instruction       Interpretation
2F:F83D  16   8   SEP #$20          ; Restore byte accumulator mode.
2F:F83F   8   8   LDA #$2E
2F:F841   8   8   JSL $00851E       ; Submit the positional command only for nonterminal reports.
2F:F845   8   8   RTS
```

### 2F:F846

Attempt a trail allocation every second movement call.

```asm
; Source    M   X   Instruction       Interpretation
2F:F846   8   8   DEC $38           ; Decrement the beam's local counter.
2F:F848   8   8   BNE $2F:F882      ; Odd movement calls return without requesting a slot.
2F:F84A   8   8   LDA #$02
2F:F84C   8   8   STA $38           ; Reload two before checking the limit or allocator.
2F:F84E   8   8   LDA $35
2F:F850   8   8   CMP #$06          ; The limit compares for equality with six, without a greater-than check.
2F:F852   8   8   BEQ $2F:F882      ; Exactly six pending children suppress this attempt.
2F:F854   8   8   JSL $00DA97       ; Request a slot in the separate 40-entry effects pool. Return with byte A and word indices.
```

### 2F:F858

Attach a transient effect to the beam.

```asm
; Source    M   X   Instruction       Interpretation
2F:F858   8  16   BNE $2F:F880      ; An allocation failure consumes the attempt but does not increment the count.
2F:F85A   8  16   INC $35           ; Increment the beam's +$35 byte only after success.
2F:F85C   8  16   INC $0000,X       ; Activate the effect slot.
2F:F85F   8  16   LDA #$10
2F:F861   8  16   STA $000A,X       ; Use effect ID $10.
2F:F864   8  16   LDA #$24
2F:F866   8  16   STA $000B,X       ; Parameter $24 selects the four-byte setup record.
2F:F869   8  16   LDA #$18
2F:F86B   8  16   STA $0002,X       ; The separate action byte $18 selects the eventual release callback.
2F:F86E   8  16   STZ $0003,X       ; Clear effect +$03.
2F:F871   8  16   LDA $11
2F:F873   8  16   STA $0011,X       ; Copy the beam's attributes.
2F:F876   8  16   REP #$20
2F:F878  16  16   TDC               ; Read the beam's direct-page address as a word.
2F:F879  16  16   STA $000C,X       ; Keep this address in effect +$0C. It identifies the beam rather than the mounted emitter.
2F:F87C  16  16   JSL $08E2D4       ; Copy integer coordinates at the post-motion position.
```

### 2F:F880

Return from a trail attempt.

```asm
; Source    M   X   Instruction       Interpretation
2F:F880  16  16   SEP #$30          ; Success has word A and X. A full pool branches here with byte A and word X. Both paths restore byte widths.
2F:F882   8   8   RTS               ; The timer and limit branches come directly here with byte widths.
```

### 2F:F883

Release the beam slot.

```asm
; Source    M   X   Instruction       Interpretation
2F:F883   8   8   JML $00DB67       ; The projectile teardown clears four words without touching the trail count or freeing child slots here.
```

## Sources

- `docs/enemies/native/review/X2-Refleczer.md`
- `docs/enemies/native/direct-control-source.json`
- `docs/enemies/native/direct-control-batches.md`
- `XSharp.Enemies.X2/Enemies/Functional/Refleczer.cs`
- `XSharp.Tests/X2RefleczerReviewTests.cs`

## Open questions

- DB $06 for the data lookups is supported by initialization at $00:8038..803B, matching descriptor and vector records and the existing reviewed tests. The animation services temporarily switch banks and restore the caller bank at $08:C6D8. No live trace established DB on every path.
- Refleczer.ThinkOriginalControl uses a global entity count threshold instead of the eight native projectile slots. RefleczerBeam has no corresponding trail allocator. It calls Kill on contact four while the native outer routine still calls $08:D752 and $00:D859. The effect on actual frame ordering remains unmeasured.
- The beam setup and release paths leave +$35 untouched. A late trail callback addresses that byte without checking the current occupant. Slot reuse before the marker and any resulting interference are unverified. The equality check at six is not a saturating clamp.
- This static review verifies which map records and control paths exist. Engine collision sweeps, actual queue pressure, deferred removal timing and full gameplay parity were not tested.
