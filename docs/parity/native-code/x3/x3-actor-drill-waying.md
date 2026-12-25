# X3 — Drill Waying bit retention and hub return

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $2B selects the base and projectile ID $14 selects its three parts. Package inspection found 13 subtype-zero placements in stages 07, 08, 09 and 10 (5, 3, 3 and 2). Two static results change the interpretation of the previous review. Every active bit phase tests the hub at $08:C72E before its phase-specific work. If the hub is already in mode $04, the bit skips that work and the common tail overwrites +$02 with zero. The resulting $04/$00 path waits for the base's signal two. Ordinary vibration completion while the hub is healthy instead leaves $04/$04 for immediate release on the next dispatch. On a normal return, the hub clamps integer Y at $08:C41E, preserving fractional Y, but the word store at $08:C42A writes $08 to +$03 and zero to the X fraction at +$04.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy or projectile slot at D | +$00 | 1 | The alternative scan runs normal ID logic only for negative headers. Positive occupied records can only be resubmitted. A freshly allocated $01 projectile becomes $41 during the normal initializer. | `00:DC83`, `00:DCEA`, `08:C28D` |
| Enemy or projectile slot at D | +$01 | 1 | Mode byte indexing a six-word table in each controller. $00 setup, $02 active, $04 cleanup. Entries $06, $08 and $0A are separate status paths outside this review. | `07:F05A`, `08:C26F`, `08:C398`, `08:C45F`, `08:C73C` |
| Enemy or projectile slot at D | +$04 | 1 | Low fractional byte of horizontal Q8 position. Launch stores begin at +$05, but $08:C42A writes a word across +$03 and +$04, zeroing this fraction at rest. | `08:C40C`, `08:C42A` |
| Enemy or projectile slot at D | +$05 | 2 | Little-endian integer X, in pixels. The spawn and link code leaves the lower-address fractional byte alone. | `00:DCAB`, `00:DD12`, `07:F143`, `08:C644`, `08:C682` |
| Enemy or projectile slot at D | +$07 | 1 | Fraction of vertical Q8 position. It participates in integration, but the final integer home clamp does not replace it. | `08:C40C`, `08:C41E` |
| Enemy or projectile slot at D | +$08 | 2 | Integer Y in pixels. Positive screen direction is down. Bit travel writes only this word, and the hub follows at plus sixteen. | `07:F0A5`, `07:F0AB`, `08:C2BF`, `08:C41E`, `08:C4B3`, `08:C728` |
| Enemy or projectile slot at D | +$0A | 1 | Native ID doubled by the outer dispatcher. Enemy $2B and projectile $14 are in distinct tables. | `00:DCB9`, `00:DD20`, `07:F122`, `08:C62B`, `08:C669` |
| Enemy or projectile slot at D | +$0E | 1 | Bit 7 indicates previous submission. Full dispatch clears it before entering the handler. A positive occupied record in the alternate scan retains the prior flag as a condition for a redraw. | `00:DC8E`, `00:DCB7`, `00:DCF5`, `00:DD1E` |
| Enemy or projectile slot at D | +$11 | 1 | Current orientation and flags. The base copies the hub byte before checking its mode. The waiting hub or interrupted bit then reads from its owner. | `07:F0FF`, `08:C381`, `08:C357`, `08:C456` |
| Enemy or projectile slot at D | +$27 | 1 | Health copied by the base to the hub. The ordinary initializer selects 15 from the ID $2B row. | `07:F06C`, `07:F134`, `07:F136` |
| Enemy or projectile slot at D | +$28 | 1 | Receiver selector. Even a successful vacancy probe writes $03 here. The hub overwrites it with $02 and the other roles use $0D. | `02:D8FC`, `08:C2B3`, `08:C2DD`, `08:C306` |
| Enemy or projectile slot at D | +$30 | 1 | Immunity gate. Initialized to one on the base, bit and shaft, and to zero on the hub. | `07:F076`, `08:C2AF`, `08:C2D9`, `08:C302` |
| Drill Waying base at D | +$02 | 1 | Normal action substate. Zero publishes the attachment handshake and two monitors the hub. Mode four uses a different handler. | `07:F07E`, `07:F0D9`, `07:F0F5`, `07:F110`, `08:C3AB` |
| Drill Waying base at D | +$36 | 1 | Failure indicator and later the base's pre-decrement blink counter. Failed admission seeds one. A broken hub seeds $60. | `07:F08C`, `07:F10A`, `07:F15D`, `07:F181`, `07:F1AA` |
| Drill Waying base at D | +$37 | 1 | Successful vacancy searches counted from zero to four. The fourth success is sufficient without an additional mark. | `07:F08E`, `07:F18C`, `07:F190` |
| Drill Waying base at D | +$3B | 1 | Shared signal. Zero suppresses linked draws, one requests submission and two releases the waiting parts. The base retirement service leaves this byte intact. | `07:F092`, `07:F15B`, `07:F17B`, `07:F0EC`, `08:C359`, `08:C60E`, `08:C74D` |
| Drill Waying base at D | +$3E | 2 | Bank-local WRAM address of the hub. The base checks hub mode at +$01 and orientation at +$11. | `07:F154`, `07:F0FA`, `07:F101` |
| Projectile $14 at D | +$02 | 1 | Live role $00 hub, $02 bit, $04 shaft. During retirement, zero waits for base release and a nonzero value releases immediately. The interrupted bit sets its own role to four, then zero. | `08:C33D`, `08:C349`, `08:C39A`, `08:C73E`, `08:C461`, `08:C523`, `08:C61B` |
| Projectile $14 at D | +$03 | 1 | Even byte displacement into the hub, bit or shaft phase table. The hub and bit have five entries apiece and the shaft has four. | `08:C370`, `08:C443`, `08:C53C`, `08:C403`, `08:C42A` |
| Projectile $14 at D | +$0B | 1 | Spawn subtype passed directly to the three-word initialization table. The caller supplies $00, $02 or $04. | `07:F13E`, `08:C29F`, `08:C63F`, `08:C67D` |
| Projectile $14 at D | +$1C | 2 | Signed vertical velocity in positive-up Q8 units. Return writes $FFA0, equivalent to 96/256 pixel down per integrated update, and preserves it at rest. | `08:C299`, `08:C3F3`, `08:C40C` |
| Projectile $14 at D | +$35 | 1 | Local counter. Bit spin starts at eight, travel uses seven following contact and vibration uses 48. Hub return delays motion until the 48th phase-six visit. | `08:C2F9`, `08:C501`, `08:C4E7`, `08:C3F9`, `08:C406`, `08:C40A` |
| Projectile $14 at D | +$37 | 2 | Hub stores its integer home Y. The bit stores an unsigned step magnitude here until overwriting it with its pre-alignment Y. | `08:C2C1`, `08:C2E9`, `08:C418`, `08:C4B1`, `08:C4DC` |
| Projectile $14 at D | +$39 | 1 | Hub lock request or shaft extent index, depending on role. The collapse routine doubles the shaft byte to address words. | `08:C2B5`, `08:C308`, `08:C3E2`, `08:C5D9` |
| Projectile $14 at D | +$3C | 2 | Permanent base pointer. The hub receives the base D on allocation. Each child copies that word, so the bit can read signal two even after its hub leaves. | `07:F151`, `08:C650`, `08:C692`, `08:C352`, `08:C60C`, `08:C74B` |
| Projectile $14 at D | +$3E | 2 | Hub initially references the base and switches to the bit only on successful allocation. Each child points back to its hub. The two-byte addresses are within low WRAM. | `07:F14E`, `08:C3A9`, `08:C654`, `08:C657`, `08:C696`, `08:C733`, `08:C44A` |
| Low WRAM | $1F26 | 1 | Nonzero selects the alternative projectile scan. The loop rechecks it after each slot. | `00:DC96` |
| Low WRAM | $1F27 | 1 | Nonzero selects the alternative enemy scan independently of the projectile flag. | `00:DCFD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F900` | `9D F9` | `00` | `00:F99D` | `00:DCBD` | Projectile ID $14, displacement $28 from $F8D8. |
| `00:FA85` | `DE FB` | `00` | `00:FBDE` | `00:DD24` | Enemy ID $2B, displacement $56 from $FA2F. |
| `07:F060` | `6C F0` | `07` | `07:F06C` | `07:F05C` | Initialize base. |
| `07:F062` | `D1 F0` | `07` | `07:F0D1` | `07:F05C` | Normal base update. |
| `07:F064` | `E3 F0` | `07` | `07:F0E3` | `07:F05C` | Blink or abort after failed admission. |
| `07:F0DF` | `F3 F0` | `07` | `07:F0F3` | `07:F0DB` | Publish readiness. |
| `07:F0E1` | `F8 F0` | `07` | `07:F0F8` | `07:F0DB` | Observe the hub. |
| `08:C275` | `81 C2` | `08` | `08:C281` | `08:C271` | Initialize the selected part. |
| `08:C277` | `3D C3` | `08` | `08:C33D` | `08:C271` | Dispatch the active role. |
| `08:C279` | `49 C3` | `08` | `08:C349` | `08:C271` | Check role again on retirement. |
| `08:C2A5` | `AB C2` | `08` | `08:C2AB` | `08:C2A1` | Hub setup. |
| `08:C2A7` | `D3 C2` | `08` | `08:C2D3` | `08:C2A1` | Bit setup. |
| `08:C2A9` | `FC C2` | `08` | `08:C2FC` | `08:C2A1` | Shaft setup. |
| `08:C343` | `67 C3` | `08` | `08:C367` | `08:C33F` | Active hub. |
| `08:C345` | `30 C4` | `08` | `08:C430` | `08:C33F` | Active bit. |
| `08:C347` | `26 C5` | `08` | `08:C526` | `08:C33F` | Active shaft. |
| `08:C39D` | `A7 C3` | `08` | `08:C3A7` | `08:C372` | Wait for the base. |
| `08:C39F` | `BD C3` | `08` | `08:C3BD` | `08:C372` | Check vertical alignment. |
| `08:C3A1` | `D5 C3` | `08` | `08:C3D5` | `08:C372` | Check bit lock and release. |
| `08:C3A3` | `06 C4` | `08` | `08:C406` | `08:C372` | Hold and return home. |
| `08:C3A5` | `2F C4` | `08` | `08:C42F` | `08:C372` | Rest with contact checks. |
| `08:C464` | `6E C4` | `08` | `08:C46E` | `08:C445` | Spin. |
| `08:C466` | `8C C4` | `08` | `08:C48C` | `08:C445` | Release effect. |
| `08:C468` | `A7 C4` | `08` | `08:C4A7` | `08:C445` | Travel and ceiling contact. |
| `08:C46A` | `EE C4` | `08` | `08:C4EE` | `08:C445` | Pause. |
| `08:C46C` | `06 C5` | `08` | `08:C506` | `08:C445` | Vibrate. |
| `08:C568` | `D9 C5` | `08` | `08:C5D9` | `08:C53E` | Phase $06, shaft collapse after the other three entries at $C562. |
| `00:F99E` | `6F C2 08` | encoded | `08:C26F` | `00:F99D` | Projectile veneer. |
| `00:FBDF` | `5A F0 07` | encoded | `07:F05A` | `00:FBDE` | Base veneer. |
| `07:F095` | `84 F1` | `07` | `07:F184` | `07:F094` | Probe admission. |
| `07:F187` | `DE D8 02` | encoded | `02:D8DE` | `07:F186` | Shared search writes a provisional receiver. |
| `07:F199` | `84 F1` | `07` | `07:F184` | `07:F198` | Recursion with a temporarily occupied record. |
| `07:F0A1` | `15 F1` | `07` | `07:F115` | `07:F0A0` | Allocate only the hub. |
| `08:C3B1` | `1E C6` | `08` | `08:C61E` | `08:C3B0` | Request bit first. |
| `08:C3B4` | `5C C6` | `08` | `08:C65C` | `08:C3B3` | Request shaft independently. |
| `08:C424` | `67 B9 04` | encoded | `04:B967` | `08:C423` | Preserves the 16-bit A flag used by the following phase word store. |
| `08:C34E` | `49 C7` | `08` | `08:C749` | `08:C34D` | Signal-sensitive redraw for a role-zero waiting record. |
| `08:C363` | `33 D9 02` | encoded | `02:D933` | `08:C362` | Release this projectile slot. |
| `07:F0EF` | `17 D9 02` | encoded | `02:D917` | `07:F0EE` | Release and rearm the base placement. |
| `08:C46F` | `2E C7` | `08` | `08:C72E` | `08:C46E` | Check for an already broken hub before spin displacement. |
| `08:C48D` | `2E C7` | `08` | `08:C72E` | `08:C48C` | Check for an already broken hub before release allocation. |
| `08:C4A8` | `2E C7` | `08` | `08:C72E` | `08:C4A7` | Check for an already broken hub before bore movement. |
| `08:C4EF` | `2E C7` | `08` | `08:C72E` | `08:C4EE` | Check for an already broken hub before pause decrement. |
| `08:C507` | `2E C7` | `08` | `08:C72E` | `08:C506` | Check for an already broken hub before vibration decrement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DC7B

Alternate scan for the eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DC7B   8   8   REP #$20
00:DC7D  16   8   LDA #$1318        ; Start at $1318 when $1F26 selected the alternate projectile pass at $00:D9B1.
00:DC80  16   8   TCD
00:DC81  16   8   SEP #$30          ; Normalize A and indices to bytes before testing each active header.
00:DC83   8   8   LDA $00
00:DC85   8   8   BEQ $00:DC96      ; Zero skips this slot.
00:DC87   8   8   BPL $00:DC8E      ; Positive occupied records use only the previous submission flag. A fresh Drill Waying part starts at $01 and sets $40 on initialization, leaving bit 7 clear.
00:DC89   8   8   JSR $DCB3         ; Negative headers skip the coordinate backup and enter the ID dispatch directly.
00:DC8C   8   8   BRA $00:DC96      ; Recheck the pass selector after the call.
```

### 00:DC8E

Recheck submission without running the part controller.

```asm
; Source    M   X   Instruction       Interpretation
00:DC8E   8   8   LDA $0E
00:DC90   8   8   BPL $00:DC96      ; Skip even the range check if +$0E bit 7 is clear.
00:DC92   8   8   JSL $02D636       ; For a previously submitted positive slot, $02:D636 retests X in [-32,288) and Y in [-32,256) relative to integer scroll. No hub, bit or shaft phase runs here.
00:DC96   8   8   LDA $1F26
00:DC99   8   8   BEQ $00:DC68      ; A cleared $1F26 returns to the ordinary scan's advance point.
00:DC9B   8   8   REP #$21          ; Use a word direct-page value and clear carry for the next slot.
00:DC9D  16   8   TDC
00:DC9E  16   8   ADC #$0040
00:DCA1  16   8   CMP #$1518        ; Stop before $1518 with a $40-byte stride.
00:DCA4  16   8   BCC $00:DC80
00:DCA6  16   8   SEP #$30
00:DCA8   8   8   RTS
```

### 00:DCA9

Ordinary projectile history and ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save integer X to +$22 before the ordinary projectile call.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save integer Y to +$24.
00:DCB3  16   8   SEP #$20          ; Alternate negative headers enter here with byte A, skipping both backups.
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear the previous submission bit before dispatch.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double the byte ID. $14 selects offset $28.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Read the program-bank word at $00:F900.
```

### 00:DCE2

Alternate scan for the base actor pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DCE2   8   8   REP #$20
00:DCE4  16   8   LDA #$0D18        ; The independent $1F27 branch at $00:D9CB starts the enemy scan at $0D18.
00:DCE7  16   8   TCD
00:DCE8  16   8   SEP #$30          ; Byte A and byte indices for each slot.
00:DCEA   8   8   LDA $00
00:DCEC   8   8   BEQ $00:DCFD      ; An empty slot goes straight to the selector recheck.
00:DCEE   8   8   BPL $00:DCF5      ; A positive base header takes the redraw-only branch.
00:DCF0   8   8   JSR $DD1A         ; A negative header can still execute actor logic without the ordinary coordinate backup.
00:DCF3   8   8   BRA $00:DCFD      ; Continue to the per-slot test.
```

### 00:DCF5

Distinguish the enemy redraw window from the projectile window.

```asm
; Source    M   X   Instruction       Interpretation
00:DCF5   8   8   LDA $0E
00:DCF7   8   8   BPL $00:DCFD      ; Require the retained +$0E high bit for this path.
00:DCF9   8   8   JSL $02D611       ; $02:D611 tests X in [-96,352) and Y in [-80,304). This branch does not decrement the base's blink timer.
00:DCFD   8   8   LDA $1F27
00:DD00   8   8   BEQ $00:DCCF      ; If $1F27 cleared, continue through the ordinary increment path.
00:DD02   8   8   REP #$21
00:DD04  16   8   TDC
00:DD05  16   8   ADC #$0040        ; Advance the direct page by $40 bytes.
00:DD08  16   8   CMP #$10D8        ; The exclusive bound $10D8 gives fifteen enemy slots.
00:DD0B  16   8   BCC $00:DCE7
00:DD0D  16   8   SEP #$30
00:DD0F   8   8   RTS
```

### 00:DD10

Ordinary enemy history and ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save the previous integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save the previous integer Y.
00:DD1A  16   8   SEP #$20          ; Negative headers in the alternate scan can also enter here.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Reset the submission bit before executing this actor.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; ID $2B doubles to byte offset $56.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; The program-bank word at $00:FA85 selects the base veneer.
```

### 00:F99D

Projectile ID $14 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F99D   8   8   JSL $08C26F       ; Long-call the common hub, bit and shaft dispatcher.
00:F9A1   8   8   RTS
```

### 00:FBDE

Enemy ID $2B veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FBDE   8   8   JSL $07F05A       ; Long-call the fixed base. Its ordinary pass follows the projectile scan.
00:FBE2   8   8   RTS               ; The rearm path can return with wide indices. RTS is width-independent.
```

### 02:D8DE

Find the first available projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30          ; Use word A and indices for the search.
02:D8E0  16  16   LDX #$1318        ; Each call starts again at $1318.
02:D8E3  16  16   LDA $0000,X       ; Test the two-byte header, including the mode byte.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word takes the success path.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance one $40-byte record.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; The last valid base is $14D8.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns byte one and Z clear, with X still wide.
02:D8F7   8  16   RTL
```

### 02:D8F8

Write the provisional receiver even on a vacancy probe.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20          ; Only A returns to byte size.
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Store $03 at +$28 of the selected record before the caller decides whether to claim it.
02:D8FF   8  16   SEP #$22          ; Force Z set for success. A still contains $03.
02:D901   8  16   RTL
```

### 07:F05A

Dispatch the fixed base by mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F05A   8   8   LDX $01           ; The mode byte directly indexes six little-endian program-bank words.
07:F05C   8   8   JSR ($F060,X)     ; Normal offsets $00, $02 and $04 select setup, tracking and blink cleanup.
07:F05F   8   8   RTL               ; The cleanup path can leave X wide. RTL is unaffected.
```

### 07:F06C

Initialize the base and test for four vacancies.

```asm
; Source    M   X   Instruction       Interpretation
07:F06C   8   8   JSL $02E15C       ; $02:E15C uses five bytes per one-based ID. With DB=$06 the row at $E28E + 5*($2B-1) = $E360 supplies damage 3, HP 15 and receiver 2.
07:F070   8   8   LDA #$04
07:F072   8   8   STA $12
07:F074   8   8   LDA #$01
07:F076   8   8   STA $30           ; Keep base immunity nonzero.
07:F078   8   8   STZ $2F
07:F07A   8   8   LDA #$02
07:F07C   8   8   STA $01           ; Select normal mode, initially substate zero.
07:F07E   8   8   STZ $02
07:F080   8   8   STZ $1F
07:F082   8   8   LDA #$00
07:F084   8   8   JSL $04B967       ; Initialize the base's selector. The service preserves P.
07:F088   8   8   STZ $1E
07:F08A   8   8   STZ $1F
07:F08C   8   8   STZ $36           ; Clear the failure or blink countdown.
07:F08E   8   8   STZ $37           ; Reset the recursive success count.
07:F090   8   8   LDA #$00
07:F092   8   8   STA $3B           ; Clear the signal shared with the parts.
07:F094   8   8   JSR $F184         ; Check four records without reserving them permanently.
07:F097   8   8   BEQ $07:F0A0      ; A zero result admits the hub.
07:F099   8   8   LDA #$04
07:F09B   8   8   STA $01           ; Failure sets mode and substate to four. The probe has already set a one-tick cleanup countdown.
07:F09D   8   8   STA $02
07:F09F   8   8   RTS
```

### 07:F0A0

Reserve only the hub, then adjust the base.

```asm
; Source    M   X   Instruction       Interpretation
07:F0A0   8   8   JSR $F115         ; Search again after undoing temporary marks.
07:F0A3   8   8   REP #$20
07:F0A5  16   8   LDA $08
07:F0A7  16   8   CLC
07:F0A8  16   8   ADC #$0008        ; Move the base eight pixels down from the integer coordinate copied to the hub.
07:F0AB  16   8   STA $08
07:F0AD  16   8   STZ $1A           ; Clear the two speed words.
07:F0AF  16   8   STZ $1C
07:F0B1  16   8   LDA #$C3AF
07:F0B4  16   8   STA $20           ; Set the base collision descriptor pointer to $C3AF.
07:F0B6  16   8   SEP #$20
07:F0B8   8   8   RTS
```

### 07:F0D1

Update the active base.

```asm
; Source    M   X   Instruction       Interpretation
07:F0D1   8   8   JSL $02D636       ; Submit through the ordinary range helper.
07:F0D5   8   8   JSL $04CB74       ; Run the weapon service. The initialized immunity byte inhibits its ordinary scan.
07:F0D9   8   8   LDX $02           ; Load the byte substate after the service restores short indices.
07:F0DB   8   8   JSR ($F0DF,X)     ; Offsets zero and two publish readiness or inspect the hub.
07:F0DE   8   8   RTS
```

### 07:F0E3

Publish the terminal signal after the blink decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:F0E3   8   8   JSR $F159         ; Run the pre-decrement visibility decision.
07:F0E6   8   8   LDA $36
07:F0E8   8   8   BNE $07:F0F2      ; A remaining nonzero count keeps the base active.
07:F0EA   8   8   LDA #$02
07:F0EC   8   8   STA $3B           ; Publish two before freeing the placement.
07:F0EE   8   8   JSL $02D917       ; $02:D917 rearms the marker and clears header words. It leaves +$3B in the released record.
```

### 07:F0F2

Return from the cleanup pass.

```asm
; Source    M   X   Instruction       Interpretation
07:F0F2   8  16   RTS               ; Both the early byte-index path and the wide-index cleanup return here. RTS is width-independent.
```

### 07:F0F3

Release the hub's attachment wait.

```asm
; Source    M   X   Instruction       Interpretation
07:F0F3   8   8   LDA #$02
07:F0F5   8   8   STA $02           ; The next hub pass can read the nonzero base substate.
07:F0F7   8   8   RTS
```

### 07:F0F8

Observe the hub after projectile processing.

```asm
; Source    M   X   Instruction       Interpretation
07:F0F8   8   8   REP #$10
07:F0FA   8  16   LDX $3E           ; Read the two-byte hub pointer with wide X.
07:F0FC   8  16   LDA $0011,X
07:F0FF   8  16   STA $11           ; Copy its orientation before testing the mode.
07:F101   8  16   LDA $0001,X
07:F104   8  16   CMP #$04
07:F106   8  16   BNE $07:F112      ; Only mode $04 starts the base blink.
07:F108   8  16   LDA #$60
07:F10A   8  16   STA $36           ; Set the actual blink counter to 96 on the base.
07:F10C   8  16   LDA #$04
07:F10E   8  16   STA $01           ; Switch both the base mode and substate to $04.
07:F110   8  16   STA $02
07:F112   8  16   SEP #$10
07:F114   8   8   RTS
```

### 07:F115

Install the hub with two initial links back to the base.

```asm
; Source    M   X   Instruction       Interpretation
07:F115   8   8   REP #$10
07:F117   8  16   JSL $02D8DE       ; Reserve the first vacancy after the recursive search.
07:F11B   8  16   BNE $07:F156      ; On failure, leave without installing a link.
07:F11D   8  16   INC $0000,X       ; Claim the record by incrementing the low header byte.
07:F120   8  16   LDA #$14
07:F122   8  16   STA $000A,X       ; Store projectile ID $14.
07:F125   8  16   LDA $18
07:F127   8  16   STA $0018,X
07:F12A   8  16   LDA $16
07:F12C   8  16   STA $0016,X
07:F12F   8  16   LDA $11
07:F131   8  16   STA $0011,X
07:F134   8  16   LDA $27
07:F136   8  16   STA $0027,X       ; Pass HP from the base.
07:F139   8  16   LDA $26
07:F13B   8  16   STA $0026,X       ; Pass contact damage.
07:F13E   8  16   STZ $000B,X       ; Subtype zero selects the hub initializer.
07:F141   8  16   REP #$20
07:F143  16  16   LDA $05
07:F145  16  16   STA $0005,X       ; Copy integer X only. The destination keeps its own +$04 fraction.
07:F148  16  16   LDA $08
07:F14A  16  16   STA $0008,X       ; Copy integer Y only.
07:F14D  16  16   TDC
07:F14E  16  16   STA $003E,X       ; Hub +$3E initially points to the base.
07:F151  16  16   STA $003C,X       ; Hub +$3C keeps the owner link even after bit attachment.
07:F154  16  16   STX $3E           ; The base now points to the hub at +$3E.
07:F156  16  16   SEP #$30          ; Failure arrives with byte A, while success leaves A wide. Normalize A and indices on both paths.
07:F158   8   8   RTS
```

### 07:F159

Classify the blink countdown before changing it.

```asm
; Source    M   X   Instruction       Interpretation
07:F159   8   8   LDA #$00
07:F15B   8   8   STA $3B           ; Default the signal to hidden.
07:F15D   8   8   LDA $36
07:F15F   8   8   CMP #$20
07:F161   8   8   BPL $07:F16F      ; For the reachable range 1..96, a nonnegative byte subtraction selects counts at least 32.
07:F163   8   8   CMP #$10
07:F165   8   8   BPL $07:F175      ; Counts 16..31 use the intermediate mask.
07:F167   8   8   CMP #$02          ; The following AND overwrites the comparison's zero and sign flags.
07:F169   8   8   AND #$07
07:F16B   8   8   BNE $07:F181      ; For 1..15 only multiples of eight reach publication.
07:F16D   8   8   BRA $07:F179      ; Jump to the visible path.
```

### 07:F16F

Blink on even counts in the high range.

```asm
; Source    M   X   Instruction       Interpretation
07:F16F   8   8   AND #$01
07:F171   8   8   BNE $07:F181      ; Odd counts skip publication.
07:F173   8   8   BRA $07:F179      ; Even counts publish one.
```

### 07:F175

Publish the visibility bit before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
07:F175   8   8   AND #$03          ; For 16..31 choose multiples of four.
07:F177   8   8   BNE $07:F181      ; Other counts go to the same decrement.
07:F179   8   8   LDA #$01
07:F17B   8   8   STA $3B           ; Signal one permits linked submissions during their next pass.
07:F17D   8   8   JSL $02D636       ; Request a base submission for this count.
07:F181   8   8   DEC $36           ; A failed admission starts at one and falls directly to zero.
07:F183   8   8   RTS
```

### 07:F184

Recursively test up to four free records.

```asm
; Source    M   X   Instruction       Interpretation
07:F184   8   8   REP #$10
07:F186   8  16   JSL $02D8DE       ; The allocator sets Z explicitly on success.
07:F18A   8  16   BNE $07:F1A6      ; A failed level sets +$36 to one.
07:F18C   8  16   INC $37           ; Count each search success, including the last.
07:F18E   8  16   LDA $37
07:F190   8  16   CMP #$04
07:F192   8  16   BEQ $07:F1A1      ; The fourth result needs no occupancy mark. It has already received +$28 = $03.
07:F194   8  16   INC $0000,X       ; Temporarily claim only earlier vacancies.
07:F197   8  16   PHX               ; Save the wide slot address across recursion.
07:F198   8  16   JSR $F184         ; Nested returns normalize indices to bytes.
```

### 07:F19B

Undo only the temporary header marks.

```asm
; Source    M   X   Instruction       Interpretation
07:F19B   8   8   REP #$10          ; Widen indices again before recovering the saved word.
07:F19D   8  16   PLX
07:F19E   8  16   STZ $0000,X       ; Zero the temporary low header byte. No store restores the old receiver at +$28.
07:F1A1   8  16   SEP #$10          ; The fourth success joins the unwind here without a mark to undo.
07:F1A3   8   8   LDA $36           ; Each layer returns the shared failure byte.
07:F1A5   8   8   RTS
```

### 07:F1A6

Report fewer than four vacancies.

```asm
; Source    M   X   Instruction       Interpretation
07:F1A6   8  16   SEP #$10
07:F1A8   8   8   LDA #$01          ; Use one for both the failure result and the short cleanup countdown.
07:F1AA   8   8   STA $36           ; Publish it to the caller and all recursive levels.
07:F1AC   8   8   RTS
```

### 08:C26F

Dispatch projectile ID $14 by mode.

```asm
; Source    M   X   Instruction       Interpretation
08:C26F   8   8   LDX $01           ; Use the mode byte directly, with six words at $C275..$C280.
08:C271   8   8   JSR ($C275,X)     ; Offsets zero, two and four select initialization, role logic and retirement.
08:C274   8   8   RTL
```

### 08:C281

Set shared part state before subtype initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C281   8   8   SEP #$20
08:C283   8   8   LDA #$02
08:C285   8   8   STA $01           ; Select active mode two.
08:C287   8   8   STZ $03           ; Begin at phase zero.
08:C289   8   8   STZ $2F
08:C28B   8   8   LDA #$40
08:C28D   8   8   TSB $00           ; Set bit 6 of the occupied header. This operation does not set bit 7 for the alternate scan.
08:C28F   8   8   LDA $11
08:C291   8   8   STA $10           ; Save the initial orientation.
08:C293   8   8   STZ $1F           ; Clear the acceleration bytes, then both speed words.
08:C295   8   8   STZ $1E
08:C297   8   8   REP #$20
08:C299  16   8   STZ $1C
08:C29B  16   8   STZ $1A
08:C29D  16   8   SEP #$20
08:C29F   8   8   LDX $0B           ; Subtype is already a byte displacement.
08:C2A1   8   8   JSR ($C2A5,X)     ; The three program-bank words at $C2A5 select hub, bit or shaft.
08:C2A4   8   8   RTS
```

### 08:C2AB

Initialize the mobile hub.

```asm
; Source    M   X   Instruction       Interpretation
08:C2AB   8   8   LDA #$06
08:C2AD   8   8   STA $12
08:C2AF   8   8   STZ $30           ; Unlike the base, clear immunity.
08:C2B1   8   8   LDA #$02
08:C2B3   8   8   STA $28           ; Use receiver two, overwriting the allocator's provisional value.
08:C2B5   8   8   STZ $39           ; Clear the shaft stop request.
08:C2B7   8   8   REP #$20
08:C2B9  16   8   LDA $08
08:C2BB  16   8   CLC
08:C2BC  16   8   ADC #$FFFB        ; Subtract five from integer Y.
08:C2BF  16   8   STA $08
08:C2C1  16   8   STA $37           ; Save this adjusted integer as the return target.
08:C2C3  16   8   LDA #$D301
08:C2C6  16   8   STA $20           ; Install collision pointer $D301.
08:C2C8  16   8   SEP #$20
08:C2CA   8   8   LDA #$01
08:C2CC   8   8   JSL $04B967       ; Load selector one.
08:C2D0   8   8   STZ $02           ; Role zero selects the movable hub.
08:C2D2   8   8   RTS
```

### 08:C2D3

Initialize the bit.

```asm
; Source    M   X   Instruction       Interpretation
08:C2D3   8   8   LDA #$08
08:C2D5   8   8   STA $12
08:C2D7   8   8   LDA #$01
08:C2D9   8   8   STA $30           ; Set immunity.
08:C2DB   8   8   LDA #$0D
08:C2DD   8   8   STA $28           ; Install receiver $0D.
08:C2DF   8   8   REP #$20
08:C2E1  16   8   LDA #$D30B
08:C2E4  16   8   STA $20           ; Install collision pointer $D30B.
08:C2E6  16   8   LDA #$0004
08:C2E9  16   8   STA $37           ; The initial travel step is a word of four.
08:C2EB  16   8   SEP #$20
08:C2ED   8   8   LDA #$03
08:C2EF   8   8   JSL $04B967       ; Initialize the spin selector.
08:C2F3   8   8   LDA #$02
08:C2F5   8   8   STA $02           ; Role two selects the bit.
08:C2F7   8   8   LDA #$08
08:C2F9   8   8   STA $35           ; Count eight animation-gated spin steps.
08:C2FB   8   8   RTS
```

### 08:C2FC

Initialize the shaft.

```asm
; Source    M   X   Instruction       Interpretation
08:C2FC   8   8   LDA #$08
08:C2FE   8   8   STA $12
08:C300   8   8   LDA #$01
08:C302   8   8   STA $30           ; Set immunity.
08:C304   8   8   LDA #$0D
08:C306   8   8   STA $28           ; Install receiver $0D.
08:C308   8   8   STZ $39           ; Reset the descriptor index.
08:C30A   8   8   REP #$20
08:C30C  16   8   LDA $08
08:C30E  16   8   STA $37           ; Save the starting integer Y.
08:C310  16   8   LDA $D2EF         ; Read the first descriptor pointer using DB=$06.
08:C313  16   8   STA $20
08:C315  16   8   SEP #$20
08:C317   8   8   LDA #$06
08:C319   8   8   JSL $04B967       ; Initialize the extension selector.
08:C31D   8   8   LDA #$04
08:C31F   8   8   STA $02           ; Role four selects the shaft.
08:C321   8   8   RTS
```

### 08:C33D

Select the active part by role.

```asm
; Source    M   X   Instruction       Interpretation
08:C33D   8   8   LDX $02           ; The active role byte can be overwritten when entering retirement.
08:C33F   8   8   JSR ($C343,X)     ; Index the three words at $C343 by $00, $02 or $04.
08:C342   8   8   RTS
```

### 08:C349

Retire immediately or wait for the base's release signal.

```asm
; Source    M   X   Instruction       Interpretation
08:C349   8   8   LDA $02           ; Read +$02 afresh in mode $04. Do not infer it from the original subtype.
08:C34B   8   8   BNE $08:C362      ; A nonzero value bypasses the owner entirely and releases the part.
08:C34D   8   8   JSR $C749         ; Role zero checks whether the base requested a submission. Both a broken hub and an interrupted bit can arrive here.
08:C350   8   8   REP #$10
08:C352   8  16   LDX $3C           ; Address the fixed base through +$3C, not the hub through +$3E.
08:C354   8  16   LDA $0011,X
08:C357   8  16   STA $11           ; Copy the owner's current orientation.
08:C359   8  16   LDA $003B,X
08:C35C   8  16   SEP #$10
08:C35E   8   8   CMP #$02          ; Only signal two releases this waiting record.
08:C360   8   8   BNE $08:C366      ; Zero and one both retain ownership.
08:C362   8   8   JSL $02D933       ; $02:D933 clears words at offsets $00, $02, $0E and $2C.
08:C366   8   8   RTS
```

### 08:C367

Submit the hub before motion and check weapons after contact.

```asm
; Source    M   X   Instruction       Interpretation
08:C367   8   8   LDA #$01
08:C369   8   8   XBA
08:C36A   8   8   LDA #$40
08:C36C   8   8   JSL $02D5DA       ; The range routine uses the low byte $40 as margin.
08:C370   8   8   LDX $03
08:C372   8   8   JSR ($C39D,X)     ; Index five hub phases by the existing even offset in +$03.
08:C375   8   8   JSL $04CB31       ; The player contact pass follows phase movement.
08:C379   8   8   LDA $10
08:C37B   8   8   TSB $11
08:C37D   8   8   JSL $02E13F       ; Update orientation toward the player.
08:C381   8   8   LDA $11
08:C383   8   8   STA $10           ; Preserve the result for subsequent calls.
08:C385   8   8   JSL $04CB74       ; Check the weapon response after facing.
08:C389   8   8   BEQ $08:C391      ; Zero returns without the following changes.
08:C38B   8   8   BMI $08:C392      ; A negative result selects the broken-hub path.
08:C38D   8   8   LDA #$0E
08:C38F   8   8   TRB $11           ; Other nonzero results clear the indicated flags.
08:C391   8   8   RTS
```

### 08:C392

Set the broken hub's mode and waiting role.

```asm
; Source    M   X   Instruction       Interpretation
08:C392   8   8   LDA #$60
08:C394   8   8   STA $35           ; Write $60 to the hub's +$35. The base's own +$36 controls the blink duration.
08:C396   8   8   LDA #$04
08:C398   8   8   STA $01           ; Set mode four immediately so a later bit slot can see it.
08:C39A   8   8   STZ $02           ; A zero role selects the owner-dependent retirement path.
08:C39C   8   8   RTS
```

### 08:C3A7

Wait for the base before attaching parts.

```asm
; Source    M   X   Instruction       Interpretation
08:C3A7   8   8   REP #$10
08:C3A9   8  16   LDX $3E           ; Before a successful bit allocation +$3E still identifies the base.
08:C3AB   8  16   LDA $0002,X
08:C3AE   8  16   BEQ $08:C3BA      ; Zero defers both attempts.
08:C3B0   8  16   JSR $C61E         ; The bit request returns with short indices, even on failure.
```

### 08:C3B3

Try the shaft independently, then advance.

```asm
; Source    M   X   Instruction       Interpretation
08:C3B3   8   8   JSR $C65C         ; Try the shaft whether the bit was allocated or not.
08:C3B6   8   8   LDA #$02
08:C3B8   8   8   STA $03           ; Advance to the alignment wait without inspecting the allocation result.
08:C3BA   8   8   SEP #$10          ; Also reached from the no-handshake branch with wide X. SEP normalizes both paths.
08:C3BC   8   8   RTS
```

### 08:C3BD

Wait for the bit-to-hub alignment.

```asm
; Source    M   X   Instruction       Interpretation
08:C3BD   8   8   REP #$30
08:C3BF  16  16   LDX $3E           ; Use the current +$3E pointer. Failure to install a bit leaves the base address here.
08:C3C1  16  16   LDA $0008,X
08:C3C4  16  16   CLC
08:C3C5  16  16   ADC #$0010        ; Add sixteen pixels to the linked integer Y.
08:C3C8  16  16   CMP $08
08:C3CA  16  16   SEP #$20
08:C3CC   8  16   BNE $08:C3D2      ; Do not proceed until this equals the hub's integer Y.
08:C3CE   8  16   LDA #$04
08:C3D0   8  16   STA $03           ; Move to the lock and release monitor.
08:C3D2   8  16   SEP #$10
08:C3D4   8   8   RTS
```

### 08:C3D5

Monitor the bit phase and mode separately.

```asm
; Source    M   X   Instruction       Interpretation
08:C3D5   8   8   REP #$10
08:C3D7   8  16   LDX $3E           ; Read the attached bit record.
08:C3D9   8  16   LDA $0003,X
08:C3DC   8  16   CMP #$08
08:C3DE   8  16   BNE $08:C3E4      ; Only bit phase $08 requests the extension lock.
08:C3E0   8  16   LDA #$01
08:C3E2   8  16   STA $39           ; Publish the shaft stop flag.
08:C3E4   8  16   LDA $0001,X
08:C3E7   8  16   CMP #$04
08:C3E9   8  16   BEQ $08:C3EE      ; Bit mode four arms the return sequence. This branch still has 16-bit indices.
08:C3EB   8  16   SEP #$30          ; Otherwise normalize both widths and wait.
08:C3ED   8   8   RTS
```

### 08:C3EE

Arm the return with positive-down motion of 96/256 pixel.

```asm
; Source    M   X   Instruction       Interpretation
08:C3EE   8  16   REP #$20
08:C3F0  16  16   LDA #$FFA0
08:C3F3  16  16   STA $1C           ; Native positive-up velocity $FFA0 is -96 in signed Q8.
08:C3F5  16  16   SEP #$30          ; Normalize widths before the timer and script writes.
08:C3F7   8   8   LDA #$30
08:C3F9   8   8   STA $35           ; Set the hold count to 48.
08:C3FB   8   8   LDA #$07
08:C3FD   8   8   JSL $04B967       ; Select the return animation.
08:C401   8   8   LDA #$06
08:C403   8   8   STA $03           ; Phase $06 handles both the initial delay and the return.
08:C405   8   8   RTS
```

### 08:C406

Return home and clear the horizontal fraction on the rest transition.

```asm
; Source    M   X   Instruction       Interpretation
08:C406   8   8   DEC $35           ; Decrement before deciding whether to integrate.
08:C408   8   8   BNE $08:C42C      ; Nonzero goes straight to the width reset at $C42C.
08:C40A   8   8   INC $35           ; Restore one so later visits also integrate.
08:C40C   8   8   JSL $02D7C2       ; With zero acceleration, $02:D7C2 integrates X from +$04 and Y from +$07 in positive-up convention.
08:C410   8   8   JSL $04B94A       ; Advance the pose before testing home Y.
08:C414   8   8   REP #$20          ; Set A to 16 bits. Index registers remain bytes.
08:C416  16   8   LDA $08
08:C418  16   8   CMP $37
08:C41A  16   8   BMI $08:C42C      ; Continue while bit 15 of wrapped integer Y minus home Y is set.
08:C41C  16   8   LDA $37
08:C41E  16   8   STA $08           ; Store only the Y integer at +$08..+$09, retaining fractional Y at +$07.
08:C420  16   8   LDA #$0001
08:C423  16   8   JSL $04B967       ; The selector routine saves status at $04:B967 and restores it at $04:B9B0. A is still 16-bit on return.
08:C427  16   8   LDA #$0008        ; The immediate is a full word, $0008.
08:C42A  16   8   STA $03           ; Word STA writes phase $08 to +$03 and zero to the horizontal fraction +$04. This also changes the record a later projectile may inherit.
08:C42C  16   8   SEP #$20          ; Restore byte A. The countdown branch also enters here, already in byte mode.
08:C42E   8   8   RTS
```

### 08:C42F

Stationary hub phase.

```asm
; Source    M   X   Instruction       Interpretation
08:C42F   8   8   RTS               ; No motion in this phase. The outer player and weapon checks still run.
```

### 08:C430

Run the active bit phase, then inspect the hub a second time.

```asm
; Source    M   X   Instruction       Interpretation
08:C430   8   8   LDA #$01
08:C432   8   8   XBA
08:C433   8   8   LDA #$40
08:C435   8   8   JSL $02D5DA       ; Submit before checking the hub. Rendered visibility is a separate question from motion and retention.
08:C439   8   8   LDA $03
08:C43B   8   8   CMP #$06
08:C43D   8   8   BEQ $08:C443      ; Phase six skips animation advancement only.
08:C43F   8   8   JSL $04B94A       ; Other phases can advance the animation even when the hub has already broken.
08:C443   8   8   LDX $03
08:C445   8   8   JSR ($C464,X)     ; All five phase handlers below first call $C72E before any phase-specific motion or effect.
08:C448   8   8   REP #$10          ; The outer routine always resumes here after the phase RTS, even on a failed precheck.
08:C44A   8  16   LDX $3E           ; Load the hub address again.
08:C44C   8  16   LDA $0001,X
08:C44F   8  16   CMP #$04
08:C451   8  16   BEQ $08:C45B      ; A broken hub enters $C45B, overriding the temporary +$02 written by $C72E.
08:C453   8  16   LDA $0011,X
08:C456   8  16   STA $11           ; While the hub is intact copy its orientation.
08:C458   8  16   SEP #$10
08:C45A   8   8   RTS
```

### 08:C45B

Convert an interrupted bit into a waiting record.

```asm
; Source    M   X   Instruction       Interpretation
08:C45B   8  16   SEP #$10
08:C45D   8   8   LDA #$04
08:C45F   8   8   STA $01           ; Keep mode four.
08:C461   8   8   STZ $02           ; Replace the temporary role four with zero. The next $C349 dispatch will consult base +$3B.
08:C463   8   8   RTS
```

### 08:C46E

Check for a broken hub before a spin step.

```asm
; Source    M   X   Instruction       Interpretation
08:C46E   8   8   JSR $C72E         ; Call the shared precheck even when an animation flag would otherwise move the bit.
08:C471   8   8   BNE $08:C48B      ; A set result jumps directly to RTS at $C48B.
08:C473   8   8   LDA $0F
08:C475   8   8   BEQ $08:C48B      ; No animation marker also skips movement.
08:C477   8   8   REP #$20
08:C479  16   8   LDA $08
08:C47B  16   8   SEC
08:C47C  16   8   SBC #$0002
08:C47F  16   8   STA $08           ; Only the surviving path rises two pixels.
08:C481  16   8   SEP #$20
08:C483   8   8   DEC $35
08:C485   8   8   BNE $08:C48B      ; Wait for all eight accepted steps.
08:C487   8   8   LDA #$02
08:C489   8   8   STA $03           ; Select the release phase.
08:C48B   8   8   RTS
```

### 08:C48C

Check the hub before the release effect.

```asm
; Source    M   X   Instruction       Interpretation
08:C48C   8   8   JSR $C72E
08:C48F   8   8   BNE $08:C4A6      ; A broken hub skips effect allocation and timer changes.
08:C491   8   8   JSR $C6DC         ; Try the release effect only after the check.
08:C494   8   8   LDA #$01
08:C496   8   8   STA $35           ; Arm a single pause tick.
08:C498   8   8   LDA #$06
08:C49A   8   8   STA $03           ; Select pause phase six.
08:C49C   8   8   LDA #$04
08:C49E   8   8   STA $36           ; Save travel phase four as the destination.
08:C4A0   8   8   LDA #$F9
08:C4A2   8   8   STA $2A           ; The signed vertical map offset is -7 pixels.
08:C4A4   8   8   STZ $29
08:C4A6   8   8   RTS
```

### 08:C4A7

Check the hub before travel and the ceiling sample.

```asm
; Source    M   X   Instruction       Interpretation
08:C4A7   8   8   JSR $C72E
08:C4AA   8   8   BNE $08:C4D7      ; A broken hub bypasses travel, motion transfer and ceiling contact.
08:C4AC   8   8   REP #$20
08:C4AE  16   8   LDA $08
08:C4B0  16   8   SEC
08:C4B1  16   8   SBC $37
08:C4B3  16   8   STA $08           ; Subtract the two-byte travel step from the integer Y coordinate.
08:C4B5  16   8   SEP #$20
08:C4B7   8   8   JSR $C71E         ; Place the hub before the final alignment.
08:C4BA   8   8   DEC $35
08:C4BC   8   8   BEQ $08:C4D8      ; An exhausted countdown selects vibration setup.
08:C4BE   8   8   LDA $36
08:C4C0   8   8   BNE $08:C4D7      ; After a hit, keep counting without probing again.
08:C4C2   8   8   INC $35           ; Otherwise undo this decrement before sampling the map.
08:C4C4   8   8   JSL $04BE4F
08:C4C8   8   8   AND #$7F          ; Ignore bit 7 only.
08:C4CA   8   8   BEQ $08:C4D7
08:C4CC   8   8   JSR $C69C         ; Attempt the first-contact effect.
08:C4CF   8   8   STZ $37
08:C4D1   8   8   LDA #$02
08:C4D3   8   8   STA $37           ; Reduce the low step byte from four to two.
08:C4D5   8   8   INC $36           ; Mark that the first contact occurred.
08:C4D7   8   8   RTS
```

### 08:C4D8

Align the bit for vibration without realigning the hub.

```asm
; Source    M   X   Instruction       Interpretation
08:C4D8   8   8   REP #$20
08:C4DA  16   8   LDA $08
08:C4DC  16   8   STA $37           ; Reuse the step word to store pre-alignment integer Y.
08:C4DE  16   8   AND #$FFFD        ; Clear bit 1 of Y, preserving bit 0.
08:C4E1  16   8   STA $08
08:C4E3  16   8   SEP #$20
08:C4E5   8   8   LDA #$30
08:C4E7   8   8   STA $35           ; Start a 48-count timer.
08:C4E9   8   8   LDA #$08
08:C4EB   8   8   STA $03           ; Select phase eight.
08:C4ED   8   8   RTS
```

### 08:C4EE

Check the hub before leaving the one-tick pause.

```asm
; Source    M   X   Instruction       Interpretation
08:C4EE   8   8   JSR $C72E
08:C4F1   8   8   BNE $08:C505      ; A broken hub skips the pause countdown too.
08:C4F3   8   8   DEC $35
08:C4F5   8   8   BNE $08:C505      ; Return while ticks remain.
08:C4F7   8   8   LDA $36
08:C4F9   8   8   STA $03           ; Restore the stored destination phase.
08:C4FB   8   8   CMP #$04
08:C4FD   8   8   BNE $08:C503      ; Only phase four loads the seven-step count.
08:C4FF   8   8   LDA #$07
08:C501   8   8   STA $35           ; Initialize the contact countdown.
08:C503   8   8   STZ $36           ; Clear the first-contact flag.
08:C505   8   8   RTS
```

### 08:C506

Check the hub even on the last vibration tick.

```asm
; Source    M   X   Instruction       Interpretation
08:C506   8   8   JSR $C72E
08:C509   8   8   BNE $08:C525      ; If broken, jump directly to $C525. The outer tail still changes the role to zero.
08:C50B   8   8   DEC $35
08:C50D   8   8   BEQ $08:C51F      ; An intact hub and expired timer instead reach $C51F.
08:C50F   8   8   LDA $08
08:C511   8   8   EOR #$02
08:C513   8   8   STA $08           ; Toggle bit 1 of the bit's integer Y.
08:C515   8   8   LDA #$45
08:C517   8   8   JSL $01802B
08:C51B   8   8   JSR $C71E         ; Propagate the displacement to the hub.
08:C51E   8   8   RTS
```

### 08:C51F

Normal bit completion keeps the nonzero retirement role.

```asm
; Source    M   X   Instruction       Interpretation
08:C51F   8   8   LDA #$04
08:C521   8   8   STA $01           ; Store mode four on natural expiry.
08:C523   8   8   STA $02           ; Store role four. An intact hub leaves this intact, causing release on the following dispatch.
08:C525   8   8   RTS               ; An interrupted phase can also return here without executing either of those stores.
```

### 08:C526

Keep the shaft's collapse decision separate from the bit.

```asm
; Source    M   X   Instruction       Interpretation
08:C526   8   8   LDA $03
08:C528   8   8   CMP #$06
08:C52A   8   8   BEQ $08:C53C      ; In shaft phase six skip the three contact services.
08:C52C   8   8   LDA #$80
08:C52E   8   8   STA $2C           ; Mark the shaft before checking the player, wall side and vehicle.
08:C530   8   8   JSL $04DD5A
08:C534   8   8   JSL $04CA30
08:C538   8   8   JSL $04BF72       ; The vehicle check still precedes the shaft phase and broken-hub checks.
08:C53C   8   8   LDX $03
08:C53E   8   8   JSR ($C562,X)     ; Four word entries select the shaft-specific subphase.
08:C541   8   8   LDA $01
08:C543   8   8   CMP #$04
08:C545   8   8   BEQ $08:C561      ; If the phase itself selected retirement, return without overwriting it.
08:C547   8   8   REP #$10
08:C549   8  16   LDX $3E
08:C54B   8  16   LDA $0001,X       ; Read current hub mode via the direct +$3E link.
08:C54E   8  16   CMP #$04
08:C550   8  16   BNE $08:C55A      ; A healthy hub only supplies orientation.
08:C552   8  16   LDA #$06
08:C554   8  16   STA $03           ; A broken hub selects shaft phase six, not the bit's mode-four wait.
08:C556   8  16   LDA #$30
08:C558   8  16   STA $35           ; Store $30 before copying the hub's orientation.
08:C55A   8  16   LDA $0011,X
08:C55D   8  16   STA $11
08:C55F   8  16   SEP #$10          ; Restore byte indices.
08:C561   8   8   RTS
```

### 08:C5D9

Run the shaft's collapse effect before polling the base.

```asm
; Source    M   X   Instruction       Interpretation
08:C5D9   8   8   LDA $39
08:C5DB   8   8   ASL A             ; Double the shaft index for the word tables. No local index clamp appears here.
08:C5DC   8   8   TAY
08:C5DD   8   8   REP #$20
08:C5DF  16   8   LDA #$0000
08:C5E2  16   8   STA $0000
08:C5E5  16   8   LDA $D38D,Y       ; Load the vertical origin adjustment.
08:C5E8  16   8   STA $0002
08:C5EB  16   8   LDA #$0010
08:C5EE  16   8   STA $0004         ; Use a horizontal mask of sixteen.
08:C5F1  16   8   LDA $D39F,Y       ; Read the vertical source width.
08:C5F4  16   8   LSR A
08:C5F5  16   8   CLC
08:C5F6  16   8   ADC $D39F,Y       ; Add its logical half back to the original width.
08:C5F9  16   8   STA $0006
08:C5FC  16   8   SEP #$20
08:C5FE   8   8   LDA #$07
08:C600   8   8   STA $0008
08:C603   8   8   JSL $04D6FB       ; Call the effect handler even on the last phase-six visit.
08:C607   8   8   JSR $C749         ; Check whether base signal one also requests submission.
08:C60A   8   8   REP #$10
08:C60C   8  16   LDX $3C           ; Reload the permanent base pointer.
08:C60E   8  16   LDA $003B,X
08:C611   8  16   SEP #$10
08:C613   8   8   CMP #$02
08:C615   8   8   BNE $08:C61D      ; Until signal two, retain the shaft.
08:C617   8   8   LDA #$04
08:C619   8   8   STA $01           ; Set mode four and leave a nonzero role, unlike an interrupted bit.
08:C61B   8   8   STA $02           ; Write role four so that the next mode-four dispatch releases the shaft directly at $C362.
08:C61D   8   8   RTS
```

### 08:C61E

Build the bit's two distinct links.

```asm
; Source    M   X   Instruction       Interpretation
08:C61E   8  16   REP #$10
08:C620   8  16   JSL $02D8DE       ; Search the eight-slot projectile pool afresh.
08:C624   8  16   BNE $08:C659      ; If unavailable, do not relink the hub.
08:C626   8  16   INC $0000,X
08:C629   8  16   LDA #$14
08:C62B   8  16   STA $000A,X       ; Reuse projectile ID $14.
08:C62E   8  16   LDA $18
08:C630   8  16   STA $0018,X
08:C633   8  16   LDA $16
08:C635   8  16   STA $0016,X
08:C638   8  16   LDA $10
08:C63A   8  16   STA $0011,X
08:C63D   8  16   LDA #$02
08:C63F   8  16   STA $000B,X       ; Set subtype two for bit initialization.
08:C642   8  16   REP #$20
08:C644  16  16   LDA $05
08:C646  16  16   STA $0005,X       ; Copy integer X only.
08:C649  16  16   LDA $08
08:C64B  16  16   STA $0008,X       ; Copy integer Y only.
08:C64E  16  16   LDA $3C
08:C650  16  16   STA $003C,X       ; Bit +$3C stores the base address copied from the hub.
08:C653  16  16   TDC
08:C654  16  16   STA $003E,X       ; Bit +$3E stores the current direct page, the hub.
08:C657  16  16   STX $3E           ; Only now repoint hub +$3E at the bit.
08:C659  16  16   SEP #$30          ; Failure arrives with byte A and wide X. Both paths restore byte A and indices.
08:C65B   8   8   RTS
```

### 08:C65C

Give the shaft direct links to the same two owners.

```asm
; Source    M   X   Instruction       Interpretation
08:C65C   8   8   REP #$10
08:C65E   8  16   JSL $02D8DE       ; Perform a new search even after the independent bit attempt.
08:C662   8  16   BNE $08:C699      ; Skip slot writes on exhaustion.
08:C664   8  16   INC $0000,X
08:C667   8  16   LDA #$14
08:C669   8  16   STA $000A,X       ; Store projectile ID $14.
08:C66C   8  16   LDA $18
08:C66E   8  16   STA $0018,X
08:C671   8  16   LDA $16
08:C673   8  16   STA $0016,X
08:C676   8  16   LDA $10
08:C678   8  16   STA $0011,X
08:C67B   8  16   LDA #$04
08:C67D   8  16   STA $000B,X       ; Subtype four selects the shaft setup.
08:C680   8  16   REP #$20
08:C682  16  16   LDA $05
08:C684  16  16   STA $0005,X       ; Copy integer X only.
08:C687  16  16   LDA $08
08:C689  16  16   SEC
08:C68A  16  16   SBC #$003B        ; Place integer Y 59 pixels above the hub.
08:C68D  16  16   STA $0008,X
08:C690  16  16   LDA $3C
08:C692  16  16   STA $003C,X       ; Copy the base address into shaft +$3C.
08:C695  16  16   TDC
08:C696  16  16   STA $003E,X       ; Set shaft +$3E to the hub without replacing the hub's own +$3E.
08:C699  16  16   SEP #$30          ; Both paths return in byte mode. On failure only X was wide.
08:C69B   8   8   RTS
```

### 08:C71E

Copy only the integer vertical coordinate to the hub.

```asm
; Source    M   X   Instruction       Interpretation
08:C71E   8   8   REP #$30
08:C720  16  16   LDX $3E           ; Load the wide hub pointer from bit +$3E.
08:C722  16  16   LDA $08
08:C724  16  16   CLC
08:C725  16  16   ADC #$0010        ; Use bit integer Y plus sixteen pixels.
08:C728  16  16   STA $0008,X       ; Write hub +$08..+$09, preserving both coordinate fractions here.
08:C72B  16  16   SEP #$30
08:C72D   8   8   RTS
```

### 08:C72E

Return a flag to every bit phase before its own work.

```asm
; Source    M   X   Instruction       Interpretation
08:C72E   8   8   LDA #$00
08:C730   8   8   TAY               ; Start Y at zero. The phase dispatcher supplies byte A and indices.
08:C731   8   8   REP #$10
08:C733   8  16   LDX $3E           ; Use wide X to address the hub.
08:C735   8  16   LDA $0001,X
08:C738   8  16   CMP #$04          ; Check the hub mode, not its health word or the base countdown.
08:C73A   8  16   BNE $08:C745      ; With an intact hub leave Y zero.
08:C73C   8  16   STA $01           ; Write mode four to this bit.
08:C73E   8  16   STA $02           ; The same value temporarily sets role four.
08:C740   8  16   LDA #$30
08:C742   8  16   STA $35           ; Write $30 to the bit timer.
08:C744   8  16   INY               ; Return one via Y when the hub was already broken.
08:C745   8  16   SEP #$10
08:C747   8   8   TYA               ; TYA supplies the zero flag used by every phase's BNE. The subsequent outer check replaces the temporary role.
08:C748   8   8   RTS
```

### 08:C749

Only submit waiting parts on the base's visible ticks.

```asm
; Source    M   X   Instruction       Interpretation
08:C749   8   8   REP #$10
08:C74B   8  16   LDX $3C           ; Read the base via the permanent +$3C link.
08:C74D   8  16   LDA $003B,X       ; Use the base's previous signal when projectile slots run first.
08:C750   8  16   SEP #$10
08:C752   8   8   CMP #$01
08:C754   8   8   BEQ $08:C757      ; Only one runs the range check. Zero and terminal two return here.
08:C756   8   8   RTS
```

### 08:C757

Submit a waiting part with the ordinary hub margin.

```asm
; Source    M   X   Instruction       Interpretation
08:C757   8   8   LDA #$01
08:C759   8   8   XBA
08:C75A   8   8   LDA #$40          ; The low byte passed to the range service is $40.
08:C75C   8   8   JSL $02D5DA       ; Call the range and submission helper. The caller still checks for terminal signal two separately.
08:C760   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-DrillWaying.md`
- `docs/enemies/native/projectile-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3DrillWayingReviewTests.cs`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`

## Open questions

- DrillWaying.AdvanceBit checks Disabled after advancing. DrillWayingPart.Retire then frees the bit on its next controller pass. In X3DrillWayingReviewTests, DrillWayingContactPrecedesTheFirstWeaponAndStopsAtALethalHit expects a last spin step, and DrillWayingBlinksAfterTheProjectilePassAndReleasesSlotsInOrder expects the bit gone during blinking. With the broken hub already visible to the bit, the ROM branches around spin movement and keeps that record until the base signal. A lower-address bit can still execute before a higher-address hub takes the lethal hit. Compare both orders separately.
- DrillWayingReturnClampsOnlyTheIntegerCoordinateAndLeavesTheStoredSpeed expects a final (100.25, 95.125). The ROM's return-state store clears the horizontal fraction at that point, yielding (100, 95.125) for the same inputs if no other writer intervenes. The native Y remainder and stored velocity are consistent with the test.
- The free count in DrillWaying.HasRoom models admission. It does not perform the probe's writes to +$28 of unclaimed records. The visibility of this residue to any subsequent occupant is unconfirmed.
- The alternative scans below describe the flags at dispatch time. They make no assumption about which slots remain loaded across a particular door sequence or whether another system has changed their high bits. No new emulator, video or managed test run. Final draw order, repeated status effects, the precise outcome of a missing child under external slot changes and whole-scene parity remain unverified.
