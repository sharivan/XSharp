# X2 — Morgun movement, shot slots and flame contact

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $1F selects the body, while a separate eight-slot controller dispatches projectile $0E. A missed allocation still advances the firing offset by two. A flame inherits integer coordinates but the shown writes leave the fractional bytes alone. It initializes without moving, then has at most 89 movement updates. The pre-move range test and the late draw gate have different effects. The collision descriptor at $06DF25 has a horizontal offset of -1 and vertical offset of zero, contrary to the comment and box in MorgunFlame.GetHitbox. Absolute ROM lookups assume the usual DBR $06 set at $008038..$00803B. Byte indexes and accumulator follow the actor and projectile dispatcher SEP instructions. The allocator returns X wide on both exits. Applying MMXCore.LoadEvents to all 13 original seven-byte event streams at $29D3D1 + 2 * stage found six type 3 ID $1F placements, all in stage $04. Its pointer at $29D3D9 resolves to $29E28E. Subtype $40 starts at $29E4A0 and $29E4A7. Subtype zero starts at $29E4CB, $29E4E0, $29E512 and $29E519.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Morgun direct page | +$01 | 1 | Phase byte offset. Zero initializes, two runs, four and six select different removal helpers. | `02:B945`, `02:B9B9` |
| Morgun direct page | +$02 | 1 | Mode offsets zero, two, four and six mean startup, walk, jump and fire. | `02:B972`, `02:B989`, `02:BC1D`, `02:BA1C`, `02:BA4E`, `02:BAF5` |
| Morgun direct page | +$03 | 1 | Step offset into one of three mode-specific four-word tables. | `02:B9D6`, `02:BA6A`, `02:BB10`, `02:BB63`, `02:BB7A`, `02:BBED` |
| Morgun direct page | +$0B | 1 | Placement parameter ORed into the flags after clearing bit six. The managed StartsRight parameter inspects bit six. The stage $04 event subtype at record +4 is $40 for two placements and zero for the other four. | `02:B95A` |
| Morgun direct page | +$0F | 1 | Script marker. Low nibble selects packed descriptors. Firing prioritizes bit seven over bit zero. Walk preparation waits for bit six to clear. | `02:BC64`, `02:BC89`, `02:BA3A`, `02:BB6E`, `02:BB7D` |
| Morgun direct page | +$11 | 1 | Working flags including facing in bit six. The child gets the inverted bit. | `02:B95E`, `02:B984`, `02:BA65`, `02:BACE`, `02:BB27`, `02:BBA1`, `02:BBAD`, `02:BBFB` |
| Morgun direct page | +$1A | 4 | Signed horizontal and vertical velocity words in 1/256 pixel per movement call. Native upward speed is positive. | `02:BC50`, `02:BC55`, `02:BA83`, `02:BA88`, `02:BADE`, `02:BAE7` |
| Morgun direct page | +$1E | 2 | Byte magnitudes for vertical then horizontal acceleration. Jump uses $40 and zero. Walk uses eight and sixteen. | `02:BC5B`, `02:BC5F`, `02:BA90`, `02:BA94` |
| Morgun direct page | +$20 | 2 | Data-bank-relative descriptor changed before the mode step and again after the incoming hit query. | `02:BC80`, `02:BCA8` |
| Morgun direct page | +$29 | 2 | Signed probe X and Y in pixels, (+32,+24) or (-32,+24). | `02:B9EE`, `02:B9F2`, `02:B9F4` |
| Morgun direct page | +$2B | 1 | Bits zero and one indicate side contact, bit two ground. Approach prioritizes ground. The airborne step toggles direction first on a combined contact. | `02:BA14`, `02:BA16`, `02:BA21`, `02:BAC4`, `02:BAC6`, `02:BAD2` |
| Morgun direct page | +$33 | 1 | Saved flags ORed back into the body before mode processing. | `02:B95C`, `02:B982` |
| Morgun direct page | +$34 | 2 | Unsigned integer Y at takeoff. Used only for descending without side or floor contact. | `02:BA8C`, `02:BAEF` |
| Morgun direct page | +$36 | 1 | Firing latch selected from the low random nibble, set for zero through three. | `02:BC0D`, `02:BC19`, `02:B9FE`, `02:BA27`, `02:BA3E` |
| Morgun direct page | +$37 | 1 | Countdown shared by jump preparation, firing preparation and post-fire turn. Reloads are 30, 30 and 15 respectively. | `02:BA4A`, `02:BA9E`, `02:BAA9`, `02:BB1D`, `02:BBE9`, `02:BBF0` |
| Morgun direct page | +$38 | 1 | Locked remapped direction code. Normal release enters with carry clear from the small $C805 addition at $02BC7D. The script and spatial helpers preserve P via $08C673/$08C6D9 and $008520/$008564. The allocator preserves carry on an immediate hit or clears it on the taken scan branch. | `02:BC7D`, `02:BB5B`, `02:BBA8`, `00:DB2F`, `00:DAFF` |
| Morgun direct page | +$39 | 2 | Word offset into two signed muzzle tables. Both bytes start at zero. Only the low byte advances by two on each attempted release. | `02:BB5D`, `02:BB5F`, `02:BB9F`, `02:BBB8`, `02:BBD4`, `02:BBD6` |
| Morgun direct page | +$3B | 1 | Zero during the primary descriptor phase and one for the secondary phase. | `02:BC62`, `02:BC87` |
| ROM assuming DBR $06 | $C7F7 + marker | 1 | Packed selector. The low nibble multiplies by ten at $C805 and the high nibble by five at $C84B. Masking permits 0 through 15, but $C7F7 to $C804 spans only fourteen bytes before the next base. Reachable markers require separate review. | `02:BC69`, `02:BC6C`, `02:BC7D`, `02:BC8E`, `02:BC91`, `02:BCA5` |
| ROM assuming DBR $06 | $C891 and $C895 | 8 | Two adjacent signed word pairs. Offsets zero and two give X magnitudes 11 and 15 and Y displacements -25 and +1 pixels. Offset four would overlap the adjacent arrays. | `02:BBBA`, `02:BBC9` |
| ROM assuming DBR $06 | $C899 + direction | 1 | Remap of folded integer angles. The right-facing zero and sixteen cases bypass it. | `02:BB3E`, `02:BB46`, `02:BB58` |
| Low RAM | $1318 to $1517 | 512 | Eight $40-byte projectile records. The allocator checks both leading bytes. Ordinary processing tests only the low activity byte. | `00:DB1E`, `00:DB21`, `00:DB28`, `00:DB2C`, `00:D15C`, `00:D162`, `00:D171`, `00:D174` |
| Flame slot | +$00 | 2 | Slot activation and phase bytes. Phase becomes one after initialization. Both are cleared on removal. | `02:BB8D`, `15:FA1F`, `15:FA57`, `00:DB69` |
| Flame slot | +$04 | 6 | Two 24-bit positions, each with eight fractional bits and a little-endian integer word. Spawn sets the integer parts only. Motion adds horizontal velocity and subtracts vertical velocity. | `02:BBC6`, `02:BBCF`, `00:D9B6`, `00:D9C3`, `00:D9CC`, `00:D9DF` |
| Flame slot | +$0A | 2 | ID $0E followed by the release code. The native addition and two shifts operate on bytes. FireOne instead explicitly masks to 31. First two valid releases stay in range. | `02:BB92`, `02:BBAA`, `00:D1BA`, `15:FA39`, `15:FA3D` |
| Flame slot | +$11 | 1 | Flags copied with bit six inverted, then ORed with $30 during initialization. | `02:BBB1`, `15:FA29` |
| Flame slot | +$1A | 4 | Two signed velocity words selected once, in 1/256 pixel units per update. | `15:FA43`, `15:FA48`, `00:D9B4`, `00:D9CA` |
| Flame slot | +$20 | 2 | Descriptor address $DF25 in the current data bank. First byte is horizontal and second is vertical. | `15:FA4D`, `08:D89E`, `08:D8D7`, `08:D925` |
| Flame slot | +$37 | 1 | Starts at 90. After the range check and movement, counts 89 through 30 take the display path on both parities. Counts 29 through one take it only for odd $09CC. | `15:FA37`, `15:FA60`, `15:FA72`, `15:FA76` |
| ROM assuming DBR $06 | $F324 + 4 * code | 4 | Two signed words with horizontal speed first. For code seven the pair is 501 and 99. The caller subtracts the vertical component. | `15:FA40`, `15:FA45` |
| ROM assuming DBR $06 | $DF25 | 4 | Signed horizontal center -1 before mirroring, vertical center zero and half-extents four by four. No inference about any following data is needed. | `15:FA4A`, `08:D8A5`, `08:D8B0`, `08:D8D7`, `08:D925` |
| Low RAM | $1E5D | 2 | Camera X word. With 16-bit wrapping, accepted signed camera-relative X is -64 through 319 pixels. | `00:D818`, `00:D81F` |
| Low RAM | $1E60 | 2 | Camera Y word. With 16-bit wrapping, accepted signed camera-relative Y is -64 through 287 pixels. | `00:D827`, `00:D82E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FBCC` | `F9 FC` | `00` | `00:FCF9` | `00:D225` | Morgun body veneer. Program-bank table offset $3E. |
| `02:B94A` | `52 B9` | `02` | `02:B952` | `02:B947` | Initialize the body. Program-bank table offset $00. |
| `02:B94C` | `77 B9` | `02` | `02:B977` | `02:B947` | Active body update. Program-bank table offset $02. |
| `02:B94E` | `05 BC` | `02` | `02:BC05` | `02:B947` | Phase four retirement. Program-bank table offset $04. |
| `02:B950` | `09 BC` | `02` | `02:BC09` | `02:B947` | Phase six retirement. Program-bank table offset $06. |
| `02:B9BC` | `C4 B9` | `02` | `02:B9C4` | `02:B98B` | Enter the first walk. Program-bank table offset $00. |
| `02:B9BE` | `D6 B9` | `02` | `02:B9D6` | `02:B98B` | Walk step table. Program-bank table offset $02. |
| `02:B9C0` | `6A BA` | `02` | `02:BA6A` | `02:B98B` | Jump step table. Program-bank table offset $04. |
| `02:B9C2` | `10 BB` | `02` | `02:BB10` | `02:B98B` | Firing step table. Program-bank table offset $06. |
| `02:B9DB` | `E3 B9` | `02` | `02:B9E3` | `02:B9D8` | Walk and inspect the forward sample. Program-bank table offset $00. |
| `02:B9DD` | `0D BA` | `02` | `02:BA0D` | `02:B9D8` | Test ground before sides during approach. Program-bank table offset $02. |
| `02:B9DF` | `36 BA` | `02` | `02:BA36` | `02:B9D8` | Resolve the obstacle response. Program-bank table offset $04. |
| `02:B9E1` | `5A BA` | `02` | `02:BA5A` | `02:B9D8` | Finish retreat. Program-bank table offset $06. |
| `02:BA6F` | `77 BA` | `02` | `02:BA77` | `02:BA6C` | Prepare the jump. Program-bank table offset $00. |
| `02:BA71` | `A5 BA` | `02` | `02:BAA5` | `02:BA6C` | Jump wind-up. Program-bank table offset $02. |
| `02:BA73` | `B8 BA` | `02` | `02:BAB8` | `02:BA6C` | Airborne movement and side response. Program-bank table offset $04. |
| `02:BA75` | `05 BB` | `02` | `02:BB05` | `02:BA6C` | Complete a landing. Program-bank table offset $06. |
| `02:BB15` | `1D BB` | `02` | `02:BB1D` | `02:BB12` | Lock aim when preparation expires. Program-bank table offset $00. |
| `02:BB17` | `6A BB` | `02` | `02:BB6A` | `02:BB12` | Prioritize the end marker over release. Program-bank table offset $02. |
| `02:BB19` | `D9 BB` | `02` | `02:BBD9` | `02:BB12` | Wait for recovery to finish. Program-bank table offset $04. |
| `02:BB1B` | `F0 BB` | `02` | `02:BBF0` | `02:BB12` | Finish the firing cycle. Program-bank table offset $06. |
| `00:FA53` | `DE FA` | `00` | `00:FADE` | `00:D1BE` | Flame projectile veneer. Program-bank table offset $1C. |
| `00:FCFA` | `45 B9 02` | encoded | `02:B945` | `00:FCF9` | Body phase selection. |
| `02:B978` | `13 D8 00` | encoded | `00:D813` | `02:B977` | Camera range check used by both body and flame. |
| `02:B97E` | `AD BC` | `02` | `02:BCAD` | `02:B97D` | Death-plane check. |
| `02:B987` | `62 BC` | `02` | `02:BC62` | `02:B986` | Select primary collision data before the mode step. |
| `02:B98F` | `52 D7 08` | encoded | `08:D752` | `02:B98E` | Shared contact entry used after projectile movement. |
| `02:B99F` | `85 BC` | `02` | `02:BC85` | `02:B99E` | Select the secondary descriptor after contact processing. |
| `02:B9C5` | `44 BC` | `02` | `02:BC44` | `02:B9C4` | Set retreat velocity and walking acceleration. |
| `02:B9D4` | `0D BC` | `02` | `02:BC0D` | `02:B9D3` | Choose whether an obstacle leads to firing. |
| `02:B9E4` | `28 BC` | `02` | `02:BC28` | `02:B9E3` | Shared walking movement. |
| `02:BA0E` | `28 BC` | `02` | `02:BC28` | `02:BA0D` | Shared walking movement. |
| `02:BA58` | `44 BC` | `02` | `02:BC44` | `02:BA57` | Set retreat velocity and walking acceleration. |
| `02:BA5B` | `28 BC` | `02` | `02:BC28` | `02:BA5A` | Shared walking movement. |
| `02:BA68` | `0D BC` | `02` | `02:BC0D` | `02:BA67` | Choose whether an obstacle leads to firing. |
| `02:BB88` | `1C DB 00` | encoded | `00:DB1C` | `02:BB87` | Find an inactive projectile slot. |
| `02:BBF5` | `44 BC` | `02` | `02:BC44` | `02:BBF4` | Set retreat velocity and walking acceleration. |
| `02:BBFE` | `0D BC` | `02` | `02:BC0D` | `02:BBFD` | Choose whether an obstacle leads to firing. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Projectile ID dispatch. |
| `00:FADF` | `1F FA 15` | encoded | `15:FA1F` | `00:FADE` | Initialize a newly allocated flame. |
| `15:FA5B` | `13 D8 00` | encoded | `00:D813` | `15:FA5A` | Camera range check used by both body and flame. |
| `15:FA69` | `AF D9 00` | encoded | `00:D9AF` | `15:FA68` | Integrate projectile position with eight fractional bits. |
| `15:FA6D` | `52 D7 08` | encoded | `08:D752` | `15:FA6C` | Shared contact entry used after projectile movement. |
| `15:FA81` | `67 DB 00` | encoded | `00:DB67` | `15:FA80` | Clear projectile state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D21B

Body ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; Restore byte A after saving coordinates. Indexes are byte-sized from $00D1C7.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the high bit in +$0E.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use twice ID $1F to read the word at $00FBCC.
```

### 00:FCF9

Morgun body veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FCF9   8   8   JSL $02B945       ; Preserve D as the body slot across the bank change.
00:FCFD   8   8   RTS
```

### 02:B945

Body phase selection.

```asm
; Source    M   X   Instruction       Interpretation
02:B945   8   8   LDX $01
02:B947   8   8   JMP ($B94A,X)     ; Even byte offsets choose initialization, active processing or one of two retirement paths.
```

### 02:B952

Initialize the body.

```asm
; Source    M   X   Instruction       Interpretation
02:B952   8   8   JSL $00DA22       ; Apply common actor defaults.
02:B956   8   8   LDA $11
02:B958   8   8   AND #$BF          ; Clear direction bit six before OR with the entire placement byte.
02:B95A   8   8   ORA $0B
02:B95C   8   8   STA $33           ; Save the initial flags separately.
02:B95E   8   8   STA $11           ; Write the working flags.
02:B960   8   8   LDA #$01
02:B962   8   8   STA $27           ; Set the HP byte to one.
02:B964   8   8   LDA #$01
02:B966   8   8   STA $26           ; Set contact value one.
02:B968   8   8   LDA #$03
02:B96A   8   8   STA $28           ; Write three to the response field.
02:B96C   8   8   STZ $12
02:B96E   8   8   LDA #$01
02:B970   8   8   STA $2F           ; Set +$2F to one.
02:B972   8   8   STZ $02           ; Reset mode.
02:B974   8   8   STZ $03           ; Reset step.
02:B976   8   8   RTL
```

### 02:B977

Active body update.

```asm
; Source    M   X   Instruction       Interpretation
02:B977   8   8   JSL $00D813       ; Test camera-relative bounds first.
02:B97B   8   8   BCS $02:B9A9      ; Directly select removal six if outside.
02:B97D   8   8   JSR $BCAD         ; Check vertical threshold only inside the range.
02:B980   8   8   BCS $02:B9A5      ; At or below the death plane use the effect path.
02:B982   8   8   LDA $33
02:B984   8   8   TSB $11           ; OR saved flags into the working byte, including any retained direction bit.
02:B986   8   8   JSR $BC62         ; Choose the main descriptor from the pre-update marker.
02:B989   8   8   LDX $02
02:B98B   8   8   JSR ($B9BC,X)     ; Dispatch mode as an even byte offset.
02:B98E   8   8   JSL $08D752       ; Run contact after movement.
02:B992   8   8   JSL $08D79A       ; Process incoming hits.
02:B996   8   8   BEQ $02:B99E      ; Zero bypasses flag changes.
02:B998   8   8   BMI $02:B9AD      ; Negative result enters the phase-four defeat route.
02:B99A   8   8   LDA #$0E
02:B99C   8   8   TRB $11           ; Positive result clears bits one to three.
02:B99E   8   8   JSR $BC85         ; Use the post-update marker for the secondary descriptor.
02:B9A1   8   8   JML $00D859       ; Enter the common display path.
```

### 02:B9A5

Death plane or culling.

```asm
; Source    M   X   Instruction       Interpretation
02:B9A5   8   8   JSL $08E0F0       ; Only the death-plane path calls this service before phase six.
02:B9A9   8   8   LDA #$06          ; Offscreen removal joins here.
02:B9AB   8   8   BRA $02:B9B9      ; Commit the selected phase.
```

### 02:B9AD

Negative hit response.

```asm
; Source    M   X   Instruction       Interpretation
02:B9AD   8   8   JSL $08E0F0       ; Run the effect service.
02:B9B1   8   8   LDA #$03
02:B9B3   8   8   JSL $08DFF5       ; Invoke the additional service with three.
02:B9B7   8   8   LDA #$04
02:B9B9   8   8   STA $01           ; Commit four for this path or six for culling.
02:B9BB   8   8   RTL
```

### 02:BC05

Phase four retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:BC05   8   8   JML $00DB5C       ; Clear the actor directly.
```

### 02:BC09

Phase six retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:BC09   8   8   JML $00DB4B       ; Use the alternate removal path.
```

### 02:BCAD

Death-plane check.

```asm
; Source    M   X   Instruction       Interpretation
02:BCAD   8   8   REP #$20
02:BCAF  16   8   LDA $08
02:BCB1  16   8   CMP #$04F0        ; Compare unsigned integer Y with $04F0.
02:BCB4  16   8   BCC $02:BCB9      ; Below threshold use carry clear.
02:BCB6  16   8   SEP #$21          ; Return byte A and carry set.
02:BCB8   8   8   RTS
```

### 02:BCB9

Below threshold.

```asm
; Source    M   X   Instruction       Interpretation
02:BCB9  16   8   SEP #$20          ; Narrow A.
02:BCBB   8   8   CLC               ; Return carry clear.
02:BCBC   8   8   RTS
```

### 02:BC62

Select primary collision data before the mode step.

```asm
; Source    M   X   Instruction       Interpretation
02:BC62   8   8   STZ $3B           ; Clear the secondary marker.
02:BC64   8   8   LDA $0F
02:BC66   8   8   AND #$0F          ; Mask the previous marker to its low nibble.
02:BC68   8   8   TAX
02:BC69   8   8   LDA $C7F7,X       ; Read a packed byte from DBR $06.
02:BC6C   8   8   AND #$0F          ; Use its low nibble.
02:BC6E   8   8   STA $0000         ; Save the selector.
02:BC71   8   8   ASL A
02:BC72   8   8   ASL A
02:BC73   8   8   CLC
02:BC74   8   8   ADC $0000         ; Add the original to four times the selector.
02:BC77   8   8   ASL A             ; Double again for a ten-byte stride.
02:BC78   8   8   REP #$21          ; Clear carry before the word addition.
02:BC7A  16   8   AND #$00FF
02:BC7D  16   8   ADC #$C805        ; Add the offset to $C805. Even the largest nibble cannot carry out.
02:BC80  16   8   STA $20           ; Install the bank-relative word in the body.
02:BC82  16   8   SEP #$20
02:BC84   8   8   RTS
```

### 02:BC85

Select the secondary descriptor after contact processing.

```asm
; Source    M   X   Instruction       Interpretation
02:BC85   8   8   LDA #$01
02:BC87   8   8   STA $3B           ; Mark the secondary phase.
02:BC89   8   8   LDA $0F
02:BC8B   8   8   AND #$0F
02:BC8D   8   8   TAX
02:BC8E   8   8   LDA $C7F7,X       ; Re-read the packed byte from the current marker.
02:BC91   8   8   AND #$F0          ; Use the high nibble now.
02:BC93   8   8   LSR A
02:BC94   8   8   LSR A
02:BC95   8   8   LSR A
02:BC96   8   8   LSR A
02:BC97   8   8   STA $0000         ; Save the shifted selector.
02:BC9A   8   8   ASL A
02:BC9B   8   8   ASL A
02:BC9C   8   8   CLC
02:BC9D   8   8   ADC $0000         ; Form five times the selector.
02:BCA0   8   8   REP #$21
02:BCA2  16   8   AND #$00FF
02:BCA5  16   8   ADC #$C84B        ; Add the secondary base $C84B.
02:BCA8  16   8   STA $20           ; Replace the prior descriptor pointer.
02:BCAA  16   8   SEP #$20
02:BCAC   8   8   RTS
```

### 02:B9C4

Enter the first walk.

```asm
; Source    M   X   Instruction       Interpretation
02:B9C4   8   8   JSR $BC44         ; Prepare retreat velocities first.
02:B9C7   8   8   REP #$20
02:B9C9  16   8   LDA $1A
02:B9CB  16   8   EOR #$FFFF
02:B9CE  16   8   INC A
02:B9CF  16   8   STA $1A           ; Negate the horizontal word once for forward travel.
02:B9D1  16   8   SEP #$20
02:B9D3   8   8   JMP $BC0D         ; Choose the next action.
```

### 02:BC0D

Choose whether an obstacle leads to firing.

```asm
; Source    M   X   Instruction       Interpretation
02:BC0D   8   8   STZ $36           ; Clear the firing latch.
02:BC0F   8   8   JSL $08CB42       ; Obtain a new random byte.
02:BC13   8   8   AND #$0F
02:BC15   8   8   CMP #$04
02:BC17   8   8   BCS $02:BC1B      ; Values four through fifteen after masking leave the latch clear.
02:BC19   8   8   INC $36           ; Values zero through three set it.
02:BC1B   8   8   LDA #$02
02:BC1D   8   8   STA $02           ; Select walking.
02:BC1F   8   8   STZ $03           ; Start at step zero.
02:BC21   8   8   LDA #$08
02:BC23   8   8   JSL $08C690       ; Select script eight.
02:BC27   8   8   RTS
```

### 02:BC44

Set retreat velocity and walking acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:BC44   8   8   REP #$10
02:BC46   8  16   LDX #$0080
02:BC49   8  16   BIT $11
02:BC4B   8  16   BVC $02:BC50      ; Clear facing bit keeps positive $0080.
02:BC4D   8  16   LDX #$FF80
02:BC50   8  16   STX $1A           ; Store signed horizontal speed.
02:BC52   8  16   LDX #$FE00
02:BC55   8  16   STX $1C           ; Set vertical speed to -512 native subpixels.
02:BC57   8  16   SEP #$10
02:BC59   8   8   LDA #$10
02:BC5B   8   8   STA $1F           ; Store horizontal acceleration magnitude sixteen.
02:BC5D   8   8   LDA #$08
02:BC5F   8   8   STA $1E           ; Store vertical increment eight.
02:BC61   8   8   RTS
```

### 02:B9D6

Walk step table.

```asm
; Source    M   X   Instruction       Interpretation
02:B9D6   8   8   LDX $03
02:B9D8   8   8   JMP ($B9DB,X)     ; Steps zero through six index four words.
```

### 02:B9E3

Walk and inspect the forward sample.

```asm
; Source    M   X   Instruction       Interpretation
02:B9E3   8   8   JSR $BC28         ; Integrate before probing.
02:B9E6   8   8   LDA #$20
02:B9E8   8   8   BIT $11
02:B9EA   8   8   BVS $02:B9EE      ; Facing bit set keeps +32, clear chooses -32.
02:B9EC   8   8   LDA #$E0
02:B9EE   8   8   STA $29           ; Store the signed horizontal sample offset.
02:B9F0   8   8   LDA #$18
02:B9F2   8   8   STA $2A           ; Probe 24 pixels below.
02:B9F4   8   8   JSL $08CB5C       ; Read the terrain code.
02:B9F8   8   8   CMP #$3B
02:B9FA   8   8   BNE $02:BA0C      ; Only $3B advances the step.
02:B9FC   8   8   LDA #$09
02:B9FE   8   8   LDX $36
02:BA00   8   8   BEQ $02:BA04      ; Use script nine without the latch or ten with it.
02:BA02   8   8   LDA #$0A
02:BA04   8   8   JSL $08C690       ; Select the approach script.
02:BA08   8   8   LDA #$02
02:BA0A   8   8   STA $03           ; Enter the collision check step.
02:BA0C   8   8   RTS
```

### 02:BA0D

Test ground before sides during approach.

```asm
; Source    M   X   Instruction       Interpretation
02:BA0D   8   8   JSR $BC28         ; Walk first.
02:BA10   8   8   JSL $08CD5E       ; Update terrain contact flags.
02:BA14   8   8   LDA $2B
02:BA16   8   8   BIT #$04
02:BA18   8   8   BEQ $02:BA21      ; No ground bit proceeds to the side test.
02:BA1A   8   8   LDA #$04
02:BA1C   8   8   STA $02           ; Ground contact chooses jump mode even with a simultaneous side bit.
02:BA1E   8   8   STZ $03           ; Reset the step.
02:BA20   8   8   RTS
```

### 02:BA21

Handle a side obstruction.

```asm
; Source    M   X   Instruction       Interpretation
02:BA21   8   8   BIT #$03
02:BA23   8   8   BEQ $02:BA35      ; No side bits leave approach active.
02:BA25   8   8   LDA #$00
02:BA27   8   8   LDX $36
02:BA29   8   8   BEQ $02:BA2D      ; The latch chooses script zero or one.
02:BA2B   8   8   LDA #$01
02:BA2D   8   8   JSL $08C690       ; Start the obstacle response.
02:BA31   8   8   LDA #$04
02:BA33   8   8   STA $03           ; Wait in walk step four.
02:BA35   8   8   RTS
```

### 02:BA36

Resolve the obstacle response.

```asm
; Source    M   X   Instruction       Interpretation
02:BA36   8   8   JSL $08C673       ; Advance the script.
02:BA3A   8   8   BIT $0F
02:BA3C   8   8   BVS $02:BA35      ; Marker bit six holds the current step.
02:BA3E   8   8   LDA $36
02:BA40   8   8   BEQ $02:BA53      ; An unset latch chooses retreat.
02:BA42   8   8   LDA #$02
02:BA44   8   8   JSL $08C690       ; Start script two.
02:BA48   8   8   LDA #$1E
02:BA4A   8   8   STA $37           ; Arm thirty preparation visits.
02:BA4C   8   8   LDA #$06
02:BA4E   8   8   STA $02           ; Select fire mode.
02:BA50   8   8   STZ $03           ; Reset its step.
02:BA52   8   8   RTS
```

### 02:BA53

Begin walking backwards.

```asm
; Source    M   X   Instruction       Interpretation
02:BA53   8   8   LDA #$06
02:BA55   8   8   STA $03           ; Choose step six.
02:BA57   8   8   JMP $BC44         ; Tail-call the retreat speed helper.
```

### 02:BA5A

Finish retreat.

```asm
; Source    M   X   Instruction       Interpretation
02:BA5A   8   8   JSR $BC28         ; Integrate using the reversed direction.
02:BA5D   8   8   LDA $0F
02:BA5F   8   8   BPL $02:BA35      ; Wait for marker bit seven.
02:BA61   8   8   LDA $11
02:BA63   8   8   EOR #$40
02:BA65   8   8   STA $11           ; Toggle the facing bit.
02:BA67   8   8   JMP $BC0D         ; Choose the next walk.
```

### 02:BC28

Shared walking movement.

```asm
; Source    M   X   Instruction       Interpretation
02:BC28   8   8   JSL $08C673       ; Advance the script.
02:BC2C   8   8   LDA $11
02:BC2E   8   8   LDX $03
02:BC30   8   8   CPX #$06
02:BC32   8   8   BNE $02:BC36      ; Only step six temporarily reverses the acceleration sign.
02:BC34   8   8   EOR #$40
02:BC36   8   8   ASL A
02:BC37   8   8   ASL A
02:BC38   8   8   BCC $02:BC3F      ; Carry holds the selected horizontal direction after two shifts.
02:BC3A   8   8   JSL $00D974       ; Add the horizontal acceleration and add the vertical increment.
02:BC3E   8   8   RTS
```

### 02:BC3F

Opposite horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:BC3F   8   8   JSL $00D957       ; Subtract horizontal acceleration while still adding the vertical increment.
02:BC43   8   8   RTS
```

### 02:BA6A

Jump step table.

```asm
; Source    M   X   Instruction       Interpretation
02:BA6A   8   8   LDX $03
02:BA6C   8   8   JMP ($BA6F,X)     ; Four word entries use byte offsets zero through six.
```

### 02:BA77

Prepare the jump.

```asm
; Source    M   X   Instruction       Interpretation
02:BA77   8   8   REP #$10
02:BA79   8  16   LDX #$0200
02:BA7C   8  16   BIT $11
02:BA7E   8  16   BVC $02:BA83      ; Clear facing bit retains +512, otherwise use -512.
02:BA80   8  16   LDX #$FE00
02:BA83   8  16   STX $1A           ; Store the horizontal speed.
02:BA85   8  16   LDX #$0380
02:BA88   8  16   STX $1C           ; Set vertical speed +896 in native units.
02:BA8A   8  16   LDX $08
02:BA8C   8  16   STX $34           ; Save integer takeoff Y.
02:BA8E   8  16   SEP #$10
02:BA90   8   8   STZ $1F           ; Zero horizontal acceleration.
02:BA92   8   8   LDA #$40
02:BA94   8   8   STA $1E           ; Set the vertical decrement to 64.
02:BA96   8   8   LDA #$06
02:BA98   8   8   JSL $08C690       ; Select script six.
02:BA9C   8   8   LDA #$1E
02:BA9E   8   8   STA $37           ; Wait thirty visits.
02:BAA0   8   8   LDA #$02
02:BAA2   8   8   STA $03           ; Move to step two.
02:BAA4   8   8   RTS
```

### 02:BAA5

Jump wind-up.

```asm
; Source    M   X   Instruction       Interpretation
02:BAA5   8   8   JSL $08C673       ; Advance first.
02:BAA9   8   8   DEC $37
02:BAAB   8   8   BNE $02:BAB7      ; Stay until the counter expires.
02:BAAD   8   8   LDA #$0B
02:BAAF   8   8   JSL $08C690       ; Select script eleven.
02:BAB3   8   8   LDA #$04
02:BAB5   8   8   STA $03           ; Start motion on the next visit.
02:BAB7   8   8   RTS
```

### 02:BAB8

Airborne movement and side response.

```asm
; Source    M   X   Instruction       Interpretation
02:BAB8   8   8   JSL $08C673       ; Advance the script.
02:BABC   8   8   JSL $00D919       ; Subtract acceleration before moving.
02:BAC0   8   8   JSL $08CD5E       ; Update terrain flags.
02:BAC4   8   8   LDA $2B
02:BAC6   8   8   BIT #$03
02:BAC8   8   8   BEQ $02:BAE3      ; With no side contact, test the floor separately.
02:BACA   8   8   LDA $11
02:BACC   8   8   EOR #$40
02:BACE   8   8   STA $11           ; A side hit toggles facing before the ground test.
02:BAD0   8   8   LDA $2B
02:BAD2   8   8   BIT #$04
02:BAD4   8   8   BNE $02:BAFA      ; Simultaneous ground goes to landing without reversing speed.
02:BAD6   8   8   REP #$20
02:BAD8  16   8   LDA $1A
02:BADA  16   8   EOR #$FFFF
02:BADD  16   8   INC A
02:BADE  16   8   STA $1A           ; An airborne side hit negates horizontal velocity.
02:BAE0  16   8   SEP #$20
02:BAE2   8   8   RTS
```

### 02:BAE3

Airborne fallback without a side hit.

```asm
; Source    M   X   Instruction       Interpretation
02:BAE3   8   8   BIT #$04
02:BAE5   8   8   BNE $02:BAFA      ; Ground selects landing.
02:BAE7   8   8   LDA $1D
02:BAE9   8   8   BPL $02:BB04      ; Ignore takeoff height until native vertical speed is negative.
02:BAEB   8   8   REP #$20
02:BAED  16   8   LDA $08
02:BAEF  16   8   CMP $34           ; Compare integer Y with the saved takeoff coordinate.
02:BAF1  16   8   SEP #$20
02:BAF3   8   8   BCC $02:BB04      ; Remain airborne above that Y.
02:BAF5   8   8   STZ $02           ; Reaching or passing the saved Y restarts initial movement.
02:BAF7   8   8   STZ $03           ; Reset the step.
02:BAF9   8   8   RTS
```

### 02:BAFA

Enter the landing script.

```asm
; Source    M   X   Instruction       Interpretation
02:BAFA   8   8   LDA #$07
02:BAFC   8   8   JSL $08C690       ; Select script seven.
02:BB00   8   8   LDA #$06
02:BB02   8   8   STA $03           ; Wait in step six.
02:BB04   8   8   RTS
```

### 02:BB05

Complete a landing.

```asm
; Source    M   X   Instruction       Interpretation
02:BB05   8   8   JSL $08C673       ; Advance the script.
02:BB09   8   8   LDA $0F
02:BB0B   8   8   BPL $02:BB0F      ; Wait for bit seven.
02:BB0D   8   8   STZ $03           ; Restart jump step zero without leaving jump mode.
02:BB0F   8   8   RTS
```

### 02:BB10

Firing step table.

```asm
; Source    M   X   Instruction       Interpretation
02:BB10   8   8   LDX $03
02:BB12   8   8   JMP ($BB15,X)     ; Select preparation, release, recovery or turn by step.
```

### 02:BB1D

Lock aim when preparation expires.

```asm
; Source    M   X   Instruction       Interpretation
02:BB1D   8   8   DEC $37
02:BB1F   8   8   BNE $02:BB65      ; Nonzero remaining time goes directly to script advance.
02:BB21   8   8   LDA #$03
02:BB23   8   8   JSL $08C690       ; Select script three.
02:BB27   8   8   BIT $11
02:BB29   8   8   BVS $02:BB3A      ; Facing bit six selects the alternate fold.
02:BB2B   8   8   JSL $08DD6A       ; Sample whole-pixel target direction.
02:BB2F   8   8   BIT #$10
02:BB31   8   8   BEQ $02:BB57      ; Low-half directions already index the remap.
02:BB33   8   8   AND #$0F
02:BB35   8   8   EOR #$0F
02:BB37   8   8   INC A             ; Fold the high half by subtracting its low nibble from sixteen.
02:BB38   8   8   BRA $02:BB57      ; Join the remap.
```

### 02:BB3A

Alternate facing and direction zero.

```asm
; Source    M   X   Instruction       Interpretation
02:BB3A   8   8   JSL $08DD6A       ; Sample direction once.
02:BB3E   8   8   CMP #$00
02:BB40   8   8   BNE $02:BB46      ; Nonzero proceeds to the next special case.
02:BB42   8   8   LDA #$1E
02:BB44   8   8   BRA $02:BB5B      ; Direction zero takes code thirty directly.
```

### 02:BB46

Alternate direction sixteen.

```asm
; Source    M   X   Instruction       Interpretation
02:BB46   8   8   CMP #$10
02:BB48   8   8   BNE $02:BB4E      ; Other values use the fold.
02:BB4A   8   8   LDA #$16
02:BB4C   8   8   BRA $02:BB5B      ; Direction sixteen takes code twenty-two directly.
```

### 02:BB4E

Store the locked shot code.

```asm
; Source    M   X   Instruction       Interpretation
02:BB4E   8   8   BIT #$10
02:BB50   8   8   BNE $02:BB57      ; High-half codes use the lookup directly.
02:BB52   8   8   EOR #$0F
02:BB54   8   8   INC A
02:BB55   8   8   ORA #$10          ; Reflect remaining low-half directions into the high half.
02:BB57   8   8   TAX
02:BB58   8   8   LDA $C899,X       ; Use a byte lookup for ordinary directions.
02:BB5B   8   8   STA $38           ; Keep the code for later release markers.
02:BB5D   8   8   STZ $39           ; Clear both bytes of the word later read into Y.
02:BB5F   8   8   STZ $3A
02:BB61   8   8   LDA #$02
02:BB63   8   8   STA $03           ; Enter release step two.
02:BB65   8   8   JSL $08C673       ; Advance even on the transition update.
02:BB69   8   8   RTS
```

### 02:BB6A

Prioritize the end marker over release.

```asm
; Source    M   X   Instruction       Interpretation
02:BB6A   8   8   JSL $08C673       ; Advance before sampling flags.
02:BB6E   8   8   LDA $0F
02:BB70   8   8   BPL $02:BB7D      ; Clear bit seven permits testing the firing bit.
02:BB72   8   8   LDA #$04
02:BB74   8   8   JSL $08C690       ; Bit seven starts script four even if bit zero is also set.
02:BB78   8   8   LDA #$04
02:BB7A   8   8   STA $03           ; Enter recovery.
02:BB7C   8   8   RTS
```

### 02:BB7D

Request a projectile only on marker bit zero.

```asm
; Source    M   X   Instruction       Interpretation
02:BB7D   8   8   BIT #$01
02:BB7F   8   8   BEQ $02:BBD8      ; Without a marker return directly, preserving the release offset.
02:BB81   8   8   LDA #$39
02:BB83   8   8   JSL $00851E       ; Issue the spatial request before any slot test.
02:BB87   8   8   JSL $00DB1C       ; This allocator returns 8-bit A and 16-bit indexes.
```

### 02:BB8B

Initialize a free projectile without changing the body direct page.

```asm
; Source    M   X   Instruction       Interpretation
02:BB8B   8  16   BNE $02:BBD2      ; Failure jumps to width restoration and consumes this release index.
02:BB8D   8  16   INC $0000,X       ; Mark the first byte of the free word active.
02:BB90   8  16   LDA #$0E
02:BB92   8  16   STA $000A,X       ; Child ID $0E uses its own dispatch table.
02:BB95   8  16   LDA $18
02:BB97   8  16   STA $0018,X       ; Copy the parent +$18 byte.
02:BB9A   8  16   LDA $16
02:BB9C   8  16   STA $0016,X       ; Copy the parent +$16 byte.
02:BB9F   8  16   LDA $39
02:BBA1   8  16   BIT $11
02:BBA3   8  16   BVC $02:BBA8      ; When bit six is clear retain the positive offset.
02:BBA5   8  16   EOR #$FF
02:BBA7   8  16   INC A             ; Otherwise negate the byte.
02:BBA8   8  16   ADC $38           ; Add the locked code. No explicit CLC here. The normal mode path leaves carry clear as discussed below.
02:BBAA   8  16   STA $000B,X       ; Pass the result as the child subtype without an explicit five-bit mask.
02:BBAD   8  16   LDA $11
02:BBAF   8  16   EOR #$40          ; Flip bit six for the child.
02:BBB1   8  16   STA $0011,X       ; Write the flipped flags.
02:BBB4   8  16   ASL A
02:BBB5   8  16   ASL A             ; Move the flipped bit six into carry.
02:BBB6   8  16   REP #$20
02:BBB8  16  16   LDY $39           ; Read a 16-bit muzzle byte offset from +$39 and +$3A.
02:BBBA  16  16   LDA $C891,Y       ; Load the signed horizontal displacement word.
02:BBBD  16  16   BCS $02:BBC3      ; Keep its sign if the child direction bit is set.
02:BBBF  16  16   EOR #$FFFF
02:BBC2  16  16   INC A             ; Otherwise finish negating it.
02:BBC3  16  16   CLC
02:BBC4  16  16   ADC $05
02:BBC6  16  16   STA $0005,X       ; Write only the child integer X word.
02:BBC9  16  16   LDA $C895,Y       ; Read the vertical displacement at the same index.
02:BBCC  16  16   CLC
02:BBCD  16  16   ADC $08
02:BBCF  16  16   STA $0008,X       ; Write only the child integer Y word.
02:BBD2  16  16   SEP #$30          ; Normalize both widths. Failure reaches this instruction with byte A, success with word A.
02:BBD4   8   8   INC $39           ; Increment the low offset byte twice even if no slot was available.
02:BBD6   8   8   INC $39
02:BBD8   8   8   RTS               ; The no-marker path returns here without consuming a release.
```

### 02:BBD9

Wait for recovery to finish.

```asm
; Source    M   X   Instruction       Interpretation
02:BBD9   8   8   JSL $08C673       ; Advance script four.
02:BBDD   8   8   LDA $0F
02:BBDF   8   8   BPL $02:BBEF      ; Marker bit seven must be set.
02:BBE1   8   8   LDA #$02
02:BBE3   8   8   JSL $08C690       ; Select script two.
02:BBE7   8   8   LDA #$0F
02:BBE9   8   8   STA $37           ; Set the delay to fifteen.
02:BBEB   8   8   LDA #$06
02:BBED   8   8   STA $03           ; Select turn step six.
02:BBEF   8   8   RTS
```

### 02:BBF0

Finish the firing cycle.

```asm
; Source    M   X   Instruction       Interpretation
02:BBF0   8   8   DEC $37
02:BBF2   8   8   BNE $02:BC00      ; Nonzero delay still advances the script.
02:BBF4   8   8   JSR $BC44         ; On expiry set retreat speed using the old direction.
02:BBF7   8   8   LDA $11
02:BBF9   8   8   EOR #$40
02:BBFB   8   8   STA $11           ; Toggle the working direction.
02:BBFD   8   8   JMP $BC0D         ; Choose the next walk without advancing the previous script.
```

### 02:BC00

Continue the delay.

```asm
; Source    M   X   Instruction       Interpretation
02:BC00   8   8   JSL $08C673       ; Advance only while the countdown remains nonzero.
02:BC04   8   8   RTS
```

### 00:DB1C

Find an inactive projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Widen the accumulator and indexes without clearing carry.
00:DB1E  16  16   LDX #$1318        ; First low-RAM slot $1318.
00:DB21  16  16   LDA $0000,X       ; The leading word checks both activity and phase.
00:DB24  16  16   BEQ $00:DAFF      ; A zero word returns through the shared success path.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance one $40-byte record.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Retry below $1518 exclusive. The taken branch leaves carry clear.
00:DB31  16  16   SEP #$20          ; Narrow only A.
00:DB33   8  16   LDA #$01          ; All eight slots occupied returns one with Z clear.
00:DB35   8  16   RTL
```

### 00:DAFF

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while keeping X wide and carry unchanged.
00:DB01   8  16   RTL
```

### 00:D15A

Ordinary projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318        ; Start at the same address as the allocator.
00:D15F  16   8   TCD               ; Set D to the selected slot.
00:D160  16   8   SEP #$30          ; Set both registers to byte widths.
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; An inactive byte skips dispatch.
00:D166   8   8   JSR $D1AA         ; Handle the active projectile.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197      ; A global gate can change the path between slots.
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Advance by $40.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Repeat while below $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Projectile ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save integer X and then Y before processing.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear bit seven of +$0E.
00:D1BA   8   8   LDA $0A           ; Read the child ID from D.
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Double the ID for the bank-zero word table.
```

### 00:FADE

Flame projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FADE   8   8   JSL $15FA1F       ; Long call to the ID $0E controller.
00:FAE2   8   8   RTS
```

### 15:FA1F

Initialize a newly allocated flame.

```asm
; Source    M   X   Instruction       Interpretation
15:FA1F   8   8   LDA $01
15:FA21   8   8   BNE $15:FA5A      ; A nonzero phase skips initialization.
15:FA23   8   8   STZ $12           ; Clear +$12.
15:FA25   8   8   LDA $11
15:FA27   8   8   ORA #$30
15:FA29   8   8   STA $11           ; Add bits four and five without replacing the inherited direction.
15:FA2B   8   8   LDA #$03
15:FA2D   8   8   STA $26           ; Set contact value three.
15:FA2F   8   8   STA $27           ; Set HP three.
15:FA31   8   8   STZ $30           ; Clear the response timer.
15:FA33   8   8   STZ $28           ; Clear +$28.
15:FA35   8   8   LDA #$5A
15:FA37   8   8   STA $37           ; Store ninety before the first active visit.
15:FA39   8   8   LDA $0B
15:FA3B   8   8   ASL A             ; Two shifts scale the subtype by four in byte A.
15:FA3C   8   8   ASL A
15:FA3D   8   8   TAX
15:FA3E   8   8   REP #$20
15:FA40  16   8   LDA $F324,X       ; Load the first signed velocity word in the row.
15:FA43  16   8   STA $1A           ; Store native horizontal velocity.
15:FA45  16   8   LDA $F326,X       ; Load the vertical word from the same row.
15:FA48  16   8   STA $1C           ; Store native vertical velocity.
15:FA4A  16   8   LDA #$DF25
15:FA4D  16   8   STA $20           ; Store $DF25 as the contact descriptor address in DBR.
15:FA4F  16   8   SEP #$20
15:FA51   8   8   LDA #$05
15:FA53   8   8   JSL $08C690       ; Start script five.
15:FA57   8   8   INC $01           ; Increment phase and return without moving.
15:FA59   8   8   RTL
```

### 15:FA5A

Cull, age, move and conditionally draw.

```asm
; Source    M   X   Instruction       Interpretation
15:FA5A   8   8   JSL $00D813       ; Test integer coordinates before movement.
15:FA5E   8   8   BCS $15:FA80      ; Out of range clears the slot without advancing the timer.
15:FA60   8   8   DEC $37           ; Decrement before movement.
15:FA62   8   8   BEQ $15:FA80      ; Expire at zero. At most 89 visits reach the movement call.
15:FA64   8   8   JSL $08C673       ; Advance the script.
15:FA68   8   8   JSL $00D9AF       ; Integrate both signed words.
15:FA6C   8   8   JSL $08D752       ; Process contact even on updates that skip drawing.
15:FA70   8   8   LDA $37
15:FA72   8   8   CMP #$1E
15:FA74   8   8   BCS $15:FA7C      ; At 30 or higher always take the draw path.
15:FA76   8   8   LDA $09CC
15:FA79   8   8   LSR A
15:FA7A   8   8   BCC $15:FA59      ; At one through 29 a clear low bit of $09CC returns through $15FA59.
15:FA7C   8   8   JML $00D859       ; Tail-call the shared display routine.
```

### 15:FA80

Retire a flame.

```asm
; Source    M   X   Instruction       Interpretation
15:FA80   8   8   JML $00DB67       ; Use the projectile-specific clearing entry.
```

### 00:DB67

Clear projectile state.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the leading activity and phase pair.
00:DB6B  16   8   STZ $02           ; Clear the next two state bytes.
00:DB6D  16   8   STZ $0E           ; Clear the pair at +$0E.
00:DB6F  16   8   STZ $2C           ; Clear the pair at +$2C. Fraction bytes +$04 and +$07 are untouched here.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Camera range check used by both body and flame.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from integer X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Add 64 modulo 65536.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Unsigned result at least 384 fails before the Y test.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y from integer Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Add 64 to the Y difference.
00:D82E  16   8   CMP #$0160        ; Unsigned result at least 352 also fails.
00:D831  16   8   SEP #$20          ; Narrow A without changing the comparison carry.
00:D833   8   8   RTL
```

### 00:D9AF

Integrate projectile position with eight fractional bits.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Update the low sixteen bits of X.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; A negative horizontal speed requires a high-byte sign extension.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Propagate the low-word carry.
00:D9C3   8   8   STA $06           ; Commit X high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract native vertical speed from the low Y word.
00:D9CC  16   8   STA $07           ; Commit the new low word.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000         ; Clear the high-byte sign extension in absolute scratch.
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Skip decrement for nonnegative velocity.
00:D9D7   8   8   DEC $0000         ; Negative velocity supplies $FF.
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate borrow through the Y high byte.
00:D9DF   8   8   STA $09           ; Commit Y high byte.
00:D9E1   8   8   PLP               ; Restore caller flags including widths.
```

### 00:D9E2

Return to flame contact handling.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return with the byte widths saved at entry.
```

### 08:D752

Shared contact entry used after projectile movement.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen indexes for the candidate address.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero HP byte bypasses contact.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; An inactive contact byte also skips the comparison.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Nonzero global inhibits the normal path.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Route to another candidate under the first player-state test.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; The second test can also divert this check.
08:D76B   8  16   LDX #$09D8        ; Use the player slot as the usual candidate.
08:D76E   8  16   JSL $08D865       ; Test the current actor descriptor against the candidate.
08:D772   8  16   BCC $08:D795      ; No intersection leaves the ordinary path.
08:D774   8  16   JMP $D963         ; A hit reaches separate response handling.
```

### 08:D89B

Descriptor selection in the nonzero overlap path.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X       ; Select the candidate word in Y.
08:D89E   8  16   LDX $20           ; Select the receiver word in X, $DF25 for the new flame.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Switch direct page to temporary low memory.
08:D8A5   8  16   LDA $0002,X       ; Read receiver horizontal extent, four for the flame.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00           ; Store the sum with the candidate extent.
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Read vertical extent, also four for the flame.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02           ; Store the second sum.
08:D8B9   8  16   STZ $03           ; Zero extend the byte sum.
```

### 08:D8D7

Resolve the receiver horizontal center.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; Load the first byte of the receiver descriptor by masking the word read.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5      ; A positive value requires no sign extension.
08:D8E2  16  16   ORA #$FF00        ; With $FF the receiver displacement is minus one.
08:D8E5  16  16   BIT $08           ; Test the saved receiver direction bit six at scratch $09 via word BIT.
08:D8E7  16  16   BVC $08:D8ED      ; Clear keeps minus one. Set negates to plus one.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C           ; Add to the integer receiver X coordinate.
```

### 08:D925

Resolve the receiver vertical center.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; Use the second byte. For the flame this is zero.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933      ; Skip sign extension when the high bit is clear.
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E           ; Add to the receiver integer Y coordinate without mirroring.
```

## Sources

- `docs/enemies/native/review/X2-Morgun.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Tests/X2MorgunReviewTests.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- Static review only. The six placed records establish neither runtime admission nor simultaneous activation. Existing X2MorgunReviewTests enter the last preparation step directly and verify the first two muzzle positions. Later markers, prior slot contents and uninterrupted scenes need a trace.
- FireOne tests global entity pressure against MAX_ENTITIES minus eight. The ROM scans eight dedicated records for a zero leading word. These conditions need not agree. ThinkOriginalControl in MorgunFlame has a matching countdown and late visibility rule. The managed host may add its own culling outside that method.
- The four bytes at $06DF25 are FF 00 04 04. The receiver code at $08D8D7 and $08D925 interprets the first two as signed X and Y. The resulting center is (-1,0), or (+1,0) with bit $40. The managed box (-4,-5,8,8) centers at (0,-1) even after horizontal mirroring. This is a static one-pixel offset on both axes before any engine collision conventions. Contact results were not measured.
- The body re-applies +$33 with TSB before each active step. Check any external writes to that saved byte when comparing turns. The high selector and muzzle tables have adjacent data, with no bounds check in the consumers. No claim is made that a third release or arbitrary selector occurs.
