# X3 — Terrain probes, position restoration and contact bits

X3's ordinary terrain call resolves the moving side first, then the vertical axis. A different long-call entry shares the same dispatch but selects restoration of saved integer coordinates. Three 64-word tables interpret the same low six material bits differently. Side results distinguish a blocking hit, a miss and a handled sample that does not set a wall bit. Mud illustrates the distinction. Floor mud advances Y by 32 subpixels, while side mud halves the integer displacement and upper mud returns a miss. The ordinary Frost Shield caller explicitly reads the stored contact byte. Its enlarged grounded hitboxes retain compact terrain extents. This trace extends the checkpoint and terrain motion reviews. It is static evidence for the local X3 revision.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at original D | +$04 | 3 | Unsigned 24-bit X position in units of 1/256 pixel. The integer word starts at +$05 and can change without touching the fraction. | `04:C1E7`, `04:C32D`, `04:C333`, `04:C366`, `04:C247` |
| Actor at original D | +$07 | 3 | Y position in the same format. Ordinary upper correction changes the integer word. Lower class $11 also writes the fraction. | `04:C126`, `04:C48B`, `04:C491`, `04:C965`, `04:C96D`, `04:C24B` |
| Actor at original D | +$11 | 1 | Bit 6 reverses the sign of the descriptor center X byte before adding or subtracting the horizontal half-extent. | `04:C1F7`, `04:C1F9`, `04:C13E`, `04:C1A2` |
| Actor at original D | +$1A | 4 | Signed horizontal and native vertical velocity words. With equal integer Y, a positive vertical word selects the upper test and a negative one the lower test. | `04:C11E`, `04:C122`, `07:FF2A`, `07:FF57` |
| Actor at original D | +$20 | 2 | Little-endian descriptor address in the current data bank. Only the ordinary entry checks for a zero word before use. | `04:C0FB`, `04:C0FD`, `04:C1F2`, `04:C130`, `04:C194` |
| Actor at original D | +$22 | 4 | Reference integer X followed by Y. A zero X delta skips all side samples. Bit 7 of its low byte chooses the side edge when it is nonzero. | `04:C1EA`, `04:C1F0`, `04:C1FE`, `04:C128` |
| Actor at original D | +$29 | 2 | Signed byte offsets X and Y added to actor position by the sampler. The sign of X selects the reported side. Offsets need not be symmetric about zero. | `04:C20C`, `04:C211`, `04:C225`, `04:C239`, `04:C26D` |
| Actor at original D | +$2B | 1 | Contact bits $01 nonnegative X offset, $02 negative X offset, $04 support and $08 upper contact. Clearing this byte preserves the neighbor at +$2C. | `04:C10C`, `04:C27A`, `04:C292`, `04:C3DB`, `04:C542`, `01:A807`, `01:A88E` |
| Actor at original D | +$2D | 1 | Last side material including its two high attribute bits. A skipped side pass does not reset this field. | `04:C259`, `04:C25D` |
| Actor at original D | +$2E | 1 | Last upper or lower material before masking. This slot is reused across vertical samples. | `04:C3C4`, `04:C506` |
| Actor at original D | +$2F | 1 | A nonzero value disables the normal four- or six-pixel reach. Lower class $11 stores eight here. | `04:C188`, `04:C18C`, `04:C973`, `07:FEE4` |
| Descriptor at DB:[actor +$20] | +$05 | 2 | Signed X and Y centers for terrain. The raw records at $06:B9EA, $06:B9F4 and $06:B9FE have X centers 0, -7 and -13, with Y center zero in each. Here +$05 and +$06 are used even though X3WeaponHitboxes.At decodes the first pair of bytes for its box. | `04:C1F4`, `04:C20E`, `04:C132`, `04:C19F` |
| Descriptor at DB:[actor +$20] | +$07 | 2 | Horizontal and vertical half-extents. The three Frost Shield examples respectively use (5,5), (14,7) and (17,9) pixels. | `04:C203`, `04:C21E`, `04:C159`, `04:C19A` |
| Descriptor at DB:[actor +$20] | +$09 | 1 | Side inset added to the top edge and subtracted from the bottom edge. The three examples all contain eight. In the compact record this produces offsets +3 and -3 after the center. Sorting them would change probe order. | `04:C222`, `04:C236` |
| Scratch at D=$0000 | +$08 | 1 | Lower extension in the low seven bits, initially 4 or 6 or overridden to 0. Bit 7 marks only the initial center probe. | `04:C192`, `04:C1B4`, `04:C4FC` |
| Scratch at D=$0000 | +$0C | 1 | One-based horizontal position within the sampled 16-pixel tile. For ordinary walls the correction is 17 minus this value on the negative side or minus this value on the nonnegative side. | `04:C31D`, `04:C325`, `04:C32D` |
| Scratch at D=$0000 | +$0E | 1 | One-based vertical tile position. Upper correction adds 17 minus this value to integer Y. | `04:C486`, `04:C48B` |
| Scratch at D=$0000 | +$10 | 4 | Integer X and Y snapshots in adjacent words for each material call. The shared helper restores these words only. A nested sample can replace them. | `04:C253`, `04:C257`, `04:C3BE`, `04:C3C2`, `04:C52F`, `04:C533`, `04:C245`, `04:C249` |
| Scratch at D=$0000 | +$14 | 2 | Ordinary zero or alternate one. In the alternate mode, the final LDY of saved Y determines Z after a vertical miss. A nonzero Y therefore skips later corners even with the contact bit still clear. Side misses explicitly force zero. | `04:C0F3`, `04:C105`, `04:C241`, `04:C249`, `04:C28B`, `04:C3E5`, `04:C54F` |
| Scratch at D=$0000 | +$2C | 2 | Actor base saved while X addresses a program-bank dispatch word. Independent of actor +$2C. | `04:C25B`, `04:C269`, `04:C3C6`, `04:C514` |
| Low WRAM | $1F2E | 2 | Most paths here test the first byte. The side mud gate loads both bytes with X16. The post-floor helper instead tests the first byte's sign. | `04:C335`, `04:C36A`, `04:C180`, `04:C97C` |
| Program bank $04 | $C296 | 128 | 64 side-handler words indexed by twice the masked material. Class $11 halves displacement, $33 through $3D use the common wall response and $3E or $3F use special entries. All other classes return zero. | `04:C25D`, `04:C265` |
| Program bank $04 | $C3E9 | 128 | 64 upper-handler words. $00, $0F and $10 select $C469. $0D and $0E select $C496. $11 uses $C4B4. $33 through $3D use $C481. $3E and $3F use separate entries. The remaining words select $C716. | `04:C3C8`, `04:C3D0` |
| Program bank $04 | $C553 | 128 | 64 lower-handler words. The low six material bits choose the entry. The raw byte is separately retained. $01 through $0C select slope paths, $11 sinks, $13 and $33 through $36 share the flat path, $37 and $38 use opposite belts. | `04:C508`, `04:C50A`, `04:C537` |
| Actor at $07:FF12 | +$36 | 1 | Response count. Eight enables an additional word check at +$0B. A handled response decrements it once, even if both motion words changed. | `07:FF2C`, `07:FF31`, `07:FF36`, `07:FF5B`, `07:FF5D` |
| Data bank $06 | $B9EA | 10 | Compact ordinary record. Hitbox half-height at +$03 is seven. Terrain half-height at +$08 is five. | `01:A861`, `01:A864`, `01:A888`, `04:C19A` |
| Data bank $06 | $BA08 | 20 | Two ten-byte records. Hitbox Y and half-extents are (-7,15,9) and (-12,23,14). Both terrain tuples use center (0,0), half-extents (5,5) and inset 5. Ground contact therefore still uses a bottom offset of five before adding reach. | `01:A8F2`, `01:A8F5`, `01:A900`, `04:C196`, `04:C19A`, `04:C19D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A802` | `F7 C0 04` | encoded | `04:C0F7` | `01:A801` | Ordinary projectile flight checks both side bits. |
| `01:A889` | `F7 C0 04` | encoded | `04:C0F7` | `01:A888` | Rebound checks lower contact. |
| `07:FF13` | `E6 C0 04` | encoded | `04:C0E6` | `07:FF12` | Alternate call followed by a separate motion response. |
| `04:C10F` | `E5 C1` | `04` | `04:C1E5` | `04:C10E` | Resolve the moving side. |
| `04:C112` | `26 C1` | `04` | `04:C126` | `04:C111` | Choose the vertical pass. |
| `04:C214` | `4E C2` | `04` | `04:C24E` | `04:C213` | First moving-side point. |
| `04:C228` | `4E C2` | `04` | `04:C24E` | `04:C227` | First inset point. |
| `04:C23C` | `4E C2` | `04` | `04:C24E` | `04:C23B` | Second inset point. |
| `04:C148` | `B3 C3` | `04` | `04:C3B3` | `04:C147` | Upper center. |
| `04:C15F` | `B3 C3` | `04` | `04:C3B3` | `04:C15E` | Upper left. |
| `04:C176` | `B3 C3` | `04` | `04:C3B3` | `04:C175` | Upper right. |
| `04:C1AC` | `F7 C4` | `04` | `04:C4F7` | `04:C1AB` | Lower center. |
| `04:C1C9` | `F7 C4` | `04` | `04:C4F7` | `04:C1C8` | Lower left. |
| `04:C1E0` | `F7 C4` | `04` | `04:C4F7` | `04:C1DF` | Lower right. |
| `04:C24F` | `62 BE` | `04` | `04:BE62` | `04:C24E` | Signed side sample. |
| `04:C3BA` | `62 BE` | `04` | `04:BE62` | `04:C3B9` | Signed upper sample. |
| `04:C504` | `62 BE` | `04` | `04:BE62` | `04:C503` | Extended lower sample. |
| `04:C27D` | `41 C2` | `04` | `04:C241` | `04:C27C` | Handled side policy. |
| `04:C289` | `41 C2` | `04` | `04:C241` | `04:C288` | Side miss policy. |
| `04:C3E6` | `41 C2` | `04` | `04:C241` | `04:C3E5` | Upper miss preserves returned Z. |
| `04:C550` | `41 C2` | `04` | `04:C241` | `04:C54F` | Lower miss preserves returned Z. |
| `04:C545` | `7C C9` | `04` | `04:C97C` | `04:C544` | Player-context post-contact check. |
| `04:C298` | `16 C7` | `04` | `04:C716` | `04:C265` | Class $01 selects slope miss. |
| `04:C2B8` | `4B C3` | `04` | `04:C34B` | `04:C265` | Class $11 selects mud. |
| `04:C2FC` | `16 C3` | `04` | `04:C316` | `04:C265` | Class $33 selects first ordinary wall. |
| `04:C310` | `16 C3` | `04` | `04:C316` | `04:C265` | Class $3D selects last ordinary wall. |
| `04:C312` | `77 C3` | `04` | `04:C377` | `04:C265` | Class $3E selects first special wall. |
| `04:C314` | `83 C3` | `04` | `04:C383` | `04:C265` | Class $3F selects second special wall. |
| `04:C3E9` | `69 C4` | `04` | `04:C469` | `04:C3D0` | Class $00 selects context reset. |
| `04:C3EB` | `16 C7` | `04` | `04:C716` | `04:C3D0` | Class $01 selects slope miss. |
| `04:C403` | `96 C4` | `04` | `04:C496` | `04:C3D0` | Class $0D selects water. |
| `04:C40B` | `B4 C4` | `04` | `04:C4B4` | `04:C3D0` | Class $11 selects mud. |
| `04:C45F` | `81 C4` | `04` | `04:C481` | `04:C3D0` | Class $3B selects solid ceiling. |
| `04:C465` | `BB C4` | `04` | `04:C4BB` | `04:C3D0` | Class $3E selects first special ceiling. |
| `04:C467` | `C7 C4` | `04` | `04:C4C7` | `04:C3D0` | Class $3F selects second special ceiling. |
| `04:C555` | `27 C6` | `04` | `04:C627` | `04:C537` | Class $01 selects first slope. |
| `04:C56B` | `99 C7` | `04` | `04:C799` | `04:C537` | Class $0C selects last slope. |
| `04:C575` | `5C C9` | `04` | `04:C95C` | `04:C537` | Class $11 selects mud. |
| `04:C579` | `EB C5` | `04` | `04:C5EB` | `04:C537` | Class $13 selects top of ladder. |
| `04:C5C1` | `38 C9` | `04` | `04:C938` | `04:C537` | Class $37 selects left belt. |
| `04:C5C3` | `2A C9` | `04` | `04:C92A` | `04:C537` | Class $38 selects right belt. |
| `04:C5C9` | `EB C5` | `04` | `04:C5EB` | `04:C537` | Class $3B selects ordinary flat surface. |
| `01:A862` | `EA B9` | `06` | `06:B9EA` | `01:A861` | Compact descriptor immediate with DB=$06. |
| `01:A8F3` | `08 BA` | `06` | `06:BA08` | `01:A8F2` | Grounded descriptor base immediate under DB=$06, stride ten. |
| `01:A901` | `F7 C0 04` | encoded | `04:C0F7` | `01:A900` | Stationary support call. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A7FF

Flight tests the side bits after updating the origin and speed.

```asm
; Source    M   X   Instruction       Interpretation
01:A7FF  16   8   SEP #$20          ; Restore the byte accumulator before requesting terrain resolution.
01:A801   8   8   JSL $04C0F7       ; Use the ordinary entry with the projectile direct page.
01:A805   8   8   LDA $2B
01:A807   8   8   BIT #$03          ; Test right and left together.
01:A809   8   8   BNE $01:A812      ; If either bit is set, go to impact without reading the floor flag.
01:A80B   8   8   JMP $A9CB         ; Otherwise transfer to the ordinary exit.
```

### 01:A886

The rebound caller tests only the floor bit.

```asm
; Source    M   X   Instruction       Interpretation
01:A886  16   8   SEP #$20          ; End vertical word arithmetic.
01:A888   8   8   JSL $04C0F7       ; Recompute contact with the compact shape.
01:A88C   8   8   LDA $2B
01:A88E   8   8   BIT #$04          ; Isolate floor support.
01:A890   8   8   BEQ $01:A896      ; Remain in the current phase without support.
01:A892   8   8   INC $02           ; Two increments advance the byte offset by one table entry.
01:A894   8   8   INC $02
01:A896   8   8   JMP $A9CB         ; Exit through the common tail.
```

### 04:C0F7

Ordinary long entry. PHP and PHD save caller widths and actor base.

```asm
; Source    M   X   Instruction       Interpretation
04:C0F7   8   8   PHP
04:C0F8   8   8   PHD
04:C0F9   8   8   REP #$30          ; Use full words for descriptor, base and scratch.
04:C0FB  16  16   LDA $20           ; Read the descriptor offset at actor +$20.
04:C0FD  16  16   BEQ $04:C114      ; A null descriptor returns before clearing +$2B.
04:C0FF  16  16   TDC
04:C100  16  16   TAX               ; Transfer the original D into the 16-bit actor index.
04:C101  16  16   LDA #$0000
04:C104  16  16   TCD               ; Rebind D to zero.
04:C105  16  16   STZ $14           ; Zero selects normal coordinate writes.
```

### 04:C0E6

Alternate long entry used at $07:FF12. It bypasses the descriptor-null test.

```asm
; Source    M   X   Instruction       Interpretation
04:C0E6   8   8   PHP
04:C0E7   8   8   PHD
04:C0E8   8   8   REP #$30          ; Force 16-bit A and indexes before TDC and TAX.
04:C0EA  16  16   TDC
04:C0EB  16  16   TAX
04:C0EC  16  16   LDA #$0000
04:C0EF  16  16   TCD               ; Rebind D to zero after saving the actor base in X.
04:C0F0  16  16   LDA #$0001
04:C0F3  16  16   STA $14           ; Write the word one at $14 to select restoration.
04:C0F5  16  16   BRA $04:C107      ; Join the ordinary path at contact clearing.
```

### 04:C107

Common prologue and epilogue. The two caller examples enter with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
04:C107  16  16   LDA $2B,X
04:C109  16  16   AND #$FF00        ; Keep +$2C while selecting zero for +$2B.
04:C10C  16  16   STA $2B,X         ; Clear exactly the terrain flags byte.
04:C10E  16  16   JSR $C1E5         ; Reconcile X first. Its epilogue restores 16-bit registers.
04:C111  16  16   JSR $C126         ; Test Y using the resulting X.
04:C114  16  16   PLD               ; Restore caller D even on a null descriptor.
04:C115  16  16   PLP               ; Restore caller flags. The caller reads the contact field explicitly.
```

### 04:C116

Long return for the byte-mode callers.

```asm
; Source    M   X   Instruction       Interpretation
04:C116   8   8   RTL               ; Return to either caller after PLP.
```

### 04:C1E5

Choose a moving side only when the whole integer X word changes.

```asm
; Source    M   X   Instruction       Interpretation
04:C1E5  16  16   REP #$30
04:C1E7  16  16   LDA $05,X
04:C1E9  16  16   SEC
04:C1EA  16  16   SBC $22,X         ; Subtract the saved integer X, independent of the fraction at +$04.
04:C1EC  16  16   STA $00           ; Retain the wrapped displacement in scratch.
04:C1EE  16  16   SEP #$20
04:C1F0   8  16   BEQ $04:C23E      ; SEP preserved Z from the word subtraction. Equal integer positions skip the side pass.
04:C1F2   8  16   LDY $20,X         ; Read the descriptor offset in Y with the actor base in X.
04:C1F4   8  16   LDA $0005,Y
04:C1F7   8  16   BIT $11,X         ; BIT copies facing bit 6 into V.
04:C1F9   8  16   BVC $04:C1FE      ; V clear keeps the center offset. V set negates its byte.
04:C1FB   8  16   EOR #$FF
04:C1FD   8  16   INC A
04:C1FE   8  16   BIT $00           ; BIT now reads bit 7 of the displacement's low byte, not bit 15.
04:C200   8  16   BPL $04:C208      ; A clear sign selects the positive edge.
04:C202   8  16   SEC
04:C203   8  16   SBC $0007,Y       ; Subtract horizontal half-extent on the negative edge.
04:C206   8  16   BRA $04:C20C      ; Both edges join at offset storage.
```

### 04:C208

Probe the side at center Y, then the two inset samples in order.

```asm
; Source    M   X   Instruction       Interpretation
04:C208   8  16   CLC
04:C209   8  16   ADC $0007,Y       ; Add the half-extent to the mirrored center.
04:C20C   8  16   STA $29,X         ; The signed byte stored here also chooses which contact bit is updated.
04:C20E   8  16   LDA $0006,Y
04:C211   8  16   STA $2A,X         ; Use the descriptor Y center for the first probe.
04:C213   8  16   JSR $C24E         ; Test the center.
04:C216   8  16   BNE $04:C23E      ; Stop on a handled result, even when the selected contact bit was cleared.
04:C218   8  16   LDY $20,X
04:C21A   8  16   LDA $0006,Y
04:C21D   8  16   SEC
04:C21E   8  16   SBC $0008,Y       ; Start from center Y minus vertical half-extent.
04:C221   8  16   CLC
04:C222   8  16   ADC $0009,Y       ; Add descriptor +$09 as the upper inset.
04:C225   8  16   STA $2A,X         ; Install the second Y offset.
04:C227   8  16   JSR $C24E         ; Try the upper point.
04:C22A   8  16   BNE $04:C23E      ; Stop before the lower point on a handled result.
04:C22C   8  16   LDY $20,X
04:C22E   8  16   LDA $0006,Y
04:C231   8  16   CLC
04:C232   8  16   ADC $0008,Y
04:C235   8  16   SEC
04:C236   8  16   SBC $0009,Y       ; The last offset is center Y plus half-extent minus inset.
04:C239   8  16   STA $2A,X         ; Install the last sample Y.
04:C23B   8  16   JSR $C24E         ; Try the lower point.
04:C23E   8  16   REP #$30          ; Restore word registers on all side exits.
04:C240  16  16   RTS
```

### 04:C24E

Side sample and material dispatch. Save handler status before testing which edge it represents.

```asm
; Source    M   X   Instruction       Interpretation
04:C24E   8  16   JSR $BE62         ; Read material and one-based local coordinates from the map sampler.
04:C251   8  16   LDY $05,X
04:C253   8  16   STY $10           ; Snapshot integer X into scratch $10.
04:C255   8  16   LDY $08,X
04:C257   8  16   STY $12           ; Snapshot integer Y into $12.
04:C259   8  16   STA $2D,X         ; Record the unmasked side material.
04:C25B   8  16   STX $2C           ; Preserve the actor index in scratch $2C.
04:C25D   8  16   AND #$3F          ; Limit dispatch to 64 materials.
04:C25F   8  16   ASL A
04:C260   8  16   XBA               ; Use XBA, LDA zero and XBA to zero-extend the doubled index.
04:C261   8  16   LDA #$00
04:C263   8  16   XBA
04:C264   8  16   TAX
04:C265   8  16   JSR ($C296,X)     ; Call the side handler through the program-bank word table.
04:C268   8  16   PHP               ; Preserve the handler's N and Z bits.
04:C269   8  16   LDX $2C           ; Recover the actor index. A handler may have changed X.
04:C26B   8  16   LDA #$01
04:C26D   8  16   BIT $29,X         ; Test the signed X offset at +$29.
04:C26F   8  16   BPL $04:C273      ; Choose mask one for a nonnegative offset.
04:C271   8  16   LDA #$02          ; Choose mask two for a negative offset.
04:C273   8  16   PLP               ; Recover handler flags while retaining the chosen mask in A.
```

### 04:C274

Interpret returned N and Z under the restored byte mode.

```asm
; Source    M   X   Instruction       Interpretation
04:C274   8  16   BEQ $04:C282      ; Zero clears this bit and returns zero to continue the sample loop.
04:C276   8  16   BMI $04:C28E      ; Negative clears this bit but returns one to stop the loop.
04:C278   8  16   ORA $2B,X
04:C27A   8  16   STA $2B,X         ; A positive result sets the chosen bit.
04:C27C   8  16   JSR $C241         ; Restore integer coordinates only if requested.
04:C27F   8  16   LDA #$01          ; Return a nonzero handled result.
04:C281   8  16   RTS
```

### 04:C282

Side miss.

```asm
; Source    M   X   Instruction       Interpretation
04:C282   8  16   EOR #$FF
04:C284   8  16   AND $2B,X
04:C286   8  16   STA $2B,X         ; Clear only the selected bit.
04:C288   8  16   JSR $C241         ; Run the same coordinate policy on a miss.
04:C28B   8  16   LDA #$00          ; Force Z set so the next side point can be tried.
04:C28D   8  16   RTS
```

### 04:C28E

Negative side result.

```asm
; Source    M   X   Instruction       Interpretation
04:C28E   8  16   EOR #$FF
04:C290   8  16   AND $2B,X
04:C292   8  16   STA $2B,X         ; Clear this side without disturbing other bits.
04:C294   8  16   BRA $04:C27C      ; Jump to the handled return, bypassing the positive OR.
```

### 04:C241

Coordinate policy shared by the three axes.

```asm
; Source    M   X   Instruction       Interpretation
04:C241   8  16   LDA $14           ; Load the low byte of the mode at $14.
04:C243   8  16   BEQ $04:C24D      ; Zero returns with Z set and leaves coordinates as modified.
04:C245   8  16   LDY $10
04:C247   8  16   STY $05,X         ; Restore the saved X integer only.
04:C249   8  16   LDY $12           ; The final flag-setting instruction on this path loads saved Y.
04:C24B   8  16   STY $08,X         ; Restore the Y integer. STY preserves Z from LDY.
04:C24D   8  16   RTS
```

### 04:C316

Side classes $33 through $3D. Separate integer correction and gated drift response.

```asm
; Source    M   X   Instruction       Interpretation
04:C316   8  16   LDX $2C           ; Retrieve the actor base from the saved word.
04:C318   8  16   STZ $01           ; Prepare a positive high byte.
04:C31A   8  16   LDA #$11
04:C31C   8  16   SEC
04:C31D   8  16   SBC $0C           ; Compute 17 minus one-based local X for a negative side offset.
04:C31F   8  16   BIT $29,X
04:C321   8  16   BMI $04:C32A      ; Keep this positive adjustment when the side is negative.
04:C323   8  16   DEC $01           ; Otherwise use $FF as the high byte.
04:C325   8  16   LDA $0C
04:C327   8  16   EOR #$FF
04:C329   8  16   INC A             ; Two's complement the local X byte for a nonnegative side offset.
04:C32A   8  16   CLC
04:C32B   8  16   ADC $05,X
04:C32D   8  16   STA $05,X         ; Add to integer X low, preserving the separate fraction.
04:C32F   8  16   LDA $06,X
04:C331   8  16   ADC $01
04:C333   8  16   STA $06,X         ; Propagate the carry and sign into integer X high.
04:C335   8  16   LDA $1F2E
04:C338   8  16   BEQ $04:C348      ; Skip both drift changes outside the enabled context.
04:C33A   8  16   REP #$20
04:C33C  16  16   STZ $A7,X         ; Clear the signed slope drift word.
04:C33E  16  16   LDA $B4,X
04:C340  16  16   EOR #$FFFF
04:C343  16  16   INC A
04:C344  16  16   STA $B4,X         ; Negate the flat drift word before returning to byte mode.
04:C346  16  16   SEP #$20
04:C348   8  16   LDA #$01          ; Report a blocking side.
04:C34A   8  16   RTS
```

### 04:C34B

Side class $11. Move the actor toward its prior X but suppress the wall bit.

```asm
; Source    M   X   Instruction       Interpretation
04:C34B   8  16   REP #$20
04:C34D  16  16   LDX $2C           ; Reload the actor base with word indexes.
04:C34F  16  16   LDY #$0001
04:C352  16  16   LDA $22,X
04:C354  16  16   CMP $05,X         ; Compare previous X against current X as unsigned words.
04:C356  16  16   BCS $04:C35B      ; Retain rounding addend one when the previous position is greater or equal.
04:C358  16  16   LDY #$0000
04:C35B  16  16   STY $06           ; Save the zero or one rounding addend.
04:C35D  16  16   CLC
04:C35E  16  16   ADC $05,X         ; Sum the integer positions modulo 65536.
04:C360  16  16   LSR A             ; Divide by two. The discarded low bit is in C.
04:C361  16  16   BCC $04:C366      ; Even sums need no adjustment.
04:C363  16  16   CLC
04:C364  16  16   ADC $06           ; For odd sums round toward the previous integer X in the ordinary nonwrapping range.
04:C366  16  16   STA $05,X         ; Write integer X only, preserving its fractional byte.
04:C368  16  16   SEP #$20
04:C36A   8  16   LDX $1F2E         ; LDX is still 16-bit. This gate reads the word $1F2E through $1F2F.
04:C36D   8  16   BEQ $04:C374      ; A zero word suppresses the extra status update.
04:C36F   8  16   LDA #$08
04:C371   8  16   TSB $0A56         ; Set bit 3 in $0A56 without clearing other bits.
04:C374   8  16   LDA #$FF          ; Return $FF. The side dispatcher clears the wall bit and stops further sampling.
04:C376   8  16   RTS
```

### 04:C126

Y direction is selected after any side correction.

```asm
; Source    M   X   Instruction       Interpretation
04:C126  16  16   LDA $08,X
04:C128  16  16   CMP $24,X         ; Compare current and reference integer Y.
04:C12A  16  16   BEQ $04:C11E      ; Equality delegates to the motion-word check.
04:C12C  16  16   BPL $04:C17B      ; Nonnegative difference selects the floor, otherwise fall through to the ceiling.
```

### 04:C11E

Use the vertical velocity when integer Y has not changed.

```asm
; Source    M   X   Instruction       Interpretation
04:C11E  16  16   LDA $1C,X
04:C120  16  16   BEQ $04:C117      ; Zero motion consults the mode flag.
04:C122  16  16   BPL $04:C12E      ; Positive native vertical motion checks the ceiling.
04:C124  16  16   BRA $04:C17B      ; Negative motion checks the floor.
```

### 04:C117

Zero vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
04:C117  16  16   LDA $14
04:C119  16  16   BEQ $04:C17B      ; Normal mode still tests support under a stationary actor.
04:C11B  16  16   SEP #$30          ; The alternate entry skips vertical work. The caller's PLP restores widths.
04:C11D   8   8   RTS
```

### 04:C12E

Upper probes use center, left and right X at a fixed top offset.

```asm
; Source    M   X   Instruction       Interpretation
04:C12E  16  16   SEP #$20          ; Narrow A but keep X and Y wide.
04:C130   8  16   LDY $20,X
04:C132   8  16   LDA $0006,Y
04:C135   8  16   SEC
04:C136   8  16   SBC $0008,Y       ; Subtract descriptor half-height from its Y center.
04:C139   8  16   STA $2A,X         ; Store the signed top offset.
04:C13B   8  16   LDA $0005,Y
04:C13E   8  16   BIT $11,X
04:C140   8  16   BVC $04:C145      ; Negate center X only when facing bit 6 is set.
04:C142   8  16   EOR #$FF
04:C144   8  16   INC A
04:C145   8  16   STA $29,X         ; Store the facing-adjusted center X.
04:C147   8  16   JSR $C3B3         ; First sample at upper center.
04:C14A   8  16   BNE $04:C178      ; Stop on Z clear after the entire helper, including coordinate restoration.
04:C14C   8  16   LDY $20,X
04:C14E   8  16   LDA $0005,Y
04:C151   8  16   BIT $11,X
04:C153   8  16   BVC $04:C158      ; Apply the same facing adjustment again.
04:C155   8  16   EOR #$FF
04:C157   8  16   INC A
04:C158   8  16   SEC
04:C159   8  16   SBC $0007,Y
04:C15C   8  16   STA $29,X         ; Install center X minus the half-width.
04:C15E   8  16   JSR $C3B3         ; Try upper left.
04:C161   8  16   BNE $04:C178      ; Skip upper right on Z clear.
04:C163   8  16   LDY $20,X
04:C165   8  16   LDA $0005,Y
04:C168   8  16   BIT $11,X
04:C16A   8  16   BVC $04:C16F      ; Recompute the mirrored center.
04:C16C   8  16   EOR #$FF
04:C16E   8  16   INC A
04:C16F   8  16   CLC
04:C170   8  16   ADC $0007,Y
04:C173   8  16   STA $29,X         ; Install center X plus the half-width.
04:C175   8  16   JSR $C3B3         ; Try upper right.
04:C178   8  16   REP #$30          ; Restore 16-bit registers.
04:C17A  16  16   RTS
```

### 04:C3B3

Upper material call and contact bit 3.

```asm
; Source    M   X   Instruction       Interpretation
04:C3B3   8  16   LDA #$F7
04:C3B5   8  16   AND $2B,X
04:C3B7   8  16   STA $2B,X         ; Clear only the upper contact bit before each probe.
04:C3B9   8  16   JSR $BE62         ; Fetch the raw material at the current signed offsets.
04:C3BC   8  16   LDY $05,X
04:C3BE   8  16   STY $10           ; Save integer X.
04:C3C0   8  16   LDY $08,X
04:C3C2   8  16   STY $12           ; Save integer Y.
04:C3C4   8  16   STA $2E,X         ; Record all eight material bits.
04:C3C6   8  16   STX $2C           ; Save the actor index.
04:C3C8   8  16   AND #$3F          ; Mask to six bits before doubling.
04:C3CA   8  16   ASL A
04:C3CB   8  16   XBA               ; Zero-extend the byte displacement into X.
04:C3CC   8  16   LDA #$00
04:C3CE   8  16   XBA
04:C3CF   8  16   TAX
04:C3D0   8  16   JSR ($C3E9,X)     ; Use the upper-handler table in program bank $04.
04:C3D3   8  16   BEQ $04:C3E3      ; Z set goes to the short miss return.
04:C3D5   8  16   LDX $2C
04:C3D7   8  16   LDA #$08
04:C3D9   8  16   ORA $2B,X
04:C3DB   8  16   STA $2B,X         ; Set bit 3 on an accepted upper contact.
04:C3DD   8  16   JSR $C241         ; Apply the coordinate policy.
04:C3E0   8  16   LDA #$01          ; Explicitly set the nonzero result on a hit.
04:C3E2   8  16   RTS
```

### 04:C3E3

Upper miss passes through the final Z flag.

```asm
; Source    M   X   Instruction       Interpretation
04:C3E3   8  16   LDX $2C           ; Recover the actor index.
04:C3E5   8  16   JSR $C241         ; A normal miss returns Z set. In restore mode stored Y determines Z.
04:C3E8   8  16   RTS               ; No explicit zero load occurs before returning.
```

### 04:C481

Upper classes $33 through $3D.

```asm
; Source    M   X   Instruction       Interpretation
04:C481   8  16   LDX $2C           ; Recover the actor for correction.
04:C483   8  16   LDA #$11
04:C485   8  16   SEC
04:C486   8  16   SBC $0E           ; Use 17 minus one-based local Y.
04:C488   8  16   CLC
04:C489   8  16   ADC $08,X
04:C48B   8  16   STA $08,X         ; Move integer Y down without changing the fraction.
04:C48D   8  16   LDA $09,X
04:C48F   8  16   ADC #$00
04:C491   8  16   STA $09,X         ; Add the low-byte carry to integer Y high.
04:C493   8  16   LDA #$01          ; Return a nonzero hit.
04:C495   8  16   RTS
```

### 04:C4B4

Upper class $11.

```asm
; Source    M   X   Instruction       Interpretation
04:C4B4   8  16   LDA #$63
04:C4B6   8  16   STA $1E           ; Set scratch $1E to $63.
04:C4B8   8  16   LDA #$00          ; Return zero, leaving the ceiling bit clear.
04:C4BA   8  16   RTS
```

### 04:C17B

Lower probes sample the center first and may try two corners.

```asm
; Source    M   X   Instruction       Interpretation
04:C17B  16  16   SEP #$20
04:C17D   8  16   LDY #$0004        ; Start with a four-pixel extension.
04:C180   8  16   LDA $1F2E
04:C183   8  16   BEQ $04:C188      ; Retain four unless $1F2E is nonzero, in which case use six.
04:C185   8  16   LDY #$0006
04:C188   8  16   LDA $2F,X
04:C18A   8  16   BEQ $04:C18F      ; A nonzero actor +$2F overrides the extension to zero.
04:C18C   8  16   LDY #$0000
04:C18F   8  16   TYA
04:C190   8  16   ORA #$80
04:C192   8  16   STA $08           ; Combine the extension with the center marker in bit 7.
04:C194   8  16   LDY $20,X
04:C196   8  16   LDA $0006,Y
04:C199   8  16   CLC
04:C19A   8  16   ADC $0008,Y
04:C19D   8  16   STA $2A,X         ; Store center Y plus the vertical half-extent.
04:C19F   8  16   LDA $0005,Y
04:C1A2   8  16   BIT $11,X
04:C1A4   8  16   BVC $04:C1A9      ; Mirror the center X according to facing bit 6.
04:C1A6   8  16   EOR #$FF
04:C1A8   8  16   INC A
04:C1A9   8  16   STA $29,X         ; Save center X for the first probe.
04:C1AB   8  16   JSR $C4F7         ; Test support under the center.
04:C1AE   8  16   BNE $04:C1E2      ; Z clear ends the pass before the corners.
04:C1B0   8  16   LDA $08
04:C1B2   8  16   AND #$7F
04:C1B4   8  16   STA $08           ; Clear only the center marker for the remaining probes.
04:C1B6   8  16   LDY $20,X
04:C1B8   8  16   LDA $0005,Y
04:C1BB   8  16   BIT $11,X
04:C1BD   8  16   BVC $04:C1C2      ; Rebuild the mirrored center.
04:C1BF   8  16   EOR #$FF
04:C1C1   8  16   INC A
04:C1C2   8  16   SEC
04:C1C3   8  16   SBC $0007,Y
04:C1C6   8  16   STA $29,X         ; Subtract the horizontal half-extent for lower left.
04:C1C8   8  16   JSR $C4F7         ; Try the left corner.
04:C1CB   8  16   BNE $04:C1E2      ; Z clear skips the right corner.
04:C1CD   8  16   LDY $20,X
04:C1CF   8  16   LDA $0005,Y
04:C1D2   8  16   BIT $11,X
04:C1D4   8  16   BVC $04:C1D9      ; Rebuild the mirrored center.
04:C1D6   8  16   EOR #$FF
04:C1D8   8  16   INC A
04:C1D9   8  16   CLC
04:C1DA   8  16   ADC $0007,Y
04:C1DD   8  16   STA $29,X         ; Add the horizontal half-extent for lower right.
04:C1DF   8  16   JSR $C4F7         ; Try the last corner.
04:C1E2   8  16   REP #$30          ; Restore word widths.
04:C1E4  16  16   RTS
```

### 04:C4F7

Preserve the geometric offset while extending the material sample. Only the handler result sets bit 2.

```asm
; Source    M   X   Instruction       Interpretation
04:C4F7   8  16   LDA $2A,X
04:C4F9   8  16   PHA               ; Preserve the original bottom offset.
04:C4FA   8  16   LDA $08
04:C4FC   8  16   AND #$7F
04:C4FE   8  16   CLC
04:C4FF   8  16   ADC $2A,X
04:C501   8  16   STA $2A,X         ; Temporarily extend it by the low seven bits of $08.
04:C503   8  16   JSR $BE62         ; Query material at that extended position.
04:C506   8  16   STA $2E,X         ; Expose the raw value to the actor.
04:C508   8  16   STA $18           ; Keep the attribute bits for the material helper.
04:C50A   8  16   AND #$3F          ; Multiply only the low six bits by two.
04:C50C   8  16   ASL A
04:C50D   8  16   XBA
04:C50E   8  16   LDA #$00
04:C510   8  16   XBA
04:C511   8  16   TAY
04:C512   8  16   STY $28           ; Store the zero-extended table displacement.
04:C514   8  16   STX $2C           ; Preserve the actor index.
04:C516   8  16   PLA
04:C517   8  16   STA $2A,X         ; Restore the geometric bottom offset.
04:C519   8  16   LDX $2C
04:C51B   8  16   LDA #$FB
04:C51D   8  16   AND $2B,X
04:C51F   8  16   STA $2B,X         ; Clear bit 2 before the handler.
04:C521   8  16   STZ $01           ; Prepare a zero high byte for scratch $00.
04:C523   8  16   STZ $03           ; Start the vertical offset high byte at zero.
04:C525   8  16   LDA $2A,X
04:C527   8  16   STA $02           ; Write the geometric offset's low byte.
04:C529   8  16   BPL $04:C52D      ; Nonnegative offsets remain zero-extended.
04:C52B   8  16   DEC $03           ; Supply $FF for a negative high byte.
04:C52D   8  16   LDY $05,X
04:C52F   8  16   STY $10           ; Preserve integer X.
04:C531   8  16   LDY $08,X
04:C533   8  16   STY $12           ; Preserve integer Y.
04:C535   8  16   LDX $28
04:C537   8  16   JSR ($C553,X)     ; Dispatch through the lower material table.
04:C53A   8  16   BEQ $04:C54D      ; A zero response goes to the short miss return.
04:C53C   8  16   LDX $2C
04:C53E   8  16   LDA #$04
04:C540   8  16   ORA $2B,X
04:C542   8  16   STA $2B,X         ; Set bit 2 on a nonzero response.
04:C544   8  16   JSR $C97C         ; Clear the two gated player work bytes.
04:C547   8  16   JSR $C241         ; Apply the coordinate policy.
04:C54A   8  16   LDA #$01          ; Force Z clear on a hit.
04:C54C   8  16   RTS
```

### 04:C54D

Lower miss shares the upper miss flag behavior.

```asm
; Source    M   X   Instruction       Interpretation
04:C54D   8  16   LDX $2C           ; Recover X for a possible coordinate restore.
04:C54F   8  16   JSR $C241         ; The restore helper supplies the final Z flag.
04:C552   8  16   RTS               ; Return without forcing a zero result.
```

### 04:C95C

Lower class $11 adds one eighth of a pixel and requests no probe extension.

```asm
; Source    M   X   Instruction       Interpretation
04:C95C   8  16   REP #$21          ; Use a word accumulator and clear carry.
04:C95E  16  16   LDX $2C
04:C960  16  16   LDA $07,X
04:C962  16  16   ADC #$0020
04:C965  16  16   STA $07,X         ; Add $20 to the low two coordinate bytes beginning with the Y fraction.
04:C967  16  16   SEP #$20
04:C969   8  16   LDA $09,X
04:C96B   8  16   ADC #$00
04:C96D   8  16   STA $09,X         ; Carry into the third coordinate byte.
04:C96F   8  16   SEP #$20
04:C971   8  16   LDA #$08
04:C973   8  16   STA $2F,X         ; Store a nonzero extension override for subsequent lower tests.
04:C975   8  16   LDA #$63
04:C977   8  16   STA $1E           ; Write $63 to scratch $1E as for the upper handler.
04:C979   8  16   LDA #$01          ; This direction reports a hit.
04:C97B   8  16   RTS
```

### 04:C97C

Post-contact handling checks the high bit of the player context.

```asm
; Source    M   X   Instruction       Interpretation
04:C97C   8  16   LDA $1F2E
04:C97F   8  16   BPL $04:C987      ; Skip the two clears if bit 7 of $1F2E is clear.
04:C981   8  16   STZ $0A51         ; Clear $0A51.
04:C984   8  16   STZ $0A52         ; Clear $0A52.
04:C987   8  16   RTS
```

### 04:C716

No-contact response shared by all three tables.

```asm
; Source    M   X   Instruction       Interpretation
04:C716   8  16   LDA #$00          ; Set Z with a byte result of zero.
04:C718   8  16   RTS
```

### 07:FEDE

A separate actor pass uses the coordinate-restore entry before deciding on velocity changes.

```asm
; Source    M   X   Instruction       Interpretation
07:FEDE   8   8   LDA $10
07:FEE0   8   8   TSB $11           ; OR the saved control byte into +$11.
07:FEE2   8   8   LDA #$01
07:FEE4   8   8   STA $2F           ; Request zero floor extension before the motion calls.
07:FEE6   8   8   JSL $02D636       ; Invoke the first motion helper.
07:FEEA   8   8   JSL $02D7C2       ; Integrate before checking the linked slot.
07:FEEE   8   8   REP #$10          ; Use a full slot offset in X.
07:FEF0   8  16   LDX $3E
07:FEF2   8  16   LDA $0000,X
07:FEF5   8  16   BEQ $07:FF61      ; A zero status takes the state-4 exit.
07:FEF7   8  16   LDA $0001,X
07:FEFA   8  16   CMP #$04
07:FEFC   8  16   BEQ $07:FF61      ; State 4 in the linked slot takes the same exit.
07:FEFE   8  16   SEP #$10          ; Narrow the index registers again.
07:FF00   8   8   JSL $04CB31       ; First eligibility call.
07:FF04   8   8   BNE $07:FF61      ; A nonzero result exits.
07:FF06   8   8   JSL $04CB74       ; Second eligibility call.
07:FF0A   8   8   BMI $07:FF61      ; A negative result exits.
07:FF0C   8   8   BEQ $07:FF12      ; Zero skips the mask clear.
07:FF0E   8   8   LDA #$0E
07:FF10   8   8   TRB $11           ; Otherwise clear bits $0E in +$11.
07:FF12   8   8   JSL $04C0E6       ; Request integer restoration after each probe.
07:FF16   8   8   LDA $2B
07:FF18   8   8   BIT #$03
07:FF1A   8   8   BNE $07:FF4B      ; Either side bit takes the secondary floor test.
07:FF1C   8   8   BIT #$04
07:FF1E   8   8   BNE $07:FF22      ; Floor alone selects the vertical response.
07:FF20   8   8   BRA $07:FF69      ; With neither side nor floor set, return without decrementing +$36.
```

### 07:FF4B

When a side bit is set the floor still has priority.

```asm
; Source    M   X   Instruction       Interpretation
07:FF4B   8   8   BIT #$04
07:FF4D   8   8   BNE $07:FF22      ; A simultaneous floor hit also selects the vertical response.
```

### 07:FF22

The vertical response has an extra conditional path on count eight.

```asm
; Source    M   X   Instruction       Interpretation
07:FF22   8   8   REP #$20
07:FF24  16   8   LDA $1C
07:FF26  16   8   EOR #$FFFF
07:FF29  16   8   INC A
07:FF2A  16   8   STA $1C           ; Negate the signed motion word modulo 65536.
07:FF2C  16   8   LDA $36
07:FF2E  16   8   AND #$00FF        ; Use only the low byte of +$36.
07:FF31  16   8   CMP #$0008
07:FF34  16   8   BNE $07:FF59      ; Counts other than eight skip the additional adjustments.
07:FF36  16   8   LDA $0B           ; This is still a word read of +$0B and +$0C.
07:FF38  16   8   BEQ $07:FF51      ; A zero word selects horizontal negation too.
07:FF3A  16   8   REP #$20
07:FF3C  16   8   LDA $1C
07:FF3E  16   8   LSR A
07:FF3F  16   8   STA $0000         ; Save the logically shifted half.
07:FF42  16   8   LSR A
07:FF43  16   8   CLC
07:FF44  16   8   ADC $0000
07:FF47  16   8   STA $1C           ; Store the sum of logical half and quarter. This is not a signed divide for negative words.
07:FF49  16   8   BRA $07:FF59      ; Join the byte countdown.
```

### 07:FF4F

A side-only hit negates the horizontal word. A second path enters at $FF51 with A already wide.

```asm
; Source    M   X   Instruction       Interpretation
07:FF4F   8   8   REP #$20          ; Select a word accumulator.
07:FF51  16   8   LDA $1A
07:FF53  16   8   EOR #$FFFF
07:FF56  16   8   INC A
07:FF57  16   8   STA $1A           ; Store the negated horizontal velocity.
07:FF59  16   8   SEP #$20          ; Both response paths return to byte arithmetic.
07:FF5B   8   8   DEC $36           ; Consume one count.
07:FF5D   8   8   BEQ $07:FF61      ; Zero takes the state-4 exit.
07:FF5F   8   8   BRA $07:FF69      ; Otherwise return.
```

### 07:FF61

State-4 exit. The earliest linked-slot checks enter with 16-bit indexes, normalized immediately here.

```asm
; Source    M   X   Instruction       Interpretation
07:FF61   8   8   SEP #$10          ; Ensure byte index registers on all paths.
07:FF63   8   8   LDA #$04
07:FF65   8   8   STA $01           ; Set actor state to four.
07:FF67   8   8   STZ $02           ; Clear the nested state.
07:FF69   8   8   RTS               ; Also used by the unchanged and continuing responses.
```

### 01:A861

Rebound restores the compact descriptor in word mode.

```asm
; Source    M   X   Instruction       Interpretation
01:A861  16  16   LDA #$B9EA        ; Load the data-bank offset of the compact record.
01:A864  16  16   STA $20           ; Install it for the support test at $01:A888.
01:A866  16  16   JMP $A9CB         ; The common exit normalizes widths.
```

### 01:A8D9

The final stationary phase changes the actor descriptor.

```asm
; Source    M   X   Instruction       Interpretation
01:A8D9   8   8   INC $02           ; Advance the phase offset twice.
01:A8DB   8   8   INC $02
01:A8DD   8   8   LDA #$F0
01:A8DF   8   8   STA $3A           ; Start the $F0 countdown.
01:A8E1   8   8   REP #$20          ; Select word mode before computing the descriptor.
01:A8E3  16   8   LDA $39
01:A8E5  16   8   AND #$000F        ; Keep four bits of the variant.
01:A8E8  16   8   ASL A
01:A8E9  16   8   STA $0002         ; Save twice the variant.
01:A8EC  16   8   ASL A
01:A8ED  16   8   ASL A
01:A8EE  16   8   CLC
01:A8EF  16   8   ADC $0002         ; Eight times the variant plus twice the variant gives the ten-byte stride.
01:A8F2  16   8   ADC #$BA08        ; Add the base offset. The preceding sum leaves carry clear.
01:A8F5  16   8   STA $20           ; Install $BA08 or $BA12 for variant zero or one.
01:A8F7  16   8   JMP $A9CB         ; Return through the common exit.
```

### 01:A8FA

Recheck lower contact during the stationary countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:A8FA   8   8   LDA $3A
01:A8FC   8   8   BEQ $01:A90D      ; An exhausted timer skips the probe.
01:A8FE   8   8   DEC $3A           ; Consume a tick before testing support.
01:A900   8   8   JSL $04C0F7       ; Use the grounded descriptor for this probe.
01:A904   8   8   LDA $2B
01:A906   8   8   BIT #$04
01:A908   8   8   BEQ $01:A90D      ; Loss of support exits to the break path.
01:A90A   8   8   JMP $A9CB         ; Keep the phase while supported.
```

## Sources

- `docs/parity/x3-frost-shield/README.md`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`
- `XSharp/Engine/Players/X3WeaponHitboxes.cs`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `XSharp/Engine/Collision/X3ProjectileTerrain.cs`

## Open questions

- Static control flow only. The usual data bank $06 is supported by the boot sequence and checked descriptor examples. No runtime state or object identity was captured for $07:FF12.
- The restoration mode is not a pure query. It saves only integer positions per call. Fractional movement, flags, material fields and other handler effects can survive. Nested calls may reuse scratch. The actual occurrence of a vertical miss at nonzero saved Y on the alternate path needs a trace.
- The midpoint matches PlayerTerrainMotion.ApplyMudResistance for ordinary nonwrapping coordinates with the same samples. That method tests three fixed Y offsets. The native service derives offsets from each descriptor. This is not evidence of equivalence across all shapes.
- The special wall and ceiling branches, individual slope formulas, map addressing and the wider effects of the bank-$07 actor helpers are outside this trace.
- The ordinary X3FrostShieldWeapon.Resolve path uses WorldCollider and GetCollisionBox returns GetHitbox. The detached charged branch alone calls X3ProjectileTerrain.Probe here. Check rebound and grounded support with separate terrain extents before inferring an in-game difference. The native +$05..+$09 tuple is distinct from the actor hitbox at +$00..+$03.
