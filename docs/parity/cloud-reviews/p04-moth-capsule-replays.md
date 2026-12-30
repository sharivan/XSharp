# P04 · X2 Moth capsule in two Linux playbacks

Both independent runs of the X2 USA capsule recording reproduced
the [CPU prediction](p04-moth-capsule.md) at the last HDMA table
change. Input 848 writes two different lengths through mirrors of
one WRAM byte. Use the value at initialization. The low-WRAM
sample at 848 alone cannot distinguish the two schedules.

| Observation | Absolute clock | V, H | Detail |
|---|---:|---|---|
| Copy write to $00:0902 | 3,194,812,642 | 233, 38 | 112, reported PC $7E:2329 |
| Fetch $08:A5D1 | 3,194,832,112 | 247, 133 | D=$09D8, X=$31, P=$37 |
| Final write to $06:0902 | 3,194,832,196 | 247, 154 | 113, reported PC $08:A5D4, P=$35 |
| Next vector at $7E:2000 | 3,195,159,062 | 225, 30 | delay +122, stacked $8103 and P=$36 |

The INC spends 52 clocks and crosses 40 clocks of refresh.
The write callback precedes completion by eight clocks.
Using the first length would predict +108 and $8100 on 849.

## Checks per mode

- 1,469 low-WRAM samples, including the loaded state.
  All 8 KiB digests match the independent series.
- 30 checkpoints compare WRAM, VRAM, CGRAM, OAM, APURAM,
  PNG digests and decoded RGBA. The checkpoint inputs are
  0, 81, 82, 544, 545, 603, 604, 735, 737, 822, 823, 824, 825, 826, 827, 828, 829, 830, 831, 832, 833, 834, 847, 848, 849, 939, 940, 1125, 1126, 1468.
- 113,269 execution callbacks on 60 distinct PCs.
  40,642 come from the common hooks and
  72,627 from stage, capsule, player and return sites.
  Both modes agree on the 34,006 monitored writes.
- The 17 outstanding posts block all transfers at
  737, 739, 824, 826, 828, 830, 832, 1269, 1274, 1277, 1280, 1284, 1290, 1294, 1303, 1307, 1318. The remaining interrupts start with a 544-byte
  OAM transfer. All strobes occur between entry and RTI.

| Transfer | Requests | Bytes |
|---|---:|---:|
| full | 342 | 175,104 |
| general | 537 | 237,056 |
| oam | 1,451 | 789,344 |
| partial | 148 | 14,208 |
| tiles | 500 | 25,632 |
| Total | 2,978 | 1,241,344 |

The runs used BizHawk 2.11, BSNESv115+, CX4, Lua 5.4 and
separate portable directories under Xvfb with sound off,
100% speed and frame skipping disabled. The [receipt](p04-moth-capsule-replays.json)
keeps the emulator and core digests.

| Mode | Waterbox hash warnings | X11 BadMatch diagnostics |
|---|---:|---:|
| normal | 1 | 2 |
| paused-a | 1 | 2 |

## Repeat outside Git

In `tools/parity` use a new private directory, the local emulator
and the original inputs. Run the commands below only in the
private environment.

```sh
for mode in normal paused-a
do
  python linux_x2_moth_capsule.py capture --base "$XSHARP_TEST_X2_CAPSULE_PAIR"     --mode "$mode" --emulator "$EMUHAWK" --movies "$MOVIES"     --image "$XSHARP_TEST_ROM_X2" --firmware "$CX4"
done
python linux_x2_moth_capsule.py check --base "$XSHARP_TEST_X2_CAPSULE_PAIR"   --scenes "$XSHARP_TEST_SCENE_DIR"
python -m unittest test_linux_x2_moth_capsule test_x2_moth_capsule
```

`check` prints the paired aggregate. The CPU test independently
replays all inputs and compares the callbacks and transfer timing.
`report` checks the published receipt or regenerates this page
with `--write`. Remaining screens, a continuous managed run and
the Windows renderer remain open.
