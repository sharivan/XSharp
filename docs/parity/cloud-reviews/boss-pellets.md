# Pellet contacts against exposed receivers

The cartridge chooses a row for the target and a column for the attack. A dash pellet uses column $06 and a standing pellet uses $00. They share a muzzle class. The row decides how much HP to subtract and whether to reflect. The numbers below apply to an accepted hit against the named receiver. Shields, invulnerability and a different body part can change the outcome.

| Game | Exposed receiver | Row | Ordinary | Dash |
| --- | --- | --- | ---: | ---: |
| X1 | Eight Mavericks | $06–$0D | 1 | 2 |
| X1 | Jedi Sigma | $12 | 1 | 1 |
| X1 | Wolf Sigma | $13 | reflect | reflect |
| X2 | Wire Sponge and Serges Tank body | $09 | 1 | 2 |
| X2 | Morph Moth | $16 | 1 | 1 |
| X2 | Violen in Counter Hunter I | $1F | 1 | 1 |
| X2 | Agile Flyer in Counter Hunter III | $1E | 1 | 1 |
| X2 | Neo Sigma | $1B | 1 | 1 |
| X2 | Sigma Virus | $1C | reflect | reflect |
| X3 | Common example | $03 | 3 | 5 |
| X3 | Other exposed enemies | $07, $10 | 3, 2 | 4, 3 |
| X3 | Worm Seeker-R head | $21 | 3 | 5 |
| X3 | Hell Crusher and Hotareeca | $19, $1A | 1 | 1 |
| X3 | Eight Mavericks | $12–$19 | 1 | 1 |
| X3 | Cap Sigma | $1F | 1 | 1 |
| X3 | Kaiser Sigma | $20 | reflect | reflect |

## What changed

The X2 and X3 boss controllers already consult their own rows for many in-game contacts. The common path previously assumed 1 and 2 on a legacy pellet and let the independent X2 weapon pass its outgoing common-enemy damage through a fallback. The shared receiver now recognizes both adapters. Phase-specific receivers retain first refusal. The policy for mixed content follows the target. A player borrowing a different cartridge's buster has no direct cartridge equivalent.

X1 $88:C6D3 and $88:CBE2 supply the two Sigma rows. X2 $2A:E23B and $2A:D144 select the exposed forms. X3 uses [the two exposed receivers](../native-code/x3/x3-shared-05953b.md). For the basic charge steps $01 and $03 the X3 pair each lose 1 and 2 HP. A response of $80 asks the weapon to reflect and vetoes health subtraction. The six form tests isolate the damage method and do not exercise an entire battle.

## Repeatable evidence

- [Direct reader tests](../../../tools/parity/test_dash_pellet_receivers.py) run the original lookup and HP operation at $84:9E10, $08:DA9B and $04:CEDE. They check both the remaining HP and the outgoing projectile phase. The [full row audit](../native-damage-rows/README.md) distinguishes forced contacts from observed actor calls. Replaying the audit after the X2 pickup tests changed one test-file fingerprint and left all responses unchanged.
- [Managed tests](../../../XSharp.Tests/DashPelletDamageTests.cs) drive ordinary and dash pellets through the HP path on real targets, check reflection, and exercise native weapon adapters directly. The X3 boss tests set the vulnerable row explicitly. They do not change the controller's attack or recovery logic.
- The [historical Sigma fixture](../native-x3-sigma-policy/README.md) recorded seven differences. A new device-free Release run of the same fixture and the cartridge probes agreed in all eight columns tested across the two forms. The historical recording remains available. Neither X3 form has a registered encounter in that fixture. The result covers the exposed contact, excluding travel, shield interception and stage activation.

Run from `tools/parity` with the three reviewed images configured.

```sh
python3 -m unittest test_dash_pellet_receivers test_native_damage_rows test_x3_sigma_hits
python3 -c 'import native_x3_sigma_policy as s; rows = s.visits.compare(s); assert rows == s.native()'
```
