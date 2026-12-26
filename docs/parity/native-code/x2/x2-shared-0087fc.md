# X2 — Scene transition HDMA reset and mask publication order

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Sixteen bank-zero near calls reach $00:87FC. In the reviewed paths M and X are both eight bits. Eight absolute byte stores clear the seven HDMA activity bytes and the hardware enable register. They leave all 42 parameter bytes, the software mask $00C4 and the separate staging interval intact. There is no register or carry result. The ordinary NMI path rebuilds the mask before it can publish it. A skipped transfer group leaves the old software mask untouched. Offset four runs the rebuild without taking the common publication path. The two adjacent state entries selected by $00:9201 also differ in timing. State one resets before scheduling a delay, while state two schedules the delay first and resets only after resumption.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM mirror | $08D1 + 7*i | 49 | Seven consecutive records through $0901. Logical index i ranges from zero to six. The corresponding hardware channel is 7 minus i. All seven headers are reset without advancing a cursor or consulting their contents. | `00:87FC`, `00:880E`, `08:815E`, `08:818F`, `08:8194` |
| Descriptor at $08D1 + 7*i | +$00 | 1 | Any nonzero activity byte enables programming. Header addresses in order are $08D1, $08D8, $08DF, $08E6, $08ED, $08F4 and $08FB. An inactive record supplies a zero bit regardless of its retained mode or addresses. | `00:87FC`, `00:87FF`, `00:8802`, `00:8805`, `00:8808`, `00:880B`, `00:880E`, `08:8161` |
| Descriptor at $08D1 + 7*i | +$01 | 1 | Transfer control copied to $4300 plus sixteen times the channel. Retained on a normal scene reset. The pause save path clears this byte as part of a word. | `08:8166`, `08:8169`, `00:C6DD` |
| Descriptor at $08D1 + 7*i | +$02 | 1 | Destination register selector copied to hardware offset one only for an active record. | `08:816C`, `08:816F` |
| Descriptor at $08D1 + 7*i | +$03 | 3 | Variable little-endian table address. Bytes three and four give the offset, byte five supplies the bank. These are copied into channel registers two, three and four. The reset keeps the pointer bytes intact. | `08:8172`, `08:8175`, `08:8178`, `08:817B`, `08:817E`, `08:8181` |
| Descriptor at $08D1 + 7*i | +$06 | 1 | Indirect source bank copied to hardware offset seven. It is separate from the preceding table bank. | `08:8184`, `08:8187` |
| Hardware registers | $420C | 1 | HDMAEN, zeroed immediately on this call. The admitted primary NMI path separately writes the rebuilt mask. When the mask is zero, the following copy is skipped by testing Z from the load. | `00:8811`, `08:80BB`, `08:8316`, `08:8319` |
| Direct page zero | $C4 | 1 | Cached mask. The opening caller clears it twice, independently of $87FC. An admitted rebuild clears it and inserts one carry bit per record, then shifts in a zero for channel zero. The active bits are $80 through $02. | `00:88AA`, `00:88AC`, `08:8158`, `08:818B`, `08:819A`, `08:8314` |
| Direct page zero | $A3 | 1 | The companion $86CD sets bits zero through two before transferring to the scheduler. The reset itself does not update this byte. | `00:86D2`, `00:86D4` |
| Task slot at index $A0 | +$30 | 2 | Low byte state two, high byte delay one, written on the path from $86CD through $815F. This yield separates adjacent reset sites in the restart and scene paths. | `00:8166`, `00:8175`, `00:8177`, `00:9D3F` |
| Task slot at index $A0 | +$34 | 2 | Stack pointer saved after pushing the byte indexes and status on this path. Restoration reloads the prior width flags before returning to the task. | `00:8161`, `00:817A`, `00:8150`, `00:8153` |
| Low memory | $09CE and $09D0 | 1 | Either nonzero byte blocks both mask rebuild and publication on the shared path reached by display offsets zero and two. Offset four bypasses this pair of gates. | `08:8303`, `08:8306`, `08:8309`, `08:833F` |
| Low memory | $09D1 | 1 | Byte offset into the three near words at runtime $7E:22F2 when $09D5 is zero. Otherwise the dispatcher retains offset four. | `00:88A7`, `08:82E0`, `08:82E2`, `08:82EC`, `08:82EF` |
| Low memory | $0952 | 80 | Staging interval ending at $09A1. The ordinary publication path copies to $0902 through $0951 only with nonzero mask. The scene reset clears neither interval. | `08:8319`, `08:831D`, `08:8320`, `08:8326` |
| Pause save area in bank $7F | $B600 | 49 | Copy of the complete descriptor array. Restoration can reintroduce saved activity bytes without writing HDMAEN in that helper. | `00:C6C7`, `00:C6CD`, `00:C6FD`, `00:C706` |
| Pause save area in bank $7F | $B680 | 80 | Separate copy of the staging interval. The pause path saves and restores this area together with the descriptors. | `00:C6D3`, `00:C6D9`, `00:C709`, `00:C712` |
| Scene direct page | +$3C | 1 | State byte doubled for $9204. States one and two reach the same descriptor reset on different sides of a scheduler yield. | `00:91FD`, `00:9201`, `00:9226`, `00:EA43` |
| Stage direct page | +$D2 | 1 | Entry latch at the stage selector. Only zero reaches $96CB. The later $1FD2 decision is a separate absolute byte. | `00:96BF`, `00:96C1`, `00:96C3`, `00:96D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8895` | `9D 88` | `00` | `00:889D` | `00:8876` | Opening offset zero directly clears $C4 before the descriptor calls. |
| `00:889B` | `21 8E` | `00` | `00:8E21` | `00:8876` | Opening offset six uses the +$3A guard. |
| `00:9204` | `0A 92` | `00` | `00:920A` | `00:9201` | State zero selects the clear and transfer path. |
| `00:9206` | `16 92` | `00` | `00:9216` | `00:9201` | State one resets at $9226 before yielding through $86CD. |
| `00:9208` | `3A 92` | `00` | `00:923A` | `00:9201` | State two calls $EA36, yielding through $86CD before resetting at $EA43. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Stage phase zero checks +$D2 before the reset. |
| `00:A7F3` | `03 A8` | `00` | `00:A803` | `00:A7C8` | Scene offset zero leads to $A817 after initialization. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Offset four directly calls the relocated descriptor service. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Offset four also calls the second relocated service. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | Runtime $7E:22F2 offset zero enters the timing path, source $08:82F8. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Runtime $7E:22F2 offset two selects the code at source $08:8332. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Runtime $7E:22F2 offset four selects the code at source $08:833F. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Near call from the WRAM copy to the transfer group with the descriptor loop. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Near call from the WRAM copy, source target $08:819D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Near call from the WRAM copy, source target $08:8388. |
| `00:88B1` | `AF 87` | `00` | `00:87AF` | `00:88B0` | Identify the separate hardware-only clear preceding many calls. |
| `00:88B6` | `AF 87` | `00` | `00:87AF` | `00:88B5` | Identify the separate hardware-only clear preceding many calls. |
| `00:88B9` | `9D 85` | `00` | `00:859D` | `00:88B8` | Confirm byte width before the common caller sequence. |
| `00:88BC` | `55 DA` | `00` | `00:DA55` | `00:88BB` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:88BF` | `FC 87` | `00` | `00:87FC` | `00:88BE` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:88C2` | `CD 86` | `00` | `00:86CD` | `00:88C1` | Request setup work and transfer to the yielding entry. |
| `00:89FF` | `AF 87` | `00` | `00:87AF` | `00:89FE` | Identify the separate hardware-only clear preceding many calls. |
| `00:8A04` | `AF 87` | `00` | `00:87AF` | `00:8A03` | Identify the separate hardware-only clear preceding many calls. |
| `00:8A07` | `9D 85` | `00` | `00:859D` | `00:8A06` | Confirm byte width before the common caller sequence. |
| `00:8A0A` | `55 DA` | `00` | `00:DA55` | `00:8A09` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:8A0D` | `FC 87` | `00` | `00:87FC` | `00:8A0C` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:8A10` | `CD 86` | `00` | `00:86CD` | `00:8A0F` | Request setup work and transfer to the yielding entry. |
| `00:8E41` | `AF 87` | `00` | `00:87AF` | `00:8E40` | Identify the separate hardware-only clear preceding many calls. |
| `00:8E46` | `AF 87` | `00` | `00:87AF` | `00:8E45` | Identify the separate hardware-only clear preceding many calls. |
| `00:8E49` | `68 85` | `00` | `00:8568` | `00:8E48` | Establish both byte widths on the extra defaults path. |
| `00:8E4C` | `9D 85` | `00` | `00:859D` | `00:8E4B` | Confirm byte width before the common caller sequence. |
| `00:8E4F` | `55 DA` | `00` | `00:DA55` | `00:8E4E` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:8E52` | `FC 87` | `00` | `00:87FC` | `00:8E51` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:8E55` | `CD 86` | `00` | `00:86CD` | `00:8E54` | Request setup work and transfer to the yielding entry. |
| `00:9067` | `AF 87` | `00` | `00:87AF` | `00:9066` | Identify the separate hardware-only clear preceding many calls. |
| `00:906C` | `AF 87` | `00` | `00:87AF` | `00:906B` | Identify the separate hardware-only clear preceding many calls. |
| `00:906F` | `68 85` | `00` | `00:8568` | `00:906E` | Establish both byte widths on the extra defaults path. |
| `00:9072` | `9D 85` | `00` | `00:859D` | `00:9071` | Confirm byte width before the common caller sequence. |
| `00:9075` | `55 DA` | `00` | `00:DA55` | `00:9074` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:9078` | `FC 87` | `00` | `00:87FC` | `00:9077` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:907B` | `CD 86` | `00` | `00:86CD` | `00:907A` | Request setup work and transfer to the yielding entry. |
| `00:9219` | `AF 87` | `00` | `00:87AF` | `00:9218` | Identify the separate hardware-only clear preceding many calls. |
| `00:921E` | `AF 87` | `00` | `00:87AF` | `00:921D` | Identify the separate hardware-only clear preceding many calls. |
| `00:9221` | `9D 85` | `00` | `00:859D` | `00:9220` | Confirm byte width before the common caller sequence. |
| `00:9224` | `55 DA` | `00` | `00:DA55` | `00:9223` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:9227` | `FC 87` | `00` | `00:87FC` | `00:9226` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:922A` | `CD 86` | `00` | `00:86CD` | `00:9229` | Request setup work and transfer to the yielding entry. |
| `00:969B` | `AF 87` | `00` | `00:87AF` | `00:969A` | Identify the separate hardware-only clear preceding many calls. |
| `00:96A0` | `AF 87` | `00` | `00:87AF` | `00:969F` | Identify the separate hardware-only clear preceding many calls. |
| `00:96A3` | `9D 85` | `00` | `00:859D` | `00:96A2` | Confirm byte width before the common caller sequence. |
| `00:96A6` | `55 DA` | `00` | `00:DA55` | `00:96A5` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:96A9` | `FC 87` | `00` | `00:87FC` | `00:96A8` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:96AC` | `CD 86` | `00` | `00:86CD` | `00:96AB` | Request setup work and transfer to the yielding entry. |
| `00:96C6` | `9D 85` | `00` | `00:859D` | `00:96C5` | Confirm byte width before the common caller sequence. |
| `00:96C9` | `55 DA` | `00` | `00:DA55` | `00:96C8` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:96CC` | `FC 87` | `00` | `00:87FC` | `00:96CB` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:96CF` | `CD 86` | `00` | `00:86CD` | `00:96CE` | Request setup work and transfer to the yielding entry. |
| `00:9738` | `AF 87` | `00` | `00:87AF` | `00:9737` | Identify the separate hardware-only clear preceding many calls. |
| `00:973D` | `AF 87` | `00` | `00:87AF` | `00:973C` | Identify the separate hardware-only clear preceding many calls. |
| `00:9740` | `9D 85` | `00` | `00:859D` | `00:973F` | Confirm byte width before the common caller sequence. |
| `00:9743` | `55 DA` | `00` | `00:DA55` | `00:9742` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:9746` | `FC 87` | `00` | `00:87FC` | `00:9745` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:9749` | `CD 86` | `00` | `00:86CD` | `00:9748` | Request setup work and transfer to the yielding entry. |
| `00:99CC` | `AF 87` | `00` | `00:87AF` | `00:99CB` | Identify the separate hardware-only clear preceding many calls. |
| `00:99D1` | `AF 87` | `00` | `00:87AF` | `00:99D0` | Identify the separate hardware-only clear preceding many calls. |
| `00:99D4` | `9D 85` | `00` | `00:859D` | `00:99D3` | Confirm byte width before the common caller sequence. |
| `00:99D7` | `55 DA` | `00` | `00:DA55` | `00:99D6` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:99DA` | `FC 87` | `00` | `00:87FC` | `00:99D9` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:99DD` | `CD 86` | `00` | `00:86CD` | `00:99DC` | Request setup work and transfer to the yielding entry. |
| `00:9C2F` | `AF 87` | `00` | `00:87AF` | `00:9C2E` | Identify the separate hardware-only clear preceding many calls. |
| `00:9C39` | `9D 85` | `00` | `00:859D` | `00:9C38` | Confirm byte width before the common caller sequence. |
| `00:9C3C` | `55 DA` | `00` | `00:DA55` | `00:9C3B` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:9C3F` | `FC 87` | `00` | `00:87FC` | `00:9C3E` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:9C47` | `CD 86` | `00` | `00:86CD` | `00:9C46` | Request setup work and transfer to the yielding entry. |
| `00:9C4A` | `5F 81` | `00` | `00:815F` | `00:9C49` | Yield with the caller widths saved. |
| `00:9D2C` | `9D 85` | `00` | `00:859D` | `00:9D2B` | Confirm byte width before the common caller sequence. |
| `00:9D2F` | `FC 87` | `00` | `00:87FC` | `00:9D2E` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:9D36` | `00 80 01` | encoded | `01:8000` | `00:9D35` | First bank-one entry after the restart reset. |
| `00:9D3C` | `11 80 01` | encoded | `01:8011` | `00:9D3B` | Second bank-one entry after the restart reset. |
| `00:9D40` | `5F 81` | `00` | `00:815F` | `00:9D3F` | Yield with the caller widths saved. |
| `00:9D45` | `AF 87` | `00` | `00:87AF` | `00:9D44` | Identify the separate hardware-only clear preceding many calls. |
| `00:9D4A` | `AF 87` | `00` | `00:87AF` | `00:9D49` | Identify the separate hardware-only clear preceding many calls. |
| `00:9D4D` | `9D 85` | `00` | `00:859D` | `00:9D4C` | Confirm byte width before the common caller sequence. |
| `00:9D50` | `55 DA` | `00` | `00:DA55` | `00:9D4F` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:9D53` | `FC 87` | `00` | `00:87FC` | `00:9D52` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:9D56` | `CD 86` | `00` | `00:86CD` | `00:9D55` | Request setup work and transfer to the yielding entry. |
| `00:A1CF` | `AF 87` | `00` | `00:87AF` | `00:A1CE` | Identify the separate hardware-only clear preceding many calls. |
| `00:A1D4` | `AF 87` | `00` | `00:87AF` | `00:A1D3` | Identify the separate hardware-only clear preceding many calls. |
| `00:A1D7` | `9D 85` | `00` | `00:859D` | `00:A1D6` | Confirm byte width before the common caller sequence. |
| `00:A1DA` | `55 DA` | `00` | `00:DA55` | `00:A1D9` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:A1DD` | `FC 87` | `00` | `00:87FC` | `00:A1DC` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:A1E0` | `CD 86` | `00` | `00:86CD` | `00:A1DF` | Request setup work and transfer to the yielding entry. |
| `00:A80D` | `55 DA` | `00` | `00:DA55` | `00:A80C` | Clear a separate WRAM interval while preserving caller flags and bank. |
| `00:A818` | `FC 87` | `00` | `00:87FC` | `00:A817` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:A81B` | `CD 86` | `00` | `00:86CD` | `00:A81A` | Request setup work and transfer to the yielding entry. |
| `00:A823` | `5F 81` | `00` | `00:815F` | `00:A822` | Yield with the caller widths saved. |
| `00:BA29` | `CD 86` | `00` | `00:86CD` | `00:BA28` | Request setup work and transfer to the yielding entry. |
| `00:BA2C` | `FC 87` | `00` | `00:87FC` | `00:BA2B` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:BA34` | `5F 81` | `00` | `00:815F` | `00:BA33` | Yield with the caller widths saved. |
| `00:EA41` | `CD 86` | `00` | `00:86CD` | `00:EA40` | Request setup work and transfer to the yielding entry. |
| `00:EA44` | `FC 87` | `00` | `00:87FC` | `00:EA43` | Disable the seven software HDMA descriptors and the hardware enable register. |
| `00:87B0` | `84 E4 08` | encoded | `08:E484` | `00:87AF` | Update the interrupt control register. |
| `00:86CE` | `DB 86` | `00` | `00:86DB` | `00:86CD` | Use byte indexes for the setup loop. |
| `00:86D5` | `5F 81` | `00` | `00:815F` | `00:86D4` | Yield with the caller widths saved. |
| `00:923B` | `36 EA` | `00` | `00:EA36` | `00:923A` | Another reversed ordering with explicit byte widths. |
| `00:8B4B` | `CC A1` | `00` | `00:A1CC` | `00:8B4A` | Opening checkpoint handoff. |
| `00:C105` | `C0 C6` | `00` | `00:C6C0` | `00:C104` | Pause-specific copy and two-byte clears. |
| `00:C3A0` | `F9 C6` | `00` | `00:C6F9` | `00:C39F` | Restore descriptors and staging from pause storage. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:87FC

Disable the seven software HDMA descriptors and the hardware enable register.

```asm
; Source    M   X   Instruction       Interpretation
00:87FC   8   8   STZ $08D1         ; M8 clears channel seven activity only. STZ does not depend on A or update condition flags.
00:87FF   8   8   STZ $08D8         ; Clear channel six at stride seven.
00:8802   8   8   STZ $08DF         ; Clear channel five.
00:8805   8   8   STZ $08E6         ; Clear channel four.
00:8808   8   8   STZ $08ED         ; Clear channel three.
00:880B   8   8   STZ $08F4         ; Clear channel two.
00:880E   8   8   STZ $08FB         ; Clear channel one. No eighth descriptor is addressed.
00:8811   8   8   STZ $420C         ; Zero every bit of HDMAEN, including channel zero. The software mask at $00C4 is untouched.
00:8814   8   8   RTS               ; Return to the same program bank without changing A, X, Y, DBR, D, carry or widths.
```

### 00:859D

Confirm byte width before the common caller sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:859D   8   8   LDA #$09          ; Start the display defaults with byte A.
00:859F   8   8   STA $2105
00:85A2   8   8   STZ $2106
00:85A5   8   8   REP #$20          ; Temporarily use word A to clear paired shadow fields.
00:85A7  16   8   STZ $B5
00:85A9  16   8   STZ $B7
00:85AB  16   8   STZ $B9
00:85AD  16   8   STZ $BB
00:85AF  16   8   STZ $BD
00:85B1  16   8   STZ $BF
00:85B3  16   8   SEP #$20          ; Return to byte A before the remaining stores.
00:85B5   8   8   STZ $2123
00:85B8   8   8   STZ $00C5
00:85BB   8   8   STZ $2124
00:85BE   8   8   STZ $00C6
00:85C1   8   8   STZ $C2
00:85C3   8   8   STZ $212E
00:85C6   8   8   STZ $1FA8
00:85C9   8   8   STZ $212F
00:85CC   8   8   STZ $1FA9
00:85CF   8   8   STZ $00C9
00:85D2   8   8   STZ $00CA
00:85D5   8   8   LDA #$E0
00:85D7   8   8   STA $2132
00:85DA   8   8   STA $00CB
00:85DD   8   8   STA $00CC
00:85E0   8   8   STA $00CD
00:85E3   8   8   LDA #$17
00:85E5   8   8   STA $212C
00:85E8   8   8   STA $00C1
00:85EB   8   8   STZ $212D
00:85EE   8   8   STZ $00C2
00:85F1   8   8   LDA #$0A
00:85F3   8   8   STA $00CE
00:85F6   8   8   RTS               ; Return without changing index width.
```

### 00:DA55

Clear a separate WRAM interval while preserving caller flags and bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DA55   8   8   PHB
00:DA56   8   8   PHP               ; Save widths and condition flags.
00:DA57   8   8   SEP #$30
00:DA59   8   8   LDA #$00
00:DA5B   8   8   PHA
00:DA5C   8   8   PLB               ; Select bank zero for the loop.
00:DA5D   8   8   REP #$30
00:DA5F  16  16   LDX #$09D8        ; Start word clears at $09D8, beyond every HDMA descriptor.
00:DA62  16  16   LDY #$0ACF        ; The $0ACF words end at $1F75 inclusive.
00:DA65  16  16   STZ $0000,X
00:DA68  16  16   INX
00:DA69  16  16   INX
00:DA6A  16  16   DEY
00:DA6B  16  16   BNE $00:DA65
00:DA6D  16  16   PLP               ; Restore caller status before restoring DBR.
```

### 00:8036

Establish ordinary byte widths and data bank at boot.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Leave the reset loop with word registers, then select byte widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DBR to $06. Its low addresses reach the WRAM mirror and hardware registers.
```

### 00:88AA

Opening setup explicitly resets the software mask and later clears the descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:88AA   8   8   STZ $C4           ; This earlier direct-page store, repeated at $88AC, is separate from the descriptor routine.
00:88AC   8   8   STZ $C4
00:88AE   8   8   LDX #$00          ; The next two selectors require byte X.
00:88B0   8   8   JSR $87AF
00:88B3   8   8   LDX #$01
00:88B5   8   8   JSR $87AF
00:88B8   8   8   JSR $859D         ; Initialize display defaults.
00:88BB   8   8   JSR $DA55         ; Clear the separate object region.
00:88BE   8   8   JSR $87FC         ; Reset HDMA descriptors and hardware.
00:88C1   8   8   JMP $86CD         ; Tail-call the scheduler setup.
```

### 00:89FC

Another opening transition returns through the setup helper.

```asm
; Source    M   X   Instruction       Interpretation
00:89FC   8   8   LDX #$00          ; Process the two byte selectors.
00:89FE   8   8   JSR $87AF
00:8A01   8   8   LDX #$01
00:8A03   8   8   JSR $87AF
00:8A06   8   8   JSR $859D
00:8A09   8   8   JSR $DA55
00:8A0C   8   8   JSR $87FC         ; Clear descriptor flags and HDMAEN.
00:8A0F   8   8   JSR $86CD         ; Call the scheduler path and resume here.
00:8A12   8   8   LDY #$12          ; Select the next service with Y=$12.
```

### 00:8E3E

Additional transition with explicit byte-width initialization.

```asm
; Source    M   X   Instruction       Interpretation
00:8E3E   8   8   LDX #$00
00:8E40   8   8   JSR $87AF
00:8E43   8   8   LDX #$01
00:8E45   8   8   JSR $87AF
00:8E48   8   8   JSR $8568         ; The extra defaults routine ends in byte mode.
00:8E4B   8   8   JSR $859D
00:8E4E   8   8   JSR $DA55
00:8E51   8   8   JSR $87FC         ; Perform the descriptor reset.
00:8E54   8   8   JMP $86CD         ; Tail-call the scheduler setup.
```

### 00:9064

Transition that clears $1FD0 after returning from scheduler setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9064   8   8   LDX #$00
00:9066   8   8   JSR $87AF
00:9069   8   8   LDX #$01
00:906B   8   8   JSR $87AF
00:906E   8   8   JSR $8568         ; Normalize widths through the extra defaults routine.
00:9071   8   8   JSR $859D
00:9074   8   8   JSR $DA55
00:9077   8   8   JSR $87FC         ; Reset descriptors.
00:907A   8   8   JSR $86CD
00:907D   8   8   STZ $1FD0         ; Clear $1FD0 after resumption.
```

### 00:9216

Transition preceding the write of mode two.

```asm
; Source    M   X   Instruction       Interpretation
00:9216   8   8   LDX #$00
00:9218   8   8   JSR $87AF
00:921B   8   8   LDX #$01
00:921D   8   8   JSR $87AF
00:9220   8   8   JSR $859D
00:9223   8   8   JSR $DA55
00:9226   8   8   JSR $87FC         ; Reset before the scheduler call.
00:9229   8   8   JSR $86CD
00:922C   8   8   JSR $EDCB         ; Continue with another setup service.
00:922F   8   8   LDA #$02
00:9231   8   8   STA $D0           ; Write mode two after the calls.
```

### 00:9698

Common stage route reset.

```asm
; Source    M   X   Instruction       Interpretation
00:9698   8   8   LDX #$00          ; Byte index selects the first initialization pass.
00:969A   8   8   JSR $87AF
00:969D   8   8   LDX #$01
00:969F   8   8   JSR $87AF
00:96A2   8   8   JSR $859D
00:96A5   8   8   JSR $DA55
00:96A8   8   8   JSR $87FC         ; Clear the seven active bytes and the register.
00:96AB   8   8   JMP $86CD         ; Tail-call the remaining setup.
```

### 00:96BF

Run the stage selection reset once per zero entry latch.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2
00:96C1   8   8   BNE $00:96F2      ; Bypass the whole reset if +$D2 is nonzero.
00:96C3   8   8   INC $D2           ; Mark the initial visit.
00:96C5   8   8   JSR $859D
00:96C8   8   8   JSR $DA55
00:96CB   8   8   JSR $87FC         ; Reset the descriptors.
00:96CE   8   8   JSR $86CD
00:96D1   8   8   LDA $1FD2         ; Reload the stage gate after resumption.
00:96D4   8   8   BNE $00:96F2      ; Branch on the reloaded byte, independent of the reset flags.
00:96D6   8   8   STZ $1FAD
00:96D9   8   8   STZ $1FD0
00:96DC   8   8   LDA #$02
00:96DE   8   8   STA $D1           ; Zero gate selects mode two.
```

### 00:9735

Stage selection resource setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9735   8   8   LDX #$00
00:9737   8   8   JSR $87AF
00:973A   8   8   LDX #$01
00:973C   8   8   JSR $87AF
00:973F   8   8   JSR $859D
00:9742   8   8   JSR $DA55
00:9745   8   8   JSR $87FC         ; Clear after the ordinary pair of services.
00:9748   8   8   JSR $86CD         ; Call the scheduler path.
00:974B   8   8   LDY #$12          ; Resume with selector $12.
```

### 00:99C9

Retry path.

```asm
; Source    M   X   Instruction       Interpretation
00:99C9   8   8   LDX #$00
00:99CB   8   8   JSR $87AF
00:99CE   8   8   LDX #$01
00:99D0   8   8   JSR $87AF
00:99D3   8   8   JSR $859D
00:99D6   8   8   JSR $DA55
00:99D9   8   8   JSR $87FC         ; Clear HDMA state after the retry setup.
00:99DC   8   8   JMP $86CD         ; Tail-call the remaining setup.
```

### 00:9C2C

Preserve player state across a transition.

```asm
; Source    M   X   Instruction       Interpretation
00:9C2C   8   8   LDX #$01
00:9C2E   8   8   JSR $87AF
00:9C31   8   8   LDA $09FF
00:9C34   8   8   STA $7FBE00       ; Preserve the player byte before the object region is cleared.
00:9C38   8   8   JSR $859D
00:9C3B   8   8   JSR $DA55
00:9C3E   8   8   JSR $87FC         ; Reset HDMA descriptors.
00:9C41   8   8   LDY #$20          ; Select $20 for the next service before the scheduler path.
00:9C43   8   8   JSR $AFB6
00:9C46   8   8   JSR $86CD
00:9C49   8   8   JSR $815F         ; Yield once more after that call.
```

### 00:9D26

First reset in the restart sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9D26   8   8   LDA #$17
00:9D28   8   8   STA $00C1
00:9D2B   8   8   JSR $859D         ; Apply byte-width defaults without the $DA55 call here.
00:9D2E   8   8   JSR $87FC         ; First descriptor reset.
00:9D31   8   8   LDX #$10          ; Set a fresh selector in X.
00:9D33   8   8   LDY #$00
00:9D35   8   8   JSL $018000       ; Invoke the first bank-one service.
00:9D39   8   8   LDY #$12
00:9D3B   8   8   JSL $018011       ; Invoke its companion.
00:9D3F   8   8   JSR $815F         ; Yield before the second reset.
```

### 00:9D42

Second reset in the same restart sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9D42   8   8   LDX #$00
00:9D44   8   8   JSR $87AF
00:9D47   8   8   LDX #$01
00:9D49   8   8   JSR $87AF
00:9D4C   8   8   JSR $859D
00:9D4F   8   8   JSR $DA55         ; This time reset the separate object region too.
00:9D52   8   8   JSR $87FC         ; Repeat the seven descriptor clears and HDMAEN write.
00:9D55   8   8   JSR $86CD         ; Enter the scheduler path.
00:9D58   8   8   JSR $EF41
00:9D5B   8   8   LDA #$02
00:9D5D   8   8   STA $1FB3         ; Restore two to the spare-life byte.
00:9D60   8   8   STZ $D1
00:9D62   8   8   STZ $D2
00:9D64   8   8   STZ $D3
00:9D66   8   8   RTS
```

### 00:A1CC

Opening checkpoint handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:A1CC   8   8   LDX #$00
00:A1CE   8   8   JSR $87AF
00:A1D1   8   8   LDX #$01
00:A1D3   8   8   JSR $87AF
00:A1D6   8   8   JSR $859D
00:A1D9   8   8   JSR $DA55
00:A1DC   8   8   JSR $87FC         ; Reset HDMA before the scheduler setup.
00:A1DF   8   8   JSR $86CD
00:A1E2   8   8   LDY #$12          ; Resume with byte selector $12.
```

### 00:A803

Reset after setting two control bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:A803   8   8   LDA #$09
00:A805   8   8   STA $00CF
00:A808   8   8   PEA $0000
00:A80B   8   8   PLD               ; Set direct page zero.
00:A80C   8   8   JSR $DA55
00:A80F   8   8   LDA #$04          ; Load four in byte A.
00:A811   8   8   STA $1F22
00:A814   8   8   STA $1F23         ; Both control bytes receive four.
00:A817   8   8   JSR $87FC         ; Reset HDMA.
00:A81A   8   8   JSR $86CD         ; Call the scheduler path before the next selector.
00:A81D   8   8   LDY #$20
00:A81F   8   8   JSR $AFB6
00:A822   8   8   JSR $815F
```

### 00:BA1C

Stage route with the opposite ordering.

```asm
; Source    M   X   Instruction       Interpretation
00:BA1C   8   8   LDX #$02          ; Copy three bytes using a descending index.
00:BA1E   8   8   LDA $00CB,X
00:BA21   8   8   STA $7FCD90,X
00:BA25   8   8   DEX
00:BA26   8   8   BPL $00:BA1E
00:BA28   8   8   JSR $86CD         ; Yield through the setup helper first.
00:BA2B   8   8   JSR $87FC         ; Only after resumption clear the descriptors and HDMAEN.
00:BA2E   8   8   LDY #$34          ; Load the next selector $34.
00:BA30   8   8   JSR $AFB6
00:BA33   8   8   JSR $815F
```

### 00:EA36

Another reversed ordering with explicit byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:EA36   8   8   PHP
00:EA37   8   8   REP #$20
00:EA39  16   8   PHD
00:EA3A  16   8   LDA #$0000
00:EA3D  16   8   TCD
00:EA3E  16   8   SEP #$30          ; SEP selects byte A and indexes before both calls.
00:EA40   8   8   JSR $86CD         ; Yield through the setup helper.
00:EA43   8   8   JSR $87FC         ; Reset after resumption.
00:EA46   8   8   LDA #$00          ; Load a new zero for the following long stores.
00:EA48   8   8   STA $7EFFC8
00:EA4C   8   8   STA $7EFFC9
```

### 00:DA6E

Restore the caller data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:DA6E   8   8   PLB               ; PLB reloads DBR and can change N and Z before RTS.
00:DA6F   8   8   RTS
```

### 00:8568

Establish both byte widths on the extra defaults path.

```asm
; Source    M   X   Instruction       Interpretation
00:8568   8   8   REP #$20          ; Temporarily clear pairs of shadow bytes.
00:856A  16   8   STZ $B5
00:856C  16   8   STZ $B7
00:856E  16   8   STZ $B9
00:8570  16   8   STZ $BB
00:8572  16   8   STZ $BD
00:8574  16   8   STZ $BF
00:8576  16   8   SEP #$30          ; Set A, X and Y back to byte width before returning.
00:8578   8   8   LDA #$09
00:857A   8   8   STA $00CF
00:857D   8   8   LDA #$51
00:857F   8   8   STA $2107
00:8582   8   8   LDA #$59
00:8584   8   8   STA $2108
00:8587   8   8   LDA #$0A
00:8589   8   8   STA $2109
00:858C   8   8   STA $00CE
00:858F   8   8   LDA #$11
00:8591   8   8   STA $210B
00:8594   8   8   LDA #$00
00:8596   8   8   STA $210C
00:8599   8   8   STA $00C7
00:859C   8   8   RTS
```

### 00:87AF

Identify the separate hardware-only clear preceding many calls.

```asm
; Source    M   X   Instruction       Interpretation
00:87AF   8   8   JSL $08E484       ; Mask the interrupt enable with a separate long call.
00:87B3   8   8   STZ $420C         ; This earlier store clears HDMAEN without clearing any descriptor headers here.
```

### 08:E484

Update the interrupt control register.

```asm
; Source    M   X   Instruction       Interpretation
08:E484   8   8   LDA $00C3
08:E487   8   8   AND #$01          ; Retain only the low bit.
08:E489   8   8   STA $4200         ; Write $4200. The following store to $420C is in the caller.
08:E48C   8   8   RTL
```

### 01:8000

First bank-one entry after the restart reset.

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHP               ; Save incoming status.
01:8001   8   8   PHD
01:8002   8   8   SEP #$20
01:8004   8   8   REP #$10          ; Switch to word indexes for this service.
01:8006   8  16   STX $0002         ; Use the supplied X byte as an input after the width conversion.
01:8009   8  16   STZ $0003
01:800C   8  16   ASL $0002
01:800F   8  16   BRA $01:801D
```

### 01:8011

Second bank-one entry after the restart reset.

```asm
; Source    M   X   Instruction       Interpretation
01:8011   8   8   PHP               ; Save status before changing register widths.
01:8012   8   8   PHD
01:8013   8   8   SEP #$20
01:8015   8   8   REP #$10
01:8017   8  16   STZ $0002         ; Clear the two scratch bytes for this entry.
01:801A   8  16   STZ $0003
01:801D   8  16   PEA $0000
01:8020   8  16   PLD
```

### 00:86CD

Request setup work and transfer to the yielding entry.

```asm
; Source    M   X   Instruction       Interpretation
00:86CD   8   8   JSR $86DB         ; Run the setup loop.
00:86D0   8   8   LDA #$07
00:86D2   8   8   TSB $A3           ; Set bits zero through two in direct-page $A3.
00:86D4   8   8   JMP $815F         ; Tail-jump to the scheduler entry, leaving the original return address on the stack.
```

### 00:86DB

Use byte indexes for the setup loop.

```asm
; Source    M   X   Instruction       Interpretation
00:86DB   8   8   LDX #$00          ; Byte X starts at zero and decrements by four across each pass.
00:86DD   8   8   LDA #$E0
00:86DF   8   8   STA $6001,X
00:86E2   8   8   STA $6101,X
00:86E5   8   8   DEX
00:86E6   8   8   DEX
00:86E7   8   8   DEX
00:86E8   8   8   DEX
00:86E9   8   8   BNE $00:86DF      ; Repeat until the index wraps to zero.
00:86EB   8   8   LDX #$1F
00:86ED   8   8   STZ $6200,X
00:86F0   8   8   DEX
00:86F1   8   8   BPL $00:86ED
00:86F3   8   8   STZ $E4           ; Clear the two local counters before returning.
00:86F5   8   8   STZ $E6
00:86F7   8   8   RTS
```

### 00:815F

Yield with the caller widths saved.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Save X and Y using their incoming byte width on the $86CD path.
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Save the caller status.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Load state two and delay one in a word.
00:8169  16   8   BRA $00:8175      ; Enter the common scheduler save path.
```

### 00:8175

Save the task state and stack before switching.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0
00:8177  16   8   STA $30,X         ; Store the packed state and delay at the current task offset.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Preserve the stack pointer.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Continue the scheduler instead of returning immediately.
```

### 00:814E

Resume a selected task.

```asm
; Source    M   X   Instruction       Interpretation
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X
00:8152  16  16   TCS               ; Restore the selected stack pointer.
00:8153  16  16   PLP               ; PLP restores the widths saved by that task.
```

### 00:8154

Resume byte-index callers of the common setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Restore the saved byte indexes before returning. This entry can have different widths for other tasks.
00:8155   8   8   PLX
00:8156   8   8   RTS
```

### 00:923A

Enter the reset wrapper in bank zero.

```asm
; Source    M   X   Instruction       Interpretation
00:923A   8   8   JSR $EA36         ; The wrapper sets D to zero before the two calls.
00:923D   8   8   STZ $38           ; Clear the scene fields after it returns.
00:923F   8   8   STZ $39
00:9241   8   8   STZ $3A
00:9243   8   8   STZ $3B
00:9245   8   8   STZ $3C
```

### 00:801A

Locate the interrupt source and destination before reading near targets.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Set DBR to $08 for this copy.
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$85DD
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Start at even offset $05DC and copy words down to zero.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read from $08:8000 plus X.
00:802E  16  16   STA $7E2000,X     ; Write the corresponding word into $7E:2000 plus X.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Copy through the first word inclusive.
```

### 00:8874

Select opening tasks by the byte offset at +$39.

```asm
; Source    M   X   Instruction       Interpretation
00:8874   8   8   LDX $39
00:8876   8   8   JSR ($8895,X)     ; The two reviewed entries select distinct reset sequences.
00:8879   8   8   LDX $39
00:887B   8   8   BEQ $00:8894      ; Continue according to the reloaded state.
```

### 00:889D

Opening reset preamble.

```asm
; Source    M   X   Instruction       Interpretation
00:889D   8   8   LDA #$02
00:889F   8   8   STA $39           ; Select the next opening state.
00:88A1   8   8   STZ $3A
00:88A3   8   8   LDA #$3C
00:88A5   8   8   STA $D6
00:88A7   8   8   STZ $09D1         ; Set the NMI display selector to zero before the explicit mask stores.
```

### 00:8E21

Initialize another opening task only on its first visit.

```asm
; Source    M   X   Instruction       Interpretation
00:8E21   8   8   LDX $3A
00:8E23   8   8   BNE $00:8E57      ; A nonzero +$3A bypasses the entire reset.
00:8E25   8   8   LDA #$02
00:8E27   8   8   STA $3A           ; Set the latch before continuing to the reset sequence.
00:8E29   8   8   STZ $1FD0
00:8E2C   8   8   LDA #$10
00:8E2E   8   8   STA $1FD1
00:8E31   8   8   LDA #$00
00:8E33   8   8   STA $7F8400
00:8E37   8   8   LDA $7F840C
00:8E3B   8   8   STA $1FB4
```

### 00:91FD

Choose between reset orders.

```asm
; Source    M   X   Instruction       Interpretation
00:91FD   8   8   LDA $3C           ; Double the byte state to form a word offset.
00:91FF   8   8   ASL A
00:9200   8   8   TAX
00:9201   8   8   JMP ($9204,X)     ; State one reaches $9216 and state two reaches $923A.
```

### 00:920A

State zero bypasses the two reset sequences.

```asm
; Source    M   X   Instruction       Interpretation
00:920A   8   8   STZ $09D9         ; Clear the first of three adjacent bytes.
00:920D   8   8   STZ $09DA
00:9210   8   8   STZ $09DB
00:9213   8   8   JMP $9631         ; Transfer to a different continuation.
```

### 00:96AE

Select a stage-route phase.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1
00:96B0   8   8   JMP ($96B3,X)     ; Byte offset zero leads to the guarded stage selection reset.
```

### 00:A7BB

Dispatch the scene entry containing the $A817 call.

```asm
; Source    M   X   Instruction       Interpretation
00:A7BB   8   8   LDA $00A9
00:A7BE   8   8   BIT #$D0
00:A7C0   8   8   BEQ $00:A7C6
00:A7C2   8   8   LDX #$0E          ; A matching input overrides the phase with $0E.
00:A7C4   8   8   STX $01
00:A7C6   8   8   LDX $01
00:A7C8   8   8   JSR ($A7F3,X)     ; Otherwise offset zero can enter the reset sequence.
```

### 00:8B2A

Example of explicitly activating three descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:8B2A   8   8   LDA #$01
00:8B2C   8   8   STA $08E6         ; Set the flags for channels four, three and two.
00:8B2F   8   8   STA $08ED
00:8B32   8   8   STA $08F4         ; If these are the only enabled descriptors, the next complete rebuild yields $1C.
00:8B35   8   8   RTS
```

### 00:8B36

Reach the opening checkpoint handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:8B36   8   8   LDA #$04
00:8B38   8   8   STA $39
00:8B3A   8   8   STZ $3A
00:8B3C   8   8   LDY #$02
00:8B3E   8   8   JSR $84EF
00:8B41   8   8   STZ $09D1         ; Clear the interrupt display selector.
00:8B44   8   8   STZ $1F45
00:8B47   8   8   STZ $1F4F
00:8B4A   8   8   JMP $A1CC         ; Transfer to the sequence calling $87FC at $A1DC.
```

### 08:8332

Offset two enters the gate without the timing writes.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; The relative branch at $7E:2332 reaches $7E:2303.
```

### 08:8334

Return from offsets zero and two.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D
08:833E  7E:233E   8   8   RTS               ; Return to the NMI caller after the common register writes.
```

### 08:833F

Offset four rebuilds but bypasses the common mask publication.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Call the same transfer group without the $09CE and $09D0 test.
08:8342  7E:2342   8   8   JSR $219D         ; Invoke the second group.
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100
08:834F  7E:234F   8   8   LDA #$04
08:8351  7E:2351   8   8   STA $212C
08:8354  7E:2354   8   8   LDA #$80
08:8356  7E:2356   8   8   STA $09D2         ; Set $09D2 bit seven.
08:8359  7E:2359   8   8   LDA #$88
08:835B  7E:235B   8   8   STA $4207
08:835E  7E:235E   8   8   LDA #$47
08:8360  7E:2360   8   8   STA $4209
08:8363  7E:2363   8   8   STZ $210D
08:8366  7E:2366   8   8   STZ $210D
08:8369  7E:2369   8   8   STZ $210E
08:836C  7E:236C   8   8   STZ $210E
08:836F  7E:236F   8   8   STZ $210F
08:8372  7E:2372   8   8   STZ $210F
08:8375  7E:2375   8   8   STZ $2110
08:8378  7E:2378   8   8   STZ $2110
08:837B  7E:237B   8   8   STZ $2111
08:837E  7E:237E   8   8   STZ $2111
08:8381  7E:2381   8   8   STZ $2112
08:8384  7E:2384   8   8   STZ $2112
08:8387  7E:2387   8   8   RTS               ; Return directly. This arm never reaches the common $420C store at $7E:2316.
```

### 00:C104

Pause entry uses a separate save and clear routine.

```asm
; Source    M   X   Instruction       Interpretation
00:C104   8   8   JSR $C6C0         ; Use the word-clear path rather than the common byte clears.
00:C107   8   8   JSR $C718
```

### 00:C39F

Pause exit restores saved descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:C39F   8   8   JSR $C6F9         ; Restore the saved records and the staging interval before further setup.
00:C3A2   8   8   JSR $C7CA
```

### 00:C6C0

Pause-specific copy and two-byte clears.

```asm
; Source    M   X   Instruction       Interpretation
00:C6C0   8   8   PHP
00:C6C1   8   8   REP #$30          ; Switch to word A and indexes.
00:C6C3  16  16   PHB
00:C6C4  16  16   LDX #$08D1
00:C6C7  16  16   LDY #$B600
00:C6CA  16  16   LDA #$0030
00:C6CD  16  16   MVN $00,$7F       ; Copy all 49 descriptor bytes to $7F:B600.
00:C6D0  16  16   LDX #$0952
00:C6D3  16  16   LDY #$B680
00:C6D6  16  16   LDA #$004F
00:C6D9  16  16   MVN $00,$7F       ; Copy 80 staging bytes to $7F:B680.
00:C6DC  16  16   PLB               ; Restore DBR but keep word A.
00:C6DD  16  16   STZ $08D1         ; This STZ clears both activity and transfer mode.
00:C6E0  16  16   STZ $08D8
00:C6E3  16  16   STZ $08DF
00:C6E6  16  16   STZ $08E6
00:C6E9  16  16   STZ $08ED
00:C6EC  16  16   STZ $08F4
00:C6EF  16  16   STZ $08FB         ; Repeat through channel one.
00:C6F2  16  16   SEP #$20          ; Return to byte A for HDMAEN.
00:C6F4   8  16   STZ $420C         ; Only this hardware store uses the same width as $87FC.
00:C6F7   8  16   PLP
```

### 00:C6F9

Restore descriptors and staging from pause storage.

```asm
; Source    M   X   Instruction       Interpretation
00:C6F9   8   8   PHP
00:C6FA   8   8   REP #$30
00:C6FC  16  16   PHB
00:C6FD  16  16   LDX #$B600
00:C700  16  16   LDY #$08D1
00:C703  16  16   LDA #$0030
00:C706  16  16   MVN $7F,$00       ; Restore 49 bytes at $08D1.
00:C709  16  16   LDX #$B680
00:C70C  16  16   LDY #$0952
00:C70F  16  16   LDA #$004F
00:C712  16  16   MVN $7F,$00       ; Restore 80 bytes at $0952.
00:C715  16  16   PLB
00:C716  16  16   PLP               ; Restore status without a direct $420C write in this helper.
```

### 08:8007

Establish the low-memory context for the copied NMI code.

Executed from `7E:2007` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; At runtime $7E:200A selects direct page zero.
08:800B  7E:200B  16  16   SEP #$30          ; Set byte widths.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Select DBR $06 for the WRAM mirror and hardware registers.
```

### 08:82E0

Select the NMI display path by an even offset.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default to offset four.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; A nonzero gate keeps that default.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200
08:82EC  7E:22EC   8   8   LDX $09D1         ; Otherwise load the selector from $09D1.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; The copied JMP indexes words at $7E:22F2, whose source bytes are at $08:82F2.
```

### 08:82F8

Offset zero reaches the descriptor gate after timing writes.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Clear $09D2 in this path.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207
08:8300  7E:2300   8   8   STA $4209         ; Continue into the common test.
```

### 08:8303

Gate the mask rebuild and publish it in the admitted path.

Executed from `7E:2303` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8303  7E:2303   8   8   LDA $09CE
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; A nonzero OR bypasses all three calls, the $C4 load and the $420C write.
08:830B  7E:230B   8   8   JSR $2043         ; The near call runs in bank $7E. Its target is the copy of source $08:8043.
08:830E  7E:230E   8   8   JSR $219D         ; This call reaches $7E:219D.
08:8311  7E:2311   8   8   JSR $2388         ; This call reaches $7E:2388.
08:8314  7E:2314   8   8   LDA $C4           ; Read the rebuilt software mask.
08:8316  7E:2316   8   8   STA $420C         ; Publish it to HDMAEN without changing Z.
08:8319  7E:2319   8   8   BEQ $08:832B      ; A zero mask suppresses the 80-byte copy.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F        ; MVN count is one less than the number of transferred bytes.
08:8326  7E:2326  16  16   MVN $00,$00       ; A nonzero mask permits copying $0952..$09A1 into $0902..$0951.
08:8329  7E:2329  16  16   SEP #$30
```

### 08:832B

Rejoin after the mask and copy decisions.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4           ; Both a gated-out pass and a newly published zero mask arrive here, with different earlier side effects.
08:832D  7E:232D   8   8   STA $2100
08:8330  7E:2330   8   8   BRA $08:8334
```

### 08:8043

Enter the transfer group in the WRAM copy.

Executed from `7E:2043` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8043  7E:2043   8   8   REP #$10          ; The copied $7E:2043 routine first selects word indexes. The descriptor rebuild is later in the same routine.
08:8045  7E:2045   8  16   STZ $4300
```

### 08:80BB

Disable hardware before an admitted transfer pass.

Executed from `7E:20BB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80BB  7E:20BB   8  16   STZ $420C         ; Clear HDMAEN inside the NMI transfer service. This store alone does not change the seven activity bytes.
```

### 08:8156

Initialize the mask and skip disabled descriptors.

Executed from `7E:2156` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8156  7E:2156  16  16   SEP #$30          ; Both the M16 copy arm and an M8 skip arm normalize to byte widths here.
08:8158  7E:2158   8   8   STZ $C4           ; Clear the software mask separately from $00:87FC.
08:815A  7E:215A   8   8   LDX #$00
08:815C  7E:215C   8   8   LDY #$70          ; Register displacement starts at $70 for channel seven.
08:815E  7E:215E   8   8   LDA $08D1,X       ; Read one enable byte at the current descriptor cursor.
08:8161  7E:2161   8   8   BNE $08:8166      ; Any nonzero value takes the register path.
08:8163  7E:2163   8   8   CLC               ; An inactive entry supplies a zero bit and leaves its hardware parameters unchanged.
08:8164  7E:2164   8   8   BRA $08:818B
```

### 08:8166

Program active channels and construct mask bits seven through one.

Executed from `7E:2166` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8166  7E:2166   8   8   LDA $08D2,X
08:8169  7E:2169   8   8   STA $4300,Y       ; Supply transfer control.
08:816C  7E:216C   8   8   LDA $08D3,X
08:816F  7E:216F   8   8   STA $4301,Y       ; Supply the destination register selector.
08:8172  7E:2172   8   8   LDA $08D4,X
08:8175  7E:2175   8   8   STA $4302,Y       ; Copy the low address byte.
08:8178  7E:2178   8   8   LDA $08D5,X
08:817B  7E:217B   8   8   STA $4303,Y       ; Copy the high address byte.
08:817E  7E:217E   8   8   LDA $08D6,X
08:8181  7E:2181   8   8   STA $4304,Y       ; Copy the table bank.
08:8184  7E:2184   8   8   LDA $08D7,X
08:8187  7E:2187   8   8   STA $4307,Y       ; Byte six supplies the indirect bank, not the next activity byte.
08:818A  7E:218A   8   8   SEC               ; An enabled entry contributes a set bit.
08:818B  7E:218B   8   8   ROL $C4           ; Rotate the current contribution into the mask.
08:818D  7E:218D   8   8   TXA
08:818E  7E:218E   8   8   CLC
08:818F  7E:218F   8   8   ADC #$07          ; Advance the source cursor by seven.
08:8191  7E:2191   8   8   TAX
08:8192  7E:2192   8   8   TYA
08:8193  7E:2193   8   8   SEC
08:8194  7E:2194   8   8   SBC #$10          ; Step down one hardware channel.
08:8196  7E:2196   8   8   TAY
08:8197  7E:2197   8   8   BNE $08:815E      ; Continue until the channel displacement reaches zero.
08:8199  7E:2199   8   8   CLC
08:819A  7E:219A   8   8   ROL $C4           ; Shift once more with carry clear, forcing bit zero off.
08:819C  7E:219C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`

## Open questions

- All sixteen sites match the three-byte JSR encoding in the supplied bank $00 and have a decoded surrounding sequence. The $80 mirror is the same backing data. The listing uses the bank $00 execution convention. Indirect calls, other revisions and dynamic call counts were not measured.
- The reset uses absolute addressing through the inherited low-memory and I/O mapping, normally DBR $06. It has no local width normalization. A hypothetical M16 entry would also clear each transfer mode and write the adjacent hardware byte. No such entry was found among the reviewed sites. Only the separate pause helper intentionally clears descriptor words.
- The mask calculation was checked arithmetically for all 128 binary activity patterns. This does not measure scheduler or NMI interleaving. With an old mask of $FE, test the immediate post-reset byte $C4, an inhibited offset-zero NMI, an admitted one, and the offset-four path separately. With no other writers the immediate hardware register is cleared while the old software byte survives until a rebuild. No emulator, assets or live display output were used.
