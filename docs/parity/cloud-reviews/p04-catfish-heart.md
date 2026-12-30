# P04 · X3 USA · Catfish Heart Tank

All **481 inputs** admit the player once at $00:9C54. The staging
worker is still active at 11 interrupts. Suspending the player there
would lose 11 updates. The earlier [worker checks](../native-x3-catfish-workers/README.md)
entered from local memory and selected return PCs. This calculation
predicts the PCs and the time of each interrupt from the original
saved instruction through the last input.

## Start at the unfinished read

Use the [same CPU and bus model as Frost Shield](p02-frost-complete.md).
The archive has CPU PC $008106 and MAR $008105. It is two clocks
into the high address operand of `LDA $09CE` at $00:8103, file $000103.
The slow opcode and low operand have already used 16 clocks. The
suspended read leaves six and the data read eight. The last-cycle
test at H6 accepts the NMI. Stack $8106 and allow 94 more clocks
to reach $7E:2000 at H108. Restarting the instruction for its full 32
clocks would shift this visit by 18. The archived CPU call chain,
device rates, phase and mirror of the RAM code are checked on restore.

The remaining idle interrupts stack either $8103 or $8106. Totals
including the first are 203 and 267. The [loader](../native-code/x3/x3-service-00b1dc.md)
starts at $B1FC on 305. Its staging task starts at $B730 on 305,
316 and 320 and reaches $B816 on 311, 318 and 323. Entry S=$02BF,
D=0, DBR=$06, M8/X8. The last jump retires it with M8/X16.
For bank $00 use the low 15 bits of the address as the file offset.
The [Heart Tank loop](../native-code/x3/x3-life-cycle.md) at
$01:EA26, file $00EA26, executes seven times per input on 195–202.
It toggles bit 2 at DBR:$6003+X with X decreasing from $18 to zero
by four. These 56 visits precede all three worker launches.

## Which instruction accepts

H0 is V225 at the start of the named input. H0 PC is the operation
straddling or ending at the sampling boundary. Last PC is the one
whose final-cycle test accepts NMI. P belongs to the interrupted task.
Entry is the clock of $7E:2000 relative to H0. Both last columns count
CPU clocks from the end of the 52-clock RTI, excluding refresh, to
the next negative test and to $00:8108 respectively.

| Input | H0 PC | Last PC | Test | Return PC | P | Entry | After RTI to BIT | To dispatch |
|---:|---|---|---:|---|---|---:|---:|---:|
| 306 | $B779 | $B779 | 20 | $B77B | $27 | 122 | 3,142 | 3,614 |
| 307 | $B7F9 | $B7FB | 28 | $B7FD | $24 | 128 | 280 | 752 |
| 308 | $B7A9 | $B7A9 | 26 | $B7AC | $25 | 128 | 944 | 1,416 |
| 309 | $B7AC | $B7AF | 12 | $B7B0 | $25 | 114 | 728 | 1,200 |
| 310 | $B7A9 | $B7AC | 36 | $B7AF | $25 | 138 | 1,398 | 1,870 |
| 311 | $B7BD | $B7BF | 34 | $B7C1 | $05 | 136 | 468 | 940 |
| 317 | $B7B6 | $B7B8 | 20 | $B7BA | $85 | 120 | 578 | 1,050 |
| 318 | $B7C3 | $B7C4 | 24 | $B7C6 | $05 | 126 | 378 | 850 |
| 321 | $B7BA | $B7BC | 10 | $B7BD | $05 | 112 | 532 | 1,004 |
| 322 | $8189 | $818C | 16 | $818E | $26 | 118 | 2,218 | 2,690 |
| 323 | $B7E2 | $B7E2 | 18 | $B7E4 | $24 | 120 | 3,038 | 3,510 |

* **306.** $00:B779 `ASL $FD` uses M8, word indexes and D=0.
  The 38-clock operation runs from −10 to +28. It samples at +20
  before the eight-clock write. Carry receives the old high bit.
  Check $B77B, P=$27 and vector entry at +122.
* **311.** $B7BD `SBC $04` finishes at +10 with a new word in A.
  $B7BF `STA $FB` is the first operation that changes the remaining
  count in WRAM. The [earlier comparison](../native-x3-catfish-workers/README.md)
  could stop just before the store because the subtraction only
  affects the CPU. For timing, keep the subtraction crossing H0
  and accept at +34 during the store.
* **322.** $8189 `BIT $09CE` runs from −24 to +8. Its test at
  H0 is six clocks early. The byte is still zero. The untaken BMI
  accepts at +16, so RTI returns to $818E with P=$26. Execute
  RTS with the old $B764 still on the stack. The new post becomes
  actionable at the next test 2,218 clocks after RTI.

## Pass the post between stacks

In all 11 cases $09CE is zero at H0 and at vector entry. The preceding
pass cleared it at $812E before dispatching descriptor $60. The NMI
can transfer data, read P1 and set $09CE to $FF. After RTI the
[staging loop](../native-code/x3/x3-resource-worker.md) continues.
Of 967 tests at $8189, 956 read zero. Each of the other 11 suspends
the worker exactly once.

```asm
; Bank $00, D=0, DBR=$06. The caller entered with word indexes.
8187  SEP #$20       ; byte A, retain the word X and Y
8189  BIT $09CE      ; N follows bit 7, S=$02BA
818C  BMI $818F      ; negative post requests suspension
818E  RTS            ; otherwise return to the waiting decoder
818F  PHX            ; two bytes
8190  PHY            ; two bytes
8191  PHP            ; saved P has X clear, S=$02B5
8192  REP #$20       ; word A
8194  SEP #$10       ; byte indexes only after both saves
8196  LDX $A0        ; current offset $60
8198  LDA #$0102     ; status two and count one
819B  STA $30,X      ; $90..91
819D  TSC            ; A receives the saved S
819E  STA $34,X      ; write $02B5 at $94..95
81A0  JMP $80FB      ; reset S to $02FF and reuse the pending post
```

This path uses two more stack bytes than the byte-index example in
the [shared service](../native-code/x3/x3-shared-00816e.md).
Allow 280 clocks from BIT to $819E, 38 to $81A0 and 154 to $8108.
The [X2 Moth decoder](p01-moth-full.md) also takes 318 then 154
from its negative test, with different PCs. In X3 the new pass
runs slot zero, visits the player and acknowledges the post. For
the final slot, status above one goes to $814B without decrementing
the count. Restore the task stack, P, Y and X. At $8159 S=$02BA
and $09CE is zero again. Testing only the last selected slot gives
three false interruptions on this route. In those cases $A0=$60
survives retirement but the interrupt returns to the idle loop.

## Evidence and reproduction

The [aggregate checks](p04-catfish-heart.json) cover 9,765
PC, clock and register comparisons, 1,359 DMA starts
(440,224 bytes), the two HDMA controls per input and
3,948,544 low-WRAM byte comparisons including the origin.
The calculation takes only the accepted USA ROM, embedded state
and input log. It reads the observation streams afterwards. Two
muted BizHawk 2.11 BSNESv115+ runs agree at 36 image
checkpoints. Each emitted one Waterbox hash warning and two X11
BadMatch warnings. The memory stream also agrees with the earlier
independent extraction. Images compare the two emulator modes only.
Free XSharp behavior, exact pixels against the engine, and untouched
high-memory regions remain open.

Use Python 3.14, Pillow and a fresh private folder outside Git.
Set `XSHARP_TEST_ROM_X3` to the accepted image. The reference root
must include the private Heart Tank directory with `source.bk2`
and `scene-memory.bin`. Keep the emulator, firmware, captures,
screens, logs and states private.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key HC --mode "$mode" \
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$HEART_MOVIE" \
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_catfish_cpu.py --write \
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_catfish_cpu.py
```

Without arguments the generator checks the published files offline.
