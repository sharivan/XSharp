# X2 direct calls and jumps

9,897 distinct instruction addresses covering 21,806 bytes, 875 pointer locations and 933 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Targets with a listing (239)

| Target | Reviews | Sites |
| --- | --- | --- |
| `00:D859` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-proximity](x2/x2-proximity.md) | [00:D0D9](x2/x2-item-tracer.md), [01:89C2](x2/x2-item-tracer.md), [01:8E0E](x2/x2-crystal-hunter.md), [01:98D1](x2/x2-strike-chain.md), [01:A0B7](x2/x2-bubble-splash-orbit.md), [01:A757](x2/x2-strike-chain.md), [01:CDB1](x2/x2-capsule.md), [01:DD36](x2/x2-intro-door.md), [01:DD57](x2/x2-intro-door.md), [01:DDC3](x2/x2-intro-door.md), [02:DC72](x2/x2-crystal-snail.md), [02:DC9E](x2/x2-crystal-snail.md), [03:B04D](x2/x2-morph-moth.md), [04:9D39](x2/x2-boss-damage.md), [04:9D58](x2/x2-boss-damage.md), [04:A7D3](x2/x2-boss-damage.md), [04:A858](x2/x2-boss-damage.md), [04:A8AD](x2/x2-boss-damage.md), [04:A8CE](x2/x2-boss-damage.md), [04:AB9A](x2/x2-magna-centipede.md), [04:AD64](x2/x2-magna-centipede.md), [04:BF82](x2/x2-flame-stag.md), [04:C0F9](x2/x2-flame-stag.md), [04:C120](x2/x2-flame-stag.md), [07:B6A2](x2/x2-crystal-snail.md), [08:FC3E](x2/x2-overdrive-ostrich.md), [29:AF1F](x2/x2-proximity.md), [2A:ADA0](x2/x2-stage-select.md), [2A:ADED](x2/x2-stage-select.md), [2A:C166](x2/x2-boss-damage.md) |
| `08:CD5E` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [01:8E98](x2/x2-crystal-hunter.md), [01:8EA1](x2/x2-crystal-hunter.md), [01:8ED8](x2/x2-crystal-hunter.md), [01:98E3](x2/x2-strike-chain.md), [01:9973](x2/x2-strike-chain.md), [01:A769](x2/x2-strike-chain.md), [01:A7E0](x2/x2-strike-chain.md), [02:C0AC](x2/x2-terrain-slopes.md), [02:DC9A](x2/x2-crystal-snail.md), [03:B0B1](x2/x2-morph-moth.md), [04:A7A9](x2/x2-boss-damage.md), [04:ACAE](x2/x2-magna-centipede.md), [04:C208](x2/x2-flame-stag.md), [07:85A0](x2/x2-spin-wheel.md), [07:8674](x2/x2-spin-wheel.md), [07:B696](x2/x2-crystal-snail.md), [08:C321](x2/x2-checkpoint-loader.md) |
| `08:C664` | [x2-air-dash](x2/x2-air-dash.md), [x2-buster-storage](x2/x2-buster-storage.md), [x2-intro-door](x2/x2-intro-door.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:961E](x2/x2-air-dash.md), [08:970E](x2/x2-player-states.md), [08:9717](x2/x2-player-states.md), [08:97A6](x2/x2-player-states.md), [08:B9C5](x2/x2-air-dash.md), [08:BA29](x2/x2-air-dash.md), [08:BA54](x2/x2-wall-contact.md), [08:BA61](x2/x2-buster-storage.md), [08:BA6F](x2/x2-air-dash.md), [08:BA76](x2/x2-air-dash.md), [08:BA83](x2/x2-air-dash.md), [08:BA9A](x2/x2-wall-contact.md), [08:BAA8](x2/x2-buster-storage.md), [08:BAAF](x2/x2-buster-storage.md), [08:BAB6](x2/x2-buster-storage.md), [08:BABD](x2/x2-buster-storage.md) |
| `00:DB5C` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [01:CDEC](x2/x2-capsule.md), [01:DDEE](x2/x2-intro-door.md), [03:B2CC](x2/x2-morph-moth.md), [03:EA5D](x2/x2-gator-scroll.md), [03:EABF](x2/x2-gator-scroll.md), [04:A747](x2/x2-boss-damage.md), [04:AB91](x2/x2-magna-centipede.md), [04:B1CE](x2/x2-magna-centipede.md), [04:B1E9](x2/x2-magna-centipede.md), [04:B1F6](x2/x2-magna-centipede.md), [04:B7D6](x2/x2-fortress-boss.md), [29:B14C](x2/x2-proximity.md) |
| `08:CB42` | [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:98FB](x2/x2-pause-return.md), [01:8F32](x2/x2-crystal-hunter.md), [01:8F40](x2/x2-crystal-hunter.md), [03:EAAD](x2/x2-gator-scroll.md), [04:9DAA](x2/x2-wire-sponge.md), [04:ADDD](x2/x2-magna-centipede.md), [04:C17C](x2/x2-flame-stag.md), [07:BADF](x2/x2-crystal-snail.md), [07:BC9B](x2/x2-crystal-snail.md), [07:C779](x2/x2-bubble-crab.md), [2A:C0FF](x2/x2-boss-damage.md), [2A:C113](x2/x2-boss-damage.md) |
| `08:BA25` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96D7](x2/x2-player-states.md), [08:9795](x2/x2-player-states.md), [08:9800](x2/x2-player-states.md), [08:985C](x2/x2-wall-contact.md), [08:986C](x2/x2-wall-contact.md), [08:9878](x2/x2-wall-contact.md), [08:9B2C](x2/x2-wall-contact.md), [08:9B8B](x2/x2-wall-contact.md), [08:9C3A](x2/x2-wall-contact.md), [08:9E10](x2/x2-air-dash.md), [08:ACCA](x2/x2-speed-burner.md) |
| `00:D9E3` | [x2-air-dash](x2/x2-air-dash.md), [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-strike-chain](x2/x2-strike-chain.md) | [01:89CF](x2/x2-item-tracer.md), [01:996B](x2/x2-strike-chain.md), [01:9982](x2/x2-strike-chain.md), [01:99EB](x2/x2-strike-chain.md), [01:A7D8](x2/x2-strike-chain.md), [01:A7EF](x2/x2-strike-chain.md), [01:A858](x2/x2-strike-chain.md), [02:DCD9](x2/x2-crystal-snail.md), [03:EA89](x2/x2-gator-scroll.md), [08:C610](x2/x2-air-dash.md) |
| `08:D752` | [x2-body-giga-crush](x2/x2-body-giga-crush.md) | [03:B032](x2/x2-morph-moth.md), [03:D3DA](x2/x2-body-giga-crush.md), [04:9CC4](x2/x2-boss-damage.md), [04:AD52](x2/x2-magna-centipede.md), [04:C0B6](x2/x2-flame-stag.md), [07:B62C](x2/x2-crystal-snail.md), [07:CB8E](x2/x2-bubble-crab.md), [07:D82F](x2/x2-sea-canthller.md), [29:94F4](x2/x2-capsule.md) |
| `00:DA97` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [03:B23B](x2/x2-morph-moth.md), [04:A57C](x2/x2-wire-sponge.md), [04:A62C](x2/x2-wire-sponge.md), [04:A7E8](x2/x2-boss-damage.md), [04:A81F](x2/x2-boss-damage.md), [04:A87D](x2/x2-boss-damage.md), [08:C235](x2/x2-speed-burner.md), [2A:C0E3](x2/x2-boss-damage.md) |
| `08:D79A` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md), [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [02:DC96](x2/x2-crystal-snail.md), [03:B02E](x2/x2-morph-moth.md), [04:9CE7](x2/x2-boss-damage.md), [04:ACB5](x2/x2-magna-centipede.md), [04:C0C6](x2/x2-flame-stag.md), [07:B630](x2/x2-crystal-snail.md), [07:CB92](x2/x2-bubble-crab.md), [07:D82B](x2/x2-sea-canthller.md) |
| `00:D9AF` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-wall-contact](x2/x2-wall-contact.md) | [01:8A43](x2/x2-item-tracer.md), [01:A0AB](x2/x2-bubble-splash-orbit.md), [03:B129](x2/x2-morph-moth.md), [04:A8C6](x2/x2-boss-damage.md), [04:A8E4](x2/x2-boss-damage.md), [07:D823](x2/x2-sea-canthller.md), [08:C61F](x2/x2-wall-contact.md) |
| `08:B9B4` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:978C](x2/x2-player-states.md), [08:979D](x2/x2-player-states.md), [08:97F7](x2/x2-player-states.md), [08:980C](x2/x2-player-states.md), [08:9C29](x2/x2-wall-contact.md), [08:9DB8](x2/x2-air-dash.md), [08:A62C](x2/x2-checkpoint-loader.md) |
| `08:BE74` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96BB](x2/x2-player-states.md), [08:9757](x2/x2-player-states.md), [08:97C1](x2/x2-player-states.md), [08:98B5](x2/x2-air-dash.md), [08:9AEF](x2/x2-wall-contact.md), [08:9BB9](x2/x2-buster-storage.md), [08:A75E](x2/x2-intro-door.md) |
| `00:DB1C` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [04:A5C5](x2/x2-wire-sponge.md), [04:A969](x2/x2-wire-sponge.md), [07:BF57](x2/x2-crystal-snail.md), [07:BF9D](x2/x2-crystal-snail.md), [08:F55A](x2/x2-overdrive-ostrich.md), [08:F597](x2/x2-overdrive-ostrich.md) |
| `08:D865` | [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md) | [01:8FBB](x2/x2-crystal-hunter.md), [01:9C4B](x2/x2-strike-chain.md), [01:DCE0](x2/x2-intro-door.md), [02:DD76](x2/x2-crystal-snail.md), [08:D76E](x2/x2-body-giga-crush.md), [08:D7BB](x2/x2-boss-damage.md) |
| `08:DCDD` | [x2-intro-door](x2/x2-intro-door.md) | [01:DDCF](x2/x2-intro-door.md), [04:B7C4](x2/x2-fortress-boss.md), [04:C11C](x2/x2-flame-stag.md), [07:D93D](x2/x2-sea-canthller.md), [29:9592](x2/x2-capsule.md), [29:A2C2](x2/x2-fortress-boss.md) |
| `00:D919` | [x2-air-dash](x2/x2-air-dash.md) | [01:8EC3](x2/x2-crystal-hunter.md), [01:8EE7](x2/x2-crystal-hunter.md), [02:DD25](x2/x2-crystal-snail.md), [03:B0AD](x2/x2-morph-moth.md), [08:C61A](x2/x2-air-dash.md) |
| `00:DB02` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:A801](x2/x2-buster-storage.md), [08:A87C](x2/x2-buster-storage.md), [08:AEA7](x2/x2-buster-storage.md), [08:AFF9](x2/x2-buster-storage.md), [08:B711](x2/x2-buster-storage.md) |
| `00:DB67` | [x2-item-tracer](x2/x2-item-tracer.md) | [01:8A73](x2/x2-item-tracer.md), [01:8DB8](x2/x2-crystal-hunter.md), [01:8E06](x2/x2-crystal-hunter.md), [01:8F73](x2/x2-crystal-hunter.md), [02:DD58](x2/x2-crystal-snail.md) |
| `04:B352` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACE8](x2/x2-magna-centipede.md), [04:AD85](x2/x2-magna-centipede.md), [04:AE0F](x2/x2-magna-centipede.md), [04:AEE0](x2/x2-magna-centipede.md), [04:AF83](x2/x2-magna-centipede.md) |
| `04:B38F` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:AD1B](x2/x2-magna-centipede.md), [04:AD42](x2/x2-magna-centipede.md), [04:ADBB](x2/x2-magna-centipede.md), [04:AEE9](x2/x2-magna-centipede.md), [04:AF9A](x2/x2-magna-centipede.md) |
| `08:B96A` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md) | [08:9701](x2/x2-player-states.md), [08:9798](x2/x2-player-states.md), [08:9803](x2/x2-player-states.md), [08:BB29](x2/x2-air-dash.md), [08:BB38](x2/x2-air-dash.md) |
| `08:C610` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:97A9](x2/x2-player-states.md), [08:9812](x2/x2-player-states.md), [08:9D70](x2/x2-air-dash.md), [08:ACEA](x2/x2-speed-burner.md), [08:AD4C](x2/x2-speed-burner.md) |
| `08:CE4C` | [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CD75](x2/x2-spin-wheel.md), [08:D2E2](x2/x2-terrain-slopes.md), [08:D349](x2/x2-terrain-slopes.md), [08:D3BC](x2/x2-terrain-slopes.md), [08:D427](x2/x2-terrain-slopes.md) |
| `08:D5B5` | [x2-speed-burner](x2/x2-speed-burner.md) | [08:96F2](x2/x2-player-states.md), [08:977B](x2/x2-player-states.md), [08:97E1](x2/x2-player-states.md), [08:9B43](x2/x2-wall-contact.md), [08:ACB1](x2/x2-speed-burner.md) |
| `08:E2E5` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:9C8C](x2/x2-wire-sponge.md), [04:ACA5](x2/x2-magna-centipede.md), [04:C090](x2/x2-flame-stag.md), [07:B5DF](x2/x2-crystal-snail.md), [07:C29F](x2/x2-bubble-crab.md) |
| `08:F6C9` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EE52](x2/x2-overdrive-ostrich.md), [08:EE75](x2/x2-overdrive-ostrich.md), [08:EF4D](x2/x2-overdrive-ostrich.md), [08:EF69](x2/x2-overdrive-ostrich.md), [08:EF88](x2/x2-overdrive-ostrich.md) |
| `00:815F` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-pause-return](x2/x2-pause-return.md) | [00:81DC](x2/x2-boot-scheduler.md), [00:9E7F](x2/x2-checkpoint-loader.md), [00:A24A](x2/x2-pause-return.md), [00:AFD7](x2/x2-boot-scheduler.md) |
| `00:81A0` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-boss-damage](x2/x2-boss-damage.md) | [00:80AA](x2/x2-boot-scheduler.md), [00:81B1](x2/x2-boss-damage.md), [00:AD30](x2/x2-fortress-boss.md), [00:B250](x2/x2-boot-scheduler.md) |
| `00:E690` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:9D78](x2/x2-checkpoint-loader.md), [00:E5EC](x2/x2-checkpoint-loader.md), [00:E660](x2/x2-checkpoint-loader.md), [00:E680](x2/x2-checkpoint-loader.md) |
| `01:9B6C` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9986](x2/x2-strike-chain.md), [01:99EF](x2/x2-strike-chain.md), [01:A7F3](x2/x2-strike-chain.md), [01:A85C](x2/x2-strike-chain.md) |
| `08:B6E7` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:97D8](x2/x2-player-states.md), [08:9B23](x2/x2-wall-contact.md), [08:9BE5](x2/x2-buster-storage.md), [08:9D59](x2/x2-air-dash.md) |
| `08:BD44` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BC60](x2/x2-weapon-slots.md), [08:BC92](x2/x2-weapon-slots.md), [08:BCD5](x2/x2-buster-storage.md), [08:BD19](x2/x2-buster-storage.md) |
| `08:C669` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96C0](x2/x2-player-states.md), [08:97BE](x2/x2-player-states.md), [08:9BC4](x2/x2-buster-storage.md), [08:9D8B](x2/x2-air-dash.md) |
| `08:D351` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D26E](x2/x2-spin-wheel.md), [08:D27F](x2/x2-spin-wheel.md), [08:D286](x2/x2-spin-wheel.md), [08:D29A](x2/x2-spin-wheel.md) |
| `08:D673` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9B49](x2/x2-wall-contact.md), [08:9C0D](x2/x2-wall-contact.md), [08:BB1A](x2/x2-air-dash.md), [08:BBAE](x2/x2-air-dash.md) |
| `2A:BFCB` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:A726](x2/x2-boss-damage.md), [04:A79C](x2/x2-boss-damage.md), [04:A8DA](x2/x2-boss-damage.md), [04:B1D6](x2/x2-magna-centipede.md) |
| `00:80F8` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:80BB](x2/x2-boot-scheduler.md), [00:8128](x2/x2-boot-scheduler.md), [00:8136](x2/x2-boot-scheduler.md) |
| `00:D813` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-proximity](x2/x2-proximity.md) | [01:FD29](x2/x2-dynamic-trigger.md), [29:96BE](x2/x2-capsule.md), [29:AF19](x2/x2-proximity.md) |
| `00:DAE5` | [x2-capsule](x2/x2-capsule.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [03:B2A0](x2/x2-morph-moth.md), [04:B810](x2/x2-fortress-boss.md), [29:974E](x2/x2-capsule.md) |
| `00:DC50` | [x2-proximity](x2/x2-proximity.md) | [00:8EDB](x2/x2-proximity.md), [00:9816](x2/x2-proximity.md), [00:9902](x2/x2-pause-return.md) |
| `01:8F77` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [01:8ED5](x2/x2-crystal-hunter.md), [01:8EF9](x2/x2-crystal-hunter.md), [01:8F11](x2/x2-crystal-hunter.md) |
| `01:8FB1` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [01:8ED2](x2/x2-crystal-hunter.md), [01:8EF6](x2/x2-crystal-hunter.md), [01:8F0E](x2/x2-crystal-hunter.md) |
| `01:9C3A` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9918](x2/x2-strike-chain.md), [01:9978](x2/x2-strike-chain.md), [01:A7E5](x2/x2-strike-chain.md) |
| `01:FD77` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md) | [01:FD3D](x2/x2-dynamic-trigger.md), [01:FD4F](x2/x2-dynamic-trigger.md), [01:FD64](x2/x2-dynamic-trigger.md) |
| `04:BE0B` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [04:B84A](x2/x2-fortress-boss.md), [29:9B32](x2/x2-fortress-boss.md), [29:A2F0](x2/x2-fortress-boss.md) |
| `08:BA47` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9B40](x2/x2-wall-contact.md), [08:9B59](x2/x2-wall-contact.md), [08:9C20](x2/x2-wall-contact.md) |
| `08:BA57` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:9946](x2/x2-wall-contact.md), [08:AEA0](x2/x2-buster-storage.md), [08:AFF2](x2/x2-buster-storage.md) |
| `08:BD51` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:B05B](x2/x2-buster-storage.md), [08:B095](x2/x2-buster-storage.md), [08:BE09](x2/x2-buster-storage.md) |
| `08:BD79` | [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:BC6B](x2/x2-weapon-slots.md), [08:BC9D](x2/x2-weapon-slots.md), [08:BD67](x2/x2-weapon-slots.md) |
| `08:BD9A` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCDD](x2/x2-buster-storage.md), [08:BD21](x2/x2-buster-storage.md), [08:BDF8](x2/x2-buster-storage.md) |
| `08:BDC6` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCF1](x2/x2-buster-storage.md), [08:BD35](x2/x2-buster-storage.md), [08:BE0F](x2/x2-buster-storage.md) |
| `08:C232` | [x2-speed-burner](x2/x2-speed-burner.md) | [08:9D7D](x2/x2-air-dash.md), [08:ACF7](x2/x2-speed-burner.md), [08:AD59](x2/x2-speed-burner.md) |
| `08:C61A` | [x2-air-dash](x2/x2-air-dash.md) | [08:995A](x2/x2-wall-contact.md), [08:9B8E](x2/x2-wall-contact.md), [08:9E19](x2/x2-air-dash.md) |
| `08:D14E` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CE12](x2/x2-spin-wheel.md), [08:CE2F](x2/x2-spin-wheel.md), [08:CE46](x2/x2-spin-wheel.md) |
| `08:D60C` | [x2-air-dash](x2/x2-air-dash.md) | [08:9706](x2/x2-player-states.md), [08:BB5C](x2/x2-air-dash.md), [08:BB84](x2/x2-air-dash.md) |
| `08:E2DF` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-morph-moth](x2/x2-morph-moth.md) | [03:B15D](x2/x2-morph-moth.md), [04:A739](x2/x2-boss-damage.md), [04:AB83](x2/x2-magna-centipede.md) |
| `2A:AECE` | [x2-stage-select](x2/x2-stage-select.md) | [2A:AE6F](x2/x2-stage-select.md), [2A:AE9E](x2/x2-stage-select.md), [2A:AECB](x2/x2-stage-select.md) |
| `00:816B` | [x2-pause-return](x2/x2-pause-return.md) | [00:8613](x2/x2-pause-return.md), [00:C1AB](x2/x2-pause-return.md) |
| `00:9D67` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:8EAD](x2/x2-proximity.md), [00:97E3](x2/x2-proximity.md) |
| `00:DA02` | [x2-intro-door](x2/x2-intro-door.md) | [01:DD82](x2/x2-intro-door.md), [07:B86F](x2/x2-crystal-snail.md) |
| `00:DB4B` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-proximity](x2/x2-proximity.md) | [01:FD2F](x2/x2-dynamic-trigger.md), [29:AF24](x2/x2-proximity.md) |
| `00:DB74` | [x2-proximity](x2/x2-proximity.md) | [00:8EAA](x2/x2-proximity.md), [00:97E0](x2/x2-proximity.md) |
| `00:DCE9` | [x2-proximity](x2/x2-proximity.md) | [00:DC9D](x2/x2-proximity.md), [00:DCD6](x2/x2-proximity.md) |
| `00:DDB3` | [x2-proximity](x2/x2-proximity.md) | [00:DCFC](x2/x2-proximity.md), [00:DD1E](x2/x2-proximity.md) |
| `01:8A77` | [x2-item-tracer](x2/x2-item-tracer.md) | [01:8A00](x2/x2-item-tracer.md), [01:8A26](x2/x2-item-tracer.md) |
| `01:8FA0` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [01:8ECF](x2/x2-crystal-hunter.md), [01:8EF3](x2/x2-crystal-hunter.md) |
| `01:9A4D` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:98C8](x2/x2-strike-chain.md), [01:A74E](x2/x2-strike-chain.md) |
| `01:A0FE` | [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md) | [01:A05D](x2/x2-bubble-splash-orbit.md), [01:A0A2](x2/x2-bubble-splash-orbit.md) |
| `01:FD1F` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md) | [00:F8E9](x2/x2-dynamic-trigger.md), [00:F8F8](x2/x2-dynamic-trigger.md) |
| `04:BE69` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [04:B7CD](x2/x2-fortress-boss.md), [04:B7F0](x2/x2-fortress-boss.md) |
| `05:86E4` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:868A](x2/x2-wheel-gator.md), [05:86B5](x2/x2-wheel-gator.md) |
| `05:86EE` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:868D](x2/x2-wheel-gator.md), [05:86B8](x2/x2-wheel-gator.md) |
| `05:8703` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8691](x2/x2-wheel-gator.md), [05:86BC](x2/x2-wheel-gator.md) |
| `05:870D` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8694](x2/x2-wheel-gator.md), [05:86BF](x2/x2-wheel-gator.md) |
| `05:8732` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:86F1](x2/x2-wheel-gator.md), [05:8710](x2/x2-wheel-gator.md) |
| `07:BFE4` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BC94](x2/x2-crystal-snail.md), [07:BD05](x2/x2-crystal-snail.md) |
| `07:BFF9` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BCBC](x2/x2-crystal-snail.md), [07:BD1E](x2/x2-crystal-snail.md) |
| `07:C090` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BC8F](x2/x2-crystal-snail.md), [07:BD0A](x2/x2-crystal-snail.md) |
| `07:CAC9` | [x2-bubble-crab](x2/x2-bubble-crab.md) | [07:CA11](x2/x2-bubble-crab.md), [07:CA16](x2/x2-bubble-crab.md) |
| `08:98A2` | [x2-air-dash](x2/x2-air-dash.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:986F](x2/x2-wall-contact.md), [08:987B](x2/x2-wall-contact.md) |
| `08:9B9F` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9AEC](x2/x2-wall-contact.md), [08:9B14](x2/x2-wall-contact.md) |
| `08:AD8F` | [x2-speed-burner](x2/x2-speed-burner.md) | [08:ACA5](x2/x2-speed-burner.md), [08:AD24](x2/x2-speed-burner.md) |
| `08:B05F` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:A807](x2/x2-buster-storage.md), [08:AEAD](x2/x2-buster-storage.md) |
| `08:B078` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:A882](x2/x2-buster-storage.md), [08:AFFF](x2/x2-buster-storage.md) |
| `08:B0A7` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AE9D](x2/x2-buster-storage.md), [08:AFEF](x2/x2-buster-storage.md) |
| `08:BA6B` | [x2-air-dash](x2/x2-air-dash.md) | [08:BB3F](x2/x2-air-dash.md), [08:BBCD](x2/x2-air-dash.md) |
| `08:BA79` | [x2-air-dash](x2/x2-air-dash.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:9D6D](x2/x2-air-dash.md), [08:AD49](x2/x2-speed-burner.md) |
| `08:BA8E` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9B6D](x2/x2-wall-contact.md), [08:9C55](x2/x2-wall-contact.md) |
| `08:BAA4` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCEC](x2/x2-buster-storage.md), [08:BD30](x2/x2-buster-storage.md) |
| `08:BAB2` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCF6](x2/x2-buster-storage.md), [08:BD3A](x2/x2-buster-storage.md) |
| `08:BB49` | [x2-air-dash](x2/x2-air-dash.md) | [08:BB24](x2/x2-air-dash.md), [08:BBB8](x2/x2-air-dash.md) |
| `08:BB65` | [x2-air-dash](x2/x2-air-dash.md) | [08:BB33](x2/x2-air-dash.md), [08:BBC4](x2/x2-air-dash.md) |
| `08:BD5D` | [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:BCD8](x2/x2-buster-storage.md), [08:BD1C](x2/x2-buster-storage.md) |
| `08:C3BF` | [x2-speed-burner](x2/x2-speed-burner.md) | [08:ACB7](x2/x2-speed-burner.md), [08:ACC5](x2/x2-speed-burner.md) |
| `08:C400` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BD4E](x2/x2-buster-storage.md), [08:BD57](x2/x2-buster-storage.md) |
| `08:C61F` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9C6A](x2/x2-wall-contact.md), [08:A621](x2/x2-checkpoint-loader.md) |
| `08:CC3C` | [x2-sea-canthller](x2/x2-sea-canthller.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CBB2](x2/x2-spin-wheel.md), [08:CC28](x2/x2-sea-canthller.md) |
| `08:CEA8` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D19E](x2/x2-spin-wheel.md), [08:D1A6](x2/x2-spin-wheel.md) |
| `08:D6FA` | [x2-player-states](x2/x2-player-states.md) | [08:D722](x2/x2-player-states.md), [08:D73A](x2/x2-player-states.md) |
| `08:D71C` | [x2-player-states](x2/x2-player-states.md) | [08:9430](x2/x2-player-states.md), [08:BE9B](x2/x2-player-states.md) |
| `08:E2F1` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:A74C](x2/x2-boss-damage.md), [04:B1ED](x2/x2-magna-centipede.md) |
| `29:974B` | [x2-capsule](x2/x2-capsule.md) | [29:95D9](x2/x2-capsule.md), [29:961F](x2/x2-capsule.md) |
| `2A:AD62` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF13](x2/x2-stage-select.md), [00:BFE4](x2/x2-stage-select.md) |
| `2A:ADA5` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF17](x2/x2-stage-select.md), [00:BFE8](x2/x2-stage-select.md) |
| `2A:ADF2` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF1B](x2/x2-stage-select.md), [00:BFEC](x2/x2-stage-select.md) |
| `2A:C158` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:BFE0](x2/x2-boss-damage.md), [2A:C029](x2/x2-boss-damage.md) |
| `7E:2596` | [x2-interrupts](x2/x2-interrupts.md) | [08:803A](x2/x2-interrupts.md), [08:84C2](x2/x2-interrupts.md) |
| `00:80BE` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:8012](x2/x2-boot-scheduler.md) |
| `00:81AC` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:C01D](x2/x2-boss-damage.md) |
| `00:8568` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:80AD](x2/x2-boot-scheduler.md) |
| `00:85FD` | [x2-pause-return](x2/x2-pause-return.md) | [00:997D](x2/x2-pause-return.md) |
| `00:A231` | [x2-pause-return](x2/x2-pause-return.md) | [00:9980](x2/x2-pause-return.md) |
| `00:AD18` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [04:B7E7](x2/x2-fortress-boss.md) |
| `00:AD1C` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:AD18](x2/x2-fortress-boss.md) |
| `00:AFB6` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:81D9](x2/x2-boot-scheduler.md) |
| `00:B1A8` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md) | [01:FDEF](x2/x2-dynamic-trigger.md) |
| `00:B1B2` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md) | [00:B1AD](x2/x2-dynamic-trigger.md) |
| `00:B23F` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:AFD4](x2/x2-boot-scheduler.md) |
| `00:BC69` | [x2-stage-select](x2/x2-stage-select.md) | [00:96F2](x2/x2-stage-select.md) |
| `00:C0B0` | [x2-pause-return](x2/x2-pause-return.md) | [00:9983](x2/x2-pause-return.md) |
| `00:CE41` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:8016](x2/x2-boot-scheduler.md) |
| `00:CFF1` | [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-intro-door](x2/x2-intro-door.md) | [00:CFAD](x2/x2-gator-scroll.md) |
| `00:CFFB` | [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-intro-door](x2/x2-intro-door.md) | [00:CFD1](x2/x2-intro-door.md) |
| `00:D0A0` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md) | [00:CEBA](x2/x2-spin-wheel.md) |
| `00:D0C2` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md) | [00:CEB5](x2/x2-spin-wheel.md) |
| `00:D0F0` | [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:D0AC](x2/x2-crystal-hunter.md) |
| `00:D0FA` | [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:D0D0](x2/x2-item-tracer.md) |
| `00:D1AA` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:D166](x2/x2-crystal-snail.md) |
| `00:D1C1` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:CEEE](x2/x2-wheel-gator.md) |
| `00:D1E3` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [00:CEE9](x2/x2-wheel-gator.md) |
| `00:D211` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-wheel-gator](x2/x2-wheel-gator.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:D1CD](x2/x2-crystal-snail.md) |
| `00:D21B` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-wheel-gator](x2/x2-wheel-gator.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:D1F1](x2/x2-magna-centipede.md) |
| `00:DA70` | [x2-proximity](x2/x2-proximity.md) | [00:DD51](x2/x2-proximity.md) |
| `00:DA7D` | [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [03:B0DF](x2/x2-morph-moth.md) |
| `00:DB8B` | [x2-proximity](x2/x2-proximity.md) | [00:9F33](x2/x2-proximity.md) |
| `00:DD34` | [x2-proximity](x2/x2-proximity.md) | [00:DDB0](x2/x2-proximity.md) |
| `00:DE60` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE5A](x2/x2-camera-scroll.md) |
| `00:DE7F` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE57](x2/x2-camera-scroll.md) |
| `00:DE9E` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE54](x2/x2-camera-scroll.md) |
| `00:DEBD` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE51](x2/x2-camera-scroll.md) |
| `00:E009` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EA65](x2/x2-gator-scroll.md) |
| `00:E08F` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE5D](x2/x2-camera-scroll.md) |
| `00:E104` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [00:DDF0](x2/x2-gator-scroll.md) |
| `00:E166` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DDFD](x2/x2-camera-scroll.md) |
| `00:E52E` | [x2-pause-return](x2/x2-pause-return.md) | [00:98F3](x2/x2-pause-return.md) |
| `00:E5E2` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:9E82](x2/x2-checkpoint-loader.md) |
| `00:E65B` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:9CC6](x2/x2-checkpoint-loader.md) |
| `00:E67B` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [08:A628](x2/x2-checkpoint-loader.md) |
| `01:820B` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:E655](x2/x2-checkpoint-loader.md) |
| `01:820F` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [01:820B](x2/x2-checkpoint-loader.md) |
| `01:8963` | [x2-item-tracer](x2/x2-item-tracer.md) | [00:F963](x2/x2-item-tracer.md) |
| `01:8D1C` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [00:F97C](x2/x2-crystal-hunter.md) |
| `01:9816` | [x2-strike-chain](x2/x2-strike-chain.md) | [00:F995](x2/x2-strike-chain.md) |
| `01:9B1D` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9B86](x2/x2-strike-chain.md) |
| `01:9B29` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9B6C](x2/x2-strike-chain.md) |
| `01:9C6A` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9C46](x2/x2-strike-chain.md) |
| `01:A6A4` | [x2-strike-chain](x2/x2-strike-chain.md) | [00:F9C2](x2/x2-strike-chain.md) |
| `01:A733` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:A899](x2/x2-strike-chain.md) |
| `01:CDB5` | [x2-capsule](x2/x2-capsule.md) | [01:CD9C](x2/x2-capsule.md) |
| `01:CDF0` | [x2-capsule](x2/x2-capsule.md) | [01:CDE8](x2/x2-capsule.md) |
| `01:DC93` | [x2-intro-door](x2/x2-intro-door.md) | [00:F5EA](x2/x2-intro-door.md) |
| `01:FD88` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md) | [01:FDE1](x2/x2-dynamic-trigger.md) |
| `02:DC2D` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:FAD9](x2/x2-crystal-snail.md) |
| `02:DD5C` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [02:DD29](x2/x2-crystal-snail.md) |
| `02:DD65` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [02:DC93](x2/x2-crystal-snail.md) |
| `03:EA4B` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [00:F63A](x2/x2-gator-scroll.md) |
| `04:9A29` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:FD0D](x2/x2-wire-sponge.md) |
| `04:A739` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:A8D7](x2/x2-boss-damage.md) |
| `04:A8ED` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:9D36](x2/x2-boss-damage.md) |
| `04:A969` | [x2-wire-sponge](x2/x2-wire-sponge.md) | [04:A60A](x2/x2-wire-sponge.md) |
| `04:A9B0` | [x2-wire-sponge](x2/x2-wire-sponge.md) | [04:A54A](x2/x2-wire-sponge.md) |
| `04:AB67` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [00:FD5E](x2/x2-magna-centipede.md) |
| `04:AD45` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACBB](x2/x2-magna-centipede.md) |
| `04:B379` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACB2](x2/x2-magna-centipede.md) |
| `04:B48D` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:AD45](x2/x2-magna-centipede.md) |
| `04:B70B` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:AD27](x2/x2-magna-centipede.md) |
| `04:B793` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FD68](x2/x2-fortress-boss.md) |
| `04:BE8F` | [x2-flame-stag](x2/x2-flame-stag.md) | [00:FD72](x2/x2-flame-stag.md) |
| `04:CAC1` | [x2-flame-stag](x2/x2-flame-stag.md) | [04:C0F6](x2/x2-flame-stag.md) |
| `05:8639` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:FDB3](x2/x2-wheel-gator.md) |
| `05:871C` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8672](x2/x2-wheel-gator.md) |
| `05:8753` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8705](x2/x2-wheel-gator.md) |
| `05:875A` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:86E6](x2/x2-wheel-gator.md) |
| `05:8773` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:870D](x2/x2-wheel-gator.md) |
| `05:8788` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:86EE](x2/x2-wheel-gator.md) |
| `05:87AF` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8651](x2/x2-wheel-gator.md) |
| `05:87CC` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:87B9](x2/x2-wheel-gator.md) |
| `07:B3D3` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:FCEF](x2/x2-crystal-snail.md) |
| `07:BF19` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:B693](x2/x2-crystal-snail.md) |
| `07:BF57` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BB42](x2/x2-crystal-snail.md) |
| `07:BF9D` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BB9F](x2/x2-crystal-snail.md) |
| `08:9428` | [x2-player-states](x2/x2-player-states.md), [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:CEA4](x2/x2-player-states.md) |
| `08:9827` | [x2-player-states](x2/x2-player-states.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:97EA](x2/x2-player-states.md) |
| `08:B034` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AE9A](x2/x2-buster-storage.md) |
| `08:B047` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AFEC](x2/x2-buster-storage.md) |
| `08:B837` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:B717](x2/x2-buster-storage.md) |
| `08:B926` | [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:B885](x2/x2-weapon-slots.md) |
| `08:B99E` | [x2-intro-door](x2/x2-intro-door.md), [x2-player-states](x2/x2-player-states.md) | [08:9615](x2/x2-air-dash.md) |
| `08:B9BF` | [x2-air-dash](x2/x2-air-dash.md) | [08:9DCA](x2/x2-air-dash.md) |
| `08:BA72` | [x2-air-dash](x2/x2-air-dash.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:ACE7](x2/x2-speed-burner.md) |
| `08:BAAB` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BE0C](x2/x2-buster-storage.md) |
| `08:BAB9` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BE14](x2/x2-buster-storage.md) |
| `08:BAE7` | [x2-air-dash](x2/x2-air-dash.md) | [08:9608](x2/x2-air-dash.md) |
| `08:BB8D` | [x2-air-dash](x2/x2-air-dash.md) | [08:960B](x2/x2-air-dash.md) |
| `08:BBD1` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:9602](x2/x2-air-dash.md) |
| `08:BDDF` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BBD1](x2/x2-buster-storage.md) |
| `08:BE9B` | [x2-player-states](x2/x2-player-states.md) | [08:980F](x2/x2-player-states.md) |
| `08:BECC` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [08:946D](x2/x2-player-states.md) |
| `08:C171` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9C6D](x2/x2-wall-contact.md) |
| `08:C2ED` | [x2-air-dash](x2/x2-air-dash.md) | [08:9D68](x2/x2-air-dash.md) |
| `08:C314` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:CF1A](x2/x2-checkpoint-loader.md) |
| `08:CB6F` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D15A](x2/x2-spin-wheel.md) |
| `08:CC28` | [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A8B3](x2/x2-sea-canthller.md) |
| `08:CD8D` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CD78](x2/x2-spin-wheel.md) |
| `08:D5A9` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D19B](x2/x2-spin-wheel.md) |
| `08:D685` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:D673](x2/x2-wall-contact.md) |
| `08:D692` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:D679](x2/x2-wall-contact.md) |
| `08:D963` | [x2-body-giga-crush](x2/x2-body-giga-crush.md) | [08:D774](x2/x2-body-giga-crush.md) |
| `08:DA15` | [x2-body-giga-crush](x2/x2-body-giga-crush.md) | [08:D9CC](x2/x2-body-giga-crush.md) |
| `08:DA9B` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [08:D7C1](x2/x2-boss-damage.md) |
| `08:DC64` | [x2-intro-door](x2/x2-intro-door.md) | [01:DCE9](x2/x2-intro-door.md) |
| `08:DC9C` | [x2-intro-door](x2/x2-intro-door.md) | [01:DDCB](x2/x2-intro-door.md) |
| `08:DE7F` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EA56](x2/x2-gator-scroll.md) |
| `08:DEB4` | [x2-item-tracer](x2/x2-item-tracer.md) | [01:89DF](x2/x2-item-tracer.md) |
| `08:DF90` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EABA](x2/x2-gator-scroll.md) |
| `08:F55A` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EE5E](x2/x2-overdrive-ostrich.md) |
| `08:F594` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EF71](x2/x2-overdrive-ostrich.md) |
| `08:FB06` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [00:FB0B](x2/x2-overdrive-ostrich.md) |
| `29:9ADB` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FE08](x2/x2-fortress-boss.md) |
| `29:A295` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FE1C](x2/x2-fortress-boss.md) |
| `2A:A811` | [x2-sea-canthller](x2/x2-sea-canthller.md) | [07:D980](x2/x2-sea-canthller.md) |
| `2A:A867` | [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A8E8](x2/x2-sea-canthller.md) |
| `2A:A8EB` | [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A84B](x2/x2-sea-canthller.md) |
| `2A:AB3F` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF2B](x2/x2-stage-select.md) |
| `2A:ABA2` | [x2-stage-select](x2/x2-stage-select.md) | [00:BD25](x2/x2-stage-select.md) |
| `2A:C0DC` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:C04F](x2/x2-boss-damage.md) |
| `2A:C12A` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:C052](x2/x2-boss-damage.md) |
| `7E:22E0` | [x2-interrupts](x2/x2-interrupts.md) | [08:8024](x2/x2-interrupts.md) |

## Targets without a listing (157)

| Target | Reviews | Sites |
| --- | --- | --- |
| `08:C690` | — | [01:89A8](x2/x2-item-tracer.md), [01:8A21](x2/x2-item-tracer.md), [01:8E65](x2/x2-crystal-hunter.md), [01:8E7D](x2/x2-crystal-hunter.md), [01:990F](x2/x2-strike-chain.md), [01:9944](x2/x2-strike-chain.md), [01:A06A](x2/x2-bubble-splash-orbit.md), [01:A795](x2/x2-strike-chain.md), [01:A7B8](x2/x2-strike-chain.md), [01:CDC7](x2/x2-capsule.md), [01:DCCC](x2/x2-intro-door.md), [01:DD95](x2/x2-intro-door.md), [02:DC6E](x2/x2-crystal-snail.md), [02:DCEC](x2/x2-crystal-snail.md), [02:DD53](x2/x2-crystal-snail.md), [03:B06B](x2/x2-morph-moth.md), [03:B28C](x2/x2-morph-moth.md), [04:A50B](x2/x2-boss-damage.md), [04:A569](x2/x2-wire-sponge.md), [04:A5B2](x2/x2-wire-sponge.md), [04:A658](x2/x2-wire-sponge.md), [04:A71D](x2/x2-boss-damage.md), [04:A770](x2/x2-boss-damage.md), [04:A7BD](x2/x2-boss-damage.md), [04:A7E2](x2/x2-boss-damage.md), [04:A867](x2/x2-boss-damage.md), [04:A8B8](x2/x2-boss-damage.md), [04:B0F8](x2/x2-magna-centipede.md), [04:B35F](x2/x2-magna-centipede.md), [04:C077](x2/x2-flame-stag.md), [04:C199](x2/x2-flame-stag.md), [04:C1E9](x2/x2-flame-stag.md), [04:C21C](x2/x2-flame-stag.md), [04:C314](x2/x2-flame-stag.md), [07:B660](x2/x2-crystal-snail.md), [07:BB0F](x2/x2-crystal-snail.md), [07:BB24](x2/x2-crystal-snail.md), [07:BB9B](x2/x2-crystal-snail.md), [07:BCB8](x2/x2-crystal-snail.md), [07:BD36](x2/x2-crystal-snail.md), [07:C8D2](x2/x2-bubble-crab.md), [07:C976](x2/x2-bubble-crab.md), [07:C9FB](x2/x2-bubble-crab.md), [08:EE4E](x2/x2-overdrive-ostrich.md), [08:EE71](x2/x2-overdrive-ostrich.md), [08:EF10](x2/x2-overdrive-ostrich.md), [08:EF65](x2/x2-overdrive-ostrich.md), [08:EF84](x2/x2-overdrive-ostrich.md), [29:94E8](x2/x2-capsule.md) |
| `08:C673` | — | [01:89BA](x2/x2-item-tracer.md), [01:8E9C](x2/x2-crystal-hunter.md), [01:8F0A](x2/x2-crystal-hunter.md), [01:9913](x2/x2-strike-chain.md), [01:996F](x2/x2-strike-chain.md), [01:A0AF](x2/x2-bubble-splash-orbit.md), [01:A799](x2/x2-strike-chain.md), [01:A7DC](x2/x2-strike-chain.md), [01:CDCC](x2/x2-capsule.md), [01:DD4F](x2/x2-intro-door.md), [01:DDBB](x2/x2-intro-door.md), [03:B049](x2/x2-morph-moth.md), [04:A556](x2/x2-wire-sponge.md), [04:A5A7](x2/x2-wire-sponge.md), [04:A5F7](x2/x2-wire-sponge.md), [04:A667](x2/x2-wire-sponge.md), [04:A72A](x2/x2-boss-damage.md), [04:A7CF](x2/x2-boss-damage.md), [04:A8A9](x2/x2-boss-damage.md), [04:A8CA](x2/x2-boss-damage.md), [04:A8E8](x2/x2-boss-damage.md), [04:C087](x2/x2-flame-stag.md), [04:C22C](x2/x2-flame-stag.md), [04:C24B](x2/x2-flame-stag.md), [07:BB28](x2/x2-crystal-snail.md), [07:BB48](x2/x2-crystal-snail.md), [07:BD45](x2/x2-crystal-snail.md), [07:CA25](x2/x2-bubble-crab.md), [07:CA38](x2/x2-bubble-crab.md), [08:F6C9](x2/x2-overdrive-ostrich.md), [29:9506](x2/x2-capsule.md), [29:96C8](x2/x2-capsule.md), [2A:AD9C](x2/x2-stage-select.md), [2A:ADE9](x2/x2-stage-select.md) |
| `00:851E` | — | [01:8A5C](x2/x2-item-tracer.md), [01:8E77](x2/x2-crystal-hunter.md), [01:8F60](x2/x2-crystal-hunter.md), [01:CDC1](x2/x2-capsule.md), [02:DCB6](x2/x2-crystal-snail.md), [02:DCE6](x2/x2-crystal-snail.md), [02:DD15](x2/x2-crystal-snail.md), [02:DD49](x2/x2-crystal-snail.md), [03:B0C3](x2/x2-morph-moth.md), [03:B0D9](x2/x2-morph-moth.md), [03:B21A](x2/x2-morph-moth.md), [04:9CEF](x2/x2-boss-damage.md), [04:A535](x2/x2-wire-sponge.md), [04:A576](x2/x2-wire-sponge.md), [04:A5C1](x2/x2-wire-sponge.md), [04:A606](x2/x2-wire-sponge.md), [04:AC9E](x2/x2-magna-centipede.md), [04:AEF0](x2/x2-magna-centipede.md), [04:B10C](x2/x2-magna-centipede.md), [04:C060](x2/x2-flame-stag.md), [04:C0CE](x2/x2-flame-stag.md), [07:B655](x2/x2-crystal-snail.md), [07:BB1E](x2/x2-crystal-snail.md), [07:CA21](x2/x2-bubble-crab.md), [07:D986](x2/x2-sea-canthller.md), [08:DAF9](x2/x2-boss-damage.md), [08:DB0D](x2/x2-boss-damage.md), [08:DB9E](x2/x2-boss-damage.md), [08:EE63](x2/x2-overdrive-ostrich.md), [08:EF76](x2/x2-overdrive-ostrich.md), [29:958E](x2/x2-capsule.md), [2A:C047](x2/x2-boss-damage.md) |
| `00:8549` | — | [00:BFAE](x2/x2-stage-select.md), [00:BFD8](x2/x2-stage-select.md), [00:C1A0](x2/x2-pause-return.md), [01:DD4A](x2/x2-intro-door.md), [01:DDAF](x2/x2-intro-door.md), [01:DDB6](x2/x2-intro-door.md), [07:BB3E](x2/x2-crystal-snail.md), [07:BF34](x2/x2-crystal-snail.md), [08:9AA3](x2/x2-wall-contact.md), [08:9BB5](x2/x2-buster-storage.md), [08:9D12](x2/x2-air-dash.md), [08:A601](x2/x2-checkpoint-loader.md), [08:AC8E](x2/x2-speed-burner.md), [08:AD0D](x2/x2-speed-burner.md), [08:B09A](x2/x2-buster-storage.md), [08:B72D](x2/x2-weapon-slots.md), [08:BBF9](x2/x2-weapon-slots.md), [08:BC4E](x2/x2-weapon-slots.md), [08:BD4A](x2/x2-buster-storage.md), [08:BE6F](x2/x2-buster-storage.md), [08:D9BD](x2/x2-body-giga-crush.md), [08:D9DC](x2/x2-body-giga-crush.md), [2A:AB9B](x2/x2-stage-select.md) |
| `08:C65A` | — | [08:96CE](x2/x2-player-states.md), [08:9763](x2/x2-player-states.md), [08:97C9](x2/x2-player-states.md), [08:98C0](x2/x2-air-dash.md), [08:98CA](x2/x2-air-dash.md), [08:9AC9](x2/x2-wall-contact.md), [08:9B87](x2/x2-wall-contact.md), [08:9BD6](x2/x2-buster-storage.md), [08:9D1E](x2/x2-air-dash.md), [08:9DA0](x2/x2-air-dash.md), [08:9DF4](x2/x2-air-dash.md), [08:A607](x2/x2-checkpoint-loader.md), [08:A61E](x2/x2-checkpoint-loader.md), [08:A75B](x2/x2-intro-door.md), [08:A76B](x2/x2-intro-door.md), [08:AC9A](x2/x2-speed-burner.md), [08:AD19](x2/x2-speed-burner.md) |
| `00:8457` | — | [00:BD2D](x2/x2-stage-select.md), [00:BD39](x2/x2-stage-select.md), [04:AC92](x2/x2-magna-centipede.md), [04:B86D](x2/x2-fortress-boss.md), [04:C083](x2/x2-flame-stag.md), [08:E2F4](x2/x2-boss-damage.md), [29:9B4D](x2/x2-fortress-boss.md), [29:A312](x2/x2-fortress-boss.md) |
| `08:CB60` | — | [08:D5CA](x2/x2-speed-burner.md), [08:D5DE](x2/x2-speed-burner.md), [08:D5F2](x2/x2-speed-burner.md), [08:D62D](x2/x2-air-dash.md), [08:D645](x2/x2-air-dash.md), [08:D6B5](x2/x2-wall-contact.md), [08:D6CB](x2/x2-wall-contact.md), [08:D6E1](x2/x2-wall-contact.md) |
| `08:C9B8` | — | [01:8E0A](x2/x2-crystal-hunter.md), [01:A0B3](x2/x2-bubble-splash-orbit.md), [01:CDAD](x2/x2-capsule.md), [07:B877](x2/x2-crystal-snail.md), [08:FC3A](x2/x2-overdrive-ostrich.md), [29:93D0](x2/x2-capsule.md) |
| `00:D98D` | — | [04:A7A5](x2/x2-boss-damage.md), [04:C1F7](x2/x2-flame-stag.md), [08:EE39](x2/x2-overdrive-ostrich.md), [08:EE56](x2/x2-overdrive-ostrich.md), [08:EF51](x2/x2-overdrive-ostrich.md) |
| `01:8011` | — | [01:DCFE](x2/x2-intro-door.md), [08:C40B](x2/x2-buster-storage.md), [29:9582](x2/x2-capsule.md), [29:95F7](x2/x2-capsule.md), [29:9605](x2/x2-capsule.md) |
| `08:B79A` | — | [08:96E9](x2/x2-player-states.md), [08:9772](x2/x2-player-states.md), [08:9ADC](x2/x2-wall-contact.md), [08:9DAF](x2/x2-air-dash.md), [08:9E03](x2/x2-air-dash.md) |
| `08:B957` | — | [08:9747](x2/x2-player-states.md), [08:97AE](x2/x2-player-states.md), [08:9AE1](x2/x2-wall-contact.md), [08:9DCF](x2/x2-air-dash.md), [08:9E1E](x2/x2-air-dash.md) |
| `08:B9C8` | — | [08:96F8](x2/x2-player-states.md), [08:9781](x2/x2-player-states.md), [08:97E7](x2/x2-player-states.md), [08:9DC1](x2/x2-air-dash.md), [08:ACBC](x2/x2-speed-burner.md) |
| `00:84FB` | — | [00:C335](x2/x2-pause-return.md), [01:DD3E](x2/x2-intro-door.md), [01:DD44](x2/x2-intro-door.md), [2A:BFEF](x2/x2-boss-damage.md) |
| `00:DA22` | — | [04:B82B](x2/x2-fortress-boss.md), [04:BEFD](x2/x2-flame-stag.md), [29:9B04](x2/x2-fortress-boss.md), [29:A2BE](x2/x2-fortress-boss.md) |
| `01:9ABF` | — | [01:98CE](x2/x2-strike-chain.md), [01:990A](x2/x2-strike-chain.md), [01:A754](x2/x2-strike-chain.md), [01:A790](x2/x2-strike-chain.md) |
| `07:BDC6` | — | [07:BAEA](x2/x2-crystal-snail.md), [07:BAF9](x2/x2-crystal-snail.md), [07:BAFC](x2/x2-crystal-snail.md), [07:BAFF](x2/x2-crystal-snail.md) |
| `08:B930` | — | [08:9823](x2/x2-player-states.md), [08:9B93](x2/x2-wall-contact.md), [08:9BEA](x2/x2-wall-contact.md), [08:9D82](x2/x2-air-dash.md) |
| `08:B97C` | — | [08:96C3](x2/x2-player-states.md), [08:9D16](x2/x2-air-dash.md), [08:AC92](x2/x2-speed-burner.md), [08:AD11](x2/x2-speed-burner.md) |
| `00:849D` | — | [04:B867](x2/x2-fortress-boss.md), [29:9B47](x2/x2-fortress-boss.md), [29:A303](x2/x2-fortress-boss.md) |
| `00:D25A` | — | [00:9967](x2/x2-pause-return.md), [00:C0BF](x2/x2-pause-return.md), [00:C382](x2/x2-pause-return.md) |
| `00:D834` | — | [00:CFDA](x2/x2-intro-door.md), [00:D1FA](x2/x2-magna-centipede.md), [29:93D4](x2/x2-capsule.md) |
| `01:892B` | — | [01:9877](x2/x2-strike-chain.md), [01:A6F9](x2/x2-strike-chain.md), [01:A79D](x2/x2-strike-chain.md) |
| `04:B394` | — | [04:ACA2](x2/x2-magna-centipede.md), [04:AEF7](x2/x2-magna-centipede.md), [04:AFA0](x2/x2-magna-centipede.md) |
| `04:B399` | — | [04:AE0A](x2/x2-magna-centipede.md), [04:AEDB](x2/x2-magna-centipede.md), [04:AF68](x2/x2-magna-centipede.md) |
| `08:C65F` | — | [08:A62F](x2/x2-checkpoint-loader.md), [08:ACFA](x2/x2-speed-burner.md), [08:AD5C](x2/x2-speed-burner.md) |
| `08:CEB5` | — | [08:CE7A](x2/x2-terrain-slopes.md), [08:CE8E](x2/x2-terrain-slopes.md), [08:CEA2](x2/x2-terrain-slopes.md) |
| `08:DC3C` | — | [04:B70F](x2/x2-magna-centipede.md), [04:C118](x2/x2-flame-stag.md), [04:C1A9](x2/x2-flame-stag.md) |
| `08:DD02` | — | [04:AC86](x2/x2-magna-centipede.md), [04:C071](x2/x2-flame-stag.md), [07:D9E1](x2/x2-sea-canthller.md) |
| `00:E26D` | — | [07:CB7E](x2/x2-bubble-crab.md), [2A:C162](x2/x2-boss-damage.md) |
| `01:9A7E` | — | [01:98CB](x2/x2-strike-chain.md), [01:A751](x2/x2-strike-chain.md) |
| `01:9BCF` | — | [01:98B1](x2/x2-strike-chain.md), [01:A733](x2/x2-strike-chain.md) |
| `01:9C01` | — | [01:9904](x2/x2-strike-chain.md), [01:A78A](x2/x2-strike-chain.md) |
| `01:DE92` | — | [01:DD33](x2/x2-intro-door.md), [01:DD5C](x2/x2-intro-door.md) |
| `04:B2EB` | — | [04:ACCB](x2/x2-magna-centipede.md), [04:ACFF](x2/x2-magna-centipede.md) |
| `07:8937` | — | [07:8599](x2/x2-spin-wheel.md), [07:866F](x2/x2-spin-wheel.md) |
| `07:CFF4` | — | [07:CCE8](x2/x2-bubble-crab.md), [07:CD41](x2/x2-bubble-crab.md) |
| `07:D081` | — | [07:CCC9](x2/x2-bubble-crab.md), [07:CD07](x2/x2-bubble-crab.md) |
| `08:BA64` | — | [08:BB30](x2/x2-air-dash.md), [08:BBC1](x2/x2-air-dash.md) |
| `08:BEB3` | — | [08:9865](x2/x2-wall-contact.md), [08:994F](x2/x2-wall-contact.md) |
| `08:CC7F` | — | [01:8F8E](x2/x2-crystal-hunter.md), [02:DC8B](x2/x2-crystal-snail.md) |
| `08:D651` | — | [01:8F92](x2/x2-crystal-hunter.md), [02:DC8F](x2/x2-crystal-snail.md) |
| `08:DBE4` | — | [08:9B64](x2/x2-wall-contact.md), [08:9C4C](x2/x2-wall-contact.md) |
| `08:DF21` | — | [01:DD27](x2/x2-intro-door.md), [29:9588](x2/x2-capsule.md) |
| `08:DF87` | — | [02:DCC0](x2/x2-crystal-snail.md), [03:B0BD](x2/x2-morph-moth.md) |
| `08:DFA9` | — | [01:8EB1](x2/x2-crystal-hunter.md), [03:B0D3](x2/x2-morph-moth.md) |
| `08:DFF5` | — | [01:8F66](x2/x2-crystal-hunter.md), [01:A868](x2/x2-strike-chain.md) |
| `08:E167` | — | [01:8DAE](x2/x2-crystal-hunter.md), [01:8E33](x2/x2-crystal-hunter.md) |
| `29:96D1` | — | [29:95C1](x2/x2-capsule.md), [29:95E3](x2/x2-capsule.md) |
| `29:9771` | — | [29:95DE](x2/x2-capsule.md), [29:960E](x2/x2-capsule.md) |
| `2A:AF38` | — | [00:BF1F](x2/x2-stage-select.md), [00:BFF0](x2/x2-stage-select.md) |
| `2A:B275` | — | [00:BF27](x2/x2-stage-select.md), [00:BFF4](x2/x2-stage-select.md) |
| `7E:2043` | — | [08:830B](x2/x2-interrupts.md), [08:833F](x2/x2-interrupts.md) |
| `7E:219D` | — | [08:830E](x2/x2-interrupts.md), [08:8342](x2/x2-interrupts.md) |
| `7E:2683` | — | [01:8A07](x2/x2-item-tracer.md), [01:8A2D](x2/x2-item-tracer.md) |
| `00:8507` | — | [00:9F67](x2/x2-pause-return.md) |
| `00:859D` | — | [00:96C5](x2/x2-stage-select.md) |
| `00:8619` | — | [00:C342](x2/x2-pause-return.md) |
| `00:861F` | — | [00:C351](x2/x2-pause-return.md) |
| `00:86CD` | — | [00:96CE](x2/x2-stage-select.md) |
| `00:87AF` | — | [00:9E7C](x2/x2-checkpoint-loader.md) |
| `00:87FC` | — | [00:96CB](x2/x2-stage-select.md) |
| `00:9947` | — | [00:98EB](x2/x2-pause-return.md) |
| `00:9F3E` | — | [00:9905](x2/x2-pause-return.md) |
| `00:9F9D` | — | [00:9F72](x2/x2-pause-return.md) |
| `00:9FBC` | — | [00:995C](x2/x2-pause-return.md) |
| `00:A195` | — | [00:9964](x2/x2-pause-return.md) |
| `00:B3A9` | — | [00:DE04](x2/x2-camera-scroll.md) |
| `00:C46E` | — | [00:C38F](x2/x2-pause-return.md) |
| `00:C4EC` | — | [00:C183](x2/x2-pause-return.md) |
| `00:C622` | — | [00:C197](x2/x2-pause-return.md) |
| `00:C6F9` | — | [00:C39F](x2/x2-pause-return.md) |
| `00:C7CA` | — | [00:C3A2](x2/x2-pause-return.md) |
| `00:CB7E` | — | [00:C3A5](x2/x2-pause-return.md) |
| `00:CE73` | — | [00:98FF](x2/x2-pause-return.md) |
| `00:DA55` | — | [00:96C8](x2/x2-stage-select.md) |
| `00:DAB1` | — | [01:8F21](x2/x2-crystal-hunter.md) |
| `00:DDDC` | — | [00:CF26](x2/x2-checkpoint-loader.md) |
| `00:E135` | — | [00:DDFA](x2/x2-gator-scroll.md) |
| `00:E56B` | — | [00:E557](x2/x2-pause-return.md) |
| `01:8000` | — | [29:9579](x2/x2-capsule.md) |
| `01:9A9D` | — | [01:9907](x2/x2-strike-chain.md) |
| `01:A8BA` | — | [01:A78D](x2/x2-strike-chain.md) |
| `01:CEAE` | — | [00:FAD4](x2/x2-crystal-snail.md) |
| `01:DDF3` | — | [01:DDC8](x2/x2-intro-door.md) |
| `03:B364` | — | [03:B046](x2/x2-morph-moth.md) |
| `03:B463` | — | [03:ABF0](x2/x2-morph-moth.md) |
| `04:B2E4` | — | [04:AD5B](x2/x2-magna-centipede.md) |
| `04:B3EB` | — | [04:AF9D](x2/x2-magna-centipede.md) |
| `04:B3F9` | — | [04:AF7C](x2/x2-magna-centipede.md) |
| `04:B404` | — | [04:AEF4](x2/x2-magna-centipede.md) |
| `04:B42C` | — | [04:B0FC](x2/x2-magna-centipede.md) |
| `04:B4B1` | — | [04:ACF4](x2/x2-magna-centipede.md) |
| `04:B6A2` | — | [04:AD56](x2/x2-magna-centipede.md) |
| `04:B740` | — | [04:B0FF](x2/x2-magna-centipede.md) |
| `04:BBE8` | — | [04:B797](x2/x2-fortress-boss.md) |
| `04:BC2D` | — | [04:B862](x2/x2-fortress-boss.md) |
| `04:BC3C` | — | [04:B850](x2/x2-fortress-boss.md) |
| `04:BC6B` | — | [04:B853](x2/x2-fortress-boss.md) |
| `07:8000` | — | [00:882D](x2/x2-interrupts.md) |
| `07:848D` | — | [00:F98B](x2/x2-spin-wheel.md) |
| `07:8887` | — | [07:866C](x2/x2-spin-wheel.md) |
| `07:BD72` | — | [07:B690](x2/x2-crystal-snail.md) |
| `07:BD97` | — | [07:B68D](x2/x2-crystal-snail.md) |
| `07:BE83` | — | [07:BB0A](x2/x2-crystal-snail.md) |
| `07:BE9B` | — | [07:BB45](x2/x2-crystal-snail.md) |
| `07:C021` | — | [07:B87B](x2/x2-crystal-snail.md) |
| `07:CE77` | — | [07:CBB7](x2/x2-bubble-crab.md) |
| `07:CF2C` | — | [07:CBBA](x2/x2-bubble-crab.md) |
| `07:DB13` | — | [07:D814](x2/x2-sea-canthller.md) |
| `07:DB87` | — | [07:D820](x2/x2-sea-canthller.md) |
| `08:BAC0` | — | [08:973F](x2/x2-player-states.md) |
| `08:BAD2` | — | [08:972D](x2/x2-player-states.md) |
| `08:BE18` | — | [08:BBD4](x2/x2-buster-storage.md) |
| `08:BFAD` | — | [08:960E](x2/x2-air-dash.md) |
| `08:C1D0` | — | [08:ACA8](x2/x2-speed-burner.md) |
| `08:C2A6` | — | [08:9C41](x2/x2-wall-contact.md) |
| `08:C2D3` | — | [08:995D](x2/x2-wall-contact.md) |
| `08:C327` | — | [08:9726](x2/x2-player-states.md) |
| `08:C335` | — | [08:95C8](x2/x2-wheel-gator.md) |
| `08:C375` | — | [08:9AC1](x2/x2-wall-contact.md) |
| `08:C3EF` | — | [08:BC56](x2/x2-weapon-slots.md) |
| `08:C418` | — | [08:9736](x2/x2-player-states.md) |
| `08:C43E` | — | [08:9470](x2/x2-player-states.md) |
| `08:C452` | — | [08:9473](x2/x2-player-states.md) |
| `08:C475` | — | [08:9476](x2/x2-player-states.md) |
| `08:C4E9` | — | [08:B720](x2/x2-weapon-slots.md) |
| `08:C520` | — | [08:9605](x2/x2-air-dash.md) |
| `08:C52E` | — | [08:95FF](x2/x2-player-states.md) |
| `08:CD2E` | — | [01:8F9B](x2/x2-crystal-hunter.md) |
| `08:DBDF` | — | [00:E0F7](x2/x2-camera-scroll.md) |
| `08:DD15` | — | [29:962F](x2/x2-capsule.md) |
| `08:DDF6` | — | [01:DD1B](x2/x2-intro-door.md) |
| `08:DEE9` | — | [01:DD23](x2/x2-intro-door.md) |
| `08:DF05` | — | [01:DD1F](x2/x2-intro-door.md) |
| `08:E0F0` | — | [01:8F18](x2/x2-crystal-hunter.md) |
| `08:E191` | — | [08:DB5D](x2/x2-boss-damage.md) |
| `08:E2D4` | — | [04:B37D](x2/x2-magna-centipede.md) |
| `15:F9D3` | — | [2A:C12E](x2/x2-boss-damage.md) |
| `15:F9E3` | — | [2A:C154](x2/x2-boss-damage.md) |
| `29:9E54` | — | [29:9B3D](x2/x2-fortress-boss.md) |
| `29:A286` | — | [29:9B42](x2/x2-fortress-boss.md) |
| `29:A89C` | — | [29:A299](x2/x2-fortress-boss.md) |
| `29:AC40` | — | [29:A2FE](x2/x2-fortress-boss.md) |
| `29:AC59` | — | [29:A2F6](x2/x2-fortress-boss.md) |
| `29:AC7B` | — | [29:A2F9](x2/x2-fortress-boss.md) |
| `29:AE6D` | — | [29:A2DC](x2/x2-fortress-boss.md) |
| `2A:A8EF` | — | [2A:A8C8](x2/x2-sea-canthller.md) |
| `2A:A95A` | — | [2A:A8E5](x2/x2-sea-canthller.md) |
| `2A:B1EA` | — | [00:BF23](x2/x2-stage-select.md) |
| `2A:C082` | — | [2A:BFE7](x2/x2-boss-damage.md) |
| `2A:C0AE` | — | [2A:C000](x2/x2-boss-damage.md) |
| `7E:2388` | — | [08:8311](x2/x2-interrupts.md) |
| `7E:23C3` | — | [08:802F](x2/x2-interrupts.md) |
| `7E:24F4` | — | [08:84CA](x2/x2-interrupts.md) |
| `7E:251E` | — | [08:84CD](x2/x2-interrupts.md) |
| `7E:255B` | — | [08:84C7](x2/x2-interrupts.md) |
