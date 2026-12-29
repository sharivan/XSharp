# P04 · X3 USA · Tornado Fang interrupt timing

**All 2,035 inputs admit the player.** The shortest margin after
clearing the post is 11,884 CPU clocks on 1417, between the two
charged drills. The [previous task check](../native-x3-tornado-route/README.md)
used the interrupted PC from $02FD at each step. This prediction starts
with the suspended CPU and device state, the accepted ROM and the
P1 inputs. It computes the DMA, CX4 waits and interrupt positions
before opening either verification stream.

## Resume one operand, then predict the polls

At V225 H0 the saved PC is $00:8105. MAR $008104 and the saved slow
read show two clocks already consumed on the low address byte.
Finish six there, eight on the high byte and eight on $09CE.
The interrupt test at +14 sees the edge, stacks $8106 and reaches
$7E:2000 at +116 after the 94-clock entry. At the first vector
A=$0100, X=$FF, Y=0, P=$36, D=0, DBR=$06 and S=$02FB. The old Z
survives RTI. Take the first branch back to load the newly posted
byte. The [scheduler](../native-code/x3/x3-boot-scheduler.md)
reaches $8108 at +16,410 excluding refresh.

```asm
; Bank $00, file $000103. Byte A and byte indexes, D=0.
8103  LDA $09CE     ; 32 clocks, set N and Z
8106  BEQ $8103     ; 22 when empty, 16 on the way into a pass
8108  INC $09CB     ; count the dispatch
; ... task, player, sprite submission and CX4 service ...
812E  STZ $09CE     ; X=$60, clear the post in 32 clocks
8131  LDA $30,X     ; $90 is zero throughout this route
8133  CMP #$01      ; clear C and Z
8135  BEQ $813C     ; skip fresh task
8137  BCS $814B     ; skip saved stack
8139  JMP $80FB     ; restore scheduler stack before the next poll
```

From $8131 to $8103 allow 184 clocks. Each empty loop then takes
54 clocks. The last-cycle tests occur 24 and 48 clocks into the
loop. Take the first test at or after H6. All 899 returns to $8103
and 1,136 returns to $8106 agree with the stack and trace.
No last-slot worker runs here. A held player pass would already
contradict the counters and the $00:9C54 entry count.

## Where a timing error shows up

Player is the start of $00:9C54 (file $001C54) relative to V225 H0.
Gap ends at $00:DD59 (file $005D59). Left counts from $8131 to the
next V225 H0. All three exclude refresh. Device counts CX4 clocks.
Page and Command count status reads, including the successful read.
The final columns are the resulting $09DA word, low seven bits of
$09EF and $09EB byte.

| Input | RTI to | DMA bytes | Player | Gap | Device | Page | Command | Left | Action | Cell | Timer |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---|---|---|
| 783 | $8106 | 544 | 97,376 | 1,134 | 4,074 | 11 | 67 | 215,806 | $0200 | $00 | $4C |
| 784 | $8106 | 640 | 119,664 | 1,134 | 4,563 | 5 | 67 | 191,986 | $0200 | $31 | $04 |
| 868 | $8103 | 1,824 | 134,556 | 1,134 | 3,408 | 18 | 50 | 177,392 | $0212 | $29 | $04 |
| 869 | $8103 | 1,056 | 120,390 | 1,134 | 3,579 | 4 | 50 | 190,658 | $0010 | $29 | $03 |
| 870 | $8106 | 736 | 116,038 | 1,134 | 4,341 | 9 | 67 | 193,290 | $0210 | $2F | $03 |
| 871 | $8106 | 1,792 | 118,468 | 1,134 | 4,834 | 3 | 67 | 189,336 | $0210 | $2F | $02 |
| 872 | $8106 | 736 | 107,730 | 1,134 | 4,834 | 5 | 67 | 199,914 | $0210 | $2F | $01 |
| 873 | $8103 | 1,056 | 113,926 | 1,134 | 3,916 | 2 | 67 | 195,952 | $0210 | $30 | $FF |
| 874 | $8106 | 1,888 | 114,344 | 1,134 | 3,916 | 14 | 67 | 194,594 | $0410 | $30 | $FF |
| 875 | $8106 | 544 | 143,214 | 1,134 | 3,916 | 17 | 67 | 165,494 | $0410 | $30 | $FE |
| 1202 | $8103 | 736 | 133,672 | 1,140 | 4,194 | 12 | 67 | 173,452 | $0208 | $22 | $03 |
| 1203 | $8103 | 1,632 | 190,132 | 2,934 | 4,194 | 12 | 68 | 115,124 | $0208 | $22 | $02 |
| 1417 | $8106 | 1,056 | 265,250 | 2,282 | 13,407 | 7 | 186 | 11,884 | $0114 | $38 | $02 |
| 1819 | $8103 | 544 | 144,056 | 1,134 | 8,690 | 11 | 118 | 150,910 | $0200 | $00 | $2F |
| 1820 | $8106 | 640 | 181,406 | 1,134 | 8,650 | 16 | 118 | 111,170 | $0200 | $31 | $04 |
| 1884 | $8106 | 992 | 141,858 | 1,134 | 4,978 | 2 | 67 | 164,144 | $0208 | $22 | $03 |
| 1885 | $8106 | 1,056 | 156,330 | 1,134 | 4,701 | 12 | 67 | 150,892 | $0208 | $22 | $02 |

* **Wall request.** $10D8 holds selector $17 over 784–1202 and
  1820–1884. At 869 the player reaches $0010 with three ticks left
  in cell $29. The [wall impulse](../native-x3-wall-posts/README.md)
  uses $2F for three visits, then $30. The return PC changes at 870
  without losing a player update. Preserve these controls when
  changing charged shots or wall input.
* **Smallest margin.** On 1417 the store finishes at +335,004
  (+345,124 with refresh). The display has 346,888 usable clocks.
  After the final descriptor there are 11,700 clocks until H0.
  The next return is $8103 with vector entry +112. An extra 16
  CPU clocks keeps that PC and shifts entry to +128. An extra 18
  changes it to $8106 with entry at +108. Neither perturbation
  holds the player. A changed return address alone is insufficient
  evidence for dropping a task.

## Reproduce and interpret

[Aggregate checks](p04-tornado-full.json) cover 36,630
CPU callbacks with registers and beam position, 4,987
DMA starts carrying 1,931,520 bytes in 15,579,468
clocks, 4,070 disabled HDMA writes, and 16,678,912 low-WRAM
byte comparisons including the origin. Each pass issues one CX4 command.
The 19,855 page reads and 156,770
command reads include completion. Both muted BizHawk 2.11 BSNESv115+
runs agree at 23 image checkpoints. Each logged one Waterbox
hash warning and two X11 BadMatch warnings. The independent earlier
low-memory capture also matches. See the [retained deck](../native-x3-gravity-deck/README.md)
for a separate managed discrepancy. Rendering, unobserved memory and
whole-scene parity with XSharp remain open.

Follow the [Heart Tank prerequisites](p04-catfish-heart.md#evidence-and-reproduction)
with the private Tornado Fang folder. Keep all inputs and emulator
outputs outside Git.

```sh
for mode in normal paused-a
do
  python -B tools/parity/linux_x3_catfish_full.py --key TF --mode "$mode" \
    --base "$XSHARP_TEST_X3_CATFISH_END" --movie "$TORNADO_MOVIE" \
    --emulator "$BIZHAWK" --image "$XSHARP_TEST_ROM_X3" --firmware "$CX4"
done
python -B tools/parity/native_x3_tornado_full.py --write \
  --pair "$XSHARP_TEST_X3_CATFISH_END" --reference-dir "$XSHARP_TEST_X3_CAPTURES"
python -B tools/parity/test_x3_tornado_full.py
```

With no arguments the generator verifies both public files offline.
