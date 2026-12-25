# X2 direct calls and jumps

21,567 distinct instruction addresses covering 48,085 bytes, 2,174 pointer locations and 2,442 field descriptions. Descriptions can refer to the same field in different contexts.

The first column gives the runtime destination. The middle column links to the review that contains the destination, when available. The final column links to the source instruction in one of its reviews. Addresses in RAM are mapped to their ROM source only for the interrupt copy established by the reset code.

The counts fold LoROM mirrors and overlapping reviews. An instruction reached with different register widths counts once when its bytes agree. The table covers direct JSR, JSL, JMP and JML instructions. Relative branches are checked for landing inside a known operand but omitted from this index. See each routine's pointer table for reviewed indirect calls. A destination outside this index can still be covered in a separate study.

## Calls into operand or pointer bytes

These instructions encode destinations inside other reviewed instructions or table entries. The table keeps the containing item and the literal call site separate. It makes no assumption that the calls can run or return normally.

| Site | Encoded destination | Containing item |
| --- | --- | --- |
| [01:FC2B](x2/x2-event-0a.md) | `01:DC64` | [01:DC63](x2/x2-sub-tanks.md) (instruction) |
| [01:FC2E](x2/x2-event-0a.md) | `01:DDF6` | [01:DDF5](x2/x2-service-01de92.md) (instruction) |
| [01:FC31](x2/x2-event-0a.md) | `01:DEE9` | [01:DEE8](x2/x2-service-01de92.md) (instruction) |
| [01:FC4C](x2/x2-event-0a.md) | `01:DC9C` | [01:DC9B](x2/x2-intro-door.md) (table entry) |

## Targets with a listing (520)

| Target | Reviews | Sites |
| --- | --- | --- |
| `08:C690` | [x2-service-08c690](x2/x2-service-08c690.md) | [01:84B7](x2/x2-service-019abf.md), [01:85F2](x2/x2-service-00d98d.md), [01:86D1](x2/x2-service-01892b.md), [01:89A8](x2/x2-item-tracer.md), [01:8A21](x2/x2-item-tracer.md), [01:8B30](x2/x2-service-01892b.md), [01:8E65](x2/x2-crystal-hunter.md), [01:8E7D](x2/x2-crystal-hunter.md), [01:98A5](x2/x2-service-08c690.md), [01:990F](x2/x2-service-08c690.md), [01:9944](x2/x2-strike-chain.md), [01:A06A](x2/x2-bubble-splash-orbit.md), [01:A795](x2/x2-strike-chain.md), [01:A7B8](x2/x2-strike-chain.md), [01:CDC7](x2/x2-capsule.md), [01:DCCC](x2/x2-intro-door.md), [01:DD95](x2/x2-intro-door.md), [01:E390](x2/x2-life-cycle.md), [01:E6EF](x2/x2-event-09.md), [01:F0ED](x2/x2-service-04b2eb.md), [02:DC6E](x2/x2-crystal-snail.md), [02:DCEC](x2/x2-crystal-snail.md), [02:DD53](x2/x2-crystal-snail.md), [03:B06B](x2/x2-morph-moth.md), [03:B28C](x2/x2-morph-moth.md), [03:CBF7](x2/x2-event-11.md), [03:EAFF](x2/x2-event-03.md), [04:A50B](x2/x2-boss-damage.md), [04:A569](x2/x2-wire-sponge.md), [04:A5B2](x2/x2-wire-sponge.md), [04:A658](x2/x2-wire-sponge.md), [04:A71D](x2/x2-boss-damage.md), [04:A770](x2/x2-boss-damage.md), [04:A7BD](x2/x2-boss-damage.md), [04:A7E2](x2/x2-boss-damage.md), [04:A867](x2/x2-boss-damage.md), [04:A8B8](x2/x2-boss-damage.md), [04:B0F8](x2/x2-magna-centipede.md), [04:B35F](x2/x2-magna-centipede.md), [04:B36F](x2/x2-service-04b394.md), [04:C077](x2/x2-flame-stag.md), [04:C199](x2/x2-flame-stag.md), [04:C1E9](x2/x2-flame-stag.md), [04:C21C](x2/x2-flame-stag.md), [04:C314](x2/x2-flame-stag.md), [04:C89E](x2/x2-service-08dc3c.md), [07:B660](x2/x2-crystal-snail.md), [07:BB0F](x2/x2-crystal-snail.md), [07:BB24](x2/x2-crystal-snail.md), [07:BB9B](x2/x2-crystal-snail.md), [07:BCB8](x2/x2-crystal-snail.md), [07:BD36](x2/x2-crystal-snail.md), [07:C8D2](x2/x2-bubble-crab.md), [07:C976](x2/x2-bubble-crab.md), [07:C9FB](x2/x2-bubble-crab.md), [07:F188](x2/x2-event-03.md), [07:F255](x2/x2-event-06.md), [08:C65A](x2/x2-service-08c690.md), [08:EE4E](x2/x2-overdrive-ostrich.md), [08:EE71](x2/x2-overdrive-ostrich.md), [08:EF10](x2/x2-overdrive-ostrich.md), [08:EF65](x2/x2-overdrive-ostrich.md), [08:EF84](x2/x2-overdrive-ostrich.md), [29:94E8](x2/x2-capsule.md), [2A:F2B7](x2/x2-additional-checkpoints-00.md), [2F:FA26](x2/x2-additional-checkpoints-03.md) |
| `00:815F` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-pause-return](x2/x2-pause-return.md) | [00:81DC](x2/x2-boot-scheduler.md), [00:834C](x2/x2-additional-checkpoints-00.md), [00:86D4](x2/x2-service-7e219d.md), [00:8822](x2/x2-additional-checkpoints-00.md), [00:8905](x2/x2-additional-checkpoints-00.md), [00:89B6](x2/x2-additional-checkpoints-00.md), [00:89E2](x2/x2-additional-checkpoints-00.md), [00:8A1D](x2/x2-additional-checkpoints-00.md), [00:8A2D](x2/x2-additional-checkpoints-00.md), [00:8A47](x2/x2-additional-checkpoints-00.md), [00:8C15](x2/x2-additional-checkpoints-06.md), [00:963E](x2/x2-additional-checkpoints-03.md), [00:9751](x2/x2-stage-route.md), [00:975E](x2/x2-stage-route.md), [00:97BF](x2/x2-life-cycle.md), [00:97D8](x2/x2-life-cycle.md), [00:9ADB](x2/x2-additional-checkpoints-05.md), [00:9C04](x2/x2-additional-checkpoints-03.md), [00:9C49](x2/x2-additional-checkpoints-12.md), [00:9D3F](x2/x2-life-cycle.md), [00:9DEB](x2/x2-additional-checkpoints-03.md), [00:9DF3](x2/x2-additional-checkpoints-03.md), [00:9E35](x2/x2-additional-checkpoints-07.md), [00:9E3D](x2/x2-additional-checkpoints-07.md), [00:9E5B](x2/x2-additional-checkpoints-12.md), [00:9E63](x2/x2-additional-checkpoints-12.md), [00:9E7F](x2/x2-additional-checkpoints-03.md), [00:9E8B](x2/x2-additional-checkpoints-00.md), [00:9EAC](x2/x2-additional-checkpoints-00.md), [00:9EDE](x2/x2-additional-checkpoints-07.md), [00:9F3B](x2/x2-additional-checkpoints-00.md), [00:9F84](x2/x2-pause-open.md), [00:A1ED](x2/x2-additional-checkpoints-00.md), [00:A1FE](x2/x2-additional-checkpoints-00.md), [00:A22B](x2/x2-additional-checkpoints-03.md), [00:A24A](x2/x2-pause-return.md), [00:A27C](x2/x2-additional-checkpoints-05.md), [00:A28C](x2/x2-additional-checkpoints-05.md), [00:A377](x2/x2-additional-checkpoints-03.md), [00:A37F](x2/x2-additional-checkpoints-03.md), [00:A39E](x2/x2-additional-checkpoints-03.md), [00:A577](x2/x2-additional-checkpoints-07.md), [00:A58B](x2/x2-additional-checkpoints-07.md), [00:A6C3](x2/x2-additional-checkpoints-03.md), [00:ADCE](x2/x2-service-00da22.md), [00:AFD7](x2/x2-boot-scheduler.md), [00:B365](x2/x2-additional-checkpoints-07.md), [00:BA33](x2/x2-stage-route.md), [00:BA3B](x2/x2-stage-route.md), [00:BA43](x2/x2-stage-route.md), [00:BA4B](x2/x2-stage-route.md), [00:C3DC](x2/x2-pause-open.md), [00:C3E4](x2/x2-pause-open.md), [00:C3EC](x2/x2-pause-open.md), [00:C3F4](x2/x2-pause-open.md), [00:C437](x2/x2-pause-open.md), [00:C459](x2/x2-pause-open.md), [00:C45F](x2/x2-pause-open.md), [00:C467](x2/x2-pause-open.md), [00:EF60](x2/x2-stage-route.md), [00:EF6C](x2/x2-stage-route.md), [00:EFA4](x2/x2-stage-route.md), [00:EFAC](x2/x2-stage-route.md), [00:EFB4](x2/x2-stage-route.md), [00:F006](x2/x2-stage-route.md) |
| `08:C673` | [x2-service-08c690](x2/x2-service-08c690.md) | [01:84DF](x2/x2-service-019abf.md), [01:86DF](x2/x2-service-01892b.md), [01:89BA](x2/x2-item-tracer.md), [01:8B3E](x2/x2-service-01892b.md), [01:8E9C](x2/x2-crystal-hunter.md), [01:8F0A](x2/x2-crystal-hunter.md), [01:9913](x2/x2-service-08c690.md), [01:996F](x2/x2-strike-chain.md), [01:A0AF](x2/x2-bubble-splash-orbit.md), [01:A799](x2/x2-service-01892b.md), [01:A7DC](x2/x2-strike-chain.md), [01:CDCC](x2/x2-capsule.md), [01:D588](x2/x2-sub-tanks.md), [01:D9B8](x2/x2-life-cycle.md), [01:DBE6](x2/x2-sub-tanks.md), [01:DD4F](x2/x2-intro-door.md), [01:DDBB](x2/x2-intro-door.md), [01:E430](x2/x2-life-cycle.md), [01:E45E](x2/x2-life-cycle.md), [01:E71C](x2/x2-event-09.md), [01:F123](x2/x2-service-04b2eb.md), [03:B049](x2/x2-morph-moth.md), [03:EB44](x2/x2-event-03.md), [04:A556](x2/x2-wire-sponge.md), [04:A5A7](x2/x2-wire-sponge.md), [04:A5F7](x2/x2-wire-sponge.md), [04:A667](x2/x2-wire-sponge.md), [04:A72A](x2/x2-boss-damage.md), [04:A7CF](x2/x2-boss-damage.md), [04:A8A9](x2/x2-boss-damage.md), [04:A8CA](x2/x2-boss-damage.md), [04:A8E8](x2/x2-boss-damage.md), [04:B374](x2/x2-service-04b394.md), [04:B394](x2/x2-service-04b394.md), [04:C087](x2/x2-flame-stag.md), [04:C22C](x2/x2-flame-stag.md), [04:C24B](x2/x2-flame-stag.md), [04:C7C9](x2/x2-service-08dc3c.md), [04:C8B2](x2/x2-service-08dc3c.md), [04:CD91](x2/x2-service-00d98d.md), [07:BB28](x2/x2-crystal-snail.md), [07:BB48](x2/x2-crystal-snail.md), [07:BD45](x2/x2-crystal-snail.md), [07:CA25](x2/x2-bubble-crab.md), [07:CA38](x2/x2-bubble-crab.md), [07:F1BF](x2/x2-event-03.md), [08:C65F](x2/x2-service-08c690.md), [08:F6C9](x2/x2-overdrive-ostrich.md), [29:9506](x2/x2-capsule.md), [29:96C8](x2/x2-capsule.md), [2A:AD9C](x2/x2-stage-select.md), [2A:ADE9](x2/x2-stage-select.md), [2A:F1F1](x2/x2-additional-checkpoints-03.md), [2A:F2C2](x2/x2-additional-checkpoints-00.md), [2F:FA38](x2/x2-additional-checkpoints-03.md) |
| `00:D859` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-proximity](x2/x2-proximity.md), [x2-service-00d834](x2/x2-service-00d834.md) | [00:A7CB](x2/x2-boss-victory.md), [00:BC37](x2/x2-stage-route.md), [00:BC64](x2/x2-stage-route.md), [00:D04C](x2/x2-service-04b2eb.md), [00:D0D9](x2/x2-item-tracer.md), [01:84E3](x2/x2-service-019abf.md), [01:85E8](x2/x2-service-00d98d.md), [01:861F](x2/x2-service-00d98d.md), [01:89C2](x2/x2-item-tracer.md), [01:8E0E](x2/x2-crystal-hunter.md), [01:98D1](x2/x2-service-019abf.md), [01:A0B7](x2/x2-bubble-splash-orbit.md), [01:A757](x2/x2-service-019abf.md), [01:CDB1](x2/x2-capsule.md), [01:DD36](x2/x2-intro-door.md), [01:DD57](x2/x2-intro-door.md), [01:DDC3](x2/x2-intro-door.md), [01:E386](x2/x2-life-cycle.md), [01:E3CE](x2/x2-life-cycle.md), [01:E416](x2/x2-life-cycle.md), [01:E448](x2/x2-life-cycle.md), [01:E6DC](x2/x2-event-09.md), [01:F134](x2/x2-service-04b2eb.md), [02:DA4D](x2/x2-service-08dc3c.md), [02:DC72](x2/x2-crystal-snail.md), [02:DC9E](x2/x2-crystal-snail.md), [03:B04D](x2/x2-morph-moth.md), [03:EB48](x2/x2-event-03.md), [04:9D39](x2/x2-boss-damage.md), [04:9D58](x2/x2-boss-damage.md), [04:A7D3](x2/x2-boss-damage.md), [04:A858](x2/x2-boss-damage.md), [04:A8AD](x2/x2-boss-damage.md), [04:A8CE](x2/x2-boss-damage.md), [04:AB9A](x2/x2-magna-centipede.md), [04:AD64](x2/x2-magna-centipede.md), [04:B21F](x2/x2-service-04b394.md), [04:BF82](x2/x2-flame-stag.md), [04:C0F9](x2/x2-flame-stag.md), [04:C120](x2/x2-flame-stag.md), [07:B6A2](x2/x2-crystal-snail.md), [07:F1C3](x2/x2-event-03.md), [08:FC3E](x2/x2-overdrive-ostrich.md), [29:AF1F](x2/x2-proximity.md), [2A:ADA0](x2/x2-stage-select.md), [2A:ADED](x2/x2-stage-select.md), [2A:C166](x2/x2-boss-damage.md), [2A:F1F5](x2/x2-additional-checkpoints-03.md), [2A:F2CA](x2/x2-additional-checkpoints-00.md), [2F:FA3C](x2/x2-additional-checkpoints-03.md) |
| `00:8549` | [x2-service-008549](x2/x2-service-008549.md) | [00:BFAE](x2/x2-stage-select.md), [00:BFD8](x2/x2-stage-route.md), [00:C1A0](x2/x2-pause-open.md), [00:C233](x2/x2-pause-open.md), [00:C299](x2/x2-pause-open.md), [00:C2D5](x2/x2-pause-open.md), [00:C32A](x2/x2-pause-open.md), [00:C644](x2/x2-pause-open.md), [01:D5B9](x2/x2-sub-tanks.md), [01:D5E8](x2/x2-sub-tanks.md), [01:D652](x2/x2-sub-tanks.md), [01:D68A](x2/x2-sub-tanks.md), [01:DA7D](x2/x2-life-cycle.md), [01:DC46](x2/x2-sub-tanks.md), [01:DD4A](x2/x2-intro-door.md), [01:DDAF](x2/x2-intro-door.md), [01:DDB6](x2/x2-intro-door.md), [01:E4B8](x2/x2-life-cycle.md), [01:E4F4](x2/x2-life-cycle.md), [01:FBC3](x2/x2-event-09.md), [07:BB3E](x2/x2-crystal-snail.md), [07:BF34](x2/x2-crystal-snail.md), [08:983B](x2/x2-service-08b9c8.md), [08:9AA3](x2/x2-wall-contact.md), [08:9BB5](x2/x2-buster-storage.md), [08:9C81](x2/x2-service-08ba64.md), [08:9D12](x2/x2-air-dash.md), [08:A601](x2/x2-checkpoint-loader.md), [08:A691](x2/x2-service-08b97c.md), [08:AC8E](x2/x2-speed-burner.md), [08:AD0D](x2/x2-speed-burner.md), [08:B09A](x2/x2-buster-storage.md), [08:B0E8](x2/x2-boss-victory.md), [08:B206](x2/x2-boss-victory.md), [08:B21C](x2/x2-boss-victory.md), [08:B72D](x2/x2-weapon-slots.md), [08:B7E0](x2/x2-service-08b79a.md), [08:BBF9](x2/x2-weapon-slots.md), [08:BC4E](x2/x2-weapon-slots.md), [08:BD4A](x2/x2-buster-storage.md), [08:BE6F](x2/x2-buster-storage.md), [08:D9BD](x2/x2-body-giga-crush.md), [08:D9DC](x2/x2-body-giga-crush.md), [08:DC36](x2/x2-service-08cc7f.md), [2A:AB9B](x2/x2-stage-select.md), [2A:F311](x2/x2-additional-checkpoints-00.md), [2A:F347](x2/x2-additional-checkpoints-00.md) |
| `08:C65A` | [x2-service-08c690](x2/x2-service-08c690.md) | [08:94EE](x2/x2-additional-checkpoints-06.md), [08:951C](x2/x2-additional-checkpoints-06.md), [08:9549](x2/x2-additional-checkpoints-05.md), [08:96CE](x2/x2-player-states.md), [08:9763](x2/x2-player-states.md), [08:97C9](x2/x2-player-states.md), [08:9844](x2/x2-service-08b9c8.md), [08:98C0](x2/x2-air-dash.md), [08:98CA](x2/x2-air-dash.md), [08:9A16](x2/x2-service-08dc3c.md), [08:9AC9](x2/x2-wall-contact.md), [08:9B87](x2/x2-wall-contact.md), [08:9BD6](x2/x2-buster-storage.md), [08:9C8D](x2/x2-service-08b97c.md), [08:9D1E](x2/x2-air-dash.md), [08:9DA0](x2/x2-air-dash.md), [08:9DF4](x2/x2-air-dash.md), [08:A607](x2/x2-checkpoint-loader.md), [08:A61E](x2/x2-checkpoint-loader.md), [08:A679](x2/x2-service-08b97c.md), [08:A75B](x2/x2-intro-door.md), [08:A76B](x2/x2-intro-door.md), [08:A7AF](x2/x2-service-08b9c8.md), [08:AC13](x2/x2-additional-checkpoints-00.md), [08:AC9A](x2/x2-service-08b97c.md), [08:AD19](x2/x2-service-08b97c.md), [08:ADD4](x2/x2-service-08beb3.md), [08:AF25](x2/x2-service-08beb3.md), [08:B101](x2/x2-boss-victory.md), [08:B18E](x2/x2-boss-victory.md), [08:B1EE](x2/x2-boss-victory.md), [08:B1FE](x2/x2-boss-victory.md), [08:B22D](x2/x2-boss-victory.md), [08:B271](x2/x2-service-08b957.md), [08:B2A3](x2/x2-service-08b957.md), [08:B2D9](x2/x2-service-08b957.md), [08:B30F](x2/x2-service-08b79a.md), [08:B411](x2/x2-service-08b79a.md), [08:B457](x2/x2-service-08dc3c.md), [08:B77D](x2/x2-service-01892b.md), [08:B82F](x2/x2-service-08b79a.md), [08:B94C](x2/x2-service-08b957.md), [08:B95F](x2/x2-service-08b957.md) |
| `00:DB5C` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-00](x2/x2-event-00.md), [x2-event-03](x2/x2-event-03.md), [x2-event-04](x2/x2-event-04.md), [x2-event-05](x2/x2-event-05.md), [x2-event-06](x2/x2-event-06.md), [x2-event-07](x2/x2-event-07.md), [x2-event-09](x2/x2-event-09.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-13](x2/x2-event-13.md), [x2-event-14](x2/x2-event-14.md), [x2-event-15](x2/x2-event-15.md), [x2-event-1b](x2/x2-event-1b.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md), [x2-service-00da22](x2/x2-service-00da22.md), [x2-service-019abf](x2/x2-service-019abf.md), [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [01:84CA](x2/x2-service-019abf.md), [01:CDEC](x2/x2-capsule.md), [01:D691](x2/x2-sub-tanks.md), [01:DAB4](x2/x2-sub-tanks.md), [01:DC79](x2/x2-sub-tanks.md), [01:DDEE](x2/x2-intro-door.md), [01:E357](x2/x2-life-cycle.md), [01:E528](x2/x2-life-cycle.md), [01:E723](x2/x2-event-09.md), [01:F11B](x2/x2-service-04b2eb.md), [01:F6B5](x2/x2-event-02.md), [01:F79E](x2/x2-event-03.md), [01:FB56](x2/x2-event-09.md), [01:FBC7](x2/x2-event-09.md), [01:FCBF](x2/x2-event-13.md), [01:FCE3](x2/x2-event-13.md), [01:FD1B](x2/x2-event-14.md), [01:FE1F](x2/x2-event-1b.md), [01:FE2B](x2/x2-event-1b.md), [03:B2CC](x2/x2-morph-moth.md), [03:EA5D](x2/x2-gator-scroll.md), [03:EABF](x2/x2-gator-scroll.md), [03:F63A](x2/x2-event-0e.md), [04:A747](x2/x2-boss-damage.md), [04:AB91](x2/x2-magna-centipede.md), [04:B1CE](x2/x2-magna-centipede.md), [04:B1E9](x2/x2-magna-centipede.md), [04:B1F6](x2/x2-additional-checkpoints-12.md), [04:B7D6](x2/x2-fortress-boss.md), [04:DB56](x2/x2-event-06.md), [04:DC9C](x2/x2-event-0c.md), [07:BD6E](x2/x2-additional-checkpoints-12.md), [07:CA6C](x2/x2-additional-checkpoints-12.md), [07:F226](x2/x2-event-03.md), [08:F0A3](x2/x2-additional-checkpoints-07.md), [29:B14C](x2/x2-proximity.md), [2A:E59E](x2/x2-additional-checkpoints-05.md), [2A:F1C0](x2/x2-additional-checkpoints-12.md), [2A:FA61](x2/x2-event-0d.md), [2F:F98D](x2/x2-additional-checkpoints-03.md) |
| `00:851E` | [x2-service-00851e](x2/x2-service-00851e.md) | [01:8A5C](x2/x2-item-tracer.md), [01:8E77](x2/x2-crystal-hunter.md), [01:8F60](x2/x2-crystal-hunter.md), [01:CDC1](x2/x2-capsule.md), [02:DCB6](x2/x2-crystal-snail.md), [02:DCE6](x2/x2-crystal-snail.md), [02:DD15](x2/x2-crystal-snail.md), [02:DD49](x2/x2-crystal-snail.md), [03:B0C3](x2/x2-morph-moth.md), [03:B0D9](x2/x2-morph-moth.md), [03:B21A](x2/x2-morph-moth.md), [03:CC50](x2/x2-event-11.md), [04:9CEF](x2/x2-boss-damage.md), [04:A535](x2/x2-wire-sponge.md), [04:A576](x2/x2-wire-sponge.md), [04:A5C1](x2/x2-wire-sponge.md), [04:A606](x2/x2-wire-sponge.md), [04:AC9E](x2/x2-magna-centipede.md), [04:AEF0](x2/x2-magna-centipede.md), [04:B10C](x2/x2-magna-centipede.md), [04:B2ED](x2/x2-service-04b2eb.md), [04:C060](x2/x2-flame-stag.md), [04:C0CE](x2/x2-flame-stag.md), [04:C87D](x2/x2-service-08dc3c.md), [07:B655](x2/x2-crystal-snail.md), [07:BB1E](x2/x2-crystal-snail.md), [07:BE6A](x2/x2-service-07bdc6.md), [07:CA21](x2/x2-bubble-crab.md), [07:D986](x2/x2-sea-canthller.md), [08:DAF9](x2/x2-boss-damage.md), [08:DB0D](x2/x2-boss-damage.md), [08:DB9E](x2/x2-boss-damage.md), [08:E0F3](x2/x2-event-02.md), [08:EE63](x2/x2-overdrive-ostrich.md), [08:EF76](x2/x2-overdrive-ostrich.md), [29:958E](x2/x2-capsule.md), [2A:C047](x2/x2-boss-damage.md) |
| `00:AFB6` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:81D9](x2/x2-boot-scheduler.md), [00:88FD](x2/x2-additional-checkpoints-00.md), [00:89AE](x2/x2-additional-checkpoints-00.md), [00:89DA](x2/x2-additional-checkpoints-00.md), [00:8A1A](x2/x2-additional-checkpoints-00.md), [00:8A25](x2/x2-additional-checkpoints-00.md), [00:8C7D](x2/x2-additional-checkpoints-06.md), [00:975B](x2/x2-stage-route.md), [00:9769](x2/x2-additional-checkpoints-05.md), [00:97B9](x2/x2-life-cycle.md), [00:97D5](x2/x2-life-cycle.md), [00:9AD3](x2/x2-additional-checkpoints-05.md), [00:9C01](x2/x2-additional-checkpoints-03.md), [00:9C43](x2/x2-additional-checkpoints-12.md), [00:9DE8](x2/x2-additional-checkpoints-03.md), [00:9DF0](x2/x2-additional-checkpoints-03.md), [00:9E32](x2/x2-additional-checkpoints-07.md), [00:9E3A](x2/x2-additional-checkpoints-07.md), [00:9E58](x2/x2-additional-checkpoints-12.md), [00:9E60](x2/x2-additional-checkpoints-12.md), [00:A1EA](x2/x2-additional-checkpoints-00.md), [00:A228](x2/x2-additional-checkpoints-03.md), [00:A279](x2/x2-additional-checkpoints-05.md), [00:A374](x2/x2-additional-checkpoints-03.md), [00:A37C](x2/x2-additional-checkpoints-03.md), [00:A574](x2/x2-additional-checkpoints-07.md), [00:BA30](x2/x2-stage-route.md), [00:BA38](x2/x2-stage-route.md), [00:BA40](x2/x2-stage-route.md), [00:BA48](x2/x2-stage-route.md), [00:C3E1](x2/x2-pause-open.md), [00:C3E9](x2/x2-pause-open.md), [00:C3F1](x2/x2-pause-open.md), [00:EFA1](x2/x2-stage-route.md), [00:EFA9](x2/x2-stage-route.md), [00:EFB1](x2/x2-stage-route.md) |
| `08:C664` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-air-dash](x2/x2-air-dash.md), [x2-boss-victory](x2/x2-boss-victory.md), [x2-buster-storage](x2/x2-buster-storage.md), [x2-intro-door](x2/x2-intro-door.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-service-08beb3](x2/x2-service-08beb3.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:9517](x2/x2-additional-checkpoints-06.md), [08:9544](x2/x2-additional-checkpoints-05.md), [08:961E](x2/x2-air-dash.md), [08:970E](x2/x2-player-states.md), [08:9717](x2/x2-player-states.md), [08:97A6](x2/x2-player-states.md), [08:B27A](x2/x2-service-08b957.md), [08:B42D](x2/x2-service-08b79a.md), [08:B9C5](x2/x2-air-dash.md), [08:B9DA](x2/x2-service-08b9c8.md), [08:B9E5](x2/x2-service-08b9c8.md), [08:BA16](x2/x2-service-08b9c8.md), [08:BA29](x2/x2-air-dash.md), [08:BA54](x2/x2-service-08d651.md), [08:BA61](x2/x2-buster-storage.md), [08:BA68](x2/x2-service-08ba64.md), [08:BA6F](x2/x2-air-dash.md), [08:BA76](x2/x2-air-dash.md), [08:BA83](x2/x2-air-dash.md), [08:BA8A](x2/x2-additional-checkpoints-00.md), [08:BA9A](x2/x2-wall-contact.md), [08:BAA1](x2/x2-boss-victory.md), [08:BAA8](x2/x2-buster-storage.md), [08:BAAF](x2/x2-buster-storage.md), [08:BAB6](x2/x2-buster-storage.md), [08:BABD](x2/x2-buster-storage.md), [08:BAC8](x2/x2-service-08b9c8.md), [08:BAE4](x2/x2-service-08b9c8.md) |
| `00:DB4B` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-00](x2/x2-event-00.md), [x2-event-04](x2/x2-event-04.md), [x2-event-05](x2/x2-event-05.md), [x2-event-07](x2/x2-event-07.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-13](x2/x2-event-13.md), [x2-event-15](x2/x2-event-15.md), [x2-event-1b](x2/x2-event-1b.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [01:D480](x2/x2-sub-tanks.md), [01:DAF5](x2/x2-sub-tanks.md), [01:E39B](x2/x2-life-cycle.md), [01:F4A9](x2/x2-event-01.md), [01:F5D6](x2/x2-event-02.md), [01:F7C9](x2/x2-event-04.md), [01:FB47](x2/x2-event-05.md), [01:FC75](x2/x2-event-0b.md), [01:FCA3](x2/x2-additional-checkpoints-05.md), [01:FCAD](x2/x2-event-0b.md), [01:FCEF](x2/x2-event-13.md), [01:FD2F](x2/x2-dynamic-trigger.md), [02:EBE4](x2/x2-event-00.md), [03:CB58](x2/x2-event-11.md), [03:CCA7](x2/x2-event-11.md), [03:F620](x2/x2-event-0e.md), [03:F700](x2/x2-event-0f.md), [04:DC6D](x2/x2-event-07.md), [04:DC7C](x2/x2-event-0c.md), [04:DCA8](x2/x2-event-0c.md), [04:DD83](x2/x2-event-11.md), [04:DDBC](x2/x2-event-12.md), [29:9394](x2/x2-service-00d834.md), [29:AF24](x2/x2-proximity.md), [2A:FA6A](x2/x2-event-0d.md) |
| `01:8011` | [x2-service-018011](x2/x2-service-018011.md) | [00:8A14](x2/x2-additional-checkpoints-00.md), [00:8A4C](x2/x2-additional-checkpoints-00.md), [00:974D](x2/x2-stage-route.md), [00:9D3B](x2/x2-life-cycle.md), [00:9E6E](x2/x2-additional-checkpoints-03.md), [00:A1A6](x2/x2-service-00d834.md), [00:A1E4](x2/x2-additional-checkpoints-00.md), [00:A38D](x2/x2-additional-checkpoints-03.md), [00:A393](x2/x2-additional-checkpoints-03.md), [00:A585](x2/x2-additional-checkpoints-07.md), [00:C203](x2/x2-pause-open.md), [00:C41A](x2/x2-pause-open.md), [00:C431](x2/x2-pause-open.md), [00:CBD3](x2/x2-pause-open.md), [00:EFB9](x2/x2-stage-route.md), [01:DCFE](x2/x2-intro-door.md), [08:C40B](x2/x2-buster-storage.md), [29:9582](x2/x2-capsule.md), [29:95F7](x2/x2-capsule.md), [29:9605](x2/x2-capsule.md), [29:979D](x2/x2-service-018011.md) |
| `08:CB42` | [x2-event-03](x2/x2-event-03.md), [x2-event-09](x2/x2-event-09.md), [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:98FB](x2/x2-additional-checkpoints-12.md), [01:8F32](x2/x2-crystal-hunter.md), [01:8F40](x2/x2-crystal-hunter.md), [01:F0C5](x2/x2-service-04b2eb.md), [01:F0D2](x2/x2-service-04b2eb.md), [01:F756](x2/x2-event-03.md), [01:FB72](x2/x2-event-09.md), [01:FB7E](x2/x2-event-09.md), [01:FB8A](x2/x2-event-09.md), [01:FBA3](x2/x2-event-09.md), [03:EAAD](x2/x2-gator-scroll.md), [04:9DAA](x2/x2-wire-sponge.md), [04:ADDD](x2/x2-magna-centipede.md), [04:C17C](x2/x2-flame-stag.md), [07:B900](x2/x2-service-07bdc6.md), [07:BADF](x2/x2-crystal-snail.md), [07:BC9B](x2/x2-crystal-snail.md), [07:C779](x2/x2-bubble-crab.md), [29:9712](x2/x2-service-018011.md), [2A:C0FF](x2/x2-boss-damage.md), [2A:C113](x2/x2-boss-damage.md) |
| `00:D25A` | [x2-life-cycle](x2/x2-life-cycle.md), [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:8984](x2/x2-additional-checkpoints-00.md), [00:899F](x2/x2-additional-checkpoints-00.md), [00:9000](x2/x2-service-00d834.md), [00:9908](x2/x2-additional-checkpoints-12.md), [00:9967](x2/x2-pause-return.md), [00:9993](x2/x2-life-cycle.md), [00:99F3](x2/x2-additional-checkpoints-03.md), [00:9BB1](x2/x2-additional-checkpoints-03.md), [00:9BC5](x2/x2-additional-checkpoints-03.md), [00:9C67](x2/x2-additional-checkpoints-12.md), [00:9CFC](x2/x2-additional-checkpoints-12.md), [00:9F75](x2/x2-pause-open.md), [00:A2AF](x2/x2-additional-checkpoints-03.md), [00:A3C5](x2/x2-additional-checkpoints-07.md), [00:A7E6](x2/x2-boss-victory.md), [00:B9EC](x2/x2-stage-route.md), [00:C0BF](x2/x2-pause-open.md), [00:C382](x2/x2-pause-return.md), [00:EF5D](x2/x2-stage-route.md), [00:EF69](x2/x2-stage-route.md) |
| `00:DA97` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-boss-damage](x2/x2-boss-damage.md), [x2-event-03](x2/x2-event-03.md), [x2-event-06](x2/x2-event-06.md), [x2-event-09](x2/x2-event-09.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md), [x2-service-04b2eb](x2/x2-service-04b2eb.md), [x2-service-08ba64](x2/x2-service-08ba64.md) | [01:F71D](x2/x2-event-03.md), [01:FB64](x2/x2-event-09.md), [02:E7CB](x2/x2-additional-checkpoints-00.md), [03:B23B](x2/x2-morph-moth.md), [04:A57C](x2/x2-wire-sponge.md), [04:A62C](x2/x2-wire-sponge.md), [04:A7E8](x2/x2-boss-damage.md), [04:A81F](x2/x2-boss-damage.md), [04:A87D](x2/x2-boss-damage.md), [04:B4B6](x2/x2-service-04b2eb.md), [07:F2F3](x2/x2-event-06.md), [08:AA63](x2/x2-additional-checkpoints-00.md), [08:AA77](x2/x2-additional-checkpoints-00.md), [08:C1EF](x2/x2-service-08ba64.md), [08:C235](x2/x2-service-08ba64.md), [08:E0C3](x2/x2-event-02.md), [29:96F5](x2/x2-service-018011.md), [2A:C0E3](x2/x2-boss-damage.md), [2A:F0E4](x2/x2-additional-checkpoints-12.md) |
| `08:CD5E` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [01:8E98](x2/x2-crystal-hunter.md), [01:8EA1](x2/x2-crystal-hunter.md), [01:8ED8](x2/x2-crystal-hunter.md), [01:98E3](x2/x2-service-08c690.md), [01:9973](x2/x2-strike-chain.md), [01:A769](x2/x2-strike-chain.md), [01:A7E0](x2/x2-strike-chain.md), [02:C0AC](x2/x2-terrain-slopes.md), [02:DA49](x2/x2-service-08dc3c.md), [02:DC9A](x2/x2-crystal-snail.md), [03:B0B1](x2/x2-morph-moth.md), [04:A7A9](x2/x2-boss-damage.md), [04:ACAE](x2/x2-magna-centipede.md), [04:C208](x2/x2-flame-stag.md), [04:C88E](x2/x2-service-08dc3c.md), [07:85A0](x2/x2-spin-wheel.md), [07:8674](x2/x2-spin-wheel.md), [07:B696](x2/x2-crystal-snail.md), [08:C321](x2/x2-checkpoint-loader.md) |
| `00:B69A` | [x2-service-01de92](x2/x2-service-01de92.md) | [01:DE1E](x2/x2-service-01de92.md), [01:DE2F](x2/x2-service-01de92.md), [01:DE4A](x2/x2-service-01de92.md), [01:DE5B](x2/x2-service-01de92.md), [01:DE7A](x2/x2-service-01de92.md), [01:DE8B](x2/x2-service-01de92.md), [01:DEBF](x2/x2-service-01de92.md), [01:DED5](x2/x2-service-01de92.md), [01:DEEF](x2/x2-service-01de92.md), [01:DF12](x2/x2-service-01de92.md), [01:DF28](x2/x2-service-01de92.md), [01:DF42](x2/x2-service-01de92.md), [01:F636](x2/x2-event-02.md), [01:F66E](x2/x2-event-02.md), [01:F6A7](x2/x2-event-02.md) |
| `08:BA25` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96D7](x2/x2-player-states.md), [08:9795](x2/x2-player-states.md), [08:9800](x2/x2-player-states.md), [08:985C](x2/x2-service-08b9c8.md), [08:986C](x2/x2-service-08b9c8.md), [08:9878](x2/x2-service-08b9c8.md), [08:9B2C](x2/x2-wall-contact.md), [08:9B8B](x2/x2-wall-contact.md), [08:9C3A](x2/x2-wall-contact.md), [08:9CD8](x2/x2-service-08ba64.md), [08:9E10](x2/x2-air-dash.md), [08:ACCA](x2/x2-speed-burner.md), [08:AEDB](x2/x2-service-08beb3.md), [08:B01B](x2/x2-service-08beb3.md), [08:B380](x2/x2-service-08b957.md) |
| `08:CBCD` | [x2-service-01de92](x2/x2-service-01de92.md) | [01:DE1A](x2/x2-service-01de92.md), [01:DE2B](x2/x2-service-01de92.md), [01:DE46](x2/x2-service-01de92.md), [01:DE57](x2/x2-service-01de92.md), [01:DE76](x2/x2-service-01de92.md), [01:DE87](x2/x2-service-01de92.md), [01:DEBB](x2/x2-service-01de92.md), [01:DED1](x2/x2-service-01de92.md), [01:DEEB](x2/x2-service-01de92.md), [01:DF0E](x2/x2-service-01de92.md), [01:DF24](x2/x2-service-01de92.md), [01:DF3E](x2/x2-service-01de92.md), [01:F632](x2/x2-event-02.md), [01:F66A](x2/x2-event-02.md), [01:F6A3](x2/x2-event-02.md) |
| `08:BE74` | [x2-air-dash](x2/x2-air-dash.md), [x2-boss-victory](x2/x2-boss-victory.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96BB](x2/x2-player-states.md), [08:9757](x2/x2-player-states.md), [08:97C1](x2/x2-player-states.md), [08:98B5](x2/x2-air-dash.md), [08:9A01](x2/x2-service-08dc3c.md), [08:9AEF](x2/x2-wall-contact.md), [08:9BB9](x2/x2-buster-storage.md), [08:9C7C](x2/x2-service-08ba64.md), [08:A75E](x2/x2-intro-door.md), [08:B0FA](x2/x2-boss-victory.md), [08:B304](x2/x2-service-08b79a.md), [08:B9DD](x2/x2-service-08b9c8.md), [08:BA00](x2/x2-service-08b9c8.md), [08:BA22](x2/x2-service-08b9c8.md) |
| `00:A1CC` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [00:88F2](x2/x2-additional-checkpoints-00.md), [00:89A6](x2/x2-additional-checkpoints-00.md), [00:89D0](x2/x2-additional-checkpoints-00.md), [00:8B4A](x2/x2-additional-checkpoints-00.md), [00:9A59](x2/x2-additional-checkpoints-03.md), [00:9A64](x2/x2-additional-checkpoints-03.md), [00:9ACE](x2/x2-additional-checkpoints-05.md), [00:9BDE](x2/x2-additional-checkpoints-03.md), [00:9BFC](x2/x2-additional-checkpoints-03.md), [00:A223](x2/x2-additional-checkpoints-03.md), [00:A26A](x2/x2-additional-checkpoints-05.md), [00:A365](x2/x2-additional-checkpoints-03.md), [00:A565](x2/x2-additional-checkpoints-07.md) |
| `00:D919` | [x2-air-dash](x2/x2-air-dash.md), [x2-boss-victory](x2/x2-boss-victory.md), [x2-service-00d98d](x2/x2-service-00d98d.md) | [01:85FB](x2/x2-service-00d98d.md), [01:8EC3](x2/x2-crystal-hunter.md), [01:8EE7](x2/x2-crystal-hunter.md), [01:E3CA](x2/x2-life-cycle.md), [01:E402](x2/x2-life-cycle.md), [01:F11F](x2/x2-service-04b2eb.md), [02:B79F](x2/x2-service-08cb60.md), [02:DD25](x2/x2-crystal-snail.md), [03:B0AD](x2/x2-morph-moth.md), [04:B2DC](x2/x2-service-08dc3c.md), [04:B3EF](x2/x2-service-04b394.md), [07:F34A](x2/x2-event-06.md), [08:C61A](x2/x2-air-dash.md) |
| `08:DCDD` | [x2-intro-door](x2/x2-intro-door.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [01:DDCF](x2/x2-intro-door.md), [04:9A52](x2/x2-event-14.md), [04:B7C4](x2/x2-fortress-boss.md), [04:C11C](x2/x2-flame-stag.md), [07:D93D](x2/x2-sea-canthller.md), [08:E736](x2/x2-additional-checkpoints-07.md), [29:9592](x2/x2-capsule.md), [29:A2C2](x2/x2-fortress-boss.md), [2A:DF48](x2/x2-additional-checkpoints-05.md), [2A:E56C](x2/x2-additional-checkpoints-05.md), [2A:EFDE](x2/x2-additional-checkpoints-12.md), [2A:F078](x2/x2-additional-checkpoints-12.md), [2A:F20A](x2/x2-additional-checkpoints-03.md) |
| `00:D813` | [x2-boss-victory](x2/x2-boss-victory.md), [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-04](x2/x2-event-04.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-13](x2/x2-event-13.md), [x2-event-15](x2/x2-event-15.md), [x2-proximity](x2/x2-proximity.md), [x2-service-00d834](x2/x2-service-00d834.md), [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [01:D476](x2/x2-sub-tanks.md), [01:DAEF](x2/x2-sub-tanks.md), [01:E395](x2/x2-life-cycle.md), [01:F10C](x2/x2-service-04b2eb.md), [01:F7C3](x2/x2-event-04.md), [01:FCA7](x2/x2-event-0b.md), [01:FCE9](x2/x2-event-13.md), [01:FD29](x2/x2-dynamic-trigger.md), [08:B237](x2/x2-boss-victory.md), [29:938E](x2/x2-service-00d834.md), [29:96BE](x2/x2-capsule.md), [29:AF19](x2/x2-proximity.md) |
| `00:DA55` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-service-00da22](x2/x2-service-00da22.md) | [00:88BB](x2/x2-additional-checkpoints-00.md), [00:8A09](x2/x2-additional-checkpoints-00.md), [00:96A5](x2/x2-life-cycle.md), [00:96C8](x2/x2-boss-victory.md), [00:9742](x2/x2-stage-route.md), [00:99D6](x2/x2-additional-checkpoints-12.md), [00:9C3B](x2/x2-additional-checkpoints-12.md), [00:9D4F](x2/x2-life-cycle.md), [00:A1D9](x2/x2-additional-checkpoints-00.md), [00:BA01](x2/x2-stage-route.md), [00:DA51](x2/x2-service-00da22.md), [00:EF7A](x2/x2-stage-route.md) |
| `08:D865` | [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md), [x2-service-08d865](x2/x2-service-08d865.md) | [01:8FBB](x2/x2-crystal-hunter.md), [01:9C4B](x2/x2-strike-chain.md), [01:D41C](x2/x2-life-cycle.md), [01:D9AD](x2/x2-life-cycle.md), [01:DCE0](x2/x2-intro-door.md), [02:DD76](x2/x2-crystal-snail.md), [03:A839](x2/x2-service-08d651.md), [08:CC98](x2/x2-service-08cc7f.md), [08:D657](x2/x2-service-08d651.md), [08:D76E](x2/x2-body-giga-crush.md), [08:D7BB](x2/x2-boss-damage.md), [2A:F05E](x2/x2-additional-checkpoints-12.md) |
| `08:E2DF` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-boss-damage](x2/x2-boss-damage.md), [x2-event-14](x2/x2-event-14.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-service-00da22](x2/x2-service-00da22.md) | [03:B15D](x2/x2-morph-moth.md), [03:BFC3](x2/x2-additional-checkpoints-12.md), [04:9A40](x2/x2-event-14.md), [04:A739](x2/x2-additional-checkpoints-12.md), [04:AB83](x2/x2-magna-centipede.md), [04:BEE8](x2/x2-service-00da22.md), [04:C2D8](x2/x2-additional-checkpoints-12.md), [07:CA51](x2/x2-additional-checkpoints-12.md), [08:E73A](x2/x2-additional-checkpoints-07.md), [08:E753](x2/x2-additional-checkpoints-07.md), [08:F095](x2/x2-additional-checkpoints-07.md), [29:8D76](x2/x2-additional-checkpoints-12.md) |
| `00:86CD` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [00:88C1](x2/x2-additional-checkpoints-00.md), [00:8A0F](x2/x2-additional-checkpoints-00.md), [00:96AB](x2/x2-life-cycle.md), [00:96CE](x2/x2-boss-victory.md), [00:9748](x2/x2-stage-route.md), [00:97BC](x2/x2-life-cycle.md), [00:99DC](x2/x2-additional-checkpoints-12.md), [00:9C46](x2/x2-additional-checkpoints-12.md), [00:9D55](x2/x2-life-cycle.md), [00:A1DF](x2/x2-additional-checkpoints-00.md), [00:BA28](x2/x2-stage-route.md) |
| `00:8457` | [x2-service-008457](x2/x2-service-008457.md) | [00:BD2D](x2/x2-stage-select.md), [00:BD39](x2/x2-stage-select.md), [00:EF96](x2/x2-stage-route.md), [04:AC92](x2/x2-magna-centipede.md), [04:B86D](x2/x2-fortress-boss.md), [04:C083](x2/x2-flame-stag.md), [08:B1BB](x2/x2-boss-victory.md), [08:E2F4](x2/x2-additional-checkpoints-12.md), [29:9B4D](x2/x2-fortress-boss.md), [29:A312](x2/x2-fortress-boss.md) |
| `00:D42A` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D37D](x2/x2-service-00d25a.md), [00:D394](x2/x2-service-00d25a.md), [00:D3AB](x2/x2-service-00d25a.md), [00:D3C3](x2/x2-service-00d25a.md), [00:D3DA](x2/x2-service-00d25a.md), [00:D3F1](x2/x2-service-00d25a.md), [00:D406](x2/x2-service-08b97c.md), [00:D416](x2/x2-service-08b97c.md), [00:D426](x2/x2-service-08b97c.md), [00:D4A3](x2/x2-service-00d25a.md) |
| `00:D9E3` | [x2-air-dash](x2/x2-air-dash.md), [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md), [x2-strike-chain](x2/x2-strike-chain.md) | [01:89CF](x2/x2-item-tracer.md), [01:996B](x2/x2-strike-chain.md), [01:9982](x2/x2-strike-chain.md), [01:99EB](x2/x2-strike-chain.md), [01:A7D8](x2/x2-strike-chain.md), [01:A7EF](x2/x2-strike-chain.md), [01:A858](x2/x2-strike-chain.md), [02:DCD9](x2/x2-crystal-snail.md), [03:EA89](x2/x2-gator-scroll.md), [08:C610](x2/x2-air-dash.md) |
| `08:B957` | [x2-service-08b957](x2/x2-service-08b957.md) | [08:9747](x2/x2-player-states.md), [08:97AE](x2/x2-player-states.md), [08:9AE1](x2/x2-service-08b79a.md), [08:9DCF](x2/x2-air-dash.md), [08:9E1E](x2/x2-air-dash.md), [08:B27F](x2/x2-service-08b957.md), [08:B2B9](x2/x2-service-08b957.md), [08:B2F3](x2/x2-service-08b957.md), [08:B3A0](x2/x2-service-08b957.md), [08:B437](x2/x2-service-08b79a.md) |
| `08:B9B4` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:978C](x2/x2-player-states.md), [08:979D](x2/x2-player-states.md), [08:97F7](x2/x2-player-states.md), [08:980C](x2/x2-player-states.md), [08:9C29](x2/x2-wall-contact.md), [08:9DB8](x2/x2-air-dash.md), [08:A62C](x2/x2-checkpoint-loader.md), [08:B2B4](x2/x2-service-08b957.md), [08:B390](x2/x2-service-08b957.md), [08:B4E8](x2/x2-service-08dc3c.md) |
| `08:C65F` | [x2-service-08c690](x2/x2-service-08c690.md) | [08:A62F](x2/x2-checkpoint-loader.md), [08:ACFA](x2/x2-service-08c690.md), [08:AD5C](x2/x2-speed-burner.md), [08:AEDE](x2/x2-service-08beb3.md), [08:B01E](x2/x2-service-08beb3.md), [08:B20D](x2/x2-boss-victory.md), [08:B230](x2/x2-boss-victory.md), [08:B50E](x2/x2-service-08dc3c.md), [08:B954](x2/x2-service-08b957.md), [08:B967](x2/x2-service-08b957.md) |
| `08:D752` | [x2-body-giga-crush](x2/x2-body-giga-crush.md) | [02:DA2E](x2/x2-service-08dc3c.md), [03:B032](x2/x2-morph-moth.md), [03:D3DA](x2/x2-body-giga-crush.md), [04:9CC4](x2/x2-boss-damage.md), [04:AD52](x2/x2-magna-centipede.md), [04:C0B6](x2/x2-flame-stag.md), [07:B62C](x2/x2-crystal-snail.md), [07:CB8E](x2/x2-bubble-crab.md), [07:D82F](x2/x2-sea-canthller.md), [29:94F4](x2/x2-capsule.md) |
| `00:CE73` | [x2-event-dispatch](x2/x2-event-dispatch.md) | [00:897E](x2/x2-additional-checkpoints-00.md), [00:899C](x2/x2-additional-checkpoints-00.md), [00:98FF](x2/x2-additional-checkpoints-12.md), [00:998D](x2/x2-life-cycle.md), [00:99F0](x2/x2-additional-checkpoints-03.md), [00:9BAE](x2/x2-additional-checkpoints-03.md), [00:9BC2](x2/x2-additional-checkpoints-03.md), [00:A2AC](x2/x2-additional-checkpoints-03.md), [00:A3C2](x2/x2-additional-checkpoints-07.md) |
| `00:D9AF` | [x2-boss-victory](x2/x2-boss-victory.md), [x2-event-03](x2/x2-event-03.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-service-00d98d](x2/x2-service-00d98d.md), [x2-wall-contact](x2/x2-wall-contact.md) | [01:8A43](x2/x2-item-tracer.md), [01:A0AB](x2/x2-bubble-splash-orbit.md), [03:B129](x2/x2-morph-moth.md), [04:A8C6](x2/x2-boss-damage.md), [04:A8E4](x2/x2-boss-damage.md), [04:CD7F](x2/x2-service-00d98d.md), [07:D823](x2/x2-sea-canthller.md), [07:F198](x2/x2-event-03.md), [08:C61F](x2/x2-boss-victory.md) |
| `04:B38F` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:AD1B](x2/x2-magna-centipede.md), [04:AD42](x2/x2-magna-centipede.md), [04:ADBB](x2/x2-magna-centipede.md), [04:AE4D](x2/x2-service-04b394.md), [04:AE89](x2/x2-service-04b394.md), [04:AECC](x2/x2-service-04b394.md), [04:AEE9](x2/x2-magna-centipede.md), [04:AF9A](x2/x2-magna-centipede.md), [04:AFD0](x2/x2-service-04b2eb.md) |
| `04:B394` | [x2-service-04b394](x2/x2-service-04b394.md) | [04:ACA2](x2/x2-magna-centipede.md), [04:AE41](x2/x2-service-04b394.md), [04:AE7D](x2/x2-service-04b394.md), [04:AE8C](x2/x2-service-04b394.md), [04:AEBD](x2/x2-service-04b394.md), [04:AED2](x2/x2-service-04b394.md), [04:AEF7](x2/x2-magna-centipede.md), [04:AFA0](x2/x2-magna-centipede.md), [04:AFB9](x2/x2-service-04b2eb.md) |
| `08:B9C8` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:96F8](x2/x2-player-states.md), [08:9781](x2/x2-player-states.md), [08:97E7](x2/x2-player-states.md), [08:992D](x2/x2-service-08b9c8.md), [08:99B9](x2/x2-service-08b9c8.md), [08:9CCC](x2/x2-service-08b9c8.md), [08:9DC1](x2/x2-air-dash.md), [08:A7B6](x2/x2-service-08b9c8.md), [08:ACBC](x2/x2-service-08b9c8.md) |
| `08:CB60` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [08:CB5C](x2/x2-service-08cb60.md), [08:D5CA](x2/x2-service-08b9c8.md), [08:D5DE](x2/x2-service-08b9c8.md), [08:D5F2](x2/x2-service-08b9c8.md), [08:D62D](x2/x2-air-dash.md), [08:D645](x2/x2-air-dash.md), [08:D6B5](x2/x2-wall-contact.md), [08:D6CB](x2/x2-wall-contact.md), [08:D6E1](x2/x2-wall-contact.md) |
| `00:DA7D` | [x2-event-03](x2/x2-event-03.md), [x2-event-04](x2/x2-event-04.md), [x2-event-06](x2/x2-event-06.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [01:F6E7](x2/x2-event-03.md), [01:F97A](x2/x2-event-04.md), [01:F9BC](x2/x2-event-04.md), [01:FA1F](x2/x2-event-04.md), [01:FA84](x2/x2-event-04.md), [03:B0DF](x2/x2-morph-moth.md), [04:DB62](x2/x2-event-06.md), [2A:F1A5](x2/x2-additional-checkpoints-12.md) |
| `00:DC50` | [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:8929](x2/x2-additional-checkpoints-00.md), [00:8981](x2/x2-additional-checkpoints-00.md), [00:8EDB](x2/x2-proximity.md), [00:9816](x2/x2-proximity.md), [00:9902](x2/x2-additional-checkpoints-12.md), [00:9990](x2/x2-life-cycle.md), [00:9B69](x2/x2-additional-checkpoints-03.md), [00:9C95](x2/x2-additional-checkpoints-12.md) |
| `00:E019` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md) | [03:F6A5](x2/x2-event-0e.md), [03:F6BD](x2/x2-event-0e.md), [03:F772](x2/x2-event-0f.md), [03:F78A](x2/x2-event-0f.md), [04:DD10](x2/x2-event-0c.md), [04:DD28](x2/x2-event-0c.md), [2A:FAB7](x2/x2-event-0d.md), [2A:FACF](x2/x2-event-0d.md) |
| `01:8000` | [x2-service-018011](x2/x2-service-018011.md) | [00:9D35](x2/x2-life-cycle.md), [00:AD9D](x2/x2-service-00da22.md), [00:CBA6](x2/x2-pause-open.md), [00:EFC5](x2/x2-stage-route.md), [08:B4F5](x2/x2-service-08dc3c.md), [08:E775](x2/x2-additional-checkpoints-07.md), [29:9579](x2/x2-capsule.md), [2A:E55D](x2/x2-additional-checkpoints-05.md) |
| `01:FD1F` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-15](x2/x2-event-15.md) | [80:F8DF](x2/x2-event-15.md), [80:F8E4](x2/x2-event-15.md), [00:F8E9](x2/x2-dynamic-trigger.md), [80:F8EE](x2/x2-event-15.md), [80:F8F3](x2/x2-event-15.md), [00:F8F8](x2/x2-additional-checkpoints-05.md), [80:F902](x2/x2-event-15.md), [80:F907](x2/x2-event-15.md) |
| `04:B352` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACE8](x2/x2-magna-centipede.md), [04:AD85](x2/x2-magna-centipede.md), [04:AE0F](x2/x2-magna-centipede.md), [04:AE3E](x2/x2-service-04b394.md), [04:AE62](x2/x2-service-04b394.md), [04:AEBA](x2/x2-service-04b394.md), [04:AEE0](x2/x2-magna-centipede.md), [04:AF83](x2/x2-magna-centipede.md) |
| `08:B96A` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b79a](x2/x2-service-08b79a.md), [x2-service-08beb3](x2/x2-service-08beb3.md) | [08:9701](x2/x2-player-states.md), [08:9798](x2/x2-player-states.md), [08:9803](x2/x2-player-states.md), [08:AECA](x2/x2-service-08beb3.md), [08:B31C](x2/x2-service-08b79a.md), [08:BB29](x2/x2-air-dash.md), [08:BB38](x2/x2-air-dash.md), [08:BEB6](x2/x2-service-08beb3.md) |
| `08:B97C` | [x2-service-08b97c](x2/x2-service-08b97c.md) | [08:96C3](x2/x2-player-states.md), [08:9C85](x2/x2-service-08b97c.md), [08:9D16](x2/x2-air-dash.md), [08:A674](x2/x2-service-08b97c.md), [08:AC92](x2/x2-service-08b97c.md), [08:AD11](x2/x2-service-08b97c.md), [08:B12E](x2/x2-boss-victory.md), [08:B40C](x2/x2-service-08b79a.md) |
| `08:D79A` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md), [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-service-08d865](x2/x2-service-08d865.md) | [02:DC96](x2/x2-crystal-snail.md), [03:B02E](x2/x2-morph-moth.md), [04:9CE7](x2/x2-boss-damage.md), [04:ACB5](x2/x2-magna-centipede.md), [04:C0C6](x2/x2-flame-stag.md), [07:B630](x2/x2-crystal-snail.md), [07:CB92](x2/x2-bubble-crab.md), [07:D82B](x2/x2-sea-canthller.md) |
| `08:E2F1` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-boss-damage](x2/x2-boss-damage.md) | [03:BFD9](x2/x2-additional-checkpoints-12.md), [04:A74C](x2/x2-additional-checkpoints-12.md), [04:B1ED](x2/x2-additional-checkpoints-12.md), [04:C2EB](x2/x2-additional-checkpoints-12.md), [07:BD65](x2/x2-additional-checkpoints-12.md), [07:CA63](x2/x2-additional-checkpoints-12.md), [08:F0A8](x2/x2-additional-checkpoints-12.md), [29:8D8B](x2/x2-additional-checkpoints-12.md) |
| `00:8465` | [x2-service-008457](x2/x2-service-008457.md) | [00:845F](x2/x2-service-008457.md), [00:8910](x2/x2-additional-checkpoints-00.md), [00:9ACB](x2/x2-additional-checkpoints-05.md), [00:9AE3](x2/x2-additional-checkpoints-05.md), [00:9AF0](x2/x2-boss-victory.md), [00:9B10](x2/x2-boss-victory.md), [00:9BEF](x2/x2-boss-victory.md) |
| `00:A1F0` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:8913](x2/x2-additional-checkpoints-00.md), [00:89BF](x2/x2-additional-checkpoints-00.md), [00:89EB](x2/x2-additional-checkpoints-00.md), [00:8A3A](x2/x2-additional-checkpoints-00.md), [00:9ADE](x2/x2-additional-checkpoints-05.md), [00:9C07](x2/x2-additional-checkpoints-03.md), [00:A22E](x2/x2-additional-checkpoints-03.md) |
| `00:D008` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-event-09](x2/x2-event-09.md), [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [00:893B](x2/x2-additional-checkpoints-00.md), [00:893E](x2/x2-additional-checkpoints-00.md), [00:8941](x2/x2-additional-checkpoints-00.md), [00:9CF1](x2/x2-additional-checkpoints-12.md), [00:A7D6](x2/x2-boss-victory.md), [00:B9E5](x2/x2-stage-route.md), [00:CF39](x2/x2-event-0c.md) |
| `00:D98D` | [x2-service-00d98d](x2/x2-service-00d98d.md) | [04:A7A5](x2/x2-boss-damage.md), [04:C1F7](x2/x2-flame-stag.md), [04:C848](x2/x2-service-08dc3c.md), [04:CD8B](x2/x2-service-00d98d.md), [08:EE39](x2/x2-overdrive-ostrich.md), [08:EE56](x2/x2-overdrive-ostrich.md), [08:EF51](x2/x2-overdrive-ostrich.md) |
| `00:DA22` | [x2-service-00da22](x2/x2-service-00da22.md) | [02:B5DB](x2/x2-event-06.md), [04:9A7D](x2/x2-event-14.md), [04:B82B](x2/x2-fortress-boss.md), [04:BEFD](x2/x2-flame-stag.md), [29:9B04](x2/x2-fortress-boss.md), [29:A2BE](x2/x2-fortress-boss.md), [2F:FA08](x2/x2-additional-checkpoints-03.md) |
| `00:DAE5` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-capsule](x2/x2-capsule.md), [x2-event-06](x2/x2-event-06.md), [x2-event-14](x2/x2-event-14.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-morph-moth](x2/x2-morph-moth.md), [x2-proximity](x2/x2-proximity.md) | [00:A6C9](x2/x2-additional-checkpoints-03.md), [01:FCFE](x2/x2-event-14.md), [03:B2A0](x2/x2-morph-moth.md), [04:B810](x2/x2-fortress-boss.md), [07:F2BF](x2/x2-event-06.md), [29:974E](x2/x2-capsule.md), [2A:E580](x2/x2-additional-checkpoints-05.md) |
| `00:DB67` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-service-019bcf](x2/x2-service-019bcf.md) | [01:8A73](x2/x2-item-tracer.md), [01:8DB8](x2/x2-crystal-hunter.md), [01:8E06](x2/x2-crystal-hunter.md), [01:8F73](x2/x2-crystal-hunter.md), [01:9A49](x2/x2-service-019bcf.md), [01:A8B6](x2/x2-service-019bcf.md), [02:DD58](x2/x2-crystal-snail.md) |
| `08:B0A7` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:99E1](x2/x2-service-08dc3c.md), [08:AE1B](x2/x2-service-08beb3.md), [08:AE9D](x2/x2-buster-storage.md), [08:AED8](x2/x2-service-08beb3.md), [08:AF6D](x2/x2-service-08beb3.md), [08:AFEF](x2/x2-buster-storage.md), [08:B018](x2/x2-service-08beb3.md) |
| `08:B79A` | [x2-service-08b79a](x2/x2-service-08b79a.md) | [08:96E9](x2/x2-player-states.md), [08:9772](x2/x2-player-states.md), [08:9ADC](x2/x2-service-08b79a.md), [08:9DAF](x2/x2-air-dash.md), [08:9E03](x2/x2-air-dash.md), [08:B321](x2/x2-service-08b79a.md), [08:B432](x2/x2-service-08b79a.md) |
| `08:C327` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:9726](x2/x2-player-states.md), [08:B334](x2/x2-service-08b957.md), [08:B364](x2/x2-service-08b957.md), [08:B387](x2/x2-service-08b957.md), [08:C41C](x2/x2-service-08b9c8.md), [08:C427](x2/x2-service-08b9c8.md), [08:C432](x2/x2-service-08b9c8.md) |
| `08:C61A` | [x2-air-dash](x2/x2-air-dash.md), [x2-boss-victory](x2/x2-boss-victory.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08beb3](x2/x2-service-08beb3.md) | [08:988E](x2/x2-service-08b9c8.md), [08:995A](x2/x2-wall-contact.md), [08:9B8E](x2/x2-wall-contact.md), [08:9E19](x2/x2-air-dash.md), [08:AEED](x2/x2-service-08beb3.md), [08:B02D](x2/x2-service-08beb3.md), [08:B13D](x2/x2-boss-victory.md) |
| `08:CB5C` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [02:B797](x2/x2-service-08cb60.md), [04:C858](x2/x2-service-08dc3c.md), [08:B6CD](x2/x2-service-08b9c8.md), [08:B6DB](x2/x2-service-08b9c8.md), [08:C21F](x2/x2-service-08ba64.md), [08:C22B](x2/x2-service-08ba64.md), [08:C32D](x2/x2-service-08b9c8.md) |
| `08:CC7F` | [x2-service-08cc7f](x2/x2-service-08cc7f.md) | [01:8F8E](x2/x2-crystal-hunter.md), [01:CB20](x2/x2-service-08d651.md), [01:CB39](x2/x2-service-08d651.md), [02:DC8B](x2/x2-crystal-snail.md), [03:A6D2](x2/x2-service-08d651.md), [29:93A8](x2/x2-service-018011.md), [29:93BE](x2/x2-service-018011.md) |
| `08:D5B5` | [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:96F2](x2/x2-player-states.md), [08:977B](x2/x2-player-states.md), [08:97E1](x2/x2-player-states.md), [08:98FC](x2/x2-service-08b9c8.md), [08:9B43](x2/x2-wall-contact.md), [08:9CC3](x2/x2-service-08b9c8.md), [08:ACB1](x2/x2-service-08b9c8.md) |
| `08:DE4A` | [x2-event-05](x2/x2-event-05.md), [x2-event-07](x2/x2-event-07.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md) | [01:FAF5](x2/x2-event-05.md), [03:F619](x2/x2-event-0e.md), [03:F6F9](x2/x2-event-0f.md), [04:DC20](x2/x2-event-07.md), [04:DC75](x2/x2-event-0c.md), [04:DD7B](x2/x2-event-11.md), [04:DDB4](x2/x2-event-12.md) |
| `00:8507` | [x2-service-008549](x2/x2-service-008549.md) | [00:8488](x2/x2-service-008457.md), [00:8885](x2/x2-additional-checkpoints-00.md), [00:99A2](x2/x2-life-cycle.md), [00:9C1F](x2/x2-additional-checkpoints-12.md), [00:9F67](x2/x2-pause-open.md), [00:9F7A](x2/x2-pause-open.md) |
| `00:AD18` | [x2-event-15](x2/x2-event-15.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-service-00da22](x2/x2-service-00da22.md) | [01:FDC5](x2/x2-event-15.md), [04:B7E7](x2/x2-fortress-boss.md), [04:BEF3](x2/x2-service-00da22.md), [08:E745](x2/x2-additional-checkpoints-07.md), [2A:DF53](x2/x2-additional-checkpoints-05.md), [2A:E577](x2/x2-additional-checkpoints-05.md) |
| `00:DB02` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:A801](x2/x2-buster-storage.md), [08:A87C](x2/x2-buster-storage.md), [08:AEA7](x2/x2-buster-storage.md), [08:AFF9](x2/x2-buster-storage.md), [08:B711](x2/x2-buster-storage.md), [08:B7C4](x2/x2-service-08b79a.md) |
| `00:DB1C` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [04:A5C5](x2/x2-wire-sponge.md), [04:A969](x2/x2-wire-sponge.md), [07:BF57](x2/x2-crystal-snail.md), [07:BF9D](x2/x2-crystal-snail.md), [08:F55A](x2/x2-overdrive-ostrich.md), [08:F597](x2/x2-overdrive-ostrich.md) |
| `07:BDC6` | [x2-service-07bdc6](x2/x2-service-07bdc6.md) | [07:B8EF](x2/x2-service-07bdc6.md), [07:B908](x2/x2-service-07bdc6.md), [07:BAEA](x2/x2-crystal-snail.md), [07:BAF9](x2/x2-crystal-snail.md), [07:BAFC](x2/x2-crystal-snail.md), [07:BAFF](x2/x2-crystal-snail.md) |
| `08:B6E7` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-service-01892b](x2/x2-service-01892b.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:97D8](x2/x2-player-states.md), [08:9853](x2/x2-service-08b9c8.md), [08:9B23](x2/x2-wall-contact.md), [08:9BE5](x2/x2-buster-storage.md), [08:9CBA](x2/x2-service-08ba64.md), [08:9D59](x2/x2-air-dash.md) |
| `08:B930` | [x2-service-08b957](x2/x2-service-08b957.md) | [08:9823](x2/x2-player-states.md), [08:9896](x2/x2-service-08b9c8.md), [08:9B93](x2/x2-service-08b957.md), [08:9BEA](x2/x2-service-08b957.md), [08:9D01](x2/x2-service-08ba64.md), [08:9D82](x2/x2-air-dash.md) |
| `08:C610` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:97A9](x2/x2-player-states.md), [08:9812](x2/x2-player-states.md), [08:9CEF](x2/x2-service-08ba64.md), [08:9D70](x2/x2-air-dash.md), [08:ACEA](x2/x2-speed-burner.md), [08:AD4C](x2/x2-speed-burner.md) |
| `08:C669` | [x2-air-dash](x2/x2-air-dash.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:96C0](x2/x2-player-states.md), [08:97BE](x2/x2-player-states.md), [08:9BC4](x2/x2-buster-storage.md), [08:9D8B](x2/x2-air-dash.md), [08:B307](x2/x2-service-08b79a.md), [08:B9E0](x2/x2-service-08b9c8.md) |
| `08:C9B8` | [x2-service-08c9b8](x2/x2-service-08c9b8.md) | [01:8E0A](x2/x2-crystal-hunter.md), [01:A0B3](x2/x2-bubble-splash-orbit.md), [01:CDAD](x2/x2-capsule.md), [07:B877](x2/x2-crystal-snail.md), [08:FC3A](x2/x2-overdrive-ostrich.md), [29:93D0](x2/x2-capsule.md) |
| `08:D651` | [x2-service-08d651](x2/x2-service-08d651.md) | [01:8F92](x2/x2-crystal-hunter.md), [01:CB24](x2/x2-service-08d651.md), [01:CB3D](x2/x2-service-08d651.md), [02:DC8F](x2/x2-crystal-snail.md), [29:93AF](x2/x2-service-018011.md), [29:93C5](x2/x2-service-018011.md) |
| `08:DBE4` | [x2-service-08cc7f](x2/x2-service-08cc7f.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:C877](x2/x2-service-08dc3c.md), [08:991D](x2/x2-service-08d651.md), [08:9B64](x2/x2-wall-contact.md), [08:9C4C](x2/x2-wall-contact.md), [08:CD10](x2/x2-service-08cc7f.md), [08:D005](x2/x2-service-08ceb5.md) |
| `08:DC3C` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:B2D8](x2/x2-service-08dc3c.md), [04:B70F](x2/x2-magna-centipede.md), [04:C118](x2/x2-flame-stag.md), [04:C1A9](x2/x2-flame-stag.md), [04:C86E](x2/x2-service-08dc3c.md), [04:CB5B](x2/x2-service-08dc3c.md) |
| `00:81A0` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-boss-damage](x2/x2-boss-damage.md), [x2-event-15](x2/x2-event-15.md), [x2-service-00da22](x2/x2-service-00da22.md) | [00:80AA](x2/x2-boot-scheduler.md), [00:81B1](x2/x2-boss-damage.md), [00:AD30](x2/x2-event-15.md), [00:B0F9](x2/x2-event-15.md), [00:B250](x2/x2-boot-scheduler.md) |
| `00:E009` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md), [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EA65](x2/x2-gator-scroll.md), [03:F6D0](x2/x2-event-0e.md), [03:F79D](x2/x2-event-0f.md), [04:DD3B](x2/x2-event-0c.md), [2A:FAE2](x2/x2-event-0d.md) |
| `01:D40B` | [x2-life-cycle](x2/x2-life-cycle.md) | [01:D57A](x2/x2-sub-tanks.md), [01:DBD7](x2/x2-sub-tanks.md), [01:E3E3](x2/x2-life-cycle.md), [01:E41E](x2/x2-life-cycle.md), [01:E44C](x2/x2-life-cycle.md) |
| `04:B3EB` | [x2-service-04b394](x2/x2-service-04b394.md) | [04:AE44](x2/x2-service-04b394.md), [04:AE7A](x2/x2-service-04b394.md), [04:AECF](x2/x2-service-04b394.md), [04:AF9D](x2/x2-magna-centipede.md), [04:AFB6](x2/x2-service-04b2eb.md) |
| `08:BA47` | [x2-service-08d651](x2/x2-service-08d651.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:98F9](x2/x2-service-08b9c8.md), [08:9912](x2/x2-service-08d651.md), [08:9B40](x2/x2-wall-contact.md), [08:9B59](x2/x2-wall-contact.md), [08:9C20](x2/x2-wall-contact.md) |
| `08:BEB3` | [x2-service-08beb3](x2/x2-service-08beb3.md) | [08:9836](x2/x2-service-08b9c8.md), [08:9865](x2/x2-service-08b9c8.md), [08:994F](x2/x2-service-08beb3.md), [08:ADFC](x2/x2-service-08beb3.md), [08:AF4E](x2/x2-service-08beb3.md) |
| `08:CE4C` | [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CD75](x2/x2-spin-wheel.md), [08:D2E2](x2/x2-terrain-slopes.md), [08:D349](x2/x2-terrain-slopes.md), [08:D3BC](x2/x2-terrain-slopes.md), [08:D427](x2/x2-terrain-slopes.md) |
| `08:D673` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9902](x2/x2-service-08b9c8.md), [08:9B49](x2/x2-wall-contact.md), [08:9C0D](x2/x2-wall-contact.md), [08:BB1A](x2/x2-air-dash.md), [08:BBAE](x2/x2-air-dash.md) |
| `08:DC9C` | [x2-intro-door](x2/x2-intro-door.md) | [00:A4FF](x2/x2-additional-checkpoints-07.md), [01:D67F](x2/x2-sub-tanks.md), [01:DC71](x2/x2-sub-tanks.md), [01:DDCB](x2/x2-intro-door.md), [01:E51F](x2/x2-life-cycle.md) |
| `08:E0F0` | [x2-event-02](x2/x2-event-02.md) | [01:8F18](x2/x2-crystal-hunter.md), [01:F60F](x2/x2-event-02.md), [01:F647](x2/x2-event-02.md), [01:F67F](x2/x2-event-02.md), [03:CCA3](x2/x2-event-11.md) |
| `08:E2E5` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:9C8C](x2/x2-wire-sponge.md), [04:ACA5](x2/x2-magna-centipede.md), [04:C090](x2/x2-flame-stag.md), [07:B5DF](x2/x2-crystal-snail.md), [07:C29F](x2/x2-bubble-crab.md) |
| `08:F6C9` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EE52](x2/x2-overdrive-ostrich.md), [08:EE75](x2/x2-overdrive-ostrich.md), [08:EF4D](x2/x2-overdrive-ostrich.md), [08:EF69](x2/x2-overdrive-ostrich.md), [08:EF88](x2/x2-overdrive-ostrich.md) |
| `2A:BFCB` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:A726](x2/x2-boss-damage.md), [04:A79C](x2/x2-boss-damage.md), [04:A8DA](x2/x2-boss-damage.md), [04:B1D6](x2/x2-magna-centipede.md), [2A:E552](x2/x2-additional-checkpoints-05.md) |
| `00:84FB` | [x2-service-008549](x2/x2-service-008549.md) | [00:C335](x2/x2-pause-return.md), [01:DD3E](x2/x2-intro-door.md), [01:DD44](x2/x2-intro-door.md), [2A:BFEF](x2/x2-boss-damage.md) |
| `00:9D67` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md), [x2-life-cycle](x2/x2-life-cycle.md) | [00:8EAD](x2/x2-additional-checkpoints-06.md), [00:97E3](x2/x2-life-cycle.md), [00:A1F3](x2/x2-additional-checkpoints-00.md), [00:A6B8](x2/x2-additional-checkpoints-03.md) |
| `00:A110` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-boss-victory](x2/x2-boss-victory.md), [x2-stage-route](x2/x2-stage-route.md) | [00:9717](x2/x2-stage-route.md), [00:9A71](x2/x2-additional-checkpoints-03.md), [00:9A8D](x2/x2-additional-checkpoints-03.md), [00:A10B](x2/x2-additional-checkpoints-03.md) |
| `00:ADC9` | [x2-service-00da22](x2/x2-service-00da22.md) | [00:AD72](x2/x2-service-00da22.md), [00:ADB7](x2/x2-service-00da22.md), [00:AE58](x2/x2-service-00da22.md), [00:AE6A](x2/x2-service-00da22.md) |
| `00:B78A` | [x2-service-01de92](x2/x2-service-01de92.md) | [00:B6B6](x2/x2-service-01de92.md), [00:B6BE](x2/x2-service-01de92.md), [00:B6CD](x2/x2-service-01de92.md), [00:B6D5](x2/x2-service-01de92.md) |
| `00:C65C` | [x2-pause-open](x2/x2-pause-open.md) | [00:C128](x2/x2-pause-open.md), [00:C237](x2/x2-pause-open.md), [00:C245](x2/x2-pause-open.md), [00:C32E](x2/x2-pause-open.md) |
| `00:C695` | [x2-pause-open](x2/x2-pause-open.md) | [00:C650](x2/x2-pause-open.md), [00:C656](x2/x2-pause-open.md), [00:C673](x2/x2-pause-open.md), [00:C689](x2/x2-pause-open.md) |
| `00:DB74` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-proximity](x2/x2-proximity.md) | [00:8EAA](x2/x2-additional-checkpoints-06.md), [00:97E0](x2/x2-life-cycle.md), [00:A1F0](x2/x2-additional-checkpoints-00.md), [00:A6B5](x2/x2-additional-checkpoints-03.md) |
| `00:E690` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md), [x2-event-0b](x2/x2-event-0b.md) | [00:9D78](x2/x2-additional-checkpoints-00.md), [00:E5EC](x2/x2-additional-checkpoints-00.md), [00:E660](x2/x2-additional-checkpoints-00.md), [00:E680](x2/x2-additional-checkpoints-05.md) |
| `01:892B` | [x2-service-01892b](x2/x2-service-01892b.md) | [01:8AED](x2/x2-service-01892b.md), [01:9877](x2/x2-service-01892b.md), [01:A6F9](x2/x2-service-01892b.md), [01:A79D](x2/x2-service-01892b.md) |
| `01:9ABF` | [x2-service-019abf](x2/x2-service-019abf.md) | [01:98CE](x2/x2-service-019abf.md), [01:990A](x2/x2-service-019abf.md), [01:A754](x2/x2-service-019abf.md), [01:A790](x2/x2-service-019abf.md) |
| `01:9B1D` | [x2-service-019bcf](x2/x2-service-019bcf.md), [x2-strike-chain](x2/x2-strike-chain.md) | [01:9A32](x2/x2-service-019abf.md), [01:9B61](x2/x2-service-019bcf.md), [01:9B86](x2/x2-strike-chain.md), [01:A89C](x2/x2-service-019abf.md) |
| `01:9B6C` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9986](x2/x2-strike-chain.md), [01:99EF](x2/x2-strike-chain.md), [01:A7F3](x2/x2-strike-chain.md), [01:A85C](x2/x2-strike-chain.md) |
| `01:FD88` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-15](x2/x2-event-15.md) | [01:FDB7](x2/x2-event-15.md), [01:FDCC](x2/x2-event-15.md), [01:FDE1](x2/x2-dynamic-trigger.md), [01:FDF6](x2/x2-event-15.md) |
| `04:B399` | [x2-service-04b394](x2/x2-service-04b394.md) | [04:AE0A](x2/x2-magna-centipede.md), [04:AE84](x2/x2-service-04b394.md), [04:AEDB](x2/x2-magna-centipede.md), [04:AF68](x2/x2-magna-centipede.md) |
| `08:BAC0` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:973F](x2/x2-player-states.md), [08:988B](x2/x2-service-08b9c8.md), [08:AE22](x2/x2-service-08beb3.md), [08:AF74](x2/x2-service-08beb3.md) |
| `08:BD44` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BC60](x2/x2-weapon-slots.md), [08:BC92](x2/x2-weapon-slots.md), [08:BCD5](x2/x2-buster-storage.md), [08:BD19](x2/x2-buster-storage.md) |
| `08:C232` | [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:9CFC](x2/x2-service-08ba64.md), [08:9D7D](x2/x2-air-dash.md), [08:ACF7](x2/x2-service-08c690.md), [08:AD59](x2/x2-speed-burner.md) |
| `08:C2D3` | [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08beb3](x2/x2-service-08beb3.md) | [08:9891](x2/x2-service-08b9c8.md), [08:995D](x2/x2-wall-contact.md), [08:AEF0](x2/x2-service-08beb3.md), [08:B030](x2/x2-service-08beb3.md) |
| `08:C3BF` | [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:9CC9](x2/x2-service-08b9c8.md), [08:9CD5](x2/x2-service-08ba64.md), [08:ACB7](x2/x2-service-08b9c8.md), [08:ACC5](x2/x2-speed-burner.md) |
| `08:C418` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:9736](x2/x2-player-states.md), [08:9882](x2/x2-service-08b9c8.md), [08:AE13](x2/x2-service-08beb3.md), [08:AF65](x2/x2-service-08beb3.md) |
| `08:CEA8` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CEE3](x2/x2-service-08ceb5.md), [08:CEEF](x2/x2-service-08ceb5.md), [08:D19E](x2/x2-spin-wheel.md), [08:D1A6](x2/x2-spin-wheel.md) |
| `08:D351` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D26E](x2/x2-spin-wheel.md), [08:D27F](x2/x2-spin-wheel.md), [08:D286](x2/x2-spin-wheel.md), [08:D29A](x2/x2-spin-wheel.md) |
| `08:DC64` | [x2-intro-door](x2/x2-intro-door.md) | [01:D625](x2/x2-sub-tanks.md), [01:DC3C](x2/x2-sub-tanks.md), [01:DCE9](x2/x2-intro-door.md), [01:E4AE](x2/x2-life-cycle.md) |
| `2A:F4CE` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:890A](x2/x2-additional-checkpoints-00.md), [00:89BB](x2/x2-additional-checkpoints-00.md), [00:89E7](x2/x2-additional-checkpoints-00.md), [2A:F23C](x2/x2-additional-checkpoints-03.md) |
| `00:80F8` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:80BB](x2/x2-boot-scheduler.md), [00:8128](x2/x2-boot-scheduler.md), [00:8136](x2/x2-boot-scheduler.md) |
| `00:837B` | [x2-service-008457](x2/x2-service-008457.md) | [00:847C](x2/x2-service-008457.md), [00:8495](x2/x2-service-008457.md), [00:84A4](x2/x2-service-008457.md) |
| `00:849D` | [x2-service-008457](x2/x2-service-008457.md) | [04:B867](x2/x2-fortress-boss.md), [29:9B47](x2/x2-fortress-boss.md), [29:A303](x2/x2-fortress-boss.md) |
| `00:A6B5` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md) | [00:A27F](x2/x2-additional-checkpoints-05.md), [00:A382](x2/x2-additional-checkpoints-03.md), [00:A57A](x2/x2-additional-checkpoints-07.md) |
| `00:B23F` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:AD6F](x2/x2-service-00da22.md), [00:AFD4](x2/x2-boot-scheduler.md), [00:C413](x2/x2-pause-open.md) |
| `00:B350` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md) | [00:9E88](x2/x2-additional-checkpoints-00.md), [00:9EA9](x2/x2-additional-checkpoints-00.md), [00:9EDB](x2/x2-additional-checkpoints-07.md) |
| `00:D834` | [x2-service-00d834](x2/x2-service-00d834.md) | [00:CFDA](x2/x2-intro-door.md), [00:D1FA](x2/x2-event-14.md), [29:93D4](x2/x2-capsule.md) |
| `00:DA02` | [x2-intro-door](x2/x2-intro-door.md) | [01:DD82](x2/x2-intro-door.md), [07:B86F](x2/x2-crystal-snail.md), [2A:F2DC](x2/x2-additional-checkpoints-00.md) |
| `00:DAB1` | [x2-service-019abf](x2/x2-service-019abf.md) | [01:8F21](x2/x2-crystal-hunter.md), [01:9AA2](x2/x2-service-019abf.md), [01:A8BF](x2/x2-service-019abf.md) |
| `00:DACB` | [x2-event-00](x2/x2-event-00.md), [x2-event-05](x2/x2-event-05.md), [x2-event-07](x2/x2-event-07.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-14](x2/x2-event-14.md), [x2-event-1b](x2/x2-event-1b.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [01:FB0E](x2/x2-event-05.md), [01:FE32](x2/x2-event-1b.md), [04:DC3A](x2/x2-event-07.md) |
| `00:E65B` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:9B7B](x2/x2-additional-checkpoints-03.md), [00:9CC6](x2/x2-additional-checkpoints-06.md), [08:9591](x2/x2-additional-checkpoints-00.md) |
| `00:EF41` | [x2-stage-route](x2/x2-stage-route.md) | [00:9AB4](x2/x2-additional-checkpoints-03.md), [00:9BE1](x2/x2-additional-checkpoints-03.md), [00:9D58](x2/x2-life-cycle.md) |
| `01:8F77` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [01:8ED5](x2/x2-crystal-hunter.md), [01:8EF9](x2/x2-crystal-hunter.md), [01:8F11](x2/x2-crystal-hunter.md) |
| `01:8FB1` | [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-service-08d865](x2/x2-service-08d865.md) | [01:8ED2](x2/x2-crystal-hunter.md), [01:8EF6](x2/x2-crystal-hunter.md), [01:8F0E](x2/x2-crystal-hunter.md) |
| `01:9B29` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9ABF](x2/x2-service-019abf.md), [01:9B47](x2/x2-service-019bcf.md), [01:9B6C](x2/x2-strike-chain.md) |
| `01:9BCF` | [x2-service-019bcf](x2/x2-service-019bcf.md) | [01:98B1](x2/x2-service-019bcf.md), [01:9A26](x2/x2-service-019bcf.md), [01:A733](x2/x2-service-019bcf.md) |
| `01:9C3A` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:9918](x2/x2-strike-chain.md), [01:9978](x2/x2-strike-chain.md), [01:A7E5](x2/x2-strike-chain.md) |
| `01:9C6A` | [x2-service-019bcf](x2/x2-service-019bcf.md), [x2-strike-chain](x2/x2-strike-chain.md) | [01:9A41](x2/x2-service-019bcf.md), [01:9C46](x2/x2-strike-chain.md), [01:A8AE](x2/x2-service-019bcf.md) |
| `01:E463` | [x2-life-cycle](x2/x2-life-cycle.md) | [01:E3F2](x2/x2-life-cycle.md), [01:E42D](x2/x2-life-cycle.md), [01:E45B](x2/x2-life-cycle.md) |
| `01:F809` | [x2-event-04](x2/x2-event-04.md) | [01:F7D7](x2/x2-event-04.md), [01:F7E9](x2/x2-event-04.md), [01:F7FA](x2/x2-event-04.md) |
| `01:FD77` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-15](x2/x2-event-15.md) | [01:FD3D](x2/x2-dynamic-trigger.md), [01:FD4F](x2/x2-dynamic-trigger.md), [01:FD64](x2/x2-dynamic-trigger.md) |
| `04:B3F9` | [x2-service-04b394](x2/x2-service-04b394.md) | [04:AE37](x2/x2-service-04b394.md), [04:AEB3](x2/x2-service-04b394.md), [04:AF7C](x2/x2-magna-centipede.md) |
| `04:BE0B` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [04:B84A](x2/x2-fortress-boss.md), [29:9B32](x2/x2-fortress-boss.md), [29:A2F0](x2/x2-fortress-boss.md) |
| `08:BA57` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-service-08beb3](x2/x2-service-08beb3.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:9946](x2/x2-wall-contact.md), [08:AEA0](x2/x2-buster-storage.md), [08:AFF2](x2/x2-buster-storage.md) |
| `08:BA8E` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9926](x2/x2-service-08d651.md), [08:9B6D](x2/x2-wall-contact.md), [08:9C55](x2/x2-wall-contact.md) |
| `08:BAA4` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:ADEB](x2/x2-service-08beb3.md), [08:BCEC](x2/x2-buster-storage.md), [08:BD30](x2/x2-buster-storage.md) |
| `08:BD51` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:B05B](x2/x2-buster-storage.md), [08:B095](x2/x2-buster-storage.md), [08:BE09](x2/x2-buster-storage.md) |
| `08:BD79` | [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:BC6B](x2/x2-weapon-slots.md), [08:BC9D](x2/x2-weapon-slots.md), [08:BD67](x2/x2-weapon-slots.md) |
| `08:BD9A` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCDD](x2/x2-buster-storage.md), [08:BD21](x2/x2-buster-storage.md), [08:BDF8](x2/x2-buster-storage.md) |
| `08:BDC6` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCF1](x2/x2-buster-storage.md), [08:BD35](x2/x2-buster-storage.md), [08:BE0F](x2/x2-buster-storage.md) |
| `08:C400` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-service-018011](x2/x2-service-018011.md) | [08:B0E3](x2/x2-boss-victory.md), [08:BD4E](x2/x2-buster-storage.md), [08:BD57](x2/x2-buster-storage.md) |
| `08:C61F` | [x2-boss-victory](x2/x2-boss-victory.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:9C6A](x2/x2-wall-contact.md), [08:A621](x2/x2-checkpoint-loader.md), [08:B234](x2/x2-boss-victory.md) |
| `08:CC3C` | [x2-event-1b](x2/x2-event-1b.md), [x2-sea-canthller](x2/x2-sea-canthller.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CBB2](x2/x2-service-08cb60.md), [08:CBD9](x2/x2-service-01de92.md), [08:CC28](x2/x2-event-1b.md) |
| `08:CEB5` | [x2-service-08ceb5](x2/x2-service-08ceb5.md) | [08:CE7A](x2/x2-terrain-slopes.md), [08:CE8E](x2/x2-terrain-slopes.md), [08:CEA2](x2/x2-terrain-slopes.md) |
| `08:D14E` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CE12](x2/x2-spin-wheel.md), [08:CE2F](x2/x2-spin-wheel.md), [08:CE46](x2/x2-spin-wheel.md) |
| `08:D60C` | [x2-air-dash](x2/x2-air-dash.md) | [08:9706](x2/x2-player-states.md), [08:BB5C](x2/x2-air-dash.md), [08:BB84](x2/x2-air-dash.md) |
| `08:E2D4` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [04:B37D](x2/x2-magna-centipede.md), [04:B4CF](x2/x2-service-04b2eb.md), [2A:F1BA](x2/x2-additional-checkpoints-12.md) |
| `2A:A811` | [x2-event-1b](x2/x2-event-1b.md), [x2-sea-canthller](x2/x2-sea-canthller.md) | [01:FE19](x2/x2-event-1b.md), [07:D980](x2/x2-sea-canthller.md), [2A:F19F](x2/x2-additional-checkpoints-12.md) |
| `2A:AECE` | [x2-stage-select](x2/x2-stage-select.md) | [2A:AE6F](x2/x2-stage-select.md), [2A:AE9E](x2/x2-stage-select.md), [2A:AECB](x2/x2-stage-select.md) |
| `00:816B` | [x2-pause-return](x2/x2-pause-return.md) | [00:8613](x2/x2-pause-return.md), [00:C1AB](x2/x2-pause-open.md) |
| `00:81AC` | [x2-boss-damage](x2/x2-boss-damage.md) | [00:9CE4](x2/x2-additional-checkpoints-12.md), [2A:C01D](x2/x2-boss-damage.md) |
| `00:85FD` | [x2-pause-return](x2/x2-pause-return.md) | [00:997D](x2/x2-pause-return.md), [00:C174](x2/x2-pause-open.md) |
| `00:9FBC` | [x2-service-00d834](x2/x2-service-00d834.md) | [00:8FF5](x2/x2-service-00d834.md), [00:995C](x2/x2-pause-return.md) |
| `00:A195` | [x2-service-00d834](x2/x2-service-00d834.md) | [00:8FFD](x2/x2-service-00d834.md), [00:9964](x2/x2-pause-return.md) |
| `00:A219` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:9AF3](x2/x2-additional-checkpoints-03.md), [00:9B13](x2/x2-additional-checkpoints-03.md) |
| `00:A6C6` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:A291](x2/x2-additional-checkpoints-05.md), [00:A3AF](x2/x2-additional-checkpoints-03.md) |
| `00:AD1C` | [x2-event-15](x2/x2-event-15.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-service-00da22](x2/x2-service-00da22.md) | [00:AD18](x2/x2-event-15.md), [00:BA5D](x2/x2-stage-route.md) |
| `00:AEE4` | [x2-service-00da22](x2/x2-service-00da22.md) | [00:AE34](x2/x2-service-00da22.md), [00:AE4E](x2/x2-service-00da22.md) |
| `00:B1B2` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-15](x2/x2-event-15.md) | [00:9F2A](x2/x2-additional-checkpoints-00.md), [00:B1AD](x2/x2-dynamic-trigger.md) |
| `00:B36E` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md) | [00:B35A](x2/x2-additional-checkpoints-07.md), [00:B35F](x2/x2-additional-checkpoints-07.md) |
| `00:B8CD` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [00:B885](x2/x2-service-08cb60.md), [00:B8C8](x2/x2-service-08cb60.md) |
| `00:C9F4` | [x2-sub-tanks](x2/x2-sub-tanks.md) | [00:C242](x2/x2-pause-open.md), [00:C456](x2/x2-pause-open.md) |
| `00:CF80` | [x2-service-08b97c](x2/x2-service-08b97c.md) | [00:A7D9](x2/x2-boss-victory.md), [00:CF49](x2/x2-event-14.md) |
| `00:D0A0` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md) | [00:A7D3](x2/x2-boss-victory.md), [00:CEBA](x2/x2-spin-wheel.md) |
| `00:D1C1` | [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-event-14](x2/x2-event-14.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-service-00da22](x2/x2-service-00da22.md), [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:B9E2](x2/x2-stage-route.md), [00:CEEE](x2/x2-wheel-gator.md) |
| `00:D957` | [x2-service-00d98d](x2/x2-service-00d98d.md) | [01:935D](x2/x2-service-00d98d.md), [04:B3F4](x2/x2-service-04b394.md) |
| `00:DCE9` | [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:DC9D](x2/x2-event-11.md), [00:DCD6](x2/x2-event-11.md) |
| `00:DDB3` | [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-14](x2/x2-event-14.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:DCFC](x2/x2-event-11.md), [00:DD1E](x2/x2-event-0b.md) |
| `00:DEDC` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0f](x2/x2-event-0f.md) | [00:9CF7](x2/x2-additional-checkpoints-12.md), [00:CF2C](x2/x2-event-0c.md) |
| `00:E52E` | [x2-pause-return](x2/x2-pause-return.md) | [00:98F3](x2/x2-boss-victory.md), [00:9BB7](x2/x2-additional-checkpoints-03.md) |
| `01:88CD` | [x2-service-01892b](x2/x2-service-01892b.md) | [01:85C6](x2/x2-service-00d98d.md), [01:866C](x2/x2-service-01892b.md) |
| `01:8A77` | [x2-item-tracer](x2/x2-item-tracer.md) | [01:8A00](x2/x2-item-tracer.md), [01:8A26](x2/x2-item-tracer.md) |
| `01:8FA0` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [01:8ECF](x2/x2-crystal-hunter.md), [01:8EF3](x2/x2-crystal-hunter.md) |
| `01:9A4D` | [x2-strike-chain](x2/x2-strike-chain.md) | [01:98C8](x2/x2-service-019abf.md), [01:A74E](x2/x2-service-019abf.md) |
| `01:9A7E` | [x2-service-019abf](x2/x2-service-019abf.md) | [01:98CB](x2/x2-service-019abf.md), [01:A751](x2/x2-service-019abf.md) |
| `01:9B47` | [x2-service-019bcf](x2/x2-service-019bcf.md) | [01:9990](x2/x2-service-019bcf.md), [01:A7FD](x2/x2-service-019bcf.md) |
| `01:9B91` | [x2-service-019bcf](x2/x2-service-019bcf.md) | [01:9995](x2/x2-service-019bcf.md), [01:A802](x2/x2-service-019bcf.md) |
| `01:9C01` | [x2-service-019bcf](x2/x2-service-019bcf.md) | [01:9904](x2/x2-service-019abf.md), [01:A78A](x2/x2-service-019abf.md) |
| `01:A0FE` | [x2-bubble-splash-orbit](x2/x2-bubble-splash-orbit.md) | [01:A05D](x2/x2-bubble-splash-orbit.md), [01:A0A2](x2/x2-bubble-splash-orbit.md) |
| `01:DE92` | [x2-service-01de92](x2/x2-service-01de92.md) | [01:DD33](x2/x2-intro-door.md), [01:DD5C](x2/x2-intro-door.md) |
| `02:E813` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [02:E5CD](x2/x2-additional-checkpoints-05.md), [02:E642](x2/x2-additional-checkpoints-00.md) |
| `04:B2EB` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [04:ACCB](x2/x2-magna-centipede.md), [04:ACFF](x2/x2-magna-centipede.md) |
| `04:B4B1` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [04:ACF4](x2/x2-magna-centipede.md), [04:AFCB](x2/x2-service-04b2eb.md) |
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
| `07:CFF4` | [x2-service-07cff4](x2/x2-service-07cff4.md) | [07:CCE8](x2/x2-bubble-crab.md), [07:CD41](x2/x2-bubble-crab.md) |
| `07:D081` | [x2-service-07d081](x2/x2-service-07d081.md) | [07:CCC9](x2/x2-bubble-crab.md), [07:CD07](x2/x2-bubble-crab.md) |
| `08:98A2` | [x2-air-dash](x2/x2-air-dash.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:986F](x2/x2-service-08b9c8.md), [08:987B](x2/x2-service-08b9c8.md) |
| `08:9B9F` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9AEC](x2/x2-wall-contact.md), [08:9B14](x2/x2-wall-contact.md) |
| `08:AD8F` | [x2-speed-burner](x2/x2-speed-burner.md) | [08:ACA5](x2/x2-speed-burner.md), [08:AD24](x2/x2-speed-burner.md) |
| `08:B034` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AE18](x2/x2-service-08beb3.md), [08:AE9A](x2/x2-buster-storage.md) |
| `08:B047` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AF6A](x2/x2-service-08beb3.md), [08:AFEC](x2/x2-buster-storage.md) |
| `08:B05F` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:A807](x2/x2-buster-storage.md), [08:AEAD](x2/x2-buster-storage.md) |
| `08:B078` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:A882](x2/x2-buster-storage.md), [08:AFFF](x2/x2-buster-storage.md) |
| `08:B837` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:B717](x2/x2-buster-storage.md), [08:B7CA](x2/x2-service-08b79a.md) |
| `08:BA64` | [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:BB30](x2/x2-air-dash.md), [08:BBC1](x2/x2-air-dash.md) |
| `08:BA6B` | [x2-air-dash](x2/x2-air-dash.md) | [08:BB3F](x2/x2-air-dash.md), [08:BBCD](x2/x2-air-dash.md) |
| `08:BA72` | [x2-air-dash](x2/x2-air-dash.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:9CEC](x2/x2-service-08ba64.md), [08:ACE7](x2/x2-speed-burner.md) |
| `08:BA79` | [x2-air-dash](x2/x2-air-dash.md), [x2-speed-burner](x2/x2-speed-burner.md) | [08:9D6D](x2/x2-air-dash.md), [08:AD49](x2/x2-speed-burner.md) |
| `08:BA86` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-boss-victory](x2/x2-boss-victory.md) | [08:953B](x2/x2-additional-checkpoints-00.md), [08:B242](x2/x2-boss-victory.md) |
| `08:BAAB` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:AF3D](x2/x2-service-08beb3.md), [08:BE0C](x2/x2-buster-storage.md) |
| `08:BAB2` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BCF6](x2/x2-buster-storage.md), [08:BD3A](x2/x2-buster-storage.md) |
| `08:BAB9` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-service-08beb3](x2/x2-service-08beb3.md) | [08:AECD](x2/x2-service-08beb3.md), [08:BE14](x2/x2-buster-storage.md) |
| `08:BB49` | [x2-air-dash](x2/x2-air-dash.md), [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:BB24](x2/x2-air-dash.md), [08:BBB8](x2/x2-air-dash.md) |
| `08:BB65` | [x2-air-dash](x2/x2-air-dash.md) | [08:BB33](x2/x2-air-dash.md), [08:BBC4](x2/x2-air-dash.md) |
| `08:BD5D` | [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:BCD8](x2/x2-buster-storage.md), [08:BD1C](x2/x2-buster-storage.md) |
| `08:C1D0` | [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:9CAB](x2/x2-service-08ba64.md), [08:ACA8](x2/x2-speed-burner.md) |
| `08:C2ED` | [x2-air-dash](x2/x2-air-dash.md), [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:9CE7](x2/x2-service-08ba64.md), [08:9D68](x2/x2-air-dash.md) |
| `08:CB6F` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CEB5](x2/x2-service-08ceb5.md), [08:D15A](x2/x2-spin-wheel.md) |
| `08:CD2E` | [x2-service-08cc7f](x2/x2-service-08cc7f.md) | [01:8F9B](x2/x2-crystal-hunter.md), [03:A6DF](x2/x2-service-08d651.md) |
| `08:D6FA` | [x2-player-states](x2/x2-player-states.md) | [08:D722](x2/x2-player-states.md), [08:D73A](x2/x2-player-states.md) |
| `08:D71C` | [x2-player-states](x2/x2-player-states.md) | [08:9430](x2/x2-boss-victory.md), [08:BE9B](x2/x2-player-states.md) |
| `08:DA15` | [x2-body-giga-crush](x2/x2-body-giga-crush.md), [x2-service-08cc7f](x2/x2-service-08cc7f.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [08:D9CC](x2/x2-body-giga-crush.md), [08:DC08](x2/x2-service-08cc7f.md) |
| `08:DBAC` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:C7C5](x2/x2-service-08dc3c.md), [04:CB6C](x2/x2-service-08dc3c.md) |
| `08:DDF6` | [x2-event-14](x2/x2-event-14.md) | [01:DD1B](x2/x2-intro-door.md), [01:FCFA](x2/x2-event-14.md) |
| `29:96D1` | [x2-service-018011](x2/x2-service-018011.md) | [29:95C1](x2/x2-capsule.md), [29:95E3](x2/x2-capsule.md) |
| `29:974B` | [x2-capsule](x2/x2-capsule.md) | [29:95D9](x2/x2-capsule.md), [29:961F](x2/x2-capsule.md) |
| `29:9771` | [x2-service-018011](x2/x2-service-018011.md) | [29:95DE](x2/x2-capsule.md), [29:960E](x2/x2-capsule.md) |
| `29:97B6` | [x2-service-018011](x2/x2-service-018011.md) | [29:93AC](x2/x2-service-018011.md), [29:93C2](x2/x2-service-018011.md) |
| `2A:AA43` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A96C](x2/x2-event-1b.md), [2A:A97F](x2/x2-event-1b.md) |
| `2A:AD62` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF13](x2/x2-stage-select.md), [00:BFE4](x2/x2-stage-select.md) |
| `2A:ADA5` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF17](x2/x2-stage-select.md), [00:BFE8](x2/x2-stage-select.md) |
| `2A:ADF2` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF1B](x2/x2-stage-select.md), [00:BFEC](x2/x2-stage-select.md) |
| `2A:C158` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:BFE0](x2/x2-boss-damage.md), [2A:C029](x2/x2-boss-damage.md) |
| `2A:F4E9` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md) | [2A:F20E](x2/x2-additional-checkpoints-03.md), [2A:F230](x2/x2-additional-checkpoints-03.md) |
| `7E:2043` | [x2-service-7e2043](x2/x2-service-7e2043.md) | [08:830B](x2/x2-interrupts.md), [08:833F](x2/x2-interrupts.md) |
| `7E:219D` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [08:830E](x2/x2-interrupts.md), [08:8342](x2/x2-interrupts.md) |
| `7E:2596` | [x2-interrupts](x2/x2-interrupts.md) | [08:803A](x2/x2-interrupts.md), [08:84C2](x2/x2-interrupts.md) |
| `00:8036` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-player-states](x2/x2-player-states.md), [x2-service-00da22](x2/x2-service-00da22.md), [x2-service-018011](x2/x2-service-018011.md), [x2-service-01892b](x2/x2-service-01892b.md), [x2-service-07d081](x2/x2-service-07d081.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08ba64](x2/x2-service-08ba64.md), [x2-service-7e219d](x2/x2-service-7e219d.md), [x2-stage-select](x2/x2-stage-select.md), [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:9A02](x2/x2-additional-checkpoints-03.md) |
| `00:80BE` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:8012](x2/x2-boot-scheduler.md) |
| `00:8157` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:ADC6](x2/x2-service-00da22.md) |
| `00:848B` | [x2-service-008457](x2/x2-service-008457.md) | [00:8472](x2/x2-service-008457.md) |
| `00:850B` | [x2-service-008549](x2/x2-service-008549.md) | [00:8500](x2/x2-service-008549.md) |
| `00:8568` | [x2-boot-scheduler](x2/x2-boot-scheduler.md) | [00:80AD](x2/x2-boot-scheduler.md) |
| `00:8669` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [00:8665](x2/x2-service-7e219d.md) |
| `00:8815` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [00:835C](x2/x2-additional-checkpoints-00.md) |
| `00:9947` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:98EB](x2/x2-boss-victory.md) |
| `00:9ABC` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:9AE6](x2/x2-additional-checkpoints-03.md) |
| `00:9B20` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:9A6E](x2/x2-additional-checkpoints-03.md) |
| `00:9D6E` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md), [x2-life-cycle](x2/x2-life-cycle.md) | [00:9C5D](x2/x2-additional-checkpoints-12.md) |
| `00:9F3E` | [x2-pause-open](x2/x2-pause-open.md) | [00:9905](x2/x2-additional-checkpoints-12.md) |
| `00:9F9D` | [x2-service-00d834](x2/x2-service-00d834.md) | [00:9F72](x2/x2-pause-open.md) |
| `00:9FDB` | [x2-stage-route](x2/x2-stage-route.md) | [00:9688](x2/x2-life-cycle.md) |
| `00:9FE9` | [x2-stage-route](x2/x2-stage-route.md) | [00:9779](x2/x2-additional-checkpoints-05.md) |
| `00:A003` | [x2-service-00d834](x2/x2-service-00d834.md) | [00:A1C9](x2/x2-service-00d834.md) |
| `00:A106` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md) | [2A:F223](x2/x2-additional-checkpoints-03.md) |
| `00:A231` | [x2-pause-return](x2/x2-pause-return.md) | [00:9980](x2/x2-pause-return.md) |
| `00:A250` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-boss-victory](x2/x2-boss-victory.md) | [00:9D16](x2/x2-additional-checkpoints-03.md) |
| `00:A7AC` | [x2-boss-victory](x2/x2-boss-victory.md) | [00:9A61](x2/x2-additional-checkpoints-03.md) |
| `00:AE17` | [x2-service-00da22](x2/x2-service-00da22.md) | [00:AD83](x2/x2-service-00da22.md) |
| `00:AE51` | [x2-service-00da22](x2/x2-service-00da22.md) | [00:AED1](x2/x2-service-00da22.md) |
| `00:B0E1` | [x2-event-15](x2/x2-event-15.md) | [01:FDDA](x2/x2-event-15.md) |
| `00:B0E5` | [x2-event-15](x2/x2-event-15.md) | [00:B0E1](x2/x2-event-15.md) |
| `00:B1A8` | [x2-dynamic-trigger](x2/x2-dynamic-trigger.md), [x2-event-15](x2/x2-event-15.md) | [01:FDEF](x2/x2-additional-checkpoints-05.md) |
| `00:B69E` | [x2-service-01de92](x2/x2-service-01de92.md) | [00:B69A](x2/x2-service-01de92.md) |
| `00:B78E` | [x2-service-01de92](x2/x2-service-01de92.md) | [00:B6D8](x2/x2-service-01de92.md) |
| `00:B7CC` | [x2-service-01de92](x2/x2-service-01de92.md) | [00:B6A7](x2/x2-service-01de92.md) |
| `00:B803` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md) | [00:B354](x2/x2-additional-checkpoints-07.md) |
| `00:B83A` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [00:9E77](x2/x2-additional-checkpoints-03.md) |
| `00:B978` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [00:B8CF](x2/x2-service-08cb60.md) |
| `00:B9BE` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [00:B83D](x2/x2-service-08cb60.md) |
| `00:B9D5` | [x2-service-08cb60](x2/x2-service-08cb60.md) | [00:B888](x2/x2-service-08cb60.md) |
| `00:B9D6` | [x2-stage-route](x2/x2-stage-route.md) | [00:9727](x2/x2-stage-route.md) |
| `00:BC69` | [x2-stage-select](x2/x2-stage-select.md) | [00:96F2](x2/x2-boss-victory.md) |
| `00:C0A4` | [x2-pause-open](x2/x2-pause-open.md) | [00:9F99](x2/x2-pause-open.md) |
| `00:C0B0` | [x2-pause-open](x2/x2-pause-open.md), [x2-pause-return](x2/x2-pause-return.md) | [00:9983](x2/x2-pause-return.md) |
| `00:C3C0` | [x2-pause-open](x2/x2-pause-open.md) | [00:C117](x2/x2-pause-open.md) |
| `00:C5DA` | [x2-sub-tanks](x2/x2-sub-tanks.md) | [00:C2F9](x2/x2-pause-open.md) |
| `00:C622` | [x2-pause-open](x2/x2-pause-open.md) | [00:C197](x2/x2-pause-open.md) |
| `00:C64B` | [x2-pause-open](x2/x2-pause-open.md) | [00:C125](x2/x2-pause-open.md) |
| `00:C6C0` | [x2-service-7e2043](x2/x2-service-7e2043.md) | [00:C104](x2/x2-pause-open.md) |
| `00:C6F9` | [x2-service-7e2043](x2/x2-service-7e2043.md) | [00:C39F](x2/x2-pause-return.md) |
| `00:CB7E` | [x2-pause-open](x2/x2-pause-open.md) | [00:C3A5](x2/x2-pause-open.md) |
| `00:CBDA` | [x2-pause-open](x2/x2-pause-open.md) | [00:CB85](x2/x2-pause-open.md) |
| `00:CE41` | [x2-boot-scheduler](x2/x2-boot-scheduler.md), [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:8016](x2/x2-boot-scheduler.md) |
| `00:CFF1` | [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-intro-door](x2/x2-intro-door.md), [x2-life-cycle](x2/x2-life-cycle.md) | [00:CFAD](x2/x2-additional-checkpoints-12.md) |
| `00:CFFB` | [x2-gator-scroll](x2/x2-gator-scroll.md), [x2-intro-door](x2/x2-intro-door.md), [x2-life-cycle](x2/x2-life-cycle.md) | [00:CFD1](x2/x2-intro-door.md) |
| `00:D02D` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [00:CF34](x2/x2-event-0c.md) |
| `00:D0C2` | [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md) | [00:CEB5](x2/x2-spin-wheel.md) |
| `00:D0F0` | [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:D0AC](x2/x2-crystal-hunter.md) |
| `00:D0FA` | [x2-crystal-hunter](x2/x2-crystal-hunter.md), [x2-item-tracer](x2/x2-item-tracer.md), [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:D0D0](x2/x2-item-tracer.md) |
| `00:D107` | [x2-service-019abf](x2/x2-service-019abf.md) | [00:A7DC](x2/x2-boss-victory.md) |
| `00:D14D` | [x2-service-019abf](x2/x2-service-019abf.md) | [00:D113](x2/x2-service-019abf.md) |
| `00:D1AA` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:D166](x2/x2-crystal-snail.md) |
| `00:D1E3` | [x2-event-14](x2/x2-event-14.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-service-00d834](x2/x2-service-00d834.md) | [00:CEE9](x2/x2-wheel-gator.md) |
| `00:D211` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-event-14](x2/x2-event-14.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-service-00da22](x2/x2-service-00da22.md), [x2-wheel-gator](x2/x2-wheel-gator.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:D1CD](x2/x2-crystal-snail.md) |
| `00:D21B` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-crystal-snail](x2/x2-crystal-snail.md), [x2-event-14](x2/x2-event-14.md), [x2-fortress-boss](x2/x2-fortress-boss.md), [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-service-00da22](x2/x2-service-00da22.md), [x2-wheel-gator](x2/x2-wheel-gator.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:D1F1](x2/x2-event-14.md) |
| `00:D36D` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D291](x2/x2-service-00d25a.md) |
| `00:D3B3` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D29A](x2/x2-service-00d25a.md) |
| `00:D3F9` | [x2-service-08b97c](x2/x2-service-08b97c.md) | [00:D294](x2/x2-service-00d25a.md) |
| `00:D49C` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D297](x2/x2-service-00d25a.md) |
| `00:D4A7` | [x2-life-cycle](x2/x2-life-cycle.md), [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D25F](x2/x2-life-cycle.md) |
| `00:D5C6` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D513](x2/x2-life-cycle.md) |
| `00:D5D1` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D262](x2/x2-service-00d25a.md) |
| `00:D6E5` | [x2-service-00d25a](x2/x2-service-00d25a.md) | [00:D265](x2/x2-service-00d25a.md) |
| `00:D93A` | [x2-service-00d98d](x2/x2-service-00d98d.md) | [01:860E](x2/x2-service-00d98d.md) |
| `00:D974` | [x2-service-00d98d](x2/x2-service-00d98d.md) | [01:9363](x2/x2-service-00d98d.md) |
| `00:D9A0` | [x2-service-00d98d](x2/x2-service-00d98d.md) | [04:CD85](x2/x2-service-00d98d.md) |
| `00:DA51` | [x2-service-00da22](x2/x2-service-00da22.md) | [00:8BF4](x2/x2-service-00da22.md) |
| `00:DA70` | [x2-event-00](x2/x2-event-00.md), [x2-event-07](x2/x2-event-07.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-14](x2/x2-event-14.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:DD51](x2/x2-event-00.md) |
| `00:DB8B` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-12](x2/x2-event-12.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:9F33](x2/x2-additional-checkpoints-00.md) |
| `00:DD34` | [x2-event-07](x2/x2-event-07.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-11](x2/x2-event-11.md), [x2-event-12](x2/x2-event-12.md), [x2-event-14](x2/x2-event-14.md), [x2-event-dispatch](x2/x2-event-dispatch.md), [x2-proximity](x2/x2-proximity.md) | [00:DDB0](x2/x2-event-11.md) |
| `00:DE60` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE5A](x2/x2-camera-scroll.md) |
| `00:DE7F` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE57](x2/x2-camera-scroll.md) |
| `00:DE9E` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE54](x2/x2-camera-scroll.md) |
| `00:DEBD` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE51](x2/x2-camera-scroll.md) |
| `00:E01D` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md) | [00:E019](x2/x2-event-0c.md) |
| `00:E07B` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0f](x2/x2-event-0f.md) | [00:DF27](x2/x2-event-0c.md) |
| `00:E085` | [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0f](x2/x2-event-0f.md) | [00:DF24](x2/x2-event-0c.md) |
| `00:E08F` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DE5D](x2/x2-camera-scroll.md) |
| `00:E104` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [00:DDF0](x2/x2-gator-scroll.md) |
| `00:E166` | [x2-camera-scroll](x2/x2-camera-scroll.md) | [00:DDFD](x2/x2-camera-scroll.md) |
| `00:E370` | [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md) | [00:E297](x2/x2-additional-checkpoints-06.md) |
| `00:E5E2` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:9E82](x2/x2-additional-checkpoints-00.md) |
| `00:E67B` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [08:A628](x2/x2-checkpoint-loader.md) |
| `01:820B` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:E655](x2/x2-additional-checkpoints-00.md) |
| `01:820F` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md), [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [01:820B](x2/x2-additional-checkpoints-05.md) |
| `01:82FA` | [x2-service-08b97c](x2/x2-service-08b97c.md) | [00:F833](x2/x2-service-08b97c.md) |
| `01:849D` | [x2-service-019abf](x2/x2-service-019abf.md) | [00:FA0F](x2/x2-service-019abf.md) |
| `01:8658` | [x2-service-01892b](x2/x2-service-01892b.md) | [00:F95E](x2/x2-service-01892b.md) |
| `01:88ED` | [x2-service-01892b](x2/x2-service-01892b.md) | [01:86E3](x2/x2-service-01892b.md) |
| `01:8963` | [x2-item-tracer](x2/x2-item-tracer.md) | [00:F963](x2/x2-item-tracer.md) |
| `01:8AC7` | [x2-service-01892b](x2/x2-service-01892b.md) | [00:F968](x2/x2-service-01892b.md) |
| `01:8C07` | [x2-service-01892b](x2/x2-service-01892b.md) | [01:8B42](x2/x2-service-01892b.md) |
| `01:8D1C` | [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [00:F97C](x2/x2-crystal-hunter.md) |
| `01:9816` | [x2-service-019bcf](x2/x2-service-019bcf.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:F995](x2/x2-strike-chain.md) |
| `01:9A9D` | [x2-service-019abf](x2/x2-service-019abf.md) | [01:9907](x2/x2-service-019abf.md) |
| `01:A6A4` | [x2-service-019bcf](x2/x2-service-019bcf.md), [x2-strike-chain](x2/x2-strike-chain.md) | [00:F9C2](x2/x2-strike-chain.md) |
| `01:A733` | [x2-service-019bcf](x2/x2-service-019bcf.md), [x2-strike-chain](x2/x2-strike-chain.md) | [01:A899](x2/x2-strike-chain.md) |
| `01:A8BA` | [x2-service-019abf](x2/x2-service-019abf.md) | [01:A78D](x2/x2-service-019abf.md) |
| `01:CDB5` | [x2-capsule](x2/x2-capsule.md), [x2-service-08b97c](x2/x2-service-08b97c.md) | [01:CD9C](x2/x2-capsule.md) |
| `01:CDF0` | [x2-capsule](x2/x2-capsule.md), [x2-service-08b97c](x2/x2-service-08b97c.md) | [01:CDE8](x2/x2-capsule.md) |
| `01:DA6D` | [x2-life-cycle](x2/x2-life-cycle.md) | [01:D9B5](x2/x2-life-cycle.md) |
| `01:DC93` | [x2-intro-door](x2/x2-intro-door.md) | [00:F5EA](x2/x2-intro-door.md) |
| `01:DDF3` | [x2-service-01de92](x2/x2-service-01de92.md) | [01:DDC8](x2/x2-intro-door.md) |
| `01:DF05` | [x2-service-01de92](x2/x2-service-01de92.md) | [01:FC34](x2/x2-event-0a.md) |
| `01:E345` | [x2-life-cycle](x2/x2-life-cycle.md) | [00:F603](x2/x2-life-cycle.md) |
| `01:E54B` | [x2-life-cycle](x2/x2-life-cycle.md) | [01:E39F](x2/x2-life-cycle.md) |
| `01:E6BE` | [x2-event-09](x2/x2-event-09.md) | [80:F6EA](x2/x2-event-09.md) |
| `01:E721` | [x2-event-09](x2/x2-event-09.md) | [01:E6C5](x2/x2-event-09.md) |
| `01:F068` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [00:F7AE](x2/x2-service-04b2eb.md) |
| `01:F0F1` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [01:F06C](x2/x2-service-04b2eb.md) |
| `01:F49E` | [x2-event-01](x2/x2-event-01.md) | [80:F883](x2/x2-event-01.md) |
| `01:F503` | [x2-event-01](x2/x2-event-01.md) | [01:F4FF](x2/x2-event-01.md) |
| `01:F5B1` | [x2-event-02](x2/x2-event-02.md) | [80:F888](x2/x2-event-02.md) |
| `01:F6BA` | [x2-event-03](x2/x2-event-03.md) | [80:F88D](x2/x2-event-03.md) |
| `01:F7A2` | [x2-event-03](x2/x2-event-03.md) | [01:F6D2](x2/x2-event-03.md) |
| `01:F7B9` | [x2-event-04](x2/x2-event-04.md) | [80:F892](x2/x2-event-04.md) |
| `01:FAE6` | [x2-event-05](x2/x2-event-05.md) | [80:F897](x2/x2-event-05.md) |
| `01:FB4B` | [x2-event-09](x2/x2-event-09.md) | [80:F8A7](x2/x2-event-09.md) |
| `01:FBD8` | [x2-event-0a](x2/x2-event-0a.md) | [80:F8AC](x2/x2-event-0a.md) |
| `01:FC64` | [x2-event-0b](x2/x2-event-0b.md) | [00:F8B1](x2/x2-additional-checkpoints-05.md) |
| `01:FCB2` | [x2-event-13](x2/x2-event-13.md) | [80:F8D5](x2/x2-event-13.md) |
| `01:FCF4` | [x2-event-14](x2/x2-event-14.md) | [80:F8DA](x2/x2-event-14.md) |
| `01:FE05` | [x2-event-1b](x2/x2-event-1b.md) | [80:F8FD](x2/x2-event-1b.md) |
| `02:B5D0` | [x2-event-06](x2/x2-event-06.md) | [80:FCBD](x2/x2-event-06.md) |
| `02:D4B4` | [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md) | [00:FE72](x2/x2-additional-checkpoints-06.md) |
| `02:D61C` | [x2-additional-checkpoints-06](x2/x2-additional-checkpoints-06.md) | [02:D589](x2/x2-additional-checkpoints-06.md) |
| `02:DC2D` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:FAD9](x2/x2-crystal-snail.md) |
| `02:DD5C` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [02:DD29](x2/x2-crystal-snail.md) |
| `02:DD65` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [02:DC93](x2/x2-crystal-snail.md) |
| `02:E50F` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:F7A9](x2/x2-additional-checkpoints-00.md) |
| `02:E5FF` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [02:E513](x2/x2-additional-checkpoints-00.md) |
| `02:E7CB` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [2A:F4E5](x2/x2-additional-checkpoints-00.md) |
| `02:EB1C` | [x2-event-00](x2/x2-event-00.md) | [80:F87E](x2/x2-event-00.md) |
| `02:EB99` | [x2-event-00](x2/x2-event-00.md) | [02:EB26](x2/x2-event-00.md) |
| `03:A82C` | [x2-service-08d651](x2/x2-service-08d651.md) | [03:A6D6](x2/x2-service-08d651.md) |
| `03:CD1C` | [x2-event-11](x2/x2-event-11.md) | [03:CB9A](x2/x2-event-11.md) |
| `03:CD41` | [x2-event-11](x2/x2-event-11.md) | [03:CB2C](x2/x2-event-11.md) |
| `03:EA4B` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [00:F63A](x2/x2-gator-scroll.md) |
| `03:EAC3` | [x2-event-03](x2/x2-event-03.md) | [00:F72B](x2/x2-event-03.md) |
| `03:F615` | [x2-event-0e](x2/x2-event-0e.md) | [80:F8C0](x2/x2-event-0e.md) |
| `03:F6D5` | [x2-event-0e](x2/x2-event-0e.md) | [03:F642](x2/x2-event-0e.md) |
| `03:F6F5` | [x2-event-0f](x2/x2-event-0f.md) | [80:F8C5](x2/x2-event-0f.md) |
| `03:F7A2` | [x2-event-0f](x2/x2-event-0f.md) | [03:F712](x2/x2-event-0f.md) |
| `04:8170` | [x2-pause-open](x2/x2-pause-open.md) | [00:CBDA](x2/x2-pause-open.md) |
| `04:9A29` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-event-14](x2/x2-event-14.md), [x2-wire-sponge](x2/x2-wire-sponge.md) | [00:FD0D](x2/x2-event-14.md) |
| `04:A735` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:9A4B](x2/x2-event-14.md) |
| `04:A739` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md), [x2-boss-damage](x2/x2-boss-damage.md) | [04:A8D7](x2/x2-boss-damage.md) |
| `04:A8ED` | [x2-boss-damage](x2/x2-boss-damage.md) | [04:9D36](x2/x2-boss-damage.md) |
| `04:A969` | [x2-wire-sponge](x2/x2-wire-sponge.md) | [04:A60A](x2/x2-wire-sponge.md) |
| `04:A9B0` | [x2-wire-sponge](x2/x2-wire-sponge.md) | [04:A54A](x2/x2-wire-sponge.md) |
| `04:AB67` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [00:FD5E](x2/x2-magna-centipede.md) |
| `04:AD45` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACBB](x2/x2-magna-centipede.md) |
| `04:B364` | [x2-service-04b394](x2/x2-service-04b394.md) | [04:B213](x2/x2-service-04b394.md) |
| `04:B379` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:ACB2](x2/x2-magna-centipede.md) |
| `04:B47E` | [x2-service-04b2eb](x2/x2-service-04b2eb.md) | [04:B4CA](x2/x2-service-04b2eb.md) |
| `04:B48D` | [x2-magna-centipede](x2/x2-magna-centipede.md) | [04:AD45](x2/x2-magna-centipede.md) |
| `04:B70B` | [x2-magna-centipede](x2/x2-magna-centipede.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:AD27](x2/x2-magna-centipede.md) |
| `04:B793` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FD68](x2/x2-fortress-boss.md) |
| `04:BE8F` | [x2-flame-stag](x2/x2-flame-stag.md), [x2-service-00da22](x2/x2-service-00da22.md) | [00:FD72](x2/x2-flame-stag.md) |
| `04:CAC1` | [x2-flame-stag](x2/x2-flame-stag.md) | [04:C0F6](x2/x2-flame-stag.md) |
| `04:CB39` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:C8AC](x2/x2-service-08dc3c.md) |
| `04:CB60` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [04:C8AF](x2/x2-service-08dc3c.md) |
| `04:D70D` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [00:F735](x2/x2-additional-checkpoints-00.md) |
| `04:DB31` | [x2-event-06](x2/x2-event-06.md) | [80:F89C](x2/x2-event-06.md) |
| `04:DBFA` | [x2-event-06](x2/x2-event-06.md) | [04:DB50](x2/x2-event-06.md) |
| `04:DC11` | [x2-event-07](x2/x2-event-07.md) | [80:F8A1](x2/x2-event-07.md) |
| `04:DC71` | [x2-event-0c](x2/x2-event-0c.md) | [80:F8B6](x2/x2-event-0c.md) |
| `04:DD40` | [x2-event-0c](x2/x2-event-0c.md) | [04:DCB2](x2/x2-event-0c.md) |
| `04:DD70` | [x2-event-11](x2/x2-event-11.md) | [80:F8CB](x2/x2-event-11.md) |
| `04:DDB0` | [x2-event-12](x2/x2-event-12.md) | [80:F8D0](x2/x2-event-12.md) |
| `05:8639` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:FDB3](x2/x2-wheel-gator.md) |
| `05:871C` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8672](x2/x2-wheel-gator.md) |
| `05:8753` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8705](x2/x2-wheel-gator.md) |
| `05:875A` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:86E6](x2/x2-wheel-gator.md) |
| `05:8773` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:870D](x2/x2-wheel-gator.md) |
| `05:8788` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:86EE](x2/x2-wheel-gator.md) |
| `05:87AF` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:8651](x2/x2-wheel-gator.md) |
| `05:87CC` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [05:87B9](x2/x2-wheel-gator.md) |
| `07:B3D3` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [00:FCEF](x2/x2-crystal-snail.md) |
| `07:BE79` | [x2-service-07bdc6](x2/x2-service-07bdc6.md) | [07:B8BF](x2/x2-service-07bdc6.md) |
| `07:BF19` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:B693](x2/x2-crystal-snail.md) |
| `07:BF57` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BB42](x2/x2-crystal-snail.md) |
| `07:BF9D` | [x2-crystal-snail](x2/x2-crystal-snail.md) | [07:BB9F](x2/x2-crystal-snail.md) |
| `07:F15C` | [x2-event-03](x2/x2-event-03.md) | [00:F5F4](x2/x2-event-03.md) |
| `07:F22A` | [x2-event-06](x2/x2-event-06.md) | [00:F5F9](x2/x2-event-06.md) |
| `08:9428` | [x2-boss-victory](x2/x2-boss-victory.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-wheel-gator](x2/x2-wheel-gator.md) | [00:CEA4](x2/x2-boss-victory.md) |
| `08:9827` | [x2-player-states](x2/x2-player-states.md), [x2-service-08b9c8](x2/x2-service-08b9c8.md), [x2-service-08beb3](x2/x2-service-08beb3.md), [x2-wall-contact](x2/x2-wall-contact.md) | [08:97EA](x2/x2-player-states.md) |
| `08:AA63` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [08:AC06](x2/x2-additional-checkpoints-00.md) |
| `08:B2F6` | [x2-service-08b79a](x2/x2-service-08b79a.md), [x2-service-08b957](x2/x2-service-08b957.md) | [08:B2EE](x2/x2-service-08b957.md) |
| `08:B6C7` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:9930](x2/x2-service-08b9c8.md) |
| `08:B926` | [x2-service-08b79a](x2/x2-service-08b79a.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:B885](x2/x2-service-08b79a.md) |
| `08:B99E` | [x2-intro-door](x2/x2-intro-door.md), [x2-player-states](x2/x2-player-states.md), [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [08:9615](x2/x2-air-dash.md) |
| `08:B9BF` | [x2-air-dash](x2/x2-air-dash.md) | [08:9DCA](x2/x2-air-dash.md) |
| `08:BA9D` | [x2-boss-victory](x2/x2-boss-victory.md) | [08:95DC](x2/x2-boss-victory.md) |
| `08:BAE0` | [x2-service-08b9c8](x2/x2-service-08b9c8.md) | [08:9935](x2/x2-service-08b9c8.md) |
| `08:BAE7` | [x2-air-dash](x2/x2-air-dash.md) | [08:9608](x2/x2-air-dash.md) |
| `08:BB8D` | [x2-air-dash](x2/x2-air-dash.md) | [08:960B](x2/x2-air-dash.md) |
| `08:BBD1` | [x2-buster-storage](x2/x2-buster-storage.md), [x2-weapon-slots](x2/x2-weapon-slots.md) | [08:9602](x2/x2-air-dash.md) |
| `08:BDDF` | [x2-buster-storage](x2/x2-buster-storage.md) | [08:BBD1](x2/x2-buster-storage.md) |
| `08:BE9B` | [x2-player-states](x2/x2-player-states.md) | [08:980F](x2/x2-player-states.md) |
| `08:BECC` | [x2-wheel-gator](x2/x2-wheel-gator.md) | [08:946D](x2/x2-player-states.md) |
| `08:C01D` | [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:C1E3](x2/x2-service-08ba64.md) |
| `08:C171` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:9C6D](x2/x2-wall-contact.md) |
| `08:C219` | [x2-service-08ba64](x2/x2-service-08ba64.md) | [08:C1EA](x2/x2-service-08ba64.md) |
| `08:C314` | [x2-checkpoint-loader](x2/x2-checkpoint-loader.md) | [00:CF1A](x2/x2-checkpoint-loader.md) |
| `08:C335` | [x2-service-08b97c](x2/x2-service-08b97c.md) | [08:95C8](x2/x2-service-08b97c.md) |
| `08:CAC6` | [x2-service-07bdc6](x2/x2-service-07bdc6.md) | [07:BDC6](x2/x2-service-07bdc6.md) |
| `08:CBD1` | [x2-service-01de92](x2/x2-service-01de92.md) | [08:CBCD](x2/x2-service-01de92.md) |
| `08:CC28` | [x2-event-1b](x2/x2-event-1b.md), [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A8B3](x2/x2-event-1b.md) |
| `08:CC2C` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A8B9](x2/x2-event-1b.md) |
| `08:CC30` | [x2-event-1b](x2/x2-event-1b.md) | [08:CC2C](x2/x2-event-1b.md) |
| `08:CD8D` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:CD78](x2/x2-spin-wheel.md) |
| `08:CF7D` | [x2-service-08ceb5](x2/x2-service-08ceb5.md) | [08:CFEC](x2/x2-service-08ceb5.md) |
| `08:D5A9` | [x2-spin-wheel](x2/x2-spin-wheel.md), [x2-terrain-slopes](x2/x2-terrain-slopes.md) | [08:D19B](x2/x2-spin-wheel.md) |
| `08:D685` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:D673](x2/x2-wall-contact.md) |
| `08:D692` | [x2-wall-contact](x2/x2-wall-contact.md) | [08:D679](x2/x2-wall-contact.md) |
| `08:D963` | [x2-body-giga-crush](x2/x2-body-giga-crush.md) | [08:D774](x2/x2-body-giga-crush.md) |
| `08:DA9B` | [x2-boss-damage](x2/x2-boss-damage.md), [x2-crystal-hunter](x2/x2-crystal-hunter.md) | [08:D7C1](x2/x2-boss-damage.md) |
| `08:DBC6` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [02:DA41](x2/x2-service-08dc3c.md) |
| `08:DC55` | [x2-service-08dc3c](x2/x2-service-08dc3c.md) | [02:DBD4](x2/x2-service-08dc3c.md) |
| `08:DE7F` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EA56](x2/x2-gator-scroll.md) |
| `08:DEB4` | [x2-item-tracer](x2/x2-item-tracer.md) | [01:89DF](x2/x2-item-tracer.md) |
| `08:DF90` | [x2-gator-scroll](x2/x2-gator-scroll.md) | [03:EABA](x2/x2-gator-scroll.md) |
| `08:E303` | [x2-service-07bdc6](x2/x2-service-07bdc6.md) | [07:BE4C](x2/x2-service-07bdc6.md) |
| `08:E39B` | [x2-service-07bdc6](x2/x2-service-07bdc6.md) | [07:BE3C](x2/x2-service-07bdc6.md) |
| `08:E6F9` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md) | [00:FD63](x2/x2-additional-checkpoints-07.md) |
| `08:F095` | [x2-additional-checkpoints-07](x2/x2-additional-checkpoints-07.md), [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md) | [08:E75E](x2/x2-additional-checkpoints-07.md) |
| `08:F55A` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EE5E](x2/x2-overdrive-ostrich.md) |
| `08:F594` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [08:EF71](x2/x2-overdrive-ostrich.md) |
| `08:FB06` | [x2-overdrive-ostrich](x2/x2-overdrive-ostrich.md) | [00:FB0B](x2/x2-overdrive-ostrich.md) |
| `29:9731` | [x2-service-018011](x2/x2-service-018011.md) | [29:96E8](x2/x2-service-018011.md) |
| `29:973E` | [x2-service-018011](x2/x2-service-018011.md) | [29:96ED](x2/x2-service-018011.md) |
| `29:97A4` | [x2-service-018011](x2/x2-service-018011.md) | [29:9789](x2/x2-service-018011.md) |
| `29:97AD` | [x2-service-018011](x2/x2-service-018011.md) | [29:9784](x2/x2-service-018011.md) |
| `29:9ADB` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FE08](x2/x2-fortress-boss.md) |
| `29:A295` | [x2-fortress-boss](x2/x2-fortress-boss.md) | [00:FE1C](x2/x2-fortress-boss.md) |
| `2A:A800` | [x2-event-1b](x2/x2-event-1b.md) | [01:FE25](x2/x2-event-1b.md) |
| `2A:A867` | [x2-event-1b](x2/x2-event-1b.md), [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A8E8](x2/x2-event-1b.md) |
| `2A:A8EB` | [x2-event-1b](x2/x2-event-1b.md), [x2-sea-canthller](x2/x2-sea-canthller.md) | [2A:A84B](x2/x2-event-1b.md) |
| `2A:A8EF` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A8C8](x2/x2-event-1b.md) |
| `2A:A909` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A8EF](x2/x2-event-1b.md) |
| `2A:A95A` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A8E5](x2/x2-event-1b.md) |
| `2A:A984` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A960](x2/x2-event-1b.md) |
| `2A:A9E9` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A967](x2/x2-event-1b.md) |
| `2A:AACB` | [x2-event-1b](x2/x2-event-1b.md) | [2A:AAB2](x2/x2-event-1b.md) |
| `2A:AAF4` | [x2-event-1b](x2/x2-event-1b.md) | [2A:AAAD](x2/x2-event-1b.md) |
| `2A:AB19` | [x2-event-1b](x2/x2-event-1b.md) | [2A:A905](x2/x2-event-1b.md) |
| `2A:AB3F` | [x2-stage-select](x2/x2-stage-select.md) | [00:BF2B](x2/x2-stage-select.md) |
| `2A:ABA2` | [x2-stage-select](x2/x2-stage-select.md) | [00:BD25](x2/x2-stage-select.md) |
| `2A:C0DC` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:C04F](x2/x2-boss-damage.md) |
| `2A:C12A` | [x2-boss-damage](x2/x2-boss-damage.md) | [2A:C052](x2/x2-boss-damage.md) |
| `2A:D0D4` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:FE30](x2/x2-additional-checkpoints-05.md) |
| `2A:DF28` | [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:FE54](x2/x2-additional-checkpoints-05.md) |
| `2A:EFC1` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md) | [00:F612](x2/x2-additional-checkpoints-12.md) |
| `2A:F02D` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md) | [00:F60D](x2/x2-additional-checkpoints-12.md) |
| `2A:F0E4` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md) | [2A:F0AB](x2/x2-additional-checkpoints-12.md) |
| `2A:F185` | [x2-additional-checkpoints-12](x2/x2-additional-checkpoints-12.md) | [00:F817](x2/x2-additional-checkpoints-12.md) |
| `2A:F1C4` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md) | [00:F81C](x2/x2-additional-checkpoints-03.md) |
| `2A:F298` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [00:F826](x2/x2-additional-checkpoints-00.md) |
| `2A:F3EB` | [x2-additional-checkpoints-00](x2/x2-additional-checkpoints-00.md) | [00:F64E](x2/x2-additional-checkpoints-00.md) |
| `2A:FA49` | [x2-event-0d](x2/x2-event-0d.md) | [80:F8BB](x2/x2-event-0d.md) |
| `2A:FAE7` | [x2-event-0d](x2/x2-event-0d.md) | [2A:FA74](x2/x2-event-0d.md) |
| `2F:F887` | [x2-additional-checkpoints-03](x2/x2-additional-checkpoints-03.md), [x2-additional-checkpoints-05](x2/x2-additional-checkpoints-05.md) | [00:FE68](x2/x2-additional-checkpoints-03.md) |
| `7E:2236` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [08:81A1](x2/x2-service-7e219d.md) |
| `7E:22E0` | [x2-interrupts](x2/x2-interrupts.md) | [08:8024](x2/x2-interrupts.md) |
| `7E:23C3` | [x2-service-008549](x2/x2-service-008549.md) | [08:802F](x2/x2-interrupts.md) |
| `7E:2408` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [08:82CC](x2/x2-service-7e219d.md) |
| `7E:24F4` | [x2-service-07d081](x2/x2-service-07d081.md) | [08:84CA](x2/x2-interrupts.md) |
| `7E:251E` | [x2-service-07d081](x2/x2-service-07d081.md) | [08:84CD](x2/x2-interrupts.md) |
| `7E:255B` | [x2-service-07d081](x2/x2-service-07d081.md) | [08:84C7](x2/x2-interrupts.md) |
| `7E:2590` | [x2-service-7e219d](x2/x2-service-7e219d.md) | [08:8236](x2/x2-service-7e219d.md) |
| `80:D05E` | [x2-event-00](x2/x2-event-00.md), [x2-event-04](x2/x2-event-04.md), [x2-event-06](x2/x2-event-06.md), [x2-event-07](x2/x2-event-07.md), [x2-event-09](x2/x2-event-09.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-12](x2/x2-event-12.md), [x2-event-13](x2/x2-event-13.md), [x2-event-14](x2/x2-event-14.md), [x2-event-1b](x2/x2-event-1b.md), [x2-event-dispatch](x2/x2-event-dispatch.md) | [80:CF46](x2/x2-event-00.md) |
| `80:D07F` | [x2-event-00](x2/x2-event-00.md), [x2-event-04](x2/x2-event-04.md), [x2-event-06](x2/x2-event-06.md), [x2-event-07](x2/x2-event-07.md), [x2-event-09](x2/x2-event-09.md), [x2-event-0b](x2/x2-event-0b.md), [x2-event-0c](x2/x2-event-0c.md), [x2-event-0d](x2/x2-event-0d.md), [x2-event-0e](x2/x2-event-0e.md), [x2-event-12](x2/x2-event-12.md), [x2-event-13](x2/x2-event-13.md), [x2-event-14](x2/x2-event-14.md), [x2-event-1b](x2/x2-event-1b.md), [x2-event-dispatch](x2/x2-event-dispatch.md) | [80:CF41](x2/x2-event-00.md) |

## Targets without a listing (149)

| Target | Reviews | Sites |
| --- | --- | --- |
| `00:87AF` | — | [00:88B0](x2/x2-additional-checkpoints-00.md), [00:88B5](x2/x2-additional-checkpoints-00.md), [00:89FE](x2/x2-additional-checkpoints-00.md), [00:8A03](x2/x2-additional-checkpoints-00.md), [00:969A](x2/x2-life-cycle.md), [00:969F](x2/x2-life-cycle.md), [00:9737](x2/x2-stage-route.md), [00:973C](x2/x2-stage-route.md), [00:9756](x2/x2-stage-route.md), [00:97AF](x2/x2-life-cycle.md), [00:97B4](x2/x2-life-cycle.md), [00:99CB](x2/x2-additional-checkpoints-12.md), [00:99D0](x2/x2-additional-checkpoints-12.md), [00:9C29](x2/x2-additional-checkpoints-12.md), [00:9C2E](x2/x2-additional-checkpoints-12.md), [00:9D44](x2/x2-life-cycle.md), [00:9D49](x2/x2-life-cycle.md), [00:9E7C](x2/x2-additional-checkpoints-03.md), [00:9F38](x2/x2-additional-checkpoints-00.md), [00:A1CE](x2/x2-additional-checkpoints-00.md), [00:A1D3](x2/x2-additional-checkpoints-00.md) |
| `00:8619` | — | [00:88EB](x2/x2-additional-checkpoints-00.md), [00:8C25](x2/x2-additional-checkpoints-06.md), [00:99BA](x2/x2-additional-checkpoints-12.md), [00:9A53](x2/x2-additional-checkpoints-03.md), [00:9BD2](x2/x2-additional-checkpoints-03.md), [00:9C1A](x2/x2-additional-checkpoints-12.md), [00:9D1A](x2/x2-life-cycle.md), [00:A545](x2/x2-additional-checkpoints-07.md), [00:ABAF](x2/x2-boss-victory.md), [00:BC49](x2/x2-stage-route.md), [00:C342](x2/x2-pause-return.md), [00:EFFE](x2/x2-stage-route.md) |
| `00:87FC` | — | [00:88BE](x2/x2-additional-checkpoints-00.md), [00:8A0C](x2/x2-additional-checkpoints-00.md), [00:96A8](x2/x2-life-cycle.md), [00:96CB](x2/x2-boss-victory.md), [00:9745](x2/x2-stage-route.md), [00:99D9](x2/x2-additional-checkpoints-12.md), [00:9C3E](x2/x2-additional-checkpoints-12.md), [00:9D2E](x2/x2-life-cycle.md), [00:9D52](x2/x2-life-cycle.md), [00:A1DC](x2/x2-additional-checkpoints-00.md), [00:BA2B](x2/x2-stage-route.md) |
| `00:859D` | — | [00:88B8](x2/x2-additional-checkpoints-00.md), [00:8A06](x2/x2-additional-checkpoints-00.md), [00:96A2](x2/x2-life-cycle.md), [00:96C5](x2/x2-boss-victory.md), [00:973F](x2/x2-stage-route.md), [00:99D3](x2/x2-additional-checkpoints-12.md), [00:9C38](x2/x2-additional-checkpoints-12.md), [00:9D2B](x2/x2-life-cycle.md), [00:9D4C](x2/x2-life-cycle.md), [00:A1D6](x2/x2-additional-checkpoints-00.md) |
| `00:84EF` | — | [00:8B3E](x2/x2-additional-checkpoints-00.md), [00:999D](x2/x2-life-cycle.md), [00:9A3F](x2/x2-additional-checkpoints-03.md), [00:9BCF](x2/x2-additional-checkpoints-03.md), [00:A542](x2/x2-additional-checkpoints-07.md), [00:ABA8](x2/x2-boss-victory.md), [00:BC42](x2/x2-stage-route.md), [00:C057](x2/x2-stage-route.md), [00:EFF6](x2/x2-stage-route.md) |
| `00:8707` | — | [00:C14B](x2/x2-pause-open.md), [00:CB99](x2/x2-pause-open.md), [00:D2F2](x2/x2-service-00d25a.md), [02:D51D](x2/x2-additional-checkpoints-06.md) |
| `00:C96C` | — | [00:C218](x2/x2-pause-open.md), [00:C286](x2/x2-pause-open.md), [00:C31F](x2/x2-pause-open.md), [00:C464](x2/x2-pause-open.md) |
| `00:81BD` | — | [00:99A7](x2/x2-life-cycle.md), [00:9C24](x2/x2-additional-checkpoints-12.md), [00:ABB8](x2/x2-boss-victory.md) |
| `00:8641` | — | [00:897B](x2/x2-additional-checkpoints-00.md), [00:9B97](x2/x2-additional-checkpoints-03.md), [00:9CEC](x2/x2-additional-checkpoints-12.md) |
| `00:C4EC` | — | [00:C168](x2/x2-pause-open.md), [00:C180](x2/x2-pause-open.md), [00:C183](x2/x2-pause-open.md) |
| `00:DDDC` | — | [00:8938](x2/x2-additional-checkpoints-00.md), [00:9CF4](x2/x2-additional-checkpoints-12.md), [00:CF26](x2/x2-checkpoint-loader.md) |
| `00:E26D` | — | [07:98A2](x2/x2-stage-route.md), [07:CB7E](x2/x2-bubble-crab.md), [2A:C162](x2/x2-boss-damage.md) |
| `00:EA07` | — | [00:A522](x2/x2-additional-checkpoints-07.md), [00:C011](x2/x2-stage-route.md), [02:E62C](x2/x2-additional-checkpoints-00.md) |
| `01:D386` | — | [01:E3DF](x2/x2-life-cycle.md), [01:E41A](x2/x2-life-cycle.md), [01:E435](x2/x2-life-cycle.md) |
| `03:CD05` | — | [03:CBEA](x2/x2-event-11.md), [03:CC4B](x2/x2-event-11.md), [03:CCA0](x2/x2-event-11.md) |
| `08:A9D9` | — | [08:AC2C](x2/x2-additional-checkpoints-00.md), [08:AC52](x2/x2-additional-checkpoints-00.md), [08:AC78](x2/x2-additional-checkpoints-00.md) |
| `08:AA1E` | — | [08:AC2F](x2/x2-additional-checkpoints-00.md), [08:AC55](x2/x2-additional-checkpoints-00.md), [08:AC7B](x2/x2-additional-checkpoints-00.md) |
| `08:DD02` | — | [04:AC86](x2/x2-magna-centipede.md), [04:C071](x2/x2-flame-stag.md), [07:D9E1](x2/x2-sea-canthller.md) |
| `08:DF21` | — | [00:CBAD](x2/x2-pause-open.md), [01:DD27](x2/x2-intro-door.md), [29:9588](x2/x2-capsule.md) |
| `7E:2680` | — | [00:D2A6](x2/x2-service-00d25a.md), [00:D2EC](x2/x2-service-00d25a.md), [07:BE33](x2/x2-service-07bdc6.md) |
| `00:85F7` | — | [00:A3BA](x2/x2-additional-checkpoints-03.md), [00:EFD8](x2/x2-stage-route.md) |
| `00:861F` | — | [00:9F81](x2/x2-pause-open.md), [00:C351](x2/x2-pause-return.md) |
| `00:CA79` | — | [00:C23F](x2/x2-pause-open.md), [00:C45C](x2/x2-pause-open.md) |
| `04:CB8E` | — | [02:D526](x2/x2-additional-checkpoints-06.md), [02:D536](x2/x2-additional-checkpoints-06.md) |
| `07:8937` | — | [07:8599](x2/x2-spin-wheel.md), [07:866F](x2/x2-spin-wheel.md) |
| `08:C4E9` | — | [08:B720](x2/x2-weapon-slots.md), [08:B7D3](x2/x2-service-08b79a.md) |
| `08:C615` | — | [08:B2BE](x2/x2-service-08b957.md), [08:B39B](x2/x2-service-08b957.md) |
| `08:DF87` | — | [02:DCC0](x2/x2-crystal-snail.md), [03:B0BD](x2/x2-morph-moth.md) |
| `08:DFA9` | — | [01:8EB1](x2/x2-crystal-hunter.md), [03:B0D3](x2/x2-morph-moth.md) |
| `08:DFB2` | — | [04:C866](x2/x2-service-08dc3c.md), [04:C8A8](x2/x2-service-08dc3c.md) |
| `08:DFF5` | — | [01:8F66](x2/x2-crystal-hunter.md), [01:A868](x2/x2-strike-chain.md) |
| `08:E167` | — | [01:8DAE](x2/x2-crystal-hunter.md), [01:8E33](x2/x2-crystal-hunter.md) |
| `08:E47B` | — | [00:886E](x2/x2-service-07d081.md), [00:C452](x2/x2-pause-open.md) |
| `2A:AF38` | — | [00:BF1F](x2/x2-stage-select.md), [00:BFF0](x2/x2-stage-select.md) |
| `2A:B275` | — | [00:BF27](x2/x2-stage-select.md), [00:BFF4](x2/x2-stage-select.md) |
| `7E:2683` | — | [01:8A07](x2/x2-item-tracer.md), [01:8A2D](x2/x2-item-tracer.md) |
| `00:81B6` | — | [00:9D12](x2/x2-additional-checkpoints-12.md) |
| `00:84E3` | — | [00:9F96](x2/x2-pause-open.md) |
| `00:84F5` | — | [00:8C22](x2/x2-additional-checkpoints-06.md) |
| `00:8653` | — | [00:898C](x2/x2-additional-checkpoints-00.md) |
| `00:86DB` | — | [00:86CD](x2/x2-service-7e219d.md) |
| `00:8713` | — | [00:8A44](x2/x2-additional-checkpoints-00.md) |
| `00:8A5D` | — | [00:8A30](x2/x2-additional-checkpoints-00.md) |
| `00:8A8D` | — | [00:8A37](x2/x2-additional-checkpoints-00.md) |
| `00:A151` | — | [00:8A33](x2/x2-additional-checkpoints-00.md) |
| `00:A6ED` | — | [00:A294](x2/x2-additional-checkpoints-05.md) |
| `00:A702` | — | [00:A330](x2/x2-additional-checkpoints-03.md) |
| `00:ABCC` | — | [00:A7E9](x2/x2-boss-victory.md) |
| `00:B347` | — | [00:9E85](x2/x2-additional-checkpoints-00.md) |
| `00:B3A9` | — | [00:DE04](x2/x2-camera-scroll.md) |
| `00:B3B7` | — | [00:DEF9](x2/x2-event-0c.md) |
| `00:B441` | — | [00:B37A](x2/x2-additional-checkpoints-07.md) |
| `00:C46E` | — | [00:C38F](x2/x2-pause-return.md) |
| `00:C718` | — | [00:C107](x2/x2-pause-open.md) |
| `00:C7CA` | — | [00:C3A2](x2/x2-pause-return.md) |
| `00:C838` | — | [00:C446](x2/x2-pause-open.md) |
| `00:C8C8` | — | [00:C449](x2/x2-pause-open.md) |
| `00:C8E7` | — | [00:C44F](x2/x2-pause-open.md) |
| `00:C9C0` | — | [00:C44C](x2/x2-pause-open.md) |
| `00:CA0E` | — | [00:CA04](x2/x2-sub-tanks.md) |
| `00:CB05` | — | [00:C3D2](x2/x2-pause-open.md) |
| `00:CBF3` | — | [00:CBAA](x2/x2-pause-open.md) |
| `00:D228` | — | [00:CF29](x2/x2-event-0c.md) |
| `00:E135` | — | [00:DDFA](x2/x2-gator-scroll.md) |
| `00:E4D5` | — | [00:E394](x2/x2-additional-checkpoints-06.md) |
| `00:E56B` | — | [00:E557](x2/x2-pause-return.md) |
| `00:F013` | — | [00:EF91](x2/x2-stage-route.md) |
| `00:F418` | — | [00:EF56](x2/x2-stage-route.md) |
| `00:F4A4` | — | [00:EFCC](x2/x2-stage-route.md) |
| `00:F4DA` | — | [00:EF5A](x2/x2-stage-route.md) |
| `01:8139` | — | [00:BC26](x2/x2-stage-route.md) |
| `01:952C` | — | [01:936F](x2/x2-service-00d98d.md) |
| `01:CEAE` | — | [00:FAD4](x2/x2-crystal-snail.md) |
| `01:D3ED` | — | [01:D42F](x2/x2-sub-tanks.md) |
| `01:DC7E` | — | [01:DAA3](x2/x2-sub-tanks.md) |
| `01:E31D` | — | [00:9CE8](x2/x2-additional-checkpoints-12.md) |
| `02:E6E0` | — | [02:E634](x2/x2-additional-checkpoints-00.md) |
| `02:E7B4` | — | [2A:EFE4](x2/x2-additional-checkpoints-12.md) |
| `03:B364` | — | [03:B046](x2/x2-morph-moth.md) |
| `03:B463` | — | [03:ABF0](x2/x2-morph-moth.md) |
| `04:B2E4` | — | [04:AD5B](x2/x2-magna-centipede.md) |
| `04:B404` | — | [04:AEF4](x2/x2-magna-centipede.md) |
| `04:B42C` | — | [04:B0FC](x2/x2-magna-centipede.md) |
| `04:B538` | — | [04:B2E0](x2/x2-service-08dc3c.md) |
| `04:B6A2` | — | [04:AD56](x2/x2-magna-centipede.md) |
| `04:B740` | — | [04:B0FF](x2/x2-magna-centipede.md) |
| `04:BBE8` | — | [04:B797](x2/x2-fortress-boss.md) |
| `04:BC2D` | — | [04:B862](x2/x2-fortress-boss.md) |
| `04:BC3C` | — | [04:B850](x2/x2-fortress-boss.md) |
| `04:BC6B` | — | [04:B853](x2/x2-fortress-boss.md) |
| `04:CBE8` | — | [02:D53A](x2/x2-additional-checkpoints-06.md) |
| `04:D7C4` | — | [04:D745](x2/x2-additional-checkpoints-00.md) |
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
| `08:BACB` | — | [08:B375](x2/x2-service-08b957.md) |
| `08:BAD2` | — | [08:972D](x2/x2-player-states.md) |
| `08:BAD9` | — | [08:B2EB](x2/x2-service-08b957.md) |
| `08:BE18` | — | [08:BBD4](x2/x2-buster-storage.md) |
| `08:BFAD` | — | [08:960E](x2/x2-air-dash.md) |
| `08:BFD0` | — | [08:B20A](x2/x2-boss-victory.md) |
| `08:C2A6` | — | [08:9C41](x2/x2-wall-contact.md) |
| `08:C375` | — | [08:9AC1](x2/x2-wall-contact.md) |
| `08:C3C9` | — | [08:A671](x2/x2-service-08b97c.md) |
| `08:C3EF` | — | [08:BC56](x2/x2-weapon-slots.md) |
| `08:C43E` | — | [08:9470](x2/x2-player-states.md) |
| `08:C452` | — | [08:9473](x2/x2-player-states.md) |
| `08:C475` | — | [08:9476](x2/x2-player-states.md) |
| `08:C520` | — | [08:9605](x2/x2-air-dash.md) |
| `08:C52E` | — | [08:95FF](x2/x2-player-states.md) |
| `08:DBDF` | — | [00:E0F7](x2/x2-camera-scroll.md) |
| `08:DD15` | — | [29:962F](x2/x2-capsule.md) |
| `08:DEE9` | — | [01:DD23](x2/x2-intro-door.md) |
| `08:DF05` | — | [01:DD1F](x2/x2-intro-door.md) |
| `08:E191` | — | [08:DB5D](x2/x2-boss-damage.md) |
| `08:E484` | — | [00:C43F](x2/x2-pause-open.md) |
| `08:E48E` | — | [00:D2AA](x2/x2-service-00d25a.md) |
| `15:F92C` | — | [00:A297](x2/x2-additional-checkpoints-05.md) |
| `15:F95A` | — | [00:A3A1](x2/x2-additional-checkpoints-03.md) |
| `15:F979` | — | [00:A513](x2/x2-additional-checkpoints-07.md) |
| `15:F9A0` | — | [00:A3A9](x2/x2-additional-checkpoints-03.md) |
| `15:F9C7` | — | [00:A3A5](x2/x2-additional-checkpoints-03.md) |
| `15:F9D3` | — | [2A:C12E](x2/x2-boss-damage.md) |
| `15:F9E3` | — | [2A:C154](x2/x2-boss-damage.md) |
| `29:9E54` | — | [29:9B3D](x2/x2-fortress-boss.md) |
| `29:A286` | — | [29:9B42](x2/x2-fortress-boss.md) |
| `29:A89C` | — | [29:A299](x2/x2-fortress-boss.md) |
| `29:AC40` | — | [29:A2FE](x2/x2-fortress-boss.md) |
| `29:AC59` | — | [29:A2F6](x2/x2-fortress-boss.md) |
| `29:AC7B` | — | [29:A2F9](x2/x2-fortress-boss.md) |
| `29:AE6D` | — | [29:A2DC](x2/x2-fortress-boss.md) |
| `2A:B1EA` | — | [00:BF23](x2/x2-stage-select.md) |
| `2A:C082` | — | [2A:BFE7](x2/x2-boss-damage.md) |
| `2A:C0AE` | — | [2A:C000](x2/x2-boss-damage.md) |
| `2A:DCC7` | — | [2A:D0D9](x2/x2-additional-checkpoints-05.md) |
| `2A:F4F3` | — | [2A:F35A](x2/x2-additional-checkpoints-00.md) |
| `2A:F514` | — | [2A:F33A](x2/x2-additional-checkpoints-00.md) |
| `7E:2388` | — | [08:8311](x2/x2-interrupts.md) |
| `7E:23C0` | — | [06:8079](x2/x2-service-07d081.md) |
| `7E:2686` | — | [00:97A2](x2/x2-life-cycle.md) |
