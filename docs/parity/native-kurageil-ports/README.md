# X3 Volt Kurageil port transfers

[The actor](../native-code/x3/x3-actor-4a.md) and the
[producer and interrupt reader](../native-code/x3/x3-shared-3cbe48.md)
give the instruction-level contracts. These probes execute both sides
and keep only addresses, counters, byte counts and digests. The
[20 trials](ports.json) start from the stage 11 event at (4384,384)
with a synthetic chamber and walk the enemy slots. The
[live control](../native-kurageil-display/README.md) observes a real
transfer schedule. The [controller test](../native-kurageil-cleanup/README.md)
separates the managed page choice from the native cleanup.

| Role | Open / close | Runs | Queue bytes | VRAM words | Close visit | Defeat ID | Words left open |
|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 0 / 5 | 6 | 62 | 19 | 392 | 5 | 0 |
| 2 | 1 / 6 | 6 | 62 | 19 | 392 | 6 | 0 |
| 3 | 4 / 9 | 5 | 84 | 32 | 417 | 9 | 0 |
| 4 | 2 / 7 | 6 | 92 | 34 | 258 | 7 | 0 |
| 5 | 3 / 8 | 6 | 92 | 34 | 258 | 6 | 30 |

## Request and handoff

The body uses direct page `$0D18`. Its five calls to the allocator
install roles 1 through 5 in successive 64-byte slots with a word at
`+$3E` pointing back to the body. Roles 1 and 2 are upper left and
right, 3 is bottom, 4 and 5 are lower left and right. `$3C:B99D`
classifies the integer player center before the body checks weapons.
The shared byte `$7F:CD90` holds the chosen role. That port runs later
in the same actor pass.

The selector reaches `$3C:BE48` in A8 with X8 and DBR 06. The actor
direct page is saved and set to zero. `$3C:BE54` reads the indexed A16
pointer. `$3C:BE60` reads each count, including the final zero, with A8.
`$3C:BE72` reads the A16 destination. `$3C:BE7E` reads each A8 payload
byte. The three indirect readers share `($10),Y` with byte Y. Every read
is matched against the parser, including the five cleanup table bytes
`$06:C97F..C983` and the directory at `$06:C984..C997`. Entry zero of
the cleanup table has no child witness. The ten lists occupy exactly
736 bytes at `$06:C998..CC77`, file `$034998..034C77`. The next actor's
descriptor at `$06:CC78` is outside this range.

The producer commits `$A5` after filling the variable-length records
at `$0600`. The reader at `$7E:227F`, copied from `$08:827F` by the
reset loop, programs mode 1 on channel 0 with destination register
`$2118`. A record supplies VMAIN `$80`, the VRAM word and a byte
length. The reader supplies bank zero and the WRAM payload offset.
The trace checks the ordered register writes through each `$420B`
and removal of the queue at `$7E:22CA`. Only then are the requests
applied to a private comparison buffer initialized by worker ID `$C1`.
Each request contains the SHA-256 of this 2,048-byte window before
its first run and after every run. Transfers list cursor, word, bytes.

## Timing limits

The visit clock begins at the first enemy walk after the initializer.
The fixture supplies the player and camera, suppresses native sound
commands and skips player logic. It supplies the final camera position
(4472,512) on visit 6 after the actor requests minimum Y 456. It leaves
the polling service's shared counters at their fixture defaults. The
health fill completes on 66. Tracking begins on 68 with timer 30.
For selection on 98, the probe supplies the listed relative player
position. Ordinary lower closure uses an explicit return signal at +160.
The projectile itself is outside this clock. Upper and bottom closure
use the actual timers and animation flags.

For each role the normal queue is compared with a one-HP overlapping
pellet on the choice visit, one or two visits later. The scan at
`$04:CF5C` precedes `$3C:B971`, then exactly one child reaches
`$3C:B913`. A lethal hit on selection bypasses opening entirely. Later
hits on role 5 use selector 6, the ordinary upper-right close. That
request changes no word of the open lower-right page. The other four
roles return to idle. The comparison assumes an empty input queue
and drains it between visits. It makes no claim about a full queue.

Run `tools/parity/native_kurageil_ports.py` with the pinned USA X3 image.
Use `--write` to replace these two text reports. CPU state rows list
visit, local step, shared role, local mode. Reproduce the separate
PPU measurement before generalizing to other rooms or visibility masks.
