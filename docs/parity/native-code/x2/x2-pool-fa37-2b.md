# X2 — Six shared projectile forms and the alternating four-way split

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Projectile $2B belongs to the eight-slot $FA37 pool. There is no direct placement family. Six even subtype offsets select a bouncing shot, a timed reversing arc, a steering shot, a fast horizontal shot, a delayed splitter and its directional child. Each initializer falls into motion immediately. The parent at $02:CFEA requests subtype eight, which moves for 16 to 47 dispatches including initialization, holds still for 20 and waits for a script bit. Unless contact or outer bounds ends the earlier phases, that bit permits four allocations before the parent frees its own slot. Even a failed attempt advances to the next heading. With only the parent occupying the pool, actual child dispatch timing still depends on scan position. The $07:ED68..F15B controller and tables have SHA-256 8b710a0d03eba7df0e047bc03f3b1cf797aa64ff5d49d3b81a39bee44040cda6. The other request path uses four actor $61 subtype-two emitters carrying offsets 0,2,4,6. Their matching request is consumed even on allocation failure. Stage $0A event 69 in 10.xlevel places subtype zero of this actor family at (2624,368).

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at direct page | +$00 | 1 | Status byte. The full scan handles nonzero. The restricted scan updates negative records only. The allocator tests a word including the mode. | `80:D162`, `80:D184`, `80:D188`, `00:DB21` |
| Projectile at direct page | +$01 | 1 | Even mode offset. Zero initializes and falls into two. Only split subtype eight has additional modes four and six. | `07:ED79`, `07:ED85`, `07:EF50`, `07:EFBF`, `07:EFE5` |
| Projectile at direct page | +$04 | 3 | X fraction then integer word. Factories here copy the integer word only. | `03:D40E`, `02:D01C`, `07:F030`, `00:D9B6`, `00:D9C3` |
| Projectile at direct page | +$07 | 3 | Y fraction then integer word. Upward velocity is subtracted. | `03:D413`, `02:D025`, `07:F035`, `00:D9CC`, `00:D9DF` |
| Projectile at direct page | +$0A | 1 | Projectile ID $2B for all six forms. | `80:D1BA`, `03:D402`, `02:D00D`, `07:F01F` |
| Projectile at direct page | +$0B | 1 | Raw bank $07 word offset 0,2,4,6,8 or 10. No masking or range check. | `07:ED68`, `03:D407`, `02:D012`, `07:F024` |
| Projectile at direct page | +$0E | 1 | Draw eligibility $81 or zero. The dispatcher clears bit seven before contact checks. | `80:D1B8`, `00:D87B`, `00:D882`, `08:D758` |
| Projectile at direct page | +$0F | 1 | Script byte. Bit seven triggers the split in mode six. | `07:F001`, `07:F003` |
| Projectile at direct page | +$10 | 1 | Shared resource selector $93. | `07:ED9B`, `07:F07C` |
| Projectile at direct page | +$11 | 1 | Shared attribute byte OR $34. | `07:ED8D`, `07:ED93`, `07:F074` |
| Projectile at direct page | +$12 | 1 | Queue priority zero. | `07:ED97`, `07:F078`, `00:D886` |
| Projectile at direct page | +$16 | 1 | Script family $8C. | `07:EDBF`, `07:EE3E`, `07:EEB0`, `07:EF2C`, `07:EF9C`, `07:F096` |
| Projectile at direct page | +$18 | 1 | Resource byte copied from $7F8293. | `07:ED87`, `07:ED8B`, `07:F06C` |
| Projectile at direct page | +$1A | 2 | Signed horizontal subpixels per update. Form two adds 64 before integrating, crossing zero on update 32. | `07:EE2B`, `07:EE4C`, `00:D953`, `00:D989`, `00:D9B4` |
| Projectile at direct page | +$1C | 2 | Signed upward subpixels per update. Bounce reset occurs after movement. Form two subtracts 40 through update 32 then adds 40. | `07:EDD7`, `07:EE30`, `00:D949`, `00:D97F`, `00:D9CA` |
| Projectile at direct page | +$1E | 2 | Two unsigned bytes for vertical then horizontal velocity changes. Form zero uses 64,0 and form two uses 40,64. | `07:EDB7`, `07:EDBB`, `07:EE36`, `07:EE3A` |
| Projectile at direct page | +$20 | 2 | Descriptor word under data bank $06. $E1D7 is centered with extents 3,3. $E1E1 gives 2,4. $E1E5 gives 8,2. | `07:EDAC`, `07:EE26`, `07:EEA5`, `07:EF17`, `07:EF87`, `07:F08D` |
| Projectile at direct page | +$22 | 4 | Two backed-up integer position words on the full path. | `80:D1AE`, `80:D1B2` |
| Projectile at direct page | +$26 | 2 | Both bytes initialized to three. Zero in the second byte bypasses contact testing. | `07:ED9F`, `07:EDA1`, `08:D754` |
| Projectile at direct page | +$2B | 1 | Any low nibble bit removes a steering shot after the secondary check. | `07:EEC6`, `07:EECA`, `07:EECC`, `07:EECE` |
| Projectile at direct page | +$39 | 1 | Form two decrements until negative. Form eight counts to zero twice with different reloads. | `07:EE48`, `07:EE60`, `07:EFAD`, `07:EFB9`, `07:EFC3`, `07:EFDF` |
| Projectile at direct page | +$3B | 2 | Turn angle starts at 256. Add two when target minus current modulo 512 is below 256, otherwise subtract two. | `07:EEAA`, `07:F0E4`, `07:F0E6`, `07:F0F0`, `07:F0FA`, `07:F101` |
| Projectile at direct page | +$3D | 1 | Parity-based direction byte passed to each child. The child loads a word but indexes in eight-bit X. | `07:F010`, `07:F029`, `07:F03A`, `07:F12D`, `07:F130` |
| ROM bank $06 | $E1E9 + 2*i | 2 | Direction words for indices zero through seven are successive multiples of 64 through 448. | `07:F12F`, `07:F131`, `07:F134` |
| WRAM bank $7F | $CD95 | 1 | External request doubled for comparison with parent +$36, reset to $FF on a matching attempt. | `03:D3EE`, `03:D3F3`, `03:D426` |
| WRAM bank $7F | $CD9D | 1 | Incremented once before the four attempts. Low bit alternates direction sets even when no projectile can be allocated. | `07:F005`, `07:F00A`, `07:F00E` |
| Low WRAM | $1F26 | 1 | Switches between full and restricted scanning at the next stride. | `80:D169`, `80:D197` |
| Data bank $06 service interface | $7F80 | 6 | Two three-byte operands. Zero high bytes accompany either coordinate differences or angle and magnitude. | `07:F0C2`, `07:F0CB`, `07:F0D0`, `07:F0D3`, `07:F103`, `07:F109`, `07:F134`, `07:F13A` |
| Data bank $06 service interface | $7F86 | 6 | Read the low word of one result for target angle, or both result words for the velocity pair. | `07:F0E0`, `07:F11E`, `07:F123`, `07:F14F`, `07:F154` |
| Actor $61 subtype two | +$34 | 2 | The creator stores its direct-page address. The emitter uses the linked integer X and Y without validating the target here. | `03:D1DA`, `03:D3C4`, `03:D3C6`, `03:D3CF` |
| Actor $61 subtype two | +$36 | 1 | Even offsets 0,2,4,6 copied unchanged into the projectile subtype when twice the request byte matches. | `03:D1D4`, `03:D3BD`, `03:D3F3`, `03:D407` |
| WRAM bank $7E | $2683 | 3 | Command stub at the third byte offset of the $014F-byte copy from $00CCF2. The target is in WRAM, not directly in LoROM. | `00:CE46`, `00:CE4A`, `00:CCF5`, `07:F0DA`, `07:F118`, `07:F149` |
| ROM bank $06 | $DB73 + 4*i | 4 | Four signed emitter coordinate pairs relative to the owner. X is -48 throughout. Y is -56,-16,24,64. | `03:D3C2`, `03:D3CA`, `03:D3D3` |
| Low WRAM | $0740 + 2*i | 2 | Priority zero queue of at most 32 direct-page addresses indexed by $00E9. | `00:D8B0`, `00:D8B5`, `00:D8BC`, `00:D8C1` |
| Splitter producer | +$33 | 1 | Own countdown starts at 60. A failed projectile request still advances this countdown. | `02:CFF0`, `02:D006`, `02:D032` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB70` | `68 ED 07` | encoded | `07:ED68` | `80:FB6F` | Long pointer to the projectile $2B subtype dispatcher. |
| `07:ED6D` | `79 ED` | `07` | `07:ED79` | `07:ED6A` | Offset $00, Y threshold bounce. |
| `07:ED7F` | `83 ED` | `07` | `07:ED83` | `07:ED7B` | Subtype $00 mode $00. |
| `07:ED81` | `C7 ED` | `07` | `07:EDC7` | `07:ED7B` | Subtype $00 mode $02. |
| `07:ED6F` | `F3 ED` | `07` | `07:EDF3` | `07:ED6A` | Offset $02, signed speed and timer. |
| `07:EDF9` | `FD ED` | `07` | `07:EDFD` | `07:EDF5` | Subtype $02 mode $00. |
| `07:EDFB` | `4A EE` | `07` | `07:EE4A` | `07:EDF5` | Subtype $02 mode $02. |
| `07:ED71` | `72 EE` | `07` | `07:EE72` | `07:ED6A` | Offset $04, steering. |
| `07:EE78` | `7C EE` | `07` | `07:EE7C` | `07:EE74` | Subtype $04 mode $00. |
| `07:EE7A` | `B8 EE` | `07` | `07:EEB8` | `07:EE74` | Subtype $04 mode $02. |
| `07:ED73` | `E4 EE` | `07` | `07:EEE4` | `07:ED6A` | Offset $06, fast horizontal. |
| `07:EEEA` | `EE EE` | `07` | `07:EEEE` | `07:EEE6` | Subtype $06 mode $00. |
| `07:EEEC` | `34 EF` | `07` | `07:EF34` | `07:EEE6` | Subtype $06 mode $02. |
| `07:ED75` | `50 EF` | `07` | `07:EF50` | `07:ED6A` | Offset $08, delayed split. |
| `07:EF56` | `5E EF` | `07` | `07:EF5E` | `07:EF52` | Subtype $08 mode $00. |
| `07:EF58` | `AF EF` | `07` | `07:EFAF` | `07:EF52` | Subtype $08 mode $02. |
| `07:EF5A` | `D9 EF` | `07` | `07:EFD9` | `07:EF52` | Subtype $08 mode $04. |
| `07:EF5C` | `01 F0` | `07` | `07:F001` | `07:EF52` | Subtype $08 mode $06. |
| `07:ED77` | `5A F0` | `07` | `07:F05A` | `07:ED6A` | Offset $0A, split child. |
| `07:F060` | `64 F0` | `07` | `07:F064` | `07:F05C` | Subtype $0A mode $00. |
| `07:F062` | `9E F0` | `07` | `07:F09E` | `07:F05C` | Subtype $0A mode $02. |
| `80:FA8D` | `6F FB` | `80` | `80:FB6F` | `80:D1BE` | Projectile $2B in the bank $80 table starting at $FA37. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Queue service at offset 0. These projectiles initialize offset zero. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Queue service at offset 2. These projectiles initialize offset zero. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Queue service at offset 4. These projectiles initialize offset zero. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Queue service at offset 6. These projectiles initialize offset zero. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Queue service at offset 8. These projectiles initialize offset zero. |
| `00:D899` | `9B D8` | `00` | `00:D89B` | `00:D88C` | Queue service at offset 10. These projectiles initialize offset zero. |
| `07:EDAA` | `D7 E1` | `06` | `06:E1D7` | `07:EDA9` | Subtype zero collision descriptor. Immediate word interpreted under DBR $06. |
| `07:EE24` | `E1 E1` | `06` | `06:E1E1` | `07:EE23` | Subtype two collision descriptor. Immediate word interpreted under DBR $06. |
| `07:EEA3` | `D7 E1` | `06` | `06:E1D7` | `07:EEA2` | Subtype four collision descriptor. Immediate word interpreted under DBR $06. |
| `07:EF15` | `E5 E1` | `06` | `06:E1E5` | `07:EF14` | Subtype six collision descriptor. Immediate word interpreted under DBR $06. |
| `07:EF85` | `D7 E1` | `06` | `06:E1D7` | `07:EF84` | Subtype eight collision descriptor. Immediate word interpreted under DBR $06. |
| `07:F08B` | `D7 E1` | `06` | `06:E1D7` | `07:F08A` | Subtype ten collision descriptor. Immediate word interpreted under DBR $06. |
| `02:CFF9` | `90 C6 08` | encoded | `08:C690` | `02:CFF8` | Select a script. |
| `02:D003` | `1C DB 00` | encoded | `00:DB1C` | `02:D002` | Attempt projectile allocation. |
| `02:D041` | `73 C6 08` | encoded | `08:C673` | `02:D040` | Tick the script. |
| `03:D3F8` | `1C DB 00` | encoded | `00:DB1C` | `03:D3F7` | Attempt projectile allocation. |
| `07:EDC4` | `90 C6 08` | encoded | `08:C690` | `07:EDC3` | Select a script. |
| `07:EDC8` | `8D D9 00` | encoded | `00:D98D` | `07:EDC7` | Apply gravity. |
| `07:EDDC` | `52 D7 08` | encoded | `08:D752` | `07:EDDB` | Test contact. |
| `07:EDE0` | `13 D8 00` | encoded | `00:D813` | `07:EDDF` | Test outer limits. |
| `07:EDE6` | `67 DB 00` | encoded | `00:DB67` | `07:EDE5` | Release a projectile. |
| `07:EDEB` | `73 C6 08` | encoded | `08:C673` | `07:EDEA` | Tick the script. |
| `07:EDEF` | `59 D8 00` | encoded | `00:D859` | `07:EDEE` | Test draw window. |
| `07:EE43` | `90 C6 08` | encoded | `08:C690` | `07:EE42` | Select a script. |
| `07:EE53` | `3A D9 00` | encoded | `00:D93A` | `07:EE52` | Decelerate upward motion. |
| `07:EE59` | `74 D9 00` | encoded | `00:D974` | `07:EE58` | Increase upward speed. |
| `07:EE5D` | `52 D7 08` | encoded | `08:D752` | `07:EE5C` | Test contact. |
| `07:EE65` | `67 DB 00` | encoded | `00:DB67` | `07:EE64` | Release a projectile. |
| `07:EE6A` | `73 C6 08` | encoded | `08:C673` | `07:EE69` | Tick the script. |
| `07:EE6E` | `59 D8 00` | encoded | `00:D859` | `07:EE6D` | Test draw window. |
| `07:EEB5` | `90 C6 08` | encoded | `08:C690` | `07:EEB4` | Select a script. |
| `07:EEB9` | `BA F0` | `07` | `07:F0BA` | `07:EEB8` | Turn toward the player. |
| `07:EEBC` | `FF F0` | `07` | `07:F0FF` | `07:EEBB` | Generate steering velocity. |
| `07:EEBF` | `AF D9 00` | encoded | `00:D9AF` | `07:EEBE` | Integrate current velocities. |
| `07:EEC3` | `52 D7 08` | encoded | `08:D752` | `07:EEC2` | Test contact. |
| `07:EEC7` | `5E CD 08` | encoded | `08:CD5E` | `07:EEC6` | Refresh secondary conditions. |
| `07:EED1` | `13 D8 00` | encoded | `00:D813` | `07:EED0` | Test outer limits. |
| `07:EED7` | `67 DB 00` | encoded | `00:DB67` | `07:EED6` | Release a projectile. |
| `07:EEDC` | `73 C6 08` | encoded | `08:C673` | `07:EEDB` | Tick the script. |
| `07:EEE0` | `59 D8 00` | encoded | `00:D859` | `07:EEDF` | Test draw window. |
| `07:EF31` | `90 C6 08` | encoded | `08:C690` | `07:EF30` | Select a script. |
| `07:EF35` | `AF D9 00` | encoded | `00:D9AF` | `07:EF34` | Integrate current velocities. |
| `07:EF39` | `52 D7 08` | encoded | `08:D752` | `07:EF38` | Test contact. |
| `07:EF3D` | `13 D8 00` | encoded | `00:D813` | `07:EF3C` | Test outer limits. |
| `07:EF43` | `67 DB 00` | encoded | `00:DB67` | `07:EF42` | Release a projectile. |
| `07:EF48` | `73 C6 08` | encoded | `08:C673` | `07:EF47` | Tick the script. |
| `07:EF4C` | `59 D8 00` | encoded | `00:D859` | `07:EF4B` | Test draw window. |
| `07:EFA1` | `90 C6 08` | encoded | `08:C690` | `07:EFA0` | Select a script. |
| `07:EFA5` | `42 CB 08` | encoded | `08:CB42` | `07:EFA4` | Draw the travel interval. |
| `07:EFB0` | `AF D9 00` | encoded | `00:D9AF` | `07:EFAF` | Integrate current velocities. |
| `07:EFB4` | `52 D7 08` | encoded | `08:D752` | `07:EFB3` | Test contact. |
| `07:EFC6` | `13 D8 00` | encoded | `00:D813` | `07:EFC5` | Test outer limits. |
| `07:EFCC` | `67 DB 00` | encoded | `00:DB67` | `07:EFCB` | Release a projectile. |
| `07:EFD1` | `73 C6 08` | encoded | `08:C673` | `07:EFD0` | Tick the script. |
| `07:EFD5` | `59 D8 00` | encoded | `00:D859` | `07:EFD4` | Test draw window. |
| `07:EFDA` | `52 D7 08` | encoded | `08:D752` | `07:EFD9` | Test contact. |
| `07:EFEA` | `90 C6 08` | encoded | `08:C690` | `07:EFE9` | Select a script. |
| `07:EFEE` | `13 D8 00` | encoded | `00:D813` | `07:EFED` | Test outer limits. |
| `07:EFF4` | `67 DB 00` | encoded | `00:DB67` | `07:EFF3` | Release a projectile. |
| `07:EFF9` | `73 C6 08` | encoded | `08:C673` | `07:EFF8` | Tick the script. |
| `07:EFFD` | `59 D8 00` | encoded | `00:D859` | `07:EFFC` | Test draw window. |
| `07:F015` | `1C DB 00` | encoded | `00:DB1C` | `07:F014` | Attempt projectile allocation. |
| `07:F04D` | `67 DB 00` | encoded | `00:DB67` | `07:F04C` | Release a projectile. |
| `07:F052` | `73 C6 08` | encoded | `08:C673` | `07:F051` | Tick the script. |
| `07:F056` | `59 D8 00` | encoded | `00:D859` | `07:F055` | Test draw window. |
| `07:F092` | `2B F1` | `07` | `07:F12B` | `07:F091` | Generate split velocity. |
| `07:F09B` | `90 C6 08` | encoded | `08:C690` | `07:F09A` | Select a script. |
| `07:F09F` | `AF D9 00` | encoded | `00:D9AF` | `07:F09E` | Integrate current velocities. |
| `07:F0A3` | `52 D7 08` | encoded | `08:D752` | `07:F0A2` | Test contact. |
| `07:F0A7` | `13 D8 00` | encoded | `00:D813` | `07:F0A6` | Test outer limits. |
| `07:F0AD` | `67 DB 00` | encoded | `00:DB67` | `07:F0AC` | Release a projectile. |
| `07:F0B2` | `73 C6 08` | encoded | `08:C673` | `07:F0B1` | Tick the script. |
| `07:F0B6` | `59 D8 00` | encoded | `00:D859` | `07:F0B5` | Test draw window. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Compare targets. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Compare targets. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Dispatch with position capture. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Dispatch without position capture. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Test draw window. |
| `80:FC50` | `36 FE` | `80` | `80:FE36` | `80:D225` | Actor $61 word, distinct from the projectile ID and table. |
| `80:FE37` | `CE D0 03` | encoded | `03:D0CE` | `80:FE36` | Actor controller in bank $03. |
| `03:D0D4` | `DC D0` | `03` | `03:D0DC` | `03:D0D0` | Actor variant offset 0. |
| `03:D0D6` | `7D D3` | `03` | `03:D37D` | `03:D0D0` | Actor variant offset 2. |
| `03:D0D8` | `42 D5` | `03` | `03:D542` | `03:D0D0` | Actor variant offset 4. |
| `03:D0DA` | `B1 D5` | `03` | `03:D5B1` | `03:D0D0` | Actor variant offset 6. |
| `03:D382` | `8C D3` | `03` | `03:D38C` | `03:D37F` | Emitter mode offset 0. |
| `03:D384` | `B1 D3` | `03` | `03:D3B1` | `03:D37F` | Emitter mode offset 2. |
| `03:D386` | `2B D4` | `03` | `03:D42B` | `03:D37F` | Emitter mode offset 4. |
| `03:D388` | `98 D4` | `03` | `03:D498` | `03:D37F` | Emitter mode offset 6. |
| `03:D38A` | `A1 D4` | `03` | `03:D4A1` | `03:D37F` | Emitter mode offset 8. |
| `02:CFE6` | `EA CF` | `02` | `02:CFEA` | `02:CFE3` | Step zero requests the splitter once. |
| `02:CFE8` | `32 D0` | `02` | `02:D032` | `02:CFE3` | Step two rejoins the countdown after the request. |
| `07:F0DB` | `83 26 7E` | encoded | `7E:2683` | `07:F0DA` | Long address of the WRAM CX4 command bridge. |
| `07:F119` | `83 26 7E` | encoded | `7E:2683` | `07:F118` | Long address of the WRAM CX4 command bridge. |
| `07:F14A` | `83 26 7E` | encoded | `7E:2683` | `07:F149` | Long address of the WRAM CX4 command bridge. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:FB6F

Bridge the bank $80 projectile loop into bank $07.

```asm
; Source    M   X   Instruction       Interpretation
80:FB6F   8   8   JSL $07ED68       ; Direct page is the current record.
80:FB73   8   8   RTS               ; Return to the scan after the long return.
```

### 07:ED68

Select one of six projectile forms.

```asm
; Source    M   X   Instruction       Interpretation
07:ED68   8   8   LDX $0B           ; Use the subtype byte as an offset without doubling.
07:ED6A   8   8   JMP ($ED6D,X)     ; Jump through bank $07 little endian words without checking range.
```

### 07:ED79

Select the Y threshold bounce mode.

```asm
; Source    M   X   Instruction       Interpretation
07:ED79   8   8   LDX $01           ; Read +$01 as a byte offset.
07:ED7B   8   8   JSR ($ED7F,X)     ; Index a bank $07 word.
07:ED7E   8   8   RTL               ; Return long to the bridge.
```

### 07:ED83

Set common projectile state for Y threshold bounce.

```asm
; Source    M   X   Instruction       Interpretation
07:ED83   8   8   LDA #$02
07:ED85   8   8   STA $01           ; Commit mode two and continue setup.
07:ED87   8   8   LDA $7F8293
07:ED8B   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:ED8D   8   8   LDA $7F8393
07:ED91   8   8   ORA #$34
07:ED93   8   8   STA $11           ; Store $7F8393 OR $34.
07:ED95   8   8   LDA #$00
07:ED97   8   8   STA $12           ; Use priority zero.
07:ED99   8   8   LDA #$93
07:ED9B   8   8   STA $10           ; Store resource index $93.
07:ED9D   8   8   LDA #$03
07:ED9F   8   8   STA $26           ; Write three to both fields.
07:EDA1   8   8   STA $27
07:EDA3   8   8   STZ $28           ; Clear +$28 and +$30.
07:EDA5   8   8   STZ $30
```

### 07:EDF3

Select the signed speed and timer mode.

```asm
; Source    M   X   Instruction       Interpretation
07:EDF3   8   8   LDX $01           ; Read +$01 as a byte offset.
07:EDF5   8   8   JSR ($EDF9,X)     ; Index a bank $07 word.
07:EDF8   8   8   RTL               ; Return long to the bridge.
```

### 07:EDFD

Set common projectile state for signed speed and timer.

```asm
; Source    M   X   Instruction       Interpretation
07:EDFD   8   8   LDA #$02
07:EDFF   8   8   STA $01           ; Commit mode two and continue setup.
07:EE01   8   8   LDA $7F8293
07:EE05   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:EE07   8   8   LDA $7F8393
07:EE0B   8   8   ORA #$34
07:EE0D   8   8   STA $11           ; Store $7F8393 OR $34.
07:EE0F   8   8   LDA #$00
07:EE11   8   8   STA $12           ; Use priority zero.
07:EE13   8   8   LDA #$93
07:EE15   8   8   STA $10           ; Store resource index $93.
07:EE17   8   8   LDA #$03
07:EE19   8   8   STA $26           ; Write three to both fields.
07:EE1B   8   8   STA $27
07:EE1D   8   8   STZ $28           ; Clear +$28 and +$30.
07:EE1F   8   8   STZ $30
```

### 07:EE72

Select the steering mode.

```asm
; Source    M   X   Instruction       Interpretation
07:EE72   8   8   LDX $01           ; Read +$01 as a byte offset.
07:EE74   8   8   JSR ($EE78,X)     ; Index a bank $07 word.
07:EE77   8   8   RTL               ; Return long to the bridge.
```

### 07:EE7C

Set common projectile state for steering.

```asm
; Source    M   X   Instruction       Interpretation
07:EE7C   8   8   LDA #$02
07:EE7E   8   8   STA $01           ; Commit mode two and continue setup.
07:EE80   8   8   LDA $7F8293
07:EE84   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:EE86   8   8   LDA $7F8393
07:EE8A   8   8   ORA #$34
07:EE8C   8   8   STA $11           ; Store $7F8393 OR $34.
07:EE8E   8   8   LDA #$00
07:EE90   8   8   STA $12           ; Use priority zero.
07:EE92   8   8   LDA #$93
07:EE94   8   8   STA $10           ; Store resource index $93.
07:EE96   8   8   LDA #$03
07:EE98   8   8   STA $26           ; Write three to both fields.
07:EE9A   8   8   STA $27
07:EE9C   8   8   STZ $28           ; Clear +$28 and +$30.
07:EE9E   8   8   STZ $30
```

### 07:EEE4

Select the fast horizontal mode.

```asm
; Source    M   X   Instruction       Interpretation
07:EEE4   8   8   LDX $01           ; Read +$01 as a byte offset.
07:EEE6   8   8   JSR ($EEEA,X)     ; Index a bank $07 word.
07:EEE9   8   8   RTL               ; Return long to the bridge.
```

### 07:EEEE

Set common projectile state for fast horizontal.

```asm
; Source    M   X   Instruction       Interpretation
07:EEEE   8   8   LDA #$02
07:EEF0   8   8   STA $01           ; Commit mode two and continue setup.
07:EEF2   8   8   LDA $7F8293
07:EEF6   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:EEF8   8   8   LDA $7F8393
07:EEFC   8   8   ORA #$34
07:EEFE   8   8   STA $11           ; Store $7F8393 OR $34.
07:EF00   8   8   LDA #$00
07:EF02   8   8   STA $12           ; Use priority zero.
07:EF04   8   8   LDA #$93
07:EF06   8   8   STA $10           ; Store resource index $93.
07:EF08   8   8   LDA #$03
07:EF0A   8   8   STA $26           ; Write three to both fields.
07:EF0C   8   8   STA $27
07:EF0E   8   8   STZ $28           ; Clear +$28 and +$30.
07:EF10   8   8   STZ $30
```

### 07:EF50

Select the delayed split mode.

```asm
; Source    M   X   Instruction       Interpretation
07:EF50   8   8   LDX $01           ; Read +$01 as a byte offset.
07:EF52   8   8   JSR ($EF56,X)     ; Index a bank $07 word.
07:EF55   8   8   RTL               ; Return long to the bridge.
```

### 07:EF5E

Set common projectile state for delayed split.

```asm
; Source    M   X   Instruction       Interpretation
07:EF5E   8   8   LDA #$02
07:EF60   8   8   STA $01           ; Commit mode two and continue setup.
07:EF62   8   8   LDA $7F8293
07:EF66   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:EF68   8   8   LDA $7F8393
07:EF6C   8   8   ORA #$34
07:EF6E   8   8   STA $11           ; Store $7F8393 OR $34.
07:EF70   8   8   LDA #$00
07:EF72   8   8   STA $12           ; Use priority zero.
07:EF74   8   8   LDA #$93
07:EF76   8   8   STA $10           ; Store resource index $93.
07:EF78   8   8   LDA #$03
07:EF7A   8   8   STA $26           ; Write three to both fields.
07:EF7C   8   8   STA $27
07:EF7E   8   8   STZ $28           ; Clear +$28 and +$30.
07:EF80   8   8   STZ $30
```

### 07:F05A

Select the split child mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F05A   8   8   LDX $01           ; Read +$01 as a byte offset.
07:F05C   8   8   JSR ($F060,X)     ; Index a bank $07 word.
07:F05F   8   8   RTL               ; Return long to the bridge.
```

### 07:F064

Set common projectile state for split child.

```asm
; Source    M   X   Instruction       Interpretation
07:F064   8   8   LDA #$02
07:F066   8   8   STA $01           ; Commit mode two and continue setup.
07:F068   8   8   LDA $7F8293
07:F06C   8   8   STA $18           ; Copy the shared $7F8293 byte.
07:F06E   8   8   LDA $7F8393
07:F072   8   8   ORA #$34
07:F074   8   8   STA $11           ; Store $7F8393 OR $34.
07:F076   8   8   LDA #$00
07:F078   8   8   STA $12           ; Use priority zero.
07:F07A   8   8   LDA #$93
07:F07C   8   8   STA $10           ; Store resource index $93.
07:F07E   8   8   LDA #$03
07:F080   8   8   STA $26           ; Write three to both fields.
07:F082   8   8   STA $27
07:F084   8   8   STZ $28           ; Clear +$28 and +$30.
07:F086   8   8   STZ $30
```

### 07:EDA7

Subtype zero starts moving left with vertical acceleration.

```asm
; Source    M   X   Instruction       Interpretation
07:EDA7   8   8   REP #$20
07:EDA9  16   8   LDA #$E1D7
07:EDAC  16   8   STA $20           ; Store $E1D7.
07:EDAE  16   8   LDA #$FF00
07:EDB1  16   8   STA $1A           ; Horizontal speed -256.
07:EDB3  16   8   STZ $1C           ; Clear upward speed.
07:EDB5  16   8   SEP #$20
07:EDB7   8   8   STZ $1F           ; Clear horizontal acceleration.
07:EDB9   8   8   LDA #$40
07:EDBB   8   8   STA $1E           ; Set vertical decrement 64.
07:EDBD   8   8   LDA #$8C
07:EDBF   8   8   STA $16           ; Family $8C.
07:EDC1   8   8   LDA #$0B
07:EDC3   8   8   JSL $08C690       ; Select script $0B and fall through.
```

### 07:EDC7

Bounce after integration.

```asm
; Source    M   X   Instruction       Interpretation
07:EDC7   8   8   JSL $00D98D       ; Move on the initial call too.
07:EDCB   8   8   REP #$20
07:EDCD  16   8   LDA $08
07:EDCF  16   8   CMP #$01BC        ; Compare integer Y with 444.
07:EDD2  16   8   BMI $07:EDD9      ; Skip reset if the subtraction result is negative.
07:EDD4  16   8   LDA #$0800
07:EDD7  16   8   STA $1C           ; Set upward speed 2048 without clamping position.
07:EDD9  16   8   SEP #$20
07:EDDB   8   8   JSL $08D752       ; Run the shared service.
07:EDDF   8   8   JSL $00D813
07:EDE3   8   8   BCC $07:EDEA      ; Carry clear continues.
07:EDE5   8   8   JSL $00DB67       ; Otherwise release.
07:EDE9   8   8   RTS
```

### 07:EE21

Subtype two initializes high leftward velocity and a countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:EE21   8   8   REP #$20
07:EE23  16   8   LDA #$E1E1
07:EE26  16   8   STA $20           ; Store $E1E1.
07:EE28  16   8   LDA #$F800
07:EE2B  16   8   STA $1A           ; Horizontal speed -2048.
07:EE2D  16   8   LDA #$0290
07:EE30  16   8   STA $1C           ; Upward speed 656.
07:EE32  16   8   SEP #$20
07:EE34   8   8   LDA #$40
07:EE36   8   8   STA $1F           ; Set the horizontal term to 64.
07:EE38   8   8   LDA #$28
07:EE3A   8   8   STA $1E           ; Set the vertical term to 40.
07:EE3C   8   8   LDA #$8C
07:EE3E   8   8   STA $16
07:EE40   8   8   LDA #$0C
07:EE42   8   8   JSL $08C690       ; Start script $0C in family $8C.
07:EE46   8   8   LDA #$3E
07:EE48   8   8   STA $39           ; Set 62 then fall through.
```

### 07:EE4A

Choose a movement service by the sign of horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
07:EE4A   8   8   REP #$20
07:EE4C  16   8   LDA $1A           ; Load a word before narrowing the accumulator.
07:EE4E  16   8   SEP #$20
07:EE50   8   8   BPL $07:EE58      ; Nonnegative selects the second service.
07:EE52   8   8   JSL $00D93A       ; Negative selects the first service.
07:EE56   8   8   BRA $07:EE5C      ; Join the update.
```

### 07:EE58

Time out when the post-decrement byte turns negative.

```asm
; Source    M   X   Instruction       Interpretation
07:EE58   8   8   JSL $00D974       ; Nonnegative horizontal service.
07:EE5C   8   8   JSL $08D752       ; Ignore the service result here.
07:EE60   8   8   DEC $39           ; The first call decrements 62 to 61.
07:EE62   8   8   BPL $07:EE69      ; Zero still survives. The 63rd active call reaches $FF.
07:EE64   8   8   JSL $00DB67       ; Release with no explicit $00D813 test.
07:EE68   8   8   RTS
```

### 07:EEA0

Subtype four starts at angle $0100.

```asm
; Source    M   X   Instruction       Interpretation
07:EEA0   8   8   REP #$20
07:EEA2  16   8   LDA #$E1D7
07:EEA5  16   8   STA $20           ; Store $E1D7.
07:EEA7  16   8   LDA #$0100
07:EEAA  16   8   STA $3B           ; Seed the turn angle.
07:EEAC  16   8   SEP #$20
07:EEAE   8   8   LDA #$8C
07:EEB0   8   8   STA $16
07:EEB2   8   8   LDA #$0D
07:EEB4   8   8   JSL $08C690       ; Start script $0D in family $8C.
```

### 07:EEB8

Turn and move before testing the low flag nibble.

```asm
; Source    M   X   Instruction       Interpretation
07:EEB8   8   8   JSR $F0BA         ; Adjust the heading by two.
07:EEBB   8   8   JSR $F0FF         ; Generate the signed motion pair.
07:EEBE   8   8   JSL $00D9AF       ; Integrate that pair.
07:EEC2   8   8   JSL $08D752
07:EEC6   8   8   JSL $08CD5E       ; Refresh the secondary flags.
07:EECA   8   8   LDA $2B
07:EECC   8   8   AND #$0F
07:EECE   8   8   BNE $07:EED6      ; Any low bit in +$2B forces removal.
07:EED0   8   8   JSL $00D813
07:EED4   8   8   BCC $07:EEDB      ; Otherwise carry clear keeps the shot.
07:EED6   8   8   JSL $00DB67       ; Release.
07:EEDA   8   8   RTS
```

### 07:EF12

Subtype six shifts X by -16 and moves at -1536.

```asm
; Source    M   X   Instruction       Interpretation
07:EF12   8   8   REP #$20
07:EF14  16   8   LDA #$E1E5
07:EF17  16   8   STA $20           ; Store $E1E5.
07:EF19  16   8   LDA $05
07:EF1B  16   8   SEC
07:EF1C  16   8   SBC #$0010
07:EF1F  16   8   STA $05           ; Subtract sixteen pixels once.
07:EF21  16   8   LDA #$FA00
07:EF24  16   8   STA $1A           ; Write horizontal velocity.
07:EF26  16   8   STZ $1C           ; Set vertical velocity to zero.
07:EF28  16   8   SEP #$20
07:EF2A   8   8   LDA #$8C
07:EF2C   8   8   STA $16
07:EF2E   8   8   LDA #$12
07:EF30   8   8   JSL $08C690       ; Start script $12 in family $8C.
```

### 07:EF34

Linear movement until rejected.

```asm
; Source    M   X   Instruction       Interpretation
07:EF34   8   8   JSL $00D9AF       ; Integrate.
07:EF38   8   8   JSL $08D752       ; Run the common service.
07:EF3C   8   8   JSL $00D813
07:EF40   8   8   BCC $07:EF47      ; If carry is clear, continue.
07:EF42   8   8   JSL $00DB67       ; Otherwise release.
07:EF46   8   8   RTS
```

### 07:EF82

Subtype eight begins with a randomized horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
07:EF82   8   8   REP #$20
07:EF84  16   8   LDA #$E1D7
07:EF87  16   8   STA $20           ; Store $E1D7.
07:EF89  16   8   LDA $05
07:EF8B  16   8   SEC
07:EF8C  16   8   SBC #$0010
07:EF8F  16   8   STA $05           ; Subtract sixteen pixels once.
07:EF91  16   8   LDA #$FE00
07:EF94  16   8   STA $1A           ; Write speed -512.
07:EF96  16   8   STZ $1C           ; Clear upward speed.
07:EF98  16   8   SEP #$20
07:EF9A   8   8   LDA #$8C
07:EF9C   8   8   STA $16
07:EF9E   8   8   LDA #$0E
07:EFA0   8   8   JSL $08C690       ; Start script $0E.
07:EFA4   8   8   JSL $08CB42       ; Draw the countdown.
07:EFA8   8   8   AND #$1F
07:EFAA   8   8   CLC
07:EFAB   8   8   ADC #$10
07:EFAD   8   8   STA $39           ; Set 16 to 47 inclusive and continue into the first movement.
```

### 07:EFAF

Move and count down into a stationary interval.

```asm
; Source    M   X   Instruction       Interpretation
07:EFAF   8   8   JSL $00D9AF       ; Move even on the last travel call.
07:EFB3   8   8   JSL $08D752
07:EFB7   8   8   BNE $07:EFF3      ; A nonzero service result forces release.
07:EFB9   8   8   DEC $39
07:EFBB   8   8   BNE $07:EFC5      ; While nonzero keep moving on subsequent calls.
07:EFBD   8   8   LDA #$04
07:EFBF   8   8   STA $01           ; Switch to mode four.
07:EFC1   8   8   LDA #$14
07:EFC3   8   8   STA $39           ; Load 20.
07:EFC5   8   8   JSL $00D813
07:EFC9   8   8   BCC $07:EFD0      ; Carry clear survives.
07:EFCB   8   8   JSL $00DB67       ; Release.
07:EFCF   8   8   RTS
```

### 07:EFD9

Wait for 20 eligible calls without movement.

```asm
; Source    M   X   Instruction       Interpretation
07:EFD9   8   8   JSL $08D752
07:EFDD   8   8   BNE $07:EFF3      ; A nonzero result forces release.
07:EFDF   8   8   DEC $39
07:EFE1   8   8   BNE $07:EFED      ; Keep waiting until zero.
07:EFE3   8   8   LDA #$06
07:EFE5   8   8   STA $01           ; Switch to six.
07:EFE7   8   8   LDA #$0F
07:EFE9   8   8   JSL $08C690       ; Select script $0F.
07:EFED   8   8   JSL $00D813
07:EFF1   8   8   BCC $07:EFF8      ; Carry clear survives.
07:EFF3   8   8   JSL $00DB67       ; Shared release including the early nonzero branch from movement.
07:EFF7   8   8   RTS
```

### 07:F001

Wait for the script flag and attempt four new projectiles.

```asm
; Source    M   X   Instruction       Interpretation
07:F001   8   8   BIT $0F
07:F003   8   8   BPL $07:F051      ; Until +$0F is negative, only tick and refresh.
07:F005   8   8   LDA $7FCD9D
07:F009   8   8   INC A
07:F00A   8   8   STA $7FCD9D       ; Increment the shared parity byte.
07:F00E   8   8   AND #$01
07:F010   8   8   STA $3D           ; Start at zero or one using the new low bit.
07:F012   8   8   REP #$10
07:F014   8  16   JSL $00DB1C       ; Request a record from the same pool.
07:F018   8  16   BNE $07:F03A      ; On failure still consume this direction.
07:F01A   8  16   INC $0000,X       ; Activate the new record.
07:F01D   8  16   LDA #$2B
07:F01F   8  16   STA $000A,X       ; Same ID $2B.
07:F022   8  16   LDA #$0A
07:F024   8  16   STA $000B,X       ; Child offset $0A.
07:F027   8  16   LDA $3D
07:F029   8  16   STA $003D,X       ; Pass the direction byte.
07:F02C   8  16   REP #$20
07:F02E  16  16   LDA $05
07:F030  16  16   STA $0005,X       ; Copy integer X.
07:F033  16  16   LDA $08
07:F035  16  16   STA $0008,X       ; Copy integer Y.
07:F038  16  16   SEP #$20
07:F03A   8  16   INC $3D           ; Failed and successful calls both advance by two.
07:F03C   8  16   INC $3D
07:F03E   8  16   LDA $3D
07:F040   8  16   CMP #$08
07:F042   8  16   BMI $07:F014      ; Try indices 0,2,4,6 or 1,3,5,7.
07:F044   8  16   LDA #$75
07:F046   8  16   JSL $00851E       ; Issue the control request even after four failures.
07:F04A   8  16   SEP #$10
07:F04C   8   8   JSL $00DB67       ; Free the splitting record only after all attempts.
07:F050   8   8   RTS
```

### 07:F088

Subtype ten is a directional child.

```asm
; Source    M   X   Instruction       Interpretation
07:F088   8   8   REP #$20
07:F08A  16   8   LDA #$E1D7
07:F08D  16   8   STA $20           ; Store $E1D7.
07:F08F  16   8   SEP #$20
07:F091   8   8   JSR $F12B         ; Derive velocity using +$3D.
07:F094   8   8   LDA #$8C
07:F096   8   8   STA $16
07:F098   8   8   LDA #$10
07:F09A   8   8   JSL $08C690       ; Select script $10 in family $8C and fall through.
```

### 07:F09E

Move a split child immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:F09E   8   8   JSL $00D9AF       ; Integrate once per dispatch.
07:F0A2   8   8   JSL $08D752
07:F0A6   8   8   JSL $00D813
07:F0AA   8   8   BCC $07:F0B1      ; Accept on carry clear.
07:F0AC   8   8   JSL $00DB67       ; Otherwise release.
07:F0B0   8   8   RTS
```

### 07:EDEA

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EDEA   8   8   JSL $08C673       ; Tick the current script.
07:EDEE   8   8   JSL $00D859       ; Refresh the priority queue.
07:EDF2   8   8   RTS
```

### 07:EE69

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EE69   8   8   JSL $08C673       ; Tick the current script.
07:EE6D   8   8   JSL $00D859       ; Refresh the priority queue.
07:EE71   8   8   RTS
```

### 07:EEDB

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EEDB   8   8   JSL $08C673       ; Tick the current script.
07:EEDF   8   8   JSL $00D859       ; Refresh the priority queue.
07:EEE3   8   8   RTS
```

### 07:EF47

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EF47   8   8   JSL $08C673       ; Tick the current script.
07:EF4B   8   8   JSL $00D859       ; Refresh the priority queue.
07:EF4F   8   8   RTS
```

### 07:EFD0

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EFD0   8   8   JSL $08C673       ; Tick the current script.
07:EFD4   8   8   JSL $00D859       ; Refresh the priority queue.
07:EFD8   8   8   RTS
```

### 07:EFF8

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:EFF8   8   8   JSL $08C673       ; Tick the current script.
07:EFFC   8   8   JSL $00D859       ; Refresh the priority queue.
07:F000   8   8   RTS
```

### 07:F051

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:F051   8   8   JSL $08C673       ; Tick the current script.
07:F055   8   8   JSL $00D859       ; Refresh the priority queue.
07:F059   8   8   RTS
```

### 07:F0B1

Keep the projectile active.

```asm
; Source    M   X   Instruction       Interpretation
07:F0B1   8   8   JSL $08C673       ; Tick the current script.
07:F0B5   8   8   JSL $00D859       ; Refresh the priority queue.
07:F0B9   8   8   RTS
```

### 07:F0BA

Turn using a wrapped target difference.

```asm
; Source    M   X   Instruction       Interpretation
07:F0BA   8   8   REP #$20
07:F0BC  16   8   LDA $09DD
07:F0BF  16   8   SEC
07:F0C0  16   8   SBC $05
07:F0C2  16   8   STA $7F80         ; Write player X minus shot X.
07:F0C5  16   8   LDA $08
07:F0C7  16   8   SEC
07:F0C8  16   8   SBC $09E0
07:F0CB  16   8   STA $7F83         ; Write shot Y minus player Y.
07:F0CE  16   8   SEP #$20
07:F0D0   8   8   STZ $7F82         ; Zero the upper bytes of the operands.
07:F0D3   8   8   STZ $7F85
07:F0D6   8   8   LDA #$02
07:F0D8   8   8   LDY #$1F
07:F0DA   8   8   JSL $7E2683       ; Call the WRAM service with Y equal to $1F.
07:F0DE   8   8   REP #$20
07:F0E0  16   8   LDA $7F86
07:F0E3  16   8   SEC
07:F0E4  16   8   SBC $3B           ; Subtract the current heading from the result.
07:F0E6  16   8   AND #$01FF        ; Mask to nine bits.
07:F0E9  16   8   LSR A
07:F0EA  16   8   XBA
07:F0EB  16   8   CMP #$0000        ; The test now reflects bit eight of the wrapped difference.
07:F0EE  16   8   BPL $07:F0F8      ; Clear means add two, including exact equality.
07:F0F0  16   8   DEC $3B           ; Four decrements before the common two increments yield a net -2.
07:F0F2  16   8   DEC $3B
07:F0F4  16   8   DEC $3B
07:F0F6  16   8   DEC $3B
07:F0F8  16   8   INC $3B           ; Apply the two increments. The stored word is not masked here.
07:F0FA  16   8   INC $3B
07:F0FC  16   8   SEP #$20
07:F0FE   8   8   RTS
```

### 07:F0FF

Convert steering heading to a motion pair.

```asm
; Source    M   X   Instruction       Interpretation
07:F0FF   8   8   REP #$20
07:F101  16   8   LDA $3B
07:F103  16   8   STA $7F80         ; Copy the heading word.
07:F106  16   8   LDA #$0200
07:F109  16   8   STA $7F83         ; Request magnitude 512.
07:F10C  16   8   SEP #$20
07:F10E   8   8   STZ $7F82         ; Clear both operand extension bytes.
07:F111   8   8   STZ $7F85
07:F114   8   8   LDA #$02
07:F116   8   8   LDY #$10
07:F118   8   8   JSL $7E2683       ; Call the WRAM service with Y equal to $10.
07:F11C   8   8   REP #$20
07:F11E  16   8   LDA $7F86
07:F121  16   8   STA $1A           ; Store the horizontal result.
07:F123  16   8   LDA $7F89
07:F126  16   8   STA $1C           ; Store the upward result.
07:F128  16   8   SEP #$20
07:F12A   8   8   RTS
```

### 07:F12B

Convert a split direction to a motion pair.

```asm
; Source    M   X   Instruction       Interpretation
07:F12B   8   8   REP #$20
07:F12D  16   8   LDA $3D           ; Read a word at the byte selector.
07:F12F  16   8   ASL A
07:F130  16   8   TAX               ; The byte index keeps only low bits of the doubled value.
07:F131  16   8   LDA $E1E9,X       ; Read a little endian heading using the data bank.
07:F134  16   8   STA $7F80
07:F137  16   8   LDA #$0300
07:F13A  16   8   STA $7F83         ; Request magnitude 768.
07:F13D  16   8   SEP #$20
07:F13F   8   8   STZ $7F82
07:F142   8   8   STZ $7F85
07:F145   8   8   LDA #$02
07:F147   8   8   LDY #$10
07:F149   8   8   JSL $7E2683       ; Same WRAM service with Y equal to $10.
07:F14D   8   8   REP #$20
07:F14F  16   8   LDA $7F86
07:F152  16   8   STA $1A           ; Store the horizontal result.
07:F154  16   8   LDA $7F89
07:F157  16   8   STA $1C           ; Store the upward result.
07:F159  16   8   SEP #$20
07:F15B   8   8   RTS
```

### 80:D15A

Full scan of eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin at $1318.
80:D15F  16   8   TCD               ; Set direct page to this record.
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip when status is zero.
80:D166   8   8   JSR $D1AA         ; Dispatch with integer position backup.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Nonzero transfers to the restricted scan tail.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Next record at +64.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Stop before $1518.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD               ; Install the slot direct page.
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty records.
80:D188   8   8   BPL $80:D18F      ; Positive status can only refresh the draw queue.
80:D18A   8   8   JSR $D1B4         ; Negative status dispatches without position backup.
80:D18D   8   8   BRA $80:D197      ; Rejoin the restricted scan.
```

### 80:D18F

Refresh positive statuses and handle scan switching.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip refresh when +$0E is nonnegative.
80:D193   8   8   JSL $00D859       ; Refresh eligibility only.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A cleared selector rejoins the full scan tail.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Advance 64 bytes.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Stop before $1518.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Dispatch through the bank $80 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y.
80:D1B4  16   8   SEP #$20          ; Restricted entry starts here.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the high bit of +$0E.
80:D1BA   8   8   LDA $0A           ; Read ID $2B.
80:D1BC   8   8   ASL A             ; Double in byte A.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Tail jump through offset $56, preserving the scan return address.
```

### 00:DB1C

Allocate one non-stage projectile record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X       ; Test status and mode together.
00:DB24  16  16   BEQ $00:DAFF      ; First zero word returns via $DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Next record at +64.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Scan while below $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; No space returns one with Z clear.
00:DB35   8  16   RTL
```

### 00:DAFF

Return a free slot in wide X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force Z set and byte A.
00:DB01   8  16   RTL
```

### 00:DB67

Release the projectile without erasing its coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and mode.
00:DB6B  16   8   STZ $02           ; Clear secondary state.
00:DB6D  16   8   STZ $0E           ; Clear visibility and script flags.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D813

Outer bounds test used for retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Require X plus 64 below 384.
00:D822  16   8   BCS $00:D831      ; Keep carry set on failure.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Require Y plus 64 below 352.
00:D831  16   8   SEP #$20          ; Restore byte A without changing carry.
00:D833   8   8   RTL
```

### 00:D859

Test a smaller window for draw eligibility.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Subtract camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject when X plus 32 reaches 320 unsigned.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Subtract camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept when Y plus 16 is below 256 unsigned.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Rejection clears +$0E without freeing the record.
00:D87D   8   8   RTL
```

### 00:D87E

Mark a visible record and select its queue.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark with $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read priority, initialized to zero here.
00:D888   8   8   BPL $00:D88C      ; A negative byte selects offset ten instead.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Continue through the bank $00 queue table.
```

### 00:D93A

Form two while horizontal speed is negative.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF
00:D943  16   8   SBC $1C
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Subtract unsigned +$1E from the vertical word.
00:D94B  16   8   CLC
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF
00:D951  16   8   ADC $1A
00:D953  16   8   STA $1A           ; Add unsigned +$1F to the horizontal word.
00:D955  16   8   BRA $00:D9B0      ; Integrate the modified pair.
```

### 00:D974

Form two after horizontal speed reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D974   8   8   PHP
00:D975   8   8   REP #$20
00:D977  16   8   CLC
00:D978  16   8   LDA $1E
00:D97A  16   8   AND #$00FF
00:D97D  16   8   ADC $1C
00:D97F  16   8   STA $1C           ; Add +$1E to vertical velocity instead of subtracting it.
00:D981  16   8   CLC
00:D982  16   8   LDA $1F
00:D984  16   8   AND #$00FF
00:D987  16   8   ADC $1A
00:D989  16   8   STA $1A           ; Continue adding +$1F to horizontal velocity.
00:D98B  16   8   BRA $00:D9B0      ; Integrate the modified pair.
```

### 00:D98D

Form zero movement.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF
00:D996  16   8   SBC $1C
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Subtract unsigned +$1E from vertical velocity.
00:D99E  16   8   BRA $00:D9B0      ; Integrate without changing horizontal speed.
```

### 00:D9AF

Integrate signed velocity into both three-byte positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save flags when no acceleration step is needed.
00:D9B0   8   8   REP #$21          ; Shared tail also entered with saved flags from acceleration.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add velocity to X fraction and integer low byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Use $FF as the high term for negative horizontal velocity.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Include carry in the integer high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract positive-up velocity from the Y low word.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Sign-extend negative upward velocity.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Write the high result with propagated borrow.
00:D9E1   8   8   PLP               ; Restore flags.
```

### 00:D9E2

Return after integrating.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return to the projectile code.
```

### 00:8036

Establish the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036   8   8   SEP #$30          ; Select byte registers.
00:8038   8   8   LDA #$06          ; Load six.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install $06 via the stack.
```

### 08:D752

Check eligibility and seek player contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 bypasses the test.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Zero +$0E bypasses it.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A nonzero shared block byte also bypasses it.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Either player flag can select the alternate target.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; Otherwise use player base $09D8.
08:D76E   8  16   JSL $08D865
08:D772   8  16   BCC $08:D795      ; Carry clear returns zero.
08:D774   8  16   JMP $D963         ; Continue to the player response.
```

### 08:D777

Check alternate target contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require an active record.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Require the second field clear.
08:D781   8  16   LDX #$0CC8        ; Select base $0CC8.
08:D784   8  16   JSL $08D865
08:D788   8  16   BCC $08:D795      ; Carry clear returns zero.
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Choose a response by $0CD2.
08:D78F   8  16   JMP $DA72         ; Nonzero response.
```

### 08:D792

Alternate target with clear $0CD2.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Continue to its response.
```

### 08:D795

Return no contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10
08:D797   8   8   LDA #$00          ; Force zero with byte indexes restored.
08:D799   8   8   RTL
```

### 08:D7D0

Return when +$27 is zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Force zero with byte registers restored.
08:D7D4   8   8   RTL
```

### 03:D3EE

External parent copies its own selector into a new projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:D3EE   8   8   LDA $7FCD95
03:D3F2   8   8   ASL A             ; Double the global request.
03:D3F3   8   8   CMP $36
03:D3F5   8   8   BNE $03:D42A      ; A mismatch leaves it pending.
03:D3F7   8   8   JSL $00DB1C       ; Search the projectile pool.
03:D3FB   8   8   BNE $03:D422      ; Failed allocation still consumes the global request.
03:D3FD   8   8   INC $0000,X       ; Activate the new slot.
03:D400   8   8   LDA #$2B
03:D402   8   8   STA $000A,X       ; Supply ID $2B.
03:D405   8   8   LDA $36
03:D407   8   8   STA $000B,X       ; Copy the parent byte offset unchanged.
03:D40A   8   8   REP #$20
03:D40C  16   8   LDA $05
03:D40E  16   8   STA $0005,X       ; Copy integer X.
03:D411  16   8   LDA $08
03:D413  16   8   STA $0008,X       ; Copy integer Y.
03:D416  16   8   SEP #$30
03:D418   8   8   LDA $36
03:D41A   8   8   LSR A
03:D41B   8   8   CLC
03:D41C   8   8   ADC #$70
03:D41E   8   8   JSL $00851E       ; Send a control request indexed by half the selector.
03:D422   8   8   SEP #$30
03:D424   8   8   LDA #$FF
03:D426   8   8   STA $7FCD95       ; Clear the global request to $FF after either allocation result.
03:D42A   8   8   RTS
```

### 02:CFEA

A separate parent explicitly requests the delayed split.

```asm
; Source    M   X   Instruction       Interpretation
02:CFEA   8   8   LDA #$5A
02:CFEC   8   8   STA $36
02:CFEE   8   8   LDA #$3C
02:CFF0   8   8   STA $33           ; Set its own countdown to 60.
02:CFF2   8   8   LDA #$02
02:CFF4   8   8   STA $03           ; Advance the parent step.
02:CFF6   8   8   LDA #$09
02:CFF8   8   8   JSL $08C690       ; Select parent script nine.
02:CFFC   8   8   LDA #$08
02:CFFE   8   8   STA $7FCD96       ; Publish state eight.
02:D002   8   8   JSL $00DB1C       ; Request a projectile.
02:D006   8   8   BNE $02:D030      ; On failure enter the countdown without retrying.
02:D008   8   8   INC $0000,X
02:D00B   8   8   LDA #$2B
02:D00D   8   8   STA $000A,X       ; Write ID $2B.
02:D010   8   8   LDA #$08
02:D012   8   8   STA $000B,X       ; Set subtype eight.
02:D015   8   8   REP #$21
02:D017  16   8   LDA $05
02:D019  16   8   ADC #$0003
02:D01C  16   8   STA $0005,X       ; Copy integer X plus three.
02:D01F  16   8   LDA $08
02:D021  16   8   CLC
02:D022  16   8   ADC #$000A
02:D025  16   8   STA $0008,X       ; Copy integer Y plus ten.
02:D028  16   8   SEP #$30
02:D02A   8   8   LDA #$74
02:D02C   8   8   JSL $00851E       ; Send a control request on success.
02:D030   8   8   SEP #$30
02:D032   8   8   DEC $33           ; Decrement on this same dispatch.
02:D034   8   8   BNE $02:D040      ; Skip the transition until zero.
02:D036   8   8   LDA #$00
02:D038   8   8   STA $02           ; Reset parent action.
02:D03A   8   8   LDA #$04
02:D03C   8   8   STA $7FCD96       ; Publish state four.
02:D040   8   8   JSL $08C673       ; Tick the parent script.
02:D044   8   8   RTS
```

### 03:D1BF

Create four subtype two actor records for the external requests.

```asm
; Source    M   X   Instruction       Interpretation
03:D1BF   8  16   LDY #$0000        ; Start a wide counter at zero.
03:D1C2   8  16   JSL $00DAE5       ; Search the distinct $0D18 pool.
03:D1C6   8  16   INC $0000,X       ; The code immediately writes through X without testing failure.
03:D1C9   8  16   LDA #$61
03:D1CB   8  16   STA $000A,X       ; Set local actor ID $61.
03:D1CE   8  16   LDA #$02
03:D1D0   8  16   STA $000B,X       ; Set actor subtype two.
03:D1D3   8  16   TYA
03:D1D4   8  16   STA $0036,X       ; Supply selector 0,2,4,6.
03:D1D7   8  16   REP #$20
03:D1D9  16  16   TDC
03:D1DA  16  16   STA $0034,X       ; Save the current direct-page address as owner.
03:D1DD  16  16   SEP #$20
03:D1DF   8  16   INY
03:D1E0   8  16   INY
03:D1E1   8  16   CPY #$0008
03:D1E4   8  16   BNE $03:D1C2      ; Repeat until Y reaches eight.
```

### 00:DAE5

Distinguish the actor allocator from the eight-slot projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30
00:DAE7  16  16   LDX #$0D18        ; Begin at $0D18.
00:DAEA  16  16   LDA $0000,X
00:DAED  16  16   BEQ $00:DAFF      ; A free word uses the same success return.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance 64 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; Stop before $10D8.
00:DAF8  16  16   BCC $00:DAEA
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Nonzero failure retains X at the limit.
00:DAFE   8  16   RTL
```

### 03:D38C

Initialize one emitter linked to its owner.

```asm
; Source    M   X   Instruction       Interpretation
03:D38C   8   8   LDA #$02
03:D38E   8   8   STA $01           ; Commit mode two.
03:D390   8   8   STZ $28
03:D392   8   8   STZ $30
03:D394   8   8   LDA #$01
03:D396   8   8   STA $0E           ; Set +$0E to one.
03:D398   8   8   LDA #$20
03:D39A   8   8   STA $27           ; Initialize the contact byte.
03:D39C   8   8   LDA #$04
03:D39E   8   8   STA $26
03:D3A0   8   8   REP #$20
03:D3A2  16   8   LDA $36
03:D3A4  16   8   AND #$00FF        ; Zero-extend its selector.
03:D3A7  16   8   ASL A
03:D3A8  16   8   ADC #$DB63
03:D3AB  16   8   STA $20           ; Store $DB63 plus twice the selector.
03:D3AD  16   8   SEP #$20
03:D3AF   8   8   STZ $02           ; Clear +$02.
```

### 03:D3B1

Follow the owner before testing the global request.

```asm
; Source    M   X   Instruction       Interpretation
03:D3B1   8   8   LDA $7FCD94
03:D3B5   8   8   BEQ $03:D3BB      ; If zero leave +$28 intact.
03:D3B7   8   8   LDA #$1D
03:D3B9   8   8   STA $28           ; Otherwise store $1D.
03:D3BB   8   8   REP #$31
03:D3BD  16  16   LDA $36
03:D3BF  16  16   AND #$00FF
03:D3C2  16  16   ASL A
03:D3C3  16  16   TAY               ; Index four position pairs by twice the even selector.
03:D3C4  16  16   LDX $34           ; Load the owner pointer.
03:D3C6  16  16   LDA $0005,X
03:D3C9  16  16   CLC
03:D3CA  16  16   ADC $DB73,Y       ; Add the horizontal offset.
03:D3CD  16  16   STA $05
03:D3CF  16  16   LDA $0008,X
03:D3D2  16  16   CLC
03:D3D3  16  16   ADC $DB75,Y       ; Add the vertical offset.
03:D3D6  16  16   STA $08
03:D3D8  16  16   SEP #$30
03:D3DA   8   8   JSL $08D752       ; Test contact.
03:D3DE   8   8   JSL $08D79A
03:D3E2   8   8   BEQ $03:D3EE      ; Zero proceeds to the request test.
03:D3E4   8   8   LDA $27
03:D3E6   8   8   AND #$7F
03:D3E8   8   8   BNE $03:D3EE      ; So does any low health bit.
03:D3EA   8   8   LDA #$04
03:D3EC   8   8   STA $01           ; Even after selecting mode four, this call falls into the request test.
```

### 02:CCD6

Related initialization of shared communication bytes.

```asm
; Source    M   X   Instruction       Interpretation
02:CCD6   8   8   LDA #$FF
02:CCD8   8   8   STA $7FCD95       ; Set the request to $FF.
02:CCDC   8   8   LDA #$00
02:CCDE   8   8   STA $7FCD96       ; Clear $7FCD96.
02:CCE2   8   8   STA $7FCD9D       ; Clear split parity.
```

### 02:CE78

Derive a request index from a vertical coordinate.

```asm
; Source    M   X   Instruction       Interpretation
02:CE78   8   8   REP #$20
02:CE7A  16   8   LDY #$00
02:CE7C  16   8   LDA $08
02:CE7E  16   8   SEC
02:CE7F  16   8   SBC #$0139        ; Subtract 313 at word width.
02:CE82  16   8   SEP #$20
02:CE84   8   8   BEQ $02:CE8C      ; The initial equality uses word subtraction flags.
02:CE86   8   8   INY               ; Count a 30-pixel step.
02:CE87   8   8   SEC
02:CE88   8   8   SBC #$1E          ; Subsequent steps subtract in byte A.
02:CE8A   8   8   BRA $02:CE84      ; No explicit range limit on the loop.
```

### 02:CE8C

Publish the selector before testing the indexed flag.

```asm
; Source    M   X   Instruction       Interpretation
02:CE8C   8   8   TYA
02:CE8D   8   8   STA $7FCD95       ; Write the step count.
02:CE91   8   8   TAX
02:CE92   8   8   LDA $7FCD98,X     ; Read one byte at $7FCD98 plus the index.
02:CE96   8   8   BEQ $02:CE9B      ; Zero continues the parent.
02:CE98   8   8   STZ $02           ; Otherwise clear its action.
02:CE9A   8   8   RTS
```

### 02:CE9B

Begin the accepted request path.

```asm
; Source    M   X   Instruction       Interpretation
02:CE9B   8   8   LDA #$78
02:CE9D   8   8   STA $36           ; Store 120 in the parent countdown.
```

### 00:CE41

Install the WRAM command code.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; Begin at byte $014E.
00:CE46   8  16   LDA $00CCF2,X     ; Read the ROM source plus X.
00:CE4A   8  16   STA $7E2680,X     ; Write the WRAM target plus X.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46      ; Include byte zero.
00:CE51   8  16   SEP #$10          ; Restore byte indexes.
00:CE53   8   8   RTL
```

### 00:CCF5

Command stub three bytes into that transfer.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; The branch to ROM-relative $00CD47 becomes $7E26D5 when executed at $7E2683.
```

### 80:D221

Place the producer ID in its distinct actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; Load an actor ID.
80:D223   8   8   ASL A             ; Double it in byte A.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use the actor table, where $61 selects offset $C2.
```

### 80:FE36

Invoke actor $61.

```asm
; Source    M   X   Instruction       Interpretation
80:FE36   8   8   JSL $03D0CE       ; Jump by long call to the producer family.
80:FE3A   8   8   RTS               ; Return to the actor loop.
```

### 03:D0CE

Select the actor variant.

```asm
; Source    M   X   Instruction       Interpretation
03:D0CE   8   8   LDX $0B           ; Read the variant offset.
03:D0D0   8   8   JSR ($D0D4,X)     ; Two selects the emitter path.
03:D0D3   8   8   RTL               ; Return long.
```

### 03:D37D

Enter the emitter mode table.

```asm
; Source    M   X   Instruction       Interpretation
03:D37D   8   8   LDX $01           ; Load a second raw offset.
03:D37F   8   8   JMP ($D382,X)     ; Select among five words.
```

### 00:CD47

Start the command through the installed copy.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA
00:CD48  7E:26D6   8   8   LDA $007F5E       ; Read the busy flag.
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait while bit six is set.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Store original A.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E       ; Clear $7F4E.
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Transfer the low control bit.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Submit the command from Y.
```

### 02:CFE1

Dispatch the parent before the explicit split request.

```asm
; Source    M   X   Instruction       Interpretation
02:CFE1   8   8   LDX $03           ; Use parent step +$03.
02:CFE3   8   8   JMP ($CFE6,X)     ; Index two bank $02 words.
```

### 00:D8B0

Handle priority offset zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; At 32 entries skip insertion without clearing +$0E.
00:D8B7   8   8   ASL A             ; Double the queue index.
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC               ; Use this direct-page address.
00:D8BC  16   8   STA $0740,X       ; Append the address word.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Count successful insertions.
00:D8C4   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`

## Open questions

- The labels describe control flow only. No named encounter, exact runtime sequence or managed parity is asserted. The cited actor files establish shared conventions and separate projectile cases.
- Low bank $00 and its $80 ROM mirror represent the same code. The data tables assume DBR $06. Only the table reads and CX4 command interface are interpreted. Exact coprocessor results, frame order and script timing have not been observed.
- The turn routine compares a masked difference but does not mask the stored angle on increment or decrement. For equal headings it still turns by two. The low velocity words and coordinate fractions can wrap.
- Contact dispatch is traced through the eligibility and target branches. The receiver responses and the producer lifecycles beyond the request paths are outside this note.
- The emitter creator assumes a free actor slot and writes through X without testing the returned flag. Whether that pool can be full at this point remains open. The placed subtype-zero ancestor is context only. Its full initialization path and scene timing are not traced here.
