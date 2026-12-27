# X3 Hyper Charge during wall slide

Each pair is SNES CPU / XSharp. A dash means no primary of that type
started in the sample, or no difference occurred. Stocks are the first
and second bytes in that order. Across 56 paired visits,
20 differ in at least one field.

| Case | Core | Buster | Stocks at t6 | Energy at t6 | Visits different | First difference |
| --- | --- | --- | --- | --- | ---: | --- |
| open | t1 / t1 | t3 / t3 | 0,0 / 0,0 | 5120 / 5120 | 0 | – |
| discount | t1 / t1 | t3 / t3 | 0,0 / 0,0 | 6144 / 6144 | 0 | – |
| full1 | – / – | t3 / – | 0,0 / 2,2 | 6144 / 7168 | 6 | t1 first 0/2 |
| full3 | t1 / t1 | – / t5 | 0,0 / 0,0 | 6144 / 5120 | 4 | t3 second 0/2 |
| hold1 | – / – | – / – | 0,2 / 2,2 | 7168 / 7168 | 6 | t1 first 0/2 |
| hold3 | t1 / t1 | – / – | 0,0 / 0,2 | 6144 / 6144 | 4 | t3 second 0/2 |
| one1 | t1 / t1 | t3 / t3 | 0,0 / 0,0 | 5120 / 5120 | 0 | – |
| one3 | t1 / t1 | t3 / t3 | 0,0 / 0,0 | 5120 / 5120 | 0 | – |

## Inputs and reservations

Begin with no stored shots, 7168 energy units (`$1C00`), X3 arm chip and
Hyper Charge selected. Hold Right on the supplied wall and press Shot on
t1, t3 and t5, releasing it in between. Visit zero runs with no Shot.
The suffix 1 or 3 identifies the visit when capacity changes, immediately
before the player update.

- **open** starts with nine free weapon slots. **discount** also equips
  the helmet and body. A successful primary costs 1024 or 512 respectively.
- **full** reserves every remaining slot for one visit. **hold** maintains
  exhaustion through t6. **one** leaves exactly one free slot for one visit.
  Only synthetic reservations are released. Both sides check capacity at
  the intervention. The number of independent reservations can differ
  because the managed fixture omits projectile updates.

## Why the order matters

The [wall return](../native-code/x3/x3-shared-04ae9b.md) closes the
[Hyper selection and debit](../native-code/x3/x3-hyper-charge.md) path.
On the CPU the first and second stocks clear at `$04:AB1D` and
`$04:AE77`, before `$02:D8C4` checks nine words. On the second attempt
the limit reload and command `$05` at `$04:AE9B..AEAA` run even on
failure. The builder skips `$04:A52F`, then accepted
[core](../native-code/x3/x3-pool-f7a8-1d.md) and
[buster](../native-code/x3/x3-pool-f7a8-03.md) initializers call
`$04:A556` at `$01:C102` and `$01:8FB4`. A rejected allocation has no
such initializer and costs nothing.

With the first allocation denied for one visit, the CPU can use stock
two on t3. With only the second denied on t3, the CPU has no stock left
for t5 and the live core prevents a new pair. Continuous exhaustion from
t1 leaves no core or buster, so a new pair can start on t5 despite the
pool still being full. With one free slot on t1 the core survives and
the orbiter search fails. The table counts that single core only.

In the recorded managed build, `UpdateHyperChargeInput` fills both
stocks and `BeginNativeArmShot` attempts immediate wall fire.
`EmitNativeArmShot` calls `ConsumeStored` and `SpendHyperShot` only if
`FireX3StoredArmShot` succeeds. Compare the failed stock byte first,
then eligibility for the next button edge. The active slide, first
stock and second stock all matter when checking a fix.

## Reproduce

1. Point `XSHARP_TEST_ROM_X3` to the reviewed USA image and run
   `python -B tools/parity/native_x3_wall_hyper.py` for the native replay
   against the stored managed rows. Use `--compare-managed` for a fresh
   .NET measurement and also `--write` only to replace the recording.
2. The CPU case in `test_x3_wall_hyper.py` supplies action `$12`, weapon
   `$12`, contact 1 and the original stage 04 foreground. The player
   visit `$04:8000` precedes the weapon pass `$00:DB9F`. The test frees
   frame queues and resets `$1F1E` before each visit. A synthetic slot
   word `$0200` reserves capacity without activating a fabricated weapon.
   Independent full-pool tests repeat the failed player visits with
   active low bytes removed before the weapon pass. No ROM code is hooked.
3. The managed fixture calls `TickOnlyWeaponInput` with a right slide at
   count 12 and a nine-slot original pool. It prepares the scalar energy
   account and registration flag directly to avoid loading presentation
   assets. The original measurement used .NET 9 and a test project
   referencing previously built research assemblies. No shot lifetime,
   wall approach, movement, terrain or sound is compared.
4. Both CSV files are headerless. Read case, t, phase, first stock,
   second stock, energy, new cores and new stored busters. The last two
   are CPU initialization calls or changes in managed entity counts.
   Each field in `comparison.json` reports the first and last difference
   as [t, native value, managed value].
