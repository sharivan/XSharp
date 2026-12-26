# X2 — X2 purple arm shot $1D with two satellites and six possible trail records

The X2 USA player weapon pass reaches $2A:C1E2 through $80:F947 and $80:F9DB. The stored second arm request uses player +$59 = 6 and +$33 = 0. The $06:AF22 lookup at index three selects ID $1D with variant zero. This is a runtime allocation with no event family. The core tries variants two then one in the same nine-slot pool. Each satellite independently requests three $0B48 followers in order 2, 1, 0. Exhaustion preserves earlier allocations. A satellite follows the core's integer X displacement while stepping an unmirrored velocity pattern, then detaches without moving on the transition update. It subsequently integrates X alone. Impact, recovery, secondary contact effects and drain use distinct lifecycle offsets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D=$10D8+$40*slot | +$00 | 1 | Active byte, set by the creator and also read by satellites when validating the core. | `2A:C248`, `2A:C475`, `80:D0A8` |
| Weapon D=$10D8+$40*slot | +$01 | 1 | Even byte offset in one of two six-word tables. Offsets 0/2/4/6/8/A handle initialization, active processing, impact, recovery, secondary effect and retirement. | `2A:C1E9`, `2A:C2FA`, `2A:C1FC`, `2A:C289`, `2A:C2EA`, `2A:C30D` |
| Weapon D=$10D8+$40*slot | +$02 | 1 | Phase-specific substate. Zero follows a parent or arms an impact or drain. Flight offset two is detached. Drain setup increments to one. | `2A:C2C8`, `2A:C3A7`, `2A:C3AA`, `2A:C3C1`, `2A:C402`, `2A:C406` |
| Weapon D=$10D8+$40*slot | +$04 | 3 | X fraction followed by integer word. Creating satellites copies only the integer. Parent displacement also uses integers. | `2A:C264`, `2A:C266`, `2A:C348`, `2A:C46C`, `2A:C491` |
| Weapon D=$10D8+$40*slot | +$07 | 3 | Y fraction followed by integer word. Detached motion leaves Y unchanged. | `2A:C269`, `2A:C26B`, `2A:C35B`, `2A:C3DE`, `2A:C497` |
| Weapon D=$10D8+$40*slot | +$0A | 1 | Weapon ID $1D shared by the core and satellites. Link validation compares this byte. | `08:B86A`, `80:D100`, `2A:C24D`, `2A:C47A`, `2A:C47D` |
| Weapon D=$10D8+$40*slot | +$0B | 1 | Zero dispatches the core. Only one and two are allocated as satellites. Any nonzero byte would take the child path without a local bounds test. | `08:B75B`, `2A:C1E2`, `2A:C251`, `2A:C31B`, `2A:C32F` |
| Weapon D=$10D8+$40*slot | +$0C | 2 | Satellite's link to the core slot in low WRAM. No generation or variant check. | `2A:C261`, `2A:C460`, `2A:C473` |
| Weapon D=$10D8+$40*slot | +$0E | 1 | Visibility result after clearing bit seven at dispatch. Zero requests phase ten. | `80:D0FE`, `2A:C28D`, `2A:C39F` |
| Weapon D=$10D8+$40*slot | +$0F | 1 | Current animation flags, with bit seven tested before advancing in phase four. | `2A:C2D4`, `2A:C3E9` |
| Weapon D=$10D8+$40*slot | +$11 | 1 | Player-derived attributes. Bit six selects rightward core motion and the detached X direction. It does not mirror satellite offsets or row velocities. | `2A:C216`, `2A:C254`, `2A:C296`, `2A:C3C8` |
| Weapon D=$10D8+$40*slot | +$12 | 1 | Core draw class four. Satellite row selects two or six and logs it in each history record. | `2A:C209`, `2A:C446`, `2A:C49F` |
| Weapon D=$10D8+$40*slot | +$16 | 1 | Cursor family $54. Core starts at selector two, satellites at one. | `2A:C277`, `2A:C27B`, `2A:C383`, `2A:C387` |
| Weapon D=$10D8+$40*slot | +$18 | 1 | Value eight on the core and twelve after satellite initialization. Propagated to every trail effect. | `2A:C20D`, `2A:C25B`, `2A:C32B`, `2A:C4C9` |
| Weapon D=$10D8+$40*slot | +$1A | 2 | Signed 8.8 horizontal velocity. Core starts at two pixels per update and accelerates by one quarter before moving. The stored magnitude caps at eight after motion. | `2A:C228`, `2A:C29A`, `2A:C2A7`, `2A:C2B8`, `2A:C3CF`, `2A:C44D` |
| Weapon D=$10D8+$40*slot | +$1C | 2 | Signed upward-positive 8.8 Y velocity. The last row's value survives detachment without moving Y. | `2A:C22A`, `2A:C452`, `2A:C3DE` |
| Weapon D=$10D8+$40*slot | +$1E | 2 | Core acceleration pair. Low byte zero for Y and high byte $40 for X. | `2A:C22F`, `2A:C29A`, `2A:C2AB` |
| Weapon D=$10D8+$40*slot | +$20 | 2 | Collision offset in data bank $06. $BA4D has X offset -2 before facing adjustment and half-extents 15 by 18. $BA51 is centered with half-extents eight. | `2A:C234`, `2A:C360` |
| Weapon D=$10D8+$40*slot | +$22 | 4 | Previous integer X,Y from normal weapon dispatch. Only prior X contributes to attached motion. | `80:D0F4`, `80:D0F8`, `2A:C466` |
| Weapon D=$10D8+$40*slot | +$30 | 1 | Hit suppression byte. Initialization and phase six clear it. Drain alone does not set it. | `08:D7B6`, `08:DB23`, `08:DB93`, `2A:C205`, `2A:C28B`, `2A:C319`, `2A:C39D` |
| Weapon D=$10D8+$40*slot | +$33 | 4 | Integer impact coordinates used by the separate type 1 ID $09 producer. | `08:DB67`, `08:DB6D`, `08:E181`, `08:E186` |
| Weapon D=$10D8+$40*slot | +$37 | 1 | Next pattern offset. Seeds at $06:BA59 indexed by variant select offsets 0 and 42, half a cycle apart. | `2A:C31D`, `2A:C320`, `2A:C436`, `2A:C43D`, `2A:C45B` |
| Weapon D=$10D8+$40*slot | +$38 | 1 | Row countdown during motion. Phase ten reuses it for 30 subsequent drain updates. | `2A:C324`, `2A:C432`, `2A:C441`, `2A:C40A`, `2A:C424` |
| Weapon D=$10D8+$40*slot | +$39 | 2 | History address in bank $7F. Variant one uses $B800 and variant two uses $B900. | `2A:C372`, `2A:C417`, `2A:C493`, `2A:C4D2` |
| Weapon D=$10D8+$40*slot | +$3D | 1 | Offset of the next write in a 256-byte ring. Both motion and draining increment by eight with byte wrap. | `2A:C37C`, `2A:C412`, `2A:C422`, `2A:C48F`, `2A:C4A8` |
| Follower D=$0B48+$20*slot | +$0B | 1 | Follower ordinal 0, 1 or 2 chooses the animation and relative history offset. | `2A:C4C4`, `01:8543`, `01:854E` |
| Follower D=$0B48+$20*slot | +$0C | 2 | Satellite record address. The follower reads its cursor without the core validity check. | `2A:C4CF`, `01:8555`, `01:8557` |
| Follower D=$0B48+$20*slot | +$1A | 2 | Copy of the satellite's history base. Relative offsets $FFF0, $FFE8, $FFE0 correspond to the second, third and fourth most recent entries. | `2A:C4D4`, `01:855B`, `01:8566` |
| WRAM bank $7F | +$B800 | 512 | Two 32-record histories. Each record holds integer X and Y at +0 and +2, draw class at +4, and three unused bytes. A terminal X word alone marks release. | `2A:C372`, `2A:C417`, `2A:C493`, `2A:C499`, `2A:C4A1`, `01:8568` |
| Low WRAM | +$0A0D | 1 | Player shot count. Satellite initialization increments it, retirement decrements it. | `08:B735`, `2A:C313`, `2A:C428`, `2A:C2F0` |
| Low WRAM | +$0A55 | 1 | Charged projectile count incremented once per initialized weapon body and balanced on release. | `2A:C202`, `2A:C316`, `2A:C2F3`, `2A:C42B` |
| Player D=$09D8 | +$59 | 1 | Stored arm request six selects index three of $06:AF22 and ID $1D when +$33 is zero. | `08:B053`, `08:BE01`, `08:B863`, `08:B867` |
| Weapon D=$10D8+$40*slot | +$3C | 1 | Even gun offset used by $01:892B to index $06:B5F6. Unsigned X mirrors on heading, Y is signed. | `08:B78A`, `2A:C218` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F947` | `DB F9` | `80` | `80:F9DB` | `80:D104` | Little-endian word at $80:F90D + $3A. No other reference to this bridge among the 128 doubled byte offsets. |
| `80:F9DC` | `E2 C1 2A` | encoded | `2A:C1E2` | `80:F9DB` | Full long operand selects the upgraded-arm projectile. |
| `2A:C1EE` | `FA C1` | `2A` | `2A:C1FA` | `2A:C1EB` | Initialize core. |
| `2A:C1F0` | `8D C2` | `2A` | `2A:C28D` | `2A:C1EB` | Core flight. |
| `2A:C1F2` | `C8 C2` | `2A` | `2A:C2C8` | `2A:C1EB` | Core impact. |
| `2A:C1F4` | `87 C2` | `2A` | `2A:C287` | `2A:C1EB` | Return to flight after clearing +$30. |
| `2A:C1F6` | `E8 C2` | `2A` | `2A:C2E8` | `2A:C1EB` | Shared secondary effect request. |
| `2A:C1F8` | `F0 C2` | `2A` | `2A:C2F0` | `2A:C1EB` | Release core. |
| `2A:C2FF` | `0B C3` | `2A` | `2A:C30B` | `2A:C2FC` | Initialize satellite. |
| `2A:C301` | `9F C3` | `2A` | `2A:C39F` | `2A:C2FC` | Satellite flight. |
| `2A:C303` | `E3 C3` | `2A` | `2A:C3E3` | `2A:C2FC` | Satellite impact. |
| `2A:C305` | `99 C3` | `2A` | `2A:C399` | `2A:C2FC` | Resume satellite flight. |
| `2A:C307` | `E8 C2` | `2A` | `2A:C2E8` | `2A:C2FC` | Shared secondary effect request. |
| `2A:C309` | `02 C4` | `2A` | `2A:C402` | `2A:C2FC` | Drain trail and release. |
| `2A:C3B6` | `BA C3` | `2A` | `2A:C3BA` | `2A:C3AC` | Initially attached. |
| `2A:C3B8` | `DE C3` | `2A` | `2A:C3DE` | `2A:C3AC` | Detached horizontal motion. |
| `80:F9F4` | `19 FA` | `80` | `80:FA19` | `80:D157` | Small pool ID $05 reads the satellite history. |
| `80:FA1A` | `39 85 01` | encoded | `01:8539` | `80:FA19` | Full long target for the follower. |
| `2A:C219` | `2B 89 01` | encoded | `01:892B` | `2A:C218` | Gun origin from the pose offset. |
| `2A:C243` | `02 DB 00` | encoded | `00:DB02` | `2A:C242` | First-free weapon slot. |
| `2A:C2ED` | `67 E1 08` | encoded | `08:E167` | `2A:C2EC` | Secondary contact effect. |
| `2A:C3DF` | `E3 D9 00` | encoded | `00:D9E3` | `2A:C3DE` | Horizontal-only motion. |
| `2A:C4B1` | `B1 DA 00` | encoded | `00:DAB1` | `2A:C4B0` | Shared twelve-slot effect allocator. |
| `2A:C377` | `DF C4` | `2A` | `2A:C4DF` | `2A:C376` | Clear the history. |
| `2A:C37A` | `AB C4` | `2A` | `2A:C4AB` | `2A:C379` | Request trail followers. |
| `2A:C37F` | `32 C4` | `2A` | `2A:C432` | `2A:C37E` | Load starting velocity. |
| `2A:C3B0` | `89 C4` | `2A` | `2A:C489` | `2A:C3AF` | Record the motion result. |
| `2A:C3BB` | `71 C4` | `2A` | `2A:C471` | `2A:C3BA` | Check core address. |
| `2A:C3DC` | `5E C4` | `2A` | `2A:C45E` | `2A:C3DB` | Apply core displacement. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response byte $80 selects reflection. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Allocate a free player-weapon record. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Evaluate player gates and choose a projectile. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D0A0

Ordinary player weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Nine records start at $10D8.
80:D0A5  16   8   TCD               ; D points at this weapon.
80:D0A6  16   8   SEP #$30          ; M8/X8 for the controller.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive slots.
80:D0AC   8   8   JSR $D0F0         ; Snapshot position and dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A switch can move the remaining scan to the restricted path.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Step by $40.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop before $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8        ; Scan the same nine slots.
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; M8/X8 for each record.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD
80:D0CE   8   8   BPL $80:D0D5      ; Positive active bytes bypass logic. The observed producer increments a free slot to one.
80:D0D0   8   8   JSR $D0FA         ; Negative active slots still dispatch without the position snapshot.
80:D0D3   8   8   BRA $80:D0DD
```

### 80:D0D5

Restricted redraw and iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Only bit seven in +$0E enables this redraw.
80:D0D9   8   8   JSL $00D859
80:D0DD   8   8   LDA $1F25         ; Read the shared pass flag again.
80:D0E0   8   8   BEQ $80:D0AF      ; Resume ordinary iteration if cleared.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040        ; Same stride.
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Weapon directory dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Store previous integer X. The satellites later subtract it from current X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Store previous integer Y.
80:D0FA  16   8   SEP #$20          ; The restricted path can enter at this SEP with M8 instead of M16.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the old visibility high bit.
80:D100   8   8   LDA $0A           ; Fetch +$0A.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Doubling $1D gives byte offset $3A.
```

### 80:F9DB

Bridge for ID $1D.

```asm
; Source    M   X   Instruction       Interpretation
80:F9DB   8   8   JSL $2AC1E2       ; Call bank $2A with M8/X8 and the record in D.
80:F9DF   8   8   RTS               ; Return to the pass.
```

### 2A:C1E2

Split by weapon variant.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1E2   8   8   LDA $0B
2A:C1E4   8   8   BEQ $2A:C1E9      ; Zero is the core.
2A:C1E6   8   8   JMP $C2FA         ; Nonzero reaches the satellite table.
```

### 2A:C1E9

Core lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1E9   8   8   LDX $01           ; Use the phase as an even byte offset.
2A:C1EB   8   8   JMP ($C1EE,X)     ; Select one of six bank $2A words.
```

### 2A:C2FA

Satellite lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2FA   8   8   LDX $01           ; Use the same phase field.
2A:C2FC   8   8   JMP ($C2FF,X)     ; A different six-word table applies.
```

### 2A:C1FA

Core initialization and satellite attempts.

```asm
; Source    M   X   Instruction       Interpretation
2A:C1FA   8   8   LDA #$02
2A:C1FC   8   8   STA $01           ; Enter flight phase two.
2A:C1FE   8   8   LDA #$FF
2A:C200   8   8   STA $10
2A:C202   8   8   INC $0A55         ; Increment the charged projectile counter. Firing already accounted for this root in $0A0D.
2A:C205   8   8   STZ $30           ; Clear response state.
2A:C207   8   8   LDA #$04
2A:C209   8   8   STA $12           ; Draw selector four.
2A:C20B   8   8   LDA #$08
2A:C20D   8   8   STA $18           ; Attribute eight.
2A:C20F   8   8   LDA $09E9
2A:C212   8   8   AND #$70
2A:C214   8   8   ORA #$06
2A:C216   8   8   STA $11           ; Use player attributes masked with $70 and set $06.
2A:C218   8   8   JSL $01892B       ; Gun anchoring uses player position and +$3C pose offset. Integer writes retain fractions.
2A:C21C   8   8   REP #$20
2A:C21E  16   8   LDA #$0200
2A:C221  16   8   BIT $10           ; Word BIT tests bit six of +$11 as V.
2A:C223  16   8   BVS $2A:C228
2A:C225  16   8   LDA #$FE00
2A:C228  16   8   STA $1A           ; Start at signed horizontal speed +2 or -2 pixels per update.
2A:C22A  16   8   STZ $1C
2A:C22C  16   8   LDA #$4000
2A:C22F  16   8   STA $1E           ; Low byte zero, high byte $40 for horizontal acceleration.
2A:C231  16   8   LDA #$BA4D
2A:C234  16   8   STA $20           ; Core hit descriptor.
2A:C236  16   8   LDA #$9C58
2A:C239  16   8   STA $31           ; Store shared table offset.
2A:C23B  16   8   SEP #$20
2A:C23D   8   8   REP #$10
2A:C23F   8  16   LDY #$0002        ; Two child attempts in descending order.
2A:C242   8  16   JSL $00DB02       ; First-free weapon allocator returns M8/X16 on either result.
2A:C246   8  16   BNE $2A:C273      ; Stop on failure. Retain the core and any earlier child.
2A:C248   8  16   INC $0000,X
2A:C24B   8  16   LDA #$1D
2A:C24D   8  16   STA $000A,X       ; Use weapon ID $1D again.
2A:C250   8  16   TYA
2A:C251   8  16   STA $000B,X       ; Variant two first, then one.
2A:C254   8  16   LDA $11
2A:C256   8  16   STA $0011,X
2A:C259   8  16   LDA $18
2A:C25B   8  16   STA $0018,X
2A:C25E   8  16   REP #$20
2A:C260  16  16   TDC
2A:C261  16  16   STA $000C,X       ; Store the core address from D.
2A:C264  16  16   LDA $05
2A:C266  16  16   STA $0005,X       ; Copy integer X and Y without replacing destination fractions.
2A:C269  16  16   LDA $08
2A:C26B  16  16   STA $0008,X
2A:C26E  16  16   SEP #$20
2A:C270   8  16   DEY
2A:C271   8  16   BNE $2A:C242      ; Retry only for the second child.
2A:C273   8  16   SEP #$10          ; Restore X8.
2A:C275   8   8   LDA #$54
2A:C277   8   8   STA $16
2A:C279   8   8   LDA #$02
2A:C27B   8   8   JSL $08C690       ; Family $54 selector two.
2A:C27F   8   8   JSL $08C9B8
2A:C283   8   8   JML $00D859       ; End with the narrow visibility request.
```

### 2A:C287

Core phase six recovery and phase two visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:C287   8   8   LDA #$02
2A:C289   8   8   STA $01           ; Offset six returns to phase two with +$30 cleared.
2A:C28B   8   8   STZ $30
2A:C28D   8   8   LDA $0E
2A:C28F   8   8   BNE $2A:C296      ; Nonzero retained visibility permits motion.
2A:C291   8   8   LDA #$0A
2A:C293   8   8   STA $01           ; A zero latch only requests phase ten this update.
2A:C295   8   8   RTL
```

### 2A:C296

Core leftward acceleration.

```asm
; Source    M   X   Instruction       Interpretation
2A:C296   8   8   BIT $11
2A:C298   8   8   BVS $2A:C2AB      ; Bit six selects the right branch.
2A:C29A   8   8   JSL $00D919       ; Subtract +$1F from X speed and move before capping.
2A:C29E   8   8   REP #$20
2A:C2A0  16   8   LDA #$F800
2A:C2A3  16   8   CMP $1A
2A:C2A5  16   8   BMI $2A:C2BA      ; A speed within the negative limit goes directly to cursor processing.
2A:C2A7  16   8   STA $1A           ; Store -8 pixels per update for the next integration.
2A:C2A9  16   8   BRA $2A:C2BA
```

### 2A:C2AB

Core rightward acceleration and common tail.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2AB   8   8   JSL $00D93A       ; Add +$1F and move first.
2A:C2AF   8   8   REP #$20
2A:C2B1  16   8   LDA #$0800
2A:C2B4  16   8   CMP $1A
2A:C2B6  16   8   BPL $2A:C2BA      ; At or below +8, leave velocity unchanged.
2A:C2B8  16   8   STA $1A           ; Cap the stored word, leaving this step's displacement intact.
2A:C2BA  16   8   SEP #$20          ; Both directional branches join M16/X8.
2A:C2BC   8   8   JSL $08C673       ; Advance the animation cursor.
2A:C2C0   8   8   JSL $08C9B8
2A:C2C4   8   8   JML $00D859       ; Refresh visibility.
```

### 2A:C2C8

Core phase four impact.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2C8   8   8   LDX $02
2A:C2CA   8   8   BNE $2A:C2D4      ; Only substate zero selects animation three.
2A:C2CC   8   8   INC $02
2A:C2CE   8   8   LDA #$03
2A:C2D0   8   8   JSL $08C690
2A:C2D4   8   8   LDA $0F
2A:C2D6   8   8   BPL $2A:C2DC      ; Check bit seven before advancing.
2A:C2D8   8   8   LDA #$0A
2A:C2DA   8   8   STA $01           ; Request release next call when the current cursor has ended.
2A:C2DC   8   8   JSL $08C673       ; Still advance and issue visibility processing.
2A:C2E0   8   8   JSL $08C9B8
2A:C2E4   8   8   JML $00D859
```

### 2A:C2E8

Shared phase eight.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2E8   8   8   LDA #$0A
2A:C2EA   8   8   STA $01           ; Set phase ten without resetting +$02.
2A:C2EC   8   8   JML $08E167       ; Request type 1 ID $09 through a long jump.
```

### 2A:C2F0

Core phase ten.

```asm
; Source    M   X   Instruction       Interpretation
2A:C2F0   8   8   DEC $0A0D         ; Balance the firing and charged-object counters.
2A:C2F3   8   8   DEC $0A55
2A:C2F6   8   8   JML $00DB67       ; Clear the weapon record.
```

### 2A:C30B

Satellite initialization.

```asm
; Source    M   X   Instruction       Interpretation
2A:C30B   8   8   LDA #$02
2A:C30D   8   8   STA $01           ; Select active phase two.
2A:C30F   8   8   LDA #$FF
2A:C311   8   8   STA $10
2A:C313   8   8   INC $0A0D         ; Count this satellite only when its handler initializes.
2A:C316   8   8   INC $0A55         ; Also increment $0A55.
2A:C319   8   8   STZ $30
2A:C31B   8   8   LDX $0B
2A:C31D   8   8   LDA $BA59,X       ; Index the seed directly by variant, yielding byte offsets zero and $2A.
2A:C320   8   8   STA $37
2A:C322   8   8   LDA #$01
2A:C324   8   8   STA $38           ; Start the countdown at one to force a pattern load.
2A:C326   8   8   LDA $18
2A:C328   8   8   CLC
2A:C329   8   8   ADC #$04
2A:C32B   8   8   STA $18           ; Increase inherited +$18 by four.
2A:C32D   8   8   REP #$20
2A:C32F  16   8   LDA $0B
2A:C331  16   8   AND #$00FF
2A:C334  16   8   DEC A
2A:C335  16   8   ASL A
2A:C336  16   8   TAX               ; Use 2*(variant-1) for the signed X and Y offset pair.
2A:C337  16   8   LDA $BA55,X
2A:C33A  16   8   AND #$00FF
2A:C33D  16   8   BIT #$0080
2A:C340  16   8   BEQ $2A:C345
2A:C342  16   8   ORA #$FF00        ; Sign extend X without a facing test.
2A:C345  16   8   CLC
2A:C346  16   8   ADC $05
2A:C348  16   8   STA $05           ; Add to integer X.
2A:C34A  16   8   LDA $BA56,X
2A:C34D  16   8   AND #$00FF
2A:C350  16   8   BIT #$0080
2A:C353  16   8   BEQ $2A:C358
2A:C355  16   8   ORA #$FF00        ; Sign extend Y.
2A:C358  16   8   CLC
2A:C359  16   8   ADC $08
2A:C35B  16   8   STA $08           ; Add to integer Y.
2A:C35D  16   8   LDA #$BA51
2A:C360  16   8   STA $20           ; Smaller collision descriptor.
2A:C362  16   8   LDA #$9C58
2A:C365  16   8   STA $31
2A:C367  16   8   LDA $0B
2A:C369  16   8   AND #$00FF
2A:C36C  16   8   DEC A
2A:C36D  16   8   XBA
2A:C36E  16   8   CLC
2A:C36F  16   8   ADC #$B800
2A:C372  16   8   STA $39           ; Choose $B800 or $B900 by variant. There is no allocator for these addresses.
2A:C374  16   8   SEP #$20
2A:C376   8   8   JSR $C4DF         ; Fill the entire history buffer.
2A:C379   8   8   JSR $C4AB         ; Request three independent trail records.
2A:C37C   8   8   STZ $3D           ; Reset history cursor to zero.
2A:C37E   8   8   JSR $C432         ; Load the first velocity row without moving.
2A:C381   8   8   LDA #$54
2A:C383   8   8   STA $16
2A:C385   8   8   LDA #$01
2A:C387   8   8   JSL $08C690       ; Family $54, selector one.
2A:C38B   8   8   LDA $0B
2A:C38D   8   8   CMP #$01
2A:C38F   8   8   BNE $2A:C395      ; Only variant one calls the additional $08:C9B8 helper on entry.
2A:C391   8   8   JSL $08C9B8
2A:C395   8   8   JML $00D859       ; Both variants test visibility.
```

### 2A:C399

Satellite phase six recovery and ordinary gate.

```asm
; Source    M   X   Instruction       Interpretation
2A:C399   8   8   LDA #$02
2A:C39B   8   8   STA $01           ; Offset six returns to phase two.
2A:C39D   8   8   STZ $30           ; Clear response state.
2A:C39F   8   8   LDA $0E
2A:C3A1   8   8   BNE $2A:C3AA      ; A visible child enters its selected motion phase.
2A:C3A3   8   8   LDA #$0A
2A:C3A5   8   8   STA $01           ; Otherwise request drain.
2A:C3A7   8   8   STZ $02           ; Reset substate to arm a new sentinel.
2A:C3A9   8   8   RTL
```

### 2A:C3AA

Visible satellite update.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3AA   8   8   LDX $02
2A:C3AC   8   8   JSR ($C3B6,X)     ; Select attachment state using +$02.
2A:C3AF   8   8   JSR $C489         ; Publish position and draw selector after the selected subroutine, including detachment.
2A:C3B2   8   8   JML $00D859       ; Finish with a visibility request.
```

### 2A:C3BA

Attachment test and one-call transition.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3BA   8   8   JSR $C471
2A:C3BD   8   8   BEQ $2A:C3D4      ; Z set means an active record with the same weapon ID. No variant or generation check follows.
2A:C3BF   8   8   LDA #$02
2A:C3C1   8   8   STA $02           ; A missing or changed parent selects detached substate two.
2A:C3C3   8   8   REP #$20
2A:C3C5  16   8   LDA #$0800
2A:C3C8  16   8   BIT $10           ; Use the inherited facing bit.
2A:C3CA  16   8   BVS $2A:C3CF
2A:C3CC  16   8   LDA #$F800
2A:C3CF  16   8   STA $1A           ; Set speed to +8 or -8. Vertical velocity remains stored.
2A:C3D1  16   8   SEP #$20
2A:C3D3   8   8   RTS               ; Return without motion this call.
```

### 2A:C3D4

Attached movement.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3D4   8   8   JSR $C432         ; Step the pattern clock.
2A:C3D7   8   8   JSL $00D9AF       ; Integrate both signed velocities.
2A:C3DB   8   8   JMP $C45E         ; Tail to the parent's integer X displacement adjustment.
```

### 2A:C3DE

Detached movement.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3DE   8   8   JSL $00D9E3       ; Only X and its fraction move. No new pattern row is sampled.
2A:C3E2   8   8   RTS
```

### 2A:C3E3

Satellite phase four impact.

```asm
; Source    M   X   Instruction       Interpretation
2A:C3E3   8   8   LDX $02
2A:C3E5   8   8   BNE $2A:C3E9
2A:C3E7   8   8   INC $02           ; Increment zero substate. No new cursor selection here.
2A:C3E9   8   8   LDA $0F
2A:C3EB   8   8   BPL $2A:C3F3      ; Test the current marker before advance.
2A:C3ED   8   8   LDA #$0A
2A:C3EF   8   8   STA $01           ; Request drain when marked.
2A:C3F1   8   8   STZ $02           ; Reset substate to zero for drain setup.
2A:C3F3   8   8   JSL $08C673
2A:C3F7   8   8   JSL $08C9B8
2A:C3FB   8   8   JSR $C489         ; Publish history even on the update requesting phase ten.
2A:C3FE   8   8   JML $00D859
```

### 2A:C402

Satellite phase ten setup.

```asm
; Source    M   X   Instruction       Interpretation
2A:C402   8   8   LDX $02
2A:C404   8   8   BNE $2A:C41D      ; Nonzero substate jumps straight to the countdown.
2A:C406   8   8   INC $02
2A:C408   8   8   LDA #$1E
2A:C40A   8   8   STA $38           ; Arm 30 following updates.
2A:C40C   8   8   REP #$20
2A:C40E  16   8   PEA $067F
2A:C411  16   8   PLB               ; First PLB installs $7F.
2A:C412  16   8   LDY $3D
2A:C414  16   8   LDA #$FFFF
2A:C417  16   8   STA ($39),Y       ; Write terminal X word $FFFF at the next history cursor.
2A:C419  16   8   PLB               ; Second PLB restores $06.
2A:C41A  16   8   SEP #$20
2A:C41C   8   8   RTL               ; Setup does not consume a countdown update.
```

### 2A:C41D

Drain and release.

```asm
; Source    M   X   Instruction       Interpretation
2A:C41D   8   8   LDA $3D
2A:C41F   8   8   CLC
2A:C420   8   8   ADC #$08
2A:C422   8   8   STA $3D           ; Advance the byte cursor by eight with wrap.
2A:C424   8   8   DEC $38
2A:C426   8   8   BNE $2A:C41C      ; Until 30 decrements have elapsed, return without drawing.
2A:C428   8   8   DEC $0A0D         ; Balance the two satellite counters.
2A:C42B   8   8   DEC $0A55
2A:C42E   8   8   JML $00DB67       ; Release the weapon slot.
```

### 2A:C432

Pattern clock.

```asm
; Source    M   X   Instruction       Interpretation
2A:C432   8   8   DEC $38           ; Decrement before deciding whether to load.
2A:C434   8   8   BNE $2A:C45D      ; A nonzero remainder retains the current velocity.
2A:C436   8   8   LDX $37
2A:C438   8   8   LDA $BA5C,X       ; Read the row duration in data bank $06.
2A:C43B   8   8   BNE $2A:C441
2A:C43D   8   8   STZ $37           ; A zero duration rewinds to byte offset zero.
2A:C43F   8   8   BRA $2A:C436      ; Read the replacement row immediately.
```

### 2A:C441

Consume a six-byte motion row.

```asm
; Source    M   X   Instruction       Interpretation
2A:C441   8   8   STA $38           ; Store the new countdown.
2A:C443   8   8   LDA $BA5D,X
2A:C446   8   8   STA $12           ; Draw-list selector from row byte one.
2A:C448   8   8   REP #$20
2A:C44A  16   8   LDA $BA5E,X
2A:C44D  16   8   STA $1A           ; Signed 8.8 X velocity at +2.
2A:C44F  16   8   LDA $BA60,X
2A:C452  16   8   STA $1C           ; Upward-positive Y velocity at +4.
2A:C454  16   8   SEP #$20
2A:C456   8   8   LDA $37
2A:C458   8   8   CLC
2A:C459   8   8   ADC #$06
2A:C45B   8   8   STA $37           ; Advance by six to the next duration.
2A:C45D   8   8   RTS
```

### 2A:C45E

Add parent displacement to the child's own motion.

```asm
; Source    M   X   Instruction       Interpretation
2A:C45E   8   8   REP #$30
2A:C460  16  16   LDX $0C           ; Owner base in X16.
2A:C462  16  16   LDA $0005,X
2A:C465  16  16   SEC
2A:C466  16  16   SBC $0022,X       ; Subtract the previous integer X from current integer X.
2A:C469  16  16   CLC
2A:C46A  16  16   ADC $05
2A:C46C  16  16   STA $05           ; Add the integer displacement only. No adjustment to fraction or Y.
2A:C46E  16  16   SEP #$30          ; Restore byte registers.
2A:C470   8   8   RTS
```

### 2A:C471

Validate the link.

```asm
; Source    M   X   Instruction       Interpretation
2A:C471   8   8   REP #$10
2A:C473   8  16   LDX $0C
2A:C475   8  16   LDA $0000,X
2A:C478   8  16   BEQ $2A:C484      ; Inactive record is invalid.
2A:C47A   8  16   LDA $000A,X
2A:C47D   8  16   CMP $0A
2A:C47F   8  16   BNE $2A:C484      ; Compare weapon ID only, without a variant or generation test.
2A:C481   8  16   SEP #$10          ; SEP #$10 preserves Z from the successful comparison.
2A:C483   8   8   RTS
```

### 2A:C484

Missing parent exit.

```asm
; Source    M   X   Instruction       Interpretation
2A:C484   8  16   SEP #$10          ; Arrive M8/X16.
2A:C486   8   8   LDA #$01          ; Return nonzero to request detachment.
2A:C488   8   8   RTS
```

### 2A:C489

Publish an eight-byte history record.

```asm
; Source    M   X   Instruction       Interpretation
2A:C489   8   8   REP #$20
2A:C48B  16   8   PEA $067F
2A:C48E  16   8   PLB               ; Switch DB to $7F.
2A:C48F  16   8   LDY $3D           ; Load the byte write index.
2A:C491  16   8   LDA $05
2A:C493  16   8   STA ($39),Y       ; Store integer X.
2A:C495  16   8   INY
2A:C496  16   8   INY
2A:C497  16   8   LDA $08
2A:C499  16   8   STA ($39),Y       ; Store integer Y at +2.
2A:C49B  16   8   INY
2A:C49C  16   8   INY
2A:C49D  16   8   SEP #$20
2A:C49F   8   8   LDA $12
2A:C4A1   8   8   STA ($39),Y       ; Store the draw selector at +4. Leave +5..7 untouched.
2A:C4A3   8   8   PLB               ; Restore data bank $06.
2A:C4A4   8   8   TYA
2A:C4A5   8   8   CLC
2A:C4A6   8   8   ADC #$04
2A:C4A8   8   8   STA $3D           ; Four increments and add four yield a wrapped eight-byte step.
2A:C4AA   8   8   RTS
```

### 2A:C4AB

Allocate up to three trail actors per satellite.

```asm
; Source    M   X   Instruction       Interpretation
2A:C4AB   8   8   REP #$10
2A:C4AD   8  16   LDY #$0002        ; Attempt effects in descending order 2, 1, 0.
2A:C4B0   8  16   JSL $00DAB1       ; $00:DAB1 scans twelve $20-byte slots. Returns M8/X16 with Z set on success.
2A:C4B4   8  16   BNE $2A:C4DC      ; Failure stops further requests without rolling earlier slots back.
2A:C4B6   8  16   INC $0000,X
2A:C4B9   8  16   LDA #$05
2A:C4BB   8  16   STA $000A,X       ; Local effect ID $05 in the separate $0B48 pool.
2A:C4BE   8  16   LDA $11
2A:C4C0   8  16   STA $0011,X
2A:C4C3   8  16   TYA
2A:C4C4   8  16   STA $000B,X       ; Store the ordinal.
2A:C4C7   8  16   LDA $18
2A:C4C9   8  16   STA $0018,X       ; Copy adjusted attribute.
2A:C4CC   8  16   REP #$20
2A:C4CE  16  16   TDC
2A:C4CF  16  16   STA $000C,X       ; Link +$0C to this satellite.
2A:C4D2  16  16   LDA $39
2A:C4D4  16  16   STA $001A,X       ; Copy the bank $7F history offset.
2A:C4D7  16  16   SEP #$20
2A:C4D9   8  16   DEY
2A:C4DA   8  16   BPL $2A:C4B0
2A:C4DC   8  16   SEP #$10          ; Restore byte indexes.
2A:C4DE   8   8   RTS
```

### 2A:C4DF

Initialize a complete 256-byte history.

```asm
; Source    M   X   Instruction       Interpretation
2A:C4DF   8   8   REP #$30
2A:C4E1  16  16   PEA $067F
2A:C4E4  16  16   PLB               ; Use bank $7F.
2A:C4E5  16  16   LDY #$00FE        ; Start with offset 254.
2A:C4E8  16  16   LDA #$0000
2A:C4EB  16  16   STA ($39),Y       ; Clear the upper two words in each record.
2A:C4ED  16  16   DEY
2A:C4EE  16  16   DEY
2A:C4EF  16  16   STA ($39),Y
2A:C4F1  16  16   DEY
2A:C4F2  16  16   DEY
2A:C4F3  16  16   LDA #$7F00
2A:C4F6  16  16   STA ($39),Y       ; Fill each position with $7F00. This differs from the terminal $FFFF.
2A:C4F8  16  16   DEY
2A:C4F9  16  16   DEY
2A:C4FA  16  16   STA ($39),Y
2A:C4FC  16  16   DEY
2A:C4FD  16  16   DEY
2A:C4FE  16  16   BPL $2A:C4E8      ; Repeat backwards for all 32 records.
2A:C500  16  16   PLB               ; Restore DB=$06.
2A:C501  16  16   SEP #$30          ; Return M8/X8.
2A:C503   8   8   RTS
```

### 80:D14D

Linked effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D14D   8   8   SEP #$20          ; The effect scan supplies X8.
80:D14F   8   8   LDA #$80
80:D151   8   8   TRB $0E           ; Clear the prior redraw bit.
80:D153   8   8   LDA $0A           ; The requested local ID is $05.
80:D155   8   8   ASL A
80:D156   8   8   TAX
80:D157   8   8   JMP ($F9EA,X)     ; Byte offset $0A in the $F9EA directory.
```

### 80:FA19

Trail bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA19   8   8   JSL $018539       ; Call the follower in bank $01.
80:FA1D   8   8   RTS               ; Return to the effect pass.
```

### 01:8539

Follow the satellite cursor or retire.

```asm
; Source    M   X   Instruction       Interpretation
01:8539   8   8   LDX $01
01:853B   8   8   BNE $01:854C      ; Only initialization selects a cursor.
01:853D   8   8   INC $01
01:853F   8   8   LDA #$54
01:8541   8   8   STA $16           ; Use family $54.
01:8543   8   8   LDX $0B
01:8545   8   8   LDA $B5A4,X       ; Ordinals 0, 1, 2 select 1, 0, 0 from $06:B5A4.
01:8548   8   8   JSL $08C690
01:854C   8   8   REP #$30
01:854E  16  16   LDA $0B
01:8550  16  16   AND #$00FF
01:8553  16  16   ASL A
01:8554  16  16   TAY
01:8555  16  16   LDX $0C           ; Use the linked satellite address without a validity check.
01:8557  16  16   LDA $003D,X
01:855A  16  16   CLC
01:855B  16  16   ADC $B59E,Y       ; Add -16, -24 or -32 from the signed word table at $06:B59E.
01:855E  16  16   AND #$00FF        ; Wrap to 256 bytes. The high byte next to +$3D does not contribute.
01:8561  16  16   TAY
01:8562  16  16   PEA $067F
01:8565  16  16   PLB               ; Select DB=$7F.
01:8566  16  16   LDA ($1A),Y
01:8568  16  16   CMP #$FFFF        ; Only the X word is tested against $FFFF.
01:856B  16  16   BNE $01:8572
01:856D  16  16   PLB               ; Restore bank $06 before the sentinel release.
01:856E  16  16   JML $00DB5C       ; Release through $00:DB5C in M16/X16.
```

### 01:8572

Read one live history sample.

```asm
; Source    M   X   Instruction       Interpretation
01:8572  16  16   STA $05           ; Copy X.
01:8574  16  16   INY
01:8575  16  16   INY
01:8576  16  16   LDA ($1A),Y
01:8578  16  16   STA $08           ; Copy Y.
01:857A  16  16   INY
01:857B  16  16   INY
01:857C  16  16   SEP #$20          ; Read the following selector in byte mode.
01:857E   8  16   LDA ($1A),Y
01:8580   8  16   STA $12           ; Copy the stored draw class.
01:8582   8  16   PLB               ; Restore data bank $06.
01:8583   8  16   SEP #$10
01:8585   8   8   JML $00D859       ; Request visibility. The controller does not advance the trail animation here.
```

### 08:E167

Phase eight secondary contact effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E167   8   8   PHP
08:E168   8   8   SEP #$20
08:E16A   8   8   REP #$10
08:E16C   8  16   JSL $00DA97       ; Try the separate forty-slot pool at $1818. Return M8/X16.
08:E170   8  16   BNE $08:E18F      ; Failure skips all writes.
08:E172   8  16   INC $0000,X
08:E175   8  16   LDA #$09
08:E177   8  16   STA $000A,X       ; Set type 1 ID $09.
08:E17A   8  16   LDA #$01
08:E17C   8  16   STA $000B,X       ; Use variant one.
08:E17F   8  16   REP #$20
08:E181  16  16   LDA $33
08:E183  16  16   STA $0005,X       ; Transfer the integer contact point from +$33 and +$35.
08:E186  16  16   LDA $35
08:E188  16  16   STA $0008,X
08:E18B  16  16   TDC
08:E18C  16  16   STA $001A,X       ; Save the weapon address at +$1A.
08:E18F  16  16   PLP               ; Restore status from M8/X16 on failure or M16/X16 after a successful copy.
```

### 08:E190

Secondary effect return.

```asm
; Source    M   X   Instruction       Interpretation
08:E190   8   8   RTL               ; The phase-eight jump returns through RTL to the weapon bridge.
```

### 08:B051

Stored-shot selection on this path.

```asm
; Source    M   X   Instruction       Interpretation
08:B051   8   8   LDA #$06
08:B053   8   8   STA $59           ; Place value six in player +$59.
08:B055   8   8   STZ $8F           ; Consume the +$8F stock.
08:B057   8   8   LDA #$08
08:B059   8   8   STA $A9           ; Prepare attribute eight.
08:B05B   8   8   JMP $BD51
```

### 08:BDFF

Second selector writer.

```asm
; Source    M   X   Instruction       Interpretation
08:BDFF   8   8   LDA #$06
08:BE01   8   8   STA $59           ; Also set +$59 to six.
08:BE03   8   8   LDA #$08
08:BE05   8   8   STA $A9
08:BE07   8   8   STZ $8F           ; Clear the same stock and go to $BD51.
08:BE09   8   8   JMP $BD51
```

### 08:B711

Common firing request.

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; Try the nine-slot pool. $00:DB02 normalizes M16/X16, returning M8/X16 with Z set on success.
```

### 08:B715

Admit and activate a core.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; No free slot skips creation.
08:B717   8  16   JSR $B837         ; Select the projectile ID using the free address in X16.
08:B71A   8  16   BEQ $08:B795      ; A zero result also cancels.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E
08:B720   8  16   JSR $C4E9
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; Final player gate before activation.
08:B735   8  16   INC $35           ; Player +$35 is $0A0D.
08:B737   8  16   INC $0000,X       ; Activate the record.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000        ; Default variant zero.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; The $0C exception does not apply to the default arm request.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Write core variant zero.
```

### 08:B862

Player selector table.

```asm
; Source    M   X   Instruction       Interpretation
08:B862   8  16   TXY               ; Keep the free address in Y16.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A             ; Six shifted right once gives three.
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Bank $06 byte $AF25 is $1D.
08:B86A   8  16   STA $000A,Y
08:B86D   8  16   BNE $08:B87C      ; A nonzero lookup skips the zero-ID exception.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero special-weapon selections use a separate route.
08:B885   8  16   JMP $B926         ; Ordinary arm shot keeps the table ID.
```

### 08:B926

Return to firing.

```asm
; Source    M   X   Instruction       Interpretation
08:B926   8  16   STZ $0012,X
08:B929   8  16   LDA $000A,Y       ; Load the selected ID through Y.
08:B92C   8  16   TYX               ; Restore the record pointer in X16.
08:B92D   8  16   SEP #$20
08:B92F   8  16   RTS
```

### 08:B781

Gun position index and common exit.

```asm
; Source    M   X   Instruction       Interpretation
08:B781   8  16   LDA $0F
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000
08:B789   8  16   ASL A             ; Double the sum of the pose nibble and firing offset.
08:B78A   8  16   STA $003C,X       ; Supply +$3C for the gun anchor.
08:B78D   8  16   STA $1F44
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13
08:B795   8  16   SEP #$10          ; Normalize indices, including failed requests.
08:B797   8   8   STZ $59           ; Consume the request.
08:B799   8   8   RTS
```

### 08:D7AC

Target-side weapon eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:D7AC   8  16   LDX #$10D8        ; X16 starts on the first weapon slot.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an inactive projectile.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; A nonzero weapon +$30 suppresses overlap. This check does not exclude phase ten.
08:D7BB   8  16   JSL $08D865       ; Test the collision boxes.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Enter the hit response on contact.
```

### 08:DAD4

Classify weapon response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAD4   8  16   LDA $F3A4,Y       ; Read $06:F3A4 plus the receiver row offset and weapon ID.
08:DAD7   8  16   BPL $08:DAE7      ; Low responses use normal damage. Negative response bytes select an indirect handler.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; For example, receiver row zero with ID $1D gives $80 at $06:F473, selecting offset zero.
08:DAE2   8  16   LDX $0000         ; Recover weapon X16.
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAFD

Ordinary damage branch.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the table damage from the receiver's seven-bit HP.
08:DB05   8  16   BMI $08:DB28      ; Negative or zero selects the lethal path.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; A survivor sends the weapon to phase eight.
08:DB16   8  16   STZ $0002,X       ; Reset substate.
08:DB19   8  16   STZ $0003,X       ; Clear +$03. The +$30 increment follows at $DB23.
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; For ID $1D increment the weapon's hit suppression byte.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Lethal branch.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Zero target health.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon phase six without incrementing +$30.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark the target response.
```

### 08:DB7D

Reflection response for selector zero.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the weapon pointer from scratch.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Enter phase four.
08:DB85   8  16   STZ $0002,X       ; Clear the weapon substate.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; ID $1D passes both exceptions and increments +$30.
08:DB96   8  16   STZ $0004
08:DB99   8  16   INC $0005
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

### 08:B6E7

Common pose request gates.

```asm
; Source    M   X   Instruction       Interpretation
08:B6E7   8   8   STA $0000
08:B6EA   8   8   LDA $35
08:B6EC   8   8   CMP $67
08:B6EE   8   8   BCS $08:B6E2      ; Reject at the current shot limit.
08:B6F0   8   8   LDA $1F1E
08:B6F3   8   8   BNE $08:B6E2      ; Reject while a prior request is pending.
08:B6F5   8   8   LDA $33
08:B6F7   8   8   BEQ $08:B711      ; Default weapon selection zero reaches the free-slot search.
```

### 08:B837

ID selection entry.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Zero or one goes through the ordinary selection gate.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; The default arm route accepts selection zero here.
```

### 08:B856

Additional gate for a different weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Default selection bypasses the check for selection two.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853
```

### 08:DA9B

Target response table input.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000         ; Store the colliding weapon's byte ID as a word.
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28           ; The target in D provides the receiver class.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read the relative row offset using twice the class.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon ID.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Retain it for the response code.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA               ; Clear the hidden high accumulator before TAX in the indirect path.
```

### 08:DB54

Preserve the contact point.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Compute overlap location.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X       ; Save integer X in the weapon.
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X       ; Save integer Y for phase eight.
08:DB70  16  16   SEP #$30          ; Normalize M8/X8 before returning the response.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA
08:DB78   8   8   RTL
```

## Sources

- `tools/parity/extract_x2_arm_buster.py`
- `docs/parity/x2-arm-buster-source.json`
- `XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs`
- `XSharp/Engine/PlayerX2ArmBuster.cs`
- `XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs`
- `XSharp.Tests/X2ArmBusterTests.cs`
- `XSharp.Tests/PlayerX2ArmFiringTests.cs`

## Open questions

- The pattern has 14 six-byte rows starting at $06:BA5C with duration one, then a zero duration at $06:BAB0. The selector is two for seven rows and six for seven. The extractor retains 97 bytes, but the zero resets the cursor at offset 84. The initial row loads without integrating. The next attached update loads the following row before moving.
- Family $54 selector one starts with bit seven set at $2F:D0B4. A reflected satellite tests this marker immediately. Core impact selector three starts at $2F:D0C7 and reaches its marker after eight advances, tested on the following impact call. The comment at X2ArmBusterControl.cs line 103 gives $08:DB19 for the suppression increment. That address clears +$03. The increment is at $08:DB23. This is an address correction.
- PlayerX2ArmBuster counts fewer than eight matching weapons when original slots are enabled. The ROM searches nine physical records. The actor rounds a satellite origin to the core's integers, whereas native copies retain destination fractions. The controller follows a live core reference, whereas the ROM accepts any active slot with the same ID. Check slot pressure and reuse before attributing visible differences.
- The hosted controller advances a trail index. I found no corresponding writes to two variant-indexed histories or allocation of six small followers in the reviewed host paths. Draining does not by itself set +$30. Target eligibility still depends on overlap and receiver state. I inspected controller and fixture tests without running them. No gameplay or visual parity claim follows.
