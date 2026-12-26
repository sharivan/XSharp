# X3 — Ride Armor station beam, live green samples and deployment timing

$03:DB75 (headerless file offset $01DB75). Byte A, byte indexes, DBR=$06 and D on the station at the six verified calls. $03:DB75 replaces the low three bits of the green shadow with the current $09CC sample. The table at $03:D73C orders offsets $1A, $1C and $1E as $DA6A, $DA30 and $DA7B. The last two appear in opposite order in address space. The 120-visit wait leads to a second 30-visit wait before vehicle creation. The following 60 seed drives 61 inward moves, each resampling color. This extends the admission and restore reviews through all eight confirmed deployment states, the shared setup at $03:DB11 and the inclusive row writer at $03:DB86.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Station at D | +$02 | 1 | Substate offsets $10 through $1E followed by $0E for contact separation. | `03:D737`, `03:D9AA`, `03:D9BD`, `03:D9F1`, `03:DA07`, `03:DA28`, `03:DA70`, `03:DA36`, `03:DA8D` |
| Station at D | +$34 | 1 | Selected zero-based vehicle row, used for request and creation. | `03:DA0F`, `03:DA45` |
| Station at D | +$35 | 1 | Shared countdown. Incoming zero admits a last expansion. Both waits test after decrement. Contraction tests sign before decrement. | `03:D9C1`, `03:D9EB`, `03:DA24`, `03:DA6A`, `03:DA74`, `03:DA30`, `03:DA3A`, `03:DA7B`, `03:DA98` |
| Station at D | +$36 | 2 | Top and bottom row bytes. | `03:D9A4`, `03:D9A6`, `03:D9C3`, `03:DB88`, `03:DB92` |
| Station at D | +$38 | 2 | Packed left and right bytes. Crossing does not end the state. | `03:D996`, `03:D9F5`, `03:D9F7`, `03:DA9A`, `03:DA9C`, `03:DB99` |
| Low WRAM | $09CC | 1 | Counter sampled on every expansion, both transition visits, every wait and every contraction. | `00:D970`, `03:DB7A` |
| Low WRAM | $00CC | 1 | Green fixed-color shadow. Normal beam setup gives a range of 24 through 31. | `03:DB34`, `03:DB77`, `03:DB7F`, `03:DB82`, `08:811F` |
| Low WRAM | $0CC8 | 1 | Status cleared before loading and incremented on expiration of the second wait. | `03:DA02`, `03:DA3C` |
| Low WRAM | $0D13 | 1 | Model number written on activation. | `03:DA47` |
| Low WRAM | $08D1 | 1 | HDMA channel seven live byte. | `03:D980`, `03:DA84` |
| Bank $7F | $B800 | 512 | Up to 256 rows with two horizontal boundary bytes per row. | `03:D9D6`, `03:D9DE`, `03:DBA1` |
| Bank $7F | $CD90 | 2 | Temporary first-row offset for the inclusive downward loop. | `03:DB8E`, `03:DBA6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA8D` | `F2 FB` | `00` | `00:FBF2` | `00:DD24` | Station ID $2F. |
| `03:D74C` | `79 D9` | `03` | `03:D979` | `03:D739` | $10 configure. |
| `03:D74E` | `B5 D9` | `03` | `03:D9B5` | `03:D739` | $12 raise. |
| `03:D750` | `EB D9` | `03` | `03:D9EB` | `03:D739` | $14 expand. |
| `03:D752` | `02 DA` | `03` | `03:DA02` | `03:D739` | $16 clear vehicle. |
| `03:D754` | `0F DA` | `03` | `03:DA0F` | `03:D739` | $18 request. |
| `03:D756` | `6A DA` | `03` | `03:DA6A` | `03:D739` | $1A wait 120. |
| `03:D758` | `30 DA` | `03` | `03:DA30` | `03:D739` | $1C wait 30 and activate. |
| `03:D75A` | `7B DA` | `03` | `03:DA7B` | `03:D739` | $1E contract through zero then restore. |
| `03:D9FD` | `75 DB` | `03` | `03:DB75` | `03:D9FC` | Sample the current green phase. |
| `03:DA0A` | `75 DB` | `03` | `03:DB75` | `03:DA09` | Sample the current green phase. |
| `03:DA2B` | `75 DB` | `03` | `03:DB75` | `03:DA2A` | Sample the current green phase. |
| `03:DA77` | `75 DB` | `03` | `03:DB75` | `03:DA76` | Sample the current green phase. |
| `03:DA66` | `75 DB` | `03` | `03:DB75` | `03:DA65` | Sample the current green phase. |
| `03:DAA2` | `75 DB` | `03` | `03:DB75` | `03:DAA1` | Sample the current green phase. |
| `00:D9D1` | `E2 DC` | `00` | `00:DCE2` | `00:D9D0` | Restricted actor update. |
| `00:DCF1` | `1A DD` | `00` | `00:DD1A` | `00:DCF0` | Actor dispatch. |
| `00:FBF3` | `B3 D6 03` | encoded | `03:D6B3` | `00:FBF2` | Station entry. |
| `03:D97A` | `7F 8C 04` | encoded | `04:8C7F` | `03:D979` | Full save. |
| `03:D97E` | `11 DB` | `03` | `03:DB11` | `03:D97D` | Beam setup. |
| `03:D9AF` | `2B 80 01` | encoded | `01:802B` | `03:D9AE` | Deployment command. |
| `03:D9FA` | `86 DB` | `03` | `03:DB86` | `03:D9F9` | Expand rows. |
| `03:DA1E` | `FF B4 00` | encoded | `00:B4FF` | `03:DA1D` | Resource request. |
| `03:DA88` | `D4 8C 04` | encoded | `04:8CD4` | `03:DA87` | Restore snapshot. |
| `03:DA90` | `69 D1 04` | encoded | `04:D169` | `03:DA8F` | Release. |
| `03:DA94` | `A8 DA` | `03` | `03:DAA8` | `03:DA93` | Restore camera bound. |
| `03:DA9F` | `86 DB` | `03` | `03:DB86` | `03:DA9E` | Contract rows. |
| `03:DAA5` | `11 D6 02` | encoded | `02:D611` | `03:DAA4` | Shared submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:DB75

One fresh sample per call.

```asm
; Source    M   X   Instruction       Interpretation
03:DB75   8   8   LDA #$07
03:DB77   8   8   TRB $00CC         ; Clear only bits zero through two in the green shadow. The transient Z test is unused.
03:DB7A   8   8   LDA $09CC         ; Read the logic counter independently on every invocation.
03:DB7D   8   8   AND #$07
03:DB7F   8   8   ORA $00CC         ; Combine the sample with the five retained bits. Setup supplies $18.
03:DB82   8   8   STA $00CC         ; Store the combined byte. This routine does not write a PPU port.
03:DB85   8   8   RTS               ; A low and N/Z reflect the result. B, X, Y, D, DBR, C and V survive.
```

### 03:D737

Use the existing station selector.

```asm
; Source    M   X   Instruction       Interpretation
03:D737   8   8   LDX $02           ; Substate is a byte displacement.
03:D739   8   8   JMP ($D73C,X)     ; The admitted route starts here at offset $10 after the earlier selector closes.
```

### 03:D979

Offset $10. Set up the beam.

```asm
; Source    M   X   Instruction       Interpretation
03:D979   8   8   JSL $048C7F       ; Take a fresh window snapshot before configuring the beam.
03:D97D   8   8   JSR $DB11         ; Install fixed colors and enable window clipping.
03:D980   8   8   INC $08D1         ; Increment the live byte for HDMA channel seven.
03:D983   8   8   REP #$20
03:D985  16   8   LDA $05
03:D987  16   8   SEC
03:D988  16   8   SBC $1E5D         ; Station X in screen coordinates.
03:D98B  16   8   INC A
03:D98C  16   8   XBA               ; For an interior screen X place X plus one in the right byte.
03:D98D  16   8   STA $0000
03:D990  16   8   XBA
03:D991  16   8   DEC A
03:D992  16   8   DEC A
03:D993  16   8   ORA $0000         ; Combine X minus one with the staged right byte. This is a full-word OR, with no edge clamp.
03:D996  16   8   STA $38
03:D998  16   8   LDA $08
03:D99A  16   8   SEC
03:D99B  16   8   SBC $1E60
03:D99E  16   8   SEC
03:D99F  16   8   SBC #$0008        ; Subtract eight from the camera-relative station Y.
03:D9A2  16   8   SEP #$20
03:D9A4   8   8   STA $36           ; The two vertical edges start at the low byte of this result.
03:D9A6   8   8   STA $37
03:D9A8   8   8   INC $02
03:D9AA   8   8   INC $02           ; Select offset $12.
03:D9AC   8   8   LDA #$4D
03:D9AE   8   8   JSL $01802B       ; Send the deployment command after preparing the window.
03:D9B2   8   8   JMP $DAA4
```

### 03:D9B5

Offset $12. Test before extending upward.

```asm
; Source    M   X   Instruction       Interpretation
03:D9B5   8   8   LDA $36
03:D9B7   8   8   AND #$FE          ; Zero or one ends this phase.
03:D9B9   8   8   BNE $03:D9C7
03:D9BB   8   8   INC $02
03:D9BD   8   8   INC $02
03:D9BF   8   8   LDA #$1D
03:D9C1   8   8   STA $35           ; Load 29, allowing 30 horizontal expansions including the zero visit.
03:D9C3   8   8   STZ $36           ; The following row copies will include row zero.
03:D9C5   8   8   BRA $03:D9E8
```

### 03:D9C7

Two more rows of the narrow beam.

```asm
; Source    M   X   Instruction       Interpretation
03:D9C7   8   8   REP #$30
03:D9C9  16  16   LDA $36
03:D9CB  16  16   AND #$00FF
03:D9CE  16  16   ASL A             ; Two bytes per boundary pair.
03:D9CF  16  16   TAX
03:D9D0  16  16   DEX
03:D9D1  16  16   DEX
03:D9D2  16  16   BMI $03:D9E2
03:D9D4  16  16   LDA $38
03:D9D6  16  16   STA $7FB800,X     ; Write the row just above the current top.
03:D9DA  16  16   DEX
03:D9DB  16  16   DEX
03:D9DC  16  16   BMI $03:D9E2
03:D9DE  16  16   STA $7FB800,X     ; Then write the preceding row.
03:D9E2  16  16   SEP #$30
03:D9E4   8   8   DEC $36
03:D9E6   8   8   DEC $36           ; Move the top up two rows. Leave the green shadow at its initial value.
03:D9E8   8   8   JMP $DAA4
```

### 03:D9EB

Offset $14. Expand the two edges.

```asm
; Source    M   X   Instruction       Interpretation
03:D9EB   8   8   LDA $35
03:D9ED   8   8   BNE $03:D9F3      ; A nonzero countdown keeps the substate.
03:D9EF   8   8   INC $02
03:D9F1   8   8   INC $02           ; Advance on incoming zero without skipping this expansion.
03:D9F3   8   8   DEC $35           ; The last decrement wraps to $FF.
03:D9F5   8   8   DEC $38
03:D9F7   8   8   INC $39
03:D9F9   8   8   JSR $DB86         ; Rewrite all inclusive rows with the expanded pair.
03:D9FC   8   8   JSR $DB75         ; Sample after writing the rows. For center X 128 the last pair is 97 and 159.
03:D9FF   8   8   JMP $DAA4
```

### 03:DA02

Offset $16. Clear the vehicle.

```asm
; Source    M   X   Instruction       Interpretation
03:DA02   8   8   STZ $0CC8         ; Clear only the status here.
03:DA05   8   8   INC $02
03:DA07   8   8   INC $02
03:DA09   8   8   JSR $DB75         ; Update color even without resizing the window.
03:DA0C   8   8   JMP $DAA4
```

### 03:DA0F

Offset $18. Submit the resource request.

```asm
; Source    M   X   Instruction       Interpretation
03:DA0F   8   8   LDA $34
03:DA11   8   8   CLC
03:DA12   8   8   ADC #$68
03:DA14   8   8   ASL A
03:DA15   8   8   STA $00F2         ; Store twice the selected row plus $D0 modulo 256.
03:DA18   8   8   PHD
03:DA19   8   8   PEA $0000
03:DA1C   8   8   PLD               ; D zero for the request only.
03:DA1D   8   8   JSL $00B4FF
03:DA21   8   8   PLD               ; Recover the station.
03:DA22   8   8   LDA #$78
03:DA24   8   8   STA $35           ; Load 120 for the first waiting state.
03:DA26   8   8   INC $02
03:DA28   8   8   INC $02
03:DA2A   8   8   JSR $DB75         ; Sample again.
03:DA2D   8   8   JMP $DAA4
```

### 03:DA6A

Offset $1A. First wait.

```asm
; Source    M   X   Instruction       Interpretation
03:DA6A   8   8   DEC $35           ; Decrement before testing. All 120 visits resample color.
03:DA6C   8   8   BNE $03:DA76
03:DA6E   8   8   INC $02
03:DA70   8   8   INC $02           ; Advance to offset $1C on expiration.
03:DA72   8   8   LDA #$1E
03:DA74   8   8   STA $35           ; Load 30 for the separate pre-deployment wait.
03:DA76   8   8   JSR $DB75         ; The address following $DA65 in ROM runs earlier in the state machine.
03:DA79   8   8   BRA $03:DAA4
```

### 03:DA30

Offset $1C. Second wait and vehicle activation from the station review.

```asm
; Source    M   X   Instruction       Interpretation
03:DA30   8   8   DEC $35
03:DA32   8   8   BNE $03:DA65      ; The first 29 visits skip vehicle activation.
03:DA34   8   8   INC $02
03:DA36   8   8   INC $02           ; Advance to $1E on visit 30.
03:DA38   8   8   LDA #$3C
03:DA3A   8   8   STA $35           ; Load 60 for the inward-move test.
03:DA3C   8   8   INC $0CC8         ; Increment the vehicle status. With the cleared status this produces one.
03:DA3F   8   8   STZ $0CD2
03:DA42   8   8   STZ $0CFC
03:DA45   8   8   LDA $34
03:DA47   8   8   STA $0D13         ; Copy the selected row number.
03:DA4A   8   8   REP #$31
03:DA4C  16  16   LDA $05
03:DA4E  16  16   STA $0CCD
03:DA51  16  16   LDA $08
03:DA53  16  16   CLC
03:DA54  16  16   ADC #$FFD9        ; Position the vehicle 39 pixels above the station.
03:DA57  16  16   STA $0CD0
03:DA5A  16  16   LDA #$2A00
03:DA5D  16  16   STA $0CC9         ; Set action $2A with primary byte zero.
03:DA60  16  16   STZ $0CCB
03:DA63  16  16   SEP #$30
03:DA65   8   8   JSR $DB75         ; Sample on both branches, including the activation visit.
03:DA68   8   8   BRA $03:DAA4
```

### 03:DA7B

Offset $1E. Stop only on a negative incoming timer.

```asm
; Source    M   X   Instruction       Interpretation
03:DA7B   8   8   LDA $35
03:DA7D   8   8   BPL $03:DA98      ; Values 60 down through zero admit 61 row updates.
03:DA7F   8   8   LDA #$80
03:DA81   8   8   TRB $1F3F
03:DA84   8   8   STZ $08D1         ; Clear channel seven after the timer has wrapped.
03:DA87   8   8   JSL $048CD4       ; Restore the saved green shadow and the rest of the pre-beam state.
03:DA8B   8   8   LDA #$0E
03:DA8D   8   8   STA $02           ; Go to the separation check at offset $0E.
03:DA8F   8   8   JSL $04D169
03:DA93   8   8   JSR $DAA8         ; Restore the saved camera bound. No new color sample on this cleanup pass.
03:DA96   8   8   BRA $03:DAA4
```

### 03:DA98

Offset $1E. Move inward and sample again.

```asm
; Source    M   X   Instruction       Interpretation
03:DA98   8   8   DEC $35           ; The final admitted visit changes zero to $FF.
03:DA9A   8   8   INC $38           ; Increase the left byte even when both edges already met.
03:DA9C   8   8   DEC $39           ; Decrease the right byte. No ordering check occurs.
03:DA9E   8   8   JSR $DB86         ; For center 128, visit 31 writes (128,128). Visits 32 through 61 write inverted pairs through (158,98).
03:DAA1   8   8   JSR $DB75         ; Resample the current counter after every admitted contraction.
03:DAA4   8   8   JML $02D611       ; Common actor submission.
```

### 03:DB11

Initial beam colors and window masks.

```asm
; Source    M   X   Instruction       Interpretation
03:DB11   8   8   SEP #$20
03:DB13   8   8   LDA #$22
03:DB15   8   8   STA $00C5         ; Set BG1 and BG2 selection.
03:DB18   8   8   STA $00C8         ; Set OBJ and color selection.
03:DB1B   8   8   LDA #$10
03:DB1D   8   8   STA $1FA9
03:DB20   8   8   STA $212E         ; Main-screen OBJ window mask.
03:DB23   8   8   LDA #$90
03:DB25   8   8   STA $00C9         ; Color window control.
03:DB28   8   8   LDA #$7F
03:DB2A   8   8   STA $00CA         ; Color-math selection.
03:DB2D   8   8   LDA #$18
03:DB2F   8   8   STA $00CB         ; Red 24.
03:DB32   8   8   LDA #$18
03:DB34   8   8   STA $00CC         ; Green starts at 24. The first call to $DB75 is in offset $14.
03:DB37   8   8   LDA #$00
03:DB39   8   8   STA $00CD         ; Blue zero.
03:DB3C   8   8   RTS
```

### 03:DB86

Rebuild the inclusive row interval.

```asm
; Source    M   X   Instruction       Interpretation
03:DB86   8   8   REP #$30
03:DB88  16  16   LDA $36
03:DB8A  16  16   AND #$00FF
03:DB8D  16  16   ASL A
03:DB8E  16  16   STA $7FCD90       ; Save twice the first row for the bank $7F comparison.
03:DB92  16  16   LDA $37
03:DB94  16  16   AND #$00FF
03:DB97  16  16   ASL A
03:DB98  16  16   TAX               ; X is twice the bottom row.
03:DB99  16  16   LDA $38           ; Load the packed edges together.
03:DB9B  16  16   PEA $067F         ; Push $06 then $7F. The next PLB selects $7F and the final PLB selects $06.
03:DB9E  16  16   PLB
03:DB9F  16  16   REP #$20
03:DBA1  16  16   STA $B800,X       ; Always write at least the bottom pair.
03:DBA4  16  16   DEX
03:DBA5  16  16   DEX
03:DBA6  16  16   CPX $CD90         ; Compare the decremented word offset against the first row offset.
03:DBA9  16  16   BPL $03:DBA1      ; Include an equal row. The valid byte inputs keep the difference within signed word range.
03:DBAB  16  16   PLB               ; Select $06 explicitly. The helper assumes this was the caller’s bank.
03:DBAC  16  16   SEP #$30
03:DBAE   8   8   RTS               ; A low left and B right. X low is two below the first row offset for an ordered span. Y is untouched for the reviewed byte callers.
```

### 00:D96E

Clock source in the event scheduler.

```asm
; Source    M   X   Instruction       Interpretation
00:D96E  16   8   SEP #$20
00:D970   8   8   INC $09CC         ; Increment $09CC before any station update in this pass. Other outer callers can also advance it.
00:D973   8   8   STZ $1F1E
```

### 00:D9CB

Later actor gate in the same pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9CB   8   8   LDA $1F27
00:D9CE   8   8   BEQ $00:D9D5
00:D9D0   8   8   JSR $DCE2         ; Nonzero $1F27 selects the restricted actor sweep.
00:D9D3   8   8   BRA $00:D9D8
```

### 00:DCE2

Restricted path through the first active station fixture.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE2   8   8   REP #$20
00:DCE4  16   8   LDA #$0D18        ; First actor at $0D18.
00:DCE7  16   8   TCD
00:DCE8  16   8   SEP #$30
00:DCEA   8   8   LDA $00
00:DCEC   8   8   BEQ $00:DCFD
00:DCEE   8   8   BPL $00:DCF5      ; Only negative status reaches dispatch on this path.
00:DCF0   8   8   JSR $DD1A         ; Use the shared actor bridge.
00:DCF3   8   8   BRA $00:DCFD
```

### 00:DD1A

Actor type index.

```asm
; Source    M   X   Instruction       Interpretation
00:DD1A   8   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Station $2F selects byte displacement $5E.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Program bank zero word.
```

### 00:FBF2

Station bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FBF2   8   8   JSL $03D6B3       ; The station review follows the primary phase to the substate dispatcher.
00:FBF6   8   8   RTS
```

### 08:8118

Relevant portion of the relocated display service.

Executed from `7E:2118` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20
08:811C  7E:211C   8  16   STA $2132         ; Tag and transfer the red component.
08:811F  7E:211F   8  16   LDA $CC           ; Read the most recent green shadow.
08:8121  7E:2121   8  16   ORA #$40
08:8123  7E:2123   8  16   STA $2132         ; Tag the green value with $40 for the fixed-color port.
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80
08:812A  7E:212A   8  16   STA $2132         ; Finish with the blue value.
```

## Sources

- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-shared-048cd4.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/x3-presentation-checks.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/RideArmorStationTests.cs`

## Open questions

- Regression. Start $00:D957 at counter zero with a synthetic active $2F at $0D18, substate $10, center X 128 and deck row eight. Check all 250 visits through cleanup. The slot first activates on visit 188. The two edges meet on visit 219. The final contraction is visit 249. Confirm all 243 samples and the restore on visit 250.
- RideArmorStation.BeamColor matches the green formula. Its state machine loads 122 visits including the two setup steps, then calls Deploy and assigns 60 to Deploying. The native path waits 30 more visits before activating the slot and moves the edges on the next visit. Managed creation can add a separate wait for an entity to finish spawning.
- RideArmorStation.RenderSceneOverlay uses a captured releaseClock throughout Releasing. The existing presentation note describes a held color. The CPU instead calls $03:DB75 on every inward move, including the 30 inverted pairs after meeting in the centered fixture. Confirm actual $09CC progression and NMI sampling during real station play before comparing displayed frames. A skipped actor pass or another shadow writer can change the sequence.
