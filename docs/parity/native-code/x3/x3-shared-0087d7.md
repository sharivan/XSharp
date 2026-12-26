# X3 — Shared VRAM initialization during checkpoint and task changes

X3 USA revision 00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. With byte registers and DBR $06, the X selector chooses a VRAM word address, independent of stage and checkpoint numbers. The routine gates NMI and HDMA, forces blank, writes 256 words, zeros the display shadow and enables NMI. Live display state and the shadow differ on return. Of 32 direct JSR sites in the first physical LoROM bank, 28 form fourteen ordered $00 then $01 pairs. Three use a single literal and the direct-page wrapper inherits X. No shown caller tests a returned status. A checkpoint reader should keep these side effects separate from record selection.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Absolute table, DBR $06 | $817C | 2 | Two high-address bytes at stride one. Literal selectors zero and one read $10 and $00, respectively. With low byte zero these produce VRAM word bases $1000 and $0000. | `00:803B`, `00:87EA`, `00:87ED` |
| Worker direct page | +$02 | 1 | Destructive copy of the outer counter, separate from its saved stack byte. Two low bits per Y pass are consumed. After four shifts it is zero for all 16 iterations. | `00:87F3`, `00:87F9`, `00:8801`, `00:87D1` |
| Native stack | S+1 after PHA | 1 | The saved counter runs from zero through fifteen. The push and pull both occur in M8, with the intervening word store bracketed by REP and SEP. | `00:87F2`, `00:8809`, `00:8811`, `00:8816`, `00:8817`, `00:8818` |
| Low WRAM | $00B4 | 1 | Display-control shadow. Forced blank is ORed into the old value on entry. The exit clears the entire shadow without changing live $2100 again. The common NMI path can apply it later. | `04:DA59`, `04:DA61`, `00:881C`, `08:832B` |
| Low WRAM | $00C3 | 1 | Interrupt-control shadow read twice. Entry uses only bit 0. Exit forces bit 7 on and otherwise preserves the re-read byte. Neither helper changes this shadow. | `04:DA74`, `04:DA6B` |
| Low WRAM | $00C4 | 1 | HDMA channel mask. The stage 00 caller clears it separately. The worker disables hardware channels only. A later admitted common NMI pass reloads the hardware mask. | `00:88F4`, `00:88F6`, `08:8314`, `08:8316` |
| I/O | $4200 | 1 | NMITIMEN. Bit 7 enables NMI and bit 0 enables automatic controller reading. The worker does not restore the exact previous hardware value. | `04:DA79`, `04:DA70` |
| I/O | $420C | 1 | HDMAEN receives zero before display blanking. Re-enabling NMI does not restore this register. | `00:87DB`, `00:8839`, `08:8316` |
| I/O | $4210 | 1 | NMI latch read once unconditionally and once more if the first read had bit 7 set. | `04:DA51`, `04:DA56` |
| I/O | $2100 | 1 | Immediate display-control write has forced blank set. Two later NMI paths use either the current shadow or a literal $0F. | `04:DA5E`, `08:832D`, `08:834C` |
| I/O | $2115 | 1 | VRAM increment control is set to $80 and left there. | `00:87E4` |
| I/O | $2116 | 2 | VRAM word address set in separate low and high byte stores. With no intervening changes the final address is the selected base plus $0100 words. | `00:87E7`, `00:87ED`, `00:880B` |
| I/O | $2118 | 2 | The word store spans both VRAM ports. Eight writes for each of two passes at 16 counter values produce 256 words per call. | `00:8807`, `00:880B`, `00:880F`, `00:8814`, `00:881A` |
| Low WRAM | $1FB5 | 1 | Checkpoint byte rewritten conditionally by the death handler, before passing constant X selectors. No checkpoint byte is read by the shared worker. | `00:9D36`, `00:9D3D`, `00:9D40`, `00:9D45` |
| WRAM bank $7F | $BE00 | 6 | Player snapshot in the rematch sequence after the paired calls and before clearing the live work area. Source bytes are $09FF, $0A0B, $0A66, $0A67, $0A8F and $0A96. | `00:9F44`, `00:9F4B`, `00:9F52`, `00:9F59`, `00:9F60`, `00:9F67`, `00:9F6E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:87EB` | `7C 81` | `06` | `06:817C` | `00:87EA` | The two-byte absolute operand names a byte table in inherited DBR $06. Index X is unscaled. |
| `00:87D8` | `74 DA 04` | encoded | `04:DA74` | `00:87D7` | Write shadow $C3 bit 0 alone to $4200, suppressing its NMI and timer enable bits. |
| `00:87DF` | `51 DA 04` | encoded | `04:DA51` | `00:87DE` | Acknowledge the NMI latch, force blank, and update the shadow. |
| `00:8820` | `6B DA 04` | encoded | `04:DA6B` | `00:881F` | Re-enable NMI using shadow $C3 with bit 7 forced on. HDMA remains disabled by this service. |
| `00:87D3` | `D7 87` | `00` | `00:87D7` | `00:87D2` | Forward X without a bound check. Byte entry widths are required here too. |
| `00:80BF` | `FB 80` | `00` | `00:80FB` | `00:80BE` | Continue in PBR $00 with DBR $06. |
| `00:86F6` | `03 87` | `00` | `00:8703` | `00:86F5` | Run the common record reset. |
| `00:86FD` | `62 81` | `00` | `00:8162` | `00:86FC` | Enter the scheduler save path. |
| `00:88FB` | `D7 87` | `00` | `00:87D7` | `00:88FA` | Initialize the word range $1000 through $10FF. |
| `00:8900` | `D7 87` | `00` | `00:87D7` | `00:88FF` | Initialize $0000 through $00FF. |
| `00:8903` | `C5 85` | `00` | `00:85C5` | `00:8902` | Begin common display setup. |
| `00:8906` | `41 88` | `00` | `00:8841` | `00:8905` | Clear work records separately. |
| `00:8909` | `24 88` | `00` | `00:8824` | `00:8908` | Reset channel records and $420C. |
| `00:890C` | `F5 86` | `00` | `00:86F5` | `00:890B` | Complete setup via the scheduler tail. |
| `00:9F2B` | `41 86` | `00` | `00:8641` | `00:9F2A` | Invoke transition setup. |
| `00:9F30` | `79 85` | `00` | `00:8579` | `00:9F2F` | Run the control service with $F1. |
| `00:9F35` | `C0 81` | `00` | `00:81C0` | `00:9F34` | Pass $20 to the next setup helper. |
| `00:9F3A` | `D7 87` | `00` | `00:87D7` | `00:9F39` | X zero initializes at word $1000. |
| `00:9F3F` | `D7 87` | `00` | `00:87D7` | `00:9F3E` | X one initializes at word zero. |
| `00:9F6C` | `C5 85` | `00` | `00:85C5` | `00:9F6B` | Reinitialize display state. |
| `00:9F6F` | `41 88` | `00` | `00:8841` | `00:9F6E` | Clear records after saving the player fields. |
| `00:9F72` | `24 88` | `00` | `00:8824` | `00:9F71` | Reset channel records. |
| `00:9F77` | `7A B4` | `00` | `00:B47A` | `00:9F76` | Process the list with Y=$20. |
| `00:9F7A` | `F5 86` | `00` | `00:86F5` | `00:9F79` | Finish common setup. |
| `00:9F7D` | `62 81` | `00` | `00:8162` | `00:9F7C` | Yield through the scheduler. |
| `00:9AF6` | `A6 26 7E` | encoded | `7E:26A6` | `00:9AF5` | Long call to a WRAM service before the pair. |
| `00:9B03` | `D7 87` | `00` | `00:87D7` | `00:9B02` | X zero selects the high-address pass. |
| `00:9B08` | `D7 87` | `00` | `00:87D7` | `00:9B07` | X one selects the low-address pass. |
| `00:9B0D` | `7A B4` | `00` | `00:B47A` | `00:9B0C` | Read the list for offset $20. |
| `00:9B10` | `F5 86` | `00` | `00:86F5` | `00:9B0F` | Run the common setup tail. |
| `00:9B13` | `62 81` | `00` | `00:8162` | `00:9B12` | Yield through the scheduler. |
| `00:9D43` | `D7 87` | `00` | `00:87D7` | `00:9D42` | Start at $1000 even if the checkpoint was changed. |
| `00:9D48` | `D7 87` | `00` | `00:87D7` | `00:9D47` | Then initialize $0000. |
| `00:9D4B` | `C5 85` | `00` | `00:85C5` | `00:9D4A` | Prepare the display. |
| `00:9D4E` | `41 88` | `00` | `00:8841` | `00:9D4D` | Clear the work area. |
| `00:9D51` | `24 88` | `00` | `00:8824` | `00:9D50` | Reset channel records. |
| `00:9D54` | `F5 86` | `00` | `00:86F5` | `00:9D53` | Finish via the scheduler tail. |
| `00:A198` | `4A 80 01` | encoded | `01:804A` | `00:A197` | Initial indexed service, with X=$10 and Y=0. |
| `00:A19E` | `5B 80 01` | encoded | `01:805B` | `00:A19D` | Run the second indexed service. |
| `00:A1A2` | `62 81` | `00` | `00:8162` | `00:A1A1` | Yield before the display passes. |
| `00:A1A7` | `D7 87` | `00` | `00:87D7` | `00:A1A6` | Run selector zero. |
| `00:A1AC` | `D7 87` | `00` | `00:87D7` | `00:A1AB` | Run selector one with no intermediate branch on carry. |
| `00:A1AF` | `C5 85` | `00` | `00:85C5` | `00:A1AE` | Reinitialize display state. |
| `00:A1B2` | `41 88` | `00` | `00:8841` | `00:A1B1` | Clear work records. |
| `00:A1B5` | `24 88` | `00` | `00:8824` | `00:A1B4` | Reset channel records. |
| `00:A1B8` | `F5 86` | `00` | `00:86F5` | `00:A1B7` | Run shared completion. |
| `00:A278` | `0C BD` | `00` | `00:BD0C` | `00:A277` | Expand the stage layout first. |
| `00:A27D` | `D7 87` | `00` | `00:87D7` | `00:A27C` | Only words $1000 through $10FF are addressed by this pass. |
| `00:A280` | `62 81` | `00` | `00:8162` | `00:A27F` | Yield immediately, without loading selector one. |
| `00:A283` | `52 E5` | `00` | `00:E552` | `00:A282` | Resume at the stage-load service. |
| `00:A286` | `19 B8` | `00` | `00:B819` | `00:A285` | First follow-up helper. |
| `00:A289` | `22 B8` | `00` | `00:B822` | `00:A288` | Second follow-up helper. |
| `00:A28C` | `62 81` | `00` | `00:8162` | `00:A28B` | Yield again. |
| `00:9A93` | `D7 87` | `00` | `00:87D7` | `00:9A92` | Selector zero initializes the first range. |
| `00:9A98` | `D7 87` | `00` | `00:87D7` | `00:9A97` | Selector one initializes the second. |
| `00:9A9B` | `C5 85` | `00` | `00:85C5` | `00:9A9A` | Continue with the display reset. |
| `00:9A9E` | `41 88` | `00` | `00:8841` | `00:9A9D` | Reset work records. |
| `00:9AA1` | `24 88` | `00` | `00:8824` | `00:9AA0` | Reset the channel records. |
| `00:9AA4` | `F5 86` | `00` | `00:86F5` | `00:9AA3` | Finish setup before a later isolated pass. |
| `00:9AB2` | `D7 87` | `00` | `00:87D7` | `00:9AB1` | Initialize words $0000 through $00FF again. |
| `00:9AB7` | `7A B4` | `00` | `00:B47A` | `00:9AB6` | Process the offset-$20 list. |
| `00:9ABA` | `62 81` | `00` | `00:8162` | `00:9AB9` | Yield before inspecting the stage. |
| `00:A2F5` | `D7 87` | `00` | `00:87D7` | `00:A2F4` | Initialize the range at word $1000 only. |
| `00:A2F8` | `62 81` | `00` | `00:8162` | `00:A2F7` | Tail-call the scheduler with no result test. |
| `00:81F3` | `D7 87` | `00` | `00:87D7` | `00:81F2` | Initialize at word $1000. |
| `00:81F8` | `D7 87` | `00` | `00:87D7` | `00:81F7` | Initialize at word $0000. |
| `00:81FF` | `F5 86` | `00` | `00:86F5` | `00:81FE` | Finish the common setup. |
| `00:8202` | `62 81` | `00` | `00:8162` | `00:8201` | Yield. |
| `00:8272` | `D7 87` | `00` | `00:87D7` | `00:8271` | Start at word $1000. |
| `00:8277` | `D7 87` | `00` | `00:87D7` | `00:8276` | Start at word zero. |
| `00:827A` | `F5 86` | `00` | `00:86F5` | `00:8279` | Run common completion. |
| `00:827F` | `91 86` | `00` | `00:8691` | `00:827E` | Pass the newly loaded value five to the next helper. |
| `00:8C04` | `D7 87` | `00` | `00:87D7` | `00:8C03` | First pass with X zero. |
| `00:8C09` | `D7 87` | `00` | `00:87D7` | `00:8C08` | Second pass with X one. |
| `00:8C0C` | `90 85` | `00` | `00:8590` | `00:8C0B` | Prepare display registers. |
| `00:8C0F` | `C5 85` | `00` | `00:85C5` | `00:8C0E` | Continue display initialization. |
| `00:8C12` | `41 88` | `00` | `00:8841` | `00:8C11` | Clear work records. |
| `00:8C15` | `24 88` | `00` | `00:8824` | `00:8C14` | Reset the channel records. |
| `00:8C18` | `F5 86` | `00` | `00:86F5` | `00:8C17` | Tail-call common completion. |
| `00:8C3D` | `D7 87` | `00` | `00:87D7` | `00:8C3C` | First pass at $1000. |
| `00:8C42` | `D7 87` | `00` | `00:87D7` | `00:8C41` | Second pass at $0000. |
| `00:8C47` | `7A B4` | `00` | `00:B47A` | `00:8C46` | Supply Y=$20 to the list service. |
| `00:8C4A` | `F5 86` | `00` | `00:86F5` | `00:8C49` | Run setup completion. |
| `00:8C4D` | `62 81` | `00` | `00:8162` | `00:8C4C` | Return control to the task scheduler. |
| `00:8E38` | `D7 87` | `00` | `00:87D7` | `00:8E37` | First pass, X zero. |
| `00:8E3D` | `D7 87` | `00` | `00:87D7` | `00:8E3C` | Second pass, X one. |
| `00:8E40` | `90 85` | `00` | `00:8590` | `00:8E3F` | Set display registers. |
| `00:8E43` | `C5 85` | `00` | `00:85C5` | `00:8E42` | Continue display initialization. |
| `00:8E46` | `41 88` | `00` | `00:8841` | `00:8E45` | Clear work records. |
| `00:8E49` | `24 88` | `00` | `00:8824` | `00:8E48` | Reset channel records. |
| `00:8E4C` | `F5 86` | `00` | `00:86F5` | `00:8E4B` | Call common completion. |
| `00:9001` | `D7 87` | `00` | `00:87D7` | `00:9000` | Selector zero in PBR $00. |
| `00:9006` | `D7 87` | `00` | `00:87D7` | `00:9005` | Selector one in the same bank. |
| `00:9009` | `C5 85` | `00` | `00:85C5` | `00:9008` | Initialize the display. |
| `00:900C` | `41 88` | `00` | `00:8841` | `00:900B` | Clear the work area. |
| `00:900F` | `24 88` | `00` | `00:8824` | `00:900E` | Clear channel records. |
| `00:9012` | `F5 86` | `00` | `00:86F5` | `00:9011` | Finish shared setup. |
| `00:99E6` | `D7 87` | `00` | `00:87D7` | `00:99E5` | X zero selects word $1000. |
| `00:99EB` | `D7 87` | `00` | `00:87D7` | `00:99EA` | X one selects word $0000. |
| `00:99EE` | `C5 85` | `00` | `00:85C5` | `00:99ED` | Set display state. |
| `00:99F1` | `41 88` | `00` | `00:8841` | `00:99F0` | Clear work records. |
| `00:99F4` | `24 88` | `00` | `00:8824` | `00:99F3` | Clear channel records. |
| `00:99F7` | `F5 86` | `00` | `00:86F5` | `00:99F6` | Finish via a tail jump. |
| `00:A52E` | `D7 87` | `00` | `00:87D7` | `00:A52D` | Run the selector-zero pass. |
| `00:A533` | `D7 87` | `00` | `00:87D7` | `00:A532` | Run the selector-one pass. |
| `00:A536` | `C5 85` | `00` | `00:85C5` | `00:A535` | Continue with display initialization. |
| `00:A539` | `41 88` | `00` | `00:8841` | `00:A538` | Reset work records. |
| `00:A53C` | `24 88` | `00` | `00:8824` | `00:A53B` | Reset channel records. |
| `00:A53F` | `F5 86` | `00` | `00:86F5` | `00:A53E` | Call common completion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:87D7

Enter in M8/X8. Keep X intact until the one-byte high-address lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:87D7   8   8   JSL $04DA74       ; Write shadow $C3 bit 0 alone to $4200, suppressing its NMI and timer enable bits.
00:87DB   8   8   STZ $420C         ; Disable all HDMA channels in hardware without clearing the software mask here.
00:87DE   8   8   JSL $04DA51       ; Acknowledge the NMI latch, force blank, and update the shadow.
00:87E2   8   8   LDA #$80
00:87E4   8   8   STA $2115         ; $80 selects increment by one word after the high-port write.
00:87E7   8   8   STZ $2116         ; Begin with low address byte zero.
00:87EA   8   8   LDA $817C,X       ; DBR $06 selects $10 for X=0 and $00 for X=1. The program-bank byte at $00:817C is a different instruction.
00:87ED   8   8   STA $2117         ; Set the high byte of the VRAM word address.
00:87F0   8   8   LDA #$00          ; Start the outer counter at zero.
00:87F2   8   8   PHA               ; Save one byte for recovery after the two Y passes.
00:87F3   8   8   STA $02           ; The direct-page copy is shifted destructively.
00:87F5   8   8   LDY #$02          ; Two eight-word runs per outer iteration.
00:87F7   8   8   LDA #$00
00:87F9   8   8   LSR $02           ; Pop the low bit into carry.
00:87FB   8   8   BCC $00:87FE      ; Carry clear keeps zero. A set bit decrements zero to $FF.
00:87FD   8   8   DEC A
00:87FE   8   8   XBA               ; Park the first byte in the hidden accumulator byte.
00:87FF   8   8   LDA #$00
00:8801   8   8   LSR $02           ; Consume the next bit in the same way.
00:8803   8   8   BCC $00:8806
00:8805   8   8   DEC A
00:8806   8   8   XBA               ; Return the first result to the low byte and move the second to the high byte.
00:8807   8   8   LDX #$07          ; Reload seven for an inclusive countdown to zero. The input X is no longer live.
00:8809   8   8   REP #$20          ; Widen only A for the paired port write.
```

### 00:880B

Repeat one 16-bit port write eight times, with 8-bit X.

```asm
; Source    M   X   Instruction       Interpretation
00:880B  16   8   STA $2118         ; The low and high bytes go to $2118 and $2119 in that order.
00:880E  16   8   DEX
00:880F  16   8   BPL $00:880B      ; X=7 through zero each write once. Underflow leaves $FF and exits.
00:8811  16   8   SEP #$20          ; Narrow A before retrieving the saved counter.
```

### 00:8813

Complete the two-pass inner loop and advance the saved outer counter.

```asm
; Source    M   X   Instruction       Interpretation
00:8813   8   8   DEY
00:8814   8   8   BNE $00:87F7      ; Y=1 repeats with the two remaining bits. Y=0 reaches PLA.
00:8816   8   8   PLA               ; Recover the original byte, balancing the PHA at $87F2.
00:8817   8   8   INC A
00:8818   8   8   CMP #$10          ; The terminal value $10 sets carry. Later instructions leave it set.
00:881A   8   8   BCC $00:87F2      ; Unsigned counter below 16 repeats. The total is 16 * 2 * 8 word writes.
00:881C   8   8   STZ $00B4         ; Clear the shadow only. The routine does not send zero directly to $2100.
00:881F   8   8   JSL $04DA6B       ; Re-enable NMI using shadow $C3 with bit 7 forced on. HDMA remains disabled by this service.
00:8823   8   8   RTS               ; Return M8/X8 with X=$FF, Y=0 and A low equal to $C3 OR $80. D and DBR are unchanged.
```

### 04:DA74

Temporarily mask NMITIMEN without changing its software copy.

```asm
; Source    M   X   Instruction       Interpretation
04:DA74   8   8   LDA $00C3         ; Read the absolute shadow rather than direct page.
04:DA77   8   8   AND #$01          ; Retain only the automatic controller-read enable bit.
04:DA79   8   8   STA $4200         ; Write $4200. X and Y are untouched.
04:DA7C   8   8   RTL               ; Long return in byte mode.
```

### 04:DA51

Acknowledge the pending latch and set forced blank in the live register and its shadow.

```asm
; Source    M   X   Instruction       Interpretation
04:DA51   8   8   LDA $4210         ; Read RDNMI, which acknowledges the latch.
04:DA54   8   8   BPL $04:DA59      ; When the returned sign bit is clear, skip the second read.
04:DA56   8   8   LDA $4210         ; One conditional reread, with no polling loop.
04:DA59   8   8   LDA $00B4
04:DA5C   8   8   ORA #$80          ; Set forced blank, retaining the existing low bits.
04:DA5E   8   8   STA $2100         ; Write display control immediately.
04:DA61   8   8   STA $00B4         ; Mirror the same value in WRAM before returning.
04:DA64   8   8   RTL
```

### 04:DA6B

Re-enable the NMI bit, irrespective of its previous value in the shadow.

```asm
; Source    M   X   Instruction       Interpretation
04:DA6B   8   8   LDA $00C3         ; Re-read the unchanged interrupt-control shadow.
04:DA6E   8   8   ORA #$80          ; Set bit 7 unconditionally.
04:DA70   8   8   STA $4200         ; Write NMITIMEN only. This leaves $420C for another path.
04:DA73   8   8   RTL               ; Carry still reflects the outer loop comparison.
```

### 00:87CD

Long-return wrapper explicitly supplies D zero and forwards X.

```asm
; Source    M   X   Instruction       Interpretation
00:87CD   8   8   PHD               ; Save the original direct page.
00:87CE   8   8   PEA $0000         ; Push a zero word independently of M.
00:87D1   8   8   PLD               ; Replace D so that temporary +$02 maps to $0002.
00:87D2   8   8   JSR $87D7         ; Forward X without a bound check. Byte entry widths are required here too.
00:87D5   8   8   PLD               ; Restore the caller direct page, changing N and Z.
00:87D6   8   8   RTL               ; The worker uses RTS, while this wrapper uses RTL.
```

### 00:8036

Boot initializes the data bank used by the absolute lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow both register classes.
00:8038   8   8   LDA #$06          ; The literal is the data bank number.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install $06. This does not change PBR.
```

### 00:80BE

Bank-zero scheduler entry from the reset path.

```asm
; Source    M   X   Instruction       Interpretation
00:80BE   8   8   JMP $80FB         ; Continue in PBR $00 with DBR $06.
```

### 00:8178

The program-bank mirror at the same low address belongs to scheduler stack handling.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0
00:817A  16   8   STA $30,X
00:817C  16   8   TSC               ; TSC at $00:817C demonstrates why the worker must resolve $817C,X using the data bank.
00:817D  16   8   STA $34,X         ; Store the saved stack pointer as a word.
00:817F  16   8   SEP #$30          ; Reestablish both byte widths for dispatch.
00:8181   8   8   BRA $00:811B
```

### 08:8314

Consumer in the common NMI path, copied from ROM $08:8314 to WRAM $7E:2314.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; Read the software channel mask on the admitted common update.
08:8316  7E:2316   8   8   STA $420C         ; This later path can re-enable HDMA after $87DB.
08:8319  7E:2319   8   8   BEQ $08:832B      ; A zero mask skips the extra copy and reaches the display shadow.
```

### 08:832B

Common NMI path at runtime $7E:232B, also reached when normal transfers are skipped.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4           ; Read the current shadow through D zero. It can have changed since the worker returned.
08:832D  7E:232D   8   8   STA $2100         ; Transfer that value to live INIDISP here.
08:8330  7E:2330   8   8   BRA $08:8334      ; Relative branch within the relocated block reaches $7E:2334.
```

### 08:8345

Alternate display path at runtime $7E:2345 uses a literal brightness.

Executed from `7E:2345` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200         ; Set the alternate interrupt mask.
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100         ; This path sends $0F to $2100 independently of $B4.
```

### 00:813C

Start a task in the same program bank through its descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Remember which $10-byte descriptor is active.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Install the saved task stack.
00:8148   8   8   JMP ($0032,X)     ; The descriptor word at $0032+X supplies a short target in PBR $00.
```

### 00:8162

After selected calls the task saves registers and yields to the dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Preserve the current X, even if the initialization loop left it at $FF.
00:8163   8   8   PHY
00:8164   8   8   PHP
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102        ; Store a waiting state and count as one word in the shared tail.
00:816C  16   8   BRA $00:8178      ; Join $8178 with M16/X8.
```

### 00:86F5

A common caller continuation schedules further work.

```asm
; Source    M   X   Instruction       Interpretation
00:86F5   8   8   JSR $8703         ; Run the common record reset.
00:86F8   8   8   LDA #$07
00:86FA   8   8   TSB $A3           ; Set the three low bits of +$A3.
00:86FC   8   8   JMP $8162         ; Enter the scheduler save path.
```

### 00:8824

Independent cleanup in the common continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:8824   8   8   STZ $08D1         ; Start clearing eight entries, each seven bytes apart.
00:8827   8   8   STZ $08D8
00:882A   8   8   STZ $08DF
00:882D   8   8   STZ $08E6
00:8830   8   8   STZ $08ED
00:8833   8   8   STZ $08F4
00:8836   8   8   STZ $08FB         ; Final byte at $0902 minus seven.
00:8839   8   8   STZ $420C         ; Disable HDMA again. The mask in WRAM is a separate field.
00:883C   8   8   RTS
```

### 00:8841

Identify the separate work-area reset reached by many callers.

```asm
; Source    M   X   Instruction       Interpretation
00:8841   8   8   PHB               ; Preserve the data bank.
00:8842   8   8   PHP
00:8843   8   8   SEP #$30
00:8845   8   8   LDA #$00
00:8847   8   8   PHA
00:8848   8   8   PLB               ; Switch the data bank temporarily to $00.
00:8849   8   8   REP #$30
00:884B  16  16   LDX #$09D8        ; Begin at $09D8.
00:884E  16  16   LDY #$0ACF        ; Write $0ACF words in total.
00:8851  16  16   STZ $0000,X       ; Clear a word and advance two bytes.
00:8854  16  16   INX
00:8855  16  16   INX
00:8856  16  16   DEY
00:8857  16  16   BNE $00:8851      ; Loop on the remaining word count.
00:8859  16  16   PLP               ; Restore caller widths before returning.
```

### 00:885A

Restore the caller data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:885A   8   8   PLB               ; The temporary DBR zero does not persist across this helper.
00:885B   8   8   RTS
```

### 00:88E9

Stage 00 initialization explicitly clears the HDMA mask before both passes.

```asm
; Source    M   X   Instruction       Interpretation
00:88E9   8   8   LDA #$02
00:88EB   8   8   STA $39           ; Advance the task state.
00:88ED   8   8   LDA #$3C
00:88EF   8   8   STA $D6           ; Set a separate 60-tick timer.
00:88F1   8   8   STZ $09D1
00:88F4   8   8   STZ $C4           ; Reset the software HDMA mask.
00:88F6   8   8   STZ $C4           ; Clear the same byte a second time.
00:88F8   8   8   LDX #$00
00:88FA   8   8   JSR $87D7         ; Initialize the word range $1000 through $10FF.
00:88FD   8   8   LDX #$01          ; Reload X because the worker returns $FF.
00:88FF   8   8   JSR $87D7         ; Initialize $0000 through $00FF.
00:8902   8   8   JSR $85C5         ; Begin common display setup.
00:8905   8   8   JSR $8841         ; Clear work records separately.
00:8908   8   8   JSR $8824         ; Reset channel records and $420C.
00:890B   8   8   JMP $86F5         ; Complete setup via the scheduler tail.
```

### 00:9F26

Doppler III rematch setup runs both passes before preserving six player bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:9F26   8   8   LDA #$02
00:9F28   8   8   STA $D3           ; Advance the transition subphase to two.
00:9F2A   8   8   JSR $8641         ; Invoke transition setup.
00:9F2D   8   8   LDA #$F1
00:9F2F   8   8   JSR $8579         ; Run the control service with $F1.
00:9F32   8   8   LDA #$20
00:9F34   8   8   JSR $81C0         ; Pass $20 to the next setup helper.
00:9F37   8   8   LDX #$00
00:9F39   8   8   JSR $87D7         ; X zero initializes at word $1000.
00:9F3C   8   8   LDX #$01
00:9F3E   8   8   JSR $87D7         ; X one initializes at word zero.
00:9F41   8   8   LDA $09FF         ; Replace the returned A with the player HP byte.
00:9F44   8   8   STA $7FBE00       ; Save the first byte at $7F:BE00.
00:9F48   8   8   LDA $0A0B
00:9F4B   8   8   STA $7FBE01       ; The weapon selector is saved independently of the two passes.
00:9F4F   8   8   LDA $0A66
00:9F52   8   8   STA $7FBE02
00:9F56   8   8   LDA $0A67
00:9F59   8   8   STA $7FBE03
00:9F5D   8   8   LDA $0A8F
00:9F60   8   8   STA $7FBE04
00:9F64   8   8   LDA $0A96
00:9F67   8   8   STA $7FBE05       ; Final snapshot byte precedes work-area clearing.
00:9F6B   8   8   JSR $85C5         ; Reinitialize display state.
00:9F6E   8   8   JSR $8841         ; Clear records after saving the player fields.
00:9F71   8   8   JSR $8824         ; Reset channel records.
00:9F74   8   8   LDY #$20
00:9F76   8   8   JSR $B47A         ; Process the list with Y=$20.
00:9F79   8   8   JSR $86F5         ; Finish common setup.
00:9F7C   8   8   JSR $8162         ; Yield through the scheduler.
```

### 00:9AED

Doppler II initialization calls the worker only on the initial subphase.

```asm
; Source    M   X   Instruction       Interpretation
00:9AED   8   8   LDX $D3
00:9AEF   8   8   BNE $00:9B5C      ; A nonzero step skips these calls.
00:9AF1   8   8   LDA #$02
00:9AF3   8   8   LDX #$00
00:9AF5   8   8   JSL $7E26A6       ; Long call to a WRAM service before the pair.
00:9AF9   8   8   LDA #$01
00:9AFB   8   8   STA $7F4C
00:9AFE   8   8   INC $D3           ; Advance the step.
00:9B00   8   8   LDX #$00
00:9B02   8   8   JSR $87D7         ; X zero selects the high-address pass.
00:9B05   8   8   LDX #$01
00:9B07   8   8   JSR $87D7         ; X one selects the low-address pass.
00:9B0A   8   8   LDY #$20          ; Supply a fresh Y, independent of the worker return.
00:9B0C   8   8   JSR $B47A         ; Read the list for offset $20.
00:9B0F   8   8   JSR $86F5         ; Run the common setup tail.
00:9B12   8   8   JSR $8162         ; Yield through the scheduler.
```

### 00:9D2F

The death transition decides any stage $0C checkpoint rewrite before the shared pair.

```asm
; Source    M   X   Instruction       Interpretation
00:9D2F   8   8   LDA $1FAE
00:9D32   8   8   CMP #$0C
00:9D34   8   8   BNE $00:9D40      ; Other stages skip the rewrite and still run both passes.
00:9D36   8   8   LDA $1FB5
00:9D39   8   8   BEQ $00:9D40      ; A zero checkpoint also bypasses the write.
00:9D3B   8   8   LDA #$01
00:9D3D   8   8   STA $1FB5         ; Nonzero checkpoint on stage $0C becomes one.
00:9D40   8   8   LDX #$00
00:9D42   8   8   JSR $87D7         ; Start at $1000 even if the checkpoint was changed.
00:9D45   8   8   LDX #$01
00:9D47   8   8   JSR $87D7         ; Then initialize $0000.
00:9D4A   8   8   JSR $85C5         ; Prepare the display.
00:9D4D   8   8   JSR $8841         ; Clear the work area.
00:9D50   8   8   JSR $8824         ; Reset channel records.
00:9D53   8   8   JMP $86F5         ; Finish via the scheduler tail.
```

### 00:A193

A second life-cycle path yields before entering the same ordered pair.

```asm
; Source    M   X   Instruction       Interpretation
00:A193   8   8   LDX #$10
00:A195   8   8   LDY #$00
00:A197   8   8   JSL $01804A       ; Initial indexed service, with X=$10 and Y=0.
00:A19B   8   8   LDY #$12
00:A19D   8   8   JSL $01805B       ; Run the second indexed service.
00:A1A1   8   8   JSR $8162         ; Yield before the display passes.
00:A1A4   8   8   LDX #$00
00:A1A6   8   8   JSR $87D7         ; Run selector zero.
00:A1A9   8   8   LDX #$01
00:A1AB   8   8   JSR $87D7         ; Run selector one with no intermediate branch on carry.
00:A1AE   8   8   JSR $85C5         ; Reinitialize display state.
00:A1B1   8   8   JSR $8841         ; Clear work records.
00:A1B4   8   8   JSR $8824         ; Reset channel records.
00:A1B7   8   8   JSR $86F5         ; Run shared completion.
```

### 00:A277

The checkpoint loader uses only selector zero in this sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A277   8   8   JSR $BD0C         ; Expand the stage layout first.
00:A27A   8   8   LDX #$00
00:A27C   8   8   JSR $87D7         ; Only words $1000 through $10FF are addressed by this pass.
00:A27F   8   8   JSR $8162         ; Yield immediately, without loading selector one.
00:A282   8   8   JSR $E552         ; Resume at the stage-load service.
00:A285   8   8   JSR $B819         ; First follow-up helper.
00:A288   8   8   JSR $B822         ; Second follow-up helper.
00:A28B   8   8   JSR $8162         ; Yield again.
```

### 00:9A90

The stage transition runs a pair before the common reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9A90   8   8   LDX #$00
00:9A92   8   8   JSR $87D7         ; Selector zero initializes the first range.
00:9A95   8   8   LDX #$01
00:9A97   8   8   JSR $87D7         ; Selector one initializes the second.
00:9A9A   8   8   JSR $85C5         ; Continue with the display reset.
00:9A9D   8   8   JSR $8841         ; Reset work records.
00:9AA0   8   8   JSR $8824         ; Reset the channel records.
00:9AA3   8   8   JSR $86F5         ; Finish setup before a later isolated pass.
```

### 00:9AAF

A subsequent stage-transition call selects only the second range.

```asm
; Source    M   X   Instruction       Interpretation
00:9AAF   8   8   LDX #$01          ; X one is loaded explicitly.
00:9AB1   8   8   JSR $87D7         ; Initialize words $0000 through $00FF again.
00:9AB4   8   8   LDY #$20
00:9AB6   8   8   JSR $B47A         ; Process the offset-$20 list.
00:9AB9   8   8   JSR $8162         ; Yield before inspecting the stage.
00:9ABC   8   8   LDA $1FAE         ; Read stage independently of the display selector.
00:9ABF   8   8   CMP #$0E
```

### 00:A2F2

One further independent selector-zero call ends in the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:A2F2   8   8   LDX #$00
00:A2F4   8   8   JSR $87D7         ; Initialize the range at word $1000 only.
00:A2F7   8   8   JMP $8162         ; Tail-call the scheduler with no result test.
```

### 00:81F0

An early paired caller replaces the main-screen enable after the passes.

```asm
; Source    M   X   Instruction       Interpretation
00:81F0   8   8   LDX #$00
00:81F2   8   8   JSR $87D7         ; Initialize at word $1000.
00:81F5   8   8   LDX #$01
00:81F7   8   8   JSR $87D7         ; Initialize at word $0000.
00:81FA   8   8   LDA #$17
00:81FC   8   8   STA $C1           ; Store $17 to the main-screen shadow.
00:81FE   8   8   JSR $86F5         ; Finish the common setup.
00:8201   8   8   JSR $8162         ; Yield.
```

### 00:826F

A second early transition uses both selectors before a literal control value.

```asm
; Source    M   X   Instruction       Interpretation
00:826F   8   8   LDX #$00
00:8271   8   8   JSR $87D7         ; Start at word $1000.
00:8274   8   8   LDX #$01
00:8276   8   8   JSR $87D7         ; Start at word zero.
00:8279   8   8   JSR $86F5         ; Run common completion.
00:827C   8   8   LDA #$05
00:827E   8   8   JSR $8691         ; Pass the newly loaded value five to the next helper.
```

### 00:8C01

Both ranges are initialized before the display registers and work area.

```asm
; Source    M   X   Instruction       Interpretation
00:8C01   8   8   LDX #$00
00:8C03   8   8   JSR $87D7         ; First pass with X zero.
00:8C06   8   8   LDX #$01
00:8C08   8   8   JSR $87D7         ; Second pass with X one.
00:8C0B   8   8   JSR $8590         ; Prepare display registers.
00:8C0E   8   8   JSR $85C5         ; Continue display initialization.
00:8C11   8   8   JSR $8841         ; Clear work records.
00:8C14   8   8   JSR $8824         ; Reset the channel records.
00:8C17   8   8   JMP $86F5         ; Tail-call common completion.
```

### 00:8C3A

A second nearby pair continues via the offset-$20 list.

```asm
; Source    M   X   Instruction       Interpretation
00:8C3A   8   8   LDX #$00
00:8C3C   8   8   JSR $87D7         ; First pass at $1000.
00:8C3F   8   8   LDX #$01
00:8C41   8   8   JSR $87D7         ; Second pass at $0000.
00:8C44   8   8   LDY #$20
00:8C46   8   8   JSR $B47A         ; Supply Y=$20 to the list service.
00:8C49   8   8   JSR $86F5         ; Run setup completion.
00:8C4C   8   8   JSR $8162         ; Return control to the task scheduler.
```

### 00:8E35

The register setup sequence also follows the pair in this task.

```asm
; Source    M   X   Instruction       Interpretation
00:8E35   8   8   LDX #$00
00:8E37   8   8   JSR $87D7         ; First pass, X zero.
00:8E3A   8   8   LDX #$01
00:8E3C   8   8   JSR $87D7         ; Second pass, X one.
00:8E3F   8   8   JSR $8590         ; Set display registers.
00:8E42   8   8   JSR $85C5         ; Continue display initialization.
00:8E45   8   8   JSR $8841         ; Clear work records.
00:8E48   8   8   JSR $8824         ; Reset channel records.
00:8E4B   8   8   JSR $86F5         ; Call common completion.
```

### 00:8FFE

The pair crosses the $9000 boundary with no bank switch.

```asm
; Source    M   X   Instruction       Interpretation
00:8FFE   8   8   LDX #$00
00:9000   8   8   JSR $87D7         ; Selector zero in PBR $00.
00:9003   8   8   LDX #$01
00:9005   8   8   JSR $87D7         ; Selector one in the same bank.
00:9008   8   8   JSR $85C5         ; Initialize the display.
00:900B   8   8   JSR $8841         ; Clear the work area.
00:900E   8   8   JSR $8824         ; Clear channel records.
00:9011   8   8   JSR $86F5         ; Finish shared setup.
```

### 00:99E3

The paired calls also precede a tail transfer through $86F5.

```asm
; Source    M   X   Instruction       Interpretation
00:99E3   8   8   LDX #$00
00:99E5   8   8   JSR $87D7         ; X zero selects word $1000.
00:99E8   8   8   LDX #$01
00:99EA   8   8   JSR $87D7         ; X one selects word $0000.
00:99ED   8   8   JSR $85C5         ; Set display state.
00:99F0   8   8   JSR $8841         ; Clear work records.
00:99F3   8   8   JSR $8824         ; Clear channel records.
00:99F6   8   8   JMP $86F5         ; Finish via a tail jump.
```

### 00:A52B

The last physical pair in this bank shares the regular completion chain.

```asm
; Source    M   X   Instruction       Interpretation
00:A52B   8   8   LDX #$00
00:A52D   8   8   JSR $87D7         ; Run the selector-zero pass.
00:A530   8   8   LDX #$01
00:A532   8   8   JSR $87D7         ; Run the selector-one pass.
00:A535   8   8   JSR $85C5         ; Continue with display initialization.
00:A538   8   8   JSR $8841         ; Reset work records.
00:A53B   8   8   JSR $8824         ; Reset channel records.
00:A53E   8   8   JSR $86F5         ; Call common completion.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-12.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-14.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-stage-route.md`

## Open questions

- Static review only. The display writes and later shadow consumption do not establish how many blank intervals occur or when another routine changes the shadow. No display content was extracted.
- The $06 data bank is established at startup and assumed at these calls. The reset and scheduler use bank $00. Its $80 LoROM mirror has identical bytes and is counted only once. Dynamic execution of every caller and all intervening bank changes remain unverified.
- No direct long caller of $00:87CD or its $80 mirror appeared in the image. The wrapper may have an indirect caller. The worker never bounds X, so the two literal selectors shown here are not a general validation rule.
