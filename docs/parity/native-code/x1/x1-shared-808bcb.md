# X1 — Seven-channel HDMA reset, pause backup and deferred reactivation

X1 USA 1.0 (header $00, headerless SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1). The eight sampled JSR instructions use program bank $80 and the little-endian word $8BCB. The byte-mode service has no register parameters. It clears the seven enable bytes at $0AA1 + 7*i, then writes zero directly to HDMAEN. All six payload bytes per record survive. The cached mask at $00C3 and the channel registers also survive. No instruction changes A, X, Y, D, DBR or any status bit, including carry. An ordinary eligible NMI rebuilds the mask from the flags. Its alternate offset $04 can rebuild the mask without writing HDMAEN. The pause helper instead saves 49 bytes, clears both flag and mode, then later restores the bytes without directly enabling HDMA. XSharp X1PauseMenuRaster selects a direct table by cursor. Its SnesHdmaTable decoder repeats the last value on a zero line descriptor. That terminator is distinct from clearing a channel flag. NativePauseMenuVideo queues views and its extra cursor delay is X2-specific. These interfaces do not model this seven-record reset.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0AA1 | 49 | Seven records through $0AD1. Offset 7*i serves channel 7-i for i=0..6. Pause backs up and restores all 49 bytes. | `80:8BCB`, `80:8BDD`, `80:C971`, `80:C97B`, `80:C9A1`, `80:C9A8` |
| HDMA record $0AA1 + 7*i | +$00 | 1 | Any nonzero byte requests a channel. The reset unrolls seven byte stores. One-slot release at $A152 leaves every other record alone. | `80:8BCB`, `80:8BCE`, `80:8BD1`, `80:8BD4`, `80:8BD7`, `80:8BDA`, `80:8BDD`, `80:8289`, `80:C155`, `80:C160`, `80:A4E1`, `80:A4EF`, `80:A152`, `80:C4A0` |
| HDMA record $0AA1 + 7*i | +$01 | 1 | DMAP mode and control. Survives $8BCB, but the pause word stores clear it. Values here include $44 indirect and $01 direct. | `80:8291`, `80:C97F`, `80:C991`, `80:C165`, `80:C4A5`, `80:A4F4` |
| HDMA record $0AA1 + 7*i | +$02 | 1 | Destination offset added to $2100. Examples use $26 and $32. | `80:8297`, `80:C16A`, `80:C4AA`, `80:A4F9` |
| HDMA record $0AA1 + 7*i | +$03 | 2 | Table address in little-endian order. A word update can change it without disturbing the bank. | `80:829D`, `80:82A3`, `80:C16F`, `80:C174`, `80:C78F`, `80:A51A` |
| HDMA record $0AA1 + 7*i | +$05 | 1 | Table bank. Combined with the address this gives $00:0AD2 for the selector and a bank-$86 table for pause. | `80:82A9`, `80:C179`, `80:C796`, `80:A508` |
| HDMA record $0AA1 + 7*i | +$06 | 1 | Indirect bank programmed at channel register offset seven. The direct records populate it as well. | `80:82AF`, `80:C17E`, `80:C799`, `80:A50B` |
| Low WRAM | $00C3 | 1 | Software mask. Bit 7-i represents record i. Bit 0 is forced low. Rebuilt with NMI D=0, distinct from the immediately written register. | `80:8C94`, `80:8C96`, `80:8283`, `80:82B6`, `80:82C5`, `80:840A` |
| SNES I/O mirror | $420C | 1 | HDMAEN. Startup, common reset and pause disable write zero directly. The ordinary eligible NMI writes the reconstructed mask. | `80:800A`, `80:8BE0`, `80:C996`, `80:840C` |
| SNES I/O mirror | $43n0 | 8 | For n=7..1 the active path writes offsets 0,1,2,3,4,7 in this register window. It skips inactive channels. | `80:8294`, `80:829A`, `80:82A0`, `80:82A6`, `80:82AC`, `80:82B2` |
| Low WRAM | $0B22 | 80 | Staging region. A nonzero published mask copies through $0B71 without changing the preceding descriptor array. | `80:8413`, `80:841C`, `80:C181` |
| Low WRAM | $0AD2 | 80 | Live region through $0B21. The selector points at its base. Other records may point to ROM. | `80:8416`, `80:841C`, `80:C16F`, `80:C174` |
| Low WRAM | $0B9D | 1 | Pending task pass. Nonzero bypasses the ordinary display work. | `80:80A1`, `80:80C6`, `80:80CC`, `80:83FC` |
| Low WRAM | $0BA0 | 1 | Second pending byte ORed with $0B9D. | `80:83FF`, `80:8402` |
| Low WRAM | $0BA1 | 1 | Even offset into the NMI table unless the override is nonzero. | `80:83E5`, `80:9D6D`, `80:8C91` |
| Low WRAM | $0BA5 | 1 | A nonzero override forces offset four, bypassing the ordinary HDMAEN publication. | `80:83DB`, `80:83DE` |
| Low WRAM | $00A2 | 1 | Separate fixed-source clear request bits. $8A45 sets bits zero through two. | `80:8A4A` |
| Low WRAM | $00D2 | 1 | Major route byte offset used by the bank-$80 dispatch. | `80:953F`, `80:956F`, `80:9DAD` |
| Low WRAM | $00D3 | 1 | A nonzero substate skips the first-entry reset on route zero. | `80:9550`, `80:9554`, `80:9571`, `80:9DAF` |
| Low WRAM | $0B9B | 1 | Scheduler pass counter. Phase four selects counts divisible by four. | `80:80A6`, `80:A13A`, `80:A13D` |
| Scene D=$1E48 | +$01 | 1 | Even phase offset. The local scene uses $A08B, while the separate selector uses $BCEF. | `80:A049`, `80:A0A6`, `80:A124`, `80:A14E`, `80:BCDE` |
| Scene D=$1E48 | +$12 | 1 | Zero-based position. The active phase consumes 20 pointer words. The twentieth write immediately precedes release. | `80:A12E`, `80:A144`, `80:A146`, `80:A50F` |
| Scene D=$1E48 | +$13 | 1 | Descriptor offset in bytes, reused to update the pointer and release the slot. | `80:A4ED`, `80:A518`, `80:A150` |
| Pause D=$1EC8 | +$01 | 1 | Pause offset in $C44C. Entry zero snapshots the descriptor array and exit six restores it. | `80:C442`, `80:C56B` |
| Pause D=$1EC8 | +$0A | 1 | Logical cursor at $1ED2. The lookup doubles this byte for a word index into $86:A03F. | `80:C49E`, `80:C786`, `80:C78C` |
| WRAM bank $7F | $B600 | 49 | Pause backup through $B630. The inverse MVN restores exactly the original seven records, excluding the live table and $C3. | `80:C974`, `80:C97B`, `80:C99E`, `80:C9A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8004` | `07 80 80` | encoded | `80:8007` | `00:8003` | Reset changes the program bank before normal task dispatch. |
| `80:8A46` | `4F 8A` | `80` | `80:8A4F` | `80:8A45` | Prepare the staging area after disabling HDMA. |
| `80:8A4D` | `00 81` | `80` | `80:8100` | `80:8A4C` | Tail jump to the one-pass wait preserves the original return frame. |
| `80:9544` | `50 95` | `80` | `80:9550` | `80:9541` | Offset $00 handles the stage-selection gate and its first-entry latch. |
| `80:954E` | `6A 9D` | `80` | `80:9D6A` | `80:9541` | Offset $0A performs two resets with a separate load and wait between them. |
| `80:9577` | `D1 BC` | `80` | `80:BCD1` | `80:9576` | Enter the selector, whose initialization can claim the first cleared record. |
| `80:BCEF` | `F7 BC` | `80` | `80:BCF7` | `80:BCE0` | Phase zero initializes the selector state before assigning the display channel. |
| `80:BD10` | `3C C1` | `80` | `80:C13C` | `80:BD0F` | Selector channel setup follows the first-entry reset. |
| `80:955D` | `CB 8B` | `80` | `80:8BCB` | `80:955C` | First entry at stage route zero. |
| `80:9937` | `CB 8B` | `80` | `80:8BCB` | `80:9936` | Checkpoint transition. |
| `80:9B78` | `CB 8B` | `80` | `80:8BCB` | `80:9B77` | Life-cycle exit before a tail jump. |
| `80:9BE6` | `CB 8B` | `80` | `80:8BCB` | `80:9BE5` | First reset on the victory branch. |
| `80:9BFA` | `CB 8B` | `80` | `80:8BCB` | `80:9BF9` | Second reset after the victory branch rejoins. |
| `80:9C4B` | `CB 8B` | `80` | `80:8BCB` | `80:9C4A` | Further victory transition. |
| `80:9D7C` | `CB 8B` | `80` | `80:8BCB` | `80:9D7B` | First reset on route $0A, without $DB55. |
| `80:9DA0` | `CB 8B` | `80` | `80:8BCB` | `80:9D9F` | Second reset on route $0A, after $DB55. |
| `80:9557` | `1B 89` | `80` | `80:891B` | `80:9556` | M8 display defaults precede the work clear. |
| `80:955A` | `55 DB` | `80` | `80:DB55` | `80:9559` | Clear only the separate work region and restore P and DBR. |
| `80:9560` | `45 8A` | `80` | `80:8A45` | `80:955F` | Schedule staging and a wait. |
| `80:9B7B` | `45 8A` | `80` | `80:8A45` | `80:9B7A` | Tail entry following the reset. |
| `80:993F` | `11 80 82` | encoded | `82:8011` | `80:993E` | Checkpoint path uses the long zero-offset entry. |
| `80:9D83` | `00 80 82` | encoded | `82:8000` | `80:9D82` | Long entry using low X. |
| `80:9D89` | `11 80 82` | encoded | `82:8011` | `80:9D88` | Long entry bypassing the X-dependent prefix. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Hardware NMI enters a bank-$80 handler through this long jump. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | NMI display dispatch selects whether the rebuilt mask will be published. |
| `80:83EB` | `F1 83` | `80` | `80:83F1` | `80:83E8` | Offset 0 selects normal timing and conditional HDMA publication. |
| `80:83ED` | `28 84` | `80` | `80:8428` | `80:83E8` | Offset 2 selects alternate timing with the same conditional publication. |
| `80:83EF` | `58 84` | `80` | `80:8458` | `80:83E8` | Offset 4 selects unconditional record setup without the ordinary HDMAEN store. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Display setup ends in the descriptor walk beginning at $80:8281. |
| `80:8459` | `E3 81` | `80` | `80:81E3` | `80:8458` | Display setup ends in the descriptor walk beginning at $80:8281. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Service the transfer queues before the ordinary mask write. |
| `80:C44C` | `54 C4` | `80` | `80:C454` | `80:C444` | Offset zero enters the pause save path. |
| `80:C452` | `03 C5` | `80` | `80:C503` | `80:C444` | Offset six enters the pause exit path. |
| `80:C485` | `6E C9` | `80` | `80:C96E` | `80:C484` | Pause-specific save and disable. This is a separate routine from $8BCB. |
| `80:C4AE` | `86 C7` | `80` | `80:C786` | `80:C4AD` | Initialize the reused slot with the current cursor table. |
| `80:C508` | `7F 88 80` | encoded | `80:887F` | `80:C507` | Full long operand in the exit prologue. Its separate operation is outside this review. |
| `80:C570` | `9B C9` | `80` | `80:C99B` | `80:C56F` | Restore the seven descriptors saved during pause entry. |
| `80:8CA9` | `CB 8B` | `80` | `80:8BCB` | `80:8CA8` | The mask shadow has its own explicit stores in this caller. |
| `80:9350` | `1D EA` | `80` | `80:EA1D` | `80:934F` | The callee forces D zero and byte widths. |
| `80:EA2B` | `CB 8B` | `80` | `80:8BCB` | `80:EA2A` | Post-wait use of the same short reset. |
| `80:A08B` | `99 A0` | `80` | `80:A099` | `80:A04B` | Offset 0 selects the reset phase using nonzero D. |
| `80:A08D` | `01 A1` | `80` | `80:A101` | `80:A04B` | Offset 2 selects the countdown before allocation. |
| `80:A08F` | `3A A1` | `80` | `80:A13A` | `80:A04B` | Offset 4 selects the gated descriptor update. |
| `80:A091` | `65 A1` | `80` | `80:A165` | `80:A04B` | Offset 6 selects the later countdown after releasing the channel. |
| `80:A07D` | `CB 8B` | `80` | `80:8BCB` | `80:A07C` | Reset again at scene exit with D zero. |
| `80:A09D` | `CB 8B` | `80` | `80:8BCB` | `80:A09C` | With D=$1E48 the helper still disables the global records. |
| `80:A113` | `11 80 82` | encoded | `82:8011` | `80:A112` | Same resource entry, this time with M16/X16 saved at PHP. |
| `80:A11D` | `11 80 82` | encoded | `82:8011` | `80:A11C` | Final request before the slot allocation, also M16/X16 on entry. |
| `80:A131` | `DF A4` | `80` | `80:A4DF` | `80:A130` | Channel allocation uses the local page for its returned slot offset. |
| `80:A142` | `0F A5` | `80` | `80:A50F` | `80:A141` | Update the selected record with a word lookup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8BCB

Disable every managed HDMA channel in the caller data bank. All eight stores use M8 in the reviewed calls.

```asm
; Source    M   X   Instruction       Interpretation
80:8BCB   8   8   STZ $0AA1         ; Clear channel 7 active byte. There is no mode prologue, direct-page dependency or index use.
80:8BCE   8   8   STZ $0AA8         ; Disable channel 6. The seven-byte stride skips all six payload fields.
80:8BD1   8   8   STZ $0AAF         ; Disable channel 5.
80:8BD4   8   8   STZ $0AB6         ; Disable channel 4.
80:8BD7   8   8   STZ $0ABD         ; Disable channel 3.
80:8BDA   8   8   STZ $0AC4         ; Disable channel 2.
80:8BDD   8   8   STZ $0ACB         ; Disable channel 1. The final payload extends through $0AD1.
80:8BE0   8   8   STZ $420C         ; Write zero to HDMAEN, also clearing hardware bit 0. Leave $00C3, $43x0..$43x7 and $420D alone.
80:8BE3   8   8   RTS               ; Short return. STZ preserves flags, so neither carry nor Z reports completion.
```

### 00:8000

Reset starts in bank zero. The hardware vector at $00:FFFC holds $8000.

```asm
; Source    M   X   Instruction       Interpretation
00:8000   8   8   SEI               ; Enter with byte widths.
00:8001   8   8   CLC               ; Supply E=0 through the exchange.
00:8002   8   8   XCE               ; Enter native mode with the widths still set to eight.
```

### 00:8003

Resolve the high-bank program address independently of DBR.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   JML $808007       ; Enter PBR $80 through a full long jump from the bank-zero mirror.
```

### 80:8007

Startup disables HDMA before the usual data bank is installed.

```asm
; Source    M   X   Instruction       Interpretation
80:8007   8   8   STZ $4200         ; Mask interrupt enables at startup.
80:800A   8   8   STZ $420C         ; Disable HDMA directly, without the seven descriptor stores.
80:800D   8   8   STZ $420B         ; Clear general DMA separately.
80:8010   8   8   LDA #$00
80:8012   8   8   STA $7EFFFF       ; Clear the last byte of bank $7E via long addressing.
80:8016   8   8   LDA #$01
80:8018   8   8   STA $420D         ; Select fast ROM access. The M8 store at $8BE0 does not touch this adjacent register.
80:801B   8   8   LDA #$86          ; Use $86 for bank-relative data. $06 mirrors that ROM in this image.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; DBR now selects a bank with both low WRAM and I/O mirrors.
```

### 80:DB55

Resolve the width and DBR seen by the following short reset call.

```asm
; Source    M   X   Instruction       Interpretation
80:DB55   8   8   PHB               ; Preserve the task data bank.
80:DB56   8   8   PHP               ; Save caller flags including both widths.
80:DB57   8   8   SEP #$30          ; Push the following bank value as one byte.
80:DB59   8   8   LDA #$00
80:DB5B   8   8   PHA
80:DB5C   8   8   PLB               ; Select bank $00 for the separate clear.
80:DB5D   8   8   REP #$30          ; Use word stores and 16-bit counters.
80:DB5F  16  16   LDX #$0BA8
80:DB62  16  16   LDY #$09D1
80:DB65  16  16   STZ $0000,X       ; Clear $09D1 words at $0BA8..$1F49, outside all HDMA records.
80:DB68  16  16   INX
80:DB69  16  16   INX
80:DB6A  16  16   DEY
80:DB6B  16  16   BNE $80:DB65      ; Repeat at two-byte stride until Y reaches zero.
80:DB6D  16  16   PLP               ; Restore caller P, including M8/X8 for these paths.
```

### 80:DB6E

Byte-mode continuation for the reviewed callers.

```asm
; Source    M   X   Instruction       Interpretation
80:DB6E   8   8   PLB               ; Restore DBR. PLB sets N and Z and leaves carry unchanged.
80:DB6F   8   8   RTS               ; Index contents have been consumed. The subsequent $8BCB needs neither index.
```

### 80:8926

Width anchor inside the display defaults helper called before reset.

```asm
; Source    M   X   Instruction       Interpretation
80:8926   8   8   REP #$20          ; Use word stores for scroll pairs.
80:8928  16   8   STZ $B4           ; Clear the first horizontal scroll word.
80:892A  16   8   STZ $B6           ; Clear the paired vertical word.
80:892C  16   8   STZ $B8           ; Reset the second pair.
80:892E  16   8   STZ $BA           ; Reset its vertical word.
80:8930  16   8   STZ $BC           ; Reset the third pair.
80:8932  16   8   STZ $BE           ; Reset its vertical word.
80:8934  16   8   SEP #$20          ; Return to byte A. No index width change here.
```

### 80:8964

Display defaults finish with byte masks.

```asm
; Source    M   X   Instruction       Interpretation
80:8964   8   8   LDA #$17          ; The immediate takes one byte after $8934.
80:8966   8   8   STA $212C         ; Write main-screen enables.
80:8969   8   8   STA $00C0         ; Mirror the main-screen value.
80:896C   8   8   STZ $212D         ; Disable subscreen layers.
80:896F   8   8   STZ $00C1         ; Mirror that change.
80:8972   8   8   RTS               ; M8 reaches the next reset step.
```

### 80:8A45

Common successor performs other display work and yields.

```asm
; Source    M   X   Instruction       Interpretation
80:8A45   8   8   JSR $8A4F         ; Reset the OAM staging coordinates and high bytes via a separate short call.
80:8A48   8   8   LDA #$07          ; Select three fixed-source clear requests.
80:8A4A   8   8   TSB $A2           ; OR bits 0..2 into $A2. This is a distinct queue from $C3.
80:8A4C   8   8   JMP $8100         ; Tail-enter the scheduler wait. After resumption the caller continues past its own JSR.
```

### 80:8A4F

The successor uses byte X wrap to traverse 64 offsets in each of two pages.

```asm
; Source    M   X   Instruction       Interpretation
80:8A4F   8   8   LDX #$00          ; Start at offset zero.
80:8A51   8   8   LDA #$E0
80:8A53   8   8   STA $0701,X       ; Place the Y coordinate at $E0 in the first page.
80:8A56   8   8   STA $0801,X       ; Also update the corresponding coordinate in the next page.
80:8A59   8   8   DEX
80:8A5A   8   8   DEX
80:8A5B   8   8   DEX
80:8A5C   8   8   DEX
80:8A5D   8   8   BNE $80:8A53      ; Descend by four modulo 256 until X returns to zero.
80:8A5F   8   8   LDX #$1F
80:8A61   8   8   STZ $0900,X       ; Clear the high table from $091F back through $0900.
80:8A64   8   8   DEX
80:8A65   8   8   BPL $80:8A61      ; End after the decrement to $FF.
80:8A67   8   8   STZ $E4           ; Reset the first staging cursor.
80:8A69   8   8   STZ $E5           ; Reset the second staging cursor.
80:8A6B   8   8   RTS               ; Return to the request setup with M8/X8.
```

### 80:8100

The scheduler entry used by the reset successor.

```asm
; Source    M   X   Instruction       Interpretation
80:8100   8   8   PHX               ; Save the byte indices in the reviewed context.
80:8101   8   8   PHY
80:8102   8   8   PHP               ; Save P for the eventual task resume.
80:8103   8   8   REP #$20          ; Build one status and delay word.
80:8105  16   8   SEP #$10          ; Keep the task offset in a byte index.
80:8107  16   8   LDA #$0102        ; State $02 and delay $01 occupy consecutive bytes.
80:810A  16   8   BRA $80:8116      ; Enter the shared scheduler save path.
```

### 80:8116

Save the yielding task before considering another one.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Read the active task offset.
80:8118  16   8   STA $30,X         ; Set status and delay together.
80:811A  16   8   TSC               ; Read the current stack pointer.
80:811B  16   8   STA $34,X         ; Save the stack pointer for this task.
80:811D  16   8   SEP #$30          ; The scheduler scans in byte mode.
80:811F   8   8   BRA $80:80B9      ; Advance to the next task offset at $80:80B9.
```

### 80:80B9

Step between task records.

```asm
; Source    M   X   Instruction       Interpretation
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10          ; Advance by the $10-byte record stride.
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; Handle offset $60 separately.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB      ; Continue at the status check for earlier tasks.
80:80C6   8   8   STZ $0B9D         ; Release the pending pass after the last task.
80:80C9   8   8   JMP $8099         ; Return to the pass wait.
```

### 80:80CC

The final task receives a distinct status check.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D         ; Release the scheduler flag before processing the final slot.
80:80CF   8   8   LDA $30,X
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA      ; Status one starts a new task at $80:80DA.
80:80D5   8   8   BCS $80:80E9      ; Higher states go to the saved context path.
80:80D7   8   8   JMP $8099         ; An inactive final slot returns to the scheduler wait.
```

### 80:8099

A waiting task can resume when its one-pass countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
80:8099   8   8   REP #$10          ; Rebuild the scheduler stack using word X.
80:809B   8  16   LDX #$02FF
80:809E   8  16   TXS
80:809F   8  16   SEP #$30          ; Test pending work in byte mode.
80:80A1   8   8   LDA $0B9D
80:80A4   8   8   BEQ $80:80A1      ; Remain here until a pending pass exists.
80:80A6   8   8   INC $0B9B         ; Advance the scheduler counter used by the selective HDMA update below.
80:80A9   8   8   LDX #$00
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; State one starts a task at $80:80DA.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; Only state two has the ordinary countdown.
80:80B5   8   8   DEC $31,X         ; Decrement the delay byte.
80:80B7   8   8   BEQ $80:80E9      ; Resume the saved context when delay becomes zero.
```

### 80:80DA

Distinguish first entry from resume.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0           ; Make this the active task.
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Set status three.
80:80E0   8   8   LDA $37,X
80:80E2   8   8   XBA
80:80E3   8   8   LDA $36,X
80:80E5   8   8   TCS               ; Install the first-entry stack.
80:80E6   8   8   JMP ($0032,X)     ; Read the dynamic task entry from $0032 plus slot offset. This is outside the ROM pointer list.
```

### 80:80E9

Recover the saved status before pulling the indices.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0           ; Set the active task offset.
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X         ; Mark the task running.
80:80EF   8   8   REP #$30          ; Read a word stack pointer.
80:80F1  16  16   LDA $34,X
80:80F3  16  16   TCS               ; Switch to the saved task stack.
80:80F4  16  16   PLP               ; Restore the saved widths. The $8A45 path saved byte indices.
```

### 80:80F5

Caller-specific M8/X8 resume.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5   8   8   PLY               ; Pull Y at its saved width.
80:80F6   8   8   PLX               ; Pull X at its saved width.
80:80F7   8   8   RTS               ; Return to the short-call continuation.
```

### 80:953F

Main stage state selects the route that performs the reset just once on fresh entry.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2           ; With D zero, read a byte offset, already even.
80:9541   8   8   JMP ($9544,X)     ; Index program-bank words directly. $00 and $0A lead to two reset paths.
```

### 80:9550

A zero $D3 permits the reset. Stage selection can consume the freshly cleared first descriptor.

```asm
; Source    M   X   Instruction       Interpretation
80:9550   8   8   LDX $D3           ; Read the route substate in byte X.
80:9552   8   8   BNE $80:9576      ; Skip all four helpers when the substate is nonzero.
80:9554   8   8   INC $D3           ; Latch first entry before yielding.
80:9556   8   8   JSR $891B         ; Restore display defaults, ending with M8.
80:9559   8   8   JSR $DB55         ; Clear another WRAM range and restore task DBR.
80:955C   8   8   JSR $8BCB         ; Reset all seven HDMA flags and hardware enables. The short operand is $8BCB in PBR $80.
80:955F   8   8   JSR $8A45         ; Prepare staging and yield. The next condition comes from a fresh load.
80:9562   8   8   LDA $1F9B         ; Read the route gate after resumption.
80:9565   8   8   BNE $80:9576      ; Enter the selector with a nonzero gate.
80:9567   8   8   STZ $1F7A         ; Otherwise clear the stage number.
80:956A   8   8   STZ $1F99         ; Clear its auxiliary byte.
80:956D   8   8   LDA #$02
80:956F   8   8   STA $D2           ; Choose route offset two.
80:9571   8   8   STZ $D3           ; Clear the route substate.
80:9573   8   8   STZ $D4           ; Clear the lower phase byte.
80:9575   8   8   RTS
```

### 80:9576

Both selector conditions share a tail jump.

```asm
; Source    M   X   Instruction       Interpretation
80:9576   8   8   JMP $BCD1         ; Enter the selector without adding a return frame.
```

### 80:BCD1

Resolve the direct page before the stage-selection phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:BCD1   8   8   PHD               ; Preserve the task direct page.
80:BCD2   8   8   PEA $1E48
80:BCD5   8   8   PLD               ; Set D to $1E48.
80:BCD6   8   8   LDA $04
80:BCD8   8   8   STA $22           ; Save the prior column.
80:BCDA   8   8   LDA $07
80:BCDC   8   8   STA $24           ; Save the prior row.
80:BCDE   8   8   LDX $01           ; Read the phase offset in byte X.
80:BCE0   8   8   JSR ($BCEF,X)     ; Select the phase by program-bank word.
```

### 80:BCF7

Setup calls the descriptor writer under the selector direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:BCF7   8   8   LDA #$02
80:BCF9   8   8   STA $01           ; Set next phase offset two.
80:BCFB   8   8   STZ $15           ; Reset confirmation.
80:BCFD   8   8   STZ $1E           ; Clear the completion latch.
80:BCFF   8   8   STZ $0E           ; Clear local state.
80:BD01   8   8   STZ $18           ; Clear local state.
80:BD03   8   8   STZ $16           ; Initialize the operation bytes.
80:BD05   8   8   STZ $17           ; Clear the paired operation byte.
80:BD07   8   8   LDA #$07
80:BD09   8   8   STA $0F           ; Initialize the local countdown.
80:BD0B   8   8   STZ $03           ; Clear phase detail.
80:BD0D   8   8   STZ $14           ; Clear the local record byte.
80:BD0F   8   8   JSR $C13C         ; Compute the stage mask and install the first indirect channel.
```

### 80:C13C

First-slot test in the selector. The occupied retry does not assign its computed offset to X.

```asm
; Source    M   X   Instruction       Interpretation
80:C13C   8   8   STZ $0D           ; Start an empty completion mask.
80:C13E   8   8   LDX #$0E
80:C140   8   8   LDA $1F88,X       ; Examine eight records in descending two-byte steps.
80:C143   8   8   AND #$40
80:C145   8   8   BEQ $80:C14F      ; Skip entries missing bit six.
80:C147   8   8   TXA
80:C148   8   8   LSR A
80:C149   8   8   TAY
80:C14A   8   8   LDA $9B8B,Y       ; Read the corresponding mask bit using DBR, normally $86.
80:C14D   8   8   TSB $0D           ; Merge the bit into the local mask.
80:C14F   8   8   DEX
80:C150   8   8   DEX
80:C151   8   8   BPL $80:C140      ; Continue through entry zero.
80:C153   8   8   LDX #$00          ; Begin with descriptor zero.
80:C155   8   8   LDA $0AA1,X       ; Read the active flag, expected zero after the reset.
80:C158   8   8   BEQ $80:C160      ; Initialize the slot if free.
80:C15A   8   8   TXA
80:C15B   8   8   CLC
80:C15C   8   8   ADC #$07          ; Form X+7 in A only.
80:C15E   8   8   BRA $80:C155      ; Retry with unchanged X, unlike $80:A4EA. This loop depends on the first flag being clear or changing.
```

### 80:C160

Install an indirect channel-7 record. It remains a request until the display pass.

```asm
; Source    M   X   Instruction       Interpretation
80:C160   8   8   INC $0AA1         ; Increment the unindexed first flag from zero.
80:C163   8   8   LDA #$44
80:C165   8   8   STA $0AA2,X       ; Mode $44 selects indirect addressing.
80:C168   8   8   LDA #$26
80:C16A   8   8   STA $0AA3,X       ; Destination offset $26.
80:C16D   8   8   LDA #$D2
80:C16F   8   8   STA $0AA4,X       ; Low byte of live pointer $00:0AD2.
80:C172   8   8   LDA #$0A
80:C174   8   8   STA $0AA5,X       ; Store its high byte.
80:C177   8   8   LDA #$00
80:C179   8   8   STA $0AA6,X       ; Table bank zero.
80:C17C   8   8   LDA #$86
80:C17E   8   8   STA $0AA7,X       ; Set the indirect bank to $86.
80:C181   8   8   STZ $0B22         ; Put a terminator at the start of staging, separately from the live table.
80:C184   8   8   LDA $0D
80:C186   8   8   CMP #$FF
80:C188   8   8   BNE $80:C18C      ; Leave the completion latch alone for any missing bit.
80:C18A   8   8   INC $1E           ; Mark all eight stages complete.
80:C18C   8   8   RTS               ; Return with no store to $420C.
```

### 80:9930

Checkpoint setup resets HDMA before the next resource call.

```asm
; Source    M   X   Instruction       Interpretation
80:9930   8   8   JSR $891B         ; Restore display defaults.
80:9933   8   8   JSR $DB55         ; Clear the separate work region.
80:9936   8   8   JSR $8BCB         ; Clear the channel flags and HDMAEN.
80:9939   8   8   JSR $8A45         ; Reset staging and yield.
80:993C   8   8   LDY #$12          ; Resume with a new byte-sized resource index.
80:993E   8   8   JSL $828011       ; Full bank-$82 call to the zero-offset entry. It saves P and restores it before RTL.
```

### 80:9B71

Life-cycle exit tail-calls the scheduler-facing helper.

```asm
; Source    M   X   Instruction       Interpretation
80:9B71   8   8   JSR $891B         ; Restore display defaults.
80:9B74   8   8   JSR $DB55         ; Restore the task data bank after the work clear.
80:9B77   8   8   JSR $8BCB         ; Disable HDMA without a return predicate.
80:9B7A   8   8   JMP $8A45         ; Tail-jump to $8A45 so the resumed task returns to the outer caller.
```

### 80:9BDF

Victory path resets twice around a conditional operation.

```asm
; Source    M   X   Instruction       Interpretation
80:9BDF   8   8   JSR $891B         ; Restore display defaults.
80:9BE2   8   8   JSR $DB55         ; Clear work RAM.
80:9BE5   8   8   JSR $8BCB         ; Disable HDMA before checking the stage latch.
80:9BE8   8   8   JSR $8A45         ; Prepare staging and yield.
80:9BEB   8   8   LDA $1FA0         ; Test a new byte. $8BCB produced no status result.
80:9BEE   8   8   BNE $80:9BF3      ; A nonzero latch bypasses $ABB0 only, retaining the second reset.
80:9BF0   8   8   JSR $ABB0         ; Run the conditional step.
80:9BF3   8   8   JSR $891B         ; Rejoin and reset display defaults.
80:9BF6   8   8   JSR $DB55         ; Repeat the separate work clear.
80:9BF9   8   8   JSR $8BCB         ; Disable the seven slots and hardware again.
80:9BFC   8   8   JSR $8A45         ; Yield again before loading another state byte.
80:9BFF   8   8   LDA $1F7B         ; Resume with a fresh $1F7B test.
```

### 80:9C44

Further victory transition resets the channels before two waits.

```asm
; Source    M   X   Instruction       Interpretation
80:9C44   8   8   JSR $891B         ; Restore display defaults.
80:9C47   8   8   JSR $DB55         ; Clear work RAM.
80:9C4A   8   8   JSR $8BCB         ; Disable HDMA after the earlier resource operation.
80:9C4D   8   8   JSR $8A45         ; Stage the ordinary reset work and yield.
80:9C50   8   8   JSR $8100         ; Request another wait on return.
```

### 80:9D6A

Route $0A uses the first reset independently of the work clear and the second after it.

```asm
; Source    M   X   Instruction       Interpretation
80:9D6A   8   8   JSR $8995         ; Fade using default byte step and delay, returning in byte mode.
80:9D6D   8   8   STZ $0BA1         ; Select ordinary NMI offset zero.
80:9D70   8   8   STZ $1F82         ; Clear a stage control byte.
80:9D73   8   8   LDA #$17
80:9D75   8   8   STA $00C0         ; Set the main-screen shadow.
80:9D78   8   8   JSR $891B         ; Restore display defaults.
80:9D7B   8   8   JSR $8BCB         ; Reset without $DB55. The following immediate byte indices supply fresh arguments.
80:9D7E   8   8   LDX #$10          ; Pass offset $10 in X.
80:9D80   8   8   LDY #$00          ; Supply Y zero.
80:9D82   8   8   JSL $828000       ; Call $82:8000 with explicit offset. This entry captures low X before doubling it.
80:9D86   8   8   LDY #$12          ; Change Y to $12.
80:9D88   8   8   JSL $828011       ; Call $82:8011. This alternate entry clears the offset instead.
80:9D8C   8   8   JSR $8100         ; Yield after both requests.
80:9D8F   8   8   LDX #$00
80:9D91   8   8   JSR $8B90         ; Run the first display initialization.
80:9D94   8   8   LDX #$01
80:9D96   8   8   JSR $8B90         ; Repeat with index one.
80:9D99   8   8   JSR $891B         ; Restore display defaults.
80:9D9C   8   8   JSR $DB55         ; Clear work RAM and restore DBR.
80:9D9F   8   8   JSR $8BCB         ; Reset again, this time after $DB55.
80:9DA2   8   8   JSR $8A45         ; Stage the common requests and yield.
80:9DA5   8   8   JSR $EFD4         ; Continue the scene transition.
80:9DA8   8   8   LDA #$02
80:9DAA   8   8   STA $1F80         ; Set the next scene byte to two.
80:9DAD   8   8   STZ $D2           ; Clear the major route.
80:9DAF   8   8   STZ $D3           ; Clear the substate.
80:9DB1   8   8   STZ $D4           ; Clear the lower phase.
80:9DB3   8   8   RTS               ; Return after the second reset sequence.
```

### 82:8000

Neighboring post-reset entry with an X-derived offset.

```asm
; Source    M   X   Instruction       Interpretation
82:8000   8   8   PHP               ; Preserve the original caller widths.
82:8001   8   8   PHD
82:8002   8   8   SEP #$20          ; Keep A byte-sized.
82:8004   8   8   REP #$10          ; Widen both indices.
82:8006   8  16   STX $0002         ; Store the index as a word.
82:8009   8  16   STZ $0003         ; Discard its high byte.
82:800C   8  16   ASL $0002         ; Double the low offset in byte memory.
82:800F   8  16   BRA $82:801D      ; Join the shared body without clearing the calculated byte.
```

### 82:8011

Alternate post-reset entry without a caller offset.

```asm
; Source    M   X   Instruction       Interpretation
82:8011   8   8   PHP               ; Checkpoint and exit use M8/X8 as shown. $A112 and $A11C enter M16/X16. PHP saves either P, and PHD is always a word.
82:8012   8   8   PHD
82:8013   8   8   SEP #$20          ; Set M8.
82:8015   8   8   REP #$10          ; Force X16 if needed. Both callers now share M8/X16.
82:8017   8  16   STZ $0002         ; Clear the offset regardless of X.
82:801A   8  16   STZ $0003         ; Clear the second byte as well.
```

### 82:801D

Join both resource entries after their argument conversion.

```asm
; Source    M   X   Instruction       Interpretation
82:801D   8  16   PEA $0000         ; Prepare a zero direct page.
82:8020   8  16   PLD               ; Install it.
82:8021   8  16   LDA $8133,Y       ; Fetch a directory byte via Y under the caller DBR.
```

### 82:8067

The terminating resource path restores the saved direct page and P.

```asm
; Source    M   X   Instruction       Interpretation
82:8067   8   8   LDA #$01          ; Form a byte upload request.
82:8069   8   8   STA $A1           ; Mark the separate transfer pending.
82:806B   8   8   PLD               ; Restore the original D.
82:806C   8   8   PLP               ; Restore the widths saved at either entry.
```

### 82:806D

The sampled resource calls supplied byte widths.

```asm
; Source    M   X   Instruction       Interpretation
82:806D   8   8   RTL               ; Return long to bank $80. The same exit also supports callers using wider saved P values.
```

### 00:FFA4

Native NMI vector $00:FFEA names this low-bank jump.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The bank byte of the long jump selects $80. Incoming widths shown for a byte-mode interruption.
```

### 80:8168

Interrupt code selects a known direct page, bank and widths before touching display state.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; Accept either caller width. Clear decimal mode and widen both registers before stacking.
80:816A  16  16   PHA
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD
80:816E  16  16   PHB               ; Save interrupted DBR.
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Set D zero, so $C3 means $00:00C3.
80:8173  16  16   PHK               ; Push PBR $80.
80:8174  16  16   PLB               ; Use $80 for low WRAM and hardware.
80:8175  16  16   SEP #$30          ; Narrow A, X and Y.
80:8177   8   8   STZ $1E08         ; Clear a separate state byte.
80:817A   8   8   INC $0B9E         ; Count this NMI even if pending flags later suppress display work.
80:817D   8   8   LDA $4210         ; Read the NMI latch.
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100         ; Request forced blank.
80:8185   8   8   JSR $83D9         ; Dispatch display work under PBR/DBR $80.
```

### 80:83D9

Three display handlers use byte offsets into program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
80:83D9   8   8   LDX #$04          ; Default to offset four.
80:83DB   8   8   LDA $0BA5
80:83DE   8   8   BNE $80:83E8      ; A nonzero override forces that entry.
80:83E0   8   8   LDA $C2
80:83E2   8   8   STA $4200         ; Otherwise write the interrupt-control shadow.
80:83E5   8   8   LDX $0BA1         ; Read the ordinary byte offset.
80:83E8   8   8   JMP ($83EB,X)     ; Index words without scaling or a local bound check.
```

### 80:83F1

Normal NMI path. The gate precedes both mask rebuild and publication.

```asm
; Source    M   X   Instruction       Interpretation
80:83F1   8   8   STZ $0BA2         ; Set IRQ work offset zero.
80:83F4   8   8   LDA #$60
80:83F6   8   8   STA $4207         ; Set the horizontal timer low byte.
80:83F9   8   8   STA $4209         ; Set the vertical timer low byte.
80:83FC   8   8   LDA $0B9D         ; Read scheduler pending state.
80:83FF   8   8   ORA $0BA0         ; Include the IRQ-side pending state.
80:8402   8   8   BNE $80:8421      ; Either nonzero byte bypasses both transfers, the enable write and the staging copy.
80:8404   8   8   JSR $81E3         ; The descriptor loop at the end of $81E3 rebuilds $C3.
80:8407   8   8   JSR $82C8         ; Drain queued transfers, including the independent $A2 requests.
80:840A   8   8   LDA $C3           ; Obtain the rebuilt mask.
80:840C   8   8   STA $420C         ; Publish it to HDMAEN even if zero. STA leaves Z from the load.
80:840F   8   8   BEQ $80:8421      ; A zero mask skips the 80-byte copy.
80:8411   8   8   REP #$30          ; Use word registers for the block move.
80:8413  16  16   LDX #$0B22        ; Source starts in staging, $00:0B22.
80:8416  16  16   LDY #$0AD2        ; Destination follows the descriptor array at $00:0AD2.
80:8419  16  16   LDA #$004F        ; MVN count minus one gives $50 bytes.
80:841C  16  16   MVN $00,$00       ; Copy staging into the live area. DBR becomes $00, another hardware and low-WRAM mirror.
80:841F  16  16   SEP #$30          ; Restore byte widths.
80:8421   8   8   LDA $B3
80:8423   8   8   STA $2100         ; Publish the brightness shadow.
80:8426   8   8   BRA $80:844D      ; Continue to the common screen writes.
```

### 80:8428

Second timing choice rejoins the ordinary gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8428   8   8   LDA #$02
80:842A   8   8   STA $0BA2         ; Set IRQ work offset two.
80:842D   8   8   LDA $4211         ; Read the timer flag.
80:8430   8   8   LDA #$A0
80:8432   8   8   STA $4207         ; Set horizontal timing.
80:8435   8   8   REP #$20          ; Widen A for the vertical difference.
80:8437  16   8   LDA $1F28
80:843A  16   8   SEC
80:843B  16   8   SBC $1E50         ; Subtract camera position.
80:843E  16   8   CMP #$00E0
80:8441  16   8   BCC $80:8446      ; Use the unsigned difference if below $00E0.
80:8443  16   8   LDA #$00E0        ; Otherwise clamp to $00E0.
80:8446  16   8   STA $4209         ; Write the vertical timer pair.
80:8449  16   8   SEP #$20          ; Return to M8.
80:844B   8   8   BRA $80:83FC      ; Apply the same pending checks and mask publication.
```

### 80:844D

The normal display return is shared by offsets zero and two.

```asm
; Source    M   X   Instruction       Interpretation
80:844D   8   8   LDA $C0
80:844F   8   8   STA $212C         ; Write the main-screen shadow.
80:8452   8   8   LDA $C1
80:8454   8   8   STA $212D         ; Write the subscreen shadow.
80:8457   8   8   RTS               ; Return to the NMI caller.
```

### 80:8458

Offset four runs the setup unconditionally but returns without $840C or the 80-byte copy.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3         ; The same seven flags rebuild $C3 even with pending work.
80:845B   8   8   JSR $82C8         ; Process the separate DMA queue.
80:845E   8   8   LDA #$B1
80:8460   8   8   STA $4200         ; Write a fixed interrupt configuration.
80:8463   8   8   LDA #$0F
80:8465   8   8   STA $2100         ; Set the display value directly.
80:8468   8   8   LDA #$04
80:846A   8   8   STA $212C         ; Force the main-screen layer selection.
80:846D   8   8   LDA #$80
80:846F   8   8   STA $0BA2         ; Set a different IRQ byte.
80:8472   8   8   LDA #$88
80:8474   8   8   STA $4207         ; Program the horizontal timer.
80:8477   8   8   LDA #$47
80:8479   8   8   STA $4209         ; Program the vertical timer.
80:847C   8   8   STZ $210D         ; First horizontal latch write.
80:847F   8   8   STZ $210D         ; Repeat for its second byte.
80:8482   8   8   STZ $210E         ; Clear vertical scroll.
80:8485   8   8   STZ $210E         ; Complete the pair.
80:8488   8   8   STZ $210F         ; Clear the next horizontal pair.
80:848B   8   8   STZ $210F         ; Complete the pair.
80:848E   8   8   STZ $2110         ; Clear the next vertical pair.
80:8491   8   8   STZ $2110         ; Complete the pair.
80:8494   8   8   STZ $2111         ; Clear the last horizontal pair.
80:8497   8   8   STZ $2111         ; Complete the pair.
80:849A   8   8   STZ $2112         ; Clear the last vertical pair.
80:849D   8   8   STZ $2112         ; Complete the pair.
80:84A0   8   8   RTS               ; Return directly. The hardware mask can still differ from $C3.
```

### 80:81E3

Width anchor at entry to the NMI setup. Direct decoding shows M8/X16 from $81E5 to $8281.

```asm
; Source    M   X   Instruction       Interpretation
80:81E3   8   8   REP #$10          ; Widen indexes before channel-zero DMA.
80:81E5   8  16   STZ $4300         ; Channel zero serves the ordinary transfer first. The descriptor walk below excludes it.
```

### 80:8281

NMI rebuilds the enable mask from scratch rather than retaining the old $C3.

```asm
; Source    M   X   Instruction       Interpretation
80:8281   8  16   SEP #$30          ; Set both widths to eight.
80:8283   8   8   STZ $C3           ; Reset the software mask here, independently of the reset helper.
80:8285   8   8   LDX #$00          ; Start at record zero.
80:8287   8   8   LDY #$70          ; Channel seven has register offset $70.
80:8289   8   8   LDA $0AA1,X       ; Read each flag at $0AA1 + X.
80:828C   8   8   BNE $80:8291      ; Any nonzero value enables the record, including a value other than one.
80:828E   8   8   CLC               ; Disabled contributes zero carry.
80:828F   8   8   BRA $80:82B6      ; Skip the remaining six bytes and all channel-register writes.
```

### 80:8291

Transfer six record bytes into the matching channel and pack seven flags into bits 7 through 1.

```asm
; Source    M   X   Instruction       Interpretation
80:8291   8   8   LDA $0AA2,X
80:8294   8   8   STA $4300,Y       ; Set mode.
80:8297   8   8   LDA $0AA3,X
80:829A   8   8   STA $4301,Y       ; Set the B-bus destination offset.
80:829D   8   8   LDA $0AA4,X
80:82A0   8   8   STA $4302,Y       ; Set table address low.
80:82A3   8   8   LDA $0AA5,X
80:82A6   8   8   STA $4303,Y       ; Set table address high.
80:82A9   8   8   LDA $0AA6,X
80:82AC   8   8   STA $4304,Y       ; Set table bank.
80:82AF   8   8   LDA $0AA7,X
80:82B2   8   8   STA $4307,Y       ; Set indirect bank. Register offsets five and six are skipped.
80:82B5   8   8   SEC               ; Enabled contributes one carry.
80:82B6   8   8   ROL $C3           ; Append the active bit. Cursor arithmetic below replaces carry only after this shift.
80:82B8   8   8   TXA
80:82B9   8   8   CLC
80:82BA   8   8   ADC #$07          ; Add seven to the record offset.
80:82BC   8   8   TAX
80:82BD   8   8   TYA
80:82BE   8   8   SEC
80:82BF   8   8   SBC #$10          ; Subtract one channel stride from Y.
80:82C1   8   8   TAY
80:82C2   8   8   BNE $80:8289      ; Stop when TAY gives zero after channel one. X then equals $31.
80:82C4   8   8   CLC               ; Supply a zero for bit zero.
80:82C5   8   8   ROL $C3           ; The first flag reaches bit seven. Bit zero is always clear.
80:82C7   8   8   RTS               ; Return M8/X8 with X=$31, Y=0, A=0. The last ROL clears carry since the seven input bits started in a zero byte. The mask remains in $C3.
```

### 80:81DD

NMI restores the interrupted banks and direct page after other work.

```asm
; Source    M   X   Instruction       Interpretation
80:81DD  16  16   PLB               ; Restore the saved task data bank.
80:81DE  16  16   PLD               ; Restore the task direct page.
80:81DF  16  16   PLY
80:81E0  16  16   PLX
80:81E1  16  16   PLA
80:81E2  16  16   RTI               ; RTI restores the interrupted P and program context.
```

### 80:C43A

The pause dispatcher selects save and restore at opposite ends of its state table.

```asm
; Source    M   X   Instruction       Interpretation
80:C43A   8   8   PHP
80:C43B   8   8   PHD
80:C43C   8   8   SEP #$30          ; Normalize widths before direct-page setup.
80:C43E   8   8   PEA $1EC8
80:C441   8   8   PLD               ; D is now $1EC8.
80:C442   8   8   LDX $01           ; Read a byte offset.
80:C444   8   8   JSR ($C44C,X)     ; Select a program-bank target, $00 on entry and $06 on exit.
80:C447   8   8   PLD               ; Restore original D.
80:C448   8   8   PLP               ; Restore saved P before the subsequent jump.
```

### 80:C454

Pause initialization saves context and reuses the first HDMA record.

```asm
; Source    M   X   Instruction       Interpretation
80:C454   8   8   REP #$30          ; Widen registers for a separate block copy.
80:C456  16  16   PHB
80:C457  16  16   LDX #$0300
80:C45A  16  16   LDY #$C000
80:C45D  16  16   LDA #$00FF
80:C460  16  16   MVN $00,$7F       ; Transfer $100 bytes of other state to $7F:C000.
80:C463  16  16   PLB               ; Restore the data bank.
80:C464  16  16   STZ $21           ; Clear the local word at +$21.
80:C466  16  16   STZ $00B4         ; Reset the first scroll word.
80:C469  16  16   STZ $00B6         ; Reset its pair.
80:C46C  16  16   STZ $00B8         ; Reset the second scroll word.
80:C46F  16  16   STZ $00BA         ; Reset its pair.
80:C472  16  16   LDA $1E4D
80:C475  16  16   STA $05           ; Save horizontal position.
80:C477  16  16   LDA $1E50
80:C47A  16  16   STA $08           ; Save vertical position.
80:C47C  16  16   STZ $1E4D         ; Clear the original X word.
80:C47F  16  16   STZ $1E50         ; Clear the original Y word.
80:C482  16  16   SEP #$30          ; Return to byte widths.
80:C484   8   8   JSR $C96E         ; Snapshot all seven records and clear two bytes per header.
80:C487   8   8   JSR $C9AE         ; Save other display fields.
80:C48A   8   8   LDA #$04
80:C48C   8   8   STA $1F11         ; Set the first shared byte.
80:C48F   8   8   STA $1F12         ; Set the paired byte.
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10         ; Set a separate control byte.
80:C497   8   8   JSR $C590         ; Prepare menu state.
80:C49A   8   8   LDA $0BDB
80:C49D   8   8   LSR A             ; Convert the selection to a logical cursor by shifting right.
80:C49E   8   8   STA $0A           ; Store that cursor locally.
80:C4A0   8   8   INC $0AA1         ; Reuse channel seven by incrementing its cleared flag.
80:C4A3   8   8   LDA #$01
80:C4A5   8   8   STA $0AA2         ; Set direct mode one.
80:C4A8   8   8   LDA #$26
80:C4AA   8   8   STA $0AA3         ; Set B-bus destination $26.
80:C4AD   8   8   JSR $C786         ; Choose the table by cursor. The actual enable write is deferred.
```

### 80:C96E

Pause saves the complete 49-byte structure and clears each leading word in M16.

```asm
; Source    M   X   Instruction       Interpretation
80:C96E   8   8   PHP               ; Save caller P.
80:C96F   8   8   REP #$30          ; Widen A and both indices.
80:C971  16  16   LDX #$0AA1        ; Source $00:0AA1.
80:C974  16  16   LDY #$B600        ; Destination $7F:B600.
80:C977  16  16   LDA #$0030        ; Count $0030 encodes $31 bytes. The last source is $00:0AD1.
80:C97A  16  16   PHB               ; Preserve the incoming DBR around MVN.
80:C97B  16  16   MVN $00,$7F       ; Copy all seven descriptors. DBR becomes $7F.
80:C97E  16  16   PLB               ; Reinstall the task bank before the absolute stores.
80:C97F  16  16   STZ $0AA1         ; Clear flag and mode for channel 7.
80:C982  16  16   STZ $0AA8         ; Clear both bytes for channel 6.
80:C985  16  16   STZ $0AAF         ; Clear both bytes for channel 5.
80:C988  16  16   STZ $0AB6         ; Clear both bytes for channel 4.
80:C98B  16  16   STZ $0ABD         ; Clear both bytes for channel 3.
80:C98E  16  16   STZ $0AC4         ; Clear both bytes for channel 2.
80:C991  16  16   STZ $0ACB         ; Clear both bytes for channel 1.
80:C994  16  16   SEP #$20          ; Narrow only A before touching I/O.
80:C996   8  16   STZ $420C         ; Write one byte to HDMAEN. Neither $420D nor $C3 is written.
80:C999   8  16   PLP               ; Restore P and carry. A, X and Y were used by MVN.
```

### 80:C99A

The $C484 caller saved M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:C99A   8   8   RTS               ; Return with the record backup intact.
```

### 80:C786

Pause table selection uses DBR $86 for data and PBR $80 for code.

```asm
; Source    M   X   Instruction       Interpretation
80:C786   8   8   LDA $0A           ; Read the cursor at $1ED2 under D=$1EC8.
80:C788   8   8   ASL A             ; Double it for two-byte table entries.
80:C789   8   8   TAX
80:C78A   8   8   REP #$20          ; Widen A only.
80:C78C  16   8   LDA $A03F,X       ; Read $86:A03F + 2*cursor. Cursor zero selects $A05B, cursor thirteen $A0E6. The local routine has no bounds check.
80:C78F  16   8   STA $0AA4         ; Replace both address bytes of channel seven.
80:C792  16   8   SEP #$20          ; Resume byte stores.
80:C794   8   8   LDA #$86
80:C796   8   8   STA $0AA6         ; Set bank $86 for the live pointer.
80:C799   8   8   STA $0AA7         ; Also fill the indirect-bank byte. Mode one is direct.
80:C79C   8   8   RTS               ; Return without writing hardware. XSharp X1PauseMenuRaster selects window-{cursor} for two-byte transfers.
```

### 80:C503

Exit chooses a fade but both outcomes converge before restoring the descriptors.

```asm
; Source    M   X   Instruction       Interpretation
80:C503   8   8   LDY #$FF
80:C505   8   8   LDA #$FE
80:C507   8   8   JSL $80887F       ; Issue a separate scene request through a three-byte operand.
80:C50B   8   8   LDA $21
80:C50D   8   8   BEQ $80:C51A      ; Zero selects explicit fade parameters.
80:C50F   8   8   PHD
80:C510   8   8   PEA $0000
80:C513   8   8   PLD               ; Temporarily set D to zero.
80:C514   8   8   JSR $8995         ; Use default fade parameters.
80:C517   8   8   PLD               ; Recover the pause page.
80:C518   8   8   BRA $80:C527      ; Converge at the position restore.
```

### 80:C51A

Resume the stage from the alternate fade and restore the descriptor bytes before other display state.

```asm
; Source    M   X   Instruction       Interpretation
80:C51A   8   8   PHD
80:C51B   8   8   PEA $0000
80:C51E   8   8   PLD               ; Set direct page zero for the alternate fade.
80:C51F   8   8   LDX #$01          ; Supply a delay of one.
80:C521   8   8   LDY #$02          ; Supply a step of two.
80:C523   8   8   JSR $899B         ; Skip the default X and Y initializer at $8995.
80:C526   8   8   PLD               ; Restore D=$1EC8.
80:C527   8   8   REP #$20          ; Both fades converge in byte mode. Widen A to restore the saved coordinates.
80:C529  16   8   LDA $05
80:C52B  16   8   STA $1E4D         ; Restore camera X.
80:C52E  16   8   STA $00B4         ; Restore its scroll mirror.
80:C531  16   8   LDA $08
80:C533  16   8   STA $1E50         ; Restore camera Y.
80:C536  16   8   STA $00B6         ; Restore its scroll mirror.
80:C539  16   8   LDA $1E8D
80:C53C  16   8   STA $00B8         ; Restore the second horizontal value.
80:C53F  16   8   LDA $1E90
80:C542  16   8   STA $00BA         ; Restore its paired value.
80:C545  16   8   SEP #$20          ; Resume byte writes.
80:C547   8   8   LDA #$04
80:C549   8   8   STA $1F11         ; Set a shared control byte.
80:C54C   8   8   STA $1F12         ; Set its pair.
80:C54F   8   8   PHD
80:C550   8   8   PEA $0000
80:C553   8   8   PLD               ; Set D zero for the shared update.
80:C554   8   8   JSR $D585         ; Run the shared update.
80:C557   8   8   PLD               ; Restore pause page.
80:C558   8   8   STZ $1F11         ; Clear first control byte.
80:C55B   8   8   STZ $1F12         ; Clear the second.
80:C55E   8   8   STZ $1F10         ; Clear the separate mode byte.
80:C561   8   8   JSR $C617         ; Apply remaining menu state.
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80
80:C568   8   8   STA $1F24         ; Store local flags with bit seven set.
80:C56B   8   8   STZ $01           ; Reset the pause phase.
80:C56D   8   8   STZ $02           ; Reset the next local byte.
80:C56F   8   8   JSR $C99B         ; Restore all saved channel records before the following context calls.
80:C572   8   8   JSR $CA31         ; Continue display context restoration.
80:C575   8   8   JSR $CE3E         ; Continue the exit path.
```

### 80:C99B

Inverse block move restores flags and payloads but writes neither HDMAEN nor the software mask.

```asm
; Source    M   X   Instruction       Interpretation
80:C99B   8   8   PHP               ; Preserve caller P.
80:C99C   8   8   REP #$30          ; Widen A, X and Y.
80:C99E  16  16   LDX #$B600        ; Read $7F:B600.
80:C9A1  16  16   LDY #$0AA1        ; Write $00:0AA1.
80:C9A4  16  16   LDA #$0030        ; Use the same 49-byte length.
80:C9A7  16  16   PHB               ; Preserve DBR.
80:C9A8  16  16   MVN $7F,$00       ; Copy through $00:0AD1. The adjacent live table is outside this backup.
80:C9AB  16  16   PLB               ; Restore the caller DBR.
80:C9AC  16  16   PLP               ; Restore status including carry.
```

### 80:C9AD

The $C56F caller saved byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:C9AD   8   8   RTS               ; The normal display path must publish any restored active flags.
```

### 80:8C8D

A separate caller explicitly clears $C3 twice before $8BCB. The stores are independent.

```asm
; Source    M   X   Instruction       Interpretation
80:8C8D   8   8   LDA #$02
80:8C8F   8   8   STA $39           ; Change the local task phase.
80:8C91   8   8   STZ $0BA1         ; Select the normal display handler.
80:8C94   8   8   STZ $C3           ; Clear the software mask at D=0.
80:8C96   8   8   STZ $C3           ; Repeat the same byte store, still at $C3.
80:8C98   8   8   LDX #$00
80:8C9A   8   8   JSR $8B90         ; Initialize display page zero.
80:8C9D   8   8   LDX #$01
80:8C9F   8   8   JSR $8B90         ; Repeat with index one.
80:8CA2   8   8   JSR $891B         ; Restore defaults.
80:8CA5   8   8   JSR $DB55         ; Clear work RAM.
80:8CA8   8   8   JSR $8BCB         ; Clear flags and hardware independently of the prior software stores.
80:8CAB   8   8   JMP $8A45         ; Tail-call the common staging and wait helper.
```

### 80:934F

Resolve the caller of a reset with reversed helper order.

```asm
; Source    M   X   Instruction       Interpretation
80:934F   8   8   JSR $EA1D         ; Enter the nested operation in program bank $80.
```

### 80:EA1D

An explicit byte-mode example performs $8A45 before $8BCB.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1D   8   8   PHP
80:EA1E   8   8   REP #$20          ; Widen A for the direct-page value.
80:EA20  16   8   PHD
80:EA21  16   8   LDA #$0000
80:EA24  16   8   TCD               ; Set D zero.
80:EA25  16   8   SEP #$30          ; Set byte widths before the scheduling call.
80:EA27   8   8   JSR $8A45         ; Prepare staging and wait first, with saved byte widths.
80:EA2A   8   8   JSR $8BCB         ; Disable the channels after resumption.
80:EA2D   8   8   LDA #$00          ; Load a new zero, independent of any register result.
80:EA2F   8   8   STA $7EFFC8       ; Clear a separate long-addressed byte.
```

### 80:A03E

A separate state machine calls the same absolute service under D=$1E48 and later D=0.

```asm
; Source    M   X   Instruction       Interpretation
80:A03E   8   8   PHP
80:A03F   8   8   PHD
80:A040   8   8   SEP #$30          ; Normalize to M8/X8.
80:A042   8   8   STZ $1E49         ; Clear the phase at $1E49.
80:A045   8   8   PEA $1E48
80:A048   8   8   PLD               ; Set D=$1E48.
80:A049   8   8   LDX $01           ; Load an even byte phase.
80:A04B   8   8   JSR ($A08B,X)     ; Dispatch via bank-$80 program words.
80:A04E   8   8   JSR $A1CA         ; Run a companion update.
80:A051   8   8   JSR $A258         ; Run the next update.
80:A054   8   8   JSR $A2CD         ; Continue the scene work.
80:A057   8   8   JSR $A371         ; Run the fourth update.
80:A05A   8   8   JSR $A441         ; Complete companion work.
80:A05D   8   8   PEA $0000
80:A060   8   8   PLD               ; Restore D zero before the global update.
80:A061   8   8   JSR $D585         ; Run the shared update.
80:A064   8   8   LDA $1E48
80:A067   8   8   BEQ $80:A06E      ; Zero ends the scene and returns to the cleanup reset.
80:A069   8   8   JSR $8100         ; Otherwise yield once.
80:A06C   8   8   BRA $80:A045      ; Restore the scene direct page and dispatch again.
```

### 80:A06E

On scene exit the same reset runs with D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:A06E   8   8   JSR $8995         ; Fade with default arguments.
80:A071   8   8   LDA #$80
80:A073   8   8   STA $00B3         ; Force the blank shadow.
80:A076   8   8   STA $2100         ; Write that value immediately.
80:A079   8   8   JSR $DB55         ; Clear work RAM.
80:A07C   8   8   JSR $8BCB         ; Clear all HDMA flags again.
80:A07F   8   8   JSR $8A45         ; Schedule the usual follow-up work.
80:A082   8   8   JSR $891B         ; Restore display defaults.
80:A085   8   8   STZ $00B3         ; Clear the blank shadow.
80:A088   8   8   PLD               ; Restore entry D.
80:A089   8   8   PLP               ; Recover caller status.
```

### 80:A099

Phase zero demonstrates that direct page does not select the reset destinations.

```asm
; Source    M   X   Instruction       Interpretation
80:A099   8   8   JSR $DB55         ; The $0BA8..$1F49 work clear includes the local $1E48 record but excludes $0AA1..$0AD1. DBR is restored.
80:A09C   8   8   JSR $8BCB         ; D=$1E48. All seven absolute stores still target $0AA1..$0ACB.
80:A09F   8   8   JSR $891B         ; Restore display defaults.
80:A0A2   8   8   INC $00           ; Increment the cleared local running byte to one.
80:A0A4   8   8   LDA #$02
80:A0A6   8   8   STA $01           ; Advance to phase two.
```

### 80:A101

The countdown is a word. Only its expiry claims a channel.

```asm
; Source    M   X   Instruction       Interpretation
80:A101   8   8   REP #$30          ; Widen both widths.
80:A103  16  16   DEC $10           ; Decrement the word countdown.
80:A105  16  16   BEQ $80:A119      ; Zero selects the setup path.
80:A107  16  16   LDA $0B9B
80:A10A  16  16   AND #$0002        ; Use scheduler bit one for the continuing request.
80:A10D  16  16   CLC
80:A10E  16  16   ADC #$01F6
80:A111  16  16   TAY
80:A112  16  16   JSL $828011       ; Pass a 16-bit Y index to the zero-offset resource entry.
80:A116  16  16   SEP #$30          ; Recover byte widths for dispatch.
80:A118   8   8   RTS               ; Return while the countdown remains active.
```

### 80:A119

On expiry, initialize the channel sequence.

```asm
; Source    M   X   Instruction       Interpretation
80:A119  16  16   LDY #$01F8        ; Supply Y=$01F8.
80:A11C  16  16   JSL $828011       ; Use the full long resource operand. The entry restores the saved P.
80:A120  16  16   SEP #$30          ; Normalize to byte widths.
80:A122   8   8   LDA #$04
80:A124   8   8   STA $01           ; Select phase four.
80:A126   8   8   STZ $00C9         ; Reset one color-math shadow.
80:A129   8   8   LDA #$32
80:A12B   8   8   STA $00CA         ; Set the second shadow.
80:A12E   8   8   STZ $12           ; Start at pointer index zero.
80:A130   8   8   JSR $A4DF         ; Search the seven-byte records and remember the chosen byte offset.
```

### 80:A4DF

This producer actually advances X on an occupied slot. No limit check occurs here.

```asm
; Source    M   X   Instruction       Interpretation
80:A4DF   8   8   LDX #$00          ; Start with the channel seven record.
80:A4E1   8   8   LDA $0AA1,X       ; Read the first byte of the current record.
80:A4E4   8   8   BEQ $80:A4ED      ; Accept the first zero flag.
80:A4E6   8   8   TXA
80:A4E7   8   8   CLC
80:A4E8   8   8   ADC #$07          ; Add one descriptor stride.
80:A4EA   8   8   TAX               ; Commit X+7 to X, unlike the selector at $C15E.
80:A4EB   8   8   BRA $80:A4E1      ; Retry. The NMI consumes only offsets $00 through $2A even though this search has no local bound.
```

### 80:A4ED

Set an active direct-mode channel with destination offset $32.

```asm
; Source    M   X   Instruction       Interpretation
80:A4ED   8   8   STX $13           ; Save the byte offset at $1E5B, not a hardware channel number.
80:A4EF   8   8   INC $0AA1,X       ; Increment the selected zero flag to one.
80:A4F2   8   8   LDA #$00
80:A4F4   8   8   STA $0AA2,X       ; Use mode zero.
80:A4F7   8   8   LDA #$32
80:A4F9   8   8   STA $0AA3,X       ; Target B-bus register $32.
80:A4FC   8   8   LDA #$B0
80:A4FE   8   8   STA $0AA4,X       ; Low byte of the initial table pointer.
80:A501   8   8   LDA #$89
80:A503   8   8   STA $0AA5,X       ; Set high byte $89.
80:A506   8   8   LDA #$86
80:A508   8   8   STA $0AA6,X       ; Set the table bank, yielding $86:89B0.
80:A50B   8   8   STA $0AA7,X       ; Set the indirect bank field too.
80:A50E   8   8   RTS               ; No immediate HDMAEN update.
```

### 80:A13A

Phase four replaces the selected pointer conditionally and later disables just that slot.

```asm
; Source    M   X   Instruction       Interpretation
80:A13A   8   8   LDA $0B9B
80:A13D   8   8   AND #$03          ; Test the low two scheduler-counter bits.
80:A13F   8   8   BNE $80:A164      ; Skip when either bit is set.
80:A141   8   8   JSR $A50F         ; Install the current pointer before incrementing the position.
80:A144   8   8   INC $12           ; Advance the byte position.
80:A146   8   8   LDA $12
80:A148   8   8   CMP #$14
80:A14A   8   8   BCC $80:A164      ; Positions below 20 retain the slot.
80:A14C   8   8   LDA #$06
80:A14E   8   8   STA $01           ; Move on to phase six.
80:A150   8   8   LDX $13           ; Reload the descriptor offset.
80:A152   8   8   STZ $0AA1,X       ; Clear only that flag on the twentieth update. The last pointer write and this clear occur in one invocation.
80:A155   8   8   LDA #$1F
80:A157   8   8   STA $00CB         ; Set the first color component.
80:A15A   8   8   STA $00CC         ; Set the second.
80:A15D   8   8   STA $00CD         ; Set the third.
80:A160   8   8   LDA #$3C
80:A162   8   8   STA $10           ; Set a byte timer for the next phase.
80:A164   8   8   RTS               ; Return without a hardware enable store.
```

### 80:A50F

Update exactly two pointer bytes with M16 while X remains a byte.

```asm
; Source    M   X   Instruction       Interpretation
80:A50F   8   8   LDA $12
80:A511   8   8   ASL A             ; Double the phase position to index words.
80:A512   8   8   TAX
80:A513   8   8   REP #$20          ; Widen A only.
80:A515  16   8   LDA $8988,X       ; Under DBR $86 the 20 word locations run from $86:8988 through $86:89AE. The first word matches $89B0 in setup.
80:A518  16   8   LDX $13           ; Restore the saved record offset in byte X.
80:A51A  16   8   STA $0AA4,X       ; Write both address bytes together, retaining the earlier bank.
80:A51D  16   8   SEP #$20          ; Return to M8.
80:A51F   8   8   RTS               ; Return to the phase counter increment.
```

## Sources

- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharpShared/Graphics/Snes/SnesHdmaTable.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuVideo.cs`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-service-83f67e.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-pause-open.md`

## Open questions

- Static paths only. There is no bus trace of an NMI arriving during the eight stores, or of scanline timing after HDMAEN changes. The sequence contains no interrupt exclusion. The mask after a later NMI depends on its dispatch, pending flags and intervening record writes.
- The reset convention is M8. X width and D are immaterial to its absolute STZ operations. An unobserved M16 entry would also store at each following byte, including $420D. No such call is inferred. DBR must map low WRAM and I/O. Reset establishes $86, mirrored by $06, while the NMI explicitly selects $80. There is no runtime proof that every task preserves DBR=$86.
- A useful comparison fixture would seed seven distinct nonzero headers and payloads, save $C3, reset, then compare gated, normal and offset-$04 NMI paths. Separately compare pause entry and exit against the original 49 bytes. The XSharp source comparison covers the named compositors and table decoder only.
- The stage-selector retry at $C15E retains X. The scene allocator at $A4EA increments X but lacks a local seven-slot bound. No occupied-first-slot stall, exhaustion, or visibility of the final pointer at release was observed in live play.
