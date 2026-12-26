# X2 — Charged Spin Wheel root, burst allocation and fragment retirement

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The weapon dispatcher uses ID $13 for both the charged root and the directional fragments. The supplied assignment has no stage family. A player selection of $08 and queued code $04 give row $0F at $06:AF61, which holds $13. Initialization saves a private role at +$39 and a step at +$3A. Each surviving update temporarily copies those two bytes to +$02 and +$03, calls the role handler, then saves both again. A root makes exactly eight allocation attempts in descending order once the sequence exposes a nonzero low part. Each child retains the fractions of its own slot and receives the root address at +$3B. The final root wait reads the player's shared active count, independently of those links.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot at D or candidate in X/Y | +$00 | 1 | Activity byte. A positive newly allocated record is admitted in the ordinary scan. | `80:D0A8`, `80:D0CA`, `00:DB07`, `08:B737`, `07:8A25`, `00:DB69` |
| Weapon slot at D or candidate in X/Y | +$01 | 1 | Main byte offset in the five-word table. Zero is initialization and eight queues removal. | `07:894E`, `07:89CA`, `07:89E9`, `07:8A92`, `00:DB69` |
| Weapon slot at D or candidate in X/Y | +$02 | 1 | Temporary role restored from +$39 and saved after dispatch. | `07:89D9`, `07:89DE`, `07:8A60`, `00:DB6B` |
| Weapon slot at D or candidate in X/Y | +$03 | 1 | Temporary root step restored from +$3A. | `07:89D5`, `07:89E2`, `07:89F0`, `07:8A10`, `07:8A73`, `07:8A85` |
| Weapon slot at D or candidate in X/Y | +$04 | 1 | X fraction. Neither creation nor release resets it here. | `00:D9B2`, `00:D9B6` |
| Weapon slot at D or candidate in X/Y | +$05 | 2 | Integer X. The movement helper propagates signed carry into its high byte. | `01:8955`, `80:D0F2`, `07:8A46`, `07:8A48`, `00:D816`, `00:D9C3` |
| Weapon slot at D or candidate in X/Y | +$07 | 1 | Y fraction retained across physical slot reuse. | `00:D9C8`, `00:D9CC` |
| Weapon slot at D or candidate in X/Y | +$08 | 2 | Integer Y. Upward velocity is subtracted from this axis. | `01:895E`, `80:D0F6`, `07:8A4F`, `07:8A51`, `00:D825`, `00:D9DF` |
| Weapon slot at D or candidate in X/Y | +$0A | 1 | Local weapon ID. Both roles use $13. | `08:B923`, `07:8A2A`, `80:D100` |
| Weapon slot at D or candidate in X/Y | +$0B | 1 | Zero selects the parent. Values one through eight select direction and fragment initialization. | `08:B75B`, `07:896E`, `07:8998`, `07:8A2F`, `07:8AA3` |
| Weapon slot at D or candidate in X/Y | +$0E | 1 | Display request and restricted-scan eligibility bit. | `80:D0FE`, `80:D0D5`, `00:D87B`, `00:D882`, `00:DB6D` |
| Weapon slot at D or candidate in X/Y | +$0F | 1 | Low seven bits gate the burst. Bit 7 releases the later wait. | `07:8A13`, `07:8A7A`, `00:DB6D` |
| Weapon slot at D or candidate in X/Y | +$10 | 1 | Direction bit 6 affects root placement. | `07:895F`, `01:8949` |
| Weapon slot at D or candidate in X/Y | +$11 | 1 | Derived player flags with both high bits cleared. | `07:896C`, `07:897E` |
| Weapon slot at D or candidate in X/Y | +$16 | 1 | Shared sequence family. | `07:8996` |
| Weapon slot at D or candidate in X/Y | +$17 | 1 | Bit 7 requests an update. | `07:89BA`, `07:89BE` |
| Weapon slot at D or candidate in X/Y | +$1A | 2 | Signed X increment in units of 1/256 pixel. | `07:8A57`, `00:D9B4`, `00:D9BC` |
| Weapon slot at D or candidate in X/Y | +$1C | 2 | Signed upward increment in units of 1/256 pixel. | `07:8A5D`, `00:D9CA`, `00:D9D3` |
| Weapon slot at D or candidate in X/Y | +$20 | 2 | Descriptor address $B9DD on the root or $B9E7 on a fragment. | `07:898E`, `07:89A7`, `07:89AB` |
| Weapon slot at D or candidate in X/Y | +$22 | 2 | Ordinary scan snapshot of X before movement. | `80:D0F4` |
| Weapon slot at D or candidate in X/Y | +$24 | 2 | Ordinary scan snapshot of Y before movement. | `80:D0F8` |
| Weapon slot at D or candidate in X/Y | +$30 | 1 | Contact inhibition cleared on the first role update. | `07:8982`, `07:8A0C`, `07:8A95` |
| Weapon slot at D or candidate in X/Y | +$31 | 2 | Shared control address installed during initialization. | `07:8989` |
| Weapon slot at D or candidate in X/Y | +$38 | 1 | Descending attempt counter reloaded with eight after the burst. | `07:8A1B`, `07:8A2D`, `07:8A69`, `07:8A6F` |
| Weapon slot at D or candidate in X/Y | +$39 | 1 | Saved role offset, zero for a root and two for a fragment. | `07:899F`, `07:89AF`, `07:89D7`, `07:89E0` |
| Weapon slot at D or candidate in X/Y | +$3A | 1 | Saved root step. Values zero, two, four and six select setup, burst, sign wait and count wait. | `07:8992`, `07:89D3`, `07:89E4` |
| Weapon slot at D or candidate in X/Y | +$3B | 2 | Fragment backlink to the root's direct page. No dereference occurs in the reviewed fragment update. | `07:8A64` |
| Weapon slot at D or candidate in X/Y | +$3C | 1 | Root pose offset consumed before any child reuses the same byte for the backlink high byte. | `08:B78A`, `01:892B` |
| Low WRAM | $0A0D | 1 | Shared weapon count. Successful fragment creation increments it and each release decrements it. | `07:8A32`, `07:8A88`, `07:8AA0` |
| Low WRAM | $0A55 | 1 | Separate count changed only by the root in this controller. | `07:899C`, `07:8AA7` |
| Low WRAM | $1E5D | 2 | Horizontal camera reference for the two biased bounds tests. | `00:D818`, `00:D85E` |
| Low WRAM | $1E60 | 2 | Vertical camera reference. | `00:D827`, `00:D86D` |
| Low WRAM | $1F25 | 1 | Scan mode checked after every visited record. | `80:D0AF`, `80:D0DD` |
| Player at $09D8 | +$33 | 1 | Even weapon selection. Eight selects Spin Wheel under the documented layout. | `08:B749`, `08:B83F`, `08:B881`, `08:B904` |
| Player at $09D8 | +$35 | 1 | Active count aliased at $0A0D. | `08:B735`, `08:B84B` |
| Player at $09D8 | +$59 | 1 | Queued code four selects the charged row. | `08:B797`, `08:B837`, `08:B8CC` |
| Motion row at $06:B99D + 8 * (direction - 1) | +$00 | 2 | Signed integer X displacement. | `07:8A42` |
| Motion row at $06:B99D + 8 * (direction - 1) | +$02 | 2 | Signed integer Y displacement. | `07:8A4B` |
| Motion row at $06:B99D + 8 * (direction - 1) | +$04 | 2 | Horizontal velocity. The diagonal magnitude is 724 and the cardinal magnitude is 1024. | `07:8A54` |
| Motion row at $06:B99D + 8 * (direction - 1) | +$06 | 2 | Upward velocity. The first attempted row is direction eight with displacement (-6,6) and velocity (-724,-724). | `07:8A5A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F933` | `B8 F9` | `80` | `80:F9B8` | `80:D104` | Bank-$80 weapon directory word at $F90D plus twice $13. |
| `07:8953` | `5D 89` | `07` | `07:895D` | `07:8950` | Main offset zero initializes either role. |
| `07:8955` | `CD 89` | `07` | `07:89CD` | `07:8950` | Main offset two dispatches a surviving record. |
| `07:8957` | `A0 8A` | `07` | `07:8AA0` | `07:8950` | Main offset four releases the record. |
| `07:8959` | `CD 89` | `07` | `07:89CD` | `07:8950` | Main offset six aliases offset two. |
| `07:895B` | `A0 8A` | `07` | `07:8AA0` | `07:8950` | Main offset eight aliases offset four. |
| `07:89EC` | `F0 89` | `07` | `07:89F0` | `07:89DB` | Role offset zero invokes the root step table. |
| `07:89EE` | `95 8A` | `07` | `07:8A95` | `07:89DB` | Role offset two performs fragment motion. |
| `07:89FE` | `06 8A` | `07` | `07:8A06` | `07:89F2` | Step zero enables contact. |
| `07:8A00` | `13 8A` | `07` | `07:8A13` | `07:89F2` | Step two watches for the burst event. |
| `07:8A02` | `7A 8A` | `07` | `07:8A7A` | `07:89F2` | Step four tests the current sign bit. |
| `07:8A04` | `88 8A` | `07` | `07:8A88` | `07:89F2` | Step six tests the global count. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Visit any active header, including a newly created positive one. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Negative activity invokes the entry that omits coordinate snapshots. |
| `80:D0DA` | `59 D8 00` | encoded | `00:D859` | `80:D0D9` | Use the narrow bounds helper. |
| `80:F9B9` | `4E 89 07` | encoded | `07:894E` | `80:F9B8` | Enter the charged root and fragment controller. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Search for a weapon slot before evaluating the selected request. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Resolve the candidate ID and resource cost. |
| `08:B721` | `E9 C4` | `08` | `08:C4E9` | `08:B720` | Direct JSR to $08C4E9. |
| `08:B72E` | `49 85 00` | encoded | `00:8549` | `08:B72D` | Direct JSL to $008549. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | Direct JSR to $08C65A. |
| `08:B886` | `26 B9` | `08` | `08:B926` | `08:B885` | Direct JMP to $08B926. |
| `07:8975` | `1E 85 00` | encoded | `00:851E` | `07:8974` | Issue the root-only startup request. |
| `07:8979` | `2B 89 01` | encoded | `01:892B` | `07:8978` | Place the root relative to the player using the stored pose offset. |
| `07:89B7` | `90 C6 08` | encoded | `08:C690` | `07:89B6` | Initialize the sequence for the chosen role. |
| `07:89C5` | `B8 C9 08` | encoded | `08:C9B8` | `07:89C4` | The root alone immediately services this request. |
| `07:89CE` | `13 D8 00` | encoded | `00:D813` | `07:89CD` | Test the current integer point before applying any fragment velocity. |
| `07:89F6` | `73 C6 08` | encoded | `08:C673` | `07:89F5` | Advance the sequence only after the step inspected its prior flags. |
| `07:89FA` | `B8 C9 08` | encoded | `08:C9B8` | `07:89F9` | Apply the shared update request before the outer state save. |
| `07:8A09` | `90 C6 08` | encoded | `08:C690` | `07:8A08` | Initialize the next root sequence. |
| `07:8A20` | `02 DB 00` | encoded | `00:DB02` | `07:8A1F` | Restart the first-free search on every attempt. |
| `07:8A76` | `59 D8 00` | encoded | `00:D859` | `07:8A75` | This is also the waiting path when no burst cue is present. |
| `07:8A7F` | `59 D8 00` | encoded | `00:D859` | `07:8A7E` | Keep serving the narrow bounds helper while waiting. |
| `07:8A98` | `AF D9 00` | encoded | `00:D9AF` | `07:8A97` | Apply signed X and upward Y velocities with fractional carry. |
| `07:8A9C` | `59 D8 00` | encoded | `00:D859` | `07:8A9B` | Evaluate display eligibility after motion. |
| `07:8AAB` | `67 DB 00` | encoded | `00:DB67` | `07:8AAA` | Tail-call the common weapon release routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B711

Ordinary player admission

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; Search for a weapon slot before evaluating the selected request.
```

### 08:B715

Allocate the root on the successful player path

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Z clear on exhaustion skips the selection helper.
08:B717   8  16   JSR $B837         ; Resolve the candidate ID and resource cost.
08:B71A   8  16   BEQ $08:B795      ; Rejection skips the header write.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Publish the actor number plus one.
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero gate can still bypass activation.
08:B735   8  16   INC $35           ; Player +$35 is the same byte as $0A0D for D = $09D8.
08:B737   8  16   INC $0000,X       ; Activate the candidate after the player count changes.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Spin Wheel selection $08 skips the special $0C parameter case.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Store zero to indicate the root role.
```

### 08:B75E

Pose lookup and ordinary exit

```asm
; Source    M   X   Instruction       Interpretation
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y
08:B767   8  16   BEQ $08:B795      ; A zero pose entry bypasses the +$3C write.
08:B769   8  16   LDA #$10
08:B76B   8  16   STA $50
08:B76D   8  16   STZ $6F
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001
08:B774   8  16   PHX
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000
08:B77D   8  16   JSR $C65A
08:B780   8  16   PLX
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A
08:B78A   8  16   STA $003C,X       ; Write the doubled offset used by the root placement helper.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10
08:B797   8   8   STZ $59           ; Consume the request on either exit.
08:B799   8   8   RTS
```

### 08:B837

Occupancy checks before selection

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856      ; Low request codes bypass the advanced admission tests.
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; Selection eight with code four requires an empty active count.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; The +$7D gate must also be clear.
08:B853   8  16   LDA #$00          ; Return Z set on rejection.
08:B855   8  16   RTS
```

### 08:B856

Save candidate and determine descriptor path

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
08:B862   8  16   TXY               ; Preserve the free record in Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X
08:B86A   8  16   STA $000A,Y       ; The preliminary ID can be replaced on the special weapon path.
08:B86D   8  16   BNE $08:B87C
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; A nonzero player selection enters the resource check.
08:B885   8  16   JMP $B926
```

### 08:B888

Check the selected resource

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Read the even weapon offset in a 16-bit index.
08:B88C  16  16   LDA $AF28,X
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0
08:B89D  16  16   LSR $0002         ; A matching upgrade condition halves the ordinary charge.
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Empty usable energy selects the early return.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; Selection eight bypasses the special $12 threshold.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D
```

### 08:B8BA

Debit and choose the row

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002
08:B8BE  16  16   BPL $08:B8C3
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Store the base debit with the upper status bits set.
08:B8C9  16  16   STZ $0004
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only queued code four adds the second debit and row offset.
08:B8D6  16  16   LDA $AF3E,X
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7
08:B8E4  16  16   LSR $0002         ; Halve this extra debit under its own upgrade condition.
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X       ; Store the nonnegative remainder.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Add eleven entries for the charged row.
08:B902  16  16   SEP #$20
```

### 08:B904

Select a weapon ID from the two rows

```asm
; Source    M   X   Instruction       Interpretation
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Divide the even selection by two.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; For selection eight and code four the index becomes four plus eleven.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; The verified $06:AF70 byte is $13. The uncharged entry at $06:AF65 is $0A.
08:B90F   8  16   BMI $08:B92D
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; ID $13 takes the normal actor write.
08:B915   8  16   TSB $87
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00
08:B921   8  16   BRA $08:B92D      ; The special $20 result uses a different return.
```

### 08:B923

Replace the provisional ID and restore the candidate index

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Store $13 through Y on the charged Spin Wheel path.
08:B926   8  16   STZ $0012,X       ; This store still uses X, the table index on the special weapon path. The candidate remains in Y.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Restore X from Y and set flags from the candidate address.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 01:892B

Derive the root integer position from the player

```asm
; Source    M   X   Instruction       Interpretation
01:892B   8   8   LDX $3C
01:892D   8   8   LDA $B5F6,X       ; The doubled placement index selects an offset pair.
01:8930   8   8   STA $0000
01:8933   8   8   STZ $0001
01:8936   8   8   STZ $0003
01:8939   8   8   LDA $B5F7,X
01:893C   8   8   STA $0002
01:893F   8   8   BPL $01:8944
01:8941   8   8   DEC $0003         ; Sign extend the Y offset in scratch.
01:8944   8   8   REP #$20
01:8946  16   8   LDA $0000
01:8949  16   8   BIT $10
01:894B  16   8   BVS $01:8951      ; The direction bit chooses whether to negate the X offset.
01:894D  16   8   EOR #$FFFF
01:8950  16   8   INC A
01:8951  16   8   CLC
01:8952  16   8   ADC $09DD
01:8955  16   8   STA $05           ; Write only the integer X word to the weapon.
01:8957  16   8   LDA $09E0
01:895A  16   8   CLC
01:895B  16   8   ADC $0002
01:895E  16   8   STA $08           ; The Y write likewise preserves the fraction.
01:8960  16   8   SEP #$20
01:8962   8   8   RTL
```

### 80:D0A0

Ordinary scan of the nine weapon records

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Set D to $10D8 and advance by $40 for each slot.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF
80:D0AC   8   8   JSR $D0F0         ; Visit any active header, including a newly created positive one.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A mode change rejoins the alternative advance logic for this slot.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318        ; Stop before $1318.
80:D0BD  16   8   BCC $80:D0A5
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted scan of the same pool

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive activity skips the controller.
80:D0D0   8   8   JSR $D0FA         ; Negative activity invokes the entry that omits coordinate snapshots.
80:D0D3   8   8   BRA $80:D0DD      ; Recheck the global mode.
```

### 80:D0D5

Conditional display without controller advance

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Require the old request bit at +$0E.
80:D0D9   8   8   JSL $00D859       ; Use the narrow bounds helper.
```

### 80:D0DD

Mode check and restricted advance

```asm
; Source    M   X   Instruction       Interpretation
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Return to the ordinary advance when the mode byte clears.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318        ; The bound and stride are unchanged.
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Ordinary snapshot

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Preserve integer X and Y in adjacent words before any movement.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24
```

### 80:D0FA

Weapon table dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D0FA  16   8   SEP #$20          ; Force byte A on both the ordinary and restricted entries.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the previous request bit.
80:D100   8   8   LDA $0A
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Double +$0A to select a bank-$80 word. ID $13 reads $F933.
```

### 80:F9B8

Charged Spin Wheel bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9B8   8   8   JSL $07894E       ; Enter the charged root and fragment controller.
80:F9BC   8   8   RTS               ; Return to the appropriate scan after the long return.
```

### 07:894E

Main state table

```asm
; Source    M   X   Instruction       Interpretation
07:894E   8   8   LDX $01
07:8950   8   8   JMP ($8953,X)     ; +$01 indexes words directly. Offsets two and six share an update, four and eight share retirement.
```

### 07:895D

Initialize the shared record and distinguish the root

```asm
; Source    M   X   Instruction       Interpretation
07:895D   8   8   LDA #$FF
07:895F   8   8   STA $10
07:8961   8   8   LDA #$02
07:8963   8   8   STA $18
07:8965   8   8   LDA $09E9         ; Copy selected player flags and add the local low bits.
07:8968   8   8   AND #$70
07:896A   8   8   ORA #$06
07:896C   8   8   STA $11
07:896E   8   8   LDA $0B
07:8970   8   8   BNE $07:897C      ; A nonzero direction marks a fragment, which already has coordinates.
07:8972   8   8   LDA #$4F
07:8974   8   8   JSL $00851E       ; Issue the root-only startup request.
07:8978   8   8   JSL $01892B       ; Place the root relative to the player using the stored pose offset.
07:897C   8   8   LDA #$C0
07:897E   8   8   TRB $11           ; Clear both high bits of +$11 after setup.
07:8980   8   8   LDA #$01
07:8982   8   8   STA $30           ; Block contact until the role-specific update clears +$30.
07:8984   8   8   REP #$20
07:8986  16   8   LDA #$9F2E
07:8989  16   8   STA $31           ; Store a shared control address.
07:898B  16   8   LDA #$B9DD
07:898E  16   8   STA $20           ; The root keeps this descriptor. A fragment replaces it below.
07:8990  16   8   SEP #$20
07:8992   8   8   STZ $3A           ; Clear the saved root step.
07:8994   8   8   LDA #$46
07:8996   8   8   STA $16
07:8998   8   8   LDA $0B
07:899A   8   8   BNE $07:89A5
07:899C   8   8   INC $0A55         ; Count the root separately from all weapon slots.
07:899F   8   8   STZ $39           ; Select the root subroutine.
07:89A1   8   8   LDA #$0A
07:89A3   8   8   BRA $07:89B6      ; Pass the initial root selector to common setup.
```

### 07:89A5

Initialize a fragment

```asm
; Source    M   X   Instruction       Interpretation
07:89A5   8   8   LDA #$E7
07:89A7   8   8   STA $20           ; Replace the low byte of the descriptor.
07:89A9   8   8   LDA #$B9
07:89AB   8   8   STA $21           ; Complete the address with the high byte.
07:89AD   8   8   LDA #$02
07:89AF   8   8   STA $39           ; Save role offset two.
07:89B1   8   8   LDA $0B
07:89B3   8   8   CLC
07:89B4   8   8   ADC #$0B          ; Add $0B to the direction index without a local range check.
```

### 07:89B6

Commit initialization

```asm
; Source    M   X   Instruction       Interpretation
07:89B6   8   8   JSL $08C690       ; Initialize the sequence for the chosen role.
07:89BA   8   8   LDA $17
07:89BC   8   8   ORA #$80
07:89BE   8   8   STA $17           ; Set the update bit.
07:89C0   8   8   LDA $0B
07:89C2   8   8   BNE $07:89C8
07:89C4   8   8   JSL $08C9B8       ; The root alone immediately services this request.
07:89C8   8   8   LDA #$02
07:89CA   8   8   STA $01           ; Both roles enter main offset two and return before motion.
07:89CC   8   8   RTL
```

### 07:89CD

Cull first, then unpack and repack two private state bytes

```asm
; Source    M   X   Instruction       Interpretation
07:89CD   8   8   JSL $00D813       ; Test the current integer point before applying any fragment velocity.
07:89D1   8   8   BCS $07:89E7      ; An outside result bypasses the role dispatch.
07:89D3   8   8   LDA $3A
07:89D5   8   8   STA $03           ; Restore the saved step to +$03.
07:89D7   8   8   LDX $39
07:89D9   8   8   STX $02           ; Restore the saved role to +$02 and use X directly.
07:89DB   8   8   JSR ($89EC,X)     ; Select root or fragment by byte offset.
07:89DE   8   8   LDA $02
07:89E0   8   8   STA $39           ; Persist the role and the possibly changed step after the handler.
07:89E2   8   8   LDA $03
07:89E4   8   8   STA $3A           ; Save +$03 even if the handler requested retirement.
07:89E6   8   8   RTL
```

### 07:89E7

Defer removal after a failed bounds test

```asm
; Source    M   X   Instruction       Interpretation
07:89E7   8   8   LDA #$08
07:89E9   8   8   STA $01           ; Select offset eight. Counts and header are still live until the next dispatched call.
07:89EB   8   8   RTL
```

### 07:89F0

Root step dispatcher

```asm
; Source    M   X   Instruction       Interpretation
07:89F0   8   8   LDX $03
07:89F2   8   8   JSR ($89FE,X)     ; Use the current step as an even byte offset.
07:89F5   8   8   JSL $08C673       ; Advance the sequence only after the step inspected its prior flags.
07:89F9   8   8   JSL $08C9B8       ; Apply the shared update request before the outer state save.
07:89FD   8   8   RTS
```

### 07:8A06

Begin burst sequence

```asm
; Source    M   X   Instruction       Interpretation
07:8A06   8   8   LDA #$0B
07:8A08   8   8   JSL $08C690       ; Initialize the next root sequence.
07:8A0C   8   8   STZ $30           ; Enable contact.
07:8A0E   8   8   LDA #$02
07:8A10   8   8   STA $03           ; Wait for a nonzero low seven bits on a subsequent update.
07:8A12   8   8   RTS
```

### 07:8A13

Start the eight allocation attempts

```asm
; Source    M   X   Instruction       Interpretation
07:8A13   8   8   LDA $0F
07:8A15   8   8   AND #$7F
07:8A17   8   8   BEQ $07:8A75      ; The sign alone does not trigger a burst. A zero low part follows the ordinary display path.
07:8A19   8   8   LDA #$08
07:8A1B   8   8   STA $38           ; Begin with direction eight.
07:8A1D   8   8   REP #$10
07:8A1F   8  16   JSL $00DB02       ; Restart the first-free search on every attempt.
```

### 07:8A23

Set up one successful child

```asm
; Source    M   X   Instruction       Interpretation
07:8A23   8  16   BNE $07:8A67      ; A full pool skips all child stores and the count increment but consumes the attempt.
07:8A25   8  16   INC $0000,X       ; The allocator found a zero header word. Increment only its low byte.
07:8A28   8  16   LDA #$13
07:8A2A   8  16   STA $000A,X       ; Reuse ID $13 in the same physical weapon pool.
07:8A2D   8  16   LDA $38
07:8A2F   8  16   STA $000B,X       ; The direction doubles as a nonzero role selector.
07:8A32   8  16   INC $0A0D         ; The global count is incremented only on success.
07:8A35   8  16   REP #$20          ; Switch A to word width while retaining 16-bit indices.
```

### 07:8A37

Copy the selected motion row and parent link

```asm
; Source    M   X   Instruction       Interpretation
07:8A37  16  16   ASL A
07:8A38  16  16   ASL A
07:8A39  16  16   ASL A
07:8A3A  16  16   AND #$00FF        ; Keep the low byte after multiplying the direction by eight.
07:8A3D  16  16   SEC
07:8A3E  16  16   SBC #$0008        ; Subtract eight for zero-based rows, making direction eight read offset $38.
07:8A41  16  16   TAY
07:8A42  16  16   LDA $B99D,Y       ; Read the X displacement from the eight-byte rows at $06:B99D.
07:8A45  16  16   CLC
07:8A46  16  16   ADC $05
07:8A48  16  16   STA $0005,X       ; Set the child integer X, preserving its existing +$04 fraction.
07:8A4B  16  16   LDA $B99F,Y
07:8A4E  16  16   CLC
07:8A4F  16  16   ADC $08
07:8A51  16  16   STA $0008,X       ; The integer Y store likewise leaves +$07 unchanged.
07:8A54  16  16   LDA $B9A1,Y
07:8A57  16  16   STA $001A,X       ; Install signed horizontal velocity.
07:8A5A  16  16   LDA $B9A3,Y
07:8A5D  16  16   STA $001C,X       ; Install signed upward velocity.
07:8A60  16  16   STZ $0002,X       ; Zero the scratch role and step together.
07:8A63  16  16   TDC
07:8A64  16  16   STA $003B,X       ; Record the current direct page as a two-byte parent address.
```

### 07:8A67

Count attempts regardless of allocation outcome

```asm
; Source    M   X   Instruction       Interpretation
07:8A67  16  16   SEP #$30          ; Both the word success and byte failure paths normalize widths here.
07:8A69   8   8   DEC $38           ; Decrement once without testing whether a child was made.
07:8A6B   8   8   BNE $07:8A1D      ; Loop until attempts eight through one have all been consumed.
07:8A6D   8   8   LDA #$08
07:8A6F   8   8   STA $38           ; Reload eight even when fewer than eight children were made.
07:8A71   8   8   LDA #$04
07:8A73   8   8   STA $03           ; Advance to step four unconditionally after the final attempt.
07:8A75   8   8   JSL $00D859       ; This is also the waiting path when no burst cue is present.
07:8A79   8   8   RTS
```

### 07:8A7A

Wait for the sequence sign bit

```asm
; Source    M   X   Instruction       Interpretation
07:8A7A   8   8   LDA $0F
07:8A7C   8   8   BMI $07:8A83      ; A negative status selects the next step.
07:8A7E   8   8   JSL $00D859       ; Keep serving the narrow bounds helper while waiting.
07:8A82   8   8   RTS
```

### 07:8A83

Enter the count wait

```asm
; Source    M   X   Instruction       Interpretation
07:8A83   8   8   LDA #$06
07:8A85   8   8   STA $03           ; Defer the comparison to a later call.
07:8A87   8   8   RTS
```

### 07:8A88

Test the shared active count

```asm
; Source    M   X   Instruction       Interpretation
07:8A88   8   8   LDA $0A0D
07:8A8B   8   8   CMP #$02          ; The comparison is unsigned against two. No link traversal or per-burst count is used.
07:8A8D   8   8   BCC $07:8A90
07:8A8F   8   8   RTS               ; Any count of two or more leaves the root at step six.
```

### 07:8A90

Queue the root for removal

```asm
; Source    M   X   Instruction       Interpretation
07:8A90   8   8   LDA #$08
07:8A92   8   8   STA $01           ; Write main offset eight without decrementing either count yet.
07:8A94   8   8   RTS
```

### 07:8A95

Fragment update

```asm
; Source    M   X   Instruction       Interpretation
07:8A95   8   8   STZ $30           ; Enable contact before movement.
07:8A97   8   8   JSL $00D9AF       ; Apply signed X and upward Y velocities with fractional carry.
07:8A9B   8   8   JSL $00D859       ; Evaluate display eligibility after motion.
07:8A9F   8   8   RTS
```

### 07:8AA0

Shared root and fragment release

```asm
; Source    M   X   Instruction       Interpretation
07:8AA0   8   8   DEC $0A0D         ; Remove one from the global active count on either role.
07:8AA3   8   8   LDA $0B
07:8AA5   8   8   BNE $07:8AAA      ; A nonzero direction bypasses the root-only decrement.
07:8AA7   8   8   DEC $0A55         ; Balance the separate root count from initialization.
07:8AAA   8   8   JML $00DB67       ; Tail-call the common weapon release routine.
```

### 00:DB02

Find a free physical weapon record

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8  16   REP #$30
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Inspect activity and state as one word.
00:DB0A  16  16   BEQ $00:DAFF      ; A completely zero pair returns through the shared success tail.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318        ; Probe nine slots starting at $10D8 with stride $40.
00:DB15  16  16   BCC $00:DB07
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Return one with Z clear after exhausting the pool.
00:DB1B   8  16   RTL
```

### 00:DAFF

Report success

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while retaining the candidate in 16-bit X.
00:DB01   8  16   RTL
```

### 00:DB67

Release selected words of the weapon record

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and the main state.
00:DB6B  16   8   STZ $02           ; Reset temporary role and step.
00:DB6D  16   8   STZ $0E           ; Clear display and sequence flags.
00:DB6F  16   8   STZ $2C           ; The last word reset is +$2C. Fractions and the backlink are outside these four stores.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Pre-motion retirement window

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Form X minus the horizontal camera word.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; The unsigned biased comparison admits relative X from -64 through 319.
00:D822  16   8   BCS $00:D831      ; Reject X before considering Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Relative Y from -64 through 287 clears carry.
00:D831  16   8   SEP #$20          ; SEP changes accumulator width and preserves the comparison carry.
00:D833   8   8   RTL
```

### 00:D859

Narrow display test

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Admit relative X from -32 through 287.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Relative Y from -16 through 239 passes.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; A failed display test clears the request byte without changing the main state.
00:D87D   8   8   RTL
```

### 00:D87E

Request display for an in-range point

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set +$0E to $81 before the separate mode dispatch.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; The following table belongs to the display service.
```

### 00:D9AF

Fragment fixed-point update

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add the signed X increment to the fraction and low coordinate byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06           ; Carry and sign extension update the high X byte.
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract the signed Y increment from the low part of the Y position.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000         ; Propagate borrow and sign into high Y.
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Movement return

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Resume the fragment's post-motion display check.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/x2-spin-wheel/README.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-service-01892b.md`
- `XSharpShared/Engine/Players/X2/X2ChargedSpinWheelControl.cs`
- `XSharp.Tests/X2ChargedSpinWheelTests.cs`
- `XSharp.Tests/X2SpecialWeaponSlotTests.cs`

## Open questions

- The managed control accepts routines 2, 4 and 8 on restore. The native table also maps offset 6 to the normal update. The reviewed controller does not write 6 to +$01, so this alone does not establish a reachable difference. Step 6 in +$03 is a separate value.
- With an uninterrupted ordinary scan, a newly allocated later slot can reach initialization before that scan ends. A slot already visited must wait for another scan. The portable control raises BurstRequested and leaves allocation and scheduling to its host. The host and native traces were not run.
- Bank $06 for descriptor and motion reads follows the documented data-bank convention and verified local table contents. The entry itself does not set DB. This review stops at sequence flags and the contact gate. External hit-state writers, the initial live player pose and all event timing remain outside this check.
