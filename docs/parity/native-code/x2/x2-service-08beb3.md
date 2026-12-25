# X2 — Held direction and horizontal speed in jumps, falls and airborne arm shots

At $08:BEB3 on X2 USA, no horizontal input leaves the facing byte and horizontal velocity untouched. Left wins if both bits are held. Any chosen direction sets +$69 and signs the retained +$5C word into +$1A without integrating position. Jump entry calls this helper before the active jump body clears velocity and calls it again. The live jump, fall and both airborne arm-shot bodies clear the horizontal word before calling, so neutral means zero on those paths. First airborne shot entry falls through to motion checks. Second entry returns before them. The reviewed calls use bank $08 code with no relocation into a WRAM routine. D=$09D8 in the retained Stag traces. PHP and PLP preserve the incoming status despite mixed A8 and A16 callers. Both use eight-bit indexes. The listed 8-bit entry reflects the jump path, and SEP #$30 normalizes either width before input decoding.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page, D=$09D8 in the retained Stag traces | +$02 | 1 | Player state written by the common state setter, including wall $12 and second airborne shot $50. | `08:962F`, `08:C664` |
| Player direct page, D=$09D8 in the retained Stag traces | +$03 | 1 | Even substate offset $00, $02 or $04 into three bank-local words per reviewed dispatcher. | `08:9827`, `08:9834`, `08:ADB6`, `08:ADC3`, `08:AEFC`, `08:AF09`, `08:C666` |
| Player direct page, D=$09D8 in the retained Stag traces | +$04 | 3 | Horizontal coordinate with a low fractional byte and two whole pixel bytes. The separate +$79 adjustment propagates carry through all three bytes. | `08:C2DF`, `08:C2E1`, `08:C2E5`, `08:C2EA` |
| Player direct page, D=$09D8 in the retained Stag traces | +$0F | 1 | Animation flags. The low three bits survive the ground transfer, bit $10 permits a buffered transition and bit $80 selects completion. | `08:ADE3`, `08:AF35`, `08:AEBE`, `08:AED0`, `08:B010` |
| Player direct page, D=$09D8 in the retained Stag traces | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units per movement update. A neutral direction leaves the input word unchanged. Active air paths clear it at the caller. | `08:BEC7`, `08:985F`, `08:9861`, `08:994D`, `08:ADF6`, `08:ADF8`, `08:AF48`, `08:AF4A` |
| Player direct page, D=$09D8 in the retained Stag traces | +$1C | 2 | Signed vertical velocity with positive ascent and negative descent. Arm-shot movement checks the sign of the high byte before applying Jump release. | `08:ADFF`, `08:AE09`, `08:AE0B`, `08:AF51`, `08:AF5B`, `08:AF5D`, `08:AEE5`, `08:B025` |
| Player direct page, D=$09D8 in the retained Stag traces | +$1E | 1 | Vertical velocity decrement initialized to $40 subpixels per movement update squared by either airborne arm entry. | `08:ADCD`, `08:AF13` |
| Player direct page, D=$09D8 in the retained Stag traces | +$1F | 1 | Horizontal velocity decrement byte. Active movement clears it independently of both velocity bytes. | `08:9863`, `08:9949`, `08:ADFA`, `08:AF4C` |
| Player direct page, D=$09D8 in the retained Stag traces | +$2D | 1 | A value of $36 bypasses the airborne firing side exit despite a matching held contact bit. | `08:AE94`, `08:AFE6` |
| Player direct page, D=$09D8 in the retained Stag traces | +$37 | 1 | Held input high byte. Masks $01, $02, $08 and $80 indicate Right, Left, Up and Jump. Horizontal sign selection gives Left priority while the side test keeps both bits. | `08:B96A`, `08:9872`, `08:AE03`, `08:AF55`, `08:AE8C`, `08:AFDE` |
| Player direct page, D=$09D8 in the retained Stag traces | +$3B | 1 | Pressed-edge input high byte. Mask $40 buffers a shot and $80 selects the fresh Jump detour. | `08:ADAC`, `08:AE25`, `08:AF77` |
| Player direct page, D=$09D8 in the retained Stag traces | +$5C | 2 | Retained horizontal magnitude in subpixels. Stag 1579 uses $0178 (376), while 2984 uses $0375 (885). The sign helper does not modify this word. | `08:BEBD` |
| Player direct page, D=$09D8 in the retained Stag traces | +$5E | 1 | Latched contact bits. Right $01 and Left $02 align with the held input mask. Support $04 and ceiling $08 are tested first in both arm states. | `08:9856`, `08:ADDD`, `08:AF2F`, `08:AE90`, `08:AFE2` |
| Player direct page, D=$09D8 in the retained Stag traces | +$5F | 2 | Vertical limit word compared to velocity using the N flag of the subtraction result. | `08:9952`, `08:AEE3`, `08:B023` |
| Player direct page, D=$09D8 in the retained Stag traces | +$69 | 1 | Requested facing byte, $00 for Left and $40 for Right. Word BIT at +$68 reads its bit 6 into V. Neutral preserves the entire byte. | `08:B970`, `08:B979`, `08:BEBF` |
| Player direct page, D=$09D8 in the retained Stag traces | +$79 | 2 | Separate signed horizontal displacement in subpixels. Added to position after the speed integration, without changing VX. | `08:C2D8` |
| Player direct page, D=$09D8 in the retained Stag traces | +$7E | 1 | Bit $01 is set at both airborne firing entries. | `08:ADC7`, `08:AF0D` |
| Player direct page, D=$09D8 in the retained Stag traces | +$84 | 1 | Countdown for the jump and first airborne shot wait substates. Zero after decrement selects $02 for the following visit. | `08:9899`, `08:AEF3` |
| Player direct page, D=$09D8 in the retained Stag traces | +$87 | 1 | Bit $02 buffers the second shot and controls its entry selector. Bit $04 marks the fall handoff on script completion. | `08:ADB4`, `08:AEC4`, `08:AF19`, `08:AF1D`, `08:AED6`, `08:B016` |
| Player direct page, D=$09D8 in the retained Stag traces | +$90 | 1 | Low-three-bit pose offset carried between airborne and grounded firing. Added to the base selector, then cleared. | `08:ADD2`, `08:ADDB`, `08:ADE7`, `08:AF23`, `08:AF2C`, `08:AF39` |
| Absolute scratch in the current data bank | $0000 | 2 | Zero or $FFFF used for sign extension. The final ADC consumes its low byte and carry from the low coordinate word. | `08:C2D5`, `08:C2DC`, `08:C2E7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:982C` | `32 98` | `08` | `08:9832` | `08:9829` | Jump dispatch entry at byte offset $00 within three contiguous bank-$08 words. |
| `08:982E` | `47 98` | `08` | `08:9847` | `08:9829` | Jump dispatch entry at byte offset $02 within three contiguous bank-$08 words. |
| `08:9830` | `99 98` | `08` | `08:9899` | `08:9829` | Jump dispatch entry at byte offset $04 within three contiguous bank-$08 words. |
| `08:BEB7` | `6A B9` | `08` | `08:B96A` | `08:BEB6` | Local held-direction resolver used after normalizing both register widths. |
| `08:9837` | `B3 BE` | `08` | `08:BEB3` | `08:9836` | Jump entry calls with A8 before a local velocity clear. |
| `08:9866` | `B3 BE` | `08` | `08:BEB3` | `08:9865` | Active jump calls with A8 after two byte clears. |
| `08:9950` | `B3 BE` | `08` | `08:BEB3` | `08:994F` | Fall calls with A16 after a word clear. |
| `08:ADBB` | `C1 AD` | `08` | `08:ADC1` | `08:ADB8` | First airborne shot substate $00. Program-bank word, indexed by the even +$03 displacement. |
| `08:ADBD` | `DD AD` | `08` | `08:ADDD` | `08:ADB8` | First airborne shot substate $02. Program-bank word, indexed by the even +$03 displacement. |
| `08:ADBF` | `F3 AE` | `08` | `08:AEF3` | `08:ADB8` | First airborne shot substate $04. Program-bank word, indexed by the even +$03 displacement. |
| `08:AF01` | `07 AF` | `08` | `08:AF07` | `08:AEFE` | Second airborne shot substate $00. Program-bank word, indexed by the even +$03 displacement. |
| `08:AF03` | `2F AF` | `08` | `08:AF2F` | `08:AEFE` | Second airborne shot substate $02. Program-bank word, indexed by the even +$03 displacement. |
| `08:AF05` | `33 B0` | `08` | `08:B033` | `08:AEFE` | Second airborne shot substate $04. Program-bank word, indexed by the even +$03 displacement. |
| `08:ADFD` | `B3 BE` | `08` | `08:BEB3` | `08:ADFC` | First active airborne shot calls with byte A after clearing VX and its decrement. |
| `08:ADEC` | `A4 BA` | `08` | `08:BAA4` | `08:ADEB` | First airborne shot tail transfer to grounded state selection. |
| `08:AEA1` | `57 BA` | `08` | `08:BA57` | `08:AEA0` | First airborne shot side transition. |
| `08:AF4F` | `B3 BE` | `08` | `08:BEB3` | `08:AF4E` | Second active airborne shot calls with byte A after clearing VX and its decrement. |
| `08:AF3E` | `AB BA` | `08` | `08:BAAB` | `08:AF3D` | Second airborne shot tail transfer to grounded state selection. |
| `08:AFF3` | `57 BA` | `08` | `08:BA57` | `08:AFF2` | Second airborne shot side transition. |
| `08:AEEE` | `1A C6` | `08` | `08:C61A` | `08:AEED` | First airborne firing movement call. |
| `08:AEF1` | `D3 C2` | `08` | `08:C2D3` | `08:AEF0` | First airborne firing displacement tail call. |
| `08:B02E` | `1A C6` | `08` | `08:C61A` | `08:B02D` | Second airborne firing movement call. |
| `08:B031` | `D3 C2` | `08` | `08:C2D3` | `08:B030` | Second airborne firing displacement tail call. |
| `08:AECB` | `6A B9` | `08` | `08:B96A` | `08:AECA` | Refresh orientation for the buffered second shot. |
| `08:AECE` | `B9 BA` | `08` | `08:BAB9` | `08:AECD` | Transfer to the second-air state selector. |
| `08:C61B` | `19 D9 00` | encoded | `00:D919` | `08:C61A` | Long call from the movement wrapper to the velocity integrator. |
| `08:963A` | `27 98` | `08` | `08:9827` | `08:9631` | State $06 is a byte offset into consecutive little-endian bank-$08 words. |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | State $08 is a byte offset into consecutive little-endian bank-$08 words. |
| `08:9682` | `AC AD` | `08` | `08:ADAC` | `08:9631` | State $4E is a byte offset into consecutive little-endian bank-$08 words. |
| `08:9684` | `FC AE` | `08` | `08:AEFC` | `08:9631` | State $50 is a byte offset into consecutive little-endian bank-$08 words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:BEB3

Sign retained speed for an actual direction and restore caller status.

```asm
; Source    M   X   Instruction       Interpretation
08:BEB3   8   8   PHP               ; Save P before changing widths. Stag 1579 enters twice with P=$34 and $36. Stag 2984 enters with P=$15.
08:BEB4   8   8   SEP #$30          ; Select A8 and eight-bit indexes. This also normalizes the A16 fall site.
08:BEB6   8   8   JSR $B96A         ; The held-input resolver returns its decision in Z and writes +$69 only for a direction.
08:BEB9   8   8   BEQ $08:BEC9      ; Z set means neither direction. Skip the velocity write and restore P directly.
08:BEBB   8   8   REP #$20          ; Widen only A for the retained magnitude and sign calculation.
08:BEBD  16   8   LDA $5C           ; Read the entire speed word, independent of the previous signed velocity.
08:BEBF  16   8   BIT $68           ; A word BIT at +$68 copies bit 14 into V, namely bit $40 of +$69.
08:BEC1  16   8   BVS $08:BEC7      ; Right keeps the positive magnitude.
08:BEC3  16   8   EOR #$FFFF        ; For Left invert all sixteen bits.
08:BEC6  16   8   INC A             ; Add one to complete two’s complement modulo 65536.
08:BEC7  16   8   STA $1A           ; Write the signed result to player +$1A. This instruction does not move the player.
08:BEC9  16   8   PLP               ; Restore the saved status. The neutral path reaches PLP in A8 and the writing path in A16. Neither the resolver Z nor the sign V is a caller result.
```

### 08:BECA

Width-independent return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:BECA   8   8   RTS               ; The jump and arm paths resume in A8. The fall caller resumes in A16, as seen at $08:9952 in Stag 2984.
```

### 08:B96A

Resolve held Left first.

```asm
; Source    M   X   Instruction       Interpretation
08:B96A   8   8   LDA $37           ; Read the held high input byte, not the pressed edge.
08:B96C   8   8   BIT #$02          ; Check bit $02 before bit $01.
08:B96E   8   8   BEQ $08:B973      ; Only when Left is absent test Right.
08:B970   8   8   STZ $69           ; Clear the full orientation byte for Left. STZ preserves the preceding Z=0 even when both directions were held.
08:B972   8   8   RTS
```

### 08:B973

Resolve Right or preserve facing.

```asm
; Source    M   X   Instruction       Interpretation
08:B973   8   8   BIT #$01          ; Test bit $01 of the same held byte.
08:B975   8   8   BEQ $08:B97B      ; With neither direction, return Z=1 without touching +$69.
08:B977   8   8   LDA #$40          ; The nonzero constant sets Z=0.
08:B979   8   8   STA $69           ; Set orientation to exactly $40 for Right.
08:B97B   8   8   RTS
```

### 08:9827

Jump substate dispatch excludes the three data words.

```asm
; Source    M   X   Instruction       Interpretation
08:9827   8   8   LDX $03           ; Use byte +$03 as an even byte displacement.
08:9829   8   8   JMP ($982C,X)     ; Select one of three bank-$08 words starting at $982C. There is no local range mask.
```

### 08:9832

Jump entry evaluates direction before the active body.

```asm
; Source    M   X   Instruction       Interpretation
08:9832   8   8   LDA #$02
08:9834   8   8   STA $03           ; Select substate $02 for future updates.
08:9836   8   8   JSR $BEB3         ; No local clear precedes this call. Stag 1579 shows A=$0178 and vx=376 on return at $08:9839.
```

### 08:9847

Active jump checks firing and ceiling contact.

```asm
; Source    M   X   Instruction       Interpretation
08:9847   8   8   LDA $59
08:9849   8   8   BNE $08:9851      ; A pending shot request also permits the firing helper.
08:984B   8   8   LDA $3B
08:984D   8   8   BIT #$40
08:984F   8   8   BEQ $08:9856      ; With no request or fresh shot, proceed directly to contact.
08:9851   8   8   LDA #$01
08:9853   8   8   JSR $B6E7         ; The shot helper restores byte indexes on exit.
08:9856   8   8   LDA $5E
08:9858   8   8   BIT #$08
08:985A   8   8   BEQ $08:985F      ; Without ceiling bit $08 reach the second direction check.
08:985C   8   8   JMP $BA25         ; Ceiling contact goes straight to the fall request, skipping the active horizontal reset.
```

### 08:985F

Ongoing jump clears both horizontal bytes before recomputing.

```asm
; Source    M   X   Instruction       Interpretation
08:985F   8   8   STZ $1A           ; Clear horizontal velocity low byte with A8.
08:9861   8   8   STZ $1B           ; Clear high byte separately.
08:9863   8   8   STZ $1F           ; Clear the horizontal decrement byte.
08:9865   8   8   JSR $BEB3         ; Stag 1579 enters again with vx=0 and returns 376. On Stag 1580 the held byte $C0 leaves the cleared value intact.
08:9868   8   8   LDA $1D
08:986A   8   8   BPL $08:9872      ; Nonnegative vertical speed proceeds to the held Jump check.
08:986C   8   8   JSR $BA25         ; Negative vertical velocity requests fall.
08:986F   8   8   JMP $98A2         ; Dispatch the new fall state immediately.
```

### 08:9872

Held Jump determines continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:9872   8   8   LDA $37
08:9874   8   8   BIT #$80
08:9876   8   8   BNE $08:987E      ; Held bit $80 allows the other air checks.
08:9878   8   8   JSR $BA25         ; Released Jump requests fall.
08:987B   8   8   JMP $98A2         ; Transfer to the fall handler in this update.
```

### 08:987E

Jump can leave before displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:987E   8   8   BIT #$08
08:9880   8   8   BEQ $08:988E      ; If Up is clear continue to the movement wrapper.
08:9882   8   8   JSR $C418         ; Run the Up admission helper.
08:9885   8   8   BNE $08:988E      ; A nonzero result also continues movement.
08:9887   8   8   LDA #$2A
08:9889   8   8   STA $4E           ; A zero result sets +$4E to $2A.
08:988B   8   8   JMP $BAC0         ; Take the alternate state path before integration.
```

### 08:988E

Surviving jump motion.

```asm
; Source    M   X   Instruction       Interpretation
08:988E   8   8   JSR $C61A         ; Apply velocity and the decrement bytes through the movement wrapper.
08:9891   8   8   JSR $C2D3         ; Apply the separate displacement at +$79.
08:9894   8   8   LDA #$4A
08:9896   8   8   JMP $B930         ; Continue through the pose and timer helper.
```

### 08:9899

Jump substate $04 only waits here.

```asm
; Source    M   X   Instruction       Interpretation
08:9899   8   8   DEC $84           ; Decrement byte +$84.
08:989B   8   8   BNE $08:98A1      ; Nonzero exits without the direction helper.
08:989D   8   8   LDA #$02
08:989F   8   8   STA $03           ; On zero set +$03 to $02. This visit still returns.
08:98A1   8   8   RTS
```

### 08:9949

The falling caller supplies A16 to the same routine.

```asm
; Source    M   X   Instruction       Interpretation
08:9949   8   8   STZ $1F           ; Clear the single horizontal decrement byte before widening.
08:994B   8   8   REP #$20          ; Switch A to word width, leaving eight-bit indexes.
08:994D  16   8   STZ $1A           ; One word clear replaces both byte clears from the jump body.
08:994F  16   8   JSR $BEB3         ; At retained Stag 2984, state $12 is already requested. P=$15 and vx=0 at entry.
08:9952  16   8   LDA $5F           ; Return with P=$15 and vx=885. This LDA reads a word, as it did before the nested SEP.
08:9954  16   8   CMP $1C
08:9956  16   8   BMI $08:995A      ; Skip the vertical write when limit minus current velocity has bit 15 set.
08:9958  16   8   STA $1C           ; Otherwise use the +$5F word as vertical speed.
```

### 08:9839

Continue from jump setup to the active substate code.

```asm
; Source    M   X   Instruction       Interpretation
08:9839   8   8   LDA #$08
08:983B   8   8   JSL $008549       ; Invoke the shared CPU service.
08:983F   8   8   LDA #$01
08:9841   8   8   CLC
08:9842   8   8   ADC $6F           ; Add the current pose offset to the jump base.
08:9844   8   8   JSR $C65A         ; Request the pose and fall through to $08:9847 without returning to the state dispatcher.
```

### 08:ADAC

Airborne first shot in player state $4E.

```asm
; Source    M   X   Instruction       Interpretation
08:ADAC   8   8   LDA $3B
08:ADAE   8   8   BIT #$40
08:ADB0   8   8   BEQ $08:ADB6      ; Without a fresh Shot skip the buffer write.
08:ADB2   8   8   LDA #$02
08:ADB4   8   8   TSB $87           ; Latch bit $02 of +$87 before dispatch.
08:ADB6   8   8   LDX $03           ; Use the substate byte directly.
08:ADB8   8   8   JMP ($ADBB,X)     ; Three little-endian local pointers start at $ADBB. Expected offsets are $00, $02 and $04.
```

### 08:ADC1

First-air entry reaches the motion checks on this same visit.

```asm
; Source    M   X   Instruction       Interpretation
08:ADC1   8   8   LDA #$02
08:ADC3   8   8   STA $03           ; Select substate $02.
08:ADC5   8   8   LDA #$01
08:ADC7   8   8   TSB $7E           ; Set firing flag $01.
08:ADC9   8   8   STZ $64           ; Clear +$64.
08:ADCB   8   8   LDA #$40
08:ADCD   8   8   STA $1E           ; Set the vertical decrement to $40.
08:ADCF   8   8   LDA #$3C
08:ADD1   8   8   CLC
08:ADD2   8   8   ADC $90           ; Add the incoming phase byte to selector $3C.
08:ADD4   8   8   JSR $C65A         ; Request the first-air pose.
08:ADD7   8   8   LDA #$02
08:ADD9   8   8   TRB $A5           ; Clear the first emission marker.
08:ADDB   8   8   STZ $90           ; Consume the phase offset and fall directly through into $08:ADDD.
```

### 08:AEF3

First-air wait substate $04.

```asm
; Source    M   X   Instruction       Interpretation
08:AEF3   8   8   DEC $84           ; Decrement the wait byte.
08:AEF5   8   8   BNE $08:AEFB      ; While nonzero return without motion.
08:AEF7   8   8   LDA #$02
08:AEF9   8   8   STA $03           ; On expiry select $02 and still return.
08:AEFB   8   8   RTS
```

### 08:AEFC

Airborne second shot in player state $50.

```asm
; Source    M   X   Instruction       Interpretation
08:AEFC   8   8   LDX $03           ; Load the substate byte.
08:AEFE   8   8   JMP ($AF01,X)     ; Dispatch through three program-bank words at $AF01. No local bounds test.
```

### 08:AF07

Second-air setup explicitly returns before motion.

```asm
; Source    M   X   Instruction       Interpretation
08:AF07   8   8   LDA #$02
08:AF09   8   8   STA $03           ; Select substate $02 for the next visit.
08:AF0B   8   8   LDA #$01
08:AF0D   8   8   TSB $7E           ; Set firing flag $01.
08:AF0F   8   8   STZ $64           ; Clear +$64.
08:AF11   8   8   LDA #$40
08:AF13   8   8   STA $1E           ; Install the same $40 vertical decrement.
08:AF15   8   8   LDX #$42          ; Default selector $42 uses an eight-bit immediate index.
08:AF17   8   8   LDA #$02
08:AF19   8   8   BIT $87
08:AF1B   8   8   BEQ $08:AF21      ; If the buffer flag is clear keep that selector.
08:AF1D   8   8   TRB $87           ; Consume +$87 bit $02.
08:AF1F   8   8   LDX #$36          ; A buffered second shot uses base $36.
08:AF21   8   8   TXA
08:AF22   8   8   CLC
08:AF23   8   8   ADC $90           ; Add the incoming phase offset.
08:AF25   8   8   JSR $C65A         ; Request the selected pose.
08:AF28   8   8   LDA #$08
08:AF2A   8   8   TRB $A5           ; Clear the second emission marker.
08:AF2C   8   8   STZ $90           ; Reset the phase offset.
08:AF2E   8   8   RTS               ; Return before $08:AF2F. No active direction call or integration on this entry.
```

### 08:B033

Second-air substate $04.

```asm
; Source    M   X   Instruction       Interpretation
08:B033   8   8   RTS               ; The third second-air pointer leads directly to a return.
```

### 08:ADDD

First airborne shot checks support before signing VX.

```asm
; Source    M   X   Instruction       Interpretation
08:ADDD   8   8   LDA $5E           ; Read latched contact bits.
08:ADDF   8   8   BIT #$04
08:ADE1   8   8   BEQ $08:ADEE      ; If support bit $04 is clear, keep the same A for the ceiling test.
08:ADE3   8   8   LDA $0F
08:ADE5   8   8   AND #$07
08:ADE7   8   8   STA $90           ; Save the low three pose bits for the grounded selector.
08:ADE9   8   8   STZ $2F           ; Clear +$2F.
08:ADEB   8   8   JMP $BAA4         ; Request the corresponding grounded shot before the direction routine.
```

### 08:ADEE

First airborne shot resets VX and conditionally cancels upward speed.

```asm
; Source    M   X   Instruction       Interpretation
08:ADEE   8   8   BIT #$08
08:ADF0   8   8   BEQ $08:ADF6      ; No ceiling contact skips the two vertical clears.
08:ADF2   8   8   STZ $1C           ; Clear vertical speed low byte on ceiling contact.
08:ADF4   8   8   STZ $1D           ; Clear its high byte.
08:ADF6   8   8   STZ $1A           ; Clear horizontal speed low byte unconditionally in air.
08:ADF8   8   8   STZ $1B           ; Clear its high byte.
08:ADFA   8   8   STZ $1F           ; Clear the horizontal decrement.
08:ADFC   8   8   JSR $BEB3         ; Sign +$5C into +$1A from held Left or Right. No input retains the just-cleared word.
08:ADFF   8   8   LDA $1D
08:AE01   8   8   BMI $08:AE0D      ; A negative high byte means descent and skips the Jump-release clear.
08:AE03   8   8   LDA $37
08:AE05   8   8   BIT #$80
08:AE07   8   8   BNE $08:AE0D      ; A held Jump preserves the upward word.
08:AE09   8   8   STZ $1C           ; Otherwise clear upward speed low byte.
08:AE0B   8   8   STZ $1D           ; Clear the high byte as well.
```

### 08:AE0D

First airborne shot can leave before side checks.

```asm
; Source    M   X   Instruction       Interpretation
08:AE0D   8   8   LDA $37
08:AE0F   8   8   BIT #$08
08:AE11   8   8   BEQ $08:AE25      ; Up clear reaches the fresh Jump check.
08:AE13   8   8   JSR $C418         ; Test the Up admission helper.
08:AE16   8   8   BNE $08:AE25      ; Nonzero returns to the fresh Jump path.
08:AE18   8   8   JSR $B034         ; Run the corresponding outstanding-stock fallback.
08:AE1B   8   8   JSR $B0A7         ; Clear the active firing flag.
08:AE1E   8   8   LDA #$2A
08:AE20   8   8   STA $4E           ; Set +$4E to $2A.
08:AE22   8   8   JMP $BAC0         ; Exit before ordinary integration.
```

### 08:AE25

First airborne shot has a direct route to side admission.

```asm
; Source    M   X   Instruction       Interpretation
08:AE25   8   8   LDA $3B
08:AE27   8   8   BIT #$80          ; Test pressed Jump independently of the earlier held Jump bit.
08:AE29   8   8   BEQ $08:AE8C      ; No edge reaches the contact mask directly. The fresh Jump path is separate.
```

### 08:AE8C

First airborne shot compares both horizontal bits after signing velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:AE8C   8   8   LDA $37           ; Reload the original held byte even though the direction helper already chose one facing.
08:AE8E   8   8   AND #$03          ; Retain both horizontal bits. A simultaneous input yields $03 here.
08:AE90   8   8   BIT $5E           ; Intersect the raw pair with +$5E, independently of the chosen sign.
08:AE92   8   8   BEQ $08:AEA3      ; No overlap continues into the emission gate.
08:AE94   8   8   LDA $2D
08:AE96   8   8   CMP #$36
08:AE98   8   8   BEQ $08:AEA3      ; Material value $36 bypasses the side exit as well.
08:AE9A   8   8   JSR $B034         ; Try the pending stock fallback.
08:AE9D   8   8   JSR $B0A7         ; Clear the active firing flag.
08:AEA0   8   8   JMP $BA57         ; Request state $12 without running the ordinary movement tail.
```

### 08:AF2F

Second airborne shot checks support before signing VX.

```asm
; Source    M   X   Instruction       Interpretation
08:AF2F   8   8   LDA $5E           ; Read latched contact bits.
08:AF31   8   8   BIT #$04
08:AF33   8   8   BEQ $08:AF40      ; If support bit $04 is clear, keep the same A for the ceiling test.
08:AF35   8   8   LDA $0F
08:AF37   8   8   AND #$07
08:AF39   8   8   STA $90           ; Save the low three pose bits for the grounded selector.
08:AF3B   8   8   STZ $2F           ; Clear +$2F.
08:AF3D   8   8   JMP $BAAB         ; Request the corresponding grounded shot before the direction routine.
```

### 08:AF40

Second airborne shot resets VX and conditionally cancels upward speed.

```asm
; Source    M   X   Instruction       Interpretation
08:AF40   8   8   BIT #$08
08:AF42   8   8   BEQ $08:AF48      ; No ceiling contact skips the two vertical clears.
08:AF44   8   8   STZ $1C           ; Clear vertical speed low byte on ceiling contact.
08:AF46   8   8   STZ $1D           ; Clear its high byte.
08:AF48   8   8   STZ $1A           ; Clear horizontal speed low byte unconditionally in air.
08:AF4A   8   8   STZ $1B           ; Clear its high byte.
08:AF4C   8   8   STZ $1F           ; Clear the horizontal decrement.
08:AF4E   8   8   JSR $BEB3         ; Sign +$5C into +$1A from held Left or Right. No input retains the just-cleared word.
08:AF51   8   8   LDA $1D
08:AF53   8   8   BMI $08:AF5F      ; A negative high byte means descent and skips the Jump-release clear.
08:AF55   8   8   LDA $37
08:AF57   8   8   BIT #$80
08:AF59   8   8   BNE $08:AF5F      ; A held Jump preserves the upward word.
08:AF5B   8   8   STZ $1C           ; Otherwise clear upward speed low byte.
08:AF5D   8   8   STZ $1D           ; Clear the high byte as well.
```

### 08:AF5F

Second airborne shot can leave before side checks.

```asm
; Source    M   X   Instruction       Interpretation
08:AF5F   8   8   LDA $37
08:AF61   8   8   BIT #$08
08:AF63   8   8   BEQ $08:AF77      ; Up clear reaches the fresh Jump check.
08:AF65   8   8   JSR $C418         ; Test the Up admission helper.
08:AF68   8   8   BNE $08:AF77      ; Nonzero returns to the fresh Jump path.
08:AF6A   8   8   JSR $B047         ; Run the corresponding outstanding-stock fallback.
08:AF6D   8   8   JSR $B0A7         ; Clear the active firing flag.
08:AF70   8   8   LDA #$2A
08:AF72   8   8   STA $4E           ; Set +$4E to $2A.
08:AF74   8   8   JMP $BAC0         ; Exit before ordinary integration.
```

### 08:AF77

Second airborne shot has a direct route to side admission.

```asm
; Source    M   X   Instruction       Interpretation
08:AF77   8   8   LDA $3B
08:AF79   8   8   BIT #$80          ; Test pressed Jump independently of the earlier held Jump bit.
08:AF7B   8   8   BEQ $08:AFDE      ; No edge reaches the contact mask directly. The fresh Jump path is separate.
```

### 08:AFDE

Second airborne shot compares both horizontal bits after signing velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:AFDE   8   8   LDA $37           ; Reload the original held byte even though the direction helper already chose one facing.
08:AFE0   8   8   AND #$03          ; Retain both horizontal bits. A simultaneous input yields $03 here.
08:AFE2   8   8   BIT $5E           ; Intersect the raw pair with +$5E, independently of the chosen sign.
08:AFE4   8   8   BEQ $08:AFF5      ; No overlap continues into the emission gate.
08:AFE6   8   8   LDA $2D
08:AFE8   8   8   CMP #$36
08:AFEA   8   8   BEQ $08:AFF5      ; Material value $36 bypasses the side exit as well.
08:AFEC   8   8   JSR $B047         ; Try the pending stock fallback.
08:AFEF   8   8   JSR $B0A7         ; Clear the active firing flag.
08:AFF2   8   8   JMP $BA57         ; Request state $12 without running the ordinary movement tail.
```

### 08:AEBE

First-shot buffer can transfer before ordinary motion.

```asm
; Source    M   X   Instruction       Interpretation
08:AEBE   8   8   LDA $0F
08:AEC0   8   8   BIT #$10
08:AEC2   8   8   BEQ $08:AED0      ; Without animation bit $10 check for script completion instead.
08:AEC4   8   8   LDA $87
08:AEC6   8   8   BIT #$02
08:AEC8   8   8   BEQ $08:AED0      ; Also require the earlier buffered Shot bit.
08:AECA   8   8   JSR $B96A         ; Re-evaluate requested facing without rewriting horizontal speed.
08:AECD   8   8   JMP $BAB9         ; Request $50 and return through the state setter, skipping the motion tail.
```

### 08:AED0

First airborne shot completion gate.

```asm
; Source    M   X   Instruction       Interpretation
08:AED0   8   8   LDA $0F
08:AED2   8   8   BPL $08:AEDE      ; When animation bit 7 is clear continue to motion.
08:AED4   8   8   LDA #$04
08:AED6   8   8   TSB $87           ; Set +$87 bit $04 for the fall handoff.
08:AED8   8   8   JSR $B0A7         ; Clear the active firing flag.
08:AEDB   8   8   JMP $BA25         ; Request fall without the ordinary position step.
```

### 08:AEDE

First airborne shot continues to position integration.

```asm
; Source    M   X   Instruction       Interpretation
08:AEDE   8   8   JSR $C65F         ; Run the animation advance helper on this path.
08:AEE1   8   8   REP #$20          ; Widen A for the signed velocity fields.
08:AEE3  16   8   LDA $5F
08:AEE5  16   8   CMP $1C
08:AEE7  16   8   BMI $08:AEEB      ; Skip vertical replacement if bit 15 of limit minus speed is set.
08:AEE9  16   8   STA $1C           ; Otherwise write the vertical limit.
08:AEEB  16   8   SEP #$20          ; Restore byte A.
08:AEED   8   8   JSR $C61A         ; Apply the velocity decrements and integrate the coordinates.
08:AEF0   8   8   JMP $C2D3         ; Tail-call the separate +$79 horizontal displacement.
```

### 08:B010

Second airborne shot completion gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B010   8   8   LDA $0F
08:B012   8   8   BPL $08:B01E      ; When animation bit 7 is clear continue to motion.
08:B014   8   8   LDA #$04
08:B016   8   8   TSB $87           ; Set +$87 bit $04 for the fall handoff.
08:B018   8   8   JSR $B0A7         ; Clear the active firing flag.
08:B01B   8   8   JMP $BA25         ; Request fall without the ordinary position step.
```

### 08:B01E

Second airborne shot continues to position integration.

```asm
; Source    M   X   Instruction       Interpretation
08:B01E   8   8   JSR $C65F         ; Run the animation advance helper on this path.
08:B021   8   8   REP #$20          ; Widen A for the signed velocity fields.
08:B023  16   8   LDA $5F
08:B025  16   8   CMP $1C
08:B027  16   8   BMI $08:B02B      ; Skip vertical replacement if bit 15 of limit minus speed is set.
08:B029  16   8   STA $1C           ; Otherwise write the vertical limit.
08:B02B  16   8   SEP #$20          ; Restore byte A.
08:B02D   8   8   JSR $C61A         ; Apply the velocity decrements and integrate the coordinates.
08:B030   8   8   JMP $C2D3         ; Tail-call the separate +$79 horizontal displacement.
```

### 08:BA57

Side request changes state without locally clearing horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:BA57   8   8   SEP #$30          ; Normalize both register widths.
08:BA59   8   8   STZ $55           ; Reset +$55.
08:BA5B   8   8   STZ $2F           ; Reset +$2F.
08:BA5D   8   8   STZ $6C           ; Reset +$6C.
08:BA5F   8   8   LDA #$12
08:BA61   8   8   JMP $C664         ; Transfer with A=$12 to the state setter.
```

### 08:BAB9

Select the second-air entry.

```asm
; Source    M   X   Instruction       Interpretation
08:BAB9   8   8   SEP #$30          ; Normalize A and indexes.
08:BABB   8   8   LDA #$50
08:BABD   8   8   JMP $C664         ; Set state $50 through the common state setter.
```

### 08:C664

Update the player state and reset the substate.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Store A as the new player state.
08:C666   8   8   STZ $03           ; Reset +$03 to zero. This helper does not integrate motion.
08:C668   8   8   RTS
```

### 08:C61A

Bank-zero motion wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C61A   8   8   JSL $00D919       ; Call the integrator through the original 24-bit operand.
08:C61E   8   8   RTS
```

### 08:C2D3

Apply a distinct signed displacement to the 24-bit horizontal coordinate.

```asm
; Source    M   X   Instruction       Interpretation
08:C2D3   8   8   REP #$21          ; Clear carry and work in A16.
08:C2D5  16   8   STZ $0000         ; Initialize the sign-extension scratch to zero.
08:C2D8  16   8   LDA $79           ; Read the signed horizontal offset in subpixels.
08:C2DA  16   8   BPL $08:C2DF      ; Positive and zero amounts retain a zero upper extension.
08:C2DC  16   8   DEC $0000         ; Negative displacement selects $FFFF as the extension.
08:C2DF  16   8   ADC $04           ; Add to the low coordinate word, beginning with the fractional byte.
08:C2E1  16   8   STA $04           ; Store the low sixteen bits.
08:C2E3  16   8   SEP #$20          ; Select A8 without disturbing carry.
08:C2E5   8   8   LDA $06
08:C2E7   8   8   ADC $0000         ; Add the low extension byte and the retained carry into the high coordinate byte.
08:C2EA   8   8   STA $06           ; Commit the high coordinate. The stored horizontal speed is untouched.
08:C2EC   8   8   RTS
```

### 08:962F

Player state dispatch into the reviewed handlers.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Load the even primary state byte as the word-table displacement.
08:9631   8   8   JMP ($9634,X)     ; Program-bank indexed jump through $9634. Only states $06, $08, $4E and $50 are linked here.
```

## Sources

- `docs/parity/stag-blocked-dash-jump-instructions.csv`
- `docs/parity/stag-wall-kick-entry-instructions.csv`
- `docs/parity/stag-wall-floor-instructions.csv`
- `docs/parity/x2-neon-dash-release.md`
- `XSharp/Engine/Keys.cs`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/StoredArmDashTests.cs`

## Open questions

- The retained Stag instruction CSVs corroborate right and neutral input in jump and fall. They do not capture a simultaneous Left and Right decision, the airborne shot paths or a neutral call with nonzero incoming velocity. No new emulator, managed test or replay was run.
- PlayerArmFiring.AdvanceNativeArmFiring selects Left before Right for movement, matching the sign helper, but its early wall check collapses the two input bits to one side. Native $08:AE8C and $08:AFDE intersect both held bits with +$5E after signing velocity. With both bits held, right-only contact and +$2D other than $36, the native horizontal sign is left while the contact check can still select the wall path. The managed early check tests left contact only for those key flags. Reachability through input filtering and agreement of contact and material gates are unverified.
- The native airborne routines write +$1A before checking side contact and before a buffered first-to-second transition. In PlayerArmFiring.cs the side-contact and DeferredMotion exits set nativeArmMotion to zero and return before the normal horizontal velocity assignment. This is a local difference in write order. Its effect on final stored velocity, facing or later movement under actual play is unverified.
- The post-emission tails below show the eight-bit index route with no allocation attempt or a successful allocation. A failed $00:DB02 can also enter them with wide indexes. The shown tail instructions through the next helper call have width-independent index operands. Further index recovery on that alternate path, ladder conditions, fresh Jump detours and collision response are outside this review.
