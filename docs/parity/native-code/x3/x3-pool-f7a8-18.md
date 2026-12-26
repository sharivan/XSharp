# X3 — Acid Burst impact droplets, allocation and delayed contact

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Weapon directory $F7A8 selector $18 is a child of normal Acid Burst ($07). Both use $40-byte records. The directory has no placement family. A positive splash flag on the parent, an unset latch and zero variant request up to four children. The first failed search ends the batch. The same latch is set even after complete exhaustion, so this site does not retry on the next visit. The search returns the lowest free address, and the dispatcher scans in ascending order. When uninterrupted, a new record above the parent can initialize on that sweep, whereas a reused lower address waits. The slot count increases on each success. The droplet does not inherit the parent reservation mask and its own cleanup bypasses mask release. Three groups of four rows provide offsets and speeds. Horizontal speed reflects with facing, while X offset stays literal. The two independent ten-count clocks start together. The droplet moves before contact testing. Its first ten motion visits bypass the material and terrain calls. Starting on visit eleven, materials $0D and $0E end flight on either parity. Other terrain is tested only on odd global ticks. X3AcidBurstWeapon.Fragment matches the four signed tables after vertical sign conversion. The host uses age <= 10, the same frame parity and the same high-byte clamp after integration. The managed test example starting at 1504 downward subpixels gives 1552 for displacement and 1296 for the next speed. The native signed speed after acceleration is $F9F0. Replacing just its high byte produces $FAF0. The original positive nonzero splash predicate is wider than a test for bit zero in the host. No divergent live flag sequence is established. A separate timing difference is visible at impact. The parent calls $01:965B before the script tick. The droplet goes straight to $01:92B2 and skips this helper. XSharp AdvanceImpact can request up to three vapor records every sixteenth tick even for a droplet in Hit. The native parent helper also attempts three, but continues its loop after a failed reservation while the host breaks on failure. Native draws for rise speed occur only on success.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot, direct page $10D8 + index * $40 | +$00 | 1 | Activity byte written as one on successful allocation. | `80:DBA7`, `01:92F4` |
| Weapon slot, direct page $10D8 + index * $40 | +$00 | 2 | Activity and primary mode, tested together for a vacant slot and cleared together. | `02:D8C9`, `02:D935` |
| Weapon slot, direct page $10D8 + index * $40 | +$01 | 1 | Primary mode. Direct byte offset, active at two and cleanup at ten. | `01:93AC`, `01:93BF`, `01:946A` |
| Weapon slot, direct page $10D8 + index * $40 | +$02 | 1 | Raw phase. The active table has only offsets zero and two. | `01:93F9`, `01:9442`, `01:9444`, `01:9455` |
| Weapon slot, direct page $10D8 + index * $40 | +$04 | 2 | X fraction and low integer byte for fixed-point addition. | `02:D791`, `02:D795` |
| Weapon slot, direct page $10D8 + index * $40 | +$05 | 2 | Integer X written by the parent, later used for the terrain displacement. | `01:9314`, `80:DBF1`, `04:C1E7` |
| Weapon slot, direct page $10D8 + index * $40 | +$06 | 1 | High X byte propagated with signed carry. | `02:D7A0`, `02:D7A2` |
| Weapon slot, direct page $10D8 + index * $40 | +$07 | 2 | Y fraction and low integer byte for fixed-point subtraction. | `02:D7A7`, `02:D7AB` |
| Weapon slot, direct page $10D8 + index * $40 | +$08 | 2 | Integer Y written by the parent and saved on subsequent visits. | `01:931E`, `80:DBF5` |
| Weapon slot, direct page $10D8 + index * $40 | +$09 | 1 | High Y byte propagated with signed borrow. | `02:D7B9`, `02:D7BE` |
| Weapon slot, direct page $10D8 + index * $40 | +$0A | 1 | Local weapon directory selector $18. | `01:92F9`, `80:DBFF` |
| Weapon slot, direct page $10D8 + index * $40 | +$0E | 1 | Submission result. The epilogue compares the full byte with zero. | `80:DBFD`, `01:9464` |
| Weapon slot, direct page $10D8 + index * $40 | +$0F | 1 | Script marker, sign tested after script advancement. | `01:92B6` |
| Weapon slot, direct page $10D8 + index * $40 | +$10 | 2 | Flags pair. In word mode overflow reflects bit six at +$11. | `01:93CB` |
| Weapon slot, direct page $10D8 + index * $40 | +$11 | 1 | Child copy of the parent flags, including facing. | `01:9306`, `04:C1F7` |
| Weapon slot, direct page $10D8 + index * $40 | +$13 | 1 | Auxiliary byte checked for one after a negative marker. | `01:92BA` |
| Weapon slot, direct page $10D8 + index * $40 | +$16 | 1 | Script set five. | `01:93EA` |
| Weapon slot, direct page $10D8 + index * $40 | +$1A | 2 | Signed X speed in subpixels per visit. | `01:9325`, `01:93D5`, `02:D715`, `02:D793` |
| Weapon slot, direct page $10D8 + index * $40 | +$1C | 2 | Signed upward speed integrated before clamping. | `01:932C`, `02:D707`, `02:D7A9` |
| Weapon slot, direct page $10D8 + index * $40 | +$1D | 1 | High byte of Y speed. Low byte is preserved at the cap. | `01:940E`, `01:9412` |
| Weapon slot, direct page $10D8 + index * $40 | +$1E | 2 | Vertical and horizontal acceleration bytes set together to $0030. | `01:93DA`, `02:D6FC` |
| Weapon slot, direct page $10D8 + index * $40 | +$20 | 2 | Collision profile address in the data bank, $B8A3. | `01:93DF`, `04:C0FB`, `04:C1F2` |
| Weapon slot, direct page $10D8 + index * $40 | +$22 | 2 | Cached integer X for displacement. | `80:DBF3`, `04:C1EA` |
| Weapon slot, direct page $10D8 + index * $40 | +$24 | 2 | Cached integer Y. | `80:DBF7` |
| Weapon slot, direct page $10D8 + index * $40 | +$29 | 1 | Signed horizontal material probe offset. | `04:BE6B`, `04:C20C` |
| Weapon slot, direct page $10D8 + index * $40 | +$2A | 1 | Signed vertical material probe offset. | `04:BE7E`, `04:C211` |
| Weapon slot, direct page $10D8 + index * $40 | +$2B | 1 | Nonzero contact ends flight on the terrain branch. | `01:9433` |
| Weapon slot, direct page $10D8 + index * $40 | +$30 | 1 | First ten-count timer, set to one on ordinary droplet impact. | `01:92FE`, `01:9406`, `01:9448` |
| Weapon slot, direct page $10D8 + index * $40 | +$31 | 2 | Group metadata word $DE72. | `01:93E4` |
| Weapon slot, direct page $10D8 + index * $40 | +$39 | 1 | Independent ten-count delay before contact checks. | `01:9301`, `01:9414`, `01:9418` |
| Normal Acid Burst, weapon selector $07 | +$0B | 1 | Nonzero variants consume the latch without attempting to split. | `01:92A4` |
| Normal Acid Burst, weapon selector $07 | +$0F | 1 | A positive nonzero byte permits the split before script advancement. | `01:929E` |
| Normal Acid Burst, weapon selector $07 | +$11 | 1 | Parent flags toggled on a wall before copying. | `01:9242`, `01:9304` |
| Normal Acid Burst, weapon selector $07 | +$2B | 1 | Contact bits prioritize walls over floor. | `01:921D` |
| Normal Acid Burst, weapon selector $07 | +$37 | 1 | Nonnegative on splash entry, negative after the split opportunity. | `01:925B`, `01:929A`, `01:92AD` |
| Normal Acid Burst, weapon selector $07 | +$3A | 2 | Group word temporarily replaced with a byte displacement, restored even on allocation failure. | `01:92DE`, `01:92E4`, `01:930B`, `01:933C` |
| Normal Acid Burst, weapon selector $07 | +$3C | 1 | Parent reservation mask, unused by droplet cleanup. | `01:915B`, `01:92C7` |
| Normal Acid Burst, weapon selector $07 | +$3D | 1 | Attempt counter reused for the four children and the separate three-effect batch. | `01:92DA`, `01:9335`, `01:9669` |
| Low RAM | $09CC | 1 | Global tick, tested with masks one and fifteen. | `01:9428`, `01:9660` |
| Low RAM | $09C2 | 3 | Material mapping base copied by two word reads. The long-indirect lookup uses only three bytes. | `04:BEAD`, `04:BEB2`, `04:BEB7` |
| Low RAM | $0A0D | 1 | Shared weapon counter, incremented per successful child and decremented on release. | `01:92EE`, `01:92CC` |
| Low RAM | $1F64 | 1 | Parent reservation bitmap. | `01:A338`, `01:A347`, `01:92C9` |
| ROM data bank $06, signed little-endian words | $B8AD | 24 | Integer X offsets. Wall rows 0, -6, -10, -12, all other rows zero. | `01:9310` |
| ROM data bank $06, signed little-endian words | $B8C5 | 24 | Integer Y offsets. Wall rows -8, -6, -4, 0, all other rows zero. | `01:931A`, `01:9683` |
| ROM data bank $06, signed little-endian words | $B8DD | 24 | Horizontal speeds. Wall 64, 128, 256, 448. Ceiling 512, 192, -192, -512. Floor 576, 256, -256, -576. | `01:9321` |
| ROM data bank $06, signed little-endian words | $B8F5 | 24 | Upward speeds. Wall 768, 512, 384, 256. Ceiling -64 for all four. Floor 512, 768, 576, 384. | `01:9328` |
| ROM data bank $06, signed little-endian words | $B90D | 24 | Side-effect X offsets. The parent uses only three of four words per group. | `01:967C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7D8` | `6C F8` | `80` | `80:F86C` | `80:DC03` | Weapon selector $18. Table base plus $30. |
| `80:F7B6` | `17 F8` | `80` | `80:F817` | `80:DC03` | Normal Acid Burst selector $07. Table base plus $0E. |
| `01:9148` | `54 91` | `01` | `01:9154` | `01:9145` | Parent mode zero. Reserve the mask bit. |
| `01:914A` | `F1 91` | `01` | `01:91F1` | `01:9145` | Parent mode two. Choose active phase. |
| `01:9152` | `C7 92` | `01` | `01:92C7` | `01:9145` | Parent mode $0A enters before the mask clear. |
| `01:91F6` | `FC 91` | `01` | `01:91FC` | `01:91F3` | Offset $00. Ordinary flight. |
| `01:91F8` | `9A 92` | `01` | `01:929A` | `01:91F3` | Offset $02. Splash and split latch. |
| `01:91FA` | `6A 92` | `01` | `01:926A` | `01:91F3` | Offset $04. Submerged countdown. |
| `01:93B1` | `BD 93` | `01` | `01:93BD` | `01:93AE` | Offset $00. Initialize the droplet. |
| `01:93B3` | `F9 93` | `01` | `01:93F9` | `01:93AE` | Offset $02. Choose active phase. |
| `01:93B5` | `53 94` | `01` | `01:9453` | `01:93AE` | Offset $04. Auxiliary hit entry. |
| `01:93B7` | `53 94` | `01` | `01:9453` | `01:93AE` | Offset $06. Same hit entry. |
| `01:93B9` | `53 94` | `01` | `01:9453` | `01:93AE` | Offset $08. Same hit entry. |
| `01:93BB` | `CC 92` | `01` | `01:92CC` | `01:93AE` | Offset $0A. Cleanup without clearing a mask bit. |
| `01:93FE` | `02 94` | `01` | `01:9402` | `01:93FB` | Offset $00. Delayed-contact motion. |
| `01:9400` | `5D 94` | `01` | `01:945D` | `01:93FB` | Offset $02. Finishing script only. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Process this occupied weapon in place. |
| `80:F86D` | `AC 93 01` | encoded | `01:93AC` | `80:F86C` | Call the droplet handler in bank $01. |
| `80:F818` | `43 91 01` | encoded | `01:9143` | `80:F817` | Call the normal Acid Burst handler in bank $01. |
| `01:9159` | `31 A3` | `01` | `01:A331` | `01:9158` | Allocate the parent mask independently of the child record search. |
| `01:9184` | `16 DF 02` | encoded | `02:DF16` | `01:9183` | Classify launch Y before selecting the ordinary path. |
| `01:91FD` | `F8 D6 02` | encoded | `02:D6F8` | `01:91FC` | Advance the parent. |
| `01:920B` | `4F BE 04` | encoded | `04:BE4F` | `01:920A` | Sample the material. |
| `01:9213` | `40 93` | `01` | `01:9340` | `01:9212` | Snap Y before using the floor branch. This helper returns with word A. |
| `01:921A` | `F7 C0 04` | encoded | `04:C0F7` | `01:9219` | Check ordinary terrain after ruling out the special material. |
| `01:9222` | `4A B9 04` | encoded | `04:B94A` | `01:9221` | Continue the main script on no contact. |
| `01:922A` | `60 94` | `01` | `01:9460` | `01:9229` | Submit this moving parent. |
| `01:9252` | `67 B9 04` | encoded | `04:B967` | `01:9251` | Select the splash script. |
| `01:9268` | `60 94` | `01` | `01:9460` | `01:9267` | Submit after the phase change. |
| `01:92A9` | `D3 92` | `01` | `01:92D3` | `01:92A8` | Attempt up to four children. |
| `01:92B0` | `5B 96` | `01` | `01:965B` | `01:92AF` | The parent visits a separate side-effect helper. |
| `01:92C5` | `60 94` | `01` | `01:9460` | `01:92C4` | Submit before returning. |
| `01:92D0` | `33 D9 02` | encoded | `02:D933` | `01:92CF` | Tail-call the shared weapon record cleanup. |
| `01:92E9` | `C4 D8 02` | encoded | `02:D8C4` | `01:92E8` | Find a free weapon slot. |
| `01:9311` | `AD B8 06` | encoded | `06:B8AD` | `01:9310` | Add the signed X offset literally, even when facing left. |
| `01:931B` | `C5 B8 06` | encoded | `06:B8C5` | `01:931A` | Add the signed Y offset. |
| `01:9322` | `DD B8 06` | encoded | `06:B8DD` | `01:9321` | Load the horizontal launch speed before any reflection. |
| `01:9329` | `F5 B8 06` | encoded | `06:B8F5` | `01:9328` | Load the native vertical speed, positive upward. |
| `01:93EF` | `67 B9 04` | encoded | `04:B967` | `01:93EE` | Select pose four. |
| `01:93F3` | `A2 BC 04` | encoded | `04:BCA2` | `01:93F2` | Finish the ordinary update before submission. |
| `01:93F7` | `60 94` | `01` | `01:9460` | `01:93F6` | Submit and check visibility. |
| `01:9409` | `F8 D6 02` | encoded | `02:D6F8` | `01:9408` | Integrate acceleration and then position before testing the speed cap. |
| `01:941D` | `4F BE 04` | encoded | `04:BE4F` | `01:941C` | Starting on the eleventh flight visit, sample the biased material. |
| `01:9430` | `F7 C0 04` | encoded | `04:C0F7` | `01:942F` | Ask for ordinary contact on odd ticks. |
| `01:9438` | `4A B9 04` | encoded | `04:B94A` | `01:9437` | Advance the script only on the continuing-flight branch here. |
| `01:943C` | `A2 BC 04` | encoded | `04:BCA2` | `01:943B` | Perform the shared update. |
| `01:9440` | `60 94` | `01` | `01:9460` | `01:943F` | Submit the moving record. |
| `01:944D` | `67 B9 04` | encoded | `04:B967` | `01:944C` | Select pose five for droplet impact. |
| `01:9451` | `60 94` | `01` | `01:9460` | `01:9450` | Submit immediately, bypassing the flight script tick this visit. |
| `01:945E` | `B2 92` | `01` | `01:92B2` | `01:945D` | The ordinary phase-two path enters here and skips both group writes and the parent effect helper. |
| `01:9461` | `36 D6 02` | encoded | `02:D636` | `01:9460` | Call the common submission routine. |
| `01:967D` | `0D B9 06` | encoded | `06:B90D` | `01:967C` | Read a signed X offset from a table distinct from the four droplets. |
| `01:9684` | `C5 B8 06` | encoded | `06:B8C5` | `01:9683` | Reuse the signed Y offset table. |
| `01:968B` | `9E 96` | `01` | `01:969E` | `01:968A` | Try one small-effect record. A failure does not exit this outer loop. |
| `01:96A2` | `59 D8 02` | encoded | `02:D859` | `01:96A1` | Look for a free small-effect record. |
| `01:96DB` | `35 BE 04` | encoded | `04:BE35` | `01:96DA` | Draw the vertical-speed increment only after a successful search. |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Call the local probe with the current object selected. |
| `04:BEA6` | `2F BF` | `04` | `04:BF2F` | `04:BEA5` | Map the probe coordinates to an index. |
| `04:BEA9` | `00 28 7E` | encoded | `7E:2800` | `04:BEA8` | Read a word from the WRAM map using the computed index. |
| `01:9343` | `87 B8` | `06` | `06:B887` | `01:9342` | The bias is a single byte at the parent table address plus eight. |
| `01:93DD` | `A3 B8` | `06` | `06:B8A3` | `01:93DC` | Collision profile word in the same data bank as the nearby launch tables. |
| `01:93E2` | `72 DE` | `05` | `05:DE72` | `01:93E1` | Group-five transfer metadata address as documented in the local Acid Burst review. Only the word is set here. |
| `01:92B3` | `4A B9 04` | encoded | `04:B94A` | `01:92B2` | Children that have entered the finishing phase rejoin here, bypassing the parent helper. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Check horizontal displacement first. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Continue with the vertical check. |
| `04:C214` | `4E C2` | `04` | `04:C24E` | `04:C213` | Probe at those coordinates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB9F

Nine-record ordinary weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8        ; Start at $10D8.
80:DBA4  16   8   TCD               ; Change the direct page before each visit.
80:DBA5  16   8   SEP #$30
80:DBA7   8   8   LDA $00           ; Test the low activity byte.
80:DBA9   8   8   BEQ $80:DBAE
80:DBAB   8   8   JSR $DBEF         ; Process this occupied weapon in place.
80:DBAE   8   8   LDA $1F25         ; Read the exit gate after the visit, including skipped records.
80:DBB1   8   8   BNE $80:DBDC
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Add 64 with carry pre-cleared.
80:DBB9  16   8   CMP #$1318        ; The last candidate is $12D8. $1318 is the end address.
80:DBBC  16   8   BCC $80:DBA4
80:DBBE  16   8   SEP #$30          ; Normalize widths before returning.
80:DBC0   8   8   RTS
```

### 80:DBEF

Cache the current location before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Save the X integer.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Save the Y integer.
80:DBF9  16   8   SEP #$20
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 in the previous submission byte.
80:DBFF   8   8   LDA $0A           ; Read the pool-local selector.
80:DC01   8   8   ASL A             ; Double $18 into byte index $30.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Jump to a bridge in program bank $80.
```

### 80:F86C

Weapon $18 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F86C   8   8   JSL $0193AC       ; Call the droplet handler in bank $01.
80:F870   8   8   RTS               ; Return to the weapon scheduler.
```

### 80:F817

Weapon $07 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F817   8   8   JSL $019143       ; Call the normal Acid Burst handler in bank $01.
80:F81B   8   8   RTS               ; Return to the same scheduler.
```

### 01:9143

Normal shot mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:9143   8   8   LDX $01           ; Use raw mode offsets.
01:9145   8   8   JMP ($9148,X)     ; Mode two selects the active parent.
```

### 01:91F1

Normal shot phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:91F1   8   8   LDX $02           ; Select the normal shot phase.
01:91F3   8   8   JMP ($91F6,X)     ; Phase two leads to the one-shot fragment latch.
```

### 01:9219

The collision bits choose a four-row group for the later split.

```asm
; Source    M   X   Instruction       Interpretation
01:9219   8   8   JSL $04C0F7       ; Check ordinary terrain after ruling out the special material.
01:921D   8   8   LDA $2B           ; Load contact bits.
01:921F   8   8   BNE $01:922C
01:9221   8   8   JSL $04B94A       ; Continue the main script on no contact.
01:9225   8   8   JSL $04BCA2
01:9229   8   8   JMP $9460         ; Submit this moving parent.
```

### 01:922C

Test either horizontal contact bit first.

```asm
; Source    M   X   Instruction       Interpretation
01:922C   8   8   LSR A             ; Test either horizontal contact bit first.
01:922D   8   8   BCS $01:923B
01:922F   8   8   LSR A
01:9230   8   8   BCS $01:923B
01:9232   8   8   LSR A
01:9233   8   8   BCS $01:9249      ; Bit two with no wall bits selects the floor.
01:9235   8   8   LDX #$01          ; Otherwise use group one, ceiling.
01:9237   8   8   LDA #$0A
01:9239   8   8   BRA $01:924D      ; Continue with script ten.
```

### 01:923B

Wall contact selects script eleven.

```asm
; Source    M   X   Instruction       Interpretation
01:923B   8   8   LDA #$0B          ; Wall contact selects script eleven.
01:923D   8   8   TAX
01:923E   8   8   LDA $11
01:9240   8   8   EOR #$40          ; Reverse the facing bit before any children inherit it.
01:9242   8   8   STA $11
01:9244   8   8   TXA
01:9245   8   8   LDX #$00          ; Group zero corresponds to wall contact.
01:9247   8   8   BRA $01:924D
```

### 01:9249

Floor contact or a special material uses group two.

```asm
; Source    M   X   Instruction       Interpretation
01:9249   8   8   LDX #$02          ; Floor contact or a special material uses group two.
01:924B   8   8   LDA #$07
01:924D   8   8   STX $3A           ; Store the byte group.
01:924F   8   8   STZ $3B           ; Clear the adjacent high byte of the group word.
01:9251   8   8   JSL $04B967       ; Select the splash script.
01:9255   8   8   SEP #$20
01:9257   8   8   LDA #$01
01:9259   8   8   STA $30           ; Set a one-count field on the parent.
01:925B   8   8   STA $37           ; Arm the fragment gate with a nonnegative value.
01:925D   8   8   LDA #$42
01:925F   8   8   JSL $01802B       ; Request the impact trigger.
01:9263   8   8   INC $02           ; Advance phase by two.
01:9265   8   8   INC $02
01:9267   8   8   JMP $9460         ; Submit after the phase change.
```

### 01:929A

A positive splash marker can spend the single split attempt.

```asm
; Source    M   X   Instruction       Interpretation
01:929A   8   8   LDA $37           ; The negative latch blocks a second batch.
01:929C   8   8   BMI $01:92AF
01:929E   8   8   LDA $0F           ; Consult the script marker before advancing it.
01:92A0   8   8   BEQ $01:92AF      ; Zero waits.
01:92A2   8   8   BMI $01:92AF      ; A negative marker also skips spawning.
01:92A4   8   8   LDA $0B           ; Only variant zero calls the batch producer.
01:92A6   8   8   BNE $01:92AB
01:92A8   8   8   JSR $92D3         ; Attempt up to four children.
01:92AB   8   8   LDA #$FF          ; Even an unsuccessful attempt is consumed.
01:92AD   8   8   STA $37           ; Mark the latch negative on return.
01:92AF   8   8   JSR $965B         ; The parent visits a separate side-effect helper.
01:92B2   8   8   JSL $04B94A       ; Children that have entered the finishing phase rejoin here, bypassing the parent helper.
01:92B6   8   8   LDA $0F
01:92B8   8   8   BPL $01:92C4      ; Nonnegative script flags leave the current mode unchanged.
01:92BA   8   8   LDA $13
01:92BC   8   8   CMP #$01          ; A negative marker also requires the auxiliary byte to equal one.
01:92BE   8   8   BNE $01:92C4
01:92C0   8   8   LDA #$0A
01:92C2   8   8   STA $01           ; Schedule mode $0A.
01:92C4   8   8   JMP $9460         ; Submit before returning.
```

### 01:92C7

The normal parent clears its reservation in the global mask.

```asm
; Source    M   X   Instruction       Interpretation
01:92C7   8   8   LDA $3C           ; The normal parent clears its reservation in the global mask.
01:92C9   8   8   TRB $1F64
01:92CC   8   8   DEC $0A0D         ; The droplet cleanup enters here and only decrements the common count.
01:92CF   8   8   JML $02D933       ; Tail-call the shared weapon record cleanup.
```

### 01:92D3

Create children in ascending table order. Restore the group value on every exit.

```asm
; Source    M   X   Instruction       Interpretation
01:92D3   8   8   PHP               ; Preserve caller flags.
01:92D4   8   8   SEP #$20
01:92D6   8   8   REP #$10          ; Use word-sized pool pointers.
01:92D8   8  16   LDA #$04
01:92DA   8  16   STA $3D           ; Four attempts at most.
01:92DC   8  16   REP #$20
01:92DE  16  16   LDA $3A           ; Read the zero-extended group from two adjacent bytes.
01:92E0  16  16   PHA               ; Save the group before multiplying by eight.
01:92E1  16  16   ASL A
01:92E2  16  16   ASL A
01:92E3  16  16   ASL A
01:92E4  16  16   STA $3A           ; Replace the group temporarily with a byte displacement.
01:92E6  16  16   SEP #$20
01:92E8   8  16   JSL $02D8C4       ; Find a free weapon slot.
01:92EC   8  16   BNE $01:9339      ; Failure restores the original group without rolling back siblings.
01:92EE   8  16   INC $0A0D         ; Increment the shared count only for a successful search.
01:92F1   8  16   TXY               ; Keep the new record address in Y.
01:92F2   8  16   LDA #$01
01:92F4   8  16   STA $0000,Y       ; Activate the child.
01:92F7   8  16   LDA #$18
01:92F9   8  16   STA $000A,Y       ; Assign weapon ID $18.
01:92FC   8  16   LDA #$0A
01:92FE   8  16   STA $0030,Y       ; Set the first clock to ten.
01:9301   8  16   STA $0039,Y       ; Set a separate contact delay to ten.
01:9304   8  16   LDA $11
01:9306   8  16   STA $0011,Y       ; Copy the current flags, including any wall reversal.
01:9309   8  16   REP #$20
01:930B  16  16   LDX $3A           ; Load the byte offset into the four parallel word arrays.
01:930D  16  16   LDA $05
01:930F  16  16   CLC
01:9310  16  16   ADC $06B8AD,X     ; Add the signed X offset literally, even when facing left.
01:9314  16  16   STA $0005,Y       ; Write integer X only.
01:9317  16  16   LDA $08
01:9319  16  16   CLC
01:931A  16  16   ADC $06B8C5,X     ; Add the signed Y offset.
01:931E  16  16   STA $0008,Y       ; Write integer Y only.
01:9321  16  16   LDA $06B8DD,X     ; Load the horizontal launch speed before any reflection.
01:9325  16  16   STA $001A,Y       ; Write the full horizontal speed.
01:9328  16  16   LDA $06B8F5,X     ; Load the native vertical speed, positive upward.
01:932C  16  16   STA $001C,Y       ; Write the full vertical speed.
01:932F  16  16   INC $3A           ; Advance the byte displacement by two.
01:9331  16  16   INC $3A
01:9333  16  16   SEP #$20
01:9335   8  16   DEC $3D           ; Decrement the attempt count after each success.
01:9337   8  16   BNE $01:92E8
01:9339   8  16   REP #$20          ; Both exhaustion and normal completion use this exit.
01:933B  16  16   PLA
01:933C  16  16   STA $3A           ; Restore the original group word from the stack.
01:933E  16  16   PLP               ; Restore caller flags.
```

### 01:933F

Return to the parent splash latch.

```asm
; Source    M   X   Instruction       Interpretation
01:933F   8   8   RTS               ; Return even when no child was created.
```

### 02:D8C4

Search the weapon pool independently for each child.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C4   8  16   REP #$30
02:D8C6  16  16   LDX #$10D8        ; First candidate $10D8.
02:D8C9  16  16   LDA $0000,X       ; Both the activity byte and the mode must be zero.
02:D8CC  16  16   BEQ $02:D8C1      ; The first free word exits through the common success path.
02:D8CE  16  16   TXA
02:D8CF  16  16   CLC
02:D8D0  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8D3  16  16   TAX
02:D8D4  16  16   CPX #$1318        ; Stop before $1318.
02:D8D7  16  16   BCC $02:D8C9
02:D8D9  16  16   SEP #$20
02:D8DB   8  16   LDA #$01          ; A nonzero result tells the caller to stop.
02:D8DD   8  16   RTL
```

### 02:D8C1

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force the zero flag, leaving X wide and A narrow.
02:D8C3   8  16   RTL
```

### 01:91FC

Normal shot tests the material before terrain.

```asm
; Source    M   X   Instruction       Interpretation
01:91FC   8   8   JSL $02D6F8       ; Advance the parent.
01:9200   8   8   LDA #$FA
01:9202   8   8   CMP $1D
01:9204   8   8   BMI $01:9208
01:9206   8   8   STA $1D           ; Replace the upper speed byte when the downward limit is reached.
01:9208   8   8   STZ $2A           ; Clear the Y probe offset on the parent path.
01:920A   8   8   JSL $04BE4F       ; Sample the material.
01:920E   8   8   CMP #$0E
01:9210   8   8   BNE $01:9219      ; Anything except $0E continues to ordinary terrain contact.
01:9212   8   8   JSR $9340         ; Snap Y before using the floor branch. This helper returns with word A.
```

### 01:9215

Parent special-material exit.

```asm
; Source    M   X   Instruction       Interpretation
01:9215  16   8   SEP #$20          ; Normalize A.
01:9217   8   8   BRA $01:9249      ; Select the floor group.
```

### 01:9340

Parent Y adjustment on material $0E.

```asm
; Source    M   X   Instruction       Interpretation
01:9340   8   8   REP #$20
01:9342  16   8   LDA $B887         ; Read a word, then use only its low byte.
01:9345  16   8   AND #$00FF
01:9348  16   8   STA $0000         ; Save the bias.
01:934B  16   8   LDA $08
01:934D  16   8   CLC
01:934E  16   8   ADC $0000         ; Add the bias to the parent Y.
01:9351  16   8   AND #$FFF0        ; Round down to a multiple of sixteen pixels.
01:9354  16   8   SEC
01:9355  16   8   SBC $0000         ; Remove the bias before storing.
01:9358  16   8   STA $08
01:935A  16   8   RTS               ; Return with word A.
```

### 01:93AC

Droplet primary modes.

```asm
; Source    M   X   Instruction       Interpretation
01:93AC   8   8   LDX $01           ; Use the low mode byte directly as a byte displacement.
01:93AE   8   8   JMP ($93B1,X)     ; Six word entries include three equal destinations.
```

### 01:93BD

Set up a child or dispatch its active phase.

```asm
; Source    M   X   Instruction       Interpretation
01:93BD   8   8   LDA #$02
01:93BF   8   8   STA $01           ; Initialize mode two without taking a motion step here.
01:93C1   8   8   LDA #$FF
01:93C3   8   8   STA $10           ; Set the low half of the flags pair to $FF.
01:93C5   8   8   STZ $18           ; Clear the resource index.
01:93C7   8   8   STZ $12           ; Clear the auxiliary byte.
01:93C9   8   8   REP #$20
01:93CB  16   8   BIT $10           ; Word BIT takes overflow from bit six of the high byte, the copied parent flags.
01:93CD  16   8   BVS $01:93D7      ; Keep the original X speed if that bit is set.
01:93CF  16   8   LDA $1A
01:93D1  16   8   EOR #$FFFF        ; Otherwise form the twos complement of the entire X speed.
01:93D4  16   8   INC A
01:93D5  16   8   STA $1A           ; Store the reflected speed without reflecting the spawn offset.
01:93D7  16   8   LDA #$0030
01:93DA  16   8   STA $1E           ; Set vertical acceleration to 48 and horizontal acceleration to zero together.
01:93DC  16   8   LDA #$B8A3
01:93DF  16   8   STA $20           ; Store the word $B8A3 used by the host weapon record.
01:93E1  16   8   LDA #$DE72
01:93E4  16   8   STA $31           ; Store a second resource word, $DE72.
01:93E6  16   8   SEP #$20
01:93E8   8   8   LDA #$05
01:93EA   8   8   STA $16           ; Initialize the script set byte to five.
01:93EC   8   8   LDA #$04
01:93EE   8   8   JSL $04B967       ; Select pose four.
01:93F2   8   8   JSL $04BCA2       ; Finish the ordinary update before submission.
01:93F6   8   8   JMP $9460         ; Submit and check visibility.
```

### 01:93F9

On subsequent visits load the raw phase byte.

```asm
; Source    M   X   Instruction       Interpretation
01:93F9   8   8   LDX $02           ; On subsequent visits load the raw phase byte.
01:93FB   8   8   JMP ($93FE,X)     ; Zero enters flight and two enters the finishing tail.
```

### 01:9402

Delayed contact, hit tail and conditional cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:9402   8   8   LDA $30           ; Read the first independent countdown.
01:9404   8   8   BEQ $01:9408
01:9406   8   8   DEC $30           ; Saturate at zero.
01:9408   8   8   JSL $02D6F8       ; Integrate acceleration and then position before testing the speed cap.
01:940C   8   8   LDA #$FA          ; Compare $FA with the signed upper byte of the native Y speed.
01:940E   8   8   CMP $1D
01:9410   8   8   BMI $01:9414      ; A negative subtraction result keeps the current upper byte.
01:9412   8   8   STA $1D           ; Replace the upper byte alone. Position already used the unclipped speed.
01:9414   8   8   LDA $39           ; Read the separate terrain delay.
01:9416   8   8   BEQ $01:941C
01:9418   8   8   DEC $39           ; The tenth decrement to zero still bypasses all material tests.
01:941A   8   8   BRA $01:9437      ; Go straight to the normal update.
```

### 01:941C

Starting on the eleventh flight visit, sample the biased material.

```asm
; Source    M   X   Instruction       Interpretation
01:941C   8   8   JSL $04BE4F       ; Starting on the eleventh flight visit, sample the biased material.
01:9420   8   8   CMP #$0E
01:9422   8   8   BEQ $01:9442      ; Material $0E takes the impact path before parity gating.
01:9424   8   8   CMP #$0D
01:9426   8   8   BEQ $01:9442      ; Material $0D also takes that path.
01:9428   8   8   LDA $09CC         ; Only the remaining materials consult the global frame byte.
01:942B   8   8   BIT #$01
01:942D   8   8   BEQ $01:9437      ; Even ticks bypass the terrain check.
01:942F   8   8   JSL $04C0F7       ; Ask for ordinary contact on odd ticks.
01:9433   8   8   LDA $2B
01:9435   8   8   BNE $01:9442      ; Any nonzero contact byte is sufficient.
01:9437   8   8   JSL $04B94A       ; Advance the script only on the continuing-flight branch here.
01:943B   8   8   JSL $04BCA2       ; Perform the shared update.
01:943F   8   8   JMP $9460         ; Submit the moving record.
```

### 01:9442

Add two to the low phase so the next active visit uses the finishing tail.

```asm
; Source    M   X   Instruction       Interpretation
01:9442   8   8   INC $02           ; Add two to the low phase so the next active visit uses the finishing tail.
01:9444   8   8   INC $02
01:9446   8   8   LDA #$01
01:9448   8   8   STA $30           ; Reset the first clock to one.
01:944A   8   8   LDA #$05
01:944C   8   8   JSL $04B967       ; Select pose five for droplet impact.
01:9450   8   8   JMP $9460         ; Submit immediately, bypassing the flight script tick this visit.
```

### 01:9453

Modes four, six and eight share this separate entry.

```asm
; Source    M   X   Instruction       Interpretation
01:9453   8   8   LDA #$04          ; Modes four, six and eight share this separate entry.
01:9455   8   8   STA $02           ; Store phase four, then proceed directly to the finishing path.
01:9457   8   8   LDA #$02
01:9459   8   8   STA $3A           ; In these modes install group two and clear the adjacent high byte.
01:945B   8   8   STZ $3B
01:945D   8   8   JMP $92B2         ; The ordinary phase-two path enters here and skips both group writes and the parent effect helper.
```

### 01:9460

Call the common submission routine.

```asm
; Source    M   X   Instruction       Interpretation
01:9460   8   8   JSL $02D636       ; Call the common submission routine.
01:9464   8   8   LDA $0E           ; Read the entire result byte rather than a single flag.
01:9466   8   8   BNE $01:946C      ; A nonzero byte retains the current mode.
01:9468   8   8   LDA #$0A
01:946A   8   8   STA $01           ; A zero result schedules mode $0A for the next visit.
01:946C   8   8   RTL               ; Return without freeing a slot on this path.
```

### 02:D6F8

Subtract the two unsigned acceleration bytes from signed speed words.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Preserve caller flags for restoration after movement.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Use only the vertical acceleration byte.
02:D701  16   8   SBC $1C           ; Subtract old speed from acceleration and then negate.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store new native Y speed, old speed minus 48 in this case.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF        ; Isolate the horizontal acceleration byte.
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Store the unchanged horizontal speed for this droplet.
02:D717  16   8   BRA $02:D78F      ; Continue with the shared position integrator.
```

### 02:D78F

Move in units of 1/256 pixel with signed carry into the upper position bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Clear carry for 16-bit X addition.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add the updated horizontal speed across fraction and integer low byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Check the sign of the horizontal speed.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Add carry and sign extension into the high X byte.
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the native vertical speed from screen Y.
02:D7AB  16   8   STA $07           ; Store fractional and low integer Y before the later cap.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D           ; Determine the sign extension for subtraction.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Apply borrow and sign extension to the high Y byte.
02:D7BE   8   8   STA $09
02:D7C0   8   8   PLP               ; Restore prior caller widths and flags.
```

### 02:D7C1

Motion returns.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The caller now applies its own speed cap.
```

### 02:D933

Shared weapon slot release clears selected pairs.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and mode together.
02:D937  16   8   STZ $02           ; Clear phase and the next byte.
02:D939  16   8   STZ $0E           ; Clear submission and script flags.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The probe offsets are outside all four pairs.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL               ; Return with byte A.
```

### 04:BE4F

Material probe wrapper and direct-page relocation.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Call the local probe with the current object selected.
04:BE52   8   8   RTL               ; Return the material result.
```

### 04:BE53

Save the object direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8   8   PHD               ; Save the object direct page.
04:BE54   8   8   PHX
04:BE55   8   8   PHP
04:BE56   8   8   REP #$30
04:BE58  16  16   TDC
04:BE59  16  16   TAX               ; Use its address as a word index.
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD               ; Set the direct page to zero for scratch coordinates.
04:BE5E  16  16   SEP #$20
04:BE60   8  16   BRA $04:BE69      ; Skip the alternate entry, retaining word-sized X.
```

### 04:BE69

Form signed-offset sample coordinates before the map lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01
04:BE6B   8  16   LDA $29,X         ; Read the object X offset.
04:BE6D   8  16   BPL $04:BE71
04:BE6F   8  16   DEC $01           ; Sign extend to the next scratch byte if necessary.
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X         ; Add to the current X integer low byte.
04:BE74   8  16   STA $00
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01           ; Include carry and sign in X high.
04:BE7A   8  16   STA $01
04:BE7C   8  16   STZ $03
04:BE7E   8  16   LDA $2A,X         ; Read the object Y offset.
04:BE80   8  16   BPL $04:BE84
04:BE82   8  16   DEC $03           ; Sign extend a negative Y offset.
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X         ; Add to the current Y integer low byte.
04:BE87   8  16   STA $02
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03           ; Include carry and sign in Y high.
04:BE91   8  16   STA $03
04:BE93   8  16   STA $0B
04:BE95   8  16   LDA $00
04:BE97   8  16   AND #$0F          ; Isolate the X position within a sixteen-pixel cell.
04:BE99   8  16   INC A
04:BE9A   8  16   STA $0C
04:BE9C   8  16   LDA $02
04:BE9E   8  16   AND #$0F          ; Isolate the Y position within a sixteen-pixel cell.
04:BEA0   8  16   INC A
04:BEA1   8  16   STA $0E
04:BEA3   8  16   REP #$20
04:BEA5  16  16   JSR $BF2F         ; Map the probe coordinates to an index.
```

### 01:9154

The normal weapon reserves a bit and tests the launch location.

```asm
; Source    M   X   Instruction       Interpretation
01:9154   8   8   LDA #$02
01:9156   8   8   STA $01           ; Set the parent mode to active.
01:9158   8   8   JSR $A331         ; Allocate the parent mask independently of the child record search.
01:915B   8   8   STA $3C           ; Save the bit for the parent cleanup.
01:915D   8   8   BNE $01:9163
01:915F   8   8   STZ $18           ; Use the first resource choice on the zero result.
01:9161   8   8   BRA $01:9167      ; Continue to flag setup.
```

### 01:9163

The other case selects the second resource choice.

```asm
; Source    M   X   Instruction       Interpretation
01:9163   8   8   LDA #$02          ; The other case selects the second resource choice.
01:9165   8   8   STA $18
01:9167   8   8   LDA #$FF
01:9169   8   8   STA $10
01:916B   8   8   STZ $30
01:916D   8   8   STZ $12
01:916F   8   8   STZ $37           ; Start with an unset latch.
01:9171   8   8   STZ $3E
01:9173   8   8   LDA $09E9
01:9176   8   8   AND #$70
01:9178   8   8   ORA #$06
01:917A   8   8   STA $11           ; Write facing and flags before the later splash.
01:917C   8   8   JSR $8C2F
01:917F   8   8   REP #$20
01:9181  16   8   LDA $08
01:9183  16   8   JSL $02DF16       ; Classify launch Y before selecting the ordinary path.
01:9187  16   8   SEP #$20
01:9189   8   8   BCC $01:919B      ; Carry clear continues with launch speeds, outside this block.
01:918B   8   8   LDA #$04
01:918D   8   8   STA $02           ; Carry set uses phase four instead of either ordinary phase.
01:918F   8   8   INC $30
01:9191   8   8   LDA #$14
01:9193   8   8   STA $38
01:9195   8   8   LDA #$3C
01:9197   8   8   STA $39           ; Install a 60-visit countdown.
01:9199   8   8   BRA $01:91F1      ; Dispatch immediately into the alternate phase.
```

### 01:A331

Select the first clear bit of the eight-bit parent reservation mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01          ; Begin with a candidate value of one.
01:A333   8   8   STA $0000
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64         ; Shift a copy of the current mask until carry clears.
01:A33B   8   8   LSR A
01:A33C   8   8   BCC $01:A344
01:A33E   8   8   ASL $0000         ; Shift the candidate once for every occupied low bit.
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B      ; If all eight bits were occupied, the byte candidate has already become zero.
```

### 01:A344

Select the first clear bit of the eight-bit parent reservation mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000
01:A347   8   8   TSB $1F64         ; Set the selected bit, returning the candidate in A.
01:A34A   8   8   RTS               ; The caller stores that value for eventual removal.
```

### 01:965B

Parent splash side effects depend on the low four timer bits.

```asm
; Source    M   X   Instruction       Interpretation
01:965B   8   8   PHP               ; Preserve caller flags.
01:965C   8   8   SEP #$20
01:965E   8   8   REP #$10
01:9660   8  16   LDA $09CC         ; Read the global frame byte.
01:9663   8  16   AND #$0F
01:9665   8  16   BNE $01:969C      ; Skip the entire batch except on ticks divisible by sixteen.
01:9667   8  16   LDA #$03
01:9669   8  16   STA $3D           ; Start three attempts on an eligible tick.
01:966B   8  16   REP #$20
01:966D  16  16   LDA $3A
01:966F  16  16   PHA               ; Save the group word while forming a byte index.
01:9670  16  16   AND #$00FF
01:9673  16  16   ASL A
01:9674  16  16   ASL A
01:9675  16  16   ASL A
01:9676  16  16   STA $3A           ; Replace it temporarily with the group times eight.
01:9678  16  16   REP #$20
01:967A  16  16   LDX $3A
01:967C  16  16   LDA $06B90D,X     ; Read a signed X offset from a table distinct from the four droplets.
01:9680  16  16   STA $0000
01:9683  16  16   LDA $06B8C5,X     ; Reuse the signed Y offset table.
01:9687  16  16   STA $0002
01:968A  16  16   JSR $969E         ; Try one small-effect record. A failure does not exit this outer loop.
01:968D  16  16   INC $3A           ; Advance to the next word.
01:968F  16  16   INC $3A
01:9691  16  16   SEP #$20
01:9693   8  16   DEC $3D           ; Decrement attempts without a success test.
01:9695   8  16   BNE $01:9678
01:9697   8  16   REP #$20
01:9699  16  16   PLA
01:969A  16  16   STA $3A           ; Restore the saved group.
01:969C  16  16   PLP               ; Both paths restore caller flags.
```

### 01:969D

Return to the parent finishing script.

```asm
; Source    M   X   Instruction       Interpretation
01:969D   8   8   RTS               ; This helper precedes the script advance on the parent path only.
```

### 01:969E

Attempt an independent $20-byte small effect.

```asm
; Source    M   X   Instruction       Interpretation
01:969E  16  16   PHP               ; Preserve the caller widths.
01:969F  16  16   SEP #$20
01:96A1   8  16   JSL $02D859       ; Look for a free small-effect record.
01:96A5   8  16   BNE $01:96E8      ; Failure skips the random draw as well as the writes.
01:96A7   8  16   INC $0000,X       ; Activate the returned record.
01:96AA   8  16   LDA #$10
01:96AC   8  16   STA $000A,X       ; Set small-effect selector $10.
01:96AF   8  16   LDA #$0D
01:96B1   8  16   STA $000B,X       ; Store parameter $0D.
01:96B4   8  16   LDA #$10
01:96B6   8  16   STA $0002,X       ; Set the next state byte to $10.
01:96B9   8  16   LDA $11
01:96BB   8  16   AND #$70
01:96BD   8  16   STA $0011,X       ; Copy three owner flag bits.
01:96C0   8  16   STZ $0018,X
01:96C3   8  16   REP #$20
01:96C5  16  16   LDA $0000
01:96C8  16  16   CLC
01:96C9  16  16   ADC $05
01:96CB  16  16   STA $0005,X       ; Write the horizontally displaced integer position.
01:96CE  16  16   LDA $0002
01:96D1  16  16   CLC
01:96D2  16  16   ADC $08
01:96D4  16  16   STA $0008,X       ; Write the vertically displaced integer position.
01:96D7  16  16   STZ $001A,X       ; Zero X speed.
01:96DA  16  16   JSL $04BE35       ; Draw the vertical-speed increment only after a successful search.
01:96DE  16  16   AND #$00FF
01:96E1  16  16   CLC
01:96E2  16  16   ADC #$0100        ; The result is between 256 and 511.
01:96E5  16  16   STA $001C,X       ; Store positive native Y speed.
01:96E8  16  16   PLP               ; Restore prior flags, including the caller's word A.
```

### 01:96E9

Return for later small-effect attempts.

```asm
; Source    M   X   Instruction       Interpretation
01:96E9  16  16   RTS               ; Both success and exhaustion return here.
```

### 04:BEA8

Use the indexed map result and a runtime long pointer.

```asm
; Source    M   X   Instruction       Interpretation
04:BEA8  16  16   LDA $7E2800,X     ; Read a word from the WRAM map using the computed index.
04:BEAC  16  16   TAY               ; Keep this displacement in Y.
04:BEAD  16  16   LDA $09C2
04:BEB0  16  16   STA $10           ; Copy the low address word from $09C2.
04:BEB2  16  16   LDA $09C4
04:BEB5  16  16   STA $12           ; Copy the next word including the bank byte.
04:BEB7  16  16   LDA [$10],Y       ; Read the long indirect result at base plus Y.
04:BEB9  16  16   AND #$00FF        ; Return only the low material byte.
04:BEBC  16  16   PLP               ; Restore caller flags.
```

### 04:BEBD

Return to the material wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:BEBD   8   8   PLX               ; Restore the original X.
04:BEBE   8   8   PLD               ; Restore the weapon direct page.
04:BEBF   8   8   RTS               ; Return to the wrapper.
```

### 04:C0F7

Request both terrain axes for a nonzero collision profile.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30
04:C0FB  16  16   LDA $20           ; Load the two-byte collision profile from the weapon.
04:C0FD  16  16   BEQ $04:C114      ; Skip contact if the address is zero.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Retain the object address in X.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Use the low scratch page for the probes.
04:C105  16  16   STZ $14
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00        ; Preserve the byte after the contact flags.
04:C10C  16  16   STA $2B,X         ; Clear previous contact flags.
04:C10E  16  16   JSR $C1E5         ; Check horizontal displacement first.
04:C111  16  16   JSR $C126         ; Continue with the vertical check.
```

### 04:C1E5

An earlier horizontal probe can leave offsets for later sampling.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X         ; Read the current X integer.
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract the saved X from the start of the visit.
04:C1EC  16  16   STA $00
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; Zero displacement branches away from this probe.
04:C1F2   8  16   LDY $20,X         ; Load the object collision profile as a 16-bit address.
04:C1F4   8  16   LDA $0005,Y       ; Use its horizontal origin byte.
04:C1F7   8  16   BIT $11,X         ; Check the current facing.
04:C1F9   8  16   BVC $04:C1FE
04:C1FB   8  16   EOR #$FF
04:C1FD   8  16   INC A
04:C1FE   8  16   BIT $00
04:C200   8  16   BPL $04:C208
04:C202   8  16   SEC
04:C203   8  16   SBC $0007,Y       ; Subtract the extent for a negative low displacement.
04:C206   8  16   BRA $04:C20C      ; Continue to offset storage.
```

### 04:C208

An earlier horizontal probe can leave offsets for later sampling.

```asm
; Source    M   X   Instruction       Interpretation
04:C208   8  16   CLC
04:C209   8  16   ADC $0007,Y       ; Otherwise add the extent.
04:C20C   8  16   STA $29,X         ; Install the X probe offset.
04:C20E   8  16   LDA $0006,Y
04:C211   8  16   STA $2A,X         ; Install the Y probe offset.
04:C213   8  16   JSR $C24E         ; Probe at those coordinates.
```

## Sources

- `docs/parity/x3-acid-burst/README.md`
- `XSharp/Engine/Entities/Weapons/X3AcidBurstWeapon.cs`
- `XSharp/Engine/NativeAcidBurst.cs`
- `XSharp.Tests/AcidBurstTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Static X3 comparison only. No replay establishes exact first-visit scheduling, occupied-slot patterns, damage, script output, or underwater behavior.
- The native probe adds signed bytes at +$29 and +$2A to the integer position. The reviewed allocator and cleanup do not establish those bytes on every path. The host samples the requested center cell. Equivalence at cell seams remains unverified.
- The host vapor and impact code uses its own effect pool and animation clock. A native trail request, rendered result or timing match cannot be inferred from a shared pose or script number.
