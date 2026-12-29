# P04 · Paired BSNES observations on the route to the Moth capsule

On display 637 the original interrupts **$00:8100**. Reordering
the two internal cycles of a word fetch on the preceding display
predicts $00:8103 instead. See the [CPU calculation](p04-moth-reaching.md)
for how the two orders affect the HDMA halt, command polls and
next instruction. The two playbacks agree on the observed order.

## Evidence

Both runs start from the embedded state of the same X2 USA
recording. BizHawk 2.11, Lua 5.4, BSNESv115+, CX4 firmware, sound
off, speed 100%, clock throttle enabled, no frame skip. Separate
portable directories and Xvfb servers isolate the sessions.
One run stays unpaused between observations. The other pauses
after every advance. The final observation admits the automatic
end-of-movie pause only at input 967.

- 968 samples per run, including the loaded state.
  Every 8 KiB low-WRAM digest agrees with the independent series.
- The 7 checkpoints at 0, 629, 636, 637, 646, 647, 967
  agree on WRAM, VRAM, CGRAM, OAM, APURAM, PNG digests and decoded
  RGBA. These checks cover only the selected screens.
- All 288,844 execution callbacks per mode agree on
  267 distinct sites. Of these, 147,028 observations
  come from extra hooks enabled only on inputs 630–647.
  The 25,555 monitored writes exclude a synchronization row.
- Each run logged one Waterbox hash warning and two X11 BadMatch
  diagnostics. The [receipt](p04-moth-replays.json) records the
  emulator and module digests. The warnings remain visible even
  though both runs reached the final sample and the data agree.

## Engine checks

At input 105 and again at 284, the interrupt sees an outstanding
post. At 105 the delayed sprite command is already finishing. At
284 an actor still has work and the camera moves three pixels.
At 115 the player also misses a visit, yet three DMA requests
proceed. Test the NMI and player decisions independently.

On 636 the hook for $08:C9DF (file $0449DF) fires at absolute
clock 2,740,310,848, V20 H270, D=$0D18 and P=$04. On 637
the vector at $7E:2000 fires at 2,740,589,496, V225 H27.
Its stacked status is $36. The low word of the stacked PC is
$8100. The competing order predicts vector delay 132 instead of
108 clocks. The two runs observe the shorter delay.

The following PCs are the return addresses reported on the
$420B write callback. Compare the transfer mode, channel, length
and timestamp. Count the 39 blocked interrupts separately.

| PC after strobe | Kind | Requests | Bytes |
|---|---|---:|---:|
| $7E:2076 | oam | 928 | 504,832 |
| $7E:2096 | full | 114 | 58,368 |
| $7E:20B9 | partial | 108 | 10,368 |
| $7E:21F5 | wide | 2 | 8,192 |
| $7E:2270 | general | 442 | 195,872 |
| $7E:22BF | pair | 169 | 1,206 |
| $7E:2454 | tiles | 720 | 33,472 |
| Total | | 2,483 | 812,310 |

## Reproduce without storing captures in Git

Run from `tools/parity`. Use a private location outside any
checkout and the same local movie directory, game and firmware.

```sh
for mode in normal paused-a
do
  python linux_x2_moth_reaching.py capture --base "$XSHARP_TEST_X2_REACH_PAIR" \
    --mode "$mode" --emulator "$EMUHAWK" --movies "$MOVIES" \
    --image "$XSHARP_TEST_ROM_X2" --firmware "$CX4"
done
python linux_x2_moth_reaching.py check --base "$XSHARP_TEST_X2_REACH_PAIR" \
  --scenes "$XSHARP_TEST_SCENE_DIR"
python -m unittest test_linux_x2_moth_reaching test_x2_moth_reaching
```

The `check` command prints the aggregate JSON. The `report`
command verifies the public files, or rewrites this page with
`--write`. The [callback comparator](../../../tools/parity/native_x2_moth_reaching_sites.py)
uses a fresh CPU run from the archive to check each register
set, beam coordinate, clock, stacked PC, flags, pad and DMA
request in order. It never reads a saved prediction as input.
This is original-game evidence. A continuous managed replay
and a Windows rendering comparison remain open.
