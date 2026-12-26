# X2 — Optional weapon sequence waits for the last stage table and uses resource A1

Entry `$00:A825` at file offset `$002825` in the unheadered image. The optional call at $00:9A61 enters $A7AC with $1FD4 clear. The phase-zero handler has already reset the working region, installed D=0 and submitted display list $20. It resumes with DBR=$06, M8/X8 and binary arithmetic. Two more lists and three palette calls precede saving the old stage in $0D4E and substituting stage fourteen. The next instructions select resource set zero, reserve scheduler slot $10 and wait at least once. Only after $0040 becomes zero does the program issue a Cx4 request and a CPU command, then reselect D=$0D18 for initialization.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAD | 1 | Original stage overwritten by fourteen. | `00:A854`, `00:A85C` |
| Parent at $0D18 | +$36 | 1 | Saved stage number reused by the later palette tables and player initialization. | `00:A857` |
| Low WRAM | $1F18 | 1 | Set index within the temporary stage. | `00:A85F`, `00:A862` |
| Task header | $0040 | 4 | State, delay and little-endian entry for the resource worker. Only state is polled. | `00:A862`, `00:A868` |
| Device mirror | $7F4C | 1 | Separate request after the WRAM code returns. | `00:A873`, `00:A879` |
| Parent at $0D18 | +$05 | 2 | Initial integer X. | `00:A88D` |
| Parent at $0D18 | +$08 | 2 | Initial integer Y. | `00:A892` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A828` | `B6 AF` | `00` | `00:AFB6` | `00:A827` | Submit list $58. |
| `00:A82B` | `5F 81` | `00` | `00:815F` | `00:A82A` | Suspend before the next list. |
| `00:A830` | `B6 AF` | `00` | `00:AFB6` | `00:A82F` | Submit list $34. |
| `00:A833` | `5F 81` | `00` | `00:815F` | `00:A832` | Suspend before palette requests. |
| `00:A83B` | `11 80 01` | encoded | `01:8011` | `00:A83A` | Select palette program $000E. |
| `00:A845` | `00 80 01` | encoded | `01:8000` | `00:A844` | Use bias X=$10 for program $AA. |
| `00:A84F` | `00 80 01` | encoded | `01:8000` | `00:A84E` | Use bias X=$20 for program $1C. |
| `00:A863` | `1C AD` | `00` | `00:AD1C` | `00:A862` | Install $AD38 with state and delay one at $0040. |
| `00:A866` | `5F 81` | `00` | `00:815F` | `00:A865` | Suspend unconditionally the first time. |
| `00:A874` | `86 26 7E` | encoded | `7E:2686` | `00:A873` | Execute vector two of the code copied by $CE41. Y is unused by this vector. |
| `00:A87F` | `57 84 00` | encoded | `00:8457` | `00:A87E` | Submit CPU request selector $28 before setting up the parent. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A825

Resume after list $20 and substitute the temporary stage.

```asm
; Source    M   X   Instruction       Interpretation
00:A825   8   8   LDY #$58          ; Y is a byte offset.
00:A827   8   8   JSR $AFB6         ; Submit list $58.
00:A82A   8   8   JSR $815F         ; Suspend before the next list.
00:A82D   8   8   LDY #$34
00:A82F   8   8   JSR $AFB6         ; Submit list $34.
00:A832   8   8   JSR $815F         ; Suspend before palette requests.
00:A835   8   8   REP #$10          ; Use word indexes while retaining byte A.
00:A837   8  16   LDY #$000E
00:A83A   8  16   JSL $018011       ; Select palette program $000E.
00:A83E   8  16   LDX #$0010
00:A841   8  16   LDY #$00AA
00:A844   8  16   JSL $018000       ; Use bias X=$10 for program $AA.
00:A848   8  16   LDX #$0020
00:A84B   8  16   LDY #$001C
00:A84E   8  16   JSL $018000       ; Use bias X=$20 for program $1C.
00:A852   8  16   SEP #$10          ; Restore X8.
00:A854   8   8   LDA $1FAD         ; Read the actual stage before substitution.
00:A857   8   8   STA $0D4E         ; Save as parent +$36.
00:A85A   8   8   LDA #$0E
00:A85C   8   8   STA $1FAD         ; Select the last stage directory.
```

### 00:A85F

Install the resource worker and poll its slot.

```asm
; Source    M   X   Instruction       Interpretation
00:A85F   8   8   STZ $1F18         ; Selector zero within stage fourteen.
00:A862   8   8   JSR $AD1C         ; Install $AD38 with state and delay one at $0040.
00:A865   8   8   JSR $815F         ; Suspend unconditionally the first time.
00:A868   8   8   LDA $0040         ; Read the status byte after resumption.
00:A86B   8   8   BNE $00:A865      ; All nonzero values wait again.
00:A86D   8   8   LDA #$02          ; A=2 and X=Y=0.
00:A86F   8   8   LDX #$00
00:A871   8   8   LDY #$00
00:A873   8   8   JSL $7E2686       ; Execute vector two of the code copied by $CE41. Y is unused by this vector.
00:A877   8   8   LDA #$01
00:A879   8   8   STA $7F4C         ; Request value one at the DBR mirror of $7F4C.
00:A87C   8   8   LDA #$28
00:A87E   8   8   JSL $008457       ; Submit CPU request selector $28 before setting up the parent.
```

### 00:A882

Existing record transition retained for D and coordinate provenance.

```asm
; Source    M   X   Instruction       Interpretation
00:A882   8   8   PEA $0D18
00:A885   8   8   PLD               ; Use parent D=$0D18 again.
00:A886   8   8   INC $00           ; Enable the parent by increment.
00:A888   8   8   REP #$20
00:A88A  16   8   LDA #$0080
00:A88D  16   8   STA $05           ; Integer X=128.
00:A88F  16   8   LDA #$0080
00:A892  16   8   STA $08           ; Integer Y=128.
00:A894  16   8   SEP #$20          ; Narrow A before reading the published attributes.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00abcc.md`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `tools/parity/native_object_programs.py`
- `XSharp.Gameplay.X2/X2ObjectGraphicsTransferTask.cs`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- Stage $0E, selector zero is the single entry in the last X2 table at $2A:B444. Its seven-byte list at $2A:BFC4 requests resource $A1 with destination word $1000, palette offset $017E and adjustment $40. The separate native_object_programs.probe_set execution records four 1024-byte requests and one 640-byte request. It publishes zero at $7F:82A1 and $29 at $7F:83A1. These are the first two metadata inputs consumed at $00:A896.
- Regression starts with nonzero skip input during state zero. It records the list and wait order, feeds the measured worker metadata on the second poll, executes the relocated wrapper with ready status and verifies $7F4D=2, $7F4E=0 and $7F48=0, then DBR:$7F4C=1 before command $28. The test isolates the fill and list services, scheduler and command interface. Waiting twice is a fixture. Live task duration and hardware results remain open.
- X2ObjectGraphicsTransferTask exposes TilePage and PaletteBank. For this destination their values are zero and one. The final attribute at $7F:83A1 also includes the adjustment shifted right three and bit five. An implementation supplying PaletteBank directly as the actor attribute would omit $28. Confirm when the stage substitution is published to host resource selection.
