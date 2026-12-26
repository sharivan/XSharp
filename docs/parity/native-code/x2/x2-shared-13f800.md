# X2 — Boot Cx4 diagnostic, second-controller selector and completion gate

Entry `$13:F800` at file offset `$09F800` in the unheadered image. The slot-zero path at $00:CE5B reinitializes the cartridge registers and calls here with D=0, DBR=$06, M8/X8 and decimal clear. The first pass wipes nine result bytes. Held B on controller two selects checks 0,1,2,3,4,5,6,7,0. Otherwise it runs 0,1,2,6,7,0. Both paths finish via a separate terminal handler. Each main dispatch yields once, including initialization and completion. The main loop alone requests 11 and 8 scheduler counts respectively. The nine detailed labels add one each before their checks. Detailed mode always requests acknowledgement. Ordinary mode needs it when any of eight checked status bytes is nonzero. One rising edge on either controller releases the gate. Cleanup leaves the status bytes for inspection and clears the local dispatch state. RTL returns M8/X8. N and Z depend on the final $D6 read or input OR. The caller resets X and Y to one before fading.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00AC | 2 | Port one rising input bits sampled after the result display. | `13:F823`, `13:F825` |
| Low WRAM | $00AE | 2 | Port two held word. Only bit 15 selects detailed checks. | `13:F856`, `13:F859` |
| Low WRAM | $00B2 | 2 | Port two rising input bits. Both words can acknowledge the result independently. | `13:F827`, `13:F829` |
| D | $D0 | 1 | Primary table byte offset in bank $13. Values zero, two and four. | `13:F800`, `13:F80C`, `13:F86B`, `13:F835` |
| D | $D1 | 1 | Secondary table byte offset. Each completed test advances by two. | `13:F802`, `13:F86E`, `13:F887`, `13:F837` |
| D | $D6 | 1 | Zero continues, one returns, $FF requests acknowledgement. | `13:F80A`, `13:F817`, `13:F8A1`, `13:F8A6`, `13:F8B1`, `13:F845` |
| D | $D8 | 1 | Current test identifier for the report writer. | `13:F806`, `13:F841` |
| D | $DA | 1 | Detailed display and test selection. | `13:F808`, `13:F85D`, `13:F89B`, `13:F843` |
| Low WRAM | $1F53 | 9 | Cleared on initialization. The terminal loop consumes the first eight bytes only. | `13:F850`, `13:F8AA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:F848` | `4E F8` | `13` | `13:F84E` | `13:F80E` | Initialize and select a route. |
| `13:F84A` | `6E F8` | `13` | `13:F86E` | `13:F80E` | Detailed route with a tail dispatch. |
| `13:F84C` | `87 F8` | `13` | `13:F887` | `13:F80E` | Short route with a nested call. |
| `13:F873` | `B7 F8` | `13` | `13:F8B7` | `13:F870` | Test 0 at displacement 0. |
| `13:F875` | `E9 F8` | `13` | `13:F8E9` | `13:F870` | Test 1 at displacement 2. |
| `13:F877` | `2F F9` | `13` | `13:F92F` | `13:F870` | Test 2 at displacement 4. |
| `13:F879` | `6E F9` | `13` | `13:F96E` | `13:F870` | Test 3 at displacement 6. |
| `13:F87B` | `85 F9` | `13` | `13:F985` | `13:F870` | Test 4 at displacement 8. |
| `13:F87D` | `9C F9` | `13` | `13:F99C` | `13:F870` | Test 5 at displacement 10. |
| `13:F87F` | `EF F9` | `13` | `13:F9EF` | `13:F870` | Test 6 at displacement 12. |
| `13:F881` | `1F FA` | `13` | `13:FA1F` | `13:F870` | Test 7 at displacement 14. |
| `13:F883` | `B7 F8` | `13` | `13:F8B7` | `13:F870` | Test 0 at displacement 16. |
| `13:F885` | `9B F8` | `13` | `13:F89B` | `13:F870` | Finalize the sequence. |
| `13:F88D` | `B7 F8` | `13` | `13:F8B7` | `13:F889` | Test 0 at displacement 0. |
| `13:F88F` | `E9 F8` | `13` | `13:F8E9` | `13:F889` | Test 1 at displacement 2. |
| `13:F891` | `2F F9` | `13` | `13:F92F` | `13:F889` | Test 2 at displacement 4. |
| `13:F893` | `EF F9` | `13` | `13:F9EF` | `13:F889` | Test 6 at displacement 6. |
| `13:F895` | `1F FA` | `13` | `13:FA1F` | `13:F889` | Test 7 at displacement 8. |
| `13:F897` | `B7 F8` | `13` | `13:F8B7` | `13:F889` | Test 0 at displacement 10. |
| `13:F899` | `9B F8` | `13` | `13:F89B` | `13:F889` | Finalize the sequence. |
| `00:CE5C` | `BE 80 00` | encoded | `00:80BE` | `00:CE5B` | Rewrite the ten register bytes later checked against $06:A2F6, plus $7F4C. |
| `00:CE60` | `00 F8 13` | encoded | `13:F800` | `00:CE5F` | Wait for the diagnostic to return. $CE63 then selects a one-count, one-level descending ramp. |
| `13:F814` | `80 81 00` | encoded | `00:8180` | `13:F813` | Request a single scheduler count regardless of completion. |
| `13:F820` | `65 86 00` | encoded | `00:8665` | `13:F81F` | Select text command $54 once. |
| `13:F830` | `80 81 00` | encoded | `00:8180` | `13:F82F` | No edge. Request one more count. |
| `13:F862` | `65 86 00` | encoded | `00:8665` | `13:F861` | Select the diagnostic heading. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CE5B

Between the two custom ramps in $00:CE54.

```asm
; Source    M   X   Instruction       Interpretation
00:CE5B   8   8   JSL $0080BE       ; Rewrite the ten register bytes later checked against $06:A2F6, plus $7F4C.
00:CE5F   8   8   JSL $13F800       ; Wait for the diagnostic to return. $CE63 then selects a one-count, one-level descending ramp.
```

### 13:F800

Initialize local state and poll the status after every dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:F800   8   8   STZ $D0           ; Primary byte offset begins at zero.
13:F802   8   8   STZ $D1           ; Secondary byte offset begins at zero.
13:F804   8   8   STZ $D2
13:F806   8   8   STZ $D8
13:F808   8   8   STZ $DA           ; Detailed report flag is clear until the pad test.
13:F80A   8   8   STZ $D6
13:F80C   8   8   LDX $D0           ; Read a byte displacement. Table words use program bank $13.
13:F80E   8   8   JSR ($F848,X)     ; JSR adds a two-byte return frame for the selected state.
13:F811   8   8   LDA #$01
13:F813   8   8   JSL $008180       ; Request a single scheduler count regardless of completion.
13:F817   8   8   LDA $D6           ; Read the completion flag after resumption.
13:F819   8   8   BEQ $13:F80C      ; Zero repeats the dispatch.
13:F81B   8   8   BPL $13:F835      ; Positive goes directly to cleanup. Negative requests acknowledgement.
```

### 13:F81D

Detailed result or detected error.

```asm
; Source    M   X   Instruction       Interpretation
13:F81D   8   8   LDA #$54
13:F81F   8   8   JSL $008665       ; Select text command $54 once.
13:F823   8   8   LDA $AC           ; Combine both bytes of controller one rising edges.
13:F825   8   8   ORA $AD
13:F827   8   8   ORA $B2           ; Include both bytes of controller two rising edges.
13:F829   8   8   ORA $B3
13:F82B   8   8   BNE $13:F835      ; Any nonzero combined byte releases the wait.
13:F82D   8   8   LDA #$01
13:F82F   8   8   JSL $008180       ; No edge. Request one more count.
13:F833   8   8   BRA $13:F823      ; Retry the OR without redisplaying the label.
```

### 13:F835

Release local diagnostic state.

```asm
; Source    M   X   Instruction       Interpretation
13:F835   8   8   STZ $D0           ; Clear $D0..D5, including scratch bytes also owned by following scenes.
13:F837   8   8   STZ $D1
13:F839   8   8   STZ $D2
13:F83B   8   8   STZ $D3
13:F83D   8   8   STZ $D4
13:F83F   8   8   STZ $D5
13:F841   8   8   STZ $D8           ; Clear current test, detailed flag and completion.
13:F843   8   8   STZ $DA
13:F845   8   8   STZ $D6
13:F847   8   8   RTL               ; Return to the caller with result bytes intact. STZ has left condition flags unchanged.
```

### 13:F84E

First visit, selected by the first primary pointer.

```asm
; Source    M   X   Instruction       Interpretation
13:F84E   8   8   LDX #$08          ; Count down through indices eight to zero.
13:F850   8   8   STZ $1F53,X       ; Clear one additional byte beyond the eight result fields.
13:F853   8   8   DEX
13:F854   8   8   BPL $13:F850
13:F856   8   8   LDA $00AF         ; Port two held high byte. Its producer is the interrupt poll at $08:85C2 in the source image.
13:F859   8   8   BIT #$80          ; Immediate BIT sets Z from held B, bit 15 of the complete word.
13:F85B   8   8   BEQ $13:F869      ; Clear selects the short route.
13:F85D   8   8   INC $DA           ; Flag detailed reporting before text setup.
13:F85F   8   8   LDA #$4B
13:F861   8   8   JSL $008665       ; Select the diagnostic heading.
13:F865   8   8   LDA #$02
13:F867   8   8   BRA $13:F86B      ; Choose detailed state at displacement two.
```

### 13:F869

Choose the next primary state.

```asm
; Source    M   X   Instruction       Interpretation
13:F869   8   8   LDA #$04          ; Short sequence displacement four.
13:F86B   8   8   STA $D0           ; Store the displacement and return to the mandatory yield.
13:F86D   8   8   RTS
```

### 13:F86E

Detailed sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:F86E   8   8   LDX $D1           ; Even displacement 0..18.
13:F870   8   8   JMP ($F873,X)     ; Tail jump through bank $13. The selected handler returns to $F811.
```

### 13:F887

Short sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:F887   8   8   LDX $D1           ; Even displacement 0..12.
13:F889   8   8   JSR ($F88D,X)     ; Second near-call frame. The selected handler returns to $F88C.
13:F88C   8   8   RTS               ; Pop the original primary dispatch frame too.
```

### 13:F89B

Detailed terminal state.

```asm
; Source    M   X   Instruction       Interpretation
13:F89B   8   8   LDA $DA           ; Test the flag saved at initialization.
13:F89D   8   8   BEQ $13:F8A4      ; The short route must inspect results first.
13:F89F   8   8   LDA #$FF
13:F8A1   8   8   STA $D6           ; Any detailed run terminates with a negative request.
13:F8A3   8   8   RTS
```

### 13:F8A4

Short terminal state.

```asm
; Source    M   X   Instruction       Interpretation
13:F8A4   8   8   LDA #$01
13:F8A6   8   8   STA $D6           ; Start with positive completion.
13:F8A8   8   8   LDX #$07
13:F8AA   8   8   LDA $1F53,X       ; Scan $1F5A down to $1F53.
13:F8AD   8   8   BEQ $13:F8B3
13:F8AF   8   8   LDA #$FF
13:F8B1   8   8   STA $D6           ; A nonzero byte changes the request to $FF. Later zeroes leave it set.
13:F8B3   8   8   DEX
13:F8B4   8   8   BPL $13:F8AA      ; Always check all eight bytes.
13:F8B6   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `XSharpShared/Engine/Parity/X2Cx4Geometry.cs`
- `XSharp/Engine/Demos/Bk2MovieFile.cs`
- `XSharp.Tests/DemoMovieTests.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression checks the first dispatch with both held words varied independently, all 17 secondary pointer selections and the 2-byte stack-depth difference. A separate terminal probe accepts an edge in each of the four bytes, checks failure slots zero and seven and shows that slot eight alone has no effect. The outer return test advances to the short terminal state at the first simulated yield. Handler timings and compounded scheduler latency are outside this test.
- Bk2MovieFile.Schema permits unused P2 columns, but ReadInput rejects an active P2 control. DemoMovieTests.ActiveSecondPlayerIsRejectedExplicitly verifies the intended restriction with P2 A. The ROM probe independently uses P2 B, bit 15 at $00AE. A player-one BK2 stream cannot select this detailed route or reproduce a P2-only acknowledgement.
- The main dispatch offsets and flag order apply to this X2 revision. Verify the pad sample seen on the first visit and the duration of diagnostic waits on hardware. X1 and X3 do not inherit these offsets by assumption.
