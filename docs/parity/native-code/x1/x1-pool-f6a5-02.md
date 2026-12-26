# X1 — X1 upgraded Arm Buster waves, slot order and history readers

X1 USA v1.0 weapon $02 is created at runtime. The arm tier maps to request four, and the Buster firing helpers map request four to ID two. The positive-status primary increments the total count on admission and charged ownership on initialization. An independent muzzle $1D is optional. On the fifth eligible preparation visit the primary attempts subtype four then subtype two. The delays invert their launch order. The recorded arm-right and arm-left cases both initialize the main at step 210, the children in slots 2 and 3 at 215, and start motion for subtypes 0, 2 and 4 at 217, 220 and 223. Their first upward speeds are 1162, 202 and -202 subpixels per update. Each wave keeps a separate history page and releases its charged count only after retirement. A host should keep the weapon and reader pools separate from stage placement IDs.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$00 | 1 | Activation byte. Allocation tests the status and phase together. The ordinary scan tests only this byte. | `82:8343`, `81:93E8`, `81:9478`, `83:8BA1`, `80:D3FB`, `82:83A5` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$01 | 1 | Even primary phase in $83:899C. Initialization, active processing, impact, lethal contact and retirement use offsets 0, 2, 4, 6 and 8. | `83:898E`, `83:89A8`, `83:8A0F`, `83:8A1B`, `83:8B20`, `84:9EEE`, `84:9E9D`, `84:9E7F` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$02 | 1 | Step within the current phase. The main pulse begins at zero, children start at two, and retirement uses zero, two or four. | `83:89B2`, `83:8A24`, `83:86F1`, `83:8AF4`, `83:8B10`, `83:8B2E`, `83:8B44` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$03 | 1 | Preparation latch, then nested movement step zero, two or four. Cleared when the pulse splits. | `83:8A32`, `83:8A36`, `83:86F3`, `83:8A57`, `83:8A64`, `83:8A7F` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$04 | 3 | X in units of 1/256 pixel. Muzzle tracking and secondary creation write the integer word at +$05. Low fractions are retained. | `83:8B94`, `83:8BC1`, `83:8BC3`, `83:8C06`, `83:8B06` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$07 | 3 | Y in units of 1/256 pixel. The main pulse captures the integer height once. Launch adds the signed subtype displacement. | `83:89D7`, `83:8BBE`, `83:8A8C`, `83:8A8E`, `83:8C0C`, `83:8B0A` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$0A | 1 | Weapon ID $02 shared by all three waves. The optional muzzle ID $1D uses another weapon slot. | `80:D449`, `81:94BC`, `81:9D41`, `81:9D54`, `83:8BA9` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$0B | 1 | Subtype zero is the primary. Four and two are requested in that order. The even value is a direct byte offset for word rows. | `81:93EB`, `81:947B`, `83:89AC`, `83:89BC`, `83:89ED`, `83:8BB7`, `83:8A68`, `83:8A83`, `83:8B5B` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$0E | 1 | Submission marker. Initialization seeds $0E. Each update clears bit 7 before checking the prior remainder. | `80:D447`, `83:8A08`, `83:8A15`, `80:D423` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$0F | 1 | Marker tested before advancing preparation or impact. Set bit 7 ends the current wait. | `83:8A3E`, `83:8A40`, `83:8B1A`, `83:8B1C` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$11 | 1 | Attributes copied to secondary waves and readers. Word BIT at +$10 selects rightward launch when bit 6 is set. | `83:89CA`, `83:8BAF`, `83:8BB1`, `83:8BE2`, `83:8B88`, `83:8A9D` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$12 | 1 | Queue byte. The sign of the pre-motion upward speed selects 0 or 2. Nonzero produces bit $4000 in the history X word. | `83:89BA`, `83:8AB7`, `83:8ABD`, `83:8BFF`, `83:8C03` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$16 | 1 | Family $0E used with selectors nine, four and eight. | `83:8A06`, `83:8A3A`, `83:8A73`, `83:8B16` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$17 | 1 | The main post-step service consumes bit 7. Nonzero subtypes bypass it. | `83:8A0A`, `83:8995`, `84:8FDA`, `84:8FE0` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$1A | 2 | Horizontal speed, signed 8.8, fixed at +6 or -6 pixels per active movement visit. | `83:8AA4`, `83:8A9D` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$1C | 2 | Upward speed, signed 8.8. The mode switch replaces the word before applying acceleration. | `83:8A93`, `83:8AB7`, `83:8ACE`, `83:8AD2`, `83:8AE5`, `83:8AE9` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$1E | 2 | Vertical acceleration magnitude $C0 in the first byte and horizontal magnitude zero in the second. | `83:8A95`, `83:8A98`, `83:8AD8`, `83:8AEF` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$20 | 2 | Descriptor word $BE7D. At $86:BE7D the catalog identifies a centered box with radii nine. | `83:89E8`, `83:89EB` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$22 | 4 | Previous integer X and Y snapshots written only at the full dispatcher entry. | `80:D43B`, `80:D43D`, `80:D43F`, `80:D441` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$26 | 3 | Little-endian history address. The $7F bank and $B800 plus subtype offsets $0000, $0100 or $0200 select three independent pages. | `83:89F3`, `83:89F7`, `83:89FA`, `83:8A00`, `83:8BEB`, `83:8C08`, `83:8C0E`, `83:8B4F` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$30 | 1 | Damage inhibition. Seed two, clear at delay setup and increment on relevant contact and retirement paths. | `83:89AA`, `83:8BAC`, `83:8A66`, `83:8A21`, `83:8B12`, `84:9E8F`, `84:9EFB` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$31 | 2 | Offset $AAF3. The main post-step service uses bank $85 and indexes relative words by the low seven request bits. | `83:89E6`, `84:8FE5`, `84:8FFE`, `84:9000` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$33 | 4 | Contact X then Y, stored as integer words by the receiver path and used by impact and contact effects. | `84:9ED3`, `84:9ED9`, `83:8B04`, `83:8B08`, `84:A534`, `84:A539` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$38 | 1 | Reused byte timer. Initial stagger is 1, 4 or 7, subsequent mode lengths are eight and final retirement is 16. | `83:8A6F`, `83:8A78`, `83:8AB0`, `83:8AC6`, `83:8AD6`, `83:8ADD`, `83:8AED`, `83:8B48`, `83:8B54` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$39 | 1 | Oscillation mode. Zero subtracts vertical acceleration, one adds it. A switch still uses the old branch for that visit. | `83:8AAB`, `83:8AC2`, `83:8ACA`, `83:8AE1` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$3A | 1 | Next write offset into 64 four-byte records. The cursor advances modulo 256, including during impact and retirement. | `83:8A02`, `83:8BFA`, `83:8C17`, `83:8C1A`, `83:8C22`, `81:A187` |
| Weapon record at $1228 + $40*n, n from 0 to 7 | +$3C | 1 | Byte offset into the gun-origin pairs at $86:BE39, supplied only for the main pulse. | `81:941E`, `81:9496`, `83:8B6A`, `83:8B6C`, `83:8B78` |
| Player D=$0BA8 | +$33 | 1 | Weapon selection. Zero retains the Buster classification and permits the optional muzzle. | `81:94CE`, `81:9D3D` |
| Player D=$0BA8 | +$35 | 1 | Total shot count at $0BDD. Increment once for the main wave. Only its retirement decrements this count. | `81:93AB`, `81:93E6`, `81:9476`, `83:8B5F` |
| Player D=$0BA8 | +$57 | 1 | Held countdown. Once past the earlier tier, a post-decrement value of one can select the upgraded arm tier. | `81:98AE`, `81:98B2`, `81:98C7` |
| Player D=$0BA8 | +$59 | 1 | Pending request code. Tier one yields four. The firing helper shifts this right once and reads ID two. | `81:98A2`, `81:94A5`, `81:94B5`, `81:94B7`, `81:9428`, `81:94A2` |
| Player D=$0BA8 | +$5B | 1 | Charge tier used as a byte index into DBR:$BA71. | `81:98CE`, `81:989D`, `81:989F`, `81:98A9` |
| Player D=$0BA8 | +$7D | 1 | Charged ownership at $0C25. The main initialization and each successful secondary count separately. Each wave retirement decrements once. | `81:97C8`, `81:94AD`, `83:89DE`, `83:8BA4`, `83:8B62` |
| History reader at $0C98 + $20*n, n from 0 to 11 | +$0B | 1 | Reader variant three through zero. Its byte table entry determines the lag from the next write position. | `83:8BDD`, `81:A173`, `81:A182`, `81:A18B` |
| History reader at $0C98 + $20*n, n from 0 to 11 | +$0C | 2 | Parent wave slot address. Each active reader follows the live cursor at linked +$3A. | `83:8BE8`, `81:A185`, `81:A187` |
| History reader at $0C98 + $20*n, n from 0 to 11 | +$1A | 3 | Private page address. The spawner copies the low word. The reader supplies bank $7F and interprets negative X as release. | `83:8BED`, `81:A171`, `81:A193`, `81:A195`, `81:A1AD` |
| Low WRAM | $1F13 | 1 | Zero enables full weapon and reader passes. Nonzero positive-status records skip local control in the restricted passes. | `80:D233`, `80:D240`, `80:D41C`, `80:D479` |
| Low WRAM | $1F0D | 1 | Pending selected ID plus one, three for this primary. A prior nonzero value prevents firing. | `81:93B1`, `81:93CC`, `81:9443`, `81:945E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Full dispatch from an active slot. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Restricted dispatch skips the two old-position stores. |
| `80:F6A9` | `EB F6` | `80` | `80:F6EB` | `80:D44D` | ID $02 reads the third word of the bank-$80 weapon table. |
| `80:F6EC` | `8E 89 83` | encoded | `83:898E` | `80:F6EB` | Long call from the shared bridge. |
| `83:8998` | `CA 8F 84` | encoded | `84:8FCA` | `83:8997` | Subtype-zero post-step service. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Resubmit a marked positive slot without advancing its controller. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted player weapon scan. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Full player weapon scan. |
| `83:899C` | `A6 89` | `83` | `83:89A6` | `83:8990` | Primary phase $00. Prepare the slot. |
| `83:899E` | `15 8A` | `83` | `83:8A15` | `83:8990` | Primary phase $02. Check visibility and run preparation or flight. |
| `83:89A0` | `F4 8A` | `83` | `83:8AF4` | `83:8990` | Primary phase $04. Process the impact state. |
| `83:89A2` | `0D 8A` | `83` | `83:8A0D` | `83:8990` | Primary phase $06. Request an effect and resume the phase-two check. |
| `83:89A4` | `2E 8B` | `83` | `83:8B2E` | `83:8990` | Primary phase $08. Drain history and release. |
| `83:89CD` | `6A 8B` | `83` | `83:8B6A` | `83:89CC` | Prepare X and the initial Y displacement. |
| `83:89DA` | `25 8C` | `83` | `83:8C25` | `83:89D9` | Clear all history pages for the main slot. |
| `83:8A2E` | `32 8A` | `83` | `83:8A32` | `83:8A26` | Step zero holds the main pulse at the muzzle. |
| `83:8A30` | `57 8A` | `83` | `83:8A57` | `83:8A26` | Step two runs the wave-specific delay and flight. |
| `83:8A5C` | `62 8A` | `83` | `83:8A62` | `83:8A59` | Load the delay. The substep is already a byte offset. |
| `83:8A5E` | `78 8A` | `83` | `83:8A78` | `83:8A59` | Count down and launch. The substep is already a byte offset. |
| `83:8A60` | `B5 8A` | `83` | `83:8AB5` | `83:8A59` | Record and integrate. The substep is already a byte offset. |
| `83:8A12` | `1A A5 84` | encoded | `84:A51A` | `83:8A11` | Try to create a contact effect. |
| `83:8A2A` | `B4 80 82` | encoded | `82:80B4` | `83:8A29` | Refresh the submission marker. |
| `83:8A3B` | `07 8F 84` | encoded | `84:8F07` | `83:8A3A` | Start the preparation script. |
| `83:8A43` | `99 8B` | `83` | `83:8B99` | `83:8A42` | Request the two secondary waves. |
| `83:8A48` | `07 8F 84` | encoded | `84:8F07` | `83:8A47` | Select the wave script. |
| `83:8A4E` | `F1 86` | `83` | `83:86F1` | `83:8A4D` | Set step two and clear the nested step. |
| `83:8A51` | `EA 8E 84` | encoded | `84:8EEA` | `83:8A50` | Advance the preparation timer. |
| `83:8A55` | `6A 8B` | `83` | `83:8B6A` | `83:8A54` | Recompute X without writing Y. |
| `83:8A74` | `07 8F 84` | encoded | `84:8F07` | `83:8A73` | Restart selector four at delay setup. |
| `83:8AB3` | `CE 8B` | `83` | `83:8BCE` | `83:8AB2` | Allocate history readers. |
| `83:8AC0` | `F8 8B` | `83` | `83:8BF8` | `83:8ABF` | Save one pre-motion sample. |
| `83:8AD9` | `74 81 82` | encoded | `82:8174` | `83:8AD8` | Subtract acceleration before integrating. |
| `83:8AF0` | `B2 81 82` | encoded | `82:81B2` | `83:8AEF` | Add vertical acceleration before integrating. |
| `83:8AFE` | `02 8B` | `83` | `83:8B02` | `83:8AF6` | Impact step zero loads the saved contact point. |
| `83:8B00` | `1A 8B` | `83` | `83:8B1A` | `83:8AF6` | Impact step two waits on the current marker. |
| `83:8B33` | `39 8B` | `83` | `83:8B39` | `83:8B30` | Retirement step $00. Request a contact effect. |
| `83:8B35` | `42 8B` | `83` | `83:8B42` | `83:8B30` | Retirement step $02. Write the sentinel. |
| `83:8B37` | `54 8B` | `83` | `83:8B54` | `83:8B30` | Retirement step $04. Wait for the readers to drain. |
| `83:8AFA` | `B4 80 82` | encoded | `82:80B4` | `83:8AF9` | Check the impact position. |
| `83:8B17` | `07 8F 84` | encoded | `84:8F07` | `83:8B16` | Start selector eight. |
| `83:8B28` | `EA 8E 84` | encoded | `84:8EEA` | `83:8B27` | Advance the impact script. |
| `83:8B2C` | `1A 8C` | `83` | `83:8C1A` | `83:8B2B` | Advance the cursor without writing. |
| `83:8B3E` | `1A A5 84` | encoded | `84:A51A` | `83:8B3D` | Request the optional effect. |
| `83:8B52` | `1A 8C` | `83` | `83:8C1A` | `83:8B51` | Move past the sentinel. |
| `83:8B59` | `1A 8C` | `83` | `83:8C1A` | `83:8B58` | Advance during the remaining delay. |
| `83:8B66` | `A3 83 82` | encoded | `82:83A3` | `83:8B65` | Free this weapon. |
| `83:8B9C` | `3E 83 82` | encoded | `82:833E` | `83:8B9B` | Allocate an independent weapon record. |
| `83:8BD1` | `ED 82 82` | encoded | `82:82ED` | `83:8BD0` | Use the twelve-slot history-reader pool. |
| `80:D246` | `6D D4` | `80` | `80:D46D` | `80:D245` | Run the restricted reader pass. |
| `80:D24B` | `50 D4` | `80` | `80:D450` | `80:D24A` | Run the regular reader pass. |
| `80:D45D` | `96 D4` | `80` | `80:D496` | `80:D45C` | Process an active record. |
| `80:D47C` | `96 D4` | `80` | `80:D496` | `80:D47B` | Process a negative-status record. |
| `80:F777` | `7F F7` | `80` | `80:F77F` | `80:D4A0` | The first word in this separate ID table selects the history reader bridge. |
| `80:F780` | `63 A1 81` | encoded | `81:A163` | `80:F77F` | Enter reader ID zero. |
| `81:A179` | `07 8F 84` | encoded | `84:8F07` | `81:A178` | Set the reader selector on its first visit. |
| `81:A198` | `98 83 82` | encoded | `82:8398` | `81:A197` | Release a reader that observes a negative X word. |
| `81:A1B2` | `B4 80 82` | encoded | `82:80B4` | `81:A1B1` | Check the sampled position. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Direct-pose creation helper. |
| `81:84BA` | `A8 93` | `81` | `81:93A8` | `81:84B9` | Frame-adjusted creation helper. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Look for the primary. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Look for the primary on the direct-pose route. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Classify the pending shot. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Use the same classifier. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Try the optional muzzle. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Try the same muzzle from the direct route. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Request a second weapon slot independently. |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Enter the player pass. |
| `81:8291` | `C8 97` | `81` | `81:97C8` | `81:8290` | Apply the native charge gate. |
| `81:983E` | `80 98` | `81` | `81:9880` | `81:9837` | Charge phase $04 handles continued holding and release. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Test player-state exclusions before release. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | High-bit entry with low offset zero routes to the impact response. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | High-bit entry with low offset two routes to retirement. |
| `84:A520` | `D3 82 82` | encoded | `82:82D3` | `84:A51F` | Search the separate 31-slot effect pool. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Active player phase two leads to the action dispatcher. |
| `81:82A1` | `E9 82` | `81` | `81:82E9` | `81:829E` | Action zero reaches the direct-pose path. |
| `81:82A7` | `81 84` | `81` | `81:8481` | `81:829E` | Action $06 reaches the pose-plus-marker path. |
| `81:82F0` | `1B 83` | `81` | `81:831B` | `81:82EB` | The second action-zero word selects the contact gate. |
| `81:8488` | `A2 84` | `81` | `81:84A2` | `81:8483` | Action six, substep two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3F3

Visit all eight player weapon slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228 and use the slot address as D.
80:D3F8  16   8   TCD
80:D3F9  16   8   SEP #$30          ; Reset both widths to bytes each iteration.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip slots whose activation byte is zero.
80:D3FF   8   8   JSR $D439         ; Use the full dispatcher including the position snapshot.
80:D402   8   8   REP #$21          ; Widen A and clear carry before advancing D by $40.
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428        ; Stop at $1428 exclusive. A later newly allocated slot can run in this pass. An earlier slot must wait.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Apply the restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; A zero status still skips the slot.
80:D41C   8   8   BPL $80:D423      ; A positive status bypasses control logic.
80:D41E   8   8   JSR $D443         ; Negative status enters after the snapshot stores.
80:D421   8   8   BRA $80:D42B      ; Join the stride after updating.
```

### 80:D439

Save previous coordinates and dispatch by weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Keep previous integer X and Y at +$22 and +$24 on the full path.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24
80:D443  16   8   SEP #$20          ; The restricted call enters this SEP with byte registers. The full call reaches it with M16 X8.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D449   8   8   LDA $0A           ; Read the local weapon ID. This table has no stage placement family.
80:D44B   8   8   ASL A             ; Double ID $02 to byte offset $04.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; The indexed jump uses the word at $80:F6A5 + $04 in the program bank, preserving the scanner return.
```

### 80:F6EB

Call the handler for weapon ID $02.

```asm
; Source    M   X   Instruction       Interpretation
80:F6EB   8   8   JSL $83898E       ; The three-byte operand supplies bank $83. D stays on the current weapon slot.
80:F6EF   8   8   RTS               ; Return to the full or restricted scanner after the long call.
```

### 83:898E

Dispatch by phase and then recheck the subtype.

```asm
; Source    M   X   Instruction       Interpretation
83:898E   8   8   LDX $01           ; Index by the current phase byte, already a byte offset.
83:8990   8   8   JSR ($899C,X)     ; Call through one of five words in program bank $83.
83:8993   8   8   LDA $0B           ; Read the subtype after the handler returns.
83:8995   8   8   BNE $83:899B      ; Every nonzero subtype skips the common post-step call.
83:8997   8   8   JSL $848FCA       ; Only a zero subtype reaches this service.
83:899B   8   8   RTL
```

### 80:D423

Handle a positive status and advance the restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Positive status submits an existing record only if its marker bit 7 is still set.
80:D427   8   8   JSL $8280B4       ; Recheck the camera window without executing the weapon.
80:D42B   8   8   REP #$21          ; All paths join the stride.
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428        ; The restricted scan has the same eight slots.
80:D434  16   8   BCC $80:D415
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 82:833E

Search for one free weapon record.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228. The allocator widens both A and indexes.
82:8343  16  16   LDA $0000,X       ; Both the activation and phase bytes must be zero together.
82:8346  16  16   BEQ $82:833B      ; Branch with M16 X16 to the common success exit.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Check each of the eight records in order.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; A full pool returns 1 with Z clear and 16-bit indexes.
82:8357   8  16   RTL
```

### 82:833B

Return the free slot offset in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while preserving X16. The caller still owns activation.
82:833D   8  16   RTL
```

### 80:D233

Choose the player weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero selects the full scan.
80:D238   8   8   JSR $D410         ; A nonzero $1F13 restricts control updates by status sign.
80:D23B   8   8   BRA $80:D240      ; Both scans resume at the next pool selector.
```

### 80:D23D

Invoke the ordinary weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; A newly active weapon can be initialized in this pass.
```

### 80:801B

Establish the startup data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Startup installs DBR $86. The absolute indexed tables below use this mapping. The indexed control transfers instead use their program banks.
```

### 83:89A6

Initialize a main pulse or a secondary wave.

```asm
; Source    M   X   Instruction       Interpretation
83:89A6   8   8   LDA #$02
83:89A8   8   8   STA $01
83:89AA   8   8   STA $30           ; Seed both phase and +$30 to two.
83:89AC   8   8   LDA $0B
83:89AE   8   8   BEQ $83:89B4      ; Main subtype zero skips the secondary step assignment. A clear +$02 leads to preparation.
83:89B0   8   8   LDA #$02
83:89B2   8   8   STA $02           ; Secondary waves begin at step $02 and keep their inherited integer position and facing.
83:89B4   8   8   LDA #$FF
83:89B6   8   8   STA $10
83:89B8   8   8   STZ $18
83:89BA   8   8   STZ $12
83:89BC   8   8   LDA $0B
83:89BE   8   8   BNE $83:89E1      ; Only the main slot initializes the muzzle and all three history pages.
83:89C0   8   8   LDX $1F7A
83:89C3   8   8   LDA $0BB9
83:89C6   8   8   AND #$70
83:89C8   8   8   ORA #$06
83:89CA   8   8   STA $11           ; Keep player bits $70 and set $06.
83:89CC   8   8   JSR $8B6A         ; Use the pose index to write integer X and a signed Y offset in scratch.
83:89CF   8   8   REP #$21
83:89D1  16   8   LDA $0BB0
83:89D4  16   8   ADC $0002
83:89D7  16   8   STA $08           ; Set integer Y once from player Y plus the offset.
83:89D9  16   8   JSR $8C25         ; Enter the history reset helper with M16 X8.
83:89DC  16   8   SEP #$20
83:89DE   8   8   INC $0C25         ; Count the primary on initialization. Secondaries are counted when reserved.
83:89E1   8   8   REP #$20
83:89E3  16   8   LDA #$AAF3
83:89E6  16   8   STA $31           ; Store $AAF3 as a word. The subtype-zero post-step service supplies data bank $85 for this pointer.
83:89E8  16   8   LDA #$BE7D
83:89EB  16   8   STA $20           ; Store the descriptor offset $BE7D. The local phase code does not dereference it.
83:89ED  16   8   LDA $0B
83:89EF  16   8   AND #$00FF        ; Treat subtype as a byte even though the load is wide.
83:89F2  16   8   TAX
83:89F3  16   8   LDA #$B800
83:89F6  16   8   CLC
83:89F7  16   8   ADC $BE93,X       ; Use subtype $00, $02 or $04 as a byte offset into the bank-$86 word table. Add to $B800.
83:89FA  16   8   STA $26
83:89FC  16   8   SEP #$20
83:89FE   8   8   LDA #$7F
83:8A00   8   8   STA $28           ; Set bank byte $7F to complete the long history pointer at +$26.
83:8A02   8   8   STZ $3A           ; The history cursor starts at byte offset zero.
83:8A04   8   8   LDA #$0E
83:8A06   8   8   STA $16
83:8A08   8   8   STA $0E           ; Seed +$0E to $0E, permitting the first phase-two update before a window result exists.
83:8A0A   8   8   STZ $17           ; Clear the post-step request byte.
83:8A0C   8   8   RTS
```

### 83:8B6A

Update muzzle X and compute the signed Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
83:8B6A   8   8   LDX $3C           ; Use the byte offset in +$3C directly. The caller doubles a pose index.
83:8B6C   8   8   LDA $BE39,X       ; Each pair at DBR:$BE39 contains unsigned X magnitude then signed Y displacement.
83:8B6F   8   8   STA $0000
83:8B72   8   8   STZ $0001         ; Zero-extend horizontal magnitude and start with a clear Y high byte.
83:8B75   8   8   STZ $0003
83:8B78   8   8   LDA $BE3A,X
83:8B7B   8   8   STA $0002
83:8B7E   8   8   BPL $83:8B83      ; A negative Y byte fills scratch $0003 with $FF.
83:8B80   8   8   DEC $0003
83:8B83   8   8   REP #$20
83:8B85  16   8   LDA $0000
83:8B88  16   8   BIT $10           ; BIT in word mode puts bit 6 of +$11 into V.
83:8B8A  16   8   BVS $83:8B90      ; Set direction keeps the positive displacement. Otherwise negate it.
83:8B8C  16   8   EOR #$FFFF
83:8B8F  16   8   INC A
83:8B90  16   8   CLC
83:8B91  16   8   ADC $0BAD
83:8B94  16   8   STA $05           ; Store player X plus the signed magnitude. The helper itself never writes slot Y.
83:8B96  16   8   SEP #$20
83:8B98   8   8   RTS
```

### 83:8C25

Prime all three 256-byte history pages.

```asm
; Source    M   X   Instruction       Interpretation
83:8C25  16   8   REP #$10
83:8C27  16  16   LDX #$02FC        ; Start at byte offset $02FC, with M16 X16.
83:8C2A  16  16   LDA #$7F00
83:8C2D  16  16   STA $7FB800,X     ; Write two $7F00 words per four-byte entry.
83:8C31  16  16   STA $7FB802,X
83:8C35  16  16   DEX
83:8C36  16  16   DEX
83:8C37  16  16   DEX
83:8C38  16  16   DEX
83:8C39  16  16   BPL $83:8C2D      ; Step backward by four through zero, covering $7F:B800..BAFF.
83:8C3B  16  16   SEP #$10          ; Return with M16 X8 for the initialization caller.
83:8C3D  16   8   RTS
```

### 83:8A0D

Recover from the phase-six effect request.

```asm
; Source    M   X   Instruction       Interpretation
83:8A0D   8   8   LDA #$02
83:8A0F   8   8   STA $01           ; Restore phase two before attempting the optional effect.
83:8A11   8   8   JSL $84A51A       ; Continue into the common marker test whether or not the effect slot was available.
```

### 83:8A15

Test the previous submission marker.

```asm
; Source    M   X   Instruction       Interpretation
83:8A15   8   8   LDA $0E
83:8A17   8   8   BNE $83:8A24      ; The dispatcher has cleared bit 7. A nonzero remainder permits an active update.
83:8A19   8   8   LDA #$08
83:8A1B   8   8   STA $01           ; Zero goes to primary phase eight.
83:8A1D   8   8   LDA #$02
83:8A1F   8   8   STA $02           ; Choose retirement step two, increment +$30 and return without moving or submitting.
83:8A21   8   8   INC $30
83:8A23   8   8   RTS
```

### 83:8A24

Choose preparation or wave movement.

```asm
; Source    M   X   Instruction       Interpretation
83:8A24   8   8   LDX $02
83:8A26   8   8   JSR ($8A2E,X)     ; Use the even byte offset in +$02.
83:8A29   8   8   JSL $8280B4       ; Test the resulting position after the selected handler and before the subtype-zero post-step.
83:8A2D   8   8   RTS
```

### 83:8A32

Prepare the main pulse and split on an existing negative marker.

```asm
; Source    M   X   Instruction       Interpretation
83:8A32   8   8   LDX $03
83:8A34   8   8   BNE $83:8A3E      ; A nonzero latch skips script initialization.
83:8A36   8   8   INC $03
83:8A38   8   8   LDA #$09
83:8A3A   8   8   JSL $848F07       ; Start selector nine. Its first two unmarked durations are two visits each.
83:8A3E   8   8   LDA $0F
83:8A40   8   8   BPL $83:8A50      ; Test before ticking. Four unmarked visits tick the script. The fifth preparation visit sees the marker already set.
83:8A42   8   8   JSR $8B99         ; Request up to two more weapon slots. This path does not demand a successful pair.
83:8A45   8   8   LDA #$04
83:8A47   8   8   JSL $848F07       ; Choose selector four for the main pulse.
83:8A4B   8   8   LDA #$02
83:8A4D   8   8   JMP $86F1         ; Store step two and clear its nested step. Delay setup is deferred until another active visit.
```

### 83:8A50

Track horizontal muzzle motion while preparing.

```asm
; Source    M   X   Instruction       Interpretation
83:8A50   8   8   JSL $848EEA       ; Tick after the marker test.
83:8A54   8   8   JMP $8B6A         ; Recompute X from the current player X. The Y displacement recalculation affects scratch only.
```

### 83:86F1

Enter the next step.

```asm
; Source    M   X   Instruction       Interpretation
83:86F1   8   8   STA $02           ; A=2 from $83:8A4D. Clear the preparation latch now used as a nested step.
83:86F3   8   8   STZ $03
83:86F5   8   8   RTS
```

### 83:8A57

Dispatch by the nested movement step.

```asm
; Source    M   X   Instruction       Interpretation
83:8A57   8   8   LDX $03
83:8A59   8   8   JMP ($8A5C,X)     ; Offsets zero, two and four select delay setup, countdown and sustained flight.
```

### 83:8A62

Load a staggered delay before the first movement.

```asm
; Source    M   X   Instruction       Interpretation
83:8A62   8   8   LDA #$02
83:8A64   8   8   STA $03           ; Choose substep two.
83:8A66   8   8   STZ $30           ; Clear +$30 only at delay initialization.
83:8A68   8   8   LDA $0B
83:8A6A   8   8   LSR A             ; Use subtype divided by two to index the byte table.
83:8A6B   8   8   TAX
83:8A6C   8   8   LDA $BE99,X       ; At DBR $86, $BE99..$BE9B are 1, 4 and 7 for subtypes zero, two and four.
83:8A6F   8   8   STA $38
83:8A71   8   8   LDA #$04
83:8A73   8   8   JSL $848F07       ; Install selector four. This visit does not decrement the delay.
83:8A77   8   8   RTS
```

### 83:8A78

Count down on later eligible visits.

```asm
; Source    M   X   Instruction       Interpretation
83:8A78   8   8   DEC $38
83:8A7A   8   8   BEQ $83:8A7D      ; The first, fourth or seventh countdown visit respectively falls through to motion on reaching zero.
83:8A7C   8   8   RTS
```

### 83:8A7D

Seed flight from the subtype tables.

```asm
; Source    M   X   Instruction       Interpretation
83:8A7D   8   8   LDA #$04
83:8A7F   8   8   STA $03           ; Store the sustained-flight substep.
83:8A81   8   8   REP #$21          ; Clear carry before adding the signed Y offset.
83:8A83  16   8   LDA $0B
83:8A85  16   8   AND #$00FF
83:8A88  16   8   TAX
83:8A89  16   8   LDA $BE8D,X       ; Subtype is the direct byte offset into three word rows. Offsets are 0, -12 and +12 pixels.
83:8A8C  16   8   ADC $08
83:8A8E  16   8   STA $08
83:8A90  16   8   LDA $BE81,X       ; Initial upward speeds are $054A, $018A and $FE76.
83:8A93  16   8   STA $1C
83:8A95  16   8   LDA #$00C0
83:8A98  16   8   STA $1E           ; Store $00C0. This sets upward acceleration magnitude 192 and horizontal acceleration zero.
83:8A9A  16   8   LDA #$0600
83:8A9D  16   8   BIT $10           ; A word BIT tests direction in bit 6 of +$11.
83:8A9F  16   8   BVS $83:8AA4
83:8AA1  16   8   LDA #$FA00
83:8AA4  16   8   STA $1A           ; Store +1536 for set facing or -1536 for clear, six pixels per movement visit.
83:8AA6  16   8   SEP #$20
83:8AA8   8   8   LDA $BE87,X       ; Initial mode/count pairs are 0/8, 0/3 and 1/5 at DBR:$BE87, stride two.
83:8AAB   8   8   STA $39
83:8AAD   8   8   LDA $BE88,X
83:8AB0   8   8   STA $38
83:8AB2   8   8   JSR $8BCE         ; Request four history readers. Allocation failure does not prevent the first sample or movement.
```

### 83:8AB5

Record the pre-motion position, then use mode zero.

```asm
; Source    M   X   Instruction       Interpretation
83:8AB5   8   8   LDX #$00
83:8AB7   8   8   LDA $1D
83:8AB9   8   8   BPL $83:8ABD      ; Nonnegative upward speed selects queue zero. Negative speed selects offset two.
83:8ABB   8   8   LDX #$02
83:8ABD   8   8   STX $12
83:8ABF   8   8   JSR $8BF8         ; Record the queue and integer position before changing either speed.
83:8AC2   8   8   LDX $39
83:8AC4   8   8   BNE $83:8ADD      ; Mode one takes the other countdown.
83:8AC6   8   8   DEC $38
83:8AC8   8   8   BNE $83:8AD8      ; On a nonzero count, subtract acceleration and move.
83:8ACA   8   8   INC $39           ; At zero switch to mode one and seed upward speed $FAB6, or -1354.
83:8ACC   8   8   LDA #$B6
83:8ACE   8   8   STA $1C
83:8AD0   8   8   LDA #$FA
83:8AD2   8   8   STA $1D
83:8AD4   8   8   LDA #$08
83:8AD6   8   8   STA $38           ; Reload eight. The next visit uses the new mode.
83:8AD8   8   8   JSL $828174       ; This visit still subtracts 192 before moving. The transition speed is -1546.
83:8ADC   8   8   RTS
```

### 83:8ADD

Use mode one and reverse after its countdown.

```asm
; Source    M   X   Instruction       Interpretation
83:8ADD   8   8   DEC $38
83:8ADF   8   8   BNE $83:8AEF      ; When the counter remains nonzero, keep adding acceleration.
83:8AE1   8   8   STZ $39           ; At zero switch back to mode zero and seed $054A, or +1354.
83:8AE3   8   8   LDA #$4A
83:8AE5   8   8   STA $1C
83:8AE7   8   8   LDA #$05
83:8AE9   8   8   STA $1D
83:8AEB   8   8   LDA #$08
83:8AED   8   8   STA $38           ; Reset the mode counter to eight.
83:8AEF   8   8   JSL $8281B2       ; This visit still adds 192, reaching +1546 on the transition.
83:8AF3   8   8   RTS
```

### 83:8AF4

Dispatch impact processing.

```asm
; Source    M   X   Instruction       Interpretation
83:8AF4   8   8   LDX $02
83:8AF6   8   8   JSR ($8AFE,X)     ; Index by even step at +$02.
83:8AF9   8   8   JSL $8280B4       ; Submit after the step, including the visit that selected retirement.
83:8AFD   8   8   RTS
```

### 83:8B02

Move to the saved contact point and wait for the marker.

```asm
; Source    M   X   Instruction       Interpretation
83:8B02   8   8   REP #$20
83:8B04  16   8   LDA $33
83:8B06  16   8   STA $05           ; Use the saved X and Y words for the contact position.
83:8B08  16   8   LDA $35
83:8B0A  16   8   STA $08
83:8B0C  16   8   SEP #$20
83:8B0E   8   8   LDA #$02
83:8B10   8   8   STA $02           ; Set impact step two and increment +$30.
83:8B12   8   8   INC $30
83:8B14   8   8   LDA #$08
83:8B16   8   8   JSL $848F07       ; Install selector eight before the first marker test.
83:8B1A   8   8   LDA $0F
83:8B1C   8   8   BPL $83:8B27      ; Nonnegative markers tick and advance the history cursor. Three three-visit durations precede the terminal marker.
83:8B1E   8   8   LDA #$08
83:8B20   8   8   STA $01           ; On impact visit ten under uninterrupted updates, select phase eight.
83:8B22   8   8   LDA #$02
83:8B24   8   8   STA $02           ; Enter retirement at step two, bypassing step zero.
83:8B26   8   8   RTS
```

### 83:8B27

Advance impact without writing another position.

```asm
; Source    M   X   Instruction       Interpretation
83:8B27   8   8   JSL $848EEA       ; Tick only after a nonnegative test.
83:8B2B   8   8   JMP $8C1A         ; Advance the ring by four bytes.
```

### 83:8B2E

Dispatch retirement by step.

```asm
; Source    M   X   Instruction       Interpretation
83:8B2E   8   8   LDX $02
83:8B30   8   8   JMP ($8B33,X)     ; Select an optional effect, sentinel setup or countdown using the local word table.
```

### 83:8B39

Attempt one optional effect.

```asm
; Source    M   X   Instruction       Interpretation
83:8B39   8   8   LDA #$02
83:8B3B   8   8   STA $02           ; Advance to step two before attempting allocation. A failure does not retry here.
83:8B3D   8   8   JSL $84A51A
83:8B41   8   8   RTS
```

### 83:8B42

Mark the current history entry as invalid.

```asm
; Source    M   X   Instruction       Interpretation
83:8B42   8   8   LDA #$04
83:8B44   8   8   STA $02
83:8B46   8   8   LDA #$10
83:8B48   8   8   STA $38           ; Seed 16. This visit does not consume the first count.
83:8B4A   8   8   LDY $3A
83:8B4C   8   8   INY               ; Choose the high byte of the current X word.
83:8B4D   8   8   LDA #$FF
83:8B4F   8   8   STA [$26],Y       ; Write $FF to set the sign bit tested by the readers.
83:8B51   8   8   JMP $8C1A         ; Advance the head by four immediately.
```

### 83:8B54

Count down 16 later visits.

```asm
; Source    M   X   Instruction       Interpretation
83:8B54   8   8   DEC $38
83:8B56   8   8   BEQ $83:8B5B      ; On zero release without another cursor advance.
```

### 83:8B58

Advance the drain head.

```asm
; Source    M   X   Instruction       Interpretation
83:8B58   8   8   JMP $8C1A         ; Fifteen nonfinal visits advance by four bytes each.
```

### 83:8B5B

Balance allocation counters and free this wave.

```asm
; Source    M   X   Instruction       Interpretation
83:8B5B   8   8   LDA $0B
83:8B5D   8   8   BNE $83:8B62      ; A secondary skips the main-shot decrement.
83:8B5F   8   8   DEC $0BDD         ; Only subtype zero decrements $0BDD.
83:8B62   8   8   DEC $0C25         ; Every counted wave decrements $0C25.
83:8B65   8   8   JSL $8283A3       ; Clear the slot header, step word, marker word and +$2C word.
83:8B69   8   8   RTS
```

### 82:83A3

Release a weapon header.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear both activation and phase for reuse.
82:83A7  16   8   STZ $02           ; Clear +$02 and +$03. The next main wave depends on a zero step.
82:83A9  16   8   STZ $0E           ; Clear +$0E and +$0F.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. Subtype and positional fractions survive this helper.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 83:8B99

Try to reserve two wave slots in descending order.

```asm
; Source    M   X   Instruction       Interpretation
83:8B99   8   8   LDY #$01          ; Start with Y=1. The allocator preserves Y and returns X16.
83:8B9B   8   8   JSL $82833E       ; A repeated call arrives with X16. The allocator widens both registers before testing the free word.
```

### 83:8B9F

Commit each successful wave without rollback.

```asm
; Source    M   X   Instruction       Interpretation
83:8B9F   8  16   BNE $83:8BCB      ; Stop on the first failure. If just one slot was free, subtype four survives alone beside the main pulse.
83:8BA1   8  16   INC $0000,X       ; Activate this slot and increment $0C25 once.
83:8BA4   8  16   INC $0C25
83:8BA7   8  16   LDA #$02
83:8BA9   8  16   STA $000A,X       ; Reuse weapon ID $02 and seed +$30 to two.
83:8BAC   8  16   STA $0030,X
83:8BAF   8  16   LDA $11
83:8BB1   8  16   STA $0011,X       ; Copy the parent attributes including facing.
83:8BB4   8  16   TYA
83:8BB5   8  16   INC A
83:8BB6   8  16   ASL A
83:8BB7   8  16   STA $000B,X       ; Subtype is 2*(Y+1), giving four first and two second.
83:8BBA   8  16   REP #$20
83:8BBC  16  16   LDA $08
83:8BBE  16  16   STA $0008,X       ; Copy both integer coordinates. No fractional bytes or pose index are copied.
83:8BC1  16  16   LDA $05
83:8BC3  16  16   STA $0005,X
83:8BC6  16  16   SEP #$20
83:8BC8   8  16   DEY
83:8BC9   8  16   BPL $83:8B9B      ; Y is now wide. Retry while nonnegative, then restore byte indexes.
83:8BCB   8  16   SEP #$10
83:8BCD   8   8   RTS
```

### 83:8BCE

Request independent history readers.

```asm
; Source    M   X   Instruction       Interpretation
83:8BCE   8   8   LDY #$03          ; Start at reader index three and count down to zero.
83:8BD0   8   8   JSL $8282ED       ; The first call has byte indexes. Repeated calls enter with X16 and the allocator normalizes both widths.
```

### 83:8BD4

Give each reader a wave address and history offset.

```asm
; Source    M   X   Instruction       Interpretation
83:8BD4   8  16   BNE $83:8BF5      ; Stop on the first failure without releasing earlier readers or changing wave motion.
83:8BD6   8  16   INC $0000,X
83:8BD9   8  16   STZ $000A,X       ; Set ID zero in the $0C98 pool.
83:8BDC   8  16   TYA
83:8BDD   8  16   STA $000B,X       ; Reader variants are three, two, one and zero in allocation order.
83:8BE0   8  16   LDA $11
83:8BE2   8  16   STA $0011,X       ; Copy the wave attributes.
83:8BE5   8  16   REP #$20
83:8BE7  16  16   TDC
83:8BE8  16  16   STA $000C,X       ; Link +$0C to this wave D, used later to fetch the moving head.
83:8BEB  16  16   LDA $26
83:8BED  16  16   STA $001A,X       ; Copy the history base word into +$1A. The reader supplies bank $7F separately.
83:8BF0  16  16   SEP #$20
83:8BF2   8  16   DEY
83:8BF3   8  16   BPL $83:8BD0      ; The nonnegative Y loop can create up to four readers.
83:8BF5   8  16   SEP #$10
83:8BF7   8   8   RTS
```

### 83:8BF8

Write one sample into the wave history ring.

```asm
; Source    M   X   Instruction       Interpretation
83:8BF8   8   8   REP #$20
83:8BFA  16   8   LDY $3A           ; Read the current byte cursor with byte indexes.
83:8BFC  16   8   LDA #$0000
83:8BFF  16   8   LDX $12
83:8C01  16   8   BEQ $83:8C06      ; Queue offset zero stores plain X. Otherwise add bit $4000 by OR.
83:8C03  16   8   LDA #$4000
83:8C06  16   8   ORA $05
83:8C08  16   8   STA [$26],Y       ; Write the word through the long pointer +$26..+$28 at the current cursor.
83:8C0A  16   8   INY
83:8C0B  16   8   INY
83:8C0C  16   8   LDA $08
83:8C0E  16   8   STA [$26],Y       ; Write whole-pixel Y two bytes later.
83:8C10  16   8   INY
83:8C11  16   8   INY
83:8C12  16   8   SEP #$20
83:8C14   8   8   TYA
83:8C15   8   8   AND #$FF
83:8C17   8   8   STA $3A           ; Store the next cursor modulo 256. A page holds 64 four-byte samples.
83:8C19   8   8   RTS
```

### 83:8C1A

Advance a ring without replacing positions.

```asm
; Source    M   X   Instruction       Interpretation
83:8C1A   8   8   LDA $3A           ; Four byte-width increments wrap naturally.
83:8C1C   8   8   INC A
83:8C1D   8   8   INC A
83:8C1E   8   8   INC A
83:8C1F   8   8   INC A
83:8C20   8   8   AND #$FF
83:8C22   8   8   STA $3A           ; Used during impact and while draining after the sentinel.
83:8C24   8   8   RTS
```

### 82:82ED

Find a reader in the separate $0C98 pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30
82:82EF  16  16   LDX #$0C98        ; Twelve $20-byte slots end at $0E18 exclusive.
82:82F2  16  16   LDA $0000,X
82:82F5  16  16   BEQ $82:833B      ; The same Z-set exit returns X16 on success.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18
82:8300  16  16   BCC $82:82F2
82:8302  16  16   SEP #$20
82:8304   8  16   LDA #$01          ; Failure returns one and leaves existing records untouched.
82:8306   8  16   RTL
```

### 80:D240

Choose the reader pass after weapon updates.

```asm
; Source    M   X   Instruction       Interpretation
80:D240   8   8   LDX $1F13
80:D243   8   8   BEQ $80:D24A      ; The same global condition selects the reader pass.
80:D245   8   8   JSR $D46D         ; The restricted scanner updates negative status slots only.
80:D248   8   8   BRA $80:D24D
```

### 80:D24A

Scan all active readers after the weapons.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450         ; A reader can initialize after its wave writes a sample during this pass.
```

### 80:D450

Visit all twelve reader-pool records.

```asm
; Source    M   X   Instruction       Interpretation
80:D450   8   8   REP #$20
80:D452  16   8   LDA #$0C98        ; Start with the lowest reader slot.
80:D455  16   8   TCD
80:D456  16   8   SEP #$30
80:D458   8   8   LDA $00
80:D45A   8   8   BEQ $80:D45F      ; Skip zero activation.
80:D45C   8   8   JSR $D496
80:D45F   8   8   REP #$21
80:D461  16   8   TDC
80:D462  16   8   ADC #$0020
80:D465  16   8   CMP #$0E18        ; Use the same $20 stride and exclusive bound as the allocator.
80:D468  16   8   BCC $80:D455
80:D46A  16   8   SEP #$30
80:D46C   8   8   RTS
```

### 80:D46D

Restrict reader updates by activation sign.

```asm
; Source    M   X   Instruction       Interpretation
80:D46D   8   8   REP #$20
80:D46F  16   8   LDA #$0C98
80:D472  16   8   TCD
80:D473  16   8   SEP #$30
80:D475   8   8   LDA $00
80:D477   8   8   BEQ $80:D488      ; Skip zero status.
80:D479   8   8   BPL $80:D480      ; A positive reader status takes the marker-only path.
80:D47B   8   8   JSR $D496         ; Negative status still executes the controller.
80:D47E   8   8   BRA $80:D488
```

### 80:D480

Keep the restricted reader stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D480   8   8   LDA $0E
80:D482   8   8   BPL $80:D488      ; Positive readers only submit when their old marker has bit 7 set.
80:D484   8   8   JSL $8280B4
80:D488   8   8   REP #$21
80:D48A  16   8   TDC
80:D48B  16   8   ADC #$0020
80:D48E  16   8   CMP #$0E18        ; Stop at $0E18 exclusive.
80:D491  16   8   BCC $80:D472
80:D493  16   8   SEP #$30
80:D495   8   8   RTS
```

### 80:D496

Dispatch by reader-pool ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D496   8   8   SEP #$20
80:D498   8   8   LDA #$80
80:D49A   8   8   TRB $0E           ; Clear the previous high marker bit.
80:D49C   8   8   LDA $0A
80:D49E   8   8   ASL A
80:D49F   8   8   TAX
80:D4A0   8   8   JMP ($F777,X)     ; ID zero reads the first program-bank word at $80:F777.
```

### 80:F77F

Enter the reader in bank $81.

```asm
; Source    M   X   Instruction       Interpretation
80:F77F   8   8   JSL $81A163       ; The long call preserves the current reader direct page.
80:F783   8   8   RTS
```

### 81:A163

Prepare each reader without consuming a sample.

```asm
; Source    M   X   Instruction       Interpretation
81:A163   8   8   LDX $01
81:A165   8   8   BNE $81:A17D      ; An initialized reader skips directly to the ring lookup.
81:A167   8   8   INC $01           ; Set the reader phase to one.
81:A169   8   8   STZ $18
81:A16B   8   8   LDA #$0E
81:A16D   8   8   STA $16
81:A16F   8   8   LDA #$7F
81:A171   8   8   STA $1C           ; Complete the long pointer at +$1A with bank $7F.
81:A173   8   8   LDX $0B
81:A175   8   8   LDA $BDCF,X       ; With DBR $86 the four selectors at $BDCF are 5, 5, 6 and 7.
81:A178   8   8   JSL $848F07
81:A17C   8   8   RTL               ; The first visit returns before following the link.
```

### 81:A17D

Read relative to the current producer head.

```asm
; Source    M   X   Instruction       Interpretation
81:A17D   8   8   REP #$10
81:A17F   8  16   LDA #$00
81:A181   8  16   XBA               ; Clear the hidden accumulator high byte before transferring a byte variant to wide Y.
81:A182   8  16   LDA $0B
81:A184   8  16   TAY
81:A185   8  16   LDX $0C           ; Load the producer address from +$0C.
81:A187   8  16   LDA $003A,X       ; Read the current wave cursor at +$3A after the weapon scan.
81:A18A   8  16   SEC
81:A18B   8  16   SBC $BDD3,Y       ; Subtract offsets 8, 16, 24 or 28 for reader variants zero through three, modulo 256.
81:A18E   8  16   TAY
81:A18F   8  16   REP #$20
81:A191  16  16   SEP #$10          ; Truncate the index to one byte while retaining a word accumulator.
81:A193  16   8   LDA [$1A],Y       ; Read X and its two high flags from the private wave page.
81:A195  16   8   BPL $81:A19B
81:A197  16   8   JML $828398       ; A negative word is the drain sentinel. Free this reader immediately.
```

### 81:A19B

Restore the sampled position and queue.

```asm
; Source    M   X   Instruction       Interpretation
81:A19B  16   8   LDX #$00
81:A19D  16   8   BIT #$4000        ; Bit $4000 selects queue offset two. It is independent of the retirement bit.
81:A1A0  16   8   BEQ $81:A1A4
81:A1A2  16   8   LDX #$02
81:A1A4  16   8   STX $12
81:A1A6  16   8   AND #$1FFF        ; Keep the low thirteen X bits only.
81:A1A9  16   8   STA $05
81:A1AB  16   8   INY
81:A1AC  16   8   INY
81:A1AD  16   8   LDA [$1A],Y       ; Read Y two bytes after X.
81:A1AF  16   8   STA $08
81:A1B1  16   8   JML $8280B4       ; Tail-call the window check with M16 X8.
```

### 81:8327

Example direct-pose route into weapon creation.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331      ; A pending shot enters without the button-edge check.
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40
81:832F   8   8   BEQ $81:8339      ; Otherwise require bit 6 of +$3B.
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; Use the base adjusted by +$73.
```

### 81:84AD

Example pose-plus-frame route.

```asm
; Source    M   X   Instruction       Interpretation
81:84AD   8   8   LDA $59
81:84AF   8   8   BNE $81:84B7      ; The pending shot bypasses the edge requirement here too.
81:84B1   8   8   LDA $3B
81:84B3   8   8   BIT #$40
81:84B5   8   8   BEQ $81:84BC
81:84B7   8   8   LDA #$01          ; Pass base one. The helper combines it with the player marker low nibble.
81:84B9   8   8   JSR $93A8
```

### 81:93A8

Gate the pose-adjusted weapon request.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Preserve the supplied pose base in scratch.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Abort when the current count has reached its limit.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; An outstanding $1F0D also blocks the request.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Selection eight has an additional +$7D check.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Look for a free weapon header. Both outcomes widen X.
```

### 81:93C4

Commit the frame-adjusted weapon after classification.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full pool goes directly to the shared exit.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; The classifier can reject the shot before activation.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Write ID plus one to $1F0D. For ID two this is three.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0      ; An optional control request does not select the weapon ID.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero +$3D aborts before the activation byte.
81:93E6   8  16   INC $35           ; Increment the player count, then the slot activation byte.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X       ; Force main subtype zero before trying the muzzle slot.
81:93EE   8  16   JSR $9D3D
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; A zero entry skips pose assignment. The reviewed ID-two entry at DBR:$BB22 is one.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07       ; Set the player selector before reading its updated low marker nibble.
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store twice the adjusted pose index as the gun table byte offset.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10          ; The pool path returns with X16. Earlier guard failures can enter with X8. SEP normalizes both.
81:9428   8   8   STZ $59           ; Clear the pending shot on the common exit.
81:942A   8   8   RTS
```

### 81:942B

Gate the direct-pose request.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Keep the supplied pose base at $0000.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Apply the same weapon-count limit.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; An outstanding request prevents another reservation.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Selection eight also tests +$7D.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Request the same eight-slot allocator and receive X16.
```

### 81:9456

Commit the direct-pose weapon.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Abort before activation if no record is available.
81:9458   8  16   JSR $94A5
81:945B   8  16   BEQ $81:94A0      ; A rejected classification also aborts.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Record ID plus one before the remaining gates.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; An active +$3D skips the commit.
81:9476   8  16   INC $35
81:9478   8  16   INC $0000,X       ; Mark the slot active.
81:947B   8  16   STZ $000B,X       ; Clear the subtype and try to allocate an independent muzzle.
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; Test the per-request pose flag.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Write twice the supplied pose base without adding a marker nibble.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10          ; Early guard exits also reach this SEP with X8.
81:94A2   8   8   STZ $59           ; Clear the pending shot.
81:94A4   8   8   RTS
```

### 81:94A5

Check pending-shot eligibility.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Codes zero and one go directly to classification.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Other codes, including four, require +$7D clear.
81:94B1   8  16   LDA #$00          ; Return A=0 and Z set on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Translate the pending code to the local weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Keep the full free-slot address in Y while X indexes the class table.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; For pending code four, the table index is two.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X       ; At DBR $86, $BA78 contains $02. The successful allocator returned a zero word before reducing A to byte width.
81:94BC   8  16   STA $000A,Y       ; Write the selected ID into the candidate slot before committing activation.
81:94BF   8  16   BNE $81:94CE      ; The nonzero ID skips the ID-zero substitution.
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; With player selection zero keep this Buster ID. Other selections enter separate weapon-energy processing.
```

### 81:952F

Return the selected ID and slot.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Load the candidate ID from the slot.
81:9532   8  16   TYX               ; Restore the nonzero slot offset in X. TYX determines the success Z flag here.
81:9533   8  16   SEP #$20          ; Return A8 X16 to the firing helper.
81:9535   8  16   RTS
```

### 81:9D3D

Request a separate muzzle weapon only for the unselected Buster route.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Nonzero weapon selection exits.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Only ID $02 takes the extra slot path.
81:9D48   8  16   PHX               ; Preserve the main slot across the second search.
81:9D49   8  16   JSL $82833E
81:9D4D   8  16   BNE $81:9D57      ; A failed search leaves the primary active and skips the muzzle.
81:9D4F   8  16   INC $0000,X
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; The optional muzzle uses ID $1D. It consumes a weapon slot before the later wave split.
81:9D57   8  16   PLX               ; Restore the main slot on either allocator result.
81:9D58   8  16   RTS
```

### 80:D22C

Run player logic before weapon scans.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; The ordinary player pass can create the primary and muzzle before $80:D233 chooses a weapon pass.
80:D230   8   8   STZ $0BD4
```

### 81:812E

Establish the player base.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30
81:8132   8   8   PEA $0BA8         ; The player direct page is $0BA8. Thus +$35 and +$7D alias $0BDD and $0C25.
81:8135   8   8   PLD
```

### 81:8290

Invoke the charge controller.

```asm
; Source    M   X   Instruction       Interpretation
81:8290   8   8   JSR $97C8         ; Read charged ownership before processing the charge state.
```

### 81:97C8

Distinguish charged ownership from total shot count.

```asm
; Source    M   X   Instruction       Interpretation
81:97C8   8   8   LDA $7D
81:97CA   8   8   BNE $81:97F8      ; A nonzero +$7D returns before advancing the charge state.
81:97CC   8   8   LDA $27
81:97CE   8   8   BEQ $81:97F8      ; Zero player health also returns.
81:97D0   8   8   LDA $1F99
81:97D3   8   8   BIT #$02
81:97D5   8   8   BNE $81:97DB      ; The upgrade bit bypasses this selected-weapon check.
81:97D7   8   8   LDA $33
81:97D9   8   8   BNE $81:97E4
81:97DB   8   8   LDA $7C
81:97DD   8   8   BNE $81:97E4
81:97DF   8   8   LDA $1F23
81:97E2   8   8   BEQ $81:97F9      ; An eligible player with $1F23 clear continues into the later charge processing.
81:97E4   8   8   BIT $87
81:97E6   8   8   BVC $81:97F2
81:97E8   8   8   LDA #$40
81:97EA   8   8   TRB $87
81:97EC   8   8   LDA #$17
81:97EE   8   8   JSL $8088CD
81:97F2   8   8   STZ $58           ; The cancellation path resets charge state and tier.
81:97F4   8   8   STZ $5B
81:97F6   8   8   STZ $5A
81:97F8   8   8   RTS
```

### 81:9835

Dispatch by the even charge phase.

```asm
; Source    M   X   Instruction       Interpretation
81:9835   8   8   LDX $58
81:9837   8   8   JMP ($983A,X)     ; The fully held state is offset four in the player program bank.
```

### 81:9880

Map an eligible release to a pending firing code.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held bit 6 goes to the countdown. Clear processes a release.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD
81:9890   8   8   JSR $98D5
81:9893   8   8   BEQ $81:98A4      ; A disallowed player state skips the mapping.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; Ordinarily charged ownership remains zero here.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; At DBR $86 tier one indexes $BA72 and yields code four. This code is mapped again during firing.
81:98A2   8   8   STA $59           ; Write +$59 before clearing the charge stage.
81:98A4   8   8   STZ $58
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B           ; Clear the old tier after mapping.
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 81:98AE

Select the arm tier from the held countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; A zero counter cannot underflow here.
81:98B2   8   8   DEC $57
81:98B4   8   8   LDY #$00
81:98B6   8   8   LDX #$02
81:98B8   8   8   CMP #$50
81:98BA   8   8   BEQ $81:98CE      ; The prior value $50 chooses tier two.
81:98BC   8   8   LDA $1F99
81:98BF   8   8   BIT #$02
81:98C1   8   8   BEQ $81:98D4      ; Bit $02 at $1F99 must be set to choose the arm tier.
81:98C3   8   8   LDY #$04
81:98C5   8   8   LDX #$01
81:98C7   8   8   LDA $57
81:98C9   8   8   CMP #$01
81:98CB   8   8   BEQ $81:98CE      ; The decremented counter reaching one selects X=1, Y=4.
81:98CD   8   8   RTS
```

### 81:98CE

Store the chosen tier.

```asm
; Source    M   X   Instruction       Interpretation
81:98CE   8   8   STX $5B           ; The upgraded tier supplies the eventual $BA71 index one.
81:98D0   8   8   STX $5A
81:98D2   8   8   STY $82
81:98D4   8   8   RTS
```

### 81:98D5

Return Z set for a disallowed release state.

```asm
; Source    M   X   Instruction       Interpretation
81:98D5   8   8   LDA $02           ; Compare player +$02 against $0E, $16, $18, $22, $2E, $36 and $42.
81:98D7   8   8   CMP #$0E
81:98D9   8   8   BEQ $81:98F1
81:98DB   8   8   CMP #$16
81:98DD   8   8   BEQ $81:98F1
81:98DF   8   8   CMP #$18
81:98E1   8   8   BEQ $81:98F1
81:98E3   8   8   CMP #$22
81:98E5   8   8   BEQ $81:98F1
81:98E7   8   8   CMP #$2E
81:98E9   8   8   BEQ $81:98F1
81:98EB   8   8   CMP #$36
81:98ED   8   8   BEQ $81:98F1
81:98EF   8   8   CMP #$42
81:98F1   8   8   RTS               ; The caller skips the pending-code lookup on equality.
```

### 84:9E10

Use the weapon ID as the receiver damage column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; X16 holds the weapon slot while D belongs to the receiver.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; With DBR $86, add the weapon ID to the row offset selected by receiver +$28.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the weapon ID. All three waves share column two.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y
84:9E43   8  16   BPL $84:9E53      ; Nonnegative entries use ordinary damage. Negative values select special handling.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Mask bit 7 and use the result as a byte offset in the local service table.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Schedule retirement on a nonlethal ordinary hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; ID two bypasses the $19/$1A-specific branch.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y
84:9E71   8  16   BMI $84:9E94      ; A negative or zero remaining health takes the lethal branch.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; A positive remainder writes phase eight and clears both step bytes.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; The independent muzzle ID $1D skips the +$30 increment. The wave takes it.
84:9E8F   8  16   INC $0030,X
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Resume flight via phase six after a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write phase six without resetting the in-flight step.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark the receiver state after both ordinary damage paths.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Check the weapon horizontal speed for the contact direction.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Resolve zero horizontal speed by relative position.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Use weapon integer X and receiver X when speed gives no direction.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Write the contact point into the weapon.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Resolve the contact words in scratch while the slot index is saved.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Copy contact X to weapon +$33 and Y to +$35.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30          ; Restore byte registers for the outer caller.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA
84:9EE4   8   8   RTL
```

### 84:9EE9

Use phase four for the first special reaction.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Store phase four and clear the step to load impact coordinates.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Only the separate muzzle avoids this increment.
84:9EFB   8  16   INC $0030,X
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005         ; Signal the special reaction before returning.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Use phase eight for the other special reaction.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; This path writes phase only. It does not clear the step bytes.
84:9F13   8  16   RTS
```

### 84:A51A

Attempt the optional contact effect in another pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A51A   8   8   PHP
84:A51B   8   8   SEP #$20
84:A51D   8   8   REP #$10
84:A51F   8  16   JSL $8282D3       ; The $1928 pool search is independent of weapon and reader capacity.
84:A523   8  16   BNE $84:A542      ; Failure goes directly to status restoration.
84:A525   8  16   INC $0000,X
84:A528   8  16   LDA #$09
84:A52A   8  16   STA $000A,X       ; Use effect ID $09 and subtype one.
84:A52D   8  16   LDA #$01
84:A52F   8  16   STA $000B,X
84:A532   8  16   REP #$20
84:A534  16  16   LDA $33
84:A536  16  16   STA $0005,X       ; Copy contact X and Y from +$33 and +$35.
84:A539  16  16   LDA $35
84:A53B  16  16   STA $0008,X
84:A53E  16  16   TDC
84:A53F  16  16   STA $001A,X       ; Link the effect to this weapon through its +$1A word.
84:A542  16  16   PLP               ; Both M8 failure and M16 success restore saved byte widths.
```

### 84:A543

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
84:A543   8   8   RTL               ; The weapon continues regardless of contact-effect availability.
```

### 84:8FDA

Follow a pending request of the subtype-zero service.

```asm
; Source    M   X   Instruction       Interpretation
84:8FDA   8   8   LDA $17
84:8FDC   8   8   BPL $84:8FC8      ; The routine has already selected byte registers. Bit 7 clear skips the pointer work.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Consume the request bit.
84:8FE2   8   8   PEA $8685
84:8FE5   8   8   PLB               ; Install DBR $85. The stacked $86 is available for restoration.
84:8FE6   8   8   REP #$30
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF
84:8FED  16  16   ASL A
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X
84:8FF3  16  16   STA $0000
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF
84:8FFB  16  16   ASL A             ; Double the low seven bits for a relative word index.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Read the offset through +$31 and add its base $AAF3. Further processing is outside this review.
84:9000  16  16   ADC $31
84:9002  16  16   TAX
```

### 81:8160

Select the player phase.

```asm
; Source    M   X   Instruction       Interpretation
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; The program bank supplies the two phase words at $81:819A.
```

### 81:8258

Gate the active player path.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C      ; Zero or negative $1F23 continues to the ordinary active update.
81:825D   8   8   BMI $81:826C
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C      ; The alternate jump requires a live player and the preceding conditions.
81:8269   8   8   JMP $96DC
```

### 81:826C

Advance the active player before charging.

```asm
; Source    M   X   Instruction       Interpretation
81:826C   8   8   LDA $6B
81:826E   8   8   BEQ $81:8287      ; With no countdown, skip the marker adjustment.
81:8270   8   8   LDA $0B9C
81:8273   8   8   AND #$01
81:8275   8   8   STA $0E
81:8277   8   8   LDA $02
81:8279   8   8   CMP #$18
81:827B   8   8   BEQ $81:8287      ; Action $18 bypasses the decrement.
81:827D   8   8   DEC $6B
81:827F   8   8   BNE $81:8287
81:8281   8   8   LDA #$01
81:8283   8   8   STA $0E
81:8285   8   8   STZ $30
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D      ; Skip decrementing a zero timer.
81:828B   8   8   DEC $56
81:828D   8   8   JSR $A058
```

### 81:8293

Select the current action after charging.

```asm
; Source    M   X   Instruction       Interpretation
81:8293   8   8   JSR $9712
81:8296   8   8   JSR $9789
81:8299   8   8   JSR $9A66
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; The two illustrated actions enter distinct shooting helpers.
```

### 81:82E9

Select an action-zero substep.

```asm
; Source    M   X   Instruction       Interpretation
81:82E9   8   8   LDX $03
81:82EB   8   8   JMP ($82EE,X)     ; Substep two reaches the grounded shot test.
```

### 81:831B

Require the contact bit before the grounded shot check.

```asm
; Source    M   X   Instruction       Interpretation
81:831B   8   8   JSR $9E45
81:831E   8   8   LDA $5E
81:8320   8   8   BIT #$04
81:8322   8   8   BNE $81:8327      ; Bit 2 of +$5E permits the shot test at $81:8327.
81:8324   8   8   JMP $9658
```

### 81:8481

Select an action-six substep.

```asm
; Source    M   X   Instruction       Interpretation
81:8481   8   8   LDX $03
81:8483   8   8   JMP ($8486,X)     ; Substep two reaches the shot test after the local flag checks.
```

### 81:84A2

Reach the jumping shot test.

```asm
; Source    M   X   Instruction       Interpretation
81:84A2   8   8   LDA $1F9E
81:84A5   8   8   BPL $81:84AD      ; Both short branches converge on $81:84AD.
81:84A7   8   8   BIT #$01
81:84A9   8   8   BNE $81:84AD
81:84AB   8   8   STA $1E
```

### 81:9831

Respect the input lock before dispatching charge.

```asm
; Source    M   X   Instruction       Interpretation
81:9831   8   8   LDA $6E
81:9833   8   8   BNE $81:97F8      ; A nonzero lock returns through $81:97F8.
```

## Sources

- `docs/parity/x1-arm-buster-source.json`
- `docs/parity/x1-charge-admission-source.json`
- `docs/parity/x1-charge-admission.md`
- `XSharpShared/Engine/Players/X1/X1ArmBusterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs`
- `XSharp.Tests/X1ArmBusterTests.cs`
- `XSharp.Tests/Fixtures/Armor/x1-arm-capture.json`
- `XSharp.Tests/Fixtures/Armor/x1-arm-shots.csv`
- `XSharp.Tests/Fixtures/Armor/x1-arm-trail-capture.json`
- `XSharp.Tests/Fixtures/Armor/x1-arm-trails.csv`

## Open questions

- The full 688-byte controller span and both source receipts were checked against this image. The retained BSNESv115+ shot data supports the listed timings. No new emulator run or managed tests were performed. The main and reader masks, pose and motion rows use the startup DBR $86 mapping. The service at $84:8FCA temporarily selects $85 for its relative words.
- The supplied captures do not settle exhausted pools or a newly allocated lower slot. With only one free weapon record at split, subtype four is the only secondary. With one reader record free, variant three alone reads the oldest lag of 28 bytes. X1ArmBusterWeapon checks weapon capacity and tracks four reader positions internally. Its behavior under contention for the twelve original reader slots requires separate validation.
- With ordinary uninterrupted scans, a reader sees the negative sentinel after one, three, five or six countdown advances for offsets 8, 16, 24 or 28. The wave survives the full 16-count delay. Phase-eight step zero therefore needs 18 visits including the effect attempt and sentinel. A phase-four reflection takes ten impact visits and 17 more from retirement step two. The host test uses these two boundaries.
- The admission listing follows selected player actions and the base Buster path. Other weapon energy paths, receiver-specific row choices and external service internals are outside this review. The bridge was the only exact long call to the entry. Indirect alternate callers remain possible.
