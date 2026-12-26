# X3 — Arm-buster cross shot, five-slot emission and trail lifetime

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The two player weapon selectors $1F and $20 share a single bank $01 controller. They belong to the nine-slot weapon pool and have no stage event family. The emitting arm shot tries subtypes 4, 3, 2, 1 and 0 in that order. The first four are $20 rays with distinct WRAM history buffers. The last is a $1F center shot with a periodic trail. Allocation stops on the first failure, so the center exists only if all five requests succeed. Weapon setup and effect allocation are separate. A failed full-shot candidate stops the fusion search. The movement limit precedes signed acceleration. Submission precedes the trail callback and its visibility test. An impact or camera exit eventually enters a delayed release shared by both variants.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Cross-shot player weapon record | +$00 | 1 | Occupancy. A fresh allocation increments the record to 1. The alternate pass only advances negative records. | `01:C4AA`, `80:DBA7`, `80:DBC9`, `80:DBCD` |
| Cross-shot player weapon record | +$01 | 1 | Even outer mode. Flight 2, impact 4 or 8, resume 6 and release $0A. The shared damage path supplies these weapon modes. | `01:C54D`, `01:C561`, `01:C60C`, `01:C64B`, `01:C690`, `04:CF4E`, `04:CF60`, `04:CFF1` |
| Cross-shot player weapon record | +$02 | 1 | First selected as twice the ID class. In impact and release modes it becomes an even zero or two substep. | `01:C57D`, `01:C640`, `01:C64D`, `01:C666`, `01:C67F`, `01:C692`, `01:C6A8`, `01:C6B5` |
| Cross-shot player weapon record | +$04 | 3 | Fractional X followed by the integer word. Spawn and impact overwrite only the integer part. Motion adds signed 8.8 VX. | `01:C4C0`, `01:C673`, `01:C62A`, `01:A353` |
| Cross-shot player weapon record | +$07 | 3 | Fractional Y followed by integer Y. Motion subtracts signed upward speed. Impact retains the fraction. | `01:C4C5`, `01:C677`, `01:C62A`, `01:A359` |
| Cross-shot player weapon record | +$0A | 1 | ID from the five-byte table at $06:BB32. $1F selects center metadata and $20 selects ray metadata. | `01:C4AD`, `01:C4B0`, `01:C574`, `01:C577` |
| Cross-shot player weapon record | +$0B | 1 | Subtype Y in descending order 4 to 0. Motion row starts at $06:BBA0 plus 8 times subtype. Only 0 and 1 call $04:BCA2 in setup and flight. | `01:C4B4`, `01:C59C`, `01:C5A6`, `01:C5AB`, `01:C632`, `01:C6A0` |
| Cross-shot player weapon record | +$0E | 1 | Submission status after the camera helper. $81 on a position within the ordinary camera margins, zero outside. $C647 tests the refreshed byte after the callback. | `80:DBFD`, `01:C63C`, `01:C645`, `01:C647` |
| Cross-shot player weapon record | +$0F | 1 | Sequence flags. Impact checks bit 7 before the tick and still ticks and refreshes when changing to the release delay. | `01:C68A`, `01:C68C`, `01:C698` |
| Cross-shot player weapon record | +$10 | 1 | Initialized to $FF. A word BIT at this offset gets its V flag from bit 6 of the next byte. | `01:C56A`, `01:C612`, `01:8CA7` |
| Cross-shot player weapon record | +$11 | 1 | Attributes inherited during emission. Setup preserves $70 and merges the motion row value. Bit 6 reverses VX and both signed acceleration inputs. | `01:C4B9`, `01:C5C3`, `01:C5C5`, `01:C5C9`, `01:8CA7` |
| Cross-shot player weapon record | +$12 | 1 | Submission selector. Zero after setup for either weapon class. | `01:C56C`, `01:C63C` |
| Cross-shot player weapon record | +$16 | 1 | Assembly selected separately for flight and impact. Center uses $54 then $9E. Rays use $3A for both phases. | `01:C589`, `01:C74B` |
| Cross-shot player weapon record | +$18 | 1 | Class-specific resource byte 0 or 8 copied into the linked helpers. | `01:C584`, `01:C6F0`, `01:C725` |
| Cross-shot player weapon record | +$1A | 2 | Horizontal speed in subpixels. Base values 0, 2048, 2048, 1536 and 1536 for subtypes 0 to 4 before facing correction. Clamp only the facing side at magnitude 2048 before acceleration. At the bound the next displacement can reach magnitude 2072, 2175 or 2144. | `01:C5CD`, `01:C5D4`, `01:C619`, `01:C622`, `01:C626`, `02:D7EF` |
| Cross-shot player weapon record | +$1C | 2 | Upward speed is copied without a facing change. The five rows give 0, +384, -384, +192 and -192 subpixels per call. | `01:C5D6`, `01:C5D9`, `02:D7D9` |
| Cross-shot player weapon record | +$1E | 1 | Signed upward acceleration. Every emitted subtype reads zero. | `01:C5AC`, `01:C5B3`, `02:D7C6` |
| Cross-shot player weapon record | +$1F | 1 | Horizontal acceleration byte. Base magnitudes 24, 127, 127, 96 and 96. Sign changes with facing. Subtract its signed value every flight step. The rays initially move against the acceleration direction. | `01:C5B5`, `01:C5BC`, `02:D7DC`, `02:D7EF` |
| Cross-shot player weapon record | +$20 | 2 | Constructed four-byte hitbox reference in bank $06. Center $BB98 has radii 16 by 16, rays $BB9C have 8 by 9. Both offsets are zero. | `01:C5DB`, `01:C5E3`, `01:C5E6` |
| Cross-shot player weapon record | +$30 | 1 | Weapon scan inhibition. Cleared on setup or resume, incremented by impact and written as $0A on an off-camera exit. | `01:C563`, `01:C60E`, `01:C64F`, `01:C67B`, `04:CF57`, `04:CFFE` |
| Cross-shot player weapon record | +$31 | 2 | Transfer base. The word in bytes 2 and 3 of each four-byte row is $DD2D then $DC75 for the center, $DCF0 in both ray phases. | `01:C58E`, `01:C593`, `01:C750`, `01:C755` |
| Cross-shot player weapon record | +$33 | 2 | Integer impact X from the shared overlap result copied into the weapon slot. | `04:CFD2`, `01:C671`, `01:C673` |
| Cross-shot player weapon record | +$35 | 2 | Integer impact Y from the same result. | `04:CFD8`, `01:C675`, `01:C677` |
| Cross-shot player weapon record | +$37 | 1 | Center trail ordinal passed before increment. Even failed eligible attempts increment. On entering delayed release both classes reload it with 10, then wait ten further dispatches. | `01:C56E`, `01:C660`, `01:C6EB`, `01:C6B3`, `01:C6C1` |
| Cross-shot player weapon record | +$38 | 1 | ID class, 0 or 1. Multiplied by four for descriptor and hitbox offsets. | `01:C579`, `01:C5DB`, `01:C743` |
| Cross-shot player weapon record | +$39 | 2 | Bank $7F circular buffer base computed for nonzero variants. Subtypes 1 to 4 give $B800, $B880, $B900 and $B980. Both linked readers inherit this pointer. | `01:C5FC`, `01:C5FF`, `01:A3C3`, `01:C736`, `01:C738` |
| Cross-shot player weapon record | +$3B | 1 | Attribute byte from motion row offset 6. Value 6 for variants 0 to 2, value 4 for variants 3 and 4. | `01:C5BE`, `01:C5C1`, `01:C5C7` |
| Cross-shot player weapon record | +$3C | 1 | Initialized to 20. No countdown of this field is visible in the local flight or release paths. | `01:C572` |
| Cross-shot player weapon record | +$3D | 1 | Byte offset of the next four-byte write. Moves by four modulo 128 during flight, impact and delayed invalidation. | `01:C5F0`, `01:A351`, `01:A366`, `01:A36F`, `01:A383`, `01:85C4` |
| WRAM bank $7F | $B800 | 512 | Four ray buffers of 32 X/Y word pairs. Each initially contains $7F00 words. Flight records coordinates, while impact and release write $FFFF pairs. A reader tests the X word only. | `01:A3C3`, `01:A355`, `01:A35B`, `01:A374`, `01:A378`, `01:85D6`, `01:85D8` |
| Type 1 effect at X | +$0B | 1 | For ID $0F the parameters $11 then $10 select reader variants 1 and 0. After removing the high nibble these index signed displacements -12 and -8 bytes from the next-write cursor using $06:B7DA. | `01:C72D`, `01:858D`, `01:85B5`, `01:85BB`, `01:85CB` |
| Type 1 effect at X | +$0C | 2 | Raw parent direct page used for the history cursor in ID $0F and the X comparison in ID $34. | `01:C733`, `01:85C2`, `01:C6FD`, `01:8830` |
| Type 1 effect at X | +$1A | 2 | In the ID $0F helper this is a history pointer. Read two adjacent words in bank $7F at the cursor plus the masked displacement. | `01:C738`, `01:85D6`, `01:85ED` |
| Type 1 ID $34 marker | +$0B | 1 | Center marker ordinal. The marker uses only its low four bits for a signed vertical offset. | `01:C6ED`, `01:8806`, `01:8808` |
| Type $1D arm core direct page | +$03 | 1 | Arm core emission latch. Consumed once on a positive sequence flag before checking for free slots. | `01:C20B`, `01:C20D`, `01:C20F`, `01:C211` |
| WRAM bank $7E | $0A55 | 1 | Active weapon counter incremented once at initialization and balanced only after the final countdown. | `01:C565`, `01:C6C5` |
| WRAM bank $7E | $0A82 | 1 | Shared auxiliary count. History readers and center markers account for themselves on initialization and removal. The center tests against 16 before allocating. The reader creation loop only checks for a free slot. | `01:C6D1`, `01:8582`, `01:85E0`, `01:87C2`, `01:8827`, `01:C712` |
| WRAM bank $7E | $09CB | 1 | Low two bits gate periodic center attempts. The burst does not initialize a separate four-tick phase. | `01:C656`, `01:C659` |
| WRAM bank $7E | $1F25 | 1 | Switches between normal and alternate passes after individual records. | `80:DBAE`, `80:DBDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7E6` | `8F F8` | `80` | `80:F88F` | `80:DC03` | Center ID $1F indexes $80:F7A8 plus $3E. |
| `80:F7E8` | `8F F8` | `80` | `80:F88F` | `80:DC03` | Ray ID $20 indexes $80:F7A8 plus $40. |
| `80:F890` | `4D C5 01` | encoded | `01:C54D` | `80:F88F` | Both player weapon IDs share this entry. |
| `01:C553` | `5F C5` | `01` | `01:C55F` | `01:C54F` | Even offset $00 selects initialization. |
| `01:C555` | `10 C6` | `01` | `01:C610` | `01:C54F` | Even offset $02 selects flight. |
| `01:C557` | `66 C6` | `01` | `01:C666` | `01:C54F` | Even offset $04 selects impact. |
| `01:C559` | `0A C6` | `01` | `01:C60A` | `01:C54F` | Even offset $06 selects resume flight. |
| `01:C55B` | `66 C6` | `01` | `01:C666` | `01:C54F` | Even offset $08 selects the same impact path. |
| `01:C55D` | `A8 C6` | `01` | `01:C6A8` | `01:C54F` | Even offset $0A selects delayed release. |
| `01:C652` | `56 C6` | `01` | `01:C656` | `01:C642` | Even offset $00 selects the periodic center effect. |
| `01:C654` | `63 C6` | `01` | `01:C663` | `01:C642` | Even offset $02 selects the ray history writer. |
| `01:C66B` | `6F C6` | `01` | `01:C66F` | `01:C668` | Even offset $00 selects impact setup. |
| `01:C66D` | `8A C6` | `01` | `01:C68A` | `01:C668` | Even offset $02 selects impact continuation. |
| `01:C6AD` | `B1 C6` | `01` | `01:C6B1` | `01:C6AA` | Even offset $00 selects delay setup. |
| `01:C6AF` | `BA C6` | `01` | `01:C6BA` | `01:C6AA` | Even offset $02 selects delay countdown. |
| `80:F545` | `FA F5` | `80` | `80:F5FA` | `80:DB1B` | Type 1 ID $0F at $80:F527 plus $1E. |
| `80:F58F` | `A9 F6` | `80` | `80:F6A9` | `80:DB1B` | Type 1 ID $34 at $80:F527 plus $68. |
| `80:F5FB` | `78 85 01` | encoded | `01:8578` | `80:F5FA` | History reader with parent and buffer links. |
| `80:F6AA` | `B8 87 01` | encoded | `01:87B8` | `80:F6A9` | Center marker with ordinal and parent position checks. |
| `80:F7E2` | `85 F8` | `80` | `80:F885` | `80:DC03` | The arm orb uses offset $3A in the player weapon table. |
| `80:F886` | `E8 C0 01` | encoded | `01:C0E8` | `80:F885` | Arm-orb entry including core and satellite paths. |
| `01:C0F6` | `8F C1` | `01` | `01:C18F` | `01:C0F1` | Core mode 2 at program-bank table $C0F4 plus 2. |
| `01:C194` | `2F C4` | `01` | `01:C42F` | `01:C193` | Scan for a full shot. |
| `01:C212` | `9D C4` | `01` | `01:C49D` | `01:C211` | Try the five-piece burst. |
| `01:C602` | `B7 A3` | `01` | `01:A3B7` | `01:C601` | Initialize the ray buffer. |
| `01:C605` | `0D C7` | `01` | `01:C70D` | `01:C604` | Create the ray history readers. |
| `01:C65E` | `CD C6` | `01` | `01:C6CD` | `01:C65D` | Try the center particle. |
| `01:C664` | `4B A3` | `01` | `01:A34B` | `01:C663` | Record a ray position. |
| `01:C686` | `43 C7` | `01` | `01:C743` | `01:C685` | Switch to the impact row. |
| `01:C6A5` | `69 A3` | `01` | `01:A369` | `01:C6A4` | Invalidate the next position during impact. |
| `01:C6BF` | `69 A3` | `01` | `01:A369` | `01:C6BE` | Invalidate a position during the delay. |
| `01:C469` | `5C CC 04` | encoded | `04:CC5C` | `01:C468` | Confirm the core and full shot overlap. |
| `01:C4A5` | `C4 D8 02` | encoded | `02:D8C4` | `01:C4A4` | Find a free player weapon record. |
| `01:C5B0` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5AF` | Apply facing to vertical acceleration. |
| `01:C5B9` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5B8` | Apply facing to horizontal acceleration. |
| `01:C5D1` | `A4 8C 01` | encoded | `01:8CA4` | `01:C5D0` | Apply facing to signed horizontal velocity. |
| `01:C62B` | `C2 D7 02` | encoded | `02:D7C2` | `01:C62A` | Accelerate before movement. |
| `01:C63D` | `36 D6 02` | encoded | `02:D636` | `01:C63C` | Refresh submission status. |
| `01:C6C9` | `33 D9 02` | encoded | `02:D933` | `01:C6C8` | Clear this weapon record. |
| `01:C6D9` | `59 D8 02` | encoded | `02:D859` | `01:C6D8` | Reserve a trail marker slot. |
| `01:C713` | `59 D8 02` | encoded | `02:D859` | `01:C712` | Reserve a history reader slot. |
| `01:85E6` | `28 D9 02` | encoded | `02:D928` | `01:85E5` | Remove the history reader. |
| `01:882B` | `28 D9 02` | encoded | `02:D928` | `01:882A` | Remove the center marker. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBEF

Dispatch an occupied player weapon.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save integer X and Y before the handler. The alternate $DBF9 entry skips this snapshot.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear only bit 7 of the submission flag.
80:DBFF   8   8   LDA $0A
80:DC01   8   8   ASL A
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Double the selector in byte width. The adjacent slots at $F7E6 and $F7E8 contain the same program-bank word.
```

### 80:F88F

Use the common cross-shot veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F88F   8   8   JSL $01C54D       ; Long-call bank $01 and then return to the local pool walker.
80:F893   8   8   RTS
```

### 01:C54D

Choose the outer mode.

```asm
; Source    M   X   Instruction       Interpretation
01:C54D   8   8   LDX $01
01:C54F   8   8   JSR ($C553,X)     ; The byte mode directly indexes six program-bank words.
01:C552   8   8   RTL
```

### 01:C55F

Separate the ID-derived class from the subtype motion row.

```asm
; Source    M   X   Instruction       Interpretation
01:C55F   8   8   LDA #$02
01:C561   8   8   STA $01           ; Enter mode 2 without moving yet.
01:C563   8   8   STZ $30
01:C565   8   8   INC $0A55         ; Increment the active counter once per initialized record.
01:C568   8   8   LDA #$FF
01:C56A   8   8   STA $10           ; Set +$10 to $FF, clear +$12 and +$37, then seed +$3C with 20.
01:C56C   8   8   STZ $12
01:C56E   8   8   STZ $37
01:C570   8   8   LDA #$14
01:C572   8   8   STA $3C
01:C574   8   8   LDA $0A
01:C576   8   8   SEC
01:C577   8   8   SBC #$1F          ; Subtract $1F from the local weapon ID. The result 0 or 1 selects metadata.
01:C579   8   8   STA $38
01:C57B   8   8   TAX
01:C57C   8   8   ASL A
01:C57D   8   8   STA $02           ; Store twice that value in +$02 for the flight callback table. Y then receives four times the class.
01:C57F   8   8   ASL A
01:C580   8   8   TAY
01:C581   8   8   LDA $BBC8,X       ; Read class-specific resource 0 or 8.
01:C584   8   8   STA $18
01:C586   8   8   LDA $BBCA,Y       ; Each four-byte row at $06:BBCA holds assembly, sequence and a little-endian transfer base.
01:C589   8   8   STA $16
01:C58B   8   8   LDA $BBCC,Y
01:C58E   8   8   STA $31
01:C590   8   8   LDA $BBCD,Y
01:C593   8   8   STA $32
01:C595   8   8   LDA $BBCB,Y
01:C598   8   8   JSL $04B967       ; Use the selected sequence.
01:C59C   8   8   LDA $0B
01:C59E   8   8   CMP #$02
01:C5A0   8   8   BPL $01:C5A6      ; On the emitted range only subtypes 0 and 1 call the extra refresh helper.
01:C5A2   8   8   JSL $04BCA2
01:C5A6   8   8   LDA $0B
01:C5A8   8   8   ASL A
01:C5A9   8   8   ASL A
01:C5AA   8   8   ASL A
01:C5AB   8   8   TAX               ; Multiply the original subtype by eight in the byte index.
01:C5AC   8   8   LDA $BBA0,X
01:C5AF   8   8   JSL $018CA4       ; Apply the facing-dependent sign to both acceleration bytes. The first byte is zero in every emitted row.
01:C5B3   8   8   STA $1E
01:C5B5   8   8   LDA $BBA1,X
01:C5B8   8   8   JSL $018CA4
01:C5BC   8   8   STA $1F
01:C5BE   8   8   LDA $BBA6,X
01:C5C1   8   8   STA $3B           ; Cache the attribute value from row byte 6.
01:C5C3   8   8   LDA $11
01:C5C5   8   8   AND #$70
01:C5C7   8   8   ORA $3B
01:C5C9   8   8   STA $11           ; Preserve bits 4 through 6 and merge the row attribute.
01:C5CB   8   8   REP #$20
01:C5CD  16   8   LDA $BBA2,X
01:C5D0  16   8   JSL $018CA4       ; Apply the same sign helper to word VX. VY is copied directly.
01:C5D4  16   8   STA $1A
01:C5D6  16   8   LDA $BBA4,X
01:C5D9  16   8   STA $1C
01:C5DB  16   8   LDA $38
01:C5DD  16   8   AND #$00FF
01:C5E0  16   8   ASL A
01:C5E1  16   8   ASL A
01:C5E2  16   8   CLC
01:C5E3  16   8   ADC #$BB98
01:C5E6  16   8   STA $20           ; Compute $BB98 or $BB9C from the class, independently of subtype.
01:C5E8  16   8   LDA $0B
01:C5EA  16   8   AND #$00FF
01:C5ED  16   8   BEQ $01:C607      ; Subtype zero skips history and satellite creation.
01:C5EF  16   8   DEC A
01:C5F0  16   8   STZ $3D           ; Overlapping word clears zero +$3D through +$3F.
01:C5F2  16   8   STZ $3E
01:C5F4  16   8   REP #$20
01:C5F6  16   8   AND #$00FF
01:C5F9  16   8   XBA
01:C5FA  16   8   LSR A
01:C5FB  16   8   CLC
01:C5FC  16   8   ADC #$B800        ; Base = $B800 + (subtype - 1) * $80.
01:C5FF  16   8   STA $39
01:C601  16   8   JSR $A3B7         ; The shared initializer fills the history in bank $7F and returns M8/X8.
```

### 01:C604

Finish setup.

```asm
; Source    M   X   Instruction       Interpretation
01:C604   8   8   JSR $C70D         ; Try to allocate two history readers for each nonzero subtype.
01:C607   8   8   SEP #$20          ; Subtype zero enters here with M16. Narrow A on all paths.
01:C609   8   8   RTS
```

### 01:C60A

Resume flight from mode 6.

```asm
; Source    M   X   Instruction       Interpretation
01:C60A   8   8   LDA #$02
01:C60C   8   8   STA $01           ; Set mode 2 and clear scan inhibition.
01:C60E   8   8   STZ $30           ; Fall through without recomputing velocity or the callback selector.
```

### 01:C610

Apply the leftward bound before acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:C610   8   8   REP #$20
01:C612  16   8   BIT $10           ; Wide BIT at +$10 takes V from attribute bit 6 at +$11.
01:C614  16   8   BVS $01:C61F      ; A set bit chooses the positive bound.
01:C616  16   8   LDA #$F800
01:C619  16   8   CMP $1A           ; Compare -2048 with stored VX. Leave values above the lower bound alone.
01:C61B  16   8   BMI $01:C628
01:C61D  16   8   BRA $01:C626      ; Otherwise write the lower bound through $C626.
```

### 01:C61F

Limit positive speed, move, submit and run the chosen trail callback.

```asm
; Source    M   X   Instruction       Interpretation
01:C61F  16   8   LDA #$0800
01:C622  16   8   CMP $1A           ; Compare +2048 with VX.
01:C624  16   8   BPL $01:C628
01:C626  16   8   STA $1A           ; Store the bound only on the clamping paths.
01:C628  16   8   SEP #$20
01:C62A   8   8   JSL $02D7C2       ; $02:D7C2 subtracts signed acceleration before movement. Stored speed can therefore exceed the bound by one acceleration step.
01:C62E   8   8   JSL $04B94A       ; Tick the sequence after integrating.
01:C632   8   8   LDA $0B
01:C634   8   8   CMP #$02
01:C636   8   8   BPL $01:C63C      ; Subtypes 0 and 1 refresh before submission.
01:C638   8   8   JSL $04BCA2
01:C63C   8   8   JSL $02D636       ; $02:D636 updates +$0E using camera bounds before the callback.
01:C640   8   8   LDX $02
01:C642   8   8   JSR ($C652,X)     ; Offset 0 tries the periodic trail. Offset 2 records position.
```

### 01:C645

Decide retirement after the callback.

```asm
; Source    M   X   Instruction       Interpretation
01:C645   8   8   LDA $0E           ; M8 throughout. X may still be wide after a center attempt. No further index operation occurs here.
01:C647   8   8   BNE $01:C651      ; The new +$0E decides whether to keep flying, even after a trail operation.
01:C649   8   8   LDA #$0A
01:C64B   8   8   STA $01           ; Zero selects mode $0A.
01:C64D   8   8   STZ $02           ; Reset +$02 for the release table and inhibit scans with $0A.
01:C64F   8   8   STA $30
01:C651   8   8   RTS
```

### 01:C656

Limit center emissions by the global clock.

```asm
; Source    M   X   Instruction       Interpretation
01:C656   8   8   LDA $09CB
01:C659   8   8   AND #$03
01:C65B   8   8   BNE $01:C662      ; Try only when the low two clock bits vanish.
01:C65D   8   8   JSR $C6CD         ; The attempt can return with X16 even on failure.
```

### 01:C660

Consume the trail ordinal.

```asm
; Source    M   X   Instruction       Interpretation
01:C660   8  16   INC $37           ; Increment after every eligible attempt, even when no helper was created.
01:C662   8  16   RTS               ; Skipped clock phases arrive with X8.
```

### 01:C663

Record a ray position.

```asm
; Source    M   X   Instruction       Interpretation
01:C663   8   8   JMP $A34B         ; Tail jump to the shared two-word circular writer.
```

### 01:C666

Select the common impact step for modes 4 and 8.

```asm
; Source    M   X   Instruction       Interpretation
01:C666   8   8   LDX $02
01:C668   8   8   JMP ($C66B,X)     ; Here +$02 is an impact substep. The mode writer must prepare it for first entry.
```

### 01:C66F

Anchor an impact.

```asm
; Source    M   X   Instruction       Interpretation
01:C66F   8   8   REP #$30
01:C671  16  16   LDA $33
01:C673  16  16   STA $05           ; Replace integer X and Y with the collision coordinates at +$33 and +$35.
01:C675  16  16   LDA $35
01:C677  16  16   STA $08
01:C679  16  16   SEP #$30
01:C67B   8   8   INC $30           ; Increment inhibition and select substep 2.
01:C67D   8   8   LDA #$02
01:C67F   8   8   STA $02
01:C681   8   8   JSL $02D636       ; Submit before applying the impact sequence.
01:C685   8   8   JSR $C743         ; Switch to the separate class-indexed impact row.
01:C688   8   8   BRA $01:C6A0      ; Join the invalid-history path without a flight update.
```

### 01:C68A

Advance an impact and mark invalid history.

```asm
; Source    M   X   Instruction       Interpretation
01:C68A   8   8   LDA $0F
01:C68C   8   8   BPL $01:C694      ; Test sequence bit 7 before ticking.
01:C68E   8   8   LDA #$0A
01:C690   8   8   STA $01           ; On end, choose mode $0A and clear the substep.
01:C692   8   8   STZ $02
01:C694   8   8   JSL $02D636       ; Still submit, tick and refresh on this transition.
01:C698   8   8   JSL $04B94A
01:C69C   8   8   JSL $04BCA2
01:C6A0   8   8   LDA $0B
01:C6A2   8   8   BEQ $01:C6A7      ; Center subtype zero bypasses history.
01:C6A4   8   8   JSR $A369         ; Append the invalid coordinate pair for each ray.
01:C6A7   8   8   RTS
```

### 01:C6A8

Dispatch the release delay.

```asm
; Source    M   X   Instruction       Interpretation
01:C6A8   8   8   LDX $02
01:C6AA   8   8   JMP ($C6AD,X)     ; The first dispatch loads a count. Only later calls decrement.
```

### 01:C6B1

Arm the delay.

```asm
; Source    M   X   Instruction       Interpretation
01:C6B1   8   8   LDA #$0A
01:C6B3   8   8   STA $37           ; Replace the center effect ordinal or unused ray byte with 10.
01:C6B5   8   8   INC $02
01:C6B7   8   8   INC $02           ; Advance to step 2 and return without decrementing.
01:C6B9   8   8   RTS
```

### 01:C6BA

Drain the ray trail and retire.

```asm
; Source    M   X   Instruction       Interpretation
01:C6BA   8   8   LDA $0B
01:C6BC   8   8   BEQ $01:C6C1
01:C6BE   8   8   JSR $A369         ; Append a sentinel on every nonzero subtype countdown call, including the final one.
01:C6C1   8   8   DEC $37           ; Decrement after invalidation.
01:C6C3   8   8   BNE $01:C6CC
01:C6C5   8   8   DEC $0A55         ; At zero balance the initialization count.
01:C6C8   8   8   JSL $02D933       ; $02:D933 clears words +$00, +$02, +$0E and +$2C.
01:C6CC   8   8   RTS
```

### 01:C6CD

Try one center trail particle.

```asm
; Source    M   X   Instruction       Interpretation
01:C6CD   8   8   REP #$30
01:C6CF  16  16   SEP #$20
01:C6D1   8  16   LDA $0A82
01:C6D4   8  16   CMP #$10
01:C6D6   8  16   BPL $01:C70A      ; Check the sign of $0A82 minus 16. In the expected count range skip creation at 16 or more.
01:C6D8   8  16   JSL $02D859       ; Use the separate 40-record type 1 pool. M8/X16 on both outcomes.
01:C6DC   8  16   BNE $01:C70A      ; A full pool leaves the slot untouched.
01:C6DE   8  16   INC $0000,X
01:C6E1   8  16   LDA #$34
01:C6E3   8  16   STA $000A,X       ; The trail particle ID is $34.
01:C6E6   8  16   LDA $11
01:C6E8   8  16   STA $0011,X
01:C6EB   8  16   LDA $37
01:C6ED   8  16   STA $000B,X       ; Pass the current ordinal before the caller increments it.
01:C6F0   8  16   LDA $18
01:C6F2   8  16   STA $0018,X
01:C6F5   8  16   LDA #$02
01:C6F7   8  16   STA $0010,X       ; Set helper +$10 to 2.
01:C6FA   8  16   REP #$20
01:C6FC  16  16   TDC
01:C6FD  16  16   STA $000C,X       ; Supply the firing record address and copies of the integer coordinates.
01:C700  16  16   LDA $05
01:C702  16  16   STA $0005,X
01:C705  16  16   LDA $08
01:C707  16  16   STA $0008,X
01:C70A  16  16   SEP #$20          ; Restore M8 only. X remains wide on all exits.
01:C70C   8  16   RTS
```

### 01:C70D

Try two history readers for a ray.

```asm
; Source    M   X   Instruction       Interpretation
01:C70D   8   8   REP #$10
01:C70F   8  16   LDY #$0001        ; Start at 1 and count down to 0.
01:C712   8  16   JSL $02D859
01:C716   8  16   BNE $01:C740      ; On allocation failure stop immediately and retain prior successes.
01:C718   8  16   LDA #$0F
01:C71A   8  16   STA $000A,X       ; Type 1 ID $0F has a distinct dispatch from weapon ID $0F.
01:C71D   8  16   INC $0000,X
01:C720   8  16   LDA $11
01:C722   8  16   STA $0011,X
01:C725   8  16   LDA $18
01:C727   8  16   STA $0018,X
01:C72A   8  16   TYA
01:C72B   8  16   ORA #$10          ; OR $10 into the index, producing reader parameters $11 then $10.
01:C72D   8  16   STA $000B,X
01:C730   8  16   REP #$20
01:C732  16  16   TDC
01:C733  16  16   STA $000C,X       ; Supply the ray direct page and the separate ring base.
01:C736  16  16   LDA $39
01:C738  16  16   STA $001A,X
01:C73B  16  16   SEP #$20
01:C73D   8  16   DEY
01:C73E   8  16   BPL $01:C712      ; The loop runs at most twice.
01:C740   8  16   SEP #$10          ; Restore byte indexes.
01:C742   8   8   RTS
```

### 01:C743

Select impact metadata by ID class.

```asm
; Source    M   X   Instruction       Interpretation
01:C743   8   8   LDA $38
01:C745   8   8   ASL A
01:C746   8   8   ASL A             ; Use four bytes per class starting at $06:BBD2.
01:C747   8   8   TAY
01:C748   8   8   LDA $BBD2,Y
01:C74B   8   8   STA $16           ; Class 0 selects $9E and class 1 selects $3A.
01:C74D   8   8   LDA $BBD4,Y
01:C750   8   8   STA $31
01:C752   8   8   LDA $BBD5,Y
01:C755   8   8   STA $32           ; The transfer base occupies bytes 2 and 3.
01:C757   8   8   LDA $BBD3,Y
01:C75A   8   8   JSL $04B967       ; Select sequence 3 or 5 and refresh.
01:C75E   8   8   JSL $04BCA2
01:C762   8   8   RTS
```

### 01:A3B7

Initialize the whole ray buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:A3B7  16   8   REP #$30
01:A3B9  16  16   PEA $067F         ; Put $7F in DB and save $06 for restoration.
01:A3BC  16  16   PLB
01:A3BD  16  16   LDY #$007E        ; Write backward from byte offset $7E in two-byte steps.
01:A3C0  16  16   LDA #$7F00
01:A3C3  16  16   STA ($39),Y       ; The fill value $7F00 differs from the invalidation value $FFFF.
01:A3C5  16  16   DEY
01:A3C6  16  16   DEY
01:A3C7  16  16   BPL $01:A3C3
01:A3C9  16  16   PLB               ; Return DB to $06 and both widths to byte.
01:A3CA  16  16   SEP #$30
01:A3CC   8   8   RTS
```

### 01:A34B

Record one pair of integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:A34B   8   8   REP #$20
01:A34D  16   8   PEA $067F
01:A350  16   8   PLB               ; Use the history bank only during the indirect writes.
01:A351  16   8   LDY $3D           ; Y is a byte offset into the buffer.
01:A353  16   8   LDA $05
01:A355  16   8   STA ($39),Y       ; Store X then Y two bytes later.
01:A357  16   8   INY
01:A358  16   8   INY
01:A359  16   8   LDA $08
01:A35B  16   8   STA ($39),Y
01:A35D  16   8   PLB               ; Return DB to $06.
01:A35E  16   8   SEP #$20
01:A360   8   8   TYA
01:A361   8   8   CLC
01:A362   8   8   ADC #$02
01:A364   8   8   AND #$7F          ; Advance the original offset by four modulo 128. The buffer holds 32 points.
01:A366   8   8   STA $3D
01:A368   8   8   RTS
```

### 01:A369

Mark one ray history entry invalid.

```asm
; Source    M   X   Instruction       Interpretation
01:A369   8   8   REP #$20
01:A36B  16   8   PEA $067F
01:A36E  16   8   PLB
01:A36F  16   8   LDY $3D
01:A371  16   8   LDA #$FFFF        ; Both coordinate words become $FFFF.
01:A374  16   8   STA ($39),Y
01:A376  16   8   INY
01:A377  16   8   INY
01:A378  16   8   STA ($39),Y
01:A37A  16   8   PLB               ; Restore data bank $06.
01:A37B  16   8   SEP #$20
01:A37D   8   8   TYA
01:A37E   8   8   CLC
01:A37F   8   8   ADC #$02
01:A381   8   8   AND #$7F          ; Advance with the same $7F byte mask used by the ordinary writer.
01:A383   8   8   STA $3D
01:A385   8   8   RTS
```

### 01:8CA4

Choose the sign from the facing bit.

```asm
; Source    M   X   Instruction       Interpretation
01:8CA4   8   8   PHP               ; Accept M8 for an acceleration byte or M16 for VX. Preserve processor flags.
01:8CA5   8   8   REP #$20
01:8CA7  16   8   BIT $10           ; Wide BIT sees bit 6 of +$11 as V.
01:8CA9  16   8   BVC $01:8CB1      ; A clear bit keeps the input unchanged.
01:8CAB  16   8   EOR #$FFFF        ; A set bit takes the 16-bit negative. Byte callers retain only its low byte.
01:8CAE  16   8   INC A
01:8CAF  16   8   PLP               ; Restore original width before returning.
```

### 01:8CB0

Return the negated input.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB0   8   8   RTL               ; Both caller widths are possible following PLP.
```

### 01:8CB1

Restore flags on the unchanged-input path.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB1  16   8   PLP               ; Restore the saved processor status.
```

### 01:8CB2

Return the unchanged input.

```asm
; Source    M   X   Instruction       Interpretation
01:8CB2   8   8   RTL               ; Both caller widths are possible.
```

### 80:DB9F

Walk the normal weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8
80:DBA4  16   8   TCD               ; Select a slot by changing D.
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Call the snapshot and dispatch routine on any occupied record.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A nonzero $1F25 switches to the alternate loop for subsequent records.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Step by $40 from $10D8 through $12D8.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Walk the alternate weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC
80:DBCD   8   8   BPL $80:DBD4      ; A positive occupied record takes the existing-submission branch.
80:DBCF   8   8   JSR $DBF9         ; Negative records execute the controller without the snapshot.
80:DBD2   8   8   BRA $80:DBDC
```

### 80:DBD4

Resubmit without advancing active modes.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Skip unmarked positive records.
80:DBD8   8   8   JSL $02D636       ; Recheck camera bounds without motion or timers.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Clearing $1F25 rejoins the normal loop.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 01:C42F

Scan the nine weapon records for the first active full shot.

```asm
; Source    M   X   Instruction       Interpretation
01:C42F   8   8   REP #$30
01:C431  16  16   LDX #$10D8
01:C434  16  16   LDA $0000,X
01:C437  16  16   AND #$00FF
01:C43A  16  16   BEQ $01:C447      ; Skip inactive records.
01:C43C  16  16   LDA $000A,X
01:C43F  16  16   AND #$00FF
01:C442  16  16   CMP #$0003        ; Select ID $03, masking its neighboring parameter.
01:C445  16  16   BEQ $01:C454      ; Once a matching ID is found, later records are ignored even if eligibility fails.
01:C447  16  16   TXA
01:C448  16  16   CLC
01:C449  16  16   ADC #$0040        ; Use the same $40 stride and $1318 exclusive limit as the dispatcher.
01:C44C  16  16   CMP #$1318
01:C44F  16  16   BPL $01:C499
01:C451  16  16   TAX
01:C452  16  16   BRA $01:C434
```

### 01:C454

Check mode, substep and overlap before fusion.

```asm
; Source    M   X   Instruction       Interpretation
01:C454  16  16   SEP #$20
01:C456   8  16   LDA $0001,X
01:C459   8  16   CMP #$02
01:C45B   8  16   BEQ $01:C461      ; Admit full shot mode 2 or 6.
01:C45D   8  16   CMP #$06
01:C45F   8  16   BNE $01:C499
01:C461   8  16   LDA $0002,X
01:C464   8  16   CMP #$02
01:C466   8  16   BNE $01:C499      ; Require substep 2.
01:C468   8  16   JSL $04CC5C
01:C46C   8  16   BCC $01:C499      ; Clear carry rejects the overlap and ends this scan.
01:C46E   8  16   REP #$20
01:C470  16  16   LDA $0005,X
01:C473  16  16   STA $05           ; Copy the candidate integer position to the firing core.
01:C475  16  16   LDA $0008,X
01:C478  16  16   STA $08
01:C47A  16  16   BIT $0010,X       ; Test the candidate facing in the high byte of the word.
01:C47D  16  16   BVC $01:C48B
01:C47F  16  16   LDA $1E5D
01:C482  16  16   SEC
01:C483  16  16   SBC #$0080
01:C486  16  16   STA $0005,X       ; With bit 6 set, move that candidate to camera left minus 128. It is still occupied here.
01:C489  16  16   BRA $01:C495
```

### 01:C48B

Move the opposite-facing full shot out of view.

```asm
; Source    M   X   Instruction       Interpretation
01:C48B  16  16   LDA $1E5D
01:C48E  16  16   CLC
01:C48F  16  16   ADC #$0180
01:C492  16  16   STA $0005,X       ; With bit 6 clear set X to camera left plus 384.
01:C495  16  16   SEP #$30
01:C497   8   8   SEC               ; Both paths set carry to signal fusion.
01:C498   8   8   RTS
```

### 01:C499

Reject the fusion attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:C499  16  16   SEP #$30
01:C49B   8   8   CLC               ; Clear carry for a failed test or exhausted scan. Both widths return to byte.
01:C49C   8   8   RTS
```

### 01:C49D

Attempt as many as five new weapon records.

```asm
; Source    M   X   Instruction       Interpretation
01:C49D   8   8   SEP #$20
01:C49F   8   8   REP #$10
01:C4A1   8  16   LDY #$0004        ; Walk Y from 4 to 0.
01:C4A4   8  16   JSL $02D8C4       ; Reserve a slot through $02:D8C4. The allocator searches for a zero first word and sets Z on success.
01:C4A8   8  16   BNE $01:C4CD      ; The first failure terminates the loop without rolling back completed writes.
01:C4AA   8  16   INC $0000,X
01:C4AD   8  16   LDA $BB32,Y       ; At $06:BB32 the ascending row is $1F followed by four $20 entries. Descending order leaves the center last.
01:C4B0   8  16   STA $000A,X
01:C4B3   8  16   TYA
01:C4B4   8  16   STA $000B,X       ; Store Y as the subtype.
01:C4B7   8  16   LDA $11
01:C4B9   8  16   STA $0011,X       ; Copy attributes and then integer coordinates. No fractional or mode writes here.
01:C4BC   8  16   REP #$20
01:C4BE  16  16   LDA $05
01:C4C0  16  16   STA $0005,X
01:C4C3  16  16   LDA $08
01:C4C5  16  16   STA $0008,X
01:C4C8  16  16   SEP #$20
01:C4CA   8  16   DEY
01:C4CB   8  16   BPL $01:C4A4      ; Repeat if the decremented index is nonnegative, then return X8.
01:C4CD   8  16   SEP #$10
01:C4CF   8   8   RTS
```

### 01:C18F

Start fusion only from the parent core.

```asm
; Source    M   X   Instruction       Interpretation
01:C18F   8   8   LDA $02
01:C191   8   8   BNE $01:C1FB      ; A nonzero core action skips to the emission gate.
01:C193   8   8   JSR $C42F         ; Test for an overlapping flying full shot.
01:C196   8   8   BCC $01:C1BC      ; On failure resume ordinary core behavior.
01:C198   8   8   INC $02           ; Success changes core action and submission class, then increments its inhibition byte.
01:C19A   8   8   LDA #$02
01:C19C   8   8   STA $12
01:C19E   8   8   STZ $18
01:C1A0   8   8   INC $30
01:C1A2   8   8   LDA #$54
01:C1A4   8   8   STA $16           ; Select core assembly $54 and transfer base $DD2D.
01:C1A6   8   8   LDA #$2D
01:C1A8   8   8   STA $31
01:C1AA   8   8   LDA #$DD
01:C1AC   8   8   STA $32
01:C1AE   8   8   LDA #$00
01:C1B0   8   8   JSL $04B967       ; Start sequence zero, refresh and submit. No child has been allocated yet.
01:C1B4   8   8   JSL $04BCA2
01:C1B8   8   8   JML $02D636
```

### 01:C1FB

Check the animation before emission.

```asm
; Source    M   X   Instruction       Interpretation
01:C1FB   8   8   LDA $0E
01:C1FD   8   8   BEQ $01:C203      ; A zero submission byte aborts the sequence.
01:C1FF   8   8   LDA $0F
01:C201   8   8   BPL $01:C209      ; A negative animation flag also aborts.
01:C203   8   8   LDA #$0A
01:C205   8   8   STA $01           ; Select parent removal mode and skip the emission test.
01:C207   8   8   BRA $01:C218
```

### 01:C209

Consume the single burst opportunity.

```asm
; Source    M   X   Instruction       Interpretation
01:C209   8   8   BEQ $01:C214      ; The previous load was +$0F. Zero ticks the sequence without firing.
01:C20B   8   8   LDA $03
01:C20D   8   8   BNE $01:C214      ; The core latch prevents repeats.
01:C20F   8   8   INC $03           ; Consume the latch before testing for free slots. Even complete exhaustion gives no retry.
01:C211   8   8   JSR $C49D         ; Start the descending loop.
01:C214   8   8   JSL $04B94A       ; Tick only after the gate. The first positive flag is observed on a later dispatch.
01:C218   8   8   JML $02D636
```

### 80:DB17

Resolve type 1 readers and center effects.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; These helpers have their own 32-byte records and table, separate from the nine player weapons.
```

### 80:F5FA

Resolve ray history readers.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FA   8   8   JSL $018578       ; Type 1 ID $0F reaches the history reader.
80:F5FE   8   8   RTS
```

### 80:F6A9

Resolve the center effect.

```asm
; Source    M   X   Instruction       Interpretation
80:F6A9   8   8   JSL $0187B8       ; Type 1 ID $34 reaches the marker controller.
80:F6AD   8   8   RTS
```

### 01:8578

Initialize the type 1 history reader.

```asm
; Source    M   X   Instruction       Interpretation
01:8578   8   8   LDX $01
01:857A   8   8   BNE $01:85B9      ; A nonzero mode goes directly to the read path.
01:857C   8   8   LDA #$88
01:857E   8   8   STA $00           ; Set occupancy $88 and advance mode.
01:8580   8   8   INC $01
01:8582   8   8   INC $0A82         ; Increment the shared helper count.
01:8585   8   8   LDA #$FF
01:8587   8   8   STA $10
01:8589   8   8   LDA #$02
01:858B   8   8   STA $12
01:858D   8   8   LDA $0B
01:858F   8   8   AND #$F0
01:8591   8   8   BNE $01:85A4      ; The cross-shot parameters $10 and $11 take the high-nibble branch.
01:8593   8   8   STZ $18
01:8595   8   8   LDA #$0D
01:8597   8   8   STA $16
01:8599   8   8   LDA #$04
01:859B   8   8   CLC
01:859C   8   8   ADC $0B
01:859E   8   8   JSL $04B967
01:85A2   8   8   BRA $01:85B7      ; Other callers use an alternate setup and rejoin at the width change.
```

### 01:85A4

Configure the two ray reader variants.

```asm
; Source    M   X   Instruction       Interpretation
01:85A4   8   8   LDA #$3A
01:85A6   8   8   STA $16           ; Select assembly $3A.
01:85A8   8   8   LDA $0B
01:85AA   8   8   AND #$0F
01:85AC   8   8   CLC
01:85AD   8   8   ADC #$03          ; Choose sequence 3 or 4 from the low nibble.
01:85AF   8   8   JSL $04B967
01:85B3   8   8   LDA #$F0
01:85B5   8   8   TRB $0B           ; Clear the high nibble for subsequent reads.
01:85B7   8   8   REP #$20          ; Both initialization paths widen A.
```

### 01:85B9

Sample the linked history and test for retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:85B9   8   8   REP #$30          ; Fresh and established readers both normalize widths.
01:85BB  16  16   LDA $0B
01:85BD  16  16   AND #$00FF
01:85C0  16  16   ASL A
01:85C1  16  16   TAY
01:85C2  16  16   LDX $0C           ; Load the owner pointer. There is no occupancy or ID comparison here.
01:85C4  16  16   LDA $003D,X       ; Take only the low byte of the owner cursor.
01:85C7  16  16   AND #$00FF
01:85CA  16  16   CLC
01:85CB  16  16   ADC $B7DA,Y       ; Add a two-byte table displacement indexed by the reader variant.
01:85CE  16  16   AND #$007F        ; Mask to the current 128-byte buffer.
01:85D1  16  16   TAY
01:85D2  16  16   PEA $067F
01:85D5  16  16   PLB
01:85D6  16  16   LDA ($1A),Y       ; Use DB $7F to read X from the stored buffer base.
01:85D8  16  16   CMP #$FFFF
01:85DB  16  16   BNE $01:85E9      ; Only $FFFF retires this reader. The initial $7F00 is a different value.
01:85DD  16  16   PLB
01:85DE  16  16   SEP #$20
01:85E0   8  16   DEC $0A82         ; Balance the shared count and free the helper.
01:85E3   8  16   LDA #$FF
01:85E5   8  16   JML $02D928
```

### 01:85E9

Accept an ordinary history entry.

```asm
; Source    M   X   Instruction       Interpretation
01:85E9  16  16   STA $05           ; Copy the X word just tested.
01:85EB  16  16   INY
01:85EC  16  16   INY
01:85ED  16  16   LDA ($1A),Y       ; Read the adjacent Y word.
01:85EF  16  16   STA $08
01:85F1  16  16   PLB               ; Restore DB $06, tick and submit without changing the owner cursor.
01:85F2  16  16   SEP #$30
01:85F4   8   8   JSL $04B94A
01:85F8   8   8   JML $02D636
```

### 01:87B8

Initialize a center trail marker.

```asm
; Source    M   X   Instruction       Interpretation
01:87B8   8   8   LDX $01
01:87BA   8   8   BNE $01:8821      ; Subsequent dispatches bypass setup.
01:87BC   8   8   LDA #$88
01:87BE   8   8   STA $00
01:87C0   8   8   INC $01
01:87C2   8   8   INC $0A82         ; Account for this helper in the same counter as ray readers.
01:87C5   8   8   LDA #$02
01:87C7   8   8   STA $12
01:87C9   8   8   LDA #$9E
01:87CB   8   8   STA $16
01:87CD   8   8   LDA #$04
01:87CF   8   8   JSL $04B967
01:87D3   8   8   LDA #$D8
01:87D5   8   8   JSL $018CA4       ; Apply the inherited facing to the $D8 horizontal acceleration byte.
01:87D9   8   8   STA $1F
01:87DB   8   8   STZ $1E
01:87DD   8   8   JSL $04BE35       ; Advance the generator once. Its temporary is not used to choose the offset in this path.
01:87E1   8   8   STA $0000
01:87E4   8   8   STZ $0001
01:87E7   8   8   REP #$30
01:87E9  16  16   LDA $10
01:87EB  16  16   AND #$00FF
01:87EE  16  16   TAX
01:87EF  16  16   LDA $B7F7,X       ; The center passes index 2 and reads zero initial horizontal speed at $06:B7F9.
01:87F2  16  16   JSL $018CA4
01:87F6  16  16   STA $1A
01:87F8  16  16   STZ $1C
01:87FA  16  16   LDA #$0010
01:87FD  16  16   JSL $018CA4
01:8801  16  16   CLC
01:8802  16  16   ADC $05
01:8804  16  16   STA $05           ; The signed starting X offset is 16 pixels in magnitude.
01:8806  16  16   LDA $0B
01:8808  16  16   AND #$000F        ; Use only the low four ordinal bits for Y offset lookup.
01:880B  16  16   TAX
01:880C  16  16   LDA $B7E7,X
01:880F  16  16   AND #$00FF
01:8812  16  16   BIT #$0080
01:8815  16  16   BEQ $01:881A
01:8817  16  16   ORA #$FF00        ; Extend a negative byte before adding it to integer Y.
01:881A  16  16   CLC
01:881B  16  16   ADC $08
01:881D  16  16   STA $08
01:881F  16  16   SEP #$30          ; Start the lifetime check on the initialization call.
```

### 01:8821

Retire on a negative sequence flag.

```asm
; Source    M   X   Instruction       Interpretation
01:8821   8   8   LDA $0F
01:8823   8   8   BPL $01:882E      ; Otherwise check the parent position.
01:8825   8   8   SEP #$20          ; Parent comparisons also branch here with wider registers.
01:8827   8   8   DEC $0A82         ; Decrement the helper count before slot release.
01:882A   8   8   JML $02D928
```

### 01:882E

Check the first facing direction.

```asm
; Source    M   X   Instruction       Interpretation
01:882E   8   8   REP #$30
01:8830  16  16   LDX $0C
01:8832  16  16   LDA $0005,X       ; Read parent integer X through the saved direct page.
01:8835  16  16   BIT $10
01:8837  16  16   BVS $01:883F      ; BIT sees the high byte attribute bit 6.
01:8839  16  16   CMP $05
01:883B  16  16   BPL $01:8825      ; When clear, a nonnegative parent minus marker X retires the marker.
01:883D  16  16   BRA $01:8843
```

### 01:883F

Check the opposite direction and then move.

```asm
; Source    M   X   Instruction       Interpretation
01:883F  16  16   CMP $05
01:8841  16  16   BMI $01:8825      ; When set, a negative difference retires the marker. Equality is asymmetric across directions.
01:8843  16  16   SEP #$30
01:8845   8   8   JSL $02D7C2       ; Surviving markers use signed acceleration, tick and submit.
01:8849   8   8   JSL $04B94A
01:884D   8   8   JML $02D636
```

### 80:F885

Identify the emitting player weapon.

```asm
; Source    M   X   Instruction       Interpretation
80:F885   8   8   JSL $01C0E8       ; ID $1D is the arm-orb controller.
80:F889   8   8   RTS
```

### 01:C0E8

Choose the arm core or another orb.

```asm
; Source    M   X   Instruction       Interpretation
01:C0E8   8   8   LDA $0B
01:C0EA   8   8   BEQ $01:C0EF      ; Parameter zero takes the core path.
01:C0EC   8   8   JMP $C252         ; Other parameters jump to the separate orb controller.
```

### 01:C0EF

Dispatch the core mode.

```asm
; Source    M   X   Instruction       Interpretation
01:C0EF   8   8   LDX $01
01:C0F1   8   8   JMP ($C0F4,X)     ; Active mode 2 can start fusion.
```

### 01:C1BC

Handle a failed overlap scan.

```asm
; Source    M   X   Instruction       Interpretation
01:C1BC   8   8   LDA $0E
01:C1BE   8   8   BNE $01:C1C5      ; If still submitted continue ordinary motion.
01:C1C0   8   8   LDA #$0A
01:C1C2   8   8   STA $01           ; Otherwise mark the core for removal.
01:C1C4   8   8   RTL
```

### 01:C1C5

Advance the unfused core on one facing branch.

```asm
; Source    M   X   Instruction       Interpretation
01:C1C5   8   8   LDA $38
01:C1C7   8   8   BEQ $01:C1D1
01:C1C9   8   8   DEC $38           ; A nonzero counter delays acceleration.
01:C1CB   8   8   BNE $01:C1D1
01:C1CD   8   8   LDA #$40
01:C1CF   8   8   STA $1F           ; On expiry set +$1F to $40.
01:C1D1   8   8   BIT $11
01:C1D3   8   8   BVS $01:C1E6      ; Choose the directional mover by attribute bit 6.
01:C1D5   8   8   JSL $02D6F8
01:C1D9   8   8   REP #$20
01:C1DB  16   8   LDA #$FB00
01:C1DE  16   8   CMP $1A
01:C1E0  16   8   BMI $01:C1F5
01:C1E2  16   8   STA $1A           ; Store a lower speed bound of -5 pixels per update after movement.
01:C1E4  16   8   BRA $01:C1F5
```

### 01:C1E6

Advance on the opposite facing branch.

```asm
; Source    M   X   Instruction       Interpretation
01:C1E6   8   8   JSL $02D719       ; Use the alternate mover.
01:C1EA   8   8   REP #$20
01:C1EC  16   8   LDA #$0500
01:C1EF  16   8   CMP $1A
01:C1F1  16   8   BPL $01:C1F5
01:C1F3  16   8   STA $1A           ; Apply the upper bound of 5 after movement.
01:C1F5  16   8   SEP #$20          ; Both paths restore byte width before submission.
01:C1F7   8   8   JML $02D636
```

### 04:CF44

Identify a shared surviving-hit writer.

```asm
; Source    M   X   Instruction       Interpretation
04:CF44   8  16   STA $27           ; Retain positive HP on the receiver.
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; The weapon at X gets mode 8.
04:CF51   8  16   STZ $0002,X       ; Reset both substep bytes.
04:CF54   8  16   STZ $0003,X
04:CF57   8  16   INC $0030,X       ; Inhibit additional scans.
```

### 04:CF5C

Identify a lethal-hit return.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Clear receiver HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon mode 6, preserving its flight callback byte.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004
04:CF68   8  16   BRA $04:CF9F      ; Continue through shared receiver feedback.
```

### 04:CFEC

Identify a reflected weapon.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000         ; Reload the weapon slot pointer.
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Select mode 4 and reset the impact step.
04:CFF4   8  16   STZ $0002,X
04:CFF7   8  16   LDA $000A,X
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; The ID $12 exception does not apply to either cross-shot ID.
04:CFFE   8  16   INC $0030,X       ; Increase the inhibition byte.
04:D001   8  16   LDA #$2A
04:D003   8  16   JSL $018000
04:D007   8  16   STZ $0004         ; Return zero damage with a separate flag.
04:D00A   8  16   INC $0005
04:D00D   8  16   RTS
```

### 04:CFCF

Locate the weapon impact coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Copy two word results from the preceding $04:D781 position service into the weapon at X.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; The second word is Y.
```

### 02:D7C2

Apply signed acceleration before movement.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E           ; Extract the vertical increment.
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3
02:D7D0  16   8   ORA #$FF00        ; Sign-extend negative acceleration bytes.
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; The subtract and negate sequence stores old VY minus this increment.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9
02:D7E6  16   8   ORA #$FF00        ; Repeat with signed horizontal acceleration.
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store old VX minus the horizontal increment.
02:D7F1  16   8   BRA $02:D78F      ; $02:D78F adds VX to X, subtracts VY from Y and restores the saved flags.
```

## Sources

- `tools/parity/extract_x3_buster.py`
- `docs/parity/x3-basic-buster-source.json`
- `docs/parity/x3-tornado-fang/README.md`
- `XSharp/Engine/Players/X3CrossShotControl.cs`
- `XSharp/Engine/Entities/Weapons/X3CrossShotWeapon.cs`
- `XSharp.Tests/X3BusterSlotTests.cs`
- `XSharp.Tests/X3BusterTrailTests.cs`
- `XSharp/Engine/Players/X3BusterTrailControl.cs`
- `docs/enemies/native/x3-weapon-scan.md`

## Open questions

- Static review only. No emulator trace, live input replay, rendering comparison or pool exhaustion experiment. Full player charge admission, damage routing, receiver-specific reactions and simultaneous weapon pass order remain outside this scope.
- The emission loop writes ID, parameter, attributes and integer position. It relies on reusable record state for the remaining fields. Step counts refer to controller dispatches. Slot order, alternate passes and camera gates can change the corresponding frame count.
- XSharp comparison. X3CrossShotControl.Step sets TrailRequested before checking bounds, while X3CrossShotWeapon.OnThink emits only if the resulting mode is still 2. The ROM tries a center particle even on a fourth-tick exit. When the pool accepts it, inspect that final attempt, the generator advance and late cleanup. A visible difference is unverified. The managed control and weapon files also do not model the two per-ray WRAM readers shown here.
- Trail memory is keyed by subtype. Whether two bursts can own the same region simultaneously and how every helper retires require a wider lifetime audit. The local code has no bounds guard for subtypes outside the five emitted values.
