# X1 — Transition display reset, direct-page aliases and deferred register writes

X1 USA 1.0 uses a short bank-$80 call to $891B at all eight sampled transition sites. It requires M8, sets mode $09, clears selected window and color controls, writes fixed black, enables main-screen mask $17 and disables the sub-screen. It clears six direct-page words without setting D. The extra $A09F call therefore clears $1EFC through $1F07 and $1F09 under D $1E48, while the $A082 exit uses D zero. Absolute writes still reach the global shadows. A returns $17 with N and Z clear. Carry, V, the accumulator high byte, index widths and values, D and DB survive. Brightness, work-area clearing and channel shutdown belong to other routines.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Global direct page | +$B3 | 1 | Brightness and forced-blank byte. Preserved by $891B and consumed separately at $8421. | `80:808A`, `80:897B`, `80:898C`, `80:89B8`, `80:8421`, `80:8423` |
| Caller D | +$B4 | 12 | Six little-endian words at offsets $B4 through $BE, horizontal then vertical for BG1, BG2 and BG3. D zero selects global shadows. The $A09F call uses $1EFC through $1F07. | `80:8928`, `80:892A`, `80:892C`, `80:892E`, `80:8930`, `80:8932`, `80:A048`, `80:A09F` |
| Low RAM | +$00C0 | 1 | Main-screen mask. $17 selects the first three backgrounds and objects. A stage setup path replaces this shadow with $10. | `80:8966`, `80:8969`, `80:844D`, `80:844F`, `80:95FA` |
| Low RAM | +$00C1 | 1 | Sub-screen mask. The final absolute clear always targets the low-RAM shadow. | `80:896C`, `80:896F`, `80:8452`, `80:8454` |
| Caller D | +$C1 | 1 | Earlier direct-page clear aliases $00C1 only with D zero. For D $1E48 the effective address is $1F09. | `80:8942`, `80:A048`, `80:A09F` |
| Low RAM | +$00C6 | 2 | Two zeroed selector shadows paired with hardware $2123 and $2124. | `80:8936`, `80:8939`, `80:893C`, `80:893F`, `80:CA31`, `80:CA37` |
| Low RAM | +$00C8 | 1 | Third selector survives this routine. The later restore path copies it into $2125. | `80:CA3D`, `80:CA40` |
| Low RAM | +$00C9 | 2 | Zeroed color controls reach $2130 and $2131 only in a separate publication pass. | `80:8950`, `80:8953`, `80:8264`, `80:8269` |
| Low RAM | +$00CB | 3 | Each fixed-color shadow receives $E0. Subsequent writes OR in $20, $40 and $80 respectively. All three still equal $E0 until changed. | `80:8958`, `80:895B`, `80:895E`, `80:8961`, `80:826E`, `80:8275`, `80:827C` |
| Low RAM | +$00CE | 2 | Main and sub window masks cleared in RAM and hardware. | `80:8944`, `80:8947`, `80:894A`, `80:894D`, `80:CA46`, `80:CA4C` |
| Low RAM | +$00D0 | 1 | Mode shadow set to $09 and reused by the restore path. Direct writes to $2105 can diverge. | `80:891D`, `80:8920`, `80:CA4F`, `80:CA52`, `80:95F5` |
| Global direct page | +$D2 | 3 | Campaign, phase and subphase offsets in that order. They reach different combinations of display, RAM and transfer resets. | `80:953F`, `80:9589`, `80:9976`, `80:9BA3`, `80:9C9C`, `80:9CA0` |
| Global direct page | +$D7 | 1 | Victory subphase countdown decremented from 60. The caller reloads it before the first reset. | `80:9BC0`, `80:9BC3`, `80:9BC5`, `80:9BCD` |
| Low RAM | +$1F80 | 1 | Spare count. Nonzero selects retry and a decrement. The game-over return sets it to two. | `80:9B54`, `80:9B59`, `80:9DAA` |
| Modal record $1E48 | +$01 | 1 | Even local offset. Zero selects the extra caller at $A099 and that routine advances it to two. | `80:A042`, `80:A049`, `80:A04B`, `80:A0A6` |
| Global direct page | +$30 | 112 | Seven task records with $10-byte stride. Their leading bytes hold state, interval, short target and saved stack word. The increase uses offset $40. | `80:80AB`, `80:80B5`, `80:80E6`, `80:8118`, `80:811B`, `80:813E`, `80:8143`, `80:89BF`, `80:80BB`, `80:80C0`, `80:80C4` |
| Low RAM | +$0BA1 | 1 | Display transfer table offset. Zero selects the ordinary path with scroll and color updates. | `80:9BD2`, `80:9D6D`, `80:83E5`, `80:83E8` |
| Low RAM | +$0B9D | 1 | One transfer gate. OR with $0BA0 can skip the scroll and color loads without skipping brightness or layer masks. | `80:83FC`, `80:83FF`, `80:8402`, `80:8421` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:94E5` | `3F 95` | `80` | `80:953F` | `80:94DB` | Mode offset two through the bank $80 word table at $94E3. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Campaign $00 first entry. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Campaign $02 stage setup. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Campaign $04 level control. |
| `80:954E` | `6A 9D` | `80` | `80:9D6A` | `80:9541` | Campaign $0A game-over transition. |
| `80:95A4` | `1B 99` | `80` | `80:991B` | `80:958B` | Setup offset $16 in the twelve-word table at $958E. |
| `80:9981` | `39 9B` | `80` | `80:9B39` | `80:9978` | Level offset $06 waits for death completion. |
| `80:9985` | `A3 9B` | `80` | `80:9BA3` | `80:9978` | Level offset $0A selects the post-victory path. |
| `80:9BA8` | `B2 9B` | `80` | `80:9BB2` | `80:9BA5` | Victory offset zero sets the delay. |
| `80:9BAA` | `C3 9B` | `80` | `80:9BC3` | `80:9BA5` | Victory offset two decrements it and runs the resets. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Offset zero selects the ordinary display transfer path. |
| `80:A08B` | `99 A0` | `80` | `80:A099` | `80:A04B` | First of seven modal words in bank $80, indexed by +$01 with D equal to $1E48. |
| `80:997D` | `30 9A` | `80` | `80:9A30` | `80:9978` | Level offset $02 schedules a separate brightness increase. |
| `80:9557` | `1B 89` | `80` | `80:891B` | `80:9556` | Reset display mode and selected shadows. |
| `80:955A` | `55 DB` | `80` | `80:DB55` | `80:9559` | Clear the player and work area independently. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | Disable transfer channels. |
| `80:9560` | `45 8A` | `80` | `80:8A45` | `80:955F` | Request the common follow-up. |
| `80:9577` | `D1 BC` | `80` | `80:BCD1` | `80:9576` | Tail-jump when the mode has already started or $1F9B is set. |
| `80:9929` | `90 8B` | `80` | `80:8B90` | `80:9928` | Stage-loading entry repeats the hardware mode write during reset. |
| `80:992E` | `90 8B` | `80` | `80:8B90` | `80:992D` | Return with M8. |
| `80:9931` | `1B 89` | `80` | `80:891B` | `80:9930` | Set $2105 again and synchronize $D0. |
| `80:9934` | `55 DB` | `80` | `80:DB55` | `80:9933` | Clear the separate work range. |
| `80:9937` | `CB 8B` | `80` | `80:8BCB` | `80:9936` | Disable channel enables. |
| `80:993A` | `45 8A` | `80` | `80:8A45` | `80:9939` | Run the common finalizer. |
| `80:993F` | `11 80 82` | encoded | `82:8011` | `80:993E` | Call the long service in bank $82 with Y equal to $12. |
| `80:9B65` | `95 89` | `80` | `80:8995` | `80:9B64` | Finish the separate brightness decrease. |
| `80:9B6A` | `90 8B` | `80` | `80:8B90` | `80:9B69` | Retry after decrementing the remaining-life counter. |
| `80:9B6F` | `90 8B` | `80` | `80:8B90` | `80:9B6E` | Finish preparatory work with byte A. |
| `80:9B72` | `1B 89` | `80` | `80:891B` | `80:9B71` | Select the common mode and reset the display controls. |
| `80:9B75` | `55 DB` | `80` | `80:DB55` | `80:9B74` | Clear the work area. |
| `80:9B78` | `CB 8B` | `80` | `80:8BCB` | `80:9B77` | Disable transfer channels. |
| `80:9B7B` | `45 8A` | `80` | `80:8A45` | `80:9B7A` | Tail-jump to the shared finalizer. |
| `80:9BD0` | `95 89` | `80` | `80:8995` | `80:9BCF` | Handle brightness separately. |
| `80:9BD8` | `90 8B` | `80` | `80:8B90` | `80:9BD7` | First of two display resets on a victory transition. |
| `80:9BDD` | `90 8B` | `80` | `80:8B90` | `80:9BDC` | First of two display resets on a victory transition. |
| `80:9BE0` | `1B 89` | `80` | `80:891B` | `80:9BDF` | First reset. |
| `80:9BE3` | `55 DB` | `80` | `80:DB55` | `80:9BE2` | Run the work-area clear. |
| `80:9BE6` | `CB 8B` | `80` | `80:8BCB` | `80:9BE5` | Disable transfers. |
| `80:9BE9` | `45 8A` | `80` | `80:8A45` | `80:9BE8` | Request common follow-up. |
| `80:9BF1` | `B0 AB` | `80` | `80:ABB0` | `80:9BF0` | Optional intervening work. |
| `80:9BF4` | `1B 89` | `80` | `80:891B` | `80:9BF3` | Unconditional reinitialization at the merge. |
| `80:9BF7` | `55 DB` | `80` | `80:DB55` | `80:9BF6` | Clear work RAM again. |
| `80:9BFA` | `CB 8B` | `80` | `80:8BCB` | `80:9BF9` | Disable transfers again. |
| `80:9BFD` | `45 8A` | `80` | `80:8A45` | `80:9BFC` | Repeat the common finalizer. |
| `80:9C07` | `D4 EF` | `80` | `80:EFD4` | `80:9C06` | Second victory reset precedes progression tests. |
| `80:9C0A` | `01 A0` | `80` | `80:A001` | `80:9C09` | The subsequent helper supplies the tested zero flag. |
| `80:9C32` | `90 8B` | `80` | `80:8B90` | `80:9C31` | Another victory branch can reach the service a third time. |
| `80:9C37` | `90 8B` | `80` | `80:8B90` | `80:9C36` | Another victory branch can reach the service a third time. |
| `80:9C3C` | `11 80 82` | encoded | `82:8011` | `80:9C3B` | Long call uses bank $82. |
| `80:9C42` | `01 B3` | `80` | `80:B301` | `80:9C41` | Finish preparation before reset. |
| `80:9C45` | `1B 89` | `80` | `80:891B` | `80:9C44` | Third call on this branch. |
| `80:9C48` | `55 DB` | `80` | `80:DB55` | `80:9C47` | Reset the work area. |
| `80:9C4B` | `CB 8B` | `80` | `80:8BCB` | `80:9C4A` | Disable channels. |
| `80:9C4E` | `45 8A` | `80` | `80:8A45` | `80:9C4D` | Call the common finalizer. |
| `80:9C51` | `00 81` | `80` | `80:8100` | `80:9C50` | Call $8100 directly once more. |
| `80:9D6B` | `95 89` | `80` | `80:8995` | `80:9D6A` | Finish the independent brightness change. |
| `80:9D79` | `1B 89` | `80` | `80:891B` | `80:9D78` | The service writes the same byte and also changes hardware. |
| `80:9D7C` | `CB 8B` | `80` | `80:8BCB` | `80:9D7B` | Disable transfers without the usual immediate $DB55 call. |
| `80:9D83` | `00 80 82` | encoded | `82:8000` | `80:9D82` | Enter a bank $82 service with X $10 and Y zero. |
| `80:9D89` | `11 80 82` | encoded | `82:8011` | `80:9D88` | Second long service. |
| `80:9D8D` | `00 81` | `80` | `80:8100` | `80:9D8C` | Synchronize. |
| `80:9D92` | `90 8B` | `80` | `80:8B90` | `80:9D91` | Reset a second time before leaving mode $0A. |
| `80:9D97` | `90 8B` | `80` | `80:8B90` | `80:9D96` | Complete the two preparatory calls. |
| `80:9D9A` | `1B 89` | `80` | `80:891B` | `80:9D99` | Call the service a second time. |
| `80:9D9D` | `55 DB` | `80` | `80:DB55` | `80:9D9C` | This pass does include the full work-area clear. |
| `80:9DA0` | `CB 8B` | `80` | `80:8BCB` | `80:9D9F` | Disable transfers. |
| `80:9DA3` | `45 8A` | `80` | `80:8A45` | `80:9DA2` | Use the common finalizer. |
| `80:9DA6` | `D4 EF` | `80` | `80:EFD4` | `80:9DA5` | Reset a second time before leaving mode $0A. |
| `80:9B3D` | `03 D2` | `80` | `80:D203` | `80:9B3C` | The death path waits until the player completion flag is set. |
| `80:9B40` | `4C DC` | `80` | `80:DC4C` | `80:9B3F` | The death path waits until the player completion flag is set. |
| `80:9B43` | `85 D5` | `80` | `80:D585` | `80:9B42` | The death path waits until the player completion flag is set. |
| `80:9B4D` | `73 88` | `80` | `80:8873` | `80:9B4C` | First transition command. |
| `80:9B52` | `8B 88` | `80` | `80:888B` | `80:9B51` | Second transition command. |
| `80:9BBC` | `73 88` | `80` | `80:8873` | `80:9BBB` | Issue the transition command. |
| `80:9C5C` | `01 B3` | `80` | `80:B301` | `80:9C5B` | Load that selection. |
| `80:9C64` | `00 81` | `80` | `80:8100` | `80:9C63` | The extra victory pass reloads stage-dependent settings. |
| `80:9C67` | `70 DB` | `80` | `80:DB70` | `80:9C66` | The extra victory pass reloads stage-dependent settings. |
| `80:9C6A` | `B4 9D` | `80` | `80:9DB4` | `80:9C69` | Enter stage setup. |
| `80:9C75` | `00 81` | `80` | `80:8100` | `80:9C74` | Yield to the scheduler. |
| `80:9943` | `00 81` | `80` | `80:8100` | `80:9942` | Wait once. |
| `80:9948` | `90 8B` | `80` | `80:8B90` | `80:9947` | The loader resumes setup after reset and uses the retained stage selector. |
| `80:994D` | `01 B3` | `80` | `80:B301` | `80:994C` | Load selector $20. |
| `80:9950` | `00 81` | `80` | `80:8100` | `80:994F` | The loader resumes setup after reset and uses the retained stage selector. |
| `80:995B` | `01 B3` | `80` | `80:B301` | `80:995A` | Use four plus twice the stage. |
| `80:996B` | `0F 9F` | `80` | `80:9F0F` | `80:996A` | Call the next setup helper. |
| `80:94DF` | `00 81` | `80` | `80:8100` | `80:94DE` | Wait after the selected handler. |
| `80:9C1B` | `8F 9C` | `80` | `80:9C8F` | `80:9C1A` | Four goes directly to the stage-zero route. |
| `80:9C90` | `3E A0` | `80` | `80:A03E` | `80:9C8F` | A separate exit returns to the stage setup that contains $9930. |
| `80:C570` | `9B C9` | `80` | `80:C99B` | `80:C56F` | Restore transfer state first. |
| `80:C573` | `31 CA` | `80` | `80:CA31` | `80:C572` | Reload the register selectors and saved layer settings. |
| `80:A04F` | `CA A1` | `80` | `80:A1CA` | `80:A04E` | Enter a modal controller with its own direct page. |
| `80:A052` | `58 A2` | `80` | `80:A258` | `80:A051` | Enter a modal controller with its own direct page. |
| `80:A055` | `CD A2` | `80` | `80:A2CD` | `80:A054` | Enter a modal controller with its own direct page. |
| `80:A058` | `71 A3` | `80` | `80:A371` | `80:A057` | Enter a modal controller with its own direct page. |
| `80:A05B` | `41 A4` | `80` | `80:A441` | `80:A05A` | Enter a modal controller with its own direct page. |
| `80:A062` | `85 D5` | `80` | `80:D585` | `80:A061` | Enter a modal controller with its own direct page. |
| `80:A06A` | `00 81` | `80` | `80:8100` | `80:A069` | Enter a modal controller with its own direct page. |
| `80:A09A` | `55 DB` | `80` | `80:DB55` | `80:A099` | Clear the work area, including the modal offsets targeted again at $A09F. |
| `80:A09D` | `CB 8B` | `80` | `80:8BCB` | `80:A09C` | Disable transfers without changing D. |
| `80:A0A0` | `1B 89` | `80` | `80:891B` | `80:A09F` | Here $B4 through $BF map to $1EFC through $1F07 and the direct $C1 store maps to $1F09. |
| `80:95E8` | `1B 89` | `80` | `80:891B` | `80:95E7` | Install the standard transition defaults. |
| `80:95EB` | `55 DB` | `80` | `80:DB55` | `80:95EA` | A caller can immediately replace part of the reset state. |
| `80:95EE` | `CB 8B` | `80` | `80:8BCB` | `80:95ED` | A caller can immediately replace part of the reset state. |
| `80:95F1` | `45 8A` | `80` | `80:8A45` | `80:95F0` | Complete the common chain. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | The low-bank stub explicitly selects $80:8168 before PHK and PLB. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Choose the display path. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Enter the transfer helper with byte A. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Call the following transfer service. |
| `00:8004` | `07 80 80` | encoded | `80:8007` | `00:8003` | Reset targets $00:8000. The long jump selects $80:8007. |
| `80:8083` | `3B 81` | `80` | `80:813B` | `80:8082` | The installer preserves the wide status here. |
| `80:8A46` | `4F 8A` | `80` | `80:8A4F` | `80:8A45` | Run a separate preparation routine. |
| `80:8A4D` | `00 81` | `80` | `80:8100` | `80:8A4C` | Tail-jump to the default wait entry. No display reset occurs there. |
| `80:8990` | `0C 81` | `80` | `80:810C` | `80:898F` | Schedule the wait with A from X. |
| `80:89B2` | `0C 81` | `80` | `80:810C` | `80:89B1` | Schedule the interval. |
| `80:89BB` | `00 81` | `80` | `80:8100` | `80:89BA` | Tail-call the one-interval scheduler entry. |
| `80:A06F` | `95 89` | `80` | `80:8995` | `80:A06E` | Run brightness decrease. |
| `80:A07A` | `55 DB` | `80` | `80:DB55` | `80:A079` | Clear the work area first. |
| `80:A07D` | `CB 8B` | `80` | `80:8BCB` | `80:A07C` | The modal exit invokes the same service after restoring D zero. |
| `80:A080` | `45 8A` | `80` | `80:8A45` | `80:A07F` | Request the shared finalization. |
| `80:A083` | `1B 89` | `80` | `80:891B` | `80:A082` | Now the scroll stores target global memory again. |
| `80:9A3C` | `85 D5` | `80` | `80:D585` | `80:9A3B` | A later level phase schedules brightness after preparation. |
| `80:9A4F` | `BD 89` | `80` | `80:89BD` | `80:9A4E` | Tail-jump to the brightness task installer. |
| `80:89C7` | `3B 81` | `80` | `80:813B` | `80:89C6` | Hand the assembled word to the scheduler in program bank $80. |
| `80:89CA` | `73 89` | `80` | `80:8973` | `80:89C9` | Use interval two and step one. |
| `80:89CD` | `F8 80` | `80` | `80:80F8` | `80:89CC` | End the task. |
| `80:C4E6` | `79 89` | `80` | `80:8979` | `80:C4E5` | Enter $8979 directly. |
| `80:C524` | `9B 89` | `80` | `80:899B` | `80:C523` | Skip the default loads before $899B. |
| `80:8086` | `EC 88` | `80` | `80:88EC` | `80:8085` | The immediately preceding initializer handles M16 at this call and returns M8. |
| `80:8095` | `99 80` | `80` | `80:8099` | `80:8094` | Enter the scheduler. |
| `80:80CA` | `99 80` | `80` | `80:8099` | `80:80C9` | Restart scheduling. |
| `80:80D8` | `99 80` | `80` | `80:8099` | `80:80D7` | The final task has a separate rule. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:891B

Reset display state. The caller must supply byte A. Ordinary campaign calls use D zero and DB $86.

```asm
; Source    M   X   Instruction       Interpretation
80:891B   8   8   LDA #$09          ; Load mode 1 with the BG3 priority bit set.
80:891D   8   8   STA $2105         ; Set BGMODE.
80:8920   8   8   STA $00D0         ; Mirror the mode in low RAM.
80:8923   8   8   STZ $2106         ; Clear MOSAIC directly.
80:8926   8   8   REP #$20          ; Widen only A for the consecutive zero words.
```

### 80:8928

Clear six direct-page words. Only D zero targets the ordinary scroll shadows.

```asm
; Source    M   X   Instruction       Interpretation
80:8928  16   8   STZ $B4           ; BG1 horizontal.
80:892A  16   8   STZ $B6           ; BG1 vertical.
80:892C  16   8   STZ $B8           ; BG2 horizontal.
80:892E  16   8   STZ $BA           ; BG2 vertical.
80:8930  16   8   STZ $BC           ; BG3 horizontal.
80:8932  16   8   STZ $BE           ; BG3 vertical.
80:8934  16   8   SEP #$20          ; Restore byte A before the register writes.
```

### 80:8936

Reset selected window and color controls.

```asm
; Source    M   X   Instruction       Interpretation
80:8936   8   8   STZ $2123         ; Clear the BG1 and BG2 window selector.
80:8939   8   8   STZ $00C6         ; Update the corresponding low-RAM byte.
80:893C   8   8   STZ $2124         ; Clear the BG3 and BG4 selector.
80:893F   8   8   STZ $00C7         ; Update its shadow. This entry skips $2125 and $00C8.
80:8942   8   8   STZ $C1           ; Clear D + $C1. This is $1F09 in the modal call.
80:8944   8   8   STZ $212E         ; Clear the main-screen window mask.
80:8947   8   8   STZ $00CE         ; Mirror the main-screen mask.
80:894A   8   8   STZ $212F         ; Clear the sub-screen window mask.
80:894D   8   8   STZ $00CF         ; Mirror the sub-screen mask.
80:8950   8   8   STZ $00C9         ; Clear the first software color control.
80:8953   8   8   STZ $00CA         ; Clear the second software color control.
80:8956   8   8   LDA #$E0          ; Select all three fixed-color components with intensity zero.
80:8958   8   8   STA $2132         ; Write COLDATA immediately.
80:895B   8   8   STA $00CB         ; Retain the full $E0 byte in the first color shadow.
```

### 80:895E

Finish the fixed-color reset and choose the main and sub screens.

```asm
; Source    M   X   Instruction       Interpretation
80:895E   8   8   STA $00CC         ; Store $E0 in the second color shadow.
80:8961   8   8   STA $00CD         ; Store the same byte in the third.
80:8964   8   8   LDA #$17          ; Final load leaves A equal to $17, N and Z clear.
80:8966   8   8   STA $212C         ; Enable BG1, BG2, BG3 and OBJ on the main screen.
80:8969   8   8   STA $00C0         ; Mirror the main-screen enable mask.
80:896C   8   8   STZ $212D         ; Disable all sub-screen layers.
80:896F   8   8   STZ $00C1         ; Clear absolute $00C1 regardless of D.
80:8972   8   8   RTS               ; Return in bank $80 with carry untouched.
```

### 80:953F

Choose the campaign controller by an even mode byte.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Offset in direct-page $D2.
80:9541   8   8   JMP ($9544,X)     ; Use program bank $80 for both the table at $9544 and the selected routine.
```

### 80:9550

First pass of campaign mode zero.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3
80:9552   8   8   BNE $80:9576      ; A nonzero substep bypasses this reset.
80:9554   8   8   INC $D3           ; Mark initialization before calling.
80:9556   8   8   JSR $891B         ; Reset display mode and selected shadows.
80:9559   8   8   JSR $DB55         ; Clear the player and work area independently.
80:955C   8   8   JSR $8BCB         ; Disable transfer channels.
80:955F   8   8   JSR $8A45         ; Request the common follow-up.
80:9562   8   8   LDA $1F9B
80:9565   8   8   BNE $80:9576      ; A nonzero $1F9B selects the alternate exit.
80:9567   8   8   STZ $1F7A         ; Reset the stage selector.
80:956A   8   8   STZ $1F99         ; Clear $1F99.
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2           ; Choose mode $02.
80:9571   8   8   STZ $D3           ; Reset substeps.
80:9573   8   8   STZ $D4
80:9575   8   8   RTS
```

### 80:9576

Separate campaign exit.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; Tail-jump when the mode has already started or $1F9B is set.
```

### 80:991B

Stage-loading entry repeats the hardware mode write during reset.

```asm
; Source    M   X   Instruction       Interpretation
80:991B   8   8   LDA #$09
80:991D   8   8   STA $2105         ; Set the mode directly before the service.
80:9920   8   8   LDA #$01
80:9922   8   8   STA $7EFFC6       ; Write the load marker.
80:9926   8   8   LDX #$00          ; Use byte indexes for two preparatory calls.
80:9928   8   8   JSR $8B90
80:992B   8   8   LDX #$01
80:992D   8   8   JSR $8B90         ; Return with M8.
80:9930   8   8   JSR $891B         ; Set $2105 again and synchronize $D0.
80:9933   8   8   JSR $DB55         ; Clear the separate work range.
80:9936   8   8   JSR $8BCB         ; Disable channel enables.
80:9939   8   8   JSR $8A45         ; Run the common finalizer.
80:993C   8   8   LDY #$12
80:993E   8   8   JSL $828011       ; Call the long service in bank $82 with Y equal to $12.
```

### 80:9B59

Retry after decrementing the remaining-life counter.

```asm
; Source    M   X   Instruction       Interpretation
80:9B59   8   8   DEC $1F80         ; Consume a life.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Select mode $04.
80:9B60   8   8   STZ $D3           ; Clear both substeps.
80:9B62   8   8   STZ $D4
80:9B64   8   8   JSR $8995         ; Finish the separate brightness decrease.
80:9B67   8   8   LDX #$00
80:9B69   8   8   JSR $8B90
80:9B6C   8   8   LDX #$01
80:9B6E   8   8   JSR $8B90         ; Finish preparatory work with byte A.
80:9B71   8   8   JSR $891B         ; Select the common mode and reset the display controls.
80:9B74   8   8   JSR $DB55         ; Clear the work area.
80:9B77   8   8   JSR $8BCB         ; Disable transfer channels.
80:9B7A   8   8   JMP $8A45         ; Tail-jump to the shared finalizer.
```

### 80:9BC7

First of two display resets on a victory transition.

```asm
; Source    M   X   Instruction       Interpretation
80:9BC7   8   8   LDA #$04
80:9BC9   8   8   STA $D4           ; Enter substep $04.
80:9BCB   8   8   LDA #$3C
80:9BCD   8   8   STA $D7           ; Seed $D7 with 60.
80:9BCF   8   8   JSR $8995         ; Handle brightness separately.
80:9BD2   8   8   STZ $0BA1
80:9BD5   8   8   LDX #$00
80:9BD7   8   8   JSR $8B90
80:9BDA   8   8   LDX #$01
80:9BDC   8   8   JSR $8B90
80:9BDF   8   8   JSR $891B         ; First reset.
80:9BE2   8   8   JSR $DB55         ; Run the work-area clear.
80:9BE5   8   8   JSR $8BCB         ; Disable transfers.
80:9BE8   8   8   JSR $8A45         ; Request common follow-up.
80:9BEB   8   8   LDA $1FA0
80:9BEE   8   8   BNE $80:9BF3      ; A nonzero flag skips the intervening call but still takes the second reset.
80:9BF0   8   8   JSR $ABB0         ; Optional intervening work.
```

### 80:9BF3

Second victory reset precedes progression tests.

```asm
; Source    M   X   Instruction       Interpretation
80:9BF3   8   8   JSR $891B         ; Unconditional reinitialization at the merge.
80:9BF6   8   8   JSR $DB55         ; Clear work RAM again.
80:9BF9   8   8   JSR $8BCB         ; Disable transfers again.
80:9BFC   8   8   JSR $8A45         ; Repeat the common finalizer.
80:9BFF   8   8   LDA $1F7B
80:9C02   8   8   CMP #$04
80:9C04   8   8   BEQ $80:9C09      ; Progress value four skips $EFD4.
80:9C06   8   8   JSR $EFD4
80:9C09   8   8   JSR $A001         ; The subsequent helper supplies the tested zero flag.
80:9C0C   8   8   BEQ $80:9C13      ; A zero result continues to progression checks.
80:9C0E   8   8   STZ $D2           ; Otherwise reset the campaign and substep.
80:9C10   8   8   STZ $D3
80:9C12   8   8   RTS
```

### 80:9C1D

Another victory branch can reach the service a third time.

```asm
; Source    M   X   Instruction       Interpretation
80:9C1D   8   8   BIT $1F7C
80:9C20   8   8   BVS $80:9C0E      ; A set bit 6 returns via the mode reset.
80:9C22   8   8   LDA #$09
80:9C24   8   8   STA $1F7A         ; Select stage $09.
80:9C27   8   8   LDA #$40
80:9C29   8   8   TSB $1F7C         ; Set the same progression flag.
80:9C2C   8   8   STZ $1F08
80:9C2F   8   8   LDX #$00
80:9C31   8   8   JSR $8B90
80:9C34   8   8   LDX #$01
80:9C36   8   8   JSR $8B90
80:9C39   8   8   LDY #$12
80:9C3B   8   8   JSL $828011       ; Long call uses bank $82.
80:9C3F   8   8   LDY #$20
80:9C41   8   8   JSR $B301         ; Finish preparation before reset.
80:9C44   8   8   JSR $891B         ; Third call on this branch.
80:9C47   8   8   JSR $DB55         ; Reset the work area.
80:9C4A   8   8   JSR $8BCB         ; Disable channels.
80:9C4D   8   8   JSR $8A45         ; Call the common finalizer.
80:9C50   8   8   JSR $8100         ; Call $8100 directly once more.
```

### 80:9D6A

Campaign mode $0A begins with a shorter reset sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:9D6A   8   8   JSR $8995         ; Finish the independent brightness change.
80:9D6D   8   8   STZ $0BA1
80:9D70   8   8   STZ $1F82         ; Clear $1F82.
80:9D73   8   8   LDA #$17
80:9D75   8   8   STA $00C0         ; Preseed $00C0 with $17.
80:9D78   8   8   JSR $891B         ; The service writes the same byte and also changes hardware.
80:9D7B   8   8   JSR $8BCB         ; Disable transfers without the usual immediate $DB55 call.
80:9D7E   8   8   LDX #$10
80:9D80   8   8   LDY #$00
80:9D82   8   8   JSL $828000       ; Enter a bank $82 service with X $10 and Y zero.
80:9D86   8   8   LDY #$12
80:9D88   8   8   JSL $828011       ; Second long service.
80:9D8C   8   8   JSR $8100         ; Synchronize.
```

### 80:9D8F

Reset a second time before leaving mode $0A.

```asm
; Source    M   X   Instruction       Interpretation
80:9D8F   8   8   LDX #$00
80:9D91   8   8   JSR $8B90
80:9D94   8   8   LDX #$01
80:9D96   8   8   JSR $8B90         ; Complete the two preparatory calls.
80:9D99   8   8   JSR $891B         ; Call the service a second time.
80:9D9C   8   8   JSR $DB55         ; This pass does include the full work-area clear.
80:9D9F   8   8   JSR $8BCB         ; Disable transfers.
80:9DA2   8   8   JSR $8A45         ; Use the common finalizer.
80:9DA5   8   8   JSR $EFD4
80:9DA8   8   8   LDA #$02
80:9DAA   8   8   STA $1F80         ; Set the remaining-life counter to two.
80:9DAD   8   8   STZ $D2           ; Clear mode and both substeps.
80:9DAF   8   8   STZ $D3
80:9DB1   8   8   STZ $D4
80:9DB3   8   8   RTS
```

### 80:9B39

The death path waits until the player completion flag is set.

```asm
; Source    M   X   Instruction       Interpretation
80:9B39   8   8   INC $0B9C
80:9B3C   8   8   JSR $D203
80:9B3F   8   8   JSR $DC4C
80:9B42   8   8   JSR $D585
80:9B45   8   8   LDA $1F0B         ; Read $1F0B.
80:9B48   8   8   BEQ $80:9B85      ; A zero exits without the reset or a stock decrement.
80:9B4A   8   8   LDY #$04
80:9B4C   8   8   JSR $8873         ; First transition command.
80:9B4F   8   8   LDA #$F1
80:9B51   8   8   JSR $888B         ; Second transition command.
```

### 80:9BB2

Prepare the victory countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:9BB2   8   8   STZ $1F82         ; Clear the checkpoint.
80:9BB5   8   8   LDA #$02
80:9BB7   8   8   STA $D4           ; Select subphase $02.
80:9BB9   8   8   LDY #$02
80:9BBB   8   8   JSR $8873         ; Issue the transition command.
80:9BBE   8   8   LDA #$3C
80:9BC0   8   8   STA $D7           ; Store 60 before the first decrement.
80:9BC2   8   8   RTS               ; Return, also used by nonterminal decrements.
```

### 80:9C53

The extra victory pass reloads stage-dependent settings.

```asm
; Source    M   X   Instruction       Interpretation
80:9C53   8   8   LDA $1F7A         ; Use the stage selector.
80:9C56   8   8   ASL A
80:9C57   8   8   CLC
80:9C58   8   8   ADC #$04          ; Transform the doubled stage ID by adding four.
80:9C5A   8   8   TAY
80:9C5B   8   8   JSR $B301         ; Load that selection.
80:9C5E   8   8   LDA #$03
80:9C60   8   8   STA $1F81         ; Force the route option to three.
80:9C63   8   8   JSR $8100
80:9C66   8   8   JSR $DB70
80:9C69   8   8   JSR $9DB4         ; Enter stage setup.
80:9C6C   8   8   LDA #$04
80:9C6E   8   8   STA $1F12         ; Write mode four to the first control.
80:9C71   8   8   STA $1F11         ; Write the same to the second.
80:9C74   8   8   JSR $8100         ; Yield to the scheduler.
```

### 80:9C77

Finish the stage-nine setup.

```asm
; Source    M   X   Instruction       Interpretation
80:9C77   8   8   REP #$20
80:9C79  16   8   LDA $1E50
80:9C7C  16   8   STA $D7           ; Remember the original camera Y word.
80:9C7E  16   8   SEC
80:9C7F  16   8   SBC #$0100
80:9C82  16   8   STA $1E50         ; Move camera Y up 256.
80:9C85  16   8   SEC
80:9C86  16   8   SBC #$0020
80:9C89  16   8   STA $1E6C         ; Set the other vertical coordinate a further 32 units above.
80:9C8C  16   8   SEP #$20
80:9C8E   8   8   RTS
```

### 80:9942

The loader resumes setup after reset and uses the retained stage selector.

```asm
; Source    M   X   Instruction       Interpretation
80:9942   8   8   JSR $8100         ; Wait once.
80:9945   8   8   LDX #$01
80:9947   8   8   JSR $8B90
80:994A   8   8   LDY #$20
80:994C   8   8   JSR $B301         ; Load selector $20.
80:994F   8   8   JSR $8100
80:9952   8   8   LDA $1F7A         ; Read the persistent stage ID.
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04
80:9959   8   8   TAY
80:995A   8   8   JSR $B301         ; Use four plus twice the stage.
80:995D   8   8   STZ $1F81         ; Reset the route mode.
80:9960   8   8   LDA $1F7F
80:9963   8   8   BEQ $80:996A      ; Branch around the override when $1F7F is clear.
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81         ; Override with three.
80:996A   8   8   JSR $9F0F         ; Call the next setup helper.
80:996D   8   8   LDA #$04
80:996F   8   8   STA $D2           ; Enter campaign mode $04.
80:9971   8   8   STZ $D3           ; Clear both substeps.
80:9973   8   8   STZ $D4
80:9975   8   8   RTS
```

### 80:94D9

Select a campaign entry through the task-local state offset.

```asm
; Source    M   X   Instruction       Interpretation
80:94D9   8   8   LDX $D1           ; Fetch $D1 in byte mode.
80:94DB   8   8   JSR ($94E3,X)     ; The word at $94E5 selects $953F and leaves a short return frame.
80:94DE   8   8   JSR $8100         ; Wait after the selected handler.
80:94E1   8   8   BRA $80:94D9      ; Repeat.
```

### 80:9579

Campaign mode $02 selects a setup substep.

```asm
; Source    M   X   Instruction       Interpretation
80:9579   8   8   REP #$20          ; Widen A for saved camera words.
80:957B  16   8   LDA $1E50
80:957E  16   8   STA $1E6C
80:9581  16   8   LDA $1E90
80:9584  16   8   STA $1EAC
80:9587  16   8   SEP #$20          ; Restore M8.
80:9589   8   8   LDX $D3           ; Read the byte offset.
80:958B   8   8   JMP ($958E,X)     ; Offset $16 selects $991B.
```

### 80:9976

Mode $04 handles preload, gameplay and exit.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3           ; Read $D3.
80:9978   8   8   JMP ($997B,X)     ; Offsets $06 and $0A select the death and victory subtrees.
```

### 80:9B54

Separate the retry and game-over paths before any decrement.

```asm
; Source    M   X   Instruction       Interpretation
80:9B54   8   8   LDA $1F80         ; Read spare lives.
80:9B57   8   8   BEQ $80:9B7D      ; A count of zero bypasses the immediate display reset.
```

### 80:9B7D

Select mode $0A for a separate transition.

```asm
; Source    M   X   Instruction       Interpretation
80:9B7D   8   8   LDA #$0A
80:9B7F   8   8   STA $D2           ; The next campaign pass enters $9D6A.
80:9B81   8   8   STZ $D3           ; Clear both substeps.
80:9B83   8   8   STZ $D4
80:9B85   8   8   RTS
```

### 80:9BA3

Select the post-victory countdown.

```asm
; Source    M   X   Instruction       Interpretation
80:9BA3   8   8   LDX $D4           ; Read the even substep from $D4.
80:9BA5   8   8   JMP ($9BA8,X)     ; Offset two selects the countdown that reaches both resets.
```

### 80:9BC3

The countdown gates the transition.

```asm
; Source    M   X   Instruction       Interpretation
80:9BC3   8   8   DEC $D7           ; Decrement the byte in $D7.
80:9BC5   8   8   BNE $80:9BC2      ; Return through $9BC2 until zero.
```

### 80:9C13

Select between stage-zero setup and another progression branch.

```asm
; Source    M   X   Instruction       Interpretation
80:9C13   8   8   LDA $1F7B
80:9C16   8   8   CMP #$04
80:9C18   8   8   BNE $80:9C1D      ; Values other than four reach the additional bit test.
80:9C1A   8   8   JMP $9C8F         ; Four goes directly to the stage-zero route.
```

### 80:9C8F

A separate exit returns to the stage setup that contains $9930.

```asm
; Source    M   X   Instruction       Interpretation
80:9C8F   8   8   JSR $A03E
80:9C92   8   8   LDA #$01
80:9C94   8   8   STA $1F7F         ; Set the special mode flag.
80:9C97   8   8   STZ $1F7A         ; Choose stage zero.
80:9C9A   8   8   LDA #$02
80:9C9C   8   8   STA $D2           ; Set $D2 to $02.
80:9C9E   8   8   LDA #$16
80:9CA0   8   8   STA $D3           ; Set $D3 to $16.
80:9CA2   8   8   RTS
```

### 80:C56F

An independent restore caller illustrates why the shadows matter.

```asm
; Source    M   X   Instruction       Interpretation
80:C56F   8   8   JSR $C99B         ; Restore transfer state first.
80:C572   8   8   JSR $CA31         ; Reload the register selectors and saved layer settings.
```

### 80:CA31

Restore hardware selectors and replace software controls from saved fields.

```asm
; Source    M   X   Instruction       Interpretation
80:CA31   8   8   LDA $00C6         ; Load the shadow initialized at $8939.
80:CA34   8   8   STA $2123         ; Apply the first window selector.
80:CA37   8   8   LDA $00C7
80:CA3A   8   8   STA $2124         ; Apply the second selector.
80:CA3D   8   8   LDA $00C8
80:CA40   8   8   STA $2125         ; Apply the third selector, whose shadow $C8 was untouched by $891B.
80:CA43   8   8   LDA $00CE
80:CA46   8   8   STA $212E         ; Restore main-screen window masking.
80:CA49   8   8   LDA $00CF
80:CA4C   8   8   STA $212F         ; Restore sub-screen window masking.
80:CA4F   8   8   LDA $00D0
80:CA52   8   8   STA $2105         ; Apply the mode from $D0.
80:CA55   8   8   LDA $0C
80:CA57   8   8   STA $00C0         ; Restore $C0 from the saved byte.
80:CA5A   8   8   LDA $0D
80:CA5C   8   8   STA $00C1         ; Restore $C1.
80:CA5F   8   8   LDA $14
80:CA61   8   8   STA $00C9         ; Start restoring the five color controls.
80:CA64   8   8   LDA $15
80:CA66   8   8   STA $00CA
80:CA69   8   8   LDA $16
80:CA6B   8   8   STA $00CB
80:CA6E   8   8   LDA $17
80:CA70   8   8   STA $00CC
80:CA73   8   8   LDA $18
80:CA75   8   8   STA $00CD         ; Finish with $CD.
80:CA78   8   8   LDA $19
80:CA7A   8   8   STA $0BA1         ; Restore the transfer path selector.
```

### 80:A001

Reconstruct the stage-clear mask before testing the special exit.

```asm
; Source    M   X   Instruction       Interpretation
80:A001   8   8   STZ $00           ; Clear the mask.
80:A003   8   8   LDX #$0E          ; Start at offset $0E.
80:A005   8   8   ASL $00           ; Make room for one flag.
80:A007   8   8   BIT $1F88,X
80:A00A   8   8   BVC $80:A010      ; Skip the low bit if the stage lacks bit 6.
80:A00C   8   8   LDA #$01
80:A00E   8   8   TSB $00           ; Insert that bit when set.
80:A010   8   8   DEX
80:A011   8   8   DEX
80:A012   8   8   BPL $80:A005      ; Scan all eight two-byte records.
80:A014   8   8   LDA $00
80:A016   8   8   CMP #$FF          ; Only $FF returns Z set.
80:A018   8   8   RTS
```

### 80:A03E

Enter a modal controller with its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:A03E   8   8   PHP               ; Preserve caller status and D.
80:A03F   8   8   PHD
80:A040   8   8   SEP #$30          ; Force byte widths.
80:A042   8   8   STZ $1E49         ; Seed the modal selector with zero.
80:A045   8   8   PEA $1E48         ; Push $1E48.
80:A048   8   8   PLD               ; Install the modal record as D.
80:A049   8   8   LDX $01
80:A04B   8   8   JSR ($A08B,X)     ; The first program-bank word selects $A099.
80:A04E   8   8   JSR $A1CA
80:A051   8   8   JSR $A258
80:A054   8   8   JSR $A2CD
80:A057   8   8   JSR $A371
80:A05A   8   8   JSR $A441
80:A05D   8   8   PEA $0000         ; Push zero for the global phase.
80:A060   8   8   PLD               ; Restore D zero before the outer work.
80:A061   8   8   JSR $D585
80:A064   8   8   LDA $1E48
80:A067   8   8   BEQ $80:A06E      ; Exit if $1E48 is zero.
80:A069   8   8   JSR $8100
80:A06C   8   8   BRA $80:A045      ; Otherwise reinstall the modal direct page.
```

### 80:A099

An additional confirmed caller uses D equal to $1E48.

```asm
; Source    M   X   Instruction       Interpretation
80:A099   8   8   JSR $DB55         ; Clear the work area, including the modal offsets targeted again at $A09F.
80:A09C   8   8   JSR $8BCB         ; Disable transfers without changing D.
80:A09F   8   8   JSR $891B         ; Here $B4 through $BF map to $1EFC through $1F07 and the direct $C1 store maps to $1F09.
80:A0A2   8   8   INC $00           ; Mark the modal record active.
80:A0A4   8   8   LDA #$02
80:A0A6   8   8   STA $01           ; Select the next local offset.
80:A0A8   8   8   LDA #$04
80:A0AA   8   8   STA $1F12
80:A0AD   8   8   STA $1F11
80:A0B0   8   8   PHD               ; Save D.
80:A0B1   8   8   PEA $0000
80:A0B4   8   8   PLD               ; Only now install D zero for further calls.
```

### 80:95E7

A caller can immediately replace part of the reset state.

```asm
; Source    M   X   Instruction       Interpretation
80:95E7   8   8   JSR $891B         ; Install the standard transition defaults.
80:95EA   8   8   JSR $DB55
80:95ED   8   8   JSR $8BCB
80:95F0   8   8   JSR $8A45         ; Complete the common chain.
80:95F3   8   8   LDA #$01
80:95F5   8   8   STA $2105         ; Override $2105 with $01. These instructions leave its shadow unchanged.
80:95F8   8   8   LDA #$10
80:95FA   8   8   STA $C0           ; Set the main-screen shadow to $10. This does not directly write $212C here.
80:95FC   8   8   LDA #$04
80:95FE   8   8   STA $1F12
80:9601   8   8   STA $1F11         ; Set the second mode byte.
```

### 00:FFA4

The native NMI vector $00:FFEA holds $FFA4.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The low-bank stub explicitly selects $80:8168 before PHK and PLB.
```

### 80:8168

The interrupt path uses its own bank and direct page for publishing controls.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Force wide A and indexes regardless of interrupted widths. The listing shows one possible incoming status.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD               ; Preserve the interrupted direct page.
80:816E  16  16   PHB               ; Save DB.
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Set D to zero.
80:8173  16  16   PHK               ; Push the current program bank.
80:8174  16  16   PLB               ; Install that bank as DB.
80:8175  16  16   SEP #$30          ; Restore byte widths for hardware access.
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E
80:817D   8   8   LDA $4210         ; Read the NMI flag.
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100         ; Force blank during the transfer pass.
80:8185   8   8   JSR $83D9         ; Choose the display path.
```

### 80:83D9

Select the transfer path before reading the software controls.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Default offset four.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; Nonzero $0BA5 keeps that offset.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200
80:83E5   8   8   LDX $0BA1         ; Otherwise read the selector cleared by several transition callers.
80:83E8   8   8   JMP ($83EB,X)     ; Use the bank $80 table, whose first word leads to $83F1.
```

### 80:83F1

The normal transfer path can skip scroll and color publication.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Reset the interrupt step.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207
80:83F9   8   8   STA $4209
80:83FC   8   8   LDA $0B9D         ; Read the two gating bytes.
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; Any nonzero bit skips the bulk transfer, still reaching brightness and masks.
80:8404   8   8   JSR $81E3         ; Enter the transfer helper with byte A.
80:8407   8   8   JSR $82C8         ; Call the following transfer service.
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Publish channel enables.
80:840F   8   8   BEQ $80:8421      ; Zero skips the block move.
```

### 80:841F

Apply brightness before the layer masks.

```asm
; Source    M   X   Instruction       Interpretation
80:841F   8   8   SEP #$30          ; Restore byte widths after the optional move.
80:8421   8   8   LDA $B3           ; Read $B3, untouched by $891B.
80:8423   8   8   STA $2100         ; Set INIDISP.
80:8426   8   8   BRA $80:844D      ; Join the main and sub-screen writes.
```

### 80:81E3

Set X16 while retaining M8 for the scroll and color consumer.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; Widen the indexes for transfer lengths.
```

### 80:8207

The optional transfer branch rejoins at the first scroll write.

```asm
; Source    M   X   Instruction       Interpretation
80:8207   8  16   LDA $A1           ; Read a pending flag.
80:8209   8  16   BEQ $80:8226      ; A clear flag skips directly to $8226.
```

### 80:8224

Finish the optional transfer.

```asm
; Source    M   X   Instruction       Interpretation
80:8224   8  16   STZ $A1           ; Clear the request and fall through to scroll publication.
```

### 00:8003

Follow the reset-vector mirror into the runtime program bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   JML $808007       ; Reset targets $00:8000. The long jump selects $80:8007.
```

### 80:807D

Set up the initial task before the adjacent initializer.

```asm
; Source    M   X   Instruction       Interpretation
80:807D  16   8   LDX #$00          ; Select task zero.
80:807F  16   8   LDA #$852C        ; Supply the task address in word A.
80:8082  16   8   JSR $813B         ; The installer preserves the wide status here.
```

### 80:8226

Consume each scroll word as low byte then high byte at one hardware address.

```asm
; Source    M   X   Instruction       Interpretation
80:8226   8  16   LDA $B4
80:8228   8  16   STA $210D         ; First half of BG1 horizontal.
80:822B   8  16   LDA $B5
80:822D   8  16   STA $210D         ; Second half uses the same register.
80:8230   8  16   LDA $B6
80:8232   8  16   STA $210E         ; BG1 vertical.
80:8235   8  16   LDA $B7
80:8237   8  16   STA $210E
80:823A   8  16   LDA $B8
80:823C   8  16   STA $210F         ; BG2 horizontal.
80:823F   8  16   LDA $B9
80:8241   8  16   STA $210F
80:8244   8  16   LDA $BA
80:8246   8  16   STA $2110         ; BG2 vertical.
80:8249   8  16   LDA $BB
80:824B   8  16   STA $2110
80:824E   8  16   LDA $BC
80:8250   8  16   STA $2111         ; BG3 horizontal.
80:8253   8  16   LDA $BD
80:8255   8  16   STA $2111
80:8258   8  16   LDA $BE
80:825A   8  16   STA $2112         ; BG3 vertical.
80:825D   8  16   LDA $BF
80:825F   8  16   STA $2112         ; Final high byte from $BF.
```

### 80:8262

Apply the two color controls and publish three tagged component values.

```asm
; Source    M   X   Instruction       Interpretation
80:8262   8  16   LDA $C9
80:8264   8  16   STA $2130         ; Write the $C9 shadow to CGWSEL.
80:8267   8  16   LDA $CA
80:8269   8  16   STA $2131         ; Write $CA to CGADSUB.
80:826C   8  16   LDA $CB
80:826E   8  16   ORA #$20          ; OR in the red selector.
80:8270   8  16   STA $2132         ; Publish the first component.
80:8273   8  16   LDA $CC
80:8275   8  16   ORA #$40          ; OR in the green selector.
80:8277   8  16   STA $2132         ; Publish the second component.
80:827A   8  16   LDA $CD
80:827C   8  16   ORA #$80          ; OR in the blue selector.
80:827E   8  16   STA $2132         ; Publish the third component. A shadow of $E0 stays $E0 after each OR.
80:8281   8  16   SEP #$30          ; Reset both widths.
```

### 80:844D

Publish the ordinary main-screen and sub-screen enables.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0           ; Use direct-page $C0.
80:844F   8   8   STA $212C         ; Apply the main-screen mask.
80:8452   8   8   LDA $C1           ; Use $C1.
80:8454   8   8   STA $212D         ; Apply the sub-screen mask.
80:8457   8   8   RTS               ; Return.
```

### 80:8BCB

A separate helper disables transfer channels.

```asm
; Source    M   X   Instruction       Interpretation
80:8BCB   8   8   STZ $0AA1         ; Clear the first descriptor enable.
80:8BCE   8   8   STZ $0AA8         ; Each successive enable is seven bytes later.
80:8BD1   8   8   STZ $0AAF
80:8BD4   8   8   STZ $0AB6
80:8BD7   8   8   STZ $0ABD
80:8BDA   8   8   STZ $0AC4
80:8BDD   8   8   STZ $0ACB         ; Clear the seventh enable.
80:8BE0   8   8   STZ $420C         ; Disable HDMA.
80:8BE3   8   8   RTS               ; No writes to the other descriptor bytes here.
```

### 80:DB55

A separate shared helper clears a work-RAM range.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB               ; Save DB.
80:DB56   8   8   PHP
80:DB57   8   8   SEP #$30          ; Normalize both widths.
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB               ; Install DB zero.
80:DB5D   8   8   REP #$30          ; Widen both registers.
80:DB5F  16  16   LDX #$0BA8        ; Start at $0BA8.
80:DB62  16  16   LDY #$09D1        ; Clear $09D1 words.
80:DB65  16  16   STZ $0000,X       ; Write a zero word.
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65      ; Repeat up to and including $1F49.
80:DB6D  16  16   PLP               ; Restore the incoming widths.
```

### 80:8A45

The common post-reset path queues work and waits.

```asm
; Source    M   X   Instruction       Interpretation
80:8A45   8   8   JSR $8A4F         ; Run a separate preparation routine.
80:8A48   8   8   LDA #$07
80:8A4A   8   8   TSB $A2           ; Set low three request bits in $A2.
80:8A4C   8   8   JMP $8100         ; Tail-jump to the default wait entry. No display reset occurs there.
```

### 80:801B

Establish the ordinary high-ROM data bank at startup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pull that value into DB.
```

### 80:88EC

Separate startup initializer sharing the scroll clear and mode write.

```asm
; Source    M   X   Instruction       Interpretation
80:88EC  16   8   REP #$20          ; Startup enters with M16. The opening REP also permits an M8 caller.
80:88EE  16   8   STZ $B4           ; Start the same six-word scroll clear.
80:88F0  16   8   STZ $B6
80:88F2  16   8   STZ $B8
80:88F4  16   8   STZ $BA
80:88F6  16   8   STZ $BC
80:88F8  16   8   STZ $BE           ; Last scroll word.
80:88FA  16   8   SEP #$30          ; This version forces both register classes to byte width.
80:88FC   8   8   LDA #$09
80:88FE   8   8   STA $2105         ; Write mode $09 without mirroring $D0 here.
80:8901   8   8   LDA #$51
80:8903   8   8   STA $2107         ; Set BG1 screen configuration.
80:8906   8   8   LDA #$59
80:8908   8   8   STA $2108         ; Set BG2 screen configuration.
80:890B   8   8   LDA #$0A
80:890D   8   8   STA $2109         ; Set BG3 screen configuration.
80:8910   8   8   LDA #$11
80:8912   8   8   STA $210B         ; Set the first base register.
80:8915   8   8   LDA #$00
80:8917   8   8   STA $210C         ; Set the other base register.
80:891A   8   8   RTS               ; Return with byte A equal to zero. No fallthrough to $891B.
```

### 80:8973

The next routine changes brightness by scheduling repeated waits.

```asm
; Source    M   X   Instruction       Interpretation
80:8973   8   8   SEP #$10          ; Use byte indexes.
80:8975   8   8   LDX #$02          ; Default wait parameter two.
80:8977   8   8   LDY #$01          ; Default step one.
80:8979   8   8   SEP #$30          ; A caller may enter here with its own parameters.
80:897B   8   8   LDA $B3
80:897D   8   8   CMP #$0F
80:897F   8   8   BEQ $80:8994      ; Return when $B3 is exactly 15.
80:8981   8   8   TYA
80:8982   8   8   ADC $B3           ; Add the step with carry from CMP. This includes one on the forced-blank path.
80:8984   8   8   AND #$7F          ; Strip the blank bit.
80:8986   8   8   CMP #$0F
80:8988   8   8   BCC $80:898C      ; Saturate at 15.
80:898A   8   8   LDA #$0F
80:898C   8   8   STA $B3           ; Store the new brightness.
80:898E   8   8   TXA
80:898F   8   8   JSR $810C         ; Schedule the wait with A from X.
80:8992   8   8   BRA $80:8979      ; Repeat until the comparison succeeds.
```

### 80:8994

Return when the increase is complete.

```asm
; Source    M   X   Instruction       Interpretation
80:8994   8   8   RTS               ; No call to the transition reset.
```

### 80:8995

A distinct brightness-decrease helper precedes several transition calls.

```asm
; Source    M   X   Instruction       Interpretation
80:8995   8   8   SEP #$10
80:8997   8   8   LDX #$02          ; Use interval two.
80:8999   8   8   LDY #$01          ; Use decrement one.
80:899B   8   8   SEP #$30          ; Alternate parameterized entry.
80:899D   8   8   LDA $B3
80:899F   8   8   AND #$0F          ; Test only the low four bits.
80:89A1   8   8   BEQ $80:89B6      ; Go directly to forced blank when they are zero.
80:89A3   8   8   STY $00           ; Store the decrement in direct-page scratch.
80:89A5   8   8   LDA $B3
80:89A7   8   8   SEC
80:89A8   8   8   SBC $00           ; Subtract from the brightness byte.
80:89AA   8   8   BPL $80:89AE      ; Clamp a negative result to zero.
80:89AC   8   8   LDA #$00
80:89AE   8   8   STA $B3           ; Update $B3.
80:89B0   8   8   TXA
80:89B1   8   8   JSR $810C         ; Schedule the interval.
80:89B4   8   8   BRA $80:899B      ; Recheck.
```

### 80:89B6

End the brightness decrease independently of the layer reset.

```asm
; Source    M   X   Instruction       Interpretation
80:89B6   8   8   LDA #$80
80:89B8   8   8   STA $B3           ; Write the forced-blank value to $B3.
80:89BA   8   8   JMP $8100         ; Tail-call the one-interval scheduler entry.
```

### 80:8100

Use the default scheduling word.

```asm
; Source    M   X   Instruction       Interpretation
80:8100   8   8   PHX
80:8101   8   8   PHY
80:8102   8   8   PHP               ; Save status before changing widths.
80:8103   8   8   REP #$20
80:8105  16   8   SEP #$10          ; Set byte indexes.
80:8107  16   8   LDA #$0102        ; The word encodes low byte $02 and high byte $01.
80:810A  16   8   BRA $80:8116      ; Share the task update.
```

### 80:810C

Use A as the interval instead.

```asm
; Source    M   X   Instruction       Interpretation
80:810C   8   8   PHX
80:810D   8   8   PHY
80:810E   8   8   PHP               ; Save status.
80:810F   8   8   SEP #$30
80:8111   8   8   XBA               ; Move the caller byte to the high half of A.
80:8112   8   8   LDA #$02          ; Supply low byte $02.
80:8114   8   8   REP #$20          ; Widen for the task record.
```

### 80:8116

Write the scheduling word and save the task stack pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Use the current task offset in $A0.
80:8118  16   8   STA $30,X         ; Store both bytes in its task entry.
80:811A  16   8   TSC
80:811B  16   8   STA $34,X         ; Save the stack word.
80:811D  16   8   SEP #$30
80:811F   8   8   BRA $80:80B9      ; Return control to the scheduler.
```

### 80:8BBF

Verify byte-width A on the return path of the preparatory calls.

```asm
; Source    M   X   Instruction       Interpretation
80:8BBF  16   8   SEP #$20          ; Return to byte A.
80:8BC1   8   8   DEY
80:8BC2   8   8   BNE $80:8BA5      ; Continue while Y remains nonzero.
80:8BC4   8   8   PLA
80:8BC5   8   8   INC A
80:8BC6   8   8   CMP #$10
80:8BC8   8   8   BCC $80:8BA0      ; Repeat before the final count.
80:8BCA   8   8   RTS               ; Return with M8.
```

### 80:DB6E

Finish work-area clearing with the original bank.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB               ; Restore DB.
80:DB6F   8   8   RTS               ; Return to the transition sequence.
```

### 80:A06E

The modal exit invokes the same service after restoring D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A06E   8   8   JSR $8995         ; Run brightness decrease.
80:A071   8   8   LDA #$80
80:A073   8   8   STA $00B3         ; Force the shadow to $80.
80:A076   8   8   STA $2100         ; Also set the hardware byte.
80:A079   8   8   JSR $DB55         ; Clear the work area first.
80:A07C   8   8   JSR $8BCB
80:A07F   8   8   JSR $8A45         ; Request the shared finalization.
80:A082   8   8   JSR $891B         ; Now the scroll stores target global memory again.
80:A085   8   8   STZ $00B3         ; Clear brightness independently.
80:A088   8   8   PLD               ; Recover the original direct page.
80:A089   8   8   PLP               ; Recover the caller status.
```

### 80:A08A

Return to the stage-zero route.

```asm
; Source    M   X   Instruction       Interpretation
80:A08A   8   8   RTS               ; Return with original byte widths.
```

### 80:9A30

A later level phase schedules brightness after preparation.

```asm
; Source    M   X   Instruction       Interpretation
80:9A30   8   8   LDX $D4
80:9A32   8   8   BNE $80:9A51      ; Later visits bypass this setup.
80:9A34   8   8   INC $D4           ; Latch initialization.
80:9A36   8   8   LDA #$04
80:9A38   8   8   STA $1F12
80:9A3B   8   8   JSR $D585
80:9A3E   8   8   INC $1CE8         ; Claim the small record.
80:9A41   8   8   LDA #$0A
80:9A43   8   8   STA $1CF2         ; Set its ID to $0A.
80:9A46   8   8   LDA $1F7F
80:9A49   8   8   BEQ $80:9A4E      ; A clear mode flag keeps the record.
80:9A4B   8   8   STZ $1CE8         ; Otherwise suppress it.
80:9A4E   8   8   JMP $89BD         ; Tail-jump to the brightness task installer.
```

### 80:89BD

Install the default brightness increase as a task.

```asm
; Source    M   X   Instruction       Interpretation
80:89BD   8   8   SEP #$30
80:89BF   8   8   LDX #$40          ; Task offset $40.
80:89C1   8   8   LDA #$89
80:89C3   8   8   XBA               ; Move the $89 byte into the high accumulator.
80:89C4   8   8   LDA #$C9          ; Complete the address $89C9.
80:89C6   8   8   JMP $813B         ; Hand the assembled word to the scheduler in program bank $80.
```

### 80:89C9

Run the scheduled increase.

```asm
; Source    M   X   Instruction       Interpretation
80:89C9   8   8   JSR $8973         ; Use interval two and step one.
80:89CC   8   8   JMP $80F8         ; End the task.
```

### 80:813B

Install a runnable task.

```asm
; Source    M   X   Instruction       Interpretation
80:813B   8   8   PHP
80:813C   8   8   REP #$20          ; Expose the entire accumulator word.
80:813E  16   8   STA $32,X         ; Store its short program-bank address at record +$02.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Seed the scheduler header $0101.
80:8145  16   8   PLP               ; Restore the incoming status, including M16 for startup and M8 for the brightness task.
```

### 80:8146

Return after scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:8146   8   8   RTS               ; The brightness installer uses byte A and byte indexes here.
```

### 80:C4DC

An alternate brightness caller skips the default interval and step.

```asm
; Source    M   X   Instruction       Interpretation
80:C4DC   8   8   PHD
80:C4DD   8   8   PEA $0000
80:C4E0   8   8   PLD               ; Set D to zero for the brightness shadow.
80:C4E1   8   8   LDX #$01          ; Set interval one.
80:C4E3   8   8   LDY #$02          ; Set step two.
80:C4E5   8   8   JSR $8979         ; Enter $8979 directly.
80:C4E8   8   8   PLD               ; Restore saved D.
```

### 80:C51A

A matching decrease uses the other parameterized entry.

```asm
; Source    M   X   Instruction       Interpretation
80:C51A   8   8   PHD
80:C51B   8   8   PEA $0000
80:C51E   8   8   PLD               ; Use the global direct page.
80:C51F   8   8   LDX #$01          ; Set interval one.
80:C521   8   8   LDY #$02          ; Set step two.
80:C523   8   8   JSR $899B         ; Skip the default loads before $899B.
80:C526   8   8   PLD               ; Restore saved D.
```

### 80:80AB

Count down a waiting task.

```asm
; Source    M   X   Instruction       Interpretation
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; State one starts the task.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; Only state two takes the countdown here.
80:80B5   8   8   DEC $31,X         ; Decrement its high byte.
80:80B7   8   8   BEQ $80:80E9      ; Zero resumes the saved frame.
```

### 80:80DA

Dispatch a new task from its stored short pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0           ; Save the task offset in $A0.
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Mark it running.
80:80E0   8   8   LDA $37,X
80:80E2   8   8   XBA
80:80E3   8   8   LDA $36,X
80:80E5   8   8   TCS               ; Install the task stack.
80:80E6   8   8   JMP ($0032,X)     ; Indirect jump through $0032 plus X in bank $80.
```

### 80:80E9

Resume a waiting task.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0           ; Save the current task offset.
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X
80:80EF   8   8   REP #$30
80:80F1  16  16   LDA $34,X         ; Read the stack pointer written by $811B.
80:80F3  16  16   TCS               ; Restore the stack.
80:80F4  16  16   PLP               ; Restore the suspended status.
```

### 80:80F5

Return to the scheduled continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5   8   8   PLY               ; Restore Y using the saved width.
80:80F6   8   8   PLX               ; Restore X.
80:80F7   8   8   RTS               ; Return to the caller of the wait.
```

### 80:80F8

End a completed task.

```asm
; Source    M   X   Instruction       Interpretation
80:80F8   8   8   SEP #$30
80:80FA   8   8   LDX $A0
80:80FC   8   8   STZ $30,X         ; Clear the running state.
80:80FE   8   8   BRA $80:80B9      ; Rejoin the scheduler.
```

### 80:8085

Compare the startup call site.

```asm
; Source    M   X   Instruction       Interpretation
80:8085  16   8   JSR $88EC         ; The immediately preceding initializer handles M16 at this call and returns M8.
```

### 80:8088

Start forced blank and enter the ordinary scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:8088   8   8   LDA #$80
80:808A   8   8   STA $B3           ; Write the blank value only after the earlier initializer has returned.
80:808C   8   8   LDA #$B1
80:808E   8   8   STA $C2
80:8090   8   8   STA $4200         ; Write interrupt enables.
80:8093   8   8   CLI
80:8094   8   8   JMP $8099         ; Enter the scheduler.
```

### 80:80B9

Increment the task offset by $10.

```asm
; Source    M   X   Instruction       Interpretation
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10          ; Advance one record.
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; Offset $60 has a distinct test.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB      ; Repeat below $70.
80:80C6   8   8   STZ $0B9D
80:80C9   8   8   JMP $8099         ; Restart scheduling.
```

### 80:80CC

The final task has a separate rule.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D
80:80CF   8   8   LDA $30,X
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA      ; Start an entry with state one.
80:80D5   8   8   BCS $80:80E9      ; Larger states go to resume without the ordinary interval test.
80:80D7   8   8   JMP $8099
```

## Sources

- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `XSharp/Engine/Demos/X1StageOpening.cs`
- `XSharp.Tests/X1StageOpeningTests.cs`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`

## Open questions

- The ordinary global path assumes D zero with DB $86 mapping the low RAM and register ranges. The interrupt stub jumps from bank $00 to bank $80, then installs its own D zero and DB $80. Both low-bank mappings access the same low RAM. The supplied callers are examples, and no exhaustive runtime call trace was performed.
- X1StageOpening computes a brightness curve and the victory code hands off via OnPlayerTeleported. Neither file establishes register-level parity for this service. The native default increase starts at 2 from $80 because CMP supplies carry, then rises one every two scheduler intervals. Starting at zero instead yields 1. The separate $C4E5 path uses step two and interval one.
- The active path through $83F1 can defer the scroll and color-control publication while still applying brightness and masks. Actual interrupt interleaving, retained $C8 effects and visible output were not measured.
