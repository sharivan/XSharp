# X2 — Tracked health updates, partial segments and the common return

Entry `$00:D7E6` at file offset `$0057E6` in the unheadered image. The branch target is the common RTS of the tracked HUD update, reached immediately when the selected actor has a clean health byte. The existing $00:D6E5 dispatch supplies D=0, DBR=$06, byte A, word indexes and binary arithmetic. Initialization marks +$27 dirty and falls into the same writer used by mode two. An update consumes bit seven. For each tested value zero through 32 it emits six pairs of Y and tile bytes, starting at offset four and ending at $18 within the area based at $6040. A final empty segment at Y=16 precedes the cap at Y=0 even when the remaining empty count is divisible by eight. The low seven health bits are not clamped to 32.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F1F | 2 | Tracked actor direct-page address. Here Y indexes the record. | `00:D6E5`, `00:D73D`, `00:D748`, `00:D7F8`, `00:D7FB` |
| Low WRAM | $1F21 | 1 | Even selector zero through eight. | `00:D6F7`, `00:D7F5`, `00:D80F` |
| Tracked actor | +$27 | 1 | Bit seven requests an update. Low seven bits supply health. | `00:D740`, `00:D745`, `00:D74B`, `00:D796`, `00:D79B`, `00:D7A1` |
| Direct page zero | $00 | 1 | Remaining active or empty units, then twice the negative residual. | `00:D755`, `00:D765`, `00:D77E`, `00:D7A4`, `00:D7AB`, `00:D7C4` |
| Direct page zero | $01 | 1 | Current component Y in pixels. | `00:D759`, `00:D771`, `00:D78B`, `00:D7B7`, `00:D7D1`, `00:D7DC` |
| C4 area at $6040 + X | +$00 | 4 | Initial X, Y, tile and attribute record. Eight entries are initialized. | `00:D718`, `00:D71D`, `00:D722`, `00:D727` |
| C4 area at $6040 + X | +$01 | 1 | Y for the icon, active segments, empty segments or cap. | `00:D735`, `00:D76B`, `00:D785`, `00:D7B1`, `00:D7CB`, `00:D7DE` |
| C4 area at $6040 + X | +$02 | 1 | Tile value for each component. | `00:D73A`, `00:D775`, `00:D78F`, `00:D7BB`, `00:D7D5`, `00:D7E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D6FE` | `08 D7` | `00` | `00:D708` | `00:D6FB` | Initialize and force a redraw. |
| `00:D700` | `48 D7` | `00` | `00:D748` | `00:D6FB` | Consume a pending update only. |
| `00:D702` | `E7 D7` | `00` | `00:D7E7` | `00:D6FB` | Hide and release the tracked actor. |
| `00:D704` | `FF D7` | `00` | `00:D7FF` | `00:D6FB` | Hide but retain the actor. |
| `00:D706` | `E4 D6` | `00` | `00:D6E4` | `00:D6FB` | Hold without repainting. |
| `00:D751` | `E6 D7` | `00` | `00:D7E6` | `00:D750` | Return through $D7E6 with the clean value in A and Y still naming the actor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D6E4

No-reservation null return and the mode-eight hold target.

```asm
; Source    M   X   Instruction       Interpretation
00:D6E4   8  16   RTS               ; Return without tracked component writes. A nonnull hold still reserved the region in the dispatcher.
```

### 00:D6E5

Existing tracking dispatch, shown for its index convention.

```asm
; Source    M   X   Instruction       Interpretation
00:D6E5   8  16   LDX $1F1F         ; Read the complete two-byte tracked actor address.
00:D6E8   8  16   BEQ $00:D6E4      ; A null pointer bypasses reservation.
00:D6EA   8  16   LDA #$18
00:D6EC   8  16   STA $E4           ; Reserve 24 entries with six high-table bytes.
00:D6EE   8  16   STZ $E5
00:D6F0   8  16   LDA #$06
00:D6F2   8  16   STA $E6
00:D6F4   8  16   LDA #$00
00:D6F6   8  16   XBA               ; Clear the hidden accumulator high byte before TAX.
00:D6F7   8  16   LDA $1F21
00:D6FA   8  16   TAX
00:D6FB   8  16   JMP ($D6FE,X)     ; Jump through five program-bank words using an unscaled byte offset.
```

### 00:D708

Initialization falls into the tracking test.

```asm
; Source    M   X   Instruction       Interpretation
00:D708   8  16   LDA #$AA          ; Set three bytes beginning at $6203 to $AA.
00:D70A   8  16   STA $6203
00:D70D   8  16   STA $6204
00:D710   8  16   STA $6205
00:D713   8  16   LDX #$0000        ; Start the eight-entry initialization at offset zero.
00:D716   8  16   LDA #$E8
00:D718   8  16   STA $6040,X       ; Write X=$E8, Y=$E0, tile $80 and attribute $34.
00:D71B   8  16   LDA #$E0
00:D71D   8  16   STA $6041,X
00:D720   8  16   LDA #$80
00:D722   8  16   STA $6042,X
00:D725   8  16   LDA #$34
00:D727   8  16   STA $6043,X
00:D72A   8  16   INX
00:D72B   8  16   INX
00:D72C   8  16   INX
00:D72D   8  16   INX
00:D72E   8  16   CPX #$0020        ; Advance four bytes per entry up to offset $1C inclusive.
00:D731   8  16   BNE $00:D716
00:D733   8  16   LDA #$50
00:D735   8  16   STA $6041         ; Override record zero Y with $50.
00:D738   8  16   LDA #$AA
00:D73A   8  16   STA $6042         ; Set its tile to $AA.
00:D73D   8  16   LDY $1F1F         ; Y now addresses the tracked actor through the low mirror.
00:D740   8  16   LDA $0027,Y
00:D743   8  16   ORA #$80
00:D745   8  16   STA $0027,Y       ; Set the dirty bit of its health byte.
00:D748   8  16   LDY $1F1F         ; Mode two enters here directly and can skip an update.
00:D74B   8  16   LDA $0027,Y
00:D74E   8  16   BMI $00:D753      ; The sign bit admits a redraw.
00:D750   8  16   JMP $D7E6         ; Return through $D7E6 with the clean value in A and Y still naming the actor.
```

### 00:D753

Full active segments.

```asm
; Source    M   X   Instruction       Interpretation
00:D753   8  16   AND #$7F          ; Keep seven health bits in byte arithmetic.
00:D755   8  16   STA $00
00:D757   8  16   LDA #$40
00:D759   8  16   STA $01           ; Start the vertical position at 64.
00:D75B   8  16   LDX #$0004        ; Skip the first record. X is a word byte offset.
00:D75E   8  16   LDA $00
00:D760   8  16   BEQ $00:D796      ; An exact zero suppresses the partial active segment.
00:D762   8  16   SEC
00:D763   8  16   SBC #$08
00:D765   8  16   STA $00
00:D767   8  16   BMI $00:D77E      ; A deficit after subtracting eight selects the partial segment.
00:D769   8  16   LDA $01
00:D76B   8  16   STA $6041,X       ; Write the current vertical position.
00:D76E   8  16   SEC
00:D76F   8  16   SBC #$10
00:D771   8  16   STA $01           ; Advance up sixteen pixels for eight points.
00:D773   8  16   LDA #$80
00:D775   8  16   STA $6042,X       ; Set the active tile. X and attributes remain from initialization.
00:D778   8  16   INX
00:D779   8  16   INX
00:D77A   8  16   INX
00:D77B   8  16   INX
00:D77C   8  16   BRA $00:D75E      ; Continue at the next four-byte record.
```

### 00:D77E

Partial active segment and full empty segments.

```asm
; Source    M   X   Instruction       Interpretation
00:D77E   8  16   ASL $00           ; Double the negative residual in byte arithmetic.
00:D780   8  16   LDA $01
00:D782   8  16   SEC
00:D783   8  16   SBC $00           ; Subtract the doubled residual to position the partial segment lower.
00:D785   8  16   STA $6041,X
00:D788   8  16   SEC
00:D789   8  16   SBC #$10
00:D78B   8  16   STA $01           ; The next position equals 64 minus twice the original health for ordinary inputs.
00:D78D   8  16   LDA #$80
00:D78F   8  16   STA $6042,X       ; Use the same tile as a full active segment.
00:D792   8  16   INX
00:D793   8  16   INX
00:D794   8  16   INX
00:D795   8  16   INX
00:D796   8  16   LDA $0027,Y       ; Reload the actor health after active writes.
00:D799   8  16   AND #$7F
00:D79B   8  16   STA $0027,Y       ; Acknowledge the update by clearing bit seven in memory.
00:D79E   8  16   LDA #$20
00:D7A0   8  16   SEC
00:D7A1   8  16   SBC $0027,Y       ; Compute the empty count as 32 minus health.
00:D7A4   8  16   STA $00
00:D7A6   8  16   LDA $00
00:D7A8   8  16   SEC
00:D7A9   8  16   SBC #$08          ; Subtract eight even when this count is zero.
00:D7AB   8  16   STA $00
00:D7AD   8  16   BMI $00:D7C4      ; A negative result always enters the final empty path.
00:D7AF   8  16   LDA $01
00:D7B1   8  16   STA $6041,X       ; Write full empty positions at sixteen-pixel steps.
00:D7B4   8  16   SEC
00:D7B5   8  16   SBC #$10
00:D7B7   8  16   STA $01
00:D7B9   8  16   LDA #$82
00:D7BB   8  16   STA $6042,X       ; Use the empty tile.
00:D7BE   8  16   INX
00:D7BF   8  16   INX
00:D7C0   8  16   INX
00:D7C1   8  16   INX
00:D7C2   8  16   BRA $00:D7A6      ; Advance four bytes and repeat.
```

### 00:D7C4

The final empty segment and cap share the exit with the clean branch.

```asm
; Source    M   X   Instruction       Interpretation
00:D7C4   8  16   ASL $00           ; The residual is negative even when the original empty count was zero.
00:D7C6   8  16   LDA $01
00:D7C8   8  16   SEC
00:D7C9   8  16   SBC $00           ; Correct the last position using twice that residual.
00:D7CB   8  16   STA $6041,X       ; For health zero through 32 this position is always 16.
00:D7CE   8  16   SEC
00:D7CF   8  16   SBC #$10
00:D7D1   8  16   STA $01           ; The next Y is zero for the reviewed range.
00:D7D3   8  16   LDA #$82
00:D7D5   8  16   STA $6042,X       ; Emit one more empty segment, including at full health.
00:D7D8   8  16   INX
00:D7D9   8  16   INX
00:D7DA   8  16   INX
00:D7DB   8  16   INX
00:D7DC   8  16   LDA $01
00:D7DE   8  16   STA $6041,X       ; Write the cap position without another countdown.
00:D7E1   8  16   LDA #$84
00:D7E3   8  16   STA $6042,X       ; The updated path finishes with A=$84, N set and Z clear.
00:D7E6   8  16   RTS               ; RTS leaves Y on the tracked actor. X=$18 on a normal redraw, two on the clean mode-two exit.
```

### 00:D7E7

Existing mode-four release. Seven positions are hidden.

```asm
; Source    M   X   Instruction       Interpretation
00:D7E7   8  16   LDX #$0018        ; Begin at offset $18 and walk back to zero.
00:D7EA   8  16   LDA #$E0
00:D7EC   8  16   STA $6041,X       ; Post Y=$E0.
00:D7EF   8  16   DEX
00:D7F0   8  16   DEX
00:D7F1   8  16   DEX
00:D7F2   8  16   DEX
00:D7F3   8  16   BPL $00:D7EA
00:D7F5   8  16   STZ $1F21         ; Clear the selector.
00:D7F8   8  16   STZ $1F1F         ; Clear both bytes of the actor address.
00:D7FB   8  16   STZ $1F20
00:D7FE   8  16   RTS
```

### 00:D7FF

Existing mode-six hold.

```asm
; Source    M   X   Instruction       Interpretation
00:D7FF   8  16   LDX #$0018
00:D802   8  16   LDA #$E0
00:D804   8  16   STA $6041,X       ; Hide the same seven positions.
00:D807   8  16   DEX
00:D808   8  16   DEX
00:D809   8  16   DEX
00:D80A   8  16   DEX
00:D80B   8  16   BPL $00:D802
00:D80D   8  16   LDA #$08
00:D80F   8  16   STA $1F21         ; Keep the pointer and select the inert offset eight.
00:D812   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-0e.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/BossHealthHUD.cs`
- `XSharp/Engine/Entities/HUD/HealthHUD.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- BossHealthHUD.OnPostThink reads Boss.MaxHealth and Boss.Health. HealthHUD scales the middle regions by two pixels per point. The native writer subtracts from fixed 32 and uses overlapping eight-unit components. The same two-pixel scale alone cannot establish per-entry equivalence or which linked actor supplies the value.
- Check all 33 ordinary values, including the extra empty write at exact multiples of eight. In mode two the next visit without bit seven does not update the tracked entries. Initialization writes eight complete records before the six pairs. The tests compare posted bytes only. Device-side OAM generation, clipping and overlap priority remain outside the probe.
- Artificial health 33 reaches offset $1C. A low value of 127 reaches $48, beyond the locally initialized records. Check actual writers and maximum values before classifying this as a reachable overflow. Mode zero does not advance its own selector here.
