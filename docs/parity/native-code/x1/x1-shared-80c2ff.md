# X1 — Stage Select HDMA address updates and the four channel records

Four same-bank JSR sites reach $80:C2FF. In addition to the three indexed calls, $80:BDBC installs step seven during setup before the scheduler yields. The service writes fourteen copies of each computed address, leaving the count bytes and terminators intact. Three indirect channels use the first list for vertical scroll registers $210E, $2110 and $2112. A fourth uses the second list for $2100. Each $90 count describes 16 successive lines with a transfer on each line, for 224 lines per list. With only the companion already active the four records map to channels 6, 5, 4 and 3. The descending path removes them on its eighth timer expiry, while the ascending path advances the major state on its eighth expiry.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage Select D=$1E48 | +$01 | 1 | Even phase. Setup selects 2, the completed opening selects 4, and accepted confirmation selects 6. | `80:BCDE`, `80:BCF9`, `80:BE2E`, `80:C05C`, `80:C05E` |
| Stage Select D=$1E48 | +$02 | 1 | Secondary byte on exit. Offsets $02 through $10 alternate the two pulse routines. $12 arms the closing lists and $14 counts upward. | `80:BE6C`, `80:BE89`, `80:BEA1`, `80:BED8`, `80:BF1C`, `80:C060` |
| Stage Select D=$1E48 | +$0C | 1 | Unsigned countdown. All expiry tests follow a decrement. An unexpected initial zero wraps to $FF. | `80:BE13`, `80:BE19`, `80:BE1F`, `80:BE98`, `80:BEA5`, `80:BEDC`, `80:BEFD`, `80:BF03`, `80:BF18`, `80:BF22`, `80:BF28` |
| Stage Select D=$1E48 | +$0D | 1 | Permuted completion mask. Two-bit groups select the four interior region addresses of the companion list. | `80:C14D`, `80:C19F`, `80:C1B1`, `80:C1C7`, `80:C1DF`, `80:C241` |
| Stage Select D=$1E48 | +$0E | 1 | Either zero or $10, modifying the central two regions. | `80:C231`, `80:C247`, `80:C1B6`, `80:C1CE` |
| Stage Select D=$1E48 | +$0F | 1 | Transition index k. The caller maintains it separately from the address service. | `80:BD09`, `80:BE21`, `80:BE26`, `80:BF07`, `80:BF2A`, `80:BF31` |
| Stage Select D=$1E48 | +$10 | 4 | Four individual byte offsets, one per dynamic channel. With only the companion initially occupied these are $07, $0E, $15 and $1C. | `80:C387`, `80:C3AE`, `80:C3D5`, `80:C3FC`, `80:BE35`, `80:BE3A`, `80:BE3F`, `80:BE44` |
| Stage Select D=$1E48 | +$1E | 1 | Fortress latch. Its initial value controls an extra request, not the number of HDMA steps. | `80:BCFD`, `80:C18A`, `80:BD1F`, `80:BDC5` |
| Low WRAM | $00A1 | 1 | Palette transfer request set on pulse fill and restoration. | `80:BECE`, `80:BEF2`, `80:8207`, `80:8224` |
| Low WRAM | $00B3 | 1 | Brightness and blanking shadow byte. Set to $0F during setup and zero at major handoff. | `80:BE09`, `80:BF48`, `80:8421`, `80:8423` |
| Low WRAM | $00C0 | 1 | Main display mask. Bit 4 differs between $17 and $07. | `80:C201`, `80:BE0E`, `80:BE32`, `80:BF13`, `80:BF45` |
| Low WRAM | $00C3 | 1 | Channel enable mask formed in descending channel order. Channel zero stays clear. | `80:8283`, `80:82B6`, `80:82C5`, `80:840A`, `80:840C` |
| Low WRAM | $00D2 | 1 | Major state. The final paired increments switch the ordinary selector route from zero to two. | `80:953F`, `80:BF37`, `80:BF3A` |
| Low WRAM | $00D3 | 2 | Neighboring state bytes cleared before the next major state. | `80:BF3D`, `80:BF40` |
| Low WRAM | $0AA1 | 49 | Seven seven-byte HDMA records. Each has a one-byte status and six register values. The consumer visits only offsets 0, 7, 14, 21, 28, 35 and 42. | `80:C155`, `80:C160`, `80:C389`, `80:8289`, `80:8291`, `80:82AF`, `80:82BA`, `80:82C2` |
| Low WRAM | $0AD2 | 80 | Active area for the separate companion table. The display routine copies this only under a nonempty mask on its transfer path. | `80:C16F`, `80:C174`, `80:C179`, `80:8416`, `80:841C` |
| Low WRAM | $0B22 | 80 | Staging area. Its first 18 bytes contain six count-and-address triplets. A zero word follows. | `80:C191`, `80:C197`, `80:C1BF`, `80:C1D7`, `80:C1F6`, `80:C1F9`, `80:8413` |
| WRAM bank $7F | $D000 | 43 | Fourteen triplets. Each contains count $90 and a little-endian indirect address $9EA2 + 32k. The terminator is at $D02A. The first three dynamic channels share this table. | `80:C41D`, `80:C428`, `80:C30F`, `80:C312`, `80:C339` |
| WRAM bank $7F | $D100 | 43 | Another fourteen triplets ending in a zero at $D12A. Each indirect address is $9FA2 + 16k. This table belongs to the fourth dynamic channel. | `80:C420`, `80:C42B`, `80:C344`, `80:C347`, `80:C36E` |
| WRAM bank $7F | $E000 | 512 | Temporary backup during each of the four exit pulses. No overlap with either live list. | `80:BEB0`, `80:BEB3`, `80:BEE4`, `80:BEEA` |
| Low WRAM | $0300 | 512 | Work buffer transferred by the display handler when $00A1 is set. | `80:BEAD`, `80:BEB9`, `80:BEC6`, `80:BEE7`, `80:8213`, `80:8216`, `80:821C` |
| ROM bank $86 | $A022 | 24 | Four consecutive six-byte payloads. The first three set indirect mode 2, B-bus offsets $0E, $10, $12, table $7F:D000 and indirect bank $86. The fourth sets indirect mode 0, offset $00, table $7F:D100 and indirect bank $86. | `80:C395`, `80:C39B`, `80:C3BC`, `80:C3C2`, `80:C3E3`, `80:C3E9`, `80:C40A`, `80:C410` |
| ROM bank $86 | $9EA2 | 256 | Eight adjacent 32-byte ranges selected by the first computed word. Control metadata only. Step 7 starts at $9F82. | `80:C30A`, `80:C30E`, `80:C30F`, `80:C312`, `80:82B2` |
| ROM bank $86 | $9FA2 | 128 | Eight 16-byte ranges. The last starts at $A012 and ends immediately before the payloads at $A022. | `80:C340`, `80:C343`, `80:C344`, `80:C347`, `80:82B2` |
| CPU I/O | $420C | 1 | HDMA channel enable register. With no other active records, record zero alone gives $80 and adding the four selector channels gives $F8. | `80:82B6`, `80:82C5`, `80:840A`, `80:840C` |
| PPU I/O | $212C | 1 | Main-screen enable register. $07 enables backgrounds one through three and $17 adds objects. | `80:BE0E`, `80:BE32`, `80:BF13`, `80:BF45`, `80:844F` |
| Stage Select D=$1E48 | +$03 | 1 | Current page. Only page zero lets a center cell commit a cached stage. | `80:BD0B`, `80:C08B`, `80:C257` |
| Stage Select D=$1E48 | +$1D | 1 | One-based cached selection for center cells. | `80:BD25`, `80:C034`, `80:C08F`, `80:C237` |
| Low WRAM | $1F7A | 1 | Committed stage ID. Updated before the exit pulses, well before the major state change. | `80:BD15`, `80:BD1C`, `80:C059` |
| Low WRAM | $00AC | 1 | Button edge high byte. Bits 6 and 7 can invoke the same confirmation routine. | `80:BE4F`, `80:BE56`, `80:BE5D` |
| Low WRAM | $0B9D | 1 | The normal NMI route skips channel updates if this or $0BA0 is nonzero. | `80:83FC`, `80:83FF`, `80:8402` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BE71` | `87 BE` | `80` | `80:BE87` | `80:BE6E` | Offset $00 arms the exit countdown. |
| `80:BE73` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Offset $02 starts pulse one. |
| `80:BE75` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Offset $04 restores the buffer after pulse one. |
| `80:BE77` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Offset $06 starts pulse two. |
| `80:BE79` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Offset $08 restores the buffer after pulse two. |
| `80:BE7B` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Offset $0A starts pulse three. |
| `80:BE7D` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Offset $0C restores the buffer after pulse three. |
| `80:BE7F` | `9B BE` | `80` | `80:BE9B` | `80:BE6E` | Offset $0E starts pulse four. |
| `80:BE81` | `D2 BE` | `80` | `80:BED2` | `80:BE6E` | Offset $10 restores the buffer and arms the final pause. |
| `80:BE83` | `00 BF` | `80` | `80:BF00` | `80:BE6E` | Offset $12 installs the upward transition. |
| `80:BE85` | `1F BF` | `80` | `80:BF1F` | `80:BE6E` | Offset $14 advances the upward step. |
| `80:BCEF` | `F7 BC` | `80` | `80:BCF7` | `80:BCE0` | Offset $00 prepares step seven. |
| `80:BCF1` | `16 BE` | `80` | `80:BE16` | `80:BCE0` | Offset $02 counts down to step zero and then removes the four channels. |
| `80:BCF3` | `4A BE` | `80` | `80:BE4A` | `80:BCE0` | Offset $04 accepts input. |
| `80:BCF5` | `68 BE` | `80` | `80:BE68` | `80:BCE0` | Offset $06 controls the exit pulses and upward count. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Offset $00 enters the first-visit selector gate. |
| `80:9546` | `79 95` | `80` | `80:9579` | `80:9541` | Offset $02 takes over after the closing transition. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | NMI offset zero runs the channel programming and staging path when eligible. |
| `80:BFF4` | `14 C0` | `80` | `80:C014` | `80:BFF1` | Offset $00 requests page zero. |
| `80:BFF6` | `39 C0` | `80` | `80:C039` | `80:BFF1` | Offset $02 selects stage one. |
| `80:BFF8` | `3D C0` | `80` | `80:C03D` | `80:BFF1` | Offset $04 selects stage eight. |
| `80:BFFA` | `65 C0` | `80` | `80:C065` | `80:BFF1` | Offset $06 requests page two. |
| `80:BFFC` | `41 C0` | `80` | `80:C041` | `80:BFF1` | Offset $08 selects stage three. |
| `80:BFFE` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Offset $0A uses the center route. |
| `80:C000` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Offset $0C uses the center route. |
| `80:C002` | `45 C0` | `80` | `80:C045` | `80:BFF1` | Offset $0E selects stage four. |
| `80:C004` | `49 C0` | `80` | `80:C049` | `80:BFF1` | Offset $10 selects stage five. |
| `80:C006` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Offset $12 uses the center route. |
| `80:C008` | `8B C0` | `80` | `80:C08B` | `80:BFF1` | Offset $14 uses the center route. |
| `80:C00A` | `4D C0` | `80` | `80:C04D` | `80:BFF1` | Offset $16 selects stage seven. |
| `80:C00C` | `A0 C0` | `80` | `80:C0A0` | `80:BFF1` | Offset $18 requests page four. |
| `80:C00E` | `51 C0` | `80` | `80:C051` | `80:BFF1` | Offset $1A selects stage six. |
| `80:C010` | `55 C0` | `80` | `80:C055` | `80:BFF1` | Offset $1C selects stage two. |
| `80:C012` | `BB C0` | `80` | `80:C0BB` | `80:BFF1` | Offset $1E checks the fortress gate. |
| `80:BE17` | `8D C1` | `80` | `80:C18D` | `80:BE16` | Refresh the associated records first. |
| `80:BE29` | `FF C2` | `80` | `80:C2FF` | `80:BE28` | Patch both tables with the new index. The next instruction returns without reading any result registers. |
| `80:BF20` | `8D C1` | `80` | `80:C18D` | `80:BF1F` | Refresh the associated records before the countdown. |
| `80:BF34` | `FF C2` | `80` | `80:C2FF` | `80:BF33` | Pass the new value in A. The near return ignores all output registers. |
| `80:BD9C` | `11 80 82` | encoded | `82:8011` | `80:BD9B` | Install the opening lists at step seven. |
| `80:BDA2` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDA1` | Install the opening lists at step seven. |
| `80:BDA8` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDA7` | Install the opening lists at step seven. |
| `80:BDAC` | `00 81` | `80` | `80:8100` | `80:BDAB` | Install the opening lists at step seven. |
| `80:BDB1` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDB0` | Install the opening lists at step seven. |
| `80:BDB5` | `8D C1` | `80` | `80:C18D` | `80:BDB4` | Refresh the separate six-record list. |
| `80:BDB8` | `75 C3` | `80` | `80:C375` | `80:BDB7` | Claim four channel records and initialize the two indirect lists. |
| `80:BDBD` | `FF C2` | `80` | `80:C2FF` | `80:BDBC` | This fourth direct call writes $9F82 and $A012 into all fourteen address fields of their respective lists. |
| `80:BDC0` | `00 81` | `80` | `80:8100` | `80:BDBF` | The next service takes over without using the step result. |
| `80:BDC3` | `31 C2` | `80` | `80:C231` | `80:BDC2` | Update the selector modifier. |
| `80:BDCC` | `11 80 82` | encoded | `82:8011` | `80:BDCB` | Install the opening lists at step seven. |
| `80:BDD2` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDD1` | Install the opening lists at step seven. |
| `80:BDD6` | `00 81` | `80` | `80:8100` | `80:BDD5` | Install the opening lists at step seven. |
| `80:BDF4` | `E4 8B 80` | encoded | `80:8BE4` | `80:BDF3` | Install the opening lists at step seven. |
| `80:BE04` | `11 80 82` | encoded | `82:8011` | `80:BE03` | Install the opening lists at step seven. |
| `80:BE69` | `00 80 81` | encoded | `81:8000` | `80:BE68` | Run the preceding selector service on every exit update. |
| `80:BE8E` | `CD 88 80` | encoded | `80:88CD` | `80:BE8D` | Issue the selection command. |
| `80:BE94` | `73 88` | `80` | `80:8873` | `80:BE93` | Invoke the shared request with Y = 4. |
| `80:BF01` | `8D C1` | `80` | `80:C18D` | `80:BF00` | Refresh the separate list on every visit. |
| `80:BF0A` | `75 C3` | `80` | `80:C375` | `80:BF09` | Rebuild the lists and save the four new offsets. |
| `80:BF0F` | `FF C2` | `80` | `80:C2FF` | `80:BF0E` | Write $9EA2 and $9FA2 to the two sets of indirect address fields. |
| `80:BCE4` | `62 C2` | `80` | `80:C262` | `80:BCE3` | Establish the Stage Select direct page and dispatch phase. |
| `80:BCE8` | `8F 80 81` | encoded | `81:808F` | `80:BCE7` | Establish the Stage Select direct page and dispatch phase. |
| `80:BCEC` | `85 D5` | `80` | `80:D585` | `80:BCEB` | Establish the Stage Select direct page and dispatch phase. |
| `80:BD10` | `3C C1` | `80` | `80:C13C` | `80:BD0F` | Prepare the completion mask and first channel. |
| `80:BD13` | `FF C1` | `80` | `80:C1FF` | `80:BD12` | Initialize display controls. |
| `80:BD38` | `00 80 82` | encoded | `82:8000` | `80:BD37` | Set up the selector state before the first table patch. |
| `80:BD3E` | `11 80 82` | encoded | `82:8011` | `80:BD3D` | Set up the selector state before the first table patch. |
| `80:BD67` | `A2 87 80` | encoded | `80:87A2` | `80:BD66` | Submit the mode-dependent request. |
| `80:BD6D` | `01 B3` | `80` | `80:B301` | `80:BD6C` | Set up the selector state before the first table patch. |
| `80:BD70` | `00 81` | `80` | `80:8100` | `80:BD6F` | Set up the selector state before the first table patch. |
| `80:BD75` | `01 B3` | `80` | `80:B301` | `80:BD74` | Set up the selector state before the first table patch. |
| `80:BD78` | `00 81` | `80` | `80:8100` | `80:BD77` | Set up the selector state before the first table patch. |
| `80:BD7D` | `01 B3` | `80` | `80:B301` | `80:BD7C` | Set up the selector state before the first table patch. |
| `80:BD80` | `00 81` | `80` | `80:8100` | `80:BD7F` | Set up the selector state before the first table patch. |
| `80:BD85` | `01 B3` | `80` | `80:B301` | `80:BD84` | Set up the selector state before the first table patch. |
| `80:BD88` | `00 81` | `80` | `80:8100` | `80:BD87` | Set up the selector state before the first table patch. |
| `80:BD8D` | `01 B3` | `80` | `80:B301` | `80:BD8C` | Set up the selector state before the first table patch. |
| `80:BD92` | `7B 8A 80` | encoded | `80:8A7B` | `80:BD91` | Set up the selector state before the first table patch. |
| `80:BD96` | `00 81` | `80` | `80:8100` | `80:BD95` | The following PLD restores D before channel allocation. |
| `80:BE4D` | `4C BF` | `80` | `80:BF4C` | `80:BE4C` | Update the cursor. |
| `80:BE5E` | `E8 BF` | `80` | `80:BFE8` | `80:BE5D` | Run the confirmation handler on the accepted button path. |
| `80:BE61` | `C9 C0` | `80` | `80:C0C9` | `80:BE60` | Link confirmation to the exit dispatch. |
| `80:BE64` | `00 80 81` | encoded | `81:8000` | `80:BE63` | Link confirmation to the exit dispatch. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Populate the channel registers and $C3 mask. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Run the second transfer service. |
| `80:9557` | `1B 89` | `80` | `80:891B` | `80:9556` | Honor the first-visit gate. |
| `80:955A` | `55 DB` | `80` | `80:DB55` | `80:9559` | Honor the first-visit gate. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | Honor the first-visit gate. |
| `80:9560` | `45 8A` | `80` | `80:8A45` | `80:955F` | Honor the first-visit gate. |
| `80:9577` | `D1 BC` | `80` | `80:BCD1` | `80:9576` | Tail-jump to the direct-page setup. |
| `80:C01B` | `4A C2` | `80` | `80:C24A` | `80:C01A` | Issue the paired page requests. |
| `80:C01E` | `00 81` | `80` | `80:8100` | `80:C01D` | Change to page zero without starting the exit timer. |
| `80:C023` | `E4 8B 80` | encoded | `80:8BE4` | `80:C022` | Change to page zero without starting the exit timer. |
| `80:C029` | `11 80 82` | encoded | `82:8011` | `80:C028` | Change to page zero without starting the exit timer. |
| `80:C02F` | `CD 88 80` | encoded | `80:88CD` | `80:C02E` | Change to page zero without starting the exit timer. |
| `80:C06C` | `4A C2` | `80` | `80:C24A` | `80:C06B` | Update page state. |
| `80:C06F` | `00 81` | `80` | `80:8100` | `80:C06E` | Change to page two. |
| `80:C074` | `E4 8B 80` | encoded | `80:8BE4` | `80:C073` | Change to page two. |
| `80:C07D` | `11 80 82` | encoded | `82:8011` | `80:C07C` | Change to page two. |
| `80:C085` | `CD 88 80` | encoded | `80:88CD` | `80:C084` | Change to page two. |
| `80:C0A7` | `4A C2` | `80` | `80:C24A` | `80:C0A6` | Update page state without touching the step. |
| `80:C0AA` | `00 81` | `80` | `80:8100` | `80:C0A9` | Change to page four. |
| `80:C0AF` | `E4 8B 80` | encoded | `80:8BE4` | `80:C0AE` | Change to page four. |
| `80:C0B5` | `CD 88 80` | encoded | `80:88CD` | `80:C0B4` | Change to page four. |
| `80:C0C6` | `59 C0` | `80` | `80:C059` | `80:C0C5` | Commit the sum and enter exit phase 6. |
| `80:C253` | `E4 8B 80` | encoded | `80:8BE4` | `80:C252` | Request the previous-page update. |
| `80:C25C` | `E4 8B 80` | encoded | `80:8BE4` | `80:C25B` | Request the incoming-page update. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Enter the display handler that consumes the shadow records. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C2FF

Write the first set of fourteen repeated address words.

```asm
; Source    M   X   Instruction       Interpretation
80:C2FF   8   8   REP #$20          ; Enter from a near call with byte A and byte indexes. Only A is widened here.
80:C301  16   8   PHB               ; Save the caller data bank.
80:C302  16   8   LDX #$7F          ; X must be eight bits here, both for the immediate operand and for the one-byte bank transfer.
80:C304  16   8   PHX
80:C305  16   8   PLB               ; Select WRAM bank $7F. Program bank stays unchanged.
80:C306  16   8   PHA               ; Save word A for the second calculation.
80:C307  16   8   AND #$00FF        ; Only its low byte k contributes. The former hidden B byte cannot change either result.
80:C30A  16   8   ASL A
80:C30B  16   8   ASL A
80:C30C  16   8   ASL A
80:C30D  16   8   ASL A
80:C30E  16   8   ASL A             ; The fifth shift produces 32k and clears carry for every byte input.
80:C30F  16   8   ADC #$9EA2        ; Compute $9EA2 + 32k. There is no clamp to the eight normal steps.
80:C312  16   8   STA $D001         ; Write the first word at $7F:D001. The byte at $D000 is not changed.
80:C315  16   8   STA $D004
80:C318  16   8   STA $D007
80:C31B  16   8   STA $D00A
80:C31E  16   8   STA $D00D
80:C321  16   8   STA $D010
80:C324  16   8   STA $D013
80:C327  16   8   STA $D016
80:C32A  16   8   STA $D019
80:C32D  16   8   STA $D01C
80:C330  16   8   STA $D01F
80:C333  16   8   STA $D022
80:C336  16   8   STA $D025
80:C339  16   8   STA $D028         ; The fourteenth word at $D028 ends at $D029. All intervening stores are three bytes apart.
80:C33C  16   8   PLA               ; Recover the original word for the independent second calculation.
```

### 80:C33D

Write the second set and restore the caller data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:C33D  16   8   AND #$00FF        ; Mask off the high byte again.
80:C340  16   8   ASL A
80:C341  16   8   ASL A
80:C342  16   8   ASL A
80:C343  16   8   ASL A             ; The fourth shift produces 16k and clears carry.
80:C344  16   8   ADC #$9FA2        ; Compute $9FA2 + 16k. In binary mode both C and V clear for any byte k and stay clear on return.
80:C347  16   8   STA $D101         ; Begin at $7F:D101 with the same three-byte record layout.
80:C34A  16   8   STA $D104
80:C34D  16   8   STA $D107
80:C350  16   8   STA $D10A
80:C353  16   8   STA $D10D
80:C356  16   8   STA $D110
80:C359  16   8   STA $D113
80:C35C  16   8   STA $D116
80:C35F  16   8   STA $D119
80:C362  16   8   STA $D11C
80:C365  16   8   STA $D11F
80:C368  16   8   STA $D122
80:C36B  16   8   STA $D125
80:C36E  16   8   STA $D128         ; End with the word at $D128. No record count or terminator is written by this service.
80:C371  16   8   PLB               ; PLB restores DB and sets N and Z from that bank byte.
80:C372  16   8   SEP #$30          ; Return with byte accumulator and indexes. X is $7F, Y is unchanged. The visible A is the low byte of the second result.
80:C374   8   8   RTS               ; Near return. No direct-page offsets were touched.
```

### 80:BE16

Step downward every third update.

```asm
; Source    M   X   Instruction       Interpretation
80:BE16   8   8   JSR $C18D         ; Refresh the associated records first.
80:BE19   8   8   DEC $0C           ; Decrement the byte timer before testing for zero.
80:BE1B   8   8   BNE $80:BE49      ; Nonzero skips the entire step.
80:BE1D   8   8   LDA #$03
80:BE1F   8   8   STA $0C           ; Reload three even when the current index is zero.
80:BE21   8   8   LDA $0F
80:BE23   8   8   BEQ $80:BE2C      ; An index already at zero enters cleanup.
80:BE25   8   8   DEC A             ; Subtract one from the current index in byte A.
80:BE26   8   8   STA $0F           ; Save it in the controller before calling the service.
80:BE28   8   8   JSR $C2FF         ; Patch both tables with the new index. The next instruction returns without reading any result registers.
80:BE2B   8   8   RTS
```

### 80:BE2C

Leave the completed downward transition.

```asm
; Source    M   X   Instruction       Interpretation
80:BE2C   8   8   LDA #$04
80:BE2E   8   8   STA $01           ; Select phase 4. The final write for step zero was three controller updates earlier.
80:BE30   8   8   LDA #$17
80:BE32   8   8   STA $00C0         ; Set the display control byte to $17.
80:BE35   8   8   LDX $10           ; Each saved byte is a record displacement in multiples of seven.
80:BE37   8   8   STZ $0AA1,X       ; Deactivate the first record.
80:BE3A   8   8   LDX $11
80:BE3C   8   8   STZ $0AA1,X       ; Deactivate the second record.
80:BE3F   8   8   LDX $12
80:BE41   8   8   STZ $0AA1,X       ; Deactivate the third record.
80:BE44   8   8   LDX $13
80:BE46   8   8   STZ $0AA1,X       ; Deactivate the fourth record. Payloads and the tables remain in memory.
80:BE49   8   8   RTS
```

### 80:BF1F

Step upward every third update.

```asm
; Source    M   X   Instruction       Interpretation
80:BF1F   8   8   JSR $C18D         ; Refresh the associated records before the countdown.
80:BF22   8   8   DEC $0C
80:BF24   8   8   BNE $80:BF4B      ; On nonzero skip all changes to the index.
80:BF26   8   8   LDA #$03
80:BF28   8   8   STA $0C           ; Reload three.
80:BF2A   8   8   LDA $0F
80:BF2C   8   8   CMP #$07
80:BF2E   8   8   BCS $80:BF37      ; Treat every unsigned index at least seven as complete.
80:BF30   8   8   INC A
80:BF31   8   8   STA $0F           ; Store the incremented byte.
80:BF33   8   8   JSR $C2FF         ; Pass the new value in A. The near return ignores all output registers.
80:BF36   8   8   RTS
```

### 80:BF37

Finish the upward path after the final three-update hold.

```asm
; Source    M   X   Instruction       Interpretation
80:BF37   8   8   INC $00D2         ; Advance the outer selector twice for a net increase of two.
80:BF3A   8   8   INC $00D2
80:BF3D   8   8   STZ $00D3         ; Clear its next two selectors.
80:BF40   8   8   STZ $00D4
80:BF43   8   8   LDA #$17
80:BF45   8   8   STA $00C0         ; Restore display control $17.
80:BF48   8   8   STZ $00B3         ; Clear the adjacent display state. This branch does not repeat the four deactivation writes from the downward path.
80:BF4B   8   8   RTS
```

### 80:C375

Preserve flags and DB, then search for a vacant seven-byte record.

```asm
; Source    M   X   Instruction       Interpretation
80:C375   8   8   PHP
80:C376   8   8   PHB
80:C377   8   8   SEP #$30          ; Use byte A and X for the initial search.
80:C379   8   8   LDX #$00
80:C37B   8   8   LDA $0AA1,X
80:C37E   8   8   BEQ $80:C387      ; A zero status selects the current displacement.
80:C380   8   8   TXA
80:C381   8   8   CLC
80:C382   8   8   ADC #$07          ; Step seven. There is no explicit capacity or failure test here.
80:C384   8   8   TAX
80:C385   8   8   BRA $80:C37B      ; Retry with the new byte offset.
```

### 80:C387

Set up record one and search again from zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C387   8   8   STX $10           ; Remember the first offset.
80:C389   8   8   INC $0AA1,X       ; Raise the status from zero to one.
80:C38C   8   8   REP #$30
80:C38E  16  16   TXA
80:C38F  16  16   CLC
80:C390  16  16   ADC #$0AA1
80:C393  16  16   INC A             ; Destination is $00:0AA2 plus the record displacement.
80:C394  16  16   TAY
80:C395  16  16   LDX #$A022        ; First descriptor starts at $86:A022.
80:C398  16  16   LDA #$0005
80:C39B  16  16   MVN $86,$00       ; MVN uses source $86 and destination $00. Starting A = 5 copies six bytes. DB becomes $00.
80:C39E  16  16   SEP #$30
80:C3A0   8   8   LDX #$00
80:C3A2   8   8   LDA $0AA1,X
80:C3A5   8   8   BEQ $80:C3AE      ; Take the next free status.
80:C3A7   8   8   TXA
80:C3A8   8   8   CLC
80:C3A9   8   8   ADC #$07
80:C3AB   8   8   TAX
80:C3AC   8   8   BRA $80:C3A2      ; Advance by seven while occupied.
```

### 80:C3AE

Set up record two and scan for record three.

```asm
; Source    M   X   Instruction       Interpretation
80:C3AE   8   8   STX $11           ; Save the second offset.
80:C3B0   8   8   INC $0AA1,X       ; Mark the record active.
80:C3B3   8   8   REP #$30
80:C3B5  16  16   TXA
80:C3B6  16  16   CLC
80:C3B7  16  16   ADC #$0AA1
80:C3BA  16  16   INC A
80:C3BB  16  16   TAY
80:C3BC  16  16   LDX #$A028
80:C3BF  16  16   LDA #$0005
80:C3C2  16  16   MVN $86,$00       ; Copy six bytes from $86:A028.
80:C3C5  16  16   SEP #$30
80:C3C7   8   8   LDX #$00
80:C3C9   8   8   LDA $0AA1,X
80:C3CC   8   8   BEQ $80:C3D5      ; Select the third empty status.
80:C3CE   8   8   TXA
80:C3CF   8   8   CLC
80:C3D0   8   8   ADC #$07
80:C3D2   8   8   TAX
80:C3D3   8   8   BRA $80:C3C9
```

### 80:C3D5

Set up record three and scan for record four.

```asm
; Source    M   X   Instruction       Interpretation
80:C3D5   8   8   STX $12           ; Save the third offset.
80:C3D7   8   8   INC $0AA1,X       ; Mark the record active.
80:C3DA   8   8   REP #$30
80:C3DC  16  16   TXA
80:C3DD  16  16   CLC
80:C3DE  16  16   ADC #$0AA1
80:C3E1  16  16   INC A
80:C3E2  16  16   TAY
80:C3E3  16  16   LDX #$A02E
80:C3E6  16  16   LDA #$0005
80:C3E9  16  16   MVN $86,$00       ; Copy six bytes from $86:A02E.
80:C3EC  16  16   SEP #$30
80:C3EE   8   8   LDX #$00
80:C3F0   8   8   LDA $0AA1,X
80:C3F3   8   8   BEQ $80:C3FC      ; Select the fourth empty status.
80:C3F5   8   8   TXA
80:C3F6   8   8   CLC
80:C3F7   8   8   ADC #$07
80:C3F9   8   8   TAX
80:C3FA   8   8   BRA $80:C3F0
```

### 80:C3FC

Set up record four and initialize the two WRAM lists.

```asm
; Source    M   X   Instruction       Interpretation
80:C3FC   8   8   STX $13           ; Save the fourth offset.
80:C3FE   8   8   INC $0AA1,X       ; Mark the record active.
80:C401   8   8   REP #$30
80:C403  16  16   TXA
80:C404  16  16   CLC
80:C405  16  16   ADC #$0AA1
80:C408  16  16   INC A
80:C409  16  16   TAY
80:C40A  16  16   LDX #$A034
80:C40D  16  16   LDA #$0005
80:C410  16  16   MVN $86,$00       ; Copy six bytes from $86:A034.
80:C413  16  16   SEP #$30
80:C415   8   8   LDA #$7F
80:C417   8   8   PHA
80:C418   8   8   PLB               ; Select DB $7F for table initialization.
80:C419   8   8   LDA #$90
80:C41B   8   8   LDX #$27          ; Begin at offset $27, the fourteenth record.
80:C41D   8   8   STA $D000,X       ; Set count $90 in the first list. Bit 7 requests data on every scanline of this 16-line region.
80:C420   8   8   STA $D100,X       ; The second list receives the same control byte.
80:C423   8   8   DEX
80:C424   8   8   DEX
80:C425   8   8   DEX
80:C426   8   8   BPL $80:C41D      ; Step backward three bytes until the index wraps negative.
80:C428   8   8   STZ $D02A         ; Terminate the first list with zero.
80:C42B   8   8   STZ $D12A         ; Terminate the second list with zero.
80:C42E   8   8   PLB               ; Restore the old data bank.
80:C42F   8   8   PLP               ; Restore the incoming widths and flags.
```

### 80:C430

Return from list construction.

```asm
; Source    M   X   Instruction       Interpretation
80:C430   8   8   RTS               ; The two observed callers entered with eight-bit A and index registers.
```

### 80:BD98

Install the opening lists at step seven.

```asm
; Source    M   X   Instruction       Interpretation
80:BD98   8   8   PLD               ; Restore the selector direct page.
80:BD99   8   8   LDY #$CE
80:BD9B   8   8   JSL $828011
80:BD9F   8   8   LDY #$00
80:BDA1   8   8   JSL $808BE4
80:BDA5   8   8   LDY #$06
80:BDA7   8   8   JSL $808BE4
80:BDAB   8   8   JSR $8100
80:BDAE   8   8   LDY #$0A
80:BDB0   8   8   JSL $808BE4
80:BDB4   8   8   JSR $C18D         ; Refresh the separate six-record list.
80:BDB7   8   8   JSR $C375         ; Claim four channel records and initialize the two indirect lists.
80:BDBA   8   8   LDA #$07          ; Use step seven immediately.
80:BDBC   8   8   JSR $C2FF         ; This fourth direct call writes $9F82 and $A012 into all fourteen address fields of their respective lists.
80:BDBF   8   8   JSR $8100         ; The next service takes over without using the step result.
80:BDC2   8   8   JSR $C231         ; Update the selector modifier.
80:BDC5   8   8   LDA $1E
80:BDC7   8   8   BEQ $80:BDD8      ; Only the fortress case requests extra setup.
80:BDC9   8   8   LDY #$0A
80:BDCB   8   8   JSL $828011
80:BDCF   8   8   LDY #$0C
80:BDD1   8   8   JSL $808BE4
80:BDD5   8   8   JSR $8100
80:BDD8   8   8   LDA $07
80:BDDA   8   8   ASL A
80:BDDB   8   8   ASL A
80:BDDC   8   8   ADC $04           ; Use four times row plus column for the next request.
80:BDDE   8   8   TAX
80:BDDF   8   8   LDA $9BD7,X
80:BDE2   8   8   CMP #$0F
80:BDE4   8   8   BNE $80:BDF1
80:BDE6   8   8   TAX
80:BDE7   8   8   LDA $1F90
80:BDEA   8   8   ASL A
80:BDEB   8   8   ASL A
80:BDEC   8   8   TXA
80:BDED   8   8   BCC $80:BDF1      ; Bit 6 of $1F90 can substitute a different request.
80:BDEF   8   8   LDA #$13
80:BDF1   8   8   ASL A
80:BDF2   8   8   TAY
80:BDF3   8   8   JSL $808BE4
80:BDF7   8   8   LDA $07
80:BDF9   8   8   ASL A
80:BDFA   8   8   ASL A
80:BDFB   8   8   ADC $04
80:BDFD   8   8   TAX
80:BDFE   8   8   LDA $9C07,X
80:BE01   8   8   ASL A
80:BE02   8   8   TAY
80:BE03   8   8   JSL $828011
80:BE07   8   8   LDA #$0F
80:BE09   8   8   STA $00B3         ; Set display byte $00B3 to $0F.
80:BE0C   8   8   LDA #$07
80:BE0E   8   8   STA $00C0         ; Use display mask $07 during the transition.
80:BE11   8   8   LDA #$03
80:BE13   8   8   STA $0C           ; The opening step timer starts at three.
80:BE15   8   8   RTS
```

### 80:BE68

Select the exit substate.

```asm
; Source    M   X   Instruction       Interpretation
80:BE68   8   8   JSL $818000       ; Run the preceding selector service on every exit update.
80:BE6C   8   8   LDX $02
80:BE6E   8   8   JMP ($BE71,X)     ; The eleven word offsets repeatedly select the same two pulse routines.
```

### 80:BE87

Start the delay before rebuilding the lists.

```asm
; Source    M   X   Instruction       Interpretation
80:BE87   8   8   LDA #$02
80:BE89   8   8   STA $02           ; Choose exit offset 2.
80:BE8B   8   8   LDA #$2D
80:BE8D   8   8   JSL $8088CD       ; Issue the selection command.
80:BE91   8   8   LDY #$04
80:BE93   8   8   JSR $8873         ; Invoke the shared request with Y = 4.
80:BE96   8   8   LDA #$04
80:BE98   8   8   STA $0C           ; Set the initial delay to four visits.
80:BE9A   8   8   RTS
```

### 80:BE9B

Back up the work buffer on each pulse.

```asm
; Source    M   X   Instruction       Interpretation
80:BE9B   8   8   DEC $0C
80:BE9D   8   8   BNE $80:BED1      ; Wait until the countdown expires.
80:BE9F   8   8   INC $02
80:BEA1   8   8   INC $02           ; Advance to the paired restore routine.
80:BEA3   8   8   LDA #$01
80:BEA5   8   8   STA $0C           ; Set a one-update delay.
80:BEA7   8   8   PHB
80:BEA8   8   8   REP #$30
80:BEAA  16  16   LDA #$01FF
80:BEAD  16  16   LDX #$0300
80:BEB0  16  16   LDY #$E000
80:BEB3  16  16   MVN $00,$7F       ; Copy 512 bytes from $00:0300 to $7F:E000.
80:BEB6  16  16   LDA #$FFFF
80:BEB9  16  16   STA $000300       ; Seed the work buffer with $FFFF.
80:BEBD  16  16   LDA #$01FE
80:BEC0  16  16   LDX #$0300
80:BEC3  16  16   LDY #$0301
80:BEC6  16  16   MVN $00,$00       ; The overlapping forward copy propagates $FF across the remaining bytes.
80:BEC9  16  16   SEP #$30
80:BECB   8   8   PLB
80:BECC   8   8   LDA #$01
80:BECE   8   8   STA $00A1         ; Signal the buffer change.
80:BED1   8   8   RTS
```

### 80:BED2

Restore the work buffer and set the next delay.

```asm
; Source    M   X   Instruction       Interpretation
80:BED2   8   8   DEC $0C
80:BED4   8   8   BNE $80:BEFF      ; Wait one update after the backup.
80:BED6   8   8   INC $02
80:BED8   8   8   INC $02           ; Advance to the next even offset.
80:BEDA   8   8   LDA #$04
80:BEDC   8   8   STA $0C           ; The default delay between pulses is four visits.
80:BEDE   8   8   PHB
80:BEDF   8   8   REP #$30
80:BEE1  16  16   LDA #$01FF
80:BEE4  16  16   LDX #$E000
80:BEE7  16  16   LDY #$0300
80:BEEA  16  16   MVN $7F,$00       ; Restore 512 bytes from $7F:E000 to $00:0300.
80:BEED  16  16   SEP #$30
80:BEEF   8   8   PLB
80:BEF0   8   8   LDA #$01
80:BEF2   8   8   STA $00A1         ; Signal the restored buffer.
80:BEF5   8   8   LDA $02
80:BEF7   8   8   CMP #$12
80:BEF9   8   8   BCC $80:BEFF      ; After the fourth restore the new substate is $12.
80:BEFB   8   8   LDA #$18
80:BEFD   8   8   STA $0C           ; Replace four with 24 for the final pause.
80:BEFF   8   8   RTS
```

### 80:BF00

Install the closing lists at step zero.

```asm
; Source    M   X   Instruction       Interpretation
80:BF00   8   8   JSR $C18D         ; Refresh the separate list on every visit.
80:BF03   8   8   DEC $0C
80:BF05   8   8   BNE $80:BF1E      ; Wait 24 visits after the last buffer restore.
80:BF07   8   8   STZ $0F           ; Clear the cursor used by the upward path.
80:BF09   8   8   JSR $C375         ; Rebuild the lists and save the four new offsets.
80:BF0C   8   8   LDA #$00          ; Pass zero in byte A.
80:BF0E   8   8   JSR $C2FF         ; Write $9EA2 and $9FA2 to the two sets of indirect address fields.
80:BF11   8   8   LDA #$07          ; Discard A from the call.
80:BF13   8   8   STA $00C0         ; Select display mask $07.
80:BF16   8   8   LDA #$03
80:BF18   8   8   STA $0C           ; Arm the three-visit cadence.
80:BF1A   8   8   INC $02
80:BF1C   8   8   INC $02           ; Advance to exit offset $14.
80:BF1E   8   8   RTS
```

### 80:C18D

Differentiate the companion list from the two patched lists.

```asm
; Source    M   X   Instruction       Interpretation
80:C18D   8   8   REP #$20
80:C18F  16   8   LDX #$10
80:C191  16   8   STX $0B22         ; Start at $0B22 with count $10.
80:C194  16   8   LDA #$9BA3
80:C197  16   8   STA $0B23         ; The first and last regions share word $9BA3.
80:C19A  16   8   LDX #$30
80:C19C  16   8   STX $0B25
80:C19F  16   8   LDA $0D
80:C1A1  16   8   AND #$0003
80:C1A4  16   8   ASL A
80:C1A5  16   8   ASL A
80:C1A6  16   8   ADC #$9BA7
80:C1A9  16   8   STA $0B26         ; Bits 0 and 1 of the completion mask select a four-byte offset from $9BA7.
80:C1AC  16   8   LDX #$30
80:C1AE  16   8   STX $0B28
80:C1B1  16   8   LDA $0D
80:C1B3  16   8   AND #$000C
80:C1B6  16   8   ORA $0E
80:C1B8  16   8   AND #$00FF
80:C1BB  16   8   CLC
80:C1BC  16   8   ADC #$9BB7
80:C1BF  16   8   STA $0B29         ; Bits 2 and 3 combine with the modifier byte before adding $9BB7.
80:C1C2  16   8   LDX #$30
80:C1C4  16   8   STX $0B2B
80:C1C7  16   8   LDA $0D
80:C1C9  16   8   AND #$0030
80:C1CC  16   8   LSR A
80:C1CD  16   8   LSR A
80:C1CE  16   8   ORA $0E
80:C1D0  16   8   AND #$00FF
80:C1D3  16   8   CLC
80:C1D4  16   8   ADC #$9BB7
80:C1D7  16   8   STA $0B2C         ; Bits 4 and 5 are shifted to the same positions for the next region.
80:C1DA  16   8   LDX #$30
80:C1DC  16   8   STX $0B2E
80:C1DF  16   8   LDA $0D
80:C1E1  16   8   AND #$00C0
80:C1E4  16   8   LSR A
80:C1E5  16   8   LSR A
80:C1E6  16   8   LSR A
80:C1E7  16   8   LSR A
80:C1E8  16   8   ADC #$9BA7
80:C1EB  16   8   STA $0B2F         ; Bits 6 and 7 select the final variable word from $9BA7.
80:C1EE  16   8   LDX #$10
80:C1F0  16   8   STX $0B31         ; The four interior counts are $30. Each outer count is $10.
80:C1F3  16   8   LDA #$9BA3
80:C1F6  16   8   STA $0B32
80:C1F9  16   8   STZ $0B34         ; Write a zero word after six triplets. The low-byte counts sum to 224.
80:C1FC  16   8   SEP #$20          ; Return with A and X at byte width.
80:C1FE   8   8   RTS
```

### 80:BCD1

Establish the Stage Select direct page and dispatch phase.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD
80:BCD2   8   8   PEA $1E48         ; Set D to $1E48 for the local offsets.
80:BCD5   8   8   PLD
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22           ; Preserve column.
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24           ; Preserve row.
80:BCDE   8   8   LDX $01
80:BCE0   8   8   JSR ($BCEF,X)     ; Index four bank $80 words by an even phase byte.
80:BCE3   8   8   JSR $C262
80:BCE6   8   8   PLD               ; Restore the original direct page before the trailing global updates.
80:BCE7   8   8   JSL $81808F
80:BCEB   8   8   JSR $D585
80:BCEE   8   8   RTS
```

### 80:BCF7

Set up the selector state before the first table patch.

```asm
; Source    M   X   Instruction       Interpretation
80:BCF7   8   8   LDA #$02
80:BCF9   8   8   STA $01           ; Next phase is 2.
80:BCFB   8   8   STZ $15
80:BCFD   8   8   STZ $1E
80:BCFF   8   8   STZ $0E
80:BD01   8   8   STZ $18
80:BD03   8   8   STZ $16
80:BD05   8   8   STZ $17
80:BD07   8   8   LDA #$07
80:BD09   8   8   STA $0F           ; Set local step seven. The immediate at $80:BDBA passes the same value.
80:BD0B   8   8   STZ $03
80:BD0D   8   8   STZ $14
80:BD0F   8   8   JSR $C13C         ; Prepare the completion mask and first channel.
80:BD12   8   8   JSR $C1FF         ; Initialize display controls.
80:BD15   8   8   LDA $1F7A
80:BD18   8   8   BNE $80:BD1F
80:BD1A   8   8   LDA #$01
80:BD1C   8   8   STA $1F7A         ; Use stage one if the current stage is zero.
80:BD1F   8   8   LDX $1E
80:BD21   8   8   BEQ $80:BD25
80:BD23   8   8   LDA #$09          ; A full completion mask selects destination nine.
80:BD25   8   8   STA $1D           ; Store the one-based destination.
80:BD27   8   8   DEC A
80:BD28   8   8   TAX
80:BD29   8   8   LDA $9B79,X
80:BD2C   8   8   STA $04
80:BD2E   8   8   LDA $9B82,X
80:BD31   8   8   STA $07           ; Use destination-indexed coordinates.
80:BD33   8   8   LDX #$40
80:BD35   8   8   LDY #$CA
80:BD37   8   8   JSL $828000
80:BD3B   8   8   LDY #$18
80:BD3D   8   8   JSL $828011
80:BD41   8   8   LDA #$04
80:BD43   8   8   STA $1F11
80:BD46   8   8   STA $1F12
80:BD49   8   8   REP #$20
80:BD4B  16   8   STZ $05
80:BD4D  16   8   STZ $08
80:BD4F  16   8   STZ $00B6
80:BD52  16   8   STZ $00B4
80:BD55  16   8   PHD               ; Save the selector page.
80:BD56  16   8   LDA #$0000
80:BD59  16   8   PHA
80:BD5A  16   8   PLD               ; Temporarily change D to zero for the global setup sequence.
80:BD5B  16   8   SEP #$20
80:BD5D   8   8   LDA #$20
80:BD5F   8   8   LDX $1E66
80:BD62   8   8   BEQ $80:BD66
80:BD64   8   8   LDA #$29
80:BD66   8   8   JSL $8087A2       ; Submit the mode-dependent request.
80:BD6A   8   8   LDY #$2E
80:BD6C   8   8   JSR $B301
80:BD6F   8   8   JSR $8100
80:BD72   8   8   LDY #$40
80:BD74   8   8   JSR $B301
80:BD77   8   8   JSR $8100
80:BD7A   8   8   LDY #$42
80:BD7C   8   8   JSR $B301
80:BD7F   8   8   JSR $8100
80:BD82   8   8   LDY #$20
80:BD84   8   8   JSR $B301
80:BD87   8   8   JSR $8100
80:BD8A   8   8   LDY #$24
80:BD8C   8   8   JSR $B301
80:BD8F   8   8   LDY #$68
80:BD91   8   8   JSL $808A7B
80:BD95   8   8   JSR $8100         ; The following PLD restores D before channel allocation.
```

### 80:BE4A

Link confirmation to the exit dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:BE4A   8   8   STZ $0A
80:BE4C   8   8   JSR $BF4C         ; Update the cursor.
80:BE4F   8   8   LDA $00AC
80:BE52   8   8   AND #$40
80:BE54   8   8   BNE $80:BE5D
80:BE56   8   8   LDA $00AC
80:BE59   8   8   AND #$80
80:BE5B   8   8   BEQ $80:BE60
80:BE5D   8   8   JSR $BFE8         ; Run the confirmation handler on the accepted button path.
80:BE60   8   8   JSR $C0C9
80:BE63   8   8   JSL $818000
80:BE67   8   8   RTS
```

### 80:C13C

Establish the separate channel at record zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C13C   8   8   STZ $0D
80:C13E   8   8   LDX #$0E
80:C140   8   8   LDA $1F88,X       ; Collect bit 6 from the eight weapon high bytes.
80:C143   8   8   AND #$40
80:C145   8   8   BEQ $80:C14F
80:C147   8   8   TXA
80:C148   8   8   LSR A
80:C149   8   8   TAY
80:C14A   8   8   LDA $9B8B,Y
80:C14D   8   8   TSB $0D           ; Build a permuted mask.
80:C14F   8   8   DEX
80:C150   8   8   DEX
80:C151   8   8   BPL $80:C140
80:C153   8   8   LDX #$00          ; Set X to zero.
80:C155   8   8   LDA $0AA1,X
80:C158   8   8   BEQ $80:C160
80:C15A   8   8   TXA
80:C15B   8   8   CLC
80:C15C   8   8   ADC #$07
80:C15E   8   8   BRA $80:C155      ; This branch retries with the same X. There is no TAX after the addition. Setup depends on the first header already being zero.
```

### 80:C160

Set the companion channel registers.

```asm
; Source    M   X   Instruction       Interpretation
80:C160   8   8   INC $0AA1         ; Activate the first record.
80:C163   8   8   LDA #$44
80:C165   8   8   STA $0AA2,X       ; Use indirect mode 4.
80:C168   8   8   LDA #$26
80:C16A   8   8   STA $0AA3,X       ; Start at B-bus offset $26.
80:C16D   8   8   LDA #$D2
80:C16F   8   8   STA $0AA4,X
80:C172   8   8   LDA #$0A
80:C174   8   8   STA $0AA5,X       ; The table address is $0AD2.
80:C177   8   8   LDA #$00
80:C179   8   8   STA $0AA6,X       ; Use bank $00 for the table.
80:C17C   8   8   LDA #$86
80:C17E   8   8   STA $0AA7,X       ; Use bank $86 for the indirect data.
80:C181   8   8   STZ $0B22         ; Clear the first staging count.
80:C184   8   8   LDA $0D
80:C186   8   8   CMP #$FF
80:C188   8   8   BNE $80:C18C
80:C18A   8   8   INC $1E           ; Eight completed flags set the fortress latch.
80:C18C   8   8   RTS
```

### 80:C1FF

Set the Stage Select display controls.

```asm
; Source    M   X   Instruction       Interpretation
80:C1FF   8   8   LDA #$17
80:C201   8   8   STA $00C0         ; The base mask $17 is temporarily replaced by $07 during both step sequences.
80:C204   8   8   STZ $00C1
80:C207   8   8   STZ $2123         ; Reset the window selection registers and their shadow bytes.
80:C20A   8   8   STZ $2124
80:C20D   8   8   STZ $00C6
80:C210   8   8   STZ $00C7
80:C213   8   8   LDA #$A0
80:C215   8   8   STA $2125         ; Write the object and color window selection.
80:C218   8   8   STA $00C8         ; Keep its shadow byte.
80:C21B   8   8   LDA #$10
80:C21D   8   8   STA $00C9
80:C220   8   8   LDA #$83
80:C222   8   8   STA $00CA
80:C225   8   8   LDA #$08
80:C227   8   8   STA $00CB
80:C22A   8   8   STA $00CC
80:C22D   8   8   STA $00CD         ; Finish initializing the three fixed-color components.
80:C230   8   8   RTS
```

### 80:C231

Select the companion-list modifier.

```asm
; Source    M   X   Instruction       Interpretation
80:C231   8   8   STZ $0E           ; Start with zero.
80:C233   8   8   LDA $03
80:C235   8   8   BNE $80:C249      ; Any nonzero page leaves the modifier clear.
80:C237   8   8   LDX $1D
80:C239   8   8   CPX #$09
80:C23B   8   8   BEQ $80:C249      ; Destination nine also leaves it clear.
80:C23D   8   8   DEX
80:C23E   8   8   LDA $9B8B,X
80:C241   8   8   AND $0D
80:C243   8   8   BEQ $80:C249      ; Only a matching completion bit sets the modifier.
80:C245   8   8   LDA #$10
80:C247   8   8   STA $0E           ; Add bit 4 to the two interior record offsets on the next refresh.
80:C249   8   8   RTS
```

### 80:81E3

Begin the display transfer and scan the high HDMA channel first.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; Widen indexes for setup. The display handler has D zero.
80:81E5   8  16   STZ $4300
80:81E8   8  16   STZ $4304
80:81EB   8  16   STZ $2102
80:81EE   8  16   STZ $2103
80:81F1   8  16   LDA #$04
80:81F3   8  16   STA $4301
80:81F6   8  16   LDY #$0700
80:81F9   8  16   STY $4302
80:81FC   8  16   LDY #$0220
80:81FF   8  16   STY $4305
80:8202   8  16   LDA #$01
80:8204   8  16   STA $420B         ; Run the first channel-zero transfer.
80:8207   8  16   LDA $A1
80:8209   8  16   BEQ $80:8226      ; A clear request skips the palette transfer.
80:820B   8  16   STZ $2121
80:820E   8  16   LDA #$22
80:8210   8  16   STA $4301
80:8213   8  16   LDY #$0300
80:8216   8  16   STY $4302         ; Use the work buffer changed by the exit pulse.
80:8219   8  16   LDY #$0200
80:821C   8  16   STY $4305         ; The length is 512 bytes.
80:821F   8  16   LDA #$01
80:8221   8  16   STA $420B
80:8224   8  16   STZ $A1           ; Clear the serviced request.
80:8226   8  16   LDA $B4
80:8228   8  16   STA $210D         ; Publish the paired scroll bytes before HDMA setup.
80:822B   8  16   LDA $B5
80:822D   8  16   STA $210D
80:8230   8  16   LDA $B6
80:8232   8  16   STA $210E
80:8235   8  16   LDA $B7
80:8237   8  16   STA $210E
80:823A   8  16   LDA $B8
80:823C   8  16   STA $210F
80:823F   8  16   LDA $B9
80:8241   8  16   STA $210F
80:8244   8  16   LDA $BA
80:8246   8  16   STA $2110
80:8249   8  16   LDA $BB
80:824B   8  16   STA $2110
80:824E   8  16   LDA $BC
80:8250   8  16   STA $2111
80:8253   8  16   LDA $BD
80:8255   8  16   STA $2111
80:8258   8  16   LDA $BE
80:825A   8  16   STA $2112
80:825D   8  16   LDA $BF
80:825F   8  16   STA $2112
80:8262   8  16   LDA $C9
80:8264   8  16   STA $2130         ; Update color control from shadow bytes.
80:8267   8  16   LDA $CA
80:8269   8  16   STA $2131
80:826C   8  16   LDA $CB
80:826E   8  16   ORA #$20
80:8270   8  16   STA $2132
80:8273   8  16   LDA $CC
80:8275   8  16   ORA #$40
80:8277   8  16   STA $2132
80:827A   8  16   LDA $CD
80:827C   8  16   ORA #$80
80:827E   8  16   STA $2132
80:8281   8  16   SEP #$30          ; Restore byte A and indexes for channel scanning.
80:8283   8   8   STZ $C3           ; Clear the outgoing mask.
80:8285   8   8   LDX #$00
80:8287   8   8   LDY #$70          ; Begin at channel seven, with its register block at $4370.
80:8289   8   8   LDA $0AA1,X
80:828C   8   8   BNE $80:8291      ; A nonzero status enters descriptor programming.
80:828E   8   8   CLC               ; An inactive channel contributes a zero bit.
80:828F   8   8   BRA $80:82B6
```

### 80:8291

Program channel registers and form the enable mask.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y       ; Payload byte one is DMAP.
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y       ; Byte two selects the destination on the B bus.
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y       ; Bytes three and four form the table address.
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y       ; Byte five selects the table bank.
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y       ; Byte six selects the indirect data bank.
80:82B5   8   8   SEC               ; An active record contributes a one bit.
80:82B6   8   8   ROL $C3           ; Shift the incoming carry into the channel mask.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Advance seven bytes through WRAM.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Hardware channel numbers descend while WRAM offsets increase.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289      ; Stop after channel one.
80:82C4   8   8   CLC
80:82C5   8   8   ROL $C3           ; Shift in zero for channel zero. With the first five records active and the rest empty the result is $F8.
80:82C7   8   8   RTS
```

### 80:83FC

Commit the channel mask and copy the companion staging area.

```asm
; Source    M   X   Instruction       Interpretation
80:83FC   8   8   LDA $0B9D
80:83FF   8   8   ORA $0BA0
80:8402   8   8   BNE $80:8421      ; If $0B9D or $0BA0 is nonzero this path skips transfer setup, HDMA enable and the staging copy.
80:8404   8   8   JSR $81E3         ; Populate the channel registers and $C3 mask.
80:8407   8   8   JSR $82C8         ; Run the second transfer service.
80:840A   8   8   LDA $C3
80:840C   8   8   STA $420C         ; Write $C3 to HDMAEN.
80:840F   8   8   BEQ $80:8421      ; A zero mask skips the copy.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22
80:8416  16  16   LDY #$0AD2
80:8419  16  16   LDA #$004F
80:841C  16  16   MVN $00,$00       ; Move 80 bytes from $00:0B22 to $00:0AD2. This publishes the companion list. The two WRAM lists in bank $7F are already live at their separate addresses.
80:841F  16  16   SEP #$30
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100         ; Write the shadow brightness and blanking control to $2100.
80:8426   8   8   BRA $80:844D
```

### 80:953F

Locate Stage Select in the major dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; Read the major byte from global direct page zero.
80:9541   8   8   JMP ($9544,X)     ; Use it as an even word displacement.
```

### 80:9550

Honor the first-visit gate.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3
80:9552   8   8   BNE $80:9576      ; Later visits directly re-enter the selector.
80:9554   8   8   INC $D3
80:9556   8   8   JSR $891B
80:9559   8   8   JSR $DB55
80:955C   8   8   JSR $8BCB
80:955F   8   8   JSR $8A45
80:9562   8   8   LDA $1F9B
80:9565   8   8   BNE $80:9576      ; Nonzero permits selection.
80:9567   8   8   STZ $1F7A
80:956A   8   8   STZ $1F99
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2           ; A first visit with a zero gate bypasses the entire transition.
80:9571   8   8   STZ $D3
80:9573   8   8   STZ $D4
80:9575   8   8   RTS
```

### 80:9576

Enter the selector in the same program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; Tail-jump to the direct-page setup.
```

### 80:844D

Publish the main-screen and sub-screen masks.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0           ; Read $C0 from global direct page zero.
80:844F   8   8   STA $212C         ; The $07 to $17 transition toggles the object-enable bit at $212C.
80:8452   8   8   LDA $C1
80:8454   8   8   STA $212D         ; Write the neighboring byte to $212D.
80:8457   8   8   RTS
```

### 80:83D9

Locate the NMI route that consumes the seven records.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; A nonzero override bypasses the normal state lookup.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200
80:83E5   8   8   LDX $0BA1         ; Read the even NMI offset.
80:83E8   8   8   JMP ($83EB,X)     ; Select a same-bank handler.
```

### 80:83F1

Begin the normal channel update.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Clear $0BA2 before the display gate.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207
80:83F9   8   8   STA $4209         ; The transfer check follows the timer writes.
```

### 80:BFE8

Select a confirmation handler.

```asm
; Source    M   X   Instruction       Interpretation
80:BFE8   8   8   LDA $07
80:BFEA   8   8   ASL A
80:BFEB   8   8   ASL A
80:BFEC   8   8   CLC
80:BFED   8   8   ADC $04           ; Form 4 times row plus column.
80:BFEF   8   8   ASL A             ; Double the cell index for sixteen program-bank words.
80:BFF0   8   8   TAX
80:BFF1   8   8   JMP ($BFF4,X)     ; Only an accepted destination reaches the phase-6 store.
```

### 80:C039

Confirm stage 1.

```asm
; Source    M   X   Instruction       Interpretation
80:C039   8   8   LDA #$01
80:C03B   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C03D

Confirm stage 8.

```asm
; Source    M   X   Instruction       Interpretation
80:C03D   8   8   LDA #$08
80:C03F   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C041

Confirm stage 3.

```asm
; Source    M   X   Instruction       Interpretation
80:C041   8   8   LDA #$03
80:C043   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C045

Confirm stage 4.

```asm
; Source    M   X   Instruction       Interpretation
80:C045   8   8   LDA #$04
80:C047   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C049

Confirm stage 5.

```asm
; Source    M   X   Instruction       Interpretation
80:C049   8   8   LDA #$05
80:C04B   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C04D

Confirm stage 7.

```asm
; Source    M   X   Instruction       Interpretation
80:C04D   8   8   LDA #$07
80:C04F   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C051

Confirm stage 6.

```asm
; Source    M   X   Instruction       Interpretation
80:C051   8   8   LDA #$06
80:C053   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C055

Confirm stage 2.

```asm
; Source    M   X   Instruction       Interpretation
80:C055   8   8   LDA #$02
80:C057   8   8   BRA $80:C059      ; Pass the selected stage in byte A to the shared commit.
```

### 80:C059

Commit the destination before starting the pulses.

```asm
; Source    M   X   Instruction       Interpretation
80:C059   8   8   STA $1F7A         ; Set the stage ID now.
80:C05C   8   8   INC $01
80:C05E   8   8   INC $01           ; Two increments take the selector from 4 to 6.
80:C060   8   8   STZ $02           ; Reset the exit offset to zero. The next exit dispatch arms the four-update countdown.
80:C062   8   8   INC $15           ; Increment the confirmation marker.
80:C064   8   8   RTS
```

### 80:C014

Change to page zero without starting the exit timer.

```asm
; Source    M   X   Instruction       Interpretation
80:C014   8   8   LDA #$00
80:C016   8   8   CMP $03
80:C018   8   8   BEQ $80:C038      ; Return immediately when already on that page.
80:C01A   8   8   JSR $C24A         ; Issue the paired page requests.
80:C01D   8   8   JSR $8100
80:C020   8   8   LDY #$14
80:C022   8   8   JSL $808BE4
80:C026   8   8   LDY #$CE
80:C028   8   8   JSL $828011
80:C02C   8   8   LDA #$27
80:C02E   8   8   JSL $8088CD
80:C032   8   8   LDA #$01
80:C034   8   8   STA $1D           ; Seed destination one for future center-cell confirmation.
80:C036   8   8   INC $18
80:C038   8   8   RTS
```

### 80:C065

Change to page two.

```asm
; Source    M   X   Instruction       Interpretation
80:C065   8   8   LDA #$02
80:C067   8   8   CMP $03
80:C069   8   8   BEQ $80:C08A      ; An unchanged page takes no transition.
80:C06B   8   8   JSR $C24A         ; Update page state.
80:C06E   8   8   JSR $8100
80:C071   8   8   LDY #$10
80:C073   8   8   JSL $808BE4
80:C077   8   8   REP #$10
80:C079   8  16   LDY #$0190        ; A word Y argument here is local to the page request.
80:C07C   8  16   JSL $828011
80:C080   8  16   SEP #$10          ; Restore byte indexes before returning.
80:C082   8   8   LDA #$27
80:C084   8   8   JSL $8088CD
80:C088   8   8   INC $18
80:C08A   8   8   RTS
```

### 80:C08B

Use the cached destination on the four center cells.

```asm
; Source    M   X   Instruction       Interpretation
80:C08B   8   8   LDA $03
80:C08D   8   8   BNE $80:C097      ; A nonzero page bypasses stage commit.
80:C08F   8   8   LDA $1D
80:C091   8   8   CMP #$09
80:C093   8   8   BEQ $80:C0BB      ; Destination nine still needs fortress permission.
80:C095   8   8   BRA $80:C059      ; Other cached values take the common commit.
```

### 80:C097

Return without committing a destination.

```asm
; Source    M   X   Instruction       Interpretation
80:C097   8   8   CMP #$06
80:C099   8   8   BNE $80:C09F
80:C09B   8   8   LDA #$FF          ; Even the special page-six case returns without incrementing phase.
80:C09D   8   8   BNE $80:C09F
80:C09F   8   8   RTS
```

### 80:C0A0

Change to page four.

```asm
; Source    M   X   Instruction       Interpretation
80:C0A0   8   8   LDA #$04
80:C0A2   8   8   CMP $03
80:C0A4   8   8   BEQ $80:C0BA      ; Ignore a repeated page selection.
80:C0A6   8   8   JSR $C24A         ; Update page state without touching the step.
80:C0A9   8   8   JSR $8100
80:C0AC   8   8   LDY #$12
80:C0AE   8   8   JSL $808BE4
80:C0B2   8   8   LDA #$27
80:C0B4   8   8   JSL $8088CD
80:C0B8   8   8   INC $18
80:C0BA   8   8   RTS
```

### 80:C0BB

Gate fortress confirmation.

```asm
; Source    M   X   Instruction       Interpretation
80:C0BB   8   8   LDA $1E
80:C0BD   8   8   BEQ $80:C0C8      ; A clear latch returns in the input phase.
80:C0BF   8   8   LDA $1F7B
80:C0C2   8   8   CLC
80:C0C3   8   8   ADC #$09          ; Add nine to the fortress index.
80:C0C5   8   8   JMP $C059         ; Commit the sum and enter exit phase 6.
```

### 80:C0C8

Reject the locked fortress.

```asm
; Source    M   X   Instruction       Interpretation
80:C0C8   8   8   RTS               ; No change to the step or countdown.
```

### 80:C24A

Publish a page change independently of the transition index.

```asm
; Source    M   X   Instruction       Interpretation
80:C24A   8   8   PHA
80:C24B   8   8   LDA $03
80:C24D   8   8   STA $14           ; Preserve the previous page.
80:C24F   8   8   INC A
80:C250   8   8   ASL A
80:C251   8   8   TAY
80:C252   8   8   JSL $808BE4       ; Request the previous-page update.
80:C256   8   8   PLA
80:C257   8   8   STA $03           ; Store the incoming page.
80:C259   8   8   ASL A
80:C25A   8   8   TAY
80:C25B   8   8   JSL $808BE4       ; Request the incoming-page update.
80:C25F   8   8   STZ $16
80:C261   8   8   RTS
```

### 80:8168

Confirm the direct page and bank at display dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Normalize both widths and clear decimal mode before saving registers. The interrupted widths are immaterial to REP.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Set D to zero.
80:8173  16  16   PHK
80:8174  16  16   PLB               ; Use program bank $80 as DB for low WRAM and hardware registers.
80:8175  16  16   SEP #$30          ; Set byte widths.
80:8177   8   8   STZ $1E08
80:817A   8   8   INC $0B9E
80:817D   8   8   LDA $4210
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100
80:8185   8   8   JSR $83D9         ; Enter the display handler that consumes the shadow records.
```

### 80:8100

Identify the scheduler yield after the extra opening call.

```asm
; Source    M   X   Instruction       Interpretation
80:8100   8   8   PHX               ; Save the caller indexes and status.
80:8101   8   8   PHY
80:8102   8   8   PHP
80:8103   8   8   REP #$20
80:8105  16   8   SEP #$10
80:8107  16   8   LDA #$0102        ; The fixed scheduling word $0102 replaces A from the HDMA patch.
80:810A  16   8   BRA $80:8116      ; Skip the alternate request constructor.
```

### 80:8116

Publish the task request.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0
80:8118  16   8   STA $30,X         ; Store the scheduling word.
80:811A  16   8   TSC
80:811B  16   8   STA $34,X         ; Save the stack pointer for resumption.
80:811D  16   8   SEP #$30
80:811F   8   8   BRA $80:80B9      ; Continue in the common task scheduler. The patched addresses persist in WRAM across the yield.
```

### 80:80B9

Rejoin the scheduler after yielding.

```asm
; Source    M   X   Instruction       Interpretation
80:80B9   8   8   TXA               ; Advance by one task record.
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60          ; Check the special task boundary.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Demos/X1StageOpening.cs`
- `XSharp.Tests/NativeStageExitTests.cs`

## Open questions

- Static analysis of X1 USA 1.0 SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The branches and data writes were inspected without emulation or visual output.
- Timing is expressed in selector visits. After initial step seven, visits 3 through 21 in multiples of three install steps six through zero. Visit 24 removes the four records. Counting from the exit initialization, four pulse pairs take 20 further visits, the pause takes 24, and the upward sequence takes 24 more. The commit changes the destination earlier. Scheduler yields and display gating preclude inferring wall time from these counts.
- The address calculation assumes binary arithmetic. For k = 0 through 7 the first set of words is $9EA2, $9EC2, $9EE2, $9F02, $9F22, $9F42, $9F62, $9F82. The second set is $9FA2, $9FB2, $9FC2, $9FD2, $9FE2, $9FF2, $A002, $A012. No indirect payload was reconstructed.
- The constructor provides no explicit full-queue return. Its byte search can reach offset $31 beyond the seven records consumed by the normal hardware route. The reviewed initialization expects cleared slots. No runtime saturation or stale channel state was established.
- CampaignGameManager.OnNativePauseMenuExit directly loads a configured StageSelectionLevelId. X1StageOpening handles pre-game setup. Neither reviewed method demonstrates this selector-specific countdown, four-channel lifecycle or mask timing. NativeStageExitTests cover stage exit policy. There was no live comparison with a managed selector.
