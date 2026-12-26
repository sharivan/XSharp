# X2 — Stage 00 player landing and delayed stage-effect release

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The type 1 $0A placement count is zero. Stage and checkpoint zero can select player action $5A. Phase eight tests floor contact, enters the 120-visit wait and attempts one allocation from the $1818 pool. The resulting effect snapshots the camera center at initialization and holds that position. Across uninterrupted ordinary effect visits, visit 1 initializes, visits 2 through 33 wait, visits 34 through 163 advance and attempt submission, and visit 164 clears the slot. The player sequence ends through its own timer and does not await this release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage effect D = $1818 + $20*n | +$00 | 1 | A positive activation runs during normal service. Restricted service can resubmit a previous result but skips the controller. | `08:A9A4`, `80:D010`, `80:D035`, `80:D039`, `00:DB5E` |
| Stage effect D = $1818 + $20*n | +$01 | 1 | Zero on allocation. Increment once on initialization. Any nonzero value selects the delay and termination checks. | `01:EABF`, `01:EAC3`, `00:DB5E` |
| Stage effect D = $1818 + $20*n | +$05 | 2 | Integer X = camera X + 128 when initialized. The fractional byte at +$04 is unused here. | `01:EADB`, `00:D85C` |
| Stage effect D = $1818 + $20*n | +$08 | 2 | Integer Y = camera Y + 112 when initialized. Both sums wrap independently. | `01:EAE4`, `00:D86B` |
| Stage effect D = $1818 + $20*n | +$0A | 1 | Effect class $0A, interpreted in the $F653 directory only. | `08:A9A9`, `80:D018`, `80:D03F` |
| Stage effect D = $1818 + $20*n | +$0B | 1 | Parameter tested for zero. The identified producer writes one. | `08:A9AE`, `01:EACB` |
| Stage effect D = $1818 + $20*n | +$0C | 1 | Start delay 32, decremented once per eligible active visit with a nonzero entry count. | `01:EAEA`, `01:EAF6`, `01:EAFA` |
| Stage effect D = $1818 + $20*n | +$0E | 1 | Submission status. Restricted service tests bit seven on a positive activation. | `80:D016`, `80:D048`, `00:D87B`, `00:D882`, `00:DB62` |
| Stage effect D = $1818 + $20*n | +$0F | 1 | Current control byte. A negative value retires the slot before clock advancement and further ordinary submission. | `08:C6CD`, `01:EAFD`, `00:DB62` |
| Stage effect D = $1818 + $20*n | +$11 | 1 | Constant attribute byte $32 independent of parameter. | `01:EAC7` |
| Stage effect D = $1818 + $20*n | +$12 | 1 | Inherited queue selection input. Neither the producer nor initializer explicitly sets this byte. | `00:D886` |
| Stage effect D = $1818 + $20*n | +$13 | 1 | Clock duration. Frozen throughout the initial wait. | `08:C6C7`, `08:C677` |
| Stage effect D = $1818 + $20*n | +$14 | 2 | Bank-local address of the current three-byte record. Initialization first uses it as the group base. | `08:C6A9`, `08:C6BD`, `08:C6C1`, `08:C681` |
| Stage effect D = $1818 + $20*n | +$16 | 1 | Group $19 for selector zero. | `01:EAEE`, `08:C697` |
| Stage effect D = $1818 + $20*n | +$18 | 1 | Offset zero or $60 selected by +$0B. No other local branch depends on that parameter. | `01:EAD1` |
| Player D=$09D8 | +$02 | 1 | Intro action byte offset $5A, reset at release. | `08:9556`, `08:962F`, `08:B9BA` |
| Player D=$09D8 | +$03 | 1 | Even phase byte. Ordinary progression is $00, $02, $04, $0C, $06, $08 and $0A before reset. | `08:A8A0`, `08:A8B5`, `08:A903`, `08:A95F`, `08:A977`, `08:A98E`, `08:B9BC` |
| Player D=$09D8 | +$2B | 1 | Floor bit $04 admits a single class $0A attempt in phase eight. | `08:A986`, `08:A988` |
| Player D=$09D8 | +$4E | 1 | Countdown used by the distinct intermittent $14 effect. | `08:A8BF`, `08:A9FB`, `08:AA06` |
| Player D=$09D8 | +$8B | 1 | Early vertical toggle countdown, reused for the 120-visit player wait after landing. | `08:A9D9`, `08:A9DF`, `08:A992`, `08:A9BF` |
| Low WRAM | $1F54 | 2 | Saved random state copied from $09D6 before forcing $0D37 and restored at the end of the player sequence. | `08:A8D3`, `08:A8D6`, `08:A8DC`, `08:A9CA`, `08:A9D0` |
| Low WRAM | $1FAD | 1 | Stage byte, combined with checkpoint to select the setup path. | `08:954C` |
| Low WRAM | $1FB4 | 1 | Checkpoint byte. Nonzero skips the $5A write here. | `08:954F` |
| Low WRAM | $1F4F | 1 | Opening-action marker set with $5A and cleared after the player wait. | `08:9558`, `08:A9C7` |
| Low WRAM | $1E62 | 2 | Camera boundary transition step. The controller writes only the low byte. | `08:A8FE`, `08:A928`, `08:A95A`, `08:A996` |
| Low WRAM | $1E64 | 2 | Camera following movement cap. Again only the low byte is changed. | `08:A8F9`, `08:A923`, `08:A955`, `08:A99B` |
| Player D=$09D8 | +$1A | 2 | Horizontal velocity in units of 1/256 pixel, set to $0600, $0500 and $0600 at the successive transitions. | `08:A8D1`, `08:A91D`, `08:A94A` |
| Player D=$09D8 | +$1C | 2 | Signed upward speed. Alternates during approach. The sign of its high byte determines the transition to the landing check. | `08:AAA3`, `08:A9E3`, `08:A9E9`, `08:A94F`, `08:A971` |
| Player D=$09D8 | +$1E | 2 | The initial word $0040 places the vertical and horizontal acceleration bytes in that order. | `08:AAA8` |
| Low WRAM | $1F29 | 1 | Zero chooses the unrestricted stage-effect pass. A nonzero byte selects the restricted one. | `00:CF2F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F667` | `0D F7` | `80` | `80:F70D` | `80:D01C` | Ordinary pass. The low and high LoROM bank mirrors share this word. |
| `80:F667` | `0D F7` | `80` | `80:F70D` | `80:D043` | Restricted pass uses the same physical slot for negative activation. |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | Restricted resubmission only. |
| `80:F70E` | `BF EA 01` | encoded | `01:EABF` | `80:F70D` | Only index $0A among the 128 byte-doubled indices selects this bridge. |
| `01:EAF3` | `90 C6 08` | encoded | `08:C690` | `01:EAF2` | Initialize selector zero with saved status. |
| `01:EB02` | `5C DB 00` | encoded | `00:DB5C` | `01:EB01` | Clear only words +$00, +$02 and +$0E. The delay byte is not a placement latch. |
| `01:EB06` | `73 C6 08` | encoded | `08:C673` | `01:EB05` | Advance while retaining caller status. |
| `01:EB0A` | `59 D8 00` | encoded | `00:D859` | `01:EB09` | Ordinary visibility check and submission. |
| `00:CF35` | `2D D0` | `00` | `00:D02D` | `00:CF34` | Restricted service. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Ordinary service. |
| `08:A99F` | `97 DA 00` | encoded | `00:DA97` | `08:A99E` | Request one record from the same pool as the assigned dispatch. |
| `08:A9B6` | `5A C6` | `08` | `08:C65A` | `08:A9B5` | Finish the caller through the selector wrapper. |
| `08:C65B` | `90 C6 08` | encoded | `08:C690` | `08:C65A` | Common selector helper. |
| `2F:A04B` | `CF C7 2F` | encoded | `2F:C7CF` | `08:C6A5` | The split base and bank loads at $08:C6A5 and $08:C6AD read the three-byte group $19 directory entry. |
| `08:968E` | `9D A8` | `08` | `08:A89D` | `08:9631` | Intro player action $5A. |
| `08:A8A5` | `B3 A8` | `08` | `08:A8B3` | `08:A8A2` | Set up the intro. |
| `08:A8A7` | `E6 A8` | `08` | `08:A8E6` | `08:A8A2` | Move relative to camera. |
| `08:A8A9` | `08 A9` | `08` | `08:A908` | `08:A8A2` | Approach the first threshold. |
| `08:A8AB` | `71 A9` | `08` | `08:A971` | `08:A8A2` | Observe vertical velocity. |
| `08:A8AD` | `86 A9` | `08` | `08:A986` | `08:A8A2` | Check for landing. |
| `08:A8AF` | `BF A9` | `08` | `08:A9BF` | `08:A8A2` | Wait for release. |
| `08:A8B1` | `38 A9` | `08` | `08:A938` | `08:A8A2` | Approach the launch threshold. |
| `08:A89E` | `F0 A9` | `08` | `08:A9F0` | `08:A89D` | Additional effect check before each phase. |
| `08:A9D7` | `B4 B9` | `08` | `08:B9B4` | `08:A9D6` | Finish player action after the independent wait. |
| `08:C660` | `73 C6 08` | encoded | `08:C673` | `08:C65F` | Advance the current clock. |
| `08:C61B` | `19 D9 00` | encoded | `00:D919` | `08:C61A` | Accelerated integration. |
| `08:C620` | `AF D9 00` | encoded | `00:D9AF` | `08:C61F` | Displacement only. |
| `08:A97E` | `5F C6` | `08` | `08:C65F` | `08:A97D` | Extra advance on transition. |
| `08:A981` | `5F C6` | `08` | `08:C65F` | `08:A980` | Common advance. |
| `08:A984` | `1A C6` | `08` | `08:C61A` | `08:A983` | Accelerated movement. |
| `08:A9EE` | `1F C6` | `08` | `08:C61F` | `08:A9ED` | Integrate after the vertical-toggle check. |
| `08:AA09` | `97 DA 00` | encoded | `00:DA97` | `08:AA08` | Attempt intermittent request. |
| `08:AA26` | `97 DA 00` | encoded | `00:DA97` | `08:AA25` | Attempt periodic request. |
| `08:A8CA` | `63 AA` | `08` | `08:AA63` | `08:A8C9` | Initial effect pair and player motion setup. |
| `08:AA64` | `97 DA 00` | encoded | `00:DA97` | `08:AA63` | First class $14 attempt. |
| `08:AA78` | `97 DA 00` | encoded | `00:DA97` | `08:AA77` | Second class $14 attempt. |
| `08:A8E7` | `D9 A9` | `08` | `08:A9D9` | `08:A8E6` | Toggle before camera-relative comparison. |
| `08:A906` | `1E AA` | `08` | `08:AA1E` | `08:A905` | Try the periodic request. |
| `08:A933` | `1E AA` | `08` | `08:AA1E` | `08:A932` | Try the periodic request below the first threshold. |
| `08:A936` | `D9 A9` | `08` | `08:A9D9` | `08:A935` | Toggle and move. |
| `08:A969` | `5F C6` | `08` | `08:C65F` | `08:A968` | Advance the clock. |
| `08:A96C` | `1E AA` | `08` | `08:AA1E` | `08:A96B` | Try the periodic request before launch. |
| `08:A96F` | `D9 A9` | `08` | `08:A9D9` | `08:A96E` | Toggle and move before launch. |
| `08:A9B9` | `1A C6` | `08` | `08:C61A` | `08:A9B8` | Integrate when not grounded. |
| `08:A9BC` | `5F C6` | `08` | `08:C65F` | `08:A9BB` | Advance before landing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Ordinary pass over the forty stage effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Start at direct page $1818.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Each slot receives byte registers.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip a zero activation byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear bit seven of the submission byte.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Class $0A doubles to $14. Read the program-bank word at $F653 + $14.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Advance D by $20.
80:D025  16   8   CMP #$1D18        ; Stop before $1D18.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted pass over the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip an empty slot.
80:D039   8   8   BPL $80:D048      ; Positive activation bypasses controller execution.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Only negative activations use the same class directory here.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Retain a previously submitted positive slot during restricted updates.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; A clear high bit bypasses submission.
80:D04C   8   8   JSL $00D859       ; This call does not run the controller or advance its clock.
80:D050   8   8   REP #$21          ; Resume traversal for all paths.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F70D

Class $0A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F70D   8   8   JSL $01EABF       ; Call the effect with M8 X8 and D at the current slot.
80:F711   8   8   RTS               ; Return to either pool pass.
```

### 01:EABF

Initialize once without submitting.

```asm
; Source    M   X   Instruction       Interpretation
01:EABF   8   8   LDA $01
01:EAC1   8   8   BNE $01:EAF6      ; Any nonzero initialization byte enters the active path.
01:EAC3   8   8   INC $01           ; Promote zero to one. No ownership pointer is installed.
01:EAC5   8   8   LDA #$32
01:EAC7   8   8   STA $11           ; Replace the attribute byte with $32.
01:EAC9   8   8   LDA #$00
01:EACB   8   8   LDX $0B           ; Zero parameter selects zero. Any nonzero parameter selects $60.
01:EACD   8   8   BEQ $01:EAD1
01:EACF   8   8   LDA #$60
01:EAD1   8   8   STA $18           ; Store the selected resource offset.
01:EAD3   8   8   REP #$21          ; Widen A and clear carry. Keep X8.
01:EAD5  16   8   LDA $1E5D
01:EAD8  16   8   ADC #$0080
01:EADB  16   8   STA $05           ; Snapshot camera X plus 128 in the integer X word.
01:EADD  16   8   LDA $1E60
01:EAE0  16   8   CLC               ; Discard the horizontal carry before computing Y.
01:EAE1  16   8   ADC #$0070
01:EAE4  16   8   STA $08           ; Snapshot camera Y plus 112. Later movement of the camera does not recenter this effect.
01:EAE6  16   8   SEP #$20
01:EAE8   8   8   LDA #$20
01:EAEA   8   8   STA $0C           ; Seed a delay of 32 executed visits.
01:EAEC   8   8   LDA #$19
01:EAEE   8   8   STA $16           ; Set group $19.
01:EAF0   8   8   LDA #$00
01:EAF2   8   8   JML $08C690       ; Initialize selector zero by a long tail jump. This visit performs no clock advance or normal submission.
```

### 01:EAF6

Wait without advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
01:EAF6   8   8   LDA $0C
01:EAF8   8   8   BEQ $01:EAFD      ; Only zero on entry permits the next branch.
01:EAFA   8   8   DEC $0C           ; Decrement and return even when the new value is zero. The final count of one consumes a full visit.
01:EAFC   8   8   RTL
```

### 01:EAFD

Check the sign of the current script control before stepping.

```asm
; Source    M   X   Instruction       Interpretation
01:EAFD   8   8   LDA $0F
01:EAFF   8   8   BPL $01:EB05      ; A clear sign permits one advance. The remaining duration is not tested here.
01:EB01   8   8   JML $00DB5C       ; A negative control requests immediate release without one more submission.
```

### 01:EB05

Step once then submit.

```asm
; Source    M   X   Instruction       Interpretation
01:EB05   8   8   JSL $08C673       ; If this step loads a negative control the current path still proceeds to submission.
01:EB09   8   8   JML $00D859       ; The negative control takes effect at the next eligible entry.
```

### 00:DA97

Search for a free stage-effect slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30          ; Widen both A and indices.
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Read the combined activation and initialization word.
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word takes the shared success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step by the 32-byte record size.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before $1D18.
00:DAAC  16  16   SEP #$20          ; Return failure with M8 X16 and Z clear.
00:DAAE   8  16   LDA #$01
00:DAB0   8  16   RTL
```

### 00:DAFF

Preserve the address of a free slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A, leaving X16 at the free record.
00:DB01   8  16   RTL
```

### 00:DB5C

Release a slot without traversing a backlink.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear activation and initialization.
00:DB60  16   8   STZ $02           ; Clear the mode word.
00:DB62  16   8   STZ $0E           ; Clear both the submission byte and script control.
00:DB64  16   8   SEP #$20          ; Return with byte A. Index width is unchanged.
00:DB66   8   8   RTL
```

### 00:CF2F

Select the restricted stage-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; A zero $1F29 uses the normal loop at $CF39.
00:CF34   8   8   JSR $D02D         ; Otherwise enter the restricted loop.
00:CF37   8   8   BRA $00:CF3C
```

### 00:CF39

Select the normal stage-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Low-bank call to the same physical bytes as $80:D008.
```

### 08:C690

Resolve the effect group and selector.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP               ; Save status and DB before widening both registers.
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Absolute scratch $000E saves the selector. This is distinct from effect +$0E.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX               ; X = 3 times group. Group $19 selects directory entry $2F:A04B.
08:C6A5  16  16   LDA $2FA000,X     ; Read the base word.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read its bank separately.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Use twice the selector. Here selector zero uses offset zero.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read a relative word from the selected bank.
08:C6BF  16  16   ADC $14           ; The $19 directory base is $2F:C7CF and the selector-zero relative word is two. Store the sum $C7D1.
```

### 08:C6C1

Load one three-byte control record.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Selector initialization reaches this store with X16. A clock step has X8 here. Both paths have M16 and the next SEP narrows both registers.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load duration into +$13.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Load the control byte tested at $01:EAFD.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Mark the changed record.
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore caller status after restoring DB.
```

### 08:C6DA

Return to either clock caller.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The callers for this effect entered M8 X8.
```

### 08:C673

Advance the current record only on expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement the byte duration on each call. Zero initially would wrap.
08:C679   8   8   BNE $08:C6D8      ; A nonzero result skips record replacement.
08:C67B   8   8   LDA #$2F          ; Use DB=$2F for the next record.
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; One record occupies three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; For this effect only nonnegative controls reach this helper, so the next sequential record is selected.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; The generic negative-control redirect is bypassed by the earlier effect sign test.
08:C68E  16   8   BRA $08:C6C1
```

### 00:D859

Check fixed integer coordinates against the current camera.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Biased unsigned X comparison. In ordinary signed offsets the accepted interval is [-32,288).
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Y offsets use [-16,240).
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Out of bounds clears +$0E. The effect can remain active until its own termination test.
00:D87D   8   8   RTL
```

### 00:D87E

Record an in-range submission.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81. Its high bit permits restricted resubmission.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; The queue index comes from +$12. A negative value selects $0A. This controller has no local +$12 write.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Continue through the shared submission directory.
```

### 08:A99E

Request a stage-effect record.

```asm
; Source    M   X   Instruction       Interpretation
08:A99E   8   8   JSL $00DA97       ; The return conventions are M8 X16 and Z set on success.
```

### 08:A9A2

Post the effect or proceed after exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
08:A9A2   8  16   BNE $08:A9B1      ; A full pool skips the three writes. The caller still advances its own sequence.
08:A9A4   8  16   INC $0000,X       ; A zero first word becomes activation one, initialization zero.
08:A9A7   8  16   LDA #$0A
08:A9A9   8  16   STA $000A,X       ; Write class $0A into the allocated slot.
08:A9AC   8  16   LDA #$01
08:A9AE   8  16   STA $000B,X       ; Parameter one selects the $60 branch at $01:EACF.
08:A9B1   8  16   SEP #$10          ; Both paths normalize byte indices.
08:A9B3   8   8   LDA #$49
08:A9B5   8   8   JMP $C65A         ; Selector $49 belongs to the caller. The effect initializes its own selector later.
```

### 08:C65A

Initialize the calling actor script.

```asm
; Source    M   X   Instruction       Interpretation
08:C65A   8   8   JSL $08C690       ; Long call with current D unchanged.
08:C65E   8   8   RTS               ; Return through the existing caller stack.
```

### 08:962F

Select the player action.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; A byte offset of $5A selects word $08:968E.
```

### 08:A89D

Run the preliminary effect check and select an intro phase.

```asm
; Source    M   X   Instruction       Interpretation
08:A89D   8   8   JSR $A9F0         ; The class $14 request is a separate predispatch check. It can consume a slot before the phase runs.
08:A8A0   8   8   LDX $03
08:A8A2   8   8   JMP ($A8A5,X)     ; Seven 16-bit targets indexed by the even player phase.
```

### 08:A8B3

Initialize player action $5A.

```asm
; Source    M   X   Instruction       Interpretation
08:A8B3   8   8   LDA #$02
08:A8B5   8   8   STA $03           ; Set phase two and related control bytes.
08:A8B7   8   8   STA $30
08:A8B9   8   8   STA $64
08:A8BB   8   8   STA $7D
08:A8BD   8   8   LDA #$01
08:A8BF   8   8   STA $4E           ; Seed the intermittent effect countdown.
08:A8C1   8   8   STZ $0000
08:A8C4   8   8   LDA #$01
08:A8C6   8   8   STA $0001
08:A8C9   8   8   JSR $AA63         ; Try two class $14 requests with scratch parameters zero and one.
08:A8CC   8   8   REP #$20
08:A8CE  16   8   LDA #$0600
08:A8D1  16   8   STA $1A           ; Install horizontal velocity $0600.
08:A8D3  16   8   LDA $09D6
08:A8D6  16   8   STA $1F54         ; Save the original 16-bit generator state.
08:A8D9  16   8   LDA #$0D37
08:A8DC  16   8   STA $09D6         ; Replace it with $0D37 during this sequence.
08:A8DF  16   8   SEP #$20
08:A8E1   8   8   LDA #$7B
08:A8E3   8   8   JMP $C65A         ; Initialize player selector $7B.
```

### 08:A8E6

Advance until player X exceeds camera X plus 160.

```asm
; Source    M   X   Instruction       Interpretation
08:A8E6   8   8   JSR $A9D9         ; Apply the vertical toggle and displacement first.
08:A8E9   8   8   REP #$21
08:A8EB  16   8   LDA $1E5D
08:A8EE  16   8   ADC #$00A0
08:A8F1  16   8   CMP $05
08:A8F3  16   8   SEP #$20
08:A8F5   8   8   BCS $08:A905      ; Equality stays in phase two.
08:A8F7   8   8   LDA #$07
08:A8F9   8   8   STA $1E64
08:A8FC   8   8   LDA #$01
08:A8FE   8   8   STA $1E62
08:A901   8   8   LDA #$04
08:A903   8   8   STA $03           ; Choose phase four for the next visit.
08:A905   8   8   JMP $AA1E         ; Use the periodic class $10 request on both paths.
```

### 08:A938

Launch only after passing $0EA0.

```asm
; Source    M   X   Instruction       Interpretation
08:A938   8   8   REP #$20
08:A93A  16   8   LDA #$0EA0
08:A93D  16   8   CMP $05
08:A93F  16   8   BCS $08:A966      ; Equality stays in phase $0C.
08:A941  16   8   LDA #$0F60
08:A944  16   8   STA $1E6E         ; Write $0F60 to $1E6E.
08:A947  16   8   LDA #$0600
08:A94A  16   8   STA $1A           ; Set horizontal speed $0600.
08:A94C  16   8   LDA #$0553
08:A94F  16   8   STA $1C           ; Set upward speed $0553.
08:A951  16   8   SEP #$20
08:A953   8   8   LDA #$08
08:A955   8   8   STA $1E64
08:A958   8   8   LDA #$08
08:A95A   8   8   STA $1E62
08:A95D   8   8   LDA #$06
08:A95F   8   8   STA $03           ; Select phase six.
08:A961   8   8   LDA #$4A
08:A963   8   8   JMP $C65A         ; Initialize player selector $4A.
```

### 08:A966

Below or at the launch threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:A966  16   8   SEP #$20          ; The branch enters M16 X8.
08:A968   8   8   JSR $C65F         ; Advance the current player script.
08:A96B   8   8   JSR $AA1E         ; Try the periodic class $10 request before moving.
08:A96E   8   8   JMP $A9D9
```

### 08:A971

Switch to phase eight when the vertical speed high byte is negative.

```asm
; Source    M   X   Instruction       Interpretation
08:A971   8   8   LDA $1D
08:A973   8   8   BPL $08:A980      ; Nonnegative velocity reaches only the common script call.
08:A975   8   8   LDA #$08
08:A977   8   8   STA $03           ; Queue phase eight for the next visit.
08:A979   8   8   STZ $64
08:A97B   8   8   LDA #$4D          ; Load $4D before calling $C65F. This wrapper advances the clock. It does not initialize a selector.
08:A97D   8   8   JSR $C65F
08:A980   8   8   JSR $C65F         ; The switch path thus advances the player script twice.
08:A983   8   8   JMP $C61A         ; Apply accelerated movement in either case.
```

### 08:A986

Only landing requests effect class $0A.

```asm
; Source    M   X   Instruction       Interpretation
08:A986   8   8   LDA $2B
08:A988   8   8   BIT #$04          ; Check floor bit $04 in player +$2B.
08:A98A   8   8   BEQ $08:A9B8      ; Without contact branch to movement and script advancement.
08:A98C   8   8   LDA #$0A
08:A98E   8   8   STA $03           ; Change phase before attempting the allocation.
08:A990   8   8   LDA #$78
08:A992   8   8   STA $8B           ; Load the independent player countdown with 120.
08:A994   8   8   LDA #$02
08:A996   8   8   STA $1E62
08:A999   8   8   LDA #$08
08:A99B   8   8   STA $1E64         ; Both control writes precede the allocation, so a full pool cannot cancel them.
```

### 08:A9B8

Continue before landing.

```asm
; Source    M   X   Instruction       Interpretation
08:A9B8   8   8   JSR $C61A         ; Accelerate and move.
08:A9BB   8   8   JSR $C65F         ; Advance the player script.
08:A9BE   8   8   RTS               ; The release countdown also uses this RTS.
```

### 08:A9BF

End the player sequence independently of the effect.

```asm
; Source    M   X   Instruction       Interpretation
08:A9BF   8   8   DEC $8B           ; Count down from 120. This timer belongs to the player.
08:A9C1   8   8   BNE $08:A9BE      ; Nonzero returns immediately.
08:A9C3   8   8   STZ $30
08:A9C5   8   8   STZ $7D
08:A9C7   8   8   STZ $1F4F         ; Clear $1F4F.
08:A9CA   8   8   LDA $1F54         ; Copy the saved generator state back one byte at a time.
08:A9CD   8   8   STA $09D6
08:A9D0   8   8   LDA $1F55
08:A9D3   8   8   STA $09D7
08:A9D6   8   8   JMP $B9B4         ; Reset the player action and phase.
```

### 08:B9B4

Clear player action and phase.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B4   8   8   SEP #$30
08:B9B6   8   8   STZ $55
08:B9B8   8   8   STZ $2F
08:B9BA   8   8   STZ $02           ; Clear +$02.
08:B9BC   8   8   STZ $03           ; Clear +$03. No stage-effect address is consulted.
08:B9BE   8   8   RTS
```

### 08:A9D9

Apply the shared vertical velocity toggle.

```asm
; Source    M   X   Instruction       Interpretation
08:A9D9   8   8   DEC $8B
08:A9DB   8   8   BNE $08:A9ED      ; A nonzero countdown bypasses the sign reversal.
08:A9DD   8   8   LDA #$02
08:A9DF   8   8   STA $8B           ; Reload two.
08:A9E1   8   8   REP #$20
08:A9E3  16   8   LDA $1C
08:A9E5  16   8   EOR #$FFFF
08:A9E8  16   8   INC A
08:A9E9  16   8   STA $1C           ; Store the two-byte negation.
08:A9EB  16   8   SEP #$20
08:A9ED   8   8   JMP $C61F         ; Integrate displacement without acceleration.
```

### 08:A9F0

Check the separate intermittent stage-effect request.

```asm
; Source    M   X   Instruction       Interpretation
08:A9F0   8   8   REP #$20
08:A9F2  16   8   LDA $05
08:A9F4  16   8   CMP #$0F00
08:A9F7  16   8   SEP #$20
08:A9F9   8   8   BCS $08:AA1D      ; Skip at or beyond player X $0F00.
08:A9FB   8   8   DEC $4E
08:A9FD   8   8   BNE $08:AA1D      ; Only a zero result triggers a new request.
08:A9FF   8   8   JSL $08CB42
08:AA03   8   8   AND #$0F
08:AA05   8   8   INC A
08:AA06   8   8   STA $4E           ; Reset to a random value in 1 through 16 before allocating.
08:AA08   8   8   JSL $00DA97       ; Return with X16 on either allocation result.
```

### 08:AA0C

Allocate a different class in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
08:AA0C   8  16   BNE $08:AA1B      ; Pool exhaustion skips this request.
08:AA0E   8  16   INC $0000,X
08:AA11   8  16   LDA #$14
08:AA13   8  16   STA $000A,X       ; Class $14.
08:AA16   8  16   LDA #$03
08:AA18   8  16   STA $000B,X       ; Parameter three.
08:AA1B   8  16   SEP #$10          ; Restore byte indices.
08:AA1D   8   8   RTS
```

### 08:AA1E

Check the periodic class $10 spawn.

```asm
; Source    M   X   Instruction       Interpretation
08:AA1E   8   8   LDA $09CC
08:AA21   8   8   AND #$03
08:AA23   8   8   BNE $08:AA60      ; Only logic counts divisible by four qualify.
08:AA25   8   8   JSL $00DA97       ; Allocate from the shared stage pool.
```

### 08:AA29

Initialize the periodic request.

```asm
; Source    M   X   Instruction       Interpretation
08:AA29   8  16   BNE $08:AA60      ; A full pool returns without writes.
08:AA2B   8  16   INC $0000,X
08:AA2E   8  16   LDA #$10
08:AA30   8  16   STA $000A,X       ; Set class $10 and parameter six.
08:AA33   8  16   LDA #$06
08:AA35   8  16   STA $000B,X
08:AA38   8  16   LDA $69
08:AA3A   8  16   ORA #$20
08:AA3C   8  16   STA $0011,X
08:AA3F   8  16   LDA #$0A
08:AA41   8  16   STA $0002,X       ; The $0A here is a mode in +$02.
08:AA44   8  16   REP #$21
08:AA46  16  16   LDA $1A
08:AA48  16  16   ADC #$FF80
08:AA4B  16  16   STA $001A,X       ; Velocity is player VX minus $0080.
08:AA4E  16  16   LDA $05
08:AA50  16  16   CLC
08:AA51  16  16   ADC #$FFE0
08:AA54  16  16   STA $0005,X       ; Use X minus 32.
08:AA57  16  16   LDA $08
08:AA59  16  16   CLC
08:AA5A  16  16   ADC #$0007
08:AA5D  16  16   STA $0008,X       ; Use Y plus seven.
08:AA60  16  16   SEP #$30          ; Restore byte widths regardless of path.
08:AA62   8   8   RTS
```

### 08:C61A

Accelerated movement wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C61A   8   8   JSL $00D919       ; The underlying call saves and restores status.
08:C61E   8   8   RTS
```

### 08:C61F

Direct movement wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C61F   8   8   JSL $00D9AF       ; Use stored velocities without acceleration.
08:C623   8   8   RTS
```

### 08:C65F

Clock wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C65F   8   8   JSL $08C673       ; The caller value in A is not a selector here.
08:C663   8   8   RTS
```

### 08:954C

Identify the player-side route into the opening action.

```asm
; Source    M   X   Instruction       Interpretation
08:954C   8   8   LDA $1FAD
08:954F   8   8   ORA $1FB4         ; Combine stage and checkpoint.
08:9552   8   8   BNE $08:955B      ; Skip the assignment if either byte is nonzero.
08:9554   8   8   LDA #$5A
08:9556   8   8   STA $02           ; Select action $5A in the player record.
08:9558   8   8   STA $1F4F         ; Copy the same byte to $1F4F for the duration of the action.
```

### 08:A908

Pass the first fixed X threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:A908   8   8   REP #$20
08:A90A  16   8   LDA #$0D40
08:A90D  16   8   CMP $05
08:A90F  16   8   BCS $08:A930      ; At equality with $0D40 the player continues in phase four.
08:A911  16   8   LDA $1E5D
08:A914  16   8   ADC #$0200        ; The fallthrough has carry clear. Add 512 to camera X.
08:A917  16   8   STA $1E6E
08:A91A  16   8   LDA #$0500
08:A91D  16   8   STA $1A           ; Reduce horizontal velocity to $0500.
08:A91F  16   8   SEP #$20
08:A921   8   8   LDA #$08
08:A923   8   8   STA $1E64
08:A926   8   8   LDA #$06
08:A928   8   8   STA $1E62
08:A92B   8   8   LDA #$0C
08:A92D   8   8   STA $03           ; Select phase $0C.
08:A92F   8   8   RTS
```

### 08:A930

Remain in phase four.

```asm
; Source    M   X   Instruction       Interpretation
08:A930  16   8   SEP #$20          ; Restore byte A after the comparison.
08:A932   8   8   JSR $AA1E         ; Attempt the periodic class $10 request before displacement.
08:A935   8   8   JMP $A9D9
```

### 08:AA63

First stage-effect allocation during setup.

```asm
; Source    M   X   Instruction       Interpretation
08:AA63   8   8   JSL $00DA97       ; Try a class $14 slot before the initial player position is established.
```

### 08:AA67

Initialize auxiliary requests and starting movement.

```asm
; Source    M   X   Instruction       Interpretation
08:AA67   8  16   BNE $08:AA8B      ; A full pool skips both requests.
08:AA69   8  16   INC $0000,X
08:AA6C   8  16   LDA #$14
08:AA6E   8  16   STA $000A,X
08:AA71   8  16   LDA $0000
08:AA74   8  16   STA $000B,X       ; First parameter is the zero in scratch $0000.
08:AA77   8  16   JSL $00DA97
08:AA7B   8  16   BNE $08:AA8B      ; If only one slot was free, preserve the first request.
08:AA7D   8  16   INC $0000,X
08:AA80   8  16   LDA #$14
08:AA82   8  16   STA $000A,X
08:AA85   8  16   LDA $0001
08:AA88   8  16   STA $000B,X       ; The second parameter is the one in scratch $0001.
08:AA8B   8  16   SEP #$10          ; Normalize index width before the word arithmetic.
08:AA8D   8   8   REP #$21
08:AA8F  16   8   LDA $1E5D
08:AA92  16   8   ADC #$FFE0
08:AA95  16   8   STA $05           ; Integer X = camera X minus 32.
08:AA97  16   8   LDA $1E60
08:AA9A  16   8   CLC
08:AA9B  16   8   ADC #$0093
08:AA9E  16   8   STA $08           ; Integer Y = camera Y plus 147.
08:AAA0  16   8   LDA #$0100
08:AAA3  16   8   STA $1C           ; Upward speed $0100.
08:AAA5  16   8   LDA #$0040
08:AAA8  16   8   STA $1E           ; Vertical acceleration $40 and horizontal zero.
08:AAAA  16   8   SEP #$20
08:AAAC   8   8   LDA #$02
08:AAAE   8   8   STA $8B           ; Seed the toggle countdown with two.
08:AAB0   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `XSharp.Enemies.X2/X2IntroBikeSignal.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/CannonDriverBikeSignalTests.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `docs/parity/native-code/x2/x2-life-cycle.md`

## Open questions

- The timing calculation uses only durations and the sign of the control field from selector zero. Twenty-five nonnegative records starting at $2F:C7D1 total 130 calls. The last advance loads the first negative control at $2F:C81C and still reaches submission. Its duration is not consumed. The next eligible visit clears the record. Visibility gates, restricted updates and bulk resets can affect what appears or how much elapsed time passes.
- Test landing with one available slot and with all forty busy. A failed attempt advances the player to phase $0A and selector $49 without retrying class $0A. Pre-dispatch class $14 and periodic class $10 share the pool. The zero-parameter path of this effect has no confirmed creator in this review.
- The player comparisons pass $0D40 and $0EA0 only on strictly greater X. X2IntroBikeSignal and its tests use inclusive thresholds for a separate bike signal. The distinct bike path at $2A:F643 already accepts equality at $0D40. Its thresholds should not be applied to the player phase comparisons. X2ActorDispatcher uses the 40-slot effect abstraction. The reviewed bike and opening tests do not establish execution of this delayed effect.
- The XSharp and HunterBaseStudio USA runtime catalogs matched byte for byte. The two projects provide context for the camera and stage fields. This review covers static control and timing only. Actual player and effect visit order, a canonical effect name and live presentation remain unverified.
