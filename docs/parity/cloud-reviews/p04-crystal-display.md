# X2 USA · Three clocks in the Crystal Hunter recording

**The health pickup releases the shared hold after nine displays.
The weapon finishes 180 distortion updates.** Slowdown then runs
for 138 admitted updates in this recording. The equipment change
ends it with 102 still available. There is no single 150-display
countdown for these events.

The [power-on movie](p04-power-on.md) is the private *Chop Register
Floor Travel With CSG* run. The two extra passes use BizHawk 2.11,
BSNESv115+, muted sound, Xvfb and the same CX4. Normal speed at 100%
and individual advances agree on all 7,601 low-WRAM samples, 918
selected CPU callbacks, and 24 decoded RGBA images with WRAM, VRAM,
CGRAM and OAM. Each process logged two X11 BadMatch warnings and no
Waterbox hash warning. The [receipt](p04-crystal-display.json)
retains aggregate checksums only. The original movies, states and
pictures remain private.

## Event order

Display zero precedes input one. CPU samples precede each instruction.
The game uses bank $06 for data at the listed sites. The clock and HP
stores below use byte A and byte indexes unless noted. File offsets
refer to the headerless USA revision in the power-on receipt.

| Display | Bus | File | Observation |
| ---: | --- | --- | --- |
| 5852 | $01:9CEE | $009CEE | Weapon record D=$10D8 enters setup. The recovery item at D=$1578 begins its hold later on the same display. |
| 5853 | $01:9D01 | $009D01 | The weapon replaces the shared marker $7F with 2. The first distortion visit starts with 180 remaining. |
| 5856 and 5860 | $01:D64D | $00D64D | STA $09FF raises HP from 16 to 17 and then 18. |
| 5861 | $01:D65F to $01:D683 | $00D65F to $00D683 | The pickup clears the seven hold bytes and the shared marker. Its release helper clears the player hold. The distortion descriptor is still enabled and the weapon timer reads 171. |
| 6032 | $01:9E9B | $009E9B | The 180th DEC $3C takes one to zero. Setup of the slow clock reloads 240 and enables alternating admission. The later release call at $01:9EBE sees the player hold already clear. |
| 6034 to 6308 | $01:9EE2 | $009EE2 | DEC $3C executes every second display, 138 times. The final value is 102. |
| 6340 | $00:C11A | $00411A | The pause menu reads weapon 2. The effect timer remains at 102 throughout the menu. |
| 6427 | $00:CB8E and $08:DF86 | $004B8E and $045F86 | The menu selects the basic weapon. The follow-up returns with the shot phase, owner counters and slow gate cleared. The remaining byte is stale. |

See the [recovery code](../native-code/x2/x2-sub-tanks.md),
[weapon clocks](../native-code/x2/x2-pool-f90d-10.md),
[pause selection](../native-code/x2/x2-pause-open.md) and
[equipment follow-up](../native-code/x2/x2-shared-08df21.md).
The [uninterrupted control](../native-crystal-clock/README.md) covers
a different lifetime. The pickup and the transition share a hold.
Only the pickup is done at display 5861. Compare motion admission,
distortion and slowdown independently. At XSharp `ce0f310a6` the
[effect](https://github.com/sharivan/XSharp/blob/ce0f310a6cdcdf87e155493f6df2f85840e8997f/XSharp/Engine/Entities/Effects/X2CrystalHunterTimeEffect.cs#L29-L37)
cancels its controllers on removal. An integrated replay in XSharp is
pending. These clocks alone establish neither full CSG compatibility
nor an unexpected destination of execution.

## Verification

In `tools/parity` run `python -B linux_x2_crystal_display.py` to
check the report, and `python -B -m unittest test_x2_crystal_display`
for regression checks. Add `--private DIR` to the first command to
verify both recordings outside Git. For a new pair include
`--capture --emulator EXE --movie BK2 --rom SFC --cx4 FIRMWARE`.
Use `--write` only with both private runs. The optional test uses
`XSHARP_TEST_CRYSTAL_DISPLAY` as the private directory.
