# B65 · X2 Strike Chain launch and recovery

**The charged request queues $47 on the player.** The ordinary
request reaches a negative table byte and waits for the first
hook visit to queue $46. Checking only the two hook constructors
misses the charged command. The tests check the producer and its
command ring. Audibility, mixing and speaker output remain open.

## Trace to the two producers

USA SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. Player D=$09D8,
selection +$33=$0C. Request +$59=0 uses $06:AFD0 (file
$032FD0, value $FF). Request 4 uses $06:AFD1 (file $032FD1,
value $47). The signed branch tests N. The saved slot in X
survives the temporary change of index width. The table result
reaches the ring after the debit and before the active bit.
These are selected instructions, with the intervening blocks
in the linked listings.

```asm
; bus    file    M  X   instruction
08:B71D  04371D  8 16  STA $1F1E        ; Publish the resolved actor ID plus one.
08:B720  043720  8 16  JSR $C4E9        ; Common player command helper. X is a free record.
08:B7D3  0437D3  8 16  JSR $C4E9        ; Second admission site, same table and helper.
08:C513  044513  8  8  LDA $AFC4,X      ; DB=$06. Selection $0C plus (request == 4).
08:C516  044516  8  8  BMI $08:C51C     ; Negative $FF skips the player call.
08:C518  044518  8  8  JSL $008549      ; Charged $47. D still identifies the player.
08:C51C  04451C  8  8  REP #$10         ; Restore 16-bit indexes before pulling the slot.
08:B733  043733  8 16  BNE $08:B795     ; A nonzero +$3D now suppresses activation.
08:B737  043737  8 16  INC $0000,X      ; Activate after incrementing the player count.
01:9829  009829  8  8  BEQ $01:984D     ; Subtype zero proceeds. Otherwise refund and retire.
01:985A  00985A  8  8  LDA #$46         ; Ordinary hook selects $46 in its first visit.
01:985C  00985C  8  8  JSL $008549      ; D identifies the hook. Queue the zero-argument pair.
```

See [admission](../native-code/x2/x2-weapon-slots.md),
[the table](../native-code/x2/x2-shared-08c4f0.md),
[the ordinary hook](../native-code/x2/x2-shared-019858.md)
and [the ring](../native-code/x2/x2-service-008549.md).

## 60 request probes

Falling runs $08:98CD up to $08:98DC. The second path enters
$08:B79A with A=4 and therefore bypasses the falling edge test.
Each cell gives the slot, if activated, and any command from
the **player**. The selected actor is $0C or $15. The initial
energy is $DC00 and the undiscounted debit is $0080 on either
path. Early exits leave the energy unchanged.

| Change | Falling ordinary | Falling charged | Second ordinary | Second charged |
|---|---|---|---|---|
| open | slot 0 | slot 0 $47 | slot 0 | slot 0 $47 |
| edge-off | early exit | slot 0 $47 | slot 0 | slot 0 $47 |
| count-1 | slot 0 | early exit | slot 0 | early exit |
| count-2 | early exit | early exit | early exit | early exit |
| pending | early exit | early exit | early exit | early exit |
| lock | early exit | early exit | early exit | early exit |
| busy | slot 0 | early exit | slot 0 | early exit |
| 8 slots | slot 8 | slot 8 $47 | slot 8 | slot 8 $47 |
| 9 slots | early exit | early exit | early exit | early exit |
| low $00 | early exit | early exit | early exit | early exit |
| low $FF | early exit | early exit | early exit | early exit |
| one unit | slot 0 | slot 0 $47 | slot 0 | slot 0 $47 |
| late lock | no activation | no activation $47 | no activation | no activation $47 |
| bit 6 | slot 0 $03 | slot 0 $47 $03 | slot 0 $03 | slot 0 $47 $03 |
| late pass | slot 0 subtype 1 | slot 0 subtype 1 $47 | slot 0 subtype 1 | slot 0 subtype 1 $47 |

- Count +$35 reaches the limit +$67 at two. For request 4,
  one live action or +$7D nonzero already vetoes this selection
  in $08:B837. The ordinary request bypasses that extra test.
- A pending $1F1E or +$A5 bit 2 blocks both. The last of nine
  64-byte records is at $12D8. The allocator checks both
  header bytes. A balance of $C0FF fails the $3F00 test and
  $C100 succeeds. A provisional ID may exist in an inactive slot.
- A late +$3D lock leaves the debit and $1F1E in place.
  The charged command is already queued with no live hook.
  The ordinary path issues no launch command in this case.
- +$87 bit 6 queues a separate $03 after the selection helper,
  then clears. A nonzero $1F35 sets subtype one. The ordinary
  setup refunds that request without issuing $46.

## Four complete hook lifetimes

The [B51 fixture](../native-code/x2/x2-shared-07df4f.md)
places the stage 09 laser at event 75. X faces left at Y=1318.
The falling request is visit −1. Age zero is the first
$00:CEAB–CF10 slice. The slices keep the write cursor and
hold off consumption. The first write wraps from $1E to zero.
The low byte of each little-endian pair is the command.

| X | Form | Release age | Command ages | Ring words |
|---:|---|---:|---|---|
| 1888 | ordinary | 24 | 0, 7 | $0046, $E323 |
| 1888 | charged | 24 | -1, 15, 16, 17, 18 | $0047, $E320, $E320, $E320, $E323 |
| 1923 | ordinary | 36 | 0, 16 | $0046, $D223 |
| 1923 | charged | 36 | -1, 20, 21, 22, 23 | $0047, $D220, $D220, $D220, $D223 |

$08:DB0D requests $20 on a surviving hit. $08:E0F3 requests $23
on defeat. Both call $00:851E with a position-dependent high
byte in this scene. Neither reissues a launch command.

A same-visit retry is blocked by $1F1E. In a fork, run the
$00:CE8F clear before trying a new edge. At age zero and on the
last routine-ten visit, a charged retry fails before spending
energy. An ordinary retry reserves a subtype-one hook and gets
its $0080 back on the next pass, without $46. After release the
count, +$7D and $1F35 are zero. The next request issues exactly
one launch command of the appropriate kind. These are explicit
request controls with fixed player inputs, outside free gameplay.

## Implementation handoff

At XSharp `999a448e`, `X2StrikeChainControl.Begin` sets
`SoundRequested` to null for a charged hook. The registration
in `NativeStrikeChain.cs` routes both forms through
`FireStrikeChain`. The inspected `TryFireSelectedWeapon` and
allocation path have no corresponding $47 dispatch. Check the
player admission point before adding anything to the hook.
Guard against a second command on the next visit. The reported
silence still needs a Windows audio check. No inference about
X1 or X3 follows from this X2 table.

Run `python tools/parity/native_x2_strike_commands.py` to
check the public [receipt](b65-strike-commands.json).
With `XSHARP_TEST_ROM_X2` set to the local image, use `--rom`
to repeat the experiment and `--rom --write` to regenerate both
files. No emulator, recordings or audio output are required.
