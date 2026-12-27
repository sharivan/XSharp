# Mega Tortoise and shared blast dispatch

The controller and import checks use the supplied X1 USA revision 1 program
(SHA-1 C65216760BA99178100A10D98457CF11496C2097). The earlier
[sound review](mega-tortoise-bomb-sound-source.json) and
[Sky Claw review](sky-claw-controller.md) cover the original USA revision.
The projectile-to-blast call moved from $84:A445 to $84:A44A. Its 29 bytes
match between revisions. The code already used for Sky Claw supplies the
blast animation. No artwork or audio extraction is needed.

## Update order

* $80:D241 dispatches projectiles before $80:D25B visits ordinary enemies.
  The body ($5B) allocates projectile $25 on the one-tick flags of $AF:E193
  and $AF:E19C. $87:ED12 chooses the side from the flag and facing. Only
  integer coordinates are written. The pool supplies the saved fractions.
  The projectile samples X on **its next dispatch**, after player motion.
* $87:ED40 attempts a separate small effect ($10, parameter $28) before
  requesting cue $1E. A full effect bank leaves the projectile allocated.
  $80:D287 visits small effects later in this update. The independently
  positioned effect reaches its final cell after 16 updates and releases
  on the following visit. The existing sheet composites it on the body.
* $83:ADD7 starts each ballistic move by applying gravity. After reversal,
  the opening script runs to its marker. The next visit shifts Y up three
  pixels and switches to straight descent. $83:AE1D checks terrain using the
  second half of $86:C3BB. A floor hit enters phase 4. $83:AE36 then
  frees the projectile on the next visit and attempts an independent $4A
  allocation in the enemy bank.
* $87:C70A initializes the new blast before the next ordinary enemy pass
  ends. Contact checks use the preceding submission and the old script flag.
  $AF:B6D3 and $AF:B6D6 have the same image but different release behavior.
  A saved $4A has no placement identity. Its old parameter and event pointer
  can belong to an unrelated owner. Restore the cursor, remaining duration,
  flags, visibility and slot without requesting the birth cue.

## Partial replay evidence

The supplied BSNESv115+ logic capture of `Kuwanger Stage (elevator).bk2`
has 1,574 samples of 8,192 bytes, including the initial state. Its movie
SHA-256 is 59DF8B31A72ACCF2CA7EEB730A431E726EBAE3A432631088957F555F7D7FC244
and its low-WRAM stream SHA-256 is
10BB4D73DFA3539F75BA3BFA8640952FCE1CD13D4FBF3ECD361A597190807ADE.
The initial native event pointer $FA7F selects entry 25 in the stage package.
The event is type 3, id $5B, subtype $40 at (1120, 4560).
The body retains a Y fraction of 192/256 from its slot.

| Original slot | Observed update numbers in this capture |
| --- | --- |
| $0EA8 | Blast present initially at $B6D3 with 2 ticks left. Releases on 3. A new blast occupies this slot from 73 through 115. |
| $0EE8 | Body at $E188 with 3 ticks left and wait counter 27. Attack starts on 27. Returns to the wait on 92. Retires on 129. |
| $0F28 | Blast present initially at $B6BE with 4 ticks left. Releases on 39. A new blast occupies this slot from 109 through 151. |
| $1428 | Pending births on 39 and 75. Initial speeds on 40 and 76 are (1136, 1542) and (1248, 1542) in signed 8.8 units with positive Y up. Floor contacts on 72 and 108. |
| $1928 | Launch effects occupy the slot on 39 through 55 and 75 through 91. |

The focused X1MegaTortoise tests build semantic records and exercise these
transitions with both captured and synthetic inputs. The Python movie-scene
tests check the actor mappings. This evidence covers active clock and movement
fields for this sequence. It leaves full-scene parity, arbitrary mid-flight
projectile and effect imports, retained scratch bytes, weapon interactions,
and pixel presentation unverified.

## Source fingerprints

Each row gives a LoROM bus address, a decimal byte count and a SHA-256
over the corresponding unheadered program range.

| Start | Bytes | SHA-256 |
| --- | ---: | --- |
| $80:D241 | 73 | 66ec56c88091a2de5e323209f9f1b9aa8cb6b785aff0c39957f938f17e0cd242 |
| $82:808F | 80 | 7eb0252b54916568140f4a5074f7398346989ac6cef44b0c374038eb5471e360 |
| $82:81E8 | 149 | 6eb28339192aa608a0e997b948959ab04397da2df09b8ac0d570fb4795d85bfa |
| $82:EDA5 | 91 | cd15a4f018d9f67c98a36f33ea15ba1a76a0f69d2b085145dbd05930566acf08 |
| $83:AD4B | 244 | df5c29f253091019333e856703405229e93dab4dd7144093d0cb3bbe27e97dd5 |
| $84:8EEA | 104 | 7366f9b23f5fcb3541e841787b6ffea4ccfc00ddfe008ecdca62587a142079b8 |
| $84:9B03 | 89 | 12b69a96d7fec801aaaae6d3b0489ad2eebd5657f16c7eabb788c8b777bf9691 |
| $84:A44A | 29 | 754d4bdac3bd359f849b14598751bb0d8f7b670be09e5bb5e6562f4c0da3c384 |
| $86:C3BB | 10 | dbbe2421ed72158770beb99f861b955804c2e19b87fa7b0c03012d8e7dfcf227 |
| $86:D2F5 | 4 | b5e9f525a8a412e9ab8ed70d655949fd4fb044931cbb7514965d4f3ffcca2ca0 |
| $86:D4DD | 4 | 5a15374b9d25e42d015182de935141e54e83785b0e2d8484677b033efdf8ea38 |
| $86:DDC1 | 5 | 75920ba708a3a72e364459f47fc227d5719d27f26b91bcc05794669576ad7fb6 |
| $87:C70A | 84 | 8dee0f63254fcdba4d6e3a157ada89ca4232cab2b913fb35306a9bd2e7165574 |
| $87:EBFE | 399 | d6daae4370ac66dc53723b5365bbb4adf33ffde0605203b4bdab2e0e29030e5d |
| $AF:B6B6 | 37 | 3f163b4b9fcd05b74b4463e88e220641291183f30f8adc114bf8d2ad4975468d |
| $AF:E172 | 100 | a5e333e745f81a3e8df9244fa3176a7b8d8739e5ff15666516dba1b0be6f93b7 |
