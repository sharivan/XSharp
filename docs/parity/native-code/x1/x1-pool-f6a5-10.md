# X1 — Charged Homing Torpedo launch, target selection and steering

Static X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. ID $10 is local to the $F6A5 weapon directory and has no direct placement family. Player selector 2 and request 4 yield ID $10. The ordinary request yields $07. The primary charged shot activates up to four more $10 records with spread parameters +2, -2, +1, -1, stopping at the first miss. Each samples the player and searches independently. Flight begins on initialization. Steering first runs on update 16 and changes heading by at most one of 32 sectors per update. The initial spread uses a separate index for acceleration magnitude. Acceleration and movement precede the velocity cap. Entry uses byte A and indexes. The allocator returns word indexes and both coordinate and speed arithmetic use word A.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon slot | +$01 | 1 | Primary even offset. 0 initializes, 2 flies, 4 releases, 6 and 8 share impact and release. | `83:995D`, `83:996E`, `83:9B3F`, `83:9B4F` |
| Weapon slot | +$04 | 3 | Horizontal fraction followed by a pixel word. Launch replaces only the integer word. | `83:99B8`, `82:8211`, `82:821E` |
| Weapon slot | +$07 | 3 | Vertical fraction followed by a pixel word. Positive speed decreases Y. | `83:99C1`, `82:8227`, `82:823A` |
| Weapon slot | +$0A | 1 | Local weapon ID $10 shared by all five projectiles. | `81:952C`, `83:9B63`, `80:D449` |
| Weapon slot | +$0B | 1 | Signed spread parameter. Zero is the emitter. Siblings are +2, -2, +1 and -1 in allocation order. | `81:9521`, `83:9A23`, `83:9B6C` |
| Weapon slot | +$0C | 2 | Target address in the actor pool. Only the high byte is tested and invalidation clears it alone. | `83:99DB`, `83:9095`, `83:9A75`, `83:9110` |
| Weapon slot | +$0E | 1 | Presentation status. Zero after motion triggers immediate release. | `80:D447`, `82:80D6`, `83:9B3C` |
| Weapon slot | +$10 | 1 | Set to $FF. Word BIT also samples bit 6 of adjacent +$11. | `83:9988`, `83:99AC` |
| Weapon slot | +$11 | 1 | Player flags masked to $70 and ORed with 6. Heading uses bit 6 before the code clears it. | `83:997E`, `83:99EC`, `83:9A10` |
| Weapon slot | +$16 | 1 | Script family $93. | `83:998C` |
| Weapon slot | +$17 | 1 | High bit requests setup. Remaining bits select a relative word in bank $85. | `84:8FDC`, `84:8FE0`, `84:8FFB`, `84:8FFE` |
| Weapon slot | +$18 | 1 | An even selector shared with ordinary torpedoes. Prefer 14 descending to 0. | `83:91A9`, `83:91C1`, `83:91CE` |
| Weapon slot | +$1A | 2 | Signed 8.8 X speed. Initialization discards the temporary four-pixel speed. | `83:99CD`, `83:99E2`, `83:9A34`, `82:820F` |
| Weapon slot | +$1C | 2 | Signed 8.8 upward speed. Velocity limits take effect after movement. | `83:9A39`, `82:8225`, `83:9B32` |
| Weapon slot | +$1E | 2 | Unsigned Y then X acceleration in 1/256 pixel units. Heading selects signs. | `83:9A9D`, `83:9AB2`, `82:81B6`, `82:81C0` |
| Weapon slot | +$20 | 2 | Collision descriptor word $BFA4 in bank $86. | `83:99D4` |
| Weapon slot | +$22 | 4 | Pre-update integer X and Y snapshots when dispatched normally. | `80:D43D`, `80:D441` |
| Weapon slot | +$30 | 1 | Cleared on initialization. | `83:9980` |
| Weapon slot | +$31 | 2 | Pointer word $ACA5 used as both table base and relative address origin in bank $85. | `83:99D9`, `84:8FFE`, `84:9000` |
| Weapon slot | +$33 | 4 | Two pixel words copied to X and Y by the shared impact path. | `83:9B41`, `83:9B45` |
| Weapon slot | +$37 | 1 | Heading sector 0..31. Starts at 8 right or 24 left plus the variant. Drives the quadrant and the threefold speed limit. | `83:99F4`, `83:9A02`, `83:9A49`, `83:90F9`, `83:9113` |
| Weapon slot | +$38 | 1 | Steering countdown. Effective preload 16, then 1. Initial acquisition is independent. | `83:9A17`, `83:9A6D`, `83:9A73` |
| Weapon slot | +$39 | 2 | Current best unsigned distance score. Reset to $FFFF per scan. | `83:904C`, `83:908F`, `83:9093` |
| Weapon slot | +$3B | 1 | Motion index. Starts at base plus four times the variant. The tracking caller overwrites the raw bearing with the new heading. | `83:9A2A`, `83:9A85`, `83:90E2`, `83:9A7E` |
| Weapon slot | +$3C | 1 | Muzzle byte offset supplied by the firing path and copied to each child. | `81:941E`, `81:9496`, `83:998E`, `83:9B74` |
| Weapon slot | +$3D | 1 | Current directional script selector. Also indexes the effect displacements. | `83:9A08`, `83:9A4F`, `83:9103`, `83:914B` |
| Weapon slot | +$3E | 1 | Effect countdown. Starts at 5 plus variant, so attempts first occur on visits 5, 7, 3, 6, 4 for emitter then children. Reload is 3. | `83:9A1B`, `83:9A42`, `83:9A62`, `83:9A68` |
| Player at $0BA8 | +$33 | 2 | Weapon selector. Low byte $02 with a zero high byte indexes the first special energy word. | `81:94D4`, `81:951A`, `81:951C` |
| Player at $0BA8 | +$35 | 1 | Live weapon count at $0BDD. Check quota before the emitter only. Add one per sibling, subtract one on each release. | `81:93AB`, `81:9476`, `83:9B6F`, `83:9B4F` |
| Player at $0BA8 | +$59 | 1 | Request 4 adds the charged cost and nine to the ordinary ID. | `81:94F3`, `81:94F8`, `81:9515` |
| Player at $0BA8 | +$67 | 1 | Unsigned quota for the initial player request. | `81:93AD`, `81:943F` |
| Actor at $0E68 + $40*n | +$0E | 1 | Acquisition requires presentation. A stored lock can remain valid without it. | `83:9058`, `83:905B` |
| Actor at $0E68 + $40*n | +$27 | 1 | Require nonzero low seven health bits during both acquisition and validation. | `83:905D`, `83:90B8` |
| Actor at $0E68 + $40*n | +$28 | 1 | A nonzero receiver is required when choosing a new target. | `83:9064` |
| Actor at $0E68 + $40*n | +$30 | 1 | Nonzero rejects both a candidate and a previously stored target. | `83:9069`, `83:90BF` |
| Low RAM | $0000 | 8 | Four word coordinates for scoring and steering. Reused for two velocity bounds. | `83:9072`, `83:907D`, `80:CEB8`, `84:A0A3`, `83:9122`, `83:912D` |
| Low RAM | $1F87 | 2 | Selector 2 energy. Whole-point test precedes the saturating $0080 and $0280 debits. | `81:94D6`, `81:94D9`, `81:94ED`, `81:950F` |
| Data bank $86 | $BE39 | 68 | 34 launch pairs, unsigned X magnitude and signed Y byte. | `83:9990`, `83:999C` |
| Data bank $86 | $EE37 | 128 | 32 signed X and upward Y word pairs. The left-facing +2 variant also indexes the following pair at $EEB7 without wrapping. It equals pair zero. | `83:9A31`, `83:9A36`, `83:9A8C`, `83:9AA1` |
| Data bank $86 | $BEB0 | 32 | Script selector per heading during turns. Identical byte values to the initial sibling table at $BF84. | `83:90FC`, `83:9A4C` |
| Data bank $86 | $BED4 | 8 | Masks $80 through $01 mapping +$18 divided by two to a bit. | `83:91AD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6C5` | `31 F7` | `80` | `80:F731` | `80:D44D` | The bank $80 word for weapon ID $10. |
| `80:F732` | `5D 99 83` | encoded | `83:995D` | `80:F731` | JSL target encoded in three bytes. |
| `83:9962` | `6C 99` | `83` | `83:996C` | `83:995F` | Initialize and immediately fly. |
| `83:9964` | `62 9A` | `83` | `83:9A62` | `83:995F` | Continue flight. |
| `83:9966` | `4F 9B` | `83` | `83:9B4F` | `83:995F` | Release directly. |
| `83:9968` | `3F 9B` | `83` | `83:9B3F` | `83:995F` | Impact then release. |
| `83:996A` | `3F 9B` | `83` | `83:9B3F` | `83:995F` | Alias of phase 6. |
| `83:9971` | `7D 91 83` | encoded | `83:917D` | `83:9970` | Shared selector scan. |
| `83:9A0B` | `07 8F 84` | encoded | `84:8F07` | `83:9A0A` | Initial script selection. |
| `83:9A52` | `07 8F 84` | encoded | `84:8F07` | `83:9A51` | Child-specific script. |
| `83:9A56` | `CA 8F 84` | encoded | `84:8FCA` | `83:9A55` | Script-dependent setup. |
| `83:9A5C` | `CA 8F 84` | encoded | `84:8FCA` | `83:9A5B` | Base shot setup. |
| `83:9B59` | `3E 83 82` | encoded | `82:833E` | `83:9B58` | First-free weapon slot. |
| `83:9134` | `D3 82 82` | encoded | `82:82D3` | `83:9133` | First-free small effect slot. |
| `83:9088` | `B0 CE 80` | encoded | `80:CEB0` | `83:9087` | Distance score. |
| `83:90DF` | `97 A0 84` | encoded | `84:A097` | `83:90DE` | Bearing quantization. |
| `83:9ABF` | `B2 81 82` | encoded | `82:81B2` | `83:9ABE` | Quadrant 3. |
| `83:9ADC` | `74 81 82` | encoded | `82:8174` | `83:9ADB` | Quadrant 2. |
| `83:9AFD` | `95 81 82` | encoded | `82:8195` | `83:9AFC` | Quadrant 1. |
| `83:9B1A` | `CF 81 82` | encoded | `82:81CF` | `83:9B19` | Quadrant 0. |
| `83:9B37` | `B4 80 82` | encoded | `82:80B4` | `83:9B36` | Update presentation. |
| `83:9B4C` | `AB A4 84` | encoded | `84:A4AB` | `83:9B4B` | Impact service. |
| `83:9B53` | `A3 83 82` | encoded | `82:83A3` | `83:9B52` | Release slot. |
| `83:9A13` | `47 90` | `83` | `83:9047` | `83:9A12` | First acquisition. |
| `83:9A60` | `56 9B` | `83` | `83:9B56` | `83:9A5F` | Only the base shot fans out. |
| `83:9A6B` | `33 91` | `83` | `83:9133` | `83:9A6A` | Effect cadence. |
| `83:9A7A` | `AF 90` | `83` | `83:90AF` | `83:9A79` | Turn toward existing target. |
| `83:9A83` | `47 90` | `83` | `83:9047` | `83:9A82` | Reacquisition. |
| `83:9AC3` | `13 91` | `83` | `83:9113` | `83:9AC2` | Heading speed limits for the first branch. |
| `83:9991` | `39 BE` | `86` | `86:BE39` | `83:9990` | Muzzle X at the even offset. |
| `83:999D` | `3A BE` | `86` | `86:BE3A` | `83:999C` | Muzzle Y one byte later. |
| `83:99D2` | `A4 BF` | `86` | `86:BFA4` | `83:99D1` | Centered collision descriptor with radii 7 and 7. |
| `83:9A32` | `37 EE` | `86` | `86:EE37` | `83:9A31` | Initial X velocity selected by the spread index. |
| `83:9A8D` | `37 EE` | `86` | `86:EE37` | `83:9A8C` | X component for acceleration. |
| `83:911B` | `37 EE` | `86` | `86:EE37` | `83:911A` | X component for clamping using the heading. |
| `83:9A4D` | `84 BF` | `86` | `86:BF84` | `83:9A4C` | Initial heading to script. |
| `83:90FD` | `B0 BE` | `86` | `86:BEB0` | `83:90FC` | Tracking heading to script. |
| `83:91AE` | `D4 BE` | `86` | `86:BED4` | `83:91AD` | Selector bit masks. |
| `84:A104` | `5A BB` | `86` | `86:BB5A` | `84:A103` | Bearing row and column lookup. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Variable pose reservation. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Variable pose mapping. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Fixed pose reservation. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Fixed pose mapping. |
| `81:94E3` | `92 BA` | `86` | `86:BA92` | `81:94E2` | Base cost words by even selector. |
| `81:9505` | `A4 BA` | `86` | `86:BAA4` | `81:9504` | Charged supplement words by even selector. |
| `81:9488` | `1F BB` | `86` | `86:BB1F` | `81:9487` | Pose gating table by one-based marker. |
| `80:F705` | `9D 8E 83` | encoded | `83:8E9D` | `80:F704` | Ordinary controller entry. |
| `83:8EB1` | `7D 91 83` | encoded | `83:917D` | `83:8EB0` | Ordinary selector request. |
| `83:99D7` | `A5 AC` | `85` | `85:ACA5` | `83:99D6` | Relative pointer table used with temporary DBR $85 at $84:8FFE. |
| `80:F6B3` | `04 F7` | `80` | `80:F704` | `80:D44D` | Ordinary torpedo entry at ID 7. |
| `83:8EA2` | `AC 8E` | `83` | `83:8EAC` | `83:8E9F` | Ordinary initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D439

Dispatch a weapon slot in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Store the X position preceding this update.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Snapshot the integer Y position.
80:D443  16   8   SEP #$20          ; The restricted pass can enter here without updating the snapshots.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear the previous presentation bit.
80:D449   8   8   LDA $0A           ; Read the local ID.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; ID $10 selects the word at $F6A5 + $20.
```

### 80:F731

Weapon $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F731   8   8   JSL $83995D       ; Enter the controller with byte A, X and Y.
80:F735   8   8   RTS               ; Return to the bank $80 scan after the long return.
```

### 83:995D

Weapon $10 phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:995D   8   8   LDX $01           ; Read an even offset. No multiplication in this dispatcher.
83:995F   8   8   JMP ($9962,X)     ; Read program-bank words beginning at $9962.
```

### 80:D3F3

Normal weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Set D to each slot beginning at $1228.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Ignore vacant slots.
80:D3FF   8   8   JSR $D439         ; Snapshot and dispatch the current weapon.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Stop at $1428 after eight slots. New higher slots may run later in the same scan.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted scan over the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; Nonnegative activity skips the controller.
80:D41E   8   8   JSR $D443         ; Negative records still dispatch without position snapshots.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Redraw branch.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Require bit 7 of prior presentation status.
80:D427   8   8   JSL $8280B4       ; Resubmit without advancing either timer.
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Repeat to the same bound as the ordinary scan.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 83:996C

Initialize the projectile from player position, facing and a launch index.

```asm
; Source    M   X   Instruction       Interpretation
83:996C   8   8   LDA #$02
83:996E   8   8   STA $01           ; Select active phase 2.
83:9970   8   8   JSL $83917D       ; Choose a free per-shot selector among weapon IDs 7 and $10.
83:9974   8   8   LDX $1F7A
83:9977   8   8   LDA $0BB9
83:997A   8   8   AND #$70
83:997C   8   8   ORA #$06
83:997E   8   8   STA $11           ; Inherit player flags masked to $70 and add fixed bits $06.
83:9980   8   8   STZ $30
83:9982   8   8   LDA #$01
83:9984   8   8   STA $38           ; Temporary value 1. The later store replaces it with 16 before flight.
83:9986   8   8   LDA #$FF
83:9988   8   8   STA $10
83:998A   8   8   LDA #$93
83:998C   8   8   STA $16           ; Script family $93.
83:998E   8   8   LDX $3C           ; Use the supplied byte offset to select a muzzle pair.
83:9990   8   8   LDA $BE39,X       ; Unsigned X magnitude.
83:9993   8   8   STA $0000
83:9996   8   8   STZ $0001
83:9999   8   8   STZ $0003
83:999C   8   8   LDA $BE3A,X
83:999F   8   8   STA $0002
83:99A2   8   8   BPL $83:99A7      ; Sign extend negative Y offsets.
83:99A4   8   8   DEC $0003
83:99A7   8   8   REP #$20
83:99A9  16   8   LDA $0000
83:99AC  16   8   BIT $10           ; Word BIT reads bit 14 of +$10, which is bit 6 of the adjacent flags.
83:99AE  16   8   BVS $83:99B4
83:99B0  16   8   EOR #$FFFF
83:99B3  16   8   INC A             ; Negate X for left-facing launch.
83:99B4  16   8   CLC
83:99B5  16   8   ADC $0BAD
83:99B8  16   8   STA $05           ; Use player integer X plus the signed displacement.
83:99BA  16   8   LDA $0BB0
83:99BD  16   8   CLC
83:99BE  16   8   ADC $0002
83:99C1  16   8   STA $08           ; Use player integer Y plus the signed displacement.
83:99C3  16   8   LDA #$0400
83:99C6  16   8   BIT $10
83:99C8  16   8   BVS $83:99CD
83:99CA  16   8   LDA #$FC00
83:99CD  16   8   STA $1A           ; The preliminary speed of plus or minus four is overwritten below.
83:99CF  16   8   STZ $1C
83:99D1  16   8   LDA #$BFA4
83:99D4  16   8   STA $20           ; Install descriptor $BFA4.
83:99D6  16   8   LDA #$ACA5
83:99D9  16   8   STA $31           ; Store relative-table base $ACA5. The service later uses bank $85 for indirect lookup.
83:99DB  16   8   STZ $0C           ; Start without a target.
83:99DD  16   8   LDA #$FFFF
83:99E0  16   8   STA $39
83:99E2  16   8   STZ $1A           ; Clear both velocity words before the effective launch.
83:99E4  16   8   STZ $1C
83:99E6  16   8   SEP #$20
83:99E8   8   8   LDA $11
83:99EA   8   8   ASL A
83:99EB   8   8   ASL A
83:99EC   8   8   BCC $83:99FC      ; Test bit 6 of the flags again.
83:99EE   8   8   LDA #$01
83:99F0   8   8   STA $1B           ; Facing right sets X speed +1.
83:99F2   8   8   LDA #$08
83:99F4   8   8   STA $37           ; Heading and motion index both start at 8.
83:99F6   8   8   STA $3B
83:99F8   8   8   LDA #$0C
83:99FA   8   8   BRA $83:9A08      ; Select script $0C.
```

### 83:99FC

Complete launch and prepare the four nonzero variants.

```asm
; Source    M   X   Instruction       Interpretation
83:99FC   8   8   LDA #$FF
83:99FE   8   8   STA $1B           ; Facing left starts at -1.
83:9A00   8   8   LDA #$18
83:9A02   8   8   STA $37           ; Heading and motion index both start at 24.
83:9A04   8   8   STA $3B
83:9A06   8   8   LDA #$04
83:9A08   8   8   STA $3D           ; Save script 4 or 12.
83:9A0A   8   8   JSL $848F07       ; Initialize this script before checking the variant.
83:9A0E   8   8   LDA #$40
83:9A10   8   8   TRB $11           ; Drop the facing bit.
83:9A12   8   8   JSR $9047         ; Acquire a target once before launch.
83:9A15   8   8   LDA #$10
83:9A17   8   8   STA $38           ; Load the initial 16-visit steering delay.
83:9A19   8   8   LDA #$05
83:9A1B   8   8   STA $3E           ; Default secondary effect delay is five.
83:9A1D   8   8   STZ $1F
83:9A1F   8   8   STZ $1E
83:9A21   8   8   LDA $0B
83:9A23   8   8   BEQ $83:9A5B      ; Variant zero spawns the other four.
83:9A25   8   8   ASL A
83:9A26   8   8   ASL A
83:9A27   8   8   CLC
83:9A28   8   8   ADC $3B
83:9A2A   8   8   STA $3B           ; Add four times the signed variant with byte wrap. Left shot +2 reaches index 32 and reads $86:EEB7.
83:9A2C   8   8   ASL A
83:9A2D   8   8   ASL A
83:9A2E   8   8   TAX               ; Multiply this index by four again for the vector byte offset.
83:9A2F   8   8   REP #$20
83:9A31  16   8   LDA $EE37,X
83:9A34  16   8   STA $1A           ; Copy the exact X velocity word.
83:9A36  16   8   LDA $EE39,X
83:9A39  16   8   STA $1C           ; Copy the Y velocity word.
83:9A3B  16   8   SEP #$20
83:9A3D   8   8   LDA $0B
83:9A3F   8   8   CLC
83:9A40   8   8   ADC $3E
83:9A42   8   8   STA $3E           ; Stagger the initial effect delay by the signed variant.
83:9A44   8   8   LDA $0B
83:9A46   8   8   CLC
83:9A47   8   8   ADC $37
83:9A49   8   8   STA $37           ; The steering heading uses the variant itself, unlike the initial motion index.
83:9A4B   8   8   TAX
83:9A4C   8   8   LDA $BF84,X       ; Take the initial script from $BF84 plus heading.
83:9A4F   8   8   STA $3D
83:9A51   8   8   JSL $848F07       ; Replace the base script.
83:9A55   8   8   JSL $848FCA       ; Run the shared setup service.
83:9A59   8   8   BRA $83:9A62      ; Continue into movement on this visit.
```

### 83:9A5B

Only the zero variant requests siblings.

```asm
; Source    M   X   Instruction       Interpretation
83:9A5B   8   8   JSL $848FCA       ; Run the same shared service as nonzero variants.
83:9A5F   8   8   JSR $9B56         ; Request four more $10 slots and fall through.
```

### 83:9A62

Update both timers even on initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:9A62   8   8   DEC $3E
83:9A64   8   8   BNE $83:9A6D      ; Count down to an effect attempt.
83:9A66   8   8   LDA #$03
83:9A68   8   8   STA $3E           ; Reload three before allocation, so a miss still spends the attempt.
83:9A6A   8   8   JSR $9133         ; Request one effect.
83:9A6D   8   8   DEC $38
83:9A6F   8   8   BNE $83:9A85      ; Skip steering on visits 1 through 15.
83:9A71   8   8   LDA #$01
83:9A73   8   8   STA $38           ; From visit 16 onward check on every update.
83:9A75   8   8   LDA $0D
83:9A77   8   8   BEQ $83:9A82      ; A zero target high byte requires a new scan.
83:9A79   8   8   JSR $90AF         ; Validate and turn toward the stored target.
83:9A7C   8   8   LDA $37
83:9A7E   8   8   STA $3B           ; Copy the current heading back over the computed target sector.
83:9A80   8   8   BRA $83:9A85
```

### 83:9A82

Rescan branch and common acceleration scale, then headings 24 through 31.

```asm
; Source    M   X   Instruction       Interpretation
83:9A82   8   8   JSR $9047         ; Acquire but do not turn toward a new target on this visit.
83:9A85   8   8   LDA $3B           ; Use motion index +$3B for acceleration magnitude.
83:9A87   8   8   ASL A
83:9A88   8   8   ASL A
83:9A89   8   8   TAX
83:9A8A   8   8   REP #$20
83:9A8C  16   8   LDA $EE37,X       ; Read signed X component from a four-byte vector.
83:9A8F  16   8   ASL A
83:9A90  16   8   ASL A
83:9A91  16   8   ASL A
83:9A92  16   8   ASL A
83:9A93  16   8   ASL A
83:9A94  16   8   BPL $83:9A9A      ; After five shifts take the absolute value.
83:9A96  16   8   EOR #$FFFF
83:9A99  16   8   INC A
83:9A9A  16   8   SEP #$20
83:9A9C   8   8   XBA
83:9A9D   8   8   STA $1F           ; The high byte is floor(abs(component) / 8) for the observed range. The separate heading sets its sign.
83:9A9F   8   8   REP #$20
83:9AA1  16   8   LDA $EE39,X
83:9AA4  16   8   ASL A
83:9AA5  16   8   ASL A
83:9AA6  16   8   ASL A
83:9AA7  16   8   ASL A
83:9AA8  16   8   ASL A
83:9AA9  16   8   BPL $83:9AAF
83:9AAB  16   8   EOR #$FFFF
83:9AAE  16   8   INC A
83:9AAF  16   8   SEP #$20
83:9AB1   8   8   XBA
83:9AB2   8   8   STA $1E           ; Apply the same rule to Y.
83:9AB4   8   8   LDA $37           ; The quadrant instead follows heading +$37.
83:9AB6   8   8   BIT #$10
83:9AB8   8   8   BEQ $83:9AF8      ; Headings 0 through 15 use the lower two cases.
83:9ABA   8   8   BIT #$08
83:9ABC   8   8   BEQ $83:9ADB      ; 16 through 23 branch to the second case.
83:9ABE   8   8   JSL $8281B2       ; Apply acceleration and integrate.
83:9AC2   8   8   JSR $9113         ; Get signed limits from the heading.
83:9AC5   8   8   REP #$20
83:9AC7  16   8   LDA $0000
83:9ACA  16   8   CMP $1A
83:9ACC  16   8   BMI $83:9AD0      ; Keep the current X velocity when limit minus velocity is negative.
83:9ACE  16   8   STA $1A
83:9AD0  16   8   LDA $0002
83:9AD3  16   8   CMP $1C
83:9AD5  16   8   BPL $83:9B34      ; Keep Y when limit minus velocity is nonnegative.
83:9AD7  16   8   STA $1C
83:9AD9  16   8   BRA $83:9B34
```

### 83:9ADB

Headings 16 through 23.

```asm
; Source    M   X   Instruction       Interpretation
83:9ADB   8   8   JSL $828174       ; Step this quadrant before limiting velocity.
83:9ADF   8   8   JSR $9113         ; Compute limits.
83:9AE2   8   8   REP #$20
83:9AE4  16   8   LDA $0000
83:9AE7  16   8   CMP $1A
83:9AE9  16   8   BMI $83:9AED      ; Choose the higher X velocity.
83:9AEB  16   8   STA $1A
83:9AED  16   8   LDA $0002
83:9AF0  16   8   CMP $1C
83:9AF2  16   8   BMI $83:9B34      ; Choose the higher Y velocity.
83:9AF4  16   8   STA $1C
83:9AF6  16   8   BRA $83:9B34
```

### 83:9AF8

Headings 8 through 15.

```asm
; Source    M   X   Instruction       Interpretation
83:9AF8   8   8   BIT #$08
83:9AFA   8   8   BEQ $83:9B19      ; Headings below 8 use the last case.
83:9AFC   8   8   JSL $828195       ; Step before clamping.
83:9B00   8   8   JSR $9113
83:9B03   8   8   REP #$20
83:9B05  16   8   LDA $0000
83:9B08  16   8   CMP $1A
83:9B0A  16   8   BPL $83:9B0E      ; Choose the lower X velocity.
83:9B0C  16   8   STA $1A
83:9B0E  16   8   LDA $0002
83:9B11  16   8   CMP $1C
83:9B13  16   8   BMI $83:9B34      ; Choose the higher Y velocity.
83:9B15  16   8   STA $1C
83:9B17  16   8   BRA $83:9B34
```

### 83:9B19

Headings 0 through 7.

```asm
; Source    M   X   Instruction       Interpretation
83:9B19   8   8   JSL $8281CF       ; Step this quadrant.
83:9B1D   8   8   JSR $9113
83:9B20   8   8   REP #$20
83:9B22  16   8   LDA $0000
83:9B25  16   8   CMP $1A
83:9B27  16   8   BPL $83:9B2B      ; Choose the lower X velocity.
83:9B29  16   8   STA $1A
83:9B2B  16   8   LDA $0002
83:9B2E  16   8   CMP $1C
83:9B30  16   8   BPL $83:9B34      ; Choose the lower Y velocity.
83:9B32  16   8   STA $1C
```

### 83:9B34

Post-motion presentation.

```asm
; Source    M   X   Instruction       Interpretation
83:9B34  16   8   SEP #$20
83:9B36   8   8   JSL $8280B4       ; Update the presentation status.
83:9B3A   8   8   LDA $0E
83:9B3C   8   8   BEQ $83:9B4F      ; Zero status goes straight to the common release.
83:9B3E   8   8   RTL               ; Otherwise keep the slot.
```

### 83:9B3F

Primary offsets 6 and 8 alias the same impact path.

```asm
; Source    M   X   Instruction       Interpretation
83:9B3F   8   8   REP #$20
83:9B41  16   8   LDA $33
83:9B43  16   8   STA $05           ; Restore X from the stored coordinates.
83:9B45  16   8   LDA $35
83:9B47  16   8   STA $08           ; Restore Y.
83:9B49  16   8   SEP #$20
83:9B4B   8   8   JSL $84A4AB       ; Invoke the effect service before release.
```

### 83:9B4F

Common release and primary offset 4.

```asm
; Source    M   X   Instruction       Interpretation
83:9B4F   8   8   DEC $0BDD         ; Decrement the player's live-weapon count.
83:9B52   8   8   JML $8283A3       ; Clear the slot and return to the bridge.
```

### 83:9B56

Try to allocate four more weapons.

```asm
; Source    M   X   Instruction       Interpretation
83:9B56   8   8   LDY #$04          ; Y starts at 4 and counts down only on success.
83:9B58   8   8   JSL $82833E       ; Returns byte A and word indexes. Subsequent iterations already enter with word indexes.
```

### 83:9B5C

Populate each sibling in first-free order.

```asm
; Source    M   X   Instruction       Interpretation
83:9B5C   8  16   BNE $83:9B7A      ; Any failure ends the group and leaves previous successes intact.
83:9B5E   8  16   INC $0000,X       ; Activate the new slot.
83:9B61   8  16   LDA #$10
83:9B63   8  16   STA $000A,X       ; Each sibling uses the same weapon ID.
83:9B66   8  16   TYA
83:9B67   8  16   LSR A             ; Shift Y right once.
83:9B68   8  16   BCC $83:9B6C
83:9B6A   8  16   EOR #$FF          ; Complement only for odd Y, producing +2, -2, +1, -1 for Y = 4 through 1.
83:9B6C   8  16   STA $000B,X       ; No child gets zero, so none recursively spawns the group.
83:9B6F   8  16   INC $0BDD         ; Account for each acquired slot separately.
83:9B72   8  16   LDA $3C
83:9B74   8  16   STA $003C,X       ; Copy the muzzle offset index. Coordinates will be sampled afresh from the player.
83:9B77   8  16   DEY
83:9B78   8  16   BNE $83:9B58      ; Repeat while Y is nonzero.
83:9B7A   8  16   SEP #$30          ; Return in byte mode.
83:9B7C   8   8   RTS
```

### 82:833E

Weapon allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at the same address as the update scan.
82:8343  16  16   LDA $0000,X
82:8346  16  16   BEQ $82:833B      ; The activity and phase word must be zero.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428
82:8351  16  16   BCC $82:8343      ; Test up to eight slots in increasing address order.
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return A = 1 with zero clear on failure.
82:8357   8  16   RTL
```

### 82:833B

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Explicitly set Z and narrow A. X still holds the word slot address.
82:833D   8  16   RTL
```

### 82:83A3

Shared slot release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase.
82:83A7  16   8   STZ $02           ; Clear the following state word.
82:83A9  16   8   STZ $0E           ; Clear presentation and script flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C. This service does not erase the entire record.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 83:917D

Allocate a selector shared with weapon $07.

```asm
; Source    M   X   Instruction       Interpretation
83:917D   8   8   PHP
83:917E   8   8   PHD
83:917F   8   8   REP #$30
83:9181  16  16   TDC
83:9182  16  16   STA $0000         ; Keep the caller's direct page at absolute $0000.
83:9185  16  16   LDA #$0000
83:9188  16  16   TCD               ; Set D to zero during the scan.
83:9189  16  16   STZ $02           ; Begin with no bits occupied.
83:918B  16  16   LDX #$1228
83:918E  16  16   CPX $00
83:9190  16  16   BEQ $83:91B2      ; Skip the current slot.
83:9192  16  16   SEP #$20
83:9194   8  16   LDA $00,X
83:9196   8  16   BEQ $83:91B2      ; Skip inactive records.
83:9198   8  16   LDA $01           ; Unindexed $0001 holds the high byte of the saved D. No candidate phase is tested.
83:919A   8  16   BEQ $83:91B2
83:919C   8  16   LDA $0A,X
83:919E   8  16   CMP #$07          ; Include ID 7.
83:91A0   8  16   BEQ $83:91A6
83:91A2   8  16   CMP #$10
83:91A4   8  16   BNE $83:91B2      ; Of the other IDs include only $10.
83:91A6   8  16   LDA #$00
83:91A8   8  16   XBA
83:91A9   8  16   LDA $18,X
83:91AB   8  16   LSR A             ; Divide the other slot's selector by two.
83:91AC   8  16   TAY
83:91AD   8  16   LDA $BED4,Y       ; Read one of the descending masks at $86:BED4.
83:91B0   8  16   TSB $02           ; Collect occupied bits.
83:91B2   8  16   REP #$30
83:91B4  16  16   TXA
83:91B5  16  16   CLC
83:91B6  16  16   ADC #$0040
83:91B9  16  16   TAX
83:91BA  16  16   CMP #$1428
83:91BD  16  16   BCC $83:918E      ; Repeat through $13E8.
83:91BF  16  16   SEP #$30
83:91C1   8   8   LDX #$07          ; Prefer selector index 7.
83:91C3   8   8   LDA $02
83:91C5   8   8   LSR A
83:91C6   8   8   BCC $83:91CB      ; Stop on the first unoccupied bit starting at the low end.
83:91C8   8   8   DEX               ; An occupied bit moves toward a smaller selector.
83:91C9   8   8   BRA $83:91C5
```

### 83:91CB

Finish selection.

```asm
; Source    M   X   Instruction       Interpretation
83:91CB   8   8   TXA
83:91CC   8   8   ASL A             ; Convert index to even byte offset.
83:91CD   8   8   PLD               ; Restore the weapon's D before storing.
83:91CE   8   8   STA $18           ; Commit +$18.
83:91D0   8   8   PLP               ; Restore the saved status.
```

### 83:91D1

Selector service return.

```asm
; Source    M   X   Instruction       Interpretation
83:91D1   8   8   RTL               ; Caller entered with both registers narrow.
```

### 83:9047

Find the nearest eligible actor by the native score.

```asm
; Source    M   X   Instruction       Interpretation
83:9047   8   8   REP #$10
83:9049   8  16   LDX #$FFFF
83:904C   8  16   STX $39           ; Reset best distance to $FFFF.
83:904E   8  16   LDX #$0E68        ; Scan 15 actor slots starting at $0E68.
83:9051   8  16   SEP #$20
83:9053   8  16   LDA $0000,X
83:9056   8  16   BEQ $83:9097      ; Require activity.
83:9058   8  16   LDA $000E,X
83:905B   8  16   BEQ $83:9097      ; Require nonzero presentation status.
83:905D   8  16   LDA $0027,X
83:9060   8  16   AND #$7F
83:9062   8  16   BEQ $83:9097      ; Require a nonzero low seven bits of health.
83:9064   8  16   LDA $0028,X
83:9067   8  16   BEQ $83:9097      ; Require a nonzero receiver.
83:9069   8  16   LDA $0030,X
83:906C   8  16   BNE $83:9097      ; Reject a nonzero +$30.
83:906E   8  16   REP #$20
83:9070  16  16   LDA $05
83:9072  16  16   STA $0000         ; Put weapon X and Y into the first two scratch words.
83:9075  16  16   LDA $08
83:9077  16  16   STA $0002
83:907A  16  16   LDA $0005,X
83:907D  16  16   STA $0004         ; Put target X and Y into the next pair.
83:9080  16  16   LDA $0008,X
83:9083  16  16   STA $0006
83:9086  16  16   PHX
83:9087  16  16   JSL $80CEB0       ; Compute the distance score, preserving X on the stack.
83:908B  16  16   PLX
83:908C  16  16   LDA $0000
83:908F  16  16   CMP $39
83:9091  16  16   BCS $83:9097      ; Unsigned equality keeps the first matching slot.
83:9093  16  16   STA $39
83:9095  16  16   STX $0C           ; Retain a word pointer.
83:9097  16  16   REP #$20
83:9099  16  16   TXA
83:909A  16  16   CLC
83:909B  16  16   ADC #$0040
83:909E  16  16   TAX
83:909F  16  16   CPX #$1228
83:90A2  16  16   BCC $83:9051      ; End before the weapon pool.
83:90A4  16  16   SEP #$30
83:90A6   8   8   LDA $0D
83:90A8   8   8   BNE $83:90AE      ; Test only the target address high byte.
83:90AA   8   8   LDA $37
83:90AC   8   8   STA $3B           ; If still absent, copy current heading to the motion index.
83:90AE   8   8   RTS
```

### 83:90AF

Validate an existing target and turn one sector.

```asm
; Source    M   X   Instruction       Interpretation
83:90AF   8   8   REP #$10
83:90B1   8  16   LDX $0C
83:90B3   8  16   LDA $0000,X
83:90B6   8  16   BEQ $83:910E      ; Require activity, health and a clear +$30 on the existing lock.
83:90B8   8  16   LDA $0027,X
83:90BB   8  16   AND #$7F
83:90BD   8  16   BEQ $83:910E      ; Health high bit alone is insufficient.
83:90BF   8  16   LDA $0030,X
83:90C2   8  16   BNE $83:910E      ; A stored lock skips the presentation and receiver tests used during acquisition.
83:90C4   8  16   REP #$20
83:90C6  16  16   LDA $05
83:90C8  16  16   STA $0000
83:90CB  16  16   LDA $08
83:90CD  16  16   STA $0002
83:90D0  16  16   LDA $0005,X
83:90D3  16  16   STA $0004
83:90D6  16  16   LDA $0008,X
83:90D9  16  16   STA $0006
83:90DC  16  16   SEP #$30
83:90DE   8   8   JSL $84A097       ; Convert positions to a target sector.
83:90E2   8   8   STA $3B           ; Store that raw direction before comparing it with the heading.
83:90E4   8   8   SEC
83:90E5   8   8   SBC $37
83:90E7   8   8   BEQ $83:910D      ; An exact match leaves the script untouched.
83:90E9   8   8   AND #$1F
83:90EB   8   8   CMP #$10          ; Use the low five bits of the difference. A half turn takes the decrement path.
83:90ED   8   8   BCC $83:90F3
83:90EF   8   8   DEC $37           ; Two decrements followed by the common increment give a net step of -1.
83:90F1   8   8   DEC $37
83:90F3   8   8   INC $37           ; Otherwise step +1.
83:90F5   8   8   LDA $37
83:90F7   8   8   AND #$1F
83:90F9   8   8   STA $37           ; Wrap heading to 0 through 31.
83:90FB   8   8   TAX
83:90FC   8   8   LDA $BEB0,X       ; Map through $86:BEB0 instead of the launch table.
83:90FF   8   8   CMP $3D
83:9101   8   8   BEQ $83:910D      ; Skip script selection if unchanged.
83:9103   8   8   STA $3D
83:9105   8   8   JSL $848F07       ; Install the new script.
83:9109   8   8   JSL $848FCA       ; Apply the additional setup service.
83:910D   8   8   RTS
```

### 83:910E

Discard an invalid lock.

```asm
; Source    M   X   Instruction       Interpretation
83:910E   8  16   SEP #$30
83:9110   8   8   STZ $0D           ; Clear only the address high byte. Rescanning waits for another dispatch.
83:9112   8   8   RTS
```

### 83:9113

Velocity bounds for the current heading.

```asm
; Source    M   X   Instruction       Interpretation
83:9113   8   8   LDA $37
83:9115   8   8   ASL A
83:9116   8   8   ASL A
83:9117   8   8   TAX               ; Index a four-byte pair by heading.
83:9118   8   8   REP #$20
83:911A  16   8   LDA $EE37,X
83:911D  16   8   ASL A
83:911E  16   8   CLC
83:911F  16   8   ADC $EE37,X
83:9122  16   8   STA $0000         ; Place three times signed X in scratch $0000.
83:9125  16   8   LDA $EE39,X
83:9128  16   8   ASL A
83:9129  16   8   CLC
83:912A  16   8   ADC $EE39,X
83:912D  16   8   STA $0002         ; Place three times signed Y in $0002.
83:9130  16   8   SEP #$20
83:9132   8   8   RTS
```

### 83:9133

Request a secondary effect.

```asm
; Source    M   X   Instruction       Interpretation
83:9133   8   8   JSL $8282D3       ; Use the small-effect pool. The allocator returns word indexes.
```

### 83:9137

Initialize the trailing effect.

```asm
; Source    M   X   Instruction       Interpretation
83:9137   8  16   BNE $83:917A      ; On failure skip the effect without disturbing the weapon.
83:9139   8  16   INC $0000,X
83:913C   8  16   LDA #$09
83:913E   8  16   STA $000A,X       ; Use small-effect ID 9.
83:9141   8  16   LDA #$05
83:9143   8  16   STA $000B,X       ; Set parameter 5.
83:9146   8  16   STZ $0011,X       ; Clear the flags.
83:9149   8  16   REP #$20
83:914B  16  16   LDA $3D
83:914D  16  16   AND #$00FF
83:9150  16  16   ASL A
83:9151  16  16   ASL A
83:9152  16  16   ASL A
83:9153  16  16   TAY               ; Use eight times the current script, equivalent to twice that script as a vector index.
83:9154  16  16   LDA $EE37,Y
83:9157  16  16   ASL A
83:9158  16  16   AND #$FF00        ; Double the X component and sign extend its high byte.
83:915B  16  16   BPL $83:9160
83:915D  16  16   ORA #$00FF
83:9160  16  16   XBA
83:9161  16  16   CLC
83:9162  16  16   ADC $05
83:9164  16  16   STA $0005,X       ; Store integer X plus that displacement.
83:9167  16  16   LDA $EE39,Y
83:916A  16  16   ASL A
83:916B  16  16   AND #$FF00        ; Repeat for Y.
83:916E  16  16   BPL $83:9173
83:9170  16  16   ORA #$00FF
83:9173  16  16   XBA
83:9174  16  16   CLC
83:9175  16  16   ADC $08
83:9177  16  16   STA $0008,X       ; Store integer Y plus its displacement.
83:917A  16  16   SEP #$30          ; Narrow both registers.
83:917C   8   8   RTS
```

### 82:8174

Heading 16 through 23 acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Y speed minus unsigned +$1E.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; X speed minus unsigned +$1F.
82:8193  16   8   BRA $82:820B      ; Enter the common integrator after its PHP.
```

### 82:8195

Heading 8 through 15 acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:8195   8   8   PHP
82:8196   8   8   REP #$20
82:8198  16   8   SEC
82:8199  16   8   LDA $1E
82:819B  16   8   AND #$00FF
82:819E  16   8   SBC $1C
82:81A0  16   8   EOR #$FFFF
82:81A3  16   8   INC A
82:81A4  16   8   STA $1C           ; Subtract Y acceleration.
82:81A6  16   8   CLC
82:81A7  16   8   LDA $1F
82:81A9  16   8   AND #$00FF
82:81AC  16   8   ADC $1A
82:81AE  16   8   STA $1A           ; Add X acceleration.
82:81B0  16   8   BRA $82:820B
```

### 82:81B2

Heading 24 through 31 acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Add Y acceleration.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Subtract X acceleration.
82:81CD  16   8   BRA $82:820B
```

### 82:81CF

Heading 0 through 7 acceleration.

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF
82:81D8  16   8   ADC $1C
82:81DA  16   8   STA $1C           ; Add Y acceleration.
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF
82:81E2  16   8   ADC $1A
82:81E4  16   8   STA $1A           ; Add X acceleration.
82:81E6  16   8   BRA $82:820B
```

### 82:820B

Integrate both speeds before applying heading limits.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add signed 8.8 horizontal speed to X fraction and low integer byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Extend the sign and carry.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Subtract signed 8.8 vertical speed from the corresponding Y bytes. Positive speed is upward.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Extend the sign and borrow.
82:823C   8   8   PLP               ; Restore the status saved by the quadrant entry.
```

### 80:CEB0

Target ranking starts with word differences.

```asm
; Source    M   X   Instruction       Interpretation
80:CEB0  16  16   PHP
80:CEB1  16  16   PHD
80:CEB2  16  16   REP #$30
80:CEB4  16  16   LDA #$0000
80:CEB7  16  16   TCD               ; Set D to zero for scratch access.
80:CEB8  16  16   LDA $00
80:CEBA  16  16   SEC
80:CEBB  16  16   SBC $04
80:CEBD  16  16   BPL $80:CEC3
80:CEBF  16  16   EOR #$FFFF
80:CEC2  16  16   INC A
80:CEC3  16  16   STA $00           ; Store horizontal magnitude.
80:CEC5  16  16   STA $04
80:CEC7  16  16   LDA $02
80:CEC9  16  16   SEC
80:CECA  16  16   SBC $06
80:CECC  16  16   BPL $80:CED2
80:CECE  16  16   EOR #$FFFF
80:CED1  16  16   INC A
80:CED2  16  16   STA $02           ; Store vertical magnitude.
80:CED4  16  16   CMP $04
80:CED6  16  16   BMI $80:CEDE      ; Keep the larger magnitude in $00 for normal on-screen differences.
80:CED8  16  16   STA $00
80:CEDA  16  16   LDA $04
80:CEDC  16  16   STA $02
80:CEDE  16  16   LDX #$0000
80:CEE1  16  16   LDA $00
80:CEE3  16  16   BIT #$FF00
80:CEE6  16  16   BEQ $80:CEEE      ; Proceed when the larger value fits in a byte.
80:CEE8  16  16   LSR $02           ; Otherwise halve both and count the shifts.
80:CEEA  16  16   LSR A
80:CEEB  16  16   INX
80:CEEC  16  16   BRA $80:CEE3
```

### 80:CEEE

Compute the score with the hardware multiplier and a square recurrence.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE  16  16   STA $00
80:CEF0  16  16   STX $08           ; Remember the number of shifts.
80:CEF2  16  16   SEP #$20
80:CEF4   8  16   LDA $00
80:CEF6   8  16   STA $4202
80:CEF9   8  16   STA $4203         ; Square the reduced major component.
80:CEFC   8  16   NOP
80:CEFD   8  16   NOP
80:CEFE   8  16   NOP
80:CEFF   8  16   NOP
80:CF00   8  16   REP #$20
80:CF02  16  16   LDA $4216
80:CF05  16  16   STA $04           ; Keep the square in $04.
80:CF07  16  16   SEP #$20
80:CF09   8  16   LDA $02
80:CF0B   8  16   STA $4202
80:CF0E   8  16   STA $4203         ; Square the reduced minor component.
80:CF11   8  16   NOP
80:CF12   8  16   NOP
80:CF13   8  16   NOP
80:CF14   8  16   NOP
80:CF15   8  16   REP #$20
80:CF17  16  16   LDA $4216
80:CF1A  16  16   CLC
80:CF1B  16  16   ADC $04
80:CF1D  16  16   STA $06           ; Store the word sum of both squares.
80:CF1F  16  16   LDA $04
80:CF21  16  16   CLC               ; Advance the square by twice the current candidate plus one.
80:CF22  16  16   ADC $00
80:CF24  16  16   ADC $00
80:CF26  16  16   INC A
80:CF27  16  16   INC $00
80:CF29  16  16   CMP $06
80:CF2B  16  16   BCC $80:CF21      ; Continue only while the new square is strictly lower than the sum.
80:CF2D  16  16   DEC $00           ; Back off one. With deltas 3 and 4 the result is 4, since 25 already ended the search.
80:CF2F  16  16   LDX $08
80:CF31  16  16   BEQ $80:CF3B
80:CF33  16  16   LDA $00
80:CF35  16  16   ASL A             ; Shift the result back to the original scale.
80:CF36  16  16   DEX
80:CF37  16  16   BNE $80:CF35
80:CF39  16  16   STA $00
80:CF3B  16  16   PLD
80:CF3C  16  16   PLP               ; Restore status. The caller consumes the scratch word.
```

### 84:A097

Quantize the bearing toward an existing target.

```asm
; Source    M   X   Instruction       Interpretation
84:A097   8   8   PHP
84:A098   8   8   REP #$20
84:A09A  16   8   SEP #$10
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; Use the same low-memory coordinates as the distance service.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; Subtract weapon X from target X.
84:A0A8  16   8   STA $08
84:A0AA  16   8   BPL $84:A0B8
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020        ; Negative horizontal displacement adds $20 to the lookup row.
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; Compute upward displacement as weapon Y minus target Y.
84:A0BD  16   8   STA $0A
84:A0BF  16   8   BPL $84:A0CD
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010        ; Negative upward displacement adds $10.
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; A strictly larger horizontal magnitude swaps the components and adds 8 to the row.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Multiply the smaller magnitude by eight.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Prepare twice the larger magnitude.
84:A0ED  16   8   LDY #$04
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Compare odd multiples 1, 3, 5 and 7 of the major component against eight times the minor.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A
84:A0FC  16   8   INX               ; Advance one column per failed comparison, at most four.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF
84:A100  16   8   PLD
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; Return the selected direction byte from DB:$BB5A + row + column.
84:A106   8   8   PLP
```

### 82:82D3

Secondary effects use a different pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; A free word shares the weapon allocator's success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by 32 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop at $1D08 after 31 slots.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return nonzero on exhaustion.
82:82EC   8  16   RTL
```

### 81:93A8

Player firing path with a variable pose.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Require the live count to be below the quota.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Require a free firing marker.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Selector 2 bypasses the selector 8 check.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Find a weapon slot, returning word indexes.
```

### 81:93C4

Activate a primary shot and derive its muzzle index.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Abort on allocation failure.
81:93C6   8  16   JSR $94A5         ; Select an ID and charge the energy cost.
81:93C9   8  16   BEQ $81:9426      ; Abort on rejection.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Store actor ID plus one, $11 for this weapon.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero player +$3D blocks activation after admission.
81:93E6   8  16   INC $35           ; Increase the count for the primary shot.
81:93E8   8  16   INC $0000,X
81:93EB   8  16   STZ $000B,X       ; Only the primary starts with variant zero.
81:93EE   8  16   JSR $9D3D
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; Skip the pose writes if its gate is zero.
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
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store twice the sum of the pose argument and low script nibble.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
81:9426   8  16   SEP #$10
81:9428   8   8   STZ $59           ; Consume the pending request on every exit.
81:942A   8   8   RTS
```

### 81:943D

Fixed pose path with the same admission gates.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Compare count against quota.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject a busy marker.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Search the same eight-slot pool.
```

### 81:9456

Fixed pose path activation.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; Failure skips mapping and the energy debit.
81:9458   8  16   JSR $94A5         ; The special-weapon mapper is shared.
81:945B   8  16   BEQ $81:94A0      ; Reject a zero result.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; The local gate follows the energy debit.
81:9476   8  16   INC $35           ; Increment the live count on activation.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X       ; Variant zero signals group creation.
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y       ; Marker $11 reads $86:BB30 = 1.
81:948A   8  16   BEQ $81:94A0
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Store twice the saved pose argument with no script nibble.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
81:94A0   8  16   SEP #$10
81:94A2   8   8   STZ $59           ; Clear the pending request.
81:94A4   8   8   RTS
```

### 81:94A5

Admission check for a special request.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Requests 0 and 1 bypass the ownership check.
81:94AD   8  16   LDA $7D
81:94AF   8  16   BEQ $81:94B4      ; Request 4 requires a clear +$7D.
81:94B1   8  16   LDA #$00          ; Return zero to reject.
81:94B3   8  16   RTS
```

### 81:94B4

Select the charged Homing Torpedo.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the candidate slot in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33           ; Nonzero selector takes the special weapon mapping.
81:94D0   8  16   BEQ $81:952F
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Read the selector as a word. The usual value is $0002 for the first menu weapon.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Reject zero whole points, regardless of fraction.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract $0080 for selector 2. Clamp negative results to zero.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Force the top two flags and retain the new quantity.
81:94F0  16  16   STZ $0004
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only request 4 gets the extra debit and ID offset.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Subtract a further $0280 with the same saturation.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Add nine to the actor mapping.
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X       ; Selector 2 explicitly initializes the variant byte.
81:9524   8  16   LSR A             ; Halve the selector, add six and then the charge offset.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; The same selector produces ordinary ID 7 or charged ID $10.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Return the slot in X. The success ID is in A.
81:9533   8  16   SEP #$20          ; Narrow A, preserving the zero result of a failed whole-point check.
81:9535   8  16   RTS
```

### 80:F704

Compare the ordinary torpedo bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F704   8   8   JSL $838E9D       ; ID 7 has a separate controller even though several helpers are shared.
80:F708   8   8   RTS
```

### 83:8E9D

Ordinary torpedo phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:8E9D   8   8   LDX $01
83:8E9F   8   8   JMP ($8EA2,X)     ; Use a different program-bank table.
```

### 83:8EAC

Ordinary torpedo selector request.

```asm
; Source    M   X   Instruction       Interpretation
83:8EAC   8   8   LDA #$02
83:8EAE   8   8   STA $01
83:8EB0   8   8   JSL $83917D       ; The ordinary and charged controllers share the selector scan.
```

### 82:80B4

Camera test used for direct release.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned X minus camera X plus 32 at or above 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept unsigned Y minus camera Y plus 16 below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside the rectangle clear the presentation byte. The caller tests this immediately.
82:80D8   8   8   RTL
```

### 84:8FCA

Resolve the local script update pointer only when requested.

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP
84:8FCB   8   8   SEP #$30
84:8FCD   8   8   LDA $84A481
84:8FD1   8   8   CMP $849D29
84:8FD5   8   8   BEQ $84:8FDA
84:8FD7   8   8   INC $1F9D
84:8FDA   8   8   LDA $17
84:8FDC   8   8   BPL $84:8FC8      ; Skip the data lookup if +$17 bit 7 is clear.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Consume that bit.
84:8FE2   8   8   PEA $8685
84:8FE5   8   8   PLB               ; Pop $85 into DBR from the pushed pair $8685. Bank $86 stays on the stack for restoration.
84:8FE6   8   8   REP #$30
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF
84:8FED  16  16   ASL A
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X
84:8FF3  16  16   STA $0000
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF
84:8FFB  16  16   ASL A             ; Use the low seven bits of +$17 doubled.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Read the word at DB:$ACA5 + Y for this weapon.
84:9000  16  16   ADC $31           ; Add the base to turn the relative word into a bank $85 address.
84:9002  16  16   TAX
```

### 82:823D

Integrator return.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Return with the original narrow registers.
```

### 80:CF3D

Distance service return.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3D  16  16   RTL               ; Return to the target scan with word registers.
```

### 84:A107

Bearing service return.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; Restore control with the sector byte in A.
```

### 82:80D9

Accepted projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set presentation status $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the presentation list selected by +$12.
```

### 81:942B

Fixed pose input.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Keep the supplied pose in absolute low RAM for the later +$3C store.
```

## Sources

- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-dispatch/x1.md`
- `docs/development/goal-status-2026-12-24.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Players/X1BoomerangCutterData.g.cs`
- `XSharp/Engine/Players/X1ShotgunIceData.g.cs`

## Open questions

- NativePauseMenu lists homing_torpedo in the first X1 weapon slot. StageProgress ties it to Octopus. The checked X1 weapon profiles and player controllers do not include a dedicated Homing Torpedo implementation. The common gun offsets, direction lookup and vectors were checked against Shotgun Ice and Boomerang Cutter data. Boomerang Cutter's DirectionTo uses the same bearing thresholds in the ordinary coordinate range. Its SetVelocity uses a different scaling rule.
- DBR $86 is assumed for ordinary data and $85 is explicit for the relative pointer read. The timing of script-driven effects, damage handling, writes of the impact coordinates and external transitions to states 6 and 8 remain outside this trace.
- Slot timing, exhaustion and moving targets have not been tested dynamically. Score calculations use word arithmetic with byte-reduced operands. The 3,4 example illustrates the strict comparison without overflow. Do not generalize it to large sums wrapping a word. The selector scan includes other active slots even before their initializers run. Their old +$18 contents may affect the choice.
