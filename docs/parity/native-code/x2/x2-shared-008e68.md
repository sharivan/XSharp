# X2 — Demo load order, initial seed and ninth camera sample

Entry `$00:8E68` at file offset `$000E68` in the unheadered image. On playback phase zero the indexed handler at $00:8E64 tests D+$3C. A zero byte reaches this setup with D=0, DBR=$06, M8/X8 and binary arithmetic. The Cx4 call, register write, two VRAM clears and first list precede the demo state reset and RNG seed. A second list and the level setup lead to eight camera samples ending exactly at the target. Only a ninth increment passes it. The path at $00:8EE8 (file $000EE8) then uses a temporary player direct page, loads the chosen checkpoint and enters phase two with a fresh substate. A.low=2, M8/X8, D=0, N=Z=0 on RTS. The final STZ does not set Z.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cx4 I/O | $7F4C | 1 | Byte set after the relocated register wrapper. | `00:8E72` |
| WRAM | $7F:8400 | 1 | Demo control byte reset before the seed copy. | `00:8E8E` |
| WRAM | $7F:8406 | 2 | Saved seed for the playback run. | `00:8E94` |
| Low WRAM | $09D6 | 2 | Active RNG word. This address lies just below the reset range starting at $09D8. | `00:8E98` |
| Player at $09D8 | +$05 | 2 | Horizontal position via the checkpoint helper after changing D. | `00:8EE9`, `00:8EEC`, `00:8EED` |
| Player at $09D8 | +$08 | 2 | Vertical position from the same table row. | `00:8EED` |
| Player at $09D8 | +$64 | 1 | First checkpoint-specific byte. | `00:8EED` |
| Player at $09D8 | +$69 | 1 | Second checkpoint-specific byte. | `00:8EED` |
| D | $3B | 2 | Playback phase and substate bytes in the system direct page. | `00:8EF4`, `00:8EF6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8E6D` | `86 26 7E` | encoded | `7E:2686` | `00:8E6C` | Use the copied register wrapper with X=0. It writes $7F4D, $7F4E and $7F48 while polling the ready bit. |
| `00:8E87` | `CD 86` | `00` | `00:86CD` | `00:8E86` | Refresh object staging and suspend. |
| `00:8E8A` | `5F 81` | `00` | `00:815F` | `00:8E89` | Additional one-count suspension. |
| `00:8EA0` | `B6 AF` | `00` | `00:AFB6` | `00:8E9F` | Submit list $2A with byte indexes. |
| `00:8EA3` | `5F 81` | `00` | `00:815F` | `00:8EA2` | Yield before the level-setup calls and the camera seed. |
| `00:8EEE` | `5B E6 00` | encoded | `00:E65B` | `00:8EED` | Stage and checkpoint select the record. The loader writes words +5 and +8 and bytes +$64 and +$69. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8E68

Once per initial phase-zero setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8E68   8   8   LDA #$02          ; Byte argument two.
00:8E6A   8   8   LDX #$00
00:8E6C   8   8   JSL $7E2686       ; Use the copied register wrapper with X=0. It writes $7F4D, $7F4E and $7F48 while polling the ready bit.
00:8E70   8   8   LDA #$01
00:8E72   8   8   STA $7F4C         ; Set $7F4C after the wrapper returns. $8E75 increments the substate before the two clears.
```

### 00:8E86

Resume after list $20.

```asm
; Source    M   X   Instruction       Interpretation
00:8E86   8   8   JSR $86CD         ; Refresh object staging and suspend.
00:8E89   8   8   JSR $815F         ; Additional one-count suspension.
00:8E8C   8   8   LDA #$00
00:8E8E   8   8   STA $7F8400       ; Zero the demo control byte.
00:8E92   8   8   REP #$20          ; Widen A only.
00:8E94  16   8   LDA $7F8406       ; Read the long seed word, little-endian.
00:8E98  16   8   STA $09D6         ; Seed the active RNG before the second list.
00:8E9B  16   8   SEP #$20
00:8E9D   8   8   LDY #$2A
00:8E9F   8   8   JSR $AFB6         ; Submit list $2A with byte indexes.
00:8EA2   8   8   JSR $815F         ; Yield before the level-setup calls and the camera seed.
```

### 00:8EE8

Completed camera sweep, after the target is restored to both Y fields.

```asm
; Source    M   X   Instruction       Interpretation
00:8EE8   8   8   PHD               ; Save system D.
00:8EE9   8   8   PEA $09D8
00:8EEC   8   8   PLD               ; Use player base $09D8 as D.
00:8EED   8   8   JSL $00E65B       ; Stage and checkpoint select the record. The loader writes words +5 and +8 and bytes +$64 and +$69.
00:8EF1   8   8   PLD               ; Restore system D before changing phases.
00:8EF2   8   8   LDA #$02
00:8EF4   8   8   STA $3B           ; Next handler displacement two.
00:8EF6   8   8   STZ $3C           ; Initialize its substate to zero.
00:8EF8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-shared-0087af.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `tools/parity/test_x2_bank00_playback.py`
- `tools/parity/test_x2_demo_route.py`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/native_attract_inputs.py`
- `docs/parity/native-attract-inputs/x2.md`
- `docs/parity/native-code/x2/x2-shared-008ef9.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-06.md`

## Open questions

- The first regression loads the real Cx4 wrappers, exercises both VRAM clears and intercepts lists and waits. A marker value three and old seed $FA00 survive to list $20. List $2A sees zero and $634B. The second regression supplies camera targets including $0000, $FFF0 and $8000, stops before each scanner tail and checks all eight arrivals plus the ninth visit. The real checkpoint table yields different player positions for two stage-one points.
- CameraEventScanner.Step on its initial call requests ten columns of height 288 at Y−32. These setup calls move current Y from target minus 256 through eight steps of 32 before setting the checkpoint fields. The existing proximity review derives the covered bands. Reconcile scanner initialization separately from checkpoint selection before drawing conclusions about placement differences.
- BizHawkStart extracts 8 KiB of low WRAM for X2. The active $09D6 seed is included, but the original $7F:8406 source lies outside it. Confirm timing of the demo metadata copy, scanner side effects, list completion and any competing seed writer in a full scene.
- The integrated regression numbers visits to $00:8E21 from zero. Visit zero includes PHB at $00:8C2C (file $000C2C), selector zero, 1,024 MVN iterations, then stage zero and checkpoint two. It inherits $09CC=228 and $09D6=3835. The first loader visit (1) installs seed $8EEE, clears the previous $D6 word, sets $1F18=1 and places the camera at (7168,−256). The incoming $1FB5=0 allows the 512 descending word clears at $00:DB7F from $7E:FE00 to $7E:FA02 before $00:9D67. Both 1 and $80 bypass these writes.
- Visits 2–9 advance camera Y in steps of 32 to zero. Visit 10 reaches $00:E65B with player position (7304,0) on return. Visit 11 sets HP=16 and admits the READY actor at $1CF8. Its 164 visits to $01:EABF end at visit 175 with $3B=4 and $1F39=1. The inherited $7F:8401 count and $7F:8402 saved seed retain their supplied values until the first input-reader call on visit 176. That visit runs $00:E28B, $08:CB42, $00:CE73, $00:DC50, $00:9F3E and $00:D25A in order. It ends with logic clock 94, saved seed $8EEE and live seed $AC9A. At visit 201 the clock is 119, the live seed is $9DF7 and the player and camera are at (7304,192) and (7168,64).
- A separate terminal control loads the same stream, initializes its reader once and supplies a final cursor with one count left. Phase four restores $8EEE and the subsequent RNG step leaves $AC9A. With clock $FF before this visit, the actor pass leaves zero. Playback state four takes priority over both $1F36 bit 7 and zero HP at $00:8FBC. Phase six advances the clock twice, resets $39–$3C, clears the two task heads through $00:81B6 and reaches $00:8619. The control retains both actor passes with empty pools and omits the player, event scan, $00:9F3E and final OAM submission. It does not claim a continuous CPU run from visit 201 to the terminal cursor.
- The setup test supplies the decoded stage map and a ready device, abstracts queued presentation, timing waits and command submission, and slices the loader around its task boundary. These are dispatch counts. Compare live $09CB and $09CC separately when aligning BizHawkStart data because the loader suspends and does not advance one logical visit per video frame.
