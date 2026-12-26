# X3 — Triad Thunder nodes, linked discharge and scatter

X3 USA revision 00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The uncharged Triad Thunder node is weapon pool $F7A8 selector $09. The leader requests two satellites, then each node requests $1B arcs. Three fixed link bits and the first slot phase coordinate discharge and up to three paid restarts. At $01:9BFD a released shot preserves both the sample count and any request. X3TriadNode.CheckShot clears both on release. The distinction matters for intermittent input and for a release after four samples before phase-four expiry.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Node D, $40 bytes | +$00 | 1 | Active when nonzero. Child claim writes $48 into a slot with a free first word. | `80:DBA7`, `01:9AB4`, `02:D8C9`, `02:D935` |
| Node D, $40 bytes | +$01 | 1 | Even routine offset. Zero initializes, two dispatches, four or eight interrupt, six resumes and ten retires. | `01:9A0B`, `01:9A1E`, `01:9ADA`, `01:9B8E`, `01:9BE1`, `01:9CC7` |
| Node D, $40 bytes | +$02 | 1 | Phase byte offset. Zero expands, two waits, four sustains the link, six delays then falls. | `01:9ADD`, `01:9AFD`, `01:9B2C`, `01:9B92`, `01:9C60`, `01:9CCB` |
| Node D, $40 bytes | +$04 | 3 | X fraction then signed integer word at +$05. Initialization and following leave the fractional byte intact. | `01:9A7E`, `01:9CAB`, `02:D795`, `02:D7A2` |
| Node D, $40 bytes | +$07 | 3 | Y fraction followed by integer Y at +$08. Starts eight pixels above the player. | `01:9A87`, `01:9CB6`, `02:D7AB`, `02:D7BE` |
| Node D, $40 bytes | +$0A | 1 | Weapon pool ID. $09 dispatches the node, while $1B dispatches the arc. | `80:DBFF`, `01:9A41`, `01:9ABA`, `01:9B40`, `01:9B82` |
| Node D, $40 bytes | +$0B | 1 | Ordinal zero is the leader. Satellites have one or two. Outgoing arcs additionally carry bit 4. | `01:9A3D`, `01:9A6A`, `01:9AC5`, `01:9B43`, `01:9B63`, `01:9B85`, `01:9C6E`, `01:9F97` |
| Node D, $40 bytes | +$0E | 1 | View service writes $81 inside or zero outside. The caller removes bit 7 before the next update. The fall tests all remaining bits. | `80:DBFD`, `01:9BC8`, `02:D658`, `02:D65F` |
| Node D, $40 bytes | +$11 | 1 | Bits 4 and 5 come from player flags. Bit 7 toggles each repeat and negates both vector components when set. | `01:9A3B`, `01:9ABF`, `01:9C5A`, `01:8CB6` |
| Node D, $40 bytes | +$12 | 1 | Display selector initially zero. | `01:9A28`, `02:D663` |
| Node D, $40 bytes | +$16 | 1 | Assembly selector $0B. | `01:9A5E` |
| Node D, $40 bytes | +$1A | 2 | Signed 8.8 horizontal velocity added to X. | `01:9A74`, `01:9BAF`, `01:9C7D`, `02:D793` |
| Node D, $40 bytes | +$1C | 2 | Signed 8.8 upward velocity subtracted from Y. Falling subtracts another $20 after limiting the current value to at least $FC00 in the reachable range. | `01:9A79`, `01:9BD5`, `01:9C86`, `02:D707`, `02:D7A9` |
| Node D, $40 bytes | +$1E | 2 | Adjacent vertical and horizontal decrement bytes, $20 and zero for the fall. | `01:9BA9`, `01:9BAD`, `02:D6FC`, `02:D70A` |
| Node D, $40 bytes | +$20 | 2 | Node record word $B93C, also published by X3TriadThunderWeapon. | `01:9A96` |
| Node D, $40 bytes | +$22 | 4 | Saved integer X and Y before the controller runs, two words. | `80:DBF3`, `80:DBF7` |
| Node D, $40 bytes | +$30 | 1 | Incremented at initialization, restart and discharge, cleared at entry to phase two. | `01:9A2A`, `01:9B09`, `01:9BA1`, `01:9C5C` |
| Node D, $40 bytes | +$31 | 2 | Word $E076, consumer not established here. | `01:9A9B` |
| Node D, $40 bytes | +$37 | 1 | Qualifying shot sample count. Bit 7 prevents further increments. A sample without bit 6 set at $0A13 preserves the count. | `01:9A30`, `01:9BFF`, `01:9C03`, `01:9C10`, `01:9C2C`, `01:9C3A` |
| Node D, $40 bytes | +$38 | 1 | Ticks remaining. Decrement to zero transitions in phases zero through four. Phase six acts only when already zero at entry. | `01:9A68`, `01:9AF5`, `01:9B07`, `01:9B24`, `01:9B36`, `01:9B5B`, `01:9B9F`, `01:9BBB`, `01:9C64` |
| Node D, $40 bytes | +$39 | 1 | Resume phase copied on entry to phases two, four and six. The repeat writes zero to the live phase only. | `01:9B03`, `01:9B32`, `01:9B94`, `01:9CC9` |
| Node D, $40 bytes | +$3A | 1 | Link valid in bit 7 and repeat latched in bit 6. Ordinary discharge skips the full clear used by interruption. | `01:9A2E`, `01:9B3A`, `01:9B7E`, `01:9C0D`, `01:9C14`, `01:9C3C`, `01:9C4E` |
| Node D, $40 bytes | +$3B | 4 | Two integer words store the player position at the most recent follow. | `01:9A8C`, `01:9A91`, `01:9CA6`, `01:9CB1`, `01:9CBB`, `01:9CC0` |
| Node D, $40 bytes | +$3F | 1 | Successful leader repeats. Starts at zero and stops at three on the ordinary path. | `01:9A32`, `01:9C2E`, `01:9C48` |
| Low WRAM | $0000 | 2 | Absolute scratch bytes for child ID and subtype, separate from the direct-page slot. | `01:9A43`, `01:9AA6`, `01:9AB7`, `01:9AC2`, `01:9B40`, `01:9B82` |
| Low WRAM | $09DA | 1 | Player state $2C marks the node for retirement. States $1E and $18 inhibit repeat. | `01:9AD1`, `01:9BED`, `01:9C21` |
| Low WRAM | $09DD | 2 | Player integer X. | `01:9A7B`, `01:9CA2` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `01:9A80`, `01:9CAD` |
| Low WRAM | $09FF | 1 | At least one of the low seven bits is needed for repeat eligibility. | `01:9BE6`, `01:9C1A` |
| Low WRAM | $0A0D | 1 | Outstanding weapon count. Successful child allocations increment it and shared retirement decrements it. | `01:9AAF`, `01:9F99` |
| Low WRAM | $0A13 | 1 | Input mask $40 samples the shot request. | `01:9BF8`, `01:9BFB` |
| Low WRAM | $10DA | 1 | First physical weapon slot phase, used directly by satellites after their phase-four timers expire. | `01:9B70` |
| Low WRAM | $1112 | 1 | First of three fixed link bytes separated by $40. All three sign bits must be set. | `01:9C8D`, `01:9C92`, `01:9C97` |
| Data bank $06 | $B998 | 12 | Three pairs of signed 8.8 words, four bytes each. Initial X and upward Y are (0,4), (-4,-4), (4,-4) pixels per tick. | `01:9A71`, `01:9A76` |
| Data bank $06 | $B9A4 | 12 | Repeat pairs in the same units are (0,5), (-4,-3), (4,-3) before sign adjustment. | `01:9C76`, `01:9C7F` |
| Low WRAM | $0A0B | 1 | Even weapon selection, player +$33. Six indexes the ordinary Triad cost and produces map index three with zero adjustment. | `04:A53A`, `04:A566` |
| Low WRAM | $1FB9 + selection | 2 | Low fourteen bits of the indexed weapon meter determine availability. Repeat consumes at most the remaining balance. | `04:A57F`, `04:A593` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7BA` | `21 F8` | `80` | `80:F821` | `80:DC03` | Word at $F7A8 + 2 * $09 enters the node bridge. |
| `01:9A10` | `1C 9A` | `01` | `01:9A1C` | `01:9A0D` | Byte offset 0 selects initialization. |
| `01:9A12` | `D1 9A` | `01` | `01:9AD1` | `01:9A0D` | Byte offset 2 selects phase-dispatch. |
| `01:9A14` | `D0 9C` | `01` | `01:9CD0` | `01:9A0D` | Byte offset 4 selects interruption. |
| `01:9A16` | `C5 9C` | `01` | `01:9CC5` | `01:9A0D` | Byte offset 6 selects resume. |
| `01:9A18` | `D0 9C` | `01` | `01:9CD0` | `01:9A0D` | Byte offset 8 selects interruption. |
| `01:9A1A` | `97 9F` | `01` | `01:9F97` | `01:9A0D` | Byte offset 10 selects retirement. |
| `01:9AE2` | `EA 9A` | `01` | `01:9AEA` | `01:9ADF` | Byte offset 0 selects expansion. |
| `01:9AE4` | `15 9B` | `01` | `01:9B15` | `01:9ADF` | Byte offset 2 selects link-delay. |
| `01:9AE6` | `4C 9B` | `01` | `01:9B4C` | `01:9ADF` | Byte offset 4 selects connection. |
| `01:9AE8` | `BB 9B` | `01` | `01:9BBB` | `01:9ADF` | Byte offset 6 selects scatter. |
| `04:A543` | `8B B3` | `06` | `06:B38B` | `04:A542` | DBR-relative byte map, indexed by selection divided by two plus adjustment. |
| `04:A56C` | `52 B3` | `06` | `06:B352` | `04:A56B` | Cost table indexed by the even selection byte. |
| `01:9A72` | `98 B9` | `06` | `06:B998` | `01:9A71` | Initial X component base, inherited DBR $06. |
| `01:9A77` | `9A B9` | `06` | `06:B99A` | `01:9A76` | Initial upward component base. |
| `01:9C77` | `A4 B9` | `06` | `06:B9A4` | `01:9C76` | Repeat X component base. |
| `01:9C80` | `A6 B9` | `06` | `06:B9A6` | `01:9C7F` | Repeat upward component base. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Call the pool selector for this slot. |
| `80:F822` | `0B 9A 01` | encoded | `01:9A0B` | `80:F821` | Enter the Triad Thunder node controller, distinct from the $1B arc. |
| `01:9A49` | `A1 9A` | `01` | `01:9AA1` | `01:9A48` | Try to create node one. |
| `01:9A4E` | `A1 9A` | `01` | `01:9AA1` | `01:9A4D` | Try node two independently of the previous carry. |
| `01:9A53` | `2B 80 01` | encoded | `01:802B` | `01:9A52` | Send control value $3C once for the primary node. |
| `01:9A59` | `2F 87 00` | encoded | `00:872F` | `01:9A58` | Primary-only service with Y = $38. |
| `01:9A63` | `67 B9 04` | encoded | `04:B967` | `01:9A62` | Start the first node animation. |
| `01:9A9E` | `36 D6 02` | encoded | `02:D636` | `01:9A9D` | Return via the common view test without running phase zero. |
| `01:9AAA` | `C4 D8 02` | encoded | `02:D8C4` | `01:9AA9` | Look for a zero slot word. |
| `01:9AEB` | `4A B9 04` | encoded | `04:B94A` | `01:9AEA` | Advance animation before moving. |
| `01:9AEF` | `8E D7 02` | encoded | `02:D78E` | `01:9AEE` | Integrate signed 8.8 velocity, subtracting the vertical component. |
| `01:9AF3` | `A0 9C` | `01` | `01:9CA0` | `01:9AF2` | Then add the player displacement. |
| `01:9AFA` | `36 D6 02` | encoded | `02:D636` | `01:9AF9` | Return through the visibility service. |
| `01:9B0E` | `67 B9 04` | encoded | `04:B967` | `01:9B0D` | Switch to animation one. |
| `01:9B12` | `36 D6 02` | encoded | `02:D636` | `01:9B11` | Refresh visibility. |
| `01:9B16` | `E4 9B` | `01` | `01:9BE4` | `01:9B15` | Poll the shot request even before the connection is made. |
| `01:9B19` | `A0 9C` | `01` | `01:9CA0` | `01:9B18` | Add integer player deltas. |
| `01:9B1C` | `8B 9C` | `01` | `01:9C8B` | `01:9B1B` | Test three fixed link bytes. |
| `01:9B21` | `4A B9 04` | encoded | `04:B94A` | `01:9B20` | Advance the animation. |
| `01:9B29` | `36 D6 02` | encoded | `02:D636` | `01:9B28` | Refresh visibility. |
| `01:9B46` | `A1 9A` | `01` | `01:9AA1` | `01:9B45` | Pass the unmodified node number. Allocation failure has no retry here. |
| `01:9B49` | `36 D6 02` | encoded | `02:D636` | `01:9B48` | Return through the common service with 16-bit indexes. |
| `01:9B4D` | `E4 9B` | `01` | `01:9BE4` | `01:9B4C` | Update the repeat request. |
| `01:9B50` | `A0 9C` | `01` | `01:9CA0` | `01:9B4F` | Follow player motion. |
| `01:9B53` | `8B 9C` | `01` | `01:9C8B` | `01:9B52` | Verify link bits even on the last tick. |
| `01:9B58` | `4A B9 04` | encoded | `04:B94A` | `01:9B57` | Advance animation only if linked. |
| `01:9B60` | `36 D6 02` | encoded | `02:D636` | `01:9B5F` | Refresh visibility. |
| `01:9B68` | `17 9C` | `01` | `01:9C17` | `01:9B67` | Check eligibility, request bit and budget, then restart on success. |
| `01:9B6D` | `36 D6 02` | encoded | `02:D636` | `01:9B6C` | Leader has restarted. Refresh visibility. |
| `01:9B78` | `53 9C` | `01` | `01:9C53` | `01:9B77` | Phase zero means follow the leader restart without a debit. |
| `01:9B7B` | `36 D6 02` | encoded | `02:D636` | `01:9B7A` | Refresh visibility. |
| `01:9B8A` | `A1 9A` | `01` | `01:9AA1` | `01:9B89` | Request $1B even on a broken link. Ignore allocation carry. |
| `01:9B97` | `35 BE 04` | encoded | `04:BE35` | `01:9B96` | Sample the random generator. |
| `01:9BA6` | `67 B9 04` | encoded | `04:B967` | `01:9BA5` | Set animation two. |
| `01:9BB8` | `36 D6 02` | encoded | `02:D636` | `01:9BB7` | Refresh visibility. |
| `01:9BC2` | `A0 9C` | `01` | `01:9CA0` | `01:9BC1` | Follow during the delay. |
| `01:9BC5` | `36 D6 02` | encoded | `02:D636` | `01:9BC4` | Refresh visibility before the next tick. |
| `01:9BD8` | `F8 D6 02` | encoded | `02:D6F8` | `01:9BD7` | Apply the falling update. |
| `01:9BDC` | `36 D6 02` | encoded | `02:D636` | `01:9BDB` | Recompute visibility after motion. |
| `01:9C43` | `56 A5 04` | encoded | `04:A556` | `01:9C42` | Ask the debit helper for mode zero. |
| `01:9C69` | `67 B9 04` | encoded | `04:B967` | `01:9C68` | Reset the animation to zero. |
| `01:9C7A` | `B3 8C 01` | encoded | `01:8CB3` | `01:9C79` | Negate conditionally on bit 15 of the word starting at +$10. |
| `01:9C83` | `B3 8C 01` | encoded | `01:8CB3` | `01:9C82` | Apply the same conditional negation. |
| `01:9CCE` | `D1 9A` | `01` | `01:9AD1` | `01:9CCD` | Run the cancellation gate again in the same call. |
| `01:9CD1` | `7E 9B` | `01` | `01:9B7E` | `01:9CD0` | Enter the interrupted discharge, clearing the full link byte. |
| `01:9F9D` | `33 D9 02` | encoded | `02:D933` | `01:9F9C` | Tail-call the common record clear. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Use player +$59 as the debit mode. |
| `04:A557` | `5A A5` | `04` | `04:A55A` | `04:A556` | Invoke the same debit service used by initial admission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Walk the player weapon pool with D as the slot base.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8. The last admitted slot is $12D8.
80:DBA4  16   8   TCD
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00           ; Only nonzero occupancy bytes dispatch.
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Call the pool selector for this slot.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; Nonzero $1F25 diverts to the alternate loop.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Advance by $40 bytes with carry clear.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Unsigned comparison against the one-past address.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBEF

Snapshot integer coordinates, clear bit 7 of the status and dispatch by local ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Previous integer X.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Previous integer Y.
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear only the top bit.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A             ; Twice $09 gives $12.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; The table is in program bank $80. This pool has no stage-event family.
```

### 80:F821

Long weapon call with a short return to the slot loop.

```asm
; Source    M   X   Instruction       Interpretation
80:F821   8   8   JSL $019A0B       ; Enter the Triad Thunder node controller, distinct from the $1B arc.
80:F825   8   8   RTS               ; The controller returns long to this RTS.
```

### 01:9A0B

Select the node routine from six program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
01:9A0B   8   8   LDX $01           ; Routine is already a byte displacement.
01:9A0D   8   8   JMP ($9A10,X)     ; No bounds check, with $04 and $08 sharing a target.
```

### 01:9A1C

Initialize the link and display flags, then fan out only for node zero.

```asm
; Source    M   X   Instruction       Interpretation
01:9A1C   8   8   LDA #$02
01:9A1E   8   8   STA $01           ; Set routine $02. Phase +$02 is not explicitly reset here.
01:9A20   8   8   LDA #$FF
01:9A22   8   8   STA $10
01:9A24   8   8   STA $27
01:9A26   8   8   STZ $18
01:9A28   8   8   STZ $12
01:9A2A   8   8   INC $30           ; Increment the current byte before the first timed phase.
01:9A2C   8   8   LDA #$80
01:9A2E   8   8   STA $3A           ; Set link bit 7 and clear the other bits.
01:9A30   8   8   STZ $37
01:9A32   8   8   STZ $3F
01:9A34   8   8   LDA $09E9
01:9A37   8   8   AND #$30
01:9A39   8   8   ORA #$06
01:9A3B   8   8   STA $11           ; Keep $09E9 bits 4 and 5, force low bits to $06.
01:9A3D   8   8   LDA $0B
01:9A3F   8   8   BNE $01:9A5C      ; Nodes one and two skip the entire fan-out.
01:9A41   8   8   LDA $0A
01:9A43   8   8   STA $0000         ; Absolute scratch byte receives this same weapon ID.
01:9A46   8   8   LDA #$01
01:9A48   8   8   JSR $9AA1         ; Try to create node one.
01:9A4B   8   8   LDA #$02
01:9A4D   8   8   JSR $9AA1         ; Try node two independently of the previous carry.
01:9A50   8   8   LDA #$3C
01:9A52   8   8   JSL $01802B       ; Send control value $3C once for the primary node.
01:9A56   8   8   LDY #$38
01:9A58   8   8   JSL $00872F       ; Primary-only service with Y = $38.
```

### 01:9A5C

Select assembly $0B, animation zero and eight initial ticks.

```asm
; Source    M   X   Instruction       Interpretation
01:9A5C   8   8   LDA #$0B
01:9A5E   8   8   STA $16
01:9A60   8   8   LDA #$00
01:9A62   8   8   JSL $04B967       ; Start the first node animation.
01:9A66   8   8   LDA #$08
01:9A68   8   8   STA $38           ; Seed the expansion countdown.
01:9A6A   8   8   LDA $0B
01:9A6C   8   8   ASL A
01:9A6D   8   8   ASL A
01:9A6E   8   8   TAX               ; The 8-bit node index is multiplied by four.
```

### 01:9A6F

Load two signed words, position at player Y minus eight and record the unshifted origin.

```asm
; Source    M   X   Instruction       Interpretation
01:9A6F   8   8   REP #$20
01:9A71  16   8   LDA $B998,X       ; Horizontal word at $B998 + 4 * node.
01:9A74  16   8   STA $1A
01:9A76  16   8   LDA $B99A,X       ; Vertical word in the same four-byte record.
01:9A79  16   8   STA $1C
01:9A7B  16   8   LDA $09DD
01:9A7E  16   8   STA $05
01:9A80  16   8   LDA $09E0
01:9A83  16   8   CLC
01:9A84  16   8   ADC #$FFF8        ; Add negative eight in word precision.
01:9A87  16   8   STA $08
01:9A89  16   8   LDA $09DD
01:9A8C  16   8   STA $3B
01:9A8E  16   8   LDA $09E0
01:9A91  16   8   STA $3D           ; The follow anchor keeps full player Y.
01:9A93  16   8   LDA #$B93C
01:9A96  16   8   STA $20           ; Store word $B93C.
01:9A98  16   8   LDA #$E076
01:9A9B  16   8   STA $31           ; Store word $E076.
01:9A9D  16   8   JML $02D636       ; Return via the common view test without running phase zero.
```

### 01:9AA1

Child creation helper, shown with 8-bit indexes on entry. Connecting arcs enter with 16-bit indexes.

```asm
; Source    M   X   Instruction       Interpretation
01:9AA1   8   8   PHP               ; Preserve the calling widths.
01:9AA2   8   8   SEP #$20
01:9AA4   8   8   REP #$10
01:9AA6   8  16   STA $0001         ; Absolute scratch holds the subtype.
01:9AA9   8  16   JSL $02D8C4       ; Look for a zero slot word.
01:9AAD   8  16   BNE $01:9ACE      ; Nonzero result skips the count and all child writes.
01:9AAF   8  16   INC $0A0D         ; Count the claim only on success.
01:9AB2   8  16   LDA #$48
01:9AB4   8  16   STA $0000,X       ; Set occupancy $48.
01:9AB7   8  16   LDA $0000
01:9ABA   8  16   STA $000A,X       ; Copy $09 for sibling nodes or $1B for arcs.
01:9ABD   8  16   LDA $11
01:9ABF   8  16   STA $0011,X       ; Copy display flags before child initialization.
01:9AC2   8  16   LDA $0001
01:9AC5   8  16   STA $000B,X       ; Write node ordinal, optionally with bit 4.
01:9AC8   8  16   STZ $0001,X       ; Only routine +$01 is explicitly cleared here.
01:9ACB   8  16   PLP               ; Restore entry flags and widths.
```

### 01:9ACC

Report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
01:9ACC   8   8   CLC               ; Callers ignore carry clear.
01:9ACD   8   8   RTS
```

### 01:9ACE

Failure restores status without writes to the candidate.

```asm
; Source    M   X   Instruction       Interpretation
01:9ACE   8   8   PLP               ; Restore the incoming index width.
```

### 01:9ACF

Report pool exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
01:9ACF   8   8   SEC               ; Callers also continue on carry set.
01:9AD0   8   8   RTS
```

### 01:9AD1

Abort before phase logic if the player is in state $2C.

```asm
; Source    M   X   Instruction       Interpretation
01:9AD1   8   8   LDA $09DA
01:9AD4   8   8   CMP #$2C
01:9AD6   8   8   BNE $01:9ADD      ; Other states continue to the phase table.
01:9AD8   8   8   LDA #$0A
01:9ADA   8   8   STA $01           ; Mark routine $0A and return. Retirement waits for another dispatch.
01:9ADC   8   8   RTL
```

### 01:9ADD

Choose among four even node phases.

```asm
; Source    M   X   Instruction       Interpretation
01:9ADD   8   8   LDX $02           ; Load the raw phase displacement.
01:9ADF   8   8   JMP ($9AE2,X)     ; Bank $01 supplies the word table and targets.
```

### 01:9AEA

Expand for eight ticks initially or sixteen after a successful repeat.

```asm
; Source    M   X   Instruction       Interpretation
01:9AEA   8   8   JSL $04B94A       ; Advance animation before moving.
01:9AEE   8   8   JSL $02D78E       ; Integrate signed 8.8 velocity, subtracting the vertical component.
01:9AF2   8   8   JSR $9CA0         ; Then add the player displacement.
01:9AF5   8   8   DEC $38
01:9AF7   8   8   BEQ $01:9AFD      ; The zero tick still moves and follows.
01:9AF9   8   8   JML $02D636       ; Return through the visibility service.
```

### 01:9AFD

Advance to the thirty-tick link delay.

```asm
; Source    M   X   Instruction       Interpretation
01:9AFD   8   8   INC $02
01:9AFF   8   8   INC $02
01:9B01   8   8   LDA $02
01:9B03   8   8   STA $39           ; Back up phase $02 for reentry.
01:9B05   8   8   LDA #$1E
01:9B07   8   8   STA $38           ; Seed 30, with the first decrement on a later dispatch.
01:9B09   8   8   STZ $30           ; Clear +$30 for the linked interval.
01:9B0B   8   8   LDA #$01
01:9B0D   8   8   JSL $04B967       ; Switch to animation one.
01:9B11   8   8   JML $02D636       ; Refresh visibility.
```

### 01:9B15

Test input, follow, and verify all three nodes before counting down phase two.

```asm
; Source    M   X   Instruction       Interpretation
01:9B15   8   8   JSR $9BE4         ; Poll the shot request even before the connection is made.
01:9B18   8   8   JSR $9CA0         ; Add integer player deltas.
01:9B1B   8   8   JSR $9C8B         ; Test three fixed link bytes.
01:9B1E   8   8   BCS $01:9B7E      ; A broken link preempts animation and countdown.
01:9B20   8   8   JSL $04B94A       ; Advance the animation.
01:9B24   8   8   DEC $38
01:9B26   8   8   BEQ $01:9B2C      ; Only the zero tick creates a connecting arc.
01:9B28   8   8   JML $02D636       ; Refresh visibility.
```

### 01:9B2C

Move to phase four for 38 ticks and request a connecting arc.

```asm
; Source    M   X   Instruction       Interpretation
01:9B2C   8   8   INC $02
01:9B2E   8   8   INC $02
01:9B30   8   8   LDA $02
01:9B32   8   8   STA $39           ; Back up phase $04.
01:9B34   8   8   LDA #$26
01:9B36   8   8   STA $38           ; Set 38 ticks.
01:9B38   8   8   LDA #$40
01:9B3A   8   8   TRB $3A           ; Clear request bit 6 but preserve +$37 and link bit 7.
01:9B3C   8   8   REP #$10
01:9B3E   8  16   LDA #$1B
01:9B40   8  16   STA $0000         ; Absolute scratch receives weapon ID $1B.
01:9B43   8  16   LDA $0B
01:9B45   8  16   JSR $9AA1         ; Pass the unmodified node number. Allocation failure has no retry here.
01:9B48   8  16   JML $02D636       ; Return through the common service with 16-bit indexes.
```

### 01:9B4C

Preserve link checking and input sampling throughout phase four.

```asm
; Source    M   X   Instruction       Interpretation
01:9B4C   8   8   JSR $9BE4         ; Update the repeat request.
01:9B4F   8   8   JSR $9CA0         ; Follow player motion.
01:9B52   8   8   JSR $9C8B         ; Verify link bits even on the last tick.
01:9B55   8   8   BCS $01:9B7E      ; Failure clears the link before discharge.
01:9B57   8   8   JSL $04B94A       ; Advance animation only if linked.
01:9B5B   8   8   DEC $38
01:9B5D   8   8   BEQ $01:9B63      ; At zero arbitrate restart versus discharge.
01:9B5F   8   8   JML $02D636       ; Refresh visibility.
```

### 01:9B63

Only node zero attempts the repeat debit.

```asm
; Source    M   X   Instruction       Interpretation
01:9B63   8   8   LDA $0B
01:9B65   8   8   BNE $01:9B70      ; Other nodes consult the first slot instead.
01:9B67   8   8   JSR $9C17         ; Check eligibility, request bit and budget, then restart on success.
01:9B6A   8   8   BCS $01:9B80      ; Failure falls into discharge after the link clear instruction.
01:9B6C   8   8   JML $02D636       ; Leader has restarted. Refresh visibility.
```

### 01:9B70

Satellites sample the first slot phase without checking its identity.

```asm
; Source    M   X   Instruction       Interpretation
01:9B70   8   8   LDA $10DA         ; Absolute $10DA is +$02 of slot $10D8.
01:9B73   8   8   CMP #$00
01:9B75   8   8   BNE $01:9B80      ; Nonzero means discharge while retaining link status.
01:9B77   8   8   JSR $9C53         ; Phase zero means follow the leader restart without a debit.
01:9B7A   8   8   JML $02D636       ; Refresh visibility.
```

### 01:9B7E

Interruption prelude shared by lost links and routines $04 and $08.

```asm
; Source    M   X   Instruction       Interpretation
01:9B7E   8   8   STZ $3A           ; Only interrupted entries clear the entire flag byte.
```

### 01:9B80

Request an outgoing arc and prepare a delayed fall.

```asm
; Source    M   X   Instruction       Interpretation
01:9B80   8   8   LDA #$1B
01:9B82   8   8   STA $0000
01:9B85   8   8   LDA $0B
01:9B87   8   8   ORA #$10          ; The outgoing subtype sets bit 4 of the ordinal.
01:9B89   8   8   JSR $9AA1         ; Request $1B even on a broken link. Ignore allocation carry.
01:9B8C   8   8   LDA #$02
01:9B8E   8   8   STA $01           ; Ensure active routine $02 even when entered via $04 or $08.
01:9B90   8   8   LDA #$06
01:9B92   8   8   STA $02
01:9B94   8   8   STA $39           ; Back up phase six.
01:9B96   8   8   JSL $04BE35       ; Sample the random generator.
01:9B9A   8   8   AND #$07
01:9B9C   8   8   CLC
01:9B9D   8   8   ADC #$0A
01:9B9F   8   8   STA $38           ; Use the low three bits plus ten for a delay of 10 through 17.
01:9BA1   8   8   INC $30
01:9BA3   8   8   LDA #$02
01:9BA5   8   8   JSL $04B967       ; Set animation two.
01:9BA9   8   8   STZ $1F
01:9BAB   8   8   LDA #$20
01:9BAD   8   8   STA $1E           ; Vertical acceleration word is $0020.
01:9BAF   8   8   STZ $1A
01:9BB1   8   8   STZ $1B
01:9BB3   8   8   STZ $1C
01:9BB5   8   8   STZ $1D           ; Both velocities are now zero.
01:9BB7   8   8   JML $02D636       ; Refresh visibility.
```

### 01:9BBB

Delay movement in phase six, following the player even on the last decrement.

```asm
; Source    M   X   Instruction       Interpretation
01:9BBB   8   8   LDA $38
01:9BBD   8   8   BEQ $01:9BC8      ; Only a tick starting at zero tests visibility.
01:9BBF   8   8   DEC $38
01:9BC1   8   8   JSR $9CA0         ; Follow during the delay.
01:9BC4   8   8   JML $02D636       ; Refresh visibility before the next tick.
```

### 01:9BC8

Use the existing status byte before applying acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:9BC8   8   8   LDA $0E
01:9BCA   8   8   BEQ $01:9BDF      ; Exactly zero schedules retirement without further movement.
01:9BCC   8   8   REP #$20
01:9BCE  16   8   LDA #$FC00
01:9BD1  16   8   CMP $1C
01:9BD3  16   8   BMI $01:9BD7      ; Test the sign bit of the 16-bit difference $FC00 minus VY. For the reachable falling range, skip the store while VY is greater than -$0400.
01:9BD5  16   8   STA $1C           ; Clamp the old velocity before applying acceleration.
01:9BD7  16   8   JSL $02D6F8       ; Apply the falling update.
01:9BDB  16   8   JML $02D636       ; Recompute visibility after motion.
```

### 01:9BDF

Schedule retirement when the falling node has no remaining status.

```asm
; Source    M   X   Instruction       Interpretation
01:9BDF   8   8   LDA #$0A
01:9BE1   8   8   STA $01           ; Cleanup is deferred to the next dispatch.
01:9BE3   8   8   RTL
```

### 01:9BE4

Accumulate a request on qualifying shot samples. A clear shot bit returns without clearing the counter.

```asm
; Source    M   X   Instruction       Interpretation
01:9BE4   8   8   SEP #$20
01:9BE6   8   8   LDA $09FF
01:9BE9   8   8   AND #$7F
01:9BEB   8   8   BEQ $01:9C10      ; Zero low seven bits of $09FF reset both counter and request.
01:9BED   8   8   LDA $09DA
01:9BF0   8   8   CMP #$1E
01:9BF2   8   8   BEQ $01:9C10      ; Player state $1E resets them too.
01:9BF4   8   8   CMP #$18
01:9BF6   8   8   BEQ $01:9C10      ; Player state $18 has the same effect.
01:9BF8   8   8   LDA $0A13
01:9BFB   8   8   BIT #$40
01:9BFD   8   8   BEQ $01:9C0F      ; Bit 6 clear in $0A13 goes to RTS at $9C0F. It skips the reset at $9C10.
01:9BFF   8   8   LDA $37
01:9C01   8   8   BMI $01:9C0F      ; A prior counter with bit 7 set stops accumulating.
01:9C03   8   8   INC $37
01:9C05   8   8   LDA $37
01:9C07   8   8   CMP #$04
01:9C09   8   8   BMI $01:9C0F      ; After increment compare against four using N. For $01 through $80 the request is set from four onward.
01:9C0B   8   8   LDA #$40
01:9C0D   8   8   TSB $3A           ; Latch bit 6 without disturbing link bit 7.
01:9C0F   8   8   RTS
```

### 01:9C10

Ineligible player or zero status resets both parts of the repeat request.

```asm
; Source    M   X   Instruction       Interpretation
01:9C10   8   8   STZ $37           ; Zero the sample count.
01:9C12   8   8   LDA #$40
01:9C14   8   8   TRB $3A           ; Remove only the request bit.
01:9C16   8   8   RTS
```

### 01:9C17

Handle expiration for node zero and attempt a repeat.

```asm
; Source    M   X   Instruction       Interpretation
01:9C17   8   8   PHP
01:9C18   8   8   SEP #$20
01:9C1A   8   8   LDA $09FF
01:9C1D   8   8   AND #$7F
01:9C1F   8   8   BEQ $01:9C4C      ; Low seven bits of $09FF must be nonzero.
01:9C21   8   8   LDA $09DA
01:9C24   8   8   CMP #$1E
01:9C26   8   8   BEQ $01:9C4C      ; Reject $1E.
01:9C28   8   8   CMP #$18
01:9C2A   8   8   BEQ $01:9C4C      ; Reject $18.
01:9C2C   8   8   STZ $37           ; Reset the counter for a fresh cycle.
01:9C2E   8   8   LDA $3F
01:9C30   8   8   CMP #$03
01:9C32   8   8   BPL $01:9C4C      ; N clear after comparison against three blocks another restart for count three in its normal range.
01:9C34   8   8   CMP #$02
01:9C36   8   8   BMI $01:9C3C
01:9C38   8   8   LDA #$80
01:9C3A   8   8   STA $37           ; At two prior repeats inhibit accumulation with $80 before testing the request.
01:9C3C   8   8   BIT $3A           ; BIT transfers bit 6 of +$3A to V.
01:9C3E   8   8   BVC $01:9C4C      ; V clear denies a restart.
01:9C40   8   8   LDA #$00
01:9C42   8   8   JSL $04A556       ; Ask the debit helper for mode zero.
01:9C46   8   8   BCS $01:9C4C      ; Carry set means no restart.
01:9C48   8   8   INC $3F           ; Only the successful leader increments its repeat count.
01:9C4A   8   8   BRA $01:9C56      ; Join the common restart with status already saved.
```

### 01:9C4C

Denied restart removes the request and restores status.

```asm
; Source    M   X   Instruction       Interpretation
01:9C4C   8   8   LDA #$40
01:9C4E   8   8   TRB $3A           ; Do not clear link bit 7.
01:9C50   8   8   PLP               ; Restore incoming widths.
```

### 01:9C51

Return a failed restart.

```asm
; Source    M   X   Instruction       Interpretation
01:9C51   8   8   SEC               ; Carry selects the regular discharge path.
01:9C52   8   8   RTS
```

### 01:9C53

Satellite entry to restart.

```asm
; Source    M   X   Instruction       Interpretation
01:9C53   8   8   PHP               ; Save status like the leader. No local increment of +$3F.
01:9C54   8   8   SEP #$20
```

### 01:9C56

Relaunch all participating nodes with the opposite orientation.

```asm
; Source    M   X   Instruction       Interpretation
01:9C56   8   8   LDA $11
01:9C58   8   8   EOR #$80          ; Toggle bit 7 of +$11.
01:9C5A   8   8   STA $11
01:9C5C   8   8   INC $30
01:9C5E   8   8   LDA #$00
01:9C60   8   8   STA $02           ; Write phase zero without updating backup +$39.
01:9C62   8   8   LDA #$10
01:9C64   8   8   STA $38           ; Relaunch takes sixteen expansion ticks.
01:9C66   8   8   LDA #$00
01:9C68   8   8   JSL $04B967       ; Reset the animation to zero.
```

### 01:9C6C

Use the second set of node vectors and apply the flip to both components.

```asm
; Source    M   X   Instruction       Interpretation
01:9C6C   8   8   REP #$30
01:9C6E  16  16   LDA $0B
01:9C70  16  16   AND #$00FF        ; Exclude the neighboring byte before scaling the ordinal by four.
01:9C73  16  16   ASL A
01:9C74  16  16   ASL A
01:9C75  16  16   TAX
01:9C76  16  16   LDA $B9A4,X       ; New horizontal word at $B9A4 + 4 * node.
01:9C79  16  16   JSL $018CB3       ; Negate conditionally on bit 15 of the word starting at +$10.
01:9C7D  16  16   STA $1A
01:9C7F  16  16   LDA $B9A6,X       ; Vertical word is two bytes later.
01:9C82  16  16   JSL $018CB3       ; Apply the same conditional negation.
01:9C86  16  16   STA $1C
01:9C88  16  16   PLP               ; Restore caller status.
```

### 01:9C89

Report a completed restart.

```asm
; Source    M   X   Instruction       Interpretation
01:9C89   8   8   CLC               ; The leader caller keeps the new cycle on carry clear.
01:9C8A   8   8   RTS
```

### 01:9C8B

Check bit 7 at offset $3A of the first three $40-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
01:9C8B   8   8   SEP #$20
01:9C8D   8   8   BIT $1112
01:9C90   8   8   BPL $01:9C9C      ; Slot $10D8 fails if its bit is clear.
01:9C92   8   8   BIT $1152
01:9C95   8   8   BPL $01:9C9C      ; Slot $1118 also has to pass.
01:9C97   8   8   BIT $1192
01:9C9A   8   8   BMI $01:9C9E      ; Slot $1158 completes the test. No routine or ID comparison.
01:9C9C   8   8   SEC               ; Report failure.
01:9C9D   8   8   RTS
```

### 01:9C9E

Report all three link bits set.

```asm
; Source    M   X   Instruction       Interpretation
01:9C9E   8   8   CLC               ; Carry clear admits regular phase logic.
01:9C9F   8   8   RTS
```

### 01:9CA0

Translate by integer player movement without modifying fractional bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:9CA0   8   8   REP #$20
01:9CA2  16   8   LDA $09DD
01:9CA5  16   8   SEC
01:9CA6  16   8   SBC $3B           ; New player X minus the saved anchor.
01:9CA8  16   8   CLC
01:9CA9  16   8   ADC $05
01:9CAB  16   8   STA $05           ; Apply the delta to integer X.
01:9CAD  16   8   LDA $09E0
01:9CB0  16   8   SEC
01:9CB1  16   8   SBC $3D           ; Repeat for Y.
01:9CB3  16   8   CLC
01:9CB4  16   8   ADC $08
01:9CB6  16   8   STA $08           ; Apply the delta to integer Y.
01:9CB8  16   8   LDA $09DD
01:9CBB  16   8   STA $3B           ; Refresh X.
01:9CBD  16   8   LDA $09E0
01:9CC0  16   8   STA $3D           ; Refresh Y.
01:9CC2  16   8   SEP #$20
01:9CC4   8   8   RTS
```

### 01:9CC5

Routine six immediately resumes the backed-up phase.

```asm
; Source    M   X   Instruction       Interpretation
01:9CC5   8   8   LDA #$02
01:9CC7   8   8   STA $01           ; Return to active routine two.
01:9CC9   8   8   LDA $39
01:9CCB   8   8   STA $02           ; Restore +$39 into the live phase.
01:9CCD   8   8   JMP $9AD1         ; Run the cancellation gate again in the same call.
```

### 01:9CD0

Routines four and eight share one target.

```asm
; Source    M   X   Instruction       Interpretation
01:9CD0   8   8   JMP $9B7E         ; Enter the interrupted discharge, clearing the full link byte.
```

### 01:9F97

Routine $0A shares retirement with connecting and outgoing arcs.

```asm
; Source    M   X   Instruction       Interpretation
01:9F97   8   8   STZ $0B           ; Clear the part index.
01:9F99   8   8   DEC $0A0D         ; Release one outstanding weapon count.
01:9F9C   8   8   JML $02D933       ; Tail-call the common record clear.
```

### 01:8CB3

Conditional word negation for either vector component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB3  16  16   PHP
01:8CB4  16  16   REP #$20
01:8CB6  16  16   BIT $10           ; In word mode the sign bit belongs to +$11.
01:8CB8  16  16   BPL $01:8CC0      ; A clear high bit skips negation.
01:8CBA  16  16   EOR #$FFFF
01:8CBD  16  16   INC A             ; Complete the negation by adding one.
01:8CBE  16  16   PLP
```

### 01:8CBF

Return the negated component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CBF  16  16   RTL               ; Return to the word store.
```

### 01:8CC0

Restore saved status on the non-flipped path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CC0  16  16   PLP               ; Keep the original component.
```

### 01:8CC1

Return the unchanged component.

```asm
; Source    M   X   Instruction       Interpretation
01:8CC1  16  16   RTL               ; Same return widths on these calls.
```

### 02:D8C4

Search all nine weapon slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8
02:D8C9  16  16   LDA $0000,X       ; Test both occupancy and routine together as a word.
02:D8CC  16  16   BEQ $02:D8C1      ; Zero selects the free slot in X.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Add $40.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318
02:D8D7  16  16   BCC $02:D8C9      ; Stop before $1318.
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; Nonzero failure result with index width still 16.
02:D8DD   8  16   RTL
```

### 02:D8C1

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set zero and narrow A while retaining the 16-bit slot index.
02:D8C3   8  16   RTL
```

### 02:D933

Release selected pairs of bytes in the current record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear occupancy and routine.
02:D937  16   8   STZ $02           ; Also clear the phase word. This is separate from allocation.
02:D939  16   8   STZ $0E           ; Clear status and its neighbor.
02:D93B  16   8   STZ $2C           ; Clear +$2C and +$2D. Most fields are left in place.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D6F8

Apply per-axis decrements before integrating a falling node.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8  16   8   PHP
02:D6F9  16   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Use only the low byte at +$1E.
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Result is old VY minus $20 in the node path. At terminal speed this writes $FBE0.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Horizontal decrement is zero in the node path.
02:D717  16   8   BRA $02:D78F      ; Join after the integrator PHP with saved status available.
```

### 02:D78E

Expansion enters the integrator directly.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Save incoming flags for restoration.
```

### 02:D78F

Add signed horizontal speed and subtract signed vertical speed from 24-bit coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add the 8.8 word at the position fraction.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Propagate carry with the signed high extension.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the upward-positive velocity.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Apply signed borrow to the high coordinate byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore 8-bit A for expansion or 16-bit A for the falling caller.
```

### 02:D7C1

Return from the shared integrator.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Widths shown for expansion.
```

### 02:D636

Bound the node using the camera, shown with the ordinary 8-bit phase caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Unsigned X minus camera plus 32 must be below 320.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Unsigned Y minus camera plus 32 must be below 288.
02:D654  16   8   BCC $02:D65B      ; The inside path refreshes the status.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside clears the whole byte without immediate retirement.
02:D65A   8   8   RTL
```

### 02:D65B

Inside the rectangle enter the shared display tables.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set status to $81.
02:D661   8   8   SEP #$30          ; Both widths become eight.
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Continue to the display layer selected by +$12.
```

### 00:8036

Boot evidence for the assumed data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow both widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install $06 as DBR. Weapon code uses absolute indexed data reads.
```

### 04:A521

Producer on the ordinary weapon admission path with player D and slot Y.

```asm
; Source    M   X   Instruction       Interpretation
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; Zero selection skips the special map.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Player +$AC bit 3 bypasses the debit.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Use player +$59 as the debit mode.
04:A532   8  16   BCS $04:A553      ; Carry set exits before installing a special ID.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Selection $12 bypasses this remap.
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Half the even player selection plus the result in scratch.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; For selection six and zero offset the byte at $06:B38E is $09.
04:A545   8  16   BMI $04:A553      ; A negative map byte is rejected.
04:A547   8  16   STA $000A,Y       ; Install the weapon selector in the reserved slot.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Return the slot address in X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 04:A556

Long-call entry used by the repeat path.

```asm
; Source    M   X   Instruction       Interpretation
04:A556   8   8   JSR $A55A         ; Invoke the same debit service used by initial admission.
04:A559   8   8   RTL               ; Return its carry to the leader.
```

### 04:A55A

Debit mode zero for the ordinary repeat, shown with 8-bit index entry.

```asm
; Source    M   X   Instruction       Interpretation
04:A55A   8   8   PHY
04:A55B   8   8   PHP
04:A55C   8   8   REP #$20
04:A55E  16   8   SEP #$10
04:A560  16   8   AND #$00FF
04:A563  16   8   STA $0006         ; Save the incoming mode as a zero-extended word.
04:A566  16   8   LDX $0A0B
04:A569  16   8   BEQ $04:A5D0      ; No selection goes directly to success.
04:A56B  16   8   LDA $B352,X       ; At index $06 the base cost word is $0100.
04:A56E  16   8   STA $0002
04:A571  16   8   LDA $1FD1
04:A574  16   8   AND #$0005
04:A577  16   8   CMP #$0005
04:A57A  16   8   BNE $04:A57F      ; Halve only if both mask bits in $1FD1 are present.
04:A57C  16   8   LSR $0002
04:A57F  16   8   LDA $1FB9,X
04:A582  16   8   AND #$3FFF
04:A585  16   8   BEQ $04:A5D4      ; Zero low 14 bits means failure.
04:A587  16   8   SEC
04:A588  16   8   SBC $0002
04:A58B  16   8   BPL $04:A590      ; For the ordinary cost and range a negative difference saturates to zero. Positive balances below cost still succeed.
04:A58D  16   8   LDA #$0000
04:A590  16   8   ORA #$C000
04:A593  16   8   STA $1FB9,X       ; Store the balance with both high bits set.
04:A596  16   8   STZ $0004         ; Clear the actor-map adjustment.
04:A599  16   8   LDA $0006
04:A59C  16   8   AND #$00FF
04:A59F  16   8   CMP #$0004
04:A5A2  16   8   BNE $04:A5D0      ; Mode zero skips the mode-four supplement and returns success.
```

### 04:A5D0

Restore saved status on success.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D0  16   8   PLP               ; This restores the caller index width before PLY.
```

### 04:A5D1

Return a successful debit.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D1   8   8   PLY
04:A5D2   8   8   CLC               ; Carry clear allows a restart.
04:A5D3   8   8   RTS
```

### 04:A5D4

Restore saved status on an empty meter.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D4  16   8   PLP               ; No balance write.
```

### 04:A5D5

Return an empty-meter result.

```asm
; Source    M   X   Instruction       Interpretation
04:A5D5   8   8   PLY
04:A5D6   8   8   SEP #$03          ; Set carry and zero.
04:A5D8   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-triad-thunder.md`
- `XSharp/Engine/Players/X3TriadNode.cs`
- `XSharp/Engine/Players/X3TriadThunderData.g.cs`
- `XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs`
- `docs/levels/native-spatial-triggers.md`
- `EnemyExtractor/PlayerWeaponExtractor.TriadThunder.cs`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`

## Open questions

- The inherited data bank $06 is consistent with boot, the extractor and verified vectors. These blocks do not prove the bank on every call path. The $1B arc body, charged form, additional debit mode and display list internals lie outside this node review.
- Static comparison only. Check four nonconsecutive qualifying samples in phase four, then release before expiry. Also test depletion with less than one full debit and an occupied first slot. The managed wrapper passes object references for links, while native code uses fixed WRAM and tests no ID there. The sampled input and all state gates still need a paired trace.
