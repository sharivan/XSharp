# X2 Strike Chain and Sole Solar

**A lethal first hit can leave the tip available to another receiver.**
At age 24 the seeker dies, the plant loses one HP and the last receiver
changes the weapon selector from 6 to 8. The late pass debits 16 once
and skips item row seven. Setting both receivers to one HP produces
two deaths and one item request. One surviving seeker blocks the plant.

The original host recording uses revision `62966228`. The
[recovery study](../native-code/x2/x2-shared-01a874.md) also distinguishes
the changed controller behavior in `4a500724`. The input hashes in
[comparison.json](comparison.json) identify the sources behind the table.

## Damage and eligibility

Ages count from the [first bright seeker reservation](../native-solar-flight/README.md)
at tick 212. HP pairs always list seeker / plant. Zero starting seeker HP
disables its hit test. The last two columns list CPU / XSharp. A drop counts
the weapon's row-seven request, independent of available item slots and the
enemy's own death code.

| Age | Initial HP | Host damage | CPU HP left | XSharp HP left | Last selector | Drop requests |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 18 | 2 / 8 | 4 | 1 / 8 | 0 / 8 | 8 / 4 | 0 / 0 |
| 19 | 1 / 8 | 4 | 0 / 8 | 0 / 8 | 6 / 4 | 1 / 0 |
| 24 | 0 / 8 | 4 | 0 / 7 | 0 / 4 | 8 / 4 | 0 / 0 |
| 24 | 2 / 8 | 4 | 1 / 8 | 0 / 8 | 8 / 4 | 0 / 0 |
| 24 | 1 / 8 | 4 | 0 / 7 | 0 / 8 | 8 / 4 | 0 / 0 |
| 24 | 1 / 1 | 4 | 0 / 0 | 0 / 1 | 6 / 4 | 1 / 0 |
| 18 | 2 / 8 | 1 | 1 / 8 | 1 / 8 | 8 / 4 | 0 / 0 |
| 19 | 1 / 8 | 1 | 0 / 8 | 0 / 8 | 6 / 4 | 1 / 0 |
| 24 | 0 / 8 | 1 | 0 / 7 | 0 / 7 | 8 / 4 | 0 / 0 |
| 24 | 2 / 8 | 1 | 1 / 8 | 1 / 8 | 8 / 4 | 0 / 0 |
| 24 | 1 / 8 | 1 | 0 / 7 | 0 / 8 | 8 / 4 | 0 / 0 |
| 24 | 1 / 1 | 1 | 0 / 0 | 0 / 1 | 6 / 4 | 1 / 0 |

The row-three, column $15 byte at $06:F4DD is 1 for both receivers.
The fixture first uses X2StrikeChainWeapon.BaseDamage. Then it supplies
one point to the same weapon in independent repeats. Compare these controls
separately.

* At age 18 the tip is (950,878) and the seeker has two HP. This isolates
  the initial amount. At age 19 a one-HP seeker is in reach and the body
  is too far away. Only the initial receiver can affect the selector.
* At age 24 the tip is (914,878). Both shapes overlap it. Compare the
  one-HP seeker with the disabled-seeker run at the same tip and damage.
  The body-only test isolates its geometry. A surviving first hit is the
  negative control for hitting twice in one pass.
* In the unmodified CPU path the shot uses $08:DB31 to set selector 6,
  leaving weapon +$30 clear. The plant's $08:D7B6 reads zero and accepts
  that same weapon. $08:DB13 selects 8 and $08:DB23 increments +$30.
  The late update restores +$02 from +$3F, clears +$30 and moves left
  six pixels. There are 12 successful receiver reads across 11 charged
  debits. The two row-seven requests occur at ages 19 and 37.

## First reflection after launch

The separate control starts at (125,94), facing right. The CPU receiver
is ID $64 at X=139 or 142 and Y=94. The host calls Hit(true) immediately
after the corresponding marker on step 3 or 12. Saved is the phase at
launch. Impact is the selector before payment. The last five fields are
measured after one recovery step. Command covers only hook recovery.
It excludes the receiver's spatial command $2A.

| Hook | Side | Saved | Impact | Routine | Phase | X | Timer | Command |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Ordinary | CPU | 0 | 4 | 10 | 0 | 125 | 16 | 0 |
| Ordinary | XSharp | 0 | 6 | 2 | 2 | 125 | 16 | 0 |
| Charged | CPU | 2 | 4 | 2 | 2 | 131 | 17 | 0 |
| Charged | XSharp | 0 | 6 | 2 | 0 | 125 | 18 | 7 |

## Scope and replay

The CPU trial uses X2 USA, stage 02 and the marker at (904,952). X stays
at (968,872), camera fixed. A left-facing request on age 3 reaches $08:B711.
The early update sets $1F35 and the same visit includes the first late
update. The weapon, projectile, field and body scans continue through
age 37. The 18, 19 and 24 samples with starting HP 2/8, 1/8 and 1/8 use
that path. Other samples fork the full CPU state before the chosen scan
and change one receiver's HP. No player physics or small-object scan runs.

The fixture advances a real Sole Solar to its first launch and uses the
emitted seeker at the sampled center and HP. The zero-HP control omits
its contact. The plant remains at (904,888). An independent charged hook
advances to each sample with a stationary gun offset (0,6), empty terrain
and no pickups. The fixture checks CanHit and calls Weapon.Hit in receiver
order, then steps the control once. This isolates receiver geometry and actual HP changes. It excludes
the host's automatic contact order, continuous projectile flight, item
creation, movement of X and rendering.

Run `python -B tools/parity/native_solar_chain.py` with the pinned X2 image.
Use `--compare-managed` on the matching controller revision for a fresh
measurement. The [comparison](comparison.json) lists all common fields.
[Managed rows](managed.csv) use the keys solar-chain-age-HP-bodyHP-unit,
where unit 1 supplies one point, followed by age, tipX, tipY, firstHit, seekerLeft, firstRoutine, openAfterFirst, secondHit, bodyLeft, lastRoutine, impactPhase, savedPhase, debit, drops, routine, phase, movedX, timer, bodyAlone, baseDamage, inputDamage.
The reflect suffix identifies the charged flag and uses launchPhase, launchSaved, impactRoutine, impactPhase, routine, phase, movedX, movedY, timer, debit, drops, recoveryCommand.
openAfterFirst compares an active tip with a clear +$30 on the CPU to
CanDamage in XSharp. bodyAlone checks the plant in isolation, before
the first contact in XSharp or with the seeker excluded on the CPU.
