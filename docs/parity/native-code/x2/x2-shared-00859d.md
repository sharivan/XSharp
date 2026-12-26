# X2 — Transition register reset, shadow state and the shorter death path

X2 USA. $00:859D is a straight-line, bank-local display-state reset. Thirteen bank-zero call sequences were checked, including $00:8E4B, $00:9071 and $00:9220. The first immediate requires byte A. All these paths supply byte indexes, although the helper never uses or modifies X and Y. It returns A=$0A with N and Z clear, retaining carry, overflow, the hidden high byte, direct page and DBR. The callers consume memory changes, with no branch testing a return flag. At D=0 the helper touches nine device addresses and 24 distinct RAM bytes. Direct +$C2 and absolute $00C2 are the one duplicate. $2105 receives $09 immediately, but publication reloads $CF. Conversely $CE receives $0A and its deferred consumer writes $2109. Only two adjacent $8568 calls explicitly synchronize both pairs in advance. The other paths leave $CF dependent on prior setup. Twelve callers proceed to $DA55 and $87FC. Four of those then jump to $86CD, seven call it immediately and the victory path inserts $AFB6 first. The no-lives routine calls $859D twice. Its first call at $9D2B skips $DA55 before scheduling. The second at $9D4C clears the broader work range and later restores two spare lives. The separate X2GigaWindowControl stores the same C1..CD indices 0, 1, 4, 5, 7 through 12 on restoration as the native window helper, with main-window and object-logic values kept separately. That comparison concerns field ownership only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$87 | 1 | Bit 4 marks the active effect. Bit 5 is a separate action request and survives this cleanup. | `08:A4DC` |
| Low WRAM | $08D1 and $08D8 | 1 | Each seven-byte HDMA record starts with a byte enable. This path disables only the first two, without writing $420C. | `08:A4D4`, `08:A4D7` |
| Low WRAM | $09D8..$1F75 | 5534 | Separate broad clear on twelve of the thirteen paths. Its upper limit leaves the two window-mask bytes intact. | `00:DA5F`, `00:DA62`, `00:DA65`, `00:DA6B` |
| Low WRAM | $08D1..$08FB | 43 | Only the seven header bytes at stride 7 are cleared by the following helper. | `00:87FC`, `00:87FF`, `00:8802`, `00:8805`, `00:8808`, `00:880B`, `00:880E` |
| System direct page | +$A3 | 1 | Bits 0 through 2 are requested by the common scheduling tail. | `00:86D0`, `00:86D2` |
| System direct page | +$A0 | 1 | Task selector used after the reset chain. | `00:8175`, `00:8177`, `00:817A` |
| System direct page | +$B5 | 2 | BG1 horizontal scroll. Both bytes are zeroed by a single STZ, then published separately to $210D. | `00:85A7`, `00:856A`, `08:80BE`, `08:80C3` |
| System direct page | +$B7 | 2 | BG1 vertical scroll. Both bytes are zeroed by a single STZ, then published separately to $210E. | `00:85A9`, `00:856C`, `08:80C8`, `08:80CD` |
| System direct page | +$B9 | 2 | BG2 horizontal scroll. Both bytes are zeroed by a single STZ, then published separately to $210F. | `00:85AB`, `00:856E`, `08:80D2`, `08:80D7` |
| System direct page | +$BB | 2 | BG2 vertical scroll. Both bytes are zeroed by a single STZ, then published separately to $2110. | `00:85AD`, `00:8570`, `08:80DC`, `08:80E1` |
| System direct page | +$BD | 2 | BG3 horizontal scroll. Both bytes are zeroed by a single STZ, then published separately to $2111. | `00:85AF`, `00:8572`, `08:80E6`, `08:80EB` |
| System direct page | +$BF | 2 | BG3 vertical scroll. Both bytes are zeroed by a single STZ, then published separately to $2112. | `00:85B1`, `00:8574`, `08:80F0`, `08:80F5` |
| Low WRAM | $00C1 | 1 | Main screen mask $17. Reused by pause and the Giga window controller. | `00:85E8`, `00:9D28`, `08:8334`, `00:C71D`, `00:C7CC`, `08:9E85`, `08:9EB2` |
| Low WRAM | $00C2 | 1 | Sub mask cleared twice for D=0. Pause saves and restores it separately. | `00:85C1`, `00:85EE`, `08:8339`, `00:C722`, `00:C7D1` |
| Low WRAM | $00C5..$00C6 | 2 | Main window selector pair, synchronized here with $2123 and $2124. | `00:85B8`, `00:85BE`, `08:8109`, `08:810E`, `00:C72C`, `00:C731`, `08:9EAA`, `08:9EAD` |
| Low WRAM | $00C7 | 1 | Control mirror for $210C. Initialized by $8568 only on the two paired paths. | `00:8599`, `08:8132`, `08:8134`, `08:84BC` |
| Low WRAM | $00C8 | 1 | Third selection byte. This reset leaves it intact for the next $2125 write. | `08:8113`, `08:8115`, `00:C736`, `00:C7EC`, `08:9E93` |
| Low WRAM | $00C9..$00CA | 2 | Color-control shadows cleared before deferred publication to $2130 and $2131. | `00:85CF`, `00:85D2`, `08:80FF`, `08:8104`, `08:8101`, `08:8106` |
| Low WRAM | $00CB..$00CD | 3 | Raw $E0 in all three request bytes. The low five bits are zero. Deferred OR with each component bit leaves $E0. | `00:85DA`, `00:85DD`, `00:85E0`, `08:811A`, `08:8121`, `08:8128`, `08:84B0` |
| Low WRAM | $00CE | 1 | BG3 map-control shadow written with $0A. The device store can occur before this routine on the two paired paths, or later on publication. | `00:8589`, `00:858C`, `00:85F3`, `08:812D`, `08:812F` |
| Low WRAM | $00CF | 1 | Mode shadow read for $2105. The common helper does not update this shadow. | `00:857A`, `00:859F`, `08:80FA`, `08:80FC`, `08:84AA` |
| Low WRAM | $1FA8..$1FA9 | 2 | Main and sub window masks. Pause return directly rereads them. Only the main member participates in the shown Giga backup. | `00:85C6`, `00:85CC`, `00:C7D4`, `00:C7DA`, `08:A4FB`, `08:A577` |
| Low WRAM | $1FAA..$1FAB | 2 | Window logic restore bytes. The reset leaves them intact. | `00:C7F4`, `00:C7F7`, `00:C7FA`, `00:C7FD`, `08:A525`, `08:A581` |
| Pause record $1ED8 | +$15..+$16 | 2 | Temporary main and sub screen masks. These are independent of the global window-enable pair. | `00:C0B4`, `00:C720`, `00:C725`, `00:C7CA`, `00:C7CF` |
| Pause record $1ED8 | +$19..+$21 | 9 | Saved bytes in order C5, C6, C8, C9, CA, CF, CB, CC, CD. | `00:C72F`, `00:C748`, `00:C757`, `00:C7E0`, `00:C80A`, `00:C819` |
| Bank $7F | $CD40..$CD4B | 12 | Window backup in offset order C8, C5, 1FA8, C9, CA, CB, CC, CD, 1FAB, C2, C6, C1. The last byte is captured separately. | `08:9E88`, `08:A4E2`, `08:A4F0`, `08:A4FE`, `08:A528`, `08:A565`, `08:A577` |
| Bank $7F | $BE00 | 1 | Victory path backs up player HP here before the broad clear removes its source byte. | `00:9C31`, `00:9C34`, `00:9C3B`, `00:DA65` |
| Low WRAM | $1FB3 | 1 | Set to two spare lives only after the second no-lives reset. | `00:9D4F`, `00:9D5D` |
| System direct page | +$D0..+$D3 | 4 | Outer and inner modes, gate and local step. Outside the broad clear and reset explicitly by the surrounding callers. | `00:9231`, `00:9631`, `00:9639`, `00:96AE`, `00:96BF`, `00:96C3`, `00:9D64` |
| System direct page | +$3C | 1 | Ordinal selection. The dispatch doubles this byte, in contrast to the mode offsets at +$D0 and +$D1. | `00:9052`, `00:91FD`, `00:91FF`, `00:9201`, `00:9245` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:88B1` | `AF 87` | `00` | `00:87AF` | `00:88B0` | Opening handoff. |
| `00:88B6` | `AF 87` | `00` | `00:87AF` | `00:88B5` | Opening handoff. |
| `00:88B9` | `9D 85` | `00` | `00:859D` | `00:88B8` | Apply immediate writes and establish the low-memory defaults. |
| `00:88BC` | `55 DA` | `00` | `00:DA55` | `00:88BB` | Clear the separate work range. |
| `00:88BF` | `FC 87` | `00` | `00:87FC` | `00:88BE` | Disable the descriptor heads. |
| `00:88C2` | `CD 86` | `00` | `00:86CD` | `00:88C1` | Tail jump to the common scheduling chain. |
| `00:89FF` | `AF 87` | `00` | `00:87AF` | `00:89FE` | Opening handoff with a continuation. |
| `00:8A04` | `AF 87` | `00` | `00:87AF` | `00:8A03` | Opening handoff with a continuation. |
| `00:8A07` | `9D 85` | `00` | `00:859D` | `00:8A06` | Reestablish the same defaults. |
| `00:8A0A` | `55 DA` | `00` | `00:DA55` | `00:8A09` | Clear the work range. |
| `00:8A0D` | `FC 87` | `00` | `00:87FC` | `00:8A0C` | Disable the transfer channels. |
| `00:8A10` | `CD 86` | `00` | `00:86CD` | `00:8A0F` | Keep a local return address. |
| `00:8E41` | `AF 87` | `00` | `00:87AF` | `00:8E40` | Preparatory call with X=0. |
| `00:8E46` | `AF 87` | `00` | `00:87AF` | `00:8E45` | Repeat with X=1. |
| `00:8E49` | `68 85` | `00` | `00:8568` | `00:8E48` | Seed $CF and $C7 before the shared reset. |
| `00:8E4C` | `9D 85` | `00` | `00:859D` | `00:8E4B` | This call repeats the six scroll clears and $CE initialization. |
| `00:8E4F` | `55 DA` | `00` | `00:DA55` | `00:8E4E` | Clear the work range. |
| `00:8E52` | `FC 87` | `00` | `00:87FC` | `00:8E51` | Clear the descriptor heads. |
| `00:8E55` | `CD 86` | `00` | `00:86CD` | `00:8E54` | Tail jump to the scheduling chain. |
| `00:9067` | `AF 87` | `00` | `00:87AF` | `00:9066` | Variant with paired map-control setup and a continuation. |
| `00:906C` | `AF 87` | `00` | `00:87AF` | `00:906B` | Variant with paired map-control setup and a continuation. |
| `00:906F` | `68 85` | `00` | `00:8568` | `00:906E` | Explicit setup also seeds $CF here. |
| `00:9072` | `9D 85` | `00` | `00:859D` | `00:9071` | Set display defaults. |
| `00:9075` | `55 DA` | `00` | `00:DA55` | `00:9074` | Clear work range. |
| `00:9078` | `FC 87` | `00` | `00:87FC` | `00:9077` | Clear descriptor heads. |
| `00:907B` | `CD 86` | `00` | `00:86CD` | `00:907A` | Schedule with a local return address. |
| `00:9219` | `AF 87` | `00` | `00:87AF` | `00:9218` | Transition to the regular mode table. |
| `00:921E` | `AF 87` | `00` | `00:87AF` | `00:921D` | Transition to the regular mode table. |
| `00:9221` | `9D 85` | `00` | `00:859D` | `00:9220` | Common display-state reset. |
| `00:9224` | `55 DA` | `00` | `00:DA55` | `00:9223` | Clear the work range. |
| `00:9227` | `FC 87` | `00` | `00:87FC` | `00:9226` | Clear seven descriptor heads. |
| `00:922A` | `CD 86` | `00` | `00:86CD` | `00:9229` | Enter the scheduling tail. |
| `00:922D` | `CB ED` | `00` | `00:EDCB` | `00:922C` | Additional local initialization. |
| `00:9238` | `39 96` | `00` | `00:9639` | `00:9237` | Direct jump to regular dispatch. |
| `00:969B` | `AF 87` | `00` | `00:87AF` | `00:969A` | Secondary selectors cleared before setup. |
| `00:96A0` | `AF 87` | `00` | `00:87AF` | `00:969F` | Secondary selectors cleared before setup. |
| `00:96A3` | `9D 85` | `00` | `00:859D` | `00:96A2` | Common display defaults. |
| `00:96A6` | `55 DA` | `00` | `00:DA55` | `00:96A5` | Clear the work range. |
| `00:96A9` | `FC 87` | `00` | `00:87FC` | `00:96A8` | Clear descriptors. |
| `00:96AC` | `CD 86` | `00` | `00:86CD` | `00:96AB` | Tail jump into the common scheduling chain. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Offset $00. Post-transition gate. |
| `00:96B5` | `F5 96` | `00` | `00:96F5` | `00:96B0` | Offset $02. Next secondary step. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Offset $04. Stage processing. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Offset $06. Alternate route. |
| `00:96BB` | `19 9D` | `00` | `00:9D19` | `00:96B0` | Offset $08. Immediate return. |
| `00:96BD` | `1A 9D` | `00` | `00:9D1A` | `00:96B0` | Offset $0A. No-lives path, including both reset requests. |
| `00:96C6` | `9D 85` | `00` | `00:859D` | `00:96C5` | Common display defaults without an adjacent $87AF pair. |
| `00:96C9` | `55 DA` | `00` | `00:DA55` | `00:96C8` | Work reset. |
| `00:96CC` | `FC 87` | `00` | `00:87FC` | `00:96CB` | Descriptor reset. |
| `00:96CF` | `CD 86` | `00` | `00:86CD` | `00:96CE` | Schedule. |
| `00:9738` | `AF 87` | `00` | `00:87AF` | `00:9737` | Stage route continuation. |
| `00:973D` | `AF 87` | `00` | `00:87AF` | `00:973C` | Stage route continuation. |
| `00:9740` | `9D 85` | `00` | `00:859D` | `00:973F` | Shared defaults following both preparations. |
| `00:9743` | `55 DA` | `00` | `00:DA55` | `00:9742` | Clear work range. |
| `00:9746` | `FC 87` | `00` | `00:87FC` | `00:9745` | Clear descriptors. |
| `00:9749` | `CD 86` | `00` | `00:86CD` | `00:9748` | Schedule and retain the local return. |
| `00:99CC` | `AF 87` | `00` | `00:87AF` | `00:99CB` | Spare-life handoff. |
| `00:99D1` | `AF 87` | `00` | `00:87AF` | `00:99D0` | Spare-life handoff. |
| `00:99D4` | `9D 85` | `00` | `00:859D` | `00:99D3` | Reset the display defaults. |
| `00:99D7` | `55 DA` | `00` | `00:DA55` | `00:99D6` | Clear work range. |
| `00:99DA` | `FC 87` | `00` | `00:87FC` | `00:99D9` | Clear descriptors. |
| `00:99DD` | `CD 86` | `00` | `00:86CD` | `00:99DC` | Tail jump to the scheduling chain. |
| `00:9C2A` | `AF 87` | `00` | `00:87AF` | `00:9C29` | Victory handoff. |
| `00:9C2F` | `AF 87` | `00` | `00:87AF` | `00:9C2E` | Victory handoff. |
| `00:9C39` | `9D 85` | `00` | `00:859D` | `00:9C38` | Apply defaults. |
| `00:9C3C` | `55 DA` | `00` | `00:DA55` | `00:9C3B` | The work clear includes the source byte $09FF. |
| `00:9C3F` | `FC 87` | `00` | `00:87FC` | `00:9C3E` | Disable descriptor heads. |
| `00:9C44` | `B6 AF` | `00` | `00:AFB6` | `00:9C43` | Insert the separate local service with Y=$20. |
| `00:9C47` | `CD 86` | `00` | `00:86CD` | `00:9C46` | Only then schedule. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Jump to an alternate route. |
| `00:9D1B` | `19 86` | `00` | `00:8619` | `00:9D1A` | Begin transition. |
| `00:9D2C` | `9D 85` | `00` | `00:859D` | `00:9D2B` | Set display defaults. |
| `00:9D2F` | `FC 87` | `00` | `00:87FC` | `00:9D2E` | Proceed directly to descriptor reset. No $DA55 here. |
| `00:9D36` | `00 80 01` | encoded | `01:8000` | `00:9D35` | Separate control request using X=$10, Y=0. |
| `00:9D3C` | `11 80 01` | encoded | `01:8011` | `00:9D3B` | Second control request using Y=$12. |
| `00:9D40` | `5F 81` | `00` | `00:815F` | `00:9D3F` | Schedule once before the broad reset. |
| `00:9D45` | `AF 87` | `00` | `00:87AF` | `00:9D44` | No-lives pass two. |
| `00:9D4A` | `AF 87` | `00` | `00:87AF` | `00:9D49` | No-lives pass two. |
| `00:9D4D` | `9D 85` | `00` | `00:859D` | `00:9D4C` | Set the same display defaults again. |
| `00:9D50` | `55 DA` | `00` | `00:DA55` | `00:9D4F` | Clear the work range only on this pass. |
| `00:9D53` | `FC 87` | `00` | `00:87FC` | `00:9D52` | Reset descriptors again. |
| `00:9D56` | `CD 86` | `00` | `00:86CD` | `00:9D55` | Use the full scheduling chain. |
| `00:9D59` | `41 EF` | `00` | `00:EF41` | `00:9D58` | Continue local setup. |
| `00:A1CF` | `AF 87` | `00` | `00:87AF` | `00:A1CE` | Additional opening handoff. |
| `00:A1D4` | `AF 87` | `00` | `00:87AF` | `00:A1D3` | Additional opening handoff. |
| `00:A1D7` | `9D 85` | `00` | `00:859D` | `00:A1D6` | Reset display state. |
| `00:A1DA` | `55 DA` | `00` | `00:DA55` | `00:A1D9` | Clear work range. |
| `00:A1DD` | `FC 87` | `00` | `00:87FC` | `00:A1DC` | Clear descriptors. |
| `00:A1E0` | `CD 86` | `00` | `00:86CD` | `00:A1DF` | Schedule and retain local return. |
| `00:A1E5` | `11 80 01` | encoded | `01:8011` | `00:A1E4` | Separate control request. |
| `00:A1EB` | `B6 AF` | `00` | `00:AFB6` | `00:A1EA` | Service with Y=$20. |
| `00:A1EE` | `5F 81` | `00` | `00:815F` | `00:A1ED` | Tail jump to scheduling again. |
| `00:86CE` | `DB 86` | `00` | `00:86DB` | `00:86CD` | Prepare staging separately. |
| `00:86D5` | `5F 81` | `00` | `00:815F` | `00:86D4` | Transfer to the scheduler. A jump into this chain retains the earlier caller return address. |
| `00:802C` | `00 80` | `08` | `08:8000` | `00:802B` | Indexed ROM source with data bank $08. |
| `00:C105` | `C0 C6` | `00` | `00:C6C0` | `00:C104` | Save transfer state. |
| `00:C108` | `18 C7` | `00` | `00:C718` | `00:C107` | Snapshot selected register shadows to the pause record. |
| `00:C3A0` | `F9 C6` | `00` | `00:C6F9` | `00:C39F` | Restore transfer state. |
| `00:C3A3` | `CA C7` | `00` | `00:C7CA` | `00:C3A2` | Restore the register shadows and masks using distinct sources. |
| `00:C3A6` | `7E CB` | `00` | `00:CB7E` | `00:C3A5` | Pause return context. |
| `00:8E5C` | `64 8E` | `00` | `00:8E64` | `00:8E59` | Offset $00. Continuation without the immediate $859D call. |
| `00:8E5E` | `F9 8E` | `00` | `00:8EF9` | `00:8E59` | Offset $02. Continuation without the immediate $859D call. |
| `00:8E60` | `75 8F` | `00` | `00:8F75` | `00:8E59` | Offset $04. Continuation without the immediate $859D call. |
| `00:8E62` | `15 90` | `00` | `00:9015` | `00:8E59` | Offset $06. Continuation without the immediate $859D call. |
| `00:9048` | `4E 90` | `00` | `00:904E` | `00:9045` | Offset $00. Begin setup. |
| `00:904A` | `54 91` | `00` | `00:9154` | `00:9045` | Offset $02. Following state. |
| `00:904C` | `BC 91` | `00` | `00:91BC` | `00:9045` | Offset $04. Third state. |
| `00:9057` | `BD 81` | `00` | `00:81BD` | `00:9056` | Schedule a delay. |
| `00:905A` | `19 86` | `00` | `00:8619` | `00:9059` | Begin the transition. |
| `00:905F` | `EF 84` | `00` | `00:84EF` | `00:905E` | Command with Y=2, before the reset calls. |
| `00:91F6` | `E3 92` | `00` | `00:92E3` | `00:91F5` | Route selection after the gate. |
| `00:91FB` | `EF 84` | `00` | `00:84EF` | `00:91FA` | Submit the Y=2 command. |
| `00:9204` | `0A 92` | `00` | `00:920A` | `00:9201` | Offset $00. Clear three player bytes, enter regular setup. |
| `00:9206` | `16 92` | `00` | `00:9216` | `00:9201` | Offset $02. Reapply the display state before regular dispatch. |
| `00:9208` | `3A 92` | `00` | `00:923A` | `00:9201` | Offset $04. Different continuation. |
| `00:9214` | `31 96` | `00` | `00:9631` | `00:9213` | Enter above the regular dispatcher. |
| `00:963F` | `5F 81` | `00` | `00:815F` | `00:963E` | Yield after mode work. |
| `00:9643` | `47 96` | `00` | `00:9647` | `00:963B` | Offset $00. Initialize progression. |
| `00:9645` | `AE 96` | `00` | `00:96AE` | `00:963B` | Offset $02. Use the secondary selector at +$D1. |
| `00:96F3` | `69 BC` | `00` | `00:BC69` | `00:96F2` | Both a nonzero entry marker and the later $1FD2 condition reach this jump. |
| `00:923B` | `36 EA` | `00` | `00:EA36` | `00:923A` | Separate helper. |
| `00:C0C2` | `C8 C0` | `00` | `00:C0C8` | `00:C0BA` | Offset $00. Open pause. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Offset $02. Active pause. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Offset $04. Close pause. |
| `08:A4D1` | `2D A5 08` | encoded | `08:A52D` | `08:A4D0` | Apply the window backup before the controller leaves this phase. |
| `08:9E8D` | `DF A4 08` | encoded | `08:A4DF` | `08:9E8C` | Save the remaining window controls before modifications. |
| `08:9ED9` | `9F A5 08` | encoded | `08:A59F` | `08:9ED8` | Continue the effect controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:859D

Reset selected registers and software copies.

```asm
; Source    M   X   Instruction       Interpretation
00:859D   8   8   LDA #$09          ; Byte A required on entry. The following store has no software $CF counterpart here.
00:859F   8   8   STA $2105         ; Set BGMODE to $09 immediately.
00:85A2   8   8   STZ $2106         ; Clear MOSAIC.
00:85A5   8   8   REP #$20          ; Widen only A for six direct-page word clears. None of these STZ operations changes the hidden B byte.
00:85A7  16   8   STZ $B5           ; Zero the first scroll pair at +$B5,+$B7.
00:85A9  16   8   STZ $B7
00:85AB  16   8   STZ $B9           ; Second pair at +$B9,+$BB.
00:85AD  16   8   STZ $BB
00:85AF  16   8   STZ $BD           ; Third pair at +$BD,+$BF. The last byte touched is +$C0.
00:85B1  16   8   STZ $BF
00:85B3  16   8   SEP #$20          ; Restore byte stores. The index width still matches the caller.
00:85B5   8   8   STZ $2123         ; Clear W12SEL and its software copy.
00:85B8   8   8   STZ $00C5
00:85BB   8   8   STZ $2124         ; Clear W34SEL and its software copy.
00:85BE   8   8   STZ $00C6
00:85C1   8   8   STZ $C2           ; A direct-page byte clear. With D=0 this aliases the later absolute $00C2 store.
00:85C3   8   8   STZ $212E         ; Clear main window enable immediately.
00:85C6   8   8   STZ $1FA8         ; Clear the restore source for the main mask.
00:85C9   8   8   STZ $212F         ; Clear sub window enable immediately.
00:85CC   8   8   STZ $1FA9         ; Clear the restore source for the sub mask.
00:85CF   8   8   STZ $00C9         ; Clear the $2130 shadow only.
00:85D2   8   8   STZ $00CA         ; Clear the $2131 shadow only.
00:85D5   8   8   LDA #$E0          ; Select all three component writes with zero magnitude.
00:85D7   8   8   STA $2132         ; One immediate COLDATA write.
00:85DA   8   8   STA $00CB         ; Keep the raw $E0 request in each of three shadow bytes.
00:85DD   8   8   STA $00CC
00:85E0   8   8   STA $00CD
00:85E3   8   8   LDA #$17          ; Bits 0, 1, 2 and 4.
00:85E5   8   8   STA $212C         ; Write TM.
00:85E8   8   8   STA $00C1         ; Match its saved value.
00:85EB   8   8   STZ $212D         ; Write TS.
00:85EE   8   8   STZ $00C2         ; Mirror TS with an absolute store.
00:85F1   8   8   LDA #$0A          ; Final load determines N=0 and Z=0. Carry and overflow are unchanged through this helper.
00:85F3   8   8   STA $00CE         ; Write the $2109 shadow without issuing the device store here.
00:85F6   8   8   RTS               ; Return locally with byte A=$0A.
```

### 00:8568

Extra setup preceding only two of the reviewed calls.

```asm
; Source    M   X   Instruction       Interpretation
00:8568   8   8   REP #$20
00:856A  16   8   STZ $B5           ; Also clear six scroll words. The common reset soon clears the same bytes again.
00:856C  16   8   STZ $B7
00:856E  16   8   STZ $B9
00:8570  16   8   STZ $BB
00:8572  16   8   STZ $BD
00:8574  16   8   STZ $BF
00:8576  16   8   SEP #$30          ; Normalize both widths to eight bits.
00:8578   8   8   LDA #$09
00:857A   8   8   STA $00CF         ; Set the mode shadow that $859D leaves alone.
00:857D   8   8   LDA #$51
00:857F   8   8   STA $2107         ; Set BG1 map control.
00:8582   8   8   LDA #$59
00:8584   8   8   STA $2108         ; Set BG2 map control.
00:8587   8   8   LDA #$0A
00:8589   8   8   STA $2109         ; Direct $2109 write occurs here.
00:858C   8   8   STA $00CE         ; Set $CE, duplicated later by $859D.
00:858F   8   8   LDA #$11
00:8591   8   8   STA $210B         ; Write $210B.
00:8594   8   8   LDA #$00
00:8596   8   8   STA $210C         ; Write $210C.
00:8599   8   8   STA $00C7         ; Clear $C7. This survives the following common reset.
00:859C   8   8   RTS
```

### 00:88AE

Opening handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:88AE   8   8   LDX #$00          ; Prepare indexes zero and one in sequence.
00:88B0   8   8   JSR $87AF
00:88B3   8   8   LDX #$01
00:88B5   8   8   JSR $87AF
00:88B8   8   8   JSR $859D         ; Apply immediate writes and establish the low-memory defaults.
00:88BB   8   8   JSR $DA55         ; Clear the separate work range.
00:88BE   8   8   JSR $87FC         ; Disable the descriptor heads.
00:88C1   8   8   JMP $86CD         ; Tail jump to the common scheduling chain.
```

### 00:89F8

Opening handoff with a continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:89F8   8   8   LDA #$1A
00:89FA   8   8   STA $3A           ; Advance +$3A to $1A first.
00:89FC   8   8   LDX #$00
00:89FE   8   8   JSR $87AF
00:8A01   8   8   LDX #$01
00:8A03   8   8   JSR $87AF
00:8A06   8   8   JSR $859D         ; Reestablish the same defaults.
00:8A09   8   8   JSR $DA55         ; Clear the work range.
00:8A0C   8   8   JSR $87FC         ; Disable the transfer channels.
00:8A0F   8   8   JSR $86CD         ; Keep a local return address.
00:8A12   8   8   LDY #$12          ; Continue by loading Y independently of register reset output.
```

### 00:8E3E

Variant with paired map-control setup and a tail jump.

```asm
; Source    M   X   Instruction       Interpretation
00:8E3E   8   8   LDX #$00
00:8E40   8   8   JSR $87AF         ; Preparatory call with X=0.
00:8E43   8   8   LDX #$01
00:8E45   8   8   JSR $87AF         ; Repeat with X=1.
00:8E48   8   8   JSR $8568         ; Seed $CF and $C7 before the shared reset.
00:8E4B   8   8   JSR $859D         ; This call repeats the six scroll clears and $CE initialization.
00:8E4E   8   8   JSR $DA55         ; Clear the work range.
00:8E51   8   8   JSR $87FC         ; Clear the descriptor heads.
00:8E54   8   8   JMP $86CD         ; Tail jump to the scheduling chain.
```

### 00:9061

Variant with paired map-control setup and a continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:9061   8   8   STZ $09D1         ; Clear $09D1 outside both later reset ranges.
00:9064   8   8   LDX #$00
00:9066   8   8   JSR $87AF
00:9069   8   8   LDX #$01
00:906B   8   8   JSR $87AF
00:906E   8   8   JSR $8568         ; Explicit setup also seeds $CF here.
00:9071   8   8   JSR $859D         ; Set display defaults.
00:9074   8   8   JSR $DA55         ; Clear work range.
00:9077   8   8   JSR $87FC         ; Clear descriptor heads.
00:907A   8   8   JSR $86CD         ; Schedule with a local return address.
00:907D   8   8   STZ $1FD0         ; Clear $1FD0 separately on continuation.
```

### 00:9216

Transition to the regular mode table.

```asm
; Source    M   X   Instruction       Interpretation
00:9216   8   8   LDX #$00          ; Enter the pair with X=0.
00:9218   8   8   JSR $87AF
00:921B   8   8   LDX #$01
00:921D   8   8   JSR $87AF
00:9220   8   8   JSR $859D         ; Common display-state reset.
00:9223   8   8   JSR $DA55         ; Clear the work range.
00:9226   8   8   JSR $87FC         ; Clear seven descriptor heads.
00:9229   8   8   JSR $86CD         ; Enter the scheduling tail.
00:922C   8   8   JSR $EDCB         ; Additional local initialization.
00:922F   8   8   LDA #$02
00:9231   8   8   STA $D0           ; Select top-level offset 2.
00:9233   8   8   STZ $D1           ; Reset both secondary selectors.
00:9235   8   8   STZ $D2
00:9237   8   8   JMP $9639         ; Direct jump to regular dispatch.
```

### 00:9694

Secondary selectors cleared before setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9694   8   8   STZ $D1           ; Clear +$D1 and +$D2 independently of $859D.
00:9696   8   8   STZ $D2
00:9698   8   8   LDX #$00
00:969A   8   8   JSR $87AF
00:969D   8   8   LDX #$01
00:969F   8   8   JSR $87AF
00:96A2   8   8   JSR $859D         ; Common display defaults.
00:96A5   8   8   JSR $DA55         ; Clear the work range.
00:96A8   8   8   JSR $87FC         ; Clear descriptors.
00:96AB   8   8   JMP $86CD         ; Tail jump into the common scheduling chain.
```

### 00:96AE

Stage-mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; Use +$D1 as an unscaled byte offset.
00:96B0   8   8   JMP ($96B3,X)     ; Read a word from program bank $00.
```

### 00:96BF

One-time setup within the secondary selector.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2
00:96C1   8   8   BNE $00:96F2      ; Nonzero +$D2 skips this sequence.
00:96C3   8   8   INC $D2           ; Advance before scheduling.
00:96C5   8   8   JSR $859D         ; Common display defaults without an adjacent $87AF pair.
00:96C8   8   8   JSR $DA55         ; Work reset.
00:96CB   8   8   JSR $87FC         ; Descriptor reset.
00:96CE   8   8   JSR $86CD         ; Schedule.
00:96D1   8   8   LDA $1FD2         ; Post-schedule condition comes from $1FD2.
00:96D4   8   8   BNE $00:96F2      ; The reset flags are no longer live.
```

### 00:9735

Stage route continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:9735   8   8   LDX #$00
00:9737   8   8   JSR $87AF
00:973A   8   8   LDX #$01
00:973C   8   8   JSR $87AF
00:973F   8   8   JSR $859D         ; Shared defaults following both preparations.
00:9742   8   8   JSR $DA55         ; Clear work range.
00:9745   8   8   JSR $87FC         ; Clear descriptors.
00:9748   8   8   JSR $86CD         ; Schedule and retain the local return.
00:974B   8   8   LDY #$12          ; Continuation selects $12 in Y.
```

### 00:99C4

Spare-life handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4         ; Write $1FB4 above the later broad-clear range.
00:99C9   8   8   LDX #$00
00:99CB   8   8   JSR $87AF
00:99CE   8   8   LDX #$01
00:99D0   8   8   JSR $87AF
00:99D3   8   8   JSR $859D         ; Reset the display defaults.
00:99D6   8   8   JSR $DA55         ; Clear work range.
00:99D9   8   8   JSR $87FC         ; Clear descriptors.
00:99DC   8   8   JMP $86CD         ; Tail jump to the scheduling chain.
```

### 00:9C27

Victory handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:9C27   8   8   LDX #$00
00:9C29   8   8   JSR $87AF
00:9C2C   8   8   LDX #$01
00:9C2E   8   8   JSR $87AF
00:9C31   8   8   LDA $09FF         ; Read player HP before the work reset.
00:9C34   8   8   STA $7FBE00       ; Save the entire byte outside low WRAM.
00:9C38   8   8   JSR $859D         ; Apply defaults.
00:9C3B   8   8   JSR $DA55         ; The work clear includes the source byte $09FF.
00:9C3E   8   8   JSR $87FC         ; Disable descriptor heads.
00:9C41   8   8   LDY #$20
00:9C43   8   8   JSR $AFB6         ; Insert the separate local service with Y=$20.
00:9C46   8   8   JSR $86CD         ; Only then schedule.
```

### 00:9D16

Mode offset 6.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Jump to an alternate route.
```

### 00:9D19

Mode offset 8.

```asm
; Source    M   X   Instruction       Interpretation
00:9D19   8   8   RTS               ; Return without applying defaults.
```

### 00:9D1A

No-lives pass one, preserving the work range.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1A   8   8   JSR $8619         ; Begin transition.
00:9D1D   8   8   STZ $09D1         ; Explicit clears outside the later work range.
00:9D20   8   8   STZ $1FB5
00:9D23   8   8   STZ $1FD9
00:9D26   8   8   LDA #$17
00:9D28   8   8   STA $00C1         ; Seed the primary mask with $17. The helper writes the same value again.
00:9D2B   8   8   JSR $859D         ; Set display defaults.
00:9D2E   8   8   JSR $87FC         ; Proceed directly to descriptor reset. No $DA55 here.
00:9D31   8   8   LDX #$10
00:9D33   8   8   LDY #$00
00:9D35   8   8   JSL $018000       ; Separate control request using X=$10, Y=0.
00:9D39   8   8   LDY #$12
00:9D3B   8   8   JSL $018011       ; Second control request using Y=$12.
00:9D3F   8   8   JSR $815F         ; Schedule once before the broad reset.
```

### 00:9D42

No-lives pass two.

```asm
; Source    M   X   Instruction       Interpretation
00:9D42   8   8   LDX #$00          ; Repeat preparation with X=0 and X=1.
00:9D44   8   8   JSR $87AF
00:9D47   8   8   LDX #$01
00:9D49   8   8   JSR $87AF
00:9D4C   8   8   JSR $859D         ; Set the same display defaults again.
00:9D4F   8   8   JSR $DA55         ; Clear the work range only on this pass.
00:9D52   8   8   JSR $87FC         ; Reset descriptors again.
00:9D55   8   8   JSR $86CD         ; Use the full scheduling chain.
00:9D58   8   8   JSR $EF41         ; Continue local setup.
00:9D5B   8   8   LDA #$02
00:9D5D   8   8   STA $1FB3         ; Set two spare lives outside the reset span.
00:9D60   8   8   STZ $D1           ; Clear three selectors.
00:9D62   8   8   STZ $D2
00:9D64   8   8   STZ $D3
00:9D66   8   8   RTS
```

### 00:A1CC

Additional opening handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:A1CC   8   8   LDX #$00
00:A1CE   8   8   JSR $87AF
00:A1D1   8   8   LDX #$01
00:A1D3   8   8   JSR $87AF
00:A1D6   8   8   JSR $859D         ; Reset display state.
00:A1D9   8   8   JSR $DA55         ; Clear work range.
00:A1DC   8   8   JSR $87FC         ; Clear descriptors.
00:A1DF   8   8   JSR $86CD         ; Schedule and retain local return.
00:A1E2   8   8   LDY #$12
00:A1E4   8   8   JSL $018011       ; Separate control request.
00:A1E8   8   8   LDY #$20
00:A1EA   8   8   JSR $AFB6         ; Service with Y=$20.
00:A1ED   8   8   JMP $815F         ; Tail jump to scheduling again.
```

### 00:DA55

Broader memory reset immediately following 12 calls.

```asm
; Source    M   X   Instruction       Interpretation
00:DA55   8   8   PHB               ; Save DBR and CPU status.
00:DA56   8   8   PHP
00:DA57   8   8   SEP #$30
00:DA59   8   8   LDA #$00          ; Force DBR=$00 for indexed low-WRAM access.
00:DA5B   8   8   PHA
00:DA5C   8   8   PLB
00:DA5D   8   8   REP #$30          ; Word A and indexes.
00:DA5F  16  16   LDX #$09D8        ; Start at $09D8.
00:DA62  16  16   LDY #$0ACF        ; Exactly $0ACF words.
00:DA65  16  16   STZ $0000,X       ; Clear two bytes at X, then advance by two.
00:DA68  16  16   INX
00:DA69  16  16   INX
00:DA6A  16  16   DEY
00:DA6B  16  16   BNE $00:DA65      ; Last store begins at $1F74. This range excludes $1FA8 and $1FA9.
00:DA6D  16  16   PLP               ; Restore status and caller widths.
```

### 00:DA6E

Return from memory reset.

```asm
; Source    M   X   Instruction       Interpretation
00:DA6E   8   8   PLB               ; Restore DBR, setting N and Z from that byte.
00:DA6F   8   8   RTS               ; X and Y high bytes are truncated for these byte-index callers.
```

### 00:87FC

Independent descriptor reset following all thirteen calls.

```asm
; Source    M   X   Instruction       Interpretation
00:87FC   8   8   STZ $08D1         ; Clear seven one-byte headers at stride seven. The record bodies persist.
00:87FF   8   8   STZ $08D8
00:8802   8   8   STZ $08DF
00:8805   8   8   STZ $08E6
00:8808   8   8   STZ $08ED
00:880B   8   8   STZ $08F4
00:880E   8   8   STZ $08FB         ; Seventh header.
00:8811   8   8   STZ $420C         ; Disable the device channels.
00:8814   8   8   RTS               ; The preceding $859D result is not tested.
```

### 00:86CD

Common scheduling tail.

```asm
; Source    M   X   Instruction       Interpretation
00:86CD   8   8   JSR $86DB         ; Prepare staging separately.
00:86D0   8   8   LDA #$07
00:86D2   8   8   TSB $A3           ; Set the low three bits without discarding any preexisting high bits.
00:86D4   8   8   JMP $815F         ; Transfer to the scheduler. A jump into this chain retains the earlier caller return address.
```

### 00:815F

Scheduling request.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Save index registers and flags before changing widths.
00:8160   8   8   PHY
00:8161   8   8   PHP
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Use the constant $0102, independent of A returned by $859D.
00:8169  16   8   BRA $00:8175      ; Enter the common stack-save path with A16 and X8.
```

### 00:8175

Record request and yield.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0           ; Select the active task offset at +$A0.
00:8177  16   8   STA $30,X         ; Write request word.
00:8179  16   8   TSC               ; Get stack pointer.
00:817A  16   8   STA $34,X         ; Save the task stack pointer.
00:817C  16   8   SEP #$30          ; Narrow both widths.
00:817E   8   8   BRA $00:8118      ; Rejoin the scheduler.
```

### 00:801A

Boot relocation for the following register consumers.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08          ; Select DBR $08.
00:801C   8   8   PHA
00:801D   8   8   PLB
00:801E   8   8   REP #$30
00:8020  16  16   LDA #$85DD        ; Last source byte $85DD.
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Round the last source offset down to $05DC for a final word.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read from bank $08.
00:802E  16  16   STA $7E2000,X     ; Write the same word at $7E:2000 plus X.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Descend by two through zero.
00:8036  16  16   SEP #$30
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select DBR $06 afterward.
```

### 08:80BE

Display transfer at runtime $7E:20BE through $7E:2134.

Executed from `7E:20BE` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:80BE  7E:20BE   8  16   LDA $B5           ; Send each scroll word as low then high byte to the same port.
08:80C0  7E:20C0   8  16   STA $210D         ; BG1 horizontal.
08:80C3  7E:20C3   8  16   LDA $B6
08:80C5  7E:20C5   8  16   STA $210D
08:80C8  7E:20C8   8  16   LDA $B7
08:80CA  7E:20CA   8  16   STA $210E         ; BG1 vertical.
08:80CD  7E:20CD   8  16   LDA $B8
08:80CF  7E:20CF   8  16   STA $210E
08:80D2  7E:20D2   8  16   LDA $B9
08:80D4  7E:20D4   8  16   STA $210F         ; BG2 horizontal.
08:80D7  7E:20D7   8  16   LDA $BA
08:80D9  7E:20D9   8  16   STA $210F
08:80DC  7E:20DC   8  16   LDA $BB
08:80DE  7E:20DE   8  16   STA $2110         ; BG2 vertical.
08:80E1  7E:20E1   8  16   LDA $BC
08:80E3  7E:20E3   8  16   STA $2110
08:80E6  7E:20E6   8  16   LDA $BD
08:80E8  7E:20E8   8  16   STA $2111         ; BG3 horizontal.
08:80EB  7E:20EB   8  16   LDA $BE
08:80ED  7E:20ED   8  16   STA $2111
08:80F0  7E:20F0   8  16   LDA $BF
08:80F2  7E:20F2   8  16   STA $2112         ; BG3 vertical.
08:80F5  7E:20F5   8  16   LDA $C0
08:80F7  7E:20F7   8  16   STA $2112
08:80FA  7E:20FA   8  16   LDA $CF           ; Load +$CF. The earlier immediate $2105 write does not determine this byte.
08:80FC  7E:20FC   8  16   STA $2105         ; Publish mode again from the shadow.
08:80FF  7E:20FF   8  16   LDA $C9
08:8101  7E:2101   8  16   STA $2130         ; Publish +$C9 to $2130.
08:8104  7E:2104   8  16   LDA $CA
08:8106  7E:2106   8  16   STA $2131         ; Publish +$CA to $2131.
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123         ; Repeat the first window-selection byte.
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124         ; Repeat the second window-selection byte.
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125         ; Use the retained +$C8 for the third selection.
08:8118  7E:2118   8  16   LDA $CB
08:811A  7E:211A   8  16   ORA #$20          ; OR with $20 leaves a raw reset value $E0 unchanged.
08:811C  7E:211C   8  16   STA $2132
08:811F  7E:211F   8  16   LDA $CC
08:8121  7E:2121   8  16   ORA #$40          ; The same holds for OR with $40.
08:8123  7E:2123   8  16   STA $2132
08:8126  7E:2126   8  16   LDA $CD
08:8128  7E:2128   8  16   ORA #$80          ; And for OR with $80.
08:812A  7E:212A   8  16   STA $2132
08:812D  7E:212D   8  16   LDA $CE
08:812F  7E:212F   8  16   STA $2109         ; Send +$CE to $2109 here.
08:8132  7E:2132   8  16   LDA $C7
08:8134  7E:2134   8  16   STA $210C         ; Publish +$C7 to $210C.
```

### 08:8334

Mask publication at runtime $7E:2334.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Main mask from +$C1.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; Sub mask from +$C2.
08:833E  7E:233E   8   8   RTS               ; Local return in the relocated bank.
```

### 08:8499

Another publication path at runtime $7E:2499.

Executed from `7E:2499` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8499  7E:2499   8   8   LDA #$80
08:849B  7E:249B   8   8   STA $2100         ; Enter forced blank.
08:849E  7E:249E   8   8   LDA $00C1
08:84A1  7E:24A1   8   8   STA $212C         ; Use absolute $00C1.
08:84A4  7E:24A4   8   8   LDA $00C2
08:84A7  7E:24A7   8   8   STA $212D         ; Use absolute $00C2.
08:84AA  7E:24AA   8   8   LDA $00CF
08:84AD  7E:24AD   8   8   STA $2105         ; Publish mode from $00CF.
08:84B0  7E:24B0   8   8   LDA $00CB
08:84B3  7E:24B3   8   8   STA $2132         ; One unmodified $00CB byte instead of the three OR operations.
08:84B6  7E:24B6   8   8   LDA $00CE
08:84B9  7E:24B9   8   8   STA $2109         ; Copy $00CE.
08:84BC  7E:24BC   8   8   LDA $00C7
08:84BF  7E:24BF   8   8   STA $210C         ; Copy $00C7.
```

### 00:C102

Pause entry context.

```asm
; Source    M   X   Instruction       Interpretation
00:C102   8   8   SEP #$30          ; Byte registers, D=$1ED8 on this path.
00:C104   8   8   JSR $C6C0         ; Save transfer state.
00:C107   8   8   JSR $C718         ; Snapshot selected register shadows to the pause record.
00:C10A   8   8   LDA #$04
00:C10C   8   8   STA $1F22
00:C10F   8   8   STA $1F23
```

### 00:C39F

Pause return context.

```asm
; Source    M   X   Instruction       Interpretation
00:C39F   8   8   JSR $C6F9         ; Restore transfer state.
00:C3A2   8   8   JSR $C7CA         ; Restore the register shadows and masks using distinct sources.
00:C3A5   8   8   JSR $CB7E
```

### 00:C718

Pause record and temporary display state.

```asm
; Source    M   X   Instruction       Interpretation
00:C718   8   8   LDA $00B4
00:C71B   8   8   STA $14           ; Record +$14 receives $00B4.
00:C71D   8   8   LDA $00C1
00:C720   8   8   STA $15           ; Record +$15 and +$16 receive the main and sub screen masks.
00:C722   8   8   LDA $00C2
00:C725   8   8   STA $16
00:C727   8   8   LDA $1FAC
00:C72A   8   8   STA $2F
00:C72C   8   8   LDA $00C5
00:C72F   8   8   STA $19           ; Record +$19 through +$1B receive $C5, $C6 and $C8. The $C7 byte is skipped.
00:C731   8   8   LDA $00C6
00:C734   8   8   STA $1A
00:C736   8   8   LDA $00C8
00:C739   8   8   STA $1B
00:C73B   8   8   LDA $00C9
00:C73E   8   8   STA $1C           ; Record +$1C and +$1D receive the color-control pair.
00:C740   8   8   LDA $00CA
00:C743   8   8   STA $1D
00:C745   8   8   LDA $00CF
00:C748   8   8   STA $1E           ; Save $CF at +$1E.
00:C74A   8   8   LDA $00CB
00:C74D   8   8   STA $1F           ; Save $CB through $CD at +$1F through +$21.
00:C74F   8   8   LDA $00CC
00:C752   8   8   STA $20
00:C754   8   8   LDA $00CD
00:C757   8   8   STA $21
00:C759   8   8   LDA $09D1
00:C75C   8   8   STA $26
00:C75E   8   8   LDA #$13
00:C760   8   8   STA $00C1         ; Temporarily select the main mask $13.
00:C763   8   8   STZ $00C2
00:C766   8   8   LDA #$09
00:C768   8   8   STA $00CF         ; Temporarily set mode shadow $09.
00:C76B   8   8   LDA #$0C
00:C76D   8   8   STA $00CB
00:C770   8   8   STA $00CC
00:C773   8   8   STA $00CD
00:C776   8   8   STZ $09D1
00:C779   8   8   STZ $212E         ; Clear both window-enable registers. The WRAM pair at $1FA8 is left available for return.
00:C77C   8   8   STZ $212F
00:C77F   8   8   STZ $1FAC
00:C782   8   8   STZ $00C5         ; Reset $C5 and $C6.
00:C785   8   8   STZ $00C6
00:C788   8   8   LDA #$20
00:C78A   8   8   STA $00C8         ; Temporarily change $C8 and $C9.
00:C78D   8   8   STA $00C9
00:C790   8   8   LDA #$81
00:C792   8   8   STA $00CA         ; Set $CA.
00:C795   8   8   STZ $2126
00:C798   8   8   STZ $2128
00:C79B   8   8   LDA #$FF
00:C79D   8   8   STA $2127
00:C7A0   8   8   STA $2129
00:C7A3   8   8   STZ $212A         ; Clear both window logic registers.
00:C7A6   8   8   STZ $212B
00:C7A9   8   8   LDA $09E6
00:C7AC   8   8   STA $22           ; Save four separate actor bytes at +$22 through +$25.
00:C7AE   8   8   LDA $0AF6
00:C7B1   8   8   STA $23
00:C7B3   8   8   LDA $0B16
00:C7B6   8   8   STA $24
00:C7B8   8   8   LDA $0B36
00:C7BB   8   8   STA $25
00:C7BD   8   8   STZ $09E6         ; Clear those source bytes temporarily.
00:C7C0   8   8   STZ $0AF6
00:C7C3   8   8   STZ $0B16
00:C7C6   8   8   STZ $0B36
00:C7C9   8   8   RTS
```

### 00:C7CA

The two window enables are restored directly from global RAM.

```asm
; Source    M   X   Instruction       Interpretation
00:C7CA   8   8   LDA $15
00:C7CC   8   8   STA $00C1         ; Restore +$15 and +$16 to $C1 and $C2.
00:C7CF   8   8   LDA $16
00:C7D1   8   8   STA $00C2
00:C7D4   8   8   LDA $1FA8         ; Read $1FA8 and $1FA9 rather than the pause record.
00:C7D7   8   8   STA $212E         ; Restore the main window-enable register.
00:C7DA   8   8   LDA $1FA9
00:C7DD   8   8   STA $212F         ; Restore the sub window-enable register.
00:C7E0   8   8   LDA $19
00:C7E2   8   8   STA $00C5         ; Restore the three selector bytes.
00:C7E5   8   8   LDA $1A
00:C7E7   8   8   STA $00C6
00:C7EA   8   8   LDA $1B
00:C7EC   8   8   STA $00C8
00:C7EF   8   8   LDA $2F
00:C7F1   8   8   STA $1FAC
00:C7F4   8   8   LDA $1FAA
00:C7F7   8   8   STA $212A         ; The two logic masks use $1FAA and $1FAB. $859D leaves both alone.
00:C7FA   8   8   LDA $1FAB
00:C7FD   8   8   STA $212B
00:C800   8   8   LDA $1C
00:C802   8   8   STA $00C9         ; Restore color controls.
00:C805   8   8   LDA $1D
00:C807   8   8   STA $00CA
00:C80A   8   8   LDA $1E
00:C80C   8   8   STA $00CF         ; Restore $CF.
00:C80F   8   8   LDA $1F
00:C811   8   8   STA $00CB         ; Restore the raw three-byte color request.
00:C814   8   8   LDA $20
00:C816   8   8   STA $00CC
00:C819   8   8   LDA $21
00:C81B   8   8   STA $00CD
00:C81E   8   8   LDA $26
00:C820   8   8   STA $09D1         ; Restore $09D1.
00:C823   8   8   LDA $22
00:C825   8   8   STA $09E6         ; Restore the four actor bytes.
00:C828   8   8   LDA $23
00:C82A   8   8   STA $0AF6
00:C82D   8   8   LDA $24
00:C82F   8   8   STA $0B16
00:C832   8   8   LDA $25
00:C834   8   8   STA $0B36
00:C837   8   8   RTS               ; No restoration of $CE on this path.
```

### 00:8E21

Gate for the first paired setup.

```asm
; Source    M   X   Instruction       Interpretation
00:8E21   8   8   LDX $3A
00:8E23   8   8   BNE $00:8E57      ; With +$3A nonzero go directly to the nested dispatch.
00:8E25   8   8   LDA #$02
00:8E27   8   8   STA $3A           ; Store the nonzero marker before the reset.
00:8E29   8   8   STZ $1FD0
00:8E2C   8   8   LDA #$10
00:8E2E   8   8   STA $1FD1
00:8E31   8   8   LDA #$00
00:8E33   8   8   STA $7F8400
00:8E37   8   8   LDA $7F840C
00:8E3B   8   8   STA $1FB4         ; Save the byte at $1FB4, above $1F75.
```

### 00:8E57

Skip path.

```asm
; Source    M   X   Instruction       Interpretation
00:8E57   8   8   LDX $3B           ; Use +$3B instead of repeating initialization.
00:8E59   8   8   JMP ($8E5C,X)     ; Four local word destinations.
```

### 00:9043

Gate for the second paired setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9043   8   8   LDX $39           ; Use the byte offset at +$39.
00:9045   8   8   JMP ($9048,X)     ; Read the corresponding bank-zero word.
```

### 00:904E

Offset zero begins the second paired setup.

```asm
; Source    M   X   Instruction       Interpretation
00:904E   8   8   LDA #$02
00:9050   8   8   STA $39           ; Set +$39 to 2, avoiding the same path on the next dispatch.
00:9052   8   8   STZ $3C           ; Clear +$3C.
00:9054   8   8   LDA #$1E
00:9056   8   8   JSR $81BD         ; Schedule a delay.
00:9059   8   8   JSR $8619         ; Begin the transition.
00:905C   8   8   LDY #$02
00:905E   8   8   JSR $84EF         ; Command with Y=2, before the reset calls.
```

### 00:91F0

Separate choice gate.

```asm
; Source    M   X   Instruction       Interpretation
00:91F0   8   8   LDA $70
00:91F2   8   8   BEQ $00:91F5      ; Continue to the selection only on zero.
00:91F4   8   8   RTS               ; Nonzero returns without selecting.
```

### 00:91F5

Route selection after the gate.

```asm
; Source    M   X   Instruction       Interpretation
00:91F5   8   8   JSR $92E3
00:91F8   8   8   LDY #$02
00:91FA   8   8   JSR $84EF         ; Submit the Y=2 command.
00:91FD   8   8   LDA $3C           ; Here +$3C is an ordinal.
00:91FF   8   8   ASL A             ; Double it for a word offset.
00:9200   8   8   TAX
00:9201   8   8   JMP ($9204,X)     ; Choice 1 reaches $9216.
```

### 00:920A

Choice zero.

```asm
; Source    M   X   Instruction       Interpretation
00:920A   8   8   STZ $09D9         ; Explicit player status clears.
00:920D   8   8   STZ $09DA
00:9210   8   8   STZ $09DB
00:9213   8   8   JMP $9631         ; Enter above the regular dispatcher.
```

### 00:9639

Regular mode loop.

```asm
; Source    M   X   Instruction       Interpretation
00:9639   8   8   LDX $D0           ; Here +$D0 already contains a byte offset.
00:963B   8   8   JSR ($9643,X)     ; Call through the two-entry table.
00:963E   8   8   JSR $815F         ; Yield after mode work.
00:9641   8   8   BRA $00:9639      ; Repeat at the outer selector.
```

### 00:96D6

Gate fallthrough after the scheduled reset.

```asm
; Source    M   X   Instruction       Interpretation
00:96D6   8   8   STZ $1FAD         ; Clear stage selection.
00:96D9   8   8   STZ $1FD0
00:96DC   8   8   LDA #$02
00:96DE   8   8   STA $D1           ; Advance to secondary mode 2.
00:96E0   8   8   STZ $D2           ; Clear the local state bytes.
00:96E2   8   8   STZ $D3
00:96E4   8   8   STZ $D4
00:96E6   8   8   STZ $D5
00:96E8   8   8   STZ $1E59         ; Clear three additional status bytes.
00:96EB   8   8   STZ $1E5A
00:96EE   8   8   STZ $1E5B
00:96F1   8   8   RTS               ; Return to the regular loop.
```

### 00:96F2

Other branch of the transition gate.

```asm
; Source    M   X   Instruction       Interpretation
00:96F2   8   8   JMP $BC69         ; Both a nonzero entry marker and the later $1FD2 condition reach this jump.
```

### 00:923A

Choice two.

```asm
; Source    M   X   Instruction       Interpretation
00:923A   8   8   JSR $EA36         ; Separate helper.
00:923D   8   8   STZ $38           ; Reset the contiguous selectors +$38 through +$3C.
00:923F   8   8   STZ $39
00:9241   8   8   STZ $3A
00:9243   8   8   STZ $3B
00:9245   8   8   STZ $3C
00:9247   8   8   RTS
```

### 00:9631

Choice zero enters here.

```asm
; Source    M   X   Instruction       Interpretation
00:9631   8   8   STZ $D0           ; Clear all four mode bytes before outer dispatch.
00:9633   8   8   STZ $D1
00:9635   8   8   STZ $D2
00:9637   8   8   STZ $D3
```

### 00:C0B0

Pause dispatcher establishes a different direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD               ; Preserve the old direct page.
00:C0B2   8   8   SEP #$30
00:C0B4   8   8   PEA $1ED8         ; Use $1ED8 for the pause record.
00:C0B7   8   8   PLD
00:C0B8   8   8   LDX $01
00:C0BA   8   8   JSR ($C0C2,X)     ; Call the pause phase by byte offset.
00:C0BD   8   8   PLD               ; Restore D on return.
00:C0BE   8   8   PLP
```

### 08:A4D0

Finish the Giga window effect. Both JSRs use D=$09D8 and DBR=$06. File $0424D0..$0424DE is already in the $08:A1B6 Giga receipt. The five instructions after the JSL complete the local return contract.

```asm
; Source    M   X   Instruction       Interpretation
08:A4D0   8   8   JSL $08A52D       ; Restore the sparse $7F:CD40 backup including the two device writes before touching the descriptors.
08:A4D4   8   8   STZ $08D1         ; Deactivate channel 7 by clearing only the first descriptor header.
08:A4D7   8   8   STZ $08D8         ; Deactivate channel 6 at stride seven. The twelve configuration bytes survive.
08:A4DA   8   8   LDA #$10          ; Set A low to $10 and clear N. The hidden accumulator byte is unchanged.
08:A4DC   8   8   TRB $87           ; Clear bit 4 at $0A5F. Z reports whether that bit was already clear before TRB.
08:A4DE   8   8   RTS               ; RTS with M8/X8. C, V, X, Y, D and DBR survive. Neither caller consumes Z.
```

### 08:9E7D

An independent consumer of screen state after initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:9E7D   8   8   LDA #$02
08:9E7F   8   8   STA $03
08:9E81   8   8   LDA #$7E
08:9E83   8   8   STA $4E
08:9E85   8   8   LDA $00C1
08:9E88   8   8   STA $7FCD4B       ; The caller saves $C1 separately at $7F:CD4B.
08:9E8C   8   8   JSL $08A4DF       ; Save the remaining window controls before modifications.
08:9E90   8   8   PHB
08:9E91   8   8   LDA #$20
08:9E93   8   8   STA $00C8         ; Set $C8 to $20.
08:9E96   8   8   LDA #$33
08:9E98   8   8   LDX $1FAD
08:9E9B   8   8   CPX #$07
08:9E9D   8   8   BEQ $08:9EAA      ; Stage 7 retains $33.
08:9E9F   8   8   CPX #$08
08:9EA1   8   8   BEQ $08:9EAA      ; Stage 8 also retains $33.
08:9EA3   8   8   LDX $1EAA
08:9EA6   8   8   BEQ $08:9EAA      ; Otherwise a zero $1EAA retains $33 and a nonzero one selects $03.
08:9EA8   8   8   LDA #$03
08:9EAA   8   8   STA $00C5         ; Use this value in both selection bytes.
08:9EAD   8   8   STA $00C6
08:9EB0   8   8   LDA #$04
08:9EB2   8   8   TRB $00C1         ; Remove bit 2 from the current screen mask.
08:9EB5   8   8   LDA $00C1
08:9EB8   8   8   STA $1FA8         ; Use the new mask at $1FA8.
08:9EBB   8   8   STA $212E         ; Publish the same byte to $212E.
08:9EBE   8   8   STZ $00C2         ; Clear the sub screen shadow.
08:9EC1   8   8   LDA #$12
08:9EC3   8   8   STA $00C9         ; Set temporary color controls.
08:9EC6   8   8   LDA #$7F
08:9EC8   8   8   STA $00CA
08:9ECB   8   8   LDA #$08
08:9ECD   8   8   STA $00CB         ; Store 8 in each request byte.
08:9ED0   8   8   STA $00CC
08:9ED3   8   8   STA $00CD
08:9ED6   8   8   STA $8B
08:9ED8   8   8   JSL $08A59F       ; Continue the effect controller.
```

### 08:A4DF

Window backup helper.

```asm
; Source    M   X   Instruction       Interpretation
08:A4DF   8   8   LDA $00C8
08:A4E2   8   8   STA $7FCD40       ; Begin a sparse layout at $7F:CD40.
08:A4E6   8   8   LDA $00C5
08:A4E9   8   8   STA $7FCD41
08:A4ED   8   8   LDA $00C6
08:A4F0   8   8   STA $7FCD4A       ; $C6 goes to slot 10.
08:A4F4   8   8   LDA $00C2
08:A4F7   8   8   STA $7FCD49       ; $C2 goes to slot 9.
08:A4FB   8   8   LDA $1FA8
08:A4FE   8   8   STA $7FCD42       ; Global $1FA8 goes to slot 2.
08:A502   8   8   LDA $00C9
08:A505   8   8   STA $7FCD43       ; Slots 3 through 7 hold $C9 through $CD.
08:A509   8   8   LDA $00CA
08:A50C   8   8   STA $7FCD44
08:A510   8   8   LDA $00CB
08:A513   8   8   STA $7FCD45
08:A517   8   8   LDA $00CC
08:A51A   8   8   STA $7FCD46
08:A51E   8   8   LDA $00CD
08:A521   8   8   STA $7FCD47
08:A525   8   8   LDA $1FAB
08:A528   8   8   STA $7FCD48       ; Slot 8 saves $1FAB.
08:A52C   8   8   RTL
```

### 08:A52D

Companion restore helper.

```asm
; Source    M   X   Instruction       Interpretation
08:A52D   8   8   LDA $7FCD40
08:A531   8   8   STA $00C8         ; Restore $C8.
08:A534   8   8   LDA $7FCD41
08:A538   8   8   STA $00C5         ; Restore $C5 and $C6 from nonadjacent saved bytes.
08:A53B   8   8   LDA $7FCD4A
08:A53F   8   8   STA $00C6
08:A542   8   8   LDA $7FCD43
08:A546   8   8   STA $00C9         ; Restore the five color-control bytes.
08:A549   8   8   LDA $7FCD44
08:A54D   8   8   STA $00CA
08:A550   8   8   LDA $7FCD45
08:A554   8   8   STA $00CB
08:A557   8   8   LDA $7FCD46
08:A55B   8   8   STA $00CC
08:A55E   8   8   LDA $7FCD47
08:A562   8   8   STA $00CD
08:A565   8   8   LDA $7FCD4B
08:A569   8   8   STA $00C1         ; The primary mask comes from the copy made outside the backup helper.
08:A56C   8   8   LDA $7FCD49
08:A570   8   8   STA $00C2         ; Restore sub mask.
08:A573   8   8   LDA $7FCD42
08:A577   8   8   STA $1FA8         ; Restore main window shadow.
08:A57A   8   8   STA $212E         ; Write the device register too.
08:A57D   8   8   LDA $7FCD48
08:A581   8   8   STA $1FAB         ; Restore the object window logic shadow.
08:A584   8   8   STA $212B         ; Apply the corresponding register.
08:A587   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `docs/parity/x2-giga-crush-source.json`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
- `tools/parity/test_native_rechecks.py`

## Open questions

- Static review of local image SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Counts assume D=0 and DBR=$06, with the usual low-WRAM and device mirrors. Ordinary program-bank calls are shown in bank $00. The same local JSR word would retain program bank $80 under the high LoROM mirror. The $08 display service listings use ROM source addresses with the relocated execution addresses identified separately.
- Call sequences and direct store coverage are structural. Interrupt interleaving, each transition actually taken, and any visible result were not measured. A later update can supersede any default before publication.
- The player calls $08:A4D0 unconditionally at $08:A164 after normal expansion, but $08:A649 calls only with +$87 bit 4 set. X2GigaWindowControl.Step case 16 restores the saved fields and disables both descriptors when the expansion passes both edges. Player.CancelGigaCrush discards the window object. Test interruption both before and after the snapshot at $08:9E85. The native latch is set earlier at $08:9E4D, so a forced early interruption could restore older values. Reachability and the visible result are unconfirmed.
