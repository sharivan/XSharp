# P04 · Catfish interrupts on X3 USA

The [stack survey](../x23-movies/task-boundaries.csv) identifies 16
pending Catfish observations after player dispatch. Two new passes per
recording confirm **15 holds and one advance**. Three old return words
lie outside the live task stack. Use the interrupted S and PC before
interpreting a saved emitter address.

## Which slot is current

The survey names the earlier sample. The tables here name the following
display. S is observed at $7E:2000 after the CPU pushes bank, PC and P.
The interrupted task has S four bytes higher. In this part of the
[sprite builder](../native-code/x3/x3-shared-00dd55.md), $0134–0135
contains the caller's return. The inner return at $0132–0133 is active
only while both bytes remain above the interrupted S.

| Earlier → display | Earlier row | New observation |
| --- | --- | --- |
| Opening 880 → 881 | $8F22 and $0D18 | The $0800 list contains $0D18, $0D98. X retains the latter. $0E is already zero for the next list at $0840. Its count $ED is zero. |
| Climb 238 → 239 | $8F5E and $0B28 | X still holds $0B28. Z is clear after the draw-byte load from $0AF6, so the branch testing the next fixed slot falls through. |
| Climb 241 → 242 | $8F5E and $0B28 | X has changed to $0AE8. The JSR at $03:8F6C has yet to push $8F6E. |

At these three points S is $0133 before the interrupt, $012F after.
The old inner word occupies storage just reused by the interrupt
frame. The survey preserves the original bytes. Its slot column is a
candidate for these rows. At the nine other list or fixed-slot stops,
the live inner return, X and record ID agree with the earlier reading.

## Interrupted instructions

File offsets refer to the headerless USA image. M and X in the widths
column are operand sizes decoded from the stacked P before the saved
instruction runs. DBR is $06 and D is zero. X is a slot pointer only
on the appropriate list paths. At the command return it is the page
number. At the acknowledgement it is the scheduler offset.

| Recording | Display | File | Saved PC | Next instruction | Widths | S | X | Position |
| --- | ---: | --- | --- | --- | --- | --- | --- | --- |
| Opening | 538 | $018F9C | $03:8F9C | `STA $6220,Y` | 16 / 16 | $012D | $0D58 | Emitter ID $26 |
| Opening | 833 | $000131 | $00:8131 | `LDA $30,X` | 8 / 8 | $0134 | $0060 | Post cleared |
| Opening | 878 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | 8 / 8 | $0130 | $0001 | After command zero |
| Opening | 881 | $018F2C | $03:8F2C | `LDA $0E` | 8 / 16 | $012F | $0D98 | Before testing the final queue |
| Opening | 884 | $018FDC | $03:8FDC | `STA $6228,Y` | 16 / 16 | $012D | $0D18 | Emitter ID $18 |
| Opening | 887 | $018FA1 | $03:8FA1 | `STA $6222,Y` | 16 / 16 | $012D | $1358 | Emitter ID $0B |
| Opening | 891 | $018F8C | $03:8F8C | `LDA $11,X` | 8 / 16 | $012D | $0AE8 | Emitter ID $00 |
| Opening | 895 | $018FDF | $03:8FDF | `SEP #$20` | 16 / 16 | $012D | $1358 | Emitter ID $0B |
| Climb | 155 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | 8 / 8 | $0130 | $0001 | After command zero |
| Climb | 161 | $018DF0 | $03:8DF0 | `JSL $04DA7E` | 8 / 8 | $0130 | $0001 | After command zero |
| Climb | 192 | $018F79 | $03:8F79 | `REP #$20` | 8 / 16 | $012D | $1858 | Emitter ID $32 |
| Climb | 237 | $018FCD | $03:8FCD | `STA $18` | 16 / 16 | $012B | $10D8 | Emitter ID $03 |
| Climb | 239 | $018F67 | $03:8F67 | `BEQ $03:8F6F` | 8 / 16 | $012F | $0B28 | Testing the draw byte of $0AE8 |
| Climb | 242 | $018F6C | $03:8F6C | `JSR $8F70` | 8 / 16 | $012F | $0AE8 | About to submit $0AE8 |
| Climb | 245 | $018F95 | $03:8F95 | `STA $6225,Y` | 8 / 16 | $012D | $1A38 | Emitter ID $34 |
| Climb | 249 | $018F70 | $03:8F70 | `LDA #$00` | 8 / 16 | $012D | $1918 | Emitter ID $2B |

At 538 the accumulator contains the X coordinate about to be written
to $6220,Y. At 887 the analogous word comes from the Y position. The
writes at 884 and 237 use different portions of a 24-bit pointer.
The test checks the group byte at +$16, the low seven bits of +$17
and three-byte entries in the directory at $0D:8000. It reads the
pointer values only.

## Post and return timing

Each held NMI finds $09CE=FF. It increments $09CF and returns to a
late acknowledgement at $00:812E. No fresh $00:9987 starts on that
display and counters $09CB and $09CC hold. The 12 list cases finish
the existing list after RTI. At opening 878 and climb 155 and 161 the
command has already reached $7E:26F4, 138 master clocks before the
vector callback. All three have finished the automatic controller read.

The control at opening **833** enters with $09CE=00. The STZ at
$00:812E began 126 clocks before $7E:2000. After RTI the first $00:8131
sees a new post. Its second visit sees zero after the admitted task.
The live count of two visits is essential to distinguish the two uses.

V and H are the emulator's scanline and dot. Acceptance counts usable
CPU master clocks since V225 H0, excluding refresh. The last column
includes vector entry, handler and RTI, also excluding refresh. The
[P02 handler model](p02-frost-clock.md) takes the accepted phase and
predicts the controller retries and the $7E:2042 RTI clock in all 15
cases. The accepted phase here is measured. Predicting all interrupted
list PCs from the preceding scene remains open.

| Recording | Display | V / H | Saved P | Y | Acceptance | $4212 retries | Handler |
| --- | ---: | --- | --- | --- | ---: | ---: | ---: |
| Opening | 538 | 225 / 30 | $04 | $00A0 | 26 | 45 | 5,496 |
| Opening | 878 | 233 / 69 | $B5 | $0000 | 10,774 | 0 | 2,526 |
| Opening | 881 | 225 / 28 | $27 | $00A0 | 20 | 43 | 5,364 |
| Opening | 884 | 225 / 34 | $04 | $00A0 | 44 | 43 | 5,364 |
| Opening | 887 | 225 / 30 | $04 | $0090 | 26 | 44 | 5,430 |
| Opening | 891 | 225 / 32 | $24 | $0070 | 34 | 45 | 5,496 |
| Opening | 895 | 225 / 27 | $04 | $00B0 | 14 | 45 | 5,496 |
| Climb | 155 | 232 / 61 | $B5 | $0000 | 9,418 | 0 | 2,526 |
| Climb | 161 | 229 / 71 | $B5 | $0000 | 5,488 | 0 | 2,526 |
| Climb | 192 | 225 / 37 | $24 | $0006 | 56 | 43 | 5,364 |
| Climb | 237 | 225 / 27 | $84 | $0009 | 14 | 43 | 5,364 |
| Climb | 239 | 225 / 33 | $24 | $0070 | 40 | 43 | 5,364 |
| Climb | 242 | 225 / 30 | $24 | $0070 | 26 | 44 | 5,430 |
| Climb | 245 | 225 / 30 | $26 | $0060 | 26 | 44 | 5,430 |
| Climb | 249 | 225 / 32 | $24 | $0006 | 34 | 45 | 5,496 |

## Evidence and reproduction

Four muted BizHawk 2.11 Linux processes on Xvfb used the original core
BSNESv115+ and CX4, read-only movies and individual display advances
or normal playback. Opening matches 898 consecutive low-WRAM states,
7,272 callbacks and 49 image pairs. Climb matches 252 states, 6,549
callbacks and 42 image pairs. Low WRAM also matches each independent
registered trace. The recordings agree on image bytes, RGBA pixels
and the selected WRAM, VRAM, CGRAM, OAM and APURAM hashes. The
[receipt](p04-catfish-interrupts.json) includes the four phase anchors
and warning counts. Each process reported one Waterbox hash mismatch
and two X11 BadMatch messages. A separate Windows comparison is open.

Run `python3 -B tools/parity/native_x3_catfish_interrupts.py` for the
public checks. Supply `--private DIR --reference-dir ROOT` for the two
private pairs. DIR holds CB and CC, each containing `normal` and
`paused-a`. ROOT holds each registered movie subdirectory with
`scene-memory.bin`. With a fresh DIR, `--capture --emulator EXE
--movies FOLDER --rom SFC --cx4 FIRMWARE` records those pairs.
Only a verified private comparison can regenerate the report with
`--write`.
