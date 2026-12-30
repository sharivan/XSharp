# X1 — Stage 05 rider carry with an inherited subpixel

X1 USA v1.0, $84:AB9F at headerless file offset $022B9F. On top contact call zero the support stays in phase two. The next visit arms the timer, then sixteen decrements leave the position untouched. All three supports gain the same 64 subpixels on visit 18. Only the one beginning with a fractional $DC also moves the supported player by one integer pixel on that first step.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0B | 1 | Delay after the trigger. | `87:EF06`, `87:EF0D`, `87:EF11` |
| Actor direct page | +$1C | 2 | Upward velocity. | `87:EEFC` |
| Actor direct page | +$24 | 2 | Prior integer position Y. | `80:D34C`, `84:AB99` |
| Actor direct page | +$2C | 1 | Old contact before $84:ABA4 and new at $84:ABF0. | `87:EEE7`, `84:AB7A`, `84:ABA4`, `84:ABF0` |
| Low WRAM | $0BB0 | 2 | Player integer Y before and after carry. | `84:AB9C`, `84:AB9F`, `84:ABD6` |
| Low WRAM | $0BD3 | 2 | Two player contact bytes. Test their combined bit two. | `84:AB7E`, `84:AB81`, `84:ABF4` |
| Low WRAM | $1F45 | 1 | Stage trigger. | `87:EEE9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3AD` | `82 EE 87` | encoded | `87:EE82` | `80:F3AC` | Support controller. |
| `87:EEE4` | `EA 8E 84` | encoded | `84:8EEA` | `87:EEE3` | Waiting update. |
| `87:EEF5` | `07 8F 84` | encoded | `84:8F07` | `87:EEF4` | Start the descent sequence. |
| `87:EF0A` | `EA 8E 84` | encoded | `84:8EEA` | `87:EF09` | Advance the descent sequence. |
| `87:EF15` | `E8 81 82` | encoded | `82:81E8` | `87:EF14` | Integrate the new velocity. |
| `84:ABB3` | `0E 9C 84` | encoded | `84:9C0E` | `84:ABB2` | Compute overlap. |
| `80:F356` | `AC F3` | `80` | `80:F3AC` | `80:D358` | Selector $10 bridge. |
| `87:EEAB` | `B1 EE` | `87` | `87:EEB1` | `87:EE84` | Initial entry. |
| `87:EEAD` | `E3 EE` | `87` | `87:EEE3` | `87:EE84` | Wait for a rider or global trigger. |
| `87:EEAF` | `09 EF` | `87` | `87:EF09` | `87:EE84` | Delay and gravity. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D344

Refresh both integer snapshots on each dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Prior integer X.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Prior integer Y, with no fractional byte.
80:D34E  16   8   SEP #$20
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E
80:D354   8   8   LDA $0A           ; The admitted ID is $10.
80:D356   8   8   ASL A
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Use byte index $20 in the family-zero table.
```

### 80:F3AC

Enter the support controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F3AC   8   8   JSL $87EE82       ; The direct page remains at the slot.
80:F3B0   8   8   RTS               ; Both admission outcomes return here.
```

### 87:EE82

Select one local state before installing the rider rectangle.

```asm
; Source    M   X   Instruction       Interpretation
87:EE82   8   8   LDX $01
87:EE84   8   8   JSR ($EEAB,X)     ; Choose zero, two or four.
87:EE87   8   8   REP #$20
87:EE89  16   8   LDA #$DB46
87:EE8C  16   8   STA $20           ; Set $DB46 before the support test.
87:EE8E  16   8   SEP #$20
```

### 87:EEE3

Use the old rider value to decide when to start the delay.

```asm
; Source    M   X   Instruction       Interpretation
87:EEE3   8   8   JSL $848EEA
87:EEE7   8   8   LDA $2C           ; The top edge sets this byte on call zero, after the waiting routine.
87:EEE9   8   8   ORA $1F45         ; The global trigger stays zero in these controls.
87:EEEC   8   8   BEQ $87:EF08      ; Take this branch on call zero. Fall through on call one.
87:EEEE   8   8   LDA #$04
87:EEF0   8   8   STA $01           ; Enter phase four.
87:EEF2   8   8   LDA #$02
87:EEF4   8   8   JSL $848F07
87:EEF8   8   8   REP #$20
87:EEFA  16   8   STZ $1A
87:EEFC  16   8   STZ $1C           ; Reset upward speed even when the previous owner left a rate.
87:EEFE  16   8   SEP #$20
87:EF00   8   8   LDA #$40
87:EF02   8   8   STA $1E           ; Acceleration 64 subpixels.
87:EF04   8   8   LDA #$10
87:EF06   8   8   STA $0B           ; The first decrement waits for the next visit.
87:EF08   8   8   RTS
```

### 87:EF09

Decrement on visits 2 through 17.

```asm
; Source    M   X   Instruction       Interpretation
87:EF09   8   8   JSL $848EEA
87:EF0D   8   8   LDA $0B
87:EF0F   8   8   BEQ $87:EF14      ; A zero count on entry selects motion.
87:EF11   8   8   DEC $0B           ; The last decrement still returns without acceleration.
87:EF13   8   8   RTS
```

### 87:EF14

Move on visits 18 through 47.

```asm
; Source    M   X   Instruction       Interpretation
87:EF14   8   8   JSL $8281E8       ; After n steps the upward rate is minus 64n and the Y gain is 32n(n+1) subpixels.
87:EF18   8   8   RTS
```

### 84:AB77

Use the previous latch for transport, then clear it for the current test.

```asm
; Source    M   X   Instruction       Interpretation
84:AB77   8   8   PHP
84:AB78   8   8   SEP #$30
84:AB7A   8   8   LDA $2C
84:AB7C   8   8   BEQ $84:ABA4      ; No previous rider on the first overlap.
84:AB7E   8   8   LDA $0BD4
84:AB81   8   8   ORA $0BD3
84:AB84   8   8   AND #$04          ; The old or current player flag can suppress a second carry.
84:AB86   8   8   BNE $84:ABA4      ; A set bit two bypasses both coordinate stores.
84:AB88   8   8   REP #$20
84:AB8A  16   8   LDA $05
84:AB8C  16   8   SEC
84:AB8D  16   8   SBC $22
84:AB8F  16   8   CLC
84:AB90  16   8   ADC $0BAD
84:AB93  16   8   STA $0BAD
84:AB96  16   8   LDA $08
84:AB98  16   8   SEC
84:AB99  16   8   SBC $24           ; Subtract old integer Y from current integer Y.
84:AB9B  16   8   CLC
84:AB9C  16   8   ADC $0BB0
84:AB9F  16   8   STA $0BB0         ; At step one, player Y becomes 266 on the first support and remains 249 on the other two.
84:ABA2  16   8   SEP #$20
84:ABA4   8   8   STZ $2C           ; Clear the support latch even after a carry.
84:ABA6   8   8   LDA $0E22
84:ABA9   8   8   ASL A
84:ABAA   8   8   ASL A
84:ABAB   8   8   BCS $84:AC29      ; A set player bit six can skip the fresh contact test.
84:ABAD   8   8   REP #$10
84:ABAF   8  16   LDX #$0BA8
84:ABB2   8  16   JSL $849C0E       ; Use the current player rectangle.
84:ABB6   8  16   BCC $84:AC29      ; The initial Y one pixel above the contact interval misses.
```

### 84:ABB8

Equal penetrations choose the vertical response.

```asm
; Source    M   X   Instruction       Interpretation
84:ABB8   8  16   REP #$20
84:ABBA  16  16   LDA $0004
84:ABBD  16  16   CMP $0006
84:ABC0  16  16   BEQ $84:ABC4      ; At X minus 30 and Y minus 23 the two inclusive overlaps equal one.
84:ABC2  16  16   BCC $84:ABF9
84:ABC4  16  16   LDA $0002
84:ABC7  16  16   BPL $84:ABD9      ; Only the upper face corrects Y.
84:ABC9  16  16   INC A             ; A single inclusive pixel leaves zero displacement.
84:ABCA  16  16   CMP #$FFF8
84:ABCD  16  16   BPL $84:ABD2
84:ABCF  16  16   LDA #$FFF8        ; Cap the upward correction at eight.
84:ABD2  16  16   CLC
84:ABD3  16  16   ADC $0BB0
84:ABD6  16  16   STA $0BB0         ; Write integer Y before setting the new contact flag.
```

### 84:ABEE

Publish the top contact for the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:ABEE   8  16   LDA #$01
84:ABF0   8  16   STA $2C           ; The next waiting call can see this one.
84:ABF2   8  16   LDA #$04
84:ABF4   8  16   TSB $0BD4         ; Set mask four in the player record.
84:ABF7   8  16   BRA $84:AC29
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-10.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_airport_rearm.py`

## Open questions

- A16. Controlled stage 05 camera samples. Build the placement table and run the rightward scanner, then dispatch $1628 through $80:D344. Test each record separately. The placement state, support rectangle, actor snapshot, rider byte, position integrator and rearm stores are real. Player input, terrain, other actors and the outer scheduler are absent.
- Number the first measured top contact zero. The player stays on the edge with the two player contact bytes reset between calls. The CPU transports this player on visits 1 through 47, even on the last visit when the attachment is released. A separate takeoff control starts the first falling step with a previous rider. Put the player at X 5451 plus 96 subpixels and Y 260 plus 188. With the two contact masks clear, $84:AB9F carries the player to 261 plus 188 before clearing the old rider. It does so with upward speed $0513, a downward speed and even the early contact-skip bit. Bit two in either contact byte suppresses the carry.
- Source comparison against XSharp 999a448e642383ac27becbd99b747a622864db12. XSharp.Objects.X1/X1FallingPlatform.cs also checks the old contact, delays for sixteen visits, accelerates by 64 subpixels and carries the integer displacement. XSharp.Tests/X1AirportRoutesTests.cs measures the first four steps after moving the player away. This control keeps a rider through the retention limit. On takeoff the check at line 85 excludes a negative managed Y velocity. An isolated .NET 9 X1Strict control used phase four, delay zero, previous contact DOWN, camera (5323,137), the observed fractional positions and 13 player HP. At Y velocity minus 1299 divided by 256, it leaves the player at Y 260 plus 188 subpixels. The controls at zero and plus one quarter both reach 261 plus 188. The managed observation stops at the missing presentation dependency on line 99 after movement. No full game update was measured.
