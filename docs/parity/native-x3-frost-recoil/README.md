# P04 • Body and projectile recoil in Frost Shield

The [charged casts](../native-x3-frost-charged/README.md) separate
two player hits. Only the Earth Commander body changes the managed
velocity one update early. Both contacts use the same delayed player
response on the X3 USA CPU.

| Contact | Direct page and ID | HP | Action still present | Vertical velocity | Recoil | Timer starts | Protection clears |
|---|---|---|---|---|---|---|---|
| 3182 | $0D58, $06 | 22 → 20 | $0206 | $0253 | 3183–3212 | 3213 | 3273 |
| 3560 | $13D8, $09 | 20 → 17 | $0208 | $FF40 | 3561–3590 | 3591 | 3651 |

Times are movie observations after the task. The action word begins
at $09DA. Velocities are raw 8.8 words with positive Y upward.

## Writes in order

In both actors, with eight-bit A and sixteen-bit indices,
$04:CD74 and $04:CD77 increment $0A08 and $0A62. $04:CE04 writes
the reduced HP to $09FF and $04:CE0D stores $8E at $0A7B.
$04:CE26 sets bit 7 of HP. $03:90BF clears the bit before the
observation. Horizontal velocity remains zero and the old action
and vertical velocity survive this update.

On the following player visit, D is $09D8. $04:B900 switches to
action $0E, $04:863E writes 8 to $0A08 and $04:865F clears the
firing timer. $04:AF7F and $04:AF84 install velocities $FF76 and
$0200. The next vertical speed is $01C0. After 30 visits in recoil,
$04:8696 starts the 60-update protection countdown in $0A43.
$04:81F4 decrements it. At zero, $04:81FC clears $0A08.

### A held shield can still write the firing timer

At 3560 $04:A5E0 decrements $0A28 from 18 to 17, then the late
shield at $01:BBF1 restores 18. At 3561 $04:865F clears 18 and
the shield increments zero to one. This precedes four visits to
$02:D9BB that increment the fragment count and the write by $01:BC02
to routine 10. The shield has 350 timer units remaining. $0A28 stays
one through 3591 and $04:A5E0 finally decrements it at 3592.

## Managed boundary

At `999a448e`, `Player.OnTakeDamage` in
`XSharp/Engine/Entities/Player.cs` gates the delayed path on
`INativeRecoilContact.DefersPlayerRecoil` among other conditions.
In `XSharp.Enemies.X3/Enemies/Functional`, `CrablasterShot` in
`Crablaster.cs` opts in when it owns player collision. The
`EarthCommander` body in `EarthCommander.cs` derives from
`EarthCommanderReceiver` in `EarthCommanderParts.cs` and lacks
that contract. The comparison concerns these two specific live
attackers in the controlled host. It does not establish how every
enemy body, mount or lethal contact should behave.

## Reproduction

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES` to the
private pinned ROM and recording directory. From `tools/parity` run

```sh
python -B -m unittest -v test_x3_frost_player_recoil
```

The [CPU checks](../../../tools/parity/test_x3_frost_player_recoil.py)
run six independent windows of 3, 3 and 2 visits per hit from each
preceding scheduler wait. All 16 outputs compare the full 8 KiB.
The intervening timer and action series use the recorded observations.
The separate charged control measures the managed side.
