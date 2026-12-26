# X3 — Stage 04 drain release between two NMI publications

$39:B876 (headerless file offset $1CB876). The direct TM store at $39:B826 can occur after the previous NMI has already published the water masks. The release clears descriptor $08D1 without immediately changing $C4 or writing $420C. A subsequent ordinary transfer rebuilds the HDMA mask. Even the path that bypasses the transfer still writes TM and TS. The three player branches produce 31, 26 or 21 instruction visits from $39:B861 through the direct TM store, inclusive. Those counts do not determine the beam position.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller D=$1D18 | +$04 | 2 | Moving edge word. The control starts at $05FD and reaches the last table build. The next visit increments to $05FF and does not rebuild. | `39:B863`, `39:B86A`, `39:B86F` |
| Controller D=$1D18 | +$03 | 1 | Descriptor offset zero. Status bit six controls whether this byte is used at release. | `39:B84F`, `39:B853`, `39:B855` |
| Low WRAM | $09DA | 1 | Only the current low byte selects the wait branch. It remains unchanged during this helper. | `04:D1EF`, `04:D1F2` |
| Low WRAM | $0A7D | 1 | Bit four selects the short alternative for action $1E. The ordinary branch clears bits seven and five while retaining the rest. | `04:D1F7`, `04:D1FA`, `04:D205`, `04:D20D` |
| Low WRAM | $0A7B | 1 | The ordinary branch queues $80. The other two preserve the pending action. | `04:D200` |
| Low WRAM | $0A84 | 1 | The alternate wait branch sets bit six instead of issuing the ordinary release. | `04:D213` |
| Low WRAM | $1F25 | 3 | Controller release clears all three bytes on every tested branch. The branch changes timing independently of this shared result. | `39:B87A`, `39:B87D`, `39:B880` |
| Low WRAM | $00C1 | 2 | Main and sub masks $17/$13 on the final active transfer, then $13/$00. Both mirrors also have a direct gameplay writer. | `08:8334`, `08:8339`, `39:B823`, `39:B829` |
| Low WRAM | $00C9 | 2 | Color operand control $02 and math $7F at the preceding NMI. Each clears after its own direct PPU store. | `39:B835`, `39:B838`, `39:B83B`, `39:B83E` |
| Low WRAM | $08D1 | 1 | Descriptor enable. Set for the previous NMI, zero on gameplay release. This differs from the already rolled mask. | `08:815E`, `39:B855` |
| Low WRAM | $00C4 | 1 | Last reconstructed channel mask. $80 can survive both release and a held update. The next fresh ordinary rebuild writes zero. | `08:8158`, `08:818B`, `08:819A`, `08:8314` |
| Low WRAM | $09CE | 1 | Together with $09D0, inhibits ordinary transfers and the secondary queue. Both conditions are tested before writing $FF here. | `08:8303`, `08:8306`, `08:8027`, `08:8034` |
| Low WRAM | $09D1 | 1 | Display displacement. The override at $09D5 forces four. The drain timing control uses displacement zero. | `08:82E2`, `08:82EC`, `08:82EF` |
| Low WRAM | $1F6A | 2 | OAM source selector word. Both send 544 bytes even with different pointer setup paths. | `08:8061`, `08:8066`, `08:8073` |
| Low WRAM | $00A1 | 2 | Full and partial palette requests respectively. A full transfer consumes both flags. Different transfer sizes can execute the same number of instructions. | `08:8079`, `08:8098`, `08:809A`, `08:80B9` |
| Low WRAM | $09D3 | 2 | Write and read offsets of the command ring. The damage control changes the write offset from zero to two. Only acknowledgement lets the reader consume the entry. | `08:840B`, `08:840E` |
| Projectile slot D=$1318 | +$0E | 1 | Submitted status $81 in the injected overlap. The restricted sweep resubmits the shot without testing player contact. | `00:DC8E`, `00:DC92` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:B872` | `9F B8` | `39` | `39:B89F` | `39:B871` | Rebuild one visit before release. |
| `39:B877` | `EF D1 04` | encoded | `04:D1EF` | `39:B876` | Conditional player action helper. |
| `39:B848` | `4F B8` | `39` | `39:B84F` | `39:B847` | Descriptor and physical-water cleanup. |
| `39:B84B` | `17 D9 02` | encoded | `02:D917` | `39:B84A` | Rearm and retire. |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | Copied selector at $7E:22E0. |
| `08:8030` | `09 24` | `7E` | `7E:2409` | `08:802F` | Secondary queue, empty in the isolated runs. |
| `08:803B` | `DC 25` | `7E` | `7E:25DC` | `08:803A` | Auto-joy poll and input edges. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Timer setup and ordinary test. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Skip initial timer programming. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Separate display path. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Initial transfers and channel mask. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Fills and queues before publication. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Conditional additional VRAM request. |
| `00:DC93` | `36 D6 02` | encoded | `02:D636` | `00:DC92` | Display eligibility for a suspended projectile. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:B861

Use the last active #49 record from the room sequence, then control the final iteration. D=$1D18, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
39:B861   8   8   REP #$20
39:B863  16   8   INC $04           ; Increment the word at slot +4.
39:B865  16   8   LDA $04
39:B867  16   8   STA $000E         ; Copy this word into absolute scratch. The unaligned slot D still matters for the direct-page instructions.
39:B86A  16   8   CMP #$05FF        ; $05FE is the last value that builds a table. $05FF reaches release.
39:B86D  16   8   SEP #$20
39:B86F   8   8   BCS $39:B876      ; Carry survives SEP.
39:B871   8   8   JSR $B89F         ; Control at $05FE. Rebuild with no writes to the six release ports.
39:B874   8   8   BRA $39:B84E
```

### 39:B876

The duration of the player helper is conditional. Every tested return clears the three locks.

```asm
; Source    M   X   Instruction       Interpretation
39:B876   8   8   JSL $04D1EF       ; The JSL and RTL belong to the measured release interval.
39:B87A   8   8   STZ $1F25         ; First unconditional store after the player helper.
39:B87D   8   8   STZ $1F26
39:B880   8   8   STZ $1F27
39:B883   8   8   BRA $39:B81C      ; Join the shared window release at $39:B81C.
```

### 04:D1EF

The active player action is a byte. The substate at $09DB does not participate.

```asm
; Source    M   X   Instruction       Interpretation
04:D1EF   8   8   LDA $09DA
04:D1F2   8   8   CMP #$1E          ; A currently active wait action $1E proceeds. A pending request alone is insufficient.
04:D1F4   8   8   BEQ $04:D1F7
04:D1F6   8   8   RTL               ; Four helper instructions in the $1C control. No player fields change here.
```

### 04:D1F7

Usual room exit. Fourteen helper instructions when action $1E is current and bit four is clear.

```asm
; Source    M   X   Instruction       Interpretation
04:D1F7   8   8   LDA $0A7D
04:D1FA   8   8   BIT #$10          ; BIT immediate sets Z from bit four. A stays intact.
04:D1FC   8   8   BNE $04:D211      ; Take the shorter alternate branch if that bit is set.
04:D1FE   8   8   LDA #$80
04:D200   8   8   STA $0A7B         ; Queue the next action without rewriting $09DA.
04:D203   8   8   LDA #$80
04:D205   8   8   TRB $0A7D         ; Remove bit seven and preserve the unrelated bits.
04:D208   8   8   STZ $0A46         ; Clear the control byte.
04:D20B   8   8   LDA #$20
04:D20D   8   8   TRB $0A7D         ; Also remove bit five. With $A3 in the control, the result is $03.
04:D210   8   8   RTL
```

### 04:D211

Alternate exit. Nine helper instructions counting the shared prefix.

```asm
; Source    M   X   Instruction       Interpretation
04:D211   8   8   LDA #$40
04:D213   8   8   TSB $0A84         ; Set bit six in $0A84. Preserve $0A7B, $0A7D and $0A46.
04:D216   8   8   RTL
```

### 39:B81C

Observe the direct PPU writes through DBR $06. No further conditional branches precede these writes.

```asm
; Source    M   X   Instruction       Interpretation
39:B81C   8   8   LDA #$80
39:B81E   8   8   TRB $1F3F         ; Clear bit seven of the common claim.
39:B821   8   8   LDA #$13
39:B823   8   8   STA $00C1         ; Replace the TM shadow one instruction before the actual port write.
39:B826   8   8   STA $212C         ; First measured PPU write, $06:212C=$13. BG3 is no longer selected on main.
39:B829   8   8   STZ $00C2
39:B82C   8   8   STZ $212D         ; $06:212D=0 two instructions later.
39:B82F   8   8   STZ $2124         ; Clear W34SEL.
39:B832   8   8   STZ $00C6
39:B835   8   8   STZ $2130         ; Clear CGWSEL.
39:B838   8   8   STZ $00C9
39:B83B   8   8   STZ $2131         ; Clear CGADSUB five instructions after the TS store.
39:B83E   8   8   STZ $00CA
39:B841   8   8   STZ $212E         ; Clear TMW before invoking the descriptor helper.
39:B844   8   8   STZ $1FA9
39:B847   8   8   JSR $B84F         ; Only now remove the descriptor and physical-water bit.
39:B84A   8   8   JML $02D917       ; Rearm the marker and free the event slot.
```

### 39:B84F

Event status $41 selects the descriptor-clear path.

```asm
; Source    M   X   Instruction       Interpretation
39:B84F   8   8   BIT $00           ; BIT direct reads status bit six into V.
39:B851   8   8   BVC $39:B858
39:B853   8   8   LDX $03           ; Offset zero in this case.
39:B855   8   8   STZ $08D1,X       ; Clear $08D1. Neither the already computed $C4 byte nor the HDMAEN register is touched.
39:B858   8   8   STZ $1F60
39:B85B   8   8   LDA #$01
39:B85D   8   8   TRB $1F53         ; Remove bit zero in $1F53. The physical query is now disabled.
39:B860   8   8   RTS
```

### 08:8014

Measure the NMI copied to $7E:2000. The entry prologue already set D=0 and DBR=$06 and selected byte registers.

Executed from `7E:2014` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8014  7E:2014   8   8   INC $09CF         ; Increment the interrupt counter once.
08:8017  7E:2017   8   8   LDA $4210         ; The test supplies $82 at RDNMI.
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100         ; Force blank before testing the pending state.
08:8024  7E:2024   8   8   JSR $22E0         ; Near call in WRAM to the display selector.
08:8027  7E:2027   8   8   LDA $09CE
08:802A  7E:202A   8   8   ORA $09D0
08:802D  7E:202D   8   8   BNE $08:8032      ; An inhibited transfer also skips this secondary service.
08:802F  7E:202F   8   8   JSR $2409         ; Empty request queue in the timing controls.
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; Set $09CE to $FF even if the previous pass was inhibited.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear $09D0.
08:803A  7E:203A   8   8   JSR $25DC         ; Auto-joy is ready immediately in this test. Busy polling would add work.
```

### 08:82E0

Index the copied three-word table. The override also skips the restoration of $4200 here.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; $09D5 nonzero preserves X=4.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise load $09D1 without multiplying it.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Test displacements zero, two and four.
```

### 08:82F8

Ordinary NMI. Hold or publish the pending scene.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209         ; Displacement zero sets the two timer low bytes. Displacement two skips this setup.
08:8303  7E:2303   8   8   LDA $09CE
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; If either byte is nonzero skip transfers, color control, descriptor rebuild, mask write and table copy.
08:830B  7E:230B   8   8   JSR $2043         ; OAM, pending CGRAM, mirror publication and the seven descriptor tests.
08:830E  7E:230E   8   8   JSR $219D         ; Optional fills and VRAM queues. Ordering is observable even with no simulated hardware time.
08:8311  7E:2311   8   8   JSR $2388         ; Additional $0900 bytes if the $1F67 flag is set.
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; A selected #49 sets only channel seven. A fresh sweep after release emits zero here.
08:8319  7E:2319   8   8   BEQ $08:832B
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Exactly 80 byte visits when any channel is selected. MVN leaves DBR zero on this path.
08:8329  7E:2329  16  16   SEP #$30
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100         ; Even a held update writes brightness.
08:8330  7E:2330   8   8   BRA $08:8334      ; Both ordinary routes go on to issue TM and TS.
```

### 08:8332

Alternate ordinary displacement.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; One branch replaces the four-instruction timer setup.
```

### 08:8334

The two unconditional screen masks on the ordinary routes.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Last active publication gives TM=$17. A later inhibited NMI can already give $13.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; The corresponding TS values are $13 and zero.
08:833E  7E:233E   8   8   RTS
```

### 08:833F

Displacement four is a distinct display path. Do not treat it as one more held update.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Rebuild descriptors and issue the regular initial requests.
08:8342  7E:2342   8   8   JSR $219D
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200         ; Replace the interrupt control value.
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100
08:834F  7E:234F   8   8   LDA #$04
08:8351  7E:2351   8   8   STA $212C         ; TM=$04. This path omits the ordinary $7E:2316 publication and $7E:233B TS store.
08:8354  7E:2354   8   8   LDA #$80
08:8356  7E:2356   8   8   STA $09D2
```

### 08:8056

OAM and the two optional palette loads. X and Y are word registers here.

Executed from `7E:2056` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8056  7E:2056   8  16   LDY #$0220        ; $0220 bytes irrespective of how many actors supplied visible parts.
08:8059  7E:2059   8  16   STY $4305
08:805C  7E:205C   8  16   LDY #$6000
08:805F  7E:205F   8  16   LDA #$00
08:8061  7E:2061   8  16   LDX $1F6A         ; Word test. Even a nonzero $1F6B selects $7F:C040.
08:8064  7E:2064   8  16   BEQ $08:806B
08:8066  7E:2066   8  16   LDY #$C040
08:8069  7E:2069   8  16   LDA #$7F
08:806B  7E:206B   8  16   STY $4302
08:806E  7E:206E   8  16   STA $4304
08:8071  7E:2071   8  16   LDA #$01
08:8073  7E:2073   8  16   STA $420B         ; Issue the OAM transfer.
08:8076  7E:2076   8  16   STZ $4304
08:8079  7E:2079   8  16   LDA $A1           ; A nonzero full request wins if both palette flags are pending.
08:807B  7E:207B   8  16   BEQ $08:809A
08:807D  7E:207D   8  16   STZ $2121
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301
08:8085  7E:2085   8  16   LDY #$0300
08:8088  7E:2088   8  16   STY $4302
08:808B  7E:208B   8  16   LDY #$0200
08:808E  7E:208E   8  16   STY $4305
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B         ; $0200 bytes from $00:0300.
08:8096  7E:2096   8  16   STZ $A1
08:8098  7E:2098   8  16   STZ $A2           ; Also consume the partial request.
08:809A  7E:209A   8  16   LDA $A2
08:809C  7E:209C   8  16   BEQ $08:80BB
08:809E  7E:209E   8  16   LDA #$90
08:80A0  7E:20A0   8  16   STA $2121
08:80A3  7E:20A3   8  16   LDA #$22
08:80A5  7E:20A5   8  16   STA $4301
08:80A8  7E:20A8   8  16   LDY #$0420
08:80AB  7E:20AB   8  16   STY $4302
08:80AE  7E:20AE   8  16   LDY #$0060
08:80B1  7E:20B1   8  16   STY $4305
08:80B4  7E:20B4   8  16   LDA #$01
08:80B6  7E:20B6   8  16   STA $420B         ; $0060 bytes from $00:0420. The two single-request variants have the same instruction count.
08:80B9  7E:20B9   8  16   STZ $A2
08:80BB  7E:20BB   8  16   STZ $420C         ; Write zero to HDMAEN before rebuilding the descriptor mask.
```

### 08:8156

Rebuild the HDMA mask only on the enabled path.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156   8  16   SEP #$30
08:8158  7E:2158   8   8   STZ $C4           ; The old $C4 value is discarded at this point.
08:815A  7E:215A   8   8   LDX #$00
08:815C  7E:215C   8   8   LDY #$70
08:815E  7E:215E   8   8   LDA $08D1,X       ; Read descriptor offset zero first. The release changed only that leading byte.
08:8161  7E:2161   8   8   BNE $08:8166
08:8163  7E:2163   8   8   CLC
08:8164  7E:2164   8   8   BRA $08:818B      ; Contribute a zero bit when inactive.
```

### 08:818A

Finish the per-descriptor roll and align the mask.

Executed from `7E:218A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:818A  7E:218A   8   8   SEC               ; An enabled descriptor contributes one.
08:818B  7E:218B   8   8   ROL $C4           ; Roll in the carry from the current descriptor.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Seven descriptors, in descending hardware-channel order.
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Leave channel zero clear. $80 before release, zero on the first fresh rebuild afterwards.
08:819C  7E:219C   8   8   RTS
```

### 00:DC7B

The held projectile branch starts at the first shot slot and only updates high-bit actors.

```asm
; Source    M   X   Instruction       Interpretation
00:DC7B   8   8   REP #$20
00:DC7D  16   8   LDA #$1318
00:DC80  16   8   TCD
00:DC81  16   8   SEP #$30
00:DC83   8   8   LDA $00
00:DC85   8   8   BEQ $00:DC96      ; Skip an empty slot.
00:DC87   8   8   BPL $00:DC8E      ; Status one is positive. In the controlled overlap this skips movement and contact.
00:DC89   8   8   JSR $DCB3         ; A negative actor would still update.
00:DC8C   8   8   BRA $00:DC96
```

### 00:DC8E

The already submitted shot follows this path with +$0E=$81.

```asm
; Source    M   X   Instruction       Interpretation
00:DC8E   8   8   LDA $0E
00:DC90   8   8   BPL $00:DC96      ; A nonnegative visibility byte bypasses this extra submission.
00:DC92   8   8   JSL $02D636       ; Submit the held shot at X=4632 without calling the player response.
```

### 08:8409

At NMI an additional command can change CPU work independently of the DMA requests.

Executed from `7E:2409` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8409  7E:2409   8   8   SEP #$30
08:840B  7E:240B   8   8   LDX $09D4
08:840E  7E:240E   8   8   CPX $09D3         ; Equal read and write offsets skip all command processing.
08:8411  7E:2411   8   8   BEQ $08:844D
08:8413  7E:2413   8   8   LDA $2142         ; Read only a status value from the port in this controlled case.
08:8416  7E:2416   8   8   CMP $7EFFFE
08:841A  7E:241A   8   8   BNE $08:844D      ; Keep the request pending on mismatch.
08:841C  7E:241C   8   8   INC A
08:841D  7E:241D   8   8   STA $7EFFFE       ; A match advances the handshake. The empty, pending and consumed cases have different lengths.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-39b89f.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-code/x3/x3-service-7e2388.md`
- `docs/parity/native-code/x3/x3-shared-0085c5.md`
- `tools/parity/test_x3_water_math.py`
- `docs/parity/native-hdma-tables/README.md`
- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp/Engine/X3Water.cs`

## Open questions

- Regression. tools/parity/test_x3_drain_timing.py loads and configures the real stage $04 marker #49, then supplies the late door state from test_x3_water_math.py. It executes the final pre-release build at camera (4608,1280) and player (4635 + 24/256,1455). NMI begins at $7E:2000 and stops before RTI at $7E:2042, checking the register and stack restores. The control uses empty queues, immediately ready auto-joy, Right, $09D1=0 and $09D5=0. No emulator dump is needed.
- The pre-release control takes 396 instruction visits, including 80 byte visits of MVN. An OAM upload requests 544 bytes. Repeating with $A1 or $A2 alone gives 407 visits each but 1056 or 640 requested bytes respectively. A nonzero $1F6B changes the OAM source to $7F:C040 and raises the base count to 398. A deliberately loaded case with all six fill bits, two $0500 entries, one $0600 entry and $1F67 nonzero reaches 549 visits and eleven launches. This stress case does not assert a naturally occurring combination.
- After direct release the test forces a second NMI without first clearing the previous $09CE. That control reaches 85 instruction visits with no DMA. It still emits $212C/$212D=$13/$00. Granting a fresh NMI by clearing $09CE gives 300 visits, one OAM launch and no table copy. $09D0 alone also inhibits the ordinary transfer.
- Timing limits. The player action $1E with bit four clear is the room path. The other player branches are controls with injected flags. The 31, 26 and 21 counts end on the same immediate TM write. TS follows two straight-line absolute stores later, and the final math operator clears five more stores after TS. Counts exclude hardware DMA, horizontal refresh, HDMA, bus timing, auto-joy delay and any work between interrupt return and reaching this actor. They cannot determine a universal last wet line.
- XSharp. ReadBossDoorMaps returns 255 for the exact stage $04 item $11/$0A. BossDoor.OnEndClosing restores speed and runs a frame hold before ReleasePlayer. X3Water.Surface describes a separate physical threshold. Neither the hold count nor that height specifies when the direct PPU writes occur. Compare player release, descriptor lifetime, and the last visible pixels independently.
- Contact and queue controls. Test a previously submitted projectile $0E/$02 at (4632,1455) with a ten-HP player. The held sweep at $00:DC7B does not move this positive slot. As a separate control clear the hold, take $00:DC59 and compare Y=1500 against Y=1455. The latter reaches $04:CD6A and changes raw HP to $86, queues a player response and advances the command write offset. Run NMI immediately after this controlled sweep. It takes 396 instruction visits without contact, 399 with contact and a mismatched acknowledgement, or 412 on a match. All three request 544 bytes. This does not place such a shot in the actual released room or predict later player and palette processing.
- A separate queue-size control supplies the full palette flag plus three uploads of 512, 512 and 32 bytes with synthetic WRAM sources. The result is 474 instruction visits and 2112 requested bytes including OAM and CGRAM. No collision is required to submit those queues.
