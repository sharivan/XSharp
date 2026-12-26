# X2 — Startup region test and the two reads of the cold-start marker

Entry `$00:81DF` at file offset `$0001DF` in the unheadered image. Slot zero resumes here after submitting list $20 and yielding at $00:81DC. The second list, palette load and both VRAM clears precede the STAT78 read. Bit 4 adds a screen with a 120-count hold and falls through to the same palette load as the clear case. Both routes run the cartridge diagnostic. The first $7E:FFFF check can skip the second screen. The second check always runs and can suppress three transfer requests even after that screen has run. On reset $00:800E clears the marker. The code uses M8/X8, D=0, DBR=$06 and binary arithmetic. The slot and called services must return in those widths. No branch here consumes entry flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| SNES I/O | $213F | 1 | STAT78, region indication in bit four. | `00:8201`, `00:8204`, `00:8206` |
| WRAM | $7E:FFFF | 1 | Marker shared by the optional screen and initial request group. A change to nonzero at either read takes effect immediately. | `00:822D`, `00:8231`, `00:8246`, `00:824A`, `00:8257` |
| WRAM | $7E:FFC7 | 1 | Cleared between requests zero and one. Its later value can change during the header-dependent default copy. | `00:8251` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81E2` | `B6 AF` | `00` | `00:AFB6` | `00:81E1` | Submit the list. Its terminator restores M8 at $B036. |
| `00:81E5` | `5F 81` | `00` | `00:815F` | `00:81E4` | One scheduler count before requesting the palette. |
| `00:81EA` | `11 80 01` | encoded | `01:8011` | `00:81E9` | Select a descriptor with Y=$5E. The two $87AF clears follow. |
| `00:81FF` | `5F 81` | `00` | `00:815F` | `00:81FE` | Explicit extra one-count suspension. |
| `00:820B` | `11 80 01` | encoded | `01:8011` | `00:820A` | Load descriptor $12. $820E selects text $15 before the upward ramp. |
| `00:8227` | `11 80 01` | encoded | `01:8011` | `00:8226` | Load descriptor $12 even after the conditional request. |
| `00:822B` | `54 CE` | `00` | `00:CE54` | `00:822A` | Custom rising ramp, Cx4 setup, $13:F800 diagnostic and descending ramp. |
| `00:8234` | `CD 86` | `00` | `00:86CD` | `00:8233` | Clear object staging and request the refresh. |
| `00:8237` | `5F 81` | `00` | `00:815F` | `00:8236` | Yield again before the screen at $8239. |
| `00:824D` | `7B 83` | `00` | `00:837B` | `00:824C` | A=0 comes from the long load. Y is inherited. A completed $85F7 ramp leaves one. |
| `00:825E` | `7B 83` | `00` | `00:837B` | `00:825D` | Selector one and Y=$F9. Reload both registers for the last transfer. |
| `00:8265` | `7B 83` | `00` | `00:837B` | `00:8264` | Selector two and Y=$F9. On return $8267 writes $FF to both $7E:FFFC and $7E:FFFD. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:81DF

Slot-zero continuation after the first list.

```asm
; Source    M   X   Instruction       Interpretation
00:81DF   8   8   LDY #$2C          ; Select the second list by byte displacement in the DBR table at $F831.
00:81E1   8   8   JSR $AFB6         ; Submit the list. Its terminator restores M8 at $B036.
00:81E4   8   8   JSR $815F         ; One scheduler count before requesting the palette.
00:81E7   8   8   LDY #$5E
00:81E9   8   8   JSL $018011       ; Select a descriptor with Y=$5E. The two $87AF clears follow.
```

### 00:81FE

After TM=$17 and the object refresh at $81FB.

```asm
; Source    M   X   Instruction       Interpretation
00:81FE   8   8   JSR $815F         ; Explicit extra one-count suspension.
00:8201   8   8   LDA $213F         ; Read STAT78 through DBR $06.
00:8204   8   8   BIT #$10          ; Immediate BIT sets Z from A & $10. Other status bits cannot select this path.
00:8206   8   8   BEQ $00:8224      ; The clear path skips the $15 text command and both ramps around the first hold.
00:8208   8   8   LDY #$12
00:820A   8   8   JSL $018011       ; Load descriptor $12. $820E selects text $15 before the upward ramp.
```

### 00:8224

Join both region paths, run the diagnostic, then read the long marker.

```asm
; Source    M   X   Instruction       Interpretation
00:8224   8   8   LDY #$12
00:8226   8   8   JSL $018011       ; Load descriptor $12 even after the conditional request.
00:822A   8   8   JSR $CE54         ; Custom rising ramp, Cx4 setup, $13:F800 diagnostic and descending ramp.
00:822D   8   8   LDA $7EFFFF       ; Full-byte read of the marker at the last byte of bank $7E.
00:8231   8   8   BNE $00:8246      ; Any nonzero byte skips the refresh and the text $06 screen.
00:8233   8   8   JSR $86CD         ; Clear object staging and request the refresh.
00:8236   8   8   JSR $815F         ; Yield again before the screen at $8239.
```

### 00:8246

Second read, followed on zero by three CPU-side requests.

```asm
; Source    M   X   Instruction       Interpretation
00:8246   8   8   LDA $7EFFFF       ; Sample again after the potential hold. The branch tests fresh Z.
00:824A   8   8   BNE $00:8271      ; Nonzero continues with the common fade at $8271.
00:824C   8   8   JSR $837B         ; A=0 comes from the long load. Y is inherited. A completed $85F7 ramp leaves one.
00:824F   8   8   LDA #$00
00:8251   8   8   STA $7EFFC7       ; Clear the high WRAM byte before setting the marker.
00:8255   8   8   LDA #$01
00:8257   8   8   STA $7EFFFF       ; Publish one before calling the service with selector one.
00:825B   8   8   LDY #$F9
00:825D   8   8   JSR $837B         ; Selector one and Y=$F9. Reload both registers for the last transfer.
00:8260   8   8   LDA #$02
00:8262   8   8   LDY #$F9
00:8264   8   8   JSR $837B         ; Selector two and Y=$F9. On return $8267 writes $FF to both $7E:FFFC and $7E:FFFD.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Demos/Bk2MovieFile.cs`
- `tools/parity/test_x2_bank00_boot.py`

## Open questions

- Regression varies all bits of STAT78 around the region bit and tracks both palette requests. It uses the real VRAM clear pair and the real rising ramp with calls for waits, text, palette load, descending ramp and external transfers intercepted. For a cold start, Y=1 from the ramp accompanies selector zero. The two following calls each receive Y=$F9. Injecting a marker change while the second screen holds suppresses all three calls. This checks sensitivity to a change without assuming an interrupt actually makes it.
- BizHawkStart uses an NTSC timing signature and extracts the first 8192 WRAM bytes on its BSNES X2 path. These omit the high marker and cannot by themselves distinguish the two $8246 outcomes. Bk2MovieFile.ReadStartup can label a recording PowerOn. Confirm startup playback and any additional state source before mapping a recording to this point.
- The count of physical display intervals, screen contents, handshake outcome and any other source of a nonzero marker remain unmeasured. The upload calls are control boundaries. No transferred data is needed.
