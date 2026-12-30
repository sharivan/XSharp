# X2 — Pararoid S-38 center from thirty HP through Buster slot reuse

X2 USA, $08:B7A1 at headerless file offset $0437A1. An every-other-visit fire input from close range yields four triples. Slots fill in ascending order and their owners survive impact, so several requests fail the quota comparison. The tenth ordinary shot takes the last three center HP before either deployment finishes its emergence.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$35 | 1 | Weapons in use, including active impact phases. | `08:B79D`, `08:B7E8` |
| Player direct page | +$67 | 1 | Cap three in both rooms. | `08:B79F` |
| Player direct page | +$59 | 1 | Pending request. | `08:B797`, `08:B7F0`, `08:B834` |
| Weapon indexed by X | +$3C | 1 | Launch index. | `08:B826` |
| Low WRAM | $1F1E | 1 | Selected ID plus one. | `08:B7A3`, `08:B7D0`, `08:B811` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Search the weapon pool. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Resolve the selected shot. |
| `08:B830` | `5A C6` | `08` | `08:C65A` | `08:B82F` | Player firing pose service. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AFDC` | `032FDC` | `08:B817` | 1 | 1 | 1 | 1 | Operand `06:AFDB`, first byte index 1. Ordinary firing gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B79A

D=$09D8. Ground request with DBR=$06.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000         ; Preserve the incoming offset index in scratch.
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67           ; Compare the current weapon count to the observed cap of three.
08:B7A1   8   8   BCS $08:B795      ; Both edges execute. The fourth pulse finds all three slots occupied.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4      ; The current equipment byte is zero.
```

### 08:B795

Quota rejection. X is already eight bits on this branch.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8   8   SEP #$10          ; Also shared by the other firing path with X sixteen.
08:B797   8   8   STZ $59           ; Drop the request, with no new slot.
08:B799   8   8   RTS
```

### 08:B7C4

Search on each accepted pulse.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C4   8   8   JSL $00DB02       ; The service returns Z set and a sixteen-bit slot index.
```

### 00:DB02

Search words at a stride of $40.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Candidate zero is $10D8.
00:DB07  16  16   LDA $0000,X       ; Test both header bytes, including phase.
00:DB0A  16  16   BEQ $00:DAFF      ; First clear word wins.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Advance through $1118 and $1158 in these triples.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; Exclusive pool end. These attacks never exhaust it.
00:DB15  16  16   BCC $00:DB07
```

### 00:DAFF

Successful allocation result.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Select byte A and set Z. X keeps the full address.
00:DB01   8  16   RTL
```

### 08:B7C8

Caller resumes with X sixteen.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; The failed allocation path is outside the sample.
08:B7CA   8  16   JSR $B837         ; Classify the request and publish ID zero.
08:B7CD   8  16   BEQ $08:B832      ; This succeeds even for weapon zero.
08:B7CF   8  16   INC A
08:B7D0   8  16   STA $1F1E         ; Store one plus the selected ID.
08:B7D3   8  16   JSR $C4E9
08:B7D6   8  16   BIT $87
08:B7D8   8  16   BVC $08:B7E4      ; Bit six of the direct-page status is clear.
```

### 08:B7E4

Reserve the slot for a regular shot.

```asm
; Source    M   X   Instruction       Interpretation
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832
08:B7E8   8  16   INC $35           ; Advance the same count used in the earlier cap test.
08:B7EA   8  16   INC $0000,X       ; Set the low header byte to one.
08:B7ED   8  16   STZ $0018,X
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9      ; No auxiliary request byte on this route.
```

### 08:B7F9

Branch target with the default equipment.

```asm
; Source    M   X   Instruction       Interpretation
08:B7F9   8  16   LDY #$0000        ; Default the next slot byte to zero.
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D
```

### 08:B80D

Publish the firing index before returning.

```asm
; Source    M   X   Instruction       Interpretation
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X
08:B811   8  16   LDA $1F1E
08:B814   8  16   AND #$FF
08:B816   8  16   TAY
08:B817   8  16   LDA $AFDB,Y       ; Index one selects a nonzero gate.
08:B81A   8  16   BEQ $08:B832
08:B81C   8  16   LDA #$10
08:B81E   8  16   STA $50           ; Set the player timer to sixteen.
08:B820   8  16   STZ $6F
08:B822   8  16   LDA $0000
08:B825   8  16   ASL A
08:B826   8  16   STA $003C,X       ; Double the supplied index for the launch offsets.
08:B829   8  16   STA $1F44
08:B82C   8  16   LDA $0000
08:B82F   8  16   JSR $C65A
08:B832   8  16   SEP #$10          ; Restore short indexes and consume the request.
08:B834   8   8   STZ $59
08:B836   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-shared-018b09.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `tools/parity/test_x2_pararoid_teardown.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `tools/parity/test_x2_pararoid_full_hp.py`

## Open questions

- Stage 01, independent marker 62 and 118 tests. Start at visit 2197 in the aligned room fixture from test_x2_pararoid_tube. Supply only pad, clock and queue reset thereafter. The scheduler, camera, floor, projectile motion, contacts, ownership and cleanup run continuously. Both deployments start the fight with X at 16, center at 30 and parasite at 36. These tests exclude other room events, the approach through the whole stage and display hardware.
- For markers 62 and 118 respectively, T is the tenth center hit on 2775 and 2541. F is the first free body visit on 3054 and 2821. D is the lethal body hit at F+19.
- Hold right on 2694–2719 and 2463–2486. Pulse $4000 every other visit starting on 2721 and 2488 through T. Relative launches are 0, 2 and 4 plus 14 times the group number 0–3. The first hit follows by 12 or 11 visits. Hits follow the same cadence through the first shot of the last triple. Each reads three at $06:F4C8. The lethal round enters phase six and the chassis receives one.
- Omitting only the initial extra walk yields nine center contacts, three remaining HP and no chassis signal at T+14. This control bounds the measured effect of distance on these pulses. It does not establish a minimum firing interval for other positions.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B94–B98. Source comparison only. The center signal is generated by actual overlaps here. The timing from the last hit depends on the running chassis action, which matters when comparing the fixed disassembly interval in PararoidS38Armor.
